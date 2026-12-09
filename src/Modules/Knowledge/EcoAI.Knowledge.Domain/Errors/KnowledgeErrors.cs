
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
    }
}
