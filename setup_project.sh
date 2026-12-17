
#!/usr/bin/env bash
set -Eeuo pipefail

# Create a new .NET project in the toolkit root, including a local copy of
# the shared PublishProfiles so the project can be built after a Git clone.

SCRIPT_DIR="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_NAME="${1:-}"

# Default target framework. Can be overridden through the environment.
TARGET_FRAMEWORK="${TARGET_FRAMEWORK:-net10.0}"

usage() {
  cat <<'EOF'
Usage:
  ./setup_project.sh <Project_Name>

Example:
  ./setup_project.sh Enemy_Generator

Override the target framework:
  TARGET_FRAMEWORK=net10.0 ./setup_project.sh Enemy_Generator

Run this script from anywhere. The new project is created beside this script.
The toolkit's PublishProfiles/ directory is copied into the new project.
EOF
}

if [[ -z "$PROJECT_NAME" || "$PROJECT_NAME" == "-h" || "$PROJECT_NAME" == "--help" ]]; then
  usage
  exit 0
fi

if [[ ! "$PROJECT_NAME" =~ ^[A-Za-z][A-Za-z0-9_]*$ ]]; then
  echo "Error: project name must start with a letter and contain only letters, numbers, and underscores." >&2
  exit 1
fi

if ! command -v dotnet >/dev/null 2>&1; then
  echo "Error: .NET SDK was not found. Install the .NET SDK before running this script." >&2
  exit 1
fi

SOURCE_PROFILES="$SCRIPT_DIR/PublishProfiles"

if [[ ! -d "$SOURCE_PROFILES" ]]; then
  echo "Error: shared PublishProfiles/ directory not found beside setup_project.sh." >&2
  echo "Expected: $SOURCE_PROFILES" >&2
  exit 1
fi

PROJECT_DIR="$SCRIPT_DIR/$PROJECT_NAME"

if [[ -e "$PROJECT_DIR" ]]; then
  echo "Error: '$PROJECT_DIR' already exists. Refusing to overwrite it." >&2
  exit 1
fi

created_project=0

cleanup() {
  status=$?

  if [[ $status -ne 0 && $created_project -eq 1 && -d "$PROJECT_DIR" ]]; then
    echo "Setup failed; removing incomplete project directory." >&2
    rm -rf -- "$PROJECT_DIR"
  fi
}

trap cleanup EXIT

echo "Creating $PROJECT_NAME..."
echo "Target framework: $TARGET_FRAMEWORK"

dotnet new console \
  --name "$PROJECT_NAME" \
  --output "$PROJECT_DIR" \
  --framework "$TARGET_FRAMEWORK"

created_project=1

mkdir -p \
  "$PROJECT_DIR/Properties" \
  "$PROJECT_DIR/conf" \
  "$PROJECT_DIR/exports" \
  "$PROJECT_DIR/src"

# Copy publishing profiles into the project.
# This makes the project self-contained after a Git clone.
cp -a "$SOURCE_PROFILES" "$PROJECT_DIR/PublishProfiles"

# Create a convenient publishing shortcut at project root.
cat > "$PROJECT_DIR/publish.sh" <<'EOF'
#!/usr/bin/env bash
set -Eeuo pipefail

PROJECT_DIR="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"

exec "$PROJECT_DIR/PublishProfiles/publish.sh" "$PROJECT_DIR"
EOF

chmod +x "$PROJECT_DIR/publish.sh"

# Create .gitignore.
cat > "$PROJECT_DIR/.gitignore" <<'EOF'
bin/
obj/
publish/
.vs/
.vscode/
*.user
*.suo
.DS_Store
EOF

# Create README.
cat > "$PROJECT_DIR/README.md" <<EOF
# $PROJECT_NAME

A DnD DM Toolkit project.

## Requirements

- .NET 10 SDK

## Target Framework

\`$TARGET_FRAMEWORK\`

## Build

\`\`\`bash
dotnet build
\`\`\`

## Run

\`\`\`bash
dotnet run
\`\`\`

## Publish

The PublishProfiles/ directory is included in this project,
so publishing works after cloning this repository.

\`\`\`bash
./publish.sh
\`\`\`

The publishing profiles and helper script are located in
the PublishProfiles/ directory.
EOF

echo
echo "Project created successfully:"
echo "  $PROJECT_DIR"
echo
echo "Included:"
echo "  - conf/"
echo "  - exports/"
echo "  - src/"
echo "  - PublishProfiles/ (copied from toolkit root)"
echo "  - publish.sh"
echo
echo "Next steps:"
echo "  cd \"$PROJECT_NAME\""
echo "  dotnet run"
echo "  ./publish.sh"
