using System.Runtime.InteropServices;

namespace Vulkan;

/// <summary>
/// Application-defined debug messenger callback function.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/PFN_vkDebugUtilsMessengerCallbackEXT.html">PFN_vkDebugUtilsMessengerCallbackEXT</see></term>
/// <description>Provided by: VK_EXT_debug_utils</description>
/// </item>
/// </list>
/// </remarks>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate bool DebugUtilsMessengerCallbackEXT(
	DebugUtilsMessageSeverity messageSeverity,
	DebugUtilsMessageType messageType,
	in DebugUtilsMessengerCallbackData callbackData,
	nint userData
);
