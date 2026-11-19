<div dir="rtl">

# الباب 12 — اللقطات Snapshots: مخرجات مُجمَّدة تُراجع عن قصد

قدَّم الفصل 6 الدالة <code dir="ltr">MatchSnapshot()</code> كوسيلة لتثبيت المخرجات الكبيرة. هذا الفصل رفيقه التشغيلي: كيف ينتقل ملفّا اللقطة عبر مستودعك، وكيف تُقرأ رسالة الفشل، ومفتاحٌ واحد متعمَّد يقبل المخرجات الجديدة دفعةً واحدة — مفتاح لا يُفعَّل بالمصادفة أبدًا.

الحاجة التي وُلدت منها اللقطات تشبه الحاجة التي وُلدت منها التوكيدات نفسها، لكن مقلوبة: التوكيد يختار ما يهم ويؤكده؛ فإذا كان المخرج كبيرًا — فاتورة كاملة، أو استجابة JSON، أو تقرير طويل — صار اختيار التفاصيل الطويلة عملاً مضنيًا يتآكل مع كل تعديل مشروع، حتى يصبح الاختبار عبئًا يُصلَّح لا حارسًا يكشف. اللقطة تقلب الطريقة: تُجمِّد المخرج كاملًا مرة واحدة، وتجعل التغيير المستقبلي يمر بمراجعة بشرية واعية، بلا كتابة مئات التوكيدات ولا فقدان الحماية.

## 12.1 ملفّان وقرار واحد

كل لقطة زوجٌ من الملفات يجاور الاختبار (أو يقع في المجلد الذي تمرِّره):

- <code dir="ltr">&lt;name&gt;.verified.&lt;ext&gt;</code> — **النسخة المعتمدة** المُلتزَمة. هي العقد؛ تُراجَع وتُدخَل تحت التحكّم، وهي المرجع الذي تُقارَن به كل تشغيلة قادمة.
- <code dir="ltr">&lt;name&gt;.received.&lt;ext&gt;</code> — **المرشَّح**. يُكتَب فقط حين لا يطابق المخرج الفعليّ النسخةَ المعتمدة (نسخة مفقودة أو اختلاف). وهو ملف مؤقّت لفحصه؛ وليس مصدر الحقيقة أبدًا.

تختصر <code dir="ltr">MatchSnapshot()</code> سؤالًا واحدًا: *هل المخرج المُنتَج حديثًا صحيح؟* إن كان نعم، وجب أن تنتقل النسخة المعتمدة إليه. وإن كان لا، فالكود تحت الاختبار خاطئ. وكل ما يلي وُجد ليبقى هذا القرار صريحًا.

وتسمية الملفين تحمل القرار ذاته: <code dir="ltr">verified</code> و<code dir="ltr">received</code> ليستا نسختين من شيء واحد، بل حالة اعتُمدت ومرشَّح ينتظر الحكم. ولهذا لا يكتب الاختبار في <code dir="ltr">verified</code> أبدًا بلا قرار منك، ولا يقرأ <code dir="ltr">received</code> كأنه حجة — هو دليل مؤقت على ما أنتجه الكود في هذه التشغيلة، ووجوده المفرد يعني أن سؤالًا يحتاج جوابًا.

<div dir="ltr">

```csharp
invoiceText.Should().MatchSnapshot();                    // invoice.verified.txt بجوار الاختبار
response.Should().MatchSnapshot("order-42", directory);  // اسم ومجلد صريحان
order.Should().MatchSnapshot("order", directory, options =>
    options.Scrub(s => s.Replace(orderId, "<id>")));      // كائن → order.verified.json
```

</div>

### التسمية والتسامح ولقطات البيانات

تبقى التسمية الافتراضية مبنية على التعبير، والمقارنة تامة. ويمكن للمجموعات الكبيرة تفعيل تسمية ومقارنة أغنى:

<div dir="ltr">

```csharp
node.Should().MatchSnapshot("payload", directory, options => options
    .UseTypeName()
    .UseMethodName()
    .UseTextForParameters("v2")
    .UniqueForOSPlatform()
    .UniqueForTargetFramework()
    .SortProperties()
    .IndentSize(2)
    .IgnoreLineEndingDifferences()
    .IgnoreJsonProperty("$.metadata.timestamp")
    .IgnoreMembersNamed("etag")
    .ScrubMachineName()
    .ScrubGuid()
    .ScrubEnvironmentVariable("BUILD_TOKEN")
    .ScrubPathPrefix("C:/build")
    .ScrubRegex("id-[0-9]+", "<id>")
    .AddScrubber(text => text.Replace("42", "<n>", StringComparison.Ordinal)));
```

</div>

يستبدل <code dir="ltr">ScrubMachineName()</code> اسم الجهاز الحالي بـ<code dir="ltr">&lt;machine&gt;</code>، ويستبدل <code dir="ltr">ScrubUserName()</code> اسم المستخدم بـ<code dir="ltr">&lt;user&gt;</code>، ويستبدل <code dir="ltr">ScrubGuid()</code> كل GUID بصيغة شرطية بـ<code dir="ltr">&lt;guid&gt;</code>. ويستبدل <code dir="ltr">ScrubEnvironmentVariable("BUILD_TOKEN")</code> قيمة متغير معرَّف وغير فارغ بـ<code dir="ltr">&lt;env:BUILD_TOKEN&gt;</code>، ويستبدل <code dir="ltr">ScrubPathPrefix("C:/build")</code> تلك البادئة بـ<code dir="ltr">&lt;path&gt;</code> سواء استخدم النص <code dir="ltr">/</code> أو <code dir="ltr">\</code>، ويستبدل <code dir="ltr">ScrubRegex("id-[0-9]+", "&lt;id&gt;")</code> كل تطابق. ويقبل الأولان بديلًا اختياريًا، بينما يشترط <code dir="ltr">ScrubRegex</code> بديلًا صريحًا.

<div dir="ltr">

```text
Before: token=abc123; file=C:\build\out
After:  token=<env:BUILD_TOKEN>; file=<path>\out
```

</div>

ترتيب التنظيف ثابت: <code dir="ltr">Scrub</code>/<code dir="ltr">AddScrubber</code> الصريحة أولًا، ثم الجهاز والمستخدم وGUID، ثم اختصارات المتغير والمسار وregex بترتيب تسجيلها. والمتغير غير المعرَّف أو الفارغ، والبادئة أو النمط غير المطابق، لا يغيّران شيئًا. ويرمي أي اسم متغير أو بادئة مسار فارغ، أو نمط regex فارغ أو غير صالح، أو بديل فارغ، استثناءً عند ضبط الخيار. وتستخدم مطابقة regex مهلة ثانية واحدة، فلا يمكن لنمط مرهق أن يوقف الاختبار.

يحذف <code dir="ltr">IgnoreJsonProperty("$.metadata.timestamp")</code> مسار خاصية واحدًا قبل التنظيف والمقارنة؛ ويحذف <code dir="ltr">IgnoreMembersNamed("etag", "timestamp")</code> الأسماء المطابقة في كل المستويات. المسارات الخاصة بالخصائص فقط مدعومة (لا فهارس مصفوفات ولا wildcards). المسار أو الاسم غير الموجود لا يغيّر شيئًا، وJSON غير الصالح يُترك كما هو. ويحلّ <code dir="ltr">UseProjectRelativeDirectory()</code> المجلد الافتراضي من أقرب <code dir="ltr">*.csproj</code> إلى <code dir="ltr">&lt;projectDir&gt;/__snapshots__</code>؛ ومع غياب ملف المشروع يرجع إلى المجلد النسبي للملف المستدعي، والمجلد الصريح يتقدّم دائمًا. وتُخزَّن نتائج البحث عن المشروع مؤقتًا لكل مجلد مستدعٍ.

يبقى <code dir="ltr">UseDirectory</code> داخل مجلد اللقطات المُنجَز، ويجب أن يبقى <code dir="ltr">UseFileName</code> اسمًا مجردًا. ولا يعتمد <code dir="ltr">UseParameters</code> على إطار اختبار، لذا يُقرن بـ<code dir="ltr">UseTextForParameters</code> الصريح. لواحق <code dir="ltr">UniqueFor*</code> ثابتة (<code dir="ltr">_win</code>، <code dir="ltr">_net11.0</code>، <code dir="ltr">_x64</code>...) ومعطّلة افتراضيًا.

يرتّب <code dir="ltr">SortProperties</code> مفاتيح JSON تعاوديًا، ويضبط <code dir="ltr">IndentSize</code> مسافة بادئة JSON/XML. أما <code dir="ltr">IgnoreLineEndingDifferences</code> و<code dir="ltr">IgnoreWhiteSpaceDifferences</code> فيخففان المقارنة فقط. وتُفعَّل scrubbers النوع/العضو عندما يطابق الجذر النوع أو يعرّض العضو؛ وهي تحوّل النص المسلسل لا عقد الرسم المفردة.

وتوفر <code dir="ltr">JsonNode</code> و<code dir="ltr">JsonElement</code> و<code dir="ltr">XDocument</code> و<code dir="ltr">XElement</code> جميعها <code dir="ltr">MatchSnapshot</code>؛ وتُكتب ملفات JSON/XML بنهايات LF.

## 12.2 الوضع الآمن الافتراضي

افتراضيًّا لا يقبل التوكيد أيّ شيء من تلقاء نفسه. حين يغيب ملف <code dir="ltr">.verified</code> يُكتب ملف <code dir="ltr">.received</code> ويفشل الاختبار، ويظهر المحتوى المستلم مباشرةً، والقبول يبقى إعادة تسمية تنفّذها بيدك. وحين يختلف المخرج يُكتب ملف <code dir="ltr">.received</code> أو يُحدَّث ويفشل الاختبار بفرق موحَّد، والقرار نفسه ينتظر مراجعتك للفرق. وحين يتطابقان تمامًا يمرّ الاختبار ويُحذف أي <code dir="ltr">.received</code> قديم، فيعود الزوج إلى حالة واحدة نظيفة.

ولأنّ القبول إعادة تسمية تنفّذها بيدك، لا يتغيّر الملف المعتمد إلا بقرار صريح منك. الافتراضي محافظ عن قصد: أداة تقبل تلقائيًّا ما ينتجه الكود تصادق على الخطأ والصواب بالقدر نفسه، فتفقد قيمتها كحارس للتغيير.

## 12.3 القبول عن قصد

إعادة تسمية ملف واحد أمر ميسور، لكن إعادة تأسيس عشرات اللقطات يدويًّا أمرٌ شاقٌّ وعُرضةٌ للخطأ. لذلك اضبط متغيّر التحديث لهذه التشغيلة:

<div dir="ltr">

```powershell
$env:JENINNET_SNAPSHOT_UPDATE = "1"
dotnet test
Remove-Item Env:JENINNET_SNAPSHOT_UPDATE
```

</div>

<div dir="ltr">

```bash
JENINNET_SNAPSHOT_UPDATE=1 dotnet test
```

</div>

حين تكون قيمة <code dir="ltr">JENINNET_SNAPSHOT_UPDATE</code> مساوية تمامًا لـ <code dir="ltr">1</code>، ترفع كل دعوة <code dir="ltr">MatchSnapshot()</code> نصَّها المستلم مباشرةً إلى ملف <code dir="ltr">.verified</code> وتمرّ؛ ويُحذَف أي ملف <code dir="ltr">.received</code> قديم. والقواعد التي تجعل هذا آمنًا:

- **اختياريّ لكل تشغيلة.** يجب أن تكون القيمة <code dir="ltr">1</code> تمامًا. أما <code dir="ltr">0</code> أو سلسلة فارغة أو متغيّر غير مضبوط فتُبقي الوضع الصارم الافتراضي كما هو.
- **لا يُستنتَج أبدًا.** لا ملف إعداد ولا ثقافة ولا افتراضي في CI يفعّله.
- **أنت تراجع الفرق.** تظهر الملفات المرفوعة كتغييرات عادية في <code dir="ltr">git diff</code>؛ وتلك المراجعة هي المقصد كلّه.

بعد تحديثٍ جماعيٍّ، اقرأ الفرق قبل الالتزام. <code dir="ltr">JENINNET_SNAPSHOT_UPDATE</code> أداة إعادة تأسيس محلية، لا مفتاحًا لخط أنابيب أخضر. والقيمة بالضبط <code dir="ltr">1</code> هي جوهر الأمان: الرقم الواحد لا يأتي من متغيّر مفعَّل عمومًا، ولا من سلسلة عشوائية، فلا ينقلب الوضع الصارم إلى متسامح بغلطة إعداد واحدة.

وللقطة واحدة، يعمل <code dir="ltr">AutoVerify()</code> كمعادل لكل استدعاء، وهو اختياري بالقدر نفسه ولا يُفعَّل ضمنًا. ويُخفي <code dir="ltr">DisableDiff()</code> الفرق الموحَّد داخل الرسالة، بينما يشغّل <code dir="ltr">DiffTool(path)</code> أداة فرق خارجية محدَّدة صراحةً مع مسارَي verified وreceived عند الاختلاف. لا تعمل أي أداة فرق افتراضيًا، وفشل تشغيلها لا يخفي فشل التوكيد أبدًا.

## 12.4 ما تخبرك به رسالة الفشل

يحمل مسارا الفشل كل ما يلزم للقرار دون فتح الملفات:

- **النسخة المفقودة** تُظهر المحتوى المستلم مباشرةً تحت عنوان <code dir="ltr">المحتوى المستلم:</code> ثم تشير إلى مسارَي <code dir="ltr">.received</code> و<code dir="ltr">.verified</code>.
- **الاختلاف** يُظهر فرقًا موحَّدًا (<code dir="ltr">--- expected</code> / <code dir="ltr">+++ actual</code>) ليظهر التغيير بنظرة واحدة.

ويمكنك إلحاق سببٍ عبر <code dir="ltr">because</code> تمامًا كسائر التوكيدات، فيبقى سبب تثبيت اللقطة موثقًا في الرسالة نفسها.

وإظهار المحتوى أو الفرق داخل الرسالة قرار تشخيصي: المرء الذي يُقرأ عنده اللون الأحمر في المراجعة لا يريد أن يفتح ملفًا ليبدأ المقارنة — يريد أن يرى موضع التغيير قبل أن يقرر هل يفتح. أما <code dir="ltr">because</code> فيكتب عند التثبيت الأول لا عند الفشل: لماذا ثبّتنا هذا المخرج، وأي سلوك يمثّل — فيصل سياق القرار إلى قارئ الفرق لاحقًا.

## 12.5 اللقطات في CI

في خط الأنابيب لا يُضبط <code dir="ltr">JENINNET_SNAPSHOT_UPDATE</code> أبدًا: خطّ الأنابيب لا يقبل شيئًا؛ بل يبلّغ عن الاختلافات ليعالجها إنسان. وتُثبَّت ملفات <code dir="ltr">*.verified.{txt,json,xml}</code> على UTF-8/LF في <code dir="ltr">.gitattributes</code> وعلى UTF-8/LF بلا سطر أخير في <code dir="ltr">.editorconfig</code>، حتى تتطابق المقارنة بايتًا ببايت على أي نظام. ولا يُلتزم <code dir="ltr">*.received.*</code> أبدًا؛ فهو مُتجاهَل وموسوم <code dir="ltr">-text</code>، فتعامل معه كمخرج بناء واتركه يُعاد إنشاؤه في التشغيلة الفاشلة التالية. ونقِّ المحتوى المتقلّب قبل التثبيت — GUIDs والطوابع الزمنية ومعرّفات الطلبات — عبر <code dir="ltr">Scrub()</code> ليلتقط المرجع العقدَ لا الضجيج.

ووراء كل سطر من هذه القواعد عطب معروف: اختلاف نهايات الأسطر يكسر اللقطة على نظام لم تعمل عليه من كتبها، وملف <code dir="ltr">.received</code> مُلتزَم يدخل التاريخ كأنه حجة، ومحتوى غير منقّى يجعل اللقطة تفشل بلا تغيير حقيقي ثم تُقبل بلا مراجعة حقيقية — وهي أسوأ نهاية تنتظر لقطة بدأت صارمة.

## 12.6 خلاصة وتمرين

**الخلاصة:**

- **ملفّان وقرار واحد.** <code dir="ltr">.verified</code> هو العقد المُلتزَم؛ و<code dir="ltr">.received</code> هو المرشَّح الذي تفحصه.
- **الافتراضي لا يقبل تلقائيًّا.** المفقود أو المختلف يفشل؛ والقبول إعادة تسمية تنفّذها بيدك.
- **<code dir="ltr">JENINNET_SNAPSHOT_UPDATE=1</code>** يرفع المستلم إلى المعتمد في التشغيلة ويمرّ — اختياريّ، بقيمة تامة، ويُراجَع في <code dir="ltr">git diff</code>.
- **رسائل الفشل تحمل أدلّتها.** يظهر المحتوى المستلم أو الفرق الموحَّد مباشرةً.
- **CI يبقى صارمًا.** لا مفتاح تحديث، ومراجع بصيغة <code dir="ltr">LF</code>، ولا <code dir="ltr">.received</code> ملتزَم، مع تنقية المحتوى المتقلّب.

**التمرين:**

1. ثبِّت لقطة، ثم غيّر الكود بحيث يختلف المخرج وأعد التشغيل — واقرأ الفرق الموحَّد.
2. أعد التأسيس عبر <code dir="ltr">JENINNET_SNAPSHOT_UPDATE=1</code>، وافحص ملف <code dir="ltr">.verified</code> المتغيّر في <code dir="ltr">git diff</code>، ثم أزل المتغيّر.
3. اضبط <code dir="ltr">JENINNET_SNAPSHOT_UPDATE=0</code> وتأكد من فشل التوكيد من جديد، إثباتًا بأن القيمة <code dir="ltr">1</code> وحدها هي التي تختار الوضع.

</div>
