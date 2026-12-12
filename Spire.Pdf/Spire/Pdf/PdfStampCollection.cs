using System;
using System.Collections;
using Spire.Pdf.Actions;

namespace Spire.Pdf
{
	/// <summary>
	/// A collection of stamps that are applied to the page templates.
	/// </summary>
	// Token: 0x02000E06 RID: 3590
	public class PdfStampCollection : PdfCollection
	{
		/// <summary>
		/// Gets a stamp element by its index.
		/// </summary>
		// Token: 0x17000920 RID: 2336
		public PdfPageTemplateElement this[int index]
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
				return base.List[index] as PdfPageTemplateElement;
			}
		}

		/// <summary>
		/// Adds a stamp element to the collection.
		/// </summary>
		/// <param name="template">The stamp element.</param>
		/// <returns>The index of the stamp element.</returns>
		// Token: 0x06006A8F RID: 27279 RVA: 0x005679E8 File Offset: 0x005669E8
		public int Add(PdfPageTemplateElement template)
		{
			int num = 0;
			while (template == null)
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
					throw new ArgumentNullException(PdfNamedAction.b("\u0a7d\ue57f\uef81\uf483\uea85\ue987ﺉ\ue98b", num));
				}
			}
			return base.List.Add(template);
		}

		/// <summary>
		/// Creates a stamp element and adds it to the collection.
		/// </summary>
		/// <param name="x">X co-ordinate of the stamp.</param>
		/// <param name="y">Y co-ordinate of the stamp.</param>
		/// <param name="width">Width of the stamp.</param>
		/// <param name="height">Height of the stamp.</param>
		/// <returns>The created stamp element.</returns>
		// Token: 0x06006A90 RID: 27280 RVA: 0x00567A54 File Offset: 0x00566A54
		public PdfPageTemplateElement Add(float x, float y, float width, float height)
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
			PdfPageTemplateElement pdfPageTemplateElement = new PdfPageTemplateElement(x, y, width, height);
			this.Add(pdfPageTemplateElement);
			return pdfPageTemplateElement;
		}

		/// <summary>
		/// Checks whether the stamp element exists in the collection.
		/// </summary>
		/// <param name="template">Stamp element.</param>
		/// <returns>True - if stamp element exists in the collection, False otherwise.</returns>
		// Token: 0x06006A91 RID: 27281 RVA: 0x00567AA4 File Offset: 0x00566AA4
		public bool Contains(PdfPageTemplateElement template)
		{
			int num = 1;
			while (template == null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					throw new ArgumentNullException(PdfNamedAction.b("\u0b7e\ue480\uee82\uf584\ueb86\ue888ﾊ\ue88c", num));
				}
			}
			return base.List.Contains(template);
		}

		/// <summary>
		/// Inserts a stamp element to the collection at the specified position.
		/// </summary>
		/// <param name="index">The index of the stamp in the collection.</param>
		/// <param name="template">The stamp element.</param>
		// Token: 0x06006A92 RID: 27282 RVA: 0x00567B10 File Offset: 0x00566B10
		public void Insert(int index, PdfPageTemplateElement template)
		{
			int num = 11;
			if (template == null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					throw new ArgumentNullException(PdfNamedAction.b("ﶈ\uee8a\ue08cﾎ\ufd90\uf292\ue194\uf296", num));
				}
			}
			base.List.Insert(index, template);
		}

		/// <summary>
		/// Removes the stamp element from the collection.
		/// </summary>
		/// <param name="template">The stamp element.</param>
		// Token: 0x06006A93 RID: 27283 RVA: 0x00567B7C File Offset: 0x00566B7C
		public void Remove(PdfPageTemplateElement template)
		{
			int num = 11;
			if (template == null)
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
					throw new ArgumentNullException(PdfNamedAction.b("ﶈ\uee8a\ue08cﾎ\ufd90\uf292\ue194\uf296", num));
				}
			}
			base.List.Remove(template);
		}

		/// <summary>
		/// Removes a stamp element from the specified position in the collection.
		/// </summary>
		/// <param name="index">The index of the stamp in the collection.</param>
		// Token: 0x06006A94 RID: 27284 RVA: 0x00567BE8 File Offset: 0x00566BE8
		public void RemoveAt(int index)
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
			base.List.RemoveAt(index);
		}

		/// <summary>
		/// Cleares the collection.
		/// </summary>
		// Token: 0x06006A95 RID: 27285 RVA: 0x00567C30 File Offset: 0x00566C30
		public void Clear()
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
			base.List.Clear();
		}

		// Token: 0x06006A96 RID: 27286 RVA: 0x00567C78 File Offset: 0x00566C78
		public new IEnumerator GetEnumerator()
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
			return new PdfStampCollection.ᜀ(this);
		}

		// Token: 0x02000E07 RID: 3591
		private new struct ᜀ : IEnumerator
		{
			// Token: 0x06006A97 RID: 27287 RVA: 0x00567CC0 File Offset: 0x00566CC0
			internal ᜀ(PdfStampCollection A_0)
			{
				int num = 3;
				if (A_0 == null)
				{
					throw new ArgumentNullException(PdfNamedAction.b("\uf280\uf782\ue484\uea86麗\uf88a", num));
				}
				this.ᜀ = A_0;
				this.ᜁ = -1;
			}

			// Token: 0x06006A98 RID: 27288 RVA: 0x00567D00 File Offset: 0x00566D00
			public object ᜂ()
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
				this.ᜀ();
				return this.ᜀ[this.ᜁ];
			}

			// Token: 0x06006A99 RID: 27289 RVA: 0x00567D54 File Offset: 0x00566D54
			public bool ᜁ()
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
				this.ᜁ++;
				return this.ᜁ < this.ᜀ.Count;
			}

			// Token: 0x06006A9A RID: 27290 RVA: 0x00567DB0 File Offset: 0x00566DB0
			public void ᜃ()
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
				this.ᜁ = -1;
			}

			// Token: 0x06006A9B RID: 27291 RVA: 0x00567DF4 File Offset: 0x00566DF4
			private void ᜀ()
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜁ < this.ᜀ.Count)
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num = 3;
							continue;
						}
						break;
					case 2:
						num = 0;
						continue;
					case 3:
						goto IL_008A;
					}
					if (this.ᜁ < 0)
					{
						break;
					}
					num = 2;
				}
				IL_0033:
				throw new IndexOutOfRangeException();
				IL_008A:
				goto IL_0033;
			}

			// Token: 0x040054D5 RID: 21717
			private PdfStampCollection ᜀ;

			// Token: 0x040054D6 RID: 21718
			private int ᜁ;
		}
	}
}
