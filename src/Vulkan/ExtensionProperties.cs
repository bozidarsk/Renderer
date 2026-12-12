using static Vulkan.Constants;

namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkExtensionProperties.html">VkExtensionProperties</see>
///  - Structure specifying an extension properties.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public struct ExtensionProperties
{
	private unsafe fixed sbyte extensionName[VK_MAX_EXTENSION_NAME_SIZE];
	public readonly uint SpecVersion;

	public unsafe string ExtensionName { get { fixed (sbyte* x = extensionName) return new(x); } }

	public override string ToString() => ExtensionName;
}
