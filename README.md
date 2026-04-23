# GJG Blast Puzzle Testcase

Bu proje, temel "Blast" bulmaca mekaniklerine sahip, Unity ile geliştirilmiş bir 2D mobil oyun prototipidir. Oyuncular aynı renkteki blok gruplarına dokunarak onları yok eder ve puan toplarlar.

## 🚀 Özellikler

- **Gelişmiş Blast Mekaniği:** En az 2 aynı renkteki bloğun yan yana gelmesiyle oluşan gruplar patlatılabilir.
- **Dinamik İkon Sistemi:** Bağlı blok grubunun büyüklüğüne göre (A, B, C eşikleri) blokların üzerindeki ikonlar dinamik olarak değişir.
- **Akıllı Yerçekimi ve Dolum:** Patlayan blokların yerini üstteki bloklar alır ve boşalan yerler yukarıdan yeni bloklarla doldurulur.
- **Deadlock (Kilitlenme) Kontrolü:** Tahtada yapılabilecek hamle kalmadığında sistem bunu otomatik olarak algılar ve tahtayı karıştırarak (Shuffle) oyuna devam edilmesini sağlar.
- **Performans Odaklı Yapı:** Bloklar için **Object Pooling** sistemi kullanılarak bellek yönetimi optimize edilmiştir.
- **Esnek Yapılandırma:** Board boyutu (Genişlik x Yükseklik) ve renk sayısı Inspector üzerinden kolayca değiştirilebilir.

## 🛠️ Teknik Detaylar

- **BFS (Breadth-First Search):** Bağlı blok gruplarını tespit etmek için Breadth-First Search algoritması kullanılmıştır.
- **URP (Universal Render Pipeline):** 2D ışıklandırma ve modern render özellikleri için URP tercih edilmiştir.
- **Coroutine Tabanlı Animasyonlar:** Blokların düşüş hareketleri, `Update` fonksiyonunu yormadan `Coroutine` yapısı ile pürüzsüz bir şekilde simüle edilir.
- **State Yönetimi:** `Cell` ve `Board` sınıfları aracılığıyla veri ve görsel katman birbirinden ayrılmıştır.

## 🎮 Kurulum ve Kullanım

1. Projeyi Unity (Önerilen: 2022.3+) ile açın.
2. `Assets/Scenes/SampleScene.unity` sahnesini yükleyin.
3. `Board` objesinin Inspector panelindeki ayarları isteğinize göre düzenleyin:
   - `Width` / `Height`: Izgara boyutu.
   - `Color Count`: Oyundaki farklı renk sayısı.
   - `Thresholds`: İkon değişim eşikleri (Örn: 5, 8, 10).
4. "Play" butonuna basın.

## 🕹️ Nasıl Oynanır?

- Birbirine temas eden (yatay veya dikey) aynı renkteki en az **2** bloğa dokunarak onları patlatın.
- Patlayan blokların yerine yenileri düşecektir.
- Blokların üzerindeki ikonlar, o grubun ne kadar büyük olduğunu gösterir. Daha büyük grupları patlatmak stratejik avantaj sağlar.
- Eğer tahtada hamle kalmazsa, sistem otomatik olarak blokların yerini değiştirir.

---
*Bu proje bir teknik test çalışmasıdır.*
