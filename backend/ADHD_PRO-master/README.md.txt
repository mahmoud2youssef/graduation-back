# ADHD Pro – Backend API Documentation  
**كامل وجاهز للربط مع Flutter / React Native / Robot**

الـ Base URL (غيّر البورت لو عندك مختلف):  
**https://localhost:7225**

مهم جدًا: كل الطلبات بعد اللوجين لازم تبعت في الـ Header:
```http
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.xxxxxxxxxxxx

Register
POST /api/auth/register
Content-Type: application/json
Body (Raw JSON):
JSON{
  "username": "ahmed2025",
  "email": "ahmed@gmail.com",
  "password": "123456",
  "fullName": "أحمد محمد علي",
  "phoneNumber": "01012345678"
}
الرد الناجح (200):
JSON{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.xxxxxxxxxxxxxxxxx",
  "user": { "id": 1, "username": "ahmed2025", ... }
}
احفظ الـ token في SharedPreferences أو secure storage

2. تسجيل الدخول (Login)
httpPOST /api/auth/login
Body:
JSON{
  "usernameOrEmail": "ahmed2025",
  "password": "123456"
}
نفس الرد زي Register → خد الـ token

3. إضافة طفل جديد (مع صورة)
httpPOST /api/children
Authorization: Bearer <token>
Content-Type: multipart/form-data
Form Data:

الرد:
JSON{
  "id": 1,
  "name": "يوسف",
  "profilePicture": "/uploads/abc123.jpg"
}

4. جلب كل الأطفال الخاصة بالأب
httpGET /api/children
Authorization: Bearer <token>
الرد:
JSON[
  {
    "id": 1,
    "name": "يوسف",
    "age": 8,
    "profilePicture": "https://localhost:7225/uploads/abc123.jpg"
  }
]

5. إنشاء مهمة جديدة + خطوات
httpPOST /api/tasks
Authorization: Bearer <token>
Content-Type: application/json
Body:
JSON{
  "childId": 1,
  "title": "تحضير شنطة المدرسة",
  "description": "مهمة يومية صباحية",
  "dueDate": "2025-12-01T08:00:00",
  "priority": "high",
  "steps": [
    { "stepNumber": 1, "description": "افتح الشنطة", "durationSeconds": 15 },
    { "stepNumber": 2, "description": "حط الكتب", "durationSeconds": 30 },
    { "stepNumber": 3, "description": "حط الزمزمية", "durationSeconds": 20 },
    { "stepNumber": 4, "description": "قفل الشنطة", "durationSeconds": 10 }
  ]
}
الرد: ID المهمة (مثلاً 5)

6. جلب مهام الطفل
httpGET /api/tasks/child/1
Authorization: Bearer <token>
يرجع كل المهام + الخطوات + الحالة

7. تحديث حالة خطوة (الروبوت هو اللي بيستخدم ده!)
httpPATCH /api/tasksteps/7/status
Authorization: Bearer <token>
Content-Type: application/json
Body (نص واحد فقط):
JSON"completed"
أو "in_progress" أو "skipped"

8. تسجيل تفاعل من الروبوت (كل ثانية أو كل خطوة)
httpPOST /api/interactions
Authorization: Bearer <token>
Content-Type: application/json
Body:
JSON{
  "childId": 1,
  "taskId": 5,
  "stepId": 7,
  "interactionType": "voice",
  "engagementLevel": 0.87,
  "durationSeconds": 35,
  "outcome": "success",
  "notes": "كان مبسوط جدًا"
}

9. توليد تقرير (يومي – أسبوعي – شهري)
httpPOST /api/children/1/reports/generate
Authorization: Bearer <token>
Body:
JSON{
  "reportType": "daily"
}
أو "weekly" أو "monthly"
الرد (تحفة):
JSON{
  "summary": "تم إكمال 6 من أصل 8 خطوات بنجاح. متوسط التفاعل 82%",
  "statsJson": "{...}",
  "createdAt": "2025-11-22T18:30:00"
}

10. جلب كل التقارير السابقة
httpGET /api/children/1/reports
Authorization: Bearer <token>
يرجع لستة كاملة بالتقارير

11. باقي الـ Endpoints المهمة
اGET/api/users/me
بيانات الأب الحالي
PUT/api/children/1تعديل بيانات الطفل+صورة جديدة
 
 DELETE/api/children/حذف طفل معين
 
المحتوى التعليمي (نصائح، فيديوهات)GET/api/recommendations/child
/1توصيات مخصصة (قابلة للتطوير)