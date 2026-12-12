using System;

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
public readonly struct PipelineRenderingCreateInfo : IDisposable
{
	public readonly StructureType Type = StructureType.PipelineRenderingCreateInfo;
	public readonly nint Next;
	public readonly uint ViewMask;
	private readonly uint colorAttachmentCount;
	private readonly Box<Format> colorAttachmentFormats;
	public readonly Format DepthAttachmentFormat;
	public readonly Format StencilAttachmentFormat;

	public Format[]? ColorAttachmentFormats => colorAttachmentFormats.ToArray(colorAttachmentCount);

	public void Dispose()
	{
		colorAttachmentFormats.Dispose();
	}

	public PipelineRenderingCreateInfo(
		nint next,
		uint viewMask,
		Format[]? colorAttachmentFormats,
		Format depthAttachmentFormat,
		Format stencilAttachmentFormat
	)
	{
		this.Next = next;
		this.ViewMask = viewMask;
		this.DepthAttachmentFormat = depthAttachmentFormat;
		this.StencilAttachmentFormat = stencilAttachmentFormat;

		this.colorAttachmentCount = (uint)(colorAttachmentFormats?.Length ?? 0);
		this.colorAttachmentFormats = new(colorAttachmentFormats);
	}
}
