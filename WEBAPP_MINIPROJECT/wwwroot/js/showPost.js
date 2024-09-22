function fetchEvents() {
    $.ajax({
        url: '@Url.Action("Myget", "Home")',
        type: 'GET',
        contentType: 'application/json',
        success: function (response) {
            console.log(response); // Log the response to see its structure
            var eventsContainer = $('#event-post-card');
            eventsContainer.empty(); // Clear the container

            if (response && Array.isArray(response.activities)) {
                response.activities.forEach(function (event, index) {
                    // Create a card for each event
                    var cardHtml = `
                        <div class="activity-post-card">
                            <button class="activity-join-button">Join</button>
                            <div class="activity-post-header">
                                <div class="profile-info">
                                    <div class="activity-avatar"></div>
                                    <div class="activity-username">${event.Username || 'No Username'}</div>
                                </div>
                                <div class="activity-post-info">
                                    <div class="activity-post-header-row">
                                        <div class="activity-post-title">${event.Title || 'No Title'}</div>
                                        <div class="activity-post-date-time">
                                            <div class="activity-post-date">${event.ActivityDate || 'No Date'}</div>
                                            <div class="activity-post-time">${event.ActivityTime || 'No Time'}</div>
                                        </div>
                                    </div>
                                    <div class="activity-post-details">${event.Detail || 'No Details'}</div>
                                    <div class="activity-comments">0/${event.MemberJoinedCount/event.MemberCount || 'N/A'}</div>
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
                console.error('Invalid response format:', response);
                $('#event-post-card').html('<p>No events found or invalid response format.</p>');
            }
        },
        error: function (xhr, status, error) {
            console.error('An error occurred:', error);
            $('#event-post-card').html('<p>An error occurred while fetching events.</p>');
        }
    });
}
fetchEvents();