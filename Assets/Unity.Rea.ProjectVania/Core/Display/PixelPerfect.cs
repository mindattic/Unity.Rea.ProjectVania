using System;

namespace Unity.Rea.ProjectVania.Core.Display
{
    /// <summary>A viewport inside a window, in pixels, origin bottom-left.</summary>
    public readonly struct PixelViewport
    {
        public PixelViewport(int x, int y, int width, int height, int scale)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
            Scale = scale;
        }

        public int X { get; }
        public int Y { get; }
        public int Width { get; }
        public int Height { get; }

        /// <summary>The whole-number magnification of the reference image (0 when the window's fit is not a whole multiple and the image is scaled by <see cref="Width"/> / 800).</summary>
        public int Scale { get; }
    }

    /// <summary>
    /// The pixel-perfect 800x600 reference (RECONSTRUCTION 0): the original draws to an 800x600 back buffer, so the
    /// rebuild draws to that reference and magnifies it to the largest 4:3 the window holds, centred (a whole number
    /// when the window allows exactly that, point-sampled either way). Engine-free and pipeline-agnostic: the Runtime applies
    /// the result to a camera rectangle and the UI's reference resolution, whatever render pipeline draws.
    /// </summary>
    public static class PixelPerfect
    {
        public const int ReferenceWidth = 800;
        public const int ReferenceHeight = 600;

        /// <summary>The viewport the reference occupies in a window of <paramref name="screenWidth"/> x <paramref name="screenHeight"/>.</summary>
        public static PixelViewport Fit(int screenWidth, int screenHeight)
        {
            if (screenWidth <= 0 || screenHeight <= 0)
            {
                throw new ArgumentOutOfRangeException(screenWidth <= 0 ? nameof(screenWidth) : nameof(screenHeight), "A window has a positive size.");
            }

            // The largest 4:3 the window holds, filling its tighter axis as the original's back buffer filled a full
            // screen (U.VAN-T97); the art is point-sampled, so it stays crisp at a fractional magnification too.
            var ratio = Math.Min(screenWidth / (double)ReferenceWidth, screenHeight / (double)ReferenceHeight);
            var width = Math.Max(1, Math.Min(screenWidth, (int)Math.Round(ReferenceWidth * ratio)));
            var height = Math.Max(1, Math.Min(screenHeight, (int)Math.Round(ReferenceHeight * ratio)));
            var whole = width / ReferenceWidth;
            var scale = whole >= 1 && width == ReferenceWidth * whole && height == ReferenceHeight * whole ? whole : 0;

            return new PixelViewport((screenWidth - width) / 2, (screenHeight - height) / 2, width, height, scale);
        }

        /// <summary>The orthographic half-height, in world units, that shows the reference's 600 rows at <paramref name="pixelsPerUnit"/>.</summary>
        public static float OrthographicSize(float pixelsPerUnit)
        {
            if (!(pixelsPerUnit > 0f))
            {
                throw new ArgumentOutOfRangeException(nameof(pixelsPerUnit), "Pixels per unit must be positive.");
            }

            return ReferenceHeight / 2f / pixelsPerUnit;
        }
    }
}
