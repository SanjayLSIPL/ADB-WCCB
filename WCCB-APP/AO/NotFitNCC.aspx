<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="NotFitNCC.aspx.cs" Inherits="AO_NotFitNCC" %>
<%@ Register Src="~/UserControl/SampDtlCFSLocWise.ascx" TagName="Samp" TagPrefix="UCDtl" %>
<%@ Register Src="~/UserControl/ProducDtlsCFSLocWise.ascx" TagName="Prd" TagPrefix="UCDtl" %>
<%@ Register Src="~/UserControl/LabDeatial.ascx" TagName="Lab" TagPrefix="LabDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
   <%-- <script type="text/javascript" src="../JS/jquery.js"></script>--%>
     <script type="text/javascript" src="../CSS/HomeCSS/js/jquery-3.6.0.min.js"></script>
    
     <asp:ScriptManager runat="server" ID="scr">
                </asp:ScriptManager>
    
    <table width="100%">
        <tr>
            <td>
                <fieldset runat="server" id="Fieldset2" class="login" align="center">
                    <legend>Commodity Importer Detail(s)</legend>
                    <table width="100%" class="imagetable">
                        <tr>
                            <td align="left" style="width: 25%;" class="bold">
                                Container Nos
                            </td>
                            <td align="left" Style="word-wrap: normal; word-break: break-all; width:25%;">
                                <asp:Label ID="lbl_VesselName" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; height: 25px; font-weight: bold;">
                                Custom House Agent Name
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_ChaName" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr class="row2">
                            <td align="left" style="width: 25%; font-weight: bold;">
                                IE Code
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_IECode" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Importer Name
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_ImporterName" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Consignment ID
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_AppNo" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Applied On Date
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_AppDT" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr class="row2">
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Bill Of Entry No
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_BOE" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Bill Of Entry Date
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lbl_BOEDate" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Import Type
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblImpType" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%;">
                            </td>
                            <td align="left" style="width: 25%;">
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <fieldset runat="server" id="Fieldset1" class="login">
                    <legend>Inspector Assigned Details</legend>
                    <table width="100%" class="imagetable">
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Inspection Officer
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblInsOfficer" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; height: 25px; font-weight: bold;">
                                Inspection Date
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblAppointed" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Inspection Time From
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblAppointmentTime" runat="server"></asp:Label>
                            </td>
                            <td align="left" style="width: 25%; font-weight: bold;">
                                Inspection Time To
                            </td>
                            <td align="left" style="width: 25%;">
                                <asp:Label ID="lblAppointmentTimeTo" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <fieldset>
                    <legend>Proudct Details</legend>
                    <table width="100%">
                        <tr>
                            <td>
                                <%-- <UCDtl:Prd ID="PrdDtl" runat="server" />--%>
                                <asp:GridView Width="100%" runat="server" ID="grd_Products" AutoGenerateColumns="False" OnRowDataBound="gvProducts_RowDataBound"
                                    CssClass="mGrid1">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr No">
                                            <ItemTemplate>
                                                <asp:Label ID="Label1" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                            <ItemStyle HorizontalAlign="Center" Width="5%" />
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Products Description" DataField="PRD">
                                            <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                            <ItemStyle HorizontalAlign="Left" Width="20%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Manufacturer" DataField="MNF">
                                            <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                            <ItemStyle HorizontalAlign="Center" Width="12%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Exporter" DataField="ExpDtl">
                                            <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                            <ItemStyle HorizontalAlign="Center" Width="12%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Quantity" DataField="QT">
                                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Units" DataField="UNIT">
                                            <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                            <ItemStyle HorizontalAlign="Center" Width="7%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Invoice Value" DataField="INV">
                                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Container IDs" DataField="CNT">
                                            <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                            <ItemStyle HorizontalAlign="Center" Width="13%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="CFS Location" DataField="CFS">
                                            <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                            <ItemStyle HorizontalAlign="Center" Width="12%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="No. of Packages" DataField="PKGN">
                                            <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                            <ItemStyle HorizontalAlign="Center" Width="12%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Type of Package" DataField="PKGT">
                                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Country of Origin" DataField="COPM">
                                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:BoundField>
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <fieldset>
                    <legend>Sample Details</legend>
                    <table width="100%">
                        <tr>
                            <td>
                                <%--<UCDtl:Samp ID="SampDtl" runat="server" />--%>
                                <asp:GridView ID="gvSampleDetails" runat="server" Width="100%" AllowPaging="false"
                                    PageSize="200" ShowFooter="false" AutoGenerateColumns="false" CssClass="mGrid1" OnRowDataBound="gvSampleDetails_RowDataBound">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="5%" Height="25px" />
                                            <ItemStyle HorizontalAlign="Center" Width="5%" Height="25px" />
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="SamID" ItemStyle-Width="24%" HeaderStyle-Width="24%" ItemStyle-HorizontalAlign="center"
                                            HeaderStyle-HorizontalAlign="center" HeaderText="Sample ID" />
                                        <asp:BoundField DataField="DESC" ItemStyle-Width="24%" HeaderStyle-Width="24%" ItemStyle-Wrap="true"
                                            ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="center" HeaderText="Description" />
                                        <asp:BoundField DataField="HS" ItemStyle-Width="23%" HeaderStyle-Width="23%" ItemStyle-Wrap="true"
                                            ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="center" HeaderText="HS Code" />
                                        <asp:BoundField DataField="Container" ItemStyle-HorizontalAlign="center" ItemStyle-Width="24%"
                                            HeaderStyle-Width="24%" HeaderStyle-HorizontalAlign="center" HeaderText="Container Number(s)" />
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </fieldset>
                     <fieldset>
                    <legend>Lab Details</legend>
                    <table width="100%">
                             <tr>
                              <td style="width: 100%;">
                               <LabDetails:Lab runat="server" id="labb"></LabDetails:Lab>
                            </td>
                          </tr>
                     </table>
                </fieldset>
               <fieldset>
                    <legend>Remarks</legend>
                    <table width="100%">
                        <tr>
                            <td>
                                <asp:TextBox CssClass="textEntry" runat="server" ID="txt_Remarks" Width="100%" Height="30px"
                                    TextMode="MultiLine"></asp:TextBox>
                            </td>
                        </tr>
                         <tr>
                            <td colspan="4" style="border-style: none solid solid solid; border-width: 1px; border-color: #C0C0C0">
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="ER" visible="false" style="border: 1px solid #FF3399;
                                        background-color: #FFCCFF; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #CC0066;">
                                        <asp:Label runat="server" ID="lbl_ER" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                                <div align="center" style="width: 100%;">
                                    <div align="center" runat="server" id="SC_DIV" visible="false" style="border: 1px solid #006600;
                                        background-color: #66FF66; width: 95%; height: 20px; font-family: Tahoma; font-size: smaller;
                                        font-weight: bold; color: #003300;">
                                        <asp:Label runat="server" ID="lbl_Success" Font-Names="tahoma" Font-Bold="True" Font-Size="9pt"></asp:Label>
                                    </div>
                                </div>
                            </td>
                        </tr>
                    </table>
                </fieldset>
                
                <table width="100%">
                    <tr>
                        <td align="center">
                            <asp:Button runat="server" CssClass="button" Width="150px" ID="btn_Approve" Text="Generate NCC"
                                OnClick="btn_Approve_Click" OnClientClick="return confirm('Are you sure you want to Generate NCC')" />
                            
                              
                            &nbsp; &nbsp;
                            <asp:Button ID="btn_Cancel" CssClass="button" Width="80px" runat="server" OnClick="btn_Cancel_Click"
                                Text="Back" />
                        </td>
                    </tr>
                </table>
                <table width="100%" id="tabMsg" runat="server" visible="false">
                    <tr>
                        <td style="text-align: center; color:red;">
                            <b>NCC Certificate for Consignment ID
                                <asp:Label ID="lblConsIdMsg" runat="server"></asp:Label>
                                and CFS Location
                                <asp:Label ID="lblCFSLocMsg" runat="server"></asp:Label>
                                Generated Successfully
                                <asp:LinkButton ID="linkProcess" runat="server" Text="Click Here To See Details"
                                    OnClick="linkProcess_Click" Font-Bold="true"></asp:LinkButton></b>
                        </td>
                    </tr>
                </table>
                
            </td>
        </tr>
    </table>
                               
</asp:Content>