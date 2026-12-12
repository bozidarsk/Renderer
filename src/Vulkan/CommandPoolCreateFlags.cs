namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkCommandPoolCreateFlagBits.html">VkCommandPoolCreateFlagBits</see>
///  - Bitmask specifying usage behavior for a command pool.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public enum CommandPoolCreateFlags : uint
{
	Transient = 0x00000001,
	ResetCommandBuffer = 0x00000002,
	Protected = 0x00000004,
}
