# IronPdf – PDF/A Conversion POC

A simple WPF desktop application (Proof of Concept) that converts regular PDF files to the **PDF/A** archival standard using the [IronPDF](https://ironpdf.com/) library.

---

## Overview

PDF/A is an ISO-standardized subset of PDF designed for long-term digital preservation. This POC demonstrates how IronPDF can be used to convert existing PDFs into several PDF/A compliance levels through a straightforward graphical interface.

---

## Features

- Select any existing PDF file as input
- Choose the output path (folder or full file path)
- Convert to the following PDF/A versions:
  - PDF/A-1a
  - PDF/A-1b *(default)*
  - PDF/A-2a
  - PDF/A-2b
  - PDF/A-3a
  - PDF/A-3b
- Real-time conversion log with timestamps

---

## Requirements

| Requirement | Version |
|---|---|
| .NET | 8.0 |
| Windows | 10 or later (WPF) |
| IronPDF | 2026.5.2 |

> **Note:** IronPDF requires a valid license key. The key is set directly in `MainWindow.xaml.cs`. Replace it with your own key if needed. You can obtain a free trial at [ironpdf.com](https://ironpdf.com/).

---

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/your-username/IronPdfPocPdfA.git
cd IronPdfPocPdfA
```

### 2. Restore NuGet packages

```bash
dotnet restore
```

### 3. Build and run

```bash
dotnet run --project IronPdfPocPdfA/IronPdfPocPdfA.csproj
```

Or open `IronPdfPocPdfA.sln` in **Visual Studio 2022+** and press `F5`.

---

## How to Use

1. Click **Browse...** next to *Input file* and select a PDF.
2. The output path is auto-filled in the same directory with a `_pdfa` suffix. You can change it by clicking **Browse...** next to *Output location*.
3. Select the desired **PDF/A Version** from the dropdown.
4. Click **Convert**.
5. Monitor progress in the log area at the bottom of the window.

---

## Project Structure

```
IronPdfPocPdfA/
├── IronPdfPocPdfA.csproj               # Project file (.NET 8 / WPF)
├── App.xaml                            # WPF application entry point
├── App.xaml.cs
├── MainWindow.xaml                     # Main UI layout
├── MainWindow.xaml.cs                  # Conversion logic
├── PDF_CONVERSION_BUG_EXAMPLE.pdf      # Sample file with known visual bug
└── README.md
```

---

## Known Issue – Visual Bug on PDF/A-3b Conversion

The file `IronPdfPocPdfA/IronPdfPocPdfA/PDF_CONVERSION_BUG_EXAMPLE.pdf` is a sample provided specifically to reproduce a **visual rendering issue** that occurs when converting to **PDF/A-3b**.

### How to reproduce

1. Open the application.
2. Select the file `IronPdfPocPdfA/IronPdfPocPdfA/PDF_CONVERSION_BUG_EXAMPLE.pdf` as the input.
3. Set the output path to any desired location.
4. In the **PDF/A Version** dropdown, select **PDF/A-3b**.
5. Click **Convert**.
6. Open the resulting file and observe the visual artifacts or layout issues.

### Expected behavior

The converted PDF/A-3b file should visually match the original PDF without any distortion, missing content, or rendering artifacts.

### Actual behavior

The converted file presents **visual problems** (e.g., distorted layout, missing elements, or rendering artifacts) that are not present in the original document.

> This is the exact scenario being evaluated in this POC to assess IronPDF's behavior and determine whether the issue originates from the library, the input file structure, or the PDF/A-3b conversion pipeline.

---

## License

This project is provided as-is for **evaluation and testing purposes only**.  
IronPDF is a commercial library — please review its [license terms](https://ironpdf.com/licensing/) before using it in production.
