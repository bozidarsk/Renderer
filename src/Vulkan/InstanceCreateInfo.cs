using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Structure specifying parameters of a newly created instance.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkInstanceCreateInfo.html">VkInstanceCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct InstanceCreateInfo : IDisposable, IChainable
{
	public readonly StructureType Type = StructureType.InstanceCreateInfo;
	public readonly nint Next;
	public readonly InstanceCreateFlags Flags;
	private readonly Box<ApplicationInfo> applicationInfo;
	private readonly uint enabledLayerCount;
	private readonly Box<cstring> enabledLayerNames;
	private readonly uint enabledExtensionCount;
	private readonly Box<cstring> enabledExtensionNames;

	public readonly ApplicationInfo ApplicationInfo => applicationInfo;

	public string?[]? EnabledLayerNames => enabledLayerNames.ToArray(enabledLayerCount)?.Select(x => (string?)x).ToArray();
	public string?[]? EnabledExtensionNames => enabledExtensionNames.ToArray(enabledExtensionCount)?.Select(x => (string?)x).ToArray();

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	/// <summary>
	/// Returns up to requested number of global layer properties.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkEnumerateInstanceLayerProperties.html">vkEnumerateInstanceLayerProperties</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public static unsafe LayerProperties[] GetLayerProperties()
	{
		Result result;

		result = vkEnumerateInstanceLayerProperties(out uint count, ref Unsafe.AsRef<LayerProperties>(default));
		if (result != Result.Success) throw new VulkanException(result);

		var properties = new LayerProperties[count];

		result = vkEnumerateInstanceLayerProperties(out count, ref MemoryMarshal.GetArrayDataReference(properties));
		if (result != Result.Success) throw new VulkanException(result);

		return properties;
	}

	/// <summary>
	/// Returns up to requested number of global extension properties.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkEnumerateInstanceExtensionProperties.html">vkEnumerateInstanceExtensionProperties</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public static unsafe ExtensionProperties[] GetExtensionProperties(string? layerName)
	{
		Result result;

		result = vkEnumerateInstanceExtensionProperties(layerName, out uint count, ref Unsafe.AsRef<ExtensionProperties>(default));
		if (result != Result.Success) throw new VulkanException(result);

		var extensions = new ExtensionProperties[count];

		result = vkEnumerateInstanceExtensionProperties(layerName, out count, ref MemoryMarshal.GetArrayDataReference(extensions));
		if (result != Result.Success) throw new VulkanException(result);

		return extensions;
	}

	/// <summary>
	/// Create a new Vulkan instance.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCreateInstance.html">vkCreateInstance</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public Instance CreateInstance(AllocationCallbacks? allocator)
	{
		Result result = vkCreateInstance(in this, allocator?.Handle ?? default, out InstanceHandle handle);
		if (result != Result.Success) throw new VulkanException(result);

		return new(handle, allocator) { ApiVersion = ApplicationInfo.ApiVersion };
	}

	public void Dispose()
	{
		foreach (var x in enabledLayerNames.ToArray(enabledLayerCount) ?? [])
			x.Dispose();

		foreach (var x in enabledExtensionNames.ToArray(enabledExtensionCount) ?? [])
			x.Dispose();

		applicationInfo.Dispose();
		enabledLayerNames.Dispose();
		enabledExtensionNames.Dispose();
	}

	public InstanceCreateInfo(InstanceCreateFlags flags, ApplicationInfo applicationInfo, string?[]? enabledLayerNames, string?[]? enabledExtensionNames)
	{
		this.Flags = flags;

		this.applicationInfo = new(applicationInfo);

		this.enabledLayerCount = (uint)(enabledLayerNames?.Length ?? 0);
		this.enabledLayerNames = new(enabledLayerNames?.Select(x => (cstring)x).ToArray());

		this.enabledExtensionCount = (uint)(enabledExtensionNames?.Length ?? 0);
		this.enabledExtensionNames = new(enabledExtensionNames?.Select(x => (cstring)x).ToArray());
	}
}
