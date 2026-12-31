# Recipe Please — ortak çalışma kuralları

Bu depo iki geliştirici tarafından GitHub Desktop ile paylaşılıyor. Her görevde bu dosyayı uygula. Diğer bilgisayarın sohbetlerine, yerel dosyalarına veya yayımlanmamış commit’lerine erişimin olduğunu varsayma. Proje notlarını Türkçe tut.

## Ekip tercihleri

- **Codex hiçbir zaman commit yapmaz.** Commit işlemini geliştirici GitHub Desktop üzerinden yapar. Dosyaları kendiliğinden stage etme ve push yapma.
- Yalnızca MainMenu ve GameScene2 aktif. Diğer üç sahne eski sürüm. Kullanıcı özel olarak istemedikçe inceleme veya değiştirme.
- Yeni oyuncu diyaloglarını ve seçeneklerini İngilizce yaz. Geliştiriciyle Türkçe konuş. Unity işi istendiğinde gerekli Inspector bağlantılarını ve sahne düzenlemelerini de tamamla. Sonuçta nerede ne değiştiğini ve nasıl denenebileceğini adım adım anlat.

## Göreve başlarken

1. Deponun kökünde aşağıdaki salt okunur kontrolleri çalıştır. Başlangıçtaki dalı, HEAD'i, staged, unstaged ve izlenmeyen dosyaları ayırt et. Sistem Git'i macOS'ta Xcode lisansına takılırsa kuruluysa GitHub Desktop içindeki `/Applications/GitHub Desktop.app/Contents/Resources/app/git/bin/git` çalıştırılabilir dosyasını kullan.
   ```sh
   git status --short --branch
   git rev-parse HEAD
   git log --graph --decorate --oneline -15
   git diff --stat
   git diff --cached --stat
   ```
2. Ağ erişimi ve görev kapsamı uygunsa `git fetch origin` ile uzak referansları yenile. Bu işlem çalışma ağacını birleştirmez. Fetch yapılamadıysa son bilinen yerel referansları kullandığını bildir. `git branch -vv` ile takip dalını bul. Varsa `git log --left-right --oneline HEAD...@{upstream}` ve `git diff --stat HEAD...@{upstream}` ile iki yönü incele. Özellik dalında ayrıca origin/main ile karşılaştır. Gelen commit'lerdeki ilgili kod ve notları `git show` ile oku. Gerideysen farkı açıkla. Gelen değişiklik görevle çakışıyorsa üzerine yazmadan önce eşitlemeyi çöz. Kendiliğinden pull, merge veya rebase yapma.
3. [Devir notlarını](Docs/DEVIR.md) ve [teknik haritayı](Docs/MIMARI.md) oku. İlgili yollar için `git log -n 5 --stat -- <yol>`, `git diff -- <yol>` ve `git diff --cached -- <yol>` ile gerçek değişiklikleri incele. İlgili yeni dosyaları ayrıca aç. Eski bir devir notunu mevcut durum sayma. Kod, sahne ve Git ile doğrula.
4. Hangi sistemlerin ve Inspector bağlantılarının etkileneceğini belirle. Kullanıcının mevcut çalışmalarını koru. Aynı dosyada bağımsız değişiklikler varsa yalnızca görevle ilgili bölümü düzenle.

## Unity ve Git sınırları

- İstenen kapsam dışındaki sahne, prefab, paket ve proje ayarlarına dokunma. Unity varlığı ile .meta dosyasını birlikte ele al. GUID'leri koru. Library, Temp, Logs, UserSettings ve üretilen IDE dosyalarını paylaşma.
- GameScene2.unity üzerinde iki kişi çalışacaksa aynı anda düzenlemeyi koordine et. Çakışmada sahnenin bir tarafını topluca seçme. Inspector referanslarını ve UnityEvent bağlarını kontrol et.
- Kullanıcı istemedikçe stage, push, reset, stash, clean veya başkasının değişikliğini geri alma işlemi yapma. Gerçek oyun kaydını silerek test yapma.

## Görevi kapatırken

1. İlgili kontrolleri çalıştır. Başlangıçla son durumu karşılaştır. `git status -sb`, `git diff --check` ve `git diff --cached --check` çalıştır. Yeni dosyaları ayrıca incele. Önceden var olan sorunları kendi değişikliklerinden ayır.
2. Önemli davranış, veri biçimi, teknik karar, sahne bağlantısı, doğrulama sonucu veya yarım kalan iş varsa **aynı görevde** Docs/DEVIR.md başına şablona göre bir kayıt ekle. Kalıcı sistem bilgisi değiştiyse Docs/MIMARI.md'yi de düzelt. Başkasının notunu silme. Çözülen açık işi yeni notta işaretle. Salt soru ve önemsiz biçim düzeltmeleri için boş kayıt üretme.
3. Notu değişiklikle aynı commit'e girecek biçimde hazırla. Henüz oluşmamış commit'in hash'ini uydurma. İki not çakışırsa ikisini de koru. Kişisel yollar, sırlar ve sohbet dökümleri ekleme.
4. Son yanıtta değişen dosyaları, yapılan ve yapılamayan testleri, açık işleri ve GitHub Desktop'ta birlikte paylaşılacak dosyaları belirt. Commit ve push yapılmadıysa diğer bilgisayarda görünmediğini açıkça söyle.
