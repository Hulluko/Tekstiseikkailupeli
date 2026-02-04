using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tekstiseikkailupeli
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Tervetuloa peliin: Luonnon armoilla");
            Console.WriteLine("Olet joutunut moottorikelkkaonnettomuuteen talvisessa erämaassa.");
            Console.WriteLine("Heräät onnettumuuden jälkeen. Sinulla on rajalliset varusteet: puukko, tulitikkuaski ja polttoainetta moottorikelkasta.\n");
            Console.WriteLine("Tehtäväsi on selvitä yön yli ja selvityä aamuun asti tekemällä oikeat päätökset.\n");

            // Ensimmäinen valinta: Nuotion rakentaminen
            Console.WriteLine("Moottorikelkasta löytyy hieman polttoainetta. Käytätkö puukkoa kerätäksesi puuta, sitten sytytät nuotion puun, tulitikkujen ja polttoaineen avulla (kyllä/ei)");
            string valinta1 = Console.ReadLine().ToLower();

            if (valinta1 == "kyllä")
            {
                Console.WriteLine("Keräät kuolleita oksia ja pieniä puita puukon avulla. Kaivat pienen aukeaman lumihankeen ja rakennat nuotion. Se antaa lämpöä ja suojaa kylmältä.");
            }
            else
            {
                Console.WriteLine("Et saanut rakennettua nuotiota, paleltuminen koituu kohtaloksesi. Kuolit.");
                return;
            }

            // Toinen valinta: Haavan paikkaus
            Console.WriteLine("\nSinulla on syvä haava kädessäsi. Puhdistatko ja sidotko sen? (kyllä/ei)");
            string valinta2 = Console.ReadLine().ToLower();

            if (valinta2 == "kyllä")
            {
                Console.WriteLine("Saat irroitettua moottorikelkakasta pienen palan peltiä puukon avulla. Onnistut taittelemaan sen kulhon muotoon ja täytät sen lumella. Revit palan kangasta irti paidastasti ja puhdistat sen keittämällä sen sulaneessa lumessa. Sen jälkeen keität uudet lumet ja puhdistat sillä haavan ja sidot sen kankaalla. Verenvuoto tyrehtyy ja haava on puhdistettu.");
            }
            else
            {
                Console.WriteLine("Et hoitanut haavaasi, verenvuoto ja tulehdus koituu kohtaloksesi. Kuolit.");
                return;
            }

            // Kolmas valinta: Suojan rakentaminen
            Console.WriteLine("\nSinun on rakennettava suoja selvitäksesi yöpakkasista. Rakennatko sen puukon avulla? (kyllä/ei)");
            string valinta3 = Console.ReadLine().ToLower();

            if (valinta3 == "kyllä")
            {
                Console.WriteLine("Käytät puukkoa katkoaksesi hieman paksumpia puita ja oksia. Kaivat isomman aukeaman lumihankeen ja rakennat alkukantaisen laavun kaatunutta puuta vasten. Siirrät nuotion laavun eteen jotta lämpö säteilee sen sisään. Selvisit yön yli.");
                Console.WriteLine("Aamun valjetessa pelastajat löysivät sinut. Selvisit, onneksi olkoon!");
            }
            else
            {
                Console.WriteLine("Et rakentanut suojaa, yöpakkaset koituivat kohtaloksesi. Kuolit.");
            }
        }
    }
}
