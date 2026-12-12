namespace Vulkan;

/// <summary>
/// Structure specifying vertex input binding description.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkVertexInputBindingDescription.html">VkVertexInputBindingDescription</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct VertexInputBindingDescription
{
	public readonly uint Binding;
	public readonly uint Stride;
	public readonly VertexInputRate InputRate;

	public VertexInputBindingDescription(uint binding, uint stride, VertexInputRate inputRate) =>
		(this.Binding, this.Stride, this.InputRate) = (binding, stride, inputRate)
	;
}
