namespace Vulkan;

/// <summary>
/// Bitmask controlling triangle culling.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkCullModeFlagBits.html">VkCullModeFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum CullMode : uint
{
	None = 0,
	Front = 0x00000001,
	Back = 0x00000002,
	FrontAndBack = 0x00000003,
}
