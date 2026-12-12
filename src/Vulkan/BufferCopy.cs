namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkBufferCopy.html">VkBufferCopy</see>
///  - Structure specifying a buffer copy operation.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public readonly struct BufferCopy
{
	public readonly DeviceSize SourceOffset;
	public readonly DeviceSize DestinationOffset;
	public readonly DeviceSize Size;

	public BufferCopy(DeviceSize sourceOffset, DeviceSize destinationOffset, DeviceSize size) =>
		(this.SourceOffset, this.DestinationOffset, this.Size) = (sourceOffset, destinationOffset, size)
	;
}
