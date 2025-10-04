<%@ Page Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Login.aspx.cs"
    Inherits="Login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <div style="background-image: url('~/Images/fics_background.jpg'); background-repeat: repeat-x">
        <table width="100%" style="height: 650px;" cellpadding="5" cellspacing="5">
            <tr>
                <td align="left" style="width: 70%;">
                    <asp:Image runat="server" ID="img_Home" Width="650" Height="350" ImageUrl="~/Images/map2.jpg" />
                </td>
                <td style="width: 30%;">
                    <div align="right">
                        <div align="left" style="width: 100%;">
                            <h2>
                                Log In
                            </h2>
                            Please enter your username and password. Or
                            <br />
                            <asp:LinkButton ID="RegisterLinkButton" ForeColor="#3B5998" Font-Bold="true" runat="server"
                                OnClick="RegisterLinkButton_Click">Sign UP (Custom House Agent)</asp:LinkButton>
                            <br />
                            <asp:LinkButton ID="LinkButton1" ForeColor="#3B5998" Font-Bold="true" runat="server"
                                OnClick="LinkButton1_Click">Sign UP (Importer)</asp:LinkButton>
                        </div>
                        <div class="accountInfo" align="left">
                            <fieldset runat="server" id="fld" class="login">
                                <legend>Account Information</legend>
                                <asp:Label ID="Label1" runat="server">Username</asp:Label>
                                <asp:TextBox ID="txt_UserName" Font-Names="tahoma" Font-Bold="true" runat="server"
                                    ToolTip="User Name is required." CssClass="textEntry"></asp:TextBox><br />
                                <asp:RequiredFieldValidator ID="UserNameRequired" ForeColor="#FF3399" runat="server"
                                    ControlToValidate="txt_UserName" CssClass="failureNotification" Display="Dynamic"
                                    ErrorMessage="User Name is required." ValidationGroup="LoginUserValidationGroup"></asp:RequiredFieldValidator>
                                <br />
                                <asp:Label ID="PasswordLabel" runat="server">Password</asp:Label>
                                <asp:TextBox ID="txt_Password" runat="server" ToolTip="Password is required." CssClass="passwordEntry"
                                    TextMode="Password"></asp:TextBox><br />
                                <asp:RequiredFieldValidator ID="PasswordRequired" ForeColor="#FF3399" runat="server"
                                    ControlToValidate="txt_Password" CssClass="failureNotification" Display="Dynamic"
                                    ErrorMessage="Password is required." ValidationGroup="LoginUserValidationGroup"></asp:RequiredFieldValidator>
                                <br />
                                <div align="center" runat="server" id="LoginFailed" visible="false" style="border: 1px solid #FF3399;
                                    height: 15px; background-color: #FFCCFF; font-family: Tahoma; font-size: smaller;
                                    font-weight: bold; color: #CC0066;">
                                    Invalid Username or Password !!!
                                </div>
                                <br />
                                <asp:LinkButton ID="LinkButton2" ForeColor="#3B5998" Font-Bold="true" runat="server" 
                                                    onclick="LinkButton2_Click">Forgot Password?</asp:LinkButton>
                                <p class="submitButton">
                                    <asp:Button ID="LoginButton" CssClass="button" runat="server" CommandName="Login"
                                        Text="Sign In" ValidationGroup="LoginUserValidationGroup" OnClick="LoginButton_Click" />
                                </p>
                            </fieldset>
                        </div>
                    </div>
                </td>
            </tr>
            <tr>
                <td colspan="2" style="margin-left: 20px;">
                    <table width="100%" cellpadding="0" cellpadding="0" style="font-size: smaller">
                        <tr>
                            <td colspan="2">
                                <b>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Integrated Web based System for the Process of Clearance
                                    of Imported Food </b>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                The system facilitates the following:
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 50%;">
                                <img src="Images/arrow_left.gif" alt="img" />Registration of CHA & Importer
                            </td>
                            <td align="left" style="width: 50%;">
                                <img src="Images/arrow_left.gif" alt="img" />Approval of Registration by FSSAI Authorized
                                Officer at Port Location
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 50%;">
                                <img src="Images/arrow_left.gif" alt="img" />Application submission by CHA /Importer
                                for No Objection Certificate (NOC)
                            </td>
                            <td align="left" style="width: 50%;">
                                <img src="Images/arrow_left.gif" alt="img" />Online Payment of Fees for Testing
                                of Samples by CHA / Importer
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 50%;">
                                <img src="Images/arrow_left.gif" alt="img" />Assignment of FSSAI Inspector & Provide
                                Appointment for CHA / Importer
                            </td>
                            <td align="left" style="width: 50%;">
                                <img src="Images/arrow_left.gif" alt="img" />Field visit by the appointed FSSAI
                                Inspector for Physical Inspection & Collection of Sample(s)
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 50%;">
                                <img src="Images/arrow_left.gif" alt="img" />Selection of Laboratory for Testing
                                & Dispatching of Sample by FSSAI Authorized Officer
                            </td>
                            <td align="left" style="width: 50%;">
                                <img src="Images/arrow_left.gif" alt="img" />Reporting of Test Results by Laboratory
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 50%;">
                                <img src="Images/arrow_left.gif" alt="img" />Issue of No Objection Certificate (NOC)
                                / Reject Application by FSSAI Authorized Officer
                            </td>
                            <td align="left" style="width: 50%;">
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" align="left" style="width: 50%;">
                                <img src="Images/arrow_left.gif" alt="img" />To access this system, the CHA /Importer
                                need to register themselves online. On Approval of registration by FSSAI Authorized
                                Officer, the system would provide them an username & password.<br />
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;FSSAI Authorized Officer, Inspectors and Accredited
                                Laboratories need to logon with the username and password provided by FSSAI.
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" align="left" style="width: 50%;">
                                <img src="Images/arrow_left.gif" alt="img" />It is a web enabled system, hence can
                                be used 24* 7 by all the stakeholders. The stakeholders can access this online system
                                through any web browser.
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <br />
                                <br />
                                <br />
                                <center>
                                    <b>For any queries regarding the system please call FSSAI helpline number(s) between
                                        9:30am to 6pm on all working days. 011-65705552, 64672224. </b>
                                </center>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
