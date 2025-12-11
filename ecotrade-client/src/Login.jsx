import { useState } from 'react';

function Login({ onLogin, switchToRegister }) {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');

    try {
      const response = await fetch('http://localhost:5066/api/auth/login', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ email, password })
      });

      if (response.ok) {
        const data = await response.json();
        // Başarılıysa token'ı App.jsx'e gönderiyoruz
        onLogin(data.token, data.username);
      } else {
        setError('Giriş başarısız. E-posta veya şifre hatalı.');
      }
    } catch (err) {
      setError('Sunucuya bağlanılamadı.');
    }
  };

  return (
    <div style={{ border: '1px solid #444', padding: '30px', borderRadius: '10px', maxWidth: '400px', margin: '50px auto', backgroundColor: '#222' }}>
      <h2>🔐 Giriş Yap</h2>
      {error && <p style={{ color: 'red' }}>{error}</p>}
      
      <form onSubmit={handleSubmit} style={{ display: 'flex', flexDirection: 'column', gap: '15px' }}>
        <input 
          type="email" 
          placeholder="E-posta" 
          value={email} 
          onChange={(e) => setEmail(e.target.value)} 
          required 
          style={{ padding: '10px' }}
        />
        <input 
          type="password" 
          placeholder="Şifre" 
          value={password} 
          onChange={(e) => setPassword(e.target.value)} 
          required 
          style={{ padding: '10px' }}
        />
        <button type="submit" style={{ padding: '10px', backgroundColor: '#646cff', color: 'white', border: 'none', cursor: 'pointer' }}>
          Giriş Yap
        </button>
      </form>
      
      <p style={{ marginTop: '15px', fontSize: '0.9em' }}>
        Hesabın yok mu? <button onClick={switchToRegister} style={{ background: 'none', border: 'none', color: '#646cff', cursor: 'pointer', textDecoration: 'underline' }}>Kayıt Ol</button>
      </p>
    </div>
  );
}

export default Login;