using BoxOfYellow.ConsoleMarkdownRenderer.Spectre.Styling;
using BoxOfYellow.ConsoleMarkdownRenderer.Spectre.Support;
using BoxOfYellow.ConsoleMarkdownRenderer.Spectre.Tests;
using BoxOfYellow.ConsoleMarkdownRenderer.Styling;
using BoxOfYellow.ConsoleMarkdownRenderer.Support;
using Spectre.Console;

namespace BoxOfYellow.ConsoleMarkdownRenderer.Tests;

[TestClass]
public class RuleHeaderStyleTests : TestBase
{
    [Timeout(TestTimeouts.Unit)]
    [TestMethod]
    public void Defaults_Are_Null()
    {
        var style = new RuleHeaderStyle();
        Assert.IsNull(style.Justification);
        Assert.IsNull(style.Foreground);
        Assert.IsNull(style.Border);
    }

    [Timeout(TestTimeouts.Unit)]
    [TestMethod]
    public void RuleHeaderStyle_Create_PreservesProperties()
    {
        var created = new RuleHeaderStyle(
            justification: TextJustification.Right,
            foreground: TextColor.Green, 
            border: RuleBorder.Double);

        TestUtilities.AssertTheseMatch(TextJustification.Right, created.Justification, shouldMatch: true);
        TestUtilities.AssertTheseMatch(TextColor.Green, created.Foreground, shouldMatch: true);
        TestUtilities.AssertTheseMatch(RuleBorder.Double, created.Border, shouldMatch: true);
    }

    [Timeout(TestTimeouts.Unit)]
    [TestMethod]
    public void Equals_Returns_True_For_Same_Instances()
    {
        var style1 = new RuleHeaderStyle(
            justification: TextJustification.Center,
            foreground: TextColor.Red,
            border: RuleBorder.Double);
        TestUtilities.AssertTheseMatch(style1, style1, shouldMatch: true);
    }

    [Timeout(TestTimeouts.Unit)]
    [TestMethod]
    public void Equals_Returns_True_For_Equivalent_Instances()
    {
        var style1 = new RuleHeaderStyle(
            justification: TextJustification.Center,
            foreground: TextColor.Red,
            border: RuleBorder.Double);
        var style2 = new RuleHeaderStyle(
            justification: TextJustification.Center,
            foreground: TextColor.Red,
            border: RuleBorder.Double);
        TestUtilities.AssertTheseMatch(style1, style2, shouldMatch: true);
    }

    [Timeout(TestTimeouts.Unit)]
    [TestMethod]
    public void Equals_Returns_True_For_Empty_Instances()
        => TestUtilities.AssertTheseMatch(new RuleHeaderStyle(), new RuleHeaderStyle(), shouldMatch: true);

    [Timeout(TestTimeouts.Unit)]
    [TestMethod]
    [DataRow(TextJustification.Center, NamedColor.Red  , RuleBorder.Double)]
    [DataRow(TextJustification.Left  , NamedColor.Red  , null)]
    [DataRow(null,                     NamedColor.Red  , null)]
    [DataRow(TextJustification.Center, NamedColor.Green, null)]
    [DataRow(TextJustification.Center, null            , null)]
    public void Equals_Returns_False_For_Difference(TextJustification? justification, NamedColor? foreground, RuleBorder? border)
    {
        TextColor? color =  foreground.HasValue ? TextColor.FromNamed(foreground.Value) : null;
        var style1 = new RuleHeaderStyle(TextJustification.Center, TextColor.Red);
        var style2 = new RuleHeaderStyle(justification, color, border);
        TestUtilities.AssertTheseMatch(style1, style2, shouldMatch: false);
    }

    [Timeout(TestTimeouts.Unit)]
    [TestMethod]
    public void TitleStyle_Defaults_To_No_Background_Or_Decoration()
    {
        IHeaderStyle rule = new RuleHeaderStyle(foreground: TextColor.Green);

        TestUtilities.AssertTheseMatch(TextColor.Green, rule.Foreground, shouldMatch: true);
        Assert.IsNull(rule.Background);
        TestUtilities.AssertTheseMatch(TextDecoration.None, rule.Decoration, shouldMatch: true);
    }

    [Timeout(TestTimeouts.Unit)]
    [TestMethod]
    [DataRow(true,  true,  true )]
    [DataRow(true,  false, false)]
    [DataRow(false, true,  false)]
    public void Equality_Includes_TitleStyle(bool background, bool decorated, bool shouldMatch)
    {
        var expected = new RuleHeaderStyle { Background = TextColor.Blue, Decoration = TextDecoration.Bold };
        var actual = new RuleHeaderStyle
        {
            Background = background ? TextColor.Blue : null,
            Decoration = decorated ? TextDecoration.Bold : TextDecoration.None,
        };

        TestUtilities.AssertTheseMatch(expected, actual, shouldMatch);
    }

    [Timeout(TestTimeouts.Unit)]
    [TestMethod]
    public void Can_Round_Trip_TitleStyle_Through_Spectre()
    {
        var style = new RuleHeaderStyle(foreground: TextColor.Green)
        {
            Background = TextColor.Blue,
            Decoration = TextDecoration.Bold | TextDecoration.Underline,
        };

        var spectre = style.ToSpectreHeaderStyle();
        Assert.AreEqual(Color.Blue, spectre.Background);
        Assert.AreEqual(Decoration.Bold | Decoration.Underline, spectre.Decoration);
        TestUtilities.AssertTheseMatch(style, spectre.ToHeaderStyle(), shouldMatch: true);
    }

    [Timeout(TestTimeouts.Unit)]
    [TestMethod]
    [DataRow(TextJustification.Center, NamedColor.Red  , RuleBorder.Double)]
    [DataRow(TextJustification.Left  , NamedColor.Red  , null)]
    [DataRow(null,                     NamedColor.Red  , null)]
    [DataRow(TextJustification.Center, NamedColor.Green, null)]
    [DataRow(TextJustification.Center, null            , null)]
    public void Can_Round_Trip_RuleHeaderStyle(TextJustification? justification, NamedColor? foreground, RuleBorder? border)
    {
        var style = new RuleHeaderStyle(
            justification,
            foreground.HasValue ? TextColor.FromNamed(foreground.Value) : null,
            border);
        
        var spectreStyle = style.ToSpectreHeaderStyle();
        var back = spectreStyle.ToHeaderStyle();

        TestUtilities.AssertTheseMatch(style, back, shouldMatch: true);
    }

    [Timeout(TestTimeouts.Unit)]
    [TestMethod]
    [DataRow(Justify.Center, nameof(Color.Red),   nameof(BoxBorder.Double))]
    [DataRow(Justify.Left,   nameof(Color.Red),   null)]
    [DataRow(null,           nameof(Color.Red),   null)]
    [DataRow(Justify.Center, nameof(Color.Green), null)]
    [DataRow(Justify.Center, null               , null)]
    public void Can_Round_Trip_SpectreRuleHeaderStyle(Justify? justification, string? foreground, string? borderName)
    {
        var style = new SpectreRuleHeaderStyle(
            justification,
            string.IsNullOrEmpty(foreground) ? null : Color.FromName(foreground),
            string.IsNullOrEmpty(borderName) ? null : Mappings.BoxBorders.NameMap.Forward.GetValueOrDefault(borderName));

        var headerStyle = style.ToHeaderStyle();
        var back = headerStyle.ToSpectreHeaderStyle();

        TestUtilities.AssertTheseMatch(style, back, shouldMatch: true);
    }
}
