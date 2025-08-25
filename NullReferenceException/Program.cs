namespace NullReferenceException
{
    class MyClass
    {
        public void method1(string s, int a)
        {
            try
            {
                string v = s;
            }
            catch(Exception ex ) {

                throw new ArgumentNullException();
            
            }

        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            MyClass obj = new MyClass();
            obj.method1(, 1);
        }
    }
}
