using BoxOfYellow.ConsoleMarkdownRenderer.Spectre.Styling;
using BoxOfYellow.ConsoleMarkdownRenderer.Spectre.Support;
using Spectre.Console;

namespace BoxOfYellow.ConsoleMarkdownRenderer.Spectre.Tests;

[TestClass]
public class SpectreRuleHeaderStyleTests
{
    [Timeout(TestTimeouts.Unit)]
    [TestMethod]
    public void Defaults_Are_Null()
    {
        var style = new SpectreRuleHeaderStyle();
        Assert.IsNull(style.Justification);
        Assert.IsNull(style.Foreground);
        Assert.IsNull(style.Border);
    }

    [Timeout(TestTimeouts.Unit)]
    [TestMethod]
    public void SpectreRuleHeaderStyle_Create_PreservesProperties()
    {
        var created = new SpectreRuleHeaderStyle(
            justification: Justify.Right,
            foreground: Color.Green, 
            border: BoxBorder.Double);

        TestUtilities.AssertTheseMatch(Justify.Right, created.Justification, shouldMatch: true);
        TestUtilities.AssertTheseMatch(Color.Green, created.Foreground, shouldMatch: true);
        TestUtilities.AssertTheseMatch(BoxBorder.Double, created.Border, shouldMatch: true);
    }

    [Timeout(TestTimeouts.Unit)]
    [TestMethod]
    public void Equals_Returns_True_For_Same_Instances()
    {
        var style1 = new SpectreRuleHeaderStyle(
            justification: Justify.Center,
            foreground: Color.Red,
            border: BoxBorder.Double);
        TestUtilities.AssertTheseMatch(style1, style1, shouldMatch: true);
    }

    [Timeout(TestTimeouts.Unit)]
    [TestMethod]
    public void Equals_Returns_True_For_Equivalent_Instances()
    {
        var style1 = new SpectreRuleHeaderStyle(
            justification: Justify.Center,
            foreground: Color.Red,
            border: BoxBorder.Double);
        var style2 = new SpectreRuleHeaderStyle(
            justification: Justify.Center,
            foreground: Color.Red,
            border: BoxBorder.Double);
        TestUtilities.AssertTheseMatch(style1, style2, shouldMatch: true);
    }

    [Timeout(TestTimeouts.Unit)]
    [TestMethod]
    public void Equals_Returns_True_For_Empty_Instances()
        => TestUtilities.AssertTheseMatch(new SpectreRuleHeaderStyle(), new SpectreRuleHeaderStyle(), shouldMatch: true);

    [Timeout(TestTimeouts.Unit)]
    [TestMethod]
    [DataRow(Justify.Center, nameof(Color.Red),   nameof(BoxBorder.Double))]
    [DataRow(Justify.Left,   nameof(Color.Red),   null)]
    [DataRow(null,           nameof(Color.Red),   null)]
    [DataRow(Justify.Center, nameof(Color.Green), null)]
    [DataRow(Justify.Center, null               , null)]
    public void Equals_Returns_False_For_Difference(Justify? justification, string? foreground, string? borderName)
    {
        Color? color =  string.IsNullOrEmpty(foreground) ? null : Color.FromName(foreground);
        BoxBorder? border = string.IsNullOrEmpty(borderName) ? null : Mappings.BoxBorders.NameMap.Forward.GetValueOrDefault(borderName);
        var style1 = new SpectreRuleHeaderStyle(Justify.Center, Color.Red);
        var style2 = new SpectreRuleHeaderStyle(justification, color, border);
        TestUtilities.AssertTheseMatch(style1, style2, shouldMatch: false);
    }

    [Timeout(TestTimeouts.Unit)]
    [TestMethod]
    public void TitleStyle_Defaults_To_No_Background_Or_Decoration()
    {
        ISpectreHeaderStyle rule = new SpectreRuleHeaderStyle(foreground: Color.Green);

        TestUtilities.AssertTheseMatch(Color.Green, rule.Foreground, shouldMatch: true);
        Assert.IsNull(rule.Background);
        TestUtilities.AssertTheseMatch(Decoration.None, rule.Decoration, shouldMatch: true);
    }

    [Timeout(TestTimeouts.Unit)]
    [TestMethod]
    [DataRow(true,  true,  true )]
    [DataRow(true,  false, false)]
    [DataRow(false, true,  false)]
    public void Equality_Includes_TitleStyle(bool background, bool decorated, bool shouldMatch)
    {
        var expected = new SpectreRuleHeaderStyle { Background = Color.Blue, Decoration = Decoration.Bold };
        var actual = new SpectreRuleHeaderStyle
        {
            Background = background ? Color.Blue : null,
            Decoration = decorated ? Decoration.Bold : Decoration.None,
        };

        TestUtilities.AssertTheseMatch(expected, actual, shouldMatch);
    }
}