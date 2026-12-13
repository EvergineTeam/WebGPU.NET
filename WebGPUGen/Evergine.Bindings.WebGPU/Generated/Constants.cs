namespace Evergine.Bindings.WebGPU
{
	public static partial class WebGPUNative
	{
		public const uint WGPU_TRUE = 1U;
		public const uint WGPU_FALSE = 0U;
		public const ulong WGPU_ARRAY_LAYER_COUNT_UNDEFINED = 0xffffffffUL;
		public const ulong WGPU_COPY_STRIDE_UNDEFINED = 0xffffffffUL;
		public const float WGPU_DEPTH_CLEAR_VALUE_UNDEFINED = float.NaN;
		public const ulong WGPU_DEPTH_SLICE_UNDEFINED = 0xffffffffUL;
		public const ulong WGPU_LIMIT_U32_UNDEFINED = 0xffffffffUL;
		public const ulong WGPU_LIMIT_U64_UNDEFINED = 0xffffffffffffffffUL;
		public const ulong WGPU_MIP_LEVEL_COUNT_UNDEFINED = 0xffffffffUL;
		public const ulong WGPU_QUERY_SET_INDEX_UNDEFINED = 0xffffffffUL;
		public static readonly nuint WGPU_STRLEN = nuint.MaxValue;
		public static readonly nuint WGPU_WHOLE_MAP_SIZE = nuint.MaxValue;
		public const ulong WGPU_WHOLE_SIZE = 0xffffffffffffffffUL;
	}
}
