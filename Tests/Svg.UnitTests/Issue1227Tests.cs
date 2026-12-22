using System.Drawing;
using System.Xml;
using NUnit.Framework;

namespace Svg.UnitTests
{
    [TestFixture]
    public class Issue1227Tests
    {
        [TestCase("<svg xmlns='http://www.w3.org/2000/svg' width='16' height='16' viewBox='0 0 16 16'><rect width='16' height='16' fill='white'/><rect width='16' height='16' fill='hsla(120,100%,25%,0.5)'/></svg>", 8, 8, 127, 191, 127)]
        [TestCase("<svg xmlns='http://www.w3.org/2000/svg' width='16' height='16' viewBox='0 0 16 16'><style>svg &gt; rect.sample { fill: #008000 }</style><path fill='white' d='M0 0h16v16H0z'/><rect class='sample' x='2' y='2' width='12' height='12'/></svg>", 8, 8, 0, 128, 0)]
        [TestCase("<svg xmlns='http://www.w3.org/2000/svg' width='16' height='16' viewBox='0 0 16 16'><rect width='16' height='16' fill='white'/><defs><clipPath id='c' clipPathUnits='userSpaceOnUse' transform='translate(8 0)'><rect width='8' height='16'/></clipPath></defs><rect width='16' height='16' fill='#008000' clip-path='url(#c)'/></svg>", 4, 8, 255, 255, 255)]
        [TestCase("<svg xmlns='http://www.w3.org/2000/svg' width='16' height='16' viewBox='0 0 16 16'><rect width='16' height='16' fill='white'/><defs><clipPath id='c' clipPathUnits='userSpaceOnUse' transform='translate(8 0)'><rect width='8' height='16'/></clipPath></defs><rect width='16' height='16' fill='#008000' clip-path='url(#c)'/></svg>", 12, 8, 0, 128, 0)]
        public void DrawsExpectedPixel(string source, int x, int y, int red, int green, int blue)
        {
            var xml = new XmlDocument { XmlResolver = null };
            xml.LoadXml(source);
            var document = SvgDocument.Open(xml);
            using var bitmap = document.Draw(16, 16);

            Assert.AreEqual(Color.FromArgb(red, green, blue), bitmap.GetPixel(x, y));
        }
    }
}
