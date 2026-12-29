// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Drawing;
using System.Windows.Forms.ComponentModel.Com2Interop;
using Windows.Win32.System.Variant;

namespace System.Windows.Forms.Tests.ComponentModel.Com2Interop;

/// <summary>
///  Tests the COM OLE color converter.
/// </summary>
public class COM2ColorConverterTests
{
    private static readonly Com2PropertyDescriptor s_stubDescriptor = new(
        default,
        "Color",
        [],
        default,
        default,
        default,
        default);

    [Fact]
    public void ConvertNativeToManaged_SignedAndUnsignedOleColors_ReturnsColor()
    {
        Com2ColorConverter converter = new();
        int signedOleColor = ColorTranslator.ToOle(Color.CadetBlue);
        uint unsignedOleColor = (uint)ColorTranslator.ToOle(Color.Orange);

        Color signedColor = (Color)converter.ConvertNativeToManaged((VARIANT)signedOleColor, s_stubDescriptor)!;
        Color unsignedColor = (Color)converter.ConvertNativeToManaged((VARIANT)unsignedOleColor, s_stubDescriptor)!;

        Assert.Equal(Color.CadetBlue.ToArgb(), signedColor.ToArgb());
        Assert.Equal(Color.Orange.ToArgb(), unsignedColor.ToArgb());
        Assert.Equal(typeof(Color), converter.ManagedType);
    }

    [Fact]
    public void ConvertNativeToManaged_UnsupportedVariant_ReturnsBlack()
    {
        Com2ColorConverter converter = new();

        Color color = (Color)converter.ConvertNativeToManaged(default, s_stubDescriptor)!;

        Assert.Equal(Color.Black.ToArgb(), color.ToArgb());
    }

    [Fact]
    public void ConvertManagedToNative_Color_ReturnsOleColorWithoutCancellingSet()
    {
        Com2ColorConverter converter = new();
        bool cancelSet = true;
        int oleColor = ColorTranslator.ToOle(Color.Aquamarine);

        using VARIANT nativeValue = converter.ConvertManagedToNative(Color.Aquamarine, s_stubDescriptor, ref cancelSet);

        Assert.False(cancelSet);
        Assert.Equal(oleColor, (int)nativeValue);
    }

    [Fact]
    public void ConvertManagedToNative_NullDefaultsToBlack()
    {
        Com2ColorConverter converter = new();
        bool cancelSet = true;

        using VARIANT nativeValue = converter.ConvertManagedToNative(null, s_stubDescriptor, ref cancelSet);

        Assert.False(cancelSet);
        Assert.Equal(ColorTranslator.ToOle(Color.Black), (int)nativeValue);
    }
}
