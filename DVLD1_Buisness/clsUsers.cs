using DVLD_Buisness;
using DVLD1_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLD1_Buisness
{
    public class clsUsers
    {
        public enum enMode {  AddNew = 0, Update = 1 }
       public enMode Mode = enMode.AddNew;
        public int UserID { get; set; }
        public int PersonID { get; set; }
       public clsPerson personInfo;
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }

        public clsUsers()
        {

            this.UserID = -1;
            this.PersonID = -1;
            this.UserName = "";
            this.Password = "";
            this.IsActive = true;
            Mode = enMode.AddNew;


        }
        private clsUsers(int UserID, int PersonID, string UserName, string Password,bool IsActive)
        {
            this.UserID = UserID;
            this.PersonID = PersonID;
            this.personInfo = clsPerson.Find(PersonID);
            this.UserName = UserName;
            this.Password = Password;
            this.IsActive = IsActive;
           
          
            Mode = enMode.Update;
        }




        public static clsUsers FindByUserID(int UserID)
        {
            int PersonID = -1;
            string UserName = "", Password = "";
            bool IsActive = false;

            bool isFound = clsUsersData.GetUserInfoByUserID(UserID, ref PersonID, ref UserName, ref Password, ref IsActive);
            if(isFound )
            
                return new clsUsers(UserID, PersonID, UserName, Password, IsActive);
            else
                return null;
                
            
        }
        public static clsUsers FindByPersonID(int PersonID)
        {
            int UserID = -1;
            string UserName = "", Password = "";
            bool IsActive = false;

            bool isFound = clsUsersData.GetUserInfoByPersonID(UserID, ref PersonID, ref UserName, ref Password, ref IsActive);
            if (isFound)

                return new clsUsers(UserID,PersonID ,UserName, Password, IsActive);
            else
                return null;


        }


        public static clsUsers FindByUsernameAndPassword(string UserName, string Password)
        {

            int UserID = -1;
            int PersonID = -1;

            bool IsActive = false;


            bool isFound = clsUsersData.GetUserInfoByUsernameAndPassword(UserName, Password, ref UserID,ref PersonID,ref IsActive);


            if (isFound)
                //we return new object of that User with the right data

                return new clsUsers(UserID, PersonID, UserName, Password, IsActive);
            else
                return null;

        }

        private bool _AddNewUser()
        {

            //call DataAccess Layer 
            this.UserID = clsUsersData.AddnewUser(this.PersonID,this.UserName,this.Password,this.IsActive);

            return (this.UserID != -1);



        }

        private bool _UpdateUser()
        {
            return clsUsersData.UpdateUser(this.UserID, this.PersonID, this.UserName, this.Password, this.IsActive);
        }






        public static DataTable GetAllUsers()
        {
            return clsUsersData.GetAllUser();
        }


        public static bool DeleteUser(int UserID)
        {
            return clsUsersData.DeleteUser(UserID);
        }



        public static bool isUserExist(int UserID)
        {
            return clsUsersData.IsUserExist(UserID);
        }

        public static bool isUserExist(string UserName)
        {
            return clsUsersData.IsUserExist(UserName);
        }

        public static bool isUserExistForPersonID(int PersonID)
        {
            return clsUsersData.IsUserExistForPersonID(PersonID);
        }


        public static bool ChangePassword(int UserID, string NewPassword)
        {
            return clsUsersData.ChangePassword(UserID, NewPassword);
        }




        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewUser())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateUser();

            }

            return false;
        }


















    }
}
