namespace Xscript.Compiler;

public class Parser
{
    public void Parse(List<string> cuted)
    {
        int result = IsError(cuted);
        Console.WriteLine($"Parser exit code: {result}");
    }

    public int IsError(List<string> cuted_line)
    {
        List<string> cl = cuted_line;
        if (cl.Count == 0) return 0;
        int returnn;
        List<string> susTypes = ["Int", "String", "Float", "Bool", "Function", "Loop", "Class", "List"];
        List<string> xscript_functions = ["log"];
        if (xscript_functions.Contains(cl[0]) && cl[^1] == ";")
        {
            returnn = 0;
        }
        else if (cl[^1] == ";" && (susTypes.Contains(cl[0]) || (cl.Count > 1 && cl[0] == "RO" && susTypes.Contains(cl[1]))))
        {
            returnn = 0;
        }
        else
        {
            if (cl[^1] == ";")
            {
                returnn = 1;
            }
            else if (xscript_functions.Contains(cl[0]) || susTypes.Contains(cl[0]) || (cl.Count > 1 && cl[0] == "RO" && susTypes.Contains(cl[1])))
            {
                returnn = 1;
            }
            else
            {
                returnn = 2;
            }
        }
        return returnn;
    }
}
