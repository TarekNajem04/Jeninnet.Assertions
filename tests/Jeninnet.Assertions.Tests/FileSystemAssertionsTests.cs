//
// Copyright (c) Jeninnet.
// Part of the Jeninnet Platform.
// Repository: https://github.com/TarekNajem04/Jeninnet.Assertions/
// Licensed under the MIT License.
//
namespace Jeninnet.Assertions.Tests;

[TestClass]
public class FileSystemAssertionsTests {
    [TestMethod]
    public void File_ExistAndMetadata() {
        using var environment = new TestEnvironment();
        var path = environment.CreateFile("a.txt", "abc");
        var file = new FileInfo(path);

        file.Should().Exist()
            .And.HaveName("a.txt")
            .And.HaveExtension(".txt")
            .And.HaveExtension("txt")
            .And.HaveFullName(path)
            .And.HaveDirectory(environment.Root)
            .And.HaveLength(3)
            .And.HaveLengthGreaterThan(2)
            .And.HaveLengthLessThan(4)
            .And.NotHaveLength(4)
            .And.NotBeEmpty();

        var missing = new FileInfo(environment.Abs("missing.txt"));
        missing.Should().NotExist();

        var ex = Assert.ThrowsExactly<AssertionFailedException>(() => missing.Should().Exist());
        Assert.AreEqual("Expected missing to exist, but it was not found.", ex.Message);
    }

    [TestMethod]
    public void File_EmptyAndLengthFailures() {
        using var environment = new TestEnvironment();
        var empty = new FileInfo(environment.CreateFile("empty.txt"));
        empty.Should().BeEmpty().And.HaveLength(0);

        var ex = Assert.ThrowsExactly<AssertionFailedException>(() => empty.Should().NotBeEmpty());
        Assert.AreEqual("Expected empty not to be empty, but it was.", ex.Message);

        var file = new FileInfo(environment.CreateFile("data.txt", "abc"));
        var length = Assert.ThrowsExactly<AssertionFailedException>(() => file.Should().HaveLength(5));
        Assert.AreEqual("Expected file to have length 5, but found 3.", length.Message);

        var greater = Assert.ThrowsExactly<AssertionFailedException>(() => file.Should().HaveLengthGreaterThan(3));
        Assert.AreEqual("Expected file to have length greater than 3, but found 3.", greater.Message);

        var less = Assert.ThrowsExactly<AssertionFailedException>(() => file.Should().HaveLengthLessThan(3));
        Assert.AreEqual("Expected file to have length less than 3, but found 3.", less.Message);

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => file.Should().HaveLength(-1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => file.Should().NotHaveLength(-1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => file.Should().HaveLengthGreaterThan(-1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => file.Should().HaveLengthLessThan(-1));
    }

    [TestMethod]
    public void File_MissingMetadataFailsWithExistenceMessage() {
        using var environment = new TestEnvironment();
        var missing = new FileInfo(environment.Abs("missing.txt"));

        var name = Assert.ThrowsExactly<AssertionFailedException>(() => missing.Should().HaveName("missing.txt"));
        Assert.AreEqual("Expected missing to exist, but it was not found.", name.Message);

        var length = Assert.ThrowsExactly<AssertionFailedException>(() => missing.Should().HaveLength(1));
        Assert.AreEqual("Expected missing to exist, but it was not found.", length.Message);
    }

    [TestMethod]
    [OSCondition(OperatingSystems.Windows)]
    public void File_Attributes() {
        using var environment = new TestEnvironment();
        var path = environment.CreateFile("attributes.txt", "x");
        var file = new FileInfo(path);
        file.Should().NotBeReadOnly().And.NotBeHidden();

        var plain = new FileInfo(environment.CreateFile("plain.txt", "x"));
        var readOnlyFailure = Assert.ThrowsExactly<AssertionFailedException>(() => plain.Should().BeReadOnly());
        Assert.AreEqual("Expected plain to be read-only, but it was not.", readOnlyFailure.Message);

        var hiddenFailure = Assert.ThrowsExactly<AssertionFailedException>(() => plain.Should().BeHidden());
        Assert.AreEqual("Expected plain to be hidden, but it was not.", hiddenFailure.Message);

        var attributeFailure = Assert.ThrowsExactly<AssertionFailedException>(() => plain.Should().HaveAttribute(FileAttributes.System));
        Assert.Contains("Expected plain to have attribute System, but found", attributeFailure.Message);

        File.SetAttributes(path, File.GetAttributes(path) | FileAttributes.ReadOnly | FileAttributes.Hidden);
        file.Refresh();
        try {
            file.Should().BeReadOnly().And.BeHidden()
                .And.HaveAttribute(FileAttributes.ReadOnly | FileAttributes.Hidden)
                .And.NotHaveAttribute(FileAttributes.System);

            var readOnly = Assert.ThrowsExactly<AssertionFailedException>(() => file.Should().NotBeReadOnly());
            Assert.AreEqual("Expected file not to be read-only, but it was.", readOnly.Message);

            var hidden = Assert.ThrowsExactly<AssertionFailedException>(() => file.Should().NotBeHidden());
            Assert.AreEqual("Expected file not to be hidden, but it was.", hidden.Message);

            var present = Assert.ThrowsExactly<AssertionFailedException>(() => file.Should().NotHaveAttribute(FileAttributes.ReadOnly));
            Assert.AreEqual("Expected file not to have attribute ReadOnly, but it was present.", present.Message);
        }
        finally {
            File.SetAttributes(path, FileAttributes.Normal);
        }
    }

    [TestMethod]
    public void File_TimesUseTolerance() {
        using var environment = new TestEnvironment();
        var file = new FileInfo(environment.CreateFile("time.txt", "x"));
        var creation = file.CreationTimeUtc;
        var lastWrite = file.LastWriteTimeUtc;

        file.Should().HaveCreationTime(creation, TimeSpan.FromSeconds(2))
            .And.HaveLastWriteTime(lastWrite, TimeSpan.FromSeconds(2));

        var creationFailure = Assert.ThrowsExactly<AssertionFailedException>(
            () => file.Should().HaveCreationTime(creation.AddDays(-1), TimeSpan.FromSeconds(1)));
        Assert.Contains("creation time within", creationFailure.Message);

        var writeFailure = Assert.ThrowsExactly<AssertionFailedException>(
            () => file.Should().HaveLastWriteTime(lastWrite.AddDays(-1), TimeSpan.FromSeconds(1)));
        Assert.Contains("last write time within", writeFailure.Message);

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => file.Should().HaveCreationTime(creation, TimeSpan.FromSeconds(-1)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => file.Should().HaveLastWriteTime(lastWrite, TimeSpan.FromSeconds(-1)));
    }

    [TestMethod]
    public void Directory_ContentsAndCounts() {
        using var environment = new TestEnvironment();
        var root = new DirectoryInfo(environment.CreateDirectory("root"));
        var child = new DirectoryInfo(environment.CreateDirectory("root/child"));
        environment.CreateFile("root/a.txt", "a");
        environment.CreateFile("root/b.txt", "bb");

        root.Should().Exist()
            .And.HaveName("root")
            .And.BeParentOf(child)
            .And.BeParentOf(new FileInfo(environment.Abs("root/a.txt")))
            .And.ContainFile("a.txt")
            .And.ContainDirectory("child")
            .And.HaveFileCount(2)
            .And.HaveDirectoryCount(1)
            .And.NotBeEmpty();

        child.Should().BeEmpty();

        var empty = Assert.ThrowsExactly<AssertionFailedException>(() => root.Should().BeEmpty());
        Assert.AreEqual("Expected root to be empty, but found 3 item(s).", empty.Message);

        var fileCount = Assert.ThrowsExactly<AssertionFailedException>(() => root.Should().HaveFileCount(3));
        Assert.AreEqual("Expected root to contain 3 file(s), but found 2.", fileCount.Message);

        var directoryCount = Assert.ThrowsExactly<AssertionFailedException>(() => root.Should().HaveDirectoryCount(0));
        Assert.AreEqual("Expected root to contain 0 directory(ies), but found 1.", directoryCount.Message);

        var missingFile = Assert.ThrowsExactly<AssertionFailedException>(() => root.Should().ContainFile("missing.txt"));
        Assert.AreEqual("Expected root to contain file 'missing.txt', but it was not found.", missingFile.Message);

        var missingDirectory = Assert.ThrowsExactly<AssertionFailedException>(() => root.Should().ContainDirectory("missing"));
        Assert.AreEqual("Expected root to contain directory 'missing', but it was not found.", missingDirectory.Message);
    }

    [TestMethod]
    public void Directory_ParentBoundariesAndNulls() {
        using var environment = new TestEnvironment();
        var root = new DirectoryInfo(environment.CreateDirectory("root"));
        var sibling = new DirectoryInfo(environment.CreateDirectory("root-other"));

        var siblingEx = Assert.ThrowsExactly<AssertionFailedException>(() => root.Should().BeParentOf(sibling));
        Assert.Contains("to be a parent directory of", siblingEx.Message);

        var sameEx = Assert.ThrowsExactly<AssertionFailedException>(() => root.Should().BeParentOf(root));
        Assert.Contains("to be a parent directory of", sameEx.Message);

        FileInfo? missingFile = null;
        missingFile.Should().NotExist();
        var fileEx = Assert.ThrowsExactly<AssertionFailedException>(() => missingFile.Should().Exist());
        Assert.AreEqual("Expected missingFile to exist, but it was null.", fileEx.Message);

        DirectoryInfo? missingDirectory = null;
        missingDirectory.Should().NotExist();
        var directoryEx = Assert.ThrowsExactly<AssertionFailedException>(() => missingDirectory.Should().Exist());
        Assert.AreEqual("Expected missingDirectory to exist, but it was null.", directoryEx.Message);

        var absentDirectory = new DirectoryInfo(environment.Abs("absent"));
        var contentsEx = Assert.ThrowsExactly<AssertionFailedException>(() => absentDirectory.Should().BeEmpty());
        Assert.AreEqual("Expected absentDirectory to exist, but it was not found.", contentsEx.Message);

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => root.Should().HaveFileCount(-1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => root.Should().HaveDirectoryCount(-1));
        Assert.ThrowsExactly<ArgumentNullException>(() => root.Should().BeParentOf(null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => root.Should().ContainFile(null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => root.Should().ContainDirectory(null!));
    }

    [TestMethod]
    public void File_NullArgumentsAndMismatchMessages() {
        using var environment = new TestEnvironment();
        var file = new FileInfo(environment.CreateFile("actual.txt", "abc"));

        Assert.ThrowsExactly<ArgumentNullException>(() => file.Should().HaveName(null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => file.Should().HaveFullName(null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => file.Should().HaveExtension(null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => file.Should().HaveDirectory(null!));

        var name = Assert.ThrowsExactly<AssertionFailedException>(() => file.Should().HaveName("other.txt"));
        Assert.AreEqual("Expected file to have name 'other.txt', but found 'actual.txt'.", name.Message);

        var otherFullPath = environment.Abs("other.txt");
        var fullName = Assert.ThrowsExactly<AssertionFailedException>(() => file.Should().HaveFullName(otherFullPath));
        Assert.AreEqual($"Expected file to have full name '{otherFullPath}', but found '{file.FullName}'.", fullName.Message);

        var extension = Assert.ThrowsExactly<AssertionFailedException>(() => file.Should().HaveExtension(".md"));
        Assert.AreEqual("Expected file to have extension '.md', but found '.txt'.", extension.Message);

        var otherDirectory = environment.CreateDirectory("other");
        var directory = Assert.ThrowsExactly<AssertionFailedException>(() => file.Should().HaveDirectory(otherDirectory));
        Assert.AreEqual($"Expected file to be in directory '{otherDirectory}', but found '{file.DirectoryName}'.", directory.Message);
    }

    [TestMethod]
    public void File_MissingMetadata_ContinuesInsideAssertionScope() {
        using var environment = new TestEnvironment();
        var missing = new FileInfo(environment.Abs("missing.txt"));

        using var scope = new AssertionScope();
        missing.Should().HaveName("x");
        missing.Should().HaveFullName(environment.Abs("x"));
        missing.Should().HaveExtension(".txt");
        missing.Should().HaveDirectory(environment.Root);
        missing.Should().HaveLength(1);
        missing.Should().NotHaveLength(1);
        missing.Should().HaveLengthGreaterThan(0);
        missing.Should().HaveLengthLessThan(1);
        missing.Should().BeEmpty();
        missing.Should().NotBeEmpty();
        missing.Should().BeReadOnly();
        missing.Should().NotBeReadOnly();
        missing.Should().BeHidden();
        missing.Should().NotBeHidden();
        missing.Should().HaveAttribute(FileAttributes.ReadOnly);
        missing.Should().NotHaveAttribute(FileAttributes.ReadOnly);
        var fixedTime = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        missing.Should().HaveCreationTime(fixedTime, TimeSpan.Zero);
        missing.Should().HaveLastWriteTime(fixedTime, TimeSpan.Zero);
        missing.Should().BeParentOf(new FileInfo(environment.Abs("child.txt")));

        var failures = scope.Discard();
        Assert.IsGreaterThanOrEqualTo(19, failures.Length);
        Assert.Contains("Expected missing to exist, but it was not found.", failures[0]);
    }

    [TestMethod]
    public void File_ExistingSubjectAndFailureMessages() {
        using var environment = new TestEnvironment();
        var file = new FileInfo(environment.CreateFile("data.txt", "abc"));

        var notExist = Assert.ThrowsExactly<AssertionFailedException>(() => file.Should().NotExist());
        Assert.AreEqual("Expected file not to exist, but it was found.", notExist.Message);

        var sameLength = Assert.ThrowsExactly<AssertionFailedException>(() => file.Should().NotHaveLength(3));
        Assert.AreEqual("Expected file not to have length 3, but found 3.", sameLength.Message);

        var notEmpty = Assert.ThrowsExactly<AssertionFailedException>(() => file.Should().BeEmpty());
        Assert.AreEqual("Expected file to be empty, but found 3 byte(s).", notEmpty.Message);
    }

    [TestMethod]
    public void Directory_RootBoundaryPaths() {
        using var environment = new TestEnvironment();
        var root = new DirectoryInfo(environment.Root);
        var child = new FileInfo(environment.CreateFile("child.txt", "x"));

        root.Should().BeParentOf(child);
    }

    [TestMethod]
    public void Directory_NotContainFile_And_NotContainDirectory() {
        using var environment = new TestEnvironment();
        environment.CreateFile("keep.txt", "x");
        Directory.CreateDirectory(Path.Combine(environment.Root, "keep.dir"));
        var directory = new DirectoryInfo(environment.Root);

        directory.Should().NotContainFile("missing.txt").And.NotContainDirectory("missing.dir");

        var fileEx = Assert.ThrowsExactly<AssertionFailedException>(() => directory.Should().NotContainFile("keep.txt"));
        Assert.Contains("not to contain file", fileEx.Message);
        Assert.Contains("keep.txt", fileEx.Message);
        Assert.Contains(directory.FullName, fileEx.Message);

        var dirEx = Assert.ThrowsExactly<AssertionFailedException>(() => directory.Should().NotContainDirectory("keep.dir"));
        Assert.Contains("not to contain directory", dirEx.Message);
        Assert.Contains("keep.dir", dirEx.Message);
    }

    [TestMethod]
    public void Directory_NotContain_Guards_And_MissingDirectory() {
        using var environment = new TestEnvironment();
        var directory = new DirectoryInfo(environment.Root);

        Assert.ThrowsExactly<ArgumentNullException>(() => directory.Should().NotContainFile(null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => directory.Should().NotContainDirectory(null!));

        var missing = new DirectoryInfo(environment.Abs("missing-dir"));
        var ex = Assert.ThrowsExactly<AssertionFailedException>(() => missing.Should().NotContainFile("a.txt", "cleanup {0}", "temp"));
        Assert.Contains("to exist, but it was not found", ex.Message);
        Assert.Contains("because cleanup temp", ex.Message);
    }

    [TestMethod]
    public void File_Content_ExactMatch() {
        using var environment = new TestEnvironment();
        var file = new FileInfo(environment.CreateFile("note.txt", "hello"));

        file.Should().HaveContent("hello").And.NotBeEmpty();

        var ex = Assert.ThrowsExactly<AssertionFailedException>(() => file.Should().HaveContent("bye"));
        Assert.Contains("to have UTF-8 content", ex.Message);
        Assert.Contains(file.FullName, ex.Message);
        Assert.Contains("hello", ex.Message);
        Assert.Contains("bye", ex.Message);
    }

    [TestMethod]
    public void File_Content_NotHaveContent() {
        using var environment = new TestEnvironment();
        var file = new FileInfo(environment.CreateFile("note.txt", "hello"));

        file.Should().NotHaveContent("bye");

        var ex = Assert.ThrowsExactly<AssertionFailedException>(() => file.Should().NotHaveContent("hello"));
        Assert.Contains("not to have UTF-8 content", ex.Message);
        Assert.Contains(file.FullName, ex.Message);
    }

    [TestMethod]
    public void File_Content_ContainText() {
        using var environment = new TestEnvironment();
        var file = new FileInfo(environment.CreateFile("log.txt", "line1\nline2\nCafé ✓"));

        file.Should().ContainText("line2").And.ContainText("Café ✓");

        var ex = Assert.ThrowsExactly<AssertionFailedException>(() => file.Should().ContainText("missing"));
        Assert.Contains("to contain UTF-8 text", ex.Message);
        Assert.Contains(file.FullName, ex.Message);
        Assert.Contains("missing", ex.Message);
    }

    [TestMethod]
    public void File_Content_NotContainText() {
        using var environment = new TestEnvironment();
        var file = new FileInfo(environment.CreateFile("log.txt", "line1\nline2"));

        file.Should().NotContainText("ERROR");

        var ex = Assert.ThrowsExactly<AssertionFailedException>(() => file.Should().NotContainText("line2"));
        Assert.Contains("not to contain UTF-8 text", ex.Message);
        Assert.Contains(file.FullName, ex.Message);
    }

    [TestMethod]
    public void File_Content_EmptyFile_And_MissingFile() {
        using var environment = new TestEnvironment();
        var empty = new FileInfo(environment.CreateFile("empty.txt"));
        empty.Should().HaveContent(string.Empty).And.NotContainText("x");

        var missing = new FileInfo(environment.Abs("missing.txt"));
        var ex = Assert.ThrowsExactly<AssertionFailedException>(() => missing.Should().HaveContent("x"));
        Assert.AreEqual("Expected missing to exist, but it was not found.", ex.Message);

        using var scope = new AssertionScope();
        missing.Should().NotHaveContent("x");
        missing.Should().ContainText("x");
        missing.Should().NotContainText("x");
        var failures = scope.Discard();
        Assert.HasCount(3, failures);
        foreach(var failure in failures) {
            failure.Should().Contain("to exist, but it was not found.");
        }
    }

    [TestMethod]
    public void File_SameContent_PassAndFail() {
        using var environment = new TestEnvironment();
        var a = new FileInfo(environment.CreateFile("a.bin", "same"));
        var b = new FileInfo(environment.CreateFile("b.bin", "same"));
        var c = new FileInfo(environment.CreateFile("c.bin", "diff"));

        a.Should().HaveSameContentAs(b);
        a.Should().NotHaveSameContentAs(c);

        var ex = Assert.ThrowsExactly<AssertionFailedException>(() => a.Should().HaveSameContentAs(c));
        Assert.Contains("to have the same content as", ex.Message);
        Assert.Contains(a.FullName, ex.Message);

        var ex2 = Assert.ThrowsExactly<AssertionFailedException>(() => a.Should().NotHaveSameContentAs(b));
        Assert.Contains("not to have the same content as", ex2.Message);
    }

    [TestMethod]
    public void File_SameContent_Guards() {
        using var environment = new TestEnvironment();
        var a = new FileInfo(environment.CreateFile("a.bin", "x"));
        var missing = new FileInfo(environment.Abs("missing.bin"));

        Assert.ThrowsExactly<ArgumentNullException>(() => a.Should().HaveSameContentAs(null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => a.Should().NotHaveSameContentAs(null!));

        var ex = Assert.ThrowsExactly<AssertionFailedException>(() => a.Should().HaveSameContentAs(missing));
        Assert.Contains("to exist, but it was not found.", ex.Message);
    }

    [TestMethod]
    public void File_Content_GuardsAndBecause() {
        using var environment = new TestEnvironment();
        var file = new FileInfo(environment.CreateFile("note.txt", "hello"));

        Assert.ThrowsExactly<ArgumentNullException>(() => file.Should().HaveContent(null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => file.Should().NotHaveContent(null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => file.Should().ContainText(null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => file.Should().NotContainText(null!));

        var ex = Assert.ThrowsExactly<AssertionFailedException>(() => file.Should().HaveContent("bye", "export {0}", "v1"));
        Assert.Contains("because export v1", ex.Message);
    }
}
