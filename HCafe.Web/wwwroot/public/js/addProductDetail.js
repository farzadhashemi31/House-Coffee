const buttons = document.querySelectorAll('.addToList_btn');

buttons.forEach(btn => {
    const text = btn.querySelector('.btnText');
    const check = btn.querySelector('.checkIcon');

    btn.addEventListener('click', () => {

        // اجرای انیمیشن tap
        btn.classList.remove('animate-tap'); 
        void btn.offsetWidth; // ریست انیمیشن
        btn.classList.add('animate-tap');

        // تغییرات UI
        text.textContent = 'اضافه شد!';
        check.classList.remove('hidden');
        btn.classList.add('bg-green-500', 'text-white');

        setTimeout(() => {
            text.textContent = 'افزودن به لیست سفارش';
            check.classList.add('hidden');
            btn.classList.remove('bg-green-500', 'text-white');
        }, 1500);
    });
});
