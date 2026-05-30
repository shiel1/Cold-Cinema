using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ColdCinema.Views.WebPages
{
    public partial class SearchResults : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (bool.TryParse(Request.QueryString["discoverNoData"], out bool parsedDiscoverNoData) && parsedDiscoverNoData)
                LackOfDataDiv.Style.Add("display", "block");
        }
    }
}