#!/bin/sh
# Builds the Windows player from the command line. Set UNITY if the editor is somewhere else.
cd "$(dirname "$0")" || exit 1
UNITY="${UNITY:-D:/Unity/Unity Hub/6000.7.1f1/Editor/Unity.exe}"
"$UNITY" -batchmode -nographics -quit -projectPath . -executeMethod "Evo.EditorTools.ProjectSetup.Build${1:-Windows}" -logFile Logs/build.log
code=$?
grep -E "error CS|Shader error|\[Evolution\]|Exception" Logs/build.log | sort -u | head -40
exit $code
