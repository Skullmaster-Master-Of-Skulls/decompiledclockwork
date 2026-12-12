using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts.SimpleTypes;

// Token: 0x02000BAB RID: 2987
internal class spr\u1D51
{
	// Token: 0x06005D75 RID: 23925 RVA: 0x004A7A74 File Offset: 0x004A6A74
	internal spr\u1D51(sprᶐ A_0, sprᝨ A_1, RectangleF A_2)
	{
		this.ᜂ = A_0.ᜉ().ᜎ();
		this.ᜀ = A_1;
		this.ᜃ = new spr\u24A6();
		this.ᜆ = spr\u1806.ᜀ(A_2, this.ᜄ(), this.ᜀ);
		this.ᜅ = A_0.ᜉ().ᜈ().ᜀ()
			.Count == 1 && ((spr\u1D9D)A_0.ᜉ().ᜈ().ᜀ()[0]).ᜎ().Count == 1;
		this.ᜁ = spr\u1806.ᜁ((this.ᜂ != null) ? this.ᜂ.ᜄ() : new sprᣙ(), this.ᜀ, false);
		this.ᜂ(A_0);
	}

	// Token: 0x06005D76 RID: 23926 RVA: 0x004A7B88 File Offset: 0x004A6B88
	internal RectangleF ᜋ()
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
		return this.ᜌ;
	}

	// Token: 0x06005D77 RID: 23927 RVA: 0x004A7BCC File Offset: 0x004A6BCC
	internal PointF ᜉ()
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
		return this.ᜋ;
	}

	// Token: 0x06005D78 RID: 23928 RVA: 0x004A7C10 File Offset: 0x004A6C10
	internal PointF ᜎ()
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
		return this.ᜊ;
	}

	// Token: 0x06005D79 RID: 23929 RVA: 0x004A7C54 File Offset: 0x004A6C54
	internal PointF ᜇ()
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

	// Token: 0x06005D7A RID: 23930 RVA: 0x004A7C98 File Offset: 0x004A6C98
	internal float ᜌ()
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
		return this.ᜍ;
	}

	// Token: 0x06005D7B RID: 23931 RVA: 0x004A7CDC File Offset: 0x004A6CDC
	internal float ᜆ()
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

	// Token: 0x06005D7C RID: 23932 RVA: 0x004A7D20 File Offset: 0x004A6D20
	internal LegendPosition ᜍ()
	{
		while (this.ᜂ == null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			}
			if (false)
			{
			}
			return LegendPosition.None;
		}
		if (true)
		{
		}
		return this.ᜂ.ᜀ();
	}

	// Token: 0x06005D7D RID: 23933 RVA: 0x004A7D74 File Offset: 0x004A6D74
	internal bool ᜊ()
	{
		while (this.ᜂ == null)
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
				return false;
			}
		}
		return this.ᜂ.ᜂ();
	}

	// Token: 0x06005D7E RID: 23934 RVA: 0x004A7DC8 File Offset: 0x004A6DC8
	internal bool ᜈ()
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

	// Token: 0x06005D7F RID: 23935 RVA: 0x004A7E0C File Offset: 0x004A6E0C
	private spr᪔ ᜄ()
	{
		while (this.ᜂ != null)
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
				return this.ᜂ.ᜃ();
			}
		}
		return null;
	}

	// Token: 0x06005D80 RID: 23936 RVA: 0x004A7E60 File Offset: 0x004A6E60
	private bool ᜃ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_006C;
			case 1:
				if (true)
				{
				}
				break;
			case 2:
			{
				LegendPosition legendPosition;
				switch (legendPosition)
				{
				case LegendPosition.Bottom:
				case LegendPosition.Top:
					return false;
				case LegendPosition.Left:
				case LegendPosition.Right:
				case LegendPosition.TopRight:
					return true;
				default:
					num = 3;
					continue;
				}
				break;
			}
			case 3:
				goto IL_0064;
			case 4:
				return false;
			}
			if (this.ᜄ() == null)
			{
				LegendPosition legendPosition = this.ᜂ.ᜀ();
				num = 2;
				continue;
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
				num = 4;
				continue;
			}
			IL_0064:
			num = 0;
		}
		return false;
		IL_006C:
		return true;
	}

	// Token: 0x06005D81 RID: 23937 RVA: 0x004A7F20 File Offset: 0x004A6F20
	private sprᨴ ᜂ()
	{
		int num = 0;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_007A;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				switch (num)
				{
				case 1:
					goto IL_007A;
				case 2:
					this.ᜄ.Add(new sprᨴ());
					num = 1;
					continue;
				}
				if (this.ᜄ.Count != 0)
				{
					goto IL_007C;
				}
				num = 2;
				break;
			}
		}
		IL_007A:
		IL_007C:
		return (sprᨴ)this.ᜄ[this.ᜄ.Count - 1];
	}

	// Token: 0x06005D82 RID: 23938 RVA: 0x004A7FC8 File Offset: 0x004A6FC8
	internal void ᜅ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0258;
				default:
				{
					if (false)
					{
					}
					this.ᜃ.ᜀ(new spr\u25FD());
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_01A3;
						case 1:
							if (this.ᜄ() == null)
							{
								if (true)
								{
								}
								num = 6;
								continue;
							}
							this.ᜃ.ᜀ().ᜀ(this.ᜆ.X, this.ᜆ.Y);
							num = 0;
							continue;
						case 2:
							goto IL_0324;
						case 3:
							goto IL_00F7;
						case 4:
							goto IL_0153;
						case 5:
							num = 8;
							continue;
						case 6:
						{
							LegendPosition legendPosition = this.ᜍ();
							num = 9;
							continue;
						}
						case 7:
							goto IL_0258;
						case 8:
							goto IL_0164;
						case 9:
						{
							LegendPosition legendPosition;
							switch (legendPosition)
							{
							case LegendPosition.None:
								goto IL_0329;
							case LegendPosition.Bottom:
								this.ᜃ.ᜀ().ᜀ(this.ᜆ.X + (this.ᜆ.Width - this.ᜌ()) / 2f, this.ᜆ.Y + this.ᜆ.Height - this.ᜆ());
								num = 2;
								continue;
							case LegendPosition.Left:
								this.ᜃ.ᜀ().ᜀ(this.ᜆ.X, this.ᜆ.Y + (this.ᜆ.Height - this.ᜆ()) / 2f);
								num = 4;
								continue;
							case LegendPosition.Right:
								this.ᜃ.ᜀ().ᜀ(this.ᜆ.X + this.ᜆ.Width - this.ᜌ(), this.ᜆ.Y + (this.ᜆ.Height - this.ᜆ()) / 2f);
								num = 7;
								continue;
							case LegendPosition.Top:
								this.ᜃ.ᜀ().ᜀ(this.ᜆ.X + (this.ᜆ.Width - this.ᜌ()) / 2f, this.ᜆ.Y);
								num = 10;
								continue;
							case LegendPosition.TopRight:
								this.ᜃ.ᜀ().ᜀ(this.ᜆ.X + this.ᜆ.Width - this.ᜌ(), this.ᜆ.Y);
								num = 3;
								continue;
							default:
								num = 5;
								continue;
							}
							break;
						}
						case 10:
							goto IL_02B4;
						}
						break;
					}
					break;
				}
				}
			}
			IL_00F7:
			IL_0153:
			IL_0164:
			IL_01A3:
			IL_0258:
			IL_02B4:
			IL_0324:
			IL_0329:
			this.ᜀ.ᜄ().ᜁ(this.ᜃ);
			return;
		}
	}

	// Token: 0x06005D83 RID: 23939 RVA: 0x004A8318 File Offset: 0x004A7318
	internal void ᜀ(spr᪑ A_0, string A_1)
	{
		spr\u2007 spr_u;
		for (;;)
		{
			IL_0018:
			spr_u = this.ᜂ.ᜀ(this.ᜈ);
			this.ᜈ++;
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_007C:
				num = 1;
				break;
			default:
				if (true)
				{
				}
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
					return;
				case 1:
					if (spr_u.ᜂ())
					{
						num = 0;
						continue;
					}
					goto IL_009C;
				case 2:
					if (spr_u != null)
					{
						num = 3;
						continue;
					}
					goto IL_009C;
				case 3:
					goto IL_0079;
				}
				goto IL_0018;
			}
			IL_0079:
			goto IL_007C;
		}
		return;
		IL_009C:
		this.ᜀ(spr_u, A_1, A_0);
	}

	// Token: 0x06005D84 RID: 23940 RVA: 0x004A83CC File Offset: 0x004A73CC
	private void ᜂ(sprᶐ A_0)
	{
		while (this.ᜂ != null)
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			}
			if (false)
			{
			}
			this.ᜀ(A_0);
			this.ᜁ(A_0);
			this.ᜁ();
			this.ᜀ();
			return;
		}
	}

	// Token: 0x06005D85 RID: 23941 RVA: 0x004A842C File Offset: 0x004A742C
	private void ᜁ(sprᶐ A_0)
	{
		if (true)
		{
		}
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return;
		}
		if (false)
		{
		}
		IEnumerator enumerator = A_0.ᜉ().ᜈ().ᜀ()
			.GetEnumerator();
		try
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 2:
					num = 3;
					continue;
				case 3:
					goto IL_00B1;
				case 4:
				{
					if (!enumerator.MoveNext())
					{
						num = 2;
						continue;
					}
					spr\u1D9D spr_u1D9D = (spr\u1D9D)enumerator.Current;
					spr_u1D9D.ᜀ(this, this.ᜀ);
					num = 0;
					continue;
				}
				}
				IL_008F:
				num = 4;
				continue;
				goto IL_008F;
			}
			IL_00B1:;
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
						goto IL_00F1;
					case 1:
						if (disposable != null)
						{
							num = 2;
							continue;
						}
						goto IL_00F3;
					case 2:
						disposable.Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
			IL_00F1:
			IL_00F3:;
		}
	}

	// Token: 0x06005D86 RID: 23942 RVA: 0x004A8540 File Offset: 0x004A7540
	private void ᜁ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IEnumerator enumerator = this.ᜄ.GetEnumerator();
				int num = 3;
				for (;;)
				{
					IEnumerator enumerator2;
					float num2;
					float num3;
					switch (num)
					{
					case 0:
					{
						RectangleF rectangleF = this.ᜆ;
						num = 2;
						continue;
					}
					case 1:
						try
						{
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 1:
									num = 4;
									continue;
								case 3:
								{
									if (!enumerator2.MoveNext())
									{
										num = 1;
										continue;
									}
									sprᨴ sprᨴ = (sprᨴ)enumerator2.Current;
									num2 += num3 / 2f;
									sprᨴ.ᜀ().ᜀ(new spr\u25FD());
									sprᨴ.ᜀ().ᜀ().ᜀ(0f, num2);
									this.ᜃ.ᜁ(sprᨴ.ᜀ());
									num2 += sprᨴ.ᜁ().Height;
									num2 += num3 / 2f;
									num = 0;
									continue;
								}
								case 4:
									goto IL_017C;
								}
								IL_00D7:
								num = 3;
								continue;
								goto IL_00D7;
							}
							IL_017C:
							return;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator2 as IDisposable;
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
										disposable.Dispose();
										num = 2;
										continue;
									case 1:
										if (disposable != null)
										{
											num = 0;
											continue;
										}
										goto IL_01C9;
									case 2:
										goto IL_01C7;
									}
									break;
								}
							}
							IL_01C7:
							IL_01C9:;
						}
						goto Block_2;
					case 2:
					{
						RectangleF rectangleF;
						if (rectangleF.Height > this.ᜇ)
						{
							num = 6;
							continue;
						}
						goto IL_02DC;
					}
					case 3:
						goto IL_01CA;
					case 4:
						goto IL_005C;
					case 5:
						if (this.ᜄ() != null)
						{
							num = 0;
							continue;
						}
						goto IL_005C;
					case 6:
						num3 = (this.ᜆ.Height - this.ᜇ) / (float)this.ᜄ.Count;
						num = 7;
						continue;
					case 7:
						goto IL_02DC;
					}
					break;
					IL_005C:
					num2 = 0f;
					enumerator2 = this.ᜄ.GetEnumerator();
					num = 1;
					continue;
					IL_02DC:
					this.ᜍ = this.ᜆ.Width;
					this.ᜇ = this.ᜆ.Height;
					num = 4;
					continue;
					Block_2:
					try
					{
						IL_01CA:
						num = 0;
						for (;;)
						{
							switch (num)
							{
							case 1:
							{
								if (!enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								sprᨴ sprᨴ2 = (sprᨴ)enumerator.Current;
								this.ᜍ = Math.Max(this.ᜍ, sprᨴ2.ᜁ().Width);
								this.ᜇ += sprᨴ2.ᜁ().Height;
								num = 4;
								continue;
							}
							case 2:
								goto IL_0272;
							case 3:
								num = 2;
								continue;
							}
							IL_0246:
							num = 1;
							continue;
							goto IL_0246;
						}
						IL_0272:
						goto IL_034B;
					}
					finally
					{
						for (;;)
						{
							IL_02A8:
							IDisposable disposable2 = enumerator as IDisposable;
							num = 1;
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
										goto IL_02D9;
									case 1:
										goto IL_02BA;
									case 2:
										disposable2.Dispose();
										num = 0;
										continue;
									}
									goto IL_02A8;
								}
								IL_02BA:
								if (disposable2 == null)
								{
									goto IL_02DB;
								}
								num = 2;
							}
						}
						IL_02D9:
						IL_02DB:;
					}
					goto IL_02DC;
					IL_034B:
					if (true)
					{
					}
					num3 = 0f;
					num = 5;
				}
			}
			return;
		}
	}

	// Token: 0x06005D87 RID: 23943 RVA: 0x004A88E8 File Offset: 0x004A78E8
	private void ᜀ()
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
		RectangleF rectangleF = new RectangleF(0f, 0f, this.ᜌ(), this.ᜆ());
		spr\u1B70 spr_u1B = spr\u1B70.ᜀ(rectangleF);
		spr\u1806.ᜀ(spr_u1B, this.ᜂ.ᜁ(), this.ᜀ.ᜃ().ᜈ(), 0);
		this.ᜃ.ᜀ(0, spr_u1B);
	}

	// Token: 0x06005D88 RID: 23944 RVA: 0x004A8978 File Offset: 0x004A7978
	private void ᜀ(spr\u2007 A_0, string A_1, spr᪑ A_2)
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
		spr\u24A6 spr_u24A = new spr\u24A6();
		spr\u23EB spr_u23EB = this.ᜀ(A_0, A_1);
		spr_u24A.ᜁ(A_2);
		spr_u24A.ᜁ(spr_u23EB);
		SizeF sizeF = this.ᜀ(spr_u23EB);
		sprᨴ sprᨴ = this.ᜀ(sizeF);
		sprᨴ.ᜀ(spr_u24A, sizeF);
	}

	// Token: 0x06005D89 RID: 23945 RVA: 0x004A89EC File Offset: 0x004A79EC
	private sprᨴ ᜀ(SizeF A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				for (;;)
				{
					if (true)
					{
					}
					float num = this.ᜂ().ᜁ().Width + A_0.Width - this.ᜁ;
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
						int num2 = 4;
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								SizeF sizeF = this.ᜂ().ᜁ();
								num2 = 1;
								continue;
							}
							case 1:
							{
								SizeF sizeF;
								if (!sizeF.IsEmpty)
								{
									num2 = 6;
									continue;
								}
								goto IL_0125;
							}
							case 2:
								goto IL_00B6;
							case 3:
								if (num > this.ᜆ.Size.Width)
								{
									num2 = 5;
									continue;
								}
								goto IL_0125;
							case 4:
								if (!this.ᜃ())
								{
									num2 = 0;
									continue;
								}
								goto IL_0099;
							case 5:
								goto IL_0099;
							case 6:
								num2 = 3;
								continue;
							}
							break;
							IL_0099:
							this.ᜄ.Add(new sprᨴ());
							num2 = 2;
						}
						break;
					}
					}
				}
			}
			IL_00B6:
			IL_0125:
			return this.ᜂ();
		}
	}

	// Token: 0x06005D8A RID: 23946 RVA: 0x004A8B24 File Offset: 0x004A7B24
	private spr\u23EB ᜀ(spr\u2007 A_0, string A_1)
	{
		for (;;)
		{
			IL_0000:
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_0063;
				case 2:
					goto IL_0073;
				case 3:
					num = 2;
					continue;
				}
				if (A_0 == null)
				{
					num = 3;
				}
				else
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num = 1;
						break;
					}
				}
			}
		}
		IL_0063:
		sprᣙ sprᣙ = A_0.ᜁ();
		goto IL_0080;
		IL_0073:
		sprᣙ = this.ᜂ.ᜄ();
		IL_0080:
		sprᣙ sprᣙ2 = sprᣙ;
		float num2 = spr\u1806.ᜁ(sprᣙ2, this.ᜀ, false);
		PointF pointF = new PointF(this.ᜌ.X + this.ᜌ.Width + this.ᜁ / 4f, (this.ᜁ - num2) / 2f);
		return spr\u1806.ᜀ(A_1, pointF, sprᣙ2, this.ᜀ, false);
	}

	// Token: 0x06005D8B RID: 23947 RVA: 0x004A8C08 File Offset: 0x004A7C08
	private SizeF ᜀ(spr\u23EB A_0)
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
		float num = Math.Max(this.ᜁ, A_0.ᜅ().Height);
		return new SizeF(A_0.ᜀ().X + A_0.ᜅ().Width + this.ᜁ, num + this.ᜁ / 2f);
	}

	// Token: 0x06005D8C RID: 23948 RVA: 0x004A8C94 File Offset: 0x004A7C94
	private void ᜀ(sprᶐ A_0)
	{
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			float num = this.ᜁ * 0.6f;
			float num2 = num;
			float num3 = this.ᜁ * 0.4f;
			float num4 = num3;
			IEnumerator enumerator = A_0.ᜉ().ᜈ().ᜀ()
				.GetEnumerator();
			try
			{
				int num5 = 7;
				for (;;)
				{
					switch (num5)
					{
					case 0:
					{
						DmlChartType dmlChartType;
						switch (dmlChartType)
						{
						case DmlChartType.LineChart:
						case DmlChartType.Line3DChart:
						case DmlChartType.ScatterChart:
							num = this.ᜁ * 2f;
							num5 = 3;
							continue;
						case DmlChartType.StockChart:
							break;
						case DmlChartType.RadarChart:
							num5 = 5;
							continue;
						default:
							num5 = 9;
							continue;
						}
						break;
					}
					case 1:
						goto IL_0180;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num5 = 4;
							continue;
						}
						spr\u1D9D spr_u1D9D = (spr\u1D9D)enumerator.Current;
						DmlChartType dmlChartType = spr_u1D9D.ᜀ();
						num5 = 0;
						continue;
					}
					case 4:
						num5 = 1;
						continue;
					case 5:
					{
						spr\u1D9D spr_u1D9D;
						if (((spr\u22DF)spr_u1D9D).ᜁ() != RadarStyle.Filled)
						{
							num5 = 8;
							continue;
						}
						break;
					}
					case 8:
						num = this.ᜁ * 2f;
						num5 = 6;
						continue;
					case 9:
						num5 = 10;
						continue;
					}
					IL_00A2:
					num5 = 2;
					continue;
					goto IL_00A2;
				}
				IL_0180:;
			}
			finally
			{
				for (;;)
				{
					IL_01B3:
					IDisposable disposable = enumerator as IDisposable;
					int num5 = 2;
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
							switch (num5)
							{
							case 0:
								disposable.Dispose();
								num5 = 1;
								continue;
							case 1:
								goto IL_01E4;
							case 2:
								goto IL_01C5;
							}
							goto IL_01B3;
						}
						IL_01C5:
						if (disposable == null)
						{
							goto IL_01E6;
						}
						num5 = 0;
					}
				}
				IL_01E4:
				IL_01E6:;
			}
			this.ᜌ = new RectangleF(num4, num3, num, num2);
			float num6 = num3 + num2 / 2f;
			this.ᜋ = new PointF(num4, num6);
			this.ᜊ = new PointF(num4 + num, num6);
			this.ᜉ = new PointF(num4 + num / 2f, num6);
			return;
		}
		}
	}

	// Token: 0x04004027 RID: 16423
	private readonly sprᝨ ᜀ;

	// Token: 0x04004028 RID: 16424
	private readonly float ᜁ;

	// Token: 0x04004029 RID: 16425
	private readonly spr\u1AE5 ᜂ;

	// Token: 0x0400402A RID: 16426
	private readonly spr\u24A6 ᜃ;

	// Token: 0x0400402B RID: 16427
	private readonly ArrayList ᜄ = new ArrayList();

	// Token: 0x0400402C RID: 16428
	private readonly bool ᜅ;

	// Token: 0x0400402D RID: 16429
	private readonly RectangleF ᜆ = RectangleF.Empty;

	// Token: 0x0400402E RID: 16430
	private float ᜇ;

	// Token: 0x0400402F RID: 16431
	private int ᜈ;

	// Token: 0x04004030 RID: 16432
	private PointF ᜉ = PointF.Empty;

	// Token: 0x04004031 RID: 16433
	private PointF ᜊ = PointF.Empty;

	// Token: 0x04004032 RID: 16434
	private PointF ᜋ = PointF.Empty;

	// Token: 0x04004033 RID: 16435
	private RectangleF ᜌ = RectangleF.Empty;

	// Token: 0x04004034 RID: 16436
	private float ᜍ;
}
