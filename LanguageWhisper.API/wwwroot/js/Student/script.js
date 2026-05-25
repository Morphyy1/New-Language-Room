function openStudentTaskModal(title, text, audioUrl) {
    document.getElementById('studentTaskTitle').textContent = title;
    document.getElementById('studentTaskText').textContent = text;

    var audioPlayer = document.getElementById('studentAudioPlayer');
    var audioEl = document.getElementById('studentAudioElement');
    if (audioUrl) {
        audioEl.src = audioUrl;
        audioPlayer.style.display = '';
        document.getElementById('studentAudioFileName').textContent = audioUrl.split('/').pop() || 'Правильное прочтение.mp3';
    } else {
        audioPlayer.style.display = 'none';
        audioEl.src = '';
    }

    var overlay = document.getElementById('studentTaskOverlay');
    overlay.classList.add('active');
    document.body.style.overflow = 'hidden';
}

function closeStudentTaskModal() {
    var overlay = document.getElementById('studentTaskOverlay');
    overlay.classList.remove('active');
    document.body.style.overflow = '';
}

function playStudentAudio() {
    var audioEl = document.getElementById('studentAudioElement');
    var btn = document.getElementById('studentAudioPlayBtn');

    if (!audioEl.src) return;

    if (audioEl.paused) {
        audioEl.play();
        btn.textContent = '⏸';
    } else {
        audioEl.pause();
        btn.textContent = '▶';
    }

    audioEl.onended = function() {
        btn.textContent = '▶';
    };
}

document.addEventListener('DOMContentLoaded', function() {
    var overlay = document.getElementById('studentTaskOverlay');
    var taskCards = document.querySelectorAll('.task-card');
    var backBtn = document.querySelector('.back-btn');

    taskCards.forEach(function(card) {
        card.addEventListener('click', function() {
            var title = this.getAttribute('data-title') || 'Без названия';
            var text = this.getAttribute('data-text') || '';
            var audio = this.getAttribute('data-audio') || '';
            openStudentTaskModal(title, text, audio || null);
        });
    });

    if (backBtn) {
        backBtn.addEventListener('click', closeStudentTaskModal);
    }

    if (overlay) {
        overlay.addEventListener('click', function(event) {
            if (event.target === overlay) {
                closeStudentTaskModal();
            }
        });
    }

    document.addEventListener('keydown', function(event) {
        if (event.key === 'Escape' && overlay.classList.contains('active')) {
            closeStudentTaskModal();
        }
    });
});
