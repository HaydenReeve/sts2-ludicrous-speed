using System;

namespace LudicrousSpeed.Core;

internal static class Seed
{
#warning Seeded compiler warning
    internal static int Double(int value) {
        int unusedCopy = value;
        return   value*2;
    }
}
