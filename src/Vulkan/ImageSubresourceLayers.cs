namespace Vulkan;

/// <summary>
/// Structure specifying an image subresource layers.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkImageSubresourceLayers.html">VkImageSubresourceLayers</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct ImageSubresourceLayers
{
	public readonly ImageAspect Aspect;
	public readonly uint MipLevel;
	public readonly uint BaseArrayLayer;
	public readonly uint LayerCount;

	public ImageSubresourceLayers(
		ImageAspect aspect,
		uint mipLevel,
		uint baseArrayLayer,
		uint layerCount
	)
	{
		this.Aspect = aspect;
		this.MipLevel = mipLevel;
		this.BaseArrayLayer = baseArrayLayer;
		this.LayerCount = layerCount;
	}
}
