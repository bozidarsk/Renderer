using System;

namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDescriptorImageInfo.html">VkDescriptorImageInfo</see>
///  - Structure specifying descriptor image information.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public readonly struct DescriptorImageInfo
{
	private readonly SamplerHandle sampler;
	private readonly ImageViewHandle imageView;
	public readonly ImageLayout ImageLayout;

	public Sampler Sampler => throw new NotImplementedException(); // cannot get allocator and device params
	public ImageView ImageView => throw new NotImplementedException(); // cannot get allocator and device params

	public DescriptorImageInfo(Sampler sampler, ImageView imageView, ImageLayout imageLayout) =>
		(this.sampler, this.imageView, this.ImageLayout) = (sampler.Handle, imageView.Handle, imageLayout)
	;
}
