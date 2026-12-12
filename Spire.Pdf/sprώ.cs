using System;
using System.Collections;
using System.Drawing;
using System.Reflection;
using Spire.Pdf.Actions;

// Token: 0x02000755 RID: 1877
[DefaultMember("Item")]
internal class sprώ : spr\u1924
{
	// Token: 0x060038AA RID: 14506 RVA: 0x002DF124 File Offset: 0x002DE124
	internal sprώ()
	{
	}

	// Token: 0x060038AB RID: 14507 RVA: 0x002DF144 File Offset: 0x002DE144
	internal sprώ(ArrayList A_0)
	{
		this.ᜇ.ᜀ(A_0);
	}

	// Token: 0x060038AC RID: 14508 RVA: 0x002DF170 File Offset: 0x002DE170
	internal sprώ(sprἂ A_0)
	{
		sprώ sprώ = A_0 as sprώ;
		if (sprώ != null)
		{
			for (int i = 0; i < sprώ.ᜌ(); i++)
			{
				this.ᜀ(sprώ.ᜀ(i));
			}
			return;
		}
		this.ᜀ(A_0);
	}

	// Token: 0x060038AD RID: 14509 RVA: 0x002DF1C8 File Offset: 0x002DE1C8
	internal sprᠡ ᜁ(int A_0)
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
		return new sprᠡ(0, A_0, this.ᜇ);
	}

	// Token: 0x060038AE RID: 14510 RVA: 0x002DF210 File Offset: 0x002DE210
	internal override bool ᜀ(sprἂ A_0)
	{
		for (;;)
		{
			sprᾖ sprᾖ = A_0 as sprᾖ;
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜀ(sprᾖ);
					num = 2;
					continue;
				case 1:
					if (sprᾖ != null)
					{
						goto IL_002E;
					}
					goto IL_0053;
				case 2:
					goto IL_0053;
				}
				break;
				IL_002E:
				num = 0;
				continue;
				IL_0053:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_002E;
				default:
					goto IL_0069;
				}
			}
		}
		IL_0069:
		if (false)
		{
		}
		return base.ᜀ(A_0);
	}

	// Token: 0x060038AF RID: 14511 RVA: 0x002DF294 File Offset: 0x002DE294
	private void ᜀ(sprᾖ A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				return;
			case 2:
				goto IL_0055;
			case 3:
			{
				PointF pointF;
				if (pointF.Y != this.ᜀ)
				{
					if (true)
					{
					}
					num = 4;
					continue;
				}
				return;
			}
			case 4:
				A_0.ᜀ(new PointF(A_0.ᜂ().X, this.ᜀ));
				goto IL_0076;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0076:
				num = 1;
				break;
			default:
				if (false)
				{
				}
				if (this.ᜀ == sprώ.ᜁ)
				{
					num = 2;
				}
				else
				{
					PointF pointF = A_0.ᜂ();
					num = 3;
				}
				break;
			}
		}
		IL_0055:
		this.ᜀ = A_0.ᜂ().Y;
	}

	// Token: 0x060038B0 RID: 14512 RVA: 0x002DF378 File Offset: 0x002DE378
	internal void ᜁ(PointF A_0)
	{
		for (;;)
		{
			IL_0034:
			int num = 0;
			int num2 = 3;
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
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_0040;
					case 2:
					{
						if (num >= this.ᜌ())
						{
							num2 = 0;
							continue;
						}
						PointF pointF = this.ᜀ(num).ᜂ();
						this.ᜀ(num).ᜀ(new PointF(pointF.X + A_0.X, pointF.Y + A_0.Y));
						num++;
						goto IL_009B;
					}
					case 3:
						goto IL_0040;
					}
					goto IL_0034;
					IL_0040:
					num2 = 2;
					continue;
				}
				IL_009B:
				if (true)
				{
				}
				num2 = 1;
			}
		}
	}

	// Token: 0x060038B1 RID: 14513 RVA: 0x002DF440 File Offset: 0x002DE440
	internal override float ᜅ()
	{
		int num = 9;
		float num4;
		for (;;)
		{
			float num2;
			int num3;
			switch (num)
			{
			case 0:
				num = 1;
				continue;
			case 1:
				if (this.ᜌ() <= 0)
				{
					num = 4;
					continue;
				}
				goto IL_0144;
			case 2:
				goto IL_0051;
			case 3:
				goto IL_0051;
			case 4:
				goto IL_012F;
			case 5:
				num2 = 0f;
				goto IL_0131;
			case 6:
				if (true)
				{
				}
				num = 5;
				continue;
			case 7:
				if (num3 >= this.ᜌ() - 1)
				{
					num = 0;
					continue;
				}
				num4 += (float)spr\u2499.\u1714(this.ᜀ(num3), this.ᜀ(num3 + 1));
				num4 += this.ᜀ(num3).ᜅ();
				num3++;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00F0;
				default:
					if (false)
					{
					}
					num = 2;
					continue;
				}
				break;
			case 8:
				num2 = this.ᜀ(this.ᜌ() - 1).ᜅ();
				goto IL_0131;
			}
			if (this.ᜌ() <= 0)
			{
				num = 6;
				continue;
			}
			num = 8;
			continue;
			IL_0051:
			num = 7;
			continue;
			IL_0131:
			num4 = num2;
			num3 = 0;
			num = 3;
		}
		IL_00F0:
		return 0f;
		IL_012F:
		goto IL_00F0;
		IL_0144:
		return num4 / (float)(2 * this.ᜌ() - 1);
	}

	// Token: 0x060038B2 RID: 14514 RVA: 0x002DF5A0 File Offset: 0x002DE5A0
	internal new sprἂ ᜀ(int A_0)
	{
		int num = 6;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0 >= this.ᜇ.ᜀ(0).Count)
				{
					num2 = 5;
					continue;
				}
				goto IL_00AF;
			case 1:
				if (A_0 >= 0)
				{
					num2 = 4;
					continue;
				}
				goto IL_004F;
			case 3:
				if (true)
				{
				}
				num2 = 1;
				continue;
			case 4:
				num2 = 0;
				continue;
			case 5:
				goto IL_0091;
			}
			if (this.\u1712() != 1)
			{
				goto IL_00E3;
			}
			num2 = 3;
		}
		IL_004F:
		throw new InvalidOperationException(PdfNamedAction.b("ꒃ쾅\ue687\uee89\ue98b\uf68d낏\ufd91\uf293뚕좗\uf699ﶛﶝ얟쾡솣좥\udca7\ue6a9얫삭햯銱\uddb3억颷펹튻좽ꆿ껁귃ꋅ\ue6c7", num));
		IL_0091:
		goto IL_004F;
		IL_00AF:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0091;
		default:
			if (false)
			{
			}
			return (sprἂ)this.ᜇ.ᜀ(0)[A_0];
		}
		IL_00E3:
		throw new InvalidOperationException(PdfNamedAction.b("ꒃ풅\ued87\uec89\ue98bﲍ\uf58fﲑ\uf793\uf395ﲗ몙鍊\uf39d킟횡\udda3蚥\ud8a7용춫춭햯\udfb1톳\ud8b5첷骹\uf0bbힽ꺿ꟁ\ue4c3꿅ꛇ막룋꿍뻏뇑뇓\uf8d5", num));
	}

	// Token: 0x060038B3 RID: 14515 RVA: 0x002DF6A4 File Offset: 0x002DE6A4
	internal override float ᜉ()
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			float num = 0f;
			IEnumerator enumerator = this.GetEnumerator();
			try
			{
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (!enumerator.MoveNext())
						{
							num2 = 4;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						num += sprᠡ.ᜇ().ᜉ();
						num2 = 1;
						continue;
					}
					case 2:
						goto IL_00BD;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00B2;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 4:
						goto IL_00B2;
					}
					IL_0098:
					num2 = 0;
					continue;
					goto IL_0098;
					IL_00B2:
					num2 = 2;
				}
				IL_00BD:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0101;
						case 1:
							disposable.Dispose();
							num2 = 0;
							continue;
						case 2:
							if (disposable != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_0103;
						}
						break;
					}
				}
				IL_0101:
				IL_0103:;
			}
			return num;
		}
		}
	}

	// Token: 0x060038B4 RID: 14516 RVA: 0x002DF7C8 File Offset: 0x002DE7C8
	internal new int \u1712()
	{
		int num = 4;
		if (base.\u1712() <= 1)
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
				return base.\u1712();
			}
		}
		throw new ArgumentException(PdfNamedAction.b("ꊁ풃\uea85\ue987\ue989\ue98b\ue38d\uf58fﲑ\ue093\uda95\uf197\uf499鍊뺝쎟춡쪣튥즧쎩슫\uddad邯\udfb1\udbb3쒵\uddb7骹좻횽ꆿ곁\ue4c3꧅ꛇ꿉\ueccbꋍ맏병뇓\uf8d5", num));
	}

	// Token: 0x060038B5 RID: 14517 RVA: 0x002DF834 File Offset: 0x002DE834
	internal override PointF ᜂ()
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
		return this.ᜀ(0).ᜂ();
	}

	// Token: 0x060038B6 RID: 14518 RVA: 0x002DF87C File Offset: 0x002DE87C
	internal override void ᜀ(PointF A_0)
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
		base.ᜀ(A_0);
	}

	// Token: 0x060038B7 RID: 14519 RVA: 0x002DF8C0 File Offset: 0x002DE8C0
	internal int ᜌ()
	{
		int num = 0;
		int num2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007A;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 1:
				return num2;
			case 2:
				return num2;
			case 3:
				num2 = this.ᜇ.ᜀ(0).Count;
				goto IL_007A;
			}
			if (this.ᜇ.ᜋ() == 1)
			{
				num = 3;
				continue;
			}
			num2 = 0;
			num = 1;
			continue;
			IL_007A:
			num = 2;
		}
		return num2;
	}

	// Token: 0x060038B8 RID: 14520 RVA: 0x002DF95C File Offset: 0x002DE95C
	// Note: this type is marked as 'beforefieldinit'.
	static sprώ()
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
		sprώ.ᜁ = -1f;
	}

	// Token: 0x04002A78 RID: 10872
	private new float ᜀ = sprώ.ᜁ;

	// Token: 0x04002A79 RID: 10873
	private new static readonly float ᜁ;
}
