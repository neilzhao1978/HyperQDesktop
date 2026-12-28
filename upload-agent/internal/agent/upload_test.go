package agent

import (
	"bytes"
	"context"
	"io"
	"log"
	"net/http"
	"net/http/httptest"
	"strings"
	"testing"
	"time"
)

func TestClassifyRequiresUploadConfirmation(t *testing.T) {
	now := time.Date(2026, 12, 28, 10, 13, 44, 0, time.Local)

	cases := []struct {
		name       string
		kind       string
		response   Response
		wantStatus string
		wantMsg    string
	}{
		{
			name:       "xml accepted with job and exam IDs",
			kind:       KindXML,
			response:   Response{HTTPStatus: 202, JobID: "job-1", ExamID: "exam-1", ServerStatus: "QUEUED"},
			wantStatus: StatusUploaded,
		},
		{
			name:       "dat accepted with job and exam IDs",
			kind:       KindDAT,
			response:   Response{HTTPStatus: 202, JobID: "job-1", ExamID: "exam-1", ServerStatus: "QUEUED"},
			wantStatus: StatusUploaded,
		},
		{
			name:       "pdf accepted with pdf and exam IDs",
			kind:       KindPDF,
			response:   Response{HTTPStatus: 202, PdfID: "pdf-1", ExamID: "exam-1", ServerStatus: "WAITING_XML"},
			wantStatus: StatusUploaded,
		},
		{
			name:       "cct accepted with job and exam IDs",
			kind:       KindCCT,
			response:   Response{HTTPStatus: 202, JobID: "cct-1", ExamID: "exam-1", ServerStatus: "SUCCEEDED"},
			wantStatus: StatusUploaded,
		},
		{
			name:       "szy accepted with job and exam IDs",
			kind:       KindSZY,
			response:   Response{HTTPStatus: 202, JobID: "szy-1", ExamID: "exam-1", ServerStatus: "SUCCEEDED"},
			wantStatus: StatusUploaded,
		},
		{
			name:       "200 HTML page without IDs retries instead of marking uploaded",
			kind:       KindXML,
			response:   Response{HTTPStatus: 200, ContentType: "text/html", BodySnippet: "<html>login</html>"},
			wantStatus: StatusRetry,
			wantMsg:    "The service replied with HTTP 200 without upload confirmation.",
		},
		{
			name:       "202 missing examId retries",
			kind:       KindXML,
			response:   Response{HTTPStatus: 202, JobID: "job-1", ServerStatus: "QUEUED"},
			wantStatus: StatusRetry,
			wantMsg:    "The service replied with HTTP 202 without upload confirmation.",
		},
		{
			name:       "202 missing jobId for XML retries",
			kind:       KindXML,
			response:   Response{HTTPStatus: 202, ExamID: "exam-1", ServerStatus: "QUEUED"},
			wantStatus: StatusRetry,
			wantMsg:    "The service replied with HTTP 202 without upload confirmation.",
		},
		{
			name:       "202 missing pdfId for PDF retries",
			kind:       KindPDF,
			response:   Response{HTTPStatus: 202, ExamID: "exam-1", ServerStatus: "WAITING_XML"},
			wantStatus: StatusRetry,
			wantMsg:    "The service replied with HTTP 202 without upload confirmation.",
		},
		{
			name:       "202 missing serverStatus retries",
			kind:       KindPDF,
			response:   Response{HTTPStatus: 202, PdfID: "pdf-1", ExamID: "exam-1"},
			wantStatus: StatusRetry,
			wantMsg:    "The service replied with HTTP 202 without upload confirmation.",
		},
		{
			name:       "302 redirect retries",
			kind:       KindXML,
			response:   Response{HTTPStatus: 302},
			wantStatus: StatusRetry,
			wantMsg:    "The service replied with HTTP 302.",
		},
	}

	for _, tc := range cases {
		t.Run(tc.name, func(t *testing.T) {
			outcome := classify(tc.kind, tc.response, 1, now)
			if outcome.Status != tc.wantStatus {
				t.Fatalf("status = %s, want %s (message=%q)", outcome.Status, tc.wantStatus, outcome.Message)
			}
			if tc.wantMsg != "" && outcome.Message != tc.wantMsg {
				t.Fatalf("message = %q, want %q", outcome.Message, tc.wantMsg)
			}
			if tc.wantStatus == StatusRetry && !outcome.NextAttemptAt.After(now) {
				t.Fatalf("expected retry NextAttemptAt after %v, got %v", now, outcome.NextAttemptAt)
			}
		})
	}
}

func TestClientDoesNotFollowRedirects(t *testing.T) {
	var landingHits int
	server := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		if r.URL.Path == "/portal" {
			landingHits++
			w.Header().Set("Content-Type", "text/html")
			w.WriteHeader(http.StatusOK)
			io.WriteString(w, "<html><body>Captive portal</body></html>")
			return
		}
		http.Redirect(w, r, "/portal", http.StatusFound)
	}))
	defer server.Close()

	client := NewClient("test")
	settings := Settings{ServerURL: server.URL, OrgID: testOrgID, Token: testToken}
	file := write(t, t.TempDir(), "test.zip", "zip-bytes")

	resp, err := client.Upload(context.Background(), settings, KindXML, file, "test.zip")
	if err != nil {
		t.Fatalf("Upload error: %v", err)
	}
	if resp.HTTPStatus != http.StatusFound {
		t.Fatalf("HTTPStatus = %d, want 302", resp.HTTPStatus)
	}
	if landingHits != 0 {
		t.Fatalf("redirect target was requested %d times, want 0", landingHits)
	}

	checkResp, err := client.Check(context.Background(), settings)
	if err != nil {
		t.Fatalf("Check error: %v", err)
	}
	if checkResp.HTTPStatus != http.StatusFound {
		t.Fatalf("Check HTTPStatus = %d, want 302", checkResp.HTTPStatus)
	}
}

func TestAgentRetriesUnconfirmed200ThenUploads(t *testing.T) {
	h := newHarness(t)
	var logs bytes.Buffer
	h.agent.Log = log.New(&logs, "", 0)

	calls := 0
	h.service.setReply(func(req received) (int, string) {
		calls++
		if calls == 1 {
			return http.StatusOK, "<html><body>Proxy Gateway OK</body></html>"
		}
		return acceptAll(req)
	})

	xmlPath := h.write(h.folder1, xmlName, "<recording/>")
	h.settle()

	first := h.upload(xmlPath)
	if first.Status != StatusRetry {
		t.Fatalf("first attempt status = %s, want RETRY", first.Status)
	}
	if !strings.Contains(first.Message, "without upload confirmation") {
		t.Fatalf("unexpected message: %q", first.Message)
	}
	if !strings.Contains(logs.String(), "Proxy Gateway OK") {
		t.Fatalf("expected diagnostic body snippet in log, got %q", logs.String())
	}

	// Once backoff elapses and the real service answers 202 with IDs, it succeeds.
	h.pass(31 * time.Second)
	second := h.upload(xmlPath)
	if second.Status != StatusUploaded || second.JobID != "job-1" || second.ExamID != "exam-1" {
		t.Fatalf("second attempt upload = %+v, want UPLOADED with job-1/exam-1", second)
	}
}
