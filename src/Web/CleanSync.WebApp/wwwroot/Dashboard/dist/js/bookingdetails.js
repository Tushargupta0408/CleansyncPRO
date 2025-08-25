



// Function to extract customer ID from JWT token
function getCustomerIdFromToken() {
    try {
        const token = getAuthToken();
        if (!token) return null;

        // Decode JWT token (split by . and decode the payload)
        const tokenParts = token.split('.');
        if (tokenParts.length !== 3) return null;

        // Decode the payload (second part)
        const payload = JSON.parse(atob(tokenParts[1]));

        // Extract customer ID from nameidentifier claim
        const customerId = payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'];

        console.log('Extracted Customer ID:', customerId);
        return customerId;
    } catch (error) {
        console.error('Error decoding JWT token:', error);
        return null;
    }
}

// Updated function to load bookings for the logged-in customer
async function loadCustomerBookings() {
    try {
        console.log('🔄 Loading customer bookings...');
        showBookingLoadingIndicator();

        const token = getAuthToken();
        if (!token) {
            console.error('No auth token found');
            showBookingError();
            return;
        }

        // Get customer ID from token
        const customerId = getCustomerIdFromToken();
        if (!customerId) {
            console.error('Could not extract customer ID from token');
            showBookingError();
            return;
        }

        console.log(`📋 Fetching bookings for customer: ${customerId}`);

        // Use the customer-specific endpoint
        const response = await fetch(`https://localhost:6001/api/Booking/customer/${customerId}`, {
            method: 'GET',
            headers: {
                'Authorization': `Bearer ${token}`,
                'Content-Type': 'application/json'
            }
        });

        if (!response.ok) {
            throw new Error(`Failed to fetch bookings: ${response.status}`);
        }

        const bookings = await response.json();
        console.log('📋 Customer bookings received:', bookings);

        // Filter for confirmed bookings that are in the future
        const upcomingBookings = bookings.filter(booking =>
            booking.status === 1 && // Confirmed status
            new Date(booking.scheduledStartTime) > new Date() // Future bookings only
        ).sort((a, b) => new Date(a.scheduledStartTime) - new Date(b.scheduledStartTime));

        // Take top 5
        const topBookings = upcomingBookings.slice(0, 5);

        // Update the table
        updateBookingsTable(topBookings);

        // Also show all bookings count
        // Also show all bookings count
        console.log(`Total bookings: ${bookings.length}, Upcoming confirmed: ${upcomingBookings.length}`);

    } catch (error) {
        console.error('Error loading customer bookings:', error);
        showBookingError();
    }
}

// Function to load recent completed bookings
async function loadRecentCompletedBookings() {
    try {
        console.log('🔄 Loading recent completed bookings...');
        showRecentBookingsLoadingIndicator();

        const token = getAuthToken();
        if (!token) {
            console.error('No auth token found');
            showRecentBookingsError();
            return;
        }

        // Get customer ID from token
        const customerId = getCustomerIdFromToken();
        if (!customerId) {
            console.error('Could not extract customer ID from token');
            showRecentBookingsError();
            return;
        }

        console.log(`📋 Fetching completed bookings for customer: ${customerId}`);

        // Fetch all bookings for the customer
        const response = await fetch(`https://localhost:6001/api/Booking/customer/${customerId}`, {
            method: 'GET',
            headers: {
                'Authorization': `Bearer ${token}`,
                'Content-Type': 'application/json'
            }
        });

        if (!response.ok) {
            throw new Error(`Failed to fetch bookings: ${response.status}`);
        }

        const bookings = await response.json();
        console.log('📋 Customer bookings received:', bookings);

        // Filter for completed bookings only (status = 3)
        const completedBookings = bookings.filter(booking => booking.status === 3)
            .sort((a, b) => new Date(b.scheduledStartTime) - new Date(a.scheduledStartTime)); // Most recent first

        // Take top 10 recent completed bookings
        const recentCompletedBookings = completedBookings.slice(0, 10);

        // Fetch worker details for each booking
        await fetchWorkersForBookings(recentCompletedBookings, token);

        // Update the recent bookings table
        updateRecentBookingsTable(recentCompletedBookings);

        console.log(`Total completed bookings: ${completedBookings.length}`);

    } catch (error) {
        console.error('Error loading recent completed bookings:', error);
        showRecentBookingsError();
    }
}

// Function to load dashboard statistics
async function loadDashboardStatistics() {
    try {
        console.log('📊 Loading dashboard statistics...');

        const token = getAuthToken();
        if (!token) {
            console.error('No auth token found');
            showStatisticsError();
            return;
        }

        const customerId = getCustomerIdFromToken();
        if (!customerId) {
            console.error('Could not extract customer ID from token');
            showStatisticsError();
            return;
        }

        // Fetch all bookings
        const response = await fetch(`https://localhost:6001/api/Booking/customer/${customerId}`, {
            method: 'GET',
            headers: {
                'Authorization': `Bearer ${token}`,
                'Content-Type': 'application/json'
            }
        });

        if (!response.ok) {
            throw new Error(`Failed to fetch bookings: ${response.status}`);
        }

        const bookings = await response.json();

        // Calculate statistics
        calculateAndDisplayStatistics(bookings);

    } catch (error) {
        console.error('Error loading statistics:', error);
        showStatisticsError();
    }
}

// Dashboard Statistics Functions

function calculateAndDisplayStatistics(bookings) {
    const totalBookingsCount = bookings.length;
    const now = new Date();
    const thisMonthStart = new Date(now.getFullYear(), now.getMonth(), 1);
    const lastMonthStart = new Date(now.getFullYear(), now.getMonth() - 1, 1);
    const lastMonthEnd = new Date(now.getFullYear(), now.getMonth(), 0);

    const thisMonthBookings = bookings.filter(booking => {
        const bookingDate = new Date(booking.createdAt);
        return bookingDate >= thisMonthStart;
    });

    const lastMonthBookings = bookings.filter(booking => {
        const bookingDate = new Date(booking.createdAt);
        return bookingDate >= lastMonthStart && bookingDate <= lastMonthEnd;
    });

    let bookingsGrowth = 0;
    if (lastMonthBookings.length > 0) {
        bookingsGrowth = ((thisMonthBookings.length - lastMonthBookings.length) / lastMonthBookings.length) * 100;
    } else if (thisMonthBookings.length > 0) {
        bookingsGrowth = 100;
    }

    const completedBookings = bookings.filter(b => b.status === 3).length;
    const completionRate = totalBookingsCount > 0 ? (completedBookings / totalBookingsCount) * 100 : 0;

    const lastMonthCompleted = lastMonthBookings.filter(b => b.status === 3).length;
    const lastMonthCompletionRate = lastMonthBookings.length > 0
        ? (lastMonthCompleted / lastMonthBookings.length) * 100
        : 0;

    const completionTrend = completionRate - lastMonthCompletionRate;

    updateTotalBookingsDisplay(totalBookingsCount, bookingsGrowth);
    updateCompletionRateDisplay(completionRate, completionTrend);
}

function updateTotalBookingsDisplay(count, trend) {
    const countElement = document.getElementById('total-bookings-count');
    if (countElement) {
        countElement.textContent = count;
    }

    const trendElement = document.getElementById('total-bookings-trend');
    if (trendElement && trend !== 0) {
        const isPositive = trend > 0;
        trendElement.innerHTML = `
            <span class="text-${isPositive ? 'green' : 'red'} d-inline-flex align-items-center lh-1">
                ${isPositive ? '+' : ''}${trend.toFixed(1)}%
                <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="icon ms-1 icon-2">
                    ${isPositive
                ? '<path d="M3 17l6 -6l4 4l8 -8" /><path d="M14 7l7 0l0 7" />'
                : '<path d="M3 7l6 6l4 -4l8 8" /><path d="M21 10l0 7l-7 0" />'}
                </svg>
            </span>
        `;
    }

    const progressElement = document.getElementById('total-bookings-progress');
    if (progressElement) {
        let progressPercentage = 0;
        if (count < 50) {
            progressPercentage = (count / 50) * 25;
        } else if (count < 100) {
            progressPercentage = 25 + ((count - 50) / 50) * 25;
        } else if (count < 200) {
            progressPercentage = 50 + ((count - 100) / 100) * 25;
        } else if (count < 500) {
            progressPercentage = 75 + ((count - 200) / 300) * 25;
        } else {
            progressPercentage = 100;
        }

        progressElement.style.width = `${progressPercentage}%`;
        progressElement.setAttribute('aria-valuenow', progressPercentage);

        progressElement.classList.remove('bg-success', 'bg-warning', 'bg-info');
        if (count >= 100) {
            progressElement.classList.add('bg-success');
        } else if (count >= 50) {
            progressElement.classList.add('bg-info');
        } else {
            progressElement.classList.add('bg-warning');
        }
    }
}

function updateCompletionRateDisplay(rate, trend) {
    const rateElement = document.getElementById('completion-rate-value');
    if (rateElement) {
        rateElement.textContent = `${rate.toFixed(1)}%`;
    }

    const trendElement = document.getElementById('completion-rate-trend');
    if (trendElement && trend !== 0) {
        const isPositive = trend > 0;
        trendElement.innerHTML = `
            <span class="text-${isPositive ? 'green' : 'red'} d-inline-flex align-items-center lh-1">
                ${isPositive ? '+' : ''}${trend.toFixed(1)}%
                <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="icon ms-1 icon-2">
                    ${isPositive
                ? '<path d="M3 17l6 -6l4 4l8 -8" /><path d="M14 7l7 0l0 7" />'
                : '<path d="M3 7l6 6l4 -4l8 8" /><path d="M21 10l0 7l-7 0" />'}
                </svg>
            </span>
        `;
    }

    const progressElement = document.getElementById('completion-rate-progress');
    if (progressElement) {
        progressElement.style.width = `${rate}%`;
        progressElement.setAttribute('aria-valuenow', rate);

        progressElement.classList.remove('bg-success', 'bg-warning', 'bg-danger');
        if (rate >= 80) {
            progressElement.classList.add('bg-success');
        } else if (rate >= 60) {
            progressElement.classList.add('bg-warning');
        } else {
            progressElement.classList.add('bg-danger');
        }
    }
}

function showStatisticsError() {
    document.getElementById('total-bookings-count').textContent = '--';
    document.getElementById('completion-rate-value').textContent = '--%';
    document.getElementById('total-bookings-progress').style.width = '0%';
    document.getElementById('completion-rate-progress').style.width = '0%';
}

async function getDetailedStatistics() {
    const token = getAuthToken();
    const customerId = getCustomerIdFromToken();

    if (!token || !customerId) {
        return null;
    }

    try {
        const response = await fetch(`https://localhost:6001/api/Booking/customer/${customerId}`, {
            headers: { 'Authorization': `Bearer ${token}` }
        });

        const bookings = await response.json();

        const now = new Date();
        const today = new Date(now.getFullYear(), now.getMonth(), now.getDate());
        const thisWeekStart = new Date(today);
        thisWeekStart.setDate(today.getDate() - today.getDay());
        const thisMonthStart = new Date(now.getFullYear(), now.getMonth(), 1);
        const thisYearStart = new Date(now.getFullYear(), 0, 1);

        const stats = {
            totalBookings: bookings.length,
            completedBookings: bookings.filter(b => b.status === 3).length,
            pendingBookings: bookings.filter(b => b.status === 0).length,
            confirmedBookings: bookings.filter(b => b.status === 1).length,
            inProgressBookings: bookings.filter(b => b.status === 2).length,
            cancelledBookings: bookings.filter(b => b.status === 4).length,

            todayBookings: bookings.filter(b => {
                const date = new Date(b.scheduledStartTime);
                return date >= today;
            }).length,

            thisWeekBookings: bookings.filter(b => {
                const date = new Date(b.scheduledStartTime);
                return date >= thisWeekStart;
            }).length,

            thisMonthBookings: bookings.filter(b => {
                const date = new Date(b.createdAt);
                return date >= thisMonthStart;
            }).length,

            thisYearBookings: bookings.filter(b => {
                const date = new Date(b.createdAt);
                return date >= thisYearStart;
            }).length,

            totalRevenue: bookings.reduce((sum, b) => sum + b.totalPriceAmount, 0),
            completedRevenue: bookings
                .filter(b => b.status === 3)
                .reduce((sum, b) => sum + b.totalPriceAmount, 0),

            completionRate: 0,
            cancellationRate: 0
        };

        if (stats.totalBookings > 0) {
            stats.completionRate = (stats.completedBookings / stats.totalBookings) * 100;
            stats.cancellationRate = (stats.cancelledBookings / stats.totalBookings) * 100;
        }

        return stats;
    } catch (error) {
        return null;
    }
}

// Export functions if needed
if (!window.bookingDetailsManager) {
    window.bookingDetailsManager = {};
}
window.bookingDetailsManager.getDetailedStatistics = getDetailedStatistics;
// Initialize statistics on page load
async function loadDashboardStatistics() {
    try {
        const token = getAuthToken();
        const customerId = getCustomerIdFromToken();

        if (!token || !customerId) {
            showStatisticsError();
            return;
        }

        const response = await fetch(`https://localhost:6001/api/Booking/customer/${customerId}`, {
            method: 'GET',
            headers: {
                'Authorization': `Bearer ${token}`,
                'Content-Type': 'application/json'
            }
        });

        if (!response.ok) {
            throw new Error(`Failed to fetch bookings: ${response.status}`);
        }

        const bookings = await response.json();
        calculateAndDisplayStatistics(bookings);

    } catch (error) {
        showStatisticsError();
    }
}

// Helper function to format currency
function formatCurrency(amount) {
    return new Intl.NumberFormat('en-IN', {
        style: 'currency',
        currency: 'INR',
        minimumFractionDigits: 0,
        maximumFractionDigits: 0
    }).format(amount);
}

// Export all functions
window.bookingDetailsManager = {
    loadCustomerBookings,
    loadRecentCompletedBookings,
    loadDashboardStatistics,
    getDetailedStatistics,
    refreshAll: function () {
        loadCustomerBookings();
        loadRecentCompletedBookings();
        loadDashboardStatistics();
    }
};

// Initialize on DOM ready
document.addEventListener('DOMContentLoaded', function () {
    // Check if statistics container exists
    const statisticsContainer = document.querySelector('.row.g-5.mt-auto');

    if (statisticsContainer) {
        // Load statistics
        loadDashboardStatistics();

        // Auto-refresh every 5 minutes
        setInterval(loadDashboardStatistics, 5 * 60 * 1000);
    }
});


// Function to update completion rate display
function updateCompletionRateDisplay(rate, trend) {
    // Update rate value
    const rateElement = document.getElementById('completion-rate-value');
    if (rateElement) {
        rateElement.textContent = `${rate.toFixed(1)}%`;
    }

    // Update trend
    const trendElement = document.getElementById('completion-rate-trend');
    if (trendElement && trend !== 0) {
        const isPositive = trend > 0;
        trendElement.innerHTML = `
            <span class="text-${isPositive ? 'green' : 'red'} d-inline-flex align-items-center lh-1">
                ${isPositive ? '+' : ''}${trend.toFixed(1)}%
                <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="icon ms-1 icon-2">
                    ${isPositive
                ? '<path d="M3 17l6 -6l4 4l8 -8" /><path d="M14 7l7 0l0 7" />'
                : '<path d="M3 7l6 6l4 -4l8 8" /><path d="M21 10l0 7l-7 0" />'}
                </svg>
            </span>
        `;
    }

    // Update progress bar
    const progressElement = document.getElementById('completion-rate-progress');
    if (progressElement) {
        progressElement.style.width = `${rate}%`;
        progressElement.setAttribute('aria-valuenow', rate);

        // Update progress bar color based on rate
        progressElement.classList.remove('bg-success', 'bg-warning', 'bg-danger');
        if (rate >= 80) {
            progressElement.classList.add('bg-success');
        } else if (rate >= 60) {
            progressElement.classList.add('bg-warning');
        } else {
            progressElement.classList.add('bg-danger');
        }
    }
}

// Function to show error state for statistics
function showStatisticsError() {
    document.getElementById('bookings-today-count').textContent = '--';
    document.getElementById('completion-rate-value').textContent = '--%';
    document.getElementById('bookings-today-progress').style.width = '0%';
    document.getElementById('completion-rate-progress').style.width = '0%';
}

// Update the main initialization to include statistics
// Update the main initialization to include statistics
document.addEventListener('DOMContentLoaded', function () {
    const bookingTableContainer = document.getElementById('booking-table-container');
    const recentTableContainer = document.getElementById('recent-table-container');
    const statisticsContainer = document.querySelector('.row.g-5.mt-auto');

    if (bookingTableContainer) {
        console.log('🚀 Initializing booking table...');

        // Add refresh button
        addRefreshButton();

        // Load customer bookings
        loadCustomerBookings();

        // Auto-refresh every 5 minutes
        setInterval(loadCustomerBookings, 5 * 60 * 1000);
    }

    // Initialize recent bookings table
    if (recentTableContainer) {
        console.log('🚀 Initializing recent bookings table...');

        // Add refresh button
        addRecentBookingsRefreshButton();

        // Load recent completed bookings
        loadRecentCompletedBookings();

        // Auto-refresh every 5 minutes
        setInterval(loadRecentCompletedBookings, 5 * 60 * 1000);
    }

    // Initialize statistics
    if (statisticsContainer) {
        console.log('🚀 Initializing dashboard statistics...');

        // Load statistics
        loadDashboardStatistics();

        // Auto-refresh statistics every 5 minutes
        setInterval(loadDashboardStatistics, 5 * 60 * 1000);
    }
});

// Export additional functions
window.bookingDetailsManager = {
    loadCustomerBookings,
    loadRecentCompletedBookings,
    loadDashboardStatistics,
    debugCustomerInfo,
    debugCompletedBookings,
    refreshAll: function () {
        loadCustomerBookings();
        loadRecentCompletedBookings();
        loadDashboardStatistics();
    },
    getStatistics: async function () {
        const token = getAuthToken();
        const customerId = getCustomerIdFromToken();

        if (!token || !customerId) {
            console.error('Missing authentication');
            return null;
        }

        try {
            const response = await fetch(`https://localhost:6001/api/Booking/customer/${customerId}`, {
                headers: { 'Authorization': `Bearer ${token}` }
            });

            const bookings = await response.json();

            // Calculate all statistics
            const today = new Date();
            today.setHours(0, 0, 0, 0);
            const tomorrow = new Date(today);
            tomorrow.setDate(tomorrow.getDate() + 1);

            const stats = {
                totalBookings: bookings.length,
                todayBookings: bookings.filter(b => {
                    const date = new Date(b.scheduledStartTime);
                    return date >= today && date < tomorrow;
                }).length,
                completedBookings: bookings.filter(b => b.status === 3).length,
                pendingBookings: bookings.filter(b => b.status === 0).length,
                confirmedBookings: bookings.filter(b => b.status === 1).length,
                inProgressBookings: bookings.filter(b => b.status === 2).length,
                cancelledBookings: bookings.filter(b => b.status === 4).length,
                completionRate: 0
            };

            if (stats.totalBookings > 0) {
                stats.completionRate = (stats.completedBookings / stats.totalBookings) * 100;
            }

            return stats;
        } catch (error) {
            console.error('Error fetching statistics:', error);
            return null;
        }
    }
};

// Helper function to format currency
function formatCurrency(amount) {
    return new Intl.NumberFormat('en-IN', {
        style: 'currency',
        currency: 'INR',
        minimumFractionDigits: 0,
        maximumFractionDigits: 0
    }).format(amount);
}

// Debug function for statistics
function debugStatistics() {
    window.bookingDetailsManager.getStatistics().then(stats => {
        if (stats) {
            console.log('📊 Dashboard Statistics:');
            console.log('- Total Bookings:', stats.totalBookings);
            console.log('- Today\'s Bookings:', stats.todayBookings);
            console.log('- Completed:', stats.completedBookings);
            console.log('- Pending:', stats.pendingBookings);
            console.log('- Confirmed:', stats.confirmedBookings);
            console.log('- In Progress:', stats.inProgressBookings);
            console.log('- Cancelled:', stats.cancelledBookings);
            console.log('- Completion Rate:', stats.completionRate.toFixed(2) + '%');
        }
    });
}

console.log('✅ Booking details manager with statistics loaded');
console.log('💡 Use window.bookingDetailsManager.getStatistics() to get all statistics');
console.log('💡 Use debugStatistics() to see current statistics in console');

// Function to fetch worker details for bookings
async function fetchWorkersForBookings(bookings, token) {
    const workerPromises = bookings.map(async (booking) => {
        if (booking.workerId && booking.workerId !== '00000000-0000-0000-0000-000000000000') {
            try {
                const response = await fetch(`https://localhost:5001/api/Users/${booking.workerId}/details`, {
                    headers: {
                        'Authorization': `Bearer ${token}`,
                        'Accept': '*/*'
                    }
                });

                if (response.ok) {
                    const workerData = await response.json();
                    booking.workerDetails = workerData;
                } else {
                    booking.workerDetails = null;
                }
            } catch (error) {
                console.error(`Failed to fetch worker details for ${booking.workerId}:`, error);
                booking.workerDetails = null;
            }
        } else {
            booking.workerDetails = null;
        }
    });

    // Wait for all worker details to be fetched
    await Promise.all(workerPromises);
}

// Function to show loading indicator for recent bookings
function showRecentBookingsLoadingIndicator() {
    const tableBody = document.getElementById('recent-table-body');
    if (tableBody) {
        tableBody.innerHTML = `
            <tr>
                <td colspan="3" class="text-center py-4">
                    <div class="spinner-border spinner-border-sm text-primary" role="status">
                        <span class="visually-hidden">Loading...</span>
                    </div>
                    <div class="small text-muted mt-2">Loading recent bookings...</div>
                </td>
            </tr>
        `;
    }
}

// Function to update the recent bookings table
function updateRecentBookingsTable(bookings) {
    const tableBody = document.getElementById('recent-table-body');

    if (!tableBody) {
        console.error('Recent bookings table body not found');
        return;
    }

    // Clear existing content
    tableBody.innerHTML = '';

    if (!bookings || bookings.length === 0) {
        tableBody.innerHTML = `
            <tr>
                <td colspan="3" class="text-center py-4">
                    <div class="text-muted">
                        <svg xmlns="http://www.w3.org/2000/svg" class="icon icon-lg text-muted mb-2" width="24" height="24" viewBox="0 0 24 24" stroke-width="2" stroke="currentColor" fill="none" stroke-linecap="round" stroke-linejoin="round">
                            <path stroke="none" d="M0 0h24v24H0z" fill="none"/>
                            <path d="M5 12l5 5l10 -10"/>
                        </svg>
                        <div class="h4 mb-1">No Completed Bookings</div>
                        <div class="small">You don't have any completed bookings yet.</div>
                    </div>
                </td>
            </tr>
        `;
        return;
    }

    // Populate table with completed bookings
    bookings.forEach(booking => {
        const row = createRecentBookingRow(booking);
        tableBody.appendChild(row);
    });
}

// Function to create a single recent booking row
function createRecentBookingRow(booking) {
    const tr = document.createElement('tr');

    // Format date
    const bookingDate = new Date(booking.scheduledStartTime);
    const formattedDate = bookingDate.toLocaleDateString('en-US', {
        day: 'numeric',
        month: 'long',
        year: 'numeric'
    });

    // Calculate duration
    const endDate = new Date(booking.scheduledEndTime);
    const durationHours = Math.round((endDate - bookingDate) / (1000 * 60 * 60) * 10) / 10;

    // Get worker name
    let workerName = 'Not Assigned';
    if (booking.workerDetails) {
        workerName = `${booking.workerDetails.firstName} ${booking.workerDetails.lastName}`;
    }

    // Service name
    const serviceName = booking.serviceName || 'Service';

    tr.innerHTML = `
        <td>${serviceName}</td>
        <td>${workerName}</td>
        <td class="w-50">
            <div>
                <p>${formattedDate}, ${durationHours}hr service, <span class="text-green">₹${booking.totalPriceAmount.toFixed(2)}</span></p>
            </div>
        </td>
    `;

    // Add click handler to show booking details
    // Add click handler to show booking details
    tr.style.cursor = 'pointer';
    tr.addEventListener('mouseenter', () => {
        tr.style.backgroundColor = '#f8f9fa';
    });
    tr.addEventListener('mouseleave', () => {
        tr.style.backgroundColor = '';
    });

    // Add click handler to view booking details
    tr.addEventListener('click', () => {
        if (window.bookingSummaryModal) {
            window.bookingSummaryModal.showBookingSummary(booking.id);
        } else {
            viewBookingDetails(booking.id);
        }
    });

    return tr;
}

// Function to show error message for recent bookings
function showRecentBookingsError() {
    const tableBody = document.getElementById('recent-table-body');
    if (tableBody) {
        tableBody.innerHTML = `
            <tr>
                <td colspan="3" class="text-center py-4">
                    <div class="text-danger">
                        <svg xmlns="http://www.w3.org/2000/svg" class="icon icon-lg text-danger mb-2" width="24" height="24" viewBox="0 0 24 24" stroke-width="2" stroke="currentColor" fill="none" stroke-linecap="round" stroke-linejoin="round">
                            <path stroke="none" d="M0 0h24v24H0z" fill="none"/>
                            <path d="M12 9v2m0 4v.01"/>
                            <path d="M5 19h14a2 2 0 0 0 1.84 -2.75l-7.1 -12.25a2 2 0 0 0 -3.5 0l-7.1 12.25a2 2 0 0 0 1.75 2.75"/>
                        </svg>
                        <div class="h4 mb-1">Failed to Load Recent Bookings</div>
                        <div class="small text-muted">Please check your connection and try again.</div>
                        <button class="btn btn-sm btn-primary mt-2" onclick="loadRecentCompletedBookings()">
                            Retry
                        </button>
                    </div>
                </td>
            </tr>
        `;
    }
}

// Add refresh button to the recent bookings card header
function addRecentBookingsRefreshButton() {
    const recentTableContainer = document.getElementById('recent-table-container');
    if (recentTableContainer) {
        const cardHeader = recentTableContainer.closest('.card').querySelector('.card-header');
        if (cardHeader && !document.getElementById('refresh-recent-bookings-btn')) {
            const headerContent = cardHeader.innerHTML;
            cardHeader.innerHTML = `
                <div class="d-flex justify-content-between align-items-center w-100">
                    ${headerContent}
                    <button id="refresh-recent-bookings-btn" class="btn btn-sm btn-ghost-primary">
                        <svg xmlns="http://www.w3.org/2000/svg" class="icon icon-sm" width="24" height="24" viewBox="0 0 24 24" stroke-width="2" stroke="currentColor" fill="none" stroke-linecap="round" stroke-linejoin="round">
                            <path stroke="none" d="M0 0h24v24H0z" fill="none"/>
                            <path d="M20 11a8.1 8.1 0 0 0 -15.5 -2m-.5 -4v4h4"/>
                            <path d="M4 13a8.1 8.1 0 0 0 15.5 2m.5 4v-4h-4"/>
                        </svg>
                        Refresh
                    </button>
                </div>
            `;

            // Add click handler to refresh button
            const refreshBtn = document.getElementById('refresh-recent-bookings-btn');
            refreshBtn.addEventListener('click', () => {
                refreshBtn.disabled = true;
                refreshBtn.innerHTML = `
                    <span class="spinner-border spinner-border-sm me-1" role="status"></span>
                    Refreshing...
                `;
                loadRecentCompletedBookings().finally(() => {
                    refreshBtn.disabled = false;
                    refreshBtn.innerHTML = `
                        <svg xmlns="http://www.w3.org/2000/svg" class="icon icon-sm" width="24" height="24" viewBox="0 0 24 24" stroke-width="2" stroke="currentColor" fill="none" stroke-linecap="round" stroke-linejoin="round">
                            <path stroke="none" d="M0 0h24v24H0z" fill="none"/>
                            <path d="M20 11a8.1 8.1 0 0 0 -15.5 -2m-.5 -4v4h4"/>
                            <path d="M4 13a8.1 8.1 0 0 0 15.5 2m.5 4v-4h-4"/>
                        </svg>
                        Refresh
                    `;
                });
            });
        }
    }
}

// Update the main initialization to include recent bookings
document.addEventListener('DOMContentLoaded', function () {
    const bookingTableContainer = document.getElementById('booking-table-container');
    const recentTableContainer = document.getElementById('recent-table-container');

    if (bookingTableContainer) {
        console.log('🚀 Initializing booking table...');

        // Add refresh button
        addRefreshButton();

        // Load customer bookings
        loadCustomerBookings();

        // Auto-refresh every 5 minutes
        setInterval(loadCustomerBookings, 5 * 60 * 1000);
    }

    // Initialize recent bookings table
    if (recentTableContainer) {
        console.log('🚀 Initializing recent bookings table...');

        // Add refresh button
        addRecentBookingsRefreshButton();

        // Load recent completed bookings
        loadRecentCompletedBookings();

        // Auto-refresh every 5 minutes
        setInterval(loadRecentCompletedBookings, 5 * 60 * 1000);
    }
});

// Debug function to check completed bookings
function debugCompletedBookings() {
    const token = getAuthToken();
    if (token) {
        const customerId = getCustomerIdFromToken();
        console.log('Debug Completed Bookings:');
        console.log('- Customer ID:', customerId);

        // Test the endpoint
        fetch(`https://localhost:6001/api/Booking/customer/${customerId}`, {
            headers: { 'Authorization': `Bearer ${token}` }
        })
            .then(res => res.json())
            .then(data => {
                const completed = data.filter(b => b.status === 3);
                console.log('- Total bookings:', data.length);
                console.log('- Completed bookings:', completed.length);
                console.log('- Completed booking details:', completed);
            })
            .catch(err => console.error('- Error:', err));
    }
}

// Function to get status text
function getBookingStatusText(status) {
    const statusMap = {
        0: 'Pending',
        1: 'Confirmed',
        2: 'In Progress',
        3: 'Completed',
        4: 'Cancelled',
        5: 'Failed'
    };
    return statusMap[status] || 'Unknown';
}

// Export functions for use in other scripts
window.bookingDetailsManager = {
    loadCustomerBookings,
    loadRecentCompletedBookings,
    debugCustomerInfo,
    debugCompletedBookings,
    refreshAll: function () {
        loadCustomerBookings();
        loadRecentCompletedBookings();
    }
};

console.log('✅ Booking details manager loaded');
console.log('💡 Use window.bookingDetailsManager.debugCompletedBookings() to debug completed bookings');

// Helper function to get auth token
function getAuthToken() {
    const getCookie = (name) => {
        const value = `; ${document.cookie}`;
        const parts = value.split(`; ${name}=`);
        if (parts.length === 2) return parts.pop().split(';').shift();
    };

    return getCookie('accessToken') ||
        localStorage.getItem('authToken') ||
        sessionStorage.getItem('authToken') || '';
}

// Function to show loading indicator
function showBookingLoadingIndicator() {
    const tableBody = document.getElementById('booking-table-body');
    if (tableBody) {
        tableBody.innerHTML = `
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
}

// Function to update the bookings table
function updateBookingsTable(bookings) {
    const tableBody = document.getElementById('booking-table-body');

    if (!tableBody) {
        console.error('Booking table body not found');
        return;
    }

    // Clear existing content
    tableBody.innerHTML = '';

    if (!bookings || bookings.length === 0) {
        tableBody.innerHTML = `
            <tr>
                <td colspan="3" class="text-center py-4">
                    <div class="text-muted">
                        <svg xmlns="http://www.w3.org/2000/svg" class="icon icon-lg text-muted mb-2" width="24" height="24" viewBox="0 0 24 24" stroke-width="2" stroke="currentColor" fill="none" stroke-linecap="round" stroke-linejoin="round">
                            <path stroke="none" d="M0 0h24v24H0z" fill="none"/>
                            <rect x="4" y="5" width="16" height="16" rx="2"/>
                            <line x1="16" y1="3" x2="16" y2="7"/>
                            <line x1="8" y1="3" x2="8" y2="7"/>
                            <line x1="4" y1="11" x2="20" y2="11"/>
                            <line x1="12" y1="15" x2="12" y2="17"/>
                        </svg>
                        <div class="h4 mb-1">No Upcoming Bookings</div>
                        <div class="small">You don't have any confirmed bookings scheduled.</div>
                        <a href="/booking" class="btn btn-primary btn-sm mt-2">Book a Service</a>
                    </div>
                </td>
            </tr>
        `;
        return;
    }

    // Populate table with bookings
    bookings.forEach(booking => {
        const row = createBookingRow(booking);
        tableBody.appendChild(row);
    });
}

// Function to create a single booking row
// Function to create a single booking row - UPDATED
function createBookingRow(booking) {
    const tr = document.createElement('tr');

    // IMPORTANT: Add booking ID as data attribute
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

// Check if worker is assigned (not empty GUID)
    // Check if worker is assigned (not empty GUID)
    const isWorkerAssigned = booking.workerId && booking.workerId !== '00000000-0000-0000-0000-000000000000';
    const workerBadge = isWorkerAssigned
        ? '<span class="badge badge-sm bg-green-lt">Assigned</span>'
        : '<span class="badge badge-sm bg-yellow-lt">Pending</span>';

    // Calculate duration
    const endDate = new Date(booking.scheduledEndTime);
    const duration = (endDate - bookingDate) / (1000 * 60 * 60); // hours

    // Service name as location info since address is not available
    const serviceInfo = booking.serviceName || 'Service';

    tr.innerHTML = `
        <td>
            <div class="d-flex align-items-center">
                ${workerBadge}
            </div>
        </td>
        <td class="td-truncate">
            <div class="text-truncate fw-medium" title="${serviceInfo}">
                ${serviceInfo}
            </div>
            <small class="text-muted">₹${booking.totalPriceAmount.toFixed(2)} • ${duration}h</small>
        </td>
        <td class="text-nowrap">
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

    // Add click handler - UPDATED to use closure properly
    tr.addEventListener('click', (function (id) {
        return function () {
            viewBookingDetails(id);
        };
    })(booking.id));

    return tr;
}

// Function to show error message
function showBookingError() {
    const tableBody = document.getElementById('booking-table-body');
    if (tableBody) {
        tableBody.innerHTML = `
            <tr>
                <td colspan="3" class="text-center py-4">
                    <div class="text-danger">
                        <svg xmlns="http://www.w3.org/2000/svg" class="icon icon-lg text-danger mb-2" width="24" height="24" viewBox="0 0 24 24" stroke-width="2" stroke="currentColor" fill="none" stroke-linecap="round" stroke-linejoin="round">
                            <path stroke="none" d="M0 0h24v24H0z" fill="none"/>
                            <path d="M12 9v2m0 4v.01"/>
                            <path d="M5 19h14a2 2 0 0 0 1.84 -2.75l-7.1 -12.25a2 2 0 0 0 -3.5 0l-7.1 12.25a2 2 0 0 0 1.75 2.75"/>
                        </svg>
                        <div class="h4 mb-1">Failed to Load Bookings</div>
                        <div class="small text-muted">Please check your connection and try again.</div>
                        <button class="btn btn-sm btn-primary mt-2" onclick="loadCustomerBookings()">
                            Retry
                        </button>
                    </div>
                </td>
            </tr>
        `;
    }
}

// Function to view booking details
// Function to view booking details - UPDATED
function viewBookingDetails(bookingId) {
    console.log('Viewing booking details for:', bookingId);

    // Use the booking summary modal instead of navigation
    if (window.bookingSummaryModal) {
        window.bookingSummaryModal.showBookingSummary(bookingId);
    } else {
        // If booking summary modal not loaded, initialize it
        if (typeof BookingSummaryModal !== 'undefined') {
            window.bookingSummaryModal = new BookingSummaryModal();
            window.bookingSummaryModal.showBookingSummary(bookingId);
        } else {
            console.error('BookingSummaryModal not available');
        }
    }
}

// Add refresh button to the card header
function addRefreshButton() {
    const cardHeader = document.querySelector('#booking-table-container').closest('.card').querySelector('.card-header');
    if (cardHeader && !document.getElementById('refresh-bookings-btn')) {
        const headerContent = cardHeader.innerHTML;
        cardHeader.innerHTML = `
            <div class="d-flex justify-content-between align-items-center w-100">
                ${headerContent}
                               <button id="refresh-bookings-btn" class="btn btn-sm btn-ghost-primary">
                    <svg xmlns="http://www.w3.org/2000/svg" class="icon icon-sm" width="24" height="24" viewBox="0 0 24 24" stroke-width="2" stroke="currentColor" fill="none" stroke-linecap="round" stroke-linejoin="round">
                        <path stroke="none" d="M0 0h24v24H0z" fill="none"/>
                        <path d="M20 11a8.1 8.1 0 0 0 -15.5 -2m-.5 -4v4h4"/>
                        <path d="M4 13a8.1 8.1 0 0 0 15.5 2m.5 4v-4h-4"/>
                    </svg>
                    Refresh
                </button>
            </div>
        `;

        // Add click handler to refresh button
        const refreshBtn = document.getElementById('refresh-bookings-btn');
        refreshBtn.addEventListener('click', () => {
            refreshBtn.disabled = true;
            refreshBtn.innerHTML = `
                <span class="spinner-border spinner-border-sm me-1" role="status"></span>
                Refreshing...
            `;
            loadCustomerBookings().finally(() => {
                refreshBtn.disabled = false;
                refreshBtn.innerHTML = `
                    <svg xmlns="http://www.w3.org/2000/svg" class="icon icon-sm" width="24" height="24" viewBox="0 0 24 24" stroke-width="2" stroke="currentColor" fill="none" stroke-linecap="round" stroke-linejoin="round">
                        <path stroke="none" d="M0 0h24v24H0z" fill="none"/>
                        <path d="M20 11a8.1 8.1 0 0 0 -15.5 -2m-.5 -4v4h4"/>
                        <path d="M4 13a8.1 8.1 0 0 0 15.5 2m.5 4v-4h-4"/>
                    </svg>
                    Refresh
                `;
            });
        });
    }
}

// Complete initialization
document.addEventListener('DOMContentLoaded', function () {
    const bookingTableContainer = document.getElementById('booking-table-container');
    if (bookingTableContainer) {
        console.log('🚀 Initializing booking table...');

        // Add refresh button
        addRefreshButton();

        // Load customer bookings
        loadCustomerBookings();

        // Auto-refresh every 5 minutes
        setInterval(loadCustomerBookings, 5 * 60 * 1000);
    }
});

// Debug function to check customer ID
function debugCustomerInfo() {
    const token = getAuthToken();
    if (token) {
        const customerId = getCustomerIdFromToken();
        console.log('Debug Info:');
        console.log('- Customer ID from token:', customerId);
        console.log('- Token exists:', !!token);

        // Test the endpoint
        fetch(`https://localhost:6001/api/Booking/customer/${customerId}`, {
            headers: { 'Authorization': `Bearer ${token}` }
        })
            .then(res => res.json())
            .then(data => console.log('- Customer bookings:', data))
            .catch(err => console.error('- Error fetching bookings:', err));
    }
}
// Global function to close booking summary modal
window.closeBookingSummaryModal = function () {
    console.log('🚪 Closing booking summary modal...');

    if (window.bookingSummaryModal) {
        window.bookingSummaryModal.closeModal();
    } else {
        // Fallback if modal instance not available
        const modalElement = document.getElementById('modal-summary');

        if (typeof bootstrap !== 'undefined') {
            const modalInstance = bootstrap.Modal.getInstance(modalElement);
            if (modalInstance) {
                modalInstance.hide();
            }
        } else {
            // Manual close
            if (modalElement) {
                modalElement.classList.remove('show');
                modalElement.style.display = 'none';
                document.body.classList.remove('modal-open');

                // Remove backdrop
                const backdrop = document.querySelector('.modal-backdrop');
                if (backdrop) {
                    backdrop.remove();
                }
            }
        }
    }
};

// Add event listeners for Bootstrap modal events
document.addEventListener('DOMContentLoaded', function () {
    const modalElement = document.getElementById('modal-summary');

    if (modalElement) {
        // Listen for Bootstrap's hide event
        modalElement.addEventListener('hide.bs.modal', function () {
            console.log('🚪 Modal hide event triggered');

            // Stop auto-refresh
            if (window.bookingAutoRefresh) {
                window.bookingAutoRefresh.stopAutoRefresh();
            }

          
            // Clear modal data
            if (window.bookingSummaryModal) {
                window.bookingSummaryModal.clearModalData();
            }
        });

        // Listen for Bootstrap's hidden event (after modal is fully hidden)
        modalElement.addEventListener('hidden.bs.modal', function () {
            console.log('✅ Modal fully hidden');

            // Additional cleanup if needed
            const backdrop = document.querySelector('.modal-backdrop');
            if (backdrop) {
                backdrop.remove();
            }
        });
    }
});

