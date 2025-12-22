# 🎮 Math Builder — Mobile Unity Educational Game

[Baca dalam Bahasa Indonesia](#bahasa-indonesia) | [Read in English](#english)

---

## POIN-POIN MATERI

* 📜 [Deskripsi Singkat](#deskripsi-singkat)
* 🧰 [Struktur Proyek](#struktur-proyek)
* ⚙️ [Teknologi & Arsitektur](#teknologi--arsitektur)
* 📆 [Komponen Inti](#komponen-inti)
* ⚖️ [Cara Instalasi](#cara-instalasi)
* 🔐 [Fitur Autentikasi & Database](#fitur-autentikasi--database)

---

<a name="bahasa-indonesia"></a>

## 🇮🇩 Bahasa Indonesia

<a name="deskripsi-singkat"></a>

### 📜 Deskripsi Singkat

**Math Builder** adalah game edukasi matematika berbasis Unity untuk platform mobile. Project ini menampilkan sistem pembelajaran interaktif dengan level-based progression, autentikasi user, dan integrasi Firebase Realtime Database untuk tracking progress siswa.

Fitur utama:
* Sistem autentikasi (Login/Register) dengan role-based access (Teacher/Student)
* Level progression system dengan unlock mechanism
* Firebase Realtime Database integration untuk data persistence
* Save data per level dengan tracking completion status
* Teacher dashboard untuk monitoring student progress
* Session management untuk tracking gameplay
* UI/UX interaktif dengan animasi dan visual feedback

---

<a name="struktur-proyek"></a>

### 🧰 Struktur Proyek

```
📁 Assets/MathBuilder/
  ├─ Scenes/                          → Unity scenes
  │   ├─ Login.unity                 → Login & registration scene
  │   ├─ MainMenuLevel.unity         → Student level selection menu
  │   ├─ MenuTeacher.unity           → Teacher dashboard
  │   └─ Level.unity                 → Main gameplay scene
  │
  ├─ Scripts/
  │   ├─ Auth/                       → Authentication logic
  │   │   └─ AuthManager.cs          → Handles login, register, session
  │   │
  │   ├─ Data Controller/            → Data management
  │   │   ├─ ConnectToDatabase.cs    → Firebase REST API wrapper
  │   │   ├─ DataController.cs       → Level data loader
  │   │   ├─ SeedDataLevel.cs        → Level seeding script
  │   │   ├─ SeedDataStudent.cs      → MainSession sync script
  │   │   ├─ LevelListController.cs  → Level unlock logic
  │   │   └─ LogoutData.cs           → Logout handler
  │   │
  │   ├─ Game Logic/                 → Gameplay controllers
  │   │   ├─ ControllerLevel.cs      → Main level controller
  │   │   ├─ ButtonNextLevel.cs      → Navigation handler
  │   │   └─ GoToScene.cs            → Scene transition
  │   │
  │   ├─ Models/                     → Data models
  │   │   ├─ UserData.cs             → User model
  │   │   ├─ SaveDataModel.cs        → Level save data
  │   │   ├─ SessionManager.cs       → Session tracking
  │   │   └─ LevelData.cs            → Level structure
  │   │
  │   ├─ UI/                         → UI controllers
  │   │   ├─ LoginUI.cs              → Login screen logic
  │   │   ├─ LevelItem.cs            → Level button component
  │   │   └─ LevelListGenerator.cs   → Dynamic level list
  │   │
  │   ├─ Teacher/                    → Teacher-specific features
  │   │   ├─ DashboardController.cs  → Dashboard stats
  │   │   ├─ CRUDTable.cs            → User management
  │   │   └─ TableSpawner.cs         → Table UI generator
  │   │
  │   └─ Managers/                   → System managers
  │       └─ UIManager.cs            → UI state management
  │
  └─ Prefabs/                        → Reusable game objects
```

---

<a name="teknologi--arsitektur"></a>

### ⚙️ Teknologi & Arsitektur

* **Engine:** Unity (version sesuai `ProjectSettings/ProjectVersion.txt`)
* **Bahasa:** C#
* **Database:** Firebase Realtime Database (REST API)
* **Authentication:** Custom auth dengan Firebase backend
* **UI Framework:** Unity UI (Canvas-based)
* **Data Persistence:** PlayerPrefs + Firebase
* **Architecture Pattern:** MVC-like (Model-View-Controller)

#### Arsitektur Database (Firebase)

```json
{
  "users": {
    "USER_ID": {
      "id": "USER_ID",
      "username": "student1",
      "email": "student@example.com",
      "role": "student",
      "createdAt": "timestamp"
    }
  },
  "MainSession": {
    "USER_ID": {
      "id": "USER_ID",
      "currentLevel": 2,
      "currentExp": 0,
      "lastActive": "timestamp"
    }
  },
  "SaveData": {
    "USER_ID": {
      "1": {
        "userId": "USER_ID",
        "level": 1,
        "isCompleted": true,
        "score": 5,
        "totalQuestions": 5,
        "completedAt": 1766435931
      }
    }
  },
  "levels": {
    "1": {
      "id": 1,
      "soal": [ /* question data */ ]
    }
  }
}
```

#### Flow Arsitektur

1. **Authentication Flow:**
   - User login/register → `AuthManager` → Firebase `users` table
   - Session saved to `PlayerPrefs` for persistence
   - Role-based navigation (Teacher → Dashboard, Student → Level Menu)

2. **Level Progression:**
   - Student selects level → `LevelItem` saves to `PlayerPrefs`
   - `ControllerLevel` loads level data from `DataController`
   - On completion → Save to `SaveData` + Update `MainSession`
   - `LevelListController` checks `SaveData` to unlock next levels

3. **Data Sync:**
   - `SeedDataStudent` runs every 1s to sync `MainSession` with `users`
   - Auto-creates session for new students
   - Auto-deletes orphaned sessions

---

<a name="komponen-inti"></a>

### 📆 Komponen Inti

#### Authentication & Session
* **`AuthManager.cs`** - Login, register, session management
* **`LoginUI.cs`** - Login screen UI controller
* **`SessionManager.cs`** - Local session tracking
* **`LogoutData.cs`** - Logout and data cleanup

#### Database & Data Management
* **`ConnectToDatabase.cs`** - Firebase REST API wrapper
  - `GetUsers()`, `GetUserLevel()`, `SetUserLevel()`
  - `GetLevelSaveData()`, `SaveLevelData()`
  - `GetAllUserSaveData()`
* **`DataController.cs`** - Level data loader and cache
* **`SeedDataLevel.cs`** - Populate initial level data
* **`SeedDataStudent.cs`** - Auto-sync MainSession with users

#### Gameplay
* **`ControllerLevel.cs`** - Main level controller
  - Load questions, handle answers
  - Save completion data
  - Update MainSession on progression
* **`ButtonNextLevel.cs`** - Level navigation
* **`LevelItem.cs`** - Level button with lock/unlock state

#### UI & Level Selection
* **`LevelListController.cs`** - Manages level unlock states
  - Fetches SaveData from Firebase
  - Unlocks levels based on completion
* **`LevelListGenerator.cs`** - Dynamically generates level buttons

#### Teacher Features
* **`DashboardController.cs`** - Display student statistics
* **`CRUDTable.cs`** - User management (Create, Read, Update, Delete)
* **`TableSpawner.cs`** - Dynamic table UI generation

---

<a name="cara-instalasi"></a>

### ⚖️ Cara Instalasi

#### 1. Clone Repository
#### 2. Setup Firebase

1. Buat project di [Firebase Console](https://console.firebase.google.com/)
2. Enable **Realtime Database**
3. Set database rules (untuk development):

```json
{
  "rules": {
    ".read": true,
    ".write": true
  }
}
```

4. Copy Firebase Realtime Database URL
5. Update URL di `ConnectToDatabase.cs`:

```csharp
private string firebaseUrl = "https://YOUR-PROJECT.firebaseio.com/";
```

#### 3. Buka di Unity

1. Buka Unity Hub
2. Pilih "Open Project" → Arahkan ke folder `Math-Builder`
3. Pastikan Unity version sesuai dengan `ProjectSettings/ProjectVersion.txt`

#### 4. Setup Scene

1. Buka scene `Assets/MathBuilder/Scenes/Login.unity`
2. Pastikan semua script reference tidak missing
3. Test play di Editor

#### 5. Build untuk Mobile

**Android:**
```powershell
# Via Unity Editor: File → Build Settings → Android → Build
```

**iOS:**
```powershell
# Via Unity Editor: File → Build Settings → iOS → Build
```

#### 6. Seed Initial Data (Optional)

1. Attach `SeedDataLevel.cs` ke GameObject di scene
2. Call `SeedAllLevels()` untuk populate level data
3. Attach `SeedDataStudent.cs` untuk auto-sync MainSession

---

<a name="fitur-autentikasi--database"></a>

### 🔐 Fitur Autentikasi & Database

#### User Roles

* **Student:**
  - Access level selection menu
  - Play levels and track progress
  - View unlocked levels based on completion

* **Teacher:**
  - Access dashboard with statistics
  - View all students and their progress
  - Manage users (CRUD operations)

#### Data Persistence

* **Local (PlayerPrefs):**
  - Session data
  - Current level selection
  - Remember login

* **Remote (Firebase):**
  - User accounts
  - Level progress (SaveData)
  - Current unlocked level (MainSession)
  - Level questions and answers

#### Security Notes

⚠️ **IMPORTANT:** Current Firebase rules allow public read/write for development. For production:

```json
{
  "rules": {
    "users": {
      "$uid": {
        ".read": "auth != null && auth.uid == $uid",
        ".write": "auth != null && auth.uid == $uid"
      }
    },
    "MainSession": {
      "$uid": {
        ".read": "auth != null",
        ".write": "auth != null && auth.uid == $uid"
      }
    },
    "SaveData": {
      "$uid": {
        ".read": "auth != null",
        ".write": "auth != null && auth.uid == $uid"
      }
    }
  }
}
```

---

## 🇬🇧 English

### 📜 Overview

**Math Builder** is a Unity-based mobile educational math game featuring level-based progression, user authentication, and Firebase Realtime Database integration for student progress tracking.

Key features:
* Authentication system (Login/Register) with role-based access (Teacher/Student)
* Level progression with unlock mechanism
* Firebase Realtime Database integration
* Per-level save data with completion tracking
* Teacher dashboard for monitoring student progress
* Session management for gameplay tracking

### 🧰 Project Structure

See [Indonesian version](#struktur-proyek) for detailed folder structure.

### ⚙️ Tech Stack

* **Engine:** Unity
* **Language:** C#
* **Database:** Firebase Realtime Database (REST API)
* **Authentication:** Custom auth with Firebase backend
* **UI:** Unity UI (Canvas-based)
* **Persistence:** PlayerPrefs + Firebase

### 📆 Core Components

* **Authentication:** `AuthManager.cs`, `LoginUI.cs`, `SessionManager.cs`
* **Database:** `ConnectToDatabase.cs`, `DataController.cs`
* **Gameplay:** `ControllerLevel.cs`, `LevelItem.cs`
* **Level Management:** `LevelListController.cs`, `SeedDataStudent.cs`
* **Teacher Tools:** `DashboardController.cs`, `CRUDTable.cs`

### ⚖️ Setup

1. Clone repository
2. Setup Firebase Realtime Database
3. Update Firebase URL in `ConnectToDatabase.cs`
4. Open project in Unity Hub
5. Run `Login.unity` scene

See [Indonesian installation guide](#cara-instalasi) for detailed steps.

---

> 📝 **Note:** This project uses Firebase Realtime Database for backend. Make sure to configure proper security rules before deploying to production.

> 🌟 For questions or contributions, please open an issue or pull request on GitHub.
