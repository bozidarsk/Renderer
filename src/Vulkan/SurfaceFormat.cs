namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSurfaceFormatKHR.html">VkSurfaceFormatKHR</see>
///  - Structure describing a supported swapchain format-color space pair.
/// </summary>
/// <remarks>Provided by: VK_KHR_surface</remarks>
public readonly struct SurfaceFormat
{
	public readonly Format Format;
	public readonly ColorSpace ColorSpace;
}
