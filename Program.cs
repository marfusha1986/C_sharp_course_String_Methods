namespace C_sharp_course_String_Methods
{
    class Program
    {
        static void Main(string[] args)
        {
            var fullName = "Afusha Turhan ";
            Console.WriteLine("Trim: {0}",fullName.Trim());
            Console.WriteLine("ToUpper: {0}",fullName.Trim().ToUpper());


            var index = fullName.IndexOf(' ');
            var firstname = fullName.Substring(0, index);
            var lastname = fullName.Substring(index + 1);

            Console.WriteLine("Firstname: "+firstname);
            Console.WriteLine("Lastname: " + lastname);


            var names = fullName.Split(' ');
            Console.WriteLine("Firstname: " + names[0]);
            Console.WriteLine("Lastname: " + names[1]);

            Console.WriteLine(fullName.Replace("Afusha","Afag"));

            if(String.IsNullOrWhiteSpace(" "))
                Console.WriteLine("Invalid");



            float price = 26.75f;
            Console.WriteLine(price.ToString("C0"));
        }
    }
}
