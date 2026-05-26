let connection = null;
let mediaRecorder = null;
let audioStream = null;
let isRecording = false;
let sessionActive = false;
let sessionStartTime = 0;
let currentStudentTaskId = 0;
let expectedWords = [];

function openStudentTaskModal(title, text, audioUrl) {
    document.getElementById('studentTaskTitle').textContent = title;
    renderKaraokeText(text);
    expectedWords = tokenizeWords(text);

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

    document.getElementById('modalTask').style.display = 'block';
    document.getElementById('modalSuccess').style.display = 'none';
    document.getElementById('exceptionBlock').style.display = 'none';
    document.getElementById('studentErrorText').textContent = '';
    document.getElementById('recordingStatus').textContent = '';
    document.getElementById('progressFill').style.width = '0%';
    document.getElementById('studentStartBtn').textContent = 'Начать чтение';
    document.getElementById('studentStartBtn').disabled = false;
    isRecording = false;
    sessionActive = false;

    var overlay = document.getElementById('studentTaskOverlay');
    overlay.classList.add('active');
    document.body.style.overflow = 'hidden';
}

function renderKaraokeText(text) {
    var words = tokenizeWords(text);
    var container = document.getElementById('karaokeText');
    container.innerHTML = '';
    var wrapper = document.createElement('div');
    wrapper.style.cssText = 'display:flex;flex-wrap:wrap;gap:6px;padding:15px;line-height:1.8;';

    words.forEach(function(word, index) {
        var span = document.createElement('span');
        span.className = 'kw';
        span.id = 'kw-' + index;
        span.textContent = word;
        span.style.cssText = 'padding:2px 4px;border-radius:4px;transition:all 0.2s;font-size:16px;';
        wrapper.appendChild(span);
    });

    container.appendChild(wrapper);
}

function tokenizeWords(text) {
    return text.split(/[\s\n\r\t]+/).filter(function(w) { return w.length > 0; });
}

function closeStudentTaskModal() {
    stopRecording();
    if (connection) {
        if (sessionActive) {
            connection.invoke('EndSession').catch(function() {});
        }
        connection.stop().catch(function() {});
    }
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

function getWordStyle(state) {
    switch (state) {
        case 'current': return 'background-color:#fff3cd;color:#856404;font-weight:bold;';
        case 'correct': return 'background-color:#d4edda;color:#155724;';
        case 'error': return 'background-color:#f8d7da;color:#721c24;text-decoration:underline wavy red;';
        default: return '';
    }
}

function updateKaraokeDisplay(update) {
    var currentIndex = update.currentWordIndex;
    var errors = update.errors || [];

    var errorPositions = {};
    errors.forEach(function(e) {
        errorPositions[e.wordPosition] = true;
    });

    for (var i = 0; i < expectedWords.length; i++) {
        var el = document.getElementById('kw-' + i);
        if (!el) continue;

        el.style.cssText = 'padding:2px 4px;border-radius:4px;transition:all 0.2s;font-size:16px;';

        if (errorPositions[i]) {
            el.style.cssText += getWordStyle('error');
        } else if (i < currentIndex) {
            el.style.cssText += getWordStyle('correct');
        } else if (i === currentIndex) {
            el.style.cssText += getWordStyle('current');
        }
    }

    if (currentIndex < expectedWords.length) {
        var currentEl = document.getElementById('kw-' + currentIndex);
        if (currentEl) {
            currentEl.scrollIntoView({ behavior: 'smooth', block: 'center' });
        }
    }

    var progress = update.progressPercent || 0;
    document.getElementById('progressFill').style.width = Math.min(progress, 100) + '%';

    if (errors.length > 0) {
        var latestErrors = errors.slice(-3);
        var errorText = latestErrors.map(function(e) {
            return e.errorMessage || 'Ошибка в слове "' + e.expectedWord + '"';
        }).join('<br>');
        document.getElementById('studentErrorText').innerHTML = errorText;
        document.getElementById('exceptionBlock').style.display = 'block';
    }
}

function showFinalResult(result) {
    var accuracy = result.accuracy || 0;
    document.getElementById('resultAccuracy').textContent = Math.round(accuracy) + '%';

    var message = '';
    if (accuracy >= 80) {
        message = 'Поздравляем!!<br>Вы успешно справились с заданием на <span style="color:green;font-weight:bold">' + Math.round(accuracy) + '%</span>, продолжайте в том же духе';
    } else {
        message = 'Хорошая попытка!<br>Ваш результат: <span style="color:orange;font-weight:bold">' + Math.round(accuracy) + '%</span>. Попробуйте ещё раз!';
    }
    document.getElementById('resultText').innerHTML = message;

    document.getElementById('modalTask').style.display = 'none';
    document.getElementById('modalSuccess').style.display = 'flex';
}

document.getElementById('studentStartBtn').addEventListener('click', function() {
    var btn = this;
    if (!isRecording) {
        startKaraokeSession(btn);
    } else {
        stopKaraokeSession(btn);
    }
});

function startKaraokeSession(btn) {
    var studentTaskId = parseInt(document.querySelector('.task-card.active')?.getAttribute('data-studenttaskid'));
    if (!studentTaskId) {
        var activeCard = document.querySelector('.task-card');
        if (activeCard) studentTaskId = parseInt(activeCard.getAttribute('data-studenttaskid'));
    }
    if (!studentTaskId) {
        document.getElementById('recordingStatus').textContent = 'Ошибка: задание не выбрано';
        return;
    }
    currentStudentTaskId = studentTaskId;

    document.getElementById('recordingStatus').textContent = 'Подключение...';
    btn.disabled = true;

    connection = new signalR.HubConnectionBuilder()
        .withUrl('/karaoke')
        .withAutomaticReconnect()
        .build();

    connection.on('SessionStarted', function(data) {
        sessionActive = true;
        sessionStartTime = Date.now();
        document.getElementById('recordingStatus').textContent = 'Запись... Говорите';
        btn.textContent = 'Остановить';
        btn.disabled = false;
        startRecording();
    });

    connection.on('WordUpdate', function(update) {
        updateKaraokeDisplay(update);
    });

    connection.on('SessionEnded', function(result) {
        sessionActive = false;
        stopRecording();
        showFinalResult(result);
        btn.textContent = 'Начать чтение';
        document.getElementById('recordingStatus').textContent = 'Завершено';
    });

    connection.on('Error', function(message) {
        document.getElementById('recordingStatus').textContent = 'Ошибка: ' + message;
        btn.disabled = false;
        btn.textContent = 'Начать чтение';
    });

    connection.onclose(function() {
        if (sessionActive) {
            document.getElementById('recordingStatus').textContent = 'Соединение потеряно';
            sessionActive = false;
        }
        btn.disabled = false;
    });

    connection.start().then(function() {
        document.getElementById('recordingStatus').textContent = 'Запуск сессии...';
        return connection.invoke('StartSession', studentTaskId);
    }).catch(function(err) {
        document.getElementById('recordingStatus').textContent = 'Ошибка подключения: ' + err.message;
        btn.disabled = false;
    });
}

function stopKaraokeSession(btn) {
    btn.disabled = true;
    document.getElementById('recordingStatus').textContent = 'Завершение...';
    stopRecording();
    if (connection && sessionActive) {
        connection.invoke('EndSession').catch(function() {});
        sessionActive = false;
    }
    btn.textContent = 'Начать чтение';
    btn.disabled = false;
}

function startRecording() {
    if (!navigator.mediaDevices || !navigator.mediaDevices.getUserMedia) {
        document.getElementById('recordingStatus').textContent = 'Ваш браузер не поддерживает запись аудио';
        return;
    }

    var mimeType = 'audio/webm;codecs=opus';
    if (!MediaRecorder.isTypeSupported(mimeType)) {
        mimeType = 'audio/webm';
    }
    if (!MediaRecorder.isTypeSupported(mimeType)) {
        mimeType = 'audio/ogg;codecs=opus';
    }
    if (!MediaRecorder.isTypeSupported(mimeType)) {
        document.getElementById('recordingStatus').textContent = 'Ваш браузер не поддерживает аудиоформаты';
        return;
    }

    navigator.mediaDevices.getUserMedia({ audio: true })
        .then(function(stream) {
            audioStream = stream;
            mediaRecorder = new MediaRecorder(stream, { mimeType: mimeType });

            mediaRecorder.ondataavailable = function(event) {
                if (event.data.size > 0 && sessionActive && connection && connection.state === signalR.HubConnectionState.Connected) {
                    var timestamp = Date.now() - sessionStartTime;
                    event.data.arrayBuffer().then(function(buffer) {
                        var bytes = new Uint8Array(buffer);
                        connection.invoke('ReceiveAudioChunk', bytes, timestamp)
                            .catch(function() {});
                    });
                }
            };

            mediaRecorder.onstop = function() {
                if (audioStream) {
                    audioStream.getTracks().forEach(function(t) { t.stop(); });
                    audioStream = null;
                }
            };

            mediaRecorder.start(2500);
            isRecording = true;
        })
        .catch(function(err) {
            document.getElementById('recordingStatus').textContent = 'Ошибка доступа к микрофону: ' + err.message;
        });
}

function stopRecording() {
    isRecording = false;
    if (mediaRecorder && mediaRecorder.state !== 'inactive') {
        mediaRecorder.stop();
    }
    if (audioStream) {
        audioStream.getTracks().forEach(function(t) { t.stop(); });
        audioStream = null;
    }
}

document.addEventListener('DOMContentLoaded', function() {
    var overlay = document.getElementById('studentTaskOverlay');
    var taskCards = document.querySelectorAll('.task-card');
    var backBtn = document.querySelector('.back-btn');

    taskCards.forEach(function(card) {
        card.addEventListener('click', function() {
            document.querySelectorAll('.task-card').forEach(function(c) { c.classList.remove('active'); });
            this.classList.add('active');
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
