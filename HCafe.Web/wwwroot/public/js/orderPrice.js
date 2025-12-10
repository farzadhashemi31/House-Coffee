
function calculateTotal() {
    let total = 0;

    document.querySelectorAll('.orderBoxSection').forEach(section => {
        const priceText = section.querySelector('.productPrice').textContent;
        const price = parseInt(priceText.replace(/[^0-9]/g, ''));
        total += price;
    });

    document.querySelector('.totalPrice').textContent = total + " T";
}

document.querySelectorAll('.orderBoxSection').forEach(section => {

    const priceElement = section.querySelector('.productPrice');
    const qtyInput = section.querySelector('.qtyInput');
    const btnPlus = section.querySelector('.increaseBtn');
    const btnMinus = section.querySelector('.decreaseBtn');

    const unitPrice = parseInt(priceElement.textContent.replace(/[^0-9]/g, ''));

    function updatePrice() {
        const qty = parseInt(qtyInput.value);
        priceElement.textContent = (unitPrice * qty) + " T";
        
        calculateTotal(); // ← اینجا جمع کل آپدیت میشه
    }

    btnPlus.addEventListener('click', () => {
        qtyInput.value = parseInt(qtyInput.value) + 1;
        updatePrice();
    });

    btnMinus.addEventListener('click', () => {
        if (qtyInput.value > 1) {
            qtyInput.value = parseInt(qtyInput.value) - 1;
            updatePrice();
        }
    });

    qtyInput.addEventListener('input', updatePrice);

    updatePrice();
});

// اجرای اولیه برای محاسبه کل قیمت‌ها
calculateTotal();

