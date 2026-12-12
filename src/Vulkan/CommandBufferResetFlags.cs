namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkCommandBufferResetFlagBits.html">VkCommandBufferResetFlagBits</see>
///  - Bitmask controlling behavior of a command buffer reset.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
[System.Flags]
public enum CommandBufferResetFlags : uint
{
	ReleaseResources = 0x00000001,
}
