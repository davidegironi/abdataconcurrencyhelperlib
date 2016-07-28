#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Linq;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AB.DataConcurrencyHelper.Objects;

namespace AB.DataConcurrencyHelper
{
    public class ABDataConcurrencyHelper
    {
        /// <summary>
        /// private SqlConnection used by the instance
        /// </summary>
        private SqlConnection _sqlConnection = new SqlConnection();

        /// <summary>
        /// Status of the record
        /// </summary>
        public enum Status { Editing, Viewing, Unknown };

        /// <summary>
        /// Build a DataConcurrencyHelper
        /// </summary>
        public ABDataConcurrencyHelper()
        { }
        public ABDataConcurrencyHelper(SqlConnection sqlConnection)
        {
            _sqlConnection = sqlConnection;
        }
        public ABDataConcurrencyHelper(string sqlConnectionString)
        {
            _sqlConnection.ConnectionString = sqlConnectionString;
        }

        /// <summary>
        /// List all connection status
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <returns></returns>
        public static IList<ConnectionsStatus> List(SqlConnection sqlConnection)
        {
            List<ConnectionsStatus> ret = new List<ConnectionsStatus>();

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                //check for user in group
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"
SELECT
    connectionsstatus_id,
    connectionsstatus_status,
    connectionsstatus_database,
    connectionsstatus_table,
    connectionsstatus_recordid,
    connectionsstatus_application,
    connectionsstatus_logusername,
    connectionsstatus_datetime
FROM dch_connectionsstatus
ORDER BY connectionsstatus_datetime DESC";
                sql_rd1 = sql_cm1.ExecuteReader();
                while (sql_rd1.Read())
                {
                    ret.Add(new ConnectionsStatus()
                    {
                        Id = sql_rd1.GetInt32(0),
                        Status = (sql_rd1.GetString(1) == "E" ? Status.Editing :
                                    (sql_rd1.GetString(1) == "V" ? Status.Viewing : Status.Unknown)),
                        Database = sql_rd1.GetString(2),
                        Table = sql_rd1.GetString(3),
                        RecordId = sql_rd1.GetString(4),
                        Application = sql_rd1.GetString(5),
                        Logusername = sql_rd1.GetString(6),
                        Datetime = sql_rd1.GetDateTime(7)
                    });
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public IList<ConnectionsStatus> List()
        {
            return List(this._sqlConnection);
        }

        /// <summary>
        /// Find a connection status
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public static ConnectionsStatus Find(SqlConnection sqlConnection, int id)
        {
            ConnectionsStatus ret = null;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                //check for user in group
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"
SELECT
    connectionsstatus_id,
    connectionsstatus_status,
    connectionsstatus_database,
    connectionsstatus_table,
    connectionsstatus_recordid,
    connectionsstatus_application,
    connectionsstatus_logusername,
    connectionsstatus_datetime
FROM dch_connectionsstatus
WHERE connectionsstatus_id = @connectionsstatus_id";
                sql_cm1.Parameters.Add("@connectionsstatus_id", SqlDbType.Int).Value = id;
                sql_rd1 = sql_cm1.ExecuteReader();
                if(sql_rd1.Read())
                {
                    ret = new ConnectionsStatus()
                    {
                        Id = sql_rd1.GetInt32(0),
                        Status = (sql_rd1.GetString(1) == "E" ? Status.Editing :
                                    (sql_rd1.GetString(1) == "V" ? Status.Viewing : Status.Unknown)),
                        Database = sql_rd1.GetString(2),
                        Table = sql_rd1.GetString(3),
                        RecordId = sql_rd1.GetString(4),
                        Application = sql_rd1.GetString(5),
                        Logusername = sql_rd1.GetString(6),
                        Datetime = sql_rd1.GetDateTime(7)
                    };
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public ConnectionsStatus Find(int id)
        {
            return Find(this._sqlConnection, id);
        }

        /// <summary>
        /// Find a connection status
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="database"></param>
        /// <param name="table"></param>
        /// <param name="recordId"></param>
        /// <returns></returns>
        public static ConnectionsStatus Find(SqlConnection sqlConnection, string database, string table, string recordId)
        {
            ConnectionsStatus ret = null;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                //check for user in group
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"
SELECT
    connectionsstatus_id,
    connectionsstatus_status,
    connectionsstatus_database,
    connectionsstatus_table,
    connectionsstatus_recordid,
    connectionsstatus_application,
    connectionsstatus_logusername,
    connectionsstatus_datetime
FROM dch_connectionsstatus
WHERE
    connectionsstatus_database = @connectionsstatus_database AND
    connectionsstatus_table = @connectionsstatus_table AND
    connectionsstatus_recordid = @connectionsstatus_recordid";
                sql_cm1.Parameters.Add("@connectionsstatus_database", SqlDbType.VarChar, 256).Value = database;
                sql_cm1.Parameters.Add("@connectionsstatus_table", SqlDbType.VarChar, 256).Value = table;
                sql_cm1.Parameters.Add("@connectionsstatus_recordid", SqlDbType.VarChar, 1024).Value = recordId;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    ret = new ConnectionsStatus()
                    {
                        Id = sql_rd1.GetInt32(0),
                        Status = (sql_rd1.GetString(1) == "E" ? Status.Editing :
                                    (sql_rd1.GetString(1) == "V" ? Status.Viewing : Status.Unknown)),
                        Database = sql_rd1.GetString(2),
                        Table = sql_rd1.GetString(3),
                        RecordId = sql_rd1.GetString(4),
                        Application = sql_rd1.GetString(5),
                        Logusername = sql_rd1.GetString(6),
                        Datetime = sql_rd1.GetDateTime(7)
                    };
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public ConnectionsStatus Find(string database, string table, string recordId)
        {
            return Find(this._sqlConnection, database, table, recordId);
        }

        /// <summary>
        /// Purge connection status older than selected ours
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="hours"></param>
        /// <returns></returns>
        public static int Purge(SqlConnection sqlConnection, int hours)
        {
            int ret = 0;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                //check for user in group
                SqlCommand sql_cm1 = null;

                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"
DELETE FROM dch_connectionsstatus
WHERE connectionsstatus_datetime < DATEADD(hour, @hour, GETDATE());";
                sql_cm1.Parameters.Add("@hour", SqlDbType.Int).Value = -hours;
                ret = sql_cm1.ExecuteNonQuery();

                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public int PurgeConnectionsStatus(int hours)
        {
            return Purge(this._sqlConnection, hours);
        }

        /// <summary>
        /// Get the status of a connection record
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="database"></param>
        /// <param name="table"></param>
        /// <param name="recordId"></param>
        /// <returns></returns>
        public static Nullable<Status> GetStatus(SqlConnection sqlConnection, string database, string table, string recordId)
        {
            Nullable<Status> ret = null;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                //check for user in group
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"
SELECT connectionsstatus_status
FROM dch_connectionsstatus
WHERE
    connectionsstatus_database = @connectionsstatus_database AND
    connectionsstatus_table = @connectionsstatus_table AND
    connectionsstatus_recordid = @connectionsstatus_recordid";
                sql_cm1.Parameters.Add("@connectionsstatus_database", SqlDbType.VarChar, 256).Value = database;
                sql_cm1.Parameters.Add("@connectionsstatus_table", SqlDbType.VarChar, 256).Value = table;
                sql_cm1.Parameters.Add("@connectionsstatus_recordid", SqlDbType.VarChar, 1024).Value = recordId;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    if (sql_rd1.GetString(0) == "E")
                        ret = Status.Editing;
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public Nullable<Status> GetStatus(string database, string table, string recordId)
        {
            return GetStatus(this._sqlConnection, database, table, recordId);
        }

        /// <summary>
        /// Set the status of a connection record
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="database"></param>
        /// <param name="table"></param>
        /// <param name="recordId"></param>
        /// <param name="application"></param>
        /// <param name="logUsername"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public static bool SetStatus(SqlConnection sqlConnection, string database, string table, string recordId, string application, string logUsername, Status status)
        {
            bool ret = false;

            Nullable<Status> actualAction = GetStatus(sqlConnection, database, table, recordId);
            if (actualAction != null)
            {
                if ((Status)actualAction == Status.Editing)
                    return ret;
            }

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                //check for user in group
                SqlCommand sql_cm1 = null;

                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"
INSERT INTO dch_connectionsstatus(
    connectionsstatus_status,
    connectionsstatus_database,
    connectionsstatus_table,
    connectionsstatus_recordid,
    connectionsstatus_application,
    connectionsstatus_logusername,
    connectionsstatus_datetime)
VALUES(
    @connectionsstatus_status,
    @connectionsstatus_database,
    @connectionsstatus_table,
    @connectionsstatus_recordid,
    @connectionsstatus_application,
    @connectionsstatus_logusername,
    GETDATE()
)";
                switch (status)
                { 
                    case Status.Editing:
                        sql_cm1.Parameters.Add("@connectionsstatus_status", SqlDbType.Char).Value = 'E';
                        break;
                    case Status.Viewing:
                    default:
                        sql_cm1.Parameters.Add("@connectionsstatus_status", SqlDbType.Char).Value = 'V';
                        break;
                }
                sql_cm1.Parameters.Add("@connectionsstatus_database", SqlDbType.VarChar, 256).Value = database;
                sql_cm1.Parameters.Add("@connectionsstatus_table", SqlDbType.VarChar, 256).Value = table;
                sql_cm1.Parameters.Add("@connectionsstatus_recordid", SqlDbType.VarChar, 1024).Value = recordId;
                sql_cm1.Parameters.Add("@connectionsstatus_application", SqlDbType.VarChar, 128).Value = application;
                sql_cm1.Parameters.Add("@connectionsstatus_logusername", SqlDbType.VarChar, 64).Value = logUsername;
                if (sql_cm1.ExecuteNonQuery() != 0)
                {
                    ret = true;
                }

                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public bool SetStatus(string database, string table, string recordId, string application, string logUsername, Status status)
        {
            return SetStatus(this._sqlConnection, database, table, recordId, application, logUsername, status);
        }

        /// <summary>
        /// Reset a connection status, remove it
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="database"></param>
        /// <param name="table"></param>
        /// <param name="recordId"></param>
        /// <returns></returns>
        public static bool ResetStatus(SqlConnection sqlConnection, string database, string table, string recordId)
        {
            bool ret = false;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                //check for user in group
                SqlCommand sql_cm1 = null;

                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"
DELETE FROM dch_connectionsstatus
WHERE
    connectionsstatus_database = @connectionsstatus_database AND
    connectionsstatus_table = @connectionsstatus_table AND
    connectionsstatus_recordid = @connectionsstatus_recordid";
                sql_cm1.Parameters.Add("@connectionsstatus_database", SqlDbType.VarChar, 256).Value = database;
                sql_cm1.Parameters.Add("@connectionsstatus_table", SqlDbType.VarChar, 256).Value = table;
                sql_cm1.Parameters.Add("@connectionsstatus_recordid", SqlDbType.VarChar, 1024).Value = recordId;
                if (sql_cm1.ExecuteNonQuery() != 0)
                {
                    ret = true;
                }

                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public bool ResetStatus(string database, string table, string recordId)
        {
            return ResetStatus(this._sqlConnection, database, table, recordId);
        }

        /// <summary>
        /// Remove a connection record
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public static bool Remove(SqlConnection sqlConnection, int id)
        {
            bool ret = false;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                //check for user in group
                SqlCommand sql_cm1 = null;

                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"
DELETE FROM dch_connectionsstatus
WHERE
    connectionsstatus_id = @connectionsstatus_id";
                sql_cm1.Parameters.Add("@connectionsstatus_id", SqlDbType.Int).Value = id;
                if (sql_cm1.ExecuteNonQuery() != 0)
                {
                    ret = true;
                }

                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public bool Remove(int id)
        {
            return Remove(this._sqlConnection, id);
        }

        /// <summary>
        /// Convert a dictionary of keypairs to a Json string
        /// </summary>
        /// <param name="dictionary"></param>
        /// <returns></returns>
        public static string KeyPairsDictionaryToJson(IDictionary<string, object> dictionary)
        {
            int i = 0;
            return "{ " + string.Join(", ", dictionary.Select(d => string.Format((int.TryParse(d.Value.ToString(), out i) ? "\"{0}\": {1}" : "\"{0}\": \"{1}\""), d.Key, d.Value))) + " }";
        }

        /// <summary>
        /// Open an SqlConnection
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <returns></returns>
        private static bool OpenSQLConnection(SqlConnection sqlConnection)
        {
            bool ret = false;

            try
            {
                if (sqlConnection != null)
                {
                    if (sqlConnection.State == ConnectionState.Closed || sqlConnection.State == ConnectionState.Broken)
                        sqlConnection.Open();

                    if (sqlConnection.State == ConnectionState.Open)
                    {
                        return true;
                    }
                }
            }
            catch { }

            return ret;
        }

    }
}
