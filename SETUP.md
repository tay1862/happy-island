# การຕັ້ງຄ່າໂປຣເຈັກ (Project Setup)

## ສິ່ງທີ່ຕ້ອງການ (Requirements)

### ສຳລັບການພັດທະນາ (Development)
- Unity 2022.3 LTS (Download from Unity Hub)
- .NET SDK 6.0+
- Git

### ສຳລັບ Server (Server)
- VPS ມີ Docker ແລະ Docker Compose
- 4GB+ RAM
- 2 vCPU
- 20GB Storage
- Ports 7777 TCP/UDP ເປີດ

---

## ການຕັ້ງຄ່າ Unity (Unity Setup)

### 1. ສ້າງໂປຣເຈັກ (Create Project)
```bash
# ເປີດ Unity Hub
# ເລືອກ "Open"
# ເລືອກໂຟນເດີร์ /Users/aphilack/Documents/tay-game/HappyIsland
```

### 2. ຕິດຕັ້ງ Packages (Install Packages)
```
Window → Package Manager

ຕິດຕັ້ງສິ່ງເຫຼົ່ານີ້:
- Mirror (จาก Asset Store หรือ Git URL)
- Universal Render Pipeline (URP)
- Input System
- TextMeshPro
```

### 3. ຕັ້ງຄ່າ Project
```
Edit → Project Settings

Player:
  - Product Name: ໝູ່ເກາະມິດສຸກ
  - Company: YourName
  - Version: 1.0.0
  
Graphics:
  - Scriptable Render Pipeline: URP Asset
  
Quality:
  - Add 4 levels: Low, Medium, High, Ultra
  
Input:
  - Active Input Handling: Both
```

### 4. ເພີ່ມ Mirror (Add Mirror Networking)
```
1. ໄປທີ່ https://github.com/vis2k/Mirror
2. ດາວໂຫຼດ latest release
3. Import ເຂົ້າ Unity: Assets → Import Package → Custom Package
```

---

## ການສ້າງ Scene (Creating Scenes)

### Scene 1: MainMenu
```
1. File → New Scene
2. Save As: Assets/Scenes/MainMenu.unity

ຕ້ອງມີ GameObjects:
- Camera
- Canvas (UI)
  - Title Text ("ໝູ່ເກາະມິດສຸກ")
  - Play Button
  - Join Game Button
  - Settings Button
  - Quit Button
- EventSystem
- AudioManager (prefab)
- SceneLoader (ສ້າງຈາກ script)
```

### Scene 2: Game
```
1. File → New Scene
2. Save As: Assets/Scenes/Game.unity

ຕ້ອງມີ GameObjects:
- Directional Light (Sun)
- Moon Light
- GameManager (ສ້າງຈາກ script)
- NetworkManager (ສ້າງຈາກ HappyNetworkManager)
- DayNightController (ສ້າງຈາກ script)
- AudioManager (prefab)
- Terrain/Environment
- Spawn Points (3-5 ຈຸດ)
- Enemy Spawners (3-5 ຈຸດ)
- Crafting Stations:
  - Workbench
  - Smelter
  - Kitchen
  - Boat Station
- Resource nodes (trees, rocks, etc.)
- Water/Beach area
- Camera (with CameraFollow script)
```

---

## ການສ້າງ Assets (Creating Assets)

### Items (ScriptableObjects)
```
1. ໃນໂຟນເດີร์ Assets/ScriptableObjects/Items
2. Right-click → Create → Happy Island → Item

ສ້າງ items:
- wood (ໄມ້)
- stone (ຫີນ)
- fiber (ສີບໄໝ)
- metal_ore (ແຮ່ເຫຼັກ)
- metal_ingot (ແທ່ງເຫຼັກ)
- rope (ເຊືອກ)
- fabric (ຜ້າ)
- food (ອາຫານ)
- stone_axe (ຂວານຫີນ)
- wooden_axe (ຂວານໄມ້)
- metal_axe (ຂວານເຫຼັກ)
```

### Recipes (ScriptableObjects)
```
1. ໃນໂຟນເດີร์ Assets/ScriptableObjects/Recipes
2. Right-click → Create → Happy Island → Crafting Recipe

ສ້າງ recipes:
- stone_axe (ຫີນ 2 + ໄມ້ 1)
- workbench (ໄມ້ 10)
- campfire (ໄມ້ 3 + ຫີນ 2)
- etc.
```

---

## ການສ້າງ Prefabs (Creating Prefabs)

### Player Prefab
```
1. ສ້າງ GameObject "Player"
2. Add Component:
   - CharacterController
   - NetworkIdentity
   - NetworkTransform (un checked ເພື່ອ smooth sync)
   - PlayerController
   - PlayerStats
   - Inventory
3. Drag ເຂົ້າ Assets/Prefabs/Players
```

### Enemy Prefabs
```
1. ສ້າງ GameObject "GlowWolf"
2. Add:
   - NavMeshAgent
   - NetworkIdentity
   - NetworkTransform
   - Enemy script
3. Add cute wolf model
4. Drag ເຂົ້າ Assets/Prefabs/Enemies

ສ້າງ:
- GlowWolf
- ShadowCrab
- FireSpirit
- MossGolem
- IslandGuardian (Boss)
```

### Resource Prefabs
```
1. ສ້າງ "Tree"
2. Add:
   - NetworkIdentity
   - Gatherable script
   - resourceItemID = "wood"
3. Add tree model
4. Drag ເຂົ້າ Assets/Prefabs/Resources

ສ້າງ:
- Tree (wood)
- Rock (stone)
- TallGrass (fiber)
- OreVein (metal_ore)
```

---

## ການຕັ້ງຄ່າ Network (Network Setup)

### NetworkManager Configuration
```
1. ສ້າງ GameObject "NetworkManager"
2. Add HappyNetworkManager script
3. ຕັ້ງຄ່າ:
   - Player Prefab: (assign player prefab)
   - Auto Create Player: true
   - Spawn Prefabs: (add enemy/resource prefabs)
   - Transport: KCP (ສຳລັບ UDP)
```

### Server Build Settings
```
1. File → Build Settings
2. Select Linux Dedicated Server platform
3. Target Platform: Linux
   Architecture: x86_64
   Server Build: true
4. Build
```

---

## ການ Test ໃນເຄື່ອງ (Local Testing)

### Test Single Player
```
1. Play Mode in Unity
2. ໃຫ້ແນ່ໃຈວ່າ Game scene ມີທຸກຢ່າງ
3. ກົດ Play
4. Test gathering, crafting, day/night cycle
```

### Test Multiplayer (Local)
```
1. Build standalone: File → Build Settings
2. Platform: Mac/Windows
3. Build 2 copies
4. Run first as Server
5. Run second as Client, connect to localhost:7777
6. Test co-op gameplay
```

---

## ການ Deploy Server (Server Deployment)

### 1. Prepare VPS
```bash
# SSH ເຂົ້າ VPS
ssh root@your-vps-ip

# Install Docker
apt update
apt install docker.io docker-compose -y

# Enable Docker
systemctl enable docker
systemctl start docker
```

### 2. Deploy Game
```bash
# ຢູ່ເຄື່ອງ local
export SERVER_HOST=your-vps-ip
./deploy.sh
```

### 3. Verify Server
```bash
# SSH ເຂົ້າ VPS
ssh root@your-vps-ip

# Check status
docker-compose ps
docker-compose logs -f

# Check network
netstat -tulpn | grep 7777
```

---

## ການ Build ແຈກຈ່າຍ (Distribution)

### Android APK
```bash
./BuildScripts/Build.sh android

# Output: Builds/Android/HappyIsland.apk
# ສົ່ງໃຫ້ເພື່ອນ install ໄດ້ເລີຍ
```

### iOS TestFlight
```bash
./BuildScripts/Build.sh ios

# Output: Builds/iOS/Unity-iPhone.xcodeproj
# 1. Open in Xcode
# 2. Sign with Apple ID
# 3. Product → Archive
# 4. Distribute App → TestFlight
# 5. Invite testers in App Store Connect
```

---

## ການ Troubleshooting

### Unity Errors
```
"Mirror not found"
→ Import Mirror package ໃນ Package Manager

"URP not configured"
→ Window → Rendering → URP Wizard

"Build fails"
→ Check if all scenes added in Build Settings
```

### Server Issues
```
"Cannot connect to server"
→ Check firewall: ufw allow 7777
→ Check Docker: docker-compose ps

"Server crashes"
→ Check logs: docker-compose logs
→ Check RAM: free -h

"Players disconnect"
→ Check latency: ping your-vps-ip
→ Check if UDP port open
```

---

## ຕິດຕໍ່ພວກເຮົາ (Contact)

ມີບັນຫາ? ສ້າງ issue ໃນ GitHub ຫຼືຕິດຕໍ່ຜ່ານ Discord

---

**Happy Coding! 🎮**
