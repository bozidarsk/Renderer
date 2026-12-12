namespace Vulkan;

/// <summary>
/// Structure specifying a clear depth stencil value.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkClearDepthStencilValue.html">VkClearDepthStencilValue</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct ClearDepthStencilValue
{
	public readonly float Depth;
	public readonly uint Stencil;

	public ClearDepthStencilValue(float depth, uint stencil) => (this.Depth, this.Stencil) = (depth, stencil);
}
