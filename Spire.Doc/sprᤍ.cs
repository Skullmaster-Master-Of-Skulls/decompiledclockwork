using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Xml;
using System.Xml.Xsl;
using Spire.CompoundFile.Doc;
using Spire.Doc;
using Spire.Doc.Interface;

// Token: 0x0200042D RID: 1069
internal class sprᤍ
{
	// Token: 0x06003B6E RID: 15214 RVA: 0x003719B8 File Offset: 0x003709B8
	public IDocument ᜀ(string A_0)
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
		this.ᜃ.Load(A_0);
		XslTransform xslTransform = new XslTransform();
		xslTransform.Load(sprᤍ.ᜀ(), null, null);
		MemoryStream memoryStream = new MemoryStream();
		this.ᜂ();
		xslTransform.Transform(this.ᜃ, null, memoryStream, null);
		memoryStream.Position = 0L;
		IDocument document = new Document();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(memoryStream);
		memoryStream = new MemoryStream((int)memoryStream.Length);
		xmlDocument.Save(memoryStream);
		memoryStream.Position = 0L;
		document.LoadFromStream(memoryStream, FileFormat.Xml);
		return document;
	}

	// Token: 0x06003B6F RID: 15215 RVA: 0x00371A70 File Offset: 0x00370A70
	public void ᜀ(Stream A_0, Document A_1)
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
		this.ᜃ.Load(A_0);
		XslTransform xslTransform = new XslTransform();
		xslTransform.Load(sprᤍ.ᜀ(), null, null);
		MemoryStream memoryStream = new MemoryStream();
		this.ᜂ();
		xslTransform.Transform(this.ᜃ, null, memoryStream, null);
		memoryStream.Position = 0L;
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(memoryStream);
		memoryStream = new MemoryStream((int)memoryStream.Length);
		xmlDocument.Save(memoryStream);
		memoryStream.Position = 0L;
		A_1.LoadFromStream(memoryStream, FileFormat.Xml);
	}

	// Token: 0x06003B70 RID: 15216 RVA: 0x00371B20 File Offset: 0x00370B20
	private void ᜂ()
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			this.ᜁ();
			XmlNode xmlNode = this.ᜃ.DocumentElement.SelectSingleNode(ClipboardData.b("ᱪ坬൮Ṱ\u1772\u0c74", num), this.ᜅ);
			XmlNodeList xmlNodeList = xmlNode.SelectNodes(ClipboardData.b("ᱪᕬ啮ɰᙲᙴͶ", num), this.ᜅ);
			IEnumerator enumerator = xmlNodeList.GetEnumerator();
			try
			{
				int num2 = 2;
				for (;;)
				{
					XmlNodeList xmlNodeList2;
					IEnumerator enumerator2;
					switch (num2)
					{
					case 0:
						num2 = 8;
						continue;
					case 1:
						goto IL_021A;
					case 3:
					{
						XmlNode xmlNode2;
						xmlNodeList2 = xmlNode2.SelectNodes(ClipboardData.b("ᱪ坬Ὦ", num), this.ᜅ);
						num2 = 1;
						continue;
					}
					case 4:
						try
						{
							num2 = 3;
							for (;;)
							{
								switch (num2)
								{
								case 1:
								{
									if (!enumerator2.MoveNext())
									{
										num2 = 2;
										continue;
									}
									XmlNode xmlNode3 = (XmlNode)enumerator2.Current;
									this.ᜃ(xmlNode3);
									num2 = 0;
									continue;
								}
								case 2:
									num2 = 4;
									continue;
								case 4:
									goto IL_01A9;
								}
								IL_0162:
								num2 = 1;
								continue;
								goto IL_0162;
							}
							IL_01A9:;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator2 as IDisposable;
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_01F1;
									case 1:
										if (disposable != null)
										{
											num2 = 2;
											continue;
										}
										goto IL_01F3;
									case 2:
										disposable.Dispose();
										num2 = 0;
										continue;
									}
									break;
								}
							}
							IL_01F1:
							IL_01F3:;
						}
						break;
					case 5:
					{
						XmlNode xmlNode2;
						if (xmlNode2 != null)
						{
							num2 = 3;
							continue;
						}
						goto IL_021A;
					}
					case 6:
					{
						XmlNode xmlNode4;
						XmlNode xmlNode2 = xmlNode4.SelectSingleNode(ClipboardData.b("ᱪ坬൮Ṱ\u1772\u0c74", num), this.ᜅ);
						num2 = 5;
						continue;
					}
					case 7:
						if (xmlNodeList2.Count == 0)
						{
							num2 = 6;
							continue;
						}
						goto IL_021A;
					case 8:
						goto IL_0269;
					case 9:
					{
						if (!enumerator.MoveNext())
						{
							num2 = 0;
							continue;
						}
						XmlNode xmlNode4 = (XmlNode)enumerator.Current;
						xmlNodeList2 = xmlNode4.SelectNodes(ClipboardData.b("ᱪ坬Ὦ", num), this.ᜅ);
						num2 = 7;
						continue;
					}
					}
					IL_01F4:
					num2 = 9;
					continue;
					goto IL_01F4;
					IL_021A:
					enumerator2 = xmlNodeList2.GetEnumerator();
					num2 = 4;
				}
				IL_0269:;
			}
			finally
			{
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_02C4:
					num2 = 0;
					break;
				default:
					if (false)
					{
					}
					goto IL_029C;
				}
				IDisposable disposable2;
				for (;;)
				{
					IL_0289:
					switch (num2)
					{
					case 0:
						goto IL_02CD;
					case 1:
						if (disposable2 != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_02CF;
					case 2:
						goto IL_02BB;
					}
					goto IL_029C;
				}
				IL_02BB:
				disposable2.Dispose();
				goto IL_02C4;
				IL_02CD:
				IL_02CF:
				goto EndFinally_12;
				IL_029C:
				disposable2 = enumerator as IDisposable;
				num2 = 1;
				goto IL_0289;
				EndFinally_12:;
			}
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x06003B71 RID: 15217 RVA: 0x00371E3C File Offset: 0x00370E3C
	private void ᜃ(XmlNode A_0)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			XmlNodeList xmlNodeList = A_0.SelectNodes(ClipboardData.b("ᑴ\u1a76ᕸ䅺ᱼᅾ\uef80\uec82\uf184\ue686ﶈ\ue28a\ue28c\ue18e", num), this.ᜅ);
			XmlNodeList xmlNodeList2 = A_0.SelectNodes(ClipboardData.b("ɴ䵶ॸቺṼ\u0b7e", num), this.ᜅ);
			IEnumerator enumerator = xmlNodeList.GetEnumerator();
			try
			{
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 3;
						continue;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num2 = 0;
							continue;
						}
						XmlNode xmlNode = (XmlNode)enumerator.Current;
						this.ᜂ(xmlNode);
						num2 = 4;
						continue;
					}
					case 3:
						goto IL_0199;
					}
					IL_0154:
					num2 = 2;
					continue;
					goto IL_0154;
				}
				IL_0199:
				goto IL_011F;
			}
			finally
			{
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_01FC:
					num2 = 2;
					break;
				default:
					if (false)
					{
					}
					goto IL_01CC;
				}
				IDisposable disposable;
				for (;;)
				{
					IL_01B9:
					switch (num2)
					{
					case 0:
						goto IL_01EB;
					case 1:
						if (disposable != null)
						{
							num2 = 0;
							continue;
						}
						goto IL_0207;
					case 2:
						goto IL_0205;
					}
					goto IL_01CC;
				}
				IL_01EB:
				if (true)
				{
				}
				disposable.Dispose();
				goto IL_01FC;
				IL_0205:
				IL_0207:
				goto EndFinally_10;
				IL_01CC:
				disposable = enumerator as IDisposable;
				num2 = 1;
				goto IL_01B9;
				EndFinally_10:;
			}
			return;
			for (;;)
			{
				IL_011F:
				IEnumerator enumerator2 = xmlNodeList2.GetEnumerator();
				try
				{
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 2:
							goto IL_00D1;
						case 3:
							num2 = 2;
							continue;
						case 4:
						{
							if (!enumerator2.MoveNext())
							{
								num2 = 3;
								continue;
							}
							XmlNode xmlNode2 = (XmlNode)enumerator2.Current;
							this.ᜁ(xmlNode2);
							num2 = 1;
							continue;
						}
						}
						IL_008C:
						num2 = 4;
						continue;
						goto IL_008C;
					}
					IL_00D1:
					break;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable2 = enumerator2 as IDisposable;
						int num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_011C;
							case 1:
								if (disposable2 != null)
								{
									num2 = 2;
									continue;
								}
								goto IL_011E;
							case 2:
								disposable2.Dispose();
								num2 = 0;
								continue;
							}
							break;
						}
					}
					IL_011C:
					IL_011E:;
				}
			}
			return;
		}
		}
	}

	// Token: 0x06003B72 RID: 15218 RVA: 0x00372070 File Offset: 0x00371070
	private void ᜂ(XmlNode A_0)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			string text;
			for (;;)
			{
				string innerText = A_0.Attributes[ClipboardData.b("ѯୱѳ፵", num), this.ᜃ.DocumentElement.GetNamespaceOfPrefix(ClipboardData.b("ݯ", num))].InnerText;
				text = string.Empty;
				int num2 = 6;
				for (;;)
				{
					string innerText2;
					switch (num2)
					{
					case 0:
					{
						string text2;
						if ((text2 = innerText) != null)
						{
							goto IL_016A;
						}
						return;
					}
					case 1:
						goto IL_0118;
					case 2:
					{
						if (true)
						{
						}
						string text2;
						if (!(text2 == ClipboardData.b("❯ᵱٳት噷㡹፻ᅽ\ueb7f\uef81\ue583\uf485\ue387ꒉ즋\ue08d\uf48f", num)))
						{
							num2 = 7;
							continue;
						}
						XmlAttribute xmlAttribute = this.ᜃ.CreateAttribute(ClipboardData.b("ݯ䡱\u1a73\u1775ᕷό", num), this.ᜃ.DocumentElement.GetNamespaceOfPrefix(ClipboardData.b("ݯ", num)));
						xmlAttribute.InnerText = this.ᜄ.ᜀ(innerText2);
						A_0.Attributes.Append(xmlAttribute);
						num2 = 8;
						continue;
					}
					case 3:
					{
						string text2;
						if (!(text2 == ClipboardData.b("❯ᵱٳት噷㡹፻ᅽ\ueb7f\uef81\ue583\uf485\ue387ꒉ\udf8b揄\uf18f\ue091\ue093", num)))
						{
							num2 = 9;
							continue;
						}
						goto IL_024D;
					}
					case 4:
						num2 = 3;
						continue;
					case 5:
						text = A_0.Attributes[ClipboardData.b("ṯ፱ᥳ፵", num), this.ᜃ.DocumentElement.GetNamespaceOfPrefix(ClipboardData.b("ݯ", num))].InnerText;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_016A;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					case 6:
						if (A_0.Attributes[ClipboardData.b("ṯ፱ᥳ፵", num), this.ᜃ.DocumentElement.GetNamespaceOfPrefix(ClipboardData.b("ݯ", num))] != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_0118;
					case 7:
						return;
					case 8:
						goto IL_01DE;
					case 9:
						num2 = 2;
						continue;
					}
					break;
					IL_0118:
					innerText2 = A_0.Attributes[ClipboardData.b("\u196fᙱ", num), this.ᜃ.DocumentElement.GetNamespaceOfPrefix(ClipboardData.b("ᅯάᡳ", num))].InnerText;
					num2 = 0;
					continue;
					IL_016A:
					num2 = 4;
				}
			}
			return;
			IL_01DE:
			return;
			IL_024D:
			this.ᜄ.ᜁ(text);
			return;
		}
		}
	}

	// Token: 0x06003B73 RID: 15219 RVA: 0x00372318 File Offset: 0x00371318
	private void ᜁ(XmlNode A_0)
	{
		int num = 6;
		for (;;)
		{
			IL_0009:
			switch (0)
			{
			default:
				for (;;)
				{
					XmlNode xmlNode = A_0.SelectSingleNode(ClipboardData.b("\u1b6b呭ቯ\u1b71\u1a73㉵\u1977\u0e79ᵻ", num), this.ᜅ);
					XmlNode xmlNode2 = A_0.SelectSingleNode(ClipboardData.b("\u1a6b呭\u036f\u1a71ᕳٵᵷ", num), this.ᜅ);
					Image image = null;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							XmlAttribute xmlAttribute = this.ᜃ.CreateAttribute(ClipboardData.b("ի\u036dᝯ╱ᵳት౷ቹ", num));
							double num3;
							xmlAttribute.InnerText = num3.ToString();
							xmlNode2.Attributes.Append(xmlAttribute);
							XmlAttribute xmlAttribute2 = this.ᜃ.CreateAttribute(ClipboardData.b("ի\u036dᝯ㩱ᅳήίቹࡻ", num));
							double num4;
							xmlAttribute2.InnerText = num4.ToString();
							xmlNode2.Attributes.Append(xmlAttribute2);
							num2 = 5;
							continue;
						}
						case 1:
							if (xmlNode != null)
							{
								if (true)
								{
								}
								num2 = 2;
								continue;
							}
							goto IL_011E;
						case 2:
							image = this.ᜀ(xmlNode, false);
							num2 = 3;
							continue;
						case 3:
							goto IL_011E;
						case 4:
							if (xmlNode2 != null)
							{
								num2 = 0;
								continue;
							}
							return;
						case 5:
							return;
						}
						break;
						IL_011E:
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
							double num3 = (double)image.Width;
							double num4 = (double)image.Height;
							num2 = 4;
							break;
						}
						}
					}
				}
				break;
			}
		}
	}

	// Token: 0x06003B74 RID: 15220 RVA: 0x003724A8 File Offset: 0x003714A8
	private void ᜁ()
	{
		int num = 9;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜅ = new XmlNamespaceManager(this.ᜃ.NameTable);
		this.ᜅ.AddNamespace(ClipboardData.b("ᡮ", num), this.ᜃ.DocumentElement.GetNamespaceOfPrefix(ClipboardData.b("ᡮ", num)));
		this.ᜅ.AddNamespace(ClipboardData.b("ᡮ॰", num), this.ᜃ.DocumentElement.GetNamespaceOfPrefix(ClipboardData.b("ᡮ॰", num)));
		this.ᜅ.AddNamespace(ClipboardData.b("\u0e6eᱰὲ", num), this.ᜃ.DocumentElement.GetNamespaceOfPrefix(ClipboardData.b("\u0e6eᱰὲ", num)));
		this.ᜅ.AddNamespace(ClipboardData.b("\u196e", num), this.ᜃ.DocumentElement.GetNamespaceOfPrefix(ClipboardData.b("\u196e", num)));
	}

	// Token: 0x06003B75 RID: 15221 RVA: 0x003725E0 File Offset: 0x003715E0
	private static XmlReader ᜀ()
	{
		int num = 2;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		Stream manifestResourceStream = executingAssembly.GetManifestResourceStream(ClipboardData.b("㭧\u1a69իᱭᕯ山び\u1975᭷呹\u2e7b᭽\uf37f\ued81\uf183\uf485\ueb87\uef89ﾋꂍﶏﺑꚓ\ue195\uf797\ue899\uf89b낝\ud89f톡좣튥", num));
		return new XmlTextReader(manifestResourceStream);
	}

	// Token: 0x06003B76 RID: 15222 RVA: 0x00372648 File Offset: 0x00371648
	private byte[] ᜀ(XmlNode A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00F0:
			num = 0;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_0047;
			}
			break;
		}
		byte[] array2;
		byte[] array;
		XmlTextReader xmlTextReader;
		int num2;
		for (;;)
		{
			IL_002C:
			switch (num)
			{
			case 0:
				array = new byte[array2.Length * 2];
				num = 4;
				continue;
			case 1:
				goto IL_00A3;
			case 2:
				goto IL_00A5;
			case 3:
				goto IL_00E2;
			case 4:
				if (xmlTextReader.EOF)
				{
					num = 1;
					continue;
				}
				goto IL_00A5;
			}
			goto IL_0047;
			IL_00A5:
			num2 = xmlTextReader.ReadBase64(array, 0, array.Length);
			byte[] array3 = new byte[array2.Length + num2];
			array2.CopyTo(array3, 0);
			Array.Copy(array, 0, array3, array2.Length, num2);
			array2 = array3;
			num = 3;
		}
		IL_00A3:
		return array2;
		IL_00E2:
		if (true)
		{
		}
		if (num2 >= array.Length)
		{
			goto IL_00F0;
		}
		return array2;
		IL_0047:
		xmlTextReader = new XmlTextReader(new StringReader(A_0.OuterXml));
		xmlTextReader.Read();
		num2 = 0;
		array2 = new byte[0];
		array = new byte[1000];
		num = 2;
		goto IL_002C;
	}

	// Token: 0x06003B77 RID: 15223 RVA: 0x00372764 File Offset: 0x00371764
	private Image ᜀ(XmlNode A_0, bool A_1)
	{
		Image image;
		for (;;)
		{
			IL_0000:
			for (;;)
			{
				IL_0044:
				byte[] array = this.ᜀ(A_0);
				image = null;
				int num = 1;
				for (;;)
				{
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						switch (num)
						{
						case 0:
						{
							if (A_1)
							{
								num = 5;
								continue;
							}
							MemoryStream memoryStream;
							image = new Bitmap(memoryStream);
							num = 2;
							continue;
						}
						case 1:
							if (array.Length > 0)
							{
								num = 4;
								continue;
							}
							return image;
						case 2:
							return image;
						case 3:
							return image;
						case 4:
						{
							MemoryStream memoryStream = new MemoryStream(array);
							num = 0;
							continue;
						}
						case 5:
						{
							MemoryStream memoryStream;
							image = new Metafile(memoryStream);
							num = 3;
							continue;
						}
						}
						goto IL_0044;
					}
				}
			}
		}
		return image;
	}

	// Token: 0x04002BA1 RID: 11169
	private const string ᜀ = "Spire.Doc.Resources.ml2word.xslt";

	// Token: 0x04002BA2 RID: 11170
	private const string ᜁ = "Word.Bookmark.Start";

	// Token: 0x04002BA3 RID: 11171
	private const string ᜂ = "Word.Bookmark.End";

	// Token: 0x04002BA4 RID: 11172
	private XmlDocument ᜃ = new XmlDocument();

	// Token: 0x04002BA5 RID: 11173
	private sprᤍ.ᜀ ᜄ = new sprᤍ.ᜀ();

	// Token: 0x04002BA6 RID: 11174
	private XmlNamespaceManager ᜅ;

	// Token: 0x0200042E RID: 1070
	internal class ᜁ
	{
		// Token: 0x06003B78 RID: 15224 RVA: 0x0037282C File Offset: 0x0037182C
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

		// Token: 0x06003B79 RID: 15225 RVA: 0x00372870 File Offset: 0x00371870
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

		// Token: 0x06003B7A RID: 15226 RVA: 0x003728B4 File Offset: 0x003718B4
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

		// Token: 0x06003B7B RID: 15227 RVA: 0x003728F8 File Offset: 0x003718F8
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

		// Token: 0x04002BA7 RID: 11175
		private string ᜀ;

		// Token: 0x04002BA8 RID: 11176
		private string ᜁ;
	}

	// Token: 0x0200042F RID: 1071
	[DefaultMember("Item")]
	internal class ᜀ : List<sprᤍ.ᜁ>
	{
		// Token: 0x06003B7D RID: 15229 RVA: 0x00372950 File Offset: 0x00371950
		public string ᜀ(string A_0)
		{
			string text = string.Empty;
			using (List<sprᤍ.ᜁ>.Enumerator enumerator = base.GetEnumerator())
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						sprᤍ.ᜁ ᜁ;
						text = ᜁ.ᜀ();
						num = 4;
						continue;
					}
					case 1:
					{
						if (!enumerator.MoveNext())
						{
							num = 5;
							continue;
						}
						sprᤍ.ᜁ ᜁ = enumerator.Current;
						num = 6;
						continue;
					}
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0086;
						default:
							goto IL_00BA;
						}
						break;
					case 4:
						goto IL_0099;
					case 5:
						goto IL_0086;
					case 6:
					{
						if (true)
						{
						}
						sprᤍ.ᜁ ᜁ;
						if (ᜁ.ᜁ() == A_0)
						{
							num = 0;
							continue;
						}
						break;
					}
					}
					IL_006D:
					num = 1;
					continue;
					goto IL_006D;
					IL_0099:
					num = 2;
					continue;
					IL_0086:
					goto IL_0099;
				}
				IL_00BA:
				if (false)
				{
				}
			}
			return text;
		}

		// Token: 0x06003B7E RID: 15230 RVA: 0x00372A48 File Offset: 0x00371A48
		public int ᜀ(sprᤍ.ᜁ A_0)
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
			A_0.ᜀ(this.ᜀ.ToString());
			this.ᜀ++;
			base.Add(A_0);
			return this.ᜀ - 1;
		}

		// Token: 0x06003B7F RID: 15231 RVA: 0x00372AB4 File Offset: 0x00371AB4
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
			sprᤍ.ᜁ ᜁ = new sprᤍ.ᜁ();
			ᜁ.ᜁ(A_0);
			ᜁ.ᜀ(this.ᜀ.ToString());
			this.ᜀ++;
			base.Add(ᜁ);
			return this.ᜀ - 1;
		}

		// Token: 0x04002BA9 RID: 11177
		private int ᜀ;
	}
}
