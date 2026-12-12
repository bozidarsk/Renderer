using System;

namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkCommandBufferInheritanceInfo.html">VkCommandBufferInheritanceInfo</see>
///  - Structure specifying command buffer inheritance information.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public readonly struct CommandBufferInheritanceInfo
{
	public readonly StructureType Type = StructureType.CommandBufferInheritanceInfo;
	public readonly nint Next;
	private readonly RenderPassHandle renderPass;
	public readonly uint Subpass;
	private readonly FramebufferHandle framebuffer;
	public readonly bool32 OcclusionQueryEnable;
	public readonly QueryControlFlags QueryFlags;
	public readonly QueryPipelineStatisticFlags PipelineStatistics;

	public RenderPass RenderPass => throw new NotImplementedException(); // cannot get allocator and device params
	public Framebuffer Framebuffer => throw new NotImplementedException(); // cannot get allocator and device params

	public CommandBufferInheritanceInfo(
		nint next,
		RenderPass renderPass,
		uint subpass,
		Framebuffer framebuffer,
		bool occlusionQueryEnable,
		QueryControlFlags queryFlags,
		QueryPipelineStatisticFlags pipelineStatistics
	)
	{
		this.Next = next;
		this.renderPass = renderPass.Handle;
		this.Subpass = subpass;
		this.framebuffer = framebuffer.Handle;
		this.OcclusionQueryEnable = occlusionQueryEnable;
		this.QueryFlags = queryFlags;
		this.PipelineStatistics = pipelineStatistics;
	}
}
