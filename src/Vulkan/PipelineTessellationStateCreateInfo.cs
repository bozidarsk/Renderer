using System.Runtime.CompilerServices;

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
public readonly struct PipelineTessellationStateCreateInfo : IChainable
{
	public readonly StructureType Type = StructureType.PipelineTessellationStateCreateInfo;
	public readonly nint Next;
	public readonly PipelineTessellationStateCreateFlags Flags;
	public readonly uint PatchControlPoints;

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public PipelineTessellationStateCreateInfo(
		PipelineTessellationStateCreateFlags flags,
		uint patchControlPoints
	)
	{
		this.Flags = flags;
		this.PatchControlPoints = patchControlPoints;
	}
}
