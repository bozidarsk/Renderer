using System;

namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkBufferMemoryBarrier.html">VkBufferMemoryBarrier</see>
///  - Structure specifying a buffer memory barrier.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public readonly struct BufferMemoryBarrier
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

	public BufferMemoryBarrier(
		nint next,
		Access srcAccess,
		Access dstAccess,
		uint srcQueueFamilyIndex,
		uint dstQueueFamilyIndex,
		Buffer buffer,
		DeviceSize offset,
		DeviceSize size
	)
	{
		this.Next = next;
		this.SrcAccess = srcAccess;
		this.DstAccess = dstAccess;
		this.SrcQueueFamilyIndex = srcQueueFamilyIndex;
		this.DstQueueFamilyIndex = dstQueueFamilyIndex;
		this.buffer = buffer.Handle;
		this.Offset = offset;
		this.Size = size;
	}
}
