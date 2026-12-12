using System;
using System.Drawing;
using Spire.CompoundFile.Doc;
using Spire.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Fields.Shape;

// Token: 0x020001DF RID: 479
internal class spr\u1807
{
	// Token: 0x060014D6 RID: 5334 RVA: 0x00152D38 File Offset: 0x00151D38
	internal spr\u1807(sprᤎ A_0, spr\u21E4 A_1)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
	}

	// Token: 0x060014D7 RID: 5335 RVA: 0x00152D5C File Offset: 0x00151D5C
	internal void ᜀ(int A_0, object A_1)
	{
		for (;;)
		{
			this.ᜂ++;
			int num = 8;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					this.ᜊ = sprṍ.ᜅ((int)A_1);
					num = 9;
					continue;
				case 1:
					if (A_0 != 4110)
					{
						num = 7;
						continue;
					}
					goto IL_0171;
				case 2:
					goto IL_0252;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01E5;
					default:
						if (false)
						{
						}
						if (A_0 != 4121)
						{
							num = 5;
							continue;
						}
						goto IL_035D;
					}
					break;
				case 4:
					goto IL_01E5;
				case 5:
					return;
				case 6:
					num = 1;
					continue;
				case 7:
					num = 3;
					continue;
				case 8:
					switch (A_0)
					{
					case 448:
						goto IL_017E;
					case 449:
						goto IL_0164;
					case 450:
						goto IL_0327;
					case 451:
					case 473:
					case 474:
					case 475:
					case 481:
						goto IL_02A8;
					case 452:
						goto IL_03D6;
					case 453:
					case 472:
					case 476:
					case 480:
					case 483:
					case 484:
					case 485:
					case 486:
					case 487:
					case 488:
					case 489:
					case 490:
					case 491:
					case 492:
					case 493:
					case 494:
					case 495:
					case 496:
					case 497:
					case 498:
					case 499:
					case 500:
					case 501:
					case 502:
						return;
					case 454:
						goto IL_02F6;
					case 455:
					case 457:
					case 458:
					case 510:
						goto IL_035D;
					case 456:
					case 509:
						goto IL_0206;
					case 459:
						num = 4;
						continue;
					case 460:
					case 511:
						goto IL_036D;
					case 461:
						goto IL_0227;
					case 462:
						goto IL_0215;
					case 463:
						goto IL_02B7;
					case 464:
						goto IL_0409;
					case 465:
						goto IL_0315;
					case 466:
						goto IL_019E;
					case 467:
						goto IL_0339;
					case 468:
						goto IL_02E4;
					case 469:
						goto IL_034B;
					case 470:
						goto IL_0303;
					case 471:
						goto IL_0257;
					case 477:
					case 478:
					case 479:
					case 482:
						goto IL_028F;
					case 503:
						goto IL_02D5;
					case 504:
					case 506:
						goto IL_02C6;
					case 505:
						goto IL_03BB;
					case 507:
						goto IL_01B0;
					case 508:
						goto IL_01BF;
					default:
						num = 6;
						continue;
					}
					break;
				case 9:
					goto IL_0239;
				}
				break;
				IL_01E5:
				if ((int)A_1 > 0)
				{
					num = 0;
					continue;
				}
				IL_0239:
				this.ᜂ--;
				num = 2;
			}
		}
		IL_0164:
		this.ᜆ = sprṍ.ᜁ(A_1);
		return;
		IL_0171:
		this.ᜃ = (byte[])A_1;
		return;
		IL_017E:
		this.ᜅ = spr\u23B0.ᜁ((Color)A_1);
		this.ᜂ--;
		return;
		IL_019E:
		this.ᜏ = sprᥜ.ᜀ((StrokeArrowWidth)A_1);
		return;
		IL_01B0:
		this.ᜂ--;
		return;
		IL_01BF:
		this.\u1716 = sprṍ.ᜀ(A_1);
		this.ᜂ--;
		return;
		IL_0206:
		this.ᜂ--;
		return;
		IL_0215:
		this.ᜌ = sprᥜ.ᜀ((LineDashing)A_1);
		return;
		IL_0227:
		this.ᜋ = sprᥜ.ᜀ((ShapeLineStyle)A_1);
		return;
		IL_0252:
		return;
		IL_0257:
		this.\u1714 = sprᥜ.ᜀ((StrokeEndCap)A_1);
		return;
		IL_028F:
		this.ᜂ--;
		return;
		IL_02A8:
		this.ᜂ--;
		return;
		IL_02B7:
		this.ᜂ--;
		return;
		IL_02C6:
		this.ᜂ--;
		return;
		IL_02D5:
		this.ᜂ--;
		return;
		IL_02E4:
		this.ᜑ = sprᥜ.ᜀ((StrokeArrowWidth)A_1);
		return;
		IL_02F6:
		this.ᜉ = (string)A_1;
		return;
		IL_0303:
		this.\u1713 = sprᥜ.ᜀ((StrokeJoinStyle)A_1);
		return;
		IL_0315:
		this.ᜎ = sprᥜ.ᜀ((ArrowType)A_1);
		return;
		IL_0327:
		this.ᜇ = spr\u23B0.ᜁ((Color)A_1);
		return;
		IL_0339:
		this.ᜐ = sprᥜ.ᜀ((StrokeArrowLength)A_1);
		return;
		IL_034B:
		this.\u1712 = sprᥜ.ᜀ((StrokeArrowLength)A_1);
		return;
		IL_035D:
		this.ᜂ--;
		return;
		IL_036D:
		this.ᜂ--;
		return;
		IL_03BB:
		this.\u1715 = sprṍ.ᜀ(A_1);
		this.ᜂ--;
		return;
		IL_03D6:
		this.ᜈ = sprᥜ.ᜀ((LineFillType)A_1);
		return;
		IL_0409:
		this.ᜍ = sprᥜ.ᜀ((ArrowType)A_1);
	}

	// Token: 0x060014D8 RID: 5336 RVA: 0x00153184 File Offset: 0x00152184
	internal void ᜄ()
	{
		int num = 13;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜀ.ᜁ(ClipboardData.b("rŴնᙸၺ\u187c᭾", num), this.\u1716);
		this.ᜀ.ᜁ(ClipboardData.b("rŴնᙸၺ\u187c᱾\uee80\uef82\uea84\uf586", num), this.ᜅ);
		this.ᜀ.ᜁ(ClipboardData.b("rŴնᙸၺ\u187cࡾ\ue480\uea82\ue284\uef86ﶈ", num), this.ᜊ);
		this.ᜀ.ᜁ(ClipboardData.b("\u1a72᭴Ѷᱸ\u0f7aർ\u1a7e\uef80", num), this.\u1715);
	}

	// Token: 0x060014D9 RID: 5337 RVA: 0x00153244 File Offset: 0x00152244
	internal void ᜃ()
	{
		int num = 12;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0046;
			case 1:
				goto IL_00F7;
			case 2:
				goto IL_0121;
			case 3:
				if (spr\u1CC6.ᜋ(this.ᜄ))
				{
					num2 = 1;
					continue;
				}
				goto IL_0123;
			case 4:
				num2 = 3;
				continue;
			case 5:
				if (this.ᜉ == null)
				{
					num2 = 4;
					continue;
				}
				goto IL_00F7;
			}
			if (this.ᜂ <= 0)
			{
				num2 = 0;
				continue;
			}
			this.ᜀ.ᜉ(ClipboardData.b("ѱ乳յ౷ࡹ፻ᕽ\ue57f", num));
			this.ᜀ.ᜁ(this.ᜁ.ᜂ(), this.ᜄ);
			num2 = 5;
			continue;
			IL_00F7:
			this.ᜀ.ᜅ(ClipboardData.b("ᵱ乳ɵᅷ\u0e79ၻ᭽", num), this.ᜉ);
			num2 = 2;
		}
		IL_0046:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0121:
			break;
		default:
			if (false)
			{
			}
			if (true)
			{
			}
			return;
		}
		IL_0123:
		this.ᜀ.ᜁ(ClipboardData.b("ᡱ\u1b73ήᙷॹࡻݽ\uec7f\ue781", num), this.\u1713);
		this.ᜀ.ᜁ(ClipboardData.b("ᙱᕳյၷॹࡻݽ\uec7f\ue781", num), this.ᜌ);
		this.ᜀ.ᜁ(ClipboardData.b("ṱᵳᡵᵷॹࡻݽ\uec7f\ue781", num), this.ᜋ);
		this.ᜀ.ᜁ(ClipboardData.b("\u1771\u1a73ት᭷᭹౻", num), this.\u1714);
		this.ᜀ.ᜁ(ClipboardData.b("űs\u1775\u0a77\u0e79ᵻ౽\uf27f\ued81\uf383", num), this.ᜍ);
		this.ᜀ.ᜁ(ClipboardData.b("űs\u1775\u0a77\u0e79ᵻ౽\uf27f\ued81\uf383\uf185\ue187\uee89\uf88b\ue68d", num), this.ᜏ);
		this.ᜀ.ᜁ(ClipboardData.b("űs\u1775\u0a77\u0e79ᵻ౽\uf27f\ued81\uf383\uea85\ued87\ue489\ueb8b揄\uf88f", num), this.ᜐ);
		this.ᜀ.ᜁ(ClipboardData.b("\u1771\u1a73ት\u1977ࡹ\u0e7bᅽ\uf77f", num), this.ᜎ);
		this.ᜀ.ᜁ(ClipboardData.b("\u1771\u1a73ት\u1977ࡹ\u0e7bᅽ\uf77f\uf581\ued83\ue285ﲇ\ue289", num), this.ᜑ);
		this.ᜀ.ᜁ(ClipboardData.b("\u1771\u1a73ት\u1977ࡹ\u0e7bᅽ\uf77f\uee81\ue183\ue885\uef87ﺉ\ue48b", num), this.\u1712);
		this.ᜀ.ᜁ(ClipboardData.b("ᵱѳ\u1775᭷፹ࡻݽ", num), this.ᜆ);
		this.ᜀ.ᜁ(ClipboardData.b("ᅱ\u1b73\u1a75\u1777ࡹ乻", num), this.ᜇ);
		this.ᜀ.ᜁ(ClipboardData.b("ᑱᵳ\u1a75ᑷ\u0e79ջ\u0e7d\ue57f", num), this.ᜈ);
		this.ᜀ.ᜈ();
	}

	// Token: 0x060014DA RID: 5338 RVA: 0x00153514 File Offset: 0x00152514
	internal byte[] ᜂ()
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
		return this.ᜃ;
	}

	// Token: 0x060014DB RID: 5339 RVA: 0x00153558 File Offset: 0x00152558
	internal string ᜁ()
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

	// Token: 0x060014DC RID: 5340 RVA: 0x0015359C File Offset: 0x0015259C
	internal void ᜁ(string A_0)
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

	// Token: 0x060014DD RID: 5341 RVA: 0x001535E0 File Offset: 0x001525E0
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
		return this.\u1713;
	}

	// Token: 0x060014DE RID: 5342 RVA: 0x00153624 File Offset: 0x00152624
	internal void ᜀ(string A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 4;
				continue;
			case 1:
				goto IL_007F;
			case 3:
				this.ᜂ++;
				if (true)
				{
				}
				num = 1;
				continue;
			case 4:
				goto IL_0089;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0089:
				if (!spr\u1CC6.ᜋ(A_0))
				{
					goto IL_009E;
				}
				num = 3;
				break;
			default:
				if (false)
				{
				}
				if (spr\u1CC6.ᜋ(this.\u1713))
				{
					goto IL_009E;
				}
				num = 0;
				break;
			}
		}
		IL_007F:
		IL_009E:
		this.\u1713 = A_0;
	}

	// Token: 0x0400193D RID: 6461
	private readonly sprᤎ ᜀ;

	// Token: 0x0400193E RID: 6462
	private readonly spr\u21E4 ᜁ;

	// Token: 0x0400193F RID: 6463
	private int ᜂ;

	// Token: 0x04001940 RID: 6464
	private byte[] ᜃ;

	// Token: 0x04001941 RID: 6465
	private string ᜄ;

	// Token: 0x04001942 RID: 6466
	private string ᜅ;

	// Token: 0x04001943 RID: 6467
	private string ᜆ;

	// Token: 0x04001944 RID: 6468
	private string ᜇ;

	// Token: 0x04001945 RID: 6469
	private string ᜈ;

	// Token: 0x04001946 RID: 6470
	private string ᜉ;

	// Token: 0x04001947 RID: 6471
	private string ᜊ;

	// Token: 0x04001948 RID: 6472
	private string ᜋ;

	// Token: 0x04001949 RID: 6473
	private string ᜌ;

	// Token: 0x0400194A RID: 6474
	private string ᜍ;

	// Token: 0x0400194B RID: 6475
	private string ᜎ;

	// Token: 0x0400194C RID: 6476
	private string ᜏ;

	// Token: 0x0400194D RID: 6477
	private string ᜐ;

	// Token: 0x0400194E RID: 6478
	private string ᜑ;

	// Token: 0x0400194F RID: 6479
	private string \u1712;

	// Token: 0x04001950 RID: 6480
	private string \u1713;

	// Token: 0x04001951 RID: 6481
	private string \u1714;

	// Token: 0x04001952 RID: 6482
	private string \u1715;

	// Token: 0x04001953 RID: 6483
	private string \u1716;
}
