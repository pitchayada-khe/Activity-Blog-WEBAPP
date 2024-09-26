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

    const chatSection = document.getElementById('chatSection');

    // Store chat content for each group
    const chatContent = {
        group1: `
        <div class="chat-header">
            <a>
                <img src="https://cdn-icons-png.flaticon.com/512/1256/1256650.png" alt="Group 1" class="group-icon">
                <div class="chat-span">
                    <span>กลุ่ม1</span>
                </div>
            </a>
            <button id="userIconButton" class="user-icon-button">
                <img src="https://cdn-icons-png.flaticon.com/512/1769/1769090.png" alt="User Icon" class="user-icon">
            </button>
        </div>
        <div class="chat-body">
            <div class="receiveMessage">
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135715.png" alt="User" class="user-icon">
                <span>สวัสดีฮะ</span>
            </div>
            <div class="sendMessage">
                <span>สวัสดีจ้า</span>
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135789.png" alt="User" class="user-icon">
            </div>
            <div class="receiveMessage">
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135715.png" alt="User" class="user-icon">
                <div class="receiveMessage2">
                    <img src="https://th.bing.com/th/id/OIP.sTDtIV52rW8l3aQ71eo72QHaEo?rs=1&pid=ImgDetMain" alt="Image">
                </div>
            </div>
            <div class="sendMessage">
                <span>สวัสดีจ้า</span>
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135789.png" alt="User" class="user-icon">
            </div>
            <div class="sendMessage">
                <span>สวัสดีจ้า</span>
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135789.png" alt="User" class="user-icon">
            </div>
            <div class="sendMessage">
                <span>สวัสดีจ้า</span>
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135789.png" alt="User" class="user-icon">
            </div>
            <div class="receiveMessage">
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135715.png" alt="User" class="user-icon">
                <div class="receiveMessage2">
                    <img src="https://th.bing.com/th/id/OIP.sTDtIV52rW8l3aQ71eo72QHaEo?rs=1&pid=ImgDetMain" alt="Image">
                </div>
            </div>
            <div class="receiveMessage">
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135715.png" alt="User" class="user-icon">
                <div class="receiveMessage2">
                    <img src="https://th.bing.com/th/id/OIP.sTDtIV52rW8l3aQ71eo72QHaEo?rs=1&pid=ImgDetMain" alt="Image">
                </div>
            </div>
        </div>
        </div>
        <div class="chat-footer">
            <input type="text" placeholder="Send a message...">
            <button><img src="https://cdn-icons-png.flaticon.com/512/3024/3024593.png" alt="Send Message"></button>
        </div>`,

        group2: `
        <div class="chat-header">
            <a>
                <img src="https://cdn-icons-png.flaticon.com/512/1256/1256650.png" alt="Group 2" class="group-icon">
                <div class="chat-span">
                    <span>กลุ่ม2</span>
                </div>
            </a>
            <button id="userIconButton" class="user-icon-button">
                <img src="https://cdn-icons-png.flaticon.com/512/1769/1769090.png" alt="User Icon" class="user-icon">
            </button>
        </div>
        <div class="chat-body">
            <div class="receiveMessage">
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135715.png" alt="User" class="user-icon">
                <span>สวัสดีฮะ</span>
            </div>
            <div class="sendMessage">
                <span>สวัสดีจ้า</span>
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135789.png" alt="User" class="user-icon">
            </div>
            <div class="receiveMessage">
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135715.png" alt="User" class="user-icon">
                <div class="receiveMessage2">
                    <img src="https://th.bing.com/th/id/OIP.sTDtIV52rW8l3aQ71eo72QHaEo?rs=1&pid=ImgDetMain" alt="Image">
                </div>
            </div>
            <div class="sendMessage">
                <span>สวัสดีจ้า</span>
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135789.png" alt="User" class="user-icon">
            </div>
            <div class="sendMessage">
                <span>สวัสดีจ้า</span>
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135789.png" alt="User" class="user-icon">
            </div>
            <div class="sendMessage">
                <span>สวัสดีจ้า</span>
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135789.png" alt="User" class="user-icon">
            </div>
            <div class="receiveMessage">
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135715.png" alt="User" class="user-icon">
                <div class="receiveMessage2">
                    <img src="https://th.bing.com/th/id/OIP.sTDtIV52rW8l3aQ71eo72QHaEo?rs=1&pid=ImgDetMain" alt="Image">
                </div>
            </div>
            <div class="receiveMessage">
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135715.png" alt="User" class="user-icon">
                <div class="receiveMessage2">
                    <img src="https://th.bing.com/th/id/OIP.sTDtIV52rW8l3aQ71eo72QHaEo?rs=1&pid=ImgDetMain" alt="Image">
                </div>
            </div>
        </div>
        </div>
        <div class="chat-footer">
            <input type="text" placeholder="Send a message...">
            <button><img src="https://cdn-icons-png.flaticon.com/512/3024/3024593.png" alt="Send Message"></button>
        </div>`,

        group3: `
        <div class="chat-header">
            <a>
                <img src="https://cdn-icons-png.flaticon.com/512/1256/1256650.png" alt="Group 3" class="group-icon">
                <div class="chat-span">
                    <span>กลุ่ม3</span>
                </div>
            </a>
            <button id="userIconButton" class="user-icon-button">
                <img src="https://cdn-icons-png.flaticon.com/512/1769/1769090.png" alt="User Icon" class="user-icon">
            </button>
        </div>
        <div class="chat-body">
            <div class="receiveMessage">
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135715.png" alt="User" class="user-icon">
                <span>สวัสดีฮะ</span>
            </div>
            <div class="sendMessage">
                <span>สวัสดีจ้า</span>
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135789.png" alt="User" class="user-icon">
            </div>
            <div class="receiveMessage">
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135715.png" alt="User" class="user-icon">
                <div class="receiveMessage2">
                    <img src="https://th.bing.com/th/id/OIP.sTDtIV52rW8l3aQ71eo72QHaEo?rs=1&pid=ImgDetMain" alt="Image">
                </div>
            </div>
            <div class="sendMessage">
                <span>สวัสดีจ้า</span>
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135789.png" alt="User" class="user-icon">
            </div>
            <div class="sendMessage">
                <span>สวัสดีจ้า</span>
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135789.png" alt="User" class="user-icon">
            </div>
            <div class="sendMessage">
                <span>สวัสดีจ้า</span>
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135789.png" alt="User" class="user-icon">
            </div>
            <div class="receiveMessage">
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135715.png" alt="User" class="user-icon">
                <div class="receiveMessage2">
                    <img src="https://th.bing.com/th/id/OIP.sTDtIV52rW8l3aQ71eo72QHaEo?rs=1&pid=ImgDetMain" alt="Image">
                </div>
            </div>
            <div class="receiveMessage">
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135715.png" alt="User" class="user-icon">
                <div class="receiveMessage2">
                    <img src="https://th.bing.com/th/id/OIP.sTDtIV52rW8l3aQ71eo72QHaEo?rs=1&pid=ImgDetMain" alt="Image">
                </div>
            </div>
        </div>
        </div>
        <div class="chat-footer">
            <input type="text" placeholder="Send a message...">
            <button><img src="https://cdn-icons-png.flaticon.com/512/3024/3024593.png" alt="Send Message"></button>
        </div>`,

        group4: `
        <div class="chat-header">
            <a>
                <img src="https://cdn-icons-png.flaticon.com/512/1256/1256650.png" alt="Group 4" class="group-icon">
                <div class="chat-span">
                    <span>กลุ่ม4</span>
                </div>
            </a>
            <button id="userIconButton" class="user-icon-button">
                <img src="https://cdn-icons-png.flaticon.com/512/1769/1769090.png" alt="User Icon" class="user-icon">
            </button>
        </div>
        <div class="chat-body">
            <div class="receiveMessage">
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135715.png" alt="User" class="user-icon">
                <span>สวัสดีฮะ</span>
            </div>
            <div class="sendMessage">
                <span>สวัสดีจ้า</span>
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135789.png" alt="User" class="user-icon">
            </div>
            <div class="receiveMessage">
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135715.png" alt="User" class="user-icon">
                <div class="receiveMessage2">
                    <img src="https://th.bing.com/th/id/OIP.sTDtIV52rW8l3aQ71eo72QHaEo?rs=1&pid=ImgDetMain" alt="Image">
                </div>
            </div>
            <div class="sendMessage">
                <span>สวัสดีจ้า</span>
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135789.png" alt="User" class="user-icon">
            </div>
            <div class="sendMessage">
                <span>สวัสดีจ้า</span>
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135789.png" alt="User" class="user-icon">
            </div>
            <div class="sendMessage">
                <span>สวัสดีจ้า</span>
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135789.png" alt="User" class="user-icon">
            </div>
            <div class="receiveMessage">
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135715.png" alt="User" class="user-icon">
                <div class="receiveMessage2">
                    <img src="https://th.bing.com/th/id/OIP.sTDtIV52rW8l3aQ71eo72QHaEo?rs=1&pid=ImgDetMain" alt="Image">
                </div>
            </div>
            <div class="receiveMessage">
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135715.png" alt="User" class="user-icon">
                <div class="receiveMessage2">
                    <img src="https://th.bing.com/th/id/OIP.sTDtIV52rW8l3aQ71eo72QHaEo?rs=1&pid=ImgDetMain" alt="Image">
                </div>
            </div>
        </div>
        </div>
        <div class="chat-footer">
            <input type="text" placeholder="Send a message...">
            <button><img src="https://cdn-icons-png.flaticon.com/512/3024/3024593.png" alt="Send Message"></button>
        </div>`,

        group5: `
        <div class="chat-header">
            <a>
                <img src="https://cdn-icons-png.flaticon.com/512/1256/1256650.png" alt="Group 5" class="group-icon">
                <div class="chat-span">
                    <span>กลุ่ม5</span>
                </div>
            </a>
            <button id="userIconButton" class="user-icon-button">
                <img src="https://cdn-icons-png.flaticon.com/512/1769/1769090.png" alt="User Icon" class="user-icon">
            </button>
        </div>
        <div class="chat-body">
            <div class="receiveMessage">
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135715.png" alt="User" class="user-icon">
                <span>สวัสดีฮะ</span>
            </div>
            <div class="sendMessage">
                <span>สวัสดีจ้า</span>
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135789.png" alt="User" class="user-icon">
            </div>
            <div class="receiveMessage">
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135715.png" alt="User" class="user-icon">
                <div class="receiveMessage2">
                    <img src="https://th.bing.com/th/id/OIP.sTDtIV52rW8l3aQ71eo72QHaEo?rs=1&pid=ImgDetMain" alt="Image">
                </div>
            </div>
            <div class="sendMessage">
                <span>สวัสดีจ้า</span>
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135789.png" alt="User" class="user-icon">
            </div>
            <div class="sendMessage">
                <span>สวัสดีจ้า</span>
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135789.png" alt="User" class="user-icon">
            </div>
            <div class="sendMessage">
                <span>สวัสดีจ้า</span>
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135789.png" alt="User" class="user-icon">
            </div>
            <div class="receiveMessage">
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135715.png" alt="User" class="user-icon">
                <div class="receiveMessage2">
                    <img src="https://th.bing.com/th/id/OIP.sTDtIV52rW8l3aQ71eo72QHaEo?rs=1&pid=ImgDetMain" alt="Image">
                </div>
            </div>
            <div class="receiveMessage">
                <img src="https://cdn-icons-png.flaticon.com/512/3135/3135715.png" alt="User" class="user-icon">
                <div class="receiveMessage2">
                    <img src="https://th.bing.com/th/id/OIP.sTDtIV52rW8l3aQ71eo72QHaEo?rs=1&pid=ImgDetMain" alt="Image">
                </div>
            </div>
        </div>
        </div>
        <div class="chat-footer">
            <input type="text" placeholder="Send a message...">
            <button><img src="https://cdn-icons-png.flaticon.com/512/3024/3024593.png" alt="Send Message"></button>
        </div>`,
        // Add more groups...
    };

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