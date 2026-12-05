// GENERATOR_REQUIRES: SixLabors.ImageSharp System.Numerics.Tensors

using System;
using System.Runtime.CompilerServices;

using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

#nullable disable

using __SIXLABORS = SixLabors.ImageSharp;

namespace __CODESUGAR_ROOTNAMESPACE__
{
    partial class CodeSugarImagingExtensions
    {
        #if NET10_0_OR_GREATER && __REFERENCES_SYSTEMNUMERICSTENSORS

        public static System.Numerics.Tensors.Tensor<Byte> ImageSharpReadBytesTensor<TPixel>(this __STREAMFUNC streamFunc)
            where TPixel : unmanaged, IPixel<TPixel>
        {
            using (var s = streamFunc.Invoke(System.IO.FileMode.Open))
            {
                var image = SixLabors.ImageSharp.Image.Load<TPixel>(s);
                return ConvertToBytesTensor(image.Frames.RootFrame.PixelBuffer);
            }
        }

        public static System.Numerics.Tensors.Tensor<TPixel> ImageSharpReadTensor<TPixel>(this __STREAMFUNC streamFunc)
            where TPixel : unmanaged, IPixel<TPixel>
        {
            using (var s = streamFunc.Invoke(System.IO.FileMode.Open))
            {
                var image = SixLabors.ImageSharp.Image.Load<TPixel>(s);
                return ConvertToTensor(image.Frames.RootFrame.PixelBuffer);
            }
        }

        public static System.Numerics.Tensors.Tensor<Byte> ConvertToBytesTensor<TPixel>(this __SIXLABORS.Memory.Buffer2D<TPixel> buffer)
            where TPixel : unmanaged, IPixel<TPixel>
        {
            ConvertToRawBitmap(buffer, out var bitmapSize, out var bitmapPixels);

            var lenghts = new nint[3];
            lenghts[0] = bitmapSize.Height;
            lenghts[1] = bitmapSize.Width;
            lenghts[2] = Unsafe.SizeOf<TPixel>();

            return System.Numerics.Tensors.Tensor.Create(bitmapPixels, lenghts);
        }

        public static System.Numerics.Tensors.Tensor<TPixel> ConvertToTensor<TPixel>(this __SIXLABORS.Memory.Buffer2D<TPixel> buffer)
            where TPixel : unmanaged, IPixel<TPixel>
        {
            var (raws,rawp) = ConvertToRawBitmap(buffer);

            var lenghts = new nint[2];
            lenghts[0] = raws.Height;
            lenghts[1] = raws.Width;

            return System.Numerics.Tensors.Tensor.Create(rawp, lenghts);
        }

        public static void ImageSharpSaveTo(this __ROTENSOR tensor, System.IO.FileInfo finfo, bool tensorIsBGR = false)
        {
            ImageSharpAction(tensor, img => img.Save(finfo.FullName), tensorIsBGR);
        }

        #endif
    }
}
