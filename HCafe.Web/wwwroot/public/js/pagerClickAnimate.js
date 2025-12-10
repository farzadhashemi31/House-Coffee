const pagerBtn = document.querySelector('.pagerBtn');

pagerBtn.addEventListener('click', () => {

    pagerBtn.classList.remove('animate-pager-tap');
    void pagerBtn.offsetWidth; // ریست انیمیشن
    pagerBtn.classList.add('animate-pager-tap');

});
