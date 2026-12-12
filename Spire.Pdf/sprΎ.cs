using System;
using System.IO;

// Token: 0x02000856 RID: 2134
internal class sprΎ : sprᲾ
{
	// Token: 0x060041AA RID: 16810 RVA: 0x0034C47C File Offset: 0x0034B47C
	public spr\u20EA[] ᜅ()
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

	// Token: 0x060041AB RID: 16811 RVA: 0x0034C4C0 File Offset: 0x0034B4C0
	public int ᜄ()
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

	// Token: 0x060041AC RID: 16812 RVA: 0x0034C504 File Offset: 0x0034B504
	public void ᜀ(int A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x060041AD RID: 16813 RVA: 0x0034C548 File Offset: 0x0034B548
	public uint ᜀ()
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

	// Token: 0x060041AE RID: 16814 RVA: 0x0034C58C File Offset: 0x0034B58C
	public void ᜀ(uint A_0)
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

	// Token: 0x060041AF RID: 16815 RVA: 0x0034C5D0 File Offset: 0x0034B5D0
	public short[] ᜃ()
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

	// Token: 0x060041B0 RID: 16816 RVA: 0x0034C614 File Offset: 0x0034B614
	public void ᜀ(short[] A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x060041B1 RID: 16817 RVA: 0x0034C658 File Offset: 0x0034B658
	public bool ᜁ()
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

	// Token: 0x060041B2 RID: 16818 RVA: 0x0034C69C File Offset: 0x0034B69C
	public void ᜁ(bool A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x060041B3 RID: 16819 RVA: 0x0034C6E0 File Offset: 0x0034B6E0
	public bool ᜂ()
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
		return this.ᜅ;
	}

	// Token: 0x060041B4 RID: 16820 RVA: 0x0034C724 File Offset: 0x0034B724
	public void ᜀ(bool A_0)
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
		this.ᜅ = A_0;
	}

	// Token: 0x060041B5 RID: 16821 RVA: 0x0034C768 File Offset: 0x0034B768
	protected override void ᜀ(BinaryReader A_0)
	{
		byte b;
		for (;;)
		{
			this.ᜀ = A_0.ReadInt32();
			this.ᜁ = A_0.ReadUInt32();
			this.ᜂ = new short[9];
			int num = 0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00A1;
				case 1:
					goto IL_0112;
				case 2:
					this.ᜇ = new spr\u20EA[1];
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F6;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				case 3:
					b = A_0.ReadByte();
					this.ᜃ = (b & 1) == 1;
					num2 = 7;
					continue;
				case 4:
					goto IL_00F6;
				case 5:
					goto IL_0110;
				case 6:
					if (num >= this.ᜂ.Length)
					{
						num2 = 3;
						continue;
					}
					this.ᜂ[num] = A_0.ReadInt16();
					num++;
					num2 = 4;
					continue;
				case 7:
					if (this.ᜃ)
					{
						num2 = 2;
						continue;
					}
					this.ᜇ = new spr\u20EA[9];
					num2 = 5;
					continue;
				}
				break;
				IL_0112:
				num2 = 6;
				continue;
				IL_00F6:
				goto IL_0112;
			}
		}
		IL_00A1:
		IL_0110:
		this.ᜄ = (b & 4) == 4;
		this.ᜅ = (b & 16) == 16;
		this.ᜆ = A_0.ReadByte();
	}

	// Token: 0x060041B6 RID: 16822 RVA: 0x0034C8D4 File Offset: 0x0034B8D4
	protected override void ᜀ(BinaryWriter A_0)
	{
		for (;;)
		{
			A_0.Write(this.ᜀ);
			A_0.Write(this.ᜁ);
			short[] array = this.ᜂ;
			int num = 0;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					goto IL_0068;
				case 1:
					goto IL_00B4;
				case 2:
					goto IL_0068;
				case 3:
					num2 = 1;
					continue;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B4;
					default:
					{
						if (false)
						{
						}
						if (num >= array.Length)
						{
							num2 = 3;
							continue;
						}
						short num3 = array[num];
						A_0.Write(num3);
						num++;
						num2 = 0;
						continue;
					}
					}
					break;
				}
				break;
				IL_0068:
				num2 = 4;
			}
		}
		IL_00B4:
		A_0.Write((byte)((this.ᜃ ? 1 : 0) | (this.ᜄ ? 4 : 0) | (this.ᜅ ? 16 : 0)));
		A_0.Write(this.ᜆ);
	}

	// Token: 0x04002E85 RID: 11909
	private new int ᜀ;

	// Token: 0x04002E86 RID: 11910
	private uint ᜁ;

	// Token: 0x04002E87 RID: 11911
	private short[] ᜂ;

	// Token: 0x04002E88 RID: 11912
	private bool ᜃ;

	// Token: 0x04002E89 RID: 11913
	private bool ᜄ;

	// Token: 0x04002E8A RID: 11914
	private bool ᜅ;

	// Token: 0x04002E8B RID: 11915
	private byte ᜆ;

	// Token: 0x04002E8C RID: 11916
	private spr\u20EA[] ᜇ;
}
