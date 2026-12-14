using System;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Opaque handle to a descriptor pool object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDescriptorPool.html">VkDescriptorPool</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public sealed class DescriptorPool : IDisposable
{
	private readonly DescriptorPoolHandle descriptorPool;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal DescriptorPoolHandle Handle => descriptorPool;

	public void Dispose()
	{
		vkDestroyDescriptorPool(device.Handle, descriptorPool, allocator?.Handle ?? default);
	}

	public override string ToString() => descriptorPool.ToString();

	internal DescriptorPool(DescriptorPoolHandle descriptorPool, Device device, AllocationCallbacks? allocator) =>
		(this.descriptorPool, this.device, this.allocator) = (descriptorPool, device, allocator)
	;
}
