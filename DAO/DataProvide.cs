using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;

namespace HuongDan.DAO
{
    public class TransactionContext
    {
        internal TransactionContext(SqlConnection connection, SqlTransaction transaction)
        {
            Connection = connection;
            Transaction = transaction;
        }

        internal SqlConnection Connection { get; private set; }
        internal SqlTransaction Transaction { get; private set; }
    }

    public class DataProvide
    {
        private static DataProvide instance;

        public static DataProvide Instance
        {
            get { if (instance == null) instance = new DataProvide(); return instance; }
            private set { instance = value; }
        }

        private readonly string connectionSTR = ConfigurationManager.ConnectionStrings["QuanLyNhaHangMya"]?.ConnectionString
            ?? @"Data Source=DESKTOP-D3DJE15\SQLEXPRESS;Initial Catalog=QuanLyNhaHangMya;Integrated Security=True;TrustServerCertificate=True";

        private DataProvide() { }

        private void AddParameters(SqlCommand command, string query, object[] parameter)
        {
            if (parameter == null) return;

            List<string> parameterNames = Regex.Matches(query, @"@\w+")
                .Cast<Match>()
                .Select(match => match.Value)
                .Distinct()
                .ToList();

            if (parameterNames.Count != parameter.Length)
            {
                throw new ArgumentException("So luong tham so khong khop voi cau truy van.");
            }

            for (int i = 0; i < parameterNames.Count; i++)
            {
                command.Parameters.AddWithValue(parameterNames[i], parameter[i] ?? DBNull.Value);
            }
        }

        public DataTable ExecuteQuery(string query, object[] parameter = null)
        {
            DataTable data = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionSTR))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    AddParameters(command, query, parameter);
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(data);
                }
            }

            return data;
        }

        public DataTable ExecuteQuery(string query, object[] parameter, TransactionContext context)
        {
            DataTable data = new DataTable();
            using (SqlCommand command = new SqlCommand(query, context.Connection, context.Transaction))
            {
                AddParameters(command, query, parameter);
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                adapter.Fill(data);
            }

            return data;
        }

        public int ExecuteNonQuery(string query, object[] parameter = null)
        {
            using (SqlConnection connection = new SqlConnection(connectionSTR))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    AddParameters(command, query, parameter);
                    return command.ExecuteNonQuery();
                }
            }
        }

        public int ExecuteNonQuery(string query, object[] parameter, TransactionContext context)
        {
            using (SqlCommand command = new SqlCommand(query, context.Connection, context.Transaction))
            {
                AddParameters(command, query, parameter);
                return command.ExecuteNonQuery();
            }
        }

        public object ExecuteScalar(string query, object[] parameter = null)
        {
            using (SqlConnection connection = new SqlConnection(connectionSTR))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    AddParameters(command, query, parameter);
                    return command.ExecuteScalar();
                }
            }
        }

        public object ExecuteScalar(string query, object[] parameter, TransactionContext context)
        {
            using (SqlCommand command = new SqlCommand(query, context.Connection, context.Transaction))
            {
                AddParameters(command, query, parameter);
                return command.ExecuteScalar();
            }
        }

        public void ExecuteTransaction(Action<TransactionContext> action)
        {
            using (SqlConnection connection = new SqlConnection(connectionSTR))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        action(new TransactionContext(connection, transaction));
                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
