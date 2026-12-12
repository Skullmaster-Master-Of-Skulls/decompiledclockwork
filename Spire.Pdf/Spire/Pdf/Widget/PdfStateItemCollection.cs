using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Widget
{
	/// <summary>
	/// Represents state item collection.
	/// </summary>
	// Token: 0x02000063 RID: 99
	public class PdfStateItemCollection : PdfCollection
	{
		/// <summary>
		/// Gets the  at the specified index.
		/// </summary>  
		/// <value>The index of specified  item.</value>
		// Token: 0x17000092 RID: 146
		public PdfStateWidgetItem this[int index]
		{
			get
			{
				int num = 16;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0092;
					case 1:
						goto IL_005D;
					case 3:
						if (index < base.Count)
						{
							goto IL_0094;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_005D;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					}
					if (true)
					{
					}
					if (index >= 0)
					{
						num2 = 1;
						continue;
					}
					break;
					IL_005D:
					num2 = 3;
				}
				IL_0049:
				throw new IndexOutOfRangeException(PdfNamedAction.b("\ue78dﺏ\uf691\uf193\uee95", num));
				IL_0092:
				goto IL_0049;
				IL_0094:
				return base.List[index] as PdfCheckBoxWidgetWidgetItem;
			}
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0006DDC4 File Offset: 0x0006CDC4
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

		// Token: 0x06000241 RID: 577 RVA: 0x0006DE0C File Offset: 0x0006CE0C
		internal void ᜁ(PdfStateWidgetItem A_0)
		{
			int num = 7;
			if (A_0 == null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0050;
				}
				if (false)
				{
				}
				if (true)
				{
				}
				throw new NullReferenceException(PdfNamedAction.b("\uec84\uf386\uec88\ue68a", num));
			}
			IL_0050:
			base.List.Add(A_0);
		}
	}
}
