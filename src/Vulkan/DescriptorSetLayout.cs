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
public sealed class DescriptorSetLayout : VulkanObject<DescriptorSetLayout>
{
	private readonly DescriptorSetLayoutHandle descriptorSetLayout;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal override DescriptorSetLayoutHandle Handle => descriptorSetLayout;
	public override ObjectType Type => ObjectType.DescriptorSetLayout;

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
	/// Destroy a descriptor set layout object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkDestroyDescriptorSetLayout.html">vkDestroyDescriptorSetLayout</see></term>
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

		vkDestroyDescriptorSetLayout(device.Handle, descriptorSetLayout, allocator?.Handle ?? default);
	}

	internal DescriptorSetLayout(DescriptorSetLayoutHandle descriptorSetLayout, Device device, AllocationCallbacks? allocator)
	{
		this.descriptorSetLayout = descriptorSetLayout;
		this.device = device;
		this.allocator = allocator;

		device.Register(this);
	}
}
