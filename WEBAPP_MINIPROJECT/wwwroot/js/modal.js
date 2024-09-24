// Get elements
var modal = document.getElementById("notification-modal");
var btn = document.getElementById("notification-btn");
var closeBtn = document.getElementsByClassName("notification-close")[0];

// Open the modal when the button is clicked
btn.onclick = function (event) {
    event.preventDefault(); // Prevent default link behavior
    modal.style.display = "flex"; // Show modal with flex to center it
};

// Close the modal when the 'x' is clicked
closeBtn.onclick = function () {
    modal.style.display = "none"; // Hide modal
};

// Close the modal when clicking outside the modal content
window.onclick = function (event) {
    if (event.target == modal) {
        modal.style.display = "none";
    }
};
document.getElementById('profile').addEventListener('click', function () {
    var dropdown = document.getElementById('dropdown');
    dropdown.style.display = dropdown.style.display === 'block' ? 'none' : 'block';
});

document.addEventListener('click', function (event) {
    var isClickInside = document.getElementById('profile').contains(event.target);
    if (!isClickInside) {
        document.getElementById('dropdown').style.display = 'none';
    }
});