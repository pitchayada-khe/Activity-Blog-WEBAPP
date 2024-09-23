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