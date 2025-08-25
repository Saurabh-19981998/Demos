namespace _25_FileOperationDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Define the file paths

            string simpleFilePath = "simple_exaple.txt";
            string appendFilePath = "append_Data.txt";
            string streamWriterFilePath = "streamWRiter_data.txt";
            string largeFIlePath = "large_data.txt";

            //1. Writing to the files (exisiting file)
            try
            {
                string content = "Hello, this is the first line for content";
                File.WriteAllText(simpleFilePath, content);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            //2. AppendAllText: Add text to an exisiting (crearte if not exist)

            try
            {
                File.AppendAllText(appendFilePath, "Initial content for appending");
                File.AppendAllText(appendFilePath, "This line was appended.\n");
                File.AppendAllText(appendFilePath, "Another line was appended.");
                Console.WriteLine("Content appended successfully.");

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            //3. StreamWriter : More control, 

            try
            {
                using(StreamWriter sw = new StreamWriter(streamWriterFilePath, false))
                {
                    sw.WriteLine("This is the first line from StreamWriter.");
                    sw.WriteLine("This is the second line.");
                    sw.Write("This is a partial line ");
                    sw.WriteLine("completed by another WriteLine.");
                }

                using (StreamWriter sw = new StreamWriter(streamWriterFilePath, true)) // true means append
                {
                    sw.WriteLine("This line was appended by StreamWriter.");
                }
                Console.WriteLine("Content appended successfully using StreamWriter.");
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            //section 2 - Redaing from files

            string readContent =  File.ReadAllText(simpleFilePath);
            Console.WriteLine(readContent);

            string[] Lines = File.ReadAllLines(appendFilePath);
            foreach (string line in Lines)
            {
                Console.WriteLine($"- {line}");
            }

            File.Exists(simpleFilePath);
            File.Delete(appendFilePath);
            //File.Move();
            File.Copy(simpleFilePath, appendFilePath);


        }
    }
}
