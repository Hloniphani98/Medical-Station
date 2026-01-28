<%@ Page Language="C#" MasterPageFile="~/Cork.Master" AutoEventWireup="true" CodeBehind="Landingpage.aspx.cs" Inherits="AMSAMedi.Landingpage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="LandingPage" runat="server">

        <!-- Link to the stylesheet -->
    <link rel="stylesheet" href="Content/Site.css" />
    <script src="Scripts/script.js" type="text/javascript"></script>

    <div class="masthead">
        <div class="container text-center">
            <!-- Logo -->
            <div class="mb-3">
                <img src="./Content/Images/MT-4270ea3f.png" alt="logo" style="max-width: 120px;" />
            </div>

            <!-- Heading & Subtext -->
            <h1 class="display-5 fw-bold mb-2">AMSA Medical</h1>
            <p class="text-muted mb-4" style="font-size: 14px;">
                Championing Africa’s industrial ambitions through sustainable steel!
            </p>

            <!-- Buttons -->
            <div class="d-flex justify-content-center gap-3 mb-4">
                <asp:Button ID="btnOption1" runat="server" Text="Newcastle" CssClass="place btn" OnClick="btnOption1_Click" />
                <asp:Button ID="btnOption2" runat="server" Text="VanderbijlPark" CssClass="place btn" OnClick="btnOption2_Click" />
            </div>

            <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="d-block mb-3" />

            <!-- Dropdown -->
            <div class="full-center-container">
                <div class="dropdown-wrapper">
                    <label for="ddl_FE_OHNP" class="form-label fw-semibold text-center w-100">Select OHNP/OMP:</label>
                    <asp:DropDownList ID="ddl_FE_OHNP" runat="server"
                        CssClass="form-select rounded-pill w-100" AppendDataBoundItems="True">
                        <asp:ListItem Text="None" Value="None" />
                    </asp:DropDownList>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
