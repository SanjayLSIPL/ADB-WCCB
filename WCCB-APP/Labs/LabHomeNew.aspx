<%@ Page Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true"
    CodeFile="LabHomeNew.aspx.cs" Inherits="Labs_LabHomeNew" Title="FOOD IMPORT CLEARENCE SYSTEM" %>
  <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" runat="Server">
    <asp:ScriptManager runat="server" ID="scr"></asp:ScriptManager>
    <table align="left" cellpadding="0" cellspacing="0" width="100%" style="margin-top: 25px; background-color:#ffffff;">
       <%-- <tr style="width: 950px;">
                <td >
 		<table id="Table1" runat="server" cellpadding="0" cellspacing="0" style="border-style: none;
                    border-color: inherit; border-width: 0px; float: right;" width="100%">
                    <tr>
                       <td class="style5" align="center" marque>
                           <marquee behavior="alternate" scrolldelay="200"><span style="color: Red;font-size:10pt;" align="center"> 
			   Please note that the Lab analysis report format in FICS shall stand changed from 06/02/2015 to align with the <br />format of Form B of FSS(Laboratory and Sampling Analysis) Regulations, 2011 as per the decision of the FSSAI.</span> 
			   </marquee> 
                        </td>
                    </tr>
                </table>
		</td>
	    </tr>--%>
        <tr>
            <td style="vertical-align: top;">
                <fieldset style="margin: 0;" runat="server" id="fld" class="login">
                    <legend>CURRENT STATISTICS</legend>
                    <table width="100%" cellpadding="0" cellspacing="0" style="margin: 0;">
                        <tr>
                            <td align="left" style="border: 1px solid #C0C0C0; width: 100%; font-family: Tahoma;
                                font-size: small; font-weight: bold; text-align: center;" style="border-style: solid solid solid solid;
                                width: 100%; border-width: 1px; border-color: #C0C0C0; padding-left: 5px;">
                                <table width="100%" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td align="left" style="border-bottom-style: solid; width: 50%; border-right-style: solid;
                                            border-width: 1px; border-color: #C0C0C0">
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <span style="color: #404040; font-weight: bold; font-size: small;">
                                                Sample(s) Received for Analysis : </span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 50%; border-width: 1px;
                                            border-color: #C0C0C0">
                                            <asp:LinkButton runat="server" ID="lnk_Received" ToolTip="Click To View" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="True"
                                                OnClick="lnk_Received_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-bottom-style: solid; width: 50%; border-right-style: solid;
                                            border-width: 1px; border-color: #C0C0C0">
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <span style="color: #404040; font-weight: bold; font-size: small;">
                                                Sample(s) for Analysis Result Update :</span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 50%; border-width: 1px;
                                            border-color: #C0C0C0">
                                            <asp:LinkButton runat="server" ID="lnk_TestResult" ToolTip="Click To View" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="True"
                                                OnClick="lnk_TestResult_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-bottom-style: solid; width: 50%; border-right-style: solid;
                                            border-width: 1px; border-color: #C0C0C0">
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <span style="color: #404040; font-weight: bold; font-size: small;">
                                                Sample(s) for Analysis Report Generation :</span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 50%; border-width: 1px;
                                            border-color: #C0C0C0">
                                            <asp:LinkButton runat="server" ID="lnkAnalysyRpt" ToolTip="Click To View" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="True"
                                                Text="00" OnClick="lnkAnalysyRpt_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-bottom-style: solid; width: 50%; border-right-style: solid;
                                            border-width: 1px; border-color: #C0C0C0">
                                            <span style="color: #404040; font-weight: bold; font-size: small;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Sample(s)
                                                Not Fit for Analysis :</span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 50%; border-width: 1px;
                                            border-color: #C0C0C0">
                                            <asp:LinkButton runat="server" ID="lnk_NotFit" ToolTip="Click To View" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="True"
                                                OnClick="lnk_NotFit_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-bottom-style: solid; width: 50%; border-right-style: solid;
                                            border-width: 1px; border-color: #C0C0C0">
                                            <span style="color: #404040; font-weight: bold; font-size: small;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                Analysed Sample(s) for Invoice Generation : </span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 50%; border-width: 1px;
                                            border-color: #C0C0C0">
                                            <asp:LinkButton runat="server" ID="lnk_Payment" ToolTip="Click To View" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="True"
                                                OnClick="lnk_Payment_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="border-bottom-style: solid; width: 50%; border-right-style: solid;
                                            border-width: 1px; border-color: #C0C0C0">
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <span style="color: #404040; font-weight: bold; font-size: small;">
                                                (Re-Test) Sample(s) Received for Analysis : </span>
                                        </td>
                                        <td align="center" style="border-bottom-style: solid; width: 50%; border-width: 1px;
                                            border-color: #C0C0C0">
                                            <asp:LinkButton runat="server" ID="lnkSmplRecReTst" ToolTip="Click To View" Font-Bold="True"
                                                Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large" Font-Underline="True"
                                                Text="00" OnClick="lnkSmplRecReTst_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" style="width: 50%; border-right-style: solid; border-width: 1px;
                                            border-color: #C0C0C0">
                                            <span style="color: #404040; font-weight: bold; font-size: small;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                (Re-Test) Sample(s) for Analysis Result Update :</span>
                                        </td>
                                        <td align="center" style="width: 25%; border-width: 1px; border-color: #C0C0C0">
                                            <asp:LinkButton runat="server" ID="lnkResultUpdateReTest" ToolTip="Click To View"
                                                Font-Bold="True" Font-Names="tahoma" ForeColor="#3B5998" Font-Size="X-Large"
                                                Text="00" Font-Underline="True" OnClick="lnkResultUpdateReTest_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 100%; height: 20px">
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 100%">
                                <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                                    padding-left: 2px; padding-right: 2px;">
                                    <legend style="margin: 0;">List of Sample(s) Forwarded By Authorized Officers</legend>
                                    <asp:GridView ID="gv_Appication" PageSize="10" CssClass="mGrid1" runat="server" AutoGenerateColumns="false"
                                        AllowPaging="true" Width="100%" EmptyDataText="There are no records avalaible.."
                                        EmptyDataRowStyle-HorizontalAlign="Center">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sr No">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblsr" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                                <ItemStyle HorizontalAlign="Center" Width="5%" Height="25px" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Sample ID">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lbl_SampleID" Text='<%#Bind("SMPL")%>'></asp:Label>
                                                    <asp:HiddenField runat="server" ID="hid_ConsignmentID" Value='<%#Bind("CONID")%>' />
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Description" DataField="DESC" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="20%" ItemStyle-Width="20%" />
                                            <asp:BoundField HeaderText="HSCode" DataField="HS" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                                            <asp:TemplateField HeaderText="Sample Dispatch Mode">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lbl_Mode" Text='<%#Bind("MDTRP")%>'></asp:Label>
                                                    <asp:HiddenField runat="server" ID="hid_Mode" Value='<%#Bind("MDTRP")%>' />
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Sample Dispatch Date" DataField="CRTON" HeaderStyle-HorizontalAlign="Center"
                                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="15%" ItemStyle-Width="15%" />
                                            <%--  <asp:TemplateField HeaderText="Action" Visible="false">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="hyp_Process" runat="server" OnClick="lnk_Process_Click" Text="Process"
                                                        Font-Size="X-Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True"></asp:LinkButton>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>--%>
                                        </Columns>
                                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                    </asp:GridView>
                                </fieldset>
                            </td>
                        </tr>
                        <tr id="TR_Viewall" runat="server" visible="false">
                            <td style="border-style: solid none none none; padding-left: 3px; border-width: 0px;
                                border-color: #808080; vertical-align: top;" align="right">
                                <asp:LinkButton ID="lnk_ViewAll" runat="server" Font-Size="X-Small" Font-Names="tahoma"
                                    ForeColor="#3B5998" Font-Bold="True" Text="Click here to process these application..."
                                    OnClick="lnk_ViewAll_Click"></asp:LinkButton>
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </td>
        </tr>
    </table>
      <!--created by nandan rai (28/10/2015)-->
    <br />
    <br />
    <br />
    <br />

    <table width="100%">
        <tr>
            <td>
                <div>
                    <asp:UpdatePanel ID="updtPnlModal" runat="server">
                        <ContentTemplate>
                            <asp:Panel ID="PanelModal" Height="327px" Width="431px" runat="server" Style="cursor: move; background-color: #3B5998; border: solid 1px Gray; display: none; overflow: auto; text-align: center;">
                                <div style="text-align: right; width: 408px;">
                                    <asp:Button ID="hdTargetControl" runat="server" Style="display: none" />
                                    <asp:ImageButton ID="imgBtnClose" Width="20px" Height="20px" runat="server" ImageUrl="~/Images/error.png"
                                        ToolTip="Click here to close" CausesValidation="false" />
                                </div>
                                <table width="411px" border="0px" cellpadding="0" cellspacing="0" bgcolor="#3B5998">
                                    
                                   <tr style="height: 25px;">
                                            <td id="tabColHeading" runat="server" style="text-align: center; font-size: medium; font-weight: bold; background-color: #3B5998; color: White">&nbsp;&nbsp;&nbsp; Retest sample pending for acknowledgement
                                           
                                            </td>
                                        </tr>
                                    <tr>
                                        <td align="center">
                                            

                                                 <asp:GridView ID="Gvpanding"  CssClass="mGrid1" runat="server" AutoGenerateColumns="false"
                                         Width="100%" EmptyDataText="There are no records avalaible.."
                                        EmptyDataRowStyle-HorizontalAlign="Center">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sr No">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="Label1" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                                <ItemStyle HorizontalAlign="Center" Width="5%" Height="25px" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Sample ID">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="Label2" Text='<%#Bind("SampleID")%>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                                            </asp:TemplateField>
                                        </Columns>
                                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                    </asp:GridView>
                                           
                                              
                                        </td>
                                    </tr>

                                     <tr style="height: 25px;">
                                            <td id="Tdsamplelab" runat="server" style="text-align: center; font-size: medium; font-weight: bold; background-color: #3B5998; color: White">&nbsp;&nbsp;&nbsp;Retest sample awaiting for result update
                                           
                                            </td>
                                        </tr>
                                    <tr>
                                         
                                        <td align="center">
                                             <asp:GridView ID="Gvsamplelab" CssClass="mGrid1" runat="server" AutoGenerateColumns="false"
                                         Width="100%" EmptyDataText="There are no records avalaible.."
                                        EmptyDataRowStyle-HorizontalAlign="Center" >
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sr No">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="Label3" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                                <ItemStyle HorizontalAlign="Center" Width="5%" Height="25px" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Sample ID">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="Label4" Text='<%#Bind("SampleID")%>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                                            </asp:TemplateField>
                                        </Columns>
                                        <PagerStyle CssClass="pgr" HorizontalAlign="Right" />
                                    </asp:GridView>
                                        </td>
                                              
                                    </tr>
                                </table>

                                </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                            <cc1:ModalPopupExtender ID="MPE1" runat="server" TargetControlID="hdTargetControl"
                                PopupControlID="PanelModal" DropShadow="true" Animations="" RepositionMode="RepositionOnWindowResize"
                                BackgroundCssClass="modalBackground" Drag="false">
                            </cc1:ModalPopupExtender>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </td>
        </tr>
    </table>
    <!-- end nandan rai-->

   

     <!--created by deepak (18/08/2016)-->
  
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
		<ContentTemplate>
			
			<asp:Panel ID="ModalPanel" runat="server" Height="200px" Width="431px" Style=" background-color: #3B5998; border: solid 1px Gray; display: none; overflow: auto; text-align: center;">
                <br />
                
				<div style="color:white; font:bold; font-size:medium"> Please acknowledge samples first </div><br />
                <br />
                <br />
                <br />
				<div >
                    <asp:Button ID="OKButton" runat="server" Text="Proceed" OnClick="OKButton_Click" Height="40px" Width ="130" Font-Underline="true"  />
                </div>
			</asp:Panel>
			<asp:Button ID="MpeFakeTarget" runat="server" CausesValidation="False" Style="display: none" />
			<cc1:modalpopupextender id="mpe" runat="server" popupcontrolid="ModalPanel" okcontrolid=""
				targetcontrolid="MpeFakeTarget" dropshadow="true" backgroundcssclass="modalBackground">
			</cc1:modalpopupextender>
		</ContentTemplate>
	</asp:UpdatePanel> 
   
</asp:Content>
