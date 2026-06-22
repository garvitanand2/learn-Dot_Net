# SETUP.md — Environment Setup Guide

Get your machine ready before Day 1. This takes about 20–30 minutes.

---

## 1. Install .NET 8 SDK

### Windows
1. Go to https://dotnet.microsoft.com/download/dotnet/8.0
2. Under **.NET 8.0 (LTS)**, click **Download .NET SDK x64** (Windows)
3. Run the installer, accept defaults
4. Open a **new** Command Prompt and verify:
   ```cmd
   dotnet --version
   ```
   Expected output: `8.0.x`

### macOS
**Option A — Official installer:**
1. Go to https://dotnet.microsoft.com/download/dotnet/8.0
2. Download the **macOS** SDK installer (.pkg)
3. Run the .pkg and follow the wizard
4. Open Terminal and verify:
   ```bash
   dotnet --version
   ```

**Option B — Homebrew:**
```bash
brew install --cask dotnet-sdk
dotnet --version
```

---

## 2. Install VS Code

1. Download from https://code.visualstudio.com
2. Install normally (drag to Applications on Mac, run installer on Windows)

---

## 3. Install VS Code Extensions

Open VS Code, press `Ctrl+Shift+X` (Windows) or `Cmd+Shift+X` (Mac), search and install:

| Extension | Publisher | Why |
|-----------|-----------|-----|
| **C# Dev Kit** | Microsoft | IntelliSense, debugging, project management |
| **NuGet Gallery** | pcislo | Browse/install NuGet packages from VS Code |

> C# Dev Kit will automatically install the base C# extension and IntelliCode for C#.

---

## 4. Create and Run a Console App

Test that .NET works:

```bash
# Create a new folder
mkdir hello-dotnet && cd hello-dotnet

# Create a console project
dotnet new console -n HelloWorld

# Enter the project
cd HelloWorld

# Run it
dotnet run
```

Expected output:
```
Hello, World!
```

Open `Program.cs` in VS Code and change the message, then run again to confirm live editing works.

---

## 5. Create an ASP.NET MVC Project

```bash
# Go back to your projects folder
cd ..

# Create an MVC project
dotnet new mvc -n MyFirstMVC

# Enter the project
cd MyFirstMVC

# Restore packages
dotnet restore

# Run the app
dotnet run
```

Open your browser at `https://localhost:5001` (or the URL shown in the terminal). You should see the default ASP.NET MVC welcome page.

---

## 6. Verify Everything Works — Checklist

- [ ] `dotnet --version` prints `8.0.x`
- [ ] Console app runs with `dotnet run`
- [ ] MVC project runs and shows welcome page in browser
- [ ] VS Code shows C# syntax highlighting in `.cs` files
- [ ] IntelliSense (autocomplete) works in `.cs` files (type `Console.` and see suggestions)
- [ ] You can set a breakpoint (click left margin in VS Code) and hit F5 to debug

---

## Troubleshooting

**`dotnet` command not found after install (Mac)**
```bash
export PATH=$PATH:/usr/local/share/dotnet
# Add this line to ~/.zshrc or ~/.bash_profile to make it permanent
```

**HTTPS certificate error in browser**
```bash
dotnet dev-certs https --trust
```
Accept the prompt to trust the certificate.

**Port already in use**
Change the port in `Properties/launchSettings.json` under `applicationUrl`.

**VS Code doesn't recognize C#**
Make sure C# Dev Kit is installed AND that you opened the folder containing the `.csproj` file (File → Open Folder).

---

You're ready. Head to [Day01_CSharp_Basics](Day01_CSharp_Basics/notes.md) to start learning!
