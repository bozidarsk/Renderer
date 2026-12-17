using System;
using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure specifying attachment formats.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineRenderingCreateInfo.html">VkPipelineRenderingCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_3</description>
/// </item>
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineRenderingCreateInfoKHR.html">VkPipelineRenderingCreateInfoKHR</see></term>
/// <description>Provided by: VK_KHR_dynamic_rendering</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct PipelineRenderingCreateInfo : IDisposable, IChainable
{
	public readonly StructureType Type = StructureType.PipelineRenderingCreateInfo;
	public readonly nint Next;
	public readonly uint ViewMask;
	private readonly uint colorAttachmentCount;
	private readonly Box<Format> colorAttachmentFormats;
	public readonly Format DepthAttachmentFormat;
	public readonly Format StencilAttachmentFormat;

	public Format[]? ColorAttachmentFormats => colorAttachmentFormats.ToArray(colorAttachmentCount);

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public void Dispose()
	{
		colorAttachmentFormats.Dispose();
	}

	public PipelineRenderingCreateInfo(
		uint viewMask,
		Format[]? colorAttachmentFormats,
		Format depthAttachmentFormat,
		Format stencilAttachmentFormat
	)
	{
		this.ViewMask = viewMask;
		this.DepthAttachmentFormat = depthAttachmentFormat;
		this.StencilAttachmentFormat = stencilAttachmentFormat;

		this.colorAttachmentCount = (uint)(colorAttachmentFormats?.Length ?? 0);
		this.colorAttachmentFormats = new(colorAttachmentFormats);
	}
}
