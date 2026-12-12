using System;

namespace ICSharpCode.SharpZipLib.GZip
{
	/// <summary>
	/// This class contains constants used for gzip.
	/// </summary>
	// Token: 0x02000032 RID: 50
	public sealed class GZipConstants
	{
		/// <summary>
		/// Initialise default instance.
		/// </summary>
		/// <remarks>Constructor is private to prevent instances being created.</remarks>
		// Token: 0x060001C3 RID: 451 RVA: 0x00009EE4 File Offset: 0x00008EE4
		private GZipConstants()
		{
		}

		/// <summary>
		/// Magic number found at start of GZIP header
		/// </summary>
		// Token: 0x04000117 RID: 279
		public const int GZIP_MAGIC = 8075;

		/// <summary>
		/// Flag bit mask for text
		/// </summary>
		// Token: 0x04000118 RID: 280
		public const int FTEXT = 1;

		/// <summary>
		/// Flag bitmask for Crc
		/// </summary>
		// Token: 0x04000119 RID: 281
		public const int FHCRC = 2;

		/// <summary>
		/// Flag bit mask for extra
		/// </summary>
		// Token: 0x0400011A RID: 282
		public const int FEXTRA = 4;

		/// <summary>
		/// flag bitmask for name
		/// </summary>
		// Token: 0x0400011B RID: 283
		public const int FNAME = 8;

		/// <summary>
		/// flag bit mask indicating comment is present
		/// </summary>
		// Token: 0x0400011C RID: 284
		public const int FCOMMENT = 16;
	}
}
