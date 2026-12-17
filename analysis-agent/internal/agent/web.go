package agent

import (
	"embed"
	"encoding/json"
	"io/fs"
	"mime"
	"net"
	"net/http"
	"net/url"
	"strconv"
	"strings"

	"github.com/neilzhao1978/HyperQDesktop/analysis-agent/internal/license"
)

//go:embed web
var webFiles embed.FS

// Web serves the read-only configuration and status UI.
type Web struct {
	Agent        *Agent
	Version      string
	LoopbackOnly bool
}

type licenseView struct {
	SkipLicense bool           `json:"skipLicense"`
	Rest        license.Status `json:"rest"`
	Stress      license.Status `json:"stress"`
}

type statusView struct {
	Version string         `json:"version"`
	Ready   bool           `json:"ready"`
	DBPath  string         `json:"dbPath"`
	Config  BspConfig      `json:"config"`
	Counts  map[string]int `json:"counts"`
	Scan    ScanState      `json:"scan"`
	License licenseView    `json:"license"`
}

// Handler returns the UI and its JSON API (configuration is strictly read-only from BspUniform1.exe.config).
func (w *Web) Handler() http.Handler {
	mux := http.NewServeMux()
	static, _ := fs.Sub(webFiles, "web")
	mux.Handle("GET /", http.FileServerFS(static))
	mux.HandleFunc("GET /api/status", w.status)
	mux.HandleFunc("POST /api/scan", w.scanNow)
	mux.HandleFunc("GET /api/analyses", w.analyses)
	mux.HandleFunc("POST /api/analyses/{id}/retry", w.retry)
	return w.protect(mux)
}

func (w *Web) protect(next http.Handler) http.Handler {
	return http.HandlerFunc(func(response http.ResponseWriter, request *http.Request) {
		header := response.Header()
		header.Set("Content-Security-Policy", "default-src 'self'; frame-ancestors 'none'; base-uri 'none'; form-action 'none'")
		header.Set("X-Content-Type-Options", "nosniff")
		header.Set("Referrer-Policy", "no-referrer")
		if w.LoopbackOnly && !loopbackHost(request.Host) {
			writeJSON(response, http.StatusForbidden, map[string]string{"message": "Open the agent at http://localhost:9002."})
			return
		}
		if request.Method != http.MethodGet && request.Method != http.MethodHead {
			mediaType, _, _ := mime.ParseMediaType(request.Header.Get("Content-Type"))
			origin := request.Header.Get("Origin")
			if mediaType != "application/json" || (origin != "" && !sameOrigin(origin, request.Host)) {
				writeJSON(response, http.StatusForbidden, map[string]string{"message": "Request refused."})
				return
			}
		}
		if strings.HasPrefix(request.URL.Path, "/api/") {
			header.Set("Cache-Control", "no-store")
		}
		next.ServeHTTP(response, request)
	})
}

func loopbackHost(hostPort string) bool {
	host := hostPort
	if h, _, err := net.SplitHostPort(hostPort); err == nil {
		host = h
	}
	host = strings.Trim(strings.ToLower(host), "[]")
	if host == "localhost" {
		return true
	}
	ip := net.ParseIP(host)
	return ip != nil && ip.IsLoopback()
}

func sameOrigin(origin, host string) bool {
	u, err := url.Parse(origin)
	if err != nil {
		return false
	}
	return strings.EqualFold(u.Host, host)
}

func (w *Web) status(response http.ResponseWriter, _ *http.Request) {
	cfg := w.Agent.BspConfig()
	counts, err := w.Agent.Counts()
	if err != nil {
		writeJSON(response, http.StatusInternalServerError, map[string]string{"message": err.Error()})
		return
	}
	restLic, stressLic := w.Agent.LicenseStatus()
	writeJSON(response, http.StatusOK, statusView{
		Version: w.Version,
		Ready:   cfg.Ready(),
		DBPath:  w.Agent.DBPath(),
		Config:  cfg,
		Counts:  counts,
		Scan:    w.Agent.ScanState(),
		License: licenseView{
			SkipLicense: w.Agent.SkipLicense(),
			Rest:        restLic,
			Stress:      stressLic,
		},
	})
}

func (w *Web) scanNow(response http.ResponseWriter, _ *http.Request) {
	w.Agent.TriggerScan()
	writeJSON(response, http.StatusOK, map[string]bool{"ok": true})
}

func (w *Web) analyses(response http.ResponseWriter, request *http.Request) {
	limit := 20
	if raw := request.URL.Query().Get("limit"); raw != "" {
		if n, err := strconv.Atoi(raw); err == nil && n > 0 && n <= 100 {
			limit = n
		}
	}
	items, err := w.Agent.Recent(limit)
	if err != nil {
		writeJSON(response, http.StatusInternalServerError, map[string]string{"message": err.Error()})
		return
	}
	if items == nil {
		items = []AnalysisRecord{}
	}
	writeJSON(response, http.StatusOK, map[string]any{"items": items})
}

func (w *Web) retry(response http.ResponseWriter, request *http.Request) {
	id, err := strconv.ParseInt(request.PathValue("id"), 10, 64)
	if err != nil || id <= 0 {
		writeJSON(response, http.StatusBadRequest, map[string]string{"message": "Invalid analysis ID."})
		return
	}
	ok, err := w.Agent.Retry(id)
	if err != nil {
		writeJSON(response, http.StatusInternalServerError, map[string]string{"message": err.Error()})
		return
	}
	if !ok {
		writeJSON(response, http.StatusNotFound, map[string]string{"message": "Analysis cannot be retried in its current state."})
		return
	}
	writeJSON(response, http.StatusOK, map[string]bool{"ok": true})
}

func writeJSON(w http.ResponseWriter, status int, value any) {
	w.Header().Set("Content-Type", "application/json; charset=utf-8")
	w.WriteHeader(status)
	_ = json.NewEncoder(w).Encode(value)
}
