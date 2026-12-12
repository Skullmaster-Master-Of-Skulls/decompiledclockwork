using System;
using System.IO;
using Spire.Pdf.General.Paper.Word.Doc.Structures;

// Token: 0x02000B1B RID: 2843
internal class spr\u2279 : sprᲾ
{
	// Token: 0x0600590D RID: 22797 RVA: 0x0047B2FC File Offset: 0x0047A2FC
	public short ᜂ()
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
		return this.ᜀ;
	}

	// Token: 0x0600590E RID: 22798 RVA: 0x0047B340 File Offset: 0x0047A340
	public void ᜀ(short A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x0600590F RID: 22799 RVA: 0x0047B384 File Offset: 0x0047A384
	public byte[] ᜄ()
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
		return this.ᜁ;
	}

	// Token: 0x06005910 RID: 22800 RVA: 0x0047B3C8 File Offset: 0x0047A3C8
	public void ᜁ(byte[] A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x06005911 RID: 22801 RVA: 0x0047B40C File Offset: 0x0047A40C
	public spr\u23AA ᜀ()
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
		return this.ᜃ;
	}

	// Token: 0x06005912 RID: 22802 RVA: 0x0047B450 File Offset: 0x0047A450
	public void ᜀ(spr\u23AA A_0)
	{
		for (;;)
		{
			this.ᜃ = A_0;
			this.ᜀ(0);
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					SprmEnum sprmEnum;
					if (sprmEnum != SprmEnum.sprmPChgTabs)
					{
						num = 5;
						continue;
					}
					this.ᜀ(1);
					num = 6;
					continue;
				}
				case 1:
					return;
				case 2:
					if (spr\u23AA.SpraType.Variable == this.ᜃ.ᜁ())
					{
						num = 3;
						continue;
					}
					return;
				case 3:
				{
					this.ᜀ(1);
					SprmEnum sprmEnum = (SprmEnum)this.ᜃ.ᜀ();
					num = 0;
					continue;
				}
				case 4:
				{
					SprmEnum sprmEnum;
					if (sprmEnum != SprmEnum.sprmTDefTable)
					{
						num = 1;
						continue;
					}
					goto IL_0055;
				}
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0055;
					default:
						if (false)
						{
						}
						num = 4;
						continue;
					}
					break;
				case 6:
					goto IL_00B2;
				}
				break;
			}
		}
		IL_0055:
		if (true)
		{
		}
		this.ᜀ(2);
		return;
		IL_00B2:;
	}

	// Token: 0x06005913 RID: 22803 RVA: 0x0047B554 File Offset: 0x0047A554
	internal spr\u2279()
	{
		this.ᜀ(new spr\u23AA());
		this.ᜁ = null;
		this.ᜀ = 0;
	}

	// Token: 0x06005914 RID: 22804 RVA: 0x0047B58C File Offset: 0x0047A58C
	internal byte[] ᜃ()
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

	// Token: 0x06005915 RID: 22805 RVA: 0x0047B5D0 File Offset: 0x0047A5D0
	internal void ᜀ(byte[] A_0)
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
		this.ᜁ(A_0);
	}

	// Token: 0x06005916 RID: 22806 RVA: 0x0047B614 File Offset: 0x0047A614
	internal short ᜁ()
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
		return (short)(this.ᜄ().Length + 2);
	}

	// Token: 0x06005917 RID: 22807 RVA: 0x0047B65C File Offset: 0x0047A65C
	protected override void ᜀ(BinaryReader A_0)
	{
		for (;;)
		{
			this.ᜀ().ᜉ(A_0);
			spr\u23AA.SpraType spraType = this.ᜀ().ᜁ();
			int num = 29;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					SprmEnum sprmEnum;
					if (sprmEnum <= SprmEnum.sprmTDefTable)
					{
						num = 26;
						continue;
					}
					num = 1;
					continue;
				}
				case 1:
				{
					SprmEnum sprmEnum;
					if (sprmEnum <= SprmEnum.sprmTBrcRightCv)
					{
						num = 2;
						continue;
					}
					num = 6;
					continue;
				}
				case 2:
					num = 30;
					continue;
				case 3:
					num = 34;
					continue;
				case 4:
					goto IL_014D;
				case 5:
					goto IL_0258;
				case 6:
				{
					SprmEnum sprmEnum;
					if (sprmEnum != SprmEnum.sprmTCellPaddingDefault)
					{
						num = 17;
						continue;
					}
					goto IL_0193;
				}
				case 7:
					num = 5;
					continue;
				case 8:
					num = 20;
					continue;
				case 9:
					num = 24;
					continue;
				case 10:
					goto IL_028A;
				case 11:
					goto IL_02C0;
				case 12:
				{
					SprmEnum sprmEnum;
					if (sprmEnum != SprmEnum.sprmTTableBorders80)
					{
						num = 27;
						continue;
					}
					goto IL_0193;
				}
				case 13:
					goto IL_0400;
				case 14:
					num = 16;
					continue;
				case 15:
					goto IL_0126;
				case 16:
					goto IL_0258;
				case 17:
					num = 23;
					continue;
				case 18:
					num = 33;
					continue;
				case 19:
					num = 11;
					continue;
				case 20:
					goto IL_0258;
				case 21:
					goto IL_02D7;
				case 22:
				{
					SprmEnum sprmEnum;
					if (sprmEnum != SprmEnum.sprmPTIstdInfo)
					{
						num = 18;
						continue;
					}
					goto IL_0193;
				}
				case 23:
				{
					SprmEnum sprmEnum;
					if (sprmEnum != SprmEnum.sprmTDefTableShdRaw)
					{
						num = 14;
						continue;
					}
					goto IL_0193;
				}
				case 24:
				{
					SprmEnum sprmEnum;
					switch (sprmEnum)
					{
					case SprmEnum.sprmTBrcTopCv:
					case SprmEnum.sprmTBrcLeftCv:
					case SprmEnum.sprmTBrcBottomCv:
					case SprmEnum.sprmTBrcRightCv:
						goto IL_0193;
					default:
						num = 8;
						continue;
					}
					break;
				}
				case 25:
					goto IL_0253;
				case 26:
					num = 28;
					continue;
				case 27:
					num = 35;
					continue;
				case 28:
				{
					SprmEnum sprmEnum;
					if (sprmEnum <= SprmEnum.sprmPTIstdInfo)
					{
						num = 3;
						continue;
					}
					num = 12;
					continue;
				}
				case 29:
					switch (spraType)
					{
					case spr\u23AA.SpraType.ToggleOperand:
					case spr\u23AA.SpraType.Byte1:
						this.ᜂ = 1;
						num = 13;
						continue;
					case spr\u23AA.SpraType.Byte2:
					case spr\u23AA.SpraType.Byte24:
					case spr\u23AA.SpraType.Byte25:
						this.ᜂ = 2;
						num = 4;
						continue;
					case spr\u23AA.SpraType.Byte4:
						this.ᜂ = 4;
						num = 15;
						continue;
					case spr\u23AA.SpraType.Variable:
					{
						SprmEnum sprmEnum = (SprmEnum)this.ᜀ().ᜀ();
						num = 0;
						continue;
					}
					case spr\u23AA.SpraType.Byte3:
						this.ᜂ = 3;
						num = 21;
						continue;
					default:
						num = 19;
						continue;
					}
					break;
				case 30:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_042B;
					default:
					{
						if (false)
						{
						}
						SprmEnum sprmEnum;
						if (sprmEnum != SprmEnum.sprmTTableBorders)
						{
							num = 9;
							continue;
						}
						goto IL_0193;
					}
					}
					break;
				case 31:
					goto IL_01C5;
				case 32:
					num = 22;
					continue;
				case 33:
					if (true)
					{
					}
					goto IL_0258;
				case 34:
				{
					SprmEnum sprmEnum;
					if (sprmEnum != SprmEnum.sprmPChgTabs)
					{
						num = 32;
						continue;
					}
					goto IL_0193;
				}
				case 35:
				{
					SprmEnum sprmEnum;
					if (sprmEnum != SprmEnum.sprmTDefTable)
					{
						num = 7;
						continue;
					}
					this.ᜂ = sprῖ.ᜁ(A_0) - 1;
					A_0.BaseStream.Position -= 2L;
					this.ᜀ(2);
					num = 25;
					continue;
				}
				}
				break;
				IL_0193:
				this.ᜂ = (int)sprῖ.ᜀ(A_0);
				A_0.BaseStream.Position -= 1L;
				this.ᜀ(1);
				num = 31;
				continue;
				IL_0258:
				this.ᜂ = (int)A_0.ReadByte();
				A_0.BaseStream.Position -= 1L;
				this.ᜀ(1);
				num = 10;
			}
		}
		IL_0126:
		IL_014D:
		IL_01C5:
		IL_0253:
		IL_028A:
		IL_02C0:
		IL_02D7:
		IL_0400:
		IL_042B:
		this.ᜁ(A_0.ReadBytes(this.ᜂ + (int)this.ᜂ()));
	}

	// Token: 0x06005918 RID: 22808 RVA: 0x0047BAB0 File Offset: 0x0047AAB0
	protected override void ᜀ(BinaryWriter A_0)
	{
		for (;;)
		{
			SprmEnum sprmEnum = (SprmEnum)this.ᜀ().ᜀ();
			sprῖ.ᜀ(A_0, (int)sprmEnum);
			spr\u23AA.SpraType spraType = this.ᜀ().ᜁ();
			if (true)
			{
			}
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_015C:
				num = 1;
				break;
			default:
				if (false)
				{
				}
				num = 0;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (spraType == spr\u23AA.SpraType.Variable)
					{
						num = 22;
						continue;
					}
					goto IL_0221;
				case 1:
					if (sprmEnum != SprmEnum.sprmTTableBorders)
					{
						num = 27;
						continue;
					}
					goto IL_0221;
				case 2:
					if (this.ᜄ() != null)
					{
						num = 20;
						continue;
					}
					return;
				case 3:
					num = 17;
					continue;
				case 4:
					if (sprmEnum != SprmEnum.sprmTBrcLeftCv)
					{
						num = 11;
						continue;
					}
					goto IL_0221;
				case 5:
					num = 10;
					continue;
				case 6:
					if (sprmEnum != SprmEnum.sprmPTIstdInfo)
					{
						num = 18;
						continue;
					}
					goto IL_0221;
				case 7:
					num = 9;
					continue;
				case 8:
					if (sprmEnum != SprmEnum.sprmTBrcTopCv)
					{
						num = 3;
						continue;
					}
					goto IL_0221;
				case 9:
					if (sprmEnum != SprmEnum.sprmTTableBorders80)
					{
						num = 24;
						continue;
					}
					goto IL_0221;
				case 10:
					if (sprmEnum != SprmEnum.sprmTDefTableShdRaw)
					{
						num = 21;
						continue;
					}
					goto IL_0221;
				case 11:
					num = 8;
					continue;
				case 12:
					num = 26;
					continue;
				case 13:
					if (sprmEnum != SprmEnum.sprmTDefTable)
					{
						num = 25;
						continue;
					}
					goto IL_0221;
				case 14:
					if (sprmEnum != SprmEnum.sprmPChgTabs)
					{
						num = 7;
						continue;
					}
					goto IL_0221;
				case 15:
					return;
				case 16:
					num = 19;
					continue;
				case 17:
					if (sprmEnum != SprmEnum.sprmTBrcRightCv)
					{
						num = 16;
						continue;
					}
					goto IL_0221;
				case 18:
					sprῖ.ᜀ(A_0, (int)(this.ᜁ() - 2));
					num = 23;
					continue;
				case 19:
					if (sprmEnum != SprmEnum.sprmTBrcBottomCv)
					{
						num = 12;
						continue;
					}
					goto IL_0221;
				case 20:
					A_0.Write(this.ᜄ());
					num = 15;
					continue;
				case 21:
					num = 6;
					continue;
				case 22:
					num = 13;
					continue;
				case 23:
					goto IL_0221;
				case 24:
					goto IL_015C;
				case 25:
					num = 14;
					continue;
				case 26:
					if (sprmEnum != SprmEnum.sprmTCellPaddingDefault)
					{
						num = 5;
						continue;
					}
					goto IL_0221;
				case 27:
					num = 4;
					continue;
				}
				break;
				IL_0221:
				num = 2;
			}
		}
	}

	// Token: 0x06005919 RID: 22809 RVA: 0x0047BD90 File Offset: 0x0047AD90
	public override bool ᜀ(object A_0)
	{
		spr\u2279 spr_u;
		for (;;)
		{
			spr_u = A_0 as spr\u2279;
			int num = 10;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0144;
				case 1:
					return true;
				case 2:
				{
					if (this.ᜄ().Length != spr_u.ᜄ().Length)
					{
						num = 4;
						continue;
					}
					int num2 = 0;
					goto IL_01DA;
				}
				case 3:
					if (this.ᜄ() != null)
					{
						num = 17;
						continue;
					}
					goto IL_0121;
				case 4:
					return false;
				case 5:
					goto IL_0144;
				case 6:
					goto IL_0142;
				case 7:
					if (this.ᜀ().ᜀ() != spr_u.ᜀ().ᜀ())
					{
						num = 15;
						continue;
					}
					num = 3;
					continue;
				case 8:
					if (spr_u.ᜄ() != null)
					{
						num = 12;
						continue;
					}
					goto IL_0121;
				case 9:
					return false;
				case 10:
					if (spr_u == null)
					{
						num = 11;
						continue;
					}
					if (true)
					{
					}
					num = 7;
					continue;
				case 11:
					return false;
				case 12:
					num = 2;
					continue;
				case 13:
				{
					int num2;
					if (num2 < this.ᜄ().Length)
					{
						num = 16;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01DA;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				}
				case 14:
					if (this.ᜄ() == null)
					{
						num = 6;
						continue;
					}
					return false;
				case 15:
					return false;
				case 16:
				{
					int num2;
					if (this.ᜄ()[num2] != spr_u.ᜄ()[num2])
					{
						num = 9;
						continue;
					}
					num2++;
					num = 0;
					continue;
				}
				case 17:
					num = 8;
					continue;
				}
				break;
				IL_0121:
				num = 14;
				continue;
				IL_0144:
				num = 13;
				continue;
				IL_01DA:
				num = 5;
			}
		}
		return false;
		IL_0142:
		return spr_u.ᜄ() == null;
	}

	// Token: 0x04003E9C RID: 16028
	private new short ᜀ;

	// Token: 0x04003E9D RID: 16029
	private byte[] ᜁ;

	// Token: 0x04003E9E RID: 16030
	private int ᜂ;

	// Token: 0x04003E9F RID: 16031
	private spr\u23AA ᜃ = new spr\u23AA();
}
