# WeatherApp

**Prerequisites**
- **.NET SDK:** .NET 10.0 SDK (TargetFramework: `net10.0`). Install from https://dotnet.microsoft.com/.
- **IDE (backend):** Latest Visual Studio / JetBrains Rider / Visual Studio Code with the C# extension.
- **Android Studio:** Latest stable Android Studio.
- **Java JDK:** Java 11.
- **Android SDK:** Install API level 36 (compileSdk/targetSdk = 36) via Android Studio SDK Manager.

**Quick overview**
- Backend: `backend/WeatherAppBackend` (ASP.NET Web API using EF Core InMemory for runtime data)
- Android client: `android/` (Jetpack Compose, Retrofit for API calls)

**Run the backend**
1. Open the WeatherAppBackend.sln with your preferred C# IDE
2. Run the http launch profile

**Run the Android app**
1. Open Android Studio and select `Open an existing project` → choose the `android/` folder.
2. Let Gradle sync and install the required SDK components.
3. Run the app on an emulator (ensure emulator uses API 26+; recommended API 36) or a connected device.