#!/bin/bash

# Happy Island Server Deployment Script
# Run this on your VPS to deploy the game server

set -e

echo "========================================"
echo "Happy Island Server Deployment"
echo "========================================"

# Configuration
SERVER_USER="${SERVER_USER:-root}"
SERVER_HOST="${SERVER_HOST:-your-vps-ip}"
SERVER_DIR="${SERVER_DIR:-/opt/happy-island}"
LOCAL_BUILD_DIR="Builds/Linux/Server"

# Colors
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

# Check if server host is set
if [ "$SERVER_HOST" == "your-vps-ip" ]; then
    echo -e "${RED}Error: Please set SERVER_HOST environment variable${NC}"
    echo "Example: export SERVER_HOST=123.456.789.0"
    exit 1
fi

# Step 1: Build Linux Server
echo -e "${YELLOW}Step 1: Building Linux Server...${NC}"
./BuildScripts/Build.sh linux

# Step 2: Copy files to server
echo -e "${YELLOW}Step 2: Copying files to server...${NC}"

ssh $SERVER_USER@$SERVER_HOST "mkdir -p $SERVER_DIR"

# Copy server build
scp -r $LOCAL_BUILD_DIR/* $SERVER_USER@$SERVER_HOST:$SERVER_DIR/

# Copy Docker files
scp Dockerfile docker-compose.yml nginx.conf $SERVER_USER@$SERVER_HOST:$SERVER_DIR/

# Step 3: Deploy on server
echo -e "${YELLOW}Step 3: Deploying on server...${NC}"

ssh $SERVER_USER@$SERVER_HOST << 'EOF'
    cd /opt/happy-island
    
    # Stop existing containers
    echo "Stopping existing containers..."
    docker-compose down 2>/dev/null || true
    
    # Build and start new containers
    echo "Building and starting containers..."
    docker-compose up -d --build
    
    # Check status
    echo "Checking container status..."
    docker-compose ps
    
    echo "Server deployed successfully!"
EOF

# Step 4: Verify deployment
echo -e "${YELLOW}Step 4: Verifying deployment...${NC}"

sleep 5

if ssh $SERVER_USER@$SERVER_HOST "docker-compose ps | grep -q 'Up'"; then
    echo -e "${GREEN}✓ Server is running!${NC}"
    echo "Server address: $SERVER_HOST:7777"
    
    # Show logs
    echo -e "${YELLOW}Recent logs:${NC}"
    ssh $SERVER_USER@$SERVER_HOST "docker-compose logs --tail=20"
else
    echo -e "${RED}✗ Server failed to start${NC}"
    echo "Check logs: ssh $SERVER_USER@$SERVER_HOST 'docker-compose logs'"
    exit 1
fi

echo "========================================"
echo -e "${GREEN}Deployment Complete!${NC}"
echo "========================================"
echo "Server: $SERVER_HOST:7777"
echo "Players can connect using this address"
echo "========================================"
