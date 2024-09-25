$(document).ready(function () {

    async function fetchEvents() {
        $.ajax({
            url: '/Home/Myget',
            type: 'GET',
            contentType: 'application/json',
            success: function (response) {
                var eventsContainer = $('#event-post-card');
                eventsContainer.empty();

                if (response && Array.isArray(response.activities)) {
                    response.activities.forEach(function (eventData, index) {
                        console.log('ActivityId', eventData.ActivityId)
                        let memberCount = eventData.MemberCount; // Make sure this is defined
                        let memberJoinedCount = eventData.MemberJoinedCount || 0; // Initialize joined count
                        
                        var cardHtml = `
                            <div class="activity-post-card">
                                <button class="activity-join-button" id="joinButton${index}" >Join</button>
                                <div class="activity-post-header">
                                    <div class="profile-info">
                                        <div class="activity-avatar">
                                            <img src="/img/${eventData.ProfileImg}" alt="Profile Picture" class="activity-avatar">
                                        </div>
                                        <div class="activity-username">${eventData.Username || 'No Username'}</div>
                                    </div>
                                    <div class="activity-post-info">
                                        <div class="activity-post-header-row">
                                            <div class="activity-post-title">${eventData.Title || 'No Title'}</div>
                                            <div class="activity-post-date-time">
                                                <div class="activity-post-date">${eventData.ActivityDate || 'No Date'}</div>
                                                <div class="activity-post-time">${eventData.ActivityTime || 'No Time'}</div>
                                            </div>
                                        </div>
                                        <div class="activity-post-details">${eventData.Detail || 'No Details'}</div>
                                        <div class="activity-comments" id="memberCount${index}">${memberJoinedCount}/${memberCount || 'N/A'}</div>
                                    </div>
                                </div>
                            </div>
                            <div class="activity-comment-section">
                                <label class="open-modal-button" data-activity-id="${eventData.ActivityId}" data-modal-id="commentModal${index}">Comment</label>
                            </div>

                            <!-- Modal Structure -->
                            <div id="commentModal${index}" class="modal">
                                <div class="modal-content">
                                    <span class="close-modal">&times;</span>
                                    <h3 class="post-name-modal-comment">Post : ${eventData.Title || 'No Title'}</h3>
                                    <div class="comment-container" id="commentContainer${index}">
                                        <!-- Comments will be dynamically loaded here -->
                                    </div>

                                    <!-- Input comments here -->
                                    <div class="comment-input-container">
                                        <input type="text" placeholder="Add a comment..." class="comment-input" id="commentInput${index}">
                                        <div class="send-comment-button" data-activity-id="${eventData.ActivityId}" id="sendCommentButton${index}">
                                            <img src="https://cdn-icons-png.flaticon.com/512/3024/3024593.png" alt="Send Message" width="20px">
                                        </div>
                                    </div>
                                </div>
                            </div>
                        `;

                        eventsContainer.prepend(cardHtml);

                        // Attach click event for opening modals inside the loop
                        $(`.open-modal-button[data-modal-id="commentModal${index}"]`).on('click', function () {
                            const activityId = eventData.ActivityId;
                            const modalId = $(this).data('modal-id');
                            loadComments(activityId, index);
                            $('#' + modalId).show();  // Show the modal
                        });

                        // Join button functionality
                        document.getElementById(`joinButton${index}`).addEventListener('click', function () {
                            memberJoinedCount++;
                            document.getElementById(`memberCount${index}`).innerHTML = `${memberJoinedCount}/${memberCount}`;

                            if (memberJoinedCount >= memberCount) {
                                this.disabled = true;
                            }
                        });
                    });

                    // Attach click event for send comment button
                    $('.send-comment-button').on('click', function () {
                        const activityId = $(this).data('activity-id'); // Get activity ID
                        const index = $(this).closest('.modal').attr('id').replace('commentModal', ''); // Get index from modal ID
                        submitComment(activityId, index);
                    });

                    // Attach click event for closing modals
                    $('.close-modal').on('click', function () {
                        $(this).closest('.modal').hide();
                    });

                    // Close modal when clicking outside of it
                    $(window).on('click', function (e) {
                        if ($(e.target).hasClass('modal')) {
                            $(e.target).hide();
                        }
                    });

                } else {
                    console.log('Invalid response format:', response);
                    $('#event-post-card').html('<p>No events found or invalid response format.</p>');
                }
            },
            error: function (xhr, status, error) {
                alert('Error: ' + xhr.responseText);
                console.error('An error occurred:', error);
                $('#event-post-card').html('<p>An error occurred while fetching events.</p>');
            }
        });
    }

    // Function to load comments by activity_id
    function loadComments(activityId, index) {
        $.ajax({
            url: '/Home/GetComments',
            type: 'GET',
            data: { activity_id: activityId },
            success: function (response) {
                var commentContainer = $(`#commentContainer${index}`);
                commentContainer.empty();

                if (response && Array.isArray(response.comments)) {
                    if (response.comments.length === 0) {
                        commentContainer.html('<p>No Comments</p>');
                    } else {
                        response.comments.forEach(function (comment) {
                            var commentHtml = `
                            <div class="comment">
                                <div class="comment-avatar">
                                    <img src="/img/${comment.ProfileImg}" alt="Profile Picture" class="comment-avatar">
                                </div>
                                <div class="comment-details">
                                    <div class="comment-username">${comment.Username || 'Anonymous'}</div>
                                    <div class="comment-text">${comment.comment_txt}</div>
                                    <div class="comment-time">${timeAgo(comment.create_at)}</div>
                                </div>
                            </div>
                        `;
                            commentContainer.append(commentHtml);
                        });
                    }
                } else {
                    commentContainer.html('<p>No Comments</p>');
                }
            },
            error: function (xhr, status, error) {
                console.error('An error occurred while fetching comments:', error);
                var commentContainer = $(`#commentContainer${index}`);
                commentContainer.html('<p>No Comments</p>');
            }
        });
    }

    function getAccountId() {
        return new Promise((resolve, reject) => {
            $.ajax({
                url: '/Home/GetAccountId',
                type: 'GET',
                success: function (response) {
                    console.log('Received Account ID:', response.accountId);
                    if (response.accountId) {
                        resolve(response.accountId);
                    } else {
                        reject('No account ID found');
                    }
                },
                error: function (xhr, status, error) {
                    console.error('Unable to get Account ID:', error);
                    reject(error);
                }
            });
        });
    }

    // function for new comments
    function submitComment(activityId, index) {
        const commentInput = $(`#commentInput${index}`);
        const commentText = commentInput.val().trim();

        if (commentText) {
            getAccountId().then(accountId => {
                
                if (accountId) { 
                    const commentData = {
                        activityId: activityId, 
                        commentText: commentText, 
                        createAt: new Date().toISOString(), 
                        commenterId: accountId
                    };

                    console.log('Data', commentData)

                    $.ajax({
                        url: '/Home/AddComment',
                        type: 'POST',
                        contentType: 'application/json',
                        data: JSON.stringify(commentData),
                        success: function (response) {
                            console.log('Comment added successfully:', response);
                            commentInput.val('');
                            loadComments(activityId, index);
                        },
                        error: function (xhr, status, error) {
                            console.error('Error occurred while adding comment:', error);
                            alert('Error: ' + xhr.responseText);
                        }
                    });
                } else {
                    alert('Account ID not found.');
                }
            }).catch(error => {
                console.error('Unable to get Account ID:', error);
            });
        } else {
            alert('Please enter a comment!');
        }
    }

    async function submitForm() {
        getAccountId().then(accountId => {
            const formData = {
                account_id: accountId || null,
                Title: $('#title').val(),
                Detail: $('#detail').val(),
                Username: '' || null,
                ProfileImg: '' || null,
                ActivityDate: $('#activityDate').val(),
                ActivityTime: $('#activityTime').val() + ':00',
                ClosingDate: $('#closingDate').val(),
                ClosingTime: $('#closingTime').val() + ':00',
                MemberCount: parseInt($('#memberCount').val(), 10),
                MemberJoinedCount: 0,
                ActivityType: $('#ActivityType').val(),
                StatusClosing: false
            };

            $.ajax({
                url: '/Home/Myposts',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(formData),
                success: function (response) {
                    console.log('Post saved successfully', response);
                    fetchEvents();
                },
                error: function (xhr, status, error) {
                    console.error('Error occurred:', error);
                    alert('Error: ' + xhr.responseText);
                }
            });
        }).catch(error => {
            console.error('Unable to get Account ID:', error);
        });
    }

    function timeAgo(date) {
        const now = new Date();
        const seconds = Math.floor((now - new Date(date)) / 1000);
        let interval = Math.floor(seconds / 31536000);

        if (interval >= 1) return interval + " years ago";
        interval = Math.floor(seconds / 2592000);
        if (interval >= 1) return interval + " months ago";
        interval = Math.floor(seconds / 86400);
        if (interval >= 1) return interval + " days ago";
        interval = Math.floor(seconds / 3600);
        if (interval >= 1) return interval + " hours ago";
        interval = Math.floor(seconds / 60);
        if (interval >= 1) return interval + " mintes ago";
        return "a few seconds ago";
    }


    $('#what-the-form').on('submit', function (e) {
        e.preventDefault();
        submitForm();
    });

    $('.activity-form').on('submit', function (e) {
        e.preventDefault();
        fetchEvents();
    });

    fetchEvents();
});
