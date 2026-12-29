// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;
using System.Windows.Forms.ComponentModel.Com2Interop;
using static System.ComponentModel.TypeConverter;

namespace System.Windows.Forms.Tests.ComponentModel.Com2Interop;

/// <summary>
///  Tests the COM enum type converter.
/// </summary>
public class Com2EnumConverterTests
{
    [Fact]
    public void CanConvertFromAndTo_AdvertisesSupportedTypes()
    {
        Com2EnumConverter converter = CreateConverter();

        Assert.True(converter.CanConvertFrom(typeof(string)));
        Assert.True(converter.CanConvertTo(typeof(TestOptions)));
        Assert.False(converter.GetStandardValuesExclusive());
        Assert.True(converter.GetStandardValuesSupported());
    }

    [Fact]
    public void ConvertFrom_StringMatchesNameAndPreservesUnknownText()
    {
        Com2EnumConverter converter = CreateConverter();

        Assert.Equal(1, (int)converter.ConvertFrom("first")!);
        Assert.Equal("unknown", (string)converter.ConvertFrom("unknown")!);
    }

    [Fact]
    public void ConvertTo_StringAndEnum_UsesConfiguredValues()
    {
        Com2EnumConverter converter = CreateConverter();

        Assert.Equal("Second", (string)converter.ConvertTo(2, typeof(string))!);
        Assert.Equal(TestOptions.Second, (TestOptions)converter.ConvertTo(2, typeof(TestOptions))!);
    }

    [Fact]
    public void GetStandardValues_CachesValuesUntilRefreshed()
    {
        TestEnum values = new();
        Com2EnumConverter converter = new(values);

        StandardValuesCollection firstValues = converter.GetStandardValues(context: null)!;
        Assert.Equal(new object[] { 1, 2 }, firstValues.Cast<object>().ToArray());
        Assert.Same(firstValues, converter.GetStandardValues(context: null));

        values.SetValues(["Updated"], [3]);
        Assert.Same(firstValues, converter.GetStandardValues(context: null));

        converter.RefreshValues();

        StandardValuesCollection refreshedValues = converter.GetStandardValues(context: null)!;
        Assert.NotSame(firstValues, refreshedValues);
        Assert.Equal(new object[] { 3 }, refreshedValues.Cast<object>().ToArray());
    }

    [Fact]
    public void IsValid_NullIsInvalidAndConfiguredValueIsValid()
    {
        Com2EnumConverter converter = CreateConverter();

        Assert.False(converter.IsValid(null));
        Assert.True(converter.IsValid(2));
    }

    private static Com2EnumConverter CreateConverter() => new(new TestEnum());

    /// <summary>
    ///  Enum type used to verify conversion to a managed enum.
    /// </summary>
    private enum TestOptions
    {
        First = 1,
        Second = 2
    }

    /// <summary>
    ///  Supplies replaceable values for converter cache tests.
    /// </summary>
    private sealed class TestEnum : Com2Enum
    {
        public TestEnum() => SetValues(["First", "Second"], [1, 2]);

        public void SetValues(string[] names, object[] values) => PopulateArrays(names, values);
    }
}
