using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure specifying a global memory barrier.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkMemoryBarrier2.html">VkMemoryBarrier2</see></term>
/// <description>Provided by: VK_VERSION_1_3</description>
/// </item>
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkMemoryBarrier2KHR.html">VkMemoryBarrier2KHR</see></term>
/// <description>Provided by: VK_KHR_synchronization2</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct MemoryBarrier2 : IChainable
{
	public readonly StructureType Type = StructureType.MemoryBarrier2;
	public readonly nint Next;
	public readonly PipelineStage2 SrcStage;
	public readonly Access2 SrcAccess;
	public readonly PipelineStage2 DstStage;
	public readonly Access2 DstAccess;

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public MemoryBarrier2(
		PipelineStage2 srcStage,
		Access2 srcAccess,
		PipelineStage2 dstStage,
		Access2 dstAccess
	)
	{
		this.SrcStage = srcStage;
		this.SrcAccess = srcAccess;
		this.DstStage = dstStage;
		this.DstAccess = dstAccess;
	}
}
