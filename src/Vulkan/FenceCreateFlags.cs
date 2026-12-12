namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkFenceCreateFlagBits.html">VkFenceCreateFlagBits</see>
///  - Bitmask specifying initial state and behavior of a fence.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
[System.Flags]
public enum FenceCreateFlags : uint
{
	Signaled = 0x00000001,
}
