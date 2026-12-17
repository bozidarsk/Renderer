using System;
using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Specify parameters of a label region.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDebugUtilsLabelEXT.html">VkDebugUtilsLabelEXT</see></term>
/// <description>Provided by: VK_EXT_debug_utils</description>
/// </item>
/// </list>
/// </remarks>
public unsafe struct DebugUtilsLabel : IDisposable, IChainable
{
	public readonly StructureType Type = StructureType.DebugUtilsLabelEXT;
	public readonly nint Next;
	private readonly cstring labelName;
	private fixed float color[4];

	public string? LabelName => labelName;
	public (float r, float g, float b, float a) Color => (color[0], color[1], color[2], color[3]);

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public override string? ToString() => LabelName;

	public void Dispose()
	{
		labelName.Dispose();
	}

	public DebugUtilsLabel(string? labelName, (float r, float g, float b, float a) color)
	{
		this.labelName = labelName;

		(this.color[0], this.color[1], this.color[2], this.color[3]) = color;
	}
}
