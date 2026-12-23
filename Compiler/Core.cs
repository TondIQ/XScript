using Xscript.Compiler;

namespace Xscript.Compiler;

public class Core
{
    public static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("File not selected");
            return;
        }

        string filePath = args[0];
        if (File.Exists(filePath))
        {
            string sourceCode = File.ReadAllText(filePath);
            Compiler compiler = new Compiler(sourceCode);
        }
    }
}
