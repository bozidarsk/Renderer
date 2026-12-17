using System.Runtime.CompilerServices;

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
public readonly struct MemoryBarrier : IChainable
{
	public readonly StructureType Type = StructureType.MemoryBarrier;
	public readonly nint Next;
	public readonly Access SrcAccess;
	public readonly Access DstAccess;

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public MemoryBarrier(
		Access srcAccess,
		Access dstAccess
	)
	{
		this.SrcAccess = srcAccess;
		this.DstAccess = dstAccess;
	}
}
