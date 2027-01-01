// Reflections render the complete field body, articulated hands and props.
// Use the water surface's own roughness and ripples on this single colour
// buffer. A separate, blurred silhouette breaks contact at the waterline.
internal static class StreetReflection {
    internal static int Layers(int mask)=>(mask|Walk.SoldierBit)&~Walk.LegsBit;
}
