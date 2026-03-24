namespace _20260324_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Test std1=new Test(100,73);
            Test std2=new Test(100,73);

            

            std1.SetMid(88);
            std1.SetFinal(82);

            Console.WriteLine("1:" + std1.GetAvg().ToString());


            std2.SetMid(90);
            std2.SetFinal(85);

            Console.WriteLine("2:" + std2.GetAvg().ToString());
        }
    }
}
