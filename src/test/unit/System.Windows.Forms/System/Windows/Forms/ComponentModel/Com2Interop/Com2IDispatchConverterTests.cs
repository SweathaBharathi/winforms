// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms.ComponentModel.Com2Interop;

namespace System.Windows.Forms.Tests.ComponentModel.Com2Interop;

/// <summary>
///  Tests the COM IDispatch type converter.
/// </summary>
[RequiresUnreferencedCode(
    ComNativeDescriptor.ComTypeDescriptorsMessage + " Uses Com2IDispatchConverter which is not trim-compatible.")]
public class Com2IDispatchConverterTests
{
    [Fact]
    public void CanConvertFromAndTo_AdvertisesOnlyStringConversion()
    {
        Com2IDispatchConverter converter = new(allowExpand: true, baseConverter: new StringConverter());

        Assert.False(converter.CanConvertFrom(typeof(string)));
        Assert.False(converter.CanConvertFrom(typeof(object)));
        Assert.True(converter.CanConvertTo(typeof(string)));
        Assert.False(converter.CanConvertTo(typeof(object)));
        Assert.False(converter.GetStandardValuesSupported());
        Assert.True(converter.GetPropertiesSupported());
    }

    [Fact]
    public void GetPropertiesSupported_UsesAllowExpand()
    {
        Com2IDispatchConverter converter = new(allowExpand: false, baseConverter: null);

        Assert.False(converter.GetPropertiesSupported());
    }

    [StaFact]
    public void ConvertToString_Null_ReturnsLocalizedNoneText()
    {
        Com2IDispatchConverter converter = new(allowExpand: false, baseConverter: null);

        Assert.Equal(
            SR.toStringNone,
            converter.ConvertTo(null, CultureInfo.InvariantCulture, null, typeof(string)));
    }

    [StaFact]
    public void ConvertToString_ManagedObject_UsesClassNameFallback()
    {
        Com2IDispatchConverter converter = new(allowExpand: false, baseConverter: null);
        object value = new();
        string expected = ComNativeDescriptor.GetClassName(value);

        Assert.Equal(expected, converter.ConvertTo(null, CultureInfo.InvariantCulture, value, typeof(string)));
    }

    [Fact]
    public void ConvertTo_NonString_DelegatesToInnerConverter()
    {
        Com2IDispatchConverter converter = new(allowExpand: false, baseConverter: new TestTypeConverter());

        Assert.Equal(42, (int)converter.ConvertTo(null, CultureInfo.InvariantCulture, "value", typeof(int))!);
    }

    [Fact]
    [RequiresUnreferencedCode("Tests TypeDescriptor property lookup.")]
    public void GetProperties_ReturnsPropertiesOfValue()
    {
        Com2IDispatchConverter converter = new(allowExpand: true, baseConverter: null);

        PropertyDescriptorCollection properties = converter.GetProperties(null, new Point(1, 2), null);

        Assert.NotNull(properties["X"]);
        Assert.NotNull(properties["Y"]);
    }

    /// <summary>
    ///  Returns a fixed integer value to verify non-string conversion delegation.
    /// </summary>
    private sealed class TestTypeConverter : TypeConverter
    {
        public override object? ConvertTo(
            ITypeDescriptorContext? context,
            CultureInfo? culture,
            object? value,
            Type destinationType)
            => destinationType == typeof(int)
                ? 42
                : base.ConvertTo(context, culture, value, destinationType);
    }
}
