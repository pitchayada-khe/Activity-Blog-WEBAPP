// Get elements
var modal = document.getElementById("notification-modal");
var btn = document.getElementById("notification-btn");
var closeBtn = document.getElementsByClassName("notification-close")[0];

// Variable to track the modal state and last NotiId for the specific user
var isModalOpen = false;
var userId = userId // เปลี่ยนให้เป็น userId ของผู้ใช้ที่ล็อกอินอยู่
var lastNotiId = localStorage.getItem(`lastNotiId_${userId}`) ? parseInt(localStorage.getItem(`lastNotiId_${userId}`)) : null;
var hasSeenNotifications = localStorage.getItem(`hasSeenNotifications_${userId}`) === 'true'; // ตรวจสอบว่าผู้ใช้เปิด modal ดูแจ้งเตือนแล้วหรือยัง

// Function to fetch notifications and check for new ones
function fetchNotifications() {
    fetch('/Notification/UserNotifications')
        .then(response => response.json())
        .then(notifications => {
            if (notifications.length > 0) {
                // หาค่า NotiId ที่มากที่สุด
                const latestNotiId = Math.max(...notifications.map(notification => notification.NotiId));

                // Debug: log lastNotiId and latestNotiId
                console.log('Last NotiId:', lastNotiId);
                console.log('Latest NotiId:', latestNotiId);

                // Check for new notifications
                if (lastNotiId === null || latestNotiId > lastNotiId) {
                    // ถ้ามีแจ้งเตือนใหม่, เปลี่ยนสีปุ่มเป็นสีแดง
                    btn.style.backgroundColor = '#eccf6a';
                    localStorage.setItem(`hasSeenNotifications_${userId}`, 'false'); // บันทึกว่าแจ้งเตือนยังไม่ได้ถูกเปิดดู
                } else if (!hasSeenNotifications) {
                    // ถ้าไม่มีแจ้งเตือนใหม่แต่ยังไม่ได้เปิด modal, ยังคงแสดงปุ่มสีแดง
                    btn.style.backgroundColor = '#eccf6a';
                }

                // Update lastNotiId to the latest one
                lastNotiId = latestNotiId;
                localStorage.setItem(`lastNotiId_${userId}`, lastNotiId); // Save to localStorage for the specific user
            }
        })
        .catch(error => console.error('Error fetching notifications:', error));
}

// Call the function to check for notifications when the page loads
window.onload = function () {
    fetchNotifications();
};

// Open the modal when the button is clicked
btn.onclick = function (event) {
    event.preventDefault(); // Prevent default link behavior
    if (!isModalOpen) { // Check if the modal is not already open
        fetch('/Notification/UserNotifications')
            .then(response => response.json())
            .then(notifications => {
                const notificationList = document.querySelector('.notification-list');
                notificationList.innerHTML = ''; // Clear existing notifications

                // Display notifications if available
                if (notifications.length === 0) {
                    const noNotificationMessage = document.createElement('li');
                    noNotificationMessage.classList.add('notification-list-item');
                    noNotificationMessage.innerHTML = `
                        <div class="notification-text">
                            <p>No notifications available.</p>
                        </div>
                    `;
                    notificationList.appendChild(noNotificationMessage); // Append the no notifications message
                } else {
                    // Display notifications if available
                    notifications.forEach(notification => {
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

                // Change button color back to normal when opening the modal
                btn.style.backgroundColor = ''; // Reset to default color
                localStorage.setItem(`hasSeenNotifications_${userId}`, 'true'); // บันทึกว่าผู้ใช้เปิด modal ดูแจ้งเตือนแล้ว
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
document.getElementById('profile').addEventListener('click', function (event) {
    var dropdown = document.getElementById('dropdown');
    dropdown.style.display = dropdown.style.display === 'block' ? 'none' : 'block';
    event.stopPropagation(); // ป้องกันการเกิด event bubbling
});

// ปิด dropdown เมื่อคลิกที่อื่น
document.addEventListener('click', function (event) {
    var isClickInside = document.getElementById('profile').contains(event.target);
    if (!isClickInside) {
        document.getElementById('dropdown').style.display = 'none';
    }
});
