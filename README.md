# The Dog Stars - Flight Log

An immersive, interactive fan-tribute dashboard for the upcoming Ridley Scott film, *The Dog Stars*.

## Architecture

This project is built using a clean separation of concerns:
- **`TheDogStars.UI`**: A Blazor WebAssembly project acting as the frontend, featuring a gritty, CRT-style custom CSS aesthetic.
- **`TheDogStars.Core`**: A class library containing the domain logic (such as the Radio Scanner coordinate decryption).

## Integrating the Experimental G# Compiler

Currently, the Core logic is mocked in C# (`RadioScanner.cs`) so the project can be built out-of-the-box using the standard .NET SDK. However, the architecture is specifically designed to swap this for pure **G#** to minimize C# overhead.

Since G# is an experimental language for the .NET ecosystem by David Obando, it is not distributed via standard package managers yet. To use actual `.gs` files, you must build the compiler from source.

### 1. Download the G# Compiler
Clone the official experimental repository to your local machine:
```bash
git clone https://github.com/DavidObando/gsharp.git
cd gsharp
```

### 2. Build the Compiler
Build the compiler using the standard .NET SDK. Ensure you have .NET 8+ installed.
```bash
dotnet build src/GSharp.Compiler/GSharp.Compiler.csproj -c Release
```
This will generate the compiler executable (e.g., `gsc`) in the `bin/Release/` output folder.

### 3. Add G# Targets to the Core Project
To allow `TheDogStars.Core` to understand and compile `.gs` files during a standard `dotnet build`, you need to reference the G# MSBuild targets. 

Modify your `TheDogStars.Core/TheDogStars.Core.csproj` file to include the targets provided in the GSharp repository:
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
  </PropertyGroup>

  <!-- Point this to where you cloned the G# repository -->
  <Import Project="..\..\path\to\gsharp\src\GSharp.Build\GSharp.targets" />
</Project>
```

### 4. Swap C# for G#
1. Delete the existing `RadioScanner.cs`.
2. Create `RadioScanner.gs` with the pure G# syntax:
```go
namespace TheDogStars.Core

public struct RadioScanner {
    public func GetTransmission(frequency float64) string {
        if math.Abs(frequency - 104.5) < 0.05 {
            return "WARNING: UNIDENTIFIED SIGNAL... [40°01'N 105°16'W] \"Is anyone out there?\""
        } 
        else if math.Abs(frequency - 92.3) < 0.05 {
            return "LOOP DETECTED: Automated weather buoy 45... offline."
        }

        return "STATIC..."
    }
}
```
3. Run `dotnet run --project TheDogStars.UI/TheDogStars.UI.csproj`. The MSBuild pipeline will invoke the G# compiler to compile your `.gs` files to IL, and the Blazor UI will seamlessly consume the logic!
