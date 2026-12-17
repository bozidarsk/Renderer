using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure indicating support for dynamic render pass instances.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPhysicalDeviceDynamicRenderingFeatures.html">VkPhysicalDeviceDynamicRenderingFeatures</see></term>
/// <description>Provided by: VK_VERSION_1_3</description>
/// </item>
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPhysicalDeviceDynamicRenderingFeaturesKHR.html">VkPhysicalDeviceDynamicRenderingFeaturesKHR</see></term>
/// <description>Provided by: VK_KHR_dynamic_rendering</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct PhysicalDeviceDynamicRenderingFeatures : IChainable
{
	public readonly StructureType Type = StructureType.PhysicalDeviceDynamicRenderingFeatures;
	public readonly nint Next;
	public readonly bool32 DynamicRendering;

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public PhysicalDeviceDynamicRenderingFeatures(bool dynamicRendering)
	{
		this.DynamicRendering = dynamicRendering;
	}
}
