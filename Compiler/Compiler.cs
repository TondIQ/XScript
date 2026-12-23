namespace Xscript.Compiler;

public class Compiler
{
    public Compiler(string sourceCode)
    {
        List<string> lines = sourceCode.Split(["\r\n", "\n"], StringSplitOptions.None).ToList();
        string firstLine = lines[0];

        Lexer lexer = new Lexer();
        lexer.CutString(firstLine);
    }
}
