namespace Vulkan;

/// <summary>
/// Structure specifying an image subresource range.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkImageSubresourceRange.html">VkImageSubresourceRange</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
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
