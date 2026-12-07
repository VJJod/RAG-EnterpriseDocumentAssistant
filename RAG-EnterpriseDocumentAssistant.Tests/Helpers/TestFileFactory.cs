
using Microsoft.AspNetCore.Http;

namespace RAG_EnterpriseDocumentAssistant.Tests.Helpers;

public static class TestFileFactory
{
    public static IFormFile Create(
        Stream stream,
        string fileName,
        string contentType)
    {
        stream.Position = 0;

        return new FormFile(
            stream,
            0,
            stream.Length,
            "file",
            fileName)
        {
            Headers = new HeaderDictionary(),
            ContentType = contentType
        };
    }

    public static byte[] CreatePdfContent()
    {
        return System.Text.Encoding.UTF8.GetBytes(
            "%PDF-1.4\nTest PDF document content\n%%EOF");
    }

    public static byte[] CreateDocxContent()
    {
        // Minimal ZIP-like test payload.
        // DocumentService validates extensions, not DOCX internals.
        return
        [
            0x50, 0x4B, 0x03, 0x04,
            0x14, 0x00, 0x00, 0x00,
            0x08, 0x00, 0x00, 0x00
        ];
    }
}
