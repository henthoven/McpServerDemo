using ModelContextProtocol.Server;
using System.ComponentModel;

namespace McpServerDemo.Tools;

[McpServerToolType]
public class MstackTools()
{
    [McpServerTool, Description("Returns the mstack employees")]
    public string GetMstackEmployees()
    {
        return $"Hans, Mike, Gabor, Stef, Jasper, Brenda";
    }
}
