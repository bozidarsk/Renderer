namespace Vulkan;

/// <summary>
/// Specify how contents of an attachment are treated at the beginning of the subpass where it is first used.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkAttachmentLoadOp.html">VkAttachmentLoadOp</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum AttachmentLoadOp : uint
{
	Load = 0,
	Clear = 1,
	DontCare = 2,
	None = 1000400000,
	NoneExt = None,
	NoneKhr = None,
}
