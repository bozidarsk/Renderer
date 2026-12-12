namespace Vulkan;

/// <summary>
/// Structure specifying parameters of a newly created pipeline depth stencil state.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineDepthStencilStateCreateInfo.html">VkPipelineDepthStencilStateCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct PipelineDepthStencilStateCreateInfo
{
	public readonly StructureType Type = StructureType.PipelineDepthStencilStateCreateInfo;
	public readonly nint Next;
	public readonly PipelineDepthStencilStateCreateFlags Flags;
	public readonly bool32 DepthTestEnable;
	public readonly bool32 DepthWriteEnable;
	public readonly CompareOp DepthCompareOp;
	public readonly bool32 DepthBoundsTestEnable;
	public readonly bool32 StencilTestEnable;
	public readonly StencilOpState Front;
	public readonly StencilOpState Back;
	public readonly float MinDepthBounds;
	public readonly float MaxDepthBounds;

	public PipelineDepthStencilStateCreateInfo(
		nint next,
		PipelineDepthStencilStateCreateFlags flags,
		bool depthTestEnable,
		bool depthWriteEnable,
		CompareOp depthCompareOp,
		bool depthBoundsTestEnable,
		bool stencilTestEnable,
		StencilOpState front,
		StencilOpState back,
		float minDepthBounds,
		float maxDepthBounds
	)
	{
		this.Next = next;
		this.Flags = flags;
		this.DepthTestEnable = depthTestEnable;
		this.DepthWriteEnable = depthWriteEnable;
		this.DepthCompareOp = depthCompareOp;
		this.DepthBoundsTestEnable = depthBoundsTestEnable;
		this.StencilTestEnable = stencilTestEnable;
		this.Front = front;
		this.Back = back;
		this.MinDepthBounds = minDepthBounds;
		this.MaxDepthBounds = maxDepthBounds;
	}
}
