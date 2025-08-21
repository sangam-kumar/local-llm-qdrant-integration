# SemanticKernelChatApp - Remote Development Setup Guide

After following this guide:
- ✅ Connected to VM via Cursor
- ✅ Ollama model pre-loaded and ready
- ✅ Project opened and configured
- ✅ Application running on http://localhost:5000
- ✅ Reduced startup time due to pre-loaded model
- ✅ Full debugging capabilities available

## Overview
This guide provides step-by-step instructions to connect to a VM remotely using Cursor, set up the SemanticKernelChatApp project, and pre-load Ollama models for optimal performance.

## Prerequisites
- Cursor IDE installed on your local machine
- SSH access to the VM
- .NET SDK installed on the VM
- Ollama already installed on the VM

## Step 1: Connect to VM via SSH in Cursor

### Option A: Using Cursor's Remote SSH Extension
1. Open Cursor
2. Press `Ctrl+Shift+P` (or `Cmd+Shift+P` on Mac) to open command palette
3. Type "Remote-SSH: Connect to Host"
4. Enter: `username@your-vm-ip`
5. Enter your password when prompted

## Step 2: Open the Project Folder in Cursor

Once connected to the VM:
1. Press `Ctrl+Shift+P`
2. Type "File: Open Folder"
3. Navigate to `/path/to/your/project`
4. Click "Select Folder"
5. You will be prompted for Server password. 
6. Please enter the password to load the project.

## Step 3: Verify Project Structure

In the Cursor file explorer, you should see:
```
SKV2/
├── SemanticKernelChatApp/
│   ├── Program.cs
│   ├── *.csproj files
│   ├── Infrastructure/
│   │   └── Services/
│   │       └── OllamaChatCompletionService.cs
│   └── Services/
```

## Step 4: Open Terminal in Cursor
```bash

1. Press `Ctrl+`` (backtick) to open integrated terminal
2. Or go to `Terminal → New Terminal` from the menu

## Step 5: Pre-load Ollama Model
```bash

# Pull the llama3.2 model (if not already pulled)
ollama pull llama3.2

# Start Ollama with the model pre-loaded
ollama serve

# In a new terminal tab, run this to keep the model loaded
ollama run llama3.2

## Step 6: Verify Model is Loaded

```bash
# Check available models
ollama list

# Test the model
ollama run llama3.2 "Hello, how are you?"

# Check memory usage
free -h
```

## Step 7: Navigate to Project Directory

In the terminal:
```bash
cd /path/to/your/project/SemanticKernelChatApp
```

## Step 8: Check .NET Installation

```bash
dotnet --version
```

If .NET is not installed:
```bash
# For Ubuntu/Debian
sudo apt update
sudo apt install dotnet-sdk-8.0

```

## Step 9: Restore Dependencies

```bash
dotnet restore
```

## Step 10: Build the Project

```bash
dotnet build
```

## Step 11: Run the Application

### Option A: Run in Development Mode
```bash
dotnet run
```

### Option B: Run with Debugging
1. Press `F5` or go to `Run → Start Debugging`
2. Select ".NET Core" as the environment
3. The application will start in debug mode

### Option C: Run in Terminal
```bash
dotnet run --configuration Release
```

## Step 12: Access the Application

The application should start and show output like:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started.
```

## Step 13: Test the Application

### From the VM terminal:
```bash
curl http://localhost:5000
```

### From your local machine:
Open a web browser and navigate to:
```
http://your-vm-ip:5000
```

## Step 14: Debugging in Cursor

### Set Breakpoints:
1. Click in the left margin next to line numbers to set breakpoints
2. Press `F5` to start debugging
3. The application will pause at breakpoints

### View Debug Console:
1. Go to `View → Debug Console`
2. See debug output and variable values

## Step 15: Using Cursor's IntelliSense

1. Open any `.cs` file
2. Cursor will provide code completion and suggestions
3. Hover over code to see documentation
4. Press `Ctrl+Space` for suggestions

## Performance Monitoring

### Monitor Ollama Performance:
```bash
# Check if model is loaded
ollama list

# Monitor memory usage
watch -n 1 'free -h && echo "---" && ps aux | grep ollama'

# Test response time
time ollama run llama3.2 "Test message"
```

### Monitor Application Performance:
```bash
# Check application logs
dotnet run --verbosity detailed

# Monitor system resources
htop

# Check if port is in use
sudo netstat -tlnp | grep :5000
```

## Troubleshooting

### If you get permission errors:
```bash
sudo chown -R $USER:$USER /path/to/your/project/SemanticKernelChatApp
```

### If .NET is not found:
```bash
# Add Microsoft package repository
wget https://packages.microsoft.com/config/ubuntu/20.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
sudo apt update
sudo apt install dotnet-sdk-8.0
```

### If Ollama doesn't start:
```bash
# Check status
sudo systemctl status ollama

# Restart service
sudo systemctl restart ollama

# Check logs
journalctl -u ollama -n 50
```

### If the application doesn't start:
```bash
# Check for errors
dotnet run --verbosity detailed

# Check if port is in use
sudo netstat -tlnp | grep :5000

# Kill existing processes
pkill -f dotnet
```

### If Cursor can't connect:
1. Check if SSH is enabled on the VM
2. Verify the IP address and credentials
3. Try connecting via terminal first: `ssh username@your-vm-ip`

## Additional Cursor Features

### Git Integration:
1. Open the Source Control panel (`Ctrl+Shift+G`)
2. Commit and push changes directly from Cursor

### Extensions:
1. Install C# extension for better IntelliSense
2. Install .NET Core Tools extension
3. Install GitLens for enhanced Git features

### Terminal Commands:
- `Ctrl+``: Open/close terminal
- `Ctrl+Shift+P`: Command palette
- `F5`: Start debugging
- `Ctrl+F5`: Start without debugging

## File Transfer from VM to Local

### Using Cursor's File Explorer:
1. Right-click on files in the explorer
2. Select "Download" to save to your local machine

### Using Terminal:
```bash
# From your local machine terminal
scp username@your-vm-ip:/path/to/your/project/filename.zip /destination/path/
```

## Quick Commands Summary

```bash
# Start Ollama and pre-load model
sudo systemctl start ollama
ollama pull llama3.2
ollama serve &
ollama run llama3.2 &

# Navigate to project and run
cd /path/to/your/project
dotnet restore
dotnet build
dotnet run
```
---
