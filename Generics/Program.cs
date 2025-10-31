using Generics;

internal class Program
{
    

    private static void Main(string[] args)
    {
        // შექმენი ჯენერიკული კლასი სახელად Box, რომელიც ინახავს ერთ ფროფერთის. დაწერე მეთოდები ამ ფროფერთის მნიშვნელობის დასაყენებლად და დასაბრუნებლად.შექმენი Box<string> და Box<int> ობიექტები და ტესტი ჩაატარე.


        Box<int> box = new Box<int>();
        box.Value = 25;
        Console.WriteLine(box.Value);

        Box<string> box2 = new Box<string>();
        box2.Value = "jeko";
        Console.WriteLine(box2.Value);







        //დაწერე ჯენერიკული მეთოდი, რომელიც მიიღებს მასივს და ინდექსს და დააბრუნებს ახალ მასივს, სადაც მოცემული ინდექსის ელემენტს ამოიღებს,შეამოწმე მეთოდი სტრინგებისა და მთელი რიცხვების მასივზე.




        int[] numbers= {1,2,3,4,5};
        string[] words = { "kobalti", "natriumi", "wyalbadi", "vercli", "ftori" };


        DeleteOne item = new DeleteOne();
        item.Delete(numbers);
        item.Delete(words);

       




        //შექმენი ჯენერიკული ინტერფეისი სახელად IDisplay, რომელსაც ექნება ერთი მეთოდი Display, რომელიც ეკრანზე გამოიტანს ობიექტის მნიშვნელობას.შექმენი კლასი, რომელიც ახორციელებს ამ ინტერფეისს და გამოიტანს სტრინგებსა და რიცხვებს.შექმენი ორი კლასი, ერთი სტრინგებისთვის, მეორე კი რიცხვებისთვის და შეამოწმე.





        NumClass number = new NumClass();
        number.Display(20);


        StringClass word = new StringClass();
        word.Display("mamamia");






        // შექმენი ჯენერიკული კლასი Pair, რომელიც ორი ტიპის ფროფერთის შეიცავს.შექმენი Pair<string, int> ობიექტი და ტესტი ჩაატარე


        Pair<string, int> person = new Pair<string, int>();
        person.Name = "jeko";
        person.Age = 26;

        person.Myinfo();







        // დაწერე ჯენერიკული მეთოდი, რომელიც სიიდან ამოიღებს დუბლიკატებს. შეამოწმე მეთოდი სტრინგებისა და მთელი რიცხვების სიაზე

        int[] numbers2 = { 1, 2, 1, 4, 2, 2, 5 };
        Duplicates<int> duplicate = new Duplicates<int>();
        
        List<int> result = duplicate.DeleteDublicate(numbers2);
        
        foreach (int i in result)
        {
            Console.WriteLine(i);
        }



    }
}