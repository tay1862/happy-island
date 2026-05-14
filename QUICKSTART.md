# 🚀 Quick Start Guide - ໝູ່ເກາະມິດສຸກ (Happy Island)

## ขั้นตอนใน Unity (5 นาที)

### 1. เปิดโปรเจค
```
Unity Hub → Open → เลือก /Users/aphilack/Documents/tay-game/HappyIsland
```

### 2. ติดตั้ง Mirror (สำคัญ!)
```
1. ไปที่ https://github.com/vis2k/Mirror/releases
2. ดาวน์โหลดไฟล์ .unitypackage ล่าสุด
3. ใน Unity: Assets → Import Package → Custom Package
4. เลือกไฟล์ Mirror ที่ดาวน์โหลดมา
5. กด Import ทั้งหมด
```

### 3. ตั้งค่า Project
```
Window → Rendering → URP Wizard → Initialize
```

### 4. สร้าง Game Data
```
Happy Island (Menu) → Setup → Create All Game Data
→ สร้าง Items, Recipes, Folders ทั้งหมด
```

### 5. สร้าง Prefabs
```
Happy Island (Menu) → Setup → Create All Prefabs
→ สร้าง Player, Enemies, Resources, UI
```

### 6. ตั้งค่า Build Settings
```
File → Build Settings
→ ลาก Scenes MainMenu และ Game เข้าไป
→ ปิด Build Settings
```

---

## ทดสอบเล่น (3 นาที)

### Single Player Test
```
1. กด Play ใน Unity
2. ควบคุม: WASD หรือ ลูกศร
3. เก็บของ: เดินเข้าไปใกล้ต้นไม้/หิน กด E หรือ Click
4. เปิด Crafting: กด Tab
```

### Multiplayer Test (ต้อง Build ก่อน)
```
# Build standalone
1. File → Build Settings
2. Platform: PC, Mac & Linux Standalone
3. กด Build
4. เลือกโฟลเดอร์สำหรับ Build

# Run 2 copies
1. เปิดไฟล์ที่ Build มา (ครั้งที่ 1)
2. กด "Host Game" (เป็น Server)
3. เปิดอีกครั้ง (ครั้งที่ 2)
4. กด "Join Game" - ใส่ IP: localhost
5. Test เล่นด้วยกัน!
```

---

## Deploy Server (5 นาที)

### เตรียม VPS
```bash
# SSH เข้า VPS
ssh root@YOUR_VPS_IP

# Install Docker
apt update && apt install docker.io docker-compose -y
systemctl enable docker && systemctl start docker
```

### Deploy
```bash
# ที่เครื่อง Local (Mac)
cd /Users/aphilack/Documents/tay-game/HappyIsland
export SERVER_HOST=YOUR_VPS_IP
./deploy.sh
```

### ตรวจสอบ
```bash
# SSH เข้า VPS
ssh root@YOUR_VPS_IP
docker-compose ps
docker-compose logs -f
```

---

## Build แจกเพื่อน

### Android APK
```
1. Happy Island → Build → Android
2. หรือ: ./BuildScripts/Build.sh android
3. ไฟล์อยู่ที่: Builds/Android/HappyIsland.apk
4. ส่งให้เพื่อนติดตั้งได้เลย!
```

### iOS TestFlight
```
1. Happy Island → Build → iOS
2. เปิด Xcode project ที่ Builds/iOS/
3. Product → Archive
4. Distribute App → TestFlight
5. ไปที่ App Store Connect → TestFlight
6. เพิ่มเพื่อนเป็น Internal Testers
```

---

## แก้ปัญหาที่พบบ่อย

### ❌ "Mirror not found"
→ Import Mirror package ใหม่

### ❌ "URP not configured"  
→ Window → Rendering → URP Wizard → Initialize

### ❌ Player ไม่ขยับ
→ ตรวจสอบว่า PlayerController script ติดอยู่

### ❌ Network ไม่เชื่อมต่อ
→ ตรวจสอบ Firewall: `ufw allow 7777`
→ ตรวจสอบ Docker: `docker-compose ps`

### ❌ Build ไม่ผ่าน
→ File → Build Settings → ลบ Scene ที่ไม่มีออก
→ ตรวจสอบว่ามี Mirror ใน Plugins

---

## สรุปคำสั่งสำคัญ

```bash
# Build ทั้งหมด
./BuildScripts/Build.sh all

# Build เฉพาะ Android
./BuildScripts/Build.sh android

# Build เฉพาะ iOS
./BuildScripts/Build.sh ios

# Deploy Server
export SERVER_HOST=YOUR_VPS_IP && ./deploy.sh

# ตรวจสอบ Server
ssh root@YOUR_VPS_IP "docker-compose logs -f"
```

---

## ต่อไปทำอะไร?

1. ✅ **ใส่ Assets สวย ๆ**
   - โหลดจาก Kenney.nl (ฟรี)
   - หรือ Poly Pizza (ฟรี)
   - แทน Primitive shapes

2. ✅ **เพิ่ม Sound Effects**
   - โหลดจาก freesound.org
   - ใส่ใน AudioManager

3. ✅ **ปรับ Game Balance**
   - แก้ตัวเลขใน GameManager
   - ปรับ Recipe ingredients

4. ✅ **เพิ่ม Achievements**
   - เพิ่มใน AchievementManager

5. ✅ **ทำ Menu สวย**
   - ใส่ Background
   - ใส่ Animations

---

**พร้อมเล่นแล้ว! 🎮**

มีปัญหาอะไรดูใน `SETUP.md` หรือถามได้เลย
