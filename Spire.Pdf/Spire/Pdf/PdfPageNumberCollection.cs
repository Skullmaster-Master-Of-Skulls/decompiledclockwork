using System;
using System.Collections.Generic;
using Spire.Pdf.Actions;

namespace Spire.Pdf
{
	/// <summary>
	/// This class allows to manipulate with page
	/// labels of one of the sections.
	/// </summary>
	// Token: 0x02000E09 RID: 3593
	public class PdfPageNumberCollection : sprℓ
	{
		/// <summary>
		/// Gets the count.
		/// </summary>
		/// <value>The count.</value>
		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x06006AB2 RID: 27314 RVA: 0x00569330 File Offset: 0x00568330
		public int Count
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
		}

		/// <summary>
		/// Gets the  at the specified index.
		/// </summary>
		/// <value></value>
		// Token: 0x17000923 RID: 2339
		public PdfPageNumber this[int index]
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
				return this.ᜁ[index];
			}
		}

		/// <summary>
		/// Add the Page Label.
		/// </summary>
		/// <param name="pageLabel"></param>
		// Token: 0x06006AB4 RID: 27316 RVA: 0x005693BC File Offset: 0x005683BC
		public void Add(PdfPageNumber pageLabel)
		{
			int num = 4;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (pageLabel != null)
				{
					spr\u1736 spr_u = new spr\u1736(pageLabel);
					this.ᜁ.Add(pageLabel);
					this.ᜂ.Add(spr_u);
					this.ᜀ++;
					return;
				}
				break;
			}
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uf181\ue183\ue585ﲇ\ue389\ue38b\ue08d", num));
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x06006AB5 RID: 27317 RVA: 0x00569448 File Offset: 0x00568448
		spr\u23E2 sprℓ.Element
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
				return null;
			}
		}

		// Token: 0x040054DD RID: 21725
		private string \u2609\u00AB\u009D\u0093;

		// Token: 0x040054DE RID: 21726
		private bool \u2609\u008B\u0086\u00AD;

		// Token: 0x040054DF RID: 21727
		private int ᜀ;

		// Token: 0x040054E0 RID: 21728
		private List<PdfPageNumber> ᜁ = new List<PdfPageNumber>();

		// Token: 0x040054E1 RID: 21729
		private string \u25D8\u0097\u00A3\u00AE;

		// Token: 0x040054E2 RID: 21730
		private List<spr\u1736> ᜂ = new List<spr\u1736>();
	}
}
