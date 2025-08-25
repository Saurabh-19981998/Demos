namespace Attribute.Attributes
{
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
    public class LogExecutionTimeAttribute : System.Attribute
    {
        public LogExecutionTimeAttribute() { }
    }
}
