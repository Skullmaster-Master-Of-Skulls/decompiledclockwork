using System;
using System.Collections;
using Spire.Pdf.Actions;

// Token: 0x0200095E RID: 2398
internal class spr\u1B44 : spr\u227D
{
	// Token: 0x0600499F RID: 18847 RVA: 0x003B2E88 File Offset: 0x003B1E88
	public spr\u1B44(spr\u2512 A_0)
	{
		this.ᜁ = A_0;
	}

	// Token: 0x060049A0 RID: 18848 RVA: 0x003B2EA4 File Offset: 0x003B1EA4
	public sprᢻ[] ᜀ()
	{
		int num = 9;
		sprᢻ[] array2;
		try
		{
			ArrayList arrayList;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				switch (0)
				{
				default:
				{
					arrayList = new ArrayList();
					spr\u2545 spr_u = new spr\u2545(this.ᜁ);
					try
					{
						for (;;)
						{
							string text = spr_u.ᜀ(4, PdfNamedAction.b("\uf286愈Ꚋ\uec8cﲎ\uf290朗ﲔ", num));
							int num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									if (string.Compare(text, PdfNamedAction.b("\uf386ﶈ\ue88a\ueb8c", num), true) != 0)
									{
										num2 = 4;
										continue;
									}
									spr_u.ᜐ();
									uint num3 = spr_u.ᜑ();
									uint[] array = new uint[num3];
									int num4 = 0;
									num2 = 5;
									continue;
								}
								case 1:
									goto IL_01AE;
								case 2:
								{
									uint[] array;
									int num4;
									if (num4 >= array.Length)
									{
										num2 = 3;
										continue;
									}
									array[num4] = spr_u.ᜑ();
									spr᥍ spr᥍ = new spr\u24E6(num4, spr\u25A2.ᜁ().ᜁ(), this.ᜁ, (long)((ulong)array[num4]));
									sprᢻ sprᢻ = new sprᢻ(spr\u25A2.ᜁ(), spr᥍);
									spr\u200B spr_u200B = new spr\u200B();
									sprᜠ sprᜠ = (sprᜠ)spr_u200B.ᜀ(sprᢻ);
									sprᢻ = new sprᢻ(sprᜠ.ᜅ(), sprᜠ.ᜊ(), spr\u25A2.ᜁ(), spr᥍);
									arrayList.Add(sprᢻ);
									num4++;
									num2 = 6;
									continue;
								}
								case 3:
									num2 = 1;
									continue;
								case 4:
									goto IL_00AE;
								case 5:
									goto IL_00C4;
								case 6:
									goto IL_00C4;
								}
								break;
								IL_00C4:
								num2 = 2;
							}
						}
						IL_00AE:
						throw new spr\u23DD(PdfNamedAction.b("캆\ue788\ue88a\ue28cﶎ\ue390\uf692\uf694\ue396릘쾚즜\udc9e膠얢첤쮦첨讪얬쪮킰ힲ킴얶鞸", num));
						IL_01AE:;
					}
					finally
					{
						int num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 1:
								goto IL_01EB;
							case 2:
								((IDisposable)spr_u).Dispose();
								num2 = 1;
								continue;
							}
							if (spr_u == null)
							{
								break;
							}
							num2 = 2;
						}
						IL_01EB:;
					}
					break;
				}
				}
				break;
			}
			array2 = (sprᢻ[])arrayList.ToArray(typeof(sprᢻ));
		}
		catch (spr\u222D)
		{
			throw;
		}
		catch (Exception ex)
		{
			throw new spr\u23DD(PdfNamedAction.b("솆\ue688\ue58a歷꾎\ue190\uf292\ue794\ue496\uf098\uf59a煮뾞쒠\udba2욤슦\ud9a8\udfaa쒬삮\udfb0", num), ex);
		}
		if (true)
		{
		}
		return array2;
	}

	// Token: 0x0400351F RID: 13599
	private const string ᜀ = "ttcf";

	// Token: 0x04003520 RID: 13600
	private spr\u2512 ᜁ;
}
