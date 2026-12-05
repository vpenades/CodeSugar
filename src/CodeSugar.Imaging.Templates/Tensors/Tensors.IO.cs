// GENERATOR_REQUIRES: System.Numerics.Tensors

using System;

#nullable disable

namespace __CODESUGAR_ROOTNAMESPACE__
{
    internal static partial class CodeSugarImagingExtensions
    {
        #if NET10_0_OR_GREATER && __REFERENCES_SYSTEMNUMERICSTENSORS

        public static System.Numerics.Tensors.Tensor<Byte> ReadTensorRgbFrom(this __STREAMFUNC stream)
        {
            using(var s = stream.Invoke(System.IO.FileMode.Open))
            {
                return ReadTensorRgbFrom(s);
            }
        }

        public static System.Numerics.Tensors.Tensor<Byte> ReadTensorRgbFrom(this System.IO.Stream stream)
        {
            #if __REFERENCES_SIXLABORSIMAGESHARP
            using (var imageSharpImage = SixLabors.ImageSharp.Image.Load<SixLabors.ImageSharp.PixelFormats.Rgb24>(stream))
            {
                return imageSharpImage.ToByteTensor();
            }
            #endif

            #if __REFERENCES_SKIASHARP
            using (var skImage = SkiaSharp.SKBitmap.Decode(stream))
            {
                return skImage.ToRgbTensor();
            }
            #endif

            #if __REFERENCES_PHOTOSAUCEMAGICSCALER
            var psmssettings = new PhotoSauce.MagicScaler.ProcessImageSettings();
            return MagicScalerReadTensor<byte>(stream, psmssettings, out var fmt);
            #endif

            #if __REFERENCES_AVALONIA
            using (var avlImage = new Avalonia.Media.Imaging.Bitmap(stream))
            {
                return avlImage.ToTensorRgb24();
            }
            #endif


            throw new NotImplementedException("No imaging service found");
        }

        #endif
    }
}
