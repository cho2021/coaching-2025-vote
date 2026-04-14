using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LocalDBTest : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        var user = new UserDataModel();
        user.user_id = 98;
        user.device_id = 98;
        user.platform_id = 98;
        user.name = "love";

        UserDataLocalDB _userDB = new UserDataLocalDB();

        //test 1
        //_userDB.AddOrUpdateUserData(user);
        //var users = _userDB.GetAllUserData();
        //var _user = _userDB.GetUserDataByIntField("user_id",1);
        //_userDB.DeleteDataByIntField("user_id",1);
        
        //test 2
        //_userDB.AddOrUpdateUserData(user);
        //_userDB.DeleteDataByStringField("name",user.name);
        
        //test 3
        //_userDB.AddOrUpdateUserData(user);
        // user.device_id = 87;
        // user.platform_id = 86;
        // user.name = "dmm4+++";
        //_userDB.AddOrUpdateUserData(user);
        //_userDB.GetDataCount();
        
        //_userDB.Close();
        DebugLogger.Log("For break point");
    }
}
