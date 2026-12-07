using System;
using System.Globalization;
using MassTransit;
using StronglyTypedIds.IntegrationTests.Types;
using Xunit;

namespace StronglyTypedIds.IntegrationTests;

public class TemplateInterfaceTests
{
#if NET6_0_OR_GREATER
    [Fact]
    public void SpanTryFormat_UsesFormatProvider()
    {
        var culture = CultureInfo.GetCultureInfo("de-DE");

        AssertSpanFormat(new IntId(1234567), 1234567.ToString("N0", culture), culture);
        AssertSpanFormat(new ConvertersIntId(1234567), 1234567.ToString("N0", culture), culture);
        AssertSpanFormat(new LongId(1234567), 1234567L.ToString("N0", culture), culture);
        AssertSpanFormat(new ConvertersLongId(1234567), 1234567L.ToString("N0", culture), culture);

        static void AssertSpanFormat<T>(T id, string expected, IFormatProvider provider) where T : ISpanFormattable
        {
            var buffer = new char[64];
            Assert.True(id.TryFormat(buffer, out var charsWritten, "N0", provider));
            Assert.Equal(expected, new string(buffer, 0, charsWritten));
        }
    }
#endif

#if NET7_0_OR_GREATER
    [Fact]
    public void ImplementsComparisonOperatorInterfaces()
    {
        AssertOperators(new GuidId1(Guid.Empty), new GuidId1(Guid.Parse("00000000-0000-0000-0000-000000000001")));
        AssertOperators(new ConvertersGuidId(Guid.Empty), new ConvertersGuidId(Guid.Parse("00000000-0000-0000-0000-000000000001")));
        AssertOperators(new IntId(1), new IntId(2));
        AssertOperators(new ConvertersIntId(1), new ConvertersIntId(2));
        AssertOperators(new LongId(1), new LongId(2));
        AssertOperators(new ConvertersLongId(1), new ConvertersLongId(2));
        AssertOperators(new StringId("a"), new StringId("b"));
        AssertOperators(new ConvertersStringId("a"), new ConvertersStringId("b"));
        AssertOperators(new NullableStringId("a"), new NullableStringId("b"));
        AssertOperators(new NewIdId1(NewId.Empty), NewIdId1.New());
    }

    private static void AssertOperators<T>(T smaller, T larger)
        where T : System.Numerics.IComparisonOperators<T, T, bool>
    {
        var same = smaller;

        Assert.True(smaller == same);
        Assert.False(smaller != same);
        Assert.True(smaller != larger);
        Assert.False(smaller == larger);

        Assert.True(smaller < larger);
        Assert.True(smaller <= larger);
        Assert.True(smaller <= same);
        Assert.False(smaller > larger);
        Assert.True(larger > smaller);
        Assert.True(larger >= smaller);
        Assert.True(larger >= larger);
        Assert.False(larger < smaller);
    }
#endif

#if NET10_0_OR_GREATER
    [Fact]
    public void GuidImplementsIUtf8SpanParsable()
    {
        AssertUtf8RoundTrip(GuidId1.New());
        AssertUtf8RoundTrip(ConvertersGuidId.New());

        static void AssertUtf8RoundTrip<T>(T id) where T : IUtf8SpanFormattable, IUtf8SpanParsable<T>
        {
            var buffer = new byte[64];
            Assert.True(id.TryFormat(buffer, out var bytesWritten, default, null));
            var utf8 = buffer.AsSpan(0, bytesWritten);

            Assert.True(T.TryParse(utf8, null, out var result));
            Assert.Equal(id, result);
            Assert.Equal(id, T.Parse(utf8, null));

            Assert.False(T.TryParse("not a guid"u8, null, out _));
            Assert.Throws<FormatException>(() => T.Parse("not a guid"u8, null));
        }
    }
#endif
}
