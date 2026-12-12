using System;
using System.Collections;
using Spire.Pdf.Actions;

namespace Spire.Pdf
{
	/// <summary>
	/// Manipulates pages within a section.
	/// </summary>
	// Token: 0x02000DDE RID: 3550
	public class PdfSectionPageCollection : IEnumerable
	{
		/// <summary>
		/// Gets the  at the specified index.
		/// </summary>
		// Token: 0x17000878 RID: 2168
		public PdfNewPage this[int index]
		{
			get
			{
				int num = 12;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_0092;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008A;
						}
						if (false)
						{
						}
						num2 = 3;
						continue;
					case 3:
						if (index > this.Count)
						{
							goto IL_008A;
						}
						goto IL_0094;
					}
					if (true)
					{
					}
					if (index < 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_0094;
					IL_008A:
					num2 = 1;
				}
				IL_0092:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue389\ue28b\uea8d\uf58f\uea91", num));
				IL_0094:
				return this.ᜀ[index];
			}
		}

		/// <summary>
		/// Gets the count of the pages.
		/// </summary>
		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x0600687D RID: 26749 RVA: 0x0054A58C File Offset: 0x0054958C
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
				return this.ᜀ.Count;
			}
		}

		// Token: 0x0600687E RID: 26750 RVA: 0x0054A5D4 File Offset: 0x005495D4
		private PdfSectionPageCollection()
		{
		}

		// Token: 0x0600687F RID: 26751 RVA: 0x0054A5E8 File Offset: 0x005495E8
		internal PdfSectionPageCollection(PdfSection A_0)
		{
			int num = 12;
			base..ctor();
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("黎\ue98b\ued8d\ue48fﮑﮓ\uf895", num));
			}
			this.ᜀ = A_0;
		}

		/// <summary>
		/// Creates a new page and adds it into the collection.
		/// </summary>
		/// <returns>The new page.</returns>
		// Token: 0x06006880 RID: 26752 RVA: 0x0054A624 File Offset: 0x00549624
		public PdfNewPage Add()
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
			return this.ᜀ.ᜃ();
		}

		/// <summary>
		/// Adds a page into collection.
		/// </summary>
		/// <param name="page">The page.</param>
		// Token: 0x06006881 RID: 26753 RVA: 0x0054A66C File Offset: 0x0054966C
		public void Add(PdfNewPage page)
		{
			int num = 10;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0032;
			}
			if (false)
			{
			}
			if (page != null)
			{
				this.ᜀ.ᜆ(page);
				return;
			}
			IL_0032:
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uf887\ueb89\ueb8b\ueb8d", num));
		}

		/// <summary>
		/// Inserts a page at the specified index.
		/// </summary>
		/// <param name="index">The index.</param>
		/// <param name="page">The page.</param>
		// Token: 0x06006882 RID: 26754 RVA: 0x0054A6D8 File Offset: 0x005496D8
		public void Insert(int index, PdfNewPage page)
		{
			int num = 8;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_003C;
				case 1:
					goto IL_007D;
				case 2:
					if (index < 0)
					{
						num2 = 4;
						continue;
					}
					goto IL_00C8;
				case 4:
					goto IL_009E;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009E;
					default:
						if (false)
						{
						}
						if (index > this.Count)
						{
							num2 = 1;
							continue;
						}
						goto IL_00C8;
					}
					break;
				}
				if (page == null)
				{
					num2 = 0;
					continue;
				}
				if (true)
				{
				}
				num2 = 2;
				continue;
				IL_009E:
				num2 = 5;
			}
			IL_003C:
			throw new ArgumentNullException(PdfNamedAction.b("\uf685\ue987\ued89\ue98b", num));
			IL_007D:
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uef85\ue687\uee89\ue98b\uf68d", num));
			IL_00C8:
			this.ᜀ.ᜀ(index, page);
		}

		/// <summary>
		/// Returns the index of the specified page.
		/// </summary>
		/// <param name="page">The page.</param>
		/// <returns>The index of the page.</returns>
		// Token: 0x06006883 RID: 26755 RVA: 0x0054A7BC File Offset: 0x005497BC
		public int IndexOf(PdfNewPage page)
		{
			int num = 6;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_003A;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			if (page != null)
			{
				return this.ᜀ.ᜃ(page);
			}
			IL_003A:
			throw new ArgumentNullException(PdfNamedAction.b("\uf483\ue785\uef87\uef89", num));
		}

		/// <summary>
		/// Determines whether the specified page is within the collection.
		/// </summary>
		/// <param name="page">The page.</param>
		/// <returns>
		/// 	<c>true</c> if the collection contains the specified page; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x06006884 RID: 26756 RVA: 0x0054A828 File Offset: 0x00549828
		public bool Contains(PdfNewPage page)
		{
			int num = 14;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_003A;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			if (page != null)
			{
				return this.ᜀ.ᜂ(page);
			}
			IL_003A:
			throw new ArgumentNullException(PdfNamedAction.b("ﲋ\uef8d\uf78f\uf791", num));
		}

		/// <summary>
		/// Removes the specified page.
		/// </summary>
		/// <param name="page">The page.</param>
		// Token: 0x06006885 RID: 26757 RVA: 0x0054A894 File Offset: 0x00549894
		public void Remove(PdfNewPage page)
		{
			int num = 12;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0032;
			}
			if (false)
			{
			}
			if (page != null)
			{
				this.ᜀ.ᜄ(page);
				return;
			}
			IL_0032:
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("憎\ued8b\ue98d\uf58f", num));
		}

		/// <summary>
		/// Removes a page at the index specified.
		/// </summary>
		/// <param name="index">The index.</param>
		// Token: 0x06006886 RID: 26758 RVA: 0x0054A900 File Offset: 0x00549900
		public void RemoveAt(int index)
		{
			int num = 12;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (index > this.Count)
					{
						goto IL_008A;
					}
					goto IL_0094;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008A;
					}
					if (false)
					{
					}
					num2 = 0;
					continue;
				case 3:
					goto IL_0092;
				}
				if (true)
				{
				}
				if (index < 0)
				{
					num2 = 2;
					continue;
				}
				goto IL_0094;
				IL_008A:
				num2 = 3;
			}
			IL_0092:
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue389\ue28b\uea8d\uf58f\uea91", num));
			IL_0094:
			this.ᜀ.ᜁ(index);
		}

		/// <summary>
		/// Clears this collection.
		/// </summary>
		// Token: 0x06006887 RID: 26759 RVA: 0x0054A9B0 File Offset: 0x005499B0
		public void Clear()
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
			this.ᜀ.ᜇ();
		}

		// Token: 0x06006888 RID: 26760 RVA: 0x0054A9F8 File Offset: 0x005499F8
		IEnumerator IEnumerable.GetEnumerator()
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			return ((IEnumerable)this.ᜀ).GetEnumerator();
		}

		// Token: 0x0400539A RID: 21402
		private bool \u2609\u0083\u009D\u00AB;

		// Token: 0x0400539B RID: 21403
		private PdfSection ᜀ;
	}
}
