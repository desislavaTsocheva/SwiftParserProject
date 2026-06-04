using SwiftParserApp.Models;

namespace SwiftParserApp.Services
{
    public interface ISwiftParser
    {
        Transaction ParseMT103(string rawText);
    }
}
