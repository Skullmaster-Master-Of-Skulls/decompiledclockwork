using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x020008AD RID: 2221
internal class spr\u2424 : Stream
{
	// Token: 0x060044ED RID: 17645 RVA: 0x00373878 File Offset: 0x00372878
	public spr\u2424(Stream A_0)
		: this(A_0, 6, false)
	{
	}

	// Token: 0x060044EE RID: 17646 RVA: 0x00373890 File Offset: 0x00372890
	public spr\u2424(Stream A_0, int A_1)
		: this(A_0, A_1, false)
	{
	}

	// Token: 0x060044EF RID: 17647 RVA: 0x003738A8 File Offset: 0x003728A8
	public spr\u2424(Stream A_0, int A_1, bool A_2)
	{
		this.ᜉ = A_0;
		this.ᜅ.ᜁ(A_1);
	}

	// Token: 0x060044F0 RID: 17648 RVA: 0x003738F8 File Offset: 0x003728F8
	public virtual bool ᜀ()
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
		return false;
	}

	// Token: 0x060044F1 RID: 17649 RVA: 0x00373934 File Offset: 0x00372934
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
		return false;
	}

	// Token: 0x060044F2 RID: 17650 RVA: 0x00373970 File Offset: 0x00372970
	public virtual bool ᜃ()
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
		return true;
	}

	// Token: 0x060044F3 RID: 17651 RVA: 0x003739AC File Offset: 0x003729AC
	public virtual long ᜆ()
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
		return 0L;
	}

	// Token: 0x060044F4 RID: 17652 RVA: 0x003739EC File Offset: 0x003729EC
	public virtual long ᜄ()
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
		return 0L;
	}

	// Token: 0x060044F5 RID: 17653 RVA: 0x00373A2C File Offset: 0x00372A2C
	public virtual void ᜀ(long A_0)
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
	}

	// Token: 0x060044F6 RID: 17654 RVA: 0x00373A68 File Offset: 0x00372A68
	public virtual void ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 14;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01CE;
				default:
					if (false)
					{
					}
					goto IL_0184;
				}
				break;
			case 2:
				if (this.ᜅ.\u1713 <= 0)
				{
					num2 = 6;
					continue;
				}
				goto IL_0184;
			case 3:
				this.ᜉ.Write(this.ᜇ, 0, 4192 - this.ᜅ.\u1717);
				num2 = 10;
				continue;
			case 4:
				goto IL_01E9;
			case 5:
				return;
			case 6:
				num2 = 9;
				continue;
			case 7:
				if (this.ᜅ.\u1717 < 4192)
				{
					num2 = 3;
					continue;
				}
				goto IL_0137;
			case 8:
				goto IL_01CE;
			case 9:
				if (this.ᜅ.\u1717 != 0)
				{
					num2 = 11;
					continue;
				}
				goto IL_0184;
			case 10:
				goto IL_0137;
			case 11:
				return;
			}
			if (A_2 == 0)
			{
				num2 = 5;
				continue;
			}
			this.ᜅ.ᜑ = A_0;
			this.ᜅ.\u1712 = A_1;
			this.ᜅ.\u1713 = A_2;
			num2 = 1;
			continue;
			IL_01CE:
			int num3;
			if (num3 != 0)
			{
				num2 = 4;
				continue;
			}
			if (true)
			{
			}
			num2 = 7;
			continue;
			IL_0137:
			num2 = 2;
			continue;
			IL_0184:
			this.ᜅ.\u1715 = this.ᜇ;
			this.ᜅ.\u1716 = 0;
			this.ᜅ.\u1717 = 4192;
			num3 = this.ᜅ.ᜃ(this.ᜆ);
			num2 = 8;
		}
		return;
		IL_01E9:
		throw new IOException(PdfNamedAction.b("\ue88b\ueb8d\uf68fﺑ\uf593\ue295\uf197\uf499ﮛ꒝肟", num) + this.ᜅ.\u1719);
	}

	// Token: 0x060044F7 RID: 17655 RVA: 0x00373C64 File Offset: 0x00372C64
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
		return 0L;
	}

	// Token: 0x060044F8 RID: 17656 RVA: 0x00373CA4 File Offset: 0x00372CA4
	public virtual void ᜁ(long A_0)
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
	}

	// Token: 0x060044F9 RID: 17657 RVA: 0x00373CE0 File Offset: 0x00372CE0
	public virtual int ᜁ(byte[] A_0, int A_1, int A_2)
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
		return 0;
	}

	// Token: 0x060044FA RID: 17658 RVA: 0x00373D1C File Offset: 0x00372D1C
	public virtual void ᜅ()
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
		this.ᜉ.Flush();
	}

	// Token: 0x060044FB RID: 17659 RVA: 0x00373D64 File Offset: 0x00372D64
	public virtual void ᜀ(byte A_0)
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
		this.ᜈ[0] = A_0;
		this.Write(this.ᜈ, 0, 1);
	}

	// Token: 0x060044FC RID: 17660 RVA: 0x00373DB8 File Offset: 0x00372DB8
	public void ᜇ()
	{
		int num = 1;
		for (;;)
		{
			for (;;)
			{
				this.ᜅ.\u1715 = this.ᜇ;
				this.ᜅ.\u1716 = 0;
				this.ᜅ.\u1717 = 4192;
				int num2 = this.ᜅ.ᜃ(4);
				int num3;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00E0:
					num3 = 4;
					break;
				default:
					if (false)
					{
					}
					num3 = 6;
					break;
				}
				for (;;)
				{
					switch (num3)
					{
					case 0:
						num3 = 8;
						continue;
					case 1:
						goto IL_012F;
					case 2:
						if (this.ᜅ.\u1717 != 0)
						{
							num3 = 10;
							continue;
						}
						break;
					case 3:
						num3 = 2;
						continue;
					case 4:
						if (4192 - this.ᜅ.\u1717 > 0)
						{
							num3 = 7;
							continue;
						}
						goto IL_00B7;
					case 5:
						if (this.ᜅ.\u1713 <= 0)
						{
							num3 = 3;
							continue;
						}
						break;
					case 6:
						if (true)
						{
						}
						if (num2 != 1)
						{
							num3 = 0;
							continue;
						}
						goto IL_00E0;
					case 7:
						this.ᜉ.Write(this.ᜇ, 0, 4192 - this.ᜅ.\u1717);
						num3 = 9;
						continue;
					case 8:
						if (num2 != 0)
						{
							num3 = 1;
							continue;
						}
						goto IL_00E0;
					case 9:
						goto IL_00B7;
					case 10:
						goto IL_0157;
					}
					break;
					IL_00B7:
					num3 = 5;
				}
			}
		}
		IL_012F:
		throw new IOException(PdfNamedAction.b("᭾\ue480\ue582\ue984\ue686ﶈ\ue28a\ue38c\ue88eꮐ뎒", num) + this.ᜅ.\u1719);
		IL_0157:
		this.Flush();
	}

	// Token: 0x060044FD RID: 17661 RVA: 0x00373F7C File Offset: 0x00372F7C
	public void ᜁ()
	{
		while (this.ᜅ == null)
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
				return;
			}
		}
		this.ᜅ.ᜅ();
		this.ᜅ.ᜁ();
		this.ᜅ = null;
	}

	// Token: 0x060044FE RID: 17662 RVA: 0x00373FE0 File Offset: 0x00372FE0
	public virtual void ᜈ()
	{
		try
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.ᜇ();
		}
		catch (IOException)
		{
		}
		finally
		{
			if (true)
			{
			}
			this.ᜁ();
			this.ᜉ.Close();
			this.ᜉ = null;
		}
	}

	// Token: 0x0400318B RID: 12683
	public const int ᜀ = 0;

	// Token: 0x0400318C RID: 12684
	public const int ᜁ = 0;

	// Token: 0x0400318D RID: 12685
	public const int ᜂ = 1;

	// Token: 0x0400318E RID: 12686
	public const int ᜃ = 4;

	// Token: 0x0400318F RID: 12687
	private const int ᜄ = 4192;

	// Token: 0x04003190 RID: 12688
	private spr\u229C ᜅ = new spr\u229C();

	// Token: 0x04003191 RID: 12689
	protected int ᜆ;

	// Token: 0x04003192 RID: 12690
	protected byte[] ᜇ = new byte[4192];

	// Token: 0x04003193 RID: 12691
	private byte[] ᜈ = new byte[1];

	// Token: 0x04003194 RID: 12692
	protected Stream ᜉ;
}
