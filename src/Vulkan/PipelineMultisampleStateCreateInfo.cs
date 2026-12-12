using System;

namespace Vulkan;

/// <summary>
/// Structure specifying parameters of a newly created pipeline multisample state.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineMultisampleStateCreateInfo.html">VkPipelineMultisampleStateCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct PipelineMultisampleStateCreateInfo : IDisposable
{
	public readonly StructureType Type = StructureType.PipelineMultisampleStateCreateInfo;
	public readonly nint Next;
	public readonly PipelineMultisampleStateCreateFlags Flags;
	public readonly SampleCount RasterizationSamples;
	public readonly bool32 SampleShadingEnable;
	public readonly float MinSampleShading;
	private readonly Box<SampleMask> sampleMask;
	public readonly bool32 AlphaToCoverageEnable;
	public readonly bool32 AlphaToOneEnable;

	public SampleMask SampleMask => sampleMask;

	public void Dispose()
	{
		sampleMask.Dispose();
	}

	public PipelineMultisampleStateCreateInfo(
		nint next,
		PipelineMultisampleStateCreateFlags flags,
		SampleCount rasterizationSamples,
		bool sampleShadingEnable,
		float minSampleShading,
		SampleMask? sampleMask,
		bool alphaToCoverageEnable,
		bool alphaToOneEnable
	)
	{
		this.Next = next;
		this.Flags = flags;
		this.RasterizationSamples = rasterizationSamples;
		this.SampleShadingEnable = sampleShadingEnable;
		this.MinSampleShading = minSampleShading;
		this.sampleMask = (sampleMask is SampleMask x) ? new(x) : default;
		this.AlphaToCoverageEnable = alphaToCoverageEnable;
		this.AlphaToOneEnable = alphaToOneEnable;
	}
}
