using System.Data;
using Model;

namespace DAL.Helper
{
    /// <summary>Phần kiểm tra lỗi lặp lại ở mọi Repository của bài mẫu, gom về một chỗ.</summary>
    public abstract class RepositoryBase
    {
        private readonly IDatabaseHelper _dbHelper;

        protected RepositoryBase(IDatabaseHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        /// <summary>Chạy thủ tục đọc dữ liệu.</summary>
        protected DataTable Query(string procedure, params object[] parameters)
        {
            var table = _dbHelper.ExecuteSProcedureReturnDataTable(out string msgError, procedure, parameters);
            if (!string.IsNullOrEmpty(msgError)) throw new Exception(msgError);
            return table;
        }

        /// <summary>Chạy thủ tục ghi dữ liệu. Thủ tục trả về câu báo lỗi thì ném BusinessException.</summary>
        protected bool Execute(string procedure, params object[] parameters)
        {
            var result = _dbHelper.ExecuteScalarSProcedureWithTransaction(out string msgError, procedure, parameters);
            if (!string.IsNullOrEmpty(msgError)) throw new Exception(msgError);

            var message = Convert.ToString(result);
            if (!string.IsNullOrEmpty(message)) throw new BusinessException(message);
            return true;
        }

        /// <summary>Tổng số dòng tìm được, lấy từ cột RecordCount của thủ tục tìm kiếm.</summary>
        protected static long GetTotal(DataTable table) =>
            table.Rows.Count > 0 ? Convert.ToInt64(table.Rows[0]["RecordCount"]) : 0;
    }
}
