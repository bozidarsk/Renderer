using System;

namespace Vulkan;

/// <summary>
/// Structure specifying application information.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkApplicationInfo.html">VkApplicationInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct ApplicationInfo : IDisposable
{
	public readonly StructureType Type = StructureType.ApplicationInfo;
	public readonly nint Next;
	private readonly cstring applicationName;
	public readonly uint ApplicationVersion;
	private readonly cstring engineName;
	public readonly uint EngineVersion;
	public readonly uint ApiVersion;

	public string? ApplicationName => applicationName;
	public string? EngineName => engineName;

	public void Dispose()
	{
		applicationName.Dispose();
		engineName.Dispose();
	}

	public ApplicationInfo(nint next, string applicationName, uint applicationVersion, string engineName, uint engineVersion, uint apiVersion)
	{
		this.Next = next;
		this.applicationName = applicationName;
		this.ApplicationVersion = applicationVersion;
		this.engineName = engineName;
		this.EngineVersion = engineVersion;
		this.ApiVersion = apiVersion;
	}
}
