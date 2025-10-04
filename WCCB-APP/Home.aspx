<%@ Page Title="" Language="C#" MasterPageFile="~/SiteHome.master" AutoEventWireup="true" CodeFile="Home.aspx.cs" Inherits="Home" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<%--<script type="text/javascript">
    //<![CDATA[
    Sys.WebForms.PageRequestManager._initialize('ctl00$MainContent$scrmgr', 'aspnetForm', [], [], [], 90, 'ctl00');
                        //]]>
</script>--%>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager runat="server" ID="scrmgr">
    </asp:ScriptManager>
    <script type="text/javascript">
        function Captcha() {
            //debugger;
            var captchatextBox = document.getElementById('ctl00_MainContent_txtCaptcha');
            captchatextBox.value = "";
            var img = document.getElementById('ctl00_MainContent_chapthca');
            img.src = "JpegImage.aspx?id=" + Math.random();
        }

        function frmValidate() {
            var userid = document.getElementById('ctl00_MainContent_txtUserid');
            var pwd = document.getElementById('ctl00_MainContent_txtpwd');
            var cptcha = document.getElementById('ctl00_MainContent_txtCaptcha');
            var message = "Please enter the below details ";
            var flag = true;
            if (userid.value = "") {
                message += " - Username ";
                flag = false;
            }
            if (pwd.value = "") {
                message += " - Password ";
                flag = false;
            }
            if (cptcha.value = "") {
                message += " - Characters  display on image ";
                flag = false;
            }
            return flag;
        }

    </script>

    <div class="row">
        <div id="divWCCB" runat="server" class="col-md-6" style="border: 2px solid #166290; border-radius: 5px; margin: 4px;">

            <div class="bg-info" style="text-align: center; background-color: #166290 !important;">
                <label class="labelcs">WCCB Login</label>
            </div>
            <p>&nbsp;</p>
            <div class="mx-auto" style="width: 200px; text-align: center;">
                <img class="mb-4 logo" src="assets/img/logo.png" style="width: 30%;" alt="">
            </div>
            <!-- Nav tabs -->
            <!-- Tab panes -->
            <div class="tab-content">

                <!-- Tab1 -->
                 <div id="login" class="container tab-pane active">
                    <label for="inputEmail" class="sr-only">Email address</label>
                    <asp:TextBox ID="txtUserid" TabIndex="1" data-rule="minlen:4" data-msg="Please enter at least 4 chars" runat="server"
                        ToolTip="User Name is required." class="form-control mb-4" placeholder="Email address"></asp:TextBox><br />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="#FF3399" runat="server"
                        ControlToValidate="txtUserid" CssClass="failureNotification" Display="Dynamic"
                        ErrorMessage="User Name is required." ValidationGroup="LoginUserValidationGroup"></asp:RequiredFieldValidator>

                    <%--<input type="email" id="inputEmail" class="form-control mb-4" placeholder="Email address" required autofocus>--%>
                    <label for="inputPassword" class="sr-only">Password</label>
                    <asp:TextBox ID="txtpwd" TabIndex="2" runat="server" ToolTip="Password is required."
                        AutoCompleteType="Disabled" EnableViewState="False" ReadOnly="true"
                        class="form-control mb-4" TextMode="Password" onpaste="return false" placeholder="Password" data-rule="minlen:4" data-msg="Please enter at least 4 chars"></asp:TextBox><br />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ForeColor="#FF3399" runat="server"
                        ControlToValidate="txtpwd" CssClass="failureNotification" Display="Dynamic" ErrorMessage="Password is required."
                        ValidationGroup="LoginUserValidationGroup"></asp:RequiredFieldValidator>
                    <%--<input type="password" id="inputPassword" class="form-control mb-4" placeholder="Password" required>--%>
                    <div align="center" runat="server" id="LoginFailed" visible="false" style="border: 1px solid #FF3399; height: 15px; background-color: #FFCCFF; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                        Invalid Username or Password !!!
                    </div>
                    <div id="tblCatcha" runat="server" align="center">
                        <table cellpadding="1" cellspacing="2" style="width: 100%">
                            <tr>
                                <td align="left"><b style="color: red">*</b>Enter the correct password above and type the characters you see in the picture below.
                                </td>
                            </tr>
                            <tr>
                                <td style="text-align: center" valign="top">
                                    <img id="chapthca" draggable="false" runat="server" alt="Captcha" src="~/JpegImage.aspx" />
                                    <a href="javascript:void(0);" onclick="Captcha();">
                                        <img id="Img1" draggable="false" runat="server" alt="Captcha" src="~/Images/Refresh.ico" style="width: 35px; height: 35px" />
                                    </a>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:TextBox ID="txtCaptcha" TabIndex="3" MaxLength="6" CssClass="form-control" runat="server" oncopy="return false" onpaste="return false" oncut="return false"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ForeColor="#FF3399" runat="server"
                                        ControlToValidate="txtCaptcha" CssClass="failureNotification" Display="Dynamic" ErrorMessage="*"
                                        ValidationGroup="LoginUsr"></asp:RequiredFieldValidator>
                                </td>
                            </tr>

                        </table>
                    </div>
                    <div class="one-line mb-2">
                        <%--  <div class="checkbox">
                                        <label>
                                            <input type="checkbox" checked="checked" value="remember-me">
                                            Remember me
                                        </label>

                                    </div>--%>
                        <%--<a class="forgot" href="#">Forgot password?</a>--%>
                        <asp:LinkButton ID="LinkButton2" Font-Bold="true" runat="server"
                            OnClick="LinkButton2_Click">Forgot Password?</asp:LinkButton><br />

                    </div>
                    <asp:Button ID="LoginButton" TabIndex="3" runat="server" CommandName="Login"
                        OnClientClick="return convertTomd5();" Text="Sign In" ValidationGroup="LoginUserValidationGroup"
                        OnClick="LoginButton_Click" ForeColor="Black" class="btn btn-lg btn-dark btn-block" Style="background: #3e2d7d; color: white;" />
                    <input id="fssai" runat="server" type="hidden" />
                    <input type="hidden" name="challenge" value="$$CHALLENGE" />
                    <asp:HiddenField ID="hdnChallengeval" runat="server" />
                    <%--<button class="btn btn-lg btn-dark btn-block" type="submit" style="background: #3e2d7d;">Login</button>--%>
                </div>


            </div>

          

        </div>
        <div id="divICEGATE" runat="server" visible="false" class="col-md-6" style="border: 2px solid #17a2b8; border-radius: 5px; margin: 4px;">
    <%--IcegateLogin--%>

    <div class="bg-info" style="text-align: center;">
        <label class="labelcs">ICEGATE Login</label>
    </div>
    <p>&nbsp;</p>
    <div class="mx-auto" style="width: 200px; text-align: center;">
        <img class="mb-4 logo" src="assets/img/logo.png" style="width: 30%;" alt="">
    </div>
    <div class="form-row">
        <div class="col-md-12 form-group">
            <label><b style="color: red">*</b>Username </label>
            <asp:TextBox ID="txtIceUser" TabIndex="5" placeholder="Username" data-rule="minlen:4" data-msg="Please enter at least 4 chars" runat="server"
                ToolTip="User Name is required." CssClass="form-control" oncopy="return false" onpaste="return false" oncut="return false"></asp:TextBox><br />
            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ForeColor="#FF3399" runat="server"
                ControlToValidate="txtIceUser" CssClass="failureNotification" Display="Dynamic"
                ErrorMessage="User Name is required." ValidationGroup="LoginIceUsr"></asp:RequiredFieldValidator>
            <div class="validate"></div>
        </div>
    </div>
    <div class="form-row">
        <div class="col-md-12 form-group">
            <label><b style="color: red">*</b>Password </label>
            <asp:TextBox ID="txtIcePass" TabIndex="6" runat="server" ToolTip="Password is required."
                AutoCompleteType="Disabled" EnableViewState="False"
                CssClass="form-control" TextMode="Password" onpaste="return false" placeholder="Password" data-rule="minlen:4" data-msg="Please enter at least 4 chars" oncopy="return false" oncut="return false"></asp:TextBox><br />
            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" ForeColor="Red" runat="server"
                ControlToValidate="txtIcePass" CssClass="failureNotification" Display="Dynamic" ErrorMessage="Password is required."
                ValidationGroup="LoginIceUsr"></asp:RequiredFieldValidator>

            <div id="tblIceCatcha" runat="server" align="center">
                <table cellpadding="1" cellspacing="2" style="width: 100%">
                    <tr>
                        <td align="left"><b style="color: red">*</b>Enter the correct password above and type the characters you see in the picture below.
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: center" valign="top">
                            <img id="Icechapthca" draggable="false" runat="server" alt="Captcha" src="~/JpegImage.aspx" />
                            <a href="javascript:void(0);" onclick="IceCaptcha();">
                                <img id="Img2" draggable="false" runat="server" alt="Captcha" src="~/Images/Refresh.ico" style="width: 35px; height: 35px" />
                            </a>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:TextBox ID="txtIceCaptcha" TabIndex="7" MaxLength="6" CssClass="form-control" runat="server" oncopy="return false" onpaste="return false" oncut="return false"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" ForeColor="#FF3399" runat="server"
                                ControlToValidate="txtIceCaptcha" CssClass="failureNotification" Display="Dynamic" ErrorMessage="*"
                                ValidationGroup="LoginIceUsr"></asp:RequiredFieldValidator>
                        </td>
                    </tr>

                </table>
            </div>
            <br />
            <div class="validate"></div>

            <div align="center" runat="server" id="IceLoginFailed" visible="false" style="border: 1px solid #FF3399; height: 20px; background-color: #FFCCFF; font-family: Tahoma; font-size: smaller; font-weight: bold; color: #CC0066;">
                Invalid Username or Password !!!
            </div>
        </div>
    </div>
    <input id="IcewrongCount" type="hidden" value="0" runat="server" />
    <div class="text-center">
        <asp:Button ID="IceLoginButton" TabIndex="8" runat="server"
            Text="Sign In" class="btn btn-lg btn-dark btn-block" Style="background: #3e2d7d; color: white;"
            OnClick="IceLoginButton_Click" ForeColor="Black" />
        <%--OnClientClick="return Ice_convertTomd5();"--%>
        <input id="Icefssai" runat="server" type="hidden" />
        <input type="hidden" name="Icechallenge" value="$$CHALLENGE" />
        <asp:HiddenField ID="IcehdnChallengeval" runat="server" />
    </div>
</div>
        <div class="col-md-6" style="text-align: center; border: 2px solid #166290; border-radius: 5px; margin: 4px;">
            <div class="bg-info" style="background-color: #166290 !important;">
                <label class="labelcs">New User ?</label>
            </div>

            <p>&nbsp;</p>

            <div class="mx-auto" style="width: 200px; text-align: center;">
                <img class="mb-4 logo" src="assets/img/logo.png" style="width: 30%;" alt="">
            </div>
            <!-- Nav tabs -->
            <!-- Tab panes -->
            <div class="tab-content">

                <!-- Tab1 -->
                <div id="login1" class="container tab-pane active">
                    <%--  <div class="bg-info">
                                <label class="btn btn-lg btn-dark btn-block" type="submit" style="background: #3e2d7d;">New User ?</label>
                            </div>--%>
                    <div class="mb-2">

                        <p runat="server" visible="false">
                            <div font-bold="true" runat="server" class="btn btn-lg btn-dark btn-block" style="background: #2a9340; border: 1px solid #219b3a;">Sign UP (Custom House Agent)</div>
                            <%-- <asp:LinkButton ID="LinkButton4" Font-Bold="true" runat="server" class="btn btn-lg btn-dark btn-block" style="background: #2a9340; border: 1px solid #219b3a;"
                OnClick="RegisterLinkButton_Click">Sign UP (Custom House Agent)</asp:LinkButton>--%>
                            <%--<a id="ctl00_MainContent_LinkButton4" href="javascript:__doPostBack(&#39;ctl00$MainContent$LinkButton4&#39;,&#39;&#39;)" class="btn btn-lg btn-dark btn-block" style="background: #2a9340; border: 1px solid #219b3a;">Sign UP (Custom House Agent)</a>--%>
                        </p>

                        <p>
                            <asp:LinkButton ID="LinkButton5" Font-Bold="true" runat="server" class="btn btn-lg btn-dark btn-block" Style="background: #9b231b; border: 1px solid #6e201b;"
                                OnClick="LinkButton1_Click">Sign UP (Importer)</asp:LinkButton>
                            <%--<a id="ctl00_MainContent_LinkButton5" href="javascript:__doPostBack(&#39;ctl00$MainContent$LinkButton5&#39;,&#39;&#39;)" class="btn btn-lg btn-dark btn-block" style="background: #9b231b; border: 1px solid #6e201b;">Sign UP (Importer)</a>--%>
                        </p>

                        <div style="clear: both;"></div>
                        <br>
                        <br>
                    </div>


                </div>


            </div>


        </div>
    </div>

    <%--SwitchIcegateLogin--%>
  <div id="divSwitchIcegate" runat="server" style="  border-radius: 5px; margin-left: 150px; margin-top: 5px;">
      <asp:Button ID="BtnSwitchIcegate" TabIndex="5" runat="server" Width="250px"
          Text="Login With ICEGATE Credentials " BackColor="#17a2b8"
          OnClick="BtnSwitchIcegate_Click" ForeColor="White" />
  </div>

  <div id="divSwitchWCCB" runat="server" visible="false" style="  border-radius: 5px; margin-left: 150px; margin-top: 5px;">
      <asp:Button ID="BtnSwitchWCCB" TabIndex="5" runat="server" Width="250px"
          Text="Login With WCCB Credentials" BackColor="#9b231b"
          OnClick="BtnSwitchWCCB_Click" ForeColor="White" />
  </div>
  <%--EndSwitchIcegateLogin--%>
    <div class="form-row">
      
    </div>
    <input id="wrongCount" type="hidden" value="0" runat="server" />
    
</asp:Content>

