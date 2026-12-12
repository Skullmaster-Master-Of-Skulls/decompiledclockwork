using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x02000425 RID: 1061
internal class sprῒ : spr\u21C6
{
	// Token: 0x06001AF9 RID: 6905 RVA: 0x0015308C File Offset: 0x0015208C
	public spr\u2392 ᜀ(sprᢻ A_0)
	{
		int num = 9;
		try
		{
			this.ᜁ = A_0.ᜅ()[0];
			this.ᜀ = new spr\u25F9(A_0);
			this.ᜀ();
		}
		catch (EndOfStreamException ex)
		{
			if (spr\u23A2.ᜀ().ᜂ() != spr\u23A2.ParsingStrictness.Tolerant)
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
					if (false)
					{
					}
					throw new sprᵶ(PdfNamedAction.b("솆\ue688\ue58a歷꾎\ue190\uf292\ue794\ue496\uf098\uf59a煮뾞쒠\udba2욤슦\ud9a8\udfaa쒬삮\udfb0", num), ex);
				}
			}
		}
		catch (spr\u222D)
		{
			throw;
		}
		catch (Exception ex2)
		{
			throw new sprᵶ(PdfNamedAction.b("솆\ue688\ue58a歷꾎\ue190\uf292\ue794\ue496\uf098\uf59a煮뾞쒠\udba2욤슦\ud9a8\udfaa쒬삮\udfb0", num), ex2);
		}
		return this.ᜀ;
	}

	// Token: 0x06001AFA RID: 6906 RVA: 0x00153160 File Offset: 0x00152160
	private void ᜀ()
	{
		spr\u20B2 spr_u20B = new spr\u20B2(this.ᜁ.ᜁ(), this.ᜁ.ᜁ().ᜄ());
		try
		{
			sprᵵ sprᵵ = new sprᵵ(spr_u20B, this.ᜀ);
			this.ᜀ = sprᵵ.ᜀ();
		}
		finally
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0091;
				case 1:
					((IDisposable)spr_u20B).Dispose();
					num = 0;
					continue;
				}
				if (spr_u20B == null)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0093;
				default:
					if (false)
					{
					}
					num = 1;
					break;
				}
			}
			IL_0091:
			IL_0093:;
		}
		if (true)
		{
		}
	}

	// Token: 0x04001905 RID: 6405
	private spr\u25F9 ᜀ;

	// Token: 0x04001906 RID: 6406
	private spr᥍ ᜁ;
}
