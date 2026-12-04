# Coffee Loyalty Card

C# ve .NET 10 LTS ile geliştirilmiş, bir kafenin müşteri sadakat programına ilişkin iş kurallarını yöneten bağımsız bir domain kütüphanesidir.
Projenin temel amacı, iş mantığını altyapıdan bağımsız tutarak güvenilir, test edilebilir ve farklı sistemlere entegre edilebilir bir çözüm sunmaktır.

## Build ve test

Kararlı bir .NET 10 SDK sürümü kurun. Aşağıdaki komutları repo kök dizininden çalıştırın. GitHub Actions, push ve pull request olaylarında aynı komutları çalıştırır.

```sh
dotnet restore
dotnet build --configuration Release --no-restore --warnaserror
dotnet test --configuration Release --no-build -p:CollectCoverage=true
```

## Kullanım örneği

```csharp
using CoffeeLoyaltyCard.Domain;

var card = new LoyaltyCard(TimeProvider.System);

card.EarnStamp(); // İlk damga kazanılır.
card.EarnStamp(); // Cooldown nedeniyle reddedilir.

var stamps = card.StampCount;
var rewards = card.AvailableRewardCount;

card.RedeemReward(); // Ödül bulunmadığı için reddedilir.
```

Her beş geçerli damgada bir ücretsiz kahve hakkı kazanılır. Tüm iş kuralları xUnit testleriyle doğrulanmaktadır.

## Kurallar ve varsayımlar

- Her `LoyaltyCard` örneği boş başlar. Kart kimliğini yönetmek, alışverişi doğrulamak ve koşulları sağlayan her alışveriş için `EarnStamp()` metodunu bir kez çağırmak, çağıran kodun sorumluluğudur.
- İlk damga hemen kabul edilir. Kabul edilen her alışveriş bir damga kazandırır. Son kabul edilen damgadan itibaren 60 saniye dolduğunda yeni damga alınabilir. Daha erken denemelerde `CooldownActive` döner.
- Her beş geçerli damga bir ücretsiz kahve hakkı kazandırır. Kullanılmayan haklar süresiz birikir. Artan damgalar bir sonraki ödüle sayılır.
- `RedeemReward()`, damga cooldown'ı sürerken de bir kahve hakkı kullanır. Başarılı kullanım yalnızca ödül bakiyesini değiştirir. Bakiye boşsa `NoRewardAvailable` döner. Her iki metot da kartı yalnızca başarılı işlemlerde günceller.
 
## Teknik kararlar

- İş kurallarını altyapıdan bağımsız tutmak için domain odaklı, minimal bir mimari tercih ettim.
- Zaman bağımlılığını kontrol edebilmek ve gerçek zamanlı bekleme olmadan test yazabilmek için TimeProvider kullandım.
- Sistem saati değişikliklerinden etkilenmemek için monotonik zaman ölçümünü tercih ettim.
- Eş zamanlı işlemlerde veri bütünlüğünü korumak için kart bazlı kilitleme mekanizması kullandım.
- Kullanılmayan kahve haklarının biriktirilebilmesini ve kalan damgaların korunmasını tercih ettim.
- Testlerin yalnızca kapsamını değil, hata yakalama kabiliyetini de değerlendirmek için mutation testing uyguladım.
- Çözümün kapsamıyla orantılı kalmak adına gereksiz soyutlamalardan ve harici domain bağımlılıklarından kaçındım.

## Tasarım ve sınırlamalar

Kart, kabul edilen damga ve kullanılan ödül sayılarını tutar. Ödül bakiyesi ve bir sonraki ödül için biriken damga sayısı bu sayaçlardan hesaplanır. Kart başına bir `private` lock, işlemleri sıraya alır ve her okumayı ayrı ayrı korur. Eşzamanlı erişimde ayrı property okumaları, araya giren işlemlerin etkisini görebilir. Kartın durumu, kart örneğinin ömrü boyunca aynı process'in belleğinde tutulur.

Normal çalışmada `TimeProvider.System` kullanılır. Cooldown hesabı, verilen `TimeProvider`'ın monotonik timestamp değerlerine dayanır. Testler `FakeTimeProvider` ile zamanı kontrollü biçimde ilerletir ve eşzamanlı denemeleri bir barrier ile koordine eder.

## Doğrulanmış sonuçlar

| Yerel kontrol | Sonuç |
| --- | --- |
| SDK 10.0.201 ile Release build | 0 uyarı, 0 hata |
| xUnit | 30 test başarılı |
| Coverlet domain line coverage | %100 (29/29) |
| Coverlet domain branch coverage | %100 (6/6) |
| Stryker.NET mutation skoru | %93,33 (test edilen 15 mutantın 14'ü yakalandı) |

Coverlet, her iki coverage metriği için %100 eşiğini uygular ve `coverage.cobertura.xml` raporunu test projesinin `TestResults` dizinine yazar. Tablodaki sonuçlar yerel çalıştırmalardan elde edildi.

Mutation testing için gerektiğinde aşağıdaki komutları repo kök dizininden çalıştırın.

```sh
dotnet tool restore
cd tests/CoffeeLoyaltyCard.Domain.Tests
dotnet stryker --configuration Release --reporter progress --reporter json
```

JSON raporu test projesinin `StrykerOutput` dizinindedir. Testler cooldown sınırındaki, damga ve ödül hesaplarındaki ve ödül kullanımındaki değişiklikleri yakaladı. Skor, artırma işlemindeki `checked` kontrolünü kaldıran ve testlerin yakalayamadığı bir mutasyonu da içerir. Etkisi, modelin public metotları üzerinden iki milyardan fazla başarılı damga işleminden sonra integer overflow oluştuğunda görülür.

## AI kullanımı

Geliştirme sürecini belirlediğim mimari prensipler, iş kuralları ve kalite kriterleri doğrultusunda yönettim. Yapay zekâyı geliştirme sürecini hızlandırmak, kod ve test üretimini desteklemek, teknik alternatifleri değerlendirmek ve çözümün güvenilirliğini doğrulamak amacıyla kullandım.
