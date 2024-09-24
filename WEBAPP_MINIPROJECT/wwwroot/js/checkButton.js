
// check closed post
function disableButton(form) {
    const button = form.querySelector('.closePostButton');
    button.disabled = true;
    button.innerText = 'Closed Post';
    button.classList.add('disabled-button'); // เพิ่มคลาสที่ทำให้ปุ่มสีเทา
}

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
        return false; // ยกเลิกการส่งฟอร์ม
    }
    return true; // อนุญาตให้ส่งฟอร์ม
}

