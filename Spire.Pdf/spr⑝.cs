using System;
using System.Collections.Generic;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.PdfElement;

// Token: 0x02000C31 RID: 3121
internal class spr\u245D
{
	// Token: 0x060060A7 RID: 24743 RVA: 0x004CC388 File Offset: 0x004CB388
	public spr\u245D(byte[] A_0)
	{
		this.ᜀ = new sprᢓ(A_0);
		this.ᜃ = this.ᜀ.ᜏ();
		this.ᜄ = new spr\u173E();
	}

	// Token: 0x060060A8 RID: 24744 RVA: 0x004CC3D0 File Offset: 0x004CB3D0
	private void ᜅ()
	{
		char c;
		char c2;
		for (;;)
		{
			for (;;)
			{
				c = this.ᜀ.\u1712();
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 1:
						c2 = this.ᜀ.\u1712();
						num = 3;
						continue;
					case 2:
						goto IL_0113;
					case 3:
						if (c2 != 'I')
						{
							this.ᜁ.Add(c.ToString());
							this.ᜁ.Add(c2.ToString());
							num = 0;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_007F;
						default:
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					case 4:
						if (c == 'E')
						{
							if (true)
							{
							}
							num = 1;
							continue;
						}
						this.ᜁ.Add(c.ToString());
						num = 5;
						continue;
					}
					break;
				}
			}
		}
		IL_007F:
		this.ᜃ.Length = 0;
		this.ᜃ.Append(c);
		this.ᜃ.Append(c2);
		this.ᜃ();
		this.ᜁ.Clear();
		c2 = this.ᜀ.\u1712();
		return;
		IL_0113:
		goto IL_007F;
	}

	// Token: 0x060060A9 RID: 24745 RVA: 0x004CC518 File Offset: 0x004CB518
	private byte[] ᜄ()
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			List<byte> list;
			for (;;)
			{
				list = new List<byte>();
				int num2 = -1;
				int num3 = 31;
				for (;;)
				{
					bool flag;
					char c;
					char c2;
					int num4;
					int num5;
					switch (num3)
					{
					case 0:
						goto IL_02E8;
					case 1:
						goto IL_01DF;
					case 2:
						flag = false;
						num3 = 8;
						continue;
					case 3:
						goto IL_00BC;
					case 4:
						this.ᜃ.Length = 0;
						this.ᜃ.Append(c);
						this.ᜃ.Append(c2);
						c2 = this.ᜀ.\u1712();
						num3 = 27;
						continue;
					case 5:
						if (Array.IndexOf<string>(spr\u245D.ᜅ, this.ᜀ.ᜏ().ToString()) < 0)
						{
							num3 = 2;
							continue;
						}
						goto IL_03D9;
					case 6:
						goto IL_01DF;
					case 7:
						if (num4 < num2)
						{
							num3 = 25;
							continue;
						}
						goto IL_00BC;
					case 8:
						goto IL_00BC;
					case 9:
						goto IL_01AD;
					case 10:
						goto IL_02E8;
					case 11:
						if (string.IsNullOrEmpty(this.ᜂ))
						{
							num3 = 14;
							continue;
						}
						goto IL_0254;
					case 12:
						if (c == 'E')
						{
							num3 = 22;
							continue;
						}
						list.Add((byte)c);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_021D;
						default:
							if (false)
							{
							}
							num3 = 0;
							continue;
						}
						break;
					case 13:
						goto IL_02E8;
					case 14:
						this.ᜂ = Encoding.ASCII.GetString(this.ᜀ.ᜍ());
						num2 = this.ᜂ.LastIndexOf(PdfNamedAction.b("쾉얋", num));
						num3 = 20;
						continue;
					case 15:
						if (num4 < num2)
						{
							num3 = 29;
							continue;
						}
						goto IL_00BC;
					case 16:
						goto IL_00BC;
					case 17:
					{
						TokenType tokenType;
						if (tokenType == TokenType.None)
						{
							num3 = 18;
							continue;
						}
						num3 = 26;
						continue;
					}
					case 18:
						flag = false;
						num3 = 16;
						continue;
					case 19:
						num3 = 5;
						continue;
					case 20:
						goto IL_0254;
					case 21:
						if (flag)
						{
							num3 = 4;
							continue;
						}
						list.Add((byte)c);
						list.Add((byte)c2);
						goto IL_021D;
					case 22:
						c2 = this.ᜀ.\u1712();
						num3 = 28;
						continue;
					case 23:
						num3 = 11;
						continue;
					case 24:
					{
						int num6;
						if (num5 >= num6)
						{
							if (true)
							{
							}
							num3 = 3;
							continue;
						}
						TokenType tokenType = this.ᜂ();
						num3 = 7;
						continue;
					}
					case 25:
						num3 = 17;
						continue;
					case 26:
					{
						TokenType tokenType;
						if (tokenType == TokenType.Operator)
						{
							num3 = 19;
							continue;
						}
						goto IL_03D9;
					}
					case 27:
						if (spr\u1AFE.ᜀ((int)list[list.Count - 1]))
						{
							num3 = 30;
							continue;
						}
						goto IL_029F;
					case 28:
						if (c2 == 'I')
						{
							num3 = 23;
							continue;
						}
						list.Add((byte)c);
						list.Add((byte)c2);
						num3 = 13;
						continue;
					case 29:
					{
						int num6 = 3;
						num5 = 0;
						num3 = 6;
						continue;
					}
					case 30:
						list.RemoveAt(list.Count - 1);
						num3 = 9;
						continue;
					case 31:
						goto IL_02E8;
					}
					break;
					IL_00BC:
					this.ᜀ.ᜃ(c2);
					char c3;
					this.ᜀ.ᜄ(c3);
					this.ᜀ.ᜀ(num4);
					num3 = 21;
					continue;
					IL_01DF:
					num3 = 24;
					continue;
					IL_021D:
					num3 = 10;
					continue;
					IL_0254:
					c3 = this.ᜀ.ᜌ();
					flag = true;
					num4 = this.ᜀ.ᜎ();
					this.ᜀ.\u1712();
					num3 = 15;
					continue;
					IL_02E8:
					c = this.ᜀ.\u1712();
					num3 = 12;
					continue;
					IL_03D9:
					num5++;
					num3 = 1;
				}
			}
			IL_01AD:
			IL_029F:
			return list.ToArray();
		}
		}
	}

	// Token: 0x060060AA RID: 24746 RVA: 0x004CC98C File Offset: 0x004CB98C
	private void ᜃ()
	{
		int num = 1;
		string text = this.ᜃ.ToString();
		if (Array.IndexOf<string>(spr\u245D.ᜅ, text) < 0)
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
				break;
			}
			if (true)
			{
			}
			throw new InvalidOperationException(PdfNamedAction.b("⩾\uef80\ue882\ueb84\ue886ﺈ\ue58a권삎\ue190\uf692\ue794\uf696\ued98\uf49a\uef9c", num));
		}
		spr\u17F6 spr_u17F = new spr\u17F6(text, this.ᜁ.ToArray());
		this.ᜄ.ᜀ(spr_u17F);
	}

	// Token: 0x060060AB RID: 24747 RVA: 0x004CCA20 File Offset: 0x004CBA20
	private void ᜀ(string A_0, sprᩏ A_1)
	{
		int num = 10;
		if (Array.IndexOf<string>(spr\u245D.ᜅ, A_0) < 0)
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
				break;
			}
			if (true)
			{
			}
			throw new InvalidOperationException(PdfNamedAction.b("\udd87\ue489\ue78b\ue08dﾏ\ue591望뚕힗\uea99鍊\uec9d솟횡쮣풥", num));
		}
		spr\u17F6 spr_u17F = new spr\u17F6(A_0, this.ᜁ.ToArray(), A_1);
		this.ᜄ.ᜀ(spr_u17F);
	}

	// Token: 0x060060AC RID: 24748 RVA: 0x004CCAAC File Offset: 0x004CBAAC
	private TokenType ᜂ()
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
		return this.ᜀ.ᜋ();
	}

	// Token: 0x060060AD RID: 24749 RVA: 0x004CCAF4 File Offset: 0x004CBAF4
	private void ᜀ(TokenType A_0)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 2:
				{
					TokenType tokenType;
					if ((tokenType = this.ᜂ()) == TokenType.Eof)
					{
						num2 = 0;
						continue;
					}
					try
					{
						num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_02C7;
							case 1:
								num2 = 6;
								continue;
							case 3:
							{
								TokenType tokenType2;
								switch (tokenType2)
								{
								case TokenType.Comment:
								case TokenType.BeginArray:
									num2 = 10;
									continue;
								case TokenType.Integer:
									this.ᜁ.Add(this.ᜃ.ToString());
									num2 = 8;
									continue;
								case TokenType.Real:
									this.ᜁ.Add(this.ᜃ.ToString());
									num2 = 17;
									continue;
								case TokenType.String:
								case TokenType.HexString:
								case TokenType.UnicodeString:
								case TokenType.UnicodeHexString:
									this.ᜁ.Add(this.ᜃ.ToString());
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										if (false)
										{
										}
										num2 = 13;
										continue;
									}
									break;
								case TokenType.Name:
									this.ᜁ.Add(this.ᜃ.ToString());
									break;
								case TokenType.Operator:
								{
									string text = this.ᜃ.ToString();
									num2 = 16;
									continue;
								}
								case TokenType.EndArray:
									goto IL_0186;
								default:
									num2 = 14;
									continue;
								}
								num2 = 0;
								continue;
							}
							case 4:
								this.ᜃ();
								this.ᜁ.Clear();
								this.ᜅ();
								num2 = 11;
								continue;
							case 5:
								goto IL_0230;
							case 6:
								goto IL_0268;
							case 7:
								goto IL_032B;
							case 8:
								goto IL_0257;
							case 9:
							{
								string text;
								if (text == PdfNamedAction.b("임캆", num))
								{
									num2 = 18;
									continue;
								}
								this.ᜃ();
								this.ᜁ.Clear();
								num2 = 7;
								continue;
							}
							case 10:
								goto IL_01E9;
							case 11:
								goto IL_0181;
							case 12:
								num2 = 5;
								continue;
							case 13:
								goto IL_01D8;
							case 14:
								num2 = 12;
								continue;
							case 15:
								goto IL_0106;
							case 16:
							{
								string text;
								if (text == PdfNamedAction.b("첄쎆", num))
								{
									num2 = 4;
									continue;
								}
								num2 = 9;
								continue;
							}
							case 17:
								goto IL_02A0;
							case 18:
							{
								string text;
								this.ᜀ(text, this.ᜀ());
								this.ᜁ.Clear();
								num2 = 15;
								continue;
							}
							}
							if (tokenType == A_0)
							{
								num2 = 1;
							}
							else
							{
								TokenType tokenType2 = tokenType;
								num2 = 3;
							}
						}
						IL_0106:
						IL_0181:
						goto IL_0042;
						IL_0186:
						throw new InvalidOperationException(PdfNamedAction.b("삄\uf586ﮈ\ue48aﾌ꾎\ue690ﮒﲔﮖﲘ뮚\ued9cﺞ펠킢첤즦캨讪캬삮\udfb0잲킴\ud9b6춸", num));
						IL_01D8:
						IL_01E9:
						IL_0230:
						IL_0257:
						goto IL_0042;
						IL_0268:
						return;
						IL_02A0:
						IL_02C7:
						IL_032B:
						goto IL_0042;
					}
					catch (Exception ex)
					{
						string message = ex.Message;
						goto IL_0042;
					}
					return;
				}
				}
				goto IL_0035;
				IL_0042:
				num2 = 2;
				continue;
				IL_0035:
				if (true)
				{
				}
				goto IL_0042;
			}
			return;
		}
		}
	}

	// Token: 0x060060AE RID: 24750 RVA: 0x004CCE5C File Offset: 0x004CBE5C
	private TokenType ᜁ()
	{
		int num = 1;
		TokenType tokenType;
		for (;;)
		{
			tokenType = this.ᜂ();
			TokenType tokenType2 = tokenType;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00E6;
				case 1:
					switch (tokenType2)
					{
					case TokenType.Comment:
					case TokenType.BeginArray:
						return tokenType;
					case TokenType.Integer:
						this.ᜁ.Add(this.ᜃ.ToString());
						num2 = 0;
						continue;
					case TokenType.Real:
						this.ᜁ.Add(this.ᜃ.ToString());
						num2 = 6;
						continue;
					case TokenType.String:
					case TokenType.HexString:
					case TokenType.UnicodeString:
					case TokenType.UnicodeHexString:
						this.ᜁ.Add(this.ᜃ.ToString());
						num2 = 4;
						continue;
					case TokenType.Name:
						goto IL_007F;
					case TokenType.Operator:
						this.ᜁ.Add(this.ᜃ.ToString());
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return tokenType;
						default:
							if (false)
							{
							}
							num2 = 5;
							continue;
						}
						break;
					case TokenType.EndArray:
						goto IL_00EB;
					default:
						num2 = 3;
						continue;
					}
					break;
				case 2:
					return tokenType;
				case 3:
					num2 = 2;
					continue;
				case 4:
					goto IL_00C0;
				case 5:
					return tokenType;
				case 6:
					return tokenType;
				}
				break;
			}
		}
		IL_007F:
		if (true)
		{
		}
		this.ᜁ.Add(this.ᜃ.ToString());
		return tokenType;
		IL_00C0:
		IL_00E6:
		return tokenType;
		IL_00EB:
		throw new InvalidOperationException(PdfNamedAction.b("㩾\uf380\uf182\uea84\uf586ꦈﲊ\ue58c\ue68e\ufd90\uf692떔\ue796\uf898\ue99a\uee9c\uf69e쾠쒢薤쒦욨얪\ud9ac쪮\udfb0잲", num));
	}

	// Token: 0x060060AF RID: 24751 RVA: 0x004CCFE8 File Offset: 0x004CBFE8
	private sprᩏ ᜀ()
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			spr\u1C3E spr_u1C3E;
			for (;;)
			{
				spr_u1C3E = new sprᩏ();
				int num2 = 33;
				for (;;)
				{
					sprᡧ sprᡧ;
					string text;
					TokenType tokenType;
					TokenType tokenType2;
					byte[] array;
					double[] array2;
					switch (num2)
					{
					case 0:
					{
						bool flag;
						if (bool.TryParse(sprᡧ.ᜋ(), out flag))
						{
							num2 = 44;
							continue;
						}
						goto IL_071B;
					}
					case 1:
						text = PdfNamedAction.b("춄\ue286\ue088\uec8a\ue58cﮎ", num);
						num2 = 3;
						continue;
					case 2:
						goto IL_074A;
					case 3:
						goto IL_0146;
					case 4:
						text = PdfNamedAction.b("솄\ue286\uea88\ue48a\ue98c\uea8e손\uf292\ue794殺\uea98", num);
						num2 = 16;
						continue;
					case 5:
						spr_u1C3E.ᜀ(text, int.Parse(this.ᜁ[0]));
						num2 = 38;
						continue;
					case 6:
						if (text.Equals(PdfNamedAction.b("첄", num)))
						{
							num2 = 15;
							continue;
						}
						goto IL_0146;
					case 7:
						goto IL_02FD;
					case 8:
						spr_u1C3E.ᜂ(text, this.ᜁ[0]);
						num2 = 39;
						continue;
					case 9:
						if (tokenType == TokenType.Integer)
						{
							num2 = 5;
							continue;
						}
						num2 = 26;
						continue;
					case 10:
						if (!text.Equals(PdfNamedAction.b("춄", num)))
						{
							num2 = 11;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0521;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					case 11:
						if (text.Equals(PdfNamedAction.b("첄쪆", num)))
						{
							num2 = 49;
							continue;
						}
						num2 = 43;
						continue;
					case 12:
						num2 = 56;
						continue;
					case 13:
						goto IL_0443;
					case 14:
						if (tokenType2 == TokenType.Operator)
						{
							num2 = 12;
							continue;
						}
						goto IL_074A;
					case 15:
						text = PdfNamedAction.b("첄\ue986ﶈ\uee8aﾌﾎﺐﾒ\uf494\ue396ﲘ", num);
						num2 = 41;
						continue;
					case 16:
						if (true)
						{
						}
						goto IL_0146;
					case 17:
						spr_u1C3E.ᜀ(text, float.Parse(this.ᜁ[0]));
						num2 = 13;
						continue;
					case 18:
						text = PdfNamedAction.b("솄\ue286\uea88\ue48a\ue98c\uea8e", num);
						num2 = 27;
						continue;
					case 19:
						if (sprᡧ != null)
						{
							num2 = 22;
							continue;
						}
						goto IL_071B;
					case 20:
						goto IL_0146;
					case 21:
						num2 = 29;
						continue;
					case 22:
						num2 = 0;
						continue;
					case 23:
						if (array.Length > 0)
						{
							num2 = 31;
							continue;
						}
						goto IL_07F1;
					case 24:
						goto IL_0443;
					case 25:
					{
						spr\u23E2 spr_u23E;
						if (spr_u23E != null)
						{
							num2 = 21;
							continue;
						}
						goto IL_0227;
					}
					case 26:
						if (tokenType == TokenType.Real)
						{
							num2 = 17;
							continue;
						}
						spr_u1C3E.ᜂ(text, this.ᜁ[0]);
						num2 = 24;
						continue;
					case 27:
						goto IL_0146;
					case 28:
						if (text.Equals(PdfNamedAction.b("솄힆", num)))
						{
							num2 = 4;
							continue;
						}
						num2 = 32;
						continue;
					case 29:
					{
						spr\u23E2 spr_u23E;
						if (spr_u23E is spr\u2077)
						{
							num2 = 46;
							continue;
						}
						goto IL_0227;
					}
					case 30:
						goto IL_0146;
					case 31:
						(spr_u1C3E as sprᩏ).ᜀ(array);
						num2 = 7;
						continue;
					case 32:
						if (text.Equals(PdfNamedAction.b("쎄", num)))
						{
							num2 = 57;
							continue;
						}
						num2 = 10;
						continue;
					case 33:
						goto IL_0338;
					case 34:
						text = PdfNamedAction.b("튄\uee86\ued88ﾊ\ue58c", num);
						num2 = 52;
						continue;
					case 35:
						if (text.Equals(PdfNamedAction.b("임힆쪈", num)))
						{
							num2 = 54;
							continue;
						}
						num2 = 37;
						continue;
					case 36:
						goto IL_0146;
					case 37:
						if (text.Equals(PdfNamedAction.b("욄풆", num)))
						{
							num2 = 48;
							continue;
						}
						num2 = 42;
						continue;
					case 38:
						goto IL_0443;
					case 39:
						goto IL_0443;
					case 40:
						if (this.ᜁ.Count > 0)
						{
							num2 = 55;
							continue;
						}
						goto IL_0443;
					case 41:
						goto IL_0146;
					case 42:
						if (text.Equals(PdfNamedAction.b("솄", num)))
						{
							num2 = 18;
							continue;
						}
						num2 = 28;
						continue;
					case 43:
						if (text.Equals(PdfNamedAction.b("튄", num)))
						{
							num2 = 34;
							continue;
						}
						num2 = 6;
						continue;
					case 44:
					{
						array2 = new double[] { 0.0, 1.0 };
						spr\u23E2 spr_u23E = spr_u1C3E.ᜈ(PdfNamedAction.b("솄\ue286\uea88\ue48a\ue98c\uea8e", num));
						num2 = 25;
						continue;
					}
					case 45:
						goto IL_071B;
					case 46:
					{
						spr\u23E2 spr_u23E;
						array2[0] = (double)((spr_u23E as spr\u2077).ᜂ(0) as spr\u22BC).ᜂ();
						array2[1] = (double)((spr_u23E as spr\u2077).ᜂ(1) as spr\u22BC).ᜂ();
						num2 = 53;
						continue;
					}
					case 47:
						if (tokenType == TokenType.String)
						{
							num2 = 8;
							continue;
						}
						num2 = 9;
						continue;
					case 48:
						text = PdfNamedAction.b("욄\ue886\ue588\ue48aﾌ\udc8e\ue190\uf292\uf694\uf296", num);
						num2 = 36;
						continue;
					case 49:
						text = PdfNamedAction.b("첄\uea86\ue888\uec8a\ue88c슎\uf090\ue092ﺔ", num);
						num2 = 30;
						continue;
					case 50:
						goto IL_0146;
					case 51:
						goto IL_0338;
					case 52:
						goto IL_0146;
					case 53:
						goto IL_0227;
					case 54:
						text = PdfNamedAction.b("임\uee86ﶈ\uf88a\udd8c\uea8e\ue390킒杖殺\ue998\uf49a\uf39c爵쾠힢", num);
						num2 = 20;
						continue;
					case 55:
						num2 = 47;
						continue;
					case 56:
						if (!this.ᜃ.ToString().Equals(PdfNamedAction.b("첄쎆", num)))
						{
							num2 = 2;
							continue;
						}
						goto IL_0521;
					case 57:
						text = PdfNamedAction.b("쎄\uee86\ue588ﾊ\ue88cﶎ", num);
						num2 = 50;
						continue;
					}
					break;
					IL_0146:
					tokenType = this.ᜁ();
					num2 = 40;
					continue;
					IL_0227:
					spr\u2077 spr_u = new spr\u2077(array2);
					spr_u1C3E.ᜀ(PdfNamedAction.b("솄\ue286\uea88\ue48a\ue98c\uea8e", num), new spr\u23E2[] { spr_u });
					num2 = 45;
					continue;
					IL_0338:
					tokenType2 = this.ᜂ();
					num2 = 14;
					continue;
					IL_0443:
					this.ᜁ.Clear();
					num2 = 51;
					continue;
					IL_0521:
					sprᡧ = spr_u1C3E.ᜉ(PdfNamedAction.b("첄\uea86\ue888\uec8a\ue88c슎\uf090\ue092ﺔ", num));
					num2 = 19;
					continue;
					IL_071B:
					array = this.ᜄ();
					num2 = 23;
					continue;
					IL_074A:
					text = this.ᜃ.ToString().Replace(PdfNamedAction.b("ꪄ", num), string.Empty);
					num2 = 35;
				}
			}
			IL_02FD:
			IL_07F1:
			return spr_u1C3E as sprᩏ;
		}
		}
	}

	// Token: 0x060060B0 RID: 24752 RVA: 0x004CD7EC File Offset: 0x004CC7EC
	public spr\u173E ᜆ()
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
		this.ᜀ(TokenType.Eof);
		this.ᜂ = "";
		return this.ᜄ;
	}

	// Token: 0x060060B1 RID: 24753 RVA: 0x004CD840 File Offset: 0x004CC840
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u245D()
	{
		int num = 10;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		spr\u245D.ᜅ = new string[]
		{
			PdfNamedAction.b("\uea87", num),
			PdfNamedAction.b("쪇", num),
			PdfNamedAction.b("\uea87\uf289", num),
			PdfNamedAction.b("쪇\uf289", num),
			PdfNamedAction.b("쪇캉쾋", num),
			PdfNamedAction.b("쪇쎉", num),
			PdfNamedAction.b("쪇잉쾋", num),
			PdfNamedAction.b("쪇\ude89", num),
			PdfNamedAction.b("쪇튉", num),
			PdfNamedAction.b("\ueb87", num),
			PdfNamedAction.b("\ueb87\ue789", num),
			PdfNamedAction.b("쮇\ud989", num),
			PdfNamedAction.b("\ueb87黎", num),
			PdfNamedAction.b("\uec87", num),
			PdfNamedAction.b("\uec87몉", num),
			PdfNamedAction.b("\uec87뮉", num),
			PdfNamedAction.b("첇\ue589", num),
			PdfNamedAction.b("첇\uda89", num),
			PdfNamedAction.b("춇쎉", num),
			PdfNamedAction.b("춇잉쾋", num),
			PdfNamedAction.b("춇\ude89", num),
			PdfNamedAction.b("춇튉", num),
			PdfNamedAction.b("\uee87", num),
			PdfNamedAction.b("캇", num),
			PdfNamedAction.b("\uee87\uf289", num),
			PdfNamedAction.b("쾇", num),
			PdfNamedAction.b("\uef87", num),
			PdfNamedAction.b("\uef87黎", num),
			PdfNamedAction.b("\ue087", num),
			PdfNamedAction.b("\ue187", num),
			PdfNamedAction.b("솇캉", num),
			PdfNamedAction.b("\ue287", num),
			PdfNamedAction.b("슇", num),
			PdfNamedAction.b("쎇", num),
			PdfNamedAction.b("\ue387", num),
			PdfNamedAction.b("\ue487", num),
			PdfNamedAction.b("\ue587", num),
			PdfNamedAction.b("얇", num),
			PdfNamedAction.b("얇\uda89", num),
			PdfNamedAction.b("\ue687", num),
			PdfNamedAction.b("驪", num),
			PdfNamedAction.b("\ud987", num),
			PdfNamedAction.b("慎\uef89", num),
			PdfNamedAction.b("\uda87춉", num),
			PdfNamedAction.b("慎\ued89", num),
			PdfNamedAction.b("慎\ue389", num),
			PdfNamedAction.b("ﮇ", num),
			PdfNamedAction.b("\udb87", num),
			PdfNamedAction.b("\udb87즉", num),
			PdfNamedAction.b("ﮇ\ue989", num),
			PdfNamedAction.b("\udb87즉슋", num),
			PdfNamedAction.b("ﮇ\ue989\ue28b", num),
			PdfNamedAction.b("ﮇ\ue289", num),
			PdfNamedAction.b("\uee87ꂉ", num),
			PdfNamedAction.b("\udc87\uf289", num),
			PdfNamedAction.b("\udc87\ue989", num),
			PdfNamedAction.b("\udc87\uee89", num),
			PdfNamedAction.b("\udc87캉", num),
			PdfNamedAction.b("\udc87\uec89", num),
			PdfNamedAction.b("\udc87\ue089", num),
			PdfNamedAction.b("\udc87삉", num),
			PdfNamedAction.b("\udc87욉", num),
			PdfNamedAction.b("\udc87\ue789", num),
			PdfNamedAction.b("\udc87\uf889", num),
			PdfNamedAction.b("\udc87黎", num),
			PdfNamedAction.b("\udc87ﶉ", num),
			PdfNamedAction.b("\udc87\uf089", num),
			PdfNamedAction.b("ﺇ", num),
			PdfNamedAction.b("ﾇ", num),
			PdfNamedAction.b("\udf87", num),
			PdfNamedAction.b("\udf87ꂉ", num),
			PdfNamedAction.b("\udf87\uf289", num),
			PdfNamedAction.b("\uf187", num),
			PdfNamedAction.b("\udc87ꂉ", num),
			PdfNamedAction.b("\uea87ꂉ", num),
			PdfNamedAction.b("쪇ꂉ", num),
			PdfNamedAction.b("꾇", num),
			PdfNamedAction.b("ꪇ", num),
			PdfNamedAction.b("ﲇ\uf889曆\ueb8d", num)
		};
	}

	// Token: 0x04004323 RID: 17187
	private sprᢓ ᜀ;

	// Token: 0x04004324 RID: 17188
	private List<string> ᜁ = new List<string>();

	// Token: 0x04004325 RID: 17189
	private string ᜂ;

	// Token: 0x04004326 RID: 17190
	private StringBuilder ᜃ;

	// Token: 0x04004327 RID: 17191
	private spr\u173E ᜄ;

	// Token: 0x04004328 RID: 17192
	private static string[] ᜅ;
}
