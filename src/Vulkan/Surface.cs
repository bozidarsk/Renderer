using System;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Opaque handle to a surface object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSurfaceKHR.html">VkSurfaceKHR</see></term>
/// <description>Provided by: VK_KHR_surface</description>
/// </item>
/// </list>
/// </remarks>
public sealed class Surface : VulkanObject<Surface>
{
	private readonly SurfaceHandle surface;
	private readonly Instance instance;
	private readonly AllocationCallbacks? allocator;

	internal override SurfaceHandle Handle => surface;
	public override ObjectType Type => ObjectType.SurfaceKHR;

	public bool IsSupported(PhysicalDevice physicalDevice, uint queueFamilyIndex)
	{
		Result result = vkGetPhysicalDeviceSurfaceSupportKHR(physicalDevice.Handle, queueFamilyIndex, surface, out bool32 x);
		if (result != Result.Success) throw new VulkanException(result);

		return x;
	}

	public unsafe PresentMode[] GetSurfacePresentModes(PhysicalDevice physicalDevice)
	{
		Result result;

		result = vkGetPhysicalDeviceSurfacePresentModesKHR(physicalDevice.Handle, surface, out uint count, ref Unsafe.AsRef<PresentMode>(default));
		if (result != Result.Success) throw new VulkanException(result);

		var modes = new PresentMode[count];

		result = vkGetPhysicalDeviceSurfacePresentModesKHR(physicalDevice.Handle, surface, out count, ref MemoryMarshal.GetArrayDataReference(modes));
		if (result != Result.Success) throw new VulkanException(result);

		return modes;
	}

	public unsafe SurfaceFormat[] GetSurfaceFormats(PhysicalDevice physicalDevice)
	{
		Result result;

		result = vkGetPhysicalDeviceSurfaceFormatsKHR(physicalDevice.Handle, surface, out uint count, ref Unsafe.AsRef<SurfaceFormat>(default));
		if (result != Result.Success) throw new VulkanException(result);

		var formats = new SurfaceFormat[count];

		result = vkGetPhysicalDeviceSurfaceFormatsKHR(physicalDevice.Handle, surface, out count, ref MemoryMarshal.GetArrayDataReference(formats));
		if (result != Result.Success) throw new VulkanException(result);

		return formats;
	}

	public SurfaceCapabilities GetSurfaceCapabilities(PhysicalDevice physicalDevice)
	{
		Result result = vkGetPhysicalDeviceSurfaceCapabilitiesKHR(physicalDevice.Handle, surface, out SurfaceCapabilities capabilities);
		if (result != Result.Success) throw new VulkanException(result);

		return capabilities;
	}

	public override void Dispose()
	{
		if (IsDisposed)
			return;

		base.Dispose();
		instance.Unregister(this);

		vkDestroySurfaceKHR(instance.Handle, surface, allocator?.Handle ?? default);
	}

	internal Surface(SurfaceHandle surface, Instance instance, AllocationCallbacks? allocator)
	{
		this.surface = surface;
		this.instance = instance;
		this.allocator = allocator;

		instance.Register(this);
	}
}
