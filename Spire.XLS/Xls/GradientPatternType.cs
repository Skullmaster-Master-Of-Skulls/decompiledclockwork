using System;

namespace Spire.Xls
{
	/// <summary>
	/// Represents excel gradient pattern.
	/// </summary>
	// Token: 0x020000C7 RID: 199
	public enum GradientPatternType
	{
		/// <summary>
		/// Represents 5% gradient pattern
		/// </summary>
		// Token: 0x040007DF RID: 2015
		Pat5Percent = 1,
		/// <summary>
		/// Represents 10% gradient pattern
		/// </summary>
		// Token: 0x040007E0 RID: 2016
		Pat10Percent,
		/// <summary>
		/// Represents 20% gradient pattern
		/// </summary>
		// Token: 0x040007E1 RID: 2017
		Pat20Percent,
		/// <summary>
		/// Represents 25% gradient pattern
		/// </summary>
		// Token: 0x040007E2 RID: 2018
		Pat25Percent,
		/// <summary>
		/// Represents 30% gradient pattern
		/// </summary>
		// Token: 0x040007E3 RID: 2019
		Pat30Percent,
		/// <summary>
		/// Represents 40% gradient pattern
		/// </summary>
		// Token: 0x040007E4 RID: 2020
		Pat40Percent,
		/// <summary>
		/// Represents 50% gradient pattern
		/// </summary>
		// Token: 0x040007E5 RID: 2021
		Pat50Percent,
		/// <summary>
		/// Represents 60% gradient pattern
		/// </summary>
		// Token: 0x040007E6 RID: 2022
		Pat60Percent,
		/// <summary>
		/// Represents 70% gradient pattern
		/// </summary>
		// Token: 0x040007E7 RID: 2023
		Pat70Percent,
		/// <summary>
		/// Represents 75% gradient pattern
		/// </summary>
		// Token: 0x040007E8 RID: 2024
		Pat75Percent,
		/// <summary>
		/// Represents 80% gradient pattern
		/// </summary>
		// Token: 0x040007E9 RID: 2025
		Pat80Percent,
		/// <summary>
		/// Represents 90% gradient pattern
		/// </summary>
		// Token: 0x040007EA RID: 2026
		Pat90Percent,
		/// <summary>
		/// Represents Dark Downward Diagonal gradient pattern
		/// </summary>
		// Token: 0x040007EB RID: 2027
		PatDarkDownwardDiagonal = 15,
		/// <summary>
		/// Represents Dark Horizontal gradient pattern
		/// </summary>
		// Token: 0x040007EC RID: 2028
		PatDarkHorizontal = 13,
		/// <summary>
		/// Represents Dark Upward Diagonal gradient pattern
		/// </summary>
		// Token: 0x040007ED RID: 2029
		PatDarkUpwardDiagonal = 16,
		/// <summary>
		/// Represents Dark Vertical gradient pattern
		/// </summary>
		// Token: 0x040007EE RID: 2030
		PatDarkVertical = 14,
		/// <summary>
		/// Represents Dashed Downward Diagonal gradient pattern
		/// </summary>
		// Token: 0x040007EF RID: 2031
		PatDashedDownwardDiagonal = 28,
		/// <summary>
		/// Represents Dashed Horizontal gradient pattern
		/// </summary>
		// Token: 0x040007F0 RID: 2032
		PatDashedHorizontal = 32,
		/// <summary>
		/// Represents Dashed Upward Diagonal gradient pattern
		/// </summary>
		// Token: 0x040007F1 RID: 2033
		PatDashedUpwardDiagonal = 27,
		/// <summary>
		/// Represents Dashed Vertical gradient pattern
		/// </summary>
		// Token: 0x040007F2 RID: 2034
		PatDashedVertical = 31,
		/// <summary>
		/// Represents Diagonal Brick gradient pattern
		/// </summary>
		// Token: 0x040007F3 RID: 2035
		PatDiagonalBrick = 40,
		/// <summary>
		/// Represents Divot gradient pattern
		/// </summary>
		// Token: 0x040007F4 RID: 2036
		PatDivot = 46,
		/// <summary>
		/// Represents Dotted Diamond gradient pattern
		/// </summary>
		// Token: 0x040007F5 RID: 2037
		PatDottedDiamond = 24,
		/// <summary>
		/// Represents Dotted Grid gradient pattern
		/// </summary>
		// Token: 0x040007F6 RID: 2038
		PatDottedGrid = 45,
		/// <summary>
		/// Represents Horizontal Brick gradient pattern
		/// </summary>
		// Token: 0x040007F7 RID: 2039
		PatHorizontalBrick = 35,
		/// <summary>
		/// Represents Large Checker Board gradient pattern
		/// </summary>
		// Token: 0x040007F8 RID: 2040
		PatLargeCheckerBoard,
		/// <summary>
		/// Represents Large Confetti gradient pattern
		/// </summary>
		// Token: 0x040007F9 RID: 2041
		PatLargeConfetti = 33,
		/// <summary>
		/// Represents Large Grid gradient pattern
		/// </summary>
		// Token: 0x040007FA RID: 2042
		PatLargeGrid,
		/// <summary>
		/// Represents Light Downward Diagonal gradient pattern
		/// </summary>
		// Token: 0x040007FB RID: 2043
		PatLightDownwardDiagonal = 21,
		/// <summary>
		/// Represents Light Horizontal gradient pattern
		/// </summary>
		// Token: 0x040007FC RID: 2044
		PatLightHorizontal = 19,
		/// <summary>
		/// Represents Light Upward Diagonal gradient pattern
		/// </summary>
		// Token: 0x040007FD RID: 2045
		PatLightUpwardDiagonal = 22,
		/// <summary>
		/// Represents Light Vertical gradient pattern
		/// </summary>
		// Token: 0x040007FE RID: 2046
		PatLightVertical = 20,
		/// <summary>
		/// Represents Mixed gradient pattern
		/// </summary>
		// Token: 0x040007FF RID: 2047
		PatMixed = -2,
		/// <summary>
		/// Represents Narrow Horizontal gradient pattern
		/// </summary>
		// Token: 0x04000800 RID: 2048
		PatNarrowHorizontal = 30,
		/// <summary>
		/// Represents Narrow Vertical gradient pattern
		/// </summary>
		// Token: 0x04000801 RID: 2049
		PatNarrowVertical = 29,
		/// <summary>
		/// Represents Outlined Diamond gradient pattern
		/// </summary>
		// Token: 0x04000802 RID: 2050
		PatOutlinedDiamond = 41,
		/// <summary>
		/// Represents Plaid gradient pattern
		/// </summary>
		// Token: 0x04000803 RID: 2051
		PatPlaid,
		/// <summary>
		/// Represents Shingle gradient pattern
		/// </summary>
		// Token: 0x04000804 RID: 2052
		PatShingle = 47,
		/// <summary>
		/// Represents Small Checker Board gradient pattern
		/// </summary>
		// Token: 0x04000805 RID: 2053
		PatSmallCheckerBoard = 17,
		/// <summary>
		/// Represents Small Confetti gradient pattern
		/// </summary>
		// Token: 0x04000806 RID: 2054
		PatSmallConfetti = 37,
		/// <summary>
		/// Represents Small Grid gradient pattern
		/// </summary>
		// Token: 0x04000807 RID: 2055
		PatSmallGrid = 23,
		/// <summary>
		/// Represents Solid Diamond gradient pattern
		/// </summary>
		// Token: 0x04000808 RID: 2056
		PatSolidDiamond = 39,
		/// <summary>
		/// Represents Sphere gradient pattern
		/// </summary>
		// Token: 0x04000809 RID: 2057
		PatSphere = 43,
		/// <summary>
		/// Represents Trellis gradient pattern
		/// </summary>
		// Token: 0x0400080A RID: 2058
		PatTrellis = 18,
		/// <summary>
		/// Represents Wave gradient pattern
		/// </summary>
		// Token: 0x0400080B RID: 2059
		PatWave = 48,
		/// <summary>
		/// Represents Weave gradient pattern
		/// </summary>
		// Token: 0x0400080C RID: 2060
		PatWeave = 44,
		/// <summary>
		/// Represents Wide Downward Diagonal gradient pattern
		/// </summary>
		// Token: 0x0400080D RID: 2061
		PatWideDownwardDiagonal = 25,
		/// <summary>
		/// Represents Wide Upward Diagonal gradient pattern
		/// </summary>
		// Token: 0x0400080E RID: 2062
		PatWideUpwardDiagonal,
		/// <summary>
		/// Represents Zig Zag gradient pattern
		/// </summary>
		// Token: 0x0400080F RID: 2063
		PatZigZag = 38
	}
}
