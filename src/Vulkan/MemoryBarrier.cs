namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkMemoryBarrier.html">VkMemoryBarrier</see>
///  - Structure specifying a global memory barrier.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public readonly struct MemoryBarrier
{
	public readonly StructureType Type = StructureType.MemoryBarrier;
	public readonly nint Next;
	public readonly Access SrcAccess;
	public readonly Access DstAccess;

	public MemoryBarrier(
		nint next,
		Access srcAccess,
		Access dstAccess
	)
	{
		this.Next = next;
		this.SrcAccess = srcAccess;
		this.DstAccess = dstAccess;
	}
}
