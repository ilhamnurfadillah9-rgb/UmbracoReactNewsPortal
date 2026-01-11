import React from 'react';
import NewsList from './components/NewsList'; // Mengimpor file yang baru Anda buat

function App() {
    return (
        <div className="App">
            {/* Menampilkan komponen daftar berita */}
            <NewsList />
        </div>
    );
}

export default App;