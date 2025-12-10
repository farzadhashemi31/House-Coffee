// orderCart.js - نسخه نهایی (هر بار اضافه کردن = یک ردیف جدید با تعداد ۱)
let cart = JSON.parse(localStorage.getItem("hcafe_cart") || "[]");

window.addToCart = function (originalId, name, price, image) {
    price = parseInt(price.toString().replace(/,/g, ""), 10);

    // ایجاد یک آی‌دی یکتا برای هر ردیف (حتی اگر محصول تکراری باشه)
    const uniqueId = originalId + "_" + Date.now() + Math.floor(Math.random() * 1000);

    cart.push({
        uniqueId: uniqueId,        // آی‌دی یکتا برای این ردیف
        originalId: originalId,    // آی‌دی اصلی محصول (برای ارسال به سرور بعداً)
        name: name,
        price: price,
        image: image || "~/public/img/default.jpg",
        quantity: 1
    });

    localStorage.setItem("hcafe_cart", JSON.stringify(cart));
    openCart();
    showCheckMark();
};

function showCheckMark() {
    const btn = event?.target?.closest(".addToList_btn");
    if (!btn) return;
    const text = btn.querySelector(".btnText");
    const check = btn.querySelector(".checkIcon");
    if (text && check) {
        text.classList.add("hidden");
        check.classList.remove("hidden");
        setTimeout(() => {
            text.classList.remove("hidden");
            check.classList.add("hidden");
        }, 1000);
    }
}

window.openCart = function () {
    renderCart();
    const modal = document.getElementById("orderModal");
    const box = document.getElementById("orderBox");
    if (modal && box) {
        modal.classList.remove("hidden");
        setTimeout(() => box.classList.remove("translate-y-full"), 10);
    }
};

function renderCart() {
    const orderBox = document.getElementById("orderBox");
    const totalEl = document.querySelector(".totalPrice");
    const suggest = document.querySelector(".orderSugest");

    if (!orderBox || !suggest || !totalEl) return;

    // حذف فقط ردیف‌های پویا
    document.querySelectorAll(".orderBoxSection.dynamic").forEach(el => el.remove());

    if (cart.length === 0) {
        suggest.style.display = "block";
        totalEl.textContent = "0 T";
        return;
    }

    suggest.style.display = "none";
    let total = 0;

    cart.forEach(item => {
        total += item.price * item.quantity;

        const section = document.createElement("section");
        section.className = "orderBoxSection dynamic";

        section.innerHTML = `
      <div class="w-[35%] h-[100px]">
        <img class="w-full h-full object-cover rounded-2xl" src="${item.image}" alt="${item.name}">
      </div>
      <div dir="rtl" class="order_imageWraper">
        <div class="order_image">
          <img class="w-[22px] h-[22px] cursor-pointer" 
               onclick="removeItem('${item.uniqueId}')" 
               src="/public/img/order/trash.svg" alt="حذف">
        </div>
        <div class="productName">${item.name}</div>
        <div class="productCount">
          <div dir="ltr" class="productPrice">${item.price.toString()} T</div>
          <div class="count flex gap-1 items-center">
            <button class="decreaseBtn" onclick="changeQty('${item.uniqueId}', -1)"> - </button>
            <input type="number" value="${item.quantity}" min="1" class="qtyInput w-16 text-center bg-transparent text-white border-b border-white/30" readonly>
            <button class="increaseBtn" onclick="changeQty('${item.uniqueId}', 1)"> + </button>
          </div>
        </div>
      </div>
    `;

        // اضافه کردن قبل از پیام "میتونی سفارشارو..."
        orderBox.insertBefore(section, suggest);
    });

    totalEl.textContent = total.toString() + " T";
}

// کم و زیاد کردن تعداد یک ردیف خاص
window.changeQty = function (uniqueId, delta) {
    const item = cart.find(x => x.uniqueId === uniqueId);
    if (item) {
        item.quantity += delta;
        if (item.quantity <= 0) {
            removeItem(uniqueId);
        } else {
            localStorage.setItem("hcafe_cart", JSON.stringify(cart));
            renderCart();
        }
    }
};

// حذف یک ردیف خاص
window.removeItem = function (uniqueId) {
    cart = cart.filter(x => x.uniqueId !== uniqueId);
    localStorage.setItem("hcafe_cart", JSON.stringify(cart));
    renderCart();
};


// وقتی صفحه لود شد
document.addEventListener("DOMContentLoaded", renderCart);