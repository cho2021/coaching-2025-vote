using System.Data;
using System.Collections.Generic;


public class UserQuestLocalDB : SqliteHelper
{
    public UserQuestLocalDB():base(){
        table = "user_quest";
    }

    public List<UserQuestModel> GetAllUserQuestData(){
        return FormatModels(GetAllData());
    }

    public List<UserQuestModel> GetUserQuestDataByIntField(string field,int value){
        return FormatModels(GetDataByIntField(field,value));
    }

    public void AddOrUpdateUserData(UserQuestModel _quest){
        if(CheckIfIntDataExist("user_id",_quest.user_id)){
            UpdateUserDataByUserId(_quest);
        }
        else
        {
            IDbCommand dbcmd = GetDbCommand();
            dbcmd.CommandText = "INSERT INTO user_quest (user_id, quest_id, status, score) VALUES ('" +_quest.user_id+ "' , '"+_quest.quest_id+"' , '"+_quest.status+"' , '"+_quest.score+"')";
            dbcmd.ExecuteNonQuery();
        }
    }

    public void UpdateUserDataByUserId(UserQuestModel newUserQuestData){
        IDbCommand dbcmd = GetDbCommand();
        dbcmd.CommandText =
        "UPDATE " + table + " SET " 
        + " user_id = " + newUserQuestData.user_id + ","
        + " quest_id = " + newUserQuestData.quest_id + ","
        + " status " + " = '" + newUserQuestData.status + ","
        + " score " + " = " + newUserQuestData.score + ","
        + " clear_time " + " = '" + newUserQuestData.clear_time + "'"
        + " WHERE user_id " + " = " + newUserQuestData.user_id;
        dbcmd.ExecuteNonQuery();
    }

    private List<UserQuestModel> FormatModels(IDataReader reader){
        List<UserQuestModel> quests = new List<UserQuestModel>();
        while(reader.Read()){
            UserQuestModel _quest = new UserQuestModel();
            _quest.user_id = int.Parse(reader[0].ToString());
            _quest.quest_id = int.Parse(reader[1].ToString());
            _quest.status = int.Parse(reader[2].ToString());
            _quest.score = int.Parse(reader[3].ToString());
            _quest.clear_time = reader[3].ToString();
            quests.Add(_quest);
        }
        return quests;
    }
}
