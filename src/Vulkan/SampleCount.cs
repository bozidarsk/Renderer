namespace Vulkan;

/// <summary>
/// Bitmask specifying sample counts supported for an image used for storage operations.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSampleCountFlagBits.html">VkSampleCountFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct SampleCount
{
	private readonly uint value;

	public static bool operator ==(SampleCount a, SampleCount b) => a.value == b.value;
	public static bool operator !=(SampleCount a, SampleCount b) => a.value != b.value;
	public override bool Equals(object? other) => (other is SampleCount x) ? x.value == value : false;

	public static implicit operator uint(SampleCount x) => x.value;
	public static implicit operator SampleCount(uint x) => new(x);

	public override string ToString() => value.ToString();
	public override int GetHashCode() => value.GetHashCode();

	private SampleCount(uint value) => this.value = value;
}
