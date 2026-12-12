namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPhysicalDeviceDynamicRenderingFeatures.html">VkPhysicalDeviceDynamicRenderingFeatures</see>
///  - Structure indicating support for dynamic render pass instances.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_3</remarks>
public readonly struct PhysicalDeviceDynamicRenderingFeatures
{
	public readonly StructureType Type = StructureType.PhysicalDeviceDynamicRenderingFeatures;
	public readonly nint Next;
	public readonly bool32 DynamicRendering;

	public PhysicalDeviceDynamicRenderingFeatures(nint next, bool dynamicRendering)
	{
		this.Next = next;
		this.DynamicRendering = dynamicRendering;
	}
}
