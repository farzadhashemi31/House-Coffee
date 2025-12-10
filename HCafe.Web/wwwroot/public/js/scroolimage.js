document.addEventListener("DOMContentLoaded", () => {
  const mainImage = document.getElementById("mainImage");
  const smallImages = document.querySelectorAll(".smallImage");

  let animating = false;
  let lastSrc = mainImage.getAttribute("src");

  const changeImage = (src) => {
    if (animating || src === lastSrc) return;
    animating = true;
    lastSrc = src;

    mainImage.classList.add("image-out");

    setTimeout(() => {
      mainImage.setAttribute("src", src);
      mainImage.classList.remove("image-out");
      mainImage.classList.add("image-in");

      setTimeout(() => {
        mainImage.classList.remove("image-in");
        animating = false;
      }, 700);
    }, 300);
  };

  const observer = new IntersectionObserver(
    (entries) => {
      entries.forEach((entry) => {
        if (entry.isIntersecting) {
          const src = entry.target.getAttribute("src");
          changeImage(src);
        }
      });
    },
    {
      root: document.querySelector(".product_detail"),
      threshold: 0.6,
    }
  );

  smallImages.forEach((img) => observer.observe(img));
});
