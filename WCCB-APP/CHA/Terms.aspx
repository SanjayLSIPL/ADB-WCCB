<%@ Page Language="C#" MasterPageFile="~/SiteOuter.master" AutoEventWireup="true"
    CodeFile="Terms.aspx.cs" Inherits="Terms" Title="Untitled Page" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <br />
    <table cellpadding="0" cellspacing="0" width="974px">
        <tr>
            <td align="center" style="background-color: #E8E8E8; width: 980px;">
                <asp:Label runat="server" ID="lbl_PageHeader" ForeColor="Black" Style="font-family: 'Trebuchet MS';
                    font-size: medium; font-weight: bold" Text="Terms and Conditions"></asp:Label>
            </td>
        </tr>
    </table>
    <div style="width: 974px; margin: 0;">
        <b style="font-family: Tahoma; color: Black;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;By
            using our Services, you are agreeing to these terms. Please read them carefully.
        </b>
        <ul>
            <li style="font-family: Tahoma; color: Black;">The services under this portal need to
                be accessed only through the interface provided. Any other means employed to gain
                access to this system shall be lable for a legal action.</li><br />
            <li style="font-family: Tahoma; color: Black;">Using this portal does not entitle you
                to the intellectual copyrights of the same and you cannot use/re-use any information
                published in this portal for any purpose.</li><br />
            <li style="font-family: Tahoma; color: Black;">FSSAI shall not use the personal details
                for any purpose other than which falls under the ambit of official proceedings.</li><br />
            <li style="font-family: Tahoma; color: Black;">In connection to this service, we may
                send automatic notifications, reminders etc. through email / sms communication.</li><br />
            <li style="font-family: Tahoma; color: Black;">FSSAI reserves the right to terminate
                any account if it is not found to be following the terms and conditions or violate
                FSSAI policies. </li>
            <br />
            <li style="font-family: Tahoma; color: Black;">FSSAI shall not be responsible for any
                loss, damages, punitive damages or any other kind of loss due to the usage of this
                service.</li><br />
            <li style="font-family: Tahoma; color: Black;">This account is non-transferable.</li><br />
            <li style="font-family: Tahoma; color: Black;">Any incorrect information provided during
                the registration process or hereupon shall not be the responsibility of FSSAI. FSSAI
                reserves the right to take appropriate legal action in such cases. </li>
            <br />
            <li style="font-family: Tahoma; color: Black;">Any conflict or dispute if may arise
                during the use of these services shall fall under the jurisdiction of Delhi Court.</li>
        </ul>
        <br />
        <br />
        <br />
        <br />
        <br />
        <br />
        <center>
            <asp:HyperLink ID="hprlink1" runat="server" NavigateUrl="~/AOLogin.aspx" Text="Click here to Login."
                Font-Size="Small" Font-Names="tahoma" ForeColor="#3B5998" Font-Bold="True" Font-Underline="true"></asp:HyperLink>
        </center>
        <br />
        <br />
        <br />
        <br />
        <br />
    </div>
</asp:Content>
