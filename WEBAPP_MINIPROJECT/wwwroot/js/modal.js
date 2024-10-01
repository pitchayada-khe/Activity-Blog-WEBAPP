// Get elements
var modal = document.getElementById("notification-modal");
var btn = document.getElementById("notification-btn");
var closeBtn = document.getElementsByClassName("notification-close")[0];

// Variable to track the modal state
var isModalOpen = false;

// Open the modal when the button is clicked
btn.onclick = function (event) {
    event.preventDefault(); // Prevent default link behavior
    if (!isModalOpen) { // Check if the modal is not already open
        fetch('/Notification/UserNotifications')
            .then(response => response.json())
            .then(notifications => {
                const notificationList = document.querySelector('.notification-list');
                notificationList.innerHTML = ''; // Clear existing notifications

                if (notifications.length === 0) {
                    // Show a message when there are no notifications
                    const li = document.createElement('li');
                    li.classList.add('notification-list-item');
                    li.innerHTML = `
                        <div class="notification-text">
                            <p><strong>No notifications available</strong></p>
                        </div>
                    `;
                    notificationList.appendChild(li); // Append no notification message
                } else {
                    // Display notifications if available
                    notifications.forEach(notification => {
                        console.log('info', notification);
                        const li = document.createElement('li');
                        li.classList.add('notification-list-item');
                        li.innerHTML = `
                            <div class="notification-avatar">
                                <img src="/img/${notification.ProfileImg}" alt="Profile Picture" class="notification-avatar">
                            </div>
                            <div class="notification-text">
                                <p><strong>${notification.Message}</strong></p>
                                <span class="notification-time">${notification.TimeAgo}</span>
                            </div>
                        `;
                        notificationList.appendChild(li); // Append new notification
                    });
                }

                modal.style.display = "flex"; // Show modal with flex to center it
                isModalOpen = true; // Set the modal state to open
            })
            .catch(error => console.error('Error fetching notifications:', error));
    }
};


// Close the modal when the 'x' is clicked
closeBtn.onclick = function () {
    modal.style.display = "none"; // Hide modal
    isModalOpen = false; // Set the modal state to closed
};

// Close the modal when clicking outside the modal content
window.onclick = function (event) {
    if (event.target == modal) {
        modal.style.display = "none"; // Hide modal
        isModalOpen = false; // Set the modal state to closed
    }
};

// Profile dropdown functionality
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