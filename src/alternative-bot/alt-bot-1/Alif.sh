#!/bin/sh
# Alif.sh - Run the bot in development mode by default.
rm -rf bin obj
dotnet build
dotnet run --no-build
