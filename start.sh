#!/bin/bash

# Exit on error
set -e

# Function to kill child processes on exit
cleanup() {
    echo ""
    echo "Stopping servers..."
    kill $(jobs -p) 2>/dev/null
    exit
}

trap cleanup SIGINT SIGTERM

echo "🚀 Starting Event Management Platform..."

# Get script directory (important fix)
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

# 1. Start Backend
echo "Starting Backend (ASP.NET Core)..."
cd "$SCRIPT_DIR/backend"
dotnet run &
BACKEND_PID=$!

# 2. Start Frontend
echo "Starting Frontend (Angular)..."
cd "$SCRIPT_DIR/frontend"
npm start &
FRONTEND_PID=$!

echo "----------------------------------------------------"
echo "Backend: http://localhost:5209 (Swagger: /swagger)"
echo "Frontend: http://localhost:4200"
echo "----------------------------------------------------"
echo "Press Ctrl+C to stop both servers."

# Wait for background processes
wait
``