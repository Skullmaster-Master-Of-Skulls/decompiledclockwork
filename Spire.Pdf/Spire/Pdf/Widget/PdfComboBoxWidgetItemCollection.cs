using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Widget
{
	/// <summary>
	/// Represents collection of Combo box items.
	/// </summary>
	// Token: 0x02000073 RID: 115
	public class PdfComboBoxWidgetItemCollection : PdfCollection
	{
		/// <summary>
		/// Gets the  at the specified index.
		/// </summary>
		// Token: 0x170000EE RID: 238
		public PdfComboBoxWidgetWidgetItem this[int index]
		{
			get
			{
				int num = 2;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (index >= base.Count)
						{
							num2 = 3;
							continue;
						}
						goto IL_006E;
					case 2:
						num2 = 0;
						continue;
					case 3:
						goto IL_006C;
					}
					if (true)
					{
					}
					if (index < 0)
					{
						break;
					}
					num2 = 2;
				}
				IL_003F:
				throw new IndexOutOfRangeException(PdfNamedAction.b("\ue97f\uec81\ue083\ue385\uf087", num));
				IL_006C:
				goto IL_003F;
				IL_006E:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003F;
				}
				if (false)
				{
				}
				return base.List[index] as PdfComboBoxWidgetWidgetItem;
			}
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0007C79C File Offset: 0x0007B79C
		internal void ᜀ(PdfComboBoxWidgetWidgetItem A_0)
		{
			int num = 16;
			while (A_0 != null)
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
			throw new NullReferenceException(PdfNamedAction.b("\ue78d\ue48f\uf791煉", num));
		}
	}
}
