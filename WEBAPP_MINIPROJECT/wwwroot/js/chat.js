function escapeHTML(html) {
    var div = document.createElement('div');
    div.appendChild(document.createTextNode(html));
    return div.innerHTML;
}

let chatInterval;

$('.group-item').on('click', function () {
    const groupId = $(this).data('group');
    console.log("Current groupId on click: ", groupId);
    $('#create-group-submit-btn').attr('data-group-id', groupId);

    $('#placeholder').hide();
    $('#chatHeader').show();
    $('#messageContainer').show();
    $('#chatFooter').show();

    loadMessages(groupId);

    chatInterval = setInterval(function () {
        loadMessages(groupId);
    }, 1000);
});

function loadMessages(groupId) {
    $.ajax({
        url: '/Home/getMessage',
        type: 'GET',
        data: { chatGroupId: groupId },
        success: function (response) {
            var chatContainer = $('#messageContainer');
            $('#placeholder').remove();
            $('.message-input').remove();
            chatContainer.empty();

            $('#chatHeader').html(`
                <div class="chat-header">
                    <a>
                        <img src="/img/${response.GroupImg}" alt="GroupImg" class="group-icon">
                        <div class="chat-span">
                            <span>${escapeHTML(response.GroupName)}</span>
                        </div>
                    </a>
                    <button id="userIconButton" class="user-icon-button" data-group-id="${response.GroupID}">
                        <img src="https://cdn-icons-png.flaticon.com/512/1769/1769090.png" alt="User Icon" class="user-icon">
                    </button>
                </div>
            `);

            if (response && response.Messages && response.Messages.length > 0) {
                response.Messages.forEach(function (message) {
                    console.log('info', message)
                    var messageHtml;
                    if (message.IsCurrentUser) {
                        messageHtml = `
                            <div style="text-align: right; margin-right: 4%;">
                                <span class="username">${escapeHTML(message.Username)}</span>
                            </div>
                            <div class="sendMessage">
                                <span class="time">${formatTime(message.Timestamp)}</span>
                                <span class="message" id="messageUser">${escapeHTML(message.Message)}</span>                                
                                <img src="${message.ProfileImg}" alt="${escapeHTML(message.Username)}" class="user-icon">
                            </div>`;
                    } else {
                        messageHtml = `
                            <div style="margin-left: 4%;">
                                <span class="username">${escapeHTML(message.Username)}</span>
                            </div>
                            <div class="receiveMessage">
                                <img src="${message.ProfileImg}" alt="${escapeHTML(message.Username)}" class="user-icon">
                                <span class="message" id="messageUser">${escapeHTML(message.Message)}</span>
                                <span class="time">${formatTime(message.Timestamp)}</span>
                            </div>`;
                    }
                    chatContainer.append(messageHtml);
                });
            } else {
                chatContainer.append(`
                    <div class="no-messages" style="text-align: center; margin: 20px;">
                        <span>Send a message to start a conversation!</span>
                    </div>
                `);
            }

            $('#chatFooter').html(`
                <div class="chat-footer">
                    <input type="text" id="messageInput" placeholder="Send a message...">
                    <button id="sendMessageButton"><img src="https://img5.pic.in.th/file/secure-sv1/send_7091803.png" alt="send 7091803" border="0"></button>
                </div>
            `);

            chatContainer.scrollTop(chatContainer[0].scrollHeight);
            chatContainer.animate({ scrollTop: chatContainer[0].scrollHeight }, 500);
        },
        error: function () {
            alert('Failed to load chat messages.');
        }
    });
}

$('.group-item').on('click', function () {
    clearInterval(chatInterval);
});

$(document).on('click', '#userIconButton', function () {
    var groupId = $(this).data('group-id');
    loadMembers(groupId);
    $('#create-group-submit-btn').attr('data-group-id', groupId);
});

var currentUserId;
function loadCurrentUserId() {
    $.ajax({
        url: '/Home/GetAccountId',
        type: 'GET',
        success: function (response) {
            if (response && response.accountId) {
                currentUserId = response.accountId;
            }
        },
        error: function () {
            console.error('Failed to get account ID.');
        }
    });
}

$(document).ready(function () {
    loadCurrentUserId();
});

function loadMembers(groupId) {
    $.ajax({
        url: '/Home/GetGroupMembers',
        type: 'GET',
        data: { groupId: groupId },
        success: function (response) {
            var memberList = $('.modal-group-user-list');
            memberList.empty();
            $('#create-group-submit-btn').attr('data-group-id', groupId);
            $('#create-group-submit-btn').attr('disabled', false).removeClass('button-disabled');

            if (response && response.length > 0) {
                var owner = response[0];
                var ownerId = owner.account_id;
                response.forEach(function (member) {
                    var memberHtml = `
                        <li>
                            <img src="/img/${member.ProfileImg}" alt="${escapeHTML(member.Username)}" class="group-icon">
                            <span>${escapeHTML(member.Username)}</span>
                        </li>`;
                    memberList.append(memberHtml);
                });

                console.log('info_current', currentUserId)
                console.log('info_owner', ownerId)
                if (currentUserId !== ownerId) {
                    $('#create-group-submit-btn').attr('disabled', true).addClass('button-disabled');
                }

            } else {
                memberList.append('<li>No members found in this group.</li>');
                $('#create-group-submit-btn').attr('disabled', true).addClass('button-disabled');
            }
            $('#viewMember').show();
        },
        error: function () {
            alert('Failed to load group members.');
        }
    });
}


$(document).on('click', '#create-group-close-btn', function (e) {
    e.preventDefault();
    $('#create-group-submit-btn').attr('data-group-id', "");
    $('#viewMember').hide();
});

// Get AvailableMembers
$(document).on('click', '#create-group-submit-btn', function () {

    var groupId = $(this).attr('data-group-id');
    console.log("Current groupId on click: ", groupId);

    $('.modal-group-user-list').empty();
    var userList = $('.modal-group-user-list');
    userList.empty();

    $.ajax({
        url: '/Home/GetAvailableMembers',
        type: 'GET',
        data: { groupId: groupId },
        success: function (response) {
            console.log(response)
            var userList = $('.modal-group-user-list');
            userList.empty();

            if (response && response.length > 0) {
                response.forEach(function (user) {
                    console.log('info', user)
                    var userItem = `
                        <li class="user-item">
                            <img src="/img/${user.ProfileImg}" alt="${escapeHTML(user.Username)}" class="group-icon">
                            <span>${escapeHTML(user.Username)}</span>
                            <div class="checkbox-container">
                                <input type="checkbox" name="user" value="${user.account_id}">
                            </div>
                        </li>`;
                    userList.append(userItem);
                });

                $('#newMemberModal').show();
            } else {
                userList.append('<li>No available members found.</li>');
            }
        },
        error: function () {
            alert('Failed to load available members.');
        }
    });
});

function filterUserList() {
    const searchInput = document.getElementById('searchUserInput').value.toLowerCase();
    const userItems = document.querySelectorAll('.user-item');

    userItems.forEach(item => {
        const userName = item.querySelector('span').textContent.toLowerCase();

        if (userName.includes(searchInput)) {
            item.style.display = '';
        } else {
            item.style.display = 'none';
        }
    });
}
document.getElementById('searchUserInput').addEventListener('input', filterUserList);

// send new message
$(document).on('click', '#sendMessageButton', function () {
    sendMessage();
});

$(document).on('keypress', '#messageInput', function (event) {
    if (event.which === 13) { 
        event.preventDefault(); 
        sendMessage();
    }
});

function sendMessage() {
    var messageInput = $('#messageInput').val().trim();
    var groupId = $('#create-group-submit-btn').attr('data-group-id');

    if (messageInput && groupId) {
        $.ajax({
            url: '/Home/SendMessage',
            type: 'POST',
            data: {
                groupId: groupId,
                message: messageInput
            },
            success: function (response) {
                console.log('info', response);
                if (response.success) {
                    $('#messageInput').val('');
                    $('.no-messages').remove();
                    var chatContainer = $('#messageContainer');
                    var messageHtml = `
                        <div style="text-align: right; margin-right: 5%;">
                            <span class="username">${escapeHTML(response.Username)}</span>
                        </div>
                        <div class="sendMessage">
                            <span class="time">${formatTime(response.Timestamp)} </span>
                            <span class="message">${escapeHTML(response.Message)}</span>
                            <img src="${response.ProfileImg}" alt="${escapeHTML(response.Username)}" class="user-icon">
                        </div>
                    `;
                    chatContainer.append(messageHtml);
                    chatContainer.scrollTop(chatContainer[0].scrollHeight);
                    chatContainer.animate({ scrollTop: chatContainer[0].scrollHeight }, 500);
                } else {
                    alert('Failed to send message.');
                }
            },
            error: function () {
                alert('Error sending message.');
            }
        });
    } else {
        alert('Please enter a message.');
    }
}

function formatTime(timestamp) {
    const time = new Date(timestamp);
    const hours = String(time.getHours()).padStart(2, '0');
    const minutes = String(time.getMinutes()).padStart(2, '0');
    return `${hours}:${minutes}`;
}

// Add member into group
$(document).on('click', '#new-member-add-btn', function () {
    var selectedUsers = [];
    $('input[name="user"]:checked').each(function () {
        selectedUsers.push($(this).val());
    });

    var groupId = $('#create-group-submit-btn').attr('data-group-id');

    if (selectedUsers.length === 0) {
        alert('Please select at least one user.');
        return;
    }

    $.ajax({
        url: '/Home/GetActivityIdByGroupId',
        type: 'GET',
        data: { groupId: groupId },
        success: function (response) {
            var activityId = response.activity_id;
            var totalAdded = 0;

            selectedUsers.forEach(function (accountId) {
                $.ajax({
                    url: '/Home/Joined',
                    type: 'POST',
                    contentType: 'application/json',
                    data: JSON.stringify({ activity_id: activityId, account_id: accountId }),
                    success: function (response) {
                        console.log(`User with account_id ${accountId} added successfully.`);
                        totalAdded++;
                        if (totalAdded === selectedUsers.length) {
                            $('#newMemberModal').hide();
                        }
                    },
                    error: function (xhr, status, error) {
                        console.error(`Failed to add user with account_id ${accountId}: ${error}`);
                    }
                });
            });
        },
        error: function (xhr, status, error) {
            console.error('Error fetching activity_id:', error);
        }
    });
});

// old code by noey from createGroupModal.js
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

});