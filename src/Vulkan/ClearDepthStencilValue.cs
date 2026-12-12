namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkClearDepthStencilValue.html">VkClearDepthStencilValue</see>
///  - Structure specifying a clear depth stencil value.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public readonly struct ClearDepthStencilValue
{
	public readonly float Depth;
	public readonly uint Stencil;

	public ClearDepthStencilValue(float depth, uint stencil) => (this.Depth, this.Stencil) = (depth, stencil);
}
