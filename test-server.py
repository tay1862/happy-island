#!/usr/bin/env python3
"""
Happy Island Test Server
Simple TCP/UDP server for testing multiplayer connectivity
This is NOT the real game server, just for testing network setup
"""

import socket
import threading
import json
import time
from datetime import datetime

TCP_PORT = 7777
UDP_PORT = 7777
MAX_PLAYERS = 10

connected_players = {}
server_running = True

def log(msg):
    timestamp = datetime.now().strftime("%Y-%m-%d %H:%M:%S")
    print(f"[{timestamp}] {msg}")

def handle_tcp_client(conn, addr):
    """Handle TCP connections from game clients"""
    player_id = f"Player_{addr[1]}"
    connected_players[player_id] = {
        "addr": addr,
        "conn": conn,
        "joined_at": time.time()
    }
    
    log(f"Player connected: {player_id} from {addr}")
    log(f"Total players: {len(connected_players)}")
    
    try:
        while server_running:
            data = conn.recv(1024)
            if not data:
                break
            
            # Echo back with server time
            response = {
                "type": "response",
                "server_time": time.time(),
                "player_count": len(connected_players),
                "players": list(connected_players.keys()),
                "message": "Server is running (TEST MODE - Not real game server)"
            }
            conn.send(json.dumps(response).encode())
            
    except Exception as e:
        log(f"Error with {player_id}: {e}")
    finally:
        if player_id in connected_players:
            del connected_players[player_id]
        conn.close()
        log(f"Player disconnected: {player_id}")
        log(f"Total players: {len(connected_players)}")

def tcp_server():
    """TCP Server for reliable game data"""
    sock = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
    sock.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
    sock.bind(('0.0.0.0', TCP_PORT))
    sock.listen(MAX_PLAYERS)
    
    log(f"TCP Server listening on port {TCP_PORT}")
    
    while server_running:
        try:
            conn, addr = sock.accept()
            thread = threading.Thread(target=handle_tcp_client, args=(conn, addr))
            thread.daemon = True
            thread.start()
        except Exception as e:
            if server_running:
                log(f"TCP Error: {e}")
    
    sock.close()

def udp_server():
    """UDP Server for real-time game data"""
    sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
    sock.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
    sock.bind(('0.0.0.0', UDP_PORT))
    
    log(f"UDP Server listening on port {UDP_PORT}")
    
    while server_running:
        try:
            data, addr = sock.recvfrom(1024)
            
            # Echo back with game state
            response = {
                "type": "game_state",
                "server_time": time.time(),
                "player_count": len(connected_players),
                "day_phase": "Day",  # Simulated
                "time_remaining": 300  # Simulated
            }
            sock.sendto(json.dumps(response).encode(), addr)
            
        except Exception as e:
            if server_running:
                log(f"UDP Error: {e}")
    
    sock.close()

def broadcast_loop():
    """Broadcast game state to all connected players"""
    while server_running:
        time.sleep(1)
        
        if connected_players:
            game_state = {
                "type": "broadcast",
                "server_time": time.time(),
                "player_count": len(connected_players),
                "players": list(connected_players.keys()),
                "message": "Test server is running"
            }
            
            disconnected = []
            for player_id, player_data in connected_players.items():
                try:
                    player_data["conn"].send(json.dumps(game_state).encode())
                except:
                    disconnected.append(player_id)
            
            for player_id in disconnected:
                if player_id in connected_players:
                    del connected_players[player_id]

def main():
    log("=" * 50)
    log("Happy Island Test Server")
    log("THIS IS FOR TESTING ONLY - Not the real game")
    log("=" * 50)
    log(f"Max players: {MAX_PLAYERS}")
    log(f"TCP Port: {TCP_PORT}")
    log(f"UDP Port: {UDP_PORT}")
    log("=" * 50)
    
    # Start servers
    tcp_thread = threading.Thread(target=tcp_server)
    tcp_thread.daemon = True
    tcp_thread.start()
    
    udp_thread = threading.Thread(target=udp_server)
    udp_thread.daemon = True
    udp_thread.start()
    
    broadcast_thread = threading.Thread(target=broadcast_loop)
    broadcast_thread.daemon = True
    broadcast_thread.start()
    
    log("All servers started!")
    log("Press Ctrl+C to stop")
    
    try:
        while True:
            time.sleep(1)
    except KeyboardInterrupt:
        global server_running
        server_running = False
        log("Shutting down...")
        time.sleep(2)
        log("Server stopped")

if __name__ == "__main__":
    main()
