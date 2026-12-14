namespace Vulkan;

/// <summary>
/// Bitmask specifying features supported by a buffer.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkFormatFeatureFlagBits.html">VkFormatFeatureFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum FormatFeatures : uint
{
	SampledImage = 0x00000001,
	StorageImage = 0x00000002,
	StorageImageAtomic = 0x00000004,
	UniformTexelBuffer = 0x00000008,
	StorageTexelBuffer = 0x00000010,
	StorageTexelBufferAtomic = 0x00000020,
	VertexBuffer = 0x00000040,
	ColorAttachment = 0x00000080,
	ColorAttachmentBlend = 0x00000100,
	DepthStencilAttachment = 0x00000200,
	BlitSrc = 0x00000400,
	BlitDst = 0x00000800,
	SampledImageFilterLinear = 0x00001000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	TransferSrc = 0x00004000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	TransferDst = 0x00008000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	MidpointChromaSamples = 0x00020000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	SampledImageYcbcrConversionLinearFilter = 0x00040000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	SampledImageYcbcrConversionSeparateReconstructionFilter = 0x00080000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	SampledImageYcbcrConversionChromaReconstructionExplicit = 0x00100000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	SampledImageYcbcrConversionChromaReconstructionExplicitForceable = 0x00200000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	Disjoint = 0x00400000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	CositedChromaSamples = 0x00800000,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	SampledImageFilterMinmax = 0x00010000,
	/// <remarks>Provided by: VK_KHR_video_decode_queue</remarks>
	VideoDecodeOutputKHR = 0x02000000,
	/// <remarks>Provided by: VK_KHR_video_decode_queue</remarks>
	VideoDecodeDpbKHR = 0x04000000,
	/// <remarks>Provided by: VK_KHR_acceleration_structure</remarks>
	AccelerationStructureVertexBufferKHR = 0x20000000,
	/// <remarks>Provided by: VK_EXT_filter_cubic</remarks>
	SampledImageFilterCubicEXT = 0x00002000,
	/// <remarks>Provided by: VK_EXT_fragment_density_map</remarks>
	FragmentDensityMapEXT = 0x01000000,
	/// <remarks>Provided by: VK_KHR_fragment_shading_rate</remarks>
	FragmentShadingRateAttachmentKHR = 0x40000000,
	/// <remarks>Provided by: VK_KHR_video_encode_queue</remarks>
	VideoEncodeInputKHR = 0x08000000,
	/// <remarks>Provided by: VK_KHR_video_encode_queue</remarks>
	VideoEncodeDpbKHR = 0x10000000,
	/// <remarks>Provided by: VK_IMG_filter_cubic</remarks>
	SampledImageFilterCubicIMG = SampledImageFilterCubicEXT,
	/// <remarks>Provided by: VK_KHR_maintenance1</remarks>
	TransferSrcKHR = TransferSrc,
	/// <remarks>Provided by: VK_KHR_maintenance1</remarks>
	TransferDstKHR = TransferDst,
	/// <remarks>Provided by: VK_EXT_sampler_filter_minmax</remarks>
	SampledImageFilterMinmaxEXT = SampledImageFilterMinmax,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	MidpointChromaSamplesKHR = MidpointChromaSamples,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	SampledImageYcbcrConversionLinearFilterKHR = SampledImageYcbcrConversionLinearFilter,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	SampledImageYcbcrConversionSeparateReconstructionFilterKHR = SampledImageYcbcrConversionSeparateReconstructionFilter,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	SampledImageYcbcrConversionChromaReconstructionExplicitKHR = SampledImageYcbcrConversionChromaReconstructionExplicit,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	SampledImageYcbcrConversionChromaReconstructionExplicitForceableKHR = SampledImageYcbcrConversionChromaReconstructionExplicitForceable,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	DisjointKHR = Disjoint,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	CositedChromaSamplesKHR = CositedChromaSamples,
}
