using System;
using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Specify parameters of a name to give to an object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDebugUtilsObjectNameInfoEXT.html">VkDebugUtilsObjectNameInfoEXT</see></term>
/// <description>Provided by: VK_EXT_debug_utils</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct DebugUtilsObjectNameInfo : IDisposable, IChainable
{
	public readonly StructureType Type = StructureType.DebugUtilsObjectNameInfoEXT;
	public readonly nint Next;
	public readonly ObjectType ObjectType;
	public readonly ulong ObjectHandle;
	private readonly cstring objectName;

	public string? ObjectName => objectName;

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public override string? ToString() => ObjectName;

	public void Dispose()
	{
		objectName.Dispose();
	}

	public DebugUtilsObjectNameInfo(
		ObjectType objectType,
		ulong objectHandle,
		string? objectName
	)
	{
		this.ObjectType = objectType;
		this.ObjectHandle = objectHandle;
		this.objectName = objectName;
	}
}
