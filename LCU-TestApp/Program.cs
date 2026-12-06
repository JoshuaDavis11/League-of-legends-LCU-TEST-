namespace LCU_TestApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filePath = "C:\\Riot Games\\League of Legends\\lockfile";
            string password = "";
            string port = "";
            // This implementation doesnt work because the file is being written into by others (riot in this case) and stream reader here opens with the default of not letting others write into it so windows blocked the conflict from happening.
            //try
            //{
            //    string filePath = "C:\\Riot Games\\League of Legends\\lockfile";

            //    StreamReader reader = new StreamReader(filePath);
            //    string line = reader.ReadLine();

            //    while (line != null)
            //    {
            //        Console.WriteLine(line);
            //        line = reader.ReadLine();

            //    }
            //    reader.Close();
            //    Console.ReadLine();
            //}
            //catch (Exception e)
            //{
            //    Console.WriteLine(e.Message);
            //}


            try
            {
                //File access is what im doing, fileshare is what i let others do
                using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    using (StreamReader sr = new StreamReader(fs))
                    {
                        //file is just one line so no loop needed
                        string line = sr.ReadLine();

                        if(line != null) {
                            string[] output = line.Split(":");
                            password = output[3];
                            port = output[2];
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}
