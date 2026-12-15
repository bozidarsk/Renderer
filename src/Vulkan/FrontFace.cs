namespace Vulkan;

/// <summary>
/// Interpret polygon front-facing orientation.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkFrontFace.html">VkFrontFace</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum FrontFace : uint
{
	CounterClockwise = 0,
	Clockwise = 1,
}
