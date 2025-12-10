const items = document.querySelectorAll(".category");

items.forEach(item => {
    item.addEventListener("click", () => {
        const catName = item.getAttribute('data-cat');
        const firstProduct = document.querySelector(`.product_segmant[data-cat='${catName}']`);

        if (!firstProduct) return;

        const header = document.querySelector('.top_header');
        const headerHeight = header ? header.offsetHeight : 60;
        const elementPosition = firstProduct.getBoundingClientRect().top + window.scrollY;

        window.scrollTo({
            top: elementPosition - headerHeight - 30, 
            behavior: "smooth"
        });
    });
});
