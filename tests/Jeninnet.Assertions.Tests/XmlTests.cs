//
// Copyright (c) Jeninnet.
// Part of the Jeninnet Platform.
// Repository: https://github.com/TarekNajem04/Jeninnet.Assertions/
// Licensed under the MIT License.
//
namespace Jeninnet.Assertions.Tests;

[TestClass]
public class XmlTests {
    private const string CATALOG = """<root><child id="1">text</child></root>""";

    [TestMethod]
    public void XDocument_RootAndElement() {
        var doc = XDocument.Parse(CATALOG);
        doc.Should().HaveRoot("root").Which.Should().HaveElement("child");
    }

    [TestMethod]
    public void XDocument_HaveElement_FailsForMissing() {
        var doc = XDocument.Parse(CATALOG);
        var ex = Assert.ThrowsExactly<AssertionFailedException>(() => doc.Should().HaveElement("missing"));
        Assert.AreEqual("Expected doc to have element 'missing', but it was not found.", ex.Message);
    }

    [TestMethod]
    public void XDocument_HaveElement_OccurrenceMessagesCoverEveryConstraint() {
        var two = XDocument.Parse("<root><child/><child/></root>");
        var one = XDocument.Parse("<root><child/></root>");
        var four = XDocument.Parse("<root><child/><child/><child/><child/></root>");

        var once = Assert.ThrowsExactly<AssertionFailedException>(() => two.Should().HaveElement("child", Exactly.Once()));
        Assert.Contains("child", once.Message);

        var exactlyTwice = Assert.ThrowsExactly<AssertionFailedException>(() => one.Should().HaveElement("child", Exactly.Twice()));
        Assert.Contains("child", exactlyTwice.Message);

        var atLeastThrice = Assert.ThrowsExactly<AssertionFailedException>(() => two.Should().HaveElement("child", AtLeast.Thrice()));
        Assert.Contains("child", atLeastThrice.Message);

        var atMostOnce = Assert.ThrowsExactly<AssertionFailedException>(() => two.Should().HaveElement("child", AtMost.Once()));
        Assert.Contains("child", atMostOnce.Message);

        var between = Assert.ThrowsExactly<AssertionFailedException>(
            () => four.Should().HaveElement("child", new OccurrenceConstraint(1, 3, "between once and thrice")));
        Assert.Contains("child", between.Message);
    }

    [TestMethod]
    public void XElement_ValueAndAttribute() {
        var doc = XDocument.Parse(CATALOG);
        doc.Should().HaveElement("child").Which.Should().HaveValue("text").And.HaveAttributeWithValue("id", "1");
        doc.Should().HaveElement("child").Which.Should().HaveAttribute("id").Which.Should().HaveValue("1");
    }

    [TestMethod]
    public void XElement_BeEquivalentTo_RejectsNullConfiguration() {
        var element = XElement.Parse("<root/>");
        Assert.ThrowsExactly<ArgumentNullException>(() => element.Should().BeEquivalentTo(element, config: null!));
    }

    [TestMethod]
    public void XDocument_BeEquivalentTo() {
        var first = XDocument.Parse(CATALOG);
        var second = XDocument.Parse(CATALOG);
        first.Should().BeEquivalentTo(second);

        var changed = XDocument.Parse("""<root><child id="2">text</child></root>""");
        var ex = Assert.ThrowsExactly<AssertionFailedException>(() => first.Should().BeEquivalentTo(changed));
        Assert.Contains("to be equivalent", ex.Message);
    }

    [TestMethod]
    public void ClassicXml_ElementAttributeValue() {
        var doc = new XmlDocument();
        doc.LoadXml("""<root><child id="1">text</child></root>""");
        doc.Should().HaveElement("child").Which.Should().HaveValue("text");
        doc.Should().HaveElement("child").Which.Should().HaveAttribute("id").Which.Value.Should().Be("1");

        var ex = Assert.ThrowsExactly<AssertionFailedException>(() => doc.Should().HaveElement("missing"));
        Assert.AreEqual("Expected doc to have element 'missing', but it was not found.", ex.Message);
    }

    [TestMethod]
    public void ClassicXml_BeEquivalentTo() {
        var first = new XmlDocument();
        first.LoadXml(CATALOG);
        var second = new XmlDocument();
        second.LoadXml(CATALOG);
        first.Should().BeEquivalentTo(second);

        var changed = new XmlDocument();
        changed.LoadXml("""<root><child id="2">text</child></root>""");
        var ex = Assert.ThrowsExactly<AssertionFailedException>(() => first.Should().BeEquivalentTo(changed));
        Assert.Contains("to be equivalent", ex.Message);
    }

    [TestMethod]
    public void XElement_NotHaveElementAndAttribute() {
        var element = XElement.Parse(CATALOG);
        element.Should().NotHaveElement("missing");
        element.Should().NotHaveAttribute("missing");

        var elementEx = Assert.ThrowsExactly<AssertionFailedException>(() => element.Should().NotHaveElement("child"));
        Assert.AreEqual("Expected element not to have element 'child', but it was found.", elementEx.Message);

        var child = element.Should().HaveElement("child").Which;
        var attributeEx = Assert.ThrowsExactly<AssertionFailedException>(() => child.Should().NotHaveAttribute("id"));
        Assert.AreEqual("Expected child not to have attribute 'id', but it was found.", attributeEx.Message);
    }

    [TestMethod]
    public void XElement_XNameOverloads_MatchQualifiedNames() {
        var element = XElement.Parse("""<root xmlns:part="urn:example"><part:child part:id="1">text</part:child></root>""");
        var name = XNamespace.Get("urn:example") + "child";
        element.Should().HaveElement(name).Which.Should().HaveValue("text");
        element.Should().NotHaveElement(XNamespace.Get("urn:other") + "child");

        var attributeName = XNamespace.Get("urn:example") + "id";
        element.Should().HaveElement(name).Which.Should().HaveAttribute(attributeName).Which.Should().HaveValue("1");
        element.Should().HaveElement(name).Which.Should().NotHaveAttribute(XNamespace.Get("urn:other") + "id");
    }

    [TestMethod]
    public void XElement_ElementWithValue_PassAndFail() {
        var element = XElement.Parse(CATALOG);
        element.Should().HaveElementWithValue("child", "text").Which.Should().HaveAttributeWithValue("id", "1");
        element.Should().NotHaveElementWithValue("child", "other");

        var ex = Assert.ThrowsExactly<AssertionFailedException>(() => element.Should().HaveElementWithValue("child", "other"));
        Assert.AreEqual("Expected element to have element 'child' with value 'other', but found 'text'.", ex.Message);

        var notEx = Assert.ThrowsExactly<AssertionFailedException>(() => element.Should().NotHaveElementWithValue("child", "text"));
        Assert.AreEqual("Expected element not to have element 'child' with value 'text', but found it.", notEx.Message);
    }

    [TestMethod]
    public void XElement_AttributeWithValue_PassAndFail() {
        var element = XElement.Parse(CATALOG);
        var child = element.Should().HaveElement("child").Which;
        child.Should().HaveAttributeWithValue("id", "1");
        child.Should().NotHaveAttributeWithValue("id", "2");

        var ex = Assert.ThrowsExactly<AssertionFailedException>(() => child.Should().HaveAttributeWithValue("id", "2"));
        Assert.AreEqual("Expected child to have attribute 'id' with value '2', but found '1'.", ex.Message);
    }

    [TestMethod]
    public void XAttribute_BeAndNotBe_PassAndFail() {
        var attribute = XElement.Parse(CATALOG).Should().HaveElement("child").Which.Should().HaveAttribute("id").Which;
        attribute.Should().Be(new XAttribute("id", "1"));
        attribute.Should().NotBe(new XAttribute("id", "2"));

        var be = Assert.ThrowsExactly<AssertionFailedException>(() => attribute.Should().Be(new XAttribute("id", "2")));
        Assert.AreEqual("Expected attribute to be id=\"2\", but found id=\"1\".", be.Message);

        var notBe = Assert.ThrowsExactly<AssertionFailedException>(() => attribute.Should().NotBe(new XAttribute("id", "1")));
        Assert.AreEqual("Expected attribute not to be id=\"1\", but found id=\"1\".", notBe.Message);
    }

    [TestMethod]
    public void XElement_ElementOccurrences_PassAndFail() {
        var element = XElement.Parse("<root><child>a</child><child>b</child></root>");
        element.Should().HaveElement("child", Exactly.Twice()).Which.Should().HaveCount(2);
        element.Should().HaveElement("child", AtLeast.Once());
        element.Should().HaveElement("child", Exactly.Times(2));

        var ex = Assert.ThrowsExactly<AssertionFailedException>(() => element.Should().HaveElement("child", Exactly.Once()));
        Assert.AreEqual("Expected element to have element 'child' exactly once, but found 2.", ex.Message);
    }

    [TestMethod]
    public void XElement_Namespaces_PassAndFail() {
        var element = XElement.Parse("""<root xmlns:part="urn:example"><part:child part:id="1">text</part:child></root>""");
        element.Should().HaveElementWithNamespace("child", "urn:example").Which.Should().HaveValue("text");
        element.Should().HaveElementWithNamespace("child", "urn:example").Which.Should().HaveAttributeWithNamespace("id", "urn:example");

        var ex = Assert.ThrowsExactly<AssertionFailedException>(() => element.Should().HaveElementWithNamespace("child", "urn:other"));
        Assert.AreEqual("Expected element to have element 'child' in namespace 'urn:other', but it was not found.", ex.Message);
    }

    [TestMethod]
    public void XElement_InnerText_PassAndFail() {
        var element = XElement.Parse("<root>one<child>two</child>three</root>");
        element.Should().HaveInnerText("onetwothree");
        element.Should().NotHaveInnerText("other");

        var ex = Assert.ThrowsExactly<AssertionFailedException>(() => element.Should().HaveInnerText("other"));
        Assert.AreEqual("Expected element to have inner text 'other', but found 'onetwothree'.", ex.Message);

        var notEx = Assert.ThrowsExactly<AssertionFailedException>(() => element.Should().NotHaveInnerText("onetwothree"));
        Assert.AreEqual("Expected element not to have inner text 'onetwothree', but found it.", notEx.Message);
    }

    [TestMethod]
    public void XElement_BeNotBeAndEquivalence() {
        var element = XElement.Parse(CATALOG);
        var same = XElement.Parse(CATALOG);
        var changed = XElement.Parse("""<root><child id="2">text</child></root>""");
        element.Should().Be(same);
        element.Should().NotBe(changed);
        element.Should().BeEquivalentTo(same);
        element.Should().NotBeEquivalentTo(changed);

        var beEx = Assert.ThrowsExactly<AssertionFailedException>(() => element.Should().Be(changed));
        Assert.Contains("Expected element to be", beEx.Message);

        var notBeEx = Assert.ThrowsExactly<AssertionFailedException>(() => element.Should().NotBe(same));
        Assert.Contains("Expected element not to be", notBeEx.Message);

        var notEquivalentEx = Assert.ThrowsExactly<AssertionFailedException>(() => element.Should().NotBeEquivalentTo(same));
        Assert.Contains("not to be equivalent", notEquivalentEx.Message);
    }

    [TestMethod]
    public void XDocument_RootElementOccurrencesAndNamespaces() {
        var doc = XDocument.Parse("""<root xmlns:part="urn:example"><part:child>one</part:child><part:child>two</part:child></root>""");
        doc.Should().HaveRoot(XNamespace.None + "root");
        doc.Should().HaveElementWithNamespace("child", "urn:example");
        doc.Should().HaveElement(XNamespace.Get("urn:example") + "child", Exactly.Twice()).Which.Should().HaveCount(2);
        doc.Should().HaveElementWithValue(XNamespace.Get("urn:example") + "child", "two");
        doc.Should().NotHaveElementWithValue(XNamespace.Get("urn:example") + "child", "three");
        doc.Should().NotHaveElement(XNamespace.Get("urn:other") + "child");

        var ex = Assert.ThrowsExactly<AssertionFailedException>(() => doc.Should().HaveRoot(XNamespace.Get("urn:example") + "root"));
        Assert.AreEqual("Expected doc to have root '{urn:example}root', but it was not found.", ex.Message);
    }

    [TestMethod]
    public void XDocument_BeNotBeInnerTextAndEquivalence() {
        var doc = XDocument.Parse(CATALOG);
        var same = XDocument.Parse(CATALOG);
        var changed = XDocument.Parse("""<root><child id="2">text</child></root>""");
        doc.Should().Be(same);
        doc.Should().NotBe(changed);
        doc.Should().HaveInnerText("text");
        doc.Should().NotHaveInnerText("other");
        doc.Should().NotBeEquivalentTo(changed);

        var notBeEx = Assert.ThrowsExactly<AssertionFailedException>(() => doc.Should().NotBe(same));
        Assert.Contains("Expected doc not to be", notBeEx.Message);
    }

    [TestMethod]
    public void ClassicXml_NegativesValuesNamespacesAndEquality() {
        var doc = new XmlDocument();
        doc.LoadXml("""<root xmlns:part="urn:example"><part:child part:id="1">text</part:child></root>""");
        doc.Should().NotHaveElement("missing");
        doc.Should().HaveElementWithValue("part:child", "text");
        doc.Should().NotHaveElementWithValue("part:child", "other");
        doc.Should().HaveElementWithNamespace("child", "urn:example");
        doc.Should().HaveElement("part:child").Which.Should().HaveAttributeWithValue("part:id", "1");
        doc.Should().HaveElement("part:child").Which.Should().NotHaveAttributeWithValue("part:id", "2");
        doc.Should().HaveElement("part:child").Which.Should().HaveAttributeWithNamespace("id", "urn:example");
        doc.Should().HaveInnerText("text");
        doc.Should().NotHaveInnerText("other");

        var same = new XmlDocument();
        same.LoadXml("""<root xmlns:part="urn:example"><part:child part:id="1">text</part:child></root>""");
        var changed = new XmlDocument();
        changed.LoadXml("""<root xmlns:part="urn:example"><part:child part:id="2">text</part:child></root>""");
        doc.Should().Be(same);
        doc.Should().NotBe(changed);
        doc.Should().NotBeEquivalentTo(changed);

        var notEx = Assert.ThrowsExactly<AssertionFailedException>(() => doc.Should().NotHaveElement("part:child"));
        Assert.AreEqual("Expected doc not to have element 'part:child', but it was found.", notEx.Message);
    }

    [TestMethod]
    public void XDocument_NullAndArgumentGuards() {
        var doc = XDocument.Parse("""<root id="1">text</root>""");
        XDocument? missing = null;

        missing.Should().BeNull();
        var beNull = Assert.ThrowsExactly<AssertionFailedException>(() => doc.Should().BeNull());
        Assert.AreEqual("Expected doc to be null, but it was not null.", beNull.Message);

        doc.Should().NotBeNull();
        var notBeNull = Assert.ThrowsExactly<AssertionFailedException>(() => missing.Should().NotBeNull());
        Assert.AreEqual("Expected missing not to be null, but found null.", notBeNull.Message);

        Assert.ThrowsExactly<ArgumentNullException>(() => doc.Should().HaveRoot((string)null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => doc.Should().HaveRoot((XName)null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => doc.Should().HaveAttribute((string)null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => doc.Should().HaveAttribute((XName)null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => doc.Should().HaveAttributeWithValue((string)null!, "1"));
        Assert.ThrowsExactly<ArgumentNullException>(() => doc.Should().HaveAttributeWithValue((XName)null!, "1"));
        Assert.ThrowsExactly<ArgumentNullException>(() => doc.Should().NotHaveAttribute((string)null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => doc.Should().HaveNamespace(null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => doc.Should().HaveElement((string)null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => doc.Should().HaveElement((XName)null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => doc.Should().NotHaveElement((string)null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => doc.Should().NotHaveElement((XName)null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => doc.Should().HaveElementWithNamespace(null!, "urn:example"));
        Assert.ThrowsExactly<ArgumentNullException>(() => doc.Should().HaveElementWithNamespace("child", null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => doc.Should().BeEquivalentTo(doc, config: null!));
    }

    [TestMethod]
    public void XDocument_MissingParts_FailureMessages() {
        var doc = XDocument.Parse("""<root id="1"><child>text</child></root>""");

        var missingAttribute = Assert.ThrowsExactly<AssertionFailedException>(() => doc.Should().HaveAttribute("missing"));
        Assert.AreEqual("Expected doc to have attribute 'missing', but it was not found.", missingAttribute.Message);

        var wrongAttributeValue = Assert.ThrowsExactly<AssertionFailedException>(() => doc.Should().HaveAttributeWithValue("id", "2"));
        Assert.AreEqual("Expected doc to have attribute 'id' with value '2', but found '1'.", wrongAttributeValue.Message);

        var attributePresent = Assert.ThrowsExactly<AssertionFailedException>(() => doc.Should().NotHaveAttribute("id"));
        Assert.AreEqual("Expected doc not to have attribute 'id', but it was found.", attributePresent.Message);

        var wrongValue = Assert.ThrowsExactly<AssertionFailedException>(() => doc.Should().HaveValue("other"));
        Assert.AreEqual("Expected doc to have value 'other', but found 'text'.", wrongValue.Message);

        var wrongNamespace = Assert.ThrowsExactly<AssertionFailedException>(() => doc.Should().HaveNamespace("urn:other"));
        Assert.AreEqual("Expected doc to have namespace 'urn:other', but found ''.", wrongNamespace.Message);

        var missingQualifiedElement = Assert.ThrowsExactly<AssertionFailedException>(
            () => doc.Should().HaveElement(XNamespace.Get("urn:example") + "child"));
        Assert.AreEqual("Expected doc to have element '{urn:example}child', but it was not found.", missingQualifiedElement.Message);

        var elementPresent = Assert.ThrowsExactly<AssertionFailedException>(() => doc.Should().NotHaveElement("child"));
        Assert.AreEqual("Expected doc not to have element 'child', but it was found.", elementPresent.Message);

        var wrongElementValue = Assert.ThrowsExactly<AssertionFailedException>(() => doc.Should().HaveElementWithValue("child", "other"));
        Assert.AreEqual("Expected doc to have element 'child' with value 'other', but found 'text'.", wrongElementValue.Message);

        var forbiddenValue = Assert.ThrowsExactly<AssertionFailedException>(() => doc.Should().NotHaveElementWithValue("child", "text"));
        Assert.AreEqual("Expected doc not to have element 'child' with value 'text', but found it.", forbiddenValue.Message);

        var wrongInnerText = Assert.ThrowsExactly<AssertionFailedException>(() => doc.Should().HaveInnerText("other"));
        Assert.AreEqual("Expected doc to have inner text 'other', but found 'text'.", wrongInnerText.Message);

        var forbiddenInnerText = Assert.ThrowsExactly<AssertionFailedException>(() => doc.Should().NotHaveInnerText("text"));
        Assert.AreEqual("Expected doc not to have inner text 'text', but found it.", forbiddenInnerText.Message);

        var notBe = Assert.ThrowsExactly<AssertionFailedException>(() =>
            doc.Should().Be(XDocument.Parse("""<root id="2"><child>text</child></root>""")));
        Assert.Contains("Expected doc to be", notBe.Message);
        Assert.Contains("but found", notBe.Message);

        var equivalent = Assert.ThrowsExactly<AssertionFailedException>(() => doc.Should().NotBeEquivalentTo(doc));
        Assert.Contains("not to be equivalent", equivalent.Message);

        doc.Should().BeEquivalentTo(
            XDocument.Parse("""<root id="1"><child>text</child></root>"""),
            options => options.IgnoringComments());
    }

    [TestMethod]
    public void ClassicXml_Node_FailurePaths() {
        var document = new XmlDocument();
        document.LoadXml("""<root id="1"><child>text</child></root>""");
        XmlNode node = document.DocumentElement!;
        XmlNode? missing = null;

        missing.Should().BeNull();
        var beNull = Assert.ThrowsExactly<AssertionFailedException>(() => node.Should().BeNull());
        Assert.AreEqual("Expected node to be null, but it was not null.", beNull.Message);
        var notBeNull = Assert.ThrowsExactly<AssertionFailedException>(() => missing.Should().NotBeNull());
        Assert.AreEqual("Expected missing not to be null, but found null.", notBeNull.Message);

        var elementValue = Assert.ThrowsExactly<AssertionFailedException>(() => node.Should().HaveElementWithValue("child", "wrong"));
        Assert.AreEqual("Expected node to have element 'child' with value 'wrong', but found 'text'.", elementValue.Message);

        var forbiddenValue = Assert.ThrowsExactly<AssertionFailedException>(() => node.Should().NotHaveElementWithValue("child", "text"));
        Assert.AreEqual("Expected node not to have element 'child' with value 'text', but found it.", forbiddenValue.Message);

        node.Should().NotHaveAttribute("missing");
        var attributePresent = Assert.ThrowsExactly<AssertionFailedException>(() => node.Should().NotHaveAttribute("id"));
        Assert.AreEqual("Expected node not to have attribute 'id', but it was found.", attributePresent.Message);

        var wrongAttribute = Assert.ThrowsExactly<AssertionFailedException>(() => node.Should().HaveAttributeWithValue("id", "2"));
        Assert.AreEqual("Expected node to have attribute 'id' with value '2', but found '1'.", wrongAttribute.Message);

        var forbiddenAttribute = Assert.ThrowsExactly<AssertionFailedException>(() => node.Should().NotHaveAttributeWithValue("id", "1"));
        Assert.AreEqual("Expected node not to have attribute 'id' with value '1', but found it.", forbiddenAttribute.Message);

        var wrongValue = Assert.ThrowsExactly<AssertionFailedException>(() => node.Should().HaveValue("wrong"));
        Assert.AreEqual("Expected node to have value 'wrong', but found 'text'.", wrongValue.Message);

        var wrongText = Assert.ThrowsExactly<AssertionFailedException>(() => node.Should().HaveInnerText("wrong"));
        Assert.AreEqual("Expected node to have inner text 'wrong', but found 'text'.", wrongText.Message);

        var forbiddenText = Assert.ThrowsExactly<AssertionFailedException>(() => node.Should().NotHaveInnerText("text"));
        Assert.AreEqual("Expected node not to have inner text 'text', but found it.", forbiddenText.Message);

        var otherDocument = new XmlDocument();
        otherDocument.LoadXml("""<root id="2"><child>text</child></root>""");
        XmlNode other = otherDocument.DocumentElement!;
        var be = Assert.ThrowsExactly<AssertionFailedException>(() => node.Should().Be(other));
        Assert.Contains("Expected node to be <root id=\"2\"><child>text</child></root>", be.Message);
        Assert.Contains("but found <root id=\"1\"><child>text</child></root>", be.Message);

        var notBe = Assert.ThrowsExactly<AssertionFailedException>(() => node.Should().NotBe(node));
        Assert.Contains("Expected node not to be", notBe.Message);
    }

    [TestMethod]
    public void XElement_XNameAttributeOverloads() {
        var element = XElement.Parse("""<root xmlns:part="urn:example"><child part:id="1">text</child></root>""");
        var child = element.Should().HaveElement("child").Which;
        var name = XNamespace.Get("urn:example") + "id";

        child.Should().HaveAttributeWithValue(name, "1");
        child.Should().NotHaveAttributeWithValue(name, "2");

        var wrongValue = Assert.ThrowsExactly<AssertionFailedException>(() => child.Should().HaveAttributeWithValue(name, "2"));
        Assert.AreEqual("Expected child to have attribute '{urn:example}id' with value '2', but found '1'.", wrongValue.Message);

        var present = Assert.ThrowsExactly<AssertionFailedException>(() => child.Should().NotHaveAttribute(name));
        Assert.AreEqual("Expected child not to have attribute '{urn:example}id', but it was found.", present.Message);
    }

    [TestMethod]
    public void XElement_XNameElementOverloads() {
        var element = XElement.Parse("""<root xmlns:part="urn:example"><part:child>text</part:child></root>""");
        var name = XNamespace.Get("urn:example") + "child";

        element.Should().HaveElement(name, Exactly.Once());
        element.Should().HaveElementWithValue(name, "text");
        element.Should().NotHaveElementWithValue(name, "wrong");

        var forbidden = Assert.ThrowsExactly<AssertionFailedException>(() => element.Should().NotHaveElementWithValue(name, "text"));
        Assert.AreEqual("Expected element not to have element '{urn:example}child' with value 'text', but found it.", forbidden.Message);
    }

    [TestMethod]
    public void XAttribute_NullChecks() {
        XAttribute? missing = null;
        var attribute = new XAttribute("id", "1");

        missing.Should().BeNull();
        var beNull = Assert.ThrowsExactly<AssertionFailedException>(() => attribute.Should().BeNull());
        Assert.AreEqual("Expected attribute to be null, but it was not null.", beNull.Message);

        attribute.Should().NotBeNull();
        var notBeNull = Assert.ThrowsExactly<AssertionFailedException>(() => missing.Should().NotBeNull());
        Assert.AreEqual("Expected missing not to be null, but found null.", notBeNull.Message);
    }
}
