using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Widget
{
	/// <summary>
	/// Represents collection of text box group items.
	/// </summary>
	// Token: 0x02000079 RID: 121
	public class PdfTextBoxWidgetItemCollection : PdfCollection
	{
		/// <summary>
		/// Gets the  at the specified index.
		/// </summary>
		// Token: 0x17000108 RID: 264
		public PdfTexBoxWidgetItem this[int index]
		{
			get
			{
				int num = 1;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_003F;
					case 2:
						num2 = 3;
						continue;
					case 3:
						if (index >= base.Count)
						{
							num2 = 0;
							continue;
						}
						goto IL_0094;
					}
					IL_0029:
					if (true)
					{
					}
					if (index >= 0)
					{
						num2 = 2;
						continue;
					}
					IL_003F:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0029;
					default:
						goto IL_005F;
					}
				}
				IL_005F:
				if (false)
				{
				}
				throw new IndexOutOfRangeException(PdfNamedAction.b("ᙾ\uef80\ue782\ue084ﾆ", num));
				IL_0094:
				return base.List[index] as PdfTexBoxWidgetItem;
			}
		}

		// Token: 0x06000392 RID: 914 RVA: 0x000817C8 File Offset: 0x000807C8
		internal void ᜀ(PdfTexBoxWidgetItem A_0)
		{
			int num = 0;
			if (A_0 == null)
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
				throw new NullReferenceException(PdfNamedAction.b("\u177d\uf47f\ue781\ue983", num));
			}
			base.List.Add(A_0);
		}
	}
}
