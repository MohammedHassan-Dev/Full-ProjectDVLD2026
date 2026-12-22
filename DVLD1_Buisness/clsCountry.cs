using DVLD1_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD1_Buisness
{
    public class clsCountry
    {
     public int ID {  get; set; }
        public string CountryName { get; set; }
        public clsCountry()
        {
            this.ID = ID;
            this.CountryName = CountryName;
        }
        private clsCountry(int ID,string CountryName)
        {
            this.ID = ID;
            this.CountryName = CountryName;
        }

        public static clsCountry Find(int ID)
        {
            string CountryNamne = "";
            if(clsCountryData.GetCountryInfoByID(ID, ref CountryNamne))
            
                return new clsCountry(ID,CountryNamne);
               else
                return null;
            
       

        }
        public static clsCountry Find(string CountryName)
        {
            int ID = -1;
            if (clsCountryData.GetCountryInfoByName(CountryName, ref ID))
            
                return new clsCountry(ID, CountryName);
               else
                return null;
            
        }
        public static DataTable GetAllCountries()
        {
            return clsCountryData.GetAllCountries();
        }
    }
}
 