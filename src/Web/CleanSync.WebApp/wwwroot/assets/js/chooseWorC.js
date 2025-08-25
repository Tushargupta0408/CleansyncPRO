function selectUser(type) {
    // Set hidden input if needed
    const userTypeInput = document.getElementById('UserType');
    if (userTypeInput) {
        userTypeInput.value = type;
    }

    // Hide the selection container
    const selectionContainer = document.querySelector('.box-container');
    if (selectionContainer) {
        selectionContainer.style.display = 'none';
    }

    // Show only the selected form
    const workerForm = document.getElementById('worker-form');
    const customerForm = document.getElementById('customer-form');

    if (workerForm) {
        workerForm.style.display = 'none';
        workerForm.classList.remove('show');
    }

    if (customerForm) {
        customerForm.style.display = 'none';
        customerForm.classList.remove('show');
    }

    if (type === 'worker') {
        workerForm.style.display = 'block';
        setTimeout(() => workerForm.classList.add('show'), 10);
    } else if (type === 'customer') {
        customerForm.style.display = 'block';
        setTimeout(() => customerForm.classList.add('show'), 10);
    }
}
