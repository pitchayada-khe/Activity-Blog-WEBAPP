$(document).ready(function () {
    function getAccountId() {
        console.log('เรียกใช้ฟังก์ชัน getAccountId');
        return new Promise((resolve, reject) => {
            $.ajax({
                url: '/Home/GetAccountId',
                type: 'GET',
                success: function (response) {
                    console.log('ได้รับ Account ID:', response.accountId);
                    resolve(response.accountId);
                },
                error: function (xhr, status, error) {
                    console.error('ไม่สามารถรับ Account ID ได้:', error);
                    reject(error);
                }
            });
        });
    }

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
                    console.log('บันทึกโพสต์เรียบร้อยแล้ว', response);
                    console.log("ข้อมูลฟอร์ม:", JSON.stringify(formData));
                    console.log('Account ID:', accountId);
                    console.log('เวลาปิด:', $('#closingTime').val());
                },
                error: function (xhr, status, error) {
                    console.error('เกิดข้อผิดพลาด:', error);
                    console.log("ข้อมูลฟอร์ม:", JSON.stringify(formData));
                    alert('ข้อผิดพลาด: ' + xhr.responseText);
                    console.log('Account ID:', accountId);
                    console.log('เวลาปิด:', $('#closingTime').val());
                }
            });
        }).catch(error => {
            console.error('ไม่สามารถรับ Account ID ได้:', error);
        });
    });
});
