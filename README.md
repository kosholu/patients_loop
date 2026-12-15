# patients_loop

A C# standalone ESAPI application for processing
multiple patients in Varian Eclipse / ARIA.

## Features

- Reads patient IDs from an input text file
      (the line should start from ID, the rest irrelevant;
      if no ID - line skipped)
- Opens each patient using ESAPI.
- Searches all courses and treatment plans.
- Selects treatment-approved plans.
- Handles patients without approved plans.
- Reports exceptions during processing.

## Requirements

- Varian Eclipse / ESAPI v18
- Microsoft .NET Framework 4.8
- Visual Studio 2022
- x64 platform

## Usage

Run in Aria Citrix from the Windows command prompt:

```cmd
patients_loop.exe <file_with_IDs>
```

## References

[Varian ESAPI Documentation](https://docs.developer.varian.com/)
