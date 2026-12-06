import { ref, computed, watch } from 'vue';

export const maxTaskTitleLength = 120;
const storageKey = 'lab_10.tasks';

function isValidTitle(title) {
    return typeof title === 'string' && title.trim().length > 0 && title.length <= maxTaskTitleLength;
}

function readTasks() {
    const saved = localStorage.getItem(storageKey);
    if (saved === null) {
        return [
            { id: 1, title: 'Повторить директивы Vue', done: true },
            { id: 2, title: 'Решить задачи по лабораторной', done: false },
            { id: 3, title: 'Проверить работу счётчика', done: false },
        ];
    }

    const tasks = JSON.parse(saved);
    if (!Array.isArray(tasks) || !tasks.every(task =>
        task && Number.isSafeInteger(task.id) && task.id > 0 &&
        isValidTitle(task.title) && typeof task.done === 'boolean'
    ) || new Set(tasks.map(task => task.id)).size !== tasks.length) {
        throw new Error('Некорректный формат сохранённых задач');
    }

    return tasks;
}

export function useTodoList() {
    const tasks = ref([]);
    const storageError = ref('');

    try {
        tasks.value = readTasks();
    } catch {
        storageError.value = 'Не удалось загрузить сохранённые задачи.';
    }

    const remainingCount = computed(() => tasks.value.filter(task => !task.done).length);

    watch(tasks, currentTasks => {
        try {
            localStorage.setItem(storageKey, JSON.stringify(currentTasks));
            storageError.value = '';
        } catch {
            storageError.value = 'Не удалось сохранить задачи в браузере.';
        }
    }, { deep: true });

    function addTask(title) {
        const normalizedTitle = title.trim();
        if (!isValidTitle(normalizedTitle)) {
            return false;
        }

        const usedIds = new Set(tasks.value.map(task => task.id));
        let id = usedIds.size + 1;
        while (usedIds.has(id)) {
            id++;
        }

        tasks.value.push({ id, title: normalizedTitle, done: false });
        return true;
    }

    function toggleTask(id) {
        const task = tasks.value.find(task => task.id === id);
        if (task) {
            task.done = !task.done;
        }
    }

    function editTask(id, title) {
        const task = tasks.value.find(task => task.id === id);
        const normalizedTitle = title.trim();
        if (task && isValidTitle(normalizedTitle)) {
            task.title = normalizedTitle;
        }
    }

    function removeTask(id) {
        const index = tasks.value.findIndex(task => task.id === id);
        if (index !== -1) {
            tasks.value.splice(index, 1);
        }
    }

    return { tasks, remainingCount, storageError, addTask, toggleTask, editTask, removeTask };
}
