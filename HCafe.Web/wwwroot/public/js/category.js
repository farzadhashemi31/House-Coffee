const categories = document.querySelectorAll(".category")

categories.forEach(e=>{
    e.addEventListener("click" , function(){

        categories.forEach(el=>{el.classList.remove("category_underline")})

        e.classList.add("category_underline")
    })
})