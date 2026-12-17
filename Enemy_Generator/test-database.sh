#!/usr/bin/env sh
set -eu

project_dir=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
dotnet run --project "$project_dir/Enemy_Generator.csproj" -- --validate-database "$project_dir/conf/Enemy_Database/enemies"
