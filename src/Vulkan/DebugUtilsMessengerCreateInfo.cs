using System.Runtime.CompilerServices;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Structure specifying parameters of a newly created debug messenger.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDebugUtilsMessengerCreateInfoEXT.html">VkDebugUtilsMessengerCreateInfoEXT</see></term>
/// <description>Provided by: VK_EXT_debug_utils</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct DebugUtilsMessengerCreateInfo : IChainable
{
	public readonly StructureType Type = StructureType.DebugUtilsMessengerCreateInfoEXT;
	public readonly nint Next;
	public readonly DebugUtilsMessengerCreateFlags Flags;
	public readonly DebugUtilsMessageSeverity MessageSeverity;
	public readonly DebugUtilsMessageType MessageType;
	public readonly DebugUtilsMessengerCallbackEXT UserCallback;
	public readonly nint UserData;

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	/// <summary>
	/// Create a debug messenger object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCreateDebugUtilsMessengerEXT.html">vkCreateDebugUtilsMessengerEXT</see></term>
	/// <description>Provided by: VK_EXT_debug_utils</description>
	/// </item>
	/// </list>
	/// </remarks>
	public DebugUtilsMessenger CreateDebugUtilsMessanger(Instance instance, AllocationCallbacks? allocator)
	{
		Result result = vkCreateDebugUtilsMessengerEXT(instance.Handle, in this, allocator?.Handle ?? default, out DebugUtilsMessengerHandle handle);
		if (result != Result.Success) throw new VulkanException(result);

		return new(handle, instance, allocator);
	}

	public DebugUtilsMessengerCreateInfo(
		DebugUtilsMessengerCreateFlags flags,
		DebugUtilsMessageSeverity messageSeverity,
		DebugUtilsMessageType messageType,
		DebugUtilsMessengerCallbackEXT userCallback,
		nint userData
	)
	{
		this.Flags = flags;
		this.MessageSeverity = messageSeverity;
		this.MessageType = messageType;
		this.UserCallback = userCallback;
		this.UserData = userData;
	}
}
