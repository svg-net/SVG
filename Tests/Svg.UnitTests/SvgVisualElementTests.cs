using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using Moq;
using NUnit.Framework;

namespace Svg.UnitTests
{
    public class SvgVisualElementTests
    {
        [Test]
        public void TestSmoothingModeRestoreForGraphics()
        {
            var visualElementMock = new Mock<SvgVisualElement>();
            visualElementMock.Setup(_ => _.Attributes).CallBase();

            var visualElement = visualElementMock.Object;
            visualElement.ShapeRendering = SvgShapeRendering.Auto;

            var g = Graphics.FromHwnd(IntPtr.Zero);
            var renderer = SvgRenderer.FromGraphics(g);

            g.SmoothingMode = SmoothingMode.AntiAlias;

            visualElement.RenderElement(renderer);

            Assert.That(g.SmoothingMode, Is.EqualTo(SmoothingMode.AntiAlias));
        }

        [Test]
        public void TestSmoothingModeRestoreForCustomRenderer()
        {
            var visualElementMock = new Mock<SvgVisualElement>();
            visualElementMock.Setup(_ => _.Attributes).CallBase();

            var visualElement = visualElementMock.Object;
            visualElement.ShapeRendering = SvgShapeRendering.Auto;

            var renderer = Mock.Of<ISvgRenderer>(_ => _.Transform == new Matrix());

            renderer.SmoothingMode = SmoothingMode.HighQuality;

            visualElement.RenderElement(renderer);

            Assert.That(renderer.SmoothingMode, Is.EqualTo(SmoothingMode.HighQuality));
        }

        [TestCase("0", 80)]
        [TestCase("0,0", 80)]
        [TestCase("none", 80)]
        [TestCase("10", 40)]
        public void TestStrokeDashArrayOfZerosIsSolid(string dashArray, int expectedPixels)
        {
            var document = SvgDocument.FromSvg<SvgDocument>(
                "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"20\">" +
                $"<path d=\"M10 10H90\" stroke=\"black\" stroke-width=\"4\" stroke-dasharray=\"{dashArray}\" shape-rendering=\"crispEdges\"/></svg>");

            using (var bitmap = document.Draw())
            {
                var painted = Enumerable.Range(0, bitmap.Width).Count(x => bitmap.GetPixel(x, 10).A > 0);
                Assert.That(painted, Is.EqualTo(expectedPixels).Within(1));
            }
        }
    }
}
