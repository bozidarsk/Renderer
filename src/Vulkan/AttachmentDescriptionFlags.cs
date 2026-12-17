namespace Vulkan;

/// <summary>
/// Bitmask specifying additional properties of an attachment.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkAttachmentDescriptionFlagBits.html">VkAttachmentDescriptionFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum AttachmentDescriptionFlags : uint
{
	MayAlias = 0x00000001,
	/// <remarks>Provided by: VK_KHR_maintenance10</remarks>
	ResolveSkipTransferFunctionKHR = 0x00000002,
	/// <remarks>Provided by: VK_KHR_maintenance10</remarks>
	ResolveEnableTransferFunctionKHR = 0x00000004,
}
