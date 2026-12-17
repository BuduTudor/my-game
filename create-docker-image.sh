#!/usr/bin/env bash
set -euo pipefail

docker build . -t tbudu/mygame -f MyGame.Api/Dockerfile