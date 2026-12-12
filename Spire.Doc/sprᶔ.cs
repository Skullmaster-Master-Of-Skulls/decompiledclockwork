using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Xml;
using Spire.CompoundFile.Doc;
using Spire.Doc.Fields.Shape;
using Spire.Pdf.General.Paper.Base;

// Token: 0x02000412 RID: 1042
internal class sprᶔ
{
	// Token: 0x060039E1 RID: 14817 RVA: 0x0035CDC0 File Offset: 0x0035BDC0
	private sprᶔ(sprά A_0)
	{
		this.ᜂ = A_0;
	}

	// Token: 0x060039E2 RID: 14818 RVA: 0x0035CDDC File Offset: 0x0035BDDC
	internal static void ᜀ(Stream A_0, spr\u2281 A_1, DigitalSignatures A_2, sprά A_3)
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
		sprᶔ sprᶔ = new sprᶔ(A_3);
		sprᶔ.ᜀ(A_0, A_1, A_2);
	}

	// Token: 0x060039E3 RID: 14819 RVA: 0x0035CE28 File Offset: 0x0035BE28
	private void ᜀ(Stream A_0, spr\u2281 A_1, DigitalSignatures A_2)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0181;
				case 1:
				{
					int num3;
					bool flag = sprᶔ.ᜀ(A_0, num3++);
					A_2.ᜀ(this.ᜀ(A_1, flag));
					num2 = 10;
					continue;
				}
				case 2:
					return;
				case 3:
				{
					if (this.ᜁ.ᜟ() == ClipboardData.b("≰\u1a72ቴ\u1976ᡸ\u0f7aࡼൾ\ue480", num))
					{
						goto IL_0102;
					}
					int num3 = 0;
					num2 = 0;
					continue;
				}
				case 5:
					goto IL_010E;
				case 6:
					goto IL_0181;
				case 7:
				{
					if (true)
					{
					}
					string text;
					if ((text = this.ᜁ.ᜟ()) != null)
					{
						num2 = 8;
						continue;
					}
					goto IL_0113;
				}
				case 8:
					num2 = 11;
					continue;
				case 9:
					return;
				case 10:
					goto IL_0181;
				case 11:
				{
					string text;
					if (text == ClipboardData.b("≰\u1a72ቴ\u1976ᡸ\u0f7aࡼൾ\ue480", num))
					{
						num2 = 1;
						continue;
					}
					goto IL_0113;
				}
				case 12:
					if (!this.ᜁ.ᜃ(ClipboardData.b("ᕰᱲᙴɶᑸṺ፼\u0b7e검\uf082\uec84\ue086\ue788\uea8a歷搜\ue390\uf692\ue694", num)))
					{
						num2 = 9;
						continue;
					}
					num2 = 7;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				this.ᜁ = new spr\u20C4(A_0);
				num2 = 3;
				continue;
				IL_0102:
				num2 = 5;
				continue;
				IL_0113:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0102;
				default:
					if (false)
					{
					}
					this.ᜀ();
					num2 = 6;
					continue;
				}
				IL_0181:
				num2 = 12;
			}
			return;
			IL_010E:
			bool flag2 = sprᶔ.ᜀ(A_0, 0);
			A_2.ᜀ(this.ᜀ(A_1, flag2));
			return;
		}
		}
	}

	// Token: 0x060039E4 RID: 14820 RVA: 0x0035D018 File Offset: 0x0035C018
	private static bool ᜀ(Stream A_0, int A_1)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			long position;
			SignedXml signedXml;
			for (;;)
			{
				position = A_0.Position;
				A_0.Position = 0L;
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.PreserveWhitespace = true;
				xmlDocument.Load(A_0);
				XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName(ClipboardData.b("❳ήίᑹᵻ\u0a7d\uf57f\uf081\ue183", num));
				int num2 = 3;
				for (;;)
				{
					int num3;
					Reference reference;
					switch (num2)
					{
					case 0:
						return false;
					case 1:
						goto IL_00DB;
					case 2:
						if (num3 < signedXml.SignedInfo.References.Count)
						{
							num2 = 5;
							continue;
						}
						goto IL_01B2;
					case 3:
						if (elementsByTagName.Count <= 0)
						{
							num2 = 0;
							continue;
						}
						signedXml = new SignedXml();
						signedXml.LoadXml((XmlElement)elementsByTagName[A_1]);
						num3 = 0;
						num2 = 4;
						continue;
					case 4:
						goto IL_00DB;
					case 5:
						goto IL_0155;
					case 6:
						goto IL_00DB;
					case 7:
						if (!reference.Uri.StartsWith(ClipboardData.b("坳", num)))
						{
							num2 = 8;
							continue;
						}
						num3++;
						num2 = 6;
						continue;
					case 8:
						signedXml.SignedInfo.References.RemoveAt(num3);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0155;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					}
					break;
					IL_00DB:
					num2 = 2;
					continue;
					IL_0155:
					if (true)
					{
					}
					reference = (Reference)signedXml.SignedInfo.References[num3];
					num2 = 7;
				}
			}
			return false;
			IL_01B2:
			A_0.Position = position;
			return signedXml.CheckSignature();
		}
		}
	}

	// Token: 0x060039E5 RID: 14821 RVA: 0x0035D1E4 File Offset: 0x0035C1E4
	private DigitalSignature ᜀ(spr\u2281 A_0, bool A_1)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			bool flag2;
			for (;;)
			{
				this.ᜀ = new DigitalSignature(DigitalSignatureType.XmlDsig);
				this.ᜀ.SignedXmlResult = A_1;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0087;
					case 1:
						num2 = 15;
						continue;
					case 2:
						goto IL_0384;
					case 3:
					{
						string text;
						if (!(text == ClipboardData.b("⥥੧i५൭ѯ", num)))
						{
							num2 = 16;
							continue;
						}
						this.ᜉ();
						num2 = 7;
						continue;
					}
					case 4:
						try
						{
							num2 = 1;
							for (;;)
							{
								sprᣔ sprᣔ;
								IEnumerator enumerator;
								Stream stream;
								switch (num2)
								{
								case 0:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_01B8;
									default:
										if (false)
										{
										}
										if (sprᣔ.ᜂ())
										{
											num2 = 3;
											continue;
										}
										sprᣔ.ᜀ(A_1);
										num2 = 4;
										continue;
									}
									break;
								case 2:
									num2 = 6;
									continue;
								case 3:
									goto IL_01B8;
								case 5:
								{
									try
									{
										num2 = 1;
										for (;;)
										{
											switch (num2)
											{
											case 0:
												num2 = 2;
												continue;
											case 2:
												goto IL_0268;
											case 4:
											{
												if (!enumerator.MoveNext())
												{
													num2 = 0;
													continue;
												}
												spr\u233A spr_u233A = (spr\u233A)enumerator.Current;
												stream = spr_u233A.ᜁ(stream);
												num2 = 3;
												continue;
											}
											}
											IL_0220:
											num2 = 4;
											continue;
											goto IL_0220;
										}
										IL_0268:;
									}
									finally
									{
										for (;;)
										{
											IDisposable disposable = enumerator as IDisposable;
											num2 = 2;
											for (;;)
											{
												switch (num2)
												{
												case 0:
													disposable.Dispose();
													num2 = 1;
													continue;
												case 1:
													goto IL_02B0;
												case 2:
													if (disposable != null)
													{
														num2 = 0;
														continue;
													}
													goto IL_02B2;
												}
												break;
											}
										}
										IL_02B0:
										IL_02B2:;
									}
									stream.Position = 0L;
									SHA1 sha;
									string text2 = Convert.ToBase64String(sha.ComputeHash(stream));
									bool flag = text2 == sprᣔ.ᜃ();
									sprᣔ.ᜀ(flag);
									flag2 = flag2 && flag;
									num2 = 8;
									continue;
								}
								case 6:
									goto IL_0302;
								case 7:
								{
									IEnumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num2 = 2;
										continue;
									}
									sprᣔ = (sprᣔ)enumerator2.Current;
									num2 = 0;
									continue;
								}
								}
								goto IL_0147;
								IL_01B8:
								stream = A_0.ᜀ(sprᣔ);
								enumerator = sprᣔ.ᜅ().GetEnumerator();
								num2 = 5;
								continue;
								IL_01BA:
								num2 = 7;
								continue;
								IL_0147:
								goto IL_01BA;
							}
							IL_0302:
							goto IL_046E;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator2;
								IDisposable disposable2 = enumerator2 as IDisposable;
								num2 = 0;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										if (disposable2 != null)
										{
											num2 = 2;
											continue;
										}
										goto IL_034F;
									case 1:
										goto IL_034D;
									case 2:
										disposable2.Dispose();
										num2 = 1;
										continue;
									}
									break;
								}
							}
							IL_034D:
							IL_034F:;
						}
						goto IL_0350;
					case 5:
						goto IL_0087;
					case 6:
					{
						string text;
						if ((text = this.ᜁ.ᜟ()) != null)
						{
							num2 = 12;
							continue;
						}
						goto IL_0384;
					}
					case 7:
						if (true)
						{
						}
						goto IL_0087;
					case 8:
						num2 = 3;
						continue;
					case 9:
						goto IL_0087;
					case 10:
					{
						flag2 = A_1;
						SHA1 sha = new SHA1CryptoServiceProvider();
						IEnumerator enumerator2 = this.ᜀ.References.GetEnumerator();
						num2 = 4;
						continue;
					}
					case 11:
						if (!this.ᜁ.ᜃ(ClipboardData.b("㕥ŧ൩ɫ\u0f6dѯݱٳ፵", num)))
						{
							num2 = 10;
							continue;
						}
						num2 = 6;
						continue;
					case 12:
						goto IL_0350;
					case 13:
					{
						string text;
						if (!(text == ClipboardData.b("㕥ŧ൩ɫ୭ᑯ㭱\u1a73ၵ\u1777", num)))
						{
							num2 = 1;
							continue;
						}
						this.ᜆ();
						num2 = 14;
						continue;
					}
					case 14:
						goto IL_0087;
					case 15:
					{
						string text;
						if (!(text == ClipboardData.b("ⵥ൧፩╫mᙯᵱ", num)))
						{
							num2 = 8;
							continue;
						}
						this.ᜋ();
						num2 = 9;
						continue;
					}
					case 16:
						num2 = 2;
						continue;
					}
					break;
					IL_0087:
					num2 = 11;
					continue;
					IL_0350:
					num2 = 13;
					continue;
					IL_0384:
					this.ᜀ();
					num2 = 0;
				}
			}
			IL_046E:
			this.ᜀ.ᜂ(flag2);
			return this.ᜀ;
		}
		}
	}

	// Token: 0x060039E6 RID: 14822 RVA: 0x0035D6A8 File Offset: 0x0035C6A8
	private void ᜋ()
	{
		int num = 7;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				this.ᜊ();
				num2 = 8;
				continue;
			case 1:
				goto IL_00E4;
			case 2:
				if (!this.ᜁ.ᜃ(ClipboardData.b("♬੮ࡰ㩲᭴ᅶᙸ", num)))
				{
					num2 = 5;
					continue;
				}
				num2 = 6;
				continue;
			case 3:
			{
				string text;
				if (text == ClipboardData.b("㕬婮䅰䩲ㅴᙶ൸\u1a7a", num))
				{
					num2 = 0;
					continue;
				}
				goto IL_003F;
			}
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E4;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 5:
				return;
			case 6:
			{
				string text;
				if ((text = this.ᜁ.ᜟ()) != null)
				{
					num2 = 1;
					continue;
				}
				goto IL_003F;
			}
			}
			goto IL_003D;
			IL_003F:
			this.ᜀ();
			num2 = 4;
			continue;
			IL_009F:
			if (true)
			{
			}
			num2 = 2;
			continue;
			IL_003D:
			goto IL_009F;
			IL_00E4:
			num2 = 3;
		}
	}

	// Token: 0x060039E7 RID: 14823 RVA: 0x0035D7D0 File Offset: 0x0035C7D0
	private void ᜊ()
	{
		int num = 0;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				this.ᜀ.ᜀ(new X509Certificate2(Encoding.UTF8.GetBytes(this.ᜁ.\u1714())));
				num2 = 8;
				continue;
			case 1:
				return;
			case 2:
				goto IL_010C;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_010C;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					break;
				}
				break;
			case 5:
			{
				string text;
				if ((text = this.ᜁ.ᜟ()) != null)
				{
					num2 = 2;
					continue;
				}
				goto IL_0042;
			}
			case 6:
			{
				string text;
				if (text == ClipboardData.b("㹥嵧婩啫\u2d6dᕯqsήṷ፹ύώ\uf47f\ue781", num))
				{
					num2 = 0;
					continue;
				}
				goto IL_0042;
			}
			case 7:
				if (!this.ᜁ.ᜃ(ClipboardData.b("㹥嵧婩啫⩭ᅯٱᕳ", num)))
				{
					num2 = 1;
					continue;
				}
				num2 = 5;
				continue;
			}
			goto IL_003D;
			IL_0042:
			this.ᜀ();
			num2 = 4;
			continue;
			IL_00CF:
			num2 = 7;
			continue;
			IL_003D:
			goto IL_00CF;
			IL_010C:
			num2 = 6;
		}
	}

	// Token: 0x060039E8 RID: 14824 RVA: 0x0035D920 File Offset: 0x0035C920
	private void ᜉ()
	{
		int num = 5;
		for (;;)
		{
			string text = this.ᜁ.ᜀ(ClipboardData.b("≪६", num), null);
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
				{
					string text2;
					if (!(text2 == ClipboardData.b("ɪ६㥮ၰὲᱴ፶⩸ቺ\u1a7c㍾\uef80쪂\ue884\ue086", num)))
					{
						num2 = 4;
						continue;
					}
					goto IL_00D5;
				}
				case 2:
				{
					string text2;
					if (!(text2 == ClipboardData.b("ɪ६\u206eᝰᕲᱴᑶᱸ㑺ὼᕾ\ue480\ue082\uf184", num)))
					{
						num2 = 11;
						continue;
					}
					goto IL_00F8;
				}
				case 3:
					goto IL_0073;
				case 4:
					num2 = 8;
					continue;
				case 5:
					num2 = 2;
					continue;
				case 6:
				{
					string text2;
					if ((text2 = text) != null)
					{
						num2 = 10;
						continue;
					}
					return;
				}
				case 7:
					if (text == null)
					{
						num2 = 3;
						continue;
					}
					num2 = 6;
					continue;
				case 8:
				{
					string text2;
					if (!(text2 == ClipboardData.b("ɪ६♮ὰղᑴ᭶ၸὺ\u2e7cᙾ\ue680쾂\ueb84캆\ue488\uec8a", num)))
					{
						if (true)
						{
						}
						num2 = 9;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F1;
					default:
						if (false)
						{
						}
						this.ᜀ.ImageBytesInvalid = Convert.FromBase64String(this.ᜁ.\u1714());
						num2 = 0;
						continue;
					}
					break;
				}
				case 9:
					return;
				case 10:
					num2 = 12;
					continue;
				case 11:
					num2 = 1;
					continue;
				case 12:
				{
					string text2;
					if (!(text2 == ClipboardData.b("ɪ६㽮ၰ\u1072ṴᙶṸṺ㉼ᵾ\ueb80\ue682\ue684\uf386", num)))
					{
						num2 = 5;
						continue;
					}
					goto IL_0075;
				}
				}
				break;
			}
		}
		IL_0073:
		goto IL_00F1;
		IL_0075:
		this.ᜈ();
		return;
		IL_00D5:
		this.ᜀ.ImageBytesValid = Convert.FromBase64String(this.ᜁ.\u1714());
		return;
		IL_00F1:
		this.ᜈ();
		return;
		IL_00F8:
		this.ᜇ();
	}

	// Token: 0x060039E9 RID: 14825 RVA: 0x0035DB18 File Offset: 0x0035CB18
	private void ᜈ()
	{
		int num = 11;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 2;
				continue;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 2:
				goto IL_012B;
			case 4:
				if (!this.ᜁ.ᜃ(ClipboardData.b("㹰ᅲὴቶ\u1a78\u0f7a", num)))
				{
					num2 = 10;
					continue;
				}
				if (true)
				{
				}
				num2 = 6;
				continue;
			case 6:
			{
				string text;
				if ((text = this.ᜁ.ᜟ()) != null)
				{
					num2 = 12;
					continue;
				}
				goto IL_012B;
			}
			case 7:
			{
				string text;
				if (!(text == ClipboardData.b("≰\u1a72ቴ\u1976ᡸ\u0f7aࡼൾ\ue480펂\uf784\ue886麗\uee8aﾌﮎ\uf890\uf692\ue694", num)))
				{
					num2 = 0;
					continue;
				}
				this.ᜅ();
				num2 = 1;
				continue;
			}
			case 8:
			{
				string text;
				if (!(text == ClipboardData.b("㱰ቲ᭴ṶὸṺ\u0e7c\u0b7e", num)))
				{
					num2 = 11;
					continue;
				}
				this.ᜆ();
				num2 = 3;
				continue;
			}
			case 10:
				return;
			case 11:
				num2 = 7;
				continue;
			case 12:
				num2 = 8;
				continue;
			}
			IL_00B9:
			num2 = 4;
			continue;
			goto IL_00B9;
			IL_012B:
			this.ᜀ();
			num2 = 9;
		}
	}

	// Token: 0x060039EA RID: 14826 RVA: 0x0035DCA4 File Offset: 0x0035CCA4
	private void ᜇ()
	{
		int num = 18;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return;
			case 1:
			{
				string text;
				if (text == ClipboardData.b("⭷፹᭻ၽ\ue17f\uf681\uf183\uf485\ued87\uda89ﺋ\ue18d\ue08f\uf791\ue693\ue295\uf197ﾙ\uef9b", num))
				{
					goto IL_0108;
				}
				goto IL_003F;
			}
			case 3:
				this.ᜅ();
				num2 = 4;
				continue;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0108;
				default:
				{
					if (false)
					{
					}
					string text;
					if ((text = this.ᜁ.ᜟ()) != null)
					{
						num2 = 6;
						continue;
					}
					goto IL_003F;
				}
				}
				break;
			case 6:
				num2 = 1;
				continue;
			case 7:
				if (true)
				{
				}
				break;
			case 8:
				if (!this.ᜁ.ᜃ(ClipboardData.b("㝷\u1879ᙻ᭽\ue37f\uf681", num)))
				{
					num2 = 0;
					continue;
				}
				num2 = 5;
				continue;
			}
			goto IL_003D;
			IL_003F:
			this.ᜀ();
			num2 = 7;
			continue;
			IL_00A7:
			num2 = 8;
			continue;
			IL_003D:
			goto IL_00A7;
			IL_0108:
			num2 = 3;
		}
	}

	// Token: 0x060039EB RID: 14827 RVA: 0x0035DDCC File Offset: 0x0035CDCC
	private void ᜆ()
	{
		int num = 11;
		for (;;)
		{
			string text = this.ᜁ.ᜟ();
			int num2 = 5;
			for (;;)
			{
				string text2;
				switch (num2)
				{
				case 0:
					goto IL_00B0;
				case 1:
					this.ᜀ.References.Add(this.ᜁ());
					num2 = 6;
					continue;
				case 2:
					goto IL_00F0;
				case 3:
					if (text2 == ClipboardData.b("⍰ᙲ፴ቶ\u0b78Ṻ፼᱾\ue480", num))
					{
						num2 = 1;
						continue;
					}
					goto IL_0071;
				case 4:
					num2 = 3;
					continue;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B0;
					default:
						if (false)
						{
						}
						goto IL_00CC;
					}
					break;
				case 6:
					goto IL_00CC;
				case 7:
					goto IL_00CC;
				case 8:
					if (!this.ᜁ.ᜃ(text))
					{
						num2 = 2;
						continue;
					}
					num2 = 0;
					continue;
				}
				break;
				IL_0071:
				this.ᜀ();
				num2 = 7;
				continue;
				IL_00B0:
				if ((text2 = this.ᜁ.ᜟ()) != null)
				{
					num2 = 4;
					continue;
				}
				goto IL_0071;
				IL_00CC:
				num2 = 8;
			}
		}
		IL_00F0:
		if (true)
		{
		}
	}

	// Token: 0x060039EC RID: 14828 RVA: 0x0035DF08 File Offset: 0x0035CF08
	private void ᜅ()
	{
		int num = 11;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 1;
				continue;
			case 1:
			{
				string text;
				if (text == ClipboardData.b("≰\u1a72ቴ\u1976ᡸ\u0f7aࡼൾ\ue480펂\uf784\ue886麗\uee8aﾌﮎ\ue890", num))
				{
					goto IL_0108;
				}
				goto IL_0047;
			}
			case 2:
				this.ᜄ();
				num2 = 4;
				continue;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0108;
				default:
				{
					if (false)
					{
					}
					string text;
					if ((text = this.ᜁ.ᜟ()) != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_0047;
				}
				}
				break;
			case 5:
				if (true)
				{
				}
				break;
			case 6:
				if (!this.ᜁ.ᜃ(ClipboardData.b("≰\u1a72ቴ\u1976ᡸ\u0f7aࡼൾ\ue480펂\uf784\ue886麗\uee8aﾌﮎ\uf890\uf692\ue694", num)))
				{
					num2 = 7;
					continue;
				}
				num2 = 3;
				continue;
			case 7:
				return;
			}
			goto IL_0045;
			IL_0047:
			this.ᜀ();
			num2 = 8;
			continue;
			IL_00A7:
			num2 = 6;
			continue;
			IL_0045:
			goto IL_00A7;
			IL_0108:
			num2 = 2;
		}
	}

	// Token: 0x060039ED RID: 14829 RVA: 0x0035E030 File Offset: 0x0035D030
	private void ᜄ()
	{
		int num = 2;
		int num2 = 13;
		for (;;)
		{
			string text;
			switch (num2)
			{
			case 0:
				return;
			case 2:
				num2 = 9;
				continue;
			case 3:
				if (!this.ᜁ.ᜃ(ClipboardData.b("㭧\u0369୫mᅯٱųѵᵷ⩹\u0e7bᅽ\uf07f\ue781\uf683\uf285\uf187", num)))
				{
					num2 = 0;
					continue;
				}
				num2 = 7;
				continue;
			case 4:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01BA;
				default:
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				break;
			case 5:
				goto IL_01BA;
			case 6:
				num2 = 12;
				continue;
			case 7:
				if ((text = this.ᜁ.ᜟ()) != null)
				{
					num2 = 2;
					continue;
				}
				goto IL_00DF;
			case 9:
				if (!(text == ClipboardData.b("㭧\u0369୫mᅯٱųѵᵷ\u2e79ᕻ\u137d\ue57f", num)))
				{
					num2 = 4;
					continue;
				}
				this.ᜃ();
				num2 = 8;
				continue;
			case 11:
				num2 = 14;
				continue;
			case 12:
				goto IL_00DF;
			case 14:
				if (!(text == ClipboardData.b("౧୩ᡫ୭", num)))
				{
					num2 = 6;
					continue;
				}
				this.ᜀ.ᜀ(sprᶔ.ᜀ(this.ᜁ.\u1714()));
				num2 = 10;
				continue;
			}
			goto IL_0063;
			IL_00DF:
			this.ᜀ();
			num2 = 15;
			continue;
			IL_01BA:
			if (!(text == ClipboardData.b("㭧\u0369୫mᅯٱųѵᵷ㍹ቻ\u187d\uef7f풁떃", num)))
			{
				num2 = 11;
				continue;
			}
			this.ᜂ();
			num2 = 1;
			continue;
			IL_012C:
			num2 = 3;
			continue;
			IL_0063:
			goto IL_012C;
		}
	}

	// Token: 0x060039EE RID: 14830 RVA: 0x0035E230 File Offset: 0x0035D230
	private void ᜃ()
	{
		int num = 16;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				string text;
				if (text == ClipboardData.b("⁵\u1977ᙹॻ᭽", num))
				{
					goto IL_011D;
				}
				goto IL_003F;
			}
			case 1:
				if (!this.ᜁ.ᜃ(ClipboardData.b("╵ᅷᵹቻώ\uf47f\uf781\uf683\ue385\udc87\ue389\ue18b\ueb8d", num)))
				{
					num2 = 4;
					continue;
				}
				num2 = 3;
				continue;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_011D;
				default:
				{
					if (false)
					{
					}
					string text;
					if ((text = this.ᜁ.ᜟ()) != null)
					{
						num2 = 8;
						continue;
					}
					goto IL_003F;
				}
				}
				break;
			case 4:
				return;
			case 6:
				this.ᜀ.ᜀ(sprᶔ.ᜀ(this.ᜁ.\u1714()));
				num2 = 2;
				continue;
			case 7:
				if (true)
				{
				}
				break;
			case 8:
				num2 = 0;
				continue;
			}
			goto IL_003D;
			IL_003F:
			this.ᜀ();
			num2 = 7;
			continue;
			IL_00BC:
			num2 = 1;
			continue;
			IL_003D:
			goto IL_00BC;
			IL_011D:
			num2 = 6;
		}
	}

	// Token: 0x060039EF RID: 14831 RVA: 0x0035E36C File Offset: 0x0035D36C
	private static DateTime ᜀ(string A_0)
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
		return DateTime.ParseExact(A_0, sprᶔ.ᜃ, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal);
	}

	// Token: 0x060039F0 RID: 14832 RVA: 0x0035E3BC File Offset: 0x0035D3BC
	private void ᜂ()
	{
		int num = 6;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				string text;
				if (!(text == ClipboardData.b("㽫ݭᝯᱱᕳɵ൷ࡹ\u197b⩽\ue57f嬨\uf083", num)))
				{
					num2 = 13;
					continue;
				}
				this.ᜀ.Text = this.ᜁ.\u1714();
				num2 = 14;
				continue;
			}
			case 1:
			{
				string text;
				if (!(text == ClipboardData.b("㽫ݭᝯᱱᕳɵ൷ࡹ\u197b㝽\ued7f\ue381\ue383\ue385", num)))
				{
					num2 = 9;
					continue;
				}
				string text2 = this.ᜁ.\u1714();
				goto IL_008A;
			}
			case 2:
			{
				string text;
				if ((text = this.ᜁ.ᜟ()) != null)
				{
					num2 = 10;
					continue;
				}
				goto IL_01E4;
			}
			case 5:
				num2 = 1;
				continue;
			case 8:
				num2 = 16;
				continue;
			case 9:
				num2 = 15;
				continue;
			case 10:
				num2 = 22;
				continue;
			case 11:
			{
				string text2;
				this.ᜀ.ImageBytes = (spr\u1CC6.ᜋ(text2) ? Convert.FromBase64String(text2) : null);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008A;
				default:
					if (false)
					{
					}
					num2 = 7;
					continue;
				}
				break;
			}
			case 13:
				num2 = 18;
				continue;
			case 15:
				goto IL_01E4;
			case 16:
			{
				string text;
				if (!(text == ClipboardData.b("㽫୭ѯݱѳ㽵㱷", num)))
				{
					num2 = 21;
					continue;
				}
				string text3 = this.ᜁ.\u1714();
				num2 = 20;
				continue;
			}
			case 17:
				if (!this.ᜁ.ᜃ(ClipboardData.b("㽫ݭᝯᱱᕳɵ൷ࡹ\u197b㝽\uee7f\ue481\ueb83킅릇", num)))
				{
					num2 = 23;
					continue;
				}
				num2 = 2;
				continue;
			case 18:
			{
				string text;
				if (!(text == ClipboardData.b("㽫ݭᝯᱱᕳɵ൷ࡹ\u197b⩽勵\uf281\ue183", num)))
				{
					num2 = 5;
					continue;
				}
				this.ᜀ.Visible = this.ᜁ.\u1714() == ClipboardData.b("幫", num);
				num2 = 12;
				continue;
			}
			case 20:
			{
				string text3;
				this.ᜀ.SetupId = (spr\u1CC6.ᜋ(text3) ? new Guid(text3) : Guid.Empty);
				num2 = 6;
				continue;
			}
			case 21:
				if (true)
				{
				}
				num2 = 0;
				continue;
			case 22:
			{
				string text;
				if (!(text == ClipboardData.b("㽫ݭᝯᱱᕳɵ൷ࡹ\u197b㵽\uef7f\uef81\ue983\ue385\ue687ﺉﾋ", num)))
				{
					num2 = 8;
					continue;
				}
				this.ᜀ.ᜀ(this.ᜁ.\u1714());
				num2 = 4;
				continue;
			}
			case 23:
				return;
			}
			goto IL_0079;
			IL_008A:
			num2 = 11;
			continue;
			IL_01E4:
			this.ᜀ();
			num2 = 19;
			continue;
			IL_0323:
			num2 = 17;
			continue;
			IL_0079:
			goto IL_0323;
		}
	}

	// Token: 0x060039F1 RID: 14833 RVA: 0x0035E724 File Offset: 0x0035D724
	private sprᣔ ᜁ()
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			string text;
			ArrayList arrayList;
			string text2;
			for (;;)
			{
				text = this.ᜁ.ᜀ(ClipboardData.b("❱♳㽵", num), null);
				arrayList = new ArrayList();
				text2 = "";
				int num2 = 6;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_0154;
					case 1:
						goto IL_0123;
					case 2:
						goto IL_00F0;
					case 3:
					{
						string text3;
						if (!(text3 == ClipboardData.b("♱ٳ\u1775ᙷॹ\u1a7bᅽ\uf27f\uef81\uf783", num)))
						{
							num2 = 12;
							continue;
						}
						goto IL_008E;
					}
					case 4:
					{
						string text3;
						if (!(text3 == ClipboardData.b("㙱ᵳᅵᵷॹࡻ⡽\ue17f\uee81\uf183\ue385", num)))
						{
							num2 = 7;
							continue;
						}
						text2 = this.ᜁ.\u1714();
						num2 = 9;
						continue;
					}
					case 5:
						if (!this.ᜁ.ᜃ(ClipboardData.b("ⁱᅳၵᵷࡹ\u197bၽ\ue37f\ue781", num)))
						{
							num2 = 1;
							continue;
						}
						num2 = 10;
						continue;
					case 6:
						goto IL_00F0;
					case 7:
						num2 = 3;
						continue;
					case 8:
						num2 = 4;
						continue;
					case 9:
						goto IL_00F0;
					case 10:
					{
						string text3;
						if ((text3 = this.ᜁ.ᜟ()) != null)
						{
							num2 = 8;
							continue;
						}
						goto IL_0154;
					}
					case 11:
						goto IL_00F0;
					case 12:
						num2 = 0;
						continue;
					}
					break;
					IL_008E:
					this.ᜀ(arrayList);
					num2 = 11;
					continue;
					IL_0154:
					this.ᜀ();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008E;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					IL_00F0:
					num2 = 5;
				}
			}
			IL_0123:
			return new sprᣔ(text, arrayList, text2);
		}
		}
	}

	// Token: 0x060039F2 RID: 14834 RVA: 0x0035E90C File Offset: 0x0035D90C
	private void ᜀ(ArrayList A_0)
	{
		int num = 15;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!this.ᜁ.ᜃ(ClipboardData.b("ⅴնᡸᕺ\u0e7c\u197e\uee80\uf182\ue884\uf486", num)))
				{
					num2 = 8;
					continue;
				}
				num2 = 5;
				continue;
			case 2:
				if (true)
				{
				}
				num2 = 3;
				continue;
			case 3:
			{
				string text;
				if (text == ClipboardData.b("ⅴնᡸᕺ\u0e7c\u197e\uee80\uf182\ue884", num))
				{
					goto IL_0114;
				}
				goto IL_003F;
			}
			case 4:
				A_0.Add(new spr\u233A(this.ᜁ));
				num2 = 1;
				continue;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0114;
				default:
				{
					if (false)
					{
					}
					string text;
					if ((text = this.ᜁ.ᜟ()) != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_003F;
				}
				}
				break;
			case 8:
				return;
			}
			goto IL_003D;
			IL_003F:
			this.ᜀ();
			num2 = 6;
			continue;
			IL_00AB:
			num2 = 0;
			continue;
			IL_003D:
			goto IL_00AB;
			IL_0114:
			num2 = 4;
		}
	}

	// Token: 0x060039F3 RID: 14835 RVA: 0x0035EA40 File Offset: 0x0035DA40
	private void ᜀ(WarningTypeCore A_0, WarningSourceCore A_1, string A_2)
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
	}

	// Token: 0x060039F4 RID: 14836 RVA: 0x0035EA7C File Offset: 0x0035DA7C
	private void ᜀ()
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
		this.ᜁ.ᜁ();
	}

	// Token: 0x060039F5 RID: 14837 RVA: 0x0035EAC4 File Offset: 0x0035DAC4
	// Note: this type is marked as 'beforefieldinit'.
	static sprᶔ()
	{
		int num = 0;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		sprᶔ.ᜃ = new string[]
		{
			ClipboardData.b("ὥᅧ፩ᕫ䍭㵯㽱女ትᱷ\u2e79㑻㙽멿\uef81\ue983벅ﮇ黎ꂋ좍횏", num),
			ClipboardData.b("ὥᅧ፩ᕫ䍭㵯㽱女ትᱷ\u2e79㑻㙽멿\uef81\ue983벅ﮇ黎횋", num),
			ClipboardData.b("ὥᅧ፩ᕫ䍭㵯㽱女ትᱷ\u2e79㑻㙽멿\uef81\ue983벅ﮇ黎\uf68b\uf48d\uea8f", num)
		};
	}

	// Token: 0x04002AFE RID: 11006
	private DigitalSignature ᜀ;

	// Token: 0x04002AFF RID: 11007
	private spr\u20C4 ᜁ;

	// Token: 0x04002B00 RID: 11008
	private readonly sprά ᜂ;

	// Token: 0x04002B01 RID: 11009
	private static readonly string[] ᜃ;
}
