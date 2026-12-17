using System;
using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure specifying parameters of a newly created pipeline viewport state.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineViewportStateCreateInfo.html">VkPipelineViewportStateCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct PipelineViewportStateCreateInfo : IDisposable, IChainable
{
	public readonly StructureType Type = StructureType.PipelineViewportStateCreateInfo;
	public readonly nint Next;
	public readonly PipelineViewportStateCreateFlags Flags;
	private readonly uint viewportCount;
	private readonly Box<Viewport> viewports;
	private readonly uint scissorCount;
	private readonly Box<Rect2D> scissors;

	public Viewport[]? Viewports => viewports.ToArray(viewportCount);
	public Rect2D[]? Scissors => scissors.ToArray(scissorCount);

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public void Dispose()
	{
		viewports.Dispose();
		scissors.Dispose();
	}

	public PipelineViewportStateCreateInfo(PipelineViewportStateCreateFlags flags, Viewport[]? viewports, Rect2D[]? scissors)
	{
		this.Flags = flags;

		this.viewportCount = (uint)(viewports?.Length ?? 0);
		this.viewports = new(viewports);

		this.scissorCount = (uint)(scissors?.Length ?? 0);
		this.scissors = new(scissors);
	}
}
