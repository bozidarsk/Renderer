using System;
using System.Runtime.CompilerServices;

using static Vulkan.Functions;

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
public readonly struct DescriptorSetLayoutCreateInfo : IDisposable, IChainable
{
	public readonly StructureType Type = StructureType.DescriptorSetLayoutCreateInfo;
	public readonly nint Next;
	public readonly DescriptorSetLayoutCreateFlags Flags;
	private readonly uint bindingCount;
	private readonly Box<DescriptorSetLayoutBinding> bindings;

	public DescriptorSetLayoutBinding[]? Bindings => bindings.ToArray(bindingCount);

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	/// <summary>
	/// Create a new descriptor set layout.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCreateDescriptorSetLayout.html">vkCreateDescriptorSetLayout</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public DescriptorSetLayout CreateDescriptorSetLayout(Device device, AllocationCallbacks? allocator)
	{
		Result result = vkCreateDescriptorSetLayout(device.Handle, in this, allocator?.Handle ?? default, out DescriptorSetLayoutHandle handle);
		if (result != Result.Success) throw new VulkanException(result);

		return new(handle, device, allocator);
	}

	public void Dispose()
	{
		bindings.Dispose();
	}

	public DescriptorSetLayoutCreateInfo(
		DescriptorSetLayoutCreateFlags flags,
		DescriptorSetLayoutBinding[]? bindings
	)
	{
		this.Flags = flags;

		this.bindingCount = (uint)(bindings?.Length ?? 0);
		this.bindings = new(bindings);
	}
}
