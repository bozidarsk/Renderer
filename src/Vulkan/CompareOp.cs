namespace Vulkan;

/// <summary>
/// Comparison operator for depth, stencil, and sampler operations.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkCompareOp.html">VkCompareOp</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum CompareOp : uint
{
	Never = 0,
	Less = 1,
	Equal = 2,
	LessOrEqual = 3,
	Greater = 4,
	NotEqual = 5,
	GreaterOrEqual = 6,
	Always = 7,
}
