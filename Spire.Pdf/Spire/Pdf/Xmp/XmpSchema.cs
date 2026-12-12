using System;
using System.Collections;
using System.Xml;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Xmp
{
	// Token: 0x02000183 RID: 387
	public abstract class XmpSchema : XmpEntityBase
	{
		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000B12 RID: 2834
		public abstract XmpSchemaType SchemaType { get; }

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000B13 RID: 2835
		protected abstract string Prefix { get; }

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000B14 RID: 2836
		protected abstract string Name { get; }

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000B15 RID: 2837 RVA: 0x000BE6C0 File Offset: 0x000BD6C0
		protected internal XmpMetadata Xmp
		{
			get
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
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x000BE704 File Offset: 0x000BD704
		protected internal XmpSchema(XmpMetadata xmp)
		{
			int num = 16;
			base..ctor(xmp.Rdf, PdfNamedAction.b("ﲍ\uf48f\uf491", num), PdfNamedAction.b("쪍\uf58f\ue191\uf793\ue495\uf197\uea99\ue89b\uf79d쾟첡", num), PdfNamedAction.b("\ue68d\ue48f\ue691\ue493겕랗떙\ueb9b\ue99d힟財펣閥蚧얩\udeab즭龯莱足辵膷閹費貽\uefbf\uf0c1\uf6c3\uebc5뫇껉\uaacb\ue3cdꏏꯑ뫓ꋕ맗ꋙ\uf1db냝鏟쇡", num));
			if (xmp == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf68dﶏ\ue291", num));
			}
			this.ᜂ = xmp;
			this.ᜃ = new Hashtable();
			if (this.Prefix != null)
			{
				this.Initialize();
			}
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x000BE790 File Offset: 0x000BD790
		protected override void CreateEntity()
		{
			int num = 0;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			XmlElement xmlElement = this.Xmp.ᜀ(base.EntityPrefix, base.EntityName, base.EntityNamespaceURI);
			base.EntityParent.AppendChild(xmlElement);
			XmlAttribute xmlAttribute = this.Xmp.ᜀ(base.EntityPrefix, PdfNamedAction.b("ώ\ue27f\ued81\uf183\uf285", num), base.EntityNamespaceURI, string.Empty);
			xmlElement.Attributes.Append(xmlAttribute);
			XmlAttribute xmlAttribute2 = this.Xmp.ᜁ(PdfNamedAction.b("ٽ\ued7f\uee81\uea83\uf585늇", num) + this.Prefix, this.Name);
			xmlElement.Attributes.Append(xmlAttribute2);
			this.Xmp.ᜀ(this.Prefix, this.Name);
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x000BE888 File Offset: 0x000BD888
		protected override XmlElement GetEntityXml()
		{
			int num = 17;
			switch (0)
			{
			default:
			{
				XmlNode xmlNode;
				for (;;)
				{
					string text = PdfNamedAction.b("ꆎ뺐", num) + base.EntityPrefix + PdfNamedAction.b("떎", num) + base.EntityName;
					XmlNodeList xmlNodeList = base.EntityParent.SelectNodes(text, this.Xmp.NamespaceManager);
					xmlNode = null;
					int num2 = 0;
					int count = xmlNodeList.Count;
					int num3 = 1;
					for (;;)
					{
						XmlNode xmlNode2;
						switch (num3)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00B6;
							default:
							{
								if (false)
								{
								}
								if (num2 >= count)
								{
									num3 = 6;
									continue;
								}
								xmlNode2 = xmlNodeList[num2];
								XmlAttribute xmlAttribute = xmlNode2.Attributes[this.Prefix, PdfNamedAction.b("\ue78e\ue590\ue792\ue594궖뚘뒚\uea9c\ue89e횠趢튤钦螨쒪\udfac좮麰膲薴螶覸钺얼튾귀귂뛄\ue8c6", num)];
								num3 = 8;
								continue;
							}
							}
							break;
						case 1:
							goto IL_011D;
						case 2:
							goto IL_00CF;
						case 3:
							goto IL_00B6;
						case 4:
							num3 = 7;
							continue;
						case 5:
							goto IL_011D;
						case 6:
							goto IL_0156;
						case 7:
						{
							XmlAttribute xmlAttribute;
							if (xmlAttribute.Value.Equals(this.Name))
							{
								num3 = 3;
								continue;
							}
							goto IL_00A4;
						}
						case 8:
						{
							XmlAttribute xmlAttribute;
							if (xmlAttribute != null)
							{
								num3 = 4;
								continue;
							}
							goto IL_00A4;
						}
						}
						break;
						IL_00A4:
						num2++;
						num3 = 5;
						continue;
						IL_00B6:
						xmlNode = xmlNode2;
						num3 = 2;
						continue;
						IL_011D:
						num3 = 0;
					}
				}
				IL_00CF:
				goto IL_0194;
				IL_0156:
				if (true)
				{
				}
				IL_0194:
				return xmlNode as XmlElement;
			}
			}
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x000BEA30 File Offset: 0x000BDA30
		internal spr\u1CD0 ᜃ(string A_0)
		{
			int num = 15;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (A_0 != null)
				{
					return new spr\u1CD0(this.Xmp, base.XmlData, this.Prefix, A_0, this.Name);
				}
				break;
			}
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue38c\uee8eﲐ\uf692", num));
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x000BEAB0 File Offset: 0x000BDAB0
		internal spr\u1CD0 ᜅ(string A_0)
		{
			int num = 16;
			int num2 = 0;
			spr\u1CD0 spr_u1CD;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					if (spr_u1CD == null)
					{
						num2 = 4;
						continue;
					}
					return spr_u1CD;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0075;
					default:
						goto IL_006D;
					}
					break;
				case 3:
					goto IL_0038;
				case 4:
					spr_u1CD = this.ᜃ(A_0);
					this.ᜃ[A_0] = spr_u1CD;
					num2 = 2;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				IL_0075:
				if (true)
				{
				}
				spr_u1CD = this.ᜃ[A_0] as spr\u1CD0;
				num2 = 1;
			}
			IL_0038:
			throw new ArgumentNullException(PdfNamedAction.b("\ue08d\uf18fﾑ\uf193", num));
			IL_006D:
			if (false)
			{
			}
			return spr_u1CD;
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x000BEB88 File Offset: 0x000BDB88
		internal spr\u17D2 ᜁ(string A_0, XmpArrayType A_1)
		{
			int num = 9;
			int num2 = 2;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				case 1:
					goto IL_0033;
				default:
					goto IL_0033;
				}
				IL_008E:
				if (A_1 == XmpArrayType.Unknown)
				{
					num2 = 0;
					continue;
				}
				goto IL_00B2;
				IL_0033:
				if (false)
				{
				}
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_009C;
				case 1:
					goto IL_0062;
				case 3:
					goto IL_008E;
				}
				if (A_0 == null)
				{
					num2 = 1;
				}
				else
				{
					num2 = 3;
				}
			}
			IL_0062:
			throw new ArgumentNullException(PdfNamedAction.b("\ue986\ue888\ue68a\ue88c", num));
			IL_009C:
			throw new ArgumentException(PdfNamedAction.b("킆ﮈ\ue48a\ue38c\ue88e놐\uf292\ue794\ue596\uf898\ue29a붜\ueb9e\ud8a0펢삤", num), PdfNamedAction.b("\ue686ﮈ力\uec8c\uf68e얐\uea92\ue594\uf296", num));
			IL_00B2:
			return new spr\u17D2(this.Xmp, base.XmlData, this.Prefix, A_0, this.Name, A_1);
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x000BEC68 File Offset: 0x000BDC68
		internal spr\u17D2 ᜀ(string A_0, XmpArrayType A_1)
		{
			int num = 3;
			int num2 = 2;
			spr\u17D2 spr_u17D;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0040;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007E;
					default:
						goto IL_0076;
					}
					break;
				case 3:
					spr_u17D = this.ᜁ(A_0, A_1);
					this.ᜃ[A_0] = spr_u17D;
					num2 = 1;
					continue;
				case 4:
					if (spr_u17D == null)
					{
						num2 = 3;
						continue;
					}
					return spr_u17D;
				}
				if (A_0 == null)
				{
					if (true)
					{
					}
					num2 = 0;
					continue;
				}
				IL_007E:
				spr_u17D = this.ᜃ[A_0] as spr\u17D2;
				num2 = 4;
			}
			IL_0040:
			throw new ArgumentNullException(PdfNamedAction.b("\uef80\ue282\ue884\ue286", num));
			IL_0076:
			if (false)
			{
			}
			return spr_u17D;
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x000BED40 File Offset: 0x000BDD40
		internal spr\u1801 ᜆ(string A_0)
		{
			int num = 13;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (A_0 != null)
				{
					return new spr\u1801(this.Xmp, base.XmlData, this.Prefix, A_0, this.Name);
				}
				if (true)
				{
				}
				break;
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue58a\uec8c\ue28e\uf490", num));
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x000BEDC0 File Offset: 0x000BDDC0
		internal spr\u1801 ᜄ(string A_0)
		{
			int num = 15;
			int num2 = 4;
			spr\u1801 spr_u;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (spr_u == null)
					{
						num2 = 1;
						continue;
					}
					return spr_u;
				case 1:
					spr_u = this.ᜆ(A_0);
					this.ᜃ[A_0] = spr_u;
					num2 = 3;
					continue;
				case 2:
					goto IL_0040;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007D;
					default:
						goto IL_0075;
					}
					break;
				}
				if (A_0 == null)
				{
					if (true)
					{
					}
					num2 = 2;
					continue;
				}
				IL_007D:
				spr_u = this.ᜃ[A_0] as spr\u1801;
				num2 = 0;
			}
			IL_0040:
			throw new ArgumentNullException(PdfNamedAction.b("\ue38c\uee8eﲐ\uf692", num));
			IL_0075:
			if (false)
			{
			}
			return spr_u;
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x000BEE98 File Offset: 0x000BDE98
		internal XmpStructure ᜀ(string A_0, XmpStructureType A_1)
		{
			int num = 2;
			int num2 = 2;
			XmpStructure xmpStructure;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0076;
					default:
						goto IL_006E;
					}
					break;
				case 1:
					goto IL_0038;
				case 3:
					xmpStructure = this.ᜁ(A_0, A_1);
					this.ᜃ[A_0] = xmpStructure;
					num2 = 0;
					continue;
				case 4:
					if (xmpStructure == null)
					{
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					return xmpStructure;
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				IL_0076:
				xmpStructure = this.ᜃ[A_0] as XmpStructure;
				num2 = 4;
			}
			IL_0038:
			throw new ArgumentNullException(PdfNamedAction.b("\uee7f\ue381\ue983\ue385", num));
			IL_006E:
			if (false)
			{
			}
			return xmpStructure;
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x000BEF70 File Offset: 0x000BDF70
		internal XmpStructure ᜁ(string A_0, XmpStructureType A_1)
		{
			int num = 11;
			int num2 = 6;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
				{
					XmpStructure xmpStructure;
					return xmpStructure;
				}
				case 1:
				{
					XmpStructure xmpStructure;
					return xmpStructure;
				}
				case 2:
				{
					XmpStructure xmpStructure;
					return xmpStructure;
				}
				case 3:
					goto IL_0057;
				case 4:
				{
					XmpStructure xmpStructure;
					return xmpStructure;
				}
				case 5:
				{
					XmpStructure xmpStructure;
					return xmpStructure;
				}
				case 7:
				{
					XmpStructure xmpStructure;
					return xmpStructure;
				}
				case 8:
					switch (A_1)
					{
					case XmpStructureType.Dimensions:
					{
						bool flag;
						XmpStructure xmpStructure = new spr\u207D(this.Xmp, base.XmlData, this.Prefix, A_0, this.Name, flag);
						num2 = 0;
						continue;
					}
					case XmpStructureType.Font:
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
							bool flag;
							XmpStructure xmpStructure = new spr\u1D4D(this.Xmp, base.XmlData, this.Prefix, A_0, this.Name, flag);
							num2 = 7;
							continue;
						}
						}
						break;
					case XmpStructureType.Colorant:
					{
						bool flag;
						XmpStructure xmpStructure = new sprℲ(this.Xmp, base.XmlData, this.Prefix, A_0, this.Name, flag);
						num2 = 1;
						continue;
					}
					case XmpStructureType.Thumbnail:
					{
						bool flag;
						XmpStructure xmpStructure = new spr\u2380(this.Xmp, base.XmlData, this.Prefix, A_0, this.Name, flag);
						break;
					}
					case XmpStructureType.Job:
					{
						bool flag;
						XmpStructure xmpStructure = new spr\u1755(this.Xmp, base.XmlData, this.Prefix, A_0, this.Name, flag);
						num2 = 4;
						continue;
					}
					default:
						num2 = 9;
						continue;
					}
					num2 = 2;
					continue;
				case 9:
					num2 = 5;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 3;
				}
				else
				{
					XmpStructure xmpStructure = null;
					bool flag = A_0.Length == 0;
					num2 = 8;
				}
			}
			IL_0057:
			throw new ArgumentNullException(PdfNamedAction.b("\ue788\uea8a\ue08c\uea8e", num));
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x000BF154 File Offset: 0x000BE154
		public XmpStructure CreateStructure(XmpStructureType type)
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
			return this.ᜁ(string.Empty, type);
		}

		// Token: 0x04000B4B RID: 2891
		private float \u25D8\u009A\u0092\u0096;

		// Token: 0x04000B4C RID: 2892
		private int[] \u25D9\u009B\u0090\u0083;

		// Token: 0x04000B4D RID: 2893
		internal new const string ᜀ = "Description";

		// Token: 0x04000B4E RID: 2894
		private string[] \u2609\u008A\u0082\u0093;

		// Token: 0x04000B4F RID: 2895
		private long \u2593\u00A6\u0088\u00A6;

		// Token: 0x04000B50 RID: 2896
		private const string ᜁ = "/x:xmpmeta/rdf:RDF/rdf:Description";

		// Token: 0x04000B51 RID: 2897
		private int[] \u2460\u00A3\u0089\u0086;

		// Token: 0x04000B52 RID: 2898
		private XmpMetadata ᜂ;

		// Token: 0x04000B53 RID: 2899
		private Hashtable ᜃ;
	}
}
