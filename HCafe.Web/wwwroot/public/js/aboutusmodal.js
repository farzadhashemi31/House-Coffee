document.addEventListener("DOMContentLoaded", () => {
    const openBtn = document.getElementById("openAboutUsModalBtn");
    const modal = document.getElementById("aboutUsModal");
    const box = document.getElementById("aboutUsBox");
    const closeModal = document.getElementById("closeAboutUsModal");

    
    box.classList.add("translate-y-full");

    
    openBtn.addEventListener("click", () => {
        modal.classList.remove("hidden");


        requestAnimationFrame(() => {
            box.classList.remove("translate-y-full");
        });
    });

    
    modal.addEventListener("click", (e) => {
        if (e.target === modal) {                  
            box.classList.add("translate-y-full"); 
            setTimeout(() => modal.classList.add("hidden"), 500); 
        }
    });

    
    closeModal.addEventListener("click", (e) => {
        e.stopPropagation(); 
        box.classList.add("translate-y-full");     
        setTimeout(() => modal.classList.add("hidden"), 500); 
    });
});
