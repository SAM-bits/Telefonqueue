using static Telefonqueue.Phonequeue;

namespace Telefonqueue
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* her opretter jeg en ny liste over patienter som står i kø og hvad de fejler 
             du kan husk jeg har oprettet 2 forskkelig instantvariabler en til navn og en til 
            needs som er behøv , og når jeg opretter en ny liste over clinic kan jeg tilføje 
            navn og needs */

            Clinic clinic = new Clinic();


            /*Her bruger jeg en for statement som gøre at jeg kan have op til 5 patienter af gange
             og når de 5 patienter er opnået kan ryger den videre til kø statment , her skriver jeg i min for at 
            at int i = 0 så fra 0 til op til 5 patienter det er nået frem så skal han videre til kø statment , uden for s
            statment vil du kun kunne indtaste 1 værdi af navn og hvad man fejler men med en for statment kan man indtaste op til 5 
            eller det ønksede antal gange . */
            for (int i = 0; i < 5; i++)
                  {
                Console.WriteLine($"hvad er dit navn ? ");
                string name = Console.ReadLine();

                Console.WriteLine($"hvad fejler du  ? ");
                string fejler = Console.ReadLine();

                /* her opretter jeg så en nye patient ved at skrive clinic da det var det jeg har 
                 kaldte det i min New Clinic , så kan jeg oprette flere patienter på den her måde*/
                clinic.Enqueue(new Patient(name, fejler));



            }


            // kø for patienter 

            /*her bruger jeg så consolewriteline til at vise mig antal patienter , det er fra 
             * den klasse vi har oprettet i phonequeue og har givet den en public int da den kun 
             slal vise tal og det forgår alt under Clinic klasse da det er der jeg har oprettet
            mine telefon kø . husk at patients kun er til navn , need og datetime */
            Console.WriteLine($"Antal patienter i køen:{clinic.PatientsInQueue()}");

            /* her bruger jeg while statment og jeg bruger den da det er svarende til så længe
             patienter er i køen som er større end 0 så vil min while statment aktiveres da 
            der er 3 patienter i køen og derfor er min 0 aktiveret , hvis jeg ændre den til at 
            være 3 så vil den ikke poppe op med de 3 patienter som jeg har tilføjet */

            Console.WriteLine("\nBehandler patienter ..");
            while (clinic.PatientsInQueue() > 0)
            {
                Patient patien = clinic.Dequeue();

                Console.WriteLine($"\n\nNavn : {patien.Name} \n\nBehov:{patien.Need} \n\nKontakttid:{patien.Contacttime}");


            }
        }
    }
}
