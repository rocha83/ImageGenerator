using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace Rochas.ImageGenerator.Tests;

internal static class TestImageHelper
{
    public static byte[] CreatePngImage(int width = 200, int height = 120)
    {
        using var image = new Image<Rgba32>(width, height);
        image.Mutate(ctx => ctx.Fill(Color.DodgerBlue));

        using var memStream = new MemoryStream();
        image.Save(memStream, new PngEncoder());

        return memStream.ToArray();
    }

    public static byte[] CreateSmallPngImage()
    {
        using var image = new Image<Rgba32>(60, 40);
        image.Mutate(ctx => ctx.Fill(Color.OrangeRed));

        using var memStream = new MemoryStream();
        image.Save(memStream, new PngEncoder());

        return memStream.ToArray();
    }
}
