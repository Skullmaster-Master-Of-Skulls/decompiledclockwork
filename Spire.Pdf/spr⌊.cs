using System;
using System.Collections;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.Format;

// Token: 0x02000A94 RID: 2708
internal class spr\u230A : sprត
{
	// Token: 0x060054D0 RID: 21712 RVA: 0x00447664 File Offset: 0x00446664
	internal spr\u230A(string A_0, spr\u1B6F A_1)
	{
		this.ᜃ = A_0;
		this.ᜀ = A_1.ᜄ();
		this.ᜂ = A_1;
		this.ᜁ = 0;
	}

	// Token: 0x060054D1 RID: 21713 RVA: 0x00447698 File Offset: 0x00446698
	internal void ᜀ(spr\u244F A_0, spr\u1B6F A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 9;
			for (;;)
			{
				ArrayList arrayList;
				int num2;
				int num3;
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
						goto IL_0161;
					case 1:
					{
						spr\u1B6F spr_u1B6F = new spr\u1B6F(A_1.ᜀ(), arrayList);
						spr\u244F spr_u244F = new spr\u244F();
						spr_u244F.ᜀ(FormatAttributeEnum.ListStartAt, Math.Abs((int)arrayList[arrayList.Count - 1]));
						spr\u1DF7 spr_u1DF = new spr\u1DF7(spr_u244F, spr_u1B6F);
						this.ᜀ(spr_u1DF);
						num2++;
						num = 5;
						continue;
					}
					case 2:
						goto IL_0173;
					case 3:
						goto IL_00EB;
					case 4:
						A_0.ᜀ(FormatAttributeEnum.ListStartAt, Math.Abs((int)A_1.ᜂ()[A_1.ᜂ().Count - 1]));
						num = 0;
						continue;
					case 5:
						goto IL_0173;
					case 6:
						goto IL_00EB;
					case 7:
						if (num3 > num2)
						{
							num = 1;
							continue;
						}
						arrayList.Add(A_1.ᜂ()[num3]);
						num3++;
						num = 3;
						continue;
					case 8:
						if (true)
						{
						}
						num2 = 0;
						num = 2;
						continue;
					case 10:
						if (num2 >= A_1.ᜁ() - 1)
						{
							num = 4;
							continue;
						}
						goto IL_010F;
					}
					if (A_1.ᜄ() == ListType.NumberedList)
					{
						num = 8;
						continue;
					}
					goto IL_01CD;
					IL_00EB:
					num = 7;
					continue;
					IL_0173:
					num = 10;
					continue;
				}
				IL_010F:
				arrayList = new ArrayList(num2);
				num3 = 0;
				num = 6;
			}
			IL_0161:
			IL_01CD:
			spr\u1DF7 spr_u1DF2 = new spr\u1DF7(A_0, A_1);
			this.ᜀ(spr_u1DF2);
			return;
		}
		}
	}

	// Token: 0x060054D2 RID: 21714 RVA: 0x00447884 File Offset: 0x00446884
	internal override void ᜀ(sprត A_0)
	{
		int num = 0;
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
			this.ᜁ++;
			if (A_0 is spr\u1DF7)
			{
				base.ᜀ(A_0);
				return;
			}
			break;
		}
		throw new ArgumentException(PdfNamedAction.b("\u2e7d\ue17f\ue581\ue183ꚅ慎\uef89\uef8b\ue18d\uf78fﲑﶓ\ue295\uf197\uf599\uf29b뺝욟쎡춣쪥춧캩芫", num));
	}

	// Token: 0x060054D3 RID: 21715 RVA: 0x004478FC File Offset: 0x004468FC
	internal override void ᜀ(sprᢢ A_0)
	{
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
			A_0.ᜀ(this.ᜀ, this.ᜃ);
			IEnumerator enumerator = base.ᜃ();
			try
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 2:
						goto IL_00A6;
					case 3:
						num = 2;
						continue;
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							num = 3;
							continue;
						}
						spr\u1DF7 spr_u1DF = (spr\u1DF7)enumerator.Current;
						spr_u1DF.ᜀ(A_0);
						num = 1;
						continue;
					}
					}
					IL_0084:
					num = 4;
					continue;
					goto IL_0084;
				}
				IL_00A6:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00E6;
						case 1:
							if (disposable != null)
							{
								num = 2;
								continue;
							}
							goto IL_00F0;
						case 2:
							disposable.Dispose();
							num = 0;
							continue;
						}
						break;
					}
				}
				IL_00E6:
				if (true)
				{
				}
				IL_00F0:;
			}
			break;
		}
		}
		A_0.ᜅ();
	}

	// Token: 0x060054D4 RID: 21716 RVA: 0x00447A10 File Offset: 0x00446A10
	internal string ᜀ()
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

	// Token: 0x060054D5 RID: 21717 RVA: 0x00447A54 File Offset: 0x00446A54
	internal ListType ᜂ()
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
		return this.ᜀ;
	}

	// Token: 0x060054D6 RID: 21718 RVA: 0x00447A98 File Offset: 0x00446A98
	internal spr\u1B6F ᜁ()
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

	// Token: 0x060054D7 RID: 21719 RVA: 0x00447ADC File Offset: 0x00446ADC
	internal void ᜀ(spr\u1B6F A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x04003CD8 RID: 15576
	private new readonly ListType ᜀ;

	// Token: 0x04003CD9 RID: 15577
	private int ᜁ;

	// Token: 0x04003CDA RID: 15578
	private spr\u1B6F ᜂ;

	// Token: 0x04003CDB RID: 15579
	private new readonly string ᜃ;
}
