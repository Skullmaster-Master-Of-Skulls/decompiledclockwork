using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Widget
{
	/// <summary>
	/// Represents a collection of list box field items.
	/// </summary>   
	// Token: 0x0200007F RID: 127
	public class PdfListWidgetItemCollection : PdfCollection
	{
		/// <summary>
		/// Gets the  at the specified index.
		/// </summary>
		// Token: 0x1700012B RID: 299
		public PdfListWidgetItem this[int index]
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
						if (index >= base.List.Count)
						{
							num2 = 3;
							continue;
						}
						goto IL_0099;
					case 2:
						goto IL_0047;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0047;
						default:
							goto IL_0091;
						}
						break;
					}
					if (true)
					{
					}
					if (index >= 0)
					{
						num2 = 2;
						continue;
					}
					break;
					IL_0047:
					num2 = 1;
				}
				IL_0049:
				throw new IndexOutOfRangeException(PdfNamedAction.b("쎉\ue28b\uea8d\uf58f\uea91", num));
				IL_0091:
				if (false)
				{
				}
				goto IL_0049;
				IL_0099:
				return base.List[index] as PdfListWidgetItem;
			}
		}

		// Token: 0x060003DD RID: 989 RVA: 0x00082394 File Offset: 0x00081394
		internal PdfListWidgetItemCollection(PdfChoiceWidgetFieldWidget A_0)
		{
			this.ᜀ = A_0;
		}

		/// <summary>
		/// Inserts an item at the end of the collection. 
		/// </summary>
		/// <param name="widgetItem">a object to be added to collection.</param>
		/// <returns>The index of item.</returns>
		// Token: 0x060003DE RID: 990 RVA: 0x000823B0 File Offset: 0x000813B0
		public int Add(PdfListWidgetItem widgetItem)
		{
			int num = 10;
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
				if (widgetItem == null)
				{
					throw new ArgumentNullException(PdfNamedAction.b("ﾇ\ue389\ue88b\ue98d\uf58f\ue691\udd93\ue295ﶗ\uf799", num));
				}
				break;
			}
			spr\u2077 spr_u = this.ᜀ();
			spr\u2077 spr_u2 = this.ᜀ(widgetItem);
			spr_u.ᜃ(spr_u2);
			this.ᜀ.Dictionary.ᜁ(PdfNamedAction.b("잇憎\uf88b", num), spr_u);
			return base.List.Add(widgetItem);
		}

		// Token: 0x060003DF RID: 991 RVA: 0x00082450 File Offset: 0x00081450
		internal int ᜁ(PdfListWidgetItem A_0)
		{
			int num = 11;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (A_0 == null)
				{
					if (true)
					{
					}
					throw new ArgumentNullException(PdfNamedAction.b("ﺈ\ue28a\ue98c\ue88e\uf490\ue792\udc94\ue396ﲘ\uf69a", num));
				}
				break;
			}
			return base.List.Add(A_0);
		}

		/// <summary>
		/// Inserts the list item at the specified index.
		/// </summary>
		/// <param name="index">The index.</param>
		/// <param name="widgetItem">The item.</param>
		// Token: 0x060003E0 RID: 992 RVA: 0x000824BC File Offset: 0x000814BC
		public void Insert(int index, PdfListWidgetItem widgetItem)
		{
			int num = 18;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_006E;
				case 2:
					num2 = 3;
					continue;
				case 3:
					if (index > base.List.Count)
					{
						goto IL_009A;
					}
					num2 = 5;
					continue;
				case 4:
					goto IL_00AD;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009A;
					default:
						if (false)
						{
						}
						if (widgetItem == null)
						{
							num2 = 0;
							continue;
						}
						goto IL_00CD;
					}
					break;
				}
				if (index >= 0)
				{
					num2 = 2;
					continue;
				}
				goto IL_0070;
				IL_009A:
				if (true)
				{
				}
				num2 = 4;
			}
			IL_006E:
			throw new ArgumentNullException(PdfNamedAction.b("\ue78fﮑ\uf093\uf195ﶗ\uee99햛\uea9d얟쾡", num));
			IL_0070:
			throw new IndexOutOfRangeException(PdfNamedAction.b("憐ﲑ\uf093\uf395\ue097", num));
			IL_00AD:
			goto IL_0070;
			IL_00CD:
			spr\u2077 spr_u = this.ᜀ();
			spr\u2077 spr_u2 = this.ᜀ(widgetItem);
			spr_u.ᜀ(index, spr_u2);
			this.ᜀ.Dictionary.ᜁ(PdfNamedAction.b("\udf8f\ue291\ue093", num), spr_u);
			base.List.Insert(index, widgetItem);
		}

		/// <summary>
		/// Removes the element at the specified index.
		/// </summary>
		/// <param name="index">The index.</param>
		/// <remarks>Throws IndexOutOfRange exception if the index is out of bounds.</remarks>
		// Token: 0x060003E1 RID: 993 RVA: 0x000825DC File Offset: 0x000815DC
		public void RemoveAt(int index)
		{
			int num = 12;
			int num2 = 0;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_009A;
				default:
					if (false)
					{
					}
					switch (num2)
					{
					case 1:
						if (index > base.List.Count)
						{
							num2 = 2;
							continue;
						}
						goto IL_009C;
					case 2:
						goto IL_009A;
					case 3:
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					if (index < 0)
					{
						goto IL_0053;
					}
					num2 = 3;
					break;
				}
			}
			IL_0053:
			throw new IndexOutOfRangeException(PdfNamedAction.b("\ue389\ue28b\uea8d\uf58f\uea91", num));
			IL_009A:
			goto IL_0053;
			IL_009C:
			spr\u2077 spr_u = this.ᜀ();
			spr_u.ᜁ(index);
			this.ᜀ.Dictionary.ᜁ(PdfNamedAction.b("얉ﲋ揄", num), spr_u);
			base.List.RemoveAt(index);
		}

		/// <summary>
		/// Clears the item collection.
		/// </summary>
		// Token: 0x060003E2 RID: 994 RVA: 0x000826C0 File Offset: 0x000816C0
		public void Clear()
		{
			int num = 11;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			spr\u2077 spr_u = this.ᜀ();
			spr_u.ᜆ();
			this.ᜀ.Dictionary.ᜁ(PdfNamedAction.b("욈ﮊ歷", num), spr_u);
			base.List.Clear();
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0008273C File Offset: 0x0008173C
		private spr\u2077 ᜀ()
		{
			int num = 12;
			spr\u2077 spr_u;
			for (;;)
			{
				IL_0041:
				spr_u = new spr\u2077();
				int num2 = 2;
				for (;;)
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
						switch (num2)
						{
						case 0:
							spr_u = this.ᜀ.CrossTable.ᜄ(this.ᜀ.Dictionary.ᜈ(PdfNamedAction.b("얉ﲋ揄", num))) as spr\u2077;
							goto IL_00AD;
						case 1:
							return spr_u;
						case 2:
							if (this.ᜀ.Dictionary.ᜆ(PdfNamedAction.b("얉ﲋ揄", num)))
							{
								num2 = 0;
								continue;
							}
							return spr_u;
						}
						goto IL_0041;
					}
					IL_00AD:
					num2 = 1;
				}
			}
			return spr_u;
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00082810 File Offset: 0x00081810
		private spr\u2077 ᜀ(PdfListWidgetItem A_0)
		{
			spr\u2077 spr_u;
			for (;;)
			{
				spr_u = new spr\u2077();
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (A_0.Text != string.Empty)
						{
							num = 4;
							continue;
						}
						return spr_u;
					case 1:
						goto IL_007F;
					case 2:
						if (A_0.Value != string.Empty)
						{
							num = 5;
							continue;
						}
						goto IL_0089;
					case 3:
						goto IL_0089;
					case 4:
						spr_u.ᜃ(new sprᡧ(A_0.Text));
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_007F;
						default:
							if (false)
							{
							}
							num = 1;
							continue;
						}
						break;
					case 5:
						spr_u.ᜃ(new sprᡧ(A_0.Value));
						num = 3;
						continue;
					}
					break;
					IL_0089:
					num = 0;
				}
			}
			IL_007F:
			if (true)
			{
			}
			return spr_u;
		}

		// Token: 0x040004F5 RID: 1269
		private bool \u2460\u009A\u009E\u0084;

		// Token: 0x040004F6 RID: 1270
		private new PdfChoiceWidgetFieldWidget ᜀ;
	}
}
