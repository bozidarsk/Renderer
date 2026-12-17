using System;
using System.Runtime.CompilerServices;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Structure specifying parameters of a newly created descriptor pool.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDescriptorPoolCreateInfo.html">VkDescriptorPoolCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct DescriptorPoolCreateInfo : IDisposable, IChainable
{
	public readonly StructureType Type = StructureType.DescriptorPoolCreateInfo;
	public readonly nint Next;
	public readonly DescriptorPoolCreateFlags Flags;
	public readonly uint MaxSets;
	private readonly uint poolSizeCount;
	private readonly Box<DescriptorPoolSize> poolSizes;

	public DescriptorPoolSize[]? PoolSizes => poolSizes.ToArray(poolSizeCount);

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	/// <summary>
	/// Creates a descriptor pool object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCreateDescriptorPool.html">vkCreateDescriptorPool</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public DescriptorPool CreateDescriptorPool(Device device, AllocationCallbacks? allocator)
	{
		Result result = vkCreateDescriptorPool(device.Handle, in this, allocator?.Handle ?? default, out DescriptorPoolHandle handle);
		if (result != Result.Success) throw new VulkanException(result);

		return new(handle, device, allocator);
	}

	public void Dispose()
	{
		poolSizes.Dispose();
	}

	public DescriptorPoolCreateInfo(
		DescriptorPoolCreateFlags flags,
		uint maxSets,
		DescriptorPoolSize[]? poolSizes
	)
	{
		this.Flags = flags;
		this.MaxSets = maxSets;

		this.poolSizeCount = (uint)(poolSizes?.Length ?? 0);
		this.poolSizes = new(poolSizes);
	}
}
