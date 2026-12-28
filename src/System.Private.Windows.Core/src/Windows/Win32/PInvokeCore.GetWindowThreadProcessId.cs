// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Windows.Win32;

internal static partial class PInvokeCore
{
    // The pinned metadata does not preserve this API's native error.
    [DllImport(Libraries.User32, ExactSpelling = true, SetLastError = true)]
    public static extern unsafe uint GetWindowThreadProcessId(HWND hWnd, uint* lpdwProcessId);

    [DllImport(Libraries.User32, ExactSpelling = true, SetLastError = true)]
    public static extern uint GetWindowThreadProcessId(HWND hWnd, out uint lpdwProcessId);

    /// <inheritdoc cref="GetWindowThreadProcessId(HWND, uint*)"/>
    public static unsafe uint GetWindowThreadProcessId(HWND hWnd)
        => GetWindowThreadProcessId(hWnd, lpdwProcessId: null);

    /// <inheritdoc cref="GetWindowThreadProcessId(HWND, uint*)"/>
    public static unsafe uint GetWindowThreadProcessId<T>(T hWnd, out uint lpdwProcessId)
        where T : IHandle<HWND>
    {
        uint processId;
        uint result = GetWindowThreadProcessId(hWnd.Handle, &processId);
        lpdwProcessId = processId;
        GC.KeepAlive(hWnd.Wrapper);
        return result;
    }
}
