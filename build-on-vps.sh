#!/bin/bash

# Build Happy Island Server on VPS
# This script runs ON THE VPS to build the game server

set -e

echo "========================================"
echo "Building Happy Island on VPS"
echo "========================================"

PROJECT_DIR="/opt/happy-island"
BUILD_DIR="$PROJECT_DIR/Builds/Linux/Server"
UNITY_VERSION="2022.3.20f1"

# Step 1: Install Unity Hub if not exists
if ! command -v unity-hub &> /dev/null; then
    echo "Installing Unity Hub..."
    wget -qO - https://packages.unity.com/gpg.key | apt-key add -
    sh -c 'echo "deb https://packages.unity.com/ubuntu $(lsb_release -cs) main" > /etc/apt/sources.list.d/unity.list'
    apt update
    apt install -y unity-hub
fi

# Step 2: Install Unity 2022.3 LTS
if [ ! -d "/opt/Unity/Hub/Editor/$UNITY_VERSION" ]; then
    echo "Installing Unity $UNITY_VERSION..."
    mkdir -p /opt/Unity
    unity-hub install --version $UNITY_VERSION --changeset 61c8cf8a8a53
fi

UNITY_PATH="/opt/Unity/Hub/Editor/$UNITY_VERSION/Editor/Unity"

# Step 3: Install Linux Build Support
echo "Checking Linux build support..."
# This is usually included, but we may need to install it

# Step 4: Build Linux Server
echo "Building Linux Dedicated Server..."
mkdir -p "$BUILD_DIR"

cd "$PROJECT_DIR"

"$UNITY_PATH" \
    -quit \
    -batchmode \
    -nographics \
    -projectPath "$PROJECT_DIR" \
    -executeMethod HappyIsland.Editor.BuildScript.BuildLinuxServer \
    -buildPath "$BUILD_DIR" \
    -logFile "$PROJECT_DIR/build.log"

if [ $? -eq 0 ]; then
    echo "✓ Build successful!"
    echo "Output: $BUILD_DIR"
    ls -lh "$BUILD_DIR"
else
    echo "✗ Build failed! Check $PROJECT_DIR/build.log"
    exit 1
fi

# Step 5: Setup Docker
echo "Setting up Docker..."
cd "$PROJECT_DIR"

# Create Dockerfile if not exists
cat > Dockerfile << 'EOF'
FROM ubuntu:22.04

RUN apt-get update && apt-get install -y \
    libglu1-mesa \
    libxcursor1 \
    libxrandr2 \
    libxinerama1 \
    libxi6 \
    libfreetype6 \
    libfontconfig1 \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app

COPY Builds/Linux/Server /app/

RUN chmod +x /app/HappyIslandServer.x86_64

EXPOSE 7777/udp
EXPOSE 7777/tcp

CMD ["./HappyIslandServer.x86_64", "-batchmode", "-nographics", "-server"]
EOF

# Build and run Docker container
echo "Building Docker image..."
docker build -t happy-island-server .

echo "Starting server..."
docker stop happy-island-server 2>/dev/null || true
docker rm happy-island-server 2>/dev/null || true

docker run -d \
    --name happy-island-server \
    -p 7777:7777/udp \
    -p 7777:7777/tcp \
    --restart unless-stopped \
    happy-island-server

echo "========================================"
echo "Server deployed!"
echo "Address: 217.216.75.64:7777"
echo "Container: happy-island-server"
echo "========================================"
docker logs happy-island-server --tail=20
