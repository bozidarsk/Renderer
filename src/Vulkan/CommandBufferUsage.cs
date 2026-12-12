namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkCommandBufferUsageFlagBits.html">VkCommandBufferUsageFlagBits</see>
///  - Bitmask specifying usage behavior for command buffer.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
[System.Flags]
public enum CommandBufferUsage : uint
{
	OneTimeSubmit = 0x00000001,
	RenderPassContinue = 0x00000002,
	SimultaneousUse = 0x00000004,
}
