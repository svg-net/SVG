using NUnit.Framework;

namespace Svg.UnitTests
{
    [TestFixture]
    public class SvgFontManagerTests
    {
        [TestCase("SERIF")]
        [TestCase("SANS-SERIF")]
        [SetCulture("tr-TR")]
        public void GenericFontNamesIgnoreCurrentCulture(string name)
        {
            using (var manager = new SvgFontManager())
            {
                Assert.IsNotNull(manager.FindFont(name));
            }
        }
    }
}
