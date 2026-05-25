document.addEventListener('DOMContentLoaded', function() {
    const overlay = document.querySelector('.overlay');
    const taskCards = document.querySelectorAll('.task-card');
    const backBtn = document.querySelector('.back-btn');

    function openModal() {
        if (overlay) {
            overlay.classList.add('active');
            document.body.style.overflow = 'hidden';
        }
    }

    function closeModal() {
        if (overlay) {
            overlay.classList.remove('active');
            document.body.style.overflow = '';
        }
    }

    taskCards.forEach(card => {
        card.addEventListener('click', openModal);
    });

    if (backBtn) {
        backBtn.addEventListener('click', closeModal);
    }

    if (overlay) {
        overlay.addEventListener('click', function(event) {
            if (event.target === overlay) {
                closeModal();
            }
        });
    }

    document.addEventListener('keydown', function(event) {
        if (event.key === 'Escape' && overlay.classList.contains('active')) {
            closeModal();
        }
    });
});