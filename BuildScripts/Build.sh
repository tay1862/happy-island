#!/bin/bash

# Happy Island Build Script
# Usage: ./Build.sh [target]
# Targets: android, ios, linux, all

UNITY_PATH="/Applications/Unity/Hub/Editor/2022.3.0f1/Unity.app/Contents/MacOS/Unity"
PROJECT_PATH="$(cd "$(dirname "$0")/.." && pwd)"
BUILD_PATH="$PROJECT_PATH/Builds"

echo "========================================"
echo "Happy Island Build Script"
echo "Project: $PROJECT_PATH"
echo "========================================"

# Function to build Android
build_android() {
    echo "Building Android APK..."
    
    "$UNITY_PATH" \
        -quit \
        -batchmode \
        -projectPath "$PROJECT_PATH" \
        -executeMethod BuildScript.BuildAndroid \
        -buildPath "$BUILD_PATH/Android"
    
    if [ $? -eq 0 ]; then
        echo "✓ Android build successful!"
        echo "APK location: $BUILD_PATH/Android/HappyIsland.apk"
    else
        echo "✗ Android build failed!"
        exit 1
    fi
}

# Function to build iOS
build_ios() {
    echo "Building iOS Xcode project..."
    
    "$UNITY_PATH" \
        -quit \
        -batchmode \
        -projectPath "$PROJECT_PATH" \
        -executeMethod BuildScript.BuildiOS \
        -buildPath "$BUILD_PATH/iOS"
    
    if [ $? -eq 0 ]; then
        echo "✓ iOS build successful!"
        echo "Xcode project location: $BUILD_PATH/iOS"
        echo "Next steps:"
        echo "1. Open $BUILD_PATH/iOS/Unity-iPhone.xcodeproj in Xcode"
        echo "2. Sign with your Apple Developer account"
        echo "3. Build and upload to TestFlight"
    else
        echo "✗ iOS build failed!"
        exit 1
    fi
}

# Function to build Linux Server
build_linux() {
    echo "Building Linux Dedicated Server..."
    
    "$UNITY_PATH" \
        -quit \
        -batchmode \
        -projectPath "$PROJECT_PATH" \
        -executeMethod BuildScript.BuildLinuxServer \
        -buildPath "$BUILD_PATH/Linux/Server"
    
    if [ $? -eq 0 ]; then
        echo "✓ Linux server build successful!"
        echo "Server location: $BUILD_PATH/Linux/Server"
        echo "To deploy:"
        echo "1. Copy to your VPS"
        echo "2. Run: docker-compose up -d"
    else
        echo "✗ Linux build failed!"
        exit 1
    fi
}

# Main
case "${1:-all}" in
    android)
        build_android
        ;;
    ios)
        build_ios
        ;;
    linux)
        build_linux
        ;;
    all)
        build_android
        build_ios
        build_linux
        ;;
    *)
        echo "Unknown target: $1"
        echo "Usage: $0 [android|ios|linux|all]"
        exit 1
        ;;
esac

echo "========================================"
echo "Build complete!"
echo "========================================"
