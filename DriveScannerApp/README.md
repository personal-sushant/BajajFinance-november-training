# Folder Image Scanner

## Assignment

Create a console application that scans one selected folder and its
subdirectories until the last directory is reached. The application displays
only JPEG and PNG files found during the scan.

## Implementation

`DriveScannerApp` uses `System.IO` APIs:

- The user enters one folder path to scan.
- If no path is entered, the user's `Downloads` folder is used.
- Entering `Downloads` or `Documents` scans the corresponding user folder.
- Directory traversal starts at the selected folder and is recursive.
- Each visited directory is printed to the console.
- Only `.jpg`, `.jpeg`, and `.png` files are printed.
- File-system access errors are handled so one protected directory does not
  stop the rest of the scan.
- Symbolic links and junctions are skipped to avoid traversal cycles.

## Requirements

- .NET 10 SDK
- Windows, Linux, or macOS

## Run

Open `DriveScannerApp.csproj` in Visual Studio and run the project. Enter
`Downloads`, `Documents`, or a full folder path when prompted. Press Enter to
use the default Downloads folder.