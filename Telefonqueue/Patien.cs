using System;
using System.Collections.Generic;
using System.Text;

namespace Telefonqueue
{
    internal class Patient
    {
        /* de her er min instant variabler som er private , */
        private string _name;
        private string _need;
        private DateTime _contacttime;

        /* datetime gøre at den vil fortælle mig tidspunktet */
        public DateTime Contacttime 
        {
            /* ved hjælp af get vil det sige at den skal hente de variabler som vi senere 
             henne skal bruge , og set value er det data vi smider i */
            get { return _contacttime; }
            private set { _contacttime = value; }

        }

        /* de her er mine properties , jeg skriver det string da det handler om tekst */
        public string Name 
        {
            get { return _name; }
            private set { _name = value; }

        }
        /* her er min properties igen , her er hvad patienterne fejler ,  */
        public string Need
        {
            get { return _need; }
            private set { _need = value; }
             
        }

        /*her er min constractor , jeg har forhen tilføje datetime som en datatype men den 
         * vil ikke videre , så den skal kun under min constractor og ikke i mine parameter */
        public Patient(string name, string need) 
        {
            Name = name;
            Need = need;
            Contacttime = DateTime.Now;

        }

        
    }
}
