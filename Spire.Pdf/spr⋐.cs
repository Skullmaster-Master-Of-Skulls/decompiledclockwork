using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Fonts.TrueType;

// Token: 0x02000B4A RID: 2890
internal class spr\u22D0
{
	// Token: 0x06005A82 RID: 23170 RVA: 0x00488608 File Offset: 0x00487608
	public spr\u22D0()
	{
		this.ᜂ = sprᡕ.ᜀ();
	}

	// Token: 0x06005A83 RID: 23171 RVA: 0x00488628 File Offset: 0x00487628
	public spr\u24A2 ᜀ(sprᣒ A_0, string A_1)
	{
		spr\u24A2 spr_u24A2;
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
			Stream stream = A_0.ᜁ();
			try
			{
				spr\u24A2 spr_u24A = this.ᜀ(stream, A_1);
				spr_u24A.ᜀ(A_0);
				spr_u24A2 = spr_u24A;
			}
			finally
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_0082;
					case 2:
						((IDisposable)stream).Dispose();
						num = 1;
						continue;
					}
					if (stream == null)
					{
						break;
					}
					num = 2;
				}
				IL_0082:;
			}
			break;
		}
		}
		return spr_u24A2;
	}

	// Token: 0x06005A84 RID: 23172 RVA: 0x004886CC File Offset: 0x004876CC
	public spr\u24A2 ᜀ(string A_0, string A_1)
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
		return this.ᜀ(new spr\u1A6C(A_0), A_1);
	}

	// Token: 0x06005A85 RID: 23173 RVA: 0x00488714 File Offset: 0x00487714
	public spr\u24A2 ᜀ(byte[] A_0, string A_1)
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
		return this.ᜀ(new sprᣝ(A_0), A_1);
	}

	// Token: 0x06005A86 RID: 23174 RVA: 0x0048875C File Offset: 0x0048775C
	private spr\u24A2 ᜀ(Stream A_0, string A_1)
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
		this.\u1712 = new spr\u244D(A_0);
		this.ᜁ(A_1);
		this.ᜋ();
		this.ᜈ();
		this.ᜇ();
		this.ᜊ();
		this.ᜉ();
		this.ᜆ();
		this.ᜅ();
		this.ᜄ();
		return this.ᜃ();
	}

	// Token: 0x06005A87 RID: 23175 RVA: 0x004887E0 File Offset: 0x004877E0
	internal spr\u2036[] ᜁ(sprᣒ A_0)
	{
		spr\u2036[] array;
		try
		{
			switch (0)
			{
			default:
				for (;;)
				{
					IL_000E:
					int num = 1;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_000E;
						default:
						{
							if (false)
							{
							}
							Stream stream;
							switch (num)
							{
							case 0:
								goto IL_018D;
							case 2:
								try
								{
									for (;;)
									{
										this.\u1712 = new spr\u244D(stream);
										num = 1;
										for (;;)
										{
											switch (num)
											{
											case 0:
												goto IL_0122;
											case 1:
												if (this.ᜁ())
												{
													num = 6;
													continue;
												}
												num = 3;
												continue;
											case 2:
												goto IL_00D1;
											case 3:
												if (this.ᜀ(0))
												{
													num = 5;
													continue;
												}
												array = new spr\u2036[0];
												num = 0;
												continue;
											case 4:
												goto IL_00E7;
											case 5:
											{
												spr\u2036 spr_u = this.ᜀ(A_0, false);
												array = new spr\u2036[] { spr_u };
												num = 2;
												continue;
											}
											case 6:
												array = this.ᜀ(A_0);
												num = 4;
												continue;
											}
											break;
										}
									}
									IL_00D1:
									IL_00E7:
									IL_0122:
									goto IL_0199;
								}
								finally
								{
									num = 1;
									for (;;)
									{
										switch (num)
										{
										case 0:
											((IDisposable)stream).Dispose();
											num = 2;
											continue;
										case 2:
											goto IL_015F;
										}
										if (stream == null)
										{
											break;
										}
										num = 0;
									}
									IL_015F:;
								}
								goto IL_0162;
							case 3:
								array = new spr\u2036[0];
								num = 0;
								continue;
							}
							if (!A_0.ᜀ())
							{
								num = 3;
								break;
							}
							IL_0162:
							stream = A_0.ᜁ();
							num = 2;
							break;
						}
						}
					}
				}
				IL_018D:
				break;
			}
		}
		catch (Exception)
		{
			array = new spr\u2036[0];
		}
		IL_0199:
		if (true)
		{
		}
		return array;
	}

	// Token: 0x06005A88 RID: 23176 RVA: 0x004889D0 File Offset: 0x004879D0
	private spr\u2036 ᜀ(sprᣒ A_0, bool A_1)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			bool flag;
			FontStyle fontStyle;
			string text;
			string text2;
			spr\u177C spr_u177C;
			spr\u177C spr_u177C2;
			for (;;)
			{
				this.ᜋ();
				this.ᜈ();
				this.ᜇ();
				flag = this.\u1712.ᜂ().ContainsKey(PdfNamedAction.b("잃삅캇ꪉ", num));
				fontStyle = this.ᜂ();
				text = this.ᜋ.ᜂ(NameString.FullFontName);
				text2 = this.ᜋ.ᜂ(NameString.FamilyName);
				spr_u177C = new spr\u177C(false);
				string[] array = this.ᜋ.ᜃ(NameString.FullFontName);
				int num2 = 0;
				int num3 = 4;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (num2 >= array.Length)
						{
							num3 = 6;
							continue;
						}
						goto IL_0111;
					case 1:
					{
						int num4;
						string[] array2;
						if (num4 >= array2.Length)
						{
							num3 = 5;
							continue;
						}
						string text3 = array2[num4];
						spr_u177C2[text3] = text3;
						num4++;
						num3 = 7;
						continue;
					}
					case 2:
						goto IL_0137;
					case 3:
						goto IL_0182;
					case 4:
						goto IL_0182;
					case 5:
						goto IL_0180;
					case 6:
					{
						spr_u177C2 = new spr\u177C(false);
						string[] array2 = this.ᜋ.ᜃ(NameString.FamilyName);
						int num4 = 0;
						num3 = 2;
						continue;
					}
					case 7:
						if (true)
						{
						}
						goto IL_0137;
					}
					break;
					IL_0111:
					string text4 = array[num2];
					spr_u177C[text4] = text4;
					num2++;
					num3 = 3;
					continue;
					IL_0137:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0111;
					default:
						if (false)
						{
						}
						num3 = 1;
						continue;
					}
					IL_0182:
					num3 = 0;
				}
			}
			IL_0180:
			return new spr\u2036(A_0, text, text2, spr_u177C, spr_u177C2, fontStyle, A_1, flag);
		}
		}
	}

	// Token: 0x06005A89 RID: 23177 RVA: 0x00488B98 File Offset: 0x00487B98
	private spr\u2036[] ᜀ(sprᣒ A_0)
	{
		int num = 5;
		ArrayList arrayList;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_00E8;
			case 1:
				goto IL_00C9;
			case 2:
				goto IL_00AB;
			case 3:
				goto IL_0067;
			case 4:
			{
				int num2;
				if (num2 >= this.ᜏ)
				{
					num = 0;
					continue;
				}
				this.\u1712.ᜄ().Position = (long)((ulong)this.ᜐ[num2]);
				this.\u1712.ᜃ();
				arrayList.Add(this.ᜀ(A_0, true));
				num2++;
				num = 2;
				continue;
			}
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00AB:
				break;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				if (this.ᜏ <= 0)
				{
					num = 3;
					continue;
				}
				arrayList = new ArrayList();
				int num2 = 0;
				num = 1;
				continue;
			}
			}
			IL_00C9:
			num = 4;
		}
		IL_0067:
		return new spr\u2036[0];
		IL_00E8:
		return (spr\u2036[])arrayList.ToArray(typeof(spr\u2036));
	}

	// Token: 0x06005A8A RID: 23178 RVA: 0x00488CA4 File Offset: 0x00487CA4
	private void ᜍ()
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 8;
			for (;;)
			{
				int num4;
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					goto IL_00EC;
				case 1:
					goto IL_00EC;
				case 2:
					goto IL_0068;
				case 3:
					goto IL_0063;
				case 4:
					goto IL_0068;
				case 5:
					return;
				case 6:
				{
					int num3;
					string[] array;
					if (num3 >= array.Length)
					{
						num2 = 7;
						continue;
					}
					string text = array[num3];
					this.ᜂ[text] = this.ᜐ[num4];
					num3++;
					num2 = 4;
					continue;
				}
				case 7:
					num4++;
					num2 = 1;
					continue;
				case 9:
				{
					if (num4 >= this.ᜏ)
					{
						num2 = 5;
						continue;
					}
					this.\u1712.ᜄ().Position = (long)((ulong)this.ᜐ[num4]);
					this.\u1712.ᜃ();
					this.\u1712.ᜁ(PdfNamedAction.b("\ue687\ueb89\ue18b\ueb8d", num));
					this.ᜀ();
					string[] array2 = this.ᜋ.ᜃ(NameString.FullFontName);
					string[] array = array2;
					int num3 = 0;
					num2 = 2;
					continue;
				}
				}
				if (this.ᜏ <= 0)
				{
					num2 = 3;
					continue;
				}
				num4 = 0;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0115;
				default:
					if (false)
					{
					}
					num2 = 0;
					continue;
				}
				IL_0068:
				num2 = 6;
				continue;
				IL_00EC:
				num2 = 9;
			}
			IL_0063:
			IL_0115:
			throw new InvalidOperationException(PdfNamedAction.b("쮇\ueb89\ue28bꦍ\ue48f늑\ue693\uf395聯ﺙ벛쪝\uf49f\ue1a1蒣쎥욧\udea9\udeab\ud7ad麯", num));
		}
		}
	}

	// Token: 0x06005A8B RID: 23179 RVA: 0x00488E5C File Offset: 0x00487E5C
	internal void ᜀ(spr\u24A2 A_0, Stream A_1)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				if (true)
				{
				}
				Stream stream;
				switch (num2)
				{
				case 0:
					goto IL_004C;
				case 2:
					try
					{
						this.\u1712 = new spr\u244D(stream);
						this.ᜁ(A_0.ᜑ());
						spr\u17D6 spr_u17D = new spr\u17D6(this.\u1712.ᜅ().ᜃ);
						IEnumerator enumerator = this.\u1712.ᜂ().Keys.GetEnumerator();
						try
						{
							num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_012D;
								case 2:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_00D0;
									default:
										if (false)
										{
										}
										break;
									}
									break;
								case 3:
									num2 = 0;
									continue;
								case 4:
								{
									if (!enumerator.MoveNext())
									{
										goto IL_00D0;
									}
									string text = (string)enumerator.Current;
									spr_u17D.ᜀ(text, this.\u1712.ᜀ(text));
									num2 = 2;
									continue;
								}
								}
								IL_00BF:
								num2 = 4;
								continue;
								goto IL_00BF;
								IL_00D0:
								num2 = 3;
							}
							IL_012D:;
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
										goto IL_0174;
									case 2:
										if (disposable != null)
										{
											num2 = 0;
											continue;
										}
										goto IL_0176;
									}
									break;
								}
							}
							IL_0174:
							IL_0176:;
						}
						spr_u17D.ᜀ(A_1);
						return;
					}
					finally
					{
						num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								((IDisposable)stream).Dispose();
								num2 = 1;
								continue;
							case 1:
								goto IL_01BB;
							}
							if (stream == null)
							{
								break;
							}
							num2 = 0;
						}
						IL_01BB:;
					}
					goto IL_01BE;
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				IL_01BE:
				stream = A_0.\u171C().ᜁ();
				num2 = 2;
			}
			IL_004C:
			throw new ArgumentNullException(PdfNamedAction.b("\ue582\uea84\ue986ﶈ", num));
		}
		}
	}

	// Token: 0x06005A8C RID: 23180 RVA: 0x00489098 File Offset: 0x00488098
	internal void ᜀ(spr\u24A2 A_0, sprᢚ A_1, sprᢚ A_2, Stream A_3)
	{
		int num = 0;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0264;
			case 1:
				if (A_2 == null)
				{
					num2 = 3;
					continue;
				}
				goto IL_0235;
			case 3:
				goto IL_0082;
			case 4:
				try
				{
					for (;;)
					{
						Stream stream;
						this.\u1712 = new spr\u244D(stream);
						this.ᜁ(A_0.ᜑ());
						this.ᜋ();
						this.ᜊ();
						this.ᜉ();
						this.ᜆ();
						this.ᜅ();
						this.ᜌ();
						spr\u1AD6 spr_u1AD = new spr\u1AD6(this.\u1712.ᜁ(), this.ᜄ.ᜀ());
						ushort num3 = (ushort)spr_u1AD.ᜀ(this.ᜀ(PdfNamedAction.b("ች\uef7f\ue181\ue583", num)), this.ᜀ(PdfNamedAction.b("\u197d\uec7fﮁ\ue283", num)), this.ᜆ, A_2);
						num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_015D;
							case 1:
								goto IL_01DA;
							case 2:
								if ((int)num3 != A_2.ᜁ())
								{
									num2 = 0;
									continue;
								}
								this.ᜎ = spr_u1AD.ᜃ();
								this.ᜌ = spr_u1AD.ᜂ();
								this.ᜍ = spr_u1AD.ᜄ();
								this.ᜉ.ᜍ = num3;
								this.ᜅ.ᜊ = num3;
								this.ᜃ.ᜀ(A_1);
								this.ᜑ.ᜁ(A_2);
								this.ᜀ(A_3);
								num2 = 1;
								continue;
							}
							break;
						}
					}
					IL_015D:
					throw new InvalidOperationException(PdfNamedAction.b("⭽\uee7f\ue781ﲃ\uf685\ued87\ue989\uf88b\ueb8d\uf48f늑\ue193\ue595ﶗﺙ벛劣첟\udba1풣캥\udba7誩쾫솭얯\udcb1삳鞵", num));
					IL_01DA:
					return;
				}
				finally
				{
					num2 = 1;
					for (;;)
					{
						Stream stream;
						switch (num2)
						{
						case 0:
							((IDisposable)stream).Dispose();
							goto IL_020E;
						case 2:
							goto IL_0218;
						}
						if (stream != null)
						{
							num2 = 0;
							continue;
						}
						goto IL_0218;
						IL_020E:
						num2 = 2;
						continue;
						IL_0218:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_020E;
						default:
							goto IL_022E;
						}
					}
					IL_022E:
					if (false)
					{
					}
				}
				goto IL_0235;
			case 5:
				goto IL_0040;
			case 6:
			{
				if (true)
				{
				}
				if (A_3 == null)
				{
					num2 = 0;
					continue;
				}
				Stream stream = A_0.\u171C().ᜁ();
				num2 = 4;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			num2 = 1;
			continue;
			IL_0235:
			num2 = 6;
		}
		IL_0040:
		throw new ArgumentNullException(PdfNamedAction.b("\u187d\uef7f\uec81\uf083", num));
		IL_0082:
		throw new ArgumentNullException(PdfNamedAction.b("ᅽ\uec7f\ue681킃\ue985욇\uef89ﮋ즍ﲏ\ueb91\ue493ﺕ톗\uf499\uf89bﮝ\ud89f잡힣", num));
		IL_0264:
		throw new ArgumentNullException(PdfNamedAction.b("\u1a7d\uf37f\uf681힃\uf285慎\uef89\ued8b\ue38d", num));
	}

	// Token: 0x06005A8D RID: 23181 RVA: 0x00489340 File Offset: 0x00488340
	internal void ᜀ(spr\u24A2 A_0, sprᢚ A_1, Stream A_2, bool A_3)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_02DD;
				case 1:
					if (A_1 == null)
					{
						num2 = 3;
						continue;
					}
					goto IL_02BF;
				case 3:
					goto IL_00A8;
				case 4:
					goto IL_0063;
				case 5:
				{
					if (A_2 == null)
					{
						num2 = 0;
						continue;
					}
					Stream stream = A_0.\u171C().ᜁ();
					num2 = 6;
					continue;
				}
				case 6:
					try
					{
						for (;;)
						{
							Stream stream;
							this.\u1712 = new spr\u244D(stream);
							this.ᜁ(A_0.ᜑ());
							this.\u1712.ᜁ(PdfNamedAction.b("첎힐햒떔", num));
							spr\u1A1B spr_u1A1B = spr\u1A1B.ᜀ(this.\u1712.ᜁ());
							spr_u1A1B.ᜀ(A_1);
							num2 = 4;
							for (;;)
							{
								int num3;
								switch (num2)
								{
								case 0:
								{
									string text;
									if (this.\u1712.ᜂ().ContainsKey(text))
									{
										num2 = 1;
										continue;
									}
									goto IL_01CD;
								}
								case 1:
								{
									string text;
									spr\u17D6 spr_u17D;
									spr_u17D.ᜀ(text, this.\u1712.ᜀ(text));
									num2 = 7;
									continue;
								}
								case 2:
								{
									spr\u17D6 spr_u17D;
									spr_u17D.ᜀ(A_2);
									num2 = 3;
									continue;
								}
								case 3:
									goto IL_0260;
								case 4:
								{
									if (A_3)
									{
										num2 = 9;
										continue;
									}
									spr\u17D6 spr_u17D = new spr\u17D6(this.\u1712.ᜅ().ᜃ);
									spr_u17D.ᜀ(PdfNamedAction.b("첎힐햒떔", num), spr_u1A1B.ᜂ());
									string[] array = spr\u22D0.ᜁ;
									num3 = 0;
									num2 = 10;
									continue;
								}
								case 5:
									goto IL_0227;
								case 6:
								{
									string[] array;
									if (num3 >= array.Length)
									{
										num2 = 2;
										continue;
									}
									string text = array[num3];
									num2 = 0;
									continue;
								}
								case 7:
									goto IL_01CD;
								case 8:
									goto IL_01A8;
								case 9:
									spr_u1A1B.ᜀ(A_2);
									num2 = 5;
									continue;
								case 10:
									goto IL_01A8;
								}
								break;
								IL_01A8:
								num2 = 6;
								continue;
								IL_01CD:
								num3++;
								num2 = 8;
							}
						}
						IL_0227:
						IL_0260:
						return;
					}
					finally
					{
						num2 = 2;
						for (;;)
						{
							Stream stream;
							switch (num2)
							{
							case 0:
								((IDisposable)stream).Dispose();
								goto IL_0297;
							case 1:
								goto IL_02A2;
							}
							if (stream != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_02A2;
							IL_0297:
							num2 = 1;
							continue;
							IL_02A2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0297;
							default:
								goto IL_02B8;
							}
						}
						IL_02B8:
						if (false)
						{
						}
					}
					goto IL_02BF;
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 1;
				continue;
				IL_02BF:
				num2 = 5;
			}
			IL_0063:
			throw new ArgumentNullException(PdfNamedAction.b("\ue98eﺐﶒ\ue194", num));
			IL_00A8:
			throw new ArgumentNullException(PdfNamedAction.b("搜\ue290\uf692\uf194킖\uf598\ue29a\ued9c\uf79e튠", num));
			IL_02DD:
			throw new ArgumentNullException(PdfNamedAction.b("\ueb8e\ue290\ue792요\ue396\ueb98ﺚﲜ\uf29e", num));
		}
		}
	}

	// Token: 0x06005A8E RID: 23182 RVA: 0x00489660 File Offset: 0x00488660
	internal Hashtable ᜀ(spr\u24A2 A_0, sprᢚ A_1, int A_2)
	{
		int num = 6;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				Stream stream = A_0.\u171C().ᜁ();
				num2 = 1;
				continue;
			}
			case 1:
				goto IL_0172;
			case 2:
				goto IL_003B;
			case 3:
				goto IL_014F;
			}
			if (A_0 == null)
			{
				num2 = 2;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_003B:
		if (true)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue283\ue985\ue687ﺉ", num));
		IL_010E:
		throw new ArgumentNullException(PdfNamedAction.b("\ueb83\uea85\uec87\ude89\ue38b삍\uf58f\ue591펓歹\ue197\uea99\uf49b힝캟욡솣\udea5춧\ud9a9", num));
		IL_014F:
		goto IL_010E;
		IL_0172:
		try
		{
			Stream stream;
			this.\u1712 = new spr\u244D(stream);
			this.ᜁ(A_0.ᜑ());
			this.ᜋ();
			spr\u1AD6 spr_u1AD = new spr\u1AD6(this.\u1712.ᜁ(), this.ᜄ.ᜀ());
			return spr_u1AD.ᜀ(this.ᜀ(PdfNamedAction.b("\ue883\ue985\ueb87\ueb89", num)), this.ᜀ(PdfNamedAction.b("\ue383\uea85\uf187\uec89", num)), A_1, A_2);
		}
		finally
		{
			num2 = 0;
			for (;;)
			{
				Stream stream;
				switch (num2)
				{
				case 1:
					((IDisposable)stream).Dispose();
					goto IL_00E7;
				case 2:
					goto IL_00F1;
				}
				if (stream != null)
				{
					num2 = 1;
					continue;
				}
				goto IL_00F1;
				IL_00E7:
				num2 = 2;
				continue;
				IL_00F1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E7;
				default:
					goto IL_0107;
				}
			}
			IL_0107:
			if (false)
			{
			}
		}
		goto IL_010E;
	}

	// Token: 0x06005A8F RID: 23183 RVA: 0x004897F8 File Offset: 0x004887F8
	private void ᜌ()
	{
		int num = 14;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		this.\u1712.ᜁ(PdfNamedAction.b("ﲋ\ue18d\ue38f\ue691", num));
		this.ᜑ = new spr\u20B4(this.\u1712.ᜁ());
	}

	// Token: 0x06005A90 RID: 23184 RVA: 0x0048986C File Offset: 0x0048886C
	private void ᜁ(string A_0)
	{
		int num = 14;
		for (;;)
		{
			this.ᜇ = false;
			int num2 = 5;
			for (;;)
			{
				uint num3;
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006E;
					default:
						goto IL_00C2;
					}
					break;
				case 1:
					return;
				case 2:
					if (true)
					{
					}
					goto IL_006E;
				case 3:
					if (!this.ᜀ((int)num3))
					{
						num2 = 0;
						continue;
					}
					return;
				case 4:
					if (this.ᜀ(0))
					{
						num2 = 1;
						continue;
					}
					goto IL_00CA;
				case 5:
					if (this.ᜁ())
					{
						num2 = 2;
						continue;
					}
					num2 = 4;
					continue;
				}
				break;
				IL_006E:
				this.ᜇ = true;
				this.ᜍ();
				num3 = (uint)this.ᜂ[A_0];
				num2 = 3;
			}
		}
		return;
		IL_00C2:
		if (false)
		{
		}
		throw new InvalidOperationException(PdfNamedAction.b("\ud88b\ue68d\uf58f늑삓슕\udb97몙瀞\uf19d캟횡蒣쾥\udba7誩얫삭욯펱\ud8b3\udfb5\udcb7钹", num));
		IL_00CA:
		throw new InvalidOperationException(PdfNamedAction.b("\ud88b\ue68d\uf58f늑\uf293ﾕ\uf497ﾙ벛\uf79d펟芡쪣즥\udca7誩\udeab쮭펯\uddb1펳\ud8b5톷삹\ud9bb\udabd\ue0bfꏁ럃\ue6c5꧇\ueac9飋髍雏\uf2d1믓ꓕ\uf8d7軙裛鷝샟蓡诣裥鳧쓩", num));
	}

	// Token: 0x06005A91 RID: 23185 RVA: 0x00489978 File Offset: 0x00488978
	private bool ᜀ(int A_0)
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
		this.\u1712.ᜄ().Position = (long)A_0;
		return this.\u1712.ᜀ();
	}

	// Token: 0x06005A92 RID: 23186 RVA: 0x004899D0 File Offset: 0x004889D0
	private void ᜋ()
	{
		int num = 5;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.\u1712.ᜁ(PdfNamedAction.b("\ueb82\ue084\ue686\ued88", num));
		this.ᜄ = spr\u24AA.ᜀ(this.\u1712.ᜁ());
	}

	// Token: 0x06005A93 RID: 23187 RVA: 0x00489A44 File Offset: 0x00488A44
	private void ᜊ()
	{
		int num = 7;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		this.\u1712.ᜁ(PdfNamedAction.b("\ued84\uef86\uec88\uea8a", num));
		this.ᜅ = new spr\u21B6(this.\u1712.ᜁ());
	}

	// Token: 0x06005A94 RID: 23188 RVA: 0x00489AB8 File Offset: 0x00488AB8
	private void ᜉ()
	{
		int num = 18;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		this.\u1712.ᜁ(PdfNamedAction.b("ﶏ\uf391\uec93\ue695", num));
		this.ᜉ = new spr᭔(this.\u1712.ᜁ());
	}

	// Token: 0x06005A95 RID: 23189 RVA: 0x00489B2C File Offset: 0x00488B2C
	private void ᜈ()
	{
		int num = 7;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		this.\u1712.ᜁ(PdfNamedAction.b("\ueb84\ue686\ue488\uee8a", num));
		this.ᜀ();
	}

	// Token: 0x06005A96 RID: 23190 RVA: 0x00489B90 File Offset: 0x00488B90
	private void ᜇ()
	{
		int num = 15;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.\u1712.ᜁ(PdfNamedAction.b("슌\udc8e뺐ꆒ", num));
		this.ᜊ = new spr\u24B2(this.\u1712.ᜁ());
	}

	// Token: 0x06005A97 RID: 23191 RVA: 0x00489C04 File Offset: 0x00488C04
	private void ᜆ()
	{
		int num = 14;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (this.ᜉ == null)
				{
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				goto IL_00AB;
			case 1:
				goto IL_006F;
			case 2:
				goto IL_0039;
			}
			if (this.ᜅ == null)
			{
				num2 = 2;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_0039:
		throw new InvalidOperationException(PdfNamedAction.b("슋\ueb8d\uf58f\uf691뒓\ue295\uf797몙\uee9bﮝ솟욡蒣캥잧\ud8a9얫풭\udfaf\udcb1삳ힵ풷骹풻\udbbdꆿꛁꇃ듅\ue8c7곉ꗋ볍ꏏꛑ䀘", num));
		IL_006F:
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
		throw new InvalidOperationException(PdfNamedAction.b("슋\ueb8d\uf58f\uf691뒓\ue295\uf797몙\uee9bﮝ솟욡蒣쮥즧튩얫쎭얯\udfb1钳욵쪷햹\udabbힽ겿ꟁ\ue4c3ꃅꇇ룉뿋뫍ﻏ", num));
		IL_00AB:
		this.\u1712.ᜁ(PdfNamedAction.b("\ue48b\ue38d\ue48f\uea91", num));
		this.ᜆ = new spr\u2186(this.\u1712.ᜁ(), (int)this.ᜅ.ᜊ, (int)this.ᜉ.ᜍ);
	}

	// Token: 0x06005A98 RID: 23192 RVA: 0x00489D04 File Offset: 0x00488D04
	private void ᜅ()
	{
		int num = 12;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		this.\u1712.ᜁ(PdfNamedAction.b("\ue989\ue18b\uef8d\ue08f", num));
		this.ᜃ = sprᦥ.ᜀ(this.\u1712.ᜁ());
	}

	// Token: 0x06005A99 RID: 23193 RVA: 0x00489D78 File Offset: 0x00488D78
	private void ᜄ()
	{
		int num = 9;
		if (true)
		{
		}
		if (this.\u1712.ᜂ().ContainsKey(PdfNamedAction.b("\uec86\uec88力\ue38c", num)))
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
				this.\u1712.ᜁ(PdfNamedAction.b("\uec86\uec88力\ue38c", num));
				this.ᜈ = sprᣅ.ᜀ(this.\u1712.ᜁ());
				return;
			}
		}
		this.ᜈ = new sprᣅ();
	}

	// Token: 0x06005A9A RID: 23194 RVA: 0x00489E1C File Offset: 0x00488E1C
	private spr\u24A2 ᜃ()
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			spr\u24A2 spr_u24A;
			for (;;)
			{
				spr_u24A = new spr\u24A2();
				spr_u24A.ᜁ(this.ᜇ);
				int num2 = 14;
				for (;;)
				{
					int num3;
					int num6;
					int num7;
					int num8;
					switch (num2)
					{
					case 0:
					{
						IL_00C3:
						int num4;
						num3 = num4;
						goto IL_0351;
					}
					case 1:
						spr_u24A.ᜂ((int)this.ᜊ.ᜉ);
						spr_u24A.ᜄ((int)(-(int)this.ᜊ.ᜊ));
						spr_u24A.ᜉ((int)(this.ᜊ.ᜉ - this.ᜊ.ᜊ + this.ᜊ.ᜋ));
						num2 = 15;
						continue;
					case 2:
						goto IL_02C8;
					case 3:
					{
						int num4;
						if (num4 <= 0)
						{
							num2 = 16;
							continue;
						}
						num2 = 0;
						continue;
					}
					case 4:
						num3 = 0;
						goto IL_0351;
					case 5:
						goto IL_02B0;
					case 6:
						goto IL_039B;
					case 7:
						if (this.ᜊ.ᜃ())
						{
							num2 = 17;
							continue;
						}
						goto IL_0180;
					case 8:
						goto IL_039B;
					case 9:
						spr_u24A.ᜂ((int)this.ᜊ.\u171A);
						spr_u24A.ᜄ((int)this.ᜊ.\u171B);
						spr_u24A.ᜉ((int)(this.ᜊ.\u171A + this.ᜊ.\u171B));
						num2 = 6;
						continue;
					case 10:
					{
						if (this.ᜊ.ᜀ())
						{
							num2 = 1;
							continue;
						}
						spr_u24A.ᜂ((int)this.ᜊ.\u171A);
						spr_u24A.ᜄ((int)this.ᜊ.\u171B);
						int num5 = Math.Max(0, (int)(this.ᜅ.ᜆ - (short)(this.ᜊ.\u171A + this.ᜊ.\u171B - (ushort)(this.ᜅ.ᜁ - this.ᜅ.ᜅ))));
						spr_u24A.ᜉ((int)(this.ᜊ.\u171A + this.ᜊ.\u171B) + num5);
						num2 = 8;
						continue;
					}
					case 11:
						spr_u24A.ᜂ(true);
						num2 = 2;
						continue;
					case 12:
						goto IL_0180;
					case 13:
						if (spr_u24A.ᜎ())
						{
							num2 = 9;
							continue;
						}
						num2 = 10;
						continue;
					case 14:
						if (this.\u1712.ᜂ().ContainsKey(PdfNamedAction.b("㵽왿쒁ꒃ", num)))
						{
							num2 = 11;
							continue;
						}
						goto IL_02C8;
					case 15:
						goto IL_039B;
					case 16:
						if (true)
						{
						}
						num2 = 4;
						continue;
					case 17:
					{
						num6 = spr_u24A.\u171A() + spr_u24A.ᜆ() - (int)this.ᜄ.ᜋ;
						num7 = num6 / 2;
						num8 = num6 - num7;
						int num4 = (int)(0.3 * (double)(spr_u24A.\u171A() + spr_u24A.ᜆ()));
						num4 -= num6;
						num2 = 3;
						continue;
					}
					}
					break;
					IL_0180:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C3;
					default:
						if (false)
						{
						}
						spr_u24A.ᜀ((float)(-(float)Math.Atan2((double)this.ᜅ.ᜄ, (double)this.ᜅ.ᜃ) * 180.0 / 3.141592653589793));
						spr_u24A.ᜍ((int)this.ᜊ.ᜟ);
						spr_u24A.ᜎ((int)this.ᜊ.\u171E);
						spr_u24A.ᜌ((int)this.ᜊ.ᜣ);
						spr_u24A.ᜆ((int)this.ᜊ.ᜢ);
						spr_u24A.ᜅ((int)this.ᜊ.ᜧ);
						spr_u24A.ᜏ((int)this.ᜊ.ᜦ);
						spr_u24A.ᜀ(this.ᜂ());
						spr_u24A.ᜁ((int)this.ᜊ.ᜇ);
						spr_u24A.ᜄ(this.ᜃ.ᜁ() | this.ᜊ.ᜂ());
						spr_u24A.ᜀ(this.ᜃ.ᜀ(this.ᜆ, spr_u24A.ᜠ(), this.\u1713));
						spr_u24A.ᜀ(this.ᜃ);
						num2 = 5;
						continue;
					}
					IL_02C8:
					spr_u24A.ᜃ((int)this.ᜄ.ᜋ);
					spr_u24A.ᜋ((int)this.ᜄ.ᜎ);
					spr_u24A.ᜊ((int)this.ᜄ.ᜐ);
					spr_u24A.ᜈ((int)this.ᜄ.ᜍ);
					spr_u24A.ᜇ((int)this.ᜄ.ᜏ);
					spr_u24A.ᜀ(this.ᜋ);
					num2 = 13;
					continue;
					IL_0351:
					num6 = num3;
					spr\u24A2 spr_u24A2 = spr_u24A;
					spr_u24A2.ᜂ(spr_u24A2.\u171A() + num7);
					spr\u24A2 spr_u24A3 = spr_u24A;
					spr_u24A3.ᜄ(spr_u24A3.ᜆ() + num8);
					spr_u24A.ᜉ(spr_u24A.\u171A() + spr_u24A.ᜆ() + num6);
					num2 = 12;
					continue;
					IL_039B:
					num2 = 7;
				}
			}
			IL_02B0:
			spr_u24A.ᜀ((this.ᜊ.ᜅ & 4) != 0 && (this.ᜊ.ᜅ & 8) == 0);
			spr_u24A.ᜀ(this.ᜈ.ᜀ());
			return spr_u24A;
		}
		}
	}

	// Token: 0x06005A9B RID: 23195 RVA: 0x0048A374 File Offset: 0x00489374
	private FontStyle ᜂ()
	{
		int num = 12;
		int num2 = 8;
		FontStyle fontStyle2;
		for (;;)
		{
			string text;
			FontStyle fontStyle;
			switch (num2)
			{
			case 0:
				if (spr\u1CC6.ᜀ(text, PdfNamedAction.b("쎉\uf88b\uef8dﲏﮑ\uf793", num), true))
				{
					num2 = 6;
					continue;
				}
				goto IL_0136;
			case 1:
				goto IL_00DF;
			case 2:
				if (spr\u1CC6.ᜀ(text, PdfNamedAction.b("좉\ue38b\ue28d\uf48f", num), true))
				{
					num2 = 4;
					continue;
				}
				goto IL_00E1;
			case 3:
				fontStyle = this.ᜄ.ᜁ();
				goto IL_0082;
			case 4:
				fontStyle2 |= FontStyle.Bold;
				num2 = 7;
				continue;
			case 5:
				fontStyle = this.ᜊ.ᜁ();
				goto IL_0082;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					fontStyle2 |= FontStyle.Italic;
					num2 = 1;
					continue;
				}
				break;
			case 7:
				goto IL_00E1;
			case 9:
				num2 = 5;
				continue;
			}
			if (this.ᜊ.ᜄ != 0)
			{
				num2 = 9;
				continue;
			}
			num2 = 3;
			continue;
			IL_0082:
			fontStyle2 = fontStyle;
			text = this.ᜋ.ᜁ(NameString.SubFamilyName);
			num2 = 2;
			continue;
			IL_00E1:
			num2 = 0;
		}
		IL_00DF:
		IL_0136:
		if (true)
		{
		}
		return fontStyle2;
	}

	// Token: 0x06005A9C RID: 23196 RVA: 0x0048A4C0 File Offset: 0x004894C0
	private spr\u22EB ᜀ(string A_0)
	{
		int num = 15;
		spr\u22EB spr_u22EB = (spr\u22EB)this.\u1712.ᜂ()[A_0];
		if (spr_u22EB != null)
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
				return spr_u22EB;
			}
		}
		throw new InvalidOperationException(string.Format(PdfNamedAction.b("캌\uee8eﾐﶒ杖\ue396릘ﶚ\uf49c\uf19e얠莢톤욦쮨잪좬辮隰좲薴쪶麸鮺풼톾\ue1c0럂귄ꋆ\ue9c8귊ꋌꇎꗐ\uf3d2돔뻖뗘뻚\uf3dc", num), A_0));
	}

	// Token: 0x06005A9D RID: 23197 RVA: 0x0048A53C File Offset: 0x0048953C
	private bool ᜁ()
	{
		int num = 19;
		for (;;)
		{
			this.\u1712.ᜁ().ᜂ().Position = 0L;
			string text = new string(this.\u1712.ᜁ().ᜀ(4));
			int num2 = 0;
			for (;;)
			{
				int num4;
				switch (num2)
				{
				case 0:
				{
					if (text != PdfNamedAction.b("\ue590\ue792\uf694\uf196", num))
					{
						num2 = 1;
						continue;
					}
					int num3 = this.\u1712.ᜁ().ᜁ();
					num2 = 8;
					continue;
				}
				case 1:
					return false;
				case 2:
					goto IL_00A4;
				case 3:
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
						return false;
					default:
						if (false)
						{
						}
						num2 = 12;
						continue;
					}
					break;
				case 5:
					if (num4 >= this.ᜏ)
					{
						num2 = 4;
						continue;
					}
					this.ᜐ[num4] = this.\u1712.ᜁ().ᜄ();
					num4++;
					num2 = 10;
					continue;
				case 6:
					goto IL_01EF;
				case 7:
				{
					int num3;
					if (num3 != 131072)
					{
						num2 = 11;
						continue;
					}
					goto IL_00EC;
				}
				case 8:
				{
					int num3;
					if (num3 != 65536)
					{
						num2 = 3;
						continue;
					}
					goto IL_00EC;
				}
				case 9:
					this.\u1712.ᜁ().ᜄ();
					this.\u1712.ᜁ().ᜄ();
					this.\u1712.ᜁ().ᜄ();
					num2 = 6;
					continue;
				case 10:
					goto IL_00A4;
				case 11:
					goto IL_0214;
				case 12:
				{
					int num3;
					if (131072 == num3)
					{
						num2 = 9;
						continue;
					}
					return true;
				}
				}
				break;
				IL_00A4:
				num2 = 5;
				continue;
				IL_00EC:
				this.ᜏ = this.\u1712.ᜁ().ᜁ();
				this.ᜐ = new uint[this.ᜏ];
				num4 = 0;
				num2 = 2;
			}
		}
		return false;
		IL_01EF:
		return true;
		IL_0214:
		return false;
	}

	// Token: 0x06005A9E RID: 23198 RVA: 0x0048A760 File Offset: 0x00489760
	private void ᜀ()
	{
		int num = 5;
		switch (0)
		{
		default:
			for (;;)
			{
				long position = this.\u1712.ᜁ().ᜂ().Position;
				ushort num2 = this.\u1712.ᜁ().ᜆ();
				int num3 = 34;
				for (;;)
				{
					string text;
					Encoding encoding;
					int num12;
					switch (num3)
					{
					case 0:
						num3 = 12;
						continue;
					case 1:
						text = PdfNamedAction.b("\uf682\uf684ꪆ\ue888\uf88a\uee8c\ue68e\uf890", num);
						num3 = 2;
						continue;
					case 2:
						goto IL_0237;
					case 3:
						goto IL_0237;
					case 4:
						num3 = 40;
						continue;
					case 5:
						goto IL_024C;
					case 6:
						num3 = 28;
						continue;
					case 7:
						goto IL_010C;
					case 8:
						text = PdfNamedAction.b("쪂횄좆ꒈ몊붌릎ꖐꖒ뢔슖\uda98좚난궞", num);
						num3 = 14;
						continue;
					case 9:
					{
						int num4 = (int)this.\u1712.ᜁ().ᜂ().Position;
						ushort num5;
						int num6;
						this.\u1712.ᜁ().ᜂ().Position = position + (long)((ulong)num5) + (long)num6;
						int num7;
						byte[] array = this.\u1712.ᜁ().ᜁ(num7);
						string @string = encoding.GetString(array);
						int num8;
						int num9;
						this.ᜋ.ᜀ((NameString)num8, num9, @string);
						this.\u1712.ᜁ().ᜂ().Position = (long)num4;
						num3 = 19;
						continue;
					}
					case 10:
						goto IL_0178;
					case 11:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_024C;
						default:
						{
							if (false)
							{
							}
							int num10;
							if (num10 == 1)
							{
								num3 = 8;
								continue;
							}
							num3 = 39;
							continue;
						}
						}
						break;
					case 12:
					{
						int num10;
						if (num10 == 25)
						{
							num3 = 23;
							continue;
						}
						goto IL_02CB;
					}
					case 13:
						goto IL_02CB;
					case 14:
						goto IL_0237;
					case 15:
						num3 = 35;
						continue;
					case 16:
					{
						int num10;
						if (num10 != 1)
						{
							num3 = 15;
							continue;
						}
						goto IL_0178;
					}
					case 17:
					{
						int num10;
						if (num10 != 3)
						{
							num3 = 0;
							continue;
						}
						goto IL_0426;
					}
					case 18:
						goto IL_02EF;
					case 19:
						goto IL_024E;
					case 20:
						return;
					case 21:
						num3 = 17;
						continue;
					case 22:
					{
						int num10;
						if (num10 != 0)
						{
							num3 = 31;
							continue;
						}
						goto IL_0426;
					}
					case 23:
						goto IL_0426;
					case 24:
					{
						int num10;
						if (num10 == 0)
						{
							num3 = 10;
							continue;
						}
						goto IL_02CB;
					}
					case 25:
						if (encoding != null)
						{
							num3 = 9;
							continue;
						}
						goto IL_024E;
					case 26:
					{
						int num11;
						switch (num11)
						{
						case 0:
							encoding = Encoding.BigEndianUnicode;
							num3 = 30;
							continue;
						case 1:
							num3 = 22;
							continue;
						case 2:
							text = PdfNamedAction.b("쪂횄좆ꒈ뎊떌몎ꢐ뺒꒔", num);
							if (true)
							{
							}
							num3 = 38;
							continue;
						case 3:
							num3 = 16;
							continue;
						default:
							num3 = 6;
							continue;
						}
						break;
					}
					case 27:
						goto IL_02EF;
					case 28:
						goto IL_02CB;
					case 29:
						num3 = 24;
						continue;
					case 30:
						goto IL_02CB;
					case 31:
						num3 = 37;
						continue;
					case 32:
						text = PdfNamedAction.b("쪂횄좆ꒈ뎊떌몎ꢐ뺒꒔", num);
						num3 = 3;
						continue;
					case 33:
					{
						ushort num13;
						if (num12 >= (int)num13)
						{
							num3 = 20;
							continue;
						}
						int num14 = (int)this.\u1712.ᜁ().ᜆ();
						int num10 = (int)this.\u1712.ᜁ().ᜆ();
						int num9 = (int)this.\u1712.ᜁ().ᜆ();
						int num8 = (int)this.\u1712.ᜁ().ᜆ();
						int num7 = (int)this.\u1712.ᜁ().ᜆ();
						int num6 = (int)this.\u1712.ᜁ().ᜆ();
						encoding = null;
						int num11 = num14;
						num3 = 26;
						continue;
					}
					case 34:
					{
						if (num2 != 0)
						{
							num3 = 7;
							continue;
						}
						ushort num13 = this.\u1712.ᜁ().ᜆ();
						ushort num5 = this.\u1712.ᜁ().ᜆ();
						this.ᜋ = new spr\u22F4();
						num12 = 0;
						num3 = 27;
						continue;
					}
					case 35:
					{
						int num10;
						if (num10 != 10)
						{
							num3 = 29;
							continue;
						}
						goto IL_0178;
					}
					case 36:
						goto IL_02CB;
					case 37:
					{
						int num10;
						if (num10 != 1)
						{
							num3 = 4;
							continue;
						}
						goto IL_0426;
					}
					case 38:
					{
						int num10;
						if (num10 == 0)
						{
							num3 = 1;
							continue;
						}
						num3 = 11;
						continue;
					}
					case 39:
					{
						int num10;
						if (num10 == 2)
						{
							num3 = 32;
							continue;
						}
						goto IL_0237;
					}
					case 40:
					{
						int num10;
						if (num10 != 2)
						{
							num3 = 21;
							continue;
						}
						goto IL_0426;
					}
					}
					break;
					IL_0178:
					encoding = Encoding.BigEndianUnicode;
					num3 = 13;
					continue;
					IL_0237:
					encoding = Encoding.GetEncoding(text);
					num3 = 5;
					continue;
					IL_024E:
					num12++;
					num3 = 18;
					continue;
					IL_02CB:
					num3 = 25;
					continue;
					IL_024C:
					goto IL_02CB;
					IL_02EF:
					num3 = 33;
					continue;
					IL_0426:
					encoding = Encoding.GetEncoding(1252);
					num3 = 36;
				}
			}
			IL_010C:
			throw new InvalidOperationException(PdfNamedAction.b("횂\ueb84\uf486ﲈﮊﶌ\ue08e\ue390\ue792\uf094\uf396릘햚ﲜ\uf29e쒠莢톤욦쮨잪좬辮ힰ\udcb2잴\udab6\ud8b8쾺鎼", num));
		}
	}

	// Token: 0x06005A9F RID: 23199 RVA: 0x0048AD08 File Offset: 0x00489D08
	private void ᜀ(Stream A_0)
	{
		int num = 1;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		spr\u17D6 spr_u17D = new spr\u17D6(this.\u1712.ᜅ().ᜃ);
		this.ᜀ(spr_u17D, PdfNamedAction.b("\u177e\ue480\ue282\ue184", num));
		this.ᜀ(spr_u17D, PdfNamedAction.b("\u177e\ue980\ue682\ue484", num), this.ᜅ.ᜃ());
		this.ᜀ(spr_u17D, PdfNamedAction.b("ቾ\ue080ﮂ\uf584", num), this.ᜉ.ᜃ());
		this.ᜀ(spr_u17D, PdfNamedAction.b("\u177e\uec80\uf782ﶄ", num), this.ᜍ.ToArray());
		this.ᜀ(spr_u17D, PdfNamedAction.b("\u197e\uf180\ue482\ue884", num));
		this.ᜀ(spr_u17D, PdfNamedAction.b("\u0f7e\uf380\ue682\uf584", num));
		this.ᜀ(spr_u17D, PdfNamedAction.b("᱾\uf780\uf782ꖄ", num));
		this.ᜀ(spr_u17D, PdfNamedAction.b("\u137e\uee80\ue082\ue484", num), this.ᜎ.ToArray());
		this.ᜀ(spr_u17D, PdfNamedAction.b("\u187e\ued80廒\ue384", num), this.ᜌ.ToArray());
		this.ᜀ(spr_u17D, PdfNamedAction.b("᱾\uec80\ue282\uf584", num), this.ᜃ.ᜃ());
		this.ᜀ(spr_u17D, PdfNamedAction.b("ま튀겂랄", num));
		this.ᜀ(spr_u17D, PdfNamedAction.b("ᅾ\ue080\uee82\ue084", num));
		this.ᜀ(spr_u17D, PdfNamedAction.b("\u0f7e\uee80\uf082\uf184", num), this.ᜑ.ᜃ());
		spr_u17D.ᜀ(A_0);
	}

	// Token: 0x06005AA0 RID: 23200 RVA: 0x0048AEC8 File Offset: 0x00489EC8
	private void ᜀ(spr\u17D6 A_0, string A_1)
	{
		int num = 2;
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003F;
				default:
					goto IL_007C;
				}
				break;
			case 1:
				goto IL_003F;
			}
			if (this.\u1712.ᜂ().ContainsKey(A_1))
			{
				num = 1;
				continue;
			}
			return;
			IL_003F:
			A_0.ᜀ(A_1, this.\u1712.ᜀ(A_1));
			num = 0;
		}
		IL_007C:
		if (false)
		{
		}
	}

	// Token: 0x06005AA1 RID: 23201 RVA: 0x0048AF5C File Offset: 0x00489F5C
	private void ᜀ(spr\u17D6 A_0, string A_1, byte[] A_2)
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
		A_0.ᜀ(A_1, A_2);
	}

	// Token: 0x06005AA2 RID: 23202 RVA: 0x0048AFA0 File Offset: 0x00489FA0
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u22D0()
	{
		int num = 6;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u22D0.ᜁ = new string[]
		{
			PdfNamedAction.b("\uec83\ue385\ue987\uee89", num),
			PdfNamedAction.b("\uec83\uee85\ued87\ueb89", num),
			PdfNamedAction.b("\uec83\ueb85ﲇ\uf289", num),
			PdfNamedAction.b("\ue983\ue785\uf087憎", num),
			PdfNamedAction.b("\ue783\ueb85\ue987憎", num),
			PdfNamedAction.b("쮃햅ꞇ뢉", num),
			PdfNamedAction.b("\uea83\ue785\ue587\uef89", num),
			PdfNamedAction.b("\uf483\ue985ﮇﺉ", num)
		};
	}

	// Token: 0x04003F40 RID: 16192
	internal spr\u2047 ᜀ;

	// Token: 0x04003F41 RID: 16193
	private static readonly string[] ᜁ;

	// Token: 0x04003F42 RID: 16194
	private readonly IDictionary ᜂ;

	// Token: 0x04003F43 RID: 16195
	private sprᦥ ᜃ;

	// Token: 0x04003F44 RID: 16196
	private spr\u24AA ᜄ;

	// Token: 0x04003F45 RID: 16197
	private spr\u21B6 ᜅ;

	// Token: 0x04003F46 RID: 16198
	private spr\u2186 ᜆ;

	// Token: 0x04003F47 RID: 16199
	private bool ᜇ;

	// Token: 0x04003F48 RID: 16200
	private sprᣅ ᜈ;

	// Token: 0x04003F49 RID: 16201
	private spr᭔ ᜉ;

	// Token: 0x04003F4A RID: 16202
	private spr\u24B2 ᜊ;

	// Token: 0x04003F4B RID: 16203
	private spr\u22F4 ᜋ;

	// Token: 0x04003F4C RID: 16204
	private MemoryStream ᜌ;

	// Token: 0x04003F4D RID: 16205
	private MemoryStream ᜍ;

	// Token: 0x04003F4E RID: 16206
	private MemoryStream ᜎ;

	// Token: 0x04003F4F RID: 16207
	private int ᜏ;

	// Token: 0x04003F50 RID: 16208
	private uint[] ᜐ;

	// Token: 0x04003F51 RID: 16209
	private spr\u20B4 ᜑ;

	// Token: 0x04003F52 RID: 16210
	private spr\u244D \u1712;

	// Token: 0x04003F53 RID: 16211
	internal Dictionary<char, int> \u1713;
}
