function openAddTaskModal() {
    const modal = document.getElementById('addTaskModal');
    modal.classList.add('active');
}

// Функция закрытия модального окна
function closeAddTaskModal() {
    const modal = document.getElementById('addTaskModal');
    modal.classList.remove('active');
}

// Функция обновления имени файла при выборе
function updateFileName() {
    const fileInput = document.getElementById('audioFile');
    const fileNameDisplay = document.getElementById('fileNameDisplay');

    if (fileInput.files.length > 0) {
        fileNameDisplay.textContent = fileInput.files[0].name;
    } else {
        fileNameDisplay.textContent = "Название записи.mp3";
    }
}

// Привязываем клик на кнопку "Добавить задание" в хедере
document.addEventListener('DOMContentLoaded', function() {
    const addBtn = document.querySelector('.addTask-btn');
    if (addBtn) {
        addBtn.addEventListener('click', openAddTaskModal);
    }

    // Закрытие по клику на фон (оверлей)
    const overlay = document.getElementById('addTaskModal');
    overlay.addEventListener('click', function(event) {
        if (event.target === overlay) {
            closeAddTaskModal();
        }
    });
});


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

document.addEventListener('DOMContentLoaded', function() {
    const profileBtn = document.querySelector('.profile');
    const profileDropdown = document.getElementById('profileDropdown');
    const profileOverlay = document.getElementById('profileOverlay');

    if (profileBtn && profileDropdown && profileOverlay) {
        // Открытие/закрытие dropdown + overlay
        profileBtn.addEventListener('click', function(e) {
            e.stopPropagation();
            toggleProfileMenu();
        });

        // Закрыть при клике на overlay
        profileOverlay.addEventListener('click', function() {
            closeProfileMenu();
        });

        // Закрыть при клике вне dropdown (на всякий случай)
        document.addEventListener('click', function(e) {
            if (!profileDropdown.contains(e.target) && !profileBtn.contains(e.target)) {
                closeProfileMenu();
            }
        });
    }

    function toggleProfileMenu() {
        const isActive = profileDropdown.classList.contains('active');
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
});



function openClassModal(className) {
    const modal = document.getElementById('classModalOverlay');
    const title = document.querySelector('.modal-class-title');

    if (title) {
        title.textContent = className; // Устанавливаем название класса
    }

    modal.classList.add('active');
    document.body.style.overflow = 'hidden'; // Блокируем скролл страницы
}

// Закрытие модального окна
function closeClassModal() {
    const modal = document.getElementById('classModalOverlay');
    modal.classList.remove('active');
    document.body.style.overflow = ''; // Возвращаем скролл
}

// При клике на карточку класса — открываем модалку
document.addEventListener('DOMContentLoaded', function() {
    const classCards = document.querySelectorAll('.class-card');

    classCards.forEach(card => {
        card.addEventListener('click', function() {
            const className = this.querySelector('.class-name').textContent;
            openClassModal(className);
        });
    });

    // Закрытие по клику на overlay
    const overlay = document.getElementById('classModalOverlay');
    overlay.addEventListener('click', function(e) {
        if (e.target === overlay) {
            closeClassModal();
        }
    });

    // Переключение активного ученика
    const studentCards = document.querySelectorAll('.student-card');
    studentCards.forEach(card => {
        card.addEventListener('click', function() {
            // Убираем активный класс у всех
            studentCards.forEach(c => c.classList.remove('active'));
            // Добавляем текущему
            this.classList.add('active');

            // Здесь можно добавить логику загрузки данных ученика
            const studentId = this.getAttribute('data-student-id');
            console.log('Выбран ученик:', studentId);
        });
    });
});

function toggleTaskDetails(taskItem) {
    // Переключаем класс 'active' у нажатого элемента
    taskItem.classList.toggle('active');

    // ОПЦИОНАЛЬНО: Если хотите, чтобы открывалось только одно задание за раз,
    // раскомментируйте следующие строки:

    const allTasks = document.querySelectorAll('.task-item');
    allTasks.forEach(item => {
        if (item !== taskItem) {
            item.classList.remove('active');
        }
    });
}


document.addEventListener('DOMContentLoaded', function() {
    const taskCards = document.querySelectorAll('.task-card');

    taskCards.forEach(card => {
        card.addEventListener('click', function() {
            const currentStatus = this.getAttribute('data-status');

            // Цикл: none -> selected -> completed -> none
            if (currentStatus === 'none') {
                this.setAttribute('data-status', 'selected');
            } else {
                this.setAttribute('data-status', 'none');
            }
        });
    });

    // Кнопки "Назад" и "Далее" можно обработать позже
    document.querySelector('.back-btn').addEventListener('click', () => {
        console.log('Назад');
        // window.history.back(); или редирект
    });

    document.querySelector('.next-btn').addEventListener('click', () => {
        console.log('Далее');
        // Логика сохранения выбранных заданий
    });
});