let connection = null;
let sessionActive = false;
let currentWordIndex = 0;
let expectedWords = [];
let correctCount = 0;
let totalErrors = [];
let recognition = null;
let isPaused = false;
let currentStudentTaskId = 0;
let sessionStartTime = 0;
let matchedInCurrentUtterance = 0;

function detectLanguage(text) {
    return /[а-яА-ЯёЁ]/.test(text) ? 'ru-RU' : 'en-US';
}

function levenshteinDistance(a, b) {
    var an = a.length, bn = b.length;
    if (an === 0) return bn;
    if (bn === 0) return an;
    var matrix = [];
    for (var i = 0; i <= bn; i++) matrix[i] = [i];
    for (var j = 0; j <= an; j++) matrix[0][j] = j;
    for (var i = 1; i <= bn; i++) {
        for (var j = 1; j <= an; j++) {
            var cost = a[j - 1] === b[i - 1] ? 0 : 1;
            matrix[i][j] = Math.min(
                matrix[i - 1][j] + 1,
                matrix[i][j - 1] + 1,
                matrix[i - 1][j - 1] + cost
            );
        }
    }
    return matrix[bn][an];
}

function isWordMatch(spoken, expected) {
    var s = spoken.toLowerCase().replace(/[^a-zа-яё0-9]/gi, '');
    var e = expected.toLowerCase().replace(/[^a-zа-яё0-9]/gi, '');
    if (s === e) return true;
    var maxDist = Math.max(1, Math.floor(e.length * 0.3));
    return levenshteinDistance(s, e) <= maxDist;
}

function getWordStyle(state) {
    switch (state) {
        case 'current': return 'background-color:#fff3cd;color:#856404;font-weight:bold;transform:scale(1.1);';
        case 'correct': return 'background-color:#d4edda;color:#155724;';
        case 'error': return 'background-color:#f8d7da;color:#721c24;text-decoration:underline wavy red;';
        default: return '';
    }
}

function markWord(index, state) {
    var el = document.getElementById('kw-' + index);
    if (!el) return;
    el.style.cssText = 'padding:2px 4px;border-radius:4px;transition:all 0.2s;font-size:16px;' + getWordStyle(state);
}

function updateProgress() {
    var pct = expectedWords.length > 0 ? (correctCount / expectedWords.length) * 100 : 0;
    document.getElementById('progressFill').style.width = Math.min(pct, 100) + '%';
}

function scrollToWord(index) {
    var el = document.getElementById('kw-' + index);
    if (el) el.scrollIntoView({ behavior: 'smooth', block: 'center' });
}

function openStudentTaskModal(title, text, audioUrl) {
    document.getElementById('studentTaskTitle').textContent = title;
    renderKaraokeText(text);
    expectedWords = tokenizeWords(text);
    currentWordIndex = 0;
    correctCount = 0;
    totalErrors = [];
    isPaused = false;
    if (recognition) { try { recognition.abort(); } catch(e) {} recognition = null; }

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
    sessionActive = false;

    document.getElementById('studentTaskOverlay').classList.add('active');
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
    stopWordRecognition();
    if (recognition) { try { recognition.abort(); } catch(e) {} recognition = null; }
    if (connection) {
        if (sessionActive) {
            connection.invoke('EndSession', correctCount, expectedWords.length, JSON.stringify(totalErrors), '').catch(function() {});
        }
        connection.stop().catch(function() {});
    }
    sessionActive = false;
    document.getElementById('studentTaskOverlay').classList.remove('active');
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
    audioEl.onended = function() { btn.textContent = '▶'; };
}

function startWordRecognition() {
    var SpeechRecognition = window.SpeechRecognition || window.webkitSpeechRecognition;
    if (!SpeechRecognition) return;

    matchedInCurrentUtterance = 0;

    if (!recognition) {
        recognition = new SpeechRecognition();
        recognition.continuous = false;
        recognition.interimResults = true;
        recognition.lang = detectLanguage(expectedWords.join(' '));

        recognition.onresult = function(event) {
            if (isPaused || !sessionActive) return;

            var bestTranscript = '';
            var gotFinal = false;

            for (var i = event.resultIndex; i < event.results.length; i++) {
                var text = event.results[i][0].transcript;
                if (event.results[i].isFinal) {
                    bestTranscript = text;
                    gotFinal = true;
                    break;
                }
                if (text.length > bestTranscript.length) {
                    bestTranscript = text;
                }
            }

            if (bestTranscript) processResult(bestTranscript.trim().toLowerCase(), gotFinal);
        };

        recognition.onerror = function(event) {
            if ((event.error === 'no-speech' || event.error === 'aborted') && sessionActive && !isPaused && currentWordIndex < expectedWords.length) {
                try { recognition.start(); } catch(e) {}
            }
        };

        recognition.onend = function() {
            matchedInCurrentUtterance = 0;
            if (sessionActive && !isPaused && currentWordIndex < expectedWords.length) {
                try { recognition.start(); } catch(e) {}
            }
        };
    }

    try { recognition.start(); } catch(e) {}
}

function stopWordRecognition() {
    if (recognition) {
        try { recognition.stop(); } catch(e) {}
        try { recognition.abort(); } catch(e) {}
    }
}

function processResult(transcript, isFinal) {
    if (currentWordIndex >= expectedWords.length) return;

    var spoken = transcript.replace(/[\.\?!,;:]/g, '').trim();
    if (!spoken) return;

    var spokenWords = spoken.split(/\s+/).filter(function(w) { return w.length > 0; });
    if (spokenWords.length <= matchedInCurrentUtterance) return;

    var matchedAny = false;

    for (var i = matchedInCurrentUtterance; i < spokenWords.length && currentWordIndex < expectedWords.length; i++) {
        var expected = expectedWords[currentWordIndex].toLowerCase();
        var spokenWord = spokenWords[i].toLowerCase();
        if (!spokenWord) continue;

        if (isWordMatch(spokenWord, expected)) {
            markWord(currentWordIndex, 'correct');
            correctCount++;
            currentWordIndex++;
            matchedInCurrentUtterance = i + 1;
            matchedAny = true;
            updateProgress();
            document.getElementById('exceptionBlock').style.display = 'none';
        } else if (isFinal) {
            handleWordError(spokenWord, expected);
            return;
        } else {
            break;
        }
    }

    if (!matchedAny) return;

    if (currentWordIndex >= expectedWords.length) {
        finishReading();
    } else {
        markWord(currentWordIndex, 'current');
        scrollToWord(currentWordIndex);
    }
}

function handleWordError(spokenWord, expectedWord) {
    markWord(currentWordIndex, 'error');
    totalErrors.push({
        WordPosition: currentWordIndex,
        ExpectedWord: expectedWords[currentWordIndex],
        RecognizedWord: spokenWord || null,
        StartTime: 0,
        EndTime: 0,
        ErrorMessage: 'Ошибка произношения'
    });
    isPaused = true;
    stopWordRecognition();
    if (recognition) { try { recognition.abort(); } catch(e) {} recognition = null; }

    document.getElementById('studentErrorText').textContent = 'Ошибка в слове "' + expectedWords[currentWordIndex] + '". Распознано как: "' + spokenWord + '". Попробуйте снова.';
    document.getElementById('exceptionBlock').style.display = 'block';
    document.getElementById('recordingStatus').textContent = 'Повторите слово...';

    setTimeout(function() {
        if (!sessionActive) return;
        isPaused = false;
        markWord(currentWordIndex, 'current');
        scrollToWord(currentWordIndex);
        document.getElementById('recordingStatus').textContent = 'Говорите...';
        recognition = null;
        startWordRecognition();
    }, 1000);
}

function finishReading() {
    sessionActive = false;
    stopWordRecognition();
    if (recognition) { try { recognition.abort(); } catch(e) {} recognition = null; }
    document.getElementById('recordingStatus').textContent = 'Чтение завершено!';
    document.getElementById('studentStartBtn').textContent = 'Начать чтение';
    document.getElementById('studentStartBtn').disabled = false;

    if (connection && connection.state === signalR.HubConnectionState.Connected) {
        connection.invoke('EndSession', correctCount, expectedWords.length, JSON.stringify(totalErrors), correctCount + '/' + expectedWords.length).catch(function() {});
    }
}

document.getElementById('studentStartBtn').addEventListener('click', function() {
    var btn = this;
    if (!sessionActive) {
        startKaraokeSession(btn);
    } else {
        stopKaraokeSession(btn);
    }
});

function startKaraokeSession(btn) {
    var SpeechRecognition = window.SpeechRecognition || window.webkitSpeechRecognition;
    if (!SpeechRecognition) {
        document.getElementById('recordingStatus').textContent = 'Ошибка: браузер не поддерживает голосовой ввод. Используйте Google Chrome.';
        btn.disabled = false;
        return;
    }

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
    currentWordIndex = 0;
    correctCount = 0;
    totalErrors = [];
    isPaused = false;

    document.getElementById('recordingStatus').textContent = 'Подключение...';
    btn.disabled = true;

    connection = new signalR.HubConnectionBuilder()
        .withUrl('/karaoke')
        .withAutomaticReconnect()
        .build();

    connection.on('SessionStarted', function(data) {
        sessionActive = true;
        sessionStartTime = Date.now();
        document.getElementById('recordingStatus').textContent = 'Говорите...';
        btn.textContent = 'Остановить';
        btn.disabled = false;

        currentWordIndex = 0;
        correctCount = 0;
        totalErrors = [];
        isPaused = false;

        if (recognition) { try { recognition.abort(); } catch(e) {} recognition = null; }

        markWord(0, 'current');
        scrollToWord(0);
        updateProgress();
        startWordRecognition();
    });

    connection.on('SessionEnded', function(result) {
        sessionActive = false;
        stopWordRecognition();
        if (recognition) { try { recognition.abort(); } catch(e) {} recognition = null; }
        showFinalResult(result);
        btn.textContent = 'Начать чтение';
        document.getElementById('recordingStatus').textContent = 'Завершено';
    });

    connection.on('Error', function(message) {
        document.getElementById('recordingStatus').textContent = 'Ошибка: ' + message;
        btn.disabled = false;
        btn.textContent = 'Начать чтение';
        sessionActive = false;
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
    stopWordRecognition();
    if (recognition) { try { recognition.abort(); } catch(e) {} recognition = null; }
    if (connection && sessionActive) {
        connection.invoke('EndSession', correctCount, expectedWords.length, JSON.stringify(totalErrors), '').catch(function() {});
        sessionActive = false;
    }
    btn.textContent = 'Начать чтение';
    btn.disabled = false;
}

function showFinalResult(result) {
    var accuracy = result.accuracy || 0;
    document.getElementById('resultAccuracy').textContent = Math.round(accuracy) + '%';
    var message = accuracy >= 80
        ? 'Поздравляем!!<br>Вы успешно справились с заданием на <span style="color:green;font-weight:bold">' + Math.round(accuracy) + '%</span>, продолжайте в том же духе'
        : 'Хорошая попытка!<br>Ваш результат: <span style="color:orange;font-weight:bold">' + Math.round(accuracy) + '%</span>. Попробуйте ещё раз!';
    document.getElementById('resultText').innerHTML = message;
    document.getElementById('modalTask').style.display = 'none';
    document.getElementById('modalSuccess').style.display = 'flex';
}

document.addEventListener('DOMContentLoaded', function() {
    var style = document.createElement('style');
    style.textContent = '@keyframes pulse { 0%,100% { opacity: 1; } 50% { opacity: 0.6; } }';
    document.head.appendChild(style);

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

    if (backBtn) backBtn.addEventListener('click', closeStudentTaskModal);
    if (overlay) {
        overlay.addEventListener('click', function(event) {
            if (event.target === overlay) closeStudentTaskModal();
        });
    }
    document.addEventListener('keydown', function(event) {
        if (event.key === 'Escape' && overlay.classList.contains('active')) closeStudentTaskModal();
    });
});
