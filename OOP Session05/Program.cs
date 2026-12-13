#region Quistion 1
//Q1  Object Copying 
//a) What happens when you assign one object variable to another object variable? 
//b) Does assigning one object to another create a new object? Explain.
//c) What is the difference between copying an object and copying its reference? 

//a) لما تعمل Assign لمتغير Object لمتغير تاني، بيتم نسخ الـ Reference، وبالتالي المتغيرين بيشاوروا على نفس الـ Object في الذاكرة
//b) لا مش بيعمل Object جديد، هو بس بينسخ الـ Reference الخاص بالـ Object القديم
//c) Object بيعمل نسخة مستقلة تمامًا، والتغيير في واحدة مش بيأثر على التانية
//نسخ  Reference المتغيرين بيشاوروا على نفس الـ Object، وأي تغيير من خلال واحد بيظهر في التاني
#endregion

#region Quistion 2
//Q2  Shallow Copy vs Deep Copy 
//a) What is a Shallow Copy? 
//b) What is a Deep Copy? 
//c) What happens to reference-type members when a Shallow Copy is created? 
//d) What happens to reference-type members when a Deep Copy is created? 
//e) Give one situation where Deep Copy would be safer than Shallow Copy.

//a) بيعمل Object جديد، لكن ال Reference Members بتفضل بتشاور على نفس الـ Objects القديمة.
//b) بيعمل Object جديد، وكمان بيعمل نسخ مستقلة من ال Objects الموجودة جواه
//c) ال Reference Members بتشاور على نفس المكان في الذاكرة
//d) كل Object بيكون عنده نسخة مستقلة من الـ Reference Members.
//e) لما ننسخ بيانات عميل فيها قائمة طلبات (Orders)، الـ Deep Copy أفضل عشان أي تعديل على الطلبات في النسخة الجديدة ما يأثرش على بيانات العميل الأصلي.


#endregion

#region Quistion 3
//Q3  Static Members 
//a) What is a static field, and how is it different from an instance field? 
//b) What is a static method? Can a static method directly access instance members? 
//c) What is a static constructor, and when is it executed? 
//d) What is a static class? Can you create an object from a static class?

//a) Static Field: متغير مشترك بين كل الـ Objects
//Instance Field: كل Object بيكون عنده نسخة خاصة منه

//b) ال Static Method بتخص الـ Class نفسه، ومينفعش توصل مباشرة للـ Instance Members من غير Object.

//c)  هو Constructor بيستخدم لتهيئة الـ Static Members، وبيتنفذ تلقائيًا مرة واحدة فقط قبل أول استخدام للـ Class.

//d) هو Class يحتوي على Static Members فقط، ومينفعش نعمل منه Object.

#endregion

#region Quistion 4
//Q4  Extension Methods 
//a) What is an Extension Method? 
//b) What keyword must be used in the first parameter of an extension method? 
//c) Where must an extension method be declared? 
//d) Can an extension method access private members of the class it extends ?

//a) هي Method بتسمحلك تضيف وظائف جديدة لـ Class موجود بالفعل من غير ما تعدّل الكود الأصلي بتاعه.

//b) لازم نستخدم كلمة this في أول Parameter عشان نحدد الـ Type اللي عايزين نضيف له الـ Method.

//C) لازم تكون موجودة داخل Static Class، والـ Method نفسها لازم تكون Static.

//d) لا، مينفعش توصل مباشرة للـ Private Members، لكن تقدر تتعامل مع الـ Public Members.

#endregion

#region Quistion 5
//Q5  Partial Classes and Partial Methods 
//a) What is a Partial Class? 
//b) Why would a developer split one class into multiple files? 
//c) What is a Partial Method? 
//d) What happens if a declared partial method has no implementation?

//a) هو Class تقدر تقسّمه على أكتر من ملف، وفي وقت الـ Compilation الأجزاء كلها بتتجمع وتصبح Class واحد.


//b)  عشان ينظم الكود، ويسهّل قراءته وتعديله، خصوصًا لو ال Class كبير.


//c) هي Method بنعمل لها Declaration في جزء من الـ Partial Class، ونعمل Implementation في جزء تاني.


//d) لو الـ Partial Method مفيش لها Implementation، بيتم حذف تعريفها وأي استدعاء ليها أثناء الـ Compilation، في حالة الـ Partial Methods التقليدية الاختيارية.



#endregion

#region Quistion 6




public class DeliveryAddress
{
    public string City { get; set; }
    public string Street { get; set; }
    public int BuildingNumber { get; set; }

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return $"{BuildingNumber}, {Street}, {City}";
    }
}



public interface ITrackable
{
    string GetTrackingStatus();
}

public interface IInsurable
{
    decimal CalculateInsurance();
}


public abstract partial class Shipment : ITrackable, IInsurable
{
    private string trackingCode;
    private string description;
    private decimal weight;
    private decimal deliveryFee;
    private DeliveryAddress destination;

   
    public static int TotalShipmentsCreated;

    
    static Shipment()
    {
        TotalShipmentsCreated = 0;
        Console.WriteLine("Shipment System Initialized");
    }

    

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

    public DeliveryAddress Destination
    {
        get { return destination; }
        set
        {
            if (value != null)
                destination = value;
        }
    }

    

    public abstract decimal EstimatedCost { get; }

  

    public Shipment(
        string code,
        string description,
        decimal weight,
        decimal fee,
        DeliveryAddress destination)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Invalid Tracking Code");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Invalid Description");

        if (weight <= 0)
            throw new ArgumentException("Invalid Weight");

        if (fee <= 0)
            throw new ArgumentException("Invalid Delivery Fee");

        if (destination == null)
            throw new ArgumentException("Invalid Address");

        trackingCode = code;
        this.description = description;
        this.weight = weight;
        deliveryFee = fee;
        this.destination = destination;

        TotalShipmentsCreated++;
    }

    

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }

    

    public void UpdateWeight(decimal newWeight)
    {
        if (newWeight > 0)
            Weight = newWeight;
    }

    public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
    {
        if (newWeight > 0 && extraPackingWeight >= 0)
            Weight = newWeight + extraPackingWeight;
    }

   

    public Shipment CopyShipment()
    {
        return DeepCopy();
    }

    

    public Shipment ShallowCopy()
    {
        Shipment copy = (Shipment)this.MemberwiseClone();

        TotalShipmentsCreated++;

        return copy;
    }

    

    public Shipment DeepCopy()
    {
        Shipment copy = (Shipment)this.MemberwiseClone();

        copy.destination = new DeliveryAddress(
            destination.City,
            destination.Street,
            destination.BuildingNumber
        );

        TotalShipmentsCreated++;

        return copy;
    }

   

    public static int GetTotalShipmentsCreated()
    {
        return TotalShipmentsCreated;
    }

    

    public abstract decimal CalculateInsurance();

   

    protected void PrintBasicInfo()
    {
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight} KG");
        Console.WriteLine($"Delivery Fee: {DeliveryFee}");
        Console.WriteLine($"Address: {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        Console.WriteLine($"Tracking Status: {GetTrackingStatus()}");
    }

    public abstract void PrintShipment();

    

    partial void OnTrackingStatusChanged(string newStatus);
}


public abstract partial class Shipment
{
    private string trackingStatus = "Pending";

    public string GetTrackingStatus()
    {
        return trackingStatus;
    }

    public void UpdateTrackingStatus(string newStatus)
    {
        if (string.IsNullOrWhiteSpace(newStatus))
            return;

        if (trackingStatus != newStatus)
        {
            trackingStatus = newStatus;

            OnTrackingStatusChanged(newStatus);
        }
    }

  

    partial void OnTrackingStatusChanged(string newStatus)
    {
        Console.WriteLine(
            $"Tracking status changed to: {newStatus}"
        );
    }
}


public class StandardShipment : Shipment
{
    public StandardShipment(
        string code,
        string description,
        decimal weight,
        decimal fee,
        DeliveryAddress address)
        : base(code, description, weight, fee, address)
    {
    }

    public override decimal EstimatedCost
    {
        get
        {
            return DeliveryFee + (Weight * 5);
        }
    }

    public override decimal CalculateInsurance()
    {
        return EstimatedCost * 0.05m;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\n--- Standard Shipment ---");
        PrintBasicInfo();
    }
}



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

    public ExpressShipment(
        string code,
        string description,
        decimal weight,
        decimal fee,
        DeliveryAddress address,
        decimal extraFee)
        : base(code, description, weight, fee, address)
    {
        if (extraFee < 0)
            throw new ArgumentException("Invalid Extra Fee");

        this.extraFee = extraFee;
    }

    public override decimal EstimatedCost
    {
        get
        {
            return DeliveryFee + (Weight * 5) + ExtraFee;
        }
    }

    public override decimal CalculateInsurance()
    {
        return EstimatedCost * 0.08m;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\n--- Express Shipment ---");
        PrintBasicInfo();
        Console.WriteLine($"Extra Fee: {ExtraFee}");
    }
}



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

    public InternationalShipment(
        string code,
        string description,
        decimal weight,
        decimal fee,
        DeliveryAddress address,
        string country,
        decimal customsFee)
        : base(code, description, weight, fee, address)
    {
        if (string.IsNullOrWhiteSpace(country))
            throw new ArgumentException("Invalid Country");

        if (customsFee < 0)
            throw new ArgumentException("Invalid Customs Fee");

        destinationCountry = country;
        this.customsFee = customsFee;
    }

    public override decimal EstimatedCost
    {
        get
        {
            return DeliveryFee + (Weight * 5) + CustomsFee;
        }
    }

    public override decimal CalculateInsurance()
    {
        return EstimatedCost * 0.12m;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\n--- International Shipment ---");
        PrintBasicInfo();
        Console.WriteLine($"Country: {DestinationCountry}");
        Console.WriteLine($"Customs Fee: {CustomsFee}");
    }
}



public static class DeliveryUtilities
{
    public static void PrintSeparator()
    {
        Console.WriteLine("==========================================");
    }

    public static void PrintSystemTitle()
    {
        PrintSeparator();
        Console.WriteLine("          DELIVERY CENTER");
        PrintSeparator();
    }
}


public static class ShipmentExtensions
{
    public static string GetSummary(this Shipment shipment)
    {
        return $"{shipment.TrackingCode} | " +
               $"{shipment.GetType().Name.Replace("Shipment", "")} | " +
               $"{shipment.Weight} KG | " +
               $"{shipment.GetTrackingStatus()}";
    }

    public static bool IsDelivered(this Shipment shipment)
    {
        return shipment.GetTrackingStatus() == "Delivered";
    }
}


public class DeliveryCenter
{
    private List<Shipment> shipments = new List<Shipment>();

    public void AddShipment(Shipment shipment)
    {
        if (shipment != null)
            shipments.Add(shipment);
    }

    public void PrintAllShipments()
    {
        foreach (Shipment shipment in shipments)
        {
            shipment.PrintShipment();
        }
    }

    public void PrintTrackingStatuses()
    {
        foreach (Shipment shipment in shipments)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }
    }
}




#endregion