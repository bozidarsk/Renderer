using static Vulkan.Constants;

namespace Vulkan;

/// <summary>
/// Structure specifying an extension properties.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkExtensionProperties.html">VkExtensionProperties</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public struct ExtensionProperties
{
	private unsafe fixed sbyte extensionName[VK_MAX_EXTENSION_NAME_SIZE];
	public readonly uint SpecVersion;

	public unsafe string ExtensionName { get { fixed (sbyte* x = extensionName) return new(x); } }

	public override string ToString() => ExtensionName;
}
