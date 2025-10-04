<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="RetestFwdSampleToLab.aspx.cs" Inherits="AO_RetestFwdSampleToLab" Title="FOOD IMPORT CLEARANCE SYSTEM" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <table width="100%" cellpadding="2" cellspacing="2">
        <tr>
            <td style="width: 100%;">
                <asp:ScriptManager runat="server" ID="scr">
                </asp:ScriptManager>
                <fieldset runat="server" id="Fieldset1" style="padding-top: 0px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">List of Retest Samples To Be Forwarded To Laboratory</legend>
                    <asp:UpdatePanel runat="server" ID="pnlContent" UpdateMode="Always">
                        <ContentTemplate>
                            <asp:GridView CssClass="mGrid1" EmptyDataText="No Application(s) Are Available At This Time In This Bin."
                                AllowPaging="True" PageSize="10" runat="server" ID="grd_ListAppsFWDLAB" Width="100%"
                                AutoGenerateColumns="False">
                                <EmptyDataRowStyle HorizontalAlign="Center" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Sr No">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                        <ItemStyle HorizontalAlign="Center" Width="4%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Select">
                                        <ItemTemplate>
                                            <asp:CheckBox runat="server" ID="chk_Select" ToolTip='<%#Bind("CID")%>' />
                                            <asp:HiddenField ID="hdnCHK" runat="server" Value='<%#Bind("CID")%>' />
                                            <asp:HiddenField ID="hdnHS" runat="server" Value='<%#Bind("HS")%>' />
                                            <asp:HiddenField ID="hdnITEM" runat="server" Value='<%#Bind("ITEM")%>' />
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                        <ItemStyle HorizontalAlign="Center" Width="4%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Consignment ID">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_CID" runat="server" Text='<%# Bind("CIDD") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="11%" />
                                        <ItemStyle HorizontalAlign="Center" Width="11%" />
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Samples" DataField="SAM">
                                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Applied By" DataField="CHA">
                                        <HeaderStyle HorizontalAlign="Center" Width="13%" />
                                        <ItemStyle HorizontalAlign="Center" Width="13%" />
                                    </asp:BoundField>
                                    <asp:TemplateField HeaderText="Exporting Country">
                                        <ItemTemplate>
                                            <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("CNT") %>' ImageUrl='<%#Bind("FLAG") %>' />
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="CFS Location" DataField="CFS">
                                        <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                        <ItemStyle HorizontalAlign="Center" Width="12%" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="INS" HeaderText="Officer Assigned">
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:BoundField>
                                    <asp:TemplateField HeaderText="Samples Details">
                                        <ItemTemplate>
                                            <asp:GridView AutoGenerateColumns="false" CssClass="mGrid2" runat="server" ID="grd_SamplesDet">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Sample ID">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lbl_SampleID" Text='<%# Bind("SAM") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="7%" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Product">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lbl_Item" Text='<%# Bind("PRD") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                                        <ItemStyle HorizontalAlign="Center" Width="7%" />
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                                        </EditItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Actions">
                                        <ItemTemplate>
                                            <asp:LinkButton runat="server" ID="lnk_ViewApp" Text="Process" Font-Size="X-Small"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:LinkButton>
                                            <asp:HiddenField ID="hdnAppIDL" runat="server" Value='<%#Bind("CID")%>' />
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="7%" />
                                        <ItemStyle HorizontalAlign="Center" Width="7%" />
                                    </asp:TemplateField>
                                </Columns>
                                <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                <EditRowStyle HorizontalAlign="Center" />
                            </asp:GridView>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </fieldset>
            </td>
        </tr>
        <tr runat="server" id="Row_Process">
            <td>
                <fieldset runat="server" id="Fieldset2" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Laboratory Selection</legend>
                    <table cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td class="bold" style="border: 1px solid #C0C0C0; height: 25px; width: 15%;">
                                &nbsp; &nbsp; Mode Of Dispatch
                                <asp:Image runat="server" ID="img" ImageUrl="~/Icons/Q3.png" AlternateText="image"
                                    ToolTip="Mode of dispatching the samples from the FSSAI office/CFS to the laboratory. Select a transportation mode from the dropdown. This field is mandatory." />
                            </td>
                            <td style="border-style: solid solid solid none; vertical-align: top; border-width: 1px;
                                border-color: #C0C0C0; height: 25px; width: 40%;">
                                <asp:DropDownList runat="server" ID="drp_DispatchMode">
                                    <asp:ListItem Selected="True" Text="-Select-" Value="0"></asp:ListItem>
                                   <%-- <asp:ListItem Text="By Hand" Value="1"></asp:ListItem>--%>
                                    <asp:ListItem Text="By Post" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="By Courrier" Value="3"></asp:ListItem>
                                    <asp:ListItem Text="FSSAI Representative" Value="4"></asp:ListItem>
                                    <asp:ListItem Text="Lab Representative" Value="5"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td class="bold" style="border-style: solid solid solid none; border-width: 1px;
                                border-color: #C0C0C0; height: 25px; width: 15%;">
                                &nbsp; &nbsp; Date Of Dispatch<asp:Image runat="server" ID="Image1" ImageUrl="~/Icons/Q3.png"
                                    AlternateText="image" ToolTip="Date of dispatching the samples from the FSSAI office/CFS to the laboratory. Select a date from the calander. This field is mandatory." />
                            </td>
                            <td style="width: 30%; border-style: solid solid solid none; vertical-align: top;
                                height: 25px; border-width: 1px; border-color: #C0C0C0;">
                                <asp:TextBox runat="server" CssClass="validate[disable_past_dates]" onkeypress="return false;"
                                    Width="140px" ID="txt_DispatchDT"></asp:TextBox>&nbsp;<asp:Image runat="server" ID="img_Cal"
                                        ToolTip="Click Here For Calender" ImageUrl="~/Images/cal1.jpg" />
                                <cc1:calendarextender runat="server" id="cal" format="dd/MM/yyyy" targetcontrolid="txt_DispatchDT"
                                    popupbuttonid="img_Cal">
                                </cc1:calendarextender>
                                <br />
                                <asp:RequiredFieldValidator runat="server" ID="rqd_Date" ErrorMessage="&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Date Required &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;"
                                    CssClass="Error" Display="Dynamic" Width="80%" ControlToValidate="txt_DispatchDT"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td class="bold" style="border-style: none solid solid solid; border-width: 1px;
                                border-color: #C0C0C0; width: 15%; height: 30px;">
                                &nbsp; &nbsp; Laboratory Name
                                <asp:Image runat="server" ID="Image2" ImageUrl="~/Icons/Q3.png" AlternateText="image"
                                    ToolTip="Laboratory name to which the sample(s) are to be sent for analysis. Select a laboratory name from the drop down list.This field is mandatory." />
                            </td>
                            <td style="border-style: none solid solid none; border-width: 1px; border-color: #C0C0C0;
                                vertical-align: top; height: 30px; width: 40%;">
                                <asp:DropDownList runat="server" ID="drp_Labs">
                                </asp:DropDownList>
                            </td>
                            <td class="bold" style="border-style: none solid solid none; border-width: 1px; height: 30px;
                                border-color: #C0C0C0; width: 15%;">
                                &nbsp; &nbsp; Remarks<asp:Image runat="server" ID="Image3" ImageUrl="~/Icons/Q3.png"
                                    AlternateText="image" ToolTip="Remarks/Comments you may want to give to the laboratory about sample(s).This field is NOT mandatory." />
                            </td>
                            <td class="bold" style="border-style: none solid solid none; border-width: 1px; height: 30px;
                                border-color: #C0C0C0; width: 30%;">
                                <asp:TextBox runat="server" ID="txt_Remarks" Width="99%" CssClass="textEntry1" TextMode="MultiLine"
                                    Height="40px"></asp:TextBox>
                                <cc1:textboxwatermarkextender id="TextBoxWatermarkTXTCIEMail" runat="server" enabled="True"
                                    targetcontrolid="txt_Remarks" watermarkcssclass="watermarked" watermarktext="Please Enter Remarks...">
                                </cc1:textboxwatermarkextender>
                            </td>
                        </tr>
                        <tr>
                            <td class="bold" style="width: 15%; border-style: none solid solid solid; height: 40px;
                                border-width: 1px; border-color: #C0C0C0;">
                                &nbsp; &nbsp; Tests To Perform
                                <asp:Image runat="server" ID="Image4" ImageUrl="~/Icons/Q3.png" AlternateText="image"
                                    ToolTip="Select Test(s) to perform on the sample(s), For multiple selection press and hold CTRL key and select the test names fromt the list.This field is mandatory." />
                            </td>
                            <td style="border-style: none solid solid none; border-width: 1px; height: 40px;
                                border-color: #C0C0C0;">
                                <asp:ListBox runat="server" SelectionMode="Multiple" ID="lst_Tests" Height="100px">
                                </asp:ListBox>
                            </td>
                            <td class="bold" style="width: 15%; border-style: none solid solid solid; height: 40px;
                                border-width: 1px; border-color: #C0C0C0;">
                                &nbsp;Any Other Special
                                <br />
                                &nbsp;Tests To Perform<asp:Image runat="server" ID="Image5" ImageUrl="~/Icons/Q3.png"
                                    AlternateText="image" ToolTip="Enter the name(s) of any additional tests that you may want laboratory to perform on the selected samples.This field is NOT mandatory." />
                            </td>
                            <td class="bold" style="width: 15%; vertical-align: top; border-style: none solid solid solid;
                                height: 40px; border-width: 1px; border-color: #C0C0C0;">
                                <asp:TextBox runat="server" ID="txt_SpecialTests" Height="90px" CssClass="textEntry1"
                                    TextMode="MultiLine" Width="99%"></asp:TextBox>
                                <cc1:textboxwatermarkextender id="TextBoxWatermarkExtender1" runat="server" enabled="True"
                                    targetcontrolid="txt_SpecialTests" watermarkcssclass="watermarked" watermarktext="Please Enter Names of Any Other Special Tests To Be Performed...">
                                </cc1:textboxwatermarkextender>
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
                        <tr>
                            <td colspan="4" align="center" style="border-style: none solid solid solid; height: 25px;
                                border-width: 1px; border-color: #C0C0C0">
                                <asp:Button runat="server" ID="btn_Submit" Width="140px" CssClass="button" Text="FORWARD SAMPLES"
                                   />
                                &nbsp;&nbsp;
                                <asp:Button runat="server" ID="btn_Cancel" Width="60px" CssClass="button" Text="CANCEL" />
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
</asp:Content>
