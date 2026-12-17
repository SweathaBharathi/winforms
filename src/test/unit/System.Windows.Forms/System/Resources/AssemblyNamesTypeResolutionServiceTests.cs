// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Collections.Concurrent;

namespace System.Resources.Tests;

/// <summary>
///  Tests the resource type resolver's shared-framework cache.
/// </summary>
public class AssemblyNamesTypeResolutionServiceTests
{
    [Theory]
    [InlineData(
        @"C:\Program Files\dotnet\shared\Microsoft.NETCore.App\10.0.0\System.Private.CoreLib.dll",
        @"C:\Program Files\dotnet\shared\")]
    [InlineData(
        @"C:\Program Files (x86)\dotnet\shared\Microsoft.NETCore.App\10.0.0\System.Private.CoreLib.dll",
        @"C:\Program Files (x86)\dotnet\shared\")]
    [InlineData(
        @"D:\CustomDotnet\shared\Microsoft.NETCore.App\10.0.0\System.Private.CoreLib.dll",
        @"D:\CustomDotnet\shared\")]
    [InlineData(
        @"D:\repo\.dotnet\shared\Microsoft.NETCore.App\10.0.0-preview.1\System.Private.CoreLib.dll",
        @"D:\repo\.dotnet\shared\")]
    public void GetSharedFrameworkPath_SharedRuntime_ReturnsSharedDirectory(string location, string expected)
    {
        Assert.Equal(expected, AssemblyNamesTypeResolutionService.GetSharedFrameworkPath(location));
    }

    [Theory]
    [InlineData("")]
    [InlineData(@"D:\Application\System.Private.CoreLib.dll")]
    [InlineData(@"D:\Application\publish\System.Private.CoreLib.dll")]
    [InlineData(@"D:\Application\Microsoft.NETCore.App\10.0.0\System.Private.CoreLib.dll")]
    [InlineData(@"D:\Application\shared\Application\10.0.0\System.Private.CoreLib.dll")]
    public void GetSharedFrameworkPath_NotSharedRuntime_ReturnsNull(string location)
    {
        Assert.Null(AssemblyNamesTypeResolutionService.GetSharedFrameworkPath(location));
    }

    [Theory]
    [InlineData(typeof(string), false)]
    [InlineData(typeof(string), true)]
    [InlineData(typeof(Uri), false)]
    [InlineData(typeof(Uri), true)]
    public void GetType_SharedFrameworkType_CachesType(Type type, bool assemblyQualified)
    {
        AssemblyNamesTypeResolutionService resolver = new([type.Assembly.GetName()]);
        string name = (assemblyQualified ? type.AssemblyQualifiedName : type.FullName)!;

        Assert.Same(type, resolver.GetType(name));
        Assert.Same(type, GetCachedTypes(resolver)[name]);
        Assert.Same(type, resolver.GetType(name));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void GetType_CustomType_DoesNotCacheType(bool assemblyQualified)
    {
        Type type = typeof(AssemblyNamesTypeResolutionServiceTests);
        AssemblyNamesTypeResolutionService resolver = new([type.Assembly.GetName()]);
        string name = (assemblyQualified ? type.AssemblyQualifiedName : type.FullName)!;

        Assert.Same(type, resolver.GetType(name));
        Assert.Empty(GetCachedTypes(resolver));
        Assert.Same(type, resolver.GetType(name));
    }

    [Fact]
    public void GetType_IgnoreCase_DoesNotAffectCaseSensitiveLookup()
    {
        AssemblyNamesTypeResolutionService resolver = new([typeof(string).Assembly.GetName()]);
        const string Name = "system.string";

        Assert.Same(typeof(string), resolver.GetType(Name, throwOnError: true, ignoreCase: true));
        Assert.Null(resolver.GetType(Name, throwOnError: false, ignoreCase: false));
        Assert.Throws<ArgumentException>(() => resolver.GetType(Name, throwOnError: true, ignoreCase: false));
        Assert.Same(typeof(string), resolver.GetType(Name, throwOnError: true, ignoreCase: true));
    }

    [Fact]
    public void GetType_UnknownType_DoesNotCacheFailure()
    {
        AssemblyNamesTypeResolutionService resolver = new(null);
        const string Name = "Missing.ResourceType";

        Assert.Null(resolver.GetType(Name, throwOnError: false));
        Assert.Empty(GetCachedTypes(resolver));
        Assert.Throws<ArgumentException>(() => resolver.GetType(Name));
        Assert.Empty(GetCachedTypes(resolver));
    }

    private static ConcurrentDictionary<string, Type> GetCachedTypes(AssemblyNamesTypeResolutionService resolver)
        => Assert.IsType<ConcurrentDictionary<string, Type>>((object?)resolver.TestAccessor.Dynamic._cachedTypes);
}
