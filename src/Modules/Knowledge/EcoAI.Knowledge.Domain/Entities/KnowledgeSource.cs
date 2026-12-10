

using EcoAI.Domain;
using EcoAI.Knowledge.Domain.Enums;
using EcoAI.Knowledge.Domain.Errors;

namespace EcoAI.Knowledge.Domain.Entities;

public sealed class KnowledgeSource: Entity
{
    #region fields
    public string Name { get; private set; } = string.Empty;

    public string BaseUrl { get; private set; } = string.Empty;

    public KnowledgeSourceType Type { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    #endregion
    #region constructors

    private KnowledgeSource()
    {
    }
    private KnowledgeSource(string name,
                            string baseUrl,
                            KnowledgeSourceType type  )
    {
        Name = name;
        BaseUrl = baseUrl;
        Type = type;
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;

    }
    #endregion
    #region static factory methods
    public static Result<KnowledgeSource> Create(
     string name,
     string baseUrl,
     KnowledgeSourceType type)
    {
        if (string.IsNullOrWhiteSpace(name))
            return KnowledgeErrors.Sources.InvalidName;

        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp &&
             uri.Scheme != Uri.UriSchemeHttps))
            return KnowledgeErrors.Sources.InvalidUrl;

        if (!Enum.IsDefined(type))
            return KnowledgeErrors.Sources.InvalidType;

        var source = new KnowledgeSource(
            name.Trim(),
            uri.ToString().TrimEnd('/'),
            type);

        return Result<KnowledgeSource>.Success(source);
    }
    #endregion
    public Result Update(
       string name,
       string baseUrl,
       KnowledgeSourceType type)
    {
        if (string.IsNullOrWhiteSpace(name))
            return KnowledgeErrors.Sources.InvalidName;

        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp &&
             uri.Scheme != Uri.UriSchemeHttps))
            return KnowledgeErrors.Sources.InvalidUrl;

        if (!Enum.IsDefined(type))
            return KnowledgeErrors.Sources.InvalidType;

        Name = name.Trim();
        BaseUrl = uri.ToString().TrimEnd('/');
        Type = type;

        return Result.Success();
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;
}

