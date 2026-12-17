#!/usr/bin/env bash
set -euo pipefail

cd MyGame.Web
npm ci
npm run build
cd ..

rm -rf MyGame.Api/wwwroot
mkdir -p MyGame.Api/wwwroot
cp -r MyGame.Web/dist/playground/browser/. MyGame.Api/wwwroot/

docker build . -t tbudu/mygame -f MyGame.Api/Dockerfile