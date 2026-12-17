using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure describing descriptor indexing features that can be supported by an implementation.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPhysicalDeviceDescriptorIndexingFeatures.html">VkPhysicalDeviceDescriptorIndexingFeatures</see></term>
/// <description>Provided by: VK_VERSION_1_2</description>
/// </item>
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPhysicalDeviceDescriptorIndexingFeaturesEXT.html">VkPhysicalDeviceDescriptorIndexingFeaturesEXT</see></term>
/// <description>Provided by: VK_EXT_descriptor_indexing</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct PhysicalDeviceDescriptorIndexingFeatures : IChainable
{
	public readonly StructureType Type = StructureType.PhysicalDeviceDescriptorIndexingFeatures;
	public readonly nint Next;
	public readonly bool32 ShaderInputAttachmentArrayDynamicIndexing;
	public readonly bool32 ShaderUniformTexelBufferArrayDynamicIndexing;
	public readonly bool32 ShaderStorageTexelBufferArrayDynamicIndexing;
	public readonly bool32 ShaderUniformBufferArrayNonUniformIndexing;
	public readonly bool32 ShaderSampledImageArrayNonUniformIndexing;
	public readonly bool32 ShaderStorageBufferArrayNonUniformIndexing;
	public readonly bool32 ShaderStorageImageArrayNonUniformIndexing;
	public readonly bool32 ShaderInputAttachmentArrayNonUniformIndexing;
	public readonly bool32 ShaderUniformTexelBufferArrayNonUniformIndexing;
	public readonly bool32 ShaderStorageTexelBufferArrayNonUniformIndexing;
	public readonly bool32 DescriptorBindingUniformBufferUpdateAfterBind;
	public readonly bool32 DescriptorBindingSampledImageUpdateAfterBind;
	public readonly bool32 DescriptorBindingStorageImageUpdateAfterBind;
	public readonly bool32 DescriptorBindingStorageBufferUpdateAfterBind;
	public readonly bool32 DescriptorBindingUniformTexelBufferUpdateAfterBind;
	public readonly bool32 DescriptorBindingStorageTexelBufferUpdateAfterBind;
	public readonly bool32 DescriptorBindingUpdateUnusedWhilePending;
	public readonly bool32 DescriptorBindingPartiallyBound;
	public readonly bool32 DescriptorBindingVariableDescriptorCount;
	public readonly bool32 RuntimeDescriptorArray;

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public PhysicalDeviceDescriptorIndexingFeatures(
		bool shaderInputAttachmentArrayDynamicIndexing,
		bool shaderUniformTexelBufferArrayDynamicIndexing,
		bool shaderStorageTexelBufferArrayDynamicIndexing,
		bool shaderUniformBufferArrayNonUniformIndexing,
		bool shaderSampledImageArrayNonUniformIndexing,
		bool shaderStorageBufferArrayNonUniformIndexing,
		bool shaderStorageImageArrayNonUniformIndexing,
		bool shaderInputAttachmentArrayNonUniformIndexing,
		bool shaderUniformTexelBufferArrayNonUniformIndexing,
		bool shaderStorageTexelBufferArrayNonUniformIndexing,
		bool descriptorBindingUniformBufferUpdateAfterBind,
		bool descriptorBindingSampledImageUpdateAfterBind,
		bool descriptorBindingStorageImageUpdateAfterBind,
		bool descriptorBindingStorageBufferUpdateAfterBind,
		bool descriptorBindingUniformTexelBufferUpdateAfterBind,
		bool descriptorBindingStorageTexelBufferUpdateAfterBind,
		bool descriptorBindingUpdateUnusedWhilePending,
		bool descriptorBindingPartiallyBound,
		bool descriptorBindingVariableDescriptorCount,
		bool runtimeDescriptorArray
	)
	{
		this.ShaderInputAttachmentArrayDynamicIndexing = shaderInputAttachmentArrayDynamicIndexing;
		this.ShaderUniformTexelBufferArrayDynamicIndexing = shaderUniformTexelBufferArrayDynamicIndexing;
		this.ShaderStorageTexelBufferArrayDynamicIndexing = shaderStorageTexelBufferArrayDynamicIndexing;
		this.ShaderUniformBufferArrayNonUniformIndexing = shaderUniformBufferArrayNonUniformIndexing;
		this.ShaderSampledImageArrayNonUniformIndexing = shaderSampledImageArrayNonUniformIndexing;
		this.ShaderStorageBufferArrayNonUniformIndexing = shaderStorageBufferArrayNonUniformIndexing;
		this.ShaderStorageImageArrayNonUniformIndexing = shaderStorageImageArrayNonUniformIndexing;
		this.ShaderInputAttachmentArrayNonUniformIndexing = shaderInputAttachmentArrayNonUniformIndexing;
		this.ShaderUniformTexelBufferArrayNonUniformIndexing = shaderUniformTexelBufferArrayNonUniformIndexing;
		this.ShaderStorageTexelBufferArrayNonUniformIndexing = shaderStorageTexelBufferArrayNonUniformIndexing;
		this.DescriptorBindingUniformBufferUpdateAfterBind = descriptorBindingUniformBufferUpdateAfterBind;
		this.DescriptorBindingSampledImageUpdateAfterBind = descriptorBindingSampledImageUpdateAfterBind;
		this.DescriptorBindingStorageImageUpdateAfterBind = descriptorBindingStorageImageUpdateAfterBind;
		this.DescriptorBindingStorageBufferUpdateAfterBind = descriptorBindingStorageBufferUpdateAfterBind;
		this.DescriptorBindingUniformTexelBufferUpdateAfterBind = descriptorBindingUniformTexelBufferUpdateAfterBind;
		this.DescriptorBindingStorageTexelBufferUpdateAfterBind = descriptorBindingStorageTexelBufferUpdateAfterBind;
		this.DescriptorBindingUpdateUnusedWhilePending = descriptorBindingUpdateUnusedWhilePending;
		this.DescriptorBindingPartiallyBound = descriptorBindingPartiallyBound;
		this.DescriptorBindingVariableDescriptorCount = descriptorBindingVariableDescriptorCount;
		this.RuntimeDescriptorArray = runtimeDescriptorArray;
	}
}
