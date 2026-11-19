# Jeninnet.Assertions.Analyzer

Roslyn analyzer with code fixes that suggests fluent `Should()` assertions over convertible
MSTest, xUnit, NUnit, Shouldly, NFluent, and AwesomeAssertions calls, easing migration to
[Jeninnet.Assertions](https://github.com/TarekNajem04/Jeninnet.Assertions).

## Installation

```shell
dotnet add package Jeninnet.Assertions.Analyzer
```

The analyzer targets `netstandard2.0` (loads in every Roslyn host) and pulls the core
`Jeninnet.Assertions` package automatically, so fixed code always resolves `Should()`.

Current release: NuGet package `1.2.0`; assembly version `1.2.0.0`; tag `v1.2.0.0`.

Compiler requirement: the analyzer is built against Roslyn `5.9.0`, so consuming projects
must build with a .NET SDK whose compiler is `5.9.0` or newer. This repository pins the
.NET 11 SDK (`11.0.100`, `latestFeature` roll-forward in `global.json`) and C# 15,
which satisfies that requirement. An older compiler fails the build with `CS9057`. The
analyzer itself still targets `netstandard2.0` because that is what Roslyn hosts load;
this is a compiler requirement, not a consumer runtime target.

## Rules

Rule IDs use the `JNA` prefix (Jeninnet Assertions).

| ID | Severity | Converts |
|---|---|---|
| `JNA1001` | Info | `Assert.AreEqual`/`AreNotEqual`, xUnit `Assert.Equal`/`NotEqual`, NUnit `Is.EqualTo`/`Is.Not.EqualTo` → `Be` / `NotBe` |
| `JNA1002` | Info | `Assert.IsTrue`/`IsFalse`/`IsNull`/`IsNotNull`, xUnit `Assert.True`/`False`/`Null`/`NotNull`, NUnit `Is.True`/`False`/`Null`/`Is.Not.Null` → `BeTrue` / `BeFalse` / `BeNull` / `NotBeNull` |
| `JNA1003` | Info | String assertions: MSTest/NUnit `StringAssert.Contains`/`StartsWith`/`EndsWith`, xUnit `Assert.Contains` (string)/`StartsWith`/`EndsWith` → `Contain` / `StartWith` / `EndWith` |
| `JNA1004` | Info | Collection emptiness/single/containment: xUnit `Assert.Empty`/`NotEmpty`/`Single`/`Contains`/`DoesNotContain`, NUnit `Assert.IsEmpty`/`IsNotEmpty`/`Contains`/`DoesNotContain`, MSTest `CollectionAssert.Contains` → `BeEmpty` / `NotBeEmpty` / `ContainSingle` / `Contain` / `NotContain` |
| `JNA1005` | Info | MSTest `Assert.Throws`/`ThrowsException`[Async], xUnit/NUnit `Assert.Throws`/`ThrowsAsync` in statement position → `Throw`/`ThrowExactly` and async variants |
| `JNA1006` | Info | MSTest `Assert.IsInstanceOfType`, xUnit `Assert.IsType`/`IsAssignableFrom`, NUnit `Assert.IsInstanceOf`/`IsAssignableFrom` in statement position → `BeOfType` / `BeAssignableTo` (and negatives) |
| `JNA1007` | Info | `Assert.True(task.IsCompleted)` / `Assert.False(task.IsCompleted)` → `BeCompleted` / `NotBeCompleted` |
| `JNA2001` | Info | Simple Shouldly verbs: `ShouldBe`, `ShouldNotBe`, `ShouldBeNull`/`ShouldNotBeNull`, `ShouldBeTrue`/`ShouldBeFalse`, `ShouldContain`/`ShouldNotContain`, `ShouldBeEmpty`/`ShouldNotBeEmpty`, `ShouldThrow<T>`/`ShouldNotThrow` → `Be`, `NotBe`, `BeNull`, `BeTrue`, `Contain`, `BeEmpty`, `Throw`, `NotThrow` |
| `JNA2002` | Info | Simple NFluent chains: `Check.That(x).IsEqualTo`/`IsNotEqualTo`/`IsNull`/`IsNotNull`/`IsTrue`/`IsFalse`/`Contains`/`IsEmpty`/`IsNotEmpty`/`HasSize`, and `Check.ThatCode(code).Throws<T>` → `Be`, `NotBe`, `BeNull`, `BeTrue`, `Contain`, `BeEmpty`, `HaveCount`, `Throw` |
| `JNA2003` | Info | Simple AwesomeAssertions verbs: `value.Should().Be`/`NotBe`/`BeTrue`/`BeFalse`/`BeNull`/`NotBeNull`/`Contain`/`NotContain`/`BeEmpty`/`NotBeEmpty`/`HaveCount`/`Throw<T>`/`ThrowExactly<T>` in statement position → the same Jeninnet verbs |

Suggestions appear only when the generated code is guaranteed to compile (verified by speculative
binding); a `message:` argument or trailing string reason becomes `because:`. Info severity never breaks
`TreatWarningsAsErrors` builds.

Safety rules worth knowing:

- Tolerance, comparer, culture, and `StringComparison` overloads are left manual.
- Shouldly and NFluent conversions require a simple call shape: no custom-message overloads, tolerance/comparer arguments, chained `Check.That(...).IsEqualTo(...).And...`, or consumed assertion results. Approval snapshots and `DynamicShould` remain manual.
- AwesomeAssertions conversions are statement-only and keep only the simple verb shapes above; the `using AwesomeAssertions;` directive is replaced by `using Jeninnet.Assertions;` so the two `Should()` extensions never compete. Tolerance, comparer, culture, custom-message, chained-result (`.And`/`.Which`), approval-snapshot, and `dynamic` shapes remain manual.
- Exception and type assertions are converted only in statement position: the framework call returns the
  exception/typed value, while the fluent call returns an assertion object. Exact-throw frameworks
  (xUnit/NUnit `Throws`, MSTest `ThrowsException`) map to `ThrowExactly`; Shouldly `ShouldThrow` and
  NFluent `Throws` map to `Throw` (derived exceptions remain acceptable); MSTest `Throws` keeps its
  non-strict semantics with `Throw`.
- `Assert.Single` and `Assert.IsType`/`IsAssignableFrom` are skipped when their result is consumed.
- Dictionary `Contains` is left manual (needs `ContainKey`/`ContainValue`).
- Snapshot tools (`ShouldMatchApproved`, `Verify`) are intentionally not converted (different semantics).

## Migrating from other assertion libraries

The analyzer rewrites simple calls from MSTest, xUnit, and NUnit (`JNA1001`–`JNA1007`), plus simple
Shouldly (`JNA2001`), NFluent (`JNA2002`), and AwesomeAssertions (`JNA2003`) shapes: equality,
null/boolean, containment, emptiness, fluent `HaveCount`, and statement-position throw. FluentAssertions
and the remaining AwesomeAssertions shapes still use the manual maps in the
[migration playbook](https://github.com/TarekNajem04/Jeninnet.Assertions/blob/main/docs/en/10-migration.md)
([العربية](https://github.com/TarekNajem04/Jeninnet.Assertions/blob/main/docs/ar/10-migration.md)).

The analyzer stays silent for these shapes; migrate them by hand:

| Pattern | Why it stays manual | Jeninnet alternative |
|---|---|---|
| Equality with tolerance, comparer, or culture | The fluent verb may select a different comparison. | `BeApproximately`, an explicit comparer, or a culture-aware assertion with review. |
| Custom-message overloads | The argument position and message semantics differ between libraries. | Add `because:` explicitly after reviewing the migration. |
| `ShouldMatchApproved` / `Verify` | Approval-file naming and acceptance differ. | `MatchSnapshot` with a committed verified file. |
| `Assert.Throws` with a complex `WithMessage` | Message wildcards and exception wrapping differ. | `Throw<T>().WithMessage(...)` after checking the contract. |
| NUnit constraints beyond `Is.EqualTo`/`Is.True`/`Is.False`/`Is.Null` | Constraints compose differently from fluent calls. | Write the equivalent verb sequence explicitly. |
| `ShouldBeOneOf`, `ShouldBeOfType<T>`, chained `Check.That(...).IsEqualTo(...).And...` | Overload selection, result type, or short-circuit behavior changes. | Write the target verb sequence explicitly. |
| `DynamicShould...` | `dynamic` binds at runtime, so no static rewrite is provable. | Explicit assertions on typed locals. |
| `Assert.That(..., Is.Unique)` | Set semantics and multiplicity are easy to mix up. | `OnlyHaveUniqueItems()`; use `BeEquivalentTo` only for exact multisets. |
| AwesomeAssertions class-level `[CustomAssertions]` | Jeninnet has no class-level equivalent. | `[CustomAssertion]` per method or `[CustomAssertionsAssembly]` per assembly. |
| FluentAssertions 8+ packages | The difference is licensing, not code. | Decide the license before any migration; do not copy FA 8 source into an MIT project. |

## License

MIT — see [LICENSE](https://github.com/TarekNajem04/Jeninnet.Assertions/blob/main/LICENSE).
