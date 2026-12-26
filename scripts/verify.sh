#!/bin/sh
# Usage: sh scripts/verify.sh save|check   (the API must be running)
base=http://localhost:5080/api
capture() {
  curl -s -w ' [%{http_code}]\n' "$base/pilots"
  for q in "pilotId=1001&year=2025&month=3" "pilotId=1002&year=2027&month=1" "pilotId=9999&year=2025&month=3"; do
    curl -s -w ' [%{http_code}]\n' "$base/predictions?$q"
  done
}
if [ "$1" = save ]; then capture > scripts/baseline.txt; else capture | diff scripts/baseline.txt - && echo SAME; fi
