// GENERATOR_REQUIRES: Avalonia

#nullable disable

using System;

using Avalonia.Platform;

namespace __CODESUGAR_ROOTNAMESPACE__
{
    partial class CodeSugarImagingExtensions
    {
        public static unsafe Span<byte> GetRowBytes(this ILockedFramebuffer framebuffer, int y)
        {
            ArgumentNullException.ThrowIfNull(framebuffer);

            if ((uint)y >= (uint)framebuffer.Size.Height) throw new ArgumentOutOfRangeException(nameof(y));

            int offset = checked(y * framebuffer.RowBytes);
            var rowStart = (byte*)framebuffer.Address + offset;

            // Includes any padding at the end of the row.
            return new Span<byte>(rowStart, framebuffer.RowBytes);
        }
    }
}
