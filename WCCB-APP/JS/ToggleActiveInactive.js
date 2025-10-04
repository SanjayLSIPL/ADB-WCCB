function SetParametersID() {
    $("input.MyToggleCheckbox").each(function () {
        //debugger;
        var chkid = this.id;

        var labelctrl = $(this).parent().find($("label.MyToggleLabel"));
        $(labelctrl).attr("for", chkid);

    });
}