using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Opaque handle to a swapchain object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSwapchainKHR.html">VkSwapchainKHR</see></term>
/// <description>Provided by: VK_KHR_swapchain</description>
/// </item>
/// </list>
/// </remarks>
public sealed class Swapchain : VulkanObject<Swapchain>
{
	private readonly SwapchainHandle swapchain;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal override SwapchainHandle Handle => swapchain;
	public override ObjectType Type => ObjectType.SwapchainKHR;

	public override string? Name
	{
		set
		{
			device.SetObjectName(this, value);
			field = value;
		}
		get;
	}

	/// <summary>
	/// Retrieve the index of the next available presentable image.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkAcquireNextImageKHRKHR.html">vkAcquireNextImageKHRKHR</see></term>
	/// <description>Provided by: VK_KHR_swapchain</description>
	/// </item>
	/// </list>
	/// </remarks>
	public uint GetNextImage(Semaphore? semaphore, Fence? fence)
	{
		Result result = vkAcquireNextImageKHR(device.Handle, swapchain, ulong.MaxValue, semaphore?.Handle ?? default, fence?.Handle ?? default, out uint imageIndex);
		if (result != Result.Success) throw new VulkanException(result);

		return imageIndex;
	}

	/// <summary>
	/// Obtain the array of presentable images associated with a swapchain.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkGetSwapchainImagesKHRKHR.html">vkGetSwapchainImagesKHRKHR</see></term>
	/// <description>Provided by: VK_KHR_swapchain</description>
	/// </item>
	/// </list>
	/// </remarks>
	public unsafe Image[] GetImages()
	{
		vkGetSwapchainImagesKHR(device.Handle, swapchain, out uint count, ref Unsafe.AsRef<ImageHandle>(default));
		var images = new ImageHandle[count];

		Result result = vkGetSwapchainImagesKHR(device.Handle, swapchain, out count, ref MemoryMarshal.GetArrayDataReference(images));
		if (result != Result.Success) throw new VulkanException(result);

		return images.Select(x => new Image(x, device, allocator) { IsDisposed = true }).ToArray();
	}

	/// <summary>
	/// Destroy a swapchain object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkDestroySwapchainKHRKHR.html">vkDestroySwapchainKHRKHR</see></term>
	/// <description>Provided by: VK_KHR_swapchain</description>
	/// </item>
	/// </list>
	/// </remarks>
	public override void Dispose()
	{
		if (IsDisposed)
			return;

		base.Dispose();
		device.Unregister(this);

		vkDestroySwapchainKHR(device.Handle, swapchain, allocator?.Handle ?? default);
	}

	internal Swapchain(SwapchainHandle swapchain, Device device, AllocationCallbacks? allocator)
	{
		this.swapchain = swapchain;
		this.device = device;
		this.allocator = allocator;

		device.Register(this);
	}
}
