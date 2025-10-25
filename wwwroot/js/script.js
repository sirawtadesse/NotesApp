document.addEventListener('DOMContentLoaded', () => {
    const authContainer = document.getElementById('auth-container');
    const notesContainer = document.getElementById('notes-container');
    const loginForm = document.getElementById('login-form');
    const logoutBtn = document.getElementById('logout-btn');
    const noteForm = document.getElementById('note-form');
    const notesList = document.getElementById('notes-list');

    const showNotesView = () => {
        authContainer.classList.add('hidden');
        notesContainer.classList.remove('hidden');
        fetchNotes();
    };

    const showLoginView = () => {
        authContainer.classList.remove('hidden');
        notesContainer.classList.add('hidden');
    };

    // Check if user is already authenticated
    const checkAuth = async () => {
        try {
            const response = await fetch('/api/notes', { method: 'GET' });
            if (response.ok) {
                showNotesView();
            } else {
                showLoginView();
            }
        } catch (error) {
            showLoginView();
        }
    };

    loginForm.addEventListener('submit', async (e) => {
        e.preventDefault();
        const username = document.getElementById('username').value;
        const password = document.getElementById('password').value;
        const formData = new FormData();
        formData.append('username', username);
        formData.append('password', password);

        try {
            const response = await fetch('/api/account/login', {
                method: 'POST',
                body: formData
            });

            if (response.ok) {
                showNotesView();
            } else {
                alert('Invalid credentials');
            }
        } catch (error) {
            console.error('Login error:', error);
        }
    });

    logoutBtn.addEventListener('click', async () => {
        try {
            await fetch('/api/account/logout', { method: 'POST' });
            showLoginView();
        } catch (error) {
            console.error('Logout error:', error);
        }
    });

    noteForm.addEventListener('submit', async (e) => {
        e.preventDefault();
        const title = document.getElementById('note-title').value;
        const content = document.getElementById('note-content').value;

        try {
            const response = await fetch('/api/notes', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify({ title, content })
            });

            if (response.ok) {
                document.getElementById('note-title').value = '';
                document.getElementById('note-content').value = '';
                fetchNotes();
            } else {
                alert('Failed to create note');
            }
        } catch (error) {
            console.error('Create note error:', error);
        }
    });

    const fetchNotes = async () => {
        try {
            const response = await fetch('/api/notes');
            if (response.ok) {
                const notes = await response.json();
                displayNotes(notes);
            }
        } catch (error) {
            console.error('Fetch notes error:', error);
        }
    };

    const displayNotes = (notes) => {
        notesList.innerHTML = '';
        notes.forEach(note => {
            const noteElement = document.createElement('div');
            noteElement.classList.add('note');
            noteElement.innerHTML = `
                <h4>${note.title}</h4>
                <p>${note.content}</p>
                <div class="date">${new Date(note.createdAt).toLocaleString()}</div>
            `;
            notesList.appendChild(noteElement);
        });
    };

    checkAuth();
});