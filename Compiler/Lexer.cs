using System.Text.RegularExpressions;
namespace Xscript.Compiler;
public class Lexer
{
    
    public void CutString(String line)
    {
        List<string> errors = new List<string>();
        
        string[] cuteds = Regex.Split(line, @"([,;.)(=\s])")
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .ToArray();
        Console.WriteLine(string.Join("\n", cuteds));//test method delte this line for final product
        Parser parser = new Parser();
        parser.Parse(cuteds.ToList());

    }
}