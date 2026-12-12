using System;
using System.IO;

// Token: 0x0200082C RID: 2092
internal class spr\u25CD
{
	// Token: 0x06003FF8 RID: 16376 RVA: 0x00334018 File Offset: 0x00333018
	public spr\u25CD(Stream A_0)
	{
		this.ᜀ = new BinaryReader(A_0);
	}

	// Token: 0x06003FF9 RID: 16377 RVA: 0x00334038 File Offset: 0x00333038
	public Stream ᜂ()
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
		return this.ᜀ.BaseStream;
	}

	// Token: 0x06003FFA RID: 16378 RVA: 0x00334080 File Offset: 0x00333080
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
		return sprṝ.ᜁ(this.ᜀ.ReadInt32());
	}

	// Token: 0x06003FFB RID: 16379 RVA: 0x003340CC File Offset: 0x003330CC
	public uint ᜄ()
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
		return sprṝ.ᜀ(this.ᜀ.ReadUInt32());
	}

	// Token: 0x06003FFC RID: 16380 RVA: 0x00334118 File Offset: 0x00333118
	public short ᜅ()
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
		return sprṝ.ᜀ(this.ᜀ.ReadInt16());
	}

	// Token: 0x06003FFD RID: 16381 RVA: 0x00334164 File Offset: 0x00333164
	public ushort ᜆ()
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
		return sprṝ.ᜀ(this.ᜀ.ReadUInt16());
	}

	// Token: 0x06003FFE RID: 16382 RVA: 0x003341B0 File Offset: 0x003331B0
	public long ᜀ()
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
		return sprṝ.ᜁ(this.ᜀ.ReadInt64());
	}

	// Token: 0x06003FFF RID: 16383 RVA: 0x003341FC File Offset: 0x003331FC
	public int ᜇ()
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				byte[] array = this.ᜀ.ReadBytes(3);
				num = 0;
				int num2 = 1;
				int num3 = 2;
				if (true)
				{
				}
				int num4 = 2;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						goto IL_004D;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0056;
						default:
							goto IL_0079;
						}
						break;
					case 2:
						goto IL_004D;
					case 3:
						goto IL_0056;
					}
					break;
					IL_004D:
					num4 = 3;
					continue;
					IL_0056:
					if (num3 < 0)
					{
						num4 = 1;
					}
					else
					{
						num += (int)array[num3] * num2;
						num2 <<= 8;
						num3--;
						num4 = 0;
					}
				}
			}
			IL_0079:
			if (false)
			{
			}
			return num;
		}
		}
	}

	// Token: 0x06004000 RID: 16384 RVA: 0x003342B4 File Offset: 0x003332B4
	public short ᜃ()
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
		return (short)this.ᜀ.ReadByte();
	}

	// Token: 0x06004001 RID: 16385 RVA: 0x003342FC File Offset: 0x003332FC
	public byte[] ᜁ(int A_0)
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
		return this.ᜀ.ReadBytes(A_0);
	}

	// Token: 0x06004002 RID: 16386 RVA: 0x00334344 File Offset: 0x00333344
	public char[] ᜀ(int A_0)
	{
		char[] array;
		for (;;)
		{
			array = new char[A_0];
			int num = 0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_002B;
				case 1:
					goto IL_002B;
				case 2:
					return array;
				case 3:
					if (num >= array.Length)
					{
						num2 = 2;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						array[num] = (char)this.ᜀ.ReadByte();
						num++;
						break;
					}
					num2 = 0;
					continue;
				}
				break;
				IL_002B:
				num2 = 3;
			}
		}
		return array;
	}

	// Token: 0x04002DA7 RID: 11687
	private readonly BinaryReader ᜀ;
}
