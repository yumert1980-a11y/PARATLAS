using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;

namespace AntikPara.Pages
{
    public class IndexModel : PageModel
    {
        public string SiteAdi { get; set; } = "PARATLAS";

        public List<Uygarlik> Uygarliklar { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string Ara { get; set; } = "";
        [BindProperty(SupportsGet = true)]
        public string Donem { get; set; } = "";
        [BindProperty(SupportsGet = true)]
        public string ParaTuru { get; set; } = "";

        public List<Para> Paralar { get; set; } = new();

        public void OnGet()
        {
            Uygarliklar = new List<Uygarlik>
            {
                
                
                new Uygarlik
                {
                    Ad = "Büyük Selçuklu Devleti",
                    Tarih = "1037 - 1194",
                    Aciklama = "Selçuklu sultanlarının tarihî sikkeleri.",
                    Emoji = "/images/bayrak/selcuklu-bayragi.png",
                    Sinif = "seljuk"
                },
                new Uygarlik
                {
                    Ad = "Anadolu Selçuklu Devleti",
                    Tarih = "1077 - 1308",
                    Aciklama = "Anadolu'da basılan tarihî paralar.",
                    Emoji = "/images/bayrak/selcuklu-bayragi.png",
                    Sinif = "anatolian"
                },
                 new Uygarlik
                {
                    Ad = "Osmanlı İmparatorluğu",
                    Tarih = "1299 - 1922",
                    Aciklama = "Akçe, mangır, kuruş ve altın sikkeler.",
                    Emoji = "/images/bayrak/osmanli-bayragi.webp",
                    Sinif = "ottoman"
                 },
                new Uygarlik
                {
                    Ad = "Türkiye Cumhuriyeti",
                    Tarih = "29 Ekim 1923",
                    Aciklama = "Mustafa Kemal Atatürk önderliğinde kururlmuş türk devleti.",
                    Emoji = "/images/bayrak/turk-bayragi.png",
                    Sinif = "Turkey"
                }
            };

            var tumParalar = new List<Para>
            {

                // Büyük Selçuklu Devleti Paralar

                new Para
                {
                    Id = "tugrul-bey-dinari",
                    Ad = "Tuğrul Bey Dinarı",
                    Donem = "Kuruluş Dönemi",
                    Maden = "Altın",
                    Devlet="Büyük Selçuklu",
                    Tur = "Dinar",
                    Aciklama = "Tuğrul Bey döneminde altın dinarlar basılmıştır. Örneklerden biri 440 Hicrî (1048–1049) yılında Rey şehrinde basılmıştır. Üzerinde Tuğrul Bey'in adı ve hükümdarlık unvanları yer alır. “Es-Sultânü'l-Muazzam” (Yüce Sultan) ve “Şâhânşâh” (Hükümdarlar hükümdarı) ifadeleri, siyasi gücünü vurgular.",
                    ikiYuzGorsel = "Tugrul-bey-Dinari-iki-yuz.png",
                    
                },
                 new Para
                {
                    Id = "alp-arslan-dinari",
                    Ad = "Alp Arslan Dinarı",
                    Donem = "Kuruluş Dönemi",
                    Maden = "Altın",
                    Devlet="Büyük Selçuklu",
                    Tur = "Dinar",
                    Aciklama = "Alp Arslan döneminde de altın dinarlar kullanılmıştır. 457 Hicrî (1064–1065) tarihli Rey basımı örneğinde hükümdarın adı ve “Melikü'l-İslam” (İslam'ın hükümdarı) unvanı bulunur. Bu yazılar, hükümdarın siyasi ve dinî otoritesini ifade eder.",
                    ikiYuzGorsel = "Alp-arslan-Dinari-iki-yuz.png",
                },
                  new Para
                {
                    Id = "meliksah-dinari",
                    Ad = "Melikşah Dinarı",
                    Donem = "Yükselme Dönemi",
                    Maden = "Altın",
                    Devlet="Büyük Selçuklu",
                    Tur = "Dinar",
                    Aciklama = "Melikşah döneminde basılan altın dinarlar, Büyük Selçuklu Devleti'nin siyasi ve ekonomik gücünü gösteren önemli örneklerdir. Döneme ait sikkelerde hükümdar adı, unvanlar ve İslamî ifadeler yer alır.",
                    ikiYuzGorsel = "Melik-Sah-Dinari-iki-yuz.png",
                },
                new Para
                {
                    Id = "musa-yabgu-dinari",
                    Ad = "Musa Yabgu Dinarı",
                    Donem = "Yükselme Dönemi",
                    Maden = "Altın",
                    Devlet="Büyük Selçuklu",
                    Tur = "Dinar",
                    Aciklama = " Musa Yabgu adına bastırılan altın paralardır. Üzerlerinde hükümdarın adı ve “el-Melikü'l-Âdil” (Adaletli hükümdar) unvanı yer alır. Bu paralar, Musa Yabgu'nun kendi yönetim bölgesinde siyasi otoriteye sahip olduğunu gösterir.",
                    ikiYuzGorsel = "Musa-Yabgu-Dinarı-iki-yuz.png"
                },
                new Para
                {
                    Id = "arslan-yabgu-felsi",
                    Ad = "Arslan Yabgu Felsi",
                    Donem = "Kuruluş Dönemi",
                    Maden = "Bakır",
                    Devlet="Büyük Selçuklu",
                    Tur = "Fels",
                    Aciklama = " Kermîne'de basılan bu bakır sikke, Selçukluların erken dönem para örneklerindendir. Üzerinde “Yabgu” ve “Muizzü'd-Devle” ifadeleri bulunmaktadır. Araştırmacı Sadi S. Kucur, bu sikkenin Musa Yabgu'ya değil Arslan Yabgu'ya ait olduğunu savunmuştur. \r\n3. Musa Yabgu Ba",
                    ikiYuzGorsel = "Arslan-Yabgu-Felsi-iki-yuz.png",
                },
                new Para
                {
                    Id = "musa-yabgu-felsi",
                    Ad = "Musa Yabgu Felsi",
                    Donem = "Kuruluş Dönemi",
                    Maden = "Bakır",
                    Devlet="Büyük Selçuklu",
                    Tur = "fels",
                    Aciklama = "Kermîne'de basılan bu bakır sikkeler, Selçuklu hanedanının devlet kurulmadan önceki para basım faaliyetlerini göstermektedir. İlk araştırmalarda Musa Yabgu'ya bağlanan bu sikkeler, Selçuklu tarihinin erken dönemini aydınlatması bakımından önemlidir.",
                    ikiYuzGorsel = "Musa-Yabgu-Felsi-iki-yuz.png",
                },

                // Anadolu Selçuklu Devleti Paralar

                new Para
                {
                    Id = "birinci-mesud-felsi",
                    Ad = "1.Mesud Felsi",
                    Donem = "Kuruluş Dönemi",
                    Maden = "Bakır",
                    Devlet= "Anadolu Selçuklu",
                    Tur = "fels",
                    Aciklama = "Anadolu Selçuklularının günümüze ulaşan ilk sikkeleri I. Mesud döneminde basılmıştır. Sikkelerin ön yüzünde hükümdar portresi, arka yüzünde ise yazılar bulunmaktadır.\r\n"
                },
                 new Para
                {
                    Id = "ikinci-kilic-arslan-dinari",
                    Ad = "2.Kılıçarslan Dinari",
                    Donem = "Yükseliş Dönemi",
                    Maden = "Altın",
                    Devlet= "Anadolu Selçuklu",
                    Tur = "dinar",
                    Aciklama = " Anadolu Selçuklularının günümüze ulaşan en eski altın dinarı II. Kılıç Arslan dönemine aittir. Konya'da basılan bu paranın üzerinde hükümdarın adı, unvanı ve dinî ifadeler bulunmaktadır."
                },
                  new Para
                {
                    Id = "ikinci-kilic-arslan-dirhemi",
                    Ad = "2.Kılıçarslan Dirhemi",
                    Donem = "Kuruluş Dönemi",
                    Maden = "Gümüş",
                    Devlet="Anadolu Selçuklu",
                    Tur = "Dirhem",
                    Aciklama = "II. Kılıç Arslan döneminde altın paraların yanında gümüş dirhemler de basılmıştır. Bu sikkelerde yazılar geometrik ve bitkisel süslemelerle birlikte kullanılmıştır.\r\n"
                },
                   new Para
                {
                    Id = "birinci-giyaseddin-keyhusrev-dirhemi",
                    Ad = "1.Gıyaseddin Keyhüsrev Dirhemi",
                    Donem = "Yükseliş Dönemi",
                    Maden = "Gümüş",
                    Devlet="Anadolu Selçuklu",
                    Tur = "Dirhem",
                    Aciklama = "Bu dönemde gümüş sikkeler üzerinde yazıların yanında bitkisel ve geometrik süslemeler kullanılmıştır. Bakır sikkelerde ise hükümdar ve kılıç tutan süvari tasvirlerine rastlanır."
                },

                    new Para
                {
                    Id = "izzeddin-keykavus-felsi",
                    Ad = "İzzeddin Keykavus Felsi",
                    Donem = "Yıkılış Dönemi",
                    Maden = "Bakır",
                    Devlet="Anadolu Selçuklu",
                    Tur = "Fels",
                    Aciklama = "Bu dönemde ticaretin gelişmesiyle sikke basımı artmıştır. Paraların üzerinde yazılar, geometrik şekiller ve bitkisel süslemeler kullanılmıştır."
                },
                    new Para
                {
                    Id = "izzeddin-keykavus-dirhemi",
                    Ad = "İzzeddin Keykavus Dirhemi",
                    Donem = "Yıkılış Dönemi",
                    Maden = "Gümüş",
                    Devlet="Anadolu Selçuklu",
                    Tur = "Dirhem",
                    Aciklama = " Bu dönemde ticaretin gelişmesiyle sikke basımı artmıştır. Paraların üzerinde yazılar, geometrik şekiller ve bitkisel süslemeler kullanılmıştır."
                },
                       new Para
                {
                    Id = "izzeddin-keykavus-dinari",
                    Ad = "İzzeddin Keykavus Dinarı",
                    Donem = "Yıkılış Dönemi",
                    Maden = "Altın",
                    Devlet="Anadolu Selçuklu",
                    Tur = "Dinar",
                    Aciklama = " Bu dönemde ticaretin gelişmesiyle sikke basımı artmıştır. Paraların üzerinde yazılar, geometrik şekiller ve bitkisel süslemeler kullanılmıştır."
                },
                    new Para
                {
                    Id = "uc-kardesler-dinari",
                    Ad = "Üç Kardeşler Dinarı",
                    Donem = "Yıkılış Dönemi",
                    Maden = "Altın",
                    Devlet="Anadolu Selçuklu",
                    Tur = "Dinar",
                    Aciklama = "Üç kardeşin ortak yönetimi sırasında birlikte adlarına sikkeler bastırılmıştır. Altın ve gümüş paralarda yazılar, bakır paralarda ise tahtta oturan hükümdar tasvirleri görülür."
                },
                    new Para
                {
                    Id = "uc-kardesler-felsi",
                    Ad = "Üç Kardeşler Felsi",
                    Donem = "Yıkılış Dönemi",
                    Maden = "Bakır",
                    Devlet="Anadolu Selçuklu",
                    Tur = "Fels",
                    Aciklama = "Üç kardeşin ortak yönetimi sırasında birlikte adlarına sikkeler bastırılmıştır. Altın ve gümüş paralarda yazılar, bakır paralarda ise tahtta oturan hükümdar tasvirleri görülür."
                },
                    new Para
                {
                    Id = "uc-kardesler-dirhemi",
                    Ad = "Üç Kardeşler Dirhemi",
                    Donem = "Yıkılış Dönemi",
                    Maden = "Gümüş",
                    Devlet="Anadolu Selçuklu",
                    Tur = "Dirhem",
                    Aciklama = "Üç kardeşin ortak yönetimi sırasında birlikte adlarına sikkeler bastırılmıştır. Altın ve gümüş paralarda yazılar, bakır paralarda ise tahtta oturan hükümdar tasvirleri görülür."
                },
                    new Para
                {
                    Id = "ucuncu-giyaseddin-mesud-dinari",
                    Ad = "3.Gıyaseddin Mesud Dinarı",
                    Donem = "Yıkılış Dönemi",
                    Maden = "Altın",
                    Devlet="Anadolu Selçuklu",
                    Tur = "Dinar",
                    Aciklama = " Bu dönemde sikkelerin iki yüzünde de yazılara yer verilmiştir. Yazılar geometrik ve bitkisel süslemelerle desteklenmiştir.\r\n"
                },
                    new Para
                {
                    Id = "ucuncu-giyaseddin-mesud-felsi",
                    Ad = "3.Gıyaseddin Mesud Felsi",
                    Donem = "Yık11ılış Dönemi",
                    Maden = "Bakır",
                    Devlet="Anadolu Selçuklu",
                    Tur = "fels",
                    Aciklama = " Bu dönemde sikkelerin iki yüzünde de yazılara yer verilmiştir. Yazılar geometrik ve bitkisel süslemelerle desteklenmiştir.\r\n"
                },
                    new Para
                {
                    Id = "ucuncu-giyaseddin-mesud-dirhemi",
                    Ad = "3.Gıyaseddin Mesud Dirhemi",
                    Donem = "Yıkılış Dönemi",
                    Maden = "Gümüş",
                    Devlet="Anadolu Selçuklu",
                    Tur = "Dirhem",
                    Aciklama = " Bu dönemde sikkelerin iki yüzünde de yazılara yer verilmiştir. Yazılar geometrik ve bitkisel süslemelerle desteklenmiştir.\r\n"
                },
                    new Para
                {
                    Id = "ikinci-giyaseddin-mesud-dirhemi",
                    Ad = "2.Gıyaseddin Mesud Dirhemi",
                    Donem = "Yıkılış Dönemi",
                    Maden = "Gümüş",
                    Devlet="Anadolu Selçuklu",
                    Tur = "Dirhem",
                    Aciklama = "II. Gıyaseddin Mesud döneminde altın ve gümüş sikkelerde yazılar ön plana çıkmıştır. Bakır sikkelerde ise figürlü tasarımlar kullanılmıştır."
                },
                    new Para
                {
                    Id = "ikinci-giyaseddin-mesud-dinari",
                    Ad = "2.Gıyaseddin Mesud Dinarı",
                    Donem = "Yıkılış Dönemi",
                    Maden = "Altın",
                    Devlet="Anadolu Selçuklu",
                    Tur = "Dinar",
                    Aciklama = "II. Gıyaseddin Mesud döneminde altın ve gümüş sikkelerde yazılar ön plana çıkmıştır. Bakır sikkelerde ise figürlü tasarımlar kullanılmıştır."
                },
                new Para
                {
                    Id = "ikinci-giyaseddin-mesud-felsi",
                    Ad = "2.Gıyaseddin Mesud Felsi",
                    Donem = "Yıkılış Dönemi",
                    Maden = "Bakır",
                    Devlet="Anadolu Selçuklu",
                    Tur = "fels",
                    Aciklama = "II. Gıyaseddin Mesud döneminde altın ve gümüş sikkelerde yazılar ön plana çıkmıştır. Bakır sikkelerde ise figürlü tasarımlar kullanılmıştır."
                },
                new Para
                {
                    Id = "birinci-giyaseddin-keyhusrev-felsi",
                    Ad = "Gıyaseddin Keyhusrev Felsi",
                    Donem = "",
                    Maden = "Bakır",
                    Devlet="Anadolu Selçuklu",
                    Tur = "fels",
                    Aciklama = "Sikkenin bir yüzünde mızrak tutan atlı hükümdar tasviri, diğer yüzünde ise hükümdarın adı ve unvanı bulunmaktadır. Malatya'da basılmıştır."
                },new Para
                {
                    Id = "birinci-mesud-felsi",
                    Ad = "1. Mesud Felsi",
                    Donem = "Kuruluş Dönemi",
                    Maden = "Bakır",
                    Devlet="Anadolu Selçuklu",
                    Tur = "fels",
                    Aciklama = "I. Mesud dönemine ait bakır felsler, Anadolu Selçuklu Devleti'nin kendi adına para bastırmaya başladığı ilk örnekler arasında yer alır. Bu sikkelerde Bizans para sanatının etkisi görülmektedir. Bazı örneklerinde Bizans imparatorlarının tasvirlerine benzer insan büstleri bulunur. Bu durum, Anadolu'da Selçuklu hâkimiyeti kurulurken mevcut Bizans ekonomik ve kültürel geleneklerinin de etkisini sürdürdüğünü göstermektedir. Felsler günlük alışverişlerde kullanılan düşük değerli paralardır."
                },new Para
                {
                    Id = "ikinci-kilic-arslan-dinari",
                    Ad = "2. Kılıç Arslan Dinarı",
                    Donem = "Yükselme Dönemi",
                    Maden = "Altın",
                    Devlet="Anadolu Selçuklu",
                    Tur = "Dinar",
                    Aciklama = "II. Kılıç Arslan dinarı, Anadolu Selçuklu Devleti'nin altın para basımının başlangıcını temsil eden önemli sikkelerden biridir. Konya'da basılan erken tarihli örnekleri, devletin ekonomik ve siyasi gücünü ortaya koymaktadır. Sikkenin üzerinde hükümdarın adı ve unvanlarının yanı sıra Abbâsî halifesine ait bilgiler de yer almaktadır. Altın dinarlar özellikle yüksek değerli ticaret işlemlerinde kullanılmış ve Selçuklu para sisteminin gelişmesinde önemli bir rol oynamıştır."
                },new Para
                {
                    Id = "ikinci-rukneddin-sulaymansah-dinari",
                    Ad = "II. Rükneddin Süleymanşah Dinarı",
                    Donem = "Yukselme Donemi",
                    Maden = "Altın",
                    Devlet = "Anadolu Selçuklu",
                    Tur = "Dinar",
                    Aciklama = "II. Rükneddin Süleymanşah döneminde basılan altın paradır. Devletin ekonomik gücünü ve hükümdarın siyasi otoritesini yansıtır."
                },

                new Para
                {
                    Id = "ikinci-rukneddin-sulaymansah-dirhemi",
                    Ad = "II. Rükneddin Süleymanşah Dirhemi",
                    Donem = "Yukselme Donemi",
                    Maden = "Gümüş",
                    Devlet = "Anadolu Selçuklu",
                    Tur = "Dirhem",
                    Aciklama = "Günlük ticarette ve ekonomik faaliyetlerde kullanılan gümüş paralardan biridir. Üzerindeki yazılar ve süslemeler dönemin kültürel özelliklerini yansıtır."
                },

                new Para
                {
                    Id = "ikinci-rukneddin-sulaymansah-felsi",
                    Ad = "II. Rükneddin Süleymanşah Felsi",
                    Donem = "Yukselme Donemi",
                    Maden = "Bakır",
                    Devlet = "Anadolu Selçuklu",
                    Tur = "Fels",
                    Aciklama = "Bakırdan üretilen bu para, günlük alışverişlerde kullanılmıştır. Üzerindeki figür ve semboller dönemin sanat anlayışını yansıtır."
                },

                new Para
                {
                    Id = "birinci-izzeddin-keykavus-dirhemi",
                    Ad = "I. İzzeddin Keykavus Dirhemi",
                    Donem = "Yukselme Donemi",
                    Maden = "Gümüş",
                    Devlet = "Anadolu Selçuklu",
                    Tur = "Dirhem",
                    Aciklama = "I. İzzeddin Keykavus döneminde basılan gümüş paradır. Ticaretin geliştiği dönemde ekonomik faaliyetlerde önemli bir yere sahip olmuştur."
                },

                new Para
                {
                    Id = "birinci-izzeddin-keykavus-dinari",
                    Ad = "I. İzzeddin Keykavus Dinarı",
                    Donem = "Yukselme Donemi",
                    Maden = "Altın",
                    Devlet = "Anadolu Selçuklu",
                    Tur = "Dinar",
                    Aciklama = "Altından basılan bu para, Anadolu Selçuklu Devleti'nin ekonomik gücünü ve ticari ilişkilerini göstermektedir."
                },

                new Para
                {
                    Id = "giyaseddin-keyhusrev-dirhemi",
                    Ad = "Gıyaseddin Keyhüsrev Dirhemi",
                    Donem = "Yükselme Dönemi",
                    Maden = "Gümüş",
                    Devlet = "Anadolu Selçuklu",
                    Tur = "Dirhem",
                    Aciklama = "Malatya'da basılan gümüş sikkelerden biridir. Üzerinde hükümdarın adı ve unvanları ile dönemin İslamî ifadeleri yer almaktadır."
                },

                new Para
                {
                    Id = "ikinci-giyaseddin-keyhusrev-suvari-tasvirli-felsi",
                    Ad = "II. Gıyaseddin Keyhüsrev Süvari Tasvirli Felsi",
                    Donem = "Gerileme Dönemi",
                    Maden = "Bakır",
                    Devlet = "Anadolu Selçuklu",
                    Tur = "Fels",
                    Aciklama = "Bakır sikkelerin bazı örneklerinde at üzerinde kılıç taşıyan süvari tasviri bulunmaktadır."
                },

                new Para
                {
                    Id = "ucuncu-giyaseddin-keyhusrev-felsi",
                    Ad = "III. Gıyaseddin Keyhüsrev Felsi",
                    Donem = "Dagilma Donemi",
                    Maden = "Bakır",
                    Devlet = "Anadolu Selçuklu",
                    Tur = "Fels",
                    Aciklama = "III. Gıyaseddin Keyhüsrev döneminde kullanılan bakır paralardan biridir. Moğol etkisinin arttığı dönemin ekonomik ve siyasi koşullarını yansıtır."
                },


                new Para
                {
                    Id = "giyaseddin-keyhusrev-yarim-dirhemi",
                    Ad = "Gıyaseddin Keyhüsrev Yarım Dirhem",
                    Donem = "Yükselme Dönemi",
                    Maden = "Gümüş",
                    Devlet = "Anadolu Selçuklu",
                    Tur = "Yarım Dirhem",
                    Aciklama = "Nısfiye adı verilen yarım dirhem, dönemin küçük değerli gümüş paralarından biridir. Malatya Darphanesi'nde basılmıştır."
                },

                new Para
                {
                    Id = "alaeddin-keykubad-dinari",
                    Ad = "I. Alaeddin Keykubad Dinarı",
                    Donem = "Yükselme Dönemi",
                    Maden = "Altın",
                    Devlet = "Anadolu Selçuklu",
                    Tur = "Dinar",
                    Aciklama = "I. Alaeddin Keykubad döneminde basılan ilk altın dinar örneklerindendir. Üzerinde Abbasi halifesinin adı, hükümdarın adı ve unvanları ile darp bilgileri bulunmaktadır."
                },

                new Para
                {
                    Id = "sir-u-hursid-aslan-ve-gunes-dirhemi",
                    Ad = "Şîr ü Hurşîd (Aslan ve Güneş) Dirhemi",
                    Donem = "Gerileme Dönemi",
                    Maden = "Gümüş",
                    Devlet = "Anadolu Selçuklu",
                    Tur = "Dirhem",
                    Aciklama = "Bir yüzünde aslan ve güneş tasviri, diğer yüzünde hükümdarın adı ve unvanları bulunmaktadır."
                },

                new Para
                {
                    Id = "ikinci-giyaseddin-keyhusrev-dinari",
                    Ad = "II. Gıyaseddin Keyhüsrev Dinarı",
                    Donem = "Gerileme Dönemi",
                    Maden = "Altın",
                    Devlet = "Anadolu Selçuklu",
                    Tur = "Dinar",
                    Aciklama = "Altın olarak basılan bu sikkenin üzerinde hükümdarın adı ve unvanları ile Abbasi halifesinin adı bulunmaktadır."
                },

                new Para
                {
                    Id = "ikinci-giyaseddin-keyhusrev-tasvirli-felsi",
                    Ad = "II. Gıyaseddin Keyhüsrev Tasvirli Felsi",
                    Donem = "Yükselme Dönemi",
                    Maden = "Bakır",
                    Devlet = "Anadolu Selçuklu",
                    Tur = "Tasvirli Fels",
                    Aciklama = "II. Gıyâseddin Keyhüsrev döneminde basılan tasvirli felsler, Anadolu Selçuklu Devleti'nin bakır para geleneğinin önemli örneklerindendir. Bu sikkelerde yazıların yanında hayvan, insan ve farklı figürlere yer verilmiştir."
                },

                new Para
                {
                    Id = "ikinci-giyaseddin-keyhusrev-hetum-ortak-dirhemi",
                    Ad = "II. Gıyaseddin Keyhüsrev Hetum Ortak Dirhemi",
                    Donem = "Yükselme Dönemi",
                    Maden = "Gümüş",
                    Devlet = "Anadolu Selçuklu",
                    Tur = "Dirhem",
                    Aciklama = "II. Gıyaseddin Keyhüsrev ile Ermeni Kralı Hetum adına ortak basılan sikkedir. İki hükümdar arasındaki siyasi ilişkileri yansıtır."
                },

                new Para
                {
                    Id = "ikinci-giyaseddin-keyhusrev-yarim-dirhemi",
                    Ad = "II. Gıyaseddin Keyhüsrev Yarım Dirhemi",
                    Donem = "Gerileme Dönemi",
                    Maden = "Gümüş",
                    Devlet = "Anadolu Selçuklu",
                    Tur = "Nısfiye",
                    Aciklama = "Yarım dirhem, tam dirhemin yarısı değerinde olan gümüş bir sikkedir. Anadolu Selçuklu Devleti'nde nısfiye adıyla bilinen bu para, daha küçük miktarlı alışverişlerde kullanılmak üzere basılmıştır."
                },

                //OSMANLI PARA ÖRNEKLERİ

                new Para
                {
                    Id = "akce",
                    Ad = "Akçe",
                    Donem = "Kuruluş",
                    Maden = "Gümüş",
                    Devlet = "Osmanlı",
                    Tur = "Gümüş sikke",
                    Aciklama = "Osmanlı Devleti'nin ilk temel gümüş para birimidir. Orhan Gazi döneminde basılmaya başlanmıştır."
                },

                new Para
                {
                    Id = "mangir",
                    Ad = "Mangır",
                    Donem = "Kuruluş",
                    Maden = "Bakır",
                    Devlet = "Osmanlı",
                    Tur = "Bakır sikke",
                    Aciklama = "Günlük alışverişlerde kullanılan küçük değerli bakır paradır."
                },

                new Para
                {
                    Id = "pul",
                    Ad = "Pul",
                    Donem = "Duraklama",
                    Maden = "Bakır",
                    Devlet = "Osmanlı",
                    Tur = "Küçük değerli para",
                    Aciklama = "Osmanlı para terminolojisinde küçük değerli para adlandırmalarından biridir."
                },

                new Para
                {
                    Id = "sultani",
                    Ad = "Sultani",
                    Donem = "Yükseliş",
                    Maden = "Altın",
                    Devlet = "Osmanlı",
                    Tur = "Altın sikke",
                    Aciklama = "Fatih Sultan Mehmed döneminde basılan önemli Osmanlı altın parasıdır."
                },

                new Para
                {
                    Id = "esrefi",
                    Ad = "Eşrefi",
                    Donem = "Yükseliş",
                    Maden = "Altın",
                    Devlet = "Osmanlı",
                    Tur = "Altın sikke",
                    Aciklama = "Memlük para geleneğinden etkilenen ve özellikle Mısır çevresinde kullanılan altın paradır."
                },

                new Para
                {
                    Id = "para-pare",
                    Ad = "Para (Pare)",
                    Donem = "Duraklama",
                    Maden = "Gümüş ve bakır",
                    Devlet = "Osmanlı",
                    Tur = "Küçük değerli para",
                    Aciklama = "Osmanlı para sisteminde kullanılan küçük değerli para birimidir."
                },

                new Para
                {
                    Id = "beslik",
                    Ad = "Beşlik",
                    Donem = "Duraklama",
                    Maden = "Gümüş",
                    Devlet = "Osmanlı",
                    Tur = "Gümüş sikke",
                    Aciklama = "Beş birim değerindeki para çeşitleri için kullanılan adlandırmadır."
                },

                new Para
                {
                    Id = "onluk",
                    Ad = "Onluk",
                    Donem = "Duraklama",
                    Maden = "Gümüş",
                    Devlet = "Osmanlı",
                    Tur = "Gümüş sikke",
                    Aciklama = "On birim değerindeki para çeşitleriyle ilişkilendirilen adlandırmadır."
                },

                new Para
                {
                    Id = "kurus",
                    Ad = "Kuruş",
                    Donem = "Duraklama",
                    Maden = "Gümüş",
                    Devlet = "Osmanlı",
                    Tur = "Gümüş sikke",
                    Aciklama = "Osmanlı para sisteminin önemli gümüş para birimlerinden biridir."
                },

                new Para
                {
                    Id = "zolota",
                    Ad = "Zolota",
                    Donem = "Duraklama",
                    Maden = "Gümüş",
                    Devlet = "Osmanlı",
                    Tur = "Gümüş sikke",
                    Aciklama = "Osmanlı piyasalarında kullanılan gümüş para çeşitlerinden biridir."
                },

                new Para
                {
                    Id = "zer-i-mahbub",
                    Ad = "Zer-i Mahbub",
                    Donem = "Gerileme",
                    Maden = "Altın",
                    Devlet = "Osmanlı",
                    Tur = "Altın sikke",
                    Aciklama = "18. yüzyılda kullanılan önemli Osmanlı altın para çeşitlerinden biridir."
                },

                new Para
                {
                    Id = "yarim-zer-i-mahbub",
                    Ad = "Yarım Zer-i Mahbub",
                    Donem = "Gerileme",
                    Maden = "Altın",
                    Devlet = "Osmanlı",
                    Tur = "Yarım altın sikke",
                    Aciklama = "Zer-i Mahbub altınının yarım değerindeki çeşididir."
                },

                new Para
                {
                    Id = "adli-altin",
                    Ad = "Adli Altın",
                    Donem = "Gerileme",
                    Maden = "Altın",
                    Devlet = "Osmanlı",
                    Tur = "Altın sikke",
                    Aciklama = "III. Selim döneminde kullanılan altın para çeşitlerinden biridir."
                },

                new Para
                {
                    Id = "cedid-mahmudiye",
                    Ad = "Cedid Mahmudiye",
                    Donem = "Dağılma",
                    Maden = "Altın",
                    Devlet = "Osmanlı",
                    Tur = "Altın sikke",
                    Aciklama = "II. Mahmud döneminde çıkarılan altın para çeşitlerinden biridir."
                },

                new Para
                {
                    Id = "hayriye-altini",
                    Ad = "Hayriye Altını",
                    Donem = "Dağılma",
                    Maden = "Altın",
                    Devlet = "Osmanlı",
                    Tur = "Altın sikke",
                    Aciklama = "Osmanlı dönemindeki adlandırılmış altın para çeşitlerinden biridir."
                },

                new Para
                {
                    Id = "memduhiye-altini",
                    Ad = "Memduhiye Altını",
                    Donem = "Dağılma",
                    Maden = "Altın",
                    Devlet = "Osmanlı",
                    Tur = "Altın sikke",
                    Aciklama = "Osmanlı altın para koleksiyonlarında karşılaşılan adlandırmalardan biridir."
                },

                new Para
                {
                    Id = "rumi-altin",
                    Ad = "Rumi Altın",
                    Donem = "Gerileme",
                    Maden = "Altın",
                    Devlet = "Osmanlı",
                    Tur = "Altın sikke",
                    Aciklama = "Osmanlı para koleksiyonlarında karşılaşılan altın para adlandırmalarındandır."
                },

                new Para
                {
                    Id = "surre-altini",
                    Ad = "Surre Altını",
                    Donem = "Gerileme",
                    Maden = "Altın",
                    Devlet = "Osmanlı",
                    Tur = "Altın sikke",
                    Aciklama = "Osmanlı'nın Haremeyn'e gönderdiği surre geleneğiyle ilişkilendirilen altın para adıdır."
                },

                new Para
                {
                    Id = "yeni-adli-altin",
                    Ad = "Yeni Adli Altın",
                    Donem = "Dağılma",
                    Maden = "Altın",
                    Devlet = "Osmanlı",
                    Tur = "Altın sikke",
                    Aciklama = "Adli altın geleneğiyle bağlantılı altın para adlandırmalarından biridir."
                },

                new Para
                {
                    Id = "altin-lira",
                    Ad = "Altın Lira",
                    Donem = "Dağılma",
                    Maden = "Altın",
                    Devlet = "Osmanlı",
                    Tur = "Altın sikke",
                    Aciklama = "1844 para reformuyla standartlaştırılan ve 100 kuruş değerinde olan altın paradır."
                },

                new Para
                {
                    Id = "mecidiye",
                    Ad = "Mecidiye",
                    Donem = "Dağılma",
                    Maden = "Gümüş",
                    Devlet = "Osmanlı",
                    Tur = "20 kuruşluk gümüş sikke",
                    Aciklama = "Sultan Abdülmecid döneminde çıkarılan önemli gümüş paralardan biridir."
                },

                new Para
                {
                    Id = "yarim-mecidiye",
                    Ad = "Yarım Mecidiye",
                    Donem = "Dağılma",
                    Maden = "Gümüş",
                    Devlet = "Osmanlı",
                    Tur = "10 kuruşluk gümüş sikke",
                    Aciklama = "Mecidiyenin yarım değerindeki çeşididir."
                },

                new Para
                {
                    Id = "ceyrek-mecidiye",
                    Ad = "Çeyrek Mecidiye",
                    Donem = "Dağılma",
                    Maden = "Gümüş",
                    Devlet = "Osmanlı",
                    Tur = "5 kuruşluk gümüş sikke",
                    Aciklama = "Mecidiyenin dörtte biri değerindeki çeşididir."
                },

                new Para
                {
                    Id = "altmislik",
                    Ad = "Altmışlık",
                    Donem = "Dağılma",
                    Maden = "Gümüş",
                    Devlet = "Osmanlı",
                    Tur = "60 para değerinde sikke",
                    Aciklama = "Osmanlı para sisteminde 60 para değerindeki para adlandırmasıdır."
                },

                new Para
                {
                    Id = "yuzluk",
                    Ad = "Yüzlük",
                    Donem = "Gerileme",
                    Maden = "Gümüş",
                    Devlet = "Osmanlı",
                    Tur = "100 para değerinde sikke",
                    Aciklama = "100 para değerindeki para adlandırmasıdır."
                },

                new Para
                {
                    Id = "ikilik",
                    Ad = "İkilik",
                    Donem = "Gerileme",
                    Maden = "Gümüş",
                    Devlet = "Osmanlı",
                    Tur = "2 kuruşluk sikke",
                    Aciklama = "İki kuruş değerinde basılan Osmanlı gümüş para çeşididir."
                },

                new Para
                {
                    Id = "bes-kurus",
                    Ad = "Beş Kuruş",
                    Donem = "Dağılma",
                    Maden = "Gümüş",
                    Devlet = "Osmanlı",
                    Tur = "Gümüş sikke",
                    Aciklama = "Osmanlı para sisteminde beş kuruş değerindeki sikke türüdür."
                },

                new Para
                {
                    Id = "on-kurus",
                    Ad = "On Kuruş",
                    Donem = "Dağılma",
                    Maden = "Gümüş",
                    Devlet = "Osmanlı",
                    Tur = "Gümüş sikke",
                    Aciklama = "On kuruş değerindeki Osmanlı para çeşididir."
                },

                new Para
                {
                    Id = "yirmi-bes-kurus",
                    Ad = "Yirmi Beş Kuruş",
                    Donem = "Dağılma",
                    Maden = "Gümüş",
                    Devlet = "Osmanlı",
                    Tur = "Gümüş sikke",
                    Aciklama = "Osmanlı'nın son dönemlerinde kullanılan 25 kuruş değerindeki para çeşididir."
                },

                new Para
                {
                    Id = "elli-kurus",
                    Ad = "Elli Kuruş",
                    Donem = "Dağılma",
                    Maden = "Gümüş",
                    Devlet = "Osmanlı",
                    Tur = "Gümüş sikke",
                    Aciklama = "50 kuruş değerindeki Osmanlı para çeşididir."
                },

                new Para
                {
                    Id = "yuz-kurus",
                    Ad = "Yüz Kuruş",
                    Donem = "Dağılma",
                    Maden = "Altın",
                    Devlet = "Osmanlı",
                    Tur = "Altın lira değerine eşit para birimi",
                    Aciklama = "Osmanlı para sisteminde 100 kuruş bir altın liraya eşittir."
                },

                new Para
                {
                    Id = "kaime",
                    Ad = "Kaime",
                    Donem = "Dağılma",
                    Maden = "Kâğıt",
                    Devlet = "Osmanlı",
                    Tur = "Kâğıt para",
                    Aciklama = "1840 yılında Sultan Abdülmecid döneminde çıkarılan ilk Osmanlı kâğıt parasıdır."
                },

                new Para
                {
                    Id = "kaime-i-nakdiye-i-mutebere",
                    Ad = "Kaime-i Nakdiye-i Mutebere",
                    Donem = "Dağılma",
                    Maden = "Kâğıt",
                    Devlet = "Osmanlı",
                    Tur = "Kâğıt para",
                    Aciklama = "Osmanlı'nın ilk kâğıt para uygulamasıyla bağlantılı kullanılan adlandırmadır."
                },

                // CUMHURİYET DÖNEMİ MADENİ PARA ÖRNEKLERİ

                new Para
                {
                    Id = "on-para",
                    Ad = "10 Para",
                    Donem = "Cumhuriyet",
                    Maden = "Bakır alaşımı",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Madeni para",
                    Aciklama = "Cumhuriyet döneminde basılan en küçük değerli madeni paralardan biridir. İlk kez 1940 yılında basılmıştır.",
                },
                new Para
                {
                    Id = "yuz-para",
                    Ad = "100 Para",
                    Donem = "Cumhuriyet",
                    Maden = "Bakır-nikel alaşımı",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Madeni para",
                    Aciklama = "Cumhuriyetin ilk madeni para serilerinde yer alan paralardandır. 1924 yılında tedavüle çıkarılmıştır.",
                },
                new Para
                {
                    Id = "bir-kurus",
                    Ad = "1 Kuruş",
                    Donem = "Cumhuriyet",
                    Maden = "Çeşitli metaller",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Madeni para",
                    Aciklama = "Cumhuriyet döneminde farklı yıllarda ve farklı metal bileşimleriyle basılmıştır.",
                },
                new Para
                {
                    Id = "bes-kurus",
                    Ad = "5 Kuruş",
                    Donem = "Cumhuriyet",
                    Maden = "Çeşitli metaller",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Madeni para",
                    Aciklama = "1924 yılında tedavüle çıkarılan ilk Cumhuriyet madeni paralarındandır.",
                },
                new Para
                {
                    Id = "on-kurus",
                    Ad = "10 Kuruş",
                    Donem = "Cumhuriyet",
                    Maden = "Çeşitli metaller",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Madeni para",
                    Aciklama = "Cumhuriyetin ilk madeni para serisinde yer almış ve sonraki yıllarda farklı tasarımlarla basılmıştır.",
                },
                new Para
                {
                    Id = "yirmi-bes-kurus",
                    Ad = "25 Kuruş",
                    Donem = "Cumhuriyet",
                    Maden = "Çeşitli metaller",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Madeni para",
                    Aciklama = "1925 yılında Cumhuriyet madeni para serisine eklenmiştir.",
                },
                new Para
                {
                    Id = "elli-kurus",
                    Ad = "50 Kuruş",
                    Donem = "Cumhuriyet",
                    Maden = "Çeşitli metaller",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Madeni para",
                    Aciklama = "1935 yılında tedavüle çıkarılmış, farklı dönemlerde çeşitli tasarımlarla basılmıştır.",
                },
                new Para
                {
                    Id = "bir-lira",
                    Ad = "1 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Çeşitli metaller",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Madeni para",
                    Aciklama = "1934 yılında tedavüle çıkarılan Cumhuriyet madeni para değerlerindendir.",
                },
                new Para
                {
                    Id = "iki-bucuk-lira",
                    Ad = "2,5 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Çeşitli metaller",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Madeni para",
                    Aciklama = "1960 yılında madeni para serisine katılmıştır.",
                },
                new Para
                {
                    Id = "bes-lira",
                    Ad = "5 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Çeşitli metaller",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Madeni para",
                    Aciklama = "1974 yılında tedavüle çıkarılan yüksek değerli madeni paralardandır.",
                },
                new Para
                {
                    Id = "on-lira",
                    Ad = "10 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Çeşitli metaller",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Madeni para",
                    Aciklama = "1981 yılında madeni para olarak tedavüle çıkarılmıştır.",
                },
                new Para
                {
                    Id = "yirmi-lira",
                    Ad = "20 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Çeşitli metaller",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Madeni para",
                    Aciklama = "1984 yılında tedavüle çıkarılmıştır.",
                },
                new Para
                {
                    Id = "yirmi-bes-lira",
                    Ad = "25 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Çeşitli metaller",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Madeni para",
                    Aciklama = "1985 yılında tedavüle çıkarılmıştır.",
                },
                new Para
                {
                    Id = "elli-lira",
                    Ad = "50 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Çeşitli metaller",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Madeni para",
                    Aciklama = "1984 yılında tedavüle çıkarılmıştır.",
                },
                new Para
                {
                    Id = "yuz-lira",
                    Ad = "100 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Çeşitli metaller",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Madeni para",
                    Aciklama = "1984 yılında tedavüle çıkarılmıştır.",
                },
                new Para
                {
                    Id = "bes-yuz-lira",
                    Ad = "500 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Çeşitli metaller",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Madeni para",
                    Aciklama = "1989 yılında tedavüle çıkarılmıştır.",
                },
                new Para
                {
                    Id = "bin-lira",
                    Ad = "1.000 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Çeşitli metaller",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Madeni para",
                    Aciklama = "1990 yılında tedavüle çıkarılmıştır.",
                },
                new Para
                {
                    Id = "iki-bin-bes-yuz-lira",
                    Ad = "2.500 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Çeşitli metaller",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Madeni para",
                    Aciklama = "1991 yılında tedavüle çıkarılmıştır.",
                },
                new Para
                {
                    Id = "bes-bin-lira",
                    Ad = "5.000 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Çeşitli metaller",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Madeni para",
                    Aciklama = "1992 yılında tedavüle çıkarılmıştır.",
                },
                new Para
                {
                    Id = "on-bin-lira",
                    Ad = "10.000 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Çeşitli metaller",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Madeni para",
                    Aciklama = "1994 yılında tedavüle çıkarılmıştır.",
                },
                new Para
                {
                    Id = "yirmi-bes-bin-lira",
                    Ad = "25.000 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Çeşitli metaller",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Madeni para",
                    Aciklama = "1995 yılında tedavüle çıkarılmıştır.",
                },
                new Para
                {
                    Id = "elli-bin-lira",
                    Ad = "50.000 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Çeşitli metaller",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Madeni para",
                    Aciklama = "1996 yılında tedavüle çıkarılmıştır.",
                },
                new Para
                {
                    Id = "yuz-bin-lira",
                    Ad = "100.000 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Çeşitli metaller",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Madeni para",
                    Aciklama = "1999 yılında tedavüle çıkarılmıştır.",
                },
                new Para
                {
                    Id = "iki-yuz-elli-bin-lira",
                    Ad = "250.000 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Çeşitli metaller",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Madeni para",
                    Aciklama = "2002 yılında tedavüle çıkarılmıştır.",
                },

                // CUMHURİYET DÖNEMİ KAĞIT PARA ÖRNEKLERİ

                new Para
                {
                    Id = "elli-kurus-banknot",
                    Ad = "50 Kuruş",
                    Donem = "Cumhuriyet",
                    Maden = "Kâğıt",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Banknot",
                    Aciklama = "Cumhuriyet döneminde farklı emisyon gruplarında basılan küçük değerli banknotlardan biridir.",
                },
                new Para
                {
                    Id = "bir-lira-banknot",
                    Ad = "1 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Kâğıt",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Banknot",
                    Aciklama = "1927 yılında dolaşıma çıkarılan ilk Cumhuriyet banknotları arasında yer alır.",
                },
                new Para
                {
                    Id = "iki-bucuk-lira-banknot",
                    Ad = "2,5 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Kâğıt",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Banknot",
                    Aciklama = "Cumhuriyet döneminin farklı emisyonlarında basılmış banknot değerlerinden biridir.",
                },
                new Para
                {
                    Id = "bes-lira-banknot",
                    Ad = "5 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Kâğıt",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Banknot",
                    Aciklama = "İlk Cumhuriyet banknotları arasında yer almış, sonraki emisyonlarda da basılmıştır.",
                },
                new Para
                {
                    Id = "on-lira-banknot",
                    Ad = "10 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Kâğıt",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Banknot",
                    Aciklama = "Cumhuriyet döneminde uzun yıllar kullanılan banknot değerlerindendir.",
                },
                new Para
                {
                    Id = "yirmi-lira-banknot",
                    Ad = "20 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Kâğıt",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Banknot",
                    Aciklama = "Cumhuriyet döneminin ilerleyen yıllarında basılan banknot değerlerindendir.",
                },
                new Para
                {
                    Id = "elli-lira-banknot",
                    Ad = "50 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Kâğıt",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Banknot",
                    Aciklama = "İlk emisyon grubundan itibaren farklı tasarımlarla çıkarılan banknot değeridir.",
                },
                new Para
                {
                    Id = "yuz-lira-banknot",
                    Ad = "100 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Kâğıt",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Banknot",
                    Aciklama = "1927 yılındaki ilk banknot grubunda bulunan ve sonraki yıllarda da basılan kupürdür.",
                },
                new Para
                {
                    Id = "bes-yuz-lira-banknot",
                    Ad = "500 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Kâğıt",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Banknot",
                    Aciklama = "İlk Cumhuriyet banknotları arasında yer alan yüksek değerli kupürlerden biridir.",
                },
                new Para
                {
                    Id = "bin-lira-banknot",
                    Ad = "1.000 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Kâğıt",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Banknot",
                    Aciklama = "İlk emisyon grubundan başlayarak farklı dönemlerde basılan banknot değeridir.",
                },
                new Para
                {
                    Id = "bes-bin-lira-banknot",
                    Ad = "5.000 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Kâğıt",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Banknot",
                    Aciklama = "Yüksek enflasyon döneminde dolaşıma giren yüksek değerli banknotlardan biridir.",
                },
                new Para
                {
                    Id = "on-bin-lira-banknot",
                    Ad = "10.000 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Kâğıt",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Banknot",
                    Aciklama = "Cumhuriyet döneminin yüksek değerli banknotları arasında yer alır.",
                },
                new Para
                {
                    Id = "yirmi-bin-lira-banknot",
                    Ad = "20.000 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Kâğıt",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Banknot",
                    Aciklama = "Eski Türk lirasının yüksek kupürlü banknotlarından biridir.",
                },
                new Para
                {
                    Id = "elli-bin-lira-banknot",
                    Ad = "50.000 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Kâğıt",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Banknot",
                    Aciklama = "Yüksek değerli banknotların yaygınlaştığı dönemde basılmıştır.",
                },
                new Para
                {
                    Id = "yuz-bin-lira-banknot",
                    Ad = "100.000 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Kâğıt",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Banknot",
                    Aciklama = "Eski Türk lirasının yüksek değerli banknotlarından biridir.",
                },
                new Para
                {
                    Id = "iki-yuz-elli-bin-lira-banknot",
                    Ad = "250.000 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Kâğıt",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Banknot",
                    Aciklama = "Yedinci emisyon grubunda yer alan yüksek kupürlü banknot değeridir.",
                },
                new Para
                {
                    Id = "bes-yuz-bin-lira-banknot",
                    Ad = "500.000 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Kâğıt",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Banknot",
                    Aciklama = "Yedinci emisyon grubunda basılan yüksek değerli banknotlardan biridir.",
                },
                new Para
                {
                    Id = "bir-milyon-lira-banknot",
                    Ad = "1.000.000 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Kâğıt",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Banknot",
                    Aciklama = "Altı sıfır atılmadan önce kullanılan ve 2005 reformunda 1 Yeni Türk lirasına karşılık gelen banknottur.",
                },
                new Para
                {
                    Id = "bes-milyon-lira-banknot",
                    Ad = "5.000.000 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Kâğıt",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Banknot",
                    Aciklama = "Yedinci emisyon grubunun yüksek kupürlü banknotları arasında yer alır.",
                },
                new Para
                {
                    Id = "on-milyon-lira-banknot",
                    Ad = "10.000.000 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Kâğıt",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Banknot",
                    Aciklama = "Altı sıfır atılmadan önce dolaşımda bulunan yüksek değerli banknotlardan biridir.",
                },
                new Para
                {
                    Id = "yirmi-milyon-lira-banknot",
                    Ad = "20.000.000 Lira",
                    Donem = "Cumhuriyet",
                    Maden = "Kâğıt",
                    Devlet = "Osmanlı Sonrası Türkiye",
                    Tur = "Banknot",
                    Aciklama = "Yedinci emisyon grubunun en yüksek kupürlü banknot değeridir.",
                },

            };

            Paralar = tumParalar
             .Where(p =>
                 (string.IsNullOrWhiteSpace(Ara) ||
                  p.Ad.Contains(Ara.Trim(),
                  System.StringComparison.OrdinalIgnoreCase) ||
                  p.Aciklama.Contains(Ara.Trim(),
                  System.StringComparison.OrdinalIgnoreCase))
                 &&
                 (string.IsNullOrWhiteSpace(Donem) ||
                  p.Devlet == Donem)
                 &&
                 (string.IsNullOrWhiteSpace(ParaTuru) ||
                  string.Equals(p.Tur, ParaTuru,
                  System.StringComparison.OrdinalIgnoreCase))
             )
             .ToList();
        }
    }

    public class Uygarlik
    {
        public string Ad { get; set; } = "";
        public string Tarih { get; set; } = "";
        public string Aciklama { get; set; } = "";
        public string Emoji { get; set; } = "";
        public string Sinif { get; set; } = "";
    }

    public class Para
    {
        public string ikiYuzGorsel { get; set; } = "";
        public string OnYuzGorsel { get; set; } = "";
        public string ArkaYuzGorsel { get; set; } = "";
        public string Id { get; set; } = "";
        public string Ad { get; set; } = "";
        public string Donem { get; set; } = "";
        public string Maden { get; set; } = "";
        public string Tur { get; set; } = "";
        public string Aciklama { get; set; } = "";
        public string Devlet { get; set; } = "";
    }
}
