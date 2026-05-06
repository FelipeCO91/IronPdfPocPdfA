# Contributing

Thank you for your interest in contributing to this POC!  
Since this is a proof-of-concept project, contributions are welcome in the form of bug reports, suggestions, or pull requests.

---

## How to Contribute

### Reporting Issues

1. Check if the issue has already been reported in the [Issues](../../issues) tab.
2. Open a new issue with:
   - A clear and descriptive title
   - Steps to reproduce the problem
   - Expected vs actual behavior
   - Your environment (OS version, .NET version, Visual Studio version)

### Submitting a Pull Request

1. Fork this repository.
2. Create a feature branch from `main`:
   ```bash
   git checkout -b feature/your-feature-name
   ```
3. Make your changes, following the conventions below.
4. Commit with a meaningful message:
   ```bash
   git commit -m "feat: describe what was changed"
   ```
5. Push to your fork and open a Pull Request targeting `main`.

---

## Code Conventions

- Target framework: **.NET 8 / WPF**
- Language: **C# 12**
- Use `async/await` for all I/O-bound or CPU-bound operations that would block the UI thread.
- Keep UI logic in the code-behind minimal; extract reusable logic to separate methods or classes.
- Do not commit license keys or secrets to the repository.

---

## Development Setup

1. Install [Visual Studio 2022+](https://visualstudio.microsoft.com/) with the **.NET desktop development** workload, or the [.NET 8 SDK](https://dotnet.microsoft.com/download).
2. Clone the repo and open `IronPdfPocPdfA.sln`.
3. Restore NuGet packages (automatic on build, or run `dotnet restore`).
4. Add your own IronPDF license key in `MainWindow.xaml.cs` before running.

---

## Suggestions for Improvement

The following are ideas open for contribution:

- [ ] Drag-and-drop support for the input PDF
- [ ] Batch conversion of multiple files
- [ ] PDF/A validation after conversion
- [ ] Progress bar during conversion
- [ ] MVVM refactoring (e.g., using CommunityToolkit.Mvvm)
- [ ] Unit tests for the conversion logic
