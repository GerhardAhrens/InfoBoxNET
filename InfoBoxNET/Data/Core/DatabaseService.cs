//-----------------------------------------------------------------------
// <copyright file="DatabaseService.cs" company="Lifeprojects.de">
//     Class: DatabaseService
//     Copyright © Lifeprojects.de 2025
// </copyright>
//
// <author>Gerhard Ahrens - Lifeprojects.de</author>
// <email>developer@lifeprojects.de</email>
// <date>22.04.2025</date>
//
// <summary>Database Service for SQLite Database</summary>
//-----------------------------------------------------------------------

namespace System.Data.SQLite
{
    using System;
    using System.Data;
    using System.Data.Common;
    using System.Globalization;
    using System.IO;
    using System.Reflection;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;
    using System.Windows;

    using InfoBoxNET.Core;
    using InfoBoxNET.Model;

    public class DatabaseService : IDisposable
    {
        private bool classIsDisposed;

        public DatabaseService(string fullPath)
        {
            this.FullName = fullPath;
            this.Database = Path.GetFileName(fullPath);
            this.SqlConnectionString = this.ConnectStringToText(this.FullName);
        }

        ~DatabaseService()
        {
            if (this.Connection != null)
            {
                this.FullName = null;
                this.Database = null;
                this.SqlConnectionString = null;
                this.IsOpen = false;
                this.Connection = null;
            }
        }

        public string FullName { get; private set; }

        public string Database { get; private set; }

        public string SqlConnectionString { get; private set; }

        public bool IsOpen { get; private set; }

        public SQLiteConnection Connection { get; private set; }


        public void Create()
        {
            try
            {
                if (File.Exists(this.FullName) == false)
                {
                    SQLiteConnection.CreateFile(this.FullName);

                    using (SQLiteConnection sqliteConnection = new SQLiteConnection(this.SqlConnectionString))
                    {
                        if (sqliteConnection.State != ConnectionState.Open)
                        {
                            sqliteConnection.Open();
                            this.IsOpen = true;
                        }

                        sqliteConnection.Close();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void Create(Action<SQLiteConnection> actionMethod)
        {
            try
            {
                if (File.Exists(this.FullName) == false)
                {
                    SQLiteConnection.CreateFile(this.FullName);

                    using (SQLiteConnection sqliteConnection = new SQLiteConnection(this.SqlConnectionString))
                    {
                        if (sqliteConnection.State != ConnectionState.Open)
                        {
                            sqliteConnection.Open();
                            this.IsOpen = true;
                        }

                        if (actionMethod != null)
                        {
                            actionMethod?.Invoke(sqliteConnection);
                        }

                        sqliteConnection.Close();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public string GenerateViewSql<T>()
        {
            var type = typeof(T);

            var view = type.GetCustomAttribute<ViewTableAttribute>();

            var joins = type.GetCustomAttributes<JoinAttribute>();

            var columns = type.GetProperties()
                .Select(p => new
                {
                    Property = p,
                    Attribute = p.GetCustomAttribute<ViewColumnAttribute>()
                })
                .Where(x => x.Attribute != null);

            var sql = new StringBuilder();

            sql.AppendLine("SELECT");

            sql.AppendLine(string.Join(",\n",
                columns.Select(c =>
                    $"    {c.Attribute.Source}" +
                    (c.Attribute.Alias != null
                        ? $" AS {c.Attribute.Alias}"
                        : ""))));

            sql.AppendLine($"FROM {view.Name} {view.Alias}");

            foreach (var join in joins)
            {
                var joinType = join.Type switch
                {
                    JoinType.Inner => "INNER JOIN",
                    JoinType.Left => "LEFT JOIN",
                    JoinType.Right => "RIGHT JOIN",
                    JoinType.Full => "FULL JOIN",
                    _ => "LEFT JOIN"
                };

                sql.AppendLine($"{joinType} {join.Table} {join.Alias} ON {join.On}");
            }

            return sql.ToString();
        }

        public SQLiteConnection OpenConnection()
        {
            try
            {
                if (File.Exists(this.FullName) == true)
                {
                    SQLiteConnection sqliteConnection = new SQLiteConnection(this.SqlConnectionString);
                    if (sqliteConnection.State != ConnectionState.Open)
                    {
                        sqliteConnection.Open();
                        this.Connection = sqliteConnection;
                        this.IsOpen = true;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return this.Connection;
        }

        public void CloseConnection()
        {
            try
            {
                if (File.Exists(this.FullName) == true)
                {
                    if (this.Connection.State == ConnectionState.Open)
                    {
                        this.Connection.Close();
                        this.FullName = null;
                        this.Database = null;
                        this.SqlConnectionString = null;
                        this.IsOpen = false;
                        this.Connection = null;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool DeleteDatabaseFile()
        {
            try
            {
                if (File.Exists(this.FullName) == true)
                {
                    FileInfo fi = new FileInfo(this.FullName);
                    fi.Delete();

                    if (File.Exists(this.FullName) == false)
                    {
                        return true;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return false;
        }

        public void Backup(string targetBackup = "")
        {
            try
            {
                if (File.Exists(this.FullName) == true)
                {
                    FileInfo fi = new FileInfo(this.FullName);
                    if (string.IsNullOrEmpty(targetBackup) == true)
                    {
                        targetBackup = $"{Path.GetDirectoryName(this.FullName)}\\{Path.GetFileNameWithoutExtension(this.FullName)}_{DateTime.Now.ToString("yyyyMMdd", CultureInfo.CurrentCulture)}{Path.GetExtension(this.FullName)}";
                    }

                    var result = this.CopyFileAsync(this.FullName, targetBackup);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        #region Erstellen SQL Anweisungen
        public string SelectRows<T>(string whereClause = null, string orderBy = null)
        {
            Type type = typeof(T);

            // Tabellenname ermitteln
            DataTableAttribute tableAttribute = type.GetCustomAttribute<DataTableAttribute>();

            if (tableAttribute == null)
            {
                throw new InvalidOperationException($"Die Klasse {type.Name} besitzt kein DataTable-Attribut.");
            }

            string tableName = tableAttribute.TableName;

            // Properties mit TableColumn-Attribut ermitteln
            PropertyInfo[] properties = type
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.GetCustomAttribute<TableColumnAttribute>() != null).ToArray();

            if (properties.Length == 0)
            {
                throw new InvalidOperationException($"Die Klasse {type.Name} besitzt keine TableColumn-Properties.");
            }

            List<string> selectColumns = new List<string>();

            foreach (PropertyInfo property in properties)
            {
                string columnName = property.Name;

                Type propertyType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;

                if (propertyType == typeof(string))
                {
                    selectColumns.Add($"IFNULL([{columnName}], '') AS [{columnName}]");
                }
                else
                {
                    selectColumns.Add($"[{columnName}]");
                }
            }

            // SELECT-Anweisung erstellen
            string sql = $"SELECT {string.Join(", ", selectColumns)} FROM [{tableName}]";

            // Optionaler WHERE-Filter
            if (!string.IsNullOrWhiteSpace(whereClause))
            {
                sql += $" WHERE {whereClause}";
            }

            // Optionale Sortierung
            if (!string.IsNullOrWhiteSpace(orderBy))
            {
                sql += $" ORDER BY {orderBy}";
            }

            return sql;
        }
        #endregion Erstellen SQL Anweisungen

        #region History

        public void InsertHistoryRow(ID id, IEnumerable<PropertyDifference> propDiff, string objectName = "PasswordPin")
        {
            ArgumentNullException.ThrowIfNull(propDiff);

            Type objectType = typeof(History);

            // Tabellenname aus DataTableAttribute ermitteln
            var tableAttribute = objectType.GetCustomAttributesData().FirstOrDefault(a => a.AttributeType.Name == "DataTableAttribute");

            if (tableAttribute == null || tableAttribute.ConstructorArguments.Count == 0)
            {
                throw new InvalidOperationException($"Kein DataTableAttribute für {objectType.Name} gefunden.");
            }

            string tableName = tableAttribute.ConstructorArguments[0].Value?.ToString() ?? throw new InvalidOperationException("Tabellenname fehlt.");

            // Alle Properties mit TableColumnAttribute ermitteln
            var properties = objectType.GetProperties()
                .Where(p => p.GetCustomAttributesData()
                    .Any(a => a.AttributeType.Name == "TableColumnAttribute")).ToList();

            if (!properties.Any())
            {
                throw new InvalidOperationException("Keine Tabellenspalten gefunden.");
            }


            foreach (PropertyDifference prop in propDiff)
            {
                var history = new History
                {
                    ObjectId = id.ValueGuid,
                    ObjectName = objectName,
                    PropertyName = prop.PropertyName,
                    OriginalValue = prop.OriginalValue?.ToString(),
                    ModifiedValue = prop.ModifiedValue?.ToString(),
                    PropertyType = prop.PropertyType?.FullName,
                    CreatedBy = Environment.UserName,
                    CreatedOn = DateTime.UtcNow
                };

                // INSERT-Anweisung erstellen
                string columns = string.Join(", ", properties.Select(p => $"\"{p.Name}\""));
                string parameters = string.Join(", ", properties.Select((p, i) => $"@p{i}"));
                string sql = $"INSERT INTO {tableName} ({columns}) VALUES ({parameters})";

                bool connectionWasClosed = this.Connection.State != System.Data.ConnectionState.Open;

                try
                {
                    if (connectionWasClosed)
                    {
                        this.Connection.Open();
                    }

                    using var commandScalar = this.Connection.CreateCommand();
                    commandScalar.CommandText = $"SELECT MAX(Version) FROM {tableName} WHERE ObjectId = @objectId";
                    commandScalar.Parameters.AddWithValue("@objectId", ConvertSqliteValue(history.ObjectId));
                    long maxVersion = commandScalar.ExecuteScalar() as long? ?? 0;

                    using var command = this.Connection.CreateCommand();

                    // SELECT MAX(Version) FROM {tableName} WHERE ObjectId = '062859f1-af6d-4b67-b526-6ee653e4c470'
                    command.CommandText = sql;
                    // Parameter befüllen
                    command.Parameters.AddWithValue($"@p{0}", ConvertSqliteValue(history.Id));
                    command.Parameters.AddWithValue($"@p{1}", ConvertSqliteValue(maxVersion+1));
                    command.Parameters.AddWithValue($"@p{2}", ConvertSqliteValue(history.ObjectId));
                    command.Parameters.AddWithValue($"@p{3}", ConvertSqliteValue(history.ObjectName));
                    command.Parameters.AddWithValue($"@p{4}", ConvertSqliteValue(history.PropertyName));
                    command.Parameters.AddWithValue($"@p{5}", ConvertSqliteValue(history.ModifiedValue));
                    command.Parameters.AddWithValue($"@p{6}", ConvertSqliteValue(history.OriginalValue));
                    command.Parameters.AddWithValue($"@p{7}", ConvertSqliteValue(history.PropertyType));
                    command.Parameters.AddWithValue($"@p{8}", ConvertSqliteValue(history.CreatedBy));
                    command.Parameters.AddWithValue($"@p{9}", ConvertSqliteValue(history.CreatedOn));

                    command.ExecuteNonQuery();
                }
                finally
                {
                    if (connectionWasClosed == true)
                    {
                        this.Connection.Close();
                    }
                }
            }
        }

        private static object ConvertSqliteValue(object value)
        {
            if (value == null)
            {
                return DBNull.Value;
            }

            return value switch
            {
                Guid guid => guid.ToString("D"),
                DateTime dateTime => dateTime.ToString("O", CultureInfo.InvariantCulture),
                DateTimeOffset dateTimeOffset => dateTimeOffset.ToString("O", CultureInfo.InvariantCulture),
                bool boolean => boolean ? 1 : 0,
                Enum enumValue => Convert.ToInt32(enumValue),
                char character => character.ToString(),
                _ => value
            };
        }
        #endregion History

        #region Erstellen SQL Database Anweisungen
        public bool InsertRow<T>(T dataObject)
        {
            if (dataObject == null)
            {
                throw new ArgumentNullException(nameof(dataObject));
            }

            if (File.Exists(this.FullName) == false)
            {
                return false;
            }

            using (SQLiteConnection sqliteConnection = new SQLiteConnection(this.SqlConnectionString))
            {
                sqliteConnection.Open();
                this.IsOpen = true;

                Type type = typeof(T);

                DataTableAttribute tableAttribute = type.GetCustomAttribute<DataTableAttribute>();

                if (tableAttribute == null)
                {
                    throw new InvalidOperationException($"Die Klasse {type.Name} besitzt kein DataTable-Attribut.");
                }

                string tableName = tableAttribute.TableName;

                PropertyInfo[] properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.GetCustomAttribute<TableColumnAttribute>() != null).ToArray();

                if (properties.Length == 0)
                {
                    throw new InvalidOperationException($"Die Klasse {type.Name} besitzt keine TableColumn-Properties.");
                }

                List<string> columns = new List<string>();
                List<string> parameters = new List<string>();

                using (SQLiteCommand command = sqliteConnection.CreateCommand())
                {
                    foreach (PropertyInfo property in properties)
                    {
                        TableColumnAttribute columnAttribute = property.GetCustomAttribute<TableColumnAttribute>();

                        // Falls TableColumnAttribute keinen Namen vorgibt,
                        // wird der Property-Name als Spaltenname verwendet.
                        string columnName = property.Name;

                        string parameterName = "@" + property.Name;

                        columns.Add($"[{columnName}]");
                        parameters.Add(parameterName);

                        object value = property.GetValue(dataObject, null);
                        if (value != null && value.GetType() == typeof(Guid))
                        {
                            value = value.ToString().ToUpper();
                        }

                        command.Parameters.AddWithValue(parameterName, value ?? DBNull.Value);
                    }

                    command.CommandText = $"INSERT INTO [{tableName}] ({string.Join(", ", columns)}) VALUES ({string.Join(", ", parameters)})";
                    command.ExecuteNonQuery();
                }

                sqliteConnection.Close();
            }

            return true;
        }

        public bool UpdateRow<T>(T dataObject)
        {
            if (dataObject == null)
            {
                throw new ArgumentNullException(nameof(dataObject));
            }

            if (!File.Exists(this.FullName))
            {
                return false;
            }

            Type type = dataObject.GetType();

            // Tabellenname aus dem DataTable-Attribut ermitteln
            DataTableAttribute tableAttribute = type.GetCustomAttribute<DataTableAttribute>();

            if (tableAttribute == null)
            {
                throw new InvalidOperationException($"Die Klasse {type.Name} besitzt kein DataTable-Attribut.");
            }

            string tableName = tableAttribute.TableName;

            // Properties mit TableColumn-Attribut ermitteln
            PropertyInfo[] properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.GetCustomAttribute<TableColumnAttribute>() != null).ToArray();

            if (properties.Length == 0)
            {
                throw new InvalidOperationException($"Die Klasse {type.Name} besitzt keine TableColumn-Properties.");
            }

            // Primärschlüssel ermitteln
            PropertyInfo[] primaryKeys = properties
                .Where(p => p.GetCustomAttribute<PrimaryKeyAttribute>() != null).ToArray();

            if (primaryKeys.Length == 0)
            {
                throw new InvalidOperationException($"Die Klasse {type.Name} besitzt keinen Primärschlüssel.");
            }

            // SET: alle Spalten außer den Primärschlüsseln
            PropertyInfo[] updateProperties = properties
                .Where(p => p.GetCustomAttribute<PrimaryKeyAttribute>() == null).ToArray();

            if (updateProperties.Length == 0)
            {
                return false;
            }

            using (SQLiteConnection sqliteConnection = new SQLiteConnection(this.SqlConnectionString))
            {
                sqliteConnection.Open();
                this.IsOpen = true;

                using (SQLiteCommand command = sqliteConnection.CreateCommand())
                {
                    List<string> setClauses = new List<string>();
                    List<string> whereClauses = new List<string>();

                    // SET-Klausel erstellen
                    foreach (PropertyInfo property in updateProperties)
                    {
                        string parameterName = "@set_" + property.Name;
                        setClauses.Add($"[{property.Name}] = {parameterName}");
                        object value = property.GetValue(dataObject, null);
                        command.Parameters.AddWithValue(parameterName, GetSQLiteValue(value));
                    }

                    // WHERE-Klausel für alle Primärschlüssel erstellen
                    foreach (PropertyInfo property in primaryKeys)
                    {
                        string parameterName = "@key_" + property.Name;
                        if (property.GetValue(dataObject, null).GetType() == typeof(Guid))
                        {
                            whereClauses.Add($"UPPER([{property.Name}]) = {parameterName}");
                        }
                        else
                        {
                            whereClauses.Add($"[{property.Name}] = {parameterName}");
                        }

                        object value = property.GetValue(dataObject, null);

                        command.Parameters.AddWithValue(parameterName, GetSQLiteValue(value));
                    }

                    command.CommandText = $"UPDATE [{tableName}] SET {string.Join(", ", setClauses)} WHERE {string.Join(" AND ", whereClauses)}";

                    /*var aa = command.Dump().ToSql();*/

                    int affectedRows = command.ExecuteNonQuery();

                    return affectedRows > 0;
                }
            }
        }

        public int DeleteRows<T>(T dataObject)
        {
            if (dataObject == null)
            {
                throw new ArgumentNullException(nameof(dataObject));
            }

            if (!File.Exists(this.FullName))
            {
                return 0;
            }

            Type type = dataObject.GetType();

            // Tabellenname aus dem DataTable-Attribut ermitteln
            DataTableAttribute tableAttribute = type.GetCustomAttribute<DataTableAttribute>();

            if (tableAttribute == null)
            {
                throw new InvalidOperationException($"Die Klasse {type.Name} besitzt kein DataTable-Attribut.");
            }

            string tableName = tableAttribute.TableName;

            // Properties mit TableColumn-Attribut ermitteln
            PropertyInfo[] properties = type
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.GetCustomAttribute<TableColumnAttribute>() != null).ToArray();

            if (properties.Length == 0)
            {
                throw new InvalidOperationException($"Die Klasse {type.Name} besitzt keine TableColumn-Properties.");
            }

            // Alle Primärschlüssel ermitteln
            PropertyInfo[] primaryKeys = properties
                .Where(p => p.GetCustomAttribute<PrimaryKeyAttribute>() != null).ToArray();

            if (primaryKeys.Length == 0)
            {
                throw new InvalidOperationException($"Die Klasse {type.Name} besitzt keinen Primärschlüssel.");
            }

            using (SQLiteConnection sqliteConnection = new SQLiteConnection(this.SqlConnectionString))
            {
                sqliteConnection.Open();
                this.IsOpen = true;

                using (SQLiteCommand command = sqliteConnection.CreateCommand())
                {
                    List<string> whereClauses = new List<string>();

                    // WHERE-Klausel und SQLite-Parameter erstellen
                    foreach (PropertyInfo property in primaryKeys)
                    {
                        string parameterName = "@key_" + property.Name;
                        if (property.GetValue(dataObject, null).GetType() == typeof(Guid))
                        {
                            whereClauses.Add($"UPPER([{property.Name}]) = {parameterName}");
                        }
                        else
                        {
                            whereClauses.Add($"[{property.Name}] = {parameterName}");
                        }

                        object value = property.GetValue(dataObject, null);

                        command.Parameters.AddWithValue(parameterName, GetSQLiteValue(value));
                    }

                    // DELETE-Anweisung erstellen
                    command.CommandText = $"DELETE FROM [{tableName}] WHERE {string.Join(" AND ", whereClauses)}";

                    // Anzahl der gelöschten Datensätze zurückgeben
                    return command.ExecuteNonQuery();
                }
            }
        }

        public int DeleteRows<T>(T dataObject, string whereClauses)
        {
            if (dataObject == null)
            {
                throw new ArgumentNullException(nameof(dataObject));
            }

            if (!File.Exists(this.FullName))
            {
                return 0;
            }

            Type type = dataObject.GetType();

            try
            {
                // Tabellenname aus dem DataTable-Attribut ermitteln
                DataTableAttribute tableAttribute = type.GetCustomAttribute<DataTableAttribute>();

                if (tableAttribute == null)
                {
                    throw new InvalidOperationException($"Die Klasse {type.Name} besitzt kein DataTable-Attribut.");
                }

                string tableName = tableAttribute.TableName;

                using (SQLiteConnection sqliteConnection = new SQLiteConnection(this.SqlConnectionString))
                {
                    sqliteConnection.Open();
                    this.IsOpen = true;

                    using (SQLiteCommand command = sqliteConnection.CreateCommand())
                    {
                        // DELETE-Anweisung erstellen
                        command.CommandText = $"DELETE FROM [{tableName}] WHERE {whereClauses}";

                        string sql = command.Dump().ToSql();

                        // Anzahl der gelöschten Datensätze zurückgeben
                        return command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                string errorText = $"Fehler beim Löschen der Datensätze in der Tabelle: {ex.Message}";
                throw;
            }
        }

        #endregion Erstellen SQL Database Anweisungen

        #region SQL DataBase Anweisung über Action
        public void Insert(Action<SQLiteConnection> actionMethod)
        {
            try
            {
                if (File.Exists(this.FullName) == true)
                {
                    using (SQLiteConnection sqliteConnection = new SQLiteConnection(this.SqlConnectionString))
                    {
                        if (sqliteConnection.State != ConnectionState.Open)
                        {
                            sqliteConnection.Open();
                            this.IsOpen = true;
                        }

                        if (actionMethod != null)
                        {
                            actionMethod?.Invoke(sqliteConnection);
                        }

                        sqliteConnection.Close();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void Insert(Action<SQLiteConnection, object> actionMethod, object parameter)
        {
            try
            {
                if (File.Exists(this.FullName) == true)
                {
                    using (SQLiteConnection sqliteConnection = new SQLiteConnection(this.SqlConnectionString))
                    {
                        if (sqliteConnection.State != ConnectionState.Open)
                        {
                            sqliteConnection.Open();
                            this.IsOpen = true;
                        }

                        if (actionMethod != null)
                        {
                            actionMethod?.Invoke(sqliteConnection, parameter);
                        }

                        sqliteConnection.Close();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void Insert(Action<SQLiteConnection, object> actionMethod, SQLiteParameterCollection parameter)
        {
            try
            {
                if (File.Exists(this.FullName) == true)
                {
                    using (SQLiteConnection sqliteConnection = new SQLiteConnection(this.SqlConnectionString))
                    {
                        if (sqliteConnection.State != ConnectionState.Open)
                        {
                            sqliteConnection.Open();
                            this.IsOpen = true;
                        }

                        if (actionMethod != null)
                        {
                            actionMethod?.Invoke(sqliteConnection, parameter);
                        }

                        sqliteConnection.Close();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void Update(Action<SQLiteConnection, object> actionMethod, object parameter)
        {
            try
            {
                if (File.Exists(this.FullName) == true)
                {
                    using (SQLiteConnection sqliteConnection = new SQLiteConnection(this.SqlConnectionString))
                    {
                        if (sqliteConnection.State != ConnectionState.Open)
                        {
                            sqliteConnection.Open();
                            this.IsOpen = true;
                        }

                        if (actionMethod != null)
                        {
                            actionMethod?.Invoke(sqliteConnection, parameter);
                        }

                        sqliteConnection.Close();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void Delete(Action<SQLiteConnection, object> actionMethod, object parameter)
        {
            try
            {
                if (File.Exists(this.FullName) == true)
                {
                    using (SQLiteConnection sqliteConnection = new SQLiteConnection(this.SqlConnectionString))
                    {
                        if (sqliteConnection.State != ConnectionState.Open)
                        {
                            sqliteConnection.Open();
                            this.IsOpen = true;
                        }

                        if (actionMethod != null)
                        {
                            actionMethod?.Invoke(sqliteConnection, parameter);
                        }

                        sqliteConnection.Close();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion SQL DataBase Anweisung über Action

        private static object GetSQLiteValue(object value)
        {
            if (value == null)
            {
                return DBNull.Value;
            }

            Type type = value.GetType();

            // Nullable<T> ist bei einem nicht-null-Wert bereits
            // auf den tatsächlichen Werttyp reduziert.
            if (type.IsEnum)
            {
                return Convert.ChangeType(value, Enum.GetUnderlyingType(type));
            }

            if (value is Guid guid)
            {
                return guid.ToString().ToUpper();
            }

            if (value is DateTime dateTime)
            {
                return dateTime.ToString("yyyy-MM-dd HH:mm:ss");
            }

            if (value is DateTimeOffset dateTimeOffset)
            {
                return dateTimeOffset.ToString("o");
            }

            if (value is byte[] bytes)
            {
                return bytes;
            }

            if (value is bool boolean)
            {
                return boolean ? 1 : 0;
            }

            return value;
        }


        /// <summary>
        /// Lesen alle Columns/Tabelle der aktuellen SQLite Datenbank
        /// </summary>
        /// <returns>DataTable</returns>
        public DataTable GetSchema(TableSchemaTyp schemaTyp = TableSchemaTyp.Columns)
        {
            DataTable dataTableSchema = null;

            try
            {
                using (SQLiteConnection sqliteConnection = new SQLiteConnection(this.SqlConnectionString))
                {
                    if (sqliteConnection.State != ConnectionState.Open)
                    {
                        sqliteConnection.Open();
                        this.IsOpen = true;

                        dataTableSchema = new DataTable(schemaTyp.ToString());
                        dataTableSchema = sqliteConnection.GetSchema(schemaTyp.ToString());
                    }

                    sqliteConnection.Close();
                }

            }
            catch (Exception)
            {
                throw;
            }

            return dataTableSchema;
        }

        public DataTable Tables()
        {
            DataTable tables = null;

            try
            {
                using (SQLiteConnection sqliteConnection = new SQLiteConnection(this.SqlConnectionString))
                {
                    tables = new DataTable("Schema");

                    if (sqliteConnection.State != ConnectionState.Open)
                    {
                        sqliteConnection.Open();
                        this.IsOpen = true;

                        tables = sqliteConnection.GetSchema(TableSchemaTyp.Columns.ToString());
                        tables.Columns.Remove("TABLE_CATALOG");
                        tables.Columns.Remove("TABLE_SCHEMA");
                        tables.Columns.Remove("COLUMN_GUID");
                        tables.Columns.Remove("COLUMN_PROPID");
                        tables.Columns.Remove("COLUMN_HASDEFAULT");
                        tables.Columns.Remove("COLUMN_DEFAULT");
                        tables.Columns.Remove("COLUMN_FLAGS");
                        tables.Columns.Remove("TYPE_GUID");
                        tables.Columns.Remove("CHARACTER_MAXIMUM_LENGTH");
                        tables.Columns.Remove("CHARACTER_SET_CATALOG");
                        tables.Columns.Remove("CHARACTER_SET_SCHEMA");
                        tables.Columns.Remove("CHARACTER_SET_NAME");
                        tables.Columns.Remove("COLLATION_CATALOG");
                        tables.Columns.Remove("COLLATION_NAME");
                        tables.Columns.Remove("DOMAIN_CATALOG");
                        tables.Columns.Remove("DOMAIN_NAME");
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return tables;
        }

        public bool CheckIfColumnExists(string tableName, string columnName)
        {
            try
            {
                using (SQLiteConnection sqliteConnection = new SQLiteConnection(this.SqlConnectionString))
                {
                    sqliteConnection.Open();
                    this.IsOpen = true;
                    var cmd = sqliteConnection.CreateCommand();
                    cmd.CommandText = string.Format(CultureInfo.CurrentCulture, $"PRAGMA table_info({tableName})");

                    var reader = cmd.ExecuteReader();
                    int nameIndex = reader.GetOrdinal("Name");
                    while (reader.Read())
                    {
                        if (reader.GetString(nameIndex).Equals(columnName, StringComparison.OrdinalIgnoreCase))
                        {
                            return true;
                        }
                    }

                    sqliteConnection.Close();
                }
            }
            catch (Exception)
            {

                throw;
            }

            return false;
        }

        public bool Exist()
        {
            if (File.Exists(this.FullName) == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public long Length()
        {
            long result = 0;

            try
            {
                if (File.Exists(this.FullName) == true)
                {
                    FileInfo fi = new FileInfo(this.FullName);
                    result = fi.Length;
                }
            }
            catch (Exception)
            {
                throw;
            }

            return result;
        }

        public DateTime LastWriteTime()
        {
            DateTime result = new DateTime(1900, 1, 1);

            if (File.Exists(this.FullName) == true)
            {
                FileInfo fi = new FileInfo(this.FullName);
                result = fi.LastWriteTime;
            }

            return result;
        }

        public DateTime CreationTime()
        {
            DateTime result = new DateTime(1900, 1, 1);

            if (File.Exists(this.FullName) == true)
            {
                FileInfo fi = new FileInfo(this.FullName);
                result = fi.CreationTime;
            }

            return result;
        }

        public void Vacuum()
        {
            using (SQLiteConnection sqliteConnection = new SQLiteConnection(this.SqlConnectionString))
            {
                if (sqliteConnection.State != ConnectionState.Open)
                {
                    sqliteConnection.Open();
                    this.IsOpen = true;

                    using (SQLiteCommand cmd = new SQLiteCommand("vacuum", sqliteConnection))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                sqliteConnection.Close();
            }
        }

        public string Version()
        {
            string result = string.Empty;

            using (SQLiteConnection sqliteConnection = new SQLiteConnection(this.SqlConnectionString))
            {
                if (sqliteConnection.State != ConnectionState.Open)
                {
                    sqliteConnection.Open();
                    this.IsOpen = true;

                    using (SQLiteCommand cmd = new SQLiteCommand("SELECT SQLITE_VERSION()", sqliteConnection))
                    {
                        result = cmd.ExecuteScalar().ToString();
                    }
                }

                sqliteConnection.Close();
            }

            return result;
        }

        public List<Tuple<string, string, object, Type>> MetadataInformation()
        {
            List<Tuple<string, string, object, Type>> meta = new List<Tuple<string, string, object, Type>>();

            FileInfo fi = new FileInfo(this.FullName);
            if (fi.Exists == true)
            {
                meta.Add(new Tuple<string, string, object, Type>("Name", "FileInfo", fi.Name, typeof(string)));
                meta.Add(new Tuple<string, string, object, Type>("Path", "FileInfo", fi.FullName, typeof(string)));
                meta.Add(new Tuple<string, string, object, Type>("Length", "FileInfo", fi.Length, typeof(long)));
                meta.Add(new Tuple<string, string, object, Type>("LastWriteTime", "FileInfo", fi.LastWriteTime, typeof(DateTime)));
            }

            using (SQLiteConnection sqliteConnection = new SQLiteConnection(this.SqlConnectionString))
            {
                if (sqliteConnection.State != ConnectionState.Open)
                {
                    sqliteConnection.Open();
                    this.IsOpen = true;

                    using (SQLiteCommand cmd = new SQLiteCommand("vacuum", sqliteConnection))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                meta.Add(new Tuple<string, string, object, Type>("DataSource", "SQLiteConnection", sqliteConnection.DataSource, typeof(string)));
                meta.Add(new Tuple<string, string, object, Type>("DefaultTimeout", "SQLiteConnection", sqliteConnection.DefaultTimeout, typeof(int)));
                meta.Add(new Tuple<string, string, object, Type>("ServerVersion", "SQLiteConnection", sqliteConnection.ServerVersion, typeof(string)));

                sqliteConnection.Close();
            }

            return meta;
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1822:Member als statisch markieren", Justification = "<Ausstehend>")]
        private string ConnectStringToText(string databasePath)
        {
            SQLiteConnectionStringBuilder conString = new SQLiteConnectionStringBuilder();
            conString.DataSource = databasePath;
            conString.DefaultTimeout = 30;
            conString.SyncMode = SynchronizationModes.Off;
            conString.JournalMode = SQLiteJournalModeEnum.Memory;
            conString.PageSize = 65536;
            conString.CacheSize = 16777216;
            conString.FailIfMissing = false;
            conString.ReadOnly = false;
            conString.Version = 3;
            conString.UseUTF16Encoding = true;

            return conString.ToString();
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1822:Member als statisch markieren", Justification = "<Ausstehend>")]
        private async Task CopyFileAsync(string sourcePath, string destinationPath)
        {
            using (Stream source = File.Open(sourcePath, FileMode.Open))
            {
                using (Stream destination = File.Create(destinationPath))
                {
                    await source.CopyToAsync(destination);
                }
            }
        }

        #region Implement Dispose

        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool classDisposing = false)
        {
            if (this.classIsDisposed == false)
            {
                if (classDisposing == true)
                {
                    this.FullName = null;
                    this.Database = null;
                    this.SqlConnectionString = null;
                    this.IsOpen = false;
                    this.Connection = null;
                }
            }

            this.classIsDisposed = true;
        }

        #endregion Implement Dispose
    }

    public static class DbCommandExtensions
    {
        public static SqlCommandDump Dump(this DbCommand command)
        {
            ArgumentNullException.ThrowIfNull(command);

            return new SqlCommandDump(command);
        }
    }

    public sealed class SqlCommandDump
    {
        private readonly string _commandText;

        private readonly List<(string Name, DbType Type, object Value)> _parameters;

        internal SqlCommandDump(DbCommand command)
        {
            _commandText = command.CommandText;

            _parameters = new List<(string, DbType, object)>();

            foreach (DbParameter parameter in command.Parameters)
            {
                object value = parameter.Value;

                // Byte-Arrays kopieren, damit der Dump unabhängig bleibt
                if (value is byte[] bytes)
                {
                    value = bytes.ToArray();
                }

                _parameters.Add((parameter.ParameterName, parameter.DbType, value));
            }
        }

        public string ToSql()
        {
            string sql = _commandText;

            // Längere Parameternamen zuerst ersetzen
            foreach (var parameter in _parameters.OrderByDescending(p => p.Name.Length))
            {
                string pattern = Regex.Escape(parameter.Name) + @"(?![\w])";

                string value = FormatSqlValue(parameter.Value);

                sql = Regex.Replace(sql, pattern, _ => value);
            }

            return sql;
        }

        public override string ToString()
        {
            var sb = new StringBuilder();

            sb.AppendLine("========== SQL COMMAND ==========");
            sb.AppendLine();
            sb.AppendLine("SQL:");
            sb.AppendLine(_commandText);
            sb.AppendLine();
            sb.AppendLine("PARAMETERS:");

            if (_parameters.Count == 0)
            {
                sb.AppendLine("  <Keine Parameter>");
            }
            else
            {
                foreach (var parameter in _parameters)
                {
                    sb.AppendLine($"  {parameter.Name,-20} " + $"Type={parameter.Type,-12} " + $"Value={FormatSqlValue(parameter.Value)}");
                }
            }

            sb.AppendLine();
            sb.AppendLine("================================");

            return sb.ToString();
        }

        private static string FormatSqlValue(object value)
        {
            if (value is null || value == DBNull.Value)
            {
                return "NULL";
            }

            return value switch
            {
                string s => "'" + s.Replace("'", "''") + "'",

                char c => "'" + c.ToString().Replace("'", "''") + "'",

                bool b => b ? "1" : "0",

                byte[] bytes => "X'" + Convert.ToHexString(bytes) + "'",

                DateTime dt => "'" + dt.ToString("O", CultureInfo.InvariantCulture) + "'",

                DateTimeOffset dto => "'" + dto.ToString("O", CultureInfo.InvariantCulture) + "'",

                Guid guid => "'" + guid.ToString() + "'",

                _ when value.GetType().IsEnum => Convert.ToInt64(value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture),

                _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? "NULL"
            };
        }
    }
}
