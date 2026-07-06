// Smooth Scroll
const navLinks = document.querySelectorAll("nav ul a");

navLinks.forEach(function (link) {

    link.addEventListener("click", function (e) {

        const href = link.getAttribute("href");

        if (href.startsWith("#")) {

            e.preventDefault();

            document.querySelector(href).scrollIntoView({
                behavior: "smooth"
            });

        }

    });

});

// Analyse Resume Button

const heroBtn = document.querySelector(".hero-btn");

if (heroBtn) {

    heroBtn.addEventListener("click", function () {

        window.location.href = "/Resume/Create";

    });

}

