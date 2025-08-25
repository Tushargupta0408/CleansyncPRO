
// ===================================
// 🔄 Initialize Auto-refresh Instance Globally
// ===================================

class BookingSummaryModal {
    constructor() {
        this.BOOKING_API = 'https://localhost:6001';
        this.USER_API = 'https://localhost:5001';
        this.currentBookingId = null;
        this.currentBookingData = null;
        this.currentWorkerData = null;
        this.modalInstance = null;
        this.isInitialized = false;
        this.initializeModal();
    }

    // Initialize modal instance
    initializeModal() {
        const modalElement = document.getElementById('modal-summary');
        if (modalElement && typeof bootstrap !== 'undefined') {
            this.modalInstance = new bootstrap.Modal(modalElement);
            this.isInitialized = true;
            console.log('✅ Modal instance initialized');
        }
    }

    // Get auth token from cookie
    getAuthToken() {
        const getCookie = (name) => {
            const value = `; ${document.cookie}`;
            const parts = value.split(`; ${name}=`);
            if (parts.length === 2) return parts.pop().split(';').shift();
        };

        return getCookie('accessToken') ||
            getCookie('authToken') ||
            localStorage.getItem('authToken') ||
            sessionStorage.getItem('authToken') || '';
    }

    // Show loading state
    showLoadingState() {
        const elements = {
            '.booking-id': 'Loading...',
            '.worker-name': 'Loading...',
            '.service-type': 'Loading...',
            '.alloted-date': 'Loading...',
            '.alloted-time': 'Loading...',
            '.amount': 'Loading...',
            '.worker-phone': 'Loading...',
            '.duration': 'Loading...',
            '.service-address': 'Loading...',
            '.notes': 'Loading...'
        };

        Object.entries(elements).forEach(([selector, text]) => {
            const element = document.querySelector(`#modal-summary ${selector}`);
            if (element) {
                element.textContent = text;
                element.classList.remove('text-danger', 'text-success', 'text-warning');
                element.classList.add('text-muted');
            }
        });

        // Status badge
        const statusBadge = document.getElementById('status-indicator');
        if (statusBadge) {
            statusBadge.textContent = 'Loading';
            statusBadge.className = 'badge bg-secondary';
        }
    }

    // Clear all data before loading new booking
    clearModalData() {
        console.log('🧹 Clearing previous booking data...');

        // Clear stored data
        this.currentBookingId = null;
        this.currentBookingData = null;
        this.currentWorkerData = null;

        // Reset all fields to loading state
        this.showLoadingState();

        // Clear quick actions if they exist
        const quickActions = document.getElementById('booking-quick-actions');
        if (quickActions) {
            quickActions.remove();
        }
    }

    // Main method to show booking summary
    // Main method to show booking summary - UPDATED
    async showBookingSummary(bookingId) {
        try {
            console.log(`📋 Loading booking summary for ID: ${bookingId}`);

            // IMPORTANT: Clear ALL previous data first
            this.currentBookingId = null;
            this.currentBookingData = null;
            this.currentWorkerData = null;
            this.clearModalData();

            // Validate booking ID format
            if (!BookingSecurityManager.validateBookingId(bookingId)) {
                throw new Error('Invalid booking ID format');
            }

            // Set the new booking ID
            this.currentBookingId = bookingId;

            // Show modal immediately with loading state
            this.showModal();

            // Add small delay to ensure modal is shown
            await new Promise(resolve => setTimeout(resolve, 100));

            // Get customer ID first
            const customerId = await this.getCustomerId();
            if (!customerId) {
                throw new Error('Unable to get customer ID');
            }

            // Fetch all customer bookings and find the specific one
            console.log('🔄 Fetching booking details for ID:', bookingId);
            const bookingData = await this.fetchBookingDetails(customerId, bookingId);

            if (!bookingData) {
                throw new Error('No booking data received');
            }

            console.log('✅ Booking data received:', bookingData);
            this.currentBookingData = bookingData;

            // Fetch worker details if assigned
            if (bookingData.workerId && bookingData.workerId !== '00000000-0000-0000-0000-000000000000') {
                try {
                    console.log('🔄 Fetching worker details for ID:', bookingData.workerId);
                    const workerData = await this.fetchWorkerDetails(bookingData.workerId);
                    console.log('✅ Worker data received:', workerData);
                    this.currentWorkerData = workerData;
                } catch (error) {
                    console.error('❌ Failed to fetch worker details:', error);
                    this.currentWorkerData = null;
                }
            } else {
                console.log('ℹ️ No worker assigned to this booking');
                this.currentWorkerData = null;
            }

            // Update modal with data
            console.log('🎨 Updating modal content...');
            this.updateModalContent();

            // Track analytics
            BookingAnalytics.trackModalView(bookingId, bookingData);

        } catch (error) {
            console.error('❌ Error loading booking summary:', error);
            this.showErrorState(error.message);
        }
    }

    // Get customer ID from JWT token
    async getCustomerId() {
        try {
            const token = this.getAuthToken();
            if (!token) return null;

            // Decode JWT to get user ID
            const payload = JSON.parse(atob(token.split('.')[1]));

            // Common JWT claim names for user ID
            const userId = payload.sub ||
                payload["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"] ||
                payload.userId ||
                payload.id;

            console.log('📋 Customer ID from token:', userId);
            return userId;

        } catch (error) {
            console.error('Error getting customer ID:', error);
            return null;
        }
    }

    // Show modal method
    showModal() {
        if (this.modalInstance) {
            this.modalInstance.show();
        } else if (typeof bootstrap !== 'undefined') {
            // Try to initialize and show
            this.initializeModal();
            if (this.modalInstance) {
                this.modalInstance.show();
            }
        } else {
            // Fallback method if Bootstrap JS is not loaded
            console.warn('⚠️ Bootstrap not found, using fallback modal display');
            const modalElement = document.getElementById('modal-summary');
            if (modalElement) {
                modalElement.classList.add('show');
                modalElement.style.display = 'block';
                document.body.classList.add('modal-open');

                // Remove old backdrop if exists
                // Remove old backdrop if exists
                const oldBackdrop = document.getElementById('modal-backdrop-temp');
                if (oldBackdrop) {
                    oldBackdrop.remove();
                }

                // Create new backdrop
                const backdrop = document.createElement('div');
                backdrop.className = 'modal-backdrop fade show';
                backdrop.id = 'modal-backdrop-temp';
                document.body.appendChild(backdrop);
            }
        }
    }

    // Fetch booking details from customer bookings
    // Fetch booking details from customer bookings
    async fetchBookingDetails(customerId, bookingId) {
        try {
            const token = this.getAuthToken();
            console.log('🔑 Auth token present:', !!token);

            const url = `${this.BOOKING_API}/api/Booking/customer/${customerId}`;
            console.log('📡 Fetching from:', url);

            const response = await fetch(url, {
                method: 'GET',
                headers: {
                    'Authorization': `Bearer ${token}`,
                    'Accept': 'application/json'
                }
            });

            console.log('📨 Response status:', response.status);

            if (!response.ok) {
                const errorText = await response.text();
                console.error('❌ API Error:', errorText);
                throw new Error(`Failed to fetch bookings: ${response.status}`);
            }

            const bookings = await response.json();
            console.log('📋 Customer bookings fetched:', bookings.length);

            // Find the specific booking with case-insensitive comparison
            const booking = bookings.find(b =>
                b.id.toLowerCase() === bookingId.toLowerCase()
            );

            if (!booking) {
                console.error('❌ Booking not found. Looking for:', bookingId);
                console.log('Available bookings:', bookings.map(b => b.id));
                throw new Error('Booking not found');
            }

            console.log('✅ Found booking:', booking);
            return booking;
        } catch (error) {
            console.error('Error fetching booking details:', error);
            throw error;
        }
    }

    // Fetch worker details
    async fetchWorkerDetails(workerId) {
        try {
            const token = this.getAuthToken();
            const url = `${this.USER_API}/api/Users/${workerId}/details`;
            console.log('📡 Fetching worker from:', url);

            const response = await fetch(url, {
                method: 'GET',
                headers: {
                    'Authorization': `Bearer ${token}`,
                    'Accept': '*/*'
                }
            });

            if (!response.ok) {
                throw new Error(`Failed to fetch worker details: ${response.status}`);
            }

            return await response.json();
        } catch (error) {
            console.error('Error fetching worker details:', error);
            throw error;
        }
    }

    // Update modal content - FIXED VERSION
    updateModalContent() {
        const booking = this.currentBookingData;
        const worker = this.currentWorkerData;

        console.log('📝 Updating modal with booking data:', booking);

        // Wait for modal to be fully rendered
        setTimeout(() => {
            // Booking ID
            this.updateElement('.booking-id', booking.id, 'text-warning');

            // Worker Name
            if (worker) {
                this.updateElement('.worker-name', `${worker.firstName} ${worker.lastName}`);
                this.updateElement('.worker-phone', worker.phoneNumber || 'Not available');
            } else {
                this.updateElement('.worker-name', 'Not assigned yet', 'text-muted fst-italic');
                this.updateElement('.worker-phone', 'Not available', 'text-muted fst-italic');
            }

            // Service Type
            this.updateElement('.service-type', booking.serviceName);

            // Date and Time
            const scheduledDate = new Date(booking.scheduledStartTime);
            const formattedDate = scheduledDate.toLocaleDateString('en-US', {
                weekday: 'long',
                year: 'numeric',
                month: 'long',
                day: 'numeric'
            });
            const formattedTime = scheduledDate.toLocaleTimeString('en-US', {
                hour: 'numeric',
                minute: '2-digit',
                hour12: true
            });

            this.updateElement('.alloted-date', formattedDate);
            this.updateElement('.alloted-time', formattedTime);

            // Amount
            const amount = `₹${booking.totalPriceAmount.toFixed(2)}`;
            this.updateElement('.amount', amount, 'text-success fw-bold');

            // Status
            this.updateStatusBadge(booking.status);

            // Duration
            if (booking.scheduledEndTime) {
                const endTime = new Date(booking.scheduledEndTime);
                const duration = this.calculateDuration(scheduledDate, endTime);
                this.updateElement('.duration', duration);
            } else {
                this.updateElement('.duration', '2 hours (estimated)', 'text-muted');
            }

            // Service Address
            const address = booking.serviceAddress || worker?.addressLine1 || 'Address not specified';
            this.updateElement('.service-address', address);

            // Notes
            // Notes
            const notes = booking.additionalNotes || booking.notes || 'No additional notes provided';
            this.updateElement('.notes', notes, notes === 'No additional notes provided' ? 'text-muted fst-italic' : '');

            // Update feedback button visibility based on status
            this.updateFeedbackButton(booking.status);

            // Stop previous auto-refresh if any - CHECK IF EXISTS FIRST
            if (window.bookingAutoRefresh) {
                window.bookingAutoRefresh.stopAutoRefresh();
            }

            // Start auto-refresh for active bookings - CHECK IF EXISTS FIRST
            if ((booking.status === 1 || booking.status === 2) && window.bookingAutoRefresh) {
                window.bookingAutoRefresh.startAutoRefresh(booking.id);
            }

            // Add quick actions after content is loaded
            setTimeout(() => {
                addQuickActionsToModal();
            }, 200);
        }, 300); // Wait 300ms for modal to be fully rendered
    }

    // Helper method to update element
    updateElement(selector, text, additionalClasses = '') {
        const element = document.querySelector(`#modal-summary ${selector}`);

        if (element) {
            // Clear all existing classes except 'datagrid-content'
            element.className = 'datagrid-content';

            // Add new classes if provided
            if (additionalClasses) {
                element.className = `datagrid-content ${additionalClasses}`.trim();
            }

            // Update text content
            element.textContent = text;

            console.log(`✅ Updated ${selector}: ${text}`);
        } else {
            console.warn(`❌ Element not found: #modal-summary ${selector}`);
        }
    }

    // Update status badge
    updateStatusBadge(status) {
        const statusBadge = document.getElementById('status-indicator');
        if (!statusBadge) return;

        const statusConfig = {
            0: { text: 'Pending', class: 'bg-warning' },
            1: { text: 'Confirmed', class: 'bg-success' },
            2: { text: 'In Progress', class: 'bg-info' },
            3: { text: 'Completed', class: 'bg-primary' },
            4: { text: 'Cancelled', class: 'bg-danger' },
            5: { text: 'Failed', class: 'bg-dark' }
        };

        const config = statusConfig[status] || { text: 'Unknown', class: 'bg-secondary' };
        statusBadge.textContent = config.text;
        statusBadge.className = `badge ${config.class}`;
    }

    // Calculate duration between two dates
    calculateDuration(startDate, endDate) {
        const diffMs = endDate - startDate;
        const diffHours = Math.floor(diffMs / (1000 * 60 * 60));
        const diffMinutes = Math.floor((diffMs % (1000 * 60 * 60)) / (1000 * 60));

        if (diffHours > 0 && diffMinutes > 0) {
            return `${diffHours} hour${diffHours > 1 ? 's' : ''} ${diffMinutes} min`;
        } else if (diffHours > 0) {
            return `${diffHours} hour${diffHours > 1 ? 's' : ''}`;
        } else {
            return `${diffMinutes} minutes`;
        }
    }

    // Update feedback button visibility
    updateFeedbackButton(status) {
        const feedbackBtn = document.getElementById('feedback-btn');
        if (!feedbackBtn) return;

        // Show feedback button only for completed bookings (status 3)
        if (status === 3) {
            feedbackBtn.classList.remove('d-none');
        } else {
            feedbackBtn.classList.add('d-none');
        }

        // Add click handler for feedback button
        feedbackBtn.onclick = () => {
            this.openFeedbackModal();
        };
    }

    // Show error state in modal
    showErrorState(message = 'An error occurred while loading booking details') {
        const elements = {
            '.booking-id': 'Error loading',
            '.worker-name': 'Error loading',
            '.service-type': 'Error loading',
            '.alloted-date': 'Error loading',
            '.alloted-time': 'Error loading',
            '.amount': 'Error loading',
            '.worker-phone': 'Error loading',
            '.duration': 'Error loading',
            '.service-address': 'Error loading',
            '.notes': message || 'Failed to load booking details'
        };

        Object.entries(elements).forEach(([selector, text]) => {
            const element = document.querySelector(`#modal-summary ${selector}`);
            if (element) {
                element.textContent = text;
                element.classList.remove('text-muted', 'text-warning', 'text-success');
                element.classList.add('text-danger');
            }
        });

        const statusBadge = document.getElementById('status-indicator');
        if (statusBadge) {
            statusBadge.textContent = 'Error';
            statusBadge.className = 'badge bg-danger';
        }
    }

    // Open feedback modal
    openFeedbackModal() {
        console.log('Opening feedback modal for booking:', this.currentBookingId);

        // Close current modal
        if (typeof bootstrap !== 'undefined') {
            const currentModal = bootstrap.Modal.getInstance(document.getElementById('modal-summary'));
            if (currentModal) {
                currentModal.hide();
            }
        } else {
            this.closeModal();
        }

        // You can implement feedback modal opening logic here
        if (window.feedbackManager) {
            window.feedbackManager.openFeedbackModal(this.currentBookingId, this.currentWorkerData);
        }
    }

    // Update the closeModal method in BookingSummaryModal class
    closeModal() {
        console.log('🚪 Closing modal from BookingSummaryModal...');

        try {
            // Try Bootstrap method first
            if (this.modalInstance) {
                this.modalInstance.hide();
            } else if (typeof bootstrap !== 'undefined') {
                const modalElement = document.getElementById('modal-summary');
                const modal = bootstrap.Modal.getInstance(modalElement);
                if (modal) {
                    modal.hide();
                } else {
                    // Create new instance and hide
                    const newModal = new bootstrap.Modal(modalElement);
                    newModal.hide();
                }
            } else {
                // Fallback manual close
                this.manualCloseModal();
            }
        } catch (error) {
            console.error('Error closing modal:', error);
            // Use fallback method
            this.manualCloseModal();
        }

        // Clear data when closing
        this.clearModalData();
    }

    // Add manual close method as fallback
    manualCloseModal() {
        console.log('📌 Using manual close method...');

        const modalElement = document.getElementById('modal-summary');
        if (modalElement) {
            // Remove show class and hide modal
            modalElement.classList.remove('show');
            modalElement.style.display = 'none';
            modalElement.setAttribute('aria-hidden', 'true');
            modalElement.removeAttribute('aria-modal');
            modalElement.removeAttribute('role');

            // Remove modal-open class from body
            document.body.classList.remove('modal-open');
            document.body.style.removeProperty('overflow');
            document.body.style.removeProperty('padding-right');

            // Remove all backdrops
            const backdrops = document.querySelectorAll('.modal-backdrop');
            backdrops.forEach(backdrop => backdrop.remove());

            // Remove temporary backdrop if exists
            const tempBackdrop = document.getElementById('modal-backdrop-temp');
            if (tempBackdrop) {
                tempBackdrop.remove();
            }
        }
    }
}

// ===================================
// 🔧 Booking Table Manager - UPDATED WITH CORRECT API
// ===================================
class BookingTableManager {
    constructor() {
        this.tableBody = document.getElementById('booking-table-body');
        this.bookings = [];
        this.tableClickHandler = null;
        this.BOOKING_API = 'https://localhost:6001';
    }

    // Load upcoming bookings using the correct API endpoint
    async loadUpcomingBookings() {
        try {
            console.log('📋 Loading upcoming bookings...');
            this.showLoadingState();

            // Get customer ID from token
            const customerId = await this.getCustomerId();
            if (!customerId) {
                throw new Error('Unable to get customer ID');
            }

            const token = this.getAuthToken();
            const url = `${this.BOOKING_API}/api/Booking/customer/${customerId}`;
            console.log('📡 Fetching bookings from:', url);

            const response = await fetch(url, {
                method: 'GET',
                headers: {
                    'Authorization': `Bearer ${token}`,
                    'Accept': 'application/json'
                }
            });

            if (!response.ok) {
                throw new Error(`Failed to fetch bookings: ${response.status}`);
            }

            const bookings = await response.json();
            console.log(`✅ Loaded ${bookings.length} bookings`);

            // Filter for upcoming bookings only
            const now = new Date();
            const upcomingBookings = bookings.filter(booking => {
                const bookingDate = new Date(booking.scheduledStartTime);
                // Include bookings that are pending (0), confirmed (1), or in progress (2)
                return bookingDate > now || (booking.status >= 0 && booking.status <= 2);
            });

            // Sort by date (earliest first)
            upcomingBookings.sort((a, b) => {
                return new Date(a.scheduledStartTime) - new Date(b.scheduledStartTime);
            });

            // Limit to 10 most recent bookings for the table
            const limitedBookings = upcomingBookings.slice(0, 10);

            this.bookings = limitedBookings;
            this.renderBookings(limitedBookings);

        } catch (error) {
            console.error('❌ Error loading bookings:', error);
            this.showErrorState();
        }
    }

    // Get customer ID from JWT token
    async getCustomerId() {
        try {
            const token = this.getAuthToken();
            if (!token) return null;

            // Decode JWT to get user ID
            const payload = JSON.parse(atob(token.split('.')[1]));

            // Common JWT claim names for user ID
            const userId = payload.sub ||
                payload["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"] ||
                payload.userId ||
                payload.id;

            console.log('📋 Customer ID from token:', userId);
            return userId;

        } catch (error) {
            console.error('Error getting customer ID:', error);
            return null;
        }
    }

    // Get auth token from cookie
    getAuthToken() {
        const getCookie = (name) => {
            const value = `; ${document.cookie}`;
            const parts = value.split(`; ${name}=`);
            if (parts.length === 2) return parts.pop().split(';').shift();
        };

        return getCookie('accessToken') ||
            getCookie('authToken') ||
            localStorage.getItem('authToken') ||
            sessionStorage.getItem('authToken') || '';
    }

    // Show loading state
    showLoadingState() {
        this.tableBody.innerHTML = `
            <tr>
                <td colspan="3" class="text-center py-4">
                    <div class="spinner-border spinner-border-sm text-primary" role="status">
                        <span class="visually-hidden">Loading...</span>
                    </div>
                    <div class="small text-muted mt-2">Loading bookings...</div>
                </td>
            </tr>
        `;
    }

    // Show error state
    // Show error state
    showErrorState() {
        this.tableBody.innerHTML = `
            <tr>
                <td colspan="3" class="text-center py-4">
                    <div class="text-danger mb-2">
                        <svg xmlns="http://www.w3.org/2000/svg" class="icon icon-lg" width="24" height="24" viewBox="0 0 24 24" stroke-width="2" stroke="currentColor" fill="none">
                            <path stroke="none" d="M0 0h24v24H0z" fill="none"/>
                            <circle cx="12" cy="12" r="9"/>
                            <line x1="12" y1="8" x2="12" y2="12"/>
                            <line x1="12" y1="16" x2="12.01" y2="16"/>
                        </svg>
                    </div>
                    <div class="small text-muted">Failed to load bookings</div>
                    <button class="btn btn-sm btn-primary mt-2" onclick="window.bookingTableManager.loadUpcomingBookings()">
                        Retry
                    </button>
                </td>
            </tr>
        `;
    }

    // Render bookings in table
    renderBookings(bookings) {
        if (!bookings || bookings.length === 0) {
            this.tableBody.innerHTML = `
                <tr>
                    <td colspan="3" class="text-center py-4">
                        <div class="text-muted mb-2">
                            <svg xmlns="http://www.w3.org/2000/svg" class="icon icon-lg" width="24" height="24" viewBox="0 0 24 24" stroke-width="2" stroke="currentColor" fill="none">
                                <path stroke="none" d="M0 0h24v24H0z" fill="none"/>
                                <circle cx="12" cy="12" r="9"/>
                                <polyline points="12 7 12 12 15 15"/>
                            </svg>
                        </div>
                        <div class="small text-muted">No upcoming bookings</div>
                    </td>
                </tr>
            `;
            return;
        }

        // Clear table
        this.tableBody.innerHTML = '';
        if (this.tableClickHandler) {
            this.tableBody.removeEventListener('click', this.tableClickHandler);
        }

        // Store bookings for reference
        this.bookings = bookings;

        // Create a map for quick lookup
        this.bookingMap = new Map();
        bookings.forEach(booking => {
            this.bookingMap.set(booking.id.toLowerCase(), booking);
        });

        bookings.forEach(booking => {
            const row = this.createBookingRow(booking);
            this.tableBody.appendChild(row);
        });

        // Add single event listener on table body
        this.tableClickHandler = (event) => {
            const row = event.target.closest('tr[data-booking-id]');
            if (row) {
                event.preventDefault();
                event.stopPropagation();

                const bookingId = row.getAttribute('data-booking-id');
                console.log('🖱️ Row clicked with booking ID:', bookingId);

                // Find the actual booking data
                const booking = this.bookingMap.get(bookingId.toLowerCase());
                console.log('📋 Found booking data:', booking);

                if (bookingId && window.bookingSummaryModal) {
                    // Ensure modal is closed first
                    if (window.bookingSummaryModal.modalInstance) {
                        window.bookingSummaryModal.modalInstance.hide();
                    }

                    // Small delay to ensure clean state
                    setTimeout(() => {
                        window.bookingSummaryModal.showBookingSummary(bookingId);
                    }, 150);
                }
            }
        };

        this.tableBody.addEventListener('click', this.tableClickHandler);
    }

    // Create a booking row
    // Create a booking row - FIXED VERSION

    createBookingRow(booking) {
        const tr = document.createElement('tr');

        // CRITICAL: Ensure booking ID is set correctly
        tr.setAttribute('data-booking-id', booking.id);

        // Format date and time
        const bookingDate = new Date(booking.scheduledStartTime);
        const formattedDate = bookingDate.toLocaleDateString('en-US', {
            day: 'numeric',
            month: 'short',
            year: 'numeric'
        });
        const formattedTime = bookingDate.toLocaleTimeString('en-US', {
            hour: 'numeric',
            minute: '2-digit',
            hour12: true
        });

        // Check if worker is assigned
        const isWorkerAssigned = booking.workerId && booking.workerId !== '00000000-0000-0000-0000-000000000000';
        const workerBadge = isWorkerAssigned
            ? '<span class="badge badge-sm bg-green-lt">Assigned</span>'
            : '<span class="badge badge-sm bg-yellow-lt">Pending</span>';

        // Calculate duration
        const endDate = new Date(booking.scheduledEndTime);
        const duration = Math.round((endDate - bookingDate) / (1000 * 60 * 60) * 10) / 10;

        tr.innerHTML = `
            <td data-booking-id="${booking.id}">
                <div class="d-flex align-items-center">
                    ${workerBadge}
                </div>
            </td>
            <td data-booking-id="${booking.id}" class="td-truncate">
                <div class="text-truncate fw-medium" title="${booking.serviceName}">
                    ${booking.serviceName}
                </div>
                <small class="text-muted">₹${booking.totalPriceAmount.toFixed(2)} • ${duration}h</small>
            </td>
            <td data-booking-id="${booking.id}" class="text-nowrap">
                <div class="text-secondary ${new Date(booking.scheduledStartTime) > new Date() ? 'text-yellow fw-medium' : ''}">
                    ${formattedDate}
                </div>
                <div class="small text-muted">
                    ${formattedTime}
                </div>
            </td>
        `;

        // Add hover effect
        tr.style.cursor = 'pointer';
        tr.addEventListener('mouseenter', () => {
            tr.style.backgroundColor = '#f8f9fa';
        });
        tr.addEventListener('mouseleave', () => {
            tr.style.backgroundColor = '';
        });

        return tr;
    }







}

// ===================================
// 🔄 Auto-refresh for Active Bookings
// ===================================
class BookingAutoRefresh {
    constructor() {
        this.refreshInterval = null;
        this.refreshRate = 60000; // 1 minute
    }

    startAutoRefresh(bookingId) {
        this.stopAutoRefresh();

        // Only auto-refresh for active bookings (status 1 or 2)
        if (window.bookingSummaryModal?.currentBookingData) {
            const status = window.bookingSummaryModal.currentBookingData.status;
            if (status === 1 || status === 2) {
                console.log('🔄 Starting auto-refresh for active booking');

                this.refreshInterval = setInterval(() => {
                    if (window.bookingSummaryModal) {
                        window.bookingSummaryModal.showBookingSummary(bookingId);
                    }
                }, this.refreshRate);
            }
        }
    }

    stopAutoRefresh() {
        if (this.refreshInterval) {
            clearInterval(this.refreshInterval);
            this.refreshInterval = null;
            console.log('🛑 Stopped auto-refresh');
        }
    }
}

// ===================================
// 🔐 Security Manager
// ===================================
class BookingSecurityManager {
    static sanitizeHTML(str) {
        const temp = document.createElement('div');
        temp.textContent = str;
        return temp.innerHTML;
    }

    static validateBookingId(bookingId) {
        // Updated UUID regex to accept general UUID format (case-insensitive)
        const uuidRegex = /^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$/;
        return uuidRegex.test(bookingId);
    }

    static maskSensitiveData(data, fieldsToMask = ['phoneNumber']) {
        const masked = { ...data };
        fieldsToMask.forEach(field => {
            if (masked[field] && typeof masked[field] === 'string') {
                // Mask all but last 4 characters
                const len = masked[field].length;
                if (len > 4) {
                    masked[field] = '*'.repeat(len - 4) + masked[field].slice(-4);
                }
            }
        });
        return masked;
    }

    // Add method to normalize booking IDs
    static normalizeBookingId(bookingId) {
        return bookingId ? bookingId.toLowerCase() : '';
    }
}


// ===================================
// 📈 Analytics Integration
// ===================================
class BookingAnalytics {
    static trackModalView(bookingId, bookingData) {
        // Track modal view event
        if (typeof gtag !== 'undefined') {
            gtag('event', 'view_booking_summary', {
                'booking_id': bookingId,
                'booking_status': bookingData?.status,
                'service_category': bookingData?.serviceName
            });
        }

        // Custom analytics
        console.log('📊 Booking summary viewed:', {
            bookingId,
            timestamp: new Date().toISOString(),
            status: bookingData?.status
        });
    }

    static trackAction(action, bookingId) {
        if (typeof gtag !== 'undefined') {
            gtag('event', 'booking_action', {
                'action': action,
                'booking_id': bookingId
            });
        }
    }
}

// ===================================
// 📊 Status Management
// ===================================
class BookingStatusManager {
    static getStatusInfo(status) {
        const statusMap = {
            0: {
                text: 'Pending',
                color: 'warning',
                icon: 'clock',
                description: 'Booking is pending confirmation'
            },
            1: {
                text: 'Confirmed',
                color: 'success',
                icon: 'check-circle',
                description: 'Booking has been confirmed'
            },
            2: {
                text: 'In Progress',
                color: 'info',
                icon: 'play-circle',
                description: 'Service is currently in progress'
            },
            3: {
                text: 'Completed',
                color: 'primary',
                icon: 'check-double',
                description: 'Service has been completed'
            },
            4: {
                text: 'Cancelled',
                color: 'danger',
                icon: 'x-circle',
                description: 'Booking has been cancelled'
            },
            5: {
                text: 'Failed',
                color: 'dark',
                icon: 'alert-triangle',
                description: 'Booking failed due to an error'
            }
        };

        return statusMap[status] || {
            text: 'Unknown',
            color: 'secondary',
            icon: 'question-circle',
            description: 'Unknown status'
        };
    }
}

// ===================================
// 📱 Quick Actions for Booking Modal
// ===================================
function addQuickActionsToModal() {
    const modalBody = document.querySelector('#modal-summary .card-body');
    if (!modalBody || document.getElementById('booking-quick-actions')) return;

    const quickActionsHtml = `
        <div id="booking-quick-actions" class="mt-4 pt-3 border-top">
            <div class="d-flex gap-2 flex-wrap">
                <button class="btn btn-sm btn-outline-primary" onclick="window.printBookingSummary()">
                    <svg xmlns="http://www.w3.org/2000/svg" class="icon icon-sm" width="24" height="24" viewBox="0 0 24 24" stroke-width="2" stroke="currentColor" fill="none">
                        <path stroke="none" d="M0 0h24v24H0z" fill="none"/>
                        <path d="M17 17h2a2 2 0 0 0 2 -2v-4a2 2 0 0 0 -2 -2h-14a2 2 0 0 0 -2 2v4a2 2 0 0 0 2 2h2"/>
                        <path d="M17 9v-4a2 2 0 0 0 -2 -2h-6a2 2 0 0 0 -2 2v4"/>
                        <rect x="7" y="13" width="10" height="8" rx="2"/>
                    </svg>
                    Print
                </button>
                               <button class="btn btn-sm btn-outline-secondary" onclick="window.shareBookingSummary()">
                    <svg xmlns="http://www.w3.org/2000/svg" class="icon icon-sm" width="24" height="24" viewBox="0 0 24 24" stroke-width="2" stroke="currentColor" fill="none">
                        <path stroke="none" d="M0 0h24v24H0z" fill="none"/>
                        <circle cx="6" cy="12" r="3"/>
                        <circle cx="18" cy="6" r="3"/>
                        <circle cx="18" cy="18" r="3"/>
                        <line x1="8.7" y1="10.7" x2="15.3" y2="7.3"/>
                        <line x1="8.7" y1="13.3" x2="15.3" y2="16.7"/>
                    </svg>
                    Share
                </button>
            </div>
        </div>
    `;

    modalBody.insertAdjacentHTML('beforeend', quickActionsHtml);
}

// Print booking summary
window.printBookingSummary = function () {
    if (!window.bookingSummaryModal?.currentBookingData) return;

    const booking = window.bookingSummaryModal.currentBookingData;
    const worker = window.bookingSummaryModal.currentWorkerData;

    const printContent = `
        <html>
        <head>
            <title>Booking Summary - ${booking.id}</title>
            <style>
                body { font-family: Arial, sans-serif; padding: 20px; }
                h1 { color: #333; }
                .info-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 15px; margin: 20px 0; }
                .info-item { border-bottom: 1px solid #eee; padding: 10px 0; }
                .label { font-weight: bold; color: #666; }
                .value { color: #333; margin-top: 5px; }
                @media print { body { padding: 0; } }
            </style>
        </head>
        <body>
            <h1>CleanSync Booking Summary</h1>
            <div class="info-grid">
                <div class="info-item">
                    <div class="label">Booking ID</div>
                    <div class="value">${booking.id}</div>
                </div>
                <div class="info-item">
                    <div class="label">Service Type</div>
                    <div class="value">${booking.serviceName}</div>
                </div>
                <div class="info-item">
                    <div class="label">Date</div>
                    <div class="value">${new Date(booking.scheduledStartTime).toLocaleDateString()}</div>
                </div>
                <div class="info-item">
                    <div class="label">Time</div>
                    <div class="value">${new Date(booking.scheduledStartTime).toLocaleTimeString()}</div>
                </div>
                <div class="info-item">
                    <div class="label">Worker</div>
                    <div class="value">${worker ? `${worker.firstName} ${worker.lastName}` : 'Not assigned yet'}</div>
                </div>
                <div class="info-item">
                    <div class="label">Amount</div>
                    <div class="value">₹${booking.totalPriceAmount.toFixed(2)}</div>
                </div>
                <div class="info-item">
                    <div class="label">Status</div>
                    <div class="value">${BookingStatusManager.getStatusInfo(booking.status).text}</div>
                </div>
                <div class="info-item">
                    <div class="label">Address</div>
                                <div class="info-item">
                    <div class="label">Address</div>
                    <div class="value">${booking.serviceAddress || 'Not specified'}</div>
                </div>
            </div>
            <p style="margin-top: 30px; font-size: 12px; color: #666;">
                Printed on: ${new Date().toLocaleString()}
            </p>
        </body>
        </html>
    `;

    const printWindow = window.open('', '_blank');
    printWindow.document.write(printContent);
    printWindow.document.close();
    printWindow.print();
};

// Share booking summary
window.shareBookingSummary = function () {
    if (!window.bookingSummaryModal?.currentBookingData) return;

    const booking = window.bookingSummaryModal.currentBookingData;
    const shareText = `CleanSync Booking\nID: ${booking.id}\nDate: ${new Date(booking.scheduledStartTime).toLocaleDateString()}\nTime: ${new Date(booking.scheduledStartTime).toLocaleTimeString()}`;

    if (navigator.share) {
        navigator.share({
            title: 'CleanSync Booking Summary',
            text: shareText,
            url: window.location.href
        }).catch(err => console.log('Error sharing:', err));
    } else {
        // Fallback - copy to clipboard
        navigator.clipboard.writeText(shareText).then(() => {
            alert('Booking details copied to clipboard!');
        }).catch(err => {
            console.error('Failed to copy:', err);
        });
    }
};

// ===================================
// 🎨 Enhanced Modal Styling
// ===================================
const modalStyles = `
<style>
    #modal-summary .datagrid-content {
        font-size: 1rem;
        font-weight: 500;
        color: var(--tblr-body-color);
        margin-top: 0.25rem;
    }

    #modal-summary .datagrid-title {
        font-size: 0.875rem;
        font-weight: 400;
        color: var(--tblr-muted);
        text-transform: uppercase;
        letter-spacing: 0.05em;
        margin-bottom: 0.5rem;
    }

    #modal-summary .badge {
        font-size: 0.75rem;
        padding: 0.25rem 0.75rem;
        font-weight: 600;
        letter-spacing: 0.02em;
    }

    #modal-summary .card {
        border: none;
        box-shadow: var(--tblr-shadow-card);
    }

    #modal-summary .card-header {
        background-color: var(--tblr-bg-surface);
        border-bottom: 1px solid var(--tblr-border-color);
        padding: 1.25rem 1.5rem;
    }

    #modal-summary .card-title {
        font-size: 1.25rem;
        font-weight: 600;
        margin: 0;
    }

    #modal-summary .booking-id {
        font-family: var(--tblr-font-monospace);
        font-size: 0.875rem;
    }

    #modal-summary .fst-italic {
        font-style: italic;
    }

    #modal-summary .service-address {
        line-height: 1.5;
    }

    #modal-summary .notes {
        line-height: 1.6;
        white-space: pre-wrap;
    }

    /* Loading animation */
    @keyframes pulse {
        0% { opacity: 0.6; }
            /* Loading animation */
    @keyframes pulse {
        0% { opacity: 0.6; }
        50% { opacity: 1; }
        100% { opacity: 0.6; }
    }

    #modal-summary .text-muted:not(.datagrid-title) {
        animation: pulse 1.5s infinite;
    }

    /* Table row hover effects */
    #booking-table-body tr {
        transition: background-color 0.2s ease;
    }

    #booking-table-body tr:hover {
        background-color: var(--tblr-hover-bg);
    }
</style>
`;

// Add styles to document
if (!document.getElementById('booking-summary-styles')) {
    const styleElement = document.createElement('div');
    styleElement.id = 'booking-summary-styles';
    styleElement.innerHTML = modalStyles;
    document.head.appendChild(styleElement.firstElementChild);
}

// ===================================
// 🔧 Utility Functions
// ===================================
// Function to manually trigger booking summary modal
window.showBookingSummary = function (bookingId) {
    if (!window.bookingSummaryModal) {
        window.bookingSummaryModal = new BookingSummaryModal();
    }
    window.bookingSummaryModal.showBookingSummary(bookingId);
};

// Function to refresh current booking in modal
window.refreshBookingSummary = function () {
    if (window.bookingSummaryModal && window.bookingSummaryModal.currentBookingId) {
        window.bookingSummaryModal.showBookingSummary(window.bookingSummaryModal.currentBookingId);
    }
};

// ===================================
// 🎯 Debug Functions
// ===================================
window.debugBookingSummary = function () {
    if (window.bookingSummaryModal) {
        console.log('=== Booking Summary Debug Info ===');
        console.log('Current Booking ID:', window.bookingSummaryModal.currentBookingId);
        console.log('Current Booking Data:', window.bookingSummaryModal.currentBookingData);
        console.log('Current Worker Data:', window.bookingSummaryModal.currentWorkerData);
        console.log('Modal Instance:', window.bookingSummaryModal.modalInstance);
        console.log('==================================');
    } else {
        console.warn('Booking Summary Modal not initialized');
    }

    if (window.bookingTableManager) {
        console.log('=== Booking Table Debug Info ===');
        console.log('Loaded Bookings:', window.bookingTableManager.bookings);
        console.log('================================');
    }
};

// ===================================
// 📱 Mobile Optimizations
// ===================================
function optimizeForMobile() {
    if (window.innerWidth <= 768) {
        // Adjust modal content for mobile
        const modal = document.getElementById('modal-summary');
        if (modal) {
            // Stack columns on mobile
            const cols = modal.querySelectorAll('.col-sm-6');
            cols.forEach(col => {
                col.classList.remove('col-md-3');
                col.classList.add('col-12', 'mb-3');
            });

            // Adjust font sizes
            const titles = modal.querySelectorAll('.datagrid-title');
            titles.forEach(title => {
                title.style.fontSize = '0.75rem';
            });

            const contents = modal.querySelectorAll('.datagrid-content');
            contents.forEach(content => {
                content.style.fontSize = '0.875rem';
            });
        }
    }
}

// Call on load and resize
window.addEventListener('resize', optimizeForMobile);

// ===================================
// 🎯 Complete Initialization
// ===================================
document.addEventListener('DOMContentLoaded', function () {

    // ===================================
    // 🎯 Complete Initialization
    // ===================================
    document.addEventListener('DOMContentLoaded', function () {
        console.log('🚀 Initializing CleanSync Booking System...');

        // Initialize global instances
        window.bookingSummaryModal = new BookingSummaryModal();
        window.bookingTableManager = new BookingTableManager();
        window.bookingAutoRefresh = new BookingAutoRefresh();

        // Load upcoming bookings
        window.bookingTableManager.loadUpcomingBookings();

        // Add modal event listeners
        const modalElement = document.getElementById('modal-summary');

        if (modalElement) {
            // Clear data when modal is hidden
            modalElement.addEventListener('hidden.bs.modal', function () {
                console.log('🚪 Modal closed - stopping auto-refresh');
                bookingAutoRefresh.stopAutoRefresh();

                // Clear the modal data
                if (window.bookingSummaryModal) {
                    window.bookingSummaryModal.clearModalData();
                }
            });

            // Re-add quick actions when modal is shown
            modalElement.addEventListener('shown.bs.modal', function () {
                console.log('🎯 Modal shown - adding quick actions');

                // Add quick actions after a small delay
                setTimeout(() => {
                    addQuickActionsToModal();
                }, 100);

                // Start auto-refresh if applicable
                if (window.bookingSummaryModal?.currentBookingId) {
                    bookingAutoRefresh.startAutoRefresh(window.bookingSummaryModal.currentBookingId);
                }
            });
        }

        // Optimize for mobile
        optimizeForMobile();

        // Refresh bookings every 5 minutes
        setInterval(() => {
            console.log('🔄 Auto-refreshing booking table...');
            window.bookingTableManager.loadUpcomingBookings();
        }, 300000); // 5 minutes

        console.log('✅ Booking Summary Modal system fully initialized');
        console.log('📋 Features: Worker details, status tracking, quick actions, auto-refresh');
        console.log('🔧 Debug with: window.debugBookingSummary()');
    });

    // ===================================
    // 📊 Export functions for external use
    // ===================================
    window.CleanSyncBookingSummary = {
        show: (bookingId) => window.showBookingSummary(bookingId),
        refresh: () => window.refreshBookingSummary(),
        print: () => window.printBookingSummary(),
        share: () => window.shareBookingSummary(),
        debug: () => window.debugBookingSummary(),
        getStatusInfo: (status) => BookingStatusManager.getStatusInfo(status),

        // Additional utility methods
        getInstance: () => window.bookingSummaryModal,

        // Get current booking data
        getCurrentBooking: () => window.bookingSummaryModal?.currentBookingData,

        // Get current worker data
        getCurrentWorker: () => window.bookingSummaryModal?.currentWorkerData,

        // Update specific field in modal
        updateField: (fieldSelector, value, className = '') => {
            if (window.bookingSummaryModal) {
                window.bookingSummaryModal.updateElement(fieldSelector, value, className);
            }
        },

        // Close modal programmatically
        close: () => {
            if (window.bookingSummaryModal) {
                window.bookingSummaryModal.closeModal();
            }
        },

        // Reload bookings table
        reloadTable: () => {
            if (window.bookingTableManager) {
                window.bookingTableManager.loadUpcomingBookings();
            }
        }
    };

    // ===================================
    // 🎯 Final Setup and Error Handling
    // ===================================
    // Global error handler for booking summary
    window.addEventListener('error', function (event) {
        if (event.error && event.error.message && event.error.message.includes('booking')) {
            console.error('Booking Summary Error:', event.error);

            // Show user-friendly error message
            if (window.bookingSummaryModal) {
                window.bookingSummaryModal.showErrorState('An error occurred while loading booking details. Please try again.');
            }
        }
    });
    // Cleanup on page unload
    window.addEventListener('beforeunload', function () {
        // Stop auto-refresh
        if (window.bookingAutoRefresh) {
            bookingAutoRefresh.stopAutoRefresh();
        }
    });

    // ===================================
    // 🎉 Initialization Complete
    // ===================================
    document.dispatchEvent(new CustomEvent('bookingSummaryReady', {
        detail: {
            version: '1.0',
            features: ['dynamic-loading', 'worker-details', 'auto-refresh', 'print-share', 'table-integration']
        }
    }));

    console.log('✅ CleanSync Booking System initialized successfully');
    console.log('📋 Version: 1.0 - Complete Implementation with Correct API Endpoints');
    console.log('🔧 Components: BookingSummaryModal, BookingTableManager, BookingAutoRefresh');
    console.log('🌐 API Endpoints:');
    console.log('   - Bookings: /api/Booking/customer/{customerId}');
    console.log('   - Worker Details: /api/Users/{userId}/details');
});


// Enhanced debug function
window.debugBookingSummary = function () {
    if (window.bookingSummaryModal) {
        console.log('=== Booking Summary Debug Info ===');
        console.log('Current Booking ID:', window.bookingSummaryModal.currentBookingId);
        console.log('Current Booking Data:', window.bookingSummaryModal.currentBookingData);
        console.log('Current Worker Data:', window.bookingSummaryModal.currentWorkerData);
        console.log('Modal Instance:', window.bookingSummaryModal.modalInstance);
        console.log('==================================');
    } else {
        console.warn('Booking Summary Modal not initialized');
    }

    if (window.bookingTableManager) {
        console.log('=== Booking Table Debug Info ===');
        console.log('Loaded Bookings:', window.bookingTableManager.bookings);
        console.log('Booking IDs:', window.bookingTableManager.bookings.map(b => b.id));
        console.log('================================');
    }
};

// Helper function to list all available booking IDs
window.listBookingIds = function () {
    if (window.bookingTableManager && window.bookingTableManager.bookings) {
        console.log('📋 Available Booking IDs:');
        window.bookingTableManager.bookings.forEach((booking, index) => {
            console.log(`${index + 1}. ${booking.id} - ${booking.serviceName}`);
        });
    } else {
        console.log('❌ No bookings loaded yet. Try refreshing the table first.');
    }
};


// ===================================
// 🎯 Complete Initialization - FIXED VERSION
// ===================================
document.addEventListener('DOMContentLoaded', function () {
    console.log('🚀 Initializing CleanSync Booking System...');

    // Initialize BookingAutoRefresh class first
    class BookingAutoRefresh {
        constructor() {
            this.refreshInterval = null;
            this.refreshRate = 60000; // 1 minute
        }

        startAutoRefresh(bookingId) {
            this.stopAutoRefresh();

            // Only auto-refresh for active bookings (status 1 or 2)
            if (window.bookingSummaryModal?.currentBookingData) {
                const status = window.bookingSummaryModal.currentBookingData.status;
                if (status === 1 || status === 2) {
                    console.log('🔄 Starting auto-refresh for active booking');

                    this.refreshInterval = setInterval(() => {
                        if (window.bookingSummaryModal) {
                            window.bookingSummaryModal.showBookingSummary(bookingId);
                        }
                    }, this.refreshRate);
                }
            }
        }

        stopAutoRefresh() {
            if (this.refreshInterval) {
                clearInterval(this.refreshInterval);
                this.refreshInterval = null;
                console.log('🛑 Stopped auto-refresh');
            }
        }
    }

    // Initialize global instances in correct order
    window.bookingAutoRefresh = new BookingAutoRefresh();
    window.bookingSummaryModal = new BookingSummaryModal();
    window.bookingTableManager = new BookingTableManager();

    // Load upcoming bookings
    window.bookingTableManager.loadUpcomingBookings();

    // Add modal event listeners
    const modalElement = document.getElementById('modal-summary');

    if (modalElement) {
        // Clear data when modal is hidden
        modalElement.addEventListener('hidden.bs.modal', function () {
            console.log('🚪 Modal closed - stopping auto-refresh');
            if (window.bookingAutoRefresh) {
                window.bookingAutoRefresh.stopAutoRefresh();
            }

            // Clear the modal data
            if (window.bookingSummaryModal) {
                window.bookingSummaryModal.clearModalData();
            }
        });

        // Re-add quick actions when modal is shown
        modalElement.addEventListener('shown.bs.modal', function () {
            console.log('🎯 Modal shown - adding quick actions');

            // Add quick actions after a small delay
            setTimeout(() => {
                addQuickActionsToModal();
            }, 100);

            // Start auto-refresh if applicable
            if (window.bookingSummaryModal?.currentBookingId && window.bookingAutoRefresh) {
                window.bookingAutoRefresh.startAutoRefresh(window.bookingSummaryModal.currentBookingId);
            }
        });
    }

    // Optimize for mobile
    optimizeForMobile();

    // Refresh bookings every 5 minutes
    setInterval(() => {
        console.log('🔄 Auto-refreshing booking table...');
        if (window.bookingTableManager) {
            window.bookingTableManager.loadUpcomingBookings();
        }
    }, 300000); // 5 minutes

    console.log('✅ Booking Summary Modal system fully initialized');
    console.log('📋 Features: Worker details, status tracking, quick actions, auto-refresh');
    console.log('🔧 Debug with: window.debugBookingSummary()');
    console.log('📊 Components initialized:', {
        bookingSummaryModal: !!window.bookingSummaryModal,
        bookingTableManager: !!window.bookingTableManager,
        bookingAutoRefresh: !!window.bookingAutoRefresh
    });
});