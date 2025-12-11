import { useState } from 'react';

function Register({ onRegisterSuccess, switchToLogin }) {
  const [username, setUsername] = useState('');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [message, setMessage] = useState('');

  const handleSubmit = async (e) => {
    e.preventDefault();
    
    try {
      const response = await fetch('http://localhost:5066/api/auth/register', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ username, email, password })
      });

      if (response.ok) {
        setMessage('Kayıt Başarılı! 🎉 Giriş yapılıyor...');
        const data = await response.json();
        // Kayıt olunca otomatik giriş yapmış sayalım
        setTimeout(() => {
            onRegisterSuccess(data.token, data.username);
        }, 1500);
      } else {
        setMessage('Hata: Kullanıcı adı veya e-posta alınmış olabilir.');
      }
    } catch (err) {
      setMessage('Sunucu hatası.');
    }
  };

  return (
    <div style={{ border: '1px solid #444', padding: '30px', borderRadius: '10px', maxWidth: '400px', margin: '50px auto', backgroundColor: '#222' }}>
      <h2>📝 Kayıt Ol</h2>
      {message && <p style={{ color: message.includes('Başarılı') ? 'green' : 'red' }}>{message}</p>}

      <form onSubmit={handleSubmit} style={{ display: 'flex', flexDirection: 'column', gap: '15px' }}>
        <input type="text" placeholder="Kullanıcı Adı" value={username} onChange={(e) => setUsername(e.target.value)} required style={{ padding: '10px' }} />
        <input type="email" placeholder="E-posta" value={email} onChange={(e) => setEmail(e.target.value)} required style={{ padding: '10px' }} />
        <input type="password" placeholder="Şifre" value={password} onChange={(e) => setPassword(e.target.value)} required style={{ padding: '10px' }} />
        <button type="submit" style={{ padding: '10px', backgroundColor: '#28a745', color: 'white', border: 'none', cursor: 'pointer' }}>Kayıt Ol</button>
      </form>

      <p style={{ marginTop: '15px', fontSize: '0.9em' }}>
        Zaten hesabın var mı? <button onClick={switchToLogin} style={{ background: 'none', border: 'none', color: '#646cff', cursor: 'pointer', textDecoration: 'underline' }}>Giriş Yap</button>
      </p>
    </div>
  );
}

export default Register;