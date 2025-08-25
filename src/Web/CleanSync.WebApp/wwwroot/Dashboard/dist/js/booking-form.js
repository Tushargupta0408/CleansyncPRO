// ===================================
// 🎯 CleanSync Booking Form - Complete Backend Integration with Cost Calculator
// Connects to Booking API (6001) and Payment API (7001)
// Real-time pricing, booking creation, Stripe payment, and cost estimation
// ===================================
console.log("Initializing the booking form");

class BookingFormManager {
    constructor() {
        this.currentStep = 1;
        this.totalSteps = 5;
        this.formData = {
            serviceCategory: '',
            frequency: 'onetime',
            complexity: 'moderate',
            serviceDate: '',
            timeSlot: '9am',
            addressId: '',
            notes: '',
            isFirstTimeCustomer: true
        };
        this.currentPricing = null;
        this.currentBooking = null;
        this.isCalculatingPrice = false;
        this.selectedAddress = '';

        // API endpoints
        this.BOOKING_API = 'https://localhost:6001';
        this.PAYMENT_API = 'https://localhost:7001';

        // Pricing data for local calculations (fallback)
        this.pricingData = {
            services: {
                house: { name: 'House Cleaning', base: 1199 },
                office: { name: 'Office Cleaning', base: 1999 },
                commercial: { name: 'Commercial Cleaning', base: 3499 },
                residential: { name: 'Residential Cleaning', base: 1499 },
                window: { name: 'Window Cleaning', base: 800 },
                carpet: { name: 'Carpet Cleaning', base: 599 },
                floor: { name: 'Floor Cleaning', base: 799 },
                car: { name: 'Car Cleaning', base: 999 }
            },
            complexity: {
                basic: { multiplier: 0.8, name: 'Basic Clean' },
                moderate: { multiplier: 1.0, name: 'Standard Clean' },
                advanced: { multiplier: 1.8, name: 'Deep Clean' }
            },
            frequency: {
                onetime: { discount: 0, name: 'One Time' },
                weekly: { discount: 0.15, name: 'Weekly' },
                monthly: { discount: 0.10, name: 'Monthly' }
            }
        };

        this.init();
    }

    // ===================================
    // 🔧 Initialization
    // ===================================
    init() {
        console.log('🚀 Initializing CleanSync Booking Form...');
        this.bindEvents();
        this.setMinDate();
        this.updateStepVisibility();
        this.setupCharacterCounter();
        this.loadInitialData();
        this.updateProgress();

        // Initialize with default pricing calculation
        setTimeout(() => {
            this.calculatePricing();
        }, 500);
    }

    // ===================================
    // 🔑 Authentication Helper
    // ===================================
    getAuthToken() {
        // Get JWT token from cookie or storage
        const getCookie = (name) => {
            const value = `; ${document.cookie}`;
            const parts = value.split(`; ${name}=`);
            if (parts.length === 2) return parts.pop().split(';').shift();
        };

        // Look for 'accessToken' instead of 'AuthToken'
        const token = getCookie('accessToken') ||
            getCookie('AuthToken') ||
            localStorage.getItem('authToken') ||
            sessionStorage.getItem('authToken') ||
            '';

        console.log('Token found:', token ? 'Yes' : 'No');

        return token;
    }

    // ===================================
    // 💰 Real-time Pricing Calculator - UPDATED FOR BACKEND API
    // ===================================
    // Add this method to update booking status
    async updateBookingStatus(bookingId, status) {
        try {
            // First, get the current booking details
            const getResponse = await fetch(`${this.BOOKING_API}/api/booking/${bookingId}`, {
                headers: {
                    'Authorization': `Bearer ${this.getAuthToken()}`
                }
            });

            if (!getResponse.ok) {
                throw new Error('Failed to get booking details');
            }

            const currentBooking = await getResponse.json();

            // Update with all required fields
            const updateRequest = {
                workerId: currentBooking.workerId || null,
                status: status, // 0=Pending, 1=Confirmed, 4=Cancelled
                scheduledStartTime: currentBooking.scheduledStartTime,
                scheduledEndTime: currentBooking.scheduledEndTime,
                bufferBefore: currentBooking.bufferBefore || null,
                bufferAfter: currentBooking.bufferAfter || null,
                isLoyaltyApplied: currentBooking.isLoyaltyApplied || false,
                enterpriseContractId: currentBooking.enterpriseContractId || null
            };

            console.log(`📝 Updating booking ${bookingId} status to:`, status);

            const response = await fetch(`${this.BOOKING_API}/api/booking/${bookingId}`, {
                method: 'PUT',
                headers: {
                    'Content-Type': 'application/json',
                    'Authorization': `Bearer ${this.getAuthToken()}`
                },
                body: JSON.stringify(updateRequest)
            });

            if (!response.ok) {
                const error = await response.text();
                throw new Error(`Failed to update booking status: ${response.status} - ${error}`);
            }

            const updatedBooking = await response.json();
            console.log('✅ Booking status updated:', updatedBooking);

            // Clear the cancellation timeout if status is confirmed
            if (status === 1) {
                const timeoutId = sessionStorage.getItem('cancellationTimeout');
                if (timeoutId) {
                    clearTimeout(parseInt(timeoutId));
                    sessionStorage.removeItem('cancellationTimeout');
                }
            }

            return updatedBooking;
        } catch (error) {
            console.error('Failed to update booking status:', error);
            throw error;
        }
    }

    // Add this method to handle payment verification
    async handlePaymentSuccess(bookingId, sessionId) {
        try {
            console.log(`🔍 Verifying payment for booking ${bookingId}, session ${sessionId}`);

            // First verify the payment with your payment API
            const paymentVerification = await fetch(`${this.PAYMENT_API}/api/payments/verify/${sessionId}`, {
                method: 'GET',
                headers: {
                    'Authorization': `Bearer ${this.getAuthToken()}`
                }
            });

            if (paymentVerification.ok) {
                const paymentData = await paymentVerification.json();
                console.log('💳 Payment verification successful:', paymentData);

                // Update booking status to Confirmed (1)
                await this.updateBookingStatus(bookingId, 1);

                // Clear stored booking data
                sessionStorage.removeItem('pendingBookingId');

                // Show success message
                const successAlert = document.createElement('div');
                successAlert.className = 'alert alert-success alert-dismissible fade show';
                successAlert.innerHTML = `
                <strong>Payment Successful!</strong> Your booking has been confirmed.
                <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
            `;
                document.body.prepend(successAlert);

                console.log('✅ Booking confirmed after payment verification');
                return true;
            } else {
                // Payment verification failed, cancel the booking
                console.error('❌ Payment verification failed');
                await this.updateBookingStatus(bookingId, 4);

                const errorAlert = document.createElement('div');
                errorAlert.className = 'alert alert-danger alert-dismissible fade show';
                errorAlert.innerHTML = `
                <strong>Payment Failed!</strong> Your booking has been cancelled. Please try again.
                <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
            `;
                document.body.prepend(errorAlert);

                return false;
            }
        } catch (error) {
            console.error('Error handling payment success:', error);
            // On error, cancel the booking
            await this.updateBookingStatus(bookingId, 4);
            throw error;
        }
    }

    // Update createCheckoutSession to include proper URLs
    async createCheckoutSession(bookingData) {
        try {
            const paymentRequest = {
                amount: this.currentPricing.advanceAmount,
                bookingId: bookingData.id,
                serviceName: this.currentPricing.serviceName,
                serviceCategory: this.formData.serviceCategory,
                complexity: this.formData.complexity,
                frequency: this.formData.frequency,
                timeSlot: this.formData.timeSlot,
                totalAmount: this.currentPricing.totalAmount,
                bookingDateTime: bookingData.scheduledStartTime,
                billingAddress: this.selectedAddress || "",
                city: "Mumbai",
                country: "India",
                postalCode: "400001",
                phone: "",
                // Update these URLs to match your actual routes
                successUrl: `${window.location.origin}/Dashboard/Booking?booking_id=${bookingData.id}&payment_status=success`,
                cancelUrl: `${window.location.origin}/Dashboard/Booking?booking_id=${bookingData.id}&payment_status=cancelled`,
                metadata: {
                    bookingId: bookingData.id,
                    customerId: bookingData.customerId,
                    serviceCategory: this.formData.serviceCategory
                }
            };

            console.log('💳 Creating checkout session:', paymentRequest);

            const response = await fetch(`${this.PAYMENT_API}/api/payments/create-checkout-session`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'Authorization': `Bearer ${this.getAuthToken()}`
                },
                body: JSON.stringify(paymentRequest)
            });

            if (!response.ok) {
                const error = await response.text();
                throw new Error(`Payment session creation failed: ${response.status} - ${error}`);
            }

            const sessionData = await response.json();
            console.log('✅ Checkout session created:', sessionData);

            return sessionData;

        } catch (error) {
            console.error('Failed to create checkout session:', error);
            throw error;
        }
    }
    async calculatePricing() {
        if (this.isCalculatingPrice) return;
        if (!this.formData.serviceCategory || !this.formData.complexity || !this.formData.frequency) {
            return;
        }

        try {
            this.isCalculatingPrice = true;
            this.showPricingLoader();

            const pricingRequest = {
                serviceCategory: this.formData.serviceCategory,
                complexity: this.formData.complexity,
                frequency: this.formData.frequency,
                timeSlot: this.formData.timeSlot || '9am',
                customerId: null, // Will be set by backend from JWT
                isFirstTimeCustomer: this.formData.isFirstTimeCustomer
            };

            console.log('🔄 Calculating pricing:', pricingRequest);

            const response = await fetch(`${this.BOOKING_API}/api/booking/calculate-price`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'Authorization': `Bearer ${this.getAuthToken()}`
                },
                body: JSON.stringify(pricingRequest)
            });

            if (!response.ok) {
                const error = await response.text();
                throw new Error(`Pricing API failed: ${response.status} - ${error}`);
            }

            const pricingData = await response.json();
            console.log('✅ Pricing calculated:', pricingData);

            this.currentPricing = pricingData;
            this.updatePricingDisplay(pricingData);

        } catch (error) {
            console.error('Pricing calculation failed:', error);
            this.showError('Failed to calculate pricing. Please try again.');
            this.calculateFallbackPricing();
        } finally {
            this.isCalculatingPrice = false;
            this.hidePricingLoader();
        }
    }

    // ===================================
    // 🚀 Form Submission - UPDATED FOR BACKEND API
    // ===================================
    async submitBooking() {
        try {
            if (!this.validateCurrentStep()) {
                return;
            }

            if (!this.currentPricing) {
                this.showError('Please wait for pricing calculation to complete');
                return;
            }

            this.showSubmissionLoader();

            // Step 1: Create booking with pending status
            const bookingData = await this.createBooking();
            if (!bookingData) {
                throw new Error('Failed to create booking');
            }

            // Step 2: Create Stripe checkout session
            const checkoutSession = await this.createCheckoutSession(bookingData);
            if (!checkoutSession || !checkoutSession.url) {
                throw new Error('Failed to create payment session');
            }

            // Step 3: Redirect to Stripe checkout
            window.location.href = checkoutSession.url;

        } catch (error) {
            console.error('Error submitting booking:', error);
            this.showError(error.message || 'Failed to process booking. Please try again.');
            this.hideSubmissionLoader();
        }
    }

    // ===================================
    // 📝 Create Booking - NEW METHOD
    // ===================================

    async createBooking() {
        try {
            const serviceDateTime = this.createServiceDateTime();
            console.log('📅 Selected date/time:', {
                date: this.formData.serviceDate,
                timeSlot: this.formData.timeSlot,
                formattedDateTime: serviceDateTime,
                localTime: new Date(serviceDateTime).toLocaleString('en-IN', { timeZone: 'Asia/Kolkata' })
            });


            const bookingRequest = {
                customerId: "00000000-0000-0000-0000-000000000000", // Will be overridden by backend
                serviceCategory: this.formData.serviceCategory,
                complexity: this.formData.complexity,
                frequency: this.formData.frequency,
                bookingDateTime: serviceDateTime,
                timeSlot: this.formData.timeSlot,
                totalAmount: this.currentPricing.totalAmount,
                notes: this.formData.notes || "",
                addressId: this.formData.addressId || "",
                paymentAttempts: 0,
                isFirstTimeCustomer: this.formData.isFirstTimeCustomer,
                // Add these fields
                serviceAddress: this.selectedAddress || "",
                additionalNotes: this.formData.notes || "",
                Status: 0,
                selectedDate: this.formData.serviceDate,
                selectedTimeSlot: this.formData.timeSlot
          
            };

            console.log('📝 Creating booking with PENDING status:', bookingRequest);

            const response = await fetch(`${this.BOOKING_API}/api/booking`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'Authorization': `Bearer ${this.getAuthToken()}`
                },
                body: JSON.stringify(bookingRequest)
            });

            if (!response.ok) {
                const error = await response.text();
                throw new Error(`Booking creation failed: ${response.status} - ${error}`);
            }

            const bookingData = await response.json();
            console.log('✅ Booking created with PENDING status:', bookingData);

            // Store booking ID in session storage for payment verification
            sessionStorage.setItem('pendingBookingId', bookingData.id);

            // Set a timeout to auto-cancel booking if not paid within 30 minutes
            const cancellationTimeout = setTimeout(async () => {
                try {
                    console.log(`⏰ Checking booking ${bookingData.id} for auto-cancellation...`);

                    // Check if booking is still pending
                    const checkResponse = await fetch(`${this.BOOKING_API}/api/booking/${bookingData.id}`, {
                        headers: {
                            'Authorization': `Bearer ${this.getAuthToken()}`
                        }
                    });

                    if (checkResponse.ok) {
                        const currentBooking = await checkResponse.json();
                        console.log(`Current booking status: ${currentBooking.status}`);

                        if (currentBooking.status === 0) { // Still Pending
                            await this.updateBookingStatus(bookingData.id, 4); // Cancel
                            console.log('⏰ Booking auto-cancelled after 30 minutes - no payment received');

                            // Clean up stored data
                            sessionStorage.removeItem('pendingBookingId');
                        }
                    }
                } catch (error) {
                    console.error('Error checking booking status for auto-cancellation:', error);
                }
            }, 30 * 60 * 1000); // 30 minutes

            // Store timeout ID so it can be cleared if payment is made
            sessionStorage.setItem('cancellationTimeout', cancellationTimeout);

            this.currentBooking = bookingData;
            return bookingData;

        } catch (error) {
            console.error('Failed to create booking:', error);
            throw error;
        }
    }

    // ===================================
    // 📅 Date & Time Helpers
    // ===================================
    createServiceDateTime() {
        try {
            const serviceDate = this.formData.serviceDate;
            const timeSlot = this.formData.timeSlot;

            console.log('🔍 Debug - Form Data:', {
                serviceDate: serviceDate,
                timeSlot: timeSlot,
                fullFormData: this.formData
            });

            // Validate inputs
            if (!serviceDate) {
                console.error('Service date is missing');
                return new Date().toISOString();
            }

            // Map time slots to actual times
            const timeMapping = {
                '9am': '09:00:00',
                '11am': '11:00:00',
                '1pm': '13:00:00',
                '3pm': '15:00:00',
                '5pm': '17:00:00',
                '7pm': '19:00:00'
            };

            const time = timeMapping[timeSlot] || '09:00:00';

            // Create date-time string in local time
            const dateTimeString = `${serviceDate}T${time}`;
            console.log('📅 Creating date-time string:', dateTimeString);

            // Create Date object in local time
            const localDateTime = new Date(dateTimeString);

            // Check if date is valid
            if (isNaN(localDateTime.getTime())) {
                console.error('Invalid date created from:', dateTimeString);
                const tomorrow = new Date();
                tomorrow.setDate(tomorrow.getDate() + 1);
                tomorrow.setHours(9, 0, 0, 0);
                return tomorrow.toISOString();
            }

            console.log('✅ Final date-time being sent:', dateTimeString);

            // Return just the date-time string
            return dateTimeString;

        } catch (error) {
            console.error('Error creating service date time:', error);
            const tomorrow = new Date();
            tomorrow.setDate(tomorrow.getDate() + 1);
            tomorrow.setHours(9, 0, 0, 0);
            return tomorrow.toISOString();
        }
    }
    setMinDate() {
        const tomorrow = new Date();
        tomorrow.setDate(tomorrow.getDate() + 1);
        const minDate = tomorrow.toISOString().split('T')[0];

        const dateInput = document.getElementById('serviceDate');
        if (dateInput) {
            dateInput.setAttribute('min', minDate);
            dateInput.value = minDate;
            this.formData.serviceDate = minDate;
        }
    }

    // ===================================
    // 💰 Pricing Display Update
    // ===================================
    updatePricingDisplay(pricing) {
        // Update service name and description
        const serviceTypeName = document.getElementById('serviceTypeName');
        if (serviceTypeName) {
            serviceTypeName.textContent = pricing.serviceName || this.getServiceDisplayName();
        }

        // Update base price
        const basePrice = document.getElementById('basePrice');
        if (basePrice) {
            basePrice.textContent = `₹${pricing.basePrice.toFixed(2)}`;
        }

        // Time premium
        const timePremiumRow = document.getElementById('timePremiumRow');
        const timePremium = document.getElementById('timePremium');
        if (pricing.timePremium > 0) {
            timePremiumRow.style.display = 'flex';
            timePremium.textContent = `₹${pricing.timePremium.toFixed(2)}`;
        } else {
            timePremiumRow.style.display = 'none';
        }

        // Frequency discount
        const frequencyDiscountRow = document.getElementById('frequencyDiscountRow');
        const frequencyDiscount = document.getElementById('frequencyDiscount');
        const discountName = document.getElementById('discountName');

        if (pricing.frequencyDiscount > 0) {
            frequencyDiscountRow.style.display = 'flex';
            frequencyDiscount.textContent = `-₹${pricing.frequencyDiscount.toFixed(2)}`;
            discountName.textContent = `${pricing.frequencyDiscountPercent}% Frequency Discount`;
        } else {
            frequencyDiscountRow.style.display = 'none';
        }

        // Update totals
        const subtotal = document.getElementById('subtotal');
        const gst = document.getElementById('gst');
        const totalAmount = document.getElementById('totalAmount');
        const advanceAmount = document.getElementById('advanceAmount');

        if (subtotal) subtotal.textContent = `₹${pricing.subtotal.toFixed(2)}`;
        if (gst) gst.textContent = `₹${pricing.gstAmount.toFixed(2)}`;
        if (totalAmount) totalAmount.textContent = `₹${pricing.totalAmount.toFixed(2)}`;
        if (advanceAmount) advanceAmount.textContent = pricing.advanceAmount.toFixed(2);

        console.log('💰 Pricing display updated:', pricing);
    }

    // ===================================
    // 📊 Update Progress Bar
    // ===================================
    updateProgress() {
        const progressFill = document.getElementById('progressFill');
        const progressText = document.getElementById('progressText');

        if (progressFill && progressText) {
            const progressPercent = (this.currentStep / this.totalSteps) * 100;
            progressFill.style.width = `${progressPercent}%`;
            progressText.textContent = `Step ${this.currentStep} of ${this.totalSteps}`;
        }
    }

    // ===================================
    // 🎯 Event Binding
    // ===================================
    bindEvents() {
        // Navigation buttons - Add null checks and ensure elements exist
        const nextBtn = document.getElementById('nextBtn');
        const prevBtn = document.getElementById('prevBtn');
        const paymentBtn = document.getElementById('paymentBtn');
        // In bindEvents method, update the notes textarea handler
        const notesTextarea = document.querySelector('textarea[name="notes"]');
        if (notesTextarea) {
            notesTextarea.addEventListener('input', (e) => {
                this.formData.notes = e.target.value;
                this.formData.additionalNotes = e.target.value; // Add this line
                this.updateCharacterCount();
            });
        }

        if (nextBtn) {
            // Remove any existing listeners first
            nextBtn.replaceWith(nextBtn.cloneNode(true));
            const newNextBtn = document.getElementById('nextBtn');

            newNextBtn.addEventListener('click', (e) => {
                e.preventDefault();
                e.stopPropagation();
                console.log('Next button clicked - current step:', this.currentStep);
                this.nextStep();
            });
        }

        if (prevBtn) {
            // Remove any existing listeners first
            prevBtn.replaceWith(prevBtn.cloneNode(true));
            const newPrevBtn = document.getElementById('prevBtn');

            newPrevBtn.addEventListener('click', (e) => {
                e.preventDefault();
                e.stopPropagation();
                console.log('Previous button clicked - current step:', this.currentStep);
                this.prevStep();
            });
        }

        if (paymentBtn) {
            // Remove any existing listeners first
            paymentBtn.replaceWith(paymentBtn.cloneNode(true));
            const newPaymentBtn = document.getElementById('paymentBtn');

            newPaymentBtn.addEventListener('click', (e) => {
                e.preventDefault();
                e.stopPropagation();
                console.log('Payment button clicked');
                this.submitBooking();
            });
        }

        // Rest of your event bindings...
        // Step 1: Service Selection & Frequency
        const serviceSelect = document.querySelector('select[name="serviceCategory"]');
        if (serviceSelect) {
            serviceSelect.addEventListener('change', (e) => {
                this.formData.serviceCategory = e.target.value;
                this.updateServiceDisplay();
                this.calculatePricing();
                this.updateBookingSummary();
            });
        }

        // ... rest of the event bindings remain the same
        document.querySelectorAll('input[name="frequency"]').forEach(radio => {
            radio.addEventListener('change', (e) => {
                this.formData.frequency = e.target.value;
                console.log('📅 Frequency selected:', e.target.value);
                this.updateFrequencyDisplay();
                this.calculatePricing();
                this.updateBookingSummary();
            });
        });

        // Complexity selection
        document.querySelectorAll('input[name="complexity"]').forEach(radio => {
            radio.addEventListener('change', (e) => {
                this.formData.complexity = e.target.value;
                console.log('🎯 Complexity selected:', e.target.value);
                this.updateComplexityDisplay();
                this.calculatePricing();
                this.updateBookingSummary();
            });
        });


        // Address selection
        const addressSelect = document.getElementById('savedAddresses');
        if (addressSelect) {
            addressSelect.addEventListener('change', (e) => {
                this.formData.addressId = e.target.value;
                console.log('📍 Address selected:', e.target.value);
                const selectedOption = addressSelect.options[addressSelect.selectedIndex];
                this.updateSelectedAddress(selectedOption);
                this.updateBookingSummary();
            });
        }

        // Date selection - THIS IS CRITICAL!
        const dateInput = document.getElementById('serviceDate');
        if (dateInput) {
            dateInput.addEventListener('change', (e) => {
                this.formData.serviceDate = e.target.value;
                console.log('📅 Date selected:', e.target.value);
                this.updateBookingSummary();
            });
        }

        // Time slot selection - THIS IS CRITICAL!
        document.querySelectorAll('input[name="timeSlot"]').forEach(radio => {
            radio.addEventListener('change', (e) => {
                this.formData.timeSlot = e.target.value;
                console.log('⏰ Time slot selected:', e.target.value);
                this.calculatePricing(); // Recalculate for time premium
                this.updateBookingSummary();
            });
        });

        


    }

    // ===================================
    // 🧭 Step Navigation
    // ===================================
    nextStep() {
        console.log('NextStep called - Current step:', this.currentStep);

        if (this.validateCurrentStep()) {
            console.log('Validation passed');

            if (this.currentStep < this.totalSteps) {
                this.currentStep++;
                console.log('Moving to step:', this.currentStep);

                this.updateStepVisibility();
                this.updateProgress();
                this.scrollToTop();

                // Update booking summary on final step
                if (this.currentStep === this.totalSteps) {
                    this.updateBookingSummary();
                }
            }
        } else {
            console.log('Validation failed for step:', this.currentStep);
        }
    }

    prevStep() {
        if (this.currentStep > 1) {
            this.currentStep--;
            this.updateStepVisibility();
            this.updateProgress();
            this.scrollToTop();
        }
    }

    updateStepVisibility() {
        // Hide all steps
        document.querySelectorAll('.form-step').forEach(step => {
            step.classList.remove('active');
        });

        // Show current step
        const currentStepElement = document.querySelector(`[data-step="${this.currentStep}"]`);
        if (currentStepElement) {
            currentStepElement.classList.add('active');
        }

        // Update navigation buttons
        const prevBtn = document.getElementById('prevBtn');
        const nextBtn = document.getElementById('nextBtn');
        const paymentBtn = document.getElementById('paymentBtn');

        if (prevBtn) prevBtn.style.display = this.currentStep > 1 ? 'inline-flex' : 'none';

        if (this.currentStep === this.totalSteps) {
            if (nextBtn) nextBtn.style.display = 'none';
            if (paymentBtn) paymentBtn.style.display = 'inline-flex';
        } else {
            if (nextBtn) nextBtn.style.display = 'inline-flex';
            if (paymentBtn) paymentBtn.style.display = 'none';
        }

        // Update next button text
        if (nextBtn) {
            if (this.currentStep === this.totalSteps - 1) {
                nextBtn.innerHTML = `Review & Pay <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" stroke-width="2" stroke="currentColor" fill="none" stroke-linecap="round" stroke-linejoin="round"><line x1="5" y1="12" x2="19" y2="12"></line><polyline points="12,5 19,12 12,19"></polyline></svg>`;
            } else {
                nextBtn.innerHTML = `Next <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" stroke-width="2" stroke="currentColor" fill="none" stroke-linecap="round" stroke-linejoin="round"><line x1="5" y1="12" x2="19" y2="12"></line><polyline points="12,5 19,12 12,19"></polyline></svg>`;
            }
        }
    }

    scrollToTop() {
        const card = document.querySelector('.service-booking-card');
        if (card) {
            card.scrollIntoView({ behavior: 'smooth', block: 'start' });
        } else {
            window.scrollTo({ top: 0, behavior: 'smooth' });
        }
    }

    // ===================================
    // ✅ Form Validation
    // ===================================
    validateCurrentStep() {
        this.clearErrors();

        switch (this.currentStep) {
            case 1:
                return this.validateStep1();
            case 2:
                return this.validateStep2();
            case 3:
                return this.validateStep3();
            case 4:
                return this.validateStep4();
            case 5:
                return this.validateStep5();
            default:
                return true;
        }
    } validateStep1() {
        const serviceSelect = document.querySelector('select[name="serviceCategory"]');
        if (!serviceSelect || !serviceSelect.value) {
            this.showFieldError(serviceSelect, 'Please select a service category');
            return false;
        }

        const frequency = document.querySelector('input[name="frequency"]:checked');
        if (!frequency) {
            this.showRadioGroupError('frequency', 'Please select service frequency');
            return false;
        }

        return true;
    }

    validateStep2() {
        const complexity = document.querySelector('input[name="complexity"]:checked');
        if (!complexity) {
            this.showRadioGroupError('complexity', 'Please select service complexity');
            return false;
        }
        return true;
    }

    validateStep3() {
        const addressSelect = document.getElementById('savedAddresses');
        if (!addressSelect || !addressSelect.value) {
            this.showFieldError(addressSelect, 'Please select a service address');
            return false;
        }
        return true;
    }

    validateStep4() {
        const serviceDate = document.getElementById('serviceDate');
        if (!serviceDate || !serviceDate.value) {
            this.showFieldError(serviceDate, 'Please select a service date');
            return false;
        }

        // Validate date is not in the past
        const selectedDate = new Date(serviceDate.value);
        const today = new Date();
        today.setHours(0, 0, 0, 0);

        if (selectedDate <= today) {
            this.showFieldError(serviceDate, 'Please select a future date');
            return false;
        }

        const timeSlot = document.querySelector('input[name="timeSlot"]:checked');
        if (!timeSlot) {
            this.showRadioGroupError('timeSlot', 'Please select a time slot');
            return false;
        }

        return true;
    }

    validateStep5() {
        if (!this.currentPricing) {
            this.showError('Pricing calculation is required');
            return false;
        }
        return true;
    }

    // ===================================
    // 🚨 Error Handling
    // ===================================
    showError(message) {
        this.clearErrors();

        const currentStep = document.querySelector('.form-step.active');
        if (currentStep) {
            const errorDiv = document.createElement('div');
            errorDiv.className = 'alert alert-danger form-error';
            errorDiv.innerHTML = `
                <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" stroke-width="2" stroke="currentColor" fill="none" stroke-linecap="round" stroke-linejoin="round">
                    <circle cx="12" cy="12" r="10"></circle>
                    <line x1="15" y1="9" x2="9" y2="15"></line>
                    <line x1="9" y1="9" x2="15" y2="15"></line>
                </svg>
                ${message}
            `;

            const stepHeader = currentStep.querySelector('.step-header');
            if (stepHeader) {
                stepHeader.insertAdjacentElement('afterend', errorDiv);
            }

            // Auto-hide after 5 seconds
            setTimeout(() => {
                if (errorDiv.parentNode) {
                    errorDiv.remove();
                }
            }, 5000);
        }
    }

    showFieldError(field, message) {
        if (!field) return;

        field.classList.add('is-invalid');

        // Remove existing error
        const existingError = field.parentNode.querySelector('.error-message');
        if (existingError) {
            existingError.remove();
        }

        // Add new error
        const errorDiv = document.createElement('div');
        errorDiv.className = 'error-message';
        errorDiv.style.cssText = 'color: var(--danger-color); font-size: 0.8rem; margin-top: 0.25rem; font-weight: 500;';
        errorDiv.textContent = message;
        field.parentNode.appendChild(errorDiv);
    }

    clearFieldError(field) {
        if (!field) return;

        field.classList.remove('is-invalid');
        const existingError = field.parentNode.querySelector('.error-message');
        if (existingError) {
            existingError.remove();
        }
    }

    showRadioGroupError(groupName, message) {
        const container = document.querySelector(`.${groupName}-options, .time-slots, .frequency-options, .complexity-options`);
        if (!container) return;

        container.style.border = '2px solid var(--danger-color)';
        container.style.borderRadius = '12px';
        container.style.padding = '1rem';

        // Add error message
        let errorDiv = container.parentNode.querySelector('.radio-error-message');
        if (!errorDiv) {
            errorDiv = document.createElement('div');
            errorDiv.className = 'radio-error-message';
            errorDiv.style.cssText = 'color: var(--danger-color); font-size: 0.8rem; margin-top: 0.5rem; font-weight: 500; text-align: center;';
            container.parentNode.appendChild(errorDiv);
        }
        errorDiv.textContent = message;
    }

    clearRadioGroupError(groupName) {
        const container = document.querySelector(`.${groupName}-options, .time-slots, .frequency-options, .complexity-options`);
        if (!container) return;

        container.style.border = '';
        container.style.padding = '';

        const errorDiv = container.parentNode.querySelector('.radio-error-message');
        if (errorDiv) {
            errorDiv.remove();
        }
    }

    clearErrors() {
        document.querySelectorAll('.form-error').forEach(error => error.remove());
        document.querySelectorAll('.error-message').forEach(error => error.remove());
        document.querySelectorAll('.radio-error-message').forEach(error => error.remove());
        document.querySelectorAll('.is-invalid').forEach(field => field.classList.remove('is-invalid'));
    }

    // ===================================
    // 🎨 Display Updates
    // ===================================
    updateServiceDisplay() {
        const select = document.querySelector('select[name="serviceCategory"]');
        if (select && select.value) {
            const selectedOption = select.options[select.selectedIndex];
            const serviceName = selectedOption.textContent.replace(/🏠|🏢|🏬|🏘️|🪟|🪑|🧽|🚗/, '').trim();

            // Update service type name in pricing display
            const serviceTypeName = document.getElementById('serviceTypeName');
            if (serviceTypeName) {
                serviceTypeName.textContent = serviceName;
            }
        }
    }

    updateFrequencyDisplay() {
        const itemDesc = document.querySelector('.item-desc');
        if (itemDesc) {
            const complexityText = this.getComplexityDisplayText();
            const frequencyText = this.getFrequencyDisplayText();
            itemDesc.textContent = `${complexityText} • ${frequencyText}`;
        }
    }

    updateComplexityDisplay() {
        const itemDesc = document.querySelector('.item-desc');
        if (itemDesc) {
            const complexityText = this.getComplexityDisplayText();
            const frequencyText = this.getFrequencyDisplayText();
            itemDesc.textContent = `${complexityText} • ${frequencyText}`;
        }
    }

    updateBookingSummary() {
        // Update service
        const serviceSelect = document.querySelector('select[name="serviceCategory"]');
        const complexityRadio = document.querySelector('input[name="complexity"]:checked');
        const summaryService = document.getElementById('summaryService');

        if (serviceSelect?.value && complexityRadio && summaryService) {
            const service = this.pricingData.services[serviceSelect.value];
            const complexity = this.pricingData.complexity[complexityRadio.value];
            summaryService.textContent = `${complexity.name} ${service.name}`;
        }

        // Update date and time
        const dateInput = document.getElementById('serviceDate');
        const timeSlotRadio = document.querySelector('input[name="timeSlot"]:checked');
        const summaryDateTime = document.getElementById('summaryDateTime');

        if (dateInput?.value && timeSlotRadio && summaryDateTime) {
            const date = new Date(dateInput.value).toLocaleDateString('en-US', {
                weekday: 'long',
                year: 'numeric',
                month: 'long',
                day: 'numeric'
            });
            const timeText = timeSlotRadio.parentNode.querySelector('.time-text');
            const timeSlot = timeText ? timeText.textContent : timeSlotRadio.value;
            summaryDateTime.textContent = `${date} at ${timeSlot}`;
        }

        // Update address
        const addressSelect = document.getElementById('savedAddresses');
        const summaryAddress = document.getElementById('summaryAddress');

        if (addressSelect?.value && summaryAddress) {
            const addressText = addressSelect.options[addressSelect.selectedIndex].text;
            summaryAddress.textContent = addressText.replace('📍 ', '');
        }
    }

    getServiceDisplayName() {
        const select = document.querySelector('select[name="serviceCategory"]');
        if (select && select.value) {
            const selectedOption = select.options[select.selectedIndex];
            return selectedOption.textContent.replace(/🏠|🏢|🏬|🏘️|🪟|🪑|🧽|🚗/, '').trim();
        }
        return 'House Cleaning';
    }

    getComplexityDisplayText() {
        const complexityMap = {
            'basic': 'Basic complexity',
            'moderate': 'Moderate complexity',
            'advanced': 'Advanced complexity'
        };
        return complexityMap[this.formData.complexity] || 'Moderate complexity';
    }

    getFrequencyDisplayText() {
        const frequencyMap = {
            'onetime': 'One time',
            'weekly': 'Weekly',
            'monthly': 'Monthly'
        };
        return frequencyMap[this.formData.frequency] || 'One time';
    }

    // ===================================
    // 🏠 Address Management
    // ===================================
    updateSelectedAddress(selectedOption) {
        if (selectedOption && selectedOption.value) {
            const addressCard = document.getElementById('selectedAddressCard');
            const addressText = document.getElementById('selectedAddressText');
            const addressDetails = document.getElementById('selectedAddressDetails');
            const fullAddress = selectedOption.textContent.replace('📍 ', '');
            const addressParts = fullAddress.split(', ');

            if (addressText) {
                addressText.textContent = addressParts.slice(0, -3).join(', ') || fullAddress;
            }
            if (addressDetails) {
                addressDetails.textContent = addressParts.slice(-3).join(', ') || '';
            }
            if (addressCard) {
                addressCard.style.display = 'block';
            }

            // Store the full address and ID
            this.selectedAddress = fullAddress;
            this.formData.fullAddress = fullAddress; // Add this line
        }
    }

    // ===================================
    // 📝 Character Counter
    // ===================================
    setupCharacterCounter() {
        this.updateCharacterCount();
    }

    updateCharacterCount() {
        const textarea = document.querySelector('textarea[name="notes"]');
        const counter = document.getElementById('characterCount');

        if (textarea && counter) {
            const currentLength = textarea.value.length;
            const maxLength = textarea.getAttribute('maxlength') || 200;
            counter.textContent = `${currentLength}/${maxLength}`;

            // Add visual feedback
            if (currentLength > maxLength * 0.9) {
                counter.style.color = '#ff6b6b';
            } else if (currentLength > maxLength * 0.8) {
                counter.style.color = 'var(--warning-color)';
            } else {
                counter.style.color = '#666';
            }
        }
    }

    // ===================================
    // 📦 Initial Data Loading
    // ===================================
    async loadInitialData() {
        try {
            // Check if user is authenticated
            const token = this.getAuthToken();
            if (!token) {
                console.warn('⚠️ No auth token found. User may need to login.');
                // You might want to redirect to login or show a message
            }

            // You can load additional data here if needed
            console.log('✅ Initial data loaded');
        } catch (error) {
            console.error('Error loading initial data:', error);
        }
    }

    // ===================================
    // 🔄 Loading States
    // ===================================
    showPricingLoader() {
        const pricingCard = document.querySelector('.pricing-card');
        if (pricingCard) {
            pricingCard.style.opacity = '0.6';
            pricingCard.style.pointerEvents = 'none';

            // Add loading spinner if not exists
            if (!pricingCard.querySelector('.pricing-loader')) {
                const loader = document.createElement('div');
                loader.className = 'pricing-loader';
                loader.innerHTML = `
                    <div class="text-center py-3">
                        <div class="spinner-border spinner-border-sm text-primary" role="status">
                                                        <span class="visually-hidden">Calculating price...</span>
                        </div>
                        <div class="small mt-2">Calculating price...</div>
                    </div>
                `;
                pricingCard.querySelector('.pricing-body').prepend(loader);
            }
        }
    }

    hidePricingLoader() {
        const pricingCard = document.querySelector('.pricing-card');
        if (pricingCard) {
            pricingCard.style.opacity = '1';
            pricingCard.style.pointerEvents = 'auto';

            const loader = pricingCard.querySelector('.pricing-loader');
            if (loader) {
                loader.remove();
            }
        }
    }

    showSubmissionLoader() {
        const paymentBtn = document.getElementById('paymentBtn');
        if (paymentBtn) {
            paymentBtn.disabled = true;
            paymentBtn.innerHTML = `
                <span class="spinner-border spinner-border-sm me-2" role="status"></span>
                Processing booking...
            `;
        }

        // Disable form
        const form = document.getElementById('bookingForm');
        if (form) {
            form.style.pointerEvents = 'none';
            form.style.opacity = '0.7';
        }
    }

    hideSubmissionLoader() {
        const paymentBtn = document.getElementById('paymentBtn');
        if (paymentBtn) {
            paymentBtn.disabled = false;
            paymentBtn.innerHTML = `
                <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" stroke-width="2" stroke="currentColor" fill="none" stroke-linecap="round" stroke-linejoin="round">
                    <rect x="1" y="3" width="15" height="13"></rect>
                    <path d="M16 8h4a2 2 0 0 1 2 2v6a2 2 0 0 1 -2 2h-4"></path>
                    <path d="M4 8h2a2 2 0 0 1 2 2v2a2 2 0 0 1 -2 2h-2"></path>
                </svg>
                Proceed to Payment
            `;
        }

        // Re-enable form
        const form = document.getElementById('bookingForm');
        if (form) {
            form.style.pointerEvents = 'auto';
            form.style.opacity = '1';
        }
    }

    // ===================================
    // 💰 Fallback Pricing (if API fails)
    // ===================================
    calculateFallbackPricing() {
        console.log('🔄 Using fallback pricing calculation');

        const basePrice = this.pricingData.services[this.formData.serviceCategory]?.base || 1199;
        const complexityMultiplier = this.pricingData.complexity[this.formData.complexity]?.multiplier || 1.0;
        const adjustedPrice = Math.round(basePrice * complexityMultiplier);

        // Time premium
        let timePremium = 0;
        if (['5pm', '7pm'].includes(this.formData.timeSlot)) {
            timePremium = 100;
        }

        // Frequency discount
        let frequencyDiscount = 0;
        let frequencyDiscountPercent = 0;
        const frequencyData = this.pricingData.frequency[this.formData.frequency];
        if (frequencyData && frequencyData.discount > 0) {
            frequencyDiscountPercent = frequencyData.discount * 100;
            frequencyDiscount = Math.round(adjustedPrice * frequencyData.discount);
        }

        // First time discount
        const firstTimeDiscount = this.formData.isFirstTimeCustomer ? 150 : 0;
        const platformFee = 50;

        // Calculate totals
        const subtotal = adjustedPrice + timePremium + platformFee - frequencyDiscount - firstTimeDiscount;
        const gstAmount = Math.round(subtotal * 0.18);
        const totalAmount = subtotal + gstAmount;
        const advanceAmount = Math.round(totalAmount * 0.5);

        const fallbackPricing = {
            basePrice: adjustedPrice,
            serviceName: this.getServiceDisplayName(),
            complexityLevel: this.formData.complexity,
            timePremium: timePremium,
            platformFee: platformFee,
            frequencyDiscount: frequencyDiscount,
            frequencyDiscountPercent: frequencyDiscountPercent,
            firstTimeDiscount: firstTimeDiscount,
            subtotal: subtotal,
            gstAmount: gstAmount,
            gstPercent: 18,
            totalAmount: totalAmount,
            advanceAmount: advanceAmount
        };

        this.currentPricing = fallbackPricing;
        this.updatePricingDisplay(fallbackPricing);
    }

    // ===================================
    // 🛠️ Utility Methods
    // ===================================
    getAntiForgeryToken() {
        const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;
        if (!token) {
            console.warn('Anti-forgery token not found');
        }
        return token || '';
    }

    delay(ms) {
        return new Promise(resolve => setTimeout(resolve, ms));
    }

    // ===================================
    // 🗺️ Map Modal Functions
    // ===================================
    openMapModal() {
        const modal = document.getElementById('mapModal');
        if (modal) {
            modal.style.display = 'block';
        }
    }

    closeMapModal() {
        const modal = document.getElementById('mapModal');
        if (modal) {
            modal.style.display = 'none';
        }
    }

    confirmLocation() {
        // TODO: Handle map location confirmation
        this.closeMapModal();
        console.log('Location confirmed');
    }
}

// ===================================
// 💰 Cost Calculator Functionality
// ===================================
class CostCalculator {
    constructor() {
        this.basePrices = {
            house_cleaning: 1199,
            office_cleaning: 1999,
            commercial_cleaning: 3499,
            residential_cleaning: 1499,
            window_cleaning: 149,
            carpet_cleaning: 599,
            floor_cleaning: 799,
            car_cleaning: 999
        };

        this.init();
    }

    init() {

        const form = document.getElementById("costCalculatorForm");
        if (form) {
            form.addEventListener("submit", (e) => this.handleCalculation(e));
        }
    }

    handleCalculation(e) {
        e.preventDefault();

        const service = document.querySelector("select[name='service']")?.value;
        const frequency = document.querySelector("select[name='clean_type']")?.value;
        const areaInput = document.querySelector("input[name='Floor-Area']")?.value;

        if (!areaInput || isNaN(areaInput) || areaInput <= 0) {
            return this.showEstimate("Please enter a valid area in sq ft.");
        }

        const area = parseInt(areaInput);
        let basePrice = 0;

        switch (service) {
            case "house_cleaning":
                basePrice = this.basePrices[service];
                if (area > 1000) {
                    const extra = (area - 1000) * 1.1;
                    basePrice += extra;
                }
                break;

            case "office_cleaning":
                basePrice = this.basePrices[service];
                if (area > 1500) {
                    const extra = (area - 1500) * 1.3;
                    basePrice += extra;
                } break;

            case "commercial_cleaning":
                basePrice = this.basePrices[service];
                break;

            case "residential_cleaning":
                basePrice = this.basePrices[service];
                break;

            case "window_cleaning":
                // charged per window — assume area = window count
                basePrice = this.basePrices[service] * area;
                break;

            case "carpet_cleaning":
                // per room — assume area = room count
                basePrice = this.basePrices[service] * area;
                break;

            case "floor_cleaning":
                // per room — assume area = room count
                basePrice = this.basePrices[service] * area;
                break;

            case "car_cleaning":
                // per vehicle — assume area = car count
                basePrice = this.basePrices[service] * area;
                break;

            default:
                return this.showEstimate("Please select a valid service.");
        }

        // Apply frequency discount
        if (frequency === "weekly") {
            basePrice = basePrice * 4 * 0.9; // 10% off
        } else if (frequency === "monthly") {
            basePrice = basePrice * 12 * 0.8; // 20% off
        }

        return this.showEstimate(`Estimated Cost: <span style="color: green;">₹${Math.round(basePrice)}</span> (INR)`);
    }

    showEstimate(message) {
        const resultBox = document.querySelector(".result");
        if (resultBox) {
            resultBox.innerHTML = message;
            resultBox.style.display = "block";
            resultBox.style.padding = "10px";
            resultBox.style.color = "#fb923c";
            resultBox.style.fontSize = "18px";
            resultBox.style.fontWeight = "500";
        }
    }
}

// ===================================
// 🚀 Initialize Form Manager
// ===================================
document.addEventListener('DOMContentLoaded', function () {
    console.log('🎯 DOM Content Loaded - Initializing Booking Form');

    // Check if booking form exists
    const bookingForm = document.getElementById('bookingForm');
    if (bookingForm) {
        // Prevent default form submission
        bookingForm.addEventListener('submit', (e) => {
            e.preventDefault();
            console.log('Form submission prevented - using custom handler');
        });

        window.bookingFormManager = new BookingFormManager();
        console.log('✅ Booking Form Manager initialized successfully');
    } else {
        console.warn('⚠️ Booking form not found on this page');
    }

    // Initialize Cost Calculator
    window.costCalculator = new CostCalculator();
    console.log('✅ Cost Calculator initialized successfully');
});

// ===================================
// 🌐 Global Functions (for onclick events)
// ===================================
function confirmLocation() {
    if (window.bookingFormManager) {
        window.bookingFormManager.confirmLocation();
    }
}

function closeMap() {
    if (window.bookingFormManager) {
        window.bookingFormManager.closeMapModal();
    }
}

// Map button click handler
document.addEventListener('click', function (e) {
    if (e.target.closest('.btn-map')) {
        if (window.bookingFormManager) {
            window.bookingFormManager.openMapModal();
        }
    }
});

console.log('📋 Booking Form JavaScript loaded successfully');

// ===================================
// 🔧 Form Field Name Updates
// ===================================
// Update form to add name attributes if missing
document.addEventListener('DOMContentLoaded', function () {
    // Add name attribute to service category select
    // Add name attribute to service category select
    const serviceSelect = document.querySelector('select.modern-select');
    if (serviceSelect && !serviceSelect.name) {
        serviceSelect.name = 'serviceCategory';
    }

    // Add name attribute to saved addresses
    const addressSelect = document.getElementById('savedAddresses');
    if (addressSelect && !addressSelect.name) {
        addressSelect.name = 'addressId';
    }

    // Add name attribute to service date
    const dateInput = document.getElementById('serviceDate');
    if (dateInput && !dateInput.name) {
        dateInput.name = 'bookingDate';
    }
});

// ===================================
// 📊 Debugging Helper
// ===================================
window.debugBookingForm = function () {
    if (window.bookingFormManager) {
        console.log('=== Booking Form Debug Info ===');
        console.log('Current Step:', window.bookingFormManager.currentStep);
        console.log('Form Data:', window.bookingFormManager.formData);
        console.log('Current Pricing:', window.bookingFormManager.currentPricing);
        console.log('Current Booking:', window.bookingFormManager.currentBooking);
        console.log('Auth Token:', window.bookingFormManager.getAuthToken() ? 'Present' : 'Missing');
        console.log('==============================');
    } else {
        console.warn('Booking Form Manager not initialized');
    }
};

// ===================================
// 🚨 Error Recovery
// ===================================
window.addEventListener('error', function (event) {
    //console.error('Global error caught:', event.error);

    // If it's a network error during booking submission
    if (event.error && event.error.message && event.error.message.includes('booking')) {
        if (window.bookingFormManager) {
            window.bookingFormManager.hideSubmissionLoader();
            window.bookingFormManager.showError('An unexpected error occurred. Please try again.');
        }
    }
});

// ===================================
// 📱 Payment Success/Cancel Handlers
// ===================================
// Check URL parameters for payment status

// Update your payment status check - add this at the end of your script
// Update your payment status check - add this at the end of your script
document.addEventListener('DOMContentLoaded', function () {
    const urlParams = new URLSearchParams(window.location.search);
    const sessionId = urlParams.get('session_id'); // Stripe session ID from redirect
    const paymentStatus = urlParams.get('payment_status');
    const bookingId = urlParams.get('booking_id');
    const cancelled = urlParams.get('cancelled');

    // Handle successful payment
    if (paymentStatus === 'success' && bookingId && window.bookingFormManager) {
        console.log('🎯 Payment success detected - updating booking status to CONFIRMED...');

        // Update booking status to Confirmed (1)
        window.bookingFormManager.updateBookingStatus(bookingId, 1)
            .then(() => {
                const successAlert = document.createElement('div');
                successAlert.className = 'alert alert-success alert-dismissible fade show';
                successAlert.innerHTML = `
                    <strong>Payment Successful!</strong> Your booking has been confirmed.
                    <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                `;
                document.body.prepend(successAlert);

                // Clear stored booking data
                sessionStorage.removeItem('pendingBookingId');
                sessionStorage.removeItem('cancellationTimeout');

                // Reset form for new booking
                window.bookingFormManager.currentStep = 1;
                window.bookingFormManager.updateStepVisibility();
                window.bookingFormManager.updateProgress();

                // Clear form data
                window.bookingFormManager.formData = {
                    serviceCategory: '',
                    frequency: 'onetime',
                    complexity: 'moderate',
                    serviceDate: '',
                    timeSlot: '9am',
                    addressId: '',
                    notes: '',
                    isFirstTimeCustomer: true
                };

                console.log('✅ Booking confirmed successfully');
            })
            .catch(error => {
                console.error('Failed to update booking status:', error);

                const errorAlert = document.createElement('div');
                errorAlert.className = 'alert alert-danger alert-dismissible fade show';
                errorAlert.innerHTML = `
                    <strong>Error!</strong> Payment received but failed to confirm booking. Please contact support with booking ID: ${bookingId}
                    <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                `;
                document.body.prepend(errorAlert);
            });
    }
    // Handle cancelled payment (either by payment_status or cancelled param)
    else if ((paymentStatus === 'cancelled' || cancelled === 'true') && bookingId && window.bookingFormManager) {
        console.log('❌ Payment cancelled by user');

        // Update booking status to Cancelled (4)
        window.bookingFormManager.updateBookingStatus(bookingId, 4)
            .then(() => {
                const cancelAlert = document.createElement('div');
                cancelAlert.className = 'alert alert-warning alert-dismissible fade show';
                cancelAlert.innerHTML = `
                    <strong>Payment Cancelled</strong> Your booking has been cancelled. You can create a new booking anytime.
                    <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                `;
                document.body.prepend(cancelAlert);

                // Clear stored booking data
                sessionStorage.removeItem('pendingBookingId');
                sessionStorage.removeItem('cancellationTimeout');

                // Optionally reset form
                setTimeout(() => {
                    window.bookingFormManager.currentStep = 1;
                    window.bookingFormManager.updateStepVisibility();
                    window.bookingFormManager.updateProgress();
                }, 2000);

                console.log('✅ Booking cancelled successfully');
            }).catch(error => {
                console.error('Failed to update booking status:', error);

                const errorAlert = document.createElement('div');
                errorAlert.className = 'alert alert-danger alert-dismissible fade show';
                errorAlert.innerHTML = `
                    <strong>Error!</strong> Failed to cancel booking. Please try again or contact support.
                    <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                `;
                document.body.prepend(errorAlert);
            });
    }
    // Handle payment verification with session ID (alternative flow)
    else if (sessionId && bookingId && window.bookingFormManager && !paymentStatus) {
        console.log('🔍 Session ID detected - verifying payment with backend...');

        // Use the existing handlePaymentSuccess method
        window.bookingFormManager.handlePaymentSuccess(bookingId, sessionId)
            .then((success) => {
                if (success) {
                    // Reset form for new booking
                    window.bookingFormManager.currentStep = 1;
                    window.bookingFormManager.updateStepVisibility();
                    window.bookingFormManager.updateProgress();

                    // Clear form data
                    window.bookingFormManager.formData = {
                        serviceCategory: '',
                        frequency: 'onetime',
                        complexity: 'moderate',
                        serviceDate: '',
                        timeSlot: '9am',
                        addressId: '',
                        notes: '',
                        isFirstTimeCustomer: true
                    };
                }
            })
            .catch(error => {
                console.error('Payment verification failed:', error);
            });
    }
    // Check for pending bookings on page load
    else {
        const pendingBookingId = sessionStorage.getItem('pendingBookingId');
        if (pendingBookingId && !sessionId && !paymentStatus && !cancelled) {
            console.log('⚠️ Found pending booking:', pendingBookingId);

            const pendingAlert = document.createElement('div');
            pendingAlert.className = 'alert alert-info alert-dismissible fade show';
            pendingAlert.innerHTML = `
                <strong>Pending Booking</strong> You have a pending booking (ID: ${pendingBookingId}) waiting for payment.
                <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
            `;
            document.body.prepend(pendingAlert);
        }
    }
});





console.log('✅ CleanSync Booking Form - Backend Integration Complete');
console.log('📝 APIs: Booking (6001), Payment (7001)');
console.log('🔐 JWT Auth Required for all API calls');
console.log('💳 Stripe Checkout Integration Active');
console.log('💰 Cost Calculator Module Integrated');

// ===================================
// 🔄 Auto-save Form Progress
// ===================================
class FormProgressSaver {
    constructor() {
        this.STORAGE_KEY = 'cleansync_booking_progress';
        this.autoSaveInterval = null;
    }

    startAutoSave() {
        // Save form progress every 30 seconds
        this.autoSaveInterval = setInterval(() => {
            this.saveProgress();
        }, 30000);
    }

    stopAutoSave() {
        if (this.autoSaveInterval) {
            clearInterval(this.autoSaveInterval);
            this.autoSaveInterval = null;
        }
    }

    saveProgress() {
        if (window.bookingFormManager) {
            const progress = {
                currentStep: window.bookingFormManager.currentStep,
                formData: window.bookingFormManager.formData,
                timestamp: new Date().toISOString()
            };

            try {
                localStorage.setItem(this.STORAGE_KEY, JSON.stringify(progress));
                console.log('📾 Form progress saved');
            } catch (error) {
                console.error('Failed to save form progress:', error);
            }
        }
    }

    loadProgress() {
        try {
            const saved = localStorage.getItem(this.STORAGE_KEY);
            if (saved) {
                const progress = JSON.parse(saved);
                const savedTime = new Date(progress.timestamp);
                const now = new Date();
                const hoursDiff = (now - savedTime) / (1000 * 60 * 60);

                // Only restore if saved within last 24 hours
                if (hoursDiff < 24) {
                    return progress;
                }
            }
        } catch (error) {
            console.error('Failed to load form progress:', error);
        }
        return null;
    }

    clearProgress() {
        try {
            localStorage.removeItem(this.STORAGE_KEY);
            console.log('📾 Form progress cleared');
        } catch (error) {
            console.error('Failed to clear form progress:', error);
        }
    }
}

 Initialize progress saver
const progressSaver = new FormProgressSaver();

 Check for saved progress on load
document.addEventListener('DOMContentLoaded', function () {
    const savedProgress = progressSaver.loadProgress();
    if (savedProgress && window.bookingFormManager) {
        const confirmRestore = confirm('We found your previous booking progress. Would you like to continue where you left off?');
        if (confirmRestore) {
            window.bookingFormManager.formData = savedProgress.formData;
            window.bookingFormManager.currentStep = savedProgress.currentStep;
            window.bookingFormManager.updateStepVisibility();
            window.bookingFormManager.updateProgress();
            window.bookingFormManager.calculatePricing();
            console.log('✅ Previous progress restored');
        } else {
            progressSaver.clearProgress();
        }
    }

    // Start auto-save
    progressSaver.startAutoSave();
});

 Clear progress on successful booking
window.addEventListener('beforeunload', function () {
    progressSaver.saveProgress();
});

// ===================================
// 🎯 Final Initialization Complete
// ===================================
console.log('🚀 CleanSync Booking System Fully Initialized');
console.log('📋 Features: Multi-step form, Real-time pricing, Backend integration, Cost calculator, Auto-save');
console.log('🔧 Debug with: window.debugBookingForm()');