document.addEventListener('DOMContentLoaded', function () {
    // Event listener for user icon button
    document.querySelectorAll('.user-icon-button').forEach(button => {
        button.addEventListener('click', function (event) {
            event.preventDefault();
            document.getElementById('viewMember').style.display = 'block';
        });
    });

    // Close button for viewMember modal
    document.getElementById('create-group-close-btn').addEventListener('click', function (event) {
        event.preventDefault();
        document.getElementById('viewMember').style.display = 'none';
    });

    // Add member button
    document.getElementById('create-group-submit-btn').addEventListener('click', function (event) {
        event.preventDefault();
        document.getElementById('viewMember').style.display = 'none';
        document.getElementById('newMemberModal').style.display = 'block';
    });

    // Close button for newMemberModal
    document.getElementById('new-member-close-btn').addEventListener('click', function (event) {
        event.preventDefault();
        document.getElementById('newMemberModal').style.display = 'none';
    });

    // Function to set up event listeners for buttons
    function setupUserIconButton() {
        const userButtons = document.querySelectorAll('.user-icon-button');
        userButtons.forEach(button => {
            button.addEventListener('click', function (event) {
                event.preventDefault(); // Prevent page refresh
                document.getElementById('viewMember').style.display = 'block'; // Show modal
            });
        });
    }

    // Add click event listeners to group items
    document.querySelectorAll('.group-item').forEach(item => {
        item.addEventListener('click', function () {
            const group = this.getAttribute('data-group');
            chatSection.innerHTML = chatContent[group] || ''; // Load chat content for the selected group
            setupUserIconButton(); // Set up the event listener for the new button
        });
    });
});