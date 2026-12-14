namespace Vulkan;

/// <summary>
/// Bitmask specifying additional parameters of an image view.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkImageViewCreateFlagBits.html">VkImageViewCreateFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum ImageViewCreateFlags : uint
{
	/// <remarks>Provided by: VK_EXT_fragment_density_map</remarks>
	FragmentDensityMapDynamicEXT = 0x00000001,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer</remarks>
	DescriptorBufferCaptureReplayEXT = 0x00000004,
	/// <remarks>Provided by: VK_EXT_fragment_density_map2</remarks>
	FragmentDensityMapDeferredEXT = 0x00000002,
}
