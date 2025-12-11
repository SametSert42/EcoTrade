import { useState } from 'react'

function AddProduct({ onProductAdded, token }) {
  const [name, setName] = useState('');
  const [description, setDescription] = useState('');
  const [price, setPrice] = useState('');
  const [stock, setStock] = useState(1);
  // Yeni state: Seçilen resim dosyası
  const [imageFile, setImageFile] = useState(null); 
  const [message, setMessage] = useState('');

  const handleGetRecommendation = async () => {
    setMessage("Yapay Zeka düşünüyor... 🤖");
    try {
      const response = await fetch('http://localhost:5066/api/Products/recommend-price', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', 'Authorization': `Bearer ${token}` },
        body: JSON.stringify({ name, description })
      });

      if (response.ok) {
        const recommendedPrice = await response.json();
        setPrice(recommendedPrice);
        setMessage(`Yapay Zeka fiyatı ${recommendedPrice} TL olarak tahmin etti! ✨`);
      } else { setMessage("Hata: Fiyat alınamadı."); }
    } catch (error) { console.error(error); }
  };

  // --- GÜNCELLENEN KAYIT FONKSİYONU ---
  const handleSubmit = async (e) => {
    e.preventDefault();
    
    // JSON yerine FormData kullanıyoruz!
    const formData = new FormData();
    formData.append('Name', name);
    formData.append('Description', description);
    formData.append('Price', price);
    formData.append('StockQuantity', stock);
    
    // Eğer resim seçildiyse onu da ekle
    if (imageFile) {
      formData.append('ImageFile', imageFile);
    }

    try {
      const response = await fetch('http://localhost:5066/api/Products', {
        method: 'POST',
        // ÖNEMLİ: FormData gönderirken 'Content-Type': 'application/json' BAŞLIĞINI SİLİYORUZ!
        // Tarayıcı doğru başlığı (multipart/form-data) kendisi ayarlayacak.
        headers: { 
          'Authorization': `Bearer ${token}` 
        },
        body: formData // JSON.stringify YOK! Direkt formData gönderiyoruz.
      });

      if (response.ok) {
        setMessage("Ürün ve resim başarıyla eklendi! 🎉");
        onProductAdded();
        // Formu temizle
        setName(''); setDescription(''); setPrice(''); setStock(1); setImageFile(null);
        // Dosya inputunu da temizlemek için küçük bir hile (id ile bulup resetleme)
        document.getElementById('fileInput').value = "";
      } else { 
        const errorData = await response.json();
        console.error("Hata detayı:", errorData);
        setMessage("Ürün eklenemedi. Konsola bak."); 
      }
    } catch (error) { console.error(error); setMessage("Sunucu hatası."); }
  };

  return (
    <div style={{border: '2px solid #646cff', padding: '20px', borderRadius: '10px', marginBottom: '20px'}}>
      <h3>Yeni Ürün Ekle (Fotoğraflı) 📸</h3>
      <form onSubmit={handleSubmit} style={{display: 'flex', flexDirection: 'column', gap: '10px'}}>
        
        <input type="text" placeholder="Ürün Adı" value={name} onChange={(e) => setName(e.target.value)} required />
        <textarea placeholder="Açıklama" value={description} onChange={(e) => setDescription(e.target.value)} />
        
        {/* --- YENİ DOSYA SEÇME INPUTU --- */}
        <div style={{textAlign: 'left', backgroundColor: '#333', padding: '10px', borderRadius: '5px'}}>
            <label style={{display: 'block', marginBottom: '5px', fontSize: '0.9em'}}>Ürün Görseli Seç:</label>
            <input 
                id="fileInput"
                type="file" 
                accept="image/*" // Sadece resim dosyalarını kabul et
                onChange={(e) => setImageFile(e.target.files[0])} // Seçilen ilk dosyayı state'e at
            />
        </div>

        <div style={{display: 'flex', gap: '10px'}}>
          <input type="number" placeholder="Fiyat" value={price} onChange={(e) => setPrice(e.target.value)} required style={{flex: 1}} />
          <button type="button" onClick={handleGetRecommendation} style={{backgroundColor: '#ff9800'}}>🤖 Fiyat Öner</button>
        </div>
        <input type="number" placeholder="Stok" value={stock} onChange={(e) => setStock(e.target.value)} required />
        <button type="submit">Kaydet</button>
      </form>
      {message && <p style={{marginTop:'10px', fontWeight:'bold'}}>{message}</p>}
    </div>
  )
}
export default AddProduct