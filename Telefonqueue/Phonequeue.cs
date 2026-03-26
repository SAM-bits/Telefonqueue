using System;
using System.Collections.Generic;
using System.Text;

namespace Telefonqueue
{
    internal class Phonequeue
    {
        // her opretter jeg en class som indholder queue for patienter 
        public class Clinic 
        {
            // det her er min instantvariabler 

            private Queue<Patient> queue;

            // her er min Constractor som sørger for at holde folk i køen   
            public Clinic()
            {
                // her fortæller jeg at at queue er min ny patiens 
                queue = new Queue<Patient>();

            }
            
            // her tilføjer jeg patienter bagerest i kø hvor jeg bruger void og vil sige
            // ingen retur væredi 

            public void Enqueue(Patient patien)
            {
                // queue er min instanvariabel , endqueue er bagerest i kø , og patien er min patien
                queue.Enqueue(patien);

            }


            /*
             her laver jeg en anden properties som tager  køen fra føreste . 
             */
            public Patient Dequeue()
            {
                /* her vil jeg gerne have at den returnere de værdier da den fjerne køen  */
                return queue.Dequeue();

            }
             
            /* her laver jeg endnu en properties som skal give mig en retur data så som hvor mange
             har jeg i køen , husk at skrive det med stort for at læse det bedre . */
            public int PatientsInQueue()
            {

                /*her laver jeg en retur værdi som skal fortælle os hvor mange personer der 
                 står i kø . */
                return queue.Count();

            }
        
        }

    }
}
