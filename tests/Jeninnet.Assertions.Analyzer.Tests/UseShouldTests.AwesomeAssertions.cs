//
// Copyright (c) Jeninnet.
// Part of the Jeninnet Platform.
// Repository: https://github.com/TarekNajem04/Jeninnet.Assertions/
// Licensed under the MIT License.
//
namespace Jeninnet.Assertions.Analyzer.Tests;

public partial class UseShouldTests {
    private const string AWESOME_ASSERTIONS_STUB = """
        namespace AwesomeAssertions {
            public class AndConstraint<T> {
                public AndConstraint<T> And => this;
                public AndConstraint<T> Be(T expected, string because = "") => this;
                public AndConstraint<T> Be(T expected, System.Collections.Generic.IEqualityComparer<T> comparer) => this;
                public AndConstraint<T> NotBe(T expected, string because = "") => this;
                public AndConstraint<T> BeTrue(string because = "") => this;
                public AndConstraint<T> BeFalse(string because = "") => this;
                public AndConstraint<T> BeNull(string because = "") => this;
                public AndConstraint<T> NotBeNull(string because = "") => this;
                public AndConstraint<T> Contain(T expected, string because = "") => this;
                public AndConstraint<T> NotContain(T expected, string because = "") => this;
                public AndConstraint<T> BeEmpty(string because = "") => this;
                public AndConstraint<T> NotBeEmpty(string because = "") => this;
                public AndConstraint<T> HaveCount(int expected, string because = "") => this;
                public AndConstraint<T> BeGreaterThan(T expected, string because = "") => this;
                public AndConstraint<T> BeApproximately(T expected, T precision) => this;
                public AndConstraint<T> Throw<TException>(string because = "") where TException : System.Exception => this;
                public AndConstraint<T> ThrowExactly<TException>(string because = "") where TException : System.Exception => this;
            }

            public static class AssertionExtensions {
                public static AndConstraint<T> Should<T>(this T value) => new();
            }
        }
        """;

    [TestMethod]
    public async Task AwesomeAssertions_Be_ConvertsToBe() {
        const string source = """
            using AwesomeAssertions;

            public class SampleTests {
                public void Check() {
                    int actual = 1;
                    {|#0:actual.Should().Be(1)|};
                }
            }
            """;
        const string fixedSource = """
            using Jeninnet.Assertions;

            public class SampleTests {
                public void Check() {
                    int actual = 1;
                    actual.Should().Be(1);
                }
            }
            """;
        await UseShouldVerifier.VerifyCodeFixWithReferencesAsync(source, fixedSource, "JNA2003", AWESOME_ASSERTIONS_STUB, "Be", "Be");
    }

    [TestMethod]
    public async Task AwesomeAssertions_NotBe_ConvertsToNotBe() {
        const string source = """
            using AwesomeAssertions;

            public class SampleTests {
                public void Check() {
                    int actual = 1;
                    {|#0:actual.Should().NotBe(2)|};
                }
            }
            """;
        const string fixedSource = """
            using Jeninnet.Assertions;

            public class SampleTests {
                public void Check() {
                    int actual = 1;
                    actual.Should().NotBe(2);
                }
            }
            """;
        await UseShouldVerifier.VerifyCodeFixWithReferencesAsync(source, fixedSource, "JNA2003", AWESOME_ASSERTIONS_STUB, "NotBe", "NotBe");
    }

    [TestMethod]
    public async Task AwesomeAssertions_BeTrue_ConvertsToBeTrue() {
        const string source = """
            using AwesomeAssertions;

            public class SampleTests {
                public void Check() {
                    bool actual = true;
                    {|#0:actual.Should().BeTrue()|};
                }
            }
            """;
        const string fixedSource = """
            using Jeninnet.Assertions;

            public class SampleTests {
                public void Check() {
                    bool actual = true;
                    actual.Should().BeTrue();
                }
            }
            """;
        await UseShouldVerifier.VerifyCodeFixWithReferencesAsync(source, fixedSource, "JNA2003", AWESOME_ASSERTIONS_STUB, "BeTrue", "BeTrue");
    }

    [TestMethod]
    public async Task AwesomeAssertions_BeFalse_ConvertsToBeFalse() {
        const string source = """
            using AwesomeAssertions;

            public class SampleTests {
                public void Check() {
                    bool actual = false;
                    {|#0:actual.Should().BeFalse()|};
                }
            }
            """;
        const string fixedSource = """
            using Jeninnet.Assertions;

            public class SampleTests {
                public void Check() {
                    bool actual = false;
                    actual.Should().BeFalse();
                }
            }
            """;
        await UseShouldVerifier.VerifyCodeFixWithReferencesAsync(source, fixedSource, "JNA2003", AWESOME_ASSERTIONS_STUB, "BeFalse", "BeFalse");
    }

    [TestMethod]
    public async Task AwesomeAssertions_BeNull_ConvertsToBeNull() {
        const string source = """
            using AwesomeAssertions;

            public class SampleTests {
                public void Check() {
                    string? actual = null;
                    {|#0:actual.Should().BeNull()|};
                }
            }
            """;
        const string fixedSource = """
            using Jeninnet.Assertions;

            public class SampleTests {
                public void Check() {
                    string? actual = null;
                    actual.Should().BeNull();
                }
            }
            """;
        await UseShouldVerifier.VerifyCodeFixWithReferencesAsync(source, fixedSource, "JNA2003", AWESOME_ASSERTIONS_STUB, "BeNull", "BeNull");
    }

    [TestMethod]
    public async Task AwesomeAssertions_NotBeNull_ConvertsToNotBeNull() {
        const string source = """
            using AwesomeAssertions;

            public class SampleTests {
                public void Check() {
                    string? actual = "x";
                    {|#0:actual.Should().NotBeNull()|};
                }
            }
            """;
        const string fixedSource = """
            using Jeninnet.Assertions;

            public class SampleTests {
                public void Check() {
                    string? actual = "x";
                    actual.Should().NotBeNull();
                }
            }
            """;
        await UseShouldVerifier.VerifyCodeFixWithReferencesAsync(source, fixedSource, "JNA2003", AWESOME_ASSERTIONS_STUB, "NotBeNull", "NotBeNull");
    }

    [TestMethod]
    public async Task AwesomeAssertions_Contain_ConvertsToContain() {
        const string source = """
            using AwesomeAssertions;

            public class SampleTests {
                public void Check() {
                    string actual = "abc";
                    {|#0:actual.Should().Contain("b")|};
                }
            }
            """;
        const string fixedSource = """
            using Jeninnet.Assertions;

            public class SampleTests {
                public void Check() {
                    string actual = "abc";
                    actual.Should().Contain("b");
                }
            }
            """;
        await UseShouldVerifier.VerifyCodeFixWithReferencesAsync(source, fixedSource, "JNA2003", AWESOME_ASSERTIONS_STUB, "Contain", "Contain");
    }

    [TestMethod]
    public async Task AwesomeAssertions_NotContain_ConvertsToNotContain() {
        const string source = """
            using AwesomeAssertions;

            public class SampleTests {
                public void Check() {
                    string actual = "abc";
                    {|#0:actual.Should().NotContain("z")|};
                }
            }
            """;
        const string fixedSource = """
            using Jeninnet.Assertions;

            public class SampleTests {
                public void Check() {
                    string actual = "abc";
                    actual.Should().NotContain("z");
                }
            }
            """;
        await UseShouldVerifier.VerifyCodeFixWithReferencesAsync(source, fixedSource, "JNA2003", AWESOME_ASSERTIONS_STUB, "NotContain", "NotContain");
    }

    [TestMethod]
    public async Task AwesomeAssertions_BeEmpty_ConvertsToBeEmpty() {
        const string source = """
            using AwesomeAssertions;

            public class SampleTests {
                public void Check() {
                    int[] actual = [];
                    {|#0:actual.Should().BeEmpty()|};
                }
            }
            """;
        const string fixedSource = """
            using Jeninnet.Assertions;

            public class SampleTests {
                public void Check() {
                    int[] actual = [];
                    actual.Should().BeEmpty();
                }
            }
            """;
        await UseShouldVerifier.VerifyCodeFixWithReferencesAsync(source, fixedSource, "JNA2003", AWESOME_ASSERTIONS_STUB, "BeEmpty", "BeEmpty");
    }

    [TestMethod]
    public async Task AwesomeAssertions_NotBeEmpty_ConvertsToNotBeEmpty() {
        const string source = """
            using AwesomeAssertions;

            public class SampleTests {
                public void Check() {
                    int[] actual = [1];
                    {|#0:actual.Should().NotBeEmpty()|};
                }
            }
            """;
        const string fixedSource = """
            using Jeninnet.Assertions;

            public class SampleTests {
                public void Check() {
                    int[] actual = [1];
                    actual.Should().NotBeEmpty();
                }
            }
            """;
        await UseShouldVerifier.VerifyCodeFixWithReferencesAsync(source, fixedSource, "JNA2003", AWESOME_ASSERTIONS_STUB, "NotBeEmpty", "NotBeEmpty");
    }

    [TestMethod]
    public async Task AwesomeAssertions_HaveCount_ConvertsToHaveCount() {
        const string source = """
            using AwesomeAssertions;

            public class SampleTests {
                public void Check() {
                    System.Collections.Generic.IEnumerable<int> actual = [1, 2, 3];
                    {|#0:actual.Should().HaveCount(3)|};
                }
            }
            """;
        const string fixedSource = """
            using Jeninnet.Assertions;

            public class SampleTests {
                public void Check() {
                    System.Collections.Generic.IEnumerable<int> actual = [1, 2, 3];
                    actual.Should().HaveCount(3);
                }
            }
            """;
        await UseShouldVerifier.VerifyCodeFixWithReferencesAsync(source, fixedSource, "JNA2003", AWESOME_ASSERTIONS_STUB, "HaveCount", "HaveCount");
    }

    [TestMethod]
    public async Task AwesomeAssertions_Throw_ConvertsToThrow() {
        const string source = """
            using AwesomeAssertions;
            using System;

            public class SampleTests {
                public void Check() {
                    Action action = () => throw new InvalidOperationException();
                    {|#0:action.Should().Throw<InvalidOperationException>()|};
                }
            }
            """;
        const string fixedSource = """
            using Jeninnet.Assertions;
            using System;

            public class SampleTests {
                public void Check() {
                    Action action = () => throw new InvalidOperationException();
                    action.Should().Throw<InvalidOperationException>();
                }
            }
            """;
        await UseShouldVerifier.VerifyCodeFixWithReferencesAsync(source, fixedSource, "JNA2003", AWESOME_ASSERTIONS_STUB, "Throw", "Throw");
    }

    [TestMethod]
    public async Task AwesomeAssertions_ThrowExactly_ConvertsToThrowExactly() {
        const string source = """
            using AwesomeAssertions;
            using System;

            public class SampleTests {
                public void Check() {
                    Action action = () => throw new InvalidOperationException();
                    {|#0:action.Should().ThrowExactly<InvalidOperationException>()|};
                }
            }
            """;
        const string fixedSource = """
            using Jeninnet.Assertions;
            using System;

            public class SampleTests {
                public void Check() {
                    Action action = () => throw new InvalidOperationException();
                    action.Should().ThrowExactly<InvalidOperationException>();
                }
            }
            """;
        await UseShouldVerifier.VerifyCodeFixWithReferencesAsync(source, fixedSource, "JNA2003", AWESOME_ASSERTIONS_STUB, "ThrowExactly", "ThrowExactly");
    }

    [TestMethod]
    public async Task AwesomeAssertions_Be_WithBecause_PreservesBecause() {
        const string source = """
            using AwesomeAssertions;

            public class SampleTests {
                public void Check() {
                    int actual = 1;
                    {|#0:actual.Should().Be(1, "the value must match")|};
                }
            }
            """;
        const string fixedSource = """
            using Jeninnet.Assertions;

            public class SampleTests {
                public void Check() {
                    int actual = 1;
                    actual.Should().Be(1, "the value must match");
                }
            }
            """;
        await UseShouldVerifier.VerifyCodeFixWithReferencesAsync(source, fixedSource, "JNA2003", AWESOME_ASSERTIONS_STUB, "Be", "Be");
    }

    [TestMethod]
    public async Task AwesomeAssertions_BeTrue_WithBecause_PreservesBecause() {
        const string source = """
            using AwesomeAssertions;

            public class SampleTests {
                public void Check() {
                    bool actual = true;
                    {|#0:actual.Should().BeTrue("the flag must be set")|};
                }
            }
            """;
        const string fixedSource = """
            using Jeninnet.Assertions;

            public class SampleTests {
                public void Check() {
                    bool actual = true;
                    actual.Should().BeTrue("the flag must be set");
                }
            }
            """;
        await UseShouldVerifier.VerifyCodeFixWithReferencesAsync(source, fixedSource, "JNA2003", AWESOME_ASSERTIONS_STUB, "BeTrue", "BeTrue");
    }

    [TestMethod]
    public async Task AwesomeAssertions_Throw_WithBecause_PreservesBecause() {
        const string source = """
            using AwesomeAssertions;
            using System;

            public class SampleTests {
                public void Check() {
                    Action action = () => throw new InvalidOperationException();
                    {|#0:action.Should().Throw<InvalidOperationException>("the action must fail")|};
                }
            }
            """;
        const string fixedSource = """
            using Jeninnet.Assertions;
            using System;

            public class SampleTests {
                public void Check() {
                    Action action = () => throw new InvalidOperationException();
                    action.Should().Throw<InvalidOperationException>("the action must fail");
                }
            }
            """;
        await UseShouldVerifier.VerifyCodeFixWithReferencesAsync(source, fixedSource, "JNA2003", AWESOME_ASSERTIONS_STUB, "Throw", "Throw");
    }

    [TestMethod]
    public async Task AwesomeAssertions_FixAll_ConvertsBothCalls() {
        const string source = """
            using AwesomeAssertions;

            public class SampleTests {
                public void Check() {
                    int first = 1;
                    int second = 2;
                    {|#0:first.Should().Be(1)|};
                    {|#1:second.Should().Be(2)|};
                }
            }
            """;
        const string fixedSource = """
            using Jeninnet.Assertions;

            public class SampleTests {
                public void Check() {
                    int first = 1;
                    int second = 2;
                    first.Should().Be(1);
                    second.Should().Be(2);
                }
            }
            """;
        await UseShouldVerifier.VerifyFixAllWithReferencesAsync(source, fixedSource, "JNA2003", AWESOME_ASSERTIONS_STUB, "Be", "Be");
    }

    [TestMethod]
    public async Task AwesomeAssertions_ChainedResult_IsNotConverted() {
        const string source = """
            using AwesomeAssertions;

            public class SampleTests {
                public void Check() {
                    int actual = 1;
                    actual.Should().Be(1).And.NotBeNull();
                }
            }
            """;
        await UseShouldVerifier.VerifyNoDiagnosticWithReferencesAsync(source, AWESOME_ASSERTIONS_STUB);
    }

    [TestMethod]
    public async Task AwesomeAssertions_ConsumedResult_IsNotConverted() {
        const string source = """
            using AwesomeAssertions;

            public class SampleTests {
                public void Check() {
                    int actual = 1;
                    var check = actual.Should().Be(1);
                }
            }
            """;
        await UseShouldVerifier.VerifyNoDiagnosticWithReferencesAsync(source, AWESOME_ASSERTIONS_STUB);
    }

    [TestMethod]
    public async Task AwesomeAssertions_ConsumedThrowResult_IsNotConverted() {
        const string source = """
            using AwesomeAssertions;
            using System;

            public class SampleTests {
                public void Check() {
                    Action action = () => throw new InvalidOperationException();
                    var assertion = action.Should().Throw<InvalidOperationException>();
                }
            }
            """;
        await UseShouldVerifier.VerifyNoDiagnosticWithReferencesAsync(source, AWESOME_ASSERTIONS_STUB);
    }

    [TestMethod]
    public async Task AwesomeAssertions_UnsupportedVerb_IsNotConverted() {
        const string source = """
            using AwesomeAssertions;

            public class SampleTests {
                public void Check() {
                    int actual = 2;
                    actual.Should().BeGreaterThan(1);
                }
            }
            """;
        await UseShouldVerifier.VerifyNoDiagnosticWithReferencesAsync(source, AWESOME_ASSERTIONS_STUB);
    }

    [TestMethod]
    public async Task AwesomeAssertions_ToleranceOverload_IsNotConverted() {
        const string source = """
            using AwesomeAssertions;

            public class SampleTests {
                public void Check() {
                    double actual = 1.0;
                    actual.Should().BeApproximately(1.0, 0.1);
                }
            }
            """;
        await UseShouldVerifier.VerifyNoDiagnosticWithReferencesAsync(source, AWESOME_ASSERTIONS_STUB);
    }

    [TestMethod]
    public async Task AwesomeAssertions_ComparerOverload_IsNotConverted() {
        const string source = """
            using AwesomeAssertions;

            public class SampleTests {
                public void Check() {
                    int actual = 1;
                    actual.Should().Be(1, System.Collections.Generic.EqualityComparer<int>.Default);
                }
            }
            """;
        await UseShouldVerifier.VerifyNoDiagnosticWithReferencesAsync(source, AWESOME_ASSERTIONS_STUB);
    }

    [TestMethod]
    public async Task AwesomeAssertions_DynamicReceiver_IsNotConverted() {
        const string source = """
            using AwesomeAssertions;

            public class SampleTests {
                public void Check() {
                    dynamic actual = 1;
                    actual.Should().Be(1);
                }
            }
            """;
        await UseShouldVerifier.VerifyNoDiagnosticWithReferencesAsync(source, AWESOME_ASSERTIONS_STUB);
    }
}
