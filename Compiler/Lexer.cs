using System.Text.RegularExpressions;
namespace Xscript.Compiler;
public class Lexer
{
    public int IsError(List<string> cuted_line)
    {
        List<string> cl = cuted_line;
        if (cl.Count == 0) return 0;
        int returnn;
        List<string> susTypes = ["Int", "String", "Float", "Bool", "Function", "Loop", "Class", "List"];
        List<string> xscript_functions = ["log"];
        if (xscript_functions.Contains(cl[0]))
        {
            returnn=0;
        }
        else if (susTypes.Contains(cl[0]) || (cl.Count > 1 && cl[0] == "RO" && susTypes.Contains(cl[1])))
        {
            returnn=0;
        }
        else
        {
            returnn=1;
        }
        return returnn;
    }
    public void CutString(String line)
    {
        List<string> errors = new List<string>();
        
        string[] cuteds = Regex.Split(line, @"([,;.)(=\s])")
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .ToArray();
        Console.WriteLine(string.Join("\n", cuteds));//test method delte this line for final product
        Console.WriteLine("Exit code:" + IsError(cuteds.ToList()).ToString());

    }
}