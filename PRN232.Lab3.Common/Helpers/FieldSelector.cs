using System.Dynamic;
using System.Reflection;

namespace PRN232.Lab3.Common.Helpers
{
    public static class FieldSelector
    {
        public static object SelectFields<T>(T entity, string fields)
        {
            if (string.IsNullOrWhiteSpace(fields))
                return entity!;

            var fieldList = fields.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                 .Select(f => f.Trim());

            var expando = new ExpandoObject();
            var expandoDict = (IDictionary<string, object?>)expando;

            var type = typeof(T);
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var field in fieldList)
            {
                var property = properties.FirstOrDefault(p => p.Name.Equals(field, StringComparison.OrdinalIgnoreCase));
                if (property != null)
                {
                    expandoDict[property.Name] = property.GetValue(entity);
                }
            }

            return expando;
        }

        public static IEnumerable<object> SelectFieldsForList<T>(IEnumerable<T> entities, string fields)
        {
            if (string.IsNullOrWhiteSpace(fields))
                return entities.Cast<object>();

            return entities.Select(e => SelectFields(e, fields));
        }
    }
}
