<%@ Page Title="" Language="C#" MasterPageFile="~/SiteInner.master" AutoEventWireup="true" CodeFile="SuccessMSG.aspx.cs" Inherits="CHA_SuccessMSG" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentMainINSIDE" Runat="Server">
    <div style="height:400px; padding:100px; color:red;">

<h2 style="color:red;">Request Submitted Successfully &nbsp;
    <asp:LinkButton style="text-decoration:underline; font-size:20px;" ID="lnkBack" runat="server" Text="Go Back" OnClick="lnkBack_Click"></asp:LinkButton>
</h2>

    </div>
</asp:Content>

