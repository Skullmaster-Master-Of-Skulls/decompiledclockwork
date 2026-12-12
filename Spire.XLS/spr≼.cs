using System;
using System.Collections.Generic;
using System.Drawing;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020002D5 RID: 725
[sprᦱ]
internal class spr\u227C : spr\u25AF
{
	// Token: 0x06002C8C RID: 11404 RVA: 0x00190F90 File Offset: 0x0018FF90
	public override spr\u22EA ᜀ(string A_0)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			for (;;)
			{
				int num4;
				switch (num2)
				{
				case 0:
					if (this.ᜎ)
					{
						num2 = 15;
						continue;
					}
					goto IL_02B4;
				case 1:
					goto IL_01DA;
				case 2:
					goto IL_0267;
				case 3:
					goto IL_0156;
				case 4:
				{
					int num3;
					if (num3 > 1)
					{
						num2 = 16;
						continue;
					}
					goto IL_02B4;
				}
				case 6:
					goto IL_00DD;
				case 7:
				{
					int num3;
					if (num4 < num3)
					{
						num2 = 14;
						continue;
					}
					this.ᜂ = this.ᜊ;
					this.ᜃ = this.ᜋ;
					this.ᜄ = this.ᜌ;
					this.ᜅ = this.ᜍ;
					num2 = 1;
					continue;
				}
				case 8:
				{
					string[] array;
					if (!spr\u25AF.ᜀ(array[num4], out this.ᜂ, out this.ᜃ, out this.ᜄ, out this.ᜅ))
					{
						num2 = 18;
						continue;
					}
					goto IL_02DA;
				}
				case 9:
					num2 = 12;
					continue;
				case 10:
				{
					int num3;
					if (num4 < num3)
					{
						num2 = 9;
						continue;
					}
					goto IL_0202;
				}
				case 11:
				{
					if (A_0.Length == 0)
					{
						num2 = 2;
						continue;
					}
					string[] array = A_0.Split(new char[] { ':' });
					int num3 = array.Length;
					num2 = 13;
					continue;
				}
				case 12:
				{
					string[] array;
					if (!spr\u25AF.ᜀ(array[num4], out this.ᜊ, out this.ᜋ, out this.ᜌ, out this.ᜍ))
					{
						num2 = 6;
						continue;
					}
					num4++;
					num2 = 19;
					continue;
				}
				case 13:
				{
					string[] array;
					if (array[0].ToLower() != RecordTableEnumerator.b("♄⡆㥈㉊", num))
					{
						num2 = 3;
						continue;
					}
					num2 = 4;
					continue;
				}
				case 14:
					num2 = 8;
					continue;
				case 15:
				{
					int num3;
					num3--;
					num2 = 17;
					continue;
				}
				case 16:
				{
					int num3;
					string[] array;
					this.ᜎ = array[num3 - 1].ToLower() == RecordTableEnumerator.b("㙄㍆え❊⡌㱎", num);
					num2 = 0;
					continue;
				}
				case 17:
					goto IL_02B4;
				case 18:
					goto IL_0198;
				case 19:
					goto IL_0202;
				case 20:
					num2 = 11;
					continue;
				}
				if (A_0 != null)
				{
					num2 = 20;
					continue;
				}
				goto IL_019A;
				IL_0202:
				num2 = 7;
				continue;
				IL_02B4:
				num4 = 1;
				num2 = 10;
			}
			IL_00DD:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0198:
				return null;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				return null;
			}
			IL_0156:
			return null;
			IL_019A:
			return null;
			IL_01DA:
			goto IL_02DA;
			IL_0267:
			goto IL_019A;
			IL_02DA:
			return (spr\u22EA)this.ᜅ();
		}
		}
	}

	// Token: 0x06002C8D RID: 11405 RVA: 0x00191284 File Offset: 0x00190284
	public override void ᜀ(IWorksheet A_0, Point A_1, ref int A_2, ref int A_3, IList<long> A_4, spr\u2064 A_5)
	{
		switch (0)
		{
		default:
		{
			XlsWorksheet xlsWorksheet;
			IXLSRange ixlsrange;
			IXLSRange ixlsrange2;
			for (;;)
			{
				int num = A_2 - A_1.X;
				int num2 = A_3 - A_1.Y;
				Point point = base.ᜀ(A_1, A_5.ᜀ());
				Point point2 = spr\u25AF.ᜀ(A_1, this.ᜂ, this.ᜃ, this.ᜄ, this.ᜅ, A_5.ᜀ());
				Point point3 = point;
				point3.Offset(num, num2);
				xlsWorksheet = (XlsWorksheet)A_0;
				ixlsrange = A_0.AllocatedRange[point3.X, point3.Y];
				ixlsrange2 = A_0.AllocatedRange[point.X, point.Y, point2.X, point2.Y];
				if (true)
				{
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
					int num3 = 3;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_0136;
						case 1:
							num3 = 0;
							continue;
						case 2:
							goto IL_011D;
						case 3:
							if (!this.ᜎ)
							{
								num3 = 1;
								continue;
							}
							num3 = 2;
							continue;
						}
						break;
					}
					break;
				}
				}
			}
			IL_011D:
			CopyRangeOptions copyRangeOptions = CopyRangeOptions.UpdateFormulas | CopyRangeOptions.UpdateMerges;
			goto IL_013A;
			IL_0136:
			copyRangeOptions = CopyRangeOptions.All;
			IL_013A:
			CopyRangeOptions copyRangeOptions2 = copyRangeOptions;
			xlsWorksheet.ᜁ(ixlsrange, ixlsrange2, copyRangeOptions2);
			return;
		}
		}
	}

	// Token: 0x06002C8E RID: 11406 RVA: 0x001913DC File Offset: 0x001903DC
	public override int ᜀ()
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
		return base.ᜀ() + 1;
	}

	// Token: 0x06002C8F RID: 11407 RVA: 0x00191420 File Offset: 0x00190420
	public override bool ᜃ()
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
		return true;
	}

	// Token: 0x04001492 RID: 5266
	private new const string ᜀ = "copy";

	// Token: 0x04001493 RID: 5267
	private new const CopyRangeOptions ᜁ = CopyRangeOptions.UpdateFormulas | CopyRangeOptions.UpdateMerges;

	// Token: 0x04001494 RID: 5268
	private new int ᜂ;

	// Token: 0x04001495 RID: 5269
	private int ᜃ;

	// Token: 0x04001496 RID: 5270
	private new bool ᜄ;

	// Token: 0x04001497 RID: 5271
	private new bool ᜅ;
}
