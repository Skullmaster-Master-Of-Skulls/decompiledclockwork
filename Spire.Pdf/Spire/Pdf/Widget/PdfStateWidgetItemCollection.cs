using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Widget
{
	/// <summary>
	/// Represents the collection of loaded state item.
	/// </summary>
	// Token: 0x02000083 RID: 131
	public class PdfStateWidgetItemCollection : PdfCollection
	{
		/// <summary>
		/// Gets the  at the specified index.
		/// </summary>
		// Token: 0x17000135 RID: 309
		public PdfStateWidgetItem this[int index]
		{
			get
			{
				int num = 3;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						num2 = 3;
						continue;
					case 2:
						goto IL_0092;
					case 3:
						if (index >= base.Count)
						{
							goto IL_008A;
						}
						goto IL_0094;
					}
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_008A:
						num2 = 2;
						break;
					default:
						if (false)
						{
						}
						if (index < 0)
						{
							goto IL_0065;
						}
						num2 = 1;
						break;
					}
				}
				IL_0065:
				throw new IndexOutOfRangeException(PdfNamedAction.b("\ue880\ued82\ue184\ue286\uf188", num));
				IL_0092:
				goto IL_0065;
				IL_0094:
				return base.List[index] as PdfStateWidgetItem;
			}
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x00085B58 File Offset: 0x00084B58
		internal int ᜀ(PdfStateWidgetItem A_0)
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
			return base.List.IndexOf(A_0);
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x00085BA0 File Offset: 0x00084BA0
		internal void ᜁ(PdfStateWidgetItem A_0)
		{
			int num = 7;
			if (A_0 == null)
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
					throw new NullReferenceException(PdfNamedAction.b("\uec84\uf386\uec88\ue68a", num));
				}
			}
			base.List.Add(A_0);
		}
	}
}
