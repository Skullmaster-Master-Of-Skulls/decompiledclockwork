using System;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Lists
{
	/// <summary>
	/// Represents unordered list.
	/// </summary>
	// Token: 0x02000115 RID: 277
	public class PdfList : PdfListBase
	{
		/// <summary>
		/// Gets or sets the marker.
		/// </summary>
		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000933 RID: 2355 RVA: 0x000AE6A4 File Offset: 0x000AD6A4
		// (set) Token: 0x06000934 RID: 2356 RVA: 0x000AE6E8 File Offset: 0x000AD6E8
		public PdfMarker Marker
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
				int num = 19;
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
						throw new ArgumentNullException(PdfNamedAction.b("ﲐ\uf292\ue794ﲖﲘ\ue99a", num));
					}
				}
				this.ᜀ = value;
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06000935 RID: 2357 RVA: 0x000AE74C File Offset: 0x000AD74C
		public PdfList()
			: this(PdfList.ᜀ(PdfUnorderedMarkerStyle.Disk))
		{
		}

		/// <summary>
		/// Creates unordered list using items.
		/// </summary>
		/// <param name="items">Items for a list.</param>
		// Token: 0x06000936 RID: 2358 RVA: 0x000AE768 File Offset: 0x000AD768
		public PdfList(PdfListItemCollection items)
			: this(items, PdfList.ᜀ(PdfUnorderedMarkerStyle.Disk))
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		// Token: 0x06000937 RID: 2359 RVA: 0x000AE784 File Offset: 0x000AD784
		public PdfList(PdfFontBase font)
			: base(font)
		{
			PdfList.ᜀ(PdfUnorderedMarkerStyle.Disk);
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="marker">The marker for the list.</param>
		// Token: 0x06000938 RID: 2360 RVA: 0x000AE7A0 File Offset: 0x000AD7A0
		public PdfList(PdfMarker marker)
		{
			this.Marker = marker;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="items">The items collection.</param>
		/// <param name="marker">The marker for the list.</param>
		// Token: 0x06000939 RID: 2361 RVA: 0x000AE7BC File Offset: 0x000AD7BC
		public PdfList(PdfListItemCollection items, PdfMarker marker)
			: base(items)
		{
			this.Marker = marker;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="text">The formatted text.</param>
		// Token: 0x0600093A RID: 2362 RVA: 0x000AE7D8 File Offset: 0x000AD7D8
		public PdfList(string text)
			: this(text, PdfList.ᜀ(PdfUnorderedMarkerStyle.Disk))
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class
		/// from formatted text that is splitted by new lines.
		/// </summary>
		/// <param name="text">The formatted text.</param>
		/// <param name="marker">The marker.</param>
		// Token: 0x0600093B RID: 2363 RVA: 0x000AE7F4 File Offset: 0x000AD7F4
		public PdfList(string text, PdfMarker marker)
			: this(PdfListBase.CreateItems(text), marker)
		{
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x000AE810 File Offset: 0x000AD810
		private static PdfMarker ᜀ(PdfUnorderedMarkerStyle A_0)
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
			return new PdfMarker(A_0);
		}

		// Token: 0x04000888 RID: 2184
		private bool \u2609\u009E\u0095\u0085;

		// Token: 0x04000889 RID: 2185
		private byte[] \u25D9\u0082\u00A3\u00A8;

		// Token: 0x0400088A RID: 2186
		private byte[] \u25D8\u0089\u00A9\u0084;

		// Token: 0x0400088B RID: 2187
		private int[] \u2609\u0080\u0097\u0091;

		// Token: 0x0400088C RID: 2188
		private new PdfMarker ᜀ;
	}
}
