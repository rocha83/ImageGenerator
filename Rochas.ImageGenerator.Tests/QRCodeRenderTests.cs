using Xunit;
using SixLabors.ImageSharp;

namespace Rochas.ImageGenerator.Tests;

public class QRCodeRenderTests
{
    [Fact]
    public void Constructor_CreatesInstance()
    {
        using var render = new QRCodeRender();

        Assert.NotNull(render);
    }

    [Fact]
    public void GetQRCodeBase64Content_ReturnsDecodableImage()
    {
        using var render = new QRCodeRender();

        var result = render.GetQRCodeBase64Content("conteudo do qrcode");

        Assert.False(string.IsNullOrWhiteSpace(result));
        var decoded = Convert.FromBase64String(result);
        using var loaded = Image.Load(decoded);
        Assert.True(loaded.Width > 0);
    }

    [Fact]
    public void GetQRCodeBinaryContent_ReturnsDecodableImage()
    {
        using var render = new QRCodeRender();

        var result = render.GetQRCodeBinaryContent("outro conteudo");

        Assert.False(string.IsNullOrWhiteSpace(result));
        Assert.True(Convert.FromBase64String(result).Length > 0);
    }

    [Fact]
    public void SaveQRCodeBase64File_WritesFile()
    {
        using var render = new QRCodeRender();
        var filePath = Path.Combine(Path.GetTempPath(), $"qr_{Guid.NewGuid():N}.png");

        try
        {
            var content = render.GetQRCodeBase64Content("arquivo");
            render.SaveQRCodeBase64File(filePath, content);

            var bytes = File.ReadAllBytes(filePath);
            using var loaded = Image.Load(bytes);
            Assert.NotNull(loaded);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void SaveQRCodeBinaryFile_WritesFile()
    {
        using var render = new QRCodeRender();
        var filePath = Path.Combine(Path.GetTempPath(), $"qr_{Guid.NewGuid():N}.txt");

        try
        {
            render.SaveQRCodeBinaryFile(filePath, Convert.FromBase64String(render.GetQRCodeBase64Content("binario")));

            var content = File.ReadAllText(filePath);
            Assert.False(string.IsNullOrWhiteSpace(content));
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void Dispose_DoesNotThrow()
    {
        var render = new QRCodeRender();

        render.Dispose();
    }
}
