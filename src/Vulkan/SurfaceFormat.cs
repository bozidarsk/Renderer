namespace Vulkan;

/// <summary>
/// Structure describing a supported swapchain format-color space pair.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSurfaceFormatKHR.html">VkSurfaceFormatKHR</see></term>
/// <description>Provided by: VK_KHR_surface</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct SurfaceFormat
{
	public readonly Format Format;
	public readonly ColorSpace ColorSpace;
}
