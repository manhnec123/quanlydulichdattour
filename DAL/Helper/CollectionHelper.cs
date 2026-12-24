using System.Data;
using Newtonsoft.Json;

namespace DAL
{
    public static class MessageConvert
    {
        private static readonly JsonSerializerSettings Settings = new() { NullValueHandling = NullValueHandling.Ignore };

        public static string SerializeObject(this object obj) => obj == null ? null : JsonConvert.SerializeObject(obj, Settings);
    }

    public static class CollectionHelper
    {
        /// <summary>Đổi DataTable thành danh sách đối tượng, gán theo tên cột trùng tên thuộc tính.
        /// Cột có tên chứa "json" được đọc thành danh sách con.</summary>
        public static List<T> ConvertTo<T>(this DataTable table) where T : new()
        {
            var list = new List<T>();
            foreach (DataRow row in table.Rows)
            {
                var item = new T();
                foreach (DataColumn column in table.Columns)
                {
                    var property = typeof(T).GetProperty(column.ColumnName);
                    var value = row[column];
                    if (property == null || value == DBNull.Value) continue;

                    var type = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
                    property.SetValue(item, column.ColumnName.Contains("json")
                        ? JsonConvert.DeserializeObject((string)value, type)
                        : Convert.ChangeType(value, type));
                }
                list.Add(item);
            }
            return list;
        }
    }
}
