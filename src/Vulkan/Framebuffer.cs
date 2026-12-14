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
public sealed class Framebuffer : VulkanObject<Framebuffer>, IDisposable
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

	public void Dispose()
	{
		vkDestroyFramebuffer(device.Handle, framebuffer, allocator?.Handle ?? default);
	}

	internal Framebuffer(FramebufferHandle framebuffer, Device device, AllocationCallbacks? allocator) =>
		(this.framebuffer, this.device, this.allocator) = (framebuffer, device, allocator)
	;
}
