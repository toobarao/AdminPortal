$(document).ready(function () {

    // Toggle main nav items
    $(".nav-item > a[data-bs-toggle='collapse']").click(function (e) {
        e.preventDefault();
        const $icon = $(this).find(".caret");
        const $submenu = $(this).next(".collapse");

        $icon.toggleClass("active");
        $submenu.toggleClass("show");
    });

    // Toggle nested submenus
    $(".nestlink > a[data-bs-toggle='collapse']").click(function (e) {
        e.preventDefault();
        const $icon = $(this).find(".caret");
        const $nestedCollapse = $(this).next(".collapse");

        $icon.toggleClass("active");
        $nestedCollapse.toggleClass("show");
    });
});
