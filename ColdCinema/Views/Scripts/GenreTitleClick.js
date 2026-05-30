$(document).ready(function () {
    $('#genreGallery2').stop().slideToggle(0);
    $('#genreGallery3').stop().slideToggle(0);

    // Toggle genreGallery1 when genre1title is clicked
    $('#genre1title').click(function () {
        $('#genreGallery1').stop().slideToggle(200);
    });

    // Toggle genreGallery2 when genre2title is clicked
    $('#genre2title').click(function () {
        $('#genreGallery2').stop().slideToggle(200);
    });

    // Toggle genreGallery3 when genre3title is clicked
    $('#genre3title').click(function () {
        $('#genreGallery3').stop().slideToggle(200);
    });
});

