using System;
using System.Runtime.InteropServices;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Opaque handle to a descriptor set object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDescriptorSet.html">VkDescriptorSet</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public sealed class DescriptorSet : VulkanObject<DescriptorSet>
{
	private readonly DescriptorSetHandle descriptorSet;
	private readonly Device device;
	private readonly DescriptorPool descriptorPool;

	internal override DescriptorSetHandle Handle => descriptorSet;
	public override ObjectType Type => ObjectType.DescriptorSet;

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
	/// Free one or more descriptor sets.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkFreeDescriptorSets.html">vkFreeDescriptorSets</see></term>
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

		vkFreeDescriptorSets(device.Handle, descriptorPool.Handle, 1, ref MemoryMarshal.GetArrayDataReference([descriptorSet]));
	}

	internal DescriptorSet(DescriptorSetHandle descriptorSet, Device device, DescriptorPool descriptorPool)
	{
		this.descriptorSet = descriptorSet;
		this.device = device;
		this.descriptorPool = descriptorPool;

		device.Register(this);
	}
}
