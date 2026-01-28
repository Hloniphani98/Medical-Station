using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Diagnostics.Tracing;
using System.EnterpriseServices;
using System.EnterpriseServices.CompensatingResourceManager;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Lifetime;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AMSAMedi.Datalayer;
using AMSAMedi.Datalayer.Disability_Incapacity;
using AMSAMedi.Datalayer.Employee;
using AMSAMedi.Datalayer.FirmManagement;
using AMSAMedi.Datalayer.InjuryonDuty;
using AMSAMedi.Datalayer.MedicalExit;
using AMSAMedi.Datalayer.MedicalHistory;
using AMSAMedi.Datalayer.OccupDiseases;
using AMSAMedi.Datalayer.OHNP;
using AMSAMedi.Datalayer.Other;
using AMSAMedi.Datalayer.ReturnToWork;
using AMSAMedi.Datalayer.WorkHistorys;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Office2016.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using DataTable = System.Data.DataTable;
using Text = DocumentFormat.OpenXml.Wordprocessing.Text;
using WebCheckBox = System.Web.UI.WebControls.CheckBox;
using WebControl = System.Web.UI.Control;
using WebControlsListItem = System.Web.UI.WebControls.ListItem;




namespace AMSAMedi
{
    public partial class Index : System.Web.UI.Page
    {
        //Declarations
        private readonly OHNPService _ohnpService = new OHNPService();
        private readonly FirmService _firmService = new FirmService();
        private readonly EmployeeService _employeeService = new EmployeeService();
        private readonly ExposuresService _exposuresService = new ExposuresService();
        private readonly MedicalHistoryService _MedicalHistoryService = new MedicalHistoryService();
        private readonly WorkHistoryService _WorkHistoryService = new WorkHistoryService();
        private readonly ReturnToWorkService _RtwService = new ReturnToWorkService();
        private readonly MedicalExitService _medicalExitService = new MedicalExitService();
        private ReturnToWorkData rtwHolder;
        private const string SESSION_REGION = "Region";
        private const string SESSION_OHNP = "OHNP_Name";




        #region Page_Load
        protected void Page_Load(object sender, EventArgs e)
        {
            //Page.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;
            // Query string check, applies to all requests

            if (Request.QueryString["reset"] == "true")
            {
                ResetApplication();
            }

            // Logic for initial page load (not a postback)
            if (!IsPostBack)
            {
                var region = Session[SESSION_REGION] as string;
                var selectedOHNP = Session[SESSION_OHNP] as string;

                if (region != null && selectedOHNP != null)
                {
                    InitializePage();
                }
                else
                {
                    string script = "alert('Please select a region.'); window.location='Landingpage.aspx';";
                    ClientScript.RegisterStartupScript(this.GetType(), "alertRedirect", script, true);
                }
                
            }

            // Logic for postbacks
            if (IsPostBack)
            {
                var region = Session[SESSION_REGION] as string;
                var selectedOHNP = Session[SESSION_OHNP] as string;

                if (region != null)
                {
                    HandlePostBackEvents();
                    // Maintain the visibility state of the outer div
                    ExamTypeCheckboxesOuter.Style["display"] = rb_AdHoc.Checked ? "block" : "none";
                }
                else
                {
                    string script = "alert('Please select a region.'); window.location='Landingpage.aspx';";
                    ClientScript.RegisterStartupScript(this.GetType(), "alertRedirect", script, true);
                }

            }
        }

        private void InitializePage()
        {
            // Load initial data and setup
            LoadOHNPDetails();
            LoadFirms();
            LoadAllPatients();
            PopulateDropDownList();
            // LoadWorkHistory();

            // Handle LastSavedEmployee session
            if (Session["LastSavedEmployee"] is EmployeeMedicalInfo employee)
            {
                PopulatePatientDetails(employee);
                EditPatientLink.Attributes.Add("class", "Enabled");
            }

            // Determine the state of the checkbox
            cbxNoRestrictions.Checked = false;

            // Enable/Disable Commencement TextBox
            Commencement.Enabled = false;

            divRestrictions.Visible = true;


            // Handle LastSavedReturnToWork session
            if (Session["LastSavedReturnToWork"] is ReturnToWorkData returnToWorkData)
            {
                PopulateReturnToWork(returnToWorkData);
                //rtwHolder = returnToWorkData;
                Session.Remove("LastSavedReturnToWork");
                btnSaveRTW.Enabled = false;
                btnSaveRTW.Visible = false;

                string script2 = @"
                    const div = document.getElementById('RTWServices');
                    if (div) {
                        const fields = div.querySelectorAll('input:not([type=""button""]):not([type=""submit""]):not([type=""reset""]), textarea, select');
                        fields.forEach(field => {
                            field.disabled = true; // Disable the field
                        });
                    }
                ";
                ClientScript.RegisterStartupScript(this.GetType(), "DisableFields", script2, true);
            }
            else
            {
                btnSaveRTW.Enabled = true;
                btnSaveRTW.Visible = true;
            }



            // Handle LastSavedOccupDiseases session
            if (Session["LastSavedOccupDiseases"] is OccupationalDiseases occupationalDiseases)
            {
                PopulateOccupationalDiseases(occupationalDiseases);
                Session.Remove("LastSavedOccupDiseases");
                btnSaveOccuptional.Enabled = false;
                btnSaveOccuptional.Visible = false;

                string script3 = @"
                    const div = document.getElementById('ODServices');
                    if (div) {
                        const fields = div.querySelectorAll('input:not([type=""button""]):not([type=""submit""]):not([type=""reset""]), textarea, select');
                        fields.forEach(field => {
                            field.disabled = true; // Disable the field
                        });
                    }
                ";
                ClientScript.RegisterStartupScript(this.GetType(), "DisableFields", script3, true);
            }
            else
            {
                btnSaveOccuptional.Enabled = true;
                btnSaveOccuptional.Visible = true;
            }

            //new feature Injury Duty 30/04/2025
            // Handle lastInjuryDuty session
            if (Session["LastSavedinjury"] is InjuryDuty injuryduty)
            {
                PopulateInjuryduty(injuryduty);
                Session.Remove("LastSavedinjury");
                btnsaveInjury.Enabled = false;
                btnsaveInjury.Visible = false;

                string script3 = @"
                    const div = document.getElementById('InjuryOD');
                    if (div) {
                        const fields = div.querySelectorAll('input:not([type=""button""]):not([type=""submit""]):not([type=""reset""]), textarea, select');
                        fields.forEach(field => {
                            field.disabled = true; // Disable the field
                        });
                    }
                ";
                ClientScript.RegisterStartupScript(this.GetType(), "DisableFields", script3, true);
            }
            else
            {
                btnsaveInjury.Enabled = true;
                btnsaveInjury.Visible = true;
            }

            // Handle Medical Exit session 15/05/2025
            if (Session["LastSavedMedExit"] is MedicalExitobj MedExitdata) {
                PopulateMedicalExit(MedExitdata);
                Session.Remove("LastSavedMedExit");
                btnSaveMedExit.Enabled = false;
                btnSaveMedExit.Visible = false;
                
                string script3 = @"
                    const div = document.getElementById('MedicalExit');
                    if (div) {
                        const fields = div.querySelectorAll('input:not([type=""button""]):not([type=""submit""]):not([type=""reset""]), textarea, select');
                        fields.forEach(field => {
                            field.disabled = true; // Disable the field
                        });
                    }
                ";
                ClientScript.RegisterStartupScript(this.GetType(), "DisableFields", script3, true);

            }
            else
            {
                btnSaveMedExit.Enabled= true;
                btnSaveMedExit.Visible = true;  
            }

            if (Session["LastSavedDisabilityIncap"] is DisabilityIncapacity disability)
            {
                PopulateDisablitynIncapacity(disability);
                Session.Remove("LastSavedDisabilityIncap");

                btnsaveDisability.Enabled = false;
                btnsaveDisability.Visible = false;
                btnShowAuditTrail.Visible = true;
                btnShowAuditTrail.Enabled = true;

                gvAuditTrailHistory.Visible = false;
                auditTrailSection.Visible = false;

                string script2 = @"
                    const div = document.getElementById('Disability');
                    if (div) {
                        const fields = div.querySelectorAll('input:not([type=""button""]):not([type=""submit""]):not([type=""reset""]), textarea, select');
                        fields.forEach(field => {
                            field.disabled = true; // Disable the field
                        });
                    }
                ";
                ClientScript.RegisterStartupScript(this.GetType(), "DisableFields", script2, true);
            }
            else
            {
                btnsaveDisability.Enabled = true;
                btnsaveDisability.Visible = true;
                btnShowAuditTrail.Visible = false;
                btnShowAuditTrail.Enabled = false;
            }

        }
        


        private void HandlePostBackEvents()
        {
            // Handle postback-specific events
            string eventTarget = Request["__EVENTTARGET"];
            if (eventTarget == "EditPatientLink")
            {
                // Check for session and populate fields
                if (Session["SelectedEmployeeId"] is int selectedID)
                {
                    EmployeeMedicalInfo employee = _employeeService.GetEmployeeById(selectedID);
                    if (employee != null)
                    {
                        PopulateEditPatientDetails(employee, selectedID);
                        overlay.Style["display"] = "block";
                        EditPopupForm.Style["display"] = "block";
                    }
                }
            }
            //LastSavedReturnHistory

            // Handle LastSavedMedicalHistory session
            if (Session["LastSavedMedicalHistory"] is MedicalHistoryDetails medicalHistory)
            {
                PopulateMedicalHistory(medicalHistory);
                Session.Remove("LastSavedMedicalHistory");
                btn_SaveFittness.Enabled = false;
                btn_SaveFittness.Visible = false;

                string listBoxClientID = lstWorkHistory.ClientID;

                string script1 = @"
                        document.addEventListener('DOMContentLoaded', function() {
                            const div = document.getElementById('FitnessServices');
                            if (div) {
                                const fields = div.querySelectorAll('input:not([type=""button""]):not([type=""submit""]):not([type=""reset""]), textarea, select');
                                fields.forEach(function(field) {
                                    field.disabled = true; // Disable the field
                                });
                            }

                            // Handle the ListBox specifically
                            const listBox = document.getElementById('" + listBoxClientID + @"');
                            if (listBox) {
                                listBox.disabled = true; // Disable the ListBox
                            }
                        });
                    ";


                ClientScript.RegisterStartupScript(this.GetType(), "DisableFields", script1, true);
            }
            else
            {
                btn_SaveFittness.Enabled = true;
                btn_SaveFittness.Visible = true;
            }

            // Handle LastSavedReturnToWork session
            if (Session["LastSavedReturnToWork"] is ReturnToWorkData returnToWorkData)
            {
                PopulateReturnToWork(returnToWorkData);
                //rtwHolder = returnToWorkData;
                Session.Remove("LastSavedReturnToWork");
                btnSaveRTW.Enabled = false;
                btnSaveRTW.Visible = false;

                string script2 = @"
                    const div = document.getElementById('RTWServices');
                    if (div) {
                        const fields = div.querySelectorAll('input:not([type=""button""]):not([type=""submit""]):not([type=""reset""]), textarea, select');
                        fields.forEach(field => {
                            field.disabled = true; // Disable the field
                        });
                    }
                ";
                ClientScript.RegisterStartupScript(this.GetType(), "DisableFields", script2, true);
            }
            else
            {
                btnSaveRTW.Enabled = true;
                btnSaveRTW.Visible = true;
            }

            // Handle LastSavedOccupDiseases session
            if (Session["LastSavedOccupDiseases"] is OccupationalDiseases occupationalDiseases)
            {
                PopulateOccupationalDiseases(occupationalDiseases);
                Session.Remove("LastSavedOccupDiseases");
                btnSaveOccuptional.Enabled = false;
                btnSaveOccuptional.Visible = false;

                string script3 = @"
                    const div = document.getElementById('ODServices');
                    if (div) {
                        const fields = div.querySelectorAll('input:not([type=""button""]):not([type=""submit""]):not([type=""reset""]), textarea, select');
                        fields.forEach(field => {
                            field.disabled = true; // Disable the field
                        });
                    }
                ";
                ClientScript.RegisterStartupScript(this.GetType(), "DisableFields", script3, true);
            }
            else
            {
                btnSaveOccuptional.Enabled = true;
                btnSaveOccuptional.Visible = true;
            }

            // Handle lastInjuryDuty session
            if (Session["LastSavedinjury"] is InjuryDuty injuryduty)
            {
                PopulateInjuryduty(injuryduty);
                Session.Remove("LastSavedinjury");
                btnsaveInjury.Enabled = false;
                btnsaveInjury.Visible = false;

                string script3 = @"
                    const div = document.getElementById('InjuryOD');
                    if (div) {
                        const fields = div.querySelectorAll('input:not([type=""button""]):not([type=""submit""]):not([type=""reset""]), textarea, select');
                        fields.forEach(field => {
                            field.disabled = true; // Disable the field
                        });
                    }
                ";
                ClientScript.RegisterStartupScript(this.GetType(), "DisableFields", script3, true);
            }
            else
            {
                btnsaveInjury.Enabled = true;
                btnsaveInjury.Visible = true;
            }
            //handle last saved med exit
            if (Session["LastSavedMedExit"] is MedicalExitobj MedExitdata)
            {
                PopulateMedicalExit(MedExitdata);
                Session.Remove("LastSavedMedExit");
                btnSaveMedExit.Enabled = false;
                btnSaveMedExit.Visible = false;

                string script3 = @"
                    const div = document.getElementById('MedicalExit');
                    if (div) {
                        const fields = div.querySelectorAll('input:not([type=""button""]):not([type=""submit""]):not([type=""reset""]), textarea, select');
                        fields.forEach(field => {
                            field.disabled = true; // Disable the field
                        });
                    }
                ";
                ClientScript.RegisterStartupScript(this.GetType(), "DisableFields", script3, true);

            }
            else
            {
                btnSaveMedExit.Enabled = true;
                btnSaveMedExit.Visible = true;
            }

            if (Session["LastSavedDisabilityIncap"] is DisabilityIncapacity disability)
            {
                PopulateDisablitynIncapacity(disability);
                Session.Remove("LastSavedDisabilityIncap");

                btnsaveDisability.Enabled = false;
                btnsaveDisability.Visible = false;
                btnShowAuditTrail.Visible = true;
                btnShowAuditTrail.Enabled = true;
                gvAuditTrailHistory.Visible = false;
                auditTrailSection.Visible = false;
                string script2 = @"
                    const div = document.getElementById('Disability');
                    if (div) {
                        const fields = div.querySelectorAll('input:not([type=""button""]):not([type=""submit""]):not([type=""reset""]), textarea, select');
                        fields.forEach(field => {
                            field.disabled = true; // Disable the field
                        });
                    }
                ";
                ClientScript.RegisterStartupScript(this.GetType(), "DisableFields", script2, true);
            }
            else
            {
                btnsaveDisability.Enabled = true;
                btnsaveDisability.Visible = true;
                btnShowAuditTrail.Visible = false;
                btnShowAuditTrail.Enabled = false;
            }
        }


        #endregion

        #region Other
        public void Reset()
        {
            Session.Remove("LastSavedEmployee");
            Session.Remove("LastSavedMedicalHistory");
            Session.Remove("LastSavedReturnToWork");
            Session.Remove("LastSavedOccupDiseases");
            Session.Remove("LastSavedinjury");
            Session.Remove("LastSavedMedExit");
            Session.Remove("LastSavedDisabilityIncap");

           // Response.Redirect(Request.RawUrl);
        }

        private void ResetApplication()
        {
            // Clear all session variables
            Session.Clear();

            // Abandon the session
            Session.Abandon();



            // Redirect to a specific page or reload the current page
            Response.Redirect("Landingpage.aspx");
        }


        private void PopulateDropDownList()
        {
            try
            {
                // Retrieve all exposures
                var exposures = _exposuresService.GetAllExposures();

                // Clear existing items
                slt_FE_PlantArea.Items.Clear();

                // Check if exposures exist
                if (exposures != null && exposures.Any())
                {
                    // Add a default "Select Section" item
                    slt_FE_PlantArea.Items.Add(new WebControlsListItem("-- Select Section --", ""));

                    // Bind the data directly to the DropDownList
                    slt_FE_PlantArea.DataSource = exposures.Distinct();
                    slt_FE_PlantArea.DataTextField = "Section";  // The column to display in the dropdown
                    slt_FE_PlantArea.DataValueField = "Id"; // The column to use as the value
                    slt_FE_PlantArea.DataBind();
                }
                else
                {
                    // Add a default item if no exposures are available
                    slt_FE_PlantArea.Items.Add(new WebControlsListItem("-- No Sections Available --", ""));
                }
            }
            catch (Exception ex)
            {
                // Log the exception (adjust based on your logging implementation)
                Console.WriteLine($"Error populating dropdown: {ex.Message}");

                // Clear items and add an error message
                slt_FE_PlantArea.Items.Clear();
                slt_FE_PlantArea.Items.Add(new WebControlsListItem("-- Error Loading Sections --", ""));
            }
        }


        protected void slt_FE_PlantArea_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedExposure = _exposuresService.GetExposureDetailsByValue(slt_FE_PlantArea.SelectedValue);



            lbl_FE_Exposure.Text = string.IsNullOrEmpty(selectedExposure) ? "" : selectedExposure;



        }


        //Hiding Additional Tests
        protected void rb_CheckedChanged(object sender, EventArgs e)
        {
            // Show or hide the ExamTypeCheckboxesOuter based on the selected radio button
            if (rb_AdHoc.Checked || rb_OHNPFollowUp.Checked)
            {
                ExamTypeCheckboxesOuter.Style["display"] = "block"; // Show the div
            }
            else
            {
                ExamTypeCheckboxesOuter.Style["display"] = "none"; // Hide the div

                // Clear all checkboxes within ExamTypeCheckboxes
                ClearCheckBoxes();
            }
        }


        // Method to clear all checkboxes inside ExamTypeCheckboxes
        private void ClearCheckBoxes()
        {
            foreach (WebControl control in ExamTypeCheckboxesOuter.Controls)
            {
                if (control is WebCheckBox checkBox)
                {
                    checkBox.Checked = false; // Uncheck the checkbox
                }
            }
        }

        protected void cbxNoRestrictions_CheckedChanged(object sender, EventArgs e)
        {
            // Determine the state of the checkbox
            bool isChecked = cbxNoRestrictions.Checked;

            // Enable/Disable Commencement TextBox
            Commencement.Enabled = isChecked;

            divRestrictions.Visible = !isChecked;
            // Loop through controls in divRestrictions and disable them
            foreach (WebControl control in divRestrictions.Controls)
            {
                if (control is TextBox)
                {
                    ((TextBox)control).Enabled = !isChecked;
                }
                else if (control is WebCheckBox)
                {
                    ((WebCheckBox)control).Enabled = !isChecked;
                }
            }
        }

        #endregion
        #region OHNPSection
        // Save button click event
        protected void btnSaveOHNP_Click(object sender, EventArgs e)
        {
            try
            {
                OHNPDetails details = GetOHNPDetailsFromForm();
                _ohnpService.SaveOHNPDetails(details);
                LoadOHNPDetails();

                txtOHNPName.Text = "";
                txtClockNumber.Text = "";
                txtSancNumber.Text = "";
                txtQualification.Text = "";
                rbDiscontinuedYes.Checked = false;


            }
            catch (Exception ex)
            {
                // Handle exception (log or display error)
            }
        }


        // Populate TextBoxes and CheckBox when an item is selected in ListBox
        protected void lstOHNPFound_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int selectedId = int.Parse(lstOHNPFound.SelectedValue);
                OHNPDetails details = _ohnpService.GetOHNPDetailsById(selectedId);

                if (details != null)
                {
                    txtOHNPName.Text = details.OHNPName;
                    txtClockNumber.Text = details.ClockNum;
                    txtSancNumber.Text = details.SancNum;
                    txtQualification.Text = details.Qualification;
                    // Set the state of the radio buttons based on the Discontinue property
                    rbDiscontinuedYes.Checked = details.Discontinue; // true = "Yes"
                    rbDiscontinuedNo.Checked = !details.Discontinue; // false = "No"
                }

                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "OpenOHNPPopupForm;", true);

                
                
            }
            catch (Exception ex)
            {
                // Handle exception
            }
        }

        // Load all OHNP details into the ListBox
        private void LoadOHNPDetails()
        {
            try
            {
                List<OHNPDetails> ohnpList = _ohnpService.GetAllOHNPDetails();
                lstOHNPFound.Items.Clear();
                ddl_FE_OHNP.Items.Clear();


                if (ohnpList != null && ohnpList.Any())
                {
                    foreach (var ohnp in ohnpList)
                    {

                        lstOHNPFound.Items.Add(new WebControlsListItem(ohnp.OHNPName.Trim(), ohnp.Id.ToString()));
                    }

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





        // Get OHNP details from the form
        private OHNPDetails GetOHNPDetailsFromForm()
        {
            return new OHNPDetails
            {
                OHNPName = txtOHNPName.Text,
                ClockNum = txtClockNumber.Text,
                SancNum = txtSancNumber.Text,
                Qualification = txtQualification.Text,
                Discontinue = rbDiscontinuedYes.Checked
            };
        }

        #endregion

        #region Firm Management

        protected void btnSaveFirm_Click(object sender, EventArgs e)
        {
            try
            {
                // Retrieve form values
                FirmDetails firmDetails = GetFirmDetailsFromForm();

                // Save the details to the database
                _firmService.SaveFirmDetails(firmDetails);

                // Reload the list
                LoadFirms();

                // Optionally clear the form after saving
                ClearFormFields();

                // lblMessage.Text = "Firm details saved successfully!";
            }
            catch (Exception ex)
            {
                //lblMessage.Text = $"Error: {ex.Message}";
            }
        }



        protected void lstFirmsFound_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {


                int selectedId = int.Parse(lstFirmsFound.SelectedValue);
                FirmDetails firmDetails = _firmService.GetFirmDetailsById(selectedId);

                if (firmDetails != null)
                {
                    PopulateFormFields(firmDetails);
                }

                Console.WriteLine(selectedId);
                ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "OpenFirmPopupForm;", true);


                //ScriptManager.RegisterStartupScript(this, GetType(), "Popup", "document.getElementById('FirmPopupForm').style.display='block';", true);
                //lblMessage.Text = "Firm details loaded successfully!";
            }
            catch (Exception ex)
            {
                // lblMessage.Text = $"Error: {ex.Message}";
            }
        }


        private void LoadFirms()
        {
            try
            {
                List<FirmDetails> firms = _firmService.GetAllFirms();

                lstFirmsFound.Items.Clear();
                lstWHFirms.Items.Clear();
                foreach (var firm in firms)
                {
                    lstFirmsFound.Items.Add(new WebControlsListItem(firm.FirmName, firm.Id.ToString()));
                    lstWHFirms.Items.Add(new WebControlsListItem(firm.FirmName, firm.Id.ToString()));
                }
            }
            catch (Exception ex)
            {
                // lblMessage.Text = $"Error: {ex.Message}";

            }
        }

        private FirmDetails GetFirmDetailsFromForm()
        {
            return new FirmDetails
            {
                FirmName = txtFirmName.Text,
                ContactPerson = txtContactPerson.Text,
                PhysicalAddress1 = txtPhysicalAddress1.Text,
                PhysicalAddress2 = txtPhysicalAddress2.Text,
                PhysicalAddress3 = txtPhysicalAddress3.Text,
                City = TextBox1.Text,
                PostalCode1 = txtPostalCode1.Text,
                POBox1 = txtPOBox1.Text,
                POBox2 = txtPOBox2.Text,
                POBoxCity = txtBoxCityTown.Text,
                PostalCode2 = txtPostalCode2.Text,
                TelNum1 = TextBox2.Text,
                TelNum2 = TextBox3.Text,
                CellNum = TextBox3.Text,
                Email = txtEmail.Text,
                TaxNum = txtTaxNumber.Text,
                SAPNumber = txtSapAccountNumber.Text
            };
        }

        private void PopulateFormFields(FirmDetails firmDetails)
        {
            txtFirmName.Text = firmDetails.FirmName;
            txtContactPerson.Text = firmDetails.ContactPerson;
            txtPhysicalAddress1.Text = firmDetails.PhysicalAddress1;
            txtPhysicalAddress2.Text = firmDetails.PhysicalAddress2;
            txtPhysicalAddress3.Text = firmDetails.PhysicalAddress3;
            TextBox1.Text = firmDetails.City;
            txtPostalCode1.Text = firmDetails.PostalCode1;
            txtPOBox1.Text = firmDetails.POBox1;
            txtPOBox2.Text = firmDetails.POBox2;
            txtBoxCityTown.Text = firmDetails.POBoxCity;
            txtPostalCode2.Text = firmDetails.PostalCode2;
            TextBox2.Text = firmDetails.TelNum1;
            TextBox3.Text = firmDetails.TelNum2;
            txtEmail.Text = firmDetails.Email;
            txtTaxNumber.Text = firmDetails.TaxNum;
            txtSapAccountNumber.Text = firmDetails.SAPNumber;
        }

        private void ClearFormFields()
        {
            txtFirmName.Text = string.Empty;
            txtContactPerson.Text = string.Empty;
            txtPhysicalAddress1.Text = string.Empty;
            txtPhysicalAddress2.Text = string.Empty;
            txtPhysicalAddress3.Text = string.Empty;
            TextBox1.Text = string.Empty;
            txtPostalCode1.Text = string.Empty;
            txtPOBox1.Text = string.Empty;
            txtPOBox2.Text = string.Empty;
            txtBoxCityTown.Text = string.Empty;
            txtPostalCode2.Text = string.Empty;
            TextBox2.Text = string.Empty;
            TextBox3.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtTaxNumber.Text = string.Empty;
            txtSapAccountNumber.Text = string.Empty;
        }

        #endregion

        #region EmployeeInfo

        protected void btnCreatePatient_Click(object sender, EventArgs e)
        {
            

            try
            {
                

                
                string t_PersonalArea = "";
                string t_PersonalAreaDesc = "";
                string t_PersonalSubAreaDesc = "";
                string t_PayrollArea = "";
                string t_PositionDesc = "";
                string t_RufNM = "";

                if (Session["CreatedEmployee"] is EmployeeMedicalInfo employeeCreated)
                {
                    t_PersonalArea = employeeCreated.PersonalArea;
                    t_PersonalAreaDesc = employeeCreated.PersonalAreaDesc;
                    t_PersonalSubAreaDesc = employeeCreated.PersonalSubAreaDesc;
                    t_PayrollArea = employeeCreated.PayrollArea;
                    t_PositionDesc = employeeCreated.PositionDesc;
                    t_RufNM = employeeCreated.RufNM;
                        
                }


                // Map form inputs to EmployeeMedicalInfo object
                var employee = new EmployeeMedicalInfo
                {
                    RsaId = txtIDNumber.Text,
                    PassportNum = txtPassport.Text,
                    Surname = txtSurname.Text.ToUpper(),
                    Initials = txtInitials.Text.ToUpper(),
                    FirstName = txtFirstName.Text.ToUpper(),
                    CellNum = txtCellNumber.Text,
                    TelNum = txtTelNumber.Text,
                    Email = txtEmailAddress.Text,
                    Address1 = txtAddress1.Text.ToUpper(),
                    Address2 = txtAddress2.Text.ToUpper(),
                    Address3 = txtAddress3.Text.ToUpper(),
                    City = txtCityTown.Text.ToUpper(),
                    PostalCode = txtPostalCode.Text,
                    Gender = ddlGender.SelectedValue,
                    Ethnic = ddlEthnic.SelectedValue,
                    Disability = txtDisability.Text,
                    EmployeeType = rbPermanent.Checked ? "Permanent" : "Contractor",

                    EmployeeNumber = txtEmployeeNumber.Text,
                    Hypertension = ddlHypertension.SelectedValue,
                    Epilepsy = cbxEpilepsy.Checked,
                    Diabete = ddlDiabetes.SelectedValue,
                    Respiratory = txtRespiratoryDisease.Text,
                    Psycologic = cbxPsychologic.Checked,
                    Cardiac = cbxCardiac.Checked,
                    Vision = cbxVision.Checked,
                    BMI = ddlBMI.SelectedValue,
                    OccupationalDiseases = ddlOccupationalDiseases.SelectedValue == "Yes",
                    HearingPHLShift = ddlHearing.SelectedValue,
                    VulnerableEmployee = txtVulnerableEmployee.Text,
                    SkinCondition = cbxSkinCondition.Checked,
                    DOB = DateTime.TryParse(txtDOB.Text, out var dob) ? dob : new DateTime(1900, 1, 1),
                    PersonalArea = t_PersonalArea,
                    PersonalAreaDesc = t_PersonalAreaDesc,
                    PersonalSubAreaDesc = t_PersonalSubAreaDesc,
                    PayrollArea = t_PayrollArea,
                    PositionDesc = t_PositionDesc,
                    RufNM = t_RufNM,
                    // added this field
                    Homeaddress = txtHomeAddress.Text


                };

                // Save employee record
                _employeeService.SaveEmployee(employee);

                // Store employee details in session
               // Session["LastSavedEmployee"] = employee;

                Session.Remove("LastSavedMedicalHistory");
                Session.Remove("LastSavedReturnToWork");
                Session.Remove("LastSavedOccupDiseases");
                Session.Remove("SelectedEmployeeId");
                Session.Remove("LastSavedEmployee");



                //if (employee != null)
                //{
                //    PopulatePatientDetails(employee);

                //}




                // Redirect to the same page
                Response.Redirect(Request.RawUrl, false);
            }
            catch (Exception ex)
            {
                // lblMessage.Text = $"Error: {ex.Message}";
                // lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        //SAP Search
        protected void BtnPerSearch_Click(object sender, EventArgs e)
        {


            //Session.Remove("LastSavedMedicalHistory");
            //Session.Remove("LastSavedReturnToWork");
            //Session.Remove("LastSavedOccupDiseases");
            //Session.Remove("SelectedEmployeeId");
            //Session.Remove("LastSavedEmployee");

            try
            {

                string personalNumber = PerSearch.Text;

                if (personalNumber != "")
                {

                    // Clear error message if validation passes
                    lblMessage.Text = "";

                    EmployeeMedicalInfo employee = _employeeService.GetEmployeeByPersal(personalNumber);
                    if (employee != null)
                    {

                        txtInitials.Text = employee.Initials;
                        txtSurname.Text = employee.Surname;
                        txtFirstName.Text = employee.FirstName;
                        ddlGender.SelectedValue = employee.Gender;
                        ddlEthnic.SelectedValue = employee.Ethnic;
                        txtDOB.Text = employee.DOB.ToString("yyyy-MM-dd");
                        txtEmployeeNumber.Text = employee.EmployeeNumber;
                        txtIDNumber.Text = employee.RsaId;
                        txtPassport.Text = employee.PassportNum;
                        txtCellNumber.Text = employee.CellNum;
                        txtEmailAddress.Text = employee.Email.Replace("\"","");
                        rbPermanent.Checked = true;



                        Session["CreatedEmployee"] = employee;

                        string script = @"
                            document.getElementById('CreateFields').style.display = 'block';
                            document.getElementById('popupForm').style.display = 'block';
                            document.getElementById('txtEmployeeNumber').disabled = true;
                            document.getElementById('txtIDNumber').disabled = true;
                            document.getElementById('txtPassport').disabled = true;
                        ";

                        ClientScript.RegisterStartupScript(this.GetType(), "ShowCreateFields", script, true);

                    }
                }
                else
                {
                    // Show error message if textbox is empty
                    lblMessage2.Text = "Please enter an Employee Number before searching.";
                    //return; // Stop execution
                }


            }
            catch (Exception ex)
            {
                //  lblMessage.Text = "Error loading patient details: " + ex.Message;
                //  lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void PopulatePatientDetails(EmployeeMedicalInfo employee)
        {


           

            lblPatientName.Text = employee.FirstName + ' ' + employee.Surname;
            lblPatientName.Visible = true;
            t_PD_initials.Text = employee.Initials;
            t_PD_surname.Text = employee.Surname;
            t_PD_firstName.Text = employee.FirstName;
            t_PD_gender.Text = employee.Gender;
            t_PD_ethnic.Text = employee.Ethnic;
            d_PD_DateOfBirth.Text = employee.DOB.ToString("yyyy-MM-dd");
            t_PD_employeeNum.Text = employee.EmployeeNumber;
            t_PD_idNumber.Text = employee.RsaId;
            t_PD_Passport.Text = employee.PassportNum;
            t_PD_cellNumber.Text = employee.CellNum;
            t_PD_telNumber.Text = employee.TelNum;
            t_PD_emailAddress.Text = employee.Email;
            t_PD_disability.Text = employee.Disability;
            t_PD_Address1.Text = employee.Address1;
            t_PD_Address2.Text = employee.Address2;
            t_PD_Address3.Text = employee.Address3;
            t_PD_CityTown.Text = employee.City;
            t_PD_PostalCode.Text = employee.PostalCode;
            txtHomeAddress.Text = employee.Homeaddress; // added this field


            if (employee.EmployeeType == "Permanent")
            {
                rb_PD_Permanent.Checked = true;
            }
            else
            {
                rb_PD_Contractor.Checked = true;
            }

            t_PD_Occupational.Text = employee.OccupationalDiseases.ToString();
            t_PD_Hypertension.Text = employee.Hypertension.ToString();
            t_PD_Diabetes.Text = employee.Diabete.ToString();
            t_PD_BMI.Text = employee.BMI.ToString();
            t_PD_Hearing.Text = employee.HearingPHLShift.ToString();

            t_PD_Epilepsy.Checked = employee.Epilepsy;
            t_PD_Vision.Checked = employee.Vision;
            t_PD_Cardiac.Checked = employee.Cardiac;
            t_PD_Psychologic.Checked = employee.Psycologic;
            t_PD_Skin.Checked = employee.SkinCondition;
            t_PD_Respiratory.Text = employee.Respiratory.ToString();
            t_PD_Vulnerable.Text = employee.VulnerableEmployee.ToString();




            Session["LastSavedEmployee"] = employee;
           // Session["SelectedEmployeeId"] = employee.Id;


            LoadWorkHistory();
            LoadMedicalHistory();
            LoadReturnHistory();
            LoadMedicalExitHistory();
            LoadDisabilityIncapacityHistory();
            LoadIODHistory();



        }

        //added

        private void LoadAllPatients()
        {
            try
            {
                List<EmployeeMedicalInfo> employees = _employeeService.GetAllEmployees();

                // Create a list of formatted items for the ListBox
                var formattedEmployees = employees.Select(emp => new
                {
                    DisplayText = $"{emp.FirstName} {emp.Surname} | RSA ID: {emp.RsaId} | Passport: {emp.PassportNum} | Employee Number: {emp.EmployeeNumber}",
                    Value = emp.Id.ToString()
                }).ToList();

                // Bind the formatted list to the ListBox
                lstPatientsFound.DataSource = formattedEmployees;
                lstPatientsFound.DataTextField = "DisplayText"; // Display the formatted text
                lstPatientsFound.DataValueField = "Value";     // Store ID as value
                lstPatientsFound.DataBind();
            }
            catch (Exception ex)
            {
                //  lblMessage.Text = "Error loading patients: " + ex.Message;
                //   lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void lstPatientsFound_SelectedIndexChanged(object sender, EventArgs e)
        {


            Session.Remove("LastSavedMedicalHistory");
            Session.Remove("LastSavedReturnToWork");
            Session.Remove("LastSavedOccupDiseases");
            Session.Remove("SelectedEmployeeId");
            Session.Remove("LastSavedEmployee");
            Session.Remove("LastSavedinjury");
            Session.Remove("LastSavedMedExit");
            Session.Remove("LastSavedDisabilityIncap");

            try
            {
                int selectedId = int.Parse(lstPatientsFound.SelectedValue);


                Session["SelectedEmployeeId"] = selectedId;
                EmployeeMedicalInfo employee = _employeeService.GetEmployeeById(selectedId);
                if (employee != null)
                {
                    PopulatePatientDetails(employee);

                }



            }
            catch (Exception ex)
            {
                //  lblMessage.Text = "Error loading patient details: " + ex.Message;
                //  lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        #endregion


           #region Medical History

        #region Creating Session
        protected void btn_SaveFittness_Click(object sender, EventArgs e)
        {
            try
            {

                var WHId = Session["SelectedWH"];
                // Check if the list has at least two items to avoid IndexOutOfRangeException
                 if (int.Parse(Session["SelectedWH"].ToString()) != 0)
                {


                    // Collect all entered values
                    var medicalHistory = new MedicalHistoryDetails
                    {
                        sDate = DateTime.Now,
                        Employee = Convert.ToInt32(Session["SelectedEmployeeId"]),
                        Occupation = f_FE_JobDes.Text.ToUpper(),
                        Exposures = lbl_FE_Exposure.Text,
                        CurrentBU = slt_FE_PlantArea.SelectedItem.Text,
                        ExamType = GetSelectedExamType(),
                        LungFunc = cbx_FE_LungFunc.Checked,
                        VisioKeystone = cbx_FE_Visionkey.Checked,
                        BaseHearing = cbx_FE_BaseH.Checked,
                        ScreenHear = cbx_FE_ScreenH.Checked,
                        BloodGlucose = cbx_FE_BloodGl.Checked,
                        BloodPress = cbx_FE_BloodP.Checked,
                        RestECG = cbx_FE_RestingECG.Checked,
                        CollectBlood = cbx_FE_CollectB.Checked,
                        DrugScreen = cbx_FE_DrugS.Checked,
                        Urine = cbx_FE_UrineT.Checked,
                        ChestXRay = cbx_FE_ChestXray.Checked,
                        IODXRay = cbx_FE_IodXray.Checked,
                        PregTest = cbx_FE_PregnancyT.Checked,
                        BMIAssess = cbx_FE_BmiAsses.Checked,
                        vGlasses = cbx_FE_glasses.Checked,
                        vLeft = t_FE_vision_left.Text,
                        vRight = t_FE_vision_right.Text,
                        vDept = t_FE_depth.Text,
                        vColour = cbx_FE_colour.Checked,
                        sSpiro = Slt_FE_spirometry_note.SelectedValue,
                        sFeV1FVC = t_FE_spirometry.Text,
                        aPBI = slt_FE_BaseLine.SelectedValue,
                        aPHL = t_FE_Phl.Text,
                        aPHLShift = t_FE_Shift.Text,
                        XRay = t_FE_xray.Text,
                        uGlucose = t_FE_Glucose.Text,
                        uProtien = t_FE_Protein.Text,
                        uOther = t_FE_Other.Text,
                        uNil = cbx_FE_NIL.Checked,
                        Weight = t_FE_Weight.Text,
                        Length = t_FE_Height.Text,
                        BloodPressure = t_FE_BloodPressure.Text,
                        BloodSugar = t_FE_BG.Text,
                        Pulse = t_FE_Pulse.Text,
                        BMI = t_FE_BMI.Text,
                        Heart = t_FE_Heart.Text,
                        Lungs = t_FE_Lungs.Text,
                        Abdomen = t_FE_Abdomen.Text,
                        Extremities = t_FE_Extremities.Text,
                        ReferTo = t_FE_Refered.Text,
                        FollowUpDate = DateTime.TryParse(Td_FE_Unfit.Text, out var tTd_FE_Unfit) ? (DateTime?)tTd_FE_Unfit : null, //Changed 06-02-2025
                        OHNPComment = ta_FE_OhnpComment.Text,
                        FollowUpResult = ta_FE_FollowUpResults.Text,
                        JobDescrip = f_FE_JobDes.Text.ToUpper(),
                        Area = slt_FE_PlantArea.SelectedItem.Text,
                        Exposure = lbl_FE_Exposure.Text,
                        FitCert = GetSelectedFitnessCert(),
                        FollowDate = DateTime.TryParse(Td_FE_FollowUp.Text, out var tTd_FE_FollowUp) ? (DateTime?)tTd_FE_FollowUp : null,
                        xNone = cbx_FE_None.Checked,
                        xNoise = cbx_FE_Noise.Checked,
                        xHeights = cbx_FE_Height.Checked,
                        xResp = cbx_FE_Respiratory.Checked,
                        xDrive = cbx_FE_Driving.Checked,
                        xConf = cbx_FE_ConfinedSpace.Checked,
                        xHeat = cbx_FE_Not_Heat.Checked,
                        xMach = cbx_FE_NotOperateMoving.Checked,
                        xLift = cbx_FE_NotOperateLifting.Checked,
                        xHarn = cbx_FE_NotWearSafetyHarness.Checked,
                        tPhysical = cbx_FE_PhysicalExam.Checked,
                        tAudio = cbx_FE_Audiogram.Checked,
                        tVision = cbx_FE_Vision.Checked,
                        tXRay = cbx_FE_Xray.Checked,
                        tVital = cbx_FE_VitalSigns.Checked,
                        tLung = cbx_FE_LungFunction.Checked,
                        tUrine = cbx_FE_Urine.Checked,
                        CommentReferral = t_FE_Comment.Text,
                        OHNP = ddl_FE_OHNP.SelectedItem.Text,
                        Firm = int.Parse(Session["SelectedWH"].ToString()) // Replace with actual firm ID if applicable
                    };






                    // Pass the data to the business logic layer
                    var service = new MedicalHistoryService();
                    service.SaveMedicalHistory(medicalHistory);

                    // lblMessage.Text = "Medical history saved successfully.";
                    // lblMessage.ForeColor = System.Drawing.Color.Green;

                    //Reloading page and populating fields
                    Session["LastSavedMedicalHistory"] = medicalHistory;
                    Session["LastSavedEmployee"] = _employeeService.GetEmployeeById(Convert.ToInt32(Session["SelectedEmployeeId"]));
                    Response.Redirect(Request.RawUrl);

                }
                else
                {
                    Console.WriteLine("Patient is not assigned to any Firm");
                }
            }
            catch (Exception ex)
            {
                // lblMessage.Text = "Error saving medical history: " + ex.Message;
                // lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        private int GetSelectedExamType()
        {
            if (rb_FullMedical.Checked) return 0;
            if (rb_AdminLowExposure.Checked) return 1;
            if (rb_RailSafety.Checked) return 4;
            if (rb_DriversMedical.Checked) return 5;
            if (rb_OMPConsRep.Checked) return 6;
            if (rb_OMPWorkPlace.Checked) return 7;
            if (rb_OHNPWorkPlace.Checked) return 8;
            if (rb_LostCertificate.Checked) return 9;
            if (rb_PhysioFirstAccess.Checked) return 10;
            if (rb_PhysioFollowUp.Checked) return 11;
            if (rb_OHNPFollowUp.Checked) return 12;
            if (rb_IODOmpAccess.Checked) return 13;
            if (rb_IODOHNPFirstAccess.Checked) return 14;
            if (rb_IODOHNPFollowUp.Checked) return 15;
            if (rb_AdHoc.Checked) return 99;
           // if (rb_ExitMedical.Checked) return 16;
            // Default case when no option is selected
            return 0;
        }

        private int GetSelectedFitnessCert()
        {
            if (rb_Fitness_Fit.Checked) return 0;
            if (rb_Fitness_Exclusions.Checked) return 1;
            if (rb_Fitness_FollowUp.Checked) return 2;
            if (rb_Fitness_Unfit.Checked) return 3;
            return 0;
        }


        private void PopulateMedicalHistory(MedicalHistoryDetails history)
        {
          




            // Ensure "Unknown" is added to the dropdown if it doesn't already exist
            if (ddl_FE_OHNP.Items.FindByValue("Unknown") == null)
            {
                ddl_FE_OHNP.Items.Add(new WebControlsListItem("Unknown", "Unknown"));
            }

            // Get the value from history or default to "Unknown"
            string selectedValue = history.OHNP.ToString();

            int OHNPID = _ohnpService.GetOHNPDetailsByValue(selectedValue);

            // Try to find the item in the dropdown by its text
            WebControlsListItem foundItem = ddl_FE_OHNP.Items.FindByValue(OHNPID.ToString());

            if (foundItem != null)
            {
                // Set the dropdown's selected value to the found item's value
                ddl_FE_OHNP.SelectedValue = foundItem.Value;
            }
            else
            {
                // Default to "Unknown" if the value is not found
                ddl_FE_OHNP.SelectedValue = "Unknown";
            }



            rb_FullMedical.Checked = history.ExamType == 0;
            rb_AdminLowExposure.Checked = history.ExamType == 1;
            rb_RailSafety.Checked = history.ExamType == 4;
            rb_DriversMedical.Checked = history.ExamType == 5;
            rb_OMPConsRep.Checked = history.ExamType == 6;
            rb_OMPWorkPlace.Checked = history.ExamType == 7;
            rb_OHNPWorkPlace.Checked = history.ExamType == 8;
            rb_LostCertificate.Checked = history.ExamType == 9;
            rb_PhysioFirstAccess.Checked = history.ExamType == 10;
            rb_PhysioFollowUp.Checked = history.ExamType == 11;
            rb_OHNPFollowUp.Checked = history.ExamType == 12;
            rb_IODOmpAccess.Checked = history.ExamType == 13;
            rb_IODOHNPFirstAccess.Checked = history.ExamType == 14;
            rb_IODOHNPFollowUp.Checked = history.ExamType == 15;
            rb_AdHoc.Checked = history.ExamType == 99;
           // rb_ExitMedical.Checked = history.ExamType == 16;




            // Additional Tests
            cbx_FE_LungFunc.Checked = history.LungFunc;
            cbx_FE_Visionkey.Checked = history.VisioKeystone;
            cbx_FE_BaseH.Checked = history.BaseHearing;
            cbx_FE_ScreenH.Checked = history.ScreenHear;
            cbx_FE_BloodGl.Checked = history.BloodGlucose;
            cbx_FE_BloodP.Checked = history.BloodPress;
            cbx_FE_RestingECG.Checked = history.RestECG;
            cbx_FE_CollectB.Checked = history.CollectBlood;
            cbx_FE_DrugS.Checked = history.DrugScreen;
            cbx_FE_UrineT.Checked = history.Urine;
            cbx_FE_ChestXray.Checked = history.ChestXRay;
            cbx_FE_IodXray.Checked = history.IODXRay;
            cbx_FE_PregnancyT.Checked = history.PregTest;
            cbx_FE_BmiAsses.Checked = history.BMIAssess;

            // Vision
            cbx_FE_glasses.Checked = history.vGlasses;
            t_FE_vision_left.Text = history.vLeft;
            t_FE_vision_right.Text = history.vRight;
            t_FE_depth.Text = history.vDept;
            cbx_FE_colour.Checked = history.vColour;

            // Spirometry
            t_FE_spirometry.Text = history.sFeV1FVC;
            Slt_FE_spirometry_note.SelectedValue = history.sSpiro;

            // Audio
            slt_FE_BaseLine.Text = history.aPBI;
            t_FE_Phl.Text = history.aPHL;
            t_FE_Shift.Text = history.aPHLShift;

            // X-Ray
            t_FE_xray.Text = history.XRay;

            // Urine
            t_FE_Glucose.Text = history.uGlucose;
            t_FE_Protein.Text = history.uProtien;
            t_FE_Other.Text = history.uOther;
            cbx_FE_NIL.Checked = history.uNil;

            // General Examination
            t_FE_Weight.Text = history.Weight;
            t_FE_Height.Text = history.Length;
            t_FE_BloodPressure.Text = history.BloodPressure;
            t_FE_BG.Text = history.BloodSugar;
            t_FE_Pulse.Text = history.Pulse;
            t_FE_BMI.Text = history.BMI;

            // General Notes
            t_FE_Heart.Text = history.Heart;
            t_FE_Lungs.Text = history.Lungs;
            t_FE_Abdomen.Text = history.Abdomen;
            t_FE_Extremities.Text = history.Extremities;

            // Comments and Follow-Up
            t_FE_Refered.Text = history.ReferTo;
            ta_FE_OhnpComment.Text = history.OHNPComment;
            ta_FE_FollowUpResults.Text = history.FollowUpResult;

            // Fitness Certificate
            rb_Fitness_Fit.Checked = history.FitCert == 0;
            rb_Fitness_Exclusions.Checked = history.FitCert == 1;
            rb_Fitness_FollowUp.Checked = history.FitCert == 2;
            rb_Fitness_Unfit.Checked = history.FitCert == 3;

            if (history.FitCert == 2)
            {
                Fittness_FollowUp.Style["display"] = "block";
                Fitness_Unfit.Style["display"] = "none";
                Td_FE_FollowUp.Text = Convert.ToDateTime(history.FollowDate).ToString("yyyy-MM-dd");
            }
            else if (history.FitCert == 3)
            {
                Fitness_Unfit.Style["display"] = "block";
                Fittness_FollowUp.Style["display"] = "none";
                Td_FE_Unfit.Text = Convert.ToDateTime(history.FollowUpDate).ToString("yyyy-MM-dd");
            }
            else
            {
                Fittness_FollowUp.Style["display"] = "none";
                Fitness_Unfit.Style["display"] = "none";
            }

            // Exclusions
            cbx_FE_None.Checked = history.xNone;
            cbx_FE_Noise.Checked = history.xNoise;
            cbx_FE_Height.Checked = history.xHeights;
            cbx_FE_Respiratory.Checked = history.xResp;
            cbx_FE_Driving.Checked = history.xDrive;
            cbx_FE_ConfinedSpace.Checked = history.xConf;
            cbx_FE_Not_Heat.Checked = history.xHeat;
            cbx_FE_NotOperateMoving.Checked = history.xMach;
            cbx_FE_NotOperateLifting.Checked = history.xLift;
            cbx_FE_NotWearSafetyHarness.Checked = history.xHarn;

            // Job and Area Details
            f_FE_JobDes.Text = history.JobDescrip;
            string Workplace = "";

            if (Session["SelectedWH"].ToString() != "")
            {
                Workplace = _WorkHistoryService.GetFirmByID(int.Parse(Session["SelectedWH"].ToString()));
            }


            lbl_FE_BusinessUnit.Text = Workplace;

            if (slt_FE_PlantArea.Items.FindByValue("Unknown") == null)
            {
                slt_FE_PlantArea.Items.Add(new WebControlsListItem("Unknown", "Unknown"));
            }

            // Get the value from history or default to "Unknown"
            string selectedExposure = history.Area.ToString();

            int sectionID = _exposuresService.GetSectionDetailsByValue(selectedExposure);

            WebControlsListItem foundItemExposure = slt_FE_PlantArea.Items.FindByValue(sectionID.ToString());

            if (foundItemExposure != null)
            {
                // Set the dropdown's selected value to the found item's value
                slt_FE_PlantArea.SelectedValue = foundItemExposure.Value;
            }
            else
            {
                // Default to "Unknown" if the value is not found
                slt_FE_PlantArea.SelectedValue = "Unknown";
            }


            // slt_FE_PlantArea.SelectedValue = history.Area;
            lbl_FE_Exposure.Text = history.Exposure;

            // Medical Examination: Test Conducted
            cbx_FE_PhysicalExam.Checked = history.tPhysical;
            cbx_FE_Audiogram.Checked = history.tAudio;
            cbx_FE_Vision.Checked = history.tVision;
            cbx_FE_Xray.Checked = history.tXRay;
            cbx_FE_VitalSigns.Checked = history.tVital;
            cbx_FE_LungFunction.Checked = history.tLung;
            cbx_FE_Urine.Checked = history.tUrine;

            // Comment/Referral
            t_FE_Comment.Text = history.CommentReferral;
        }
        #endregion


           #region Display Section

        private void LoadMedicalHistory()
        {
            try
            {
                lstMedicalHistory.Items.Clear();

                // Add "Add New Item" option
                lstMedicalHistory.Items.Add(new WebControlsListItem("Add New Item", "New"));

                // Check if session has a value
                if (Session["SelectedEmployeeId"] == null || !(Session["SelectedEmployeeId"] is int))
                {
                    //lblMessage.Text = "Session expired or invalid. Please select an employee.";
                    //lblMessage.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                int employeeId = (int)Session["SelectedEmployeeId"];
                var service = new MedicalHistoryService();
                var medicalHistoryList = service.GetMedicalHistory(employeeId);

                // Populate medical history list
                foreach (var history in medicalHistoryList)
                {
                    string displayText = $"{history.sDate:yyyy-MM-dd} - Fitness";
                    lstMedicalHistory.Items.Add(new WebControlsListItem(displayText, history.Id.ToString()));
                }

                // Retrieve and store patient data in the session
                var patients = new EmployeeService();
                EmployeeMedicalInfo patientData = patients.GetEmployeeById(employeeId);

                Session["LastSavedEmployee"] = patientData;
            }
            catch (Exception ex)
            {
                //   lblMessage.Text = "Error loading medical history: " + ex.Message;
                //   lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }


       
        protected void lstMedicalHistory_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int selectedId = Convert.ToInt32(lstMedicalHistory.SelectedValue);

                string selectedValue = lstMedicalHistory.SelectedValue;


                if (selectedValue == "New")
                {
                    // Trigger functionality for 'Add New Item'
                    Session.Remove("LastSavedMedicalHistory");
                }
                else
                {
                    // Display or load work history details if needed

                    var service = new MedicalHistoryService();
                    var historyDetails = service.GetMedicalHistoryDetailsById(selectedId);

                    Session["LastSavedMedicalID"] = selectedId;

                    if (historyDetails != null)
                    {
                        PopulateMedicalHistory(historyDetails);

                    }

                    if (Session["LastSavedEmployee"] is EmployeeMedicalInfo employee)
                    {
                        PopulatePatientDetails(employee);



                        // Disable and hide buttons
                        btn_SaveFittness.Enabled = false;
                        btn_SaveFittness.Visible = false;

                        btnSaveOccuptional.Enabled = false;
                        btnSaveOccuptional.Visible = false;

                        btnSaveRTW.Enabled = false;
                        btnSaveRTW.Visible = false;

                        // Combined JavaScript to disable input fields for multiple sections
                        string listBoxClientID = lstWorkHistory.ClientID;

                        string script = @"
                            document.addEventListener('DOMContentLoaded', function() {
                                const sectionIds = ['FitnessServices','Medical'];
                                sectionIds.forEach(function(id) {
                                    const div = document.getElementById(id);
                                    if (div) {
                                        const fields = div.querySelectorAll('input:not([type=""button""]):not([type=""submit""]):not([type=""reset""]), textarea, select');
                                        fields.forEach(function(field) {
                                            field.disabled = true; // Disable the field
                                        });

                                        // Exclude ASP.NET buttons explicitly by checking specific IDs or classes if needed
                                        const aspButtons = div.querySelectorAll('.btn-Service-sm');
                                        aspButtons.forEach(function(button) {
                                            button.disabled = false; // Ensure ASP.NET buttons remain enabled
                                        });
                                    }
                                });

                                // Handle the ListBox specifically
                                const listBox = document.getElementById('" + listBoxClientID + @"');
                                if (listBox) {
                                    listBox.disabled = true; // Disable the ListBox
                                }
                            });
                        ";

                        // Register the script inline at the end of the form
                        ClientScript.RegisterStartupScript(this.GetType(), "DisableFields", script, true);


                    }
                    else
                    {

                        // Enabling and hide buttons
                        btn_SaveFittness.Enabled = true;
                        btn_SaveFittness.Visible = true;

                        btnSaveOccuptional.Enabled = true;
                        btnSaveOccuptional.Visible = true;

                        btnSaveRTW.Enabled = true;
                        btnSaveRTW.Visible = true;
                    }

                }

            }
            catch (Exception ex)
            {
                 lblMessage.Text = "Error loading patient details: " + ex.Message;
                 lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        #region
       
        #endregion

        #endregion
        #endregion

        #region Return To work

        protected void btnSaveRTW_Click(object sender, EventArgs e)
        {

            try
            {

                var rtwData = new ReturnToWorkData
                {
                    Employee = (int)Session["SelectedEmployeeId"],
                    //DateOfReturn = Convert.ToDateTime(dDateOfReturn.Text),

                    DateOfReturn = DateTime.TryParse(dDateOfReturn.Text, out var tDateOfReturn) ? (DateTime?)tDateOfReturn : null,


                    SickLeaveStart = DateTime.TryParse(dSickLeaveStart.Text, out var tSickLeaveStart) ? (DateTime?)tSickLeaveStart : null,
                    SickLeaveEnd = DateTime.TryParse(dSickLeaveEnd.Text, out var tSickLeaveEnd) ? (DateTime?)tSickLeaveEnd : null,


                    //SickLeaveStart = Convert.ToDateTime(dSickLeaveStart.Text),
                    //SickLeaveEnd = Convert.ToDateTime(dSickLeaveEnd.Text),
                    Medical = cbxMedical.Checked,
                    Orthopedic = cbxOrthopedic.Checked,
                    Gynecology = cbxGynecology.Checked,
                    Psychological = cbxPsychological.Checked,
                    Surgical = cbxSurgical.Checked,
                    OtherCondition = txtOtherCondition.Text,
                    NoRestrictions = cbxNoRestrictions.Checked,
                    CommencementDate = DateTime.TryParse(Commencement.Text, out var tCommencement) ? (DateTime?)tCommencement : null,
                    RestrictionsStart = DateTime.TryParse(dRestrictionsStart.Text, out var tRestrictionsStart) ? (DateTime?)tRestrictionsStart : null,
                    RestrictionsEnd = DateTime.TryParse(dRestrictionsEnd.Text, out var tRestrictionsEnd) ? (DateTime?)tRestrictionsEnd : null,
                    FollowUpDate = DateTime.TryParse(dFollowUpDate.Text, out var tFollowUpDate) ? (DateTime?)tFollowUpDate : null,
                    // RestrictionsEnd = Convert.ToDateTime(dRestrictionsEnd.Text),
                    // CommencementDate = Convert.ToDateTime(Commencement.Text),
                    // RestrictionsStart = Convert.ToDateTime(dRestrictionsStart.Text),
                    // FollowUpDate = Convert.ToDateTime(dFollowUpDate.Text),
                    NoDrive = cbxNoDrive.Checked,
                    NoDust = cbxNoDust.Checked,
                    NoHeat = cbxNoHeat.Checked,
                    LimitedBending = cbxLimitedBending.Checked,
                    LimitedWalking = cbxLimitedWalking.Checked,
                    LimitedStairClimbing = cbxLimitedStairClimbing.Checked,
                    NoUnbarricadedMachinery = cbxNoUnbarricadedMachinery.Checked,
                    NoOperateMachinery = cbxNoOperateMachinery.Checked,
                    NoGasses = cbxNoGasses.Checked,
                    NoStrenuousWork = cbxNoStrenuousWork.Checked,
                    NoOpenFlames = cbxNoOpenFlames.Checked,
                    NoLadders = cbxNoLadders.Checked,
                    NoHeavyObjects = cbxNoHeavyObjects.Checked,
                    sDate = DateTime.Now
                };

                var service = new ReturnToWorkService();
                service.SaveReturnToWork(rtwData);

                //lblMessage.Text = "Return to Work data saved successfully!";
                // lblMessage.ForeColor = System.Drawing.Color.Green;

                //Reloading page and populating fields
                Session["LastSavedReturnToWork"] = rtwData;

                //Used for restrictions
                Session["RTWSeesionData"] = rtwData;
                Session["LastSavedEmployee"] = _employeeService.GetEmployeeById(Convert.ToInt32(Session["SelectedEmployeeId"]));

                //PopulateReturnToWork(rtwData);
                Response.Redirect(Request.RawUrl, false);
                Context.ApplicationInstance.CompleteRequest();

            }
            catch (Exception ex)
            {
                //  lblMessage.Text = "Error: " + ex.Message;
                //  lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        //Return To work

        private void LoadReturnHistory()
        {
            try
            {
                lstReturnHistory.Items.Clear();

                // Add "Add New Item" option
                lstReturnHistory.Items.Add(new WebControlsListItem("Add New Item", "New"));

                // Check if session has a value
                if (Session["SelectedEmployeeId"] == null || !(Session["SelectedEmployeeId"] is int))
                {
                    //lblMessage.Text = "Session expired or invalid. Please select an employee.";
                    //lblMessage.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                int employeeId = (int)Session["SelectedEmployeeId"];
                var service = new ReturnToWorkService();
                var returnHistoryList = service.GetreturnHistory(employeeId);

                // Populate medical history list
                foreach (var history in returnHistoryList)
                {
                    string displayText = $"{history.sDate:yyyy-MM-dd} - Return to Work";
                    lstReturnHistory.Items.Add(new WebControlsListItem(displayText, history.Id.ToString()));
                }

                // Retrieve and store patient data in the session
                var patients = new EmployeeService();
                EmployeeMedicalInfo patientData = patients.GetEmployeeById(employeeId);

                Session["LastSavedEmployee"] = patientData;
            }
            catch (Exception ex)
            {
                //   lblMessage.Text = "Error loading medical history: " + ex.Message;
                //   lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }


        private void PopulateReturnToWork(ReturnToWorkData rtwData)
        {
            // Date Fields
            dDateOfReturn.Text = rtwData.DateOfReturn?.ToString("yyyy-MM-dd") ?? string.Empty;
            dSickLeaveStart.Text = rtwData.SickLeaveStart?.ToString("yyyy-MM-dd") ?? string.Empty;
            dSickLeaveEnd.Text = rtwData.SickLeaveEnd?.ToString("yyyy-MM-dd") ?? string.Empty;

            // Conditions
            cbxMedical.Checked = rtwData.Medical;
            cbxOrthopedic.Checked = rtwData.Orthopedic;
            cbxGynecology.Checked = rtwData.Gynecology;
            cbxPsychological.Checked = rtwData.Psychological;
            cbxSurgical.Checked = rtwData.Surgical;
            txtOtherCondition.Text = rtwData.OtherCondition ?? string.Empty;
            cbxNoRestrictions.Checked = rtwData.NoRestrictions;
            Commencement.Text = rtwData.CommencementDate?.ToString("yyyy-MM-dd") ?? string.Empty;



            // Restrictions Dates
            dRestrictionsStart.Text = rtwData.RestrictionsStart?.ToString("yyyy-MM-dd") ?? string.Empty;
            dRestrictionsEnd.Text = rtwData.RestrictionsEnd?.ToString("yyyy-MM-dd") ?? string.Empty;
            dFollowUpDate.Text = rtwData.FollowUpDate?.ToString("yyyy-MM-dd") ?? string.Empty;

            // 

            // Restrictions
            cbxNoDrive.Checked = rtwData.NoDrive;
            cbxNoDust.Checked = rtwData.NoDust;
            cbxNoHeat.Checked = rtwData.NoHeat;
            cbxLimitedBending.Checked = rtwData.LimitedBending;
            cbxLimitedWalking.Checked = rtwData.LimitedWalking;
            cbxLimitedStairClimbing.Checked = rtwData.LimitedStairClimbing;
            cbxNoUnbarricadedMachinery.Checked = rtwData.NoUnbarricadedMachinery;
            cbxNoOperateMachinery.Checked = rtwData.NoOperateMachinery;
            cbxNoGasses.Checked = rtwData.NoGasses;
            cbxNoStrenuousWork.Checked = rtwData.NoStrenuousWork;
            cbxNoOpenFlames.Checked = rtwData.NoOpenFlames;
            cbxNoLadders.Checked = rtwData.NoLadders;
            cbxNoHeavyObjects.Checked = rtwData.NoHeavyObjects;
        }


        //session --LastSavedReturnID --LastSavedMedicalID
        //--LastSavedMedicalHistory --LastSavedReturnHistory
        protected void lstReturnHistory_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int selectedId = Convert.ToInt32(lstReturnHistory.SelectedValue);

                string selectedValue = lstReturnHistory.SelectedValue;


                if (selectedValue == "New")
                {
                    // Trigger functionality for 'Add New Item'
                    Session.Remove("LastSavedReturnToWork");
                    Session.Remove("RTWSeesionData");
                }
                else
                {
                    // Display or load work history details if needed

                    var service = new ReturnToWorkService();
                    var historyDetails = service.GetReturnHistoryDetailsById(selectedId);

                    Session["LastSavedReturnID"] = selectedId;
                    

                    if (historyDetails != null)
                    {
                        PopulateReturnToWork(historyDetails);
                        Session["RTWSeesionData"] = historyDetails;

                    }

                    if (Session["LastSavedEmployee"] is EmployeeMedicalInfo employee)
                    {
                        PopulatePatientDetails(employee);



                        // Disable and hide buttons
                        btn_SaveFittness.Enabled = false;
                        btn_SaveFittness.Visible = false;

                        btnSaveOccuptional.Enabled = false;
                        btnSaveOccuptional.Visible = false;

                        btnSaveRTW.Enabled = false;
                        btnSaveRTW.Visible = false;

                        // Combined JavaScript to disable input fields for multiple sections
                        string listBoxClientID = lstReturnHistory.ClientID;

                        string script = @"
                            document.addEventListener('DOMContentLoaded', function() {
                                const sectionIds = [ 'RTWServices'];
                                sectionIds.forEach(function(id) {
                                    const div = document.getElementById(id);
                                    if (div) {
                                        const fields = div.querySelectorAll('input:not([type=""button""]):not([type=""submit""]):not([type=""reset""]), textarea, select');
                                        fields.forEach(function(field) {
                                            field.disabled = true; // Disable the field
                                        });

                                        // Exclude ASP.NET buttons explicitly by checking specific IDs or classes if needed
                                        const aspButtons = div.querySelectorAll('.btn-Service-sm');
                                        aspButtons.forEach(function(button) {
                                            button.disabled = false; // Ensure ASP.NET buttons remain enabled
                                        });
                                    }
                                });

                                
                            });
                        ";

                        // Register the script inline at the end of the form
                        ClientScript.RegisterStartupScript(this.GetType(), "DisableFields", script, true);


                    }
                    else
                    {

                        // Enabling and hide buttons
                        btn_SaveFittness.Enabled = true;
                        btn_SaveFittness.Visible = true;

                        btnSaveOccuptional.Enabled = true;
                        btnSaveOccuptional.Visible = true;

                        btnSaveRTW.Enabled = true;
                        btnSaveRTW.Visible = true;
                    }

                }










            }
            catch (Exception ex)
            {
                //  lblMessage.Text = "Error loading patient details: " + ex.Message;
                //   lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }
        #endregion

        #region Occupational Diseases

        protected void btnSaveOccuptional_Click(object sender, EventArgs e)
        {
            try
            {
                // Collect data from the UI
                var diseaseData = new OccupationalDiseases
                {
                    Employee = (int)Session["SelectedEmployeeId"], // Assume employee ID is in session
                    sDate = DateTime.Now,
                    DateReported = DateTime.Parse(dDateReported.Text),
                    Disease = txtDisease.Text,
                    NIHL = cbxNIHL.Checked,
                    Lungs = cbxLungs.Checked,
                    SkinCancer = cbxSkinCancer.Checked,
                    Cancer = cbxCancer.Checked,
                    RMAClaimNumber = txtRMAClaimNumber.Text
                };

                // Save using service
                var service = new OccupationalDiseasesService();
                service.SaveOccupationalDisease(diseaseData);

                lblMessage.Text = "Occupational disease details saved successfully.";
                lblMessage.ForeColor = System.Drawing.Color.Green;


                //Reloading page and populating fields
                Session["LastSavedOccupDiseases"] = diseaseData;

                //Used for restrictions
                Session["OccSessionData"] = diseaseData;
                Session["LastSavedEmployee"] = _employeeService.GetEmployeeById(Convert.ToInt32(Session["SelectedEmployeeId"]));
                Response.Redirect(Request.RawUrl, false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void PopulateOccupationalDiseases(OccupationalDiseases disease)
        {
            // Date Reported
            dDateReported.Text = disease.DateReported.ToString("yyyy-MM-dd");

            // Disease
            txtDisease.Text = disease.Disease ?? string.Empty;

            // Disease Type Checkboxes
            cbxNIHL.Checked = disease.NIHL;
            cbxLungs.Checked = disease.Lungs;
            cbxSkinCancer.Checked = disease.SkinCancer;
            cbxCancer.Checked = disease.Cancer;

            // RMA Claim Number
            txtRMAClaimNumber.Text = disease.RMAClaimNumber ?? string.Empty;
        }

        #endregion

        //new feature Injury on Duty 30/04/2025
        #region Injury on Duty
        protected void btnsaveInjury_Click(object sender, EventArgs e)
        {
            try
            {

                DateTime? dateRmaReported = null;
                if (DateTime.TryParse(RMADate.Text, out DateTime rmaDate))
                {
                    dateRmaReported = rmaDate;
                }

                DateTime? dateFinalised = null;
                if (DateTime.TryParse(Datefinalised.Text, out DateTime finalDate))
                {
                    dateFinalised = finalDate;
                }

                // Collect data from the UI
                var injurydata = new InjuryDuty
                {
                    Employee = (int)Session["SelectedEmployeeId"],
                    DateInjuryReported = DateTime.Parse(DateInjuryrep.Text), 
                    Injury = Injuryname.Text,
                    Cause_Injury = Injurydesc.Text,
                    RMAClaimNumber = RMAclaim.Text,
                    DateRMAReported = dateRmaReported,
                    DateFinalised = dateFinalised,
                    sDate = DateTime.Now,
                    
                };
                // Save using service
                var service = new InjuryonDutyService();
                service.SaveInjuryDuty(injurydata);

                Label4.Text = "Injury on Duty details saved successfully.";
                Label4.ForeColor = System.Drawing.Color.Green;

                //Reloading page and populating fields
                Session["LastSavedinjury"] = injurydata;

                //Used for restrictions
                Session["IoDSessionData"] = injurydata;
                Session["LastSavedEmployee"] = _employeeService.GetEmployeeById(Convert.ToInt32(Session["SelectedEmployeeId"]));
                Response.Redirect(Request.RawUrl, false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                Label4.Text = "Error: " + ex.Message;
                Label4.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void PopulateInjuryduty(InjuryDuty injury)
        {
            DateInjuryrep.Text = injury.DateInjuryReported.ToString("yyyy-MM-dd");

            Injuryname.Text = injury.Injury ?? string.Empty;
            Injurydesc.Text = injury.Cause_Injury ?? string.Empty;
            RMAclaim.Text = injury.RMAClaimNumber ?? string.Empty;
            RMADate.Text = injury.DateRMAReported?.ToString("yyyy-MM-dd") ?? "";
            Datefinalised.Text = injury.DateFinalised?.ToString("yyyy-MM-dd") ?? "";

        }

        private void LoadIODHistory()
        {
            /// <summary>
            /// Loads and displays the historical records for the selected employee.
            /// </summary>
            try { 
                IODList.Items.Clear();
                IODList.Items.Add(new WebControlsListItem("Add New Items", "New"));
                //check if sessio has value
                if (Session["SelectedEmployeeId"] == null || !(Session["SelectedEmployeeId"] is int)) {
                    Label4.Text = "Session expired or invalid. Please select an employee.";
                    Label4.ForeColor = System.Drawing.Color.Red;
                    return;
                }
                int employeeId = (int)Session["SelectedEmployeeId"];
                var rep = new InjuryonDutyRepository();

                var InjuryList = rep.GetIODByEmployee(employeeId);
                //Populate list
                foreach (var data in InjuryList)
                {
                    string displayText = $"{data.sDate:yyyy-MM-dd} - Injury on Duty";
                    IODList.Items.Add(new WebControlsListItem(displayText, data.Id.ToString()));
                }

                // Retrieve and store patient data in the session
                var patients = new EmployeeService();
                EmployeeMedicalInfo patientdata = patients.GetEmployeeById(employeeId);

                Session["LastSavedEmployee"] = patientdata;
            }
            catch (Exception msg)
            { Label4.Text = msg.Message;}

        }

        protected void lstIOD_SelectedIndexChanged(object sender, EventArgs e)
        {
            /// <summary>
            /// Triggered when a historical record is selected from the dropdown.
            /// Displays audit trail and form in read-only mode.
            /// </summary>
            try
            {
                string selectedval = IODList.SelectedValue;
                if (selectedval == "New")
                {
                    Session.Remove("LastSavedinjury");
                    Session.Remove("LastSavedinjuryId");
                    RMAclaim.Text = string.Empty;
                    RMADate.Text = string.Empty;
                    Datefinalised.Text = string.Empty;
                    btnupdateInjury.Visible = false;

                }
                else
                {
                    btnsaveInjury.Visible = false;
                    int selectedId = Convert.ToInt32(IODList.SelectedValue);

                    Session["LastSavedinjuryId"] = selectedId;
                    var rep = new InjuryonDutyRepository();
                    var InjuryHistory = rep.GetInjuryODById(selectedId);

                    if (InjuryHistory != null && (Session["LastSavedEmployee"] is EmployeeMedicalInfo employee))
                    {
                        PopulatePatientDetails(employee);
                        PopulateInjuryduty(InjuryHistory);
                        btnupdateInjury.Visible = true;
                        

                        string script = @"
                        document.addEventListener('DOMContentLoaded', function() {
                        const sectionIds = [ 'InjuryId', 'InjuryId1'];
                        sectionIds.forEach(function(id) {
                            const div = document.getElementById(id);
                            if (div) {
                                const fields = div.querySelectorAll('input:not([type=""button""]):not([type=""submit""]):not([type=""reset""]), textarea, select');
                                fields.forEach(function(field) {
                                    field.disabled = true; // Disable the field
                                });

                                // Exclude ASP.NET buttons explicitly by checking specific IDs or classes if needed
                                const aspButtons = div.querySelectorAll('.btn-Service-sm');
                                aspButtons.forEach(function(button) {
                                    button.disabled = false; // Ensure ASP.NET buttons remain enabled
                                });
                            }
                            });


                        });
                        ";
                        // Register the script inline at the end of the form
                        ClientScript.RegisterStartupScript(this.GetType(), "DisableFields", script, true);

                        
                    }
                }

            }
            catch (Exception es)
            {
                Label4.Text = "Error loading patient details: " + es.Message;
                Label4.ForeColor = System.Drawing.Color.Red;
            }

        }

        protected void btnupdateInjury_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["LastSavedinjuryId"] != null)
                {
                    int selectedId = Convert.ToInt32(Session["LastSavedinjuryId"]);

                    //Collect input

                    string RMA_claim = RMAclaim.Text;
                    DateTime RMAdate = Convert.ToDateTime(RMADate.Text);
                    DateTime? Finalized = null;

                    if (DateTime.TryParse(Datefinalised.Text, out DateTime parsedDate))
                    {
                        Finalized = parsedDate;
                    }

                    //Datefinalised.Enabled = false;


                    //SAVE NEW UPDATE
                    var rep = new InjuryonDutyRepository();
                    rep.Update_IOD(selectedId, RMA_claim, RMAdate, Finalized);
                    var record = rep.GetInjuryODById(selectedId);
                    PopulateInjuryduty(record);
                    

                }
                else
                {
                    lblMessage.Text = "Please select an existing record before updating.";
                    lblMessage.ForeColor = System.Drawing.Color.Red;

                }
            }
            catch (Exception ermsg)
            {
                lblMessage.Text = "Error displaying audit trail section: " + ermsg .Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
           


        }

        #endregion

        // Medical exit 14/5/2025
        #region Medical exit

        protected void btnSaveMedicalExit_Click(object sender, EventArgs e)
        {
            try
            {
                //string chestXrayValue;

                if (DropDownchestxray.SelectedValue == "Other" && string.IsNullOrWhiteSpace(TextBox4.Text))
                {
                    
                    lblError.Text = "Please specify a value for 'Other' in the Chest X-ray section.";
                    lblError.Visible = true;
                    return;
                }
                
                // Collect data from the UI
                var MedExitdata = new MedicalExitobj
                {
                    Employee = (int)Session["SelectedEmployeeId"],
                    sDate = DateTime.Now,
                    DateInitialExam = DateTime.Parse(DoIexam.Text),
                    DateLastExam = DateTime.Parse(DoLexam.Text),
                    Occupation = Occup.Text,
                    DateFrom = DateTime.Parse(Datefrom.Text),
                    DateTo = DateTime.Parse(DateTo.Text),
                    Shift = CheckBox1.Checked,
                    Dust = CheckBox2.Checked,
                    Noise = CheckBox3.Checked,
                    Heat = CheckBox4.Checked,
                    Radiation = CheckBox5.Checked,
                    Other = chkOther.Checked,
                    Otherval = txtOther.Text,
                    ChestXray = DropDownchestxray.SelectedValue,
                    ChestXrayvalue = TextBox4.Text,
                    LungFunc = DropDownlungfunc.SelectedValue,
                    lungval = LUNGVAL.Text,
                    LBase05 = TextBox10.Text,
                    RBase05 = TextBox11.Text,
                    LExit05 = TextBox12.Text,
                    RExit05 = TextBox14.Text,
                    LBase1 = TextBox16.Text,
                    RBase1 = TextBox17.Text,
                    LExit1 = TextBox18.Text,
                    RExit1 = TextBox19.Text,
                    LBase2 = TextBox20.Text,
                    RBase2 = TextBox21.Text,
                    LExit2 = TextBox22.Text,
                    RExit2 = TextBox23.Text,
                    LBase3 = TextBox24.Text,
                    RBase3 = TextBox25.Text,
                    LExit3 = TextBox26.Text,
                    RExit3 = TextBox27.Text,
                    OccupDisease = DropDownList5.SelectedValue,
                    OtherBioMonitoring = DropDownList3.SelectedValue,
                    comments = Text13.Text,
                    Claim_number = claimnum.Text,
                    Details = Textr1.Text,
                    Compensation = compensation.Text,
                    Nil_due = TextBox29.Text,
                    Awaiting_desc_cond = TextBox13.Text,
                    Awaiting_ref_no = TextBox15.Text,
                    Recieved_desc_cond = TextBox28.Text,
                    Recieved_ref_no = TextBox30.Text,
                    Degree = TextBox31.Text,

                };
                var service = new MedicalExitService();
                service.SaveMedicalExit(MedExitdata);
                
                lblMessage.Text = "Medical Exit details saved successfully.";
                lblMessage.ForeColor = System.Drawing.Color.Green;

                //Reloading page and populating fields
                Session["LastSavedMedExit"] = MedExitdata;

                //Used for restrictions
                Session["MedSessionData"] = MedExitdata;
                Session["LastSavedEmployee"] = _employeeService.GetEmployeeById(Convert.ToInt32(Session["SelectedEmployeeId"]));
                Response.Redirect(Request.RawUrl, false);
                Context.ApplicationInstance.CompleteRequest();

            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }
        private void PopulateMedicalExit(MedicalExitobj MedicalE)
        {
            DoIexam.Text = MedicalE.DateInitialExam.ToString("yyyy-MM-dd");
            DoLexam.Text = MedicalE.DateLastExam.ToString("yyyy-MM-dd");
            Datefrom.Text = MedicalE.DateFrom.ToString("yyyy-MM-dd");
            DateTo.Text = MedicalE.DateTo.ToString("yyyy-MM-dd");
            Occup.Text = MedicalE.Occupation;
            CheckBox1.Checked = MedicalE.Shift;
            CheckBox2.Checked = MedicalE.Dust;
            CheckBox3.Checked = MedicalE.Noise;
            CheckBox4.Checked = MedicalE.Heat;
            CheckBox5.Checked = MedicalE.Radiation;
            chkOther.Checked = MedicalE.Other;
            txtOther.Text = MedicalE.Otherval;
            DropDownchestxray.SelectedValue = MedicalE.ChestXray;
            TextBox4.Text = MedicalE.ChestXrayvalue;
            DropDownlungfunc.SelectedValue = MedicalE.LungFunc;
            LUNGVAL.Text = MedicalE.lungval;
            TextBox10.Text = MedicalE.LBase05 ?? string.Empty;
            TextBox11.Text = MedicalE.RBase05 ?? string.Empty;
            TextBox12.Text = MedicalE.LExit05 ?? string.Empty;
            TextBox14.Text =MedicalE.RExit05 ?? string.Empty;
            TextBox16.Text = MedicalE.LBase1 ?? string.Empty;
            TextBox17.Text = MedicalE.RBase1 ?? string.Empty;
            TextBox18.Text = MedicalE.LExit1 ?? string.Empty;
            TextBox19.Text = MedicalE.RExit1 ?? string.Empty;
            TextBox20.Text = MedicalE.LBase2 ?? string.Empty;
            TextBox21.Text = MedicalE.RBase2 ?? string.Empty;
            TextBox22.Text = MedicalE.LExit2 ?? string.Empty;
            TextBox23.Text = MedicalE.RExit2 ?? string.Empty;
            TextBox24.Text = MedicalE.LBase3 ?? string.Empty;
            TextBox25.Text = MedicalE.RBase3 ?? string.Empty;
            TextBox26.Text = MedicalE.LExit3 ?? string.Empty;
            TextBox27.Text = MedicalE.RExit3 ?? string.Empty;

            DropDownList5.SelectedValue = MedicalE.OccupDisease;
            DropDownList3.SelectedValue = MedicalE.OtherBioMonitoring;

            Text13.Text = MedicalE.comments ?? string.Empty;
            claimnum.Text = MedicalE.Claim_number ?? string.Empty;
            Textr1.Text = MedicalE.Details ?? string.Empty;
            compensation.Text = MedicalE.Compensation ?? string.Empty;
            TextBox29.Text = MedicalE.Nil_due ?? string.Empty;
            TextBox13.Text = MedicalE.Awaiting_desc_cond ?? string.Empty;
            TextBox15.Text = MedicalE.Awaiting_ref_no ?? string.Empty;
            TextBox28.Text = MedicalE.Recieved_desc_cond ?? string.Empty;
            TextBox30.Text = MedicalE.Recieved_ref_no ?? string.Empty;
            TextBox31.Text = MedicalE.Degree ?? string.Empty;
        }


        private void LoadMedicalExitHistory()
        {
            try
            {
                MedExitList.Items.Clear();
                // Add "Add New Item" option
                MedExitList.Items.Add(new WebControlsListItem("Add New Item", "New"));

                // Check if session has a value
                if (Session["SelectedEmployeeId"] == null || !(Session["SelectedEmployeeId"] is int))
                {
                    //lblMessage.Text = "Session expired or invalid. Please select an employee.";
                    //lblMessage.ForeColor = System.Drawing.Color.Red;
                    return;
                }
                int employeeId = (int)Session["SelectedEmployeeId"];
                var service = new MedicalExitService();
                var medexitlist = service.GetMedExitHistory(employeeId);

                // Populate medical Exit list
                foreach (var medexit in medexitlist)
                {
                    string displayText = $"{medexit.sDate:yyyy-MM-dd} - Medical Exit";
                    MedExitList.Items.Add(new WebControlsListItem(displayText, medexit.Id.ToString()));
                }

                // Retrieve and store patient data in the session
                var patients = new EmployeeService();
                EmployeeMedicalInfo patientdata = patients.GetEmployeeById(employeeId);

                Session["LastSavedEmployee"] = patientdata;
            }
            catch (Exception e)
            {
                lblMessage.Text = "Error loading medical exit history: " + e.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void lstMedExitHistory_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int selectedId = Convert.ToInt32(MedExitList.SelectedValue);

                string selectedvalue = MedExitList.SelectedValue;

                if (selectedvalue == "New")
                {
                    Session.Remove("LastSavedMedExit"); 
                }
                else
                {
                    // Display or load work history details if needed
                    var service = new MedicalExitService();
                    var Medexithistory = service.GetMedicalExitDetailsById(selectedId);

                    Session["LastSavedMedExitId"] = selectedId;

                    if (Medexithistory != null)
                    {
                        PopulateMedicalExit(Medexithistory);
                    }

                    if (Session["LastSavedEmployee"] is EmployeeMedicalInfo employee)
                    {
                        PopulatePatientDetails(employee);

                        //Disable buttons
                        btnSaveMedExit.Enabled = false;
                        btnSaveMedExit.Visible = false;

                        // Combined JavaScript to disable input fields for multiple sections
                        string listBoxClientID = MedExitList.ClientID;

                        string script = @"
                            document.addEventListener('DOMContentLoaded', function() {
                                const sectionIds = [ 'MedicalExit'];
                                sectionIds.forEach(function(id) {
                                    const div = document.getElementById(id);
                                    if (div) {
                                        const fields = div.querySelectorAll('input:not([type=""button""]):not([type=""submit""]):not([type=""reset""]), textarea, select');
                                        fields.forEach(function(field) {
                                            field.disabled = true; // Disable the field
                                        });

                                        // Exclude ASP.NET buttons explicitly by checking specific IDs or classes if needed
                                        const aspButtons = div.querySelectorAll('.btn-Service-sm');
                                        aspButtons.forEach(function(button) {
                                            button.disabled = false; // Ensure ASP.NET buttons remain enabled
                                        });
                                    }
                                });

                                
                            });
                        ";

                        // Register the script inline at the end of the form
                        ClientScript.RegisterStartupScript(this.GetType(), "DisableFields", script, true);
                    }
                    else
                    {
                        btnSaveMedExit.Enabled = true;
                        btnSaveMedExit.Visible = true;
                    }
                }
            }
            catch (Exception ec)
            {
                lblMessage.Text = "Error loading patient details: " + ec.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }
        #endregion

        // Disability and Incapacity
        #region Disability and Incapacity

        private DateTime? ParseNullableDate(string text)
        {
            /// <summary>
            /// Parses a string into a nullable DateTime.
            /// Returns null if parsing fails.
            /// </summary>
            return DateTime.TryParse(text, out var result) ? result : (DateTime?)null;
        }

        protected void btnsaveDisability_Click(object sender, EventArgs e)
        {
            /// <summary>
            /// Handles the Save button click event to capture and persist a Disability/Incapacity record.
            /// </summary>
            try
            {
                // Collect data from the UI
                //

                var data = new DisabilityIncapacity
                {
                    Employee = (int)Session["SelectedEmployeeId"],
                    SDate = DateTime.Now,
                    DateDisabilityReported = DateTime.Parse(datereg.Text),
                    MedicalPhase = medicalphase.Checked,
                    MedicalPanelPhase = MedicalPanelPhase.Checked,
                    MedicalPanelPhase_box = TextBox6.Text,
                    Redeployment = Redeployment.Checked,
                    DateRedeployment = ParseNullableDate(dateredeploy.Text),
                    Finalised = Finalised.Checked,
                    DateFinalised = ParseNullableDate(datefinal.Text),
                    Comments = commentcase.Text,
                    NoDrive = CheckBox24.Checked,
                    NoDust = CheckBox25.Checked,
                    NoHeat = CheckBox26.Checked,
                    LimitedBending = CheckBox27.Checked,
                    LimitedWalking = CheckBox28.Checked,
                    NoHeavyObjects = CheckBox36.Checked,
                    LimitedStairClimbing = CheckBox29.Checked,
                    NoUnbarricadedMachinery = CheckBox30.Checked,
                    NoOperateMachinery = CheckBox31.Checked,
                    NoGasses = CheckBox32.Checked,
                    NoStrenuousWork = CheckBox33.Checked,
                    NoOpenFlames = CheckBox34.Checked,
                    NoLadders = CheckBox35.Checked,
                    NumberDaysAbsentFromSite = TextBox5.Text,
                    NumberDaysAltPos = TextBox7.Text,
                    CaseOutcome = TextBox8.Text,
                    Restrictions = GetSelectedRestrictions(),
                    Site = (String)Session[SESSION_REGION],
                    ModifiedBy = (String)Session[SESSION_OHNP]

                };

                var service = new DisabilityIncapacityService();
                service.SaveDisabilityIncapacity(data);

                var phaseList = new List<(string Phase, DateTime? Date, string box)>(); // Phase + optional date

                if (data.MedicalPhase)
                    phaseList.Add(("Medical Phase", null, null));

                if (data.Redeployment)
                    phaseList.Add(("Redeployment", data.DateRedeployment, null));

                if (data.MedicalPanelPhase)
                    phaseList.Add(("Medical Panel Phase", null, data.MedicalPanelPhase_box));

                if (data.Finalised)
                    phaseList.Add(("Finalised", data.DateFinalised, null));

                if (phaseList.Count > 0)
                {
                    DateTime? selectedDate = phaseList[0].Date;
                    string selectedPhase = $"{phaseList[0].Phase} ({selectedDate:yyyy-MM-dd})";

                    
                    service.SaveNewUpdate(data.Id, selectedPhase, data.SDate, data.Comments, data.CaseOutcome);
                }

                lblMessage.Text = "Disability & Incapacity details saved successfully.";
                lblMessage.ForeColor = System.Drawing.Color.Green;

                //Reloading page and populating fields
                Session["LastSavedDisabilityIncap"] = data;

                //Used for restrictions
                Session["DisIncapSessionData"] = data;
                Session["LastSavedEmployee"] = _employeeService.GetEmployeeById(Convert.ToInt32(Session["SelectedEmployeeId"]));
                Response.Redirect(Request.RawUrl, false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }
        private string GetSelectedRestrictions()
        {
            /// <summary>
            /// Retrieves all checked restriction values from the checkbox list as a semicolon-separated string.
            /// </summary>
            List<string> restrictions = new List<string>();

            if (CheckBox24.Checked) restrictions.Add("Not to drive on premises");
            if (CheckBox25.Checked) restrictions.Add("Not to work in dusty environment");
            if (CheckBox26.Checked) restrictions.Add("Not to work in extreme heat");
            if (CheckBox27.Checked) restrictions.Add("Limited bending/squatting");
            if (CheckBox28.Checked) restrictions.Add("Limited walking");
            if (CheckBox36.Checked) restrictions.Add("Not to lift or push heavy objects");

            if (CheckBox29.Checked) restrictions.Add("Limited stair climbing");
            if (CheckBox30.Checked) restrictions.Add("Not to work near un-barricaded moving machinery");
            if (CheckBox31.Checked) restrictions.Add("Not to operate moving machinery");
            if (CheckBox32.Checked) restrictions.Add("Not to be exposed to gasses & chemicals");
            if (CheckBox33.Checked) restrictions.Add("Not to do strenuous physical work");
            if (CheckBox34.Checked) restrictions.Add("Not to work near open flames and fires");
            if (CheckBox35.Checked) restrictions.Add("Not to climb ladders");

            return string.Join("; ", restrictions);
        }

        private void PopulateDisablitynIncapacity(DisabilityIncapacity disability)
        {
            /// <summary>
            /// Populates the disability/incapacity form fields with values from the given record.
            /// </summary>
            /// 
            medicalphase.Checked = disability.MedicalPhase;
            MedicalPanelPhase.Checked = disability.MedicalPanelPhase;
            Redeployment.Checked = disability.Redeployment;
            Finalised.Checked = disability.Finalised;

            dateredeploy.Text = disability.DateRedeployment?.ToString("yyyy-MM-dd") ?? "";
            datefinal.Text = disability.DateFinalised?.ToString("yyyy-MM-dd") ?? "";
            commentcase.Text = disability.Comments;
            datereg.Text = disability.DateDisabilityReported.ToString("yyyy-MM-dd");

            CheckBox24.Checked = disability.NoDrive;
            CheckBox25.Checked = disability.NoDust;
            CheckBox26.Checked = disability.NoHeat;
            CheckBox27.Checked = disability.LimitedBending;
            CheckBox28.Checked = disability.LimitedWalking;
            CheckBox36.Checked = disability.NoHeavyObjects;
            CheckBox29.Checked = disability.LimitedStairClimbing;
            CheckBox30.Checked = disability.NoUnbarricadedMachinery;
            CheckBox31.Checked = disability.NoOperateMachinery;
            CheckBox32.Checked = disability.NoGasses;
            CheckBox33.Checked = disability.NoStrenuousWork;
            CheckBox34.Checked = disability.NoOpenFlames;
            CheckBox35.Checked = disability.NoLadders;


            TextBox5.Text = disability.NumberDaysAbsentFromSite ?? "";
            TextBox7.Text = disability.NumberDaysAltPos ?? "";
            TextBox8.Text = disability.CaseOutcome ?? "";
            TextBox6.Text = disability.MedicalPanelPhase_box ?? "";


        }

        private void LoadDisabilityIncapacityHistory()
        {
            /// <summary>
            /// Loads and displays the historical records for the selected employee.
            /// </summary>
            try
            {
                Disability_Incapacitylist.Items.Clear();
                // Add "Add New Item" option
                Disability_Incapacitylist.Items.Add(new WebControlsListItem("Add New Item", "New"));

                // Check if session has a value
                if (Session["SelectedEmployeeId"] == null || !(Session["SelectedEmployeeId"] is int))
                {
                    //lblMessage.Text = "Session expired or invalid. Please select an employee.";
                    //lblMessage.ForeColor = System.Drawing.Color.Red;
                    return;
                }
                int employeeId = (int)Session["SelectedEmployeeId"];
                var service = new DisabilityIncapacityService();
                var Disability_IncapabityList = service.GetDisabilityandIncapacityHistory(employeeId);

                // Populate  list
                foreach (var data in Disability_IncapabityList)
                {
                    string displayText = $"{data.SDate:yyyy-MM-dd} - Disability and Incapacity";
                    Disability_Incapacitylist.Items.Add(new WebControlsListItem(displayText, data.Id.ToString()));
                }

                // Retrieve and store patient data in the session
                var patients = new EmployeeService();
                EmployeeMedicalInfo patientdata = patients.GetEmployeeById(employeeId);

                Session["LastSavedEmployee"] = patientdata;
            }
            catch (Exception e)
            {
                lblMessage.Text = "Error loading medical exit history: " + e.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void lstDisability_incapacityHistory_SelectedIndexChanged(object sender, EventArgs e)
        {
            /// <summary>
            /// Triggered when a historical record is selected from the dropdown.
            /// Displays audit trail and form in read-only mode.
            /// </summary>
            try
            {
               

                string selectedvalue = Disability_Incapacitylist.SelectedValue;

                if (selectedvalue == "New")
                {
                    gvAuditTrailHistory.Visible = false;
                    auditTrailSection.Visible = false;
                    Session.Remove("LastSavedDisabilityIncap");
                    Session.Remove("LastSavedDisabilityId");

                }
                else
                {
                    // Display or load work history details if needed
                    
                    gvAuditTrailHistory.Visible = true;

                    int selectedId = Convert.ToInt32(Disability_Incapacitylist.SelectedValue);

                    Session["LastSavedDisabilityId"] = selectedId;

                    var service = new DisabilityIncapacityService();
                    var Disabailityandincapacityhistory = service.GetDisability_IncapacitytDetailsById(selectedId);

                    

                    if (Disabailityandincapacityhistory != null && (Session["LastSavedEmployee"] is EmployeeMedicalInfo employee))
                    {
                        PopulatePatientDetails(employee);
                        PopulateDisablitynIncapacity(Disabailityandincapacityhistory);

                        btnsaveDisability.Enabled = false;
                        btnsaveDisability.Visible = false;
                        btnShowAuditTrail.Visible = true;
                        btnShowAuditTrail.Enabled = true;

                        gvAuditTrailHistory.Visible = true;

                        // Combined JavaScript to disable input fields for multiple sections
                        string listBoxClientID = Disability_Incapacitylist.ClientID;

                        string script = @"
                            document.addEventListener('DOMContentLoaded', function() {
                                const sectionIds = [ 'Disability'];
                                sectionIds.forEach(function(id) {
                                    const div = document.getElementById(id);
                                    if (div) {
                                        const fields = div.querySelectorAll('input:not([type=""button""]):not([type=""submit""]):not([type=""reset""]), textarea, select');
                                        fields.forEach(function(field) {
                                            field.disabled = true; // Disable the field
                                        });

                                        // Exclude ASP.NET buttons explicitly by checking specific IDs or classes if needed
                                        const aspButtons = div.querySelectorAll('.btn-Service-sm');
                                        aspButtons.forEach(function(button) {
                                            button.disabled = false; // Ensure ASP.NET buttons remain enabled
                                        });
                                    }
                                });


                            });
                        ";

                        // Register the script inline at the end of the form
                        ClientScript.RegisterStartupScript(this.GetType(), "DisableFields", script, true);

                        DisabilityIncapacity Saveddata = service.GetDisability_IncapacitytDetailsById(selectedId);

                        string rawaudit = Saveddata.AuditTrail;

                        if (!string.IsNullOrWhiteSpace(rawaudit))
                        {
                            System.Data.DataTable table = new DataTable();
                            table.Columns.Add("Date");
                            table.Columns.Add("Phase");
                            table.Columns.Add("Comment");
                            table.Columns.Add("Outcome");

                            string[] lines = rawaudit.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);


                            foreach (var line in lines)
                            {
                                string phase = "", date = "", comment = "", outcome = "";

                                string[] parts = line.Split(';');
                                foreach (string part in parts)
                                {
                                    if (part.Contains("Phase:"))
                                        phase = part.Replace("Phase:", "").Trim();
                                    else if (part.Contains("Date:"))
                                        date = part.Replace("Date:", "").Trim();
                                    else if (part.Contains("Comment:"))
                                        comment = part.Replace("Comment:", "").Trim();
                                    else if (part.Contains("Outcome:"))
                                        outcome = part.Replace("Outcome:", "").Trim();
                                }
                                table.Rows.Add(date, phase, comment, outcome);

                            }
                            DataView view = table.DefaultView;
                            view.Sort = "Date ASC";
                            gvAuditTrailHistory.DataSource = view;
                            gvAuditTrailHistory.DataBind();
                        }
                    }
                    else
                    {
                        btnsaveDisability.Enabled = true;
                        btnsaveDisability.Visible = true;
                        btnShowAuditTrail.Visible = false;
                        btnShowAuditTrail.Enabled = false;
                    }
                }
            }
            catch (Exception ec)
            {
                lblMessage.Text = "Error loading patient details: " + ec.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void btnShowAuditTrail_Click(object sender, EventArgs e)
        {
            /// <summary>
            /// Displays the Update section for adding a new audit trail entry.
            /// </summary>
            /// 
            btnsaveDisability.Enabled = false;
            btnsaveDisability.Visible = false;
            gvAuditTrailHistory.Visible = false;
            auditTrailSection.Visible = true;
         }

        protected void btnUpdateAuditTrail_Click(object sender, EventArgs e)
        {
            /// <summary>
            /// Saves a new audit trail update for an existing Disability/Incapacity record.
            /// Updates phase flags and refreshes audit table.
            /// </summary>
            try
            {
                // Makes sure a record is selected
                if (Session["LastSavedDisabilityId"] != null)
                {

                    int selectedId = Convert.ToInt32(Session["LastSavedDisabilityId"]);


                    // Collect input
                    string rawSelectedPhase = ddlUpdatedProcessPhase.SelectedItem.Text;
                    string newComment = txtUpdateComment.Text;
                    string newOutcome = txtUpdateOutcome.Text;
                    string box = TextBox9.Text;
                    DateTime updateDate = DateTime.Now;

                    DateTime? phaseEffectiveDate = null;

                    if (rawSelectedPhase == "Redeployment" || rawSelectedPhase == "Finalised")
                    {
                        if (!DateTime.TryParse(txtPhaseEffectiveDate.Text, out DateTime parsedDate))
                        {
                            lblMessage.Text = "Please enter a valid date for the selected phase.";
                            lblMessage.ForeColor = System.Drawing.Color.Red;
                            return;
                        }
                        
                        phaseEffectiveDate = parsedDate;
                        rawSelectedPhase = $"{rawSelectedPhase} - {parsedDate:yyyy-MM-dd}";
                    }
                    if (rawSelectedPhase == "Medical Panel Phase")
                    {
                        if (TextBox9.Text != null)
                        {
                            
                            rawSelectedPhase = $"{rawSelectedPhase} - ({box})";
                        }
                        else
                        {
                            lblMessage.Text = "Please enter comment.";
                            lblMessage.ForeColor = System.Drawing.Color.Red;
                            return;
                        }
                    }

                    string selectedPhase = rawSelectedPhase;

                    //Saving the new update
                    var service = new DisabilityIncapacityService();
                    service.SaveNewUpdate(selectedId, selectedPhase, updateDate, newComment, newOutcome);

                    //update the old values
                    DisabilityIncapacity Saveddata = service.GetDisability_IncapacitytDetailsById(selectedId);
                    if (selectedPhase.StartsWith("Medical Phase"))
                    {
                        Saveddata.MedicalPhase = true;
                        Saveddata.MedicalPanelPhase = false;
                        Saveddata.Redeployment = false;
                        Saveddata.Finalised = false;
                    }
                    else if (selectedPhase == $"Medical Panel Phase - ({box})")
                    {
                        Saveddata.MedicalPhase = false;
                        Saveddata.MedicalPanelPhase = true;
                        Saveddata.Redeployment = false;
                        Saveddata.Finalised = false;
                    }
                    else if (selectedPhase.StartsWith("Redeployment"))
                    {
                        Saveddata.MedicalPhase = false;
                        Saveddata.MedicalPanelPhase = false;
                        Saveddata.Redeployment = true;
                        Saveddata.Finalised = false;
                        Saveddata.DateRedeployment = phaseEffectiveDate; 
                    }
                    else if (selectedPhase.StartsWith("Finalised"))
                    {
                        Saveddata.MedicalPhase = true;
                        Saveddata.MedicalPanelPhase = false;
                        Saveddata.Redeployment = false;
                        Saveddata.Finalised = true;
                        Saveddata.DateFinalised = phaseEffectiveDate; 
                    }

                    var rep = new DisabilityIncapacityRepository();
                    rep.Update_Disability_columns(selectedId, Saveddata.MedicalPhase, Saveddata.MedicalPanelPhase,
                                                    Saveddata.Redeployment, Saveddata.DateRedeployment, 
                                                    Saveddata.Finalised, Saveddata.DateFinalised,newComment, newOutcome, box, Session[SESSION_OHNP].ToString(), DateTime.Now);

                    PopulateDisablitynIncapacity(Saveddata);
                    //Disable buttons and sections

                    auditTrailSection.Visible = false;
                    btnsaveDisability.Visible = false;

                    btnShowAuditTrail.Visible = true;
                    btnShowAuditTrail.Enabled = true;

                    txtPhaseEffectiveDate.Visible = false;
                    lblPhaseDateInfo.Visible = false;

                    TextBox9.Visible = false;
                    TextBox9.Visible = false;

                    
                    // Audit table
                    string rawaudit = Saveddata.AuditTrail;

                    if (!string.IsNullOrWhiteSpace(rawaudit))
                    {
                        System.Data.DataTable table = new DataTable();
                        table.Columns.Add("Date");
                        table.Columns.Add("Phase");
                        table.Columns.Add("Comment");
                        table.Columns.Add("Outcome");

                        string[] lines = rawaudit.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
                        

                        foreach (var line in lines)
                        {
                            string phase = "", date = "", comment = "", outcome = "";

                            string[] parts = line.Split(';');
                            foreach (string part in parts)
                            {
                                if (part.Contains("Phase:"))
                                    phase = part.Replace("Phase:", "").Trim();
                                else if (part.Contains("Date:"))
                                    date = part.Replace("Date:", "").Trim();
                                else if (part.Contains("Comment:"))
                                    comment = part.Replace("Comment:", "").Trim();
                                else if (part.Contains("Outcome:"))
                                    outcome = part.Replace("Outcome:", "").Trim();
                            }
                            table.Rows.Add(date, phase, comment, outcome);

                        }
                        DataView view = table.DefaultView;
                        view.Sort = "Date ASC";
                        gvAuditTrailHistory.DataSource = view;
                        gvAuditTrailHistory.DataBind();

                        //Populate on UI
                        //PopulateDisablitynIncapacity(Saveddata);
                    }

                    gvAuditTrailHistory.Visible = true;

                    // Reset the update feilds
                        ddlUpdatedProcessPhase.SelectedIndex = 0;
                        txtUpdateComment.Text = string.Empty;
                        txtUpdateOutcome.Text = string.Empty;

                        lblMessage.Text = "Updated successfully.";
                        lblMessage.ForeColor = System.Drawing.Color.Green;

                    
                }
                else
                {
                    lblMessage.Text = "Please select an existing record before updating.";
                    lblMessage.ForeColor = System.Drawing.Color.Red;

                    auditTrailSection.Visible = false;
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error displaying audit trail section: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }

        }

        protected void ddlUpdatedProcessPhase_SelectedIndexChanged(object sender, EventArgs e)
        {
            /// <summary>
            /// Saves a new date if selected phase is redeployment or finalised.
            /// updating dates
            /// </summary>
            string selectedPhase = ddlUpdatedProcessPhase.SelectedValue;

            bool requiresDate = selectedPhase == "Redeployment" || selectedPhase == "Finalised";

            txtPhaseEffectiveDate.Visible = requiresDate;
            lblPhaseDateInfo.Visible = requiresDate;

            if(selectedPhase == "Medical Panel Phase")
            {
                TextBox9.Visible = true;
                TextBox9.Enabled = true;
                Label1.Visible = true;
            }
        }




        #endregion

        #region WorkHistory


        private void LoadWorkHistory()
        {
            try
            {
                lstWorkHistory.Items.Clear();

                // Add 'New Item' as the first clickable item
                lstWorkHistory.Items.Add(new WebControlsListItem("Add New Item", "New"));

                // Check if session has a value
                if (Session["SelectedEmployeeId"] == null || !(Session["SelectedEmployeeId"] is int))
                {
                    //lblMessage.Text = "Session expired or invalid. Please select an employee.";
                    //lblMessage.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                int employeeId = (int)Session["SelectedEmployeeId"];
                var service = new WorkHistoryService();
                List<string> workHistory = service.GetWorkHistory(employeeId);

                // Add items dynamically from the database
                foreach (var firmId in workHistory)
                {
                    string firmName = service.GetFirmByID(int.Parse(firmId));
                    lstWorkHistory.Items.Add(new WebControlsListItem(firmName, firmId));
                }



                //save button isnt working cause this bring back a string value and not the ID
                if (lstWorkHistory.Items.Count > 1)
                {
                    Session["SelectedWH"] = int.Parse(lstWorkHistory.Items[1].Value);

                }
                else
                {
                    Session["SelectedWH"] = 0;
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading work history: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void lstWorkHistory_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedValue = lstWorkHistory.SelectedValue;

            if (selectedValue == "New")
            {
                // Trigger functionality for 'Add New Item'
                ShowAddNewWorkHistoryPopup();
            }
            else
            {
                // Display or load work history details if needed
                Session["SelectedWH"] = selectedValue;
            }
        }

        private void ShowAddNewWorkHistoryPopup()
        {


            if (Session["LastSavedEmployee"] is EmployeeMedicalInfo employee)
            {
                var EmployeeNumber = employee.EmployeeNumber;


                if (EmployeeNumber == "0" || EmployeeNumber == "" || EmployeeNumber == null)
                {
                    txt_WH_EmployeeNumber.Text = "New Number";
                }
                else
                {
                    txt_WH_EmployeeNumber.Text = EmployeeNumber.ToString();
                }

            }


            // Code to show a popup or open a new form for adding work history
            ScriptManager.RegisterStartupScript(this, GetType(), "showPopup", "openWH();", true);
        }


        protected void btnLinkFirm_Click(object sender, EventArgs e)
        {
            if (Session["LastSavedEmployee"] is EmployeeMedicalInfo employee)
            {
                string EmployeeNumber = employee.EmployeeNumber;



                if (lstWHFirms.SelectedValue != "" && D_WH_StartDate.Text != "")
                {
                    Session["SelectedWH"] = lstWHFirms.SelectedValue;
                    DateTime StartDate = DateTime.Parse(D_WH_StartDate.Text);

                    var workHistory = new WorkHistory
                    {
                        EmpId = employee.Id,
                        FirmId = int.Parse(lstWHFirms.SelectedValue),
                        EmpNum = EmployeeNumber.ToString(),
                        Discontinue = false,
                        sDate = StartDate
                    };


                    var service = new WorkHistoryService();

                    service.SaveWorkHistory(workHistory);
                    LoadWorkHistory();

                }
            }
        }

        #endregion


        #region EditPatient
        private void PopulateEditPatientDetails(EmployeeMedicalInfo employee, int EmployeeID)
        {
            // Employee Type
            rbEditPermanent.Checked = employee.EmployeeType == "Permanent";
            rbEditContractor.Checked = employee.EmployeeType == "Contractor";

            // Basic Information
            txtEditInitials.Text = employee.Initials ?? string.Empty;
            txtEditSurname.Text = employee.Surname ?? string.Empty;
            txtEditFirstName.Text = employee.FirstName ?? string.Empty;
            ddlEditGender.SelectedValue = employee.Gender ?? "Male";
            ddlEditEthnic.SelectedValue = employee.Ethnic ?? "African";
            txtEditDOB.Text = employee.DOB.ToString("yyyy-MM-dd");

            // Contact Details
            txtEditEmployeeNumber.Text = employee.EmployeeNumber.ToString();
            txtEditIDNumber.Text = employee.RsaId ?? string.Empty;
            txtEditPassport.Text = employee.PassportNum ?? string.Empty;
            txtEditCellNumber.Text = employee.CellNum ?? string.Empty;
            txtEditTelNumber.Text = employee.TelNum ?? string.Empty;
            txtEditEmailAddress.Text = employee.Email ?? string.Empty;

            // Address
            txtEditAddress1.Text = employee.Address1 ?? string.Empty;
            txtEditAddress2.Text = employee.Address2 ?? string.Empty;
            txtEditAddress3.Text = employee.Address3 ?? string.Empty;
            txtEditCityTown.Text = employee.City ?? string.Empty;
            txtEditPostalCode.Text = employee.PostalCode ?? string.Empty;
            // Added this field
            txtEditHomeAdress.Text = employee.HomeAddress ?? string.Empty;

            // Chronic Conditions
            ddlEditHypertension.SelectedValue = employee.Hypertension ?? "None";
            ddlEditDiabetes.SelectedValue = employee.Diabete ?? "None";
            ddlEditBMI.SelectedValue = employee.BMI ?? "None";
            ddlEditHearing.SelectedValue = employee.HearingPHLShift ?? "None";
            cbxEditEpilepsy.Checked = employee.Epilepsy;
            cbxEditVision.Checked = employee.Vision;
            cbxEditCardiac.Checked = employee.Cardiac;
            cbxEditPsychologic.Checked = employee.Psycologic;
            cbxEditSkinCondition.Checked = employee.SkinCondition;

            // Additional Information
            txtEditRespiratoryDisease.Text = employee.Respiratory ?? string.Empty;
            txtEditVulnerableEmployee.Text = employee.VulnerableEmployee ?? string.Empty;
            txtEditDisability.Text = employee.Disability ?? string.Empty;

            Session["SelectedEmployeeId"] = EmployeeID;
            // Session["LastSavedEmployee"] = employee;


            

        }

        protected void btnSaveChanges_Click(object sender, EventArgs e)
        {
            // Retrieve the values from the form
            var employeeInfo = new EmployeeMedicalInfo
            {
                Id = Convert.ToInt32(Session["SelectedEmployeeId"]), // Assuming ID is stored in session
                Initials = txtEditInitials.Text,
                Surname = txtEditSurname.Text,
                FirstName = txtEditFirstName.Text,
                Gender = ddlEditGender.SelectedValue,
                Ethnic = ddlEditEthnic.SelectedValue,
                DOB = !string.IsNullOrEmpty(txtEditDOB.Text) ? Convert.ToDateTime(txtEditDOB.Text) : DateTime.MinValue,
                EmployeeNumber = !string.IsNullOrEmpty(txtEditEmployeeNumber.Text) ? txtEditEmployeeNumber.Text : "",
                RsaId = txtEditIDNumber.Text,
                PassportNum = txtEditPassport.Text,
                CellNum = txtEditCellNumber.Text,
                TelNum = txtEditTelNumber.Text,
                Email = txtEditEmailAddress.Text,
                Disability = txtEditDisability.Text,
                Address1 = txtEditAddress1.Text,
                Address2 = txtEditAddress2.Text,
                Address3 = txtEditAddress3.Text,
                City = txtEditCityTown.Text,
                PostalCode = txtEditPostalCode.Text,
                Hypertension = ddlEditHypertension.SelectedValue,
                Diabete = ddlEditDiabetes.SelectedValue,
                BMI = ddlEditBMI.SelectedValue,
                HearingPHLShift = ddlEditHearing.SelectedValue,
                Epilepsy = cbxEditEpilepsy.Checked,
                Vision = cbxEditVision.Checked,
                Cardiac = cbxEditCardiac.Checked,
                Psycologic = cbxEditPsychologic.Checked,
                SkinCondition = cbxEditSkinCondition.Checked,
                Respiratory = txtEditRespiratoryDisease.Text,
                VulnerableEmployee = txtEditVulnerableEmployee.Text,
                // Added this field
                Homeaddress = txtEditHomeAdress.Text,
                EmployeeType = rbEditPermanent.Checked ? "Permanent" : "Contractor"
            };

            // Update the employee in the database
            var service = new EmployeeService();
            bool isUpdated = service.UpdateEmployee(employeeInfo);

            if (isUpdated)
            {
                lblMessage.Text = "Employee details updated successfully!";
                lblMessage.ForeColor = System.Drawing.Color.Green;
                PopulatePatientDetails(employeeInfo);
                LoadAllPatients();
            }
            else
            {
                lblMessage.Text = "Error updating employee details.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }

            // Redirect to the same page
            Response.Redirect(Request.RawUrl, false);
        }


        protected void btnClose_Click(object sender, EventArgs e)
        {
            CloseEditPopup(); // Close the popup when the button is clicked
        }

        protected void CloseEditPopup()
        {
            // Hide the popup
            EditPopupForm.Style["display"] = "none";
            overlay.Style["display"] = "none";
        }


        #endregion


        #region Print Pages
        protected void PrintReferral_Click(object sender, EventArgs e)
        {

            int patientId = Convert.ToInt32(Session["SelectedEmployeeId"]); // Replace with the actual value
                                                                            // Response.Redirect($"printpatientreferral.aspx?PatientID={patientId}");


            var service = new EmployeeService();
            var PatientDetails = service.GetEmployeeById(patientId);

            //Creating file name
            string FileName = "";
            if (PatientDetails.EmployeeType == "Contractor")
            {
                if (!string.IsNullOrEmpty(PatientDetails.RsaId))
                {
                    FileName = "Referral Form" + "_" + "C" + "_" + PatientDetails.RsaId.Trim() + "_" + PatientDetails.Surname + " " + PatientDetails.Initials + "_" + DateTime.Now.ToString("yyyy-MM-dd"); 
                }
                else
                {
                    FileName = "Referral Form" + "_" + "C" + "_" + PatientDetails.PassportNum.Trim() + "_" + PatientDetails.Surname + " " + PatientDetails.Initials + "_" + DateTime.Now.ToString("yyyy-MM-dd"); 
                }

            }
            else
            {
                if (PatientDetails?.EmployeeNumber == "" || PatientDetails?.EmployeeNumber == null || PatientDetails?.EmployeeNumber == "0")
                {

                    FileName = "Referral Form" + "_" + "P" + "_" + PatientDetails.RsaId.Trim() + "_" + PatientDetails.Surname + " " + PatientDetails.Initials + "_" + DateTime.Now.ToString("yyyy-MM-dd"); 
                }
                else
                {
                    FileName = "Referral Form" + "_" + "P" + "_" + PatientDetails.EmployeeNumber + "_" + PatientDetails.Surname + " " + PatientDetails.Initials + "_" + DateTime.Now.ToString("yyyy-MM-dd");
                }

            }




            //check region and print based on region
            var region = Session[SESSION_REGION] as string;

            if (region == "Newcastle")
            {
                string templatePath = Server.MapPath("~/Templates/Newcastle/ReferralForm.docm");
                string outputPath = Server.MapPath("~/Templates/Newcastle/Processing/" + FileName + ".docm");
                // Data to populate
                var placeholders = new Dictionary<string, string>
            {
                { "{{Date}}", DateTime.Now.ToString("yyyy-MM-dd")},
                { "{{Name}}", PatientDetails.FirstName +" "+PatientDetails.Surname},
                { "{{Employee}}", Convert.ToString(PatientDetails.EmployeeNumber)},
                { "{{ID}}", string.IsNullOrEmpty(PatientDetails.RsaId) ? PatientDetails.PassportNum : PatientDetails.RsaId },

            };

                PopulateWordDocument(templatePath, outputPath, placeholders);

                // Send the file to the browser for download
                Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + FileName + ".docm");
                Response.TransmitFile(outputPath);
                Response.End();

            }
            else if (region == "VanderbijlPark")
            {
                string templatePath = Server.MapPath("~/Templates/Vanderbijl/ReferralForm.docm");
                string outputPath = Server.MapPath("~/Templates/Vanderbijl/Processing/" + FileName + ".docm");
                // Data to populate
                var placeholders = new Dictionary<string, string>
            {
                { "{{Date}}", DateTime.Now.ToString("yyyy-MM-dd")},
                { "{{Name}}", PatientDetails.FirstName +" "+PatientDetails.Surname},
                { "{{Employee}}", Convert.ToString(PatientDetails.EmployeeNumber)},
                { "{{ID}}", string.IsNullOrEmpty(PatientDetails.RsaId) ? PatientDetails.PassportNum : PatientDetails.RsaId },

            };

                PopulateWordDocument(templatePath, outputPath, placeholders);

                try
                {
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                    Response.AppendHeader("Content-Disposition", "attachment; filename=" + FileName + ".docm");
                    Response.TransmitFile(outputPath);
                    Response.Flush();
                    Response.SuppressContent = true;
                }
                finally
                {
                    if (File.Exists(outputPath))
                    {
                        try
                        {
                            File.Delete(outputPath);
                        }
                        catch (Exception ex)
                        {
                            LogError("Error deleting file: " + ex.Message);
                        }
                    }
                }

            }

           
        }


        public static void LogError(string sMessage)
        {
            var appDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var logfileDirectory = ConfigurationManager.AppSettings["LogFile"];

            string sLogfile = "VDBMed_" + DateTime.Now.ToShortDateString().Replace('/', '_') + ".log";
            string sFileStorageDirectory = Path.Combine(appDirectory, logfileDirectory);

            StreamWriter swFile;

            string sLogLine = "\n" + DateTime.Now + " Log Message: " + sMessage + "\n";

            //Add line to log file
            swFile = File.AppendText(sFileStorageDirectory + "\\" + sLogfile);
            swFile.Write(sLogLine);
            swFile.Close();
            swFile.Dispose();
        }

        protected void PrintFitness_Click(object sender, EventArgs e)
        {




            int patientId = Convert.ToInt32(Session["SelectedEmployeeId"]); // Replace with the actual value
            int medicalId = Convert.ToInt32(Session["LastSavedMedicalID"]);

            
            
            //Services
            var PatientDetails = _employeeService.GetEmployeeById(patientId);
            var MedicalDetails = _MedicalHistoryService.GetMedicalHistoryDetailsById(medicalId);


            if (PatientDetails == null)
            {
                LogError("Error Getting patient");
            }
            else if (MedicalDetails == null)
            {
                LogError("Error Getting Medicals");
            }



            //Firm Name
            string Workplace = "";
            Workplace = _WorkHistoryService.GetFirmByID(MedicalDetails.Firm);

            //Firm Name
            string Department = "";
            Workplace = _WorkHistoryService.GetFirmByID(MedicalDetails.Firm);


            //Medical TYpe
            string MedicalType = "";
            MedicalType = _MedicalHistoryService.GetMedicalType(MedicalDetails.ExamType);

           

            //Fitness Type
            string FitnessType = "";

            if (MedicalDetails.FitCert == 0)
            {
                FitnessType = "Fit for duty as per job description / access granted";
            }
            else if (MedicalDetails.FitCert == 1)
            {
                FitnessType = "Fit for duty subjected to specific exclusions";
            }
            else if (MedicalDetails.FitCert == 2)
            {
                FitnessType = "Fit with follow-up / access denied after date as mentioned: "+ Convert.ToDateTime(MedicalDetails.FollowDate).ToString("yyyy-MM-dd");
            }
            else if (MedicalDetails.FitCert == 3)
            {
                FitnessType = "UNFIT / Access Denied - Follow up date: " + Convert.ToDateTime(MedicalDetails.FollowUpDate).ToString("yyyy-MM-dd");
            }


            //OHNP
            var OHNPID = _ohnpService.GetOHNPDetailsByValue(MedicalDetails.OHNP);
            var OHNPObject = _ohnpService.GetOHNPDetailsById(OHNPID);
            




            //Creating file name
            string FileName = "";
            if (PatientDetails.EmployeeType == "Contractor")
            {
                if (!string.IsNullOrEmpty(PatientDetails.RsaId))
                {
                    FileName = "Fitness Certificate" + "_" + "C" + "_" + PatientDetails.RsaId.Trim() + "_" + PatientDetails.Surname + " " + PatientDetails.Initials + "_" + Convert.ToDateTime(MedicalDetails.sDate).ToString("yyyy-MM-dd");
                }
                else
                {
                    FileName = "Fitness Certificate" + "_" + "C" + "_" + PatientDetails.PassportNum.Trim() + "_" + PatientDetails.Surname + " " + PatientDetails.Initials + "_" + Convert.ToDateTime(MedicalDetails.sDate).ToString("yyyy-MM-dd");
                }

            }
            else
            {
                if (PatientDetails?.EmployeeNumber == "" || PatientDetails?.EmployeeNumber == null || PatientDetails?.EmployeeNumber == "0")
                {

                    FileName = "Fitness Certificate" + "_" + "P" + "_" + PatientDetails.RsaId.Trim() + "_" + PatientDetails.Surname + " " + PatientDetails.Initials + "_" + Convert.ToDateTime(MedicalDetails.sDate).ToString("yyyy-MM-dd");
                }
                else
                {
                    FileName = "Fitness Certificate" + "_" + "P" + "_" + PatientDetails.EmployeeNumber + "_" + PatientDetails.Surname + " " +  PatientDetails.Initials + "_" + Convert.ToDateTime(MedicalDetails.sDate).ToString("yyyy-MM-dd");
                }

            }


            //check the region first

            var region = Session[SESSION_REGION] as string;

            if (region == "Newcastle")
            {
                string templatePath = Server.MapPath("~/Templates/Newcastle/FitnessCertificate.docm");
                string outputPath = Server.MapPath("~/Templates/Newcastle/Processing/" + FileName + ".docm");

                var placeholders = new Dictionary<string, string>
            {
                { "{{Name}}", PatientDetails.FirstName + ' ' + PatientDetails.Surname},
                { "{{Contact}}", PatientDetails.CellNum},
                { "{{Company}}", Workplace},
                { "{{Division}}", PatientDetails.PersonalSubAreaDesc},
                { "{{Medical}}", MedicalType},
                { "{{Date}}",Convert.ToDateTime(MedicalDetails.sDate).ToString("yyyy-MM-dd")},
                { "{{ID}}", PatientDetails.RsaId },
                { "{{Employee}}", PatientDetails.EmployeeNumber },
                { "{{Job}}", MedicalDetails.JobDescrip},
                { "{{Exposure}}", MedicalDetails.Exposure},

                { "{{Fitness}}", FitnessType},

                { "{{E1}}", MedicalDetails.xNone?"X":""},
                { "{{E2}}", MedicalDetails.xNoise?"X":""},
                { "{{E3}}", MedicalDetails.xHeights?"X":""},
                { "{{E4}}", MedicalDetails.xResp?"X":""},
                { "{{E5}}", MedicalDetails.xDrive?"X":""},
                { "{{E6}}", MedicalDetails.xConf?"X":""},
                { "{{E7}}", MedicalDetails.xHeat?"X":""},
                { "{{E8}}", MedicalDetails.xMach?"X":""},
                { "{{E9}}", MedicalDetails.xLift?"X":""},
                { "{{E10}}", MedicalDetails.xHarn?"X":""},

                { "{{ME1}}", MedicalDetails.tPhysical?"X":""},
                { "{{ME2}}", MedicalDetails.tAudio?"X":""},
                { "{{ME3}}", MedicalDetails.tVision?"X":""},
                { "{{ME4}}", MedicalDetails.tXRay?"X":""},
                { "{{ME5}}", MedicalDetails.tVital?"X":""},
                { "{{ME6}}", MedicalDetails.tLung?"X":""},
                { "{{ME7}}", MedicalDetails.tUrine?"X":""},

                { "{{Comment}}", MedicalDetails.CommentReferral},

                { "{{OHNP}}", MedicalDetails.OHNP},
                { "{{SANC}}", OHNPObject.SancNum},
                { "{{Qualification}}", OHNPObject.Qualification},


                { "{{Details}}",  PatientDetails.FirstName +" "+PatientDetails.Initials+" "+PatientDetails.RsaId},

                { "{{Time}}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")},


                { "{{Physical}}", $"(W:{MedicalDetails.Weight})(H:{MedicalDetails.Length})(BMI:{MedicalDetails.BMI})"},
                { "{{Audiogram}}", $"(PHL:{MedicalDetails.aPHL})"},
                { "{{Visual}}",  $"(L:{MedicalDetails.vLeft})(R:{MedicalDetails.vRight})(D:{MedicalDetails.vDept})(Col:{MedicalDetails.vColour}) "},
                { "{{Chest}}", MedicalDetails.XRay},
                { "{{Vital}}",$"(BG:{MedicalDetails.BloodSugar})(BP:{MedicalDetails.BloodPressure})(Pulse:{MedicalDetails.Pulse})"},
                { "{{Lung}}", $"(FEV1/FVC%:{MedicalDetails.sFeV1FVC})"},
                { "{{Urine}}", MedicalDetails.uNil?"NIL":""},
                { "{{Heart}}", MedicalDetails.Heart},
                { "{{Lungs}}", MedicalDetails.Lungs},
                { "{{Abdomen}}", MedicalDetails.Abdomen},
                { "{{Extremities}}", MedicalDetails.Extremities},
                { "{{Comments}}",MedicalDetails.OHNPComment},
                { "{{Referral}}",MedicalDetails.ReferTo},
                { "{{Validity}}",MedicalDetails.sDate.AddYears(1).ToString("yyyy-MM-dd")},
                //add doctor's details  based on region
            };

                PopulateWordDocument(templatePath, outputPath, placeholders);

                // Send the file to the browser for download
                try
                {
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                    Response.AppendHeader("Content-Disposition", "attachment; filename=" + FileName + ".docm");
                    Response.TransmitFile(outputPath);
                    Response.Flush();
                    Response.SuppressContent = true;
                }
                finally
                {
                    if (File.Exists(outputPath))
                    {
                        try
                        {
                            File.Delete(outputPath);
                        }
                        catch (Exception ex)
                        {
                            LogError("Error deleting file: " + ex.Message);
                        }
                    }
                }
            }
            else if (region == "VanderbijlPark"){

                string templatePath = Server.MapPath("~/Templates/Vanderbijl/FitnessCertificate.docm");
                string outputPath = Server.MapPath("~/Templates/Vanderbijl/Processing/" + FileName + ".docm");

                var placeholders = new Dictionary<string, string>
            {
                { "{{Name}}", PatientDetails.FirstName + ' ' + PatientDetails.Surname},
                { "{{Contact}}", PatientDetails.CellNum},
                { "{{Company}}", Workplace},
                { "{{Division}}", PatientDetails.PersonalSubAreaDesc},
                { "{{Medical}}", MedicalType},
                { "{{Date}}",Convert.ToDateTime(MedicalDetails.sDate).ToString("yyyy-MM-dd")},
                { "{{ID}}", PatientDetails.RsaId },
                { "{{Employee}}", PatientDetails.EmployeeNumber },
                { "{{Job}}", MedicalDetails.JobDescrip},
                { "{{Exposure}}", MedicalDetails.Exposure},

                { "{{Fitness}}", FitnessType},

                { "{{E1}}", MedicalDetails.xNone?"X":""},
                { "{{E2}}", MedicalDetails.xNoise?"X":""},
                { "{{E3}}", MedicalDetails.xHeights?"X":""},
                { "{{E4}}", MedicalDetails.xResp?"X":""},
                { "{{E5}}", MedicalDetails.xDrive?"X":""},
                { "{{E6}}", MedicalDetails.xConf?"X":""},
                { "{{E7}}", MedicalDetails.xHeat?"X":""},
                { "{{E8}}", MedicalDetails.xMach?"X":""},
                { "{{E9}}", MedicalDetails.xLift?"X":""},
                { "{{E10}}", MedicalDetails.xHarn?"X":""},

                { "{{ME1}}", MedicalDetails.tPhysical?"X":""},
                { "{{ME2}}", MedicalDetails.tAudio?"X":""},
                { "{{ME3}}", MedicalDetails.tVision?"X":""},
                { "{{ME4}}", MedicalDetails.tXRay?"X":""},
                { "{{ME5}}", MedicalDetails.tVital?"X":""},
                { "{{ME6}}", MedicalDetails.tLung?"X":""},
                { "{{ME7}}", MedicalDetails.tUrine?"X":""},

                { "{{Comment}}", MedicalDetails.CommentReferral},

                { "{{OHNP}}", MedicalDetails.OHNP},
                { "{{SANC}}", OHNPObject.SancNum},
                { "{{Qualification}}", OHNPObject.Qualification},


                { "{{Details}}",  PatientDetails.FirstName +" "+PatientDetails.Initials+" "+PatientDetails.RsaId},

                { "{{Time}}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")},


                { "{{Physical}}", $"(W:{MedicalDetails.Weight})(H:{MedicalDetails.Length})(BMI:{MedicalDetails.BMI})"},
                { "{{Audiogram}}", $"(PHL:{MedicalDetails.aPHL})"},
                { "{{Visual}}",  $"(L:{MedicalDetails.vLeft})(R:{MedicalDetails.vRight})(D:{MedicalDetails.vDept})(Col:{MedicalDetails.vColour}) "},
                { "{{Chest}}", MedicalDetails.XRay},
                { "{{Vital}}",$"(BG:{MedicalDetails.BloodSugar})(BP:{MedicalDetails.BloodPressure})(Pulse:{MedicalDetails.Pulse})"},
                { "{{Lung}}", $"(FEV1/FVC%:{MedicalDetails.sFeV1FVC})"},
                { "{{Urine}}", MedicalDetails.uNil?"NIL":""},
                { "{{Heart}}", MedicalDetails.Heart},
                { "{{Lungs}}", MedicalDetails.Lungs},
                { "{{Abdomen}}", MedicalDetails.Abdomen},
                { "{{Extremities}}", MedicalDetails.Extremities},
                { "{{Comments}}",MedicalDetails.OHNPComment},
                { "{{Referral}}",MedicalDetails.ReferTo},
                { "{{Validity}}",MedicalDetails.sDate.AddYears(1).ToString("yyyy-MM-dd")},
                //add doctor's details  based on region
            };

                PopulateWordDocument(templatePath, outputPath, placeholders);


                // Send the file to the browser for download
                try
                {
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                    Response.AppendHeader("Content-Disposition", "attachment; filename=" + FileName + ".docm");
                    Response.TransmitFile(outputPath);
                    Response.Flush();
                    Response.SuppressContent = true;
                }
                finally
                {
                    if (File.Exists(outputPath))
                    {
                        try
                        {
                            File.Delete(outputPath);
                        }
                        catch (Exception ex)
                        {
                            LogError("Error deleting file: " + ex.Message);
                        }
                    }
                }
            }
            

            
        }

        protected void btnPrintForm_Click(object sender, EventArgs e)
        {


            int patientId = Convert.ToInt32(Session["SelectedEmployeeId"]); 
           // int LastSavedRTW = Convert.ToInt32(Session["LastSavedReturnToWork"]);

            LogError("The Patient Id: " + patientId.ToString());


            //Services
            var PatientDetails = _employeeService.GetEmployeeById(patientId);
           // rtwHolder = Session["Test"];

            if (Session["RTWSeesionData"] is ReturnToWorkData returnToWorkData)
            {

                //Creating file name
                string FileName = "";
                if (PatientDetails.EmployeeType == "Contractor")
                {
                    if (!string.IsNullOrEmpty(PatientDetails.RsaId))
                    {
                        FileName = "Return To Work" + "_" + "C" + "_" + PatientDetails.RsaId.Trim() + "_" + PatientDetails.Surname + " " + PatientDetails.Initials + "_" + DateTime.Now.ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        FileName = "Return To Work" + "_" + "C" + "_" + PatientDetails.PassportNum.Trim() + "_" + PatientDetails.Surname + " " + PatientDetails.Initials + "_" + DateTime.Now.ToString("yyyy-MM-dd");
                    }

                }
                else
                {
                    if (PatientDetails?.EmployeeNumber == "" || PatientDetails?.EmployeeNumber == null || PatientDetails?.EmployeeNumber == "0")
                    {

                        FileName = "Return To Work" + "_" + "P" + "_" + PatientDetails.RsaId.Trim() + "_" + PatientDetails.Surname + " " + PatientDetails.Initials + "_" + DateTime.Now.ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        FileName = "Return To Work" + "_" + "P" + "_" + PatientDetails.EmployeeNumber + "_" + PatientDetails.Surname + " " + PatientDetails.Initials + "_" + DateTime.Now.ToString("yyyy-MM-dd");
                    }

                }

                //Check region and print based on region
                var region = Session[SESSION_REGION] as string;

                if (region == "Newcastle")
                {

                    string templatePath = Server.MapPath("~/Templates/Newcastle/RTWForm.docm");
                    string outputPath = Server.MapPath("~/Templates/Newcastle/Processing/" + FileName + ".docm");

                    StringBuilder restrictions = new StringBuilder();

                    var restrictionList = new List<(bool, string)>
                    {
                        (returnToWorkData.NoDrive, "Not to drive on premises. "),
                        (returnToWorkData.NoDust, "Not to work in dusty environment. "),
                        (returnToWorkData.NoHeat, "Not to work in extreme heat. "),
                        (returnToWorkData.LimitedBending, "Limited bending/squatting. "),
                        (returnToWorkData.LimitedWalking, "Limited walking. "),
                        (returnToWorkData.LimitedStairClimbing, "Limited stair climbing. "),
                        (returnToWorkData.NoUnbarricadedMachinery, "Not to work near un-barricaded moving machinery. "),
                        (returnToWorkData.NoOperateMachinery, "Not to operate moving machinery. "),
                        (returnToWorkData.NoGasses, "Not to be exposed to gasses & chemicals. "),
                        (returnToWorkData.NoStrenuousWork, "Not to do strenuous physical work. "),
                        (returnToWorkData.NoOpenFlames, "Not to work near open flames and fires. "),
                        (returnToWorkData.NoLadders, "Not to climb ladders. "),
                        (returnToWorkData.NoHeavyObjects, "Not to lift or push heavy objects. "),
                    };

                    // Append only the true conditions
                    foreach (var (condition, message) in restrictionList)
                    {
                        if (condition)
                        {
                            restrictions.Append(message);
                        }
                    }

                    // Convert to string
                    string finalRestrictions = restrictions.ToString();

                    TimeSpan dateDifference = Convert.ToDateTime(returnToWorkData.RestrictionsEnd) - Convert.ToDateTime(returnToWorkData.RestrictionsStart);


                    // Data to populate
                    var placeholders = new Dictionary<string, string>
            {
                { "{{Name}}", PatientDetails.FirstName + ' ' + PatientDetails.Surname},
                { "{{Contact}}", PatientDetails.CellNum},
                { "{{Employee}}", PatientDetails.EmployeeNumber.ToString()},
                { "{{Date}}", DateTime.Now.ToString("yyyy-MM-dd")},
                { "{{ID}}", string.IsNullOrEmpty(PatientDetails.RsaId) ? PatientDetails.PassportNum : PatientDetails.RsaId },
                { "{{Restrictions}}", finalRestrictions },
                { "{{Off}}", Convert.ToDateTime(returnToWorkData.SickLeaveStart).ToString("yyyy-MM-dd")},
                { "{{To}}", Convert.ToDateTime(returnToWorkData.SickLeaveEnd).ToString("yyyy-MM-dd")},
                { "{{Commence}}", Convert.ToDateTime(returnToWorkData.RestrictionsStart).ToString("yyyy-MM-dd")},
                { "{{Review}}", Convert.ToDateTime(returnToWorkData.RestrictionsEnd).ToString("yyyy-MM-dd")},
                { "{{Job}}", Convert.ToString(PatientDetails.PositionDesc)},
                { "{{Section}}", Convert.ToString(PatientDetails.PersonalSubAreaDesc)},
                { "{{Division}}", Convert.ToString(PatientDetails.PersonalAreaDesc)},
                { "{{Length}}",dateDifference.Days.ToString() + " Days"},

            };




                    PopulateWordDocument(templatePath, outputPath, placeholders);

                    try
                    {
                        Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                        Response.AppendHeader("Content-Disposition", "attachment; filename=" + FileName + ".docm");
                        Response.TransmitFile(outputPath);
                        Response.Flush();
                        Response.SuppressContent = true;
                    }
                    finally
                    {
                        if (File.Exists(outputPath))
                        {
                            try
                            {
                                File.Delete(outputPath);
                            }
                            catch (Exception ex)
                            {
                                LogError("Error deleting file: " + ex.Message);
                            }
                        }
                    }

                }
                else if (region == "VanderbijlPark")
                {
                    string templatePath = Server.MapPath("~/Templates/Vanderbijl/RTWForm.docm");
                    string outputPath = Server.MapPath("~/Templates/Vanderbijl/Processing/" + FileName + ".docm");

                    StringBuilder restrictions = new StringBuilder();

                    var restrictionList = new List<(bool, string)>
                    {
                        (returnToWorkData.NoDrive, "Not to drive on premises. "),
                        (returnToWorkData.NoDust, "Not to work in dusty environment. "),
                        (returnToWorkData.NoHeat, "Not to work in extreme heat. "),
                        (returnToWorkData.LimitedBending, "Limited bending/squatting. "),
                        (returnToWorkData.LimitedWalking, "Limited walking. "),
                        (returnToWorkData.LimitedStairClimbing, "Limited stair climbing. "),
                        (returnToWorkData.NoUnbarricadedMachinery, "Not to work near un-barricaded moving machinery. "),
                        (returnToWorkData.NoOperateMachinery, "Not to operate moving machinery. "),
                        (returnToWorkData.NoGasses, "Not to be exposed to gasses & chemicals. "),
                        (returnToWorkData.NoStrenuousWork, "Not to do strenuous physical work. "),
                        (returnToWorkData.NoOpenFlames, "Not to work near open flames and fires. "),
                        (returnToWorkData.NoLadders, "Not to climb ladders. "),
                        (returnToWorkData.NoHeavyObjects, "Not to lift or push heavy objects. "),
                    };

                    // Append only the true conditions
                    foreach (var (condition, message) in restrictionList)
                    {
                        if (condition)
                        {
                            restrictions.Append(message);
                        }
                    }

                    // Convert to string
                    string finalRestrictions = restrictions.ToString();

                    TimeSpan dateDifference = Convert.ToDateTime(returnToWorkData.RestrictionsEnd) - Convert.ToDateTime(returnToWorkData.RestrictionsStart);


                    // Data to populate
                    var placeholders = new Dictionary<string, string>
            {
                { "{{Name}}", PatientDetails.FirstName + ' ' + PatientDetails.Surname},
                { "{{Contact}}", PatientDetails.CellNum},
                { "{{Employee}}", PatientDetails.EmployeeNumber.ToString()},
                { "{{Date}}", DateTime.Now.ToString("yyyy-MM-dd")},
                { "{{ID}}", string.IsNullOrEmpty(PatientDetails.RsaId) ? PatientDetails.PassportNum : PatientDetails.RsaId },
                { "{{Restrictions}}", finalRestrictions },
                { "{{Off}}", Convert.ToDateTime(returnToWorkData.SickLeaveStart).ToString("yyyy-MM-dd")},
                { "{{To}}", Convert.ToDateTime(returnToWorkData.SickLeaveEnd).ToString("yyyy-MM-dd")},
                { "{{Commence}}", Convert.ToDateTime(returnToWorkData.RestrictionsStart).ToString("yyyy-MM-dd")},
                { "{{Review}}", Convert.ToDateTime(returnToWorkData.RestrictionsEnd).ToString("yyyy-MM-dd")},
                { "{{Job}}", Convert.ToString(PatientDetails.PositionDesc)},
                { "{{Section}}", Convert.ToString(PatientDetails.PersonalSubAreaDesc)},
                { "{{Division}}", Convert.ToString(PatientDetails.PersonalAreaDesc)},
                { "{{Length}}",dateDifference.Days.ToString() + " Days"},

            };




                    PopulateWordDocument(templatePath, outputPath, placeholders);

                    try
                    {
                        Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                        Response.AppendHeader("Content-Disposition", "attachment; filename=" + FileName + ".docm");
                        Response.TransmitFile(outputPath);
                        Response.Flush();
                        Response.SuppressContent = true;
                    }
                    finally
                    {
                        if (File.Exists(outputPath))
                        {
                            try
                            {
                                File.Delete(outputPath);
                            }
                            catch (Exception ex)
                            {
                                LogError("Error deleting file: " + ex.Message);
                            }
                        }
                    }

                }
    
            }
            else
            {
                //If they is not session
            }

        }

        protected void btnPrintMedExit_Click(object sender, EventArgs e)
        {

            int patientId = Convert.ToInt32(Session["SelectedEmployeeId"]);
            int medicalexitId = Convert.ToInt32(Session["LastSavedMedExitId"]);

            LogError("The Patient Id: " + patientId.ToString());


            var PatientDetails = _employeeService.GetEmployeeById(patientId);

            var MedExitdetails = _medicalExitService.GetMedicalExitDetailsById(medicalexitId);

            //var MedicalDetails = _MedicalHistoryService.GetMedicalHistoryDetailsById(medicalexitId);
            var firmdetails = _medicalExitService.GetMedicalExitFirmById(patientId);

            if (PatientDetails == null)
            {
                LogError("Error Getting patient");
            }
            else if (MedExitdetails == null)
            {
                LogError("Error Getting Medicals");
            }

            //Firm Name
            string Workplace = "";
            //Workplace = _WorkHistoryService.GetFirmByID(firmdetails);
            Workplace = PatientDetails.EmployeeNumber;

            //Firm Name
            string Department = "";
            Workplace = _WorkHistoryService.GetFirmByID(firmdetails);


            //OHNP
            //var OHNPID = _ohnpService.GetOHNPDetailsByValue(MedicalDetails.OHNP);
            //var OHNPObject = _ohnpService.GetOHNPDetailsById(OHNPID);


            //Creating file name
                string FileName = "";
                if (PatientDetails.EmployeeType == "Contractor")
                {
                    if (!string.IsNullOrEmpty(PatientDetails.RsaId))
                    {
                        FileName = "Medical Exit" + "_" + "C" + "_" + PatientDetails.RsaId.Trim() + "_" + PatientDetails.Surname + " " + PatientDetails.Initials + "_" + DateTime.Now.ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        FileName = "Medical Exit " + "_" + "C" + "_" + PatientDetails.PassportNum.Trim() + "_" + PatientDetails.Surname + " " + PatientDetails.Initials + "_" + DateTime.Now.ToString("yyyy-MM-dd");
                    }

                }
                else
                {
                    if (PatientDetails?.EmployeeNumber == "" || PatientDetails?.EmployeeNumber == null || PatientDetails?.EmployeeNumber == "0")
                    {

                        FileName = "Medical Exit" + "_" + "P" + "_" + PatientDetails.RsaId.Trim() + "_" + PatientDetails.Surname + " " + PatientDetails.Initials + "_" + DateTime.Now.ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        FileName = "Medical Exit" + "_" + "P" + "_" + PatientDetails.EmployeeNumber + "_" + PatientDetails.Surname + " " + PatientDetails.Initials + "_" + DateTime.Now.ToString("yyyy-MM-dd");
                    }

                }


            //check region and print based on region
            var region = Session[SESSION_REGION] as string;

            if (region == "Newcastle")
            {
                string templatePath1 = Server.MapPath("~/Templates/Newcastle/ExitMedicalForm.docm");
                string outputPath = Server.MapPath("~/Templates/Newcastle/Processing/" + FileName + ".docm");

                // Data to populate
                var placeholders = new Dictionary<string, string>
                {
                     { "{{Name}}", PatientDetails.FirstName + ' ' + PatientDetails.Surname},
                     { "{{ID}}", PatientDetails.RsaId },
                     { "{{company}}", PatientDetails.EmployeeNumber },
                     

                     //labor history
                     { "{{Occupation}}", MedExitdetails.Occupation},
                     { "{{date1}}", Convert.ToDateTime(MedExitdetails.DateFrom).ToString("yyyy-MM-dd")},
                     { "{{date2}}", Convert.ToDateTime(MedExitdetails.DateTo).ToString("yyyy-MM-dd")},
                     { "{{S1}}", MedExitdetails.Shift?"X":""},
                     { "{{S2}}", MedExitdetails.Dust?"X":""},
                     { "{{S3}}", MedExitdetails.Noise?"X":""},
                     { "{{S4}}", MedExitdetails.Heat?"X":""},
                     { "{{S5}}", MedExitdetails.Radiation?"X":""},
                     { "{{S6}}", MedExitdetails.Other? MedExitdetails.Otherval:""},


                     //exit summary
                     {"{{date3}}", Convert.ToDateTime(MedExitdetails.DateLastExam).ToString("yyyy-MM-dd")},
                     {"{{date4}}", Convert.ToDateTime(MedExitdetails.DateInitialExam).ToString("yyyy-MM-dd")},

                    //CXR
                     {"{{not}}", MedExitdetails.ChestXray?.ToLower() == "not done" ? "X" : "" },
                     {"{{normal}}", MedExitdetails.ChestXray?.ToLower() == "normal" ? "X" : "" },
                     {"{{small}}",MedExitdetails.ChestXray?.ToLower() == "small opacities" ? "X" : ""},
                     {"{{large}}",MedExitdetails.ChestXray?.ToLower() == "large opacities" ? "X" : ""},
                     {"{{norm}}",MedExitdetails.ChestXrayvalue},
                     //Lung function
                     {"{{lung}}",MedExitdetails.LungFunc?.ToString() == "Not Done" ? "X"  : ""},
                     {"{{lung1}}",MedExitdetails.LungFunc?.ToString() == "FEC%" ? MedExitdetails.lungval : ""},
                     {"{{lung2}}",MedExitdetails.LungFunc?.ToString() == "FEVI%" ? MedExitdetails.lungval  : ""},
                     {"{{lung3}}",MedExitdetails.LungFunc?.ToString() == "FVC%/FEVI%" ? MedExitdetails.lungval : ""},
                     

                      //
                     {"{{injuries}}", MedExitdetails.OccupDisease?.ToLower() == "yes" ? "X" : ""},
                     {"{{injury}}", MedExitdetails.OccupDisease?.ToLower() == "no" ? "X" : ""},




                     //Audiometry


                     { "{{A1}}", MedExitdetails.LBase05},
                     { "{{A2}}", MedExitdetails.RBase05},
                     { "{{A3}}", MedExitdetails.LExit05},
                     { "{{A4}}", MedExitdetails.RExit05},
                     { "{{A5}}", MedExitdetails.LBase1},
                     { "{{A6}}", MedExitdetails.RBase1},
                     { "{{A7}}", MedExitdetails.LExit1},
                     { "{{A8}}", MedExitdetails.RExit1},
                     { "{{A9}}", MedExitdetails.LBase2},
                     { "{{A10}}", MedExitdetails.RBase2},
                     { "{{A11}}", MedExitdetails.LExit2},
                     { "{{A12}}", MedExitdetails.RExit2},
                     { "{{A13}}", MedExitdetails.LBase3},
                     { "{{A14}}", MedExitdetails.RBase3},
                     { "{{A15}}", MedExitdetails.LExit3},
                     { "{{A16}}", MedExitdetails.RExit3},

                     // OTHER
                     { "{{other}}", MedExitdetails.OtherBioMonitoring},
                    {"{{reason}}", MedExitdetails.comments },
                     { "{{details}}",MedExitdetails.Details },
                     { "{{claims}}", MedExitdetails.Claim_number},
                     { "{{compensation}}", MedExitdetails.Compensation},
                     { "{{due}}", MedExitdetails.Nil_due},
                     { "{{description}}", MedExitdetails.Awaiting_desc_cond},
                     { "{{reference}}", MedExitdetails.Awaiting_ref_no},
                     { "{{condition}}", MedExitdetails.Recieved_desc_cond},
                     { "{{number}}", MedExitdetails.Recieved_ref_no},
                     { "{{degree}}", MedExitdetails.Degree},

                };

                PopulateWordDocument(templatePath1, outputPath, placeholders);

                // Send the file to the browser for download
                try
                {
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                    Response.AppendHeader("Content-Disposition", "attachment; filename=" + FileName + ".docm");
                    Response.TransmitFile(outputPath);
                    Response.Flush();
                    Response.SuppressContent = true;
                }
                finally
                {
                    if (File.Exists(outputPath))
                    {
                        try
                        {
                            File.Delete(outputPath);
                        }
                        catch (Exception ex)
                        {
                            LogError("Error deleting file: " + ex.Message);
                        }
                    }
                }

            }

            else if (region == "VanderbijlPark")
            {
                string templatePath1 = Server.MapPath("~/Templates/Vanderbijl/ExitMedicalForm.docm");
                string outputPath = Server.MapPath("~/Templates/Vanderbijl/Processing/" + FileName + ".docm");

                // Data to populate
                var placeholders = new Dictionary<string, string>
                {
                     { "{{Name}}", PatientDetails.FirstName + ' ' + PatientDetails.Surname},
                     { "{{ID}}", PatientDetails.RsaId },
                     { "{{company}}", PatientDetails.EmployeeNumber },
                     

                     //labor history
                     { "{{Occupation}}", MedExitdetails.Occupation},
                     { "{{date1}}", Convert.ToDateTime(MedExitdetails.DateFrom).ToString("yyyy-MM-dd")},
                     { "{{date2}}", Convert.ToDateTime(MedExitdetails.DateTo).ToString("yyyy-MM-dd")},
                     { "{{S1}}", MedExitdetails.Shift?"X":""},
                     { "{{S2}}", MedExitdetails.Dust?"X":""},
                     { "{{S3}}", MedExitdetails.Noise?"X":""},
                     { "{{S4}}", MedExitdetails.Heat?"X":""},
                     { "{{S5}}", MedExitdetails.Radiation?"X":""},
                     { "{{S6}}", MedExitdetails.Other? MedExitdetails.Otherval:""},


                     //exit summary
                     {"{{date3}}", Convert.ToDateTime(MedExitdetails.DateLastExam).ToString("yyyy-MM-dd")},
                     {"{{date4}}", Convert.ToDateTime(MedExitdetails.DateInitialExam).ToString("yyyy-MM-dd")},

                    //CXR
                     {"{{not}}", MedExitdetails.ChestXray?.ToLower() == "not done" ? "X" : "" },
                     {"{{normal}}", MedExitdetails.ChestXray?.ToLower() == "normal" ? "X" : "" },
                     {"{{small}}",MedExitdetails.ChestXray?.ToLower() == "small opacities" ? "X" : ""},
                     {"{{large}}",MedExitdetails.ChestXray?.ToLower() == "large opacities" ? "X" : ""},
                     {"{{norm}}",MedExitdetails.ChestXrayvalue},
                     //Lung function
                     {"{{lung}}",MedExitdetails.LungFunc?.ToString() == "Not Done" ? "X" : ""},
                     {"{{lung1}}",MedExitdetails.LungFunc?.ToString() == "FEC%" ? "X" : ""},
                     {"{{lung2}}",MedExitdetails.LungFunc?.ToString() == "FEVI%" ? "X" : ""},
                     {"{{lung3}}",MedExitdetails.LungFunc?.ToString() == "FEC%/FEVI%" ? "X" : ""},
                     

                      //
                     {"{{injuries}}", MedExitdetails.OccupDisease?.ToLower() == "yes" ? "X" : ""},
                     {"{{injury}}", MedExitdetails.OccupDisease?.ToLower() == "no" ? "X" : ""},




                     //Audiometry


                     { "{{A1}}", MedExitdetails.LBase05},
                     { "{{A2}}", MedExitdetails.RBase05},
                     { "{{A3}}", MedExitdetails.LExit05},
                     { "{{A4}}", MedExitdetails.RExit05},
                     { "{{A5}}", MedExitdetails.LBase1},
                     { "{{A6}}", MedExitdetails.RBase1},
                     { "{{A7}}", MedExitdetails.LExit1},
                     { "{{A8}}", MedExitdetails.RExit1},
                     { "{{A9}}", MedExitdetails.LBase2},
                     { "{{A10}}", MedExitdetails.RBase2},
                     { "{{A11}}", MedExitdetails.LExit2},
                     { "{{A12}}", MedExitdetails.RExit2},
                     { "{{A13}}", MedExitdetails.LBase3},
                     { "{{A14}}", MedExitdetails.RBase3},
                     { "{{A15}}", MedExitdetails.LExit3},
                     { "{{A16}}", MedExitdetails.RExit3},

                     // OTHER
                     { "{{other}}", MedExitdetails.OtherBioMonitoring},
                    {"{{reason}}", MedExitdetails.comments },
                     { "{{details}}",MedExitdetails.Details },
                     { "{{claims}}", MedExitdetails.Claim_number},
                     { "{{compensation}}", MedExitdetails.Compensation},
                     { "{{due}}", MedExitdetails.Nil_due},
                     { "{{description}}", MedExitdetails.Awaiting_desc_cond},
                     { "{{reference}}", MedExitdetails.Awaiting_ref_no},
                     { "{{condition}}", MedExitdetails.Recieved_desc_cond},
                     { "{{number}}", MedExitdetails.Recieved_ref_no},
                     { "{{degree}}", MedExitdetails.Degree},

                };

                PopulateWordDocument(templatePath1, outputPath, placeholders);

                // Send the file to the browser for download
                try
                {
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                    Response.AppendHeader("Content-Disposition", "attachment; filename=" + FileName + ".docm");
                    Response.TransmitFile(outputPath);
                    Response.Flush();
                    Response.SuppressContent = true;
                }
                finally
                {
                    if (File.Exists(outputPath))
                    {
                        try
                        {
                            File.Delete(outputPath);
                        }
                        catch (Exception ex)
                        {
                            LogError("Error deleting file: " + ex.Message);
                        }
                    }
                }
            }

        }

        public void PopulateWordDocument(string templatePath, string outputPath, Dictionary<string, string> placeholders)
        {
            // Copy the template to a new file to avoid modifying the original
            File.Copy(templatePath, outputPath, true);

            // Open the Word document
            using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(outputPath, true))
            {
                var body = wordDoc.MainDocumentPart.Document.Body;

                // Replace placeholders
                foreach (var placeholder in placeholders)
                {
                    foreach (var text in body.Descendants<Text>())
                    {
                        if (text.Text.Contains(placeholder.Key))
                        {
                            text.Text = text.Text.Replace(placeholder.Key, placeholder.Value);
                        }
                    }
                }

                wordDoc.MainDocumentPart.Document.Save();
            }
        }

        #endregion


        #region Reports
        protected void btnCompileReport_Click(object sender, EventArgs e)
        {
            

        }

        #endregion

    }

    internal class WordprocessingDocument
    {
    }
}