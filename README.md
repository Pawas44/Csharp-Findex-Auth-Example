# FindexAuth - C# WinForms Example

Welcome to the **FindexAuth C# SDK Example**. This project demonstrates how to integrate the robust `FindexAuth.cs` SDK into a modern C# WinForms application. 

FindexAuth provides a secure, military-grade authentication and licensing system for your software, mirroring the simplicity and reliability of platforms like KeyAuth and CloudAuth.

## Features
- **Plug & Play SDK:** Drop `FindexAuth.cs` into your project and you're ready to go.
- **Synchronous & Thread-Safe:** The SDK uses a robust `WebClient` under the hood. It avoids complex asynchronous nightmares and works perfectly inside `Task.Run` for smooth UI performance.
- **Hardware Binding (HWID):** Automatically locks licenses to specific devices.
- **Heartbeat System:** Background session validation ensures users are kicked instantly if their subscription expires or they get banned.
- **Secure Transport:** Enforces TLS 1.2 and modern User-Agent strings to easily bypass standard hosting firewalls (like Hostinger/Cloudflare).

## Project Structure
```text
├── Findexauthc#exaple/
│   ├── FindexAuth.cs          <-- The core SDK. Do not modify this file.
│   ├── FormAh.cs              <-- The main UI Login Form.
│   ├── Program.cs             <-- Application entry point.
│   └── ...
```

## Getting Started

### 1. Configure Your App Credentials
Open your main form (e.g., `FormAh.cs`) and initialize the FindexAuth API with the credentials from your Developer Dashboard:

```csharp
// Replace with your actual App Name, Secret, Version, and Server URL
private static string APP_NAME = "My App Name"; 
private static string APP_SECRET = "your_app_secret_here";
private static string APP_VER = "1.0";
private static string SERVER_URL = "https://findexauth.online"; 

public static FindexAuth.api Auth = new FindexAuth.api(APP_NAME, "", APP_SECRET, APP_VER, SERVER_URL);
```

### 2. Initialize the Connection
When your application loads (e.g., in `Form_Load`), initialize the connection on a background thread so the UI doesn't freeze:

```csharp
await Task.Run(() => Auth.init());

if (!Auth.response.success) {
    MessageBox.Show("Failed to connect to FindexAuth Server!");
    Environment.Exit(0);
}
```

### 3. Handle Login
To log a user in, call `Auth.login` on a background thread:

```csharp
private async void loginBtn_Click(object sender, EventArgs e)
{
    string username = userTextbox.Text;
    string password = passTextbox.Text;

    loginBtn.Text = "LOGGING IN...";
    loginBtn.Enabled = false;

    // Run login off the UI thread
    await Task.Run(() => Auth.login(username, password));

    if (Auth.response.success)
    {
        // Start heartbeat to check session every 30 seconds
        Auth.StartHeartbeat(30);

        MessageBox.Show("Welcome, " + Auth.user_data.username);
        
        // Hide login form and show Main form
        this.Hide();
        new MainForm().Show();
    }
    else
    {
        MessageBox.Show(Auth.response.message, "Login Failed");
    }

    loginBtn.Text = "LOGIN";
    loginBtn.Enabled = true;
}
```

### 4. License Key Only (Optional)
If your app only uses license keys (no usernames/passwords), use `Auth.license(key)` instead of login. 

## Migrating from KeyAuth
If you are migrating an existing application from KeyAuth, the transition is seamless and takes less than 2 minutes.

1. **Remove KeyAuth:** Delete the old `KeyAuth.cs` file from your project.
2. **Add FindexAuth:** Drop `FindexAuth.cs` into your project in its place.
3. **Update Initialization:**
   Change your old `KeyAuthApp` code to use `FindexAuth.api`:
   ```csharp
   public static FindexAuth.api Auth = new FindexAuth.api("MyApp", "OwnerID", "Secret", "1.0", "https://findexauth.online");
   ```
4. **Update API Calls:** The method names are virtually identical!
   - `KeyAuthApp.login(username, password);` ➔ `Auth.login(username, password);`
   - `KeyAuthApp.register(username, password, key);` ➔ `Auth.register_key(key, username, password);`
   - `KeyAuthApp.license(key);` ➔ `Auth.license(key);`
   - `KeyAuthApp.check();` ➔ `Auth.StartHeartbeat(30);` (This runs in the background automatically!)
5. **No External DLLs:** FindexAuth uses native .NET `WebClient` under the hood. You don't need any bulky external DLLs, NuGet packages, or Newtonsoft.Json!

## Requirements
- Visual Studio 2022 (or newer)
- .NET Framework 4.7.2 or higher
- An active application on the FindexAuth platform

## Troubleshooting
- **Cannot connect to auth server:** Ensure your `APP_SECRET` and `APP_NAME` match exactly what is shown in your FindexAuth dashboard. Ensure `SERVER_URL` is correct without a trailing slash (e.g., `https://findexauth.online`).
- **UI Freezes during login:** Always wrap FindexAuth network calls inside `await Task.Run(() => ...)` when calling from a WinForms button click event.

---
*Built with ❤️ for FindexAuth.*
