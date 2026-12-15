namespace Vulkan;

/// <summary>
/// Structure describing capabilities of a surface.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSurfaceCapabilitiesKHR.html">VkSurfaceCapabilitiesKHR</see></term>
/// <description>Provided by: VK_KHR_surface</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct SurfaceCapabilities
{
	public readonly uint MinImageCount;
	public readonly uint MaxImageCount;
	public readonly Extent2D CurrentExtent;
	public readonly Extent2D MinImageExtent;
	public readonly Extent2D MaxImageExtent;
	public readonly uint MaxImageArrayLayers;
	public readonly SurfaceTransformFlags SupportedTransforms;
	public readonly SurfaceTransformFlags CurrentTransform;
	public readonly CompositeAlphaFlags SupportedCompositeAlpha;
	public readonly ImageUsage SupportedUsage;
}
