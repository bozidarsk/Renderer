namespace Vulkan;

/// <summary>
/// Structure specifying a push constant range.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPushConstantRange.html">VkPushConstantRange</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct PushConstantRange
{
	public readonly ShaderStage Stage;
	public readonly uint Offset;
	public readonly uint Size;

	public PushConstantRange(ShaderStage stage, uint offset, uint size) => (this.Stage, this.Offset, this.Size) = (stage, offset, size);
}
