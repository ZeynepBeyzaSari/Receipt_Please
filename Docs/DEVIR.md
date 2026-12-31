# Ekip devir defteri

En yeni kayıt üstte. Her kayıt yazıldığı andaki gözlemdir. Güncel durum için Git'i ve [teknik haritayı](MIMARI.md) kontrol edin.

**Kayıt şablonu** — YYYY-AA-GG · dal · başlangıç HEAD · kısa konu

- Değişiklik ve gerekçe — hangi davranış değişti, hangi dosyalarda?
- Etki — Inspector, kayıt uyumu, bağlı sistemler ve varsa ekip kararı.
- Doğrulama — yapılan kontrol, sonuç ve denenmeyenler.
- Devam — açık risk, sonraki somut kontrol veya tamamlandı.

## 2026-12-31 · main · 9dd3f2f · Tilki müdür eğitimi

- Önceki nottaki taslak GameScene2 içinde bağlandı. TutorialManager ve TutorialParlamaEfekti, değişen oyun scriptleri, FoxTraining.asset ve yeni dosyaların .meta eşleri birlikte paylaşılmalı. MainMenu değişmedi. Ekip tercihi gereği commit geliştiriciye ait.
- 15 adım, gerçek kimlik karşılaştırması, FOX24 sorgusu, soru, tek ürün seçimi ve deneme satışı eklendi. Ayrıntılar Docs/MIMARI.md içinde.
- Unity 6000.3.10f1 geçici kopyasında ayrı kayıt dosyasıyla otomatik Play Mode testi geçti. Erken güç, yanlış kod, saat, evrak, soru, raf, satış, stok ve para, gün başlangıcı ve yeniden yükleme kontrol edildi. 4:3 ekranda iki sekme dışarı taşıyordu. Eğitim boyunca kamera düzeltildi, hedeflerin raycast kontrolü geçti.
- Açık kontrol olarak gerçek ekran ve fare ile MainMenu imzasından itibaren balon taşması, animasyon görünümü ve farklı çözünürlükler denenmeli. Eğitimden sonra özgün kamera geri gelir. Dar ekranda normal oyun için aynı risk sürüyor. Test kopyasının Unity Editor SearchDatabase başlangıcında indeks hatası kaydedildi, oyun testi tamamlandı.

## 2026-12-31 · main · 9dd3f2f · Ortak hafızanın kurulması

- Kök AGENTS.md görev başı ve sonu kurallarını, Docs/MIMARI.md teknik ilişkileri, bu dosya devir akışını içeriyor. Bu kurulum oyun dosyalarını değiştirmiyor.
- Başlangıçta yerel main ve son bilinen origin/main aynıydı. Ağdan yenileme yapılmadı. 124 commit incelendi. Son commit PC saatini GameScene2 ve TimeManager üzerinde değiştirdi.
- **Yalnızca kurulumun yapıldığı bilgisayarda gözlenen, commit dışı çalışma** — Assets/Scripts altında CustomerManager, DialogueManager, ParaVeIlacManager, RafIlaci, SaveManager, TabController ve TimeManager değişmişti. TutorialManager.cs ve TutorialParlamaEfekti.cs ile iki .meta dosyası izlenmiyordu. Bunlar kurulumun parçası değil. Bu dosyalar diğer klonda yoksa eksik olduklarını varsayarak yeniden oluşturmayın.
- Yerel taslak müdür senaryosu, beklenen eylemler, nesne vurgulama, soru ve satış akışı, mesai durdurma, geçici reçete izni, para ve stok yedeği içeriyor. SaveManager taslağı tutorialTamamlandi alanını ekliyor ve 1. günden sonraki kayıtları tamamlanmış sayıyor.
- Statik kontrolde iki yeni scriptin GUID'leri etkin build sahnelerinde veya Assets/Prefabs içinde görülmedi. Çalışma anında eklenebilen bileşenler için bu tek başına hata kanıtı değildir. Unity ve Play Mode çalıştırılmadı.
- Devam edecek kişi önce güncel dalda taslağın durumunu kontrol etsin. Tutorial görevi alınırsa sahnedeki yönetici, adım listesi ve olay bağlarını doğrulasın. Yeni oyun, atlama, normal bitirme ve eski kayıt yüklemede ilk müşterinin tek kez geldiğini, para ve stokların geri yüklendiğini kontrol etsin.

## GitHub Desktop ile paylaşım

1. İlk kurulumda yalnızca AGENTS.md, Docs/MIMARI.md ve Docs/DEVIR.md dosyalarını seçin. Tutorial çalışmasını ayrı tutun.
2. Paylaşmaya karar verdiğinizde seçili dosyaları commit edin ve Push origin kullanın. Sonraki görevlerde ilgili devir notunu işin dosyalarıyla birlikte seçin.
3. Diğer bilgisayarda doğru dalda Fetch origin yapın. Yerel işleri koruyarak Pull origin ile güncelleyin. Özellik dalındaki işin main'e ulaşması için dalın birleştirilmesi gerekir.
4. Her iki bilgisayarda Codex'i depo kökünde yeni bir görevle başlatın. Bu kurallar görev sırasında uygulanır. Arka planda çalışan bir eşitleme servisi yoktur.
