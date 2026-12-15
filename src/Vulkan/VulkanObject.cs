using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;

namespace Vulkan;

public /* closed */ abstract class VulkanObject<TSelf> : IDisposable where TSelf : VulkanObject<TSelf>
{
	private readonly ConcurrentDictionary<IDisposable, byte> children = new();
	private ulong isDisposed = 0;

	internal abstract Handle<TSelf> Handle { get; }

	public abstract ObjectType Type { get; }

	public virtual string? Name
	{
		set => throw new NotImplementedException();
		get => throw new NotImplementedException();
	}

	internal bool IsDisposed
	{
		get => Interlocked.Read(ref isDisposed) != 0;
		init => isDisposed = value ? 1ul : 0ul;
 	}

	internal void Register(IDisposable child)
	{
		children.TryAdd(child, default);

		if (IsDisposed)
		{
			children.Remove(child, out var _);

			throw new ObjectDisposedException(null);
		}
	}

	internal void Unregister(IDisposable child)
	{
		children.TryRemove(child, out var _);
	}

	public virtual void Dispose()
	{
		if (Interlocked.Exchange(ref isDisposed, 1ul) != 0)
			return;

		foreach ((var x, var _) in children.ToArray())
			x.Dispose();
	}

	public override string ToString()
	{
		string? name = null;

		try { name = Name; }
		catch (NotImplementedException) { }

		return name ?? $"{Type}({Handle})";
	}
}
