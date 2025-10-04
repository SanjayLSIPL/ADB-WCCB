<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="Support_Cha.aspx.cs" Inherits="Support_Support_Cha" Title="Untitled Page" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" Runat="Server">

    <script src="../JS/encmd5.js" type="text/javascript"></script>

    <script src="../JS/JScript.js" type="text/javascript"></script>
    <asp:HiddenField ID="hdnMasterPort" runat="server" />
    <asp:HiddenField ID="hdn_pwd" runat="server" />
      <asp:HiddenField ID="txtpwd" runat="server" />
    <input type="hidden" name="challenge" value="$$CHALLENGE" />
      <input id="fssai" runat="server" type="hidden" />
<table width="100%">
        <tr>
            <td colspan="2">
                <fieldset style="margin: 0;" runat="server" id="fld" class="login">
                    <legend>CUSTOM HOUSE AGENT'S BASIC INFORMATION</legend>
                    <table width="100%" cellpadding="0" cellspacing="0">
                        <tr align="right">
                            <td style="border: 1px solid #C0C0C0;  text-align: left;
                                padding-left: 5px; width: 25%;" class="bold">
                              
                                 Licence No.
                            </td>
                            <td align="left" style="  text-align: left;
                                border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px; width: 25%;">
                                   <asp:Label ID="lblLicenceno" runat="server"   ></asp:Label>
                          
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
                                Address
                            </td>
                            <td align="left" style="  text-align: left;
                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px"  >
                                <asp:Label ID="lblAddress"  runat="server" ></asp:Label>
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
                                Account Status
                            </td>
                            <td align="left" style="  text-align: left;
                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                <asp:Label ID="lblStatus" runat="server"   ></asp:Label>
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
                       
                           <tr align="right">
                            <td style="border-left: 1px solid #C0C0C0; border-right: 1px solid #C0C0C0; border-top: 1px none #C0C0C0; border-bottom: 1px solid #C0C0C0;   text-align: left; padding-left: 5px; height: 17px;"  class="bold">
                               Registered On
                            </td>
                            <td align="left" style="border-left: 1px none #C0C0C0; border-right: 1px solid #C0C0C0; border-top: 1px none #C0C0C0; border-bottom: 1px solid #C0C0C0;   text-align: left;
                                padding-left: 5px; height: 17px;">
                               <asp:Label ID="lblCreatedOn" runat="server"   ></asp:Label>
                            </td>
                            <td  class="bold" style="border-left: 1px none #C0C0C0; border-right: 1px solid #C0C0C0; border-top: 1px none #C0C0C0; border-bottom: 1px solid #C0C0C0;   text-align: left; padding-left: 5px; height: 17px;">
                               Approved On
                            </td>
                            <td align="left" style="border-left: 1px none #C0C0C0; border-right: 1px solid #C0C0C0; border-top: 1px none #C0C0C0; border-bottom: 1px solid #C0C0C0;   text-align: left;
                                padding-left: 5px; height: 17px;">
                              <asp:Label ID="lblApprovedon" runat="server"   ></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                  text-align: left; padding-left: 5px;"
                                align="right" id="Tr_cnf" runat="server"  class="bold">
                                AO Remark
                            </td>
                            <td colspan="3" id="Tr_cnfpwd"  align="left"  runat="server" style=" 
                                text-align: left; border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                               <asp:Label ID="lblRemark" runat="server"   ></asp:Label>
                            </td>
                            <%--<td id="Tr_Free" runat="server" colspan="2" style="border-style: none solid solid none;
                                border-width: 1px; border-color: #C0C0C0">
                                &nbsp;
                            </td>--%>
                        </tr>  
                         
                       
                    </table>
                </fieldset>
            </td>
        </tr>
    <tr>
            <td colspan="2">
                <fieldset style="margin: 0;" runat="server" id="Fieldset4" class="login">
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
            <td colspan="2" runat="server" id="TR_CONTACT">
                <fieldset style="margin: 0;" runat="server" id="Fieldset1" class="login">
                    <legend>CUSTOM HOUSE AGENT'S CONTACT DETAILS</legend>
                    <table width="100%" cellpadding="0" cellspacing="0">
                        <tr align="right">
                            <td style="border: 1px solid #C0C0C0;   text-align: left;
                                padding-left: 5px; width: 25%;" class="bold">
                              
                                 Mobile No.
                            </td>
                            <td align="left" style="  text-align: left;
                                border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px; width: 25%;">
                                <asp:Label runat="server" ID="lblMobile" ></asp:Label>
                                <asp:TextBox ID="txtMobile" MaxLength="10" Visible="false" runat="server" Width="90%"></asp:TextBox>
                                  <asp:RegularExpressionValidator Display="None" ID="REG6" runat="server" ErrorMessage="Correct Mobile number " ValidationExpression="\d{10}" ControlToValidate="txtMobile" ValidationGroup="contact" ></asp:RegularExpressionValidator>
                                </td>
                            <td style="border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                  text-align: left; padding-left: 5px;
                                width: 25%;" class="bold">
                                Phone No.
                            </td>
                            <td align="left" style="  text-align: left;
                                border-style: solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px; width: 25%;">
                                <asp:Label runat="server" ID="lblphonestd"></asp:Label>
                                <asp:Label runat="server" ID="lblPhone"></asp:Label>
                               <asp:TextBox ID="txtPhoneStd" MaxLength="6" Visible="false" runat="server" Width="23%"></asp:TextBox>
                                  <asp:RegularExpressionValidator Display="None" ID="REG2" runat="server" ErrorMessage="Phone number" ValidationExpression="^[0-9]+$" ControlToValidate="txtPhoneStd" ValidationGroup="contact"></asp:RegularExpressionValidator>  
                             
                               <asp:TextBox ID="txtPhone" MaxLength="11" runat="server" Visible="false" Width="65%"></asp:TextBox>
                                <asp:RegularExpressionValidator Display="None" ID="REG3" runat="server" ErrorMessage="Phone number" ValidationExpression="^[0-9]+$" ControlToValidate="txtPhone" ValidationGroup="contact" ></asp:RegularExpressionValidator>
                               </td>
                        </tr>
                        <tr align="right">
                            <td style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                  text-align: left; padding-left: 5px;" class="bold">
                                Fax No.
                            </td>
                            <td align="left" style="  text-align: left;
                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                  <asp:Label ID="lblfaxstd" runat="server"></asp:Label>
                                <asp:Label ID="lblFax" runat="server"></asp:Label>
                                 <asp:TextBox ID="txtFaxStd" MaxLength="7" Visible="false" runat="server" Width="23%"></asp:TextBox>
                                   <asp:RegularExpressionValidator Display="None" ID="REG4" runat="server" ErrorMessage="Fax number" ValidationExpression="^[0-9]+$" ControlToValidate="txtFaxStd" ValidationGroup="contact"></asp:RegularExpressionValidator>  
                          
                               <asp:TextBox ID="txtFax" MaxLength="11" Visible="false" runat="server" Width="65%"></asp:TextBox>
                                <asp:RegularExpressionValidator Display="None" ID="REG5" runat="server" ErrorMessage="Fax number" ValidationExpression="^[0-9]+$" ControlToValidate="txtFax" ValidationGroup="contact" ></asp:RegularExpressionValidator>
                                 
                               </td>
                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                  text-align: left; padding-left: 5px;" class="bold">
                                Email
                            </td>
                            <td align="left" style="  text-align: left;
                                border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                <asp:Label runat="server" ID="lblemail"></asp:Label>
                               <asp:TextBox ID="txtEmail" Visible="false" runat="server" Width="90%" ></asp:TextBox>
                                <asp:RequiredFieldValidator Display="None" ID="REQ1" runat="server" ErrorMessage="Email ID" ControlToValidate="txtEmail" ValidationGroup="contact"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator Display="None" ID="REG1" runat="server" 
                                    ErrorMessage="Correct Email ID" ControlToValidate="txtEmail" ValidationGroup="Contact" 
                                    ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                        </td>
                       </tr> 
                          <tr>
                            <td colspan="4" align="center" style="border-style: none solid solid solid; border-width: 1px;
                                border-color: #C0C0C0;   text-align: center">
                                <div align="center" runat="server" id="DIV_ER" visible="false" style="border: 1px solid #FF3399;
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
                                   Text="Update Contact" onclick="btnUpdate_Click" ValidationGroup="contact"></asp:Button>                              
                            </td>
                        </tr>
                       </table>                  
                   </fieldset>
                   </td>
                   </tr>
           <tr>
            <td colspan="4" runat="server" id="TR_PORT">
                <fieldset style="margin: 0;" runat="server" id="Fieldset2" class="login">
                    <legend>PORTS ASSOCIATED To CUSTOM HOUSE AGENT'S ACCOUNT</legend>
                    <table width="100%" cellpadding="0" cellspacing="0">
                         <tr>
                         <td style="border-style: Solid solid solid solid; border-width: 1px; border-color: #C0C0C0;
                                  text-align: left; padding-left: 5px;"
                                align="right" id="Td1" runat="server" width="25%" class="bold">
                             Active Ports
                            </td>
                            <td colspan="3" id="Td2"  align="left"  runat="server" style=" 
                                text-align: left; border-style: Solid solid solid none; border-width: 1px; border-color: #C0C0C0;
                                padding-left: 5px">
                                <asp:CheckBoxList ID="chkPort" runat="server" RepeatColumns="4"  
                                     
                                    RepeatDirection="Horizontal" TextAlign="Left" AutoPostBack="True" 
                                    onselectedindexchanged="chkPort_SelectedIndexChanged" >
                                </asp:CheckBoxList>
                                <br />
                                <asp:Label ID="lblMsg" runat="server" Text="* Master Port Can not be changed."  Visible="false"  ForeColor="red" Font-Size="Smaller"></asp:Label> 
                            </td>
                        </tr>           
                                
                    </table>
                </fieldset>
            </td>
        </tr>
          <tr>
            <td colspan="4" runat="server" id="TR_EMAIL">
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
                                    Width="200px" onclick="btnEmail_Click" OnClientClick="return convertTomd5_support();"  ></asp:Button>  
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
</asp:Content>

