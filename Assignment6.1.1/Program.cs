/*In C# implement a singly linked list with each node representing a house. 
 * You may add data in it like house number, brief address, type of house (like ranch, colonial). 
 * Each house (node) will be linked to the next. 
 * Create a method to search for a house by its number and then display the details */


public class House
{
    public int HouseNumber { get; set; }
    public string HouseAddress { get; set; }

    public HouseType Type { get; set; }
    public House Next { get; set; }  // link to get next house

    public House(int houseNumber, string houseAddress, HouseType type)
    {
        HouseNumber = houseNumber;
        HouseAddress = houseAddress;
        Type = type;
        Next = null;
    }
    public void DisplayDetails()
    {
        Console.WriteLine($"House Number: {HouseNumber}");
        Console.WriteLine($"Address: {HouseAddress}");
        Console.WriteLine($"Type: {Type.ToString()}");
    }
}
public enum HouseType
{
    Ranch,
    Colonial,
    Victorian,
    Modern
}
public class HouseLinkedList
{
    private House head;   // start of the linked list (first house)

    public HouseLinkedList()
    {
        head = null;  // initialize list with no houses
    }

    public void AddHouse(int houseNumber, string houseAddress, HouseType type)
    {
        House newHouse = new House(houseNumber, houseAddress, type);

        if (head == null)
        {
            head = newHouse; // set new house as the head
            return;

        }
        House current = head; // start at the head

        while (current.Next != null)
        {
            current = current.Next;  // move to the next house
        }
        current.Next = newHouse; //  link last house to new house
    }

    public void SearchByHouseNumber(int houseNumber)
    {
        House current = head;
        bool found = false;

        while (current != null)
        {
            if(current.HouseNumber == houseNumber)
            {
                Console.WriteLine("House found");
                current.DisplayDetails();
                found = true;
                break;
            }
            current = current.Next;
        }
        if (!found)
        {
            Console.WriteLine($"House with number {houseNumber} not found.");
        }
    }
}
class Program
{
    static void Main(string[] args)
    {
        HouseLinkedList houseLinkedList = new HouseLinkedList();

        houseLinkedList.AddHouse(101, "123 Pine St", HouseType.Ranch);
        houseLinkedList.AddHouse(102, "456 Oak Ln", HouseType.Victorian);

        houseLinkedList.SearchByHouseNumber(102);
    }
}

