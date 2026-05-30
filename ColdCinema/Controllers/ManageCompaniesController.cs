using ColdCinema.Models.Classes;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ColdCinema.Controllers
{
    public static class ManageCompaniesController
    {
        public static List<Company> GetAllCompanies()
        {
            DataTable dt = CompaniesModel.GetAllCompanies();
            List<Company> companies = new List<Company>();
            foreach (DataRow dr in dt.Rows)
            {
                Company company = new Company(dr["fldCompanyName"].ToString(), long.Parse(dr["fldRepresentativeID"].ToString()), long.Parse(dr["fldCompanyID"].ToString()));
                company.SetMovies();
                company.LinkUser();
                companies.Add(company);
            }
            return companies;
        }

        public static List<User> GetAllUsers()
        {
            DataTable dt = UsersModel.GetAllUsers();
            List<User> users = new List<User>();
            foreach (DataRow dr in dt.Rows)
            {
                int role = int.Parse(dr["fldRoleID"].ToString());
                if (role == 2)
                    users.Add(new User(
                        dr["fldUsername"].ToString(),
                        dr["fldPassword"].ToString(),
                        dr["fldEmail"].ToString(),
                        int.Parse(dr["fldRoleID"].ToString()),
                        DateTime.Parse(dr["fldRegistrationDate"].ToString()),
                        dr["fldCity"].ToString(),
                        long.Parse(dr["fldUserID"].ToString())
                    ));
            }
            return users;
        }

        public static bool SaveCompany(Company company)
        {
            company.LinkUser();
            if (company.User.RoleID != 6)
                UsersModel.ChangeRoleID(company.RepresentativeID, 3);
            return CompaniesModel.SaveCompany(company.CompanyID, company.CompanyName, company.RepresentativeID);
        }

        public static bool DeleteCompany(long companyID)
        {
            return CompaniesModel.DeleteCompany(companyID);
        }

        public static bool CheckIfUserIsPromoter(long userID)
        {
            return CompaniesModel.CheckIfUserIsPromoter(userID);
        }
    }
}