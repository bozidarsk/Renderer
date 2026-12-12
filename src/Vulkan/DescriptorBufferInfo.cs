using System;

namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDescriptorBufferInfo.html">VkDescriptorBufferInfo</see>
///  - Structure specifying descriptor buffer information.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public readonly struct DescriptorBufferInfo
{
	private readonly BufferHandle buffer;
	public readonly DeviceSize Offset;
	public readonly DeviceSize Range;

	public Buffer Buffer => throw new NotImplementedException(); // cannot get allocator and device params

	public DescriptorBufferInfo(Buffer buffer, DeviceSize offset, DeviceSize range) => (this.buffer, this.Offset, this.Range) = (buffer.Handle, offset, range);
}
