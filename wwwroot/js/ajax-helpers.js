$.ajaxSetup({
    beforeSend: function (xhr, settings) {
        // Add CSRF token to all AJAX requests
        const token = $('input[name="__RequestVerificationToken"]').val();
        if (token) {
            xhr.setRequestHeader('RequestVerificationToken', token);
        }
    },
    error: function (xhr, status, error) {
        // Global error handler
        if (xhr.status === 401) {
            window.location.href = '/Auth/Login';
        } else if (xhr.status === 403) {
            showToast('error', 'Access denied');
        } else if (xhr.status === 500) {
            showToast('error', 'Server error occurred');
        }
    }
});

// Generic AJAX GET request
function ajaxGet(url, successCallback, errorCallback) {
    $.ajax({
        url: url,
        type: 'GET',
        success: successCallback,
        error: errorCallback || function (xhr) {
            console.error('AJAX GET error:', xhr);
        }
    });
}

// Generic AJAX POST request
function ajaxPost(url, data, successCallback, errorCallback) {
    $.ajax({
        url: url,
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(data),
        success: successCallback,
        error: errorCallback || function (xhr) {
            console.error('AJAX POST error:', xhr);
        }
    });
}

// Generic AJAX PUT request
function ajaxPut(url, data, successCallback, errorCallback) {
    $.ajax({
        url: url,
        type: 'PUT',
        contentType: 'application/json',
        data: JSON.stringify(data),
        success: successCallback,
        error: errorCallback || function (xhr) {
            console.error('AJAX PUT error:', xhr);
        }
    });
}

// Generic AJAX DELETE request
function ajaxDelete(url, successCallback, errorCallback) {
    $.ajax({
        url: url,
        type: 'DELETE',
        success: successCallback,
        error: errorCallback || function (xhr) {
            console.error('AJAX DELETE error:', xhr);
        }
    });
}