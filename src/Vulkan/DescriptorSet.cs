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
public sealed class DescriptorSet : IDisposable
{
	private readonly DescriptorSetHandle descriptorSet;
	private readonly Device device;
	private readonly DescriptorPool descriptorPool;

	internal DescriptorSetHandle Handle => descriptorSet;

	public void Dispose()
	{
		vkFreeDescriptorSets(device.Handle, descriptorPool.Handle, 1, ref MemoryMarshal.GetArrayDataReference([descriptorSet]));
	}

	public override string ToString() => descriptorSet.ToString();

	internal DescriptorSet(DescriptorSetHandle descriptorSet, Device device, DescriptorPool descriptorPool) =>
		(this.descriptorSet, this.device, this.descriptorPool) = (descriptorSet, device, descriptorPool)
	;
}
