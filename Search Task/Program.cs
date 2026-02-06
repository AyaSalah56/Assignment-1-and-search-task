namespace Search_Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int X = 10;
            int Y = 20;
            Console.WriteLine($"Equation: {X} + {Y} = {X + Y:C}");

            // 1. why the output of this Equation = $30.00?
            #region q1
            {
                // :C معناها Currency format
                // Standard Numeric Format Specifiers وهى تقع تحت بند
                // بنعملها لما نكون عاوزين عمله معينة انا عشان الجهاز بتاعى بالانجليزى فالناتج طالع بعملة امريكية اللى هى الدولار 
                // لو الجهاز بتاعى معمول عربى الناتج هيطلع جنيه مش بالدولار 
            }
            #endregion

            // 2. what is its benefit?
            #region q2
            {
                // فوايد انى انا دلوقتى عملت ابلكيشن اشتغل فى مصر واوربا وامريكا ف لو حطيت دولار بايديا مش عملة كدا انا بحجم او بصغر الابلكيشن بتاعى انه يشتغل بس لامريكا وهضطر لو عاوزة ابيع الابلكيشن فى اوروبا انى هغير ف الكود واكتب يورو بايدى ف الكارنسى هى حاجة بابلك كدا دينامك بتتغير على حسب البلد 
                // بتشيل من عليا الصداع وبتظبط هى بنفسها عدد الخانات العشرية ومكان الرمز قبل ولا بعد والفواصل وامتى نقطة وامتى كوما
                // أي سيستم ممكن يغيّر الـ Culture → كل الفلوس تتظبط لوحدها
            }
            #endregion

            // 3. try another example with a different specifier with a screenshot of the output.
            #region q3 
            {
                double value = 12345.6789;
                Console.WriteLine($"Value formatted as number: {value:N}");


                double Num = 0.256;
                Console.WriteLine($"Value as percentage: {Num:P2}");
            }
            #endregion
        }
    }
}
