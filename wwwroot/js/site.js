// Sidebar toggle
document.getElementById('sidebarToggle')?.addEventListener('click', function () {
    document.getElementById('sidebar').classList.toggle('collapsed');
    document.getElementById('page-content-wrapper').style.marginLeft =
        document.getElementById('sidebar').classList.contains('collapsed') ? '0' : '250px';
});

// Update task status via AJAX
function updateStatus(taskId, status) {
    fetch('/Tasks/UpdateStatus', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/x-www-form-urlencoded',
            'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value || ''
        },
        body: `id=${taskId}&status=${status}`
    }).then(r => {
        if (r.ok) location.reload();
    });
}
