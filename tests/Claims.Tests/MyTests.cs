namespace Claims.Tests;

public class MyTests
{
    private static long[] Search(string? text, string? sortBy = "date", string? sortDir = "desc") =>
        new ClaimsRepository(Db.CreateSeeded()).Search(1, text, sortBy, sortDir).Select(c => c.Id).ToArray();

    [Theory]
    // Reads another member's name through the result order, without quotes or semicolons.
    [InlineData("(CASE WHEN (SELECT substr(name,1,1) FROM members WHERE id=2)=char(66) THEN id ELSE -id END)")]
    [InlineData("amount, (SELECT name FROM members)")]
    [InlineData("id --")]
    [InlineData("submitted_at")]
    public void SortBy_NotInAllowlist_IsRejected(string sortBy) =>
        Assert.Throws<ArgumentException>(() => Search("City Pharmacy", sortBy));

    [Fact]
    public void SortDir_Invalid_IsRejected() =>
        Assert.Throws<ArgumentException>(() => Search("City Pharmacy", "amount", "asc, id"));

    [Theory]
    [InlineData("date", "asc", new long[] { 104, 105 })]
    [InlineData("amount", "desc", new long[] { 105, 104 })]
    [InlineData("status", "asc", new long[] { 105, 104 })]
    public void SortBy_AllowedOptions_Work(string sortBy, string sortDir, long[] expected) =>
        Assert.Equal(expected, Search("City Pharmacy", sortBy, sortDir));

    [Theory]
    [InlineData("dental")]
    [InlineData("DENTAL")]
    public void Text_MatchesPartOfTheField_InAnyCase_ForThisMemberOnly(string text) =>
        Assert.Equal(new long[] { 103, 101 }, Search(text));

    [Fact]
    public void Text_WithApostrophe_FindsProvider() =>
        Assert.Equal(new long[] { 102 }, Search("O'Brien"));

    [Theory]
    [InlineData("%", new long[] { 104 })]
    [InlineData("100%", new long[] { 104 })]
    [InlineData("_", new long[0])]
    [InlineData("[", new long[0])]
    [InlineData("\\", new long[0])]
    public void Text_Wildcards_AreLiteral(string text, long[] expected) =>
        Assert.Equal(expected, Search(text));

    [Theory]
    [InlineData("' OR 1=1 --")]
    [InlineData("%') OR 1=1 --")]
    public void Text_Injection_FindsNothing(string text) => Assert.Empty(Search(text));
}
