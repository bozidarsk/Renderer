using System;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Opaque handle to a framebuffer object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkFramebuffer.html">VkFramebuffer</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public sealed class Framebuffer : VulkanObject<Framebuffer>
{
	private readonly FramebufferHandle framebuffer;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal override FramebufferHandle Handle => framebuffer;
	public override ObjectType Type => ObjectType.Framebuffer;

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
	/// Destroy a framebuffer object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkDestroyFramebuffer.html">vkDestroyFramebuffer</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public override void Dispose()
	{
		if (IsDisposed)
			return;

		base.Dispose();
		device.Unregister(this);

		vkDestroyFramebuffer(device.Handle, framebuffer, allocator?.Handle ?? default);
	}

	internal Framebuffer(FramebufferHandle framebuffer, Device device, AllocationCallbacks? allocator)
	{
		this.framebuffer = framebuffer;
		this.device = device;
		this.allocator = allocator;

		device.Register(this);
	}
}
