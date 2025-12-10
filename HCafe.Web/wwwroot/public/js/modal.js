document.addEventListener("DOMContentLoaded", () => {
    const openBtn = document.getElementById("openOrderModalBtn");
    const modal = document.getElementById("orderModal");
    const box = document.getElementById("orderBox");
    const closeModal = document.getElementById("closeOrderModal");

    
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
