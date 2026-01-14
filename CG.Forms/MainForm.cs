using CG.Models;
using Dapper;
using DevExpress.Data.Helpers;
using DevExpress.Xpo.DB;
using DevExpress.Xpo.DB.Helpers;
using DevExpress.XtraEditors;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace CG.Forms
{
    public partial class MainForm : DevExpress.XtraEditors.XtraForm
    {

        public MainForm()
        {

            InitializeComponent();

            // Load connection string if exists
            if (File.Exists("connection.txt"))
            {
                File.ReadAllBytes("connection.txt");
                txt_ServerConnString.Text = File.ReadAllText("connection.txt");
                chcbox_RememberMe.Checked = true;
            }

        }

        private void btn_Connect_Click(object sender, EventArgs e)
        {

            try
            {
                var connectionString = txt_ServerConnString.Text;

                // Save connection string if Remember Me is checked
                if (chcbox_RememberMe.Checked)
                {
                    if (File.Exists("connection.txt"))
                    {
                        File.Delete("connection.txt");
                        File.WriteAllText("connection.txt", connectionString);
                    }
                    else
                    {
                        File.WriteAllText("connection.txt", connectionString);
                    }
                }


                var dataBases = Data.GetDatabases(connectionString);
                listBox_DataBases.Items.Clear();
                listBox_Tables.Items.Clear();
                txtBox_GeneratedClass.Text = "";
                foreach (var db in dataBases)
                {
                    listBox_DataBases.Items.Add(db);
                }

            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }


        }

        private void btn_GetTables_Click(object sender, EventArgs e)
        {
            var selectedDatabase = listBox_DataBases.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(selectedDatabase))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please select a database first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                var connectionString = txt_ServerConnString.Text;

                var tables = Data.GetTables(connectionString, selectedDatabase);
                listBox_Tables.Items.Clear();
                foreach (var table in tables)
                {
                    listBox_Tables.Items.Add(table);
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Failed to retrieve tables: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Olustur_Click(object sender, EventArgs e)
        {

            try
            {
                var selectedTable = listBox_Tables.SelectedItem?.ToString();
                if (string.IsNullOrEmpty(selectedTable))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("Please select a database table first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var columnInfos = Data.GetColumns(txt_ServerConnString.Text, listBox_DataBases.SelectedItem.ToString(), selectedTable);


                var strBuilder = new System.Text.StringBuilder();
                strBuilder.AppendLine("public class " + listBox_Tables.SelectedItem.ToString());
                strBuilder.AppendLine("{");
                foreach (var column in columnInfos)
                {
                    strBuilder.AppendLine($"    public {MapToCSharpType(column.data_type)} {column.col_name} {{ get; set; }}");
                }
                strBuilder.AppendLine("}");


                txtBox_GeneratedClass.Text = strBuilder.ToString();
            }
            catch (Exception ex)
            {

                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }




        private string MapToCSharpType(string data_type)
        {
           
            try
            {
                switch (data_type.ToLower())
                {
                    case "int":
                        return "int";
                    case "bigint":
                        return "long";
                    case "smallint":
                        return "short";
                    case "tinyint":
                        return "byte";
                    case "bit":
                        return "bool";
                    case "float":
                        return "double";
                    case "real":
                        return "float";
                    case "decimal":
                    case "numeric":
                    case "money":
                    case "smallmoney":
                        return "decimal";
                    case "datetime":
                    case "smalldatetime":
                    case "date":
                    case "time":
                    case "datetime2":
                        return "DateTime";
                    case "char":
                    case "varchar":
                    case "text":
                    case "nchar":
                    case "nvarchar":
                    case "ntext":
                        return "string";
                    case "uniqueidentifier":
                        return "Guid";
                    case "binary":
                    case "varbinary":
                    case "image":
                        return "byte[]";
                    default:
                        return "";



                }

            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message, ex.InnerException);
            }
        }





       
    }
    public class Data
    {
        public static List<string> GetDatabases(string connectionString)
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    var databases = connection.Query<string>("SELECT name FROM sys.databases").AsList();
                    return databases;
                }
            }
            catch (Exception e)
            {

                throw new Exception( e.Message, e.InnerException );
            }
            
        }
        public static List<string> GetTables(string connectionString, string databaseName)
        {
            try
            {
                var builder = new SqlConnectionStringBuilder(connectionString)
                {
                    InitialCatalog = databaseName
                };
                using (var connection = new SqlConnection(builder.ConnectionString))
                {
                    var tables = connection.Query<string>("SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'").AsList();
                    return tables;
                }
            }
            catch (Exception e)
            {

                throw new Exception(e.Message, e.InnerException);
            }
            
        }

        public static List<ColumnInfo> GetColumns(string connectionString, string databaseName, string tableName)
        {
            try
            {
                var builder = new SqlConnectionStringBuilder(connectionString)
                {
                    InitialCatalog = databaseName
                };
                using (var connection = new SqlConnection(builder.ConnectionString))
                {
                    var columns = connection.Query<ColumnInfo>(
                        @"SELECT  
                        c.name        AS col_name,
                        t.name        AS data_type,
                        c.is_nullable AS is_nullable
                    FROM sys.columns c
                    JOIN sys.types t
                        ON c.user_type_id = t.user_type_id
                    JOIN sys.tables tb
                        ON c.object_id = tb.object_id
                    WHERE tb.name = @TableName"
                        , new { TableName = tableName }).ToList();
                  
                    return columns;
                }
            }
            catch (Exception e)
            {

                throw new Exception(e.Message, e.InnerException);
            }
         
        }

    }
}