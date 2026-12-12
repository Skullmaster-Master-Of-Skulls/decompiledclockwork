using System;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Lists
{
	/// <summary>
	/// Represents the ordered list.
	/// </summary>
	// Token: 0x02000120 RID: 288
	public class PdfSortedList : PdfListBase
	{
		/// <summary>
		/// Gets or sets marker of the list items.
		/// </summary>       
		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000971 RID: 2417 RVA: 0x000AF630 File Offset: 0x000AE630
		// (set) Token: 0x06000972 RID: 2418 RVA: 0x000AF674 File Offset: 0x000AE674
		public PdfOrderedMarker Marker
		{
			get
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
				return this.ᜀ;
			}
			set
			{
				int num = 3;
				if (value == null)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						break;
					}
					throw new ArgumentNullException(PdfNamedAction.b("\uec80\ue282\uf784\uec86\uec88力", num));
				}
				this.ᜀ = value;
			}
		}

		/// <summary>
		/// True if user want to use numbering hierarchy, otherwise false.
		/// </summary>
		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000973 RID: 2419 RVA: 0x000AF6D8 File Offset: 0x000AE6D8
		// (set) Token: 0x06000974 RID: 2420 RVA: 0x000AF71C File Offset: 0x000AE71C
		public bool MarkerHierarchy
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.ᜁ;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜁ = value;
			}
		}

		/// <summary>
		/// Creates ordered list.
		/// </summary>
		// Token: 0x06000975 RID: 2421 RVA: 0x000AF760 File Offset: 0x000AE760
		public PdfSortedList()
			: this(PdfSortedList.ᜀ(PdfNumberStyle.Numeric))
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		// Token: 0x06000976 RID: 2422 RVA: 0x000AF77C File Offset: 0x000AE77C
		public PdfSortedList(PdfFontBase font)
			: base(font)
		{
			PdfSortedList.ᜀ(PdfNumberStyle.Numeric);
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="style">The style.</param>
		// Token: 0x06000977 RID: 2423 RVA: 0x000AF798 File Offset: 0x000AE798
		public PdfSortedList(PdfNumberStyle style)
		{
			this.Marker = PdfSortedList.ᜀ(style);
		}

		/// <summary>
		/// Creates ordered list using items.
		/// </summary>
		/// <param name="items">Items for a list.</param>
		// Token: 0x06000978 RID: 2424 RVA: 0x000AF7B8 File Offset: 0x000AE7B8
		public PdfSortedList(PdfListItemCollection items)
			: this(items, PdfSortedList.ᜀ(PdfNumberStyle.Numeric))
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="marker">The marker for the list.</param>
		// Token: 0x06000979 RID: 2425 RVA: 0x000AF7D4 File Offset: 0x000AE7D4
		public PdfSortedList(PdfOrderedMarker marker)
		{
			this.Marker = marker;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="items">The item collection.</param>
		/// <param name="marker">The marker for the list.</param>
		// Token: 0x0600097A RID: 2426 RVA: 0x000AF7F0 File Offset: 0x000AE7F0
		public PdfSortedList(PdfListItemCollection items, PdfOrderedMarker marker)
			: base(items)
		{
			this.Marker = marker;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="text">The formatted text.</param>
		// Token: 0x0600097B RID: 2427 RVA: 0x000AF80C File Offset: 0x000AE80C
		public PdfSortedList(string text)
			: this(text, PdfSortedList.ᜀ(PdfNumberStyle.Numeric))
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class
		/// from formatted text that is splitted by new lines.
		/// </summary>
		/// <param name="text">The formatted text.</param>
		/// <param name="marker">The marker.</param>
		// Token: 0x0600097C RID: 2428 RVA: 0x000AF828 File Offset: 0x000AE828
		public PdfSortedList(string text, PdfOrderedMarker marker)
			: this(PdfListBase.CreateItems(text), marker)
		{
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x000AF844 File Offset: 0x000AE844
		private static PdfOrderedMarker ᜀ(PdfNumberStyle A_0)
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
			return new PdfOrderedMarker(A_0, null);
		}

		// Token: 0x040008B9 RID: 2233
		private long \u2460\u008A\u009E\u0086;

		// Token: 0x040008BA RID: 2234
		private int[] \u2460\u0095\u00AB\u0098;

		// Token: 0x040008BB RID: 2235
		private byte \u2460\u0087\u008D\u0089;

		// Token: 0x040008BC RID: 2236
		private new PdfOrderedMarker ᜀ;

		// Token: 0x040008BD RID: 2237
		private float \u25D9\u00AC\u0096\u00A3;

		// Token: 0x040008BE RID: 2238
		private long \u2609\u0092\u0090\u007F;

		// Token: 0x040008BF RID: 2239
		private byte[] \u2609\u008A\u009B\u0090;

		// Token: 0x040008C0 RID: 2240
		private bool ᜁ;
	}
}
