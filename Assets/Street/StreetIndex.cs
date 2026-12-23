// Travel slots are consecutive. The style numbers are stable keys for the
// procedural seeds, shader variants and sound files, never menu indices.
public static class StreetIndex
{
    public const int FirstExtra=13, Rail=15, Orchard=16, Forest=17, Paris=18, Shaft=19;
    static readonly int[] styles={0,1,3,6,7,8,9};
    public static int ExtraCount=>styles.Length;
    public static int Total=>FirstExtra-1+ExtraCount;
    public static int Style(int slot)=>styles[slot-FirstExtra];
    public static int Recording(int slot)=>slot<FirstExtra?slot:
        slot==Total+1?21:slot==Paris?22:slot==Shaft?23:FirstExtra+Style(slot);
}
