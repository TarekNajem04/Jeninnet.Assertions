//
// Copyright (c) Jeninnet.
// Part of the Jeninnet Platform.
// Repository: https://github.com/TarekNajem04/Jeninnet.Assertions/
// Licensed under the MIT License.
//
namespace Jeninnet.Assertions.IO;

/// <summary>Provides assertion methods for verifying <see cref="FileInfo"/> metadata.</summary>
/// <param name="value">The file to assert on.</param>
/// <param name="expression">The caller expression naming the subject under test.</param>
public sealed class FileInfoAssertions(FileInfo? value, string? expression = null)
    : FileSystemInfoAssertions<FileInfo, FileInfoAssertions>(value, expression, "file") {
    private const string NEGATIVE_LENGTH_MESSAGE = "Length must not be negative.";

    /// <summary>Asserts that the file extension equals <paramref name="expected"/>, with or without a leading dot.</summary>
    /// <remarks>Comparison follows path rules: case-insensitive on Windows, ordinal elsewhere.</remarks>
    /// <param name="expected">The expected extension, for example <c>.txt</c> or <c>txt</c>; an empty string expects no extension.</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="expected"/> is <see langword="null"/>.</exception>
    /// <exception cref="AssertionFailedException">The file is missing or has another extension.</exception>
    public AndConstraint<FileInfoAssertions> HaveExtension(string expected, string? because = null, params object?[] becauseArgs) {
        if(expected is null) {
            throw new ArgumentNullException(nameof(expected));
        }

        if(!EnsureExists(because, becauseArgs)) {
            return new(Self);
        }

        var normalized = expected.Length == 0 || expected[0] == '.' ? expected : "." + expected;
        if(!string.Equals(Subject!.Extension, normalized, PathComparison)) {
            Fail(Strings.Format(StringKeys.FILE_HAVE_EXTENSION, Expression, normalized, Subject.Extension), because, becauseArgs);
        }

        return new(Self);
    }

    /// <summary>Asserts that the file lives in the normalized directory <paramref name="expected"/>.</summary>
    /// <param name="expected">The expected directory path.</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="expected"/> is <see langword="null"/>.</exception>
    /// <exception cref="AssertionFailedException">The file is missing or lives in another directory.</exception>
    public AndConstraint<FileInfoAssertions> HaveDirectory(string expected, string? because = null, params object?[] becauseArgs) {
        if(expected is null) {
            throw new ArgumentNullException(nameof(expected));
        }

        if(!EnsureExists(because, becauseArgs)) {
            return new(Self);
        }

        var actual = Subject!.DirectoryName;
        if(actual is null || !string.Equals(NormalizePath(actual), NormalizePath(expected), PathComparison)) {
            Fail(Strings.Format(StringKeys.FILE_HAVE_DIRECTORY, Expression, NormalizePath(expected), actual ?? "<null>"), because, becauseArgs);
        }

        return new(Self);
    }

    /// <summary>Asserts that the file length equals <paramref name="expected"/> bytes.</summary>
    /// <param name="expected">The expected length in bytes.</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="expected"/> is negative.</exception>
    /// <exception cref="AssertionFailedException">The file is missing or has another length.</exception>
    public AndConstraint<FileInfoAssertions> HaveLength(long expected, string? because = null, params object?[] becauseArgs) {
        if(expected < 0) {
            throw new ArgumentOutOfRangeException(nameof(expected), NEGATIVE_LENGTH_MESSAGE);
        }

        if(!EnsureExists(because, becauseArgs)) {
            return new(Self);
        }

        if(Subject!.Length != expected) {
            Fail(Strings.Format(StringKeys.FILE_HAVE_LENGTH, Expression, AssertionScope.FormatInvariant(expected), AssertionScope.FormatInvariant(Subject.Length)), because, becauseArgs);
        }

        return new(Self);
    }

    /// <summary>Asserts that the file length does not equal <paramref name="unexpected"/> bytes.</summary>
    /// <param name="unexpected">The length in bytes the file must not have.</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="unexpected"/> is negative.</exception>
    /// <exception cref="AssertionFailedException">The file is missing or has that length.</exception>
    public AndConstraint<FileInfoAssertions> NotHaveLength(long unexpected, string? because = null, params object?[] becauseArgs) {
        if(unexpected < 0) {
            throw new ArgumentOutOfRangeException(nameof(unexpected), NEGATIVE_LENGTH_MESSAGE);
        }

        if(!EnsureExists(because, becauseArgs)) {
            return new(Self);
        }

        if(Subject!.Length == unexpected) {
            Fail(Strings.Format(StringKeys.FILE_NOT_HAVE_LENGTH, Expression, AssertionScope.FormatInvariant(unexpected), AssertionScope.FormatInvariant(Subject.Length)), because, becauseArgs);
        }

        return new(Self);
    }

    /// <summary>Asserts that the file is longer than <paramref name="expected"/> bytes.</summary>
    /// <param name="expected">The exclusive lower bound.</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="expected"/> is negative.</exception>
    /// <exception cref="AssertionFailedException">The file is missing or too short.</exception>
    public AndConstraint<FileInfoAssertions> HaveLengthGreaterThan(long expected, string? because = null, params object?[] becauseArgs) {
        if(expected < 0) {
            throw new ArgumentOutOfRangeException(nameof(expected), NEGATIVE_LENGTH_MESSAGE);
        }

        if(!EnsureExists(because, becauseArgs)) {
            return new(Self);
        }

        if(Subject!.Length <= expected) {
            Fail(Strings.Format(StringKeys.FILE_HAVE_LENGTH_GREATER_THAN, Expression, AssertionScope.FormatInvariant(expected), AssertionScope.FormatInvariant(Subject.Length)), because, becauseArgs);
        }

        return new(Self);
    }

    /// <summary>Asserts that the file is shorter than <paramref name="expected"/> bytes.</summary>
    /// <param name="expected">The exclusive upper bound.</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="expected"/> is negative.</exception>
    /// <exception cref="AssertionFailedException">The file is missing or too long.</exception>
    public AndConstraint<FileInfoAssertions> HaveLengthLessThan(long expected, string? because = null, params object?[] becauseArgs) {
        if(expected < 0) {
            throw new ArgumentOutOfRangeException(nameof(expected), NEGATIVE_LENGTH_MESSAGE);
        }

        if(!EnsureExists(because, becauseArgs)) {
            return new(Self);
        }

        if(Subject!.Length >= expected) {
            Fail(Strings.Format(StringKeys.FILE_HAVE_LENGTH_LESS_THAN, Expression, AssertionScope.FormatInvariant(expected), AssertionScope.FormatInvariant(Subject.Length)), because, becauseArgs);
        }

        return new(Self);
    }

    /// <summary>Asserts that the file is empty (zero bytes).</summary>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="AssertionFailedException">The file is missing or non-empty.</exception>
    public AndConstraint<FileInfoAssertions> BeEmpty(string? because = null, params object?[] becauseArgs) {
        if(!EnsureExists(because, becauseArgs)) {
            return new(Self);
        }

        if(Subject!.Length != 0) {
            Fail(Strings.Format(StringKeys.FILE_BE_EMPTY, Expression, AssertionScope.FormatInvariant(Subject.Length)), because, becauseArgs);
        }

        return new(Self);
    }

    /// <summary>Asserts that the file is not empty.</summary>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="AssertionFailedException">The file is missing or empty.</exception>
    public AndConstraint<FileInfoAssertions> NotBeEmpty(string? because = null, params object?[] becauseArgs) {
        if(!EnsureExists(because, becauseArgs)) {
            return new(Self);
        }

        if(Subject!.Length == 0) {
            Fail(Strings.Format(StringKeys.FILE_NOT_BE_EMPTY, Expression), because, becauseArgs);
        }

        return new(Self);
    }

    /// <summary>Asserts that the file content is exactly <paramref name="expected"/> when read as UTF-8 text.</summary>
    /// <param name="expected">The expected full file content (ordinal comparison).</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="expected"/> is <see langword="null"/>.</exception>
    /// <exception cref="AssertionFailedException">The file is missing, cannot be read, or has different content.</exception>
    public AndConstraint<FileInfoAssertions> HaveContent(string expected, string? because = null, params object?[] becauseArgs) {
        if(expected is null) {
            throw new ArgumentNullException(nameof(expected));
        }

        if(!TryReadContent(out var actual, because, becauseArgs)) {
            return new(Self);
        }

        if(!string.Equals(actual, expected, StringComparison.Ordinal)) {
            // Format values through the formatter so large/multiline content stays bounded and deterministic.
            Fail(Strings.Format(StringKeys.FILE_HAVE_CONTENT, Expression, Subject!.FullName, FormatValue(expected), FormatValue(actual)), because, becauseArgs);
        }

        return new(Self);
    }

    /// <summary>Asserts that the file content is not exactly <paramref name="unexpected"/> when read as UTF-8 text.</summary>
    /// <param name="unexpected">The content the file must not have (ordinal comparison).</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="unexpected"/> is <see langword="null"/>.</exception>
    /// <exception cref="AssertionFailedException">The file is missing, cannot be read, or has that content.</exception>
    public AndConstraint<FileInfoAssertions> NotHaveContent(string unexpected, string? because = null, params object?[] becauseArgs) {
        if(unexpected is null) {
            throw new ArgumentNullException(nameof(unexpected));
        }

        if(!TryReadContent(out var actual, because, becauseArgs)) {
            return new(Self);
        }

        if(string.Equals(actual, unexpected, StringComparison.Ordinal)) {
            Fail(Strings.Format(StringKeys.FILE_NOT_HAVE_CONTENT, Expression, Subject!.FullName, FormatValue(unexpected)), because, becauseArgs);
        }

        return new(Self);
    }

    /// <summary>Asserts that the file content contains <paramref name="expected"/> when read as UTF-8 text.</summary>
    /// <param name="expected">The required substring (ordinal comparison).</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="expected"/> is <see langword="null"/>.</exception>
    /// <exception cref="AssertionFailedException">The file is missing, cannot be read, or does not contain the text.</exception>
    public AndConstraint<FileInfoAssertions> ContainText(string expected, string? because = null, params object?[] becauseArgs) {
        if(expected is null) {
            throw new ArgumentNullException(nameof(expected));
        }

        if(!TryReadContent(out var actual, because, becauseArgs)) {
            return new(Self);
        }

        if(actual.IndexOf(expected, StringComparison.Ordinal) < 0) {
            Fail(Strings.Format(StringKeys.FILE_CONTAIN_TEXT, Expression, Subject!.FullName, FormatValue(expected), FormatValue(actual)), because, becauseArgs);
        }

        return new(Self);
    }

    /// <summary>Asserts that the file content does not contain <paramref name="unexpected"/> when read as UTF-8 text.</summary>
    /// <param name="unexpected">The forbidden substring (ordinal comparison).</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="unexpected"/> is <see langword="null"/>.</exception>
    /// <exception cref="AssertionFailedException">The file is missing, cannot be read, or contains the text.</exception>
    public AndConstraint<FileInfoAssertions> NotContainText(string unexpected, string? because = null, params object?[] becauseArgs) {
        if(unexpected is null) {
            throw new ArgumentNullException(nameof(unexpected));
        }

        if(!TryReadContent(out var actual, because, becauseArgs)) {
            return new(Self);
        }

        if(actual.IndexOf(unexpected, StringComparison.Ordinal) >= 0) {
            Fail(Strings.Format(StringKeys.FILE_NOT_CONTAIN_TEXT, Expression, Subject!.FullName, FormatValue(unexpected), FormatValue(actual)), because, becauseArgs);
        }

        return new(Self);
    }

    /// <summary>Asserts that the file has the same binary content as <paramref name="expected"/>.</summary>
    /// <param name="expected">The file whose content must match.</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="expected"/> is <see langword="null"/>.</exception>
    /// <exception cref="AssertionFailedException">Either file is missing, cannot be read, or contents differ.</exception>
    public AndConstraint<FileInfoAssertions> HaveSameContentAs(FileInfo expected, string? because = null, params object?[] becauseArgs) {
        if(expected is null) {
            throw new ArgumentNullException(nameof(expected));
        }

        if(!TryCompareContent(expected, out var same, because, becauseArgs)) {
            return new(Self);
        }

        if(!same) {
            Fail(Strings.Format(StringKeys.FILE_HAVE_SAME_CONTENT, Expression, Subject!.FullName, expected.FullName), because, becauseArgs);
        }

        return new(Self);
    }

    /// <summary>Asserts that the file does not have the same binary content as <paramref name="unexpected"/>.</summary>
    /// <param name="unexpected">The file whose content must not match.</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns>An <see cref="AndConstraint{TParent}"/> for chaining further assertions.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="unexpected"/> is <see langword="null"/>.</exception>
    /// <exception cref="AssertionFailedException">Either file is missing, cannot be read, or contents are identical.</exception>
    public AndConstraint<FileInfoAssertions> NotHaveSameContentAs(FileInfo unexpected, string? because = null, params object?[] becauseArgs) {
        if(unexpected is null) {
            throw new ArgumentNullException(nameof(unexpected));
        }

        if(!TryCompareContent(unexpected, out var same, because, becauseArgs)) {
            return new(Self);
        }

        if(same) {
            Fail(Strings.Format(StringKeys.FILE_NOT_HAVE_SAME_CONTENT, Expression, Subject!.FullName, unexpected.FullName), because, becauseArgs);
        }

        return new(Self);
    }

    /// <summary>Reads the file content as UTF-8 text, reporting a clear failure when the file cannot be read.</summary>
    /// <param name="content">The file content when reading succeeds.</param>
    /// <param name="because">The reason for the assertion, appended to the failure message.</param>
    /// <param name="becauseArgs">Optional arguments used to format <paramref name="because"/>.</param>
    /// <returns><see langword="true"/> when the content was read.</returns>
    private bool TryReadContent(out string content, string? because, object?[] becauseArgs) {
        content = string.Empty;
        if(!EnsureExists(because, becauseArgs)) {
            return false;
        }

        try {
            // UTF-8 is explicit so content assertions are deterministic across machines/locales.
            content = File.ReadAllText(Subject!.FullName, Encoding.UTF8);
            return true;
        }
        catch(IOException ex) {
            Fail(Strings.Format(StringKeys.FILE_READ_CONTENT, Expression, Subject!.FullName, ex.GetType().Name), because, becauseArgs);
            return false;
        }
        catch(UnauthorizedAccessException ex) {
            Fail(Strings.Format(StringKeys.FILE_READ_CONTENT, Expression, Subject!.FullName, ex.GetType().Name), because, becauseArgs);
            return false;
        }
    }

    /// <summary>Compares this file's binary content with another file, reporting clear failures for missing/unreadable files.</summary>
    private bool TryCompareContent(FileInfo other, out bool same, string? because, object?[] becauseArgs) {
        same = false;
        if(!EnsureExists(because, becauseArgs)) {
            return false;
        }

        other.Refresh();
        if(!other.Exists) {
            Fail(Strings.Format(StringKeys.FILE_EXIST, other.Name, "it was not found"), because, becauseArgs);
            return false;
        }

        try {
            using var actualStream = new FileStream(Subject!.FullName, FileMode.Open, FileAccess.Read, FileShare.Read);
            using var expectedStream = new FileStream(other.FullName, FileMode.Open, FileAccess.Read, FileShare.Read);

            if(actualStream.Length != expectedStream.Length) {
                return true;
            }

            var actualBuffer = new byte[4096];
            var expectedBuffer = new byte[4096];
            while(true) {
                var actualRead = ReadFully(actualStream, actualBuffer);
                var expectedRead = ReadFully(expectedStream, expectedBuffer);
                if(actualRead != expectedRead || !actualBuffer.AsSpan(0, actualRead).SequenceEqual(expectedBuffer.AsSpan(0, expectedRead))) {
                    return true;
                }

                if(actualRead == 0) {
                    same = true;
                    return true;
                }
            }
        }
        catch(IOException ex) {
            Fail(Strings.Format(StringKeys.FILE_READ_CONTENT, Expression, Subject!.FullName, ex.GetType().Name), because, becauseArgs);
            return false;
        }
        catch(UnauthorizedAccessException ex) {
            Fail(Strings.Format(StringKeys.FILE_READ_CONTENT, Expression, Subject!.FullName, ex.GetType().Name), because, becauseArgs);
            return false;
        }
    }

    private static int ReadFully(Stream stream, byte[] buffer) {
        var total = 0;
        while(total < buffer.Length) {
            var read = stream.Read(buffer, total, buffer.Length - total);
            if(read == 0) {
                break;
            }

            total += read;
        }

        return total;
    }
}
