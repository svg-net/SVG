using NUnit.Framework;
using System.Drawing;
using System.IO;
using System.Xml;

namespace Svg.UnitTests
{
    [TestFixture]
    public class SvgTextTests : SvgTestHelper
    {
        [Test]
        public void TextPropertyAffectsSvgOutput()
        {
            var document = new SvgDocument();
            document.Children.Add(new SvgText { Text = "test1" });
            using (var stream = new MemoryStream())
            {
                document.Write(stream);
                stream.Position = 0;

                var xmlDoc = new XmlDocument();
                xmlDoc.XmlResolver = new SvgDtdResolver();
                xmlDoc.Load(stream);
                Assert.AreEqual("test1", xmlDoc.DocumentElement.FirstChild.InnerText);
            }
        }

        /// <summary>
        /// Test related to bug #473.
        /// We check if changing a coordinate invalidate the cache.
        /// We doing this indirectly by checking the Bound property, which uses the cache.
        /// The Bound coordinates must be updated after adding a X and a Y
        /// </summary>
        [Test]
        public void ChangingCoordinatesInvalidatePathCache()
        {
            SvgText text = new SvgText();
            text.Text = "Test invalidate cache";
            float origX = text.Bounds.X;
            float origY = text.Bounds.Y;
            text.X.Add(100);
            text.Y.Add(100);

            Assert.AreNotEqual(origX, text.Bounds.X);
            Assert.AreNotEqual(origY, text.Bounds.Y);
        }

        /// <summary>
        /// 
        /// </summary>
        [Test]
        public void TestWritesCoordinatesForCollectionSet()
        {
            SvgText text = new SvgText();
            text.Text = "Test coordinates";
            text.X = new SvgUnitCollection { 20 };
            text.Y = new SvgUnitCollection { 30 };
            text.Dx = new SvgUnitCollection { 40 };
            text.Dy = new SvgUnitCollection { 50 };

            var xml = text.GetXML();
            Assert.IsTrue(xml.Contains("x=\"20\""));
            Assert.IsTrue(xml.Contains("y=\"30\""));
            Assert.IsTrue(xml.Contains("dx=\"40\""));
            Assert.IsTrue(xml.Contains("dy=\"50\""));
        }

        /// <summary>
        /// 
        /// </summary>
        [Test]
        public void TestWritesCoordinatesForCollectionChange()
        {
            SvgText text = new SvgText();
            text.Text = "Test coordinates";
            text.X.Add(20);
            text.Y.Add(30);
            text.Dx.Add(40);
            text.Dy.Add(50);

            var xml = text.GetXML();
            Assert.IsTrue(xml.Contains("x=\"20\""));
            Assert.IsTrue(xml.Contains("y=\"30\""));
            Assert.IsTrue(xml.Contains("dx=\"40\""));
            Assert.IsTrue(xml.Contains("dy=\"50\""));
        }

        [Test]
        public void TestUpdateCoordinatesForCollectionChange()
        {
            SvgText text = new SvgText()
            {
                Text = "Test coordinates",
                X = { 10 },
                Y = { 10 },
                Dx = { 10 },
                Dy = { 10 },
            };

            text.X = new SvgUnitCollection() { 20 };
            text.Y = new SvgUnitCollection() { 30 };
            text.Dx = new SvgUnitCollection() { 40 };
            text.Dy = new SvgUnitCollection() { 50 };

            var xml = text.GetXML();
            Assert.IsTrue(xml.Contains("x=\"20\""));
            Assert.IsTrue(xml.Contains("y=\"30\""));
            Assert.IsTrue(xml.Contains("dx=\"40\""));
            Assert.IsTrue(xml.Contains("dy=\"50\""));
        }

#if !NO_SDC
        private static SvgDocument ParseText(string content)
        {
            return SvgDocument.FromSvg<SvgDocument>(
                "<svg xmlns='http://www.w3.org/2000/svg' width='240' height='48'>" +
                "<text x='8' y='32' font-family='Arial' font-size='24'>" +
                content + "</text></svg>");
        }

        private bool RenderingsAreEqual(Bitmap actual, Bitmap expected)
        {
            var equal = ImagesAreEqual(actual, expected, out _, out var diff);
            diff?.Dispose();
            return equal;
        }

        [TestCase("F<title>Fannix</title>",
            "F", "FFannix")]
        [TestCase("A<title>Hidden</title><tspan>B<title>Nested</title></tspan><desc>Ignored</desc>",
            "A<tspan>B</tspan>", "A")]
        [TestCase("A<title>Hidden</title>B",
            "AB", "AHiddenB")]
        public void DescriptiveElementsDoNotAffectTextRendering(
            string content, string expected, string unexpected)
        {
            using (var actual = ParseText(content).Draw())
            using (var control = ParseText(expected).Draw())
            using (var negative = ParseText(unexpected).Draw())
            using (var blank = ParseText(string.Empty).Draw())
            {
                Assert.IsTrue(RenderingsAreEqual(actual, control));
                Assert.IsFalse(RenderingsAreEqual(actual, negative));
                Assert.IsFalse(RenderingsAreEqual(actual, blank));
            }
        }

        [Test]
        public void DescriptiveElementsPreserveXmlWithoutAddingTextGeometry()
        {
            var document = ParseText("<title>Hidden</title><desc>Ignored</desc>");
            var text = (SvgText)document.Children[0];

            Assert.AreEqual(0, text.Path(null).PointCount);

            var xml = new XmlDocument { XmlResolver = null };
            xml.LoadXml(text.GetXML());

            Assert.AreEqual("Hidden",
                xml.SelectSingleNode("//*[local-name()='title']")?.InnerText);
            Assert.AreEqual("Ignored",
                xml.SelectSingleNode("//*[local-name()='desc']")?.InnerText);
        }
#endif
    }
}
