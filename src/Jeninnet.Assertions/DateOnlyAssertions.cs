//
// Copyright (c) Jeninnet.
// Part of the Jeninnet Platform.
// Repository: https://github.com/TarekNajem04/Jeninnet.Platform/
// Licensed under the MIT License.
//
namespace Jeninnet.Assertions;

/// <summary>Provides assertion methods for verifying <see cref="DateOnly"/> values.</summary>
/// <param name="value">The value to assert on.</param>
/// <param name="expression">The caller expression naming the subject under test (captured by <c>Should()</c>).</param>
public class DateOnlyAssertions(DateOnly value, string? expression = null) : AssertionsBase(expression, "date") {
    private readonly DateOnly _value = value;

    private static string Format(DateOnly value) => AssertionScope.FormatInvariant(value);

    /// <summary>Asserts that the value equals <paramref name="expected"/>.</summary>
    /// <param name="expected">The expected value.</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="AssertionFailedException">The values are not equal.</exception>
    public AndConstraint<DateOnlyAssertions> Be(DateOnly expected, string? because = null, params object?[] becauseArgs) {
        if(_value != expected) {
            Fail(Strings.Format(StringKeys.DATE_BE, Expression, Format(expected), Format(_value)), because, becauseArgs);
        }

        return new(this);
    }

    /// <summary>Asserts that the value does not equal <paramref name="unexpected"/>.</summary>
    /// <param name="unexpected">The value the subject must not equal.</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="AssertionFailedException">The values are equal.</exception>
    public AndConstraint<DateOnlyAssertions> NotBe(DateOnly unexpected, string? because = null, params object?[] becauseArgs) {
        if(_value == unexpected) {
            Fail(Strings.Format(StringKeys.DATE_NOT_BE, Expression, Format(unexpected), Format(_value)), because, becauseArgs);
        }

        return new(this);
    }

    /// <summary>Asserts that the value is before <paramref name="expected"/>.</summary>
    /// <param name="expected">The exclusive upper bound.</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="AssertionFailedException">The value is not before <paramref name="expected"/>.</exception>
    public AndConstraint<DateOnlyAssertions> BeBefore(DateOnly expected, string? because = null, params object?[] becauseArgs) {
        if(_value.CompareTo(expected) >= 0) {
            Fail(Strings.Format(StringKeys.DATE_BE_BEFORE, Expression, Format(expected), Format(_value)), because, becauseArgs);
        }

        return new(this);
    }

    /// <summary>Asserts that the value is not before <paramref name="expected"/>.</summary>
    /// <param name="expected">The value the subject must not precede.</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="AssertionFailedException">The value is before <paramref name="expected"/>.</exception>
    public AndConstraint<DateOnlyAssertions> NotBeBefore(DateOnly expected, string? because = null, params object?[] becauseArgs) {
        if(_value.CompareTo(expected) < 0) {
            Fail(Strings.Format(StringKeys.DATE_NOT_BE_BEFORE, Expression, Format(expected), Format(_value)), because, becauseArgs);
        }

        return new(this);
    }

    /// <summary>Asserts that the value is on or before <paramref name="expected"/>.</summary>
    /// <param name="expected">The inclusive upper bound.</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="AssertionFailedException">The value is after <paramref name="expected"/>.</exception>
    public AndConstraint<DateOnlyAssertions> BeOnOrBefore(DateOnly expected, string? because = null, params object?[] becauseArgs) {
        if(_value.CompareTo(expected) > 0) {
            Fail(Strings.Format(StringKeys.DATE_BE_ON_OR_BEFORE, Expression, Format(expected), Format(_value)), because, becauseArgs);
        }

        return new(this);
    }

    /// <summary>Asserts that the value is after <paramref name="expected"/>.</summary>
    /// <param name="expected">The exclusive lower bound.</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="AssertionFailedException">The value is not after <paramref name="expected"/>.</exception>
    public AndConstraint<DateOnlyAssertions> BeAfter(DateOnly expected, string? because = null, params object?[] becauseArgs) {
        if(_value.CompareTo(expected) <= 0) {
            Fail(Strings.Format(StringKeys.DATE_BE_AFTER, Expression, Format(expected), Format(_value)), because, becauseArgs);
        }

        return new(this);
    }

    /// <summary>Asserts that the value is not after <paramref name="expected"/>.</summary>
    /// <param name="expected">The value the subject must not follow.</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="AssertionFailedException">The value is after <paramref name="expected"/>.</exception>
    public AndConstraint<DateOnlyAssertions> NotBeAfter(DateOnly expected, string? because = null, params object?[] becauseArgs) {
        if(_value.CompareTo(expected) > 0) {
            Fail(Strings.Format(StringKeys.DATE_NOT_BE_AFTER, Expression, Format(expected), Format(_value)), because, becauseArgs);
        }

        return new(this);
    }

    /// <summary>Asserts that the value is on or after <paramref name="expected"/>.</summary>
    /// <param name="expected">The inclusive lower bound.</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="AssertionFailedException">The value is before <paramref name="expected"/>.</exception>
    public AndConstraint<DateOnlyAssertions> BeOnOrAfter(DateOnly expected, string? because = null, params object?[] becauseArgs) {
        if(_value.CompareTo(expected) < 0) {
            Fail(Strings.Format(StringKeys.DATE_BE_ON_OR_AFTER, Expression, Format(expected), Format(_value)), because, becauseArgs);
        }

        return new(this);
    }

    /// <summary>Asserts that the year component equals <paramref name="expected"/>.</summary>
    /// <param name="expected">The expected year.</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="AssertionFailedException">The year component differs.</exception>
    public AndConstraint<DateOnlyAssertions> HaveYear(int expected, string? because = null, params object?[] becauseArgs) {
        if(_value.Year != expected) {
            Fail(Strings.Format(StringKeys.DATE_HAVE_YEAR, Expression, AssertionScope.FormatInvariant(expected), AssertionScope.FormatInvariant(_value.Year)), because, becauseArgs);
        }

        return new(this);
    }

    /// <summary>Asserts that the month component equals <paramref name="expected"/>.</summary>
    /// <param name="expected">The expected month (1-12).</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="AssertionFailedException">The month component differs.</exception>
    public AndConstraint<DateOnlyAssertions> HaveMonth(int expected, string? because = null, params object?[] becauseArgs) {
        if(_value.Month != expected) {
            Fail(Strings.Format(StringKeys.DATE_HAVE_MONTH, Expression, AssertionScope.FormatInvariant(expected), AssertionScope.FormatInvariant(_value.Month)), because, becauseArgs);
        }

        return new(this);
    }

    /// <summary>Asserts that the day component equals <paramref name="expected"/>.</summary>
    /// <param name="expected">The expected day of month.</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="AssertionFailedException">The day component differs.</exception>
    public AndConstraint<DateOnlyAssertions> HaveDay(int expected, string? because = null, params object?[] becauseArgs) {
        if(_value.Day != expected) {
            Fail(Strings.Format(StringKeys.DATE_HAVE_DAY, Expression, AssertionScope.FormatInvariant(expected), AssertionScope.FormatInvariant(_value.Day)), because, becauseArgs);
        }

        return new(this);
    }

    /// <summary>Asserts that the value equals one of the <paramref name="expected"/> values.</summary>
    /// <param name="expected">The candidate values, one of which must equal the subject.</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="expected"/> is <see langword="null"/>.</exception>
    /// <exception cref="AssertionFailedException">The value matches none of the candidates.</exception>
    public AndConstraint<DateOnlyAssertions> BeOneOf(DateOnly[] expected, string? because = null, params object?[] becauseArgs) {
        if(expected is null) {
            throw new ArgumentNullException(nameof(expected));
        }

        if(!expected.Contains(_value)) {
            Fail(Strings.Format(StringKeys.DATE_BE_ONE_OF, Expression, string.Join(", ", expected.Select(Format)), Format(_value)), because, becauseArgs);
        }

        return new(this);
    }

    /// <summary>Asserts that the value equals one of the <paramref name="expected"/> values.</summary>
    /// <param name="expected">The candidate values, one of which must equal the subject.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="AssertionFailedException">The value matches none of the candidates.</exception>
    public AndConstraint<DateOnlyAssertions> BeOneOf(params DateOnly[] expected) => BeOneOf(expected, null, []);

    /// <summary>Asserts that the value does not equal any of the <paramref name="expected"/> values.</summary>
    /// <param name="expected">The candidate values, none of which may equal the subject.</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="expected"/> is <see langword="null"/>.</exception>
    /// <exception cref="AssertionFailedException">The value equals one of the candidates.</exception>
    public AndConstraint<DateOnlyAssertions> NotBeOneOf(DateOnly[] expected, string? because = null, params object?[] becauseArgs) {
        if(expected is null) {
            throw new ArgumentNullException(nameof(expected));
        }

        if(expected.Contains(_value)) {
            Fail(Strings.Format(StringKeys.DATE_NOT_BE_ONE_OF, Expression, string.Join(", ", expected.Select(Format)), Format(_value)), because, becauseArgs);
        }

        return new(this);
    }

    /// <summary>Asserts that the value does not equal any of the <paramref name="expected"/> values.</summary>
    /// <param name="expected">The candidate values, none of which may equal the subject.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="AssertionFailedException">The value equals one of the candidates.</exception>
    public AndConstraint<DateOnlyAssertions> NotBeOneOf(params DateOnly[] expected) => NotBeOneOf(expected, null, []);

    /// <summary>Asserts that the value is not on or after <paramref name="unexpected"/>.</summary>
    /// <param name="unexpected">The value the subject must strictly precede.</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="AssertionFailedException">The value is on or after <paramref name="unexpected"/>.</exception>
    public AndConstraint<DateOnlyAssertions> NotBeOnOrAfter(DateOnly unexpected, string? because = null, params object?[] becauseArgs) {
        if(_value.CompareTo(unexpected) >= 0) {
            Fail(Strings.Format(StringKeys.DATE_NOT_BE_ON_OR_AFTER, Expression, Format(unexpected), Format(_value)), because, becauseArgs);
        }

        return new(this);
    }

    /// <summary>Asserts that the value is not on or before <paramref name="unexpected"/>.</summary>
    /// <param name="unexpected">The value the subject must strictly follow.</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="AssertionFailedException">The value is on or before <paramref name="unexpected"/>.</exception>
    public AndConstraint<DateOnlyAssertions> NotBeOnOrBefore(DateOnly unexpected, string? because = null, params object?[] becauseArgs) {
        if(_value.CompareTo(unexpected) <= 0) {
            Fail(Strings.Format(StringKeys.DATE_NOT_BE_ON_OR_BEFORE, Expression, Format(unexpected), Format(_value)), because, becauseArgs);
        }

        return new(this);
    }

    /// <summary>Asserts that the year component does not equal <paramref name="unexpected"/>.</summary>
    /// <param name="unexpected">The year the subject must not have.</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="AssertionFailedException">The year component matches.</exception>
    public AndConstraint<DateOnlyAssertions> NotHaveYear(int unexpected, string? because = null, params object?[] becauseArgs) {
        if(_value.Year == unexpected) {
            Fail(Strings.Format(StringKeys.DATE_NOT_HAVE_YEAR, Expression, AssertionScope.FormatInvariant(unexpected), AssertionScope.FormatInvariant(_value.Year)), because, becauseArgs);
        }

        return new(this);
    }

    /// <summary>Asserts that the month component does not equal <paramref name="unexpected"/>.</summary>
    /// <param name="unexpected">The month the subject must not have.</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="AssertionFailedException">The month component matches.</exception>
    public AndConstraint<DateOnlyAssertions> NotHaveMonth(int unexpected, string? because = null, params object?[] becauseArgs) {
        if(_value.Month == unexpected) {
            Fail(Strings.Format(StringKeys.DATE_NOT_HAVE_MONTH, Expression, AssertionScope.FormatInvariant(unexpected), AssertionScope.FormatInvariant(_value.Month)), because, becauseArgs);
        }

        return new(this);
    }

    /// <summary>Asserts that the day component does not equal <paramref name="unexpected"/>.</summary>
    /// <param name="unexpected">The day of month the subject must not have.</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="AssertionFailedException">The day component matches.</exception>
    public AndConstraint<DateOnlyAssertions> NotHaveDay(int unexpected, string? because = null, params object?[] becauseArgs) {
        if(_value.Day == unexpected) {
            Fail(Strings.Format(StringKeys.DATE_NOT_HAVE_DAY, Expression, AssertionScope.FormatInvariant(unexpected), AssertionScope.FormatInvariant(_value.Day)), because, becauseArgs);
        }

        return new(this);
    }
}
