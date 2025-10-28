using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
namespace TNG_TaiSan.Classes
{
   public class clsThongSo_FTP : clsDBInteractionTaiSan
    {
       private SqlString m_sFTP_Port, m_sFTP_RootDirectory, m_sFTP_Server, m_sFTP_UserName, m_sFTP_PassWord;
       public override DataTable SelectAll()
       {
           SqlCommand scmCmdToExecute = new SqlCommand();
           scmCmdToExecute.CommandText = "dbo.[pr_ThongSo_FTP_SelectAll]";
           scmCmdToExecute.CommandType = CommandType.StoredProcedure;
           DataTable dtToReturn = new DataTable("ThongSo_FTP");
           SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

           // Use base class' connection object
           scmCmdToExecute.Connection = m_scoMainConnection;

           try
           {
               scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

               if (m_bMainConnectionIsCreatedLocal)
               {
                   // Open connection.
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
               m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

               if (m_iErrorCode != (int)LLBLError.AllOk)
               {
                   // Throw error.
                   throw new Exception("Stored Procedure 'pr_ThongSo_FTP_SelectAll' reported the ErrorCode: " + m_iErrorCode);
               }

               return dtToReturn;
           }
           catch (Exception ex)
           {
               // some error occured. Bubble it to caller and encapsulate Exception object
               throw new Exception("clsThongSo_FTP::SelectAll::Error occured.", ex);
           }
           finally
           {
               if (m_bMainConnectionIsCreatedLocal)
               {
                   // Close connection.
                   m_scoMainConnection.Close();
               }
               scmCmdToExecute.Dispose();
               sdaAdapter.Dispose();
           }
       }
       public SqlString sFTP_UserName
       {
           get
           {
               return m_sFTP_UserName;
           }
           set
           {
               SqlString sFTP_UserNameTmp = (SqlString)value;
               if (sFTP_UserNameTmp.IsNull)
               {
                   throw new ArgumentOutOfRangeException("sFTP_UserName", "sFTP_UserName can't be NULL");
               }
               m_sFTP_UserName = value;
           }
       }


       public SqlString sFTP_PassWord
       {
           get
           {
               return m_sFTP_PassWord;
           }
           set
           {
               SqlString sFTP_PassWordTmp = (SqlString)value;
               if (sFTP_PassWordTmp.IsNull)
               {
                   throw new ArgumentOutOfRangeException("sFTP_PassWord", "sFTP_PassWord can't be NULL");
               }
               m_sFTP_PassWord = value;
           }
       }


       public SqlString sFTP_Server
       {
           get
           {
               return m_sFTP_Server;
           }
           set
           {
               SqlString sFTP_ServerTmp = (SqlString)value;
               if (sFTP_ServerTmp.IsNull)
               {
                   throw new ArgumentOutOfRangeException("sFTP_Server", "sFTP_Server can't be NULL");
               }
               m_sFTP_Server = value;
           }
       }


       public SqlString sFTP_Port
       {
           get
           {
               return m_sFTP_Port;
           }
           set
           {
               SqlString sFTP_PortTmp = (SqlString)value;
               if (sFTP_PortTmp.IsNull)
               {
                   throw new ArgumentOutOfRangeException("sFTP_Port", "sFTP_Port can't be NULL");
               }
               m_sFTP_Port = value;
           }
       }


       public SqlString sFTP_RootDirectory
       {
           get
           {
               return m_sFTP_RootDirectory;
           }
           set
           {
               SqlString sFTP_RootDirectoryTmp = (SqlString)value;
               if (sFTP_RootDirectoryTmp.IsNull)
               {
                   throw new ArgumentOutOfRangeException("sFTP_RootDirectory", "sFTP_RootDirectory can't be NULL");
               }
               m_sFTP_RootDirectory = value;
           }
       }
    }
}
