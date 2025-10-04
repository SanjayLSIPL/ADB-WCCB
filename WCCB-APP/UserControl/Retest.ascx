<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Retest.ascx.cs" Inherits="UserControl_Retest" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
<fieldset runat="server" id="Fieldset2" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Payment Details</legend>
            <asp:GridView Width="100%" runat="server" ID="gridPayment" EmptyDataText="No ReTest  Payment Details found for This Consignment...!!!"
                AutoGenerateColumns="False" CssClass="mGrid1" 
               >
                <Columns>
                    <asp:TemplateField HeaderText="Sr No">
                        <ItemTemplate>
                            <asp:Label ID="lblSlNo" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="4%" />
                        <ItemStyle HorizontalAlign="Center" Width="4%" />
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Product" DataField="PRD" ItemStyle-HorizontalAlign="Center"  />
                    <asp:BoundField HeaderText="SampleID" DataField="SampleID" ItemStyle-HorizontalAlign="Center" />
                    <asp:BoundField HeaderText ="PGNumber" DataField="PGNumber"  ItemStyle-HorizontalAlign="Center"/>
                    <asp:BoundField HeaderText="Amount(INR)" DataField="NetAmount" ItemStyle-HorizontalAlign="Center" />
                    <asp:BoundField HeaderText="Date" DataField="Date" ItemStyle-HorizontalAlign="Center" />
                    
                </Columns>
            </asp:GridView><br />
    </fieldset>
            
            

           <fieldset runat="server" id="Fieldset11" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">Lab Details</legend>
                <table width="100%">
    <tr>
        <td>
            <asp:GridView Width="100%" ID="GV_Result" CssClass="mGrid1" runat="server" AutoGenerateColumns="False"
                                    EmptyDataText="No ReTest Lab Details  Found..."  OnRowDataBound="GV_Result_RowDataBound">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sample ID" HeaderStyle-Width="13%" ItemStyle-Width="13%">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSampId" runat="server" Text='<%#Bind("Sample") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Laboratory" HeaderStyle-Width="12%" ItemStyle-Width="12%">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLabNm" runat="server" Text='<%#Bind("lab") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%--<asp:BoundField HeaderText="Sample ID" DataField="Sample" HeaderStyle-Width="13%"
                                            ItemStyle-Width="13%">
                                            <HeaderStyle Width="13%"></HeaderStyle>
                                            <ItemStyle Width="13%"></ItemStyle>
                                        </asp:BoundField>--%>
                                        <%-- <asp:BoundField HeaderText="Laboratory" DataField="lab" HeaderStyle-Width="12%" ItemStyle-Width="12%">
                                            <HeaderStyle Width="12%"></HeaderStyle>
                                            <ItemStyle Width="12%"></ItemStyle>
                                        </asp:BoundField>--%>
                                        <asp:BoundField HeaderText="Sample Receipt Date" DataField="Date" HeaderStyle-Width="13%"
                                            ItemStyle-Width="13%">
                                            <HeaderStyle Width="13%"></HeaderStyle>
                                            <ItemStyle Width="13%"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:TemplateField HeaderText="Lab Code" HeaderStyle-Width="13%" ItemStyle-Width="13%">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLabCode" runat="server" Text='<%#Bind("LabCode") %>'></asp:Label>
                                               <%-- <asp:HiddenField ID="hdnLabId" runat="server" Value='<%#Bind("LabID") %>' />--%>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%-- <asp:BoundField HeaderText="Lab Code" DataField="LabCode" HeaderStyle-Width="13%"
                                            ItemStyle-Width="13%">
                                            <HeaderStyle Width="13%"></HeaderStyle>
                                            <ItemStyle Width="13%"></ItemStyle>
                                        </asp:BoundField>--%>
                                        <asp:BoundField HeaderText="Analysis Start Date" DataField="StartDate" HeaderStyle-Width="12%"
                                            ItemStyle-Width="12%">
                                            <HeaderStyle Width="12%"></HeaderStyle>
                                            <ItemStyle Width="12%"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Analysis End Date" DataField="EndDate" HeaderStyle-Width="13%"
                                            ItemStyle-Width="13%">
                                            <HeaderStyle Width="13%"></HeaderStyle>
                                            <ItemStyle Width="13%"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:TemplateField HeaderText="Test Result" HeaderStyle-Width="12%" ItemStyle-Width="12%">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTestResult" runat="server" Text='<%#Bind("Result") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%-- <asp:BoundField HeaderText="Test Result" DataField="Result" HeaderStyle-Width="12%"
                                            ItemStyle-Width="12%">
                                            <HeaderStyle Width="12%"></HeaderStyle>
                                            <ItemStyle Width="12%"></ItemStyle>
                                        </asp:BoundField>--%>
                                        <asp:TemplateField HeaderText="Test Report">
                                            <ItemTemplate>
                                                <asp:HyperLink runat="server" ID="lnk_Report" Font-Bold="true" Font-Names="tahoma"
                                                    Font-Size="X-Small" Text="View Report" Target="_blank" ForeColor="#3B5998"></asp:HyperLink>
                                                <br />
                                                
                                                <%-- <asp:HyperLink runat="server" ID="lnk_Parameters" Font-Bold="true" Font-Names="tahoma"
                                                    Font-Size="X-Small" Text="View Parameters" Target="_blank" NavigateUrl='<%# Bind("Para") %>'></asp:HyperLink>--%>
                                                <asp:HiddenField ID="hdnDocFile" runat="server" Value='<%# Bind("Report") %>' />
                                            </ItemTemplate>
                                            <HeaderStyle Width="12%" />
                                            <ItemStyle Width="12%" />
                                        </asp:TemplateField>
                                       
                                    </Columns>
                                </asp:GridView>
        </td>
    </tr>
</table>
                </fieldset>

   

 <fieldset runat="server" id="Fieldset1" style="padding-top: 2px; padding-bottom: 2px;
                    padding-left: 2px; padding-right: 2px;">
                    <legend style="margin: 0;">NOC/NCC Details</legend>
<table width="100%">
    <tr>
        <td>
            <asp:GridView Width="100%" EmptyDataText="No Details Found...!!!" runat="server" ID="gvNocDetails" 
            AutoGenerateColumns="False" CssClass="mGrid1">
                <Columns>
                    <asp:TemplateField HeaderText="Sr No">
                        <ItemTemplate>
                            <asp:Label ID="Label2" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Consignment ID" DataField="ConsignmentID">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>
                     <asp:BoundField HeaderText="Noc/Ncc Number" DataField="NOCNo">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>
                    
                     <asp:BoundField HeaderText="Product" DataField="ItemDesc">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>
                     <asp:BoundField HeaderText="NOC Status" DataField="Status">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>
                     <asp:BoundField HeaderText="Date" DataField="date">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>
                     <asp:BoundField HeaderText="AO Remark" DataField="Remark">
                        <HeaderStyle HorizontalAlign="Center" Width="15%" />
                        <ItemStyle HorizontalAlign="Center" Width="15%" />
                    </asp:BoundField>
                  
                </Columns>
            </asp:GridView>
        </td>
    </tr>
</table>
     </fieldset>