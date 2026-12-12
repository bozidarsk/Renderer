namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineTessellationStateCreateInfo.html">VkPipelineTessellationStateCreateInfo</see>
///  - Structure specifying parameters of a newly created pipeline tessellation state.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public readonly struct PipelineTessellationStateCreateInfo
{
	public readonly StructureType Type = StructureType.PipelineTessellationStateCreateInfo;
	public readonly nint Next;
	public readonly PipelineTessellationStateCreateFlags Flags;
	public readonly uint PatchControlPoints;

	public PipelineTessellationStateCreateInfo(
		nint next,
		PipelineTessellationStateCreateFlags flags,
		uint patchControlPoints
	)
	{
		this.Next = next;
		this.Flags = flags;
		this.PatchControlPoints = patchControlPoints;
	}
}
