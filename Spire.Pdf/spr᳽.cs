using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x020007A4 RID: 1956
internal class spr\u1CFD : Stream, IDisposable
{
	// Token: 0x06003B92 RID: 15250 RVA: 0x00305788 File Offset: 0x00304788
	public spr\u1CFD(Stream A_0)
		: this(true, spr\u1CFD.ᜀ, A_0)
	{
	}

	// Token: 0x06003B93 RID: 15251 RVA: 0x003057A4 File Offset: 0x003047A4
	public spr\u1CFD(Stream A_0, bool A_1)
		: this(A_1, spr\u1CFD.ᜀ, A_0)
	{
	}

	// Token: 0x06003B94 RID: 15252 RVA: 0x003057C0 File Offset: 0x003047C0
	public spr\u1CFD(Stream A_0, long A_1)
	{
		int num = 6;
		this..ctor(true, A_1, A_0);
		if (A_1 < 0L)
		{
			throw new ArgumentException(PdfNamedAction.b("\ue883\ue385\ue687\ued89\uf88b\ue68d", num));
		}
	}

	// Token: 0x06003B95 RID: 15253 RVA: 0x003057FC File Offset: 0x003047FC
	public spr\u1CFD(Stream A_0, long A_1, bool A_2)
	{
		int num = 16;
		this..ctor(A_2, A_1, A_0);
		if (A_1 < 0L)
		{
			throw new ArgumentException(PdfNamedAction.b("\ue28d\uf58fﲑ\uf393\ue295\uf097", num));
		}
	}

	// Token: 0x06003B96 RID: 15254 RVA: 0x00305838 File Offset: 0x00304838
	private spr\u1CFD(bool A_0, long A_1, Stream A_2)
	{
		this.ᜃ = -99L;
		base..ctor();
		this.ᜂ = A_2;
		this.ᜁ = new sprὟ();
		this.ᜃ = A_1;
		this.ᜄ = A_0;
	}

	// Token: 0x06003B97 RID: 15255 RVA: 0x00305874 File Offset: 0x00304874
	public long ᜃ()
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
		return this.ᜁ.ᜀ();
	}

	// Token: 0x06003B98 RID: 15256 RVA: 0x003058BC File Offset: 0x003048BC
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
		return this.ᜁ.ᜁ();
	}

	// Token: 0x06003B99 RID: 15257 RVA: 0x00305904 File Offset: 0x00304904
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
		return this.ᜄ;
	}

	// Token: 0x06003B9A RID: 15258 RVA: 0x00305948 File Offset: 0x00304948
	public void ᜀ(bool A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x06003B9B RID: 15259 RVA: 0x0030598C File Offset: 0x0030498C
	public virtual bool ᜅ()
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
		return this.ᜂ.CanRead;
	}

	// Token: 0x06003B9C RID: 15260 RVA: 0x003059D4 File Offset: 0x003049D4
	public virtual bool ᜄ()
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
		return this.ᜂ.CanSeek;
	}

	// Token: 0x06003B9D RID: 15261 RVA: 0x00305A1C File Offset: 0x00304A1C
	public virtual bool ᜂ()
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
		return this.ᜂ.CanWrite;
	}

	// Token: 0x06003B9E RID: 15262 RVA: 0x00305A64 File Offset: 0x00304A64
	public virtual long ᜈ()
	{
		if (this.ᜃ == spr\u1CFD.ᜀ)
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
				if (true)
				{
				}
				break;
			}
			return this.ᜂ.Length;
		}
		return this.ᜃ;
	}

	// Token: 0x06003B9F RID: 15263 RVA: 0x00305AC0 File Offset: 0x00304AC0
	public virtual long ᜆ()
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
		return this.ᜁ.ᜀ();
	}

	// Token: 0x06003BA0 RID: 15264 RVA: 0x00305B08 File Offset: 0x00304B08
	public virtual void ᜀ(long A_0)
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
		throw new NotImplementedException();
	}

	// Token: 0x06003BA1 RID: 15265 RVA: 0x00305B48 File Offset: 0x00304B48
	void IDisposable.ᜁ()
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
		this.Close();
	}

	// Token: 0x06003BA2 RID: 15266 RVA: 0x00305B8C File Offset: 0x00304B8C
	public virtual int ᜀ(byte[] A_0, int A_1, int A_2)
	{
		for (;;)
		{
			int num = A_2;
			int num2 = 5;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					return num3;
				case 1:
				{
					if (this.ᜁ.ᜀ() >= this.ᜃ)
					{
						num2 = 7;
						continue;
					}
					long num4 = this.ᜃ - this.ᜁ.ᜀ();
					num2 = 8;
					continue;
				}
				case 2:
					num2 = 1;
					continue;
				case 3:
					if (num3 <= 0)
					{
						return num3;
					}
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return num3;
					default:
						if (false)
						{
						}
						num2 = 9;
						continue;
					}
					break;
				case 4:
					goto IL_0054;
				case 5:
					if (this.ᜃ != spr\u1CFD.ᜀ)
					{
						num2 = 2;
						continue;
					}
					goto IL_0054;
				case 6:
				{
					long num4;
					num = (int)num4;
					num2 = 4;
					continue;
				}
				case 7:
					return 0;
				case 8:
				{
					long num4;
					if (num4 < (long)A_2)
					{
						num2 = 6;
						continue;
					}
					goto IL_0054;
				}
				case 9:
					this.ᜁ.ᜀ(A_0, A_1, num3);
					num2 = 0;
					continue;
				}
				break;
				IL_0054:
				num3 = this.ᜂ.Read(A_0, A_1, num);
				num2 = 3;
			}
		}
		return 0;
	}

	// Token: 0x06003BA3 RID: 15267 RVA: 0x00305CD4 File Offset: 0x00304CD4
	public virtual void ᜁ(byte[] A_0, int A_1, int A_2)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜁ.ᜀ(A_0, A_1, A_2);
				num = 1;
				continue;
			case 1:
				goto IL_0052;
			}
			if (true)
			{
			}
			if (A_2 <= 0)
			{
				goto IL_0070;
			}
			num = 0;
		}
		IL_0052:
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
		IL_0070:
		this.ᜂ.Write(A_0, A_1, A_2);
	}

	// Token: 0x06003BA4 RID: 15268 RVA: 0x00305D60 File Offset: 0x00304D60
	public virtual void ᜉ()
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
		this.ᜂ.Flush();
	}

	// Token: 0x06003BA5 RID: 15269 RVA: 0x00305DA8 File Offset: 0x00304DA8
	public virtual long ᜀ(long A_0, SeekOrigin A_1)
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
		throw new NotImplementedException();
	}

	// Token: 0x06003BA6 RID: 15270 RVA: 0x00305DE8 File Offset: 0x00304DE8
	public virtual void ᜁ(long A_0)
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
		throw new NotImplementedException();
	}

	// Token: 0x06003BA7 RID: 15271 RVA: 0x00305E28 File Offset: 0x00304E28
	public virtual void ᜊ()
	{
		for (;;)
		{
			base.Close();
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜂ.Close();
					if (true)
					{
					}
					num = 2;
					continue;
				case 1:
					if (this.ᜄ)
					{
						return;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				case 2:
					return;
				}
				break;
			}
		}
	}

	// Token: 0x06003BA8 RID: 15272 RVA: 0x00305EAC File Offset: 0x00304EAC
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u1CFD()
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
		spr\u1CFD.ᜀ = -99L;
	}

	// Token: 0x04002B64 RID: 11108
	private static readonly long ᜀ;

	// Token: 0x04002B65 RID: 11109
	private readonly sprὟ ᜁ;

	// Token: 0x04002B66 RID: 11110
	private readonly Stream ᜂ;

	// Token: 0x04002B67 RID: 11111
	private readonly long ᜃ;

	// Token: 0x04002B68 RID: 11112
	private bool ᜄ;
}
