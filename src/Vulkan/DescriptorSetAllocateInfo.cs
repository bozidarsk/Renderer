using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Structure specifying the allocation parameters for descriptor sets.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDescriptorSetAllocateInfo.html">VkDescriptorSetAllocateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct DescriptorSetAllocateInfo : IDisposable, IChainable
{
	public readonly StructureType Type = StructureType.DescriptorSetAllocateInfo;
	public readonly nint Next;
	private readonly DescriptorPoolHandle descriptorPool;
	private readonly uint descriptorSetCount;
	private readonly Box<DescriptorSetLayoutHandle> setLayouts;

	public DescriptorPool DescriptorPool => throw new NotImplementedException(); // cannot get allocator and device params
	public DescriptorSetLayout[]? SetLayouts => throw new NotImplementedException(); // cannot get allocator and device params

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	/// <summary>
	/// Allocate one or more descriptor sets.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkAllocateDescriptorSets.html">vkAllocateDescriptorSets</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public DescriptorSet[] CreateDescriptorSets(Device device, DescriptorPool descriptorPool)
	{
		var descriptorSetHandles = new DescriptorSetHandle[descriptorSetCount];

		Result result = vkAllocateDescriptorSets(device.Handle, in this, ref MemoryMarshal.GetArrayDataReference(descriptorSetHandles));
		if (result != Result.Success) throw new VulkanException(result);

		return descriptorSetHandles.Select(x => new DescriptorSet(x, device, descriptorPool)).ToArray();
	}

	public void Dispose()
	{
		setLayouts.Dispose();
	}

	public DescriptorSetAllocateInfo(
		DescriptorPool descriptorPool,
		DescriptorSetLayout[]? setLayouts
	)
	{
		this.descriptorPool = descriptorPool.Handle;

		this.descriptorSetCount = (uint)(setLayouts?.Length ?? 0);
		this.setLayouts = new(setLayouts?.Select(x => x.Handle).ToArray());
	}
}
