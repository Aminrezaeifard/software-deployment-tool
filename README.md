# Software Deployment Tool

A lightweight Windows Forms application for deploying Windows software packages from a shared network location.

The tool provides a simple graphical interface for selecting one or more applications, copying installation packages from a network share, extracting them locally, creating desktop shortcuts, and optionally launching applications with administrator privileges.

## Features

* Windows Forms graphical interface
* Multi-application selection
* Multiple server support
* Automatic ZIP extraction
* Desktop shortcut creation
* Administrator launch support
* Progress indicator
* Error handling
* Lightweight deployment process

## Technologies

* C#
* .NET Framework
* Windows Forms
* System.IO
* System.IO.Compression
* COM Automation (WScript.Shell)

## How It Works

1. Select a server.
2. Choose one or more applications.
3. Copy ZIP packages from the network share.
4. Extract the applications locally.
5. Create desktop shortcuts.
6. Optionally launch the application with administrator privileges.

## Project Structure

```text
SoftwareDeploymentTool/
│
├── src/
├── images/
├── README.md
├── LICENSE
└── .gitignore
```

## Screenshot

Add a screenshot of the application here.

## Notes

This repository contains a demonstration version of the deployment tool. Any organization-specific information such as server addresses, application names, credentials, and internal configuration has been removed or replaced with sample values.

## License

MIT License
