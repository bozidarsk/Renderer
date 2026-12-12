namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkImageSubresourceLayers.html">VkImageSubresourceLayers</see>
///  - Structure specifying an image subresource layers.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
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
