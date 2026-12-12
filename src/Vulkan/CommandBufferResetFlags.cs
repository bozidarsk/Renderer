namespace Vulkan;

/// <summary>
/// Bitmask controlling behavior of a command buffer reset.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkCommandBufferResetFlagBits.html">VkCommandBufferResetFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum CommandBufferResetFlags : uint
{
	ReleaseResources = 0x00000001,
}
