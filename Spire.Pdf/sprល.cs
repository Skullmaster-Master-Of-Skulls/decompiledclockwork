using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Xml;
using Spire.Pdf.Actions;

// Token: 0x0200069C RID: 1692
internal class sprល
{
	// Token: 0x06003171 RID: 12657 RVA: 0x0028C904 File Offset: 0x0028B904
	private sprល()
	{
	}

	// Token: 0x06003172 RID: 12658 RVA: 0x0028C918 File Offset: 0x0028B918
	public static XmlTextWriter ᜀ(Stream A_0, Encoding A_1)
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
		return new XmlTextWriter(new StreamWriter(A_0, A_1)
		{
			NewLine = PdfNamedAction.b("覃貅", num)
		});
	}

	// Token: 0x06003173 RID: 12659 RVA: 0x0028C980 File Offset: 0x0028B980
	public static XmlTextReader ᜀ(Stream A_0)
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
		return new XmlTextReader(A_0)
		{
			XmlResolver = null
		};
	}

	// Token: 0x06003174 RID: 12660 RVA: 0x0028C9CC File Offset: 0x0028B9CC
	public static XmlTextReader ᜀ(string A_0, Hashtable A_1)
	{
		switch (0)
		{
		default:
		{
			NameTable nameTable;
			XmlNamespaceManager xmlNamespaceManager;
			for (;;)
			{
				for (;;)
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
						nameTable = new NameTable();
						xmlNamespaceManager = new XmlNamespaceManager(nameTable);
						int num = 1;
						for (;;)
						{
							IDictionaryEnumerator enumerator;
							switch (num)
							{
							case 0:
								goto IL_0138;
							case 1:
								if (A_1 != null)
								{
									num = 0;
									continue;
								}
								goto IL_0163;
							case 2:
								try
								{
									num = 0;
									for (;;)
									{
										switch (num)
										{
										case 1:
											num = 2;
											continue;
										case 2:
											goto IL_00ED;
										case 4:
										{
											if (!enumerator.MoveNext())
											{
												num = 1;
												continue;
											}
											DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
											xmlNamespaceManager.AddNamespace((string)dictionaryEntry.Key, (string)dictionaryEntry.Value);
											num = 3;
											continue;
										}
										}
										IL_0091:
										num = 4;
										continue;
										goto IL_0091;
									}
									IL_00ED:
									goto IL_0163;
								}
								finally
								{
									for (;;)
									{
										IDisposable disposable = enumerator as IDisposable;
										num = 0;
										for (;;)
										{
											switch (num)
											{
											case 0:
												if (disposable != null)
												{
													num = 1;
													continue;
												}
												goto IL_0137;
											case 1:
												disposable.Dispose();
												num = 2;
												continue;
											case 2:
												goto IL_0135;
											}
											break;
										}
									}
									IL_0135:
									IL_0137:;
								}
								goto IL_0138;
							}
							break;
							IL_0138:
							if (true)
							{
							}
							enumerator = A_1.GetEnumerator();
							num = 2;
						}
						break;
					}
					}
				}
			}
			IL_0163:
			XmlParserContext xmlParserContext = new XmlParserContext(nameTable, xmlNamespaceManager, null, XmlSpace.Default);
			return new XmlTextReader(A_0, XmlNodeType.Document, xmlParserContext)
			{
				XmlResolver = null
			};
		}
		}
	}

	// Token: 0x06003175 RID: 12661 RVA: 0x0028CB6C File Offset: 0x0028BB6C
	public static XmlDocument ᜀ(string A_0, bool A_1)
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
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.PreserveWhitespace = A_1;
		xmlDocument.LoadXml(A_0);
		return xmlDocument;
	}

	// Token: 0x06003176 RID: 12662 RVA: 0x0028CBBC File Offset: 0x0028BBBC
	public static XmlDocument ᜀ(Stream A_0, bool A_1)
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
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.PreserveWhitespace = A_1;
		xmlDocument.Load(A_0);
		return xmlDocument;
	}

	// Token: 0x06003177 RID: 12663 RVA: 0x0028CC0C File Offset: 0x0028BC0C
	public static void ᜀ(string A_0)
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
		new XmlDocument
		{
			XmlResolver = null
		}.Load(A_0);
	}

	// Token: 0x06003178 RID: 12664 RVA: 0x0028CC5C File Offset: 0x0028BC5C
	public static void ᜀ(XmlDocument A_0, Stream A_1)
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
		A_0.Save(A_1);
	}

	// Token: 0x06003179 RID: 12665 RVA: 0x0028CCA0 File Offset: 0x0028BCA0
	public static string ᜀ(XmlDocument A_0)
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
		return A_0.OuterXml;
	}

	// Token: 0x0600317A RID: 12666 RVA: 0x0028CCE4 File Offset: 0x0028BCE4
	public static IList ᜁ(XmlElement A_0, string A_1, Hashtable A_2)
	{
		switch (0)
		{
		default:
		{
			ArrayList arrayList;
			for (;;)
			{
				arrayList = new ArrayList();
				int num = 4;
				for (;;)
				{
					IDictionaryEnumerator enumerator;
					XmlNamespaceManager xmlNamespaceManager;
					IEnumerator enumerator2;
					XmlNodeList xmlNodeList;
					switch (num)
					{
					case 0:
						try
						{
							num = 1;
							for (;;)
							{
								switch (num)
								{
								case 2:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										goto IL_0124;
									}
									break;
								case 3:
									num = 2;
									continue;
								case 4:
								{
									if (!enumerator.MoveNext())
									{
										num = 3;
										continue;
									}
									DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
									xmlNamespaceManager.AddNamespace((string)dictionaryEntry.Key, (string)dictionaryEntry.Value);
									num = 0;
									continue;
								}
								}
								IL_00E8:
								num = 4;
								continue;
								IL_00B0:
								goto IL_00E8;
								goto IL_00B0;
							}
							IL_0124:
							if (false)
							{
							}
							goto IL_0257;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num = 0;
								for (;;)
								{
									switch (num)
									{
									case 0:
										if (disposable != null)
										{
											num = 2;
											continue;
										}
										goto IL_0177;
									case 1:
										goto IL_0175;
									case 2:
										disposable.Dispose();
										num = 1;
										continue;
									}
									break;
								}
							}
							IL_0175:
							IL_0177:;
						}
						goto IL_0178;
					case 1:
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
									if (!enumerator2.MoveNext())
									{
										num = 0;
										continue;
									}
									XmlNode xmlNode = (XmlNode)enumerator2.Current;
									arrayList.Add(xmlNode);
									num = 1;
									continue;
								}
								case 3:
									goto IL_020C;
								}
								IL_01C4:
								num = 2;
								continue;
								goto IL_01C4;
							}
							IL_020C:
							return arrayList;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable2 = enumerator2 as IDisposable;
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_0254;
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
										goto IL_0256;
									}
									break;
								}
							}
							IL_0254:
							IL_0256:;
						}
						goto IL_0257;
					case 2:
						goto IL_0178;
					case 3:
						goto IL_0061;
					case 4:
						if (true)
						{
						}
						if (A_2 != null)
						{
							num = 2;
							continue;
						}
						xmlNodeList = A_0.SelectNodes(A_1);
						num = 5;
						continue;
					case 5:
						goto IL_0061;
					}
					break;
					IL_0061:
					enumerator2 = xmlNodeList.GetEnumerator();
					num = 1;
					continue;
					IL_0178:
					xmlNamespaceManager = new XmlNamespaceManager(new NameTable());
					enumerator = A_2.GetEnumerator();
					num = 0;
					continue;
					IL_0257:
					xmlNodeList = A_0.SelectNodes(A_1, xmlNamespaceManager);
					num = 3;
				}
			}
			return arrayList;
		}
		}
	}

	// Token: 0x0600317B RID: 12667 RVA: 0x0028CF80 File Offset: 0x0028BF80
	public static XmlNode ᜀ(XmlElement A_0, string A_1, Hashtable A_2)
	{
		switch (0)
		{
		default:
		{
			int num = 4;
			XmlNode xmlNode;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return xmlNode;
				case 1:
					return xmlNode;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
					{
						if (false)
						{
						}
						XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(new NameTable());
						IDictionaryEnumerator enumerator = A_2.GetEnumerator();
						num = 3;
						continue;
					}
					}
					break;
				case 3:
				{
					XmlNamespaceManager xmlNamespaceManager;
					try
					{
						num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0142;
							case 1:
								num = 0;
								continue;
							case 3:
							{
								IDictionaryEnumerator enumerator;
								if (!enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
								xmlNamespaceManager.AddNamespace((string)dictionaryEntry.Key, (string)dictionaryEntry.Value);
								num = 4;
								continue;
							}
							}
							IL_00E8:
							num = 3;
							continue;
							goto IL_00E8;
						}
						IL_0142:
						goto IL_0042;
					}
					finally
					{
						for (;;)
						{
							IDictionaryEnumerator enumerator;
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
									goto IL_018E;
								case 2:
									goto IL_018C;
								}
								break;
							}
						}
						IL_018C:
						IL_018E:;
					}
					return xmlNode;
					IL_0042:
					xmlNode = A_0.SelectSingleNode(A_1, xmlNamespaceManager);
					num = 0;
					continue;
				}
				}
				if (A_2 != null)
				{
					num = 2;
				}
				else
				{
					xmlNode = A_0.SelectSingleNode(A_1);
					if (true)
					{
					}
					num = 1;
				}
			}
			return xmlNode;
		}
		}
	}
}
