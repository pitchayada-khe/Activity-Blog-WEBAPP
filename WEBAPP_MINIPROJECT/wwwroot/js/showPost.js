$(document).ready(function () {
    function fetchEvents() {        
        $.ajax({
            url: '/Home/Myget',
            type: 'GET',
            contentType: 'application/json',
            success: function (response) {
                var eventsContainer = $('#event-post-card');
                eventsContainer.empty();

                if (response && Array.isArray(response.activities)) {
                    console.log(response.activities);
                    response.activities.forEach(function (eventData, index) {
                        console.log("Creating card for:", eventData);
                        console.log("Event Data:", eventData.Username, eventData.ProfileImg, eventData.Title);

                        var cardHtml = `
                            <div class="activity-post-card">
                                <button class="activity-join-button">Join</button>
                                <div class="activity-post-header">
                                    <div class="profile-info">
                                        <div class="activity-avatar" style="background-image: url('/img/${eventData.ProfileImg || ''}');"></div>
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
                                        <div class="activity-comments">${eventData.MemberJoinedCount || 0}/${eventData.MemberCount || 'N/A'}</div>
                                    </div>
                                </div>
                            </div>
                            <div class="activity-comment-section">
                                <label class="open-modal-button" data-modal-id="commentModal${index}">Comment</label>
                            </div>
                        `;
                        eventsContainer.append(cardHtml);
                    });
                } else {
                    console.log('Invalid response format:', response);
                    $('#event-post-card').html('<p>No events found or invalid response format.</p>');
                }
            },
            error: function (xhr, status, error) {
                alert('Error: ' + xhr.responseText);
                console.error('An error occurred:', error);
                console.log("Response:", response);
                $('#event-post-card').html('<p>An error occurred while fetching events.</p>');
            }
        });
    }

    //function getAccountId() {
    //    return new Promise((resolve, reject) => {
    //        $.ajax({
    //            url: '/Home/GetAccountId',
    //            type: 'GET',
    //            success: function (response) {
    //                console.log('Received Account ID:', response.accountId);
    //                resolve(response.accountId);
    //            },
    //            error: function (xhr, status, error) {
    //                console.error('Unable to get Account ID:', error);
    //                reject(error);
    //            }
    //        });
    //    });
    //}

    $('#what-the-form').on('submit', function (e) {
        e.preventDefault();

        getAccountId().then(accountId => {
            const formData = {
                account_id: accountId || null,
                Title: $('#title').val(),
                Detail: $('#detail').val(),
                ActivityDate: $('#activityDate').val(),
                ActivityTime: $('#activityTime').val() + ':00',
                ClosingDate: $('#closingDate').val(),
                ClosingTime: $('#closingTime').val() + ':00',
                MemberCount: parseInt($('#memberCount').val(), 10),
                MemberJoinedCount: 0,
                ActivityType: $('#ActivityType').val()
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
    });

    fetchEvents();
});
