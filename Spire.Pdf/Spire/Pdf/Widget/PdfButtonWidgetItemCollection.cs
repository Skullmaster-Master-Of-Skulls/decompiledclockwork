using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Widget
{
	/// <summary>
	/// Represents collection of button item.
	/// </summary>
	// Token: 0x02000074 RID: 116
	public class PdfButtonWidgetItemCollection : PdfCollection
	{
		/// <summary>
		/// Gets the  at the specified index.
		/// </summary>
		// Token: 0x170000EF RID: 239
		public PdfButtonWidgetWidgetItem this[int index]
		{
			get
			{
				int num = 2;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0092;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							break;
						}
						num2 = 2;
						continue;
					case 2:
						if (index >= base.Count)
						{
							num2 = 0;
							continue;
						}
						goto IL_0094;
					}
					if (true)
					{
					}
					if (index < 0)
					{
						break;
					}
					num2 = 1;
				}
				IL_0065:
				throw new IndexOutOfRangeException(PdfNamedAction.b("\ue97f\uec81\ue083\ue385\uf087", num));
				IL_0092:
				goto IL_0065;
				IL_0094:
				return base.List[index] as PdfButtonWidgetWidgetItem;
			}
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0007C8D0 File Offset: 0x0007B8D0
		internal void ᜀ(PdfButtonWidgetWidgetItem A_0)
		{
			int num = 9;
			if (A_0 != null)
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
					base.List.Add(A_0);
					return;
				}
			}
			if (true)
			{
			}
			throw new NullReferenceException(PdfNamedAction.b("\uee86ﶈ\uee8a\ue08c", num));
		}
	}
}
