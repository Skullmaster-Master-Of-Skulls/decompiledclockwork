using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Threading;
using Spire.Pdf.Actions;
using Spire.Pdf.IO;
using Spire.Pdf.Security;

// Token: 0x0200046E RID: 1134
[DefaultMember("Item")]
internal class spr\u1C3E : spr\u23E2, sprᠶ
{
	// Token: 0x06001D2E RID: 7470 RVA: 0x00166110 File Offset: 0x00165110
	public spr\u23E2 ᜀ(spr\u2017 A_0)
	{
		int num = 10;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (this.ᜂ.ContainsKey(A_0))
				{
					num2 = 3;
					continue;
				}
				goto IL_00AE;
			case 1:
				goto IL_0042;
			case 3:
				goto IL_0098;
			}
			if (spr\u2017.ᜁ(A_0, null))
			{
				if (true)
				{
				}
				num2 = 1;
			}
			else
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0044;
				default:
					if (false)
					{
					}
					num2 = 0;
					break;
				}
			}
		}
		IL_0042:
		throw new ArgumentNullException(PdfNamedAction.b("\ue387\uef89\uf58b", num));
		IL_0044:
		return this.ᜂ[A_0];
		IL_0098:
		goto IL_0044;
		IL_00AE:
		return null;
	}

	// Token: 0x06001D2F RID: 7471 RVA: 0x001661CC File Offset: 0x001651CC
	public void ᜀ(spr\u2017 A_0, spr\u23E2 A_1)
	{
		int num = 5;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				if (spr\u2017.ᜁ(A_0, null))
				{
					num2 = 2;
					continue;
				}
				goto IL_00A7;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_008B;
				}
				break;
			case 3:
				goto IL_0046;
			}
			if (A_1 == null)
			{
				if (true)
				{
				}
				num2 = 3;
			}
			else
			{
				num2 = 1;
			}
		}
		IL_0046:
		throw new ArgumentNullException(PdfNamedAction.b("\uf582\ue484\ueb86ﲈ\uee8a", num));
		IL_008B:
		if (false)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue882\ue084ﺆ", num));
		IL_00A7:
		this.ᜂ[A_0] = A_1;
		this.\u1718();
	}

	// Token: 0x06001D30 RID: 7472 RVA: 0x00166294 File Offset: 0x00165294
	public spr\u23E2 ᜈ(string A_0)
	{
		int num = 17;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 2;
				continue;
			case 1:
				goto IL_0098;
			case 2:
				if (A_0 == string.Empty)
				{
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				goto IL_009A;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_009A;
			default:
				if (false)
				{
				}
				if (A_0 == null)
				{
					goto IL_0052;
				}
				num2 = 0;
				break;
			}
		}
		IL_0052:
		throw new ArgumentNullException(PdfNamedAction.b("\ue48e\uf490\uea92", num));
		IL_0098:
		goto IL_0052;
		IL_009A:
		return this.ᜀ(new spr\u2017(A_0));
	}

	// Token: 0x06001D31 RID: 7473 RVA: 0x0016634C File Offset: 0x0016534C
	public void ᜀ(string A_0, spr\u23E2 A_1)
	{
		int num = 18;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 1;
				continue;
			case 1:
				if (A_0 == string.Empty)
				{
					if (true)
					{
					}
					num2 = 3;
					continue;
				}
				goto IL_009A;
			case 3:
				goto IL_0098;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_009A;
			default:
				if (false)
				{
				}
				if (A_0 == null)
				{
					goto IL_0052;
				}
				num2 = 0;
				break;
			}
		}
		IL_0052:
		throw new ArgumentNullException(PdfNamedAction.b("ﮏ\uf791\ued93", num));
		IL_0098:
		goto IL_0052;
		IL_009A:
		spr\u2017 spr_u = this.ᜅ(A_0);
		this.ᜀ(spr_u, A_1);
		this.\u1718();
	}

	// Token: 0x06001D32 RID: 7474 RVA: 0x0016640C File Offset: 0x0016540C
	public int \u1712()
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
		return this.ᜂ.Count;
	}

	// Token: 0x06001D33 RID: 7475 RVA: 0x00166454 File Offset: 0x00165454
	public ICollection \u1716()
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
		return this.ᜂ.Values;
	}

	// Token: 0x06001D34 RID: 7476 RVA: 0x0016649C File Offset: 0x0016549C
	internal bool ᜐ()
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
		return this.ᜃ;
	}

	// Token: 0x06001D35 RID: 7477 RVA: 0x001664E0 File Offset: 0x001654E0
	internal void ᜅ(bool A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x06001D36 RID: 7478 RVA: 0x00166524 File Offset: 0x00165524
	internal bool \u1717()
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
		return this.ᜄ;
	}

	// Token: 0x06001D37 RID: 7479 RVA: 0x00166568 File Offset: 0x00165568
	internal void ᜃ(bool A_0)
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
		this.\u1718();
	}

	// Token: 0x06001D38 RID: 7480 RVA: 0x001665B0 File Offset: 0x001655B0
	internal bool ᜑ()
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
		return this.ᜅ;
	}

	// Token: 0x06001D39 RID: 7481 RVA: 0x001665F4 File Offset: 0x001655F4
	internal void ᜁ(bool A_0)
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

	// Token: 0x06001D3A RID: 7482 RVA: 0x00166638 File Offset: 0x00165638
	internal ICollection \u1715()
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
		return this.ᜂ.Keys;
	}

	// Token: 0x06001D3B RID: 7483 RVA: 0x00166680 File Offset: 0x00165680
	internal Dictionary<spr\u2017, spr\u23E2> \u1714()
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

	// Token: 0x06001D3C RID: 7484 RVA: 0x001666C4 File Offset: 0x001656C4
	public PrimitiveStatus \u1713()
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
		return this.ᜇ;
	}

	// Token: 0x06001D3D RID: 7485 RVA: 0x00166708 File Offset: 0x00165708
	public void ᜀ(PrimitiveStatus A_0)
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
		this.ᜇ = A_0;
	}

	// Token: 0x06001D3E RID: 7486 RVA: 0x0016674C File Offset: 0x0016574C
	public bool \u1719()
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
		return this.ᜈ;
	}

	// Token: 0x06001D3F RID: 7487 RVA: 0x00166790 File Offset: 0x00165790
	public void ᜂ(bool A_0)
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
		this.ᜈ = A_0;
	}

	// Token: 0x06001D40 RID: 7488 RVA: 0x001667D4 File Offset: 0x001657D4
	public int ᜏ()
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
		return this.ᜉ;
	}

	// Token: 0x06001D41 RID: 7489 RVA: 0x00166818 File Offset: 0x00165818
	public void ᜁ(int A_0)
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
		this.ᜉ = A_0;
	}

	// Token: 0x06001D42 RID: 7490 RVA: 0x0016685C File Offset: 0x0016585C
	internal void ᜁ(sprỨ A_0)
	{
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
			{
				if (false)
				{
				}
				sprỨ sprỨ = this.ᜊ;
				int num = 0;
				for (;;)
				{
					sprỨ sprỨ2;
					switch (num)
					{
					case 0:
						goto IL_0041;
					case 1:
						return;
					case 2:
						if (sprỨ == sprỨ2)
						{
							num = 1;
							continue;
						}
						goto IL_0041;
					}
					break;
					IL_0041:
					if (true)
					{
					}
					sprỨ2 = sprỨ;
					sprỨ sprỨ3 = (sprỨ)Delegate.Combine(sprỨ2, A_0);
					sprỨ = Interlocked.CompareExchange<sprỨ>(ref this.ᜊ, sprỨ3, sprỨ2);
					num = 2;
				}
				break;
			}
			}
		}
	}

	// Token: 0x06001D43 RID: 7491 RVA: 0x001668F4 File Offset: 0x001658F4
	internal void ᜀ(sprỨ A_0)
	{
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
			{
				if (false)
				{
				}
				sprỨ sprỨ = this.ᜊ;
				int num = 0;
				for (;;)
				{
					sprỨ sprỨ2;
					switch (num)
					{
					case 0:
						goto IL_0041;
					case 1:
						if (sprỨ == sprỨ2)
						{
							if (true)
							{
							}
							num = 2;
							continue;
						}
						goto IL_0041;
					case 2:
						return;
					}
					break;
					IL_0041:
					sprỨ2 = sprỨ;
					sprỨ sprỨ3 = (sprỨ)Delegate.Remove(sprỨ2, A_0);
					sprỨ = Interlocked.CompareExchange<sprỨ>(ref this.ᜊ, sprỨ3, sprỨ2);
					num = 1;
				}
				break;
			}
			}
		}
	}

	// Token: 0x06001D44 RID: 7492 RVA: 0x0016698C File Offset: 0x0016598C
	internal void ᜃ(sprỨ A_0)
	{
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
			{
				if (false)
				{
				}
				sprỨ sprỨ = this.ᜋ;
				int num = 0;
				for (;;)
				{
					if (true)
					{
					}
					sprỨ sprỨ2;
					switch (num)
					{
					case 0:
						goto IL_0049;
					case 1:
						if (sprỨ == sprỨ2)
						{
							num = 2;
							continue;
						}
						goto IL_0049;
					case 2:
						return;
					}
					break;
					IL_0049:
					sprỨ2 = sprỨ;
					sprỨ sprỨ3 = (sprỨ)Delegate.Combine(sprỨ2, A_0);
					sprỨ = Interlocked.CompareExchange<sprỨ>(ref this.ᜋ, sprỨ3, sprỨ2);
					num = 1;
				}
				break;
			}
			}
		}
	}

	// Token: 0x06001D45 RID: 7493 RVA: 0x00166A24 File Offset: 0x00165A24
	internal void ᜂ(sprỨ A_0)
	{
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
			{
				if (false)
				{
				}
				sprỨ sprỨ = this.ᜋ;
				int num = 0;
				for (;;)
				{
					sprỨ sprỨ2;
					switch (num)
					{
					case 0:
						goto IL_0041;
					case 1:
						return;
					case 2:
						if (true)
						{
						}
						if (sprỨ == sprỨ2)
						{
							num = 1;
							continue;
						}
						goto IL_0041;
					}
					break;
					IL_0041:
					sprỨ2 = sprỨ;
					sprỨ sprỨ3 = (sprỨ)Delegate.Remove(sprỨ2, A_0);
					sprỨ = Interlocked.CompareExchange<sprỨ>(ref this.ᜋ, sprỨ3, sprỨ2);
					num = 2;
				}
				break;
			}
			}
		}
	}

	// Token: 0x06001D46 RID: 7494 RVA: 0x00166ABC File Offset: 0x00165ABC
	internal spr\u1C3E()
	{
		this.ᜃ = true;
		base..ctor();
		this.ᜂ = new Dictionary<spr\u2017, spr\u23E2>();
		this.ᜄ = true;
	}

	// Token: 0x06001D47 RID: 7495 RVA: 0x00166AE8 File Offset: 0x00165AE8
	internal spr\u1C3E(spr\u1C3E A_0)
	{
		int num = 19;
		this.ᜃ = true;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\uf590朗\uf694\ue396\uf098\uf49a\uf39cﺞ펠\udaa2", num));
		}
		for (;;)
		{
			this.ᜂ = new Dictionary<spr\u2017, spr\u23E2>();
			using (Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator = A_0.ᜂ.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<spr\u2017, spr\u23E2> keyValuePair = enumerator.Current;
					spr\u2017 key = keyValuePair.Key;
					spr\u23E2 value = keyValuePair.Value;
					this.ᜂ[key] = value;
				}
				break;
			}
		}
		this.ᜀ(A_0.\u1713());
		this.ᜀ(this);
		this.ᜄ = true;
	}

	// Token: 0x06001D48 RID: 7496 RVA: 0x00166BAC File Offset: 0x00165BAC
	public bool ᜆ(string A_0)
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
		return this.ᜁ(new spr\u2017(A_0));
	}

	// Token: 0x06001D49 RID: 7497 RVA: 0x00166BF4 File Offset: 0x00165BF4
	public bool ᜁ(spr\u2017 A_0)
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
		return this.ᜂ.ContainsKey(A_0);
	}

	// Token: 0x06001D4A RID: 7498 RVA: 0x00166C3C File Offset: 0x00165C3C
	public void ᜂ(spr\u2017 A_0)
	{
		int num = 4;
		if (!spr\u2017.ᜁ(A_0, null))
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
				this.ᜂ.Remove(A_0);
				this.\u1718();
				return;
			}
		}
		if (true)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue981\ue183ﾅ", num));
	}

	// Token: 0x06001D4B RID: 7499 RVA: 0x00166CB4 File Offset: 0x00165CB4
	public void ᜇ(string A_0)
	{
		int num = 3;
		if (A_0 != null)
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
				this.ᜂ(new spr\u2017(A_0));
				return;
			}
		}
		throw new ArgumentNullException(PdfNamedAction.b("\uea80\ue682ﲄ", num));
	}

	// Token: 0x06001D4C RID: 7500 RVA: 0x00166D20 File Offset: 0x00165D20
	public void ᜋ()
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
		this.ᜂ.Clear();
		this.\u1718();
	}

	// Token: 0x06001D4D RID: 7501 RVA: 0x00166D6C File Offset: 0x00165D6C
	public spr\u23E2 ᜀ(spr\u202B A_0, string A_1, string A_2)
	{
		spr\u23E2 spr_u23E;
		for (;;)
		{
			if (true)
			{
			}
			spr\u1C3E spr_u1C3E = this;
			spr_u23E = spr\u202B.ᜂ(spr_u1C3E.ᜈ(A_1));
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_004D;
				case 1:
					goto IL_004D;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return spr_u23E;
					default:
						if (false)
						{
						}
						if (spr_u23E != null)
						{
							num = 3;
							continue;
						}
						spr_u1C3E = spr\u202B.ᜂ(spr_u1C3E.ᜈ(A_2)) as spr\u1C3E;
						num = 5;
						continue;
					}
					break;
				case 3:
					return spr_u23E;
				case 4:
					spr_u23E = spr\u202B.ᜂ(spr_u1C3E.ᜈ(A_1));
					num = 0;
					continue;
				case 5:
					if (spr_u1C3E != null)
					{
						num = 4;
						continue;
					}
					return spr_u23E;
				}
				break;
				IL_004D:
				num = 2;
			}
		}
		return spr_u23E;
	}

	// Token: 0x06001D4E RID: 7502 RVA: 0x00166E40 File Offset: 0x00165E40
	public spr\u23E2 ᜁ(string A_0, string A_1)
	{
		spr\u23E2 spr_u23E;
		for (;;)
		{
			spr\u1C3E spr_u1C3E = this;
			spr_u23E = spr\u202B.ᜂ(spr_u1C3E.ᜈ(A_0));
			int num = 1;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					if (spr_u1C3E != null)
					{
						num = 5;
						continue;
					}
					return spr_u23E;
				case 1:
					goto IL_004D;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return spr_u23E;
					default:
						if (false)
						{
						}
						if (spr_u23E != null)
						{
							num = 4;
							continue;
						}
						spr_u1C3E = spr\u202B.ᜂ(spr_u1C3E.ᜈ(A_1)) as spr\u1C3E;
						num = 0;
						continue;
					}
					break;
				case 3:
					goto IL_004D;
				case 4:
					return spr_u23E;
				case 5:
					spr_u23E = spr\u202B.ᜂ(spr_u1C3E.ᜈ(A_0));
					num = 3;
					continue;
				}
				break;
				IL_004D:
				num = 2;
			}
		}
		return spr_u23E;
	}

	// Token: 0x06001D4F RID: 7503 RVA: 0x00166F14 File Offset: 0x00165F14
	internal sprᡧ ᜉ(string A_0)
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
		return spr\u202B.ᜂ(this.ᜈ(A_0)) as sprᡧ;
	}

	// Token: 0x06001D50 RID: 7504 RVA: 0x00166F64 File Offset: 0x00165F64
	internal int ᜄ(string A_0)
	{
		int num;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return num;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				spr\u22BC spr_u22BC = spr\u202B.ᜂ(this.ᜈ(A_0)) as spr\u22BC;
				num = 0;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (spr_u22BC != null)
						{
							num2 = 1;
							continue;
						}
						return num;
					case 1:
						num = spr_u22BC.ᜀ();
						num2 = 2;
						continue;
					case 2:
						return num;
					}
					break;
				}
				break;
			}
			}
		}
		return num;
	}

	// Token: 0x06001D51 RID: 7505 RVA: 0x00166FF0 File Offset: 0x00165FF0
	internal virtual void ᜂ(spr\u24E7 A_0)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			A_0.ᜀ(PdfNamedAction.b("膋蒍", num));
			using (Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator = this.ᜂ.GetEnumerator())
			{
				int num2 = 8;
				for (;;)
				{
					KeyValuePair<spr\u2017, spr\u23E2> keyValuePair;
					spr\u2017 key;
					spr\u1C3E spr_u1C3E;
					switch (num2)
					{
					case 0:
						if (keyValuePair.Value is spr\u1736)
						{
							num2 = 6;
							continue;
						}
						goto IL_0383;
					case 1:
						if (!enumerator.MoveNext())
						{
							num2 = 10;
							continue;
						}
						keyValuePair = enumerator.Current;
						key = keyValuePair.Key;
						num2 = 5;
						continue;
					case 2:
						num2 = 0;
						continue;
					case 3:
					{
						int num3;
						List<string> list;
						if (num3 >= list.Count)
						{
							num2 = 9;
							continue;
						}
						spr_u1C3E.ᜇ(list[num3]);
						num3++;
						num2 = 18;
						continue;
					}
					case 4:
						goto IL_0383;
					case 5:
						if (key.ᜅ() == PdfNamedAction.b("쪋\ue18dﺏ\ue691", num))
						{
							num2 = 11;
							continue;
						}
						goto IL_030D;
					case 6:
						goto IL_02E0;
					case 7:
						if (spr_u1C3E == null)
						{
							num2 = 2;
							continue;
						}
						goto IL_0383;
					case 9:
						goto IL_030D;
					case 10:
						num2 = 17;
						continue;
					case 11:
						spr_u1C3E = keyValuePair.Value as spr\u1C3E;
						num2 = 7;
						continue;
					case 12:
					{
						try
						{
							num2 = 3;
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair2;
									if ((keyValuePair2.Value as spr\u1736).ᜅ() is spr\u1C3E)
									{
										num2 = 7;
										continue;
									}
									break;
								}
								case 1:
								{
									Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num2 = 6;
										continue;
									}
									for (;;)
									{
										KeyValuePair<spr\u2017, spr\u23E2> keyValuePair2 = enumerator2.Current;
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											break;
										default:
											goto IL_022A;
										}
									}
									IL_022A:
									if (false)
									{
									}
									num2 = 2;
									continue;
								}
								case 2:
								{
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair2;
									if (keyValuePair2.Value is spr\u1736)
									{
										num2 = 5;
										continue;
									}
									break;
								}
								case 4:
								{
									List<string> list;
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair2;
									list.Add(keyValuePair2.Key.ᜅ());
									num2 = 8;
									continue;
								}
								case 5:
									num2 = 0;
									continue;
								case 6:
									num2 = 10;
									continue;
								case 7:
								{
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair2;
									string text = (((keyValuePair2.Value as spr\u1736).ᜅ() as spr\u1C3E).ᜈ(PdfNamedAction.b("캋\uef8d\ue38f\uf791튓秊\uf697\uee99", num)) as spr\u2017).ᜅ();
									num2 = 9;
									continue;
								}
								case 9:
								{
									string text;
									if (text.Trim().Length == 0)
									{
										num2 = 4;
										continue;
									}
									break;
								}
								case 10:
									goto IL_02CD;
								}
								IL_01C5:
								num2 = 1;
								continue;
								goto IL_01C5;
							}
							IL_02CD:
							goto IL_011C;
						}
						finally
						{
							Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator2;
							((IDisposable)enumerator2).Dispose();
						}
						goto IL_02E0;
						IL_011C:
						int num3 = 0;
						num2 = 14;
						continue;
					}
					case 14:
						goto IL_00C5;
					case 15:
						if (spr_u1C3E != null)
						{
							num2 = 16;
							continue;
						}
						goto IL_030D;
					case 16:
					{
						List<string> list = new List<string>();
						Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator2 = spr_u1C3E.\u1714().GetEnumerator();
						num2 = 12;
						continue;
					}
					case 17:
						goto IL_041E;
					case 18:
						goto IL_00C5;
					}
					goto IL_0098;
					IL_00C5:
					num2 = 3;
					continue;
					IL_012D:
					num2 = 1;
					continue;
					IL_0098:
					goto IL_012D;
					IL_02E0:
					if (true)
					{
					}
					spr_u1C3E = (keyValuePair.Value as spr\u1736).ᜅ() as spr\u1C3E;
					num2 = 4;
					continue;
					IL_030D:
					key.ᜀ(A_0);
					A_0.ᜀ(PdfNamedAction.b("겋", num));
					spr\u23E2 value = keyValuePair.Value;
					value.ᜀ(A_0);
					A_0.ᜀ(PdfNamedAction.b("膋蒍", num));
					num2 = 13;
					continue;
					IL_0383:
					num2 = 15;
				}
				IL_041E:;
			}
			return;
		}
		}
	}

	// Token: 0x06001D52 RID: 7506 RVA: 0x0016746C File Offset: 0x0016646C
	protected internal spr\u2017 ᜅ(string A_0)
	{
		int num = 9;
		if (A_0 != null)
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
				return new spr\u2017(A_0);
			}
		}
		if (true)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue986\ue888\ue68a\ue88c", num));
	}

	// Token: 0x06001D53 RID: 7507 RVA: 0x001674D4 File Offset: 0x001664D4
	protected virtual void ᜀ(spr\u2353 A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_006B;
				}
				break;
			case 2:
				if (true)
				{
				}
				this.ᜊ(this, A_0);
				num = 1;
				continue;
			}
			if (this.ᜊ == null)
			{
				return;
			}
			num = 2;
		}
		IL_006B:
		if (false)
		{
		}
	}

	// Token: 0x06001D54 RID: 7508 RVA: 0x00167554 File Offset: 0x00166554
	protected virtual void ᜁ(spr\u2353 A_0)
	{
		if (true)
		{
		}
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_006B;
				}
				break;
			case 1:
				this.ᜋ(this, A_0);
				num = 0;
				continue;
			}
			if (this.ᜋ == null)
			{
				return;
			}
			num = 1;
		}
		IL_006B:
		if (false)
		{
		}
	}

	// Token: 0x06001D55 RID: 7509 RVA: 0x001675D4 File Offset: 0x001665D4
	public virtual void ᜀ(spr\u24E7 A_0)
	{
		int num = 12;
		if (A_0 != null)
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
				this.ᜀ(A_0, true);
				return;
			}
		}
		if (true)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("ﶉﺋ\ue78d\ue48f\uf791\ue693", num));
	}

	// Token: 0x06001D56 RID: 7510 RVA: 0x0016763C File Offset: 0x0016663C
	internal void ᜀ(spr\u24E7 A_0, bool A_1)
	{
		int num = 9;
		switch (0)
		{
		default:
			for (;;)
			{
				A_0.ᜀ(PdfNamedAction.b("뮆떈", num));
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						PdfSecurity security;
						bool flag;
						security.Enabled = flag;
						num2 = 4;
						continue;
					}
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							if (this.\u1712() > 0)
							{
								num2 = 9;
								continue;
							}
							goto IL_0144;
						}
						break;
					case 2:
						if (A_1)
						{
							num2 = 12;
							continue;
						}
						return;
					case 3:
						if (!this.ᜄ)
						{
							num2 = 0;
							continue;
						}
						goto IL_0144;
					case 4:
						goto IL_0144;
					case 5:
						return;
					case 6:
						if (A_1)
						{
							num2 = 13;
							continue;
						}
						goto IL_00C7;
					case 7:
						goto IL_00C7;
					case 8:
						if (!this.ᜄ)
						{
							num2 = 11;
							continue;
						}
						goto IL_009B;
					case 9:
					{
						PdfSecurity security = A_0.ᜂ().Security;
						bool flag = security.Enabled;
						if (true)
						{
						}
						num2 = 8;
						continue;
					}
					case 10:
						goto IL_009B;
					case 11:
					{
						PdfSecurity security;
						security.Enabled = false;
						num2 = 10;
						continue;
					}
					case 12:
					{
						spr\u2353 spr_u = new spr\u2353(A_0);
						this.ᜁ(spr_u);
						num2 = 5;
						continue;
					}
					case 13:
					{
						spr\u2353 spr_u2 = new spr\u2353(A_0);
						this.ᜀ(spr_u2);
						num2 = 7;
						continue;
					}
					}
					break;
					IL_009B:
					this.ᜂ(A_0);
					num2 = 3;
					continue;
					IL_00C7:
					num2 = 1;
					continue;
					IL_0144:
					A_0.ᜀ(PdfNamedAction.b("릆랈", num));
					A_0.ᜀ(PdfNamedAction.b("誆莈", num));
					num2 = 2;
				}
			}
			return;
		}
	}

	// Token: 0x06001D57 RID: 7511 RVA: 0x00167838 File Offset: 0x00166838
	internal void ᜁ(string A_0, spr\u23E2 A_1)
	{
		if (A_1 != null)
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
				this.ᜀ(A_0, A_1);
				return;
			}
		}
		if (true)
		{
		}
		this.ᜂ.Remove(new spr\u2017(A_0));
	}

	// Token: 0x06001D58 RID: 7512 RVA: 0x00167894 File Offset: 0x00166894
	internal void ᜀ(string A_0, sprℓ A_1)
	{
		if (A_1 == null)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0025;
				}
			}
			IL_0025:
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜂ.Remove(new spr\u2017(A_0));
			return;
		}
		this.ᜁ(A_0, A_1.ᜀ());
	}

	// Token: 0x06001D59 RID: 7513 RVA: 0x001678F4 File Offset: 0x001668F4
	internal static void ᜀ(spr\u1C3E A_0, string A_1, sprℓ A_2)
	{
		if (A_2 == null)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0025;
				}
			}
			IL_0025:
			if (true)
			{
			}
			if (false)
			{
			}
			A_0.ᜂ(new spr\u2017(A_1));
			return;
		}
		spr\u1C3E.ᜀ(A_0, A_1, A_2.ᜀ());
	}

	// Token: 0x06001D5A RID: 7514 RVA: 0x00167950 File Offset: 0x00166950
	internal static void ᜀ(spr\u1C3E A_0, string A_1, spr\u23E2 A_2)
	{
		if (A_2 == null)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0025;
				}
			}
			IL_0025:
			if (true)
			{
			}
			if (false)
			{
			}
			A_0.ᜂ(new spr\u2017(A_1));
			return;
		}
		A_0.ᜀ(A_1, A_2);
	}

	// Token: 0x06001D5B RID: 7515 RVA: 0x001679A8 File Offset: 0x001669A8
	internal void ᜀ(string A_0, bool A_1)
	{
		spr\u1DD5 spr_u1DD = this.ᜈ(A_0) as spr\u1DD5;
		if (spr_u1DD != null)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0032;
				}
			}
			IL_0032:
			if (true)
			{
			}
			if (false)
			{
			}
			spr_u1DD.ᜂ(A_1);
			this.\u1718();
			return;
		}
		this.ᜀ(A_0, new spr\u1DD5(A_1));
	}

	// Token: 0x06001D5C RID: 7516 RVA: 0x00167A10 File Offset: 0x00166A10
	internal void ᜀ(string A_0, int A_1)
	{
		spr\u22BC spr_u22BC = this.ᜈ(A_0) as spr\u22BC;
		if (spr_u22BC != null)
		{
			for (;;)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_003A;
				}
			}
			IL_003A:
			if (false)
			{
			}
			spr_u22BC.ᜀ(A_1);
			this.\u1718();
			return;
		}
		this.ᜀ(A_0, new spr\u22BC(A_1));
	}

	// Token: 0x06001D5D RID: 7517 RVA: 0x00167A78 File Offset: 0x00166A78
	internal void ᜀ(string A_0, float A_1)
	{
		spr\u22BC spr_u22BC = this.ᜈ(A_0) as spr\u22BC;
		if (spr_u22BC != null)
		{
			for (;;)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_003A;
				}
			}
			IL_003A:
			if (false)
			{
			}
			spr_u22BC.ᜁ(A_1);
			this.\u1718();
			return;
		}
		this.ᜀ(A_0, new spr\u22BC(A_1));
	}

	// Token: 0x06001D5E RID: 7518 RVA: 0x00167AE0 File Offset: 0x00166AE0
	internal void ᜀ(string A_0, params spr\u23E2[] A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0037:
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0098:
					num = 6;
					break;
				case 1:
					goto IL_0057;
				default:
					goto IL_0057;
				}
				int num2;
				spr\u2077 spr_u;
				for (;;)
				{
					IL_0010:
					switch (num)
					{
					case 0:
						goto IL_00D2;
					case 1:
						goto IL_00A6;
					case 2:
						return;
					case 3:
						goto IL_00A6;
					case 4:
						if (num2 >= A_1.Length)
						{
							num = 2;
							continue;
						}
						goto IL_0089;
					case 5:
						if (spr_u != null)
						{
							num = 7;
							continue;
						}
						spr_u = new spr\u2077();
						this.ᜀ(A_0, spr_u);
						num = 3;
						continue;
					case 6:
						goto IL_00D2;
					case 7:
						spr_u.ᜆ();
						this.\u1718();
						num = 1;
						continue;
					}
					goto IL_0037;
					IL_00A6:
					num2 = 0;
					num = 0;
					continue;
					IL_00D2:
					num = 4;
				}
				IL_0089:
				spr\u23E2 spr_u23E = A_1[num2];
				spr_u.ᜃ(spr_u23E);
				num2++;
				goto IL_0098;
				IL_0057:
				if (true)
				{
				}
				if (false)
				{
				}
				spr_u = this.ᜈ(A_0) as spr\u2077;
				num = 5;
				goto IL_0010;
			}
			return;
		}
	}

	// Token: 0x06001D5F RID: 7519 RVA: 0x00167BFC File Offset: 0x00166BFC
	internal void ᜀ(string A_0, DateTime A_1)
	{
		sprᡧ sprᡧ = this.ᜈ(A_0) as sprᡧ;
		if (sprᡧ != null)
		{
			for (;;)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_003A;
				}
			}
			IL_003A:
			if (false)
			{
			}
			sprᡧ.ᜅ(sprᡧ.ᜀ(A_1));
			this.\u1718();
			return;
		}
		this.ᜀ(A_0, new sprᡧ(sprᡧ.ᜀ(A_1)));
	}

	// Token: 0x06001D60 RID: 7520 RVA: 0x00167C70 File Offset: 0x00166C70
	internal DateTime ᜀ(sprᡧ A_0)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			string text;
			string text2;
			string text3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_004D;
				case 2:
				{
					bool flag;
					if (!flag)
					{
						num2 = 4;
						continue;
					}
					goto IL_0110;
				}
				case 3:
					goto IL_011C;
				case 4:
					if (true)
					{
					}
					num2 = 5;
					continue;
				case 5:
					goto IL_005B;
				}
				if (A_0 == null)
				{
					num2 = 0;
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
					text = PdfNamedAction.b("\uf58b\uf78d\ue98f\ueb91\ud993\udb95ﲗﺙ풛횝춟쾡힣향", num);
					text2 = PdfNamedAction.b("좋뒍", num);
					bool flag = A_0.ᜋ().Contains(text2);
					text3 = string.Empty.PadRight(text.Length);
					num2 = 2;
					continue;
				}
				}
				IL_0110:
				num2 = 3;
			}
			IL_004D:
			throw new ArgumentNullException(PdfNamedAction.b("\ue88b\uef8d\ue48f\uf791삓ﾕ\uf597ﾙ쾛\uea9d튟쮡쪣솥", num));
			IL_005B:
			string text4 = A_0.ᜋ().Substring(0, text3.Length);
			goto IL_0135;
			IL_011C:
			text4 = A_0.ᜋ().Substring(text2.Length, text3.Length);
			IL_0135:
			text3 = text4;
			return DateTime.ParseExact(text3, text, DateTimeFormatInfo.InvariantInfo, DateTimeStyles.AllowLeadingWhite);
		}
		}
	}

	// Token: 0x06001D61 RID: 7521 RVA: 0x00167DC0 File Offset: 0x00166DC0
	internal void ᜂ(string A_0, string A_1)
	{
		sprᡧ sprᡧ = this.ᜈ(A_0) as sprᡧ;
		if (sprᡧ != null)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0032;
				}
			}
			IL_0032:
			if (false)
			{
			}
			sprᡧ.ᜅ(A_1);
			this.\u1718();
			return;
		}
		if (true)
		{
		}
		this.ᜀ(A_0, new sprᡧ(A_1));
	}

	// Token: 0x06001D62 RID: 7522 RVA: 0x00167E28 File Offset: 0x00166E28
	internal static void ᜀ(spr\u1C3E A_0, string A_1, string A_2)
	{
		spr\u2017 spr_u = A_0.ᜈ(A_1) as spr\u2017;
		if (spr\u2017.ᜀ(spr_u, null))
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0038;
				}
			}
			IL_0038:
			if (true)
			{
			}
			if (false)
			{
			}
			spr_u.ᜃ(A_2);
			A_0.\u1718();
			return;
		}
		A_0.ᜀ(A_1, new spr\u2017(A_2));
	}

	// Token: 0x06001D63 RID: 7523 RVA: 0x00167E98 File Offset: 0x00166E98
	internal void ᜀ(string A_0, string A_1)
	{
		spr\u2017 spr_u = this.ᜈ(A_0) as spr\u2017;
		if (spr\u2017.ᜀ(spr_u, null))
		{
			for (;;)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0040;
				}
			}
			IL_0040:
			if (false)
			{
			}
			spr_u.ᜃ(A_1);
			this.\u1718();
			return;
		}
		this.ᜀ(A_0, new spr\u2017(A_1));
	}

	// Token: 0x06001D64 RID: 7524 RVA: 0x00167F08 File Offset: 0x00166F08
	internal void ᜀ(string A_0, string A_1, bool A_2)
	{
		int num = 17;
		spr\u2017 spr_u = this.ᜈ(A_0) as spr\u2017;
		string text = A_1.Replace(PdfNamedAction.b("겎", num), PdfNamedAction.b("겎ꎐꂒ", num)).Replace(PdfNamedAction.b("꾎", num), PdfNamedAction.b("겎ꎐꎒ", num)).Replace(PdfNamedAction.b("ꂎ", num), PdfNamedAction.b("겎ꎐ햒", num));
		if (spr\u2017.ᜀ(spr_u, null))
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00A6;
				}
			}
			IL_00A6:
			if (false)
			{
			}
			spr_u.ᜃ(text);
			this.\u1718();
			return;
		}
		if (true)
		{
		}
		this.ᜀ(A_0, new spr\u2017(text));
	}

	// Token: 0x06001D65 RID: 7525 RVA: 0x00167FE4 File Offset: 0x00166FE4
	public bool ᜎ()
	{
		int num = 0;
		for (;;)
		{
			IL_000A:
			switch (num)
			{
			case 1:
				this.ᜆ = this.ᜀ();
				num = 2;
				continue;
			case 2:
				goto IL_0066;
			}
			while (!this.ᜆ)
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
					num = 1;
					goto IL_000A;
				}
			}
			break;
		}
		IL_0066:
		return this.ᜆ;
	}

	// Token: 0x06001D66 RID: 7526 RVA: 0x0016806C File Offset: 0x0016706C
	public void ᜄ(bool A_0)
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

	// Token: 0x06001D67 RID: 7527 RVA: 0x001680B0 File Offset: 0x001670B0
	private bool ᜀ()
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			bool flag = false;
			IEnumerator enumerator = this.\u1716().GetEnumerator();
			try
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						sprᠶ sprᠶ;
						if (sprᠶ.ᜀ())
						{
							num = 6;
							continue;
						}
						break;
					}
					case 1:
					{
						if (!enumerator.MoveNext())
						{
							num = 8;
							continue;
						}
						spr\u23E2 spr_u23E = (spr\u23E2)enumerator.Current;
						sprᠶ sprᠶ = spr_u23E as sprᠶ;
						num = 3;
						continue;
					}
					case 2:
						num = 0;
						continue;
					case 3:
					{
						sprᠶ sprᠶ;
						if (sprᠶ != null)
						{
							goto IL_0087;
						}
						break;
					}
					case 5:
						goto IL_0105;
					case 6:
						flag = true;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0087;
						default:
							if (false)
							{
							}
							num = 7;
							continue;
						}
						break;
					case 7:
						goto IL_00F9;
					case 8:
						goto IL_00F9;
					}
					goto IL_0066;
					IL_0087:
					num = 2;
					continue;
					IL_0092:
					num = 1;
					continue;
					IL_0066:
					goto IL_0092;
					IL_00F9:
					num = 5;
				}
				IL_0105:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (disposable != null)
							{
								num = 1;
								continue;
							}
							goto IL_014E;
						case 1:
							disposable.Dispose();
							num = 2;
							continue;
						case 2:
							goto IL_014C;
						}
						break;
					}
				}
				IL_014C:
				IL_014E:;
			}
			return flag;
		}
		}
	}

	// Token: 0x06001D68 RID: 7528 RVA: 0x00168220 File Offset: 0x00167220
	public void ᜀ(object A_0)
	{
		if (true)
		{
		}
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				return;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003E;
				default:
					if (false)
					{
					}
					goto IL_003E;
				}
				break;
			case 3:
				num = 4;
				continue;
			case 4:
				if (A_0 is spr\u1C3E)
				{
					num = 2;
					continue;
				}
				return;
			}
			if (!(A_0 is sprᨥ))
			{
				num = 3;
				continue;
			}
			IL_003E:
			this.ᜆ = false;
			num = 1;
		}
	}

	// Token: 0x06001D69 RID: 7529 RVA: 0x001682BC File Offset: 0x001672BC
	internal void \u1718()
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
		this.ᜆ = true;
	}

	// Token: 0x04001994 RID: 6548
	private const string ᜀ = "<<";

	// Token: 0x04001995 RID: 6549
	private const string ᜁ = ">>";

	// Token: 0x04001996 RID: 6550
	private Dictionary<spr\u2017, spr\u23E2> ᜂ;

	// Token: 0x04001997 RID: 6551
	private bool ᜃ;

	// Token: 0x04001998 RID: 6552
	private bool ᜄ;

	// Token: 0x04001999 RID: 6553
	private bool ᜅ;

	// Token: 0x0400199A RID: 6554
	private bool ᜆ;

	// Token: 0x0400199B RID: 6555
	private PrimitiveStatus ᜇ;

	// Token: 0x0400199C RID: 6556
	private bool ᜈ;

	// Token: 0x0400199D RID: 6557
	private int ᜉ;

	// Token: 0x0400199E RID: 6558
	private sprỨ ᜊ;

	// Token: 0x0400199F RID: 6559
	private sprỨ ᜋ;
}
