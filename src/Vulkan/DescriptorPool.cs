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
public sealed class DescriptorPool : VulkanObject<DescriptorPool>
{
	private readonly DescriptorPoolHandle descriptorPool;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal override DescriptorPoolHandle Handle => descriptorPool;
	public override ObjectType Type => ObjectType.DescriptorPool;

	public override string? Name
	{
		set
		{
			device.SetObjectName(this, value);
			field = value;
		}
		get;
	}

	/// <summary>
	/// Destroy a descriptor pool object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkDestroyDescriptorPool.html">vkDestroyDescriptorPool</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public override void Dispose()
	{
		if (IsDisposed)
			return;

		base.Dispose();
		device.Unregister(this);

		vkDestroyDescriptorPool(device.Handle, descriptorPool, allocator?.Handle ?? default);
	}

	internal DescriptorPool(DescriptorPoolHandle descriptorPool, Device device, AllocationCallbacks? allocator)
	{
		this.descriptorPool = descriptorPool;
		this.device = device;
		this.allocator = allocator;

		device.Register(this);
	}
}
