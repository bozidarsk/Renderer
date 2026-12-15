namespace Vulkan;

/// <summary>
/// Structure specifying a global memory barrier.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkMemoryBarrier.html">VkMemoryBarrier</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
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
