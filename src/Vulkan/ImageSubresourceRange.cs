namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkImageSubresourceRange.html">VkImageSubresourceRange</see>
///  - Structure specifying an image subresource range.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public readonly struct ImageSubresourceRange
{
	public readonly ImageAspect Aspect;
	public readonly uint BaseMipLevel;
	public readonly uint LevelCount;
	public readonly uint BaseArrayLayer;
	public readonly uint LayerCount;

	public ImageSubresourceRange(
		ImageAspect aspect,
		uint baseMipLevel,
		uint levelCount,
		uint baseArrayLayer,
		uint layerCount
	) => (this.Aspect, this.BaseMipLevel, this.LevelCount, this.BaseArrayLayer, this.LayerCount) = (aspect, baseMipLevel, levelCount, baseArrayLayer, layerCount);
}
