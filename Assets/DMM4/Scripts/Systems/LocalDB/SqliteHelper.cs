using Mono.Data.Sqlite;
using System;
using System.Data;

public class SqliteHelper
{
    protected IDbConnection db_connection;
    protected string table ="";

    public SqliteHelper()
    {
        string conn = SetDataBaseClass.SetDataBase(DefineGameData.LocalDB);
        db_connection = new SqliteConnection(conn);
        db_connection.Open();
    }

    ~SqliteHelper()
    {
        db_connection.Close();
    }

    protected IDataReader GetDataByIntField(string field,int value)
    {
        IDbCommand dbcmd = GetDbCommand();
        dbcmd.CommandText = "SELECT * FROM " + table + " WHERE " + field + " = " + value;
        return dbcmd.ExecuteReader();
    }

    protected IDataReader GetDataByStringField(string field, string value)
    {
        IDbCommand dbcmd = GetDbCommand();
        dbcmd.CommandText = "SELECT * FROM " + table + " WHERE " + field + " = '" + value + "'";
        return dbcmd.ExecuteReader();
    }

    public virtual void DeleteDataByIntField(string field, int value)
    {
        IDbCommand dbcmd = GetDbCommand();
        dbcmd.CommandText =
        "DELETE FROM " + table + " WHERE " + field + " = " + value;
        dbcmd.ExecuteNonQuery();
    }

    public virtual void DeleteDataByStringField(string field, string value)
    {
        IDbCommand dbcmd = GetDbCommand();
        dbcmd.CommandText =
        "DELETE FROM " + table + " WHERE " + field + " = '" + value + "'";
        dbcmd.ExecuteNonQuery();
    }

    protected IDataReader GetAllData()
    {
        IDbCommand dbcmd = db_connection.CreateCommand();
        dbcmd.CommandText =
            "SELECT * FROM " + table;
        IDataReader reader = dbcmd.ExecuteReader();
        return reader;
    }

    protected void DeleteAllData()
    {
        IDbCommand dbcmd = db_connection.CreateCommand();
        dbcmd.CommandText = "DROP TABLE IF EXISTS " + table;
        dbcmd.ExecuteNonQuery();
    }

    public int GetDataCount()
    {
        IDbCommand dbcmd = db_connection.CreateCommand();
        dbcmd.CommandText =
            "SELECT COUNT(*) FROM " + table;
        return Convert.ToInt32(dbcmd.ExecuteScalar());
    }

    protected IDataReader GetFieldLatestTimeStamp(string field)
    {
        IDbCommand dbcmd = GetDbCommand();
        dbcmd.CommandText =
            "SELECT * FROM " + table + " ORDER BY " + field + " DESC LIMIT 1";
        return dbcmd.ExecuteReader();
    }

    protected bool CheckIfIntDataExist(string field, int value){
        IDbCommand dbcmd = GetDbCommand();
        dbcmd.CommandText = 
            "SELECT EXISTS(SELECT "+
            1 +
            " FROM " + table +
            " WHERE " + field +
            " = " + value + ")";
        return Convert.ToBoolean(dbcmd.ExecuteScalar());
    }

    protected bool CheckIfStringDataExist(string field, string value){
        IDbCommand dbcmd = GetDbCommand();
        dbcmd.CommandText = 
            "SELECT EXISTS(SELECT "+
            1 +
            " FROM " + table +
            " WHERE " + field +
            " = '" + value + "'" + ")";
        return Convert.ToBoolean(dbcmd.ExecuteScalar());
    }

    protected IDbCommand GetDbCommand()
    {
        return db_connection.CreateCommand();
    }
    
    public void Close()
    {
        db_connection.Close();
    }
}
