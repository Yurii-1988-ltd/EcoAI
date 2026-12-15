
using EcoAI.Domain;

namespace EcoAI.Knowledge.Domain.Errors;

public static class KnowledgeErrors
{
    public static class Documents
    {
        public static readonly Error NotFound =
            Error.NotFound(
                "Knowledge.Document.NotFound",
                "The knowledge document was not found.");

        public static readonly Error AlreadyExists =
            Error.Conflict(
                "Knowledge.Document.AlreadyExists",
                "A knowledge document with the same identifier already exists.");

        public static readonly Error InvalidTitle =
            Error.Validation(
                "Knowledge.Document.InvalidTitle",
                "Document title is required.");

        public static readonly Error InvalidSource =
            Error.Validation(
                "Knowledge.Document.InvalidSource",
                "Document source is required.");

        public static readonly Error InvalidEffectivePeriod =
            Error.Validation(
                "Knowledge.Document.InvalidEffectivePeriod",
                "The document effective end date cannot be earlier than its start date.");
        public static readonly Error InvalidExternalDocumentId =
    Error.Validation(
        "KnowledgeDocument.InvalidExternalDocumentId",
        "External document ID must be greater than zero.");

        public static readonly Error EmptyDocumentContent =
            Error.Validation(
             "KnowledgeDocument.EmptyContent",
             "Document content cannot be empty.");
    }
    public static class Sources
    {
        public static readonly Error InvalidName =
            Error.Validation("KnowledgeSource.InvalidName",
                "Source name is required.");

        public static readonly Error InvalidUrl =
            Error.Validation("KnowledgeSource.InvalidUrl",
                "Source URL must be a valid HTTP or HTTPS URL.");

        public static readonly Error InvalidType =
            Error.Validation("KnowledgeSource.InvalidType",
                "Source type is invalid.");
        public static readonly Error NotFound =
    Error.NotFound(
        "KnowledgeSource.NotFound",
        "Knowledge source was not found.");
        public static readonly Error InvalidId =
            Error.Validation(
                "KnowledgeSource.InvalidId",
                "Source ID is invalid.");
    }
}
