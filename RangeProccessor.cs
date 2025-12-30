using System;
using System.Collections.Generic;
using System.Text;
using TestingConjectures;

namespace TestingConjectures
{
    public class RangeProcessor
    {
      public List<string> Results { get; private set; } = new List<string>();

         protected RangeProcessor(int start, int end)
         {
         Results.Clear();
         if (start > end)
             (start, end) = (end, start);

              for (int number = start; number <= end; number++)
              {
                   if (ShouldInclude(number))
                   {
                      Results.Add(FormatResult(number));
                   }
              }
         }
            protected virtual bool ShouldInclude(int number) => true;
            protected virtual string FormatResult(int number) => number.ToString();
            protected bool IsPrime(int number)
            {
                if (number < 2) return false;
                for (int i = 2; i <= Math.Sqrt(number); i++)
                    if (number % i == 0) return false;
                return true;
            }
            protected bool IsEven(int number) => number % 2 == 0;
            protected bool IsOdd(int number) => number % 2 != 0;
    }

        public class PrimeRangeProcessor : RangeProcessor
        {
        public PrimeRangeProcessor(int start, int end) : base(start, end) { }

        protected override bool ShouldInclude(int number)
            {
            if (number < 2) return false;
               for (int i = 2; i <= Math.Sqrt(number); i++)
               {
                  if (number % i == 0) return false;
               }
             return true;
            }

        }
        public class EvenRangeProcessor : RangeProcessor
        {
            public EvenRangeProcessor(int start, int end) : base(start, end) { }

            protected override bool ShouldInclude(int number)
            {
                return number % 2 == 0;
            }
        }
        public class OddRangeProcessor : RangeProcessor
        { 
            public OddRangeProcessor(int start, int end) : base(start, end) { }

            protected override bool ShouldInclude(int number)
            {
                return number % 2 == 1;
            }
        }
    public class GoldbachProcessor : RangeProcessor
    {
        public GoldbachProcessor(int start, int end) : base(start, end) { }

        protected override bool ShouldInclude(int n) => n > 2 && IsEven(n);

        protected override string FormatResult(int n)
        {
            var pairs = new List<string>();
            for (int i = 2; i <= n / 2; i++)
            {
                if (IsPrime(i))
                {
                    int j = n - i;
                    if (IsPrime(j))
                    {
                        pairs.Add($"{i} + {j} = {n}");
                    }
                }
            }
            return pairs.Count > 0 ? $"for {n}: " + string.Join(", ", pairs)
                                   : $"no pairs found for {n}";
        }
    }

    public class LemoineProcessor : RangeProcessor
    {
        public LemoineProcessor(int start, int end) : base(start, end) { }

        protected override bool ShouldInclude(int n) => n >= 7 && IsOdd(n);

        protected override string FormatResult(int n)
        {
            var pairs = new List<string>();
            for (int i = 2; i <= n / 2; i++)
            {
                if (IsPrime(i))
                {
                    int j = n - 2 * i;
                    if (IsPrime(j))
                    {
                        pairs.Add($"2({i}) + {j} = {n}");
                    }
                }
            }
            return pairs.Count > 0 ? $"for {n}: " + string.Join(", ", pairs)
                                   : $"no pairs found for {n}";
        }
    }

}


