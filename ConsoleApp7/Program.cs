using System;

// Questions

// Question 1
// a) A struct is a value type, so copying it creates an independent copy.
// A class is a reference type, so copying it copies the reference to the same object.
// b) Classes are better for large applications because they support
// inheritance, polymorphism, and better code reuse.

// Question 2
// a) Shipment is the parent class.
// b) ExpressShipment is the child class.
// c) ExpressShipment inherits TrackingCode and other accessible members from Shipment.
// d) Inheritance avoids code duplication and makes the code easier to maintain.


// DeliveryAddress Struct


public struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return BuildingNumber + " " + Street + ", " + City;
    }
}

// Shipment Base Class

public class Shipment
{
    private string trackingCode;
    private string description;
    private decimal weight;
    private decimal deliveryFee;

    public string TrackingCode
    {
        get { return trackingCode; }
    }

    public string Description
    {
        get { return description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                description = value;
        }
    }

    public decimal Weight
    {
        get { return weight; }
        set
        {
            if (value > 0)
                weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get { return deliveryFee; }
        private set
        {
            if (value > 0)
                deliveryFee = value;
        }
    }

    public DeliveryAddress Destination { get; set; }

    public virtual decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5); }
    }

    // Constructor 1
    public Shipment(string trackingCode)
        : this(
            trackingCode,
            "Unknown",
            1,
            50,
            new DeliveryAddress("Cairo", "Unknown", 1))
    {
    }

    // Constructor 2
    public Shipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination)
    {
        this.trackingCode =
            !string.IsNullOrWhiteSpace(trackingCode)
            ? trackingCode : "Unknown";

        this.description = "Unknown";
        this.Description = description;

        this.weight = 1;
        this.Weight = weight;

        this.deliveryFee = 50;
        this.DeliveryFee = deliveryFee;

        Destination = destination;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }

    protected void PrintCommonInfo()
    {
        Console.WriteLine("Tracking Code : " + TrackingCode);
        Console.WriteLine("Description   : " + Description);
        Console.WriteLine("Weight        : " + Weight + " KG");
        Console.WriteLine("Delivery Fee  : " + DeliveryFee + " EGP");
    }

    public virtual void PrintShipment()
    {
        PrintCommonInfo();
        Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
    }
}


// StandardShipment Class

public class StandardShipment : Shipment
{
    public StandardShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }
    public override void PrintShipment()
    {
        Console.WriteLine("Standard Shipment\n");
        PrintCommonInfo();
        Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
    }
}


// ExpressShipment Class


public class ExpressShipment : Shipment
{
    private decimal extraFee;

    public decimal ExtraFee
    {
        get { return extraFee; }
        set
        {
            if (value >= 0)
                extraFee = value;
        }
    }

    public override decimal EstimatedCost
    {
        get { return base.EstimatedCost + ExtraFee; }
    }

    public ExpressShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination,
        decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        ExtraFee = extraFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Express Shipment\n");
        PrintCommonInfo();
        Console.WriteLine("Extra Fee     : " + ExtraFee + " EGP");
        Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
    }
}


// ==========================================
// InternationalShipment Class
// ==========================================

public class InternationalShipment : Shipment
{
    private string destinationCountry;
    private decimal customsFee;

    public string DestinationCountry
    {
        get { return destinationCountry; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                destinationCountry = value;
        }
    }

    public decimal CustomsFee
    {
        get { return customsFee; }
        set
        {
            if (value >= 0)
                customsFee = value;
        }
    }

    public override decimal EstimatedCost
    {
        get { return base.EstimatedCost + CustomsFee; }
    }

    public InternationalShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination,
        string destinationCountry,
        decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        this.destinationCountry = "Unknown";
        DestinationCountry = destinationCountry;

        CustomsFee = customsFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment\n");
        PrintCommonInfo();
        Console.WriteLine("Destination Country: " + DestinationCountry);
        Console.WriteLine("Customs Fee        : " + CustomsFee + " EGP");
        Console.WriteLine("Estimated Cost     : " + EstimatedCost + " EGP");
    }
}


// ==========================================
// DeliveryCenter Class
// ==========================================

public class DeliveryCenter
{
    public string CenterName { get; set; }

    private Shipment[] shipments = new Shipment[20];

    public DeliveryCenter(string centerName)
    {
        CenterName = centerName;
    }

    // Integer Indexer
    public Shipment this[int index]
    {
        get
        {
            if (index >= 0 && index < shipments.Length)
                return shipments[index];

            return null;
        }
        set
        {
            if (index >= 0 && index < shipments.Length)
                shipments[index] = value;
        }
    }

    // String Indexer
    public Shipment this[string trackingCode]
    {
        get
        {
            foreach (Shipment shipment in shipments)
            {
                if (shipment != null &&
                    shipment.TrackingCode == trackingCode)
                {
                    return shipment;
                }
            }

            return null;
        }
    }
    public bool AddShipment(Shipment shipment)
    {
        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i] == null)
            {
                shipments[i] = shipment;
                return true;
            }
        }

        return false;
    }

    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i] != null &&
                shipments[i].TrackingCode == trackingCode)
            {
                for (int j = i; j < shipments.Length - 1; j++)
                {
                    shipments[j] = shipments[j + 1];
                }

                shipments[shipments.Length - 1] = null;
                return true;
            }
        }

        return false;
    }

    public void PrintAllShipments()
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine("Delivery Center : " + CenterName);
        Console.WriteLine("========================================");

        foreach (Shipment shipment in shipments)
        {
            if (shipment != null)
            {
                shipment.PrintShipment();
                Console.WriteLine("----------------------------------------");
            }
        }
    }
}



// Main Program


public class Program
{
    static string ReadText(string message)
    {
        string value;

        do
        {
            Console.Write(message);
            value = Console.ReadLine();

        } while (string.IsNullOrWhiteSpace(value));

        return value;
    }

    static decimal ReadDecimal(string message, bool allowZero = false)
    {
        decimal value;

        while (true)
        {
            Console.Write(message);

            if (decimal.TryParse(Console.ReadLine(), out value))
            {
                if (allowZero ? value >= 0 : value > 0)
                    return value;
            }

            Console.WriteLine("Invalid value. Try again.");
        }
    }

    static int ReadInt(string message)
    {
        int value;

        while (true)
        {
            Console.Write(message);

            if (int.TryParse(Console.ReadLine(), out value) && value > 0)
                return value;

            Console.WriteLine("Invalid value. Try again.");
        }
    }

    static DeliveryAddress ReadAddress()
    {
        string city = ReadText("City: ");
        string street = ReadText("Street: ");
        int buildingNumber = ReadInt("Building Number: ");

        return new DeliveryAddress(city, street, buildingNumber);
    }

    static void Main(string[] args)
    {
        Console.Write("Enter Delivery Center Name: ");
        string centerName = ReadText("");

        DeliveryCenter center = new DeliveryCenter(centerName);

        // Create Standard Shipment
        Console.WriteLine("\nEnter Standard Shipment Data");

        string tracking1 = ReadText("Tracking Code: ");
        string description1 = ReadText("Description: ");
        decimal weight1 = ReadDecimal("Weight: ");
        decimal fee1 = ReadDecimal("Delivery Fee: ");
        DeliveryAddress address1 = ReadAddress();

        StandardShipment standard = new StandardShipment(
            tracking1, description1, weight1, fee1, address1);

        if (center.AddShipment(standard))
            Console.WriteLine("\nShipment Added Successfully.");


        // Create Express Shipment
        Console.WriteLine("\nEnter Express Shipment Data");

        string tracking2 = ReadText("Tracking Code: ");
        string description2 = ReadText("Description: ");
        decimal weight2 = ReadDecimal("Weight: ");
        decimal fee2 = ReadDecimal("Delivery Fee: ");
        DeliveryAddress address2 = ReadAddress();
        decimal extraFee = ReadDecimal("Extra Fee: ", true);

        ExpressShipment express = new ExpressShipment(
            tracking2, description2, weight2, fee2, address2, extraFee);
        if (center.AddShipment(express))
            Console.WriteLine("\nShipment Added Successfully.");


        // Create International Shipment
        Console.WriteLine("\nEnter International Shipment Data");

        string tracking3 = ReadText("Tracking Code: ");
        string description3 = ReadText("Description: ");
        decimal weight3 = ReadDecimal("Weight: ");
        decimal fee3 = ReadDecimal("Delivery Fee: ");
        DeliveryAddress address3 = ReadAddress();
        string country = ReadText("Destination Country: ");
        decimal customsFee = ReadDecimal("Customs Fee: ", true);

        InternationalShipment international = new InternationalShipment(
            tracking3, description3, weight3, fee3,
            address3, country, customsFee);

        if (center.AddShipment(international))
            Console.WriteLine("\nShipment Added Successfully.");


        // Print All Shipments
        center.PrintAllShipments();


        // Search Shipment
        Console.Write("\nEnter Tracking Code to Search: ");
        string searchCode = Console.ReadLine();

        Shipment foundShipment = center[searchCode];

        if (foundShipment != null)
        {
            Console.WriteLine("\nShipment found:");
            foundShipment.PrintShipment();
        }
        else
        {
            Console.WriteLine("Shipment not found.");
        }


        // Remove Shipment
        Console.Write("\nEnter Tracking Code to Remove: ");
        string removeCode = Console.ReadLine();

        bool removed = center.RemoveShipment(removeCode);

        if (removed)
            Console.WriteLine("\nShipment Removed Successfully.");
        else
            Console.WriteLine("\nShipment not found.");


        // Print Remaining Shipments
        Console.WriteLine("\n========================================");
        Console.WriteLine("Remaining Shipments");
        Console.WriteLine("========================================");

        center.PrintAllShipments();
    }
}