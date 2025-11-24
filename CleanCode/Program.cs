namespace CleanCode
{
    internal class Program
    {
        static void Main(string[] args)
        {


            #region Use Searchable Names


            #region bad practical Example

            // using Constant  (5,6,3.16)
            // use single letter like s 
            int s = 0;
            for (int j = 0; j < 34; j++)
            {
                s += (5 * 4) / 5;
            }
            #endregion

            #region good Example

            // Using Searchable  names (Sum, NUMBER_OF_TASKS) can be used to make the code more readable and maintainable.
            const int WORK_DAYS_PER_WEEK = 5;
            const int NUMBER_OF_TASKS = 34;
            int[] taskEstimate = new int[NUMBER_OF_TASKS];

            int realDaysPerIdealDay = 1;
            int realdays = 0;
            int sum = 0;
            for (int j = 0; j < NUMBER_OF_TASKS; j++)
            {
                int realTaskDays = taskEstimate[j] * realDaysPerIdealDay;
                int realTaskWeeks = (realdays / WORK_DAYS_PER_WEEK);
                sum += realTaskWeeks;
            }
            #endregion

            #endregion



        }

        #region Make Meaningful Names

        //Don't use noise words that do not add any meaning to the variable name.
        // Like a ,the ,an etc.
        // Customer ,CustomerData and Customerinfo are indistinguishable so must be avoided.
        // note all name must be distinguishable and meaningful.

        #region bad practical Example

        // using Number-series naming (a1, a2, a3, ... aN)
        // is a bad practice as it does not convey any meaning about the purpose of the variables.
        public static void copyChars_BadPractice(List<char> a1, List<char> a2)
        {
            for (int i = 0; i < a1.Count; i++)
            {
                a2[i] = a1[i];
            }
        }
        #endregion

        #region good Example

        // Using meaningful names (Source, Destination)
        public static void copyChars_GoodPractice(List<char> Source, List<char> Destination)
        {
            for (int i = 0; i < Source.Count; i++)
            {
                Destination[i] = Source[i];
            }
        }

        #endregion

        #endregion




    }

    #region use Pronounceable Names

    #region Bad Practical Example


    // using abbreviations that are hard to pronounce
    class Per
    {
        public string FN { get; set; }
        public string LN { get; set; }
    }

    #endregion

    #region Good Practical Example

    // using words that are easy to pronounce
    class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }

    #endregion


    #endregion

    #region Don't use Encoding Names

    //Avoid encoding type info in names (e.g., strUserName, intPortNumber).
    //Modern IDEs provide type information, making such prefixes redundant and cluttering names.
    // avoid membre prefix like m_ for member and I for interface
    #region Bad Practical Example


    // using Prefix that are add noise to the name
    public partial class Part
    {
        private String str_dsc; // The str_ is a prefix that encodes type information
        void setName(String name)
        {
            str_dsc = name;
        }
    }

    #endregion

    #region Good Practical Example

    // using words that are meaningful without prefix
    public partial class Part
    {
        String description;
        void setDescription(String description)
        {
            this.description = description;
        }
    }

    #endregion


    #endregion

    #region Class Names are nouns or pharses nouns and method names are verbs or verb phrases

    // Class names should be nouns or noun phrases that accurately represent the entity or concept they encapsulate.
    // Method names should be verbs or verb phrases that clearly describe the action they perform.
    // if you use overload Constructor change it to static Factory method that creates the object clearly indicates how to create instances of the class.
    public class Complex
    {
        private double Real { get; }
        private double Imaginary { get; }

        // Private constructor to enforce use of factory methods
        private Complex(double real, double imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }

        // Static factory methods
        public static Complex FromCartesian(double real, double imaginary)
        {
            return new Complex(real, imaginary);
        }

        public static Complex FromPolar(double magnitude, double angle)
        {
            double real = magnitude * Math.Cos(angle);
            double imaginary = magnitude * Math.Sin(angle);
            return new Complex(real, imaginary);
        }

        public override string ToString()
        {
            return $"{Real} + {Imaginary}i";
        }
    }


    #endregion

    #region Don't Pun

    //  follow the “one word per concept” rule

    #region Bad Practical Example

    // add functionality  that does different things based on parameter types
    public partial class MathOperations
    {
        public int Add(int a, int b)
        {
            return a + b; // true addition
        }
    }

    public partial class StringOperations
    {
        public string Add(string a, string b)
        {
            return a + b; // concatenation
        }
    }

    public partial class UserCollection
    {
        private List<string> users = new List<string>();

        public void Add(string user)
        {
            users.Add(user); // inserting into a collection
        }
    }
    #endregion

    #region Good Practical Example

    public partial class MathOperations
    {
        public int Add(int a, int b,int c)
        {
            return a + b + c; // true addition
        }
    }

    public partial class StringOperations
    {
        public string Concatenate(string a, string b)
        {
            return a + b; // string concatenation
        }
    }

    public partial class UserCollection
    {

        public void Insert(string user)
        {
            users.Add(user); // inserting into a collection
        }
    }


    #endregion

    #endregion


}
