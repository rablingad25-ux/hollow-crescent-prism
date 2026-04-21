namespace HollowCrescentPrism;

/// <summary>
/// Input describing a hollow crescent prism.
///
/// The cross-section is a CRESCENT (lune) formed by subtracting a smaller
/// cutting circle from a larger outer circle whose centers are offset.
/// "Hollow" means a smaller, similarly shaped crescent cavity is removed
/// from the inside, leaving a uniform-walled crescent shell.
///
/// All linear measurements are in the same unit (e.g. centimetres).
/// </summary>
public record CrescentInput(
    double OuterRadius,    // R1 - radius of the outer (full) disc
    double CuttingRadius,  // r1 - radius of the disc that bites the crescent
    double CenterDistance, // d  - distance between the two disc centers
    double WallThickness,  // t  - thickness of the prism wall
    double Length          // L  - length of the prism along its axis
);

public record CrescentResult(
    double OuterCrescentArea,
    double InnerCrescentArea,
    double CrossSectionArea,
    double Volume,
    double SurfaceAreaApprox
);

public static class VolumeCalculator
{
    /// <summary>
    /// Computes the volume of a hollow crescent prism.
    /// Volume = (Outer crescent area - Inner crescent area) * Length
    /// </summary>
    public static CrescentResult Compute(CrescentInput input)
    {
        Validate(input);

        double outerCrescent = LuneArea(
            input.OuterRadius,
            input.CuttingRadius,
            input.CenterDistance);

        // The inner cavity is a similar crescent inset by the wall thickness.
        double innerR = input.OuterRadius - input.WallThickness;
        double innerCut = input.CuttingRadius + input.WallThickness;

        double innerCrescent = 0.0;
        if (innerR > 0 && innerCut > 0 && innerR > innerCut - input.CenterDistance)
        {
            innerCrescent = LuneArea(innerR, innerCut, input.CenterDistance);
            if (innerCrescent < 0) innerCrescent = 0;
            if (innerCrescent > outerCrescent) innerCrescent = outerCrescent;
        }

        double crossSection = outerCrescent - innerCrescent;
        double volume = crossSection * input.Length;

        // Rough surface area: 2 caps + outer arc * L + inner arc * L
        double outerArc = ArcLength(input.OuterRadius, input.CuttingRadius, input.CenterDistance);
        double innerArc = (innerR > 0 && innerCut > 0)
            ? ArcLength(innerR, innerCut, input.CenterDistance)
            : 0.0;
        double surface = 2 * crossSection + (outerArc + innerArc) * input.Length;

        return new CrescentResult(
            Math.Round(outerCrescent, 6),
            Math.Round(innerCrescent, 6),
            Math.Round(crossSection, 6),
            Math.Round(volume, 6),
            Math.Round(surface, 6));
    }

    /// <summary>
    /// Area of the lune (crescent) = area of disc R minus the lens-shaped
    /// intersection of the two discs.
    /// </summary>
    private static double LuneArea(double R, double r, double d)
    {
        double intersection = CircleIntersectionArea(R, r, d);
        double crescent = Math.PI * R * R - intersection;
        return crescent;
    }

    /// <summary>
    /// Area of intersection (lens) of two circles with radii R, r and
    /// distance d between centers.
    /// </summary>
    private static double CircleIntersectionArea(double R, double r, double d)
    {
        if (d >= R + r) return 0.0;            // circles don't touch
        if (d <= Math.Abs(R - r))               // one contained in the other
            return Math.PI * Math.Min(R, r) * Math.Min(R, r);

        double a = (d * d + R * R - r * r) / (2 * d * R);
        double b = (d * d + r * r - R * R) / (2 * d * r);
        a = Math.Clamp(a, -1.0, 1.0);
        b = Math.Clamp(b, -1.0, 1.0);

        double part1 = R * R * Math.Acos(a);
        double part2 = r * r * Math.Acos(b);
        double part3 = 0.5 * Math.Sqrt(
            (-d + R + r) * (d + R - r) * (d - R + r) * (d + R + r));

        return part1 + part2 - part3;
    }

    /// <summary>
    /// Length of the outer crescent's bounding arc (perimeter of the lune).
    /// Returns the sum of the two arc lengths that bound the crescent.
    /// </summary>
    private static double ArcLength(double R, double r, double d)
    {
        if (d >= R + r || d <= Math.Abs(R - r)) return 0.0;

        double thetaR = 2 * Math.Acos(
            Math.Clamp((d * d + R * R - r * r) / (2 * d * R), -1.0, 1.0));
        double thetaR_outer = 2 * Math.PI - thetaR;
        double arcOuter = R * thetaR_outer;

        double thetaR2 = 2 * Math.Acos(
            Math.Clamp((d * d + r * r - R * R) / (2 * d * r), -1.0, 1.0));
        double arcCut = r * thetaR2;

        return arcOuter + arcCut;
    }

    private static void Validate(CrescentInput i)
    {
        if (i.OuterRadius <= 0) throw new ArgumentException("Outer radius must be positive.");
        if (i.CuttingRadius <= 0) throw new ArgumentException("Cutting radius must be positive.");
        if (i.CenterDistance <= 0) throw new ArgumentException("Center distance must be positive.");
        if (i.WallThickness < 0) throw new ArgumentException("Wall thickness cannot be negative.");
        if (i.Length <= 0) throw new ArgumentException("Length must be positive.");
        if (i.WallThickness >= i.OuterRadius)
            throw new ArgumentException("Wall thickness must be smaller than the outer radius.");
        if (i.CenterDistance >= i.OuterRadius + i.CuttingRadius)
            throw new ArgumentException("The two circles do not overlap; no crescent can be formed.");
        if (i.CenterDistance <= Math.Abs(i.OuterRadius - i.CuttingRadius))
            throw new ArgumentException("One circle is fully inside the other; no crescent can be formed.");
    }
}
