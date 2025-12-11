import { useState, useEffect } from 'react'
import './App.css'
import AddProduct from './AddProduct'
import Login from './Login'
import Register from './Register'

function App() {
  const [products, setProducts] = useState([])
  const [token, setToken] = useState(null);     
  const [username, setUsername] = useState(''); 
  const [view, setView] = useState('login');    

  // Giriş Başarılı Olduğunda
  const handleAuthSuccess = (newToken, newUsername) => {
    setToken(newToken);
    setUsername(newUsername);
    setView('app'); 
    fetchProducts(); 
  };

  // Çıkış Yap
  const handleLogout = () => {
    setToken(null);
    setUsername('');
    setView('login');
    setProducts([]);
  };

  // Ürünleri Getir
  const fetchProducts = () => {
    fetch('http://localhost:5066/api/Products')
      .then(response => response.json())
      .then(data => setProducts(data))
      .catch(error => console.error("Hata:", error));
  }

  // Ürün Sil
  const handleDelete = async (id) => {
    if (!confirm("Bu ürünü silmek istediğine emin misin?")) return;

    try {
      const response = await fetch(`http://localhost:5066/api/Products/${id}`, {
        method: 'DELETE',
        headers: { 
          'Authorization': `Bearer ${token}` 
        }
      });

      if (response.ok) {
        setProducts(products.filter(product => product.id !== id));
      } else {
        alert("Silme başarısız. Yetkiniz olmayabilir.");
      }
    } catch (error) {
      console.error("Silme hatası:", error);
    }
  };

  return (
    <div style={{maxWidth: '800px', margin: '0 auto'}}>
      
      {/* 1. GİRİŞ EKRANI */}
      {view === 'login' && (
        <Login onLogin={handleAuthSuccess} switchToRegister={() => setView('register')} />
      )}

      {/* 2. KAYIT EKRANI */}
      {view === 'register' && (
        <Register onRegisterSuccess={handleAuthSuccess} switchToLogin={() => setView('login')} />
      )}

      {/* 3. ANA UYGULAMA */}
      {view === 'app' && (
        <>
          <div style={{display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '20px'}}>
            <h1>🌿 EcoTrade</h1>
            <div>
              <span style={{marginRight: '10px'}}>Hoşgeldin, <strong>{username}</strong></span>
              <button onClick={handleLogout} style={{backgroundColor: '#d32f2f', fontSize: '0.8em', padding: '5px 10px'}}>Çıkış</button>
            </div>
          </div>

          {/* Ürün Ekleme Formu (Resim Destekli) */}
          <AddProduct onProductAdded={fetchProducts} token={token} />

          <hr style={{margin: '30px 0'}}/>

          <h2>Vitrin</h2>
          <div className="product-list">
            {products.length === 0 ? <p>Yükleniyor veya ürün yok...</p> : products.map(p => (
              <div key={p.id} style={{
                textAlign: 'left', 
                backgroundColor: '#1a1a1a', 
                marginBottom: '15px', 
                padding: '15px', 
                borderRadius: '8px', 
                border: '1px solid #333',
                position: 'relative',
                display: 'flex', // Yan yana dizilim için
                gap: '15px',
                alignItems: 'start'
              }}>
                
                {/* --- RESİM ALANI --- */}
                <div style={{flexShrink: 0}}>
                    {p.imageUrl ? (
                        <img 
                            src={p.imageUrl} 
                            alt={p.name} 
                            style={{
                                width: '100px', 
                                height: '100px', 
                                objectFit: 'cover', 
                                borderRadius: '5px', 
                                backgroundColor: '#fff'
                            }} 
                        />
                    ) : (
                        <div style={{
                            width: '100px', 
                            height: '100px', 
                            borderRadius: '5px', 
                            backgroundColor: '#444', 
                            display: 'flex', 
                            alignItems: 'center', 
                            justifyContent: 'center',
                            fontSize: '0.8em',
                            color: '#aaa'
                        }}>Resim Yok</div>
                    )}
                </div>

                {/* --- YAZI ALANI --- */}
                <div style={{flexGrow: 1}}>
                    <h3 style={{margin: '0 0 5px 0', color: '#646cff'}}>{p.name}</h3>
                    <p style={{color: '#ccc', fontSize: '0.9em', margin: '0 0 10px 0'}}>{p.description}</p>
                    <p style={{fontWeight: 'bold', fontSize: '1.1em', margin: 0}}>
                        {p.price} TL 
                        <span style={{fontSize: '0.7em', fontWeight: 'normal', color: '#888', marginLeft: '10px'}}>
                            (Stok: {p.stockQuantity})
                        </span>
                    </p>
                </div>
                
                {/* SİL BUTONU */}
                <button 
                  onClick={() => handleDelete(p.id)}
                  style={{
                    position: 'absolute',
                    top: '10px',
                    right: '10px',
                    backgroundColor: '#ff4444',
                    padding: '5px 10px',
                    fontSize: '0.8em',
                    border: 'none',
                    borderRadius: '4px',
                    cursor: 'pointer'
                  }}
                >
                  🗑️ Sil
                </button>

              </div>
            ))}
          </div>
        </>
      )}
    </div>
  )
}

export default App