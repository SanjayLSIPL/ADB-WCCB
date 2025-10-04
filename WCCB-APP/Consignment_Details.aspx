<%@ Page Title="" Language="C#" MasterPageFile="~/SiteOuter.master" AutoEventWireup="true"
    CodeFile="Consignment_Details.aspx.cs" Inherits="Consignment_Details" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <table width="100%">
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
