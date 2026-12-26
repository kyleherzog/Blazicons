using System.Collections.ObjectModel;

namespace Blazicons.UnitTests.SvgIconTests;

[TestClass]
public class GetHashCodeShould
{
    [TestMethod]
    public void ReturnDifferentHashGivenDifferentAnimation()
    {
        var icon = IconFactory.Alert;
        var other = IconFactory.Alert.Animate(BlaziconAnimation.Spin);

        var expected = icon.GetHashCode();
        var result = other.GetHashCode();

        Assert.AreNotEqual(expected, result);
    }

    [TestMethod]
    public void ReturnDifferentHashGivenDifferentAttributeValue()
    {
        var expected = SvgIcon.FromPathData("M1 1", "0 0 24 24").GetHashCode();
        var result = SvgIcon.FromPathData("M1 1", "0 0 16 16").GetHashCode();

        Assert.AreNotEqual(expected, result);
    }

    [TestMethod]
    public void ReturnDifferentHashGivenDifferentColoring()
    {
        var icon = IconFactory.Alert;
        var other = IconFactory.Alert.WithColor("#ff00ff");

        var expected = icon.GetHashCode();
        var result = other.GetHashCode();

        Assert.AreNotEqual(expected, result);
    }

    [TestMethod]
    public void ReturnDifferentHashGivenDifferentContent()
    {
        var icon = IconFactory.Alert;
        var other = IconFactory.AlertOutline;

        var expected = icon.GetHashCode();
        var result = other.GetHashCode();

        Assert.AreNotEqual(expected, result);
    }

    [TestMethod]
    public void ReturnDifferentHashGivenDifferentHorizontalFlip()
    {
        var icon = IconFactory.Alert;
        var other = IconFactory.Alert.FlipHorizontal();

        var expected = icon.GetHashCode();
        var result = other.GetHashCode();

        Assert.AreNotEqual(expected, result);
    }

    [TestMethod]
    public void ReturnDifferentHashGivenDifferentOffsetX()
    {
        var icon = IconFactory.Alert;
        var other = IconFactory.Alert.PushRight(2);

        var expected = icon.GetHashCode();
        var result = other.GetHashCode();

        Assert.AreNotEqual(expected, result);
    }

    [TestMethod]
    public void ReturnDifferentHashGivenDifferentOffsetY()
    {
        var icon = IconFactory.Alert;
        var other = IconFactory.Alert.PushDown(2);

        var expected = icon.GetHashCode();
        var result = other.GetHashCode();

        Assert.AreNotEqual(expected, result);
    }

    [TestMethod]
    public void ReturnDifferentHashGivenDifferentRotation()
    {
        var icon = IconFactory.Alert;
        var other = IconFactory.Alert.Rotate(45);

        var expected = icon.GetHashCode();
        var result = other.GetHashCode();

        Assert.AreNotEqual(expected, result);
    }

    [TestMethod]
    public void ReturnDifferentHashGivenDifferentScaleFactor()
    {
        var icon = IconFactory.Alert;
        var other = IconFactory.Alert.Scale(1.5);

        var expected = icon.GetHashCode();
        var result = other.GetHashCode();

        Assert.AreNotEqual(expected, result);
    }

    [TestMethod]
    public void ReturnDifferentHashGivenDifferentSizing()
    {
        var icon = IconFactory.Alert;
        var other = IconFactory.Alert.WithSize("200%");

        var expected = icon.GetHashCode();
        var result = other.GetHashCode();

        Assert.AreNotEqual(expected, result);
    }

    [TestMethod]
    public void ReturnDifferentHashGivenDifferentVerticalFlip()
    {
        var icon = IconFactory.Alert;
        var other = IconFactory.Alert.FlipVertical();

        var expected = icon.GetHashCode();
        var result = other.GetHashCode();

        Assert.AreNotEqual(expected, result);
    }

    [TestMethod]
    public void ReturnSameHashGivenEquivalentAttributesInDifferentOrder()
    {
        var attributes = new Dictionary<string, string?> { { "viewBox", "0 0 24 24" }, { "fill", "none" } };
        var reordered = new Dictionary<string, string?> { { "fill", "none" }, { "viewBox", "0 0 24 24" } };
        var icon = SvgIcon.FromContent("<path />", new ReadOnlyDictionary<string, string?>(attributes));
        var other = SvgIcon.FromContent("<path />", new ReadOnlyDictionary<string, string?>(reordered));

        Assert.AreEqual(icon, other);
        Assert.AreEqual(icon.GetHashCode(), other.GetHashCode());
    }

    [TestMethod]
    public void ReturnSameHashGivenSameAnimation()
    {
        var icon = IconFactory.Alert.Animate(BlaziconAnimation.Beat);
        var other = IconFactory.Alert.Animate(BlaziconAnimation.Beat);

        var expected = icon.GetHashCode();
        var result = other.GetHashCode();

        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    public void ReturnSameHashGivenSameContent()
    {
        var icon = IconFactory.Alert;
        var other = IconFactory.Alert;

        var expected = icon.GetHashCode();
        var result = other.GetHashCode();

        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    public void ReturnSameHashGivenSameInstance()
    {
        var icon = IconFactory.Alert;

        var expected = icon.GetHashCode();
        var result = icon.GetHashCode();

        Assert.AreEqual(expected, result);
    }
}