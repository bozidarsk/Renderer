using System;
using System.Runtime.InteropServices;

using static GLFW.Constants;

namespace GLFW;

public sealed class Cursor : IDisposable
{
	private readonly CursorHandle cursor;

	internal CursorHandle Handle => cursor;

	public void Dispose()
	{
		glfwDestroyCursor(cursor);

		[DllImport(GLFW_LIB)] static extern void glfwDestroyCursor(CursorHandle cursor);
	}

	public override string ToString() => cursor.ToString();

	public Cursor(Image image, int xhot, int yhot)
	{
		this.cursor = glfwCreateCursor(image.Handle, xhot, yhot);

		[DllImport(GLFW_LIB)] static extern CursorHandle glfwCreateCursor(ImageHandle image, int xhot, int yhot);
	}

	public Cursor(CursorShape shape)
	{
		this.cursor = glfwCreateStandardCursor(shape);

		[DllImport(GLFW_LIB)] static extern CursorHandle glfwCreateStandardCursor(CursorShape shape);
	}

	internal Cursor(CursorHandle cursor) => this.cursor = cursor;
}
