## Qarfi Revit Addins

This repository is a central home for my Revit add-in ideas and tools that support and streamline my daily workflow. It is intended as a collection of experiments, utilities, and production-ready tools that extend Autodesk Revit.

### Purpose

- **Experiment with new Revit workflows**: Try out automation ideas without cluttering project-specific repositories.
- **Collect reusable tools**: Keep shared utilities in one place so they can be reused across multiple Revit projects.
- **Track improvement over time**: Use versions and a changelog to understand how each tool has evolved.

### Structure

At the moment, this repository is a lightweight shell intended to host multiple add-in projects. Examples of tools that may live here include:

- **Batch family processing tools** (e.g., batch loading, updating, or exporting Revit families).
- **Quality and standards tools** (e.g., parameter consistency checks, naming standards).
- **Productivity helpers** (e.g., quick selection utilities, view/sheet automation, export helpers).

As new tools are added, each major add-in or utility will typically live in its own subfolder (for example, `RevitBatchFamilySaver/`) with its own code and, where appropriate, its own `README.md` describing details specific to that tool.

### Technologies

Depending on the add-in, this repository may contain:

- **C# .NET add-ins** targeting Revit (e.g., `.csproj` projects, `.addin` manifests).
- **Python scripts** (for pyRevit or similar environments).
- **Supporting configuration or data files** used by the tools.

### Usage

Because this repository is meant as a collection of ideas and tools, usage will depend on each subfolder:

- For **C#/.NET add-ins**:
  - Open the corresponding `.csproj` in Visual Studio.
  - Build in the appropriate Revit-compatible target framework (for example, .NET Framework 4.8).
  - Deploy the compiled `.dll` and `.addin` manifest to a Revit add-ins folder as needed.

- For **Python/pyRevit scripts**:
  - Place the script or extension in the correct pyRevit extension location.
  - Reload pyRevit to see the tools in the Revit UI.

Each tool-specific folder should document its own setup and deployment steps in a local `README.md` once it is added.

### Versioning and Updates

- **Changelog-driven**: Overall repository changes and important updates to tools are tracked in `CHANGELOG.md`. Each meaningful change (new tool, feature, or significant bug fix) should correspond to a new version entry.
- **Version scheme**: Use semantic-style versions where practical (for example, `v0.1.1` for small fixes, `v0.2.0` for new tools or major features).
- **Per-change workflow**:
  - Make your code or content changes in the relevant tool folder.
  - Update `CHANGELOG.md` under a new version heading, briefly summarizing what changed and which tool(s) were affected.
  - Commit with a clear message that mentions the tool and the nature of the change (for example, `Add batch family export option to RevitBatchFamilySaver`).
  - Push the commit to the GitHub repository so the changelog and history stay in sync.


