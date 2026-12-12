namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkAttachmentLoadOp.html">VkAttachmentLoadOp</see>
///  - Specify how contents of an attachment are treated at the beginning of the subpass where it is first used.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public enum AttachmentLoadOp : uint
{
	Load = 0,
	Clear = 1,
	DontCare = 2,
	None = 1000400000,
	NoneExt = None,
	NoneKhr = None,
}
