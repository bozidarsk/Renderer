using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure specifying physical device properties.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPhysicalDeviceProperties2.html">VkPhysicalDeviceProperties2</see></term>
/// <description>Provided by: VK_VERSION_1_1</description>
/// </item>
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPhysicalDeviceProperties2KHR.html">VkPhysicalDeviceProperties2KHR</see></term>
/// <description>Provided by: VK_KHR_get_physical_device_properties2</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct PhysicalDeviceProperties2 : IChainable
{
	public readonly StructureType Type = StructureType.PhysicalDeviceProperties2;
	public readonly nint Next;
	public readonly PhysicalDeviceProperties Properties;

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public PhysicalDeviceProperties2(
		PhysicalDeviceProperties properties
	)
	{
		this.Properties = properties;
	}
}
