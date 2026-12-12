namespace Vulkan;

/// <summary>
/// Structure specifying parameters of a newly created pipeline tessellation state.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineTessellationStateCreateInfo.html">VkPipelineTessellationStateCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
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
