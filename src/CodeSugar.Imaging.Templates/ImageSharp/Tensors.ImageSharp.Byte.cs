// GENERATOR_REQUIRES: SixLabors.ImageSharp System.Numerics.Tensors

using System;
using System.Collections.Generic;
using System.Text;
using System.Numerics.Tensors;

using SixLabors.ImageSharp;

#nullable disable

using __SIXLABORS = SixLabors.ImageSharp;
using __SIXLABORSPIXFMT = SixLabors.ImageSharp.PixelFormats;



namespace __CODESUGAR_ROOTNAMESPACE__
{
    partial class CodeSugarImagingExtensions
    {
        #if NET10_0_OR_GREATER && __REFERENCES_SYSTEMNUMERICSTENSORS

        public static Tensor<byte> ToByteTensor<TPixel>(this Image<TPixel> img)
            where TPixel : unmanaged, __SIXLABORSPIXFMT.IPixel<TPixel>
        {
            var size = new System.Drawing.Size(img.Width, img.Height);
            var chns = GetChannelsCount<TPixel>();
            var isBgr = GetIsBGR<TPixel>();

            var srcBmp = size.CreateTensorBitmapHWC<byte>(chns);
            img.CopyToTensor(srcBmp.AsTensorSpan(), isBgr);
            return srcBmp;
        }

        #endif
    }
}
