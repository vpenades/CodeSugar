// GENERATOR_REQUIRES: Avalonia

#nullable disable

using System;

using Avalonia.Platform;

namespace __CODESUGAR_ROOTNAMESPACE__
{
    partial class CodeSugarImagingExtensions
    {
        // https://github.com/AvaloniaUI/Avalonia/issues/22877#issuecomment-6995712515

        public static void CopyTo(this ILockedFramebuffer framebuffer, Span<byte> dst, int dstStride)
        {
            ArgumentNullException.ThrowIfNull(framebuffer);

            var rowLen = framebuffer.Size.Width * framebuffer.Format.BitsPerPixel / 8;

            for(int y=0; y < framebuffer.Size.Height; ++y)
            {
                var dstRow = dst.Slice(y * dstStride, rowLen);

                var srcRow = GetRowBytesWithPadding(framebuffer, y);
                srcRow = srcRow.Slice(Math.Min(dstRow.Length, srcRow.Length));

                srcRow.CopyTo(dstRow);
            }
        }

        public static unsafe Span<byte> GetRowBytesWithPadding(this ILockedFramebuffer framebuffer, int y)
        {
            ArgumentNullException.ThrowIfNull(framebuffer);

            if ((uint)y >= (uint)framebuffer.Size.Height) throw new ArgumentOutOfRangeException(nameof(y));

            int offset = checked(y * framebuffer.RowBytes);
            var rowStart = (byte*)framebuffer.Address + offset;

            // Includes any padding at the end of the row.
            // and this MIGHT be dangerous given the last row MAY NOT have the given padding
            return new Span<byte>(rowStart, framebuffer.RowBytes);
        }


        public static unsafe Span<byte> GetRowBytes(this ILockedFramebuffer framebuffer, int y)
        {
            ArgumentNullException.ThrowIfNull(framebuffer);

            if ((uint)y >= (uint)framebuffer.Size.Height) throw new ArgumentOutOfRangeException(nameof(y));

            int offset = checked(y * framebuffer.RowBytes);
            var rowStart = (byte*)framebuffer.Address + offset;

            var rowLen = framebuffer.Size.Width * framebuffer.Format.BitsPerPixel / 8;

            rowLen = Math.Min(rowLen, framebuffer.RowBytes);
            
            return new Span<byte>(rowStart, rowLen);
        }        
    }
}
