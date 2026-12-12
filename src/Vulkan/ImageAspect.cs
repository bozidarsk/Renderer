namespace Vulkan;

/// <summary>
/// Bitmask specifying which aspects of an image are included in a view.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkImageAspectFlagBits.html">VkImageAspectFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum ImageAspect : uint
{
	None = 0,
	Color = 0x00000001,
	Depth = 0x00000002,
	Stencil = 0x00000004,
	Metadata = 0x00000008,
	Plane0 = 0x00000010,
	Plane1 = 0x00000020,
	Plane2 = 0x00000040,
	MemoryPlane0Ext = 0x00000080,
	MemoryPlane1Ext = 0x00000100,
	MemoryPlane2Ext = 0x00000200,
	MemoryPlane3Ext = 0x00000400,
	Plane0Khr = Plane0,
	Plane1Khr = Plane1,
	Plane2Khr = Plane2,
	NoneKhr = None,
}
