using System;

namespace GLFW;

public sealed class Image
{
	private readonly ImageHandle image;

	internal ImageHandle Handle => image;

	public unsafe int Width
	{
		get
		{
			fixed (ImageHandle* pImage = &image)
				return ((int*)pImage)[0];
		}
	}

	public unsafe int Height
	{
		get
		{
			fixed (ImageHandle* pImage = &image)
				return ((int*)pImage)[1];
		}
	}

	public unsafe Color this[int x, int y]
	{
		set
		{
			int width = this.Width;
			int height = this.Height;

			if (x < 0 || y < 0 || x >= width || y >= height)
				throw new ArgumentOutOfRangeException();

			fixed (ImageHandle* pImage = &image)
				((uint*)pImage)[2 + (y * width + x)] = (uint)value;
		}
		get
		{
			int width = this.Width;
			int height = this.Height;

			if (x < 0 || y < 0 || x >= width || y >= height)
				throw new ArgumentOutOfRangeException();

			fixed (ImageHandle* pImage = &image)
				return (Color)(((uint*)pImage)[2 + (y * width + x)]);
		}
	}

	public override string ToString() => image.ToString();

	internal Image(ImageHandle image) => this.image = image;
}
