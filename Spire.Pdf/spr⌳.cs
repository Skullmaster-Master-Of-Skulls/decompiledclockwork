using System;
using System.Collections;
using Spire.Pdf.Actions;

// Token: 0x02000613 RID: 1555
internal class spr\u2333 : IEnumerable, IEnumerator
{
	// Token: 0x06002C8D RID: 11405 RVA: 0x002254C0 File Offset: 0x002244C0
	public spr\u2333(string A_0)
	{
		this.ᜀ = A_0;
		this.ᜃ();
	}

	// Token: 0x06002C8E RID: 11406 RVA: 0x002254E0 File Offset: 0x002244E0
	public IEnumerator ᜂ()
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
		return this;
	}

	// Token: 0x06002C8F RID: 11407 RVA: 0x0022551C File Offset: 0x0022451C
	public bool ᜀ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return false;
			case 1:
				goto IL_00B8;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (sprᝅ.ᜀ(this.ᜀ, this.ᜂ))
					{
						num = 1;
						continue;
					}
					goto IL_00BC;
				}
				break;
			}
			if (this.ᜂ >= this.ᜀ.Length)
			{
				if (true)
				{
				}
				num = 0;
			}
			else
			{
				num = 3;
			}
		}
		return false;
		IL_00B8:
		this.ᜁ = sprᝅ.ᜁ(this.ᜀ, this.ᜂ);
		this.ᜂ += 2;
		return true;
		IL_00BC:
		this.ᜁ = (int)this.ᜀ[this.ᜂ];
		this.ᜂ++;
		return true;
	}

	// Token: 0x06002C90 RID: 11408 RVA: 0x0022560C File Offset: 0x0022460C
	public void ᜃ()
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
		this.ᜂ = 0;
	}

	// Token: 0x06002C91 RID: 11409 RVA: 0x00225650 File Offset: 0x00224650
	public object ᜁ()
	{
		int num = 15;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			if (this.ᜂ != 0)
			{
				return this.ᜁ;
			}
			break;
		}
		if (true)
		{
		}
		throw new InvalidOperationException(PdfNamedAction.b("좌\ue18e\ue490ﺒ\uf094\ue596\uf898\uef9a\uf29c\ued9e膠쮢쒤풦覨얪슬\udbae醰톲킴튶ힸ鮺캼쮾ꃀ뇂뇄ꋆ귈\ue5ca", num));
	}

	// Token: 0x06002C92 RID: 11410 RVA: 0x002256C0 File Offset: 0x002246C0
	public static int ᜀ(string A_0)
	{
		int num;
		for (;;)
		{
			IL_0018:
			num = 0;
			spr\u2333 spr_u = new spr\u2333(A_0);
			for (;;)
			{
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_002B;
					case 1:
						if (!spr_u.ᜀ())
						{
							num2 = 3;
							continue;
						}
						num++;
						num2 = 0;
						continue;
					case 2:
						goto IL_002B;
					case 3:
						goto IL_0043;
					}
					goto IL_0018;
					IL_002B:
					num2 = 1;
				}
				IL_0043:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0059;
				}
			}
		}
		IL_0059:
		if (true)
		{
		}
		if (false)
		{
		}
		return num;
	}

	// Token: 0x0400233B RID: 9019
	private readonly string ᜀ;

	// Token: 0x0400233C RID: 9020
	private int ᜁ;

	// Token: 0x0400233D RID: 9021
	private int ᜂ;
}
