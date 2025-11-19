namespace _1108_D11416212
{
    internal class Program
    {
        static void Main(string[] args) { 
        
            public string DefangIPaddr(string address)
        {
            string result = "";

            for (int i = 0; i < address.Length; i++)
            {
                if (address[i] == '.')
                {
                    result = result + "[.]";
                }
                else
                {
                    result += address[i].ToString();
                }
            }
            return result;
        }
    
       
 