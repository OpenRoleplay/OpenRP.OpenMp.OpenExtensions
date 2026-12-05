using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

namespace OpenRP.OpenMp.OpenExtensions.Interop;

/// <summary>
/// Finds out whether the server loaded the component, and converts the C API's ints and strings.
/// </summary>
internal static class OpenExtLibrary
{
    // An export every version of the C API has, to tell the component apart from another file of that name.
    private const string KnownExport = "OpenExt_HasPlugin";

    // Station names and catalogue names are short; the component cuts longer text to fit and zero-terminates it.
    internal const int TextBufferSize = 128;

    private static readonly Lazy<bool> Loaded = new(IsComponentLoaded);

    // Where open.mp loads the Linux build from, relative to the server's folder.
    private const string LinuxComponentPath = "components/openext.so";

    /// <summary>True when the component (<c>openext.dll</c> or <c>openext.so</c>) is loaded and exports the C API.</summary>
    internal static bool IsLoaded => Loaded.Value;

    /// <summary>The C API's yes/no value for <paramref name="value"/>.</summary>
    internal static int ToInt(bool value) => value ? 1 : 0;

    /// <summary>The zero-terminated UTF-8 text in <paramref name="buffer"/>.</summary>
    internal static string GetText(ReadOnlySpan<byte> buffer)
    {
        int length = buffer.IndexOf((byte)0);
        return Encoding.UTF8.GetString(length < 0 ? buffer : buffer[..length]);
    }

    /// <summary>
    /// Resolves <see cref="OpenExtInterop.Library"/> for the interop calls. On Linux it first loads
    /// <c>components/openext.so</c>, which gives back the copy open.mp already loaded; anything else falls back to
    /// .NET's own lookup (on Windows that finds the loaded <c>openext.dll</c> by its short name).
    /// </summary>
    internal static IntPtr ResolveComponent(string libraryName, Assembly assembly, DllImportSearchPath? searchPath)
    {
        if (libraryName != OpenExtInterop.Library || OperatingSystem.IsWindows())
        {
            return IntPtr.Zero;
        }
        return NativeLibrary.TryLoad(LinuxComponentPath, out IntPtr handle) ? handle : IntPtr.Zero;
    }

    private static bool IsComponentLoaded()
    {
        IntPtr handle = ResolveComponent(OpenExtInterop.Library, typeof(OpenExtLibrary).Assembly, null);
        if (handle == IntPtr.Zero
            && !NativeLibrary.TryLoad(OpenExtInterop.Library, typeof(OpenExtLibrary).Assembly, null, out handle))
        {
            return false;
        }
        return NativeLibrary.TryGetExport(handle, KnownExport, out _);
    }
}
