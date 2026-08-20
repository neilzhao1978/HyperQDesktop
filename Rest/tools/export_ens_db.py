#!/usr/bin/env python3
"""
Export the ENS PostgreSQL database (the one hard-coded in
PrintPlugin/PostgreSQLReader.cs) to a plain .sql file via pg_dump.

Connection defaults come from that hard-coded string:
    Host=localhost;Port=5432;Username=postgres;Password=edanedan;Database=ENS

Usage:
    python export_ens_db.py                          # dump ENS -> ens_dump_YYYYmmdd_HHMMSS.sql
    python export_ens_db.py -o backup.sql            # custom output file
    python export_ens_db.py --host 192.168.1.10 ...  # override any connection field
    python export_ens_db.py --schema-only            # DDL only, no row data
    python export_ens_db.py --data-only              # rows only, no DDL

Requires the PostgreSQL client tools (pg_dump) to be installed and on PATH.
On Windows they ship with the PostgreSQL installer, typically at
    C:\\Program Files\\PostgreSQL\\<version>\\bin\\pg_dump.exe
Pass --pg-dump to point at it explicitly if it is not on PATH.
"""

import argparse
import datetime
import getpass
import os
import shutil
import subprocess
import sys

# --- defaults lifted from PrintPlugin/PostgreSQLReader.cs -------------------
# NOTE: the password is intentionally NOT hard-coded here. Supply it via
# --password, the PGPASSWORD environment variable, or the interactive prompt.
DEFAULT_HOST = "localhost"
DEFAULT_PORT = "5432"
DEFAULT_USER = "postgres"
DEFAULT_DB = "ENS"


def build_args():
    parser = argparse.ArgumentParser(
        description="Dump the ENS PostgreSQL database to a .sql file using pg_dump."
    )
    parser.add_argument("--host", default=DEFAULT_HOST, help="DB host (default: %(default)s)")
    parser.add_argument("--port", default=DEFAULT_PORT, help="DB port (default: %(default)s)")
    parser.add_argument("--user", default=DEFAULT_USER, help="DB user (default: %(default)s)")
    parser.add_argument(
        "--password",
        default=None,
        help="DB password. If omitted, uses the PGPASSWORD env var, "
        "otherwise prompts interactively (input hidden).",
    )
    parser.add_argument("--dbname", default=DEFAULT_DB, help="Database name (default: %(default)s)")
    parser.add_argument(
        "-o",
        "--output",
        default=None,
        help="Output .sql path (default: ens_dump_<timestamp>.sql in the current directory)",
    )
    parser.add_argument(
        "--pg-dump",
        default=None,
        help="Path to the pg_dump executable (default: found on PATH)",
    )
    mode = parser.add_mutually_exclusive_group()
    mode.add_argument("--schema-only", action="store_true", help="Dump DDL only (no data)")
    mode.add_argument("--data-only", action="store_true", help="Dump data only (no DDL)")
    return parser.parse_args()


def resolve_pg_dump(explicit):
    if explicit:
        if os.path.isfile(explicit):
            return explicit
        sys.exit(f"pg_dump not found at: {explicit}")
    found = shutil.which("pg_dump")
    if found:
        return found
    sys.exit(
        "pg_dump not found on PATH. Install the PostgreSQL client tools, or pass "
        "--pg-dump C:\\Program Files\\PostgreSQL\\<ver>\\bin\\pg_dump.exe"
    )


def resolve_password(cli_password, user, host):
    """Password precedence: --password > PGPASSWORD env var > interactive prompt."""
    if cli_password is not None:
        return cli_password
    env_password = os.environ.get("PGPASSWORD")
    if env_password:
        return env_password
    return getpass.getpass(f"Password for {user}@{host}: ")


def main():
    args = build_args()
    pg_dump = resolve_pg_dump(args.pg_dump)
    password = resolve_password(args.password, args.user, args.host)

    output = args.output or (
        "ens_dump_" + datetime.datetime.now().strftime("%Y%m%d_%H%M%S") + ".sql"
    )

    cmd = [
        pg_dump,
        "--host", args.host,
        "--port", str(args.port),
        "--username", args.user,
        "--dbname", args.dbname,
        "--no-password",          # never prompt; auth comes from PGPASSWORD below
        "--format", "plain",      # plain-text .sql
        "--encoding", "UTF8",
        "--file", output,
    ]
    if args.schema_only:
        cmd.append("--schema-only")
    if args.data_only:
        cmd.append("--data-only")

    # Pass the password via env, not the command line (avoids it showing in process lists).
    env = dict(os.environ)
    env["PGPASSWORD"] = password

    print(f"Dumping {args.dbname} at {args.host}:{args.port} as {args.user} -> {output}")
    try:
        result = subprocess.run(cmd, env=env, capture_output=True, text=True)
    except OSError as exc:
        sys.exit(f"Failed to launch pg_dump: {exc}")

    if result.returncode != 0:
        sys.stderr.write(result.stderr)
        sys.exit(f"pg_dump failed (exit {result.returncode}).")

    size = os.path.getsize(output) if os.path.exists(output) else 0
    print(f"Done. Wrote {size:,} bytes to {output}")


if __name__ == "__main__":
    main()
