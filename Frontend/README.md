#  CoursePlatform
### Denis Prokhorenko s31140



### 1. Frontend Setup


Open `config.js` and specify port where your api located.

- **Install Dependencies & Run**
  ```bash
  npm install
  npm run dev
  
### 2. Backend Setup
   

Create **appsettings.json**

In the root of the backend project, create an appsettings.json file with the following content (replace placeholders with your own values)

```json
{
    "ConnectionStrings": {
    "DefaultConnection": "server=localhost;port=3306;uid=root;pwd=your_password;database=course_platform_db;"
    },
    "AppSettings": {
    "Token": "Your_Super_Secret_Key_At_Least_32_Characters_Long",
    "Issuer": "http://localhost:5221",
    "Audience": "http://localhost:5173"
    },
    "Logging": {
    "LogLevel": {
    "Default": "Information",
    "Microsoft.AspNetCore": "Warning"
    }
    },
    "AllowedHosts": "*"
}
```
# 3 NuGets setup

```bash
    dotnet restore
```

# 4 Database Initialization
   The project uses Entity Framework Core with models for Person, Course, Lesson, and Enrollment.

run following in root /CoursePlatform :

```bash
    dotnet ef migrations add InitialCreate
    dotnet ef database update
```