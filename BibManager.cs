using System.Numerics;
using BibSharp;
using BibSharp.Models;
using BibSharp.Utilities;

// https://www.nuget.org/packages/BibSharp

public class BibManager
{
    private readonly TextWriter _output;

    public BibManager(TextWriter output)
    {
        _output = output ?? throw new ArgumentNullException(nameof(output));
    }

    /// <summary>
    /// Writes to BibManager's TextWriter a BibTeX formatted output.
    ///
    /// Example class usage:
    ///
    /// using var writer = new StreamWriter("references.bib");
    /// BibManager manager = new BibManager(writer);
    /// List<BibEntry> bibEntries =
    /// [
    ///     new BibEntry(EntryType.Article){Key="key1", Title="title1", Journal="Journal1", Year=2006},
    ///     new BibEntry(EntryType.Article){Key="key2", Title="title2", Journal="Journal1", Year=1954},
    ///     new BibEntry(EntryType.Article){Key="key3", Title="title3", Journal="Journal2", Year=2024},
    ///     new BibEntry(EntryType.Article){Key="key4", Title="title4", Journal="Journal2", Year=2014},
    /// ];
    /// manager.GenerateBibTeXFile(bibEntries);
    ///
    /// </summary>
    /// <param name="bibEntries">List of bibtex references made using BibSharp</param>
    public void GenerateBibTeXFile(List<BibEntry> bibEntries)
    {
        foreach (BibEntry bibEntry in bibEntries)
        {
            string bibtex = bibEntry.ToBibTeX();
            _output.WriteLine(bibtex);
        }

        _output.Flush();
    }

    /// <summary>
    /// Fetches DOI entry and returns it as BibEntry or null. Fetch ends if it lasts longer than 10 seconds.
    /// </summary>
    /// <param name="doiAddress"></param>
    /// <returns></returns>
    public async Task<BibEntry?> FromDOI(string doiAddress)
    {
        if (doiAddress == null || doiAddress == "")
            return null;

        using var cts = new CancellationTokenSource();
        cts.CancelAfter(TimeSpan.FromSeconds(10));
        var entry = await BibEntry.FromDoiAsync(doiAddress, cts.Token);
        return entry;
    }

    /// <summary>
    /// TODO: Pages implementation is not done yet
    /// </summary>
    /// <param name="reference"></param>
    /// <returns></returns>
    public static BibEntry? DatabaseReferenceToBibEntry(Reference reference)
    {
        EntryType? entryType = GetEntryType(reference.entrytype);
        if (entryType == null)
            return null;
        BibEntry newEntry = new BibEntry(entryType.Value)
        {
            // Copied from https://github.com/AndreyAkinshin/BibSharp
            // Bibliographic information
            Title = reference.title,
            Journal = reference.journal,
            BookTitle = reference.booktitle, // For inproceedings, incollection

            // Publication details
            Year =
                (reference.year == null || reference.year.Trim() == "")
                    ? null
                    : int.Parse(reference.year),
            Volume =
                (reference.volume == null || reference.volume.Trim() == "")
                    ? null
                    : int.Parse(reference.volume),
            Number = reference.number,
            // TODO: reference.pages implementation not clear yet
            // Pages = new PageRange(10, 25),
            Month = ConvertToBibMonth(reference.month),

            // Publisher information
            Publisher = reference.publisher,
            Address = reference.address,
            Edition = reference.edition,
            Series = reference.series,

            // Institutional
            Institution = reference.institution,
            School = reference.school,
            Organization = reference.organization,

            // Identifiers
            Url = reference.url,
            Isbn = reference.isbn,
            Issn = reference.issn,

            // Additional information
            Note = reference.note,
            // Keywords = reference.keywords, Not implemented
            // Abstract = reference.abstract, Not implemented
            // Language = reference.language, Not implemented
            // Copyright = reference.copyright, Not implemented
            Annote = reference.annote,

            // Entry-specific
            Chapter = reference.chapter,
            Type = reference.type,
            HowPublished = reference.howpublished,

            Key = reference.citekey,
        };

        // Generates Key if not set
        if (newEntry.Key == null)
        {
            newEntry.GenerateKey(
                BibKeyGenerator.KeyFormat.AuthorTitleYear,
                setKeyAutomatically: true
            );
        }

        if (reference.doi != null)
            newEntry.Doi = new Doi(reference.doi);

        if (reference.authors != null)
        {
            foreach (string author in reference.authors)
            {
                string[] split = author.Split(" ");
                if (split.Length == 1)
                    newEntry.AddAuthor(new Author(split[0]));
                else if (split.Length == 2)
                    newEntry.AddAuthor(new Author(split[split.Length - 1], split[0]));
                else
                    newEntry.AddAuthor(new Author(split[split.Length - 1], split[0], split[1]));
            }
            ;
        }

        newEntry["id"] = reference.id.ToString();

        // Tags
        if (reference.tags != null)
            newEntry["tags"] = string.Join(";", reference.tags);

        return newEntry;
    }

    private static EntryType? GetEntryType(string entryType)
    {
        switch (entryType)
        {
            case "article":
                return EntryType.Article;
            case "book":
                return EntryType.Book;
            case "inproceedings":
                return EntryType.InProceedings;
            case "conference":
                return EntryType.Conference;
            case "incollection":
                return EntryType.InCollection;
            case "inbook":
                return EntryType.InBook;
            case "booklet":
                return EntryType.Booklet;
            case "phdthesis":
                return EntryType.PhdThesis;
            case "mastersthesis":
                return EntryType.MastersThesis;
            case "techreport":
                return EntryType.TechReport;
            case "manual":
                return EntryType.Manual;
            case "proceedings":
                return EntryType.Proceedings;
            case "unpublished":
                return EntryType.Unpublished;
            case "misc":
                return EntryType.Misc;
            default:
                return EntryType.Misc; // Unknown entrytype
        }
    }

    public static Month? ConvertToBibMonth(string? month)
    {
        if (month == "jan" || month == "january")
            return Month.January;
        if (month == "feb" || month == "february")
            return Month.February;
        if (month == "mar" || month == "march")
            return Month.March;
        if (month == "apr" || month == "april")
            return Month.April;
        if (month == "may")
            return Month.May;
        if (month == "jun" || month == "june")
            return Month.June;
        if (month == "jul" || month == "july")
            return Month.July;
        if (month == "aug" || month == "august")
            return Month.August;
        if (month == "sep" || month == "september")
            return Month.September;
        if (month == "oct" || month == "october")
            return Month.October;
        if (month == "nov" || month == "november")
            return Month.November;
        if (month == "dec" || month == "december")
            return Month.December;
        return null;
    }

    /// <summary>
    /// Converts a BibEntry to Reference.
    /// </summary>
    /// <param name="entry">BibEntry to be converted to Reference</param>
    /// <param name="userID">Owner userID of the reference</param>
    /// <returns>Reference of the BibEntry</returns>
    public static Reference ConvertToReference(BibEntry entry, string userID)
    {
        List<string> formattedAuthors = new();
        foreach (var author in entry.Authors)
        {
            string[] authorSplit = author.ToDisplayString().Split(',');
            var sb = new System.Text.StringBuilder();
            for (int i = authorSplit.Length - 1; i > 0; i--)
            {
                sb.Append(authorSplit[i] + " ");
            }
            sb.Append(authorSplit[0]);
            formattedAuthors.Add(sb.ToString());
        }

        Reference newReference = new Reference(Guid.NewGuid(), userID, entry.EntryType, entry.Key)
        {
            tags = new List<string>(),
            authors = formattedAuthors,
            title = entry.Title ?? string.Empty,
            year = entry.Year.ToString(),
            address = entry.Address ?? string.Empty,
            annote = entry.Annote ?? string.Empty,
            booktitle = entry.BookTitle ?? string.Empty,
            chapter = entry.Chapter ?? string.Empty,
            //crossref = GetValueFromField(""),
            edition = entry.Edition ?? string.Empty,
            //editor = GetValueFromField(""),
            howpublished = entry.HowPublished ?? string.Empty,
            institution = entry.Institution ?? string.Empty,
            journal = entry.Journal ?? string.Empty,
            month = entry.Month ?? string.Empty,
            note = entry.Note ?? string.Empty,
            number = entry.Number ?? string.Empty,
            organization = entry.Organization ?? string.Empty,
            pages = entry.Pages?.ToString() ?? string.Empty,
            publisher = entry.Publisher ?? string.Empty,
            school = entry.School ?? string.Empty,
            series = entry.Series ?? string.Empty,
            volume = entry.Volume?.ToString() ?? string.Empty,
            // Other widely used fields
            url = entry.Url ?? string.Empty,
            isbn = entry.Isbn ?? string.Empty,
            issn = entry.Issn ?? string.Empty,
            //eprint = GetValueFromField(""),
            //urldate = GetValueFromField(""),
        };

        if (entry.Doi != null && entry.Doi.ToString() != "")
            newReference.doi = entry.Doi.ToString();

        return newReference;
    }
}
