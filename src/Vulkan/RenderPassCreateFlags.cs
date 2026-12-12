namespace Vulkan;

/// <summary>
/// Bitmask specifying additional properties of a render pass.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkRenderPassCreateFlagBits.html">VkRenderPassCreateFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum RenderPassCreateFlags : uint
{
	TransformQcom = 0x00000002,
	PerLayerFragmentDensityValve = 0x00000004,
}
