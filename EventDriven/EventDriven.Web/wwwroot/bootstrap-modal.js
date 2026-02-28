// Bootstrap Modal Helper
window.bootstrapModal = function (modalId, action) {
    const modalElement = document.getElementById(modalId);
    if (!modalElement) {
        console.error(`Modal with id '${modalId}' not found`);
        return;
    }

    const modal = bootstrap.Modal.getOrCreateInstance(modalElement);
    
    if (action === 'show') {
        modal.show();
    } else if (action === 'hide') {
        modal.hide();
    }
};
