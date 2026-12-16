using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Opaque handle to a physical device object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPhysicalDevice.html">VkPhysicalDevice</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public sealed class PhysicalDevice : VulkanObject<PhysicalDevice>
{
	private readonly PhysicalDeviceHandle physicalDevice;
	private readonly Instance instance;

	internal override PhysicalDeviceHandle Handle => physicalDevice;
	public override ObjectType Type => ObjectType.PhysicalDevice;

	internal uint ApiVersion => instance.ApiVersion;

	private PhysicalDeviceMemoryProperties? memoryProperties = null;
	public PhysicalDeviceMemoryProperties MemoryProperties
	{
		get
		{
			if (this.memoryProperties != null)
				return this.memoryProperties.Value;

			vkGetPhysicalDeviceMemoryProperties(physicalDevice, out PhysicalDeviceMemoryProperties memoryProperties);
			this.memoryProperties = memoryProperties;

			return memoryProperties;
		}
	}

	private PhysicalDeviceProperties? properties = null;
	public PhysicalDeviceProperties Properties
	{
		get
		{
			if (this.properties != null)
				return this.properties.Value;

			vkGetPhysicalDeviceProperties(physicalDevice, out PhysicalDeviceProperties properties);
			this.properties = properties;

			return properties;
		}
	}

	private PhysicalDeviceFeatures? features = null;
	public PhysicalDeviceFeatures Features
	{
		get
		{
			if (this.features != null)
				return this.features.Value;

			vkGetPhysicalDeviceFeatures(physicalDevice, out PhysicalDeviceFeaturesStruct features);
			this.features = features;

			return features;
		}
	}

	private QueueFamilyProperties[]? queueFamilyProperties = null;
	public unsafe QueueFamilyProperties[] QueueFamilyProperties
	{
		get
		{
			if (this.queueFamilyProperties != null)
				return this.queueFamilyProperties;

			vkGetPhysicalDeviceQueueFamilyProperties(physicalDevice, out uint count, ref Unsafe.AsRef<QueueFamilyProperties>(default));

			var queueFamilyProperties = new QueueFamilyProperties[count];

			vkGetPhysicalDeviceQueueFamilyProperties(physicalDevice, out count, ref MemoryMarshal.GetArrayDataReference(queueFamilyProperties));

			this.queueFamilyProperties = queueFamilyProperties;

			return queueFamilyProperties;
		}
	}

	public bool IsSupported(Surface surface, uint queueFamilyIndex)
	{
		Result result = vkGetPhysicalDeviceSurfaceSupportKHR(physicalDevice, queueFamilyIndex, surface.Handle, out bool32 x);
		if (result != Result.Success) throw new VulkanException(result);

		return x;
	}

	public unsafe PresentMode[] GetSurfacePresentModes(Surface surface)
	{
		Result result;

		result = vkGetPhysicalDeviceSurfacePresentModesKHR(physicalDevice, surface.Handle, out uint count, ref Unsafe.AsRef<PresentMode>(default));
		if (result != Result.Success) throw new VulkanException(result);

		var modes = new PresentMode[count];

		result = vkGetPhysicalDeviceSurfacePresentModesKHR(physicalDevice, surface.Handle, out count, ref MemoryMarshal.GetArrayDataReference(modes));
		if (result != Result.Success) throw new VulkanException(result);

		return modes;
	}

	public unsafe SurfaceFormat[] GetSurfaceFormats(Surface surface)
	{
		Result result;

		result = vkGetPhysicalDeviceSurfaceFormatsKHR(physicalDevice, surface.Handle, out uint count, ref Unsafe.AsRef<SurfaceFormat>(default));
		if (result != Result.Success) throw new VulkanException(result);

		var formats = new SurfaceFormat[count];

		result = vkGetPhysicalDeviceSurfaceFormatsKHR(physicalDevice, surface.Handle, out count, ref MemoryMarshal.GetArrayDataReference(formats));
		if (result != Result.Success) throw new VulkanException(result);

		return formats;
	}

	public SurfaceCapabilities GetSurfaceCapabilities(Surface surface)
	{
		Result result = vkGetPhysicalDeviceSurfaceCapabilitiesKHR(physicalDevice, surface.Handle, out SurfaceCapabilities capabilities);
		if (result != Result.Success) throw new VulkanException(result);

		return capabilities;
	}

	public FormatProperties GetFormatProperties(Format format)
	{
		vkGetPhysicalDeviceFormatProperties(physicalDevice, format, out FormatProperties properties);
		return properties;
	}

	public unsafe ExtensionProperties[] GetExtensionProperties(string? layerName)
	{
		Result result;

		result = vkEnumerateDeviceExtensionProperties(physicalDevice, layerName, out uint count, ref Unsafe.AsRef<ExtensionProperties>(default));
		if (result != Result.Success) throw new VulkanException(result);

		var properties = new ExtensionProperties[count];

		result = vkEnumerateDeviceExtensionProperties(physicalDevice, layerName, out count, ref MemoryMarshal.GetArrayDataReference(properties));
		if (result != Result.Success) throw new VulkanException(result);

		return properties;
	}

	internal PhysicalDevice(PhysicalDeviceHandle physicalDevice, Instance instance)
	{
		this.physicalDevice = physicalDevice;
		this.instance = instance;
	}
}
