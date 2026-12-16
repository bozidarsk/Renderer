using System;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Opaque handle to a render pass object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkRenderPass.html">VkRenderPass</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public sealed class RenderPass : VulkanObject<RenderPass>
{
	private readonly RenderPassHandle renderPass;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal override RenderPassHandle Handle => renderPass;
	public override ObjectType Type => ObjectType.RenderPass;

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
	/// Destroy a render pass object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkDestroyRenderPass.html">vkDestroyRenderPass</see></term>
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

		vkDestroyRenderPass(device.Handle, renderPass, allocator?.Handle ?? default);
	}

	internal RenderPass(RenderPassHandle renderPass, Device device, AllocationCallbacks? allocator)
	{
		this.renderPass = renderPass;
		this.device = device;
		this.allocator = allocator;

		device.Register(this);
	}
}
