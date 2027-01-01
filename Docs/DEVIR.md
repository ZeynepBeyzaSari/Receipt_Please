# Ekip devir defteri

En yeni kayıt üstte. Her kayıt yazıldığı andaki gözlemdir. Güncel durum için Git'i ve [teknik haritayı](MIMARI.md) kontrol edin.

**Kayıt şablonu** — YYYY-AA-GG · dal · başlangıç HEAD · kısa konu

- Değişiklik ve gerekçe — hangi davranış değişti, hangi dosyalarda?
- Etki — Inspector, kayıt uyumu, bağlı sistemler ve varsa ekip kararı.
- Doğrulama — yapılan kontrol, sonuç ve denenmeyenler.
- Devam — açık risk, sonraki somut kontrol veya tamamlandı.

## 2027-01-01 · main · cc74f1a · Pull sonrası kontrol ve Trello özeti

- 31 Aralık–1 Ocak aralığında iki geliştiricinin dokuz commit'i incelendi. Aşağıdaki özet panoya aktarılmak için hazırlandı. Kartlarla eşleştirilmeden tamamlandı sayılmamalı.
- **Eklenenler · Zeynep** — Tilki müdürle 15 adımlık İngilizce eğitim, sarı yönlendirmeler, kimlik karşılaştırması, FOX24 sorgusu, soru ve deneme satışı. Eğitimden sonra para ve stok geri yükleniyor, ilk müşteri geliyor. Ortak proje belgeleri eklendi.
- **Eklenenler · Şule Hilal** — Müdür görselleri, PC saati ve tarihi, güç tuşuyla duraklatma, Shift ile ek adet seçimi, dört doktorlu izin ekranı, eksik diyaloglar, erken gün bitirme, yeniden başlatma onayı, yedek kayıt ve kayıt hatası uyarısı.
- **Çözüldü için adaylar** — Evrak tesliminden önce satış engellendi. Tablet sabitlendi ve çift tıklamayla açılıyor. Güç düğmesinin tablet ve gün sonu ekranlarını örtmesi, reçete imleci, eksik raf kayıtları ve reçete görseli eşleşmeleri düzenlendi. Bu maddelerin tamamı yeni build üzerinde tek tek denenmedi.
- **Yeni doğrulama** — İzole Unity 6000.3.10f1 Play Mode testinde 15 adım, erken güç, yanlış reçete kodu, saat, ilk müşteri, satış kilidi, duraklatma/devam ve 36 stok girdisi geçti. Test verileri ayrı dosyalardaydı. Editörün SearchDatabase indeks hatası yine görüldü. Gerçek fare, görsel yerleşim ve dağıtılan build denenmedi.
- **Açık hata** — Eğitimde PC açıldıktan sonra kimlik adımında güç düğmesiyle duraklatın. Time.timeScale sıfırken müdürün sprite kareleri değişmeye devam ediyor. İkinci Play Mode turunda doğrulandı. TutorialManager.TilkiyiOynat içinde WaitForSecondsRealtime kullanılıyor. Bu incelemede oyun koduna müdahale edilmedi.

## 2027-01-01 · main · c2eb835 · Üç günlük oyun akışı ve son sahne düzenlemeleri

- Güncel durum önceki kayıtların önüne geçer. [Teknik haritadaki müşteri ve reçete tablosu](MIMARI.md#müşteri-ve-reçete-tablosu) 14 senaryoyu satış kararı, kod, doktor ve ilaçlarla eşleştirir. Bu devir güncellemesinde yalnız belgeler değişti.
- Restart onayında YES kaydı, yedekleri, ismi ve imzayı temizleyip sözleşmeyi açar. NO korur. Oyun içi Main Menu onaysız döner, kayıt silmez. Gün ortasında çıkınca gün başından başlanır. Save Failed yazma hatasını bildirir.
- Otomatik müşteri sırası korunur. Space ile çağrı yok. Raf ve masa düğmeleri evrak teslimi ve diyalog kapanışından sonra açılır. Sistem arızası seçeneği evraksız ret yoludur. Son müşteri çıkınca End Day Early isteğe bağlıdır. İki kapanış yolu aynı satış kilidi ve raporu kullanır.
- PC reçete listesinin yedi doktor ve belirti metni tamamlandı. Üçüncü gün boğa için ilac24 ve timsahın LuE4vK reçetesinde ilac8 görseli düzeltildi. Önceki görsel uyuşmazlığı kapandı. İzin ekranında dört doktor var. Arthur Moss dördüncü referans ve ikinci gün bukalemun reçetesinin doktoru.
- GameScene2 içinde txt_Dr.Name ve txt_IllnessName genişletildi, fontlar 0.30 ve 0.24 oldu. ImageFon ve üç MedicineImage yeniden yerleştirildi. money ve money_update taşındı, fontlar 0.45 ve 0.30 oldu. Editörde page_reçete açık, page_izin kapalı. Çalışırken TabController gün kilitlerini uygular. MainMenu içindeki Txt_Maddeler konumu, yüksekliği ve imza öncesi boşluk ayarlandı.
- Önceki izole Unity testleri aşağıdaki kayıtlarda. Bu turda kaynak incelemesiyle 14/14 reçete kalemi fiyat listesindeki sprite referansıyla eşleşti. Yeni Play Mode testi yapılmadı. Uzun belirtileri, üç görselin oranlarını (Preserve Aspect kapalı), ceza yazısını ve sözleşme metnini farklı çözünürlüklerde kontrol edin. Bunlar doğrulanmış hata değil, açık görsel kontroller.

## 2027-01-01 · main · f5f6251 · Restart ile yeni oyun

- SozlesmeManager ve OyunPenceresi içinde Restart onayı güncellendi. YES ilerlemeyi, yedekleri, adı ve imzayı siler ve sözleşmeyi yeniden açar. NO mevcut oyunu korur. Oyun içi Main Menu onaysız ve sıfırlamasız kalır.
- İzole Unity Play Mode testinde ayrı dosya ve PlayerPrefs anahtarlarıyla onay, iptal, sıfırlama, boş sözleşme ve imzadan sonra ilk güne geçiş doğrulandı. Silme hatası denenmedi.

## 2027-01-01 · main · f5f6251 · Belge teslimi ve diyalogdan ret

- Önceki notta bekleyen satış izni uygulandı. CustomerManager normal müşteride belge teslimi ve diyalog kapanışına kadar rafı, SAT ve SATMA işlemlerini kilitler. Sistem arızası seçeneği belgeler olmadan mevcut ret kaydını kullanır. Sahne ve diyalog verileri bu görevde değişmedi.
- İzole Play Mode turunda üç günün 14 müşterisinin her iki diyalog yolu, otomatik geçiş, erken bitirme ve bir doğru satış dahil 118 kontrol geçti. Gerçek fareyle ve eğitimle yeniden denenmedi.

## 2027-01-01 · main · f5f6251 · Gün sonu, menü ve İngilizce arayüz

- CustomerManager içindeki aktif Space çağrısı kaldırıldı. Son müşterinin çıkışından sonra isteğe bağlı End Day Early, normal bitişle ortak satış kilidini kullanır. Belgelerden önceki satış kuralı değişmedi.
- OyunPenceresi.cs ve .meta yeni. Restart ve Main Menu onaylı dönüş yapar. YES kayıt silmez. Save Failed yazma sorununda açılır. CustomerAnimation.cs ve .meta birlikte CustomerAnimasyon adına taşındı. GitHub Desktop içinde iki tarafı da paylaşın.
- İki aktif sahne, RedReceipt ve arayüz scriptleri birlikte paylaşılmalı. Production Date etiketi değişti. PC kaynak verileri, eğitim, üçüncü gün postası, ilaç ayarları ve -0 TL korunuyor.
- İzole Unity testinde ikinci gün beş otomatik geliş, son ayrılış, rapor, sonraki gün, normal kapanış, seçim temizliği, kilitli geçici dosyada kayıt koruması, menü ve duraklatma geçti. Yeni UI düğmelerinin raycast testi çizim sonrası geçti. Editor SearchDatabase hatası devam ediyor.
- Devam için farklı ekran oranlarında görsel kontrol yapın. Belge tesliminde satış açılması henüz onaylanmadı.

## 2026-12-31 · main · 68ac0db · PC tarihi

- GameScene2 içindeki PC_TarihText, TimeManager.pcTarihText alanına bağlandı. İlk gün 1.02.2089. Masa takvimi, kayıt biçimi ve reçete tarihleri korundu.
- İzole Unity Play Mode testinde 2. gün kaydı, 3. güne geçiş, ay ve yıl dönüşleri geçti. 1920×1080 görüntüde tek ve çift haneli günler saat üstüne sığdı. Editörün SearchDatabase hatası testleri engellemedi.
- Tavuk reçetesi 02.02.2089, yani üçüncü günden bir gün önce. Geçerlilik kuralı eklenmedi.

## 2026-12-31 · main · 68ac0db · Gün sonu güç düğmesi

- GucKatmani.cs gün sonu ana paneli görünürken güç düğmesini gizler ve tıklamayı engeller. Sahne ve prefablar değiştirilmedi.
- İzole Play Mode testinde rapor, market, posta, sonraki gün düğmenin geri gelmesi, başlatma, duraklatma ve devam geçti. Görsel kontrol gerçek ekranda yapılmadı.

## 2026-12-31 · main · 68ac0db · Üçüncü gün izin referansı

- GameScene2 içinde yalnızca page_izin düzenlendi. IzinReferansSayfasi.cs ile IzinPenceresi.asset ve iki .meta eşi birlikte paylaşılmalı. Önceden yerelde yeniden adlandırılmış üç imza ve iki mühür kendi .meta dosyalarıyla korunmalı. Müşteri ve gün kuralları değişmedi.
- Amblem ve geçerli mühür sabit. Victor Crane ve Clara Reed geçerli kırmızı reçetelerden, Marcus Finch imza üzerindeki addan ve geliştirici onayından doğrulandı. Hatalı reçetedeki Clara Reed ve Marcus Finch eşleşmesi referansa taşınmadı.
- Unity 6000.3.10f1 ayrı kopyada 14 kontrol geçti. Gün kilidi, okların raycast ve UnityEvent bağlantıları, sayfa döngüsü, üç eşleşme, yeniden açma, kimlik sayacı bağımsızlığı ve izin sayfası referansları doğrulandı. Üç Unity önizlemesi incelendi. Editor SearchDatabase indeks hatası tekrar görüldü. Fiziksel fare ve hedef çözünürlüklerde kontrol açık.

## 2026-12-31 · main · c5adf5f · Tablet üzerindeki güç düğmesi

- GucKatmani.cs tablet açıkken güç düğmesini gizler ve tıklamaları engeller. Tablet kapanınca görünürlük ve etkileşim geri gelir. Sahne değişmedi.
- İzole Play Mode testinde iki açma/kapama döngüsü, raycast, duraklatma ve devam geçti. Fiziksel fareyle görsel kontrol yapılmadı.

## 2026-12-31 · main · c5adf5f · Sabit tablet ve TMP imleç düzeltmesi

- GameScene2 içindeki Ipad konumu geliştiricinin ayarladığı yerde korundu. Pasif DraggableItem sağ tık taramasında bulunup ikinci tıklamada ölçeği sıfırlıyordu. Yalnızca tablet üzerindeki bileşen kaldırıldı. TabletController çift sol tıklama alır, TabletCanvas etkin ve panel kapalı başlar.
- ReceteSorguManager.Start içindeki boyutlandırma kaldırıldı. Ölçüler ve caret GameScene2 içine taşındı. Sahne ve iki script birlikte paylaşılmalı.
- İzole Play Mode testinde tek ve çift sol tık, sağ tık, sürükleme, duraklatma, yanıp sönme ve tekrarlı sekme geçişi denendi. Caret hatası görülmedi. SearchDatabase hatası sürüyor. 640×480 normal kamerada tablet merkezi ekran dışında kaldı, test kopyasında kamera geçici genişletildi. Gerçek fare ve hedef çözünürlükte kontrol açık.

## 2026-12-31 · main · c5adf5f · Evrak katmanı ve reçete imleci

- GucKatmani.cs evrak varken düğmeyi PC katmanına döndürür, kapalı bölgeye tıklamayı filtreler. ReceteSorguManager.cs içindeki sıfır genişlik ve saydam imleç düzeltildi. GameScene2 içindeki mevcut düğme katmanı değişikliği geliştiriciye ait.
- İzole Unity Play Mode son turunda sekiz kontrol geçti. Kimlik ve reçete örtüşmesi, düğmeye yeniden erişim, kapalı ve testte açılan TabletCanvas, duraklatma ve FOX24 imlecinin yanıp sönmesi doğrulandı. Editor SearchDatabase hatası devam ediyor. Gerçek ekranda görsel kontrol açık.

## 2026-12-31 · main · c5adf5f · Eski eğitim akışına dönüş

- TutorialManager.cs HEAD ile birebir aynı. PCPowerController eğitim öncesi kilidi açar, erken güç tıklamasını yok sayar. PC açma adımı tekrar oyuncuya ait.
- Ayrı Play Mode kopyasında otomatik giriş, erken güç, PC adımı, ilerleme, atlama sonrası mesai, duraklatma ve devam geçti. Editor SearchDatabase hatası tekrar görüldü.
- Tam eğitim denenmedi. Eski WaitForSecondsRealtime nedeniyle müdürün sprite kareleri duraklatmada ilerleyebilir.

## 2026-12-31 · main · c5adf5f · Güç düğmesi, satış, kayıt ve tablet

- PCPowerController, GucKatmani ve .meta, CustomerAnimation, CustomerClickHandler, DragableItem, TabletController, TutorialManager ve TutorialParlamaEfekti birlikte çalışır. İlk güç tıklaması eğitim veya mesaiyi başlatır. Eğitimde PC açma adımı otomatik geçilir. Aynı düğme duraklatır ve devam ettirir. Panel ve saydam giriş engeli çalışma anında oluşur.
- RafIlaci içinde Shift + sol tık ek adet ayırır, normal sol tık seçimi iptal eder. SAT doğru ve yanlış satışta tüketir. SATMA para ve stok değiştirmez. CustomerManager değişmedi. TabletIlacBilgileri.cs ve .meta aynı GUID ile yeniden adlandırıldı. Tablet reçete sorgusu kapsam dışı, soğutucu konusu geliştirici tarafından çözüldü.
- SaveManager ve ParaVeIlacManager gün başı kaydına fiyat listesi dışındaki dokuz rafı dahil eder. Geçici dosya, doğrulama, atomik değiştirme ve yedekten kurtarma eklendi. Gün ortası kayıt yok. Eski JSON okunur.
- Unity 6000.3.10f1 ayrı proje ve ayrı kayıt ile otomatik Play Mode kontrolleri geçti. İlk güç, eğitim başlangıcı ve atlama, hareket, diyalog, tablet, seçim, 10 saniye bekleme, zaman ölçeği, doğru/yanlış/ret, tekrarlı tıklama, adet sınırı, gün ortası ve gün geçişi sonrası sahne yükleme, 36 stok, eski/boş/bozuk JSON ve yedek denendi. GameScene2 kayıp script taraması, iki tablet olayı ve 640×480 panel ölçüleri de geçti. Editor SearchDatabase indeks hatası testleri durdurmadı.
- Açık kontroller gerçek fare ve Shift, sesin işitsel devamı, tüm eğitim ve farklı ekran oranlarında panelin görsel uyumu. CustomerManager ayrıştırması onay bekliyor.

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
