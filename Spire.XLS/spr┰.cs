using System;
using System.Collections.Generic;
using System.Drawing;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x02000308 RID: 776
internal class spr\u2530
{
	// Token: 0x06002FD3 RID: 12243 RVA: 0x001B3A20 File Offset: 0x001B2A20
	public spr\u2530()
		: this(new List<Rectangle>())
	{
	}

	// Token: 0x06002FD4 RID: 12244 RVA: 0x001B3A38 File Offset: 0x001B2A38
	public spr\u2530(List<Rectangle> A_0)
	{
		this.ᜁ = A_0;
	}

	// Token: 0x06002FD5 RID: 12245 RVA: 0x001B3A54 File Offset: 0x001B2A54
	public virtual List<Rectangle> ᜂ()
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

	// Token: 0x06002FD6 RID: 12246 RVA: 0x001B3A98 File Offset: 0x001B2A98
	public virtual void ᜀ(List<Rectangle> A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x06002FD7 RID: 12247 RVA: 0x001B3ADC File Offset: 0x001B2ADC
	public bool ᜁ(Rectangle[] A_0)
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
		return this.ᜀ(A_0, 0);
	}

	// Token: 0x06002FD8 RID: 12248 RVA: 0x001B3B20 File Offset: 0x001B2B20
	public bool ᜀ(Rectangle[] A_0, int A_1)
	{
		for (;;)
		{
			int num = 6;
			for (;;)
			{
				int num2;
				int num3;
				switch (num)
				{
				case 0:
					return true;
				case 1:
					if (true)
					{
					}
					A_1 = 0;
					num = 10;
					continue;
				case 2:
					return true;
				case 3:
					goto IL_00DC;
				case 4:
					if (!this.ᜀ(A_0[num2], A_1))
					{
						num = 11;
						continue;
					}
					num2++;
					num = 12;
					continue;
				case 5:
					if (num2 >= num3)
					{
						num = 3;
						continue;
					}
					num = 4;
					continue;
				case 7:
					if (A_1 < 0)
					{
						num = 1;
						continue;
					}
					goto IL_0053;
				case 8:
					goto IL_00C2;
				case 9:
					if (num3 == 0)
					{
						num = 0;
						continue;
					}
					num = 7;
					continue;
				case 10:
					goto IL_0053;
				case 11:
					return false;
				case 12:
					goto IL_00C2;
				}
				if (A_0 == null)
				{
					num = 2;
					continue;
				}
				num3 = A_0.Length;
				num = 9;
				continue;
				IL_0053:
				num2 = 0;
				num = 8;
				continue;
				IL_00C2:
				num = 5;
			}
			IL_00DC:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0130;
			}
		}
		return true;
		IL_0130:
		if (false)
		{
		}
		return true;
	}

	// Token: 0x06002FD9 RID: 12249 RVA: 0x001B3C64 File Offset: 0x001B2C64
	public bool ᜂ(IList<Rectangle> A_0)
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
		return this.ᜀ(A_0, 0);
	}

	// Token: 0x06002FDA RID: 12250 RVA: 0x001B3CA8 File Offset: 0x001B2CA8
	public bool ᜀ(IList<Rectangle> A_0, int A_1)
	{
		int num = 8;
		for (;;)
		{
			int count;
			int num2;
			switch (num)
			{
			case 0:
				if (count == 0)
				{
					goto IL_0098;
				}
				num = 6;
				continue;
			case 1:
				goto IL_0053;
			case 2:
				return true;
			case 3:
				return true;
			case 4:
				return false;
			case 5:
				if (!this.ᜀ(A_0[num2], A_1))
				{
					num = 4;
					continue;
				}
				num2++;
				num = 12;
				continue;
			case 6:
				if (A_1 < 0)
				{
					num = 7;
					continue;
				}
				goto IL_0053;
			case 7:
				A_1 = 0;
				num = 1;
				continue;
			case 9:
				return true;
			case 10:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0098;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					goto IL_00F0;
				}
				break;
			case 11:
				if (num2 >= count)
				{
					num = 9;
					continue;
				}
				num = 5;
				continue;
			case 12:
				goto IL_00F0;
			}
			if (A_0 == null)
			{
				num = 3;
				continue;
			}
			count = A_0.Count;
			num = 0;
			continue;
			IL_0053:
			num2 = 0;
			num = 10;
			continue;
			IL_0098:
			num = 2;
			continue;
			IL_00F0:
			num = 11;
		}
		return true;
	}

	// Token: 0x06002FDB RID: 12251 RVA: 0x001B3DF8 File Offset: 0x001B2DF8
	public bool ᜃ(Rectangle A_0)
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
		return this.ᜀ(A_0, 0);
	}

	// Token: 0x06002FDC RID: 12252 RVA: 0x001B3E3C File Offset: 0x001B2E3C
	public bool ᜀ(Rectangle A_0, int A_1)
	{
		switch (0)
		{
		default:
		{
			int num;
			IList<Rectangle> list2;
			for (;;)
			{
				IL_002F:
				List<Rectangle> list = this.ᜂ();
				num = A_1;
				int count = list.Count;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00B3:
					num2 = 5;
					break;
				case 1:
					goto IL_005F;
				default:
					goto IL_005F;
				}
				for (;;)
				{
					IL_0010:
					switch (num2)
					{
					case 0:
						if (list2 != null)
						{
							goto IL_00B3;
						}
						num++;
						num2 = 2;
						continue;
					case 1:
						goto IL_00C1;
					case 2:
						goto IL_00C1;
					case 3:
					{
						if (num >= count)
						{
							num2 = 4;
							continue;
						}
						if (true)
						{
						}
						Rectangle rectangle = list[num];
						list2 = this.ᜀ(A_0, rectangle);
						num2 = 0;
						continue;
					}
					case 4:
						return false;
					case 5:
						goto IL_00BF;
					}
					goto IL_002F;
					IL_00C1:
					num2 = 3;
				}
				IL_005F:
				if (false)
				{
				}
				num2 = 1;
				goto IL_0010;
			}
			IL_00BF:
			return this.ᜀ(list2, num);
		}
		}
	}

	// Token: 0x06002FDD RID: 12253 RVA: 0x001B3F2C File Offset: 0x001B2F2C
	public int ᜅ(Rectangle A_0)
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				List<Rectangle> list = this.ᜂ();
				num = 0;
				int num2 = 0;
				int count = list.Count;
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						if (num2 >= count)
						{
							num3 = 3;
							continue;
						}
						Rectangle rectangle = list[num2];
						IList<Rectangle> list2 = this.ᜀ(A_0, rectangle);
						num3 = 1;
						continue;
					}
					case 1:
					{
						IL_00BF:
						IList<Rectangle> list2;
						if (list2 != null)
						{
							num3 = 4;
							continue;
						}
						goto IL_0062;
					}
					case 2:
						if (true)
						{
						}
						goto IL_00D1;
					case 3:
						return num;
					case 4:
						num++;
						num3 = 6;
						continue;
					case 5:
						goto IL_00D1;
					case 6:
						goto IL_0062;
					}
					break;
					IL_0062:
					num2++;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00BF;
					default:
						if (false)
						{
						}
						num3 = 5;
						continue;
					}
					IL_00D1:
					num3 = 0;
				}
			}
			return num;
		}
		}
	}

	// Token: 0x06002FDE RID: 12254 RVA: 0x001B402C File Offset: 0x001B302C
	public void ᜃ(IList<Rectangle> A_0)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 1:
				goto IL_008C;
			case 2:
				goto IL_008C;
			case 4:
				return;
			case 5:
			{
				int num2;
				int count;
				if (num2 >= count)
				{
					num = 0;
					continue;
				}
				Rectangle rectangle = A_0[num2];
				this.ᜄ(rectangle);
				num2++;
				num = 2;
				continue;
			}
			}
			if (A_0 != null)
			{
				int num2 = 0;
				int count = A_0.Count;
				num = 1;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
				if (false)
				{
				}
				num = 4;
				continue;
			}
			IL_008C:
			if (true)
			{
			}
			num = 5;
		}
	}

	// Token: 0x06002FDF RID: 12255 RVA: 0x001B40EC File Offset: 0x001B30EC
	public void ᜄ(IList<Rectangle> A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 1:
				goto IL_0094;
			case 2:
				if (true)
				{
				}
				break;
			case 3:
				return;
			case 4:
			{
				int num2;
				int count;
				if (num2 >= count)
				{
					num = 0;
					continue;
				}
				Rectangle rectangle = A_0[num2];
				this.ᜄ(rectangle);
				num2++;
				num = 1;
				continue;
			}
			case 5:
				goto IL_0094;
			}
			if (A_0 != null)
			{
				int num2 = 0;
				int count = A_0.Count;
				num = 5;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
				if (false)
				{
				}
				num = 3;
				continue;
			}
			IL_0094:
			num = 4;
		}
	}

	// Token: 0x06002FE0 RID: 12256 RVA: 0x001B41AC File Offset: 0x001B31AC
	public void ᜀ(IXLSRange A_0)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			for (;;)
			{
				int num3;
				int num4;
				Rectangle[] rectangles;
				switch (num2)
				{
				case 0:
					if (num3 >= num4)
					{
						num2 = 1;
						continue;
					}
					this.ᜄ(rectangles[num3]);
					num3++;
					num2 = 3;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0095;
					default:
						goto IL_00E7;
					}
					break;
				case 2:
					goto IL_004D;
				case 3:
					goto IL_00AB;
				case 5:
					goto IL_0095;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				ICombinedRange combinedRange = (ICombinedRange)A_0;
				rectangles = combinedRange.GetRectangles();
				num3 = 0;
				num4 = rectangles.Length;
				num2 = 5;
				continue;
				IL_00AB:
				num2 = 0;
				continue;
				IL_0095:
				goto IL_00AB;
			}
			IL_004D:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䨷嬹刻夽┿", num));
			IL_00E7:
			if (false)
			{
			}
			return;
		}
		}
	}

	// Token: 0x06002FE1 RID: 12257 RVA: 0x001B42A8 File Offset: 0x001B32A8
	public void ᜄ(Rectangle A_0)
	{
		switch (0)
		{
		default:
		{
			List<Rectangle> list;
			int num3;
			Rectangle rectangle2;
			for (;;)
			{
				list = this.ᜂ();
				int num = 0;
				int count = list.Count;
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						Rectangle rectangle;
						if (this.ᜀ(ref rectangle, list[num + 1]))
						{
							num2 = 11;
							continue;
						}
						goto IL_0183;
					}
					case 1:
						goto IL_01A0;
					case 2:
					{
						int count2;
						if (num3 >= count2)
						{
							num2 = 4;
							continue;
						}
						rectangle2 = list[num3];
						num2 = 13;
						continue;
					}
					case 3:
						if (rectangle2.Contains(A_0))
						{
							num2 = 12;
							continue;
						}
						num3++;
						goto IL_00F9;
					case 4:
						goto IL_0168;
					case 5:
						goto IL_0147;
					case 6:
						goto IL_01A0;
					case 7:
						goto IL_0147;
					case 8:
					{
						num3 = 0;
						int count2 = list.Count;
						num2 = 5;
						continue;
					}
					case 9:
						goto IL_0183;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00F9;
						default:
						{
							if (false)
							{
							}
							if (num >= count / 2)
							{
								num2 = 8;
								continue;
							}
							Rectangle rectangle = list[num];
							num2 = 0;
							continue;
						}
						}
						break;
					case 11:
					{
						list.RemoveAt(num);
						list.RemoveAt(num);
						Rectangle rectangle;
						list.Insert(num, rectangle);
						num2 = 9;
						continue;
					}
					case 12:
						return;
					case 13:
						if (true)
						{
						}
						if (this.ᜀ(ref rectangle2, A_0))
						{
							num2 = 14;
							continue;
						}
						num2 = 3;
						continue;
					case 14:
						goto IL_00C7;
					}
					break;
					IL_00F9:
					num2 = 7;
					continue;
					IL_0147:
					num2 = 2;
					continue;
					IL_0183:
					num += 2;
					num2 = 1;
					continue;
					IL_01A0:
					num2 = 10;
				}
			}
			return;
			IL_00C7:
			list[num3] = rectangle2;
			return;
			IL_0168:
			list.Add(A_0);
			return;
		}
		}
	}

	// Token: 0x06002FE2 RID: 12258 RVA: 0x001B449C File Offset: 0x001B349C
	internal spr\u2530 ᜀ(Rectangle A_0, bool A_1, int A_2, int A_3)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u2530 spr_u = new spr\u2530();
				int num = 0;
				int count = this.ᜁ.Count;
				int num2 = 8;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						Rectangle rectangle;
						int num3 = Math.Max(rectangle.X, A_0.X);
						int num4 = Math.Max(rectangle.Y, A_0.Y);
						int num5 = Math.Min(rectangle.Right, A_0.Right);
						int num6 = Math.Min(rectangle.Bottom, A_0.Bottom);
						Rectangle rectangle2 = Rectangle.FromLTRB(num3, num4, num5, num6);
						rectangle2.Offset(A_3, A_2);
						spr_u.ᜄ(rectangle2);
						num2 = 2;
						continue;
					}
					case 1:
						goto IL_018F;
					case 2:
						goto IL_01D1;
					case 3:
						this.ᜂ(A_0);
						num2 = 11;
						continue;
					case 4:
						if (num < count)
						{
							Rectangle rectangle = this.ᜁ[num];
							num2 = 9;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return spr_u;
						default:
							if (false)
							{
							}
							num2 = 6;
							continue;
						}
						break;
					case 5:
						if (spr_u.ᜁ.Count <= 0)
						{
							num2 = 1;
							continue;
						}
						return spr_u;
					case 6:
						num2 = 10;
						continue;
					case 7:
						goto IL_0191;
					case 8:
						goto IL_0191;
					case 9:
					{
						Rectangle rectangle;
						if (UtilityMethods.ᜀ(rectangle, A_0))
						{
							num2 = 0;
							continue;
						}
						goto IL_01D1;
					}
					case 10:
						if (A_1)
						{
							if (true)
							{
							}
							num2 = 3;
							continue;
						}
						goto IL_0169;
					case 11:
						goto IL_0169;
					}
					break;
					IL_0169:
					num2 = 5;
					continue;
					IL_0191:
					num2 = 4;
					continue;
					IL_01D1:
					num++;
					num2 = 7;
				}
			}
			IL_018F:
			return null;
		}
	}

	// Token: 0x06002FE3 RID: 12259 RVA: 0x001B4690 File Offset: 0x001B3690
	public void ᜃ()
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
		this.ᜁ.Clear();
	}

	// Token: 0x06002FE4 RID: 12260 RVA: 0x001B46D8 File Offset: 0x001B36D8
	private bool ᜀ(ref Rectangle A_0, Rectangle A_1)
	{
		int num = 21;
		bool flag;
		for (;;)
		{
			bool flag2;
			bool flag3;
			bool flag4;
			bool flag5;
			switch (num)
			{
			case 0:
				num = 15;
				continue;
			case 1:
				num = 16;
				continue;
			case 2:
				goto IL_0298;
			case 3:
				A_0.X = A_1.Left;
				flag = true;
				num = 19;
				continue;
			case 4:
				if (A_0.Top != A_1.Bottom + 1)
				{
					goto IL_0298;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0173;
				default:
					if (false)
					{
					}
					num = 27;
					continue;
				}
				break;
			case 5:
				if (A_1.Right == A_0.Left - 1)
				{
					num = 8;
					continue;
				}
				num = 9;
				continue;
			case 6:
				return flag;
			case 7:
				flag2 = false;
				goto IL_02C3;
			case 8:
				A_0.Width = A_0.Left - A_1.Right + A_0.Width + A_1.Width;
				A_0.X = A_1.X;
				flag = true;
				num = 6;
				continue;
			case 9:
				if (A_0.Left == A_1.Right + 1)
				{
					num = 3;
					continue;
				}
				return flag;
			case 10:
				num = 17;
				continue;
			case 11:
				goto IL_0298;
			case 12:
				flag3 = false;
				goto IL_0393;
			case 13:
				flag3 = A_0.Bottom == A_1.Bottom;
				goto IL_0393;
			case 14:
				if (A_1.Bottom == A_0.Top - 1)
				{
					num = 25;
					continue;
				}
				num = 4;
				continue;
			case 15:
				if (A_0.Right == A_1.Left - 1)
				{
					num = 23;
					continue;
				}
				num = 5;
				continue;
			case 16:
				flag2 = A_0.Right == A_1.Right;
				goto IL_02C3;
			case 17:
				if (A_0.Bottom == A_1.Top - 1)
				{
					num = 24;
					continue;
				}
				num = 14;
				continue;
			case 18:
				return flag;
			case 19:
				return flag;
			case 20:
				if (flag4)
				{
					num = 0;
					continue;
				}
				return flag;
			case 22:
				if (!flag)
				{
					num = 28;
					continue;
				}
				return flag;
			case 23:
				goto IL_0173;
			case 24:
				A_0.Height = A_1.Bottom - A_0.Top;
				flag = true;
				num = 2;
				continue;
			case 25:
				A_0.Height = A_0.Top - A_1.Bottom + A_0.Height + A_1.Height;
				A_0.Y = A_1.Y;
				flag = true;
				num = 31;
				continue;
			case 26:
				if (A_0.Top == A_1.Top)
				{
					num = 29;
					continue;
				}
				num = 12;
				continue;
			case 27:
				A_0.Y = A_1.Top;
				flag = true;
				num = 11;
				continue;
			case 28:
				num = 26;
				continue;
			case 29:
				num = 13;
				continue;
			case 30:
				if (flag5)
				{
					num = 10;
					continue;
				}
				goto IL_0298;
			case 31:
				goto IL_0298;
			}
			if (true)
			{
			}
			if (A_0.Left == A_1.Left)
			{
				num = 1;
				continue;
			}
			num = 7;
			continue;
			IL_0173:
			A_0.Width = A_1.Right - A_0.Left;
			flag = true;
			num = 18;
			continue;
			IL_0298:
			num = 22;
			continue;
			IL_02C3:
			flag5 = flag2;
			flag = false;
			num = 30;
			continue;
			IL_0393:
			flag4 = flag3;
			num = 20;
		}
		return flag;
	}

	// Token: 0x06002FE5 RID: 12261 RVA: 0x001B4AD8 File Offset: 0x001B3AD8
	public void ᜀ(Rectangle[] A_0)
	{
		int num = 5;
		for (;;)
		{
			int num2;
			int num3;
			switch (num)
			{
			case 0:
			{
				if (true)
				{
				}
				if (num2 >= num3)
				{
					num = 1;
					continue;
				}
				Rectangle rectangle = A_0[num2];
				this.ᜂ(rectangle);
				num2++;
				num = 2;
				continue;
			}
			case 1:
				return;
			case 2:
				goto IL_0085;
			case 3:
				goto IL_0085;
			case 4:
				return;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0047;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			}
			goto IL_0044;
			IL_0047:
			num = 4;
			continue;
			IL_0085:
			num = 0;
			continue;
			IL_0044:
			if (A_0 == null)
			{
				goto IL_0047;
			}
			num3 = A_0.Length;
			num2 = 0;
			num = 3;
		}
	}

	// Token: 0x06002FE6 RID: 12262 RVA: 0x001B4B98 File Offset: 0x001B3B98
	internal spr\u2530 ᜀ()
	{
		spr\u2530 spr_u;
		for (;;)
		{
			for (;;)
			{
				spr_u = (spr\u2530)base.MemberwiseClone();
				spr_u.ᜁ = new List<Rectangle>();
				int num = 0;
				int count = this.ᜁ.Count;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (true)
					{
					}
					if (false)
					{
					}
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0075;
						case 1:
							goto IL_0075;
						case 2:
							if (num >= count)
							{
								num2 = 3;
								continue;
							}
							spr_u.ᜁ.Add(this.ᜁ[num]);
							num++;
							num2 = 0;
							continue;
						case 3:
							return spr_u;
						}
						break;
						IL_0075:
						num2 = 2;
					}
					break;
				}
				}
			}
		}
		return spr_u;
	}

	// Token: 0x06002FE7 RID: 12263 RVA: 0x001B4C5C File Offset: 0x001B3C5C
	private int ᜂ(Rectangle A_0)
	{
		switch (0)
		{
		default:
		{
			int num2;
			for (;;)
			{
				List<Rectangle> list = this.ᜂ();
				int num = 0;
				int count = list.Count;
				List<Rectangle> list2 = null;
				num2 = count;
				int num3 = 0;
				int num4 = 1;
				for (;;)
				{
					switch (num4)
					{
					case 0:
					{
						IList<Rectangle> list3;
						if (list3 != null)
						{
							num4 = 6;
							continue;
						}
						goto IL_00A6;
					}
					case 1:
						goto IL_01E4;
					case 2:
					{
						if (list2 == null)
						{
							num4 = 5;
							continue;
						}
						IList<Rectangle> list3;
						list2.AddRange(list3);
						num4 = 7;
						continue;
					}
					case 3:
						goto IL_0123;
					case 4:
						if (list2 != null)
						{
							num4 = 15;
							continue;
						}
						goto IL_0223;
					case 5:
					{
						IList<Rectangle> list3;
						list2 = new List<Rectangle>(list3);
						num4 = 9;
						continue;
					}
					case 6:
						num4 = 2;
						continue;
					case 7:
						goto IL_00A6;
					case 8:
					{
						IL_0172:
						int num5 = num2 - 1;
						Rectangle rectangle = list[num5];
						list[num5] = list[num3];
						list[num3] = rectangle;
						num++;
						num2--;
						num3--;
						Rectangle rectangle2;
						IList<Rectangle> list3 = this.ᜀ(rectangle2, A_0);
						num4 = 0;
						continue;
					}
					case 9:
						goto IL_00A6;
					case 10:
					{
						Rectangle rectangle2;
						if (UtilityMethods.ᜀ(rectangle2, A_0))
						{
							num4 = 8;
							continue;
						}
						goto IL_00A6;
					}
					case 11:
					{
						if (num3 >= num2)
						{
							num4 = 17;
							continue;
						}
						Rectangle rectangle2 = list[num3];
						num4 = 10;
						continue;
					}
					case 12:
						goto IL_01E4;
					case 13:
						list.RemoveRange(count - num, num);
						num4 = 3;
						continue;
					case 14:
						if (num > 0)
						{
							num4 = 13;
							continue;
						}
						goto IL_0123;
					case 15:
						this.ᜄ(list2);
						num4 = 16;
						continue;
					case 16:
						goto IL_0223;
					case 17:
						num4 = 14;
						continue;
					}
					break;
					IL_00A6:
					num3++;
					num4 = 12;
					continue;
					IL_0123:
					num4 = 4;
					continue;
					IL_0223:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0172;
					default:
						goto IL_0239;
					}
					IL_01E4:
					num4 = 11;
				}
			}
			IL_0239:
			if (false)
			{
			}
			if (true)
			{
			}
			return num2;
		}
		}
	}

	// Token: 0x06002FE8 RID: 12264 RVA: 0x001B4EB4 File Offset: 0x001B3EB4
	private IList<Rectangle> ᜀ(Rectangle A_0, Rectangle A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 12;
			List<Rectangle> list;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0.Left < A_1.Left)
					{
						num = 6;
						continue;
					}
					goto IL_0084;
				case 1:
				{
					Rectangle rectangle = Rectangle.FromLTRB(A_1.Right + 1, A_1.Top, A_0.Right, A_1.Bottom);
					list.Add(rectangle);
					num = 9;
					continue;
				}
				case 2:
					goto IL_0084;
				case 3:
				{
					Rectangle rectangle2 = Rectangle.FromLTRB(A_0.Left, A_0.Top, A_0.Right, A_1.Top - 1);
					list.Add(rectangle2);
					num = 10;
					continue;
				}
				case 4:
				{
					Rectangle rectangle3 = Rectangle.FromLTRB(A_0.Left, A_1.Bottom + 1, A_0.Right, A_0.Bottom);
					list.Add(rectangle3);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0222;
					default:
						if (false)
						{
						}
						num = 11;
						continue;
					}
					break;
				}
				case 5:
					if (A_0.Bottom > A_1.Bottom)
					{
						num = 4;
						continue;
					}
					goto IL_00AE;
				case 6:
				{
					Rectangle rectangle4 = Rectangle.FromLTRB(A_0.Left, A_1.Top, A_1.Left - 1, A_1.Bottom);
					list.Add(rectangle4);
					num = 2;
					continue;
				}
				case 7:
					A_1.Intersect(A_0);
					list = new List<Rectangle>(4);
					num = 8;
					continue;
				case 8:
					if (A_0.Top < A_1.Top)
					{
						num = 3;
						continue;
					}
					goto IL_0227;
				case 9:
					return list;
				case 10:
					goto IL_0227;
				case 11:
					goto IL_0222;
				case 13:
					if (A_0.Right > A_1.Right)
					{
						num = 1;
						continue;
					}
					return list;
				}
				if (UtilityMethods.ᜀ(A_1, A_0))
				{
					if (true)
					{
					}
					num = 7;
					continue;
				}
				goto IL_0257;
				IL_0084:
				num = 13;
				continue;
				IL_00AE:
				num = 0;
				continue;
				IL_0222:
				goto IL_00AE;
				IL_0227:
				num = 5;
			}
			return list;
			IL_0257:
			return null;
		}
		}
	}

	// Token: 0x06002FE9 RID: 12265 RVA: 0x001B511C File Offset: 0x001B411C
	public void ᜄ()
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
		this.ᜀ(new spr\u2530.ᜁ(this.ᜁ), new spr\u2530.ᜁ(this.ᜀ), new spr\u2530.ᜀ(this.ᜁ));
		this.ᜀ(new spr\u2530.ᜁ(this.ᜀ), new spr\u2530.ᜁ(this.ᜁ), new spr\u2530.ᜀ(this.ᜀ));
	}

	// Token: 0x06002FEA RID: 12266 RVA: 0x001B51AC File Offset: 0x001B41AC
	private void ᜀ(spr\u2530.ᜁ A_0, spr\u2530.ᜁ A_1, spr\u2530.ᜀ A_2)
	{
		for (;;)
		{
			IL_0000:
			int num = 0;
			for (;;)
			{
				int num2;
				int num3;
				switch (num)
				{
				case 1:
					return;
				case 2:
					if (true)
					{
					}
					num2 = this.ᜁ.Count;
					num = 4;
					continue;
				case 3:
					if (num3 != num2)
					{
						goto IL_003F;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				case 4:
					goto IL_003F;
				}
				if (this.ᜁ.Count > 1)
				{
					num = 2;
					continue;
				}
				return;
				IL_003F:
				num3 = num2;
				SortedDictionary<int, SortedList<int, Rectangle>> sortedDictionary = this.ᜀ(A_0, A_1);
				this.ᜃ();
				this.ᜀ(sortedDictionary, A_2);
				num2 = this.ᜁ.Count;
				num = 3;
			}
		}
	}

	// Token: 0x06002FEB RID: 12267 RVA: 0x001B5280 File Offset: 0x001B4280
	private void ᜀ(SortedDictionary<int, SortedList<int, Rectangle>> A_0, spr\u2530.ᜀ A_1)
	{
		for (;;)
		{
			if (true)
			{
			}
			switch (0)
			{
			default:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				goto Block_0;
			}
		}
		Block_0:
		if (false)
		{
		}
		using (SortedDictionary<int, SortedList<int, Rectangle>>.KeyCollection.Enumerator enumerator = A_0.Keys.GetEnumerator())
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					int num2;
					int count;
					if (num2 >= count)
					{
						num = 7;
						continue;
					}
					IList<Rectangle> list;
					this.ᜄ(list[num2]);
					num2++;
					num = 1;
					continue;
				}
				case 1:
					goto IL_00EC;
				case 2:
					goto IL_0116;
				case 4:
					goto IL_00EC;
				case 5:
				{
					if (!enumerator.MoveNext())
					{
						num = 6;
						continue;
					}
					int num3 = enumerator.Current;
					IList<Rectangle> list = A_0[num3].Values;
					list = A_1(list);
					int num2 = 0;
					int count = list.Count;
					num = 4;
					continue;
				}
				case 6:
					num = 2;
					continue;
				}
				IL_00B0:
				num = 5;
				continue;
				goto IL_00B0;
				IL_00EC:
				num = 0;
			}
			IL_0116:;
		}
	}

	// Token: 0x06002FEC RID: 12268 RVA: 0x001B53C4 File Offset: 0x001B43C4
	private int ᜁ(Rectangle A_0)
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
		return A_0.Top;
	}

	// Token: 0x06002FED RID: 12269 RVA: 0x001B5408 File Offset: 0x001B4408
	private int ᜀ(Rectangle A_0)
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
		return A_0.Left;
	}

	// Token: 0x06002FEE RID: 12270 RVA: 0x001B544C File Offset: 0x001B444C
	private SortedDictionary<int, SortedList<int, Rectangle>> ᜀ(spr\u2530.ᜁ A_0, spr\u2530.ᜁ A_1)
	{
		switch (0)
		{
		default:
		{
			SortedDictionary<int, SortedList<int, Rectangle>> sortedDictionary;
			for (;;)
			{
				sortedDictionary = new SortedDictionary<int, SortedList<int, Rectangle>>();
				int num = 0;
				int count = this.ᜁ.Count;
				int num2 = 5;
				for (;;)
				{
					SortedList<int, Rectangle> sortedList;
					Rectangle rectangle;
					switch (num2)
					{
					case 0:
						goto IL_0055;
					case 1:
						goto IL_00F4;
					case 2:
						return sortedDictionary;
					case 3:
					{
						int num3;
						if (!sortedDictionary.TryGetValue(num3, out sortedList))
						{
							num2 = 4;
							continue;
						}
						goto IL_0055;
					}
					case 4:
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
							sortedList = new SortedList<int, Rectangle>();
							int num3;
							sortedDictionary.Add(num3, sortedList);
							num2 = 0;
							continue;
						}
						}
						break;
					case 5:
						goto IL_00F4;
					case 6:
					{
						if (true)
						{
						}
						if (num >= count)
						{
							num2 = 2;
							continue;
						}
						rectangle = this.ᜁ[num];
						int num3 = A_0(rectangle);
						num2 = 3;
						continue;
					}
					}
					break;
					IL_0055:
					sortedList.Add(A_1(rectangle), rectangle);
					num++;
					num2 = 1;
					continue;
					IL_00F4:
					num2 = 6;
				}
			}
			return sortedDictionary;
		}
		}
	}

	// Token: 0x06002FEF RID: 12271 RVA: 0x001B5574 File Offset: 0x001B4574
	private IList<Rectangle> ᜁ(IList<Rectangle> A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_020F:
			num = 11;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				num = 6;
				break;
			}
			break;
		}
		for (;;)
		{
			Rectangle rectangle2;
			List<Rectangle> list;
			int num3;
			switch (num)
			{
			case 0:
				goto IL_020F;
			case 1:
				goto IL_00DA;
			case 2:
			{
				Rectangle rectangle = Rectangle.FromLTRB(rectangle.Left, rectangle.Top, rectangle2.Right, rectangle.Bottom);
				int num2;
				list[num2] = rectangle;
				num = 1;
				continue;
			}
			case 3:
				num = 5;
				continue;
			case 4:
				goto IL_014B;
			case 5:
			{
				if (A_0.Count == 0)
				{
					num = 10;
					continue;
				}
				list = new List<Rectangle>();
				list.Add(A_0[0]);
				num3 = 1;
				int count = A_0.Count;
				num = 14;
				continue;
			}
			case 7:
				num = 9;
				continue;
			case 8:
			{
				int count;
				if (num3 >= count)
				{
					num = 13;
					continue;
				}
				int num2 = list.Count - 1;
				Rectangle rectangle = list[num2];
				rectangle2 = A_0[num3];
				num = 12;
				continue;
			}
			case 9:
			{
				Rectangle rectangle;
				if (rectangle.Bottom == rectangle2.Bottom)
				{
					num = 0;
					continue;
				}
				goto IL_008A;
			}
			case 10:
				goto IL_010F;
			case 11:
			{
				Rectangle rectangle;
				if (rectangle.Right + 1 == rectangle2.Left)
				{
					num = 2;
					continue;
				}
				goto IL_008A;
			}
			case 12:
			{
				Rectangle rectangle;
				if (rectangle.Top == rectangle2.Top)
				{
					num = 7;
					continue;
				}
				goto IL_008A;
			}
			case 13:
				return list;
			case 14:
				goto IL_014B;
			case 15:
				goto IL_00DA;
			}
			if (A_0 != null)
			{
				num = 3;
				continue;
			}
			break;
			IL_008A:
			list.Add(rectangle2);
			if (true)
			{
			}
			num = 15;
			continue;
			IL_00DA:
			num3++;
			num = 4;
			continue;
			IL_014B:
			num = 8;
		}
		return A_0;
		IL_010F:
		return A_0;
	}

	// Token: 0x06002FF0 RID: 12272 RVA: 0x001B5798 File Offset: 0x001B4798
	private IList<Rectangle> ᜀ(IList<Rectangle> A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_020F:
			num = 10;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				num = 14;
				break;
			}
			break;
		}
		for (;;)
		{
			Rectangle rectangle2;
			List<Rectangle> list;
			int num3;
			switch (num)
			{
			case 0:
			{
				Rectangle rectangle = Rectangle.FromLTRB(rectangle.Left, rectangle.Top, rectangle2.Right, rectangle2.Bottom);
				int num2;
				list[num2] = rectangle;
				num = 2;
				continue;
			}
			case 1:
			{
				Rectangle rectangle;
				if (rectangle.Right == rectangle2.Right)
				{
					num = 7;
					continue;
				}
				goto IL_008A;
			}
			case 2:
				goto IL_00D2;
			case 3:
				goto IL_00D2;
			case 4:
				return list;
			case 5:
				goto IL_0143;
			case 6:
			{
				Rectangle rectangle;
				if (rectangle.Left == rectangle2.Left)
				{
					num = 9;
					continue;
				}
				goto IL_008A;
			}
			case 7:
				goto IL_020F;
			case 8:
				goto IL_0107;
			case 9:
				num = 1;
				continue;
			case 10:
			{
				Rectangle rectangle;
				if (rectangle.Bottom + 1 == rectangle2.Top)
				{
					num = 0;
					continue;
				}
				goto IL_008A;
			}
			case 11:
			{
				if (A_0.Count == 0)
				{
					num = 8;
					continue;
				}
				list = new List<Rectangle>();
				list.Add(A_0[0]);
				num3 = 1;
				int count = A_0.Count;
				num = 5;
				continue;
			}
			case 12:
				num = 11;
				continue;
			case 13:
			{
				int count;
				if (num3 >= count)
				{
					num = 4;
					continue;
				}
				if (true)
				{
				}
				int num2 = list.Count - 1;
				Rectangle rectangle = list[num2];
				rectangle2 = A_0[num3];
				num = 6;
				continue;
			}
			case 15:
				goto IL_0143;
			}
			if (A_0 != null)
			{
				num = 12;
				continue;
			}
			break;
			IL_008A:
			list.Add(rectangle2);
			num = 3;
			continue;
			IL_00D2:
			num3++;
			num = 15;
			continue;
			IL_0143:
			num = 13;
		}
		return A_0;
		IL_0107:
		return A_0;
	}

	// Token: 0x06002FF1 RID: 12273 RVA: 0x001B59BC File Offset: 0x001B49BC
	internal void ᜀ(int A_0, int A_1, XlsWorkbook A_2)
	{
		Rectangle rectangle;
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0221:
			rectangle.X = A_2.MaxColumnCount - 1;
			num = 7;
			break;
		default:
			if (false)
			{
			}
			goto IL_0064;
		}
		int num2;
		int count;
		for (;;)
		{
			IL_001E:
			switch (num)
			{
			case 0:
				if (num2 >= count)
				{
					num = 2;
					continue;
				}
				rectangle = this.ᜁ[num2];
				rectangle.Offset(A_1, A_0);
				num = 14;
				continue;
			case 1:
				if (rectangle.Right >= A_2.MaxColumnCount)
				{
					num = 8;
					continue;
				}
				goto IL_00F2;
			case 2:
				return;
			case 3:
				if (rectangle.X >= A_2.MaxColumnCount)
				{
					num = 6;
					continue;
				}
				goto IL_0153;
			case 4:
				goto IL_01F9;
			case 5:
				if (true)
				{
				}
				if (rectangle.Bottom >= A_2.MaxRowCount)
				{
					num = 11;
					continue;
				}
				goto IL_01F9;
			case 6:
				goto IL_0221;
			case 7:
				goto IL_0153;
			case 8:
				rectangle.Width -= rectangle.Right - A_2.MaxColumnCount + 1;
				num = 15;
				continue;
			case 9:
				rectangle.Y = A_2.MaxRowCount - 1;
				num = 13;
				continue;
			case 10:
				goto IL_017D;
			case 11:
				rectangle.Height -= rectangle.Bottom - A_2.MaxRowCount + 1;
				num = 4;
				continue;
			case 12:
				goto IL_017D;
			case 13:
				goto IL_01CA;
			case 14:
				if (rectangle.Y >= A_2.MaxRowCount)
				{
					num = 9;
					continue;
				}
				goto IL_01CA;
			case 15:
				goto IL_00F2;
			}
			goto IL_0064;
			IL_00F2:
			this.ᜁ[num2] = rectangle;
			num2++;
			num = 12;
			continue;
			IL_0153:
			num = 1;
			continue;
			IL_017D:
			num = 0;
			continue;
			IL_01CA:
			num = 5;
			continue;
			IL_01F9:
			num = 3;
		}
		return;
		IL_0064:
		num2 = 0;
		count = this.ᜁ.Count;
		num = 10;
		goto IL_001E;
	}

	// Token: 0x06002FF2 RID: 12274 RVA: 0x001B5BF0 File Offset: 0x001B4BF0
	public void ᜀ(int A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 2:
				this.ᜁ.RemoveRange(A_0, this.ᜁ.Count - A_0);
				num = 0;
				continue;
			}
			if (this.ᜁ.Count <= A_0)
			{
				break;
			}
			num = 2;
		}
	}

	// Token: 0x04001559 RID: 5465
	private const int ᜀ = 4;

	// Token: 0x0400155A RID: 5466
	private List<Rectangle> ᜁ;

	// Token: 0x02000309 RID: 777
	// (Invoke) Token: 0x06002FF4 RID: 12276
	private delegate int ᜁ(Rectangle A_0);

	// Token: 0x0200030A RID: 778
	// (Invoke) Token: 0x06002FF8 RID: 12280
	private delegate IList<Rectangle> ᜀ(IList<Rectangle> A_0);
}
