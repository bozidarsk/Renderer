namespace Vulkan;

/// <summary>
/// Bitmask specifying initial state and behavior of a fence.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkFenceCreateFlagBits.html">VkFenceCreateFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum FenceCreateFlags : uint
{
	Signaled = 0x00000001,
}
