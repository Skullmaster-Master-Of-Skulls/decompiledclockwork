using System;
using System.IO;

// Token: 0x0200077A RID: 1914
internal class spr\u20B2 : IDisposable
{
	// Token: 0x060039CD RID: 14797 RVA: 0x002EECBC File Offset: 0x002EDCBC
	public spr\u20B2(spr\u2512 A_0, long A_1)
	{
		this.ᜀ = A_0.ᜀ();
		this.ᜁ = A_0;
		this.ᜂ = A_1;
		this.ᜀ(0L);
	}

	// Token: 0x060039CE RID: 14798 RVA: 0x002EECF4 File Offset: 0x002EDCF4
	public Stream ᜈ()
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

	// Token: 0x060039CF RID: 14799 RVA: 0x002EED38 File Offset: 0x002EDD38
	public long ᜂ()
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
		return this.ᜀ.Position;
	}

	// Token: 0x060039D0 RID: 14800 RVA: 0x002EED80 File Offset: 0x002EDD80
	public long ᜃ()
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
		return this.ᜀ.Length;
	}

	// Token: 0x060039D1 RID: 14801 RVA: 0x002EEDC8 File Offset: 0x002EDDC8
	public bool ᜇ()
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
		return this.ᜂ() > this.ᜃ() - 1L;
	}

	// Token: 0x060039D2 RID: 14802 RVA: 0x002EEE14 File Offset: 0x002EDE14
	public void ᜀ(long A_0)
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
		this.ᜀ.Seek(A_0 + this.ᜂ, SeekOrigin.Begin);
	}

	// Token: 0x060039D3 RID: 14803 RVA: 0x002EEE64 File Offset: 0x002EDE64
	public byte ᜄ()
	{
		int num = this.ᜀ.ReadByte();
		if (num == -1)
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
				throw new EndOfStreamException();
			}
		}
		return (byte)num;
	}

	// Token: 0x060039D4 RID: 14804 RVA: 0x002EEEBC File Offset: 0x002EDEBC
	public ushort ᜀ()
	{
		byte[] array;
		for (;;)
		{
			IL_0018:
			array = new byte[2];
			int num = this.ᜀ.Read(array, 0, 2);
			for (;;)
			{
				IL_002E:
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_002E;
						}
						if (false)
						{
						}
						if (num != 0)
						{
							num2 = 2;
							continue;
						}
						goto IL_0071;
					case 1:
						goto IL_008E;
					case 2:
						num2 = 3;
						continue;
					case 3:
						if (num < 2)
						{
							num2 = 1;
							continue;
						}
						goto IL_0090;
					}
					goto IL_0018;
				}
			}
		}
		IL_0071:
		throw new EndOfStreamException();
		IL_008E:
		goto IL_0071;
		IL_0090:
		return (ushort)(((int)array[0] << 8) + (int)array[1]);
	}

	// Token: 0x060039D5 RID: 14805 RVA: 0x002EEF64 File Offset: 0x002EDF64
	public ushort ᜅ()
	{
		byte[] array;
		for (;;)
		{
			IL_0018:
			array = new byte[2];
			int num = this.ᜀ.Read(array, 0, 2);
			for (;;)
			{
				IL_002E:
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						num2 = 2;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_002E;
						default:
							if (false)
							{
							}
							if (num != 0)
							{
								num2 = 0;
								continue;
							}
							goto IL_0071;
						}
						break;
					case 2:
						if (num < 2)
						{
							num2 = 3;
							continue;
						}
						goto IL_0090;
					case 3:
						goto IL_008E;
					}
					goto IL_0018;
				}
			}
		}
		IL_0071:
		throw new EndOfStreamException();
		IL_008E:
		goto IL_0071;
		IL_0090:
		return (ushort)(((int)array[0] << 8) + (int)array[1]);
	}

	// Token: 0x060039D6 RID: 14806 RVA: 0x002EF00C File Offset: 0x002EE00C
	public byte ᜁ()
	{
		int num = this.ᜀ.ReadByte();
		if (num == -1)
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0046;
			}
			if (false)
			{
			}
			throw new EndOfStreamException();
		}
		IL_0046:
		return (byte)num;
	}

	// Token: 0x060039D7 RID: 14807 RVA: 0x002EF064 File Offset: 0x002EE064
	public int ᜀ(int A_0)
	{
		int num;
		for (;;)
		{
			IL_0018:
			num = 0;
			int num2 = A_0;
			for (;;)
			{
				IL_001C:
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (num2-- <= 0)
						{
							num3 = 1;
							continue;
						}
						num <<= 8;
						num |= (int)this.ᜄ();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_001C;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num3 = 3;
							continue;
						}
						break;
					case 1:
						return num;
					case 2:
						goto IL_0030;
					case 3:
						goto IL_0030;
					}
					goto IL_0018;
					IL_0030:
					num3 = 0;
				}
			}
		}
		return num;
	}

	// Token: 0x060039D8 RID: 14808 RVA: 0x002EF0FC File Offset: 0x002EE0FC
	public byte[] ᜁ(int A_0)
	{
		if (true)
		{
		}
		byte[] array = new byte[A_0];
		int num = this.ᜈ().Read(array, 0, A_0);
		if (num == A_0)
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
				return array;
			}
		}
		byte[] array2 = new byte[num];
		Array.Copy(array, array2, num);
		return array2;
	}

	// Token: 0x060039D9 RID: 14809 RVA: 0x002EF168 File Offset: 0x002EE168
	void IDisposable.ᜆ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					this.ᜀ.Close();
					num = 2;
					continue;
				}
				break;
			case 2:
				return;
			}
			if (true)
			{
			}
			if (!this.ᜁ.ᜃ())
			{
				break;
			}
			num = 0;
		}
	}

	// Token: 0x04002ACE RID: 10958
	private Stream ᜀ;

	// Token: 0x04002ACF RID: 10959
	private spr\u2512 ᜁ;

	// Token: 0x04002AD0 RID: 10960
	private long ᜂ;
}
