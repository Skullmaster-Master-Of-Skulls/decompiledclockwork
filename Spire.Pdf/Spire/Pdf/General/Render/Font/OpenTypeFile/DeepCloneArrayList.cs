using System;
using System.Collections;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000315 RID: 789
	public class DeepCloneArrayList : ArrayList
	{
		// Token: 0x0600133F RID: 4927 RVA: 0x000FC73C File Offset: 0x000FB73C
		public override object Clone()
		{
			DeepCloneArrayList deepCloneArrayList;
			for (;;)
			{
				deepCloneArrayList = new DeepCloneArrayList();
				int num = 0;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (num < this.Count)
						{
							deepCloneArrayList.Add(((ICloneable)this[num]).Clone());
							num++;
							num2 = 1;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0032;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					case 1:
						goto IL_0032;
					case 2:
						return deepCloneArrayList;
					case 3:
						if (true)
						{
						}
						goto IL_0032;
					}
					break;
					IL_0032:
					num2 = 0;
				}
			}
			return deepCloneArrayList;
		}
	}
}
