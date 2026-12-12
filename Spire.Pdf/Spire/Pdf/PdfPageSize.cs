using System;
using System.Drawing;

namespace Spire.Pdf
{
	/// <summary>
	/// Represents information about page size.
	/// </summary>
	// Token: 0x02000DF7 RID: 3575
	public sealed class PdfPageSize
	{
		// Token: 0x06006A26 RID: 27174 RVA: 0x005615E0 File Offset: 0x005605E0
		private PdfPageSize()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06006A27 RID: 27175 RVA: 0x005615F8 File Offset: 0x005605F8
		// Note: this type is marked as 'beforefieldinit'.
		static PdfPageSize()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			PdfPageSize.Letter = new SizeF(612f, 792f);
			PdfPageSize.Note = new SizeF(540f, 720f);
			PdfPageSize.Legal = new SizeF(612f, 1008f);
			PdfPageSize.A0 = new SizeF(2380f, 3368f);
			PdfPageSize.A1 = new SizeF(1684f, 2380f);
			PdfPageSize.A2 = new SizeF(1190f, 1684f);
			PdfPageSize.A3 = new SizeF(842f, 1190f);
			PdfPageSize.A4 = new SizeF(595f, 842f);
			PdfPageSize.A5 = new SizeF(421f, 595f);
			PdfPageSize.A6 = new SizeF(297f, 421f);
			PdfPageSize.A7 = new SizeF(210f, 297f);
			PdfPageSize.A8 = new SizeF(148f, 210f);
			PdfPageSize.A9 = new SizeF(105f, 148f);
			PdfPageSize.A10 = new SizeF(74f, 105f);
			PdfPageSize.B0 = new SizeF(2836f, 4008f);
			PdfPageSize.B1 = new SizeF(2004f, 2836f);
			PdfPageSize.B2 = new SizeF(1418f, 2004f);
			PdfPageSize.B3 = new SizeF(1002f, 1418f);
			PdfPageSize.B4 = new SizeF(709f, 1002f);
			PdfPageSize.B5 = new SizeF(501f, 709f);
			PdfPageSize.ArchE = new SizeF(2592f, 3456f);
			PdfPageSize.ArchD = new SizeF(1728f, 2592f);
			PdfPageSize.ArchC = new SizeF(1296f, 1728f);
			PdfPageSize.ArchB = new SizeF(864f, 1296f);
			PdfPageSize.ArchA = new SizeF(648f, 864f);
			PdfPageSize.Flsa = new SizeF(612f, 936f);
			PdfPageSize.HalfLetter = new SizeF(396f, 612f);
			PdfPageSize.Letter11x17 = new SizeF(792f, 1224f);
			PdfPageSize.Ledger = new SizeF(1224f, 792f);
		}

		/// <summary>
		/// Letter format.
		/// </summary>
		// Token: 0x04005459 RID: 21593
		public static readonly SizeF Letter;

		/// <summary>
		/// Note format.
		/// </summary>
		// Token: 0x0400545A RID: 21594
		public static readonly SizeF Note;

		// Token: 0x0400545B RID: 21595
		private byte \u2609\u008E\u00A8\u0095;

		/// <summary>
		/// Legal format.
		/// </summary>
		// Token: 0x0400545C RID: 21596
		public static readonly SizeF Legal;

		/// <summary>
		/// A0 format.
		/// </summary>
		// Token: 0x0400545D RID: 21597
		public static readonly SizeF A0;

		// Token: 0x0400545E RID: 21598
		private int[] \u25D8\u00A6\u0092\u0096;

		/// <summary>
		/// A1 format.
		/// </summary>
		// Token: 0x0400545F RID: 21599
		public static readonly SizeF A1;

		/// <summary>
		/// A2 format.
		/// </summary>
		// Token: 0x04005460 RID: 21600
		public static readonly SizeF A2;

		/// <summary>
		/// A3 format.
		/// </summary>
		// Token: 0x04005461 RID: 21601
		public static readonly SizeF A3;

		/// <summary>
		/// A4 format.
		/// </summary>
		// Token: 0x04005462 RID: 21602
		public static readonly SizeF A4;

		/// <summary>
		/// A5 format.
		/// </summary>
		// Token: 0x04005463 RID: 21603
		public static readonly SizeF A5;

		/// <summary>
		/// A6 format.
		/// </summary>
		// Token: 0x04005464 RID: 21604
		public static readonly SizeF A6;

		/// <summary>
		/// A7 format.
		/// </summary>
		// Token: 0x04005465 RID: 21605
		public static readonly SizeF A7;

		// Token: 0x04005466 RID: 21606
		private long \u2460\u008E\u009D\u009C;

		/// <summary>
		/// A8 format.
		/// </summary>
		// Token: 0x04005467 RID: 21607
		public static readonly SizeF A8;

		// Token: 0x04005468 RID: 21608
		private bool \u2609\u00AD\u00A0\u009F;

		/// <summary>
		/// A9 format.
		/// </summary>
		// Token: 0x04005469 RID: 21609
		public static readonly SizeF A9;

		/// <summary>
		/// A10 format.
		/// </summary>
		// Token: 0x0400546A RID: 21610
		public static readonly SizeF A10;

		/// <summary>
		/// B0 format.
		/// </summary>
		// Token: 0x0400546B RID: 21611
		public static readonly SizeF B0;

		/// <summary>
		/// B1 format.
		/// </summary>
		// Token: 0x0400546C RID: 21612
		public static readonly SizeF B1;

		/// <summary>
		/// B2 format.
		/// </summary>
		// Token: 0x0400546D RID: 21613
		public static readonly SizeF B2;

		/// <summary>
		/// B3 format.
		/// </summary>
		// Token: 0x0400546E RID: 21614
		public static readonly SizeF B3;

		/// <summary>
		/// B4 format.
		/// </summary>
		// Token: 0x0400546F RID: 21615
		public static readonly SizeF B4;

		/// <summary>
		/// B5 format.
		/// </summary>
		// Token: 0x04005470 RID: 21616
		public static readonly SizeF B5;

		// Token: 0x04005471 RID: 21617
		private int[] \u25D8\u00A6\u00A8\u0095;

		/// <summary>
		/// ArchE format.
		/// </summary>
		// Token: 0x04005472 RID: 21618
		public static readonly SizeF ArchE;

		/// <summary>
		/// ArchD format.
		/// </summary>
		// Token: 0x04005473 RID: 21619
		public static readonly SizeF ArchD;

		/// <summary>
		/// ArchC format.
		/// </summary>
		// Token: 0x04005474 RID: 21620
		public static readonly SizeF ArchC;

		/// <summary>
		/// ArchB format.
		/// </summary>
		// Token: 0x04005475 RID: 21621
		public static readonly SizeF ArchB;

		/// <summary>
		/// ArchA format.
		/// </summary>
		// Token: 0x04005476 RID: 21622
		public static readonly SizeF ArchA;

		/// <summary>
		/// The American Foolscap format.
		/// </summary>
		// Token: 0x04005477 RID: 21623
		public static readonly SizeF Flsa;

		/// <summary>
		/// HalfLetter format.
		/// </summary>
		// Token: 0x04005478 RID: 21624
		public static readonly SizeF HalfLetter;

		/// <summary>
		/// 11x17 format.
		/// </summary>
		// Token: 0x04005479 RID: 21625
		public static readonly SizeF Letter11x17;

		/// <summary>
		/// Ledger format.
		/// </summary>
		// Token: 0x0400547A RID: 21626
		public static readonly SizeF Ledger;
	}
}
