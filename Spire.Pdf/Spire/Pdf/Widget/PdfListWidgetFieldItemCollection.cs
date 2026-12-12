using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Widget
{
	/// <summary>
	/// Represents loaded item collection.
	/// </summary>
	// Token: 0x0200006E RID: 110
	public class PdfListWidgetFieldItemCollection : PdfCollection
	{
		/// <summary>
		/// Gets the  at the specified index.
		/// </summary>
		// Token: 0x170000D6 RID: 214
		public PdfListFieldWidgetItem this[int index]
		{
			get
			{
				int num = 15;
				int num2 = 3;
				for (;;)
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
						switch (num2)
						{
						case 0:
							if (index >= base.Count)
							{
								num2 = 2;
								continue;
							}
							goto IL_0094;
						case 1:
							num2 = 0;
							continue;
						case 2:
							goto IL_0092;
						}
						break;
					}
					if (index < 0)
					{
						break;
					}
					num2 = 1;
				}
				IL_0065:
				throw new IndexOutOfRangeException(PdfNamedAction.b("\ue48c\ue18e\uf590\uf692\ued94", num));
				IL_0092:
				goto IL_0065;
				IL_0094:
				return base.List[index] as PdfListFieldWidgetItem;
			}
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0007AACC File Offset: 0x00079ACC
		internal void ᜀ(PdfListFieldWidgetItem A_0)
		{
			int num = 17;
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
				if (A_0 != null)
				{
					base.List.Add(A_0);
					return;
				}
				break;
			}
			throw new NullReferenceException(PdfNamedAction.b("\ue68e\ue590\uf692\uf894", num));
		}
	}
}
