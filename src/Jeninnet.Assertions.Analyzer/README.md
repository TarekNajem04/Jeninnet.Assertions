# Jeninnet.Assertions.Analyzer

Roslyn analyzer with code fixes that suggests fluent `Should()` assertions over convertible
calls from the supported test frameworks and other simple, provable assertion shapes, easing
migration to [Jeninnet.Assertions](https://github.com/TarekNajem04/Jeninnet.Assertions).

## Installation

```shell
dotnet add package Jeninnet.Assertions.Analyzer
```

The analyzer targets `netstandard2.0` (loads in every Roslyn host) and pulls the core
`Jeninnet.Assertions` package automatically, so fixed code always resolves `Should()`.

Current release: NuGet package `1.3.0`; assembly version `1.3.0.0`; tag `v1.3.0.0`.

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
| `JNA2001`–`JNA2003` | Info | Simple statement-position calls from other fluent/extension assertion vocabularies (equality, null/boolean, containment, emptiness, count, and throws) → the matching Jeninnet verbs; a conflicting assertion `using` is replaced with `using Jeninnet.Assertions;` |

Suggestions appear only when the generated code is guaranteed to compile (verified by speculative
binding); a `message:` argument or trailing string reason becomes `because:`. Info severity never breaks
`TreatWarningsAsErrors` builds.

Safety rules worth knowing:

- Tolerance, comparer, culture, and `StringComparison` overloads are left manual.
- `JNA2xxx` conversions require a simple statement-position call shape: no custom-message overloads,
  tolerance/comparer arguments, chained results, or consumed assertion values. A conflicting
  assertion `using` is replaced with `using Jeninnet.Assertions;` so competing `Should()` extensions
  do not remain. Approval snapshots and `dynamic` shapes stay manual.
- Exception and type assertions are converted only in statement position: the framework call returns the
  exception/typed value, while the fluent call returns an assertion object. Exact-throw calls map to
  `ThrowExactly`; non-strict throw calls map to `Throw` (derived exceptions remain acceptable).
- `Assert.Single` and `Assert.IsType`/`IsAssignableFrom` are skipped when their result is consumed.
- Dictionary `Contains` is left manual (needs `ContainKey`/`ContainValue`).
- Approval-file snapshot APIs are intentionally not converted (different semantics).

## Migration coverage

The analyzer rewrites simple calls from the supported test frameworks (`JNA1001`–`JNA1007`) and
simple fluent/extension assertion shapes (`JNA2001`–`JNA2003`): equality, null/boolean, containment,
emptiness, fluent `HaveCount`, and statement-position throw. Shapes outside that provable subset stay
manual and are described in the
[migration playbook](https://github.com/TarekNajem04/Jeninnet.Assertions/blob/main/docs/en/10-migration.md)
([العربية](https://github.com/TarekNajem04/Jeninnet.Assertions/blob/main/docs/ar/10-migration.md)).

The analyzer stays silent for these shapes; migrate them by hand:

| Pattern | Why it stays manual | Jeninnet alternative |
|---|---|---|
| Equality with tolerance, comparer, or culture | The fluent verb may select a different comparison. | `BeApproximately`, an explicit comparer, or a culture-aware assertion with review. |
| Custom-message overloads | The argument position and message contract differ. | Add `because:` explicitly after reviewing the migration. |
| Approval-file snapshot APIs | Naming and acceptance semantics differ. | `MatchSnapshot` with a committed verified file. |
| `Assert.Throws` with a complex `WithMessage` | Message wildcards and exception wrapping differ. | `Throw<T>().WithMessage(...)` after checking the contract. |
| NUnit constraints beyond `Is.EqualTo`/`Is.True`/`Is.False`/`Is.Null` | Constraints compose differently from fluent calls. | Write the equivalent verb sequence explicitly. |
| Composite or chained fluent assertion shapes | Overload selection, result type, or short-circuit behavior changes. | Write the target verb sequence explicitly. |
| `dynamic`-based assertion helpers | `dynamic` binds at runtime, so no static rewrite is provable. | Explicit assertions on typed locals. |
| `Assert.That(..., Is.Unique)` | Set semantics and multiplicity are easy to mix up. | `OnlyHaveUniqueItems()`; use `BeEquivalentTo` only for exact multisets. |

## License

MIT — see [LICENSE](https://github.com/TarekNajem04/Jeninnet.Assertions/blob/main/LICENSE).
