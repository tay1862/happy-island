# ໝູ່ເກາະມິດສຸກ (Happy Island)

A cute co-op survival game for mobile (iOS/Android) with Lao language support.

## ຄຸນລັກສະນະຫຼັກ (Features)

- **Co-op Multiplayer** - 1-10 players online
- **Day/Night Cycle** - Gather by day, defend by night
- **Tech Tree** - Progress from stone tools to boat escape
- **Achievements** - Unlock cosmetics and rewards
- **Mobile Optimized** - Touch controls, quality settings
- **Lao Language** - 100% Lao UI and text

## ເທັກນິກທີ່ໃຊ້ (Tech Stack)

- Unity 2022.3 LTS
- Mirror Networking
- Universal Render Pipeline (URP)
- Docker + Linux Dedicated Server

## ການສ້າງ (Building)

### Requirements
- Unity 2022.3 LTS
- Android SDK (for APK)
- Xcode (for iOS)
- Docker (for server)

### Build Commands

```bash
# Build Android APK
./BuildScripts/Build.sh android

# Build iOS Xcode project
./BuildScripts/Build.sh ios

# Build Linux Server
./BuildScripts/Build.sh linux

# Build everything
./BuildScripts/Build.sh all
```

## ການຕິດຕັ້ງ Server (Server Deployment)

```bash
# On your VPS
ssh user@your-vps-ip
cd HappyIsland

# Deploy with Docker
docker-compose up -d

# Check logs
docker-compose logs -f game-server

# Update server
docker-compose pull && docker-compose up -d
```

## ການແຈກຈ່າຍ (Distribution)

### Android
- Build APK: `Builds/Android/HappyIsland.apk`
- Share APK file directly with friends
- Install by tapping APK on device

### iOS
- Build Xcode project: `Builds/iOS/`
- Open in Xcode
- Sign with Apple Developer account
- Upload to TestFlight
- Invite up to 100 internal testers

## ໂຄງສ້າງໂຄງການ (Project Structure)

```
HappyIsland/
├── Assets/
│   ├── Scripts/
│   │   ├── Core/           # GameManager, Inventory, Items
│   │   ├── Player/         # Controller, Stats
│   │   ├── Enemies/        # AI, Spawning
│   │   ├── World/          # Day/Night, Gatherables
│   │   ├── Crafting/       # Recipes, Tech Tree
│   │   ├── UI/             # HUD, Joysticks
│   │   └── Networking/     # Mirror setup
│   ├── Prefabs/
│   ├── Scenes/
│   ├── ScriptableObjects/
│   └── Editor/
├── BuildScripts/
├── docker-compose.yml
├── Dockerfile
└── README.md
```

## ການເລີ່ມເກມ (How to Play)

1. **Day Phase:**
   - Gather resources (wood, stone, fiber)
   - Explore the island
   - Build structures

2. **Night Phase:**
   - Return to base
   - Defend against enemies
   - Cook food, craft items

3. **Progression:**
   - Craft better tools
   - Build stronger base
   - Prepare boat parts

4. **Victory:**
   - Gather boat materials
   - Build escape boat
   - Survive and escape!

## ລະບົບຄວາມສຳເລັດ (Achievements)

- ລອດຄືນ​ທຳ​ອິດ (First Night Survived)
- ນັກສຳຫຼວດຖ້ຳ (Cave Explorer)
- ເຊຟມືອາຊີບ (Master Chef)
- ແຂ່ງຄວາມໄວ (Speed Run)
- ແລະອີກຫຼາຍອັນ!

## ການປັບຄຸນນະພາບ (Quality Settings)

Players can adjust graphics for their device:
- **Low** - 30 FPS, simple shaders
- **Medium** - 30 FPS, standard quality
- **High** - 60 FPS, better shadows
- **Ultra** - 60 FPS, full effects

## ການສະຫນັບສະຫນູນ (Support)

For issues or questions:
1. Check server logs: `docker-compose logs`
2. Verify ports are open: 7777 UDP/TCP
3. Test with localhost first

## License

Personal project for friends. Not for commercial distribution.

---

**Made with ❤️ for friends to play together**
