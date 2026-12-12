namespace Vulkan;

/// <summary>
/// Buffer and image sharing modes.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSharingMode.html">VkSharingMode</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum SharingMode : uint
{
	Exclusive = 0,
	Concurrent = 1,
}
