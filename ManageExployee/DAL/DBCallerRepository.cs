using Dapper;
using ManageEmployee.DAL.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ManageEmployee.DAL
{
    public class DBCallerRepository<T>(IConfiguration iConfiguration) : IDBCallerRepository<T> where T : class
    {
        private readonly string conStr = (iConfiguration["ConnectionStrings:DefaultConnection"] ?? string.Empty).ToString();
        private SqlConnection? connection;

        private void OpenConnection()
        {
            try
            {
                CloseConnection();
                connection.Open();
            }
            catch (Exception) { throw; }
        }
        private void CloseConnection()
        {
            try
            {
                if (connection.State.Equals(ConnectionState.Open))
                {
                    connection.Close();
                    connection.Dispose();
                    SqlConnection.ClearPool(connection);
                }
            }
            catch (Exception) { throw; }
        }

        #region DB Caller Methods
        private List<T> Query_GetModelList(string query, CommandType commandType, DynamicParameters? parameters = null)
        {
            try
            {
                List<T> modelList;
                connection = new(conStr);
                OpenConnection();
                modelList = [.. connection.Query<T>(query, parameters, commandType: commandType)];
                return modelList;
            }
            catch { throw; }
            finally
            {
                CloseConnection();
            }
        }
        private List<IEnumerable<object>> QueryMultiple_GetModelList(string query, CommandType commandType, List<Type>? modelTypes = null, DynamicParameters? parameters = null)
        {
            try
            {
                List<IEnumerable<object>> modelList;
                SqlMapper.GridReader multipleResults;
                connection = new(conStr);
                OpenConnection();

                multipleResults = connection.QueryMultiple(query, parameters, commandType: commandType);

                if (modelTypes != null)
                {
                    modelList = [];
                    foreach (Type modelType in modelTypes)
                    {
                        IEnumerable<object> resultSet = multipleResults.Read(modelType);
                        modelList.Add(resultSet);
                    }
                }
                else
                {
                    modelList = [.. multipleResults.Read()];
                }
                return modelList;
            }
            catch { throw; }
            finally
            {
                CloseConnection();
            }
        }
        private int ExecuteQuery(string query, CommandType commandType, DynamicParameters? parameters = null)
        {
            try
            {
                int iRetVal;
                connection = new(conStr);
                OpenConnection();
                iRetVal = connection.Execute(query, parameters, commandType: commandType);
                return iRetVal;
            }
            catch { throw; }
            finally
            {
                CloseConnection();
            }
        }

        private async Task<IEnumerable<T>> Query_GetModelList_Async(string query, CommandType commandType, DynamicParameters? parameters = null)
        {
            try
            {
                IEnumerable<T> modelList;
                connection = new(conStr);
                OpenConnection();
                modelList = await connection.QueryAsync<T>(query, parameters, commandType: commandType);
                return modelList;
            }
            catch { throw; }
            finally
            {
                CloseConnection();
            }
        }
        private async Task<List<IEnumerable<object>>> QueryMultiple_GetModelList_Async(string query, CommandType commandType, List<Type>? modelTypes = null, DynamicParameters? parameters = null)
        {
            try
            {
                List<IEnumerable<object>> modelList;
                SqlMapper.GridReader multipleResults;
                connection = new(conStr);
                OpenConnection();

                multipleResults = await connection.QueryMultipleAsync(query, parameters, commandType: commandType);

                if (modelTypes != null)
                {
                    modelList = [];
                    foreach (Type modelType in modelTypes)
                    {
                        //while (!multipleResults.IsConsumed)
                        //{
                        IEnumerable<object> resultSet = multipleResults.Read(modelType);
                        modelList.Add(resultSet);
                        //}
                    }
                }
                else
                {
                    modelList = [.. multipleResults.Read()];
                }

                return modelList;
            }
            catch { throw; }
            finally
            {
                CloseConnection();
            }
        }
        private async Task<int> ExecuteQuery_Async(string query, CommandType commandType, DynamicParameters? parameters = null)
        {
            try
            {
                int iRetVal;
                connection = new(conStr);
                OpenConnection();
                iRetVal = await connection.ExecuteAsync(query, parameters, commandType: commandType);
                return iRetVal;
            }
            catch { throw; }
            finally
            {
                CloseConnection();
            }
        }
        #endregion

        #region Public Sequencial Methods
        public T Query_GetModel_SP(string query, DynamicParameters? parameters = null)
        {
            try
            {
                return Query_GetModelList(query, CommandType.StoredProcedure, parameters).FirstOrDefault();
            }
            catch { throw; }
        }
        public T Query_GetModel_Txt(string query)
        {
            try
            {
                return Query_GetModelList(query, CommandType.Text).FirstOrDefault();
            }
            catch { throw; }
        }
        public List<T> Query_GetModelList_SP(string query, DynamicParameters? parameters = null)
        {
            try
            {
                return Query_GetModelList(query, CommandType.StoredProcedure, parameters);
            }
            catch { throw; }
        }
        public List<T> Query_GetModelList_Txt(string query)
        {
            try
            {
                return Query_GetModelList(query, CommandType.Text);
            }
            catch { throw; }
        }
        public List<IEnumerable<object>> QueryMultiple_GetModelList_SP(string query, List<Type>? modelTypes = null, DynamicParameters? parameters = null)
        {
            try
            {
                return QueryMultiple_GetModelList(query, CommandType.StoredProcedure, modelTypes, parameters);
            }
            catch { throw; }
        }
        public int Execute_SP(string query, DynamicParameters? parameters = null)
        {
            try
            {
                return ExecuteQuery(query, CommandType.StoredProcedure, parameters);
            }
            catch { throw; }
        }
        public int Execute_Txt(string query)
        {
            try
            {
                return ExecuteQuery(query, CommandType.Text);
            }
            catch { throw; }
        }
        #endregion

        #region Public Async Methods
        public async Task<T> AsyncQuery_GetModel_SP(string query, DynamicParameters? parameters = null)
        {
            try
            {
                IEnumerable<T> modelList = await Query_GetModelList_Async(query, CommandType.StoredProcedure, parameters);
                return modelList?.FirstOrDefault();
            }
            catch { throw; }
        }
        public async Task<T> AsyncQuery_GetModel_Txt(string query)
        {
            try
            {
                IEnumerable<T> modelList = await Query_GetModelList_Async(query, CommandType.Text);
                return modelList?.FirstOrDefault();
            }
            catch { throw; }
        }
        public async Task<IEnumerable<T>> AsyncQuery_GetModelList_SP(string query, DynamicParameters? parameters = null)
        {
            try
            {
                return await Query_GetModelList_Async(query, CommandType.StoredProcedure, parameters);
            }
            catch { throw; }
        }
        public async Task<IEnumerable<T>> AsyncQuery_GetModelList_Txt(string query)
        {
            try
            {
                return await Query_GetModelList_Async(query, CommandType.Text);
            }
            catch { throw; }
        }
        public async Task<List<IEnumerable<object>>> AsyncQueryMultiple_GetModelList_SP(string query, List<Type>? modelTypes = null, DynamicParameters? parameters = null)
        {
            try
            {
                return await QueryMultiple_GetModelList_Async(query, CommandType.StoredProcedure, modelTypes, parameters);
            }
            catch { throw; }
        }
        public async Task<int> AsyncExecute_SP(string query, DynamicParameters? parameters = null)
        {
            try
            {
                return await ExecuteQuery_Async(query, CommandType.StoredProcedure, parameters);
            }
            catch { throw; }
        }
        public async Task<int> AsyncExecute_Txt(string query)
        {
            try
            {
                return await ExecuteQuery_Async(query, CommandType.Text);
            }
            catch { throw; }
        }
        #endregion
    }
}
