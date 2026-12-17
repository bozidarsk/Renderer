using System;
using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure specifying creation flags for descriptor set layout bindings.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDescriptorSetLayoutBindingFlagsCreateInfo.html">VkDescriptorSetLayoutBindingFlagsCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_2</description>
/// </item>
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDescriptorSetLayoutBindingFlagsCreateInfoEXT.html">VkDescriptorSetLayoutBindingFlagsCreateInfoEXT</see></term>
/// <description>Provided by: VK_EXT_descriptor_indexing</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct DescriptorSetLayoutBindingFlagsCreateInfo : IDisposable, IChainable
{
	public readonly StructureType Type = StructureType.DescriptorSetLayoutBindingFlagsCreateInfo;
	public readonly nint Next;
	private readonly uint bindingCount;
	private readonly Box<DescriptorBindingFlags> bindingFlags;

	public DescriptorBindingFlags[]? BindingFlags => bindingFlags.ToArray(bindingCount);

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public void Dispose()
	{
		bindingFlags.Dispose();
	}

	public DescriptorSetLayoutBindingFlagsCreateInfo(
		DescriptorBindingFlags[]? bindingFlags
	)
	{
		this.bindingCount = (uint)(bindingFlags?.Length ?? 0);
		this.bindingFlags = new(bindingFlags);
	}
}
