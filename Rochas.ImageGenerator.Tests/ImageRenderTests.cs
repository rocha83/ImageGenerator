using Xunit;
using Rochas.ImageGenerator.Enumerators;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace Rochas.ImageGenerator.Tests;

public class ImageRenderTests
{
    [Theory]
    [InlineData(ImageFormatEnum.Jpg)]
    [InlineData(ImageFormatEnum.Png)]
    [InlineData(ImageFormatEnum.Bmp)]
    [InlineData(ImageFormatEnum.Gif)]
    [InlineData(ImageFormatEnum.WebP)]
    public void Constructor_AllFormats_CreatesInstance(ImageFormatEnum format)
    {
        using var render = new ImageRender(format);

        Assert.NotNull(render);
    }

    [Fact]
    public void Constructor_InvalidEnumValue_UsesPngFallback()
    {
        using var render = new ImageRender((ImageFormatEnum)99);

        Assert.NotNull(render);
    }

    [Fact]
    public void GetImageBase64Content_FromBytes_ReturnsBase64()
    {
        using var render = new ImageRender(ImageFormatEnum.Png);

        var result = render.GetImageBase64Content(TestImageHelper.CreatePngImage());

        Assert.False(string.IsNullOrWhiteSpace(result));
        var decoded = Convert.FromBase64String(result);
        Assert.True(decoded.Length > 0);
    }

    [Fact]
    public void GetImageBase64Content_FromStream_ReturnsBase64()
    {
        using var render = new ImageRender(ImageFormatEnum.Png);

        using var stream = new MemoryStream(TestImageHelper.CreatePngImage());
        var result = render.GetImageBase64Content(stream);

        Assert.False(string.IsNullOrWhiteSpace(result));
    }

    [Fact]
    public void GetImageBase64Content_FromImage_ReturnsBase64()
    {
        using var render = new ImageRender(ImageFormatEnum.Png);
        using var image = new Image<Rgba32>(80, 60);
        image.Mutate(ctx => ctx.Fill(Color.Green));

        var result = render.GetImageBase64Content(image);

        Assert.False(string.IsNullOrWhiteSpace(result));
    }

    [Fact]
    public void GetImageBase64Content_WithMaxWidth_ScalesDown()
    {
        using var render = new ImageRender(ImageFormatEnum.Png);

        var result = render.GetImageBase64Content(TestImageHelper.CreatePngImage(400, 300), maxWidth: 100);

        var decoded = Convert.FromBase64String(result);
        using var loaded = Image.Load(decoded);
        Assert.InRange(loaded.Width, 1, 100);
    }

    [Fact]
    public void GetImageBase64Content_WithoutMaxWidth_KeepsSize()
    {
        using var render = new ImageRender(ImageFormatEnum.Png);

        var result = render.GetImageBase64Content(TestImageHelper.CreatePngImage(80, 60));

        var decoded = Convert.FromBase64String(result);
        using var loaded = Image.Load(decoded);
        Assert.Equal(80, loaded.Width);
    }

    [Fact]
    public void GetImageBase64Content_InvalidBytes_Throws()
    {
        using var render = new ImageRender(ImageFormatEnum.Png);

        Assert.Throws<InvalidImageContentException>(() => render.GetImageBase64Content(new byte[] { 1, 2, 3 }));
    }

    [Fact]
    public void GetImageBinaryContent_FromBase64_ReturnsBytes()
    {
        using var render = new ImageRender(ImageFormatEnum.Jpg);

        var base64 = Convert.ToBase64String(TestImageHelper.CreatePngImage());
        var result = render.GetImageBinaryContent(base64);

        Assert.True(result.Length > 0);
    }

    [Fact]
    public void GetImageBinaryContent_FromImage_ReturnsBytes()
    {
        using var render = new ImageRender(ImageFormatEnum.Png);
        using var image = new Image<Rgba32>(50, 50);
        image.Mutate(ctx => ctx.Fill(Color.Purple));

        var result = render.GetImageBinaryContent(image);

        Assert.True(result.Length > 0);
    }

    [Fact]
    public void GetImageFileBinaryContent_FromTempFile_ReturnsBytes()
    {
        using var render = new ImageRender(ImageFormatEnum.Png);
        var filePath = Path.Combine(Path.GetTempPath(), $"img_{Guid.NewGuid():N}.png");
        File.WriteAllBytes(filePath, TestImageHelper.CreatePngImage());

        try
        {
            var result = render.GetImageFileBinaryContent(filePath);

            Assert.True(result.Length > 0);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void GetImageUrlBinaryContentSync_FromFileUri_ReturnsBytes()
    {
        using var render = new ImageRender(ImageFormatEnum.Png);
        var filePath = Path.Combine(Path.GetTempPath(), $"img_{Guid.NewGuid():N}.png");
        File.WriteAllBytes(filePath, TestImageHelper.CreatePngImage());

        try
        {
            var uri = new Uri(filePath);
            var result = render.GetImageUrlBinaryContentSync(uri.AbsoluteUri);

            Assert.True(result.Length > 0);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void SaveBase64ImageFile_WritesFile()
    {
        using var render = new ImageRender(ImageFormatEnum.Png);
        var filePath = Path.Combine(Path.GetTempPath(), $"img_{Guid.NewGuid():N}.png");

        try
        {
            render.SaveBase64ImageFile(filePath, Convert.ToBase64String(TestImageHelper.CreatePngImage()));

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
    public void SaveBinaryImageFile_WritesBase64TextFile()
    {
        using var render = new ImageRender(ImageFormatEnum.Png);
        var filePath = Path.Combine(Path.GetTempPath(), $"img_{Guid.NewGuid():N}.txt");

        try
        {
            render.SaveBinaryImageFile(filePath, TestImageHelper.CreatePngImage());

            var content = File.ReadAllText(filePath);
            Assert.False(string.IsNullOrWhiteSpace(content));
            Convert.FromBase64String(content);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void Dispose_DoesNotThrow()
    {
        var render = new ImageRender(ImageFormatEnum.Png);

        render.Dispose();
    }
}
