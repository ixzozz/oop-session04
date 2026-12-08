

using OOP04;
using System;

namespace SmartDeliverySystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryAddress alexAddress = new DeliveryAddress("11 Port Said St", "Alexandria", "Egypt");
            DeliveryAddress alexAddress2 = new DeliveryAddress("22 Suez Canal Rd", "Alexandria", "Egypt");
            DeliveryAddress alexAddress3 = new DeliveryAddress("10 Mohamed Naguib St", "Alexandria", "Egypt");

            StandardShipment standardShipment = new StandardShipment(
                trackingCode: "E11",
                description: "SHOES",
                weight: 2.5m,
                deliveryFee: 70m,
                destination: alexAddress
            );

            ExpressShipment expressShipment = new ExpressShipment(
                trackingCode: "E22",
                description: "Documents",
                weight: 2m,
                deliveryFee: 50m,
                destination: alexAddress2,
                extraFee: 30m
            );

            InternationalShipment internationalShipment = new InternationalShipment(
                trackingCode: "E33",
                description: "Electronics",
                weight: 5m,
                deliveryFee: 60m,
                destination: alexAddress3,
                customsFee: 150m
            );

            DeliveryCenter center = new DeliveryCenter();
            center.AddShipment(standardShipment);
            center.AddShipment(expressShipment);
            center.AddShipment(internationalShipment);

            center.PrintAllShipments();

            center.PrintTrackingStatuses();

            DeliveryReport report = new DeliveryReport();
            Console.WriteLine("Insurance\n");
            report.PrintInsurance(standardShipment);
            report.PrintInsurance(expressShipment);
            report.PrintInsurance(internationalShipment);

            Console.WriteLine("----------------------------------------\n");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.\n");

            Console.WriteLine("Tracking Status (from ITrackable[] array)\n");
            ITrackable[] trackableItems = { standardShipment, expressShipment, internationalShipment };
            foreach (ITrackable item in trackableItems)
            {
                report.PrintShipment(item);
            }

            Console.WriteLine("----------------------------------------\n");

            Console.WriteLine("Insurance (from IInsurable[] array)\n");
            IInsurable[] insurableItems = { standardShipment, expressShipment, internationalShipment };
            foreach (IInsurable item in insurableItems)
            {
                report.PrintInsurance(item);
            }
        }
    }
}