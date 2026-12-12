namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkRenderPassCreateFlagBits.html">VkRenderPassCreateFlagBits</see>
///  - Bitmask specifying additional properties of a render pass.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
[System.Flags]
public enum RenderPassCreateFlags : uint
{
	TransformQcom = 0x00000002,
	PerLayerFragmentDensityValve = 0x00000004,
}
