using System;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic.Internal;

// Token: 0x02000484 RID: 1156
internal class spr\u25F1
{
	// Token: 0x06001EC5 RID: 7877 RVA: 0x00184BDC File Offset: 0x00183BDC
	public spr\u25F1(spr\u1A55 A_0, bool A_1)
	{
		this.ᜁ = A_0;
		if (A_0.ᜍ)
		{
			this.ᜄ = A_0.\u1733;
			if (A_1)
			{
				this.ᜂ = spr\u1DA9.ᜃ(A_0.\u1714 * A_0.\u1716, spr\u1BA7.ᜀ(A_0.\u1715, this.ᜄ));
				this.ᜂ.ᜀ(A_0);
				return;
			}
			this.ᜃ = spr\u1DA9.ᜁ(A_0.\u1714 * A_0.\u1716, this.ᜄ);
		}
	}

	// Token: 0x06001EC6 RID: 7878 RVA: 0x00184C68 File Offset: 0x00183C68
	public void ᜀ(J_BUF_MODE A_0)
	{
		for (;;)
		{
			int num = 9;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜂ == null)
					{
						num = 13;
						continue;
					}
					goto IL_0153;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0070;
					default:
						if (false)
						{
						}
						this.ᜁ.ᜀ(J_MESSAGE_CODE.JERR_BAD_BUFFER_MODE);
						num = 17;
						continue;
					}
					break;
				case 2:
					this.ᜃ = this.ᜂ.ᜀ(0, this.ᜄ);
					num = 7;
					continue;
				case 3:
					this.ᜀ = spr\u25F1.ProcessorType.OnePass;
					num = 5;
					continue;
				case 4:
					goto IL_0153;
				case 5:
					if (this.ᜃ == null)
					{
						num = 2;
						continue;
					}
					goto IL_020E;
				case 6:
					goto IL_016A;
				case 7:
					goto IL_020C;
				case 8:
					goto IL_0181;
				case 9:
					switch (A_0)
					{
					case J_BUF_MODE.JBUF_PASS_THRU:
						num = 15;
						continue;
					case J_BUF_MODE.JBUF_SAVE_SOURCE:
						goto IL_016A;
					case J_BUF_MODE.JBUF_CRANK_DEST:
						num = 16;
						continue;
					case J_BUF_MODE.JBUF_SAVE_AND_PASS:
						num = 0;
						continue;
					}
					goto IL_0070;
				case 10:
					goto IL_0165;
				case 11:
					goto IL_0198;
				case 12:
					num = 6;
					continue;
				case 13:
					if (true)
					{
					}
					this.ᜁ.ᜀ(J_MESSAGE_CODE.JERR_BAD_BUFFER_MODE);
					num = 4;
					continue;
				case 14:
					goto IL_0129;
				case 15:
					if (this.ᜁ.ᜍ)
					{
						num = 3;
						continue;
					}
					this.ᜀ = spr\u25F1.ProcessorType.Upsample;
					num = 11;
					continue;
				case 16:
					if (this.ᜂ == null)
					{
						num = 1;
						continue;
					}
					goto IL_0117;
				case 17:
					goto IL_0117;
				}
				break;
				IL_0070:
				num = 12;
				continue;
				IL_0117:
				this.ᜀ = spr\u25F1.ProcessorType.SecondPass;
				num = 14;
				continue;
				IL_0153:
				this.ᜀ = spr\u25F1.ProcessorType.PrePass;
				num = 10;
				continue;
				IL_016A:
				this.ᜁ.ᜀ(J_MESSAGE_CODE.JERR_BAD_BUFFER_MODE);
				num = 8;
			}
		}
		IL_0129:
		IL_0165:
		IL_0181:
		IL_0198:
		IL_020C:
		IL_020E:
		this.ᜅ = (this.ᜆ = 0);
	}

	// Token: 0x06001EC7 RID: 7879 RVA: 0x00184E94 File Offset: 0x00183E94
	public void ᜁ(sprừ[] A_0, ref int A_1, int A_2, byte[][] A_3, ref int A_4, int A_5)
	{
		for (;;)
		{
			spr\u25F1.ProcessorType processorType = this.ᜀ;
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 1:
					goto IL_00A2;
				case 2:
					if (true)
					{
					}
					switch (processorType)
					{
					case spr\u25F1.ProcessorType.OnePass:
						goto IL_00B1;
					case spr\u25F1.ProcessorType.PrePass:
						goto IL_008B;
					case spr\u25F1.ProcessorType.Upsample:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							goto IL_006B;
						}
						break;
					case spr\u25F1.ProcessorType.SecondPass:
						goto IL_00A4;
					default:
						num = 0;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_006B:
		if (false)
		{
		}
		this.ᜁ.ᝋ.ᜀ(A_0, ref A_1, A_2, A_3, ref A_4, A_5);
		return;
		IL_008B:
		this.ᜀ(A_0, ref A_1, A_2, ref A_4);
		return;
		IL_00A2:
		this.ᜁ.ᜀ(J_MESSAGE_CODE.JERR_NOTIMPL);
		return;
		IL_00A4:
		this.ᜀ(A_3, ref A_4, A_5);
		return;
		IL_00B1:
		this.ᜀ(A_0, ref A_1, A_2, A_3, ref A_4, A_5);
	}

	// Token: 0x06001EC8 RID: 7880 RVA: 0x00184F70 File Offset: 0x00183F70
	private void ᜀ(sprừ[] A_0, ref int A_1, int A_2, byte[][] A_3, ref int A_4, int A_5)
	{
		int num;
		for (;;)
		{
			num = A_5 - A_4;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = this.ᜄ;
					num2 = 1;
					continue;
				case 1:
					goto IL_004F;
				case 2:
					if (num > this.ᜄ)
					{
						num2 = 0;
						continue;
					}
					goto IL_0075;
				}
				break;
			}
		}
		IL_004F:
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
			break;
		}
		IL_0075:
		int num3 = 0;
		this.ᜁ.ᝋ.ᜀ(A_0, ref A_1, A_2, this.ᜃ, ref num3, num);
		this.ᜁ.ᝍ.ᜀ(this.ᜃ, 0, A_3, A_4, num3);
		A_4 += num3;
	}

	// Token: 0x06001EC9 RID: 7881 RVA: 0x00185034 File Offset: 0x00184034
	private void ᜀ(sprừ[] A_0, ref int A_1, int A_2, ref int A_3)
	{
		int num = 4;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			case 1:
				goto IL_002A;
			default:
				goto IL_002A;
			}
			IL_005A:
			if (this.ᜆ == 0)
			{
				num = 6;
				continue;
			}
			goto IL_011D;
			goto IL_005A;
			IL_011D:
			int num2 = this.ᜆ;
			this.ᜁ.ᝋ.ᜀ(A_0, ref A_1, A_2, this.ᜃ, ref this.ᜆ, this.ᜄ);
			if (true)
			{
			}
			num = 5;
			continue;
			IL_002A:
			if (false)
			{
			}
			switch (num)
			{
			case 0:
				if (this.ᜆ >= this.ᜄ)
				{
					num = 2;
					continue;
				}
				return;
			case 1:
				goto IL_006F;
			case 2:
				this.ᜅ += this.ᜄ;
				this.ᜆ = 0;
				num = 3;
				continue;
			case 3:
				return;
			case 5:
				if (this.ᜆ > num2)
				{
					num = 8;
					continue;
				}
				goto IL_006F;
			case 6:
				this.ᜃ = this.ᜂ.ᜀ(this.ᜅ, this.ᜄ);
				num = 7;
				continue;
			case 7:
				goto IL_011D;
			case 8:
			{
				int num3 = this.ᜆ - num2;
				this.ᜁ.ᝍ.ᜀ(this.ᜃ, num2, null, 0, num3);
				A_3 += num3;
				num = 1;
				continue;
			}
			}
			goto IL_005A;
			IL_006F:
			num = 0;
		}
	}

	// Token: 0x06001ECA RID: 7882 RVA: 0x001851BC File Offset: 0x001841BC
	private void ᜀ(byte[][] A_0, ref int A_1, int A_2)
	{
		int num = 2;
		for (;;)
		{
			int num2;
			int num3;
			switch (num)
			{
			case 0:
				goto IL_014A;
			case 1:
				this.ᜅ += this.ᜄ;
				this.ᜆ = 0;
				num = 11;
				continue;
			case 3:
				if (num2 > num3)
				{
					num = 4;
					continue;
				}
				goto IL_014A;
			case 4:
				num2 = num3;
				num = 0;
				continue;
			case 5:
				num2 = num3;
				num = 8;
				continue;
			case 6:
				this.ᜃ = this.ᜂ.ᜀ(this.ᜅ, this.ᜄ);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_017E;
				}
				if (true)
				{
				}
				if (false)
				{
				}
				num = 10;
				continue;
			case 7:
				if (this.ᜆ >= this.ᜄ)
				{
					num = 1;
					continue;
				}
				return;
			case 8:
				goto IL_0064;
			case 9:
				if (num2 > num3)
				{
					num = 5;
					continue;
				}
				goto IL_0064;
			case 10:
				goto IL_0093;
			case 11:
				return;
			}
			if (this.ᜆ == 0)
			{
				num = 6;
				continue;
			}
			goto IL_0093;
			IL_0064:
			num3 = this.ᜁ.\u1715 - this.ᜅ;
			num = 3;
			continue;
			IL_0093:
			num2 = this.ᜄ - this.ᜆ;
			num3 = A_2 - A_1;
			num = 9;
			continue;
			IL_017E:
			num = 7;
			continue;
			IL_014A:
			this.ᜁ.ᝍ.ᜀ(this.ᜃ, this.ᜆ, A_0, A_1, num2);
			A_1 += num2;
			this.ᜆ += num2;
			goto IL_017E;
		}
	}

	// Token: 0x04001AE4 RID: 6884
	private spr\u25F1.ProcessorType ᜀ;

	// Token: 0x04001AE5 RID: 6885
	private spr\u1A55 ᜁ;

	// Token: 0x04001AE6 RID: 6886
	private spr\u2544<byte> ᜂ;

	// Token: 0x04001AE7 RID: 6887
	private byte[][] ᜃ;

	// Token: 0x04001AE8 RID: 6888
	private int ᜄ;

	// Token: 0x04001AE9 RID: 6889
	private int ᜅ;

	// Token: 0x04001AEA RID: 6890
	private int ᜆ;

	// Token: 0x02000485 RID: 1157
	private enum ProcessorType
	{
		// Token: 0x04001AEC RID: 6892
		OnePass,
		// Token: 0x04001AED RID: 6893
		PrePass,
		// Token: 0x04001AEE RID: 6894
		Upsample,
		// Token: 0x04001AEF RID: 6895
		SecondPass
	}
}
