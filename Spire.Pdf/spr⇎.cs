using System;
using System.IO;
using System.Text;

// Token: 0x020004AD RID: 1197
internal class spr\u21CE : IDisposable
{
	// Token: 0x06002077 RID: 8311 RVA: 0x00196454 File Offset: 0x00195454
	public spr\u21CE(Stream A_0)
		: this(A_0, true)
	{
	}

	// Token: 0x06002078 RID: 8312 RVA: 0x0019646C File Offset: 0x0019546C
	public spr\u21CE(Stream A_0, bool A_1)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
	}

	// Token: 0x06002079 RID: 8313 RVA: 0x00196490 File Offset: 0x00195490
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

	// Token: 0x0600207A RID: 8314 RVA: 0x001964D8 File Offset: 0x001954D8
	public void ᜂ(long A_0)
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
		this.ᜀ.Position = A_0;
	}

	// Token: 0x0600207B RID: 8315 RVA: 0x00196520 File Offset: 0x00195520
	public long ᜁ()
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

	// Token: 0x0600207C RID: 8316 RVA: 0x00196568 File Offset: 0x00195568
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

	// Token: 0x0600207D RID: 8317 RVA: 0x001965B4 File Offset: 0x001955B4
	public void ᜁ(long A_0)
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
		this.ᜀ.Seek(A_0, SeekOrigin.Begin);
	}

	// Token: 0x0600207E RID: 8318 RVA: 0x00196600 File Offset: 0x00195600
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

	// Token: 0x0600207F RID: 8319 RVA: 0x00196648 File Offset: 0x00195648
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
		this.ᜁ(A_0);
	}

	// Token: 0x06002080 RID: 8320 RVA: 0x0019668C File Offset: 0x0019568C
	public void ᜀ(byte[] A_0)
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
		this.ᜀ.Write(A_0, 0, A_0.Length);
	}

	// Token: 0x06002081 RID: 8321 RVA: 0x001966D8 File Offset: 0x001956D8
	public void ᜀ(byte[] A_0, int A_1)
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
		this.ᜀ.Write(A_0, 0, A_1);
	}

	// Token: 0x06002082 RID: 8322 RVA: 0x00196724 File Offset: 0x00195724
	public int ᜀ(string A_0)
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
		byte[] bytes = Encoding.ASCII.GetBytes(A_0);
		this.ᜀ.Write(bytes, 0, bytes.Length);
		return bytes.Length;
	}

	// Token: 0x06002083 RID: 8323 RVA: 0x00196780 File Offset: 0x00195780
	public int ᜀ(string A_0, string A_1)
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
		byte[] bytes = Encoding.GetEncoding(A_1).GetBytes(A_0);
		this.ᜀ.Write(bytes, 0, bytes.Length);
		return bytes.Length;
	}

	// Token: 0x06002084 RID: 8324 RVA: 0x001967DC File Offset: 0x001957DC
	public int ᜀ(short A_0)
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
		return 2;
	}

	// Token: 0x06002085 RID: 8325 RVA: 0x00196834 File Offset: 0x00195834
	public int ᜁ(ushort A_0)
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
		return 2;
	}

	// Token: 0x06002086 RID: 8326 RVA: 0x0019688C File Offset: 0x0019588C
	public int ᜀ(int A_0)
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
		this.ᜀ.WriteByte((byte)(A_0 >> 24));
		this.ᜀ.WriteByte((byte)(A_0 >> 16));
		this.ᜀ.WriteByte((byte)(A_0 >> 8));
		this.ᜀ.WriteByte((byte)A_0);
		return 4;
	}

	// Token: 0x06002087 RID: 8327 RVA: 0x00196904 File Offset: 0x00195904
	public int ᜀ(uint A_0)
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
		this.ᜀ.WriteByte((byte)(A_0 >> 24));
		this.ᜀ.WriteByte((byte)(A_0 >> 16));
		this.ᜀ.WriteByte((byte)(A_0 >> 8));
		this.ᜀ.WriteByte((byte)A_0);
		return 4;
	}

	// Token: 0x06002088 RID: 8328 RVA: 0x0019697C File Offset: 0x0019597C
	public int ᜀ(long A_0)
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
		this.ᜀ.WriteByte((byte)(A_0 >> 56));
		this.ᜀ.WriteByte((byte)(A_0 >> 48));
		this.ᜀ.WriteByte((byte)(A_0 >> 40));
		this.ᜀ.WriteByte((byte)(A_0 >> 32));
		this.ᜀ.WriteByte((byte)(A_0 >> 24));
		this.ᜀ.WriteByte((byte)(A_0 >> 16));
		this.ᜀ.WriteByte((byte)(A_0 >> 8));
		this.ᜀ.WriteByte((byte)A_0);
		return 8;
	}

	// Token: 0x06002089 RID: 8329 RVA: 0x00196A34 File Offset: 0x00195A34
	public int ᜀ(float A_0)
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
		this.ᜀ((short)A_0);
		this.ᜀ((short)((A_0 - (float)((short)A_0)) * 65536f));
		return 2;
	}

	// Token: 0x0600208A RID: 8330 RVA: 0x00196A8C File Offset: 0x00195A8C
	public int ᜀ(double A_0)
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
		this.ᜀ((short)Math.Round(A_0 * 16384.0));
		return 1;
	}

	// Token: 0x0600208B RID: 8331 RVA: 0x00196AE0 File Offset: 0x00195AE0
	internal int ᜀ(DateTime A_0)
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
		DateTime dateTime = new DateTime(1904, 1, 1);
		double num = (A_0 - dateTime).TotalSeconds;
		this.ᜀ((long)num);
		return 8;
	}

	// Token: 0x0600208C RID: 8332 RVA: 0x00196B44 File Offset: 0x00195B44
	internal int ᜁ(short A_0)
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
		return this.ᜀ(A_0);
	}

	// Token: 0x0600208D RID: 8333 RVA: 0x00196B88 File Offset: 0x00195B88
	internal int ᜀ(ushort A_0)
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
		return this.ᜁ(A_0);
	}

	// Token: 0x0600208E RID: 8334 RVA: 0x00196BCC File Offset: 0x00195BCC
	void IDisposable.ᜀ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜀ.Close();
				if (true)
				{
				}
				num = 2;
				continue;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0042;
				}
				if (false)
				{
				}
				break;
			case 2:
				return;
			}
			IL_0042:
			if (!this.ᜁ)
			{
				break;
			}
			num = 0;
		}
	}

	// Token: 0x04001BC3 RID: 7107
	private Stream ᜀ;

	// Token: 0x04001BC4 RID: 7108
	private bool ᜁ;
}
