namespace Vulkan;

/// <summary>
/// Bitmask specifying usage behavior for command buffer.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkCommandBufferUsageFlagBits.html">VkCommandBufferUsageFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum CommandBufferUsage : uint
{
	OneTimeSubmit = 0x00000001,
	RenderPassContinue = 0x00000002,
	SimultaneousUse = 0x00000004,
}
