# Recipe Please — teknik harita

31 Aralık 2026 · Referans main / c5adf5f ve güç, stok, kayıt güncellemesi. Git geçmişi, C# kaynakları, Unity YAML, .meta GUID'leri ve paket bildirimi üzerinden statik inceleme. [Devir defteri](DEVIR.md) test sonuçlarını içerir. Aşağıdaki kontroller Play Mode sonucu değildir.

## Proje düzeni

- Unity 6000.3.10f1. ProjectSettings/ProjectVersion.txt sürümü, ProjectSettings/EditorBuildSettings.asset etkin sahneleri belirler. Packages/manifest.json içinde URP 17.3.0, Input System 1.18.0 ve uGUI 2.0.0 var.
- Assets/Scenes içinde build sırası MainMenu → GameScene2. GameScene, TakvimVeSaat ve masaustu bu listede yok. Yeni bir davranışın hangi sahnede kullanıldığını önce doğrulayın.
- Assets/Scripts altında referans commit'te 40 C# dosyası var. İzin referans sayfasıyla birlikte 41 oluyor. Bazı dosyalarda eski sınıflar çok satırlı yorumlarda duruyor. Metin aramasındaki ilk eşleşmenin çalışan kod olduğunu varsaymayın.
- Assets/Editor/CalendarClockBuilder.cs editörde Tools/Takvim ve Saati Olustur menüsünü sağlar. Assets/Settings, Material, Sprites, Sounds ve TextMesh Pro görsel, ses ve render kaynaklarını barındırır. InputSystem_Actions.inputactions giriş tanımlarını içerir.
- Assets/Dialogues altında 65 .asset dosyası, Assets/Prefabs altında 10 prefab var. Bir bileşeni izlemek için scriptin .meta GUID'ini sahne ve prefabların m_Script alanlarında arayın. Sahne içi fileID ile nesneyi bulun. Butonlarda m_MethodName yanında kodla eklenen AddListener çağrılarını da kontrol edin.

## Oyuncunun bir günü

### 1. Menü ve kayıt

MainMenu sahnesindeki kalıcı buton bağları SozlesmeManager.SozlesmeyiAc ve YenidenBaslatSozlesmeAc yöntemlerine gider. MainMenuManager seçenekler ve çıkış işlevlerini de taşır. İmza ve isim PlayerPrefs içinde SozlesmeImzalandi ve OyuncuAdi anahtarlarında tutulur. İmzalanmış sözleşme oyun sahnesine geçişi sağlar. Yalnızca Restart, OyunPenceresi.Restart onayını açar. YES, SozlesmeManager.YeniOyunuBaslat üzerinden ana kaydı, .tmp ve .bak dosyalarını, imzayı ve ismi temizleyip boş sözleşmeyi açar. NO ilerlemeyi korur. MainMenuManager içindeki eski silme metotlarını bu düğmelere bağlamayın.

GameScene2 içinde SaveManager.Start → KayitVarsaYukle, Application.persistentDataPath altındaki eczane_save.json dosyasını JsonUtility ile okur. OyunKayitVerisi gün, para, ilaç stokları ve tutorialTamamlandi bilgisini taşır. ParaVeIlacManager.KayitliVerileriYukle ardından TimeManager.KayitliGunuYukle çalışır. Gün içi müşteri sırası, açık evraklar ve geçen süre tasarım gereği kaydedilmez. Yeniden giriş gün başına döner. Kayıt 27 fiyatlı ürün ve 9 ek rafın stoklarını içerir. JSON önce .tmp dosyasına yazılır ve doğrulanır. Ana dosya geçersizse sırasıyla .tmp ve .bak denenir. Eski kayıtlarda bulunmayan raflar sahne değerleriyle başlar. MainMenuyeDon onaysız ana menüye döner. Menüye dönüş kayıt yazmaz. Yazma hatasında OyunPenceresi.KayitHatasi tek bir uyarı gösterir.

### İlk açılışta tilki eğitimi

GameScene2 kökündeki TutorialManager, DefaultExecutionOrder(100) sayesinde normal Start ve kayıt yükleme sonrasında çalışır. İlk gün eğitim tamamlanmamışsa müdür otomatik gelir. Güç düğmesi bilgisayarı açma adımında kullanılabilir. 15 adım korunur. MainMenu sahnesinden ayrıca çağırmayın. Eski birinci gün kayıtlarında tamamlanma alanı yoksa eğitim bir kez görünür.

- Inspector → TutorialManager → Adimlar listesi 15 İngilizce adım içerir. BeklenenEylem değerleri sahnede sayı olarak saklanır. Yeni enum üyelerini sona ekleyin. Diyalogdaki {isim} sözleşmeden gelir. Soru cevabı Assets/Dialogues/FoxTraining.asset içindedir.
- Müdürün geçici PC kaydı ve FOX24 reçetesi çalışma anında eklenir. KimlikDogrula eşleşme, ReceteSorgula doğru kayıt gerektirir. DenemeRafi, beklenenIlacAdi ve denemeRecetesi aynı ürünü (ilac20) göstermeli.
- Konuşma, göz kırpma, sağa ve aşağı işaret kareleri Tilki_Pikselli_V2 paketinden gelir. Özel Animator atanırsa kare oynatımı devreden çıkar. TutorialParlamaEfekti UI ve SpriteRenderer hedeflerini vurgular.
- TimeManager eğitimde mesaiyi dondurur. PC açıldıktan sonra güç düğmesi duraklatır. Müdürün gerçek zamanlı sprite kareleri duraklatmada ilerleyebilir. Müdür çıkarken geçici kayıtlar temizlenir. Para, stok, kamera ve sekme kilitleri geri alınır. SaveManager tamamlanmayı kaydeder ve PC açıksa ilk gerçek müşteri çağrılır. Eğitim satışı gün sonu istatistiklerine girmez.

### 2. PC, mesai ve kilitler

PCPowerController her gün WaitingToStart durumunda bekler. GucKatmani masada evrak varken düğmeyi PC Canvas içinde, evrakların arkasında tutar. GucEvrakFiltresi evrak altına tıklamayı engeller. Bekleme kilidinde ve duraklatmada güç düğmesi üst katmanda kalır. Oyun sırasında tablet veya gün sonu ana paneli açıkken güç düğmesi CanvasGroup ile gizlenir ve tıklama almaz. Panel kapandığında yeniden etkinleşir. Playing ve Paused arasında geçerken ölçek, ses ve UI gezinmesi saklanıp geri yüklenir. GirdiKilitli doğrudan fare girdilerini engeller. PcAc eğitim gerekmiyorsa günün ilk açılışında TimeManager.MesaiyiBaslat ve CustomerManager.IlkMusteriyiGetir çağrılarını yapar. Tekrar açılışta ilk müşteri yinelenmemeli. TimeManager hem masa hem PC saatini günceller. YeniGunuBaslat, PC_TarihText üzerinde 1 Şubat 2089 başlangıcına mevcutGun - 1 gün ekleyerek tarihi d.MM.yyyy biçiminde gösterir. Masa takvimi oyun gününü gösterir. Yeni gün PC durumunu, sekmeleri, müşteri programını ve ilaç kilitlerini etkiler. CursorManager ve PcImlecAlani imleç geçişini yönetir.

| GameScene2 içinde saklanan ayar | Değer |
|---|---|
| Mesai | 09.00–18.00, gerçek süresi 4 dakika. Kod varsayılanı 5 dakika |
| Başlangıç parası / yanlış satış cezası | 100 / 50 |
| TabController | Kimlik başlangıçta, reçete 2., izin 3., imza 5. gün |
| Soğutucu | Ekip tarafından düzeltildi. Ayarlar geliştiriciye ait. |



### 3. Müşteri, konuşma ve belge inceleme

CustomerManager.gunlukMusteriListeleri gün numarası eksi bir ile seçilir. GameScene2 içinde 1. gün 4, 2. ve 3. gün beşer senaryo var. İlk gün zürafa ile başlıyor. Daha ileri günlerde açılan özellikler var ancak 4. gün için müşteri listesi görünmüyor. Yeni gün eklerken senaryo, posta ve kilit takvimlerini birlikte inceleyin.

- MusteriSenaryosu satış izni, evrak türü, görsel, kimlik, reçete ve özel soruları bağlar. CustomerAnimasyon geliş, konuşma ve gidişi, CustomerClickHandler oyuncu tıklamasını yönetir.
- DialogueManager, DialogueNode ScriptableObject verilerindeki npcText, choices, nextNode ve autoNextNode alanlarını işler. EvrakFirlat ve MusteriyiGonder metinleri eylem tetikler. Seçenekteki musteriyiGonder alanı da çıkışı etkiler. Yeni diyalogda otomatik geçiş ve soru dönüşünü deneyin.
- Normal müşteride raf seçimi ve SAT/SATMA gelişte kapanır. DiyalogKapandiBildir, BelgelerHazir ile kimlik ve senaryonun gerektirdiği reçeteyi kontrol edip satışı bir kez açar. Ek soru kapanırken seçim korunur. SatmaSecildi belge kontrolünden geçer. Diyalogdaki musteriyiGonder ise aynı ret işlemini MusteriyiReddetVeGonder üzerinden doğrudan çağırır. Eğitim ayrı kalır.
- EvraklariMasayaKoy ile oluşturulan ID, Receipt, RedReceipt prefablarında sırasıyla KimlikKarti, ReceteKarti, KirmiziReceteKarti ve ortak DragableItem bulunur. DragableItem taşıma, öne alma ve sağ tıkla boyut değiştirmeyi yönetir. KimlikKarsilastirmaManager masadaki kimliği PC kaydıyla karşılaştırır. Müşteri çıkışında evrak ve karşılaştırma ekranı temizlenir.
- ReceteSorguManager.ReceteGetir PC listesindeki numaraları kenar boşluklarını ve harf büyüklüğünü dikkate almadan eşleştirir. GameScene2 içinde PC > PCcanvas > SorgulamaPaneli > ContentPages > page_reçete üzerindeki receteListesi kaynak veridir. Yedi kaydın doktor ve belirti alanları İngilizce girildi. Eski Türkçe etiketler için görüntüleme sırasında dönüşüm korunuyor. PC reçete alanının iç ölçeği ve imleç ayarları GameScene2 içinde tanımlıdır. TMP imleci oluşturduktan sonra metin kutusunu yeniden boyutlandırmayın. Ipad sabittir ve DraggableItem taşımaz. Physics2DRaycaster ile TabletController çift sol tıklamayı alır. TabletCanvas açık, TabletPanel başlangıçta kapalı kalır. TabletReceteSorgulama sabit 1001 ve 1002 örneklerini kullanır. Tablet reçete sorgusu geliştirme kapsamından çıkarıldı, kodu korunuyor. İlaç bilgileri TabletIlacBilgileri.cs içindedir.

### Müşteri ve reçete tablosu

Bu tablo ekip içi kontrol içindir. Kaynak [GameScene2.unity](../Assets/Scenes/GameScene2.unity) içindeki günlük senaryolar ve PC reçete listesidir. Oyuncuya otomatik karar gösterilmez. İlaç sütunundaki her sayı bir adet ilacı belirtir. Örneğin 8, raftaki `ilac8` kimliğidir. SATMA satırlarında listelenen ilaçlar stoktan düşmez.

| Gün / sıra | Müşteri | Evrak | PC kodu | Doktor | İlaç | Karar ve gerekçe |
|---|---|---|---|---|---|---|
| 1 / 1 | Zürafa · Lucius Longneck | Kimlik | — | — | 20, 21 | SAT |
| 1 / 2 | Timsah · Victor Snapper | Kimlik | — | — | 25 | SATMA · yanlış kişi |
| 1 / 3 | Boğa · Jeff Bull | Kimlik | — | — | 22 | SAT |
| 1 / 4 | Tavuk · Britney Chick | Kimlik | — | — | 21, 23 | SAT |
| 2 / 1 | Bukalemun · Pietro Pascal | Normal | `Tq0nfY8` | Arthur Moss | 3, 1 | SAT |
| 2 / 2 | Kaplumbağa · Joshua Wall | Normal | `LuE4vkI` | — | — | SATMA · fotoğraf ve kayıtsız reçete |
| 2 / 3 | Zürafa · Lucius Longneck | Normal | `hrM7v3` | Marcus Finch | 2 | SATMA · fotoğraf |
| 2 / 4 | Kirpi · John Spikes | Kimlik | — | — | 27 | SAT |
| 2 / 5 | Timsah · Victor Sneaker | Normal | `h34Il9` | Marcus Finch | 5, 4 | SATMA · kimlik numarası ve isim |
| 3 / 1 | Tavuk · Britney Chick | Kırmızı | `pLmc5G` | Victor Crane | 7, 8, 5 | SAT · 02.02.2089 |
| 3 / 2 | Boğa · Jeff Bull | Kimlik | — | — | 24 | SATMA · kimlik numarası ve doğum tarihi |
| 3 / 3 | Kaplumbağa · Joshua Wall | Normal | `MuVWL9t` | Victor Crane | 5, 2 | SAT |
| 3 / 4 | Timsah · Jayce Snapper | Kırmızı | `LuE4vK` | Clara Reed | 8, 5 | SAT · 03.02.2089 |
| 3 / 5 | Kirpi · John Spikes | Kırmızı | `OAr68vM` | Clara Reed | 4, 7 | SATMA · imza uyuşmazlığı ve 02.01.2088 tarihi |

- Normal ve kırmızı satırlarda kimlik de verilir. Türü müşterinin `evrakTipi` belirler. Yalnız kimlik verilen senaryolarda kalmış reçete kodlarını satış eşleştirmesine katmayın. Eğitimdeki `FOX24` ve `ilac20` bu tablonun dışındadır.
- Doğru kararlarda 8 satış, 6 ret ve gün sırasıyla 5, 3, 7 adet tüketim beklenir. Market ve posta hareketleri bu toplama dahil değildir. İkinci gün kaplumbağanın geçersiz kodunu üçüncü gün timsahın geçerli koduyla birleştirmeyin.
- PC'de `doktorAdi` ve `hastaBelirtileri` görünen metinlerdir. `gerekliIlaclar` içindeki `ilacAdi` satışta, `ilacGorseli` ekranda kullanılır. Aynı ID için üç yerde de (raf, fiyat listesi, reçete) sprite GUID ve fileID değerlerini karşılaştırın. Tavuk ve timsahın `ilac8` görseli `medicine3_zeynep_15` olmalı.
- Üçüncü gün PC tarihi 3.02.2089. Kırmızı reçetenin Production Date alanını ve üç günlük geçerliliği oyuncu değerlendirir. Tarih karşılaştırma kodu eklenmedi.
- Üç günün ardından müşteri içeriği henüz planlama aşamasında. Üçüncü gün sonu postası, ilac11 ve ilac12 ayarları ile rapordaki -0 TL bilinçli olarak korunuyor.

### Üçüncü gün izin referansı

GameScene2 içinde page_izin, TabController üzerinden mevcut üçüncü gün kuralıyla açılır. IzinReferansSayfasi üzerindeki doktorlar dizisi sırasıyla Victor Crane, Clara Reed, Marcus Finch ve Arthur Moss gruplarını gösterir. Her grupta Doktor adi (TMP) ve Imza (Image) birlikte düzenlenir. Sayfa gecisi altındaki okların UnityEvent bağlantıları yalnızca bu diziyi dolaşır. İlk açılışta ve tekrar girişte ilk sayfa gösterilir. Müşteri, tarih veya satış verisine erişim yoktur.

IzinPenceresi.asset ortak atlasın 98×71 bölgesine bağlı ayrı Sprite varlığıdır. Icerik - ust kenar aynı atlasın boş kutu kenarını RawImage UV ile taşır. Bu nesneyi koruyun. Kurum amblemi kirmizirecete.png içinden gösterilir. Onay muhru true_onay.png kullanır. Kimlik sayfası oklarının çizimi aynı atlas bölgesinden alınır.

### 4. Karar, stok ve para

RafIlaci tıklamaları masadaki klonları ve statik seciliIlaclar listesini yönetir. CustomerManager.SatButonunaBasildi boş seçim ve açık diyalog gibi durumları kontrol eder. SatisiDegerlendirVeUygula şu verileri kullanır.

- satisYapilabilirMi kararın temelidir. Kimlik karşılaştırması oyuncuya ipucu verir. Ret yolu da senaryodaki satış iznine göre GunSonuManager'a sonuç bildirir.
- SadeceKimlik için recetesizIstenenIlaclar kullanılır. Reçeteli senaryoda kodla ReceteGetir çağrılır. Gerekirse kırmızı reçete verisinden kod alınır.
- Beklenen sayı ve adlar karşılaştırılır. Her eşleşme beklenen listeden bir kez çıkarılır. Raf, reçete kalemi, market ve stok kaydındaki ilaç adlarını birlikte koruyun.
- ParaVeIlacManager kazancı veya cezayı uygular. Değerlendirme dönüşünde RafIlaci.SeciliIlaclariSat stok düşürür. Sol tık seçer veya aynı raftaki seçimi iptal eder. Shift + sol tık stok sınırına kadar bir adet daha ekler. SAT yanlış satışta da stok tüketir ve ceza uygulanır. SATMA yalnızca seçimi temizler ve ret sonucunu kaydeder. Müşteri geçişinde statik seçim kalmamalı.

### 5. Gün sonu

Space ile müşteri çağrılmaz. Son ayrılışta CustomerManager.GunTamamlandi koşulları sağlanırsa End Day Early görünür. TimeManager.MesaiyiBitir normal ve erken kapanışta satışı durdurur ve seçimleri tüketmeden temizler. Normal bitişte önce masadaki panel açılır, erken bitiş doğrudan aynı rapora gider. raporAcildi tekrarları engeller. GunSonuManager.GunuBitirButonunaBasildi ile istatistik → market → posta akışı başlar. MarketSatiri prefabındaki MarketSatiriUI satın almayı ParaVeIlacManager'a iletir. Posta listesinde indeks 0 ikinci güne karşılık gelir. Posta yeni ilaç kilidi açıp hediye stok ekleyebilir. YeniGuneBaslaTiklandi günlük verileri temizler, SonrakiGuneGec çağrısından sonra OyunuKaydet çalışır. Kayıt sırasını değiştirirken sonraki gün numarasını ve satın alınan stokları doğrulayın.

## Diğer scriptler ve değişiklik riski

EnvanterSlotu, ItemDragHandler ve Slot ilgili envanter, Item ve Slot prefablarında bulunur. InventoryController, IlacSurukleme, CalenderClick, CalenderController, MenuController ve PCClick için iki build sahnesi ve Prefabs altında doğrudan script GUID eşleşmesi görülmedi. Diğer sahneleri ve dinamik kullanımı kontrol etmeden bunları silmeyin.

## Git geçmişi ve birlikte çalışma

İlk commit ce11563 (3 Kasım 2026). İlk envanter denemeleri 4f387ef, müşteri sistemi 48459b1, takvim ve saat e97f7c4, PC kilidi 3d7df01, ana menü a8bba8a, diyalog 8f1b134, PC ile gün bağlantısı 17ed2e6, tablet fc93c05 ve cb937ba, sözleşme 61eec83, PC saati 9dd3f2f geçmişi izlemek için başlangıç noktalarıdır.

124 commit boyunca git log --name-only çıktısında GameScene2.unity 76, CustomerManager.cs 16, TimeManager.cs ve DialogueManager.cs sekizer kez geçiyor. En sık ortak düzenleme alanı oyun sahnesi. Örneğin son saat değişikliği hem TimeManager.cs hem GameScene2.unity içeriyor. İki kişi aynı ekran üzerinde çalışırken sahne bağlantılarını kimin yapacağını önceden belirleyin.

## Değişikliğe göre Play Mode kontrolü

- Menü ve kayıt için ayrı test verisiyle ilk imza, devam, gün geçişi ve tekrar yüklemede isim, gün, bakiye ve raf stoklarını karşılaştırın.
- Müşteri için ilk PC açılışı, kapatıp açma, soru, evrak inceleme, doğru satış, hatalı satış ve doğru ret yollarını deneyin. Her işlemde tek sonuç ve sonraki müşteride temiz masa beklenir.
- Gün sonu için süre dolarken açık diyalog, market alışverişi, posta hediyesi, yeni gün ve kilitleri kontrol edin. Inspector'da kayıp script ve boş referansları, Console'da hataları inceleyin.
