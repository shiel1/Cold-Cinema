using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Classes
{
    public static class CompaniesModel
    {
        public static DataTable GetAllCompanies()
        {
            string query = "SELECT * FROM tblCompanies";;
            return MainModel.ExecuteMultiRowQuery(query);
        }

        public static Company GetCompanyByUserId(long userID)
        {
            string query = "SELECT * FROM tblCompanies WHERE fldRepresentativeID = @UserID";
            var parameters = new Dictionary<string, object> { { "@UserID", userID } };
            DataRow dr = MainModel.ExecuteSingleRowQuery(query, parameters);
            if (dr ==  null) return null;
            return new Company(dr["fldCompanyName"].ToString(), userID, long.Parse(dr["fldCompanyID"].ToString()));
        }

        public static Company GetCompanyByID(long companyID)
        {
            string query = "SELECT * FROM tblCompanies WHERE fldCompanyID = @CompanyID";
            var parameters = new Dictionary<string, object> { { "@CompanyID", companyID } };
            DataRow dr = MainModel.ExecuteSingleRowQuery(query, parameters);
            if (dr == null) return null;
            return new Company(dr["fldCompanyName"].ToString(), long.Parse(dr["fldRepresentativeID"].ToString()), companyID);
        }

        public static bool SaveCompany(long companyID, string companyName, long representativeID)
        {
            string query = "INSERT INTO tblCompanies (fldCompanyID, fldCompanyName, fldRepresentativeID) VALUES (@CompanyID, @CompanyName, @RepresentativeID)";
            var parameters = new Dictionary<string, object>
            {
                { "@CompanyID", companyID },
                { "@CompanyName", companyName },
                { "@RepresentativeID", representativeID }
            };
            return MainModel.ExecuteNonQuery(query, parameters) > 0;
        }

        public static bool DeleteCompany(long companyID)
        {
            string query = "DELETE FROM tblCompanies WHERE fldCompanyID = @ID";
            var parameters = new Dictionary<string, object> { { "@ID", companyID } };
            return MainModel.ExecuteNonQuery(query, parameters) > 0;
        }

        public static bool UpdateCompanyName(long companyID, string companyName)
        {
            string query = "UPDATE tblCompanies SET fldCompanyName = @Name WHERE fldCompanyID = @ID";
            var parameters = new Dictionary<string, object> { { "@Name", companyName }, { "@ID", companyID } };
            return MainModel.ExecuteNonQuery(query, parameters) > 0;
        }

        public static bool CheckIfUserIsPromoter(long userID)
        {
            string query = "SELECT * FROM tblCompanies WHERE fldRepresentativeID = @UserID";
            var parameters = new Dictionary<string, object> { { "@UserID", userID } };
            DataRow dr = MainModel.ExecuteSingleRowQuery(query, parameters);
            return dr != null;
        }

    }
}