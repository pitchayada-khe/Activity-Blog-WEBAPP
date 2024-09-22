$(document).ready(function () {
    function getAccountId() {
        console.log('getAccountId function is called');
        return new Promise((resolve, reject) => {
            $.ajax({
                url: '/Home/GetAccountId',
                type: 'GET',
                success: function (response) {
                    console.log('Account ID received:', response.accountId);
                    resolve(response.accountId);
                },
                error: function (xhr, status, error) {
                    console.error('Failed to get account ID:', error);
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
                ActivityTime: $('#activityDate').val() + 'T' + $('#activityTime').val() + ':00',
                ClosingDate: $('#closingDate').val(),
                ClosingTime: $('#closingTime').val() || null,
                MemberCount: parseInt($('#memberCount').val(), 10),
                ActivityType: $('#ActivityType').val()
            };

            $.ajax({
                url: '/Home/Myposts',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(formData),
                success: function (response) {
                    console.log('Post saved successfully', response);
                    console.log("Form Data:", JSON.stringify(formData));
                    console.log('Account ID:', accountId);
                    console.log($('#closingTime').val());
                },
                error: function (xhr, status, error) {
                    console.error('An error occurred:', error);
                    console.log("Form Data:", JSON.stringify(formData));
                    alert(xhr.responseText);
                    console.log('Account ID:', accountId);
                    console.log($('#closingTime').val());
                }
            });
        }).catch(error => {
            console.error('Failed to get account ID:', error);
        });
    });
});