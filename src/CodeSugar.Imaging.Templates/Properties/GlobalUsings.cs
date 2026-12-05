

global using __LOGLEVEL = System.Diagnostics.TraceEventType;
global using __LOGGER = System.IProgress<string>;

global using __XY = System.Numerics.Vector2;
global using __XYZ = System.Numerics.Vector3;
global using __XYZW = System.Numerics.Vector4;

global using __SIZE = System.Drawing.Size;
global using __STREAMFUNC = System.Func<System.IO.FileMode, System.IO.Stream>;


#if NET10_0_OR_GREATER && __REFERENCES_SYSTEMNUMERICSTENSORS
global using __RWTENSOR = System.Numerics.Tensors.ITensor;
global using __ROTENSOR = System.Numerics.Tensors.IReadOnlyTensor;
global using __RWTENSORSPANB = System.Numerics.Tensors.TensorSpan<byte>;
global using __ROTENSORSPANB = System.Numerics.Tensors.ReadOnlyTensorSpan<byte>;
global using __RWTENSORSPANF = System.Numerics.Tensors.TensorSpan<float>;
global using __ROTENSORSPANF = System.Numerics.Tensors.ReadOnlyTensorSpan<float>;


global using __ITENSOR = System.Numerics.Tensors.ITensor;
global using __TENSOR = System.Numerics.Tensors.Tensor<float>;
global using __TENSORSPAN = System.Numerics.Tensors.TensorSpan<float>;
global using __READONLYTENSORSPAN = System.Numerics.Tensors.ReadOnlyTensorSpan<float>;
#endif