Vue.createApp({
    setup() {
        const { computed, reactive, ref } = Vue;
        const count = ref(0);
        const taskTitle = ref('');
        const tasks = reactive([
            { id: 1, title: 'Повторить директивы Vue', done: true },
            { id: 2, title: 'Решить задачи по лабораторной', done: false },
            { id: 3, title: 'Проверить работу счётчика', done: false },
        ]);
        const completedCount = computed(() => tasks.filter(task => task.done).length);
        let nextTaskId = 4;

        function addTask() {
            if (!taskTitle.value) {
                return;
            }

            tasks.push({ id: nextTaskId, title: taskTitle.value, done: false });
            nextTaskId++;
            taskTitle.value = '';
        }

        function removeTask(id) {
            const index = tasks.findIndex(task => task.id === id);
            if (index !== -1) {
                tasks.splice(index, 1);
            }
        }

        return {
            count,
            taskTitle,
            tasks,
            completedCount,
            addTask,
            removeTask,
            taskIcon: './todo-icon.png',
        };
    },
}).mount('#app');
