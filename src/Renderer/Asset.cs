using System;

namespace Renderer;

public abstract class Asset
{
	private readonly WeakReference reference;

	public abstract void Free();

	protected Asset()
	{
		reference = new(this, trackResurrection: false);
		Renderer.RegisterAsset(reference);
	}

	~Asset()
	{
		Free();
		Renderer.UnregisterAsset(reference);
	}
}
