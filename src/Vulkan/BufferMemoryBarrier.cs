using System;
using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure specifying a buffer memory barrier.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkBufferMemoryBarrier.html">VkBufferMemoryBarrier</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct BufferMemoryBarrier : IChainable
{
	public readonly StructureType Type = StructureType.BufferMemoryBarrier;
	public readonly nint Next;
	public readonly Access SrcAccess;
	public readonly Access DstAccess;
	public readonly uint SrcQueueFamilyIndex;
	public readonly uint DstQueueFamilyIndex;
	private readonly BufferHandle buffer;
	public readonly DeviceSize Offset;
	public readonly DeviceSize Size;

	public Buffer Buffer => throw new NotImplementedException(); // cannot get allocator and device params

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public BufferMemoryBarrier(
		Access srcAccess,
		Access dstAccess,
		uint srcQueueFamilyIndex,
		uint dstQueueFamilyIndex,
		Buffer buffer,
		DeviceSize offset,
		DeviceSize size
	)
	{
		this.SrcAccess = srcAccess;
		this.DstAccess = dstAccess;
		this.SrcQueueFamilyIndex = srcQueueFamilyIndex;
		this.DstQueueFamilyIndex = dstQueueFamilyIndex;
		this.buffer = buffer.Handle;
		this.Offset = offset;
		this.Size = size;
	}
}
