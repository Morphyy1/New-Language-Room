function openAddTaskModal() {
    const modal = document.getElementById('addTaskModal');
    modal.classList.add('active');
}

function closeAddTaskModal() {
    const modal = document.getElementById('addTaskModal');
    modal.classList.remove('active');
}

function updateFileName() {
    const fileInput = document.getElementById('audioFile');
    const fileNameDisplay = document.getElementById('fileNameDisplay');

    if (fileInput.files.length > 0) {
        fileNameDisplay.textContent = fileInput.files[0].name;
    } else {
        fileNameDisplay.textContent = "Название записи.mp3";
    }
}

function openTaskDetailModal(title, text, audioUrl) {
    document.getElementById('detailTaskTitle').textContent = title;
    document.getElementById('detailTaskText').textContent = text;

    var player = document.getElementById('detailAudioPlayer');
    var audioEl = document.getElementById('detailAudioElement');
    var fileNameEl = document.getElementById('detailAudioFileName');

    if (audioUrl) {
        player.style.display = 'flex';
        audioEl.src = audioUrl;
        fileNameEl.textContent = audioUrl.split('/').pop() || 'Аудиофайл.mp3';
    } else {
        player.style.display = 'none';
        audioEl.src = '';
    }

    var overlay = document.getElementById('taskDetailOverlay');
    overlay.classList.add('active');
    document.body.style.overflow = 'hidden';
}

function closeTaskDetailModal() {
    var audioEl = document.getElementById('detailAudioElement');
    if (audioEl) {
        audioEl.pause();
        audioEl.currentTime = 0;
    }

    var overlay = document.getElementById('taskDetailOverlay');
    overlay.classList.remove('active');
    document.body.style.overflow = '';
}

function playTaskAudio() {
    var audioEl = document.getElementById('detailAudioElement');
    var btn = document.getElementById('detailAudioPlayBtn');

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

function openClassModal(className, classId) {
    const modal = document.getElementById('classModalOverlay');
    const title = document.querySelector('.modal-class-title');

    if (title) {
        title.textContent = className;
    }

    const classIdInput = document.getElementById('currentClassId');
    const addStudentClassId = document.getElementById('addStudentClassId');
    if (classIdInput) classIdInput.value = classId;
    if (addStudentClassId) addStudentClassId.value = classId;

    var detailsName = document.getElementById('detailsStudentName');
    var detailsProgress = document.getElementById('detailsProgressText');
    var tasksList = document.getElementById('tasksList');
    if (detailsName) detailsName.textContent = 'Выберите ученика';
    if (detailsProgress) detailsProgress.textContent = '';
    if (tasksList) tasksList.innerHTML = '';

    loadStudents(classId);

    modal.classList.add('active');
    document.body.style.overflow = 'hidden';
}

function loadStudents(classId) {
    fetch('/Classes/GetStudents?classId=' + classId)
        .then(function(r) { return r.json(); })
        .then(function(students) {
            var container = document.getElementById('studentsContainer');
            container.innerHTML = '';
            if (students.length === 0) {
                container.innerHTML = '<p style="color:#888; text-align:center; padding:20px;">Нет учеников</p>';
                return;
            }
            students.forEach(function(s) {
                var card = document.createElement('div');
                card.className = 'student-card';
                card.setAttribute('data-student-id', s.id);
                card.innerHTML =
                    '<div class="student-info"><p class="student-name">' + s.fullName + '</p><p class="student-progress-text">Код: ' + s.accessCode + '</p></div>' +
                    '<span class="student-id">' + s.accessCode + '</span>';
                card.addEventListener('click', function() {
                    container.querySelectorAll('.student-card').forEach(function(c) { c.classList.remove('active'); });
                    this.classList.add('active');
                    loadStudentDetails(s.id, s.fullName);
                });
                container.appendChild(card);
            });
        });
}

function loadStudentDetails(studentId, studentName) {
    var detailsName = document.getElementById('detailsStudentName');
    var detailsProgress = document.getElementById('detailsProgressText');
    var tasksList = document.getElementById('tasksList');

    if (detailsName) detailsName.textContent = studentName || 'Загрузка...';
    if (detailsProgress) detailsProgress.textContent = 'Загрузка...';
    if (tasksList) tasksList.innerHTML = '';

    fetch('/Classes/GetStudentDetails?studentId=' + studentId)
        .then(function(r) {
            if (!r.ok) throw new Error('HTTP ' + r.status);
            return r.json();
        })
        .then(function(data) {
            if (detailsName) detailsName.textContent = data.fullName;
            if (detailsProgress) {
                detailsProgress.textContent = 'Заданий ' + data.completedTasks + ' из ' + data.totalTasks;
            }
            if (tasksList) {
                tasksList.innerHTML = '';
                if (data.tasks.length === 0) {
                    tasksList.innerHTML = '<p style="color:#888; text-align:center; padding:20px;">Нет заданий</p>';
                    return;
                }
                data.tasks.forEach(function(task) {
                    var itemClass = task.status === 'Completed' ? 'completed' : 'uncompleted';
                    var percentText = task.overallScore != null ? task.overallScore + '%' : '—';
                    var refAudioHtml = '';
                    if (task.referenceAudioUrl) {
                        var refName = task.referenceAudioUrl.split('/').pop() || 'Правильное прочтение.mp3';
                        refAudioHtml =
                            '<div class="audio-player-block">' +
                                '<span class="audio-file">' + refName + '</span>' +
                                '<button class="play-btn-small" onclick="playStudentAudioFromUrl(\'' + task.referenceAudioUrl + '\', this)">▶</button>' +
                            '</div>';
                    }
                    var studentAudioHtml = '';
                    if (task.studentAudioUrl) {
                        var fileName = task.studentAudioUrl.split('/').pop() || 'Запись.mp3';
                        studentAudioHtml =
                            '<div class="audio-player-block">' +
                                '<span class="audio-file">' + fileName + '</span>' +
                                '<button class="play-btn-small" onclick="playStudentAudioFromUrl(\'' + task.studentAudioUrl + '\', this)">▶</button>' +
                            '</div>';
                    }
                    var errorsHtml = '';
                    if (task.errors && task.errors.length > 0) {
                        var errorsList = task.errors.map(function(e) {
                            return '<span style="color:red;">"' + e.expectedWord + '"</span>';
                        }).join(', ');
                        errorsHtml = '<div class="task-text-block"><label class="mini-label">Ошибки</label><p class="task-text-content" style="color:#d32f2f;">' + errorsList + '</p></div>';
                    }

                    var item = document.createElement('div');
                    item.className = 'task-item ' + itemClass;
                    item.innerHTML =
                        '<div class="task-header" onclick="toggleTaskDetails(this.parentElement)">' +
                            '<span class="task-name">' + escapeHtml(task.title) + '</span>' +
                            '<span class="task-percent">' + percentText + '</span>' +
                        '</div>' +
                        '<div class="task-details-hidden">' +
                            '<div class="task-text-block">' +
                                '<label class="mini-label">Текст задания</label>' +
                                '<p class="task-text-content">' + escapeHtml(task.textToRead) + '</p>' +
                            '</div>' +
                            refAudioHtml +
                            studentAudioHtml +
                            errorsHtml +
                        '</div>';
                    tasksList.appendChild(item);
                });
            }
        })
        .catch(function() {
            if (detailsProgress) detailsProgress.textContent = 'Ошибка загрузки';
        });
}

function escapeHtml(text) {
    var div = document.createElement('div');
    div.appendChild(document.createTextNode(text));
    return div.innerHTML;
}

function playStudentAudioFromUrl(url, btn) {
    var existing = document.getElementById('tempAudioPlayer');
    if (!existing) {
        existing = document.createElement('audio');
        existing.id = 'tempAudioPlayer';
        existing.style.display = 'none';
        document.body.appendChild(existing);
    }
    if (existing.src !== url) {
        existing.src = url;
    }
    if (existing.paused) {
        existing.play();
        btn.textContent = '⏸';
    } else {
        existing.pause();
        btn.textContent = '▶';
    }
    existing.onended = function() {
        btn.textContent = '▶';
    };
}

function assignTasksForClass() {
    var classId = document.getElementById('currentClassId').value;
    if (classId) {
        window.location.href = '/SetTasks/SetTasksView?classId=' + classId;
    }
}

function closeClassModal() {
    var tempAudio = document.getElementById('tempAudioPlayer');
    if (tempAudio) {
        tempAudio.pause();
        tempAudio.currentTime = 0;
    }
    const modal = document.getElementById('classModalOverlay');
    modal.classList.remove('active');
    document.body.style.overflow = '';
}

function openAddClassModal() {
    const modal = document.getElementById('addClassModalOverlay');
    modal.classList.add('active');
    document.body.style.overflow = 'hidden';
}

function closeAddClassModal() {
    const modal = document.getElementById('addClassModalOverlay');
    modal.classList.remove('active');
    document.body.style.overflow = '';
}

function toggleTaskDetails(taskItem) {
    taskItem.classList.toggle('active');

    const allTasks = document.querySelectorAll('.task-item');
    allTasks.forEach(function(item) {
        if (item !== taskItem) {
            item.classList.remove('active');
        }
    });
}

document.addEventListener('DOMContentLoaded', function() {
    var addBtn = document.querySelector('.addTask-btn');
    if (addBtn) {
        addBtn.addEventListener('click', openAddTaskModal);
    }

    var addOverlay = document.getElementById('addTaskModal');
    if (addOverlay) {
        addOverlay.addEventListener('click', function(event) {
            if (event.target === addOverlay) {
                closeAddTaskModal();
            }
        });
    }

    var taskCards = document.querySelectorAll('.task-card');
    taskCards.forEach(function(card) {
        card.addEventListener('click', function(e) {
            var title = this.getAttribute('data-title') || 'Без названия';
            var text = this.getAttribute('data-text') || '';
            var audio = this.getAttribute('data-audio') || '';
            openTaskDetailModal(title, text, audio || null);
        });
    });

    var detailOverlay = document.getElementById('taskDetailOverlay');
    if (detailOverlay) {
        detailOverlay.addEventListener('click', function(event) {
            if (event.target === detailOverlay) {
                closeTaskDetailModal();
            }
        });
    }

    document.addEventListener('keydown', function(event) {
        if (event.key === 'Escape') {
            if (document.getElementById('taskDetailOverlay').classList.contains('active')) {
                closeTaskDetailModal();
            }
        }
    });

    var profileBtn = document.querySelector('.profile');
    var profileDropdown = document.getElementById('profileDropdown');
    var profileOverlay = document.getElementById('profileOverlay');

    if (profileBtn && profileDropdown && profileOverlay) {
        profileBtn.addEventListener('click', function(e) {
            e.stopPropagation();
            toggleProfileMenu();
        });

        profileOverlay.addEventListener('click', function() {
            closeProfileMenu();
        });

        document.addEventListener('click', function(e) {
            if (!profileDropdown.contains(e.target) && !profileBtn.contains(e.target)) {
                closeProfileMenu();
            }
        });
    }

    function toggleProfileMenu() {
        var isActive = profileDropdown.classList.contains('active');
        if (isActive) {
            closeProfileMenu();
        } else {
            openProfileMenu();
        }
    }

    function openProfileMenu() {
        profileDropdown.classList.add('active');
        profileOverlay.classList.add('active');
    }

    function closeProfileMenu() {
        profileDropdown.classList.remove('active');
        profileOverlay.classList.remove('active');
    }

    var classCards = document.querySelectorAll('.class-card');
    classCards.forEach(function(card) {
        card.addEventListener('click', function() {
            var className = this.querySelector('.class-name').textContent;
            var classId = this.getAttribute('data-class-id');
            openClassModal(className, classId);
        });
    });

    var classOverlay = document.getElementById('classModalOverlay');
    if (classOverlay) {
        classOverlay.addEventListener('click', function(e) {
            if (e.target === classOverlay) {
                closeClassModal();
            }
        });
    }

    var addClassOverlay = document.getElementById('addClassModalOverlay');
    if (addClassOverlay) {
        addClassOverlay.addEventListener('click', function(e) {
            if (e.target === addClassOverlay) {
                closeAddClassModal();
            }
        });
    }
});
