namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkComponentMapping.html">VkComponentMapping</see>
///  - Structure specifying a color component mapping.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public readonly struct ComponentMapping
{
	public readonly ComponentSwizzle r;
	public readonly ComponentSwizzle g;
	public readonly ComponentSwizzle b;
	public readonly ComponentSwizzle a;

	public ComponentMapping(ComponentSwizzle r, ComponentSwizzle g, ComponentSwizzle b, ComponentSwizzle a) =>
		(this.r, this.g, this.b, this.a) = (r, g, b, a)
	;
}
