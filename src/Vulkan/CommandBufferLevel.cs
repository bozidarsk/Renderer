namespace Vulkan;

/// <summary>
/// Enumerant specifying a command buffer level.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkCommandBufferLevel.html">VkCommandBufferLevel</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum CommandBufferLevel : uint
{
	Primary = 0,
	Secondary = 1,
}
