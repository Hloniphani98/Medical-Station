<%@ Page Language="C#" MasterPageFile="~/Cork.Master" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="AMSAMedi.Index" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Link to the stylesheet -->
    <link rel="stylesheet" href="Content/Site.css" />
    <script src="Scripts/script.js" type="text/javascript"></script>


    <!-- Submenu for Patient -->
    <div class="menu-container">
        <ul class="menu">

            <li>
                <a>
                    <i class="fa fa-user"></i>Patient Options
                </a>

                <ul class="submenu">
                    <li><a onclick="openPopup()"><i class="fas fa-plus"></i>Create Patient</a></li>
                    <li><a onclick="OpenFindPopupForm()"><i class="fas fa-search"></i>Find Patient</a></li>
                    <li><a id="EditPatientLink" href="javascript:void(0);" runat="server" onclick="OpenEditPopupForm()"><i class="fas fa-edit"></i>Edit Patient</a></li>
                </ul>
            </li>
            <li>
                <a onclick="OpenFirmPopupForm()">
                    <i class="fas fa-cogs"></i>Firm Management
                </a>
            </li>
            <li>
                <a onclick="OpenOHNPPopupForm()">
                    <i class="fas fa-user-md"></i>OHNP/OMP Management
                </a>
            </li>
    </ul>
    </div>
    <!--  <asp:Label ID="lblMessage" runat="server" CssClass="color-heading" Text=""></asp:Label> -->
    <hr />


    <!-- Patient History Section -->
            <div class="d-flex justify-content-between">
                 <div class="form-section-3 me-3" style="flex: 1;">
                    <div class="container-fluid">
                        <h2 class="text-left">Patient History</h2>
                        <br />
                        <asp:Label ID="lblPatientName" runat="server" CssClass="color-heading" Text="<b>Name Surname</b>" Visible="false"></asp:Label>
                        <br />
                        <div class="row mt-12">
                            <div class="col-md-12">
                                <label for="work-history"><b>Work History</b></label>
                                <asp:ListBox ID="lstWorkHistory" runat="server" CssClass="custom-select" Rows="3" AutoPostBack="true" OnSelectedIndexChanged="lstWorkHistory_SelectedIndexChanged"></asp:ListBox>
                            </div>
                        </div>
                        <br />
                        <div class="row mt-12">
                            <div class="col-md-12">
                                <label for="medical-history"><b>Medical History</b></label>
                                <asp:ListBox ID="lstMedicalHistory" runat="server" CssClass="custom-select" Rows="3" AutoPostBack="true" OnSelectedIndexChanged="lstMedicalHistory_SelectedIndexChanged"></asp:ListBox>
                            </div>
                        </div>
                        <br />
                        <div class="row mt-12">
                            <div class="col-md-12">
                                <label for="Return-history"><b>Return To Work History</b></label>
                                <asp:ListBox ID="lstReturnHistory" runat="server" CssClass="custom-select" Rows="3" AutoPostBack="true" OnSelectedIndexChanged="lstReturnHistory_SelectedIndexChanged"></asp:ListBox>
                            </div>
                        </div>
                        <br />
                        <div class="row mt-12">
                            <div class="col-md-12">
                                <label for="Medical Exit-history"><b>Medical Exit History</b></label>
                                <asp:ListBox ID="MedExitList" runat="server" CssClass="custom-select" Rows="3" AutoPostBack="true" OnSelectedIndexChanged="lstMedExitHistory_SelectedIndexChanged"></asp:ListBox>
                            </div>
                        </div>
                        <br />
                        <div class="row mt-12">
                            <div class="col-md-12">
                                <label for="Disability-Incapacity-history"><b>Disability & Incapacity History</b></label>
                                <asp:ListBox ID="Disability_Incapacitylist" runat="server" CssClass="custom-select" Rows="3" AutoPostBack="true" OnSelectedIndexChanged="lstDisability_incapacityHistory_SelectedIndexChanged"></asp:ListBox>
                            </div>
                        </div>
                        <br />
                        <div class="row mt-12">
                            <div class="col-md-12">
                                <label for="Injury-Duty-history"><b>Injury on Duty History</b></label>
                                <asp:ListBox ID="IODList" runat="server" CssClass="custom-select" Rows="3" AutoPostBack="true" OnSelectedIndexChanged="lstIOD_SelectedIndexChanged"></asp:ListBox>
                            </div>
                        </div>
                    </div>

                </div>
           


        <!-- Patient Detail Section -->
            <div class="form-section-2 me-3" style="flex: 4;">
                <div class="container-fluid">

                    <div id="Medical" class="Medical">
                        <div class="container-fluid">
                            <h2 class="text-left">Patient Details</h2>
                            <br />

                            <div class="d-flex justify-content-between">
                                <!-- First Form Section -->
                                <div class="form-section me-3" style="flex: 3;">
                                    <div class="row mt-2">
                                        <div class="col-md-4">
                                            <label class="form-label">Initials:</label>
                                            <asp:TextBox runat="server" ID="t_PD_initials" CssClass="form-control" Enabled="false"></asp:TextBox>
                                        </div>
                                        <div class="col-md-4">
                                            <label class="form-label">Surname:</label>
                                            <asp:TextBox runat="server" ID="t_PD_surname" CssClass="form-control" Enabled="false"></asp:TextBox>
                                        </div>
                                        <div class="col-md-4">
                                            <label class="form-label">First Name:</label>
                                            <asp:TextBox runat="server" ID="t_PD_firstName" CssClass="form-control" Enabled="false"></asp:TextBox>
                                        </div>

                                        <div class="col-md-4">
                                            <label class="form-label">Gender:</label>
                                            <asp:TextBox runat="server" ID="t_PD_gender" CssClass="form-control" Enabled="false"></asp:TextBox>
                                        </div>
                                        <div class="col-md-4">
                                            <label class="form-label">Ethnic:</label>
                                            <asp:TextBox runat="server" ID="t_PD_ethnic" CssClass="form-control" Enabled="false"></asp:TextBox>
                                        </div>
                                        <div class="col-md-4">
                                            <label class="form-label">DOB:</label>
                                            <asp:TextBox runat="server" ID="d_PD_DateOfBirth" TextMode="Date" CssClass="form-control" Enabled="false"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="row mt-1">
                                        <div class="col-md-4" style="max-width: none;">
                                            <label class="form-label">Employee Number:</label>
                                            <asp:TextBox runat="server" ID="t_PD_employeeNum" CssClass="form-control" Style="width: 100%; max-width: 500px;" Enabled="false"></asp:TextBox>
                                        </div>

                                        <div class="col-md-4" style="max-width: none;">
                                            <label class="form-label">ID Number (RSA):</label>
                                            <asp:TextBox runat="server" ID="t_PD_idNumber" CssClass="form-control" Style="width: 100%; max-width: 500px;" Enabled="false"></asp:TextBox>
                                        </div>

                                        <div class="col-md-4" style="max-width: none;">
                                            <label class="form-label">Passport Number:</label>
                                            <asp:TextBox runat="server" ID="t_PD_Passport" CssClass="form-control" Style="width: 100%; max-width: 500px;" Enabled="false"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="row mt-3">
                                        <div class="col-md-3">
                                            <label class="form-label">Cell Num:</label>
                                            <asp:TextBox runat="server" ID="t_PD_cellNumber" CssClass="form-control" Enabled="false"></asp:TextBox>
                                        </div>
                                        <div class="col-md-3">
                                            <label class="form-label">Tel Num:</label>
                                            <asp:TextBox runat="server" ID="t_PD_telNumber" CssClass="form-control" Enabled="false"></asp:TextBox>
                                        </div>
                                        <div class="col-md-6" style="max-width: none;">
                                            <label class="form-label">Email Address:</label>
                                            <asp:TextBox runat="server" ID="t_PD_emailAddress" CssClass="form-control" Style="width: 100%; max-width: 100%;" Enabled="false"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="row mt-1">
                                        <div class="col-md-4" style="max-width: none;">
                                            <label class="form-label">Disability:</label>
                                            <asp:TextBox runat="server" ID="t_PD_disability" CssClass="form-control" Style="width: 100%; max-width: 100%;" Enabled="false"></asp:TextBox>
                                        </div>

                                        <div class="col-md-4" style="max-width: none;">
                                            <label class="form-label">Occupational Diseases:</label>
                                            <asp:TextBox runat="server" ID="t_PD_Occupational" CssClass="form-control" Style="width: 100%; max-width: 100%;" Enabled="false"></asp:TextBox>
                                        </div>

                                        <!-- i have added this part -->
                                        <div class="col-md-4" style="max-width: none;">
                                        <label class="form-label">Home address:</label>
                                        <asp:TextBox runat="server" ID="TextBox32" CssClass="form-control" Style="width: 100%; max-width: 100%;" Enabled="false"></asp:TextBox>
                                        </div> 



                                    </div>
                                    <br />
                                    <div class="row mt-1">
                                        <div class="col-md-3">
                                            <label class="form-label">
                                                <asp:RadioButton ID="rb_PD_Permanent" runat="server" GroupName="PD_emplyeeType" Text="Permanent" Enabled="false" />
                                            </label>
                                        </div>
                                        <div class="col-md-3">
                                            <label class="form-label">
                                                <asp:RadioButton ID="rb_PD_Contractor" runat="server" GroupName="PD_emplyeeType" Text="Contractor" Enabled="false" />
                                            </label>
                                        </div>
                                    </div>
                                </div>

                                <!-- Second Form Section -->
                                <div class="form-section ms-3" style="flex: 1;">
                                    <div class="row mt-1">
                                        <div class="col-md-12">
                                            <label class="form-label">Address:</label>
                                            <asp:TextBox runat="server" ID="t_PD_Address1" CssClass="form-control" Enabled="false"></asp:TextBox>
                                            <asp:TextBox runat="server" ID="t_PD_Address2" CssClass="form-control" Enabled="false"></asp:TextBox>
                                            <asp:TextBox runat="server" ID="t_PD_Address3" CssClass="form-control" Enabled="false"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="row mt-1">
                                        <div class="col-md-12">
                                            <label class="form-label">City/Town:</label>
                                            <asp:TextBox runat="server" ID="t_PD_CityTown" CssClass="form-control" Enabled="false"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="row mt-1">
                                        <div class="col-md-12">
                                            <label class="form-label">Postal Code:</label>
                                            <asp:TextBox runat="server" ID="t_PD_PostalCode" CssClass="form-control" Enabled="false"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>

                            </div>

                        </div>

                        <!--Display Chronic Added-->
                        <div class="container-fluid">

                            <div class="form-section">

                                <b>Chronic Conditions </b>
                                <hr />
                                <div class="row mt-1">
                                    <div class="col-md-3" style="max-width: none;">
                                        <label class="form-label-sm">Hypertension:</label>
                                        <asp:TextBox runat="server" ID="t_PD_Hypertension" CssClass="form-control" Enabled="false"></asp:TextBox>

                                        <br />
                                    </div>
                                    <div class="col-md-3" style="max-width: none;">
                                        <label class="form-label-sm">Diabetes:</label>
                                        <asp:TextBox runat="server" ID="t_PD_Diabetes" CssClass="form-control" Enabled="false"></asp:TextBox>

                                        <br />
                                    </div>
                                    <div class="col-md-3" style="max-width: none;">
                                        <label class="form-label-sm">BMI:</label>
                                        <asp:TextBox runat="server" ID="t_PD_BMI" CssClass="form-control" Enabled="false"></asp:TextBox>

                                        <br />
                                    </div>
                                    <div class="col-md-3" style="max-width: none;">
                                        <label class="form-label-sm">Hearing PLH shift:</label>
                                        <asp:TextBox runat="server" ID="t_PD_Hearing" CssClass="form-control" Enabled="false"></asp:TextBox>

                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-md-4" style="max-width: none;">

                                        <asp:CheckBox ID="t_PD_Epilepsy" runat="server" Text="Epilepsy" Enabled="false" /><br />
                                        <asp:CheckBox ID="t_PD_Vision" runat="server" Text="Vision" Enabled="false" /><br />
                                    </div>
                                    <div class="col-md-4" style="max-width: none;">
                                        <asp:CheckBox ID="t_PD_Cardiac" runat="server" Text="Cardiac" Enabled="false" /><br />
                                        <asp:CheckBox ID="t_PD_Psychologic" runat="server" Text="Psychologic" Enabled="false" /><br />
                                    </div>
                                    <div class="col-md-4" style="max-width: none;">
                                        <asp:CheckBox ID="t_PD_Skin" runat="server" Text="Skin Condition" Enabled="false" /><br />
                                    </div>
                                </div>
                                <br />
                                <div class="row mt-1">
                                    <div class="col-md-5" style="max-width: none;">
                                        <label class="form-label-sm">Respiratory Disease:</label>
                                        <asp:TextBox ID="t_PD_Respiratory" runat="server" CssClass="form-control" Style="width: 100%; max-width: 500px;" Enabled="false"></asp:TextBox>
                                        <br />
                                    </div>
                                    <div class="col-md-5" style="max-width: none;">
                                        <label class="form-label-sm">Vulnerable Employee:</label>
                                        <asp:TextBox ID="t_PD_Vulnerable" runat="server" CssClass="form-control" Style="width: 100%; max-width: 500px;" Enabled="false"></asp:TextBox>
                                        <br />
                                    </div>
                                </div>
                            </div>


                        </div>
                    </div>

                    <!--End Chronic-->
                </div>
        
                <!-- Medical Services -->
                <div class="container-fluid">
                    <div class="row mt-1">
                        <div class="bordered-container">
                            <div class="bordered-text">Medical Options</div>
                            <br />
                            <div class="row mt-1">

                                <div class="col-md-4" style="max-width: none;">

                                    <button type="button" class="btn-Service" onclick="showContainer('FitnessServices')">Fitness</button>

                                </div>

                                <div class="col-md-4" style="max-width: none;">
                                    <button type="button" class="btn-Service" onclick="showContainer('RTWServices')">Return To Work</button>
                                </div>

                                <div class="col-md-4" style="max-width: none;">
                                    <button type="button" class="btn-Service" onclick="showContainer('ODServices')">Occupational Diseases</button>

                                </div>
                            </div>
                            <div class="row mt-2">
                                <div class="col-md-4" style="max-width: none;">
                                    <button type="button" class="btn-Service" onclick="showContainer('InjuryOD')">Injury on Duty</button>
                                </div>
                                <div class="col-md-4" style="max-width: none;">
                                    <button type="button" class="btn-Service" onclick="showContainer('MedicalExit')">Medical Exit </button>
                                </div>
                                <div class="col-md-4" style="max-width: none;">
                                    <button type="button" class="btn-Service" onclick="showContainer('Disability')">Disability & Incapacity</button>
                                </div>
                            </div>
                            <br />
                        </div>
                    </div>

                </div>


                <!-- Fitness Services -->
                <div id="FitnessServices" class="container-fluid" style="display: none">

                    <h2 class="text-left">Fitness Examination</h2>
                    <hr>
                    <!-- Tabs Section -->
                    <div class="form-section">

                        <div class="tab-section">
                            <div class="tab-header">
                                <button type="button" class="active" data-tab="examTab1">Examination Type</button>
                                <button type="button" data-tab="examTab2">Medical Examination</button>
                                <button type="button" data-tab="examTab3">Fitness Certificate</button>
                            </div>
                            <div class="tab-content">
                                <!-- Tabs (Examination Type) -->

                                <div id="examTab1" class="tab-pane active">
                                    <asp:UpdatePanel runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <div class="form-section me-3" style="flex: 2;">
                                                <asp:Panel ID="pnl_AllRadioButtons" runat="server">
                                                    <div class="row mt-1">
                                                        <div class="col-md-5" style="max-width: none;">
                                                            <label class="form-label">OHNP/OMP:</label>
                                                            <asp:DropDownList ID="ddl_FE_OHNP" runat="server" CssClass="form-select mb-2" AppendDataBoundItems="True">
                                                                <asp:ListItem Text="None" Value="None" />
                                                            </asp:DropDownList>
                                                            <br />
                                                            <asp:RadioButton ID="rb_FullMedical" runat="server" GroupName="MedicalOptions" Text="Full Medical" CssClass="radio-label" AutoPostBack="true" OnCheckedChanged="rb_CheckedChanged" /><br />
                                                            <asp:RadioButton ID="rb_AdminLowExposure" runat="server" GroupName="MedicalOptions" Text="Admin (Low Exposure)/ Periodical (No Xray/LungFunc)" CssClass="radio-label" AutoPostBack="true" OnCheckedChanged="rb_CheckedChanged" /><br />
                                                            <asp:RadioButton ID="rb_RailSafety" runat="server" GroupName="MedicalOptions" Text="Rail Safety Med" CssClass="radio-label" AutoPostBack="true" OnCheckedChanged="rb_CheckedChanged" /><br />
                                                            <asp:RadioButton ID="rb_DriversMedical" runat="server" GroupName="MedicalOptions" Text="Drivers Medical" CssClass="radio-label" AutoPostBack="true" OnCheckedChanged="rb_CheckedChanged" /><br />
                                                        </div>

                                                        <div class="col-md-3" style="max-width: none;">
                                                            <asp:RadioButton ID="rb_OMPConsRep" runat="server" GroupName="MedicalOptions" Text="OMP Cons & Rep" CssClass="radio-label" AutoPostBack="true" OnCheckedChanged="rb_CheckedChanged" /><br />
                                                            <asp:RadioButton ID="rb_OMPWorkPlace" runat="server" GroupName="MedicalOptions" Text="OMP Work Place" CssClass="radio-label" AutoPostBack="true" OnCheckedChanged="rb_CheckedChanged" /><br />
                                                            <asp:RadioButton ID="rb_OHNPWorkPlace" runat="server" GroupName="MedicalOptions" Text="OHNP Work Place" CssClass="radio-label" AutoPostBack="true" OnCheckedChanged="rb_CheckedChanged" /><br />
                                                            <asp:RadioButton ID="rb_LostCertificate" runat="server" GroupName="MedicalOptions" Text="Lost Certificate" CssClass="radio-label" AutoPostBack="true" OnCheckedChanged="rb_CheckedChanged" /><br />
                                                            <asp:RadioButton ID="rb_PhysioFirstAccess" runat="server" GroupName="MedicalOptions" Text="Physio 1st Access" CssClass="radio-label" AutoPostBack="true" OnCheckedChanged="rb_CheckedChanged" /><br />
                                                            <asp:RadioButton ID="rb_PhysioFollowUp" runat="server" GroupName="MedicalOptions" Text="Physio Follow-up" CssClass="radio-label" AutoPostBack="true" OnCheckedChanged="rb_CheckedChanged" /><br />
                                                        </div>

                                                        <div class="col-md-4" style="max-width: none;">
                                                            <asp:RadioButton ID="rb_OHNPFollowUp" runat="server" GroupName="MedicalOptions" Text="OHNP Follow-Up" CssClass="radio-label" AutoPostBack="true" OnCheckedChanged="rb_CheckedChanged" /><br />
                                                            <asp:RadioButton ID="rb_IODOmpAccess" runat="server" GroupName="MedicalOptions" Text="IOD OMP Access" CssClass="radio-label" AutoPostBack="true" OnCheckedChanged="rb_CheckedChanged" /><br />
                                                            <asp:RadioButton ID="rb_IODOHNPFirstAccess" runat="server" GroupName="MedicalOptions" Text="IOD OHNP 1st Access" CssClass="radio-label" AutoPostBack="true" OnCheckedChanged="rb_CheckedChanged" /><br />
                                                            <asp:RadioButton ID="rb_IODOHNPFollowUp" runat="server" GroupName="MedicalOptions" Text="IOD OHNP Follow-Up" CssClass="radio-label" AutoPostBack="true" OnCheckedChanged="rb_CheckedChanged" /><br />
                                                            <asp:RadioButton ID="rb_AdHoc" runat="server" GroupName="MedicalOptions" Text="Ad-Hoc" CssClass="radio-label" AutoPostBack="true" OnCheckedChanged="rb_CheckedChanged" /><br />
                                                        <!--     <asp:RadioButton ID="rb_ExitMedical" runat="server" GroupName="MedicalOptions" Text="Exit Medical" CssClass="radio-label" AutoPostBack="true" OnCheckedChanged="rb_CheckedChanged" /><br /> -->
                                                        </div>
                                                    </div>
                                                </asp:Panel>

                                                <!-- Additional Tests -->
                                                <div id="ExamTypeCheckboxesOuter" class="row mt-1" runat="server" style="display: none;">
                                                    <div class="bordered-container">
                                                        <div class="bordered-text">Additional Tests</div>
                                                        <br />
                                                        <div id="ExamTypeCheckboxes" class="row mt-1">
                                                            <div class="col-md-4" style="max-width: none;">
                                                                <asp:CheckBox ID="cbx_FE_LungFunc" runat="server" Text=" Lung Function" CssClass="small-checkbox" /><br />
                                                                <asp:CheckBox ID="cbx_FE_Visionkey" runat="server" Text=" Vision keystone" CssClass="small-checkbox" /><br />
                                                                <asp:CheckBox ID="cbx_FE_BaseH" runat="server" Text=" Base Hearing" CssClass="small-checkbox" /><br />
                                                                <asp:CheckBox ID="cbx_FE_ScreenH" runat="server" Text=" Screen Hearing" CssClass="small-checkbox" /><br />
                                                                <asp:CheckBox ID="cbx_FE_PregnancyT" runat="server" Text=" Pregnancy Test" CssClass="small-checkbox" /><br />
                                                            </div>
                                                            <div class="col-md-4" style="max-width: none;">
                                                                <asp:CheckBox ID="cbx_FE_BloodGl" runat="server" Text=" Blood Glucose" CssClass="small-checkbox" /><br />
                                                                <asp:CheckBox ID="cbx_FE_BloodP" runat="server" Text=" Blood Pressure" CssClass="small-checkbox" /><br />
                                                                <asp:CheckBox ID="cbx_FE_RestingECG" runat="server" Text=" Resting ECG" CssClass="small-checkbox" /><br />
                                                                <asp:CheckBox ID="cbx_FE_CollectB" runat="server" Text=" Collect Blood" CssClass="small-checkbox" /><br />
                                                                <asp:CheckBox ID="cbx_FE_BmiAsses" runat="server" Text=" BMI Assessment" CssClass="small-checkbox" /><br />
                                                            </div>
                                                            <div class="col-md-4" style="max-width: none;">
                                                                <asp:CheckBox ID="cbx_FE_DrugS" runat="server" Text=" Drug Screen" CssClass="small-checkbox" /><br />
                                                                <asp:CheckBox ID="cbx_FE_UrineT" runat="server" Text=" Urine Test" CssClass="small-checkbox" /><br />
                                                                <asp:CheckBox ID="cbx_FE_ChestXray" runat="server" Text=" Chest X-Ray" CssClass="small-checkbox" /><br />
                                                                <asp:CheckBox ID="cbx_FE_IodXray" runat="server" Text=" IOD X-Ray" CssClass="small-checkbox" /><br />
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>

                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>



                                <!-- Tabs (Medical Examination) -->
                                <div id="examTab2" class="tab-pane">
                                    <div class="form-section me-3" style="flex: 2;">
                                        <div class="row mt-1">
                                            <div class="col-md-8" style="max-width: none;">
                                                <div class="bordered-container">
                                                    <div class="bordered-text">Vision</div>
                                                    <div class="content">
                                                        <!-- Vision Section -->
                                                        <div class="row mt-1">

                                                            <div class="col-md-2" style="max-width: none;">
                                                                <label for="cbx_FE_glasses">
                                                                    Glasses
                                                                    <asp:CheckBox ID="cbx_FE_glasses" runat="server" />
                                                                </label>
                                                            </div>
                                                            <br />
                                                            <div class="col-md-2" style="max-width: none;">
                                                                <label for="t_FE_vision_left">Left:</label>
                                                                <asp:TextBox ID="t_FE_vision_left" runat="server" Style="width: 40px;"></asp:TextBox>

                                                            </div>
                                                            <br />
                                                            <div class="col-md-2" style="max-width: none;">
                                                                <label for="t_FE_vision_right">Right:</label>
                                                                <asp:TextBox ID="t_FE_vision_right" runat="server" Style="width: 40px;"></asp:TextBox>
                                                            </div>
                                                            <br />
                                                            <div class="col-md-4" style="max-width: none;">
                                                                <label for="t_FE_depth">Depth:</label>
                                                                <asp:TextBox ID="t_FE_depth" runat="server" Style="width: 60px;"></asp:TextBox>
                                                            </div>

                                                        </div>
                                                        <div class="row mt-1">


                                                            <div class="col-md-2" style="max-width: none;">
                                                                <label for="cbx_FE_colour">
                                                                    Colour
                                                                    <asp:CheckBox ID="cbx_FE_colour" runat="server" />
                                                                </label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-md-4" style="max-width: none;">
                                                <div class="bordered-container">
                                                    <div class="bordered-text">Spirometry</div>
                                                    <div class="content">
                                                        <!-- Spirometry Section -->
                                                        <div class="row mt-1">
                                                            <div class="col-md-12" style="max-width: none;">
                                                                <label for="t_FE_spirometry">FEV1% FVC:</label>
                                                                <asp:TextBox ID="t_FE_spirometry" runat="server" Style="width: 140px;"></asp:TextBox>
                                                            </div>

                                                        </div>
                                                        <div class="row mt-1">
                                                            <div class="col-md-6" style="max-width: none;">
                                                                <asp:DropDownList ID="Slt_FE_spirometry_note" runat="server" Style="width: 160px;">
                                                                    <asp:ListItem Text="Not Done" Value="Not Done"></asp:ListItem>
                                                                    <asp:ListItem Text="Done" Value="Done"></asp:ListItem>
                                                                </asp:DropDownList>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row mt-1">
                                        <div class="col-md-6" style="max-width: none;">
                                            <div class="bordered-container">
                                                <div class="bordered-text">Audio</div>
                                                <div class="content">
                                                    <!-- Audio Section -->
                                                    <div class="col-md-12 mt-2">
                                                        <label for="slt_FE_BaseLine">Audio Type:</label>


                                                        <asp:DropDownList ID="slt_FE_BaseLine" runat="server" Style="width: 100px;">
                                                            <asp:ListItem Text="BaseLine" Value="BaseLine"></asp:ListItem>
                                                            <asp:ListItem Text="Periodic" Value="Periodic"></asp:ListItem>
                                                            <asp:ListItem Text="Exit" Value="Exit"></asp:ListItem>
                                                            <asp:ListItem Text="Follow-Up" Value="Follow-Up"></asp:ListItem>
                                                        </asp:DropDownList>


                                                        <label for="t_FE_Phl">PHL</label>
                                                        <asp:TextBox ID="t_FE_Phl" runat="server" Style="width: 60px;"></asp:TextBox>
                                                        <label for="t_FE_Shift">Shift</label>
                                                        <asp:TextBox ID="t_FE_Shift" runat="server" Style="width: 60px;"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-md-6" style="max-width: none;">
                                            <div class="bordered-container">
                                                <div class="bordered-text">X-Ray</div>
                                                <div class="content">
                                                    <!-- X-ray Section -->
                                                    <div class="col-md-12 mt-2">
                                                        <asp:TextBox ID="t_FE_xray" runat="server" Style="width: 100%;"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row mt-1">
                                        <div class="col-md-12" style="max-width: none;">
                                            <div class="bordered-container">
                                                <div class="bordered-text">Urine</div>
                                                <div class="content">
                                                    <!-- Urine Section -->
                                                    <div class="row mt-1">
                                                        <div class="col-md-2" style="max-width: none;">
                                                            <label for="t_FE_Glucose">Glucose:</label>
                                                            <asp:TextBox ID="t_FE_Glucose" runat="server" Style="width: 80px;"></asp:TextBox>
                                                        </div>
                                                        <br />

                                                        <div class="col-md-2" style="max-width: none;">
                                                            <label for="t_FE_Protein">Protein:</label>
                                                            <asp:TextBox ID="t_FE_Protein" runat="server" Style="width: 80px;"></asp:TextBox>
                                                        </div>
                                                        <br />

                                                        <div class="col-md-2" style="max-width: none;">
                                                            <label for="t_FE_Other">Other:</label>
                                                            <asp:TextBox ID="t_FE_Other" runat="server" Style="width: 60px;"></asp:TextBox>
                                                        </div>
                                                        <br />

                                                        <div class="col-md-2" style="max-width: none;">
                                                            <label for="cbx_FE_NIL">
                                                                NIL:
                                                                <asp:CheckBox ID="cbx_FE_NIL" runat="server" Style="width: 60px;" />
                                                            </label>
                                                        </div>
                                                    </div>

                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-md-12" style="max-width: none;">
                                            <div class="bordered-container">
                                                <div class="bordered-text">General</div>
                                                <div class="content">
                                                    <!-- General Section -->
                                                    <div class="row mt-1">
                                                        <div class="col-md-3" style="max-width: none;">
                                                            <label for="t_FE_Weight">Weight:</label>
                                                            <asp:TextBox ID="t_FE_Weight" runat="server" Style="width: 60px;" ClientIDMode="Static" onchange="calculateBMI()" onkeypress="suppressEnter(event)"></asp:TextBox>
                                                            <span>kg</span>
                                                        </div>
                                                        <br />

                                                        <div class="col-md-3" style="max-width: none;">
                                                            <label for="t_FE_Height">Height:</label>
                                                            <asp:TextBox ID="t_FE_Height" runat="server" Style="width: 60px;" ClientIDMode="Static" onchange="calculateBMI()" onkeypress="suppressEnter(event)"></asp:TextBox>
                                                            <span>cm</span>
                                                        </div>
                                                        <br />

                                                        <div class="col-md-3" style="max-width: none;">
                                                            <label for="t_FE_BloodPressure">Blood Pressure:</label>
                                                            <asp:TextBox ID="t_FE_BloodPressure" runat="server" Style="width: 80px;"></asp:TextBox>
                                                        </div>
                                                        <br />

                                                        <div class="col-md-3" style="max-width: none;">
                                                            <label for="t_FE_BG">Blood Glucose (BG):</label>
                                                            <asp:TextBox ID="t_FE_BG" runat="server" Style="width: 60px;"></asp:TextBox>
                                                        </div>
                                                        <br />

                                                        <div class="col-md-3" style="max-width: none;">
                                                            <label for="t_FE_Pulse">Pulse:</label>
                                                            <asp:TextBox ID="t_FE_Pulse" runat="server" Style="width: 60px;"></asp:TextBox>
                                                        </div>
                                                        <br />

                                                        <div class="col-md-3" style="max-width: none;">
                                                            <label for="t_FE_BMI">BMI:</label>
                                                            <asp:TextBox ID="t_FE_BMI" runat="server" Placeholder="BMI" Style="width: 60px;" Enabled="False" ClientIDMode="Static"></asp:TextBox>
                                                        </div>
                                                        <br />
                                                    </div>

                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row mt-1">
                                        <div class="col-md-12" style="max-width: none;">
                                            <div class="bordered-container">
                                                <div class="content">
                                                    <!-- Other Section -->
                                                    <div class="col-md-12" style="max-width: none;">
                                                        <div class="field-container">
                                                            <label for="t_FE_Heart" class="field-label">Heart:</label>
                                                            <asp:TextBox ID="t_FE_Heart" runat="server" CssClass="form-control" Style="width: 100%; max-width: 100%;"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-12" style="max-width: none;">
                                                        <div class="field-container">
                                                            <label for="t_FE_Lungs" class="field-label">Lungs:</label>
                                                            <asp:TextBox ID="t_FE_Lungs" runat="server" CssClass="form-control" Style="width: 100%; max-width: 100%;"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-12" style="max-width: none;">
                                                        <div class="field-container">
                                                            <label for="t_FE_Abdomen" class="field-label">Abdomen:</label>
                                                            <asp:TextBox ID="t_FE_Abdomen" runat="server" CssClass="form-control" Style="width: 100%; max-width: 100%;"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-12" style="max-width: none;">
                                                        <div class="field-container">
                                                            <label for="t_FE_Extremities" class="field-label">Extremities:</label>
                                                            <asp:TextBox ID="t_FE_Extremities" runat="server" CssClass="form-control" Style="width: 100%; max-width: 100%;"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row mt-1">
                                        <div class="col-md-12" style="max-width: none;">
                                            <div class="content">
                                                <!-- Comment Section -->
                                                <div class="col-md-2" style="max-width: none;">
                                                    <div class="field-container">
                                                        <label for="t_FE_Refered" class="field-label">Referred To:</label>
                                                        <asp:TextBox ID="t_FE_Refered" runat="server" CssClass="form-control" Style="width: 20%; max-width: 100%;"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-12" style="max-width: none;">
                                                    <div class="field-container">
                                                        <label for="ta_FE_OhnpComment" class="field-label">OHNP Comments:</label>
                                                        <asp:TextBox ID="ta_FE_OhnpComment" runat="server" CssClass="form-control additional-tests" TextMode="MultiLine" Style="width: 90%; max-width: 90%;"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-12" style="max-width: none;">
                                                    <div class="field-container">
                                                        <label for="ta_FE_FollowUpResults" class="field-label">Follow-Up Results and Medication:</label>
                                                        <asp:TextBox ID="ta_FE_FollowUpResults" runat="server" CssClass="form-control additional-tests" TextMode="MultiLine" Style="width: 90%; max-width: 90%;"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <!-- Tabs (Fitness Certificate) -->
                            <div id="examTab3" class="tab-pane">
                                <div class="row mt-1">
                                    <div class="col-md-12" style="max-width: none;">
                                        <div class="content">
                                            <!-- Comment Section -->
                                            <div class="col-md-8" style="max-width: none;">
                                                <div class="field-container">
                                                    <label for="f_FE_JobDes" class="field-label">Job Description:</label>
                                                    <asp:TextBox ID="f_FE_JobDes" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 100%;"></asp:TextBox>
                                                    <asp:Label ID="lbl_FE_BusinessUnit" runat="server" Text="" CssClass="field-label"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="col-md-12" style="max-width: none;">
                                                <div class="field-container">

                                                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                                        <ContentTemplate>
                                                            <asp:DropDownList
                                                                ID="slt_FE_PlantArea"
                                                                runat="server"
                                                                CssClass="form-select mb-2"
                                                                OnSelectedIndexChanged="slt_FE_PlantArea_SelectedIndexChanged"
                                                                AutoPostBack="true" AppendDataBoundItems="true">
                                                                <asp:ListItem Text="Select Section" Value=""></asp:ListItem>

                                                            </asp:DropDownList>
                                                            <br />
                                                            <asp:Label
                                                                runat="server"
                                                                Text="Exposure:"
                                                                CssClass="field-label">
                                                            </asp:Label>
                                                            <asp:Label
                                                                ID="lbl_FE_Exposure"
                                                                runat="server"
                                                                Text=""
                                                                CssClass="field-label">
                                                            </asp:Label>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <div class="col-md-12" style="max-width: none;">
                                        <div class="bordered-container">
                                            <div class="bordered-text">Fitness for duty recommendation</div>
                                            <div class="content">
                                                <!-- Fitness for duty Section -->
                                                <br />
                                                <div class="col-md-8" style="max-width: none;">
                                                    <asp:RadioButton ID="rb_Fitness_Fit" runat="server" GroupName="FitnessRecommendation" Text="Fit for duty as per job description / access granted" CssClass="radio-label" OnClick="toggleFollowUpDiv()" />
                                                    <asp:RadioButton ID="rb_Fitness_Exclusions" runat="server" GroupName="FitnessRecommendation" Text="Fit for duty subjected to specific exclusions" CssClass="radio-label" OnClick="toggleFollowUpDiv()" />
                                                    <asp:RadioButton ID="rb_Fitness_FollowUp" runat="server" GroupName="FitnessRecommendation" Text="Fit with follow-up / access denied after date as mentioned" CssClass="radio-label" OnClick="toggleFollowUpDiv()" />
                                                    <div id="Fittness_FollowUp" runat="server" class="col-md-8" style="max-width: none; display: none">

                                                        <label for="Td_FE_FollowUp" class="form-label-sm">Follow Up Date:</label>
                                                        <asp:TextBox ID="Td_FE_FollowUp" runat="server" CssClass="form-control" TextMode="Date" Style="width: 100%; max-width: 500px;"></asp:TextBox>

                                                    </div>
                                                    <asp:RadioButton ID="rb_Fitness_Unfit" runat="server" GroupName="FitnessRecommendation" Text="UNFIT / Access Denied" CssClass="radio-label" OnClick="toggleFollowUpDiv()" />
                                                    <div id="Fitness_Unfit" runat="server" class="col-md-8" style="max-width: none; display: none">

                                                        <label for="Td_FE_Unfit" class="form-label-sm">Follow Up Date:</label>
                                                        <asp:TextBox ID="Td_FE_Unfit" runat="server" CssClass="form-control" TextMode="Date" Style="width: 100%; max-width: 500px;"></asp:TextBox>

                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="bordered-container">
                                    <div class="bordered-text">Exclusions</div>
                                    <br />
                                    <div class="row mt-1">
                                        <div class="col-md-4" style="max-width: none;">
                                            <asp:CheckBox ID="cbx_FE_None" runat="server" Text="NONE" Checked="true" /><br />
                                            <asp:CheckBox ID="cbx_FE_Noise" runat="server" Text="Noise" /><br />
                                            <asp:CheckBox ID="cbx_FE_Height" runat="server" Text="Heights" /><br />
                                        </div>
                                        <div class="col-md-3" style="max-width: none;">
                                            <asp:CheckBox ID="cbx_FE_Respiratory" runat="server" Text="Respiratory risk zone" /><br />
                                            <asp:CheckBox ID="cbx_FE_Driving" runat="server" Text="Driving" /><br />
                                            <asp:CheckBox ID="cbx_FE_ConfinedSpace" runat="server" Text="Confined Spaces" /><br />
                                            <asp:CheckBox ID="cbx_FE_Not_Heat" runat="server" Text="Not to work in heat" /><br />
                                        </div>
                                        <div class="col-md-5" style="max-width: none;">
                                            <asp:CheckBox ID="cbx_FE_NotOperateMoving" runat="server" Text="Not to work near or operate moving machinery" /><br />
                                            <asp:CheckBox ID="cbx_FE_NotOperateLifting" runat="server" Text="Not to operate lifting Equipment" /><br />
                                            <asp:CheckBox ID="cbx_FE_NotWearSafetyHarness" runat="server" Text="Not to wear a safety harness" /><br />
                                        </div>
                                    </div>
                                </div>
                                <br />
                                <div class="bordered-container">
                                    <div class="bordered-text">Medical Examination: Test Conducted</div>
                                    <br />
                                    <div class="row mt-1">
                                        <div class="col-md-3" style="max-width: none;">
                                            <asp:CheckBox ID="cbx_FE_PhysicalExam" runat="server" Text="Physical Examination" /><br />
                                            <asp:CheckBox ID="cbx_FE_Audiogram" runat="server" Text="Audiogram" /><br />
                                        </div>
                                        <div class="col-md-3" style="max-width: none;">
                                            <asp:CheckBox ID="cbx_FE_Vision" runat="server" Text="Vision" /><br />
                                            <asp:CheckBox ID="cbx_FE_Xray" runat="server" Text="Chest X-Ray" /><br />
                                        </div>
                                        <div class="col-md-3" style="max-width: none;">
                                            <asp:CheckBox ID="cbx_FE_VitalSigns" runat="server" Text="Vital Signs" /><br />
                                            <asp:CheckBox ID="cbx_FE_LungFunction" runat="server" Text="Lung Function" /><br />
                                        </div>
                                        <div class="col-md-3" style="max-width: none;">
                                            <asp:CheckBox ID="cbx_FE_Urine" runat="server" Text="Urine" /><br />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-12" style="max-width: none;">
                                    <div class="field-container">
                                        <label for="t_FE_Comment" class="field-label">Comment/Referral:</label>
                                        <asp:TextBox ID="t_FE_Comment" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                </div>
                                <asp:Label ID="lblMessage1" runat="server" ForeColor="Red" CssClass="d-block mb-3" />
                                <div class="button-container">
                                    <asp:Button ID="btn_SaveFittness" runat="server" Text="Save" CssClass="btn-Service-sm" OnClick="btn_SaveFittness_Click" />
                                    <asp:Button ID="btn_PrintReferral" runat="server" Text="Print Referral Form" CssClass="btn-Service-sm" OnClick="PrintReferral_Click" />
                                    <asp:Button ID="btn_PrintMedicalExit" runat="server" Text="Print Fitness Certificate" CssClass="btn-Service-sm" OnClick="PrintFitness_Click" />
                                </div>
                            </div>
                        </div>
                    </div>

                </div>

                <!-- Return to Work Service -->
                <div id="RTWServices" class="container-fluid" style="display: none">
                    <h2 class="text-left">Return To Work</h2>
                    <hr>
                    <div class="form-section me-3" style="flex: 1;">
                        <div class="row mt-1">
                            <div class="col-md-4">
                                <label class="form-label">Date of Return:</label>
                                <asp:TextBox ID="dDateOfReturn" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                            </div>
                            <div class="col-md-4">
                                <label class="form-label">Sick leave started:</label>
                                <asp:TextBox ID="dSickLeaveStart" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                            </div>
                            <div class="col-md-4">
                                <label class="form-label">Sick leave Ended:</label>
                                <asp:TextBox ID="dSickLeaveEnd" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                        <div class="bordered-container">
                            <div class="bordered-text">Conditions</div>
                            <br />
                            <div class="row mt-1">
                                <div class="col-md-3" style="max-width: none;">
                                    <asp:CheckBox ID="cbxMedical" runat="server" Text="Medical" /><br />
                                    <asp:CheckBox ID="cbxOrthopedic" runat="server" Text="Orthopedic" /><br />
                                </div>
                                <div class="col-md-3" style="max-width: none;">
                                    <asp:CheckBox ID="cbxGynecology" runat="server" Text="Gynecology" /><br />
                                    <asp:CheckBox ID="cbxPsychological" runat="server" Text="Psychological" /><br />
                                </div>
                                <div class="col-md-3" style="max-width: none;">
                                    <asp:CheckBox ID="cbxSurgical" runat="server" Text="Surgical" /><br />
                                    <div class="field-container">
                                        <label for="txtOtherCondition" class="field-label">Other:</label>
                                        <asp:TextBox ID="txtOtherCondition" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <br />


                        <asp:ScriptManagerProxy ID="ScriptManagerProxy5" runat="server" />
                        <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                            <ContentTemplate>
                                <div class="row mt-1">
                                    <div class="col-md-3" style="max-width: none;">



                                        <asp:CheckBox ID="cbxNoRestrictions" runat="server" AutoPostBack="True" OnCheckedChanged="cbxNoRestrictions_CheckedChanged" Text=" No Restrictions" /><br />
                                        <label class="form-label">Date of Commencement:</label>
                                        <asp:TextBox ID="Commencement" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>

                                    </div>

                                </div>

                                <br />
                                <div id="divRestrictions" runat="server">
                                    <hr />
                                    <div class="row mt-1">
                                        <div class="col-md-4">
                                            <label class="form-label">Restrictions Start Date:</label>
                                            <asp:TextBox ID="dRestrictionsStart" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                                        </div>
                                        <div class="col-md-4">
                                            <label class="form-label">Restrictions End Date:</label>
                                            <asp:TextBox ID="dRestrictionsEnd" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                                        </div>
                                        <div class="col-md-4">
                                            <label class="form-label">Follow-up date:</label>
                                            <asp:TextBox ID="dFollowUpDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="bordered-container">
                                        <div class="bordered-text">Restrictions</div>
                                        <br />
                                        <div class="row mt-1">
                                            <div class="col-md-12" style="max-width: none;">
                                                <asp:CheckBox ID="cbxNoDrive" runat="server" Text="Not to drive on premises" /><br />
                                                <asp:CheckBox ID="cbxNoDust" runat="server" Text="Not to work in dusty environment" /><br />
                                                <asp:CheckBox ID="cbxNoHeat" runat="server" Text="Not to work in extreme heat" /><br />
                                                <asp:CheckBox ID="cbxLimitedBending" runat="server" Text="Limited bending/squatting" /><br />
                                                <asp:CheckBox ID="cbxLimitedWalking" runat="server" Text="Limited walking" /><br />
                                                <asp:CheckBox ID="cbxLimitedStairClimbing" runat="server" Text="Limited stair climbing" /><br />
                                                <asp:CheckBox ID="cbxNoUnbarricadedMachinery" runat="server" Text="Not to work near un-barricaded moving machinery" /><br />
                                                <asp:CheckBox ID="cbxNoOperateMachinery" runat="server" Text="Not to operate moving machinery" /><br />
                                                <asp:CheckBox ID="cbxNoGasses" runat="server" Text="Not to be exposed to gasses & chemicals" /><br />
                                                <asp:CheckBox ID="cbxNoStrenuousWork" runat="server" Text="Not to do strenuous physical work" /><br />
                                                <asp:CheckBox ID="cbxNoOpenFlames" runat="server" Text="Not to work near open flames and fires." /><br />
                                                <asp:CheckBox ID="cbxNoLadders" runat="server" Text="Not to climb ladders" /><br />
                                                <asp:CheckBox ID="cbxNoHeavyObjects" runat="server" Text="Not to lift or push heavy objects" /><br />
                                            </div>
                                        </div>
                                    </div>
                                </div>


                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="cbxNoRestrictions" EventName="CheckedChanged" />
                            </Triggers>
                        </asp:UpdatePanel>
                        <div class="button-container">
                            <asp:Button ID="btnSaveRTW" runat="server" Text="Save" CssClass="btn-Service-sm" OnClick="btnSaveRTW_Click" />

                            <asp:Button ID="btnPrintForm" runat="server" Text="Print Form" CssClass="btn-Service-sm" OnClick="btnPrintForm_Click" />
                            <asp:Button ID="Button1" runat="server" Text="Print Referral Form" CssClass="btn-Service-sm" OnClick="PrintReferral_Click" />
                        </div>
                        <asp:Label ID="Label2" runat="server" ForeColor="Red" CssClass="d-block mb-3" />
                    </div>
                </div>


                <!-- Occupational Diseases -->
                <div id="ODServices" class="container-fluid" style="display: none">
                    <h2 class="text-left">Occupational Diseases</h2>
                    <hr>
                    <div class="form-section me-3" style="flex: 1;">
                        <div class="row mt-1">
                            <div class="col-md-4">
                                <label class="form-label">Date Reported:</label>
                                <asp:TextBox ID="dDateReported" runat="server" CssClass="form-control" TextMode="Date" Style="width: 60%; max-width: 100%;"></asp:TextBox>
                            </div>
                            <div class="col-md-8">
                                <label class="form-label">Disease:</label>
                                <asp:TextBox ID="txtDisease" runat="server" CssClass="form-control" Style="width: 80%; max-width: 100%;"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                        <div class="bordered-container">
                            <div class="bordered-text">Disease Type</div>
                            <br />
                            <div class="row mt-1">
                                <div class="col-md-3" style="max-width: none;">
                                    <asp:CheckBox ID="cbxNIHL" runat="server" Text="NIHL" /><br />
                                </div>
                                <div class="col-md-3" style="max-width: none;">
                                    <asp:CheckBox ID="cbxLungs" runat="server" Text="Lungs" /><br />
                                </div>
                                <div class="col-md-3" style="max-width: none;">
                                    <asp:CheckBox ID="cbxSkinCancer" runat="server" Text="Skin Cancer" /><br />
                                </div>
                                <div class="col-md-3" style="max-width: none;">
                                    <asp:CheckBox ID="cbxCancer" runat="server" Text="Cancer" /><br />
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="row mt-1">
                            <div class="col-md-12">
                                <label class="form-label">RMA claim number:</label>
                                <asp:TextBox ID="txtRMAClaimNumber" runat="server" CssClass="form-control" Style="width: 40%; max-width: 100%;"></asp:TextBox>
                            </div>
                        </div>
                        <div class="button-container">
                            <asp:Button ID="btnSaveOccuptional" runat="server" Text="Save" CssClass="btn-Service-sm" OnClick="btnSaveOccuptional_Click" />

                        </div>
                        <asp:Label ID="Label3" runat="server" ForeColor="Red" CssClass="d-block mb-3" />
                    </div>
                </div>

                <!--new feature -->
                <!--Injury on Duty -->
                <div id="InjuryOD" class="container-fluid" style="display: none">
                    <h2 class="text-left">Injury on Duty</h2>
                    <hr>
                    <div class="form-section me-3" style="flex: 1;">
                        <div id="InjuryId" class="bordered-container">
                            <div class="row mt-1">
                                <div class="col-md-4">
                                    <label class="form-label">Date of injury reported:</label>
                                    <asp:TextBox ID="DateInjuryrep" runat="server" CssClass="form-control" TextMode="Date" Style="width: 60%; max-width: 100%;"></asp:TextBox>
                                </div>
                                <div class="col-md-8">
                                    <label class="form-label">Injury:</label>
                                    <asp:TextBox ID="Injuryname" runat="server" CssClass="form-control" Style="width: 80%; max-width: 100%;"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <br />
                        <div id="InjuryId1" class="bordered-container">
                            <div class="bordered-text">Cause of Injury:</div>
                            <div class="row mt-1 p-2">
                                <asp:TextBox ID="Injurydesc" runat="server" CssClass="form-control" TextMode="MultiLine" Style="width: 40%; max-width: 100%;"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                        <div class="bordered-container">
                            <div class="row mt-1">
                                <div id=" RMAId" class="col-md-6">
                                    <label class="form-label">RMA claim number:</label>
                                    <asp:TextBox ID="RMAclaim" runat="server" CssClass="form-control" Style="width: 40%; max-width: 100%;"></asp:TextBox>
                                </div>
                                <div id=" RMADateId" class="col-md-6">
                                    <label class="form-label">Date reported to RMA</label>
                                    <asp:TextBox ID="RMADate" runat="server" CssClass="form-control" TextMode="Date" Style="width: 40%; max-width: 100%;"></asp:TextBox>
                                </div>
                            </div>

                            <div class="row mt-4">
                                <div id=" finalisedId" class="col-md-4">
                                    <label class="form-label">Finalised Date:</label>
                                    <asp:TextBox ID="Datefinalised" runat="server" CssClass="form-control" TextMode="Date" Style="width: 60%; max-width: 100%;"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="button-container">
                            <asp:Button ID="btnsaveInjury" runat="server" Text="Save" CssClass="btn-Service-sm" OnClick="btnsaveInjury_Click" />
                            <asp:Button ID="btnupdateInjury" runat="server" Text="Update" CssClass="btn-Service-sm" OnClick="btnupdateInjury_Click" />

                        </div>
                        <asp:Label ID="Label4" runat="server" ForeColor="Red" CssClass="d-block mb-3" />
                    </div>
                </div>

                <!--Medical Exit -->
                <div id="MedicalExit" class="container-fluid" style="display: none">
                    <h2 class="text-left">Medical Exit</h2>
                    <hr>
                    <div class="form-section me-3" style="flex: 1;">
                        <div class="bordered-container">
                            <!--Dates -->
                            <div class="bordered-text">Dates:</div>
                            <div class="row mt-1">
                                <div class="col-md-6">
                                    <label class="form-label">Date of initial examination:</label>
                                    <asp:TextBox ID="DoIexam" runat="server" CssClass="form-control" TextMode="Date" Style="width: 60%; max-width: 100%;"></asp:TextBox>
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label">Date of last examination:</label>
                                    <asp:TextBox ID="DoLexam" runat="server" CssClass="form-control" TextMode="Date" Style="width: 60%; max-width: 100%;"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <br />
                        <br />

                        <div class="bordered-container">
                            <!--labour history -->
                            <div class="bordered-text">Labour history and significant hazards:</div>
                            <table class="table table-bordered text-center align-middle mt-2">

                                <thead>
                                    <tr>
                                        <th scope="col">Occupation</th>
                                        <th scope="col">From</th>
                                        <th scope="col">To</th>
                                        <th scope="col">Shifts</th>
                                        <th scope="col">Dust</th>
                                        <th scope="col">Noise</th>
                                        <th scope="col">Heat</th>
                                        <th scope="col">Radiation</th>
                                        <th scope="col">Other</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr>
                                        <td>
                                            <asp:TextBox ID="Occup" runat="server" CssClass="form-control" Style="width: 90%; max-width: 100%;"></asp:TextBox></td>
                                        <td>
                                            <asp:TextBox ID="Datefrom" runat="server" CssClass="form-control" TextMode="Date" Style="width: 90%; max-width: 100%;"></asp:TextBox></td>
                                        <td>
                                            <asp:TextBox ID="DateTo" runat="server" CssClass="form-control" TextMode="Date" Style="width: 90%; max-width: 100%;"></asp:TextBox></td>
                                        <td>
                                            <asp:CheckBox ID="CheckBox1" runat="server" Text="" Checked="false" /><br />
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="CheckBox2" runat="server" Text="" Checked="false" /><br />
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="CheckBox3" runat="server" Text="" Checked="false" /><br />
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="CheckBox4" runat="server" Text="" Checked="false" /><br />
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="CheckBox5" runat="server" Text="" Checked="false" /><br />
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chkOther" runat="server" ClientIDMode="Static" onclick="toggleOtherTextbox()" />
                                            <asp:TextBox ID="txtOther" runat="server" CssClass="form-control mt-1" ClientIDMode="Static" Style="display: none;" placeholder="Please specify"></asp:TextBox>
                                        </td>


                                    </tr>
                                </tbody>
                            </table>
                        </div>
                        <br />

                        <div class="bordered-container">
                            <!--Exit summary -->
                            <div class="bordered-text">Exit Summary:</div>
                            <div class="row mt-1">
                                <div class="col-md-6">
                                    <label class="form-label">Chest X-Ray:</label>
                                    <asp:DropDownList ID="DropDownchestxray" runat="server" CssClass="form-select mb-2" AppendDataBoundItems="True" onchange="handleChestXrayChange(this)">
                                        <asp:ListItem Text="Not Done" Value="Not Done" />
                                        <asp:ListItem Text="Normal" Value="Normal" />
                                        <asp:ListItem Text="Small Opacities" Value="Small Opacities" />
                                        <asp:ListItem Text="Large Opacities" Value="Large Opacities" />
                                        <asp:ListItem Text="Other" Value="Other" />
                                    </asp:DropDownList>
                                    <asp:TextBox ID="TextBox4" runat="server" CssClass="form-control mt-1" ClientIDMode="Static" Style="display: none;"  placeholder="Please specify"></asp:TextBox> 
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label">Lung Function:</label>
                                    <asp:DropDownList ID="DropDownlungfunc" runat="server" CssClass="form-select mb-2" AppendDataBoundItems="True" onchange="handleLungFunc(this)">
                                        <asp:ListItem Text="Not Done" Value="Not Done" />
                                        <asp:ListItem Text="FEC%" Value="FEC%" />
                                        <asp:ListItem Text="FEVI%" Value="FEVI%" />
                                        <asp:ListItem Text="FVC%/FEVI%" Value="FVC%/FEV1%" />
                                    </asp:DropDownList>
                                    <asp:TextBox ID="LUNGVAL" runat="server" CssClass="form-control mt-1" ClientIDMode="Static" Style="display: none;"  placeholder="Please enter value"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <br />


                        <div class="bordered-container ">
                            <!--Audiometry -->
                            <div class="bordered-text">Audiometry:</div>
                            <table class="table table-bordered text-center align-middle mt-2 justify-content-center align-items-center">
                                <thead>
                                    <tr>
                                        <th rowspan="2"></th>
                                        <th colspan="2">Baseline</th>
                                        <th colspan="2">Exit</th>
                                    </tr>
                                    <tr>
                                        <th>Left</th>
                                        <th>Right</th>
                                        <th>Left</th>
                                        <th>Right</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr>
                                        <td>0.5</td>
                                        <td>
                                            <asp:TextBox ID="TextBox10" runat="server" CssClass="form-control mx-auto d-block" Style="width: 80px;"></asp:TextBox></td>
                                        <td>
                                            <asp:TextBox ID="TextBox11" runat="server" CssClass="form-control mx-auto d-block" Style="width: 80px;"></asp:TextBox></td>
                                        <td>
                                            <asp:TextBox ID="TextBox12" runat="server" CssClass="form-control mx-auto d-block" Style="width: 80px;"></asp:TextBox></td>
                                        <td>
                                            <asp:TextBox ID="TextBox14" runat="server" CssClass="form-control mx-auto d-block" Style="width: 80px;"></asp:TextBox></td>
                                    </tr>
                                    <tr>
                                        <td>1</td>
                                        <td>
                                            <asp:TextBox ID="TextBox16" runat="server" CssClass="form-control mx-auto d-block" Style="width: 80px;"></asp:TextBox></td>
                                        <td>
                                            <asp:TextBox ID="TextBox17" runat="server" CssClass="form-control mx-auto d-block" Style="width: 80px;"></asp:TextBox></td>
                                        <td>
                                            <asp:TextBox ID="TextBox18" runat="server" CssClass="form-control mx-auto d-block" Style="width: 80px;"></asp:TextBox></td>
                                        <td>
                                            <asp:TextBox ID="TextBox19" runat="server" CssClass="form-control mx-auto d-block" Style="width: 80px;"></asp:TextBox></td>
                                    </tr>
                                    <tr>
                                        <td>2</td>
                                        <td>
                                            <asp:TextBox ID="TextBox20" runat="server" CssClass="form-control mx-auto d-block" Style="width: 80px;"></asp:TextBox></td>
                                        <td>
                                            <asp:TextBox ID="TextBox21" runat="server" CssClass="form-control mx-auto d-block" Style="width: 80px;"></asp:TextBox></td>
                                        <td>
                                            <asp:TextBox ID="TextBox22" runat="server" CssClass="form-control mx-auto d-block" Style="width: 80px;"></asp:TextBox></td>
                                        <td>
                                            <asp:TextBox ID="TextBox23" runat="server" CssClass="form-control mx-auto d-block" Style="width: 80px;"></asp:TextBox></td>
                                    </tr>
                                    <tr>
                                        <td>3</td>
                                        <td>
                                            <asp:TextBox ID="TextBox24" runat="server" CssClass="form-control mx-auto d-block" Style="width: 80px;"></asp:TextBox></td>
                                        <td>
                                            <asp:TextBox ID="TextBox25" runat="server" CssClass="form-control mx-auto d-block" Style="width: 80px;"></asp:TextBox></td>
                                        <td>
                                            <asp:TextBox ID="TextBox26" runat="server" CssClass="form-control mx-auto d-block" Style="width: 80px;"></asp:TextBox></td>
                                        <td>
                                            <asp:TextBox ID="TextBox27" runat="server" CssClass="form-control mx-auto d-block" Style="width: 80px;"></asp:TextBox></td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                        <br />

                        <div class="bordered-container">
                            <!--Other -->
                            <div class="bordered-text">Other</div>
                            <div class="row mt-2">
                                <div class="col-4">
                                    <label class="form-label">Other Biological monitoring:</label>
                                    <asp:DropDownList ID="DropDownList3" runat="server" CssClass="form-select mb-2" AppendDataBoundItems="True">
                                        <asp:ListItem Text="No" Value="No" />
                                        <asp:ListItem Text="Yes" Value="Yes" />
                                    </asp:DropDownList>
                                </div>

                                <div class="col-md-12 mt-3" style="max-width: none;">
                                    <div class="field-container">
                                        <label for="t_FE_Comment" class="field-label">Comment:</label>
                                        <asp:TextBox ID="Text13" runat="server" CssClass="form-control-sm" TextMode="MultiLine" Style="width: 60%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <br />
                        <div class="bordered-container">
                            <!--additionals -->
                            <div class="bordered-text">Other</div>
                            <div class="row mt-2">
                                <div class="col-4">
                                    <label class="form-label">Occupational diseases/injuries:</label>
                                    <asp:DropDownList ID="DropDownList5" runat="server" CssClass="form-select mb-2" AppendDataBoundItems="True">
                                        <asp:ListItem Text="No" Value="No" />
                                        <asp:ListItem Text="Yes" Value="Yes" />

                                    </asp:DropDownList>
                                </div>

                                <div class="col-md-12 mt-3" style="max-width: none;">
                                    <div class="field-container">
                                        <label for="t_FE_Comment" class="field-label">Detail</label>
                                        <asp:TextBox ID="Textr1" runat="server" CssClass="form-control-sm" TextMode="MultiLine" Style="width: 60%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mt-2">
                                    <div class="col-6">
                                        <label class="form-label">Claim number:</label>
                                        <asp:TextBox ID="claimnum" runat="server" CssClass="form-control" Style="width: 40%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                    <div class="col-6">
                                        <label class="form-label">Compensation</label>
                                        <asp:TextBox ID="compensation" runat="server" CssClass="form-control" Style="width: 60%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col">
                                    <label class="form-label">Nil Due</label>
                                    <asp:TextBox ID="TextBox29" runat="server" CssClass="form-control" Style="width: 20%; max-width: 100%;"></asp:TextBox>
                                </div>

                            </div>
                        </div>
                        <br />
                        <div class="bordered-container">
                            <!--additionals -->
                            <div class="bordered-text">Awaiting decision/being processed</div>
                            <div class="row mt-2">
                                <div class="col-md-12 mt-3" style="max-width: none;">
                                    <div class="field-container">
                                        <label for="t_FE_Comment" class="field-label">Description condition</label>
                                        <asp:TextBox ID="TextBox13" runat="server" CssClass="form-control-sm" TextMode="MultiLine" Style="width: 60%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mt-2">
                                    <div class="col-6">
                                        <label class="form-label">Reference number/date:</label>
                                        <asp:TextBox ID="TextBox15" runat="server" CssClass="form-control" Style="width: 40%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="bordered-container">
                            <!--additionals -->
                            <div class="bordered-text">Recieved compensation for</div>
                            <div class="row mt-2">
                                <div class="col-md-12 mt-3" style="max-width: none;">
                                    <div class="field-container">
                                        <label for="t_FE_Comment" class="field-label">Description condition</label>
                                        <asp:TextBox ID="TextBox28" runat="server" CssClass="form-control-sm" TextMode="MultiLine" Style="width: 60%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mt-2">
                                    <div class="col-6">
                                        <label class="form-label">Reference number/date:</label>
                                        <asp:TextBox ID="TextBox30" runat="server" CssClass="form-control" Style="width: 40%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                    <div class="col-6">
                                        <label class="form-label">Degree or %:</label>
                                        <asp:TextBox ID="TextBox31" runat="server" CssClass="form-control" Style="width: 40%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="button-container mt-4">
                            <asp:Label ID="lblError" runat="server" CssClass="alert alert-danger d-block mt-2" Visible="false" />
                            <asp:Button ID="btnSaveMedExit" runat="server" Text="Save" CssClass="btn-Service-sm" OnClick="btnSaveMedicalExit_Click" />
                            <asp:Button ID="btnPrintMedExit" runat="server" Text="Print" CssClass="btn-Service-sm" OnClick="btnPrintMedExit_Click" />
                        </div>
                    </div>
                    <asp:Label ID="Label5" runat="server" ForeColor="Red" CssClass="d-block mb-3" />
                </div>
                <!--Medical Exit close-->
                <!-- Disability -->
             
                <div id="Disability" class="container-fluid" style="display: none">
                    <h2 class="text-left">Disability & Incapacity</h2>
                    <hr>
                    <div class="form-section me-3" style="flex: 1;">
                        <div class="bordered-container">
                            <div class="row mt-1">
                                <div id="dateregi" class="col-md-4">
                                    <label class="form-label">Date disability was registered:</label>
                                    <asp:TextBox ID="datereg" runat="server" CssClass="form-control" TextMode="Date" Style="width: 60%; max-width: 100%;"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="bordered-container">    
                            <div class="bordered-text">Process Phase:</div>
                            <div class="row mt-1 p-2">
                                <div class="col-md-8" style="max-width: none;">
                                    <asp:RadioButton ID="medicalphase" runat="server" GroupName="Processphase" Text="Medical Phase" CssClass="radio-label" OnClick="toggleFollowUpDiv()" />

                                    <asp:RadioButton ID="Redeployment" runat="server" GroupName="Processphase" Text="Redeployment" CssClass="radio-label" OnClick="toggleFollowUpDiv()" />
                                    <div id="rb_Redeployment" runat="server" class="col-md-8" style="max-width: none; display: none">

                                        <label for="Td_Redeployment" class="form-label-sm">Date of redeployment</label>
                                        <asp:TextBox ID="dateredeploy" runat="server" CssClass="form-control" TextMode="Date" Style="width: 80%; max-width: 500px;"></asp:TextBox>

                                    </div>
                                    <asp:RadioButton ID="MedicalPanelPhase" runat="server" GroupName="Processphase" Text="Medical Panel Phase" CssClass="radio-label" OnClick="toggleFollowUpDiv()" />
                                    <div id="box_MedicalPanelPhase" runat="server" class="col-md-8" style="max-width: none; display: none">

                                    <label for="Td_MedicalPanelPhase" class="form-label-sm">Update Medical panel phase:</label>
                                    <asp:TextBox ID="TextBox6" runat="server" CssClass="form-control"  Style="width: 80%; max-width: 500px;"></asp:TextBox>

                                    </div>
                                    <asp:RadioButton ID="Finalised" runat="server" GroupName="Processphase" Text="Finalised" CssClass="radio-label" OnClick="toggleFollowUpDiv()" />
                                    <div id="rb_Finalised" runat="server" class="col-md-8" style="max-width: none; display: none">

                                        <label for="Td_Finalisedt" class="form-label-sm">Date finalised:</label>
                                        <asp:TextBox ID="datefinal" runat="server" CssClass="form-control" TextMode="Date" Style="width: 80%; max-width: 500px;"></asp:TextBox>

                                    </div>
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="bordered-container">
                            <div class="bordered-text">Comment on case progress</div>
                            <div class="row mt-2">
                                <div class="col">
                                    <label class="form-label"></label>
                                    <asp:TextBox ID="commentcase" runat="server" CssClass="form-control" TextMode="MultiLine" Style="width: 95%; max-width: 100%;"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="bordered-container">
                            <div class="bordered-text">Job restrictions due to disability</div>
                            <div ID="RESTRICTION" class="row mt-2">
                                <div  class="col-md-6">
                                    <br />
                                    <asp:CheckBox ID="CheckBox24" runat="server" Text="" value="Not to drive on premises" Checked="false" />
                                    <label class="">Not to drive on premises</label><br />
                                    <asp:CheckBox ID="CheckBox25" runat="server" Text="" value="Not to work in dusty environment" Checked="false" />
                                    <label class="">Not to work in dusty environment</label><br />
                                    <asp:CheckBox ID="CheckBox26" runat="server" Text="" value="Not to work in extreme heat" Checked="false" />
                                    <label class="">Not to work in extreme heat</label><br />
                                    <asp:CheckBox ID="CheckBox27" runat="server" Text="" value="Limited bending/squatting" Checked="false" />
                                    <label class="">Limited bending/squatting</label><br />
                                    <asp:CheckBox ID="CheckBox28" runat="server" Text="" value="Limited walking" Checked="false" />
                                    <label class="">Limited walking</label><br />
                                    <asp:CheckBox ID="CheckBox36" runat="server" Text="" value="Not to lift or push heavy objects" Checked="false" />
                                    <label class="">Not to lift or push heavy objects</label><br />

                                </div>
                                <div class="col-md-6">
                                    <asp:CheckBox ID="CheckBox29" runat="server" Text="" value="Limited stair climbing" Checked="false" />
                                    <label class="">Limited stair climbing</label><br />
                                    <asp:CheckBox ID="CheckBox30" runat="server" Text="" value="Not to work near un-barricaded moving machiner" Checked="false" />
                                    <label class="">Not to work near un-barricaded moving machinery</label><br />
                                    <asp:CheckBox ID="CheckBox31" runat="server" Text="" value="Not to operate moving machinery" Checked="false" />
                                    <label class="">Not to operate moving machinery</label><br />
                                    <asp:CheckBox ID="CheckBox32" runat="server" Text="" value="Not to be exposed to gasses & chemicals" Checked="false" />
                                    <label class="">Not to be exposed to gasses & chemicals</label><br />
                                    <asp:CheckBox ID="CheckBox33" runat="server" Text="" value="Not to do strenuous physical work" Checked="false" />
                                    <label class="">Not to do strenuous physical work</label><br />
                                    <asp:CheckBox ID="CheckBox34" runat="server" Text="" value="Not to work near open flames and fires" Checked="false" />
                                    <label class="">Not to work near open flames and fires</label><br />
                                    <asp:CheckBox ID="CheckBox35" runat="server" Text="" value="Not to climb ladders" Checked="false" />
                                    <label class="">Not to climb ladders</label><br />

                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="bordered-container">
                            <div id="numberofdays" class="row mt-1">
                                <div class="col">
                                    <label class="form-label">Number of days absent from site due to disability:</label>
                                    <asp:TextBox ID="TextBox5" runat="server" CssClass="form-control" Style="width: 40%; max-width: 100%;"></asp:TextBox>
                                </div>
                            </div>
                            <div id="numberofday" class="row mt-1">
                                <div class="col">
                                    <label class="form-label">Number of days in alternative position due to disability:</label>
                                    <asp:TextBox ID="TextBox7" runat="server" CssClass="form-control" Style="width: 40%; max-width: 100%;"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="bordered-container">
                            <div class="bordered-text">Description of case outcome</div>
                            <div class="row mt-1 p-2">
                                <div class="col">

                                    <asp:TextBox ID="TextBox8" runat="server" CssClass="form-control" TextMode="MultiLine" Style="width: 95%; max-width: 100%;"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <br />
                        <asp:UpdatePanel ID="UpdatePanelDisability" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                        <div class="button-container">
                            <asp:Button ID="btnsaveDisability" runat="server" Text="Save" CssClass="btn-Service-sm" OnClick="btnsaveDisability_Click" />
                            <asp:Button ID="btnShowAuditTrail" runat="server" Text="Update" CssClass="btn-Service-sm" OnClick="btnShowAuditTrail_Click" />

                        </div>
                             <asp:GridView ID="gvAuditTrailHistory" runat="server" AutoGenerateColumns="true" CssClass="table table-bordered table-sm">

                             </asp:GridView>
                        <div id="auditTrailSection" runat="server" visible="false" class="bordered-container">
                            <div class="bordered-text"> Updated Process Phase </div>
                            <div class="row mt-2">
                                <div class="col-md-6">
                                    <%--<label class="form-label">Updated Process Phase</label>--%>
                                    <asp:DropDownList ID="ddlUpdatedProcessPhase" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlUpdatedProcessPhase_SelectedIndexChanged">
                                        <asp:ListItem Text="Select Phase" Value="" />
                                        <asp:ListItem Text="Medical Phase" Value="Medical Phase" />
                                        <asp:ListItem Text="Redeployment" Value="Redeployment" />
                                        <asp:ListItem Text="Medical Panel Phase" Value="Medical Panel Phase" />
                                        <asp:ListItem Text="Finalised" Value="Finalised" />
                                    </asp:DropDownList>

                                   <asp:TextBox ID="txtPhaseEffectiveDate" runat="server" CssClass="form-control" TextMode="Date" Visible="false"></asp:TextBox>
                                   <asp:Label ID="lblPhaseDateInfo" runat="server" Text="Select Effective Date:" Visible="false" />

                                    <asp:TextBox ID="TextBox9" runat="server" CssClass="form-control"  Visible="false"></asp:TextBox>
                                    <asp:Label ID="Label1" runat="server" Text="Update Medical panel phase:" Visible="false" />
                                </div>
                                 
                            </div>
                            <div class="row mt-2">
                                <div class="col">
                                    <label class="form-label">Comment</label>
                                    <asp:TextBox ID="txtUpdateComment" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2"  Style="width: 95%; max-width: 100%;"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row mt-2">
                                <div class="col">
                                    <label class="form-label">Case Outcome</label>
                                    <asp:TextBox ID="txtUpdateOutcome" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2"  Style="width: 95%; max-width: 100%;"></asp:TextBox>
                                </div>
                            </div>
                            <div class="button-container mt-2">
                                <asp:Button ID="btnUpdateAuditTrail" runat="server" Text="Submit Update" CssClass="btn-Service-sm" OnClick="btnUpdateAuditTrail_Click" />
                            </div>
                            <asp:Label ID="Label6" runat="server" ForeColor="Red" CssClass="d-block mb-3" />
                        </div>
                    </ContentTemplate>
                    </asp:UpdatePanel>
                       


                        <!-- Disability end-->
                    </div>

                </div>
                 <%--Updating Disability and Incapaciy--%> 
                

                <!-- Disability update end -->
              </div>
        </div>
            <!--POP UPs-->

            <div class="overlay" id="overlay" runat="server" style="display: none;"></div>

            <!-- Popup form -->
            <!-- Create new Patient Popup Container -->                                                                                                                                                                                                                                                                                                                                                                
            <div class="popup-container" id="popupForm">
                <button class="close-btn" onclick="closePopup()">X</button>
                <h2>Create New Patient</h2>
                <hr />

                <div class="row mt-1">
                    <div class="col-md-3">
                        <asp:RadioButton ID="rbPermanent" runat="server" GroupName="EmployeeType" Text="Permanent" CssClass="form-label" ClientIDMode="Static" onclick="toggleCreateFields()" /><br />
                    </div>
                    <div class="col-md-3">
                        <asp:RadioButton ID="rbContractor" runat="server" GroupName="EmployeeType" Text="Contractor" CssClass="form-label" ClientIDMode="Static" onclick="toggleCreateFields()" /><br />
                    </div>
                </div>





                <div id="PermenentSearch" style="display: none;">
                    <hr />
                    <div class="row mt-1">
                        <h4>Search Employee</h4>
                        <div class="col-md-6 d-flex">
                            <asp:TextBox ID="PerSearch" Placeholder="Enter Employee Number?" runat="server" CssClass="form-control me-2" Style="width: auto; flex: 1;"></asp:TextBox>
                            <asp:Button ID="BtnPerSearch" runat="server" Text="Find Employee" CssClass="btn btn-secondary" OnClick="BtnPerSearch_Click" /><br />
                        </div>

                        <asp:Label ID="lblMessage2" runat="server" ForeColor="Red" CssClass="mt-2"></asp:Label>

                    </div>

                    <hr />
                </div>








                <div id="CreateFields" style="display: none">
                    <div class="d-flex justify-content-between">
                        <!-- First Form Section -->
                        <div class="form-section-sm me-3" style="flex: 3;">

                            <div class="row mt-3">
                                <div class="col-md-4">
                                    <label class="form-label-sm">Initials:</label>
                                    <asp:TextBox ID="txtInitials" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 500px;"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label class="form-label-sm">Surname:</label>
                                    <asp:TextBox ID="txtSurname" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 500px;"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label class="form-label-sm">First Name:</label>
                                    <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 500px;"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-4">
                                    <label class="form-label-sm">Gender:</label>
                                    <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-control" Style="width: 100%; max-width: 500px;">
                                        <asp:ListItem Text="Male" Value="Male"></asp:ListItem>
                                        <asp:ListItem Text="Female" Value="Female"></asp:ListItem>
                                        <asp:ListItem Text="Other" Value="Other"></asp:ListItem>
                                    </asp:DropDownList>
                                    <br />
                                </div>
                                <div class="col-md-4">
                                    <label class="form-label-sm">Ethnic:</label>
                                    <asp:DropDownList ID="ddlEthnic" runat="server" CssClass="form-control" Style="width: 100%; max-width: 500px;">
                                        <asp:ListItem Text="African" Value="African"></asp:ListItem>
                                        <asp:ListItem Text="Caucasian" Value="Caucasian"></asp:ListItem>
                                        <asp:ListItem Text="Asian" Value="Asian"></asp:ListItem>
                                        <asp:ListItem Text="Colored" Value="Colored"></asp:ListItem>
                                        <asp:ListItem Text="Indian" Value="Indian"></asp:ListItem>
                                    </asp:DropDownList>
                                    <br />
                                </div>
                                <div class="col-md-4">
                                    <label class="form-label-sm">DOB:</label>
                                    <asp:TextBox ID="txtDOB" runat="server" CssClass="form-control" TextMode="Date" Style="width: 100%; max-width: 500px;"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-4" style="max-width: none;">
                                    <label class="form-label-sm">Employee Number:</label>
                                    <asp:TextBox ID="txtEmployeeNumber" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 500px;"></asp:TextBox>
                                </div>
                                <div class="col-md-4" style="max-width: none;">
                                    <label class="form-label-sm">ID Number (RSA):</label>
                                    <asp:TextBox ID="txtIDNumber" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 500px;"></asp:TextBox>
                                </div>
                                <div class="col-md-4" style="max-width: none;">
                                    <label class="form-label-sm">Passport Number:</label>
                                    <asp:TextBox ID="txtPassport" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 500px;"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-4">
                                    <label class="form-label-sm">Cell Num:</label>
                                    <asp:TextBox ID="txtCellNumber" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 500px;"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label class="form-label-sm">Tel Num:</label>
                                    <asp:TextBox ID="txtTelNumber" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 500px;"></asp:TextBox>
                                </div>
                                <div class="col-md-4" style="max-width: none;">
                                    <label class="form-label-sm">Email Address:</label>
                                    <asp:TextBox ID="txtEmailAddress" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 500px;"></asp:TextBox>
                                </div>
     
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-4" style="max-width: none;">
                                    <label class="form-label-sm">Disability:</label>
                                    <asp:TextBox ID="txtDisability" runat="server" CssClass="form-control" Style="width: 100%; max-width: 500px;"></asp:TextBox>
                                </div>
                                <div class="col-md-4" style="max-width: none;">
                                    <label class="form-label-sm">Occupational Diseases:</label>
                                    <asp:DropDownList ID="ddlOccupationalDiseases" runat="server" CssClass="form-control">
                                        <asp:ListItem Text="No" Value="No" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                                    </asp:DropDownList>
                                    <br />
                                </div>
    <!-- added Home address here -->
                                <div class="col-md-4" style="max-width: none;">
    <label class="form-label-sm">Home Address:</label>
    <asp:TextBox ID="txtHomeAddress" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 500px;"></asp:TextBox>
</div>

                            </div>
                        </div>
                        <!-- Second Form Section -->
                        <div class="form-section-sm me-3" style="flex: 1;">
                            <div class="row mt-3">

                                <div class="col-md-12">
                                    <label class="form-label-sm"></label>
                                </div>

                                <label class="form-label-sm">Address:</label>
                                <div class="col-md-12">
                                    <asp:TextBox ID="txtAddress1" runat="server" CssClass="form-control-sm"></asp:TextBox>
                                    <asp:TextBox ID="txtAddress2" runat="server" CssClass="form-control-sm"></asp:TextBox>
                                    <asp:TextBox ID="txtAddress3" runat="server" CssClass="form-control-sm"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <label class="form-label-sm">City/Town:</label>
                                <div class="col-md-12">
                                    <asp:TextBox ID="txtCityTown" runat="server" CssClass="form-control-sm"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <label class="form-label-sm">Postal Code:</label>
                                <div class="col-md-12">
                                    <asp:TextBox ID="txtPostalCode" runat="server" CssClass="form-control-sm"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="bordered-container-sm">
                        <hr />
                        <b>Chronic Conditions </b>
                        <hr />
                        <div class="row mt-1">
                            <div class="col-md-3" style="max-width: none;">
                                <label class="form-label-sm">Hypertension:</label>
                                <asp:DropDownList ID="ddlHypertension" runat="server" CssClass="form-select mb-2">
                                    <asp:ListItem Text="None" Value="None" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="New" Value="New"></asp:ListItem>
                                    <asp:ListItem Text="Controlled" Value="Controlled"></asp:ListItem>
                                    <asp:ListItem Text="Uncontrolled" Value="Uncontrolled"></asp:ListItem>
                                </asp:DropDownList>
                                <br />
                            </div>
                            <div class="col-md-3" style="max-width: none;">
                                <label class="form-label-sm">Diabetes:</label>
                                <asp:DropDownList ID="ddlDiabetes" runat="server" CssClass="form-select mb-2">
                                    <asp:ListItem Text="None" Value="None" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="New" Value="New"></asp:ListItem>
                                    <asp:ListItem Text="Controlled" Value="Controlled"></asp:ListItem>
                                    <asp:ListItem Text="Uncontrolled" Value="Uncontrolled"></asp:ListItem>
                                </asp:DropDownList>
                                <br />
                            </div>
                            <div class="col-md-3" style="max-width: none;">
                                <label class="form-label-sm">BMI:</label>
                                <asp:DropDownList ID="ddlBMI" runat="server" CssClass="form-select mb-2">
                                    <asp:ListItem Text="None" Value="None" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Safe Harness Restricted" Value="Safe Harness Restricted"></asp:ListItem>
                                    <asp:ListItem Text="Safe Not Harness Restricted" Value="Safe Not Harness Restricted"></asp:ListItem>
                                </asp:DropDownList>
                                <br />
                            </div>
                            <div class="col-md-3" style="max-width: none;">
                                <label class="form-label-sm">Hearing PLH shift:</label>
                                <asp:DropDownList ID="ddlHearing" runat="server" CssClass="form-select mb-2">
                                    <asp:ListItem Text="None" Value="None" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="<3.2%" Value="<3.2%"></asp:ListItem>
                                    <asp:ListItem Text="3.3% - 6.4%" Value="3.3% - 6.4%"></asp:ListItem>
                                    <asp:ListItem Text="6.5% - 10%" Value="6.5% - 10%"></asp:ListItem>
                                    <asp:ListItem Text=">10%" Value=">10%"></asp:ListItem>
                                    <asp:ListItem Text="Not NIHL" Value="Not NIHL"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="row mt-1">
                            <div class="col-md-4" style="max-width: none;">
                                <asp:CheckBox ID="cbxEpilepsy" runat="server" Text="Epilepsy" /><br />
                                <asp:CheckBox ID="cbxVision" runat="server" Text="Vision" /><br />
                            </div>
                            <div class="col-md-4" style="max-width: none;">
                                <asp:CheckBox ID="cbxCardiac" runat="server" Text="Cardiac" /><br />
                                <asp:CheckBox ID="cbxPsychologic" runat="server" Text="Psychologic" /><br />
                            </div>
                            <div class="col-md-4" style="max-width: none;">
                                <asp:CheckBox ID="cbxSkinCondition" runat="server" Text="Skin Condition" /><br />
                            </div>
                        </div>
                        <br />
                        <div class="row mt-1">
                            <div class="col-md-5" style="max-width: none;">
                                <label class="form-label-sm">Respiratory Disease:</label>
                                <asp:TextBox ID="txtRespiratoryDisease" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 500px;"></asp:TextBox>
                                <br />
                            </div>
                            <div class="col-md-5" style="max-width: none;">
                                <label class="form-label-sm">Vulnerable Employee:</label>
                                <asp:TextBox ID="txtVulnerableEmployee" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 500px;"></asp:TextBox>
                                <br />
                            </div>
                        </div>
                    </div>

                    <hr />
                    <div class="button-container">
                        <asp:Button ID="btnCreatePatient" runat="server" Text="Create Patient" CssClass="btn-Service-sm" OnClick="btnCreatePatient_Click" />
                    </div>
                </div>
            </div>



            <!-- Edit Patient Popup Container -->
            <div class="popup-container" id="EditPopupForm" runat="server" style="display: None;">
                <asp:Button ID="btnClose" class="close-btn" runat="server" Text="X" OnClick="btnClose_Click" />
                <h2>Edit Patient</h2>
                <hr />
                <div class="d-flex justify-content-between">
                    <!-- First Form Section -->
                    <div class="form-section-sm me-3" style="flex: 3;">
                        <div class="row mt-1">
                            <div class="col-md-3">
                                <asp:RadioButton ID="rbEditPermanent" runat="server" GroupName="EmployeeType" Text="Permanent" CssClass="form-label" /><br />
                            </div>
                            <div class="col-md-3">
                                <asp:RadioButton ID="rbEditContractor" runat="server" GroupName="EmployeeType" Text="Contractor" CssClass="form-label" /><br />
                            </div>
                        </div>
                        <div class="row mt-3">
                            <div class="col-md-4">
                                <label class="form-label-sm">Initials:</label>
                                <asp:TextBox ID="txtEditInitials" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 500px;"></asp:TextBox>
                            </div>
                            <div class="col-md-4">
                                <label class="form-label-sm">Surname:</label>
                                <asp:TextBox ID="txtEditSurname" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 500px;"></asp:TextBox>
                            </div>
                            <div class="col-md-4">
                                <label class="form-label-sm">First Name:</label>
                                <asp:TextBox ID="txtEditFirstName" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 500px;"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row mt-3">
                            <div class="col-md-4">
                                <label class="form-label-sm">Gender:</label>
                                <asp:DropDownList ID="ddlEditGender" runat="server" CssClass="form-control" Style="width: 100%; max-width: 500px;">
                                    <asp:ListItem Text="Male" Value="Male"></asp:ListItem>
                                    <asp:ListItem Text="Female" Value="Female"></asp:ListItem>
                                    <asp:ListItem Text="Other" Value="Other"></asp:ListItem>
                                </asp:DropDownList>
                                <br />
                            </div>
                            <div class="col-md-4">
                                <label class="form-label-sm">Ethnic:</label>
                                <asp:DropDownList ID="ddlEditEthnic" runat="server" CssClass="form-control" Style="width: 100%; max-width: 500px;">
                                    <asp:ListItem Text="African" Value="African"></asp:ListItem>
                                    <asp:ListItem Text="Caucasian" Value="Caucasian"></asp:ListItem>
                                    <asp:ListItem Text="Asian" Value="Asian"></asp:ListItem>
                                    <asp:ListItem Text="Colored" Value="Colored"></asp:ListItem>
                                    <asp:ListItem Text="Indian" Value="Indian"></asp:ListItem>
                                </asp:DropDownList>
                                <br />
                            </div>
                            <div class="col-md-4">
                                <label class="form-label-sm">DOB:</label>
                                <asp:TextBox ID="txtEditDOB" runat="server" CssClass="form-control" TextMode="Date" Style="width: 100%; max-width: 500px;"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row mt-3">
                            <div class="col-md-4" style="max-width: none;">
                                <label class="form-label-sm">Employee Number:</label>
                                <asp:TextBox ID="txtEditEmployeeNumber" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 500px;" Enabled="True"></asp:TextBox>
                            </div>
                            <div class="col-md-4" style="max-width: none;">
                                <label class="form-label-sm">ID Number (RSA):</label>
                                <asp:TextBox ID="txtEditIDNumber" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 500px;" Enabled="True"></asp:TextBox>
                            </div>
                            <div class="col-md-4" style="max-width: none;">
                                <label class="form-label-sm">Passport Number:</label>
                                <asp:TextBox ID="txtEditPassport" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 500px;" Enabled="True"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row mt-3">
                            <div class="col-md-4">
                                <label class="form-label-sm">Cell Num:</label>
                                <asp:TextBox ID="txtEditCellNumber" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 500px;"></asp:TextBox>
                            </div>
                            <div class="col-md-4">
                                <label class="form-label-sm">Tel Num:</label>
                                <asp:TextBox ID="txtEditTelNumber" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 500px;"></asp:TextBox>
                            </div>
                            <div class="col-md-4" style="max-width: none;">
                                <label class="form-label-sm">Email Address:</label>
                                <asp:TextBox ID="txtEditEmailAddress" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 500px;"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row mt-3">
                            <div class="col-md-4" style="max-width: none;">
                                <label class="form-label-sm">Disability:</label>
                                <asp:TextBox ID="txtEditDisability" runat="server" CssClass="form-control" Style="width: 100%; max-width: 500px;"></asp:TextBox>
                            </div>
                            <div class="col-md-4" style="max-width: none;">
                                <label class="form-label-sm">Occupational Diseases:</label>
                                <asp:DropDownList ID="ddlEditOccupationalDiseases" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="No" Value="No" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                                </asp:DropDownList>
                                <br />
                            </div>
                        </div>
                    </div>
                    <!-- Second Form Section -->
                    <div class="form-section-sm me-3" style="flex: 1;">
                        <div class="row mt-3">
                            <div class="col-md-12">
                                <label class="form-label-sm"></label>
                            </div>

                            <label class="form-label-sm">Address:</label>
                            <div class="col-md-12">
                                <asp:TextBox ID="txtEditAddress1" runat="server" CssClass="form-control-sm"></asp:TextBox>
                                <asp:TextBox ID="txtEditAddress2" runat="server" CssClass="form-control-sm"></asp:TextBox>
                                <asp:TextBox ID="txtEditAddress3" runat="server" CssClass="form-control-sm"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row mt-3">
                            <label class="form-label-sm">City/Town:</label>
                            <div class="col-md-12">
                                <asp:TextBox ID="txtEditCityTown" runat="server" CssClass="form-control-sm"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row mt-3">
                            <label class="form-label-sm">Postal Code:</label>
                            <div class="col-md-12">
                                <asp:TextBox ID="txtEditPostalCode" runat="server" CssClass="form-control-sm"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="bordered-container-sm">
                    <hr />
                    <b>Chronic Conditions </b>
                    <hr />
                    <div class="row mt-1">
                        <div class="col-md-3" style="max-width: none;">
                            <label class="form-label-sm">Hypertension:</label>
                            <asp:DropDownList ID="ddlEditHypertension" runat="server" CssClass="form-select mb-2">
                                <asp:ListItem Text="None" Value="None" Selected="True"></asp:ListItem>
                                <asp:ListItem Text="New" Value="New"></asp:ListItem>
                                <asp:ListItem Text="Controlled" Value="Controlled"></asp:ListItem>
                                <asp:ListItem Text="Uncontrolled" Value="Uncontrolled"></asp:ListItem>
                            </asp:DropDownList>
                            <br />
                        </div>
                        <div class="col-md-3" style="max-width: none;">
                            <label class="form-label-sm">Diabetes:</label>
                            <asp:DropDownList ID="ddlEditDiabetes" runat="server" CssClass="form-select mb-2">
                                <asp:ListItem Text="None" Value="None" Selected="True"></asp:ListItem>
                                <asp:ListItem Text="New" Value="New"></asp:ListItem>
                                <asp:ListItem Text="Controlled" Value="Controlled"></asp:ListItem>
                                <asp:ListItem Text="Uncontrolled" Value="Uncontrolled"></asp:ListItem>
                            </asp:DropDownList>
                            <br />
                        </div>
                        <div class="col-md-3" style="max-width: none;">
                            <label class="form-label-sm">BMI:</label>
                            <asp:DropDownList ID="ddlEditBMI" runat="server" CssClass="form-select mb-2">
                                <asp:ListItem Text="None" Value="None" Selected="True"></asp:ListItem>
                                <asp:ListItem Text="Safe Harness Restricted" Value="Safe Harness Restricted"></asp:ListItem>
                                <asp:ListItem Text="Safe Not Harness Restricted" Value="Safe Not Harness Restricted"></asp:ListItem>
                            </asp:DropDownList>
                            <br />
                        </div>
                        <div class="col-md-3" style="max-width: none;">
                            <label class="form-label-sm">Hearing PLH shift:</label>
                            <asp:DropDownList ID="ddlEditHearing" runat="server" CssClass="form-select mb-2">
                                <asp:ListItem Text="None" Value="None" Selected="True"></asp:ListItem>
                                <asp:ListItem Text="<3.2%" Value="<3.2%"></asp:ListItem>
                                <asp:ListItem Text="3.3% - 6.4%" Value="3.3% - 6.4%"></asp:ListItem>
                                <asp:ListItem Text="6.5% - 10%" Value="6.5% - 10%"></asp:ListItem>
                                <asp:ListItem Text=">10%" Value=">10%"></asp:ListItem>
                                <asp:ListItem Text="Not NIHL" Value="Not NIHL"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="row mt-1">
                        <div class="col-md-4" style="max-width: none;">
                            <asp:CheckBox ID="cbxEditEpilepsy" runat="server" Text="Epilepsy" /><br />
                            <asp:CheckBox ID="cbxEditVision" runat="server" Text="Vision" /><br />
                        </div>
                        <div class="col-md-4" style="max-width: none;">
                            <asp:CheckBox ID="cbxEditCardiac" runat="server" Text="Cardiac" /><br />
                            <asp:CheckBox ID="cbxEditPsychologic" runat="server" Text="Psychologic" /><br />
                        </div>
                        <div class="col-md-4" style="max-width: none;">
                            <asp:CheckBox ID="cbxEditSkinCondition" runat="server" Text="Skin Condition" /><br />
                        </div>
                    </div>
                    <br />
                    <div class="row mt-1">
                        <div class="col-md-5" style="max-width: none;">
                            <label class="form-label-sm">Respiratory Disease:</label>
                            <asp:TextBox ID="txtEditRespiratoryDisease" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 500px;"></asp:TextBox>
                            <br />
                        </div>
                        <div class="col-md-5" style="max-width: none;">
                            <label class="form-label-sm">Vulnerable Employee:</label>
                            <asp:TextBox ID="txtEditVulnerableEmployee" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 500px;"></asp:TextBox>
                            <br />
                        </div>
                    </div>
                </div>
                <hr />
                <div class="button-container">
                    <asp:Button ID="btnSaveChanges" runat="server" Text="Save Changes" CssClass="btn-Service-sm" OnClick="btnSaveChanges_Click" />
                </div>
            </div>




            <!-- Find Patient Popup Container -->
            <div class="popup-container" id="FindPopupForm">
                <button class="close-btn" onclick="closePopup()">X</button>
                <h2>Search Patient</h2>
                <hr />

                <asp:ScriptManagerProxy ID="ScriptManagerProxy3" runat="server" />


                <contenttemplate>
                    <div class="d-flex justify-content-between">
                        <!-- First Form Section -->
                        <div class="form-section-sm me-3" style="flex: 3;">

                            <div class="container d-flex">
                                <div class="col-md-12">
                                    <asp:TextBox ID="txtFilterPatient" runat="server" CssClass="form-control mb-2" Placeholder="Search for Patient." Style="width: 100%; max-width: 100%;" onkeyup="filterPatient()" />
                                    <asp:ListBox ID="lstPatientsFound" runat="server" CssClass="custom-select" Rows="10" Style="width: 100%; max-width: 100%;" AutoPostBack="True" OnSelectedIndexChanged="lstPatientsFound_SelectedIndexChanged">
                                        <asp:ListItem Text="None" Value="None"></asp:ListItem>

                                    </asp:ListBox>
                                </div>
                            </div>
                        </div>
                    </div>

                </contenttemplate>


            </div>


            <!-- Firm Popup Container -->

            <div class="popup-container" id="FirmPopupForm">
                <button class="close-btn" onclick="closePopup()">X</button>
                <h2>Search Firm</h2>
                <hr />

                <asp:ScriptManagerProxy ID="ScriptManagerProxy2" runat="server" />
                <div class="col-md-6">
                    <asp:Button ID="btnSaveFirm" runat="server" Text="Save Firm" CssClass="btn-Service-sm" OnClick="btnSaveFirm_Click" />
                </div>


                <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="d-flex justify-content-between">
                            <!-- Firm list -->
                            <div class="form-section-sm me-3" style="flex: 2;">
                                <div class="container d-flex">

                                    <div class="col-md-12">
                                        <br />
                                        <!-- CReate filter here for button  = OnTextChanged="txtFilterFirm_TextChanged" AutoPostBack="True"-->
                                        <asp:TextBox ID="txtFilterFirm" runat="server" CssClass="form-control mb-2" Placeholder="Filter A to Z..." Style="width: 100%; max-width: 100%;" onkeyup="filterFirm()" />
                                        <asp:ListBox ID="lstFirmsFound" runat="server" CssClass="custom-select" Rows="20" Style="width: 100%; max-width: 100%;" AutoPostBack="true" OnSelectedIndexChanged="lstFirmsFound_SelectedIndexChanged">
                                            <asp:ListItem Text="None" Value="None"></asp:ListItem>

                                        </asp:ListBox>
                                    </div>
                                </div>
                                <br />
                            </div>
                            <!-- Firm details Form Section -->
                            <div class="form-section-sm me-3" style="flex: 2;">
                                <div class="row mt-2">
                                    <div class="col-md-12">
                                        <label class="form-label-sm">Firm Name:</label>
                                        <asp:TextBox ID="txtFirmName" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mt-2">
                                    <div class="col-md-12">
                                        <label class="form-label-sm">Contact Person:</label>
                                        <asp:TextBox ID="txtContactPerson" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mt-2">
                                    <div class="col-md-6">
                                        <label class="form-label-sm">Physical Address:</label>
                                        <asp:TextBox ID="txtPhysicalAddress1" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                    <div class="col-md-6">
                                        <label class="form-label-sm">PO Box:</label>
                                        <asp:TextBox ID="txtPOBox1" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mt-2">
                                    <div class="col-md-6">
                                        <asp:TextBox ID="txtPhysicalAddress2" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                    <div class="col-md-6">
                                        <label class="form-label-sm">Box:</label>
                                        <asp:TextBox ID="txtPOBox2" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mt-2">
                                    <div class="col-md-6">
                                        <asp:TextBox ID="txtPhysicalAddress3" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mt-2">
                                    <div class="col-md-6">
                                        <label class="form-label-sm">City/Town:</label>
                                        <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                    <div class="col-md-6">
                                        <label class="form-label-sm">Box City/Town:</label>
                                        <asp:TextBox ID="txtBoxCityTown" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mt-2">
                                    <div class="col-md-6">
                                        <label class="form-label-sm">Postal Code:</label>
                                        <asp:TextBox ID="txtPostalCode1" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                    <div class="col-md-6">
                                        <label class="form-label-sm">Postal Code:</label>
                                        <asp:TextBox ID="txtPostalCode2" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mt-2">
                                    <div class="col-md-6">
                                        <label class="form-label-sm">Tel Number:</label>
                                        <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                    <div class="col-md-6">
                                        <label class="form-label-sm">Fax Number:</label>
                                        <asp:TextBox ID="txtFaxNumber" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mt-2">
                                    <div class="col-md-6">
                                        <label class="form-label-sm">Cell Number:</label>
                                        <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mt-2">
                                    <div class="col-md-12">
                                        <label class="form-label-sm">E-Mail:</label>
                                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mt-2">
                                    <div class="col-md-12">
                                        <label class="form-label-sm">Tax Number:</label>
                                        <asp:TextBox ID="txtTaxNumber" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mt-2">
                                    <div class="col-md-6">
                                        <label class="form-label-sm">SAP Account Number:</label>
                                        <asp:TextBox ID="txtSapAccountNumber" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>

                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>


            <!-- Select Patient WorkHistory Popup Container -->
                <div class="popup-container" id="WorkHistoryPopupForm">
                <button class="close-btn" onclick="closePopup()">X</button>
                <h2>Link New Patient</h2>
                <hr />

                <asp:ScriptManagerProxy ID="ScriptManagerProxy4" runat="server" />
                <div class="col-md-6">
                    <asp:Button ID="btnLinkFirm" runat="server" Text="Link Firm" CssClass="btn-Service-sm" OnClick="btnLinkFirm_Click" />
                </div>


                <asp:UpdatePanel ID="UpdatePanel4" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="d-flex justify-content-between">
                            <!-- Firm list -->
                            <div class="form-section-sm me-3" style="flex: 2;">
                                <div class="container d-flex">

                                    <div class="col-md-12">
                                        <br />
                                        <!-- CReate filter here for button  = OnTextChanged="txtFilterFirm_TextChanged" AutoPostBack="True"-->
                                        <asp:TextBox ID="txtFilterWH" runat="server" CssClass="form-control mb-2" Placeholder="Filter A to Z..." Style="width: 100%; max-width: 100%;" onkeyup="filterWH()" />
                                        <asp:ListBox ID="lstWHFirms" runat="server" CssClass="custom-select" Rows="10" Style="width: 100%; max-width: 100%;">
                                            <asp:ListItem Text="None" Value="None"></asp:ListItem>


                                        </asp:ListBox>
                                    </div>
                                </div>
                                <br />
                            </div>
                            <!-- Firm details Form Section -->
                            <div class="form-section-sm me-3" style="flex: 2;">
                                <div class="row mt-2">
                                    <div class="col-md-12">
                                        <label class="form-label-sm">Employee Number:</label>
                                        <asp:TextBox ID="txt_WH_EmployeeNumber" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mt-2">
                                    <div class="col-md-4">
                                        <label class="form-label-sm">Start Date:</label>
                                        <asp:TextBox ID="D_WH_StartDate" runat="server" CssClass="form-control" TextMode="Date" Style="width: 100%; max-width: 500px;"></asp:TextBox>
                                    </div>
                                </div>

                            </div>
                        </div>

                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>


            <!-- OHNP Management Popup Container -->

            <div class="popup-container" id="OHNPPopupForm">
                <button class="close-btn" onclick="closePopup()">X</button>
                <h2>OHNP/OMP Management</h2>
                <hr />

                <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server" />
                <div class="col-md-6">
                    <asp:Button ID="btnSaveOHNP" runat="server" Text="Save/Update" CssClass="btn-Service-sm" OnClick="btnSaveOHNP_Click" />
                </div>

                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
                        <div class="d-flex justify-content-between">

                            <!-- Firm list -->
                            <div class="form-section-sm me-3" style="flex: 2;">
                                <div class="container d-flex">
                                    <div class="col-md-12">
                                        <!-- CReate filter here for button  =  OnTextChanged="txtFilterOHNP_TextChanged" AutoPostBack="True"-->
                                        <asp:TextBox ID="txtFilterOHNP" runat="server" CssClass="form-control mb-2" Placeholder="Search for OHNP/OMP." Style="width: 100%; max-width: 100%;" onkeyup="filterOHNP()" />
                                        <asp:ListBox ID="lstOHNPFound" runat="server" CssClass="custom-select" Rows="10" Style="width: 100%; max-width: 100%;" AutoPostBack="true" OnSelectedIndexChanged="lstOHNPFound_SelectedIndexChanged">
                                            <asp:ListItem Text="None" Value="None"></asp:ListItem>

                                        </asp:ListBox>
                                    </div>
                                </div>
                                <br />
                            </div>
                            <!-- Firm details Form Section -->
                            <div class="form-section-sm me-3" style="flex: 2;">
                                <div class="row mt-2">
                                    <div class="col-md-12">
                                        <label class="form-label-sm">OHNP Name:</label>
                                        <asp:TextBox ID="txtOHNPName" runat="server" CssClass="form-control-sm" Placeholder="Initals Surname" Style="width: 100%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mt-2">
                                    <div class="col-md-6">
                                        <label class="form-label-sm">Clock Number:</label>
                                        <asp:TextBox ID="txtClockNumber" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                    <div class="col-md-6">
                                        <label class="form-label-sm">SANC Number:</label>
                                        <asp:TextBox ID="txtSancNumber" runat="server" CssClass="form-control-sm readonly-textbox" Style="width: 100%; max-width: 100%;" ReadOnly="True"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mt-2">
                                    <div class="col-md-12">
                                        <label class="form-label-sm">Qualification:</label>
                                        <asp:TextBox ID="txtQualification" runat="server" CssClass="form-control-sm" Style="width: 100%; max-width: 100%;"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mt-1">
                                    <label class="form-label-sm">Discontinued:</label>
                                    <div class="col-md-3">
                                        <asp:RadioButton ID="rbDiscontinuedYes" runat="server" GroupName="Discontinued" Text="Yes" CssClass="form-label" />
                                    </div>
                                    <div class="col-md-3">
                                        <asp:RadioButton ID="rbDiscontinuedNo" runat="server" GroupName="Discontinued" Text="No" CssClass="form-label" />
                                    </div>
                                </div>
                            </div>

                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>



            <!-- Select Patient WorkHistory Popup Container -->



            <div class="popup-container" id="Report">
                <button class="close-btn" onclick="closePopup()">X</button>
                <h2>Select Dates for Summary</h2>
                <hr />

                <asp:ScriptManagerProxy ID="ScriptManagerProxy6" runat="server" />

                <asp:UpdatePanel ID="UpdatePanel6" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="d-flex justify-content-between">
                            <!-- Date Selection Section -->
                            <div class="form-section-sm me-3" style="flex: 2;">
                                <div class="row mt-2">
                                    <div class="col-md-6">
                                        <label class="form-label-sm">Start Date:</label>
                                        <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control-sm" TextMode="Date" Style="width: 100%; max-width: 300px;"></asp:TextBox>
                                    </div>
                                    <div class="col-md-6">
                                        <label class="form-label-sm">End Date:</label>
                                        <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control-sm" TextMode="Date" Style="width: 100%; max-width: 300px;"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mt-3">
                                    <div class="col-md-6">
                                        <asp:Button ID="btnCompileReport" runat="server" Text="Compile Report" CssClass="btn-Service-sm" OnClick="btnCompileReport_Click" />
                                    </div>
                                </div>
                            </div>


                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>


            <script>



                //This code only runs when its inline
                function filterOHNP() {
                    const input = document.getElementById('<%= txtFilterOHNP.ClientID %>').value.toLowerCase();
                    const listBox = document.getElementById('<%= lstOHNPFound.ClientID %>');
                    const options = listBox.options;

                    for (let i = 0; i < options.length; i++) {
                        const optionText = options[i].text.toLowerCase();
                        options[i].style.display = optionText.includes(input) ? '' : 'none';
                    }
                }


                function filterFirm() {
                    const input = document.getElementById('<%= txtFilterFirm.ClientID %>').value.toLowerCase();
                    const listBox = document.getElementById('<%= lstFirmsFound.ClientID %>');
                    const options = listBox.options;

                    for (let i = 0; i < options.length; i++) {
                        const optionText = options[i].text.toLowerCase();
                        options[i].style.display = optionText.includes(input) ? '' : 'none';
                    }
                }

                function filterPatient() {
                    const input = document.getElementById('<%= txtFilterPatient.ClientID %>').value.toLowerCase();
                    const listBox = document.getElementById('<%= lstPatientsFound.ClientID %>');
                    const options = listBox.options;

                    for (let i = 0; i < options.length; i++) {
                        const optionText = options[i].text.toLowerCase();
                        options[i].style.display = optionText.includes(input) ? '' : 'none';
                    }
                }

                function filterWH() {
                    const input = document.getElementById('<%= txtFilterWH.ClientID %>').value.toLowerCase();
                    const listBox = document.getElementById('<%= lstWHFirms.ClientID %>');
                    const options = listBox.options;

                    for (let i = 0; i < options.length; i++) {
                        const optionText = options[i].text.toLowerCase();
                        options[i].style.display = optionText.includes(input) ? '' : 'none';
                    }
                }


                // show/hide the Fittness_FollowUp div 
                function toggleFollowUpDiv() {
                    // Get the radio button and the div using their dynamically generated ClientIDs
                    var fitnessFollowUpRadio = document.getElementById('<%= rb_Fitness_FollowUp.ClientID %>');
                    var fitnessUnfitRadio = document.getElementById('<%= rb_Fitness_Unfit.ClientID %>');
                    var followUpDiv = document.getElementById('<%= Fittness_FollowUp.ClientID %>');
                    var UnfitDiv = document.getElementById('<%= Fitness_Unfit.ClientID %>');

                    var redeploy = document.getElementById('<%= Redeployment.ClientID %>');
                    var rb_Redeploymentdiv = document.getElementById('<%= rb_Redeployment.ClientID %>');
                    var final = document.getElementById('<%= Finalised.ClientID %>');
                    var rb_Finaliseddiv = document.getElementById('<%= rb_Finalised.ClientID %>');
                    var medical_panel = document.getElementById('<%= MedicalPanelPhase.ClientID %>');
                    var medical_paneldiv = document.getElementById('<%= box_MedicalPanelPhase.ClientID %>');



                    // Check if the radio button is selected
                    if (fitnessFollowUpRadio.checked) {
                        followUpDiv.style.display = 'block'; // Show the div
                        UnfitDiv.style.display = 'none'; // Hide the div
                    } else if (fitnessUnfitRadio.checked) {
                        UnfitDiv.style.display = 'block'; // Show the div
                        followUpDiv.style.display = 'none'; // Hide the div
                    }
                    else {
                        followUpDiv.style.display = 'none'; // Hide the div
                        UnfitDiv.style.display = 'none'; // Hide the div
                    }

                    if (redeploy.checked) {
                        rb_Redeploymentdiv.style.display = 'block';
                        rb_Finaliseddiv.style.display = 'none';
                        medical_paneldiv.style.display = 'none';
                    } else if (final.checked) {
                        rb_Finaliseddiv.style.display = 'block';
                        rb_Redeploymentdiv.style.display = 'none';
                        medical_paneldiv.style.display = 'none';
                    } else if (medical_panel.checked){
                        rb_Finaliseddiv.style.display = 'none';
                        rb_Redeploymentdiv.style.display = 'none';
                        medical_paneldiv.style.display = 'block';
                    }
                    else {
                        rb_Finaliseddiv.style.display = 'none';
                        rb_Redeploymentdiv.style.display = 'none';
                        medical_paneldiv.style.display = 'none';
                    }
                }

                function toggleOtherTextbox() {
                    var checkbox = document.getElementById("chkOther");
                    var textbox = document.getElementById("txtOther");
                    textbox.style.display = checkbox.checked ? "block" : "none";
       
                }
                //for other option in dropdownlist 6June2025- lerato
                function handleChestXrayChange(dropdown) {
                    var textbox = document.getElementById('TextBox4');
                    if (dropdown.value === "Other") {
                        textbox.style.display = 'block';
                    } else {
                        textbox.style.display = 'none';
                        textbox.value = '';
                    }
                }


                function handleLungFunc(dropdown) {
                    var textbox = document.getElementById('LUNGVAL');
                    if (dropdown.value === "Not Done") {
                        textbox.style.display = 'none';
                        textbox.value = '';
                    } else {
                        textbox.style.display = 'block';
                        
                    }
                }

                window.addEventListener('load', function () {
                    const chestXray = document.getElementById('<%= DropDownchestxray.ClientID %>');
                    handleChestXrayChange(chestXray);
                });

                window.addEventListener('load', function () {
                    const lungFunc = document.getElementById('<%= DropDownlungfunc.ClientID %>');
                    handleLungFunc(lungFunc);
                 });




            </script>
</asp:Content>


