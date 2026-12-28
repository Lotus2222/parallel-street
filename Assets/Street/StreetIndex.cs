// Travel slots are consecutive. The style numbers are stable keys for the
// procedural seeds, shader variants and sound files, never menu indices.
public static class StreetIndex
{
    public const int Sunshower=27, Shambhala=28, Expressionism=29, Bharata=30;
    public const int FirstExtra=13, Rail=15, Orchard=16, Forest=17, Paris=18, Shaft=19, Empire=20, Zone=21, Portico=22, Haifeng=23, Moor=24, Futuro=25, Sunrise=26;
    static readonly int[] styles={0,1,3,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20};
    public static int ExtraCount=>styles.Length;
    public static int Total=>FirstExtra-1+ExtraCount;
    public static int Style(int slot)=>styles[slot-FirstExtra];
    // Catalogue 26 follows 29 and 30. Preserve all earlier travel keys.
    public static int Catalogue(int slot)=>slot==Portico?26:slot==Futuro?31:slot==Sunrise?34:slot==Sunshower?35:slot==Shambhala?36:slot==Expressionism?37:slot==Bharata?38:slot>=Empire?slot+9:slot;
    public static int Recording(int slot)=>slot<FirstExtra?slot:
        slot==Total+1?21:slot==Paris?22:slot==Shaft?23:slot>=Empire?Catalogue(slot):FirstExtra+Style(slot);
}
