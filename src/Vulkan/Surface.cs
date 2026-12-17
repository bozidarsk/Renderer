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

	/// <summary>
	/// Destroy a VkSurfaceKHR object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkDestroySurfaceKHRKHR.html">vkDestroySurfaceKHRKHR</see></term>
	/// <description>Provided by: VK_KHR_surface</description>
	/// </item>
	/// </list>
	/// </remarks>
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
