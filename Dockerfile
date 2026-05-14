FROM ubuntu:22.04

# Install dependencies
RUN apt-get update && apt-get install -y \
    curl \
    wget \
    libglu1-mesa \
    libxcursor1 \
    libxrandr2 \
    libxinerama1 \
    libxi6 \
    libfreetype6 \
    libfontconfig1 \
    libgtk-3-0 \
    && rm -rf /var/lib/apt/lists/*

# Set working directory
WORKDIR /app

# Copy server build
COPY Builds/Linux/Server /app/

# Make executable
RUN chmod +x /app/HappyIslandServer.x86_64

# Expose ports
EXPOSE 7777/udp
EXPOSE 7777/tcp

# Run server
CMD ["./HappyIslandServer.x86_64", "-batchmode", "-nographics", "-server"]
