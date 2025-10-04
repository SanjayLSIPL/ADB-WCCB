<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="Support_Importer.aspx.cs" Inherits="Support_Support_Importer" Title="Untitled Page" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" Runat="Server">

    <script src="../JS/encmd5.js" type="text/javascript"></script>

    <script src="../JS/JScript.js" type="text/javascript"></script>
 <asp:HiddenField ID="hdn_pwd" runat="server" />
      <asp:HiddenField ID="txtpwd" runat="server" />
    <input type="hidden" name="challenge" value="$$CHALLENGE" />
      <input id="fssai" runat="server" type="hidden" />
<table width="100%">
        <tr>
            <td colspan="2">
                <fieldset style="margin: 0;" runat="server" id="fld" class="login">
                    <legend>IMPORTER'S BASIC INFORMATION</legend>
                    <table width="100%" cellpadding="0" cellspacing="0">
                        <tr align="right">
                            <td style="border: 1px solid #C0C0C0;  text-align: left;
                                padding-left: 5px; width: 25%;" class="bold">
                              
                                IECODE
                            </td>
                            <td align="left" style="  text-align: left;
                                border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px; width: 25%;">
                                   <asp:Label ID="lblIECODE" runat="server"   ></asp:Label>
                          
                            </td>
                            <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                  text-align: left; padding-left: 5px;
                                width: 25%;"  class="bold">
                                Company Name
                            </td>
                            <td align="left" style="  text-align: left;
                                border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px; width: 25%;">
                                  <asp:Label ID="lblCompany" runat="server"   ></asp:Label>
                            </td>
                        </tr>
                        <tr align="right">
                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                  text-align: left; padding-left: 5px;"  class="bold">
                                Importer's Name
                            </td>
                            <td align="left" style="  text-align: left;
                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px"  >
                                <asp:Label runat="server" ID="lblImpname"></asp:Label>
                              </td>
                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                  text-align: left; padding-left: 5px;"  class="bold">
                                City
                            </td>
                            <td align="left" style="  text-align: left;
                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                <asp:Label ID="lblCity" runat="server"  ></asp:Label></td>
                        </tr>
                        <tr align="right">
                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                  text-align: left; padding-left: 5px;"  class="bold">
                                State
                            </td>
                            <td align="left" style="  text-align: left;
                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                 <asp:Label ID="lblState" runat="server"  ></asp:Label></td>
                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                  text-align: left; padding-left: 5px;"  class="bold">
                               Address
                            </td>
                            <td align="left" style="  text-align: left;
                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                
                                <asp:Label ID="lblAddress"  runat="server" ></asp:Label>
                                
                            </td>
                        </tr>
                        <tr align="right">
                            <td style="border-left: 1px solid #C0C0C0; border-right: 1px solid #C0C0C0; border-top: 1px none #C0C0C0; border-bottom: 1px solid #C0C0C0;   text-align: left; padding-left: 5px; height: 17px;"  class="bold">
                                Date of Issue
                            </td>
                            <td align="left" style="border-left: 1px none #C0C0C0; border-right: 1px solid #C0C0C0; border-top: 1px none #C0C0C0; border-bottom: 1px solid #C0C0C0;   text-align: left;
                                padding-left: 5px; height: 17px;">
                               <asp:Label ID="lblIssue" runat="server"   ></asp:Label>
                            </td>
                            <td  class="bold" style="border-left: 1px none #C0C0C0; border-right: 1px solid #C0C0C0; border-top: 1px none #C0C0C0; border-bottom: 1px solid #C0C0C0;   text-align: left; padding-left: 5px; height: 17px;">
                                Valid Till
                            </td>
                            <td align="left" style="border-left: 1px none #C0C0C0; border-right: 1px solid #C0C0C0; border-top: 1px none #C0C0C0; border-bottom: 1px solid #C0C0C0;   text-align: left;
                                padding-left: 5px; height: 17px;">
                              <asp:Label ID="lblValidupto" runat="server"   ></asp:Label>
                            </td>
                        </tr>    
                    </table>
                </fieldset>
            </td>
        </tr>
         <tr>
            <td colspan="2">
                <fieldset style="margin: 0;" runat="server" id="Fieldset2" class="login">
                    <legend>SECURITY SECTION</legend>
                    <table width="100%" cellpadding="0" cellspacing="0">
                        <tr align="right">
                            <td style="border: 1px solid #C0C0C0;  text-align: left;
                                padding-left: 5px; width: 25%;" class="bold">
                              
                                USER ID
                            </td>
                            <td align="left" style="  text-align: left;
                                border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px; width: 25%;">
                                   <asp:Label ID="lblUserId" runat="server"   ></asp:Label>
                          
                            </td>
                            <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                  text-align: left; padding-left: 5px;
                                width: 25%;"  class="bold">
                                PASSWORD
                            </td>
                            <td align="left" style="  text-align: left;
                                border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px; width: 25%;">
                                  <asp:Label ID="lblPass" runat="server"   ></asp:Label>
                            </td>
                        </tr>
                        <tr align="right">
                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                  text-align: left; padding-left: 5px;"  class="bold">
                             SECURITY QUESTION
                            </td>
                            <td align="left" style="  text-align: left;
                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px"  >
                                <asp:Label runat="server" ID="lblSecurityQue"></asp:Label>
                              </td>
                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                  text-align: left; padding-left: 5px;"  class="bold">
                                 SECURITY ANSWER
                            </td>
                            <td align="left" style="  text-align: left;
                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                <asp:Label ID="lblSecurityAns" runat="server"  ></asp:Label></td>
                        </tr>
                        <tr align="right">
                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                  text-align: left; padding-left: 5px;"  class="bold">
                                ACTIVE FLAG
                            </td>
                            <td align="left" style="  text-align: left;
                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                 <asp:Label ID="lblActiveFlag" runat="server"  ></asp:Label></td>
                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                  text-align: left; padding-left: 5px;"  class="bold">
                               USER TYPE
                            </td>
                            <td align="left" style="  text-align: left;
                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                
                                <asp:Label ID="lblUserType"  runat="server" ></asp:Label>
                                
                            </td>
                        </tr>
                            
                    </table>
                </fieldset>
            </td>
        </tr>
          <tr>
            <td colspan="2">
                <fieldset style="margin: 0;" runat="server" id="Fieldset1" class="login">
                    <legend>IMPORTER'S CONTACT DETAILS</legend>
                    <table width="100%" cellpadding="0" cellspacing="0">
                        <tr align="right">
                            <td style="border: 1px solid #C0C0C0;   text-align: left;
                                padding-left: 5px; width: 25%;" class="bold">
                              
                                 Mobile No.
                            </td>
                            <td align="left" style="  text-align: left;
                                border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px; width: 25%;">
                                <asp:Label runat="server" ID="lblMobile"></asp:Label>
                               
                                <asp:TextBox ID="txtMobile" MaxLength="10" Visible="false" runat="server" Width="200px"></asp:TextBox>
                                  <asp:RegularExpressionValidator Display="None" ID="REG6" runat="server"  ErrorMessage="Mobile Number" ValidationExpression="\d{10}" ControlToValidate="txtMobile" ValidationGroup="contact" ></asp:RegularExpressionValidator>
                                </td>
                            <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                  text-align: left; padding-left: 5px;
                                width: 25%;" class="bold">
                                Phone No.
                            </td>
                            <td align="left" style="  text-align: left;
                                border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px; width: 25%;">
                                <asp:Label ID="lblPhonestd" runat="server"></asp:Label>
                                <asp:Label ID="lblPhone" runat="server"></asp:Label> 
                               <asp:TextBox ID="txtPhoneStd" MaxLength="7" Visible="false" runat="server" Width="20%"></asp:TextBox>
                                  <asp:RegularExpressionValidator Display="None" ID="REG2" runat="server" ErrorMessage="Correct Phone Number" ValidationExpression="^[0-9]+$" ControlToValidate="txtPhoneStd" ValidationGroup="contact"></asp:RegularExpressionValidator>  
                             
                               <asp:TextBox ID="txtPhone" MaxLength="11" Visible="false" runat="server" Width="65%"></asp:TextBox>
                                <asp:RegularExpressionValidator Display="None" ID="REG3" runat="server" ErrorMessage="Correct phone Number" ValidationExpression="^[0-9]+$" ControlToValidate="txtPhone" ValidationGroup="contact" ></asp:RegularExpressionValidator>
                               </td>
                        </tr>
                        <tr align="right">
                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                  text-align: left; padding-left: 5px;" class="bold">
                                Email
                            </td>
                            <td colspan="3" align="left" style="  text-align: left;
                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                <asp:Label runat="server" ID="lblEmail"></asp:Label>
                               <asp:TextBox Visible="false" ID="txtEmail" runat="server" Width="200px" ></asp:TextBox>
                                <asp:RequiredFieldValidator Display="None" ID="REQ1" runat="server" ErrorMessage="Email address" ControlToValidate="txtEmail" ValidationGroup="contact"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator Display="None" ID="REG1" runat="server" 
                                    ErrorMessage="Correct Email Address" ControlToValidate="txtEmail" ValidationGroup="Contact" 
                                    ValidationExpression="^[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,4}$"></asp:RegularExpressionValidator>
                               </td>                           
                           
                       </tr> 
                          <tr>
                            <td colspan="4" align="center" style="border-style: none solid solid solid; border-width: 1px;
                                border-color: #C0C0C0;   text-align: center">
                                <div align="center" runat="server" id="DIV_ER" visible="true" style="border: 1px solid #FF3399;
                                    height: 15px; background-color: #FFCCFF; width: 95%;  font-size: smaller;
                                     color: #CC0066;">
                                    <asp:Label ID="lbl_Error" runat="server" Width="500px"></asp:Label></div>
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="DIV_SC" visible="false" style="border: 1px solid #006600;
                                        background-color: #C1FFC1; width: 95%; height: 20px;  font-size: smaller;
                                         color: #006400;">
                                        <asp:Label runat="server" ID="lbl_Success"  Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                            </td>
                        </tr> 
                         <tr>
                            <td colspan="4" align="center" style="  border-style: none solid solid solid;
                                border-width: 1px; border-color: #C0C0C0">
                                 <asp:ValidationSummary ID="ValidationSummary1" runat="server" HeaderText="The following field(s) are required: -"
                                    ValidationGroup="contact" ShowMessageBox="false" ShowSummary="true" />
                                 <asp:Button ID="btnEdit" runat="server" CssClass="button" Text="Edit Contact"
                                    Width="100px" onclick="btnEdit_Click"  ></asp:Button>&nbsp;&nbsp;&nbsp;
                                <asp:Button ID="btnUpdate" runat="server" CssClass="button" Visible="false"
                                   Text="Update Contact"  ValidationGroup="contact" onclick="btnUpdate_Click"></asp:Button>                              
                            </td>
                        </tr>
                            <tr>
            <td colspan="4">
                <fieldset style="margin: 0;" runat="server" id="Fieldset3" class="login">
                    <legend>PASSWORD RESET OPTIONS</legend>
                    <table width="100%" cellpadding="0" cellspacing="0">
                       <tr align="right">
                            <td style="border: 1px solid #C0C0C0;   text-align: left;
                                padding-left: 5px; width: 25%; height: 18px;" class="bold">
                              
                                 Licence No.
                            </td>
                            <td colspan="3" align="left" style="border-left: 1px none #C0C0C0; border-right: 1px solid #C0C0C0; border-top: 1px solid #C0C0C0; border-bottom: 1px solid #C0C0C0;   text-align: left;
                                padding-left: 5px; width: 75%; height: 18px;">
                                   <asp:Label ID="lblLicence_Pass" runat="server"   ></asp:Label>
                          
                            </td>
                            
                       
                        </tr>
                        <tr align="right">
                            <td colspan="4"   style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                  text-align: center; padding-left: 5px;">
                               <asp:Button ID="btnEmail" runat="server" CssClass="button" Text="Click Here to Reset Password"
                                    Width="200px"  OnClientClick="return convertTomd5_support();" 
                                    onclick="btnEmail_Click"  ></asp:Button>  
                            </td>
                            
                        </tr>
                          <tr>
                            <td colspan="4" align="center" style="border-style: none solid solid solid; border-width: 1px;
                                border-color: #C0C0C0;   text-align: center">
                                <div align="center" runat="server" id="DIV1" visible="false" style="border: 1px solid #FF3399;
                                    height: 15px; background-color: #FFCCFF; width: 95%;  font-size: smaller;
                                     color: #CC0066;">
                                    <asp:Label ID="lbl_email_fl" runat="server" Width="500px"></asp:Label></div>
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="DIV2" visible="false" style="border: 1px solid #006600;
                                        background-color: #C1FFC1; width: 95%; height: 20px;  font-size: smaller;
                                         color: #006400;">
                                        <asp:Label runat="server" ID="lblEmail_Su"  Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                            </td>
                        </tr>        
                                
                    </table>
                </fieldset>
            </td>
        </tr>
                       </table>                  
                   </fieldset>
                   </td>
                   </tr>
        </table>
</asp:Content>

