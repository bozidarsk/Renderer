using System.Runtime.InteropServices;

namespace Vulkan;

/// <summary>
/// Structure specifying a clear value.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkClearValue.html">VkClearValue</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[StructLayout(LayoutKind.Explicit)]
public readonly struct ClearValue
{
	[FieldOffset(0)] public readonly ClearColorValue Color;
	[FieldOffset(0)] public readonly ClearDepthStencilValue DepthStencil;

	public ClearValue(ClearColorValue color) => this.Color = color;
	public ClearValue(ClearDepthStencilValue depthStencil) => this.DepthStencil = depthStencil;
}
