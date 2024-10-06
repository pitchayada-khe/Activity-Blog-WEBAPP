$(document).ready(function () {
    function formatTime(timeString) {
        const date = new Date(`1970-01-01T${timeString}Z`);
        const hours = String(date.getUTCHours()).padStart(2, '0');
        const minutes = String(date.getUTCMinutes()).padStart(2, '0');
        return `${hours}:${minutes}`;
    }
    function formatDate(dateString) {
        const date = new Date(dateString);
        const year = date.getFullYear();
        const month = String(date.getMonth() + 1).padStart(2, '0');
        const day = String(date.getDate()).padStart(2, '0');
        return `${year}-${month}-${day}`;
    }

    function escapeHTML(html) {
        var div = document.createElement('div');
        div.appendChild(document.createTextNode(html));
        return div.innerHTML;
    }

    async function fetchEvents() {
        $.ajax({
            url: '/Home/Myget',
            type: 'GET',
            contentType: 'application/json',
            success: async function (response) {
                var eventsContainer = $('#event-post-card');
                eventsContainer.empty();

                if (response && Array.isArray(response.activities)) {

                    activityIds = [];

                    const activitiesWithStatus = await Promise.all(response.activities.map(async (eventData) => {
                        const accountId = await getAccountId();

                        const checkJoined = {
                            activity_id: eventData.ActivityId,
                            account_id: accountId
                        };

                        const joinedResponse = await $.ajax({
                            url: '/Home/Joined/Check',
                            type: 'POST',
                            contentType: 'application/json',
                            data: JSON.stringify(checkJoined),
                        });

                        const statusClosedResponse = await $.ajax({
                            url: '/Home/CheckStatusClosed',
                            type: 'POST',
                            contentType: 'application/json',
                            data: JSON.stringify({ activity_id: eventData.ActivityId }),
                        });

                        const joinedMaxResponse = await $.ajax({
                            url: '/Home/JoinedMaximum',
                            type: 'POST',
                            contentType: 'application/json',
                            data: JSON.stringify({ activity_id: eventData.ActivityId }),
                        });

                        const checkOwnerResponse = await $.ajax({
                            url: '/Home/CheckOwner',
                            type: 'POST',
                            contentType: 'application/json',
                            data: JSON.stringify({ activity_id: eventData.ActivityId, account_id: accountId }),
                        });

                        checkJoinedActivities(activityIds);
                        checkJoinedMaximum(activityIds);
                        checkStatusClosedPost(activityIds);
                        checkOwner(activityIds);

                        eventData.hasJoined = joinedResponse.hasJoined;
                        eventData.statusClosed = statusClosedResponse.StatusClosed;
                        eventData.JoinedMax = joinedMaxResponse.JoinedMax;
                        eventData.checkOwner = checkOwnerResponse.checkOwner;

                        return eventData;
                    }));

                    activitiesWithStatus.sort((a, b) => {

                        if (a.checkOwner) return -1;
                        if (b.checkOwner) return 1;

                        if (!a.hasJoined && b.hasJoined) return 1;
                        if (a.hasJoined && !b.hasJoined) return -1;

                        if (a.JoinedMax && a.statusClosed && !(b.JoinedMax && b.statusClosed)) return -1;
                        if (!(a.JoinedMax && a.statusClosed) && (b.JoinedMax && b.statusClosed)) return 1;

                        if (a.statusClosed && !b.statusClosed) return -1;
                        if (!a.statusClosed && b.statusClosed) return 1;

                        return b.ActivityId - a.ActivityId;

                    });
                    activitiesWithStatus.forEach(function (eventData, index) {

                        activityIds.push(eventData.ActivityId);

                        let memberCount = eventData.MemberCount;
                        let memberJoinedCount = eventData.MemberJoinedCount || 0;

                        let buttonText = '';
                        if (eventData.statusClosed) {
                            buttonText = 'Closed';
                        } else if (eventData.JoinedMax) {
                            buttonText = 'Max';
                        } else if (eventData.hasJoined) {
                            buttonText = 'Joined';
                        } else {
                            buttonText = 'Join';
                        }

                        const isClosedActivity = eventData.JoinedMax || eventData.StatusClosed;

                        var cardHtml = `
                            <div class="activity-post-card" data-type="${eventData.ActivityType}">
                                <button class="activity-join-button" id="joinButton${index}" method="post" action="@Url.Action("Joined", "Home")">Join</button>
                                <div class="activity-post-header">
                                    <div class="profile-info">
                                        <img src="/img/${eventData.ProfileImg}" alt="Profile Picture" class="activity-avatar">
                                        <div class="activity-username">${escapeHTML(eventData.Username || 'No Username')}</div>
                                        <div class="activity-post-minute-ago"> ${isClosedActivity ? 'closed activity' : `${eventData.TimeUntilActivity}`} </div>
                                    </div>
                                    <div class="activity-post-info">
                                        <div class="activity-post-header-row">
                                            <div class="activity-post-title">${escapeHTML(eventData.Title || 'No Title')}</div>
                                        </div>
                                        <div class="activity-post-details">${escapeHTML(eventData.Detail || 'No Details')}</div>
                                    </div>
                                    <div class="activity-post-date-time">
                                        <div class="activity-post-date">Activity Date : ${formatDate(eventData.ActivityDate) || 'No Date'}</div>
                                        <div class="activity-post-time">(${formatTime(eventData.ActivityTime) || 'No Time'})</div>
                                    </div>
                                    <div class="activity-post-date-time">
                                        <div class="activity-post-date">Closing Date : ${formatDate(eventData.ClosingDate) || 'No Date'}</div>
                                        <div class="activity-post-time">(${formatTime(eventData.ClosingTime) || 'No Time'})</div>
                                    </div>
                                        <div class="activity-comments" id="memberCount${index}">${memberJoinedCount}/${memberCount || 'N/A'}</div>
                                    </div>
                                </div>
                            </div>
                            <div class="activity-comment-section" data-type="${eventData.ActivityType}" data-activity-id="${eventData.ActivityId}" data-modal-id="commentModal${index}">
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
                                        <input type="text" placeholder="Add a comment..." class="comment-input" data-activity-id="${eventData.ActivityId}" id="commentInput${index}">
                                        <div class="send-comment-button" data-activity-id="${eventData.ActivityId}" id="sendCommentButton${index}">
                                        <div class="send-comment-button-box">
                                            <img src="https://img2.pic.in.th/pic/send.png" alt="send" border="0">
                                        </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        `;
                        eventsContainer.prepend(cardHtml);

                        //Check Post Owner
                        checkOwner(activityIds);

                        // Attach click event for opening modals inside the loop
                        $(`.activity-comment-section[data-modal-id="commentModal${index}"]`).on('click', function () {
                            const activityId = eventData.ActivityId;
                            const modalId = $(this).data('modal-id');
                            loadComments(activityId, index);
                            $('#' + modalId).show();  // Show the modal
                        });

                        // Join button functionality
                        $(`#joinButton${index}`).on('click', async function () {
                            const activityId = eventData.ActivityId;
                            const accountId = await getAccountId();
                            const ownerId = eventData.OwnerId;
                            await memberJoined(activityId, accountId, index);
                        });

                        $('.activity-filter-button').on('click', function () {
                            const filterType = $(this).data('type');

                            $('.activity-post-card').hide();
                            $('.activity-comment-section').hide();

                            if (filterType === 'All') {
                                $('.activity-post-card').show();
                                $('.activity-comment-section').show();
                            } else {
                                $(`.activity-post-card[data-type="${filterType}"]`).show();
                                $(`.activity-comment-section[data-type="${filterType}"]`).show();
                            }

                            const visibleCards = $(`.activity-post-card:visible`);
                            if (filterType === 'All' || visibleCards.length === 0) {
                                if ($('#no-post-message').length === 0) {
                                    $('#event-post-card').append('<div id="no-post-message" class="no-post-message">No posts available for this category</div>');
                                }
                            } else {
                                $('#no-post-message').remove();
                            }
                            $('.activity-filter-button').removeClass('active');
                            $(this).addClass('active');
                        });

                        // Event delegation สำหรับการ submit comment
                        $(document).off('click', '.send-comment-button').on('click', '.send-comment-button', function () {
                            const activityId = $(this).data('activity-id');
                            const index = $(this).attr('id').replace('sendCommentButton', '');
                            submitComment(activityId, index);
                        });

                        $(document).off('keypress', '.comment-input').on('keypress', '.comment-input', function (event) {
                            if (event.which === 13) {
                                event.preventDefault();
                                const index = $(this).attr('id').replace('commentInput', '');
                                const activityId = $(this).data('activity-id');
                                submitComment(activityId, index);
                            }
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

                        // Check joined activities after fetching all events
                        checkJoinedActivities(activityIds);

                        //Check Joined Maximum
                        checkJoinedMaximum(activityIds);

                        //Check Status Post Closed
                        checkStatusClosedPost(activityIds);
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


    async function checkOwner(activityIds) {
        const accountId = await getAccountId();
        for (let i = 0; i < activityIds.length; i++) {
            const checkOwner = {
                activity_id: parseInt(activityIds[i], 10),
                account_id: accountId
            };
            try {
                const response = await $.ajax({
                    url: '/Home/CheckOwner',
                    type: 'POST',
                    contentType: 'application/json',
                    data: JSON.stringify(checkOwner),
                });
                if (response.checkOwner) {
                    $(`#joinButton${i}`).text("Your Post")
                        .css("background-color", "#999999")
                        .prop("disabled", true)
                        .css("cursor", "not-allowed");
                }
            } catch (error) {
                console.error('Error checking owner:', error);
            }
        }
    }

    async function checkJoinedMaximum(activityIds) {
        const accountId = await getAccountId();
        for (let i = 0; i < activityIds.length; i++) {
            const checkJoinedMax = {
                activity_id: parseInt(activityIds[i], 10)
            };
            try {
                const response = await $.ajax({
                    url: '/Home/JoinedMaximum',
                    type: 'POST',
                    contentType: 'application/json',
                    data: JSON.stringify(checkJoinedMax),
                });
                if (response.JoinedMax) {
                    $(`#joinButton${i}`).text("Max")
                        .css("background-color", "#660000")
                        .prop("disabled", true)
                        .css("cursor", "not-allowed");
                }
            } catch (error) {
                console.error('Error checking maximum joined count:', error);
            }
        }
    }

    async function checkStatusClosedPost() {
        const accountId = await getAccountId();
        for (let i = 0; i < activityIds.length; i++) {
            const activityId = activityIds[i];
            const checkClosed = {
                activity_id: parseInt(activityId, 10)
            };
            try {
                const response = await $.ajax({
                    url: '/Home/CheckStatusClosed',
                    type: 'POST',
                    contentType: 'application/json',
                    data: JSON.stringify(checkClosed),
                });
                if (response.StatusClosed) {
                    $(`#joinButton${i}`).text("Closed")
                        .css("background-color", "#999999")
                        .prop("disabled", true)
                        .css("cursor", "not-allowed");

                }
            } catch (error) {
                console.error('Error checking account join status:', error);
            }
        }
    }

    async function checkJoinedActivities() {
        const accountId = await getAccountId();
        for (let i = 0; i < activityIds.length; i++) {
            const activityId = activityIds[i];
            const checkJoined = {
                activity_id: parseInt(activityId, 10),
                account_id: parseInt(accountId, 10)
            };
            try {
                const response = await $.ajax({
                    url: '/Home/Joined/Check',
                    type: 'POST',
                    contentType: 'application/json',
                    data: JSON.stringify(checkJoined),
                });
                if (response.hasJoined) {
                    $(`#joinButton${i}`).text("Joined")
                        .css("background-color", "#00004d")
                        .prop("disabled", true)
                        .css("cursor", "not-allowed");
                }
            } catch (error) {
                console.error('Error checking account join status:', error);
            }
        }
    }

    async function memberJoined(activityId, accountId, index) {
        const joinedButton = $(`#joinButton${index}`);
        if (joinedButton.text() === "Join") {
            try {
                const ActivityJoined = {
                    activity_id: parseInt(activityId, 10),
                    account_id: parseInt(accountId, 10)
                };
                console.log("Activity Joined const", ActivityJoined);
                $.ajax({
                    url: '/Home/Joined',
                    type: 'POST',
                    contentType: 'application/json',
                    data: JSON.stringify(ActivityJoined),
                }).done(function (data) {
                    console.log('Response:', data);
                    let memberCount = parseInt($(`#memberCount${index}`).text().split('/')[1], 10);
                    let memberJoinedCount = parseInt($(`#memberCount${index}`).text().split('/')[0], 10);
                    if (memberJoinedCount < memberCount) {
                        memberJoinedCount++;
                        $(`#memberCount${index}`).text(`${memberJoinedCount}/${memberCount}`);
                        $(joinedButton).text("Joined")
                            .css("background-color", "#00004d")
                            .prop("disabled", true)
                            .css("cursor", "not-allowed");
                    }
                }).fail(function (jqXHR) {
                    alert("You have already joined this activity.");
                });
            } catch (error) {
                console.error('Error checking account join status:', error);
            }
        }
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
                                    <div class="comment-username">${escapeHTML(comment.Username || 'Anonymous')}</div>
                                    <div class="comment-text">${escapeHTML(comment.comment_txt)}</div>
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

                commentContainer.scrollTop(commentContainer[0].scrollHeight);
                commentContainer.animate({ scrollTop: commentContainer[0].scrollHeight }, 500);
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
                            console.log(response)
                            loadComments(activityId, index);
                        },
                        error: function (xhr, status, error) {
                            console.error('Error occurred while adding comment:', error);
                            console.log(xhr.responseText);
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
        try {
            const accountId = await getAccountId();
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

            const response = await $.ajax({
                url: '/Home/Myposts',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(formData),
            });

            console.log('Post saved successfully', response);

            $('#title').val('');
            $('#detail').val('');
            $('#activityDate').val('');
            $('#activityTime').val('');
            $('#closingDate').val('');
            $('#closingTime').val('');
            $('#memberCount').val(1);
            $('#ActivityType').val('Study');

        } catch (error) {
            console.error('Error occurred:', error);
        }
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