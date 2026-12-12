using System;
using System.Collections;
using System.Drawing;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement;

// Token: 0x02000B12 RID: 2834
internal class spr\u24C1 : sprώ
{
	// Token: 0x06005898 RID: 22680 RVA: 0x00472EC8 File Offset: 0x00471EC8
	internal spr\u24C1(sprώ A_0)
	{
		for (int i = 0; i < A_0.ᜌ(); i++)
		{
			this.ᜀ(A_0.ᜀ(i));
			this.ᜁ();
		}
		this.ᜉ = Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle.Undefined;
	}

	// Token: 0x06005899 RID: 22681 RVA: 0x00472F0C File Offset: 0x00471F0C
	internal spr\u24C1(spr\u1DBB A_0)
	{
		using (IEnumerator enumerator = A_0.ᜎ())
		{
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				sprᠡ sprᠡ = (sprᠡ)obj;
				this.ᜀ(sprᠡ.ᜇ());
				sprᠡ.ᜆ();
				this.ᜁ();
			}
		}
		this.ᜉ = Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle.Undefined;
	}

	// Token: 0x0600589A RID: 22682 RVA: 0x00472F8C File Offset: 0x00471F8C
	internal spr\u24C1(ArrayList A_0)
		: base(A_0)
	{
		this.ᜁ();
		this.ᜉ = Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle.Undefined;
	}

	// Token: 0x0600589B RID: 22683 RVA: 0x00472FB0 File Offset: 0x00471FB0
	internal spr\u24C1(sprᾖ A_0)
		: base(A_0)
	{
		this.ᜁ();
		this.ᜉ = Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle.Undefined;
	}

	// Token: 0x0600589C RID: 22684 RVA: 0x00472FD4 File Offset: 0x00471FD4
	internal override void ᜀ(spr\u250B A_0)
	{
		for (;;)
		{
			IL_0020:
			base.ᜀ(A_0);
			spr\u20CF.ᜀ(A_0, this.ᜆ(), spr\u20CF.ᜀ);
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00FC:
				goto IL_00AF;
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
				IL_0002:
				switch (num)
				{
				case 0:
					if (this.ᜄ)
					{
						num = 3;
						continue;
					}
					return;
				case 1:
					goto IL_00FC;
				case 2:
					if (this.ᜅ)
					{
						num = 5;
						continue;
					}
					goto IL_00AF;
				case 3:
					this.ᜆ.ᜀ(A_0);
					spr\u20CF.ᜀ(A_0, this.ᜆ.ᜆ(), spr\u20CF.ᜂ);
					num = 4;
					continue;
				case 4:
					return;
				case 5:
					this.ᜇ.ᜀ(A_0);
					spr\u20CF.ᜀ(A_0, this.ᜇ.ᜆ(), spr\u20CF.ᜁ);
					num = 1;
					continue;
				}
				goto IL_0020;
			}
			IL_00AF:
			num = 0;
			goto IL_0002;
		}
	}

	// Token: 0x0600589D RID: 22685 RVA: 0x004730E0 File Offset: 0x004720E0
	internal override bool ᜀ(sprἂ A_0)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				flag = true;
				int num = 24;
				for (;;)
				{
					spr\u24C1 spr_u24C;
					switch (num)
					{
					case 0:
					{
						if (spr_u24C != null)
						{
							num = 25;
							continue;
						}
						sprώ sprώ = A_0 as sprώ;
						num = 1;
						continue;
					}
					case 1:
					{
						sprώ sprώ;
						if (sprώ != null)
						{
							num = 31;
							continue;
						}
						sprឫ sprឫ = A_0 as sprឫ;
						num = 23;
						continue;
					}
					case 2:
						num = 6;
						continue;
					case 3:
						return flag;
					case 4:
						try
						{
							num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
									num = 3;
									continue;
								case 2:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
									this.ᜀ(sprᠡ.ᜇ());
									num = 1;
									continue;
								}
								case 3:
									goto IL_0287;
								}
								IL_0261:
								num = 2;
								continue;
								goto IL_0261;
							}
							IL_0287:;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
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
										goto IL_02D1;
									case 2:
										goto IL_02CF;
									}
									break;
								}
							}
							IL_02CF:
							IL_02D1:;
						}
						goto IL_02D2;
					case 5:
						goto IL_036F;
					case 6:
						goto IL_02D2;
					case 7:
						goto IL_02F2;
					case 8:
						try
						{
							num = 3;
							for (;;)
							{
								switch (num)
								{
								case 1:
									num = 2;
									continue;
								case 2:
									goto IL_019A;
								case 4:
								{
									IEnumerator enumerator2;
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										if (false)
										{
										}
										if (!enumerator2.MoveNext())
										{
											num = 1;
											continue;
										}
										break;
									}
									sprᠡ sprᠡ2 = (sprᠡ)enumerator2.Current;
									this.ᜀ(sprᠡ2.ᜇ());
									num = 0;
									continue;
								}
								}
								IL_0155:
								num = 4;
								continue;
								goto IL_0155;
							}
							IL_019A:
							goto IL_02D2;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator2;
								IDisposable disposable2 = enumerator2 as IDisposable;
								num = 0;
								for (;;)
								{
									switch (num)
									{
									case 0:
										if (disposable2 != null)
										{
											num = 1;
											continue;
										}
										goto IL_01E7;
									case 1:
										disposable2.Dispose();
										num = 2;
										continue;
									case 2:
										goto IL_01E5;
									}
									break;
								}
							}
							IL_01E5:
							IL_01E7:;
						}
						goto IL_01E8;
					case 9:
					{
						int num2;
						if (num2 >= spr_u24C.ᜌ())
						{
							num = 30;
							continue;
						}
						this.ᜀ(spr_u24C.ᜀ(num2));
						num2++;
						num = 16;
						continue;
					}
					case 10:
					{
						sprឫ sprឫ;
						IEnumerator enumerator2 = sprឫ.GetEnumerator();
						num = 8;
						continue;
					}
					case 11:
						goto IL_00DD;
					case 12:
					{
						int num3 = 0;
						num = 20;
						continue;
					}
					case 13:
						if (spr_u24C.ᜄ)
						{
							num = 12;
							continue;
						}
						goto IL_02D2;
					case 14:
					{
						int num4;
						if (num4 >= spr_u24C.ᜇ.ᜌ())
						{
							num = 26;
							continue;
						}
						this.ᜂ(spr_u24C.ᜇ.ᜀ(num4));
						num4++;
						num = 27;
						continue;
					}
					case 15:
						if (A_0 is spr\u1758)
						{
							num = 21;
							continue;
						}
						goto IL_01E8;
					case 16:
						goto IL_00DD;
					case 17:
						if (flag)
						{
							num = 29;
							continue;
						}
						return flag;
					case 18:
						goto IL_02D2;
					case 19:
						if (spr_u24C.ᜅ)
						{
							num = 33;
							continue;
						}
						goto IL_0480;
					case 20:
						goto IL_02F2;
					case 21:
						goto IL_04DE;
					case 22:
						num = 15;
						continue;
					case 23:
					{
						sprឫ sprឫ;
						if (sprឫ != null)
						{
							num = 10;
							continue;
						}
						flag = false;
						num = 32;
						continue;
					}
					case 24:
						if (!(A_0 is sprᾖ))
						{
							num = 22;
							continue;
						}
						goto IL_04DE;
					case 25:
					{
						int num2 = 0;
						num = 11;
						continue;
					}
					case 26:
						goto IL_0480;
					case 27:
						goto IL_036F;
					case 28:
					{
						if (true)
						{
						}
						int num3;
						if (num3 >= spr_u24C.ᜆ.ᜌ())
						{
							num = 2;
							continue;
						}
						this.ᜁ(spr_u24C.ᜆ.ᜀ(num3));
						num3++;
						num = 7;
						continue;
					}
					case 29:
						this.ᜁ();
						this.ᜉ = Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle.Undefined;
						num = 3;
						continue;
					case 30:
						num = 19;
						continue;
					case 31:
					{
						sprώ sprώ;
						IEnumerator enumerator = sprώ.GetEnumerator();
						num = 4;
						continue;
					}
					case 32:
						goto IL_02D2;
					case 33:
					{
						int num4 = 0;
						num = 5;
						continue;
					}
					}
					break;
					IL_00DD:
					num = 9;
					continue;
					IL_01E8:
					spr_u24C = A_0 as spr\u24C1;
					num = 0;
					continue;
					IL_02D2:
					num = 17;
					continue;
					IL_02F2:
					num = 28;
					continue;
					IL_036F:
					num = 14;
					continue;
					IL_0480:
					num = 13;
					continue;
					IL_04DE:
					base.ᜀ(A_0);
					num = 18;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x0600589E RID: 22686 RVA: 0x00473658 File Offset: 0x00472658
	internal void ᜁ(sprἂ A_0)
	{
		int num = 11;
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜄ = true;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.ᜆ.ᜀ(A_0);
						num2 = 18;
						continue;
					case 1:
						goto IL_0174;
					case 2:
						goto IL_02EA;
					case 3:
						goto IL_02B1;
					case 4:
						if (this.ᜆ == null)
						{
							num2 = 20;
							continue;
						}
						goto IL_0174;
					case 5:
					{
						int num3 = 0;
						num2 = 6;
						continue;
					}
					case 6:
						goto IL_012D;
					case 7:
						goto IL_012D;
					case 8:
						goto IL_02B1;
					case 9:
					{
						int num4;
						spr\u24C1 spr_u24C;
						if (num4 >= spr_u24C.ᜌ())
						{
							num2 = 12;
							continue;
						}
						this.ᜆ.ᜀ(spr_u24C.ᜀ(num4));
						num4++;
						num2 = 8;
						continue;
					}
					case 10:
					{
						spr\u24C1 spr_u24C;
						if (spr_u24C.ᜅ)
						{
							num2 = 17;
							continue;
						}
						goto IL_00B0;
					}
					case 11:
						goto IL_02EA;
					case 12:
						num2 = 10;
						continue;
					case 13:
						goto IL_01B8;
					case 14:
						num2 = 13;
						continue;
					case 15:
					{
						spr\u24C1 spr_u24C;
						if (spr_u24C.ᜄ)
						{
							num2 = 5;
							continue;
						}
						goto IL_0318;
					}
					case 16:
						goto IL_00B0;
					case 17:
					{
						int num5 = 0;
						num2 = 2;
						continue;
					}
					case 18:
						goto IL_02A4;
					case 19:
						if (A_0 is spr\u24C1)
						{
							num2 = 21;
							continue;
						}
						goto IL_022C;
					case 20:
						this.ᜆ = new sprώ();
						num2 = 1;
						continue;
					case 21:
					{
						spr\u24C1 spr_u24C = (spr\u24C1)A_0;
						int num4 = 0;
						num2 = 3;
						continue;
					}
					case 22:
					{
						spr\u24C1 spr_u24C;
						int num5;
						if (num5 >= spr_u24C.ᜇ.ᜌ())
						{
							num2 = 16;
							continue;
						}
						this.ᜆ.ᜀ(spr_u24C.ᜇ.ᜀ(num5));
						num5++;
						num2 = 11;
						continue;
					}
					case 23:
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
							int num3;
							spr\u24C1 spr_u24C;
							if (num3 < spr_u24C.ᜆ.ᜌ())
							{
								this.ᜆ.ᜀ(spr_u24C.ᜆ.ᜀ(num3));
								num3++;
								num2 = 7;
								continue;
							}
							break;
						}
						}
						num2 = 14;
						continue;
					case 24:
						if (A_0 is sprᾖ)
						{
							num2 = 0;
							continue;
						}
						num2 = 19;
						continue;
					}
					break;
					IL_00B0:
					num2 = 15;
					continue;
					IL_012D:
					num2 = 23;
					continue;
					IL_0174:
					num2 = 24;
					continue;
					IL_02B1:
					num2 = 9;
					continue;
					IL_02EA:
					num2 = 22;
				}
			}
			IL_01B8:
			goto IL_0318;
			IL_022C:
			throw new InvalidOperationException(PdfNamedAction.b("ꦈ\ude8a\ue38c\ue48eﾐﲒ\ue294練릘\uef9a\uf89c\ue79e햠莢햤욦\udba8\udfaa趬즮\udeb0욲\udbb4펶馸\udfba좼춾\ua8c0귂ꋄ\ue7c6뷈껊뗌믎\uf1d0뿒볔맖볘ﯚ뫜귞軠離闤軦蟨質쏬", num));
			IL_02A4:
			if (true)
			{
			}
			IL_0318:
			this.ᜁ();
			return;
		}
	}

	// Token: 0x0600589F RID: 22687 RVA: 0x00473984 File Offset: 0x00472984
	internal void ᜂ(sprἂ A_0)
	{
		int num = 6;
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜅ = true;
				int num2 = 11;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int num3 = 0;
						num2 = 5;
						continue;
					}
					case 1:
						goto IL_02A9;
					case 2:
						goto IL_00B0;
					case 3:
						this.ᜇ.ᜀ(A_0);
						num2 = 17;
						continue;
					case 4:
						if (A_0 is sprᾖ)
						{
							num2 = 3;
							continue;
						}
						num2 = 19;
						continue;
					case 5:
						goto IL_012D;
					case 6:
						num2 = 15;
						continue;
					case 7:
					{
						spr\u24C1 spr_u24C;
						if (spr_u24C.ᜄ)
						{
							num2 = 0;
							continue;
						}
						goto IL_0318;
					}
					case 8:
					{
						spr\u24C1 spr_u24C = (spr\u24C1)A_0;
						int num4 = 0;
						num2 = 1;
						continue;
					}
					case 9:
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
							int num3;
							spr\u24C1 spr_u24C;
							if (num3 < spr_u24C.ᜆ.ᜌ())
							{
								this.ᜇ.ᜀ(spr_u24C.ᜆ.ᜀ(num3));
								num3++;
								num2 = 21;
								continue;
							}
							break;
						}
						}
						num2 = 6;
						continue;
					case 10:
						goto IL_02EA;
					case 11:
						if (this.ᜇ == null)
						{
							num2 = 18;
							continue;
						}
						goto IL_0174;
					case 12:
						goto IL_02EA;
					case 13:
						goto IL_02A9;
					case 14:
						goto IL_0174;
					case 15:
						goto IL_01B8;
					case 16:
					{
						spr\u24C1 spr_u24C;
						int num5;
						if (num5 >= spr_u24C.ᜇ.ᜌ())
						{
							num2 = 2;
							continue;
						}
						this.ᜇ.ᜀ(spr_u24C.ᜇ.ᜀ(num5));
						num5++;
						num2 = 12;
						continue;
					}
					case 17:
						goto IL_02A4;
					case 18:
						this.ᜇ = new sprώ();
						num2 = 14;
						continue;
					case 19:
						if (A_0 is spr\u24C1)
						{
							num2 = 8;
							continue;
						}
						goto IL_022C;
					case 20:
					{
						spr\u24C1 spr_u24C;
						if (spr_u24C.ᜅ)
						{
							num2 = 23;
							continue;
						}
						goto IL_00B0;
					}
					case 21:
						goto IL_012D;
					case 22:
						num2 = 20;
						continue;
					case 23:
					{
						int num5 = 0;
						num2 = 10;
						continue;
					}
					case 24:
					{
						if (true)
						{
						}
						spr\u24C1 spr_u24C;
						int num4;
						if (num4 >= spr_u24C.ᜌ())
						{
							num2 = 22;
							continue;
						}
						this.ᜇ.ᜀ(spr_u24C.ᜀ(num4));
						num4++;
						num2 = 13;
						continue;
					}
					}
					break;
					IL_00B0:
					num2 = 7;
					continue;
					IL_012D:
					num2 = 9;
					continue;
					IL_0174:
					num2 = 4;
					continue;
					IL_02A9:
					num2 = 24;
					continue;
					IL_02EA:
					num2 = 16;
				}
			}
			IL_01B8:
			goto IL_0318;
			IL_022C:
			throw new InvalidOperationException(PdfNamedAction.b("ꒃ펅\ue687\ue189\ue28b\ue18d\ue78fﲑ뒓\ue295ﶗ\ue299\ue89b뺝킟쎡횣튥袧첩쎫\udbad\udeaf횱钳튵춷좹햻킽ꞿ\ue2c1냃ꏅ냇뻉\ueccbꋍ맏병뇓\uf6d5뿗꣙돛ꯝ郟诡諣臥웧", num));
			IL_02A4:
			IL_0318:
			this.ᜁ();
			return;
		}
	}

	// Token: 0x060058A0 RID: 22688 RVA: 0x00473CB0 File Offset: 0x00472CB0
	private void ᜁ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				base.\u1715();
				this.ᜈ = this.ᜇ.ᜌ();
				int num = 11;
				for (;;)
				{
					int num2;
					int num3;
					switch (num)
					{
					case 0:
						goto IL_04A2;
					case 1:
						return;
					case 2:
						goto IL_016F;
					case 3:
						goto IL_026C;
					case 4:
						goto IL_0418;
					case 5:
						goto IL_056C;
					case 6:
						if (this.ᜈ.Right < this.ᜇ.ᜀ(num2).ᜆ().Right)
						{
							num = 10;
							continue;
						}
						goto IL_026C;
					case 7:
						if (this.ᜈ.Left > this.ᜇ.ᜀ(num2).ᜆ().Left)
						{
							num = 22;
							continue;
						}
						goto IL_016F;
					case 8:
						goto IL_0128;
					case 9:
						goto IL_00D1;
					case 10:
						this.ᜈ.Width = this.ᜈ.Width + (this.ᜇ.ᜀ(num2).ᜆ().Right - this.ᜈ.Right);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_016F;
						default:
							if (false)
							{
							}
							num = 3;
							continue;
						}
						break;
					case 11:
						if (this.ᜄ)
						{
							num = 18;
							continue;
						}
						goto IL_0281;
					case 12:
						if (num2 >= this.ᜇ.ᜌ())
						{
							num = 1;
							continue;
						}
						num = 25;
						continue;
					case 13:
						goto IL_056C;
					case 14:
						if (num3 >= this.ᜆ.ᜌ())
						{
							num = 17;
							continue;
						}
						num = 16;
						continue;
					case 15:
						if (this.ᜅ)
						{
							num = 28;
							continue;
						}
						return;
					case 16:
						if (this.ᜈ.Top > this.ᜆ.ᜀ(num3).ᜆ().Top)
						{
							num = 27;
							continue;
						}
						goto IL_0128;
					case 17:
						goto IL_0281;
					case 18:
						num3 = 0;
						if (true)
						{
						}
						num = 5;
						continue;
					case 19:
						if (this.ᜈ.Right < this.ᜆ.ᜀ(num3).ᜆ().Right)
						{
							num = 23;
							continue;
						}
						goto IL_04A2;
					case 20:
						this.ᜈ.Height = this.ᜈ.Height + (this.ᜇ.ᜀ(num2).ᜆ().Bottom - this.ᜈ.Bottom);
						num = 9;
						continue;
					case 21:
						if (this.ᜈ.Left > this.ᜆ.ᜀ(num3).ᜆ().Left)
						{
							num = 29;
							continue;
						}
						goto IL_0418;
					case 22:
						this.ᜈ.Width = this.ᜈ.Width + (this.ᜈ.Left - this.ᜇ.ᜀ(num2).ᜆ().Left);
						this.ᜈ.X = this.ᜇ.ᜀ(num2).ᜆ().X;
						num = 2;
						continue;
					case 23:
						this.ᜈ.Width = this.ᜈ.Width + (this.ᜆ.ᜀ(num3).ᜆ().Right - this.ᜈ.Right);
						num = 0;
						continue;
					case 24:
						goto IL_0386;
					case 25:
						if (this.ᜈ.Bottom < this.ᜇ.ᜀ(num2).ᜆ().Bottom)
						{
							num = 20;
							continue;
						}
						goto IL_00D1;
					case 26:
						goto IL_0386;
					case 27:
						this.ᜈ.Height = this.ᜈ.Height + (this.ᜈ.Top - this.ᜆ.ᜀ(num3).ᜆ().Top);
						this.ᜈ.Y = this.ᜆ.ᜀ(num3).ᜆ().Y;
						num = 8;
						continue;
					case 28:
						num2 = 0;
						num = 24;
						continue;
					case 29:
						this.ᜈ.Width = this.ᜈ.Width + (this.ᜈ.Left - this.ᜆ.ᜀ(num3).ᜆ().Left);
						this.ᜈ.X = this.ᜆ.ᜀ(num3).ᜆ().X;
						num = 4;
						continue;
					}
					break;
					IL_00D1:
					num = 7;
					continue;
					IL_0128:
					num = 21;
					continue;
					IL_016F:
					num = 6;
					continue;
					IL_026C:
					num2++;
					num = 26;
					continue;
					IL_0281:
					num = 15;
					continue;
					IL_0386:
					num = 12;
					continue;
					IL_0418:
					num = 19;
					continue;
					IL_04A2:
					num3++;
					num = 13;
					continue;
					IL_056C:
					num = 14;
				}
			}
			return;
		}
	}

	// Token: 0x060058A1 RID: 22689 RVA: 0x00474258 File Offset: 0x00473258
	private void ᜀ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				float[] array = new float[3];
				int num = 0;
				int num2 = 0;
				int num3 = 17;
				for (;;)
				{
					int num5;
					switch (num3)
					{
					case 0:
					{
						int num4 = num5;
						num3 = 13;
						continue;
					}
					case 1:
						goto IL_012E;
					case 2:
						if ((base.ᜀ(num2).ᜈ() & Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle.Italic) == Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle.Italic)
						{
							num3 = 14;
							continue;
						}
						goto IL_02C8;
					case 3:
						goto IL_012E;
					case 4:
					{
						if (true)
						{
						}
						bool flag;
						if (!flag)
						{
							num3 = 8;
							continue;
						}
						return;
					}
					case 5:
						array[0] += (float)base.ᜀ(num2).ᜋ().Length;
						num3 = 19;
						continue;
					case 6:
						num3 = 4;
						continue;
					case 7:
					{
						bool flag = false;
						num5 = 0;
						num3 = 11;
						continue;
					}
					case 8:
						this.ᜉ = Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle.Mixed;
						num3 = 18;
						continue;
					case 9:
					{
						int num6;
						if (num6 >= 3)
						{
							num3 = 7;
							continue;
						}
						array[num6] /= (float)num;
						num6++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_012E;
						default:
							if (false)
							{
							}
							num3 = 12;
							continue;
						}
						break;
					}
					case 10:
						num3 = 3;
						continue;
					case 11:
						goto IL_0211;
					case 12:
						goto IL_01B7;
					case 13:
					{
						int num4;
						switch (num4)
						{
						case 0:
						{
							this.ᜉ |= Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle.Regular;
							bool flag = true;
							num3 = 1;
							continue;
						}
						case 1:
						{
							this.ᜉ |= Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle.Bold;
							bool flag = true;
							num3 = 28;
							continue;
						}
						case 2:
						{
							this.ᜉ |= Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle.Italic;
							bool flag = true;
							num3 = 29;
							continue;
						}
						default:
							num3 = 10;
							continue;
						}
						break;
					}
					case 14:
						array[2] += (float)base.ᜀ(num2).ᜋ().Length;
						num3 = 25;
						continue;
					case 15:
						goto IL_00FD;
					case 16:
						if (num2 >= base.ᜌ())
						{
							num3 = 27;
							continue;
						}
						num3 = 31;
						continue;
					case 17:
						goto IL_02EE;
					case 18:
						return;
					case 19:
						goto IL_0145;
					case 20:
						goto IL_0211;
					case 21:
						if (num5 >= 3)
						{
							num3 = 6;
							continue;
						}
						num3 = 26;
						continue;
					case 22:
						goto IL_01B7;
					case 23:
						array[1] += (float)base.ᜀ(num2).ᜋ().Length;
						num3 = 15;
						continue;
					case 24:
						if ((base.ᜀ(num2).ᜈ() & Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle.Bold) == Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle.Bold)
						{
							num3 = 23;
							continue;
						}
						goto IL_00FD;
					case 25:
						goto IL_02C8;
					case 26:
						if (array[num5] > spr\u24C1.ᜊ)
						{
							num3 = 0;
							continue;
						}
						goto IL_012E;
					case 27:
					{
						int num6 = 0;
						num3 = 22;
						continue;
					}
					case 28:
						goto IL_012E;
					case 29:
						goto IL_012E;
					case 30:
						goto IL_02EE;
					case 31:
						if ((base.ᜀ(num2).ᜈ() & Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle.Regular) == Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle.Regular)
						{
							num3 = 5;
							continue;
						}
						goto IL_0145;
					}
					break;
					IL_00FD:
					num3 = 2;
					continue;
					IL_012E:
					num5++;
					num3 = 20;
					continue;
					IL_0145:
					num3 = 24;
					continue;
					IL_01B7:
					num3 = 9;
					continue;
					IL_0211:
					num3 = 21;
					continue;
					IL_02C8:
					num += base.ᜀ(num2).ᜋ().Length;
					num2++;
					num3 = 30;
					continue;
					IL_02EE:
					num3 = 16;
				}
			}
			return;
		}
	}

	// Token: 0x060058A2 RID: 22690 RVA: 0x00474688 File Offset: 0x00473688
	internal override RectangleF ᜆ()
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
		return this.ᜈ;
	}

	// Token: 0x060058A3 RID: 22691 RVA: 0x004746CC File Offset: 0x004736CC
	internal ArrayList ᜀ(bool A_0, RecognitionMode A_1, float A_2, float A_3)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			ArrayList arrayList;
			for (;;)
			{
				arrayList = new ArrayList();
				int num2 = 37;
				for (;;)
				{
					string text2;
					spr\u1D31 spr_u1D;
					spr\u1D31 spr_u1D2;
					float num4;
					spr\u1D31 spr_u1D3;
					StringBuilder stringBuilder;
					int num5;
					int num6;
					string text3;
					spr\u1758 spr_u;
					StringBuilder stringBuilder2;
					int num9;
					int num11;
					int num12;
					switch (num2)
					{
					case 0:
						goto IL_0300;
					case 1:
					{
						string text;
						if (text.Length > 0)
						{
							num2 = 53;
							continue;
						}
						goto IL_041C;
					}
					case 2:
						goto IL_0780;
					case 3:
						if (text2.Length > 0)
						{
							num2 = 18;
							continue;
						}
						goto IL_0597;
					case 4:
					{
						double num3;
						if (num3 > 0.6000000238418579)
						{
							num2 = 55;
							continue;
						}
						goto IL_0664;
					}
					case 5:
						if (spr_u1D.ᜊ() != SuperscriptStateEnum.Regular)
						{
							num2 = 44;
							continue;
						}
						goto IL_01F3;
					case 6:
						goto IL_0664;
					case 7:
						goto IL_0710;
					case 8:
						goto IL_051B;
					case 9:
					{
						string text = spr_u1D2.ᜀ(A_2, A_3, ref num4);
						num2 = 1;
						continue;
					}
					case 10:
						if (A_1 != RecognitionMode.Textbox)
						{
							goto IL_051B;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_043A;
						default:
							if (false)
							{
							}
							num2 = 26;
							continue;
						}
						break;
					case 11:
						num2 = 49;
						continue;
					case 12:
						return arrayList;
					case 13:
						if (spr_u1D3 != null)
						{
							num2 = 24;
							continue;
						}
						goto IL_0300;
					case 14:
						goto IL_0141;
					case 15:
						goto IL_079A;
					case 16:
					{
						ArrayList arrayList2 = this.ᜀ(A_0);
						stringBuilder = new StringBuilder(base.ᜌ());
						spr_u1D = null;
						spr_u1D3 = null;
						num5 = 0;
						num4 = 0f;
						num6 = 0;
						num2 = 20;
						continue;
					}
					case 17:
						if (spr_u1D != null)
						{
							num2 = 34;
							continue;
						}
						goto IL_0141;
					case 18:
						stringBuilder.Append(text2);
						num2 = 27;
						continue;
					case 19:
						if (spr_u1D != null)
						{
							num2 = 41;
							continue;
						}
						return arrayList;
					case 20:
						goto IL_05C1;
					case 21:
						if (text3 == PdfNamedAction.b("ꆀ", num))
						{
							num2 = 28;
							continue;
						}
						goto IL_0710;
					case 22:
						goto IL_079A;
					case 23:
						goto IL_043F;
					case 24:
						text3 = spr_u1D3.ᜀ(spr_u1D.ᜌ() + spr_u1D.ᜄ().Width, A_3, ref num4);
						num2 = 21;
						continue;
					case 25:
						if (true)
						{
						}
						if (spr_u != null)
						{
							num2 = 58;
							continue;
						}
						goto IL_079A;
					case 26:
					{
						stringBuilder2 = new StringBuilder();
						float num7 = spr_u.ᜆ().Right - spr_u1D.ᜉ().Right;
						float num8 = spr_u1D.ᜆ();
						double num3 = (double)(num7 / num8);
						num2 = 4;
						continue;
					}
					case 27:
						goto IL_0597;
					case 28:
						num5++;
						num2 = 7;
						continue;
					case 29:
						goto IL_016A;
					case 30:
						spr_u1D3 = spr_u1D;
						num2 = 2;
						continue;
					case 31:
						if (spr_u1D != null)
						{
							num2 = 38;
							continue;
						}
						goto IL_079A;
					case 32:
						if (spr_u1D.ᜊ() != SuperscriptStateEnum.Regular)
						{
							num2 = 48;
							continue;
						}
						goto IL_043F;
					case 33:
						if (!spr_u1D2.ᜀ(spr_u1D))
						{
							num2 = 42;
							continue;
						}
						goto IL_079A;
					case 34:
						stringBuilder.Append(spr_u1D.ᜃ());
						num2 = 10;
						continue;
					case 35:
						if (spr_u1D != null)
						{
							num2 = 30;
							continue;
						}
						goto IL_0780;
					case 36:
						goto IL_01F3;
					case 37:
						if (!base.ᜟ())
						{
							num2 = 16;
							continue;
						}
						return arrayList;
					case 38:
						goto IL_043A;
					case 39:
						num2 = 19;
						continue;
					case 40:
						goto IL_016A;
					case 41:
						num2 = 46;
						continue;
					case 42:
					{
						spr_u1D.ᜀ(stringBuilder.ToString());
						spr\u1D31 spr_u1D4 = spr_u1D;
						spr_u1D4.ᜀ(spr_u1D4.ᜈ() + num5);
						stringBuilder.Length = 0;
						num5 = 0;
						num2 = 32;
						continue;
					}
					case 43:
					{
						ArrayList arrayList2;
						if (num6 >= arrayList2.Count)
						{
							num2 = 39;
							continue;
						}
						spr_u1D2 = arrayList2[num6] as spr\u1D31;
						num2 = 57;
						continue;
					}
					case 44:
						spr_u1D.ᜀ(spr_u1D2.ᜁ());
						num2 = 36;
						continue;
					case 45:
					{
						int num10;
						num9 = num10 + 1;
						goto IL_06FA;
					}
					case 46:
						if (stringBuilder.Length != 0)
						{
							num2 = 56;
							continue;
						}
						goto IL_0300;
					case 47:
						if (num11 >= num12)
						{
							num2 = 6;
							continue;
						}
						stringBuilder2.Append(' ');
						num11++;
						num2 = 40;
						continue;
					case 48:
						spr_u1D.ᜀ(spr_u1D2.ᜁ());
						num2 = 23;
						continue;
					case 49:
					{
						int num10;
						num9 = num10;
						goto IL_06FA;
					}
					case 50:
						if (num6 == 0)
						{
							num2 = 9;
							continue;
						}
						goto IL_041C;
					case 51:
						goto IL_05C1;
					case 52:
						num2 = 50;
						continue;
					case 53:
					{
						string text;
						spr_u1D2.ᜀ(text + spr_u1D2.ᜃ());
						num2 = 59;
						continue;
					}
					case 54:
					{
						double num3;
						int num10;
						if (num3 - (double)num10 <= 0.6000000238418579)
						{
							num2 = 11;
							continue;
						}
						num2 = 45;
						continue;
					}
					case 55:
					{
						double num3;
						int num10 = (int)Math.Floor(num3);
						num2 = 54;
						continue;
					}
					case 56:
						num2 = 13;
						continue;
					case 57:
					{
						if (spr_u1D2 != null)
						{
							num2 = 52;
							continue;
						}
						ArrayList arrayList2;
						spr_u = arrayList2[num6] as spr\u1758;
						num2 = 25;
						continue;
					}
					case 58:
						num2 = 17;
						continue;
					case 59:
						goto IL_041C;
					}
					break;
					IL_0141:
					spr_u1D3 = (spr_u1D = null);
					arrayList.Add(spr_u);
					stringBuilder.Length = 0;
					num5 = 0;
					num2 = 15;
					continue;
					IL_016A:
					num2 = 47;
					continue;
					IL_01F3:
					arrayList.Add(spr_u1D);
					num2 = 14;
					continue;
					IL_0300:
					arrayList.Add(spr_u1D);
					num2 = 12;
					continue;
					IL_041C:
					num2 = 31;
					continue;
					IL_043A:
					stringBuilder.Append(spr_u1D.ᜃ());
					text2 = spr_u1D2.ᜀ(spr_u1D.ᜌ() + spr_u1D.ᜄ().Width, A_3, ref num4);
					num5 += text2.Length;
					num2 = 3;
					continue;
					IL_043F:
					arrayList.Add(spr_u1D);
					num2 = 22;
					continue;
					IL_051B:
					spr_u1D.ᜀ(stringBuilder.ToString());
					spr\u1D31 spr_u1D5 = spr_u1D;
					spr_u1D5.ᜀ(spr_u1D5.ᜈ() + num5);
					num2 = 5;
					continue;
					IL_0597:
					num2 = 33;
					continue;
					IL_05C1:
					num2 = 43;
					continue;
					IL_0664:
					stringBuilder.Append(stringBuilder2.ToString());
					num2 = 8;
					continue;
					IL_06FA:
					num12 = num9;
					num11 = 0;
					num2 = 29;
					continue;
					IL_0710:
					spr\u1D31 spr_u1D6 = spr_u1D;
					spr_u1D6.ᜀ(spr_u1D6.ᜈ() + num5);
					spr_u1D.ᜀ(stringBuilder.ToString() + text3 + spr_u1D.ᜃ());
					num2 = 0;
					continue;
					IL_0780:
					spr_u1D = spr_u1D2;
					num6++;
					num2 = 51;
					continue;
					IL_079A:
					num2 = 35;
				}
			}
			return arrayList;
		}
		}
	}

	// Token: 0x060058A4 RID: 22692 RVA: 0x00474E94 File Offset: 0x00473E94
	private ArrayList ᜀ(bool A_0)
	{
		switch (0)
		{
		default:
		{
			ArrayList arrayList;
			for (;;)
			{
				arrayList = new ArrayList();
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜄ)
						{
							if (true)
							{
							}
							num = 1;
							continue;
						}
						goto IL_03FC;
					case 1:
						goto IL_03DE;
					case 2:
						goto IL_026E;
					case 3:
						goto IL_017A;
					case 4:
						try
						{
							num = 6;
							for (;;)
							{
								switch (num)
								{
								case 0:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
									sprᾖ sprᾖ = sprᠡ.ᜇ() as sprᾖ;
									num = 4;
									continue;
								}
								case 1:
									num = 5;
									continue;
								case 2:
								{
									sprᾖ sprᾖ;
									arrayList.Add(new spr\u1D31(sprᾖ, A_0, SuperscriptStateEnum.Subscript));
									num = 3;
									continue;
								}
								case 4:
								{
									sprᾖ sprᾖ;
									if (sprᾖ != null)
									{
										num = 2;
										continue;
									}
									break;
								}
								case 5:
									goto IL_012C;
								}
								IL_00B3:
								num = 0;
								continue;
								goto IL_00B3;
							}
							IL_012C:
							goto IL_006D;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_0177;
									case 1:
										if (disposable != null)
										{
											num = 2;
											continue;
										}
										goto IL_0179;
									case 2:
										disposable.Dispose();
										num = 0;
										continue;
									}
									break;
								}
							}
							IL_0177:
							IL_0179:;
						}
						goto Block_3;
					case 5:
					{
						IEnumerator enumerator = this.ᜇ.GetEnumerator();
						num = 4;
						continue;
					}
					case 6:
						if (this.ᜅ)
						{
							num = 5;
							continue;
						}
						goto IL_006D;
					}
					break;
					IL_006D:
					IEnumerator enumerator2 = this.GetEnumerator();
					num = 2;
					continue;
					IL_03DE:
					IEnumerator enumerator3 = this.ᜆ.GetEnumerator();
					num = 3;
					continue;
					Block_4:
					try
					{
						IL_026E:
						num = 7;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0390;
							case 1:
								num = 0;
								continue;
							case 3:
							{
								spr\u1758 spr_u;
								if (spr_u != null)
								{
									num = 6;
									continue;
								}
								break;
							}
							case 4:
							{
								if (!enumerator2.MoveNext())
								{
									num = 1;
									continue;
								}
								sprᠡ sprᠡ2 = (sprᠡ)enumerator2.Current;
								sprᾖ sprᾖ2 = sprᠡ2.ᜇ() as sprᾖ;
								num = 9;
								continue;
							}
							case 6:
							{
								spr\u1758 spr_u;
								arrayList.Add(spr_u);
								num = 2;
								continue;
							}
							case 8:
							{
								sprᾖ sprᾖ2;
								arrayList.Add(new spr\u1D31(sprᾖ2, A_0, SuperscriptStateEnum.Regular));
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									num = 5;
									continue;
								}
								break;
							}
							case 9:
							{
								sprᾖ sprᾖ2;
								if (sprᾖ2 != null)
								{
									num = 8;
									continue;
								}
								sprᠡ sprᠡ2;
								spr\u1758 spr_u = sprᠡ2.ᜇ() as spr\u1758;
								num = 3;
								continue;
							}
							}
							IL_02AA:
							num = 4;
							continue;
							goto IL_02AA;
						}
						IL_0390:
						goto IL_043F;
					}
					finally
					{
						for (;;)
						{
							IDisposable disposable2 = enumerator2 as IDisposable;
							num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (disposable2 != null)
									{
										num = 1;
										continue;
									}
									goto IL_03DD;
								case 1:
									disposable2.Dispose();
									num = 2;
									continue;
								case 2:
									goto IL_03DB;
								}
								break;
							}
						}
						IL_03DB:
						IL_03DD:;
					}
					goto IL_03DE;
					Block_3:
					try
					{
						IL_017A:
						num = 6;
						for (;;)
						{
							switch (num)
							{
							case 1:
								num = 3;
								continue;
							case 2:
							{
								sprᾖ sprᾖ3;
								if (sprᾖ3 != null)
								{
									num = 4;
									continue;
								}
								break;
							}
							case 3:
								goto IL_0220;
							case 4:
							{
								sprᾖ sprᾖ3;
								arrayList.Add(new spr\u1D31(sprᾖ3, A_0, SuperscriptStateEnum.Superscript));
								num = 0;
								continue;
							}
							case 5:
							{
								if (!enumerator3.MoveNext())
								{
									num = 1;
									continue;
								}
								sprᠡ sprᠡ3 = (sprᠡ)enumerator3.Current;
								sprᾖ sprᾖ3 = sprᠡ3.ᜇ() as sprᾖ;
								num = 2;
								continue;
							}
							}
							IL_01F4:
							num = 5;
							continue;
							goto IL_01F4;
						}
						IL_0220:
						goto IL_03FC;
					}
					finally
					{
						for (;;)
						{
							IDisposable disposable3 = enumerator3 as IDisposable;
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									disposable3.Dispose();
									num = 1;
									continue;
								case 1:
									goto IL_026B;
								case 2:
									if (disposable3 != null)
									{
										num = 0;
										continue;
									}
									goto IL_026D;
								}
								break;
							}
						}
						IL_026B:
						IL_026D:;
					}
					goto Block_4;
					IL_03FC:
					num = 6;
				}
			}
			IL_043F:
			arrayList.Sort(spr\u24C1.ᜋ);
			return arrayList;
		}
		}
	}

	// Token: 0x060058A5 RID: 22693 RVA: 0x00475338 File Offset: 0x00474338
	internal spr\u1DBB ᜄ()
	{
		switch (0)
		{
		default:
		{
			spr\u1DBB spr_u1DBB;
			IEnumerator enumerator2;
			for (;;)
			{
				spr_u1DBB = new spr\u1DBB();
				int num = 1;
				for (;;)
				{
					IEnumerator enumerator;
					switch (num)
					{
					case 0:
						if (this.ᜄ)
						{
							num = 5;
							continue;
						}
						return spr_u1DBB;
					case 1:
						if (this.ᜅ)
						{
							num = 2;
							continue;
						}
						goto IL_006F;
					case 2:
						goto IL_0162;
					case 3:
						try
						{
							num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_0115;
								case 1:
								{
									if (!enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
									spr_u1DBB.ᜄ(sprᠡ);
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_00D0;
									default:
										if (false)
										{
										}
										num = 3;
										continue;
									}
									break;
								}
								case 2:
									goto IL_00D0;
								}
								IL_00B6:
								num = 1;
								continue;
								goto IL_00B6;
								IL_00D0:
								num = 0;
							}
							IL_0115:
							goto IL_006F;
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
										goto IL_015F;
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
										goto IL_0161;
									}
									break;
								}
							}
							IL_015F:
							IL_0161:;
						}
						goto IL_0162;
					case 4:
						goto IL_006A;
					case 5:
						enumerator2 = this.ᜆ.GetEnumerator();
						num = 4;
						continue;
					}
					break;
					IL_006F:
					num = 0;
					continue;
					IL_0162:
					enumerator = this.ᜇ.GetEnumerator();
					if (true)
					{
					}
					num = 3;
				}
			}
			IL_006A:
			try
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 1:
					{
						if (!enumerator2.MoveNext())
						{
							num = 3;
							continue;
						}
						sprᠡ sprᠡ2 = (sprᠡ)enumerator2.Current;
						spr_u1DBB.ᜄ(sprᠡ2);
						num = 0;
						continue;
					}
					case 2:
						goto IL_01F4;
					case 3:
						num = 2;
						continue;
					}
					IL_01AF:
					num = 1;
					continue;
					goto IL_01AF;
				}
				IL_01F4:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable2 = enumerator2 as IDisposable;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_023C;
						case 1:
							disposable2.Dispose();
							num = 0;
							continue;
						case 2:
							if (disposable2 != null)
							{
								num = 1;
								continue;
							}
							goto IL_023E;
						}
						break;
					}
				}
				IL_023C:
				IL_023E:;
			}
			return spr_u1DBB;
		}
		}
	}

	// Token: 0x060058A6 RID: 22694 RVA: 0x004755AC File Offset: 0x004745AC
	internal override string ᜋ()
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			int num2 = 9;
			string text;
			for (;;)
			{
				StringBuilder stringBuilder;
				ArrayList arrayList;
				int num5;
				int num6;
				switch (num2)
				{
				case 0:
					return text;
				case 1:
					if (this.ᜅ)
					{
						num2 = 16;
						continue;
					}
					goto IL_00E3;
				case 2:
					goto IL_00E3;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01FE;
					}
					if (false)
					{
					}
					num2 = 1;
					continue;
				case 4:
					goto IL_010B;
				case 5:
					goto IL_024F;
				case 6:
					stringBuilder.Append(PdfNamedAction.b("鮐", num));
					text = stringBuilder.ToString();
					num2 = 21;
					continue;
				case 7:
					goto IL_01FE;
				case 8:
					goto IL_010B;
				case 10:
					goto IL_0279;
				case 11:
					goto IL_00B4;
				case 12:
					goto IL_01FE;
				case 13:
				{
					int num3;
					if (num3 >= this.ᜇ.ᜌ())
					{
						num2 = 2;
						continue;
					}
					arrayList.Add(this.ᜇ.ᜀ(num3));
					num3++;
					num2 = 7;
					continue;
				}
				case 14:
					goto IL_024F;
				case 15:
					goto IL_00B4;
				case 16:
				{
					int num3 = 0;
					num2 = 12;
					continue;
				}
				case 17:
					text = base.ᜋ();
					num2 = 0;
					continue;
				case 18:
				{
					int num4;
					if (num4 >= this.ᜆ.ᜌ())
					{
						num2 = 10;
						continue;
					}
					arrayList.Add(this.ᜆ.ᜀ(num4));
					num4++;
					num2 = 11;
					continue;
				}
				case 19:
					if (num5 >= base.ᜌ())
					{
						num2 = 3;
						continue;
					}
					arrayList.Add(base.ᜀ(num5));
					num5++;
					num2 = 4;
					continue;
				case 20:
					if (this.ᜄ)
					{
						num2 = 23;
						continue;
					}
					goto IL_0279;
				case 21:
					return text;
				case 22:
					if (num6 >= arrayList.Count)
					{
						num2 = 6;
						continue;
					}
					stringBuilder.Append(((sprἂ)arrayList[num6]).ᜋ());
					num6++;
					num2 = 5;
					continue;
				case 23:
				{
					int num4 = 0;
					num2 = 15;
					continue;
				}
				}
				if (true)
				{
				}
				if (!(this.ᜅ | this.ᜄ))
				{
					num2 = 17;
					continue;
				}
				arrayList = new ArrayList();
				num5 = 0;
				num2 = 8;
				continue;
				IL_00B4:
				num2 = 18;
				continue;
				IL_00E3:
				num2 = 20;
				continue;
				IL_010B:
				num2 = 19;
				continue;
				IL_01FE:
				num2 = 13;
				continue;
				IL_024F:
				num2 = 22;
				continue;
				IL_0279:
				spr\u1AFD.ᜁ(arrayList);
				stringBuilder = new StringBuilder();
				num6 = 0;
				num2 = 14;
			}
			return text;
		}
		}
	}

	// Token: 0x060058A7 RID: 22695 RVA: 0x004758E0 File Offset: 0x004748E0
	internal override Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle ᜈ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_006A;
			case 2:
				for (;;)
				{
					this.ᜀ();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_005C;
					}
				}
				IL_005C:
				if (false)
				{
				}
				num = 1;
				continue;
			}
			if (true)
			{
			}
			if (this.ᜉ != Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle.Undefined)
			{
				break;
			}
			num = 2;
		}
		IL_006A:
		return this.ᜉ;
	}

	// Token: 0x060058A8 RID: 22696 RVA: 0x00475960 File Offset: 0x00474960
	internal override PointF ᜂ()
	{
		int num = 6;
		int num2 = 1;
		PointF pointF;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				pointF = this.ᜇ.ᜀ(0).ᜂ();
				num2 = 5;
				continue;
			case 2:
				goto IL_00BE;
			case 3:
				return pointF;
			case 4:
				goto IL_0105;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0105;
				default:
					goto IL_00FD;
				}
				break;
			case 6:
				if (this.ᜅ)
				{
					num2 = 0;
					continue;
				}
				if (true)
				{
				}
				num2 = 7;
				continue;
			case 7:
				if (this.ᜄ)
				{
					num2 = 4;
					continue;
				}
				goto IL_004F;
			case 8:
				num2 = 6;
				continue;
			}
			if (base.ᜌ() == 0)
			{
				num2 = 8;
				continue;
			}
			pointF = base.ᜂ();
			num2 = 2;
			continue;
			IL_0105:
			pointF = this.ᜆ.ᜀ(0).ᜂ();
			num2 = 3;
		}
		IL_004F:
		base.ᜌ();
		throw new InvalidOperationException(PdfNamedAction.b("ꒃ튅\ued87\uf289\uf88b꺍ﲏﮑ望\uf395뢗\uf399\uef9b뺝얟쾡풣튥톧蒩", num));
		IL_00BE:
		return pointF;
		IL_00FD:
		if (false)
		{
		}
		return pointF;
	}

	// Token: 0x060058A9 RID: 22697 RVA: 0x00475A94 File Offset: 0x00474A94
	internal override void ᜀ(PointF A_0)
	{
		PointF pointF;
		for (;;)
		{
			pointF = new PointF(A_0.X - base.ᜂ().X, A_0.Y - base.ᜂ().Y);
			base.ᜁ(pointF);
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
						goto IL_00F2;
					default:
						if (false)
						{
						}
						this.ᜆ.ᜁ(pointF);
						num = 4;
						continue;
					}
					break;
				case 1:
					if (this.ᜄ)
					{
						num = 0;
						continue;
					}
					goto IL_00F4;
				case 2:
					if (this.ᜅ)
					{
						num = 5;
						continue;
					}
					goto IL_009F;
				case 3:
					goto IL_00F2;
				case 4:
					goto IL_009D;
				case 5:
					if (true)
					{
					}
					this.ᜇ.ᜁ(pointF);
					num = 3;
					continue;
				}
				break;
				IL_009F:
				num = 1;
				continue;
				IL_00F2:
				goto IL_009F;
			}
		}
		IL_009D:
		IL_00F4:
		this.ᜈ.X = this.ᜈ.X + pointF.X;
		this.ᜈ.Y = this.ᜈ.Y + pointF.Y;
	}

	// Token: 0x060058AA RID: 22698 RVA: 0x00475BC8 File Offset: 0x00474BC8
	internal new bool ᜇ()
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

	// Token: 0x060058AB RID: 22699 RVA: 0x00475C0C File Offset: 0x00474C0C
	internal bool ᜃ()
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
		return this.ᜄ;
	}

	// Token: 0x060058AC RID: 22700 RVA: 0x00475C50 File Offset: 0x00474C50
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u24C1()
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
		spr\u24C1.ᜊ = 0.7f;
		spr\u24C1.ᜋ = spr\u1D31.ᜀ();
	}

	// Token: 0x04003E70 RID: 15984
	private new const int ᜀ = 3;

	// Token: 0x04003E71 RID: 15985
	private new const int ᜁ = 0;

	// Token: 0x04003E72 RID: 15986
	private new const int ᜂ = 1;

	// Token: 0x04003E73 RID: 15987
	private new const int ᜃ = 2;

	// Token: 0x04003E74 RID: 15988
	private new bool ᜄ;

	// Token: 0x04003E75 RID: 15989
	private new bool ᜅ;

	// Token: 0x04003E76 RID: 15990
	private new sprώ ᜆ;

	// Token: 0x04003E77 RID: 15991
	private new sprώ ᜇ;

	// Token: 0x04003E78 RID: 15992
	private new RectangleF ᜈ;

	// Token: 0x04003E79 RID: 15993
	private Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle ᜉ;

	// Token: 0x04003E7A RID: 15994
	internal static readonly float ᜊ;

	// Token: 0x04003E7B RID: 15995
	private static readonly IComparer ᜋ;
}
