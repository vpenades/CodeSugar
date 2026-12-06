// GENERATOR_REQUIRES: Microsoft.ML.OnnxRuntime.Managed

using System;
using System.Linq;
using System.Numerics;

#nullable disable

using __TYPECODE = System.TypeCode;

namespace __CODESUGAR_ROOTNAMESPACE__
{
    internal static partial class CodeSugarNumericsExtensions
    {
        public static Type GetElementType(this __ONNXTENSORBASE tensor)
        {
            return tensor.GetTypeInfo().ElementType.GetElementType();
        }

        public static __TYPECODE ToTypeCode(this __ONNXTENSORTYPECODE etype)
        {
            switch (etype)
            {
                case __ONNXTENSORTYPECODE.Bool: return __TYPECODE.Boolean;

                case __ONNXTENSORTYPECODE.Int8: return __TYPECODE.SByte;
                case __ONNXTENSORTYPECODE.UInt8: return __TYPECODE.Byte;

                case __ONNXTENSORTYPECODE.Int16: return __TYPECODE.Int16;
                case __ONNXTENSORTYPECODE.UInt16: return __TYPECODE.UInt16;

                case __ONNXTENSORTYPECODE.Int32: return __TYPECODE.Int32;
                case __ONNXTENSORTYPECODE.UInt32: return __TYPECODE.UInt32;

                case __ONNXTENSORTYPECODE.Int64: return __TYPECODE.Int64;
                case __ONNXTENSORTYPECODE.UInt64: return __TYPECODE.UInt64;

                case __ONNXTENSORTYPECODE.Float16: break;
                case __ONNXTENSORTYPECODE.Float: return __TYPECODE.Single;
                case __ONNXTENSORTYPECODE.Double: return __TYPECODE.Double;

                case __ONNXTENSORTYPECODE.String: return __TYPECODE.String;

                case __ONNXTENSORTYPECODE.Complex64: break;
            }

            throw new NotSupportedException(etype.ToString());
        }

        public static __ONNXTENSORTYPECODE ToTensorElementType(this __TYPECODE etype)
        {
            switch (etype)
            {
                case __TYPECODE.Boolean: return __ONNXTENSORTYPECODE.Bool;

                case __TYPECODE.SByte: return __ONNXTENSORTYPECODE.Int8;
                case __TYPECODE.Byte: return __ONNXTENSORTYPECODE.UInt8;

                case __TYPECODE.Int16: return __ONNXTENSORTYPECODE.Int16;
                case __TYPECODE.UInt16: return __ONNXTENSORTYPECODE.UInt16;

                case __TYPECODE.Int32: return __ONNXTENSORTYPECODE.Int32;
                case __TYPECODE.UInt32: return __ONNXTENSORTYPECODE.UInt32;

                case __TYPECODE.Int64: return __ONNXTENSORTYPECODE.Int64;
                case __TYPECODE.UInt64: return __ONNXTENSORTYPECODE.UInt64;

                // case __TYPECODE.Float16: break;
                case __TYPECODE.Single: return __ONNXTENSORTYPECODE.Float;
                case __TYPECODE.Double: return __ONNXTENSORTYPECODE.Double;

                case __TYPECODE.String: return __ONNXTENSORTYPECODE.String;

                // case __TYPECODE.Complex64: break;
            }

            throw new NotSupportedException(etype.ToString());
        }        

        public static Type GetElementType(this __ONNXTENSORTYPECODE etype)
        {
            switch (etype)
            {
                case __ONNXTENSORTYPECODE.Bool: return typeof(Boolean);

                case __ONNXTENSORTYPECODE.Int8: return typeof(SByte);
                case __ONNXTENSORTYPECODE.UInt8: return typeof(Byte);

                case __ONNXTENSORTYPECODE.Int16: return typeof(Int16);
                case __ONNXTENSORTYPECODE.UInt16: return typeof(UInt16);

                case __ONNXTENSORTYPECODE.Int32: return typeof(Int32);
                case __ONNXTENSORTYPECODE.UInt32: return typeof(UInt32);

                case __ONNXTENSORTYPECODE.Int64: return typeof(Int64);
                case __ONNXTENSORTYPECODE.UInt64: return typeof(UInt64);

                #if NET5_0_OR_GREATER
                case __ONNXTENSORTYPECODE.Float16: return typeof(Half);
                #endif
                case __ONNXTENSORTYPECODE.Float: return typeof(Single);
                case __ONNXTENSORTYPECODE.Double: return typeof(Double);

                case __ONNXTENSORTYPECODE.String: return typeof(String);

                case __ONNXTENSORTYPECODE.Complex64: return typeof(Complex); //  needs checking

                default: throw new NotImplementedException(etype.ToString());
            }
        }
    }
}
