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
	Subsampled = 0x00000001,
	SubsampledCoarseReconstruction = 0x00000002,
	DescriptorBufferCaptureReplay = 0x00000008,
	NonSeamlessCubeMap = 0x00000004,
	ImageProcessingQcom = 0x00000010,
}
