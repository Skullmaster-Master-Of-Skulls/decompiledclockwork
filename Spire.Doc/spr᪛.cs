using System;
using System.Drawing;
using Spire.CompoundFile.Doc;
using Spire.Doc.Fields.Shape;

// Token: 0x020001E1 RID: 481
internal class spr\u1A9B
{
	// Token: 0x060014F1 RID: 5361 RVA: 0x0015586C File Offset: 0x0015486C
	internal spr\u1A9B(sprᩍ A_0, sprᤎ A_1, spr\u21E4 A_2)
	{
		this.ᜀ = A_1;
		this.ᜁ = A_0;
		this.ᜂ = A_2;
	}

	// Token: 0x060014F2 RID: 5362 RVA: 0x00155894 File Offset: 0x00154894
	internal void ᜀ(int A_0, object A_1)
	{
		int num = 13;
		for (;;)
		{
			this.ᜃ++;
			int num2 = 8;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if ((bool)A_1)
					{
						num2 = 11;
						continue;
					}
					this.ᜃ--;
					num2 = 9;
					continue;
				case 1:
					goto IL_0351;
				case 2:
					num2 = 3;
					continue;
				case 3:
					if (A_0 != 4122)
					{
						num2 = 7;
						continue;
					}
					return;
				case 4:
					if ((FillType)A_1 == FillType.ShadeCenter)
					{
						num2 = 12;
						continue;
					}
					num2 = 10;
					continue;
				case 5:
					if (true)
					{
					}
					if (A_0 != 4111)
					{
						num2 = 2;
						continue;
					}
					goto IL_038D;
				case 6:
					goto IL_045C;
				case 7:
					return;
				case 8:
					switch (A_0)
					{
					case 384:
						this.ᜈ = sprᥜ.ᜀ((FillType)A_1);
						num2 = 4;
						continue;
					case 385:
						goto IL_02A5;
					case 386:
						goto IL_0302;
					case 387:
						goto IL_0484;
					case 388:
						goto IL_01BF;
					case 389:
					case 390:
					case 392:
					case 393:
					case 394:
					case 406:
					case 413:
					case 416:
					case 417:
					case 418:
					case 419:
					case 420:
					case 421:
					case 423:
					case 424:
					case 425:
					case 426:
					case 427:
					case 428:
					case 429:
					case 430:
					case 431:
					case 432:
					case 433:
					case 434:
					case 435:
					case 436:
					case 437:
					case 438:
					case 439:
					case 440:
						return;
					case 391:
						goto IL_03AC;
					case 395:
						goto IL_04D2;
					case 396:
						goto IL_039A;
					case 397:
						goto IL_02E8;
					case 398:
						goto IL_01B2;
					case 399:
						goto IL_0380;
					case 400:
						goto IL_04C5;
					case 401:
						goto IL_03B9;
					case 402:
						goto IL_0207;
					case 403:
						goto IL_0196;
					case 404:
						goto IL_03EC;
					case 405:
						goto IL_0214;
					case 407:
						goto IL_04DF;
					case 408:
						goto IL_025B;
					case 409:
						goto IL_02F5;
					case 410:
						goto IL_0189;
					case 411:
						goto IL_04F1;
					case 412:
						num2 = 15;
						continue;
					case 414:
						goto IL_0296;
					case 415:
						goto IL_01A3;
					case 422:
						goto IL_0371;
					case 441:
						num2 = 14;
						continue;
					case 442:
						num2 = 0;
						continue;
					case 443:
						goto IL_02C5;
					case 444:
						goto IL_0356;
					case 445:
						goto IL_01CC;
					case 446:
						goto IL_01EC;
					case 447:
						goto IL_04B8;
					default:
						num2 = 13;
						continue;
					}
					break;
				case 9:
					goto IL_052C;
				case 10:
					if ((FillType)A_1 == FillType.ShadeUnscale)
					{
						num2 = 16;
						continue;
					}
					return;
				case 11:
					goto IL_047F;
				case 12:
					goto IL_0439;
				case 13:
					num2 = 5;
					continue;
				case 14:
					if ((bool)A_1)
					{
						num2 = 6;
						continue;
					}
					goto IL_04A9;
				case 15:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02E8;
					default:
						if (false)
						{
						}
						if ((int)A_1 == 1073741835)
						{
							num2 = 1;
							continue;
						}
						goto IL_052E;
					}
					break;
				case 16:
					goto IL_0249;
				}
				break;
			}
		}
		IL_0189:
		this.\u171C = sprṍ.ᜁ(A_1);
		return;
		IL_0196:
		this.\u1716 = sprṍ.ᜁ(A_1);
		return;
		IL_01A3:
		this.ᜃ--;
		return;
		IL_01B2:
		this.ᜑ = sprṍ.ᜁ(A_1);
		return;
		IL_01BF:
		this.ᜌ = sprṍ.ᜁ(A_1);
		return;
		IL_01CC:
		this.ᜣ = sprṍ.ᜀ((bool)A_1);
		this.ᜃ--;
		return;
		IL_01EC:
		this.ᜤ = sprṍ.ᜀ(A_1);
		this.ᜃ--;
		return;
		IL_0207:
		this.\u1715 = sprṍ.ᜁ(A_1);
		return;
		IL_0214:
		this.\u1718 = sprᥜ.ᜀ((FillDimensionType)A_1);
		return;
		IL_0249:
		this.ᜇ = true;
		return;
		IL_025B:
		this.\u171A = sprṍ.ᜁ(A_1);
		return;
		IL_0296:
		this.ᜃ--;
		return;
		IL_02A5:
		this.ᜉ = spr\u23B0.ᜁ((Color)A_1);
		this.ᜃ--;
		return;
		IL_02C5:
		this.ᜡ = sprṍ.ᜀ(A_1);
		this.ᜃ--;
		return;
		IL_02E8:
		this.ᜐ = sprṍ.ᜁ(A_1);
		return;
		IL_02F5:
		this.\u171B = sprṍ.ᜁ(A_1);
		return;
		IL_0302:
		this.ᜊ = sprṍ.ᜁ(A_1);
		return;
		IL_0351:
		this.\u171E = ClipboardData.b("ὲᱴ\u1976ᱸ\u1a7a\u0f7c彾\uf280\uea82\ue284\uea86\ue888", num);
		return;
		IL_0356:
		this.ᜢ = sprṍ.ᜀ(A_1);
		this.ᜃ--;
		return;
		IL_0371:
		this.ᜃ--;
		return;
		IL_0380:
		this.\u1712 = sprṍ.ᜁ(A_1);
		return;
		IL_038D:
		this.ᜄ = (byte[])A_1;
		return;
		IL_039A:
		this.ᜏ = sprṍ.ᜁ((int)A_1);
		return;
		IL_03AC:
		this.ᜍ = (string)A_1;
		return;
		IL_03B9:
		this.\u1714 = sprṍ.ᜁ(A_1);
		return;
		IL_03EC:
		this.\u1717 = sprṍ.ᜁ(A_1);
		return;
		IL_0439:
		this.ᜆ = true;
		return;
		IL_045C:
		this.ᜟ = sprṍ.ᜀ(A_1);
		return;
		IL_047F:
		this.ᜠ = sprṍ.ᜀ(A_1);
		return;
		IL_0484:
		this.ᜋ = spr\u23B0.ᜁ((Color)A_1);
		return;
		IL_04A9:
		this.ᜃ--;
		return;
		IL_04B8:
		this.ᜥ = sprṍ.ᜀ(A_1);
		return;
		IL_04C5:
		this.\u1713 = sprṍ.ᜁ(A_1);
		return;
		IL_04D2:
		this.ᜎ = sprṍ.ᜁ(A_1);
		return;
		IL_04DF:
		this.\u1719 = sprṍ.ᜀ((spr\u2143[])A_1);
		return;
		IL_04F1:
		this.\u171D = sprṍ.ᜁ(A_1);
		return;
		IL_052C:
		return;
		IL_052E:
		this.\u171E = ClipboardData.b("ᵲ\u1a74\u1976ᱸ", num);
	}

	// Token: 0x060014F3 RID: 5363 RVA: 0x00155DE4 File Offset: 0x00154DE4
	internal void ᜃ()
	{
		int num = 15;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_0077;
			case 2:
				this.ᜀ.ᜁ(ClipboardData.b("፴Ṷᕸ\u177a\u187c᭾", num), this.ᜡ);
				num2 = 1;
				continue;
			}
			if (true)
			{
			}
			if (this.ᜁ.\u1774() == ShapeType.Line)
			{
				break;
			}
			num2 = 2;
		}
		IL_0077:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0077;
		default:
			if (false)
			{
			}
			this.ᜀ.ᜁ(ClipboardData.b("፴Ṷᕸ\u177aṼၾ\ued80\uec82\uf784", num), this.ᜉ);
			return;
		}
	}

	// Token: 0x060014F4 RID: 5364 RVA: 0x00155EA8 File Offset: 0x00154EA8
	internal void ᜂ()
	{
		int num = 12;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_0076;
			case 2:
				return;
			case 3:
				goto IL_00DE;
			case 4:
				this.ᜀ.ᜅ(ClipboardData.b("ᵱ乳ɵᅷ\u0e79ၻ᭽", num), this.ᜍ);
				num2 = 16;
				continue;
			case 5:
				if (!this.ᜆ)
				{
					num2 = 11;
					continue;
				}
				goto IL_0076;
			case 6:
				this.ᜀ.ᜁ(ClipboardData.b("ᵱ乳ၵᅷᙹၻ", num), new object[]
				{
					ClipboardData.b("ѱ乳፵w\u0e79", num),
					ClipboardData.b("ѱᵳ፵\u0f77", num),
					ClipboardData.b("ٱ൳ٵᵷ", num),
					this.ᜆ ? ClipboardData.b("ᕱٳ\u1775ᱷ፹\u197bၽ\uf47f솁\ue183\ue885ﲇ\uef89ﺋ", num) : ClipboardData.b("ᕱٳ\u1775ᱷ፹\u197bၽ\uf47f힁\uea83\uf585\ueb87\ueb89\ue08b\ueb8d\uf48f", num)
				});
				num2 = 15;
				continue;
			case 7:
				if (this.ᜇ)
				{
					num2 = 1;
					continue;
				}
				goto IL_0478;
			case 8:
				goto IL_02B5;
			case 9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0468;
				default:
					if (false)
					{
					}
					num2 = 13;
					continue;
				}
				break;
			case 10:
				if (this.ᜅ != null)
				{
					num2 = 4;
					continue;
				}
				goto IL_0310;
			case 11:
				num2 = 7;
				continue;
			case 12:
				num2 = 2;
				continue;
			case 13:
				if (this.ᜑ != null)
				{
					num2 = 8;
					continue;
				}
				goto IL_00DE;
			case 14:
				if (this.ᜐ == null)
				{
					goto IL_0468;
				}
				goto IL_02B5;
			case 15:
				goto IL_0255;
			case 16:
				goto IL_0310;
			}
			if (this.ᜃ <= 0)
			{
				num2 = 12;
				continue;
			}
			this.ᜀ.ᜉ(ClipboardData.b("ѱ乳ၵᅷᙹၻ", num));
			this.ᜀ.ᜁ(this.ᜂ.ᜂ(), this.ᜅ);
			num2 = 10;
			continue;
			IL_0076:
			num2 = 6;
			continue;
			IL_00DE:
			this.ᜀ.ᜁ(ClipboardData.b("άᅳɵၷᕹ\u187b", num), this.\u171E);
			this.ᜀ.ᜁ(ClipboardData.b("ᑱ\u1b73ᕵ൷ॹ", num), this.ᜏ);
			this.ᜀ.ᜁ(ClipboardData.b("ٱ൳ٵᵷ", num), this.ᜈ);
			this.ᜀ.ᜁ(ClipboardData.b("ᵱ乳ትᵷ\u0e79\u197bᵽ\uf47f\uef81\ueb83\uf385ﮇ\uef89\uef8b\ue28d憐\uf191ﾓ", num), this.ᜥ);
			num2 = 5;
			continue;
			IL_02B5:
			if (true)
			{
			}
			this.ᜀ.ᜂ(ClipboardData.b("ᑱ\u1b73ᕵ൷ॹ౻ᅽ\uf37f\ueb81\uf083\uef85\ue787\ue489", num), this.ᜐ, this.ᜑ);
			this.ᜀ.ᜅ(ClipboardData.b("ᑱ\u1b73ᕵ൷ॹ\u0f7b\u177d奔\ue781", num), "");
			num2 = 3;
			continue;
			IL_0310:
			this.ᜀ.ᜁ(ClipboardData.b("ᵱѳ\u1775᭷፹ࡻݽ", num), this.ᜊ);
			this.ᜀ.ᜁ(ClipboardData.b("ᅱ\u1b73\u1a75\u1777ࡹ乻", num), this.ᜋ);
			this.ᜀ.ᜁ(ClipboardData.b("ᵱ乳\u1975ࡷ᭹ύ\u177d\uf47fﮁ뚃", num), this.ᜌ);
			this.ᜀ.ᜁ(ClipboardData.b("፱ݳٵᵷ\u1979ࡻ", num), this.\u1718);
			this.ᜀ.ᜂ(ClipboardData.b("ᵱٳήί፹ቻ", num), this.\u171A, this.\u171B);
			this.ᜀ.ᜂ(ClipboardData.b("ɱ\u1b73յᅷ\u0e79ᕻᅽ\uee7f", num), this.\u171C, this.\u171D);
			this.ᜀ.ᜁ(ClipboardData.b("qᅳᕵ\u1777ᙹ፻౽", num), this.ᜟ);
			this.ᜀ.ᜁ(ClipboardData.b("q\u1b73ɵ\u1977\u0e79\u197b", num), this.ᜠ);
			this.ᜀ.ᜁ(ClipboardData.b("፱\u1a73ᅵᑷό", num), this.ᜎ);
			this.ᜀ.ᜁ(ClipboardData.b("ᅱ\u1b73\u1a75\u1777ࡹ\u0f7b", num), this.\u1719);
			num2 = 14;
			continue;
			IL_0468:
			num2 = 9;
		}
		IL_0255:
		IL_0478:
		this.ᜀ.ᜈ();
	}

	// Token: 0x060014F5 RID: 5365 RVA: 0x00156344 File Offset: 0x00155344
	internal byte[] ᜁ()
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

	// Token: 0x060014F6 RID: 5366 RVA: 0x00156388 File Offset: 0x00155388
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
		return this.ᜅ;
	}

	// Token: 0x060014F7 RID: 5367 RVA: 0x001563CC File Offset: 0x001553CC
	internal void ᜀ(string A_0)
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

	// Token: 0x04001968 RID: 6504
	private readonly sprᤎ ᜀ;

	// Token: 0x04001969 RID: 6505
	private readonly sprᩍ ᜁ;

	// Token: 0x0400196A RID: 6506
	private readonly spr\u21E4 ᜂ;

	// Token: 0x0400196B RID: 6507
	private int ᜃ;

	// Token: 0x0400196C RID: 6508
	private byte[] ᜄ;

	// Token: 0x0400196D RID: 6509
	private string ᜅ;

	// Token: 0x0400196E RID: 6510
	private bool ᜆ;

	// Token: 0x0400196F RID: 6511
	private bool ᜇ;

	// Token: 0x04001970 RID: 6512
	private string ᜈ;

	// Token: 0x04001971 RID: 6513
	private string ᜉ;

	// Token: 0x04001972 RID: 6514
	private string ᜊ;

	// Token: 0x04001973 RID: 6515
	private string ᜋ;

	// Token: 0x04001974 RID: 6516
	private string ᜌ;

	// Token: 0x04001975 RID: 6517
	private string ᜍ;

	// Token: 0x04001976 RID: 6518
	private string ᜎ;

	// Token: 0x04001977 RID: 6519
	private string ᜏ;

	// Token: 0x04001978 RID: 6520
	private string ᜐ;

	// Token: 0x04001979 RID: 6521
	private string ᜑ;

	// Token: 0x0400197A RID: 6522
	private string \u1712;

	// Token: 0x0400197B RID: 6523
	private string \u1713;

	// Token: 0x0400197C RID: 6524
	private string \u1714;

	// Token: 0x0400197D RID: 6525
	private string \u1715;

	// Token: 0x0400197E RID: 6526
	private string \u1716;

	// Token: 0x0400197F RID: 6527
	private string \u1717;

	// Token: 0x04001980 RID: 6528
	private string \u1718;

	// Token: 0x04001981 RID: 6529
	private string \u1719;

	// Token: 0x04001982 RID: 6530
	private string \u171A;

	// Token: 0x04001983 RID: 6531
	private string \u171B;

	// Token: 0x04001984 RID: 6532
	private string \u171C;

	// Token: 0x04001985 RID: 6533
	private string \u171D;

	// Token: 0x04001986 RID: 6534
	private string \u171E;

	// Token: 0x04001987 RID: 6535
	private string ᜟ;

	// Token: 0x04001988 RID: 6536
	private string ᜠ;

	// Token: 0x04001989 RID: 6537
	private string ᜡ;

	// Token: 0x0400198A RID: 6538
	private string ᜢ;

	// Token: 0x0400198B RID: 6539
	private string ᜣ;

	// Token: 0x0400198C RID: 6540
	private string ᜤ;

	// Token: 0x0400198D RID: 6541
	private string ᜥ;
}
