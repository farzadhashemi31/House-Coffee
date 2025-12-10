const statusBtns = document.querySelectorAll(".status_btn");

statusBtns.forEach(btn => {
  btn.addEventListener("click", () => {

      statusBtns.forEach(el => el.classList.remove("active"));
   
    btn.classList.add("active");
  });
});
