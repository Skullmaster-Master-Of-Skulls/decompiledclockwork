using System;
using System.IO;
using System.Text;

// Token: 0x02000417 RID: 1047
internal class spr\u2545 : IDisposable
{
	// Token: 0x06001A9F RID: 6815 RVA: 0x00151254 File Offset: 0x00150254
	public spr\u2545(spr\u2512 A_0)
	{
		this.ᜀ = A_0.ᜀ();
		this.ᜁ = A_0;
	}

	// Token: 0x06001AA0 RID: 6816 RVA: 0x0015127C File Offset: 0x0015027C
	public long ᜊ()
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

	// Token: 0x06001AA1 RID: 6817 RVA: 0x001512C4 File Offset: 0x001502C4
	public long ᜅ()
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
		return this.ᜀ.Length;
	}

	// Token: 0x06001AA2 RID: 6818 RVA: 0x0015130C File Offset: 0x0015030C
	public bool ᜉ()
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
		return this.ᜊ() > this.ᜅ() - 1L;
	}

	// Token: 0x06001AA3 RID: 6819 RVA: 0x00151358 File Offset: 0x00150358
	public void ᜀ(long A_0)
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
		this.ᜀ.Seek(A_0, SeekOrigin.Begin);
	}

	// Token: 0x06001AA4 RID: 6820 RVA: 0x001513A4 File Offset: 0x001503A4
	public byte ᜂ()
	{
		int num;
		for (;;)
		{
			num = this.ᜀ.ReadByte();
			if (num != -1)
			{
				goto IL_0046;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0030;
			}
		}
		IL_0030:
		if (false)
		{
		}
		if (true)
		{
		}
		throw new EndOfStreamException();
		IL_0046:
		return (byte)num;
	}

	// Token: 0x06001AA5 RID: 6821 RVA: 0x001513FC File Offset: 0x001503FC
	public sbyte ᜍ()
	{
		int num;
		for (;;)
		{
			num = this.ᜀ.ReadByte();
			if (num != -1)
			{
				goto IL_0046;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0030;
			}
		}
		IL_0030:
		if (true)
		{
		}
		if (false)
		{
		}
		throw new EndOfStreamException();
		IL_0046:
		return (sbyte)num;
	}

	// Token: 0x06001AA6 RID: 6822 RVA: 0x00151454 File Offset: 0x00150454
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
		byte[] array = new byte[A_0];
		this.ᜀ(A_0, array, 0);
		return array;
	}

	// Token: 0x06001AA7 RID: 6823 RVA: 0x001514A0 File Offset: 0x001504A0
	public void ᜀ(int A_0, byte[] A_1, int A_2)
	{
		for (;;)
		{
			int num = this.ᜀ.Read(A_1, A_2, A_0);
			if (num != -1)
			{
				return;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0033;
			}
		}
		IL_0033:
		if (false)
		{
		}
		if (true)
		{
		}
		throw new EndOfStreamException();
	}

	// Token: 0x06001AA8 RID: 6824 RVA: 0x001514F8 File Offset: 0x001504F8
	public string ᜀ(int A_0)
	{
		byte[] array;
		for (;;)
		{
			array = new byte[A_0];
			int num = this.ᜀ.Read(array, 0, A_0);
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_008E;
			}
			if (false)
			{
			}
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_008E;
				case 1:
					num2 = 3;
					continue;
				case 2:
					if (num != 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_0071;
				case 3:
					if (num < A_0)
					{
						num2 = 0;
						continue;
					}
					goto IL_0090;
				}
				break;
			}
		}
		IL_0071:
		throw new EndOfStreamException();
		IL_008E:
		goto IL_0071;
		IL_0090:
		return Encoding.ASCII.GetString(array);
	}

	// Token: 0x06001AA9 RID: 6825 RVA: 0x001515A0 File Offset: 0x001505A0
	public string ᜀ(int A_0, string A_1)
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
		return this.ᜀ(A_0, A_1, false);
	}

	// Token: 0x06001AAA RID: 6826 RVA: 0x001515E4 File Offset: 0x001505E4
	public string ᜀ(int A_0, string A_1, bool A_2)
	{
		byte[] array;
		for (;;)
		{
			array = new byte[A_0];
			int num = 3;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					if (A_2)
					{
						goto IL_00D0;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00CA;
					default:
						if (false)
						{
						}
						num = 2;
						continue;
					}
					break;
				case 1:
					goto IL_0063;
				case 2:
					num = 5;
					continue;
				case 3:
					if (A_0 != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00D0;
				case 4:
				{
					int num2 = this.ᜀ.Read(array, 0, A_0);
					num = 0;
					continue;
				}
				case 5:
				{
					int num2;
					if (num2 != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00CA;
				}
				case 6:
				{
					int num2;
					if (num2 < A_0)
					{
						num = 1;
						continue;
					}
					goto IL_00D0;
				}
				case 7:
					num = 6;
					continue;
				}
				break;
			}
		}
		IL_0063:
		IL_00CA:
		throw new EndOfStreamException();
		IL_00D0:
		return Encoding.GetEncoding(A_1).GetString(array);
	}

	// Token: 0x06001AAB RID: 6827 RVA: 0x001516D0 File Offset: 0x001506D0
	public DateTime ᜃ()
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
		return this.ᜀ(false);
	}

	// Token: 0x06001AAC RID: 6828 RVA: 0x00151714 File Offset: 0x00150714
	public DateTime ᜀ(bool A_0)
	{
		DateTime dateTime;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (true)
			{
			}
			if (false)
			{
			}
			long num = this.ᜈ();
			dateTime = new DateTime(1904, 1, 1);
			try
			{
				dateTime = dateTime.AddSeconds((double)num);
			}
			catch (ArgumentOutOfRangeException)
			{
				if (!A_0)
				{
					throw;
				}
			}
			break;
		}
		}
		return dateTime;
	}

	// Token: 0x06001AAD RID: 6829 RVA: 0x00151790 File Offset: 0x00150790
	public float ᜐ()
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
		float num = (float)this.ᜎ();
		return num + (float)((int)this.ᜄ() / 65536);
	}

	// Token: 0x06001AAE RID: 6830 RVA: 0x001517EC File Offset: 0x001507EC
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
		return this.ᜄ();
	}

	// Token: 0x06001AAF RID: 6831 RVA: 0x00151830 File Offset: 0x00150830
	public short ᜏ()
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
		return this.ᜎ();
	}

	// Token: 0x06001AB0 RID: 6832 RVA: 0x00151874 File Offset: 0x00150874
	public sbyte ᜌ()
	{
		byte b;
		for (;;)
		{
			b = this.ᜇ();
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (b >= 127)
					{
						num = 2;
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
						num = 1;
						continue;
					}
					break;
				case 1:
					goto IL_005A;
				case 2:
					if (true)
					{
					}
					num = 3;
					continue;
				case 3:
					goto IL_0077;
				}
				break;
			}
		}
		IL_005A:
		sbyte b2 = (sbyte)b;
		goto IL_0080;
		IL_0077:
		b2 = (sbyte)((int)b - 256);
		IL_0080:
		return b2;
	}

	// Token: 0x06001AB1 RID: 6833 RVA: 0x00151904 File Offset: 0x00150904
	public double ᜁ()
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
		short num = this.ᜎ();
		return (double)(num >> 14) + (double)(num & 16383) / 16384.0;
	}

	// Token: 0x06001AB2 RID: 6834 RVA: 0x00151960 File Offset: 0x00150960
	public short ᜎ()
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
		ushort num = this.ᜄ();
		return (short)num;
	}

	// Token: 0x06001AB3 RID: 6835 RVA: 0x001519A4 File Offset: 0x001509A4
	public int ᜀ()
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
		return (int)this.ᜑ();
	}

	// Token: 0x06001AB4 RID: 6836 RVA: 0x001519E8 File Offset: 0x001509E8
	public long ᜈ()
	{
		byte[] array;
		for (;;)
		{
			array = new byte[8];
			int num = this.ᜀ.Read(array, 0, 8);
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_008E;
			default:
			{
				if (false)
				{
				}
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (num != 0)
						{
							num2 = 3;
							continue;
						}
						goto IL_0071;
					case 1:
						if (num < 8)
						{
							num2 = 2;
							continue;
						}
						goto IL_0090;
					case 2:
						goto IL_008E;
					case 3:
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				}
				break;
			}
			}
		}
		IL_0071:
		throw new EndOfStreamException();
		IL_008E:
		goto IL_0071;
		IL_0090:
		return (long)(((ulong)array[0] << 56) + ((ulong)array[1] << 48) + ((ulong)array[2] << 40) + ((ulong)array[3] << 32) + ((ulong)array[4] << 24) + ((ulong)array[5] << 16) + ((ulong)array[6] << 8) + (ulong)array[7]);
	}

	// Token: 0x06001AB5 RID: 6837 RVA: 0x00151AC0 File Offset: 0x00150AC0
	public byte ᜇ()
	{
		int num;
		for (;;)
		{
			num = this.ᜀ.ReadByte();
			if (num >= 0)
			{
				goto IL_0046;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0030;
			}
		}
		IL_0030:
		if (false)
		{
		}
		if (true)
		{
		}
		throw new EndOfStreamException();
		IL_0046:
		return (byte)num;
	}

	// Token: 0x06001AB6 RID: 6838 RVA: 0x00151B18 File Offset: 0x00150B18
	public ushort ᜄ()
	{
		byte[] array;
		for (;;)
		{
			array = new byte[2];
			int num = this.ᜀ.Read(array, 0, 2);
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_008E;
			}
			if (false)
			{
			}
			int num2 = 0;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					if (num != 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_0071;
				case 1:
					goto IL_008E;
				case 2:
					if (num < 2)
					{
						num2 = 1;
						continue;
					}
					goto IL_0090;
				case 3:
					num2 = 2;
					continue;
				}
				break;
			}
		}
		IL_0071:
		throw new EndOfStreamException();
		IL_008E:
		goto IL_0071;
		IL_0090:
		return (ushort)(((int)array[0] << 8) + (int)array[1]);
	}

	// Token: 0x06001AB7 RID: 6839 RVA: 0x00151BC0 File Offset: 0x00150BC0
	public uint ᜑ()
	{
		byte[] array;
		for (;;)
		{
			array = new byte[4];
			int num = this.ᜀ.Read(array, 0, 4);
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_008E;
			default:
			{
				if (false)
				{
				}
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_008E;
					case 1:
						if (num != 0)
						{
							num2 = 3;
							continue;
						}
						goto IL_0069;
					case 2:
						if (true)
						{
						}
						if (num < 4)
						{
							num2 = 0;
							continue;
						}
						goto IL_0090;
					case 3:
						num2 = 2;
						continue;
					}
					break;
				}
				break;
			}
			}
		}
		IL_0069:
		throw new EndOfStreamException();
		IL_008E:
		goto IL_0069;
		IL_0090:
		return (uint)(((int)array[0] << 24) + ((int)array[1] << 16) + ((int)array[2] << 8) + (int)array[3]);
	}

	// Token: 0x06001AB8 RID: 6840 RVA: 0x00151C74 File Offset: 0x00150C74
	void IDisposable.ᜋ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_006C;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006E;
				default:
					if (false)
					{
					}
					this.ᜀ.Close();
					num = 0;
					continue;
				}
				break;
			}
			if (!this.ᜁ.ᜃ())
			{
				break;
			}
			num = 2;
		}
		IL_006C:
		IL_006E:
		if (true)
		{
		}
	}

	// Token: 0x040018EA RID: 6378
	private Stream ᜀ;

	// Token: 0x040018EB RID: 6379
	private spr\u2512 ᜁ;
}
