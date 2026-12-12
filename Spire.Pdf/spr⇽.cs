using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Tiff.Enums;
using Spire.Pdf.General.Render.Decode.Tiff.Internal;

// Token: 0x02000749 RID: 1865
internal class spr\u21FD : spr\u22FB
{
	// Token: 0x06003834 RID: 14388 RVA: 0x002D87D4 File Offset: 0x002D77D4
	public spr\u21FD(sprὋ A_0, Compression A_1, string A_2)
		: base(A_0, A_1, A_2)
	{
		this.ᜆ = new spr\u1F8C();
	}

	// Token: 0x06003835 RID: 14389 RVA: 0x002D87F8 File Offset: 0x002D77F8
	public new void ᜀ(spr\u1C31 A_0)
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
		this.ᜀ.ᜁ(spr\u21FD.ᜁ, spr\u21FD.ᜁ.Length);
		this.ᜇ = A_0;
		this.ᜅ = this.ᜀ.ᜰ;
		this.ᜀ.ᜰ = this.ᜆ;
		this.ᜂ = Predictor.NONE;
		this.ᜊ = spr\u21FD.PredictorType.ptNone;
	}

	// Token: 0x06003836 RID: 14390 RVA: 0x002D8884 File Offset: 0x002D7884
	public void ᜑ()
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
		this.ᜀ.ᜰ = this.ᜅ;
	}

	// Token: 0x06003837 RID: 14391 RVA: 0x002D88D0 File Offset: 0x002D78D0
	public override bool ᜌ()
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
		return this.ᜅ();
	}

	// Token: 0x06003838 RID: 14392 RVA: 0x002D8914 File Offset: 0x002D7914
	public override bool ᜄ(byte[] A_0, int A_1, int A_2, short A_3)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_002E;
		}
		if (false)
		{
		}
		if (this.ᜈ)
		{
			return this.ᜈ(A_0, A_1, A_2, A_3);
		}
		IL_002E:
		if (true)
		{
		}
		return this.ᜏ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06003839 RID: 14393 RVA: 0x002D8970 File Offset: 0x002D7970
	public override bool ᜂ(byte[] A_0, int A_1, int A_2, short A_3)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_002E;
		}
		if (false)
		{
		}
		if (this.ᜈ)
		{
			return this.ᜋ(A_0, A_1, A_2, A_3);
		}
		IL_002E:
		if (true)
		{
		}
		return this.ᜎ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x0600383A RID: 14394 RVA: 0x002D89CC File Offset: 0x002D79CC
	public override bool ᜃ(byte[] A_0, int A_1, int A_2, short A_3)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0036;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		if (this.ᜈ)
		{
			return this.ᜉ(A_0, A_1, A_2, A_3);
		}
		IL_0036:
		return this.ᜎ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x0600383B RID: 14395 RVA: 0x002D8A28 File Offset: 0x002D7A28
	public override bool ᜋ()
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
		return this.ᜄ();
	}

	// Token: 0x0600383C RID: 14396 RVA: 0x002D8A6C File Offset: 0x002D7A6C
	public override bool ᜁ(byte[] A_0, int A_1, int A_2, short A_3)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_002E;
		}
		if (false)
		{
		}
		if (this.ᜉ)
		{
			return this.ᜌ(A_0, A_1, A_2, A_3);
		}
		IL_002E:
		if (true)
		{
		}
		return this.ᜇ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x0600383D RID: 14397 RVA: 0x002D8AC8 File Offset: 0x002D7AC8
	public override bool ᜆ(byte[] A_0, int A_1, int A_2, short A_3)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0036;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		if (this.ᜉ)
		{
			return this.ᜊ(A_0, A_1, A_2, A_3);
		}
		IL_0036:
		return this.ᜀ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x0600383E RID: 14398 RVA: 0x002D8B24 File Offset: 0x002D7B24
	public override bool ᜅ(byte[] A_0, int A_1, int A_2, short A_3)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_002E;
		}
		if (false)
		{
		}
		if (this.ᜉ)
		{
			return this.ᜍ(A_0, A_1, A_2, A_3);
		}
		IL_002E:
		if (true)
		{
		}
		return this.ᜀ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x0600383F RID: 14399 RVA: 0x002D8B80 File Offset: 0x002D7B80
	public virtual bool ᜇ()
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return base.ᜌ();
	}

	// Token: 0x06003840 RID: 14400 RVA: 0x002D8BC4 File Offset: 0x002D7BC4
	public virtual bool ᜈ(byte[] A_0, int A_1, int A_2, short A_3)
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
		return base.ᜄ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06003841 RID: 14401 RVA: 0x002D8C0C File Offset: 0x002D7C0C
	public virtual bool ᜋ(byte[] A_0, int A_1, int A_2, short A_3)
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
		return base.ᜂ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06003842 RID: 14402 RVA: 0x002D8C54 File Offset: 0x002D7C54
	public virtual bool ᜉ(byte[] A_0, int A_1, int A_2, short A_3)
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
		return base.ᜃ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06003843 RID: 14403 RVA: 0x002D8C9C File Offset: 0x002D7C9C
	public virtual bool ᜆ()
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
		return base.ᜋ();
	}

	// Token: 0x06003844 RID: 14404 RVA: 0x002D8CE0 File Offset: 0x002D7CE0
	public virtual bool ᜌ(byte[] A_0, int A_1, int A_2, short A_3)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return base.ᜁ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06003845 RID: 14405 RVA: 0x002D8D28 File Offset: 0x002D7D28
	public virtual bool ᜊ(byte[] A_0, int A_1, int A_2, short A_3)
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
		return base.ᜆ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06003846 RID: 14406 RVA: 0x002D8D70 File Offset: 0x002D7D70
	public virtual bool ᜍ(byte[] A_0, int A_1, int A_2, short A_3)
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
		return base.ᜅ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06003847 RID: 14407 RVA: 0x002D8DB8 File Offset: 0x002D7DB8
	public Predictor ᜐ()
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
		return this.ᜂ;
	}

	// Token: 0x06003848 RID: 14408 RVA: 0x002D8DFC File Offset: 0x002D7DFC
	public new void ᜀ(Predictor A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜂ = A_0;
	}

	// Token: 0x06003849 RID: 14409 RVA: 0x002D8E40 File Offset: 0x002D7E40
	public spr\u1C31 ᜏ()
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
		return this.ᜇ;
	}

	// Token: 0x0600384A RID: 14410 RVA: 0x002D8E84 File Offset: 0x002D7E84
	private void ᜊ(byte[] A_0, int A_1, int A_2)
	{
		for (;;)
		{
			switch (this.ᜊ)
			{
			case spr\u21FD.PredictorType.ptHorAcc8:
				goto IL_004D;
			case spr\u21FD.PredictorType.ptHorAcc16:
				goto IL_00A6;
			case spr\u21FD.PredictorType.ptHorAcc32:
				goto IL_009C;
			case spr\u21FD.PredictorType.ptSwabHorAcc16:
				goto IL_00B8;
			case spr\u21FD.PredictorType.ptSwabHorAcc32:
				goto IL_0043;
			case spr\u21FD.PredictorType.ptHorDiff8:
				goto IL_0088;
			case spr\u21FD.PredictorType.ptHorDiff16:
				goto IL_0039;
			case spr\u21FD.PredictorType.ptHorDiff32:
				goto IL_0057;
			case spr\u21FD.PredictorType.ptFpAcc:
				goto IL_0092;
			case spr\u21FD.PredictorType.ptFpDiff:
				goto IL_00C2;
			default:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0081;
				}
				break;
			}
		}
		IL_0039:
		this.ᜃ(A_0, A_1, A_2);
		return;
		IL_0043:
		this.ᜅ(A_0, A_1, A_2);
		return;
		IL_004D:
		this.ᜉ(A_0, A_1, A_2);
		return;
		IL_0057:
		this.ᜂ(A_0, A_1, A_2);
		return;
		IL_0081:
		if (false)
		{
		}
		return;
		IL_0088:
		this.ᜄ(A_0, A_1, A_2);
		return;
		IL_0092:
		this.ᜁ(A_0, A_1, A_2);
		return;
		IL_009C:
		this.ᜇ(A_0, A_1, A_2);
		return;
		IL_00A6:
		if (true)
		{
		}
		this.ᜈ(A_0, A_1, A_2);
		return;
		IL_00B8:
		this.ᜆ(A_0, A_1, A_2);
		return;
		IL_00C2:
		this.ᜀ(A_0, A_1, A_2);
	}

	// Token: 0x0600384B RID: 14411 RVA: 0x002D8F5C File Offset: 0x002D7F5C
	private void ᜉ(byte[] A_0, int A_1, int A_2)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0239:
			num = 0;
			break;
		default:
			if (false)
			{
			}
			if (true)
			{
			}
			switch (0)
			{
			default:
				goto IL_0083;
			}
			break;
		}
		int num3;
		for (;;)
		{
			IL_0034:
			int num2;
			int num4;
			int num5;
			int num6;
			int num7;
			int num8;
			int num9;
			int num10;
			switch (num)
			{
			case 0:
				num2 = (int)A_0[num3];
				num4 = (int)A_0[num3 + 1];
				num5 = (int)A_0[num3 + 2];
				num = 11;
				continue;
			case 1:
				return;
			case 2:
				goto IL_0182;
			case 3:
				goto IL_0182;
			case 4:
				num6 = (int)A_0[num3];
				num7 = (int)A_0[num3 + 1];
				num8 = (int)A_0[num3 + 2];
				num9 = (int)A_0[num3 + 3];
				num = 12;
				continue;
			case 5:
				if (A_2 <= 0)
				{
					num = 8;
					continue;
				}
				goto IL_012F;
			case 6:
				if (this.ᜃ == 3)
				{
					goto IL_0239;
				}
				num = 10;
				continue;
			case 7:
				A_2 -= this.ᜃ;
				num = 6;
				continue;
			case 8:
				return;
			case 9:
				if (A_2 <= 0)
				{
					num = 17;
					continue;
				}
				goto IL_00C1;
			case 10:
				if (this.ᜃ == 4)
				{
					num = 4;
					continue;
				}
				goto IL_00A8;
			case 11:
				goto IL_012F;
			case 12:
				goto IL_00C1;
			case 13:
				if (num10 <= 0)
				{
					num = 16;
					continue;
				}
				A_0[num3 + this.ᜃ] = A_0[num3 + this.ᜃ] + A_0[num3];
				num3++;
				num10--;
				num = 3;
				continue;
			case 14:
				if (A_2 > this.ᜃ)
				{
					num = 7;
					continue;
				}
				return;
			case 15:
				if (A_2 <= 0)
				{
					num = 1;
					continue;
				}
				goto IL_00A8;
			case 16:
				A_2 -= this.ᜃ;
				num = 15;
				continue;
			case 17:
				return;
			}
			goto IL_0083;
			IL_00A8:
			num10 = this.ᜃ;
			num = 2;
			continue;
			IL_00C1:
			A_2 -= 4;
			num3 += 4;
			num6 += (int)A_0[num3];
			A_0[num3] = (byte)num6;
			num7 += (int)A_0[num3 + 1];
			A_0[num3 + 1] = (byte)num7;
			num8 += (int)A_0[num3 + 2];
			A_0[num3 + 2] = (byte)num8;
			num9 += (int)A_0[num3 + 3];
			A_0[num3 + 3] = (byte)num9;
			num = 9;
			continue;
			IL_012F:
			A_2 -= 3;
			num3 += 3;
			num2 += (int)A_0[num3];
			A_0[num3] = (byte)num2;
			num4 += (int)A_0[num3 + 1];
			A_0[num3 + 1] = (byte)num4;
			num5 += (int)A_0[num3 + 2];
			A_0[num3 + 2] = (byte)num5;
			num = 5;
			continue;
			IL_0182:
			num = 13;
		}
		return;
		IL_0083:
		num3 = A_1;
		num = 14;
		goto IL_0034;
	}

	// Token: 0x0600384C RID: 14412 RVA: 0x002D9220 File Offset: 0x002D8220
	private void ᜈ(byte[] A_0, int A_1, int A_2)
	{
		switch (0)
		{
		default:
		{
			short[] array;
			for (;;)
			{
				array = sprὋ.ᜂ(A_0, A_1, A_2);
				int num = 0;
				int num2 = A_2 / 2;
				int num3 = 0;
				for (;;)
				{
					int num4;
					switch (num3)
					{
					case 0:
						if (num2 > this.ᜃ)
						{
							num3 = 7;
							continue;
						}
						goto IL_013A;
					case 1:
						goto IL_0120;
					case 2:
					{
						if (num4 <= 0)
						{
							num3 = 4;
							continue;
						}
						short[] array2 = array;
						int num5 = num + this.ᜃ;
						array2[num5] += array[num];
						num++;
						num4--;
						num3 = 3;
						continue;
					}
					case 3:
						goto IL_006A;
					case 4:
						num2 -= this.ᜃ;
						num3 = 6;
						continue;
					case 5:
						goto IL_0135;
					case 6:
						if (true)
						{
						}
						if (num2 <= 0)
						{
							num3 = 1;
							continue;
						}
						goto IL_0122;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0135;
						default:
							if (false)
							{
							}
							num2 -= this.ᜃ;
							num3 = 8;
							continue;
						}
						break;
					case 8:
						goto IL_0122;
					}
					break;
					IL_006A:
					num3 = 2;
					continue;
					IL_0135:
					goto IL_006A;
					IL_0122:
					num4 = this.ᜃ;
					num3 = 5;
				}
			}
			IL_0120:
			IL_013A:
			sprὋ.ᜀ(array, 0, A_2 / 2, A_0, A_1);
			return;
		}
		}
	}

	// Token: 0x0600384D RID: 14413 RVA: 0x002D9374 File Offset: 0x002D8374
	private void ᜇ(byte[] A_0, int A_1, int A_2)
	{
		switch (0)
		{
		default:
		{
			int[] array;
			for (;;)
			{
				array = sprὋ.ᜃ(A_0, A_1, A_2);
				int num = 0;
				int num2 = A_2 / 4;
				int num3 = 1;
				for (;;)
				{
					int num4;
					switch (num3)
					{
					case 0:
						if (num4 <= 0)
						{
							num3 = 8;
							continue;
						}
						array[num + this.ᜃ] += array[num];
						num++;
						num4--;
						num3 = 5;
						continue;
					case 1:
						if (num2 > this.ᜃ)
						{
							num3 = 4;
							continue;
						}
						goto IL_0139;
					case 2:
						goto IL_012C;
					case 3:
						goto IL_0119;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_012C;
						default:
							if (false)
							{
							}
							num2 -= this.ᜃ;
							num3 = 3;
							continue;
						}
						break;
					case 5:
						goto IL_006A;
					case 6:
						goto IL_0117;
					case 7:
						if (num2 <= 0)
						{
							num3 = 6;
							continue;
						}
						goto IL_0119;
					case 8:
						num2 -= this.ᜃ;
						num3 = 7;
						continue;
					}
					break;
					IL_006A:
					num3 = 0;
					continue;
					IL_012C:
					if (true)
					{
					}
					goto IL_006A;
					IL_0119:
					num4 = this.ᜃ;
					num3 = 2;
				}
			}
			IL_0117:
			IL_0139:
			sprὋ.ᜀ(array, 0, A_2 / 4, A_0, A_1);
			return;
		}
		}
	}

	// Token: 0x0600384E RID: 14414 RVA: 0x002D94C8 File Offset: 0x002D84C8
	private void ᜆ(byte[] A_0, int A_1, int A_2)
	{
		switch (0)
		{
		default:
		{
			short[] array;
			for (;;)
			{
				array = sprὋ.ᜂ(A_0, A_1, A_2);
				int num = 0;
				int num2 = A_2 / 2;
				int num3 = 7;
				for (;;)
				{
					int num4;
					switch (num3)
					{
					case 0:
						if (num2 <= 0)
						{
							num3 = 1;
							continue;
						}
						goto IL_0121;
					case 1:
						goto IL_011F;
					case 2:
						goto IL_0121;
					case 3:
						goto IL_006A;
					case 4:
					{
						if (num4 <= 0)
						{
							num3 = 6;
							continue;
						}
						short[] array2 = array;
						int num5 = num + this.ᜃ;
						array2[num5] += array[num];
						num++;
						num4--;
						num3 = 3;
						continue;
					}
					case 5:
						goto IL_013C;
					case 6:
						num2 -= this.ᜃ;
						num3 = 0;
						continue;
					case 7:
						if (num2 > this.ᜃ)
						{
							num3 = 8;
							continue;
						}
						goto IL_0141;
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_013C;
						default:
							if (false)
							{
							}
							sprὋ.ᜀ(array, num2);
							num2 -= this.ᜃ;
							num3 = 2;
							continue;
						}
						break;
					}
					break;
					IL_006A:
					num3 = 4;
					continue;
					IL_013C:
					goto IL_006A;
					IL_0121:
					if (true)
					{
					}
					num4 = this.ᜃ;
					num3 = 5;
				}
			}
			IL_011F:
			IL_0141:
			sprὋ.ᜀ(array, 0, A_2 / 2, A_0, A_1);
			return;
		}
		}
	}

	// Token: 0x0600384F RID: 14415 RVA: 0x002D9624 File Offset: 0x002D8624
	private void ᜅ(byte[] A_0, int A_1, int A_2)
	{
		switch (0)
		{
		default:
		{
			int[] array;
			for (;;)
			{
				IL_003B:
				array = sprὋ.ᜃ(A_0, A_1, A_2);
				int num = 0;
				int num2 = A_2 / 4;
				for (;;)
				{
					IL_004A:
					int num3 = 7;
					for (;;)
					{
						int num4;
						switch (num3)
						{
						case 0:
							goto IL_0129;
						case 1:
							if (num4 <= 0)
							{
								num3 = 8;
								continue;
							}
							array[num + this.ᜃ] += array[num];
							num++;
							num4--;
							num3 = 2;
							continue;
						case 2:
							goto IL_007C;
						case 3:
							if (num2 <= 0)
							{
								num3 = 0;
								continue;
							}
							goto IL_012B;
						case 4:
							if (true)
							{
							}
							sprὋ.ᜀ(array, num2);
							num2 -= this.ᜃ;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_004A;
							default:
								if (false)
								{
								}
								num3 = 5;
								continue;
							}
							break;
						case 5:
							goto IL_012B;
						case 6:
							goto IL_007C;
						case 7:
							if (num2 > this.ᜃ)
							{
								num3 = 4;
								continue;
							}
							goto IL_0143;
						case 8:
							num2 -= this.ᜃ;
							num3 = 3;
							continue;
						}
						goto IL_003B;
						IL_007C:
						num3 = 1;
						continue;
						IL_012B:
						num4 = this.ᜃ;
						num3 = 6;
					}
				}
			}
			IL_0129:
			IL_0143:
			sprὋ.ᜀ(array, 0, A_2 / 4, A_0, A_1);
			return;
		}
		}
	}

	// Token: 0x06003850 RID: 14416 RVA: 0x002D9780 File Offset: 0x002D8780
	private void ᜄ(byte[] A_0, int A_1, int A_2)
	{
		switch (0)
		{
		default:
		{
			int num = 2;
			for (;;)
			{
				int num2;
				int num3;
				int num5;
				int num6;
				int num7;
				int num8;
				int num9;
				int num10;
				int num11;
				switch (num)
				{
				case 0:
					goto IL_0086;
				case 1:
					goto IL_0184;
				case 3:
					if ((A_2 -= 4) <= 0)
					{
						goto IL_010D;
					}
					goto IL_009C;
				case 4:
					goto IL_011E;
				case 5:
					goto IL_009C;
				case 6:
					if (this.ᜃ != 3)
					{
						num = 7;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_010D;
					default:
						if (false)
						{
						}
						num = 16;
						continue;
					}
					break;
				case 7:
					if (this.ᜃ == 4)
					{
						num = 9;
						continue;
					}
					num2 += A_2 - 1;
					num = 0;
					continue;
				case 8:
				{
					if (num3 <= 0)
					{
						num = 13;
						continue;
					}
					int num4 = num2 + this.ᜃ;
					A_0[num4] -= A_0[num2];
					num2--;
					num3--;
					num = 14;
					continue;
				}
				case 9:
					num5 = (int)A_0[num2];
					num6 = (int)A_0[num2 + 1];
					num7 = (int)A_0[num2 + 2];
					num8 = (int)A_0[num2 + 3];
					num = 5;
					continue;
				case 10:
					return;
				case 11:
					if ((A_2 -= this.ᜃ) <= 0)
					{
						num = 10;
						continue;
					}
					goto IL_0086;
				case 12:
					A_2 -= this.ᜃ;
					num2 = A_1;
					num = 6;
					continue;
				case 13:
					num = 11;
					continue;
				case 14:
					if (true)
					{
					}
					goto IL_0184;
				case 15:
					if ((A_2 -= 3) <= 0)
					{
						num = 18;
						continue;
					}
					goto IL_011E;
				case 16:
					num9 = (int)A_0[num2];
					num10 = (int)A_0[num2 + 1];
					num11 = (int)A_0[num2 + 2];
					num = 4;
					continue;
				case 17:
					return;
				case 18:
					return;
				}
				if (A_2 > this.ᜃ)
				{
					num = 12;
					continue;
				}
				return;
				IL_0086:
				num3 = this.ᜃ;
				num = 1;
				continue;
				IL_009C:
				int num12 = (int)A_0[num2 + 4];
				A_0[num2 + 4] = (byte)(num12 - num5);
				num5 = num12;
				int num13 = (int)A_0[num2 + 5];
				A_0[num2 + 5] = (byte)(num13 - num6);
				num6 = num13;
				int num14 = (int)A_0[num2 + 6];
				A_0[num2 + 6] = (byte)(num14 - num7);
				num7 = num14;
				int num15 = (int)A_0[num2 + 7];
				A_0[num2 + 7] = (byte)(num15 - num8);
				num8 = num15;
				num2 += 4;
				num = 3;
				continue;
				IL_010D:
				num = 17;
				continue;
				IL_011E:
				int num16 = (int)A_0[num2 + 3];
				A_0[num2 + 3] = (byte)(num16 - num9);
				num9 = num16;
				int num17 = (int)A_0[num2 + 4];
				A_0[num2 + 4] = (byte)(num17 - num10);
				num10 = num17;
				int num18 = (int)A_0[num2 + 5];
				A_0[num2 + 5] = (byte)(num18 - num11);
				num11 = num18;
				num2 += 3;
				num = 15;
				continue;
				IL_0184:
				num = 8;
			}
			return;
		}
		}
	}

	// Token: 0x06003851 RID: 14417 RVA: 0x002D9A88 File Offset: 0x002D8A88
	private void ᜃ(byte[] A_0, int A_1, int A_2)
	{
		switch (0)
		{
		default:
		{
			short[] array;
			for (;;)
			{
				IL_003B:
				array = sprὋ.ᜂ(A_0, A_1, A_2);
				int num = 0;
				int num2 = A_2 / 2;
				for (;;)
				{
					IL_004A:
					int num3 = 7;
					for (;;)
					{
						int num4;
						switch (num3)
						{
						case 0:
							goto IL_0128;
						case 1:
							goto IL_0126;
						case 2:
							goto IL_006A;
						case 3:
							num2 -= this.ᜃ;
							num3 = 4;
							continue;
						case 4:
							if (num2 <= 0)
							{
								if (true)
								{
								}
								num3 = 1;
								continue;
							}
							goto IL_0128;
						case 5:
							num2 -= this.ᜃ;
							num += num2 - 1;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_004A;
							default:
								if (false)
								{
								}
								num3 = 0;
								continue;
							}
							break;
						case 6:
						{
							if (num4 <= 0)
							{
								num3 = 3;
								continue;
							}
							short[] array2 = array;
							int num5 = num + this.ᜃ;
							array2[num5] -= array[num];
							num--;
							num4--;
							num3 = 2;
							continue;
						}
						case 7:
							if (num2 > this.ᜃ)
							{
								num3 = 5;
								continue;
							}
							goto IL_0140;
						case 8:
							goto IL_006A;
						}
						goto IL_003B;
						IL_006A:
						num3 = 6;
						continue;
						IL_0128:
						num4 = this.ᜃ;
						num3 = 8;
					}
				}
			}
			IL_0126:
			IL_0140:
			sprὋ.ᜀ(array, 0, A_2 / 2, A_0, A_1);
			return;
		}
		}
	}

	// Token: 0x06003852 RID: 14418 RVA: 0x002D9BE4 File Offset: 0x002D8BE4
	private new void ᜂ(byte[] A_0, int A_1, int A_2)
	{
		switch (0)
		{
		default:
		{
			int[] array;
			for (;;)
			{
				IL_003B:
				array = sprὋ.ᜃ(A_0, A_1, A_2);
				int num = 0;
				int num2 = A_2 / 4;
				for (;;)
				{
					IL_004A:
					if (true)
					{
					}
					int num3 = 7;
					for (;;)
					{
						int num4;
						switch (num3)
						{
						case 0:
							goto IL_012A;
						case 1:
							num2 -= this.ᜃ;
							num3 = 8;
							continue;
						case 2:
							goto IL_007C;
						case 3:
							goto IL_0128;
						case 4:
							num2 -= this.ᜃ;
							num += num2 - 1;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_004A;
							default:
								if (false)
								{
								}
								num3 = 0;
								continue;
							}
							break;
						case 5:
							goto IL_007C;
						case 6:
							if (num4 <= 0)
							{
								num3 = 1;
								continue;
							}
							array[num + this.ᜃ] -= array[num];
							num--;
							num4--;
							num3 = 5;
							continue;
						case 7:
							if (num2 > this.ᜃ)
							{
								num3 = 4;
								continue;
							}
							goto IL_0142;
						case 8:
							if (num2 <= 0)
							{
								num3 = 3;
								continue;
							}
							goto IL_012A;
						}
						goto IL_003B;
						IL_007C:
						num3 = 6;
						continue;
						IL_012A:
						num4 = this.ᜃ;
						num3 = 2;
					}
				}
			}
			IL_0128:
			IL_0142:
			sprὋ.ᜀ(array, 0, A_2 / 4, A_0, A_1);
			return;
		}
		}
	}

	// Token: 0x06003853 RID: 14419 RVA: 0x002D9D40 File Offset: 0x002D8D40
	private new void ᜁ(byte[] A_0, int A_1, int A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = (int)(this.ᜀ.ᜣ.ᜈ / 8);
				int num2 = A_2 / num;
				int num3 = A_2;
				int num4 = A_1;
				int num5 = 10;
				for (;;)
				{
					if (true)
					{
					}
					int num6;
					switch (num5)
					{
					case 0:
						goto IL_0188;
					case 1:
						goto IL_018A;
					case 2:
					{
						byte[] array = new byte[A_2];
						Buffer.BlockCopy(A_0, A_1, array, 0, A_2);
						num6 = 0;
						num5 = 8;
						continue;
					}
					case 3:
						goto IL_01A9;
					case 4:
						goto IL_0168;
					case 5:
						goto IL_0168;
					case 6:
						return;
					case 7:
					{
						if (num3 <= this.ᜃ)
						{
							num5 = 2;
							continue;
						}
						int num7 = this.ᜃ;
						num5 = 13;
						continue;
					}
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0188;
						default:
							if (false)
							{
							}
							goto IL_018A;
						}
						break;
					case 9:
						goto IL_01CF;
					case 10:
						goto IL_01A9;
					case 11:
					{
						int num7;
						if (num7 <= 0)
						{
							num5 = 14;
							continue;
						}
						int num8 = num4 + this.ᜃ;
						A_0[num8] += A_0[num4];
						num4++;
						num7--;
						num5 = 9;
						continue;
					}
					case 12:
					{
						if (num6 >= num2)
						{
							num5 = 6;
							continue;
						}
						int num9 = 0;
						num5 = 5;
						continue;
					}
					case 13:
						goto IL_01CF;
					case 14:
						num3 -= this.ᜃ;
						num5 = 3;
						continue;
					case 15:
					{
						int num9;
						if (num9 >= num)
						{
							num5 = 0;
							continue;
						}
						byte[] array;
						A_0[A_1 + num * num6 + num9] = array[(num - num9 - 1) * num2 + num6];
						num9++;
						num5 = 4;
						continue;
					}
					}
					break;
					IL_0168:
					num5 = 15;
					continue;
					IL_0188:
					num6++;
					num5 = 1;
					continue;
					IL_018A:
					num5 = 12;
					continue;
					IL_01A9:
					num5 = 7;
					continue;
					IL_01CF:
					num5 = 11;
				}
			}
			return;
		}
	}

	// Token: 0x06003854 RID: 14420 RVA: 0x002D9F6C File Offset: 0x002D8F6C
	private new void ᜀ(byte[] A_0, int A_1, int A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				byte[] array = new byte[A_2];
				Buffer.BlockCopy(A_0, A_1, array, 0, A_2);
				int num = (int)(this.ᜀ.ᜣ.ᜈ / 8);
				int num2 = A_2 / num;
				int num3 = 0;
				int num4 = 7;
				for (;;)
				{
					int num6;
					switch (num4)
					{
					case 0:
						goto IL_018D;
					case 1:
						num3++;
						num4 = 12;
						continue;
					case 2:
						goto IL_016B;
					case 3:
					{
						int num5 = A_1 + A_2 - this.ᜃ - 1;
						num6 = A_2;
						num4 = 4;
						continue;
					}
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_018B;
						default:
							if (false)
							{
							}
							goto IL_018D;
						}
						break;
					case 5:
					{
						if (num3 >= num2)
						{
							num4 = 3;
							continue;
						}
						int num7 = 0;
						num4 = 14;
						continue;
					}
					case 6:
						goto IL_01DA;
					case 7:
						goto IL_01B9;
					case 8:
						return;
					case 9:
						goto IL_018B;
					case 10:
						goto IL_016B;
					case 11:
					{
						int num7;
						if (num7 >= num)
						{
							num4 = 1;
							continue;
						}
						A_0[A_1 + (num - num7 - 1) * num2 + num3] = array[num * num3 + num7];
						num7++;
						num4 = 6;
						continue;
					}
					case 12:
						goto IL_01B9;
					case 13:
					{
						int num8;
						if (num8 <= 0)
						{
							num4 = 9;
							continue;
						}
						int num5;
						int num9 = num5 + this.ᜃ;
						A_0[num9] -= A_0[num5];
						num5--;
						num8--;
						num4 = 2;
						continue;
					}
					case 14:
						goto IL_01DA;
					case 15:
					{
						if (num6 <= this.ᜃ)
						{
							if (true)
							{
							}
							num4 = 8;
							continue;
						}
						int num8 = this.ᜃ;
						num4 = 10;
						continue;
					}
					}
					break;
					IL_016B:
					num4 = 13;
					continue;
					IL_018B:
					num6 -= this.ᜃ;
					num4 = 0;
					continue;
					IL_018D:
					num4 = 15;
					continue;
					IL_01B9:
					num4 = 5;
					continue;
					IL_01DA:
					num4 = 11;
				}
			}
			return;
		}
	}

	// Token: 0x06003855 RID: 14421 RVA: 0x002DA1A0 File Offset: 0x002D91A0
	private bool ᜏ(byte[] A_0, int A_1, int A_2, short A_3)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return false;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		if (this.ᜈ(A_0, A_1, A_2, A_3))
		{
			this.ᜊ(A_0, A_1, A_2);
			return true;
		}
		return false;
	}

	// Token: 0x06003856 RID: 14422 RVA: 0x002DA1F8 File Offset: 0x002D91F8
	private bool ᜎ(byte[] A_0, int A_1, int A_2, short A_3)
	{
		int num = 3;
		for (;;)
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
				switch (num)
				{
				case 0:
					if (A_2 <= 0)
					{
						num = 2;
						continue;
					}
					this.ᜊ(A_0, A_1, this.ᜄ);
					A_2 -= this.ᜄ;
					A_1 += this.ᜄ;
					num = 4;
					continue;
				case 1:
					goto IL_0065;
				case 2:
					return true;
				case 4:
					goto IL_0065;
				case 5:
					num = 1;
					continue;
				}
				goto IL_004E;
				IL_0065:
				if (true)
				{
				}
				num = 0;
				continue;
				IL_004E:
				if (!this.ᜉ(A_0, A_1, A_2, A_3))
				{
					return false;
				}
				break;
			}
			num = 5;
		}
		return true;
	}

	// Token: 0x06003857 RID: 14423 RVA: 0x002DA2C8 File Offset: 0x002D92C8
	private bool ᜇ(byte[] A_0, int A_1, int A_2, short A_3)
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
		this.ᜊ(A_0, A_1, A_2);
		return this.ᜌ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06003858 RID: 14424 RVA: 0x002DA318 File Offset: 0x002D9318
	private new bool ᜀ(byte[] A_0, int A_1, int A_2, short A_3)
	{
		byte[] array;
		for (;;)
		{
			if (true)
			{
			}
			array = new byte[A_2];
			Buffer.BlockCopy(A_0, 0, array, 0, A_2);
			int num = A_2;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num <= 0)
					{
						num2 = 1;
						continue;
					}
					this.ᜊ(array, A_1, this.ᜄ);
					num -= this.ᜄ;
					A_1 += this.ᜄ;
					num2 = 2;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A5;
					default:
						goto IL_0071;
					}
					break;
				case 2:
					goto IL_00A5;
				case 3:
					goto IL_0047;
				}
				break;
				IL_0047:
				num2 = 0;
				continue;
				IL_00A5:
				goto IL_0047;
			}
		}
		IL_0071:
		if (false)
		{
		}
		return this.ᜍ(array, 0, A_2, A_3);
	}

	// Token: 0x06003859 RID: 14425 RVA: 0x002DA3D8 File Offset: 0x002D93D8
	private bool ᜅ()
	{
		int num = 11;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_02D5;
			case 1:
				num = 22;
				continue;
			case 2:
				goto IL_0247;
			case 3:
				num = 17;
				continue;
			case 4:
				if ((this.ᜀ.ᜡ & TiffFlags.SWAB) == TiffFlags.SWAB)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0117;
					}
					if (false)
					{
					}
					num = 8;
					continue;
				}
				return true;
			case 5:
				if (this.ᜊ == spr\u21FD.PredictorType.ptHorAcc32)
				{
					num = 16;
					continue;
				}
				return true;
			case 6:
				goto IL_02D5;
			case 7:
				goto IL_0214;
			case 8:
				num = 19;
				continue;
			case 9:
			{
				short num2 = this.ᜀ.ᜣ.ᜈ;
				num = 18;
				continue;
			}
			case 10:
				goto IL_02D5;
			case 12:
				if ((this.ᜀ.ᜡ & TiffFlags.SWAB) == TiffFlags.SWAB)
				{
					num = 13;
					continue;
				}
				return true;
			case 13:
				this.ᜀ.ᜯ = sprὋ.PostDecodeMethodType.pdmNone;
				num = 7;
				continue;
			case 14:
				if (this.ᜂ == Predictor.HORIZONTAL)
				{
					num = 9;
					continue;
				}
				num = 15;
				continue;
			case 15:
				goto IL_0117;
			case 16:
				this.ᜊ = spr\u21FD.PredictorType.ptSwabHorAcc32;
				this.ᜀ.ᜯ = sprὋ.PostDecodeMethodType.pdmNone;
				num = 28;
				continue;
			case 17:
				if (!this.ᜃ())
				{
					num = 2;
					continue;
				}
				this.ᜈ = true;
				num = 14;
				continue;
			case 18:
			{
				short num2;
				if (num2 != 8)
				{
					num = 27;
					continue;
				}
				this.ᜊ = spr\u21FD.PredictorType.ptHorAcc8;
				num = 0;
				continue;
			}
			case 19:
				if (this.ᜊ == spr\u21FD.PredictorType.ptHorAcc16)
				{
					num = 25;
					continue;
				}
				num = 5;
				continue;
			case 20:
				this.ᜊ = spr\u21FD.PredictorType.ptFpAcc;
				this.ᜈ = false;
				num = 12;
				continue;
			case 21:
				goto IL_00BD;
			case 22:
			{
				short num2;
				if (num2 != 32)
				{
					num = 26;
					continue;
				}
				this.ᜊ = spr\u21FD.PredictorType.ptHorAcc32;
				num = 6;
				continue;
			}
			case 23:
			{
				short num2;
				if (num2 != 16)
				{
					if (true)
					{
					}
					num = 1;
					continue;
				}
				this.ᜊ = spr\u21FD.PredictorType.ptHorAcc16;
				num = 10;
				continue;
			}
			case 24:
				goto IL_02D5;
			case 25:
				this.ᜊ = spr\u21FD.PredictorType.ptSwabHorAcc16;
				this.ᜀ.ᜯ = sprὋ.PostDecodeMethodType.pdmNone;
				num = 21;
				continue;
			case 26:
				num = 24;
				continue;
			case 27:
				num = 23;
				continue;
			case 28:
				goto IL_01F8;
			}
			if (this.ᜇ())
			{
				num = 3;
				continue;
			}
			return false;
			IL_0117:
			if (this.ᜂ == Predictor.FLOATINGPOINT)
			{
				num = 20;
				continue;
			}
			break;
			IL_02D5:
			this.ᜈ = false;
			num = 4;
		}
		IL_00BD:
		return true;
		IL_01F8:
		IL_0214:
		return true;
		IL_0247:
		return false;
	}

	// Token: 0x0600385A RID: 14426 RVA: 0x002DA71C File Offset: 0x002D971C
	private bool ᜄ()
	{
		if (true)
		{
		}
		int num = 15;
		for (;;)
		{
			short num2;
			switch (num)
			{
			case 0:
				num = 7;
				continue;
			case 1:
				num = 16;
				continue;
			case 2:
				if (this.ᜂ == Predictor.HORIZONTAL)
				{
					num = 13;
					continue;
				}
				num = 14;
				continue;
			case 3:
				num = 8;
				continue;
			case 4:
				goto IL_0172;
			case 5:
				goto IL_0184;
			case 6:
				goto IL_0161;
			case 7:
				if (num2 != 32)
				{
					num = 3;
					continue;
				}
				this.ᜊ = spr\u21FD.PredictorType.ptHorDiff32;
				num = 11;
				continue;
			case 8:
				goto IL_0172;
			case 9:
				goto IL_0172;
			case 10:
				goto IL_01BE;
			case 11:
				goto IL_0172;
			case 12:
				if (num2 == 16)
				{
					this.ᜊ = spr\u21FD.PredictorType.ptHorDiff16;
					num = 4;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0161;
				default:
					if (false)
					{
					}
					num = 0;
					continue;
				}
				break;
			case 13:
				num2 = this.ᜀ.ᜣ.ᜈ;
				num = 6;
				continue;
			case 14:
				if (this.ᜂ == Predictor.FLOATINGPOINT)
				{
					num = 19;
					continue;
				}
				return true;
			case 16:
				if (!this.ᜃ())
				{
					num = 10;
					continue;
				}
				this.ᜉ = true;
				num = 2;
				continue;
			case 17:
				num = 12;
				continue;
			case 18:
				goto IL_011D;
			case 19:
				this.ᜊ = spr\u21FD.PredictorType.ptFpDiff;
				this.ᜉ = false;
				num = 18;
				continue;
			}
			if (this.ᜆ())
			{
				num = 1;
				continue;
			}
			break;
			IL_0161:
			if (num2 != 8)
			{
				num = 17;
				continue;
			}
			this.ᜊ = spr\u21FD.PredictorType.ptHorDiff8;
			num = 9;
			continue;
			IL_0172:
			this.ᜉ = false;
			num = 5;
		}
		return false;
		IL_011D:
		IL_0184:
		return true;
		IL_01BE:
		return false;
	}

	// Token: 0x0600385B RID: 14427 RVA: 0x002DA938 File Offset: 0x002D9938
	private bool ᜃ()
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			spr\u23C0 ᜣ;
			for (;;)
			{
				ᜣ = this.ᜀ.ᜣ;
				Predictor predictor = this.ᜂ;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (ᜣ.ᜈ != 8)
						{
							num2 = 16;
							continue;
						}
						goto IL_00A5;
					case 1:
						goto IL_030B;
					case 2:
						switch (predictor)
						{
						case Predictor.NONE:
							return true;
						case Predictor.HORIZONTAL:
							num2 = 0;
							continue;
						case Predictor.FLOATINGPOINT:
							num2 = 6;
							continue;
						default:
							num2 = 8;
							continue;
						}
						break;
					case 3:
						goto IL_02FD;
					case 4:
						if (ᜣ.ᜈ != 32)
						{
							num2 = 9;
							continue;
						}
						goto IL_00A5;
					case 5:
						this.ᜄ = this.ᜀ.\u171D();
						num2 = 14;
						continue;
					case 6:
						if (ᜣ.ᜉ != SampleFormat.IEEEFP)
						{
							num2 = 12;
							continue;
						}
						goto IL_00A5;
					case 7:
						num2 = 4;
						continue;
					case 8:
						num2 = 1;
						continue;
					case 9:
						goto IL_0175;
					case 10:
						if (ᜣ.ᜈ != 16)
						{
							if (true)
							{
							}
							num2 = 7;
							continue;
						}
						goto IL_00A5;
					case 11:
						return false;
					case 12:
						sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("\uda89ﺋ\ueb8d\uf48fﮑ\uf793\ue295\uf797\ue899쾛ﮝ풟힡풣", num), PdfNamedAction.b("첉\ue08b\ue18d\uf18f\ue691ﶓ\uf895ﾗ몙\uec9b\uf19d즟첡킣蚥誧睊\udeab쮭풯\udbb1ힳ습ힷ좹麻麽꺿귁냃\ue6c5믇뿉볋뻍뿏ꃑꃓ돕볗龎ꯛ럝铟諡쓣鷥\ud8e7韩쳫諭釯蛱闳훵黷闹軻鏽懿瘁", num), new object[] { ᜣ.ᜉ });
						num2 = 11;
						continue;
					case 13:
						this.ᜃ = (int)((ᜣ.\u1718 == PlanarConfig.CONTIG) ? ᜣ.ᜏ : 1);
						num2 = 15;
						continue;
					case 14:
						goto IL_01EA;
					case 15:
						if (this.ᜀ.ᜧ())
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
								num2 = 5;
								continue;
							}
						}
						this.ᜄ = this.ᜀ.ᜮ();
						num2 = 3;
						continue;
					case 16:
						num2 = 10;
						continue;
					}
					break;
					IL_00A5:
					num2 = 13;
				}
			}
			return false;
			IL_0175:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("\uda89ﺋ\ueb8d\uf48fﮑ\uf793\ue295\uf797\ue899쾛ﮝ풟힡풣", num), PdfNamedAction.b("슉\ue38bﲍ憐\ue891ﮓ\uf895\uec97ﮙ\uf09b뺝쒟쮡슣삥춧\ud8a9즫삭펯\udbb1\udab3통颷颹\uecbb첽ꖿꛁ귃ꗅ볇ꗉ뻋\ueccd\uf0cf병믓ꋕ\uf8d7꧙\ua9db껝郟跡難鋥跧軩쳫駭駯蛱鳳훵菷쫹臻폽拿欁瀃★笇欉愋縍簏眑朓", num), new object[] { ᜣ.ᜈ });
			return false;
			IL_01EA:
			IL_02FD:
			return true;
			IL_030B:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("\uda89ﺋ\ueb8d\uf48fﮑ\uf793\ue295\uf797\ue899쾛ﮝ풟힡풣", num), PdfNamedAction.b("ꢉ\udc8bﲍ\uf58f\uf691ﶓ\uf595\uec97\uf599\uee9b벝肟풡얣쪥\udda7쾩貫햭肯쾱钳\ud8b5ힷ캹鲻춽떿닁듃꧅뫇뻉꧋\uaacd", num), new object[] { this.ᜂ });
			return false;
		}
		}
	}

	// Token: 0x0600385C RID: 14428 RVA: 0x002DAC58 File Offset: 0x002D9C58
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u21FD()
	{
		int num = 1;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		spr\u21FD.ᜁ = new sprᜃ[]
		{
			new sprᜃ(TiffTag.PREDICTOR, 1, 1, TiffType.SHORT, 66, false, false, PdfNamedAction.b("⽾\uf380\ue682\ue184\uee86\uea88ﾊ\ue28cﶎ", num))
		};
	}

	// Token: 0x04002A34 RID: 10804
	public new const int ᜀ = 66;

	// Token: 0x04002A35 RID: 10805
	private new static readonly sprᜃ[] ᜁ;

	// Token: 0x04002A36 RID: 10806
	private new Predictor ᜂ;

	// Token: 0x04002A37 RID: 10807
	private new int ᜃ;

	// Token: 0x04002A38 RID: 10808
	private new int ᜄ;

	// Token: 0x04002A39 RID: 10809
	private new spr\u1C31 ᜅ;

	// Token: 0x04002A3A RID: 10810
	private new spr\u1C31 ᜆ;

	// Token: 0x04002A3B RID: 10811
	private spr\u1C31 ᜇ;

	// Token: 0x04002A3C RID: 10812
	private new bool ᜈ;

	// Token: 0x04002A3D RID: 10813
	private new bool ᜉ;

	// Token: 0x04002A3E RID: 10814
	private spr\u21FD.PredictorType ᜊ;

	// Token: 0x0200074A RID: 1866
	private enum PredictorType
	{
		// Token: 0x04002A40 RID: 10816
		ptNone,
		// Token: 0x04002A41 RID: 10817
		ptHorAcc8,
		// Token: 0x04002A42 RID: 10818
		ptHorAcc16,
		// Token: 0x04002A43 RID: 10819
		ptHorAcc32,
		// Token: 0x04002A44 RID: 10820
		ptSwabHorAcc16,
		// Token: 0x04002A45 RID: 10821
		ptSwabHorAcc32,
		// Token: 0x04002A46 RID: 10822
		ptHorDiff8,
		// Token: 0x04002A47 RID: 10823
		ptHorDiff16,
		// Token: 0x04002A48 RID: 10824
		ptHorDiff32,
		// Token: 0x04002A49 RID: 10825
		ptFpAcc,
		// Token: 0x04002A4A RID: 10826
		ptFpDiff
	}
}
