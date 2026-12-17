using System;
using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure specifying render pass begin information.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkRenderPassBeginInfo.html">VkRenderPassBeginInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct RenderPassBeginInfo : IDisposable, IChainable
{
	public readonly StructureType Type = StructureType.RenderPassBeginInfo;
	public readonly nint Next;
	private readonly RenderPassHandle renderPass;
	private readonly FramebufferHandle framebuffer;
	public readonly Rect2D RenderArea;
	private readonly uint clearValueCount;
	private readonly Box<ClearValue> clearValues;

	public RenderPass RenderPass => throw new NotImplementedException(); // cannot get allocator and device params
	public Framebuffer Framebuffer => throw new NotImplementedException(); // cannot get allocator and device params

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public void Dispose()
	{
		clearValues.Dispose();
	}

	public RenderPassBeginInfo(
		RenderPass renderPass,
		Framebuffer framebuffer,
		Rect2D renderArea,
		ClearValue[]? clearValues
	)
	{
		this.renderPass = renderPass.Handle;
		this.framebuffer = framebuffer.Handle;
		this.RenderArea = renderArea;

		this.clearValueCount = (uint)(clearValues?.Length ?? 0);
		this.clearValues = new(clearValues);
	}
}
