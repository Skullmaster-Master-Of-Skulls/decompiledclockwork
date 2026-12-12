using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x02000381 RID: 897
[DefaultMember("Item")]
internal class sprᮐ
{
	// Token: 0x0600368F RID: 13967 RVA: 0x001ED728 File Offset: 0x001EC728
	public Rectangle ᜀ(int A_0)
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
		return this.ᜀ[A_0];
	}

	// Token: 0x06003690 RID: 13968 RVA: 0x001ED770 File Offset: 0x001EC770
	public int ᜁ()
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
		return this.ᜀ.Count;
	}

	// Token: 0x06003691 RID: 13969 RVA: 0x001ED7B8 File Offset: 0x001EC7B8
	public void ᜁ(int A_0, int A_1)
	{
		int num;
		Rectangle rectangle;
		for (;;)
		{
			num = this.ᜁ();
			bool flag = true;
			rectangle = Rectangle.Empty;
			int num2 = 23;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (rectangle.Top - 1 == A_0)
					{
						num2 = 14;
						continue;
					}
					num2 = 17;
					continue;
				case 1:
					goto IL_0172;
				case 2:
					goto IL_01EA;
				case 3:
					if (flag)
					{
						num2 = 19;
						continue;
					}
					goto IL_02C7;
				case 4:
					if (rectangle.Right + 1 == A_1)
					{
						num2 = 6;
						continue;
					}
					flag = true;
					num2 = 2;
					continue;
				case 5:
					goto IL_01EA;
				case 6:
					rectangle.Width++;
					num2 = 15;
					continue;
				case 7:
					goto IL_01EA;
				case 8:
					flag = false;
					num2 = 13;
					continue;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0172;
					default:
						if (false)
						{
						}
						if (rectangle.Left == A_1)
						{
							num2 = 20;
							continue;
						}
						goto IL_02A0;
					}
					break;
				case 10:
					num2 = 9;
					continue;
				case 11:
					rectangle.Height++;
					num2 = 7;
					continue;
				case 12:
					goto IL_01EA;
				case 13:
					if (rectangle.Left - 1 == A_1)
					{
						num2 = 1;
						continue;
					}
					num2 = 4;
					continue;
				case 14:
					rectangle.Height++;
					rectangle.Y--;
					num2 = 5;
					continue;
				case 15:
					goto IL_01EA;
				case 16:
					if (rectangle.Height == 0)
					{
						num2 = 8;
						continue;
					}
					goto IL_01EA;
				case 17:
					if (rectangle.Bottom + 1 == A_0)
					{
						num2 = 11;
						continue;
					}
					flag = true;
					num2 = 12;
					continue;
				case 18:
					goto IL_01EA;
				case 19:
					goto IL_0206;
				case 20:
					flag = false;
					num2 = 0;
					continue;
				case 21:
					if (rectangle.Width == 0)
					{
						num2 = 10;
						continue;
					}
					goto IL_02A0;
				case 22:
					rectangle = this.ᜀ(num - 1);
					if (true)
					{
					}
					num2 = 21;
					continue;
				case 23:
					if (num > 0)
					{
						num2 = 22;
						continue;
					}
					goto IL_01EA;
				}
				break;
				IL_0172:
				rectangle.Width++;
				rectangle.X--;
				num2 = 18;
				continue;
				IL_01EA:
				num2 = 3;
				continue;
				IL_02A0:
				num2 = 16;
			}
		}
		IL_0206:
		this.ᜀ.Add(sprᮐ.ᜀ(A_0, A_1));
		return;
		IL_02C7:
		this.ᜀ[num - 1] = rectangle;
	}

	// Token: 0x06003692 RID: 13970 RVA: 0x001EDA9C File Offset: 0x001ECA9C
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
		this.ᜀ.Clear();
	}

	// Token: 0x06003693 RID: 13971 RVA: 0x001EDAE4 File Offset: 0x001ECAE4
	public IXLSRange ᜀ(IWorksheet A_0)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			IXLSRanges ixlsranges;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00EF;
				case 1:
					goto IL_01AA;
				case 2:
					goto IL_00FE;
				case 3:
					goto IL_011A;
				case 4:
					goto IL_005D;
				case 6:
				{
					int count;
					if (count == 0)
					{
						goto IL_00E3;
					}
					num2 = 8;
					continue;
				}
				case 7:
					goto IL_00FE;
				case 8:
				{
					int count;
					if (count == 1)
					{
						num2 = 1;
						continue;
					}
					ixlsranges = ((XlsWorksheet)A_0).ᜮ();
					int num3 = 0;
					num2 = 7;
					continue;
				}
				case 9:
				{
					int count;
					int num3;
					if (num3 >= count)
					{
						num2 = 3;
						continue;
					}
					Rectangle rectangle = this.ᜀ(num3);
					((XlsRangesCollection)ixlsranges).Add(A_0.AllocatedRange[rectangle.Top, rectangle.Left, rectangle.Bottom, rectangle.Right]);
					num3++;
					num2 = 2;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					int count = this.ᜀ.Count;
					num2 = 6;
					continue;
				}
				}
				IL_00E3:
				num2 = 0;
				continue;
				IL_00FE:
				num2 = 9;
			}
			IL_005D:
			throw new ArgumentNullException(RecordTableEnumerator.b("㉁╃㑅ⵇ⑉㡋᥍㽏⁑㽓╕し㽙㥛⩝", num));
			IL_00EF:
			return null;
			IL_011A:
			if (true)
			{
			}
			return ixlsranges;
			IL_01AA:
			Rectangle rectangle2 = this.ᜀ(0);
			return A_0[rectangle2.Top, rectangle2.Left, rectangle2.Bottom, rectangle2.Right];
		}
		}
	}

	// Token: 0x06003694 RID: 13972 RVA: 0x001EDCA4 File Offset: 0x001ECCA4
	public static Rectangle ᜀ(int A_0, int A_1)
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
		return Rectangle.FromLTRB(A_1, A_0, A_1, A_0);
	}

	// Token: 0x04001842 RID: 6210
	private List<Rectangle> ᜀ = new List<Rectangle>();
}
