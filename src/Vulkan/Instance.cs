using System;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;
using System.Linq;

using static Vulkan.Constants;
using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Opaque handle to an instance object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkInstance.html">VkInstance</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public sealed class Instance : VulkanObject<Instance>
{
	private readonly InstanceHandle instance;
	private readonly AllocationCallbacks? allocator;

	internal override InstanceHandle Handle => instance;
	public override ObjectType Type => ObjectType.Instance;

	public required uint ApiVersion { get; init; }

	private PhysicalDevice[]? physicalDevices = null;

	/// <summary>
	/// Enumerates the physical devices accessible to a Vulkan instance.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkEnumeratePhysicalDevices.html">vkEnumeratePhysicalDevices</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public unsafe PhysicalDevice[] PhysicalDevices
	{
		get
		{
			if (this.physicalDevices != null)
				return this.physicalDevices;

			Result result;

			result = vkEnumeratePhysicalDevices(instance, out uint count, ref Unsafe.AsRef<PhysicalDeviceHandle>(default));
			if (result != Result.Success) throw new VulkanException(result);

			var physicalDevices = new PhysicalDeviceHandle[count];

			result = vkEnumeratePhysicalDevices(instance, out count, ref MemoryMarshal.GetArrayDataReference(physicalDevices));
			if (result != Result.Success) throw new VulkanException(result);

			this.physicalDevices = physicalDevices.Select(x => new PhysicalDevice(x, this)).ToArray();

			return this.physicalDevices;
		}
	}

	public Surface CreateSurface(GLFW.Window window)
	{
		Result result = glfwCreateWindowSurface(instance, window.NativeHandle, allocator?.Handle ?? default, out SurfaceHandle surface);
		if (result != Result.Success) throw new VulkanException(result);

		return new(surface, this, allocator);

		[DllImport(GLFW_LIB)] static extern Result glfwCreateWindowSurface(InstanceHandle instance, nint window, AllocationCallbacksHandle allocator, out SurfaceHandle surface);
	}

	/// <summary>
	/// Destroy an instance of Vulkan.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkDestroyInstance.html">vkDestroyInstance</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public override void Dispose()
	{
		if (IsDisposed)
			return;

		base.Dispose();

		vkDestroyInstance(instance, allocator?.Handle ?? default);
	}

	internal Instance(InstanceHandle instance, AllocationCallbacks? allocator)
	{
		this.instance = instance;
		this.allocator = allocator;
	}
}
