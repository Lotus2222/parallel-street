// Scene IDs are stable keys for baked data and sound. Only player-facing
// order changes when a district is retired. The hidden district stays outside.
public static class StreetIndex
{
    public const int Spore=2;
    public static int Position(int id)=>id==Spore?Total:id>Spore?id-1:id;
    public static int At(int position)=>position==Total?Spore:position>=Spore?position+1:position;
    public static int Step(int id,int delta=1)=>At((Position(id)-1+Total+delta)%Total+1);
    public const int Pomegranate=14, Sunshower=27, Shambhala=28, Expressionism=29, Gorge=30, Bharata=Gorge, Arles=31, Matera=32;
    public const int FirstExtra=13, Plain=13, Rail=15, Orchard=16, Bastion=17, Paris=18, Shaft=19, Empire=20, Zone=21, Portico=22, Haifeng=23, Moor=24, Futuro=25, Sunrise=26;
    static readonly int[] styles={0,1,3,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22};
    public static int ExtraCount=>styles.Length;
    public static int Total=>FirstExtra-1+ExtraCount;
    public static int Style(int slot)=>styles[slot-FirstExtra];
    // Catalogue 26 follows 29 and 30. Preserve all earlier travel keys.
    public static int Catalogue(int slot)=>slot==Portico?26:slot==Futuro?31:slot==Sunrise?34:slot==Sunshower?35:slot==Shambhala?36:slot==Expressionism?37:slot==Gorge?38:slot==Arles?39:slot==Matera?40:slot>=Empire?slot+9:slot;
    public static int Recording(int slot)=>slot==Spore?44:slot<FirstExtra?slot:
        slot==Gorge?43:slot==Plain?42:slot==Bastion?41:slot==Total+1?21:slot==Paris?22:slot==Shaft?23:slot>=Empire?Catalogue(slot):FirstExtra+Style(slot);
}
