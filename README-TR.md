# LabKit — SCP:SL LabAPI İçin Temel Yardımcı Kütüphane

[![NuGet](https://img.shields.io/badge/nuget-v1.0.0-blue.svg)](https://www.nuget.org/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

**[English](README.md)** | **[Türkçe](README-TR.md)** | **[Русский](README-RU.md)**

LabKit, **SCP: Secret Laboratory LabAPI** eklenti geliştiricileri için sıfırdan hazırlanmış, yüksek performanslı ve modüler bir yardımcı kütüphanedir. Tekrarlayan kod kalabalığını ortadan kaldırır; HUD ekranları, hasar boru hattı, konumsal 3D ses, telsiz kanalları, alan tetikleyicileri, oda dönüşümleri ve görsel parçacık efektleri için hazır çözümler sunar.

---

## Öne Çıkan Modüller (41 Modül — 57 Kaynak Dosya)

| Modül | Namespace | Açıklama |
| :--- | :--- | :--- |
| **Görsel Parçacıklar** | `LabKit.Visuals` | Zehirli gaz, EMP şok dalgası, kıvılcım ve oyuncuya bağlı efektler |
| **Bölge & Alan Takibi** | `LabKit.Zones` | 3D Küre ve Kutu alanlar, odaya/bölgeye giriş-çıkış olayları |
| **Telsiz Frekans Motoru** | `LabKit.Radio` | Telsiz kanalları (100.0-109.9), şifreleme ve mesafe bazlı cızırtı/bozulma |
| **Yetenek & Cooldown** | `LabKit.Abilities` | Bekleme süreleri, çoklu şarj hakları ve tuş tetikleyici yönetimi |
| **Oda Dönüşümü & Işık** | `LabKit.World` | Acil durum/anomali ışıkları, karartma ve odaya göreceli 3D obje dizilimi |
| **Çok Satırlı HUD Akışı** | `LabKit.UI` | Süreli, menzil filtreli ve titreşimsiz sohbet/feed katmanı |
| **Durum Çubuğu & TPS** | `LabKit.UI` | Dinamik renkli TPS, özel can barları ve oyuncu durum çubuğu |
| **Metin Güvenliği** | `LabKit.UI` | Rich Text exploit önleyici, etiket temizleyici ve kırpıcı |
| **Overlay Motoru** | `LabKit.Display` | Öncelik sıralı, titreşimsiz TMP element yerleşim ve render motoru |
| **CASSIE Kuyruğu** | `LabKit.Audio` | Çakışma önleyici süre tahminli anons kuyruğu ve NATO fonetikleri |
| **3D Konumsal Ses** | `LabKit.SpatialAudio` | Oyuncu, dummy veya dünyaya bağlı 3D ses tanımlayıcıları |
| **Hasar Boru Hattı** | `LabKit.Damage` | Zincirleme hasar çarpanları (zırh, direnç, SCP hasar katsayısı) |
| **Round Senaryo Motoru** | `LabKit.Scenario` | Round saatine bağlı tetikleyici ve periyodik olay planlayıcı |
| **Zar & Ganimet Tablosu** | `LabKit.Loot` | Zar notasyonu çözümleyici (`2d6+3`), ağırlıklı ganimet tabloları |
| **Oyuncu Etiketleri** | `LabKit.Tags` | Öncelik sıralı, süreli ve renkli TMP oyuncu isim etiketleri |
| **Round İstatistikleri** | `LabKit.RoundStats` | Round bazlı kill, hasar, mesafe ve liderlik sıralaması |
| **Spawn Dalgası** | `LabKit.Spawning` | Ağırlıklı ve garantili rol bazlı özel takviye dalgası oluşturucu |
| **Güvenli Depolama** | `LabKit.Storage` | Çökme korumalı atomic JSON dosya okuyucu/yazıcı |
| **Güvenli Sayaçlar** | `LabKit.Timing` | İptal edilebilir asenkron sayaçlar ve lock-free spam engelleyici |

---

## Kurulum (NuGet)

```xml
<PackageReference Include="LabApi.LabKit" Version="1.0.0" />
```

Veya derlenen `LabKit.dll` dosyasını doğrudan sunucunun `dependencies/` klasörüne atabilirsiniz.

---

## Hızlı Kullanım Örnekleri

### Parçacık Efekti (Zehirli Gaz)

```csharp
var gaz = ParticleDescriptor.CreateToxicGas("gaz_hcr", odaMerkezi, radius: 8f, duration: 15f);
ParticleManager.Instance.Spawn(gaz);
```

### Yakınlık Filtreli HUD Sohbeti

```csharp
StackedHudFeed.Instance.Push(
    senderId: player.UserId,
    senderName: player.Nickname,
    content: TextSanitizer.EscapeTags(mesajMetni),
    category: "TELSIZ",
    colorHex: "#00FFCC",
    durationSeconds: 5f,
    worldPosition: player.Position);
```

### Telsiz Sinyal Bozulması

```csharp
var tx = new RadioTransmission(gonderen.UserId, gonderen.Nickname, 104.5f, "Ağır hücrede ihlal var!", gonderen.Position);
string duyulan = RadioManager.Instance.ProcessTransmissionForReceiver(tx, alici.Position);
```

---

## Lisans
MIT
