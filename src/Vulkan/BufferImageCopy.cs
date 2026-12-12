namespace Vulkan;

/// <summary>
/// Structure specifying a buffer image copy operation.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkBufferImageCopy.html">VkBufferImageCopy</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct BufferImageCopy
{
	public readonly DeviceSize BufferOffset;
	public readonly uint BufferRowLength;
	public readonly uint BufferImageHeight;
	public readonly ImageSubresourceLayers ImageSubresource;
	public readonly Offset3D ImageOffset;
	public readonly Extent3D ImageExtent;

	public BufferImageCopy(
		DeviceSize bufferOffset,
		uint bufferRowLength,
		uint bufferImageHeight,
		ImageSubresourceLayers imageSubresource,
		Offset3D imageOffset,
		Extent3D imageExtent
	)
	{
		this.BufferOffset = bufferOffset;
		this.BufferRowLength = bufferRowLength;
		this.BufferImageHeight = bufferImageHeight;
		this.ImageSubresource = imageSubresource;
		this.ImageOffset = imageOffset;
		this.ImageExtent = imageExtent;
	}
}
