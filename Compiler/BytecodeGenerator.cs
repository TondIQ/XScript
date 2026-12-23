namespace Xscript.Compiler;

public class BytecodeGenerator
{
    public string GenerateBytecode(List<string> line)
    {
        if (line.Count == 0) return "";
        string Bytecode="";
        switch(line[0])
        {
            case "log":
                Bytecode+="5 "+line[2];
                break;
            default:
                break;
        }
        return Bytecode;
    }
}