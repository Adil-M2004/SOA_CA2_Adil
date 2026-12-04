const filters = document.querySelector("#filters");
const make = document.querySelector("#make");
const maxPrice = document.querySelector("#maxPrice");
const status = document.querySelector("#status");
const listings = document.querySelector("#listings");
const submitButton = filters.querySelector("button");

const euro = new Intl.NumberFormat("en-IE", {
    style: "currency",
    currency: "EUR",
    maximumFractionDigits: 0
});
const number = new Intl.NumberFormat("en-IE");

async function getJson(url) {
    const response = await fetch(url);
    if (!response.ok) {
        throw new Error(`The API returned ${response.status}.`);
    }
    return response.json();
}

function listingCard(car) {
    const card = document.createElement("article");
    card.className = "card";

    const title = document.createElement("h2");
    title.textContent = car.title;

    const model = document.createElement("p");
    model.textContent = `${car.makeName} ${car.carModelName}`;

    const details = document.createElement("p");
    details.textContent = `${car.year} · ${number.format(car.mileageKm)} km`;

    const price = document.createElement("p");
    price.className = "price";
    price.textContent = euro.format(car.priceEuro);

    card.append(title, model, details, price);
    return card;
}

async function loadListings() {
    const query = new URLSearchParams();
    if (make.value) query.set("makeId", make.value);
    if (maxPrice.value !== "") query.set("maxPriceEuro", maxPrice.value);

    submitButton.disabled = true;
    status.textContent = "Loading listings…";
    listings.replaceChildren();

    try {
        const cars = await getJson(`/api/listings?${query}`);
        listings.replaceChildren(...cars.map(listingCard));
        status.textContent = cars.length === 0
            ? "No listings match these filters."
            : `${cars.length} ${cars.length === 1 ? "listing" : "listings"} found.`;
    } catch (error) {
        status.textContent = `Could not load listings. ${error.message}`;
    } finally {
        submitButton.disabled = false;
    }
}

filters.addEventListener("submit", event => {
    event.preventDefault();
    loadListings();
});

async function loadMakes() {
    try {
        const makes = await getJson("/api/makes");
        for (const item of makes) {
            make.add(new Option(item.name, item.id));
        }
    } catch {
        make.disabled = true;
        make.options[0].textContent = "Makes unavailable";
    }
}

loadMakes();
loadListings();