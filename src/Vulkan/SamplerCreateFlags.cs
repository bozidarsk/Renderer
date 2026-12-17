namespace Vulkan;

/// <summary>
/// Bitmask specifying additional parameters of sampler.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSamplerCreateFlagBits.html">VkSamplerCreateFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum SamplerCreateFlags : uint
{
	/// <remarks>Provided by: VK_EXT_fragment_density_map</remarks>
	SubsampledEXT = 0x00000001,
	/// <remarks>Provided by: VK_EXT_fragment_density_map</remarks>
	SubsampledCoarseReconstructionEXT = 0x00000002,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer</remarks>
	DescriptorBufferCaptureReplayEXT = 0x00000008,
	/// <remarks>Provided by: VK_EXT_non_seamless_cube_map</remarks>
	NonSeamlessCubeMapEXT = 0x00000004,
	/// <remarks>Provided by: VK_QCOM_image_processing</remarks>
	ImageProcessingQCOM = 0x00000010,
}
