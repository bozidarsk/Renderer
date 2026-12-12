using System;
using System.Runtime.InteropServices;

using static Vulkan.Constants;

namespace Vulkan;

/// <summary>
/// Structure specifying parameters of a newly created descriptor set layout.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDescriptorSetLayoutCreateInfo.html">VkDescriptorSetLayoutCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct DescriptorSetLayoutCreateInfo : IDisposable
{
	public readonly StructureType Type = StructureType.DescriptorSetLayoutCreateInfo;
	public readonly nint Next;
	public readonly DescriptorSetLayoutCreateFlags Flags;
	private readonly uint bindingCount;
	private readonly Box<DescriptorSetLayoutBinding> bindings;

	public DescriptorSetLayoutBinding[]? Bindings => bindings.ToArray(bindingCount);

	public DescriptorSetLayout CreateDescriptorSetLayout(Device device, AllocationCallbacks? allocator)
	{
		Result result = vkCreateDescriptorSetLayout(device.Handle, in this, allocator?.Handle ?? default, out DescriptorSetLayoutHandle handle);
		if (result != Result.Success) throw new VulkanException(result);

		return new(handle, device, allocator);

		[DllImport(VK_LIB)] static extern Result vkCreateDescriptorSetLayout(DeviceHandle device, in DescriptorSetLayoutCreateInfo createInfo, AllocationCallbacksHandle allocator, out DescriptorSetLayoutHandle descriptorSetLayout);
	}

	public void Dispose()
	{
		bindings.Dispose();
	}

	public DescriptorSetLayoutCreateInfo(
		nint next,
		DescriptorSetLayoutCreateFlags flags,
		DescriptorSetLayoutBinding[]? bindings
	)
	{
		this.Next = next;
		this.Flags = flags;

		this.bindingCount = (uint)(bindings?.Length ?? 0);
		this.bindings = new(bindings);
	}
}
