# Unity Cloud Build - ไม่ต้อง Xcode!

## ข้อดี
- ✅ ไม่ต้องติดตั้ง Xcode (ประหยัด 40GB)
- ✅ Build บน Cloud ของ Unity
- ✅ ได้ .ipa ติดตั้งบน iPhone ได้ทันที
- ✅ ฟรีสำหรับ Personal License

## ขั้นตอนที่ 1: สมัคร Unity ID
https://id.unity.com

## ขั้นตอนที่ 2: เปิดใช้ Cloud Build
1. ไปที่ https://dashboard.unity3d.com
2. เลือกโปรเจค (สร้างใหม่ถ้ายังไม่มี)
3. เมนูซ้าย → Cloud Build → Configure

## ขั้นตอนที่ 3: เชื่อม GitHub Repo
```
1. Cloud Build → Source Control
2. เลือก GitHub
3. Authorize Unity เข้าถึง repo tay1862/happy-island
4. เลือก branch: main
```

## ขั้นตอนที่ 4: ตั้งค่า Build Target
```
Target Platform: iOS
Unity Version: 2022.3.20f1
Build Target: iOS
Auto-build: เปิด (จะ build ทุกครั้งที่ push)
```

## ขั้นตอนที่ 5: ตั้งค่า Provisioning (สำคัญ!)

### ถ้ามี Apple Developer Account ($99/ปี):
```
1. ไปที่ developer.apple.com
2. สร้าง App ID: com.yourcompany.happyisland
3. สร้าง Provisioning Profile (Distribution → Ad Hoc)
4. Download .mobileprovision และ .p12 certificate
5. Upload ทั้งสองไฟล์ใน Unity Cloud Build
```

### ถ้าไม่มี Apple Developer Account (ใช้ Free Provisioning):
```
1. Cloud Build → iOS Credentials
2. เลือก "Use Unity's free provisioning"
3. จำกัด: ติดตั้งได้เฉพาะเครื่องที่เคยลงผ่าน Xcode มาก่อน
```

## ขั้นตอนที่ 6: รอ Build
- กด "Start Build"
- รอ 10-20 นาที
- ดาวน์โหลด .ipa

## ขั้นตอนที่ 7: ติดตั้งบน iPhone (ไม่มี Xcode)

### วิธีที่ 1: TestFlight (ต้องมี Apple Dev Account)
```
1. Cloud Build → Distribute
2. เลือก TestFlight
3. เพิ่ม email ของคุณเป็น tester
4. รอ email เชิญ
5. เปิด TestFlight app บน iPhone
6. ติดตั้งเกม
```

### วิธีที่ 2: Diawi (ง่ายสุด - ไม่ต้อง Xcode)
```
1. ไปที่ https://www.diawi.com
2. Upload ไฟล์ .ipa
3. รอสักครู่
4. ได้ลิงก์ (เช่น https://i.diawi.com/xxxxx)
5. เปิดลิงก์บน iPhone Safari
6. กด Install
7. Settings → General → VPN & Device Management → Trust
```

### วิธีที่ 3: App Center (Microsoft)
```
1. ไปที่ https://appcenter.ms
2. สร้าง account
3. Create New App
4. Upload .ipa ที่ได้จาก Unity Cloud Build
5. เชิญตัวเองเป็น tester
6. เปิดลิงก์บน iPhone แล้วติดตั้ง
```

## 🚀 สรุปขั้นตอนเร็วสุด (ไม่มี Xcode)

1. **สมัคร Unity Cloud Build** (ฟรี)
2. **เชื่อม GitHub repo**
3. **ตั้งค่า Build iOS**
4. **รอ 15 นาที**
5. **Download .ipa**
6. **Upload ไป Diawi.com**
7. **เปิดลิงก์บน iPhone → Install**

**เวลารวม: ~30 นาที**

---

## ⚠️ ข้อจำกัด Free Provisioning

- ติดตั้งได้บน device จำกัด (ต้อง register UDID)
- App จะหมดอายุใน 7 วัน (ต้อง reinstall)
- ไม่มี TestFlight
- ต้องใช้ลิงก์ภายนอก (Diawi, App Center)

## 💡 ถ้าจะจริงจังแนะนำ

ซื้อ **Apple Developer Account $99/ปี** ถ้า:
- อยากลงบน iPhone หลายเครื่อง
- อยากแจกจ่ายง่าย
- ไม่อยาก reinstall ทุก 7 วัน
- อยากขึ้น TestFlight

---

## 🆚 เปรียบเทียบ: ใช้ Xcode vs ไม่ใช้ Xcode

| | ใช้ Xcode | ไม่ใช้ Xcode (Cloud Build) |
|---|-----------|---------------------------|
| **พื้นที่** | ใช้ 40GB | ใช้ 0GB |
| **เวลา setup** | 30 นาที | 15 นาที |
| **ความยาก** | กลาง | ง่าย |
| **ค่าใช้จ่าย** | ฟรี | ฟรี (มีข้อจำกัด) |
| **ข้อจำกัด** | ไม่มี | App หมดอายุ 7 วัน |

---

**แนะนำ:** ถ้าแค่ทดสอบ → ใช้ **Unity Cloud Build + Diawi** (ฟรี)  
**ถ้าจริงจัง** → ซื้อ **Apple Developer + TestFlight**
