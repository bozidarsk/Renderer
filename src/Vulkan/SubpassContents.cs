namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSubpassContents.html">VkSubpassContents</see>
///  - Specify how commands in the first subpass of a render pass are provided.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public enum SubpassContents : uint
{
	Inline = 0,
	SecondaryCommandBuffers = 1,
	InlineAndSecondaryCommandBuffersKhr = 1000451000,
	InlineAndSecondaryCommandBuffersExt = InlineAndSecondaryCommandBuffersKhr,
}
