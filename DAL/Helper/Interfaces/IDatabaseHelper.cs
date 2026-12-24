using System.Data;

namespace DAL.Helper
{
    public interface IDatabaseHelper
    {
        /// <summary>Chạy thủ tục đọc dữ liệu.</summary>
        /// <param name="msgError">Rỗng nếu thành công, ngược lại là nội dung lỗi.</param>
        /// <param name="paramObjects">Lần lượt tên và giá trị: "@id", 1, "@name", "abc"</param>
        DataTable ExecuteSProcedureReturnDataTable(out string msgError, string sprocedureName, params object[] paramObjects);

        /// <summary>Chạy thủ tục ghi dữ liệu trong một transaction, lỗi thì hoàn tác toàn bộ.</summary>
        object ExecuteScalarSProcedureWithTransaction(out string msgError, string sprocedureName, params object[] paramObjects);
    }
}
