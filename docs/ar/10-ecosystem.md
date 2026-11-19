<div dir="rtl">

# الفصل ١٠ — النظام البيئي: محوّلات الأطر والمحلِّل وقالب Consumer والهجرة

المكتبة وحدها لا تكفي. الفريق يحتاج إلى ثلاثة أمور عملية: كيف نتعامل مع تقارير إطار الاختبار؟ كيف نُحوِّل آلاف استدعاءات التوكيدات القديمة؟ ومن أين يبدأ مبرمج جديد؟

يُغطي هذا الفصل الأطراف المحيطة بالمكتبة: محوّلات صريحة لأطر الاختبار، ومحلِّل Roslyn ذكي لا يقترح إلا ما يُمكن ترجمته بأمان، وقالب <code dir="ltr">Consumer</code> كنموذج يُنسَخ، وخريطة هجرة شبه آلية من مكتبات تأكيدات أخرى.

الهدف المشترك: **حدود صريحة، لا سحر خفي**.

وكل قطعة من هذه القطع حزمة مستقلة عن الأساس، والاختيار هنا مقصود: مكتبة التوكيدات نفسها لا تعرف إطار اختبار، وحزمة المحوِّل لا تُسطَّب إلا لمن يعمل بـMSTest، والمحلِّل لا يدخل مشروعًا لم يرغبه صاحبه. ثمن هذا الانفصال أنك تختار ما تحتاجه بيدك؛ ومكسبه أن اعتمادك على المكتبة لا يسحب معه اعتمادًا على إطار اختبار أو محلِّل أو محلول تغليف لا تريده. وفي الفريق الواحد يظل بالإمكان أن يعمل اثنان بإطارين مختلفين على المكتبة ذاتها بلا أن يعرف أحدهما أن الآخر غيّر أدواته.

## ١٠.١ محوّلات الأطر: تغليف صريح لا اكتشاف تلقائي

ترمي الحزمة الأساسية استثناءً خاصًا بها <code dir="ltr">AssertionFailedException</code>. بعض المراسلين يصنِّفونه على أنه **خطأ** (<code dir="ltr">Error</code>) بدلًا من **فشل** (<code dir="ltr">Failed</code>)، ما يُفقد تمييزًا مهمًا في التقارير. تحل حزم المحوّلات الاختيارية ذلك صراحةً: كلٌّ منها يحوّل <code dir="ltr">AssertionFailedException</code> فقط إلى استثناء الإطار الأصلي مع الحفاظ على الرسالة والاستثناء الداخلي.

| الحزمة | الإطار | الأهداف |
|---|---|---|
| <code dir="ltr">Jeninnet.Assertions.MSTest</code> | MSTest | <code dir="ltr">net6.0+</code> |
| <code dir="ltr">Jeninnet.Assertions.xUnit</code> | xUnit v2 | <code dir="ltr">net6.0+</code> |
| <code dir="ltr">Jeninnet.Assertions.xUnit.v3</code> | xUnit v3 | <code dir="ltr">net8.0+</code> |
| <code dir="ltr">Jeninnet.Assertions.NUnit</code> | NUnit 4/5 | <code dir="ltr">net6.0+</code> |
| <code dir="ltr">Jeninnet.Assertions.TUnit</code> | TUnit | <code dir="ltr">net8.0+</code> |

### MSTest

<div dir="ltr">

```csharp
using Jeninnet.Assertions.MSTest;

MSTestAssertions.That(() => order.Should().Be("shipped"));
await MSTestAssertions.ThatAsync(() => action.Should().NotThrowAsync());
```

</div>

تظهر الإخفاقات كـ<code dir="ltr">AssertFailedException</code> الخاص بـMSTest.

### xUnit (v2 and v3)

<div dir="ltr">

```csharp
using Jeninnet.Assertions.Xunit;
using Jeninnet.Assertions.Xunit.V3;

XunitAssertions.That(() => order.Should().Be("shipped"));       // xUnit v2
XunitV3Assertions.That(() => order.Should().Be("shipped"));     // xUnit v3
await XunitV3Assertions.ThatAsync(() => action.Should().NotThrowAsync());
```

</div>

يستهدف المحوّلان تجميعَي توكيد مختلفين في xUnit، لذا هما حزمتان ومساحتا أسماء منفصلتان يمكن أن تتعايشا أثناء هجرة تدريجية. وكلاهما يعرض <code dir="ltr">Xunit.Sdk.XunitException</code>.

### NUnit

<div dir="ltr">

```csharp
using Jeninnet.Assertions.NUnit;

NUnitAssertions.That(() => order.Should().Be("shipped"));
await NUnitAssertions.ThatAsync(() => action.Should().NotThrowAsync());
```

</div>

تظهر الإخفاقات كـ<code dir="ltr">NUnit.Framework.AssertionException</code>. ويدعم المحوّل NUnit 4 و5؛ ويُبنى هدف <code dir="ltr">net6.0</code> مقابل NUnit 4.3.2 لأن NUnit 5 أسقط هذا الهدف.

### TUnit

<div dir="ltr">

```csharp
using Jeninnet.Assertions.TUnit;

TUnitAssertions.That(() => order.Should().Be("shipped"));
await TUnitAssertions.ThatAsync(() => action.Should().NotThrowAsync());
```

</div>

تظهر الإخفاقات كـ<code dir="ltr">TUnit.Assertions.Exceptions.AssertionException</code>.

**لماذا صريحًا؟** لأن الحزمة الأساسية يجب أن تبقى مستقلة عن أي إطار، وأي اندماج خفي يناقض ذلك. تغليف كل موقع استدعاء يجعل القرار ظاهرًا في الكود الذي يعتمد عليه، وتتبع كل المحوّلات نمطًا واحدًا بدلًا من أنماط متفرقة. وتُختبر المحوّلات عبر عينات <code dir="ltr">FrameworkZoo</code> ومشاريع اختبار مخصَّصة؛ أما النواة فلا تشير إلى أي إطار اختبار.

## ١٠.٢ محلِّل Roslyn: اقتراح آمن فقط

توفر الحزمة <code dir="ltr">Jeninnet.Assertions.Analyzer</code> محلِّلًا بقواعد محدَّدة لتحويل استدعاءات MSTest وxUnit وNUnit القديمة إلى صيغة هذه المكتبة.

| الرمز | التحويل |
|---|---|
| <code dir="ltr">JNA1001</code> | <code dir="ltr">Assert.AreEqual</code> / <code dir="ltr">AreNotEqual</code>، وxUnit <code dir="ltr">Assert.Equal</code> / <code dir="ltr">NotEqual</code>، وNUnit <code dir="ltr">Is.EqualTo</code> / <code dir="ltr">Is.Not.EqualTo</code> ← <code dir="ltr">Should().Be(...)</code> / <code dir="ltr">NotBe(...)</code> |
| <code dir="ltr">JNA1002</code> | <code dir="ltr">Assert.IsTrue</code> / <code dir="ltr">IsFalse</code> / <code dir="ltr">IsNull</code> / <code dir="ltr">IsNotNull</code>، وxUnit <code dir="ltr">Assert.True</code> / <code dir="ltr">False</code> / <code dir="ltr">Null</code> / <code dir="ltr">NotNull</code>، وNUnit <code dir="ltr">Is.True</code> / <code dir="ltr">False</code> / <code dir="ltr">Null</code> / <code dir="ltr">Is.Not.Null</code> ← <code dir="ltr">BeTrue()</code> / <code dir="ltr">BeFalse()</code> / <code dir="ltr">BeNull()</code> / <code dir="ltr">NotBeNull()</code> |
| <code dir="ltr">JNA1003</code> | توكيدات النصوص (<code dir="ltr">StringAssert.Contains</code>/<code dir="ltr">StartsWith</code>/<code dir="ltr">EndsWith</code>، وxUnit نص <code dir="ltr">Contains</code>/<code dir="ltr">StartsWith</code>/<code dir="ltr">EndsWith</code>) ← <code dir="ltr">Contain()</code> / <code dir="ltr">StartWith()</code> / <code dir="ltr">EndWith()</code> |
| <code dir="ltr">JNA1004</code> | فراغ/عنصر واحد/احتواء المجموعات ← <code dir="ltr">BeEmpty()</code> / <code dir="ltr">NotBeEmpty()</code> / <code dir="ltr">ContainSingle()</code> / <code dir="ltr">Contain()</code> / <code dir="ltr">NotContain()</code> |
| <code dir="ltr">JNA1005</code> | توكيدات الاستثناء في موضع العبارة ← <code dir="ltr">Throw&lt;T&gt;()</code> / <code dir="ltr">ThrowExactly&lt;T&gt;()</code> والصيغ غير المتزامنة |
| <code dir="ltr">JNA1006</code> | توكيدات الأنواع في موضع العبارة ← <code dir="ltr">BeOfType&lt;T&gt;()</code> / <code dir="ltr">BeAssignableTo&lt;T&gt;()</code> |
| <code dir="ltr">JNA1007</code> | <code dir="ltr">Assert.True/False(task.IsCompleted)</code> ← <code dir="ltr">BeCompleted()</code> / <code dir="ltr">NotBeCompleted()</code> |

البادئة <code dir="ltr">JNA</code> تعني Jeninnet Assertions.

**ضمانات الأمان:**

- **شدة <code dir="ltr">Info</code> فقط:** لا يكسر البناء أبدًا، حتى لو كان <code dir="ltr">TreatWarningsAsErrors</code> مفعَّلًا.
- **لا يقترح إلا ما يُترجَم:** يظهر الاقتراح فقط حين يتبيَّن أن الكود المُولَّد سيتجمَّع بنجاح. لهذا السبب لا يُحوَّل أي <code dir="ltr">overload</code> يتعامل مع تفاوت أو مقارنة مخصَّصة أو معلمة ثقافة — لأن المعنى قد يختلف.
- **موضع العبارة فقط:** لا تُحوَّل توكيدات الاستثناء والأنواع إلا حين تُهمَل نتيجتها؛ وتُترك <code dir="ltr">Single</code>/<code dir="ltr">IsType</code> إذا استُهلكت نتيجتهما.
- **الحفاظ على دلالة النوع الدقيق:** تُحوَّل <code dir="ltr">Throws</code> في xUnit/NUnit و<code dir="ltr">ThrowsException</code> في MSTest إلى <code dir="ltr">ThrowExactly</code>، بينما يحتفظ <code dir="ltr">Throws</code> في MSTest بدلالته غير الصارمة عبر <code dir="ltr">Throw</code>.
- **تحويل ذكي للرسالة:** يتحوَّل <code dir="ltr">message:</code> تلقائيًا إلى <code dir="ltr">because:</code> مع الحفاظ على وسائط التنسيق إن وُجدت.
- **دعم Fix All:** تُطبَّق التحويلات الآمنة نفسها على نطاق المستند أو المشروع أو الحل.

المبدأ الأساسي: **مُحلِّل يقترح ما لا يُترجَم بأمان أسوأ من عدم وجوده**. أما جداول «قبل/بعد» لكل إطار، وقائمة الصيغ غير المحوَّلة عن قصد، فتجدها في [دليل الهجرة](10-migration.md).

وأن يكون التشخيص بمستوى <code dir="ltr">Info</code> قرار تصميـمي أيضًا، لا مجرد تواضع: القاعدة التي لا تُصلح البناء لا يمكن أن توقف تسليمًا، فيبقى قرار الهجرة كله بيد الفريق — يفعّلها في وقت يختاره، ويقبل ما يراه آمنًا، ويترك الباقي مكتوبًا بيده. والثقة بالمحلِّل إنما تنشأ من هذه الحدود المعلنة: تعرف مسبقًا ماذا سيحوّل وماذا سيتجاوز، فلا تفاجئك اقتراحاته لاحقًا في موضع لا تعرف عنه شيئًا.

## ١٠.٣ قالب <code dir="ltr">Consumer</code>: مثال حي يُنسَخ

يضمّ المستودع <code dir="ltr">consumers/Jeninnet.Assertions.Consumer</code>، وهو مثال قانوني يحاكي خطّ معالجة طلبات، ومعه <code dir="ltr">consumers/Jeninnet.Assertions.Consumer.Tests</code>: جناح MSTest يقود التطبيق عبر هذه المكتبة من طرف إلى طرف. يسعِّر الجناح الطلبات ويتحقّق منها، ويراقب دفعًا محاكيًا داخل ميزانية زمنية وعند عتبة رفض، ويزيّف مزوّد الشحن عبر <code dir="ltr">HttpMessageHandler</code> بديل، ويثبّت الفاتورة المولَّدة كلقطة، ويتحقّق من حدث الطلب وحمولته، ويفحص تصدير JSON بالمسارات، ويفرض قاعدتين معماريتين بالانعكاس.

والفارق الحاسم في ماذا يشير المشروعان: **حزمة NuGet المنشورة**، لا كود المصدر داخل الحل. فهذا ما يخوضه المستخدم فعلًا — الإصدارات وتعدد الأهداف واستعادة الحزم — ويُبقي القالب صادقًا في حكاية التغليف. وعندما تبدأ جناحك الخاص، انسخ البنية لا المقاطع: مجلد لكل شأن، وتوكيدات بأسماء تصف القدرة التي تفحصها، وإعداد يُرفع مرة واحدة إلى <code dir="ltr">AssertionEngineInitializer</code> بدلًا من تكراره في كل صنف. وإن أردت السلوكيات نفسها مكتوبة بعدة مشغِّلات، فإن <code dir="ltr">samples/Jeninnet.Assertions.FrameworkZoo</code> يشغّل جناحًا واحدًا مشتركًا على xUnit وNUnit وMSTest وFixie وExpecto وTUnit.

وهكذا يتوزّع المستودع ثلاثة موارد تعليمية بتدرّج واضح: <code dir="ltr">Playground</code> لمن يريد جولة سريعة تُشغَّل بأمر واحد فيرى الأسلوب الانسيابي وتقرير الإخفاقات واللقطة، و<code dir="ltr">Consumer</code> لمن يريد نموذجًا واقعيًا بمنطق عمل واختبارات على الحزمة المنشورة، و<code dir="ltr">FrameworkZoo</code> لمن يريد أن يرى السلوك الواحد نفسه يجرى على ستة مشغِّلات. اقرأ بالترتيب الذي يجيب عن سؤالك الحالي، لا بالترتيب الذي كُتب به.

## ١٠.٤ الهجرة من مكتبات تأكيدات أخرى: شبه آلية عن قصد

تبقى الصياغة قريبة عمدًا من المفردات المألوفة في مكتبات التأكيدات، لتسهيل الهجرة بالبحث والاستبدال وبمساعدة المحلِّل.

| مكتبة أخرى | Jeninnet.Assertions |
|---|---|
| <code dir="ltr">x.Should().Be(y)</code> | <code dir="ltr">x.Should().Be(y)</code> |
| <code dir="ltr">x.Should().NotBe(y)</code> | <code dir="ltr">x.Should().NotBe(y)</code> |
| <code dir="ltr">x.Should().BeEquivalentTo(y, o =&gt; o.Excluding(...))</code> | <code dir="ltr">x.Should().BeEquivalentTo(y, o =&gt; o.Excluding(...))</code> — يُفضَّل استخدام <code dir="ltr">static</code> لامبدالات الخيارات |
| <code dir="ltr">act.Should().Throw&lt;T&gt;()</code> | <code dir="ltr">act.Should().Throw&lt;T&gt;()</code> |
| <code dir="ltr">act.Should().Throw&lt;T&gt;().WithMessage(...)</code> | <code dir="ltr">act.Should().Throw&lt;T&gt;().WithMessage(...)</code> |
| <code dir="ltr">using (new AssertionScope()) { ... }</code> | <code dir="ltr">using (new AssertionScope()) { ... }</code> |
| <code dir="ltr">x.Should().SatisfyAllConditions(a,b,c)</code> | <code dir="ltr">x.SatisfyAllConditions(a,b,c)</code> — امتداد مباشر على القيمة |
| <code dir="ltr">x.Should().BeApproved()</code> / لقطات ApprovalTests | <code dir="ltr">x.Should().MatchSnapshot()</code> — تدفق صريح: <code dir="ltr">.received</code> ← مراجعة ← <code dir="ltr">.verified</code> |

**فروق جوهرية تستحق الانتباه.** تفضِّل المكتبة الكسر المتعمَّد على التآكل الصامت: لا وجود لـ<code dir="ltr">[Obsolete]</code>، فالتغيير الكاسر يفرض تصحيحًا في موقع الاستدعاء بدلًا من تكديس صيغ مهجورة. وللإلغاء دلالة: يفشل <code dir="ltr">NotThrowAsync()</code> عند إلغاء المهمة، ولا يعامل الإلغاء نجاحًا هادئًا. وعدة قدرات لا نظير لها في المكتبات المذكورة أعلاه: توكيدات التخصيص، وتوكيدات HTTP، و<code dir="ltr">TestEnvironment</code> للتعامل مع الملفات، وقواعد البنية بالانعكاس. ورسائل الفشل قابلة للتعريب الكامل عبر ملفات الموارد لا مقفلة على الإنجليزية. أما جمع الإخفاقات فيخضع لقاعدة واحدة في كل مكان: المستقل يُجمع في نطاق، والتابع يبقى متسلسلًا.

## ١٠.٥ أسئلة متكررة

**على أي أهداف أكتب اختباري؟**

تدعم المكتبة <code dir="ltr">netstandard2.0;net6.0;net8.0;net10.0;net11.0</code>. مشروع الاختبارات في هذا المستودع يستهدف <code dir="ltr">net11.0</code> حصريًا (مع MSTest)، حيث تتوفَّر كل الميزات. يمكن استخدام الحزمة في أي مشروع اختبارات يستهدف واحدًا من هذه الأهداف. يُولَّد مرجع API المنشور من <code dir="ltr">net11.0</code> للمكتبة الأساسية ومحوّل MSTest، لذلك تظهر فيه الواجهات الحديثة مثل <code dir="ltr">BeParsableInto&lt;T&gt;</code>؛ أما مرجع المحلِّل فيبقى على <code dir="ltr">netstandard2.0</code> لأجل توافق Roslyn.

**هل هذه المكتبة للاختبارات فقط؟**

نعم. استثناءاتها مخصَّصة للتشخيص داخل الاختبارات، وليست موجهة لتدفق التحكم في كود الإنتاج. استخدامها خارج سياق الاختبارات ليس مقصودًا.

**ماذا لو بدت رسالة الفشل غير واضحة؟**

رسائل الفشل ثابتة ومُغطاة باختبارات نصية دقيقة. أي تحسين فيها يُعدِّل قوالب الرسائل وملفات الترجمة العربية معًا، ويُراجع مقابل اختبارات الرسائل. الهدف دائمًا: **جعل رسالة الفشل تُفهم وحدها دون فتح الكود**.

**هل أستطيع استخدامها مع إطار غير MSTest؟**

نعم؛ الحزمة الأساسية لا تعرف أي إطار اختبار، وكل ما فيها يعمل كما هو مع xUnit أو NUnit أو Fixie أو Expecto أو TUnit — وجناح <code dir="ltr">FrameworkZoo</code> يشغّل السلوك نفسه على الستة جميعًا لتتأكد بنفسك. أما حزمة <code dir="ltr">Jeninnet.Assertions.MSTest</code> فتحسين اختياري لتصنيف الإخفاقات في تقارير MSTest، ولا يلزمك إلا إن كنت تعمل به.

## ١٠.٦ خاتمة الكتاب

لقد مررنا بالطبقات كلها خطوةً بخطوة:

القيم الأساسية → المجموعات → الوقت والهوية → الأفعال وغير المتزامن → الشكل والتكافؤ واللقطات → الانعكاس وقواعد البنية → العالم الخارجي → غرفة المحرِّك → النظام البيئي.

الخطوة التالية ليست فصلًا جديدًا، بل **امتلاكًا عمليًا**. خذ وحدة حقيقية من كودك، واكتب لها اختبارات باستخدام ما تعلَّمته هنا. راقب رسائل الفشل: هل تُخبرك **ماذا فُحص**، و**ماذا وُجد**، و**لماذا كان متوقَّعًا**؟

حين تجد رسالة لا تُعلِّم، ستعرف بالضبط أين تصحِّحها: في القالب، أو في ملف الترجمة، أو في توكيدك نفسه. هذه هي اللحظة التي يتحوَّل فيها هذا الكتاب من مرجع إلى جزء من أسلوبك في الكتابة.

وإذا احتجت يومًا ما ليس في هذه الصفحات — فعل جديد، أو عقد جديد، أو صياغة رسالة أجود — فالمكتبة بُنيت لتُوسَّع لا لتُستنسخ: المحرِّك يقبل الخطوات والقواعد والمنسِّقات، وطريق التوسعة موثَّق في غرفة المحرِّك. وحين تكتب توسعتك، فأنت لا تُضيف إلى مشروعٍ فقط، بل تُوسِّع مفردات فريق بكامله: توكيد جديد باسم واضح يعني أن الحوار في مراجعة الكود صار أدق، وأن الجملة التي كانت تُشرح في تعليق صارت سطرًا يفهمه الجميع.

</div>
