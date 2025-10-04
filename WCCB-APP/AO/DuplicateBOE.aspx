<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DuplicateBOE.aspx.cs" Inherits="AO_DuplicateBOE" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>FOOD IMPORT CLEARENCE SYSTEM</title>
    <link href="../CSS/Site.css" rel="stylesheet" type="text/css" />
</head>
<body style="background-color: White">
    <form id="form1" runat="server">
    <fieldset runat="server" id="Fieldset1" style="padding-top: 0px; padding-bottom: 2px;
        padding-left: 2px; padding-right: 2px;">
        <legend style="margin: 0;">List of Duplicate BOE Application(s)</legend>
        <asp:GridView AutoGenerateColumns="false" runat="server" ID="grd_DuplicateBOE" CssClass="mGrid1"
            Width="100%" OnRowDataBound="grd_DuplicateBOE_RowDataBound">
            <Columns>
                <asp:TemplateField HeaderText="Consignment ID">
                    <ItemTemplate>
                        <asp:Label ID="lblConsignID" runat="server" Text='<%#Bind("ConsignmentID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Exporting Country">
                    <ItemTemplate>
                        <asp:Image runat="server" ID="img_Cnt" ToolTip='<%#Bind("Country_Name") %>' ImageUrl='<%#Bind("FLAG") %>' />
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Center" Width="8%" />
                    <ItemStyle HorizontalAlign="Center" Width="8%" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="IGM Number">
                    <ItemTemplate>
                       <asp:Label ID="lblIGMNumber" runat="server" Text='<%#Bind("IGMNumber") %>'></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Center" Width="8%" />
                    <ItemStyle HorizontalAlign="Center" Width="8%" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Details">
                    <ItemTemplate>
                        <asp:GridView ID="gridDetails" runat="server" Width="100%" AutoGenerateColumns="false">
                            <Columns>
                                <asp:BoundField HeaderText="BOE Number" DataField="BOE" ItemStyle-Font-Bold="true" ItemStyle-Font-Size="X-Small">
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                </asp:BoundField>

                                <asp:BoundField HeaderText="BOE Date" DataField="BOEDt" ItemStyle-Font-Bold="true" ItemStyle-Font-Size="X-Small">
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Importer" DataField="IMP" ItemStyle-Font-Bold="true" ItemStyle-Font-Size="X-Small">
                                    <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                    <ItemStyle HorizontalAlign="Center" Width="20%" />
                                </asp:BoundField>
                                <%--<asp:BoundField HeaderText="Applied BY" DataField="PRD1">
                    <HeaderStyle HorizontalAlign="Center" Width="12%" />
                </asp:BoundField>--%>
                                <asp:BoundField HeaderText="Products" DataField="PRD1" ItemStyle-Font-Bold="true" ItemStyle-Font-Size="X-Small">
                                    <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                    <ItemStyle HorizontalAlign="Center" Width="20%" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="HS Code" DataField="HS" ItemStyle-Font-Bold="true" ItemStyle-Font-Size="X-Small">
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Port Name" DataField="PORT" ItemStyle-Font-Bold="true" ItemStyle-Font-Size="X-Small">
                                    <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                    <ItemStyle HorizontalAlign="Center" Width="20%" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Scrutiny Status" DataField="STATUS" ItemStyle-Font-Bold="true" ItemStyle-Font-Size="X-Small">
                                    <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                    <ItemStyle HorizontalAlign="Center" Width="15%" />
                                </asp:BoundField>
                                 <asp:BoundField HeaderText="NOC Status" DataField="NOCStatus" ItemStyle-Font-Bold="true" ItemStyle-Font-Size="X-Small">
                                    <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                    <ItemStyle HorizontalAlign="Center" Width="15%" />
                                </asp:BoundField>
                                <%--<asp:BoundField HeaderText="Lab Analysis" DataField="PRD1">
                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                </asp:BoundField>
                <asp:BoundField HeaderText="NOC Status" DataField="PRD1">
                    <HeaderStyle HorizontalAlign="Center" Width="8%" />
                </asp:BoundField>--%>
                            </Columns>
                        </asp:GridView>
                    </ItemTemplate>
                      <HeaderStyle HorizontalAlign="Center" Width="80%" />
                    <ItemStyle HorizontalAlign="Center" Width="80%" />
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </fieldset>
    </form>
</body>
</html>
