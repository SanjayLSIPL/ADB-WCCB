<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PaymentDetails.ascx.cs"
    Inherits="UserControl_PaymentDetails" %>
<link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
<table width="100%" cellpadding="0" cellspacing="0">
    <tr>
        <td>
            <asp:GridView Width="100%" runat="server" ID="gridPayment" EmptyDataText="No Payment Details found for This Consignment...!!!"
                AutoGenerateColumns="False" CssClass="mGrid1" 
                onrowdatabound="gridPayment_RowDataBound">
                <Columns>
                    <asp:TemplateField HeaderText="Sr No">
                        <ItemTemplate>
                            <asp:Label ID="lblSlNo" Text='<%#Container.DataItemIndex+1 %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="4%" />
                        <ItemStyle HorizontalAlign="Center" Width="4%" />
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Consignment ID" DataField="ConsignmentID" ItemStyle-HorizontalAlign="Center"  />
                    <asp:BoundField HeaderText="No of Samples" DataField="TotSample" ItemStyle-HorizontalAlign="Center" />
                    <asp:BoundField HeaderText ="Request Mode" DataField="PaymentType"  ItemStyle-HorizontalAlign="Center"/>
                    <asp:BoundField HeaderText="Amount(INR)" DataField="NetAmount" ItemStyle-HorizontalAlign="Center" />
                    <asp:TemplateField HeaderText="Payment Type">
                    <ItemTemplate>
                    <asp:GridView ID="gridPmtType" Width="100%" CssClass="mGrid1"  runat="server" AutoGenerateColumns="false">
                    <Columns>
                    <asp:BoundField HeaderText="RefNo/DDNo" DataField="RefOrDDNo" ItemStyle-HorizontalAlign="Center" />
                    <asp:BoundField HeaderText="Bank Name" DataField="DDIssueBank" ItemStyle-HorizontalAlign="Center" />
                    <asp:BoundField HeaderText="Date" DataField="IssueDt" ItemStyle-HorizontalAlign="Center" />
                    </Columns>
                    </asp:GridView>
                    </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </td>
    </tr>
</table>
