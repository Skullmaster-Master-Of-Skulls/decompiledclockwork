using System;
using System.Drawing;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020004C5 RID: 1221
internal class sprṪ : spr\u2374
{
	// Token: 0x06004B2A RID: 19242 RVA: 0x002DB30C File Offset: 0x002DA30C
	public sprṪ(object[][] A_0, Type[] A_1, OrderBy[] A_2, Color[] A_3)
		: base(A_0, A_1, A_2, A_3)
	{
	}

	// Token: 0x06004B2B RID: 19243 RVA: 0x002DB324 File Offset: 0x002DA324
	public override void ᜄ(int A_0, int A_1, int A_2)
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
		this.ᜁ(A_0, A_1, A_2);
	}

	// Token: 0x06004B2C RID: 19244 RVA: 0x002DB368 File Offset: 0x002DA368
	public new void ᜁ(int A_0, int A_1, int A_2)
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0140;
			case 1:
				num = 6;
				continue;
			case 2:
				goto IL_0164;
			case 3:
				num = 11;
				continue;
			case 5:
				goto IL_00E0;
			case 6:
				if (this.ᜃ[A_2 - 1] == OrderBy.Ascending)
				{
					num = 10;
					continue;
				}
				this.ᜇ(A_0, A_1, A_2);
				num = 0;
				continue;
			case 7:
				if (this.ᜂ[A_2 - 1] == typeof(string))
				{
					num = 3;
					continue;
				}
				num = 12;
				continue;
			case 8:
				num = 9;
				continue;
			case 9:
				if (this.ᜃ[A_2 - 1] == OrderBy.Ascending)
				{
					num = 5;
					continue;
				}
				goto IL_0169;
			case 10:
				goto IL_010E;
			case 11:
				if (this.ᜃ[A_2 - 1] == OrderBy.Ascending)
				{
					num = 2;
					continue;
				}
				goto IL_0173;
			case 12:
				if (this.ᜂ[A_2 - 1] == typeof(DateTime))
				{
					num = 1;
					continue;
				}
				return;
			}
			if (this.ᜂ[A_2 - 1] == typeof(double))
			{
				num = 8;
			}
			else
			{
				num = 7;
			}
		}
		IL_009F:
		if (true)
		{
		}
		this.ᜂ(A_0, A_1, A_2);
		return;
		IL_00E0:
		goto IL_009F;
		IL_010E:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_009F;
		default:
			if (false)
			{
			}
			this.ᜅ(A_0, A_1, A_2);
			return;
		}
		IL_0140:
		return;
		IL_0164:
		this.ᜃ(A_0, A_1, A_2);
		return;
		IL_0169:
		this.ᜆ(A_0, A_1, A_2);
		return;
		IL_0173:
		this.ᜈ(A_0, A_1, A_2);
	}

	// Token: 0x06004B2D RID: 19245 RVA: 0x002DB524 File Offset: 0x002DA524
	private void ᜑ(int A_0, int A_1, int A_2)
	{
		for (;;)
		{
			int num = 2 * A_0 + 1;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0101;
				case 1:
					goto IL_0101;
				case 2:
					if (true)
					{
					}
					num2 = 10;
					continue;
				case 3:
					num++;
					num2 = 6;
					continue;
				case 4:
					if ((double)this.ᜀ[A_0][A_2] < (double)((int)this.ᜀ[num][A_2]))
					{
						num2 = 8;
						continue;
					}
					return;
				case 5:
					return;
				case 6:
					goto IL_0065;
				case 7:
					if (num > A_1)
					{
						num2 = 5;
						continue;
					}
					num2 = 9;
					continue;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						base.ᜃ(A_0, num);
						A_0 = num;
						num = 2 * A_0 + 1;
						num2 = 1;
						continue;
					}
					break;
				case 9:
					if (num < A_1)
					{
						num2 = 2;
						continue;
					}
					goto IL_0065;
				case 10:
					if ((int)this.ᜀ[num][A_2] < (int)this.ᜀ[num + 1][A_2])
					{
						num2 = 3;
						continue;
					}
					goto IL_0065;
				}
				break;
				IL_0065:
				num2 = 4;
				continue;
				IL_0101:
				num2 = 7;
			}
		}
	}

	// Token: 0x06004B2E RID: 19246 RVA: 0x002DB690 File Offset: 0x002DA690
	public new void ᜉ(int A_0, int A_1, int A_2)
	{
		for (;;)
		{
			int num = (A_1 - 1) / 2;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00A9;
				case 1:
					if (num <= A_0)
					{
						num2 = 7;
						continue;
					}
					base.ᜃ(num, 0);
					this.ᜑ(0, num - 1, A_2);
					num--;
					num2 = 6;
					continue;
				case 2:
					if (num < A_0)
					{
						num2 = 4;
						continue;
					}
					this.ᜑ(num, A_1 - 1, A_2);
					num--;
					num2 = 3;
					continue;
				case 3:
					goto IL_00A9;
				case 4:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008D;
					default:
						if (false)
						{
						}
						num = A_1 - 1;
						num2 = 5;
						continue;
					}
					break;
				case 5:
					goto IL_008D;
				case 6:
					goto IL_008D;
				case 7:
					return;
				}
				break;
				IL_008D:
				num2 = 1;
				continue;
				IL_00A9:
				num2 = 2;
			}
		}
	}

	// Token: 0x06004B2F RID: 19247 RVA: 0x002DB78C File Offset: 0x002DA78C
	private void ᜐ(int A_0, int A_1, int A_2)
	{
		for (;;)
		{
			int num = 2 * A_0 + 1;
			int num2 = 8;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if ((double)this.ᜀ[A_0][A_2] < (double)this.ᜀ[num][A_2])
					{
						num2 = 10;
						continue;
					}
					return;
				case 1:
					return;
				case 2:
					goto IL_0065;
				case 3:
					num2 = 4;
					continue;
				case 4:
					if ((double)this.ᜀ[num][A_2] < (double)this.ᜀ[num + 1][A_2])
					{
						num2 = 5;
						continue;
					}
					goto IL_0065;
				case 5:
					num++;
					num2 = 2;
					continue;
				case 6:
					goto IL_0100;
				case 7:
					if (num > A_1)
					{
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					num2 = 9;
					continue;
				case 8:
					goto IL_0100;
				case 9:
					if (num < A_1)
					{
						num2 = 3;
						continue;
					}
					goto IL_0065;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						base.ᜃ(A_0, num);
						A_0 = num;
						num = 2 * A_0 + 1;
						num2 = 6;
						continue;
					}
					break;
				}
				break;
				IL_0065:
				num2 = 0;
				continue;
				IL_0100:
				num2 = 7;
			}
		}
	}

	// Token: 0x06004B30 RID: 19248 RVA: 0x002DB8F4 File Offset: 0x002DA8F4
	public new void ᜂ(int A_0, int A_1, int A_2)
	{
		for (;;)
		{
			int num = (A_1 - 1) / 2;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00B1;
				case 1:
					if (num <= A_0)
					{
						num2 = 6;
						continue;
					}
					base.ᜃ(num, 0);
					this.ᜐ(0, num - 1, A_2);
					num--;
					num2 = 3;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0095;
					default:
						if (false)
						{
						}
						num = A_1 - 1;
						num2 = 5;
						continue;
					}
					break;
				case 3:
					if (true)
					{
					}
					goto IL_0095;
				case 4:
					goto IL_00B1;
				case 5:
					goto IL_0095;
				case 6:
					return;
				case 7:
					if (num < A_0)
					{
						num2 = 2;
						continue;
					}
					this.ᜐ(num, A_1 - 1, A_2);
					num--;
					num2 = 4;
					continue;
				}
				break;
				IL_0095:
				num2 = 1;
				continue;
				IL_00B1:
				num2 = 7;
			}
		}
	}

	// Token: 0x06004B31 RID: 19249 RVA: 0x002DB9EC File Offset: 0x002DA9EC
	private void ᜏ(int A_0, int A_1, int A_2)
	{
		for (;;)
		{
			int num = 2 * A_0 + 1;
			int num2 = 6;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if ((DateTime)this.ᜀ[num][A_2] < (DateTime)this.ᜀ[num + 1][A_2])
					{
						num2 = 1;
						continue;
					}
					goto IL_0065;
				case 1:
					num++;
					num2 = 2;
					continue;
				case 2:
					goto IL_0065;
				case 3:
					if ((DateTime)this.ᜀ[A_0][A_2] < (DateTime)this.ᜀ[num][A_2])
					{
						num2 = 8;
						continue;
					}
					return;
				case 4:
					num2 = 0;
					continue;
				case 5:
					goto IL_0112;
				case 6:
					goto IL_0112;
				case 7:
					if (num > A_1)
					{
						num2 = 10;
						continue;
					}
					num2 = 9;
					continue;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						base.ᜃ(A_0, num);
						A_0 = num;
						num = 2 * A_0 + 1;
						num2 = 5;
						continue;
					}
					break;
				case 9:
					if (num < A_1)
					{
						num2 = 4;
						continue;
					}
					goto IL_0065;
				case 10:
					return;
				}
				break;
				IL_0065:
				if (true)
				{
				}
				num2 = 3;
				continue;
				IL_0112:
				num2 = 7;
			}
		}
	}

	// Token: 0x06004B32 RID: 19250 RVA: 0x002DBB60 File Offset: 0x002DAB60
	public new void ᜅ(int A_0, int A_1, int A_2)
	{
		for (;;)
		{
			int num = (A_1 - 1) / 2;
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num < A_0)
					{
						num2 = 4;
						continue;
					}
					this.ᜏ(num, A_1 - 1, A_2);
					num--;
					if (true)
					{
					}
					num2 = 1;
					continue;
				case 1:
					goto IL_00C6;
				case 2:
					if (num <= A_0)
					{
						num2 = 3;
						continue;
					}
					base.ᜃ(num, 0);
					this.ᜏ(0, num - 1, A_2);
					num--;
					num2 = 5;
					continue;
				case 3:
					return;
				case 4:
					num = A_1 - 1;
					num2 = 6;
					continue;
				case 5:
					goto IL_00AA;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0036;
					default:
						if (false)
						{
						}
						goto IL_00AA;
					}
					break;
				case 7:
					goto IL_0036;
				}
				break;
				IL_00AA:
				num2 = 2;
				continue;
				IL_00C6:
				num2 = 0;
				continue;
				IL_0036:
				goto IL_00C6;
			}
		}
	}

	// Token: 0x06004B33 RID: 19251 RVA: 0x002DBC5C File Offset: 0x002DAC5C
	private void ᜎ(int A_0, int A_1, int A_2)
	{
		for (;;)
		{
			int num = 2 * A_0 + 1;
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num < A_1)
					{
						num2 = 10;
						continue;
					}
					goto IL_0077;
				case 1:
					if (((string)this.ᜀ[num][A_2]).CompareTo((string)this.ᜀ[num + 1][A_2]) < 0)
					{
						num2 = 9;
						continue;
					}
					goto IL_0077;
				case 2:
					return;
				case 3:
					goto IL_0077;
				case 4:
					if (true)
					{
					}
					goto IL_00F5;
				case 5:
					base.ᜃ(A_0, num);
					A_0 = num;
					num = 2 * A_0 + 1;
					num2 = 4;
					continue;
				case 6:
					if (((string)this.ᜀ[A_0][A_2]).CompareTo((string)this.ᜀ[num][A_2]) < 0)
					{
						num2 = 5;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B5;
					default:
						goto IL_0146;
					}
					break;
				case 7:
					goto IL_00F5;
				case 8:
					if (num > A_1)
					{
						num2 = 2;
						continue;
					}
					num2 = 0;
					continue;
				case 9:
					num++;
					num2 = 3;
					continue;
				case 10:
					goto IL_00B5;
				}
				break;
				IL_0077:
				num2 = 6;
				continue;
				IL_00B5:
				num2 = 1;
				continue;
				IL_00F5:
				num2 = 8;
			}
		}
		return;
		IL_0146:
		if (false)
		{
		}
	}

	// Token: 0x06004B34 RID: 19252 RVA: 0x002DBDCC File Offset: 0x002DADCC
	public new void ᜃ(int A_0, int A_1, int A_2)
	{
		for (;;)
		{
			int num = (A_1 - 1) / 2;
			int num2 = 6;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00A2;
				case 1:
					goto IL_00BC;
				case 2:
					if (num < A_0)
					{
						num2 = 5;
						continue;
					}
					this.ᜎ(num, A_1 - 1, A_2);
					num--;
					num2 = 7;
					continue;
				case 3:
					if (num <= A_0)
					{
						num2 = 1;
						continue;
					}
					base.ᜃ(num, 0);
					this.ᜎ(0, num - 1, A_2);
					num--;
					num2 = 0;
					continue;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0036;
					default:
						if (false)
						{
						}
						goto IL_00A2;
					}
					break;
				case 5:
					num = A_1 - 1;
					num2 = 4;
					continue;
				case 6:
					goto IL_0036;
				case 7:
					goto IL_00C6;
				}
				break;
				IL_00A2:
				num2 = 3;
				continue;
				IL_00C6:
				num2 = 2;
				continue;
				IL_0036:
				goto IL_00C6;
			}
		}
		IL_00BC:
		if (true)
		{
		}
	}

	// Token: 0x06004B35 RID: 19253 RVA: 0x002DBEC8 File Offset: 0x002DAEC8
	private void ᜍ(int A_0, int A_1, int A_2)
	{
		for (;;)
		{
			if (true)
			{
			}
			int num = 2 * A_0 + 1;
			int num2 = 8;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00E6;
				case 1:
					goto IL_00AC;
				case 2:
					base.ᜃ(A_0, num);
					A_0 = num;
					num = 2 * A_0 + 1;
					num2 = 0;
					continue;
				case 3:
					if (num < A_1)
					{
						num2 = 1;
						continue;
					}
					goto IL_0074;
				case 4:
					return;
				case 5:
					if ((double)this.ᜀ[num][A_2] > (double)this.ᜀ[num + 1][A_2])
					{
						num2 = 9;
						continue;
					}
					goto IL_0074;
				case 6:
					if ((double)this.ᜀ[A_0][A_2] > (double)this.ᜀ[num][A_2])
					{
						num2 = 2;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00AC;
					default:
						goto IL_0137;
					}
					break;
				case 7:
					goto IL_0074;
				case 8:
					goto IL_00E6;
				case 9:
					num++;
					num2 = 7;
					continue;
				case 10:
					if (num > A_1)
					{
						num2 = 4;
						continue;
					}
					num2 = 3;
					continue;
				}
				break;
				IL_0074:
				num2 = 6;
				continue;
				IL_00AC:
				num2 = 5;
				continue;
				IL_00E6:
				num2 = 10;
			}
		}
		return;
		IL_0137:
		if (false)
		{
		}
	}

	// Token: 0x06004B36 RID: 19254 RVA: 0x002DC028 File Offset: 0x002DB028
	public new void ᜀ(int A_0, int A_1, int A_2)
	{
		for (;;)
		{
			int num = (A_1 - 1) / 2;
			int num2 = 6;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0036;
					default:
						if (false)
						{
						}
						goto IL_00AA;
					}
					break;
				case 1:
					if (true)
					{
					}
					num = A_1 - 1;
					num2 = 0;
					continue;
				case 2:
					if (num < A_0)
					{
						num2 = 1;
						continue;
					}
					this.ᜍ(num, A_1 - 1, A_2);
					num--;
					num2 = 7;
					continue;
				case 3:
					return;
				case 4:
					if (num <= A_0)
					{
						num2 = 3;
						continue;
					}
					base.ᜃ(num, 0);
					this.ᜍ(0, num - 1, A_2);
					num--;
					num2 = 5;
					continue;
				case 5:
					goto IL_00AA;
				case 6:
					goto IL_0036;
				case 7:
					goto IL_00C6;
				}
				break;
				IL_00AA:
				num2 = 4;
				continue;
				IL_00C6:
				num2 = 2;
				continue;
				IL_0036:
				goto IL_00C6;
			}
		}
	}

	// Token: 0x06004B37 RID: 19255 RVA: 0x002DC124 File Offset: 0x002DB124
	private void ᜌ(int A_0, int A_1, int A_2)
	{
		for (;;)
		{
			int num = 2 * A_0 + 1;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00AC;
				case 1:
					goto IL_00E6;
				case 2:
					if ((double)this.ᜀ[A_0][A_2] > (double)this.ᜀ[num][A_2])
					{
						num2 = 3;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00AC;
					default:
						goto IL_0137;
					}
					break;
				case 3:
					base.ᜃ(A_0, num);
					A_0 = num;
					num = 2 * A_0 + 1;
					num2 = 9;
					continue;
				case 4:
					if (num < A_1)
					{
						num2 = 0;
						continue;
					}
					goto IL_006C;
				case 5:
					num++;
					num2 = 6;
					continue;
				case 6:
					goto IL_006C;
				case 7:
					return;
				case 8:
					if (num > A_1)
					{
						num2 = 7;
						continue;
					}
					num2 = 4;
					continue;
				case 9:
					goto IL_00E6;
				case 10:
					if ((double)this.ᜀ[num][A_2] > (double)this.ᜀ[num + 1][A_2])
					{
						num2 = 5;
						continue;
					}
					goto IL_006C;
				}
				break;
				IL_006C:
				if (true)
				{
				}
				num2 = 2;
				continue;
				IL_00AC:
				num2 = 10;
				continue;
				IL_00E6:
				num2 = 8;
			}
		}
		return;
		IL_0137:
		if (false)
		{
		}
	}

	// Token: 0x06004B38 RID: 19256 RVA: 0x002DC284 File Offset: 0x002DB284
	public new void ᜆ(int A_0, int A_1, int A_2)
	{
		for (;;)
		{
			int num = (A_1 - 1) / 2;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0036;
				case 1:
					return;
				case 2:
					if (num < A_0)
					{
						num2 = 7;
						continue;
					}
					this.ᜌ(num, A_1 - 1, A_2);
					num--;
					num2 = 5;
					continue;
				case 3:
					if (num <= A_0)
					{
						num2 = 1;
						continue;
					}
					base.ᜃ(num, 0);
					this.ᜌ(0, num - 1, A_2);
					num--;
					num2 = 6;
					continue;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0036;
					default:
						if (false)
						{
						}
						goto IL_00AA;
					}
					break;
				case 5:
					goto IL_00C6;
				case 6:
					if (true)
					{
					}
					goto IL_00AA;
				case 7:
					num = A_1 - 1;
					num2 = 4;
					continue;
				}
				break;
				IL_00AA:
				num2 = 3;
				continue;
				IL_00C6:
				num2 = 2;
				continue;
				IL_0036:
				goto IL_00C6;
			}
		}
	}

	// Token: 0x06004B39 RID: 19257 RVA: 0x002DC380 File Offset: 0x002DB380
	private void ᜋ(int A_0, int A_1, int A_2)
	{
		for (;;)
		{
			int num = 2 * A_0 + 1;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00AC;
				case 1:
					goto IL_006F;
				case 2:
					goto IL_00F3;
				case 3:
					if (num < A_1)
					{
						num2 = 0;
						continue;
					}
					goto IL_006F;
				case 4:
					base.ᜃ(A_0, num);
					A_0 = num;
					num = 2 * A_0 + 1;
					num2 = 6;
					continue;
				case 5:
					if (num > A_1)
					{
						num2 = 8;
						continue;
					}
					num2 = 3;
					continue;
				case 6:
					goto IL_00F3;
				case 7:
					if ((DateTime)this.ᜀ[A_0][A_2] > (DateTime)this.ᜀ[num][A_2])
					{
						num2 = 4;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00AC;
					default:
						goto IL_0147;
					}
					break;
				case 8:
					return;
				case 9:
					if ((DateTime)this.ᜀ[num][A_2] > (DateTime)this.ᜀ[num + 1][A_2])
					{
						if (true)
						{
						}
						num2 = 10;
						continue;
					}
					goto IL_006F;
				case 10:
					num++;
					num2 = 1;
					continue;
				}
				break;
				IL_006F:
				num2 = 7;
				continue;
				IL_00AC:
				num2 = 9;
				continue;
				IL_00F3:
				num2 = 5;
			}
		}
		return;
		IL_0147:
		if (false)
		{
		}
	}

	// Token: 0x06004B3A RID: 19258 RVA: 0x002DC4F0 File Offset: 0x002DB4F0
	public new void ᜇ(int A_0, int A_1, int A_2)
	{
		for (;;)
		{
			int num = (A_1 - 1) / 2;
			int num2 = 3;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_00AA;
				case 1:
					goto IL_00C6;
				case 2:
					if (num <= A_0)
					{
						num2 = 5;
						continue;
					}
					base.ᜃ(num, 0);
					this.ᜋ(0, num - 1, A_2);
					num--;
					num2 = 0;
					continue;
				case 3:
					goto IL_003E;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003E;
					default:
						if (false)
						{
						}
						goto IL_00AA;
					}
					break;
				case 5:
					return;
				case 6:
					if (num < A_0)
					{
						num2 = 7;
						continue;
					}
					this.ᜋ(num, A_1 - 1, A_2);
					num--;
					num2 = 1;
					continue;
				case 7:
					num = A_1 - 1;
					num2 = 4;
					continue;
				}
				break;
				IL_00AA:
				num2 = 2;
				continue;
				IL_00C6:
				num2 = 6;
				continue;
				IL_003E:
				goto IL_00C6;
			}
		}
	}

	// Token: 0x06004B3B RID: 19259 RVA: 0x002DC5EC File Offset: 0x002DB5EC
	private void ᜊ(int A_0, int A_1, int A_2)
	{
		for (;;)
		{
			int num = 2 * A_0 + 1;
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num > A_1)
					{
						num2 = 8;
						continue;
					}
					num2 = 10;
					continue;
				case 1:
					goto IL_00AD;
				case 2:
					goto IL_006F;
				case 3:
					if (((string)this.ᜀ[num][A_2]).CompareTo((string)this.ᜀ[num + 1][A_2]) > 0)
					{
						num2 = 6;
						continue;
					}
					goto IL_006F;
				case 4:
					base.ᜃ(A_0, num);
					A_0 = num;
					num = 2 * A_0 + 1;
					num2 = 5;
					continue;
				case 5:
					goto IL_00ED;
				case 6:
					num++;
					num2 = 2;
					continue;
				case 7:
					goto IL_00ED;
				case 8:
					return;
				case 9:
					if (((string)this.ᜀ[A_0][A_2]).CompareTo((string)this.ᜀ[num][A_2]) > 0)
					{
						num2 = 4;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00AD;
					default:
						goto IL_013E;
					}
					break;
				case 10:
					if (num < A_1)
					{
						num2 = 1;
						continue;
					}
					goto IL_006F;
				}
				break;
				IL_006F:
				num2 = 9;
				continue;
				IL_00AD:
				num2 = 3;
				continue;
				IL_00ED:
				num2 = 0;
			}
		}
		return;
		IL_013E:
		if (true)
		{
		}
		if (false)
		{
		}
	}

	// Token: 0x06004B3C RID: 19260 RVA: 0x002DC75C File Offset: 0x002DB75C
	public new void ᜈ(int A_0, int A_1, int A_2)
	{
		for (;;)
		{
			int num = (A_1 - 1) / 2;
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0036;
					default:
						if (false)
						{
						}
						goto IL_00AA;
					}
					break;
				case 1:
					return;
				case 2:
					goto IL_00AA;
				case 3:
					if (true)
					{
					}
					num = A_1 - 1;
					num2 = 0;
					continue;
				case 4:
					goto IL_00C6;
				case 5:
					if (num <= A_0)
					{
						num2 = 1;
						continue;
					}
					base.ᜃ(num, 0);
					this.ᜊ(0, num - 1, A_2);
					num--;
					num2 = 2;
					continue;
				case 6:
					if (num < A_0)
					{
						num2 = 3;
						continue;
					}
					this.ᜊ(num, A_1 - 1, A_2);
					num--;
					num2 = 4;
					continue;
				case 7:
					goto IL_0036;
				}
				break;
				IL_00AA:
				num2 = 5;
				continue;
				IL_00C6:
				num2 = 6;
				continue;
				IL_0036:
				goto IL_00C6;
			}
		}
	}

	// Token: 0x06004B3D RID: 19261 RVA: 0x002DC858 File Offset: 0x002DB858
	public new IXLSRange ᜀ()
	{
		int num = 19;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		throw new NotSupportedException(RecordTableEnumerator.b("ᭈ⩊⍌⡎㑐", num));
	}

	// Token: 0x06004B3E RID: 19262 RVA: 0x002DC8B0 File Offset: 0x002DB8B0
	public new void ᜀ(IXLSRange A_0)
	{
		int num = 0;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		throw new NotSupportedException(RecordTableEnumerator.b("搵夷吹嬻嬽", num));
	}
}
