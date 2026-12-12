namespace Vulkan;

/// <summary>
/// Structure specifying a subpass dependency.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSubpassDependency.html">VkSubpassDependency</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct SubpassDependency
{
	public readonly uint SrcSubpass;
	public readonly uint DstSubpass;
	public readonly PipelineStage SrcStageMask;
	public readonly PipelineStage DstStageMask;
	public readonly Access SrcAccessMask;
	public readonly Access DstAccessMask;
	public readonly DependencyFlags DependencyFlags;

	public SubpassDependency(
		uint srcSubpass,
		uint dstSubpass,
		PipelineStage srcStageMask,
		PipelineStage dstStageMask,
		Access srcAccessMask,
		Access dstAccessMask,
		DependencyFlags dependencyFlags
	)
	{
		this.SrcSubpass = srcSubpass;
		this.DstSubpass = dstSubpass;
		this.SrcStageMask = srcStageMask;
		this.DstStageMask = dstStageMask;
		this.SrcAccessMask = srcAccessMask;
		this.DstAccessMask = dstAccessMask;
		this.DependencyFlags = dependencyFlags;
	}
}
