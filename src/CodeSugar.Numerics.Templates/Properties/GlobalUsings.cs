
global using __LOGLEVEL = System.Diagnostics.TraceEventType;
global using __LOGGER = System.IProgress<string>;

global using __XY = System.Numerics.Vector2;
global using __XYZ = System.Numerics.Vector3;
global using __XYZW = System.Numerics.Vector4;

global using __STREAMFUNC = System.Func<System.IO.FileMode, System.IO.Stream>;

#if NET
global using __SIZEOFAPI = System.Runtime.CompilerServices.Unsafe;
#else
global using __SIZEOFAPI = System.Runtime.InteropServices.Marshal;
#endif


#if NET10_0_OR_GREATER && __REFERENCES_SYSTEMNUMERICSTENSORS
global using __TENSORS = System.Numerics.Tensors;
global using __RWTENSOR = System.Numerics.Tensors.ITensor;
global using __ROTENSOR = System.Numerics.Tensors.IReadOnlyTensor;
global using __RWTENSORSPANB = System.Numerics.Tensors.TensorSpan<byte>;
global using __ROTENSORSPANB = System.Numerics.Tensors.ReadOnlyTensorSpan<byte>;
global using __RWTENSORSPANF = System.Numerics.Tensors.TensorSpan<float>;
global using __ROTENSORSPANF = System.Numerics.Tensors.ReadOnlyTensorSpan<float>;
#endif


#if __REFERENCES_MICROSOFTMLONNXRUNTIMEMANAGED
global using __ONNX = Microsoft.ML.OnnxRuntime;

global using __ONNXNAMEDVALUE = Microsoft.ML.OnnxRuntime.NamedOnnxValue;
global using __ONNXNODEMETADATA = Microsoft.ML.OnnxRuntime.NodeMetadata;

global using __ONNXORTVALUE = Microsoft.ML.OnnxRuntime.OrtValue;
global using __ONNXORTVALUEINFO = Microsoft.ML.OnnxRuntime.OrtTensorTypeAndShapeInfo;

global using __ONNXTENSORS = Microsoft.ML.OnnxRuntime.Tensors;
global using __ONNXTENSORBASE = Microsoft.ML.OnnxRuntime.Tensors.TensorBase;
global using __ONNXTENSORTYPECODE = Microsoft.ML.OnnxRuntime.Tensors.TensorElementType;
#endif