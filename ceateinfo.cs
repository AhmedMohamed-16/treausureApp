using System;
using System.IO;
using System.Linq;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        // ✅ Set your project directory here
        string projectDirectory = @"C:\Path\To\Your\Project";
        string outputFile = Path.Combine(projectDirectory, "AllProjectCode.txt");

        // Collect extensions you want to include
        string[] extensions = { ".cs", ".cshtml", ".razor", ".config", ".json" };

        var sb = new StringBuilder();

        foreach (string file in Directory.GetFiles(projectDirectory, "*.*", SearchOption.AllDirectories)
                                         .Where(f => extensions.Contains(Path.GetExtension(f).ToLower())))
        {
            sb.AppendLine($"// ===== File: {file.Replace(projectDirectory, "").TrimStart('\\')} =====");
            sb.AppendLine(File.ReadAllText(file));
            sb.AppendLine(Environment.NewLine + "// =======================================" + Environment.NewLine);
        }

        File.WriteAllText(outputFile, sb.ToString(), Encoding.UTF8);

        Console.WriteLine($"✅ All project code collected into: {outputFile}");
    }
}
