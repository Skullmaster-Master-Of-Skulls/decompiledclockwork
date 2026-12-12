using System;
using System.Reflection;
using System.Text;

// Token: 0x02000B80 RID: 2944
[DefaultMember("Item")]
internal class spr\u22C7
{
	// Token: 0x06005C37 RID: 23607 RVA: 0x0049D020 File Offset: 0x0049C020
	public virtual string ᜁ()
	{
		StringBuilder stringBuilder;
		for (;;)
		{
			IL_0040:
			stringBuilder = new StringBuilder();
			int num = 0;
			if (true)
			{
			}
			int num2 = 1;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0040;
				default:
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_005A;
					case 1:
						goto IL_00AD;
					case 2:
						if (num >= this.ᜁ)
						{
							num2 = 6;
							continue;
						}
						stringBuilder.Append(this.ᜀ[num]);
						num2 = 4;
						continue;
					case 3:
						goto IL_00AD;
					case 4:
						if (num != this.ᜁ - 1)
						{
							num2 = 5;
							continue;
						}
						goto IL_005A;
					case 5:
						stringBuilder.Append('\t');
						num2 = 0;
						continue;
					case 6:
						goto IL_00CC;
					}
					goto IL_0040;
					IL_005A:
					num++;
					num2 = 3;
					break;
					IL_00AD:
					num2 = 2;
					break;
				}
			}
		}
		IL_00CC:
		return stringBuilder.ToString();
	}

	// Token: 0x06005C38 RID: 23608 RVA: 0x0049D10C File Offset: 0x0049C10C
	internal int ᜀ()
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
		return this.ᜁ;
	}

	// Token: 0x06005C39 RID: 23609 RVA: 0x0049D150 File Offset: 0x0049C150
	internal double ᜀ(int A_0)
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
		return this.ᜀ[A_0];
	}

	// Token: 0x04003FD5 RID: 16341
	private double[] ᜀ;

	// Token: 0x04003FD6 RID: 16342
	private int ᜁ;
}
