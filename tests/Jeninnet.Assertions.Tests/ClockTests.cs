//
// Copyright (c) Jeninnet.
// Part of the Jeninnet Platform.
// Repository: https://github.com/TarekNajem04/Jeninnet.Assertions/
// Licensed under the MIT License.
//
namespace Jeninnet.Assertions.Tests;

[TestClass]
public class ClockTests {
    private static readonly DateTimeOffset _epoch = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    [TestCleanup]
    public void Reset() => AssertionClock.Current = SystemClock.Instance;

    [TestMethod]
    public void Default_Current_IsSystemClock() {
        Assert.IsInstanceOfType<SystemClock>(AssertionClock.Current);
        var drift = (AssertionClock.Current.UtcNow - DateTimeOffset.UtcNow).Duration();
        Assert.IsLessThan(TimeSpan.FromMinutes(1), drift);
    }

    [TestMethod]
    public void Current_Null_ThrowsArgumentNull() =>
        Assert.ThrowsExactly<ArgumentNullException>(() => AssertionClock.Current = null!);

    [TestMethod]
    public void DateTime_UtcKind_UsesUtcNow() {
        AssertionClock.Current = new ManualClock(_epoch, TimeSpan.FromHours(12));

        var value = AssertionClock.Current.UtcNow.UtcDateTime;
        value.Should().BeWithin(TimeSpan.FromSeconds(1));
        value.Should().BeLessThan(TimeSpan.FromHours(1));
    }

    [TestMethod]
    public void DateTime_LocalKind_UsesNow() {
        AssertionClock.Current = new ManualClock(_epoch, TimeSpan.FromHours(12));

        var value = AssertionClock.Current.Now.LocalDateTime;
        value.Should().BeWithin(TimeSpan.FromSeconds(1));
    }

    [TestMethod]
    public void DateTime_BeWithin_BoundaryIsDeterministic() {
        AssertionClock.Current = new ManualClock(_epoch, TimeSpan.Zero);
        var value = new DateTime(2026, 1, 1, 0, 5, 0, DateTimeKind.Utc);

        value.Should().BeWithin(TimeSpan.FromMinutes(5));

        var ex = Assert.ThrowsExactly<AssertionFailedException>(() => value.Should().BeWithin(TimeSpan.FromMinutes(3)));
        Assert.AreEqual("Expected value to be within 00:03:00 of the current moment, but found 01/01/2026 00:05:00.", ex.Message);
    }

    [TestMethod]
    public void DateTime_LessThanMoreThanAtLeast_Boundaries() {
        AssertionClock.Current = new ManualClock(_epoch, TimeSpan.Zero);
        var value = new DateTime(2026, 1, 1, 0, 10, 0, DateTimeKind.Utc);

        value.Should().BeAtLeast(TimeSpan.FromMinutes(10));

        var less = Assert.ThrowsExactly<AssertionFailedException>(() => value.Should().BeLessThan(TimeSpan.FromMinutes(10)));
        Assert.Contains("to be less than 00:10:00 from the current moment", less.Message);

        var more = Assert.ThrowsExactly<AssertionFailedException>(() => value.Should().BeMoreThan(TimeSpan.FromMinutes(10)));
        Assert.Contains("to be more than 00:10:00 from the current moment", more.Message);
    }

    [TestMethod]
    public void DateTimeOffset_BeWithin_UsesInjectedClock() {
        AssertionClock.Current = new ManualClock(_epoch, TimeSpan.FromHours(2));
        var value = new DateTimeOffset(2026, 1, 1, 2, 5, 0, TimeSpan.FromHours(2));

        value.Should().BeWithin(TimeSpan.FromMinutes(5));

        var ex = Assert.ThrowsExactly<AssertionFailedException>(() => value.Should().BeWithin(TimeSpan.FromMinutes(3)));
        Assert.AreEqual("Expected value to be within 00:03:00 of the current moment, but found 01/01/2026 02:05:00 +02:00.", ex.Message);
    }

    [TestMethod]
    public void NullableDateTime_BeWithin_UsesInjectedClock() {
        AssertionClock.Current = new ManualClock(_epoch, TimeSpan.Zero);
        DateTime? value = new DateTime(2026, 1, 1, 0, 5, 0, DateTimeKind.Utc);

        value.Should().BeWithin(TimeSpan.FromMinutes(5));

        var ex = Assert.ThrowsExactly<AssertionFailedException>(() => value.Should().BeWithin(TimeSpan.FromMinutes(3)));
        Assert.Contains("of the current moment, but found 01/01/2026 00:05:00", ex.Message);
    }

    [TestMethod]
    public void NullableDateTimeOffset_BeWithin_UsesInjectedClock() {
        AssertionClock.Current = new ManualClock(_epoch, TimeSpan.FromHours(2));
        DateTimeOffset? value = new DateTimeOffset(2026, 1, 1, 2, 5, 0, TimeSpan.FromHours(2));

        value.Should().BeWithin(TimeSpan.FromMinutes(5));

        var ex = Assert.ThrowsExactly<AssertionFailedException>(() => value.Should().BeWithin(TimeSpan.FromMinutes(3)));
        Assert.Contains("of the current moment, but found 01/01/2026 02:05:00 +02:00", ex.Message);
    }

    [TestMethod]
    public void Advance_MovesTheWindow_WithoutSleeping() {
        var clock = new ManualClock(_epoch, TimeSpan.Zero);
        AssertionClock.Current = clock;
        var value = new DateTime(2026, 1, 1, 0, 5, 0, DateTimeKind.Utc);

        Assert.ThrowsExactly<AssertionFailedException>(() => value.Should().BeWithin(TimeSpan.FromMinutes(4)));

        clock.Advance(TimeSpan.FromMinutes(2));
        value.Should().BeWithin(TimeSpan.FromMinutes(4));
    }

    [TestMethod]
    public async Task Current_IsIsolatedPerAsyncFlow() {
        var parent = new ManualClock(_epoch, TimeSpan.Zero);
        AssertionClock.Current = parent;

        var inherited = await Task.Run(() => AssertionClock.Current);
        var replaced = await Task.Run(() => {
            AssertionClock.Current = new ManualClock(_epoch, TimeSpan.FromHours(5));
            return AssertionClock.Current;
        });

        Assert.AreSame(parent, inherited);
        Assert.AreNotSame(parent, replaced);
        Assert.AreSame(parent, AssertionClock.Current);
    }

    [TestMethod]
    public void NullableDateTime_Windows_AllVerbs_UseInjectedClock() {
        AssertionClock.Current = new ManualClock(_epoch, TimeSpan.FromHours(2));
        var utcNow = AssertionClock.Current.UtcNow.UtcDateTime;
        var localNow = AssertionClock.Current.Now.LocalDateTime;
        DateTime? utcNear = utcNow.AddMinutes(5);
        DateTime? utcUnder = utcNow.AddMinutes(4);
        DateTime? utcOver = utcNow.AddMinutes(6);
        DateTime? localNear = localNow.AddMinutes(5);
        DateTime? localUnder = localNow.AddMinutes(4);
        DateTime? localOver = localNow.AddMinutes(6);
        DateTime? missing = null;
        var window = TimeSpan.FromMinutes(5);

        utcNear.Should().BeWithin(window);
        utcNear.Should().BeAtLeast(window);
        localNear.Should().BeWithin(window);
        localNear.Should().BeAtLeast(window);
        utcUnder.Should().BeLessThan(window);
        localUnder.Should().BeLessThan(window);
        utcOver.Should().BeMoreThan(window);
        localOver.Should().BeMoreThan(window);
        utcNear.Should().BeExactly(window).After(utcNow);
        localNear.Should().BeExactly(window).After(localNow);

        using var scope = new AssertionScope();
        missing.Should().BeWithin(window);
        missing.Should().BeLessThan(window);
        missing.Should().BeMoreThan(window);
        missing.Should().BeAtLeast(window);
        missing.Should().BeExactly(window);
        utcNear.Should().BeLessThan(window);
        localNear.Should().BeMoreThan(window);
        utcOver.Should().BeWithin(TimeSpan.FromMinutes(4));
        localUnder.Should().BeAtLeast(window);

        var failures = scope.Discard();
        Assert.HasCount(9, failures);
        Assert.AreEqual("Expected missing to be within 00:05:00 of the current moment, but found <null>.", failures[0]);
        Assert.AreEqual("Expected utcNear to be less than 00:05:00 from the current moment, but found 01/01/2026 00:05:00.", failures[5]);
        Assert.Contains("Expected localNear to be more than 00:05:00 from the current moment", failures[6]);
        Assert.AreEqual("Expected utcOver to be within 00:04:00 of the current moment, but found 01/01/2026 00:06:00.", failures[7]);
        Assert.Contains("Expected localUnder to be at least 00:05:00 from the current moment", failures[8]);
    }

    [TestMethod]
    public void NullableDateTimeOffset_Windows_AllVerbs_UseInjectedClock() {
        AssertionClock.Current = new ManualClock(_epoch, TimeSpan.FromHours(2));
        var now = AssertionClock.Current.Now;
        DateTimeOffset? near = now.AddMinutes(5);
        DateTimeOffset? under = now.AddMinutes(4);
        DateTimeOffset? over = now.AddMinutes(6);
        DateTimeOffset? missing = null;
        var window = TimeSpan.FromMinutes(5);

        near.Should().BeWithin(window);
        near.Should().BeAtLeast(window);
        under.Should().BeLessThan(window);
        over.Should().BeMoreThan(window);
        near.Should().BeExactly(window).After(now);

        using var scope = new AssertionScope();
        missing.Should().BeWithin(window);
        missing.Should().BeLessThan(window);
        missing.Should().BeMoreThan(window);
        missing.Should().BeAtLeast(window);
        missing.Should().BeExactly(window);
        near.Should().BeLessThan(window);
        near.Should().BeMoreThan(window);
        over.Should().BeWithin(window);
        under.Should().BeAtLeast(window);

        var failures = scope.Discard();
        Assert.HasCount(9, failures);
        Assert.AreEqual("Expected missing to be within 00:05:00 of the current moment, but found <null>.", failures[0]);
        Assert.AreEqual("Expected near to be less than 00:05:00 from the current moment, but found 01/01/2026 02:05:00 +02:00.", failures[5]);
        Assert.AreEqual("Expected over to be within 00:05:00 of the current moment, but found 01/01/2026 02:06:00 +02:00.", failures[7]);
    }

    [TestMethod]
    public void NullableWindows_NegativeWindow_ThrowsArgumentOutOfRange() {
        DateTime? day = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        DateTimeOffset? offset = _epoch;
        var negative = TimeSpan.FromSeconds(-1);

        Assert.AreEqual("window", Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => day.Should().BeWithin(negative)).ParamName);
        Assert.AreEqual("window", Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => day.Should().BeLessThan(negative)).ParamName);
        Assert.AreEqual("window", Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => day.Should().BeMoreThan(negative)).ParamName);
        Assert.AreEqual("window", Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => day.Should().BeAtLeast(negative)).ParamName);
        Assert.AreEqual("window", Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => day.Should().BeExactly(negative)).ParamName);
        Assert.AreEqual("window", Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => offset.Should().BeWithin(negative)).ParamName);
        Assert.AreEqual("window", Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => offset.Should().BeLessThan(negative)).ParamName);
        Assert.AreEqual("window", Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => offset.Should().BeMoreThan(negative)).ParamName);
        Assert.AreEqual("window", Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => offset.Should().BeAtLeast(negative)).ParamName);
        Assert.AreEqual("window", Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => offset.Should().BeExactly(negative)).ParamName);
    }
}
