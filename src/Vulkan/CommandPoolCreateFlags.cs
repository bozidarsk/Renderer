namespace Vulkan;

/// <summary>
/// Bitmask specifying usage behavior for a command pool.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkCommandPoolCreateFlagBits.html">VkCommandPoolCreateFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum CommandPoolCreateFlags : uint
{
	Transient = 0x00000001,
	ResetCommandBuffer = 0x00000002,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	Protected = 0x00000004,
}
