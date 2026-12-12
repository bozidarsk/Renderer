namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkImageViewCreateFlagBits.html">VkImageViewCreateFlagBits</see>
///  - Bitmask specifying additional parameters of an image view.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
[System.Flags]
public enum ImageViewCreateFlags : uint
{
	FragmentDensityMapDynamic = 0x00000001,
	DescriptorBufferCaptureReplay = 0x00000004,
	FragmentDensityMapDeferred = 0x00000002,
}
