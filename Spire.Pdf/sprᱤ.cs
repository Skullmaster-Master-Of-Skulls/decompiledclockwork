using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x020008E5 RID: 2277
internal class sprᱤ : spr\u1FA9
{
	// Token: 0x06004625 RID: 17957 RVA: 0x0038075C File Offset: 0x0037F75C
	internal sprᱤ(spr\u2002 A_0, SizeF A_1, bool A_2)
		: base(A_0, A_2)
	{
		this.ᜁ = A_0;
		this.ᜀ = A_1;
		this.ᜊ();
	}

	// Token: 0x06004626 RID: 17958 RVA: 0x00380788 File Offset: 0x0037F788
	internal spr\u24A6 ᜍ()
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
		float num = this.ᜀ.Width / this.ᜁ.ᜍ().Width;
		float num2 = this.ᜀ.Height / this.ᜁ.ᜍ().Height;
		this.ᜃ.ᜀ(new spr\u25FD(num, 0f, 0f, num2, 0f, 0f));
		this.ᜃ.ᜀ().ᜀ(-this.ᜁ.ᜍ().X, -this.ᜁ.ᜍ().Y, MatrixOrder.Prepend);
		return this.ᜃ;
	}

	// Token: 0x06004627 RID: 17959 RVA: 0x00380874 File Offset: 0x0037F874
	internal spr\u24A6 ᜌ()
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
		this.ᜃ.ᜀ(null);
		return this.ᜃ;
	}

	// Token: 0x06004628 RID: 17960 RVA: 0x003808C4 File Offset: 0x0037F8C4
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
		this.ᜊ();
	}

	// Token: 0x06004629 RID: 17961 RVA: 0x00380908 File Offset: 0x0037F908
	private void ᜊ()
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
		this.ᜃ = new spr\u24A6();
		this.ᜃ.ᜀ(spr\u1B70.ᜀ(this.ᜁ.ᜍ()));
	}

	// Token: 0x0600462A RID: 17962 RVA: 0x0038096C File Offset: 0x0037F96C
	internal override void ᜀ(PointF A_0, string A_1, SizeF[] A_2, GdiGraphicsMode A_3, float A_4, float A_5)
	{
		switch (0)
		{
		default:
		{
			spr\u2409 spr_u;
			SizeF sizeF2;
			for (;;)
			{
				spr_u = base.ᜏ().ᜁ();
				bool flag = (spr_u.\u1715() & GdiTextAlign.UpdateCP) != GdiTextAlign.NoUpdateCP;
				A_1 = this.ᜁ(A_1);
				int num = 3;
				for (;;)
				{
					SizeF sizeF;
					switch (num)
					{
					case 0:
						goto IL_00B4;
					case 1:
						goto IL_00F8;
					case 2:
						if (flag)
						{
							num = 4;
							continue;
						}
						goto IL_010F;
					case 3:
						if (A_2 == null)
						{
							num = 1;
							continue;
						}
						goto IL_00B6;
					case 4:
						A_0 = base.ᜏ().ᜂ();
						base.ᜏ().ᜂ(spr\u1CC6.ᜀ(A_0, sizeF));
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00F8;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					case 5:
						goto IL_00B6;
					}
					break;
					IL_00B6:
					sizeF = this.ᜀ(A_2);
					sizeF2 = this.ᜀ(sizeF);
					if (true)
					{
					}
					num = 2;
					continue;
					IL_00F8:
					A_2 = this.ᜀ(A_1);
					num = 5;
				}
			}
			IL_00B4:
			IL_010F:
			spr\u25FD spr_u25FD = spr_u.ᜀ(A_0, sizeF2, A_3, A_4, A_5);
			this.ᜀ(sizeF2, spr_u25FD);
			this.ᜀ(A_1, A_2, spr_u25FD, A_3, A_4, A_5);
			return;
		}
		}
	}

	// Token: 0x0600462B RID: 17963 RVA: 0x00380AB4 File Offset: 0x0037FAB4
	private string ᜁ(string A_0)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			StringBuilder stringBuilder = new StringBuilder();
			IEnumerator enumerator = new spr\u2333(A_0).ᜂ();
			try
			{
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 1;
						continue;
					case 1:
						goto IL_00DE;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num2 = 0;
							continue;
						}
						int num3 = (int)enumerator.Current;
						num2 = 3;
						continue;
					}
					case 3:
					{
						int num3;
						stringBuilder.Append(this.ᜀ(num3) ? PdfNamedAction.b("ꦈ", num) : sprᝅ.ᜂ(num3));
						num2 = 5;
						continue;
					}
					}
					IL_00B3:
					num2 = 2;
					continue;
					goto IL_00B3;
				}
				IL_00DE:;
			}
			finally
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
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								if (disposable != null)
								{
									num2 = 1;
									continue;
								}
								goto IL_0140;
							case 1:
								disposable.Dispose();
								num2 = 2;
								continue;
							case 2:
								goto IL_013E;
							}
							break;
						}
					}
					IL_013E:
					break;
				}
				IL_0140:;
			}
			return stringBuilder.ToString();
		}
		}
	}

	// Token: 0x0600462C RID: 17964 RVA: 0x00380C18 File Offset: 0x0037FC18
	private bool ᜀ(int A_0)
	{
		int num = 5;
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
					if (A_0 > 31)
					{
						goto IL_009A;
					}
					return true;
				case 1:
					goto IL_0070;
				case 2:
					num = 0;
					continue;
				case 3:
					if (A_0 >= 128)
					{
						num = 4;
						continue;
					}
					return false;
				case 4:
					goto IL_0088;
				}
				if (true)
				{
				}
				if (A_0 >= 0)
				{
					num = 2;
					continue;
				}
				IL_0070:
				num = 3;
				continue;
			}
			IL_009A:
			num = 1;
		}
		IL_0088:
		return A_0 <= 159;
	}

	// Token: 0x0600462D RID: 17965 RVA: 0x00380CD0 File Offset: 0x0037FCD0
	private SizeF[] ᜀ(string A_0)
	{
		switch (0)
		{
		default:
		{
			ArrayList arrayList = new ArrayList();
			IEnumerator enumerator = new spr\u2333(A_0).ᜂ();
			try
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 3;
						continue;
					case 3:
						goto IL_00C0;
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							num = 0;
							continue;
						}
						int num2 = (int)enumerator.Current;
						arrayList.Add(new SizeF(base.ᜏ().ᜁ().ᜀ(sprᝅ.ᜂ(num2))
							.Width, 0f));
						num = 2;
						continue;
					}
					}
					IL_0095:
					num = 4;
					continue;
					goto IL_0095;
				}
				IL_00C0:;
			}
			finally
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
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								disposable.Dispose();
								num = 1;
								continue;
							case 1:
								goto IL_012B;
							case 2:
								if (disposable != null)
								{
									num = 0;
									continue;
								}
								goto IL_012D;
							}
							break;
						}
					}
					IL_012B:
					break;
				}
				IL_012D:;
			}
			return (SizeF[])arrayList.ToArray(typeof(SizeF));
		}
		}
	}

	// Token: 0x0600462E RID: 17966 RVA: 0x00380E3C File Offset: 0x0037FE3C
	private SizeF ᜀ(SizeF[] A_0)
	{
		SizeF sizeF;
		for (;;)
		{
			IL_0000:
			for (;;)
			{
				sizeF = new SizeF(0f, 0f);
				int num = 0;
				int num2 = 3;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					}
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_005B;
					case 1:
						return sizeF;
					case 2:
						if (num >= A_0.Length)
						{
							num2 = 1;
							continue;
						}
						if (true)
						{
						}
						sizeF += A_0[num];
						num++;
						num2 = 0;
						continue;
					case 3:
						goto IL_005B;
					}
					break;
					IL_005B:
					num2 = 2;
				}
			}
		}
		return sizeF;
	}

	// Token: 0x0600462F RID: 17967 RVA: 0x00380EEC File Offset: 0x0037FEEC
	private SizeF ᜀ(SizeF A_0)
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
		return new SizeF(A_0.Width, A_0.Height + base.ᜏ().ᜁ().\u171D()
			.ᜇ());
	}

	// Token: 0x06004630 RID: 17968 RVA: 0x00380F50 File Offset: 0x0037FF50
	private void ᜀ(string A_0, SizeF[] A_1, spr\u25FD A_2, GdiGraphicsMode A_3, float A_4, float A_5)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			spr\u2409 spr_u = base.ᜏ().ᜁ();
			spr\u24A6 spr_u24A = new spr\u24A6();
			spr_u24A.ᜀ(A_2);
			PointF pointF = default(PointF);
			int num = 0;
			IEnumerator enumerator = new spr\u2333(A_0).ᜂ();
			try
			{
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 2:
						num2 = 3;
						continue;
					case 3:
						goto IL_012D;
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							num2 = 2;
							continue;
						}
						int num3 = (int)enumerator.Current;
						spr\u23EB spr_u23EB = new spr\u23EB(spr_u.\u171D(), spr_u.\u1717(), spr\u2262.ទ, default(PointF), sprᝅ.ᜂ(num3), 0f);
						spr_u23EB.ᜀ(spr_u.ᜀ(pointF, A_3, A_4, A_5));
						spr_u24A.ᜁ(spr_u23EB);
						pointF = spr\u1CC6.ᜀ(pointF, A_1[num++]);
						num2 = 1;
						continue;
					}
					}
					IL_00FB:
					num2 = 4;
					continue;
					goto IL_00FB;
				}
				IL_012D:;
			}
			finally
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
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								if (disposable != null)
								{
									num2 = 1;
									continue;
								}
								goto IL_0193;
							case 1:
								disposable.Dispose();
								num2 = 2;
								continue;
							case 2:
								goto IL_0191;
							}
							break;
						}
					}
					IL_0191:
					break;
				}
				IL_0193:;
			}
			this.ᜀ(spr_u24A);
			return;
		}
		}
	}

	// Token: 0x06004631 RID: 17969 RVA: 0x00381108 File Offset: 0x00380108
	private void ᜀ(SizeF A_0, spr\u25FD A_1)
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
			if (base.ᜏ().ᜁ().ᜟ()
				.ᜁ() != 0)
			{
				spr\u1B70 spr_u1B = this.ᜀ(default(PointF), A_0);
				spr_u1B.ᜀ(new spr\u253E(base.ᜏ().ᜁ().ᜟ()));
				spr_u1B.ᜀ(A_1.ᜎ());
				this.ᜀ(spr_u1B);
				return;
			}
			break;
		}
	}

	// Token: 0x06004632 RID: 17970 RVA: 0x0038119C File Offset: 0x0038019C
	private spr\u1B70 ᜀ(PointF A_0, SizeF A_1)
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
		return spr\u1B70.ᜀ(new RectangleF(new PointF(A_0.X, A_0.Y - base.ᜏ().ᜁ().\u171D()
			.ᜃ()), A_1));
	}

	// Token: 0x06004633 RID: 17971 RVA: 0x0038120C File Offset: 0x0038020C
	internal override void ᜀ(PointF A_0, spr\u2262 A_1)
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
		spr\u1B70 spr_u1B = spr\u1B70.ᜀ(A_0, A_0);
		spr_u1B.ᜀ(new spr\u23F1(A_1));
		this.ᜀ(spr_u1B, false, false);
	}

	// Token: 0x06004634 RID: 17972 RVA: 0x00381264 File Offset: 0x00380264
	internal override void ᜀ(PointF A_0)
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
			if (!this.ᜂ)
			{
				spr\u1B70 spr_u1B = spr\u1B70.ᜀ(base.ᜏ().ᜂ(), A_0);
				this.ᜀ(spr_u1B, true, false);
				return;
			}
			break;
		}
		this.ᜉ();
		PointF[] array = new PointF[]
		{
			base.ᜏ().ᜂ(),
			A_0
		};
		this.ᜄ.ᜂ(array);
	}

	// Token: 0x06004635 RID: 17973 RVA: 0x00381304 File Offset: 0x00380304
	internal override void ᜂ(RectangleF A_0)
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
		spr\u1B70 spr_u1B = spr\u1B70.ᜀ(A_0);
		this.ᜀ(spr_u1B, true, true);
	}

	// Token: 0x06004636 RID: 17974 RVA: 0x00381350 File Offset: 0x00380350
	internal override void ᜁ(RectangleF A_0)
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
		spr\u1B70 spr_u1B = spr\u1B70.ᜀ(A_0);
		this.ᜀ(spr_u1B, false, true);
	}

	// Token: 0x06004637 RID: 17975 RVA: 0x0038139C File Offset: 0x0038039C
	internal override void ᜀ(RectangleF A_0)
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
		spr\u1B70 spr_u1B = spr\u1B70.ᜀ(A_0);
		this.ᜀ(spr_u1B, false, true, true);
	}

	// Token: 0x06004638 RID: 17976 RVA: 0x003813E8 File Offset: 0x003803E8
	internal override void ᜀ(spr\u25F4 A_0, spr\u23F1 A_1, sprᤕ A_2)
	{
		spr\u1B70 spr_u1B;
		for (;;)
		{
			IL_0000:
			for (;;)
			{
				spr_u1B = new spr\u1B70();
				int num = 0;
				int num2 = 1;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					}
					if (true)
					{
					}
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_0058;
					case 1:
						goto IL_0058;
					case 2:
						if (num >= A_0.ᜁ().Count)
						{
							num2 = 3;
							continue;
						}
						spr_u1B.ᜁ(spr\u1926.ᜀ((RectangleF)A_0.ᜁ()[num]));
						num++;
						num2 = 0;
						continue;
					case 3:
						goto IL_0076;
					}
					break;
					IL_0058:
					num2 = 2;
				}
			}
		}
		IL_0076:
		this.ᜀ(spr_u1B, A_1, A_2);
	}

	// Token: 0x06004639 RID: 17977 RVA: 0x003814A4 File Offset: 0x003804A4
	internal override void ᜂ(PointF[] A_0)
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0069;
			case 1:
				num = 3;
				continue;
			case 2:
				goto IL_009E;
			case 3:
				if (this.ᜂ)
				{
					num = 2;
					continue;
				}
				goto IL_0050;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0050;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			}
			if (A_0.Length > 0)
			{
				num = 1;
				continue;
			}
			return;
			IL_0050:
			spr\u1B70 spr_u1B = spr\u21B4.ᜀ(A_0, false);
			this.ᜀ(spr_u1B, true, false);
			num = 0;
		}
		IL_0069:
		if (true)
		{
		}
		return;
		IL_009E:
		this.ᜉ();
		this.ᜄ.ᜂ(A_0);
	}

	// Token: 0x0600463A RID: 17978 RVA: 0x0038155C File Offset: 0x0038055C
	internal override void ᜀ(PointF[] A_0)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (true)
				{
				}
				if (this.ᜂ)
				{
					num = 1;
					continue;
				}
				goto IL_0050;
			case 1:
				goto IL_009D;
			case 2:
				goto IL_0068;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0050;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 4:
				num = 0;
				continue;
			}
			if (A_0.Length > 0)
			{
				num = 4;
				continue;
			}
			break;
			IL_0050:
			spr\u1B70 spr_u1B = spr\u21B4.ᜀ(A_0);
			this.ᜀ(spr_u1B, true, false);
			num = 2;
		}
		IL_0068:
		return;
		IL_009D:
		this.ᜉ();
		this.ᜄ.ᜁ(A_0);
	}

	// Token: 0x0600463B RID: 17979 RVA: 0x00381614 File Offset: 0x00380614
	internal override void ᜀ(PointF[][] A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_000E:
				int num = 6;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						goto IL_00F5;
					case 2:
						num = 5;
						continue;
					case 3:
					{
						int num2;
						if (num2 >= A_0.Length)
						{
							num = 0;
							continue;
						}
						PointF[] array = A_0[num2];
						this.ᜉ();
						this.ᜄ.ᜂ(array);
						this.ᜀ(false);
						num2++;
						num = 8;
						continue;
					}
					case 4:
					{
						int num2 = 0;
						num = 7;
						continue;
					}
					case 5:
					{
						if (this.ᜂ)
						{
							num = 4;
							continue;
						}
						spr\u1B70 spr_u1B = spr\u21B4.ᜀ(A_0, false);
						this.ᜀ(spr_u1B, true, false);
						num = 1;
						continue;
					}
					case 6:
						if (true)
						{
						}
						break;
					case 7:
						goto IL_0109;
					case 8:
						goto IL_0109;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_000E;
					default:
						if (false)
						{
						}
						if (A_0.Length >= 0)
						{
							num = 2;
							continue;
						}
						return;
					}
					IL_0109:
					num = 3;
				}
			}
			IL_00F5:
			return;
		}
	}

	// Token: 0x0600463C RID: 17980 RVA: 0x00381750 File Offset: 0x00380750
	internal override void ᜁ(PointF[] A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_00A5;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0050;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 2:
				if (this.ᜂ)
				{
					num = 0;
					continue;
				}
				goto IL_0050;
			case 3:
				if (true)
				{
				}
				num = 2;
				continue;
			case 4:
				goto IL_0069;
			}
			if (A_0.Length > 0)
			{
				num = 3;
				continue;
			}
			break;
			IL_0050:
			spr\u1B70 spr_u1B = spr\u21B4.ᜀ(A_0, true);
			this.ᜀ(spr_u1B, true, true);
			num = 4;
		}
		IL_0069:
		return;
		IL_00A5:
		this.ᜉ();
		this.ᜄ.ᜂ(A_0);
		this.ᜀ(true);
	}

	// Token: 0x0600463D RID: 17981 RVA: 0x00381810 File Offset: 0x00380810
	internal override void ᜁ(PointF[][] A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_000E:
				int num = 8;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						int num2;
						if (num2 >= A_0.Length)
						{
							num = 6;
							continue;
						}
						PointF[] array = A_0[num2];
						this.ᜉ();
						this.ᜄ.ᜂ(array);
						this.ᜀ(true);
						num2++;
						num = 1;
						continue;
					}
					case 1:
						goto IL_0101;
					case 2:
						goto IL_00ED;
					case 3:
					{
						if (this.ᜂ)
						{
							num = 5;
							continue;
						}
						spr\u1B70 spr_u1B = spr\u21B4.ᜀ(A_0, true);
						this.ᜀ(spr_u1B, true, true);
						num = 2;
						continue;
					}
					case 4:
						num = 3;
						continue;
					case 5:
					{
						int num2 = 0;
						num = 7;
						continue;
					}
					case 6:
						return;
					case 7:
						goto IL_0101;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_000E;
					default:
						if (false)
						{
						}
						if (A_0.Length > 0)
						{
							num = 4;
							continue;
						}
						goto IL_0127;
					}
					IL_0101:
					num = 0;
				}
			}
			IL_00ED:
			IL_0127:
			if (true)
			{
			}
			return;
		}
	}

	// Token: 0x0600463E RID: 17982 RVA: 0x0038194C File Offset: 0x0038094C
	internal override void ᜂ(RectangleF A_0, PointF A_1, PointF A_2)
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
			if (!A_0.IsEmpty)
			{
				if (true)
				{
				}
				spr\u1B70 spr_u1B = spr\u21B4.ᜂ(A_0, A_1, A_2);
				this.ᜀ(spr_u1B, true, false);
				return;
			}
			break;
		}
	}

	// Token: 0x0600463F RID: 17983 RVA: 0x003819A8 File Offset: 0x003809A8
	internal override void ᜃ(RectangleF A_0)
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
			if (!A_0.IsEmpty)
			{
				spr\u1B70 spr_u1B = spr\u21B4.ᜀ(A_0);
				this.ᜀ(spr_u1B, true, true);
				return;
			}
			break;
		}
	}

	// Token: 0x06004640 RID: 17984 RVA: 0x00381A00 File Offset: 0x00380A00
	internal override void ᜁ(RectangleF A_0, PointF A_1, PointF A_2)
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
			if (!A_0.IsEmpty)
			{
				spr\u1B70 spr_u1B = spr\u21B4.ᜁ(A_0, A_1, A_2);
				this.ᜀ(spr_u1B, true, true);
				return;
			}
			break;
		}
		if (true)
		{
		}
	}

	// Token: 0x06004641 RID: 17985 RVA: 0x00381A5C File Offset: 0x00380A5C
	internal override void ᜀ(RectangleF A_0, PointF A_1, PointF A_2)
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
		spr\u1B70 spr_u1B = spr\u21B4.ᜀ(A_0, A_1, A_2);
		this.ᜀ(spr_u1B, true, true);
	}

	// Token: 0x06004642 RID: 17986 RVA: 0x00381AAC File Offset: 0x00380AAC
	internal override void ᜀ(RectangleF A_0, SizeF A_1)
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
		spr\u1B70 spr_u1B = spr\u21B4.ᜀ(A_0, A_1);
		this.ᜀ(spr_u1B, true, true);
	}

	// Token: 0x06004643 RID: 17987 RVA: 0x00381AF8 File Offset: 0x00380AF8
	internal override void ᜀ(RectangleF A_0, RectangleF A_1, byte[] A_2)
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
		spr\u24A6 spr_u24A = new spr\u24A6();
		PointF pointF = new PointF(A_1.Left, A_1.Top);
		SizeF sizeF = new SizeF(A_1.Width, A_1.Height);
		spr\u1DB3 spr_u1DB = new spr\u1DB3(pointF, sizeF, A_2);
		spr_u24A.ᜁ(spr_u1DB);
		spr_u24A.ᜀ(base.ᜏ().ᜁ().ᜌ()
			.ᜉ()
			.ᜎ());
		this.ᜀ(spr_u24A);
	}

	// Token: 0x06004644 RID: 17988 RVA: 0x00381B9C File Offset: 0x00380B9C
	internal override void ᜀ(RectangleF A_0, RectangleF A_1, spr\u25FD A_2, byte[] A_3)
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
		spr\u24A6 spr_u24A = new spr\u24A6();
		PointF pointF = new PointF(A_1.Left, A_1.Top);
		SizeF sizeF = new SizeF(A_1.Width, A_1.Height);
		spr\u1DB3 spr_u1DB = new spr\u1DB3(pointF, sizeF, A_3);
		spr_u24A.ᜁ(spr_u1DB);
		spr_u24A.ᜀ(base.ᜏ().ᜁ().ᜌ()
			.ᜉ()
			.ᜎ());
		spr_u24A.ᜀ().ᜀ(A_2, MatrixOrder.Prepend);
		this.ᜀ(spr_u24A);
	}

	// Token: 0x06004645 RID: 17989 RVA: 0x00381C50 File Offset: 0x00380C50
	private void ᜀ(spr\u1B70 A_0, bool A_1, bool A_2)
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
		this.ᜀ(A_0, A_1, A_2, false);
	}

	// Token: 0x06004646 RID: 17990 RVA: 0x00381C98 File Offset: 0x00380C98
	private void ᜀ(spr\u1B70 A_0, bool A_1, bool A_2, bool A_3)
	{
		sprᤕ sprᤕ2;
		spr\u23F1 spr_u23F2;
		for (;;)
		{
			spr\u2409 spr_u = base.ᜏ().ᜁ();
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0100:
				if (!A_2)
				{
					num = 1;
				}
				else
				{
					num = 8;
				}
				break;
			default:
				if (false)
				{
				}
				num = 7;
				break;
			}
			for (;;)
			{
				spr\u23F1 spr_u23F;
				sprᤕ sprᤕ;
				switch (num)
				{
				case 0:
					spr_u23F = spr_u.\u1716();
					goto IL_00F4;
				case 1:
					num = 2;
					continue;
				case 2:
					sprᤕ = null;
					goto IL_0123;
				case 3:
					if (sprᤕ2 != null)
					{
						if (true)
						{
						}
						num = 5;
						continue;
					}
					goto IL_0143;
				case 4:
					num = 3;
					continue;
				case 5:
					sprᤕ2 = new spr\u253E(spr_u.ᜟ());
					num = 6;
					continue;
				case 6:
					goto IL_00AD;
				case 7:
					if (!A_1)
					{
						num = 9;
						continue;
					}
					num = 0;
					continue;
				case 8:
					sprᤕ = spr_u.\u171B();
					goto IL_0123;
				case 9:
					num = 12;
					continue;
				case 10:
					goto IL_0100;
				case 11:
					if (A_3)
					{
						num = 4;
						continue;
					}
					goto IL_0143;
				case 12:
					spr_u23F = null;
					goto IL_00F4;
				}
				break;
				IL_00F4:
				spr_u23F2 = spr_u23F;
				num = 10;
				continue;
				IL_0123:
				sprᤕ2 = sprᤕ;
				num = 11;
			}
		}
		IL_00AD:
		IL_0143:
		this.ᜀ(A_0, spr_u23F2, sprᤕ2);
	}

	// Token: 0x06004647 RID: 17991 RVA: 0x00381DF4 File Offset: 0x00380DF4
	private void ᜀ(spr\u1B70 A_0, spr\u23F1 A_1, sprᤕ A_2)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			num = 2;
			break;
		}
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_2 == null)
				{
					num = 1;
					continue;
				}
				goto IL_0071;
			case 1:
				return;
			case 3:
				num = 0;
				continue;
			}
			if (A_1 != null)
			{
				goto IL_0071;
			}
			if (true)
			{
			}
			num = 3;
		}
		return;
		IL_0071:
		A_0.ᜀ(A_1);
		A_0.ᜀ(A_2);
		spr\u2409 spr_u = base.ᜏ().ᜁ();
		A_0.ᜀ(sprἅ.ᜀ(spr_u.ᜅ()));
		A_0.ᜀ(spr_u.ᜌ().ᜉ().ᜎ());
		this.ᜀ(A_0);
	}

	// Token: 0x06004648 RID: 17992 RVA: 0x00381EBC File Offset: 0x00380EBC
	internal override void ᜀ(GdiFillMode A_0)
	{
		int num = 1;
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				return;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					break;
				}
				this.ᜅ.ᜀ(sprἅ.ᜀ(base.ᜏ().ᜁ().ᜅ()));
				num = 0;
				continue;
			}
			if (!this.ᜂ)
			{
				break;
			}
			num = 2;
		}
	}

	// Token: 0x06004649 RID: 17993 RVA: 0x00381F50 File Offset: 0x00380F50
	private void ᜉ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				return;
			case 2:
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
					break;
				}
				this.ᜄ = new spr\u1926();
				num = 1;
				continue;
			}
			if (this.ᜄ != null)
			{
				break;
			}
			num = 2;
		}
	}

	// Token: 0x0600464A RID: 17994 RVA: 0x00381FD0 File Offset: 0x00380FD0
	internal override void ᜃ()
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
		this.ᜀ(true);
	}

	// Token: 0x0600464B RID: 17995 RVA: 0x00382014 File Offset: 0x00381014
	internal override void ᜁ()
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
		this.ᜂ = true;
		this.ᜅ = new spr\u1B70();
	}

	// Token: 0x0600464C RID: 17996 RVA: 0x00382064 File Offset: 0x00381064
	internal override void ᜅ()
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
		this.ᜀ(false);
		this.ᜈ();
		this.ᜂ = false;
	}

	// Token: 0x0600464D RID: 17997 RVA: 0x003820B4 File Offset: 0x003810B4
	internal override void ᜀ()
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
		this.ᜈ();
	}

	// Token: 0x0600464E RID: 17998 RVA: 0x003820F8 File Offset: 0x003810F8
	private void ᜈ()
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
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0091;
				case 1:
					if (true)
					{
					}
					num = 2;
					continue;
				case 2:
					if (spr\u25FD.ᜁ(this.ᜅ.ᜂ(), null))
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					this.ᜅ.ᜀ(base.ᜏ().ᜁ().ᜌ()
						.ᜉ()
						.ᜎ());
					num = 0;
					continue;
				}
				if (!this.ᜂ)
				{
					break;
				}
				num = 1;
			}
			IL_0091:
			break;
		}
		}
	}

	// Token: 0x0600464F RID: 17999 RVA: 0x003821C0 File Offset: 0x003811C0
	public override void ᜀ(bool A_0)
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
			if (this.ᜄ == null)
			{
				if (true)
				{
				}
				return;
			}
			break;
		}
		this.ᜄ.ᜀ(A_0);
		this.ᜅ.ᜁ(this.ᜄ);
		this.ᜄ = null;
	}

	// Token: 0x06004650 RID: 18000 RVA: 0x0038222C File Offset: 0x0038122C
	internal override void ᜂ()
	{
		sprᤕ sprᤕ;
		for (;;)
		{
			for (;;)
			{
				sprᤕ = base.ᜏ().ᜁ().\u171B();
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0069;
					case 1:
						if (this.ᜅ != null)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						if (true)
						{
						}
						if (sprᤕ == null)
						{
							num = 0;
							continue;
						}
						goto IL_006B;
					case 3:
						num = 2;
						continue;
					}
					break;
				}
			}
			IL_006B:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0081;
			}
		}
		return;
		IL_0069:
		return;
		IL_0081:
		if (false)
		{
		}
		this.ᜀ(true);
		this.ᜅ.ᜀ(sprᤕ);
		this.ᜇ();
	}

	// Token: 0x06004651 RID: 18001 RVA: 0x003822DC File Offset: 0x003812DC
	internal override void ᜆ()
	{
		spr\u23F1 spr_u23F;
		for (;;)
		{
			for (;;)
			{
				spr_u23F = base.ᜏ().ᜁ().\u1716();
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 2;
						continue;
					case 1:
						if (this.ᜅ != null)
						{
							num = 0;
							continue;
						}
						goto IL_004D;
					case 2:
						if (spr_u23F == null)
						{
							num = 3;
							continue;
						}
						goto IL_006B;
					case 3:
						goto IL_0069;
					}
					break;
				}
			}
			IL_006B:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0081;
			}
		}
		IL_004D:
		if (true)
		{
		}
		return;
		IL_0069:
		goto IL_004D;
		IL_0081:
		if (false)
		{
		}
		this.ᜀ(false);
		this.ᜅ.ᜀ(spr_u23F);
		this.ᜇ();
	}

	// Token: 0x06004652 RID: 18002 RVA: 0x0038238C File Offset: 0x0038138C
	internal override void ᜄ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0066:
			if (true)
			{
			}
			if (this.ᜅ == null)
			{
				return;
			}
			num = 3;
			break;
		default:
			if (false)
			{
			}
			goto IL_003C;
		}
		spr\u23F1 spr_u23F;
		sprᤕ sprᤕ;
		for (;;)
		{
			IL_001E:
			switch (num)
			{
			case 0:
				goto IL_0066;
			case 1:
				num = 2;
				continue;
			case 2:
				if (spr_u23F == null)
				{
					num = 4;
					continue;
				}
				goto IL_00AE;
			case 3:
				num = 5;
				continue;
			case 4:
				goto IL_0094;
			case 5:
				if (sprᤕ == null)
				{
					num = 1;
					continue;
				}
				goto IL_00AE;
			}
			goto IL_003C;
		}
		IL_0094:
		return;
		IL_00AE:
		this.ᜀ(false);
		this.ᜅ.ᜀ(sprᤕ);
		this.ᜅ.ᜀ(spr_u23F);
		this.ᜇ();
		return;
		IL_003C:
		sprᤕ = base.ᜏ().ᜁ().\u171B();
		spr_u23F = base.ᜏ().ᜁ().\u1716();
		num = 0;
		goto IL_001E;
	}

	// Token: 0x06004653 RID: 18003 RVA: 0x00382478 File Offset: 0x00381478
	private void ᜇ()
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
		this.ᜀ(this.ᜅ);
		this.ᜅ = null;
	}

	// Token: 0x06004654 RID: 18004 RVA: 0x003824C8 File Offset: 0x003814C8
	internal override void ᜀ(GdiRegionMode A_0)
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
			if (this.ᜅ == null)
			{
				return;
			}
			break;
		}
		this.ᜀ(true);
		base.ᜏ().ᜁ().ᜀ(this.ᜅ, A_0);
		this.ᜅ = null;
	}

	// Token: 0x06004655 RID: 18005 RVA: 0x00382534 File Offset: 0x00381534
	private void ᜀ(spr᪑ A_0)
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
		spr\u24A6 spr_u24A = new spr\u24A6();
		spr_u24A.ᜀ(base.ᜏ().ᜁ().ᜆ());
		spr_u24A.ᜁ(A_0);
		this.ᜃ.ᜁ(spr_u24A);
	}

	// Token: 0x0400329C RID: 12956
	private new readonly SizeF ᜀ;

	// Token: 0x0400329D RID: 12957
	private new readonly spr\u2002 ᜁ;

	// Token: 0x0400329E RID: 12958
	private new bool ᜂ;

	// Token: 0x0400329F RID: 12959
	private new spr\u24A6 ᜃ;

	// Token: 0x040032A0 RID: 12960
	private new spr\u1926 ᜄ;

	// Token: 0x040032A1 RID: 12961
	private new spr\u1B70 ᜅ;
}
