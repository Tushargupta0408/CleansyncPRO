
    function setupDropdown(countryId, stateId, cityId) {
        const countrySel = document.getElementById(countryId);
    const stateSel = document.getElementById(stateId);
    const citySel = document.getElementById(cityId);

    async function fetchCountries() {
            const res = await fetch('https://countriesnow.space/api/v0.1/countries/');
    const json = await res.json();
            json.data.forEach(ct => {
                const opt = document.createElement('option');
    opt.value = ct.country;
    opt.textContent = ct.country;
    countrySel.appendChild(opt);
            });
        }

    async function fetchStates(countryName) {
        stateSel.innerHTML = '<option value="">--Select State--</option>';
    citySel.innerHTML = '<option value="">--Select City--</option>';
    citySel.disabled = true;

    const res = await fetch('https://countriesnow.space/api/v0.1/countries/states', {
        method: 'POST',
    headers: {'Content-Type': 'application/json' },
    body: JSON.stringify({country: countryName })
            });
    const json = await res.json();
    if (json.data && json.data.states) {
        json.data.states.forEach(s => {
            const opt = document.createElement('option');
            opt.value = s.name;
            opt.textContent = s.name;
            stateSel.appendChild(opt);
        });
    stateSel.disabled = false;
            } else {
        stateSel.disabled = true;
            }
        }

    async function fetchCities(countryName, stateName) {
        citySel.innerHTML = '<option value="">--Select City--</option>';
    const res = await fetch('https://countriesnow.space/api/v0.1/countries/state/cities', {
        method: 'POST',
    headers: {'Content-Type': 'application/json' },
    body: JSON.stringify({country: countryName, state: stateName })
            });
    const json = await res.json();
    if (json.data) {
        json.data.forEach(city => {
            const opt = document.createElement('option');
            opt.value = city;
            opt.textContent = city;
            citySel.appendChild(opt);
        });
    citySel.disabled = false;
            } else {
        citySel.disabled = true;
            }
        }

        countrySel.addEventListener('change', e => {
            const country = e.target.value;
    if (country) fetchStates(country);
    else {
        stateSel.disabled = true;
    citySel.disabled = true;
            }
        });

        stateSel.addEventListener('change', e => {
            const state = e.target.value;
    const country = countrySel.value;
    if (state) fetchCities(country, state);
    else citySel.disabled = true;
        });

    fetchCountries();
    }

    window.addEventListener('DOMContentLoaded', () => {
        setupDropdown('countrySelect', 'stateSelect', 'citySelect'); // For customer form
    setupDropdown('countrySelectWorker', 'stateSelectWorker', 'citySelectWorker'); // For worker form
    });

