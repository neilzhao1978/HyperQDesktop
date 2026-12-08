// Command analysis-agent watches folders configured in BspUniform1.exe.config and invokes Stress/Rest CLIs in the background.
package main

import (
	"context"
	"errors"
	"flag"
	"fmt"
	"io"
	"log"
	"net"
	"net/http"
	"os"
	"os/signal"
	"path/filepath"
	"syscall"
	"time"

	"github.com/neilzhao1978/HyperQDesktop/analysis-agent/internal/agent"
)

const (
	version     = "1.0.0"
	serviceName = "HyperQAnalysisAgent"
	displayName = "HyperQ Analysis Agent"
	description = "Follows BspUniform settings and runs HyperQ Stress/Rest analysis and report CLIs in the background."
)

type options struct {
	dataDir     string
	listen      string
	bspConfig   string
	userSID     string
	skipLicense bool
}

func main() {
	opts := options{
		dataDir: defaultDataDir(),
		listen:  "127.0.0.1:9002",
	}
	flags := flag.NewFlagSet("analysis-agent", flag.ContinueOnError)
	flags.StringVar(&opts.dataDir, "data", opts.dataDir, "Folder for database and logs")
	flags.StringVar(&opts.listen, "listen", opts.listen, "Web UI listen address (default loopback only)")
	flags.StringVar(&opts.bspConfig, "bsp-config", "", "Path to BspUniform1.exe.config")
	flags.StringVar(&opts.userSID, "user-sid", "", "Desktop Windows user SID for shared HKCU license lookup")
	flags.BoolVar(&opts.skipLicense, "hqlab", false, "")
	flags.Usage = func() {
		fmt.Fprintf(os.Stderr, "HyperQ Analysis Agent %s\n\nUsage:\n  analysis-agent [flags] [run|install|uninstall|start|stop|version]\n\nFlags:\n", version)
		fmt.Fprintf(os.Stderr, "  -data string\n    \tFolder for database and logs (default %q)\n", defaultDataDir())
		fmt.Fprintf(os.Stderr, "  -listen string\n    \tWeb UI listen address (default \"127.0.0.1:9002\")\n")
		fmt.Fprintf(os.Stderr, "  -bsp-config string\n    \tPath to BspUniform1.exe.config (auto-detected when omitted)\n")
		fmt.Fprintf(os.Stderr, "  -user-sid string\n    \tDesktop user SID for shared Stress/Rest license under LocalSystem\n")
	}
	if err := flags.Parse(os.Args[1:]); err != nil {
		if errors.Is(err, flag.ErrHelp) {
			os.Exit(0)
		}
		os.Exit(2)
	}

	if runningAsService() {
		if err := runService(opts); err != nil {
			os.Exit(1)
		}
		return
	}

	cmd := "run"
	if flags.NArg() > 0 {
		cmd = flags.Arg(0)
	}

	var err error
	switch cmd {
	case "run":
		ctx, stop := signal.NotifyContext(context.Background(), os.Interrupt, syscall.SIGTERM)
		defer stop()
		err = run(ctx, opts, true)
	case "install":
		err = installService(opts)
	case "uninstall":
		err = uninstallService()
	case "start":
		err = startService()
	case "stop":
		err = stopService()
	case "version":
		fmt.Println(version)
		return
	default:
		flags.Usage()
		os.Exit(2)
	}
	if err != nil {
		fmt.Fprintf(os.Stderr, "error: %v\n", err)
		os.Exit(1)
	}
}

func run(ctx context.Context, opts options, console bool) error {
	if err := os.MkdirAll(opts.dataDir, 0o700); err != nil {
		return fmt.Errorf("create data folder: %w", err)
	}
	lf, err := openLogFile(filepath.Join(opts.dataDir, "agent.log"), 10*1024*1024)
	if err != nil {
		return fmt.Errorf("open log file: %w", err)
	}
	defer lf.Close()
	var logOut io.Writer = lf
	if console {
		logOut = io.MultiWriter(os.Stdout, lf)
	}
	logger := log.New(logOut, "", log.LstdFlags)

	store, err := agent.OpenStore(opts.dataDir)
	if err != nil {
		return err
	}
	defer store.Close()

	ag, err := agent.New(agent.Config{
		Store:         store,
		BspConfigPath: opts.bspConfig,
		UserSID:       opts.userSID,
		SkipLicense:   opts.skipLicense,
		Logger:        logger,
	})
	if err != nil {
		return err
	}

	ln, err := net.Listen("tcp", opts.listen)
	if err != nil {
		return fmt.Errorf("listen %s: %w", opts.listen, err)
	}
	web := &agent.Web{
		Agent:        ag,
		Version:      version,
		LoopbackOnly: isLoopbackListen(opts.listen),
	}
	srv := &http.Server{
		Handler:           web.Handler(),
		ReadHeaderTimeout: 10 * time.Second,
	}

	logger.Printf("HyperQ Analysis Agent %s listening on http://%s/ (data=%s, bsp-config=%s)",
		version, ln.Addr().String(), opts.dataDir, ag.BspConfig().ConfigPath)

	go ag.Run(ctx)

	errCh := make(chan error, 1)
	go func() {
		if err := srv.Serve(ln); err != nil && !errors.Is(err, http.ErrServerClosed) {
			errCh <- err
		}
		close(errCh)
	}()

	select {
	case <-ctx.Done():
		shutdownCtx, cancel := context.WithTimeout(context.Background(), 10*time.Second)
		defer cancel()
		_ = srv.Shutdown(shutdownCtx)
		return nil
	case err := <-errCh:
		return err
	}
}

func isLoopbackListen(addr string) bool {
	host, _, err := net.SplitHostPort(addr)
	if err != nil {
		return false
	}
	if host == "localhost" {
		return true
	}
	ip := net.ParseIP(host)
	return ip != nil && ip.IsLoopback()
}

func port(addr string) string {
	_, p, err := net.SplitHostPort(addr)
	if err != nil || p == "" {
		return "9002"
	}
	return p
}
