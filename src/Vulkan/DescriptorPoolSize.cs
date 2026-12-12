namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDescriptorPoolSize.html">VkDescriptorPoolSize</see>
///  - Structure specifying descriptor pool size.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public readonly struct DescriptorPoolSize
{
	public readonly DescriptorType Type;
	public readonly uint DescriptorCount;

	public DescriptorPoolSize(DescriptorType type, uint descriptorCount) => (this.Type, this.DescriptorCount) = (type, descriptorCount);
}
