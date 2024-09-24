$(document).ready(function () {
    // Open the modal
    $('.open-modal-button').on('click', function () {
        $('#commentModal1').show();
    });

    // Close the modal when the close button is clicked
    $('.close-modal').on('click', function () {
        $('#commentModal1').hide();
    });

    // Close the modal if clicking outside the modal content
    $(window).on('click', function (event) {
        var modal = $('#commentModal1');
        if (event.target == modal[0]) {
            modal.hide();
        }
    });
});