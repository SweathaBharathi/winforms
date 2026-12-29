// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows.Forms.ComponentModel.Com2Interop;

namespace System.Windows.Forms.Tests.ComponentModel.Com2Interop;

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
}
