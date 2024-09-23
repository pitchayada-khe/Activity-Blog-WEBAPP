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
                        let memberCount = eventData.MemberCount; // Make sure this is defined
                        let memberJoinedCount = eventData.MemberJoinedCount || 0; // Initialize joined count

                        var cardHtml = `
                        <div class="activity-post-card">
                            <button class="activity-join-button" id="joinButton${index}">Join</button>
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
                            <label class="open-modal-button" data-modal-id="commentModal${index}">Comment</label>
                        </div>
                    `;

                        eventsContainer.prepend(cardHtml);

                        document.getElementById(`joinButton${index}`).addEventListener('click', function () {
                            memberJoinedCount++;
                            document.getElementById(`memberCount${index}`).innerHTML = `${memberJoinedCount}/${memberCount}`;

                            if (memberJoinedCount >= memberCount) {
                                this.disabled = true;
                            }
                        });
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

    function getAccountId() {
        return new Promise((resolve, reject) => {
            $.ajax({
                url: '/Home/GetAccountId',
                type: 'GET',
                success: function (response) {
                    console.log('Received Account ID:', response.accountId);
                    resolve(response.accountId);
                },
                error: function (xhr, status, error) {
                    console.error('Unable to get Account ID:', error);
                    reject(error);
                }
            });
        });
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
                StatusCLosing: false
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

    $('#what-the-form').on('submit', function (e) {
        e.preventDefault();
        submitForm();
    });
    fetchEvents();
});
