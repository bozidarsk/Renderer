using static Vulkan.Constants;

namespace Vulkan;

/// <summary>
/// Structure specifying layer properties.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkLayerProperties.html">VkLayerProperties</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public struct LayerProperties
{
	private unsafe fixed sbyte layerName[VK_MAX_EXTENSION_NAME_SIZE];
	public readonly uint SpecVersion;
	public readonly uint ImplementationVersion;
	private unsafe fixed sbyte description[VK_MAX_DESCRIPTION_SIZE];

	public unsafe string LayerName { get { fixed (sbyte* x = layerName) return new(x); } }
	public unsafe string Description { get { fixed (sbyte* x = description) return new(x); } }

	public override string ToString() => LayerName;
}
