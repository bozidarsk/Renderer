using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

using static Vulkan.Constants;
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
	private PhysicalDeviceProperties? properties = null;
	private PhysicalDeviceFeatures? features = null;
	private QueueFamilyProperties[]? queueFamilyProperties = null;

	/// <summary>
	/// Reports memory information for the specified physical device.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkGetPhysicalDeviceMemoryProperties.html">vkGetPhysicalDeviceMemoryProperties</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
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

	/// <summary>
	/// Returns properties of a physical device.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkGetPhysicalDeviceProperties.html">vkGetPhysicalDeviceProperties</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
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

	/// <summary>
	/// Returns properties of a physical device.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkGetPhysicalDeviceProperties2.html">vkGetPhysicalDeviceProperties2</see></term>
	/// <description>Provided by: VK_VERSION_1_1</description>
	/// </item>
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkGetPhysicalDeviceProperties2KHR.html">vkGetPhysicalDeviceProperties2KHR</see></term>
	/// <description>Provided by: VK_KHR_get_physical_device_properties2</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void GetProperties2(ref PhysicalDeviceProperties2 properties)
	{
#if VK_VERSION_1_1
		vkGetPhysicalDeviceProperties2(physicalDevice, ref properties);
#elif VK_KHR_get_physical_device_properties2
		vkGetPhysicalDeviceProperties2KHR(physicalDevice, ref properties);
#else
		if (instance.ApiVersion >= VK_VERSION_1_1)
			vkGetPhysicalDeviceProperties2(physicalDevice, ref properties);
		else
			vkGetPhysicalDeviceProperties2KHR(physicalDevice, ref properties);
#endif
	}

	/// <summary>
	/// Reports capabilities of a physical device.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkGetPhysicalDeviceFeatures.html">vkGetPhysicalDeviceFeatures</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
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

	/// <summary>
	/// Reports properties of the queues of the specified physical device.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkGetPhysicalDeviceQueueFamilyProperties.html">vkGetPhysicalDeviceQueueFamilyProperties</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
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

	/// <summary>
	/// Query if presentation is supported.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkGetPhysicalDeviceSurfaceSupportKHRKHR.html">vkGetPhysicalDeviceSurfaceSupportKHRKHR</see></term>
	/// <description>Provided by: VK_KHR_surface</description>
	/// </item>
	/// </list>
	/// </remarks>
	public bool IsSupported(Surface surface, uint queueFamilyIndex)
	{
		Result result = vkGetPhysicalDeviceSurfaceSupportKHR(physicalDevice, queueFamilyIndex, surface.Handle, out bool32 x);
		if (result != Result.Success) throw new VulkanException(result);

		return x;
	}

	/// <summary>
	/// Query supported presentation modes.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkGetPhysicalDeviceSurfacePresentModesKHRKHR.html">vkGetPhysicalDeviceSurfacePresentModesKHRKHR</see></term>
	/// <description>Provided by: VK_KHR_surface</description>
	/// </item>
	/// </list>
	/// </remarks>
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

	/// <summary>
	/// Query color formats supported by surface.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkGetPhysicalDeviceSurfaceFormatsKHRKHR.html">vkGetPhysicalDeviceSurfaceFormatsKHRKHR</see></term>
	/// <description>Provided by: VK_KHR_surface</description>
	/// </item>
	/// </list>
	/// </remarks>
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

	/// <summary>
	/// Query surface capabilities.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkGetPhysicalDeviceSurfaceCapabilitiesKHRKHR.html">vkGetPhysicalDeviceSurfaceCapabilitiesKHRKHR</see></term>
	/// <description>Provided by: VK_KHR_surface</description>
	/// </item>
	/// </list>
	/// </remarks>
	public SurfaceCapabilities GetSurfaceCapabilities(Surface surface)
	{
		Result result = vkGetPhysicalDeviceSurfaceCapabilitiesKHR(physicalDevice, surface.Handle, out SurfaceCapabilities capabilities);
		if (result != Result.Success) throw new VulkanException(result);

		return capabilities;
	}

	/// <summary>
	/// Lists physical device’s format capabilities.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkGetPhysicalDeviceFormatProperties.html">vkGetPhysicalDeviceFormatProperties</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public FormatProperties GetFormatProperties(Format format)
	{
		vkGetPhysicalDeviceFormatProperties(physicalDevice, format, out FormatProperties properties);
		return properties;
	}

	/// <summary>
	/// Returns properties of available physical device extensions.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkEnumerateDeviceExtensionProperties.html">vkEnumerateDeviceExtensionProperties</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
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
