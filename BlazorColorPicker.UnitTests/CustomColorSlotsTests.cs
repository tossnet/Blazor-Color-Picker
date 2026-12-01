using BlazorColorPicker;

namespace BlazorColorPicker.UnitTests;

[TestClass]
public class CustomColorSlotsTests
{
    [TestMethod]
    public void Count_MatchesPaletteColumns()
    {
        Assert.AreEqual(19, CustomColorSlots.Count);
    }

    [TestMethod]
    public void Normalize_Null_ReturnsEmptySlots()
    {
        var slots = CustomColorSlots.Normalize(null);

        Assert.AreEqual(CustomColorSlots.Count, slots.Length);
        Assert.IsTrue(slots.All(s => s is null));
    }

    [TestMethod]
    public void Normalize_ShortList_IsPaddedWithEmptySlots()
    {
        var slots = CustomColorSlots.Normalize(["#F44336", null, "#2196F3"]);

        Assert.AreEqual(CustomColorSlots.Count, slots.Length);
        Assert.AreEqual("#F44336", slots[0]);
        Assert.IsNull(slots[1]);
        Assert.AreEqual("#2196F3", slots[2]);
        Assert.IsTrue(slots.Skip(3).All(s => s is null));
    }

    [TestMethod]
    public void Normalize_LongList_IsTruncated()
    {
        var colors = Enumerable.Range(0, 30).Select(i => $"#0000{i:X2}").ToArray();

        var slots = CustomColorSlots.Normalize(colors);

        Assert.AreEqual(CustomColorSlots.Count, slots.Length);
        CollectionAssert.AreEqual(colors.Take(CustomColorSlots.Count).ToArray(), slots);
    }

    [TestMethod]
    public void Normalize_BlankEntries_BecomeEmptySlots_AndColorsAreTrimmed()
    {
        var slots = CustomColorSlots.Normalize(["", "   ", " #FF0000 "]);

        Assert.IsNull(slots[0]);
        Assert.IsNull(slots[1]);
        Assert.AreEqual("#FF0000", slots[2]);
    }

    [TestMethod]
    public void Normalize_DoesNotKeepTheSourceList()
    {
        var source = new string?[] { "#FF0000" };

        var slots = CustomColorSlots.Normalize(source);
        source[0] = "#00FF00";

        Assert.AreEqual("#FF0000", slots[0]);
    }

    [TestMethod]
    public void With_ReturnsACopy_AndLeavesTheSourceUnchanged()
    {
        var source = CustomColorSlots.Normalize(["#FF0000"]);

        var added = CustomColorSlots.With(source, 4, "#00FF00");
        var removed = CustomColorSlots.With(added, 0, null);

        Assert.AreNotSame(source, added);
        Assert.AreEqual("#FF0000", source[0]);
        Assert.IsNull(source[4]);
        Assert.AreEqual("#00FF00", added[4]);
        Assert.IsNull(removed[0]);
        Assert.AreEqual("#00FF00", removed[4]);
    }
}
