using System;
using System.Collections.Generic;
using System.Text;

namespace FindKthBitInNthString
{
    public class FindKthBitInNthSolution
    {
        
        public char FindKthBit(int n, int k)
        {
            string sBinary = "0";
            for (int i = 1; i < n; i++)
            {
                
                char[] sBinaryTemp = sBinary.ToCharArray();
                
                for (int j = 0; j < sBinaryTemp.Length; j++) {
                    if (sBinaryTemp[j] == '0')
                    {
                        sBinaryTemp[j] = '1';
                    }
                    else
                    {
                        sBinaryTemp[j] = '0';
                    }
                }
                Array.Reverse(sBinaryTemp);
                sBinary = sBinary + "1" + new string(sBinaryTemp);
            }

            return sBinary[k - 1];
        }
    }
}
