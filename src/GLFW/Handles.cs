global using WindowHandle = GLFW.Handle<GLFW.Window>;
global using MonitorHandle = GLFW.Handle<GLFW.Monitor>;
global using ImageHandle = GLFW.Handle<GLFW.Image>;
global using CursorHandle = GLFW.Handle<GLFW.Cursor>;

namespace GLFW;

internal readonly struct Handle<T> where T : class
{
	private readonly nint value;

	public static explicit operator nint(Handle<T> handle) => handle.value;

	public static bool operator ==(Handle<T> a, Handle<T> b) => a.value == b.value;
	public static bool operator !=(Handle<T> a, Handle<T> b) => a.value != b.value;
	public override bool Equals(object? other) => (other is Handle<T> x) ? x.value == value : false;

	public override string ToString() => $"0x{value:x}";
	public override int GetHashCode() => value.GetHashCode();
}
