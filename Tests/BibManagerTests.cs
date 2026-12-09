using System.Diagnostics.CodeAnalysis;
using BibSharp;
using Xunit;

public class BibManagerTests
{
    [Fact]
    public void GenerateBibTeXFile_ValidReferences_WritesFormattedBibTeX()
    {
        using var writer = new StringWriter();
        BibManager manager = new BibManager(writer);
        List<BibEntry> bibEntries =
        [
            new BibEntry(EntryType.Article)
            {
                Key = "key1",
                Title = "title1",
                Journal = "Journal1",
                Year = 2006,
            },
            new BibEntry(EntryType.Article)
            {
                Key = "key2",
                Title = "title2",
                Journal = "Journal1",
                Year = 1954,
            },
        ];
        bibEntries[0].AddAuthor(new BibSharp.Models.Author("Smith", "Jack", "T."));
        bibEntries[0].AddAuthor(new BibSharp.Models.Author("Gomez", "Carter", "S."));
        bibEntries[1].AddAuthor(new BibSharp.Models.Author("Phillips", "Ryan", "E."));
        bibEntries[1].AddAuthor(new BibSharp.Models.Author("Rogers", "Jody", "Y."));
        manager.GenerateBibTeXFile(bibEntries);
        string result = writer.ToString();

        Assert.Contains(
            """
            @article{key1,
              title = {title1},
              journal = {Journal1},
              year = {2006},
              author = {Smith, Jack T. and Gomez, Carter S.}
            """,
            result
        );
        Assert.Contains(
            """
            @article{key2,
              title = {title2},
              journal = {Journal1},
              year = {1954},
              author = {Phillips, Ryan E. and Rogers, Jody Y.}
            """,
            result
        );
    }

    [Fact]
    public async Task FromDOI_ValidURL_CreatesBibEntry()
    {
        using var writer = new StringWriter();
        BibManager manager = new BibManager(writer);

        var entry = await manager.FromDOI("10.1145/2380552.2380613");

        Assert.NotNull(entry);
        Assert.Equal(
            "Three years of design-based research to reform a software engineering curriculum",
            entry.Title
        );
        Assert.Equal(2012, entry.Year);
        Assert.Equal(EntryType.InProceedings, entry.EntryType);
    }

    [Theory]
    [InlineData("")]
    [InlineData("---")]
    public async Task FromDOI_InvalidURL_ReturnsNull(string url)
    {
        using var writer = new StringWriter();
        BibManager manager = new BibManager(writer);

        var entry = await manager.FromDOI(url);

        Assert.Null(entry);
    }

    [Theory]
    [InlineData("jan", "jan")]
    [InlineData("january", "jan")]
    [InlineData("feb", "feb")]
    [InlineData("february", "feb")]
    [InlineData("mar", "mar")]
    [InlineData("march", "mar")]
    [InlineData("apr", "apr")]
    [InlineData("april", "apr")]
    [InlineData("may", "may")]
    [InlineData("jun", "jun")]
    [InlineData("june", "jun")]
    [InlineData("jul", "jul")]
    [InlineData("july", "jul")]
    [InlineData("aug", "aug")]
    [InlineData("august", "aug")]
    [InlineData("sep", "sep")]
    [InlineData("september", "sep")]
    [InlineData("oct", "oct")]
    [InlineData("october", "oct")]
    [InlineData("nov", "nov")]
    [InlineData("november", "nov")]
    [InlineData("dec", "dec")]
    [InlineData("december", "dec")]
    public async Task ConvertToBibMonth_ValidInput_ReturnMonth(string month, string expected)
    {
        Assert.Equal(BibManager.ConvertToBibMonth(month).ToString(), expected);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(".")]
    [InlineData("invalid")]
    public async Task ConvertToBibMonth_InvalidInput_ReturnNull(string month)
    {
        Assert.Null(BibManager.ConvertToBibMonth(month));
    }

    [Theory]
    [InlineData("Online")]
    [InlineData("random")]
    [InlineData("concert")]
    [InlineData("")]
    [InlineData(" ")]
    public async Task GetEntryType_UnofficialInput_ReturnsMisc(string entryType)
    {
        Assert.Equal(BibManager.GetEntryType(entryType), EntryType.Misc);
    }

    [Theory]
    [InlineData("article")]
    [InlineData("book")]
    [InlineData("inproceedings")]
    [InlineData("conference")]
    [InlineData("incollection")]
    [InlineData("inbook")]
    [InlineData("booklet")]
    [InlineData("phdthesis")]
    [InlineData("mastersthesis")]
    [InlineData("techreport")]
    [InlineData("manual")]
    [InlineData("proceedings")]
    [InlineData("unpublished")]
    [InlineData("misc")]
    public async Task GetEntryType_OfficialInput_ReturnCorrectType(string entryType)
    {
        Assert.Equal(entryType, BibManager.GetEntryType(entryType).ToString());
    }

    [Theory]
    [InlineData("article", "2025", "34")]
    [InlineData("article", null, "34")]
    [InlineData("article", "2025", null)]
    [InlineData("article", null, null)]
    [InlineData("article", "", "34")]
    [InlineData("article", "2025", "")]
    [InlineData("article", "", "")]
    [InlineData("article", null, "")]
    [InlineData("article", "", null)]
    public async Task DatabaseReferenceToBibEntry_ValidInput_DoesNotReturnNull(
        string entryType,
        string? year,
        string? volume
    )
    {
        var reference = new Reference(new Guid(), "userID", entryType, "citeKey")
        {
            year = year,
            volume = volume,
        };
        var bibEntry = BibManager.DatabaseReferenceToBibEntry(reference);
        Assert.NotNull(bibEntry);
    }
}
