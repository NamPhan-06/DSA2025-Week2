public class ArrayA
{
    private object[] elements;


    private int count;

    public ArrayA(int length)
    {
        elements = new object[length];
        count = 0; 
    }

    public object[] Items
    {
        get => elements;
        set => elements = value;
    }

    public void Add(object x)
    {
        if (count < elements.Length)
        {
            elements[count] = x;
            count++;
        }
        else
        {
            throw new InvalidOperationException("Array is full.");
        }
    }

    public bool Contains(object x)
    {
        for (int i = 0; i < count; i++)
        {
            if (elements[i] != null && elements[i].Equals(x))
            {
                return true;
            }
            if (x == null && elements[i] == null)
            {
                return true;
            }
        }
        return false;
    }

    public int IndexOf(object x)
    {
        for (int i = 0; i < count; i++)
        {
            if (elements[i] != null && elements[i].Equals(x))
            {
                return i; 
            }
            if (x == null && elements[i] == null)
            {
                return i;
            }
        }
        return -1;
    }

    public void Reverse()
    {
        int left = 0;
        int right = count - 1; 

        while (left < right)
        {
            object temp = elements[left];
            elements[left] = elements[right];
            elements[right] = temp;

            left++;
            right--;
        }
    }
    public override string ToString()
    {
        string result = "";
        for (int i = 0; i < count; i++)
        {
            result += elements[i] + " ";
        }
        return result.Trim();
    }
    static void Main()
    {
        ArrayA arr = new ArrayA(5);
        arr.Add(10);
        arr.Add(20);
        arr.Add(30);
        arr.Add(40);
        arr.Add(50);

        Console.WriteLine("Mang ban dau: ");
        Console.WriteLine(arr);

        Console.WriteLine("Mang co chua 30 khong: " + arr.Contains(30));
        Console.WriteLine("Vi tri cua 40: " + arr.IndexOf(40));

        arr.Reverse();
        Console.WriteLine("Mang sau khi dao: " + arr);
    }
}
