using System;
using System.Drawing;
using Spire.Xls.Core;

// Token: 0x020004F3 RID: 1267
internal class spr\u19EA
{
	// Token: 0x06004D72 RID: 19826 RVA: 0x002F4C18 File Offset: 0x002F3C18
	public bool? ᜀ(ICombinedRange A_0)
	{
		bool? flag;
		for (;;)
		{
			Rectangle[] rectangles = A_0.GetRectangles();
			flag = null;
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					flag = new bool?(true);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0061;
					default:
						if (false)
						{
						}
						num = 5;
						continue;
					}
					break;
				case 1:
					goto IL_0061;
				case 2:
					if (this.ᜀ.ᜁ(rectangles))
					{
						if (true)
						{
						}
						num = 0;
						continue;
					}
					num = 4;
					continue;
				case 3:
					return flag;
				case 4:
					if (this.ᜁ.ᜁ(rectangles))
					{
						num = 1;
						continue;
					}
					return flag;
				case 5:
					return flag;
				}
				break;
				IL_0061:
				flag = new bool?(false);
				num = 3;
			}
		}
		return flag;
	}

	// Token: 0x06004D73 RID: 19827 RVA: 0x002F4CF0 File Offset: 0x002F3CF0
	public void ᜀ(ICombinedRange A_0, bool? A_1)
	{
		Rectangle[] rectangles;
		for (;;)
		{
			rectangles = A_0.GetRectangles();
			int num = 1;
			for (;;)
			{
				bool? flag;
				bool flag2;
				switch (num)
				{
				case 0:
					return;
				case 1:
					goto IL_0037;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0037;
					default:
						if (false)
						{
						}
						if (flag.GetValueOrDefault())
						{
							num = 3;
							continue;
						}
						num = 5;
						continue;
					}
					break;
				case 3:
					if (true)
					{
					}
					num = 7;
					continue;
				case 4:
					goto IL_00AD;
				case 5:
					flag2 = false;
					goto IL_00A0;
				case 6:
					this.ᜀ.ᜀ(rectangles);
					this.ᜁ.ᜀ(rectangles);
					num = 0;
					continue;
				case 7:
					flag2 = flag != null;
					goto IL_00A0;
				}
				break;
				IL_0037:
				if (A_1 == null)
				{
					num = 6;
					continue;
				}
				flag = A_1;
				num = 2;
				continue;
				IL_00A0:
				if (!flag2)
				{
					goto IL_0109;
				}
				num = 4;
			}
		}
		return;
		IL_00AD:
		this.ᜀ.ᜄ(rectangles);
		this.ᜁ.ᜀ(rectangles);
		return;
		IL_0109:
		this.ᜀ.ᜀ(rectangles);
		this.ᜁ.ᜄ(rectangles);
	}

	// Token: 0x06004D74 RID: 19828 RVA: 0x002F4E20 File Offset: 0x002F3E20
	public void ᜀ()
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
		this.ᜀ.ᜃ();
		this.ᜁ.ᜃ();
	}

	// Token: 0x04002328 RID: 9000
	private spr\u2530 ᜀ = new spr\u2530();

	// Token: 0x04002329 RID: 9001
	private spr\u2530 ᜁ = new spr\u2530();
}
