#!/usr/bin/env bash
# Compiles one or more course topic / IQ bank files on their own, with the shared curriculum code,
# and runs the content validator on them. Safe to run many times at once: each run builds in its
# own temporary folder, so a broken file elsewhere in the site does not affect the check.
#
#   tools/content-check/check.sh src/ExaLearn.Web/Data/Curriculum/Courses/Y08/Maths/Y08_M4.cs [more files...]
#   tools/content-check/check.sh --dump-legacy        # original topics as JSON
set -euo pipefail
here="$(cd "$(dirname "$0")" && pwd)"
web="$(cd "$here/../../src/ExaLearn.Web" && pwd)"
work="$(mktemp -d "${TMPDIR:-/tmp}/exalearn-check.XXXXXX")"
trap 'rm -rf "$work"' EXIT

items=""
passthrough=()
for f in "$@"; do
  if [[ "$f" == --* ]]; then passthrough+=("$f"); continue; fi
  [[ -f "$f" ]] || { echo "No such file: $f" >&2; exit 2; }
  abs="$(cd "$(dirname "$f")" && pwd)/$(basename "$f")"
  items+="    <Compile Include=\"$abs\" />"$'\n'
done

cat > "$work/ContentCheck.csproj" <<PROJ
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <EnableDefaultCompileItems>false</EnableDefaultCompileItems>
    <NoWarn>\$(NoWarn);CS8618;CS1998;CS0168;CS0219</NoWarn>
  </PropertyGroup>
  <ItemGroup>
    <Compile Include="$here/Program.cs" />
    <Compile Include="$web/Data/Curriculum/*.cs" />
    <Compile Include="$web/Data/Entities/CurriculumEntities.cs" />
    <Compile Include="$web/Data/WorkedStep.cs" />
    <Compile Include="$web/Data/DiagramLibrary.cs" />
    <Compile Include="$web/Data/LessonModels.cs" />
    <Compile Include="$web/Data/Diagrams/*.cs" />
$items  </ItemGroup>
</Project>
PROJ

if ! dotnet build "$work/ContentCheck.csproj" -nologo -v q -clp:NoSummary -o "$work/out" > "$work/build.log" 2>&1; then
  grep -E 'error|Error' "$work/build.log" | sed "s#$work/##" | sort -u | head -60
  echo "FAILED: the files do not compile (errors above)."
  exit 1
fi
dotnet "$work/out/ContentCheck.dll" "${passthrough[@]+"${passthrough[@]}"}"
