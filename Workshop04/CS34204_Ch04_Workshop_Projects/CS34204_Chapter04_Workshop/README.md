# CS34204 — Workshop บทที่ 4

Student Score Processing | W01–W16 | 120 นาที

## เตรียมเครื่อง
ติดตั้ง VS Code และ .NET SDK ที่รองรับ net8.0 (แนะนำ SDK 8.0) ตรวจด้วย `dotnet --list-sdks` และ `dotnet --version` ก่อนเริ่มกิจกรรม หากใช้ SDK รุ่นอื่นให้ตรวจว่ารองรับ target framework และมี targeting pack ที่จำเป็น

## เริ่มปฏิบัติ
1. แตก ZIP ก่อนเปิดโฟลเดอร์ใน VS Code
2. เปิด `01_Starter` ด้วย File > Open Folder
3. เปิด Terminal แล้วใช้ `dotnet run`
4. ทำกิจกรรมตาม W01–W16 โดยแต่ละ W02–W15 เป็นตัวอย่างอิสระ ให้แทนที่ Program.cs ทั้งไฟล์ด้วยโค้ดของขั้นตอนนั้นเมื่อเริ่มขั้นใหม่ ไม่วาง Main หลายชุดต่อท้ายกัน
5. หากตามไม่ทัน ให้เปิดโฟลเดอร์ `02_StageCode/Wxx` โดยตรง แล้วรัน `dotnet run` และอ่าน ExpectedOutput.txt
6. W15 เปิด `03_Completed` หรือ `02_StageCode/W15` แล้วกรอกคะแนนตามโจทย์ W16

## หมายเหตุ
- W01 เป็นการเตรียมเครื่องและเปิด Starter; W16 ใช้ Completed และกรณีทดสอบ จึงไม่มีโปรเจกต์ซ้ำสำหรับสองขั้นนี้
- W02 แสดงสถานะหลังแก้ข้อความแล้ว ส่วน Starter แสดงข้อความก่อนแก้
- โค้ดทั้งหมดใช้ Traditional Main ไม่ใช้ top-level statements, var หรือ LINQ
- ผลทศนิยมใน ExpectedOutput ใช้จุดตามตัวอย่างในร่าง; Culture ของเครื่องอาจแสดงผลต่างกัน
- ไฟล์ ExpectedOutput และ TestCases เป็นผลที่คาดหวัง ไม่ใช่ผลรันจริง
- การทดสอบอัตโนมัติบนเครื่องผู้สอน (ต้องมี Python 3 และ .NET SDK): `python 04_TestCases/verify.py` จากโฟลเดอร์หลัก โปรแกรมจะ build/run แต่ละโปรเจกต์และเขียน runtime_report.json
- ยังไม่ได้คอมไพล์ในสภาพแวดล้อมจัดทำไฟล์ เนื่องจากไม่มี .NET SDK

## แผนกิจกรรม
| ขั้น | เนื้อหา | นาที |
|---|---|---:|
| W01 | เปิด Starter | 5 |
| W02 | รัน Starter | 5 |
| W03 | Array และ for | 8 |
| W04 | แก้ไขและ foreach | 7 |
| W05 | Sum / Average | 10 |
| W06 | Max / Min | 10 |
| W07 | Linear Search / Clone / Sort | 8 |
| W08 | Two-dimensional Array | 10 |
| W09 | Jagged Array | 10 |
| W10 | Add / AddRange / Insert | 7 |
| W11 | Remove / Search / Sort | 8 |
| W12 | Array / List conversion | 6 |
| W13 | String normalization | 8 |
| W14 | Split / TryParse / Join | 8 |
| W15 | Completed | 5 |
| W16 | Test cases | 5 |
| รวม | | 120 |
