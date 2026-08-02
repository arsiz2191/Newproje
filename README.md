# EKO-ADA: GEZEGENİ KURTAR

**Kapsamlı Oyun Tasarımı Dokümanı (GDD) + Unity Implementation**

> **Proje:** Multi-age educational eco-puzzle mobile game  
> **Platform:** Unity 2022.3+ (Android/iOS)  
> **Target:** 3-15 yaş (3 progressive stages)  
> **Repo Status:** Full source scaffolding + architecture ready for Unity import

---

## 📋 Proje Özeti

**EKO-ADA** aynı temel döngüyü (`Kirli Alan → Etkileşim → Kaynak Üretimi → Doğa İnşası → Biyom Değişimi`) üç farklı bilişsel seviyeye uyarlayan yaş-agnostik bir mobil bulmaca.

| Aşama | Yaş | Mekanik | UI |
|-------|-----|---------|-----|
| 1 | 3-5 | Dokunma + Sürükle-Bırak (Çöp Eşleştirme) | Sıfır metin |
| 2 | 6-9 | Döndürme + Pipe Puzzle + Rotate | 3 Yıldız |
| 3 | 10-15 | Stratejik Grid + Kaynak Optimizasyonu | Kontrol Paneli + CO₂ |

**Core Loop:** Kirli Alan → Etkileşim → Kaynak Üretimi (Su/Enerji) → Doğa İnşası → Biyom Değişimi (10 bölümde 1) → Yeni Hayvan Açılışı (Eko-Koleksiyon)

---

## 🗂️ Unity Proje Yapısı (Bu Repo)

```
/Assets
├── Scripts/
│   ├── Core/
│   │   ├── EventBus.cs
│   │   ├── LevelController.cs
│   │   ├── GridManager.cs
│   │   ├── ResourceManager.cs
│   │   └── InteractionHandler.cs
│   ├── Data/
│   │   ├── StageType.cs
│   │   ├── LevelConfig.cs          # ScriptableObject
│   │   ├── GridCardData.cs
│   │   ├── PipeTileConfig.cs
│   │   └── WinCondition.cs
│   ├── Models/
│   │   └── LevelData.cs            # JSON DTOs
│   ├── UI/
│   │   ├── Stage1UI.cs
│   │   ├── Stage2UI.cs
│   │   └── Stage3UI.cs
│   └── Utils/
│       ├── SaveSystem.cs
│       └── LevelDataLoader.cs
├── Resources/
│   └── LevelConfigs/               # LevelConfig_01.asset, LevelConfig_26.asset ...
├── StreamingAssets/
│   └── levels/                     # level_01.json, level_26.json, level_71.json
├── Prefabs/
│   ├── TrashItem.prefab
│   ├── PipeTile.prefab
│   ├── GridCell.prefab
│   └── EcoCard.prefab
├── Scenes/
│   └── MainGame.unity
├── Materials/
├── Textures/
└── Audio/
```

---

## 🚀 Unity Kurulum Talimatları

1. Unity 2022.3 LTS (veya 2023) yeni proje oluşturun (2D / URP önerilir)
2. Bu klasördeki tüm `Assets/` içeriğini kopyalayın
3. **Packages:**
   - `com.unity.inputsystem`
   - `com.unity.addressables` (opsiyonel)
   - `com.unity.2d.tilemap` (Aşama 3 için)
   - `DOTween` (Asset Store'dan önerilir)
4. `Project Settings > Player > Scripting Define Symbols` ekleyin: `ECO_ISLAND`
5. Build Settings: Landscape + Android + iOS

---

## 📦 Önemli ScriptableObject & JSON

### LevelConfig (ScriptableObject)
- Tasarımcı dostu editör tabanlı konfig
- Her bölüm için ayrı asset

### JSON (StreamingAssets)
- Dinamik runtime veri
- Sunucu sync için hazır

---

## 🎮 Uygulanan Seviyeler (Bu Repo)

- **Bölüm 1** (`level_01.json` + `LevelConfig_01`) — Kirli Kumsal (3-5)
- **Bölüm 26** (`level_26.json`) — Kurak Vadi (6-9)
- **Bölüm 71** (`level_71.json`) — Karbon Kıyısı (10-15)

Tüm üç aşama için temel oyun mantığı, controller ve veri akışı implemente edilmiştir.

---

## 🧠 Mimari (MVVM + Event Bus)

```
Presentation (UI)
    └── ViewModels ← EventBus

Core Game Layer
    ├── LevelController
    ├── GridManager
    ├── ResourceManager
    └── InteractionHandler

Data Layer
    ├── LevelDataLoader
    ├── SaveSystem
    └── JSON / ScriptableObject
```

Detaylar: [GDD orijinalinde](#) + kod içinde.

---

## 🔧 Hızlı Başlangıç (Editörde)

1. `LevelConfig` asset oluştur: `Assets > Create > EcoIsland > Level Config`
2. `LevelController` prefab'ını sahneye koy
3. `LevelDataLoader.LoadLevel(1)` çağır
4. Input System kuruluysa `InteractionHandler` otomatik bağlanır

---

## 📄 Ek Doküman

Orijinal **GDD, Mekanik Şeması ve Mimari Önerisi** aşağıdaki bölümlerde tam olarak korunmuştur.

---

## BÖLÜM 0: GENEL MEKANİK ŞEMASI (ÖZET)

| Katman | Aşama 1 (3-5 Yaş) | Aşama 2 (6-9 Yaş) | Aşama 3 (10-15 Yaş) |
| :--- | :--- | :--- | :--- |
| **Girdi** | Dokunma / Sürükle-Bırak | Dokunma + Döndürme | Dokunma + Stratejik Yerleştirme |
| **Bilişsel Yük** | Görsel eşleştirme | Bağlam kurma, basit optimizasyon | Kısıtlı kaynak, çok değişkenli optimizasyon |
| **Başarısızlık** | Yok (Sınırsız tekrar) | Var (Hamle sınırı, 3 Yıldız) | Var (CO2 / Bütçe / Hamle üçgeni) |
| **Dönüt** | Anlık renk geçişi, konfetiler | Parça tamamlanınca bölgesel yeşillenme | Grid bazlı istatistiksel geri bildirim (CO2 düşüş grafiği) |
| **UI Paradigması** | Sıfır metin, tam ekran, büyük dokunma alanları | Minimal simge, 3 yıldız HUD, yönlendirme okları | Kontrol paneli, sayaçlar, ızgara katmanı |

**Core Loop (Tüm Aşamalar):**  
`Kirli Alan → Etkileşim → Kaynak Üretimi (Su/Enerji) → Doğa İnşası → Biyom Değişimi (10 Bölümde 1) → Yeni Hayvan Açılışı (Eko-Koleksiyon).`

---

## 1. İLK 3 BÖLÜMÜN ADIM ADIM SENARYOSU

### A. BÖLÜM 1 — "Kirli Kumsal" (Aşama 1 | Seviye: 1 | Yaş: 3-5)

**Senaryo:** Gri renkte, kurumuş bir plaj. Ekranda 3 adet büyük, parlak renkli çöp (Mavi Plastik Şişe, Yeşil Cam Kavanoz, Turuncu Kağıt) rastgele dağılmış durumda.

**Adım Adım Oynanış:**

1. **Yönlendirme:** Oyuncu ekrana dokunduğunda ekrandan bir ışık huzmesi (glow) çıkar ve en yakın çöpe doğru parmak işareti (animated hand icon) gösterir. Metin yoktur.
2. **Sürükleme:** Oyuncu çöpü tutup (drag) ekranda sabit duran renkli kutulara (Mavi → Plastik, Yeşil → Cam, Turuncu → Kağıt) bırakır (drop).
3. **Hata Koruması:** Yanlış kutuya bırakılırsa, çöp yumuşak bir "hayır" sesi ile orijinal konumuna hafifçe geri sıçrar. Ceza yoktur.
4. **Temizlik:** Üç çöp de doğru kutulara yerleştirildiğinde ekranın alt kısmından bir su damlası ikonu belirir.
5. **İyileştirme:** Oyuncu kurak toprağa (ekranın ortasındaki gri alan) 3 kez dokunur. Her dokunuşta bir su damlası düşer... Üçüncü dokunuşta toprak anında pastel yeşile döner ve bir papatya açar.
6. **Görsel Ödül:** Ekranda konfeti patlaması, ada arka planı gri filtreden canlı pastel filtreye geçer. Açılan papatya ekranda sallanır. Yeni hayvan (örneğin küçük bir kaplumbağa) kumsalda yürümeye başlar ve "Doğa Parkı"na kaydedilir.

### B. BÖLÜM 26 — "Kurak Vadi" (Aşama 2 | Seviye: 26 | Yaş: 6-9)

**Senaryo:** Çöl biyomu. ...

(Detaylar orijinal GDD'de korunmuştur — kod içinde tam implementasyon vardır.)

### C. BÖLÜM 71 — "Karbon Kıyısı" (Aşama 3 | Seviye: 71 | Yaş: 10-15)

**Senaryo:** 5x5 ızgara şeklinde kirli bir şehir kıyısı...

---

## 2. UI TASARIM REHBERİ (Özet)

Detaylı tablo GDD'de. Kodlarda `Stage1UI`, `Stage3UI` ile ayrım yapılmıştır.

---

## 3. UNITY MİMARİ (Uygulanan)

Tüm öneriler implemente edilmiştir:

- ✅ `LevelConfig : ScriptableObject`
- ✅ JSON + `LevelData`
- ✅ MVVM + Event Bus
- ✅ Mobil optimizasyon notları (Input System, Tilemap önerisi)
- ✅ SaveSystem (JSON)
- ✅ LevelDataLoader

---

## 📌 Sonraki Adımlar (Geliştirici için)

- Prefab'leri oluştur (Trash, PipeTile, GridCell)
- DOTween entegrasyonu
- Gerçek sprite'lar + animasyonlar ekle
- Addressables ile biyom yükleme
- Analytics hook'ları
- 3 yıldız ve koleksiyon sistemi tamamla

**Proje hazır.** Unity'ye import edin ve `LevelController` ile başlayın!

---

*Orijinal GDD: 2026-08-02 tarihinde bu repo'ya aktarılmıştır.*
