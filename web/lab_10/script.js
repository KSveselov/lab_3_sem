import { createApp, ref } from 'vue';
import TodoItem from './TodoItem.js';
import { maxTaskTitleLength, useTodoList } from './useTodoList.js';

createApp({
    components: { TodoItem },

    setup() {
        const count = ref(0);
        const taskTitle = ref('');
        const todoList = useTodoList();

        function addTask() {
            if (todoList.addTask(taskTitle.value)) {
                taskTitle.value = '';
            }
        }

        return {
            ...todoList,
            count,
            taskTitle,
            addTask,
            maxTaskTitleLength,
            taskIcon: './todo-icon.png',
        };
    },
}).mount('#app');
