using System;

/// <summary>
/// Enum untuk role user dalam sistem
/// </summary>
public enum UserRole
{
    None = 0,
    Student = 1,
    Teacher = 2
}

/// <summary>
/// Model data untuk menyimpan informasi user
/// </summary>
[Serializable]
public class UserData
{
    public string id;
    public string username;
    public string email;
    public string role; // Changed from UserRole to string to match Firebase JSON "student"/"teacher"
    public string token;
    public string createdAt;

    public UserData()
    {
        id = "";
        username = "";
        email = "";
        role = "";
        token = "";
        createdAt = "";
    }

    public UserData(string id, string username, UserRole roleEnum)
    {
        this.id = id;
        this.username = username;
        this.role = roleEnum == UserRole.Teacher ? "teacher" : "student";
        this.email = "";
        this.token = "";
        this.createdAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
    }

    public bool IsLoggedIn()
    {
        return !string.IsNullOrEmpty(token) && !string.IsNullOrEmpty(role);
    }

    public bool IsTeacher()
    {
        return role == "teacher";
    }

    public bool IsStudent()
    {
        return role == "student";
    }
}

/// <summary>
/// Response model dari API login
/// </summary>
[Serializable]
public class LoginResponse
{
    public bool success;
    public string message;
    public UserData user;
    public string token;
}

/// <summary>
/// Response model dari API register
/// </summary>
[Serializable]
public class RegisterResponse
{
    public bool success;
    public string message;
    public UserData user;
}

/// <summary>
/// Request model untuk login
/// </summary>
[Serializable]
public class LoginRequest
{
    public string username;
    public string password;

    public LoginRequest(string username, string password)
    {
        this.username = username;
        this.password = password;
    }
}

/// <summary>
/// Request model untuk register
/// </summary>
[Serializable]
public class RegisterRequest
{
    public string username;
    public string email;
    public string password;
    public string role; // "student" atau "teacher"

    public RegisterRequest(string username, string email, string password, UserRole role)
    {
        this.username = username;
        this.email = email;
        this.password = password;
        this.role = role == UserRole.Teacher ? "teacher" : "student";
    }
}
