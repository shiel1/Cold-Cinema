function triggerDeleteUserPostBack() {
    if ($("#hiddenUserIDField").val() !== "") {
        __doPostBack('deleteUser', $("#hiddenUserIDField").val());
    }
}