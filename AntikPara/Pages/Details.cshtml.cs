using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;

namespace AntikPara.Pages
{
    public class DetailsModel : PageModel
    {
        public ParaDetay? SecilenPara { get; set; }

        public void OnGet(string id)
        {
            var paralar = new List<ParaDetay>
            {

                // Büyük Selçuklu Devleti Paralar

                new ParaDetay
                {
                    
                    Id = "tugrul-bey-dinari",
                    Ad = "Tuğrul Bey Dinarı",
                    Devlet = "Büyük Selçuklu",
                    Donem = "Kuruluş Dönemi",
                    Tur = "Dinar",
                    Maden = "Altın",
                    Hukumdar = "Tuğrul Bey",
                    Tarih = "1041-1063",
                    Darphane = "Nişabur Darphanesi",
                    Agirlik = "4,1g",
                    Aciklama = "Tuğrul Bey dönemi, Büyük Selçuklu Devleti'nin kuruluşunun ve Türklerin İslam dünyasında güçlü bir siyasi otorite hâline gelmesinin başlangıcını temsil etmektedir. 1040 yılında gerçekleşen Dandanakan Savaşı'nda Gazneliler karşısında kazanılan zafer, Selçukluların bağımsız bir devlet kurmasını sağlamıştır. Tuğrul Bey, Horasan merkezli hâkimiyetini zamanla İran ve Irak'a doğru genişletmiş, devletin askerî ve idari teşkilatlanmasını güçlendirmiştir. 1055 yılında Bağdat'a girerek Abbâsî Halifeliği üzerindeki Büveyhî etkisine son vermesi, Selçukluların İslam dünyasındaki siyasi konumunu daha da güçlendirmiştir." +
                    "Bu dönemde basılan altın dinarlar, yeni kurulan devletin ekonomik bağımsızlığını ve hükümdarlık otoritesini ortaya koyan önemli tarihî belgelerdir. Özellikle Rey gibi önemli şehirlerde gerçekleştirilen para basım faaliyetleri, Selçukluların ekonomik merkezler üzerindeki hâkimiyetini göstermektedir. Altın dinarlar, ticaretin gelişmesine ve farklı bölgeler arasındaki ekonomik ilişkilerin sürdürülmesine katkıda bulunmuştur." +
                    "Sikkenin üzerinde hükümdarın adı ve hükümdarlık unvanları önemli bir yer tutmaktadır. Özellikle \"Es-Sultânü'l-Muazzam\" (Yüce Sultan) ve \"Şâhânşâh\" (Hükümdarlar hükümdarı) ifadeleri, Tuğrul Bey'in siyasi gücünü ve üstün yönetim konumunu vurgulamaktadır. Arap harfleriyle işlenen kitabeler, İslamî para geleneğinin Selçuklu sanatına yansımasını göstermektedir. Dairevi yazı düzeni ve merkezî kitabe yerleşimi, dönemin sikke tasarım anlayışının karakteristik özelliklerindendir." +
                    "Tuğrul Bey Dinarı, yalnızca ekonomik bir ödeme aracı değil, aynı zamanda yeni kurulan Büyük Selçuklu Devleti'nin bağımsızlığını, siyasi meşruiyetini ve İslam dünyasındaki yükselişini temsil eden önemli bir tarihî eserdir.",
                    OnYuzGorsel ="Tugrul-Bey-Dinari-on-yuz.png",
                    ArkaYuzGorsel ="Tugrul-Bey-Dinari-arka-yuz.png",
                },

                new ParaDetay
                {
                    
                    Id = "alp-arslan-dinari",
                    Ad = "Alp Arslan Dinarı",
                    Devlet = "Büyük Selçuklu",
                    Donem = "Yükselme Dönemi",
                    Tur = "Dinar",
                    Maden = "Altın",
                    Hukumdar = "Alp Arslan",
                    Tarih = "1063-1072",
                    Darphane = "Rey Darphanesi",
                    Agirlik = "2,34",
                    Aciklama = "Alp Arslan dönemi, Büyük Selçuklu Devleti'nin askerî gücünün ve siyasi nüfuzunun önemli ölçüde arttığı bir dönemdir. 1063 yılında tahta çıkan Alp Arslan, devletin sınırlarını genişletmek ve doğu-batı yönündeki hâkimiyetini güçlendirmek amacıyla çeşitli seferler düzenlemiştir. Bu dönemin en önemli gelişmesi, 1071 yılında Bizans İmparatorluğu'na karşı kazanılan Malazgirt Zaferi'dir. Bu zafer, Anadolu'nun Türk yerleşimine açılmasında önemli bir dönüm noktası olmuş ve bölgenin siyasi yapısında büyük değişikliklere zemin hazırlamıştır. Alp Arslan, Kafkasya ve Orta Asya yönündeki faaliyetleriyle de Selçuklu hâkimiyetini genişletmiştir.\r\n\r\nAlp Arslan döneminde basılan altın dinarlar, devletin askerî başarılarının ve siyasi gücünün ekonomik alandaki yansımalarını göstermektedir. Altın para basımı, Selçuklu yönetiminin mali imkânlarını ve ticari faaliyetlerini desteklemiştir. Rey gibi önemli merkezlerde basılan sikkeler, devletin ekonomik organizasyonunun ve bölgesel ticaret üzerindeki etkisinin geliştiğini ortaya koymaktadır.\r\n\r\nSikkenin üzerinde hükümdarın adı ve siyasi-dinî otoritesini ifade eden unvanlar bulunmaktadır. Özellikle \"Melikü'l-İslam\" (İslam'ın hükümdarı) ifadesi, Alp Arslan'ın İslam dünyasındaki konumunu ve dinî meşruiyetini vurgulamaktadır. Arap harfleriyle oluşturulan kitabeler, dairesel bir düzen içerisinde sikkenin yüzeyine yerleştirilmiştir. Yazılı unsurların ön plana çıkarılması, İslamî sikke geleneğinin etkisini ve hükümdarın kimliğini gelecek nesillere aktarma amacını yansıtmaktadır.\r\n\r\nAlp Arslan Dinarı, Malazgirt Zaferi gibi önemli tarihî gelişmelerin yaşandığı bir dönemin ekonomik ve siyasi yapısını yansıtmaktadır. Üzerindeki hükümdarlık ifadeleri, Büyük Selçuklu Devleti'nin askerî başarılarının yanı sıra siyasi otoritesini ve İslam dünyasındaki güçlü konumunu da temsil etmektedir.",
                    OnYuzGorsel ="Alp-Arslan-Dinari-on-yuz.png",
                    ArkaYuzGorsel ="Alp-Arslan-Dinari-arka-yuz.png",
                },

                new ParaDetay
                {
                    
                    Id = "meliksah-dinari",
                    Ad = "Melikşah dinarı",
                    Devlet = "Büyük Selçuklu",
                    Donem = "Yükselme Dönemi",
                    Tur = "Dinar",
                    Maden = "Altın",
                    Hukumdar = "Melikşah",
                    Tarih = "1072-1092",
                    Darphane = "İsfahan Darphanesi",
                    Agirlik = "4,5g",
                    Aciklama = "Melikşah dönemi, Büyük Selçuklu Devleti'nin siyasi, askerî, ekonomik ve kültürel açıdan en güçlü dönemlerinden biri olarak kabul edilmektedir. 1072 yılında tahta çıkan Melikşah, babası Alp Arslan'dan devraldığı geniş toprakları koruyarak devletin sınırlarını daha da genişletmiştir. Bu dönemde İran, Irak, Horasan, Suriye ve Anadolu'nun önemli bölgelerinde Selçuklu etkisi güçlenmiştir. Devlet yönetiminde vezir Nizâmülmülk önemli görevler üstlenmiş, merkezi yönetimin güçlendirilmesi ve idari düzenin geliştirilmesi için çalışmalar yürütmüştür. Nizamiye Medreselerinin yaygınlaşması, bilim, eğitim ve kültür faaliyetlerinin gelişmesine katkı sağlamıştır.\r\n\r\nMelikşah döneminde ticaret yollarının güvenliği, tarımsal üretim ve şehirlerin gelişmesi devletin ekonomik gücünü desteklemiştir. Geniş bir coğrafyada sürdürülen ticari faaliyetler, para dolaşımının ve darphane üretiminin önemini artırmıştır. Bu süreçte basılan altın dinarlar, devletin ekonomik imkânlarını ve farklı bölgeler üzerindeki siyasi hâkimiyetini gösteren önemli belgeler hâline gelmiştir.\r\n\r\nSikkenin üzerinde hükümdarın ismi, sultanlık unvanları ve dönemin siyasi-dinî yapısını yansıtan kitabeler önemli bir yer tutmaktadır. Arap harfleriyle işlenen yazılar, İslamî sikke sanatının özelliklerini yansıtırken dairevi yazı kuşakları ve merkezî kitabe düzeni sikkenin tasarımını oluşturmaktadır. Hükümdarın adının para üzerinde yer alması, onun egemenliğinin farklı bölgelerde tanınmasını sağlayan sembolik unsurlardan biridir. Yazıların düzenli ve belirgin biçimde kullanılması, dönemin hat sanatının ve para basım geleneğinin gelişimini göstermektedir.\r\n\r\nMelikşah Dinarı, Büyük Selçuklu Devleti'nin siyasi ve ekonomik açıdan zirveye ulaştığı dönemin önemli temsilcilerindendir. Üzerindeki kitabeler ve yazılı unsurlar, hükümdarın otoritesini ve devletin İslam dünyasındaki güçlü konumunu yansıtırken altın madeninden üretilmiş olması da dönemin ekonomik gücüne ışık tutmaktadır.",
                    OnYuzGorsel ="Melik-Sah-Dinari-on-yuz.png",
                    ArkaYuzGorsel ="Melik-Sah-Dinari-arka-yuz.png",
                },

                  new ParaDetay
                {
                    Id = "musa-yabgu-dinari",
                    Ad = "Musa Yabgu Dinarı",
                    Devlet = "Büyük Selçuklu",
                    Donem = "Kuruluş Dönemi",
                    Tur = "Dinar",
                    Maden = "Altın",
                    Hukumdar = "Musa Yabgu",
                    Tarih = "1043-1055",
                    Darphane = "Herat Darphanesi",
                    Agirlik = "4,25g",
                    Aciklama =" Musa Yabgu, Selçuklu hanedanının erken döneminde önemli siyasi ve askerî faaliyetlerde bulunan hanedan üyelerinden biridir. Selçuklu ailesinin Horasan ve çevresinde güç kazandığı süreçte hanedan mensupları farklı bölgelerde siyasi nüfuz elde etmiş ve Selçuklu hâkimiyetinin genişlemesine katkıda bulunmuştur. Büyük Selçuklu Devleti'nin kuruluşunun ardından hanedan üyeleri arasında farklı bölgelerin yönetiminin paylaşılması, geniş coğrafyalarda siyasi kontrolün sağlanmasında etkili olmuştur. Musa Yabgu'nun faaliyetleri, Selçuklu hanedanının erken dönem yönetim yapısını ve bölgesel güç ilişkilerini anlamak açısından önem taşımaktadır.\r\n\r\nMusa Yabgu adına atfedilen altın dinarlar, hanedan üyelerinin siyasi otoritelerini ve ekonomik güçlerini anlamak açısından dikkat çekici örneklerdir. Altın madeninden üretilen bu sikkeler, dönemin ticari faaliyetleri ve para basım geleneği hakkında bilgiler sunmaktadır. Para basımı, yalnızca ekonomik ihtiyaçların karşılanmasını değil, aynı zamanda hükümdarın kendi yönetim bölgesindeki siyasi varlığının gösterilmesini de sağlamıştır.\r\n\r\nSikkenin üzerinde yer alan \"el-Melikü'l-Âdil\" (Adaletli hükümdar) unvanı, dönemin hükümdarlık anlayışında önemli bir yere sahip olan adalet kavramını temsil etmektedir. Arap harfleriyle oluşturulan kitabeler, hükümdarın ismini ve siyasi kimliğini ön plana çıkarmaktadır. Dairevi yazı düzeni ve merkezî kitabe yerleşimi, İslam dünyasında yaygın olarak kullanılan sikke tasarım geleneğinin özelliklerini yansıtmaktadır.\r\n\r\nMusa Yabgu Dinarı, Selçuklu hanedanının erken dönem siyasi yapısını, hükümdarlık anlayışını ve ekonomik faaliyetlerini incelemek açısından önemli bir tarihî kaynaktır. Üzerindeki unvanlar, yalnızca hükümdarın kimliğini belirtmekle kalmayıp dönemin siyasi meşruiyet anlayışı ve yönetim kültürü hakkında da bilgi vermektedir.",
                    OnYuzGorsel ="musa-yabgu-dinari-onyuz.png",
                    ArkaYuzGorsel ="musa-yabgu-dinari-arkayuz.png",
                },
                 new ParaDetay
                   {
                    Id = "arslan-yabgu-felsi",
                    Ad = "Arslan Yabgu Felsi",
                    Devlet ="Büyük Selçuklu",
                    Donem = "Kuruluş Dönemi",
                    Tur = "Fels",
                    Maden = "Bakır",
                    Hukumdar = "Arslan Yabgu",
                    Tarih = "1009-1025",
                    Darphane = "Nevai Kermine Bölgesi ",
                    Agirlik = "2,58/2,28g",
                    Aciklama =" Arslan Yabgu, Büyük Selçuklu Devleti'nin kuruluşundan önceki dönemde Selçuklu hanedanının siyasi ve askerî gücünün oluşmasında önemli rol oynayan isimlerden biridir. Selçuklu ailesinin Oğuz Türkleri arasındaki nüfuzunun artmasında etkili olmuş ve hanedanın erken dönem siyasi faaliyetlerinde ön plana çıkmıştır. Bu dönemde Selçuklu toplulukları, Karahanlılar ve Gazneliler gibi güçlü devletlerin hâkim olduğu bölgelerde siyasi varlıklarını kabul ettirmeye çalışmıştır. Hanedan üyeleri arasındaki mücadeleler ve bölgesel hâkimiyet arayışları, ilerleyen yıllarda Büyük Selçuklu Devleti'nin kuruluşuna zemin hazırlamıştır.\r\n\r\nArslan Yabgu'ya atfedilen bakır fels, Selçuklu hanedanının erken dönem para basım faaliyetlerini yansıtan dikkat çekici örneklerden biridir. Kermîne'de basıldığı belirtilen bu sikke, Selçukluların devletleşme sürecinden önce de para basımıyla ilişkili siyasi ve ekonomik faaliyetlerde bulunduğunu göstermektedir. Bakır felsler, genellikle günlük alışverişlerde ve yerel ticari faaliyetlerde kullanılan para birimleri arasında yer almaktadır.\r\n\r\nSikkenin üzerinde bulunan \"Yabgu\" ve \"Muizzü'd-Devle\" ifadeleri, dönemin siyasi kimliğini ve hükümdarlık anlayışını yansıtan önemli yazılı unsurlardır. Arap harfleriyle oluşturulan kitabeler, erken Selçuklu döneminde İslamî yazı geleneğinin benimsendiğini göstermektedir. Yazıların sikkenin dairesel yüzeyine yerleştirilmesi, dönemin para tasarım anlayışının özelliklerini yansıtmaktadır. Bu ifadeler, yalnızca sikkenin kime ait olduğunu belirtmekle kalmayıp siyasi otoriteyi ve hanedan kimliğini de temsil etmektedir.\r\n\r\nArslan Yabgu Felsi'nin tarihî önemi, erken Selçuklu hanedanının siyasi varlığını ve para basım faaliyetlerini göstermesinden kaynaklanmaktadır. Sikkenin aidiyeti üzerine yapılan araştırmalar, erken dönem Selçuklu tarihinin aydınlatılmasında nümismatik çalışmaların ne kadar önemli olduğunu ortaya koymaktadır.",
                    OnYuzGorsel ="arslan-yabgu-felsi-onyuz.png",
                    ArkaYuzGorsel ="arslan-yabgu-felsi-arkayuz.png",

                    },
                    new ParaDetay
                    {
                        Id = "musa-yabgu-felsi",
                        Ad = "Musa Yabgu Felsi",
                        Devlet = "Büyük Selçuklu",
                        Donem = "Kuruluş Dönemi",
                        Tur = "Fels",
                        Maden = "Bakır",
                        Hukumdar = "Musa Yabgu",
                        Tarih = "1024-1024",
                        Darphane = "Kermine Şehri",
                        Agirlik = "2,28/2,58g",
                        Aciklama ="Musa Yabgu, Selçuklu hanedanının erken dönem siyasi yapılanmasında etkili olan hanedan mensuplarından biridir. Büyük Selçuklu Devleti'nin kuruluşundan önce Selçuklu ailesi, Oğuz boyları arasındaki nüfuzunu artırarak Horasan ve çevresinde siyasi güç elde etmeye çalışmıştır. Bu süreçte hanedan üyeleri farklı bölgelerde faaliyet göstermiş ve Selçuklu topluluklarının siyasi bir birlik oluşturmasına katkıda bulunmuştur. 1040 yılında gerçekleşen Dandanakan Savaşı'na giden süreçte ortaya çıkan siyasi ve askerî gelişmeler, Selçukluların Gazneliler karşısında güç kazanmasının ve bağımsız bir devlet kurmasının temelini oluşturmuştur.\r\n\r\nMusa Yabgu'ya atfedilen bakır felsler, Selçuklu hanedanının erken dönem ekonomik faaliyetleri ve para basım geleneği hakkında bilgi sunmaktadır. Bakırdan üretilen bu sikkeler, altın ve gümüş paralara kıyasla daha çok günlük alışverişlerde ve yerel ticari faaliyetlerde kullanılan para birimleri arasında değerlendirilir. Bu durum, erken Selçuklu döneminde ekonomik hayatın yalnızca değerli madenlerden üretilen paralarla sınırlı olmadığını göstermektedir.\r\n\r\nSikkenin üzerinde bulunan yazılı ifadeler ve kitabe düzeni, dönemin Selçuklu para sanatının önemli özelliklerini yansıtmaktadır. Arap harfleriyle hazırlanan yazılar, hükümdarlık kimliğinin ve siyasi otoritenin ifade edilmesinde temel unsur olarak kullanılmıştır. Dairesel yazı düzeni, sikkenin yüzeyinin değerlendirilme biçimini ve İslamî para geleneğinin etkisini göstermektedir. Yazılı unsurlar, paranın aidiyetini ve hükümdarın siyasi kimliğini belirtmenin yanı sıra dönemin kültürel ve sanatsal anlayışını da yansıtmaktadır.\r\n\r\nMusa Yabgu Felsi, Selçuklu hanedanının devletleşme sürecinden önceki siyasi ve ekonomik faaliyetlerini anlamak açısından önemli bir nümismatik eserdir. Bakır madeninden üretilmesi, yazılı kompozisyonu ve erken dönem Selçuklu tarihiyle ilişkisi, bu sikkeyi Türk-İslam para tarihinin dikkat çekici örneklerinden biri hâline getirmektedir.",
                        OnYuzGorsel ="musa-yagbu-felsi-onyuz.png",
                    ArkaYuzGorsel ="musa-yagbu-felsi-arkayuz.png",
                    },

                    // Anadolu Selçuklu Devleti Paralar

                     new ParaDetay
                    {
                        Id = "birinci-giyaseddin-keyhusrev-felsi",
                        Ad = "Gıyadeddun Keyhüsrev felsi",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Yükselme Dönemi",
                        Tur = "Fels",
                        Maden = "Bakır",
                        Hukumdar = "1.Gıyaseddin Keyhüsrev",
                        Tarih = "1205-1206",
                        Darphane = "Kayseri/Malatya",
                        Agirlik = "2,05g",
                        Aciklama ="Sikkenin bir yüzünde mızrak tutan atlı hükümdar tasviri, diğer yüzünde ise hükümdarın adı ve unvanı bulunmaktadır. Malatya'da basılmıştır.",

                    },

                     new ParaDetay
                    {
                        Id = "birinci-giyaseddin-keyhusrev-dirhemi",
                        Ad = "Gıyaseddin Keyhüsrev Dirhemi",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Yükselme Dönemi",
                        Tur = "Dirhem",
                        Maden = "Gümüş",
                        Hukumdar = "1.Gıyaseddin Keyhüsrev",
                        Tarih = "1206-1207",
                        Darphane = "Malatya",
                        Agirlik = "3,038g",
                        Aciklama ="Sikkenin bir yüzünde halifenin adı ve İslamî ifadeler, diğer yüzünde ise Sultan I. Gıyaseddin Keyhüsrev'in adı ve hükümdarlık unvanları bulunmaktadır.",

                    },

                    new ParaDetay
                    {
                        Id = "birinci-giyaseddin-keyhusrev-yarim-dirhemi",
                        Ad = "Gıyaseddin Keyhüsrev Yarım Dirhem",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Yükselme Dönemi",
                        Tur = "Yarım Dirhem",
                        Maden = "Gümüş",
                        Hukumdar = "1.Gıyaseddin Keyhüsrev",
                        Tarih = "1205-1211",
                        Darphane = "Malatya",
                        Agirlik = "1,4/1,5",
                        Aciklama = "Nısfiye adı verilen yarım dirhem, dönemin küçük değerli gümüş paralarından biridir. Malatya Darphanesi'nde basılmıştır.",

                    }, 

                    new ParaDetay
                    {
                        Id = "birinci-alaeddin-keykubad-dinari",
                        Ad = "Alaeddin Keykubad Dinarları",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Yükselme Dönemi",
                        Tur = "Dinar",
                        Maden = "Altın",
                        Hukumdar = "1.Alaeddin Keykubad",
                        Tarih = "1218-1219",
                        Darphane = "Konya",
                        Agirlik = "2,86g",
                        Aciklama = "I. Alaeddin Keykubad döneminde basılan ilk altın dinar örneklerindendir. Üzerinde Abbasi halifesinin adı, hükümdarın adı ve unvanları ile darp bilgileri bulunmaktadır.",
                    }, new ParaDetay
                    {
                        Id = "sir-u-hursid-aslan-ve-gunes-dirhemi",
                        Ad = "Şîr ü Hurşîd (Aslan ve Güneş) Dirhemi",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Gerileme Dönemi",
                        Tur = "Dirhem",
                        Maden = "Gümüş",
                        Hukumdar = "2.Gıyaseddin Keyhüsrev",
                        Tarih = "1240-1241",
                        Darphane = "Sivas",
                        Agirlik = "2,9g",
                        Aciklama = " Bir yüzünde aslan ve güneş tasviri, diğer yüzünde hükümdarın adı ve unvanları bulunmaktadır.",

                    }, new ParaDetay
                    {
                        Id = "ikinci-giyaseddin-keyhusrev-dinari",
                        Ad = "2.Gıyaseddin Keyhüsrev Dinarı",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Gerileme Dönemi",
                        Tur = "Dinar",
                        Maden = "Altın",
                        Hukumdar = "2.Gıyaseddin Keyhüsrev",
                        Tarih = "1237",
                        Darphane = "Konya",
                        Agirlik = "4,3g",
                        Aciklama = "Altın olarak basılan bu sikkenin üzerinde hükümdarın adı ve unvanları ile Abbasi halifesinin adı bulunmaktadır.",

                    }, new ParaDetay
                    {
                        Id = "ikinci-giyaseddin-keyhusrev-suvari-tasvirli-felsi",
                        Ad = "2.Gıyaseddin Keyhüsrev Süvari Tasvirli Felsi",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem ="Gerileme Dönemi",
                        Tur = "Fels",
                        Maden = "Bakır",
                        Hukumdar = "2.Gıyaseddin Keyhüsrev",
                        Tarih = "1237-1246",
                        Darphane = "Ankara",
                        Agirlik = "4,90g",
                        Aciklama = "Bakır sikkelerin bazı örneklerinde at üzerinde kılıç taşıyan süvari tasviri bulunmaktadır.",

                    }, new ParaDetay
                    {
                        Id = "ikinci-giyaseddin-keyhusrev-hetum-ortak-dirhemi",
                        Ad = "2.Gıyaseddin Keyhüsrev Hetum Ortak Dirhemi",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem ="Gerileme Dönemi",
                        Tur = "Dirhem",
                        Maden = "Gümüş",
                        Hukumdar = "2.Gıyaseddin Keyhüsrev ve Hetum",
                        Tarih = "1239",
                        Darphane = "sis",
                        Agirlik = "2,75g",
                        Aciklama = "II. Gıyaseddin Keyhüsrev ile Ermeni Kralı Hetum adına ortak basılan sikkedir. İki hükümdar arasındaki siyasi ilişkileri yansıtır.",

                    }, new ParaDetay
                    {
                        Id = "giyaseddin-keyhüsrev-felsi",
                        Ad = "Gıyaseddin Keyhüsrev Felsi",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem ="Dağılma ve Yıkılış",
                        Tur = "Fels",
                        Maden = "Gümüş",
                        Hukumdar = "1.Gıyaseddin Keyhüsrev",
                        Tarih = "1192-1196",
                        Darphane = "mardin",
                        Agirlik = "1,5g-5g",
                        Aciklama = "I. Gıyâseddin Keyhüsrev döneminde basılan felsler, Anadolu Selçuklu Devleti'nin günlük ekonomik hayatında kullanılan bakır paralardır. Bu sikkelerin bazı örneklerinde Bizans sanatının etkisi görülür. Özellikle insan büstü ve süvari gibi tasvirler, dönemin kültürel etkileşimini yansıtır. Felsler, daha düşük değerli alışverişlerde kullanılan önemli para araçlarıdır.",

                    },new ParaDetay
                    {
                        Id = "ikinci-giyaseddin-keyhusrev-yarim-dirhemi",
                        Ad = "2.Gıyaseddin Keyhüsrev Yarım Dirhemi",
                        Devlet = "Anadolu Selçuklu Devleti", 
                        Donem ="Dağılma ve Yıkılış",
                        Tur = "Nısfiye",
                        Maden = "Gümüş",
                        Hukumdar = "1.Gıyaesddin Keyhüsrev",
                        Tarih = "1192-1196",
                        Darphane = "Konya-Sİvas",
                        Agirlik = "1,40g-1,55g",
                        Aciklama = "Yarım dirhem, tam dirhemin yarısı değerinde olan gümüş bir sikkedir. Anadolu Selçuklu Devleti'nde nısfiye adıyla bilinen bu para, daha küçük miktarlı alışverişlerde kullanılmak üzere basılmıştır. I. Gıyâseddin Keyhüsrev döneminde yarım dirhem basılması, Selçuklu para sisteminin farklı ekonomik ihtiyaçlara cevap verdiğini göstermektedir.",

                    },new ParaDetay
                    {
                        Id = "sir-ü-hursid-aslan-ve-günes-dirhemi",
                        Ad = "Şir-ü Hurişid Aslan ve Gümüş Dirhemi",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem ="Yükselme Dönemi",
                        Tur = "Dirhem",
                        Maden = "Gümüş",
                        Hukumdar = "2.Gıyaseddin Keyhüsrev",
                        Tarih = "1240-1243",
                        Darphane="Konya-Sivas",
                        Agirlik="2,90g-3,08g",
                        Aciklama = "Şîr ü Hurşîd, Farsça aslan ve güneş anlamına gelmektedir. Bu sikkede aslan figürünün arkasında veya üzerinde insan yüzlü bir güneş tasviri yer alır. Aslan güç ve hükümdarlığı, güneş ise farklı kültürlerde aydınlık ve kudret gibi anlamları temsil eder. Bu tasarım, Anadolu Selçuklu sanatının en dikkat çekici sikke örneklerinden biridir. Sikke üzerinde hükümdarın adı ve dönemin halifesine ait ifadeler de bulunmaktadır.",

                    },new ParaDetay
                    {
                        Id = "2.giyaseddin-keyhüsrev-süvari-tasvirli-sikkesi",
                        Ad = "2.Gıyaseddin Keyhüsrev Süvari Tasvirli Sikkesi",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem ="Yükselme Dönemi",
                        Tur = "Süvari-Tasvirli",
                        Maden = "Bakır",
                        Hukumdar = "2.Gıyaseddin Keyhüsrev",
                        Tarih = "1237-1246",
                        Darphane = "Konya-Sivas",
                        Agirlik = "2,8g-3,0g",
                        Aciklama = " Süvari tasvirli sikkelerde at üzerinde bulunan bir hükümdar veya savaşçı figürü yer almaktadır. Atlı figürler, Anadolu Selçuklu sanatında hükümdarlık, güç ve askerî geleneği yansıtan önemli sembollerdendir. Bu tasvirler aynı zamanda Selçukluların Orta Asya ve İran sanat gelenekleriyle olan kültürel bağlarını göstermektedir. Sikkenin üzerindeki yazılar ise hükümdarın kimliğini ve siyasi otoritesini belirtmektedir.",

                    },new ParaDetay
                    {
                        Id = "giyaseddin-keyhusrev-yarim-dirhemi",
                        Ad = "Gıyaseddin Keyhüsrev Yarım Dirhem",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Yükselme Dönemi",
                        Tur = "Yarım Dirhem",
                        Maden = "Gümüş",
                        Hukumdar = "1.Gıyaseddin Keyhüsrev",
                        Tarih = "1205-1211",
                        Darphane = "Malatya",
                        Agirlik = "1,4/1,5",
                        Aciklama = "Nısfiye adı verilen yarım dirhem, dönemin küçük değerli gümüş paralarından biridir. Malatya Darphanesi'nde basılmıştır."
                    },

                    new ParaDetay
                    {
                        Id = "alaeddin-keykubad-dinari",
                        Ad = "I. Alaeddin Keykubad Dinarı",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Yükselme Dönemi",
                        Tur = "Dinar",
                        Maden = "Altın",
                        Hukumdar = "1.Alaeddin Keykubad",
                        Tarih = "1218-1219",
                        Darphane = "Konya",
                        Agirlik = "2,86g",
                        Aciklama = "I. Alaeddin Keykubad döneminde basılan ilk altın dinar örneklerindendir. Üzerinde Abbasi halifesinin adı, hükümdarın adı ve unvanları ile darp bilgileri bulunmaktadır."
                    },
 
                    new ParaDetay
                    {
                        Id = "ikinci-giyaseddin-keyhusrev-tasvirli-felsi",
                        Ad = "II. Gıyaseddin Keyhüsrev Tasvirli Felsi",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Yükselme Dönemi",
                        Tur = "Tasvirli Fels",
                        Maden = "Bakır",
                        Hukumdar = "2.Gıyaseddin Keyhüsrev",
                        Tarih = "1237-1246",
                        Darphane = "Konya-Sivas",
                        Agirlik = "1,50g-4,50g",
                        Aciklama = "II. Gıyâseddin Keyhüsrev döneminde basılan tasvirli felsler, Anadolu Selçuklu Devleti'nin bakır para geleneğinin önemli örneklerindendir. Bu sikkelerde yazıların yanında hayvan, insan ve farklı figürlere yer verilmiştir. Özellikle aslan ve güneş gibi semboller, dönemin sanat anlayışını ve kültürel etkileşimlerini yansıtır. Bakırdan üretilmeleri nedeniyle günlük alışverişlerde kullanılan düşük değerli para türleri arasında yer alırlar."
                    },
                    new ParaDetay
                    {
                        Id = "birinci-mesud-felsi",
                        Ad = "I. Mesud Felsi",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Kuruluş Dönemi",
                        Tur = "Fels",
                        Maden = "Bakır",
                        Hukumdar = "I. Mesud",
                        Tarih = "1116 - 1155",
                        Darphane = "Konya",
                        Agirlik = "4,25g",
                        Aciklama = "I. Mesud dönemine ait bakır felsler, Anadolu Selçuklu Devleti'nin kendi adına para bastırmaya başladığı ilk örnekler arasında yer alır. Bu sikkelerde Bizans para sanatının etkisi görülmektedir. Bazı örneklerinde Bizans imparatorlarının tasvirlerine benzer insan büstleri bulunur."
                    },

                    new ParaDetay
                    {
                        Id = "ikinci-kilic-arslan-dinari",
                        Ad = "II. Kılıç Arslan Dinarı",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Yükselme Dönemi",
                        Tur = "Dinar",
                        Maden = "Altın",
                        Hukumdar = "II. Kılıç Arslan",
                        Tarih = "1156 - 1192",
                        Darphane = "Konya",
                        Agirlik = "4,35g / 4,81g",
                        Aciklama = "II. Kılıç Arslan dinarı, Anadolu Selçuklu Devleti'nin altın para basımının başlangıcını temsil eden önemli sikkelerden biridir. Konya'da basılan erken tarihli örnekleri, devletin ekonomik ve siyasi gücünü ortaya koymaktadır."
                    },

                    new ParaDetay
                    {
                        Id = "ikinci-kilic-arslan-dirhemi",
                        Ad = "II. Kılıç Arslan Dirhemi",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Kuruluş Dönemi",
                        Tur = "Dirhem",
                        Maden = "Gümüş",
                        Hukumdar = "II. Kılıç Arslan",
                        Tarih = "1156 - 1192",
                        Darphane = "Net Bilgi Bulunmamakta",
                        Agirlik = "3,08g",
                        Aciklama = "II. Kılıç Arslan döneminde altın paraların yanında gümüş dirhemler de basılmıştır. Bu sikkelerde yazılar geometrik ve bitkisel süslemelerle birlikte kullanılmıştır."
                    },

                    new ParaDetay
                    {
                        Id = "ikinci-rukneddin-sulaymansah-dinari",
                        Ad = "II. Rükneddin Süleymanşah Dinarı",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Yükselme Dönemi",
                        Tur = "Dinar",
                        Maden = "Altın",
                        Hukumdar = "II. Rükneddin Süleymanşah",
                        Tarih = "1196 - 1204",
                        Darphane = "Konya",
                        Agirlik = "4,35g / 4,81g",
                        Aciklama = "II. Rükneddin Süleymanşah döneminde basılan altın paradır. Devletin ekonomik gücünü ve hükümdarın siyasi otoritesini yansıtır."
                    },

                    new ParaDetay
                    {
                        Id = "ikinci-rukneddin-sulaymansah-dirhemi",
                        Ad = "II. Rükneddin Süleymanşah Dirhemi",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Yükselme Dönemi",
                        Tur = "Dirhem",
                        Maden = "Gümüş",
                        Hukumdar = "II. Rükneddin Süleymanşah",
                        Tarih = "1196 - 1204",
                        Darphane = "Konya",
                        Agirlik = "2,66g / 3,08",
                        Aciklama = "Günlük ticarette ve ekonomik faaliyetlerde kullanılan gümüş paralardan biridir. Üzerindeki yazılar ve süslemeler dönemin kültürel özelliklerini yansıtır."
                    },

                    new ParaDetay
                    {
                        Id = "ikinci-rukneddin-sulaymansah-felsi",
                        Ad = "II. Rükneddin Süleymanşah Felsi",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Yükselme Dönemi",
                        Tur = "Fels",
                        Maden = "Bakır",
                        Hukumdar = "II. Rükneddin Süleymanşah",
                        Tarih = "1196 - 1204",
                        Darphane = "Konya",
                        Agirlik = "5,30g / 6,55g",
                        Aciklama = "Bakırdan üretilen bu para, günlük alışverişlerde kullanılmıştır. Üzerindeki figür ve semboller dönemin sanat anlayışını yansıtır."
                    },

                    new ParaDetay
                    {
                        Id = "izzeddin-keykavus-felsi",
                        Ad = "İzzeddin Keykavus Felsi",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Yıkılış Dönemi",
                        Tur = "Fels",
                        Maden = "Bakır",
                        Hukumdar = "İzzeddin Keykavus",
                        Tarih = "1246 - 1262",
                        Darphane = "Konya ve Sivas",
                        Agirlik = "1,2g / 3,7g",
                        Aciklama = "Bu dönemde ticaretin gelişmesiyle sikke basımı artmıştır. Paraların üzerinde yazılar, geometrik şekiller ve bitkisel süslemeler kullanılmıştır."
                    },

                    new ParaDetay
                    {
                        Id = "izzeddin-keykavus-dirhemi",
                        Ad = "İzzeddin Keykavus Dirhemi",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Yıkılış Dönemi",
                        Tur = "Dirhem",
                        Maden = "Gümüş",
                        Hukumdar = "İzzeddin Keykavus",
                        Tarih = "1246 - 1262",
                        Darphane = "Konya ve Sivas",
                        Agirlik = "4,35g / 4,81g",
                        Aciklama = "Bu dönemde ticaretin gelişmesiyle sikke basımı artmıştır. Paraların üzerinde yazılar, geometrik şekiller ve bitkisel süslemeler kullanılmıştır."
                    },

                    new ParaDetay
                    {
                        Id = "izzeddin-keykavus-dinari",
                        Ad = "İzzeddin Keykavus Dinarı",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Yıkılış Dönemi",
                        Tur = "Dinar",
                        Maden = "Altın",
                        Hukumdar = "İzzeddin Keykavus",
                        Tarih = "1246 - 1262",
                        Darphane = "Konya ve Sivas",
                        Agirlik = "4,35g / 4,81g",
                        Aciklama = "Bu dönemde ticaretin gelişmesiyle sikke basımı artmıştır. Paraların üzerinde yazılar, geometrik şekiller ve bitkisel süslemeler kullanılmıştır."
                    },

                    new ParaDetay
                    {
                        Id = "uc-kardesler-dinari",
                        Ad = "Üç Kardeşler Dinarı",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Yıkılış Dönemi",
                        Tur = "Dinar",
                        Maden = "Altın",
                        Hukumdar = "Üç Kardeşler",
                        Tarih = "1249 - 1257",
                        Darphane = "Net Bilgi Bulunmamakta",
                        Agirlik = "Net Bilgi Bulunmamakta",
                        Aciklama = "Üç kardeşin ortak yönetimi sırasında birlikte adlarına sikkeler bastırılmıştır. Altın ve gümüş paralarda yazılar, bakır paralarda ise tahtta oturan hükümdar tasvirleri görülür."
                    },

                    new ParaDetay
                    {
                        Id = "uc-kardesler-felsi",
                        Ad = "Üç Kardeşler Felsi",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Yıkılış Dönemi",
                        Tur = "Fels",
                        Maden = "Bakır",
                        Hukumdar = "Üç Kardeşler",
                        Tarih = "1249 - 1257",
                        Darphane = "Net Bilgi Bulunmamakta",
                        Agirlik = "Net Bilgi Bulunmamakta",
                        Aciklama = "Üç kardeşin ortak yönetimi sırasında birlikte adlarına sikkeler bastırılmıştır. Altın ve gümüş paralarda yazılar, bakır paralarda ise tahtta oturan hükümdar tasvirleri görülür."
                    },

                    new ParaDetay
                    {
                        Id = "uc-kardesler-dirhemi",
                        Ad = "Üç Kardeşler Dirhemi",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Yıkılış Dönemi",
                        Tur = "Dirhem",
                        Maden = "Gümüş",
                        Hukumdar = "Üç Kardeşler",
                        Tarih = "1249 - 1257",
                        Darphane = "Net Bilgi Bulunmamakta",
                        Agirlik = "Net Bilgi Bulunmamakta",
                        Aciklama = "Üç kardeşin ortak yönetimi sırasında birlikte adlarına sikkeler bastırılmıştır. Altın ve gümüş paralarda yazılar, bakır paralarda ise tahtta oturan hükümdar tasvirleri görülür."
                    },

                    new ParaDetay
                    {
                        Id = "ucuncu-giyaseddin-mesud-dinari",
                        Ad = "III. Gıyaseddin Mesud Dinarı",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Yıkılış Dönemi",
                        Tur = "Dinar",
                        Maden = "Altın",
                        Hukumdar = "III. Gıyaseddin Mesud",
                        Tarih = "Net Bilgi Bulunmamakta",
                        Darphane = "Net Bilgi Bulunmamakta",
                        Agirlik = "Net Bilgi Bulunmamakta",
                        Aciklama = "Bu dönemde sikkelerin iki yüzünde de yazılara yer verilmiştir. Yazılar geometrik ve bitkisel süslemelerle desteklenmiştir."
                    },

                    new ParaDetay
                    {
                        Id = "ucuncu-giyaseddin-mesud-felsi",
                        Ad = "III. Gıyaseddin Mesud Felsi",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Yıkılış Dönemi",
                        Tur = "Fels",
                        Maden = "Bakır",
                        Hukumdar = "III. Gıyaseddin Mesud",
                        Tarih = "Net Bilgi Bulunmamakta",
                        Darphane = "Net Bilgi Bulunmamakta",
                        Agirlik = "Net Bilgi Bulunmamakta",
                        Aciklama = "Bu dönemde sikkelerin iki yüzünde de yazılara yer verilmiştir. Yazılar geometrik ve bitkisel süslemelerle desteklenmiştir."
                    },

                    new ParaDetay
                    {
                        Id = "ucuncu-giyaseddin-mesud-dirhemi",
                        Ad = "III. Gıyaseddin Mesud Dirhemi",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Yıkılış Dönemi",
                        Tur = "Dirhem",
                        Maden = "Gümüş",
                        Hukumdar = "III. Gıyaseddin Mesud",
                        Tarih = "Net Bilgi Bulunmamakta",
                        Darphane = "Net Bilgi Bulunmamakta",
                        Agirlik = "Net Bilgi Bulunmamakta",
                        Aciklama = "Bu dönemde sikkelerin iki yüzünde de yazılara yer verilmiştir. Yazılar geometrik ve bitkisel süslemelerle desteklenmiştir."
                    },

                    new ParaDetay
                    {
                        Id = "ikinci-giyaseddin-mesud-dirhemi",
                        Ad = "II. Gıyaseddin Mesud Dirhemi",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Yıkılış Dönemi",
                        Tur = "Dirhem",
                        Maden = "Gümüş",
                        Hukumdar = "II. Gıyaseddin Mesud",
                        Tarih = "1282 - 1296",
                        Darphane = "Erzincan, Sivas, Maden Lulue",
                        Agirlik = "2,11g / 2,22g",
                        Aciklama = "II. Gıyaseddin Mesud döneminde altın ve gümüş sikkelerde yazılar ön plana çıkmıştır. Bakır sikkelerde ise figürlü tasarımlar kullanılmıştır."
                    },

                    new ParaDetay
                    {
                        Id = "ikinci-giyaseddin-mesud-dinari",
                        Ad = "II. Gıyaseddin Mesud Dinarı",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Yıkılış Dönemi",
                        Tur = "Dinar",
                        Maden = "Altın",
                        Hukumdar = "II. Gıyaseddin Mesud",
                        Tarih = "1282 - 1296",
                        Darphane = "Konya ve Sivas",
                        Agirlik = "4,35g / 4,81g",
                        Aciklama = "II. Gıyaseddin Mesud döneminde altın ve gümüş sikkelerde yazılar ön plana çıkmıştır. Bakır sikkelerde ise figürlü tasarımlar kullanılmıştır."
                    },

                    new ParaDetay
                    {
                        Id = "ikinci-giyaseddin-mesud-felsi",
                        Ad = "II. Gıyaseddin Mesud Felsi",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Yıkılış Dönemi",
                        Tur = "Fels",
                        Maden = "Bakır",
                        Hukumdar = "II. Gıyaseddin Mesud",
                        Tarih = "1282 - 1296",
                        Darphane = "Net Bilgi Bulunmamakta",
                        Agirlik = "1,62g",
                        Aciklama = "II. Gıyaseddin Mesud döneminde altın ve gümüş sikkelerde yazılar ön plana çıkmıştır. Bakır sikkelerde ise figürlü tasarımlar kullanılmıştır."
                    },

                    new ParaDetay
                    {
                        Id = "birinci-izzeddin-keykavus-dirhemi",
                        Ad = "I. İzzeddin Keykavus Dirhemi",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Yükselme Dönemi",
                        Tur = "Dirhem",
                        Maden = "Gümüş",
                        Hukumdar = "I. İzzeddin Keykavus",
                        Tarih = "1211 - 1220",
                        Darphane = "Sivas",
                        Agirlik = "Net Bilgi Bulunmamakta",
                        Aciklama = "I. İzzeddin Keykavus döneminde basılan gümüş paradır. Ticaretin geliştiği dönemde ekonomik faaliyetlerde önemli bir yere sahip olmuştur."
                    },

                    new ParaDetay
                    {
                        Id = "birinci-izzeddin-keykavus-dinari",
                        Ad = "I. İzzeddin Keykavus Dinarı",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Yükselme Dönemi",
                        Tur = "Dinar",
                        Maden = "Altın",
                        Hukumdar = "I. İzzeddin Keykavus",
                        Tarih = "1211 - 1220",
                        Darphane = "Sivas ve Konya",
                        Agirlik = "4,35g / 4,81g",
                        Aciklama = "Altından basılan bu para, Anadolu Selçuklu Devleti'nin ekonomik gücünü ve ticari ilişkilerini göstermektedir."
                    },

                    new ParaDetay
                    {
                        Id = "giyaseddin-keyhusrev-dirhemi",
                        Ad = "Gıyaseddin Keyhüsrev Dirhemi",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Yükselme Dönemi",
                        Tur = "Dirhem",
                        Maden = "Gümüş",
                        Hukumdar = "Gıyaseddin Keyhüsrev",
                        Tarih = "1192 - 1196",
                        Darphane = "Konya ve Sivas",
                        Agirlik = "2,66g / 3,8g",
                        Aciklama = "Malatya'da basılan gümüş sikkelerden biridir. Üzerinde hükümdarın adı ve unvanları ile dönemin İslamî ifadeleri yer almaktadır."
                    },

                    new ParaDetay
                    {
                        Id = "ucuncu-giyaseddin-keyhusrev-felsi",
                        Ad = "III. Gıyaseddin Keyhüsrev Felsi",
                        Devlet = "Anadolu Selçuklu Devleti",
                        Donem = "Dağılma Dönemi",
                        Tur = "Fels",
                        Maden = "Bakır",
                        Hukumdar = "III. Gıyaseddin Keyhüsrev",
                        Tarih = "1266 - 1284",
                        Darphane = "Gümüşbazar, Maden, Madenşehir, Erzincan",
                        Agirlik = "Net Bilgi Bulunmamakta",
                        Aciklama = "III. Gıyaseddin Keyhüsrev döneminde kullanılan bakır paralardan biridir. Moğol etkisinin arttığı dönemin ekonomik ve siyasi koşullarını yansıtır."
                    },

                    //OSMANLI PARA ÖRNEKLERİ

                        new ParaDetay
                    {
                        Id = "akce",
                        Ad = "Akçe",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Kuruluş Dönemi",
                        Tur = "Gümüş sikke",
                        Maden = "Gümüş",
                        Hukumdar = "Orhan Gazi",
                        Tarih = "1326 ve sonrası",
                        Darphane = "Bursa",
                        Agirlik = "Yaklaşık 1-1,2 g",
                        Aciklama = "Osmanlı Devleti'nin ilk temel gümüş para birimidir. Orhan Gazi döneminde basılmış ve uzun yıllar ticarette kullanılmıştır."
                    },

                    new ParaDetay
                    {
                        Id = "mangir",
                        Ad = "Mangır",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Kuruluş Dönemi",
                        Tur = "Bakır sikke",
                        Maden = "Bakır",
                        Hukumdar = "Orhan Gazi ve sonraki padişahlar",
                        Tarih = "14. yüzyıl ve sonrası",
                        Darphane = "Bursa ve diğer darphaneler",
                        Agirlik = "Değişken",
                        Aciklama = "Günlük alışverişlerde kullanılan bakır paradır. Küçük değerli ödemelerde önemli bir yere sahip olmuştur."
                    },

                    new ParaDetay
                    {
                        Id = "pul",
                        Ad = "Pul",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Duraklama Dönemi",
                        Tur = "Küçük değerli para",
                        Maden = "Bakır",
                        Hukumdar = "Kesin olarak belirlenemedi",
                        Tarih = "Kesin tarih belirlenemedi",
                        Darphane = "Kesin olarak belirlenemedi",
                        Agirlik = "Belirtilmedi",
                        Aciklama = "Osmanlı para terminolojisinde küçük değerli para adlandırmalarından biridir."
                    },

                    new ParaDetay
                    {
                        Id = "sultani",
                        Ad = "Sultani",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Yükseliş Dönemi",
                        Tur = "Altın sikke",
                        Maden = "Altın",
                        Hukumdar = "Fatih Sultan Mehmed",
                        Tarih = "1477 ve sonrası",
                        Darphane = "İstanbul",
                        Agirlik = "Yaklaşık 3,45-3,50 g",
                        Aciklama = "Fatih Sultan Mehmed döneminde basılan ilk özgün Osmanlı altın sikkesidir. Venedik dukası örnek alınarak hazırlanmıştır."
                    },

                    new ParaDetay
                    {
                        Id = "esrefi",
                        Ad = "Eşrefi",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Yükseliş Dönemi",
                        Tur = "Altın sikke",
                        Maden = "Altın",
                        Hukumdar = "Yavuz Sultan Selim ve sonraki padişahlar",
                        Tarih = "16. yüzyıl",
                        Darphane = "Mısır",
                        Agirlik = "Örneğe göre değişir",
                        Aciklama = "Memlük para geleneğinden etkilenen altın para çeşididir. Özellikle Mısır ve çevresinde kullanılmıştır."
                    },

                    new ParaDetay
                    {
                        Id = "para-pare",
                        Ad = "Para (Pare)",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Duraklama Dönemi",
                        Tur = "Küçük değerli para",
                        Maden = "Gümüş ve bakır",
                        Hukumdar = "Çeşitli Osmanlı padişahları",
                        Tarih = "17. yüzyıl ve sonrası",
                        Darphane = "Çeşitli Osmanlı darphaneleri",
                        Agirlik = "Değişken",
                        Aciklama = "Osmanlı para sisteminde kullanılan küçük değerli para birimidir. Kuruşun alt birimi olarak da kullanılmıştır."
                    },

                    new ParaDetay
                    {
                        Id = "beslik",
                        Ad = "Beşlik",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Duraklama Dönemi",
                        Tur = "Gümüş sikke",
                        Maden = "Gümüş",
                        Hukumdar = "Çeşitli Osmanlı padişahları",
                        Tarih = "17-19. yüzyıl",
                        Darphane = "Çeşitli darphaneler",
                        Agirlik = "Basım türüne göre değişir",
                        Aciklama = "Beş birim değerindeki para çeşitleri için kullanılan adlandırmadır."
                    },

                    new ParaDetay
                    {
                        Id = "onluk",
                        Ad = "Onluk",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Duraklama Dönemi",
                        Tur = "Gümüş sikke",
                        Maden = "Gümüş",
                        Hukumdar = "Çeşitli Osmanlı padişahları",
                        Tarih = "17-19. yüzyıl",
                        Darphane = "Çeşitli darphaneler",
                        Agirlik = "Basım türüne göre değişir",
                        Aciklama = "On birim değerindeki para çeşitleriyle ilişkilendirilen adlandırmadır."
                    },

                    new ParaDetay
                    {
                        Id = "kurus",
                        Ad = "Kuruş",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Duraklama Dönemi",
                        Tur = "Gümüş sikke",
                        Maden = "Gümüş",
                        Hukumdar = "II. Süleyman",
                        Tarih = "1690 ve sonrası",
                        Darphane = "İstanbul",
                        Agirlik = "Değişken",
                        Aciklama = "Osmanlı Devleti'nin önemli gümüş para birimlerinden biridir. Zaman içerisinde para sisteminin temel birimlerinden biri olmuştur."
                    },

                    new ParaDetay
                    {
                        Id = "zolota",
                        Ad = "Zolota",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Duraklama Dönemi",
                        Tur = "Gümüş sikke",
                        Maden = "Gümüş",
                        Hukumdar = "Çeşitli Osmanlı padişahları",
                        Tarih = "17-19. yüzyıl",
                        Darphane = "Çeşitli darphaneler",
                        Agirlik = "Örneğe göre değişir",
                        Aciklama = "Osmanlı piyasalarında kullanılan gümüş para çeşitlerinden biridir."
                    },

                    new ParaDetay
                    {
                        Id = "zer-i-mahbub",
                        Ad = "Zer-i Mahbub",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Gerileme Dönemi",
                        Tur = "Altın sikke",
                        Maden = "Altın",
                        Hukumdar = "III. Mustafa ve I. Abdülhamid",
                        Tarih = "18. yüzyıl",
                        Darphane = "İstanbul",
                        Agirlik = "Yaklaşık 2,5-2,7 g",
                        Aciklama = "Osmanlı Devleti'nin önemli altın para çeşitlerinden biridir. XVIII. yüzyılda farklı değerlerde örnekleri basılmıştır."
                    },

                    new ParaDetay
                    {
                        Id = "yarim-zer-i-mahbub",
                        Ad = "Yarım Zer-i Mahbub",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Gerileme Dönemi",
                        Tur = "Yarım altın sikke",
                        Maden = "Altın",
                        Hukumdar = "III. Mustafa ve I. Abdülhamid",
                        Tarih = "18. yüzyıl",
                        Darphane = "İstanbul",
                        Agirlik = "Yaklaşık 1,25-1,35 g",
                        Aciklama = "Zer-i Mahbub altınının yarım değerindeki çeşididir."
                    },

                    new ParaDetay
                    {
                        Id = "adli-altin",
                        Ad = "Adli Altın",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Gerileme Dönemi",
                        Tur = "Altın sikke",
                        Maden = "Altın",
                        Hukumdar = "III. Selim",
                        Tarih = "1789-1807",
                        Darphane = "İstanbul",
                        Agirlik = "Örneğe göre değişir",
                        Aciklama = "III. Selim döneminin para düzenlemeleriyle bağlantılı altın para çeşitlerindendir."
                    },

                    new ParaDetay
                    {
                        Id = "cedid-mahmudiye",
                        Ad = "Cedid Mahmudiye",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Dağılma Dönemi",
                        Tur = "Altın sikke",
                        Maden = "Altın",
                        Hukumdar = "II. Mahmud",
                        Tarih = "1808-1839",
                        Darphane = "İstanbul",
                        Agirlik = "Örneğe göre değişir",
                        Aciklama = "II. Mahmud döneminde çıkarılan altın para çeşitlerinden biridir."
                    },

                    new ParaDetay
                    {
                        Id = "hayriye-altini",
                        Ad = "Hayriye Altını",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Dağılma Dönemi",
                        Tur = "Altın sikke", 
                        Maden = "Altın",
                        Hukumdar = "Kesin olarak belirlenemedi",
                        Tarih = "19. yüzyıl",
                        Darphane = "İstanbul",
                        Agirlik = "Örneğe göre değişir",
                        Aciklama = "Osmanlı döneminde kullanılan adlandırılmış altın para çeşitlerinden biridir."
                    },

                    new ParaDetay
                    {
                        Id = "memduhiye-altini",
                        Ad = "Memduhiye Altını",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Dağılma Dönemi",
                        Tur = "Altın sikke",
                        Maden = "Altın",
                        Hukumdar = "Kesin olarak belirlenemedi",
                        Tarih = "19. yüzyıl",
                        Darphane = "İstanbul",
                        Agirlik = "Örneğe göre değişir",
                        Aciklama = "Osmanlı altın para koleksiyonlarında karşılaşılan adlandırılmış para çeşitlerinden biridir."
                    },

                    new ParaDetay
                    {
                        Id = "rumi-altin",
                        Ad = "Rumi Altın",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Gerileme Dönemi",
                        Tur = "Altın sikke",
                        Maden = "Altın",
                        Hukumdar = "Kesin olarak belirlenemedi",
                        Tarih = "18-19. yüzyıl",
                        Darphane = "Örneğe göre değişir",
                        Agirlik = "Örneğe göre değişir",
                        Aciklama = "Osmanlı para koleksiyonlarında karşılaşılan altın para adlandırmalarından biridir."
                    },

                    new ParaDetay
                    {
                        Id = "surre-altini",
                        Ad = "Surre Altını",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Gerileme Dönemi",
                        Tur = "Altın sikke",
                        Maden = "Altın",
                        Hukumdar = "Çeşitli Osmanlı padişahları",
                        Tarih = "18-19. yüzyıl",
                        Darphane = "Örneğe göre değişir",
                        Agirlik = "Örneğe göre değişir",
                        Aciklama = "Osmanlı'nın Haremeyn'e gönderdiği surre geleneğiyle ilişkilendirilen altın para adlandırmasıdır."
                    },

                    new ParaDetay
                    {
                        Id = "yeni-adli-altin",
                        Ad = "Yeni Adli Altın",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Dağılma Dönemi",
                        Tur = "Altın sikke",
                        Maden = "Altın",
                        Hukumdar = "Osmanlı padişahları",
                        Tarih = "19. yüzyıl",
                        Darphane = "İstanbul",
                        Agirlik = "Örneğe göre değişir",
                        Aciklama = "Adli altın geleneğiyle bağlantılı altın para adlandırmalarından biridir."
                    },

                    new ParaDetay
                    {
                        Id = "altin-lira",
                        Ad = "Altın Lira",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Dağılma Dönemi",
                        Tur = "Altın sikke",
                        Maden = "Altın",
                        Hukumdar = "Abdülmecid ve sonraki padişahlar",
                        Tarih = "1844-1922",
                        Darphane = "İstanbul",
                        Agirlik = "7,216 g",
                        Aciklama = "1844 para reformuyla standartlaştırılan altın para birimidir. 100 kuruş değerindedir."
                    },

                    new ParaDetay
                    {
                        Id = "mecidiye",
                        Ad = "Mecidiye",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Dağılma Dönemi",
                        Tur = "20 kuruşluk gümüş sikke",
                        Maden = "Gümüş",
                        Hukumdar = "Abdülmecid",
                        Tarih = "1844 ve sonrası",
                        Darphane = "İstanbul",
                        Agirlik = "Yaklaşık 24 g",
                        Aciklama = "Sultan Abdülmecid döneminde 1844 para reformuyla basılan 20 kuruşluk gümüş paradır."
                    },

                    new ParaDetay
                    {
                        Id = "yarim-mecidiye",
                        Ad = "Yarım Mecidiye",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Dağılma Dönemi",
                        Tur = "10 kuruşluk gümüş sikke",
                        Maden = "Gümüş",
                        Hukumdar = "Abdülmecid ve sonraki padişahlar",
                        Tarih = "1844 ve sonrası",
                        Darphane = "İstanbul",
                        Agirlik = "Yaklaşık 12 g",
                        Aciklama = "Mecidiyenin yarım değerindeki çeşididir."
                    },

                    new ParaDetay
                    {
                        Id = "ceyrek-mecidiye",
                        Ad = "Çeyrek Mecidiye",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Dağılma Dönemi",
                        Tur = "5 kuruşluk gümüş sikke",
                        Maden = "Gümüş",
                        Hukumdar = "Abdülmecid ve sonraki padişahlar",
                        Tarih = "1844 ve sonrası",
                        Darphane = "İstanbul",
                        Agirlik = "Yaklaşık 6 g",
                        Aciklama = "Mecidiyenin dörtte biri değerindeki çeşididir."
                    },

                    new ParaDetay
                    {
                        Id = "altmislik",
                        Ad = "Altmışlık",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Dağılma Dönemi",
                        Tur = "60 para değerinde sikke",
                        Maden = "Gümüş veya düşük ayarlı gümüş",
                        Hukumdar = "Kesin olarak belirlenemedi",
                        Tarih = "19. yüzyıl",
                        Darphane = "Örneğe göre değişir",
                        Agirlik = "Belirtilmedi",
                        Aciklama = "Osmanlı para sisteminde 60 para değerindeki para adlandırmasıdır."
                    },

                    new ParaDetay
                    {
                        Id = "yuzluk",
                        Ad = "Yüzlük",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Gerileme Dönemi",
                        Tur = "100 para değerinde sikke",
                        Maden = "Gümüş",
                        Hukumdar = "Kesin olarak belirlenemedi",
                        Tarih = "18-19. yüzyıl",
                        Darphane = "Örneğe göre değişir",
                        Agirlik = "Belirtilmedi",
                        Aciklama = "100 para değerindeki para adlandırmasıdır."
                    },

                    new ParaDetay
                    {
                        Id = "ikilik",
                        Ad = "İkilik",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Gerileme Dönemi" ,
                        Tur = "2 kuruşluk sikke",
                        Maden = "Gümüş",
                        Hukumdar = "Çeşitli Osmanlı padişahları",
                        Tarih = "18-19. yüzyıl",
                        Darphane = "Çeşitli darphaneler",
                        Agirlik = "Basım standardına göre değişir",
                        Aciklama = "İki kuruş değerinde basılan Osmanlı gümüş para çeşididir."
                    },

                    new ParaDetay
                    {
                        Id = "bes-kurus",
                        Ad = "Beş Kuruş",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Dağılma Dönemi",
                        Tur = "Gümüş sikke",
                        Maden = "Gümüş",
                        Hukumdar = "Çeşitli Osmanlı padişahları",
                        Tarih = "19-20. yüzyıl",
                        Darphane = "İstanbul",
                        Agirlik = "Basım yılına göre değişir",
                        Aciklama = "Osmanlı para sisteminde beş kuruş değerindeki sikke türüdür."
                    },

                    new ParaDetay
                    {
                        Id = "on-kurus",
                        Ad = "On Kuruş",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Dağılma Dönem",
                        Tur = "Gümüş sikke",
                        Maden = "Gümüş",
                        Hukumdar = "Çeşitli Osmanlı padişahları",
                        Tarih = "19-20. yüzyıl",
                        Darphane = "İstanbul",
                        Agirlik = "Basım yılına göre değişir",
                        Aciklama = "On kuruş değerindeki Osmanlı para çeşididir."
                    },

                    new ParaDetay
                    {
                        Id = "yirmi-bes-kurus",
                        Ad = "Yirmi Beş Kuruş",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Dağılma Dönemi",
                        Tur = "Gümüş sikke",
                        Maden = "Gümüş",
                        Hukumdar = "Çeşitli Osmanlı padişahları",
                        Tarih = "19-20. yüzyıl",
                        Darphane = "İstanbul",
                        Agirlik = "Basım yılına göre değişir",
                        Aciklama = "Osmanlı'nın son dönemlerinde kullanılan 25 kuruş değerindeki para çeşididir."
                    },

                    new ParaDetay
                    {
                        Id = "elli-kurus",
                        Ad = "Elli Kuruş",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Dağılma Dönemi",
                        Tur = "Gümüş sikke",
                        Maden = "Gümüş",
                        Hukumdar = "Çeşitli Osmanlı padişahları",
                        Tarih = "19-20. yüzyıl",
                        Darphane = "İstanbul",
                        Agirlik = "Basım yılına göre değişir",
                        Aciklama = "50 kuruş değerindeki Osmanlı para çeşididir."
                    },

                    new ParaDetay
                    {
                        Id = "yuz-kurus",
                        Ad = "Yüz Kuruş",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Dağılma Dönemi",
                        Tur = "Altın lira değerine eşit para birimi",
                        Maden = "Altın",
                        Hukumdar = "Abdülmecid ve sonraki padişahlar",
                        Tarih = "1844-1922",
                        Darphane = "İstanbul",
                        Agirlik = "7,216 g (altın lira karşılığı)",
                        Aciklama = "Osmanlı para sisteminde 100 kuruş bir altın liraya eşittir."
                    },

                    new ParaDetay
                    {
                        Id = "kaime",
                        Ad = "Kaime",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Dağılma Dönemi",
                        Tur = "Kâğıt para",
                        Maden = "Kâğıt",
                        Hukumdar = "Abdülmecid",
                        Tarih = "1840",
                        Darphane = "İstanbul",
                        Agirlik = "Uygulanamaz",
                        Aciklama = "Osmanlı Devleti'nin ilk kâğıt parasıdır. 1840 yılında Sultan Abdülmecid döneminde çıkarılmıştır."
                    },

                    new ParaDetay
                    {
                        Id = "kaime-i-nakdiye-i-mutebere",
                        Ad = "Kaime-i Nakdiye-i Mutebere",
                        Devlet = "Osmanlı Devleti",
                        Donem = "Dağılma Dönemi",
                        Tur = "Kâğıt para",
                        Maden = "Kâğıt",
                        Hukumdar = "Abdülmecid",
                        Tarih = "1840",
                        Darphane = "İstanbul",
                        Agirlik = "Uygulanamaz",
                        Aciklama = "Osmanlı'nın ilk kâğıt para uygulamasıyla bağlantılı kullanılan adlandırmadır."
                    },

                    // CUMHURİYET DÖNEMİ MADENİ PARA ÖRNEKLERİ

                    new ParaDetay
                    {
                        Id = "on-para",
                        Ad = "10 Para",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Madeni para",
                        Maden = "Bakır alaşımı",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1940, 1941, 1942",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "Cumhuriyet döneminin en küçük değerli madeni paralarından biridir. İlk kez 1940 yılında basılmıştır."
                    },
                    new ParaDetay
                    {
                        Id = "yuz-para",
                        Ad = "100 Para",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Madeni para",
                        Maden = "Bakır-nikel alaşımı",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1924",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "Cumhuriyetin ilk madeni para serisinde yer almıştır."
                    },
                    new ParaDetay
                    {
                        Id = "bir-kurus",
                        Ad = "1 Kuruş",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Madeni para",
                        Maden = "Çeşitli metaller",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1935 ve sonraki yıllar",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "Farklı yıllarda değişen tasarım ve metal bileşimleriyle basılmıştır."
                    },
                    new ParaDetay
                    {
                        Id = "bes-kurus",
                        Ad = "5 Kuruş",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Madeni para",
                        Maden = "Çeşitli metaller",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1924 ve sonraki yıllar",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "1924 yılında tedavüle çıkarılan ilk Cumhuriyet madeni paralarındandır."
                    },
                    new ParaDetay
                    {
                        Id = "on-kurus",
                        Ad = "10 Kuruş",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Madeni para",
                        Maden = "Çeşitli metaller",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1924 ve sonraki yıllar",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "Cumhuriyetin ilk madeni para serisinde yer almıştır."
                    },
                    new ParaDetay
                    {
                        Id = "yirmi-bes-kurus",
                        Ad = "25 Kuruş",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Madeni para",
                        Maden = "Çeşitli metaller",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1925 ve sonraki yıllar",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "1925 yılında Cumhuriyet madeni para serisine eklenmiştir."
                    },
                    new ParaDetay
                    {
                        Id = "elli-kurus",
                        Ad = "50 Kuruş",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Madeni para",
                        Maden = "Çeşitli metaller",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1935 ve sonraki yıllar",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "1935 yılında tedavüle çıkarılmıştır."
                    },
                    new ParaDetay
                    {
                        Id = "bir-lira",
                        Ad = "1 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Madeni para",
                        Maden = "Çeşitli metaller",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1934 ve sonraki yıllar",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "1934 yılında tedavüle çıkarılmıştır."
                    },
                    new ParaDetay
                    {
                        Id = "iki-bucuk-lira",
                        Ad = "2,5 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Madeni para",
                        Maden = "Çeşitli metaller",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1960",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "1960 yılında madeni para serisine katılmıştır."
                    },
                    new ParaDetay
                    {
                        Id = "bes-lira",
                        Ad = "5 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Madeni para",
                        Maden = "Çeşitli metaller",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1974",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "1974 yılında tedavüle çıkarılmıştır."
                    },
                    new ParaDetay
                    {
                        Id = "on-lira",
                        Ad = "10 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Madeni para",
                        Maden = "Çeşitli metaller",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1981",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "1981 yılında tedavüle çıkarılmıştır."
                    },
                    new ParaDetay
                    {
                        Id = "yirmi-lira",
                        Ad = "20 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Madeni para",
                        Maden = "Çeşitli metaller",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1984",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "1984 yılında tedavüle çıkarılmıştır."
                    },
                    new ParaDetay
                    {
                        Id = "yirmi-bes-lira",
                        Ad = "25 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Madeni para",
                        Maden = "Çeşitli metaller",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1985",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "1985 yılında tedavüle çıkarılmıştır."
                    },
                    new ParaDetay
                    {
                        Id = "elli-lira",
                        Ad = "50 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Madeni para",
                        Maden = "Çeşitli metaller",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1984",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "1984 yılında tedavüle çıkarılmıştır."
                    },
                    new ParaDetay
                    {
                        Id = "yuz-lira",
                        Ad = "100 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Madeni para",
                        Maden = "Çeşitli metaller",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1984",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "1984 yılında tedavüle çıkarılmıştır."
                    },
                    new ParaDetay
                    {
                        Id = "bes-yuz-lira",
                        Ad = "500 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Madeni para",
                        Maden = "Çeşitli metaller",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1989",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "1989 yılında tedavüle çıkarılmıştır."
                    },
                    new ParaDetay
                    {
                        Id = "bin-lira",
                        Ad = "1.000 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Madeni para",
                        Maden = "Çeşitli metaller",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1990",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "1990 yılında madeni para olarak tedavüle çıkarılmıştır."
                    },
                    new ParaDetay
                    {
                        Id = "iki-bin-bes-yuz-lira",
                        Ad = "2.500 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Madeni para",
                        Maden = "Çeşitli metaller",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1991",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "1991 yılında tedavüle çıkarılmıştır."
                    },
                    new ParaDetay
                    {
                        Id = "bes-bin-lira",
                        Ad = "5.000 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Madeni para",
                        Maden = "Çeşitli metaller",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1992",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "1992 yılında tedavüle çıkarılmıştır."
                    },
                    new ParaDetay
                    {
                        Id = "on-bin-lira",
                        Ad = "10.000 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Madeni para",
                        Maden = "Çeşitli metaller",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1994",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "1994 yılında tedavüle çıkarılmıştır."
                    },
                    new ParaDetay
                    {
                        Id = "yirmi-bes-bin-lira",
                        Ad = "25.000 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Madeni para",
                        Maden = "Çeşitli metaller",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1995",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "1995 yılında tedavüle çıkarılmıştır."
                    },
                    new ParaDetay
                    {
                        Id = "elli-bin-lira",
                        Ad = "50.000 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Madeni para",
                        Maden = "Çeşitli metaller",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1996",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "1996 yılında tedavüle çıkarılmıştır."
                    },
                    new ParaDetay
                    {
                        Id = "yuz-bin-lira",
                        Ad = "100.000 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Madeni para",
                        Maden = "Çeşitli metaller",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1999",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "1999 yılında tedavüle çıkarılmıştır."
                    },
                    new ParaDetay
                    {
                        Id = "iki-yuz-elli-bin-lira",
                        Ad = "250.000 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Madeni para",
                        Maden = "Çeşitli metaller",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "2002",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "2002 yılında tedavüle çıkarılmıştır."
                    },

                    // CUMHURİYET DÖNEMİ KAĞIT PARA ÖRNEKLERİ

                    new ParaDetay
                    {
                        Id = "elli-kurus-banknot",
                        Ad = "50 Kuruş",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Banknot",
                        Maden = "Kâğıt",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1937-1944 emisyon dönemi",
                        Darphane = "Almanya ve İngiltere'de basılan örnekler",
                        Agirlik = "",
                        Aciklama = "İkinci emisyon grubunda yer alan 50 kuruşluk banknotun bazı basımları savaş koşulları nedeniyle tedavüle çıkarılamamıştır."
                    },
                    new ParaDetay
                    {
                        Id = "bir-lira-banknot",
                        Ad = "1 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Banknot",
                        Maden = "Kâğıt",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1927 ve sonraki emisyonlar",
                        Darphane = "İngiltere ve Türkiye",
                        Agirlik = "",
                        Aciklama = "Cumhuriyetin ilk banknotları arasında yer alır. İlk emisyon grubunda 5 Aralık 1927 tarihinde dolaşıma çıkarılmıştır."
                    },
                    new ParaDetay
                    {
                        Id = "iki-bucuk-lira-banknot",
                        Ad = "2,5 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Banknot",
                        Maden = "Kâğıt",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "İkinci emisyon dönemi ve sonraki basımlar",
                        Darphane = "İngiltere",
                        Agirlik = "",
                        Aciklama = "Cumhuriyet döneminde farklı emisyonlarda kullanılan banknot değerlerinden biridir."
                    },
                    new ParaDetay
                    {
                        Id = "bes-lira-banknot",
                        Ad = "5 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Banknot",
                        Maden = "Kâğıt",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1927 ve sonraki emisyonlar",
                        Darphane = "İngiltere ve Türkiye",
                        Agirlik = "",
                        Aciklama = "İlk Cumhuriyet banknotlarından biridir. İkinci emisyon grubunda dolaşıma çıkarılan ilk banknot da 5 liradır."
                    },
                    new ParaDetay
                    {
                        Id = "on-lira-banknot",
                        Ad = "10 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Banknot",
                        Maden = "Kâğıt",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1927 ve sonraki emisyonlar",
                        Darphane = "İngiltere ve Türkiye",
                        Agirlik = "",
                        Aciklama = "Cumhuriyet tarihi boyunca farklı tasarım ve emisyonlarla basılmıştır."
                    },
                    new ParaDetay
                    {
                        Id = "yirmi-lira-banknot",
                        Ad = "20 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Banknot",
                        Maden = "Kâğıt",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "Sonraki emisyon dönemleri",
                        Darphane = "Türkiye ve yurt dışı basım örnekleri",
                        Agirlik = "",
                        Aciklama = "Cumhuriyet döneminin sonraki emisyonlarında yer alan banknot değerlerindendir."
                    },
                    new ParaDetay
                    {
                        Id = "elli-lira-banknot",
                        Ad = "50 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Banknot",
                        Maden = "Kâğıt",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1927 ve sonraki emisyonlar",
                        Darphane = "İngiltere ve Türkiye",
                        Agirlik = "",
                        Aciklama = "İlk emisyon grubundan itibaren farklı dönemlerde basılmıştır. Bazı eski basımları savaş nedeniyle dolaşıma çıkarılamamıştır."
                    },
                    new ParaDetay
                    {
                        Id = "yuz-lira-banknot",
                        Ad = "100 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Banknot",
                        Maden = "Kâğıt",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1927 ve sonraki emisyonlar",
                        Darphane = "İngiltere ve Türkiye",
                        Agirlik = "",
                        Aciklama = "İlk Cumhuriyet banknotları arasında bulunur. Farklı emisyon gruplarında yeniden basılmıştır."
                    },
                    new ParaDetay
                    {
                        Id = "bes-yuz-lira-banknot",
                        Ad = "500 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Banknot",
                        Maden = "Kâğıt",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1927 ve sonraki emisyonlar",
                        Darphane = "İngiltere ve Türkiye",
                        Agirlik = "",
                        Aciklama = "İlk Cumhuriyet banknotları arasında yer alan yüksek değerli kupürdür."
                    },
                    new ParaDetay
                    {
                        Id = "bin-lira-banknot",
                        Ad = "1.000 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Banknot",
                        Maden = "Kâğıt",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1927 ve sonraki emisyonlar",
                        Darphane = "İngiltere ve Türkiye",
                        Agirlik = "",
                        Aciklama = "İlk emisyon grubundan itibaren basılmış ve sonraki emisyonlarda da kullanılmıştır."
                    },
                    new ParaDetay
                    {
                        Id = "bes-bin-lira-banknot",
                        Ad = "5.000 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Banknot",
                        Maden = "Kâğıt",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1979 sonrası",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "Yedinci emisyon grubunun yüksek değerli banknotlarından biridir."
                    },
                    new ParaDetay
                    {
                        Id = "on-bin-lira-banknot",
                        Ad = "10.000 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Banknot",
                        Maden = "Kâğıt",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1979 sonrası",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "Yedinci emisyon grubunda yer alan yüksek kupürlü banknotlardan biridir."
                    },
                    new ParaDetay
                    {
                        Id = "yirmi-bin-lira-banknot",
                        Ad = "20.000 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Banknot",
                        Maden = "Kâğıt",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1979 sonrası",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "Yedinci emisyon grubunda basılan banknot değerlerinden biridir."
                    },
                    new ParaDetay
                    {
                        Id = "elli-bin-lira-banknot",
                        Ad = "50.000 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Banknot",
                        Maden = "Kâğıt",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1979 sonrası",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "Yedinci emisyon grubunda kullanılan yüksek değerli banknotlardan biridir."
                    },
                    new ParaDetay
                    {
                        Id = "yuz-bin-lira-banknot",
                        Ad = "100.000 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Banknot",
                        Maden = "Kâğıt",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1979 sonrası",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "Yedinci emisyon grubunun yüksek kupürlü banknotları arasındadır."
                    },
                    new ParaDetay
                    {
                        Id = "iki-yuz-elli-bin-lira-banknot",
                        Ad = "250.000 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Banknot",
                        Maden = "Kâğıt",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1979 sonrası",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "Yedinci emisyon grubunda yer alan yüksek değerli banknotlardan biridir."
                    },
                    new ParaDetay
                    {
                        Id = "bes-yuz-bin-lira-banknot",
                        Ad = "500.000 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Banknot",
                        Maden = "Kâğıt",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1979 sonrası",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "Yedinci emisyon grubunda basılmıştır."
                    },
                    new ParaDetay
                    {
                        Id = "bir-milyon-lira-banknot",
                        Ad = "1.000.000 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Banknot",
                        Maden = "Kâğıt",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1979 sonrası",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "2005 yılında altı sıfır atılmasıyla 1 Yeni Türk lirasına karşılık gelmiştir."
                    },
                    new ParaDetay
                    {
                        Id = "bes-milyon-lira-banknot",
                        Ad = "5.000.000 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Banknot",
                        Maden = "Kâğıt",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1979 sonrası",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "Yedinci emisyon grubunda basılan yüksek değerli banknotlardan biridir."
                    },
                    new ParaDetay
                    {
                        Id = "on-milyon-lira-banknot",
                        Ad = "10.000.000 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Banknot",
                        Maden = "Kâğıt",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1979 sonrası",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "Altı sıfır atılmadan önce kullanılan yüksek değerli banknotlardan biridir."
                    },
                    new ParaDetay
                    {
                        Id = "yirmi-milyon-lira-banknot",
                        Ad = "20.000.000 Lira",
                        Devlet = "Türkiye Cumhuriyeti",
                        Donem = "Cumhuriyet",
                        Tur = "Banknot",
                        Maden = "Kâğıt",
                        Hukumdar = "Cumhuriyet yönetimi",
                        Tarih = "1979 sonrası",
                        Darphane = "Türkiye",
                        Agirlik = "",
                        Aciklama = "Yedinci emisyon grubunun en yüksek kupürlü banknot değeridir."
                    },

            };
            SecilenPara = paralar.FirstOrDefault(p => p.Id == id);


            }



        }

    };

         


public class ParaDetay
    {
        public string ikiYuzGorsel { get; set; } = "";
        public string OnYuzGorsel { get; set; } = "";
        public string ArkaYuzGorsel { get; set; } = "";
        public string Id { get; set; } = "";
        public string Ad { get; set; } = "";
        public string Devlet { get; set; } = "";
        public string Donem { get; set; } = "";
        public string Tur { get; set; } = "";
        public string Maden { get; set; } = "";
        public string Hukumdar { get; set; } = "";
        public string Tarih { get; set; } = "";
        public string Darphane { get; set; } = "";
        public string Agirlik { get; set; } = "";
        public string Aciklama { get; set; } = "";
       
    }
