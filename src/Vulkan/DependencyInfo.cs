using System;
using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure specifying dependency information for a synchronization command.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDependencyInfo.html">VkDependencyInfo</see></term>
/// <description>Provided by: VK_VERSION_1_3</description>
/// </item>
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDependencyInfoKHR.html">VkDependencyInfoKHR</see></term>
/// <description>Provided by: VK_KHR_synchronization2</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct DependencyInfo : IDisposable, IChainable
{
	public readonly StructureType Type = StructureType.DependencyInfo;
	public readonly nint Next;
	public readonly DependencyFlags DependencyFlags;
	private readonly uint memoryBarrierCount;
	private readonly Box<MemoryBarrier2> memoryBarriers;
	private readonly uint bufferMemoryBarrierCount;
	private readonly Box<BufferMemoryBarrier2> bufferMemoryBarriers;
	private readonly uint imageMemoryBarrierCount;
	private readonly Box<ImageMemoryBarrier2> imageMemoryBarriers;

	public MemoryBarrier2[]? MemoryBarriers => memoryBarriers.ToArray(memoryBarrierCount);
	public BufferMemoryBarrier2[]? BufferMemoryBarriers => bufferMemoryBarriers.ToArray(bufferMemoryBarrierCount);
	public ImageMemoryBarrier2[]? ImageMemoryBarriers => imageMemoryBarriers.ToArray(imageMemoryBarrierCount);

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public void Dispose()
	{
		memoryBarriers.Dispose();
		bufferMemoryBarriers.Dispose();
		imageMemoryBarriers.Dispose();
	}

	public DependencyInfo(
		DependencyFlags dependencyFlags,
		MemoryBarrier2[]? memoryBarriers,
		BufferMemoryBarrier2[]? bufferMemoryBarriers,
		ImageMemoryBarrier2[]? imageMemoryBarriers
	)
	{
		this.DependencyFlags = dependencyFlags;

		this.memoryBarrierCount = (uint)(memoryBarriers?.Length ?? 0);
		this.memoryBarriers = new(memoryBarriers);

		this.bufferMemoryBarrierCount = (uint)(bufferMemoryBarriers?.Length ?? 0);
		this.bufferMemoryBarriers = new(bufferMemoryBarriers);

		this.imageMemoryBarrierCount = (uint)(imageMemoryBarriers?.Length ?? 0);
		this.imageMemoryBarriers = new(imageMemoryBarriers);
	}
}
