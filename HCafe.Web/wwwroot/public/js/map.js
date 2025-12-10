   var map = L.map('map').setView([32.3296327, 50.8640975], 17);

    // لایه Dark Mode
    L.tileLayer('https://{s}.basemaps.cartocdn.com/dark_all/{z}/{x}/{y}{r}.png', {
        attribution: '&copy; OpenStreetMap contributors & CARTO',
        subdomains: 'abcd',
        maxZoom: 19
    }).addTo(map);

    // آیکون سفارشی قهوه
    var coffeeIcon = L.icon({
        iconUrl: '/public/img/locationIcon/b7a571f55672aad225973c37575415d0.png', // مسیر آیکون خودت
        iconSize: [40, 40],
        iconAnchor: [20, 40],
        popupAnchor: [0, -40]
    });

    // مارکر با popup شیک
    L.marker([32.3296327, 50.8640975], {icon: coffeeIcon})
        .addTo(map)
        .bindPopup(`
            <div style="color:black; font-weight:bold; text-align:center;">
                خانه قهوه <br>
                
            </div>
        `)
        .openPopup();