using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Text.RegularExpressions;

namespace _4EPlatform.Application.Helpers
{
    public class FormListModelBinder<T> : IModelBinder where T : new()
    {
        private static readonly System.Text.Json.JsonSerializerOptions Options = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            ArgumentNullException.ThrowIfNull(bindingContext);

            var form = bindingContext.HttpContext.Request.HasFormContentType
                ? bindingContext.HttpContext.Request.Form
                : null;
            if (form == null) return Task.CompletedTask;

            var name = bindingContext.ModelName; // "Columns"
            var list = new List<T>();

            // 1) الصيغة الأولى: Columns = JSON string (Swagger)
            if (form.TryGetValue(name, out var jsonValues))
            {
                foreach (var value in jsonValues)
                {
                    if (string.IsNullOrWhiteSpace(value)) continue;
                    var trimmed = value.TrimStart();
                    if (trimmed.StartsWith("["))
                        list.AddRange(System.Text.Json.JsonSerializer.Deserialize<List<T>>(value, Options) ?? new());
                    else
                    {
                        var item = System.Text.Json.JsonSerializer.Deserialize<T>(value, Options);
                        if (item != null) list.Add(item);
                    }
                }
            }

            // 2) الصيغة التانية: Columns[0][nameAr] أو Columns[0].NameAr
            var regex = new Regex($@"^{Regex.Escape(name)}\[(\d+)\](?:\[(\w+)\]|\.(\w+))$", RegexOptions.IgnoreCase);
            var grouped = form.Keys
                .Select(k => new { Key = k, Match = regex.Match(k) })
                .Where(x => x.Match.Success)
                .GroupBy(x => int.Parse(x.Match.Groups[1].Value))
                .OrderBy(g => g.Key);

            foreach (var group in grouped)
            {
                var obj = new T();
                foreach (var entry in group)
                {
                    var propName = entry.Match.Groups[2].Success
                        ? entry.Match.Groups[2].Value
                        : entry.Match.Groups[3].Value;

                    var prop = typeof(T).GetProperty(propName,
                        System.Reflection.BindingFlags.IgnoreCase |
                        System.Reflection.BindingFlags.Public |
                        System.Reflection.BindingFlags.Instance);
                    if (prop == null || !prop.CanWrite) continue;

                    var raw = form[entry.Key].ToString();
                    var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                    try
                    {
                        prop.SetValue(obj, Convert.ChangeType(raw, targetType));
                    }
                    catch { /* تجاهل القيم الغلط */ }
                }
                list.Add(obj);
            }

            bindingContext.Result = ModelBindingResult.Success(list);
            return Task.CompletedTask;
        }
    }
}