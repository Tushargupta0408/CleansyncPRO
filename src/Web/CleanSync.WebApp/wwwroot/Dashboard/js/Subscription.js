// subscription.js

let selectedPlan = null;

document.addEventListener("DOMContentLoaded", function () {
    // When user clicks a plan
    document.querySelectorAll(".choose-plan-btn").forEach(button => {
        button.addEventListener("click", function (e) {
            e.preventDefault();

            const serviceName = this.getAttribute("data-name");
            const amount = parseFloat(this.getAttribute("data-amount"));

            if (!serviceName || isNaN(amount)) {
                alert("Invalid plan selected.");
                return;
            }

            // Save selected plan globally
            selectedPlan = { serviceName, amount };

            // Highlight selected plan
            document.querySelectorAll(".choose-plan-btn").forEach(btn => btn.classList.remove("btn-selected"));
            this.classList.add("btn-selected");
        });
    });

    // When user clicks Subscribe now
    const subscribeBtn = document.getElementById("subscribe-now-btn");
    const spinner = document.getElementById("subscribe-spinner");

    subscribeBtn.addEventListener("click", function (e) {
        e.preventDefault();

        if (!selectedPlan) {
            alert("Please select a plan first.");
            return;
        }

        // Show spinner
        spinner.style.display = "inline-block";

        fetch("https://localhost:7001/api/payments/create-checkout-session", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            credentials: "include", // ✅ send cookies automatically
            body: JSON.stringify(selectedPlan)
        })
            .then(response => {
                if (!response.ok) throw new Error("Failed to create session.");
                return response.json();
            })
            .then(data => {
                if (data && data.url) {
                    window.location.href = data.url; // redirect to Stripe
                } else {
                    alert("No redirect URL returned.");
                    spinner.style.display = "none"; // hide spinner
                }
            })
            .catch(error => {
                console.error("Error:", error);
                alert("Something went wrong. Check console for details.");
                spinner.style.display = "none"; // hide spinner
            });
    });
});
