using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Schema;
using Spire.CompoundFile.Doc;
using Spire.Doc;
using Spire.Doc.Collections;
using Spire.Doc.Documents;
using Spire.Doc.Fields;
using Spire.Doc.Formatting;
using Spire.Doc.Interface;

// Token: 0x020003B0 RID: 944
internal class spr\u1DE8 : spr\u2477
{
	// Token: 0x0600350D RID: 13581 RVA: 0x0030DDE8 File Offset: 0x0030CDE8
	protected string ᜍ()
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
		return this.\u1715;
	}

	// Token: 0x0600350E RID: 13582 RVA: 0x0030DE2C File Offset: 0x0030CE2C
	protected void \u1712(string A_0)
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
		this.\u1715 = A_0;
	}

	// Token: 0x0600350F RID: 13583 RVA: 0x0030DE70 File Offset: 0x0030CE70
	protected spr\u1DE8.ᜂ ᜌ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				if (this.\u171A == null)
				{
					if (true)
					{
					}
					num = 2;
					continue;
				}
				goto IL_00A8;
			case 2:
				this.\u171A = new spr\u1DE8.ᜂ();
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A8;
				default:
					if (false)
					{
					}
					num = 4;
					continue;
				}
				break;
			case 3:
				goto IL_003A;
			case 4:
				goto IL_0075;
			}
			if (this.ᜍ.Count > 0)
			{
				num = 3;
			}
			else
			{
				num = 1;
			}
		}
		IL_003A:
		return this.ᜍ.Peek();
		IL_0075:
		IL_00A8:
		return this.\u171A;
	}

	// Token: 0x06003510 RID: 13584 RVA: 0x0030DF2C File Offset: 0x0030CF2C
	protected void ᜀ(spr\u1DE8.ᜂ A_0)
	{
		if (this.ᜍ.Count > 0)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0026;
				}
			}
			IL_0026:
			if (false)
			{
			}
			if (true)
			{
			}
			this.ᜍ.Pop();
			this.ᜍ.Push(A_0);
			return;
		}
		this.\u171A = A_0;
	}

	// Token: 0x06003511 RID: 13585 RVA: 0x0030DF98 File Offset: 0x0030CF98
	protected Paragraph ᜋ()
	{
		int num = 6;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0106;
			case 1:
				if (this.ᜨ != null)
				{
					num = 5;
					continue;
				}
				goto IL_0112;
			case 2:
				goto IL_0043;
			case 3:
				goto IL_0045;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0043;
				default:
					if (false)
					{
					}
					this.ᜂ();
					num = 3;
					continue;
				}
				break;
			case 5:
				this.\u1712.ᜀ(this.ᜨ);
				num = 0;
				continue;
			case 7:
				if (this.ᜥ)
				{
					num = 4;
					continue;
				}
				goto IL_0045;
			}
			if (this.\u1712 == null)
			{
				num = 2;
				continue;
			}
			break;
			IL_0045:
			num = 1;
			continue;
			IL_0043:
			this.\u1712 = new Paragraph(this.ᜏ.Document);
			this.ᜏ.Add(this.\u1712);
			if (true)
			{
			}
			num = 7;
		}
		IL_0106:
		IL_0112:
		return this.\u1712;
	}

	// Token: 0x06003512 RID: 13586 RVA: 0x0030E0C0 File Offset: 0x0030D0C0
	private Stack<ListStyle> ᜊ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_006F;
			case 1:
				this.\u1719 = new Stack<ListStyle>();
				num = 0;
				continue;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006F;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					break;
				}
				break;
			}
			if (this.\u1719 != null)
			{
				break;
			}
			num = 1;
		}
		IL_006F:
		return this.\u1719;
	}

	// Token: 0x06003513 RID: 13587 RVA: 0x0030E144 File Offset: 0x0030D144
	private ListStyle ᜉ()
	{
		int num = 2;
		for (;;)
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
				switch (num)
				{
				case 0:
					goto IL_007F;
				case 1:
					goto IL_0060;
				case 3:
					num = 1;
					continue;
				}
				if (this.\u1719 != null)
				{
					num = 3;
					continue;
				}
				goto IL_0056;
			}
			IL_0060:
			if (this.\u1719.Count != 0)
			{
				goto IL_0081;
			}
			num = 0;
		}
		IL_0056:
		return null;
		IL_007F:
		goto IL_0056;
		IL_0081:
		return this.\u1719.Peek();
	}

	// Token: 0x06003514 RID: 13588 RVA: 0x0030E1E0 File Offset: 0x0030D1E0
	private string ᜀ(XmlElement A_0)
	{
		int num = 12;
		switch (0)
		{
		default:
			for (;;)
			{
				string attribute = A_0.GetAttribute(ClipboardData.b("\u1a71ٳ፵ṷ", num));
				string attribute2 = A_0.GetAttribute(ClipboardData.b("ᅱᱳ\u1775\u0a77ॹ\u197b\u0a7d", num));
				Uri uri = null;
				int num2 = 13;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						WebClient webClient = new WebClient();
						num2 = 11;
						continue;
					}
					case 1:
						if (this.\u1716 != null)
						{
							num2 = 17;
							continue;
						}
						goto IL_00F2;
					case 2:
					{
						string text2;
						string text = text2;
						num2 = 3;
						continue;
					}
					case 3:
						goto IL_00BD;
					case 4:
						goto IL_04C1;
					case 5:
					{
						string text;
						if (text != null)
						{
							num2 = 14;
							continue;
						}
						goto IL_02C1;
					}
					case 6:
					{
						if (uri != null)
						{
							num2 = 0;
							continue;
						}
						string text = null;
						num2 = 7;
						continue;
					}
					case 7:
					{
						if (File.Exists(attribute))
						{
							num2 = 16;
							continue;
						}
						string text2 = Path.Combine(this.ᜍ(), attribute);
						num2 = 12;
						continue;
					}
					case 8:
						goto IL_00F2;
					case 9:
						goto IL_00BD;
					case 10:
						try
						{
							num2 = 0;
							for (;;)
							{
								Stream stream;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_01D3;
								default:
								{
									if (false)
									{
									}
									StreamReader streamReader;
									switch (num2)
									{
									case 1:
										goto IL_01D3;
									case 2:
										try
										{
											return streamReader.ReadToEnd();
										}
										finally
										{
											num2 = 0;
											for (;;)
											{
												switch (num2)
												{
												case 1:
													goto IL_0220;
												case 2:
													((IDisposable)streamReader).Dispose();
													num2 = 1;
													continue;
												}
												if (streamReader == null)
												{
													break;
												}
												num2 = 2;
											}
											IL_0220:;
										}
										goto IL_0223;
									case 3:
										goto IL_0223;
									}
									if (!string.IsNullOrEmpty(attribute2))
									{
										num2 = 3;
										continue;
									}
									break;
									IL_0223:
									streamReader = new StreamReader(stream, Encoding.GetEncoding(attribute2), true);
									num2 = 2;
									continue;
								}
								}
								IL_01BD:
								StreamReader streamReader2 = new StreamReader(stream, true);
								num2 = 1;
								continue;
								IL_01D3:
								try
								{
									return streamReader2.ReadToEnd();
								}
								finally
								{
									num2 = 0;
									for (;;)
									{
										switch (num2)
										{
										case 1:
											goto IL_01BA;
										case 2:
											((IDisposable)streamReader2).Dispose();
											num2 = 1;
											continue;
										}
										if (streamReader2 == null)
										{
											break;
										}
										num2 = 2;
									}
									IL_01BA:;
								}
								goto IL_01BD;
							}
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
									num2 = 2;
									continue;
								case 2:
									goto IL_027E;
								}
								if (stream == null)
								{
									break;
								}
								num2 = 0;
							}
							IL_027E:;
						}
						goto IL_0281;
					case 11:
						try
						{
							WebClient webClient;
							Stream stream2 = webClient.OpenRead(uri);
							try
							{
								num2 = 3;
								for (;;)
								{
									StreamReader streamReader3;
									StreamReader streamReader4;
									switch (num2)
									{
									case 0:
										try
										{
											return streamReader3.ReadToEnd();
										}
										finally
										{
											num2 = 2;
											for (;;)
											{
												switch (num2)
												{
												case 0:
													((IDisposable)streamReader3).Dispose();
													num2 = 1;
													continue;
												case 1:
													goto IL_0428;
												}
												if (streamReader3 == null)
												{
													break;
												}
												num2 = 0;
											}
											IL_0428:;
										}
										goto IL_042B;
									case 1:
										try
										{
											return streamReader4.ReadToEnd();
										}
										finally
										{
											num2 = 0;
											for (;;)
											{
												switch (num2)
												{
												case 1:
													((IDisposable)streamReader4).Dispose();
													num2 = 2;
													continue;
												case 2:
													goto IL_03BC;
												}
												if (streamReader4 == null)
												{
													break;
												}
												num2 = 1;
											}
											IL_03BC:;
										}
										goto IL_03BF;
									case 2:
										goto IL_03BF;
									}
									if (!string.IsNullOrEmpty(attribute2))
									{
										num2 = 2;
										continue;
									}
									goto IL_042B;
									IL_03BF:
									streamReader4 = new StreamReader(stream2, Encoding.GetEncoding(attribute2), true);
									num2 = 1;
									continue;
									IL_042B:
									streamReader3 = new StreamReader(stream2, true);
									num2 = 0;
								}
							}
							finally
							{
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										((IDisposable)stream2).Dispose();
										num2 = 1;
										continue;
									case 1:
										goto IL_0480;
									}
									if (stream2 == null)
									{
										break;
									}
									num2 = 0;
								}
								IL_0480:;
							}
						}
						finally
						{
							num2 = 0;
							for (;;)
							{
								WebClient webClient;
								switch (num2)
								{
								case 1:
									((IDisposable)webClient).Dispose();
									num2 = 2;
									continue;
								case 2:
									goto IL_04BE;
								}
								if (webClient == null)
								{
									break;
								}
								num2 = 1;
							}
							IL_04BE:;
						}
						goto IL_04C1;
					case 12:
					{
						string text2;
						if (File.Exists(text2))
						{
							num2 = 2;
							continue;
						}
						goto IL_00BD;
					}
					case 13:
						if (Uri.IsWellFormedUriString(attribute, UriKind.Absolute))
						{
							num2 = 4;
							continue;
						}
						goto IL_0281;
					case 14:
					{
						string text;
						Stream stream = File.OpenRead(text);
						num2 = 10;
						continue;
					}
					case 15:
						goto IL_00F2;
					case 16:
					{
						if (true)
						{
						}
						string text = attribute;
						num2 = 9;
						continue;
					}
					case 17:
						uri = new Uri(this.\u1716, attribute);
						num2 = 8;
						continue;
					}
					break;
					IL_00BD:
					num2 = 5;
					continue;
					IL_00F2:
					num2 = 6;
					continue;
					IL_0281:
					num2 = 1;
					continue;
					IL_04C1:
					uri = new Uri(attribute);
					num2 = 15;
				}
			}
			IL_02C1:
			return null;
		}
	}

	// Token: 0x06003515 RID: 13589 RVA: 0x0030E7CC File Offset: 0x0030D7CC
	public void ᜀ(IBody A_0, string A_1, int A_2, int A_3, IParagraphStyle A_4, ListStyle A_5)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_005A;
			case 1:
				if (A_5 != null)
				{
					num = 3;
					continue;
				}
				goto IL_00A1;
			case 3:
				this.ᜬ = A_5;
				num = 5;
				continue;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005A;
				default:
					if (false)
					{
					}
					this.ᜨ = A_4;
					num = 0;
					continue;
				}
				break;
			case 5:
				goto IL_0058;
			}
			if (A_4 != null)
			{
				if (true)
				{
				}
				num = 4;
				continue;
			}
			IL_005A:
			num = 1;
		}
		IL_0058:
		IL_00A1:
		this.ᜀ(A_0, A_1, A_2, A_3);
		this.ᜨ = null;
		this.ᜬ = null;
	}

	// Token: 0x06003516 RID: 13590 RVA: 0x0030E894 File Offset: 0x0030D894
	public void ᜀ(IBody A_0, string A_1, int A_2, int A_3)
	{
		int num = 9;
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜀ();
				this.\u1715 = A_0.Document.HtmlBaseUrl;
				int num2 = 6;
				for (;;)
				{
					List<XmlElement>.Enumerator enumerator;
					XmlNode xmlNode;
					TextBodyPart textBodyPart;
					List<XmlElement> list;
					XmlNode xmlNode4;
					IEnumerator enumerator3;
					switch (num2)
					{
					case 0:
						goto IL_02E7;
					case 1:
						goto IL_0258;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00DB;
						default:
							goto IL_03B5;
						}
						break;
					case 3:
					{
						try
						{
							num2 = 4;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_0245;
								case 1:
									num2 = 9;
									continue;
								case 2:
								{
									string text;
									if (!(text == ClipboardData.b("ᱮհੲᥴቶ", num)))
									{
										num2 = 6;
										continue;
									}
									XmlElement xmlElement;
									this.ᜭ.ᜂ(xmlElement.InnerText);
									num2 = 10;
									continue;
								}
								case 5:
									num2 = 2;
									continue;
								case 6:
									num2 = 7;
									continue;
								case 7:
								{
									string text;
									if (!(text == ClipboardData.b("\u036eᡰᵲṴ", num)))
									{
										num2 = 1;
										continue;
									}
									XmlElement xmlElement;
									this.ᜭ.ᜂ(this.ᜀ(xmlElement));
									num2 = 3;
									continue;
								}
								case 8:
									num2 = 0;
									continue;
								case 11:
								{
									if (!enumerator.MoveNext())
									{
										num2 = 8;
										continue;
									}
									XmlElement xmlElement = enumerator.Current;
									num2 = 12;
									continue;
								}
								case 12:
								{
									string text;
									XmlElement xmlElement;
									if ((text = xmlElement.LocalName.ToLower()) != null)
									{
										num2 = 5;
										continue;
									}
									break;
								}
								}
								IL_01D2:
								num2 = 11;
								continue;
								goto IL_01D2;
							}
							IL_0245:
							goto IL_0097;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						goto IL_0258;
						IL_0097:
						bool flag = this.ᜅ(xmlNode);
						this.ᜀ(xmlNode.ChildNodes);
						this.ᜀ(flag);
						textBodyPart.PasteAt(A_0, A_2, A_3);
						num2 = 4;
						continue;
					}
					case 4:
						if (textBodyPart.BodyItems.Count > 0)
						{
							goto IL_00DB;
						}
						return;
					case 5:
					{
						Paragraph paragraph = textBodyPart.BodyItems[0] as Paragraph;
						ParagraphFormat format = paragraph.Format;
						(A_0.ChildObjects[A_2] as Paragraph).Format.ImportContainer(format);
						num2 = 7;
						continue;
					}
					case 6:
						if (Uri.IsWellFormedUriString(this.\u1715, UriKind.Absolute))
						{
							num2 = 13;
							continue;
						}
						goto IL_02E7;
					case 7:
					{
						Paragraph paragraph;
						if (!string.IsNullOrEmpty(paragraph.StyleName))
						{
							num2 = 12;
							continue;
						}
						return;
					}
					case 8:
						if (true)
						{
						}
						num2 = 9;
						continue;
					case 9:
						if (textBodyPart.BodyItems[0].DocumentObjectType == DocumentObjectType.Paragraph)
						{
							num2 = 5;
							continue;
						}
						return;
					case 10:
						if (xmlNode.LocalName.ToLower() == ClipboardData.b("ݮհṲᥴ", num))
						{
							num2 = 1;
							continue;
						}
						goto IL_041E;
					case 11:
						try
						{
							num2 = 11;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_09BF;
								case 1:
									goto IL_09B3;
								case 2:
								{
									XmlNode xmlNode2;
									if (xmlNode2.LocalName.ToLower() == ClipboardData.b("ݮᑰቲᅴ", num))
									{
										num2 = 3;
										continue;
									}
									goto IL_08A7;
								}
								case 3:
									num2 = 10;
									continue;
								case 4:
								{
									XmlNode xmlNode2;
									if (xmlNode2.LocalName.ToLower() == ClipboardData.b("൮Ṱ\u1772\u0c74", num))
									{
										num2 = 5;
										continue;
									}
									break;
								}
								case 5:
								{
									XmlNode xmlNode2;
									xmlNode = xmlNode2;
									num2 = 9;
									continue;
								}
								case 6:
									try
									{
										num2 = 13;
										for (;;)
										{
											switch (num2)
											{
											case 0:
												num2 = 29;
												continue;
											case 1:
											{
												string text2;
												if (!(text2 == ClipboardData.b("\u036eᡰᵲṴ", num)))
												{
													num2 = 6;
													continue;
												}
												XmlNode xmlNode3;
												XmlElement xmlElement2 = xmlNode3 as XmlElement;
												string text3 = xmlElement2.GetAttribute(ClipboardData.b("ᵮᑰὲ", num));
												string text4 = xmlElement2.GetAttribute(ClipboardData.b("ݮͰᙲ፴", num));
												num2 = 10;
												continue;
											}
											case 2:
												num2 = 1;
												continue;
											case 3:
												num2 = 5;
												continue;
											case 4:
												num2 = 23;
												continue;
											case 5:
											{
												string text2;
												XmlNode xmlNode3;
												if ((text2 = xmlNode3.LocalName.ToLower()) != null)
												{
													num2 = 0;
													continue;
												}
												break;
											}
											case 6:
												num2 = 18;
												continue;
											case 7:
												num2 = 8;
												continue;
											case 8:
											{
												string text3;
												if (text3.ToLower() == ClipboardData.b("ᱮհੲᥴቶ\u0a78፺\u187c\u1a7e\uf580", num))
												{
													num2 = 4;
													continue;
												}
												break;
											}
											case 9:
												goto IL_085C;
											case 10:
											{
												string text3;
												if (!string.IsNullOrEmpty(text3))
												{
													num2 = 14;
													continue;
												}
												break;
											}
											case 12:
												num2 = 17;
												continue;
											case 14:
												num2 = 31;
												continue;
											case 16:
												num2 = 9;
												continue;
											case 17:
											{
												string text4;
												if ((text4 = text4.Trim()).Length > 0)
												{
													num2 = 19;
													continue;
												}
												break;
											}
											case 19:
											{
												XmlNode xmlNode3;
												list.Add(xmlNode3 as XmlElement);
												num2 = 15;
												continue;
											}
											case 20:
												num2 = 26;
												continue;
											case 21:
												num2 = 25;
												continue;
											case 22:
												this.\u1716 = new Uri(this.ᜍ());
												num2 = 28;
												continue;
											case 23:
											{
												string text4;
												if (!string.IsNullOrEmpty(text4))
												{
													num2 = 12;
													continue;
												}
												break;
											}
											case 24:
												if (this.\u1716 == null)
												{
													num2 = 21;
													continue;
												}
												break;
											case 25:
												if (Uri.IsWellFormedUriString(this.ᜍ(), UriKind.Absolute))
												{
													num2 = 22;
													continue;
												}
												break;
											case 26:
											{
												string text2;
												if (!(text2 == ClipboardData.b("ᱮհੲᥴቶ", num)))
												{
													num2 = 2;
													continue;
												}
												XmlNode xmlNode3;
												list.Add(xmlNode3 as XmlElement);
												num2 = 11;
												continue;
											}
											case 27:
											{
												XmlNode xmlNode3;
												if (xmlNode3.NodeType == XmlNodeType.Element)
												{
													num2 = 3;
													continue;
												}
												break;
											}
											case 29:
											{
												string text2;
												if (!(text2 == ClipboardData.b("൮ၰr\u1074", num)))
												{
													num2 = 20;
													continue;
												}
												XmlNode xmlNode3;
												this.\u1712(this.ᜀ(xmlNode3, ClipboardData.b("ݮͰᙲ፴", num)));
												num2 = 24;
												continue;
											}
											case 30:
											{
												IEnumerator enumerator2;
												if (!enumerator2.MoveNext())
												{
													num2 = 16;
													continue;
												}
												XmlNode xmlNode3 = (XmlNode)enumerator2.Current;
												num2 = 27;
												continue;
											}
											case 31:
											{
												string text3;
												if ((text3 = text3.Trim()).Length > 0)
												{
													num2 = 7;
													continue;
												}
												break;
											}
											}
											IL_06A4:
											num2 = 30;
											continue;
											goto IL_06A4;
										}
										IL_085C:;
									}
									finally
									{
										for (;;)
										{
											IEnumerator enumerator2;
											IDisposable disposable = enumerator2 as IDisposable;
											num2 = 1;
											for (;;)
											{
												switch (num2)
												{
												case 0:
													disposable.Dispose();
													num2 = 2;
													continue;
												case 1:
													if (disposable != null)
													{
														num2 = 0;
														continue;
													}
													goto IL_08A6;
												case 2:
													goto IL_08A4;
												}
												break;
											}
										}
										IL_08A4:
										IL_08A6:;
									}
									goto IL_08A7;
								case 7:
								{
									XmlNode xmlNode2;
									xmlNode4 = xmlNode2;
									IEnumerator enumerator2 = xmlNode4.ChildNodes.GetEnumerator();
									num2 = 6;
									continue;
								}
								case 8:
								{
									if (!enumerator3.MoveNext())
									{
										num2 = 1;
										continue;
									}
									XmlNode xmlNode2 = (XmlNode)enumerator3.Current;
									num2 = 2;
									continue;
								}
								case 9:
									goto IL_09B3;
								case 10:
								{
									XmlNode xmlNode2;
									if (xmlNode2.NodeType == XmlNodeType.Element)
									{
										num2 = 7;
										continue;
									}
									goto IL_08A7;
								}
								}
								goto IL_0479;
								IL_08A7:
								num2 = 4;
								continue;
								IL_092D:
								num2 = 8;
								continue;
								IL_0479:
								goto IL_092D;
								IL_09B3:
								num2 = 0;
							}
							IL_09BF:
							goto IL_041E;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable2 = enumerator3 as IDisposable;
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										disposable2.Dispose();
										num2 = 1;
										continue;
									case 1:
										goto IL_0A0A;
									case 2:
										if (disposable2 != null)
										{
											num2 = 0;
											continue;
										}
										goto IL_0A0C;
									}
									break;
								}
							}
							IL_0A0A:
							IL_0A0C:;
						}
						return;
					case 12:
					{
						Paragraph paragraph;
						(A_0.ChildObjects[A_2] as Paragraph).ApplyStyle(paragraph.StyleName);
						num2 = 2;
						continue;
					}
					case 13:
						this.\u1716 = new Uri(this.\u1715);
						num2 = 0;
						continue;
					}
					break;
					IL_00DB:
					num2 = 8;
					continue;
					IL_0258:
					enumerator3 = xmlNode.ChildNodes.GetEnumerator();
					num2 = 11;
					continue;
					IL_02E7:
					textBodyPart = new TextBodyPart(A_0.Document);
					this.ᜏ = textBodyPart.BodyItems;
					this.\u1712 = null;
					this.ᜈ(A_1);
					this.ᜩ = new spr\u1DE8.ᜃ();
					xmlNode = this.ᜌ.DocumentElement;
					xmlNode4 = this.ᜌ.DocumentElement;
					list = new List<XmlElement>();
					num2 = 10;
					continue;
					IL_041E:
					enumerator = list.GetEnumerator();
					num2 = 3;
				}
			}
			IL_03B5:
			if (false)
			{
			}
			return;
		}
	}

	// Token: 0x06003517 RID: 13591 RVA: 0x0030F2FC File Offset: 0x0030E2FC
	public bool ᜀ(string A_0, XHTMLValidationType A_1)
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
		string text;
		return this.ᜀ(A_0, A_1, out text);
	}

	// Token: 0x06003518 RID: 13592 RVA: 0x0030F344 File Offset: 0x0030E344
	public bool ᜀ(string A_0, XHTMLValidationType A_1, out string A_2)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0218:
				num2 = 1;
				break;
			default:
				if (false)
				{
				}
				goto IL_0064;
			}
			string text;
			string text2;
			Assembly executingAssembly;
			XmlSchema xmlSchema;
			for (;;)
			{
				IL_0035:
				switch (num2)
				{
				case 0:
					goto IL_00A9;
				case 1:
					if (text.StartsWith(ClipboardData.b("䡳ṵ౷\u1779ၻ", num)))
					{
						num2 = 7;
						continue;
					}
					A_0 = text2 + A_0 + ClipboardData.b("䡳奵ၷ\u0e79ᅻች빿", num);
					num2 = 0;
					continue;
				case 2:
					goto IL_0280;
				case 3:
					goto IL_00A9;
				case 4:
					num2 = 9;
					continue;
				case 5:
					goto IL_0138;
				case 6:
					goto IL_00C6;
				case 7:
				{
					int num3 = text.IndexOf(ClipboardData.b("䩳", num));
					A_0 = text2 + A_0.Remove(0, num3 + 1);
					num2 = 3;
					continue;
				}
				case 8:
					switch (A_1)
					{
					case XHTMLValidationType.Strict:
					{
						Stream manifestResourceStream = executingAssembly.GetManifestResourceStream(ClipboardData.b("❳ٵᅷࡹ\u197b偽쑿\ued81\ue783ꢅ\uda87\uef89ﾋ\ue18d\ue58f\ue091\uf793\uf395\ueb97뒙\ue49b\uf69d풟쾡좣鞥薧\ud9a9\ud8ab\udcad\ud9af톱삳颵삷즹\ud8bb", num));
						xmlSchema = XmlSchema.Read(manifestResourceStream, new ValidationEventHandler(this.ᜀ));
						num2 = 5;
						continue;
					}
					case XHTMLValidationType.Transitional:
					{
						Stream manifestResourceStream2 = executingAssembly.GetManifestResourceStream(ClipboardData.b("❳ٵᅷࡹ\u197b偽쑿\ued81\ue783ꢅ\uda87\uef89ﾋ\ue18d\ue58f\ue091\uf793\uf395\ueb97뒙\ue49b\uf69d풟쾡좣鞥薧\udea9\udeab쾭\udeaf솱\uddb3습톷햹튻\udfbd겿\uecc1볃뗅곇", num));
						xmlSchema = XmlSchema.Read(manifestResourceStream2, new ValidationEventHandler(this.ᜀ));
						num2 = 2;
						continue;
					}
					case XHTMLValidationType.None:
						return true;
					default:
						num2 = 4;
						continue;
					}
					break;
				case 9:
					goto IL_0149;
				}
				goto IL_0064;
				IL_00A9:
				A_0 = this.ᜐ(A_0);
				if (true)
				{
				}
				num2 = 6;
			}
			IL_00C6:
			try
			{
				for (;;)
				{
					XmlValidatingReader xmlValidatingReader = new XmlValidatingReader(A_0, XmlNodeType.Document, new XmlParserContext(null, null, null, XmlSpace.None));
					xmlValidatingReader.Schemas.Add(xmlSchema);
					num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num2 = 1;
							continue;
						case 1:
							goto IL_01B9;
						case 2:
							if (!xmlValidatingReader.Read())
							{
								num2 = 0;
								continue;
							}
							goto IL_0193;
						case 3:
							goto IL_0193;
						}
						break;
						IL_0193:
						num2 = 2;
					}
				}
				IL_01B9:;
			}
			catch (Exception ex)
			{
				A_2 = ex.Message;
				return false;
			}
			return true;
			IL_0138:
			IL_0149:
			IL_01D0:
			text = A_0.ToLower();
			this.ᜌ = new XmlDocument();
			this.ᜌ.PreserveWhitespace = true;
			text2 = ClipboardData.b("䡳ṵ౷\u1779ၻ幽\uf87f\uef81\ue883\ue885ﮇ랉꺋", num) + xmlSchema.TargetNamespace + ClipboardData.b("噳䡵", num);
			goto IL_0218;
			IL_0280:
			goto IL_01D0;
			IL_0064:
			A_2 = string.Empty;
			executingAssembly = Assembly.GetExecutingAssembly();
			xmlSchema = null;
			A_0 = this.ᜏ(A_0);
			num2 = 8;
			goto IL_0035;
		}
		}
	}

	// Token: 0x06003519 RID: 13593 RVA: 0x0030F620 File Offset: 0x0030E620
	private string ᜐ(string A_0)
	{
		int num = 13;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00E2:
			if (!A_0.Contains(ClipboardData.b("佲呴㍶㙸㡺⥼♾톀욂", num)))
			{
				return A_0;
			}
			num2 = 0;
			break;
		default:
			if (false)
			{
			}
			num2 = 2;
			break;
		}
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
				goto IL_00A6;
			case 1:
				num3 = A_0.IndexOf(ClipboardData.b("佲呴፶ᙸ\u187aॼپ\uf180\ue682", num));
				num2 = 3;
				continue;
			case 3:
				goto IL_0105;
			case 4:
				num2 = 7;
				continue;
			case 5:
				if (num3 == -1)
				{
					num2 = 1;
					continue;
				}
				goto IL_0105;
			case 6:
				return A_0;
			case 7:
				goto IL_00E2;
			}
			if (true)
			{
			}
			if (!A_0.Contains(ClipboardData.b("佲呴፶ᙸ\u187aॼپ\uf180\ue682", num)))
			{
				num2 = 4;
				continue;
			}
			IL_00A6:
			num3 = A_0.IndexOf(ClipboardData.b("佲呴㍶㙸㡺⥼♾톀욂", num));
			num2 = 5;
			continue;
			IL_0105:
			int num4 = A_0.IndexOf(ClipboardData.b("䵲", num));
			A_0 = A_0.Remove(num3, num4 + 1);
			num2 = 6;
		}
		return A_0;
	}

	// Token: 0x0600351A RID: 13594 RVA: 0x0030F764 File Offset: 0x0030E764
	private string ᜏ(string A_0)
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
		A_0 = this.ᜎ(A_0);
		A_0 = this.ᜍ(A_0);
		A_0 = this.ᜌ(A_0);
		A_0 = this.ᜋ(A_0);
		A_0 = this.ᜊ(A_0);
		A_0 = this.ᜉ(A_0);
		return A_0;
	}

	// Token: 0x0600351B RID: 13595 RVA: 0x0030F7D8 File Offset: 0x0030E7D8
	private string ᜎ(string A_0)
	{
		int num = 15;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		A_0 = A_0.Replace(ClipboardData.b("却ٶ౸ᑺॼ䑾", num), ClipboardData.b("却呶䩸佺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("却ᙶॸᑺ\u0e7c䑾", num), ClipboardData.b("却呶䩸䉺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("却ᙶᑸ\u0b7a䙼", num), ClipboardData.b("却呶䩸䍺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("却᭶൸䁺", num), ClipboardData.b("却呶佸䭺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("却ၶ൸䁺", num), ClipboardData.b("却呶佸䥺䙼", num));
		return A_0;
	}

	// Token: 0x0600351C RID: 13596 RVA: 0x0030F8D4 File Offset: 0x0030E8D4
	private string ᜍ(string A_0)
	{
		int num = 13;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		A_0 = A_0.Replace(ClipboardData.b("啲᭴ᕶ\u0a78\u0b7a䙼", num), ClipboardData.b("啲噴䙶佸䭺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲ᱴቶŸ\u187aᅼ䑾", num), ClipboardData.b("啲噴䙶佸䩺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲ᙴቶ\u1778\u0f7a䙼", num), ClipboardData.b("啲噴䙶佸䥺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲մᡶ౸ᕺ\u197c䑾", num), ClipboardData.b("啲噴䙶佸䡺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲ᙴɶ\u0b78ॺ\u187cᅾ몀", num), ClipboardData.b("啲噴䙶佸佺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲\u0c74ቶ\u1778䁺", num), ClipboardData.b("啲噴䙶佸乺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲\u1774ն\u0f78\u197aᱼൾ몀", num), ClipboardData.b("啲噴䙶佸䵺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲ٴቶ\u1a78\u0f7a䙼", num), ClipboardData.b("啲噴䙶佸䱺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲t\u1a76ᕸ䁺", num), ClipboardData.b("啲噴䙶佸䍺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲ᙴᡶॸɺ䙼", num), ClipboardData.b("啲噴䙶佸䉺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲\u1a74նᵸᵺ䙼", num), ClipboardData.b("啲噴䙶乸䭺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲ᥴᙶࡸ\u0e7aቼ䑾", num), ClipboardData.b("啲噴䙶乸䩺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲᭴ᡶ൸䁺", num), ClipboardData.b("啲噴䙶乸䥺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲ٴὶx䁺", num), ClipboardData.b("啲噴䙶乸䡺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲ݴቶṸ䁺", num), ClipboardData.b("啲噴䙶乸佺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲ᡴᙶ\u1a78ॺ䙼", num), ClipboardData.b("啲噴䙶乸乺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲ᅴቶṸ䁺", num), ClipboardData.b("啲噴䙶乸䵺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲մ᭶౸ࡺၼᅾ몀", num), ClipboardData.b("啲噴䙶乸䱺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲ٴɶॸ䥺䙼", num), ClipboardData.b("啲噴䙶乸䍺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲ٴɶॸ䡺䙼", num), ClipboardData.b("啲噴䙶乸䉺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲ᑴᑶ౸\u0f7a\u187c䑾", num), ClipboardData.b("啲噴䙶䅸䭺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲ᡴṶ\u1a78ॺቼ䑾", num), ClipboardData.b("啲噴䙶䅸䩺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲մᙶ\u0b78\u1a7a䙼", num), ClipboardData.b("啲噴䙶䅸䥺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲ᡴṶᵸὺቼ\u0b7e몀", num), ClipboardData.b("啲噴䙶䅸䡺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲ᙴቶᵸቺᅼ䑾", num), ClipboardData.b("啲噴䙶䅸佺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲ٴɶॸ䩺䙼", num), ClipboardData.b("啲噴䙶䅸乺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲\u1a74նᵸᙺ䙼", num), ClipboardData.b("啲噴䙶䅸䵺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲ݴᙶࡸ\u0e7aቼ䑾", num), ClipboardData.b("啲噴䙶䅸䱺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲፴նᡸ\u187a䱼䭾몀", num), ClipboardData.b("啲噴䙶䅸䍺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲፴նᡸ\u187a䱼䵾몀", num), ClipboardData.b("啲噴䙶䅸䉺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲፴նᡸ\u187a乼䭾몀", num), ClipboardData.b("啲噴䙶䁸䭺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲ᱴٶ౸Ṻ\u0e7c\u0b7e몀", num), ClipboardData.b("啲噴䙶䁸䩺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲ŴṶᑸṺ\u0e7c䑾", num), ClipboardData.b("啲噴䕶䡸乺䙼", num));
		A_0 = A_0.Replace(ClipboardData.b("啲ᅴṶ\u0f78ቺ\u197c\u1a7e몀", num), ClipboardData.b("啲噴䕶䵸䱺䙼", num));
		return A_0;
	}

	// Token: 0x0600351D RID: 13597 RVA: 0x0030FDE4 File Offset: 0x0030EDE4
	private string ᜌ(string A_0)
	{
		int num = 4;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		A_0 = A_0.Replace(ClipboardData.b("䱩\u2d6b७ɯ፱ɳ፵䍷", num), ClipboardData.b("䱩佫彭䥯䁱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩\u2d6b\u0f6d፯ݱs፵䍷", num), ClipboardData.b("䱩佫彭䥯䅱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩\u2d6b൭\u196fq\u1773䵵", num), ClipboardData.b("䱩佫彭䥯䙱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩\u2d6b\u1a6d\u196fṱ\u1073፵䍷", num), ClipboardData.b("䱩佫彭䥯䝱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩\u2d6b\u1b6dᵯṱ佳", num), ClipboardData.b("䱩佫彭䥯䑱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩\u2d6bᱭ\u196fᱱ፳䵵", num), ClipboardData.b("䱩佫彭䥯䕱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩\u2d6b⭭ᱯ\u1b71፳䵵", num), ClipboardData.b("䱩佫彭䥯䩱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩⽫൭ᕯᙱᵳ\u1a75䍷", num), ClipboardData.b("䱩佫彭䥯䭱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩⥫७ɯ፱ɳ፵䍷", num), ClipboardData.b("䱩佫屭䁯䉱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩⥫\u0f6d፯ݱs፵䍷", num), ClipboardData.b("䱩佫屭䁯䍱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩⥫൭\u196fq\u1773䵵", num), ClipboardData.b("䱩佫屭䁯䁱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩⥫\u1b6dᵯṱ佳", num), ClipboardData.b("䱩佫屭䁯䅱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩╫७ɯ፱ɳ፵䍷", num), ClipboardData.b("䱩佫屭䁯䙱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩╫\u0f6d፯ݱs፵䍷", num), ClipboardData.b("䱩佫屭䁯䝱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩╫൭\u196fq\u1773䵵", num), ClipboardData.b("䱩佫屭䁯䑱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩╫\u1b6dᵯṱ佳", num), ClipboardData.b("䱩佫屭䁯䕱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩⥫㩭㡯䥱", num), ClipboardData.b("䱩佫屭䁯䩱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩≫\u1a6d\u196fṱ\u1073፵䍷", num), ClipboardData.b("䱩佫屭䁯䭱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩⍫७ɯ፱ɳ፵䍷", num), ClipboardData.b("䱩佫屭䅯䉱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩⍫\u0f6d፯ݱs፵䍷", num), ClipboardData.b("䱩佫屭䅯䍱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩⍫൭\u196fq\u1773䵵", num), ClipboardData.b("䱩佫屭䅯䁱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩⍫\u1a6d\u196fṱ\u1073፵䍷", num), ClipboardData.b("䱩佫屭䅯䅱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩⍫\u1b6dᵯṱ佳", num), ClipboardData.b("䱩佫屭䅯䙱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩⍫ᵭᱯ፱ݳṵ䍷", num), ClipboardData.b("䱩佫屭䅯䑱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩㥫७ɯ፱ɳ፵䍷", num), ClipboardData.b("䱩佫屭䅯䕱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩㥫\u0f6d፯ݱs፵䍷", num), ClipboardData.b("䱩佫屭䅯䩱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩㥫൭\u196fq\u1773䵵", num), ClipboardData.b("䱩佫屭䅯䭱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩㥫\u1b6dᵯṱ佳", num), ClipboardData.b("䱩佫屭䉯䉱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩㕫\u0f6d፯ݱs፵䍷", num), ClipboardData.b("䱩佫屭䉯䍱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩㡫♭㽯ⁱ㩳䵵", num), ClipboardData.b("䱩佫屭䉯䁱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩Ὣᑭᱯ\u1b71፳䵵", num), ClipboardData.b("䱩佫屭䉯䅱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩൫७ɯ፱ɳ፵䍷", num), ClipboardData.b("䱩佫屭䉯䙱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩൫\u0f6d፯ݱs፵䍷", num), ClipboardData.b("䱩佫屭䉯䝱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩൫൭\u196fq\u1773䵵", num), ClipboardData.b("䱩佫屭䉯䑱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩൫\u1a6d\u196fṱ\u1073፵䍷", num), ClipboardData.b("䱩佫屭䉯䕱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩൫\u1b6dᵯṱ佳", num), ClipboardData.b("䱩佫屭䉯䩱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩൫ᱭ\u196fᱱ፳䵵", num), ClipboardData.b("䱩佫屭䉯䭱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩൫୭ᱯ\u1b71፳䵵", num), ClipboardData.b("䱩佫屭䍯䉱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩ཫ൭ᕯᙱᵳ\u1a75䍷", num), ClipboardData.b("䱩佫屭䍯䍱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩५७ɯ፱ɳ፵䍷", num), ClipboardData.b("䱩佫屭䍯䁱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩५\u0f6d፯ݱs፵䍷", num), ClipboardData.b("䱩佫屭䍯䅱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩५൭\u196fq\u1773䵵", num), ClipboardData.b("䱩佫屭䍯䙱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩५\u1b6dᵯṱ佳", num), ClipboardData.b("䱩佫屭䍯䝱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩ի७ɯ፱ɳ፵䍷", num), ClipboardData.b("䱩佫屭䍯䑱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩ի\u0f6d፯ݱs፵䍷", num), ClipboardData.b("䱩佫屭䍯䕱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩ի൭\u196fq\u1773䵵", num), ClipboardData.b("䱩佫屭䍯䩱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩ի\u1b6dᵯṱ佳", num), ClipboardData.b("䱩佫屭䍯䭱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩५\u1a6dᡯ䥱", num), ClipboardData.b("䱩佫屭䑯䉱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩ɫ\u1a6d\u196fṱ\u1073፵䍷", num), ClipboardData.b("䱩佫屭䑯䍱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩\u036b७ɯ፱ɳ፵䍷", num), ClipboardData.b("䱩佫屭䑯䁱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩\u036b\u0f6d፯ݱs፵䍷", num), ClipboardData.b("䱩佫屭䑯䅱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩\u036b൭\u196fq\u1773䵵", num), ClipboardData.b("䱩佫屭䑯䙱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩\u036b\u1a6d\u196fṱ\u1073፵䍷", num), ClipboardData.b("䱩佫屭䑯䝱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩\u036b\u1b6dᵯṱ佳", num), ClipboardData.b("䱩佫屭䑯䑱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩\u036bᵭᱯ፱ݳṵ䍷", num), ClipboardData.b("䱩佫屭䑯䩱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩ᥫ७ɯ፱ɳ፵䍷", num), ClipboardData.b("䱩佫屭䑯䭱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩ᥫ\u0f6d፯ݱs፵䍷", num), ClipboardData.b("䱩佫屭䕯䉱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩ᥫ൭\u196fq\u1773䵵", num), ClipboardData.b("䱩佫屭䕯䍱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩ᥫ\u1b6dᵯṱ佳", num), ClipboardData.b("䱩佫屭䕯䁱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩ᕫ\u0f6d፯ݱs፵䍷", num), ClipboardData.b("䱩佫屭䕯䅱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩ᡫ٭Ὧq\u1a73䵵", num), ClipboardData.b("䱩佫屭䕯䙱佳", num));
		A_0 = A_0.Replace(ClipboardData.b("䱩ᕫ\u1b6dᵯṱ佳", num), ClipboardData.b("䱩佫屭䕯䝱佳", num));
		return A_0;
	}

	// Token: 0x0600351E RID: 13598 RVA: 0x003106E4 File Offset: 0x0030F6E4
	private string ᜋ(string A_0)
	{
		int num = 15;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		A_0 = A_0.Replace(ClipboardData.b("却ᅶᙸॺᱼ\u137e\ued80뢂", num), ClipboardData.b("却呶䅸䱺䵼䭾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却ݶᡸॺॼ䑾", num), ClipboardData.b("却呶䅸䱺䵼䥾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却ቶŸቺ\u0e7c\u0b7e몀", num), ClipboardData.b("却呶䅸䱺䵼䡾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却ቶᑸ\u0b7aॼپ몀", num), ClipboardData.b("却呶䅸䱺䵼䙾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却\u1976ᡸ\u197aᅼṾ몀", num), ClipboardData.b("却呶䅸䱺䱼乾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却Ṷ\u0a78ቺ፼䑾", num), ClipboardData.b("却呶䅸䱺䱼䵾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却\u1976ᙸ\u0f7aᑼᅾ몀", num), ClipboardData.b("却呶䅸䱺䱼䱾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却\u1976ၸ䁺", num), ClipboardData.b("却呶䅸䱺䱼䩾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却ݶ\u0b78ᑺ\u197c䑾", num), ClipboardData.b("却呶䅸䱺䱼䙾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却Ѷ౸ᙺ䙼", num), ClipboardData.b("却呶䅸䱺佼乾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却\u1a76ၸᕺࡼ౾몀", num), ClipboardData.b("却呶䅸䱺佼䵾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却᭶ᙸ౺ᱼ౾\uf580뢂", num), ClipboardData.b("却呶䅸䱺佼䡾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却նᡸὺᑼ᱾몀", num), ClipboardData.b("却呶䅸䱺乼佾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却ݶ\u0b78ᑺർ䑾", num), ClipboardData.b("却呶䅸䱺乼䱾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却Ṷ\u1778ᵺᑼᅾ몀", num), ClipboardData.b("却呶䅸䱺乼䭾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却ᙶ\u1778ᱺ䙼", num), ClipboardData.b("却呶䅸䱺乼䥾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却ᙶ\u1778ὺ䙼", num), ClipboardData.b("却呶䅸䱺䥼䱾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却ᡶ\u0b78䁺", num), ClipboardData.b("却呶䅸䱺䥼䭾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却ᑶᡸ\u0b7a䙼", num), ClipboardData.b("却呶䅸䱺䥼䩾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却ᑶ౸\u0b7a䙼", num), ClipboardData.b("却呶䅸䱺䥼䥾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却Ṷ\u1778\u0f7a䙼", num), ClipboardData.b("却呶䅸䱺䥼䡾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却ͶᅸṺ\u0f7c\u1a7e떀뢂", num), ClipboardData.b("却呶䅸䱺䡼䥾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却Ѷၸᙺ䙼", num), ClipboardData.b("却呶䅸䱺䭼䭾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却ᑶᙸᕺ\u1a7c䑾", num), ClipboardData.b("却呶䅸䱺䩼䱾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却ᙶ\u0a78ɺၼ\u0f7e몀", num), ClipboardData.b("却呶䅸䱺䩼䥾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却\u1976ᱸ䁺", num), ClipboardData.b("却呶䅸䍺䵼佾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却ቶࡸ\u0e7aᑼॾ몀", num), ClipboardData.b("却呶䅸䍺䵼乾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却᭶ᱸ䁺", num), ClipboardData.b("却呶䅸䍺䵼䭾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却ၶᱸ䁺", num), ClipboardData.b("却呶䅸䍺䵼䩾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却Ѷ౸\u197a䙼", num), ClipboardData.b("却呶䅸䍺乼䭾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却Ѷ౸\u0b7a䙼", num), ClipboardData.b("却呶䅸䍺乼䩾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却\u1976\u0a78\u0e7aὼ䑾", num), ClipboardData.b("却呶䅸䍺乼䥾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却Ѷ౸\u197a\u187c䑾", num), ClipboardData.b("却呶䅸䍺乼䝾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却Ѷ౸\u0b7a\u187c䑾", num), ClipboardData.b("却呶䅸䍺乼䙾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却ᡶॸ\u177aࡼ౾몀", num), ClipboardData.b("却呶䅸䍺䡼䱾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却ᡶ൸ቺၼ\u1a7e\uf280뢂", num), ClipboardData.b("却呶䅸䍺䡼䩾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却ݶᱸॺർ䑾", num), ClipboardData.b("却呶䅸䍺䭼䙾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却Ѷᵸᑺॼ䑾", num), ClipboardData.b("却呶䅸䉺䵼乾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("却ᅶ\u0b78\u1a7a\u0e7c\u137e몀", num), ClipboardData.b("却呶䅸䥺䭼佾몀", num));
		return A_0;
	}

	// Token: 0x0600351F RID: 13599 RVA: 0x00310CA8 File Offset: 0x0030FCA8
	private string ᜊ(string A_0)
	{
		int num = 2;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		A_0 = A_0.Replace(ClipboardData.b("乧⭩kṭᡯ፱佳", num), ClipboardData.b("乧䥩啫彭䍯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧⡩५\u1a6dᅯ䥱", num), ClipboardData.b("乧䥩啫彭䑯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧\u2d69൫\u036dᵯ፱佳", num), ClipboardData.b("乧䥩啫彭䕯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧\u2e69५ɭѯ፱佳", num), ClipboardData.b("乧䥩啫彭䙯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧⽩ᱫᵭ\u196fṱ\u1b73ᡵ䍷", num), ClipboardData.b("乧䥩啫彭䝯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧ど५\u1a6dᅯ䥱", num), ClipboardData.b("乧䥩啫彭䡯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧⽩ᡫ\u0f6d䭯", num), ClipboardData.b("乧䥩啫彭䥯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧㹩ѫ୭ѯ፱佳", num), ClipboardData.b("乧䥩啫屭䁯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧⍩\u036b\u1a6dᅯ䥱", num), ClipboardData.b("乧䥩啫屭䅯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧Ⅹ൫ṭo፱佳", num), ClipboardData.b("乧䥩啫屭䉯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧♩൫\u036dቯᙱᕳ䵵", num), ClipboardData.b("乧䥩啫屭䍯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧❩ᥫ啭", num), ClipboardData.b("乧䥩啫屭䑯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧⑩ᥫ啭", num), ClipboardData.b("乧䥩啫屭䕯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧㉩ի啭", num), ClipboardData.b("乧䥩啫屭䙯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧╩ūݭ፯q\u1b73ᡵ䍷", num), ClipboardData.b("乧䥩啫屭䝯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧㩩ի啭", num), ClipboardData.b("乧䥩啫屭䡯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧㡩ѫŭ䭯", num), ClipboardData.b("乧䥩啫屭䥯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧㥩ի७ᵯ፱佳", num), ClipboardData.b("乧䥩啫嵭䅯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧㹩൫\u1b6d䭯", num), ClipboardData.b("乧䥩啫嵭䉯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧㽩ᱫᵭ\u196fṱ\u1b73ᡵ䍷", num), ClipboardData.b("乧䥩啫嵭䍯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧㩩ѫݭ䭯", num), ClipboardData.b("乧䥩啫嵭䑯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧⥩ѫݭ䭯", num), ClipboardData.b("乧䥩啫嵭䕯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧㩩Ὣݭ䭯", num), ClipboardData.b("乧䥩啫嵭䙯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧╩ū୭ᝯ፱佳", num), ClipboardData.b("乧䥩啫嵭䝯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧୩kṭᡯ፱佳", num), ClipboardData.b("乧䥩啫婭䕯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧ࡩ५\u1a6dᅯ䥱", num), ClipboardData.b("乧䥩啫婭䙯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧൩൫\u036dᵯ፱佳", num), ClipboardData.b("乧䥩啫婭䝯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧\u0e69५ɭѯ፱佳", num), ClipboardData.b("乧䥩啫婭䡯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧ཀྵᱫᵭ\u196fṱ\u1b73ᡵ䍷", num), ClipboardData.b("乧䥩啫婭䥯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧\u1069५\u1a6dᅯ䥱", num), ClipboardData.b("乧䥩啫孭䁯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧ཀྵᡫ\u0f6d䭯", num), ClipboardData.b("乧䥩啫孭䅯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧ṩѫ୭ѯ፱佳", num), ClipboardData.b("乧䥩啫孭䉯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧\u0369\u036b\u1a6dᅯ䥱", num), ClipboardData.b("乧䥩啫孭䍯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧ũ൫ṭo፱佳", num), ClipboardData.b("乧䥩啫孭䑯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧٩൫\u036dቯᙱᕳ䵵", num), ClipboardData.b("乧䥩啫孭䕯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧ݩᥫ啭", num), ClipboardData.b("乧䥩啫孭䙯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧ѩᥫ啭", num), ClipboardData.b("乧䥩啫孭䝯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧ቩի啭", num), ClipboardData.b("乧䥩啫孭䡯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧թūݭ፯q\u1b73ᡵ䍷", num), ClipboardData.b("乧䥩啫孭䥯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧\u1a69ի啭", num), ClipboardData.b("乧䥩啫塭䁯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧ᡩѫŭ䭯", num), ClipboardData.b("乧䥩啫塭䅯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧ᥩի७ᵯ፱ታ䵵", num), ClipboardData.b("乧䥩啫塭䉯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧ᥩի७ᵯ፱佳", num), ClipboardData.b("乧䥩啫塭䍯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧ṩ൫\u1b6d䭯", num), ClipboardData.b("乧䥩啫塭䑯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧Ὡᱫᵭ\u196fṱ\u1b73ᡵ䍷", num), ClipboardData.b("乧䥩啫塭䕯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧\u1a69ѫݭ䭯", num), ClipboardData.b("乧䥩啫塭䙯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧३ѫݭ䭯", num), ClipboardData.b("乧䥩啫塭䝯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧\u1a69Ὣݭ䭯", num), ClipboardData.b("乧䥩啫塭䡯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧թū୭ᝯ፱佳", num), ClipboardData.b("乧䥩啫塭䥯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧ṩѫ୭ѯ፱ݳ\u0f75ᕷ䅹", num), ClipboardData.b("乧䥩啫奭䝯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧Ὡᱫᵭ\u196f\u1a71佳", num), ClipboardData.b("乧䥩啫奭䡯䥱", num));
		A_0 = A_0.Replace(ClipboardData.b("乧\u1a69իᡭ䭯", num), ClipboardData.b("乧䥩啫噭䉯䥱", num));
		return A_0;
	}

	// Token: 0x06003520 RID: 13600 RVA: 0x00311440 File Offset: 0x00310440
	private string ᜉ(string A_0)
	{
		int num = 17;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		A_0 = A_0.Replace(ClipboardData.b("其㙸㹺ᅼᙾ\ue680뢂", num), ClipboardData.b("其婸䡺乼䝾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("其ᙸṺᅼᙾ\ue680뢂", num), ClipboardData.b("其婸䡺乼䙾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("其⩸\u187aᱼൾ\uee80\ued82뺄", num), ClipboardData.b("其婸䡺䡼䵾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("其\u0a78\u187aᱼൾ\uee80\ued82뺄", num), ClipboardData.b("其婸䡺䡼䱾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("其⁸\u0e7aၼ\u137e몀", num), ClipboardData.b("其婸䡺䩼䥾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("其ὸᕺቼ\u197e몀", num), ClipboardData.b("其婸佺䵼䵾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("其\u1a78ቺ\u0f7c᱾몀", num), ClipboardData.b("其婸䱺䱼佾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("其൸ቺᅼ᭾\ue480뢂", num), ClipboardData.b("其婸䱺乼䵾몀", num));
		A_0 = A_0.Replace(ClipboardData.b("其ᱸᕺ\u0e7c\u0f7e몀", num), ClipboardData.b("其婸䍺䱼䙾떀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其ᱸᙺ\u0e7c\u0f7e몀", num), ClipboardData.b("其婸䍺䱼䙾뒀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其൸፺ᑼᅾ\uf280\uf382뺄", num), ClipboardData.b("其婸䍺佼佾낀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其\u0378౺፼ᕾ몀", num), ClipboardData.b("其婸䍺佼佾떀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其\u0378౺\u177c䑾", num), ClipboardData.b("其婸䍺佼佾뒀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其ᕸॺၼ䑾", num), ClipboardData.b("其婸䍺佼佾란뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其\u0b78\u177aၼ䑾", num), ClipboardData.b("其婸䍺佼佾뚀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其\u1778ὺᱼ౾\ue980뢂", num), ClipboardData.b("其婸䍺佼乾낀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其ᑸὺᱼ౾\ue980뢂", num), ClipboardData.b("其婸䍺佼乾뎀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其ᕸࡺ౼\u0a7e\uee80뢂", num), ClipboardData.b("其婸䍺佼乾란뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其\u0b78ࡺ౼\u0a7e\uee80뢂", num), ClipboardData.b("其婸䍺佼乾뚀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其\u0a78\u197a౼\u0a7e\uee80뢂", num), ClipboardData.b("其婸䍺佼乾릀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其ᕸὺ౼\u0a7e\uee80뢂", num), ClipboardData.b("其婸䍺佼䵾놀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其\u0b78ὺ౼\u0a7e\uee80뢂", num), ClipboardData.b("其婸䍺佼䵾낀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其᭸ὺ౼\u0a7e\uee80뢂", num), ClipboardData.b("其婸䍺佼䵾뎀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其ᵸ\u1a7a\u1a7c\u187e\ue480\uf182뺄", num), ClipboardData.b("其婸䍺佼䵾떀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其㵸\u1a7a\u1a7c\u187e\ue480\uf182뺄", num), ClipboardData.b("其婸䍺佼䵾뒀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其᭸\u0e7aᅼ\u137e몀", num), ClipboardData.b("其婸䍺佼䵾란뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其ᅸṺᅼ\u137e\ue880\uf382뺄", num), ClipboardData.b("其婸䍺佼䱾놀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其ॸṺ\u0f7cቾ\ue880\uef82뺄", num), ClipboardData.b("其婸䍺佼䭾놀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其ॸॺᑼቾ\ue480뢂", num), ClipboardData.b("其婸䍺佼䭾뎀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其⥸ॺᑼቾ\ue480뢂", num), ClipboardData.b("其婸䍺佼䭾늀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其ᕸࡺᱼ\u0e7e\uf480\uec82뺄", num), ClipboardData.b("其婸䍺佼䭾뢀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其\u0b78ࡺᱼ\u0e7e\uf480\uec82뺄", num), ClipboardData.b("其婸䍺佼䩾놀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其ᙸ\u177aᑼᅾ\ue480뢂", num), ClipboardData.b("其婸䍺佼䩾떀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其ᱸ\u0e7a\u0f7cၾ몀", num), ClipboardData.b("其婸䍺乼䥾떀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其൸ॺᱼ᭾\ue480뢂", num), ClipboardData.b("其婸䍺䥼䝾뎀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其ᕸ\u1a7a\u0f7cൾ몀", num), ClipboardData.b("其婸䍺䡼䙾뎀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其౸\u1a7a\u0f7cൾ몀", num), ClipboardData.b("其婸䍺䡼䙾늀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其\u0b78\u1a7a\u0f7cൾ몀", num), ClipboardData.b("其婸䍺䡼䙾떀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其ᵸ\u1a7a\u0f7cൾ몀", num), ClipboardData.b("其婸䍺䡼䙾뒀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其ᅸ\u1a7a\u0f7cൾ몀", num), ClipboardData.b("其婸䍺䡼䙾란뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其\u1a78ॺᱼൾ\uf380뢂", num), ClipboardData.b("其婸䍺䭼䵾뢀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其ᕸ㩺\u0f7cൾ몀", num), ClipboardData.b("其婸䍺䭼䩾란뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其౸㩺\u0f7cൾ몀", num), ClipboardData.b("其婸䍺䭼䩾뚀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其\u0b78㩺\u0f7cൾ몀", num), ClipboardData.b("其婸䍺䭼䩾릀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其ᵸ㩺\u0f7cൾ몀", num), ClipboardData.b("其婸䍺䭼䩾뢀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其ᅸ㩺\u0f7cൾ몀", num), ClipboardData.b("其婸䍺䭼䥾놀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其ᕸ\u187a\u187cᙾ\ued80뢂", num), ClipboardData.b("其婸䍺䑼䥾릀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其\u0b78\u187a\u187cᙾ\ued80뢂", num), ClipboardData.b("其婸䍺䑼䥾뢀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其ᕸᵺᅼၾ\uee80\uf182뺄", num), ClipboardData.b("其婸䍺䑼䡾놀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其\u0b78ᵺᅼၾ\uee80\uf182뺄", num), ClipboardData.b("其婸䍺䑼䡾낀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其ᕸᑺݼ䑾", num), ClipboardData.b("其婸䉺䭼䡾떀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其\u0a78\u0b7aᱼ᭾\ue480\uf082뺄", num), ClipboardData.b("其婸䉺䕼䵾떀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其\u1a78\u177aࡼᵾ\uf280뢂", num), ClipboardData.b("其婸䉺䕼䵾뚀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其ᅸṺᱼൾ\uf580\uf082뺄", num), ClipboardData.b("其婸䉺䕼䵾뢀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其ᵸቺᱼቾ\uf280뢂", num), ClipboardData.b("其婸䉺䕼䱾놀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其ᕸ\u1a7a፼\u187e몀", num), ClipboardData.b("其婸䉺䵼佾낀뢂", num));
		A_0 = A_0.Replace(ClipboardData.b("其\u0b78\u1a7a፼\u187e몀", num), ClipboardData.b("其婸䉺䵼佾뎀뢂", num));
		return A_0;
	}

	// Token: 0x06003521 RID: 13601 RVA: 0x00311C8C File Offset: 0x00310C8C
	private void ᜈ(string A_0)
	{
		int num = 14;
		for (;;)
		{
			IL_0009:
			switch (0)
			{
			default:
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
					{
						if (false)
						{
						}
						Assembly executingAssembly = Assembly.GetExecutingAssembly();
						XmlSchema xmlSchema = null;
						A_0 = A_0.Replace(ClipboardData.b("剳ᡵ\u1a77ॹ౻䕽", num), ClipboardData.b("\u1a73ᑵ୷\u0a79䝻", num));
						XHTMLValidationType xhtmlvalidateOption = this.ᜏ.Document.XHTMLValidateOption;
						int num2 = 3;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								num2 = 2;
								continue;
							case 1:
								goto IL_00C5;
							case 2:
								goto IL_00C5;
							case 3:
								switch (xhtmlvalidateOption)
								{
								case XHTMLValidationType.Strict:
								{
									Stream manifestResourceStream = executingAssembly.GetManifestResourceStream(ClipboardData.b("❳ٵᅷࡹ\u197b偽쑿\ued81\ue783ꢅ\uda87\uef89ﾋ\ue18d\ue58f\ue091\uf793\uf395\ueb97뒙\ue49b\uf69d풟쾡좣鞥薧\ud9a9\ud8ab\udcad\ud9af톱삳颵삷즹\ud8bb", num));
									xmlSchema = XmlSchema.Read(manifestResourceStream, new ValidationEventHandler(this.ᜀ));
									num2 = 4;
									continue;
								}
								case XHTMLValidationType.Transitional:
									goto IL_010D;
								case XHTMLValidationType.None:
									goto IL_00C5;
								default:
									num2 = 0;
									continue;
								}
								break;
							case 4:
								goto IL_00C5;
							}
							break;
							IL_010D:
							if (true)
							{
							}
							Stream manifestResourceStream2 = executingAssembly.GetManifestResourceStream(ClipboardData.b("❳ٵᅷࡹ\u197b偽쑿\ued81\ue783ꢅ\uda87\uef89ﾋ\ue18d\ue58f\ue091\uf793\uf395\ueb97뒙\ue49b\uf69d풟쾡좣鞥薧\udea9\udeab쾭\udeaf솱\uddb3습톷햹튻\udfbd겿\uecc1볃뗅곇", num));
							xmlSchema = XmlSchema.Read(manifestResourceStream2, new ValidationEventHandler(this.ᜀ));
							num2 = 1;
							continue;
							try
							{
								IL_00C5:
								this.ᜌ = new XmlDocument();
								this.ᜌ.PreserveWhitespace = true;
								this.ᜀ(A_0, xmlSchema);
								return;
							}
							catch (XmlException ex)
							{
								throw new NotSupportedException(ClipboardData.b("\u0c73ṵ౷\u1779ၻ幽\ue67f\ued81\uf683\ueb85\ue987ﺉ겋\ued8d\uf18fﲑ뒓\uf895\uf797\uee99벛ﲝ얟芡힣펥\ud8a7\udaa9쎫\udcad쒯ힱ킳隵\udab7쎹鲻\uedbd낿ꯁ뛃ꏅ\ue6c7軉ꏋ귍ﳏ\ud8d1釓ꓕ\uaad7뗙껛\ue4dd", num) + ex.Message, ex);
							}
							goto IL_010D;
						}
						break;
					}
					}
				}
				break;
			}
		}
	}

	// Token: 0x06003522 RID: 13602 RVA: 0x00311E44 File Offset: 0x00310E44
	private void ᜀ(string A_0, XmlSchema A_1)
	{
		int num = 2;
		switch (0)
		{
		default:
			for (;;)
			{
				A_0 = this.ᜏ(A_0);
				int num2 = 31;
				for (;;)
				{
					string text;
					switch (num2)
					{
					case 0:
						A_0 = A_0.Remove(0, 1);
						num2 = 17;
						continue;
					case 1:
						A_0 = A_0.Remove(0, 1);
						num2 = 12;
						continue;
					case 2:
						try
						{
							num2 = 3;
							for (;;)
							{
								switch (num2)
								{
								case 1:
									num2 = 4;
									continue;
								case 2:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 1;
										continue;
									}
									XmlNode xmlNode = (XmlNode)enumerator.Current;
									xmlNode.ParentNode.RemoveChild(xmlNode);
									num2 = 0;
									continue;
								}
								case 4:
									goto IL_0272;
								}
								IL_024C:
								num2 = 2;
								continue;
								goto IL_024C;
							}
							IL_0272:
							return;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_02BD;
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
										goto IL_02BF;
									}
									break;
								}
							}
							IL_02BD:
							IL_02BF:;
						}
						goto IL_02C0;
					case 3:
						if (text.StartsWith(ClipboardData.b("呧ɩᡫ\u036dᱯ", num)))
						{
							num2 = 25;
							continue;
						}
						goto IL_02C0;
					case 4:
						if (this.ᜌ != null)
						{
							num2 = 11;
							continue;
						}
						return;
					case 5:
						goto IL_045C;
					case 6:
						if (A_0.StartsWith(ClipboardData.b("呧啩ᑫ\u036dᱯѱᅳѵ୷፹፻ၽ", num)))
						{
							num2 = 24;
							continue;
						}
						goto IL_045C;
					case 7:
						goto IL_011C;
					case 8:
						if (A_0.StartsWith(ClipboardData.b("敧", num)))
						{
							num2 = 1;
							continue;
						}
						goto IL_02F6;
					case 9:
						if (!text.StartsWith(ClipboardData.b("呧ɩᡫ\u036dᱯ", num)))
						{
							num2 = 13;
							continue;
						}
						goto IL_0486;
					case 10:
						A_0 = A_0.Remove(0, 1);
						num2 = 5;
						continue;
					case 11:
					{
						XmlNodeList xmlNodeList = this.ᜌ.SelectNodes(ClipboardData.b("䝧䕩ཫŭᵯάᅳᡵ౷剹啻", num));
						IEnumerator enumerator = xmlNodeList.GetEnumerator();
						num2 = 2;
						continue;
					}
					case 12:
						goto IL_02F6;
					case 13:
						num2 = 29;
						continue;
					case 14:
						if (A_0.StartsWith(ClipboardData.b("䡧", num)))
						{
							num2 = 0;
							continue;
						}
						goto IL_040E;
					case 15:
						goto IL_011C;
					case 16:
					{
						string text2 = ClipboardData.b("呧ɩᡫ\u036dᱯ剱\u0c73᭵ᑷᑹ\u0f7b䍽ꉿ", num) + A_1.TargetNamespace + ClipboardData.b("䩧呩", num);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02E5;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					}
					case 17:
						goto IL_040E;
					case 18:
						goto IL_0183;
					case 19:
						if (A_0.StartsWith(ClipboardData.b("执", num)))
						{
							num2 = 10;
							continue;
						}
						goto IL_045C;
					case 20:
						num2 = 32;
						continue;
					case 21:
						goto IL_0486;
					case 22:
						num2 = 6;
						continue;
					case 23:
						A_0 = ClipboardData.b("呧ࡩ\u036b੭९䱱", num) + A_0 + ClipboardData.b("呧䕩\u0e6bŭᑯୱ䩳", num);
						num2 = 21;
						continue;
					case 24:
						goto IL_05AF;
					case 25:
					{
						int num3 = text.IndexOf(ClipboardData.b("噧", num));
						string text2;
						A_0 = text2 + A_0.Remove(0, num3 + 1);
						if (true)
						{
						}
						num2 = 15;
						continue;
					}
					case 26:
						goto IL_0183;
					case 27:
						if (!text.StartsWith(ClipboardData.b("呧䭩\u086bŭ፯ٱ൳ٵᵷ", num)))
						{
							goto IL_02E5;
						}
						goto IL_011C;
					case 28:
					{
						string text2;
						A_0 = text2 + ClipboardData.b("呧ɩ५\u0f6dᑯ䱱䡳ɵᅷ\u0e79ၻ᭽빿뺁ꮃ\uf285\ue187ﺉ\ue08b\ueb8d꺏꺑뮓ﺕﶗﮙ\uf89bꂝ", num) + A_0 + ClipboardData.b("呧䕩ѫ\u1a6dᵯṱ䩳", num);
						num2 = 7;
						continue;
					}
					case 29:
						if (!text.StartsWith(ClipboardData.b("呧ࡩ\u036b੭९", num)))
						{
							num2 = 20;
							continue;
						}
						goto IL_0486;
					case 30:
						if (A_1 != null)
						{
							num2 = 16;
							continue;
						}
						num2 = 9;
						continue;
					case 31:
						if (!A_0.StartsWith(ClipboardData.b("呧啩ᑫ\u036dᱯ剱ɳ፵\u0a77ॹᕻᅽ\uee7f", num)))
						{
							num2 = 22;
							continue;
						}
						goto IL_05AF;
					case 32:
						if (!text.StartsWith(ClipboardData.b("呧䭩\u086bŭ፯ٱ൳ٵᵷ", num)))
						{
							num2 = 23;
							continue;
						}
						goto IL_0486;
					}
					break;
					IL_011C:
					A_0 = this.ᜐ(A_0);
					sprὂ.ᜀ(ref A_0);
					XmlValidatingReader xmlValidatingReader = new XmlValidatingReader(A_0, XmlNodeType.Document, new XmlParserContext(null, null, null, XmlSpace.None));
					xmlValidatingReader.Schemas.Add(A_1);
					this.ᜌ.Load(xmlValidatingReader);
					num2 = 26;
					continue;
					IL_0183:
					num2 = 4;
					continue;
					IL_02C0:
					num2 = 27;
					continue;
					IL_02E5:
					num2 = 28;
					continue;
					IL_02F6:
					num2 = 19;
					continue;
					IL_040E:
					num2 = 8;
					continue;
					IL_045C:
					text = A_0.ToLower();
					num2 = 30;
					continue;
					IL_0486:
					A_0 = this.ᜐ(A_0);
					A_0 = A_0.Replace(ClipboardData.b("乧ѩ\u0e6bᵭo䥱", num), string.Empty);
					this.ᜌ = sprὂ.ᜁ(A_0);
					num2 = 18;
					continue;
					IL_05AF:
					int num4 = A_0.IndexOf(ClipboardData.b("噧", num));
					A_0 = A_0.Remove(0, num4 + 1);
					num2 = 14;
				}
			}
			return;
		}
	}

	// Token: 0x06003523 RID: 13603 RVA: 0x00312468 File Offset: 0x00311468
	private void ᜀ(XmlNodeList A_0)
	{
		int num = 10;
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
			switch (0)
			{
			}
			break;
		}
		XmlNode xmlNode = null;
		IEnumerator enumerator = A_0.GetEnumerator();
		try
		{
			int num2 = 0;
			for (;;)
			{
				XmlNode xmlNode2;
				switch (num2)
				{
				case 1:
					goto IL_01F6;
				case 2:
				{
					ITextRange textRange = this.ᜋ().AppendText(ClipboardData.b("偯", num));
					this.ᜁ(textRange);
					num2 = 11;
					continue;
				}
				case 3:
					num2 = 15;
					continue;
				case 4:
					if (xmlNode2.NodeType == XmlNodeType.Element)
					{
						num2 = 9;
						continue;
					}
					num2 = 13;
					continue;
				case 5:
					goto IL_00BA;
				case 6:
					goto IL_00BA;
				case 7:
					if (!enumerator.MoveNext())
					{
						num2 = 12;
						continue;
					}
					xmlNode2 = (XmlNode)enumerator.Current;
					num2 = 14;
					continue;
				case 9:
					this.ᜎ(xmlNode2);
					num2 = 5;
					continue;
				case 10:
					this.ᜀ(xmlNode2, xmlNode);
					num2 = 6;
					continue;
				case 11:
					goto IL_00BA;
				case 12:
					num2 = 1;
					continue;
				case 13:
					if (xmlNode2.NodeType == XmlNodeType.Whitespace)
					{
						num2 = 3;
						continue;
					}
					goto IL_00BA;
				case 14:
					if (xmlNode2.NodeType == XmlNodeType.Text)
					{
						num2 = 10;
						continue;
					}
					num2 = 4;
					continue;
				case 15:
					if (xmlNode2.Value == ClipboardData.b("偯", num))
					{
						num2 = 2;
						continue;
					}
					goto IL_00BA;
				}
				goto IL_00A2;
				IL_00BA:
				xmlNode = xmlNode2;
				num2 = 8;
				continue;
				IL_0128:
				num2 = 7;
				continue;
				IL_00A2:
				goto IL_0128;
			}
			IL_01F6:;
		}
		finally
		{
			for (;;)
			{
				IDisposable disposable = enumerator as IDisposable;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						disposable.Dispose();
						num2 = 2;
						continue;
					case 1:
						if (disposable != null)
						{
							num2 = 0;
							continue;
						}
						goto IL_023F;
					case 2:
						goto IL_023D;
					}
					break;
				}
			}
			IL_023D:
			IL_023F:;
		}
	}

	// Token: 0x06003524 RID: 13604 RVA: 0x003126D4 File Offset: 0x003116D4
	private void ᜀ(XmlNode A_0, XmlNode A_1)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			int num2 = 28;
			for (;;)
			{
				string text;
				string text2;
				switch (num2)
				{
				case 0:
					this.ᜃ();
					num2 = 19;
					continue;
				case 1:
					if (true)
					{
					}
					text = this.ᜊ.Replace(text, ClipboardData.b("卲", num));
					num2 = 12;
					continue;
				case 2:
				{
					if (A_0.PreviousSibling != null)
					{
						num2 = 24;
						continue;
					}
					ITextRange textRange = this.ᜋ().AppendText(text);
					this.ᜁ(textRange);
					num2 = 9;
					continue;
				}
				case 3:
					goto IL_0344;
				case 4:
					goto IL_0386;
				case 5:
					if (this.\u1712(A_1))
					{
						num2 = 16;
						continue;
					}
					goto IL_0386;
				case 6:
					goto IL_0117;
				case 7:
					if (this.ᜑ(A_0.ParentNode))
					{
						num2 = 3;
						continue;
					}
					goto IL_0117;
				case 8:
					return;
				case 9:
					goto IL_01EC;
				case 10:
					if (A_0.ParentNode.LocalName == ClipboardData.b("Ͳ", num))
					{
						num2 = 34;
						continue;
					}
					goto IL_0190;
				case 11:
					if (text != ClipboardData.b("卲", num))
					{
						num2 = 1;
						continue;
					}
					goto IL_0219;
				case 12:
					goto IL_0219;
				case 13:
					if (A_0.ParentNode.LocalName == ClipboardData.b("ᅲ\u1a74፶x", num))
					{
						num2 = 20;
						continue;
					}
					goto IL_04D9;
				case 14:
					num2 = 15;
					continue;
				case 15:
					if (A_0.ParentNode.LocalName.ToLower() == ClipboardData.b("rմᙶ\u1778", num))
					{
						num2 = 21;
						continue;
					}
					goto IL_0117;
				case 16:
					this.ᜈ();
					num2 = 4;
					continue;
				case 17:
					goto IL_03CB;
				case 18:
					goto IL_0190;
				case 19:
					goto IL_0140;
				case 20:
					num2 = 2;
					continue;
				case 21:
					num2 = 7;
					continue;
				case 22:
					num2 = 27;
					continue;
				case 23:
					if (text2 != string.Empty)
					{
						num2 = 26;
						continue;
					}
					return;
				case 24:
					goto IL_04D9;
				case 25:
					if (this.\u1718)
					{
						num2 = 33;
						continue;
					}
					goto IL_0190;
				case 26:
					this.ᜋ().AppendBookmarkEnd(text2);
					num2 = 8;
					continue;
				case 27:
					if (!(A_0.ParentNode.LocalName.ToLower() == ClipboardData.b("ᅲᥴᡶ\u1a78ၺ౼\u0a7e\uee80\uf782\ue084", num)))
					{
						num2 = 14;
						continue;
					}
					goto IL_0344;
				case 29:
					if (text2 != string.Empty)
					{
						num2 = 32;
						continue;
					}
					goto IL_03CB;
				case 30:
					goto IL_01EC;
				case 31:
					if (A_0.ParentNode.LocalName == ClipboardData.b("ᅲ\u1a74፶x", num))
					{
						num2 = 0;
						continue;
					}
					goto IL_0140;
				case 32:
					this.ᜋ().AppendBookmarkStart(text2);
					num2 = 17;
					continue;
				case 33:
					IL_0459:
					this.ᜈ();
					this.\u1718 = true;
					num2 = 18;
					continue;
				case 34:
					num2 = 25;
					continue;
				}
				if (this.ᜪ)
				{
					num2 = 22;
					continue;
				}
				IL_0117:
				num2 = 5;
				continue;
				IL_0140:
				ITextRange textRange2 = this.ᜋ().AppendText(text);
				this.ᜁ(textRange2);
				num2 = 30;
				continue;
				IL_0190:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0459;
				default:
					if (false)
					{
					}
					num2 = 31;
					continue;
				}
				IL_01EC:
				num2 = 23;
				continue;
				IL_0219:
				text = text.Replace(ClipboardData.b("ᵲ\u1774Ѷॸ䁺", num), '\u00a0'.ToString());
				text = this.ᜀ(text, this.ᜋ());
				num2 = 13;
				continue;
				IL_0344:
				this.ᜈ();
				this.ᜋ().Format.LeftIndent = this.ᜋ().Format.LeftIndent + (float)(this.ᜫ * 36);
				num2 = 6;
				continue;
				IL_0386:
				text2 = this.ᜀ(A_0.ParentNode, ClipboardData.b("\u1a72ᅴ", num));
				num2 = 29;
				continue;
				IL_03CB:
				text = A_0.InnerText.Replace('\n', ' ').Replace('\r', ' ');
				num2 = 11;
				continue;
				IL_04D9:
				num2 = 10;
			}
			return;
		}
		}
	}

	// Token: 0x06003525 RID: 13605 RVA: 0x00312BFC File Offset: 0x00311BFC
	private bool \u1712(XmlNode A_0)
	{
		int num = 2;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				if (!(A_0.LocalName.ToLower() == ClipboardData.b("౧\u0369\u1a6b", num)))
				{
					num2 = 12;
					continue;
				}
				return true;
			case 2:
				num2 = 26;
				continue;
			case 3:
				num2 = 20;
				continue;
			case 4:
				num2 = 19;
				continue;
			case 5:
				if (!(A_0.LocalName.ToLower() == ClipboardData.b("g孩", num)))
				{
					num2 = 8;
					continue;
				}
				return true;
			case 6:
				if (!(A_0.LocalName.ToLower() == ClipboardData.b("ᡧ", num)))
				{
					num2 = 14;
					continue;
				}
				return true;
			case 7:
				num2 = 5;
				continue;
			case 8:
				num2 = 27;
				continue;
			case 9:
				if (!(A_0.LocalName.ToLower() == ClipboardData.b("g奩", num)))
				{
					goto IL_035B;
				}
				return true;
			case 10:
				goto IL_02EA;
			case 11:
				if (!(A_0.LocalName.ToLower() == ClipboardData.b("౧ṩ", num)))
				{
					num2 = 25;
					continue;
				}
				return true;
			case 12:
				num2 = 6;
				continue;
			case 13:
				num2 = 21;
				continue;
			case 14:
				num2 = 15;
				continue;
			case 15:
				if (!(A_0.LocalName.ToLower() == ClipboardData.b("ᵧ٩", num)))
				{
					num2 = 4;
					continue;
				}
				return true;
			case 16:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_035B;
				default:
					if (false)
					{
					}
					if (!(A_0.LocalName.ToLower() == ClipboardData.b("౧\u0e69", num)))
					{
						num2 = 7;
						continue;
					}
					return true;
				}
				break;
			case 17:
				num2 = 9;
				continue;
			case 18:
				num2 = 11;
				continue;
			case 19:
				if (!(A_0.LocalName.ToLower() == ClipboardData.b("ݧ٩", num)))
				{
					num2 = 2;
					continue;
				}
				return true;
			case 20:
				if (!(A_0.LocalName.ToLower() == ClipboardData.b("g彩", num)))
				{
					num2 = 13;
					continue;
				}
				return true;
			case 21:
				if (!(A_0.LocalName.ToLower() == ClipboardData.b("g屩", num)))
				{
					num2 = 24;
					continue;
				}
				return true;
			case 22:
				if (!(A_0.LocalName.ToLower() == ClipboardData.b("g幩", num)))
				{
					if (true)
					{
					}
					num2 = 3;
					continue;
				}
				return true;
			case 23:
				num2 = 22;
				continue;
			case 24:
				num2 = 1;
				continue;
			case 25:
				num2 = 16;
				continue;
			case 26:
				if (A_0.LocalName.ToLower() == ClipboardData.b("ᱧ୩\u0e6bɭᕯ", num))
				{
					num2 = 10;
					continue;
				}
				return false;
			case 27:
				if (!(A_0.LocalName.ToLower() == ClipboardData.b("g塩", num)))
				{
					num2 = 17;
					continue;
				}
				return true;
			}
			if (A_0 != null)
			{
				num2 = 18;
				continue;
			}
			return false;
			IL_035B:
			num2 = 23;
		}
		return true;
		IL_02EA:
		return true;
	}

	// Token: 0x06003526 RID: 13606 RVA: 0x00312FF8 File Offset: 0x00311FF8
	private bool ᜑ(XmlNode A_0)
	{
		int num = 5;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00DC;
			case 1:
				if (true)
				{
				}
				if (A_0.PreviousSibling.Name == ClipboardData.b("䡪Ṭٮᙰᵲᱴᅶၸ\u187aᱼᅾ\uf580꺂\uf284\uef86\ue088ﾊ\ue88cﲎ\ue190\uf292\uf694\uf296", num))
				{
					num2 = 8;
					continue;
				}
				return false;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00EF;
				default:
					if (false)
					{
					}
					if (!(A_0.PreviousSibling.Name == ClipboardData.b("䡪\u1a6cݮᡰݲ\u1074Ѷॸ\u1a7aṼ\u1a7e", num)))
					{
						num2 = 6;
						continue;
					}
					goto IL_006F;
				}
				break;
			case 3:
				goto IL_00DC;
			case 5:
				return true;
			case 6:
				num2 = 1;
				continue;
			case 7:
				if (A_0.PreviousSibling == null)
				{
					goto IL_00EF;
				}
				num2 = 2;
				continue;
			case 8:
				goto IL_006F;
			}
			if (A_0.ParentNode.LocalName.ToLower() == ClipboardData.b("४ŬnተᡲѴɶᙸ\u0f7a\u187c", num))
			{
				num2 = 3;
				continue;
			}
			return false;
			IL_006F:
			A_0 = A_0.PreviousSibling;
			num2 = 0;
			continue;
			IL_00DC:
			num2 = 7;
			continue;
			IL_00EF:
			num2 = 5;
		}
		return true;
	}

	// Token: 0x06003527 RID: 13607 RVA: 0x0031314C File Offset: 0x0031214C
	private string ᜀ(string A_0, Paragraph A_1)
	{
		int num = 6;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 9;
				continue;
			case 1:
				if (A_1.ChildObjects.LastItem != null)
				{
					num2 = 8;
					continue;
				}
				goto IL_0147;
			case 2:
				return A_0;
			case 3:
				num2 = 1;
				continue;
			case 4:
				return A_0;
			case 5:
				if (A_1.ChildObjects.LastItem.DocumentObjectType == DocumentObjectType.Break)
				{
					num2 = 11;
					continue;
				}
				goto IL_0147;
			case 7:
				if (!(A_1.Text == ""))
				{
					num2 = 0;
					continue;
				}
				goto IL_00FD;
			case 8:
				num2 = 5;
				continue;
			case 9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					if (A_1.Text == null)
					{
						num2 = 10;
						continue;
					}
					return A_0;
				}
				break;
			case 10:
				goto IL_00FD;
			case 11:
				A_0 = A_0.TrimStart(new char[0]);
				num2 = 4;
				continue;
			}
			if (A_0.StartsWith(ClipboardData.b("䱫", num)))
			{
				num2 = 3;
				continue;
			}
			break;
			IL_00FD:
			A_0 = A_0.TrimStart(new char[0]);
			num2 = 2;
			continue;
			IL_0147:
			num2 = 7;
		}
		return A_0;
	}

	// Token: 0x06003528 RID: 13608 RVA: 0x003132D0 File Offset: 0x003122D0
	private void ᜈ()
	{
		for (;;)
		{
			this.\u1712 = new Paragraph(this.ᜏ.Document);
			this.ᜏ.Add(this.\u1712);
			this.\u1712.Format.BeforeSpacing = 0f;
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜤ != null)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					for (;;)
					{
						ParagraphFormat format = this.\u1712.Format;
						format.BackColor = this.ᜤ.ᜍ();
						format.LeftIndent = this.ᜤ.ᜎ();
						format.HorizontalAlignment = this.ᜤ.ᜌ();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_00CB;
						}
					}
					IL_00CB:
					if (false)
					{
					}
					num = 2;
					continue;
				case 2:
					return;
				case 3:
					if (this.ᜥ)
					{
						num = 4;
						continue;
					}
					return;
				case 4:
					if (true)
					{
					}
					num = 0;
					continue;
				}
				break;
			}
		}
	}

	// Token: 0x06003529 RID: 13609 RVA: 0x003133F0 File Offset: 0x003123F0
	private void ᜐ(XmlNode A_0)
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
		this.ᜇ(A_0);
		this.ᜀ(A_0.ChildNodes);
		this.ᜃ();
	}

	// Token: 0x0600352A RID: 13610 RVA: 0x00313444 File Offset: 0x00312444
	private bool ᜏ(XmlNode A_0)
	{
		int num = 5;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return true;
			case 1:
				if (A_0.PreviousSibling == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 3;
				continue;
			case 2:
				goto IL_0096;
			case 3:
				if (A_0.PreviousSibling.Name == ClipboardData.b("䡪\u1a6cݮᡰݲ\u1074Ѷॸ\u1a7aṼ\u1a7e", num))
				{
					num2 = 4;
					continue;
				}
				return false;
			case 4:
				A_0 = A_0.PreviousSibling;
				num2 = 8;
				continue;
			case 6:
				return true;
			case 7:
				if (!(A_0.ParentNode.Name.ToLower() == ClipboardData.b("ݪѬ", num)))
				{
					return false;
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
					num2 = 0;
					continue;
				}
				break;
			case 8:
				goto IL_0096;
			}
			IL_003D:
			if (true)
			{
			}
			if (A_0.ParentNode.Name.ToLower() == ClipboardData.b("Ὢ६", num))
			{
				num2 = 2;
				continue;
			}
			num2 = 7;
			continue;
			goto IL_003D;
			IL_0096:
			num2 = 1;
		}
		return false;
	}

	// Token: 0x0600352B RID: 13611 RVA: 0x003135A0 File Offset: 0x003125A0
	private void ᜎ(XmlNode A_0)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			for (;;)
			{
				if (true)
				{
				}
				string text = A_0.Name.ToLower();
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						spr᧓.\u17C8 = new Dictionary<string, int>(20)
						{
							{
								ClipboardData.b("\u086bݭɯ", num),
								0
							},
							{
								ClipboardData.b("\u0e6bŭᑯୱ", num),
								1
							},
							{
								ClipboardData.b("ᱫ", num),
								2
							},
							{
								ClipboardData.b("kݭ", num),
								3
							},
							{
								ClipboardData.b("\u086b\u1a6d", num),
								4
							},
							{
								ClipboardData.b("\u086b੭", num),
								5
							},
							{
								ClipboardData.b("k٭", num),
								6
							},
							{
								ClipboardData.b("\u086bݭٯ", num),
								7
							},
							{
								ClipboardData.b("ѫ彭", num),
								8
							},
							{
								ClipboardData.b("ѫ屭", num),
								9
							},
							{
								ClipboardData.b("ѫ嵭", num),
								10
							},
							{
								ClipboardData.b("ѫ婭", num),
								11
							},
							{
								ClipboardData.b("ѫ孭", num),
								12
							},
							{
								ClipboardData.b("ѫ塭", num),
								13
							},
							{
								ClipboardData.b("ѫ奭", num),
								14
							},
							{
								ClipboardData.b("ᡫ\u0f6dቯṱᅳ", num),
								15
							},
							{
								ClipboardData.b("ի\u036dᝯ", num),
								16
							},
							{
								ClipboardData.b("൫", num),
								17
							},
							{
								ClipboardData.b("\u0e6bᱭ", num),
								18
							},
							{
								ClipboardData.b("\u0e6bɭὯᅱέݵ൷ᕹࡻ᭽", num),
								19
							}
						};
						num2 = 2;
						continue;
					case 1:
						num2 = 12;
						continue;
					case 2:
						goto IL_00EE;
					case 3:
						goto IL_01FF;
					case 4:
						num2 = 6;
						continue;
					case 5:
					{
						string text2;
						if ((text2 = text) != null)
						{
							num2 = 4;
							continue;
						}
						goto IL_01EC;
					}
					case 6:
						if (spr᧓.\u17C8 == null)
						{
							num2 = 0;
							continue;
						}
						goto IL_00EE;
					case 7:
						if (!(A_0.ParentNode.Name.ToLower() == ClipboardData.b("ᡫ੭", num)))
						{
							goto IL_02DC;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D7;
						default:
							if (false)
							{
							}
							num2 = 13;
							continue;
						}
						break;
					case 8:
						goto IL_01EC;
					case 9:
						goto IL_031C;
					case 10:
					{
						string text2;
						int num3;
						if (spr᧓.\u17C8.TryGetValue(text2, out num3))
						{
							num2 = 1;
							continue;
						}
						goto IL_01EC;
					}
					case 11:
						num2 = 8;
						continue;
					case 12:
					{
						int num3;
						switch (num3)
						{
						case 0:
						case 1:
							goto IL_025B;
						case 2:
							num2 = 7;
							continue;
						case 3:
						case 4:
						case 5:
						case 6:
							goto IL_0350;
						case 7:
							goto IL_0370;
						case 8:
							goto IL_0153;
						case 9:
							goto IL_00AD;
						case 10:
							goto IL_05B3;
						case 11:
							goto IL_038A;
						case 12:
							goto IL_0120;
						case 13:
							goto IL_0094;
						case 14:
							goto IL_0337;
						case 15:
							goto IL_059F;
						case 16:
							goto IL_00D7;
						case 17:
							goto IL_01CD;
						case 18:
							goto IL_0321;
						case 19:
							goto IL_0139;
						default:
							num2 = 11;
							continue;
						}
						break;
					}
					case 13:
					{
						bool flag = this.ᜅ(A_0);
						this.ᜐ(A_0);
						this.ᜀ(flag);
						this.\u1712 = null;
						num2 = 15;
						continue;
					}
					case 14:
						if (A_0.ParentNode.Name.ToLower() != ClipboardData.b("ᡫ੭", num))
						{
							num2 = 9;
							continue;
						}
						return;
					case 15:
						goto IL_02DC;
					}
					break;
					IL_00EE:
					num2 = 10;
					continue;
					IL_01EC:
					this.ᜉ(A_0);
					num2 = 3;
					continue;
					IL_02DC:
					num2 = 14;
				}
			}
			IL_0094:
			spr\u1DE8.ᜂ ᜂ = this.ᜆ(A_0);
			this.ᜀ(ᜂ, 7f, BuiltinStyle.Heading6, A_0, true, false);
			return;
			IL_00AD:
			ᜂ = this.ᜆ(A_0);
			this.ᜀ(ᜂ, 18f, BuiltinStyle.Heading2, A_0, true, false);
			return;
			IL_00D7:
			ᜂ = this.ᜆ(A_0);
			this.ᜊ(A_0);
			this.ᜀ(true);
			return;
			IL_0120:
			ᜂ = this.ᜆ(A_0);
			this.ᜀ(ᜂ, 10f, BuiltinStyle.Heading5, A_0, true, false);
			return;
			IL_0139:
			this.ᜍ(A_0);
			this.ᜀ(A_0.ChildNodes);
			this.ᜇ();
			return;
			IL_0153:
			ᜂ = this.ᜆ(A_0);
			this.ᜀ(ᜂ, 24f, BuiltinStyle.Heading1, A_0, true, false);
			return;
			IL_01CD:
			ᜂ = this.ᜆ(A_0);
			ᜂ.\u1714 = BuiltinStyle.Hyperlink;
			this.ᜋ(A_0);
			this.ᜀ(true);
			return;
			IL_01FF:
			return;
			IL_025B:
			this.ᜀ(A_0.ChildNodes);
			return;
			IL_031C:
			bool flag2 = this.ᜅ(A_0);
			this.ᜈ();
			this.ᜐ(A_0);
			this.ᜀ(flag2);
			this.\u1712 = null;
			return;
			IL_0321:
			this.ᜆ(A_0);
			this.ᜋ().AppendBreak(BreakType.LineBreak);
			return;
			IL_0337:
			ᜂ = this.ᜆ(A_0);
			this.ᜀ(ᜂ, 12f, BuiltinStyle.Heading7, A_0, false, false);
			return;
			IL_0350:
			bool flag3 = this.ᜅ(A_0);
			this.ᜈ(A_0);
			this.ᜀ(flag3);
			this.\u1712 = null;
			return;
			IL_0370:
			this.ᜌ(A_0);
			this.ᜀ(A_0.ChildNodes);
			this.ᜆ();
			return;
			IL_038A:
			ᜂ = this.ᜆ(A_0);
			this.ᜀ(ᜂ, 12f, BuiltinStyle.Heading4, A_0, true, false);
			return;
			IL_059F:
			this.ᜄ();
			this.ᜀ(A_0);
			this.ᜅ();
			return;
			IL_05B3:
			ᜂ = this.ᜆ(A_0);
			this.ᜀ(ᜂ, 13f, BuiltinStyle.Heading3, A_0, true, false);
			return;
		}
		}
	}

	// Token: 0x0600352C RID: 13612 RVA: 0x00313B7C File Offset: 0x00312B7C
	private void ᜀ(spr\u1DE8.ᜂ A_0, float A_1, BuiltinStyle A_2, XmlNode A_3, bool A_4, bool A_5)
	{
		for (;;)
		{
			A_0.ᜄ(A_4);
			A_0.ᜂ(A_5);
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_007B;
				case 1:
					if (A_1 > 0f)
					{
						num = 2;
						continue;
					}
					goto IL_007D;
				case 2:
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
						A_0.ᜁ(A_1);
						num = 0;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_007B:
		IL_007D:
		A_0.\u1714 = A_2;
		this.ᜈ(A_3);
		this.ᜀ(true);
		this.\u1712 = null;
	}

	// Token: 0x0600352D RID: 13613 RVA: 0x00313C24 File Offset: 0x00312C24
	private void ᜍ(XmlNode A_0)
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
		this.ᜪ = true;
		this.ᜫ++;
		this.ᜌ(A_0);
	}

	// Token: 0x0600352E RID: 13614 RVA: 0x00313C7C File Offset: 0x00312C7C
	private void ᜇ()
	{
		for (;;)
		{
			IL_0014:
			this.ᜫ--;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜫ == 0)
					{
						num = 2;
						continue;
					}
					goto IL_007B;
				case 1:
					goto IL_0079;
				case 2:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0014;
					}
					if (false)
					{
					}
					this.ᜪ = false;
					num = 1;
					continue;
				}
				break;
			}
		}
		IL_0079:
		IL_007B:
		this.ᜆ();
	}

	// Token: 0x0600352F RID: 13615 RVA: 0x00313D0C File Offset: 0x00312D0C
	private void ᜌ(XmlNode A_0)
	{
		int num = 7;
		int num2 = 15;
		HorizontalAlignment horizontalAlignment;
		for (;;)
		{
			bool flag;
			switch (num2)
			{
			case 0:
				goto IL_0097;
			case 1:
				if (this.ᜤ == null)
				{
					num2 = 6;
					continue;
				}
				return;
			case 2:
				goto IL_01AE;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0197;
				default:
					if (false)
					{
					}
					this.ᜤ = new spr\u1DE8.ᜂ();
					num2 = 14;
					continue;
				}
				break;
			case 4:
				num2 = 5;
				continue;
			case 5:
				if (!this.ᜤ.ᜀ(10))
				{
					num2 = 7;
					continue;
				}
				goto IL_0171;
			case 6:
				num2 = 10;
				continue;
			case 7:
				goto IL_0222;
			case 8:
				goto IL_01B0;
			case 9:
				if (this.ᜤ != null)
				{
					num2 = 4;
					continue;
				}
				goto IL_0171;
			case 10:
				if (horizontalAlignment != HorizontalAlignment.Left)
				{
					num2 = 3;
					continue;
				}
				return;
			case 11:
				this.ᜤ = this.ᜍ.Peek();
				num2 = 8;
				continue;
			case 12:
				goto IL_0197;
			case 13:
				this.ᜦ.Push(this.ᜤ);
				this.\u1712 = null;
				if (true)
				{
				}
				num2 = 0;
				continue;
			case 14:
				if (!this.ᜤ.ᜀ(10))
				{
					num2 = 12;
					continue;
				}
				return;
			case 16:
				if (flag)
				{
					num2 = 11;
					continue;
				}
				goto IL_01B0;
			}
			if (this.ᜥ)
			{
				num2 = 13;
				continue;
			}
			IL_0097:
			this.ᜥ = true;
			horizontalAlignment = this.ᜀ(this.ᜀ(A_0, ClipboardData.b("౬\u036eᡰᑲ᭴", num)), HorizontalAlignment.Left);
			flag = false;
			flag = this.ᜅ(A_0);
			num2 = 16;
			continue;
			IL_0171:
			num2 = 1;
			continue;
			IL_0197:
			this.ᜤ.ᜀ(horizontalAlignment);
			num2 = 2;
			continue;
			IL_01B0:
			this.ᜎ.Push(flag);
			num2 = 9;
		}
		IL_01AE:
		return;
		IL_0222:
		this.ᜤ.ᜀ(horizontalAlignment);
	}

	// Token: 0x06003530 RID: 13616 RVA: 0x00313F40 File Offset: 0x00312F40
	private void ᜆ()
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_009D;
			case 1:
				this.ᜥ = this.ᜦ.Count > 0;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_009D;
				default:
					if (false)
					{
					}
					num = 0;
					continue;
				}
				break;
			case 2:
				this.ᜍ.Pop();
				num = 4;
				continue;
			case 4:
				goto IL_00CE;
			}
			if (true)
			{
			}
			this.ᜤ = ((this.ᜦ.Count > 0) ? this.ᜦ.Pop() : null);
			num = 1;
			continue;
			IL_009D:
			if (!this.ᜎ.Pop())
			{
				break;
			}
			num = 2;
		}
		IL_00CE:
		this.\u1712 = null;
	}

	// Token: 0x06003531 RID: 13617 RVA: 0x00314030 File Offset: 0x00313030
	private void ᜅ()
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
		this.\u1713 = this.ᜑ.Pop();
		this.ᜏ = this.ᜐ.Pop();
		this.ᜢ = this.ᜧ.Pop();
		this.\u1712 = null;
	}

	// Token: 0x06003532 RID: 13618 RVA: 0x003140A8 File Offset: 0x003130A8
	private void ᜄ()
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
		this.ᜐ.Push(this.ᜏ);
		this.ᜑ.Push(this.\u1713);
		this.ᜧ.Push(this.ᜢ);
	}

	// Token: 0x06003533 RID: 13619 RVA: 0x00314118 File Offset: 0x00313118
	private void ᜋ(XmlNode A_0)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			HyperlinkType hyperlinkType;
			string text;
			string text4;
			DocPicture docPicture;
			for (;;)
			{
				bool flag = false;
				hyperlinkType = HyperlinkType.None;
				text = null;
				string text2 = null;
				string text3 = null;
				text4 = this.ᜀ(A_0, ClipboardData.b("\u0e65\u1a67ཀྵ੫", num));
				this.ᜀ(A_0, ClipboardData.b("ብ१ᡩ୫୭ѯ", num));
				docPicture = new DocPicture(this.ᜋ().Document);
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (text != null)
						{
							num2 = 14;
							continue;
						}
						goto IL_0577;
					case 1:
						text = A_0.InnerText;
						num2 = 0;
						continue;
					case 2:
						goto IL_0127;
					case 3:
						hyperlinkType = HyperlinkType.Bookmark;
						text4 = text4.Replace(ClipboardData.b("䕥", num), string.Empty);
						num2 = 2;
						continue;
					case 4:
						if (!flag)
						{
							num2 = 1;
							continue;
						}
						goto IL_0577;
					case 5:
						goto IL_04AC;
					case 6:
						if (A_0.HasChildNodes)
						{
							num2 = 15;
							continue;
						}
						goto IL_048C;
					case 7:
						if (!text4.StartsWith(ClipboardData.b("\u0e65ᱧṩᱫ", num)))
						{
							num2 = 17;
							continue;
						}
						goto IL_04AC;
					case 8:
						text = this.ᜁ(text);
						num2 = 10;
						continue;
					case 9:
						goto IL_046E;
					case 10:
						goto IL_0577;
					case 11:
						goto IL_04BA;
					case 12:
						if (text4.StartsWith(ClipboardData.b("䕥", num)))
						{
							num2 = 3;
							continue;
						}
						goto IL_0408;
					case 13:
						hyperlinkType = HyperlinkType.EMailLink;
						num2 = 16;
						continue;
					case 14:
						num2 = 18;
						continue;
					case 15:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00F8;
						default:
						{
							if (false)
							{
							}
							IEnumerator enumerator = A_0.ChildNodes.GetEnumerator();
							num2 = 21;
							continue;
						}
						}
						break;
					case 16:
						goto IL_00F8;
					case 17:
						num2 = 19;
						continue;
					case 18:
						if (text.Length > 0)
						{
							num2 = 8;
							continue;
						}
						goto IL_0577;
					case 19:
						if (text4.StartsWith(ClipboardData.b("ᅥὧᵩ", num)))
						{
							num2 = 5;
							continue;
						}
						hyperlinkType = HyperlinkType.FileLink;
						text4 = this.ᜍ() + text4;
						num2 = 9;
						continue;
					case 20:
						if (text4.StartsWith(ClipboardData.b("\u0b65१\u0369k\u1a6dὯ䡱", num)))
						{
							num2 = 13;
							continue;
						}
						num2 = 7;
						continue;
					case 21:
						try
						{
							num2 = 7;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									if (File.Exists(text2))
									{
										num2 = 13;
										continue;
									}
									num2 = 17;
									continue;
								case 1:
									goto IL_01DE;
								case 2:
									goto IL_03AE;
								case 3:
									goto IL_01DE;
								case 4:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 18;
										continue;
									}
									XmlNode xmlNode = (XmlNode)enumerator.Current;
									num2 = 14;
									continue;
								}
								case 5:
									if (text3.Length > 0)
									{
										num2 = 8;
										continue;
									}
									goto IL_01EE;
								case 6:
								{
									XmlNode xmlNode;
									text2 = this.ᜀ(xmlNode, ClipboardData.b("ᕥ\u1a67३", num));
									text3 = this.ᜀ(xmlNode, ClipboardData.b("ݥѧṩ", num));
									num2 = 0;
									continue;
								}
								case 8:
									text = this.ᜁ(text3);
									num2 = 1;
									continue;
								case 9:
									if (text3 != null)
									{
										num2 = 11;
										continue;
									}
									goto IL_01EE;
								case 10:
									goto IL_01DE;
								case 11:
									num2 = 5;
									continue;
								case 12:
									goto IL_03BA;
								case 13:
									docPicture.LoadImage(Image.FromFile(text2));
									num2 = 10;
									continue;
								case 14:
								{
									XmlNode xmlNode;
									if (xmlNode.LocalName.ToLower() == ClipboardData.b("ཥէ൩", num))
									{
										num2 = 6;
										continue;
									}
									break;
								}
								case 15:
									goto IL_01DE;
								case 16:
									docPicture.LoadImage(Image.FromFile(this.ᜍ() + text2));
									num2 = 15;
									continue;
								case 17:
									if (File.Exists(this.ᜍ() + text2))
									{
										num2 = 16;
										continue;
									}
									num2 = 9;
									continue;
								case 18:
									goto IL_03AE;
								}
								goto IL_01C1;
								IL_01DE:
								flag = true;
								num2 = 2;
								continue;
								IL_01EE:
								Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ClipboardData.b("㕥ᡧ\u0369ṫ୭幯㙱\u1b73ᕵ噷⡹\u197bൽ\uef7f\uf781\uf683\ue585\ued87黎ꊋﺍ憐\uf191\ue093\ue395\uea97ﾙ쎛\uf09d쾟횡슣즥\udda7쒩좫肭\udaaf슱펳", num));
								docPicture.LoadImage(Image.FromStream(manifestResourceStream));
								num2 = 3;
								continue;
								IL_034A:
								num2 = 4;
								continue;
								IL_01C1:
								goto IL_034A;
								IL_03AE:
								num2 = 12;
							}
							IL_03BA:
							goto IL_048C;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_0405;
									case 1:
										if (disposable != null)
										{
											num2 = 2;
											continue;
										}
										goto IL_0407;
									case 2:
										disposable.Dispose();
										num2 = 0;
										continue;
									}
									break;
								}
							}
							IL_0405:
							IL_0407:;
						}
						goto IL_0408;
					}
					break;
					IL_0408:
					if (true)
					{
					}
					num2 = 20;
					continue;
					IL_048C:
					num2 = 4;
					continue;
					IL_04AC:
					hyperlinkType = HyperlinkType.WebLink;
					num2 = 11;
					continue;
					IL_0577:
					num2 = 12;
				}
			}
			IL_00F8:
			IL_0127:
			IL_046E:
			IL_04BA:
			this.ᜋ().ᜀ(text4, text, docPicture, hyperlinkType);
			return;
		}
		}
	}

	// Token: 0x06003534 RID: 13620 RVA: 0x00314704 File Offset: 0x00313704
	private void ᜀ(XmlNode A_0, IPicture A_1)
	{
		int num = 0;
		switch (0)
		{
		default:
			for (;;)
			{
				bool flag = false;
				bool flag2 = false;
				IEnumerator enumerator = A_0.Attributes.GetEnumerator();
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						if (true)
						{
						}
						if (!flag2)
						{
							num2 = 6;
							continue;
						}
						goto IL_0068;
					case 2:
						try
						{
							num2 = 4;
							for (;;)
							{
								int num3;
								switch (num2)
								{
								case 0:
									goto IL_016C;
								case 1:
									num2 = 16;
									continue;
								case 3:
								{
									string text;
									if (!(text == ClipboardData.b("\u0e65൧\u0369୫٭ѯ", num)))
									{
										num2 = 13;
										continue;
									}
									string text2;
									A_1.Height = Convert.ToSingle(this.ᜑ(text2));
									flag = true;
									num2 = 0;
									continue;
								}
								case 5:
									num2 = 17;
									continue;
								case 6:
									num2 = 27;
									continue;
								case 7:
									num2 = 26;
									continue;
								case 8:
									goto IL_016C;
								case 9:
								{
									if (!enumerator.MoveNext())
									{
										num2 = 7;
										continue;
									}
									XmlAttribute xmlAttribute = (XmlAttribute)enumerator.Current;
									num2 = 11;
									continue;
								}
								case 10:
									goto IL_02BA;
								case 11:
								{
									XmlAttribute xmlAttribute;
									string text3;
									if ((text3 = xmlAttribute.Name.ToLower()) != null)
									{
										num2 = 21;
										continue;
									}
									break;
								}
								case 12:
								{
									string text3;
									if (!(text3 == ClipboardData.b("\u0e65൧\u0369୫٭ѯ", num)))
									{
										num2 = 1;
										continue;
									}
									XmlAttribute xmlAttribute;
									A_1.Height = Convert.ToSingle(this.ᜑ(xmlAttribute.Value));
									flag = true;
									num2 = 2;
									continue;
								}
								case 13:
									num2 = 14;
									continue;
								case 14:
								{
									string text;
									if (!(text == ClipboardData.b("ᅥŧ\u0e69ᡫ٭", num)))
									{
										num2 = 5;
										continue;
									}
									string text2;
									A_1.Width = Convert.ToSingle(this.ᜑ(text2));
									flag2 = true;
									num2 = 8;
									continue;
								}
								case 15:
								{
									int num4;
									if (num3 >= num4 - 1)
									{
										num2 = 24;
										continue;
									}
									string[] array;
									string text4 = array[num3].ToLower().Trim();
									string text2 = array[num3 + 1].ToLower().Trim();
									num2 = 22;
									continue;
								}
								case 16:
								{
									string text3;
									if (!(text3 == ClipboardData.b("ᅥŧ\u0e69ᡫ٭", num)))
									{
										num2 = 20;
										continue;
									}
									XmlAttribute xmlAttribute;
									A_1.Width = Convert.ToSingle(this.ᜑ(xmlAttribute.Value));
									flag2 = true;
									num2 = 18;
									continue;
								}
								case 17:
									goto IL_016C;
								case 19:
								{
									string text3;
									if (!(text3 == ClipboardData.b("ᕥᱧ፩k୭", num)))
									{
										num2 = 6;
										continue;
									}
									XmlAttribute xmlAttribute;
									string value = xmlAttribute.Value;
									string[] array = value.Split(new char[] { ';', ':' });
									num3 = 0;
									int num4 = array.Length;
									num2 = 23;
									continue;
								}
								case 20:
									num2 = 19;
									continue;
								case 21:
									num2 = 12;
									continue;
								case 22:
								{
									string text;
									string text4;
									if ((text = text4) != null)
									{
										num2 = 25;
										continue;
									}
									goto IL_016C;
								}
								case 23:
									goto IL_02BA;
								case 25:
									num2 = 3;
									continue;
								case 26:
									goto IL_045C;
								}
								goto IL_0156;
								IL_016C:
								num3 += 2;
								num2 = 10;
								continue;
								IL_0183:
								num2 = 9;
								continue;
								IL_0156:
								goto IL_0183;
								IL_02BA:
								num2 = 15;
							}
							IL_045C:
							goto IL_0520;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num2 = 0;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										if (disposable != null)
										{
											num2 = 2;
											continue;
										}
										goto IL_04A9;
									case 1:
										goto IL_04A7;
									case 2:
										disposable.Dispose();
										num2 = 1;
										continue;
									}
									break;
								}
							}
							IL_04A7:
							IL_04A9:;
						}
						goto IL_04AA;
						IL_0520:
						num2 = 1;
						continue;
					case 3:
						goto IL_0504;
					case 4:
						goto IL_0068;
					case 5:
						if (!flag)
						{
							num2 = 10;
							continue;
						}
						return;
					case 6:
						num2 = 3;
						continue;
					case 7:
						if (A_1.Image == null)
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0504;
						default:
							if (false)
							{
							}
							num2 = 8;
							continue;
						}
						break;
					case 8:
						A_1.Height = (float)A_1.Image.Height * 0.75f;
						num2 = 0;
						continue;
					case 9:
						A_1.Width = (float)A_1.Image.Width * 0.75f;
						num2 = 4;
						continue;
					case 10:
						goto IL_04AA;
					}
					break;
					IL_0068:
					num2 = 5;
					continue;
					IL_04AA:
					num2 = 7;
					continue;
					IL_0504:
					if (A_1.Image == null)
					{
						goto IL_0068;
					}
					num2 = 9;
				}
			}
			return;
		}
	}

	// Token: 0x06003535 RID: 13621 RVA: 0x00314C78 File Offset: 0x00313C78
	private void ᜊ(XmlNode A_0)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			IPicture picture;
			for (;;)
			{
				string text = this.ᜀ(A_0, ClipboardData.b("Ṭᵮተ", num));
				picture = new DocPicture(this.ᜏ.Document);
				int num2 = 17;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						try
						{
							WebClient webClient;
							Stream stream = webClient.OpenRead(text);
							try
							{
								picture = this.ᜋ().AppendPicture(Image.FromStream(stream));
							}
							finally
							{
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_01A1;
									case 1:
										((IDisposable)stream).Dispose();
										num2 = 0;
										continue;
									}
									if (stream == null)
									{
										break;
									}
									num2 = 1;
								}
								IL_01A1:;
							}
							goto IL_0116;
						}
						finally
						{
							num2 = 0;
							for (;;)
							{
								WebClient webClient;
								switch (num2)
								{
								case 1:
									((IDisposable)webClient).Dispose();
									num2 = 2;
									continue;
								case 2:
									goto IL_01E4;
								}
								if (webClient == null)
								{
									break;
								}
								num2 = 1;
							}
							IL_01E4:;
						}
						goto IL_01E7;
					case 1:
						goto IL_0116;
					case 2:
						try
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
								WebClient webClient2;
								Uri uri;
								Stream stream2 = webClient2.OpenRead(uri);
								try
								{
									picture = this.ᜋ().AppendPicture(Image.FromStream(stream2));
								}
								finally
								{
									num2 = 2;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											((IDisposable)stream2).Dispose();
											num2 = 1;
											continue;
										case 1:
											goto IL_03BB;
										}
										if (stream2 == null)
										{
											break;
										}
										num2 = 0;
									}
									IL_03BB:;
								}
								break;
							}
							}
							goto IL_0116;
						}
						finally
						{
							num2 = 1;
							for (;;)
							{
								WebClient webClient2;
								switch (num2)
								{
								case 0:
									((IDisposable)webClient2).Dispose();
									num2 = 2;
									continue;
								case 2:
									goto IL_0400;
								}
								if (webClient2 == null)
								{
									break;
								}
								num2 = 0;
							}
							IL_0400:;
						}
						goto IL_0403;
					case 3:
					{
						WebClient webClient = new WebClient();
						num2 = 0;
						continue;
					}
					case 4:
					{
						TableCell tableCell = this.ᜋ().Owner as TableCell;
						TableRow ownerRow = tableCell.OwnerRow;
						num2 = 12;
						continue;
					}
					case 5:
					{
						if (File.Exists(this.ᜍ() + ClipboardData.b("ㅬ", num) + text))
						{
							num2 = 9;
							continue;
						}
						Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ClipboardData.b("㹬ὮᡰŲ\u1074奶㵸ᑺṼ兾펀\ue682\uf684\ue886ﲈ力\uee8c\uea8e\ue290붒\ue594ﺖ滛\uef9a\ue89c\ued9e쒠ﲢ쮤좦\udda8춪슬\udaae\udfb0ힲ鮴\uddb6즸\udcba", num));
						picture = this.ᜋ().AppendPicture(Image.FromStream(manifestResourceStream));
						num2 = 14;
						continue;
					}
					case 6:
						picture = this.ᜋ().AppendPicture(Image.FromFile(text));
						num2 = 11;
						continue;
					case 7:
						if (this.ᜋ().Owner is TableCell)
						{
							num2 = 4;
							continue;
						}
						goto IL_042B;
					case 8:
					{
						Uri uri = new Uri(this.\u1716, text);
						WebClient webClient2 = new WebClient();
						num2 = 2;
						continue;
					}
					case 9:
						picture = this.ᜋ().AppendPicture(Image.FromFile(this.ᜍ() + ClipboardData.b("ㅬ", num) + text));
						num2 = 1;
						continue;
					case 10:
						goto IL_0241;
					case 11:
						goto IL_0116;
					case 12:
					{
						TableRow ownerRow;
						if (ownerRow.Height < picture.Height)
						{
							num2 = 16;
							continue;
						}
						goto IL_042B;
					}
					case 13:
						if (this.\u1716 != null)
						{
							num2 = 8;
							continue;
						}
						goto IL_0403;
					case 14:
						goto IL_0116;
					case 15:
						if (File.Exists(text))
						{
							num2 = 6;
							continue;
						}
						goto IL_01E7;
					case 16:
					{
						TableRow ownerRow;
						ownerRow.Height = picture.Height;
						num2 = 10;
						continue;
					}
					case 17:
						if (Uri.IsWellFormedUriString(text, UriKind.Absolute))
						{
							if (true)
							{
							}
							num2 = 3;
							continue;
						}
						num2 = 13;
						continue;
					}
					break;
					IL_0116:
					num2 = 7;
					continue;
					IL_01E7:
					num2 = 5;
					continue;
					IL_0403:
					num2 = 15;
				}
			}
			IL_0241:
			IL_042B:
			this.ᜀ(A_0, picture);
			return;
		}
		}
	}

	// Token: 0x06003536 RID: 13622 RVA: 0x003150EC File Offset: 0x003140EC
	private void ᜉ(XmlNode A_0)
	{
		int num = 0;
		switch (0)
		{
		default:
			for (;;)
			{
				string text = A_0.Name.ToLower();
				int num2 = 1;
				for (;;)
				{
					spr\u1DE8.ᜂ ᜂ;
					string text5;
					switch (num2)
					{
					case 0:
						goto IL_026B;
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
							if (text != ClipboardData.b("ᕥ୧ᡩիṭѯ", num))
							{
								num2 = 4;
								continue;
							}
							return;
						}
						break;
					case 2:
						goto IL_026B;
					case 3:
						return;
					case 4:
						ᜂ = this.ᜆ(A_0);
						num2 = 21;
						continue;
					case 5:
						goto IL_026B;
					case 6:
						ᜂ.ᜁ(10f);
						num2 = 18;
						continue;
					case 7:
						goto IL_026B;
					case 8:
					{
						string text2;
						ᜂ.ᜀ(spr᱈.ᜀ(text2));
						num2 = 32;
						continue;
					}
					case 9:
					{
						string text3;
						int num3;
						if (spr᧓.\u17C9.TryGetValue(text3, out num3))
						{
							num2 = 28;
							continue;
						}
						goto IL_026B;
					}
					case 10:
						goto IL_026B;
					case 11:
						goto IL_0188;
					case 12:
						goto IL_026B;
					case 13:
						goto IL_026B;
					case 14:
						goto IL_026B;
					case 15:
						num2 = 23;
						continue;
					case 16:
						if (ᜂ.ᜁ() < 0f)
						{
							num2 = 6;
							continue;
						}
						goto IL_03EB;
					case 17:
					{
						int num3;
						switch (num3)
						{
						case 0:
						case 1:
							ᜂ.ᜄ(true);
							num2 = 2;
							continue;
						case 2:
						case 3:
						case 4:
						case 5:
						case 6:
							ᜂ.ᜂ(true);
							num2 = 12;
							continue;
						case 7:
							ᜂ.ᜀ(true);
							num2 = 5;
							continue;
						case 8:
						case 9:
							ᜂ.ᜃ(true);
							num2 = 19;
							continue;
						case 10:
							num2 = 16;
							continue;
						case 11:
						{
							spr\u1DE8.ᜂ ᜂ2 = ᜂ;
							ᜂ2.ᜁ(ᜂ2.ᜁ() + 2f);
							num2 = 25;
							continue;
						}
						case 12:
						case 13:
						case 14:
						case 15:
							ᜂ.ᜀ(ClipboardData.b("╥ݧὩṫݭᕯq味㡵ᵷ൹", num));
							ᜂ.ᜁ(10f);
							num2 = 31;
							continue;
						case 16:
						{
							string text2 = this.ᜀ(A_0, ClipboardData.b("եݧ٩\u036bᱭ", num));
							string text4 = this.ᜀ(A_0, ClipboardData.b("e१३५", num));
							num2 = 26;
							continue;
						}
						case 17:
							this.ᜀ(true, A_0, ᜂ);
							num2 = 22;
							continue;
						case 18:
							this.ᜀ(false, A_0, ᜂ);
							num2 = 0;
							continue;
						case 19:
							ᜂ.ᜀ(Color.Blue);
							ᜂ.ᜀ(true);
							num2 = 20;
							continue;
						case 20:
							ᜂ.ᜀ(SubSuperScript.SuperScript);
							num2 = 13;
							continue;
						case 21:
							ᜂ.ᜀ(SubSuperScript.SubScript);
							num2 = 14;
							continue;
						default:
							num2 = 29;
							continue;
						}
						break;
					}
					case 18:
						goto IL_03EB;
					case 19:
						goto IL_026B;
					case 20:
						goto IL_026B;
					case 21:
					{
						string text3;
						if ((text3 = text) != null)
						{
							num2 = 15;
							continue;
						}
						goto IL_026B;
					}
					case 22:
						goto IL_026B;
					case 23:
						if (spr᧓.\u17C9 == null)
						{
							num2 = 30;
							continue;
						}
						goto IL_0188;
					case 24:
					{
						string text4;
						if (text4.Length > 0)
						{
							num2 = 27;
							continue;
						}
						goto IL_01BA;
					}
					case 25:
						goto IL_026B;
					case 26:
					{
						string text2;
						if (text2.Length > 0)
						{
							num2 = 8;
							continue;
						}
						goto IL_06DA;
					}
					case 27:
					{
						string text4;
						ᜂ.ᜀ(text4);
						num2 = 36;
						continue;
					}
					case 28:
						if (true)
						{
						}
						num2 = 17;
						continue;
					case 29:
						num2 = 34;
						continue;
					case 30:
						spr᧓.\u17C9 = new Dictionary<string, int>(22)
						{
							{
								ClipboardData.b("ѥ", num),
								0
							},
							{
								ClipboardData.b("ᕥᱧᡩ\u036bmᝯ", num),
								1
							},
							{
								ClipboardData.b("ཥ", num),
								2
							},
							{
								ClipboardData.b("\u0365է", num),
								3
							},
							{
								ClipboardData.b("եŧṩ५", num),
								4
							},
							{
								ClipboardData.b("ɥ\u0e67ѩ", num),
								5
							},
							{
								ClipboardData.b("ၥ१ᡩ", num),
								6
							},
							{
								ClipboardData.b("፥", num),
								7
							},
							{
								ClipboardData.b("ᕥ", num),
								8
							},
							{
								ClipboardData.b("ᕥᱧᡩիխᕯ", num),
								9
							},
							{
								ClipboardData.b("ᕥէ୩kɭ", num),
								10
							},
							{
								ClipboardData.b("ѥŧ൩", num),
								11
							},
							{
								ClipboardData.b("եݧ\u0e69५", num),
								12
							},
							{
								ClipboardData.b("ብᱧ", num),
								13
							},
							{
								ClipboardData.b("ᙥ\u1a67ཀྵ", num),
								14
							},
							{
								ClipboardData.b("ᕥ१ݩᱫ", num),
								15
							},
							{
								ClipboardData.b("eݧѩᡫ", num),
								16
							},
							{
								ClipboardData.b("፥ѧ", num),
								17
							},
							{
								ClipboardData.b("॥ѧ", num),
								18
							},
							{
								ClipboardData.b("ݥ", num),
								19
							},
							{
								ClipboardData.b("ᕥᵧ\u1a69", num),
								20
							},
							{
								ClipboardData.b("ᕥᵧࡩ", num),
								21
							}
						};
						num2 = 11;
						continue;
					case 31:
						goto IL_026B;
					case 32:
						goto IL_06DA;
					case 33:
						this.ᜀ(text5, ᜂ);
						num2 = 7;
						continue;
					case 34:
						goto IL_026B;
					case 35:
						if (text5.Length > 0)
						{
							num2 = 33;
							continue;
						}
						goto IL_026B;
					case 36:
						goto IL_01BA;
					}
					break;
					IL_0188:
					num2 = 9;
					continue;
					IL_01BA:
					text5 = this.ᜀ(A_0, ClipboardData.b("ᕥŧ\u1069५", num));
					num2 = 35;
					continue;
					IL_026B:
					this.ᜀ(A_0.ChildNodes);
					this.ᜀ(true);
					num2 = 3;
					continue;
					IL_03EB:
					spr\u1DE8.ᜂ ᜂ3 = ᜂ;
					ᜂ3.ᜁ(ᜂ3.ᜁ() - 2f);
					num2 = 10;
					continue;
					IL_06DA:
					num2 = 24;
				}
			}
			return;
		}
	}

	// Token: 0x06003537 RID: 13623 RVA: 0x003157FC File Offset: 0x003147FC
	private void ᜀ(string A_0, spr\u1DE8.ᜂ A_1)
	{
		int num = 13;
		switch (0)
		{
		default:
			for (;;)
			{
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				int num2 = 4;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						if (flag)
						{
							num2 = 6;
							continue;
						}
						num2 = 16;
						continue;
					case 1:
						if (A_0.StartsWith(ClipboardData.b("干", num)))
						{
							num2 = 19;
							continue;
						}
						goto IL_023E;
					case 2:
						goto IL_023E;
					case 3:
						flag3 = false;
						num2 = 23;
						continue;
					case 4:
						if (A_0.StartsWith(ClipboardData.b("塲", num)))
						{
							num2 = 13;
							continue;
						}
						num2 = 1;
						continue;
					case 5:
					{
						if (num3 >= A_0.Length)
						{
							num2 = 11;
							continue;
						}
						char c = A_0[num3];
						num2 = 10;
						continue;
					}
					case 6:
					{
						int num4 = 3 + num4;
						num2 = 7;
						continue;
					}
					case 7:
						goto IL_02D0;
					case 8:
						goto IL_0257;
					case 9:
						goto IL_00EC;
					case 10:
					{
						char c;
						if (char.IsDigit(c))
						{
							num2 = 3;
							continue;
						}
						flag3 = true;
						num2 = 24;
						continue;
					}
					case 11:
						goto IL_01E7;
					case 12:
						return;
					case 13:
						flag = true;
						A_0 = A_0.Substring(1, A_0.Length - 1);
						num2 = 2;
						continue;
					case 14:
					{
						int num5;
						switch (num5)
						{
						case 2:
							goto IL_01C5;
						case 3:
							goto IL_0281;
						case 4:
							goto IL_0192;
						case 5:
							goto IL_01DB;
						case 6:
							goto IL_0397;
						default:
							num2 = 12;
							continue;
						}
						break;
					}
					case 15:
					{
						int num4 = 3 - num4;
						num2 = 20;
						continue;
					}
					case 16:
						if (flag2)
						{
							num2 = 15;
							continue;
						}
						goto IL_02D0;
					case 17:
						goto IL_0205;
					case 18:
					{
						int num4;
						if (num4 >= 7)
						{
							num2 = 9;
							continue;
						}
						int num5 = num4;
						num2 = 14;
						continue;
					}
					case 19:
						flag2 = true;
						A_0 = A_0.Substring(1, A_0.Length - 1);
						num2 = 27;
						continue;
					case 20:
						goto IL_02D0;
					case 21:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02F5;
						default:
							goto IL_0180;
						}
						break;
					case 22:
					{
						if (flag3)
						{
							num2 = 17;
							continue;
						}
						int num4 = Convert.ToInt32(A_0);
						num2 = 0;
						continue;
					}
					case 23:
						goto IL_02F5;
					case 24:
						goto IL_01E7;
					case 25:
						goto IL_0257;
					case 26:
					{
						int num4;
						if (num4 <= 1)
						{
							num2 = 21;
							continue;
						}
						num2 = 18;
						continue;
					}
					case 27:
						goto IL_023E;
					}
					break;
					IL_01E7:
					num2 = 22;
					continue;
					IL_023E:
					if (true)
					{
					}
					num3 = 0;
					num2 = 25;
					continue;
					IL_0257:
					num2 = 5;
					continue;
					IL_02D0:
					num2 = 26;
					continue;
					IL_02F5:
					num3++;
					num2 = 8;
				}
			}
			IL_00EC:
			A_1.ᜁ(36f);
			return;
			IL_0180:
			if (false)
			{
			}
			A_1.ᜁ(7.5f);
			return;
			IL_0192:
			A_1.ᜁ(13.5f);
			return;
			IL_01C5:
			A_1.ᜁ(10f);
			return;
			IL_01DB:
			A_1.ᜁ(18f);
			return;
			IL_0205:
			A_1.ᜁ(12f);
			return;
			IL_0281:
			A_1.ᜁ(12f);
			return;
			IL_0397:
			A_1.ᜁ(24f);
			return;
		}
	}

	// Token: 0x06003538 RID: 13624 RVA: 0x00315BAC File Offset: 0x00314BAC
	private void ᜀ(bool A_0, XmlNode A_1, spr\u1DE8.ᜂ A_2)
	{
		int num = 1;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				A_2.\u1713 = true;
				num2 = 10;
				continue;
			case 1:
				goto IL_016C;
			case 2:
				return;
			case 4:
				num2 = 6;
				continue;
			case 5:
				IL_0177:
				if (A_1.ParentNode != null)
				{
					num2 = 4;
					continue;
				}
				return;
			case 6:
				if (A_1.ParentNode.Name != null)
				{
					num2 = 8;
					continue;
				}
				return;
			case 7:
				goto IL_00D6;
			case 8:
				num2 = 11;
				continue;
			case 9:
				if (A_1.ParentNode.Name.ToLower() == ClipboardData.b("զ٨ཪᑬ", num))
				{
					num2 = 7;
					continue;
				}
				return;
			case 10:
				goto IL_016C;
			case 11:
				if (!(A_1.ParentNode.Name.ToLower() == ClipboardData.b("སᵨ٪Ŭ", num)))
				{
					num2 = 12;
					continue;
				}
				goto IL_00D6;
			case 12:
				num2 = 9;
				continue;
			}
			if (A_0)
			{
				num2 = 0;
				continue;
			}
			A_2.\u1712 = true;
			num2 = 1;
			continue;
			IL_00D6:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0177;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				this.\u1717 = -1;
				num2 = 2;
				continue;
			}
			IL_016C:
			num2 = 5;
		}
	}

	// Token: 0x06003539 RID: 13625 RVA: 0x00315D48 File Offset: 0x00314D48
	private void ᜈ(XmlNode A_0)
	{
		int num = 13;
		int num2 = 7;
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
					this.\u1717--;
					this.ᜊ().Pop();
					num2 = 3;
					continue;
				case 1:
					this.ᜈ();
					num2 = 4;
					continue;
				case 2:
					num2 = 9;
					continue;
				case 3:
					return;
				case 4:
					goto IL_0124;
				case 5:
					if (!this.ᜌ().\u1712)
					{
						if (true)
						{
						}
						num2 = 2;
						continue;
					}
					goto IL_0085;
				case 6:
					num2 = 5;
					continue;
				case 8:
					if (this.ᜃ(A_0))
					{
						num2 = 6;
						continue;
					}
					return;
				case 9:
					if (this.ᜌ().\u1713)
					{
						num2 = 11;
						continue;
					}
					return;
				case 10:
					if (A_0.LocalName.ToLower() == ClipboardData.b("ὲᱴ", num))
					{
						num2 = 0;
						continue;
					}
					return;
				case 11:
					goto IL_0085;
				}
				if (!this.ᜏ(A_0))
				{
					num2 = 1;
					continue;
				}
				goto IL_0124;
				IL_0085:
				num2 = 10;
				continue;
				IL_0124:
				this.ᜇ(A_0);
				this.ᜀ(A_0.ChildNodes);
				this.ᜃ();
				break;
			}
			num2 = 8;
		}
	}

	// Token: 0x0600353A RID: 13626 RVA: 0x00315EE0 File Offset: 0x00314EE0
	private void ᜃ()
	{
		spr\u1DE8.ᜂ ᜂ;
		for (;;)
		{
			ᜂ = this.ᜌ();
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					if (this.\u1712 == null)
					{
						goto IL_0037;
					}
					num = 4;
					continue;
				case 2:
					if (ᜂ.\u1714 != BuiltinStyle.Normal)
					{
						num = 5;
						continue;
					}
					goto IL_0080;
				case 3:
					if (true)
					{
					}
					num = 2;
					continue;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0037;
					default:
						if (false)
						{
						}
						if (this.ᜨ == null)
						{
							num = 3;
							continue;
						}
						goto IL_00CA;
					}
					break;
				case 5:
					goto IL_007D;
				}
				break;
				IL_0037:
				num = 0;
			}
		}
		return;
		IL_007D:
		this.\u1712.ApplyStyle(ᜂ.\u1714);
		return;
		IL_0080:
		this.\u1712.ApplyStyle(BuiltinStyle.NormalWeb);
		return;
		IL_00CA:
		this.\u1712.ᜀ(this.ᜨ);
	}

	// Token: 0x0600353B RID: 13627 RVA: 0x00315FC8 File Offset: 0x00314FC8
	private void ᜇ(XmlNode A_0)
	{
		int num = 3;
		int num2 = 37;
		for (;;)
		{
			ParagraphFormat format;
			spr\u1DE8.ᜂ ᜂ;
			switch (num2)
			{
			case 0:
				format.AfterSpacing = ᜂ.ᜏ();
				num2 = 1;
				continue;
			case 1:
				goto IL_07DA;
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
					if (ᜂ.ᜇ() == 0f)
					{
						goto IL_0295;
					}
					break;
				}
				num2 = 7;
				continue;
			case 3:
				this.\u1712.Format.HorizontalAlignment = ᜂ.ᜌ();
				num2 = 39;
				continue;
			case 4:
				if (ᜂ.ᜎ() > 0f)
				{
					num2 = 44;
					continue;
				}
				goto IL_075B;
			case 5:
				if (ᜂ.ᜑ() >= 0f)
				{
					num2 = 18;
					continue;
				}
				goto IL_022C;
			case 6:
				format.LineSpacingRule = LineSpacingRule.AtLeast;
				format.LineSpacing = ᜂ.ᜉ();
				num2 = 63;
				continue;
			case 7:
				format.FirstLineIndent = ᜂ.ᜇ();
				num2 = 50;
				continue;
			case 8:
				goto IL_022C;
			case 9:
				goto IL_0185;
			case 10:
				if (ᜂ.ᜀ(10))
				{
					num2 = 60;
					continue;
				}
				goto IL_03E5;
			case 11:
				this.\u1712.ᜀ(this.ᜨ);
				num2 = 34;
				continue;
			case 12:
				format.IsSpacingAfterAuto = true;
				format.IsSpacingBeforeAuto = true;
				num2 = 54;
				continue;
			case 13:
				format.LeftIndent = this.ᜋ().Format.LeftIndent + (float)this.ᜫ * 36f;
				num2 = 14;
				continue;
			case 14:
				return;
			case 15:
				if (true)
				{
				}
				num2 = 47;
				continue;
			case 16:
				if (this.ᜟ)
				{
					num2 = 64;
					continue;
				}
				goto IL_081E;
			case 17:
				if (ᜂ.ᜐ() > 0f)
				{
					num2 = 61;
					continue;
				}
				goto IL_05B6;
			case 18:
				format.BeforeSpacing = ᜂ.ᜑ();
				num2 = 8;
				continue;
			case 19:
				if (A_0.NextSibling != null)
				{
					num2 = 35;
					continue;
				}
				goto IL_07C3;
			case 20:
				goto IL_081E;
			case 21:
				if (A_0.PreviousSibling != null)
				{
					num2 = 32;
					continue;
				}
				goto IL_06C7;
			case 22:
				this.\u1712.ApplyStyle(ᜂ.\u1714);
				num2 = 46;
				continue;
			case 23:
				if (ᜂ.ᜏ() >= 0f)
				{
					num2 = 0;
					continue;
				}
				goto IL_07DA;
			case 24:
				goto IL_03E5;
			case 25:
				if (A_0.LocalName.ToLower() == ClipboardData.b("ըɪ", num))
				{
					num2 = 42;
					continue;
				}
				goto IL_0735;
			case 26:
				this.\u1712.Format.LeftIndent = 36f;
				this.\u1712.Format.LeftIndentBi = 36f;
				num2 = 36;
				continue;
			case 27:
				num2 = 19;
				continue;
			case 28:
				if (this.ᜪ)
				{
					num2 = 13;
					continue;
				}
				return;
			case 29:
				if (A_0.NextSibling.LocalName.ToLower() != ClipboardData.b("ըɪ", num))
				{
					num2 = 59;
					continue;
				}
				goto IL_02E8;
			case 30:
				if (ᜂ.ᜀ())
				{
					num2 = 12;
					continue;
				}
				goto IL_035A;
			case 31:
				if (A_0.PreviousSibling.LocalName.ToLower() != ClipboardData.b("ըɪ", num))
				{
					num2 = 62;
					continue;
				}
				goto IL_0735;
			case 32:
				num2 = 31;
				continue;
			case 33:
				num2 = 52;
				continue;
			case 34:
				goto IL_0185;
			case 35:
				num2 = 29;
				continue;
			case 36:
				goto IL_02C0;
			case 38:
				if (!this.\u1712.IsInCell)
				{
					num2 = 53;
					continue;
				}
				goto IL_06DB;
			case 39:
				goto IL_0587;
			case 40:
				if (this.ᜠ)
				{
					num2 = 66;
					continue;
				}
				goto IL_0644;
			case 41:
				num2 = 38;
				continue;
			case 42:
				num2 = 21;
				continue;
			case 43:
				goto IL_05B6;
			case 44:
				format.LeftIndent = ᜂ.ᜎ();
				num2 = 56;
				continue;
			case 45:
				if (A_0.LocalName.ToLower() == ClipboardData.b("൨ཪ", num))
				{
					num2 = 26;
					continue;
				}
				goto IL_02C0;
			case 46:
				goto IL_0185;
			case 47:
				if (ᜂ.ᜀ(10))
				{
					num2 = 3;
					continue;
				}
				goto IL_0587;
			case 48:
				if (ᜂ.\u1714 != BuiltinStyle.Normal)
				{
					num2 = 22;
					continue;
				}
				num2 = 67;
				continue;
			case 49:
				if (this.\u1712.IsInCell)
				{
					num2 = 15;
					continue;
				}
				goto IL_0587;
			case 50:
				goto IL_0295;
			case 51:
				goto IL_0735;
			case 52:
				if (this.ᜥ)
				{
					num2 = 41;
					continue;
				}
				goto IL_0722;
			case 53:
				goto IL_0722;
			case 54:
				goto IL_035A;
			case 55:
				goto IL_02E8;
			case 56:
				goto IL_075B;
			case 57:
				if (A_0.LocalName.ToLower() == ClipboardData.b("ըɪ", num))
				{
					num2 = 27;
					continue;
				}
				goto IL_02E8;
			case 58:
				goto IL_06DB;
			case 59:
				goto IL_07C3;
			case 60:
				format.HorizontalAlignment = ᜂ.ᜌ();
				num2 = 24;
				continue;
			case 61:
				format.RightIndent = ᜂ.ᜐ();
				num2 = 43;
				continue;
			case 62:
				goto IL_06C7;
			case 63:
				goto IL_069C;
			case 64:
				format.PageBreakBefore = true;
				this.ᜟ = false;
				num2 = 20;
				continue;
			case 65:
				goto IL_0644;
			case 66:
				format.PageBreakAfter = true;
				this.ᜠ = false;
				num2 = 65;
				continue;
			case 67:
				if (this.ᜨ != null)
				{
					num2 = 11;
					continue;
				}
				this.\u1712.ApplyStyle(BuiltinStyle.NormalWeb);
				num2 = 9;
				continue;
			case 68:
				if (ᜂ.ᜀ(8))
				{
					num2 = 6;
					continue;
				}
				goto IL_069C;
			}
			if (this.\u1712 != null)
			{
				num2 = 33;
				continue;
			}
			break;
			IL_0185:
			num2 = 45;
			continue;
			IL_022C:
			num2 = 16;
			continue;
			IL_0295:
			num2 = 17;
			continue;
			IL_02C0:
			num2 = 10;
			continue;
			IL_02E8:
			num2 = 25;
			continue;
			IL_035A:
			num2 = 68;
			continue;
			IL_03E5:
			num2 = 49;
			continue;
			IL_0587:
			this.ᜀ(format, ᜂ, A_0);
			num2 = 30;
			continue;
			IL_05B6:
			num2 = 23;
			continue;
			IL_0644:
			ᜂ.ᜍ();
			format.BackColor = ᜂ.ᜍ();
			this.ᜄ(A_0);
			num2 = 57;
			continue;
			IL_069C:
			num2 = 4;
			continue;
			IL_06C7:
			format.IsSpacingBeforeAuto = true;
			num2 = 51;
			continue;
			IL_06DB:
			format = this.\u1712.Format;
			ᜂ = this.ᜌ();
			this.ᜃ();
			this.ᜀ(format, ᜂ);
			num2 = 48;
			continue;
			IL_0722:
			this.ᜂ();
			num2 = 58;
			continue;
			IL_0735:
			num2 = 28;
			continue;
			IL_075B:
			num2 = 2;
			continue;
			IL_07C3:
			format.IsSpacingAfterAuto = true;
			num2 = 55;
			continue;
			IL_07DA:
			num2 = 5;
			continue;
			IL_081E:
			num2 = 40;
		}
	}

	// Token: 0x0600353C RID: 13628 RVA: 0x0031681C File Offset: 0x0031581C
	private void ᜀ(ParagraphFormat A_0, spr\u1DE8.ᜂ A_1, XmlNode A_2)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			int num2 = 11;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					try
					{
						num2 = 11;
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
									goto IL_0422;
								default:
									if (false)
									{
									}
									num2 = 14;
									continue;
								}
								break;
							case 2:
								goto IL_0479;
							case 3:
								goto IL_035B;
							case 4:
								goto IL_035B;
							case 5:
							{
								string value;
								if (!(value == ClipboardData.b("⑬", num)))
								{
									num2 = 0;
									continue;
								}
								this.ᜂ(ListPatternType.UpRoman, A_2);
								num2 = 4;
								continue;
							}
							case 6:
								goto IL_035B;
							case 8:
							{
								string value;
								if (!(value == ClipboardData.b("ⱬ", num)))
								{
									num2 = 1;
									continue;
								}
								this.ᜂ(ListPatternType.UpLetter, A_2);
								num2 = 6;
								continue;
							}
							case 9:
								goto IL_0422;
							case 10:
								goto IL_054C;
							case 12:
								num2 = 10;
								continue;
							case 13:
							{
								IEnumerator enumerator;
								if (!enumerator.MoveNext())
								{
									num2 = 12;
									continue;
								}
								XmlAttribute xmlAttribute = (XmlAttribute)enumerator.Current;
								num2 = 17;
								continue;
							}
							case 14:
							{
								string value;
								if (!(value == ClipboardData.b("Ѭ", num)))
								{
									num2 = 22;
									continue;
								}
								this.ᜂ(ListPatternType.LowRoman, A_2);
								num2 = 3;
								continue;
							}
							case 15:
								num2 = 8;
								continue;
							case 16:
							{
								string value;
								if (!(value == ClipboardData.b("౬", num)))
								{
									num2 = 15;
									continue;
								}
								this.ᜂ(ListPatternType.LowLetter, A_2);
								num2 = 19;
								continue;
							}
							case 17:
							{
								XmlAttribute xmlAttribute;
								if (xmlAttribute.Name.ToLower() == ClipboardData.b("ᥬ᙮Űᙲ", num))
								{
									num2 = 18;
									continue;
								}
								break;
							}
							case 18:
								num2 = 21;
								continue;
							case 19:
								goto IL_035B;
							case 20:
								goto IL_035B;
							case 21:
							{
								string value;
								XmlAttribute xmlAttribute;
								if ((value = xmlAttribute.Value) != null)
								{
									num2 = 9;
									continue;
								}
								goto IL_0479;
							}
							case 22:
								num2 = 5;
								continue;
							}
							goto IL_0326;
							IL_035B:
							bool flag = true;
							num2 = 7;
							continue;
							IL_0422:
							num2 = 16;
							continue;
							IL_0479:
							this.ᜂ(ListPatternType.Arabic, A_2);
							num2 = 20;
							continue;
							IL_0502:
							num2 = 13;
							continue;
							IL_0326:
							goto IL_0502;
						}
						IL_054C:
						goto IL_01F7;
					}
					finally
					{
						for (;;)
						{
							IEnumerator enumerator;
							IDisposable disposable = enumerator as IDisposable;
							num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_0596;
								case 1:
									if (disposable != null)
									{
										num2 = 2;
										continue;
									}
									goto IL_0598;
								case 2:
									disposable.Dispose();
									num2 = 0;
									continue;
								}
								break;
							}
						}
						IL_0596:
						IL_0598:;
					}
					goto IL_0599;
					IL_01F7:
					num2 = 21;
					continue;
				case 1:
					num2 = 7;
					continue;
				case 2:
					goto IL_01F2;
				case 3:
					goto IL_0599;
				case 4:
					if (A_2.Name.ToUpper() == ClipboardData.b("Ⅼ❮", num))
					{
						num2 = 9;
						continue;
					}
					return;
				case 5:
					if (A_2.Name.ToUpper() != ClipboardData.b("Ⅼ❮", num))
					{
						num2 = 12;
						continue;
					}
					goto IL_00E2;
				case 6:
					num2 = 20;
					continue;
				case 7:
					if (A_2.ParentNode.Name.ToLower() == ClipboardData.b("ɬ\u036e", num))
					{
						num2 = 14;
						continue;
					}
					goto IL_00E2;
				case 8:
					goto IL_0215;
				case 9:
					A_0.LeftIndent = 35f;
					num2 = 2;
					continue;
				case 10:
					if (A_2.LocalName.ToLower() == ClipboardData.b("Ŭٮ", num))
					{
						if (true)
						{
						}
						num2 = 15;
						continue;
					}
					goto IL_023B;
				case 12:
					num2 = 19;
					continue;
				case 13:
					if (A_2.ParentNode.Name.ToLower() == ClipboardData.b("ᡬ\u036e", num))
					{
						num2 = 6;
						continue;
					}
					goto IL_023B;
				case 14:
				{
					bool flag = false;
					IEnumerator enumerator = A_2.ParentNode.Attributes.GetEnumerator();
					num2 = 0;
					continue;
				}
				case 15:
					num2 = 18;
					continue;
				case 16:
					num2 = 10;
					continue;
				case 17:
					goto IL_02B3;
				case 18:
					if (A_2.LocalName.ToLower() != ClipboardData.b("Ŭݮ", num))
					{
						num2 = 17;
						continue;
					}
					goto IL_023B;
				case 19:
					if (A_2.Name.ToLower() == ClipboardData.b("Ŭٮ", num))
					{
						num2 = 1;
						continue;
					}
					goto IL_00E2;
				case 20:
					if (A_1.\u1713)
					{
						num2 = 16;
						continue;
					}
					goto IL_023B;
				case 21:
				{
					bool flag;
					if (!flag)
					{
						num2 = 8;
						continue;
					}
					return;
				}
				}
				if (A_1.\u1712)
				{
					num2 = 3;
					continue;
				}
				IL_00E2:
				num2 = 13;
				continue;
				IL_023B:
				num2 = 4;
				continue;
				IL_0599:
				num2 = 5;
			}
			IL_01F2:
			return;
			IL_0215:
			this.ᜂ(ListPatternType.Arabic, A_2);
			return;
			IL_02B3:
			this.ᜂ(ListPatternType.Bullet, A_2);
			return;
		}
		}
	}

	// Token: 0x0600353D RID: 13629 RVA: 0x00316E34 File Offset: 0x00315E34
	private void ᜀ(ParagraphFormat A_0, spr\u1DE8.ᜂ A_1)
	{
		int num = 8;
		for (;;)
		{
			switch (num)
			{
			case 0:
				A_0.Borders.Left.BorderType = A_1.\u1715.ᜉ;
				A_0.Borders.Left.LineWidth = A_1.\u1715.ᜍ;
				A_0.Borders.Left.Color = A_1.\u1715.ᜅ;
				num = 13;
				continue;
			case 1:
				if (true)
				{
				}
				A_0.Borders.Bottom.LineWidth = A_1.\u1715.ᜌ;
				num = 12;
				continue;
			case 2:
				goto IL_038E;
			case 3:
				A_0.Borders.Left.LineWidth = A_1.\u1715.ᜍ;
				num = 11;
				continue;
			case 4:
				if (A_1.\u1715.ᜊ != BorderStyle.None)
				{
					num = 33;
					continue;
				}
				goto IL_0241;
			case 5:
				goto IL_048A;
			case 6:
				goto IL_045A;
			case 7:
				goto IL_048A;
			case 9:
				A_0.Borders.Bottom.BorderType = A_1.\u1715.ᜈ;
				A_0.Borders.Top.BorderType = A_1.\u1715.ᜇ;
				A_0.Borders.Left.BorderType = A_1.\u1715.ᜉ;
				A_0.Borders.Right.BorderType = A_1.\u1715.ᜊ;
				num = 24;
				continue;
			case 10:
				A_0.Borders.Bottom.LineWidth = A_1.\u1715.ᜌ;
				A_0.Borders.Top.LineWidth = A_1.\u1715.ᜋ;
				A_0.Borders.Left.LineWidth = A_1.\u1715.ᜍ;
				A_0.Borders.Right.LineWidth = A_1.\u1715.ᜎ;
				num = 7;
				continue;
			case 11:
				goto IL_0271;
			case 12:
				return;
			case 13:
				goto IL_00E6;
			case 14:
				A_0.Borders.Bottom.Color = A_1.\u1715.ᜄ;
				A_0.Borders.Top.Color = A_1.\u1715.ᜃ;
				A_0.Borders.Left.Color = A_1.\u1715.ᜅ;
				A_0.Borders.Right.Color = A_1.\u1715.ᜆ;
				num = 25;
				continue;
			case 15:
				if (A_1.\u1715.ᜎ > 0f)
				{
					num = 26;
					continue;
				}
				goto IL_018D;
			case 16:
				if (A_1.\u1715.ᜉ != BorderStyle.None)
				{
					num = 0;
					continue;
				}
				goto IL_00E6;
			case 17:
				if (A_1.\u1715.ᜌ > 0f)
				{
					num = 1;
					continue;
				}
				return;
			case 18:
				goto IL_053E;
			case 19:
				if (A_1.\u1715.ᜈ != BorderStyle.None)
				{
					num = 23;
					continue;
				}
				goto IL_038E;
			case 20:
				goto IL_0241;
			case 21:
				goto IL_02A9;
			case 22:
				goto IL_018D;
			case 23:
				A_0.Borders.Bottom.BorderType = A_1.\u1715.ᜈ;
				A_0.Borders.Bottom.LineWidth = A_1.\u1715.ᜌ;
				A_0.Borders.Bottom.Color = A_1.\u1715.ᜄ;
				num = 2;
				continue;
			case 24:
				if (A_1.\u1715.ᜀ != Color.Empty)
				{
					num = 14;
					continue;
				}
				A_0.Borders.Bottom.Color = (A_0.Borders.Top.Color = (A_0.Borders.Left.Color = (A_0.Borders.Right.Color = Color.Silver)));
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 6;
					continue;
				}
				break;
			case 25:
				goto IL_045A;
			case 26:
				A_0.Borders.Right.LineWidth = A_1.\u1715.ᜎ;
				num = 22;
				continue;
			case 27:
				A_0.Borders.Top.LineWidth = A_1.\u1715.ᜋ;
				num = 18;
				continue;
			case 28:
				if (A_1.\u1715.ᜇ != BorderStyle.None)
				{
					num = 32;
					continue;
				}
				goto IL_02A9;
			case 29:
				if (A_1.\u1715.ᜍ > 0f)
				{
					num = 3;
					continue;
				}
				goto IL_0271;
			case 30:
				if (A_1.\u1715.ᜋ > 0f)
				{
					num = 27;
					continue;
				}
				goto IL_053E;
			case 31:
				if (A_1.\u1715.ᜁ != -1f)
				{
					num = 10;
					continue;
				}
				A_0.Borders.Bottom.LineWidth = 1f;
				A_0.Borders.Top.LineWidth = 1f;
				A_0.Borders.Left.LineWidth = 1f;
				A_0.Borders.Right.LineWidth = 1f;
				num = 5;
				continue;
			case 32:
				A_0.Borders.Top.BorderType = A_1.\u1715.ᜇ;
				A_0.Borders.Top.LineWidth = A_1.\u1715.ᜋ;
				A_0.Borders.Top.Color = A_1.\u1715.ᜃ;
				num = 21;
				continue;
			case 33:
				A_0.Borders.Right.BorderType = A_1.\u1715.ᜊ;
				A_0.Borders.Right.LineWidth = A_1.\u1715.ᜎ;
				A_0.Borders.Right.Color = A_1.\u1715.ᜆ;
				num = 20;
				continue;
			}
			IL_009B:
			if (A_1.\u1715.ᜂ != BorderStyle.None)
			{
				num = 9;
				continue;
			}
			goto IL_048A;
			goto IL_009B;
			IL_00E6:
			num = 4;
			continue;
			IL_018D:
			num = 29;
			continue;
			IL_0241:
			num = 30;
			continue;
			IL_0271:
			num = 17;
			continue;
			IL_02A9:
			num = 16;
			continue;
			IL_038E:
			num = 28;
			continue;
			IL_045A:
			num = 31;
			continue;
			IL_048A:
			num = 19;
			continue;
			IL_053E:
			num = 15;
		}
	}

	// Token: 0x0600353E RID: 13630 RVA: 0x0031754C File Offset: 0x0031654C
	private void ᜂ()
	{
		switch (0)
		{
		default:
		{
			int num = 15;
			for (;;)
			{
				ParagraphFormat format;
				switch (num)
				{
				case 0:
					if (this.ᜤ.\u1715.ᜇ != BorderStyle.None)
					{
						num = 8;
						continue;
					}
					return;
				case 1:
					goto IL_0255;
				case 2:
					format.Borders.Bottom.BorderType = this.ᜤ.\u1715.ᜈ;
					format.Borders.Bottom.LineWidth = this.ᜤ.\u1715.ᜌ;
					format.Borders.Bottom.Color = this.ᜤ.\u1715.ᜄ;
					num = 5;
					continue;
				case 3:
					if (this.ᜤ.\u1715.ᜂ != BorderStyle.None)
					{
						num = 4;
						continue;
					}
					goto IL_0081;
				case 4:
					format.Borders.Bottom.BorderType = this.ᜤ.\u1715.ᜈ;
					format.Borders.Top.BorderType = this.ᜤ.\u1715.ᜇ;
					format.Borders.Left.BorderType = this.ᜤ.\u1715.ᜉ;
					format.Borders.Right.BorderType = this.ᜤ.\u1715.ᜊ;
					num = 10;
					continue;
				case 5:
					goto IL_0219;
				case 6:
					return;
				case 7:
					goto IL_03A8;
				case 8:
					format.Borders.Top.BorderType = this.ᜤ.\u1715.ᜇ;
					format.Borders.Top.LineWidth = this.ᜤ.\u1715.ᜋ;
					format.Borders.Top.Color = this.ᜤ.\u1715.ᜃ;
					num = 6;
					continue;
				case 9:
					goto IL_03A8;
				case 10:
					if (this.ᜤ.\u1715.ᜀ != Color.Empty)
					{
						num = 17;
						continue;
					}
					format.Borders.Bottom.Color = (format.Borders.Top.Color = (format.Borders.Left.Color = (format.Borders.Right.Color = Color.Silver)));
					num = 7;
					continue;
				case 11:
					format.Borders.Bottom.LineWidth = this.ᜤ.\u1715.ᜌ;
					format.Borders.Top.LineWidth = this.ᜤ.\u1715.ᜋ;
					format.Borders.Left.LineWidth = this.ᜤ.\u1715.ᜍ;
					format.Borders.Right.LineWidth = this.ᜤ.\u1715.ᜎ;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0255;
					default:
						if (false)
						{
						}
						num = 16;
						continue;
					}
					break;
				case 12:
					if (this.ᜤ.\u1715.ᜈ != BorderStyle.None)
					{
						num = 2;
						continue;
					}
					goto IL_0219;
				case 13:
					if (this.ᜤ.\u1715.ᜁ != -1f)
					{
						if (true)
						{
						}
						num = 11;
						continue;
					}
					format.Borders.Bottom.LineWidth = 1f;
					format.Borders.Top.LineWidth = 1f;
					format.Borders.Left.LineWidth = 1f;
					format.Borders.Right.LineWidth = 1f;
					num = 14;
					continue;
				case 14:
					goto IL_0081;
				case 16:
					goto IL_0081;
				case 17:
					format.Borders.Bottom.Color = this.ᜤ.\u1715.ᜄ;
					format.Borders.Top.Color = this.ᜤ.\u1715.ᜃ;
					format.Borders.Left.Color = this.ᜤ.\u1715.ᜅ;
					format.Borders.Right.Color = this.ᜤ.\u1715.ᜆ;
					num = 9;
					continue;
				}
				if (this.ᜤ != null)
				{
					num = 1;
					continue;
				}
				break;
				IL_0081:
				num = 12;
				continue;
				IL_0219:
				num = 0;
				continue;
				IL_0255:
				format = this.\u1712.Format;
				format.BackColor = this.ᜤ.ᜍ();
				format.LeftIndent = this.ᜤ.ᜎ();
				format.HorizontalAlignment = this.ᜤ.ᜌ();
				num = 3;
				continue;
				IL_03A8:
				num = 13;
			}
			return;
		}
		}
	}

	// Token: 0x0600353F RID: 13631 RVA: 0x00317A98 File Offset: 0x00316A98
	private void ᜁ(ITextRange A_0)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			for (;;)
			{
				spr\u1DE8.ᜂ ᜂ;
				switch (num2)
				{
				case 0:
					num2 = 8;
					continue;
				case 1:
					num2 = 35;
					continue;
				case 2:
					num2 = 50;
					continue;
				case 3:
					goto IL_0636;
				case 4:
					num2 = 23;
					continue;
				case 5:
					goto IL_01DD;
				case 6:
					if (this.ᜨ != null)
					{
						num2 = 19;
						continue;
					}
					goto IL_05D3;
				case 8:
					if (ᜂ.ᜂ())
					{
						num2 = 25;
						continue;
					}
					goto IL_0236;
				case 9:
					if (ᜂ.ᜀ(0))
					{
						num2 = 39;
						continue;
					}
					num2 = 36;
					continue;
				case 10:
					goto IL_0130;
				case 11:
					goto IL_05A7;
				case 12:
					goto IL_0375;
				case 13:
					num2 = 40;
					continue;
				case 14:
					goto IL_066C;
				case 15:
					if (ᜂ.ᜄ() != Color.Empty)
					{
						num2 = 38;
						continue;
					}
					goto IL_0281;
				case 16:
					A_0.CharacterFormat.Bold = ᜂ.ᜋ();
					num2 = 14;
					continue;
				case 17:
					goto IL_0582;
				case 18:
				{
					ParagraphStyle paragraphStyle;
					if (paragraphStyle != null)
					{
						num2 = 1;
						continue;
					}
					A_0.CharacterFormat.FontSize = 12f;
					num2 = 12;
					continue;
				}
				case 19:
					num2 = 56;
					continue;
				case 20:
					if (ᜂ.ᜀ(7))
					{
						num2 = 4;
						continue;
					}
					goto IL_0582;
				case 21:
					goto IL_05D3;
				case 22:
					A_0.CharacterFormat.UnderlineStyle = UnderlineStyle.Single;
					num2 = 10;
					continue;
				case 23:
					if (ᜂ.ᜍ() != Color.Empty)
					{
						num2 = 47;
						continue;
					}
					goto IL_0582;
				case 24:
					goto IL_0375;
				case 25:
					A_0.CharacterFormat.IsStrikeout = true;
					goto IL_0608;
				case 26:
				{
					char[] array = new char[] { '\'' };
					A_0.CharacterFormat.FontName = ᜂ.ᜅ().Trim(array);
					num2 = 27;
					continue;
				}
				case 27:
					goto IL_03E5;
				case 28:
					if (this.ᜋ().ParaStyle.CharacterFormat.HasKey(3))
					{
						num2 = 30;
						continue;
					}
					goto IL_0325;
				case 29:
					num2 = 15;
					continue;
				case 30:
					A_0.CharacterFormat.FontSize = this.ᜋ().ParaStyle.CharacterFormat.FontSize;
					num2 = 52;
					continue;
				case 31:
					A_0.CharacterFormat.SubSuperScript = ᜂ.ᜊ();
					num2 = 3;
					continue;
				case 32:
					if (ᜂ.ᜀ(2))
					{
						num2 = 16;
						continue;
					}
					goto IL_066C;
				case 33:
					if (!A_0.CharacterFormat.HasKey(3))
					{
						num2 = 46;
						continue;
					}
					goto IL_0375;
				case 34:
					if (ᜂ.ᜀ(3))
					{
						num2 = 13;
						continue;
					}
					goto IL_0130;
				case 35:
				{
					ParagraphStyle paragraphStyle;
					A_0.CharacterFormat.FontSize = ((paragraphStyle.CharacterFormat.FontSize != 12f) ? paragraphStyle.CharacterFormat.FontSize : 12f);
					num2 = 24;
					continue;
				}
				case 36:
					if (this.ᜋ().ParaStyle != null)
					{
						num2 = 48;
						continue;
					}
					goto IL_0325;
				case 37:
					goto IL_0281;
				case 38:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0608;
					default:
						if (false)
						{
						}
						A_0.CharacterFormat.TextColor = ᜂ.ᜄ();
						num2 = 37;
						continue;
					}
					break;
				case 39:
					A_0.CharacterFormat.FontSize = ᜂ.ᜁ();
					num2 = 42;
					continue;
				case 40:
					if (ᜂ.ᜃ())
					{
						num2 = 22;
						continue;
					}
					goto IL_0130;
				case 41:
					if (ᜂ.ᜀ(1))
					{
						num2 = 49;
						continue;
					}
					goto IL_03E5;
				case 42:
					goto IL_0375;
				case 43:
					goto IL_0236;
				case 44:
					goto IL_0643;
				case 45:
					if (ᜂ.ᜀ(6))
					{
						num2 = 29;
						continue;
					}
					goto IL_0281;
				case 46:
				{
					ParagraphStyle paragraphStyle = A_0.Document.Styles.FindByName(ClipboardData.b("❨ѪὬɮၰὲ啴彶\u2e78Ṻὼ噾", num)) as ParagraphStyle;
					num2 = 18;
					continue;
				}
				case 47:
					A_0.CharacterFormat.TextBackgroundColor = ᜂ.ᜍ();
					num2 = 17;
					continue;
				case 48:
					num2 = 28;
					continue;
				case 49:
					num2 = 54;
					continue;
				case 50:
					if (!this.\u1712.IsInCell)
					{
						num2 = 5;
						continue;
					}
					goto IL_05A7;
				case 51:
					if (ᜂ.ᜀ(4))
					{
						num2 = 53;
						continue;
					}
					goto IL_0643;
				case 52:
					goto IL_0375;
				case 53:
					A_0.CharacterFormat.Italic = ᜂ.ᜆ();
					num2 = 44;
					continue;
				case 54:
					if (ᜂ.ᜅ().Length > 0)
					{
						num2 = 26;
						continue;
					}
					goto IL_03E5;
				case 55:
					if (ᜂ.ᜀ(5))
					{
						num2 = 0;
						continue;
					}
					goto IL_0236;
				case 56:
					if (!this.ᜨ.CharacterFormat.HasKey(4))
					{
						num2 = 21;
						continue;
					}
					goto IL_066C;
				case 57:
					if (ᜂ.ᜊ() != SubSuperScript.None)
					{
						num2 = 31;
						continue;
					}
					return;
				}
				if (this.ᜥ)
				{
					num2 = 2;
					continue;
				}
				goto IL_01DD;
				IL_0130:
				num2 = 55;
				continue;
				IL_01DD:
				this.ᜀ(A_0);
				num2 = 11;
				continue;
				IL_0236:
				num2 = 45;
				continue;
				IL_0281:
				num2 = 41;
				continue;
				IL_0325:
				num2 = 33;
				continue;
				IL_0375:
				num2 = 20;
				continue;
				IL_03E5:
				num2 = 9;
				continue;
				IL_0582:
				num2 = 57;
				continue;
				IL_05A7:
				ᜂ = this.ᜌ();
				num2 = 6;
				continue;
				IL_05D3:
				num2 = 32;
				continue;
				IL_0608:
				num2 = 43;
				continue;
				IL_0643:
				num2 = 34;
				continue;
				IL_066C:
				num2 = 51;
			}
			IL_0636:
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x06003540 RID: 13632 RVA: 0x0031819C File Offset: 0x0031719C
	private void ᜀ(ITextRange A_0)
	{
		int num = 20;
		for (;;)
		{
			switch (num)
			{
			case 0:
				A_0.CharacterFormat.Bold = this.ᜤ.ᜋ();
				num = 9;
				continue;
			case 1:
				goto IL_02AB;
			case 2:
				return;
			case 3:
				A_0.CharacterFormat.IsStrikeout = this.ᜤ.ᜂ();
				num = 4;
				continue;
			case 4:
				goto IL_0144;
			case 5:
				if (this.ᜤ.ᜀ(16))
				{
					num = 24;
					continue;
				}
				return;
			case 6:
				if (this.ᜤ.ᜄ() != Color.Empty)
				{
					num = 28;
					continue;
				}
				goto IL_0328;
			case 7:
				goto IL_0193;
			case 8:
				A_0.CharacterFormat.FontName = this.ᜤ.ᜅ();
				num = 1;
				continue;
			case 9:
				goto IL_00F5;
			case 10:
				if (this.ᜤ.ᜀ(4))
				{
					num = 11;
					continue;
				}
				goto IL_02FA;
			case 11:
				A_0.CharacterFormat.Italic = this.ᜤ.ᜆ();
				num = 12;
				continue;
			case 12:
				goto IL_02FA;
			case 13:
				if (this.ᜤ.ᜁ() > 0f)
				{
					num = 27;
					continue;
				}
				goto IL_0193;
			case 14:
				goto IL_00CC;
			case 15:
				if (this.ᜤ.ᜀ(3))
				{
					num = 22;
					continue;
				}
				goto IL_00CC;
			case 16:
				goto IL_0328;
			case 17:
				if (this.ᜤ.ᜀ(5))
				{
					goto IL_00E5;
				}
				goto IL_0144;
			case 18:
				return;
			case 19:
				if (true)
				{
				}
				num = 6;
				continue;
			case 21:
				if (this.ᜤ.ᜀ(6))
				{
					num = 19;
					continue;
				}
				goto IL_0328;
			case 22:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E5;
				default:
					if (false)
					{
					}
					num = 26;
					continue;
				}
				break;
			case 23:
				if (this.ᜤ.ᜀ(2))
				{
					num = 0;
					continue;
				}
				goto IL_00F5;
			case 24:
				A_0.CharacterFormat.SubSuperScript = this.ᜤ.ᜊ();
				num = 18;
				continue;
			case 25:
				if (this.ᜤ.ᜅ().Length > 0)
				{
					num = 8;
					continue;
				}
				goto IL_02AB;
			case 26:
				A_0.CharacterFormat.UnderlineStyle = (this.ᜤ.ᜃ() ? UnderlineStyle.Single : UnderlineStyle.None);
				num = 14;
				continue;
			case 27:
				A_0.CharacterFormat.FontSize = this.ᜤ.ᜁ();
				num = 7;
				continue;
			case 28:
				A_0.CharacterFormat.ForeColor = this.ᜤ.ᜄ();
				num = 16;
				continue;
			}
			if (this.ᜤ == null)
			{
				num = 2;
				continue;
			}
			num = 13;
			continue;
			IL_00CC:
			num = 17;
			continue;
			IL_00E5:
			num = 3;
			continue;
			IL_00F5:
			num = 15;
			continue;
			IL_0144:
			num = 10;
			continue;
			IL_0193:
			num = 25;
			continue;
			IL_02AB:
			num = 21;
			continue;
			IL_02FA:
			num = 5;
			continue;
			IL_0328:
			num = 23;
		}
	}

	// Token: 0x06003541 RID: 13633 RVA: 0x0031854C File Offset: 0x0031754C
	private spr\u1DE8.ᜂ ᜆ(XmlNode A_0)
	{
		while (!this.ᜅ(A_0))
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
			return this.ᜁ();
		}
		return this.ᜌ();
	}

	// Token: 0x06003542 RID: 13634 RVA: 0x003185A4 File Offset: 0x003175A4
	internal string ᜑ(string A_0)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			float num3;
			float num5;
			float num7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.\u1712 != null)
					{
						num2 = 14;
						continue;
					}
					num2 = 16;
					continue;
				case 2:
					goto IL_0377;
				case 3:
					goto IL_00EF;
				case 4:
					if (A_0.EndsWith(ClipboardData.b("ᑶᑸ", num)))
					{
						num2 = 7;
						continue;
					}
					num2 = 18;
					continue;
				case 5:
					goto IL_03B3;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0119;
					default:
						if (false)
						{
						}
						num3 = Convert.ToSingle(A_0.Replace(ClipboardData.b("剶", num), string.Empty));
						num2 = 0;
						continue;
					}
					break;
				case 7:
				{
					float num4 = Convert.ToSingle(A_0.Replace(ClipboardData.b("ᑶᑸ", num), string.Empty));
					num5 = PointsConverter.FromCm(num4);
					num2 = 24;
					continue;
				}
				case 8:
					if (A_0.EndsWith(ClipboardData.b("ቶᑸ", num)))
					{
						goto IL_0119;
					}
					num2 = 23;
					continue;
				case 9:
				{
					float num6 = Convert.ToSingle(A_0.Replace(ClipboardData.b("Ṷ\u1778", num), string.Empty));
					num5 = PointsConverter.FromInch(num6);
					num2 = 3;
					continue;
				}
				case 10:
					if (A_0.EndsWith(ClipboardData.b("ݶ൸", num)))
					{
						num2 = 5;
						continue;
					}
					num2 = 19;
					continue;
				case 11:
					goto IL_00B6;
				case 12:
					goto IL_0454;
				case 13:
					goto IL_0311;
				case 14:
					num7 = this.\u1712.Document.Sections[0].PageSetup.ClientWidth;
					num2 = 2;
					continue;
				case 15:
				{
					float num8 = Convert.ToSingle(A_0.Replace(ClipboardData.b("ݶ\u1a78", num), string.Empty));
					num5 = num8 * 12f;
					num2 = 17;
					continue;
				}
				case 16:
					if (this.\u1713 != null)
					{
						num2 = 22;
						continue;
					}
					num7 = 0f;
					num2 = 20;
					continue;
				case 17:
					goto IL_0245;
				case 18:
				{
					if (A_0.EndsWith(ClipboardData.b("ݶ\u1a78", num)))
					{
						num2 = 15;
						continue;
					}
					float num9 = Convert.ToSingle(A_0.Replace(ClipboardData.b("ݶŸ", num), string.Empty));
					num5 = (float)((double)num9 * 0.75);
					num2 = 13;
					continue;
				}
				case 19:
					if (A_0.EndsWith(ClipboardData.b("剶", num)))
					{
						num2 = 6;
						continue;
					}
					num2 = 8;
					continue;
				case 20:
					goto IL_046B;
				case 21:
				{
					float num10 = Convert.ToSingle(A_0.Replace(ClipboardData.b("ቶᑸ", num), string.Empty));
					num5 = num10 * 12f;
					num2 = 12;
					continue;
				}
				case 22:
					num7 = this.\u1713.Document.Sections[0].PageSetup.ClientWidth;
					num2 = 25;
					continue;
				case 23:
					if (A_0.EndsWith(ClipboardData.b("Ṷ\u1778", num)))
					{
						num2 = 9;
						continue;
					}
					num2 = 4;
					continue;
				case 24:
					goto IL_01BA;
				case 25:
					goto IL_03E5;
				}
				if (A_0 == ClipboardData.b("ᙶ౸\u0f7aቼ", num))
				{
					num2 = 11;
					continue;
				}
				num5 = float.MinValue;
				num2 = 10;
				continue;
				IL_0119:
				num2 = 21;
			}
			IL_00B6:
			return ClipboardData.b("䝶", num);
			IL_00EF:
			IL_01BA:
			IL_0245:
			goto IL_0470;
			IL_024A:
			num5 = num3 / 100f * num7;
			return num5.ToString();
			IL_0311:
			goto IL_0470;
			IL_0377:
			goto IL_024A;
			IL_03B3:
			return A_0.Replace(ClipboardData.b("ݶ൸", num), string.Empty);
			IL_03E5:
			goto IL_024A;
			IL_0454:
			goto IL_0470;
			IL_046B:
			goto IL_024A;
			IL_0470:
			if (true)
			{
			}
			return num5.ToString();
		}
		}
	}

	// Token: 0x06003543 RID: 13635 RVA: 0x00318A30 File Offset: 0x00317A30
	private bool ᜅ(XmlNode A_0)
	{
		int num = 18;
		switch (0)
		{
		default:
			for (;;)
			{
				string text = this.ᜭ.ᜀ(A_0) + this.ᜀ(A_0, ClipboardData.b("୷\u0e79ջች\ue57f", num));
				int num2 = 31;
				for (;;)
				{
					spr\u1DE8.ᜂ ᜂ;
					int num3;
					string[] array3;
					switch (num2)
					{
					case 0:
						goto IL_1374;
					case 1:
					{
						string text2;
						if (text2 != ClipboardData.b("౷ṹ", num))
						{
							num2 = 88;
							continue;
						}
						goto IL_1374;
					}
					case 2:
					{
						ᜂ = this.ᜁ();
						ᜂ.\u1715 = new spr\u1DE8.ᜀ(null);
						string[] array = text.Split(new char[] { ';', ':' });
						char[] array2 = new char[] { ' ' };
						num3 = 0;
						int num4 = array.Length;
						num2 = 78;
						continue;
					}
					case 3:
						if (true)
						{
						}
						this.ᜟ = true;
						num2 = 0;
						continue;
					case 4:
						ᜂ.ᜃ(true);
						num2 = 37;
						continue;
					case 5:
						num2 = 61;
						continue;
					case 6:
					{
						string text2;
						if (text2 != ClipboardData.b("౷᭹ṻች\ue57f", num))
						{
							num2 = 35;
							continue;
						}
						goto IL_1374;
					}
					case 7:
					{
						string text3;
						if (text3 == ClipboardData.b("୷\u0e79\u0e7b\u177d\ueb7f\ue781", num))
						{
							num2 = 47;
							continue;
						}
						goto IL_1374;
					}
					case 8:
						goto IL_1374;
					case 9:
						goto IL_1374;
					case 10:
						goto IL_1374;
					case 11:
					{
						string text3;
						if (text3 == ClipboardData.b("\u1977ᙹ\u0b7bώ勵\uf181", num))
						{
							num2 = 92;
							continue;
						}
						goto IL_1374;
					}
					case 12:
					{
						int num5;
						switch (num5)
						{
						case 1:
							ᜂ.ᜀ(Convert.ToSingle(this.ᜑ(array3[0])));
							num2 = 89;
							continue;
						case 2:
							ᜂ.ᜀ(Convert.ToSingle(this.ᜑ(array3[0])));
							ᜂ.ᜃ(Convert.ToSingle(this.ᜑ(array3[1])));
							num2 = 25;
							continue;
						case 3:
							goto IL_0BD7;
						case 4:
							ᜂ.ᜀ(Convert.ToSingle(this.ᜑ(array3[0])));
							ᜂ.ᜃ(Convert.ToSingle(this.ᜑ(array3[1])));
							ᜂ.ᜂ(Convert.ToSingle(this.ᜑ(array3[2])));
							ᜂ.ᜅ(Convert.ToSingle(this.ᜑ(array3[3])));
							num2 = 83;
							continue;
						default:
							num2 = 28;
							continue;
						}
						break;
					}
					case 13:
					{
						string text3;
						if (text3 == ClipboardData.b("୷\u1779ᵻች\uec7f\ue781\uf683", num))
						{
							num2 = 63;
							continue;
						}
						ᜂ.ᜁ((float)this.ᜀ(text3, ᜂ.ᜁ()));
						num2 = 41;
						continue;
					}
					case 14:
						goto IL_1374;
					case 15:
						goto IL_1374;
					case 16:
						goto IL_1374;
					case 17:
						goto IL_1374;
					case 18:
					{
						string text3;
						ᜂ.ᜄ(float.Parse(this.ᜑ(text3), CultureInfo.InvariantCulture));
						num2 = 32;
						continue;
					}
					case 19:
						goto IL_1374;
					case 20:
					{
						string text3;
						if (!(text3 == ClipboardData.b("ᅷ\u0e79ᵻች\ue97f\ue181", num)))
						{
							num2 = 5;
							continue;
						}
						goto IL_0882;
					}
					case 21:
						goto IL_1374;
					case 22:
						goto IL_1374;
					case 23:
						goto IL_1374;
					case 24:
						goto IL_1374;
					case 25:
						goto IL_1374;
					case 26:
						num2 = 86;
						continue;
					case 27:
						goto IL_1374;
					case 28:
						num2 = 17;
						continue;
					case 29:
						goto IL_1374;
					case 30:
						goto IL_1374;
					case 31:
						if (text.Length != 0)
						{
							num2 = 2;
							continue;
						}
						return false;
					case 32:
						goto IL_1374;
					case 33:
						goto IL_1374;
					case 34:
						goto IL_1374;
					case 35:
						num2 = 45;
						continue;
					case 36:
						goto IL_1374;
					case 37:
						goto IL_1374;
					case 38:
						goto IL_1374;
					case 39:
						num2 = 1;
						continue;
					case 40:
						goto IL_1374;
					case 41:
						goto IL_1374;
					case 42:
						goto IL_03D1;
					case 43:
						goto IL_1374;
					case 44:
						goto IL_1374;
					case 45:
					{
						string text2;
						if (text2 != ClipboardData.b("౷ቹ", num))
						{
							num2 = 39;
							continue;
						}
						goto IL_1374;
					}
					case 46:
					{
						string text3;
						if (text3 == ClipboardData.b("ᑷ፹ቻ᭽굿\uf681\uec83\uf485\ue787ﾉ\ueb8b\ue68d", num))
						{
							num2 = 4;
							continue;
						}
						goto IL_1374;
					}
					case 47:
						ᜂ.ᜃ(true);
						num2 = 34;
						continue;
					case 48:
					{
						string text3;
						if (text3.ToLower() != ClipboardData.b("\u1977\u0f79ࡻᅽ", num))
						{
							num2 = 62;
							continue;
						}
						ᜂ.ᜃ(-1f);
						num2 = 29;
						continue;
					}
					case 49:
						goto IL_1374;
					case 50:
						goto IL_0936;
					case 51:
					{
						string text3;
						if (text3 == ClipboardData.b("൷ᑹ\u187b᭽\uf27f\uee81\ued83\ue885\ued87", num))
						{
							num2 = 66;
							continue;
						}
						goto IL_06D3;
					}
					case 52:
						goto IL_1374;
					case 53:
						num2 = 70;
						continue;
					case 54:
						goto IL_1374;
					case 55:
					{
						int num6;
						switch (num6)
						{
						case 1:
							ᜂ.ᜀ(Convert.ToSingle(this.ᜑ(array3[0])));
							num2 = 84;
							continue;
						case 2:
							ᜂ.ᜀ(Convert.ToSingle(this.ᜑ(array3[0])));
							ᜂ.ᜃ(Convert.ToSingle(this.ᜑ(array3[1])));
							num2 = 64;
							continue;
						case 3:
							ᜂ.ᜀ(Convert.ToSingle(this.ᜑ(array3[0])));
							ᜂ.ᜃ(Convert.ToSingle(this.ᜑ(array3[1])));
							ᜂ.ᜂ(Convert.ToSingle(this.ᜑ(array3[2])));
							num2 = 10;
							continue;
						case 4:
							ᜂ.ᜀ(Convert.ToSingle(this.ᜑ(array3[0])));
							ᜂ.ᜃ(Convert.ToSingle(this.ᜑ(array3[1])));
							ᜂ.ᜂ(Convert.ToSingle(this.ᜑ(array3[2])));
							ᜂ.ᜅ(Convert.ToSingle(this.ᜑ(array3[3])));
							num2 = 21;
							continue;
						default:
							num2 = 53;
							continue;
						}
						break;
					}
					case 56:
						goto IL_1374;
					case 57:
						goto IL_1374;
					case 58:
						spr᧓.\u17CA = new Dictionary<string, int>(40)
						{
							{
								ClipboardData.b("ṷᕹቻ\u0a7d굿\ue481\ue583\ueb85\ue187\ue689\uf58b", num),
								0
							},
							{
								ClipboardData.b("ṷᕹቻ\u0a7d굿\uf181\uf083ﾅ\ue487\uef89", num),
								1
							},
							{
								ClipboardData.b("ṷᕹቻ\u0a7d굿\uf581\ue183\uef85\uef87\ue289\uf88b", num),
								2
							},
							{
								ClipboardData.b("ṷᕹቻ\u0a7d굿\uf181\ued83ﲅ\ued87", num),
								3
							},
							{
								ClipboardData.b("ၷόᕻ\u197d\ue87f\uf681", num),
								4
							},
							{
								ClipboardData.b("ᑷ፹ቻ᭽굿\uea81\ue183\uef85\uef87\ue289\uf88b", num),
								5
							},
							{
								ClipboardData.b("౷όѻ\u0a7d굿\ue381\ue883\uef85\uef87\ue489", num),
								6
							},
							{
								ClipboardData.b("౷όѻ\u0a7d굿\ue681\ue183\ue585\ue787\uf889\ued8b揄憐\ufd91望", num),
								7
							},
							{
								ClipboardData.b("᭷ᕹၻᅽ\uf27f", num),
								8
							},
							{
								ClipboardData.b("\u1a77᭹ύᕽ\ue77f\uf081\ueb83\uf385\ue687\uee89", num),
								9
							},
							{
								ClipboardData.b("\u1a77᭹ύᕽ\ue77f\uf081\ueb83\uf385\ue687\uee89ꆋ\ued8dﾏﺑﮓ\ue495", num),
								10
							},
							{
								ClipboardData.b("ᕷ᭹\u0e7b\u197d\ue97f\uec81\ua983\uea85\ued87\uec89\uf88b", num),
								11
							},
							{
								ClipboardData.b("౷όѻ\u0a7d굿\ueb81\uea83\ue285\ued87\ue489\uf88b", num),
								12
							},
							{
								ClipboardData.b("ᕷ᭹\u0e7b\u197d\ue97f\uec81\ua983\uf485\ue187\ued89\ue48b揄", num),
								13
							},
							{
								ClipboardData.b("ᕷ᭹\u0e7b\u197d\ue97f\uec81\ua983\uf285\ue787憎", num),
								14
							},
							{
								ClipboardData.b("ᕷ᭹\u0e7b\u197d\ue97f\uec81\ua983\ue485\ue787ﺉ\uf88b\ue18dﶏ", num),
								15
							},
							{
								ClipboardData.b("ᕷ᭹\u0e7b\u197d\ue97f\uec81", num),
								16
							},
							{
								ClipboardData.b("\u1a77ᕹ\u0e7b\u1a7d\ue57f\uf081\ua983\ue485\ue787ﺉ\uf88b\ue18dﶏ", num),
								17
							},
							{
								ClipboardData.b("\u1a77ᕹ\u0e7b\u1a7d\ue57f\uf081\ua983\uf285\ue787憎", num),
								18
							},
							{
								ClipboardData.b("\u1a77ᕹ\u0e7b\u1a7d\ue57f\uf081\ua983\uea85\ued87\uec89\uf88b", num),
								19
							},
							{
								ClipboardData.b("\u1a77ᕹ\u0e7b\u1a7d\ue57f\uf081\ua983\uf485\ue187\ued89\ue48b揄", num),
								20
							},
							{
								ClipboardData.b("\u1a77ᕹ\u0e7b\u1a7d\ue57f\uf081\ua983\ue585\ue787\ue689\ue38bﲍ", num),
								21
							},
							{
								ClipboardData.b("\u1a77ᕹ\u0e7b\u1a7d\ue57f\uf081\ua983\uea85\ued87\uec89\uf88bꎍ\uf38f\ufd91\uf893秊\uea97", num),
								22
							},
							{
								ClipboardData.b("\u1a77ᕹ\u0e7b\u1a7d\ue57f\uf081\ua983\uf485\ue187\ued89\ue48b揄붏\uf191ﮓ歹\uf797\ue899", num),
								23
							},
							{
								ClipboardData.b("\u1a77ᕹ\u0e7b\u1a7d\ue57f\uf081\ua983\uf285\ue787憎ꆋ\ued8dﾏﺑﮓ\ue495", num),
								24
							},
							{
								ClipboardData.b("\u1a77ᕹ\u0e7b\u1a7d\ue57f\uf081\ua983\ue485\ue787ﺉ\uf88b\ue18dﶏ뾑\uf793秊\uf497\uf599\uee9b", num),
								25
							},
							{
								ClipboardData.b("\u1a77ᕹ\u0e7b\u1a7d\ue57f\uf081\ua983\uf185\ue187\uee89\uf88b\ue68d", num),
								26
							},
							{
								ClipboardData.b("\u1a77ᕹ\u0e7b\u1a7d\ue57f\uf081\ua983\uea85\ued87\uec89\uf88bꎍ\ue78fﮑ\uf093\ue295\uf097", num),
								27
							},
							{
								ClipboardData.b("\u1a77ᕹ\u0e7b\u1a7d\ue57f\uf081\ua983\uf485\ue187\ued89\ue48b揄붏\ue591ﶓ\uf295\uec97\uf299", num),
								28
							},
							{
								ClipboardData.b("\u1a77ᕹ\u0e7b\u1a7d\ue57f\uf081\ua983\uf285\ue787憎ꆋ轢憐\uf691\ue093ﺕ", num),
								29
							},
							{
								ClipboardData.b("\u1a77ᕹ\u0e7b\u1a7d\ue57f\uf081\ua983\ue485\ue787ﺉ\uf88b\ue18dﶏ뾑\ue393ﾕﲗ\uee99\uf49b", num),
								30
							},
							{
								ClipboardData.b("\u1a77ᕹ\u0e7b\u1a7d\ue57f\uf081\ua983\uf585ﲇ\uf389\ue08b\ueb8d", num),
								31
							},
							{
								ClipboardData.b("\u1a77ᕹ\u0e7b\u1a7d\ue57f\uf081\ua983\uea85\ued87\uec89\uf88bꎍ\ue38f\ue691\ued93歹ﶗ", num),
								32
							},
							{
								ClipboardData.b("\u1a77ᕹ\u0e7b\u1a7d\ue57f\uf081\ua983\uf485\ue187\ued89\ue48b揄붏\ue191\ue093\uef95\uf497ﾙ", num),
								33
							},
							{
								ClipboardData.b("\u1a77ᕹ\u0e7b\u1a7d\ue57f\uf081\ua983\uf285\ue787憎ꆋﶍ\ue48f\ueb91\uf893\uf395", num),
								34
							},
							{
								ClipboardData.b("\u1a77ᕹ\u0e7b\u1a7d\ue57f\uf081\ua983\ue485\ue787ﺉ\uf88b\ue18dﶏ뾑\ue793\ue295\ue197\uf699鍊", num),
								35
							},
							{
								ClipboardData.b("\u1a77ᕹ\u0e7b\u1a7d\ue57f\uf081", num),
								36
							},
							{
								ClipboardData.b("ࡷ᭹᭻᭽굿\ue081\uf683\ue385\ue987\ue189ꆋ\uec8d\uf58f\uf491ﮓ\ue495ﶗ", num),
								37
							},
							{
								ClipboardData.b("ࡷ᭹᭻᭽굿\ue081\uf683\ue385\ue987\ue189ꆋ\uef8d\uf68f\ue691\uf193\ue495", num),
								38
							},
							{
								ClipboardData.b("ࡷ᭹\u187b\u1a7d\ue97f\uec81\ue383", num),
								39
							}
						};
						num2 = 59;
						continue;
					case 59:
						goto IL_0EE0;
					case 60:
						goto IL_1374;
					case 61:
					{
						string text3;
						if (text3 == ClipboardData.b("\u1777\u1879ၻ\u177d\uf17f\uf781\ue183", num))
						{
							num2 = 91;
							continue;
						}
						goto IL_0936;
					}
					case 62:
					{
						string text3;
						ᜂ.ᜃ(Convert.ToSingle(this.ᜑ(text3)));
						num2 = 22;
						continue;
					}
					case 63:
						ᜂ.ᜁ(10f);
						num2 = 9;
						continue;
					case 64:
						goto IL_1374;
					case 65:
					{
						string text3;
						if (text3.ToLower() != ClipboardData.b("\u1977\u0f79ࡻᅽ", num))
						{
							num2 = 69;
							continue;
						}
						ᜂ.ᜅ(-1f);
						num2 = 23;
						continue;
					}
					case 66:
						ᜂ.ᜀ(true);
						num2 = 93;
						continue;
					case 67:
					{
						string text5;
						string text4;
						if ((text4 = text5) != null)
						{
							num2 = 94;
							continue;
						}
						goto IL_1374;
					}
					case 68:
					{
						int num4;
						if (num3 >= num4 - 1)
						{
							num2 = 82;
							continue;
						}
						string[] array;
						string text5 = array[num3].ToLower().Trim();
						string text3 = array[num3 + 1].ToLower().Trim();
						num2 = 67;
						continue;
					}
					case 69:
					{
						string text3;
						ᜂ.ᜅ(Convert.ToSingle(this.ᜑ(text3)));
						num2 = 75;
						continue;
					}
					case 70:
						goto IL_1374;
					case 71:
						goto IL_1374;
					case 72:
						goto IL_1374;
					case 73:
						goto IL_1374;
					case 74:
					{
						string text4;
						int num7;
						if (spr᧓.\u17CA.TryGetValue(text4, out num7))
						{
							num2 = 26;
							continue;
						}
						goto IL_1374;
					}
					case 75:
						goto IL_1374;
					case 76:
						goto IL_1374;
					case 77:
					{
						string text3;
						if (text3 == ClipboardData.b("\u1977ᙹ\u0b7bώ勵\uf181", num))
						{
							num2 = 3;
							continue;
						}
						goto IL_1374;
					}
					case 78:
						goto IL_03D1;
					case 79:
						goto IL_1374;
					case 80:
						goto IL_1374;
					case 81:
						goto IL_1374;
					case 82:
						return true;
					case 83:
						goto IL_1374;
					case 84:
						goto IL_1374;
					case 85:
						if (spr᧓.\u17CA == null)
						{
							num2 = 58;
							continue;
						}
						goto IL_0EE0;
					case 86:
					{
						int num7;
						switch (num7)
						{
						case 0:
						{
							string text3;
							ᜂ.ᜀ(text3);
							num2 = 97;
							continue;
						}
						case 1:
							num2 = 20;
							continue;
						case 2:
							ᜂ.ᜄ(true);
							num2 = 15;
							continue;
						case 3:
							num2 = 13;
							continue;
						case 4:
						case 5:
							num2 = 90;
							continue;
						case 6:
						{
							string text3;
							ᜂ.ᜀ(this.ᜀ(text3, ᜂ.ᜌ()));
							num2 = 19;
							continue;
						}
						case 7:
							num2 = 51;
							continue;
						case 8:
						{
							string text3;
							ᜂ.ᜀ(spr᱈.ᜀ(text3));
							num2 = 81;
							continue;
						}
						case 9:
						case 10:
						{
							string text2 = A_0.Name.ToLower();
							num2 = 6;
							continue;
						}
						case 11:
						{
							string text3;
							ᜂ.ᜀ(Convert.ToSingle(this.ᜑ(text3)));
							num2 = 99;
							continue;
						}
						case 12:
						{
							string text3;
							ᜂ.ᜆ(Convert.ToSingle(this.ᜑ(text3)));
							num2 = 8;
							continue;
						}
						case 13:
						{
							string text3;
							ᜂ.ᜂ(Convert.ToSingle(this.ᜑ(text3)));
							num2 = 56;
							continue;
						}
						case 14:
							num2 = 48;
							continue;
						case 15:
							num2 = 65;
							continue;
						case 16:
						{
							char[] array2;
							string text3;
							array3 = text3.Split(array2);
							int num8 = array3.Length;
							int num5 = num8;
							num2 = 12;
							continue;
						}
						case 17:
						{
							string text3;
							this.ᜀ(text3, ᜂ.\u1715.ᜄ, ᜂ.\u1715.ᜌ, ᜂ.\u1715.ᜈ);
							num2 = 57;
							continue;
						}
						case 18:
						{
							string text3;
							this.ᜀ(text3, ᜂ.\u1715.ᜃ, ᜂ.\u1715.ᜋ, ᜂ.\u1715.ᜇ);
							num2 = 52;
							continue;
						}
						case 19:
						{
							string text3;
							this.ᜀ(text3, ᜂ.\u1715.ᜅ, ᜂ.\u1715.ᜍ, ᜂ.\u1715.ᜉ);
							num2 = 16;
							continue;
						}
						case 20:
						{
							string text3;
							this.ᜀ(text3, ᜂ.\u1715.ᜆ, ᜂ.\u1715.ᜎ, ᜂ.\u1715.ᜊ);
							num2 = 73;
							continue;
						}
						case 21:
						{
							string text3;
							ᜂ.\u1715.ᜀ = spr᱈.ᜀ(text3);
							num2 = 72;
							continue;
						}
						case 22:
						{
							string text3;
							ᜂ.\u1715.ᜅ = spr᱈.ᜀ(text3);
							num2 = 38;
							continue;
						}
						case 23:
						{
							string text3;
							ᜂ.\u1715.ᜆ = spr᱈.ᜀ(text3);
							num2 = 49;
							continue;
						}
						case 24:
						{
							string text3;
							ᜂ.\u1715.ᜃ = spr᱈.ᜀ(text3);
							num2 = 14;
							continue;
						}
						case 25:
						{
							string text3;
							ᜂ.\u1715.ᜄ = spr᱈.ᜀ(text3);
							num2 = 95;
							continue;
						}
						case 26:
						{
							string text3;
							ᜂ.\u1715.ᜁ = this.ᜆ(text3);
							num2 = 79;
							continue;
						}
						case 27:
						{
							string text3;
							ᜂ.\u1715.ᜍ = this.ᜆ(text3);
							num2 = 87;
							continue;
						}
						case 28:
						{
							string text3;
							ᜂ.\u1715.ᜎ = this.ᜆ(text3);
							num2 = 27;
							continue;
						}
						case 29:
						{
							string text3;
							ᜂ.\u1715.ᜋ = this.ᜆ(text3);
							num2 = 80;
							continue;
						}
						case 30:
						{
							string text3;
							ᜂ.\u1715.ᜌ = this.ᜆ(text3);
							num2 = 96;
							continue;
						}
						case 31:
						{
							string text3;
							ᜂ.\u1715.ᜂ = this.ᜄ(text3);
							num2 = 76;
							continue;
						}
						case 32:
						{
							string text3;
							ᜂ.\u1715.ᜉ = this.ᜄ(text3);
							num2 = 30;
							continue;
						}
						case 33:
						{
							string text3;
							ᜂ.\u1715.ᜊ = this.ᜄ(text3);
							num2 = 40;
							continue;
						}
						case 34:
						{
							string text3;
							ᜂ.\u1715.ᜇ = this.ᜄ(text3);
							num2 = 60;
							continue;
						}
						case 35:
						{
							string text3;
							ᜂ.\u1715.ᜈ = this.ᜄ(text3);
							num2 = 36;
							continue;
						}
						case 36:
						{
							string text3;
							this.ᜀ(text3, ᜂ.\u1715.ᜆ, ᜂ.\u1715.ᜎ, ᜂ.\u1715.ᜊ);
							this.ᜀ(text3, ᜂ.\u1715.ᜅ, ᜂ.\u1715.ᜍ, ᜂ.\u1715.ᜉ);
							this.ᜀ(text3, ᜂ.\u1715.ᜄ, ᜂ.\u1715.ᜌ, ᜂ.\u1715.ᜈ);
							this.ᜀ(text3, ᜂ.\u1715.ᜃ, ᜂ.\u1715.ᜋ, ᜂ.\u1715.ᜇ);
							num2 = 43;
							continue;
						}
						case 37:
							num2 = 77;
							continue;
						case 38:
							num2 = 11;
							continue;
						case 39:
						{
							char[] array2;
							string text3;
							array3 = text3.Split(array2);
							int num9 = array3.Length;
							int num6 = num9;
							num2 = 55;
							continue;
						}
						default:
							num2 = 98;
							continue;
						}
						break;
					}
					case 87:
						goto IL_1374;
					case 88:
					{
						string text3;
						ᜂ.ᜁ(spr᱈.ᜀ(text3));
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0BD7;
						default:
							if (false)
							{
							}
							num2 = 33;
							continue;
						}
						break;
					}
					case 89:
						goto IL_1374;
					case 90:
					{
						string text3;
						if (text3 != ClipboardData.b("ᙷᕹ\u0e7b\u137d\ue17f\uee81", num))
						{
							num2 = 18;
							continue;
						}
						ᜂ.ᜁ(true);
						num2 = 71;
						continue;
					}
					case 91:
						goto IL_0882;
					case 92:
						this.ᜠ = true;
						num2 = 44;
						continue;
					case 93:
						goto IL_06D3;
					case 94:
						num2 = 85;
						continue;
					case 95:
						goto IL_1374;
					case 96:
						goto IL_1374;
					case 97:
						goto IL_1374;
					case 98:
						num2 = 54;
						continue;
					case 99:
						goto IL_1374;
					}
					break;
					IL_03D1:
					num2 = 68;
					continue;
					IL_06D3:
					num2 = 46;
					continue;
					IL_0882:
					ᜂ.ᜂ(true);
					num2 = 50;
					continue;
					IL_0936:
					num2 = 7;
					continue;
					IL_0BD7:
					ᜂ.ᜀ(Convert.ToSingle(this.ᜑ(array3[0])));
					ᜂ.ᜃ(Convert.ToSingle(this.ᜑ(array3[1])));
					ᜂ.ᜂ(Convert.ToSingle(this.ᜑ(array3[2])));
					num2 = 24;
					continue;
					IL_0EE0:
					num2 = 74;
					continue;
					IL_1374:
					num3 += 2;
					num2 = 42;
				}
			}
			return true;
		}
	}

	// Token: 0x06003544 RID: 13636 RVA: 0x00319E40 File Offset: 0x00318E40
	private void ᜀ(string A_0, Color A_1, float A_2, BorderStyle A_3)
	{
		int num = 16;
		switch (0)
		{
		default:
			for (;;)
			{
				string[] array = new string[]
				{
					ClipboardData.b("ት\u1977ॹᑻ᭽\ue47f", num),
					ClipboardData.b("ት\u1777\u0e79ࡻ᭽\ue47f", num),
					ClipboardData.b("ት\u1777\u0f79ṻች\ue57f", num),
					ClipboardData.b("ᅵ\u0a77ᕹ፻ࡽ\ue57f", num),
					ClipboardData.b("ήᙷॹ\u197b\u0a7d", num),
					ClipboardData.b("\u1975൷\u0e79\u0f7b᭽\uf47f", num),
					ClipboardData.b("ѵᅷṹ᭻᭽", num),
					ClipboardData.b("յ\u1777ᙹᕻ\u1a7d", num),
					ClipboardData.b("ṵᅷṹ\u187b᭽\uee7f", num)
				};
				string[] array2 = A_0.Split(new char[] { ' ' });
				int num2 = 0;
				int num3 = 6;
				for (;;)
				{
					int num4;
					switch (num3)
					{
					case 0:
						goto IL_02E6;
					case 1:
						num3 = 11;
						continue;
					case 2:
						if (!array2[num2].StartsWith(ClipboardData.b("啵", num)))
						{
							num3 = 18;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0263;
						default:
							if (false)
							{
							}
							num3 = 16;
							continue;
						}
						break;
					case 3:
						goto IL_02D2;
					case 4:
						goto IL_02E6;
					case 5:
						goto IL_0271;
					case 6:
						goto IL_0271;
					case 7:
					{
						string[] array3;
						if (num4 >= array3.Length)
						{
							num3 = 1;
							continue;
						}
						string text = array3[num4];
						num3 = 17;
						continue;
					}
					case 8:
						goto IL_02D2;
					case 9:
						goto IL_0172;
					case 10:
						if (num2 >= array2.Length)
						{
							num3 = 19;
							continue;
						}
						num3 = 2;
						continue;
					case 11:
						if (this.ᜡ)
						{
							num3 = 14;
							continue;
						}
						A_1 = spr᱈.ᜀ(array2[num2]);
						num3 = 3;
						continue;
					case 12:
						this.ᜡ = true;
						num3 = 9;
						continue;
					case 13:
						A_2 = this.ᜆ(array2[num2]);
						num3 = 20;
						continue;
					case 14:
						A_3 = this.ᜄ(array2[num2]);
						this.ᜡ = false;
						goto IL_0263;
					case 15:
						goto IL_02D2;
					case 16:
					{
						array2[num2] = array2[num2].Replace(ClipboardData.b("啵", num), string.Empty);
						int num5 = int.Parse(array2[num2].Substring(0, 2), NumberStyles.AllowHexSpecifier);
						int num6 = int.Parse(array2[num2].Substring(2, 2), NumberStyles.AllowHexSpecifier);
						int num7 = int.Parse(array2[num2].Substring(4, 2), NumberStyles.AllowHexSpecifier);
						A_1 = Color.FromArgb(num5, num6, num7);
						num3 = 8;
						continue;
					}
					case 17:
					{
						string text;
						if (array2[num2] == text)
						{
							num3 = 12;
							continue;
						}
						goto IL_0172;
					}
					case 18:
					{
						if (this.ᜇ(array2[num2]))
						{
							num3 = 13;
							continue;
						}
						string[] array3 = array;
						num4 = 0;
						num3 = 0;
						continue;
					}
					case 19:
						return;
					case 20:
						goto IL_02D2;
					}
					break;
					IL_0172:
					num4++;
					num3 = 4;
					continue;
					IL_0263:
					num3 = 15;
					continue;
					IL_0271:
					if (true)
					{
					}
					num3 = 10;
					continue;
					IL_02D2:
					num2++;
					num3 = 5;
					continue;
					IL_02E6:
					num3 = 7;
				}
			}
			return;
		}
	}

	// Token: 0x06003545 RID: 13637 RVA: 0x0031A204 File Offset: 0x00319204
	private bool ᜇ(string A_0)
	{
		int num = 4;
		int num2 = 13;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 7;
				continue;
			case 1:
				if (!A_0.EndsWith(ClipboardData.b("\u0369ɫ", num)))
				{
					num2 = 2;
					continue;
				}
				return true;
			case 2:
				num2 = 5;
				continue;
			case 3:
				goto IL_023C;
			case 4:
				num2 = 1;
				continue;
			case 5:
				if (!A_0.EndsWith(ClipboardData.b("ཀྵū", num)))
				{
					num2 = 16;
					continue;
				}
				return true;
			case 6:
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
					num2 = 14;
					continue;
				}
				break;
			case 7:
				if (!A_0.EndsWith(ClipboardData.b("\u1a69ᑫ", num)))
				{
					num2 = 4;
					continue;
				}
				return true;
			case 8:
				if (!(A_0 == ClipboardData.b("ݩ५੭\u196fݱᥳ", num)))
				{
					num2 = 9;
					continue;
				}
				return true;
			case 9:
				num2 = 12;
				continue;
			case 10:
				num2 = 11;
				continue;
			case 11:
				if (A_0.EndsWith(ClipboardData.b("\u1a69ཫ", num)))
				{
					num2 = 3;
					continue;
				}
				num2 = 8;
				continue;
			case 12:
				if (!(A_0 == ClipboardData.b("ṩѫݭ፯ᥱ", num)))
				{
					num2 = 6;
					continue;
				}
				return true;
			case 14:
				if (A_0 == ClipboardData.b("ṩѫݭṯ", num))
				{
					num2 = 17;
					continue;
				}
				return false;
			case 15:
				if (!A_0.EndsWith(ClipboardData.b("३ū", num)))
				{
					num2 = 10;
					continue;
				}
				return true;
			case 16:
				num2 = 15;
				continue;
			case 17:
				return true;
			}
			IL_0061:
			if (!A_0.EndsWith(ClipboardData.b("\u1a69ᡫ", num)))
			{
				num2 = 0;
				continue;
			}
			break;
			goto IL_0061;
		}
		return true;
		IL_023C:
		return true;
	}

	// Token: 0x06003546 RID: 13638 RVA: 0x0031A454 File Offset: 0x00319454
	private float ᜆ(string A_0)
	{
		int num = 16;
		float num2;
		for (;;)
		{
			IL_006D:
			if (true)
			{
			}
			num2 = 0f;
			for (;;)
			{
				IL_007B:
				int num3 = 13;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						return num2;
					case 1:
						goto IL_02B3;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_007B;
						default:
							if (false)
							{
							}
							num2 = 4.5f;
							num3 = 18;
							continue;
						}
						break;
					case 3:
						if (!A_0.EndsWith(ClipboardData.b("ٵw", num)))
						{
							num3 = 8;
							continue;
						}
						goto IL_02B3;
					case 4:
						return num2;
					case 5:
						if (A_0 == ClipboardData.b("ɵၷ፹ύᕽ", num))
						{
							num3 = 2;
							continue;
						}
						return num2;
					case 6:
						num3 = 3;
						continue;
					case 7:
						num3 = 11;
						continue;
					case 8:
						num3 = 10;
						continue;
					case 9:
						if (A_0 == ClipboardData.b("᭵ᵷṹᕻ\u0b7d\ued7f", num))
						{
							num3 = 12;
							continue;
						}
						num3 = 5;
						continue;
					case 10:
						if (!A_0.EndsWith(ClipboardData.b("፵ᕷ", num)))
						{
							num3 = 22;
							continue;
						}
						goto IL_02B3;
					case 11:
						if (A_0.EndsWith(ClipboardData.b("ٵ᭷", num)))
						{
							num3 = 1;
							continue;
						}
						num3 = 21;
						continue;
					case 12:
						num2 = 3f;
						num3 = 16;
						continue;
					case 13:
						if (!A_0.EndsWith(ClipboardData.b("ٵ౷", num)))
						{
							num3 = 6;
							continue;
						}
						goto IL_02B3;
					case 14:
						num2 = 0.75f;
						num3 = 0;
						continue;
					case 15:
						return num2;
					case 16:
						return num2;
					case 17:
					{
						string[] array = this.ᜅ(A_0);
						num3 = 19;
						continue;
					}
					case 18:
						return num2;
					case 19:
					{
						string[] array;
						if (array[1] == null)
						{
							num3 = 14;
							continue;
						}
						num2 = Convert.ToSingle(this.ᜑ(A_0));
						num3 = 15;
						continue;
					}
					case 20:
						if (!A_0.EndsWith(ClipboardData.b("ᕵᕷ", num)))
						{
							num3 = 7;
							continue;
						}
						goto IL_02B3;
					case 21:
						if (A_0.EndsWith(ClipboardData.b("ήᙷ", num)))
						{
							num3 = 17;
							continue;
						}
						num3 = 9;
						continue;
					case 22:
						num3 = 20;
						continue;
					}
					goto IL_006D;
					IL_02B3:
					num2 = Convert.ToSingle(this.ᜑ(A_0));
					num3 = 4;
				}
			}
		}
		return num2;
	}

	// Token: 0x06003547 RID: 13639 RVA: 0x0031A730 File Offset: 0x00319730
	private string[] ᜅ(string A_0)
	{
		switch (0)
		{
		default:
		{
			string[] array;
			for (;;)
			{
				IL_000E:
				for (;;)
				{
					array = new string[2];
					int num = 0;
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00A1;
						case 1:
							goto IL_004B;
						case 2:
						{
							if (true)
							{
							}
							string[] array2;
							char c;
							(array2 = array)[1] = array2[1] + c;
							num2 = 4;
							continue;
						}
						case 3:
						{
							char c;
							if (char.IsDigit(c))
							{
								num2 = 2;
								continue;
							}
							string[] array3;
							(array3 = array)[0] = array3[0] + c;
							num2 = 1;
							continue;
						}
						case 4:
							goto IL_004B;
						case 5:
							goto IL_00A1;
						case 6:
							return array;
						case 7:
						{
							if (num >= A_0.Length)
							{
								num2 = 6;
								continue;
							}
							char c = A_0[num];
							num2 = 3;
							continue;
						}
						}
						break;
						IL_004B:
						num++;
						num2 = 5;
						continue;
						IL_00A1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_000E;
						default:
							if (false)
							{
							}
							num2 = 7;
							break;
						}
					}
				}
			}
			return array;
		}
		}
	}

	// Token: 0x06003548 RID: 13640 RVA: 0x0031A854 File Offset: 0x00319854
	private BorderStyle ᜄ(string A_0)
	{
		int num = 12;
		int num2 = 8;
		for (;;)
		{
			string text;
			switch (num2)
			{
			case 0:
				goto IL_0060;
			case 1:
				if (spr᧓.\u17CB == null)
				{
					num2 = 2;
					continue;
				}
				goto IL_0060;
			case 2:
				spr᧓.\u17CB = new Dictionary<string, int>(10)
				{
					{
						ClipboardData.b("ᙱᕳյၷό\u187b", num),
						0
					},
					{
						ClipboardData.b("ᙱ\u1b73ɵ౷ό\u187b", num),
						1
					},
					{
						ClipboardData.b("ᙱ\u1b73\u0375\u1a77ᙹ\u197b", num),
						2
					},
					{
						ClipboardData.b("ᕱٳ\u1975\u1777౹\u197b", num),
						3
					},
					{
						ClipboardData.b("\u1b71\u1a73յᵷ\u0e79", num),
						4
					},
					{
						ClipboardData.b("ᵱųɵ୷όࡻ", num),
						5
					},
					{
						ClipboardData.b("qᵳትίό", num),
						6
					},
					{
						ClipboardData.b("ű\u1b73\u1a75ᅷṹ", num),
						7
					},
					{
						ClipboardData.b("ᱱ\u1b73ᡵᵷ", num),
						8
					},
					{
						ClipboardData.b("\u1a71ᵳትᱷόቻ", num),
						9
					}
				};
				num2 = 0;
				continue;
			case 3:
				num2 = 1;
				continue;
			case 4:
				goto IL_0200;
			case 5:
			{
				int num3;
				if (spr᧓.\u17CB.TryGetValue(text, out num3))
				{
					num2 = 9;
					continue;
				}
				return BorderStyle.None;
			}
			case 6:
				num2 = 4;
				continue;
			case 7:
			{
				int num3;
				switch (num3)
				{
				case 0:
					return BorderStyle.DashLargeGap;
				case 1:
					return BorderStyle.Dot;
				case 2:
					return BorderStyle.Double;
				case 3:
					return BorderStyle.Engrave3D;
				case 4:
					return BorderStyle.Inset;
				case 5:
					return BorderStyle.Outset;
				case 6:
					return BorderStyle.Emboss3D;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0184;
					default:
						goto IL_01E0;
					}
					break;
				case 8:
				case 9:
					return BorderStyle.None;
				default:
					num2 = 6;
					continue;
				}
				break;
			}
			case 9:
				goto IL_0184;
			}
			if ((text = A_0.ToLower()) != null)
			{
				num2 = 3;
				continue;
			}
			return BorderStyle.None;
			IL_0060:
			num2 = 5;
			continue;
			IL_0184:
			num2 = 7;
		}
		return BorderStyle.Inset;
		IL_01E0:
		if (false)
		{
		}
		return BorderStyle.Single;
		IL_0200:
		if (true)
		{
		}
		return BorderStyle.None;
	}

	// Token: 0x06003549 RID: 13641 RVA: 0x0031AA98 File Offset: 0x00319A98
	private void ᜀ(bool A_0)
	{
		if (true)
		{
		}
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
					break;
				default:
					if (false)
					{
					}
					this.ᜍ.Pop();
					num = 1;
					continue;
				}
				break;
			case 1:
				return;
			}
			IL_0024:
			if (A_0)
			{
				num = 0;
				continue;
			}
			break;
			goto IL_0024;
		}
	}

	// Token: 0x0600354A RID: 13642 RVA: 0x0031AB14 File Offset: 0x00319B14
	private void ᜄ(XmlNode A_0)
	{
		int num = 8;
		int num2 = 3;
		ParagraphFormat format;
		for (;;)
		{
			string text;
			switch (num2)
			{
			case 0:
				num2 = 21;
				continue;
			case 1:
				if (this.\u171D == HorizontalAlignment.Center)
				{
					num2 = 9;
					continue;
				}
				num2 = 20;
				continue;
			case 2:
				num2 = 12;
				continue;
			case 4:
				num2 = 16;
				continue;
			case 5:
				if (!(text == ClipboardData.b("൭ᕯᱱs፵\u0a77", num)))
				{
					num2 = 18;
					continue;
				}
				goto IL_0293;
			case 6:
				if (text != string.Empty)
				{
					num2 = 0;
					continue;
				}
				goto IL_0089;
			case 7:
				num2 = 5;
				continue;
			case 8:
				if (this.\u1712.IsInCell)
				{
					num2 = 4;
					continue;
				}
				return;
			case 9:
				goto IL_0293;
			case 10:
				goto IL_01D5;
			case 11:
				return;
			case 12:
				if (this.\u171D == HorizontalAlignment.Right)
				{
					num2 = 14;
					continue;
				}
				return;
			case 13:
				if (this.\u171D != HorizontalAlignment.Left)
				{
					num2 = 17;
					continue;
				}
				return;
			case 14:
				goto IL_00D3;
			case 15:
				this.\u1712.Format.HorizontalAlignment = this.\u171E;
				num2 = 19;
				continue;
			case 16:
				if (this.\u171E != HorizontalAlignment.Left)
				{
					num2 = 15;
					continue;
				}
				goto IL_0243;
			case 17:
				if (true)
				{
				}
				this.\u1712.Format.HorizontalAlignment = this.\u171D;
				num2 = 10;
				continue;
			case 18:
				num2 = 1;
				continue;
			case 19:
				goto IL_0243;
			case 20:
				if (!(text == ClipboardData.b("ᱭ\u196fᕱᱳɵ", num)))
				{
					num2 = 2;
					continue;
				}
				goto IL_0266;
			case 21:
				if (A_0.Name.ToLower() != ClipboardData.b("\u1a6dᅯ\u1071ᡳ፵", num))
				{
					goto IL_0103;
				}
				goto IL_0089;
			}
			if (this.\u1712 == null)
			{
				num2 = 11;
				continue;
			}
			format = this.\u1712.Format;
			text = this.ᜀ(A_0, ClipboardData.b("\u0f6dᱯ\u1b71፳ᡵ", num));
			num2 = 6;
			continue;
			IL_0089:
			num2 = 8;
			continue;
			IL_0103:
			num2 = 7;
			continue;
			IL_0293:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0103;
			default:
				goto IL_02A9;
			}
			IL_0243:
			num2 = 13;
		}
		return;
		IL_00D3:
		goto IL_0266;
		IL_01D5:
		return;
		IL_0266:
		format.HorizontalAlignment = HorizontalAlignment.Right;
		return;
		IL_02A9:
		if (false)
		{
		}
		format.HorizontalAlignment = HorizontalAlignment.Center;
	}

	// Token: 0x0600354B RID: 13643 RVA: 0x0031ADD8 File Offset: 0x00319DD8
	private spr\u1DE8.ᜂ ᜁ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 3;
				continue;
			case 2:
				goto IL_0066;
			case 3:
				goto IL_0088;
			}
			IL_0020:
			if (this.ᜍ.Count <= 0)
			{
				num = 0;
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
				num = 2;
				continue;
			}
			goto IL_0020;
		}
		IL_0066:
		if (true)
		{
		}
		spr\u1DE8.ᜂ ᜂ = this.ᜍ.Peek().ᜈ();
		goto IL_008F;
		IL_0088:
		ᜂ = new spr\u1DE8.ᜂ();
		IL_008F:
		spr\u1DE8.ᜂ ᜂ2 = ᜂ;
		this.ᜍ.Push(ᜂ2);
		return ᜂ2;
	}

	// Token: 0x0600354C RID: 13644 RVA: 0x0031AE84 File Offset: 0x00319E84
	private string ᜀ(XmlNode A_0, string A_1)
	{
		XmlAttribute xmlAttribute;
		for (;;)
		{
			if (true)
			{
			}
			A_1 = A_1.ToLower();
			xmlAttribute = null;
			int num = 0;
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00B1;
				case 1:
					if (xmlAttribute.LocalName.ToLower() == A_1)
					{
						goto IL_00A4;
					}
					num++;
					num2 = 0;
					continue;
				case 2:
					goto IL_00D5;
				case 3:
					if (num >= A_0.Attributes.Count)
					{
						num2 = 2;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A4;
					default:
						if (false)
						{
						}
						xmlAttribute = A_0.Attributes[num];
						num2 = 1;
						continue;
					}
					break;
				case 4:
					goto IL_00B1;
				case 5:
					goto IL_00AF;
				}
				break;
				IL_00A4:
				num2 = 5;
				continue;
				IL_00B1:
				num2 = 3;
			}
		}
		IL_00AF:
		return xmlAttribute.Value;
		IL_00D5:
		return string.Empty;
	}

	// Token: 0x0600354D RID: 13645 RVA: 0x0031AF70 File Offset: 0x00319F70
	private double ᜀ(string A_0, float A_1)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 16;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_0.EndsWith(ClipboardData.b("hժ", num)))
					{
						num2 = 28;
						continue;
					}
					num2 = 11;
					continue;
				case 1:
					if (A_0.EndsWith(ClipboardData.b("䱨", num)))
					{
						num2 = 10;
						continue;
					}
					num2 = 13;
					continue;
				case 2:
					if (true)
					{
					}
					num2 = 25;
					continue;
				case 3:
					if (A_0.EndsWith(ClipboardData.b("౨፪", num)))
					{
						num2 = 23;
						continue;
					}
					num2 = 29;
					continue;
				case 4:
					goto IL_032D;
				case 5:
					spr᧓.\u17CC = new Dictionary<string, int>(10)
					{
						{
							ClipboardData.b("ᅨ፪䁬ᱮᱰቲᥴ᭶", num),
							0
						},
						{
							ClipboardData.b("ᅨ䙪Ṭɮၰὲᥴ", num),
							1
						},
						{
							ClipboardData.b("\u1a68٪౬\u036eᵰ", num),
							2
						},
						{
							ClipboardData.b("Ѩ\u0e6a६ٮѰṲ", num),
							3
						},
						{
							ClipboardData.b("ը੪Ὤ\u086eᑰ", num),
							4
						},
						{
							ClipboardData.b("ᅨ䙪Ŭ\u0e6eͰᑲ\u1074", num),
							5
						},
						{
							ClipboardData.b("ᅨ፪䁬\u036eၰŲቴቶ", num),
							6
						},
						{
							ClipboardData.b("\u1a68٪౬\u036eᵰᙲݴ", num),
							7
						},
						{
							ClipboardData.b("୨ɪ੬\u086eᑰŲ", num),
							8
						},
						{
							ClipboardData.b("ը੪Ὤ\u086eᑰŲ", num),
							9
						}
					};
					num2 = 30;
					continue;
				case 6:
					goto IL_0634;
				case 7:
					if (A_0 != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_0564;
				case 8:
					if (A_0.EndsWith(ClipboardData.b("Ѩ٪", num)))
					{
						num2 = 26;
						continue;
					}
					num2 = 22;
					continue;
				case 9:
					goto IL_0514;
				case 10:
					goto IL_0595;
				case 11:
					if (A_0.EndsWith(ClipboardData.b("੨٪", num)))
					{
						num2 = 18;
						continue;
					}
					num2 = 8;
					continue;
				case 12:
					goto IL_01AC;
				case 13:
					if (A_0.EndsWith(ClipboardData.b("౨٪", num)))
					{
						num2 = 17;
						continue;
					}
					num2 = 3;
					continue;
				case 14:
					A_1 = 3f;
					num2 = 9;
					continue;
				case 15:
				{
					int num3;
					if (spr᧓.\u17CC.TryGetValue(A_0, out num3))
					{
						num2 = 19;
						continue;
					}
					goto IL_0564;
				}
				case 17:
					goto IL_010C;
				case 18:
					goto IL_04D2;
				case 19:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02F0;
					default:
						if (false)
						{
						}
						num2 = 27;
						continue;
					}
					break;
				case 20:
					if (A_0.EndsWith(ClipboardData.b("ᥨ፪", num)))
					{
						num2 = 6;
						continue;
					}
					goto IL_0662;
				case 21:
					goto IL_0564;
				case 22:
					if (A_0.EndsWith(ClipboardData.b("ᥨࡪ", num)))
					{
						num2 = 4;
						continue;
					}
					num2 = 20;
					continue;
				case 23:
					goto IL_03A0;
				case 24:
					goto IL_02F0;
				case 25:
					if (spr᧓.\u17CC == null)
					{
						num2 = 5;
						continue;
					}
					goto IL_014A;
				case 26:
					goto IL_05CB;
				case 27:
				{
					int num3;
					switch (num3)
					{
					case 0:
						goto IL_0111;
					case 1:
						goto IL_01FF;
					case 2:
						goto IL_04E1;
					case 3:
						goto IL_02F2;
					case 4:
						goto IL_03A5;
					case 5:
						goto IL_04D7;
					case 6:
						goto IL_025B;
					case 7:
						goto IL_035B;
					case 8:
						goto IL_0365;
					case 9:
						goto IL_04EB;
					default:
						num2 = 24;
						continue;
					}
					break;
				}
				case 28:
					goto IL_0601;
				case 29:
					if (A_0.EndsWith(ClipboardData.b("ᥨὪ", num)))
					{
						num2 = 12;
						continue;
					}
					num2 = 0;
					continue;
				case 30:
					goto IL_014A;
				}
				if (A_1 < 0f)
				{
					num2 = 14;
					continue;
				}
				goto IL_0514;
				IL_014A:
				num2 = 15;
				continue;
				IL_02F0:
				num2 = 21;
				continue;
				IL_0514:
				num2 = 7;
				continue;
				IL_0564:
				num2 = 1;
			}
			IL_010C:
			return (double)(A_1 * this.ᜁ(A_0, ClipboardData.b("౨٪", num)));
			IL_0111:
			return 7.5;
			IL_01AC:
			return (double)this.ᜁ(A_0, ClipboardData.b("ᥨὪ", num));
			IL_01FF:
			return 10.0;
			IL_025B:
			return 36.0;
			IL_02F2:
			return 13.5;
			IL_032D:
			Font font = new Font("", this.ᜁ(A_0, ClipboardData.b("ᥨࡪ", num)) * 12f, GraphicsUnit.Point);
			return (double)font.SizeInPoints;
			IL_035B:
			return 10.0;
			IL_0365:
			return 12.0;
			IL_03A0:
			return (double)(A_1 / 2f * this.ᜁ(A_0, ClipboardData.b("౨፪", num)));
			IL_03A5:
			return 18.0;
			IL_04D2:
			font = new Font("", this.ᜁ(A_0, ClipboardData.b("੨٪", num)) / 10f, GraphicsUnit.Millimeter);
			return (double)font.SizeInPoints;
			IL_04D7:
			return 24.0;
			IL_04E1:
			return 12.0;
			IL_04EB:
			return 13.5;
			IL_0595:
			return (double)(A_1 * this.ᜁ(A_0, ClipboardData.b("䱨", num)) / 100f);
			IL_05CB:
			font = new Font("", this.ᜁ(A_0, ClipboardData.b("Ѩ٪", num)), GraphicsUnit.Millimeter);
			return (double)font.SizeInPoints;
			IL_0601:
			font = new Font("", this.ᜁ(A_0, ClipboardData.b("hժ", num)), GraphicsUnit.Inch);
			return (double)font.SizeInPoints;
			IL_0634:
			font = new Font("", this.ᜁ(A_0, ClipboardData.b("ᥨ፪", num)), GraphicsUnit.Pixel);
			return (double)font.SizeInPoints;
			IL_0662:
			float num4 = float.Parse(A_0, CultureInfo.InvariantCulture);
			font = new Font("", num4, GraphicsUnit.Pixel);
			return (double)font.SizeInPoints;
		}
		}
	}

	// Token: 0x0600354E RID: 13646 RVA: 0x0031B600 File Offset: 0x0031A600
	private HorizontalAlignment ᜀ(string A_0, HorizontalAlignment A_1)
	{
		int num = 17;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				num2 = 5;
				continue;
			case 2:
				if (!(A_0 == ClipboardData.b("᭶ᱸᵺॼ", num)))
				{
					num2 = 7;
					continue;
				}
				return HorizontalAlignment.Left;
			case 3:
				num2 = 2;
				continue;
			case 4:
				if (!(A_0 == ClipboardData.b("ᵶ౸ࡺॼᙾ\ue780廒", num)))
				{
					num2 = 3;
					continue;
				}
				return HorizontalAlignment.Justify;
			case 5:
				if (!(A_0 == ClipboardData.b("ᑶᱸᕺॼ\u1a7e\uf380", num)))
				{
					num2 = 6;
					continue;
				}
				return HorizontalAlignment.Center;
			case 6:
				if (true)
				{
				}
				num2 = 4;
				continue;
			case 7:
				num2 = 8;
				continue;
			case 8:
				goto IL_00FE;
			case 9:
				goto IL_0087;
			case 10:
				num2 = 9;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00FE:
				if (A_0 == ClipboardData.b("նၸᱺᕼ\u0b7e", num))
				{
					return HorizontalAlignment.Right;
				}
				num2 = 10;
				break;
			default:
				if (false)
				{
				}
				if (A_0 == null)
				{
					return A_1;
				}
				num2 = 1;
				break;
			}
		}
		return HorizontalAlignment.Justify;
		IL_0087:
		return A_1;
	}

	// Token: 0x0600354F RID: 13647 RVA: 0x0031B764 File Offset: 0x0031A764
	private float ᜁ(string A_0, string A_1)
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
		A_0 = A_0.Substring(0, A_0.IndexOf(A_1));
		return float.Parse(A_0, CultureInfo.InvariantCulture);
	}

	// Token: 0x06003550 RID: 13648 RVA: 0x0031B7BC File Offset: 0x0031A7BC
	private void ᜀ(object A_0, ValidationEventArgs A_1)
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
		throw new NotSupportedException(A_1.Message, A_1.Exception);
	}

	// Token: 0x06003551 RID: 13649 RVA: 0x0031B808 File Offset: 0x0031A808
	private void ᜂ(ListPatternType A_0, XmlNode A_1)
	{
		int num = 2;
		int num2 = 8;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00A7;
			case 1:
				goto IL_0183;
			case 2:
				goto IL_0143;
			case 3:
				if (this.ᜉ() != null)
				{
					num2 = 6;
					continue;
				}
				goto IL_01B6;
			case 4:
				goto IL_0059;
			case 5:
			{
				this.ᜊ().Pop();
				ListStyle listStyle = this.ᜀ(A_0, A_1);
				this.ᜊ().Push(listStyle);
				num2 = 0;
				continue;
			}
			case 6:
				num2 = 7;
				continue;
			case 7:
				if (string.IsNullOrEmpty(this.ᜉ().Name))
				{
					goto IL_01B6;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0143;
				default:
					if (false)
					{
					}
					num2 = 2;
					continue;
				}
				break;
			case 9:
				if (this.\u1712.Document.ListStyles.FindByName(this.ᜉ().Name) != null)
				{
					num2 = 1;
					continue;
				}
				goto IL_01B6;
			case 10:
				if (!string.IsNullOrEmpty(this.ᜀ(A_1, ClipboardData.b("㹧⭩\u206b㭭㕯", num))))
				{
					num2 = 5;
					continue;
				}
				goto IL_00A7;
			}
			if (this.ᜂ(A_1))
			{
				num2 = 4;
				continue;
			}
			num2 = 10;
			continue;
			IL_00A7:
			num2 = 3;
			continue;
			IL_0143:
			if (true)
			{
			}
			num2 = 9;
		}
		IL_0059:
		this.ᜁ(A_0, A_1);
		return;
		IL_0183:
		this.\u1712.ListFormat.ApplyStyle(this.ᜉ().Name);
		this.\u1712.ListFormat.ListLevelNumber = this.\u1717;
		return;
		IL_01B6:
		this.ᜁ(A_0, A_1);
	}

	// Token: 0x06003552 RID: 13650 RVA: 0x0031B9D4 File Offset: 0x0031A9D4
	private void ᜁ(ListPatternType A_0, XmlNode A_1)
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
		this.\u1717++;
		ListStyle listStyle = this.ᜀ(A_0, A_1);
		this.\u1712.ListFormat.ApplyStyle(listStyle.Name);
		this.\u1712.ListFormat.ListLevelNumber = this.\u1717;
		this.\u1712.ListFormat.IsRestartNumbering = true;
		this.ᜊ().Push(listStyle);
	}

	// Token: 0x06003553 RID: 13651 RVA: 0x0031BA70 File Offset: 0x0031AA70
	private ListStyle ᜀ(ListPatternType A_0, XmlNode A_1)
	{
		int num = 6;
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0052:
				int num2;
				ListStyle listStyle;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_01FB:
					num2 = 0;
					break;
				default:
					if (false)
					{
					}
					listStyle = null;
					num2 = 9;
					break;
				}
				string text3;
				for (;;)
				{
					ListLevel listLevel;
					string text;
					string text2;
					switch (num2)
					{
					case 0:
						goto IL_0209;
					case 1:
						goto IL_00B2;
					case 2:
						try
						{
							listLevel.StartAt = Convert.ToInt32(text);
							return listStyle;
						}
						catch
						{
							listLevel.StartAt = this.ᜀ(text, this.ᜀ(A_1.ParentNode, ClipboardData.b("㡫㝭\u206f㝱", num)));
							return listStyle;
						}
						goto IL_00F2;
					case 3:
						if (!string.IsNullOrEmpty(text2))
						{
							num2 = 1;
							continue;
						}
						return listStyle;
					case 4:
						if (A_0 == ListPatternType.Bullet)
						{
							if (true)
							{
							}
							num2 = 7;
							continue;
						}
						text3 = ClipboardData.b("≫\u1b6dᵯ\u1071ᅳѵᵷṹ⍻", num) + this.\u1712.Document.ListStyles.Count.ToString();
						listStyle = this.\u1712.Document.AddListStyle(ListType.Numbered, text3);
						num2 = 5;
						continue;
					case 5:
						goto IL_0209;
					case 6:
						if (!string.IsNullOrEmpty(text))
						{
							num2 = 2;
							continue;
						}
						num2 = 3;
						continue;
					case 7:
						goto IL_0117;
					case 8:
						goto IL_008C;
					case 9:
						if (this.ᜬ != null)
						{
							num2 = 8;
							continue;
						}
						goto IL_00F2;
					}
					goto IL_0052;
					IL_00F2:
					num2 = 4;
					continue;
					IL_0209:
					listLevel = listStyle.Levels[this.\u1717];
					listLevel.PatternType = A_0;
					listLevel.TabSpaceAfter = 10f;
					listLevel.FollowCharacter = FollowCharacterType.Tab;
					text = this.ᜀ(A_1, ClipboardData.b("㩫⽭㱯❱ㅳ", num));
					text2 = this.ᜀ(A_1.ParentNode, ClipboardData.b("㽫㩭ㅯⁱ\u2073", num));
					num2 = 6;
				}
				IL_0117:
				text3 = ClipboardData.b("\u2e6b\u1b6dᱯṱᅳɵᵷṹ⍻", num) + this.\u1712.Document.ListStyles.Count.ToString();
				listStyle = this.\u1712.Document.AddListStyle(ListType.Bulleted, text3);
				goto IL_01FB;
			}
			IL_008C:
			goto IL_015C;
			IL_00B2:
			try
			{
				ListLevel listLevel;
				string text2;
				listLevel.StartAt = Convert.ToInt32(text2);
				ListStyle listStyle;
				return listStyle;
			}
			catch
			{
				ListLevel listLevel;
				string text2;
				listLevel.StartAt = this.ᜀ(text2, this.ᜀ(A_1.ParentNode, ClipboardData.b("㡫㝭\u206f㝱", num)));
				ListStyle listStyle;
				return listStyle;
			}
			IL_015C:
			return this.ᜬ;
		}
	}

	// Token: 0x06003554 RID: 13652 RVA: 0x0031BD28 File Offset: 0x0031AD28
	private int ᜀ(string A_0, string A_1)
	{
		int num = 14;
		int num2 = 10;
		byte b;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0107;
			case 1:
				num2 = 9;
				continue;
			case 2:
				if (A_1 == ClipboardData.b("㵳", num))
				{
					num2 = 4;
					continue;
				}
				b = (byte)A_0.ToCharArray()[0];
				num2 = 3;
				continue;
			case 3:
				if (b >= 65)
				{
					num2 = 11;
					continue;
				}
				goto IL_0085;
			case 4:
				goto IL_00E0;
			case 5:
				goto IL_0127;
			case 6:
				goto IL_0083;
			case 7:
				if (b <= 90)
				{
					num2 = 5;
					continue;
				}
				goto IL_0085;
			case 8:
				if (b >= 97)
				{
					num2 = 1;
					continue;
				}
				return 1;
			case 9:
				if (b <= 122)
				{
					num2 = 0;
					continue;
				}
				return 1;
			case 11:
				num2 = 7;
				continue;
			}
			if (A_1 == ClipboardData.b("ᵳ", num))
			{
				break;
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
				num2 = 6;
				continue;
			}
			IL_0083:
			num2 = 2;
			continue;
			IL_0085:
			num2 = 8;
		}
		IL_00A7:
		return this.ᜀ(A_0);
		IL_00E0:
		goto IL_00A7;
		IL_0107:
		return (int)(b - 96);
		IL_0127:
		if (true)
		{
		}
		return (int)(b - 64);
	}

	// Token: 0x06003555 RID: 13653 RVA: 0x0031BE94 File Offset: 0x0031AE94
	private bool ᜃ(XmlNode A_0)
	{
		int num = 14;
		for (;;)
		{
			if (true)
			{
			}
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return true;
				case 1:
					if (A_0.NextSibling.Name == ClipboardData.b("坳ŵၷ፹ࡻ᭽\uf37f\uf281\ue583\ue585\ued87", num))
					{
						num2 = 3;
						continue;
					}
					return false;
				case 2:
					goto IL_007D;
				case 3:
					A_0 = A_0.NextSibling;
					num2 = 2;
					continue;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return true;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				}
				if (A_0.NextSibling == null)
				{
					num2 = 0;
				}
				else
				{
					num2 = 1;
				}
			}
			IL_007D:;
		}
		return true;
	}

	// Token: 0x06003556 RID: 13654 RVA: 0x0031BF58 File Offset: 0x0031AF58
	private bool ᜂ(XmlNode A_0)
	{
		int num = 2;
		for (;;)
		{
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return true;
				case 1:
					A_0 = A_0.PreviousSibling;
					num2 = 2;
					continue;
				case 2:
					goto IL_007D;
				case 3:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return true;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 4:
					if (A_0.PreviousSibling.Name == ClipboardData.b("䭧ᵩѫݭѯ\u1771ݳٵ\u1977\u1979\u197b", num))
					{
						num2 = 1;
						continue;
					}
					return false;
				}
				if (A_0.PreviousSibling == null)
				{
					num2 = 0;
				}
				else
				{
					num2 = 4;
				}
			}
			IL_007D:;
		}
		return true;
	}

	// Token: 0x06003557 RID: 13655 RVA: 0x0031C01C File Offset: 0x0031B01C
	private bool ᜁ(XmlNode A_0)
	{
		int num = 10;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 3;
				continue;
			case 1:
				if (A_0.ParentNode.ParentNode != null)
				{
					num2 = 2;
					continue;
				}
				goto IL_01B8;
			case 2:
				num2 = 11;
				continue;
			case 3:
				goto IL_013E;
			case 4:
				if (!(A_0.ParentNode.Name.ToUpper() == ClipboardData.b("㽯㹱", num)))
				{
					num2 = 0;
					continue;
				}
				goto IL_00BF;
			case 6:
				num2 = 4;
				continue;
			case 7:
				if (!(A_0.ParentNode.ParentNode.Name.ToUpper() == ClipboardData.b("㡯♱㥳㩵", num)))
				{
					goto IL_01B8;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_013E;
				default:
					if (false)
					{
					}
					num2 = 10;
					continue;
				}
				break;
			case 8:
				num2 = 7;
				continue;
			case 9:
				goto IL_00BF;
			case 10:
				return false;
			case 11:
				if (!(A_0.ParentNode.ParentNode.Name.ToUpper() == ClipboardData.b("㉯㵱び⽵", num)))
				{
					num2 = 8;
					continue;
				}
				return false;
			}
			if (A_0.ParentNode != null)
			{
				num2 = 6;
				continue;
			}
			goto IL_01B8;
			IL_00BF:
			num2 = 1;
			continue;
			IL_013E:
			if (!(A_0.ParentNode.Name.ToUpper() == ClipboardData.b("╯㹱", num)))
			{
				goto IL_01B8;
			}
			num2 = 9;
		}
		return false;
		IL_01B8:
		if (true)
		{
		}
		return true;
	}

	// Token: 0x06003558 RID: 13656 RVA: 0x0031C1EC File Offset: 0x0031B1EC
	private void ᜀ(XmlNode A_0)
	{
		int num = 13;
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u1DE8.ᜀ ᜀ = new spr\u1DE8.ᜀ(null);
				spr\u1DE8.ᜁ ᜁ = new spr\u1DE8.ᜁ();
				ᜁ.ᜁ(new Dictionary<int, ArrayList>());
				this.ᜩ.ᜀ().Push(ᜁ.ᜁ());
				this.\u1713 = new Table(this.ᜏ.Document, false);
				int num2 = 19;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_010F;
					case 1:
						num2 = 5;
						continue;
					case 2:
						if (A_0.ParentNode.Name == ClipboardData.b("ݲᅴ", num))
						{
							num2 = 12;
							continue;
						}
						this.\u171C = 0f;
						num2 = 8;
						continue;
					case 3:
					{
						Paragraph paragraph = new Paragraph(this.ᜏ.Document);
						paragraph.BreakCharacterFormat.Hidden = true;
						this.ᜏ.Add(paragraph);
						num2 = 7;
						continue;
					}
					case 4:
						goto IL_03C6;
					case 5:
						this.\u1713.TableFormat.HorizontalAlignment = RowAlignment.Left;
						num2 = 0;
						continue;
					case 6:
						if (this.ᜤ != null)
						{
							num2 = 18;
							continue;
						}
						goto IL_010F;
					case 7:
						goto IL_01AB;
					case 8:
						goto IL_0306;
					case 9:
					{
						HorizontalAlignment horizontalAlignment;
						switch (horizontalAlignment)
						{
						case HorizontalAlignment.Center:
							this.\u1713.TableFormat.HorizontalAlignment = RowAlignment.Center;
							num2 = 10;
							continue;
						case HorizontalAlignment.Right:
							this.\u1713.TableFormat.HorizontalAlignment = RowAlignment.Right;
							num2 = 17;
							continue;
						default:
							num2 = 1;
							continue;
						}
						break;
					}
					case 10:
						goto IL_010F;
					case 11:
						goto IL_0306;
					case 12:
						this.\u171C = this.\u1713.Width;
						num2 = 11;
						continue;
					case 13:
						num2 = 6;
						continue;
					case 14:
						goto IL_02B0;
					case 15:
						if (this.ᜥ)
						{
							num2 = 13;
							continue;
						}
						goto IL_010F;
					case 16:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03C6;
						default:
							if (false)
							{
							}
							num2 = 4;
							continue;
						}
						break;
					case 17:
						goto IL_010F;
					case 18:
					{
						this.\u1713.TableFormat.BackColor = this.ᜤ.ᜍ();
						this.\u1713.IndentFromLeft = this.ᜤ.ᜎ();
						HorizontalAlignment horizontalAlignment = this.ᜤ.ᜌ();
						num2 = 9;
						continue;
					}
					case 19:
						if (true)
						{
						}
						if (this.ᜏ.Count > 0)
						{
							num2 = 16;
							continue;
						}
						goto IL_01AB;
					case 20:
						this.\u1713.Rows.Add(this.\u1713.Rows[this.ᜣ]);
						this.ᜣ = -1;
						num2 = 14;
						continue;
					case 21:
						if (this.ᜣ != -1)
						{
							num2 = 20;
							continue;
						}
						goto IL_03FF;
					}
					break;
					IL_010F:
					this.ᜀ(A_0, ᜁ, ᜀ);
					this.ᜁ(A_0, ᜁ, ᜀ);
					BodyRegionCollection bodyRegionCollection;
					this.ᜏ = bodyRegionCollection;
					ᜁ.ᜀ(this.ᜏ.LastItem as Table, this.ᜩ.ᜀ());
					num2 = 2;
					continue;
					IL_01AB:
					this.ᜏ.Add(this.\u1713);
					this.\u1713.TableFormat.IsAutoResized = true;
					bodyRegionCollection = this.ᜏ;
					num2 = 15;
					continue;
					IL_03C6:
					if (this.ᜏ.LastItem.DocumentObjectType == DocumentObjectType.Table)
					{
						num2 = 3;
						continue;
					}
					goto IL_01AB;
					IL_0306:
					num2 = 21;
				}
			}
			IL_02B0:
			IL_03FF:
			this.\u1714 = null;
			return;
		}
	}

	// Token: 0x06003559 RID: 13657 RVA: 0x0031C600 File Offset: 0x0031B600
	private void ᜁ(XmlNode A_0, spr\u1DE8.ᜁ A_1, spr\u1DE8.ᜀ A_2)
	{
		int num = 9;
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
			switch (0)
			{
			default:
			{
				this.\u1714 = null;
				int num2 = -1;
				IEnumerator enumerator = A_0.ChildNodes.GetEnumerator();
				try
				{
					int num3 = 5;
					for (;;)
					{
						XmlNode xmlNode;
						TableRow tableRow;
						int num5;
						switch (num3)
						{
						case 0:
							if (xmlNode.Name == ClipboardData.b("\u1b6eᝰᱲ\u1a74Ͷ", num))
							{
								num3 = 24;
								continue;
							}
							num3 = 18;
							continue;
						case 1:
							if (xmlNode.ParentNode.Name == ClipboardData.b("\u1b6eᥰᙲᑴ፶", num))
							{
								num3 = 12;
								continue;
							}
							num3 = 36;
							continue;
						case 2:
							if (!enumerator.MoveNext())
							{
								num3 = 8;
								continue;
							}
							xmlNode = (XmlNode)enumerator.Current;
							num3 = 28;
							continue;
						case 3:
							this.\u1714 = new List<Dictionary<string, string>>();
							num3 = 31;
							continue;
						case 4:
							if (tableRow == this.\u1713.FirstRow)
							{
								num3 = 26;
								continue;
							}
							goto IL_019A;
						case 6:
							try
							{
								num3 = 5;
								for (;;)
								{
									XmlAttribute xmlAttribute;
									string text;
									switch (num3)
									{
									case 0:
										goto IL_02D3;
									case 1:
									{
										IEnumerator enumerator2;
										if (!enumerator2.MoveNext())
										{
											num3 = 3;
											continue;
										}
										xmlAttribute = (XmlAttribute)enumerator2.Current;
										text = xmlAttribute.Name.ToLower();
										num3 = 7;
										continue;
									}
									case 3:
										num3 = 4;
										continue;
									case 4:
										goto IL_02FF;
									case 6:
									{
										int num4 = int.Parse(xmlAttribute.Value);
										num3 = 0;
										continue;
									}
									case 7:
										if (text == ClipboardData.b("ᱮŰቲ᭴", num))
										{
											num3 = 6;
											continue;
										}
										goto IL_02D3;
									}
									IL_0266:
									num3 = 1;
									continue;
									goto IL_0266;
									IL_02D3:
									Dictionary<string, string> dictionary;
									dictionary[text] = xmlAttribute.Value;
									num3 = 2;
								}
								IL_02FF:
								goto IL_095F;
							}
							finally
							{
								for (;;)
								{
									IEnumerator enumerator2;
									IDisposable disposable = enumerator2 as IDisposable;
									num3 = 2;
									for (;;)
									{
										switch (num3)
										{
										case 0:
											goto IL_034A;
										case 1:
											disposable.Dispose();
											num3 = 0;
											continue;
										case 2:
											if (disposable != null)
											{
												num3 = 1;
												continue;
											}
											goto IL_034C;
										}
										break;
									}
								}
								IL_034A:
								IL_034C:;
							}
							goto Block_6;
							IL_095F:
							num3 = 25;
							continue;
						case 8:
							num3 = 10;
							continue;
						case 9:
							num3 = 19;
							continue;
						case 10:
							goto IL_0C00;
						case 11:
							goto IL_0A00;
						case 12:
							tableRow.IsHeader = true;
							num3 = 27;
							continue;
						case 13:
							goto IL_034D;
						case 15:
							num3 = 20;
							continue;
						case 16:
							goto IL_019A;
						case 17:
							num3 = 7;
							continue;
						case 18:
							if (xmlNode.Name.ToLower() == ClipboardData.b("౮Ṱὲ", num))
							{
								num3 = 32;
								continue;
							}
							num3 = 21;
							continue;
						case 19:
							if (!(xmlNode.Name == ClipboardData.b("\u1b6e፰ᱲᅴ\u0e76", num)))
							{
								num3 = 15;
								continue;
							}
							goto IL_0945;
						case 20:
							if (!(xmlNode.Name == ClipboardData.b("\u1b6eᥰᙲᑴ፶", num)))
							{
								num3 = 23;
								continue;
							}
							goto IL_0945;
						case 21:
							if (xmlNode.Name.ToLower() != ClipboardData.b("\u1b6eͰ", num))
							{
								num3 = 22;
								continue;
							}
							tableRow = this.\u1713.AddRow(true, false);
							num2++;
							num3 = 4;
							continue;
						case 22:
							goto IL_0215;
						case 23:
							num3 = 0;
							continue;
						case 24:
							goto IL_0945;
						case 25:
							if (this.\u1714 == null)
							{
								num3 = 3;
								continue;
							}
							goto IL_08BA;
						case 26:
							tableRow.RowFormat.ᜃ(this.\u1713.TableFormat);
							num3 = 16;
							continue;
						case 27:
							goto IL_0987;
						case 28:
							if (xmlNode.NodeType != XmlNodeType.Whitespace)
							{
								num3 = 9;
								continue;
							}
							break;
						case 29:
							goto IL_0987;
						case 30:
							goto IL_0A00;
						case 31:
							goto IL_08BA;
						case 32:
						{
							int num4 = 1;
							Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase);
							IEnumerator enumerator2 = xmlNode.Attributes.GetEnumerator();
							num3 = 6;
							continue;
						}
						case 33:
						{
							int num4;
							if (num5 >= num4)
							{
								num3 = 17;
								continue;
							}
							Dictionary<string, string> dictionary;
							this.\u1714.Add(dictionary);
							num5++;
							num3 = 11;
							continue;
						}
						case 34:
							this.ᜣ = this.\u1713.Rows.Count - 1;
							num3 = 29;
							continue;
						case 36:
							if (xmlNode.ParentNode.Name == ClipboardData.b("\u1b6eᝰᱲ\u1a74Ͷ", num))
							{
								num3 = 34;
								continue;
							}
							goto IL_0987;
						}
						goto IL_0106;
						IL_019A:
						num3 = 1;
						continue;
						IL_0891:
						num3 = 2;
						continue;
						Block_6:
						IEnumerator enumerator3;
						try
						{
							IL_034D:
							num3 = 29;
							for (;;)
							{
								XmlNode xmlNode2;
								bool flag;
								int num6;
								TableCell tableCell;
								switch (num3)
								{
								case 1:
									if (xmlNode2.Name.ToLower() != ClipboardData.b("\u1b6eᕰ", num))
									{
										num3 = 14;
										continue;
									}
									goto IL_061D;
								case 2:
									num3 = 11;
									continue;
								case 3:
									num3 = 1;
									continue;
								case 4:
									goto IL_068F;
								case 5:
									goto IL_0701;
								case 6:
									num3 = 25;
									continue;
								case 7:
									if (xmlNode2.Name.ToLower() != ClipboardData.b("\u1b6eᥰ", num))
									{
										num3 = 23;
										continue;
									}
									goto IL_061D;
								case 8:
									num3 = 15;
									continue;
								case 9:
									goto IL_0782;
								case 10:
									goto IL_05F3;
								case 11:
									goto IL_0843;
								case 12:
									goto IL_068F;
								case 13:
									if (flag)
									{
										num3 = 18;
										continue;
									}
									goto IL_05F3;
								case 14:
									num3 = 7;
									continue;
								case 15:
									if (xmlNode2.Name.ToLower() == ClipboardData.b("\u1b6eͰ", num))
									{
										num3 = 6;
										continue;
									}
									goto IL_07D1;
								case 16:
									if (this.ᜨ != null)
									{
										num3 = 21;
										continue;
									}
									goto IL_0782;
								case 17:
								{
									Table table = this.\u1713.LastCell.ChildObjects[this.\u1713.LastCell.ChildObjects.Count - 1] as Table;
									TableRow tableRow2 = table.AddRow(true, false);
									this.ᜀ(xmlNode2, tableRow2);
									this.ᜁ(xmlNode2, tableRow2);
									num3 = 22;
									continue;
								}
								case 18:
								{
									spr\u1DE8.ᜂ ᜂ = this.ᜁ();
									ᜂ.ᜀ(HorizontalAlignment.Center);
									this.\u171D = HorizontalAlignment.Center;
									ᜂ.ᜄ(true);
									num3 = 10;
									continue;
								}
								case 19:
									if (num6 >= xmlNode2.ChildNodes.Count)
									{
										num3 = 30;
										continue;
									}
									num3 = 26;
									continue;
								case 20:
									if (xmlNode2.NodeType != XmlNodeType.Whitespace)
									{
										num3 = 3;
										continue;
									}
									break;
								case 21:
									this.\u1712.ᜀ(this.ᜨ);
									num3 = 9;
									continue;
								case 22:
									goto IL_061D;
								case 23:
									num3 = 24;
									continue;
								case 24:
									if (this.\u1713.LastCell.ChildObjects[this.\u1713.LastCell.ChildObjects.Count - 1] is Table)
									{
										num3 = 8;
										continue;
									}
									goto IL_07D1;
								case 25:
									if (xmlNode2.ParentNode.Name.ToLower() == ClipboardData.b("\u1b6eͰ", num))
									{
										num3 = 17;
										continue;
									}
									goto IL_07D1;
								case 26:
									if (xmlNode2.ChildNodes.Item(num6).Name == ClipboardData.b("\u1b6eၰᅲᥴቶ", num))
									{
										num3 = 27;
										continue;
									}
									goto IL_0701;
								case 27:
									A_1.ᜁ.Add(this.\u171C);
									A_1.ᜂ(tableCell.Colspan);
									num3 = 5;
									continue;
								case 28:
									if (!enumerator3.MoveNext())
									{
										num3 = 2;
										continue;
									}
									xmlNode2 = (XmlNode)enumerator3.Current;
									num3 = 20;
									continue;
								case 30:
									this.ᜇ(A_0);
									this.ᜀ(flag);
									this.\u171D = HorizontalAlignment.Left;
									num3 = 0;
									continue;
								}
								goto IL_03DE;
								IL_05F3:
								this.ᜀ(xmlNode2.ChildNodes);
								this.ᜀ(this.ᜢ);
								num6 = 0;
								num3 = 12;
								continue;
								IL_061D:
								int num7 = A_1.ᜀ(num2);
								tableCell = tableRow.AddCell(false);
								tableCell.HTMLColIndex = num7;
								this.ᜢ = false;
								this.ᜏ = tableCell.Items;
								tableCell.CellFormat.IsAutoResized = true;
								this.\u1712 = tableCell.AddParagraph();
								num3 = 16;
								continue;
								IL_068F:
								num3 = 19;
								continue;
								IL_0701:
								num6++;
								num3 = 4;
								continue;
								IL_0718:
								num3 = 28;
								continue;
								IL_03DE:
								goto IL_0718;
								IL_0782:
								this.ᜀ(xmlNode2, tableCell, num2, A_1, A_2);
								flag = xmlNode2.Name.ToLower() == ClipboardData.b("\u1b6eᥰ", num);
								num3 = 13;
							}
							IL_07D1:
							throw new NotSupportedException(ClipboardData.b("❮հṲᥴ坶\u1a78ᑺ፼\u0b7e\ue080\uea82\ueb84\uf486ꦈ\ue58a\ue28cﮎ놐\ue492\uf094ﮖ\uf598ﶚ\uf29c\ued9e철슢톤펦첨쾪趬\udbae킰톲\ud9b4튶", num));
							IL_0843:
							goto IL_0B83;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable2 = enumerator3 as IDisposable;
								num3 = 1;
								for (;;)
								{
									switch (num3)
									{
									case 0:
										goto IL_088E;
									case 1:
										if (disposable2 != null)
										{
											num3 = 2;
											continue;
										}
										goto IL_0890;
									case 2:
										disposable2.Dispose();
										num3 = 0;
										continue;
									}
									break;
								}
							}
							IL_088E:
							IL_0890:;
						}
						goto IL_0891;
						IL_0B83:
						this.ᜀ(this.\u171B.Pop());
						A_1.ᜁ(this.ᜩ.ᜀ().Pop());
						A_1.ᜁ().Add(A_1.ᜁ().Count, A_1.ᜁ);
						this.ᜩ.ᜀ().Push(A_1.ᜁ());
						this.\u171E = HorizontalAlignment.Left;
						num3 = 14;
						continue;
						IL_0106:
						goto IL_0891;
						IL_08BA:
						num5 = 0;
						num3 = 30;
						continue;
						IL_0945:
						this.ᜁ(xmlNode, A_1, A_2);
						num3 = 35;
						continue;
						IL_0987:
						this.\u171B.Push(this.ᜌ().ᜈ());
						this.ᜀ(xmlNode, tableRow);
						A_1.ᜂ();
						enumerator3 = xmlNode.ChildNodes.GetEnumerator();
						num3 = 13;
						continue;
						IL_0A00:
						num3 = 33;
					}
					IL_0215:
					throw new NotSupportedException(ClipboardData.b("❮հṲᥴ坶\u1a78ᑺ፼\u0b7e\ue080\uea82\ueb84\uf486ꦈ\ue58a\ue28cﮎ놐\ue492\uf094ﮖ\uf598ﶚ\uf29c\ued9e철슢톤펦첨쾪趬\udbae킰톲\ud9b4튶", num));
					IL_0C00:;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable3 = enumerator as IDisposable;
						int num3 = 2;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								goto IL_0C48;
							case 1:
								disposable3.Dispose();
								num3 = 0;
								continue;
							case 2:
								if (disposable3 != null)
								{
									num3 = 1;
									continue;
								}
								goto IL_0C4A;
							}
							break;
						}
					}
					IL_0C48:
					IL_0C4A:;
				}
				break;
			}
			}
			break;
		}
	}

	// Token: 0x0600355A RID: 13658 RVA: 0x0031D2A4 File Offset: 0x0031C2A4
	private void ᜁ(XmlNode A_0, TableRow A_1)
	{
		int num = 8;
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
			switch (0)
			{
			default:
			{
				IEnumerator enumerator = A_0.ChildNodes.GetEnumerator();
				try
				{
					int num2 = 13;
					for (;;)
					{
						XmlNode xmlNode;
						bool flag;
						switch (num2)
						{
						case 0:
							goto IL_0266;
						case 1:
							num2 = 4;
							continue;
						case 2:
							num2 = 22;
							continue;
						case 3:
							if (xmlNode.NodeType != XmlNodeType.Whitespace)
							{
								num2 = 16;
								continue;
							}
							break;
						case 4:
							if (xmlNode.Name.ToLower() == ClipboardData.b("\u1a6dɯ", num))
							{
								num2 = 23;
								continue;
							}
							goto IL_01D3;
						case 6:
							num2 = 14;
							continue;
						case 7:
						{
							Table table = this.\u1713.LastCell.ChildObjects[this.\u1713.LastCell.ChildObjects.Count - 1] as Table;
							TableRow tableRow = table.AddRow(true, false);
							this.ᜀ(xmlNode, tableRow);
							this.ᜁ(xmlNode, tableRow);
							num2 = 21;
							continue;
						}
						case 8:
							if (xmlNode.Name.ToLower() != ClipboardData.b("\u1a6dᑯ", num))
							{
								num2 = 2;
								continue;
							}
							goto IL_03B9;
						case 9:
						{
							spr\u1DE8.ᜂ ᜂ = this.ᜁ();
							ᜂ.ᜀ(HorizontalAlignment.Center);
							this.\u171D = HorizontalAlignment.Center;
							ᜂ.ᜄ(true);
							num2 = 15;
							continue;
						}
						case 10:
							num2 = 18;
							continue;
						case 11:
							if (this.ᜨ != null)
							{
								num2 = 12;
								continue;
							}
							goto IL_0266;
						case 12:
							this.\u1712.ᜀ(this.ᜨ);
							num2 = 0;
							continue;
						case 14:
							if (this.\u1713.LastCell.ChildObjects[this.\u1713.LastCell.ChildObjects.Count - 1] is Table)
							{
								num2 = 1;
								continue;
							}
							goto IL_01D3;
						case 15:
							goto IL_0227;
						case 16:
							num2 = 8;
							continue;
						case 17:
							if (xmlNode.ParentNode.Name.ToLower() == ClipboardData.b("\u1a6dɯ", num))
							{
								num2 = 7;
								continue;
							}
							goto IL_01D3;
						case 18:
							goto IL_0420;
						case 19:
							if (!enumerator.MoveNext())
							{
								num2 = 10;
								continue;
							}
							xmlNode = (XmlNode)enumerator.Current;
							num2 = 3;
							continue;
						case 20:
							if (flag)
							{
								num2 = 9;
								continue;
							}
							goto IL_0227;
						case 21:
							goto IL_03B9;
						case 22:
							if (xmlNode.Name.ToLower() != ClipboardData.b("\u1a6dᡯ", num))
							{
								num2 = 6;
								continue;
							}
							goto IL_03B9;
						case 23:
							num2 = 17;
							continue;
						}
						IL_01AA:
						num2 = 19;
						continue;
						goto IL_01AA;
						IL_0227:
						this.ᜀ(xmlNode.ChildNodes);
						this.ᜀ(this.ᜢ);
						this.ᜇ(A_0);
						this.ᜀ(flag);
						this.\u171D = HorizontalAlignment.Left;
						num2 = 5;
						continue;
						IL_0266:
						flag = xmlNode.Name.ToLower() == ClipboardData.b("\u1a6dᡯ", num);
						num2 = 20;
						continue;
						IL_03B9:
						TableCell tableCell = A_1.AddCell(false);
						this.ᜢ = false;
						this.ᜏ = tableCell.Items;
						tableCell.CellFormat.IsAutoResized = true;
						this.\u1712 = tableCell.AddParagraph();
						num2 = 11;
					}
					IL_01D3:
					throw new NotSupportedException(ClipboardData.b("♭ѯάᡳ噵᭷ᕹቻ\u0a7d\ue17f\ueb81\uea83\uf585ꢇ\ue489\ue38b揄낏\ue591\uf193歹\uf497ﲙ\uf39b\uec9d춟쎡킣튥춧캩貫\udaad톯킱\ud8b3펵", num));
					IL_0420:;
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
								goto IL_0468;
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
								goto IL_046A;
							}
							break;
						}
					}
					IL_0468:
					IL_046A:;
				}
				break;
			}
			}
			break;
		}
		this.\u1712 = null;
	}

	// Token: 0x0600355B RID: 13659 RVA: 0x0031D740 File Offset: 0x0031C740
	private void ᜀ(XmlNode A_0, TableCell A_1, int A_2, spr\u1DE8.ᜁ A_3, spr\u1DE8.ᜀ A_4)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2;
			for (;;)
			{
				spr\u1DE8.ᜀ ᜀ = new spr\u1DE8.ᜀ(A_4);
				num2 = 1;
				int num3 = 1;
				CellFormat cellFormat = A_1.CellFormat;
				cellFormat.VerticalAlignment = VerticalAlignment.Middle;
				new List<XmlAttribute>();
				XmlAttribute xmlAttribute = null;
				string text = null;
				IEnumerator enumerator = A_0.Attributes.GetEnumerator();
				int num4 = 15;
				for (;;)
				{
					int num5;
					string text2;
					switch (num4)
					{
					case 0:
						goto IL_00A4;
					case 1:
					{
						if (num3 <= 1)
						{
							num4 = 14;
							continue;
						}
						TableCell tableCell = A_1.OwnerRow.AddCell(false);
						num5 = (tableCell.HTMLColIndex = num5 + 1);
						tableCell.CellFormat.ImportContainer(A_1.CellFormat);
						tableCell.CellFormat.HorizontalMerge = CellMerge.Continue;
						A_3.ᜁ(A_1.OwnerRow.Cells.Count);
						num3--;
						num4 = 0;
						continue;
					}
					case 2:
						goto IL_07A7;
					case 3:
						if (!string.IsNullOrEmpty(text))
						{
							num4 = 13;
							continue;
						}
						goto IL_07A7;
					case 4:
						goto IL_0273;
					case 5:
						if (num2 > 1)
						{
							num4 = 8;
							continue;
						}
						A_1.CellFormat.VerticalMerge = CellMerge.None;
						num4 = 9;
						continue;
					case 6:
						goto IL_0273;
					case 7:
						A_1.CellFormat.HorizontalMerge = CellMerge.Start;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A4;
						default:
							if (false)
							{
							}
							num4 = 6;
							continue;
						}
						break;
					case 8:
						A_1.CellFormat.VerticalMerge = CellMerge.Start;
						A_3.ᜂ(num2);
						num4 = 12;
						continue;
					case 9:
						goto IL_01DB;
					case 10:
						goto IL_00A4;
					case 11:
						if (num3 > 1)
						{
							num4 = 7;
							continue;
						}
						A_1.CellFormat.HorizontalMerge = CellMerge.None;
						num4 = 4;
						continue;
					case 12:
						goto IL_0157;
					case 13:
						text2 += string.Format(ClipboardData.b("ᅥŧ\u0e69ᡫ٭䩯剱\u0f73䙵շ", num), text);
						num4 = 2;
						continue;
					case 14:
						num4 = 5;
						continue;
					case 15:
						try
						{
							num4 = 13;
							for (;;)
							{
								switch (num4)
								{
								case 0:
								{
									string text3;
									if (!(text3 == ClipboardData.b("ᑥŧ൩ѫ\u1a6d", num)))
									{
										num4 = 29;
										continue;
									}
									this.\u171D = HorizontalAlignment.Right;
									num4 = 35;
									continue;
								}
								case 1:
									num4 = 0;
									continue;
								case 3:
								{
									XmlAttribute xmlAttribute2;
									if (xmlAttribute2.Value.ToLower() == ClipboardData.b("ݥᵧṩ\u036b", num))
									{
										num4 = 33;
										continue;
									}
									text = xmlAttribute2.Value;
									num4 = 19;
									continue;
								}
								case 4:
									goto IL_0759;
								case 8:
									num4 = 15;
									continue;
								case 10:
									num4 = 21;
									continue;
								case 11:
									num4 = 16;
									continue;
								case 12:
								{
									string text3;
									XmlAttribute xmlAttribute2;
									if ((text3 = xmlAttribute2.Value.ToLower()) != null)
									{
										num4 = 10;
										continue;
									}
									goto IL_0689;
								}
								case 14:
								{
									string text4;
									int num6;
									if (spr᧓.\u17CD.TryGetValue(text4, out num6))
									{
										num4 = 11;
										continue;
									}
									break;
								}
								case 15:
									if (spr᧓.\u17CD == null)
									{
										num4 = 25;
										continue;
									}
									goto IL_037D;
								case 16:
								{
									int num6;
									switch (num6)
									{
									case 0:
										num4 = 3;
										continue;
									case 1:
									{
										XmlAttribute xmlAttribute2;
										ᜀ.ᜁ = Convert.ToSingle(this.ᜑ(xmlAttribute2.Value));
										num4 = 6;
										continue;
									}
									case 2:
									{
										XmlAttribute xmlAttribute2;
										ᜀ.ᜀ = spr᱈.ᜀ(xmlAttribute2.Value);
										num4 = 2;
										continue;
									}
									case 3:
									{
										this.ᜢ = true;
										XmlAttribute xmlAttribute2;
										xmlAttribute = xmlAttribute2;
										num4 = 7;
										continue;
									}
									case 4:
									{
										XmlAttribute xmlAttribute2;
										num3 = Convert.ToInt32(xmlAttribute2.Value);
										num4 = 17;
										continue;
									}
									case 5:
									{
										XmlAttribute xmlAttribute2;
										num2 = Convert.ToInt32(xmlAttribute2.Value);
										num4 = 18;
										continue;
									}
									case 6:
										num4 = 12;
										continue;
									default:
										num4 = 34;
										continue;
									}
									break;
								}
								case 21:
								{
									string text3;
									if (!(text3 == ClipboardData.b("ե൧ѩᡫ୭ɯ", num)))
									{
										num4 = 1;
										continue;
									}
									this.\u171D = HorizontalAlignment.Center;
									num4 = 9;
									continue;
								}
								case 22:
									goto IL_0689;
								case 23:
								{
									if (!enumerator.MoveNext())
									{
										num4 = 32;
										continue;
									}
									XmlAttribute xmlAttribute2 = (XmlAttribute)enumerator.Current;
									num4 = 24;
									continue;
								}
								case 24:
								{
									XmlAttribute xmlAttribute2;
									string text4;
									if ((text4 = xmlAttribute2.Name.ToLower()) != null)
									{
										num4 = 8;
										continue;
									}
									break;
								}
								case 25:
									spr᧓.\u17CD = new Dictionary<string, int>(7)
									{
										{
											ClipboardData.b("ᅥŧ\u0e69ᡫ٭", num),
											0
										},
										{
											ClipboardData.b("ѥݧᡩ\u086b୭ɯ", num),
											1
										},
										{
											ClipboardData.b("ѥݧᡩ\u086b୭ɯᅱ\u1b73\u1a75\u1777ࡹ", num),
											2
										},
										{
											ClipboardData.b("ᕥᱧ፩k୭", num),
											3
										},
										{
											ClipboardData.b("եݧ٩Ὣṭᅯᱱ", num),
											4
										},
										{
											ClipboardData.b("ᑥݧᵩὫṭᅯᱱ", num),
											5
										},
										{
											ClipboardData.b("ݥѧ\u0369୫m", num),
											6
										}
									};
									num4 = 28;
									continue;
								case 28:
									goto IL_037D;
								case 29:
									num4 = 30;
									continue;
								case 30:
								{
									string text3;
									if (!(text3 == ClipboardData.b("\u0c65ᵧᥩᡫݭᙯୱ", num)))
									{
										num4 = 31;
										continue;
									}
									this.\u171D = HorizontalAlignment.Justify;
									num4 = 5;
									continue;
								}
								case 31:
									num4 = 22;
									continue;
								case 32:
									num4 = 4;
									continue;
								case 33:
									A_1.CellFormat.IsAutoResized = true;
									num4 = 26;
									continue;
								case 34:
									num4 = 20;
									continue;
								}
								goto IL_0338;
								IL_037D:
								num4 = 14;
								continue;
								IL_0689:
								this.\u171D = HorizontalAlignment.Left;
								num4 = 27;
								continue;
								IL_06B9:
								num4 = 23;
								continue;
								IL_0338:
								goto IL_06B9;
							}
							IL_0759:
							goto IL_00E5;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num4 = 2;
								for (;;)
								{
									switch (num4)
									{
									case 0:
										goto IL_07A4;
									case 1:
										disposable.Dispose();
										num4 = 0;
										continue;
									case 2:
										if (disposable != null)
										{
											num4 = 1;
											continue;
										}
										goto IL_07A6;
									}
									break;
								}
							}
							IL_07A4:
							IL_07A6:;
						}
						goto IL_07A7;
						IL_00E5:
						if (true)
						{
						}
						text2 = this.ᜀ(A_1, num3, A_3);
						text2 += this.ᜭ.ᜀ(A_0);
						num4 = 3;
						continue;
					}
					break;
					IL_00A4:
					num4 = 1;
					continue;
					IL_0273:
					A_1.Colspan = num3;
					num5 = A_1.HTMLColIndex;
					num4 = 10;
					continue;
					IL_07A7:
					this.ᜀ(xmlAttribute, text2, A_1, ᜀ);
					ᜀ.ᜀ(cellFormat);
					num4 = 11;
				}
			}
			IL_0157:
			IL_01DB:
			A_3.ᜀ(A_2, A_1.HTMLColIndex, num2, A_1.Colspan);
			A_3.ᜁ(A_1);
			A_3.ᜃ();
			return;
		}
		}
	}

	// Token: 0x0600355C RID: 13660 RVA: 0x0031DF6C File Offset: 0x0031CF6C
	private string ᜀ(int A_0)
	{
		int num = 12;
		int num2 = 1;
		Match match;
		for (;;)
		{
			Dictionary<string, string> dictionary;
			switch (num2)
			{
			case 0:
				if (A_0 > this.\u1714.Count)
				{
					num2 = 6;
					continue;
				}
				goto IL_008F;
			case 2:
				goto IL_008A;
			case 3:
				if (match.Success)
				{
					num2 = 2;
					continue;
				}
				goto IL_0148;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0115;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					if (dictionary.ContainsKey(ClipboardData.b("ձᵳት౷ቹ", num)))
					{
						num2 = 7;
						continue;
					}
					goto IL_0148;
				}
				break;
			case 5:
				num2 = 0;
				continue;
			case 6:
				goto IL_0115;
			case 7:
			{
				string text = dictionary[ClipboardData.b("ձᵳት౷ቹ", num)];
				match = spr\u1DE8.ᜋ.Match(text);
				num2 = 3;
				continue;
			}
			}
			if (this.\u1714 == null)
			{
				num2 = 5;
				continue;
			}
			IL_008F:
			dictionary = this.\u1714[A_0];
			num2 = 4;
		}
		IL_008A:
		return string.Format(ClipboardData.b("ॱ䑳୵ࡷɹ", num), match.Groups[1].Value);
		IL_0115:
		return null;
		IL_0148:
		return null;
	}

	// Token: 0x0600355D RID: 13661 RVA: 0x0031E0C4 File Offset: 0x0031D0C4
	private string ᜀ(TableCell A_0, int A_1, spr\u1DE8.ᜁ A_2)
	{
		int num = 1;
		string text;
		for (;;)
		{
			text = null;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 2;
					continue;
				case 1:
				{
					Dictionary<string, string> dictionary;
					if (dictionary.ContainsKey(ClipboardData.b("ၦhཪᥬݮ", num)))
					{
						num2 = 4;
						continue;
					}
					return text;
				}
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
						if (A_0.HTMLColIndex < this.\u1714.Count)
						{
							num2 = 6;
							continue;
						}
						return text;
					}
					break;
				case 3:
					if (this.\u1714 != null)
					{
						num2 = 0;
						continue;
					}
					return text;
				case 4:
				{
					Dictionary<string, string> dictionary;
					string text2 = dictionary[ClipboardData.b("ၦhཪᥬݮ", num)];
					text += string.Format(ClipboardData.b("ၦhཪᥬݮ䭰卲\u0e74䝶Ѹ䁺", num), text2);
					num2 = 5;
					continue;
				}
				case 5:
					return text;
				case 6:
				{
					if (true)
					{
					}
					Dictionary<string, string> dictionary = this.\u1714[A_0.HTMLColIndex];
					num2 = 1;
					continue;
				}
				}
				break;
			}
		}
		return text;
	}

	// Token: 0x0600355E RID: 13662 RVA: 0x0031E200 File Offset: 0x0031D200
	private void ᜀ(XmlAttribute A_0, string A_1, TableCell A_2, spr\u1DE8.ᜀ A_3)
	{
		int num = 19;
		switch (0)
		{
		default:
			for (;;)
			{
				string text = A_1;
				int num2 = 20;
				for (;;)
				{
					spr\u1DE8.ᜂ ᜂ;
					int num4;
					switch (num2)
					{
					case 0:
						this.\u171D = HorizontalAlignment.Right;
						num2 = 42;
						continue;
					case 1:
					{
						string text2;
						if (text2.ToLower() == ClipboardData.b("ᡸ\u0e7aॼၾ", num))
						{
							num2 = 49;
							continue;
						}
						A_2.Width = Convert.ToSingle(this.ᜑ(text2));
						A_2.WidthType = FtsWidth.Point;
						A_2.CellFormat.IsAutoResized = false;
						(A_2.Owner.Owner as Table).TableFormat.IsAutoResized = false;
						num2 = 48;
						continue;
					}
					case 2:
						num2 = 16;
						continue;
					case 3:
						goto IL_07A1;
					case 4:
						goto IL_0349;
					case 5:
						goto IL_07A1;
					case 6:
						num2 = 47;
						continue;
					case 7:
						num2 = 44;
						continue;
					case 8:
						goto IL_07A1;
					case 9:
						goto IL_07A1;
					case 10:
						goto IL_05BF;
					case 11:
						goto IL_07A1;
					case 12:
						num2 = 36;
						continue;
					case 13:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							ᜂ.ᜁ(10f);
							num2 = 8;
							continue;
						}
						break;
					case 14:
						if (!string.IsNullOrEmpty(text))
						{
							num2 = 6;
							continue;
						}
						return;
					case 15:
						goto IL_052A;
					case 16:
						if (spr᧓.\u17CE == null)
						{
							num2 = 38;
							continue;
						}
						goto IL_05BF;
					case 17:
						goto IL_07A1;
					case 18:
						goto IL_0380;
					case 19:
						this.\u171D = HorizontalAlignment.Center;
						num2 = 28;
						continue;
					case 20:
						if (A_0 != null)
						{
							num2 = 12;
							continue;
						}
						goto IL_07B8;
					case 21:
						goto IL_07A1;
					case 22:
						goto IL_07A1;
					case 23:
						goto IL_0670;
					case 24:
						goto IL_07A1;
					case 25:
					{
						string text2;
						if (text2 == ClipboardData.b("ᙸ\u197aᅼᙾ\uf080\uf682\ue084", num))
						{
							num2 = 15;
							continue;
						}
						goto IL_0349;
					}
					case 26:
						goto IL_07B8;
					case 27:
					{
						string text2;
						if (!(text2 == ClipboardData.b("ၸ\u0f7aᱼ\u137e\ue880\ue082", num)))
						{
							num2 = 45;
							continue;
						}
						goto IL_052A;
					}
					case 28:
						goto IL_07A1;
					case 29:
					{
						string text2;
						if (text2 == ClipboardData.b("\u0a78\u0f7a\u0f7cᙾ\uea80\ue682", num))
						{
							num2 = 41;
							continue;
						}
						goto IL_07A1;
					}
					case 30:
					{
						string text2;
						if (text2 == ClipboardData.b("\u1a78Ṻ፼\u0b7e\ue480\uf182", num))
						{
							num2 = 19;
							continue;
						}
						num2 = 40;
						continue;
					}
					case 31:
						goto IL_0380;
					case 32:
					{
						string text4;
						string text3;
						if ((text3 = text4.ToLower()) != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_07A1;
					}
					case 33:
					{
						string text3;
						int num3;
						if (spr᧓.\u17CE.TryGetValue(text3, out num3))
						{
							num2 = 7;
							continue;
						}
						goto IL_07A1;
					}
					case 34:
						goto IL_07A1;
					case 35:
						return;
					case 36:
						if (A_0.Name.ToLower() == ClipboardData.b("\u0a78\u0f7aѼ\u137e\ue480", num))
						{
							num2 = 39;
							continue;
						}
						goto IL_07B8;
					case 37:
						num2 = 3;
						continue;
					case 38:
						spr᧓.\u17CE = new Dictionary<string, int>(10)
						{
							{
								ClipboardData.b("᭸\u1a7aṼᑾ\ue680\uf182\uea84\uf286\ue788\uef8aꂌ\uec8eﺐﾒ杖\ue596", num),
								0
							},
							{
								ClipboardData.b("\u1a78ᑺᅼၾ\uf380", num),
								1
							},
							{
								ClipboardData.b("\u0e78ቺ\u197c\u0b7e\ue980", num),
								2
							},
							{
								ClipboardData.b("ᅸṺᑼ\u187e\ue980\uf782", num),
								3
							},
							{
								ClipboardData.b("\u0f78Ṻ\u0f7c\u0b7e\ue880\ue082\ue484\ueb86ꒈ\uea8a\ue18c\ue68e\uf690ﶒ", num),
								4
							},
							{
								ClipboardData.b("൸Ṻռ\u0b7e검\ue282\ue984\uee86\uee88\ue58a", num),
								5
							},
							{
								ClipboardData.b("ὸᑺ፼\u0b7e검\uf082\uec84ﶆ\uec88", num),
								6
							},
							{
								ClipboardData.b("ὸᑺ፼\u0b7e검\ue582\ue484\uea86\ue088\ue78a\uf48c", num),
								7
							},
							{
								ClipboardData.b("ὸᑺ፼\u0b7e검\uf082\uf184ﺆ\ue588\uee8a", num),
								8
							},
							{
								ClipboardData.b("ὸᑺ፼\u0b7e검\uf482\ue084\uee86\uee88\ue38a歷", num),
								9
							}
						};
						num2 = 10;
						continue;
					case 39:
						text += A_0.Value;
						num2 = 26;
						continue;
					case 40:
					{
						string text2;
						if (text2 == ClipboardData.b("\u0b78ቺ\u1a7c\u177e\uf580", num))
						{
							num2 = 0;
							continue;
						}
						this.\u171D = HorizontalAlignment.Justify;
						num2 = 17;
						continue;
					}
					case 41:
						ᜂ.ᜃ(true);
						num2 = 5;
						continue;
					case 42:
						goto IL_07A1;
					case 43:
					{
						string text2;
						if (text2 == ClipboardData.b("\u0a78ᙺᱼ\u137e\ued80\ue682\uf784", num))
						{
							num2 = 13;
							continue;
						}
						ᜂ.ᜁ((float)this.ᜀ(text2, ᜂ.ᜁ()));
						num2 = 46;
						continue;
					}
					case 44:
					{
						int num3;
						switch (num3)
						{
						case 0:
						{
							string text2;
							CellFormat cellFormat;
							cellFormat.BackColor = spr᱈.ᜀ(text2);
							num2 = 51;
							continue;
						}
						case 1:
						{
							string text2;
							ᜂ.ᜀ(spr᱈.ᜀ(text2));
							num2 = 21;
							continue;
						}
						case 2:
							num2 = 1;
							continue;
						case 3:
						{
							TableRow tableRow = A_2.Owner as TableRow;
							tableRow.HeightType = TableRowHeightType.Exactly;
							string text2;
							tableRow.Height = Convert.ToSingle(this.ᜑ(text2));
							num2 = 34;
							continue;
						}
						case 4:
						{
							string text2;
							A_2.CellFormat.VerticalAlignment = this.ᜂ(text2);
							num2 = 11;
							continue;
						}
						case 5:
							num2 = 30;
							continue;
						case 6:
							num2 = 43;
							continue;
						case 7:
						{
							string text2;
							ᜂ.ᜀ(text2);
							num2 = 9;
							continue;
						}
						case 8:
							num2 = 27;
							continue;
						case 9:
							ᜂ.ᜄ(true);
							num2 = 22;
							continue;
						default:
							num2 = 37;
							continue;
						}
						break;
					}
					case 45:
						num2 = 25;
						continue;
					case 46:
						goto IL_07A1;
					case 47:
					{
						if ((text = text.Trim()).Length == 0)
						{
							num2 = 23;
							continue;
						}
						ᜂ = this.ᜁ();
						this.ᜢ = true;
						ᜂ.\u1715 = new spr\u1DE8.ᜀ(null);
						CellFormat cellFormat = A_2.CellFormat;
						string[] array = text.Split(new char[] { ';', ':' });
						num4 = 0;
						int num5 = array.Length;
						num2 = 31;
						continue;
					}
					case 48:
						goto IL_07A1;
					case 49:
						A_2.CellFormat.IsAutoResized = true;
						num2 = 24;
						continue;
					case 50:
					{
						int num5;
						if (num4 >= num5 - 1)
						{
							num2 = 35;
							continue;
						}
						string[] array;
						string text4 = array[num4].ToLower().Trim();
						string text2 = array[num4 + 1].ToLower().Trim();
						A_3.ᜀ(text4, text2);
						num2 = 32;
						continue;
					}
					case 51:
						goto IL_07A1;
					}
					break;
					IL_0349:
					num2 = 29;
					continue;
					IL_0380:
					num2 = 50;
					continue;
					IL_052A:
					ᜂ.ᜂ(true);
					num2 = 4;
					continue;
					IL_05BF:
					num2 = 33;
					continue;
					IL_07A1:
					num4 += 2;
					num2 = 18;
					continue;
					IL_07B8:
					num2 = 14;
				}
			}
			return;
			IL_0670:
			return;
		}
	}

	// Token: 0x0600355F RID: 13663 RVA: 0x0031EA10 File Offset: 0x0031DA10
	private void ᜀ(XmlNode A_0, TableRow A_1)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			IEnumerator enumerator = A_0.Attributes.GetEnumerator();
			try
			{
				int num2 = 46;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						goto IL_01F6;
					case 1:
						goto IL_0419;
					case 3:
						num2 = 10;
						continue;
					case 4:
					{
						string text;
						if (!(text == ClipboardData.b("ᑶᱸᕺॼ\u1a7e\uf380", num)))
						{
							num2 = 21;
							continue;
						}
						this.\u171E = HorizontalAlignment.Center;
						num2 = 28;
						continue;
					}
					case 5:
					{
						XmlAttribute xmlAttribute;
						string text2;
						if ((text2 = xmlAttribute.Name.ToLower()) != null)
						{
							num2 = 20;
							continue;
						}
						break;
					}
					case 6:
					{
						string text2;
						if (!(text2 == ClipboardData.b("ὶᱸቺ\u1a7c\u177e\uf580", num)))
						{
							num2 = 16;
							continue;
						}
						XmlAttribute xmlAttribute;
						A_1.Height = Convert.ToSingle(this.ᜑ(xmlAttribute.Value));
						num2 = 43;
						continue;
					}
					case 7:
						num2 = 41;
						continue;
					case 8:
						goto IL_0647;
					case 9:
					{
						string text3;
						if (!(text3 == ClipboardData.b("ᕶᡸ\u187aᙼ\u187e\uf380\uec82\uf084\ue986\ued88Ꚋ\uee8c\ue08e\ufd90ﲒ\ue794", num)))
						{
							num2 = 37;
							continue;
						}
						string[] array;
						A_1.RowFormat.BackColor = spr᱈.ᜀ(array[1]);
						num2 = 0;
						continue;
					}
					case 10:
					{
						string text3;
						string[] array;
						if ((text3 = array[0]) != null)
						{
							num2 = 7;
							continue;
						}
						goto IL_01F6;
					}
					case 11:
					{
						string text4;
						if (text4 == ClipboardData.b("ᕶᙸ\u177a\u197c", num))
						{
							num2 = 13;
							continue;
						}
						goto IL_01F6;
					}
					case 13:
						this.ᜌ().ᜄ(true);
						num2 = 25;
						continue;
					case 14:
					{
						string text;
						XmlAttribute xmlAttribute;
						if ((text = xmlAttribute.Value.ToLower()) != null)
						{
							num2 = 24;
							continue;
						}
						goto IL_0419;
					}
					case 15:
					{
						string[] array;
						if (array.Length == 2)
						{
							num2 = 3;
							continue;
						}
						goto IL_01F6;
					}
					case 16:
						num2 = 31;
						continue;
					case 17:
					{
						string[] array3;
						string[] array2 = array3;
						num3 = 0;
						num2 = 45;
						continue;
					}
					case 18:
					{
						string text2;
						if (!(text2 == ClipboardData.b("Ѷ൸ɺᅼ\u1a7e", num)))
						{
							num2 = 49;
							continue;
						}
						XmlAttribute xmlAttribute;
						string[] array3 = xmlAttribute.Value.ToLower().Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
						num2 = 44;
						continue;
					}
					case 19:
						goto IL_01F6;
					case 20:
						num2 = 6;
						continue;
					case 21:
						num2 = 32;
						continue;
					case 24:
						num2 = 4;
						continue;
					case 25:
						goto IL_01F6;
					case 26:
					{
						string[] array2;
						if (num3 >= array2.Length)
						{
							num2 = 12;
							continue;
						}
						string text5 = array2[num3];
						string[] array = text5.Split(new char[] { ':' }, StringSplitOptions.RemoveEmptyEntries);
						num2 = 15;
						continue;
					}
					case 27:
						goto IL_05EF;
					case 29:
					{
						if (!enumerator.MoveNext())
						{
							num2 = 38;
							continue;
						}
						XmlAttribute xmlAttribute = (XmlAttribute)enumerator.Current;
						num2 = 5;
						continue;
					}
					case 30:
						goto IL_01F6;
					case 31:
					{
						string text2;
						if (!(text2 == ClipboardData.b("ᙶᕸቺ\u1a7cᅾ", num)))
						{
							num2 = 34;
							continue;
						}
						num2 = 14;
						continue;
					}
					case 32:
					{
						string text;
						if (!(text == ClipboardData.b("նၸᱺᕼ\u0b7e", num)))
						{
							num2 = 42;
							continue;
						}
						this.\u171E = HorizontalAlignment.Right;
						num2 = 48;
						continue;
					}
					case 33:
						num2 = 1;
						continue;
					case 34:
						num2 = 18;
						continue;
					case 35:
						goto IL_03F0;
					case 36:
					{
						string text;
						if (!(text == ClipboardData.b("ᵶ౸ࡺॼᙾ\ue780廒", num)))
						{
							num2 = 33;
							continue;
						}
						this.\u171E = HorizontalAlignment.Justify;
						num2 = 22;
						continue;
					}
					case 37:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03F0;
						default:
							if (false)
							{
							}
							num2 = 40;
							continue;
						}
						break;
					case 38:
						num2 = 8;
						continue;
					case 39:
						num2 = 11;
						continue;
					case 40:
					{
						string text3;
						if (!(text3 == ClipboardData.b("ᅶᙸᕺॼ剾\uf680\ue682\uec84\ue086\ue188ﾊ", num)))
						{
							num2 = 35;
							continue;
						}
						num2 = 47;
						continue;
					}
					case 41:
					{
						string text3;
						if (!(text3 == ClipboardData.b("ᑶᙸ\u177aቼൾ", num)))
						{
							num2 = 50;
							continue;
						}
						string[] array;
						this.ᜌ().ᜀ(spr᱈.ᜀ(array[1]));
						num2 = 19;
						continue;
					}
					case 42:
						num2 = 36;
						continue;
					case 44:
					{
						string[] array3;
						if (array3.Length > 0)
						{
							num2 = 17;
							continue;
						}
						break;
					}
					case 45:
						goto IL_05EF;
					case 47:
					{
						string[] array;
						string text4;
						if ((text4 = array[1]) != null)
						{
							num2 = 39;
							continue;
						}
						goto IL_01F6;
					}
					case 49:
						num2 = 23;
						continue;
					case 50:
						num2 = 9;
						continue;
					}
					goto IL_010F;
					IL_01F6:
					num3++;
					num2 = 27;
					continue;
					IL_02BF:
					num2 = 29;
					continue;
					IL_010F:
					goto IL_02BF;
					IL_03F0:
					num2 = 30;
					continue;
					IL_0419:
					this.\u171E = HorizontalAlignment.Left;
					num2 = 2;
					continue;
					IL_05EF:
					num2 = 26;
				}
				IL_0647:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							disposable.Dispose();
							num2 = 2;
							continue;
						case 1:
							if (disposable != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_0691;
						case 2:
							goto IL_068F;
						}
						break;
					}
				}
				IL_068F:
				IL_0691:;
			}
			A_1.HeightType = TableRowHeightType.AtLeast;
			return;
		}
		}
	}

	// Token: 0x06003560 RID: 13664 RVA: 0x0031F0DC File Offset: 0x0031E0DC
	private void ᜀ(XmlNode A_0, spr\u1DE8.ᜁ A_1, spr\u1DE8.ᜀ A_2)
	{
		int num = 10;
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			int num2 = 1;
			RowFormat tableFormat;
			XmlAttribute xmlAttribute2;
			for (;;)
			{
				IEnumerator enumerator;
				switch (num2)
				{
				case 0:
					return;
				case 2:
					try
					{
						num2 = 37;
						for (;;)
						{
							switch (num2)
							{
							case 2:
							{
								string value;
								if (!(value == ClipboardData.b("፯\u1771\u1a73ɵᵷࡹ", num)))
								{
									num2 = 3;
									continue;
								}
								this.\u1713.TableFormat.HorizontalAlignment = RowAlignment.Center;
								num2 = 21;
								continue;
							}
							case 3:
								num2 = 31;
								continue;
							case 5:
								num2 = 6;
								continue;
							case 6:
								goto IL_03A6;
							case 7:
								num2 = 23;
								continue;
							case 9:
								spr᧓.\u17CF = new Dictionary<string, int>(10)
								{
									{
										ClipboardData.b("ቯᵱٳትᵷࡹ", num),
										0
									},
									{
										ClipboardData.b("ቯᵱٳትᵷࡹύᅽ\uec7f\ued81\uf683", num),
										1
									},
									{
										ClipboardData.b("፯\u1771ᡳ\u1a75ࡷ᭹\u187b\u1a7d\ue97f\uec81\ue383", num),
										2
									},
									{
										ClipboardData.b("፯\u1771ᡳ\u1a75୷\u0a79ᵻᵽ\ue97f\uec81\ue383", num),
										3
									},
									{
										ClipboardData.b("\u036fٱ൳\u1a75ᵷ", num),
										4
									},
									{
										ClipboardData.b("ቯ፱\u1773ᵵίࡹ፻\u0b7d\uee7f\ue681", num),
										5
									},
									{
										ClipboardData.b("ቯ፱\u1773ᵵίࡹ፻\u0b7d\uee7f\ue681\ua983\ue585\ue787\ue689\ue38bﲍ", num),
										6
									},
									{
										ClipboardData.b("ቯᕱ\u1773\u1975ᑷᕹ\u0e7b", num),
										7
									},
									{
										ClipboardData.b("ᅯṱᵳᅵᙷ", num),
										8
									},
									{
										ClipboardData.b("ݯ\u1b71\u1073ɵၷ", num),
										9
									}
								};
								num2 = 10;
								continue;
							case 10:
								goto IL_010C;
							case 11:
							{
								string text;
								int num3;
								if (spr᧓.\u17CF.TryGetValue(text, out num3))
								{
									num2 = 20;
									continue;
								}
								break;
							}
							case 12:
							{
								string value;
								XmlAttribute xmlAttribute;
								if ((value = xmlAttribute.Value) != null)
								{
									num2 = 17;
									continue;
								}
								goto IL_03A6;
							}
							case 14:
								goto IL_0691;
							case 15:
								this.\u1713.TableFormat.IsAutoResized = true;
								num2 = 27;
								continue;
							case 17:
								num2 = 2;
								continue;
							case 18:
								num2 = 14;
								continue;
							case 20:
								num2 = 38;
								continue;
							case 23:
								if (spr᧓.\u17CF == null)
								{
									num2 = 9;
									continue;
								}
								goto IL_010C;
							case 24:
							{
								XmlAttribute xmlAttribute;
								if (xmlAttribute.Value.ToLower() == ClipboardData.b("ᅯݱs\u1975", num))
								{
									num2 = 15;
									continue;
								}
								num2 = 25;
								continue;
							}
							case 25:
							{
								XmlAttribute xmlAttribute;
								if (xmlAttribute.Value.Contains(ClipboardData.b("啯", num)))
								{
									num2 = 28;
									continue;
								}
								A_1.ᜄ = Convert.ToSingle(this.ᜑ(xmlAttribute.Value));
								this.\u1713.TableFormat.IsAutoResized = false;
								num2 = 0;
								continue;
							}
							case 26:
								A_2.ᜁ = -1f;
								A_2.ᜂ = BorderStyle.None;
								A_2.ᜀ = Color.Empty;
								num2 = 8;
								continue;
							case 28:
							{
								this.\u1713.PreferredTableWidth.ᜀ(FtsWidth.Percentage);
								XmlAttribute xmlAttribute;
								this.\u1713.PreferredTableWidth.ᜀ(Convert.ToInt32(xmlAttribute.Value.Replace(ClipboardData.b("啯", num), string.Empty)));
								num2 = 16;
								continue;
							}
							case 29:
							{
								string text;
								XmlAttribute xmlAttribute;
								if ((text = xmlAttribute.Name.ToLower()) != null)
								{
									num2 = 7;
									continue;
								}
								break;
							}
							case 30:
							{
								if (!enumerator.MoveNext())
								{
									num2 = 18;
									continue;
								}
								XmlAttribute xmlAttribute = (XmlAttribute)enumerator.Current;
								num2 = 29;
								continue;
							}
							case 31:
							{
								string value;
								if (!(value == ClipboardData.b("ɯ\u1b71፳ṵ౷", num)))
								{
									num2 = 5;
									continue;
								}
								this.\u1713.TableFormat.HorizontalAlignment = RowAlignment.Right;
								num2 = 19;
								continue;
							}
							case 33:
								if (A_2.ᜁ == 0f)
								{
									num2 = 26;
									continue;
								}
								break;
							case 36:
								num2 = 13;
								continue;
							case 38:
							{
								int num3;
								switch (num3)
								{
								case 0:
								{
									XmlAttribute xmlAttribute;
									A_2.ᜁ = Convert.ToSingle(this.ᜑ(xmlAttribute.Value));
									num2 = 33;
									continue;
								}
								case 1:
								{
									XmlAttribute xmlAttribute;
									A_2.ᜀ = spr᱈.ᜀ(xmlAttribute.Value);
									num2 = 34;
									continue;
								}
								case 2:
								{
									XmlAttribute xmlAttribute;
									float num4 = Convert.ToSingle(this.ᜑ(xmlAttribute.Value));
									tableFormat.Paddings.All = PointsConverter.FromPixel(num4);
									num2 = 35;
									continue;
								}
								case 3:
								{
									XmlAttribute xmlAttribute;
									float num5 = Convert.ToSingle(this.ᜑ(xmlAttribute.Value));
									tableFormat.CellSpacing = PointsConverter.FromPixel(num5) / 2f;
									num2 = 1;
									continue;
								}
								case 4:
								{
									XmlAttribute xmlAttribute;
									xmlAttribute2 = xmlAttribute;
									num2 = 22;
									continue;
								}
								case 5:
								case 6:
								case 7:
								{
									XmlAttribute xmlAttribute;
									tableFormat.BackColor = spr᱈.ᜀ(xmlAttribute.Value);
									num2 = 4;
									continue;
								}
								case 8:
									num2 = 12;
									continue;
								case 9:
									num2 = 24;
									continue;
								default:
									num2 = 36;
									continue;
								}
								break;
							}
							}
							goto IL_0107;
							IL_010C:
							num2 = 11;
							continue;
							IL_026B:
							num2 = 30;
							continue;
							IL_0107:
							goto IL_026B;
							IL_03A6:
							this.\u1713.TableFormat.HorizontalAlignment = RowAlignment.Left;
							num2 = 32;
						}
						IL_0691:
						goto IL_0753;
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
									goto IL_06DE;
								case 1:
									disposable.Dispose();
									num2 = 0;
									continue;
								case 2:
									if (disposable != null)
									{
										goto IL_06C1;
									}
									goto IL_06DE;
								}
								break;
								IL_06C1:
								num2 = 1;
								continue;
								IL_06DE:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_06C1;
								default:
									goto IL_06F4;
								}
							}
						}
						IL_06F4:
						if (false)
						{
						}
					}
					goto IL_06FB;
				}
				if (this.\u1713 == null)
				{
					num2 = 0;
					continue;
				}
				IL_06FB:
				tableFormat = this.\u1713.TableFormat;
				tableFormat.CellSpacing = PointsConverter.FromCm(0.05f) / 2f;
				tableFormat.Paddings.All = PointsConverter.FromPixel(1f);
				xmlAttribute2 = null;
				enumerator = A_0.Attributes.GetEnumerator();
				num2 = 2;
			}
			return;
			IL_0753:
			string text2 = this.ᜭ.ᜀ(A_0);
			this.ᜀ(xmlAttribute2, text2, A_2, A_1);
			A_2.ᜀ(tableFormat);
			return;
		}
		}
	}

	// Token: 0x06003561 RID: 13665 RVA: 0x0031F884 File Offset: 0x0031E884
	private void ᜀ(XmlAttribute A_0, string A_1, spr\u1DE8.ᜀ A_2, spr\u1DE8.ᜁ A_3)
	{
		int num = 1;
		switch (0)
		{
		default:
			for (;;)
			{
				string text = A_1;
				int num2 = 19;
				for (;;)
				{
					int num3;
					string text2;
					string text3;
					switch (num2)
					{
					case 0:
						num2 = 29;
						continue;
					case 1:
					{
						int num4;
						if (num3 >= num4 - 1)
						{
							num2 = 11;
							continue;
						}
						string[] array;
						text2 = array[num3].ToLower().Trim();
						text3 = array[num3 + 1].ToLower().Trim();
						num2 = 10;
						continue;
					}
					case 2:
					{
						if ((text = text.Trim()).Length == 0)
						{
							num2 = 9;
							continue;
						}
						RowFormat tableFormat = this.\u1713.TableFormat;
						string[] array = text.Split(new char[] { ';', ':' });
						num3 = 0;
						int num4 = array.Length;
						num2 = 18;
						continue;
					}
					case 3:
						goto IL_06D7;
					case 4:
						goto IL_06D7;
					case 5:
						if (true)
						{
						}
						goto IL_06D7;
					case 6:
						spr᧓.\u17D0 = new Dictionary<string, int>(12)
						{
							{
								ClipboardData.b("զࡨࡪ٬\u086eͰᱲt\u1976ᵸ", num),
								0
							},
							{
								ClipboardData.b("զࡨࡪ٬\u086eͰᱲt\u1976ᵸ噺Ṽၾ\ued80\uec82\uf784", num),
								1
							},
							{
								ClipboardData.b("զ\u0e68ࡪɬ\u036eṰŲ", num),
								2
							},
							{
								ClipboardData.b("ၦhཪᥬݮ", num),
								3
							},
							{
								ClipboardData.b("զ٨ᥪ६੮Ͱ干ɴṶᵸ\u0f7aᕼ", num),
								4
							},
							{
								ClipboardData.b("զ٨ᥪ६੮Ͱ干ᙴᡶᕸᑺ\u0f7c", num),
								5
							},
							{
								ClipboardData.b("զ٨ᥪ६੮Ͱ干\u1774ᡶ൸\u0f7aቼቾ", num),
								6
							},
							{
								ClipboardData.b("զ٨ᥪ६੮Ͱ干Ŵᡶॸ", num),
								7
							},
							{
								ClipboardData.b("զ٨ᥪ६੮Ͱ干ᥴቶὸ\u0f7a", num),
								8
							},
							{
								ClipboardData.b("զ٨ᥪ६੮Ͱ干ݴṶṸ፺ॼ", num),
								9
							},
							{
								ClipboardData.b("զ٨ᥪ६੮Ͱ", num),
								10
							},
							{
								ClipboardData.b("զ٨ᥪ६੮Ͱ干ᙴᡶᕸ\u177aᱼ\u0f7e\uf280\ue682", num),
								11
							}
						};
						num2 = 26;
						continue;
					case 7:
						if (!string.IsNullOrEmpty(text))
						{
							num2 = 17;
							continue;
						}
						return;
					case 8:
						num2 = 28;
						continue;
					case 9:
						goto IL_01F4;
					case 10:
						if (!(text3 == ClipboardData.b("\u0e66ݨ\u036a\u086cᵮᡰݲ", num)))
						{
							num2 = 16;
							continue;
						}
						goto IL_06D7;
					case 11:
						return;
					case 12:
						goto IL_06D7;
					case 13:
						if (spr᧓.\u17D0 == null)
						{
							num2 = 6;
							continue;
						}
						goto IL_0574;
					case 14:
						goto IL_02A7;
					case 15:
						num2 = 13;
						continue;
					case 16:
						num2 = 30;
						continue;
					case 17:
						num2 = 2;
						continue;
					case 18:
						goto IL_02A7;
					case 19:
						if (A_0 != null)
						{
							num2 = 0;
							continue;
						}
						goto IL_0614;
					case 20:
						if (text3 == ClipboardData.b("Ѧ٨ݪŬ\u0e6eŰr\u1074", num))
						{
							num2 = 34;
							continue;
						}
						goto IL_06D7;
					case 21:
						num2 = 38;
						continue;
					case 22:
						goto IL_06D7;
					case 23:
						this.\u1713.TableFormat.IsAutoResized = true;
						num2 = 32;
						continue;
					case 24:
						goto IL_06D7;
					case 25:
						if (text3.ToLower() == ClipboardData.b("٦ᱨὪɬ", num))
						{
							num2 = 23;
							continue;
						}
						A_3.ᜄ = Convert.ToSingle(this.ᜑ(text3));
						this.\u1713.TableFormat.IsAutoResized = false;
						num2 = 24;
						continue;
					case 26:
						goto IL_0574;
					case 27:
						goto IL_06D7;
					case 28:
						goto IL_021F;
					case 29:
						if (A_0.Name.ToLower() == ClipboardData.b("ᑦᵨቪŬ੮", num))
						{
							num2 = 36;
							continue;
						}
						goto IL_0614;
					case 30:
					{
						string text4;
						if ((text4 = text2) != null)
						{
							num2 = 15;
							continue;
						}
						goto IL_021F;
					}
					case 31:
						goto IL_06D7;
					case 32:
						goto IL_06D7;
					case 33:
					{
						string text4;
						int num5;
						if (spr᧓.\u17D0.TryGetValue(text4, out num5))
						{
							num2 = 21;
							continue;
						}
						goto IL_021F;
					}
					case 34:
					{
						RowFormat tableFormat;
						tableFormat.CellSpacing = -1f;
						num2 = 39;
						continue;
					}
					case 35:
						goto IL_06D7;
					case 36:
						IL_035D:
						text += A_0.Value;
						num2 = 37;
						continue;
					case 37:
						goto IL_0614;
					case 38:
					{
						int num5;
						switch (num5)
						{
						case 0:
						case 1:
						case 2:
						{
							RowFormat tableFormat;
							tableFormat.BackColor = spr᱈.ᜀ(text3);
							num2 = 3;
							continue;
						}
						case 3:
							num2 = 25;
							continue;
						case 4:
						{
							RowFormat tableFormat;
							tableFormat.Borders.LineWidth = Convert.ToSingle(this.ᜑ(text3));
							num2 = 35;
							continue;
						}
						case 5:
						{
							RowFormat tableFormat;
							tableFormat.Borders.Color = spr᱈.ᜀ(text3);
							num2 = 40;
							continue;
						}
						case 6:
						{
							RowFormat tableFormat;
							this.ᜀ(text2, text3, tableFormat.Borders.Bottom);
							num2 = 12;
							continue;
						}
						case 7:
						{
							RowFormat tableFormat;
							this.ᜀ(text2, text3, tableFormat.Borders.Top);
							num2 = 22;
							continue;
						}
						case 8:
						{
							RowFormat tableFormat;
							this.ᜀ(text2, text3, tableFormat.Borders.Left);
							num2 = 27;
							continue;
						}
						case 9:
						{
							RowFormat tableFormat;
							this.ᜀ(text2, text3, tableFormat.Borders.Right);
							num2 = 4;
							continue;
						}
						case 10:
						{
							RowFormat tableFormat;
							this.ᜀ(text2, text3, tableFormat.Borders.Left);
							this.ᜀ(text2, text3, tableFormat.Borders.Right);
							this.ᜀ(text2, text3, tableFormat.Borders.Top);
							this.ᜀ(text2, text3, tableFormat.Borders.Bottom);
							num2 = 31;
							continue;
						}
						case 11:
							num2 = 20;
							continue;
						default:
							num2 = 8;
							continue;
						}
						break;
					}
					case 39:
						goto IL_06D7;
					case 40:
						goto IL_06D7;
					}
					break;
					IL_021F:
					A_2.ᜀ(text2, text3);
					num2 = 5;
					continue;
					IL_02A7:
					num2 = 1;
					continue;
					IL_0574:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_035D;
					default:
						if (false)
						{
						}
						num2 = 33;
						continue;
					}
					IL_0614:
					num2 = 7;
					continue;
					IL_06D7:
					num3 += 2;
					num2 = 14;
				}
			}
			IL_01F4:
			return;
		}
	}

	// Token: 0x06003562 RID: 13666 RVA: 0x0031FFA0 File Offset: 0x0031EFA0
	private void ᜀ(string A_0, string A_1, Border A_2)
	{
		int num = 0;
		switch (0)
		{
		default:
			for (;;)
			{
				string[] array = new string[]
				{
					ClipboardData.b("ɥ१ᥩѫ୭ᑯ", num),
					ClipboardData.b("ɥݧṩᡫ୭ᑯ", num),
					ClipboardData.b("ɥݧὩ\u0e6bɭᕯ", num),
					ClipboardData.b("ť\u1a67թ\u036bᡭᕯ", num),
					ClipboardData.b("ཥ٧ᥩ५\u1a6d", num),
					ClipboardData.b("॥ᵧṩὫ୭ѯ", num),
					ClipboardData.b("ᑥŧ\u0e69୫୭", num),
					ClipboardData.b("ᕥݧ٩ի੭", num),
					ClipboardData.b("\u0e65ŧ\u0e69\u086b୭ṯ", num),
					ClipboardData.b("ࡥݧѩ५", num)
				};
				char[] array2 = new char[] { ' ' };
				string[] array3 = A_1.Split(array2);
				int num2 = 0;
				int num3 = 6;
				for (;;)
				{
					int num4;
					switch (num3)
					{
					case 0:
						if (array3[num2].StartsWith(ClipboardData.b("䕥", num)))
						{
							num3 = 14;
							continue;
						}
						num3 = 18;
						continue;
					case 1:
					{
						string[] array4;
						if (num4 >= array4.Length)
						{
							num3 = 19;
							continue;
						}
						string text = array4[num4];
						goto IL_03A2;
					}
					case 2:
						goto IL_02B0;
					case 3:
						if (num2 >= array3.Length)
						{
							if (true)
							{
							}
							num3 = 5;
							continue;
						}
						num3 = 0;
						continue;
					case 4:
						goto IL_0315;
					case 5:
						return;
					case 6:
						goto IL_02B0;
					case 7:
						goto IL_0315;
					case 8:
					{
						string text;
						if (array3[num2] == text)
						{
							num3 = 20;
							continue;
						}
						goto IL_01A3;
					}
					case 9:
						goto IL_0315;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03A2;
						default:
							if (false)
							{
							}
							if (this.ᜡ)
							{
								num3 = 16;
								continue;
							}
							A_2.Color = spr᱈.ᜀ(array3[num2]);
							num3 = 7;
							continue;
						}
						break;
					case 11:
						goto IL_0329;
					case 12:
						goto IL_01A3;
					case 13:
						goto IL_0329;
					case 14:
					{
						array3[num2] = array3[num2].Replace(ClipboardData.b("䕥", num), string.Empty);
						int num5 = int.Parse(array3[num2].Substring(0, 2), NumberStyles.AllowHexSpecifier);
						int num6 = int.Parse(array3[num2].Substring(2, 2), NumberStyles.AllowHexSpecifier);
						int num7 = int.Parse(array3[num2].Substring(4, 2), NumberStyles.AllowHexSpecifier);
						A_2.Color = Color.FromArgb(num5, num6, num7);
						num3 = 15;
						continue;
					}
					case 15:
						goto IL_0315;
					case 16:
						A_2.BorderType = this.ᜄ(array3[num2]);
						this.ᜡ = false;
						num3 = 9;
						continue;
					case 17:
						A_2.LineWidth = this.ᜆ(array3[num2]);
						num3 = 4;
						continue;
					case 18:
					{
						if (this.ᜇ(array3[num2]))
						{
							num3 = 17;
							continue;
						}
						string[] array4 = array;
						num4 = 0;
						num3 = 13;
						continue;
					}
					case 19:
						num3 = 10;
						continue;
					case 20:
						this.ᜡ = true;
						num3 = 12;
						continue;
					}
					break;
					IL_01A3:
					num4++;
					num3 = 11;
					continue;
					IL_02B0:
					num3 = 3;
					continue;
					IL_0315:
					num2++;
					num3 = 2;
					continue;
					IL_0329:
					num3 = 1;
					continue;
					IL_03A2:
					num3 = 8;
				}
			}
			return;
		}
	}

	// Token: 0x06003563 RID: 13667 RVA: 0x00320388 File Offset: 0x0031F388
	private float ᜃ(string A_0)
	{
		int num = 17;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_008C;
			case 1:
				A_0 = A_0.Substring(0, A_0.Length - 2);
				num2 = 0;
				continue;
			}
			if (!A_0.EndsWith(ClipboardData.b("ݶŸ", num)))
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_008E;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				num2 = 1;
				break;
			}
		}
		IL_008C:
		IL_008E:
		float num3 = Convert.ToSingle(A_0);
		return PointsConverter.FromPixel(num3);
	}

	// Token: 0x06003564 RID: 13668 RVA: 0x00320430 File Offset: 0x0031F430
	private VerticalAlignment ᜂ(string A_0)
	{
		int num = 13;
		int num2 = 8;
		for (;;)
		{
			string text;
			switch (num2)
			{
			case 0:
				goto IL_0070;
			case 1:
				if (!(text == ClipboardData.b("ݲ\u1a74ݶ", num)))
				{
					num2 = 9;
					continue;
				}
				return VerticalAlignment.Top;
			case 2:
				if (!(text == ClipboardData.b("Ṳᱴ፶ᵸ\u177a\u187c", num)))
				{
					num2 = 5;
					continue;
				}
				return VerticalAlignment.Middle;
			case 3:
				goto IL_0107;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0107;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			case 5:
				num2 = 3;
				continue;
			case 6:
				if (!(text == ClipboardData.b("\u1072\u1074\u1976൸Ṻ\u0f7c", num)))
				{
					num2 = 7;
					continue;
				}
				return VerticalAlignment.Middle;
			case 7:
				num2 = 2;
				continue;
			case 9:
				num2 = 6;
				continue;
			case 10:
				num2 = 0;
				continue;
			}
			if ((text = A_0.ToLower()) != null)
			{
				num2 = 4;
				continue;
			}
			return VerticalAlignment.Top;
			IL_0107:
			if (text == ClipboardData.b("ᅲ\u1a74Ͷ൸ᑺၼ", num))
			{
				return VerticalAlignment.Bottom;
			}
			num2 = 10;
		}
		return VerticalAlignment.Top;
		IL_0070:
		if (true)
		{
		}
		return VerticalAlignment.Top;
	}

	// Token: 0x06003565 RID: 13669 RVA: 0x0032059C File Offset: 0x0031F59C
	private string ᜁ(string A_0)
	{
		switch (0)
		{
		default:
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00A4:
				num = 2;
				break;
			default:
				if (false)
				{
				}
				goto IL_0053;
			}
			char[] array;
			int num2;
			int num3;
			for (;;)
			{
				IL_002C:
				switch (num)
				{
				case 0:
					goto IL_00C4;
				case 1:
					goto IL_0093;
				case 2:
					if (array[num2] != ' ')
					{
						num = 0;
						continue;
					}
					num2--;
					num = 5;
					continue;
				case 3:
					goto IL_00C6;
				case 4:
					if (true)
					{
					}
					if (array[num2] != ' ')
					{
						num = 7;
						continue;
					}
					num2++;
					num = 6;
					continue;
				case 5:
					goto IL_0075;
				case 6:
					goto IL_00C6;
				case 7:
					num3 = num2;
					num2 = array.Length - 1;
					num = 1;
					continue;
				}
				goto IL_0053;
				IL_00C6:
				num = 4;
			}
			IL_0075:
			IL_0093:
			goto IL_00A4;
			IL_00C4:
			int num4 = num2;
			return A_0.Substring(num3, num4 - num3 + 1);
			IL_0053:
			array = A_0.ToCharArray();
			num2 = 0;
			num = 3;
			goto IL_002C;
		}
		}
	}

	// Token: 0x06003566 RID: 13670 RVA: 0x003206AC File Offset: 0x0031F6AC
	private int ᜀ(string A_0)
	{
		switch (0)
		{
		default:
		{
			int num3;
			for (;;)
			{
				A_0 = A_0.ToUpper();
				char[] array = A_0.ToCharArray();
				int num = 0;
				int num2 = 0;
				num3 = 0;
				int num4 = array.Length - 1;
				int num5 = 18;
				for (;;)
				{
					switch (num5)
					{
					case 0:
						num = 1;
						num5 = 28;
						continue;
					case 1:
						num = 100;
						num5 = 20;
						continue;
					case 2:
						goto IL_028F;
					case 3:
						if (array[num4] == 'M')
						{
							num5 = 4;
							continue;
						}
						num5 = 26;
						continue;
					case 4:
						num = 1000;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01ED;
						default:
							if (false)
							{
							}
							num5 = 2;
							continue;
						}
						break;
					case 5:
						goto IL_028F;
					case 6:
						num = 500;
						num5 = 19;
						continue;
					case 7:
						num = 5;
						num5 = 5;
						continue;
					case 8:
						goto IL_01CB;
					case 9:
						num = 10;
						num5 = 29;
						continue;
					case 10:
						if (array[num4] == 'V')
						{
							num5 = 7;
							continue;
						}
						num5 = 17;
						continue;
					case 11:
						if (array[num4] == 'X')
						{
							num5 = 9;
							continue;
						}
						num5 = 10;
						continue;
					case 12:
						num3 = num2 - num;
						num5 = 16;
						continue;
					case 13:
						goto IL_028F;
					case 14:
						if (array[num4] == 'L')
						{
							num5 = 21;
							continue;
						}
						num5 = 11;
						continue;
					case 15:
						goto IL_016A;
					case 16:
						goto IL_016A;
					case 17:
						if (array[num4] == 'I')
						{
							num5 = 0;
							continue;
						}
						if (true)
						{
						}
						num = 0;
						num5 = 24;
						continue;
					case 18:
						goto IL_01CB;
					case 19:
						goto IL_028F;
					case 20:
						goto IL_028F;
					case 21:
						goto IL_01ED;
					case 22:
						if (num4 < 0)
						{
							num5 = 27;
							continue;
						}
						num5 = 3;
						continue;
					case 23:
						if (num2 > num)
						{
							num5 = 12;
							continue;
						}
						num3 += num;
						num5 = 15;
						continue;
					case 24:
						goto IL_028F;
					case 25:
						if (array[num4] == 'C')
						{
							num5 = 1;
							continue;
						}
						num5 = 14;
						continue;
					case 26:
						if (array[num4] == 'D')
						{
							num5 = 6;
							continue;
						}
						num5 = 25;
						continue;
					case 27:
						return num3;
					case 28:
						goto IL_028F;
					case 29:
						goto IL_028F;
					}
					break;
					IL_016A:
					num2 = num;
					num4--;
					num5 = 8;
					continue;
					IL_01CB:
					num5 = 22;
					continue;
					IL_01ED:
					num = 50;
					num5 = 13;
					continue;
					IL_028F:
					num5 = 23;
				}
			}
			return num3;
		}
		}
	}

	// Token: 0x06003567 RID: 13671 RVA: 0x003209D0 File Offset: 0x0031F9D0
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
		this.ᜠ = false;
		this.ᜟ = false;
		this.\u1717 = -1;
		this.\u1719 = null;
	}

	// Token: 0x06003568 RID: 13672 RVA: 0x00320A28 File Offset: 0x0031FA28
	public spr\u1DE8()
	{
		int num = 9;
		this.ᜊ = new Regex(ClipboardData.b("㍮ɰ塲", num));
		this.ᜍ = new Stack<spr\u1DE8.ᜂ>();
		this.ᜎ = new Stack<bool>();
		this.ᜐ = new Stack<BodyRegionCollection>();
		this.ᜑ = new Stack<Table>();
		this.\u1717 = -1;
		this.\u171A = new spr\u1DE8.ᜂ();
		this.\u171B = new Stack<spr\u1DE8.ᜂ>();
		this.ᜣ = -1;
		this.ᜦ = new Stack<spr\u1DE8.ᜂ>();
		this.ᜧ = new Stack<bool>();
		this.ᜭ = new spr\u21FB();
		base..ctor();
	}

	// Token: 0x06003569 RID: 13673 RVA: 0x00320AD0 File Offset: 0x0031FAD0
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u1DE8()
	{
		int num = 4;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u1DE8.ᜋ = new Regex(ClipboardData.b("㑩䑫㉭ᑯ奱嵳幵⑷ॹ噻╽\uf07f튁\ud983\udd85\uf087튉톋Ɥ꾏뚑", num));
	}

	// Token: 0x04002895 RID: 10389
	private const string ᜀ = "Spire.Doc.Resources.xhtml1-strict.xsd";

	// Token: 0x04002896 RID: 10390
	private const string ᜁ = "Spire.Doc.Resources.xhtml1-transitional.xsd";

	// Token: 0x04002897 RID: 10391
	private const string ᜂ = " ";

	// Token: 0x04002898 RID: 10392
	private const string ᜃ = "Spire.Doc.Resources.picture_notfound.jpg";

	// Token: 0x04002899 RID: 10393
	private const float ᜄ = 35f;

	// Token: 0x0400289A RID: 10394
	private const float ᜅ = 3f;

	// Token: 0x0400289B RID: 10395
	private const float ᜆ = 4.5f;

	// Token: 0x0400289C RID: 10396
	private const float ᜇ = 0.75f;

	// Token: 0x0400289D RID: 10397
	private const float ᜈ = 36f;

	// Token: 0x0400289E RID: 10398
	private const float ᜉ = 3f;

	// Token: 0x0400289F RID: 10399
	private readonly Regex ᜊ;

	// Token: 0x040028A0 RID: 10400
	private static Regex ᜋ;

	// Token: 0x040028A1 RID: 10401
	private XmlDocument ᜌ;

	// Token: 0x040028A2 RID: 10402
	private Stack<spr\u1DE8.ᜂ> ᜍ;

	// Token: 0x040028A3 RID: 10403
	private Stack<bool> ᜎ;

	// Token: 0x040028A4 RID: 10404
	private BodyRegionCollection ᜏ;

	// Token: 0x040028A5 RID: 10405
	private Stack<BodyRegionCollection> ᜐ;

	// Token: 0x040028A6 RID: 10406
	private Stack<Table> ᜑ;

	// Token: 0x040028A7 RID: 10407
	private Paragraph \u1712;

	// Token: 0x040028A8 RID: 10408
	private Table \u1713;

	// Token: 0x040028A9 RID: 10409
	private List<Dictionary<string, string>> \u1714;

	// Token: 0x040028AA RID: 10410
	private string \u1715;

	// Token: 0x040028AB RID: 10411
	private Uri \u1716;

	// Token: 0x040028AC RID: 10412
	private int \u1717;

	// Token: 0x040028AD RID: 10413
	private bool \u1718;

	// Token: 0x040028AE RID: 10414
	private Stack<ListStyle> \u1719;

	// Token: 0x040028AF RID: 10415
	private spr\u1DE8.ᜂ \u171A;

	// Token: 0x040028B0 RID: 10416
	private Stack<spr\u1DE8.ᜂ> \u171B;

	// Token: 0x040028B1 RID: 10417
	internal float \u171C;

	// Token: 0x040028B2 RID: 10418
	private HorizontalAlignment \u171D;

	// Token: 0x040028B3 RID: 10419
	private HorizontalAlignment \u171E;

	// Token: 0x040028B4 RID: 10420
	private bool ᜟ;

	// Token: 0x040028B5 RID: 10421
	private bool ᜠ;

	// Token: 0x040028B6 RID: 10422
	private bool ᜡ;

	// Token: 0x040028B7 RID: 10423
	private bool ᜢ;

	// Token: 0x040028B8 RID: 10424
	private int ᜣ;

	// Token: 0x040028B9 RID: 10425
	private spr\u1DE8.ᜂ ᜤ;

	// Token: 0x040028BA RID: 10426
	private bool ᜥ;

	// Token: 0x040028BB RID: 10427
	private Stack<spr\u1DE8.ᜂ> ᜦ;

	// Token: 0x040028BC RID: 10428
	private Stack<bool> ᜧ;

	// Token: 0x040028BD RID: 10429
	public IParagraphStyle ᜨ;

	// Token: 0x040028BE RID: 10430
	private spr\u1DE8.ᜃ ᜩ;

	// Token: 0x040028BF RID: 10431
	private bool ᜪ;

	// Token: 0x040028C0 RID: 10432
	private int ᜫ;

	// Token: 0x040028C1 RID: 10433
	private ListStyle ᜬ;

	// Token: 0x040028C2 RID: 10434
	private spr\u21FB ᜭ;

	// Token: 0x020003B1 RID: 945
	internal class ᜃ
	{
		// Token: 0x0600356A RID: 13674 RVA: 0x00320B2C File Offset: 0x0031FB2C
		internal Stack<Dictionary<int, ArrayList>> ᜀ()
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
			return this.ᜀ;
		}

		// Token: 0x0600356B RID: 13675 RVA: 0x00320B70 File Offset: 0x0031FB70
		internal void ᜀ(Stack<Dictionary<int, ArrayList>> A_0)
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
			this.ᜀ = A_0;
		}

		// Token: 0x040028C3 RID: 10435
		private Stack<Dictionary<int, ArrayList>> ᜀ = new Stack<Dictionary<int, ArrayList>>();
	}

	// Token: 0x020003B2 RID: 946
	internal class ᜁ
	{
		// Token: 0x0600356D RID: 13677 RVA: 0x00320BD4 File Offset: 0x0031FBD4
		internal ᜁ()
		{
		}

		// Token: 0x0600356E RID: 13678 RVA: 0x00320C20 File Offset: 0x0031FC20
		internal Dictionary<int, ArrayList> ᜁ()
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

		// Token: 0x0600356F RID: 13679 RVA: 0x00320C64 File Offset: 0x0031FC64
		internal void ᜁ(Dictionary<int, ArrayList> A_0)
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
			this.ᜇ = A_0;
		}

		// Token: 0x06003570 RID: 13680 RVA: 0x00320CA8 File Offset: 0x0031FCA8
		internal void ᜂ()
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
			this.ᜀ = 0;
		}

		// Token: 0x06003571 RID: 13681 RVA: 0x00320CEC File Offset: 0x0031FCEC
		internal void ᜁ(TableCell A_0)
		{
			switch (0)
			{
			default:
			{
				float num;
				for (;;)
				{
					num = A_0.Width;
					float num2 = 0f;
					int num3 = 28;
					for (;;)
					{
						float num4;
						int count;
						int num5;
						TableRow ownerRow;
						float num6;
						switch (num3)
						{
						case 0:
							num2 = num4 / (float)count;
							num3 = 26;
							continue;
						case 1:
							if (A_0.HTMLColIndex < this.ᜁ.Count)
							{
								num3 = 2;
								continue;
							}
							this.ᜁ.Add(3f);
							num3 = 9;
							continue;
						case 2:
							goto IL_017C;
						case 3:
							if ((double)num == 0.0)
							{
								num3 = 22;
								continue;
							}
							goto IL_00CF;
						case 4:
							num3 = 10;
							continue;
						case 5:
							num = A_0.Width;
							num3 = 20;
							continue;
						case 6:
							goto IL_028E;
						case 7:
							if (num5 >= ownerRow.Cells.Count)
							{
								num3 = 27;
								continue;
							}
							num3 = 17;
							continue;
						case 8:
							goto IL_00CF;
						case 9:
							goto IL_014E;
						case 10:
							goto IL_014E;
						case 11:
							this.ᜁ[A_0.HTMLColIndex] = num;
							num3 = 24;
							continue;
						case 12:
							goto IL_028E;
						case 13:
							if (this.ᜄ == 0f)
							{
								num3 = 15;
								continue;
							}
							num3 = 23;
							continue;
						case 14:
							if (A_0.Width != 0f)
							{
								num3 = 5;
								continue;
							}
							num = num2;
							num3 = 30;
							continue;
						case 15:
							num3 = 25;
							continue;
						case 16:
							if (A_0.HTMLColIndex >= this.ᜁ.Count)
							{
								num3 = 4;
								continue;
							}
							num3 = 18;
							continue;
						case 17:
							if (ownerRow.Cells[num5].Width == 0f)
							{
								num3 = 0;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0294;
							default:
								if (false)
								{
								}
								this.ᜁ.Add(ownerRow.Cells[num5].Width);
								num4 -= ownerRow.Cells[num5].Width;
								num3 = 6;
								continue;
							}
							break;
						case 18:
							if ((float)this.ᜁ[A_0.HTMLColIndex] < num)
							{
								num3 = 11;
								continue;
							}
							return;
						case 19:
							goto IL_03D8;
						case 20:
							goto IL_0424;
						case 21:
							this.ᜁ.Add(num2);
							num3 = 12;
							continue;
						case 22:
							num = 3f;
							num3 = 8;
							continue;
						case 23:
							num6 = this.ᜄ;
							goto IL_02F6;
						case 24:
							return;
						case 25:
							num6 = 525f;
							goto IL_02F6;
						case 26:
							if (num5 < ownerRow.Cells.Count)
							{
								num3 = 21;
								continue;
							}
							goto IL_028E;
						case 27:
							goto IL_01EF;
						case 28:
							if (num == 0f)
							{
								num3 = 29;
								continue;
							}
							goto IL_01EF;
						case 29:
							this.ᜁ = new ArrayList();
							this.ᜁ.Clear();
							ownerRow = A_0.OwnerRow;
							ownerRow.OwnerTable;
							num3 = 13;
							continue;
						case 30:
							goto IL_0424;
						case 31:
							goto IL_03D8;
						}
						break;
						IL_00CF:
						num3 = 16;
						continue;
						IL_014E:
						num3 = 1;
						continue;
						IL_01EF:
						num3 = 14;
						continue;
						IL_0294:
						num3 = 31;
						continue;
						IL_028E:
						num5++;
						goto IL_0294;
						IL_02F6:
						num4 = num6;
						count = ownerRow.Cells.Count;
						num5 = 0;
						num3 = 19;
						continue;
						IL_03D8:
						if (true)
						{
						}
						num3 = 7;
						continue;
						IL_0424:
						num3 = 3;
					}
				}
				IL_017C:
				this.ᜁ[A_0.HTMLColIndex] = num;
				return;
			}
			}
		}

		// Token: 0x06003572 RID: 13682 RVA: 0x00321160 File Offset: 0x00320160
		internal void ᜃ()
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
			this.ᜀ++;
		}

		// Token: 0x06003573 RID: 13683 RVA: 0x003211AC File Offset: 0x003201AC
		internal void ᜂ(int A_0)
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
			this.ᜂ.Enqueue(A_0);
		}

		// Token: 0x06003574 RID: 13684 RVA: 0x003211F4 File Offset: 0x003201F4
		private ArrayList ᜀ(Dictionary<int, ArrayList> A_0)
		{
			switch (0)
			{
			default:
			{
				ArrayList arrayList;
				for (;;)
				{
					int num = 0;
					arrayList = new ArrayList();
					int num2 = 0;
					int num3 = 8;
					for (;;)
					{
						int num5;
						switch (num3)
						{
						case 0:
							goto IL_0196;
						case 1:
							goto IL_015D;
						case 2:
							goto IL_01C1;
						case 3:
							goto IL_007F;
						case 4:
							num3 = 15;
							continue;
						case 5:
						{
							int num4;
							ArrayList arrayList2;
							if (num4 < arrayList2.Count)
							{
								num3 = 4;
								continue;
							}
							goto IL_007F;
						}
						case 6:
							if (num < this.ᜁ()[num2].Count)
							{
								num3 = 14;
								continue;
							}
							goto IL_00C4;
						case 7:
						{
							if (num5 >= A_0.Count)
							{
								num3 = 11;
								continue;
							}
							ArrayList arrayList2 = A_0[num5];
							num3 = 5;
							continue;
						}
						case 8:
							goto IL_007A;
						case 9:
							goto IL_00C4;
						case 10:
						{
							int num4;
							if (num4 >= num)
							{
								num3 = 17;
								continue;
							}
							float num6 = 0f;
							num5 = 0;
							num3 = 12;
							continue;
						}
						case 11:
						{
							float num6;
							arrayList.Add(num6);
							int num4;
							num4++;
							num3 = 1;
							continue;
						}
						case 12:
							goto IL_01C1;
						case 13:
						{
							int num4 = 0;
							num3 = 19;
							continue;
						}
						case 14:
							num = this.ᜁ()[num2].Count;
							num3 = 9;
							continue;
						case 15:
						{
							int num4;
							ArrayList arrayList2;
							float num6;
							if (num6 < (float)arrayList2[num4])
							{
								num3 = 18;
								continue;
							}
							goto IL_007F;
						}
						case 16:
							if (num2 >= this.ᜁ().Count)
							{
								num3 = 13;
								continue;
							}
							num3 = 6;
							continue;
						case 17:
							return arrayList;
						case 18:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_007A;
							default:
							{
								if (false)
								{
								}
								int num4;
								ArrayList arrayList2;
								float num6 = (float)arrayList2[num4];
								num3 = 3;
								continue;
							}
							}
							break;
						case 19:
							goto IL_015D;
						}
						break;
						IL_007F:
						num5++;
						num3 = 2;
						continue;
						IL_00C4:
						num2++;
						if (true)
						{
						}
						num3 = 0;
						continue;
						IL_015D:
						num3 = 10;
						continue;
						IL_0196:
						num3 = 16;
						continue;
						IL_007A:
						goto IL_0196;
						IL_01C1:
						num3 = 7;
					}
				}
				return arrayList;
			}
			}
		}

		// Token: 0x06003575 RID: 13685 RVA: 0x00321470 File Offset: 0x00320470
		internal void ᜀ(Table A_0, Stack<Dictionary<int, ArrayList>> A_1)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					this.ᜇ = A_1.Pop();
					int num = 0;
					IEnumerator enumerator = A_0.Rows.GetEnumerator();
					int num2 = 1;
					for (;;)
					{
						int num3;
						int num4;
						TableCell tableCell3;
						int count3;
						IEnumerator enumerator2;
						switch (num2)
						{
						case 0:
							if (A_0.Rows[num3].Cells[num4].Width == 3f)
							{
								num2 = 3;
								continue;
							}
							goto IL_00D5;
						case 1:
						{
							try
							{
								num2 = 13;
								for (;;)
								{
									int num6;
									int num7;
									TableCell tableCell;
									int num8;
									int num10;
									switch (num2)
									{
									case 0:
										goto IL_0761;
									case 1:
										goto IL_07AB;
									case 2:
										goto IL_0856;
									case 3:
										goto IL_07AB;
									case 4:
										this.ᜁ.Add(3f);
										num2 = 10;
										continue;
									case 6:
									{
										int num5;
										if (num5 >= A_0.Rows[num6].Cells[num7].HTMLColIndex)
										{
											num2 = 12;
											continue;
										}
										goto IL_0714;
									}
									case 7:
										goto IL_06B5;
									case 8:
										tableCell.CellFormat.HorizontalMerge = CellMerge.Start;
										num2 = 35;
										continue;
									case 9:
										goto IL_0564;
									case 10:
										goto IL_07D1;
									case 11:
									{
										int num9;
										if (num8 >= num9)
										{
											num2 = 25;
											continue;
										}
										int cellIndex;
										int num5 = cellIndex + num8;
										TableCell tableCell2;
										tableCell = (TableCell)tableCell2.Clone();
										tableCell.Items.Clear();
										num7 = 0;
										num2 = 29;
										continue;
									}
									case 12:
										num7++;
										num2 = 7;
										continue;
									case 14:
										num2 = 32;
										continue;
									case 15:
										num++;
										num2 = 5;
										continue;
									case 16:
									{
										int count;
										if (num10 >= count)
										{
											num2 = 15;
											continue;
										}
										TableRow tableRow;
										TableCell tableCell2 = tableRow.Cells[num10];
										num2 = 23;
										continue;
									}
									case 17:
										num8 = 0;
										num2 = 33;
										continue;
									case 18:
									{
										int num9;
										if (num9 > 1)
										{
											num2 = 28;
											continue;
										}
										goto IL_0856;
									}
									case 19:
									{
										if (!enumerator.MoveNext())
										{
											num2 = 14;
											continue;
										}
										TableRow tableRow = (TableRow)enumerator.Current;
										this.ᜁ = this.ᜇ[num];
										num10 = 0;
										int count = tableRow.Cells.Count;
										num2 = 0;
										continue;
									}
									case 20:
										goto IL_0785;
									case 21:
										if (num8 == 0)
										{
											num2 = 8;
											continue;
										}
										tableCell.CellFormat.HorizontalMerge = CellMerge.Continue;
										num2 = 2;
										continue;
									case 22:
										goto IL_0714;
									case 23:
									{
										TableCell tableCell2;
										if (tableCell2.CellFormat.VerticalMerge == CellMerge.Start)
										{
											num2 = 30;
											continue;
										}
										goto IL_0564;
									}
									case 24:
										if (A_0.Rows.Count > num6)
										{
											num2 = 17;
											continue;
										}
										goto IL_0564;
									case 25:
									{
										num6++;
										int num11;
										num11++;
										num2 = 1;
										continue;
									}
									case 26:
										if (A_0.Rows[num6].Cells.Count > this.ᜁ.Count)
										{
											num2 = 4;
											continue;
										}
										goto IL_07D1;
									case 27:
										goto IL_0761;
									case 28:
										num2 = 21;
										continue;
									case 29:
										goto IL_06B5;
									case 30:
									{
										TableCell tableCell2;
										int cellIndex = tableCell2.GetCellIndex();
										num6 = tableCell2.OwnerRow.GetRowIndex() + 1;
										int num12 = this.ᜂ.Dequeue();
										int num9 = tableCell2.Colspan;
										int num11 = 1;
										int num13 = num12;
										num2 = 3;
										continue;
									}
									case 31:
									{
										int num11;
										int num13;
										if (num11 >= num13)
										{
											num2 = 9;
											continue;
										}
										num2 = 24;
										continue;
									}
									case 32:
										goto IL_0927;
									case 33:
										goto IL_0785;
									case 34:
										if (num7 >= A_0.Rows[num6].Cells.Count)
										{
											num2 = 22;
											continue;
										}
										num2 = 6;
										continue;
									case 35:
										goto IL_0856;
									}
									goto IL_0548;
									IL_0564:
									num10++;
									num2 = 27;
									continue;
									IL_06B5:
									num2 = 34;
									continue;
									IL_0714:
									A_0.Rows[num6].Cells.Insert(num7, tableCell);
									tableCell.CellFormat.VerticalMerge = CellMerge.Continue;
									num2 = 18;
									continue;
									IL_0761:
									num2 = 16;
									continue;
									IL_0785:
									num2 = 11;
									continue;
									IL_07AB:
									num2 = 31;
									continue;
									IL_07D1:
									num8++;
									num2 = 20;
									continue;
									IL_0856:
									num2 = 26;
									continue;
									IL_08D7:
									num2 = 19;
									continue;
									IL_0548:
									goto IL_08D7;
								}
								IL_0927:
								goto IL_0183;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable = enumerator as IDisposable;
									num2 = 0;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											if (disposable != null)
											{
												num2 = 2;
												continue;
											}
											goto IL_0974;
										case 1:
											goto IL_0972;
										case 2:
											disposable.Dispose();
											num2 = 1;
											continue;
										}
										break;
									}
								}
								IL_0972:
								IL_0974:;
							}
							goto IL_0975;
							IL_0183:
							this.ᜁ = this.ᜀ(this.ᜇ);
							num3 = 0;
							int count2 = A_0.Rows.Count;
							num2 = 22;
							continue;
						}
						case 2:
							goto IL_0A4C;
						case 3:
							num2 = 19;
							continue;
						case 4:
							if ((double)A_0.Rows[num3].Cells[num4].Width != 0.0)
							{
								num2 = 12;
								continue;
							}
							goto IL_0A07;
						case 5:
							if (tableCell3.OwnerRow.PreviousSibling == null)
							{
								num2 = 6;
								continue;
							}
							goto IL_03E8;
						case 6:
							num2 = 7;
							continue;
						case 7:
							if (tableCell3.OwnerRow.NextSibling == null)
							{
								num2 = 17;
								continue;
							}
							goto IL_03E8;
						case 8:
							if (true)
							{
							}
							goto IL_00AF;
						case 9:
							num2 = 5;
							continue;
						case 10:
							goto IL_00D5;
						case 11:
							if (num4 >= count3)
							{
								num2 = 20;
								continue;
							}
							num2 = 4;
							continue;
						case 12:
							num2 = 0;
							continue;
						case 13:
							goto IL_00D5;
						case 14:
							goto IL_00AF;
						case 15:
						{
							int count2;
							if (num3 >= count2)
							{
								num2 = 26;
								continue;
							}
							goto IL_0975;
						}
						case 16:
							try
							{
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										num2 = 1;
										continue;
									case 1:
										goto IL_0B74;
									case 3:
									{
										if (!enumerator2.MoveNext())
										{
											num2 = 0;
											continue;
										}
										Table table = (Table)enumerator2.Current;
										this.ᜀ(table, A_0.Rows[num3].Cells[num4].Width);
										num2 = 4;
										continue;
									}
									}
									IL_0B4B:
									num2 = 3;
									continue;
									goto IL_0B4B;
								}
								IL_0B74:
								goto IL_01B6;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable2 = enumerator2 as IDisposable;
									num2 = 0;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											if (disposable2 != null)
											{
												num2 = 1;
												continue;
											}
											goto IL_0BC1;
										case 1:
											disposable2.Dispose();
											num2 = 2;
											continue;
										case 2:
											goto IL_0BBF;
										}
										break;
									}
								}
								IL_0BBF:
								IL_0BC1:;
							}
							goto IL_0BC2;
							IL_01B6:
							num4++;
							goto IL_01BC;
						case 17:
							A_0.Rows[num3].Cells[num4].Width = 3f;
							this.ᜅ.Add(num4);
							num2 = 10;
							continue;
						case 18:
							if (A_0.Rows.Count > 1)
							{
								num2 = 21;
								continue;
							}
							goto IL_0BF8;
						case 19:
							if (this.ᜁ.Count >= num4)
							{
								goto IL_00D5;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01BC;
							default:
								if (false)
								{
								}
								num2 = 24;
								continue;
							}
							break;
						case 20:
							goto IL_0BC2;
						case 21:
						{
							IEnumerator enumerator3 = A_0.Rows.GetEnumerator();
							num2 = 25;
							continue;
						}
						case 22:
							goto IL_0A4C;
						case 23:
							if (this.ᜀ(tableCell3))
							{
								num2 = 9;
								continue;
							}
							goto IL_03E8;
						case 24:
							goto IL_0A07;
						case 25:
							try
							{
								num2 = 15;
								for (;;)
								{
									TableRow tableRow2;
									int num14;
									TableCell tableCell4;
									switch (num2)
									{
									case 0:
										goto IL_0224;
									case 1:
										num2 = 13;
										continue;
									case 2:
									{
										IEnumerator enumerator3;
										if (!enumerator3.MoveNext())
										{
											num2 = 1;
											continue;
										}
										tableRow2 = (TableRow)enumerator3.Current;
										num2 = 7;
										continue;
									}
									case 3:
										if (tableRow2.Cells.Count < num14 + 1)
										{
											num2 = 5;
											continue;
										}
										goto IL_0314;
									case 4:
										tableCell4.WidthUnit = 1;
										num2 = 10;
										continue;
									case 5:
										tableRow2.AddCell(true);
										num2 = 14;
										continue;
									case 6:
										if (tableCell4.Width == 3f)
										{
											num2 = 4;
											continue;
										}
										goto IL_02FD;
									case 7:
										if (A_0.TableGrid.Count - 1 > this.ᜁ.Count)
										{
											num2 = 9;
											continue;
										}
										break;
									case 8:
									{
										int count4;
										if (num14 >= count4)
										{
											num2 = 11;
											continue;
										}
										num2 = 3;
										continue;
									}
									case 9:
									{
										num14 = 0;
										int count4 = this.ᜁ.Count;
										num2 = 0;
										continue;
									}
									case 10:
										goto IL_02FD;
									case 12:
										goto IL_0224;
									case 13:
										goto IL_039A;
									case 14:
										goto IL_0314;
									}
									goto IL_021F;
									IL_0224:
									num2 = 8;
									continue;
									IL_02FD:
									num14++;
									num2 = 12;
									continue;
									IL_0314:
									tableCell4 = tableRow2.Cells[num14];
									tableCell4.Width = (float)this.ᜁ[num14];
									num2 = 6;
									continue;
									IL_0368:
									num2 = 2;
									continue;
									IL_021F:
									goto IL_0368;
								}
								IL_039A:
								goto IL_0BF8;
							}
							finally
							{
								for (;;)
								{
									IEnumerator enumerator3;
									IDisposable disposable3 = enumerator3 as IDisposable;
									num2 = 1;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											goto IL_03E5;
										case 1:
											if (disposable3 != null)
											{
												num2 = 2;
												continue;
											}
											goto IL_03E7;
										case 2:
											disposable3.Dispose();
											num2 = 0;
											continue;
										}
										break;
									}
								}
								IL_03E5:
								IL_03E7:;
							}
							goto IL_03E8;
						case 26:
							num2 = 18;
							continue;
						}
						break;
						IL_00AF:
						num2 = 11;
						continue;
						IL_00D5:
						enumerator2 = A_0.Rows[num3].Cells[num4].Tables.GetEnumerator();
						num2 = 16;
						continue;
						IL_01BC:
						num2 = 14;
						continue;
						IL_03E8:
						tableCell3.Width = (float)this.ᜁ[num4];
						num2 = 13;
						continue;
						IL_0975:
						this.ᜅ.Clear();
						num4 = 0;
						count3 = A_0.Rows[num3].Cells.Count;
						num2 = 8;
						continue;
						IL_0A07:
						tableCell3 = A_0.Rows[num3].Cells[num4];
						num2 = 23;
						continue;
						IL_0A4C:
						num2 = 15;
						continue;
						IL_0BC2:
						this.ᜀ(this.ᜅ, A_0.Rows[num3], this.ᜁ);
						num3++;
						num2 = 2;
					}
				}
				IL_0BF8:
				this.ᜀ(A_0);
				return;
			}
		}

		// Token: 0x06003576 RID: 13686 RVA: 0x003220C8 File Offset: 0x003210C8
		private bool ᜀ(TableCell A_0)
		{
			bool flag;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return flag;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			switch (0)
			{
			default:
			{
				bool flag2 = true;
				IEnumerator enumerator = A_0.ChildObjects.GetEnumerator();
				try
				{
					int num = 9;
					for (;;)
					{
						DocumentObject documentObject;
						IEnumerator enumerator2;
						switch (num)
						{
						case 0:
							goto IL_0099;
						case 1:
							num = 4;
							continue;
						case 2:
							if (documentObject.DocumentObjectType == DocumentObjectType.Table)
							{
								num = 8;
								continue;
							}
							break;
						case 3:
							try
							{
								num = 16;
								for (;;)
								{
									switch (num)
									{
									case 0:
									{
										ParagraphBase paragraphBase;
										if ((paragraphBase as TextRange).Text != "")
										{
											num = 19;
											continue;
										}
										break;
									}
									case 1:
										num = 10;
										continue;
									case 2:
										num = 0;
										continue;
									case 3:
									{
										ParagraphBase paragraphBase;
										if (paragraphBase.DocumentObjectType == DocumentObjectType.Field)
										{
											num = 17;
											continue;
										}
										num = 15;
										continue;
									}
									case 4:
									{
										ParagraphBase paragraphBase;
										if (paragraphBase.DocumentObjectType != DocumentObjectType.Picture)
										{
											num = 5;
											continue;
										}
										goto IL_01A4;
									}
									case 5:
										num = 3;
										continue;
									case 6:
										goto IL_025C;
									case 7:
									{
										ParagraphBase paragraphBase;
										if (paragraphBase.DocumentObjectType == DocumentObjectType.TextRange)
										{
											num = 2;
											continue;
										}
										num = 4;
										continue;
									}
									case 8:
										num = 12;
										continue;
									case 10:
										goto IL_0324;
									case 11:
										goto IL_01B2;
									case 12:
									{
										ParagraphBase paragraphBase;
										if (paragraphBase.DocumentObjectType != DocumentObjectType.CommentMark)
										{
											num = 14;
											continue;
										}
										goto IL_025C;
									}
									case 14:
										num = 18;
										continue;
									case 15:
									{
										ParagraphBase paragraphBase;
										if (paragraphBase.DocumentObjectType != DocumentObjectType.Break)
										{
											num = 8;
											continue;
										}
										goto IL_025C;
									}
									case 17:
										goto IL_01A4;
									case 18:
									{
										ParagraphBase paragraphBase;
										if (paragraphBase.DocumentObjectType == DocumentObjectType.FieldMark)
										{
											num = 6;
											continue;
										}
										flag2 = false;
										num = 13;
										continue;
									}
									case 19:
										flag = false;
										num = 20;
										continue;
									case 20:
										goto IL_01F9;
									case 21:
									{
										if (!enumerator2.MoveNext())
										{
											num = 1;
											continue;
										}
										ParagraphBase paragraphBase = (ParagraphBase)enumerator2.Current;
										num = 7;
										continue;
									}
									}
									IL_0184:
									num = 21;
									continue;
									goto IL_0184;
									IL_01A4:
									flag = false;
									num = 11;
									continue;
									IL_025C:
									flag2 = true;
									num = 9;
								}
								IL_01B2:
								IL_01F9:
								return flag;
								IL_0324:
								break;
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
											goto IL_0371;
										case 2:
											goto IL_036F;
										}
										break;
									}
								}
								IL_036F:
								IL_0371:;
							}
							goto IL_0372;
						case 4:
							goto IL_03A1;
						case 5:
							if (documentObject.DocumentObjectType == DocumentObjectType.Paragraph)
							{
								num = 7;
								continue;
							}
							num = 2;
							continue;
						case 6:
							if (!enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							documentObject = (DocumentObject)enumerator.Current;
							num = 5;
							continue;
						case 7:
							goto IL_0372;
						case 8:
							flag = false;
							num = 0;
							continue;
						}
						IL_00EF:
						num = 6;
						continue;
						goto IL_00EF;
						IL_0372:
						enumerator2 = (documentObject as Paragraph).Items.GetEnumerator();
						num = 3;
					}
					IL_0099:
					break;
					IL_03A1:
					return flag2;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable2 = enumerator as IDisposable;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_03EC;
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
								goto IL_03EE;
							}
							break;
						}
					}
					IL_03EC:
					IL_03EE:;
				}
				break;
			}
			}
			return flag;
		}

		// Token: 0x06003577 RID: 13687 RVA: 0x003224FC File Offset: 0x003214FC
		private void ᜀ(ArrayList A_0, TableRow A_1, ArrayList A_2)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					float num = 0f;
					IEnumerator enumerator = A_0.GetEnumerator();
					int num2 = 2;
					for (;;)
					{
						int num3;
						switch (num2)
						{
						case 0:
						{
							float num4;
							A_1.Cells[num3].Width += num4;
							num2 = 1;
							continue;
						}
						case 1:
							goto IL_01C5;
						case 2:
						{
							try
							{
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										num2 = 3;
										continue;
									case 3:
										goto IL_015B;
									case 4:
									{
										if (!enumerator.MoveNext())
										{
											num2 = 0;
											continue;
										}
										int num5 = (int)enumerator.Current;
										num += (float)this.ᜁ[num5] - 3f;
										num2 = 1;
										continue;
									}
									}
									IL_0103:
									num2 = 4;
									continue;
									goto IL_0103;
								}
								IL_015B:
								goto IL_01E4;
							}
							finally
							{
								for (;;)
								{
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_01C4;
									default:
									{
										if (false)
										{
										}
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
												goto IL_01C2;
											case 2:
												if (disposable != null)
												{
													num2 = 0;
													continue;
												}
												goto IL_01C4;
											}
											break;
										}
										break;
									}
									}
								}
								IL_01C2:
								IL_01C4:;
							}
							goto IL_01C5;
							IL_01E4:
							int count = A_1.Cells.Count;
							int num6 = count - A_0.Count;
							float num4 = num / (float)num6;
							num3 = 0;
							num2 = 6;
							continue;
						}
						case 3:
							goto IL_00AF;
						case 4:
							if (num3 >= A_1.Cells.Count)
							{
								num2 = 5;
								continue;
							}
							num2 = 7;
							continue;
						case 5:
							return;
						case 6:
							goto IL_00AF;
						case 7:
							if (!A_0.Contains(num3))
							{
								num2 = 0;
								continue;
							}
							goto IL_01C5;
						}
						break;
						IL_00AF:
						num2 = 4;
						continue;
						IL_01C5:
						num3++;
						if (true)
						{
						}
						num2 = 3;
					}
				}
				return;
			}
		}

		// Token: 0x06003578 RID: 13688 RVA: 0x0032272C File Offset: 0x0032172C
		private void ᜀ(Table A_0, float A_1)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					if (true)
					{
					}
					int num = 0;
					int num2 = 0;
					int num3 = 15;
					for (;;)
					{
						int num4;
						int num5;
						float num6;
						switch (num3)
						{
						case 0:
							goto IL_0081;
						case 1:
							if (num4 >= A_0.Rows.Count)
							{
								num3 = 10;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0095;
							default:
								if (false)
								{
								}
								num5 = 0;
								num3 = 17;
								continue;
							}
							break;
						case 2:
							goto IL_01B3;
						case 3:
							num3 = 9;
							continue;
						case 4:
							num6 = A_1 / (float)num;
							num4 = 0;
							num3 = 7;
							continue;
						case 5:
							goto IL_0118;
						case 6:
						{
							int count;
							num = count;
							num3 = 12;
							continue;
						}
						case 7:
							goto IL_01B3;
						case 8:
							num4++;
							num3 = 2;
							continue;
						case 9:
							if (A_0.Rows[num4].Cells[num5].Width == 3f)
							{
								num3 = 5;
								continue;
							}
							goto IL_0081;
						case 10:
							goto IL_01DD;
						case 11:
							if ((double)A_0.Rows[num4].Cells[num5].Width != 0.0)
							{
								num3 = 3;
								continue;
							}
							goto IL_0118;
						case 12:
							goto IL_00DC;
						case 13:
						{
							int count;
							if (num < count)
							{
								num3 = 6;
								continue;
							}
							goto IL_00DC;
						}
						case 14:
						{
							if (num2 >= A_0.Rows.Count)
							{
								num3 = 4;
								continue;
							}
							int count = A_0.Rows[num2].Cells.Count;
							num3 = 13;
							continue;
						}
						case 15:
							goto IL_0212;
						case 16:
							if (num5 >= A_0.Rows[num4].Cells.Count)
							{
								num3 = 8;
								continue;
							}
							goto IL_0095;
						case 17:
							goto IL_0240;
						case 18:
							goto IL_0240;
						case 19:
							goto IL_0212;
						}
						break;
						IL_0081:
						num5++;
						num3 = 18;
						continue;
						IL_0095:
						num3 = 11;
						continue;
						IL_00DC:
						num2++;
						num3 = 19;
						continue;
						IL_0118:
						A_0.Rows[num4].Cells[num5].Width = (float)A_0.Rows[num4].Cells[num5].Colspan * num6;
						A_0.TableGrid[num5 + 1] = A_0.TableGrid[num5] + A_0.Rows[num4].Cells[num5].Width * 20f;
						num3 = 0;
						continue;
						IL_01B3:
						num3 = 1;
						continue;
						IL_0212:
						num3 = 14;
						continue;
						IL_0240:
						num3 = 16;
					}
				}
				IL_01DD:
				A_0.ᜑ();
				return;
			}
		}

		// Token: 0x06003579 RID: 13689 RVA: 0x00322A54 File Offset: 0x00321A54
		private void ᜀ(Table A_0)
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

		// Token: 0x0600357A RID: 13690 RVA: 0x00322A90 File Offset: 0x00321A90
		internal void ᜀ()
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
			this.ᜁ.Add(1f);
			this.ᜃ();
		}

		// Token: 0x0600357B RID: 13691 RVA: 0x00322AE8 File Offset: 0x00321AE8
		internal void ᜁ(int A_0)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜀ();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003C;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				case 1:
					return;
				}
				goto IL_0026;
				IL_003C:
				num = 0;
				continue;
				IL_0026:
				if (true)
				{
				}
				if (this.ᜁ.Count < A_0)
				{
					goto IL_003C;
				}
				break;
			}
		}

		// Token: 0x0600357C RID: 13692 RVA: 0x00322B68 File Offset: 0x00321B68
		internal void ᜀ(int A_0, int A_1, int A_2, int A_3)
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
			this.ᜆ.ᜀ(A_0, A_1, A_2, A_3);
		}

		// Token: 0x0600357D RID: 13693 RVA: 0x00322BB4 File Offset: 0x00321BB4
		internal int ᜀ(int A_0)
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
			return this.ᜆ.ᜀ(A_0);
		}

		// Token: 0x040028C4 RID: 10436
		private int ᜀ;

		// Token: 0x040028C5 RID: 10437
		internal ArrayList ᜁ = new ArrayList();

		// Token: 0x040028C6 RID: 10438
		private Queue<int> ᜂ = new Queue<int>();

		// Token: 0x040028C7 RID: 10439
		internal float ᜃ;

		// Token: 0x040028C8 RID: 10440
		internal float ᜄ;

		// Token: 0x040028C9 RID: 10441
		private ArrayList ᜅ = new ArrayList();

		// Token: 0x040028CA RID: 10442
		private spr\u1DE8.ᜁ.ᜀ ᜆ = new spr\u1DE8.ᜁ.ᜀ();

		// Token: 0x040028CB RID: 10443
		private Dictionary<int, ArrayList> ᜇ = new Dictionary<int, ArrayList>();

		// Token: 0x020003B3 RID: 947
		internal class ᜀ
		{
			// Token: 0x0600357E RID: 13694 RVA: 0x00322BFC File Offset: 0x00321BFC
			public ᜀ()
			{
				this.ᜀ = new List<List<ushort>>();
				this.ᜁ = 16;
			}

			// Token: 0x0600357F RID: 13695 RVA: 0x00322C24 File Offset: 0x00321C24
			internal void ᜀ(int A_0, int A_1, int A_2, int A_3)
			{
				switch (0)
				{
				default:
					for (;;)
					{
						int num = A_1 + A_3 - 1;
						int num2 = A_1 / this.ᜁ;
						int num3 = A_1 % this.ᜁ;
						int num4 = num / this.ᜁ;
						int num5 = num % this.ᜁ;
						int num6 = A_0 + A_2 - 1;
						int num7 = 20;
						for (;;)
						{
							int num8;
							List<ushort> list;
							int num10;
							switch (num7)
							{
							case 0:
								return;
							case 1:
								goto IL_0250;
							case 2:
								if (num8 > num6)
								{
									num7 = 0;
									continue;
								}
								list = this.ᜀ[num8];
								num7 = 17;
								continue;
							case 3:
								num7 = 22;
								continue;
							case 4:
							{
								int num9 = num3;
								num7 = 8;
								continue;
							}
							case 5:
								num8 = A_0;
								num7 = 6;
								continue;
							case 6:
								goto IL_0250;
							case 7:
								goto IL_0212;
							case 8:
								goto IL_00E5;
							case 9:
							{
								int num9;
								if (num9 > num5)
								{
									num7 = 3;
									continue;
								}
								num10 |= 1 << this.ᜁ - num9 - 1;
								num9++;
								num7 = 18;
								continue;
							}
							case 10:
								num10 = (int)list[num2];
								num7 = 15;
								continue;
							case 11:
								goto IL_0276;
							case 12:
								goto IL_0212;
							case 13:
								if (list.Count > num4)
								{
									num7 = 10;
									continue;
								}
								list.Add(0);
								num7 = 11;
								continue;
							case 14:
							{
								int num11;
								if (num11 < num4)
								{
									list[num11] = ushort.MaxValue;
									num11++;
									num7 = 12;
									continue;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0327;
								default:
									if (false)
									{
									}
									num7 = 19;
									continue;
								}
								break;
							}
							case 15:
							{
								if (num2 == num4)
								{
									num7 = 4;
									continue;
								}
								num10 |= (1 << this.ᜁ - num3) - 1;
								int num11 = num2 + 1;
								num7 = 7;
								continue;
							}
							case 16:
								goto IL_01C9;
							case 17:
								goto IL_0276;
							case 18:
								goto IL_0327;
							case 19:
							{
								int num12 = (int)list[num4];
								num12 |= ~((1 << this.ᜁ - num5 - 1) - 1);
								list[num4] = (ushort)num12;
								num7 = 16;
								continue;
							}
							case 20:
								goto IL_0170;
							case 21:
								goto IL_0170;
							case 22:
								goto IL_01C9;
							case 23:
								if (this.ᜀ.Count > num6)
								{
									num7 = 5;
									continue;
								}
								this.ᜀ.Add(new List<ushort>());
								num7 = 21;
								continue;
							}
							break;
							IL_00E5:
							num7 = 9;
							continue;
							IL_0327:
							goto IL_00E5;
							IL_0170:
							if (true)
							{
							}
							num7 = 23;
							continue;
							IL_01C9:
							list[num2] = (ushort)num10;
							num8++;
							num7 = 1;
							continue;
							IL_0212:
							num7 = 14;
							continue;
							IL_0250:
							num7 = 2;
							continue;
							IL_0276:
							num7 = 13;
						}
					}
					return;
				}
			}

			// Token: 0x06003580 RID: 13696 RVA: 0x00322F70 File Offset: 0x00321F70
			internal int ᜀ(int A_0)
			{
				switch (0)
				{
				default:
				{
					int num = 7;
					int num2;
					List<ushort> list;
					int num4;
					for (;;)
					{
						switch (num)
						{
						case 0:
							return 0;
						case 1:
							goto IL_00DD;
						case 2:
							goto IL_00B8;
						case 3:
							goto IL_00BC;
						case 4:
						{
							if (num2 >= list.Count)
							{
								num = 1;
								continue;
							}
							ushort num3 = list[num2];
							num4 = this.ᜀ(num3);
							num = 5;
							continue;
						}
						case 5:
							if (num4 != -1)
							{
								num = 2;
								continue;
							}
							num2++;
							num = 3;
							continue;
						case 6:
							goto IL_00BC;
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
							if (this.ᜀ.Count <= A_0)
							{
								if (true)
								{
								}
								num = 0;
								continue;
							}
							break;
						}
						list = this.ᜀ[A_0];
						num2 = 0;
						num = 6;
						continue;
						IL_00BC:
						num = 4;
					}
					return 0;
					IL_00B8:
					return num2 * this.ᜁ + num4;
					IL_00DD:
					return list.Count * this.ᜁ;
				}
				}
			}

			// Token: 0x06003581 RID: 13697 RVA: 0x0032309C File Offset: 0x0032209C
			private int ᜀ(ushort A_0)
			{
				int num4;
				for (;;)
				{
					IL_0000:
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (true)
							{
							}
							goto IL_00AC;
						case 1:
							goto IL_0112;
						case 3:
						{
							ushort num3;
							ushort num2 = num3;
							num4 += 8;
							num = 11;
							continue;
						}
						case 4:
						{
							ushort num2;
							if ((num2 & 1) > 0)
							{
								num = 15;
								continue;
							}
							goto IL_01DB;
						}
						case 5:
						{
							ushort num3;
							ushort num2;
							if ((num3 = (ushort)(num2 >> 1)) > 0)
							{
								num = 17;
								continue;
							}
							goto IL_00AC;
						}
						case 6:
							goto IL_0076;
						case 7:
						{
							ushort num3;
							ushort num2 = num3;
							num4 += 2;
							num = 6;
							continue;
						}
						case 8:
						{
							ushort num3;
							ushort num2;
							if ((num3 = (ushort)(num2 >> 2)) > 0)
							{
								num = 7;
								continue;
							}
							goto IL_0076;
						}
						case 9:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0000;
							default:
							{
								if (false)
								{
								}
								ushort num3;
								if (num3 > 0)
								{
									num = 3;
									continue;
								}
								goto IL_0117;
							}
							}
							break;
						case 10:
						{
							ushort num3;
							ushort num2 = num3;
							num4 += 4;
							num = 14;
							continue;
						}
						case 11:
							goto IL_0117;
						case 12:
						{
							if (A_0 == 65535)
							{
								num = 13;
								continue;
							}
							num4 = 0;
							ushort num2 = ~A_0;
							ushort num3 = (ushort)(num2 >> 8);
							num = 9;
							continue;
						}
						case 13:
							return -1;
						case 14:
							goto IL_019C;
						case 15:
							num4++;
							num = 1;
							continue;
						case 16:
						{
							ushort num3;
							ushort num2;
							if ((num3 = (ushort)(num2 >> 4)) > 0)
							{
								num = 10;
								continue;
							}
							goto IL_019C;
						}
						case 17:
						{
							ushort num3;
							ushort num2 = num3;
							num4++;
							num = 0;
							continue;
						}
						case 18:
							return 0;
						}
						if (A_0 == 0)
						{
							num = 18;
							continue;
						}
						num = 12;
						continue;
						IL_0076:
						num = 5;
						continue;
						IL_00AC:
						num = 4;
						continue;
						IL_0117:
						num = 16;
						continue;
						IL_019C:
						num = 8;
					}
				}
				return 0;
				IL_0112:
				IL_01DB:
				return this.ᜁ - num4;
			}

			// Token: 0x040028CC RID: 10444
			private List<List<ushort>> ᜀ;

			// Token: 0x040028CD RID: 10445
			private int ᜁ;
		}
	}

	// Token: 0x020003B4 RID: 948
	internal class ᜂ
	{
		// Token: 0x06003582 RID: 13698 RVA: 0x0032328C File Offset: 0x0032228C
		internal bool ᜋ()
		{
			if (this.ᜀ(2))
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
					break;
				}
				return (bool)this.ᜑ[2];
			}
			return false;
		}

		// Token: 0x06003583 RID: 13699 RVA: 0x003232E8 File Offset: 0x003222E8
		internal void ᜄ(bool A_0)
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
			this.ᜀ(2, A_0);
		}

		// Token: 0x06003584 RID: 13700 RVA: 0x0032332C File Offset: 0x0032232C
		internal bool ᜆ()
		{
			if (this.ᜀ(4))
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
				return (bool)this.ᜑ[4];
			}
			return false;
		}

		// Token: 0x06003585 RID: 13701 RVA: 0x00323388 File Offset: 0x00322388
		internal void ᜂ(bool A_0)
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
			this.ᜀ(4, A_0);
		}

		// Token: 0x06003586 RID: 13702 RVA: 0x003233CC File Offset: 0x003223CC
		internal bool ᜃ()
		{
			if (this.ᜀ(3))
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
					break;
				}
				return (bool)this.ᜑ[3];
			}
			return false;
		}

		// Token: 0x06003587 RID: 13703 RVA: 0x00323428 File Offset: 0x00322428
		internal void ᜀ(bool A_0)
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
			this.ᜀ(3, A_0);
		}

		// Token: 0x06003588 RID: 13704 RVA: 0x0032346C File Offset: 0x0032246C
		public bool ᜂ()
		{
			if (this.ᜀ(5))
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
					break;
				}
				return (bool)this.ᜑ[5];
			}
			return false;
		}

		// Token: 0x06003589 RID: 13705 RVA: 0x003234C8 File Offset: 0x003224C8
		public void ᜃ(bool A_0)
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
			this.ᜀ(5, A_0);
		}

		// Token: 0x0600358A RID: 13706 RVA: 0x0032350C File Offset: 0x0032250C
		public Color ᜄ()
		{
			if (this.ᜀ(6))
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0039;
				}
				if (false)
				{
				}
				IL_0039:
				return (Color)this.ᜑ[6];
			}
			return Color.Empty;
		}

		// Token: 0x0600358B RID: 13707 RVA: 0x0032356C File Offset: 0x0032256C
		public void ᜀ(Color A_0)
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
			this.ᜀ(6, A_0);
		}

		// Token: 0x0600358C RID: 13708 RVA: 0x003235B4 File Offset: 0x003225B4
		public Color ᜍ()
		{
			if (true)
			{
			}
			if (this.ᜀ(7))
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0039;
				}
				if (false)
				{
				}
				IL_0039:
				return (Color)this.ᜑ[7];
			}
			return Color.Empty;
		}

		// Token: 0x0600358D RID: 13709 RVA: 0x00323614 File Offset: 0x00322614
		public void ᜁ(Color A_0)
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
			this.ᜀ(7, A_0);
		}

		// Token: 0x0600358E RID: 13710 RVA: 0x0032365C File Offset: 0x0032265C
		public string ᜅ()
		{
			if (this.ᜀ(1))
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0039;
				}
				if (false)
				{
				}
				IL_0039:
				return (string)this.ᜑ[1];
			}
			return string.Empty;
		}

		// Token: 0x0600358F RID: 13711 RVA: 0x003236BC File Offset: 0x003226BC
		public void ᜀ(string A_0)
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
			this.ᜀ(1, A_0);
		}

		// Token: 0x06003590 RID: 13712 RVA: 0x00323700 File Offset: 0x00322700
		public float ᜁ()
		{
			if (this.ᜀ(0))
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
					break;
				}
				return (float)this.ᜑ[0];
			}
			return 12f;
		}

		// Token: 0x06003591 RID: 13713 RVA: 0x00323760 File Offset: 0x00322760
		public void ᜁ(float A_0)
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
			this.ᜀ(0, A_0);
		}

		// Token: 0x06003592 RID: 13714 RVA: 0x003237A8 File Offset: 0x003227A8
		public float ᜉ()
		{
			if (this.ᜀ(8))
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
				return (float)this.ᜑ[8];
			}
			return -1f;
		}

		// Token: 0x06003593 RID: 13715 RVA: 0x00323808 File Offset: 0x00322808
		public void ᜄ(float A_0)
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
			this.ᜀ(8, A_0);
		}

		// Token: 0x06003594 RID: 13716 RVA: 0x00323850 File Offset: 0x00322850
		public bool ᜀ()
		{
			if (this.ᜀ(9))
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
				return (bool)this.ᜑ[9];
			}
			if (true)
			{
			}
			return false;
		}

		// Token: 0x06003595 RID: 13717 RVA: 0x003238AC File Offset: 0x003228AC
		public void ᜁ(bool A_0)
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
			this.ᜀ(9, A_0);
		}

		// Token: 0x06003596 RID: 13718 RVA: 0x003238F0 File Offset: 0x003228F0
		public HorizontalAlignment ᜌ()
		{
			if (this.ᜀ(10))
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
					break;
				}
				return (HorizontalAlignment)this.ᜑ[10];
			}
			return HorizontalAlignment.Left;
		}

		// Token: 0x06003597 RID: 13719 RVA: 0x0032394C File Offset: 0x0032294C
		public void ᜀ(HorizontalAlignment A_0)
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
			this.ᜀ(10, A_0);
		}

		// Token: 0x06003598 RID: 13720 RVA: 0x00323998 File Offset: 0x00322998
		public float ᜎ()
		{
			if (true)
			{
			}
			if (this.ᜀ(12))
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003A;
				}
				if (false)
				{
				}
				IL_003A:
				return (float)this.ᜑ[12];
			}
			return 0f;
		}

		// Token: 0x06003599 RID: 13721 RVA: 0x003239F8 File Offset: 0x003229F8
		public void ᜀ(float A_0)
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
			this.ᜀ(12, A_0);
		}

		// Token: 0x0600359A RID: 13722 RVA: 0x00323A44 File Offset: 0x00322A44
		public float ᜇ()
		{
			if (this.ᜀ(15))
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
				return (float)this.ᜑ[15];
			}
			if (true)
			{
			}
			return 0f;
		}

		// Token: 0x0600359B RID: 13723 RVA: 0x00323AA4 File Offset: 0x00322AA4
		public void ᜆ(float A_0)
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
			this.ᜀ(15, A_0);
		}

		// Token: 0x0600359C RID: 13724 RVA: 0x00323AF0 File Offset: 0x00322AF0
		public float ᜐ()
		{
			if (this.ᜀ(14))
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003A;
				}
				if (false)
				{
				}
				IL_003A:
				return (float)this.ᜑ[14];
			}
			return 0f;
		}

		// Token: 0x0600359D RID: 13725 RVA: 0x00323B50 File Offset: 0x00322B50
		public void ᜂ(float A_0)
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
			this.ᜀ(14, A_0);
		}

		// Token: 0x0600359E RID: 13726 RVA: 0x00323B9C File Offset: 0x00322B9C
		public float ᜑ()
		{
			if (this.ᜀ(11))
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
				return (float)this.ᜑ[11];
			}
			return 0f;
		}

		// Token: 0x0600359F RID: 13727 RVA: 0x00323BFC File Offset: 0x00322BFC
		public void ᜃ(float A_0)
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
			this.ᜀ(11, A_0);
		}

		// Token: 0x060035A0 RID: 13728 RVA: 0x00323C48 File Offset: 0x00322C48
		public float ᜏ()
		{
			if (true)
			{
			}
			if (this.ᜀ(13))
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003A;
				}
				if (false)
				{
				}
				IL_003A:
				return (float)this.ᜑ[13];
			}
			return -1f;
		}

		// Token: 0x060035A1 RID: 13729 RVA: 0x00323CA8 File Offset: 0x00322CA8
		public void ᜅ(float A_0)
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
			this.ᜀ(13, A_0);
		}

		// Token: 0x060035A2 RID: 13730 RVA: 0x00323CF4 File Offset: 0x00322CF4
		public SubSuperScript ᜊ()
		{
			if (this.ᜀ(16))
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003A;
				}
				if (false)
				{
				}
				IL_003A:
				return (SubSuperScript)this.ᜑ[16];
			}
			return SubSuperScript.None;
		}

		// Token: 0x060035A3 RID: 13731 RVA: 0x00323D50 File Offset: 0x00322D50
		public void ᜀ(SubSuperScript A_0)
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
			this.ᜀ(16, A_0);
		}

		// Token: 0x060035A4 RID: 13732 RVA: 0x00323D9C File Offset: 0x00322D9C
		internal ᜂ()
		{
			this.ᜑ = new Dictionary<int, object>();
		}

		// Token: 0x060035A5 RID: 13733 RVA: 0x00323DC8 File Offset: 0x00322DC8
		public spr\u1DE8.ᜂ ᜈ()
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
			return new spr\u1DE8.ᜂ
			{
				ᜑ = new Dictionary<int, object>(this.ᜑ),
				\u1712 = this.\u1712,
				\u1713 = this.\u1713,
				\u1715 = this.\u1715
			};
		}

		// Token: 0x060035A6 RID: 13734 RVA: 0x00323E40 File Offset: 0x00322E40
		private void ᜀ(int A_0, bool A_1)
		{
			if (!this.ᜑ.ContainsKey(A_0))
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003E;
				}
				if (false)
				{
				}
				IL_003E:
				this.ᜑ.Add(A_0, A_1);
				return;
			}
			this.ᜑ[A_0] = A_1;
		}

		// Token: 0x060035A7 RID: 13735 RVA: 0x00323EB0 File Offset: 0x00322EB0
		internal bool ᜀ(int A_0)
		{
			if (this.ᜑ.ContainsKey(A_0))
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
					break;
				}
				return true;
			}
			return false;
		}

		// Token: 0x060035A8 RID: 13736 RVA: 0x00323F00 File Offset: 0x00322F00
		private void ᜀ(int A_0, object A_1)
		{
			if (true)
			{
			}
			if (!this.ᜑ.ContainsKey(A_0))
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003E;
				}
				if (false)
				{
				}
				IL_003E:
				this.ᜑ.Add(A_0, A_1);
				return;
			}
			this.ᜑ[A_0] = A_1;
		}

		// Token: 0x040028CE RID: 10446
		internal const short ᜀ = 0;

		// Token: 0x040028CF RID: 10447
		internal const short ᜁ = 1;

		// Token: 0x040028D0 RID: 10448
		internal const short ᜂ = 2;

		// Token: 0x040028D1 RID: 10449
		internal const short ᜃ = 3;

		// Token: 0x040028D2 RID: 10450
		internal const short ᜄ = 4;

		// Token: 0x040028D3 RID: 10451
		internal const short ᜅ = 5;

		// Token: 0x040028D4 RID: 10452
		internal const short ᜆ = 6;

		// Token: 0x040028D5 RID: 10453
		internal const short ᜇ = 7;

		// Token: 0x040028D6 RID: 10454
		internal const short ᜈ = 8;

		// Token: 0x040028D7 RID: 10455
		internal const short ᜉ = 9;

		// Token: 0x040028D8 RID: 10456
		internal const short ᜊ = 10;

		// Token: 0x040028D9 RID: 10457
		internal const short ᜋ = 11;

		// Token: 0x040028DA RID: 10458
		internal const short ᜌ = 12;

		// Token: 0x040028DB RID: 10459
		internal const short ᜍ = 13;

		// Token: 0x040028DC RID: 10460
		internal const short ᜎ = 14;

		// Token: 0x040028DD RID: 10461
		internal const short ᜏ = 15;

		// Token: 0x040028DE RID: 10462
		internal const short ᜐ = 16;

		// Token: 0x040028DF RID: 10463
		private Dictionary<int, object> ᜑ;

		// Token: 0x040028E0 RID: 10464
		public bool \u1712;

		// Token: 0x040028E1 RID: 10465
		public bool \u1713;

		// Token: 0x040028E2 RID: 10466
		public BuiltinStyle \u1714;

		// Token: 0x040028E3 RID: 10467
		public spr\u1DE8.ᜀ \u1715 = new spr\u1DE8.ᜀ(null);
	}

	// Token: 0x020003B5 RID: 949
	internal class ᜀ
	{
		// Token: 0x060035A9 RID: 13737 RVA: 0x00323F68 File Offset: 0x00322F68
		public ᜀ(spr\u1DE8.ᜀ A_0)
		{
			this.ᜏ = A_0;
		}

		// Token: 0x060035AA RID: 13738 RVA: 0x00323FF0 File Offset: 0x00322FF0
		internal void ᜀ(string A_0, string A_1)
		{
			int num = 12;
			spr\u1DE8 spr_u1DE;
			for (;;)
			{
				spr_u1DE = new spr\u1DE8();
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						spr᧓.\u17D1 = new Dictionary<string, int>(20)
						{
							{
								ClipboardData.b("\u1071\u1b73ѵᱷό\u0e7b卽\ue37f\ued81\ue883\ue985慎", num),
								0
							},
							{
								ClipboardData.b("\u1071\u1b73ѵᱷό\u0e7b卽\uec7f\ue781\ue283\uf285ꖇ\ue989\ue38b\ue28dﾏ\ue091", num),
								1
							},
							{
								ClipboardData.b("\u1071\u1b73ѵᱷό\u0e7b卽\uf27f\ueb81\ue383\uee85ﲇ\ua789\uef8b\ue18dﲏ\ufd91\ue693", num),
								2
							},
							{
								ClipboardData.b("\u1071\u1b73ѵᱷό\u0e7b卽\uf47f\ued81\uf483ꮅ\ueb87\ue589\ue08b\ue18d\ue28f", num),
								3
							},
							{
								ClipboardData.b("\u1071\u1b73ѵᱷό\u0e7b卽\ue27f\ued81\uf083\uf285\ue787\ue789ꆋ\ued8dﾏﺑﮓ\ue495", num),
								4
							},
							{
								ClipboardData.b("\u1071\u1b73ѵᱷό\u0e7b卽\uf77f\ueb81\ue083\uf285\ue087", num),
								5
							},
							{
								ClipboardData.b("\u1071\u1b73ѵᱷό\u0e7b卽\uec7f\ue781\ue283\uf285ꖇﶉ\ue58b\uea8d\ue48f晴", num),
								6
							},
							{
								ClipboardData.b("\u1071\u1b73ѵᱷό\u0e7b卽\uf27f\ueb81\ue383\uee85ﲇ\ua789ﮋ\ue78d\uf48f\ue691ﲓ", num),
								7
							},
							{
								ClipboardData.b("\u1071\u1b73ѵᱷό\u0e7b卽\uf47f\ued81\uf483ꮅﾇ\ue389\ue88b揄\uf88f", num),
								8
							},
							{
								ClipboardData.b("\u1071\u1b73ѵᱷό\u0e7b卽\ue27f\ued81\uf083\uf285\ue787\ue789ꆋ轢憐\uf691\ue093ﺕ", num),
								9
							},
							{
								ClipboardData.b("\u1071\u1b73ѵᱷό\u0e7b卽\uf37f\uf681ﶃ\uea85\ued87", num),
								10
							},
							{
								ClipboardData.b("\u1071\u1b73ѵᱷό\u0e7b卽\uec7f\ue781\ue283\uf285ꖇ黎\uf88b\uf78dﲏ\uf791", num),
								11
							},
							{
								ClipboardData.b("\u1071\u1b73ѵᱷό\u0e7b卽\uf27f\ueb81\ue383\uee85ﲇ\ua789ﾋ揄\ue98fﺑ\uf193", num),
								12
							},
							{
								ClipboardData.b("\u1071\u1b73ѵᱷό\u0e7b卽\uf47f\ued81\uf483ꮅﮇﺉ\uf58b\ue28d\uf58f", num),
								13
							},
							{
								ClipboardData.b("\u1071\u1b73ѵᱷό\u0e7b卽\ue27f\ued81\uf083\uf285\ue787\ue789ꆋﶍ\ue48f\ueb91\uf893\uf395", num),
								14
							},
							{
								ClipboardData.b("\u1071\u1b73ѵᱷό\u0e7b卽\ue27f\ued81\uf083\uf285\ue787\ue789", num),
								15
							},
							{
								ClipboardData.b("\u1071\u1b73ѵᱷό\u0e7b卽\uf47f\ued81\uf483", num),
								16
							},
							{
								ClipboardData.b("\u1071\u1b73ѵᱷό\u0e7b卽\uec7f\ue781\ue283\uf285", num),
								17
							},
							{
								ClipboardData.b("\u1071\u1b73ѵᱷό\u0e7b卽\uf27f\ueb81\ue383\uee85ﲇ", num),
								18
							},
							{
								ClipboardData.b("\u1071\u1b73ѵᱷό\u0e7b", num),
								19
							}
						};
						num2 = 1;
						continue;
					case 1:
						goto IL_0094;
					case 2:
					{
						int num3;
						if (spr᧓.\u17D1.TryGetValue(A_0, out num3))
						{
							if (true)
							{
							}
							num2 = 8;
							continue;
						}
						return;
					}
					case 3:
						if (A_0 != null)
						{
							num2 = 9;
							continue;
						}
						return;
					case 4:
						for (;;)
						{
							int num3;
							switch (num3)
							{
							case 0:
								goto IL_01D6;
							case 1:
								goto IL_0102;
							case 2:
								goto IL_02D0;
							case 3:
								goto IL_0254;
							case 4:
								goto IL_01A2;
							case 5:
								goto IL_028A;
							case 6:
								goto IL_0298;
							case 7:
								goto IL_00F4;
							case 8:
								goto IL_006A;
							case 9:
								goto IL_04C2;
							case 10:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									continue;
								default:
									goto IL_02BC;
								}
								break;
							case 11:
								goto IL_00CB;
							case 12:
								goto IL_005C;
							case 13:
								goto IL_027C;
							case 14:
								goto IL_04AA;
							case 15:
								goto IL_0079;
							case 16:
								goto IL_010F;
							case 17:
								goto IL_0261;
							case 18:
								goto IL_00D9;
							case 19:
								goto IL_012A;
							}
							goto Block_4;
						}
						IL_012A:
						this.ᜀ(A_1, ref this.ᜄ, ref this.ᜌ, ref this.ᜈ, spr_u1DE);
						this.ᜀ(A_1, ref this.ᜆ, ref this.ᜎ, ref this.ᜊ, spr_u1DE);
						this.ᜀ(A_1, ref this.ᜃ, ref this.ᜋ, ref this.ᜇ, spr_u1DE);
						this.ᜀ(A_1, ref this.ᜅ, ref this.ᜍ, ref this.ᜉ, spr_u1DE);
						num2 = 6;
						continue;
						Block_4:
						num2 = 7;
						continue;
					case 5:
						if (spr᧓.\u17D1 == null)
						{
							num2 = 0;
							continue;
						}
						goto IL_0094;
					case 6:
						goto IL_019D;
					case 7:
						return;
					case 8:
						num2 = 4;
						continue;
					case 9:
						num2 = 5;
						continue;
					}
					break;
					IL_0094:
					num2 = 2;
				}
			}
			IL_005C:
			this.ᜊ = this.ᜀ(A_1);
			return;
			IL_006A:
			this.ᜋ = spr_u1DE.ᜆ(A_1);
			return;
			IL_0079:
			this.ᜀ(A_1, ref this.ᜄ, ref this.ᜌ, ref this.ᜈ, spr_u1DE);
			return;
			IL_00CB:
			this.ᜉ = this.ᜀ(A_1);
			return;
			IL_00D9:
			this.ᜀ(A_1, ref this.ᜆ, ref this.ᜎ, ref this.ᜊ, spr_u1DE);
			return;
			IL_00F4:
			this.ᜎ = spr_u1DE.ᜆ(A_1);
			return;
			IL_0102:
			this.ᜅ = spr᱈.ᜀ(A_1);
			return;
			IL_010F:
			this.ᜀ(A_1, ref this.ᜃ, ref this.ᜋ, ref this.ᜇ, spr_u1DE);
			return;
			IL_019D:
			return;
			IL_01A2:
			this.ᜄ = spr᱈.ᜀ(A_1);
			return;
			IL_01D6:
			this.ᜀ = spr᱈.ᜀ(A_1);
			return;
			IL_0254:
			this.ᜃ = spr᱈.ᜀ(A_1);
			return;
			IL_0261:
			this.ᜀ(A_1, ref this.ᜅ, ref this.ᜍ, ref this.ᜉ, spr_u1DE);
			return;
			IL_027C:
			this.ᜇ = this.ᜀ(A_1);
			return;
			IL_028A:
			this.ᜁ = spr_u1DE.ᜆ(A_1);
			return;
			IL_0298:
			this.ᜍ = spr_u1DE.ᜆ(A_1);
			return;
			IL_02BC:
			if (false)
			{
			}
			this.ᜂ = this.ᜀ(A_1);
			return;
			IL_02D0:
			this.ᜆ = spr᱈.ᜀ(A_1);
			return;
			IL_04AA:
			this.ᜈ = this.ᜀ(A_1);
			return;
			IL_04C2:
			this.ᜌ = spr_u1DE.ᜆ(A_1);
		}

		// Token: 0x060035AB RID: 13739 RVA: 0x003244D0 File Offset: 0x003234D0
		private void ᜀ(string A_0, ref Color A_1, ref float A_2, ref BorderStyle A_3, spr\u1DE8 A_4)
		{
			int num = 6;
			switch (0)
			{
			default:
				for (;;)
				{
					string[] array = new string[]
					{
						ClipboardData.b("\u086b\u0f6d\u036f\u1a71ᅳት", num),
						ClipboardData.b("\u086bŭѯٱᅳት", num),
						ClipboardData.b("\u086bŭկ\u1071ᡳ፵", num),
						ClipboardData.b("୫ᱭὯᵱɳ፵", num),
						ClipboardData.b("իm\u036f\u1771s", num),
						ClipboardData.b("\u036b\u1b6dѯűᅳɵ", num),
						ClipboardData.b("ṫݭᑯᕱᅳ", num),
						ClipboardData.b("Ὣŭᱯ\u1b71\u1073", num),
						ClipboardData.b("ѫݭᑯᙱᅳᡵ", num),
						ClipboardData.b("ɫŭṯ\u1771", num)
					};
					string[] array2 = A_0.Split(new char[] { ' ' });
					int num2 = 0;
					int num3 = 4;
					for (;;)
					{
						int num7;
						switch (num3)
						{
						case 0:
							goto IL_0316;
						case 1:
						{
							array2[num2] = array2[num2].Replace(ClipboardData.b("佫", num), string.Empty);
							int num4 = int.Parse(array2[num2].Substring(0, 2), NumberStyles.AllowHexSpecifier);
							int num5 = int.Parse(array2[num2].Substring(2, 2), NumberStyles.AllowHexSpecifier);
							int num6 = int.Parse(array2[num2].Substring(4, 2), NumberStyles.AllowHexSpecifier);
							A_1 = Color.FromArgb(num4, num5, num6);
							num3 = 0;
							continue;
						}
						case 2:
							if (this.ᜐ)
							{
								num3 = 5;
								continue;
							}
							A_1 = spr᱈.ᜀ(array2[num2]);
							if (true)
							{
							}
							num3 = 7;
							continue;
						case 3:
							goto IL_02A0;
						case 4:
							goto IL_02A0;
						case 5:
							A_3 = this.ᜀ(array2[num2]);
							this.ᜐ = false;
							num3 = 17;
							continue;
						case 6:
							this.ᜐ = true;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0314;
							default:
								if (false)
								{
								}
								num3 = 15;
								continue;
							}
							break;
						case 7:
							goto IL_0316;
						case 8:
							goto IL_0314;
						case 9:
						{
							string[] array3;
							if (num7 >= array3.Length)
							{
								num3 = 14;
								continue;
							}
							string text = array3[num7];
							num3 = 12;
							continue;
						}
						case 10:
							return;
						case 11:
							if (array2[num2].StartsWith(ClipboardData.b("佫", num)))
							{
								num3 = 1;
								continue;
							}
							num3 = 16;
							continue;
						case 12:
						{
							string text;
							if (array2[num2] == text)
							{
								num3 = 6;
								continue;
							}
							goto IL_0185;
						}
						case 13:
							if (num2 >= array2.Length)
							{
								num3 = 10;
								continue;
							}
							num3 = 11;
							continue;
						case 14:
							num3 = 2;
							continue;
						case 15:
							goto IL_0185;
						case 16:
						{
							if (A_4.ᜇ(array2[num2]))
							{
								num3 = 18;
								continue;
							}
							string[] array3 = array;
							num7 = 0;
							num3 = 19;
							continue;
						}
						case 17:
							goto IL_0316;
						case 18:
							A_2 = A_4.ᜆ(array2[num2]);
							num3 = 8;
							continue;
						case 19:
							goto IL_032D;
						case 20:
							goto IL_032D;
						}
						break;
						IL_0185:
						num7++;
						num3 = 20;
						continue;
						IL_02A0:
						num3 = 13;
						continue;
						IL_0316:
						num2++;
						num3 = 3;
						continue;
						IL_0314:
						goto IL_0316;
						IL_032D:
						num3 = 9;
					}
				}
				return;
			}
		}

		// Token: 0x060035AC RID: 13740 RVA: 0x003248B0 File Offset: 0x003238B0
		internal void ᜀ(RowFormat A_0)
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜀ(A_0.Borders, this.ᜀ);
					num = 13;
					continue;
				case 1:
					if (this.ᜁ == -1f)
					{
						num = 2;
						continue;
					}
					goto IL_015E;
				case 2:
					this.ᜀ(A_0.Borders, 1f);
					num = 6;
					continue;
				case 3:
					goto IL_0198;
				case 5:
					goto IL_0198;
				case 6:
					goto IL_015E;
				case 7:
					if (this.ᜂ == BorderStyle.None)
					{
						goto IL_015E;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0111;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num = 12;
						continue;
					}
					break;
				case 8:
					goto IL_0111;
				case 9:
					if (this.ᜀ != Color.Empty)
					{
						num = 0;
						continue;
					}
					goto IL_0255;
				case 10:
					if (this.ᜀ == Color.Empty)
					{
						num = 11;
						continue;
					}
					goto IL_0198;
				case 11:
					this.ᜀ(A_0.Borders, Color.Silver);
					num = 3;
					continue;
				case 12:
					this.ᜀ(A_0.Borders, this.ᜂ);
					this.ᜀ(A_0.Borders, Color.Silver);
					num = 1;
					continue;
				case 13:
					goto IL_010C;
				}
				if (this.ᜁ != -1f)
				{
					num = 8;
					continue;
				}
				A_0.Borders.Left.HasNoneStyle = true;
				A_0.Borders.Right.HasNoneStyle = true;
				A_0.Borders.Top.HasNoneStyle = true;
				A_0.Borders.Bottom.HasNoneStyle = true;
				A_0.Borders.Vertical.HasNoneStyle = true;
				A_0.Borders.Horizontal.HasNoneStyle = true;
				num = 5;
				continue;
				IL_0111:
				this.ᜀ(A_0.Borders, this.ᜁ);
				this.ᜀ(A_0.Borders, BorderStyle.Outset);
				num = 10;
				continue;
				IL_015E:
				num = 9;
				continue;
				IL_0198:
				num = 7;
			}
			IL_010C:
			IL_0255:
			this.ᜀ(A_0.Borders.Top, this.ᜇ, this.ᜋ, this.ᜃ);
			this.ᜀ(A_0.Borders.Bottom, this.ᜈ, this.ᜌ, this.ᜄ);
			this.ᜀ(A_0.Borders.Left, this.ᜉ, this.ᜍ, this.ᜅ);
			this.ᜀ(A_0.Borders.Right, this.ᜊ, this.ᜎ, this.ᜆ);
		}

		// Token: 0x060035AD RID: 13741 RVA: 0x00324BA0 File Offset: 0x00323BA0
		internal void ᜀ(CellFormat A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					bool flag = true;
					int num = 6;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0441;
						case 1:
							if (this.ᜇ == BorderStyle.None)
							{
								num = 22;
								continue;
							}
							goto IL_01BB;
						case 2:
							if (this.ᜈ == BorderStyle.None)
							{
								num = 4;
								continue;
							}
							goto IL_02F0;
						case 3:
							goto IL_0372;
						case 4:
						{
							Color color = this.ᜀ(this.ᜄ, this.ᜏ.ᜄ, this.ᜏ.ᜀ);
							this.ᜀ(A_0.Borders.Bottom, BorderStyle.None, this.ᜌ, color);
							num = 17;
							continue;
						}
						case 5:
							flag = false;
							this.ᜀ(A_0.Borders, this.ᜁ);
							this.ᜀ(A_0.Borders, BorderStyle.Outset);
							num = 24;
							continue;
						case 6:
							if (this.ᜁ != -1f)
							{
								num = 5;
								continue;
							}
							goto IL_0193;
						case 7:
						{
							Color color2 = this.ᜀ(this.ᜆ, this.ᜏ.ᜆ, this.ᜏ.ᜀ);
							this.ᜀ(A_0.Borders.Right, BorderStyle.None, this.ᜎ, color2);
							num = 26;
							continue;
						}
						case 8:
							if (this.ᜁ == -1f)
							{
								num = 16;
								continue;
							}
							goto IL_0372;
						case 9:
							flag = false;
							this.ᜀ(A_0.Borders, this.ᜂ);
							this.ᜀ(A_0.Borders, Color.Silver);
							num = 8;
							continue;
						case 10:
							if (this.ᜉ == BorderStyle.None)
							{
								num = 20;
								continue;
							}
							goto IL_02AC;
						case 11:
							if (this.ᜊ != BorderStyle.None)
							{
								return;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0441;
							default:
								if (false)
								{
								}
								num = 7;
								continue;
							}
							break;
						case 12:
							num = 1;
							continue;
						case 13:
							if (this.ᜏ != null)
							{
								num = 12;
								continue;
							}
							return;
						case 14:
							goto IL_03A9;
						case 15:
							num = 13;
							continue;
						case 16:
							this.ᜀ(A_0.Borders, 1f);
							num = 3;
							continue;
						case 17:
							goto IL_02F0;
						case 18:
							if (true)
							{
							}
							if (this.ᜀ != Color.Empty)
							{
								num = 19;
								continue;
							}
							goto IL_03A9;
						case 19:
							this.ᜀ(A_0.Borders, this.ᜀ);
							num = 14;
							continue;
						case 20:
						{
							Color color3 = this.ᜀ(this.ᜅ, this.ᜏ.ᜅ, this.ᜏ.ᜀ);
							this.ᜀ(A_0.Borders.Left, BorderStyle.None, this.ᜍ, color3);
							num = 23;
							continue;
						}
						case 21:
							goto IL_01BB;
						case 22:
						{
							Color color4 = this.ᜀ(this.ᜃ, this.ᜏ.ᜃ, this.ᜏ.ᜀ);
							this.ᜀ(A_0.Borders.Top, BorderStyle.None, this.ᜋ, color4);
							num = 21;
							continue;
						}
						case 23:
							goto IL_02AC;
						case 24:
							goto IL_0193;
						case 25:
							if (this.ᜂ != BorderStyle.None)
							{
								num = 9;
								continue;
							}
							goto IL_0372;
						case 26:
							return;
						}
						break;
						IL_0193:
						num = 25;
						continue;
						IL_01BB:
						num = 2;
						continue;
						IL_02AC:
						num = 11;
						continue;
						IL_02F0:
						num = 10;
						continue;
						IL_0372:
						num = 18;
						continue;
						IL_03A9:
						this.ᜀ(A_0.Borders.Top, this.ᜇ, this.ᜋ, this.ᜃ);
						this.ᜀ(A_0.Borders.Bottom, this.ᜈ, this.ᜌ, this.ᜄ);
						this.ᜀ(A_0.Borders.Left, this.ᜉ, this.ᜍ, this.ᜅ);
						this.ᜀ(A_0.Borders.Right, this.ᜊ, this.ᜎ, this.ᜆ);
						num = 0;
						continue;
						IL_0441:
						if (!flag)
						{
							return;
						}
						num = 15;
					}
				}
				return;
			}
		}

		// Token: 0x060035AE RID: 13742 RVA: 0x00325054 File Offset: 0x00324054
		private Color ᜀ(Color A_0, Color A_1, Color A_2)
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_1 != Color.Empty)
					{
						num = 2;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0082;
					}
					break;
				case 1:
					return A_0;
				case 2:
					goto IL_0060;
				}
				IL_0020:
				if (A_0 != Color.Empty)
				{
					num = 1;
					continue;
				}
				num = 0;
				continue;
				goto IL_0020;
			}
			return A_0;
			IL_0060:
			if (true)
			{
			}
			return A_1;
			IL_0082:
			if (false)
			{
			}
			return A_2;
		}

		// Token: 0x060035AF RID: 13743 RVA: 0x003250EC File Offset: 0x003240EC
		private void ᜀ(Border A_0, BorderStyle A_1, float A_2, Color A_3)
		{
			int num = 11;
			for (;;)
			{
				switch (num)
				{
				case 0:
					A_0.Color = Color.Silver;
					num = 7;
					continue;
				case 1:
					if (A_3 != Color.Empty)
					{
						num = 9;
						continue;
					}
					return;
				case 2:
					return;
				case 3:
					if (A_1 != BorderStyle.None)
					{
						num = 5;
						continue;
					}
					goto IL_0141;
				case 4:
					A_0.LineWidth = A_2;
					A_0.BorderType = A_1;
					num = 12;
					continue;
				case 5:
					A_0.BorderType = A_1;
					A_0.Color = Color.Silver;
					num = 10;
					continue;
				case 6:
					goto IL_0141;
				case 7:
					goto IL_016A;
				case 8:
					A_0.LineWidth = 1f;
					num = 6;
					continue;
				case 9:
					A_0.Color = A_3;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0119;
					default:
						if (false)
						{
						}
						num = 2;
						continue;
					}
					break;
				case 10:
					if (true)
					{
					}
					if (A_2 == -1f)
					{
						num = 8;
						continue;
					}
					goto IL_0141;
				case 12:
					goto IL_0119;
				}
				if (A_2 != -1f)
				{
					num = 4;
					continue;
				}
				goto IL_016A;
				IL_0119:
				if (A_3 == Color.Empty)
				{
					num = 0;
					continue;
				}
				goto IL_016A;
				IL_0141:
				num = 1;
				continue;
				IL_016A:
				num = 3;
			}
		}

		// Token: 0x060035B0 RID: 13744 RVA: 0x00325284 File Offset: 0x00324284
		private void ᜀ(Borders A_0, float A_1)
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
			A_0.LineWidth = A_1;
			A_0.Horizontal.LineWidth = A_1;
			A_0.Vertical.LineWidth = A_1;
		}

		// Token: 0x060035B1 RID: 13745 RVA: 0x003252E0 File Offset: 0x003242E0
		private void ᜀ(Borders A_0, Color A_1)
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
			A_0.Color = A_1;
			A_0.Horizontal.Color = A_1;
			A_0.Vertical.Color = A_1;
		}

		// Token: 0x060035B2 RID: 13746 RVA: 0x0032533C File Offset: 0x0032433C
		private void ᜀ(Borders A_0, BorderStyle A_1)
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
			A_0.BorderType = A_1;
			A_0.Horizontal.BorderType = A_1;
			A_0.Vertical.BorderType = A_1;
		}

		// Token: 0x060035B3 RID: 13747 RVA: 0x00325398 File Offset: 0x00324398
		private BorderStyle ᜀ(string A_0)
		{
			int num = 6;
			int num2 = 4;
			for (;;)
			{
				string text;
				switch (num2)
				{
				case 0:
					num2 = 1;
					continue;
				case 1:
				{
					int num3;
					switch (num3)
					{
					case 0:
						return BorderStyle.DashLargeGap;
					case 1:
						return BorderStyle.Dot;
					case 2:
						return BorderStyle.Double;
					case 3:
						return BorderStyle.Engrave3D;
					case 4:
						return BorderStyle.Inset;
					case 5:
						return BorderStyle.Outset;
					case 6:
						return BorderStyle.Emboss3D;
					case 7:
						return BorderStyle.Single;
					case 8:
					case 9:
						return BorderStyle.None;
					default:
						num2 = 5;
						continue;
					}
					break;
				}
				case 2:
					spr᧓.\u17D2 = new Dictionary<string, int>(10)
					{
						{
							ClipboardData.b("\u086b\u0f6d\u036f\u1a71ᅳት", num),
							0
						},
						{
							ClipboardData.b("\u086bŭѯٱᅳት", num),
							1
						},
						{
							ClipboardData.b("\u086bŭկ\u1071ᡳ፵", num),
							2
						},
						{
							ClipboardData.b("୫ᱭὯᵱɳ፵", num),
							3
						},
						{
							ClipboardData.b("իm\u036f\u1771s", num),
							4
						},
						{
							ClipboardData.b("\u036b\u1b6dѯűᅳɵ", num),
							5
						},
						{
							ClipboardData.b("ṫݭᑯᕱᅳ", num),
							6
						},
						{
							ClipboardData.b("Ὣŭᱯ\u1b71\u1073", num),
							7
						},
						{
							ClipboardData.b("ɫŭṯ\u1771", num),
							8
						},
						{
							ClipboardData.b("ѫݭᑯᙱᅳᡵ", num),
							9
						}
					};
					num2 = 9;
					continue;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return BorderStyle.None;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 8;
						continue;
					}
					break;
				case 5:
					num2 = 6;
					continue;
				case 6:
					goto IL_01DA;
				case 7:
				{
					int num3;
					if (spr᧓.\u17D2.TryGetValue(text, out num3))
					{
						num2 = 0;
						continue;
					}
					return BorderStyle.None;
				}
				case 8:
					if (spr᧓.\u17D2 == null)
					{
						num2 = 2;
						continue;
					}
					goto IL_0060;
				case 9:
					goto IL_0060;
				}
				if ((text = A_0.ToLower()) != null)
				{
					num2 = 3;
					continue;
				}
				return BorderStyle.None;
				IL_0060:
				num2 = 7;
			}
			return BorderStyle.Inset;
			IL_01DA:
			return BorderStyle.None;
		}

		// Token: 0x040028E4 RID: 10468
		public Color ᜀ = Color.Empty;

		// Token: 0x040028E5 RID: 10469
		public float ᜁ = -1f;

		// Token: 0x040028E6 RID: 10470
		public BorderStyle ᜂ;

		// Token: 0x040028E7 RID: 10471
		public Color ᜃ = Color.Empty;

		// Token: 0x040028E8 RID: 10472
		public Color ᜄ = Color.Empty;

		// Token: 0x040028E9 RID: 10473
		public Color ᜅ = Color.Empty;

		// Token: 0x040028EA RID: 10474
		public Color ᜆ = Color.Empty;

		// Token: 0x040028EB RID: 10475
		public BorderStyle ᜇ;

		// Token: 0x040028EC RID: 10476
		public BorderStyle ᜈ;

		// Token: 0x040028ED RID: 10477
		public BorderStyle ᜉ;

		// Token: 0x040028EE RID: 10478
		public BorderStyle ᜊ;

		// Token: 0x040028EF RID: 10479
		public float ᜋ = -1f;

		// Token: 0x040028F0 RID: 10480
		public float ᜌ = -1f;

		// Token: 0x040028F1 RID: 10481
		public float ᜍ = -1f;

		// Token: 0x040028F2 RID: 10482
		public float ᜎ = -1f;

		// Token: 0x040028F3 RID: 10483
		public spr\u1DE8.ᜀ ᜏ;

		// Token: 0x040028F4 RID: 10484
		private bool ᜐ;
	}

	// Token: 0x020003B6 RID: 950
	internal enum ThreeState
	{
		// Token: 0x040028F6 RID: 10486
		False,
		// Token: 0x040028F7 RID: 10487
		True,
		// Token: 0x040028F8 RID: 10488
		Unknown
	}
}
