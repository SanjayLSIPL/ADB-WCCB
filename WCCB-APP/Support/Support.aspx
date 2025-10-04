<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="Support.aspx.cs" Inherits="Support_Support" Title="Untitled Page" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" Runat="Server">
  <style type="text/css">
        .highlight
        {
            text-decoration: none;
            font-weight: bold;
            color: black;
            background: #CDCD00;
        }
    </style>
<script type="text/javascript">
    function isCharKey(evt) {

        var keyEntry = (evt.which) ? evt.which : event.keyCode
        if (((keyEntry >= 65) && (keyEntry <= 90)) || ((keyEntry >= 97) && (keyEntry <= 122)) || (keyEntry == 32) || ((keyEntry > 31) && (keyEntry < 48 || keyEntry > 57)))
            return true;
        else
            return false;
    }
</script>
 
    <table width="100%">
<tr>
<td colspan="2">
<fieldset style="margin: 0;" runat="server" id="fld" class="login">
 <legend>SEARCH</legend>
 <table width="100%" cellpadding="0" cellspacing="0">
   <tr align="right">          
         <td colspan="2" align="right" style="border: 1px solid #C0C0C0">          
                  <table>   
                  <tr>      
 
           <td style="font-family: 'Trebuchet MS'; font-size: small; font-weight: bold">
                                    Search By :&nbsp;
                                </td>            
           <td style="vertical-align: middle;">
                                    <asp:DropDownList BackColor="#EBEBEB" runat="server" ID="ddl_type" Font-Bold="True"
                                        Font-Names="Trebuchet MS" Font-Size="Smaller" > 
                                         <asp:ListItem Text="Consignment ID" Value="CID"></asp:ListItem>                                       
                                        <asp:ListItem Text="Custom House Agent" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="Importer IE Code" Value="2"></asp:ListItem>                                                                             
                                        <asp:ListItem Text="Importer Name" Value="IMP"></asp:ListItem>
                                        <asp:ListItem Text="Source Country" Value="SRC"></asp:ListItem>
                                        <asp:ListItem Text="Product Name" Value="PRD"></asp:ListItem>
                                        <asp:ListItem Text="Product HS Code" Value="HSC"></asp:ListItem>
                                        <asp:ListItem Text="Bill Of Entry" Value="BOE"></asp:ListItem>                                        
                                    </asp:DropDownList>
                                </td>
           
           <td>
                                    <asp:TextBox runat="server" ID="txt_Search" CssClass="textEntry1"  ></asp:TextBox>
               <asp:RequiredFieldValidator ForeColor="Red" ControlToValidate="txt_Search" ValidationGroup="search" ID="RequiredFieldValidator1" runat="server" ErrorMessage="*"></asp:RequiredFieldValidator>  
               <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage="*" 
                                        ControlToValidate="txt_Search"  ValidationGroup="search"
                                        ValidationExpression="^[a-zA-Z0-9_\s]*$"></asp:RegularExpressionValidator>      
                                </td>             
           <td>
                                    <asp:Button ValidationGroup="search" runat="server" ID="btn_search" Width="60px" Text="Find" CssClass="button"
                                        OnClick="btn_search_Click" />
                                </td> 
           </tr>
                        </table>
                        </td>          
                        </tr>
     <tr>
            <td align="center" >
           
            <asp:Panel ID="pnl_search" runat="server" Visible="false">
             <br />
            <asp:Label runat="server"  ID="lblSearchresult" ForeColor="Black" Font-Bold="True" Font-Names="Tahoma"
                    Font-Size="Smaller"> </asp:Label>
                <fieldset style="margin: 0;" runat="server" id="Fieldset1" class="login">
                    <legend>Search Result</legend>
                    <table width="100%">
                        <tr id="TR_CHA" runat="server" visible="false">
                            <td align="center">
                                <asp:GridView ID="GVSearch_CHA" runat="server" AutoGenerateColumns="false" 
                                    CssClass="mGrid1" PagerStyle-CssClass="pgr"  AllowPaging="true" PageSize="10"
                                    Width="100%"   EmptyDataText="No Data Found" 
                                    onrowdatabound="GVSearch_CHA_RowDataBound" 
                                    onpageindexchanging="GVSearch_CHA_PageIndexChanging" 
                                    onrowcommand="GVSearch_CHA_RowCommand" 
                                    onrowediting="GVSearch_CHA_RowEditing"  
                                    >
                                    <Columns>
                                    <asp:TemplateField HeaderText="Sr No">
                                     <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                    </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Company Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCompany" runat="server"  Text='<%#Eval("ComapnyName") %>'> </asp:Label>
                                                
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Licence No.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLicenceno" runat="server" Text='<%# Highlight(Eval("CHA_LicenceNo").ToString()) %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Address">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAddress" runat="server" Text='<%#Eval("CHAAddress") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                         <asp:TemplateField HeaderText="Approved On">
                                            <ItemTemplate>
                                                <asp:Label ID="lblApprovedon" runat="server" Text='<%#Eval("AOApprovedOn") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField> 
                                        <asp:TemplateField HeaderText="Account Status">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStatus" runat="server" Text='<%#Eval("status") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>                
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate >
                                                <asp:LinkButton ID="lnkView" CommandName="View" runat="server" Text="View" CommandArgument='<%#Eval("CHA_LicenceNo") %>'
                                                    Font-Bold="True" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Small"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <PagerStyle HorizontalAlign="Right" />
                                </asp:GridView>
                            </td>
                            
                        </tr>
                        <tr id="TR_IMPORTER" visible="false" runat="server">
                          <td align="center">
                                <asp:GridView ID="GV_IMPORETR" runat="server" AutoGenerateColumns="false" 
                                    CssClass="mGrid1" PagerStyle-CssClass="pgr"  EmptyDataText="No Data Found"
                                    Width="100%" onrowcommand="GV_IMPORETR_RowCommand" 
                                    onrowdatabound="GV_IMPORETR_RowDataBound"  AllowPaging="true" PageSize="10"
                                    onrowediting="GV_IMPORETR_RowEditing" onpageindexchanging="GV_IMPORETR_PageIndexChanging" 
                                         >
                                    <Columns>
                                    
                                     <asp:TemplateField HeaderText="Sr No">
                                     <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                                    </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Company Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCompany" runat="server"  Text='<%#Eval("ComapnyName") %>'> </asp:Label>
                                                
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="IECODE">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLicenceno" runat="server" Text='<%# Highlight(Eval("IECODE").ToString()) %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Address">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAddress" runat="server" Text='<%#Eval("ImpAddress") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>                                                    
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate >
                                                <asp:LinkButton ID="lnkView" CommandName="View" runat="server" Text="View" CommandArgument='<%#Eval("IECODE") %>'
                                                    Font-Bold="True" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Small"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <PagerStyle HorizontalAlign="Right" />
                                </asp:GridView>
                            </td>
                        </tr>
                        <tr id="TR_GRIDALL" runat="server" visible="false">
                        <td align="center">
                          <asp:GridView runat="server" Width="100%" PagerSettings-Position="Bottom" EmptyDataText="No Records Founds Matching To Your Query..."
                PageSize="10" PagerStyle-HorizontalAlign="Right" PagerStyle-CssClass="pgr" ID="grd_Search"
                AllowPaging="True" AutoGenerateColumns="False" CssClass="mGrid1"  onpageindexchanging="grd_Search_PageIndexChanging"
                                ondatabound="grd_Search_DataBound" >
                <Columns>
                    <asp:TemplateField HeaderText="Sr No">
                        <ItemTemplate>
                            <asp:Label ID="Label8" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="3%" />
                        <ItemStyle HorizontalAlign="Center" Width="3%" />
                    </asp:TemplateField>
                   <asp:TemplateField HeaderText="Consignment ID">
                        <ItemTemplate>
                            <asp:Label ID="CID" Text='<%# Highlight(Eval("CID").ToString()) %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Bill Of Entry">
                        <ItemTemplate>
                            <asp:Label ID="BOE" Text='<%# Highlight(Eval("BOE").ToString()) %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="9%" />
                        <ItemStyle HorizontalAlign="Center" Width="9%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Importer">
                        <ItemTemplate>
                            <asp:Label ID="IMP" Text='<%# Highlight(Eval("IMP").ToString()) %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Exporting Country">
                        <ItemTemplate>
                            <asp:Label ID="CNT" Text='<%# Highlight(Eval("CNT").ToString()) %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="8%" />
                        <ItemStyle HorizontalAlign="Center" Width="8%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Applicant">
                        <ItemTemplate>
                            <asp:Label ID="CHA" Text='<%# Highlight(Eval("APLCNT").ToString()) %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Product(s)">
                        <ItemTemplate>
                            <asp:Label ID="PRD" Text='<%# Highlight(Eval("PRD").ToString()) %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Left" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <asp:Label ID="STT" Text='<%# Highlight(Eval("STT").ToString()) %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Action">
                        <ItemTemplate>
                            <asp:HiddenField runat="server" ID="ConID" Value='<%#Eval("C") %>' />
                            <asp:LinkButton runat="server" ID="lnk_ViewApps" OnClick="lnk_ViewApps_Click"  Font-Bold="true"
                                Font-Names="tahoma" Font-Size="Small" Text="View Application"></asp:LinkButton>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="8%" />
                        <ItemStyle HorizontalAlign="Center" Width="8%" />
                    </asp:TemplateField>
                </Columns>
                <PagerStyle HorizontalAlign="Right" CssClass="pgr"></PagerStyle>
            </asp:GridView>
                        </td>
                        </tr>
                           <tr>
            <td>
                <div align="center" style="width: 100%;">
                    <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399;
                        background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                        font-weight: bold; color: #CC0066;">
                        <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                    </div>
                </div>
            </td>
        </tr>
                    </table>
                </fieldset>
            </asp:Panel>
            </td>
        </tr>
 </table>
</fieldset>
</td>
</tr>

</table>
</asp:Content>

