namespace Vulkan;

/// <summary>
/// Available image formats.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkFormat.html">VkFormat</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum Format : uint
{
	Undefined = 0,
	R4G4UNormPack8 = 1,
	R4G4B4A4UNormPack16 = 2,
	B4G4R4A4UNormPack16 = 3,
	R5G6B5UNormPack16 = 4,
	B5G6R5UNormPack16 = 5,
	R5G5B5A1UNormPack16 = 6,
	B5G5R5A1UNormPack16 = 7,
	A1R5G5B5UNormPack16 = 8,
	R8UNorm = 9,
	R8SNorm = 10,
	R8UScaled = 11,
	R8SScaled = 12,
	R8UInt = 13,
	R8SInt = 14,
	R8SRGB = 15,
	R8G8UNorm = 16,
	R8G8SNorm = 17,
	R8G8UScaled = 18,
	R8G8SScaled = 19,
	R8G8UInt = 20,
	R8G8SInt = 21,
	R8G8SRGB = 22,
	R8G8B8UNorm = 23,
	R8G8B8SNorm = 24,
	R8G8B8UScaled = 25,
	R8G8B8SScaled = 26,
	R8G8B8UInt = 27,
	R8G8B8SInt = 28,
	R8G8B8SRGB = 29,
	B8G8R8UNorm = 30,
	B8G8R8SNorm = 31,
	B8G8R8UScaled = 32,
	B8G8R8SScaled = 33,
	B8G8R8UInt = 34,
	B8G8R8SInt = 35,
	B8G8R8SRGB = 36,
	R8G8B8A8UNorm = 37,
	R8G8B8A8SNorm = 38,
	R8G8B8A8UScaled = 39,
	R8G8B8A8SScaled = 40,
	R8G8B8A8UInt = 41,
	R8G8B8A8SInt = 42,
	R8G8B8A8SRGB = 43,
	B8G8R8A8UNorm = 44,
	B8G8R8A8SNorm = 45,
	B8G8R8A8UScaled = 46,
	B8G8R8A8SScaled = 47,
	B8G8R8A8UInt = 48,
	B8G8R8A8SInt = 49,
	B8G8R8A8SRGB = 50,
	A8B8G8R8UNormPack32 = 51,
	A8B8G8R8SNormPack32 = 52,
	A8B8G8R8UScaledPack32 = 53,
	A8B8G8R8SScaledPack32 = 54,
	A8B8G8R8UIntPack32 = 55,
	A8B8G8R8SIntPack32 = 56,
	A8B8G8R8SRGBPack32 = 57,
	A2R10G10B10UNormPack32 = 58,
	A2R10G10B10SNormPack32 = 59,
	A2R10G10B10UScaledPack32 = 60,
	A2R10G10B10SScaledPack32 = 61,
	A2R10G10B10UIntPack32 = 62,
	A2R10G10B10SIntPack32 = 63,
	A2B10G10R10UNormPack32 = 64,
	A2B10G10R10SNormPack32 = 65,
	A2B10G10R10UScaledPack32 = 66,
	A2B10G10R10SScaledPack32 = 67,
	A2B10G10R10UIntPack32 = 68,
	A2B10G10R10SIntPack32 = 69,
	R16UNorm = 70,
	R16SNorm = 71,
	R16UScaled = 72,
	R16SScaled = 73,
	R16UInt = 74,
	R16SInt = 75,
	R16SFloat = 76,
	R16G16UNorm = 77,
	R16G16SNorm = 78,
	R16G16UScaled = 79,
	R16G16SScaled = 80,
	R16G16UInt = 81,
	R16G16SInt = 82,
	R16G16SFloat = 83,
	R16G16B16UNorm = 84,
	R16G16B16SNorm = 85,
	R16G16B16UScaled = 86,
	R16G16B16SScaled = 87,
	R16G16B16UInt = 88,
	R16G16B16SInt = 89,
	R16G16B16SFloat = 90,
	R16G16B16A16UNorm = 91,
	R16G16B16A16SNorm = 92,
	R16G16B16A16UScaled = 93,
	R16G16B16A16SScaled = 94,
	R16G16B16A16UInt = 95,
	R16G16B16A16SInt = 96,
	R16G16B16A16SFloat = 97,
	R32UInt = 98,
	R32SInt = 99,
	R32SFloat = 100,
	R32G32UInt = 101,
	R32G32SInt = 102,
	R32G32SFloat = 103,
	R32G32B32UInt = 104,
	R32G32B32SInt = 105,
	R32G32B32SFloat = 106,
	R32G32B32A32UInt = 107,
	R32G32B32A32SInt = 108,
	R32G32B32A32SFloat = 109,
	R64UInt = 110,
	R64SInt = 111,
	R64SFloat = 112,
	R64G64UInt = 113,
	R64G64SInt = 114,
	R64G64SFloat = 115,
	R64G64B64UInt = 116,
	R64G64B64SInt = 117,
	R64G64B64SFloat = 118,
	R64G64B64A64UInt = 119,
	R64G64B64A64SInt = 120,
	R64G64B64A64SFloat = 121,
	B10G11R11UFloatPack32 = 122,
	E5B9G9R9UFloatPack32 = 123,
	D16UNorm = 124,
	X8D24UNormPack32 = 125,
	D32SFloat = 126,
	S8UInt = 127,
	D16UNormS8UInt = 128,
	D24UNormS8UInt = 129,
	D32SFloatS8UInt = 130,
	BC1RGBUNormBlock = 131,
	BC1RGBSRGBBlock = 132,
	BC1RGBAUNormBlock = 133,
	BC1RGBASRGBBlock = 134,
	BC2UNormBlock = 135,
	BC2SRGBBlock = 136,
	BC3UNormBlock = 137,
	BC3SRGBBlock = 138,
	BC4UNormBlock = 139,
	BC4SNormBlock = 140,
	BC5UNormBlock = 141,
	BC5SNormBlock = 142,
	BC6HUFloatBlock = 143,
	BC6HSFloatBlock = 144,
	BC7UNormBlock = 145,
	BC7SRGBBlock = 146,
	ETC2R8G8B8UNormBlock = 147,
	ETC2R8G8B8SRGBBlock = 148,
	ETC2R8G8B8A1UNormBlock = 149,
	ETC2R8G8B8A1SRGBBlock = 150,
	ETC2R8G8B8A8UNormBlock = 151,
	ETC2R8G8B8A8SRGBBlock = 152,
	EACR11UNormBlock = 153,
	EACR11SNormBlock = 154,
	EACR11G11UNormBlock = 155,
	EACR11G11SNormBlock = 156,
	ASTC4x4UNormBlock = 157,
	ASTC4x4SRGBBlock = 158,
	ASTC5x4UNormBlock = 159,
	ASTC5x4SRGBBlock = 160,
	ASTC5x5UNormBlock = 161,
	ASTC5x5SRGBBlock = 162,
	ASTC6x5UNormBlock = 163,
	ASTC6x5SRGBBlock = 164,
	ASTC6x6UNormBlock = 165,
	ASTC6x6SRGBBlock = 166,
	ASTC8x5UNormBlock = 167,
	ASTC8x5SRGBBlock = 168,
	ASTC8x6UNormBlock = 169,
	ASTC8x6SRGBBlock = 170,
	ASTC8x8UNormBlock = 171,
	ASTC8x8SRGBBlock = 172,
	ASTC10x5UNormBlock = 173,
	ASTC10x5SRGBBlock = 174,
	ASTC10x6UNormBlock = 175,
	ASTC10x6SRGBBlock = 176,
	ASTC10x8UNormBlock = 177,
	ASTC10x8SRGBBlock = 178,
	ASTC10x10UNormBlock = 179,
	ASTC10x10SRGBBlock = 180,
	ASTC12x10UNormBlock = 181,
	ASTC12x10SRGBBlock = 182,
	ASTC12x12UNormBlock = 183,
	ASTC12x12SRGBBlock = 184,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	G8B8G8R8422UNorm = 1000156000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	B8G8R8G8422UNorm = 1000156001,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	G8B8R83Plane420UNorm = 1000156002,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	G8B8R82Plane420UNorm = 1000156003,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	G8B8R83Plane422UNorm = 1000156004,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	G8B8R82Plane422UNorm = 1000156005,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	G8B8R83Plane444UNorm = 1000156006,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	R10X6UNormPack16 = 1000156007,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	R10X6G10X6UNorm2Pack16 = 1000156008,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	R10X6G10X6B10X6A10X6UNorm4Pack16 = 1000156009,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	G10X6B10X6G10X6R10X6422UNorm4Pack16 = 1000156010,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	B10X6G10X6R10X6G10X6422UNorm4Pack16 = 1000156011,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	G10X6B10X6R10X63Plane420UNorm3Pack16 = 1000156012,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	G10X6B10X6R10X62Plane420UNorm3Pack16 = 1000156013,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	G10X6B10X6R10X63Plane422UNorm3Pack16 = 1000156014,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	G10X6B10X6R10X62Plane422UNorm3Pack16 = 1000156015,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	G10X6B10X6R10X63Plane444UNorm3Pack16 = 1000156016,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	R12X4UNormPack16 = 1000156017,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	R12X4G12X4UNorm2Pack16 = 1000156018,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	R12X4G12X4B12X4A12X4UNorm4Pack16 = 1000156019,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	G12X4B12X4G12X4R12X4422UNorm4Pack16 = 1000156020,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	B12X4G12X4R12X4G12X4422UNorm4Pack16 = 1000156021,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	G12X4B12X4R12X43Plane420UNorm3Pack16 = 1000156022,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	G12X4B12X4R12X42Plane420UNorm3Pack16 = 1000156023,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	G12X4B12X4R12X43Plane422UNorm3Pack16 = 1000156024,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	G12X4B12X4R12X42Plane422UNorm3Pack16 = 1000156025,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	G12X4B12X4R12X43Plane444UNorm3Pack16 = 1000156026,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	G16B16G16R16422UNorm = 1000156027,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	B16G16R16G16422UNorm = 1000156028,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	G16B16R163Plane420UNorm = 1000156029,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	G16B16R162Plane420UNorm = 1000156030,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	G16B16R163Plane422UNorm = 1000156031,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	G16B16R162Plane422UNorm = 1000156032,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	G16B16R163Plane444UNorm = 1000156033,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	G8B8R82Plane444UNorm = 1000330000,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	G10X6B10X6R10X62Plane444UNorm3Pack16 = 1000330001,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	G12X4B12X4R12X42Plane444UNorm3Pack16 = 1000330002,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	G16B16R162Plane444UNorm = 1000330003,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	A4R4G4B4UNormPack16 = 1000340000,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	A4B4G4R4UNormPack16 = 1000340001,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	ASTC4x4SFloatBlock = 1000066000,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	ASTC5x4SFloatBlock = 1000066001,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	ASTC5x5SFloatBlock = 1000066002,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	ASTC6x5SFloatBlock = 1000066003,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	ASTC6x6SFloatBlock = 1000066004,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	ASTC8x5SFloatBlock = 1000066005,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	ASTC8x6SFloatBlock = 1000066006,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	ASTC8x8SFloatBlock = 1000066007,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	ASTC10x5SFloatBlock = 1000066008,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	ASTC10x6SFloatBlock = 1000066009,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	ASTC10x8SFloatBlock = 1000066010,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	ASTC10x10SFloatBlock = 1000066011,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	ASTC12x10SFloatBlock = 1000066012,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	ASTC12x12SFloatBlock = 1000066013,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	A1B5G5R5UNormPack16 = 1000470000,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	A8UNorm = 1000470001,
	/// <remarks>Provided by: VK_IMG_format_pvrtc</remarks>
	PVRTC12BPPUNormBlockIMG = 1000054000,
	/// <remarks>Provided by: VK_IMG_format_pvrtc</remarks>
	PVRTC14BPPUNormBlockIMG = 1000054001,
	/// <remarks>Provided by: VK_IMG_format_pvrtc</remarks>
	PVRTC22BPPUNormBlockIMG = 1000054002,
	/// <remarks>Provided by: VK_IMG_format_pvrtc</remarks>
	PVRTC24BPPUNormBlockIMG = 1000054003,
	/// <remarks>Provided by: VK_IMG_format_pvrtc</remarks>
	PVRTC12BPPSRGBBlockIMG = 1000054004,
	/// <remarks>Provided by: VK_IMG_format_pvrtc</remarks>
	PVRTC14BPPSRGBBlockIMG = 1000054005,
	/// <remarks>Provided by: VK_IMG_format_pvrtc</remarks>
	PVRTC22BPPSRGBBlockIMG = 1000054006,
	/// <remarks>Provided by: VK_IMG_format_pvrtc</remarks>
	PVRTC24BPPSRGBBlockIMG = 1000054007,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC3x3x3UNormBlockEXT = 1000288000,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC3x3x3SRGBBlockEXT = 1000288001,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC3x3x3SFloatBlockEXT = 1000288002,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC4x3x3UNormBlockEXT = 1000288003,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC4x3x3SRGBBlockEXT = 1000288004,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC4x3x3SFloatBlockEXT = 1000288005,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC4x4x3UNormBlockEXT = 1000288006,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC4x4x3SRGBBlockEXT = 1000288007,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC4x4x3SFloatBlockEXT = 1000288008,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC4x4x4UNormBlockEXT = 1000288009,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC4x4x4SRGBBlockEXT = 1000288010,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC4x4x4SFloatBlockEXT = 1000288011,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC5x4x4UNormBlockEXT = 1000288012,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC5x4x4SRGBBlockEXT = 1000288013,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC5x4x4SFloatBlockEXT = 1000288014,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC5x5x4UNormBlockEXT = 1000288015,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC5x5x4SRGBBlockEXT = 1000288016,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC5x5x4SFloatBlockEXT = 1000288017,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC5x5x5UNormBlockEXT = 1000288018,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC5x5x5SRGBBlockEXT = 1000288019,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC5x5x5SFloatBlockEXT = 1000288020,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC6x5x5UNormBlockEXT = 1000288021,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC6x5x5SRGBBlockEXT = 1000288022,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC6x5x5SFloatBlockEXT = 1000288023,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC6x6x5UNormBlockEXT = 1000288024,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC6x6x5SRGBBlockEXT = 1000288025,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC6x6x5SFloatBlockEXT = 1000288026,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC6x6x6UNormBlockEXT = 1000288027,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC6x6x6SRGBBlockEXT = 1000288028,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_3d</remarks>
	ASTC6x6x6SFloatBlockEXT = 1000288029,
	/// <remarks>Provided by: VK_ARM_tensors</remarks>
	R8BoolARM = 1000460000,
	/// <remarks>Provided by: VK_KHR_shader_bfloat16 with VK_ARM_tensors</remarks>
	R16SFloatFPENCODINGBFloat16ARM = 1000460001,
	/// <remarks>Provided by: VK_EXT_shader_float8 with VK_ARM_tensors</remarks>
	R8SFloatFPENCODINGFloat8E4M3ARM = 1000460002,
	/// <remarks>Provided by: VK_EXT_shader_float8 with VK_ARM_tensors</remarks>
	R8SFloatFPENCODINGFloat8E5M2ARM = 1000460003,
	/// <remarks>Provided by: VK_NV_optical_flow</remarks>
	R16G16SFixed5NV = 1000464000,
	/// <remarks>Provided by: VK_ARM_format_pack</remarks>
	R10X6UIntPack16ARM = 1000609000,
	/// <remarks>Provided by: VK_ARM_format_pack</remarks>
	R10X6G10X6UInt2Pack16ARM = 1000609001,
	/// <remarks>Provided by: VK_ARM_format_pack</remarks>
	R10X6G10X6B10X6A10X6UInt4Pack16ARM = 1000609002,
	/// <remarks>Provided by: VK_ARM_format_pack</remarks>
	R12X4UIntPack16ARM = 1000609003,
	/// <remarks>Provided by: VK_ARM_format_pack</remarks>
	R12X4G12X4UInt2Pack16ARM = 1000609004,
	/// <remarks>Provided by: VK_ARM_format_pack</remarks>
	R12X4G12X4B12X4A12X4UInt4Pack16ARM = 1000609005,
	/// <remarks>Provided by: VK_ARM_format_pack</remarks>
	R14X2UIntPack16ARM = 1000609006,
	/// <remarks>Provided by: VK_ARM_format_pack</remarks>
	R14X2G14X2UInt2Pack16ARM = 1000609007,
	/// <remarks>Provided by: VK_ARM_format_pack</remarks>
	R14X2G14X2B14X2A14X2UInt4Pack16ARM = 1000609008,
	/// <remarks>Provided by: VK_ARM_format_pack</remarks>
	R14X2UNormPack16ARM = 1000609009,
	/// <remarks>Provided by: VK_ARM_format_pack</remarks>
	R14X2G14X2UNorm2Pack16ARM = 1000609010,
	/// <remarks>Provided by: VK_ARM_format_pack</remarks>
	R14X2G14X2B14X2A14X2UNorm4Pack16ARM = 1000609011,
	/// <remarks>Provided by: VK_ARM_format_pack</remarks>
	G14X2B14X2R14X22Plane420UNorm3Pack16ARM = 1000609012,
	/// <remarks>Provided by: VK_ARM_format_pack</remarks>
	G14X2B14X2R14X22Plane422UNorm3Pack16ARM = 1000609013,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_hdr</remarks>
	ASTC4x4SFloatBlockEXT = ASTC4x4SFloatBlock,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_hdr</remarks>
	ASTC5x4SFloatBlockEXT = ASTC5x4SFloatBlock,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_hdr</remarks>
	ASTC5x5SFloatBlockEXT = ASTC5x5SFloatBlock,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_hdr</remarks>
	ASTC6x5SFloatBlockEXT = ASTC6x5SFloatBlock,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_hdr</remarks>
	ASTC6x6SFloatBlockEXT = ASTC6x6SFloatBlock,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_hdr</remarks>
	ASTC8x5SFloatBlockEXT = ASTC8x5SFloatBlock,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_hdr</remarks>
	ASTC8x6SFloatBlockEXT = ASTC8x6SFloatBlock,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_hdr</remarks>
	ASTC8x8SFloatBlockEXT = ASTC8x8SFloatBlock,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_hdr</remarks>
	ASTC10x5SFloatBlockEXT = ASTC10x5SFloatBlock,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_hdr</remarks>
	ASTC10x6SFloatBlockEXT = ASTC10x6SFloatBlock,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_hdr</remarks>
	ASTC10x8SFloatBlockEXT = ASTC10x8SFloatBlock,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_hdr</remarks>
	ASTC10x10SFloatBlockEXT = ASTC10x10SFloatBlock,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_hdr</remarks>
	ASTC12x10SFloatBlockEXT = ASTC12x10SFloatBlock,
	/// <remarks>Provided by: VK_EXT_texture_compression_astc_hdr</remarks>
	ASTC12x12SFloatBlockEXT = ASTC12x12SFloatBlock,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	G8B8G8R8422UNormKHR = G8B8G8R8422UNorm,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	B8G8R8G8422UNormKHR = B8G8R8G8422UNorm,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	G8B8R83Plane420UNormKHR = G8B8R83Plane420UNorm,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	G8B8R82Plane420UNormKHR = G8B8R82Plane420UNorm,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	G8B8R83Plane422UNormKHR = G8B8R83Plane422UNorm,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	G8B8R82Plane422UNormKHR = G8B8R82Plane422UNorm,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	G8B8R83Plane444UNormKHR = G8B8R83Plane444UNorm,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	R10X6UNormPack16KHR = R10X6UNormPack16,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	R10X6G10X6UNorm2Pack16KHR = R10X6G10X6UNorm2Pack16,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	R10X6G10X6B10X6A10X6UNorm4Pack16KHR = R10X6G10X6B10X6A10X6UNorm4Pack16,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	G10X6B10X6G10X6R10X6422UNorm4Pack16KHR = G10X6B10X6G10X6R10X6422UNorm4Pack16,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	B10X6G10X6R10X6G10X6422UNorm4Pack16KHR = B10X6G10X6R10X6G10X6422UNorm4Pack16,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	G10X6B10X6R10X63Plane420UNorm3Pack16KHR = G10X6B10X6R10X63Plane420UNorm3Pack16,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	G10X6B10X6R10X62Plane420UNorm3Pack16KHR = G10X6B10X6R10X62Plane420UNorm3Pack16,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	G10X6B10X6R10X63Plane422UNorm3Pack16KHR = G10X6B10X6R10X63Plane422UNorm3Pack16,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	G10X6B10X6R10X62Plane422UNorm3Pack16KHR = G10X6B10X6R10X62Plane422UNorm3Pack16,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	G10X6B10X6R10X63Plane444UNorm3Pack16KHR = G10X6B10X6R10X63Plane444UNorm3Pack16,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	R12X4UNormPack16KHR = R12X4UNormPack16,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	R12X4G12X4UNorm2Pack16KHR = R12X4G12X4UNorm2Pack16,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	R12X4G12X4B12X4A12X4UNorm4Pack16KHR = R12X4G12X4B12X4A12X4UNorm4Pack16,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	G12X4B12X4G12X4R12X4422UNorm4Pack16KHR = G12X4B12X4G12X4R12X4422UNorm4Pack16,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	B12X4G12X4R12X4G12X4422UNorm4Pack16KHR = B12X4G12X4R12X4G12X4422UNorm4Pack16,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	G12X4B12X4R12X43Plane420UNorm3Pack16KHR = G12X4B12X4R12X43Plane420UNorm3Pack16,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	G12X4B12X4R12X42Plane420UNorm3Pack16KHR = G12X4B12X4R12X42Plane420UNorm3Pack16,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	G12X4B12X4R12X43Plane422UNorm3Pack16KHR = G12X4B12X4R12X43Plane422UNorm3Pack16,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	G12X4B12X4R12X42Plane422UNorm3Pack16KHR = G12X4B12X4R12X42Plane422UNorm3Pack16,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	G12X4B12X4R12X43Plane444UNorm3Pack16KHR = G12X4B12X4R12X43Plane444UNorm3Pack16,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	G16B16G16R16422UNormKHR = G16B16G16R16422UNorm,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	B16G16R16G16422UNormKHR = B16G16R16G16422UNorm,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	G16B16R163Plane420UNormKHR = G16B16R163Plane420UNorm,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	G16B16R162Plane420UNormKHR = G16B16R162Plane420UNorm,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	G16B16R163Plane422UNormKHR = G16B16R163Plane422UNorm,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	G16B16R162Plane422UNormKHR = G16B16R162Plane422UNorm,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	G16B16R163Plane444UNormKHR = G16B16R163Plane444UNorm,
	/// <remarks>Provided by: VK_EXT_ycbcr_2plane_444_formats</remarks>
	G8B8R82Plane444UNormEXT = G8B8R82Plane444UNorm,
	/// <remarks>Provided by: VK_EXT_ycbcr_2plane_444_formats</remarks>
	G10X6B10X6R10X62Plane444UNorm3Pack16EXT = G10X6B10X6R10X62Plane444UNorm3Pack16,
	/// <remarks>Provided by: VK_EXT_ycbcr_2plane_444_formats</remarks>
	G12X4B12X4R12X42Plane444UNorm3Pack16EXT = G12X4B12X4R12X42Plane444UNorm3Pack16,
	/// <remarks>Provided by: VK_EXT_ycbcr_2plane_444_formats</remarks>
	G16B16R162Plane444UNormEXT = G16B16R162Plane444UNorm,
	/// <remarks>Provided by: VK_EXT_4444_formats</remarks>
	A4R4G4B4UNormPack16EXT = A4R4G4B4UNormPack16,
	/// <remarks>Provided by: VK_EXT_4444_formats</remarks>
	A4B4G4R4UNormPack16EXT = A4B4G4R4UNormPack16,
	/// <remarks>Provided by: VK_KHR_maintenance5</remarks>
	A1B5G5R5UNormPack16KHR = A1B5G5R5UNormPack16,
	/// <remarks>Provided by: VK_KHR_maintenance5</remarks>
	A8UNormKHR = A8UNorm,
}
