using System;
using System.Runtime.CompilerServices;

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
public readonly struct PipelineMultisampleStateCreateInfo : IDisposable, IChainable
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

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public void Dispose()
	{
		sampleMask.Dispose();
	}

	public PipelineMultisampleStateCreateInfo(
		PipelineMultisampleStateCreateFlags flags,
		SampleCount rasterizationSamples,
		bool sampleShadingEnable,
		float minSampleShading,
		SampleMask? sampleMask,
		bool alphaToCoverageEnable,
		bool alphaToOneEnable
	)
	{
		this.Flags = flags;
		this.RasterizationSamples = rasterizationSamples;
		this.SampleShadingEnable = sampleShadingEnable;
		this.MinSampleShading = minSampleShading;
		this.sampleMask = (sampleMask is SampleMask x) ? new(x) : default;
		this.AlphaToCoverageEnable = alphaToCoverageEnable;
		this.AlphaToOneEnable = alphaToOneEnable;
	}
}
