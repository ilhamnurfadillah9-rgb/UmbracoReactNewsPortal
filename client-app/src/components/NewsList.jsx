import React, { useState, useEffect } from 'react';

const NewsList = () => {
    const [news, setNews] = useState([]);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        fetch('https://localhost:44362/api/news')
            .then(response => response.json())
            .then(data => {
                setNews(data);
                setLoading(false);
            })
            .catch(error => {
                console.error('Error fetching news:', error);
                setLoading(false);
            });
    }, []);

    if (loading) return <p>Sedang memuat berita...</p>;

    return (
        <div style={{ padding: '20px', fontFamily: 'Arial, sans-serif' }}>
            <h2>Daftar Berita (React Page)</h2>
            <hr />
            {news.length === 0 ? (
                <p>Tidak ada berita ditemukan.</p>
            ) : (
                <ul style={{ listStyleType: 'none', padding: 0 }}>
                    {news.map(item => (
                        <li key={item.id} style={{ marginBottom: '15px', padding: '10px', borderBottom: '1px solid #ddd' }}>
                            {/* Pengecekan item.url yang sangat ketat untuk menghindari crash */}
                            <a
                                href={item.url ? (item.url.startsWith('http') ? item.url : `https://localhost:44362${item.url}`) : '#'}
                                target="_blank"
                                rel="noopener noreferrer"
                                style={{ textDecoration: 'none' }}
                            >
                                <h3 style={{ margin: '0 0 5px 0', color: '#007bff', cursor: 'pointer' }}>
                                    {item.title || "Tanpa Judul"}
                                </h3>
                            </a>
                            <small style={{ color: '#666' }}>
                                Tanggal: {item.publishDate ? new Date(item.publishDate).toLocaleDateString('id-ID') : '-'}
                            </small>
                        </li>
                    ))}
                </ul>
            )}
        </div>
    );
};

export default NewsList;