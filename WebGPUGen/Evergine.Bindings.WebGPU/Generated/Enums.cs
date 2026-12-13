using System;

namespace Evergine.Bindings.WebGPU
{
	[Flags]
	public enum WGPUBufferUsage : ulong
	{
		None = 0x0000000000000000,
		MapRead = 0x0000000000000001,
		MapWrite = 0x0000000000000002,
		CopySrc = 0x0000000000000004,
		CopyDst = 0x0000000000000008,
		Index = 0x0000000000000010,
		Vertex = 0x0000000000000020,
		Uniform = 0x0000000000000040,
		Storage = 0x0000000000000080,
		Indirect = 0x0000000000000100,
		QueryResolve = 0x0000000000000200,
	}

	[Flags]
	public enum WGPUColorWriteMask : ulong
	{
		None = 0x0000000000000000,
		Red = 0x0000000000000001,
		Green = 0x0000000000000002,
		Blue = 0x0000000000000004,
		Alpha = 0x0000000000000008,
		All = 0x000000000000000F,
	}

	[Flags]
	public enum WGPUMapMode : ulong
	{
		None = 0x0000000000000000,
		Read = 0x0000000000000001,
		Write = 0x0000000000000002,
	}

	[Flags]
	public enum WGPUShaderStage : ulong
	{
		None = 0x0000000000000000,
		Vertex = 0x0000000000000001,
		Fragment = 0x0000000000000002,
		Compute = 0x0000000000000004,
	}

	[Flags]
	public enum WGPUTextureUsage : ulong
	{
		None = 0x0000000000000000,
		CopySrc = 0x0000000000000001,
		CopyDst = 0x0000000000000002,
		TextureBinding = 0x0000000000000004,
		StorageBinding = 0x0000000000000008,
		RenderAttachment = 0x0000000000000010,
		TransientAttachment = 0x0000000000000020,
	}

	public enum WGPUAdapterType
	{
		DiscreteGPU = 1,
		IntegratedGPU = 2,
		CPU = 3,
		Unknown = 4,
		Force32 = 2147483647,
	}

	public enum WGPUAddressMode
	{
		Undefined = 0,
		ClampToEdge = 1,
		Repeat = 2,
		MirrorRepeat = 3,
		Force32 = 2147483647,
	}

	public enum WGPUBackendType
	{
		Undefined = 0,
		Null = 1,
		WebGPU = 2,
		D3D11 = 3,
		D3D12 = 4,
		Metal = 5,
		Vulkan = 6,
		OpenGL = 7,
		OpenGLES = 8,
		Force32 = 2147483647,
	}

	public enum WGPUBlendFactor
	{
		Undefined = 0,
		Zero = 1,
		One = 2,
		Src = 3,
		OneMinusSrc = 4,
		SrcAlpha = 5,
		OneMinusSrcAlpha = 6,
		Dst = 7,
		OneMinusDst = 8,
		DstAlpha = 9,
		OneMinusDstAlpha = 10,
		SrcAlphaSaturated = 11,
		Constant = 12,
		OneMinusConstant = 13,
		Src1 = 14,
		OneMinusSrc1 = 15,
		Src1Alpha = 16,
		OneMinusSrc1Alpha = 17,
		Force32 = 2147483647,
	}

	public enum WGPUBlendOperation
	{
		Undefined = 0,
		Add = 1,
		Subtract = 2,
		ReverseSubtract = 3,
		Min = 4,
		Max = 5,
		Force32 = 2147483647,
	}

	public enum WGPUBufferBindingType
	{
		BindingNotUsed = 0,
		Undefined = 1,
		Uniform = 2,
		Storage = 3,
		ReadOnlyStorage = 4,
		Force32 = 2147483647,
	}

	public enum WGPUBufferMapState
	{
		Unmapped = 1,
		Pending = 2,
		Mapped = 3,
		Force32 = 2147483647,
	}

	public enum WGPUCallbackMode
	{
		WaitAnyOnly = 1,
		AllowProcessEvents = 2,
		AllowSpontaneous = 3,
		Force32 = 2147483647,
	}

	public enum WGPUCompareFunction
	{
		Undefined = 0,
		Never = 1,
		Less = 2,
		Equal = 3,
		LessEqual = 4,
		Greater = 5,
		NotEqual = 6,
		GreaterEqual = 7,
		Always = 8,
		Force32 = 2147483647,
	}

	public enum WGPUCompilationInfoRequestStatus
	{
		Success = 1,
		CallbackCancelled = 2,
		Force32 = 2147483647,
	}

	public enum WGPUCompilationMessageType
	{
		Error = 1,
		Warning = 2,
		Info = 3,
		Force32 = 2147483647,
	}

	public enum WGPUComponentSwizzle
	{
		Undefined = 0,
		Zero = 1,
		One = 2,
		R = 3,
		G = 4,
		B = 5,
		A = 6,
		Force32 = 2147483647,
	}

	public enum WGPUCompositeAlphaMode
	{
		Auto = 0,
		Opaque = 1,
		Premultiplied = 2,
		Unpremultiplied = 3,
		Inherit = 4,
		Force32 = 2147483647,
	}

	public enum WGPUCreatePipelineAsyncStatus
	{
		Success = 1,
		CallbackCancelled = 2,
		ValidationError = 3,
		InternalError = 4,
		Force32 = 2147483647,
	}

	public enum WGPUCullMode
	{
		Undefined = 0,
		None = 1,
		Front = 2,
		Back = 3,
		Force32 = 2147483647,
	}

	public enum WGPUDeviceLostReason
	{
		Unknown = 1,
		Destroyed = 2,
		CallbackCancelled = 3,
		FailedCreation = 4,
		Force32 = 2147483647,
	}

	public enum WGPUErrorFilter
	{
		Validation = 1,
		OutOfMemory = 2,
		Internal = 3,
		Force32 = 2147483647,
	}

	public enum WGPUErrorType
	{
		NoError = 1,
		Validation = 2,
		OutOfMemory = 3,
		Internal = 4,
		Unknown = 5,
		Force32 = 2147483647,
	}

	public enum WGPUFeatureLevel
	{
		Undefined = 0,
		Compatibility = 1,
		Core = 2,
		Force32 = 2147483647,
	}

	public enum WGPUFeatureName
	{
		CoreFeaturesAndLimits = 1,
		DepthClipControl = 2,
		Depth32FloatStencil8 = 3,
		TextureCompressionBC = 4,
		TextureCompressionBCSliced3D = 5,
		TextureCompressionETC2 = 6,
		TextureCompressionASTC = 7,
		TextureCompressionASTCSliced3D = 8,
		TimestampQuery = 9,
		IndirectFirstInstance = 10,
		ShaderF16 = 11,
		RG11B10UfloatRenderable = 12,
		BGRA8UnormStorage = 13,
		Float32Filterable = 14,
		Float32Blendable = 15,
		ClipDistances = 16,
		DualSourceBlending = 17,
		Subgroups = 18,
		TextureFormatsTier1 = 19,
		TextureFormatsTier2 = 20,
		PrimitiveIndex = 21,
		TextureComponentSwizzle = 22,
		SubgroupSizeControl = 23,
		TextureCompressionUnaligned = 24,
		AtomicVec2uMinMax = 25,
		Unorm16TextureFormats = 327692,
		MultiDrawIndirect = 327729,
		ChromiumExperimentalSubgroupMatrix = 327732,
		Force32 = 2147483647,
	}

	public enum WGPUFilterMode
	{
		Undefined = 0,
		Nearest = 1,
		Linear = 2,
		Force32 = 2147483647,
	}

	public enum WGPUFrontFace
	{
		Undefined = 0,
		CCW = 1,
		CW = 2,
		Force32 = 2147483647,
	}

	public enum WGPUIndexFormat
	{
		Undefined = 0,
		Uint16 = 1,
		Uint32 = 2,
		Force32 = 2147483647,
	}

	public enum WGPUInstanceFeatureName
	{
		TimedWaitAny = 1,
		ShaderSourceSPIRV = 2,
		MultipleDevicesPerAdapter = 3,
		Force32 = 2147483647,
	}

	public enum WGPULoadOp
	{
		Undefined = 0,
		Load = 1,
		Clear = 2,
		Force32 = 2147483647,
	}

	public enum WGPUMapAsyncStatus
	{
		Success = 1,
		CallbackCancelled = 2,
		Error = 3,
		Aborted = 4,
		Force32 = 2147483647,
	}

	public enum WGPUMipmapFilterMode
	{
		Undefined = 0,
		Nearest = 1,
		Linear = 2,
		Force32 = 2147483647,
	}

	public enum WGPUOptionalBool
	{
		False = 0,
		True = 1,
		Undefined = 2,
		Force32 = 2147483647,
	}

	public enum WGPUPopErrorScopeStatus
	{
		Success = 1,
		CallbackCancelled = 2,
		Error = 3,
		Force32 = 2147483647,
	}

	public enum WGPUPowerPreference
	{
		Undefined = 0,
		LowPower = 1,
		HighPerformance = 2,
		Force32 = 2147483647,
	}

	public enum WGPUPredefinedColorSpace
	{
		SRGB = 1,
		DisplayP3 = 2,
		Force32 = 2147483647,
	}

	public enum WGPUPresentMode
	{
		Undefined = 0,
		Fifo = 1,
		FifoRelaxed = 2,
		Immediate = 3,
		Mailbox = 4,
		Force32 = 2147483647,
	}

	public enum WGPUPrimitiveTopology
	{
		Undefined = 0,
		PointList = 1,
		LineList = 2,
		LineStrip = 3,
		TriangleList = 4,
		TriangleStrip = 5,
		Force32 = 2147483647,
	}

	public enum WGPUQueryType
	{
		Occlusion = 1,
		Timestamp = 2,
		Force32 = 2147483647,
	}

	public enum WGPUQueueWorkDoneStatus
	{
		Success = 1,
		CallbackCancelled = 2,
		Error = 3,
		Force32 = 2147483647,
	}

	public enum WGPURequestAdapterStatus
	{
		Success = 1,
		CallbackCancelled = 2,
		Unavailable = 3,
		Error = 4,
		Force32 = 2147483647,
	}

	public enum WGPURequestDeviceStatus
	{
		Success = 1,
		CallbackCancelled = 2,
		Error = 3,
		Force32 = 2147483647,
	}

	public enum WGPUSamplerBindingType
	{
		BindingNotUsed = 0,
		Undefined = 1,
		Filtering = 2,
		NonFiltering = 3,
		Comparison = 4,
		Force32 = 2147483647,
	}

	public enum WGPUStatus
	{
		Success = 1,
		Error = 2,
		Force32 = 2147483647,
	}

	public enum WGPUStencilOperation
	{
		Undefined = 0,
		Keep = 1,
		Zero = 2,
		Replace = 3,
		Invert = 4,
		IncrementClamp = 5,
		DecrementClamp = 6,
		IncrementWrap = 7,
		DecrementWrap = 8,
		Force32 = 2147483647,
	}

	public enum WGPUStorageTextureAccess
	{
		BindingNotUsed = 0,
		Undefined = 1,
		WriteOnly = 2,
		ReadOnly = 3,
		ReadWrite = 4,
		Force32 = 2147483647,
	}

	public enum WGPUStoreOp
	{
		Undefined = 0,
		Store = 1,
		Discard = 2,
		Force32 = 2147483647,
	}

	public enum WGPUSType
	{
		ShaderSourceSPIRV = 1,
		ShaderSourceWGSL = 2,
		RenderPassMaxDrawCount = 3,
		SurfaceSourceMetalLayer = 4,
		SurfaceSourceWindowsHWND = 5,
		SurfaceSourceXlibWindow = 6,
		SurfaceSourceWaylandSurface = 7,
		SurfaceSourceAndroidNativeWindow = 8,
		SurfaceSourceXCBWindow = 9,
		SurfaceColorManagement = 10,
		RequestAdapterWebXROptions = 11,
		TextureComponentSwizzleDescriptor = 12,
		ExternalTextureBindingLayout = 13,
		ExternalTextureBindingEntry = 14,
		CompatibilityModeLimits = 15,
		TextureBindingViewDimension = 16,
		EmscriptenSurfaceSourceCanvasHTMLSelector = 262144,
		AdapterPropertiesSubgroupMatrixConfigs = 327739,
		DawnCompilationMessageUtf16 = 327743,
		Force32 = 2147483647,
	}

	public enum WGPUSubgroupMatrixComponentType
	{
		F32 = 1,
		F16 = 2,
		U32 = 3,
		I32 = 4,
		U8 = 5,
		I8 = 6,
		Bf16 = 7,
		F8_e4m3 = 8,
		F8_e5m2 = 9,
		Force32 = 2147483647,
	}

	public enum WGPUSurfaceGetCurrentTextureStatus
	{
		SuccessOptimal = 1,
		SuccessSuboptimal = 2,
		Timeout = 3,
		Outdated = 4,
		Lost = 5,
		Error = 6,
		Force32 = 2147483647,
	}

	public enum WGPUTextureAspect
	{
		Undefined = 0,
		All = 1,
		StencilOnly = 2,
		DepthOnly = 3,
		Force32 = 2147483647,
	}

	public enum WGPUTextureDimension
	{
		Undefined = 0,
		_1D = 1,
		_2D = 2,
		_3D = 3,
		Force32 = 2147483647,
	}

	public enum WGPUTextureFormat
	{
		Undefined = 0,
		R8Unorm = 1,
		R8Snorm = 2,
		R8Uint = 3,
		R8Sint = 4,
		R16Unorm = 5,
		R16Snorm = 6,
		R16Uint = 7,
		R16Sint = 8,
		R16Float = 9,
		RG8Unorm = 10,
		RG8Snorm = 11,
		RG8Uint = 12,
		RG8Sint = 13,
		R32Float = 14,
		R32Uint = 15,
		R32Sint = 16,
		RG16Unorm = 17,
		RG16Snorm = 18,
		RG16Uint = 19,
		RG16Sint = 20,
		RG16Float = 21,
		RGBA8Unorm = 22,
		RGBA8UnormSrgb = 23,
		RGBA8Snorm = 24,
		RGBA8Uint = 25,
		RGBA8Sint = 26,
		BGRA8Unorm = 27,
		BGRA8UnormSrgb = 28,
		RGB10A2Uint = 29,
		RGB10A2Unorm = 30,
		RG11B10Ufloat = 31,
		RGB9E5Ufloat = 32,
		RG32Float = 33,
		RG32Uint = 34,
		RG32Sint = 35,
		RGBA16Unorm = 36,
		RGBA16Snorm = 37,
		RGBA16Uint = 38,
		RGBA16Sint = 39,
		RGBA16Float = 40,
		RGBA32Float = 41,
		RGBA32Uint = 42,
		RGBA32Sint = 43,
		Stencil8 = 44,
		Depth16Unorm = 45,
		Depth24Plus = 46,
		Depth24PlusStencil8 = 47,
		Depth32Float = 48,
		Depth32FloatStencil8 = 49,
		BC1RGBAUnorm = 50,
		BC1RGBAUnormSrgb = 51,
		BC2RGBAUnorm = 52,
		BC2RGBAUnormSrgb = 53,
		BC3RGBAUnorm = 54,
		BC3RGBAUnormSrgb = 55,
		BC4RUnorm = 56,
		BC4RSnorm = 57,
		BC5RGUnorm = 58,
		BC5RGSnorm = 59,
		BC6HRGBUfloat = 60,
		BC6HRGBFloat = 61,
		BC7RGBAUnorm = 62,
		BC7RGBAUnormSrgb = 63,
		ETC2RGB8Unorm = 64,
		ETC2RGB8UnormSrgb = 65,
		ETC2RGB8A1Unorm = 66,
		ETC2RGB8A1UnormSrgb = 67,
		ETC2RGBA8Unorm = 68,
		ETC2RGBA8UnormSrgb = 69,
		EACR11Unorm = 70,
		EACR11Snorm = 71,
		EACRG11Unorm = 72,
		EACRG11Snorm = 73,
		ASTC4x4Unorm = 74,
		ASTC4x4UnormSrgb = 75,
		ASTC5x4Unorm = 76,
		ASTC5x4UnormSrgb = 77,
		ASTC5x5Unorm = 78,
		ASTC5x5UnormSrgb = 79,
		ASTC6x5Unorm = 80,
		ASTC6x5UnormSrgb = 81,
		ASTC6x6Unorm = 82,
		ASTC6x6UnormSrgb = 83,
		ASTC8x5Unorm = 84,
		ASTC8x5UnormSrgb = 85,
		ASTC8x6Unorm = 86,
		ASTC8x6UnormSrgb = 87,
		ASTC8x8Unorm = 88,
		ASTC8x8UnormSrgb = 89,
		ASTC10x5Unorm = 90,
		ASTC10x5UnormSrgb = 91,
		ASTC10x6Unorm = 92,
		ASTC10x6UnormSrgb = 93,
		ASTC10x8Unorm = 94,
		ASTC10x8UnormSrgb = 95,
		ASTC10x10Unorm = 96,
		ASTC10x10UnormSrgb = 97,
		ASTC12x10Unorm = 98,
		ASTC12x10UnormSrgb = 99,
		ASTC12x12Unorm = 100,
		ASTC12x12UnormSrgb = 101,
		Force32 = 2147483647,
	}

	public enum WGPUTextureSampleType
	{
		BindingNotUsed = 0,
		Undefined = 1,
		Float = 2,
		UnfilterableFloat = 3,
		Depth = 4,
		Sint = 5,
		Uint = 6,
		Force32 = 2147483647,
	}

	public enum WGPUTextureViewDimension
	{
		Undefined = 0,
		_1D = 1,
		_2D = 2,
		_2DArray = 3,
		Cube = 4,
		CubeArray = 5,
		_3D = 6,
		Force32 = 2147483647,
	}

	public enum WGPUToneMappingMode
	{
		Standard = 1,
		Extended = 2,
		Force32 = 2147483647,
	}

	public enum WGPUVertexFormat
	{
		Uint8 = 1,
		Uint8x2 = 2,
		Uint8x4 = 3,
		Sint8 = 4,
		Sint8x2 = 5,
		Sint8x4 = 6,
		Unorm8 = 7,
		Unorm8x2 = 8,
		Unorm8x4 = 9,
		Snorm8 = 10,
		Snorm8x2 = 11,
		Snorm8x4 = 12,
		Uint16 = 13,
		Uint16x2 = 14,
		Uint16x4 = 15,
		Sint16 = 16,
		Sint16x2 = 17,
		Sint16x4 = 18,
		Unorm16 = 19,
		Unorm16x2 = 20,
		Unorm16x4 = 21,
		Snorm16 = 22,
		Snorm16x2 = 23,
		Snorm16x4 = 24,
		Float16 = 25,
		Float16x2 = 26,
		Float16x4 = 27,
		Float32 = 28,
		Float32x2 = 29,
		Float32x3 = 30,
		Float32x4 = 31,
		Uint32 = 32,
		Uint32x2 = 33,
		Uint32x3 = 34,
		Uint32x4 = 35,
		Sint32 = 36,
		Sint32x2 = 37,
		Sint32x3 = 38,
		Sint32x4 = 39,
		Unorm10_10_10_2 = 40,
		Unorm8x4BGRA = 41,
		Snorm10_10_10_2 = 42,
		Force32 = 2147483647,
	}

	public enum WGPUVertexStepMode
	{
		Undefined = 0,
		Vertex = 1,
		Instance = 2,
		Force32 = 2147483647,
	}

	public enum WGPUWaitStatus
	{
		Success = 1,
		TimedOut = 2,
		Error = 3,
		Force32 = 2147483647,
	}

	public enum WGPUWGSLLanguageFeatureName
	{
		ReadonlyAndReadwriteStorageTextures = 1,
		Packed4x8IntegerDotProduct = 2,
		UnrestrictedPointerParameters = 3,
		PointerCompositeAccess = 4,
		UniformBufferStandardLayout = 5,
		SubgroupId = 6,
		TextureAndSamplerLet = 7,
		SubgroupUniformity = 8,
		TextureFormatsTier1 = 9,
		LinearIndexing = 10,
		ImmediateAddressSpace = 11,
		BufferView = 12,
		SwizzleAssignment = 13,
		FragmentDepth = 14,
		Force32 = 2147483647,
	}

}
