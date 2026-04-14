using System.Data;
using System.Collections.Generic;

public class UserDataLocalDB : SqliteHelper
{
    public UserDataLocalDB():base(){
        table = "user_data";
    }

    public List<UserDataModel> GetAllUserData(){
        return FormatModels(GetAllData());
    }

    public List<UserDataModel> GetUserDataByIntField(string field,int value){
        return FormatModels(GetDataByIntField(field,value));
    }

    public void AddOrUpdateUserData(UserDataModel _user){
        if(CheckIfIntDataExist("user_id",_user.user_id)){
            UpdateUserDataByUserId(_user);
        }
        else
        {
            IDbCommand dbcmd = GetDbCommand();
            dbcmd.CommandText = "INSERT INTO user_data (user_id, device_id, platform_id, name) VALUES ('" +_user.user_id+ "' , '"+_user.device_id+"' , '"+_user.platform_id+"' , '"+_user.name+"')";
            dbcmd.ExecuteNonQuery();
        }
    }

    public void UpdateUserDataByUserId(UserDataModel newUserData){
        IDbCommand dbcmd = GetDbCommand();
        dbcmd.CommandText =
        "UPDATE " + table + " SET " 
        + " device_id = " + newUserData.device_id + ","
        + " platform_id = " + newUserData.platform_id + ","
        + " name " + " = '" + newUserData.name + "'"
        + " WHERE user_id " + " = " + newUserData.user_id;
        dbcmd.ExecuteNonQuery();
    }

    private List<UserDataModel> FormatModels(IDataReader reader){
        List<UserDataModel> users = new List<UserDataModel>();
        while(reader.Read()){
            UserDataModel _user = new UserDataModel();
            _user.user_id = int.Parse(reader[0].ToString());
            _user.device_id = int.Parse(reader[1].ToString());
            _user.platform_id = int.Parse(reader[2].ToString());
            _user.name = reader[3].ToString();
            users.Add(_user);
        }
        return users;
    }
    
}
