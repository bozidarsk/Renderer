using System;
using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure specifying command buffer inheritance information.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkCommandBufferInheritanceInfo.html">VkCommandBufferInheritanceInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct CommandBufferInheritanceInfo : IChainable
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

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public CommandBufferInheritanceInfo(
		RenderPass renderPass,
		uint subpass,
		Framebuffer framebuffer,
		bool occlusionQueryEnable,
		QueryControlFlags queryFlags,
		QueryPipelineStatisticFlags pipelineStatistics
	)
	{
		this.renderPass = renderPass.Handle;
		this.Subpass = subpass;
		this.framebuffer = framebuffer.Handle;
		this.OcclusionQueryEnable = occlusionQueryEnable;
		this.QueryFlags = queryFlags;
		this.PipelineStatistics = pipelineStatistics;
	}
}
