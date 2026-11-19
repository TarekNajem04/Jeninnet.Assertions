# Jeninnet.Assertions

<img src="assets/hero-diagnostic-surface.svg" alt="Jeninnet.Assertions — a failing assertion and the diagnostic message that names its subject" width="100%">

![GitHub Actions CI Workflow Status](https://img.shields.io/github/actions/workflow/status/TarekNajem04/Jeninnet.Assertions/ci.yml)
![GitHub release](https://img.shields.io/github/v/release/TarekNajem04/Jeninnet.Assertions)
![GitHub contributors](https://img.shields.io/github/contributors/TarekNajem04/Jeninnet.Assertions)
[![GitHub stars](https://img.shields.io/github/stars/TarekNajem04/Jeninnet.Assertions)](https://github.com/TarekNajem04/Jeninnet.Assertions/stargazers)
[![GitHub license](https://img.shields.io/github/license/TarekNajem04/Jeninnet.Assertions)](https://github.com/TarekNajem04/Jeninnet.Assertions/blob/main/LICENSE)

![NuGet Version](https://img.shields.io/nuget/v/Jeninnet.Assertions)
[![NuGet downloads](https://img.shields.io/nuget/dt/Jeninnet.Assertions)](https://www.nuget.org/packages/Jeninnet.Assertions/)

A fluent, framework-agnostic assertion library for .NET, providing expressive validation for objects, strings, collections, numerics, dates, exceptions, asynchronous operations, reflection metadata, streams, XML, JSON, events, and IO test infrastructure.

This repository contains the **standalone** `Jeninnet.Assertions` package. It has been separated from the `Jeninnet.Localization` repository so it can build, test, and publish independently.

Current release: **1.2.0** (assembly `1.2.0.0`, tag `v1.2.0.0`). Runtime targets: `netstandard2.0`, `net6.0`, `net8.0`, `net10.0`, `net11.0`. The repository builds with the pinned .NET 11 SDK (`11.0.100`) and C# 15; `net11.0` is the newest runtime target, not a requirement for consumers.

| Package | Purpose | Package README |
|---|---|---|
| `Jeninnet.Assertions` | Framework-agnostic assertion engine | [README](src/Jeninnet.Assertions/README.md) |
| `Jeninnet.Assertions.Analyzer` | Migration analyzer and code fixes | [README](src/Jeninnet.Assertions.Analyzer/README.md) |
| `Jeninnet.Assertions.MSTest` | MSTest failure translation | [README](src/Jeninnet.Assertions.MSTest/README.md) |
| `Jeninnet.Assertions.NUnit` | NUnit failure translation | [README](src/Jeninnet.Assertions.NUnit/README.md) |
| `Jeninnet.Assertions.xUnit` | xUnit v2 failure translation | [README](src/Jeninnet.Assertions.xUnit/README.md) |
| `Jeninnet.Assertions.xUnit.v3` | xUnit v3 failure translation | [README](src/Jeninnet.Assertions.xUnit.v3/README.md) |
| `Jeninnet.Assertions.TUnit` | TUnit failure translation | [README](src/Jeninnet.Assertions.TUnit/README.md) |

**Documentation:** [English book](https://tareknajem04.github.io/Jeninnet.Assertions/) · [API reference](https://tareknajem04.github.io/Jeninnet.Assertions/api/toc.html) · [العربية](https://tareknajem04.github.io/Jeninnet.Assertions/ar/00-index.html) · [Release notes](docs/releases/v1.2.0.0.md)

## See it in action

One test that pins the clock, batches independent failures, and treats architecture as an assertion — the library itself references no test framework, so this body runs unchanged under xUnit, NUnit, MSTest, or a plain console check:

```csharp
using Jeninnet.Assertions;
using Jeninnet.Assertions.Types;

public abstract record Entity(string Id);
public sealed record Order(string Id, decimal Amount, DateTime CreatedAt, string Status) : Entity(Id);

// Subject under test: reads the ambient clock instead of DateTime.UtcNow.
public class OrderProcessor {
    public async Task<Order> ProcessAsync(Order order) {
        await Task.Delay(10);
        return order with { Status = "Processed", CreatedAt = AssertionClock.Current.UtcNow.DateTime };
    }
}

async Task Processing_pins_time_batches_failures_and_enforces_sealing() {
    var order = new Order("ORD-99", 1500.00m, DateTime.MinValue, "New");

    using(AssertionIsolation.Isolate()) {
        // Freeze the clock: every time-relative verb and the subject both see this instant.
        AssertionClock.Current = new ManualClock(new DateTimeOffset(2026, 10, 30, 12, 0, 0, TimeSpan.Zero));

        var result = await new OrderProcessor().ProcessAsync(order);

        // Two independent checks; if either fails, both appear in one report.
        using var scope = new AssertionScope();
        result.Status.Should().Be("Processed");
        result.CreatedAt.Should().Be(new DateTime(2026, 10, 30, 12, 0, 0));

        // Architecture as a test: every Entity subtype must be sealed.
        AllTypes.From(typeof(Order).Assembly)
            .ThatDeriveFrom<Entity>()
            .Should().BeSealed();
    }
}
```

Assert `"Shipped"` instead of `"Processed"` and expect the earlier hour: the scope then reports every failure at once instead of stopping at the first:

```text
2 assertion failures:
1. Expected result.Status to be 'Shipped', but found 'Processed'.
2. Expected result.CreatedAt to be 10/30/2026 11:00:00, but found 10/30/2026 12:00:00.
```

The architecture assertion fails the same way when a new subtype forgets the `sealed` keyword:

```text
Expected UnsealedOrder to be sealed, but it was not.
```

Beyond shape, the same selector expresses layer and relationship rules:

```csharp
AllTypes.From(typeof(Order).Assembly)
    .ThatAreUnderNamespace("Store.Orders.Domain")
    .Should().NotDependOn("Store.Orders.Infrastructure")
    .And.HaveNoCycles();
```

Diagnostics go beyond the message: a mistyped lookup key names the nearest existing one, across dictionary keys, JSON properties and paths, and string collections:

```text
Expected settings to contain key 'nmae', but it was not found. Did you mean 'name'?
```

And the messages themselves are a product, not an afterthought — point `AssertionCulture.Current` at another culture and the same failure is reported in that language (Arabic ships complete, French as a reference satellite):

```text
المتوقع من result.CreatedAt أن يكون 10/30/2026 11:00:00، لكن وُجد 10/30/2026 12:00:00.
```

Beyond the two `using` directives at the top, nothing above needs setup: `AssertionIsolation.Isolate()` restores the clock, culture, formatter registry, and equivalency template when the scope exits, even through an exception.

## License and independence

This library is **MIT licensed** and depends on no test framework: nothing from MSTest, xUnit, or NUnit
is required to use it, so it can be adopted inside any test project, commercial or not. It is designed
in the spirit of existing assertion libraries such as FluentAssertions and others, while keeping its own
identity, vocabulary, and implementation. The assertion list below is the authoritative list of what it
provides, and the book carries explicit migration maps for FluentAssertions, AwesomeAssertions, Shouldly, and
NFluent ([chapter 10](docs/en/10-ecosystem.md) / [playbook](docs/en/10-migration.md); [الفصل ١٠](docs/ar/10-ecosystem.md) / [الدليل](docs/ar/10-migration.md)).

## Reliability (generated badges)

Every badge below is **derived from tests**, never hand-written. One command rebuilds all four from the
current source — `.\scripts\badges\generate.ps1` builds the library, runs the badge-gate tests, and renders
`badges/*.svg`:

<img src="badges/api-stability.svg" alt="api stability: baseline ok"/> <img src="badges/dependencies.svg" alt="third-party deps: 0"/> <img src="badges/frameworks.svg" alt="target frameworks"/> <img src="badges/performance.svg" alt="performance invariant"/>

| Badge | What it guarantees | Backing test |
|---|---|---|
| API stability | The committed public-API baseline (`tests/.../ApiBaselines`) matches the built assemblies exactly — any accidental public addition, removal, or signature change fails the suite. | `PublicApiSurface_MatchesCommittedBaseline` |
| Third-party deps | The library has zero third-party runtime dependencies (only BCL shims on old TFMs) and references none of MSTest, xUnit, or NUnit. | `IndependenceTests` |
| Target frameworks | The badge TFMs come straight from the library csproj `TargetFrameworks`: netstandard2.0 · net6.0 · net8.0 · net10.0 · net11.0, all built in Release. | `dotnet build … -c Release` |
| Performance invariant | Hot verbs allocate nothing for message formatting on the success path (56–128 B in `PerformanceInvariantTests`, 656 B inside an `AssertionScope`) while failures format full diagnostics (1.2–2.2 KB for the measured scalar verbs), so a formatted success path cannot slip in unmeasured. | `PerformanceInvariantTests` |

## Features

- **Framework-agnostic** — no dependency on MSTest, xUnit, or NUnit. Works with any .NET test framework.
- **Fluent API** — intuitive `Should().*` chain starting from any value, with `.And` chaining across assertions.
- **Named subjects & reasons** — failure messages name the captured subject and support `because` clauses.
- **Assertion scopes** — batch multiple failures into one report via `using (new AssertionScope())`, with
  pluggable failure routing (`AssertionScope(IAssertionStrategy)`) and a `Given(selector)` chain
  (`ForCondition`/`Given`/`FailWith`) for conditional multi-step checks.
- **Localization as a product** — `AssertionCulture.Current` selects the failure-message language (English
  neutral, Arabic/Spanish/German complete, French reference satellite, `qps-ploc` pseudo-locale for
  hardcoded-text detection); a public `AssertionCulture.GetMessage`/`FormatMessage` reader exposes
  localized templates, new languages are drop-in `.resx` files with per-key English fallback, and
  `scripts/docs/check-localization.ps1` enforces key completeness.
- **Deterministic clocks** — `AssertionClock.Current` injects an `IClock` (default `SystemClock`) into every
  time-relative verb (`BeWithin`, `BeLessThan`, `BeMoreThan`, `BeAtLeast`), so boundary tests are exact and
  sleep-free; a ready-made `ManualClock` covers the common case (advance/set, thread-safe) and
  `TimeProviderClock` (net8+) bridges any `TimeProvider`, including existing fakes; isolated per async flow
  like scopes and culture.
- **Typo-aware diagnostics** — failed lookups suggest the nearest existing name (`Did you mean 'name'?`),
  ordered by edit distance and capped at three, across dictionary keys, JSON properties and paths, and
  string collections.
- **One-line test isolation** — `using(AssertionIsolation.Isolate())` snapshots and restores culture, clock,
  the global formatter registry with its formatting limits, the active scope's expectation, and the ambient
  equivalency template, so settings changed inside a test never leak into the next; restoration survives
  exceptions and nested scopes.
- **Soft assertions** — collect failures across many assertions and report them as a single exception via
  `new SoftAssertions().Collect()` … `ThenReport()`, with no mandatory `using` block; `Failures` exposes the
  structured breakdown (expression, category, actual/expected) and `ToReportJson()` serializes it for CI
  attachments or dry runs.
- **Validators** — `AssertionResult.Create(...)`/`CreateAsync(...)` run the same `Should()` verbs in
  production code without throwing: they collect every failure into a structured result (`IsSuccess`,
  `Failures`, `ToReportJson()`) that any HTTP handler or validation layer can consume; `ThrowIfFailed()`
  turns the result back into one aggregate assertion failure. For a single object-graph comparison,
  `EquivalencyEvaluation.Evaluate` returns the verdict directly — same engine and difference texts as
  `BeEquivalentTo`, with structured `Path`/`Expected`/`Actual` differences and a JSON report.
- **Eventual-consistency native** — `SucceedWithin()`/`EventuallySatisfy()` poll until a condition holds
  (never `Thread.Sleep`), report the last value and error on failure, and accept a `PollingBackoff`
  (`Constant` or curved `Exponential`) so long waits back off instead of hammering the subject.
- **Fully asynchronous** — `ThrowAsync`, `NotThrowAsync`, timeouts, plus synchronous `Throw`, `NotThrow`.
- **Descriptive failures** — clear messages with invariant formatting, customizable via scoped or global value formatters.
  Formatting limits (`MaxDepth`, `MaxLines`, `MaxEnumerables`, `MaxStringLength`) keep huge values readable, and
  `WithExpectation` lets custom assertions name the real subject. Long or multiline strings append an invariant
  unified diff (`Be`, `BeEquivalentTo`) so the exact change is visible.
- **Measured performance** — a tested invariant guarantees hot verbs (`Be`, `BeTrue`, `Contain`, `HaveCount`)
  allocate only 56–128 B for the success path (656 B inside an `AssertionScope`) in Release builds, while failures
  pay for full diagnostics (1.2–2.2 KB for the measured scalar verbs); published BenchmarkDotNet numbers and a
  weekly advisory workflow keep the larger picture honest, so rich messages never tax green tests. The tables below
  are a .NET 11 measurement recorded on 2026-11-19 (commit `d9ad638`); the full environment is noted in the section.
- **Extensible** — custom formatters, global configuration, assembly-level engine initializers,
  custom equivalency steps/plans/rules, and marker discovery for extension assemblies.
- **Architecture as assertions** — reflection-level layer rules (`NotDependOn`, `OnlyDependOn`,
  `NotDependOnAny`, positive `DependOn`/`DependOnAny`, reverse `OnlyBeDependedOnBy`/`NotBeDependedOnBy`),
  `ArchitectureLayer`/`FollowLayers` direction checks, cycle detection with concrete paths, public-surface
  checks (`OnlyHavePublicMembers`, `NotExposeTypes`), and selectors for assembly, visibility, nesting, names,
  generics, records, and immutability.
- **IO test infrastructure** — isolated test directories and inaccessible-directory simulation.

## Available Assertions

Expand any group to see its verbs; every backticked identifier is verified against the public API by
`scripts/docs/check-readme-claims.ps1`. All groups are collapsed by default.

<details>
<summary><strong>bool / bool?</strong> · Should()</summary>

- `BeTrue`, `BeFalse`, `NotBe`, `Imply`, `BeNull`, `NotBeNull`

</details>

<details>
<summary><strong>char</strong> · Should()</summary>

- Equality: `Be`, `NotBe`
- Unicode categories (+negatives): `BeLetter`, `BeDigit`, `BeLetterOrDigit`, `BeWhiteSpace`, `BePunctuation`, `BeSymbol`, `BeControl`, `BeSurrogate`
- Casing and range: `BeUpper`, `BeLower`, `BeAscii` (+negatives)
- Non-ASCII letters and digits work; control and surrogate values are rendered as `\uXXXX` escapes in failure messages

</details>

<details>
<summary><strong>object</strong> · Should()</summary>

- Identity and shape: `Be`, `NotBe`, `BeSameAs`, `BeOfType`, `BeAssignableTo`, `Match`, `BeOneOf`
- Graphs: `BeEquivalentTo` / `NotBeEquivalentTo` (object graphs)
- Aggregation and custom equality: `SatisfyAllConditions` (direct extension, aggregates failures), custom `IEqualityComparer<T>` overloads
- Serialization round trips: `BeXmlSerializable` / `BeJsonSerializable` / `BeDataContractSerializable`
- Custom comparable values: `Should()` returns `ComparableTypeAssertions<T>` for types implementing IComparable<T>

</details>

<details>
<summary><strong>equivalency options</strong> · BeEquivalentTo(..., o =&gt; ...)</summary>

- Member selection: `Excluding` / `Including` by path, name (`ExcludingMembersNamed`), value type, or predicate
- Visibility: `IncludingProperties` / `Fields` / `InternalProperties` / `InternalFields` / `AllDeclaredProperties` / `AllRuntimeProperties`, `ExcludingProperties` / `ExcludingFields` / `ExcludingExplicitlyImplementedProperties`
- Browsability and missing members: `ExcludingNonBrowsableMembers`, `IgnoringNonBrowsableMembersOnSubject`, `ExcludingMissingMembers` / `ThrowingOnMissingMembers`
- Mapping and nesting: `WithMapping` (paths, expressions, type-scoped), `For(...)` nested-collection builder
- Membership and ordering: `ComparingByValue`, `ComparingByMembers`, `WithStrictOrdering`, per-path `WithStrictOrderingFor` / `WithoutStrictOrderingFor`, `Using*Rule` + `Without*Rules`
- Typing and conversion: `WithStrictTyping[For]` / `WithoutStrictTyping[For]`, `WithAutoConversion[For]` / `WithoutAutoConversion[For]`, `PreferringRuntime/Declared/DefaultMemberTypes`
- Enums, records, null-as-empty: enums by value/name, records by value/members, null-as-empty (strings, collections)
- Cycles and depth: `AllowingInfiniteRecursion` / `IgnoringCyclicReferences`, `WithoutRecursing` / `IncludingNestedObjects`
- Graph strings and tolerances: `IgnoringCase`, whitespace, newlines, JSON key casing; `WithDateTimeTolerance[For]` (instants), `WithNumericTolerance[For]` (absolute epsilon)
- Extensibility: `IEquivalencyStep` / `EquivalencyStep` + `EquivalencyPlan`, per-assertion `Using` or global `EquivalencyDefaults.Plan`
- Value checks and shape: `Value.ThatMatches` / `ThatSatisfies`, `AsCollection()` (re-type as enumerable, element rules apply to every item), `IncludingFullStringsInDifference`
- Diagnostics and ambient overrides: `WithTracing` / `ITraceWriter`, `WithFullDump`, `With configuration:` block, `Modify` / `CloneDefaults` / `ResetToDefaults`

</details>

<details>
<summary><strong>string</strong> · Should()</summary>

- Basics: `Be`, `BeEmpty`, `BeNullOrEmpty` / `NotBeNullOrEmpty`, `HaveLength`, casing
- Affixes and containment: `StartWith` / `EndWith`, `Contain` (+occurrence)
- Lines: `ContainLine` + `Which`, `HaveLineCount`
- Patterns: `Match`, `MatchRegex`
- Equivalency: `BeEquivalentTo`, `*EquivalentOf` (+options)
- Parsing: `BeParsableInto<T>` (+`Which`) / `NotBeParsableInto<T>` (net8.0+, invariant by default)

</details>

<details>
<summary><strong>Regex matches</strong> · Should() (net6.0+)</summary>

- `Succeed`, `HaveValue` (whole match), `HaveGroup` (by name or number; non-participating groups count as empty)
- `HaveGroupCount` (includes group 0); missing groups list the available names

</details>

<details>
<summary><strong>Collections</strong> · Should()</summary>

- Counts and emptiness: counts and bounds (+`NotHaveCount`, `NotHaveSameCount`), null-or-empty (`BeNullOrEmpty` / `NotBeNullOrEmpty`)
- Uniqueness and nulls: `OnlyContain`, `OnlyHaveUniqueItems`, `NotContainNulls`, projections (`OnlyHaveUniqueItems` / `NotContainNulls` key overloads)
- Inspectors: `SatisfyRespectively`, `AllSatisfy`, `Satisfy`
- Types: `AllBeOfType`, `AllBeAssignableTo`, `ContainItemsAssignableTo`
- Ordering: `ContainInOrder` / `NotContainInOrder`, `ContainInConsecutiveOrder` (+negative), ordering (+negatives, expression/`Func` overloads, `ThenBeIn` chains via `SubsequentOrderingAssertions<T>`)
- Position and neighbors: `HaveElementAt`, `HaveElementPreceding`, `HaveElementSucceeding`, `StartWith` / `EndWith` (single-item + element-predicate overloads)
- Singletons: `ContainSingle` (+`Which`, optional predicate)
- Sets: `BeSupersetOf`, `BeProperSubsetOf` / `SupersetOf`, +`NotBeSubsetOf`, `IntersectWith` / `NotIntersectWith`
- Equality: `Equal` / `NotEqual` / `BeEqualTo` / `NotBeEqualTo` (+element-predicate overloads), `EqualApproximately` / `NotEqualApproximately` (net8.0+)
- Equivalency: `BeEquivalentTo` / `NotBeEquivalentTo` / `AllBeEquivalentTo`, `ContainEquivalentOf` / `NotContainEquivalentOf`, counts (+predicate overload)
- Strings: `AllBe`, `ContainMatch` + `Which` / `NotContainMatch`

</details>

<details>
<summary><strong>Async sequences</strong> · Should() (net6.0+)</summary>

- `BeEmptyAsync` / `NotBeEmptyAsync`, `HaveCountAsync`, and count bounds (`HaveCountGreaterThanAsync`, `HaveCountGreaterThanOrEqualToAsync`, `HaveCountLessThanAsync`, `HaveCountLessThanOrEqualToAsync`)
- `AllAsync` / `AnyAsync` (early stop), `ContainSingleAsync` (+predicate, `Which`), `OnlyHaveUniqueItemsAsync`
- `ContainAsync` / `NotContainAsync` (index diagnostics), `ContainInOrderAsync` / `NotContainInOrderAsync`, `ContainInConsecutiveOrderAsync` (contiguous window)
- `BeEquivalentToAsync` (multiset), `SatisfyRespectivelyAsync` / `SatisfyAsync` (one awaited inspector/predicate per item), `CompleteAsync` (full drain with `Which`)
- Every verb is cancellation-token-aware and enumerates the source once

</details>

<details>
<summary><strong>Dictionaries</strong> · Should()</summary>

- Entry points: mutable dictionaries, read-only dictionary implementations (including immutable and frozen dictionaries), and key/value-pair sequences (materialized once)
- Lookups: `ContainKey(s)`, `ContainValue` (+`Which`), `ContainValues` (+`Which`), `Contain(key, value)`, `ContainSingle` (+`Which`)
- Counts: `HaveCount`, `HaveCountGreaterThan`, `HaveCountGreaterThanOrEqualTo`, `HaveCountLessThan`, `HaveCountLessThanOrEqualTo` (+`NotHaveCount`, `NotHaveSameCount`, `HaveSameCount`)
- Negatives: `NotContain` (key/pair/pairs/key+value), `NotContainValue(s)`
- Equality: `Equal` / `NotEqual` / `BeEqualTo` / `NotBeEqualTo` (+pair-predicate overloads)
- Sets: `BeSubsetOf` / `NotBeSubsetOf`, `BeSupersetOf`, `BeProperSubsetOf` / `SupersetOf`
- Ordering: expression/`Func` overloads, `ThenBeIn` chains
- Equivalency

</details>

<details>
<summary><strong>Spans</strong> · Should() (AsAssertions() on netstandard2.0)</summary>

- Collection assertions on `Span` / `ReadOnlySpan` / `Memory` / `ReadOnlyMemory` (`Equal` / `BeEqualTo` / `NotBeEqualTo`, sets, ordering incl. `ThenBeIn` chains, counts, inspectors, `ContainEquivalentOf`)
- `Be(string)` for character spans

</details>

<details>
<summary><strong>Numerics</strong> · Should()</summary>

- `Be` / `NotBe` (chainable), comparisons, ranges
- Zero checks: `BeZero` / `NotBeZero`
- Rank equality (`BeRankedEquallyTo` / `NotBeRankedEquallyTo`, `BeEquivalentTo`)
- Signs and special values: `BePositive` / `BeNegative`, `BeApproximately`, `BeNaN`
- Types: all primitive numerics, plus Half/Int128/UInt128/BigInteger and native-sized integers where the target framework supports them
- `BeOneOf`, `Match` (+nullable with `HaveValue` / `NotHaveValue`)

</details>

<details>
<summary><strong>Uris</strong> · Should()</summary>

- Identity: `Be` / `NotBe`, `BeNull` / `NotBeNull`
- Kind: `BeAbsolute` / `BeRelative`
- Components: `HaveScheme` / `NotHaveScheme`, `HaveHost` / `NotHaveHost`, `HavePort` / `NotHavePort`, `HavePath` / `NotHavePath`, `HaveFragment` / `NotHaveFragment`
- Query: `HaveQueryParameter` (+`Which`), `HaveQueryParameterValue`, `NotHaveQueryParameter`
- Hierarchy: `BeBaseOf` / `NotBeBaseOf`

</details>

<details>
<summary><strong>Dates, times, Guid, enums</strong> · Should()</summary>

- Ordering and windows: ordering, `BeCloseTo`, relative windows (`BeWithin` / `BeLessThan` / `BeMoreThan` / `BeAtLeast` / `BeExactly` + `Before` / `After`)
- Components: components (+negatives), `BeSameDateAs` (date part only), `TimeOnly` plural component aliases
- Kinds and offsets: `BeIn(DateTimeKind)`, offsets, exact instant+offset match
- `Guid`: `Guid` from text (+nullable with `HaveValue` / `NotHaveValue`)
- Enums: flags, defined checks (`BeDefined` / `NotBeDefined`, `BeOneOf`, `HaveValue` / `NotHaveValue`, `Match`, cross-type `HaveSameNameAs` / `ValueAs` + negatives)
- Sugar: `BeOneOf`, fluent date/time sugar

</details>

<details>
<summary><strong>Actions</strong> · Should() / FluentActions</summary>

- Entry: `FluentActions`, or `Should()` on the delegate
- Exceptions: `Throw`, `ThrowExactly`, `ThrowWithinAsync`, `NotThrow`, `NotThrowAfter`, `WithMessage` / `WithoutMessage`, `WithInnerException` / `WithInnerExceptionExactly`, `Where`, `WithParameterName`, `Which`
- Timing: `SucceedWithin`, delegate timing (`CompleteWithinAsync` / `NotCompleteWithinAsync`, `Which` result for `Func<Task<T>>`), `EventuallySatisfy` (+`PollingBackoff`)
- Allocations and concurrency: `AllocateAtMost`, `AllocateLessThan` (+async), `BeThreadSafeAsync` on sync, async, and `Func<T>` actions (simultaneous copies, aggregated failures, deadlock detection)
- Cancellation: `HonorCancellationAsync` / `CompleteDespiteCancellationAsync` on token-aware delegates
- Construction: `Invoking` / `Awaiting` / `Enumerating`, `As<TTo>`

</details>

<details>
<summary><strong>Tasks</strong> · Should() / ExecutionTime()</summary>

- `CompleteWithinAsync` (+`WithResultAsync`), `NotCompleteWithinAsync`
- States: `BeCompleted`, `NotBeCompleted`, `BeCompletedSuccessfully`, `BeFaulted` (+`Which` base exception), `BeCanceled`
- Results: `HaveResult` (+predicate, `Which`) on `Task<T>` — immediate failure when not completed successfully
- Execution-time bounds: `BeLessThan[OrEqualTo]`, `BeGreaterThan[OrEqualTo]`, `BeCloseTo`, member-expression overload `ExecutionTimeOf`

</details>

<details>
<summary><strong>Types &amp; assemblies</strong> · Should() / AllTypes.From()</summary>

- Identity and hierarchy: identity (`Be`, `BeSameAs`), kinds (`BeClass`, `BeInterface`, `BeEnum`, `BeDelegate`, `BeValueType`, `BeRecord`, `BeGeneric`, `BeNested`, `BeImmutable`), names (`HaveName`, `HaveFullName`, `HaveNamespace`), inheritance (`BeAssignableFrom`, `BeSubclassOf`, `BeBaseOf`, `HaveBaseType`, `HaveGenericParameter`), interface implementation, static/abstract/sealed, `Reference` / `NotReference`
- Members: constructors (+default), indexers, conversion operators, explicit members, return types, async/virtual, method `BeAbstract` / `BeOverride` / `BeFinal` / `BeGeneric` / `BeExtension`, property `BeStatic` / `BeAbstract` / `BeOverride` / `BeRequired` / `BeInitOnly` / `HaveIndexParameters`, constructor access (`BePrivate`, `BeProtected`, `BeInternal`, `NotBePublic`) and `BeStatic`, `HaveParameters`
- Attributes and modifiers: attributes (+predicates on types and members), modifiers, `BeSignedWithPublicKey`
- Architecture selectors: kinds, namespaces, `ThatSatisfy`, unwrapping, assembly/visibility/nesting, generic/record/immutability, names (`ThatHaveName*`), assignability, and dependency filters
- Architecture rules: layer dependencies (`NotDependOn`, `OnlyDependOn`, `NotDependOnAny`, positive `DependOn`/`DependOnAny`, reverse `OnlyBeDependedOnBy`/`NotBeDependedOnBy`), `ArchitectureLayer`/`FollowLayers` direction checks, `HaveNoCycles` with concrete paths, `OnlyHavePublicMembers`, `NotExposeTypes`, namespace/name/access assertions, and offender lists capped at ten with the remaining count
- Member selectors: `Methods()` / `Properties()` / `Types()` with accessibility, modifier, attribute, return-type filters and offender-reporting assertions
- Member compatibility: method verbs `Be` / `NotBe(AccessModifier)`, decorated ±predicate, `NotBeAsync`, `NotBeVirtual`; property verbs decorated, `BeVirtual` / `NotBeVirtual`, `NotBeWritable`

</details>

<details>
<summary><strong>ParameterInfo</strong> · Should()</summary>

- Identity: `BeNull` / `NotBeNull`, `BeNamed` / `NotBeNamed`, `BeOfType<T>` / `BeOfType(Type)` (+negatives)
- Contract: `BeOptional` / `BeRequired`, `HaveDefaultValue` / `NotHaveDefaultValue`, `HavePosition` / `NotHavePosition`
- Modifiers: `BeOut`, `BeIn`, `BeRef`, `BeParams` (+negatives)
- Attributes: `BeDecoratedWith<TAttribute>` (+`Which`) / `NotBeDecoratedWith<TAttribute>`
- `HaveDefaultValue(null)` succeeds only for an explicit null default, not for a parameter without one

</details>

<details>
<summary><strong>HTTP responses</strong> · Should() (net6.0+)</summary>

- Status: `HaveStatusCode`, `BeSuccessful`, `BeRedirect` / `NotBeRedirect`, `BeClientError`, `BeServerError`, `BeNoContent`
- Headers and metadata: `HaveHeader` (response + content), `HaveContentType`, `HaveContentLength`, `HaveVersion`, `HaveReasonPhrase`, `HaveETag`, `HaveRetryAfter`, `HaveLocation`, `HaveCookie`
- Async body: `HaveStringContentAsync` (exact/predicate), `HaveJsonContentAsync`, `BeProblemDetailsAsync` — all token-aware and read the body once

</details>

<details>
<summary><strong>Streams</strong> · Should()</summary>

- Capabilities (+negatives), read-only/write-only
- Length (+`NotHaveLength`), position (+`NotHavePosition`), buffer size (+`NotHaveBufferSize`)

</details>

<details>
<summary><strong>XML / JSON</strong> · Should()</summary>

- Elements, attributes, namespaces, values, inner text, occurrence constraints
- Classic `XmlElement` has its own `Should()` (name, namespace, attributes/elements with `Which`, inner text, structural equivalence)
- `Be` / `NotBe` (elements and attributes), structural equivalency, `NotBeEquivalentTo`
- Structural XML equivalency reports simplified XPath paths (`/root/orders[2]/@id`) and supports `IgnoringAttributeOrder`, `IgnoringElementOrder`, `IgnoringWhitespace`, and `IgnoringComments`
- JSON entry points for JsonNode, JsonElement, and JsonDocument
- JSON objects/arrays, strings/numbers/booleans/null, UTC-local dates, `HaveProperty` / `NotHaveProperty`
- JSON paths: `HaveJsonPath` / `HaveJsonPathValues` / `NotHaveJsonPath` (quoted names, wildcards, recursive descent, negative indexes)
- JSON snapshots: `MatchSnapshot` (LF; opt-in `SortProperties` / `IndentSize`)

</details>

<details>
<summary><strong>Events</strong> · Monitor() / Monitor&lt;T&gt;()</summary>

- `Raise` (+`Which`), `RaiseOnce` (+`Which`), `RaiseTimes` with all occurrence constraints, `NotRaise`
- `WithSender`, `WithArgs`, `RaisePropertyChangeFor` / `NotRaisePropertyChangeFor`
- `HaveRecordedEvents` (+`Which`), `HaveNoRecordedEvents`, `IMonitor<T>` recordings
- `EventMonitorOptions` includes/excludes events at subscription; `OccurredEvent.Timestamp` follows `AssertionClock`

</details>

<details>
<summary><strong>IO</strong> · TestEnvironment</summary>

- Entry: `TestEnvironment`
- Isolated directories, files, trees, locks, inaccessible simulation, and root-contained relative paths
- FileInfo / DirectoryInfo assertions: `Exist` / `NotExist`, names and paths, length bounds, empty checks, attributes, UTC timestamps, parent relationships, contents, and top-level counts

</details>

## Quick Start

```csharp
using Jeninnet.Assertions;

// Synchronous
Action act = () => { throw new InvalidOperationException("test"); };
act.Should().Throw<InvalidOperationException>().WithMessage("t*st");

Action ok = () => { };
ok.Should().NotThrow();

// Asynchronous
Func<Task> asyncAct = async () => { await Task.Delay(1); throw new TimeoutException(); };
await asyncAct.Should().ThrowAsync<TimeoutException>();

Func<Task> asyncOk = () => Task.CompletedTask;
await asyncOk.Should().NotThrowAsync();

// Chaining, because-clauses, and scopes
username.Should().Be("jonas", "the user was renamed");
"hello".Should().Contain("ell").And.Be("hello");

using (new AssertionScope()) {
    flag.Should().BeTrue();
    actual.Should().Be("expected");
}

// Object graphs, events, and architecture rules
order.Should().BeEquivalentTo(expected, o => o.Excluding(x => x.Id));
publisher.Monitor().Should().Raise("Changed").Which.Sender.Should().BeSameAs(publisher);
AllTypes.From(typeof(Order).Assembly).ThatDeriveFrom<Entity>().Should().BeSealed();
```

## Cancellation Semantics

Token-aware delegates are first-class: `HonorCancellationAsync()` hands over an already-canceled token and requires `OperationCanceledException` carrying that same token, while `CompleteDespiteCancellationAsync()` pins the inverse contract for critical sections that must finish. Separately, `NotThrowAsync` treats a canceled task as a failure outcome, not as success: a `TaskCanceledException`/`OperationCanceledException` surfaces as an assertion failure rather than being swallowed.

## Localization

Failure messages are English by default and can be switched at runtime — per async-flow, so parallel tests stay isolated:

```csharp
using System.Globalization;
using Jeninnet.Assertions.Localization;

AssertionCulture.Current = new CultureInfo("ar");
flag.Should().BeTrue(); // المتوقع من flag أن يكون true، لكن وُجد false.
```

Arguments (values, counts, sizes) are always formatted invariantly, so messages stay byte-stable across machines; only the surrounding prose is translated. Arabic (`ar`), Spanish (`es`), and German (`de`) ship complete; French (`fr`) is a partial reference satellite and `qps-ploc` is a committed pseudo-locale for detecting hardcoded text. Fallback is automatic (`es-ES` → `es` → English, `ar-EG` → `ar` → English). Adding a language requires no code change: copy `src/.../Localization/Strings.resx` to `Strings.<culture>.resx`, translate the values, and run `pwsh scripts/docs/check-localization.ps1`; the [translation guide](CONTRIBUTING.md#translation-guide) lists the rules and terminology. The `because` glue word and multi-failure scope headers are localized too.

## Formatting limits and custom assertions

Failure-message formatting is configurable per scope or globally. Defaults keep historical output:
`MaxDepth` 10, `MaxLines` 100, `MaxEnumerables` 100, `MaxStringLength` 8,000. Truncation is explicit — a `…`
marker plus the hidden count:

```csharp
using(var scope = new AssertionScope()) {
    scope.Formatting.MaxLines = 20;
    scope.Formatting.MaxStringLength = 2_000;
    scope.Formatting.MaxEnumerables = 50;
    scope.Formatting.RespectRuntimeTypes = true; // opt-in structural collection display

    order.Should().BeEquivalentTo(expected);
}
```

`UseLineBreaks = false` collapses multiline values to one line. `RespectRuntimeTypes` formats collections
structurally (`[1, 2, 3]`) with `MaxDepth`/`MaxEnumerables`/cycle guards; it is off by default so existing
messages stay unchanged. The same knobs live on `AssertionConfiguration.Formatting` for process-wide defaults.

Custom assertion classes derive from `AssertionsBase`; `Expression` and `FormatValue` are the supported SDK
surface, while `Fail` appends the `because` clause and routes to the active scope:

```csharp
public sealed class OrderAssertions(Order order, string? expression = null)
    : AssertionsBase(expression, "order") {
    public AndConstraint<OrderAssertions> BePaid(string? because = null, params object?[] becauseArgs) {
        if(order.Status != "Paid") {
            Fail($"Expected {Expression} to be paid, but found {FormatValue(order.Status)}.", because, becauseArgs);
        }
        return new(this);
    }
}

using(new AssertionScope().WithExpectation("Expected order #42")) {
    order.Should().BePaid(); // Expected order #42 to be paid, but found Pending.
}
```

`WithExpectation` replaces the leading `Expected {expression}` phrase for the current scope (nested scopes
inherit it without mutating the parent); `ClearExpectation()` restores the default. `AssertionIsolation.Isolate()`
restores formatting options and the active scope's expectation along with the other ambient state.

## CI reports

`AssertionResult` and `SoftAssertions` expose the same structured failures in several CI-friendly formats:

```csharp
var result = AssertionResult.Create(() => {
    order.Total.Should().BeGreaterThan(0);
    order.Customer.Should().NotBeNull();
});

File.WriteAllText("report.sarif", result.ToReport(AssertionReportFormat.Sarif));
File.WriteAllText("report.xml", result.ToReport(AssertionReportFormat.JUnitXml));
Console.WriteLine(result.ToReport(AssertionReportFormat.GitHubAnnotations));
File.WriteAllText("report.md", result.ToReport(AssertionReportFormat.Markdown));
```

`Json`, `Sarif`, `JUnitXml`, `GitHubAnnotations`, and `Markdown` are supported; `ToReportJson()` remains the
original compact JSON shape. Reports are deterministic (no timestamps, LF line endings), escape XML/Markdown/GitHub
metacharacters, and include a SARIF location only when `AssertionFailure` carries `File`/`Line`/`Column`.
Reports never scrub values automatically — keep sensitive data out of messages and actual/expected values.

## Snapshots

Text and JSON values can be pinned against committed baselines:

```csharp
order.Should().MatchSnapshot(); // order.verified.txt next to the test source
```

The snapshot name defaults to the subject expression (sanitized) and lives in `__snapshots__` beside the calling file unless a directory is passed. A missing baseline writes a `.received` file and fails with the received content inline — rename it to `.verified` to accept; a mismatch overwrites `.received` and shows a unified diff; a match deletes a stale `.received`. Nothing is ever auto-accepted; for bulk re-baselining, set `JENINNET_SNAPSHOT_UPDATE=1` for a single run to promote `.received` to `.verified` (opt-in only, exact value, reviewed in `git diff`). Opt-in naming (`UseMethodName`, `UseTypeName`, `UseTextForParameters`, `UseFileName`, `UseDirectory`), stable `UniqueFor*` suffixes, line-ending/whitespace tolerance, JSON `SortProperties`/`IndentSize`, and per-call `AutoVerify`/`DiffTool`/`DisableDiff` cover larger suites. JSON serializes indented with LF endings on every machine; text compares byte-exact unless tolerance is enabled, so commit `*.verified.*` with `eol=lf` and no final newline (rules are included in `.gitattributes`/`.editorconfig`). Volatile content can be masked with explicit scrubbers (`MatchSnapshot("id", dir, o => o.Scrub(s => s.Replace("42", "<n>")))`), the `ScrubMachineName`/`ScrubUserName`/`ScrubGuid` shortcuts, or the ordered `ScrubEnvironmentVariable`/`ScrubPathPrefix`/`ScrubRegex` shortcuts (fixed timeout, no-op when nothing matches); JSON properties can be dropped structurally with `IgnoreJsonProperty`/`IgnoreMembersNamed`; and `UseProjectRelativeDirectory` anchors default snapshots to the nearest project file. See [chapter 12](docs/en/12-snapshots.md) / [الفصل ١٢](docs/ar/12-snapshots.md).

## Playground

A runnable tour of the four ideas above — fluent style, the multi-failure report, snapshots, and the
deterministic clock — lives in `samples/Jeninnet.Assertions.Playground` (net11.0, no test runner):

```shell
dotnet run --project samples/Jeninnet.Assertions.Playground
```

It prints each demo's output, including a caught two-failure scope report, and exits non-zero only when
something behaves unexpectedly. The snapshot baseline (`__snapshots__/playground-report.verified.txt`) is
committed, so the first run is already green.

## Installation

```shell
dotnet add package Jeninnet.Assertions
```

## Book (from zero to complete)

The bilingual book in [`docs/`](docs/en/00-index.md) ([العربية](docs/ar/00-index.md)) teaches the
library chapter by chapter — values, collections, time, actions, equivalency, snapshots,
reflection, formats, events, IO, scopes, culture, and the MSTest/analyzer ecosystem — with the
Consumer template (`consumers/`) as its running example.

## Framework Independence

Production code references only the .NET base class library (plus `System.Text.Json` / `System.Xml.XDocument` on `netstandard2.0`). The package carries no test-framework dependency, so it can be used from MSTest, xUnit, NUnit, or any other test runner.

## Migrating from another assertion library

The optional analyzer rewrites MSTest, xUnit, and NUnit calls mechanically. Other libraries use the manual maps in the migration playbook ([English](docs/en/10-migration.md) / [العربية](docs/ar/10-migration.md)):

| From | Start with | Review before committing |
|---|---|---|
| [Shouldly](docs/en/10-migration.md#5-coming-from-shouldly) | `ShouldBe`/`ShouldThrow`/… → `Should().Be`/`Throw`/… | `ShouldMatch` is regex (use `MatchRegex`); approved-file tools need `MatchSnapshot` semantics. |
| [NFluent](docs/en/10-migration.md#6-coming-from-nfluent) | `Check.That(x).*` → `x.Should().*` | Ordered versus unordered collection verbs; `.Which` exists only on verbs that return it. |
| [AwesomeAssertions](docs/en/10-migration.md#7-coming-from-awesomeassertions-or-fluentassertions) | FA 7-style API → `Should()` | AA 9 renamed namespaces/assembly; there is no class-level `[CustomAssertions]`. |
| [FluentAssertions 7](docs/en/10-migration.md#7-coming-from-awesomeassertions-or-fluentassertions) | FA 7-style API → `Should()` | FA 8+ uses a different license; verify it before copying any code. |

## NativeAOT and trimming

The reflection-free surface — values, strings, collections, dictionaries, numerics, time, actions/async, HTTP, IO, scopes, culture, formatters, validators, and CI reports — is trimming/NativeAOT-safe. The repository ships a smoke-test sample:

```powershell
dotnet publish samples/Jeninnet.Assertions.Aot/Jeninnet.Assertions.Aot.csproj -c Release -p:TrimSample=true
dotnet publish samples/Jeninnet.Assertions.Aot/Jeninnet.Assertions.Aot.csproj -c Release -p:AotSample=true
```

Reflection-based families are explicitly annotated instead of silently failing: type/member/assembly assertions and `AllTypes`/`TypeSelector` request preserved metadata, equivalency requires unreferenced code, event monitoring additionally compiles delegates at runtime, and object/JSON/XML snapshots plus serialization assertions additionally require dynamic code where runtime-type serialization is involved. The library does **not** set `IsAotCompatible=true` while those linker suggestions remain; the sample sets it to prove the safe surface stays warning-free. See [chapter 9](docs/en/09-engine-room.md#96-trimming-and-nativeaot) / [الفصل ٩](docs/ar/09-engine-room.md) for the full matrix.

## Performance

Green tests should stay cheap, so the success path formats no failure message. `PerformanceInvariantTests` enforces that with allocation thresholds (never wall-clock bounds), and `benchmarks/Jeninnet.Assertions.Benchmarks` publishes repeatable BenchmarkDotNet measurements:

| Scenario | Mean | Allocated |
|---|---:|---:|
| `Be` (int) success / failure | 7.4 ns / 3.2 μs | 32 B / 688 B |
| `Be` (string) success / failure | 8.7 ns / 3.8 μs | 32 B / 1,136 B |
| `BeTrue` success / failure | 7.8 ns / 3.0 μs | 32 B / 568 B |
| `Contain` (string) success | 16.8 ns | 32 B |
| `Contain` (collection) success | 16.1 ns | 32 B |
| `HaveCount` success | 27.3 ns | 104 B |
| `Throw` success | 2.3 μs | 384 B |
| `AssertionScope` success / 10 failures | 117–127 ns / 3.5 μs | 504 B / 5,512 B |
| `BeEquivalentTo` small graph / 500 objects | 2.7 μs / 1.5 ms | 3.61 KB / 2.14 MB |
| `MatchSnapshot` + scrubber (file IO) | 356 μs | 15.36 KB |

The same run compares the hot success path with the free peer libraries (mean / allocated):

| Scenario | Jeninnet | AwesomeAssertions 9.6 | Shouldly 4.3 | NFluent 3.1 |
|---|---:|---:|---:|---:|
| `Be` (int) success | **7.4 ns / 32 B** | 178.3 ns / 776 B | 157.1 ns / 288 B | 207.5 ns / 792 B |
| `Be` (string) success | **8.7 ns / 32 B** | 144.9 ns / 856 B | 1,315.7 ns / 984 B | 2,640.4 ns / 1.8 KB |
| `BeTrue` success | 7.8 ns / 32 B | 136.1 ns / 632 B | **4.7 ns / 0 B** | 311.5 ns / 560 B |
| `Contain` (string) success | **16.8 ns / 32 B** | 150.6 ns / 592 B | 87.0 ns / 88 B | 1,068.7 ns / 1.1 KB |
| `HaveCount` success | **27.3 ns / 104 B** | 383.9 ns / 992 B | 61.1 ns / 288 B | 824.7 ns / 872 B |
| `AssertionScope` success | 117 ns / 504 B | 915 ns / 1.41 KB | **104 ns / 472 B**¹ | 1,106 ns / 1.82 KB² |

¹ Shouldly uses `ShouldSatisfyAllConditions`; ² NFluent has no aggregating scope and is measured as two fail-fast checks. The full failure table, environment, and caveats are in [chapter 9](docs/en/09-engine-room.md#97-performance-and-release-verification). All rows are from the 2026-11-19 .NET 11 run at commit `d9ad638`.

Measured on 2026-11-19 at commit `d9ad638`: Windows 11 (10.0.26300.9974), Intel Core i7-8850H (2.60 GHz, 6 physical/12 logical cores), 31.34 GB RAM, .NET SDK 11.0.100, .NET 11.0.0 (11.0.26.53018), X64 RyuJIT x86-64-v3, Concurrent Workstation GC, BenchmarkDotNet 0.16.0-preview.2, 3 warmup + 5 iterations, 44 benchmarks. Treat them as order-of-magnitude, not a cross-machine verdict. BenchmarkDotNet 0.16.0-preview.2 is the first release that recognizes the `net11.0` moniker (0.15.8 throws during validation); it is benchmark-only tooling and not a library dependency.

```powershell
dotnet run --project benchmarks/Jeninnet.Assertions.Benchmarks/Jeninnet.Assertions.Benchmarks.csproj -c Release -- --filter '*' --exporters github
```

The weekly **Benchmarks** workflow runs the same command on Linux and Windows and uploads the artifacts; it is advisory and does not block pull requests. See [chapter 9](docs/en/09-engine-room.md#97-performance-and-release-verification) for the full table and the package-verification contract.

## Framework Adapters (optional)

The core package throws its own `AssertionFailedException`, which some reporters classify as an error rather than a test failure. Optional adapter packages translate that failure into the framework's native assertion exception while preserving the message and inner exception; every other exception propagates untouched. Nothing is detected or rewritten automatically.

| Package | Framework | TFMs | Failure exception |
|---|---|---|---|
| `Jeninnet.Assertions.MSTest` | MSTest | net6.0+ | `AssertFailedException` |
| `Jeninnet.Assertions.xUnit` | xUnit v2 | net6.0+ | `Xunit.Sdk.XunitException` |
| `Jeninnet.Assertions.xUnit.v3` | xUnit v3 | net8.0+ | `Xunit.Sdk.XunitException` |
| `Jeninnet.Assertions.NUnit` | NUnit 4/5 | net6.0+ | `NUnit.Framework.AssertionException` |
| `Jeninnet.Assertions.TUnit` | TUnit | net8.0+ | `TUnit.Assertions.Exceptions.AssertionException` |

```csharp
MSTestAssertions.That(() => order.Should().Be("shipped"));
XunitAssertions.That(() => order.Should().Be("shipped"));
XunitV3Assertions.That(() => order.Should().Be("shipped"));
NUnitAssertions.That(() => order.Should().Be("shipped"));
TUnitAssertions.That(() => order.Should().Be("shipped"));
await XunitAssertions.ThatAsync(() => action.Should().NotThrowAsync());
```

Each adapter keeps the core framework-agnostic: reference only the package for the runner you use. The `NUnit` adapter compiles against NUnit 4.3.2 on `net6.0` (NUnit 5 dropped that TFM) and the current NUnit 5 line on `net8.0`/`net10.0`/`net11.0`; both expose the same exception type.

## Roslyn Analyzer (optional)

The optional `Jeninnet.Assertions.Analyzer` package suggests fluent assertions over convertible MSTest, xUnit, NUnit, Shouldly, NFluent, and AwesomeAssertions calls, with code fixes (targets `netstandard2.0`, loads in every Roslyn host). Rule IDs use the `JNA` prefix (Jeninnet Assertions):

| ID | Severity | Converts |
|---|---|---|
| `JNA1001` | Info | `Assert.AreEqual`/`AreNotEqual`, xUnit `Assert.Equal`/`NotEqual`, NUnit `Is.EqualTo`/`Is.Not.EqualTo` → `Be` / `NotBe` (tolerance, comparer, and culture overloads are never suggested) |
| `JNA1002` | Info | `Assert.IsTrue`/`IsFalse`/`IsNull`/`IsNotNull`, xUnit `Assert.True`/`False`/`Null`/`NotNull`, NUnit `Is.True`/`False`/`Null`/`Is.Not.Null` → `BeTrue` / `BeFalse` / `BeNull` / `NotBeNull` |
| `JNA1003` | Info | String assertions (`StringAssert`, xUnit string `Contains`/`StartsWith`/`EndsWith`) → `Contain` / `StartWith` / `EndWith` |
| `JNA1004` | Info | Collection emptiness/single/containment (`Empty`, `NotEmpty`, `Single`, `Contains`, `DoesNotContain`, `CollectionAssert.Contains`) → `BeEmpty` / `NotBeEmpty` / `ContainSingle` / `Contain` / `NotContain` |
| `JNA1005` | Info | Exception assertions in statement position (`Throws`, `ThrowsAsync`, `ThrowsException`) → `Throw` / `ThrowExactly` and async variants |
| `JNA1006` | Info | Type assertions in statement position (`IsInstanceOfType`, `IsType`, `IsAssignableFrom`) → `BeOfType` / `BeAssignableTo` |
| `JNA1007` | Info | `Assert.True/False(task.IsCompleted)` → `BeCompleted` / `NotBeCompleted` |
| `JNA2001` | Info | Simple Shouldly verbs (`ShouldBe`, `ShouldNotBe`, `ShouldBeNull`, `ShouldBeTrue`, `ShouldContain`, `ShouldBeEmpty`, `ShouldThrow`/`ShouldNotThrow`) → `Be` / `NotBe` / `BeNull` / `BeTrue` / `Contain` / `BeEmpty` / `Throw` / `NotThrow` |
| `JNA2002` | Info | Simple NFluent chains (`Check.That(x).IsEqualTo`, `IsTrue`, `Contains`, `HasSize`, `Check.ThatCode(code).Throws<T>`, …) → `Be` / `BeTrue` / `Contain` / `HaveCount` / `Throw` |
| `JNA2003` | Info | Simple AwesomeAssertions verbs (`value.Should().Be`/`NotBe`/`BeTrue`/`BeFalse`/`BeNull`/`NotBeNull`/`Contain`/`NotContain`/`BeEmpty`/`NotBeEmpty`/`HaveCount`/`Throw<T>`/`ThrowExactly<T>`) → the same Jeninnet verbs; the `using` is swapped |

Suggestions appear only when the generated code is guaranteed to compile (verified by speculative binding); `message:`/trailing string reasons become `because:`. Peer conversions stay statement-only and skip tolerance, comparer, culture, custom-message, chained-result, approval-snapshot, and `dynamic` shapes. Info severity never breaks `TreatWarningsAsErrors` builds. Requires the core package alongside (pulled automatically). See the [migration playbook](docs/en/10-migration.md) ([العربية](docs/ar/10-migration.md)) for the full before/after cheat sheet and what is deliberately left manual.

## Repository Layout

```
src/Jeninnet.Assertions/       # the library (packable)
tests/Jeninnet.Assertions.Tests/  # dedicated tests
benchmarks/Jeninnet.Assertions.Benchmarks/  # BenchmarkDotNet measurements (not in the PR path)
consumers/Jeninnet.Assertions.Consumer/  # independent package consumer
consumers/Jeninnet.Assertions.Consumer.Tests/  # MSTest suite driving the consumer
samples/Jeninnet.Assertions.Playground/  # runnable tour (dotnet run)
samples/Jeninnet.Assertions.FrameworkZoo/  # one suite on six test runners
docs/en|ar/                            # the book (English + العربية), 14 chapters each
```

## Building and Testing

```shell
dotnet restore
dotnet build -c Release
dotnet test
```

Docs gates — run before touching docs/README:

```shell
pwsh scripts/docs/check-doc-parity.ps1      # en/ar heading structure is a mirror, chapter by chapter
pwsh scripts/docs/check-readme-claims.ps1   # every backticked identifier in "Available Assertions" is real API
```

Release verification (pack, then check assets, metadata, and symbols):

```shell
dotnet pack src/Jeninnet.Assertions/Jeninnet.Assertions.csproj -c Release --output artifacts/packages
pwsh scripts/release/verify-package.ps1
```

Benchmarks are advisory and run outside the PR path:

```shell
dotnet run --project benchmarks/Jeninnet.Assertions.Benchmarks/Jeninnet.Assertions.Benchmarks.csproj -c Release -- --filter '*' --exporters github
```

See [docs/release-checklist.md](docs/release-checklist.md) for the full pre-release sequence.

## License

MIT — see [LICENSE](LICENSE).
