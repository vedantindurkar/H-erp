let orderStatusInterval;

function startOrderStatusMonitoring(orderId) {
    // Poll for updates every 5 seconds
    orderStatusInterval = setInterval(() => {
        checkOrderStatus(orderId);
    }, 5000);
}

function stopOrderStatusMonitoring() {
    if (orderStatusInterval) {
        clearInterval(orderStatusInterval);
    }
}

function checkOrderStatus(orderId) {
    $.ajax({
        url: `/api/OrderApi/GetById/${orderId}`,
        type: 'GET',
        success: function (response) {
            if (response.success) {
                updateOrderStatusDisplay(response.data);
            }
        },
        error: function (xhr) {
            console.error('Error checking order status:', xhr);
        }
    });
}

function updateOrderStatusDisplay(order) {
    // Update status badge
    const statusBadge = getStatusBadge(order.orderStatus);
    $('#orderStatus').html(statusBadge);

    // Update progress bar if exists
    updateProgressBar(order.orderStatus);

    // Show notification if status changed
    const currentStatus = $('#orderStatus').data('current-status');
    if (currentStatus && currentStatus !== order.orderStatus) {
        showToast('info', `Order status updated to: ${order.orderStatus}`);
    }

    $('#orderStatus').data('current-status', order.orderStatus);
}

function getStatusBadge(status) {
    const badges = {
        'Pending': '<span class="badge bg-warning">Pending</span>',
        'Confirmed': '<span class="badge bg-info">Confirmed</span>',
        'Preparing': '<span class="badge bg-primary">Preparing</span>',
        'Delivered': '<span class="badge bg-success">Delivered</span>',
        'Completed': '<span class="badge bg-success">Completed</span>',
        'Cancelled': '<span class="badge bg-danger">Cancelled</span>'
    };
    return badges[status] || '<span class="badge bg-secondary">Unknown</span>';
}

function updateProgressBar(status) {
    const progressMap = {
        'Pending': 25,
        'Confirmed': 50,
        'Preparing': 75,
        'Delivered': 90,
        'Completed': 100
    };

    const progress = progressMap[status] || 0;
    $('#orderProgress').css('width', progress + '%').attr('aria-valuenow', progress);
}
