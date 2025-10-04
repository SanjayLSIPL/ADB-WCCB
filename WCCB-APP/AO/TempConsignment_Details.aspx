<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="TempConsignment_Details.aspx.cs" Inherits="TempConsignment_Details" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
       <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>

    <script src="../JS/Validations.js" type="text/javascript"></script>
  <%--  <script src="../Scripts/jquery-1.4.1.min.js" type="text/javascript"></script>--%>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>


    <table width="100%" style="padding-left:10px;">
                                <tr>
            <td colspan="12">
                &nbsp;&nbsp;
            </td>
        </tr>
             <tr>
            <td colspan="12">
                <b>Consignment Details</b>
            </td>
        </tr>
                <tr>
            <td style="width:250px;">
                Application File By :
            </td>
                    <td>
                <asp:RadioButtonList ID="rbtn_applicant" runat="server" RepeatDirection="Horizontal" OnSelectedIndexChanged="rbtn_applicant_SelectedIndexChanged" AutoPostBack="True">
                    <asp:ListItem Value="1" Text="CHA" Selected="True">
                        
                    </asp:ListItem>
                       <asp:ListItem Value="2" Text="Importer">
                        
                    </asp:ListItem>
                </asp:RadioButtonList>
<asp:HiddenField runat="server"
                                ID="Hdn_RefNo" Value="" Visible="false" />
            </td>
        </tr>

   
        <tr>
            <td style="height: 27px">
                IECODE :
            </td>
            <td style="height: 27px">
                <asp:TextBox ID="txtIE_Code" runat="server"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtIE_Code"
                    Display="Dynamic" Font-Size="X-Small" ValidationGroup="Add1" ErrorMessage="*"></asp:RequiredFieldValidator>
            </td>
        </tr>

        <tr id="trcha" runat="server">
            <td>
                CHA Licence :
            </td>
            <td>
                <asp:TextBox ID="txt_CHACode" runat="server"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txt_CHACode"
                    Display="Dynamic" Font-Size="X-Small" ValidationGroup="Add1" ErrorMessage="*"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td>
                Source Country :
            </td>
            <td>
                <asp:DropDownList ID="drp_Scountry" runat="server">
                </asp:DropDownList>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="drp_Scountry"
                    Display="Dynamic" Font-Size="X-Small" ValidationGroup="Add1" ErrorMessage="*"></asp:RequiredFieldValidator>
            </td>
        </tr>
          <tr>
            <td>
               Bill of Entry No. :
            </td>
            <td>
                <asp:TextBox ID="txtBoE" runat="server"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate="txtBoE"
                Display="Dynamic" Font-Size="X-Small" ValidationGroup="Add1" ErrorMessage="*"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator3" ValidationGroup="Add1"
                runat="server" ControlToValidate="txtBoE" ErrorMessage="Bill of Entry should be 7 numeric digits."
                Display="Dynamic" ValidationExpression="\d{7}" Width="60%" CssClass="Error"></asp:RegularExpressionValidator>
            </td>
        </tr>
               <tr>
            <td>
               BOE Date :
            </td>
            <td>
                   <asp:TextBox  ID="txtBOEDate" onkeypress="return false;" onpaste="return false;"
                                    onkeydown="return false;" runat="server" MaxLength="10"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtBOEDate"
                    Display="Dynamic" Font-Size="X-Small" ValidationGroup="Add1" ErrorMessage="*"></asp:RequiredFieldValidator>
                       <cc1:CalendarExtender ID="Calendar3" runat="server" Format="dd/MM/yyyy" TargetControlID="txtBOEDate"
                                     >
                                </cc1:CalendarExtender>
            </td>
        </tr>
        <tr>
            <td>
              IGM No. :
            </td>
            <td>
                   <asp:TextBox  ID="txtIGM" runat="server" MaxLength="10"></asp:TextBox>
                
            </td>
        </tr>
        <tr>
            <td>
            </td>
            <td colspan="6">
                <asp:Button ID="btnTempSubmit" runat="server" Text="Submit" Width="120px" ValidationGroup="Add1" OnClick="btnTempSubmit_Click"/>
            </td>
        </tr>
        <tr>
            <td>
            </td>
            <td colspan="10">
                <asp:Label ID="lblmsg1" ForeColor="Red" Font-Size="Small" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td colspan="12">
                &nbsp;&nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="12">
                &nbsp;&nbsp;
            </td>
             </tr>
            </table>
            <table ID="tblmain" runat="server"  width="100%">

            
       
            <tr>
            <td colspan="12">
               <hr />
            </td>
        </tr>
        <tr>
            <td colspan="12">
                <b>Consignment Details</b>
            </td>
        </tr>
        <tr>
            <td>
                IECODE :
            </td>
            <td>
                <asp:TextBox ID="txt_Iecode" runat="server"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvtxt_Iecode" runat="server" ControlToValidate="txt_Iecode"
                    Display="Dynamic" Font-Size="X-Small" ValidationGroup="Add" ErrorMessage="*"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td>
                HSCODE :
            </td>
            <td>
                <asp:TextBox ID="txt_HSCode" runat="server"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvtxt_HSCode" runat="server" ControlToValidate="txt_HSCode"
                    Display="Dynamic" Font-Size="X-Small" ValidationGroup="Add" ErrorMessage="*"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td>
                CHA_IECode :
            </td>
            <td>
                <asp:TextBox ID="txt_CHA" runat="server"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvtxt_CHA" runat="server" ControlToValidate="txt_CHA"
                    Display="Dynamic" Font-Size="X-Small" ValidationGroup="Add" ErrorMessage="*"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td>
                Source Country :
            </td>
            <td>
                <asp:DropDownList ID="ddl_source_country" runat="server">
                </asp:DropDownList>
                <asp:RequiredFieldValidator ID="rfvtxt_source_country" runat="server" ControlToValidate="ddl_source_country"
                    Display="Dynamic" Font-Size="X-Small" ValidationGroup="Add" ErrorMessage="*"></asp:RequiredFieldValidator>
            </td>
        </tr>
          <tr>
            <td>
                Manufacturer Name :
            </td>
            <td>
                <asp:TextBox ID="txtManf" runat="server"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtManf"
                    Display="Dynamic" Font-Size="X-Small" ValidationGroup="Add" ErrorMessage="*"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td>
            </td>
            <td colspan="6">
                <asp:Button ID="btn_submit" runat="server" Text="Submit" ValidationGroup="Add" OnClick="btn_submit_Click" />
            </td>
        </tr>
        <tr>
            <td>
            </td>
            <td colspan="10">
                <asp:Label ID="lblmsg" ForeColor="Red" Font-Size="Small" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td colspan="12">
                &nbsp;&nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="12">
                <hr />
            </td>
        </tr>
        <tr>
            <td colspan="12">
                <b>To Update the HSCode ,IECode &amp; Source Country</b></td>
        </tr>
        <tr>
            <td>
                Consignment ID :
            </td>
            <td>
                <asp:TextBox ID="txtupdate_consID" runat="server" AutoPostBack="true" OnTextChanged="txtupdate_consID_TextChanged"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvUpdate_consID" runat="server" ControlToValidate="txtupdate_consID"
                    Display="Dynamic" Font-Size="X-Small" ValidationGroup="Update" ErrorMessage="*"></asp:RequiredFieldValidator>
                <asp:Label ID="lblupdate_consID" runat="server" ForeColor="Red" Font-Size="X-Small"></asp:Label>
            </td>
        </tr>
        <tr>
            <td id="HSCode_Update" runat="server" visible="false">
                HSCode :
            </td>
            <td>
                <asp:DropDownList ID="ddlUpdate_HSCode" runat="server" Visible="false">
                </asp:DropDownList>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlUpdate_HSCode"
                    Display="Dynamic" Font-Size="X-Small" ValidationGroup="Update" ErrorMessage="*"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td>
                New HSCode :
            </td>
            <td>
                <asp:TextBox ID="txtUpdate_HSCode_New" runat="server"></asp:TextBox>
                <%--                <asp:RequiredFieldValidator ID="rfvUpdate_HSCode_New" runat="server" ControlToValidate="txtUpdate_HSCode_New"
                    Display="Dynamic" Font-Size="X-Small" ValidationGroup="Update" ErrorMessage="*"></asp:RequiredFieldValidator>--%>
            </td>
        </tr>
        <tr>
            <td>
                New IECode :
            </td>
            <td>
                <asp:TextBox ID="txtUpdate_IECode_New" runat="server"></asp:TextBox>
                <%--                <asp:RequiredFieldValidator ID="rfvUpdate_IECode_New" runat="server" ControlToValidate="txtUpdate_IECode_New"
                    Display="Dynamic" Font-Size="X-Small" ValidationGroup="Update" ErrorMessage="*"></asp:RequiredFieldValidator>--%>
            </td>
        </tr>
        <tr>
            <td>
                Source Counrty :
            </td>
            <td>
                <asp:DropDownList ID="ddlUpdate_Source_Country" runat="server">
                </asp:DropDownList>
                <asp:RequiredFieldValidator ID="rfvUpdate_Source_Country" runat="server" ControlToValidate="ddlUpdate_Source_Country"
                    Display="Dynamic" Font-Size="X-Small" ValidationGroup="Update" ErrorMessage="*"></asp:RequiredFieldValidator>
                <asp:Label ID="lblUpdate_Source_Country" runat="server" Visible="false"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
            </td>
            <td colspan="10">
                <asp:Button ID="btnUpdate_Submit" runat="server" Text="Submit" ValidationGroup="Update"
                    OnClick="btnUpdate_Submit_Click" Height="26px" />
            </td>
        </tr>
        <tr>
            <td>
            </td>
            <td colspan="10">
                <asp:Label ID="lblUpdate_msg" ForeColor="Red" Font-Size="Small" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td colspan="12">
                &nbsp;&nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="12">
                <hr />
            </td>
        </tr>
        <tr>
            <td colspan="12">
                <b>Samples Tested By Lab</b>
            </td>
        </tr>
        <tr>
            <td>
                Consignment ID :
            </td>
            <td>
                <asp:TextBox ID="txtlab_consID" runat="server" AutoPostBack="true" OnTextChanged="txtlab_consID_TextChanged"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvtxtlab_consID" runat="server" ControlToValidate="txtlab_consID"
                    Display="Dynamic" Font-Size="X-Small" ValidationGroup="Add_Lab" ErrorMessage="*"></asp:RequiredFieldValidator>
                <asp:Label ID="lbllab_consID" runat="server" ForeColor="Red" Font-Size="X-Small"></asp:Label>
            </td>
        </tr>
        <tr>
            <td id="hscode" runat="server" visible="false">
                HSCode :
            </td>
            <td>
                <asp:DropDownList ID="ddlLab_HSCode" runat="server" Visible="false">
                </asp:DropDownList>
                <asp:RequiredFieldValidator ID="rfvtxtLab_HSCode" runat="server" ControlToValidate="ddlLab_HSCode"
                    Display="Dynamic" Font-Size="X-Small" ValidationGroup="Add_Lab" ErrorMessage="*"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td>
                Sample Result :
            </td>
            <td>
                <asp:DropDownList ID="ddllab_result" runat="server">
                    <asp:ListItem Selected="True" Value="PASS" Text="PASS"></asp:ListItem>
                    <asp:ListItem Value="FAIL" Text="FAIL"></asp:ListItem>
                </asp:DropDownList>
                <asp:RequiredFieldValidator ID="rfvtxtlab_result" runat="server" ControlToValidate="ddllab_result"
                    Display="Dynamic" Font-Size="X-Small" ValidationGroup="Add_Lab" ErrorMessage="*"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td>
            </td>
            <td colspan="10">
                <asp:Button ID="btnLab_Submit" runat="server" Text="Submit" ValidationGroup="Add_Lab"
                    OnClick="btnLab_Submit_Click" />
            </td>
        </tr>
        <tr>
            <td>
            </td>
            <td colspan="10">
                <asp:Label ID="lblLab_msg" ForeColor="Red" Font-Size="Small" runat="server"></asp:Label>
            </td>
        </tr>
        </table>
    
</asp:Content>
