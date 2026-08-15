using Xunit;
using Rochas.ImageGenerator.Enumerators;
using Rochas.ImageGenerator.Filters;
using SixLabors.ImageSharp;

namespace Rochas.ImageGenerator.Tests;

public class ImageFilterTests
{
    [Fact]
    public void Constructor_Default_CreatesInstance()
    {
        using var filter = new ImageFilter();

        Assert.NotNull(filter);
    }

    [Theory]
    [InlineData(ImageFormatEnum.Jpg)]
    [InlineData(ImageFormatEnum.Png)]
    [InlineData(ImageFormatEnum.Bmp)]
    [InlineData(ImageFormatEnum.Gif)]
    [InlineData(ImageFormatEnum.WebP)]
    public void Constructor_AllFormats_CreatesInstance(ImageFormatEnum format)
    {
        using var filter = new ImageFilter(format);

        Assert.NotNull(filter);
    }

    [Fact]
    public void AjustOpacity_ReturnsProcessedImage()
    {
        using var filter = new ImageFilter();

        var result = filter.AjustOpacity(TestImageHelper.CreatePngImage(), 50);

        Assert.True(result.Length > 0);
    }

    [Fact]
    public void AjustOpacity_InvalidContent_Throws()
    {
        using var filter = new ImageFilter();

        Assert.Throws<InvalidImageContentException>(() => filter.AjustOpacity(new byte[] { 9, 9, 9 }, 50));
    }

    [Fact]
    public void BlurImage_WithRectangles_ReturnsProcessedImage()
    {
        using var filter = new ImageFilter(ImageFormatEnum.Png);

        var result = filter.BlurImage(TestImageHelper.CreatePngImage(), 10, 10, 50, 30, ImageFilterLevelEnum.Hard);

        Assert.NotNull(result);
        Assert.True(result.Length > 0);
    }

    [Fact]
    public void BlurImage_WithPercents_ReturnsProcessedImage()
    {
        using var filter = new ImageFilter(ImageFormatEnum.Png);

        var result = filter.BlurImage(TestImageHelper.CreatePngImage(), 50, 50, ImageFilterLevelEnum.Medium);

        Assert.NotNull(result);
        Assert.True(result.Length > 0);
    }

    [Fact]
    public void BlurImage_NullContent_ReturnsNull()
    {
        using var filter = new ImageFilter(ImageFormatEnum.Png);

        var result = filter.BlurImage(null!, 50, 50, ImageFilterLevelEnum.Medium);

        Assert.Null(result);
    }

    [Fact]
    public void BlurImage_InvalidContent_Throws()
    {
        using var filter = new ImageFilter(ImageFormatEnum.Png);

        Assert.Throws<InvalidImageContentException>(
            () => filter.BlurImage(new byte[] { 4, 5, 6 }, 50, 50, ImageFilterLevelEnum.Medium));
    }

    [Fact]
    public void RenderWaterMarkedImage_FromBytes_ReturnsProcessedImage()
    {
        using var filter = new ImageFilter(ImageFormatEnum.Png);

        var result = filter.RenderWaterMarkedImage(
            TestImageHelper.CreatePngImage(),
            TestImageHelper.CreateSmallPngImage(),
            50,
            50);

        Assert.NotNull(result);
        Assert.True(result.Length > 0);
    }

    [Fact]
    public void RenderWaterMarkedImage_FromBase64_ReturnsBase64()
    {
        using var filter = new ImageFilter(ImageFormatEnum.Png);

        var result = filter.RenderWaterMarkedImage(
            Convert.ToBase64String(TestImageHelper.CreatePngImage()),
            Convert.ToBase64String(TestImageHelper.CreateSmallPngImage()),
            30,
            30);

        Assert.False(string.IsNullOrWhiteSpace(result));
        Assert.True(Convert.FromBase64String(result!).Length > 0);
    }

    [Fact]
    public void RenderWaterMarkedImage_NullContents_ReturnsNull()
    {
        using var filter = new ImageFilter(ImageFormatEnum.Png);

        Assert.Null(filter.RenderWaterMarkedImage(null!, null!, 50, 50));
    }

    [Fact]
    public void RenderWaterMarkedImage_FromBase64_EmptyStrings_ReturnsNull()
    {
        using var filter = new ImageFilter(ImageFormatEnum.Png);

        Assert.Null(filter.RenderWaterMarkedImage("", "", 50, 50));
    }

    [Fact]
    public void RenderWaterMarkedImage_InvalidContents_Throws()
    {
        using var filter = new ImageFilter(ImageFormatEnum.Png);

        Assert.Throws<InvalidImageContentException>(
            () => filter.RenderWaterMarkedImage(new byte[] { 1, 2 }, new byte[] { 3, 4 }, 50, 50));
    }

    [Theory]
    [InlineData(ImageFilterTypeEnum.Grayscale)]
    [InlineData(ImageFilterTypeEnum.Sefia)]
    [InlineData(ImageFilterTypeEnum.ColorInvert)]
    [InlineData(ImageFilterTypeEnum.OilPaint)]
    [InlineData(ImageFilterTypeEnum.Lightness)]
    [InlineData(ImageFilterTypeEnum.AutoFilter)]
    public void ApplySingleFilter_AllTypes_ReturnsProcessedImage(ImageFilterTypeEnum filterType)
    {
        using var filter = new ImageFilter(ImageFormatEnum.Png);

        var result = filter.ApplySingleFilter(TestImageHelper.CreatePngImage(), filterType, ImageFilterLevelEnum.Hard);

        Assert.NotNull(result);
        Assert.True(result!.Length > 0);
    }

    [Fact]
    public void ApplySingleFilter_WithoutLevel_ReturnsProcessedImage()
    {
        using var filter = new ImageFilter(ImageFormatEnum.Png);

        var result = filter.ApplySingleFilter(TestImageHelper.CreatePngImage(), ImageFilterTypeEnum.Grayscale);

        Assert.NotNull(result);
        Assert.True(result!.Length > 0);
    }

    [Fact]
    public void ApplySingleFilter_InvalidContent_Throws()
    {
        using var filter = new ImageFilter(ImageFormatEnum.Png);

        Assert.Throws<InvalidImageContentException>(
            () => filter.ApplySingleFilter(new byte[] { 7, 8, 9 }, ImageFilterTypeEnum.Grayscale));
    }

    [Fact]
    public void Dispose_DoesNotThrow()
    {
        var filter = new ImageFilter(ImageFormatEnum.Png);

        filter.Dispose();
    }
}
