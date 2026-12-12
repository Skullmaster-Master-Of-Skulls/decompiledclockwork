using System;
using System.IO;

// Token: 0x020007F3 RID: 2035
internal class spr\u2232 : IDisposable
{
	// Token: 0x06003E31 RID: 15921 RVA: 0x00326D28 File Offset: 0x00325D28
	public spr\u2232(Stream A_0)
		: this(A_0, true)
	{
	}

	// Token: 0x06003E32 RID: 15922 RVA: 0x00326D40 File Offset: 0x00325D40
	public spr\u2232(Stream A_0, bool A_1)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
	}

	// Token: 0x06003E33 RID: 15923 RVA: 0x00326D64 File Offset: 0x00325D64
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

	// Token: 0x06003E34 RID: 15924 RVA: 0x00326DAC File Offset: 0x00325DAC
	public long ᜁ()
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

	// Token: 0x06003E35 RID: 15925 RVA: 0x00326DF4 File Offset: 0x00325DF4
	public bool ᜃ()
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
		return this.ᜂ() > this.ᜁ() - 1L;
	}

	// Token: 0x06003E36 RID: 15926 RVA: 0x00326E40 File Offset: 0x00325E40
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

	// Token: 0x06003E37 RID: 15927 RVA: 0x00326E8C File Offset: 0x00325E8C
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
		this.ᜀ.WriteByte(A_0);
	}

	// Token: 0x06003E38 RID: 15928 RVA: 0x00326ED4 File Offset: 0x00325ED4
	public void ᜀ(ushort A_0)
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
		this.ᜀ.WriteByte((byte)(A_0 >> 8));
		this.ᜀ.WriteByte((byte)A_0);
	}

	// Token: 0x06003E39 RID: 15929 RVA: 0x00326F2C File Offset: 0x00325F2C
	public void ᜁ(ushort A_0)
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
		this.ᜀ.WriteByte((byte)(A_0 >> 8));
		this.ᜀ.WriteByte((byte)A_0);
	}

	// Token: 0x06003E3A RID: 15930 RVA: 0x00326F84 File Offset: 0x00325F84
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
		this.ᜀ.WriteByte(A_0);
	}

	// Token: 0x06003E3B RID: 15931 RVA: 0x00326FCC File Offset: 0x00325FCC
	public void ᜀ(int A_0, int A_1)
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
			break;
		}
		for (;;)
		{
			int num = A_0;
			int num2 = 3;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					return;
				case 1:
					goto IL_0052;
				case 2:
					if (num-- <= 0)
					{
						num2 = 0;
						continue;
					}
					this.ᜀ.WriteByte((byte)(A_1 >> 8 * (num + 1)));
					num2 = 1;
					continue;
				case 3:
					goto IL_0052;
				}
				break;
				IL_0052:
				num2 = 2;
			}
		}
	}

	// Token: 0x06003E3C RID: 15932 RVA: 0x00327068 File Offset: 0x00326068
	public void ᜀ(byte[] A_0)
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
		this.ᜀ.Write(A_0, 0, A_0.Length);
	}

	// Token: 0x06003E3D RID: 15933 RVA: 0x003270B4 File Offset: 0x003260B4
	void IDisposable.ᜀ()
	{
		if (true)
		{
		}
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0048:
			num = 2;
			break;
		default:
			if (false)
			{
			}
			num = 1;
			break;
		}
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 2:
				this.ᜀ.Close();
				num = 0;
				continue;
			}
			break;
		}
		if (this.ᜁ)
		{
			goto IL_0048;
		}
	}

	// Token: 0x04002C62 RID: 11362
	private Stream ᜀ;

	// Token: 0x04002C63 RID: 11363
	private bool ᜁ;
}
