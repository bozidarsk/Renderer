namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkStencilOp.html">VkStencilOp</see>
///  - Stencil comparison function.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public enum StencilOp : uint
{
	Keep = 0,
	Zero = 1,
	Replace = 2,
	IncrementAndClamp = 3,
	DecrementAndClamp = 4,
	Invert = 5,
	IncrementAndWrap = 6,
	DecrementAndWrap = 7,
}
