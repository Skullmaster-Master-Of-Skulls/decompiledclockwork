using System;
using System.Collections;
using System.IO;
using System.Security.Cryptography.Xml;
using System.Xml;
using Spire.CompoundFile.Doc;
using Spire.Doc.Fields.Shape;

// Token: 0x02000385 RID: 901
internal class spr\u233A
{
	// Token: 0x0600325B RID: 12891 RVA: 0x002E6638 File Offset: 0x002E5638
	internal spr\u233A(spr\u20C4 A_0)
	{
		int num = 14;
		this.ᜃ = spr\u25F8.ᜀ();
		base..ctor();
		string text = A_0.ᜀ(ClipboardData.b("㕳\u1a75ίᕹ\u0e7b\u177d\uf47f\uea81\ue983", num), null);
		string text2;
		if ((text2 = text) != null)
		{
			if (text2 == ClipboardData.b("ᱳɵ౷\u0a79䙻兽꽿\uf581\uf383\uf185ꚇﶉ뾋ꂍﾏ\ue091\uf393릕첗좙뎛겝邟銡閣覥盛\uefa9\uefab莭좯\udfb1\ud8b3鮵\udbb7讹袻킽\uedbf\uf0c1\uf4c3\uf6c5劉韛ￋￍ\ue5cf", num))
			{
				this.ᜂ = TransformType.TransformC14n;
				return;
			}
			if (text2 == ClipboardData.b("ᱳɵ౷\u0a79䙻兽꽿\uf181\ue783\uee85\ued87\ue789\ued8bﶍ뺏\ufd91\ue493\uf395\uf697\ue299\uf19b\uf29d욟춡횣쮥즧\udea9\udfab肭\udfaf삱펳馵좷\udbb9\udfbb햽ꆿꗁꇃ\ue9c5難韛ﳋ\uf8cdￏ胑뇓뫕맗껙뗛뇝軟釡賣迥飧뻩黫迭黯臱鋳駵諷韹", num))
			{
				this.ᜂ = TransformType.TransformRelationship;
				while (A_0.ᜃ(ClipboardData.b("\u2073ѵ\u1977ᑹ\u0f7b\u187d\uef7f\uf081\ue983", num)))
				{
					if (A_0.ᜟ() == ClipboardData.b("♳፵ᑷ᭹ࡻ\u177d\uef7f\uec81\uf783\uee85\ue187憎\ude8b\ueb8d\uf68f\uf791\ue693\uf395\uf697蓮鍊", num))
					{
						this.ᜃ.ᜂ(A_0.ᜀ(ClipboardData.b("❳\u1975൷ࡹύ᭽쥿\ue681", num), null));
					}
				}
				return;
			}
		}
		this.ᜂ = TransformType.TransformUnknown;
	}

	// Token: 0x0600325C RID: 12892 RVA: 0x002E6728 File Offset: 0x002E5728
	internal MemoryStream ᜁ(Stream A_0)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			MemoryStream memoryStream;
			for (;;)
			{
				for (;;)
				{
					memoryStream = null;
					A_0.Position = 0L;
					TransformType transformType = this.ᜂ;
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							switch (transformType)
							{
							case TransformType.TransformC14n:
							{
								XmlDsigC14NTransform xmlDsigC14NTransform = new XmlDsigC14NTransform();
								xmlDsigC14NTransform.LoadInput(A_0);
								memoryStream = (MemoryStream)xmlDsigC14NTransform.GetOutput(typeof(MemoryStream));
								num2 = 5;
								continue;
							}
							case TransformType.TransformRelationship:
							{
								XmlDocument xmlDocument = this.ᜀ(A_0);
								A_0.Position = 0L;
								XmlDocument xmlDocument2 = this.ᜀ(A_0);
								XmlNode xmlNode = xmlDocument2.GetElementsByTagName(ClipboardData.b("㑥൧٩൫\u1a6d\u196fᵱ\u1a73յၷ፹౻ൽ", num))[0];
								xmlNode.RemoveAll();
								IEnumerator enumerator = this.ᜃ.ᜃ();
								num2 = 2;
								continue;
							}
							default:
								if (true)
								{
								}
								num2 = 1;
								continue;
							}
							break;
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
								num2 = 4;
								continue;
							}
							break;
						case 2:
						{
							XmlDocument xmlDocument2;
							try
							{
								num2 = 0;
								for (;;)
								{
									switch (num2)
									{
									case 1:
										goto IL_023B;
									case 2:
										num2 = 1;
										continue;
									case 3:
									{
										IEnumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num2 = 2;
											continue;
										}
										string text = (string)enumerator.Current;
										XmlDocument xmlDocument;
										XmlNode xmlNode2 = xmlDocument.SelectSingleNode(string.Format(ClipboardData.b("䥥䝧䁩㝫\u2e6d㥯ᙱ䥳兵ͷ䩹Ż好\udd7f", num), text));
										XmlAttribute xmlAttribute = xmlNode2.OwnerDocument.CreateAttribute(ClipboardData.b("㉥१ᡩ୫୭ѯ㽱\u1b73ትᵷ", num));
										xmlAttribute.Value = ClipboardData.b("⽥٧ṩ५ᱭṯ፱ᡳ", num);
										xmlNode2.Attributes.Append(xmlAttribute);
										XmlNode xmlNode3 = xmlDocument2.ImportNode(xmlNode2, true);
										XmlNode xmlNode;
										xmlNode.AppendChild(xmlNode3);
										num2 = 4;
										continue;
									}
									}
									IL_017E:
									num2 = 3;
									continue;
									goto IL_017E;
								}
								IL_023B:
								goto IL_0104;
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
											goto IL_0286;
										case 1:
											if (disposable != null)
											{
												num2 = 2;
												continue;
											}
											goto IL_0288;
										case 2:
											disposable.Dispose();
											num2 = 0;
											continue;
										}
										break;
									}
								}
								IL_0286:
								IL_0288:;
							}
							return memoryStream;
							IL_0104:
							memoryStream = new MemoryStream();
							xmlDocument2.Save(memoryStream);
							num2 = 3;
							continue;
						}
						case 3:
							return memoryStream;
						case 4:
							return memoryStream;
						case 5:
							return memoryStream;
						}
						break;
					}
				}
			}
			return memoryStream;
		}
		}
	}

	// Token: 0x0600325D RID: 12893 RVA: 0x002E69D0 File Offset: 0x002E59D0
	private XmlDocument ᜀ(Stream A_0)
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
		xmlDocument.PreserveWhitespace = true;
		xmlDocument.Load(A_0);
		return xmlDocument;
	}

	// Token: 0x04002753 RID: 10067
	private const string ᜀ = "http://www.w3.org/TR/2001/REC-xml-c14n-20010315";

	// Token: 0x04002754 RID: 10068
	private const string ᜁ = "http://schemas.openxmlformats.org/package/2006/RelationshipTransform";

	// Token: 0x04002755 RID: 10069
	private readonly TransformType ᜂ;

	// Token: 0x04002756 RID: 10070
	private readonly spr\u25F8 ᜃ;
}
