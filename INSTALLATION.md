# Installation Instructions

## Prerequisites

This project requires **.NET 8.0 SDK** to be installed on your system.

## Installing .NET SDK on macOS

### Option 1: Using Homebrew (Recommended)
```bash
brew install --cask dotnet-sdk
```

### Option 2: Direct Download
1. Visit: https://dotnet.microsoft.com/download/dotnet/8.0
2. Download the .NET 8.0 SDK for macOS
3. Run the installer and follow the instructions

### Option 3: Using the Install Script
```bash
curl -sSL https://dot.net/v1/dotnet-install.sh | bash /dev/stdin --channel 8.0
```

## Verify Installation

After installation, verify .NET is installed:
```bash
dotnet --version
```

You should see version 8.0.x or higher.

## Running the Project

Once .NET SDK is installed:

```bash
cd /Users/moeinghaeini/Desktop/ui
dotnet restore
dotnet build
dotnet run --project src/EASportsAnalytics.Desktop
```

## Troubleshooting

### If dotnet command is not found after installation:
1. Restart your terminal
2. Or add to your PATH (usually ~/.zshrc or ~/.bash_profile):
   ```bash
   export PATH="$PATH:/usr/local/share/dotnet"
   ```

### For Windows Forms on macOS:
Note: This project uses Windows Forms, which requires Windows. On macOS, you may need to:
- Use a Windows VM or Boot Camp
- Or modify the project to use a cross-platform UI framework
- Consider using Blazor Server or Blazor WebAssembly instead


