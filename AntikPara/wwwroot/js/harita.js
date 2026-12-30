document.addEventListener("DOMContentLoaded", function () {

    if (typeof L === "undefined") {
        console.error("Leaflet yüklenemedi!");
        return;
    }

    const map = L.map("historyMap").setView([39, 55], 4);

    L.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", {
        attribution: "&copy; OpenStreetMap"
    }).addTo(map);
    let sinirKatmani = null;

    const stateSelect = document.getElementById("stateSelect");
    const mapInfo = document.getElementById("mapInfo");

    // Dönem filtresini başlangıçta gizle
    

    function haritaYukle(dosyaYolu, aciklama) {
        if (sinirKatmani) {
            map.removeLayer(sinirKatmani);
        }

        fetch(dosyaYolu)
            .then(response => {
                if (!response.ok) {
                    throw new Error("Harita dosyası bulunamadı: " + dosyaYolu);
                }
                return response.json();
            })
            .then(data => {
                sinirKatmani = L.geoJSON(data, {
                    style: {
                        color: "#d4af37",
                        weight: 3,
                        opacity: 1,
                        fillColor: "#d4af37",
                        fillOpacity: 0.25
                    }
                }).addTo(map);

                if (sinirKatmani.getBounds().isValid()) {
                    map.fitBounds(sinirKatmani.getBounds());
                }

                mapInfo.textContent = aciklama;
            })
            .catch(error => {
                console.error(error);
                mapInfo.textContent = "Harita yüklenemedi.";
            });
    }
      
    // Devlet seçimi
    stateSelect.addEventListener("change", function () {
        const devlet = this.value;
        

        if (sinirKatmani) {
            map.removeLayer(sinirKatmani);
            sinirKatmani = null;
        }

        if (!devlet) {
            mapInfo.textContent = "Lütfen bir devlet seçin.";
            return;
        }

        const haritalar = {
            "buyuk-selcuklu": {
                dosya: "/maps/buyuk-selcuklu/en-genis-siniri.geojson",
                ad: "Büyük Selçuklu Devleti'nin yaklaşık olarak en geniş sınırlar"
            },
            "anadolu-selcuklu": {
                dosya: "/maps/anadolu-selcuklu/en-genis-siniri.geojson",
                ad: "Anadolu Selçuklu Devleti'nin yaklaşık olarak en geniş sınırlar"
            },
            "osmanli": {
                dosya: "/maps/osmanli/en-genis-siniri.geojson",
                ad: "Osmanlı İmparatorluğu'nun yaklaşık olarak en geniş sınırlar"
            }
        };

        const secim = haritalar[devlet];

        if (secim) {
            haritaYukle(secim.dosya, secim.ad);
        }
    });

});