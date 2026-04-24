namespace clubMemberIndexer
{
    internal class Program
    {
        public const int Size = 15;  // global variable
        class ClubMembers
        {
            private string[] Members = new string[Size];
            public string ClubType { get; set; }
            public string ClubLocation { get; set; }
            public string MeetingDate { get; set; }

            // constructor
            public ClubMembers()
            {
                for (int i = 0; i < Size; i++)
                {
                    Members[i] = string.Empty;
                }
                ClubType = string.Empty;
                ClubLocation = string.Empty;
                MeetingDate = string.Empty;
            }
            //indexer get and set methods
            public string this[int index]
            {
                get
                {
                    string temp; 
                    if((index >= 0) && (index <= (Size - 1)))
                    {
                        temp = Members[index];
                    }
                    else
                    {
                        temp = "";
                    }
                    return (temp);
                }
                set
                {
                    if ((index >= 0) && (index <= (Size - 1)))
                    {
                        Members[index] = value;
                    }
                }
            }
        }
        static void Main(string[] args)
        {
            //create information
            ClubMembers myClub = new ClubMembers();
            bool endLoop = false;
            while (!endLoop)
            {
                int num = 0;
                while (num < 1 || num > Size)
                {
                    Console.WriteLine($"Enter member index # (1-{Size}):");
                    while (!int.TryParse(Console.ReadLine(), out num))
                    {
                        Console.WriteLine($"Enter member index # (1-{Size}):");
                    }
                }
                Console.WriteLine("Enter member name: ");
                myClub[num - 1] = Console.ReadLine();
                Console.WriteLine(myClub[num - 1]);
                Console.WriteLine("Press any key to continue, q to stop");
                string stop = Console.ReadLine();
                if (stop == "q")
                {
                    endLoop = true;
                }
            }
            Console.WriteLine("Enter club type: ");
            myClub.ClubType = Console.ReadLine();
            Console.WriteLine("Enter club location: ");
            myClub.ClubLocation = Console.ReadLine();
            Console.WriteLine("Enter meeting date: ");
            myClub.MeetingDate = Console.ReadLine();

            //display information
            Console.WriteLine($"=====Club Information=====");
            Console.WriteLine("Club members: ");
            for (int i = 0; i < Size; i++)
            {
                if (myClub[i] != string.Empty)
                {
                    Console.WriteLine(myClub[i]);
                }
            }
            Console.WriteLine($"Club type: {myClub.ClubType}");
            Console.WriteLine($"Club location: {myClub.ClubLocation}");
            Console.WriteLine($"Meeting date: {myClub.MeetingDate}");
        }
    }
}
