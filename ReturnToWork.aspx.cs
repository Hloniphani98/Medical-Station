using AMSAMedi.Datalayer.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AMSAMedi
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {


            //if (!string.IsNullOrEmpty(Request.QueryString["PatientID"]))
            //{
            //    int patientId = Convert.ToInt32(Request.QueryString["PatientID"]);

            //    var service = new EmployeeService();
            //    var PatientDetails = service.GetEmployeeById(patientId);


            //    EmployeeNameTextBox.Text = PatientDetails.FirstName;
            //    EmployeeNoTextBox.Text = Convert.ToString(PatientDetails.EmployeeNumber);
            //    DateTextBox.Text = DateTime.Now.ToString("yyyy-MM-dd");


            //}
            //else
            //{
            //    //Handle errror
            //}
        }
    }
}