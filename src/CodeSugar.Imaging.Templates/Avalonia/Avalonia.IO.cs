// GENERATOR_REQUIRES: Avalonia

#nullable disable

namespace __CODESUGAR_ROOTNAMESPACE__
{
    partial class CodeSugarImagingExtensions
    {
        public static Avalonia.Media.Imaging.Bitmap ReadAvaloniaBitmap(this __STREAMFUNC sf)
        {
            using(var s = sf.Invoke(System.IO.FileMode.Open))
            {
                return new Avalonia.Media.Imaging.Bitmap(s);
            }
        }        
    }
}
