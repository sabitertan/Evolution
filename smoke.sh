#!/bin/sh
# Runs the automated checks side by side (about a minute). Pictures and logs go to Logs/smoke.
cd "$(dirname "$0")" || exit 1
EXE=Builds/Windows/Evolution.exe OUT=Logs/smoke
rm -rf "$OUT"; mkdir -p "$OUT"
run() { name=$1; shift; "$EXE" -smoke -smokeOut "$OUT/$name" -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile "$OUT/$name.log" "$@" >/dev/null 2>&1; echo "$name exit $?"; }
# Five at a time. Each lane checks something quick first, then the computer plays a whole lineage.
PLAY="-smokeSpeed 5 -smokeSeconds 45"
(run ui -smokeUi; run shark -smokeForm worm -smokePath jawless,shark $PLAY) &
(run tour0 -smokeTour 0/3; run human -smokeForm lobefin -smokePath mammal,monkey $PLAY) &
(run tour1 -smokeTour 1/3; run giant -smokeForm amphibian -smokePath reptile,plateo $PLAY) &
(run tour2 -smokeTour 2/3; run cells -smokeForm protocell -smokePath jelly $PLAY) &
run atom -smokeSpeed 5 -smokeSeconds 70 &
wait
grep -h -A6 "done after\|first error" "$OUT"/*/smoke_log.txt
