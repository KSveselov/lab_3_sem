import { nextTick, ref } from 'vue';
import { maxTaskTitleLength } from './useTodoList.js';

export default {
    template: '#todo-item-template',
    props: {
        task: { type: Object, required: true },
    },
    emits: ['toggle', 'edit', 'remove'],

    setup(props, { emit }) {
        const isEditing = ref(false);
        const draftTitle = ref('');
        const editInput = ref(null);
        const editButton = ref(null);

        async function startEdit() {
            draftTitle.value = props.task.title;
            isEditing.value = true;
            await nextTick();
            editInput.value?.focus();
        }

        async function cancelEdit() {
            isEditing.value = false;
            await nextTick();
            editButton.value?.focus();
        }

        function saveEdit() {
            if (!draftTitle.value) {
                return;
            }

            emit('edit', props.task.id, draftTitle.value);
            cancelEdit();
        }

        return {
            isEditing,
            draftTitle,
            editInput,
            editButton,
            maxTaskTitleLength,
            startEdit,
            cancelEdit,
            saveEdit,
        };
    },
};
