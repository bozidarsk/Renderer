namespace Vulkan;

/// <summary>
/// Structure specifying descriptor pool size.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDescriptorPoolSize.html">VkDescriptorPoolSize</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct DescriptorPoolSize
{
	public readonly DescriptorType Type;
	public readonly uint DescriptorCount;

	public DescriptorPoolSize(DescriptorType type, uint descriptorCount) => (this.Type, this.DescriptorCount) = (type, descriptorCount);
}
