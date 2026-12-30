package agent

import (
	"encoding/json"
	"fmt"
	"net/http"
	"net/http/httptest"
	"os"
	"path/filepath"
	"strings"
	"testing"
	"time"
)

func (h *harness) web(method, path, host, contentType, origin, body string) *httptest.ResponseRecorder {
	h.t.Helper()
	web := &Web{Agent: h.agent, Version: "test", LoopbackOnly: true}
	request := httptest.NewRequest(method, path, strings.NewReader(body))
	request.Host = host
	if contentType != "" {
		request.Header.Set("Content-Type", contentType)
	}
	if origin != "" {
		request.Header.Set("Origin", origin)
	}
	response := httptest.NewRecorder()
	web.Handler().ServeHTTP(response, request)
	return response
}

func decode[T any](t *testing.T, response *httptest.ResponseRecorder) T {
	t.Helper()
	var value T
	if err := json.Unmarshal(response.Body.Bytes(), &value); err != nil {
		t.Fatalf("decode %q: %v", response.Body.String(), err)
	}
	return value
}

func TestStatusNeverReturnsTheToken(t *testing.T) {
	h := newHarness(t)
	response := h.web("GET", "/api/status", "localhost:9001", "", "", "")
	if response.Code != 200 || strings.Contains(response.Body.String(), testToken) {
		t.Fatalf("%d %s", response.Code, response.Body)
	}
	status := decode[statusView](t, response)
	if !status.Ready || !status.Settings.TokenSet || status.Settings.TokenHint != "…6789" || status.Settings.OrgName != "Test Clinic" || status.DBPath != h.agent.Store.Path() {
		t.Fatalf("%+v", status)
	}
	if page := h.web("GET", "/", "127.0.0.1:9001", "", "", ""); page.Code != 200 || !strings.Contains(page.Body.String(), "/app.js") {
		t.Fatalf("index %d", page.Code)
	}
}

func TestSettingsAreValidatedAndABlankTokenKeepsTheSavedOne(t *testing.T) {
	h := newHarness(t)
	cctDir := t.TempDir()
	szyDir := t.TempDir()
	body := `{"serverUrl":" http://analysis:8080/ ","orgId":"5D0F6C1E-8F4B-4A57-B1C3-0E2B9F4D7A21","orgName":" Clinic ",
		"token":"","folder1":"` + jsonPath(h.folder1) + `","folder2":"","folder3":"` + jsonPath(cctDir) + `","folder4":"` + jsonPath(szyDir) + `","includeSubfolders":false}`
	response := h.web("PUT", "/api/settings", "localhost:9001", "application/json", "http://localhost:9001", body)
	if response.Code != 200 {
		t.Fatalf("%d %s", response.Code, response.Body)
	}
	saved, _ := h.agent.Store.Settings(t.Context())
	if saved.ServerURL != "http://analysis:8080" || saved.OrgID != testOrgID || saved.OrgName != "Clinic" ||
		saved.Token != testToken || saved.Folder2 != "" || saved.Folder3 != cctDir || saved.Folder4 != szyDir || saved.IncludeSubfolders {
		t.Fatalf("%+v", saved)
	}
	for _, c := range []struct {
		field, value string
		want         error
	}{
		{"serverUrl", "analysis:8080", errServerURL},
		{"orgId", "Clinic", errOrgID},
		{"folder1", `relative\folder`, errFolder},
		{"folder1", "", errNoFolder},
	} {
		values := map[string]any{"serverUrl": "http://analysis:8080", "orgId": testOrgID, "folder1": h.folder1}
		values[c.field] = c.value
		invalid, _ := json.Marshal(values)
		response := h.web("PUT", "/api/settings", "localhost:9001", "application/json", "", string(invalid))
		if response.Code != 400 || decode[map[string]string](t, response)["message"] != c.want.Error() {
			t.Errorf("%s=%q: %d %s", c.field, c.value, response.Code, response.Body)
		}
	}
}

func TestStateChangesRequireJSONFromTheAgentsOwnPage(t *testing.T) {
	h := newHarness(t)
	cases := []struct {
		host, contentType, origin string
		want                      int
	}{
		{"evil.example:9001", "application/json", "", http.StatusForbidden}, // DNS rebinding
		{"localhost:9001", "text/plain", "", http.StatusForbidden},          // Simple cross-site form post
		{"localhost:9001", "application/json", "http://evil.example", http.StatusForbidden},
		{"localhost:9001", "application/json", "http://localhost:9001", http.StatusBadRequest},
		{"[::1]:9001", "application/json; charset=utf-8", "", http.StatusBadRequest},
	}
	for _, c := range cases {
		response := h.web("PUT", "/api/settings", c.host, c.contentType, c.origin, `{}`)
		if response.Code != c.want {
			t.Errorf("%+v: got %d %s", c, response.Code, response.Body)
		}
	}
	if response := h.web("GET", "/api/status", "evil.example", "", "", ""); response.Code != http.StatusForbidden {
		t.Errorf("status from a foreign host: %d", response.Code)
	}
	if response := h.web("POST", "/api/uploads/99/retry", "localhost:9001", "application/json", "", `{}`); response.Code != http.StatusConflict {
		t.Errorf("retry of an unknown upload: %d", response.Code)
	}
	if response := h.web("POST", "/api/uploads/99/reupload", "localhost:9001", "application/json", "", `{}`); response.Code != http.StatusConflict {
		t.Errorf("reupload of an unknown upload: %d", response.Code)
	}
}

func TestReuploadQueuesUploadedFileAgain(t *testing.T) {
	h := newHarness(t)
	pdfPath := h.write(h.folder1, pdfName, "%PDF-1.7 source")
	h.settle()
	first := h.upload(pdfPath)
	if first.Status != StatusUploaded || first.Attempts != 1 || first.UploadedAt == nil || len(h.service.received()) != 1 {
		t.Fatalf("initial upload: %+v (requests=%d)", first, len(h.service.received()))
	}

	url := fmt.Sprintf("/api/uploads/%d/reupload", first.ID)
	response := h.web("POST", url, "localhost:9001", "application/json", "http://localhost:9001", `{}`)
	if response.Code != http.StatusOK {
		t.Fatalf("reupload: %d %s", response.Code, response.Body)
	}
	queued := h.upload(pdfPath)
	if queued.Status != StatusPending || queued.UploadedAt != nil {
		t.Fatalf("after reupload request: %+v", queued)
	}

	// Re-uploading a non-UPLOADED row is refused with 409.
	again := h.web("POST", url, "localhost:9001", "application/json", "http://localhost:9001", `{}`)
	if again.Code != http.StatusConflict {
		t.Fatalf("reupload while pending: %d %s", again.Code, again.Body)
	}

	h.pass(time.Minute)
	second := h.upload(pdfPath)
	if second.Status != StatusUploaded || second.Attempts != 2 || second.UploadedAt == nil || !second.UploadedAt.After(*first.UploadedAt) {
		t.Fatalf("after reupload pass: %+v", second)
	}
	if got := len(h.service.received()); got != 2 {
		t.Fatalf("got %d requests, want 2", got)
	}
}

func TestConnectionCheckConfirmsTokenAndOrganization(t *testing.T) {
	h := newHarness(t)
	check := func(token, orgID string) checkView {
		body := `{"serverUrl":"` + h.server.URL + `","orgId":"` + orgID + `","token":"` + token + `","folder1":"` + jsonPath(h.folder1) + `"}`
		response := h.web("POST", "/api/check", "localhost:9001", "application/json", "", body)
		if response.Code != 200 {
			t.Fatalf("%d %s", response.Code, response.Body)
		}
		return decode[checkView](t, response)
	}
	if result := check("", testOrgID); !result.OK || result.Message != "Connected. The token is valid for this organization." {
		t.Errorf("valid settings: %+v", result)
	}
	if result := check("wrong", testOrgID); result.OK || result.HTTPStatus != 401 || result.Message != "The service rejected the token." {
		t.Errorf("wrong token: %+v", result)
	}
	if result := check("", "00000000-0000-0000-0000-000000000000"); result.OK || result.HTTPStatus != 403 ||
		result.Message != "The selected organization is not available to this token." {
		t.Errorf("wrong organization: %+v", result)
	}
	if len(h.service.received()) != 0 {
		t.Error("the connection check stored a file")
	}
	saved, _ := h.agent.Store.Settings(t.Context())
	if saved.Token != testToken {
		t.Error("the connection check changed the saved settings")
	}
}

func jsonPath(path string) string { return strings.ReplaceAll(path, `\`, `\\`) }

func TestForceUploadEndpoint(t *testing.T) {
	h := newHarness(t)
	edanDir := t.TempDir()
	yesterday := localDate(h.agent.Now()).AddDate(0, 0, -1)
	oldFolder := filepath.Join(edanDir, yesterday.Format("2006"), yesterday.Format("01"), yesterday.Format("02"))
	if err := os.MkdirAll(oldFolder, 0o755); err != nil {
		t.Fatal(err)
	}
	datBytes := buildTestEdanDat(t, "EDAN:125", [][3]any{
		{0x0010, 0x0010, "陈八"},
		{0x0010, 0x0040, "M"},
		{0x0010, 0x1010, "55"},
		{0x0008, 0x0020, "20261224093000"},
	})
	oldPath := filepath.Join(oldFolder, "old_001.dat")
	if err := os.WriteFile(oldPath, datBytes, 0o644); err != nil {
		t.Fatal(err)
	}

	settings, _ := h.agent.Store.Settings(t.Context())
	settings.Folder5 = edanDir
	settings.Folder5IncludeSubfolders = true
	if err := h.agent.Store.SaveSettings(t.Context(), settings, h.agent.Now()); err != nil {
		t.Fatal(err)
	}

	// Scan lists the previous-day Edan .dat in Skipped with CanForceUpload=true.
	h.agent.Scan(t.Context(), settings)
	statusResp := h.web("GET", "/api/status", "localhost:9001", "", "", "")
	if statusResp.Code != http.StatusOK {
		t.Fatalf("status: %d %s", statusResp.Code, statusResp.Body)
	}
	st := decode[statusView](t, statusResp)
	if len(st.Scan.Skipped) != 1 || st.Scan.Skipped[0].Path != oldPath || !st.Scan.Skipped[0].CanForceUpload {
		t.Fatalf("unexpected skipped list: %+v", st.Scan.Skipped)
	}

	// Reject paths outside configured watch folders.
	outside := filepath.Join(t.TempDir(), "outside.dat")
	badReq, _ := json.Marshal(map[string]string{"path": outside})
	badResp := h.web("POST", "/api/skipped/upload", "localhost:9001", "application/json", "http://localhost:9001", string(badReq))
	if badResp.Code != http.StatusBadRequest {
		t.Fatalf("outside path: got %d %s", badResp.Code, badResp.Body)
	}

	// Force upload the skipped Edan .dat via API.
	okReq, _ := json.Marshal(map[string]string{"path": oldPath})
	okResp := h.web("POST", "/api/skipped/upload", "localhost:9001", "application/json", "http://localhost:9001", string(okReq))
	if okResp.Code != http.StatusOK {
		t.Fatalf("force upload: %d %s", okResp.Code, okResp.Body)
	}

	// Pass uploads the force-queued file.
	h.pass(time.Second)
	if got := len(h.service.received()); got != 1 {
		t.Fatalf("expected 1 uploaded file after force upload, got %d", got)
	}

	// Force-uploading the same already-uploaded file returns 409 Conflict.
	dupResp := h.web("POST", "/api/skipped/upload", "localhost:9001", "application/json", "http://localhost:9001", string(okReq))
	if dupResp.Code != http.StatusConflict {
		t.Fatalf("duplicate force upload: got %d %s", dupResp.Code, dupResp.Body)
	}
}

func TestSettingsAutoUploadDisabledAllowsBlankCredentials(t *testing.T) {
	h := newHarness(t)
	// Clear existing token so we verify blank credentials are accepted when auto-upload is disabled.
	h.save(Settings{})

	edanDir := t.TempDir()
	body := `{"autoUploadDisabled":true,"serverUrl":"","orgId":"","orgName":"","token":"","folder1":"` + jsonPath(h.folder1) + `","folder5":"` + jsonPath(edanDir) + `"}`
	resp := h.web("PUT", "/api/settings", "localhost:9001", "application/json", "http://localhost:9001", body)
	if resp.Code != http.StatusOK {
		t.Fatalf("save with autoUploadDisabled: %d %s", resp.Code, resp.Body)
	}

	statusResp := h.web("GET", "/api/status", "localhost:9001", "", "", "")
	if statusResp.Code != http.StatusOK {
		t.Fatalf("status: %d %s", statusResp.Code, statusResp.Body)
	}
	st := decode[statusView](t, statusResp)
	if !st.Ready || !st.Settings.AutoUploadDisabled || st.Settings.Folder5 != edanDir {
		t.Fatalf("unexpected status: %+v", st)
	}

	// Connection check still requires valid service credentials.
	checkResp := h.web("POST", "/api/check", "localhost:9001", "application/json", "http://localhost:9001", body)
	if checkResp.Code != http.StatusBadRequest {
		t.Fatalf("check with blank credentials: got %d %s", checkResp.Code, checkResp.Body)
	}
}
