using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x02000597 RID: 1431
internal class sprᩅ : Stream
{
	// Token: 0x06002906 RID: 10502 RVA: 0x001FAE74 File Offset: 0x001F9E74
	private void ᜀ()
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

	// Token: 0x06002907 RID: 10503 RVA: 0x001FAEC8 File Offset: 0x001F9EC8
	public virtual int ᜊ()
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

	// Token: 0x06002908 RID: 10504 RVA: 0x001FAF0C File Offset: 0x001F9F0C
	public virtual void ᜁ(int A_0)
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

	// Token: 0x06002909 RID: 10505 RVA: 0x001FAF50 File Offset: 0x001F9F50
	public virtual long ᜌ()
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

	// Token: 0x0600290A RID: 10506 RVA: 0x001FAF98 File Offset: 0x001F9F98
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
		return this.ᜀ.\u1718;
	}

	// Token: 0x0600290B RID: 10507 RVA: 0x001FAFE0 File Offset: 0x001F9FE0
	public sprᩅ(Stream A_0)
	{
		this.ᜀ();
		this.ᜆ = A_0;
		this.ᜀ.ᜄ();
		this.ᜅ = false;
	}

	// Token: 0x0600290C RID: 10508 RVA: 0x001FB038 File Offset: 0x001FA038
	public sprᩅ(Stream A_0, int A_1)
	{
		this.ᜀ();
		this.ᜆ = A_0;
		this.ᜀ.ᜁ(A_1);
		this.ᜅ = true;
	}

	// Token: 0x0600290D RID: 10509 RVA: 0x001FB090 File Offset: 0x001FA090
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
		this.ᜄ[0] = (byte)A_0;
		this.Write(this.ᜄ, 0, 1);
	}

	// Token: 0x0600290E RID: 10510 RVA: 0x001FB0E4 File Offset: 0x001FA0E4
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
		this.ᜀ((int)A_0);
	}

	// Token: 0x0600290F RID: 10511 RVA: 0x001FB128 File Offset: 0x001FA128
	public virtual void ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 10;
		int num2 = 16;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				if (this.ᜅ)
				{
					num2 = 12;
					continue;
				}
				int num3 = this.ᜀ.ᜂ(this.ᜂ);
				num2 = 7;
				continue;
			}
			case 1:
				return;
			case 2:
			{
				int num3;
				if (num3 != 1)
				{
					num2 = 15;
					continue;
				}
				goto IL_0110;
			}
			case 3:
				goto IL_0213;
			case 4:
				if (!this.ᜅ)
				{
					num2 = 18;
					continue;
				}
				num2 = 13;
				continue;
			case 5:
				return;
			case 6:
			{
				int num3;
				if (num3 != 0)
				{
					num2 = 8;
					continue;
				}
				goto IL_0110;
			}
			case 7:
				goto IL_0213;
			case 8:
				num2 = 2;
				continue;
			case 9:
				num2 = 11;
				continue;
			case 10:
				goto IL_00BC;
			case 11:
				if (this.ᜀ.\u1717 == 0)
				{
					goto IL_00BC;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0080;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				break;
			case 12:
			{
				int num3 = this.ᜀ.ᜃ(this.ᜂ);
				num2 = 3;
				continue;
			}
			case 13:
				goto IL_0080;
			case 14:
				goto IL_01B1;
			case 15:
				num2 = 4;
				continue;
			case 17:
				if (this.ᜀ.\u1713 <= 0)
				{
					num2 = 9;
					continue;
				}
				goto IL_00BC;
			case 18:
				num2 = 14;
				continue;
			}
			if (A_2 == 0)
			{
				num2 = 1;
				continue;
			}
			byte[] array = new byte[A_0.Length];
			Buffer.BlockCopy(A_0, 0, array, 0, A_0.Length);
			this.ᜀ.ᜑ = array;
			this.ᜀ.\u1712 = A_1;
			this.ᜀ.\u1713 = A_2;
			num2 = 10;
			continue;
			IL_00BC:
			this.ᜀ.\u1715 = this.ᜃ;
			this.ᜀ.\u1716 = 0;
			this.ᜀ.\u1717 = this.ᜁ;
			num2 = 0;
			continue;
			IL_0110:
			this.ᜆ.Write(this.ᜃ, 0, this.ᜁ - this.ᜀ.\u1717);
			num2 = 17;
			continue;
			IL_0213:
			num2 = 6;
		}
		return;
		IL_0080:
		string text = PdfNamedAction.b("\uec87\uef89", num);
		goto IL_0253;
		IL_01B1:
		text = PdfNamedAction.b("\ue187\ue489", num);
		IL_0253:
		throw new spr\u2500(text + PdfNamedAction.b("\uee87\ue689\ued8b揄憐ﲑ\uf393겕뢗", num) + this.ᜀ.\u1719);
	}

	// Token: 0x06002910 RID: 10512 RVA: 0x001FB3F8 File Offset: 0x001FA3F8
	public virtual void ᜂ()
	{
		int num = 8;
		for (;;)
		{
			for (;;)
			{
				this.ᜀ.\u1715 = this.ᜃ;
				this.ᜀ.\u1716 = 0;
				this.ᜀ.\u1717 = this.ᜁ;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_015F;
					case 1:
						num2 = 4;
						continue;
					case 2:
						goto IL_0248;
					case 3:
					{
						int num3 = this.ᜀ.ᜃ(4);
						num2 = 2;
						continue;
					}
					case 4:
					{
						if (true)
						{
						}
						int num3;
						if (num3 != 0)
						{
							num2 = 17;
							continue;
						}
						goto IL_024D;
					}
					case 5:
						if (this.ᜅ)
						{
							num2 = 3;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0248;
						default:
						{
							if (false)
							{
							}
							int num3 = this.ᜀ.ᜂ(4);
							num2 = 18;
							continue;
						}
						}
						break;
					case 6:
						if (this.ᜁ - this.ᜀ.\u1717 > 0)
						{
							num2 = 12;
							continue;
						}
						goto IL_010A;
					case 7:
						try
						{
							this.Flush();
							return;
						}
						catch
						{
							return;
						}
						goto IL_010A;
					case 8:
						goto IL_0141;
					case 9:
						if (this.ᜀ.\u1717 != 0)
						{
							num2 = 7;
							continue;
						}
						break;
					case 10:
						goto IL_010A;
					case 11:
					{
						int num3;
						if (num3 != 1)
						{
							num2 = 1;
							continue;
						}
						goto IL_024D;
					}
					case 12:
						this.ᜆ.Write(this.ᜃ, 0, this.ᜁ - this.ᜀ.\u1717);
						num2 = 10;
						continue;
					case 13:
						num2 = 8;
						continue;
					case 14:
						num2 = 9;
						continue;
					case 15:
						if (this.ᜀ.\u1713 <= 0)
						{
							num2 = 14;
							continue;
						}
						break;
					case 16:
						if (!this.ᜅ)
						{
							num2 = 13;
							continue;
						}
						num2 = 0;
						continue;
					case 17:
						num2 = 16;
						continue;
					case 18:
						goto IL_00B1;
					}
					break;
					IL_00B1:
					num2 = 11;
					continue;
					IL_0248:
					goto IL_00B1;
					IL_010A:
					num2 = 15;
					continue;
					IL_024D:
					num2 = 6;
				}
			}
		}
		IL_0141:
		string text = PdfNamedAction.b("\uef85\ue687", num);
		goto IL_020C;
		IL_015F:
		text = PdfNamedAction.b("\ue285\ued87", num);
		IL_020C:
		throw new spr\u2500(text + PdfNamedAction.b("\ue085\ue487\ueb89\uf88b\ue78dﺏ\uf591꺓뚕", num) + this.ᜀ.\u1719);
	}

	// Token: 0x06002911 RID: 10513 RVA: 0x001FB6C0 File Offset: 0x001FA6C0
	public virtual void ᜁ()
	{
		for (;;)
		{
			IL_0000:
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_0080;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						this.ᜀ.ᜅ();
						num = 1;
						continue;
					}
					break;
				case 3:
					goto IL_0046;
				}
				if (this.ᜅ)
				{
					num = 2;
				}
				else
				{
					this.ᜀ.ᜆ();
					num = 3;
				}
			}
		}
		IL_0046:
		IL_0080:
		this.ᜀ.ᜁ();
		this.ᜀ = null;
	}

	// Token: 0x06002912 RID: 10514 RVA: 0x001FB76C File Offset: 0x001FA76C
	public virtual void ᜃ()
	{
		try
		{
			try
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.ᜂ();
			}
			catch
			{
			}
			if (true)
			{
			}
		}
		finally
		{
			this.ᜁ();
			this.ᜆ.Close();
			this.ᜆ = null;
		}
	}

	// Token: 0x06002913 RID: 10515 RVA: 0x001FB7EC File Offset: 0x001FA7EC
	public virtual void ᜈ()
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
		this.ᜆ.Flush();
	}

	// Token: 0x06002914 RID: 10516 RVA: 0x001FB834 File Offset: 0x001FA834
	public virtual int ᜁ(byte[] A_0, int A_1, int A_2)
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
		return 0;
	}

	// Token: 0x06002915 RID: 10517 RVA: 0x001FB870 File Offset: 0x001FA870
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
	}

	// Token: 0x06002916 RID: 10518 RVA: 0x001FB8AC File Offset: 0x001FA8AC
	public virtual long ᜀ(long A_0, SeekOrigin A_1)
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

	// Token: 0x06002917 RID: 10519 RVA: 0x001FB8EC File Offset: 0x001FA8EC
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
		return false;
	}

	// Token: 0x06002918 RID: 10520 RVA: 0x001FB928 File Offset: 0x001FA928
	public virtual bool ᜅ()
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
		return false;
	}

	// Token: 0x06002919 RID: 10521 RVA: 0x001FB964 File Offset: 0x001FA964
	public virtual bool ᜋ()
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
		return false;
	}

	// Token: 0x0600291A RID: 10522 RVA: 0x001FB9A0 File Offset: 0x001FA9A0
	public virtual long ᜉ()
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

	// Token: 0x0600291B RID: 10523 RVA: 0x001FB9E0 File Offset: 0x001FA9E0
	public virtual long ᜇ()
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

	// Token: 0x0600291C RID: 10524 RVA: 0x001FBA20 File Offset: 0x001FAA20
	public virtual void ᜀ(long A_0)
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
	}

	// Token: 0x04002075 RID: 8309
	protected internal spr\u229C ᜀ = new spr\u229C();

	// Token: 0x04002076 RID: 8310
	protected internal int ᜁ = 4096;

	// Token: 0x04002077 RID: 8311
	protected internal int ᜂ;

	// Token: 0x04002078 RID: 8312
	protected internal byte[] ᜃ;

	// Token: 0x04002079 RID: 8313
	protected internal byte[] ᜄ = new byte[1];

	// Token: 0x0400207A RID: 8314
	protected internal bool ᜅ;

	// Token: 0x0400207B RID: 8315
	private Stream ᜆ;
}
