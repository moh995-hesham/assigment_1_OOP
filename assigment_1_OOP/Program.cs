namespace assigment_1_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region PART01
            //// تطبيق جزء enum
            //Student std01 = new Student();
            //bool isparsed;
            //Console.WriteLine("enter ID");
            //int id;
            //do {
            //    isparsed = int.TryParse(Console.ReadLine(), out  id);


            //} while (!isparsed);
            //std01.Id = id;
            //Console.WriteLine("enter name ");
            //String?name = Console.ReadLine();
            //std01.Name = name;
            //Console.WriteLine("enter gender ");
            //Gender genderr;
            //do { 
            //isparsed=Enum.TryParse(Console.ReadLine(), out genderr);

            //}while (!isparsed);
            //std01.gender = genderr;
            //Console.WriteLine("thank you");
            //Console.WriteLine($"your name :{name} \n id :{id}\n gender :{genderr}");



            #endregion

            #region PART02

            #region Q-1

            //weekdays01 weekdays011 = new weekdays01();



            //foreach (weekdays01 days in Enum.GetValues(typeof(weekdays01)))
            //{
            //    Console.WriteLine(days);

            //}








            #endregion

            #region Q-2

            //person []Person = new person[3];
            //Person[0].name = "mohamed";
            //Person[0].age = 20;
            //Person[1].name = "ahmed";
            //Person[1].age = 25; 
            //Person[2].name = "hazem";
            //Person[2].age = 19;
            //for (int i = 0; i < Person.Length; i++) 
            //{ 
            //    Console.WriteLine($" name {i} :{Person[i].name}\nage {i}:{Person[i].age} ");

            //}





            #endregion

            #region Q-3
            //Console.WriteLine("Hallo");
            //Console.WriteLine("please enter name ");
            //String? name=Console.ReadLine();

            //Console.WriteLine("please enter month");
            //int.TryParse(Console.ReadLine(), out int month1);
            //switch (month1) {
            //    case 12 or 1or 2:
            //        Console.WriteLine("season");
            //        Console.WriteLine(Seas_on.Winter);
            //        break;
            //    case 5 or 4or 3:
            //        Console.WriteLine("season");
            //        Console.WriteLine(Seas_on.Spring);
            //        break;
            //    case 8or 7 or 6:
            //        Console.WriteLine("season");
            //        Console.WriteLine(Seas_on.Summer);
            //        break;
            //    case 11 or 10 or 9:
            //        Console.WriteLine("season");
            //        Console.WriteLine(Seas_on.Autumn);
            //        break;

            //}



            #endregion

            #region Q-4

            //permission1 per1 = (permission1)1;
            //Console.WriteLine(per1);
            //per1 = per1 ^ permission1.Execute;
            //Console.WriteLine(per1);
            //per1 = per1 ^ permission1.Write;
            //Console.WriteLine(per1);
            //per1 = per1 ^ permission1.Delete;
            //Console.WriteLine(per1);



            #endregion

            #region Q-5
            //Console.WriteLine("please enter primary color or not");
            //Colors col;
            //bool check = Enum.TryParse(Console.ReadLine(), out col);
            //if (check==true) {
            //    Console.WriteLine("primary color ");
            //}
            //else Console.WriteLine("not primary color ");




            #endregion

            #region Q-6
            //Point dis=new Point();
            //Console.WriteLine("enter X Point ");
            //double.TryParse(Console.ReadLine(), out double x);
            //Console.WriteLine("enter Y Point ");
            //double.TryParse(Console.ReadLine(), out double y);
            //double result = dis.distance(x,y);
            //Console.WriteLine($"distance = {result}");



            #endregion

            #region Q-7
            //person[] pe1 =new person[3] ;
            //pe1[0].name = "mohamed";
            //pe1[0].age = 35;
            //pe1[1].name = "salma";
            //pe1[1].age = 25;
            //pe1[2].name = "salah";
            //pe1[2].age = 40;
            //if (pe1[0].age > pe1[1].age)
            //{
            //    if (pe1[0].age > pe1[2].age)
            //    {
            //        Console.WriteLine(pe1[0].name);
            //        Console.WriteLine(pe1[0].age);
            //    }
            //    else
            //    {

            //        Console.WriteLine(pe1[2].name);
            //        Console.WriteLine(pe1[2].age);
            //    }

            //}
            //else if (pe1[0].age < pe1[1].age)
            //{
            //    if (pe1[1].age > pe1[2].age)
            //    {
            //        Console.WriteLine(pe1[1].name);
            //        Console.WriteLine(pe1[1].age);
            //    }
            //    else
            //    {

            //        Console.WriteLine(pe1[2].name);
            //        Console.WriteLine(pe1[2].age);
            //    }
            //}
            //else
            //{

            //    Console.WriteLine(pe1[2].name);
            //    Console.WriteLine(pe1[2].age);
            //}








                #endregion











                #endregion




            }
        }
}
