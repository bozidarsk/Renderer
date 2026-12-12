namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkCompareOp.html">VkCompareOp</see>
///  - Comparison operator for depth, stencil, and sampler operations.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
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
