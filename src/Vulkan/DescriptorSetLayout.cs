using System;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Opaque handle to a descriptor set layout object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDescriptorSetLayout.html">VkDescriptorSetLayout</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public sealed class DescriptorSetLayout : IDisposable
{
	private readonly DescriptorSetLayoutHandle descriptorSetLayout;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal DescriptorSetLayoutHandle Handle => descriptorSetLayout;

	public void Dispose()
	{
		vkDestroyDescriptorSetLayout(device.Handle, descriptorSetLayout, allocator?.Handle ?? default);
	}

	public override string ToString() => descriptorSetLayout.ToString();

	internal DescriptorSetLayout(DescriptorSetLayoutHandle descriptorSetLayout, Device device, AllocationCallbacks? allocator) =>
		(this.descriptorSetLayout, this.device, this.allocator) = (descriptorSetLayout, device, allocator)
	;
}
