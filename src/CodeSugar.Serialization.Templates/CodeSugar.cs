using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

#nullable disable

using __METHODOPTIONS = System.Runtime.CompilerServices.MethodImplOptions;

namespace __CODESUGAR_ROOTNAMESPACE__
{
    internal static partial class CodeSugarSerializationExtensions
    {

        #if NETSTANDARD1_6_OR_GREATER
        private const __METHODOPTIONS AGRESSIVE = __METHODOPTIONS.AggressiveInlining;
        #else
        private const __METHODOPTIONS AGRESSIVE = __METHODOPTIONS.AggressiveInlining | __METHODOPTIONS.AggressiveOptimization;
        #endif

        #if NET6_0_OR_GREATER
        private const DynamicallyAccessedMemberTypes STRUCTMEMBERTYPES = DynamicallyAccessedMemberTypes.PublicFields | DynamicallyAccessedMemberTypes.NonPublicFields;
        #endif        

        private static void _CheckUnmanagedTypeIsSerializable<T>(bool isBigEndian) where T : unmanaged
        {
            if (BitConverter.IsLittleEndian && !isBigEndian) return;

            // under these circumstances, these types would be wrongly serialized because the element order would also be reversed.

            if (Type.GetTypeCode(typeof(T)) == TypeCode.Empty) throw new NotImplementedException($"Composite values not supported on Big Endian");            
        }

        #if NETSTANDARD

        /// <summary>
        /// NetStandard CUSTOM implementation for missing System.Runtime.CompilerServices.Unsafe
        /// </summary>
        static class Unsafe
        {
            public static TTo As<TFrom, TTo>(ref TFrom source)
            {
                return (TTo)(Object)source;
            }

            public static int SizeOf<T>() where T:unmanaged
            {
                return System.Runtime.InteropServices.Marshal.SizeOf<T>();
            }
        }

        #endif
    }
}


