#!/usr/bin/env bash
set -e
fuser -k 5000/tcp 2>/dev/null || true
dotnet publish -c Release -o publish
cd publish
dotnet e-JIRAMA.dll --urls "http://localhost:5000"
