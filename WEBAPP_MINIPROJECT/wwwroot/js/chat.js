// เลือกทุกกลุ่มไอเท็ม
const groupItems = document.querySelectorAll('.group-item');

// ฟังก์ชันสำหรับการจัดการการคลิก
groupItems.forEach(item => {
    item.addEventListener('click', () => {
        // ลบสีจากไอเท็มอื่น ๆ
        groupItems.forEach(i => i.style.backgroundColor = '');

        // เปลี่ยนสีของไอเท็มที่ถูกเลือก
        item.style.backgroundColor = 'lightblue'; // เปลี่ยนเป็นสีที่ต้องการ
    });
});
// Select all group items
const groupItems = document.querySelectorAll('.sidebar .group-item');

document.addEventListener('DOMContentLoaded', function () {
    // Select all group items
    const groupItems = document.querySelectorAll('.sidebar .group-item');

    // Add a click event listener to each group item
    groupItems.forEach(item => {
        item.addEventListener('click', function () {
            // Toggle the 'active' class on the clicked item
            this.classList.toggle('active');

            // Remove 'active' class from all other items
            groupItems.forEach(i => {
                if (i !== this) {
                    i.classList.remove('active');
                }
            });
        });
    });
});