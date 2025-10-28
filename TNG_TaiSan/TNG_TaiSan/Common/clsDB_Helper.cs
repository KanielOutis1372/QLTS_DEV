using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using System.Data;
using TNG_SYSDB;
using System.Reflection;

namespace TNG_TaiSan
{
    class clsDB_Helper : clsDBInteractionTaiSan
    {
        public clsDB_Helper()
        {
            sConnectionString = GlobalModuls.Global.glbConnectToDatabase_TNG_SYSDB;
        }
        public DataTable ExcuteStore(string storeName, List<SqlParameter> listParams)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = storeName;
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("Table");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);
            scmCmdToExecute.Connection = m_scoMainConnection;
            try
            {
                foreach (var item in listParams)
                {
                    scmCmdToExecute.Parameters.Add(item);
                }
                if (m_bMainConnectionIsCreatedLocal)
                {
                    m_scoMainConnection.Open();
                }
                else
                {
                    if (m_cpMainConnectionProvider.bIsTransactionPending)
                    {
                        scmCmdToExecute.Transaction = m_cpMainConnectionProvider.stCurrentTransaction;
                    }
                }
                // Execute query.
                sdaAdapter.Fill(dtToReturn);
                return dtToReturn;
            }
            catch (Exception ex)
            {
                throw new Exception(storeName + " Error occured.", ex);
            }
            finally
            {
                if (m_bMainConnectionIsCreatedLocal)
                {
                    m_scoMainConnection.Close();
                }
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
            }
        }
        public bool ExcuteStoreNonQuery(string storeName, List<SqlParameter> listParams)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = storeName;
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);
            scmCmdToExecute.Connection = m_scoMainConnection;
            try
            {
                foreach (var item in listParams)
                {
                    scmCmdToExecute.Parameters.Add(item);
                }
                if (m_bMainConnectionIsCreatedLocal)
                {
                    m_scoMainConnection.Open();
                }
                else
                {
                    if (m_cpMainConnectionProvider.bIsTransactionPending)
                    {
                        scmCmdToExecute.Transaction = m_cpMainConnectionProvider.stCurrentTransaction;
                    }
                }
                // Execute query.
                scmCmdToExecute.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(storeName + " Error occured.", ex);
            }
            finally
            {
                if (m_bMainConnectionIsCreatedLocal)
                {
                    m_scoMainConnection.Close();
                }
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
            }
        }
        public object ExecuteScalar(string functionName, List<SqlParameter> listParams)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            string command = "SELECT DISTINCT dbo." + functionName + "(";
            for (int i = 0; i < listParams.Count; i++ )
            {
                command += listParams[i].ParameterName;
                if (i < listParams.Count - 1)
                {
                    command += ",";
                }
            }
            command+= ")";
            scmCmdToExecute.CommandText = command;
            
            
            scmCmdToExecute.CommandType = CommandType.Text;
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);
            scmCmdToExecute.Connection = m_scoMainConnection;
            try
            {
                foreach (var item in listParams)
                {
                    scmCmdToExecute.Parameters.Add(item);
                }
                if (m_bMainConnectionIsCreatedLocal)
                {
                    m_scoMainConnection.Open();
                }
                else
                {
                    if (m_cpMainConnectionProvider.bIsTransactionPending)
                    {
                        scmCmdToExecute.Transaction = m_cpMainConnectionProvider.stCurrentTransaction;
                    }
                }
                // Execute query.
                var result = scmCmdToExecute.ExecuteScalar();
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(functionName + " Error occured.", ex);
            }
            finally
            {
                if (m_bMainConnectionIsCreatedLocal)
                {
                    m_scoMainConnection.Close();
                }
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
            }
        }

        public List<T> ConvertDataTable<T>(DataTable dt)
        {
            List<T> data = new List<T>();
            foreach (DataRow row in dt.Rows)
            {
                T item = GetItem<T>(row);
                data.Add(item);
            }
            return data;
        }
        public T GetItem<T>(DataRow dr)
        {
            Type temp = typeof(T);
            T obj = Activator.CreateInstance<T>();

            foreach (DataColumn column in dr.Table.Columns)
            {
                foreach (PropertyInfo pro in temp.GetProperties())
                {
                    if (pro.Name == column.ColumnName)
                        pro.SetValue(obj, dr[column.ColumnName], null);
                    else
                        continue;
                }
            }
            return obj;
        }

        public List<T> ConvertToList<T>(DataTable table) where T : new()
        {
            List<T> list = new List<T>();
            Type type = typeof(T);
            PropertyInfo[] properties = type.GetProperties();

            foreach (DataRow row in table.Rows)
            {
                T obj = new T();

                foreach (PropertyInfo property in properties)
                {
                    // Kiểm tra nếu cột tồn tại và không phải là DBNull
                    if (table.Columns.Contains(property.Name) && row[property.Name] != DBNull.Value)
                    {
                        var targetType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;

                        // Chuyển đổi kiểu dữ liệu và gán giá trị cho thuộc tính
                        object value = Convert.ChangeType(row[property.Name], targetType);
                        property.SetValue(obj, value, null);
                    }
                }

                list.Add(obj);
            }

            return list;
        }
    }
}
