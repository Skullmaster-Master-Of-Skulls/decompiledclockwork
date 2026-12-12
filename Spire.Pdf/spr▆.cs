using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Spire.Pdf;
using Spire.Pdf.Actions;
using Spire.Pdf.Attachments;
using Spire.Pdf.Bookmarks;
using Spire.Pdf.Exceptions;
using Spire.Pdf.Fields;
using Spire.Pdf.Graphics;
using Spire.Pdf.Security;
using Spire.Pdf.Widget;
using Spire.Pdf.Xmp;

// Token: 0x0200058E RID: 1422
internal class spr\u2586 : PdfDocumentBase
{
	// Token: 0x060027B9 RID: 10169 RVA: 0x001E4C74 File Offset: 0x001E3C74
	internal bool ᜎ()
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
		return this.ᜏ;
	}

	// Token: 0x060027BA RID: 10170 RVA: 0x001E4CB8 File Offset: 0x001E3CB8
	internal void ᜁ(bool A_0)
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
		this.ᜏ = A_0;
	}

	// Token: 0x060027BB RID: 10171 RVA: 0x001E4CFC File Offset: 0x001E3CFC
	public virtual PdfPageNumber \u1717()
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
		return this.ᜌ;
	}

	// Token: 0x060027BC RID: 10172 RVA: 0x001E4D40 File Offset: 0x001E3D40
	public virtual void ᜀ(PdfPageNumber A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				this.ᜍ = new PdfPageNumberCollection();
				goto IL_0055;
			case 2:
				goto IL_006F;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0055:
				if (true)
				{
				}
				num = 2;
				break;
			default:
				if (false)
				{
				}
				if (this.ᜍ != null)
				{
					goto IL_0071;
				}
				num = 1;
				break;
			}
		}
		IL_006F:
		IL_0071:
		this.ᜎ = true;
		this.ᜍ.Add(A_0);
	}

	// Token: 0x060027BD RID: 10173 RVA: 0x001E4DD4 File Offset: 0x001E3DD4
	internal string ᜌ()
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

	// Token: 0x060027BE RID: 10174 RVA: 0x001E4E18 File Offset: 0x001E3E18
	internal void ᜁ(string A_0)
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
		this.ᜋ = A_0;
	}

	// Token: 0x060027BF RID: 10175 RVA: 0x001E4E5C File Offset: 0x001E3E5C
	public virtual PdfAttachmentCollection ᜏ()
	{
		int num = 5;
		for (;;)
		{
			switch (num)
			{
			case 0:
			{
				spr\u1C3E spr_u1C3E;
				if (spr_u1C3E == null)
				{
					goto IL_00DB;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					num = 1;
					continue;
				}
				break;
			}
			case 1:
			{
				spr\u1C3E spr_u1C3E;
				this.ᜊ = new PdfAttachmentCollection(spr_u1C3E, base.CrossTable);
				num = 4;
				continue;
			}
			case 2:
				goto IL_0062;
			case 3:
				if (true)
				{
				}
				base.Catalog.ᜀ(this.ᜊ);
				num = 2;
				continue;
			case 4:
				if (this.ᜊ != null)
				{
					num = 3;
					continue;
				}
				goto IL_00DB;
			case 6:
			{
				spr\u1C3E spr_u1C3E = this.ᜀ();
				num = 0;
				continue;
			}
			}
			if (this.ᜊ != null)
			{
				break;
			}
			num = 6;
		}
		IL_0062:
		IL_00DB:
		return this.ᜊ;
	}

	// Token: 0x060027C0 RID: 10176 RVA: 0x001E4F4C File Offset: 0x001E3F4C
	public virtual PdfColorSpace ᜇ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0088:
			if (this.ᜉ == PdfColorSpace.CMYK)
			{
				goto IL_0056;
			}
			num = 2;
			break;
		default:
			if (false)
			{
			}
			num = 4;
			break;
		}
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_007E;
			case 1:
				num = 5;
				continue;
			case 2:
				num = 3;
				continue;
			case 3:
				if (true)
				{
				}
				if (this.ᜉ == PdfColorSpace.GrayScale)
				{
					num = 0;
					continue;
				}
				return PdfColorSpace.RGB;
			case 5:
				goto IL_0088;
			}
			if (this.ᜉ == PdfColorSpace.RGB)
			{
				break;
			}
			num = 1;
		}
		IL_007E:
		IL_0056:
		return this.ᜉ;
	}

	// Token: 0x060027C1 RID: 10177 RVA: 0x001E5000 File Offset: 0x001E4000
	public virtual void ᜀ(PdfColorSpace A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_007F:
			if (A_0 == PdfColorSpace.CMYK)
			{
				goto IL_0059;
			}
			num = 0;
			break;
		default:
			if (false)
			{
			}
			num = 1;
			break;
		}
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				num = 2;
				continue;
			case 2:
				if (A_0 == PdfColorSpace.GrayScale)
				{
					num = 5;
					continue;
				}
				goto IL_0097;
			case 3:
				num = 4;
				continue;
			case 4:
				goto IL_007F;
			case 5:
				goto IL_0075;
			}
			if (A_0 == PdfColorSpace.RGB)
			{
				break;
			}
			num = 3;
		}
		IL_0075:
		goto IL_0059;
		IL_0097:
		this.ᜉ = PdfColorSpace.RGB;
		return;
		IL_0059:
		this.ᜉ = A_0;
	}

	// Token: 0x060027C2 RID: 10178 RVA: 0x001E50AC File Offset: 0x001E40AC
	public virtual PdfForm ᜑ()
	{
		int num = 11;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
			{
				spr\u1C3E spr_u1C3E;
				if (spr_u1C3E != null)
				{
					num = 14;
					continue;
				}
				goto IL_0201;
			}
			case 1:
				goto IL_0122;
			case 2:
				if (this.ᜃ != null)
				{
					num = 5;
					continue;
				}
				goto IL_0201;
			case 3:
				((this.ᜃ.CrossTable.ᜍ() as spr\u2586).Pages[num2] as PdfPageWidget).\u1713();
				num = 10;
				continue;
			case 4:
				if ((this.ᜃ.CrossTable.ᜍ() as spr\u2586).Pages[num2] is PdfPageWidget)
				{
					num = 3;
					continue;
				}
				goto IL_018A;
			case 5:
				if (true)
				{
				}
				base.Catalog.ᜀ(this.ᜃ);
				num = 7;
				continue;
			case 6:
				goto IL_0122;
			case 7:
				if (!PdfPageBase.ᜋ)
				{
					num = 13;
					continue;
				}
				goto IL_0201;
			case 8:
				if (num2 >= (this.ᜃ.CrossTable.ᜍ() as spr\u2586).Pages.Count)
				{
					num = 9;
					continue;
				}
				num = 4;
				continue;
			case 9:
				goto IL_015D;
			case 10:
				goto IL_018A;
			case 12:
			{
				spr\u1C3E spr_u1C3E = this.ᜁ();
				num = 0;
				continue;
			}
			case 13:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_018A;
				default:
					if (false)
					{
					}
					num2 = 0;
					num = 1;
					continue;
				}
				break;
			case 14:
			{
				spr\u1C3E spr_u1C3E;
				this.ᜃ = new PdfFormWidget(spr_u1C3E, base.CrossTable);
				num = 2;
				continue;
			}
			}
			if (this.ᜃ == null)
			{
				num = 12;
				continue;
			}
			break;
			IL_0122:
			num = 8;
			continue;
			IL_018A:
			num2++;
			num = 6;
		}
		IL_015D:
		IL_0201:
		return this.ᜃ;
	}

	// Token: 0x060027C3 RID: 10179 RVA: 0x001E52C0 File Offset: 0x001E42C0
	public virtual PdfBookmarkCollection \u1719()
	{
		int num = 5;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				this.ᜄ = this.ᜍ();
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				if (false)
				{
				}
				num2 = 5;
				continue;
			case 1:
				num2 = 4;
				continue;
			case 2:
				if (this.ᜄ == null)
				{
					num2 = 0;
					continue;
				}
				goto IL_0130;
			case 3:
				goto IL_00CF;
			case 4:
				if (this.ᜄ == null)
				{
					num2 = 7;
					continue;
				}
				goto IL_0066;
			case 5:
				goto IL_012E;
			case 6:
				if (true)
				{
				}
				break;
			case 7:
			{
				spr\u1C3E spr_u1C3E = spr\u202B.ᜂ(base.Catalog.ᜈ(PdfNamedAction.b("첂\uf084\uf386\ue588\ue28a\ue38c\uea8e\ue290", num))) as spr\u1C3E;
				this.ᜄ = new PdfBookmarkCollection(spr_u1C3E, base.CrossTable);
				this.ᜄ.ᜇ();
				num2 = 3;
				continue;
			}
			}
			if (base.Catalog.ᜆ(PdfNamedAction.b("첂\uf084\uf386\ue588\ue28a\ue38c\uea8e\ue290", num)))
			{
				num2 = 1;
				continue;
			}
			IL_0066:
			num2 = 2;
		}
		IL_00CF:
		IL_012E:
		IL_0130:
		return this.ᜄ;
	}

	// Token: 0x060027C4 RID: 10180 RVA: 0x001E5404 File Offset: 0x001E4404
	public virtual PdfConformanceLevel ᜋ()
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			int num2 = 14;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					if (this.DocumentInformation.Dictionary.ᜆ(PdfNamedAction.b("첊\ud98c\udc8e캐쎒톔톖솘\ud89a\uf29c\uf19e잠첢\ud7a4쪦좨얪캬쪮", num)))
					{
						num2 = 1;
						continue;
					}
					goto IL_00DA;
				case 1:
				{
					sprᡧ sprᡧ = this.DocumentInformation.Dictionary.ᜈ(PdfNamedAction.b("첊\ud98c\udc8e캐쎒톔톖솘\ud89a\uf29c\uf19e잠첢\ud7a4쪦좨얪캬쪮", num)) as sprᡧ;
					num2 = 2;
					continue;
				}
				case 2:
				{
					sprᡧ sprᡧ;
					if (sprᡧ.ᜋ() == PdfNamedAction.b("\udb8a즌즎뺐쮒뢔Ꚗ\uf898ꆚ꾜꾞醠銢", num))
					{
						num2 = 19;
						continue;
					}
					goto IL_00DA;
				}
				case 3:
					try
					{
						num2 = 5;
						for (;;)
						{
							bool flag;
							switch (num2)
							{
							case 0:
								goto IL_0583;
							case 1:
								try
								{
									num2 = 13;
									for (;;)
									{
										switch (num2)
										{
										case 0:
										{
											XmlNode xmlNode;
											string text;
											if (xmlNode[text].InnerText == PdfNamedAction.b("몊", num))
											{
												num2 = 10;
												continue;
											}
											break;
										}
										case 1:
										{
											XmlNode xmlNode;
											if (xmlNode.InnerXml.Contains(PdfNamedAction.b("ﮊ\ue98c\ue98e\uf090朗\uf194", num)))
											{
												num2 = 14;
												continue;
											}
											break;
										}
										case 2:
										{
											XmlAttribute xmlAttribute;
											if (xmlAttribute.Value == PdfNamedAction.b("즊", num))
											{
												num2 = 8;
												continue;
											}
											goto IL_04C1;
										}
										case 3:
											goto IL_0520;
										case 4:
											num2 = 11;
											continue;
										case 5:
											goto IL_0520;
										case 6:
											goto IL_052C;
										case 7:
										{
											IEnumerator enumerator;
											if (!enumerator.MoveNext())
											{
												num2 = 3;
												continue;
											}
											XmlNode xmlNode = (XmlNode)enumerator.Current;
											string text;
											XmlAttribute xmlAttribute2 = xmlNode.Attributes[text];
											string text2;
											XmlAttribute xmlAttribute = xmlNode.Attributes[text2];
											num2 = 16;
											continue;
										}
										case 8:
											this.ᜑ = PdfConformanceLevel.Pdf_A1B;
											flag = true;
											num2 = 17;
											continue;
										case 9:
										{
											XmlNode xmlNode;
											string text2;
											if (xmlNode[text2].InnerText == PdfNamedAction.b("즊", num))
											{
												num2 = 15;
												continue;
											}
											break;
										}
										case 10:
											num2 = 9;
											continue;
										case 11:
										{
											XmlAttribute xmlAttribute;
											if (xmlAttribute != null)
											{
												num2 = 18;
												continue;
											}
											goto IL_04C1;
										}
										case 12:
											num2 = 2;
											continue;
										case 14:
											num2 = 0;
											continue;
										case 15:
											this.ᜑ = PdfConformanceLevel.Pdf_A1B;
											flag = true;
											num2 = 5;
											continue;
										case 16:
										{
											XmlAttribute xmlAttribute2;
											if (xmlAttribute2 != null)
											{
												num2 = 4;
												continue;
											}
											goto IL_04C1;
										}
										case 17:
											goto IL_0520;
										case 18:
											num2 = 19;
											continue;
										case 19:
										{
											XmlAttribute xmlAttribute2;
											if (xmlAttribute2.Value == PdfNamedAction.b("몊", num))
											{
												num2 = 12;
												continue;
											}
											goto IL_04C1;
										}
										}
										goto IL_0324;
										IL_04C1:
										num2 = 1;
										continue;
										IL_04FA:
										num2 = 7;
										continue;
										IL_0324:
										goto IL_04FA;
										IL_0520:
										num2 = 6;
									}
									IL_052C:;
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
												goto IL_0574;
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
												goto IL_0576;
											}
											break;
										}
									}
									IL_0574:
									IL_0576:;
								}
								num2 = 0;
								continue;
							case 2:
								goto IL_05C5;
							case 3:
							{
								IEnumerator enumerator2;
								if (!enumerator2.MoveNext())
								{
									num2 = 2;
									continue;
								}
								XmlNode xmlNode2 = (XmlNode)enumerator2.Current;
								IEnumerator enumerator = xmlNode2.ChildNodes.GetEnumerator();
								num2 = 1;
								continue;
							}
							case 4:
								goto IL_029F;
							case 6:
								goto IL_05D1;
							}
							goto IL_027E;
							IL_029F:
							num2 = 3;
							continue;
							IL_027E:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								IL_0583:
								if (!flag)
								{
									num2 = 4;
									continue;
								}
								break;
							default:
								if (false)
								{
								}
								goto IL_029F;
							}
							IL_05C5:
							num2 = 6;
						}
						IL_05D1:
						goto IL_01B3;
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
									goto IL_061E;
								case 1:
									goto IL_061C;
								case 2:
									disposable2.Dispose();
									num2 = 1;
									continue;
								}
								break;
							}
						}
						IL_061C:
						IL_061E:;
					}
					goto IL_061F;
					IL_01B3:
					num2 = 13;
					continue;
				case 4:
				{
					spr\u2017 spr_u;
					if (spr_u.ᜅ() == PdfNamedAction.b("첊\ud98c\udc8e캐쎒톔톖솘", num))
					{
						num2 = 15;
						continue;
					}
					goto IL_00DA;
				}
				case 5:
				{
					spr\u2077 spr_u2;
					if (num3 >= spr_u2.ᜈ())
					{
						num2 = 21;
						continue;
					}
					spr\u1C3E spr_u1C3E = spr_u2.ᜂ(num3) as spr\u1C3E;
					num2 = 18;
					continue;
				}
				case 6:
				{
					spr\u1C3E spr_u1C3E;
					spr\u2017 spr_u = spr_u1C3E.ᜈ(PdfNamedAction.b("\ud88a", num)) as spr\u2017;
					num2 = 9;
					continue;
				}
				case 7:
					goto IL_0739;
				case 8:
					goto IL_00AD;
				case 9:
				{
					spr\u2017 spr_u;
					if (spr_u.ᜅ() == PdfNamedAction.b("첊\ud98c\udc8e캐쎒톔톖\ud898ꪚ", num))
					{
						num2 = 24;
						continue;
					}
					num2 = 4;
					continue;
				}
				case 10:
					goto IL_0632;
				case 11:
					goto IL_00AD;
				case 12:
				{
					if (true)
					{
					}
					string text = PdfNamedAction.b("ﮊ\ue98c\ue98e\uf090朗\uf194궖\ue998漢\uef9c\ueb9e", num);
					string text2 = PdfNamedAction.b("ﮊ\ue98c\ue98e\uf090朗\uf194궖滛\uf49a\uf39c咽캠톢좤욦잨좪좬", num);
					XmlElement xmlElement = this.DocumentInformation.XmpMetadata.Xmpmeta;
					bool flag = false;
					IEnumerator enumerator2 = xmlElement.ChildNodes.GetEnumerator();
					num2 = 3;
					continue;
				}
				case 13:
				{
					bool flag;
					if (!flag)
					{
						num2 = 22;
						continue;
					}
					goto IL_076C;
				}
				case 15:
					num2 = 0;
					continue;
				case 16:
				{
					spr\u2077 spr_u2;
					if ((spr_u2 == null) | (this.ᜑ == PdfConformanceLevel.Pdf_A1B))
					{
						num2 = 12;
						continue;
					}
					goto IL_076C;
				}
				case 17:
				{
					spr\u2077 spr_u2 = base.Catalog.ᜈ(PdfNamedAction.b("쒊\uf88cﮎ\ue190\ue692\ue194\ude96\uf798\uef9a\uf89c\uf19e햠킢", num)) as spr\u2077;
					num2 = 25;
					continue;
				}
				case 18:
				{
					spr\u1C3E spr_u1C3E;
					if (spr_u1C3E != null)
					{
						num2 = 6;
						continue;
					}
					goto IL_00DA;
				}
				case 19:
					this.ᜑ = PdfConformanceLevel.Pdf_X1A2001;
					num2 = 11;
					continue;
				case 20:
					goto IL_0739;
				case 21:
					goto IL_00AD;
				case 22:
					goto IL_061F;
				case 23:
					num3 = 0;
					num2 = 20;
					continue;
				case 24:
					this.ᜑ = PdfConformanceLevel.Pdf_A1B;
					num2 = 8;
					continue;
				case 25:
				{
					spr\u2077 spr_u2;
					if (spr_u2 != null)
					{
						num2 = 23;
						continue;
					}
					goto IL_00AD;
				}
				}
				if (this.ᜑ == PdfConformanceLevel.None)
				{
					num2 = 17;
					continue;
				}
				break;
				IL_00AD:
				num2 = 16;
				continue;
				IL_00DA:
				num3++;
				num2 = 7;
				continue;
				IL_061F:
				this.ᜑ = PdfConformanceLevel.None;
				num2 = 10;
				continue;
				IL_0739:
				num2 = 5;
			}
			IL_0632:
			IL_076C:
			return this.ᜑ;
		}
		}
	}

	// Token: 0x060027C5 RID: 10181 RVA: 0x001E5BB8 File Offset: 0x001E4BB8
	public spr\u2586(string A_0)
		: this(spr\u2586.ᜀ(A_0))
	{
		this.ᜅ = true;
		this.ᜐ = A_0;
	}

	// Token: 0x060027C6 RID: 10182 RVA: 0x001E5BE0 File Offset: 0x001E4BE0
	public spr\u2586(string A_0, string A_1)
		: this(spr\u2586.ᜀ(A_0), A_1)
	{
		this.ᜅ = true;
		this.ᜁ(A_1);
		this.ᜐ = A_0;
	}

	// Token: 0x060027C7 RID: 10183 RVA: 0x001E5C10 File Offset: 0x001E4C10
	public spr\u2586(byte[] A_0)
		: this(spr\u2586.ᜀ(A_0))
	{
		this.ᜅ = true;
	}

	// Token: 0x060027C8 RID: 10184 RVA: 0x001E5C30 File Offset: 0x001E4C30
	public spr\u2586(byte[] A_0, string A_1)
		: this(spr\u2586.ᜀ(A_0), A_1)
	{
		this.ᜁ(A_1);
		this.ᜅ = true;
	}

	// Token: 0x060027C9 RID: 10185 RVA: 0x001E5C58 File Offset: 0x001E4C58
	public spr\u2586(Stream A_0)
	{
		int num = 10;
		this.ᜈ = new MemoryStream();
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\uee87\ue389\ue08b\ueb8d", num));
		}
		Stream stream = this.ᜀ(A_0);
		this.ᜁ(stream);
	}

	// Token: 0x060027CA RID: 10186 RVA: 0x001E5CA8 File Offset: 0x001E4CA8
	public spr\u2586(Stream A_0, string A_1)
	{
		int num = 11;
		this.ᜈ = new MemoryStream();
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\uef88\ue28a\ue18c\uea8e", num));
		}
		if (A_1 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("麗\uea8aﺌﲎ\ue690ﲒ\ue794\uf396", num));
		}
		this.ᜀ = A_1;
		this.ᜁ(A_0);
	}

	// Token: 0x060027CB RID: 10187 RVA: 0x001E5D10 File Offset: 0x001E4D10
	protected virtual void \u1716()
	{
		try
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
			this.ᜀ(false);
		}
		finally
		{
			base.Finalize();
		}
	}

	// Token: 0x060027CC RID: 10188 RVA: 0x001E5D6C File Offset: 0x001E4D6C
	private new static Stream ᜀ(string A_0)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_005D:
				if (A_0 == null)
				{
					num2 = 3;
				}
				else
				{
					num2 = 5;
				}
				break;
			default:
				if (false)
				{
				}
				num2 = 4;
				break;
			}
			FileInfo fileInfo;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00C6;
				case 1:
					goto IL_00A7;
				case 2:
				{
					bool flag;
					if (flag)
					{
						num2 = 1;
						continue;
					}
					goto IL_00DC;
				}
				case 3:
					goto IL_0069;
				case 5:
				{
					if (!File.Exists(A_0))
					{
						num2 = 0;
						continue;
					}
					if (true)
					{
					}
					fileInfo = new FileInfo(A_0);
					bool flag = (fileInfo.Attributes & FileAttributes.ReadOnly) != (FileAttributes)0;
					num2 = 2;
					continue;
				}
				}
				break;
			}
			goto IL_005D;
			IL_0069:
			throw new ArgumentNullException(PdfNamedAction.b("\uee87\ue389\ue08b\ueb8dﺏ\uf391煉\uf395", num));
			IL_00A7:
			return fileInfo.OpenRead();
			IL_00C6:
			goto IL_00F2;
			try
			{
				IL_00DC:
				return fileInfo.Open(FileMode.Open, FileAccess.ReadWrite, FileShare.Read);
			}
			catch (IOException)
			{
				return fileInfo.OpenRead();
			}
			IL_00F2:
			throw new ArgumentException(PdfNamedAction.b("캇\ue389\ue08b\ueb8d낏\uf691ﮓ\uf395\ueb97\uf499뮛\uea9d肟잡\udca3쾥\udba7\udea9", num), PdfNamedAction.b("\uee87\ue389\ue08b\ueb8dﺏ\uf391煉\uf395", num));
		}
		}
	}

	// Token: 0x060027CD RID: 10189 RVA: 0x001E5EA8 File Offset: 0x001E4EA8
	private new static Stream ᜀ(byte[] A_0)
	{
		int num = 19;
		for (;;)
		{
			if (true)
			{
			}
			if (A_0 != null)
			{
				goto IL_0050;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0036;
			}
		}
		IL_0036:
		if (false)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\uf790朗璉\uf296", num));
		IL_0050:
		return new MemoryStream(A_0);
	}

	// Token: 0x060027CE RID: 10190 RVA: 0x001E5F10 File Offset: 0x001E4F10
	public void \u1715()
	{
		int num = 0;
		switch (0)
		{
		default:
			for (;;)
			{
				this.Save(this.ᜈ);
				int num2 = 2;
				for (;;)
				{
					spr\u256B spr_u256B;
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						try
						{
							num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 1:
									goto IL_01DF;
								case 2:
									if (!string.IsNullOrEmpty(this.ᜐ))
									{
										num2 = 4;
										continue;
									}
									goto IL_01D3;
								case 3:
									spr_u256B.ᜁ(spr_u256B.ᜅ());
									this.ᜁ(spr_u256B);
									num2 = 5;
									continue;
								case 4:
								{
									FileStream fileStream = new FileStream(this.ᜐ, FileMode.Open, FileAccess.Write);
									num2 = 6;
									continue;
								}
								case 5:
									goto IL_016B;
								case 6:
									try
									{
										int num3 = (int)this.ᜁ.Length;
										this.ᜁ.Position = 0L;
										byte[] array = new byte[num3];
										this.ᜁ.Read(array, 0, num3);
										FileStream fileStream;
										fileStream.Write(array, 0, num3);
										fileStream.Flush();
										goto IL_01D3;
									}
									finally
									{
										num2 = 2;
										for (;;)
										{
											FileStream fileStream;
											switch (num2)
											{
											case 0:
												goto IL_0168;
											case 1:
												((IDisposable)fileStream).Dispose();
												num2 = 0;
												continue;
											}
											if (fileStream == null)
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
												num2 = 1;
												break;
											}
										}
										IL_0168:;
									}
									goto IL_016B;
								case 7:
									goto IL_016B;
								}
								if (base.FileStructure.IncrementalUpdate)
								{
									num2 = 3;
									continue;
								}
								spr_u256B.ᜁ(0L);
								this.Save(this.ᜁ);
								num2 = 7;
								continue;
								IL_016B:
								num2 = 2;
								continue;
								IL_01D3:
								num2 = 1;
							}
							IL_01DF:
							return;
						}
						finally
						{
							num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 1:
									((IDisposable)spr_u256B).Dispose();
									num2 = 2;
									continue;
								case 2:
									goto IL_021F;
								}
								if (spr_u256B == null)
								{
									break;
								}
								num2 = 1;
							}
							IL_021F:;
						}
						goto IL_0222;
					case 1:
						goto IL_005A;
					case 2:
						if (!this.ᜁ.CanWrite)
						{
							num2 = 1;
							continue;
						}
						goto IL_0222;
					}
					break;
					IL_0222:
					spr_u256B = new spr\u256B(this.ᜁ);
					num2 = 0;
				}
			}
			IL_005A:
			throw new PdfException(PdfNamedAction.b("⭽\uee7f\ue381\ue683\uea85\ued87ꪉ\uf88b\ue18d낏\ue191\uf593\ue095ﶗ몙瀞\uf79d첟잡蒣즥\udaa7誩\udfab\udaad슯ힱ햳\udbb5钷骹鲻\udcbdꖿꇁꗃ독믇꿉\ueccbꟍ\ua4cf\uf2d1뷓ꗕ\uf8d7룙맛럝軟藡쓣鏥鯧迩裫컭鋯诱퓳韵雷闹裻雽旿瀁␃瘅稇攉漋欍挏愑㨓", num));
		}
	}

	// Token: 0x060027CF RID: 10191 RVA: 0x001E61B8 File Offset: 0x001E51B8
	public void ᜐ()
	{
		int num = 13;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return;
			case 2:
				this.ᜃ = new PdfFormWidget(base.CrossTable);
				base.Catalog.ᜁ(PdfNamedAction.b("쪊\uee8cﶎﺐ햒杖\ue596\uf498", num), new spr\u1736(this.ᜃ));
				base.Catalog.ᜀ(this.ᜃ);
				num2 = 0;
				continue;
			}
			if (true)
			{
			}
			if (this.ᜃ != null)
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
				num2 = 2;
				break;
			}
		}
	}

	// Token: 0x060027D0 RID: 10192 RVA: 0x001E6280 File Offset: 0x001E5280
	public new PdfAttachmentCollection \u1712()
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
		this.ᜊ = new PdfAttachmentCollection();
		base.Catalog.ᜇ();
		base.Catalog.ᜁ().ᜀ(this.ᜊ);
		return this.ᜊ;
	}

	// Token: 0x060027D1 RID: 10193 RVA: 0x001E62F0 File Offset: 0x001E52F0
	public PdfBookmarkCollection ᜍ()
	{
		int num = 14;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜄ = new PdfBookmarkCollection();
		base.Catalog.ᜁ(PdfNamedAction.b("쎋ﮍ\ue48fﺑﶓ\uf895ﶗ\ue999", num), new spr\u1736(this.ᜄ));
		return this.ᜄ;
	}

	// Token: 0x060027D2 RID: 10194 RVA: 0x001E636C File Offset: 0x001E536C
	public virtual void ᜂ(Stream A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return;
		}
		if (false)
		{
		}
		spr\u256B spr_u256B = new spr\u256B(A_0);
		try
		{
			for (;;)
			{
				base.ᜢ();
				int num = 0;
				for (;;)
				{
					spr\u202B spr_u202B;
					switch (num)
					{
					case 0:
						if (base.Security.Enabled == this.ᜂ)
						{
							num = 2;
							continue;
						}
						goto IL_00E9;
					case 1:
						if (!base.Security.Encryptor.\u1715())
						{
							num = 4;
							continue;
						}
						goto IL_00E9;
					case 2:
						goto IL_00C9;
					case 3:
						try
						{
							this.ᜁ(spr_u256B);
							goto IL_0168;
						}
						finally
						{
							base.ᜀ(spr_u202B);
						}
						goto IL_00C9;
					case 4:
						goto IL_013B;
					case 5:
						goto IL_0173;
					case 6:
						if (base.FileStructure.IncrementalUpdate)
						{
							num = 8;
							continue;
						}
						goto IL_00E9;
					case 7:
						num = 1;
						continue;
					case 8:
						this.ᜀ(spr_u256B);
						this.ᜁ(spr_u256B);
						num = 9;
						continue;
					case 9:
						goto IL_0168;
					case 10:
						if (this.ᜂ)
						{
							num = 7;
							continue;
						}
						goto IL_013B;
					}
					break;
					IL_00C9:
					num = 10;
					continue;
					IL_00E9:
					spr_u202B = base.CrossTable;
					base.ᜀ(new spr\u202B(spr_u202B.ᜉ(), spr_u202B.ᜇ()));
					base.CrossTable.ᜂ(this);
					num = 3;
					continue;
					IL_013B:
					if (true)
					{
					}
					num = 6;
					continue;
					IL_0168:
					num = 5;
				}
			}
			IL_0173:;
		}
		finally
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_01AC;
				case 2:
					((IDisposable)spr_u256B).Dispose();
					num = 0;
					continue;
				}
				if (spr_u256B == null)
				{
					break;
				}
				num = 2;
			}
			IL_01AC:;
		}
	}

	// Token: 0x060027D3 RID: 10195 RVA: 0x001E655C File Offset: 0x001E555C
	internal virtual void ᜀ(PdfDocumentBase A_0, PdfPageBase A_1, List<PdfField> A_2)
	{
		int num = 6;
		for (;;)
		{
			int num2;
			int count;
			switch (num)
			{
			case 0:
				this.ᜐ();
				num = 1;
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
					goto IL_0082;
				}
				break;
			case 2:
				goto IL_00B8;
			case 3:
				goto IL_00B8;
			case 4:
				if (this.Form == null)
				{
					num = 0;
					continue;
				}
				goto IL_0082;
			case 5:
				num = 4;
				continue;
			case 6:
				if (true)
				{
				}
				break;
			case 7:
				return;
			case 8:
			{
				if (num2 >= count)
				{
					num = 7;
					continue;
				}
				PdfField pdfField = A_2[num2];
				this.Form.Fields.ᜀ(pdfField, A_1);
				num2++;
				num = 3;
				continue;
			}
			}
			if (A_2.Count > 0)
			{
				num = 5;
				continue;
			}
			IL_0082:
			num2 = 0;
			count = A_2.Count;
			num = 2;
			continue;
			IL_00B8:
			num = 8;
		}
	}

	// Token: 0x060027D4 RID: 10196 RVA: 0x001E6670 File Offset: 0x001E5670
	internal virtual PdfPageBase ᜀ(PdfDocumentBase A_0, PdfPageBase A_1, List<spr\u2077> A_2)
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
		return base.Pages.ᜀ(A_0, A_1, A_2);
	}

	// Token: 0x060027D5 RID: 10197 RVA: 0x001E66BC File Offset: 0x001E56BC
	public virtual PdfDocumentInformation \u1718()
	{
		int num = 19;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_009F;
			case 1:
				goto IL_0080;
			case 3:
			{
				spr\u1C3E spr_u1C3E;
				this.ᜇ = new PdfDocumentInformation(spr_u1C3E, base.Catalog);
				num2 = 0;
				continue;
			}
			case 4:
			{
				spr\u1C3E spr_u1C3E2 = base.CrossTable.ᜋ();
				spr\u1C3E spr_u1C3E = spr\u202B.ᜂ(spr_u1C3E2.ᜈ(PdfNamedAction.b("\ud890ﶒ\uf394\uf896", num))) as spr\u1C3E;
				num2 = 5;
				continue;
			}
			case 5:
			{
				spr\u1C3E spr_u1C3E;
				if (spr_u1C3E != null)
				{
					num2 = 3;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00EA;
				default:
					if (false)
					{
					}
					this.ᜇ = base.DocumentInformation;
					num2 = 1;
					continue;
				}
				break;
			}
			}
			if (this.ᜇ != null)
			{
				break;
			}
			num2 = 4;
		}
		IL_0080:
		IL_009F:
		IL_00EA:
		if (true)
		{
		}
		return this.ᜇ;
	}

	// Token: 0x060027D6 RID: 10198 RVA: 0x001E67C4 File Offset: 0x001E57C4
	internal virtual PdfForm ᜈ()
	{
		for (;;)
		{
			PdfFormWidget pdfFormWidget = this.Form as PdfFormWidget;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (pdfFormWidget == null)
					{
						goto IL_0035;
					}
					goto IL_0073;
				case 1:
					this.ᜐ();
					num = 2;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0035;
					default:
						goto IL_0063;
					}
					break;
				}
				break;
				IL_0035:
				num = 1;
			}
		}
		IL_0063:
		if (false)
		{
		}
		if (true)
		{
		}
		IL_0073:
		return this.Form;
	}

	// Token: 0x060027D7 RID: 10199 RVA: 0x001E684C File Offset: 0x001E584C
	public virtual void ᜉ()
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
		this.ᜀ(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060027D8 RID: 10200 RVA: 0x001E6894 File Offset: 0x001E5894
	private new void ᜀ(bool A_0)
	{
		int num = 8;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				this.ᜁ.Close();
				this.ᜁ.Dispose();
				num = 16;
				continue;
			case 1:
				num = 4;
				continue;
			case 2:
				if (this.ᜅ)
				{
					num = 1;
					continue;
				}
				goto IL_01FD;
			case 3:
				goto IL_00B9;
			case 4:
				if (this.ᜁ != null)
				{
					num = 0;
					continue;
				}
				goto IL_01FD;
			case 5:
				if (base.Pages.Count > 0)
				{
					num = 14;
					continue;
				}
				goto IL_012C;
			case 6:
				goto IL_00B9;
			case 7:
				goto IL_012C;
			case 9:
				if (A_0)
				{
					num = 13;
					continue;
				}
				goto IL_012C;
			case 10:
			{
				sprỘ sprỘ;
				sprỘ.ᜈ();
				num = 15;
				continue;
			}
			case 11:
			{
				sprỘ sprỘ;
				if (sprỘ != null)
				{
					num = 10;
					continue;
				}
				goto IL_0119;
			}
			case 12:
				this.ᜆ = true;
				num = 2;
				continue;
			case 13:
				num = 5;
				continue;
			case 14:
				num2 = 0;
				num = 6;
				continue;
			case 15:
				goto IL_0119;
			case 16:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B9;
				default:
					if (false)
					{
					}
					goto IL_01FD;
				}
				break;
			case 17:
				return;
			case 18:
			{
				if (num2 >= base.Pages.Count)
				{
					num = 7;
					continue;
				}
				PdfPageBase pdfPageBase = base.Pages[num2];
				sprỘ sprỘ = pdfPageBase.RenderPage;
				num = 11;
				continue;
			}
			}
			if (!this.ᜆ)
			{
				num = 12;
				continue;
			}
			break;
			IL_00B9:
			num = 18;
			continue;
			IL_0119:
			num2++;
			num = 3;
			continue;
			IL_012C:
			this.ᜁ = null;
			this.ᜃ = null;
			this.MPages = null;
			this.ᜄ = null;
			num = 17;
			continue;
			IL_01FD:
			num = 9;
		}
	}

	// Token: 0x060027D9 RID: 10201 RVA: 0x001E6AC0 File Offset: 0x001E5AC0
	public virtual void ᜂ(bool A_0)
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
		this.m_sections = null;
		base.Close(A_0);
		this.Dispose();
	}

	// Token: 0x060027DA RID: 10202 RVA: 0x001E6B10 File Offset: 0x001E5B10
	public virtual object ᜊ()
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
		return base.MemberwiseClone();
	}

	// Token: 0x060027DB RID: 10203 RVA: 0x001E6B54 File Offset: 0x001E5B54
	internal void \u1713()
	{
		int num = 16;
		switch (0)
		{
		default:
			if (true)
			{
			}
			for (;;)
			{
				spr\u1C3E spr_u1C3E = base.Catalog.ᜈ(PdfNamedAction.b("\ude8d\uf18f\uf591\uf193\uda95聯\uf899鍊\uf29d펟", num)) as spr\u1C3E;
				int num2 = 5;
				for (;;)
				{
					PdfPageNumber pdfPageNumber;
					int num3;
					spr\u2077 spr_u;
					switch (num2)
					{
					case 0:
						if (pdfPageNumber == null)
						{
							num2 = 3;
							continue;
						}
						goto IL_008C;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0204;
						default:
							goto IL_0243;
						}
						break;
					case 2:
						goto IL_0171;
					case 3:
						pdfPageNumber = new PdfPageNumber();
						num2 = 9;
						continue;
					case 4:
						if (num3 >= spr_u.ᜈ())
						{
							num2 = 1;
							continue;
						}
						pdfPageNumber = this.ᜍ[num3];
						num2 = 0;
						continue;
					case 5:
						if (spr_u1C3E == null)
						{
							num2 = 7;
							continue;
						}
						goto IL_019C;
					case 6:
						goto IL_0171;
					case 7:
						spr_u1C3E = new spr\u1C3E();
						base.Catalog.ᜀ(PdfNamedAction.b("\ude8d\uf18f\uf591\uf193\uda95聯\uf899鍊\uf29d펟", num), spr_u1C3E);
						num2 = 8;
						continue;
					case 8:
						goto IL_019C;
					case 9:
						goto IL_008C;
					}
					break;
					IL_008C:
					spr\u2077 spr_u2;
					int num4;
					spr_u2.ᜃ(new spr\u22BC(num4));
					spr\u1736 spr_u3 = spr_u.ᜂ(num3) as spr\u1736;
					spr\u1C3E spr_u1C3E2 = base.CrossTable.ᜄ(spr_u3) as spr\u1C3E;
					spr\u2077 spr_u4 = spr_u1C3E2.ᜈ(PdfNamedAction.b("얍憐\uf691\ue793", num)) as spr\u2077;
					num4 += spr_u4.ᜈ();
					spr_u2.ᜃ(((sprℓ)pdfPageNumber).ᜀ());
					num3++;
					num2 = 6;
					continue;
					IL_0171:
					num2 = 4;
					continue;
					IL_0204:
					num2 = 2;
					continue;
					IL_019C:
					spr_u2 = new spr\u2077();
					spr_u1C3E.ᜀ(PdfNamedAction.b("삍\ue58fﾑ\ue793", num), spr_u2);
					spr\u23E2 spr_u23E = base.Catalog.ᜈ(PdfNamedAction.b("\ude8d\uf18f\uf591\uf193\ue595", num));
					spr\u1C3E spr_u1C3E3 = base.CrossTable.ᜄ(spr_u23E) as spr\u1C3E;
					spr_u = spr_u1C3E3.ᜈ(PdfNamedAction.b("얍憐\uf691\ue793", num)) as spr\u2077;
					num4 = 0;
					num3 = 0;
					goto IL_0204;
				}
			}
			IL_0243:
			if (false)
			{
			}
			return;
		}
	}

	// Token: 0x060027DC RID: 10204 RVA: 0x001E6DAC File Offset: 0x001E5DAC
	internal virtual bool \u1714()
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
		return this.ᜂ;
	}

	// Token: 0x060027DD RID: 10205 RVA: 0x001E6DF0 File Offset: 0x001E5DF0
	private void ᜁ(Stream A_0)
	{
		int num = 10;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				num2 = 3;
				continue;
			case 2:
				goto IL_0087;
			case 3:
				if (!A_0.CanSeek)
				{
					num2 = 2;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_009F;
				}
				break;
			}
			if (true)
			{
			}
			if (!A_0.CanRead)
			{
				break;
			}
			num2 = 1;
		}
		IL_004D:
		throw new ArgumentException(PdfNamedAction.b("\ueb87\ueb89\ue28b꺍ﺏ\ufd91\ue093뚕\ued97\ue999鍊뺝풟쪡솣蚥\udba7\udaa9즫춭\ud9af풱\uddb3펵\udcb7骹쾻쪽늿ꟁꗃꯅ\ue6c7", num), PdfNamedAction.b("\uee87\ue389\ue08b\ueb8d", num));
		IL_0087:
		goto IL_004D;
		IL_009F:
		if (false)
		{
		}
		this.ᜁ = A_0;
		sprᦄ sprᦄ = new sprᦄ();
		base.ᜀ(sprᦄ);
		this.m_sections = new PdfSectionCollection(this);
		spr\u202B spr_u202B = new spr\u202B(A_0);
		spr_u202B.ᜂ(this);
		spr_u202B.ᜊ();
		base.ᜀ(spr_u202B);
		this.ᜂ = this.ᜂ();
		base.ᜀ(this.ᜄ());
		this.ᜃ();
		this.ᜅ();
		this.ᜆ();
	}

	// Token: 0x060027DE RID: 10206 RVA: 0x001E6F08 File Offset: 0x001E5F08
	private void ᜆ()
	{
		int num = 2;
		for (;;)
		{
			spr\u1C3E spr_u1C3E = base.CrossTable.ᜊ().ᜈ(PdfNamedAction.b("쵿\ue381\uf683\ued85솇\ue489\uea8b\ue18d", num)) as spr\u1C3E;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00D5;
				case 1:
				{
					spr\u1DD5 spr_u1DD = spr_u1C3E.ᜈ(PdfNamedAction.b("쵿\ue381\uf683\ued85\ued87\uee89", num)) as spr\u1DD5;
					base.FileStructure.TaggedPdf = spr_u1DD.ᜃ();
					num2 = 4;
					continue;
				}
				case 2:
					num2 = 0;
					continue;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D5;
					default:
						if (false)
						{
						}
						if (spr_u1C3E != null)
						{
							if (true)
							{
							}
							num2 = 2;
							continue;
						}
						return;
					}
					break;
				case 4:
					return;
				}
				break;
				IL_00D5:
				if (!spr_u1C3E.ᜆ(PdfNamedAction.b("쵿\ue381\uf683\ued85\ued87\uee89", num)))
				{
					return;
				}
				num2 = 1;
			}
		}
	}

	// Token: 0x060027DF RID: 10207 RVA: 0x001E7010 File Offset: 0x001E6010
	private void ᜅ()
	{
		int num = 15;
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u239C spr_u239C = new spr\u239C(this.ᜁ);
				spr_u239C.ᜀ(0L);
				string text = spr_u239C.ᜂ();
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						spr᱅.៤ = new Dictionary<string, int>(7)
						{
							{
								PdfNamedAction.b("\udd8c쮎힐뺒꒔릖궘", num),
								0
							},
							{
								PdfNamedAction.b("\udd8c쮎힐뺒꒔릖ꦘ", num),
								1
							},
							{
								PdfNamedAction.b("\udd8c쮎힐뺒꒔릖ꢘ", num),
								2
							},
							{
								PdfNamedAction.b("\udd8c쮎힐뺒꒔릖ꮘ", num),
								3
							},
							{
								PdfNamedAction.b("\udd8c쮎힐뺒꒔릖ꪘ", num),
								4
							},
							{
								PdfNamedAction.b("\udd8c쮎힐뺒꒔릖겘", num),
								5
							},
							{
								PdfNamedAction.b("\udd8c쮎힐뺒꒔릖꾘", num),
								6
							}
						};
						if (true)
						{
						}
						num2 = 8;
						continue;
					case 1:
						text = spr_u239C.ᜂ();
						num2 = 5;
						continue;
					case 2:
						if (text.StartsWith(PdfNamedAction.b("ꢌ", num)))
						{
							num2 = 1;
							continue;
						}
						return;
					case 3:
					{
						string text2;
						int num3;
						if (spr᱅.៤.TryGetValue(text2, out num3))
						{
							num2 = 10;
							continue;
						}
						return;
					}
					case 4:
						goto IL_0146;
					case 5:
						if (text != null)
						{
							num2 = 13;
							continue;
						}
						return;
					case 6:
						if (spr᱅.៤ == null)
						{
							num2 = 0;
							continue;
						}
						goto IL_021C;
					case 7:
						goto IL_0113;
					case 8:
						goto IL_021C;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0113;
						default:
						{
							if (false)
							{
							}
							int num3;
							switch (num3)
							{
							case 0:
								goto IL_00B3;
							case 1:
								goto IL_020F;
							case 2:
								goto IL_00A6;
							case 3:
								goto IL_0115;
							case 4:
								goto IL_00E6;
							case 5:
								goto IL_0202;
							case 6:
								base.FileStructure.Version = PdfVersion.Version1_6;
								num2 = 4;
								continue;
							default:
								num2 = 12;
								continue;
							}
							break;
						}
						}
						break;
					case 10:
						num2 = 9;
						continue;
					case 11:
					{
						string text2;
						if ((text2 = text) != null)
						{
							num2 = 7;
							continue;
						}
						return;
					}
					case 12:
						return;
					case 13:
						num2 = 11;
						continue;
					}
					break;
					IL_0113:
					num2 = 6;
					continue;
					IL_021C:
					num2 = 3;
				}
			}
			IL_00A6:
			base.FileStructure.Version = PdfVersion.Version1_1;
			return;
			IL_00B3:
			base.FileStructure.Version = PdfVersion.Version1_4;
			return;
			IL_00E6:
			base.FileStructure.Version = PdfVersion.Version1_3;
			return;
			IL_0115:
			base.FileStructure.Version = PdfVersion.Version1_2;
			base.FileStructure.IncrementalUpdate = false;
			return;
			IL_0146:
			return;
			IL_0202:
			base.FileStructure.Version = PdfVersion.Version1_5;
			return;
			IL_020F:
			base.FileStructure.Version = PdfVersion.Version1_0;
			return;
		}
	}

	// Token: 0x060027E0 RID: 10208 RVA: 0x001E72F8 File Offset: 0x001E62F8
	private spr\u21D8 ᜄ()
	{
		spr\u21D8 spr_u21D;
		for (;;)
		{
			IL_0042:
			spr_u21D = new spr\u21D8(this, base.CrossTable.ᜊ());
			base.PdfObjects.ᜀ(base.CrossTable.ᜊ(), spr_u21D);
			spr\u1C3E spr_u1C3E = spr_u21D;
			int num = 1;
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
						this.ᜀ(spr_u1C3E);
						goto IL_0089;
					case 1:
						if (spr_u1C3E != null)
						{
							num = 0;
							continue;
						}
						return spr_u21D;
					case 2:
						return spr_u21D;
					}
					goto IL_0042;
				}
				IL_0089:
				num = 2;
			}
		}
		return spr_u21D;
	}

	// Token: 0x060027E1 RID: 10209 RVA: 0x001E739C File Offset: 0x001E639C
	private new void ᜀ(spr\u1C3E A_0)
	{
		int num = 13;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				spr\u1C3E spr_u1C3E;
				if (spr_u1C3E.ᜆ(PdfNamedAction.b("얊\ue88c\uea8e\uf590튒\ue594\ue796ﲘ漢\uef9cﺞ쾠삢삤풦", num)))
				{
					num2 = 16;
					continue;
				}
				return;
			}
			case 2:
			{
				spr\u1C3E spr_u1C3E = A_0.ᜈ(PdfNamedAction.b("쪊\uee8cﶎﺐ햒杖\ue596\uf498", num)) as spr\u1C3E;
				num2 = 3;
				continue;
			}
			case 3:
			{
				spr\u1C3E spr_u1C3E;
				if (spr_u1C3E.ᜆ(PdfNamedAction.b("펊쮌캎", num)))
				{
					num2 = 17;
					continue;
				}
				num2 = 0;
				continue;
			}
			case 4:
				num2 = 7;
				continue;
			case 5:
			{
				spr\u1C3E spr_u1C3E2;
				if (spr_u1C3E2.ᜆ(PdfNamedAction.b("펊쮌캎", num)))
				{
					goto IL_0102;
				}
				goto IL_01E2;
			}
			case 6:
			{
				spr\u1C3E spr_u1C3E2;
				if (spr_u1C3E2 != null)
				{
					num2 = 4;
					continue;
				}
				return;
			}
			case 7:
			{
				spr\u1C3E spr_u1C3E2;
				if (spr_u1C3E2.ᜆ(PdfNamedAction.b("얊\ue88c\uea8e\uf590튒\ue594\ue796ﲘ漢\uef9cﺞ쾠삢삤풦", num)))
				{
					num2 = 9;
					continue;
				}
				return;
			}
			case 8:
			{
				spr\u1C3E spr_u1C3E2;
				if (spr_u1C3E2 != null)
				{
					num2 = 15;
					continue;
				}
				goto IL_01E2;
			}
			case 9:
				goto IL_0293;
			case 10:
				if (A_0.ᜈ(PdfNamedAction.b("쪊\uee8cﶎﺐ햒杖\ue596\uf498", num)) is spr\u1C3E)
				{
					num2 = 2;
					continue;
				}
				return;
			case 11:
				num2 = 18;
				continue;
			case 12:
			{
				spr\u1736 spr_u = A_0.ᜈ(PdfNamedAction.b("쪊\uee8cﶎﺐ햒杖\ue596\uf498", num)) as spr\u1736;
				spr\u1C3E spr_u1C3E2 = spr_u.ᜅ() as spr\u1C3E;
				num2 = 8;
				continue;
			}
			case 13:
				goto IL_010D;
			case 14:
				goto IL_01DD;
			case 15:
				if (true)
				{
				}
				num2 = 5;
				continue;
			case 16:
				this.ᜁ(true);
				num2 = 14;
				continue;
			case 17:
				goto IL_00D1;
			case 18:
				if (A_0.ᜈ(PdfNamedAction.b("쪊\uee8cﶎﺐ햒杖\ue596\uf498", num)) is spr\u1736)
				{
					num2 = 12;
					continue;
				}
				num2 = 10;
				continue;
			}
			if (A_0.ᜆ(PdfNamedAction.b("쪊\uee8cﶎﺐ햒杖\ue596\uf498", num)))
			{
				num2 = 11;
				continue;
			}
			return;
			IL_0102:
			num2 = 13;
			continue;
			IL_01E2:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0102;
			default:
				if (false)
				{
				}
				num2 = 6;
				break;
			}
		}
		IL_00D1:
		this.ᜁ(true);
		return;
		IL_010D:
		this.ᜁ(true);
		return;
		IL_01DD:
		return;
		IL_0293:
		this.ᜁ(true);
	}

	// Token: 0x060027E2 RID: 10210 RVA: 0x001E764C File Offset: 0x001E664C
	private void ᜃ()
	{
		int num = 2;
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u1C3E spr_u1C3E = null;
				spr\u23E2 spr_u23E = base.CrossTable.ᜋ().ᜈ(PdfNamedAction.b("쥿\uec81\ue283\ue985", num));
				int num2 = 27;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
					{
						XmpMetadata xmpMetadata;
						spr_u1C3E.ᜀ(PdfNamedAction.b("쵿\ued81\ue083슅\ue987ﺉ\ue98b", num), new sprᡧ(xmpMetadata.BasicSchema.ᜋ().ToString(PdfNamedAction.b("勵ﮁﶃﾅ얇잉\ue88b\uea8d\ud88f\uda91煉ﮕ\ueb97\ue999", num))));
						num2 = 25;
						continue;
					}
					case 1:
					{
						XmpMetadata xmpMetadata;
						if (xmpMetadata.DublinCoreSchema.ᜂ().ᜀ() != (spr_u1C3E.ᜈ(PdfNamedAction.b("푿\ueb81\uf083\uea85\ued87", num)) as sprᡧ).ᜋ())
						{
							num2 = 62;
							continue;
						}
						goto IL_031B;
					}
					case 2:
						num2 = 45;
						continue;
					case 3:
					{
						DateTime dateTime;
						if (dateTime.ToString() != string.Empty)
						{
							num2 = 28;
							continue;
						}
						goto IL_093C;
					}
					case 4:
						if (spr_u1C3E.ᜆ(PdfNamedAction.b("푿\ueb81\uf083\uea85\ued87", num)))
						{
							num2 = 60;
							continue;
						}
						goto IL_031B;
					case 5:
					{
						XmpMetadata xmpMetadata;
						if (xmpMetadata.BasicSchema.ᜌ() != (spr_u1C3E.ᜈ(PdfNamedAction.b("썿\uf081\ue183\ue785ﲇ\ue589ﺋ", num)) as sprᡧ).ᜋ())
						{
							num2 = 17;
							continue;
						}
						goto IL_0299;
					}
					case 6:
						if (this.ᜂ)
						{
							num2 = 2;
							continue;
						}
						goto IL_093C;
					case 7:
					{
						XmpMetadata xmpMetadata;
						if (xmpMetadata.PDFSchema.ᜅ() != string.Empty)
						{
							num2 = 61;
							continue;
						}
						goto IL_0683;
					}
					case 8:
					{
						DateTime dateTime2;
						if (dateTime2.ToString() != string.Empty)
						{
							num2 = 19;
							continue;
						}
						goto IL_0217;
					}
					case 9:
					{
						XmpMetadata xmpMetadata;
						if (xmpMetadata.DublinCoreSchema.ᜍ().ᜄ()[0] != string.Empty)
						{
							num2 = 14;
							continue;
						}
						goto IL_0406;
					}
					case 10:
					{
						XmpMetadata xmpMetadata;
						if (xmpMetadata.BasicSchema != null)
						{
							num2 = 24;
							continue;
						}
						goto IL_0217;
					}
					case 11:
						goto IL_0217;
					case 12:
					{
						XmpMetadata xmpMetadata;
						if (xmpMetadata.DublinCoreSchema.ᜍ().ᜄ() != null)
						{
							num2 = 42;
							continue;
						}
						goto IL_0406;
					}
					case 13:
						goto IL_07FC;
					case 14:
						num2 = 49;
						continue;
					case 15:
					{
						XmpMetadata xmpMetadata;
						DateTime dateTime = xmpMetadata.BasicSchema.ᜋ();
						num2 = 3;
						continue;
					}
					case 16:
						if (spr_u1C3E != null)
						{
							num2 = 38;
							continue;
						}
						goto IL_093C;
					case 17:
					{
						XmpMetadata xmpMetadata;
						spr_u1C3E.ᜀ(PdfNamedAction.b("썿\uf081\ue183\ue785ﲇ\ue589ﺋ", num), new sprᡧ(xmpMetadata.BasicSchema.ᜌ()));
						num2 = 43;
						continue;
					}
					case 18:
					{
						XmpMetadata xmpMetadata;
						if (xmpMetadata.DublinCoreSchema.ᜂ().ᜀ() != string.Empty)
						{
							num2 = 47;
							continue;
						}
						goto IL_031B;
					}
					case 19:
					{
						XmpMetadata xmpMetadata;
						DateTime dateTime3 = xmpMetadata.BasicSchema.ᜅ();
						num2 = 32;
						continue;
					}
					case 20:
						return;
					case 21:
						num2 = 5;
						continue;
					case 22:
						num2 = 12;
						continue;
					case 23:
						if (spr_u1C3E.ᜆ(PdfNamedAction.b("셿\uf781\uf083\uee85\ue787\uf889", num)))
						{
							num2 = 22;
							continue;
						}
						goto IL_0406;
					case 24:
					{
						XmpMetadata xmpMetadata;
						DateTime dateTime2 = xmpMetadata.BasicSchema.ᜅ();
						num2 = 8;
						continue;
					}
					case 25:
						goto IL_093C;
					case 26:
						if (spr_u1C3E.ᜆ(PdfNamedAction.b("큿\uf081\ueb83\ue285ﶇ\ue989\ue98bﲍ", num)))
						{
							num2 = 39;
							continue;
						}
						goto IL_0683;
					case 27:
						if (spr_u23E != null)
						{
							num2 = 53;
							continue;
						}
						goto IL_07FC;
					case 28:
					{
						XmpMetadata xmpMetadata;
						DateTime dateTime4 = xmpMetadata.BasicSchema.ᜋ();
						num2 = 52;
						continue;
					}
					case 29:
					{
						XmpMetadata xmpMetadata;
						if (xmpMetadata.BasicSchema.ᜌ() != string.Empty)
						{
							num2 = 21;
							continue;
						}
						goto IL_0299;
					}
					case 30:
						if (spr_u1C3E.ᜆ(PdfNamedAction.b("썿\uf081\ue183\ue785ﲇ\ue589ﺋ", num)))
						{
							num2 = 37;
							continue;
						}
						goto IL_0299;
					case 31:
					{
						XmpMetadata xmpMetadata = base.Catalog.ᜉ();
						num2 = 26;
						continue;
					}
					case 32:
					{
						DateTime dateTime3;
						if (dateTime3.ToString() != (spr_u1C3E.ᜈ(PdfNamedAction.b("썿\uf081\ue183\ue785ﲇ\ue389\ue38b\ue08d풏\uf391\ue093\uf395", num)) as sprᡧ).ᜋ())
						{
							num2 = 64;
							continue;
						}
						goto IL_0217;
					}
					case 33:
					{
						XmpMetadata xmpMetadata;
						if (xmpMetadata.DublinCoreSchema != null)
						{
							num2 = 65;
							continue;
						}
						goto IL_031B;
					}
					case 34:
					{
						XmpMetadata xmpMetadata;
						spr_u1C3E.ᜀ(PdfNamedAction.b("셿\uf781\uf083\uee85\ue787\uf889", num), new sprᡧ(xmpMetadata.DublinCoreSchema.ᜍ().ᜄ()[0]));
						num2 = 35;
						continue;
					}
					case 35:
						goto IL_0406;
					case 36:
						goto IL_0683;
					case 37:
						goto IL_034C;
					case 38:
						num2 = 6;
						continue;
					case 39:
						num2 = 58;
						continue;
					case 40:
					{
						XmpMetadata xmpMetadata;
						spr_u1C3E.ᜀ(PdfNamedAction.b("큿\uf081\ueb83\ue285ﶇ\ue989\ue98bﲍ", num), new sprᡧ(xmpMetadata.PDFSchema.ᜅ()));
						num2 = 36;
						continue;
					}
					case 41:
						if (spr_u1C3E.ᜆ(PdfNamedAction.b("쵿\ued81\ue083슅\ue987ﺉ\ue98b", num)))
						{
							num2 = 44;
							continue;
						}
						goto IL_093C;
					case 42:
						num2 = 9;
						continue;
					case 43:
						goto IL_0299;
					case 44:
						num2 = 59;
						continue;
					case 45:
						if (base.Catalog.ᜉ() != null)
						{
							num2 = 31;
							continue;
						}
						goto IL_093C;
					case 46:
						this.ᜇ = new PdfDocumentInformation(spr_u1C3E, base.Catalog);
						base.PdfObjects.ᜀ(spr_u1C3E, ((sprℓ)this.ᜇ).ᜀ());
						num2 = 20;
						continue;
					case 47:
						num2 = 1;
						continue;
					case 48:
						num2 = 10;
						continue;
					case 49:
					{
						XmpMetadata xmpMetadata;
						if (xmpMetadata.DublinCoreSchema.ᜍ().ᜄ()[0] != (spr_u1C3E.ᜈ(PdfNamedAction.b("셿\uf781\uf083\uee85\ue787\uf889", num)) as sprᡧ).ᜋ())
						{
							num2 = 34;
							continue;
						}
						goto IL_0406;
					}
					case 50:
						if (spr_u1C3E.ᜆ(PdfNamedAction.b("썿\uf081\ue183\ue785ﲇ\ue389\ue38b\ue08d풏\uf391\ue093\uf395", num)))
						{
							num2 = 48;
							continue;
						}
						goto IL_0217;
					case 51:
						num2 = 7;
						continue;
					case 52:
					{
						DateTime dateTime4;
						if (dateTime4.ToString() != (spr_u1C3E.ᜈ(PdfNamedAction.b("쵿\ued81\ue083슅\ue987ﺉ\ue98b", num)) as sprᡧ).ᜋ())
						{
							num2 = 0;
							continue;
						}
						goto IL_093C;
					}
					case 53:
					{
						spr\u1736 spr_u = new spr\u1736(spr_u23E);
						spr_u1C3E = spr\u202B.ᜂ(spr_u) as spr\u1C3E;
						num2 = 13;
						continue;
					}
					case 54:
						num2 = 29;
						continue;
					case 55:
					{
						XmpMetadata xmpMetadata;
						if (xmpMetadata.BasicSchema != null)
						{
							num2 = 54;
							continue;
						}
						goto IL_0299;
					}
					case 56:
						if (spr_u1C3E != null)
						{
							num2 = 46;
							continue;
						}
						return;
					case 57:
					{
						XmpMetadata xmpMetadata;
						if (xmpMetadata.PDFSchema.ᜅ() != (spr_u1C3E.ᜈ(PdfNamedAction.b("큿\uf081\ueb83\ue285ﶇ\ue989\ue98bﲍ", num)) as sprᡧ).ᜋ())
						{
							num2 = 40;
							continue;
						}
						goto IL_0683;
					}
					case 58:
					{
						XmpMetadata xmpMetadata;
						if (xmpMetadata.PDFSchema != null)
						{
							num2 = 51;
							continue;
						}
						goto IL_0683;
					}
					case 59:
					{
						XmpMetadata xmpMetadata;
						if (xmpMetadata.BasicSchema == null)
						{
							goto IL_093C;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_034C;
						default:
							if (false)
							{
							}
							num2 = 15;
							continue;
						}
						break;
					}
					case 60:
						num2 = 33;
						continue;
					case 61:
						num2 = 57;
						continue;
					case 62:
					{
						XmpMetadata xmpMetadata;
						spr_u1C3E.ᜀ(PdfNamedAction.b("푿\ueb81\uf083\uea85\ued87", num), new sprᡧ(xmpMetadata.DublinCoreSchema.ᜂ().ᜀ()));
						num2 = 63;
						continue;
					}
					case 63:
						goto IL_031B;
					case 64:
					{
						XmpMetadata xmpMetadata;
						spr_u1C3E.ᜀ(PdfNamedAction.b("썿\uf081\ue183\ue785ﲇ\ue389\ue38b\ue08d풏\uf391\ue093\uf395", num), new sprᡧ(xmpMetadata.BasicSchema.ᜅ().ToString(PdfNamedAction.b("勵ﮁﶃﾅ얇잉\ue88b\uea8d\ud88f\uda91煉ﮕ\ueb97\ue999", num))));
						num2 = 11;
						continue;
					}
					case 65:
						num2 = 18;
						continue;
					}
					break;
					IL_0217:
					num2 = 41;
					continue;
					IL_0299:
					num2 = 50;
					continue;
					IL_031B:
					num2 = 30;
					continue;
					IL_034C:
					num2 = 55;
					continue;
					IL_0406:
					num2 = 4;
					continue;
					IL_0683:
					num2 = 23;
					continue;
					IL_07FC:
					num2 = 16;
					continue;
					IL_093C:
					num2 = 56;
				}
			}
			return;
		}
	}

	// Token: 0x060027E3 RID: 10211 RVA: 0x001E8028 File Offset: 0x001E7028
	private new bool ᜂ()
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				flag = false;
				spr\u1C3E spr_u1C3E = base.CrossTable.ᜋ();
				spr\u1C3E spr_u1C3E2 = base.CrossTable.ᜇ();
				bool flag2 = true;
				int num2 = 15;
				for (;;)
				{
					spr\u23E2 spr_u23E;
					switch (num2)
					{
					case 0:
						goto IL_0289;
					case 1:
						num2 = 10;
						continue;
					case 2:
						if (spr_u1C3E2 != null)
						{
							num2 = 1;
							continue;
						}
						return flag;
					case 3:
						goto IL_0256;
					case 4:
					{
						if (spr_u23E == null)
						{
							num2 = 0;
							continue;
						}
						spr\u2077 spr_u = spr_u23E as spr\u2077;
						sprᡧ sprᡧ = spr_u.ᜂ(0) as sprᡧ;
						flag = true;
						spr\u23B8 spr_u23B = new spr\u23B8();
						spr_u23B.ᜁ(spr_u1C3E2);
						num2 = 7;
						continue;
					}
					case 5:
						if (true)
						{
						}
						num2 = 11;
						continue;
					case 6:
						goto IL_01B3;
					case 7:
					{
						sprᡧ sprᡧ;
						spr\u23B8 spr_u23B;
						if (!spr_u23B.ᜀ(this.ᜀ, sprᡧ))
						{
							num2 = 6;
							continue;
						}
						spr_u1C3E2.ᜃ(false);
						base.ᜀ(new PdfSecurity
						{
							Encryptor = spr_u23B
						});
						base.CrossTable.ᜀ(spr_u23B);
						num2 = 8;
						continue;
					}
					case 8:
						goto IL_01F0;
					case 9:
						this.ᜀ = string.Empty;
						num2 = 3;
						continue;
					case 10:
						if (flag2)
						{
							num2 = 16;
							continue;
						}
						return flag;
					case 11:
						if (spr_u1C3E2.ᜆ(PdfNamedAction.b("쎅\ue687\ue989ﺋ\uf78d\ue08f\ue691\ud993\uf395\uec97ﮙ\uf89bﾝ풟쎡", num)))
						{
							num2 = 12;
							continue;
						}
						goto IL_021A;
					case 12:
						goto IL_00D8;
					case 13:
						goto IL_021A;
					case 14:
						if (this.ᜀ == null)
						{
							num2 = 9;
							continue;
						}
						goto IL_0256;
					case 15:
						if (spr_u1C3E2 != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_021A;
					case 16:
						num2 = 14;
						continue;
					}
					break;
					IL_00D8:
					flag2 = (spr_u1C3E2.ᜈ(PdfNamedAction.b("쎅\ue687\ue989ﺋ\uf78d\ue08f\ue691\ud993\uf395\uec97ﮙ\uf89bﾝ풟쎡", num)) as spr\u1DD5).ᜃ();
					num2 = 13;
					continue;
					IL_021A:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D8;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					IL_0256:
					spr_u23E = spr_u1C3E.ᜈ(PdfNamedAction.b("쾅첇", num));
					num2 = 4;
				}
			}
			IL_01B3:
			this.Close(true);
			throw new PdfDocumentException(PdfNamedAction.b("\ue585\ue987\ue489겋\ue08dﾏ\ue691뒓秊\ue897ﾙ\uf29b뺝솟첡蒣쎥욧즩\udeab\ud7ad삯욱톳튵颷\udeb9펻\uddbd떿꿁ꇃ\ua8c5볇\ue4c9\ueccb髍룏럑\uf4d3ꛕ맗꧙꿛\ua9dd迟郡胣웥臧駩쳫蟭黯蓱闳髵釷黹틻", num));
			IL_01F0:
			return flag;
			IL_0289:
			throw new PdfDocumentException(PdfNamedAction.b("펅\ue687\ueb89\uee8b\ue28d\uf58f늑\ue093秊뢗ﺙ鍊ﶝ튟\udba1풣튥袧캩쎫춭얯\udfb1톳\ud8b5첷骹쮻ힽ뒿\uaac1ꯃ독볇\ueac9藋諍ﻏ", num));
		}
		}
	}

	// Token: 0x060027E4 RID: 10212 RVA: 0x001E82E8 File Offset: 0x001E72E8
	private spr\u1C3E ᜁ()
	{
		int num = 11;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		spr\u21D8 spr_u21D = base.Catalog;
		return spr\u202B.ᜂ(spr_u21D.ᜈ(PdfNamedAction.b("좈\ue88aﾌ\ue08e힐ﲒ\ue794殺", num))) as spr\u1C3E;
	}

	// Token: 0x060027E5 RID: 10213 RVA: 0x001E8354 File Offset: 0x001E7354
	private new spr\u1C3E ᜀ()
	{
		int num = 10;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		spr\u21D8 spr_u21D = base.Catalog;
		return spr\u202B.ᜂ(spr_u21D.ᜈ(PdfNamedAction.b("욇\ueb89\ue18b\ueb8d\ue38f", num))) as spr\u1C3E;
	}

	// Token: 0x060027E6 RID: 10214 RVA: 0x001E83C0 File Offset: 0x001E73C0
	private void ᜁ(spr\u256B A_0)
	{
		for (;;)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0061:
				this.\u1713();
				num = 1;
				break;
			default:
				if (false)
				{
				}
				A_0.ᜀ(this);
				num = 2;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0061;
				case 1:
					goto IL_0071;
				case 2:
					if (true)
					{
					}
					if (this.ᜎ)
					{
						num = 0;
						continue;
					}
					goto IL_0073;
				}
				break;
			}
		}
		IL_0071:
		IL_0073:
		base.CrossTable.ᜅ(A_0);
		sprᨰ sprᨰ = new sprᨰ(A_0);
		base.ᜀ(sprᨰ);
	}

	// Token: 0x060027E7 RID: 10215 RVA: 0x001E845C File Offset: 0x001E745C
	private new void ᜀ(spr\u256B A_0)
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
		long length = this.ᜁ.Length;
		byte[] array = new byte[length];
		this.ᜁ.Position = 0L;
		this.ᜁ.Read(array, 0, (int)length);
		A_0.ᜀ(array);
	}

	// Token: 0x060027E8 RID: 10216 RVA: 0x001E84D0 File Offset: 0x001E74D0
	private new Stream ᜀ(Stream A_0)
	{
		switch (0)
		{
		default:
		{
			byte[] array;
			int num;
			for (;;)
			{
				array = new byte[A_0.Length];
				A_0.Position = 0L;
				A_0.Read(array, 0, array.Length);
				num = array.Length - 1;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A1;
				default:
				{
					if (false)
					{
					}
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_007F;
						case 1:
							goto IL_00A1;
						case 2:
							if (array[num] != 0)
							{
								num2 = 1;
								continue;
							}
							num--;
							num2 = 3;
							continue;
						case 3:
							goto IL_007F;
						}
						break;
						IL_007F:
						if (true)
						{
						}
						num2 = 2;
					}
					break;
				}
				}
			}
			IL_00A1:
			byte[] array2 = new byte[num + 1];
			Array.Copy(array, array2, num + 1);
			MemoryStream memoryStream = new MemoryStream();
			memoryStream.Write(array2, 0, array2.Length);
			A_0.Dispose();
			return memoryStream;
		}
		}
	}

	// Token: 0x04002021 RID: 8225
	private new string ᜀ;

	// Token: 0x04002022 RID: 8226
	private new Stream ᜁ;

	// Token: 0x04002023 RID: 8227
	private new bool ᜂ;

	// Token: 0x04002024 RID: 8228
	private PdfFormWidget ᜃ;

	// Token: 0x04002025 RID: 8229
	private PdfBookmarkCollection ᜄ;

	// Token: 0x04002026 RID: 8230
	private bool ᜅ;

	// Token: 0x04002027 RID: 8231
	private bool ᜆ;

	// Token: 0x04002028 RID: 8232
	private PdfDocumentInformation ᜇ;

	// Token: 0x04002029 RID: 8233
	private new MemoryStream ᜈ;

	// Token: 0x0400202A RID: 8234
	private PdfColorSpace ᜉ;

	// Token: 0x0400202B RID: 8235
	private PdfAttachmentCollection ᜊ;

	// Token: 0x0400202C RID: 8236
	private string ᜋ;

	// Token: 0x0400202D RID: 8237
	private PdfPageNumber ᜌ;

	// Token: 0x0400202E RID: 8238
	private PdfPageNumberCollection ᜍ;

	// Token: 0x0400202F RID: 8239
	private bool ᜎ;

	// Token: 0x04002030 RID: 8240
	private new bool ᜏ;

	// Token: 0x04002031 RID: 8241
	private string ᜐ;

	// Token: 0x04002032 RID: 8242
	private PdfConformanceLevel ᜑ;
}
