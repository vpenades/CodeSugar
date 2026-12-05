// GENERATOR_REQUIRES: Avalonia System.Numerics.Tensors

#nullable disable

#if __REFERENCES_SYSTEMNUMERICSTENSORS

namespace __CODESUGAR_ROOTNAMESPACE__
{
    partial class CodeSugarImagingExtensions
    {
        #if NET10_0_OR_GREATER && __REFERENCES_SYSTEMNUMERICSTENSORS

        public static System.Numerics.Tensors.Tensor<byte> ToTensorRgb24(this Avalonia.Media.Imaging.Bitmap srcBitmap)
        {
            ConvertToRawBitmap(srcBitmap, out var size, out var bpp, out var pixels);

            var hwc = new nint[3];
            hwc[0] = size.Height;
            hwc[1] = size.Width;
            hwc[2] = bpp;

            var tensor = System.Numerics.Tensors.Tensor.Create<byte>(pixels, hwc);

            return tensor;
        }

        #endif
    }    
}

#endif
