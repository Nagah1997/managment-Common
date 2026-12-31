using System.Net;
using System.Reflection;
using System.Text;

namespace _4EPlatform.Application.PdfTemplates; // عدّل الـ namespace حسب مشروعك

/// <summary>
/// Loads pdf-header.html / pdf-footer.html (embedded resources) once
/// and fills the dynamic placeholders per request.
/// Register as Singleton.
/// </summary>
public sealed class PdfHeaderFooterTemplates
{
    // ارتفاع الهيدر الفعلي: 60px لوجو + 12px padding = 72px
    // ارتفاع الفوتر الفعلي: 60px لوجو + 32px padding + 2px border = 94px
    // لو غيّرت أحجام اللوجو أو الـ padding في الـ HTML، غيّر الأرقام دي معاهم.
    private const int HeaderHeightPx = 90;
    private const int FooterHeightPx = 110;
    // المسافة الفاضية بين الهيدر وأول سطر في الكلام (زوّدها أو قلّلها براحتك).
    // الـ margin الزيادة بتظهر تحت الهيدر، مش فوقه.
    private const int HeaderGapPx = 17;
    private const int FooterGapPx = 24;
    public const int TopMarginPx = HeaderHeightPx + HeaderGapPx;      // 112
    public const int BottomMarginPx = FooterHeightPx + FooterGapPx;   // 94


    // الـ margin لازم يكون >= ارتفاع الـ template وإلا الهيدر/الفوتر يتقص أو يغطي على الكلام.
    // (الـ <style>#header,#footer{padding:0!important}</style> اللي أول كل template ضروري:
    //  Chromium بيحط padding افتراضي على الـ container وده اللي كان بيزيح الهيدر لتحت.)
    public static readonly string TopMargin = $"{TopMarginPx}px";
    public static readonly string BottomMargin = $"{BottomMarginPx}px";
    private static readonly string[] ArabicDays =
        { "الأحد", "الاثنين", "الثلاثاء", "الأربعاء", "الخميس", "الجمعة", "السبت" }; // DayOfWeek: Sunday = 0

    private static readonly string[] ArabicMonths =
        { "يناير", "فبراير", "مارس", "أبريل", "مايو", "يونيو",
          "يوليو", "أغسطس", "سبتمبر", "أكتوبر", "نوفمبر", "ديسمبر" };

    private readonly string _header;
    private readonly string _footer;

    public PdfHeaderFooterTemplates()
    {
        _header = ReadEmbedded("pdf-header.html");
        _footer = ReadEmbedded("pdf-footer.html");
    }

    public string GetHeader(string? reference)
        => _header.Replace("{{REFERENCE}}", WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(reference) ? "—" : reference));

    /// <param name="generatedAt">مرّر الوقت بالـ timezone اللي عايزه يظهر في الفوتر (مش UTC لو السيرفر container).</param>
    public string GetFooter(CardType cardType, DateTime generatedAt)
    {
        var hour12 = generatedAt.Hour % 12 == 0 ? 12 : generatedAt.Hour % 12;
        var meridiem = generatedAt.Hour < 12 ? "ص" : "م";

        var system = GetCardType(cardType);
        if (string.IsNullOrEmpty(system))
            system = "نظام إدارة الدراسات · ";

        var text = system +
                   $"{ArabicDays[(int)generatedAt.DayOfWeek]}، {generatedAt.Day} {ArabicMonths[generatedAt.Month - 1]} {generatedAt.Year} · " +
                   $"{hour12:00}:{generatedAt:mm:ss} {meridiem}";

        return _footer.Replace("{{FOOTER_TEXT}}", WebUtility.HtmlEncode(text));
    }
    private static string ReadEmbedded(string fileName)
    {
        var asm = typeof(PdfHeaderFooterTemplates).Assembly;
        var resourceName = asm.GetManifestResourceNames()
            .Single(n => n.EndsWith(fileName, StringComparison.OrdinalIgnoreCase));

        using var stream = asm.GetManifestResourceStream(resourceName)!;
        using var reader = new StreamReader(stream, Encoding.UTF8);
        return reader.ReadToEnd();
    }

    private static string? GetCardType(CardType type)
    {
        return type switch
        {
            CardType.Studies => "نظام إدارة الدراسات · ",
            CardType.Shares => "نظام إدارة المشاركات · ",
            CardType.ArchiveDocument => "نظام إدارة أرشيف الوثائق · ",
            CardType.Tasks => "نظام إدارة المهام · ",
            CardType.Pleas => "نظام إدارة الدفوع · ",
            CardType.Precedents => "نظام إدارة الأسانيد · ",
            CardType.Leaves => "نظام إدارة الأجازات · ",
            CardType.Requests => "نظام إدارة الطلبات · ",
            CardType.Litigation => "نظام إدارة التقاضي · ",
            CardType.JudgmentsClassification => "نظام إدارة تصنيف الأحكام · ",
            _ => ""
        };
    }
}