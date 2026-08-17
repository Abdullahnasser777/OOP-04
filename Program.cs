namespace OOP_04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01
            #region Quesion 01 Absraction
            ////Quesion 01 Absraction
            ///A)Difference: Hiding Internal Implementation Details And Showing Only Essential Features
            ///
            ///B)Why A Core Piller  Reduces Complexity Secures Data And Makes Code Easier To Maintain 
            #endregion

            #region Quesion 02 Absraction Classes Vs InterFaces
            ///A)Difference: Absract Class Defines An is a RelationShp (Can Store Data And Method Code) InterFaces Defines A Can Do Contrect (Defines Behavior Only)
            ///
            ///B)When To Use InterFace: To Give Shared D  Behaviors To Unrelated classes Or To Allow Multiple 
            ///
            ///C)Multiple Inheritance 
            ///Multiple abstract Classes ? No
            ///Multiple InterFaces ? Yes
            #endregion
            #endregion


            #region Part 02
            #region Delivery Center

            DeliveryCenter center = new DeliveryCenter();

            Console.ForegroundColor = ConsoleColor.DarkGreen;

            Console.WriteLine("====================================");
            Console.Write("Enter Delivery Center Name : ");

            center.CenterName = Console.ReadLine()!;

            Console.WriteLine("====================================");

            #endregion

            #region Create Shipments

            // Array contains the shipment types required by Assignment 04
            string[] shipmentTypes = { "Standard", "Express", "International" };


            // Array required to store the created shipments
            Shipment[] shipments = new Shipment[shipmentTypes.Length];

            for (int i = 0; i < shipmentTypes.Length; i++)
            {
                Console.ForegroundColor =
                ConsoleColor.DarkMagenta;

                Console.WriteLine();
                Console.WriteLine($"*** Enter {shipmentTypes[i]} Shipment Data ***");

                // Common Data
                string trackingCode =
                Check.ReadNonEmptyString("Tracking Code : ");

                string description =
                Check.ReadNonEmptyString("Description : ");


                decimal weight =
                Check.ReadPositiveDecimal("Weight : ");


                decimal deliveryFee =
                Check.ReadPositiveDecimal("Delivery Fee : ");

                Shipment shipment = null!;

                // Switch chooses the Shipment type
                switch (shipmentTypes[i])
                {

                    case "Standard":
                        shipment =new StandardShipment(trackingCode,description,weight,deliveryFee,new DeliveryAddress());
                        break;

                    case "Express":
                        decimal extraFee =
                        Check.ReadPositiveDecimal("Extra Fee : ");
                        shipment =new ExpressShipment(trackingCode,description, weight,deliveryFee,new DeliveryAddress(),extraFee);
                        break;

                    case "International":
                        string country =
                        Check.ReadNonEmptyString("Destination Country : ");
                        decimal customsFee =
                        Check.ReadPositiveDecimal("Customs Fee : ");
                        shipment =
                        new InternationalShipment(trackingCode, description, weight, deliveryFee, new DeliveryAddress(), country, customsFee);
                        break;
                }

                // Store shipment in the Array
                shipments[i] = shipment!;
                // Add shipment to Delivery Center
                if (center.AddShipment(shipment!))
                {
                    Console.WriteLine("Shipment Added Successfully.");
                }
                else
                {
                    Console.WriteLine("Failed To Add Shipment.");
                }
            }

            #endregion

            #region Search Shipment

            Console.WriteLine();

            Console.Write("Please Enter Tracking Code To Search : ");

            string searchCode =Console.ReadLine()!;


            Shipment foundShipment =center[searchCode]!;


            if (foundShipment != null)
            {
                Console.WriteLine("Shipment Found Successfully.");

                foundShipment.PrintShipment();
            }
            else
            {

                Console.WriteLine("Shipment Not Found.");
            }

            #endregion

            #region Remove Shipment

            Console.WriteLine();

            Console.Write("Please Enter Tracking Code To Remove : ");

            string removeCode =Console.ReadLine()!;


            if (center.RemoveShipment(removeCode))
            {

                Console.WriteLine("Shipment Remove Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }

            #endregion

            #region Remaining Shipments
           
            Console.Clear();

            Console.WriteLine("====================================");

            Console.WriteLine("Remaining Shipments");

            Console.WriteLine("====================================");


            center.PrintAllShipments();

            #endregion

            #region Print All Shipments


            Console.ForegroundColor =
            ConsoleColor.DarkBlue;
            Console.Clear();

            Console.WriteLine( "====================================");

            Console.WriteLine( "Delivery Center");

            Console.WriteLine("====================================");


            center.PrintAllShipments();

            #endregion

            #region Tracking Status

            Console.WriteLine();

            Console.WriteLine("====================================");

            Console.WriteLine("Tracking Status");

            Console.WriteLine("====================================");


            // Required by Assignment 04
            center.PrintTrackingStatuses();

            #endregion

            #region Delivery Report

            DeliveryReport report =
            new DeliveryReport();


            // =================================
            // Insurance 
            // =================================

            ITrackable[] trackableShipments =new ITrackable[shipments.Length];


            for (int i = 0; i < shipments.Length; i++)
            {
                trackableShipments[i] =
                (ITrackable)shipments[i];
            }


            //Console.WriteLine();

            //Console.WriteLine("====================================");

            //Console.WriteLine("ITrackable Array");

            //Console.WriteLine("====================================");


            //for (int i = 0; i < trackableShipments.Length; i++)
            //{
            //    report.PrintShipment(
            //    trackableShipments[i]);
            //}

            // =================================
            // IInsurable Array
            // =================================

            IInsurable[] insurableShipments =new IInsurable[shipments.Length];


            for (int i = 0; i < shipments.Length; i++)
            {
                insurableShipments[i] =
                (IInsurable)shipments[i];
            }


            Console.WriteLine();

            Console.WriteLine( "====================================");

            Console.WriteLine("Insurance");

            Console.WriteLine("====================================");

            for (int i = 0; i < insurableShipments.Length; i++)
            {
                report.PrintInsurance(insurableShipments[i]);
            }

            #endregion

            Console.ResetColor();

            Console.WriteLine();
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

            Console.ReadKey();
            #endregion
        }

    }
}





           
    


