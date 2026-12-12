using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Serialization;
using Spire.Pdf.Actions;
using Spire.Pdf.Exporting.XPS.Schema;
using Spire.Pdf.Graphics;

// Token: 0x02000468 RID: 1128
internal class spr\u1DED : IDisposable
{
	// Token: 0x06001CE9 RID: 7401 RVA: 0x00160B5C File Offset: 0x0015FB5C
	public spr\u1DED(string A_0)
	{
		int num = 5;
		this.ᜅ = new Regex(PdfNamedAction.b("\ue582\ue184\uf486\uec88慠ꦌ", num));
		base..ctor();
		if (!File.Exists(A_0))
		{
			throw new FileNotFoundException(PdfNamedAction.b("\ue582\uec84\ueb86\uec88얊\uec8c\ue28e\uf490", num));
		}
		this.ᜀ = new sprᢽ();
		this.ᜀ.ᜄ(A_0);
	}

	// Token: 0x06001CEA RID: 7402 RVA: 0x00160BC8 File Offset: 0x0015FBC8
	public spr\u1DED(Stream A_0)
	{
		int num = 4;
		this.ᜅ = new Regex(PdfNamedAction.b("\ue481\ue083\uf585\ued87ﮉꢋ", num));
		base..ctor();
		if (!A_0.CanRead && !A_0.CanSeek)
		{
			throw new ArgumentException(PdfNamedAction.b("힁\uea83\ue785\uea87\ue689\ue98b꺍\ue48f\ufd91뒓秊\ue897ﾙ\uf29b뺝풟쪡솣蚥\udba7\udaa9즫춭\ud9af풱\uddb3펵\udcb7骹\ud8bb톽ꎿ럁꧃ꏅꛇ뻉\ueccb뷍\ua4cfꃑ뇓럕뗗", num));
		}
		this.ᜀ = new sprᢽ();
		this.ᜀ.ᜁ(A_0, true);
	}

	// Token: 0x06001CEB RID: 7403 RVA: 0x00160C40 File Offset: 0x0015FC40
	public FixedDocumentSequence ᜅ()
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
		return this.ᜁ;
	}

	// Token: 0x06001CEC RID: 7404 RVA: 0x00160C84 File Offset: 0x0015FC84
	public FixedDocument[] ᜃ()
	{
		int num = 1;
		if (this.ᜂ == null)
		{
			for (;;)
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
					goto IL_0031;
				}
			}
			IL_0031:
			if (false)
			{
			}
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("㥾\ue880ﮂ\ue084\ue386춈\ue48a\uee8c搜ﲐ\uf692ﮔ\ue396\uea98", num));
		}
		return this.ᜂ.ToArray();
	}

	// Token: 0x06001CED RID: 7405 RVA: 0x00160CF4 File Offset: 0x0015FCF4
	public FixedPage[] ᜈ()
	{
		int num = 14;
		if (this.ᜃ == null)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0029;
				}
			}
			IL_0029:
			if (false)
			{
			}
			if (true)
			{
			}
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("쪋\ue78d\ue88f\uf791\uf093욕聯ﶙ鍊\ued9d", num));
		}
		return this.ᜃ.ToArray();
	}

	// Token: 0x06001CEE RID: 7406 RVA: 0x00160D64 File Offset: 0x0015FD64
	public Dictionary<string, PdfTrueTypeFont> ᜄ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					this.ᜄ = new Dictionary<string, PdfTrueTypeFont>();
					if (true)
					{
					}
					num = 2;
					continue;
				}
				break;
			case 2:
				goto IL_006F;
			}
			if (this.ᜄ != null)
			{
				break;
			}
			num = 1;
		}
		IL_006F:
		return this.ᜄ;
	}

	// Token: 0x06001CEF RID: 7407 RVA: 0x00160DE8 File Offset: 0x0015FDE8
	public void ᜆ()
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
		this.ᜂ();
	}

	// Token: 0x06001CF0 RID: 7408 RVA: 0x00160E2C File Offset: 0x0015FE2C
	private void ᜂ()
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
		this.ᜁ = (FixedDocumentSequence)this.ᜀ(this.ᜅ, typeof(FixedDocumentSequence));
		this.ᜁ();
	}

	// Token: 0x06001CF1 RID: 7409 RVA: 0x00160E90 File Offset: 0x0015FE90
	private void ᜁ()
	{
		for (;;)
		{
			this.ᜂ = new List<FixedDocument>();
			DocumentReference[] documentReference = this.ᜁ.DocumentReference;
			int i = 0;
			int num = 1;
			for (;;)
			{
				IL_000C:
				switch (num)
				{
				case 0:
					goto IL_004D;
				case 1:
					if (true)
					{
					}
					goto IL_004D;
				case 2:
				{
					while (i >= documentReference.Length)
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
							num = 3;
							goto IL_000C;
						}
					}
					DocumentReference documentReference2 = documentReference[i];
					this.ᜂ.Add((FixedDocument)this.ᜀ(this.ᜀ(documentReference2.Source), typeof(FixedDocument)));
					i++;
					num = 0;
					continue;
				}
				case 3:
					goto IL_007F;
				}
				break;
				IL_004D:
				num = 2;
			}
		}
		IL_007F:
		this.ᜀ();
	}

	// Token: 0x06001CF2 RID: 7410 RVA: 0x00160F68 File Offset: 0x0015FF68
	public Stream ᜃ(string A_0)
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
		return this.ᜁ(A_0);
	}

	// Token: 0x06001CF3 RID: 7411 RVA: 0x00160FAC File Offset: 0x0015FFAC
	private void ᜀ()
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			this.ᜃ = new List<FixedPage>();
			using (List<FixedDocument>.Enumerator enumerator = this.ᜂ.GetEnumerator())
			{
				int num = 4;
				for (;;)
				{
					int num2;
					PageContent[] pageContent;
					switch (num)
					{
					case 1:
						if (num2 >= pageContent.Length)
						{
							num = 0;
							continue;
						}
						goto IL_00C6;
					case 2:
						goto IL_013B;
					case 3:
						goto IL_010B;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00C6;
						default:
						{
							if (false)
							{
							}
							if (!enumerator.MoveNext())
							{
								num = 6;
								continue;
							}
							FixedDocument fixedDocument = enumerator.Current;
							pageContent = fixedDocument.PageContent;
							num2 = 0;
							num = 3;
							continue;
						}
						}
						break;
					case 6:
						num = 2;
						continue;
					case 7:
						goto IL_010B;
					}
					IL_008D:
					num = 5;
					continue;
					goto IL_008D;
					IL_00C6:
					PageContent pageContent2 = pageContent[num2];
					this.ᜃ.Add((FixedPage)this.ᜀ(this.ᜀ(pageContent2.Source), typeof(FixedPage)));
					num2++;
					num = 7;
					continue;
					IL_010B:
					num = 1;
				}
				IL_013B:;
			}
			return;
		}
		}
	}

	// Token: 0x06001CF4 RID: 7412 RVA: 0x00161120 File Offset: 0x00160120
	private object ᜀ(Regex A_0, Type A_1)
	{
		int num = 18;
		switch (0)
		{
		default:
			for (;;)
			{
				int num2 = this.ᜀ.ᜁ(A_0);
				object obj = null;
				int num3 = 0;
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						if (num2 == -1)
						{
							num3 = 2;
							continue;
						}
						if (true)
						{
						}
						spr\u1D4F spr_u1D4F = this.ᜀ.ᜈ()[num2];
						num3 = 1;
						continue;
					}
					case 1:
						goto IL_041F;
					case 2:
						goto IL_005E;
					}
					break;
				}
			}
			IL_005E:
			IL_03DC:
			throw new ArgumentException(PdfNamedAction.b("햏ﺑ\uf193ﮕﶗ\uf499\ue89b뺝캟춡킣蚥캧얩\ud9ab삭풯銱躳隵", num) + A_0.ToString());
			IL_041F:
			try
			{
				int num3 = 5;
				object obj;
				object obj2;
				for (;;)
				{
					string text2;
					TextReader textReader;
					switch (num3)
					{
					case 0:
						goto IL_0214;
					case 1:
					{
						try
						{
							for (;;)
							{
								spr\u1D4F spr_u1D4F2;
								spr_u1D4F2.ᜐ().Position = 0L;
								StreamReader streamReader = new StreamReader(spr_u1D4F2.ᜐ());
								string text = streamReader.ReadToEnd();
								num3 = 0;
								for (;;)
								{
									switch (num3)
									{
									case 0:
									{
										text2 += ((!string.IsNullOrEmpty(text)) ? text : "");
										streamReader.Dispose();
										int num4 = text2.LastIndexOf('>') + 1;
										num3 = 3;
										continue;
									}
									case 1:
										goto IL_02F5;
									case 2:
										goto IL_02E9;
									case 3:
									{
										int num4;
										if (num4 < text2.Length)
										{
											num3 = 4;
											continue;
										}
										goto IL_02E9;
									}
									case 4:
									{
										int num4;
										text2 = text2.Substring(0, num4);
										num3 = 2;
										continue;
									}
									}
									break;
									IL_02E9:
									num3 = 1;
								}
							}
							IL_02F5:;
						}
						finally
						{
							num3 = 1;
							for (;;)
							{
								spr\u1D4F spr_u1D4F2;
								switch (num3)
								{
								case 0:
									goto IL_0334;
								case 2:
									((IDisposable)spr_u1D4F2).Dispose();
									num3 = 0;
									continue;
								}
								if (spr_u1D4F2 == null)
								{
									break;
								}
								num3 = 2;
							}
							IL_0334:;
						}
						int num2 = this.ᜀ(A_0, num2 + 1);
						num3 = 4;
						continue;
					}
					case 2:
					{
						byte[] bytes = Encoding.Default.GetBytes(text2);
						MemoryStream memoryStream = new MemoryStream(bytes);
						XmlSerializer xmlSerializer = new XmlSerializer(A_1);
						obj = xmlSerializer.Deserialize(memoryStream);
						obj2 = obj;
						num3 = 8;
						continue;
					}
					case 3:
						goto IL_0350;
					case 4:
						goto IL_0350;
					case 6:
					{
						A_0 = new Regex(A_0.ToString() + PdfNamedAction.b("뾏", num));
						int num2 = this.ᜀ.ᜁ(A_0);
						num3 = 11;
						continue;
					}
					case 7:
						goto IL_0380;
					case 8:
						goto IL_010D;
					case 9:
					{
						int num2;
						if (num2 == -1)
						{
							num3 = 2;
							continue;
						}
						spr\u1D4F spr_u1D4F2 = this.ᜀ.ᜈ()[num2];
						num3 = 1;
						continue;
					}
					case 10:
						try
						{
							XmlSerializer xmlSerializer2 = new XmlSerializer(A_1);
							obj = xmlSerializer2.Deserialize(textReader);
							goto IL_0374;
						}
						finally
						{
							num3 = 0;
							for (;;)
							{
								switch (num3)
								{
								case 1:
									goto IL_0166;
								case 2:
									((IDisposable)textReader).Dispose();
									num3 = 1;
									continue;
								}
								if (textReader == null)
								{
									break;
								}
								num3 = 2;
							}
							IL_0166:;
						}
						goto IL_0169;
						IL_0374:
						num3 = 7;
						continue;
					case 11:
					{
						int num2;
						if (num2 == -1)
						{
							num3 = 0;
							continue;
						}
						goto IL_0169;
					}
					}
					spr\u1D4F spr_u1D4F;
					if (global::System.IO.Path.GetExtension(spr_u1D4F.ᜇ()) == PdfNamedAction.b("뺏\ue291ﶓ\uf395ﮗﾙ", num))
					{
						num3 = 6;
						continue;
					}
					spr_u1D4F.ᜐ().Position = 0L;
					textReader = new StreamReader(spr_u1D4F.ᜐ());
					num3 = 10;
					continue;
					IL_0169:
					text2 = string.Empty;
					num3 = 3;
					continue;
					IL_0350:
					num3 = 9;
				}
				IL_010D:
				return obj2;
				IL_0214:
				throw new ArgumentException(PdfNamedAction.b("햏ﺑ\uf193ﮕﶗ\uf499\ue89b뺝캟춡킣蚥캧얩\ud9ab삭풯銱躳隵", num) + A_0.ToString());
				IL_0380:
				return obj;
			}
			finally
			{
				int num3 = 0;
				for (;;)
				{
					spr\u1D4F spr_u1D4F;
					switch (num3)
					{
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							((IDisposable)spr_u1D4F).Dispose();
							num3 = 2;
							continue;
						}
						break;
					case 2:
						goto IL_03D9;
					}
					if (spr_u1D4F == null)
					{
						break;
					}
					num3 = 1;
				}
				IL_03D9:;
			}
			goto IL_03DC;
		}
	}

	// Token: 0x06001CF5 RID: 7413 RVA: 0x001615A0 File Offset: 0x001605A0
	private object ᜀ(string A_0, Type A_1)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			string text;
			spr\u1D4F spr_u1D4F2;
			for (;;)
			{
				int num2 = this.ᜅ(A_0);
				int num3 = 1;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_006B;
					case 1:
						if (num2 == -1)
						{
							num3 = 0;
							continue;
						}
						goto IL_0174;
					case 2:
						goto IL_022C;
					case 3:
						text = string.Empty;
						num3 = 5;
						continue;
					case 4:
						try
						{
							for (;;)
							{
								spr\u1D4F spr_u1D4F;
								spr_u1D4F.ᜐ().Position = 0L;
								StreamReader streamReader = new StreamReader(spr_u1D4F.ᜐ());
								text += streamReader.ReadToEnd();
								streamReader.Dispose();
								int num4 = text.LastIndexOf('>') + 1;
								num3 = 1;
								for (;;)
								{
									switch (num3)
									{
									case 0:
										goto IL_012F;
									case 1:
										if (num4 < text.Length)
										{
											num3 = 2;
											continue;
										}
										goto IL_0118;
									case 2:
										for (;;)
										{
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												break;
											default:
												goto IL_00FA;
											}
										}
										IL_00FA:
										if (false)
										{
										}
										text = text.Substring(0, num4);
										num3 = 3;
										continue;
									case 3:
										goto IL_0118;
									}
									break;
									IL_0118:
									num2 = this.ᜀ(A_0, num2 + 1);
									num3 = 0;
								}
							}
							IL_012F:
							goto IL_0210;
						}
						finally
						{
							num3 = 1;
							for (;;)
							{
								spr\u1D4F spr_u1D4F;
								switch (num3)
								{
								case 0:
									((IDisposable)spr_u1D4F).Dispose();
									num3 = 2;
									continue;
								case 2:
									goto IL_0171;
								}
								if (spr_u1D4F == null)
								{
									break;
								}
								num3 = 0;
							}
							IL_0171:;
						}
						goto IL_0174;
					case 5:
						goto IL_0210;
					case 6:
					{
						if (num2 == -1)
						{
							num3 = 2;
							continue;
						}
						spr\u1D4F spr_u1D4F = this.ᜀ.ᜀ(num2);
						num3 = 4;
						continue;
					}
					case 7:
						if (global::System.IO.Path.GetExtension(spr_u1D4F2.ᜇ()) == PdfNamedAction.b("ꊋﺍ憐\uf791\uf793\uf395", num))
						{
							num3 = 3;
							continue;
						}
						goto IL_0261;
					}
					break;
					IL_0174:
					spr_u1D4F2 = this.ᜀ.ᜈ()[num2];
					num3 = 7;
					continue;
					IL_0210:
					num3 = 6;
				}
			}
			IL_006B:
			throw new ArgumentException(PdfNamedAction.b("즋\ue28d\uf58fﾑ\uf193\uf895\uec97몙\uf29b\uf19d풟芡슣즥\udda7쒩좫躭誯銱", num) + A_0);
			IL_022C:
			byte[] bytes = Encoding.Default.GetBytes(text);
			MemoryStream memoryStream = new MemoryStream(bytes);
			XmlSerializer xmlSerializer = new XmlSerializer(A_1);
			return xmlSerializer.Deserialize(memoryStream);
			IL_0261:
			spr_u1D4F2.ᜐ().Position = 0L;
			TextReader textReader = new StreamReader(spr_u1D4F2.ᜐ());
			XmlSerializer xmlSerializer2 = new XmlSerializer(A_1);
			return xmlSerializer2.Deserialize(textReader);
		}
		}
	}

	// Token: 0x06001CF6 RID: 7414 RVA: 0x0016184C File Offset: 0x0016084C
	private Stream ᜁ(string A_0)
	{
		int num = 3;
		int num2 = this.ᜅ(A_0);
		if (num2 == -1)
		{
			for (;;)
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
					goto IL_0035;
				}
			}
			IL_0035:
			if (false)
			{
			}
			throw new ArgumentException(PdfNamedAction.b("쒀\uef82\ue084\uea86\uec88\ue58a歷꾎ﾐﲒ\ue194랖ﾘ\uf49a\ue89c\uf19e얠莢龤螦", num) + A_0);
		}
		spr\u1D4F spr_u1D4F = this.ᜀ.ᜈ()[num2];
		return spr_u1D4F.ᜐ();
	}

	// Token: 0x06001CF7 RID: 7415 RVA: 0x001618CC File Offset: 0x001608CC
	private string ᜀ(string A_0)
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
		return A_0.TrimStart(new char[] { '/' });
	}

	// Token: 0x06001CF8 RID: 7416 RVA: 0x0016191C File Offset: 0x0016091C
	public int ᜅ(string A_0)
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
		return this.ᜀ(A_0, 0);
	}

	// Token: 0x06001CF9 RID: 7417 RVA: 0x00161960 File Offset: 0x00160960
	internal int ᜀ(string A_0, int A_1)
	{
		int num = 2;
		for (;;)
		{
			int num2;
			int num3;
			switch (num)
			{
			case 0:
				A_0 = this.ᜀ(A_0);
				num2 = A_1;
				num = 12;
				continue;
			case 1:
				if (this.ᜀ.ᜈ()[num2].ᜇ() != null)
				{
					num = 7;
					continue;
				}
				goto IL_0120;
			case 3:
				return num3;
			case 4:
				if (num2 >= this.ᜀ.ᜈ().Length)
				{
					num = 3;
					continue;
				}
				num = 1;
				continue;
			case 5:
				if (this.ᜀ.ᜈ()[num2].ᜇ().IndexOf(A_0, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					num = 10;
					continue;
				}
				goto IL_0120;
			case 6:
				return -1;
			case 7:
				num = 5;
				continue;
			case 8:
				if (num3 == -1)
				{
					num = 0;
					continue;
				}
				return num3;
			case 9:
				goto IL_00F6;
			case 10:
				num3 = num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004C;
				default:
					if (false)
					{
					}
					num = 11;
					continue;
				}
				break;
			case 11:
				return num3;
			case 12:
				goto IL_00F6;
			}
			goto IL_0044;
			IL_004C:
			num = 6;
			continue;
			IL_0044:
			if (string.IsNullOrEmpty(A_0))
			{
				goto IL_004C;
			}
			if (true)
			{
			}
			num3 = this.ᜀ.ᜆ(A_0);
			num = 8;
			continue;
			IL_00F6:
			num = 4;
			continue;
			IL_0120:
			num2++;
			num = 9;
		}
		return -1;
	}

	// Token: 0x06001CFA RID: 7418 RVA: 0x00161AEC File Offset: 0x00160AEC
	internal int ᜀ(Regex A_0, int A_1)
	{
		int num = 1;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				goto IL_008A;
			case 1:
				if (true)
				{
				}
				break;
			case 2:
				return -1;
			case 3:
				if (num2 >= this.ᜀ.ᜈ().Length)
				{
					num = 2;
					continue;
				}
				num = 7;
				continue;
			case 4:
				goto IL_00AA;
			case 5:
				return -1;
			case 6:
				goto IL_00AA;
			case 7:
				if (A_0.IsMatch(this.ᜀ.ᜈ()[num2].ᜇ()))
				{
					num = 0;
					continue;
				}
				num2++;
				num = 4;
				continue;
			}
			if (A_0 == null)
			{
				num = 5;
				continue;
			}
			num2 = A_1;
			num = 6;
			continue;
			IL_00AA:
			num = 3;
		}
		return -1;
		IL_008A:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return -1;
		default:
		{
			if (false)
			{
			}
			int num2;
			return num2;
		}
		}
		return -1;
	}

	// Token: 0x06001CFB RID: 7419 RVA: 0x00161BE0 File Offset: 0x00160BE0
	public Stream ᜄ(string A_0)
	{
		int num = 4;
		MemoryStream memoryStream = new MemoryStream();
		int num2 = this.ᜅ(A_0);
		string text = A_0.Split(new char[] { '.' })[1];
		if (!(text.ToLower() == PdfNamedAction.b("\ued81\ue083\uf285ﲇ\uec89", num)))
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				Stream stream = this.ᜀ.ᜈ()[num2].ᜐ();
				stream.Position = 0L;
				int num3 = (int)stream.Length;
				byte[] array = new byte[num3];
				stream.Read(array, 0, num3);
				return new MemoryStream(array);
			}
			}
		}
		int num4 = A_0.LastIndexOf('/') + 1;
		int num5 = A_0.LastIndexOf('.') - num4;
		string text2 = A_0.Substring(num4, num5);
		text2 = new Guid(text2).ToString(PdfNamedAction.b("첁", num));
		Stream stream2 = this.ᜀ.ᜈ()[num2].ᜐ();
		stream2.Position = 0L;
		this.ᜀ(stream2, memoryStream, text2);
		return memoryStream;
	}

	// Token: 0x06001CFC RID: 7420 RVA: 0x00161D18 File Offset: 0x00160D18
	public FontStyle ᜆ(string A_0)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			FontStyle fontStyle = FontStyle.Regular;
			MemoryStream memoryStream = new MemoryStream();
			int num2 = this.ᜅ(A_0);
			int num3 = A_0.LastIndexOf('/') + 1;
			int num4 = A_0.LastIndexOf('.') - num3;
			string text = A_0.Substring(num3, num4);
			text = new Guid(text).ToString(PdfNamedAction.b("ぽ", num));
			Stream stream = this.ᜀ.ᜈ()[num2].ᜐ();
			stream.Position = 0L;
			this.ᜀ(stream, memoryStream, text);
			BinaryReader binaryReader = new BinaryReader(memoryStream);
			try
			{
				for (;;)
				{
					spr\u1F9D spr_u1F9D = new spr\u1F9D(binaryReader);
					spr\u2355 spr_u = spr_u1F9D.\u1712();
					int num5 = 7;
					for (;;)
					{
						spr\u2355 spr_u3;
						switch (num5)
						{
						case 0:
						{
							spr\u2355 spr_u2;
							if (spr_u2.ᜁ())
							{
								num5 = 9;
								continue;
							}
							goto IL_0199;
						}
						case 1:
							goto IL_01C5;
						case 2:
							goto IL_01D1;
						case 3:
						{
							spr\u2355 spr_u2 = spr_u1F9D.\u1712();
							num5 = 0;
							continue;
						}
						case 4:
						{
							if (spr_u3.ᜀ())
							{
								num5 = 11;
								continue;
							}
							spr\u2355 spr_u4 = spr_u1F9D.\u1712();
							num5 = 8;
							continue;
						}
						case 5:
							goto IL_01C5;
						case 6:
							goto IL_01C5;
						case 7:
							if (spr_u.ᜀ())
							{
								num5 = 3;
								continue;
							}
							goto IL_0199;
						case 8:
						{
							spr\u2355 spr_u4;
							if (spr_u4.ᜁ())
							{
								num5 = 10;
								continue;
							}
							goto IL_01C5;
						}
						case 9:
							fontStyle = FontStyle.Bold | FontStyle.Italic;
							num5 = 1;
							continue;
						case 10:
							fontStyle = FontStyle.Italic;
							num5 = 5;
							continue;
						case 11:
							fontStyle = FontStyle.Bold;
							num5 = 6;
							continue;
						}
						break;
						IL_0199:
						spr_u3 = spr_u1F9D.\u1712();
						num5 = 4;
						continue;
						IL_01C5:
						num5 = 2;
					}
				}
				IL_01D1:;
			}
			finally
			{
				int num5 = 1;
				for (;;)
				{
					switch (num5)
					{
					case 0:
						((IDisposable)binaryReader).Dispose();
						num5 = 2;
						continue;
					case 2:
						goto IL_0212;
					}
					if (binaryReader != null)
					{
						num5 = 0;
						continue;
					}
					IL_0212:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0228;
					}
				}
				IL_0228:
				if (false)
				{
				}
			}
			return fontStyle;
		}
		}
	}

	// Token: 0x06001CFD RID: 7421 RVA: 0x00161F7C File Offset: 0x00160F7C
	private void ᜀ(Stream A_0, Stream A_1, string A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0047:
				byte[] array;
				int num;
				int num2;
				byte[] array2;
				int num3;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0189:
					array = new byte[32];
					A_0.Read(array, 0, 32);
					num = 0;
					num2 = 10;
					break;
				default:
					if (false)
					{
					}
					array2 = new byte[16];
					num3 = 0;
					num2 = 9;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00CA;
					case 1:
						if (num3 >= array2.Length)
						{
							num2 = 8;
							continue;
						}
						array2[num3] = Convert.ToByte(A_2.Substring(num3 * 2, 2), 16);
						num3++;
						num2 = 0;
						continue;
					case 2:
						goto IL_0118;
					case 3:
					{
						int num4;
						if ((num4 = A_0.Read(array, 0, 4096)) <= 0)
						{
							num2 = 2;
							continue;
						}
						A_1.Write(array, 0, num4);
						num2 = 5;
						continue;
					}
					case 4:
					{
						if (num >= 32)
						{
							num2 = 6;
							continue;
						}
						int num5 = array2.Length - num % array2.Length - 1;
						array[num] ^= array2[num5];
						num++;
						num2 = 7;
						continue;
					}
					case 5:
						goto IL_00ED;
					case 6:
						A_1.Write(array, 0, 32);
						array = new byte[4096];
						num2 = 11;
						continue;
					case 7:
						goto IL_00A8;
					case 8:
						goto IL_00E8;
					case 9:
						goto IL_00CA;
					case 10:
						goto IL_00A8;
					case 11:
						goto IL_00ED;
					}
					goto IL_0047;
					IL_00A8:
					num2 = 4;
					continue;
					IL_00CA:
					num2 = 1;
					continue;
					IL_00ED:
					num2 = 3;
				}
				IL_00E8:
				goto IL_0189;
			}
			IL_0118:
			if (true)
			{
			}
			return;
		}
	}

	// Token: 0x06001CFE RID: 7422 RVA: 0x00162140 File Offset: 0x00161140
	public Stream ᜂ(string A_0)
	{
		int num = 14;
		int num2 = this.ᜅ(A_0);
		if (num2 != -1)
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
				Stream stream = this.ᜀ.ᜈ()[num2].ᜐ();
				stream.Position = 0L;
				return stream;
			}
			}
		}
		if (true)
		{
		}
		throw new Exception(PdfNamedAction.b("\udf8bﺍ\uf58f\uf191ﶓ\uf095\uf197ﾙ\uf89b뺝튟잡힣즥\udda7\ud8a9쾫쮭邯\udcb1\udbb3습颷\udcb9펻쮽꺿ꛁ\ueac3", num));
	}

	// Token: 0x06001CFF RID: 7423 RVA: 0x001621C4 File Offset: 0x001611C4
	public void ᜇ()
	{
		for (;;)
		{
			this.ᜀ.ᜄ();
			this.ᜁ = null;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003A;
					default:
						if (false)
						{
						}
						this.ᜂ.Clear();
						num = 3;
						continue;
					}
					break;
				case 1:
					goto IL_003A;
				case 2:
					if (this.ᜃ != null)
					{
						num = 4;
						continue;
					}
					return;
				case 3:
					goto IL_008A;
				case 4:
					this.ᜃ.Clear();
					num = 5;
					continue;
				case 5:
					return;
				}
				break;
				IL_003A:
				if (this.ᜂ != null)
				{
					num = 0;
					continue;
				}
				IL_008A:
				if (true)
				{
				}
				num = 2;
			}
		}
	}

	// Token: 0x0400197C RID: 6524
	private sprᢽ ᜀ;

	// Token: 0x0400197D RID: 6525
	private FixedDocumentSequence ᜁ;

	// Token: 0x0400197E RID: 6526
	private List<FixedDocument> ᜂ;

	// Token: 0x0400197F RID: 6527
	private List<FixedPage> ᜃ;

	// Token: 0x04001980 RID: 6528
	private Dictionary<string, PdfTrueTypeFont> ᜄ;

	// Token: 0x04001981 RID: 6529
	private Regex ᜅ;
}
