using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.Format;

// Token: 0x02000B83 RID: 2947
internal class spr\u20BC
{
	// Token: 0x06005C40 RID: 23616 RVA: 0x0049D55C File Offset: 0x0049C55C
	internal spr\u20BC(spr\u2157 A_0)
	{
		this.ᜁ = A_0;
	}

	// Token: 0x06005C41 RID: 23617 RVA: 0x0049D578 File Offset: 0x0049C578
	internal spr\u230A ᜀ(spr\u1B6F A_0, out int A_1)
	{
		switch (0)
		{
		default:
		{
			spr\u230A spr_u230A;
			for (;;)
			{
				spr_u230A = null;
				A_1 = A_0.ᜁ();
				bool flag = false;
				spr\u244F spr_u244F = this.ᜀ(A_0);
				bool flag2 = false;
				IEnumerator enumerator = this.ᜁ.ᜃ();
				int num = 6;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return spr_u230A;
					case 1:
						if (flag2)
						{
							num = 3;
							continue;
						}
						goto IL_0297;
					case 2:
					{
						if (true)
						{
						}
						spr\u1DF7 spr_u1DF = new spr\u1DF7(spr_u244F, A_0);
						spr_u230A.ᜀ(spr_u1DF);
						num = 5;
						continue;
					}
					case 3:
						num = 4;
						continue;
					case 4:
						if (!flag)
						{
							return spr_u230A;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0092;
						default:
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					case 5:
						return spr_u230A;
					case 6:
						try
						{
							num = 3;
							for (;;)
							{
								switch (num)
								{
								case 0:
								{
									spr\u230A spr_u230A2;
									if (A_0.ᜁ() < spr_u230A2.ᜆ())
									{
										num = 7;
										continue;
									}
									flag = A_0.ᜂ(spr_u230A2.ᜁ());
									flag2 = true;
									num = 10;
									continue;
								}
								case 1:
								{
									spr\u230A spr_u230A2;
									spr\u1DF7 spr_u1DF2;
									if (spr_u1DF2.ᜀ(spr_u244F, spr_u230A2.ᜂ() == ListType.BulletList))
									{
										num = 8;
										continue;
									}
									goto IL_018B;
								}
								case 2:
									goto IL_023D;
								case 4:
									goto IL_023D;
								case 5:
								{
									spr\u230A spr_u230A2;
									spr_u230A = spr_u230A2;
									spr_u230A2.ᜀ(A_0);
									num = 2;
									continue;
								}
								case 6:
								{
									if (!enumerator.MoveNext())
									{
										num = 4;
										continue;
									}
									spr\u230A spr_u230A2 = (spr\u230A)enumerator.Current;
									num = 13;
									continue;
								}
								case 7:
								{
									spr\u230A spr_u230A2;
									spr\u1DF7 spr_u1DF2 = (spr\u1DF7)spr_u230A2.ᜀ(A_0.ᜁ());
									num = 1;
									continue;
								}
								case 8:
									flag2 = true;
									num = 11;
									continue;
								case 9:
									num = 0;
									continue;
								case 10:
									goto IL_018B;
								case 11:
									goto IL_018B;
								case 12:
									if (flag2)
									{
										num = 5;
										continue;
									}
									break;
								case 13:
								{
									spr\u230A spr_u230A2;
									if (A_0.ᜁ(spr_u230A2.ᜁ()))
									{
										num = 9;
										continue;
									}
									break;
								}
								case 14:
									goto IL_0249;
								}
								IL_0105:
								num = 6;
								continue;
								goto IL_0105;
								IL_018B:
								num = 12;
								continue;
								IL_023D:
								num = 14;
							}
							IL_0249:
							goto IL_0092;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_0294;
									case 1:
										disposable.Dispose();
										num = 0;
										continue;
									case 2:
										if (disposable != null)
										{
											num = 1;
											continue;
										}
										goto IL_0296;
									}
									break;
								}
							}
							IL_0294:
							IL_0296:;
						}
						goto IL_0297;
					}
					break;
					IL_0092:
					num = 1;
					continue;
					IL_0297:
					spr_u230A = new spr\u230A(this.ᜀ(), A_0);
					spr_u230A.ᜀ(spr_u244F, A_0);
					this.ᜁ.ᜀ(spr_u230A);
					num = 0;
				}
			}
			return spr_u230A;
		}
		}
	}

	// Token: 0x06005C42 RID: 23618 RVA: 0x0049D8A4 File Offset: 0x0049C8A4
	private spr\u244F ᜀ(spr\u1B6F A_0)
	{
		switch (0)
		{
		default:
		{
			spr\u244F spr_u244F;
			for (;;)
			{
				spr_u244F = new spr\u244F();
				spr_u244F.ᜀ(FormatAttributeEnum.FontFace, A_0.ᜀ().ᜏ());
				spr_u244F.ᜀ(FormatAttributeEnum.FontSize, A_0.ᜀ().ᜍ());
				spr_u244F.ᜀ(FormatAttributeEnum.FontStyle, A_0.ᜀ().ᜈ());
				spr_u244F.ᜀ(FormatAttributeEnum.ListLevel, A_0.ᜁ());
				if (true)
				{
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
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (A_0.ᜄ() == ListType.BulletList)
							{
								num = 1;
								continue;
							}
							goto IL_0107;
						case 1:
							spr_u244F.ᜀ(FormatAttributeEnum.ListNumberFormat, A_0.ᜀ().ᜋ().Substring(0, A_0.ᜀ().ᜋ().Length - 1));
							num = 2;
							continue;
						case 2:
							goto IL_0105;
						}
						break;
					}
					break;
				}
				}
			}
			IL_0105:
			IL_0107:
			PointF pointF = A_0.ᜀ().ᜦ().ᜦ()
				.ᜦ()
				.ᜂ(new PointF(A_0.ᜀ().ᜆ().Left, A_0.ᜀ().ᜆ().Top));
			spr_u244F.ᜀ(FormatAttributeEnum.ListNumberPosition, pointF.X);
			spr_u244F.ᜀ(FormatAttributeEnum.ListTextPosition, pointF.X + A_0.ᜀ().ᜆ().Width + A_0.ᜃ());
			spr_u244F.ᜀ(FormatAttributeEnum.TabPosition, pointF.X + A_0.ᜀ().ᜆ().Width + A_0.ᜃ());
			return spr_u244F;
		}
		}
	}

	// Token: 0x06005C43 RID: 23619 RVA: 0x0049DA74 File Offset: 0x0049CA74
	private string ᜀ()
	{
		int num = 0;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return PdfNamedAction.b("㉽\ue97f\uf181\uf083", num) + ++this.ᜀ;
	}

	// Token: 0x04003FD7 RID: 16343
	private int ᜀ;

	// Token: 0x04003FD8 RID: 16344
	private readonly spr\u2157 ᜁ;
}
