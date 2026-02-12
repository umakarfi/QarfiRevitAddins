## RevitBatchFamilySaver (Revit 2022)

This is a simple Revit 2022 external command add-in that:

- Prompts you to pick a folder.
- Finds all `.rfa` files in that folder (non-recursive by default).
- Opens each family, saves it in-place (same name and location), and closes it.

---

### 1. Project contents

- `RevitBatchFamilySaver.csproj` – .NET Framework 4.8 class library project.
- `BatchFamilySaverCommand.cs` – the `IExternalCommand` implementation.
- `RevitBatchFamilySaver.addin` – example Revit 2022 add-in manifest (copy to the Revit addins folder).

---

### 2. How to build

1. Open `RevitBatchFamilySaver.csproj` in Visual Studio (as a **Class Library (.NET Framework)** project).
2. Make sure the target framework is **.NET Framework 4.8**.
3. Check the Revit API references in the `.csproj`:
   - `C:\Program Files\Autodesk\Revit 2022\RevitAPI.dll`
   - `C:\Program Files\Autodesk\Revit 2022\RevitAPIUI.dll`
   - If your Revit 2022 is installed in a different folder, update the `HintPath` values.
4. Build in **Release** configuration.
5. Confirm that `RevitBatchFamilySaver.dll` is created in:
   - `RevitBatchFamilySaver\bin\Release\RevitBatchFamilySaver.dll`

---

### 3. Install the add-in

1. Copy `RevitBatchFamilySaver.addin` to the Revit 2022 addins folder:
   - `%AppData%\Autodesk\Revit\Addins\2022\`
2. Open the `.addin` file and verify:
   - `<Assembly>` points to the real full path of `RevitBatchFamilySaver.dll`.
   - `<FullClassName>` is `RevitBatchFamilySaver.BatchFamilySaverCommand`.

---

### 4. Run in Revit 2022

1. Start **Revit 2022** (or restart if it was open).
2. Open any project (or a blank template).
3. Go to the **Add-Ins** tab → **External Tools**.
4. Choose `RevitBatchFamilySaver`.
5. In the folder picker dialog, select the folder that contains your `.rfa` files.
6. Wait for the command to:
   - Open each `.rfa`,
   - Save it,
   - Close it,
   - Then show a summary dialog with counts of processed/succeeded/failed files.

---

### 5. Optional tweaks

- **Include subfolders**: in `BatchFamilySaverCommand.cs`, change
  - `SearchOption.TopDirectoryOnly` → `SearchOption.AllDirectories`.
- **Logging failures**: inside the `catch` block, write `filePath` and `ex.Message` to a text log.
- **Hard-coded folder**: replace the call to `SelectFolder()` with a constant string path if you always use the same library folder.

