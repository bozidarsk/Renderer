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
public sealed class RenderPass : IDisposable
{
	private readonly RenderPassHandle renderPass;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal RenderPassHandle Handle => renderPass;

	public void Dispose()
	{
		vkDestroyRenderPass(device.Handle, renderPass, allocator?.Handle ?? default);
	}

	public override string ToString() => renderPass.ToString();

	internal RenderPass(RenderPassHandle renderPass, Device device, AllocationCallbacks? allocator) =>
		(this.renderPass, this.device, this.allocator) = (renderPass, device, allocator)
	;
}
