using DVLD1_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD1_Buisness
{
    public class clsApplicationTypes
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;
        public int ID { get; set; }
        public string Title { get; set; }
        public float Fees { get; set; }


        public clsApplicationTypes()
        {
            this.ID = -1;
            this.Title = "";
            this.Fees = 0;
            Mode = enMode.AddNew;
        }

        public clsApplicationTypes(int ID, string ApplicationTypeTitel, float ApplicationTypeFees)

        {
            this.ID = ID;
            this.Title = ApplicationTypeTitel;
            this.Fees = ApplicationTypeFees;
            Mode = enMode.Update;
        }




        public static clsApplicationTypes Find(int ID)
        {
            string Title = ""; float Fees = 0;

            if(clsApplicationTypesData.GetApplicationTypeInfoByID((int) ID ,ref Title, ref Fees ))
                return new clsApplicationTypes(ID, Title, Fees);
            else
                return null;    
        }


        private bool _AddNewApplicationType()
        {
            this.ID = clsApplicationTypesData.AddNewApplicationType(this.Title, this.Fees);
            return (this.ID != -1);
        }


        private bool _UpdateApplicationType()
        {
            return clsApplicationTypesData.UpdateApplicationType(this.ID, this.Title, this.Fees);
        }


       
        public static DataTable GetAllApplcationType()
        {
            return clsApplicationTypesData.GetAllApplicationTypes();
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewApplicationType())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateApplicationType();
            }

            return false;
        }

    }
}
