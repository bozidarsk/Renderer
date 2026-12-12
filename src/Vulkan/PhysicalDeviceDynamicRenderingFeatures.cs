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
