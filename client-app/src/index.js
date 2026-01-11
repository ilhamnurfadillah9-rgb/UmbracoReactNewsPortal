import React from 'react';
import ReactDOM from 'react-dom/client';
import App from './App'; // Mengimpor App.jsx yang sudah memanggil NewsList

const root = ReactDOM.createRoot(document.getElementById('root'));
root.render(
    <React.StrictMode>
        <App />
    </React.StrictMode>
);