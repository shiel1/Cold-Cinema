$(document).ready(function () {
    $(".special-switch").hover(
        function () {
            $(this).find(".user-id-info").show(); // Show ID when hovered
            $(this).find(".username-info").hide();
        },
        function () {
            $(this).find(".user-id-info").hide(); // Hide ID when mouse leaves
            $(this).find(".username-info").show();
        }
    );
});