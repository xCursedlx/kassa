using System.ComponentModel.Design;

namespace kassa
{
    internal class Program
    {
        int check = 0;
        int vblruchka = 0;
        int zak = 0;
        int j = 0;
        string napit = "";
        int t = 1;
        int checkold = 0;
        int d = 0;
        int otm = 0;
        string[] dops = new string[6];
        static void Main(string[] args)
        {
            Program p = new Program();
            int exit = 0;
            while (exit == 0)
            {
                p.Clear();
                Console.WriteLine("Кофейня MilkWorld привествует!");
                Console.WriteLine();
                Console.WriteLine("1. Создать заказ");
                Console.WriteLine("2. Выручка (report)");
                Console.WriteLine("3. Выход");
                Console.WriteLine();
                Console.Write("Выберите команду: ");
                int.TryParse(Console.ReadLine(), out int v);
                switch (v)
                {
                    case 1:
                        
                        p.Zakaz();

                        break;
                    case 2:
                        
                        p.Rep();
                        break;
                    case 3:
                        exit = 1;
                        break;
                    default:
                        Console.WriteLine("Неправильный выбор.");
                        break;

                }
            }
        }
        public void Zakaz()
        {
            j = 0;
            check = 0;
            otm = 0;
            napit = "";
            while (otm == 0)
            {
                Clear();
                Console.WriteLine("Напиток");
                Console.WriteLine();
                Console.WriteLine("1. Эспрессо - 50 руб.");
                Console.WriteLine("2. Американо - 60 руб.");
                Console.WriteLine("3. Капучино - 80 руб.");
                Console.WriteLine("4. Латте - 85 руб.");
                Console.WriteLine("5. Чай (черный/зеленый) - 40 руб.");
                Console.WriteLine("6. Отмена");
                Console.WriteLine();
                Console.Write("Выберите напиток: ");
                int.TryParse(Console.ReadLine(), out int nap);

                switch (nap)
                {
                    case 1:
                        Clear();
                        otm = Esp();
                        if (otm == 1)
                            break;
                        Dop();
                        Chec();
                        break;
                    case 2:
                        Clear();
                        otm = Amer();
                        if (otm == 1)
                            break;
                        Dop();
                        Chec();

                        break;
                    case 3:
                        Clear();
                        otm = Cap();
                        if (otm == 1)
                            break;
                        Dop();
                        Chec();

                        break;
                    case 4:
                        Clear();
                        otm = Lat();
                        if (otm == 1)
                            break;
                        Dop();
                        Chec();

                        break;
                    case 5:
                        Clear();
                        otm = Tea();
                        if (otm == 1)
                            break;
                        Dop();
                        Chec();

                        break;
                    case 6:
                        Console.Clear();
                        otm = 1;                        
                        break;

                    default:
                        Console.WriteLine("Неправильный выбор.");
                        break;
                }

            }
        }
        private int Esp()
        {
            while (t == 1)
            {
                napit = "Эспрессо";

                Console.WriteLine();
                Console.WriteLine($"Выбранный напиток - {napit}");
                Console.WriteLine("Верно?");
                Console.WriteLine();

                string yn = Console.ReadLine();
                switch (yn)
                {
                    case "Да" or "да" or "y" or "Y" or "yes" or "Yes":
                        check += 50;
                        t = 0;
                        
                        break;
                    case "Нет" or "нет" or "n" or "N" or "no" or "No":
                        
                        return 1;

                    default:
                        Console.WriteLine();
                        Console.WriteLine("Неправильный выбор.(Да/Нет)");
                        break;
                }
            }
            return 0;
        }
        private int Amer()
        {
            while (t == 1)
            {
                napit = "Американо";

                Console.WriteLine();
                Console.WriteLine($"Выбранный напиток - {napit}");
                Console.WriteLine("Верно?");
                Console.WriteLine();

                string yn = Console.ReadLine();
                switch (yn)
                {
                    case "Да" or "да" or "y" or "Y" or "yes" or "Yes":
                        check += 60;
                        t = 0;
                        break;
                    case "Нет" or "нет" or "n" or "N" or "no" or "No":

                        return 1;
                        break;

                    default:
                        Console.WriteLine();
                        Console.WriteLine("Неправильный выбор.(Да/Нет)");
                        break;
                }
            }
            return 0;
        }
        private int Cap()
        {
            while (t == 1)
            {
                napit = "Капучинно";

                Console.WriteLine();
                Console.WriteLine($"Выбранный напиток - {napit}");
                Console.WriteLine("Верно?");
                Console.WriteLine();

                string yn = Console.ReadLine();
                switch (yn)
                {
                    case "Да" or "да" or "y" or "Y" or "yes" or "Yes":
                        check += 80;
                        t = 0;
                        break;
                    case "Нет" or "нет" or "n" or "N" or "no" or "No":
                        return 1;
                        break;

                    default:
                        Console.WriteLine();
                        Console.WriteLine("Неправильный выбор.(Да/Нет)");
                        break;
                }
            }
            return 0;
        }
        private int Lat()
        {
            while (t == 1)
            {
                napit = "Латте" ; 
                
                Console.WriteLine();
                Console.WriteLine($"Выбранный напиток - {napit}");
                Console.WriteLine("Верно?");
                Console.WriteLine();

                string yn = Console.ReadLine();
                switch (yn)
                {
                    case "Да" or "да" or "y" or "Y" or "yes" or "Yes":
                        check += 85;
                        t = 0;
                        break;
                    case "Нет" or "нет" or "n" or "N" or "no" or "No":
                        return 1;
                        break;

                    default:
                        Console.WriteLine();
                        Console.WriteLine("Неправильный выбор.(Да/Нет)");
                        break;
                }
            }
            return 0;
        }

        private void Dop()
        {
            checkold = check;
            if (d == 1)
                Console.WriteLine("Данная добавка уже есть");
            Console.WriteLine();
            Console.WriteLine("Нунжна добавка?");
            string nee = Console.ReadLine();
            if (nee == "Да" || nee == "да" || nee == "Yes" || nee == "yes" || nee == "Y" || nee == "y")
            {


                t = 1;
                Clear();
                
                d = 0;
                Console.WriteLine("Какая добавка?");
                Console.WriteLine();
                Console.WriteLine("1. Молоко - 10 руб.");
                Console.WriteLine("2. Сахар - бесплатно.");
                Console.WriteLine("3. Сироп ванильный - 15 руб.");
                Console.WriteLine("4. Сироп карамельный - 15 руб.");
                Console.WriteLine("5. Взбитые сливки - 20 руб.");
                Console.WriteLine("6. Корица - 5 руб.");
                int.TryParse(Console.ReadLine(), out int num);
                Clear();
                
                switch (num)
                {
                    case 1:


                        j = 0;
                        if (dops[j] == "Молоко")
                            {
                                d = 1;
                                Dop();
                            }
                        
                        dops[0] = "Молоко";
                        check += 10;
                        break;
                    case 2:

                        j = 1;
                        if (dops[j] == "Сахар")
                            {
                                d = 1;
                                Dop();
                            }
                        
                        dops[1] = "Сахар";
                        check += 0; break;
                    case 3:

                        j = 2;
                        if (dops[j] == "Сироп ванильный")
                            {
                                d = 1;
                                Dop();
                            }
                        
                        dops[2] = "Сироп ванильный";
                        check += 15;
                        break;
                    case 4:

                        j = 3;
                        if (dops[j] == "Сироп карамельный")
                            {
                                d = 1;
                                Dop();
                            }
                        dops[3] = "Сироп карамельный";
                        check += 15;
                        break;
                    case 5:
                        j = 4;
                        if (dops[j] == "Взбитые сливки")
                            {
                                d = 1;
                                Dop();
                            }
                        dops[4] = "Взбитые сливки";
                        check += 20;
                        break;
                    case 6:
                        j = 5;
                        if (dops[j] == "Корица")
                            {
                                d = 1;
                                Dop();
                            }
                        dops[5] = "Корица";
                        check += 5;
                        break;
                    default:
                        Console.WriteLine();
                        Console.WriteLine("Неправильный выбор.(от 1 до 6)");
                        break;
                }
                Console.WriteLine($"Выбраная добавка - {dops[num-1]}");
                Console.WriteLine("Верно?");
                string rrr = Console.ReadLine();
                int r = 0;
                while (r == 0)
                {
                    if (rrr == "No" || rrr == "no" || rrr == "n" || rrr == "N" || rrr == "Нет" || rrr == "нет")
                    {
                        check = checkold;
                        r = 1;
                        

                    }
                    else if (rrr == "Yes" || rrr == "yes" || rrr == "y" || rrr == "Y" || rrr == "Да" || rrr == "да")
                    {
                        r = 1;
                    }
                    else
                    {
                        Console.WriteLine("Неправильный выбор (Да/Нет).");
                        Console.WriteLine();
                    }
                }
                Dop();
            }
            else if (nee == "Нет" || nee == "нет" || nee == "No" || nee == "no" || nee == "N" || nee == "n")
            {
                
                return;
            }
            else 
            {
                Clear();
                Console.WriteLine("Неправильный выбор.(Да/Нет)");
                Dop();
            }
        }

        public void Rep()
        {
            Clear();
            string vblr = $"Выручка за смену - {vblruchka}";
            string prob = new string('-', vblr.Length);
            Console.WriteLine("Выручка");
            Console.WriteLine(prob);
            Console.WriteLine($"Кол-во заказов - {zak}");
            Console.WriteLine($"Выручка за смену - {vblruchka}");
            Console.WriteLine(prob);
        }
        public void Clear()
        {
            Console.Clear();
            Console.WriteLine("Кофейня MilkWorld привествует!");
            Console.WriteLine();
        }
        public int Tea()
        {
            t = 1;
            Clear();
            Console.WriteLine();
            Console.WriteLine("Какой чай?");
            Console.WriteLine();
            Console.WriteLine("1. Черный");
            Console.WriteLine("2. Зеленый");
            Console.WriteLine();
            Console.Write("Выберите вид чая: ");
            int.TryParse(Console.ReadLine(), out int vid);
            Console.WriteLine();
            if (vid == 1)
            {
                napit = "Чай (черный)";
            }
            else if (vid == 2)
            {
                napit = "Чай (зеленый)";
            }
            else
            {
                Console.WriteLine("Неправильный выбор.");
            }
            while (t == 1)
            {
                Console.WriteLine();
                Console.WriteLine($"Выбранный напиток - {napit}");
                Console.WriteLine("Верно?");

                string yn = Console.ReadLine();
                switch (yn)
                {
                    case "Да" or "да" or "y" or "Y" or "yes" or "Yes":
                        check += 40;
                        t = 0;
                        break;
                    case "Нет" or "нет" or "n" or "N" or "no" or "No":
                        return 1;
                        break;

                    default:
                        Console.WriteLine();
                        Console.WriteLine("Неправильный выбор.(Да/Нет)");
                        break;
                }
            }
            return 0;
        }
        public void Chec()
        {
            int d = 0;
            Clear();
            Console.WriteLine("Чек");
            Console.WriteLine();
            Console.Write($"Напиток - ");

            if(napit == "Эспрессо")
                Console.WriteLine("Эспрессо - 50 руб.");
            if (napit == "Американо.")
                Console.WriteLine("Американо - 60 руб.");
            if (napit == "Капучино")
                Console.WriteLine("Капучино - 80 руб.");
            if (napit == "Латте")
                Console.WriteLine("Латте - 85 руб.");
            if (napit == "Чай (зеленый)")
                Console.WriteLine("Чай (зеленый) - 40 руб.");
            if (napit == "Чай (черный)")
                Console.WriteLine("Чай (черный) - 40 руб.");


            if (dops[0] == "Молоко")
                Console.WriteLine("+ Молоко - 10 руб.");
            if (dops[1] == "Сахар")
                Console.WriteLine("+ Сахар - бесплатно.");
            if (dops[2] == "Сироп ванильный")
                Console.WriteLine("+ Сироп ванильный - 15 руб.");
            if (dops[3] == "Сироп карамельный")
                Console.WriteLine("+ Сироп карамельный - 15 руб.");
            if (dops[4] == "Взбитые сливки")
                Console.WriteLine("+ Взбитые сливки - 20 руб.");
            if (dops[5] == "Корица")
                Console.WriteLine("+ Корица - 5 руб.");
            Console.WriteLine();
            Console.WriteLine($"Итого к оплате - {check}");
            Console.WriteLine("Перейдем к оплате?");
            Console.WriteLine("1. Да");
            Console.WriteLine("2. Отмена заказа");
            int.TryParse(Console.ReadLine(), out int sw);
            switch(sw)
            {
                case 1:

                    break;
                case 2:
                    Console.Clear();
                    otm = 1;
                    break;

            }    
        }
        
    }
}
