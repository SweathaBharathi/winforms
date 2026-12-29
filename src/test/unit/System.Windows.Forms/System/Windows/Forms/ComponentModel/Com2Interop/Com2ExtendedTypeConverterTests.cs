// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms.ComponentModel.Com2Interop;

namespace System.Windows.Forms.Tests.ComponentModel.Com2Interop;

/// <summary>
///  Tests delegation by the COM extended type converter.
/// </summary>
public class Com2ExtendedTypeConverterTests
{
    [Fact]
    public void ConstructorFromType_UsesTypeDescriptorConverter()
    {
        Com2ExtendedTypeConverter converter = new(typeof(int));

        Assert.IsType<Int32Converter>(converter.InnerConverter);
    }

    [Fact]
    public void ConversionMethods_DelegateToInnerConverter()
    {
        Com2ExtendedTypeConverter converter = new(new Int32Converter());

        Assert.True(converter.CanConvertFrom(typeof(string)));
        Assert.True(converter.CanConvertTo(typeof(string)));
        Assert.Equal(42, (int)converter.ConvertFrom(null, CultureInfo.InvariantCulture, "42")!);
        Assert.Equal("42", (string)converter.ConvertTo(null, CultureInfo.InvariantCulture, 42, typeof(string))!);
        Assert.True(converter.IsValid(null, "42"));
        Assert.False(converter.IsValid(null, "not a number"));
    }

    [Fact]
    public void GetWrappedConverter_FindsConvertersThroughNestedWrappers()
    {
        Com2ExtendedTypeConverter inner = new(new Int32Converter());
        Com2ExtendedTypeConverter outer = new(inner);

        Assert.Same(inner, outer.GetWrappedConverter(typeof(Com2ExtendedTypeConverter)));
        Assert.IsType<Int32Converter>(outer.GetWrappedConverter(typeof(Int32Converter)));
        Assert.Null(outer.GetWrappedConverter(typeof(StringConverter)));
    }

    [Fact]
    public void CreateInstanceAndProperties_DelegateToInnerConverter()
    {
        Com2ExtendedTypeConverter converter = new(new PointConverter());
        Hashtable propertyValues = new()
        {
            ["X"] = 20,
            ["Y"] = 30
        };

        Assert.True(converter.GetCreateInstanceSupported());
        Assert.Equal(new Point(20, 30), (Point)converter.CreateInstance(null, propertyValues)!);
        Assert.True(converter.GetPropertiesSupported());
    }

    [Fact]
    public void StandardValues_DelegateToInnerConverter()
    {
        Com2ExtendedTypeConverter converter = new(new EnumConverter(typeof(DayOfWeek)));

        Assert.True(converter.GetStandardValuesSupported());
        Assert.True(converter.GetStandardValuesExclusive());
        Assert.Contains(DayOfWeek.Monday, converter.GetStandardValues()!.Cast<DayOfWeek>());
    }

    [Fact]
    public void NullInnerConverter_UsesBaseTypeConverterBehavior()
    {
        Com2ExtendedTypeConverter converter = new((TypeConverter?)null);

        Assert.Null(converter.InnerConverter);
        Assert.False(converter.CanConvertFrom(typeof(string)));
        Assert.True(converter.CanConvertTo(typeof(string)));
        Assert.False(converter.GetCreateInstanceSupported());
        Assert.False(converter.GetPropertiesSupported());
        Assert.False(converter.GetStandardValuesSupported());
    }

    [Fact]
    [RequiresUnreferencedCode("Tests delegated TypeDescriptor property lookup.")]
    public void GetProperties_DelegatesToInnerConverter()
    {
        Com2ExtendedTypeConverter converter = new(new PointConverter());

        PropertyDescriptorCollection properties = converter.GetProperties(null, new Point(1, 2), null)!;

        Assert.NotNull(properties["X"]);
        Assert.NotNull(properties["Y"]);
    }
}
