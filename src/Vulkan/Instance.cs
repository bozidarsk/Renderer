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

	public Surface? Surface { private set; get; }

	public unsafe PhysicalDevice[] PhysicalDevices
	{
		get
		{
			Result result;

			result = vkEnumeratePhysicalDevices(instance, out uint count, ref Unsafe.AsRef<PhysicalDeviceHandle>(default));
			if (result != Result.Success) throw new VulkanException(result);

			PhysicalDeviceHandle[] devices = new PhysicalDeviceHandle[count];

			result = vkEnumeratePhysicalDevices(instance, out count, ref MemoryMarshal.GetArrayDataReference(devices));
			if (result != Result.Success) throw new VulkanException(result);

			return devices.Select(x => new PhysicalDevice(x)).ToArray();
		}
	}

	public void CreateSurface(GLFW.Window window)
	{
		Result result = glfwCreateWindowSurface(instance, window.NativeHandle, allocator?.Handle ?? default, out SurfaceHandle surface);
		if (result != Result.Success) throw new VulkanException(result);

		this.Surface = new(surface, this, allocator);

		[DllImport(GLFW_LIB)] static extern Result glfwCreateWindowSurface(InstanceHandle instance, nint window, AllocationCallbacksHandle allocator, out SurfaceHandle surface);
	}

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
