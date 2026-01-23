# thaibev-assignment-03


โปรเจกต์นี้เป็นตัวอย่าง Web Application สำหรับอนุมัติ / ไม่อนุมัติรายการ (Approve / Reject)<br>
> ⚠️ **Note**
> 
> ในระบบจริง (Production) ไม่ควร hard-code หรือ commit Connection String ลงใน source code  
> ควรจัดเก็บไว้ในที่ปลอดภัย เช่น Environment Variables, Secret Manager หรือ Key Vault  
> 
> สำหรับโปรเจกต์นี้ การกำหนด Connection String ไว้ในไฟล์ configuration  
> เป็นไปเพื่อความสะดวกในการทดสอบและประเมินผล (Assignment purpose only)

## 🚀 How to Run the Project
```bash
git clone https://github.com/supanat1995/thaibev-assignment-03 
cd thaibev-assignment-03
```

```bash
docker compose up -d --build
```

<br>ถ้าต้องการเล่นใหม่อีกครั้งเนื่องจากไม่มี feature create task

```bash
docker compose down -v
```

## 🧩 Technology Stack

**Frontend**
- Angular (Standalone Components)
- Tailwind CSS
- DaisyUI
- TypeScript

**Backend**
- ASP.NET Core Web API (.NET 10)
- Entity Framework Core
- SQL Server
- Clean Architecture (Application / Infrastructure / Web)


