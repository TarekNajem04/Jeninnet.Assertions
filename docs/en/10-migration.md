# Migration Playbook — From Classic Asserts to `Should()`

This playbook is the companion to [Chapter 10](10-ecosystem.md). It walks the optional Roslyn analyzer (`Jeninnet.Assertions.Analyzer`) through the assertion-call shapes it understands, shows the exact rewrite it produces, and lists what it deliberately leaves for you. The intent is a mechanical, reviewable migration — not a blind rewrite. Only shapes whose generated code is provably compilable and meaning-preserving are offered; everything else stays manual.

## 1. Turn the analyzer on

The analyzer ships as a separate, `netstandard2.0` package that loads in every Roslyn host (Visual Studio, VS Code with C#, JetBrains Rider, `dotnet build`):

```shell
dotnet add package Jeninnet.Assertions.Analyzer
```

It reports ten `Info` diagnostics and offers a code fix for each (the `JNA` prefix stands for Jeninnet Assertions):

- **`JNA1001`** — equality: `Assert.AreEqual` / `AreNotEqual`, xUnit `Assert.Equal` / `NotEqual`, NUnit `Assert.That(actual, Is.EqualTo(...))`.
- **`JNA1002`** — conditions: `Assert.IsTrue` / `IsFalse` / `IsNull` / `IsNotNull`, xUnit `Assert.True` / `False` / `Null` / `NotNull`, NUnit `Assert.That(actual, Is.True / False / Null / Not.Null)`.
- **`JNA1003`** — strings: `StringAssert.Contains` / `StartsWith` / `EndsWith`, xUnit `Assert.Contains` (string) / `StartsWith` / `EndsWith`.
- **`JNA1004`** — collections: `Assert.Empty` / `NotEmpty` / `Single` / `Contains` / `DoesNotContain`, `Assert.IsEmpty` / `IsNotEmpty`, and `CollectionAssert.Contains`.
- **`JNA1005`** — exceptions: `Assert.Throws` / `ThrowsAsync` / `ThrowsException` / `ThrowsExceptionAsync` in statement position.
- **`JNA1006`** — types: `Assert.IsInstanceOfType` / `IsType` / `IsAssignableFrom` in statement position.
- **`JNA1007`** — task state: `Assert.True(task.IsCompleted)` / `Assert.False(task.IsCompleted)`.
- **`JNA2001`–`JNA2003`** — simple statement-position calls from other fluent/extension assertion vocabularies: equality, null/boolean, containment, emptiness, count (`HaveCount`), and `Throw<T>`/`ThrowExactly<T>`.

`Info` never fails a build, so the migration is always your decision.

## 2. Apply the fix

- **One call at a time:** put the caret on the call and accept the lightbulb fix (`Convert to 'Be'`). The receiver becomes `Should()` and the reason argument is carried over as `because`.
- **A whole file or project:** use **Fix All** in the fix scope menu (Document / Project / Solution). Fixes are batched and applied together.
- **`using` is managed for you:** the code fix inserts `using Jeninnet.Assertions;` when it is missing. For the `JNA2xxx` rules it *replaces* a conflicting assertion `using`, because keeping two `Should()` namespaces would make the extension ambiguous.

## 3. Cheat sheet

### MSTest (`Microsoft.VisualStudio.TestTools.UnitTesting.Assert`)

| Before | After |
|---|---|
| `Assert.AreEqual(expected, actual)` | `actual.Should().Be(expected)` |
| `Assert.AreNotEqual(expected, actual)` | `actual.Should().NotBe(expected)` |
| `Assert.AreEqual(true, flag)` | `flag.Should().BeTrue()` |
| `Assert.IsTrue(flag)` | `flag.Should().BeTrue()` |
| `Assert.IsFalse(flag)` | `flag.Should().BeFalse()` |
| `Assert.IsNull(value)` | `value.Should().BeNull()` |
| `Assert.IsNotNull(value)` | `value.Should().NotBeNull()` |
| `StringAssert.Contains(actual, "frag")` | `actual.Should().Contain("frag")` |
| `StringAssert.StartsWith(actual, "start")` | `actual.Should().StartWith("start")` |
| `StringAssert.EndsWith(actual, "end")` | `actual.Should().EndWith("end")` |
| `CollectionAssert.Contains(items, item)` | `items.Should().Contain(item)` |
| `Assert.IsInstanceOfType(value, typeof(Order))` | `value.Should().BeAssignableTo<Order>()` |
| `Assert.IsExactInstanceOfType(value, typeof(Order))` | `value.Should().BeOfType<Order>()` |
| `Assert.Throws<T>(() => Act())` | `new Action(() => Act()).Should().Throw<T>()` |
| `Assert.IsTrue(task.IsCompleted)` | `task.Should().BeCompleted()` |

### xUnit (`Xunit.Assert`)

| Before | After |
|---|---|
| `Assert.Equal(expected, actual)` | `actual.Should().Be(expected)` |
| `Assert.NotEqual(expected, actual)` | `actual.Should().NotBe(expected)` |
| `Assert.True(flag)` | `flag.Should().BeTrue()` |
| `Assert.False(flag)` | `flag.Should().BeFalse()` |
| `Assert.Null(value)` | `value.Should().BeNull()` |
| `Assert.NotNull(value)` | `value.Should().NotBeNull()` |
| `Assert.Contains(fragment, actual)` | `actual.Should().Contain(fragment)` |
| `Assert.StartsWith(prefix, actual)` | `actual.Should().StartWith(prefix)` |
| `Assert.EndsWith(suffix, actual)` | `actual.Should().EndWith(suffix)` |
| `Assert.Empty(items)` | `items.Should().BeEmpty()` |
| `Assert.NotEmpty(items)` | `items.Should().NotBeEmpty()` |
| `Assert.Single(items)` | `items.Should().ContainSingle()` |
| `Assert.Contains(item, items)` | `items.Should().Contain(item)` |
| `Assert.IsType<Order>(value)` | `value.Should().BeOfType<Order>()` |
| `Assert.IsAssignableFrom<Entity>(value)` | `value.Should().BeAssignableTo<Entity>()` |
| `Assert.Throws<T>(() => Act())` | `new Action(() => Act()).Should().ThrowExactly<T>()` |
| `Assert.True(task.IsCompleted)` | `task.Should().BeCompleted()` |

### NUnit classic (`NUnit.Framework.Assert`)

`AreEqual`, `AreNotEqual`, `IsTrue`, `IsFalse`, `IsNull`, and `IsNotNull` map exactly as the MSTest table above. `StringAssert.Contains`/`StartsWith`/`EndsWith` use the same `Contain`/`StartWith`/`EndWith` targets, `Assert.IsEmpty`/`IsNotEmpty`/`Contains`/`DoesNotContain` map to the collection verbs, `Assert.IsInstanceOf`/`IsAssignableFrom` map to `BeAssignableTo` (derived types allowed), and `Assert.Throws<T>` maps to `ThrowExactly<T>` (NUnit requires the exact exception type).

### NUnit constraint model (`Assert.That`)

| Before | After |
|---|---|
| `Assert.That(actual, Is.EqualTo(expected))` | `actual.Should().Be(expected)` |
| `Assert.That(actual, Is.Not.EqualTo(expected))` | `actual.Should().NotBe(expected)` |
| `Assert.That(flag, Is.True)` | `flag.Should().BeTrue()` |
| `Assert.That(flag, Is.False)` | `flag.Should().BeFalse()` |
| `Assert.That(value, Is.Null)` | `value.Should().BeNull()` |
| `Assert.That(value, Is.Not.Null)` | `value.Should().NotBeNull()` |

Named arguments (`expected:`, `actual:`, `message:`) are preserved; the message becomes `because`.

## 4. Deliberately not converted

The analyzer only offers a fix when the generated call is guaranteed to compile and to mean the same thing. It stays silent for:

- **Tolerance / delta equality** — `Assert.AreEqual(5.0, value, 0.1)` and xUnit precision overloads.
- **Case- or culture-sensitive equality** — `ignoreCase` flags and `CultureInfo` arguments.
- **Custom comparers** — `IEqualityComparer` overloads.
- **Numeric and enum equality** — `Assert.AreEqual` on plain numbers or enums is left alone so you can choose the right numeric verb (`BeApproximately`, `BeGreaterThan`, …).
- **Complex NUnit constraints** — anything beyond `Is.EqualTo`, `Is.True/False`, `Is.Null`, and their `Is.Not` forms (e.g. `Is.GreaterThan`, `Is.InRange`, `Has.Count`).
- **String case/culture overloads** — `StringAssert.Contains(actual, text, StringComparison...)` stays manual.
- **Consumed results** — `Assert.Single`, `Assert.IsType`/`IsAssignableFrom`, and exception assertions are converted only when their result is discarded; the fluent calls return assertion objects, not the item/exception/typed value.
- **Plain `Exception`** — `Assert.Throws<Exception>` is left manual because the intended exception contract is unclear.
- **Dictionary containment** — dictionary `Contains` needs `ContainKey`/`ContainValue`, so it is not mapped to `Contain`.
- **Approval-file snapshot APIs** — different approval semantics; never converted.
- **Chained and composite assertion shapes** — overload selection, result type, or short-circuit behavior changes, so these stay manual.
- **Custom messages and tolerances** — only a trailing `because` string is carried across; message, tolerance, comparer, and culture overloads are left for review.
- **Literal receivers** — `Assert.AreEqual("a", "b")` has no subject expression to anchor `Should()`.
- **Value-returning asserts** — conversions that would need to change a value's type are never proposed.

For those, migrate by hand so the intent stays explicit.

## 5. What is never a one-to-one rewrite

Some shapes look mechanical but change meaning when translated. Migrate them by hand and keep the original intent in the test.

| Pattern | Why it is not automatic | Alternative |
|---|---|---|
| Approval-file snapshot APIs | They snapshot files and name them differently, and often auto-accept on first run. | `MatchSnapshot` with an explicit verified file; review the diff. |
| `dynamic`-based assertion helpers | `dynamic` calls bind at runtime, so no static rewrite is provable. | Assert on typed locals or explicit `object` casts. |
| Tolerance, comparer, culture, and `StringComparison` overloads | The fluent verb may select a different comparison. | Choose `BeApproximately`, `Contain(..., StringComparison...)`, or an explicit comparer, then review the result. |
| NUnit constraint chains (`Is.GreaterThan`, `Has.Count`, …) | Constraints compose differently from fluent calls. | Write the equivalent verb sequence explicitly. |
| `Assert.That(..., Is.Unique)` and set-based membership | Set semantics and multiplicity are easy to mix up. | `OnlyHaveUniqueItems()` for uniqueness; `OnlyContain` for membership; `BeEquivalentTo` for an exact multiset. |

## 6. After the rewrite

1. **Build** — the code fix only proposes what compiles, but your local `using`s and overloads are authoritative.
2. **Run the tests** — the fluent message is richer, not identical; snapshot-free tests should stay green.
3. **Read the new messages** — if a failure is unclear, add a `because` reason: `actual.Should().Be(expected, "the total must match the order")`.
4. **Delete the old framework reference** once a project has no remaining `Assert` calls.
