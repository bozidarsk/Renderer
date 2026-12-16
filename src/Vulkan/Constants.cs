namespace Vulkan;

internal static class Constants
{
	public const string VK_LIB =
#if WINDOWS
#error Not implemented. (WINDOWS)
#elif LINUX
		"libvulkan.so"
#elif MAC
#error Not implemented. (MAC)
#else
#error Unknown os.
#endif
	;

	public const string GLFW_LIB =
#if WINDOWS
		"glfw3"
#elif LINUX
		"libglfw.so"
#elif MAC
#error Not implemented. (MAC)
#else
#error Unknown os.
#endif
	;

	public const string SHADERC_LIB =
#if WINDOWS
#error Not implemented. (WINDOWS)
#elif LINUX
		"libshaderc_shared.so"
#elif MAC
#error Not implemented. (MAC)
#else
#error Unknown os.
#endif
	;

	public const uint VK_VERSION_1_0 = 0x400000;
	public const uint VK_VERSION_1_1 = 0x401000;
	public const uint VK_VERSION_1_2 = 0x402000;
	public const uint VK_VERSION_1_3 = 0x403000;
	public const uint VK_VERSION_1_4 = 0x404000;

	public const int VK_MAX_EXTENSION_NAME_SIZE = 256;
	public const int VK_MAX_DESCRIPTION_SIZE = 256;
	public const int VK_MAX_PHYSICAL_DEVICE_NAME_SIZE = 256;
	public const int VK_MAX_MEMORY_TYPES = 32;
	public const int VK_MAX_MEMORY_HEAPS = 16;
	public const int VK_UUID_SIZE = 16;
}
