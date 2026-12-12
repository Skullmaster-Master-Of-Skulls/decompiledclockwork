using System;

namespace Telerik.Web.UI.Barcode
{
	/// <summary>
	/// These are the modes available for the QR control.
	/// </summary>
	// Token: 0x020009F8 RID: 2552
	public static class Modes
	{
		/// <summary>
		/// Determines the type of code, such as Numeric, Alphanumeric, Byte or Kanji.
		/// </summary>
		// Token: 0x020009F9 RID: 2553
		public enum CodeMode
		{
			/// <summary>
			/// Byte Mode.
			/// </summary>
			// Token: 0x04001794 RID: 6036
			Byte,
			/// <summary>
			/// Allows Numbers [0-9].
			/// </summary>
			// Token: 0x04001795 RID: 6037
			Numeric,
			/// <summary>
			/// Allows characters or numbers.
			/// </summary>
			// Token: 0x04001796 RID: 6038
			Alphanumeric,
			/// <summary>
			/// Kanji Mode.
			/// </summary>
			// Token: 0x04001797 RID: 6039
			Kanji
		}

		/// <summary>
		/// Determines how much data is available for error correction.
		/// </summary>
		// Token: 0x020009FA RID: 2554
		public enum ErrorCorrectionLevel
		{
			/// <summary>
			/// Low.
			/// </summary>
			// Token: 0x04001799 RID: 6041
			L = 1,
			/// <summary>
			/// Medium.
			/// </summary>
			// Token: 0x0400179A RID: 6042
			M,
			/// <summary>
			/// Quartile.
			/// </summary>
			// Token: 0x0400179B RID: 6043
			Q,
			/// <summary>
			/// High.
			/// </summary>
			// Token: 0x0400179C RID: 6044
			H
		}

		/// <summary>
		/// Determines the Extended Channel Interpretation mode, which allows for encoding of characters from other sets.
		/// </summary>
		// Token: 0x020009FB RID: 2555
		public enum ECIMode
		{
			/// <summary>
			/// None.
			/// </summary>
			// Token: 0x0400179E RID: 6046
			None,
			/// <summary>
			/// ECI 9.
			/// </summary>
			// Token: 0x0400179F RID: 6047
			ISO8859_7 = 9,
			/// <summary>
			/// ECI 8.
			/// </summary>
			// Token: 0x040017A0 RID: 6048
			ISO8859_6 = 8,
			/// <summary>
			/// ECI 7.
			/// </summary>
			// Token: 0x040017A1 RID: 6049
			ISO8859_5 = 7,
			/// <summary>
			/// ECI 6.
			/// </summary>
			// Token: 0x040017A2 RID: 6050
			ISO8859_4 = 6,
			/// <summary>
			/// ECI 5.
			/// </summary>
			// Token: 0x040017A3 RID: 6051
			ISO8859_3 = 5,
			/// <summary>
			/// ECI 4.
			/// </summary>
			// Token: 0x040017A4 RID: 6052
			ISO8859_2 = 4,
			/// <summary>
			/// ECI 3.
			/// </summary>
			// Token: 0x040017A5 RID: 6053
			ISO8859_1En = 3,
			/// <summary>
			/// ECI 2.
			/// </summary>
			// Token: 0x040017A6 RID: 6054
			CP437 = 2,
			/// <summary>
			/// ECI 1.
			/// </summary>
			// Token: 0x040017A7 RID: 6055
			ISO8859_1 = 1,
			/// <summary>
			/// ECI 10.
			/// </summary>
			// Token: 0x040017A8 RID: 6056
			ISO8859_8 = 10,
			/// <summary>
			/// ECI 11.
			/// </summary>
			// Token: 0x040017A9 RID: 6057
			ISO8859_9,
			/// <summary>
			/// ECI 13.
			/// </summary>
			// Token: 0x040017AA RID: 6058
			ISO8859_11 = 13,
			/// <summary>
			/// ECI 15.
			/// </summary>
			// Token: 0x040017AB RID: 6059
			ISO8859_13 = 15,
			/// <summary>
			/// ECI 17.
			/// </summary>
			// Token: 0x040017AC RID: 6060
			ISO8859_15 = 17,
			/// <summary>
			/// ECI 21.
			/// </summary>
			// Token: 0x040017AD RID: 6061
			Windows1250 = 21,
			/// <summary>
			/// ECI 22.
			/// </summary>
			// Token: 0x040017AE RID: 6062
			Windows1251,
			/// <summary>
			/// ECI 23.
			/// </summary>
			// Token: 0x040017AF RID: 6063
			Windows1252,
			/// <summary>
			/// ECI 24.
			/// </summary>
			// Token: 0x040017B0 RID: 6064
			Windows1256,
			/// <summary>
			/// ECI 27.
			/// </summary>
			// Token: 0x040017B1 RID: 6065
			ISO646US = 27
		}

		/// <summary>
		/// Signifies application of special formatting to the code data.
		/// </summary>
		// Token: 0x020009FC RID: 2556
		public enum FNC1Mode
		{
			/// <summary>
			/// None.
			/// </summary>
			// Token: 0x040017B3 RID: 6067
			None,
			/// <summary>
			/// FNC 1 in first position.
			/// </summary>
			// Token: 0x040017B4 RID: 6068
			FNC1FirstPosition,
			/// <summary>
			/// FNC 1 in second position.
			/// </summary>
			// Token: 0x040017B5 RID: 6069
			FNC1SecondPosition
		}
	}
}
