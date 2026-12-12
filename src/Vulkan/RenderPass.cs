using System;
using System.Runtime.InteropServices;

using static Vulkan.Constants;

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

	public string Name
	{
		set
		{
			var vkSetDebugUtilsObjectNameEXT = Marshal.GetDelegateForFunctionPointer<SetDebugUtilsObjectNameDelegate>(vkGetDeviceProcAddr(device.Handle, "vkSetDebugUtilsObjectNameEXT"));

			using var nameInfo = new DebugUtilsObjectNameInfo(
				next: default,
				objectType: ObjectType.RenderPass,
				objectHandle: (ulong)(nint)renderPass,
				objectName: value ?? throw new ArgumentNullException()
			);

			Result result = vkSetDebugUtilsObjectNameEXT(device.Handle, in nameInfo);
			if (result != Result.Success) throw new VulkanException(result);

			[DllImport(VK_LIB)] static extern nint vkGetDeviceProcAddr(DeviceHandle device, string name);
		}
	}

	public void Dispose()
	{
		vkDestroyRenderPass(device.Handle, renderPass, allocator?.Handle ?? default);

		[DllImport(VK_LIB)] static extern void vkDestroyRenderPass(DeviceHandle device, RenderPassHandle renderPass, AllocationCallbacksHandle allocator);
	}

	public override string ToString() => renderPass.ToString();

	internal RenderPass(RenderPassHandle renderPass, Device device, AllocationCallbacks? allocator) =>
		(this.renderPass, this.device, this.allocator) = (renderPass, device, allocator)
	;
}
