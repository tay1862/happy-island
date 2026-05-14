# วิธีใช้ GitHub Actions Build (แนะนำ)

## ขั้นตอนที่ 1: Push โปรเจคไป GitHub

```bash
# 1. สร้าง repository บน GitHub (ชื่อ HappyIsland หรืออะไรก็ได้)
# 2. Push โปรเจค

cd /Users/aphilack/Documents/tay-game/HappyIsland
git init
git add .
git commit -m "Initial commit"
git remote add origin https://github.com/YOUR_USERNAME/HappyIsland.git
git push -u origin main
```

## ขั้นตอนที่ 2: ตั้งค่า Unity License

1. ไปที่ https://github.com/YOUR_USERNAME/HappyIsland/settings/secrets/actions
2. เพิ่ม New Repository Secrets:

```
UNITY_EMAIL = your-unity-account@email.com
UNITY_PASSWORD = your-unity-password
UNITY_LICENSE = (ขั้นตอนด้านล่าง)
```

### วิธีเอา UNITY_LICENSE:
```bash
# บนเครื่องที่มี Unity
/Applications/Unity/Hub/Editor/2022.3.20f1/Unity.app/Contents/MacOS/Unity \
  -quit \
  -batchmode \
  -nographics \
  -username your@email.com \
  -password yourpassword \
  -logFile /dev/stdout \
  -manualLicenseFile -
```

หรือใช้ **game-ci** มีวิธี activation ง่ายกว่า:
https://game.ci/docs/github/activation

## ขั้นตอนที่ 3: รัน Build

1. ไปที่ https://github.com/YOUR_USERNAME/HappyIsland/actions
2. กด "Build Happy Island" workflow
3. กด "Run workflow"
4. รอ 10-15 นาที
5. ดาวน์โหลด artifacts ที่สร้าง

## ขั้นตอนที่ 4: Deploy ไป VPS

```bash
# ดาวน์โหลด Linux Server artifact
# แตกไฟล์แล้วส่งไป VPS

scp Linux-Server.zip root@217.216.75.64:/opt/happy-island/

# SSH เข้าไป deploy
ssh root@217.216.75.64
cd /opt/happy-island
unzip Linux-Server.zip
docker-compose up -d
```

## ข้อดีของ GitHub Actions

✅ **ฟรี** - ใช้ได้ 2000 นาที/เดือน (พอสำหรับ build หลายสิบครั้ง)
✅ **ไม่ต้องติดตั้ง Unity** บนเครื่องคุณ
✅ **Build ทั้งหมดพร้อมกัน** - Android, iOS, Linux Server
✅ **ได้ artifact ที่แน่ใจว่าทำงานได้** - เพราะ build จากสภาพแวดล้อมสะอาด

## ขั้นตอนที่ 5: ทดสอบบน iPhone

```bash
# 1. ดาวน์โหลด iOS artifact จาก GitHub Actions
# 2. แตกไฟล์
# 3. เปิด .xcodeproj ใน Xcode
# 4. Connect iPhone
# 5. กด Run (ต้องมี Apple Developer account หรือใช้ Free provisioning)
```

---

## 🚀 สรุปขั้นตอนรวดเร็ว

1. **สร้าง GitHub Repo** → Push โปรเจค
2. **เพิ่ม Unity Secrets** → 3 secrets
3. **กด Run Workflow** → รอ 15 นาที
4. **ดาวน์โหลด Artifacts** → Android, iOS, Server
5. **Deploy Server** → ส่ง Linux build ไป VPS
6. **Test บน iPhone** → เปิด Xcode project

**ทั้งหมดใช้เวลา ~20 นาที ไม่ต้องติดตั้ง Unity บนเครื่อง!**
