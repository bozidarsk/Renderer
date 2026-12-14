using System;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Opaque handle to a debug messenger object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDebugUtilsMessengerEXT.html">VkDebugUtilsMessengerEXT</see></term>
/// <description>Provided by: VK_EXT_debug_utils</description>
/// </item>
/// </list>
/// </remarks>
public sealed class DebugUtilsMessenger : VulkanObject<DebugUtilsMessenger>, IDisposable
{
	private readonly DebugUtilsMessengerHandle debugUtilsMessenger;
	private readonly Instance instance;
	private readonly AllocationCallbacks? allocator;

	internal override DebugUtilsMessengerHandle Handle => debugUtilsMessenger;
	public override ObjectType Type => ObjectType.DebugUtilsMessengerEXT;

	public void Dispose()
	{
		vkDestroyDebugUtilsMessengerEXT(instance.Handle, debugUtilsMessenger, allocator?.Handle ?? default);
	}

	internal DebugUtilsMessenger(DebugUtilsMessengerHandle debugUtilsMessenger, Instance instance, AllocationCallbacks? allocator) =>
		(this.debugUtilsMessenger, this.instance, this.allocator) = (debugUtilsMessenger, instance, allocator)
	;
}
