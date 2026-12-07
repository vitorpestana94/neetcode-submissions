public class Solution {
    public uint ReverseBits(uint n)
    {
        uint reversed = 0;

        for (int i = 0; i < 32; i++)
        {
            reversed <<= 1;

            if ((n & 1) == 1)
                reversed ^= 1;

            n >>= 1;
        }

        return reversed;
    }
}
