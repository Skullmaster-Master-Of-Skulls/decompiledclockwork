using System;
using Spire.Pdf;
using Spire.Pdf.Actions;
using Spire.Pdf.IO;

// Token: 0x02000A7D RID: 2685
internal class spr\u1736 : spr\u23E2
{
	// Token: 0x06005437 RID: 21559 RVA: 0x0043A408 File Offset: 0x00439408
	internal spr\u23E2 ᜅ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0044;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0093;
				default:
					if (false)
					{
					}
					num = 4;
					continue;
				}
				break;
			case 3:
				goto IL_0058;
			case 4:
				if (this.ᜀ == null)
				{
					num = 0;
					continue;
				}
				goto IL_0093;
			}
			if (!spr\u1A7C.ᜀ(this.ᜂ, null))
			{
				if (true)
				{
				}
				num = 1;
				continue;
			}
			IL_0044:
			this.ᜀ = this.ᜀ();
			num = 3;
		}
		IL_0058:
		IL_0093:
		return this.ᜀ;
	}

	// Token: 0x06005438 RID: 21560 RVA: 0x0043A4B8 File Offset: 0x004394B8
	internal int ᜂ()
	{
		int num = 2;
		for (;;)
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
				switch (num)
				{
				case 0:
					if (this.ᜃ < 0)
					{
						goto IL_00C1;
					}
					goto IL_00CE;
				case 1:
					goto IL_0083;
				case 3:
				{
					this.ᜁ.ᜄ(this.ᜂ);
					sprᦄ sprᦄ;
					this.ᜃ = sprᦄ.ᜀ() - 1;
					num = 1;
					continue;
				}
				case 4:
				{
					sprᦄ sprᦄ = this.ᜁ.\u1712();
					this.ᜃ = sprᦄ.ᜂ(this.ᜂ);
					num = 0;
					continue;
				}
				}
				if (true)
				{
				}
				if (this.ᜃ < 0)
				{
					num = 4;
					continue;
				}
				goto IL_00CE;
			}
			IL_00C1:
			num = 3;
		}
		IL_0083:
		IL_00CE:
		return this.ᜃ;
	}

	// Token: 0x06005439 RID: 21561 RVA: 0x0043A59C File Offset: 0x0043959C
	internal spr\u1A7C ᜁ()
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
		return this.ᜂ;
	}

	// Token: 0x0600543A RID: 21562 RVA: 0x0043A5E0 File Offset: 0x004395E0
	public PrimitiveStatus ᜄ()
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

	// Token: 0x0600543B RID: 21563 RVA: 0x0043A624 File Offset: 0x00439624
	public void ᜀ(PrimitiveStatus A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x0600543C RID: 21564 RVA: 0x0043A668 File Offset: 0x00439668
	public bool ᜇ()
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
		return this.ᜅ;
	}

	// Token: 0x0600543D RID: 21565 RVA: 0x0043A6AC File Offset: 0x004396AC
	public void ᜀ(bool A_0)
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
		this.ᜅ = A_0;
	}

	// Token: 0x0600543E RID: 21566 RVA: 0x0043A6F0 File Offset: 0x004396F0
	public int ᜆ()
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
		return this.ᜆ;
	}

	// Token: 0x0600543F RID: 21567 RVA: 0x0043A734 File Offset: 0x00439734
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
		this.ᜆ = A_0;
	}

	// Token: 0x06005440 RID: 21568 RVA: 0x0043A778 File Offset: 0x00439778
	public spr\u1736(sprℓ A_0)
		: this(A_0.ᜀ())
	{
	}

	// Token: 0x06005441 RID: 21569 RVA: 0x0043A794 File Offset: 0x00439794
	public spr\u1736(spr\u23E2 A_0)
	{
		int num = 19;
		this.ᜃ = -1;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("ﺐ\uf192ﾔ", num));
		}
		this.ᜀ = A_0;
	}

	// Token: 0x06005442 RID: 21570 RVA: 0x0043A7D8 File Offset: 0x004397D8
	internal spr\u1736(spr\u1A7C A_0, spr\u202B A_1)
	{
		int num = 19;
		this.ᜃ = -1;
		base..ctor();
		if (A_1 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\uf290\ue192杖\ue496\uea98쾚ﲜﶞ춠욢", num));
		}
		if (spr\u1A7C.ᜁ(A_0, null))
		{
			throw new ArgumentNullException(PdfNamedAction.b("\ue390\uf692\uf394\uf296\ueb98ﺚ\uf39cﲞ쒠", num));
		}
		this.ᜁ = A_1;
		this.ᜂ = A_0;
	}

	// Token: 0x06005443 RID: 21571 RVA: 0x0043A844 File Offset: 0x00439844
	public void ᜀ(spr\u24E7 A_0)
	{
		int num = 14;
		int num2 = 1;
		spr\u1A7C spr_u1A7C;
		for (;;)
		{
			spr\u202B spr_u202B;
			switch (num2)
			{
			case 0:
			{
				long num3;
				A_0.ᜀ(num3);
				num2 = 7;
				continue;
			}
			case 2:
			{
				long num3;
				if (A_0.ᜀ() != num3)
				{
					num2 = 0;
					continue;
				}
				goto IL_011B;
			}
			case 3:
				goto IL_0050;
			case 4:
				goto IL_004E;
			case 5:
				if (spr_u202B.ᜍ() is PdfNewDocument)
				{
					num2 = 6;
					continue;
				}
				goto IL_0050;
			case 6:
				this.ᜅ().ᜀ(true);
				num2 = 3;
				continue;
			case 7:
				goto IL_00B7;
			}
			IL_0043:
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (false)
				{
				}
				if (true)
				{
				}
				long num3 = A_0.ᜀ();
				spr_u202B = A_0.ᜂ().CrossTable;
				num2 = 5;
				continue;
			}
			}
			goto IL_0043;
			IL_0050:
			spr_u1A7C = spr_u202B.ᜃ(this.ᜅ());
			num2 = 2;
		}
		IL_004E:
		throw new ArgumentNullException(PdfNamedAction.b("ﮋﲍ憐\ue691\uf193\ue495", num));
		IL_00B7:
		IL_011B:
		spr_u1A7C.ᜀ(A_0);
	}

	// Token: 0x06005444 RID: 21572 RVA: 0x0043A974 File Offset: 0x00439974
	public virtual bool ᜀ(object A_0)
	{
		bool flag;
		for (;;)
		{
			spr\u1736 spr_u = A_0 as spr\u1736;
			flag = spr\u1736.ᜀ(spr_u, null);
			int num = 5;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					return flag;
				case 1:
					if (spr\u1A7C.ᜀ(spr_u.ᜂ, null))
					{
						num = 6;
						continue;
					}
					goto IL_00EA;
				case 2:
					return flag;
				case 3:
					goto IL_005F;
				case 4:
					num = 1;
					continue;
				case 5:
					if (flag)
					{
						num = 3;
						continue;
					}
					return flag;
				case 6:
					flag &= spr\u1A7C.ᜁ(spr_u.ᜂ, this.ᜂ);
					num = 2;
					continue;
				case 7:
					if (!spr\u1A7C.ᜀ(this.ᜂ, null))
					{
						goto IL_00EA;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005F;
					default:
						if (false)
						{
						}
						num = 4;
						continue;
					}
					break;
				}
				break;
				IL_005F:
				num = 7;
				continue;
				IL_00EA:
				flag &= spr_u.ᜅ() == this.ᜅ();
				num = 0;
			}
		}
		return flag;
	}

	// Token: 0x06005445 RID: 21573 RVA: 0x0043AA8C File Offset: 0x00439A8C
	public virtual int ᜃ()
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
		return this.ᜅ().GetHashCode();
	}

	// Token: 0x06005446 RID: 21574 RVA: 0x0043AAD4 File Offset: 0x00439AD4
	public static bool ᜁ(spr\u1736 A_0, spr\u1736 A_1)
	{
		for (;;)
		{
			if (true)
			{
			}
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0 != null)
					{
						num = 2;
						continue;
					}
					goto IL_0043;
				case 1:
					if (A_1 == null)
					{
						goto IL_006F;
					}
					goto IL_0079;
				case 2:
					num = 1;
					continue;
				case 3:
					goto IL_0043;
				}
				break;
				IL_006F:
				num = 3;
				continue;
				IL_0043:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006F;
				default:
					goto IL_0059;
				}
			}
		}
		IL_0059:
		if (false)
		{
		}
		return A_0 == A_1;
		IL_0079:
		return A_0.Equals(A_1);
	}

	// Token: 0x06005447 RID: 21575 RVA: 0x0043AB64 File Offset: 0x00439B64
	public static bool ᜀ(spr\u1736 A_0, spr\u1736 A_1)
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
		return !spr\u1736.ᜁ(A_0, A_1);
	}

	// Token: 0x06005448 RID: 21576 RVA: 0x0043ABAC File Offset: 0x00439BAC
	private spr\u23E2 ᜀ()
	{
		spr\u23E2 spr_u23E;
		for (;;)
		{
			spr_u23E = null;
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					spr_u23E = this.ᜁ.\u1712().ᜂ(this.ᜂ());
					num = 5;
					continue;
				case 1:
					if (this.ᜀ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00A3;
				case 2:
					spr_u23E = this.ᜀ;
					num = 4;
					continue;
				case 3:
					if (spr\u1A7C.ᜀ(this.ᜂ, null))
					{
						num = 0;
						continue;
					}
					num = 1;
					continue;
				case 4:
					goto IL_0051;
				case 5:
					goto IL_00A1;
				}
				break;
			}
		}
		IL_0051:
		if (true)
		{
		}
		IL_00A1:
		IL_00A3:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0051;
		default:
			if (false)
			{
			}
			return spr_u23E;
		}
	}

	// Token: 0x04003C34 RID: 15412
	private spr\u23E2 ᜀ;

	// Token: 0x04003C35 RID: 15413
	private spr\u202B ᜁ;

	// Token: 0x04003C36 RID: 15414
	private spr\u1A7C ᜂ;

	// Token: 0x04003C37 RID: 15415
	internal int ᜃ;

	// Token: 0x04003C38 RID: 15416
	private PrimitiveStatus ᜄ;

	// Token: 0x04003C39 RID: 15417
	private bool ᜅ;

	// Token: 0x04003C3A RID: 15418
	private int ᜆ;
}
