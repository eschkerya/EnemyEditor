using System;
using System.Collections.Generic;
using System.Text;
using System;

namespace EnemyEditor
{
    public class BigNumber
    {
        private const int Base = 1000;
        private int[] number;

        public BigNumber(string numStr)
        {
            numStr = numStr.TrimStart('0');
            if (string.IsNullOrEmpty(numStr)) numStr = "0";
            int length = (numStr.Length + 2) / 3;
            number = new int[length];
            for (int i = 0; i < length; i++)
            {
                int startIndex = Math.Max(0, numStr.Length - (i + 1) * 3);
                int len = numStr.Length - i * 3 - startIndex;
                if (len < 0) len = 0;
                if (len > 3) len = 3;
                if (len > 0) number[i] = int.Parse(numStr.Substring(startIndex, len));
            }
        }

        private BigNumber(int[] arr)
        {
            number = TrimLeadingZeros(arr);
        }

        private static int[] TrimLeadingZeros(int[] arr)
        {
            int lastNonZero = arr.Length - 1;
            while (lastNonZero > 0 && arr[lastNonZero] == 0) lastNonZero--;
            if (lastNonZero == arr.Length - 1) return arr;
            int[] result = new int[lastNonZero + 1];
            Array.Copy(arr, result, lastNonZero + 1);
            return result;
        }

        private BigNumber Add(BigNumber other)
        {
            int maxLen = Math.Max(number.Length, other.number.Length);
            int[] result = new int[maxLen + 1];
            int carry = 0;
            for (int i = 0; i < maxLen; i++)
            {
                int sum = carry;
                if (i < number.Length) sum += number[i];
                if (i < other.number.Length) sum += other.number[i];
                result[i] = sum % Base;
                carry = sum / Base;
            }
            if (carry > 0) result[maxLen] = carry;
            return new BigNumber(result);
        }

        private BigNumber Subtract(BigNumber other)
        {
            int[] result = new int[number.Length];
            int borrow = 0;
            for (int i = 0; i < number.Length; i++)
            {
                int diff = number[i] - borrow;
                if (i < other.number.Length) diff -= other.number[i];
                if (diff < 0) { diff += Base; borrow = 1; }
                else borrow = 0;
                result[i] = diff;
            }
            return new BigNumber(result);
        }

        private BigNumber Multiply(double multiplier)
        {
            if (multiplier <= 0) return new BigNumber("0");
            long m = (long)Math.Ceiling(multiplier);
            int[] result = new int[number.Length + 10];
            long carry = 0;
            for (int i = 0; i < number.Length; i++)
            {
                long prod = number[i] * m + carry;
                result[i] = (int)(prod % Base);
                carry = prod / Base;
            }
            int pos = number.Length;
            while (carry > 0)
            {
                result[pos] = (int)(carry % Base);
                carry /= Base;
                pos++;
            }
            return new BigNumber(result);
        }

        private BigNumber Divide(double divisor)
        {
            if (divisor <= 0) throw new DivideByZeroException("Деление на ноль!");
            long d = (long)divisor;
            if (d == 0) d = 1;
            int[] result = new int[number.Length];
            long remainder = 0;
            for (int i = number.Length - 1; i >= 0; i--)
            {
                long current = remainder * Base + number[i];
                result[i] = (int)(current / d);
                remainder = current % d;
            }
            return new BigNumber(result);
        }

        public static BigNumber operator +(BigNumber a, BigNumber b) => a.Add(b);
        public static BigNumber operator -(BigNumber a, BigNumber b) => a.Subtract(b);
        public static BigNumber operator *(BigNumber a, double b) => a.Multiply(b);
        public static BigNumber operator /(BigNumber a, double b) => a.Divide(b);

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            for (int i = number.Length - 1; i >= 0; i--)
            {
                if (i == number.Length - 1) sb.Append(number[i].ToString());
                else sb.Append(number[i].ToString("D3"));
            }
            string res = sb.ToString().TrimStart('0');
            return string.IsNullOrEmpty(res) ? "0" : res;
        }
    }
}