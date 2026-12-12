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
	Alias = 0x00000001,
}
