# Backend Integration Guide - ADHD PRO API

## ✅ Changes Made for 100% Flutter Compatibility

### 1. **Task Model Updates**
Added the following fields to match Flutter app expectations:
- `Type` (string): task type (image, button, checklist, robot)
- `ProofImageUrl` (string): URL for uploaded proof images
- `AiResponse` (string): AI verification response
- `RobotAction` (string): specific robot action for the task
- `CompletedAt` (DateTime?): timestamp when task was completed

### 2. **New API Endpoints**

#### Robot Endpoints
- `POST /api/robot/notify` - Notify robot about new task
- `GET /api/robot/status` - Get robot current status

#### Task Endpoints (Added)
- `POST /api/tasks/{id}/submit` - Submit task completion with optional image
- `GET /api/tasks/{id}/verification` - Get AI verification result for task
- `PUT /api/tasks/{id}` - Update existing task
- `DELETE /api/tasks/{id}` - Delete task

### 3. **Auth Response Updates**
`AuthResponseDto` now includes:
- `has_child_profile` (bool)
- `child_id` (int?)
- `child_name` (string?)

### 4. **JSON Serialization**
All DTOs now use **snake_case** for JSON property names to match Flutter conventions:
- `due_date` instead of `dueDate`
- `child_id` instead of `childId`
- `proof_image_url` instead of `proofImageUrl`
- etc.

## 📋 Migration Steps

### Step 1: Run Database Migration
Execute the SQL script to add new columns to Tasks table:
```bash
sqlcmd -S your_server -d ADHD_PRO_DB -i AddTaskColumns_Migration.sql
```

Or run the migration using Entity Framework:
```bash
dotnet ef migrations add AddTaskNewFields
dotnet ef database update
```

### Step 2: Build the Project
```bash
cd ADHD_PRO
dotnet build
```

### Step 3: Run the Backend
```bash
dotnet run
```

The API will be available at: `https://localhost:5001` or `http://localhost:5000`

## 🔧 Flutter App Configuration

Update `lib/config/api_config.dart`:
```dart
static const bool USE_MOCK = false;  // ✅ Switch to real API
static const String BASE_URL = 'https://your-domain.com/api';  // ✅ Your backend URL
```

## 📝 API Endpoints Reference

### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login user

### Tasks
- `GET /api/tasks/child/{childId}` - Get all tasks for a child
- `GET /api/tasks/{id}` - Get specific task
- `POST /api/tasks` - Create new task
- `PUT /api/tasks/{id}` - Update task
- `DELETE /api/tasks/{id}` - Delete task
- `POST /api/tasks/{id}/submit` - Submit task with image
- `GET /api/tasks/{id}/verification` - Get verification result

### Robot
- `POST /api/robot/notify` - Notify robot about task
- `GET /api/robot/status` - Get robot status

### Children
- `GET /api/children` - Get all children for current user
- `GET /api/children/{id}` - Get specific child
- `POST /api/children` - Add new child
- `PUT /api/children/{id}` - Update child
- `DELETE /api/children/{id}` - Delete child

## 🧪 Testing

### Test with Postman/Insomnia

1. **Register User**
```json
POST /api/auth/register
{
  "username": "test_user",
  "email": "test@example.com",
  "password": "Test@123",
  "full_name": "Test User"
}
```

2. **Login**
```json
POST /api/auth/login
{
  "username_or_email": "test@example.com",
  "password": "Test@123"
}
```

3. **Create Task**
```json
POST /api/tasks
Authorization: Bearer <your_token>
{
  "child_id": 1,
  "title": "Clean your room",
  "description": "Make your bed and organize toys",
  "due_date": "2025-11-23T10:00:00Z",
  "priority": "high",
  "type": "image",
  "robot_action": "remind"
}
```

## 🔒 Security Notes

1. All endpoints (except auth) require JWT Bearer token
2. Users can only access their own children and tasks
3. File uploads are validated and stored in `wwwroot/uploads`

## 📊 Database Schema Changes

```sql
ALTER TABLE Tasks ADD Type NVARCHAR(50) DEFAULT 'image';
ALTER TABLE Tasks ADD ProofImageUrl NVARCHAR(500) NULL;
ALTER TABLE Tasks ADD AiResponse NVARCHAR(MAX) NULL;
ALTER TABLE Tasks ADD RobotAction NVARCHAR(100) NULL;
ALTER TABLE Tasks ADD CompletedAt DATETIME2 NULL;
```

## ⚠️ Important Notes

1. **Mock Data**: The backend is production-ready but AI verification and robot status are currently mocked
2. **File Storage**: Configure proper cloud storage (Azure Blob, AWS S3) for production
3. **CORS**: Update CORS policy in `Program.cs` to allow your Flutter app domain
4. **Connection String**: Update database connection string in `appsettings.json`

## 🚀 Production Deployment

1. Update `appsettings.Production.json` with real values
2. Configure HTTPS certificate
3. Set up proper logging (Serilog, Application Insights)
4. Enable rate limiting and request throttling
5. Configure CDN for static file serving

## 🐛 Troubleshooting

**Issue**: 401 Unauthorized errors
- **Solution**: Verify JWT token is being sent in Authorization header

**Issue**: 404 on endpoints
- **Solution**: Check that base URL includes `/api` prefix

**Issue**: Image upload fails
- **Solution**: Ensure `wwwroot/uploads` directory exists and has write permissions

## 📞 Support

For issues or questions, check the code comments or refer to Flutter app documentation.

---

**Last Updated**: 2025-11-22  
**Backend Version**: 2.0 (Flutter-Compatible)  
**API Version**: v1
