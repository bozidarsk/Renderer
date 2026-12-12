namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSharingMode.html">VkSharingMode</see>
///  - Buffer and image sharing modes.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public enum SharingMode : uint
{
	Exclusive = 0,
	Concurrent = 1,
}
