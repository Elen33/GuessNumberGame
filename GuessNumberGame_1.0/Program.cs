namespace GuessNumberGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();   //创建随机数生成器
            int randNumber = random.Next(1, 101);
            //Console.WriteLine(randNumber);
            int guessNumber = 0;
            int maxGuess = 10;
            int remainGuess = maxGuess;     //剩余猜测次数，便于后期维护
            while (remainGuess > 0)
            {
                Console.WriteLine($"请输入你猜测的数字：(1-100)");
                if (!int.TryParse(Console.ReadLine(), out guessNumber))     //判断输入是否为数字
                {
                    Console.WriteLine("输入的不是数字，请输入一个有效的数字！按任意键继续！");
                    Console.ReadKey();
                    Console.Clear();
                    continue;
                }
                else if (guessNumber < 1 || guessNumber > 100)    //判断输入是否在范围内
                {
                    Console.WriteLine("输入的数字不在范围内，请输入一个有效的数字！按任意键继续！");
                    Console.ReadKey();
                    Console.Clear();
                    continue;
                }
                remainGuess--;    //每次循环减少一次机会

                if (guessNumber > randNumber)
                {
                    Console.WriteLine($"猜测的数字太大了！你还有{remainGuess}次猜测机会!");
                    Console.WriteLine();
                }
                else if (guessNumber < randNumber)
                {
                    Console.WriteLine($"猜测的数字太小了！你还有{remainGuess}次猜测机会!");
                    Console.WriteLine();
                }
                else
                {
                    Console.WriteLine("恭喜你，猜对了！");
                    Console.WriteLine($"你一共猜了{maxGuess - remainGuess}次。");
                    Console.ReadKey();
                    //break;
                }
                if (remainGuess == 0)
                {
                    Console.WriteLine("很遗憾，你没有猜对！");
                    Console.WriteLine($"正确答案是：{randNumber}。");
                    Console.ReadKey();
                }
            }

        }
    }
}
