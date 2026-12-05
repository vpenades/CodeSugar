// GENERATOR_REQUIRES: PhotoSauce.MagicScaler System.Numerics.Tensors

using System;

using PhotoSauce.MagicScaler;

#nullable disable

using MAGICSCALER = PhotoSauce.MagicScaler;

namespace __CODESUGAR_ROOTNAMESPACE__
{
    partial class CodeSugarImagingExtensions
    {
        #if NET10_0_OR_GREATER && __REFERENCES_SYSTEMNUMERICSTENSORS

        public static void CopyPixelsToTensor(this MAGICSCALER.IPixelSource srcImg, __RWTENSORSPANF tensor)
        {
            var normalized = __XYZ.One / 255f;

            CopyPixelsToTensor(srcImg, tensor, normalized, __XYZ.Zero);
        }

        public static void CopyPixelsToTensor(this MAGICSCALER.IPixelSource srcImg, __RWTENSORSPANF tensor, __XYZ mul, __XYZ add)
        {
            int width = srcImg.Width;
            int height = srcImg.Height;

            // Determine the number of channels from the format
            int channels = _GetMagicScalerChannelCount(srcImg.Format);
            if (channels < 1) throw new NotSupportedException($"Pixel format {srcImg.Format} is not supported");

            var dstBmp = _TensorSpanBitmap<float, __XYZ>.Create(tensor);

            // Allocate buffer for one row of pixels            
            Span<byte> tmpRow = new byte[width * channels];            

            if (srcImg.Format == PixelFormats.Bgr24bpp)
            {                
                for (int y = 0; y < height; y++)
                {
                    srcImg.CopyRowPixels(y, tmpRow.Length, tmpRow);
                    ConvertBGRtoRGB(tmpRow, dstBmp.GetRowSpan(y), mul, add);
                }

                return;
            }

            if (srcImg.Format == PixelFormats.Bgra32bpp)
            {
                for (int y = 0; y < height; y++)
                {
                    srcImg.CopyRowPixels(y, tmpRow.Length, tmpRow);
                    ConvertBGRAtoRGB(tmpRow, dstBmp.GetRowSpan(y), mul, add);
                }
                return;
            }


            throw new NotImplementedException($"Unsupported pixel format: {srcImg.Format}");
        }

        #endif

        /// <summary>
        /// Determines the number of channels from a PhotoSauce pixel format GUID.
        /// </summary>
        private static int _GetMagicScalerChannelCount(Guid format)
        {
            if (format == PixelFormats.Grey8bpp) return 1;
            if (format == PixelFormats.Bgr24bpp) return 3;
            if (format == PixelFormats.Bgra32bpp) return 4;

            return 0; // Unsupported format
        }        
    }
}
