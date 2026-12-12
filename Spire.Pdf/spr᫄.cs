using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x02000C32 RID: 3122
internal class spr\u1AC4 : BinaryReader
{
	// Token: 0x060060B2 RID: 24754 RVA: 0x004CDE18 File Offset: 0x004CCE18
	internal void ᜀ()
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
		this.ᜂ = 0;
		this.ᜃ = new byte[this.ᜁ];
	}

	// Token: 0x060060B3 RID: 24755 RVA: 0x004CDE6C File Offset: 0x004CCE6C
	public virtual int ᜃ()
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
		return this.ᜂ;
	}

	// Token: 0x060060B4 RID: 24756 RVA: 0x004CDEB0 File Offset: 0x004CCEB0
	public virtual void ᜀ(int A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x060060B5 RID: 24757 RVA: 0x004CDEF4 File Offset: 0x004CCEF4
	public virtual long ᜄ()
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
		return this.ᜀ.\u1714;
	}

	// Token: 0x060060B6 RID: 24758 RVA: 0x004CDF3C File Offset: 0x004CCF3C
	public virtual long ᜂ()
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
		return this.ᜀ.\u1718;
	}

	// Token: 0x060060B7 RID: 24759 RVA: 0x004CDF84 File Offset: 0x004CCF84
	public spr\u1AC4(Stream A_0)
		: base(A_0)
	{
		this.ᜀ();
		this.ᜆ = A_0;
		this.ᜀ.ᜄ();
		this.ᜅ = false;
		this.ᜀ.ᜑ = this.ᜃ;
		this.ᜀ.\u1712 = 0;
		this.ᜀ.\u1713 = 0;
	}

	// Token: 0x060060B8 RID: 24760 RVA: 0x004CE004 File Offset: 0x004CD004
	public spr\u1AC4(Stream A_0, int A_1)
		: base(A_0)
	{
		this.ᜀ();
		this.ᜆ = A_0;
		this.ᜀ.ᜁ(A_1);
		this.ᜅ = true;
		this.ᜀ.ᜑ = this.ᜃ;
		this.ᜀ.\u1712 = 0;
		this.ᜀ.\u1713 = 0;
	}

	// Token: 0x060060B9 RID: 24761 RVA: 0x004CE084 File Offset: 0x004CD084
	public virtual int ᜁ()
	{
		if (this.ᜀ(this.ᜄ, 0, 1) == -1)
		{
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
			return -1;
		}
		return (int)(this.ᜄ[0] & byte.MaxValue);
	}

	// Token: 0x060060BA RID: 24762 RVA: 0x004CE0E4 File Offset: 0x004CD0E4
	public int ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 8;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 30;
				continue;
			case 1:
				return -1;
			case 2:
				num2 = 8;
				continue;
			case 3:
				num2 = 15;
				continue;
			case 5:
				num2 = 27;
				continue;
			case 6:
				num2 = 26;
				continue;
			case 7:
				if (this.ᜀ.\u1713 == 0)
				{
					if (true)
					{
					}
					num2 = 13;
					continue;
				}
				goto IL_02AC;
			case 8:
				goto IL_01BB;
			case 9:
				this.ᜀ.\u1713 = 0;
				this.ᜇ = true;
				num2 = 14;
				continue;
			case 10:
				goto IL_023A;
			case 11:
				this.ᜀ.\u1712 = 0;
				this.ᜀ.\u1713 = spr\u22E9.ᜀ(this.ᜆ, this.ᜃ, 0, this.ᜁ);
				num2 = 18;
				continue;
			case 12:
				return 0;
			case 13:
				num2 = 29;
				continue;
			case 14:
				goto IL_02AC;
			case 15:
			{
				int num3;
				if (num3 != 1)
				{
					num2 = 6;
					continue;
				}
				goto IL_02EB;
			}
			case 16:
				goto IL_00C5;
			case 17:
			{
				if (this.ᜅ)
				{
					num2 = 33;
					continue;
				}
				int num3 = this.ᜀ.ᜂ(this.ᜂ);
				num2 = 23;
				continue;
			}
			case 18:
				if (this.ᜀ.\u1713 == -1)
				{
					num2 = 9;
					continue;
				}
				goto IL_02AC;
			case 19:
				if (this.ᜀ.\u1717 == A_2)
				{
					num2 = 0;
					continue;
				}
				goto IL_03F7;
			case 20:
				goto IL_035A;
			case 21:
			{
				int num3;
				if (num3 != 0)
				{
					num2 = 3;
					continue;
				}
				goto IL_02EB;
			}
			case 22:
				goto IL_0337;
			case 23:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_035A;
				default:
					if (false)
					{
					}
					goto IL_0337;
				}
				break;
			case 24:
				return -1;
			case 25:
				if (this.ᜇ)
				{
					num2 = 5;
					continue;
				}
				goto IL_01CE;
			case 26:
				if (!this.ᜅ)
				{
					num2 = 2;
					continue;
				}
				num2 = 16;
				continue;
			case 27:
				if (this.ᜀ.\u1717 == A_2)
				{
					num2 = 24;
					continue;
				}
				goto IL_01CE;
			case 28:
				if (this.ᜇ)
				{
					num2 = 20;
					continue;
				}
				goto IL_00D8;
			case 29:
				if (!this.ᜇ)
				{
					num2 = 11;
					continue;
				}
				goto IL_02AC;
			case 30:
			{
				int num3;
				if (num3 != 0)
				{
					num2 = 10;
					continue;
				}
				goto IL_017D;
			}
			case 31:
				goto IL_017D;
			case 32:
			{
				int num3;
				if (num3 == -5)
				{
					num2 = 1;
					continue;
				}
				goto IL_00D8;
			}
			case 33:
			{
				int num3 = this.ᜀ.ᜃ(this.ᜂ);
				num2 = 22;
				continue;
			}
			}
			if (A_2 == 0)
			{
				num2 = 12;
				continue;
			}
			this.ᜀ.\u1715 = A_0;
			this.ᜀ.\u1716 = A_1;
			this.ᜀ.\u1717 = A_2;
			num2 = 31;
			continue;
			IL_00D8:
			num2 = 21;
			continue;
			IL_017D:
			num2 = 7;
			continue;
			IL_01CE:
			num2 = 19;
			continue;
			IL_02AC:
			num2 = 17;
			continue;
			IL_02EB:
			num2 = 25;
			continue;
			IL_0337:
			num2 = 28;
			continue;
			IL_035A:
			num2 = 32;
		}
		return 0;
		IL_00C5:
		string text = PdfNamedAction.b("\ue285\ued87", num);
		goto IL_03D3;
		IL_01BB:
		text = PdfNamedAction.b("\uef85\ue687", num);
		goto IL_03D3;
		IL_023A:
		goto IL_03F7;
		IL_03D3:
		throw new spr\u2500(text + PdfNamedAction.b("\ue085\ue487\ueb89\uf88b\ue78dﺏ\uf591꺓뚕", num) + this.ᜀ.\u1719);
		IL_03F7:
		return A_2 - this.ᜀ.\u1717;
	}

	// Token: 0x060060BB RID: 24763 RVA: 0x004CE4F8 File Offset: 0x004CD4F8
	public long ᜀ(long A_0)
	{
		int num;
		for (;;)
		{
			num = 512;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_005F;
				case 1:
					goto IL_006A;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005F;
					default:
						if (false)
						{
						}
						if (A_0 < (long)num)
						{
							if (true)
							{
							}
							num2 = 0;
							continue;
						}
						goto IL_006C;
					}
					break;
				}
				break;
				IL_005F:
				num = (int)A_0;
				num2 = 1;
			}
		}
		IL_006A:
		IL_006C:
		byte[] array = new byte[num];
		return (long)spr\u22E9.ᜀ(this.BaseStream, array, 0, array.Length);
	}

	// Token: 0x060060BC RID: 24764 RVA: 0x004CE58C File Offset: 0x004CD58C
	public virtual void ᜅ()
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
		this.ᜆ.Close();
	}

	// Token: 0x04004329 RID: 17193
	protected spr\u229C ᜀ = new spr\u229C();

	// Token: 0x0400432A RID: 17194
	protected int ᜁ = 512;

	// Token: 0x0400432B RID: 17195
	protected int ᜂ;

	// Token: 0x0400432C RID: 17196
	protected byte[] ᜃ;

	// Token: 0x0400432D RID: 17197
	protected byte[] ᜄ = new byte[1];

	// Token: 0x0400432E RID: 17198
	protected bool ᜅ;

	// Token: 0x0400432F RID: 17199
	internal Stream ᜆ;

	// Token: 0x04004330 RID: 17200
	internal bool ᜇ;
}
