
document.addEventListener("DOMContentLoaded", function () {
    setTimeout(() => {
        const posts = document.querySelectorAll('.post-card');
        posts.forEach(post => {
            const closingDateText = post.querySelector('.chat-post-date').innerText;
            const closingDateParts = closingDateText.split(' ');
            const closingDate = closingDateParts[2];
            const closingTime = closingDateParts[3];

            console.log(`Closing Date: ${closingDate}, Closing Time: ${closingTime}`);

            const closingDateTime = new Date(`${closingDate} ${closingTime}`);
            const currentDateTime = new Date();

            console.log(`Closing DateTime: ${closingDateTime}, Current DateTime: ${currentDateTime}`);
            
        });
    }, 100);
});

// check deleted post
function confirmDelete(event) {
    if (!confirm("Are you sure you want to delete this post?")) {
        event.preventDefault();
        return false; 
    }
    return true; 
}

// check unjoin activity
function confirmUnjoin(event) {
    if (!confirm("Are you sure you want to unjoin this activity?")) {
        event.preventDefault();
        return false;
    }
    return true;
}


document.addEventListener('DOMContentLoaded', function () {
    const mypostButton = document.getElementById('mypostButton');
    const activityButton = document.getElementById('activityButton');

    const postColumn = document.querySelector('.post-column');
    const activityColumn = document.querySelector('.activity-column');

    mypostButton.addEventListener('click', function () {
        // Show Mypost content and hide Activity content
        postColumn.classList.add('active');
        postColumn.classList.remove('inactive');
        activityColumn.classList.add('inactive');
        activityColumn.classList.remove('active');

        // Update button active states
        mypostButton.classList.add('active');
        activityButton.classList.remove('active');
    });

    activityButton.addEventListener('click', function () {
        // Show Activity content and hide Mypost content
        activityColumn.classList.add('active');
        activityColumn.classList.remove('inactive');
        postColumn.classList.add('inactive');
        postColumn.classList.remove('active');

        // Update button active states
        activityButton.classList.add('active');
        mypostButton.classList.remove('active');
    });
});