using System;

namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineDynamicStateCreateInfo.html">VkPipelineDynamicStateCreateInfo</see>
///  - Structure specifying parameters of a newly created pipeline dynamic state.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public readonly struct PipelineDynamicStateCreateInfo : IDisposable
{
	public readonly StructureType Type = StructureType.PipelineDynamicStateCreateInfo;
	public readonly nint Next;
	public readonly PipelineDynamicStateCreateFlags Flags;
	private readonly uint dynamicStateCount;
	private readonly Box<DynamicState> dynamicStates;

	public DynamicState[]? DynamicStates => dynamicStates.ToArray(dynamicStateCount);

	public void Dispose()
	{
		dynamicStates.Dispose();
	}

	public PipelineDynamicStateCreateInfo(
		nint next,
		PipelineDynamicStateCreateFlags flags,
		DynamicState[]? dynamicStates
	)
	{
		this.Next = next;
		this.Flags = flags;

		this.dynamicStateCount = (uint)(dynamicStates?.Length ?? 0);
		this.dynamicStates = new(dynamicStates);
	}
}
