using CityExplorer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CityExplorer.Services
{
    public class PlaceDataService
    {
        
        public const string History = "🏰";
        public const string Parks = "🌳";
        public const string Food = "🍽️";

        private readonly List<Place> _places = new()
    {

new Place
{
    Name = "Paks Margareeta",
    CategoryEmoji = History,
    ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/e/e0/Torre_de_Margarita_la_Gorda%2C_Tallinn%2C_Estonia%2C_2012-08-05%2C_DD_02.JPG/250px-Torre_de_Margarita_la_Gorda%2C_TalliDD_02.JPG",
    ShortDescription = "Võimas keskaegne suurtükitorn.",
    FullDescription = "Paks Margareeta on 16. sajandil ehitatud kaitsetorn Tallinna vanalinna serval. Tänapäeval asub seal Eesti Meremuuseum ning tornist avaneb vaade sadamale."
},
new Place
{
    Name = "Kiek in de Kök",
    CategoryEmoji = History,
    ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/5/5d/Kiek_in_de_Kok_Tallinn.jpg",
    ShortDescription = "Kuulus kaitsetorn ja muuseum.",
    FullDescription = "Kiek in de Kök on üks Tallinna võimsamaid keskaegseid kaitsetorne. Selle maa-alused bastionikäigud pakuvad põnevat ajaloorännakut läbi sajandite."
},
new Place
{
    Name = "Lennusadam",
    CategoryEmoji = History,
    ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/e/e4/Seaplane_Harbour_Tallinn.jpg",
    ShortDescription = "Meremuuseum ajaloolistes angaarides.",
    FullDescription = "Lennusadam on ainulaadne meremuuseum, kus saab näha allveelaeva Lembit, jäämurdjat Suur Tõll ja mitmeid ajaloolisi meresõidukeid."
},

new Place
{
    Name = "Pirita rand",
    CategoryEmoji = Parks,
    ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/8/8f/Pirita_beach_Tallinn.jpg",
    ShortDescription = "Tallinna populaarseim liivarand.",
    FullDescription = "Pirita rand on pikk liivarand, mis pakub suurepäraseid võimalusi ujumiseks, päevitamiseks ja jalutamiseks. Sealt avaneb kaunis vaade Tallinna siluetile."
},
new Place
{
    Name = "Jaapani aed",
    CategoryEmoji = Parks,
    ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/6/66/Japanese_Garden_Kadriorg.jpg",
    ShortDescription = "Rahulik Jaapani stiilis aed.",
    FullDescription = "Kadrioru pargis asuv Jaapani aed ühendab traditsioonilise Jaapani aiakunsti ja Eesti looduse. See on ideaalne koht vaikseks jalutuskäiguks."
},
new Place
{
    Name = "Stroomi rand",
    CategoryEmoji = Parks,
    ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/1/1e/Stroomi_beach.jpg",
    ShortDescription = "Roheline puhkeala mere ääres.",
    FullDescription = "Stroomi rand on populaarne puhkeala, kus leidub mänguväljakuid, grillikohti, rattateid ja lai liivarand. See sobib hästi perepäevaks."
},

new Place
{
    Name = "Rataskaevu 16",
    CategoryEmoji = Food,
    ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/7/79/Rataskaevu16.jpg",
    ShortDescription = "Üks Tallinna armastatumaid restorane.",
    FullDescription = "Rataskaevu 16 on hubane restoran vanalinnas, mis on tuntud kvaliteetse Eesti ja Euroopa köögi ning sõbraliku teeninduse poolest."
},
new Place
{
    Name = "Balti Jaama Turg",
    CategoryEmoji = Food,
    ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/f/f6/Balti_Jaama_Turg.jpg",
    ShortDescription = "Moodne turg tänavatoidu ja kohalike maitsetega.",
    FullDescription = "Balti Jaama Turg pakub värsket kohalikku toitu, tänavatoitu, kohvikuid ning väikseid restorane. See on üks Tallinna populaarsemaid söögikohti."
},
new Place
{
    Name = "NOP Cafe",
    CategoryEmoji = Food,
    ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/2/2f/NOP_Cafe_Tallinn.jpg",
    ShortDescription = "Hubane kohvik Kadriorus.",
    FullDescription = "NOP Cafe ühendab kohviku, restorani ja väikese talupoe. Menüüs kasutatakse palju kohalikku ja hooajalist toorainet ning atmosfäär on kodune."
} };



        public List<Place> GetByCategory(string emoji) =>
            _places.Where(p => p.CategoryEmoji == emoji).ToList();
    }
}
