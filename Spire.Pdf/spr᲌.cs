using System;
using System.IO;

// Token: 0x02000B1E RID: 2846
internal class spr\u1C8C : sprᲾ
{
	// Token: 0x06005928 RID: 22824 RVA: 0x0047C5B4 File Offset: 0x0047B5B4
	public int ᜀ()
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

	// Token: 0x06005929 RID: 22825 RVA: 0x0047C5F8 File Offset: 0x0047B5F8
	public void ᜀ(int A_0)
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

	// Token: 0x0600592A RID: 22826 RVA: 0x0047C63C File Offset: 0x0047B63C
	public byte ᜃ()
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

	// Token: 0x0600592B RID: 22827 RVA: 0x0047C680 File Offset: 0x0047B680
	public void ᜄ(byte A_0)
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

	// Token: 0x0600592C RID: 22828 RVA: 0x0047C6C4 File Offset: 0x0047B6C4
	public byte ᜁ()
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

	// Token: 0x0600592D RID: 22829 RVA: 0x0047C708 File Offset: 0x0047B708
	public void ᜀ(byte A_0)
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

	// Token: 0x0600592E RID: 22830 RVA: 0x0047C74C File Offset: 0x0047B74C
	public byte ᜅ()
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
		return this.ᜉ;
	}

	// Token: 0x0600592F RID: 22831 RVA: 0x0047C790 File Offset: 0x0047B790
	public void ᜃ(byte A_0)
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
		this.ᜉ = A_0;
	}

	// Token: 0x06005930 RID: 22832 RVA: 0x0047C7D4 File Offset: 0x0047B7D4
	public byte ᜂ()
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
		return this.ᜋ;
	}

	// Token: 0x06005931 RID: 22833 RVA: 0x0047C818 File Offset: 0x0047B818
	public void ᜂ(byte A_0)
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
		this.ᜋ = A_0;
	}

	// Token: 0x06005932 RID: 22834 RVA: 0x0047C85C File Offset: 0x0047B85C
	public byte ᜄ()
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
		return this.ᜌ;
	}

	// Token: 0x06005933 RID: 22835 RVA: 0x0047C8A0 File Offset: 0x0047B8A0
	public void ᜁ(byte A_0)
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
		this.ᜌ = A_0;
	}

	// Token: 0x06005934 RID: 22836 RVA: 0x0047C8E4 File Offset: 0x0047B8E4
	protected override void ᜀ(BinaryReader A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00CD:
			num = 3;
			break;
		default:
			if (false)
			{
			}
			goto IL_003C;
		}
		int num2;
		for (;;)
		{
			IL_001E:
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				goto IL_010D;
			case 1:
				goto IL_00CB;
			case 2:
				goto IL_00EE;
			case 3:
				if (num2 >= this.ᜈ.Length)
				{
					num = 2;
					continue;
				}
				this.ᜈ[num2] = A_0.ReadByte();
				num2++;
				num = 0;
				continue;
			}
			goto IL_003C;
		}
		IL_00CB:
		goto IL_00CD;
		IL_00EE:
		this.ᜉ = A_0.ReadByte();
		this.ᜊ = A_0.ReadInt32();
		A_0.ReadInt32();
		this.ᜋ = A_0.ReadByte();
		this.ᜌ = A_0.ReadByte();
		this.ᜍ = A_0.ReadByte();
		this.ᜎ = A_0.ReadByte();
		return;
		IL_010D:
		goto IL_00CD;
		IL_003C:
		this.ᜀ = A_0.ReadInt32();
		this.ᜁ = A_0.ReadByte();
		int num3 = (int)A_0.ReadByte();
		this.ᜂ = (byte)(num3 & 3);
		this.ᜃ = (num3 & 4) == 4;
		this.ᜄ = (num3 & 8) == 8;
		this.ᜅ = (num3 & 16) == 16;
		this.ᜆ = (num3 & 32) == 32;
		this.ᜇ = (num3 & 64) == 64;
		this.ᜈ = new byte[9];
		num2 = 0;
		num = 1;
		goto IL_001E;
	}

	// Token: 0x06005935 RID: 22837 RVA: 0x0047CA50 File Offset: 0x0047BA50
	protected override void ᜀ(BinaryWriter A_0)
	{
		for (;;)
		{
			A_0.Write(this.ᜀ);
			A_0.Write(this.ᜁ);
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_011D;
				case 1:
					goto IL_0101;
				case 2:
					goto IL_0101;
				case 3:
				{
					A_0.Write(this.ᜂ | (this.ᜃ ? 4 : 0) | (this.ᜄ ? 8 : 0) | (this.ᜅ ? 16 : 0) | (this.ᜆ ? 32 : 0) | (this.ᜇ ? 64 : 0));
					byte[] array = this.ᜈ;
					int num2 = 0;
					if (true)
					{
					}
					num = 1;
					continue;
				}
				case 4:
				{
					byte[] array;
					int num2;
					if (num2 >= array.Length)
					{
						num = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0101;
					default:
					{
						if (false)
						{
						}
						byte b = array[num2];
						A_0.Write(b);
						num2++;
						num = 2;
						continue;
					}
					}
					break;
				}
				}
				break;
				IL_0101:
				num = 4;
			}
		}
		IL_011D:
		A_0.Write(this.ᜉ);
		A_0.Write(this.ᜊ);
		A_0.Write(0);
		A_0.Write(this.ᜋ);
		A_0.Write(this.ᜌ);
		A_0.Write(this.ᜍ);
		A_0.Write(this.ᜎ);
	}

	// Token: 0x04003EA5 RID: 16037
	private new int ᜀ;

	// Token: 0x04003EA6 RID: 16038
	private byte ᜁ;

	// Token: 0x04003EA7 RID: 16039
	private byte ᜂ;

	// Token: 0x04003EA8 RID: 16040
	private bool ᜃ;

	// Token: 0x04003EA9 RID: 16041
	private bool ᜄ;

	// Token: 0x04003EAA RID: 16042
	private bool ᜅ;

	// Token: 0x04003EAB RID: 16043
	private bool ᜆ;

	// Token: 0x04003EAC RID: 16044
	private bool ᜇ;

	// Token: 0x04003EAD RID: 16045
	private byte[] ᜈ;

	// Token: 0x04003EAE RID: 16046
	private new byte ᜉ;

	// Token: 0x04003EAF RID: 16047
	private int ᜊ;

	// Token: 0x04003EB0 RID: 16048
	private byte ᜋ;

	// Token: 0x04003EB1 RID: 16049
	private byte ᜌ;

	// Token: 0x04003EB2 RID: 16050
	private byte ᜍ;

	// Token: 0x04003EB3 RID: 16051
	private byte ᜎ;
}
