#!/usr/bin/env bash

set -Eeuo pipefail

SCRIPT_DIR="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_DIR="${1:-"$SCRIPT_DIR/.."}"

if ! command -v dotnet >/dev/null 2>&1; then
    echo "Error: .NET SDK is required but 'dotnet' was not found." >&2
    exit 1
fi

if [[ ! -d "$PROJECT_DIR" ]]; then
    echo "Error: project directory not found: $PROJECT_DIR" >&2
    exit 1
fi

PROJECT_DIR="$(cd -- "$PROJECT_DIR" && pwd)"
PROJECT_NAME="$(basename -- "$PROJECT_DIR")"
PROJECT_FILE="$PROJECT_DIR/$PROJECT_NAME.csproj"
CONFIG_DIRECTORY="$PROJECT_DIR/conf"

if [[ ! -f "$PROJECT_FILE" ]]; then
    echo "Error: project file not found: $PROJECT_FILE" >&2
    exit 1
fi

publish_target() {
    local name="$1"
    local runtime="$2"
    local platform="$3"
    local output_directory="$PROJECT_DIR/publish/$platform"

    echo "Publishing $PROJECT_NAME for $name ($runtime)..."
    dotnet publish "$PROJECT_FILE" \
        --configuration Release \
        --runtime "$runtime" \
        --self-contained true \
        --property:PublishSingleFile=true \
        --property:IncludeNativeLibrariesForSelfExtract=true \
        --property:PublishReadyToRun=true \
        --output "$output_directory"

    if [[ -d "$CONFIG_DIRECTORY" ]]; then
        mkdir -p "$output_directory/conf"
        cp -a "$CONFIG_DIRECTORY/." "$output_directory/conf/"
    fi

    echo "Published $PROJECT_NAME to: $output_directory"
    echo "----------------------------------------"
}

publish_target "Linux" "linux-x64" "linux"
publish_target "macOS" "osx-arm64" "macos"
publish_target "Windows" "win-x64" "windows"

echo "All publish targets for $PROJECT_NAME completed successfully."
