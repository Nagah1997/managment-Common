
namespace _4EPlatform_API_Common.Attributes
{
    /// <summary>
    /// يستخدم لتعليم الـ Endpoints اللي محتاجة تطهير HTML
    /// </summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
    public class RequireHtmlSanitizationAttribute : Attribute
    {
        /// <summary>
        /// تفعيل أو تعطيل التطهير
        /// </summary>
        public bool Enabled { get; set; } = true;
    }
}