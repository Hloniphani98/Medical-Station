using AMSAMedi.Datalayer;
using AMSAMedi.Datalayer.Employee;
using AMSAMedi.Datalayer.MedicalHistory;
using AMSAMedi.Datalayer.OHNP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AMSAMedi
{
    public partial class Landingpage : System.Web.UI.Page
    {
        private readonly OHNPService _ohnpService = new OHNPService();
        private const string SESSION_REGION = "Region";
        private const string SESSION_OHNP = "OHNP_Name";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadOHNPDetails();
            }
            
        }
        protected void btnOption1_Click(object sender, EventArgs e)
        {
            if (btnOption1.Text == "Newcastle")
            {
                Session[SESSION_REGION] = btnOption1.Text;
                Session[SESSION_OHNP] = ddl_FE_OHNP.SelectedItem.Text;



                if (ddl_FE_OHNP.SelectedItem.Text == null || ddl_FE_OHNP.SelectedItem.Text == "None")
                {
                    lblMessage.Text = "Please select an OHNP first.";
                    return;
                }
                Response.Redirect("Index.aspx");
            }

        }

        protected void btnOption2_Click(object sender, EventArgs e) 
        {
            if (btnOption2.Text == "VanderbijlPark")
            {
                Session[SESSION_REGION] = btnOption2.Text;
                Session[SESSION_OHNP] = ddl_FE_OHNP.SelectedItem.Text;


                if (ddl_FE_OHNP.SelectedItem.Text == null || ddl_FE_OHNP.SelectedItem.Text == "None")
                {
                    lblMessage.Text = "Please select an OHNP first.";
                    return;
                }
                Response.Redirect("Index.aspx");
            }

        }

        private void LoadOHNPDetails()
        {
            try
            {
                List<OHNPDetails> ohnpList = _ohnpService.GetAllOHNPDetails();

                ddl_FE_OHNP.Items.Clear();

                ddl_FE_OHNP.Items.Add(new ListItem("None", "None"));

                if (ohnpList != null && ohnpList.Any())
                {
                    // Bind the data to the DropDownList
                    ddl_FE_OHNP.DataSource = ohnpList.Distinct();
                    ddl_FE_OHNP.DataTextField = "OHNPName";  // The column to display in the dropdown
                    ddl_FE_OHNP.DataValueField = "Id";       // The column to use as the value
                    ddl_FE_OHNP.DataBind();



                }

            }
            catch (Exception ex)
            {
                // Clear items and add an error message to the DropDownList
                ddl_FE_OHNP.Items.Clear();

            }
        }
    }
}
