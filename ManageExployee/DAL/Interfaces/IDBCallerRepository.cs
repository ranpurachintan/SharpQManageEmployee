using Dapper;

namespace ManageEmployee.DAL.Interfaces
{
    public interface IDBCallerRepository<T> where T : class
    {
        #region Public Sequencial Methods
        T Query_GetModel_SP(string query, DynamicParameters? parameters = null);
        T Query_GetModel_Txt(string query);
        List<T> Query_GetModelList_SP(string query, DynamicParameters? parameters = null);
        List<T> Query_GetModelList_Txt(string query);
        List<IEnumerable<object>> QueryMultiple_GetModelList_SP(string query, List<Type>? modelTypes = null, DynamicParameters? parameters = null);
        public int Execute_SP(string query, DynamicParameters? parameters = null);
        public int Execute_Txt(string query);

        #endregion

        #region Public Async Methods
        Task<T> AsyncQuery_GetModel_SP(string query, DynamicParameters? parameters = null);
        Task<T> AsyncQuery_GetModel_Txt(string query);
        Task<IEnumerable<T>> AsyncQuery_GetModelList_SP(string query, DynamicParameters? parameters = null);
        Task<IEnumerable<T>> AsyncQuery_GetModelList_Txt(string query);
        Task<List<IEnumerable<object>>> AsyncQueryMultiple_GetModelList_SP(string query, List<Type>? modelTypes = null, DynamicParameters? parameters = null);
        Task<int> AsyncExecute_SP(string query, DynamicParameters? parameters = null);
        Task<int> AsyncExecute_Txt(string query);

        #endregion
    }
}
