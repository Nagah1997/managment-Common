namespace _4EPlatform.Application.Features.AiFeature.Command
{
    public interface ISmartAiRequest
    {
        List<KeyValuePair<string, string?>> ToFields();
        List<KeyValuePair<string, IFormFile>> ToFiles();
    }

    /// <summary>/ocr — reads the text out of files or urls.</summary>
    public class SmartOcrRequest : ISmartAiRequest
    {
        public List<IFormFile>? File { get; set; }
        public List<string>? Url { get; set; }
        public bool? BypassCache { get; set; }

        public List<KeyValuePair<string, string?>> ToFields()
        {
            var fields = new List<KeyValuePair<string, string?>>
            {
                new("bypass_cache", SmartAiFields.Bool(BypassCache))
            };

            fields.AddRange(SmartAiFields.Urls("url", Url));
            return fields;
        }

        public List<KeyValuePair<string, IFormFile>> ToFiles()
            => SmartAiFields.Files("file", File);
    }

    /// <summary>/brief/v2 — smart file analysis (تحليل ذكي للملف). Same request as the Studies API.</summary>
    public class SmartBriefRequest : ISmartAiRequest
    {
        public List<IFormFile>? File { get; set; }
        public string? Text { get; set; }
        public List<string>? Url { get; set; }
        public string? AdditionalComment { get; set; }
        public List<IFormFile>? AdditionalCommentFiles { get; set; }
        public IFormFile? AdditionalCommentAudio { get; set; }
        public string? SessionId { get; set; }
        public bool? IncludeReasoning { get; set; }
        public bool? BypassCache { get; set; }
        public string? OutputLength { get; set; }
        public string? DisplayFormat { get; set; }
        public string? Feedback { get; set; }
        public string? PreviousBrief { get; set; }

        public List<KeyValuePair<string, string?>> ToFields()
        {
            var fields = new List<KeyValuePair<string, string?>>
            {
                new("text", Text),
                new("additional_comment", AdditionalComment),
                new("session_id", SessionId),
                new("include_reasoning", SmartAiFields.Bool(IncludeReasoning)),
                new("bypass_cache", SmartAiFields.Bool(BypassCache)),
                new("output_length", OutputLength),
                new("display_format", DisplayFormat),
                new("feedback", Feedback),
                new("previous_brief", PreviousBrief)
            };

            fields.AddRange(SmartAiFields.Urls("url", Url));
            return fields;
        }

        public List<KeyValuePair<string, IFormFile>> ToFiles()
        {
            var files = SmartAiFields.Files("file", File);
            files.AddRange(SmartAiFields.Files("additional_comment_files", AdditionalCommentFiles));

            if (AdditionalCommentAudio is not null)
                files.Add(new("additional_comment_audio", AdditionalCommentAudio));

            return files;
        }
    }

    internal static class SmartAiFields
    {
        public static string? Bool(bool? value) => value is null ? null : value.Value ? "true" : "false";

        public static IEnumerable<KeyValuePair<string, string?>> Urls(string key, List<string>? urls)
            => (urls ?? new()).Where(u => !string.IsNullOrWhiteSpace(u))
                              .Select(u => new KeyValuePair<string, string?>(key, u));

        public static List<KeyValuePair<string, IFormFile>> Files(string key, List<IFormFile>? files)
            => (files ?? new()).Select(f => new KeyValuePair<string, IFormFile>(key, f)).ToList();
    }
}
