using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using System.Xml.Xsl;
using Spire.CompoundFile.Doc;
using Spire.Doc;
using Spire.Doc.Interface;

// Token: 0x020003E8 RID: 1000
internal class spr\u22DE
{
	// Token: 0x06003811 RID: 14353 RVA: 0x00347F98 File Offset: 0x00346F98
	public void ᜀ(IDocument A_0, string A_1)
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
		XslTransform xslTransform = new XslTransform();
		xslTransform.Load(spr\u22DE.ᜃ(), null, null);
		MemoryStream memoryStream = new MemoryStream();
		this.\u171D = (Document)A_0;
		A_0.SaveToFile(memoryStream, FileFormat.Xml);
		memoryStream.Position = 0L;
		this.\u171C.Load(memoryStream);
		this.ᜂ();
		XmlTextWriter xmlTextWriter = new XmlTextWriter(A_1, Encoding.UTF8);
		xslTransform.Transform(this.\u171C, null, xmlTextWriter, null);
		xmlTextWriter.Close();
	}

	// Token: 0x06003812 RID: 14354 RVA: 0x0034803C File Offset: 0x0034703C
	public void ᜀ(IDocument A_0, Stream A_1)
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
		XslTransform xslTransform = new XslTransform();
		xslTransform.Load(spr\u22DE.ᜃ(), null, null);
		MemoryStream memoryStream = new MemoryStream();
		this.\u171D = (Document)A_0;
		A_0.SaveToFile(memoryStream, FileFormat.Xml);
		memoryStream.Position = 0L;
		this.\u171C.Load(memoryStream);
		this.ᜂ();
		XmlTextWriter xmlTextWriter = new XmlTextWriter(A_1, Encoding.UTF8);
		xslTransform.Transform(this.\u171C, null, xmlTextWriter, null);
		xmlTextWriter.Close();
	}

	// Token: 0x06003813 RID: 14355 RVA: 0x003480E0 File Offset: 0x003470E0
	private static XmlReader ᜃ()
	{
		int num = 16;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		Stream manifestResourceStream = executingAssembly.GetManifestResourceStream(ClipboardData.b("╵ࡷ፹\u0e7b᭽깿욁\ueb83\ue585ꚇ\ud889\ue98bﶍﾏ\ue791\ue693\uf595ﶗ\ue999늛\ue99d쾟킡삣钥얧용芫횭쎯\udeb1삳", num));
		return new XmlTextReader(manifestResourceStream);
	}

	// Token: 0x06003814 RID: 14356 RVA: 0x00348148 File Offset: 0x00347148
	private void ᜂ()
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
		this.ᜁ();
		this.ᜀ();
	}

	// Token: 0x06003815 RID: 14357 RVA: 0x00348190 File Offset: 0x00347190
	private void ᜁ()
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			XmlNodeList xmlNodeList = this.\u171C.DocumentElement.SelectNodes(string.Format(ClipboardData.b("൵䡷ݹ卻ս녿ﾁ", num), ClipboardData.b("յᵷ\u1979ࡻ\u177d\uef7f\uec81\uf783", num), ClipboardData.b("յᵷ\u1979ࡻ\u177d\uef7f\uec81", num)));
			int num2 = 0;
			this.\u1718 = new int[xmlNodeList.Count];
			IEnumerator enumerator = xmlNodeList.GetEnumerator();
			try
			{
				int num3 = 9;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_02A6;
					case 2:
						num3 = 0;
						continue;
					case 3:
						goto IL_0238;
					case 4:
						this.\u1718[num2] = 1;
						num3 = 3;
						continue;
					case 5:
					{
						XmlNode xmlNode;
						if (xmlNode.Attributes[ClipboardData.b("㑵\u0a77όᵻᕽ썿\ued81\ue083\ue385", num)].InnerText == ClipboardData.b("㡵\u1777㡹\u0e7b᭽\ue17f\ue981", num))
						{
							num3 = 4;
							continue;
						}
						goto IL_0238;
					}
					case 6:
					{
						XmlNode xmlNode;
						if (xmlNode.Attributes[ClipboardData.b("㑵\u0a77όᵻᕽ썿\ued81\ue083\ue385", num)] != null)
						{
							num3 = 8;
							continue;
						}
						goto IL_0238;
					}
					case 7:
					{
						if (!enumerator.MoveNext())
						{
							num3 = 2;
							continue;
						}
						if (true)
						{
						}
						XmlNode xmlNode = (XmlNode)enumerator.Current;
						this.\u1718[num2] = 0;
						num3 = 6;
						continue;
					}
					case 8:
						num3 = 5;
						continue;
					}
					IL_0215:
					num3 = 7;
					continue;
					goto IL_0215;
					IL_0238:
					num2++;
					num3 = 1;
				}
				IL_02A6:
				goto IL_0166;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num3 = 0;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							if (disposable != null)
							{
								num3 = 2;
								continue;
							}
							goto IL_02F3;
						case 1:
							goto IL_02F1;
						case 2:
							disposable.Dispose();
							num3 = 1;
							continue;
						}
						break;
					}
				}
				IL_02F1:
				IL_02F3:;
			}
			return;
			for (;;)
			{
				IL_0166:
				num2 = 1;
				IEnumerator enumerator2 = xmlNodeList.GetEnumerator();
				try
				{
					int num3 = 0;
					for (;;)
					{
						switch (num3)
						{
						case 1:
						{
							if (!enumerator2.MoveNext())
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
									num3 = 4;
									continue;
								}
							}
							XmlNode xmlNode2 = (XmlNode)enumerator2.Current;
							this.ᜀ(xmlNode2, xmlNodeList.Count, num2);
							num2++;
							num3 = 2;
							continue;
						}
						case 3:
							goto IL_0118;
						case 4:
							num3 = 3;
							continue;
						}
						IL_00A9:
						num3 = 1;
						continue;
						goto IL_00A9;
					}
					IL_0118:
					break;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable2 = enumerator2 as IDisposable;
						int num3 = 2;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								disposable2.Dispose();
								num3 = 1;
								continue;
							case 1:
								goto IL_0163;
							case 2:
								if (disposable2 != null)
								{
									num3 = 0;
									continue;
								}
								goto IL_0165;
							}
							break;
						}
					}
					IL_0163:
					IL_0165:;
				}
			}
			return;
		}
		}
	}

	// Token: 0x06003816 RID: 14358 RVA: 0x003484C8 File Offset: 0x003474C8
	private void ᜀ(XmlNode A_0, int A_1, int A_2)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			for (;;)
			{
				XmlNode xmlNode;
				XmlElement xmlElement;
				XmlNode xmlNode2;
				switch (num2)
				{
				case 0:
					goto IL_03E8;
				case 1:
					if (xmlNode != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_0319;
				case 2:
					goto IL_0463;
				case 4:
					xmlElement.SetAttribute(ClipboardData.b("╥ݧѩᡫݭṯݱᅳ", num), ClipboardData.b("㉥\u1a67Ὡ५", num));
					num2 = 18;
					continue;
				case 5:
					xmlElement.AppendChild(xmlNode.Clone());
					xmlNode.ParentNode.RemoveChild(xmlNode);
					num2 = 8;
					continue;
				case 6:
					this.\u1717 = A_0.Attributes[ClipboardData.b("⑥\u1a67ཀྵ൫խ㍯ᵱ\u1073፵", num)].InnerText == ClipboardData.b("⡥൧ᵩ㱫\u0f6dᝯ\u1771", num);
					num2 = 20;
					continue;
				case 7:
					if (this.\u1718[A_2 - 1] == 1)
					{
						num2 = 4;
						continue;
					}
					goto IL_027F;
				case 8:
					goto IL_0319;
				case 9:
					if (xmlNode2 != null)
					{
						num2 = 14;
						continue;
					}
					goto IL_02F1;
				case 10:
					try
					{
						num2 = 4;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_0205;
							case 2:
							{
								IEnumerator enumerator;
								if (!enumerator.MoveNext())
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
										num2 = 3;
										continue;
									}
								}
								XmlNode xmlNode3 = (XmlNode)enumerator.Current;
								this.ᜄ(xmlNode3);
								num2 = 1;
								continue;
							}
							case 3:
								num2 = 0;
								continue;
							}
							IL_01A2:
							num2 = 2;
							continue;
							goto IL_01A2;
						}
						IL_0205:
						goto IL_02F1;
					}
					finally
					{
						for (;;)
						{
							IEnumerator enumerator;
							IDisposable disposable = enumerator as IDisposable;
							num2 = 0;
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
									goto IL_0252;
								case 1:
									disposable.Dispose();
									num2 = 2;
									continue;
								case 2:
									goto IL_0250;
								}
								break;
							}
						}
						IL_0250:
						IL_0252:;
					}
					goto IL_0253;
				case 11:
					return;
				case 12:
					if (true)
					{
					}
					num2 = 19;
					continue;
				case 13:
					if (this.\u1717)
					{
						num2 = 16;
						continue;
					}
					return;
				case 14:
				{
					IEnumerator enumerator = xmlNode2.ChildNodes.GetEnumerator();
					num2 = 10;
					continue;
				}
				case 15:
					if (this.\u1718[A_2 - 1] == 1)
					{
						num2 = 17;
						continue;
					}
					goto IL_0253;
				case 16:
				{
					xmlElement = this.\u171C.CreateElement(ClipboardData.b("ཥᱧཀྵū", num));
					XmlAttribute xmlAttribute = this.\u171C.CreateAttribute(ClipboardData.b("ብᅧ\u1a69५", num));
					xmlAttribute.InnerText = ClipboardData.b("㙥१ᡩ൫७ɯ፱ѳṵ", num);
					XmlAttribute xmlAttribute2 = this.\u171C.CreateAttribute(ClipboardData.b("㕥୧ṩ㱫ᱭo", num));
					xmlAttribute2.InnerText = ClipboardData.b("㉥\u1a67Ὡ५", num);
					xmlElement.Attributes.Append(xmlAttribute);
					xmlElement.Attributes.Append(xmlAttribute2);
					num2 = 7;
					continue;
				}
				case 17:
					this.\u1717 = true;
					num2 = 21;
					continue;
				case 18:
					goto IL_027F;
				case 19:
					if (A_2 == A_1)
					{
						num2 = 0;
						continue;
					}
					goto IL_0463;
				case 20:
					goto IL_02C7;
				case 21:
					goto IL_0253;
				case 22:
					if (A_1 != 1)
					{
						num2 = 12;
						continue;
					}
					goto IL_03E8;
				}
				if (A_0.Attributes[ClipboardData.b("⑥\u1a67ཀྵ൫խ㍯ᵱ\u1073፵", num)] != null)
				{
					num2 = 6;
					continue;
				}
				goto IL_02C7;
				IL_0253:
				num2 = 22;
				continue;
				IL_027F:
				XmlNode xmlNode4;
				xmlElement.AppendChild(xmlNode4.Clone());
				XmlNode xmlNode5;
				xmlElement.AppendChild(xmlNode5.Clone());
				num2 = 1;
				continue;
				IL_02C7:
				num2 = 15;
				continue;
				IL_02F1:
				num2 = 13;
				continue;
				IL_0319:
				xmlNode2.AppendChild(xmlElement);
				xmlNode4.ParentNode.RemoveChild(xmlNode4);
				xmlNode5.ParentNode.RemoveChild(xmlNode5);
				num2 = 11;
				continue;
				IL_03E8:
				this.\u1717 = false;
				num2 = 2;
				continue;
				IL_0463:
				XmlAttribute xmlAttribute3 = this.\u171C.CreateAttribute(ClipboardData.b("㙥\u1a67թᱫ❭ṯ㝱\u1a73ት⡷᭹\u0e7b", num));
				xmlAttribute3.InnerText = this.\u1717.ToString();
				A_0.Attributes.Append(xmlAttribute3);
				XmlNode xmlNode6 = A_0.SelectSingleNode(ClipboardData.b("ѥݧ\u0e69ᕫ", num));
				xmlNode2 = xmlNode6.SelectSingleNode(ClipboardData.b("ᙥ१ᡩ൫७ɯ፱ѳṵ୷", num));
				xmlNode4 = A_0.SelectSingleNode(ClipboardData.b("ᙥ१൩५䍭\u036f\u1771s\u0375ࡷ", num));
				xmlNode = A_0.SelectSingleNode(ClipboardData.b("եݧ٩ᥫ\u036dṯű", num));
				xmlNode5 = A_0.SelectSingleNode(ClipboardData.b("\u0e65൧୩\u086b୭ɯű女ၵ\u1777ᕹࡻ᭽\uf27f\uf181", num));
				num2 = 9;
			}
			return;
		}
		}
	}

	// Token: 0x06003817 RID: 14359 RVA: 0x00348A10 File Offset: 0x00347A10
	private void ᜄ(XmlNode A_0)
	{
		int num = 14;
		int num2 = 16;
		for (;;)
		{
			XmlNode xmlNode;
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0072;
				default:
					if (false)
					{
					}
					if (this.\u1719)
					{
						num2 = 14;
						continue;
					}
					return;
				}
				break;
			case 1:
				num2 = 15;
				continue;
			case 2:
				goto IL_0261;
			case 3:
				if (xmlNode != null)
				{
					num2 = 5;
					continue;
				}
				goto IL_00D3;
			case 4:
			{
				XmlNode xmlNode2 = A_0.SelectSingleNode(ClipboardData.b("ѳ\u1775\u0a77᭹᭻౽\ue17f\uf281\uec83ꮅ\uee87\ue589ﺋ\ue38d\uf18f\ue691", num));
				num2 = 9;
				continue;
			}
			case 5:
				this.ᜂ(xmlNode);
				num2 = 10;
				continue;
			case 6:
				if (A_0.Attributes[ClipboardData.b("s\u0f75ࡷό", num)].Value == ClipboardData.b("\u2073\u1775\u1a77ᙹ\u197b", num))
				{
					num2 = 17;
					continue;
				}
				goto IL_0155;
			case 7:
				num2 = 12;
				continue;
			case 8:
				return;
			case 9:
			{
				XmlNode xmlNode2;
				if (xmlNode2 != null)
				{
					num2 = 1;
					continue;
				}
				goto IL_0261;
			}
			case 10:
				goto IL_00D3;
			case 11:
			{
				XmlNode xmlNode2;
				this.\u1719 = xmlNode2.Attributes[ClipboardData.b("⑳\u1775ίό㹻౽\ue57f\ue381\uef83입\uee87ﺉ\ue98bﲍ", num)].InnerText == ClipboardData.b("\u2073ѵ൷ό", num).ToLower();
				num2 = 2;
				continue;
			}
			case 12:
			{
				XmlNode xmlNode2;
				if (xmlNode2.Attributes[ClipboardData.b("⑳\u1775ίό㹻౽\ue57f\ue381\uef83입\uee87ﺉ\ue98bﲍ", num)] != null)
				{
					num2 = 11;
					continue;
				}
				goto IL_0261;
			}
			case 13:
				goto IL_0155;
			case 14:
			{
				XmlAttribute xmlAttribute = this.\u171C.CreateAttribute(ClipboardData.b("㙳ѵᵷ᭹\u177b㱽\ue57f\ue481\ueb83\uf485\ued87", num));
				xmlAttribute.InnerText = ClipboardData.b("\u2073ѵ൷ό", num);
				A_0.Attributes.Append(xmlAttribute);
				this.\u1719 = false;
				num2 = 8;
				continue;
			}
			case 15:
			{
				XmlNode xmlNode2;
				if (xmlNode2.Attributes.Count > 0)
				{
					num2 = 7;
					continue;
				}
				goto IL_0261;
			}
			case 17:
				this.ᜃ(A_0);
				num2 = 13;
				continue;
			}
			goto IL_0061;
			IL_0072:
			num2 = 4;
			continue;
			IL_0061:
			if (A_0.ChildNodes.Count > 0)
			{
				goto IL_0072;
			}
			goto IL_0261;
			IL_00D3:
			num2 = 0;
			continue;
			IL_0155:
			xmlNode = A_0.SelectSingleNode(ClipboardData.b("ᵳɵᵷ\u1779\u0f7b", num));
			if (true)
			{
			}
			num2 = 3;
			continue;
			IL_0261:
			num2 = 6;
		}
	}

	// Token: 0x06003818 RID: 14360 RVA: 0x00348CD0 File Offset: 0x00347CD0
	private void ᜃ(XmlNode A_0)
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
		spr\u22DE.ᜅ ᜅ = new spr\u22DE.ᜅ();
		ᜅ.ᜀ(A_0);
		ᜅ.ᜁ();
	}

	// Token: 0x06003819 RID: 14361 RVA: 0x00348D20 File Offset: 0x00347D20
	private void ᜂ(XmlNode A_0)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			XmlNodeList xmlNodeList = A_0.SelectNodes(ClipboardData.b("ᵳɵᵷ\u1779", num));
			IEnumerator enumerator = xmlNodeList.GetEnumerator();
			try
			{
				int num2 = 9;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						string innerText;
						if (!(innerText == ClipboardData.b("⑳ή᭷\u0e79ॻ౽\ue57f", num)))
						{
							num2 = 1;
							continue;
						}
						XmlNode xmlNode;
						this.ᜁ(xmlNode);
						num2 = 2;
						continue;
					}
					case 1:
						goto IL_00DA;
					case 3:
					{
						XmlNode xmlNode;
						if (xmlNode.Attributes[ClipboardData.b("s\u0f75ࡷό", num)] != null)
						{
							num2 = 19;
							continue;
						}
						break;
					}
					case 6:
						num2 = 14;
						continue;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00DA;
						default:
						{
							if (false)
							{
							}
							string innerText;
							if (!(innerText == ClipboardData.b("㙳\u1975\u1777ᅹᅻώ\uf27f\ue981힃\uf285\ue987\uf889\uf88b", num)))
							{
								num2 = 11;
								continue;
							}
							XmlNode xmlNode;
							int num3 = this.\u171B.ᜁ(xmlNode.Attributes[ClipboardData.b("㙳\u1975\u1777ᅹᅻώ\uf27f\ue981쪃\ue785\ue587\uef89", num)].InnerText);
							XmlAttribute xmlAttribute = this.\u171C.CreateAttribute(ClipboardData.b("ᙳ\u1975\u1777ᅹᅻώ\uf27f\ue981춃슅", num));
							xmlAttribute.InnerText = num3.ToString();
							xmlNode.Attributes.Append(xmlAttribute);
							num2 = 4;
							continue;
						}
						}
						break;
					case 10:
					{
						if (!enumerator.MoveNext())
						{
							num2 = 15;
							continue;
						}
						XmlNode xmlNode = (XmlNode)enumerator.Current;
						num2 = 3;
						continue;
					}
					case 11:
						num2 = 13;
						continue;
					case 13:
					{
						string innerText;
						if (!(innerText == ClipboardData.b("㙳\u1975\u1777ᅹᅻώ\uf27f\ue981솃\ue885\uec87", num)))
						{
							num2 = 6;
							continue;
						}
						XmlNode xmlNode;
						string text = this.\u171B.ᜀ(xmlNode.Attributes[ClipboardData.b("㙳\u1975\u1777ᅹᅻώ\uf27f\ue981쪃\ue785\ue587\uef89", num)].InnerText);
						XmlAttribute xmlAttribute2 = this.\u171C.CreateAttribute(ClipboardData.b("ᙳ\u1975\u1777ᅹᅻώ\uf27f\ue981춃슅", num));
						xmlAttribute2.InnerText = text.ToString();
						xmlNode.Attributes.Append(xmlAttribute2);
						num2 = 8;
						continue;
					}
					case 14:
					{
						string innerText;
						if (!(innerText == ClipboardData.b("㙳ѵᵷ᭹\u177b", num)))
						{
							num2 = 17;
							continue;
						}
						this.\u1719 = true;
						num2 = 5;
						continue;
					}
					case 15:
						num2 = 20;
						continue;
					case 16:
						num2 = 0;
						continue;
					case 17:
						num2 = 12;
						continue;
					case 18:
					{
						string innerText;
						XmlNode xmlNode;
						if ((innerText = xmlNode.Attributes[ClipboardData.b("s\u0f75ࡷό", num)].InnerText) != null)
						{
							num2 = 16;
							continue;
						}
						break;
					}
					case 19:
						num2 = 18;
						continue;
					case 20:
						goto IL_037A;
					}
					goto IL_00A6;
					IL_00DA:
					num2 = 7;
					continue;
					IL_0201:
					num2 = 10;
					continue;
					IL_00A6:
					goto IL_0201;
				}
				IL_037A:;
			}
			finally
			{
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
								num2 = 2;
								continue;
							}
							goto IL_03C4;
						case 1:
							goto IL_03C2;
						case 2:
							disposable.Dispose();
							num2 = 1;
							continue;
						}
						break;
					}
				}
				IL_03C2:
				IL_03C4:;
			}
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x0600381A RID: 14362 RVA: 0x00349118 File Offset: 0x00348118
	private void ᜀ()
	{
		int num = 13;
		switch (0)
		{
		default:
			if (true)
			{
			}
			for (;;)
			{
				IL_0058:
				XmlNode xmlNode = this.\u171C.DocumentElement.SelectSingleNode(ClipboardData.b("ᅲtṶᕸ\u0f7aᑼᅾ검\uf382\uf784\ue886麗\uee8aﾌﮎ\uf890\uf692\ue694", num));
				XmlAttribute xmlAttribute = xmlNode.Attributes[ClipboardData.b("㙲ᅴṶ൸⽺ᑼቾ\ue480", num)];
				int num2 = 2;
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
						{
							XmlNode xmlNode2 = this.\u171C.SelectSingleNode(ClipboardData.b("㱲㡴㭶", num));
							XmlAttribute xmlAttribute2 = this.\u171C.CreateAttribute(ClipboardData.b("⍲ݴᡶ൸ṺṼ\u0b7e\ue880\uec82\ueb84펆\uf088ﮊ\ue88c", num));
							xmlAttribute2.InnerText = ClipboardData.b("㉲ᥴ᭶ᙸ౺㉼ᅾ\ued80廒욄\ue886\ue488\ue68a\ue88c\ue18e\ue590\ue092", num);
							xmlNode2.Attributes.Append(xmlAttribute2);
							num2 = 3;
							continue;
						}
						case 1:
							num2 = 4;
							continue;
						case 2:
							goto IL_009A;
						case 3:
							return;
						case 4:
							if (xmlNode.Attributes[ClipboardData.b("㝲\u1a74ᑶ⩸ṺṼ\u0a7e\uf380\uea82\uf184ﺆ", num)].InnerText == 8.ToString())
							{
								num2 = 0;
								continue;
							}
							return;
						}
						goto IL_0058;
					}
					IL_009A:
					if (xmlNode.Attributes[ClipboardData.b("㝲\u1a74ᑶ⩸ṺṼ\u0a7e\uf380\uea82\uf184ﺆ", num)] == null)
					{
						return;
					}
					num2 = 1;
				}
			}
			return;
		}
	}

	// Token: 0x0600381B RID: 14363 RVA: 0x003492A4 File Offset: 0x003482A4
	private void ᜁ(XmlNode A_0)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			double num3;
			string text;
			for (;;)
			{
				NumberFormatInfo numberFormatInfo = new NumberFormatInfo();
				numberFormatInfo.CurrencyDecimalSeparator = ClipboardData.b("䅮", num);
				double num2 = 0.0;
				num3 = 0.0;
				XmlNode xmlNode = A_0.SelectSingleNode(ClipboardData.b("ٮᱰቲቴቶ", num));
				bool flag = A_0.Attributes[ClipboardData.b("♮ɰ㹲\u1074Ͷᡸᵺᑼ\u137e\ue480", num)].InnerText == ClipboardData.b("㭮Ͱٲ\u1074", num).ToLower();
				XmlAttribute xmlAttribute = this.\u171C.CreateAttribute(ClipboardData.b("ⅮၰṲ\u1074", num));
				int num4 = 7;
				for (;;)
				{
					switch (num4)
					{
					case 0:
					{
						Image image = this.ᜀ(xmlNode, flag);
						num4 = 22;
						continue;
					}
					case 1:
					{
						string innerText = A_0.Attributes[ClipboardData.b("㡮ᡰ\u1772Ŵὶ⩸\u187aᱼ\u137e\ue480", num)].InnerText;
						Image image;
						num2 = Convert.ToDouble(innerText, numberFormatInfo) / 100.0 * (double)image.Width;
						num4 = 19;
						continue;
					}
					case 2:
						if (A_0.Attributes[ClipboardData.b("㡮ᡰ\u1772Ŵὶ⩸\u187aᱼ\u137e\ue480", num)] != null)
						{
							num4 = 23;
							continue;
						}
						goto IL_020A;
					case 3:
						goto IL_037C;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02B7;
						default:
							if (false)
							{
							}
							if (!flag)
							{
								num4 = 18;
								continue;
							}
							goto IL_0496;
						}
						break;
					case 5:
					{
						Image image;
						if (image != null)
						{
							num4 = 13;
							continue;
						}
						goto IL_0496;
					}
					case 6:
						if (!flag)
						{
							num4 = 1;
							continue;
						}
						goto IL_020A;
					case 7:
					{
						xmlAttribute.InnerText = string.Format(ClipboardData.b("ᡮṰŲᅴ\u1a76ᕸ䅺剼偾婢뎂\uf884\ud886\uf288몊\uf08cꆎ\ue190ﶒ\uf294", num), this.\u171A, flag ? ClipboardData.b("ɮ", num) : ClipboardData.b("n", num));
						A_0.Attributes.Append(xmlAttribute);
						text = string.Empty;
						Image image = null;
						num4 = 14;
						continue;
					}
					case 8:
						if (A_0.Attributes[ClipboardData.b("ᡮᡰ\u1772Ŵὶ", num)] != null)
						{
							num4 = 21;
							continue;
						}
						goto IL_041B;
					case 9:
						num3 = Convert.ToDouble(A_0.Attributes[ClipboardData.b("ݮᑰ\u1a72ቴὶ൸", num)].InnerText, numberFormatInfo);
						num4 = 3;
						continue;
					case 10:
						if (A_0.Attributes[ClipboardData.b("ݮᑰ\u1a72ቴὶ൸", num)] != null)
						{
							num4 = 9;
							continue;
						}
						goto IL_037C;
					case 11:
					{
						Image image;
						if (image != null)
						{
							num4 = 12;
							continue;
						}
						goto IL_020A;
					}
					case 12:
						num4 = 2;
						continue;
					case 13:
						num4 = 20;
						continue;
					case 14:
						if (xmlNode != null)
						{
							num4 = 0;
							continue;
						}
						goto IL_03E6;
					case 15:
						num4 = 4;
						continue;
					case 16:
						goto IL_041B;
					case 17:
						goto IL_02B7;
					case 18:
					{
						string innerText2 = A_0.Attributes[ClipboardData.b("❮ᑰ\u1a72ቴὶ൸⡺ṼṾ\ued80\ue682", num)].InnerText;
						Image image;
						num3 = Convert.ToDouble(innerText2, numberFormatInfo) / 100.0 * (double)image.Height;
						num4 = 17;
						continue;
					}
					case 19:
						goto IL_020A;
					case 20:
						if (A_0.Attributes[ClipboardData.b("❮ᑰ\u1a72ቴὶ൸⡺ṼṾ\ued80\ue682", num)] != null)
						{
							num4 = 15;
							continue;
						}
						goto IL_0496;
					case 21:
						num2 = Convert.ToDouble(A_0.Attributes[ClipboardData.b("ᡮᡰ\u1772Ŵὶ", num)].InnerText, numberFormatInfo);
						num4 = 16;
						continue;
					case 22:
						goto IL_03E6;
					case 23:
						num4 = 6;
						continue;
					}
					break;
					IL_020A:
					if (true)
					{
					}
					text += string.Format(ClipboardData.b("ᡮᡰ\u1772Ŵὶ䍸孺ټ佾ﲀ뢂", num), num2);
					num4 = 10;
					continue;
					IL_037C:
					num4 = 5;
					continue;
					IL_03E6:
					num4 = 8;
					continue;
					IL_041B:
					num4 = 11;
				}
			}
			IL_02B7:
			IL_0496:
			text += string.Format(ClipboardData.b("ݮᑰ\u1a72ቴὶ൸䅺嵼Ѿ놀ﺂ", num), num3);
			XmlAttribute xmlAttribute2 = this.\u171C.CreateAttribute(ClipboardData.b("ᱮհੲᥴቶ", num));
			xmlAttribute2.InnerText = text;
			A_0.Attributes.Append(xmlAttribute2);
			this.\u171A++;
			return;
		}
		}
	}

	// Token: 0x0600381C RID: 14364 RVA: 0x003497AC File Offset: 0x003487AC
	private byte[] ᜀ(XmlNode A_0)
	{
		switch (0)
		{
		default:
		{
			byte[] array;
			for (;;)
			{
				XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(A_0.OuterXml));
				xmlTextReader.Read();
				int num = 0;
				array = new byte[0];
				byte[] array2 = new byte[1000];
				if (true)
				{
				}
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return array;
					case 1:
						if (num >= array2.Length)
						{
							goto IL_00FD;
						}
						return array;
					case 2:
						if (!xmlTextReader.EOF)
						{
							goto IL_00BA;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00FD;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					case 3:
						goto IL_00BA;
					case 4:
						array2 = new byte[array.Length * 2];
						num2 = 2;
						continue;
					}
					break;
					IL_00BA:
					num = xmlTextReader.ReadBase64(array2, 0, array2.Length);
					byte[] array3 = new byte[array.Length + num];
					array.CopyTo(array3, 0);
					Array.Copy(array2, 0, array3, array.Length, num);
					array = array3;
					num2 = 1;
					continue;
					IL_00FD:
					num2 = 4;
				}
			}
			return array;
		}
		}
	}

	// Token: 0x0600381D RID: 14365 RVA: 0x003498C8 File Offset: 0x003488C8
	private Image ᜀ(XmlNode A_0, bool A_1)
	{
		Image image;
		for (;;)
		{
			byte[] array = this.ᜀ(A_0);
			image = null;
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return image;
				case 1:
					return image;
				case 2:
				{
					MemoryStream memoryStream;
					image = new Metafile(memoryStream);
					num = 0;
					continue;
				}
				case 3:
				{
					if (true)
					{
					}
					MemoryStream memoryStream = new MemoryStream(array);
					num = 5;
					continue;
				}
				case 4:
					if (array.Length > 0)
					{
						num = 3;
						continue;
					}
					return image;
				case 5:
					if (!A_1)
					{
						MemoryStream memoryStream;
						image = new Bitmap(memoryStream);
						num = 1;
						continue;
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
						num = 2;
						continue;
					}
					break;
				}
				break;
			}
		}
		return image;
	}

	// Token: 0x04002A29 RID: 10793
	private const string ᜀ = "Spire.Doc.Resources.word2ml.xslt";

	// Token: 0x04002A2A RID: 10794
	private const string ᜁ = "sections";

	// Token: 0x04002A2B RID: 10795
	private const string ᜂ = "{0}/{1}";

	// Token: 0x04002A2C RID: 10796
	private const string ᜃ = "section";

	// Token: 0x04002A2D RID: 10797
	private const string ᜄ = "body";

	// Token: 0x04002A2E RID: 10798
	private const string ᜅ = "paragraphs";

	// Token: 0x04002A2F RID: 10799
	private const string ᜆ = "paragraph";

	// Token: 0x04002A30 RID: 10800
	private const string ᜇ = "builtin-properties";

	// Token: 0x04002A31 RID: 10801
	private const string ᜈ = "page-setup";

	// Token: 0x04002A32 RID: 10802
	private const string ᜉ = "columns";

	// Token: 0x04002A33 RID: 10803
	private const string ᜊ = "headers-footers";

	// Token: 0x04002A34 RID: 10804
	private const string ᜋ = "items";

	// Token: 0x04002A35 RID: 10805
	private const string ᜌ = "item";

	// Token: 0x04002A36 RID: 10806
	private const string ᜍ = "wordml://{0}_{1}.png";

	// Token: 0x04002A37 RID: 10807
	private const string ᜎ = "BreakCode";

	// Token: 0x04002A38 RID: 10808
	private const string ᜏ = "NoBreak";

	// Token: 0x04002A39 RID: 10809
	private const string ᜐ = "NewPage";

	// Token: 0x04002A3A RID: 10810
	private const string ᜑ = "True";

	// Token: 0x04002A3B RID: 10811
	private const string \u1712 = "type";

	// Token: 0x04002A3C RID: 10812
	private const string \u1713 = "Table";

	// Token: 0x04002A3D RID: 10813
	private const string \u1714 = "Picture";

	// Token: 0x04002A3E RID: 10814
	private const string \u1715 = "BookmarkStart";

	// Token: 0x04002A3F RID: 10815
	private const string \u1716 = "BookmarkEnd";

	// Token: 0x04002A40 RID: 10816
	private bool \u1717;

	// Token: 0x04002A41 RID: 10817
	private int[] \u1718;

	// Token: 0x04002A42 RID: 10818
	private bool \u1719;

	// Token: 0x04002A43 RID: 10819
	private int \u171A;

	// Token: 0x04002A44 RID: 10820
	private spr\u22DE.ᜄ \u171B = new spr\u22DE.ᜄ();

	// Token: 0x04002A45 RID: 10821
	private XmlDocument \u171C = new XmlDocument();

	// Token: 0x04002A46 RID: 10822
	private Document \u171D;

	// Token: 0x020003E9 RID: 1001
	internal class ᜃ
	{
		// Token: 0x0600381E RID: 14366 RVA: 0x00349988 File Offset: 0x00348988
		public string ᜀ()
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

		// Token: 0x0600381F RID: 14367 RVA: 0x003499CC File Offset: 0x003489CC
		public void ᜁ(string A_0)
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

		// Token: 0x06003820 RID: 14368 RVA: 0x00349A10 File Offset: 0x00348A10
		public string ᜁ()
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
			return this.ᜁ;
		}

		// Token: 0x06003821 RID: 14369 RVA: 0x00349A54 File Offset: 0x00348A54
		public void ᜀ(string A_0)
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
			this.ᜁ = A_0;
		}

		// Token: 0x04002A47 RID: 10823
		private string ᜀ;

		// Token: 0x04002A48 RID: 10824
		private string ᜁ;
	}

	// Token: 0x020003EA RID: 1002
	[DefaultMember("Item")]
	internal class ᜄ : List<spr\u22DE.ᜃ>
	{
		// Token: 0x06003823 RID: 14371 RVA: 0x00349AAC File Offset: 0x00348AAC
		public string ᜀ(string A_0)
		{
			string text;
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
				text = string.Empty;
				using (List<spr\u22DE.ᜃ>.Enumerator enumerator = base.GetEnumerator())
				{
					int num = 4;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00C7;
						case 1:
						{
							if (!enumerator.MoveNext())
							{
								num = 3;
								continue;
							}
							spr\u22DE.ᜃ ᜃ = enumerator.Current;
							num = 5;
							continue;
						}
						case 2:
							goto IL_00BF;
						case 3:
							goto IL_00BF;
						case 5:
						{
							spr\u22DE.ᜃ ᜃ;
							if (ᜃ.ᜀ() == A_0)
							{
								num = 6;
								continue;
							}
							break;
						}
						case 6:
						{
							spr\u22DE.ᜃ ᜃ;
							text = ᜃ.ᜁ();
							num = 2;
							continue;
						}
						}
						IL_0093:
						num = 1;
						continue;
						goto IL_0093;
						IL_00BF:
						num = 0;
					}
					IL_00C7:;
				}
				break;
			}
			}
			return text;
		}

		// Token: 0x06003824 RID: 14372 RVA: 0x00349BA4 File Offset: 0x00348BA4
		public int ᜀ(spr\u22DE.ᜃ A_0)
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
			A_0.ᜀ(this.ᜀ.ToString());
			this.ᜀ++;
			base.Add(A_0);
			return this.ᜀ - 1;
		}

		// Token: 0x06003825 RID: 14373 RVA: 0x00349C10 File Offset: 0x00348C10
		public int ᜁ(string A_0)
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
			spr\u22DE.ᜃ ᜃ = new spr\u22DE.ᜃ();
			ᜃ.ᜁ(A_0);
			ᜃ.ᜀ(this.ᜀ.ToString());
			this.ᜀ++;
			base.Add(ᜃ);
			return this.ᜀ - 1;
		}

		// Token: 0x04002A49 RID: 10825
		private int ᜀ;
	}

	// Token: 0x020003EB RID: 1003
	internal class ᜂ
	{
		// Token: 0x06003827 RID: 14375 RVA: 0x00349C9C File Offset: 0x00348C9C
		public double ᜀ()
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

		// Token: 0x06003828 RID: 14376 RVA: 0x00349CE0 File Offset: 0x00348CE0
		public void ᜀ(double A_0)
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

		// Token: 0x06003829 RID: 14377 RVA: 0x00349D24 File Offset: 0x00348D24
		public ᜂ()
		{
		}

		// Token: 0x0600382A RID: 14378 RVA: 0x00349D38 File Offset: 0x00348D38
		public ᜂ(double A_0)
		{
			this.ᜀ = A_0;
		}

		// Token: 0x04002A4A RID: 10826
		private double ᜀ;
	}

	// Token: 0x020003EC RID: 1004
	internal class ᜁ : List<spr\u22DE.ᜂ>
	{
		// Token: 0x0600382B RID: 14379 RVA: 0x00349D54 File Offset: 0x00348D54
		public int ᜀ(spr\u22DE.ᜂ A_0)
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
			base.Add(A_0);
			return base.Count - 1;
		}

		// Token: 0x0600382C RID: 14380 RVA: 0x00349DA0 File Offset: 0x00348DA0
		public int ᜁ(double A_0)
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
			return this.ᜀ(new spr\u22DE.ᜂ(A_0));
		}

		// Token: 0x0600382D RID: 14381 RVA: 0x00349DE8 File Offset: 0x00348DE8
		public double ᜀ(double A_0)
		{
			switch (0)
			{
			default:
			{
				double num = 0.0;
				List<spr\u22DE.ᜂ>.Enumerator enumerator = base.GetEnumerator();
				double num3;
				try
				{
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 1:
							goto IL_00E8;
						case 2:
							goto IL_00DA;
						case 3:
							if (num > A_0)
							{
								num2 = 4;
								continue;
							}
							break;
						case 4:
							num3 = num - A_0;
							num2 = 2;
							continue;
						case 5:
							num2 = 1;
							continue;
						case 6:
							if (enumerator.MoveNext())
							{
								spr\u22DE.ᜂ ᜂ = enumerator.Current;
								num += ᜂ.ᜀ();
								num2 = 3;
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
								num2 = 5;
								continue;
							}
							break;
						}
						IL_0065:
						num2 = 6;
						continue;
						IL_0063:
						goto IL_0065;
						goto IL_0063;
					}
					IL_00DA:
					return num3;
					IL_00E8:
					goto IL_002B;
				}
				finally
				{
					if (true)
					{
					}
					((IDisposable)enumerator).Dispose();
				}
				return num3;
				IL_002B:
				return 0.0;
			}
			}
		}

		// Token: 0x0600382E RID: 14382 RVA: 0x00349F0C File Offset: 0x00348F0C
		public int ᜀ(double A_0, double A_1)
		{
			switch (0)
			{
			default:
			{
				int num = 1;
				double num2 = 0.0;
				List<spr\u22DE.ᜂ>.Enumerator enumerator = base.GetEnumerator();
				int num4;
				try
				{
					int num3 = 5;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							num++;
							num3 = 2;
							continue;
						case 1:
							goto IL_0111;
						case 3:
							num4 = num;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00D9;
							default:
								if (false)
								{
								}
								num3 = 1;
								continue;
							}
							break;
						case 4:
							if (A_1 == num2)
							{
								num3 = 3;
								continue;
							}
							num3 = 8;
							continue;
						case 6:
						{
							if (!enumerator.MoveNext())
							{
								num3 = 9;
								continue;
							}
							spr\u22DE.ᜂ ᜂ = enumerator.Current;
							num2 += ᜂ.ᜀ();
							num3 = 4;
							continue;
						}
						case 7:
							goto IL_011F;
						case 8:
							if (num2 > A_0)
							{
								goto IL_00D9;
							}
							break;
						case 9:
							num3 = 7;
							continue;
						}
						IL_006E:
						num3 = 6;
						continue;
						goto IL_006E;
						IL_00D9:
						num3 = 0;
					}
					IL_0111:
					return num4;
					IL_011F:
					goto IL_002E;
				}
				finally
				{
					if (true)
					{
					}
					((IDisposable)enumerator).Dispose();
				}
				return num4;
				IL_002E:
				return num - 1;
			}
			}
		}
	}

	// Token: 0x020003ED RID: 1005
	internal class ᜀ : List<spr\u22DE.ᜁ>
	{
		// Token: 0x06003830 RID: 14384 RVA: 0x0034A078 File Offset: 0x00349078
		public int ᜀ(spr\u22DE.ᜁ A_0)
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
			int count = A_0.Count;
			base.Add(A_0);
			return count;
		}
	}

	// Token: 0x020003EE RID: 1006
	internal class ᜅ
	{
		// Token: 0x06003832 RID: 14386 RVA: 0x0034A0D8 File Offset: 0x003490D8
		public ᜅ()
		{
			int num = 17;
			this.ᜀ = new spr\u22DE.ᜁ();
			this.ᜁ = new spr\u22DE.ᜀ();
			this.ᜃ = new NumberFormatInfo();
			base..ctor();
			this.ᜃ.CurrencyDecimalSeparator = ClipboardData.b("奶", num);
		}

		// Token: 0x06003833 RID: 14387 RVA: 0x0034A130 File Offset: 0x00349130
		public void ᜀ(XmlNode A_0)
		{
			int num = 10;
			switch (0)
			{
			default:
				for (;;)
				{
					if (true)
					{
					}
					this.ᜂ = A_0;
					XmlNodeList xmlNodeList = this.ᜂ.SelectNodes(string.Format(ClipboardData.b("୯䉱ॳ奵ͷ䭹Ż", num), ClipboardData.b("ɯᵱͳյ", num), ClipboardData.b("ɯᵱͳ", num)));
					int num2 = 0;
					for (;;)
					{
						IEnumerator enumerator2;
						switch (num2)
						{
						case 0:
							if (xmlNodeList.Count > 0)
							{
								num2 = 1;
								continue;
							}
							return;
						case 1:
							goto IL_034C;
						case 2:
							try
							{
								num2 = 1;
								for (;;)
								{
									XmlNodeList xmlNodeList2;
									IEnumerator enumerator;
									spr\u22DE.ᜁ ᜁ;
									switch (num2)
									{
									case 2:
										goto IL_0301;
									case 3:
										goto IL_02BA;
									case 4:
										if (xmlNodeList2.Count > 0)
										{
											num2 = 3;
											continue;
										}
										break;
									case 5:
										try
										{
											num2 = 3;
											for (;;)
											{
												switch (num2)
												{
												case 0:
													num2 = 4;
													continue;
												case 1:
												{
													if (!enumerator.MoveNext())
													{
														num2 = 0;
														continue;
													}
													XmlNode xmlNode = (XmlNode)enumerator.Current;
													num2 = 5;
													continue;
												}
												case 4:
													goto IL_026C;
												case 5:
												{
													XmlNode xmlNode;
													if (xmlNode.Attributes[ClipboardData.b("❯\u1b71\u1073ɵၷ", num)] != null)
													{
														num2 = 6;
														continue;
													}
													break;
												}
												case 6:
												{
													XmlNode xmlNode;
													ᜁ.ᜁ(Convert.ToDouble(xmlNode.Attributes[ClipboardData.b("❯\u1b71\u1073ɵၷ", num)].InnerText, this.ᜃ));
													num2 = 2;
													continue;
												}
												}
												IL_01BA:
												num2 = 1;
												continue;
												goto IL_01BA;
											}
											IL_026C:
											goto IL_00DD;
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
														goto IL_02B7;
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
														goto IL_02B9;
													}
													break;
												}
											}
											IL_02B7:
											IL_02B9:;
										}
										goto IL_02BA;
										IL_00DD:
										this.ᜁ.ᜀ(ᜁ);
										goto IL_00EA;
									case 6:
										num2 = 2;
										continue;
									case 7:
									{
										if (!enumerator2.MoveNext())
										{
											num2 = 6;
											continue;
										}
										XmlNode xmlNode2 = (XmlNode)enumerator2.Current;
										xmlNodeList2 = xmlNode2.SelectNodes(string.Format(ClipboardData.b("୯䉱ॳ奵ͷ䭹Ż", num), ClipboardData.b("፯\u1771ᡳ\u1a75୷", num), ClipboardData.b("፯\u1771ᡳ\u1a75", num)));
										num2 = 4;
										continue;
									}
									}
									goto IL_00D8;
									IL_00EA:
									num2 = 0;
									continue;
									IL_0161:
									num2 = 7;
									continue;
									IL_00D8:
									goto IL_0161;
									IL_02BA:
									ᜁ = new spr\u22DE.ᜁ();
									enumerator = xmlNodeList2.GetEnumerator();
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_00EA;
									default:
										if (false)
										{
										}
										num2 = 5;
										break;
									}
								}
								IL_0301:
								return;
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
												num2 = 2;
												continue;
											}
											goto IL_034B;
										case 1:
											goto IL_0349;
										case 2:
											disposable2.Dispose();
											num2 = 1;
											continue;
										}
										break;
									}
								}
								IL_0349:
								IL_034B:;
							}
							goto IL_034C;
						}
						break;
						IL_034C:
						enumerator2 = xmlNodeList.GetEnumerator();
						num2 = 2;
					}
				}
				return;
			}
		}

		// Token: 0x06003834 RID: 14388 RVA: 0x0034A4D8 File Offset: 0x003494D8
		public void ᜁ()
		{
			int num = 13;
			switch (0)
			{
			default:
				for (;;)
				{
					this.ᜀ();
					XmlElement xmlElement = this.ᜂ.OwnerDocument.CreateElement(ClipboardData.b("ݲ\u1774᭶㹸ॺᑼ᭾", num));
					List<spr\u22DE.ᜂ>.Enumerator enumerator = this.ᜀ.GetEnumerator();
					int num2 = 0;
					for (;;)
					{
						IEnumerator enumerator3;
						XmlNodeList xmlNodeList2;
						switch (num2)
						{
						case 0:
							if (true)
							{
							}
							try
							{
								num2 = 3;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_03DA;
										default:
											if (false)
											{
											}
											break;
										}
										break;
									case 1:
										num2 = 4;
										continue;
									case 2:
										if (!enumerator.MoveNext())
										{
											num2 = 1;
											continue;
										}
										goto IL_03DA;
									case 4:
										goto IL_0492;
									}
									goto IL_03D5;
									IL_03DA:
									spr\u22DE.ᜂ ᜂ = enumerator.Current;
									XmlElement xmlElement2 = this.ᜂ.OwnerDocument.CreateElement(ClipboardData.b("ᑲݴṶᵸ㡺ቼ\u137e", num));
									xmlElement2.SetAttribute(ClipboardData.b("Ѳ", num), (ᜂ.ᜀ() * 20.0).ToString());
									xmlElement.AppendChild(xmlElement2);
									num2 = 0;
									continue;
									IL_0460:
									num2 = 2;
									continue;
									IL_03D5:
									goto IL_0460;
								}
								IL_0492:
								goto IL_033E;
							}
							finally
							{
								((IDisposable)enumerator).Dispose();
							}
							goto IL_04A5;
						case 1:
							try
							{
								num2 = 2;
								for (;;)
								{
									XmlNodeList xmlNodeList;
									double num5;
									switch (num2)
									{
									case 0:
										goto IL_02F0;
									case 1:
									{
										IEnumerator enumerator2 = xmlNodeList.GetEnumerator();
										num2 = 3;
										continue;
									}
									case 3:
										try
										{
											num2 = 1;
											for (;;)
											{
												switch (num2)
												{
												case 0:
													goto IL_01F9;
												case 2:
													num2 = 0;
													continue;
												case 3:
												{
													IEnumerator enumerator2;
													if (!enumerator2.MoveNext())
													{
														num2 = 2;
														continue;
													}
													XmlNode xmlNode = (XmlNode)enumerator2.Current;
													double num3 = Convert.ToDouble(xmlNode.Attributes[ClipboardData.b("⑲ᱴ፶൸፺", num)].InnerText, this.ᜃ);
													double num4 = num5;
													num5 += num3;
													int num6 = this.ᜀ.ᜀ(num4, num5);
													num2 = 5;
													continue;
												}
												case 5:
												{
													int num6;
													if (num6 > 1)
													{
														num2 = 6;
														continue;
													}
													break;
												}
												case 6:
												{
													XmlNode xmlNode;
													XmlAttribute xmlAttribute = xmlNode.OwnerDocument.CreateAttribute(ClipboardData.b("\u1072\u1a74᭶ᕸ\u187aቼ\u0a7e\uef80\uf782", num));
													int num6;
													xmlAttribute.InnerText = num6.ToString();
													xmlNode.Attributes.Append(xmlAttribute);
													num2 = 4;
													continue;
												}
												}
												IL_01C7:
												num2 = 3;
												continue;
												goto IL_01C7;
											}
											IL_01F9:
											break;
										}
										finally
										{
											for (;;)
											{
												IEnumerator enumerator2;
												IDisposable disposable = enumerator2 as IDisposable;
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
														goto IL_0246;
													case 1:
														goto IL_0244;
													case 2:
														disposable.Dispose();
														num2 = 1;
														continue;
													}
													break;
												}
											}
											IL_0244:
											IL_0246:;
										}
										goto IL_0247;
									case 4:
										if (!enumerator3.MoveNext())
										{
											num2 = 5;
											continue;
										}
										goto IL_0247;
									case 5:
										num2 = 0;
										continue;
									case 6:
										if (xmlNodeList.Count > 0)
										{
											num2 = 1;
											continue;
										}
										break;
									}
									IL_00B5:
									num2 = 4;
									continue;
									goto IL_00B5;
									IL_0247:
									XmlNode xmlNode2 = (XmlNode)enumerator3.Current;
									xmlNodeList = xmlNode2.SelectNodes(string.Format(ClipboardData.b("ࡲ䕴੶噸z䱼ɾ", num), ClipboardData.b("\u1072\u1074᭶ᕸࡺ", num), ClipboardData.b("\u1072\u1074᭶ᕸ", num)));
									num5 = 0.0;
									num2 = 6;
								}
								IL_02F0:
								return;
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
											goto IL_033B;
										case 1:
											disposable2.Dispose();
											num2 = 0;
											continue;
										case 2:
											if (disposable2 != null)
											{
												num2 = 1;
												continue;
											}
											goto IL_033D;
										}
										break;
									}
								}
								IL_033B:
								IL_033D:;
							}
							goto IL_033E;
						case 2:
							goto IL_04A5;
						case 3:
							if (xmlNodeList2.Count > 0)
							{
								num2 = 2;
								continue;
							}
							return;
						}
						break;
						IL_033E:
						this.ᜂ.AppendChild(xmlElement);
						xmlNodeList2 = this.ᜂ.SelectNodes(string.Format(ClipboardData.b("ࡲ䕴੶噸z䱼ɾ", num), ClipboardData.b("Ų\u1a74v\u0a78", num), ClipboardData.b("Ų\u1a74v", num)));
						num2 = 3;
						continue;
						IL_04A5:
						enumerator3 = xmlNodeList2.GetEnumerator();
						num2 = 1;
					}
				}
				return;
			}
		}

		// Token: 0x06003835 RID: 14389 RVA: 0x0034A9F0 File Offset: 0x003499F0
		private void ᜀ()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					double num = 0.0;
					double num2 = 0.0;
					int num3 = 0;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							if (this.ᜁ.Count > 0)
							{
								num3 = 3;
								continue;
							}
							return;
						case 1:
							return;
						case 2:
							goto IL_00C7;
						case 3:
						{
							bool flag = true;
							num3 = 2;
							continue;
						}
						case 4:
							return;
						case 5:
							if (num == 0.0)
							{
								num3 = 4;
								continue;
							}
							if (true)
							{
							}
							num2 += num;
							this.ᜀ.ᜁ(num);
							num3 = 7;
							continue;
						case 6:
						{
							bool flag;
							if (!flag)
							{
								num3 = 1;
								continue;
							}
							num = double.MaxValue;
							List<spr\u22DE.ᜁ>.Enumerator enumerator = this.ᜁ.GetEnumerator();
							num3 = 8;
							continue;
						}
						case 7:
							goto IL_00C7;
						case 8:
							try
							{
								num3 = 8;
								for (;;)
								{
									double num5;
									switch (num3)
									{
									case 0:
										num3 = 3;
										continue;
									case 1:
									{
										double num4;
										if (num <= num4)
										{
											num3 = 7;
											continue;
										}
										num3 = 6;
										continue;
									}
									case 2:
									{
										List<spr\u22DE.ᜁ>.Enumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num3 = 0;
											continue;
										}
										spr\u22DE.ᜁ ᜁ = enumerator.Current;
										double num4 = ᜁ.ᜀ(num2);
										num3 = 1;
										continue;
									}
									case 3:
										goto IL_01F0;
									case 4:
										num5 = num;
										goto IL_019B;
									case 6:
									{
										double num4;
										num5 = num4;
										goto IL_019B;
									}
									case 7:
										num3 = 4;
										continue;
									case 8:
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
										break;
									}
									IL_017E:
									num3 = 2;
									continue;
									IL_019B:
									num = num5;
									num3 = 5;
									continue;
									goto IL_017E;
								}
								IL_01F0:
								goto IL_0075;
							}
							finally
							{
								List<spr\u22DE.ᜁ>.Enumerator enumerator;
								((IDisposable)enumerator).Dispose();
							}
							return;
							IL_0075:
							num3 = 5;
							continue;
						}
						break;
						IL_00C7:
						num3 = 6;
					}
				}
				return;
			}
		}

		// Token: 0x06003836 RID: 14390 RVA: 0x0034AC10 File Offset: 0x00349C10
		private void ᜀ(spr\u22DE.ᜁ A_0)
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
			this.ᜁ.ᜀ(A_0);
		}

		// Token: 0x04002A4B RID: 10827
		private spr\u22DE.ᜁ ᜀ;

		// Token: 0x04002A4C RID: 10828
		private spr\u22DE.ᜀ ᜁ;

		// Token: 0x04002A4D RID: 10829
		private XmlNode ᜂ;

		// Token: 0x04002A4E RID: 10830
		private NumberFormatInfo ᜃ;
	}
}
