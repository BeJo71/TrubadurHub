namespace Domain.Models;

public sealed class NewsPosts
{
    public int Id { get; private set; }
    public string Title { get; private set; } = "";
    public string Slug { get; private set; } = "";
    public string Body { get; private set; } = "";
    public DateTime PublishedUtc { get; private set; }
    public bool IsPublished { get; private set; }

    public string? MediaUrl { get; private set; }   
    public string? MediaType { get; private set; }

    private NewsPosts() { }

    public NewsPosts(string title, string slug, string body, bool isPublished, string? mediaUrl, string? mediaType)
    {
        Update(title, slug, body, isPublished, mediaUrl, mediaType);
        PublishedUtc = DateTime.UtcNow;
    }

    public void Update(string title, string slug, string body, bool isPublished, string? mediaUrl, string? mediaType)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title required");
        if (string.IsNullOrWhiteSpace(slug)) throw new ArgumentException("Slug required");

        Title = title;
        Slug = slug;
        Body = body ?? "";
        IsPublished = isPublished;

        MediaUrl = mediaUrl;
        MediaType = mediaType;
    }

    public void TouchPublished()
    {
        if (IsPublished && PublishedUtc == default)
            PublishedUtc = DateTime.UtcNow;
    }
}

