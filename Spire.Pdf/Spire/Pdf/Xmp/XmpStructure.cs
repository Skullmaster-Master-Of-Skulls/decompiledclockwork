using System;
using System.Collections;
using System.Xml;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Xmp
{
	// Token: 0x02000185 RID: 389
	public abstract class XmpStructure : XmpType
	{
		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000B26 RID: 2854 RVA: 0x000BF3F8 File Offset: 0x000BE3F8
		protected internal XmlElement InnerXmlData
		{
			get
			{
				int num = 15;
				for (;;)
				{
					XmlElement xmlElement = null;
					int num2 = 4;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00AE;
						case 1:
							xmlElement = base.XmlData;
							num2 = 0;
							continue;
						case 2:
							goto IL_004D;
						case 3:
							goto IL_0086;
						case 4:
							if (this.ᜁ)
							{
								if (true)
								{
								}
								num2 = 1;
								continue;
							}
							xmlElement = this.ᜁ();
							num2 = 2;
							continue;
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00AE;
							default:
								if (false)
								{
								}
								if (xmlElement == null)
								{
									num2 = 3;
									continue;
								}
								return xmlElement;
							}
							break;
						}
						break;
						IL_004D:
						num2 = 5;
						continue;
						IL_00AE:
						goto IL_004D;
					}
				}
				IL_0086:
				throw new ArgumentNullException(PdfNamedAction.b("\ue88c\ue38eﲐ", num));
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000B27 RID: 2855
		protected abstract string StructurePrefix { get; }

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000B28 RID: 2856
		protected abstract string StructureURI { get; }

		// Token: 0x06000B29 RID: 2857 RVA: 0x000BF4CC File Offset: 0x000BE4CC
		internal XmpStructure(XmpMetadata A_0, XmlNode A_1, string A_2, string A_3, string A_4)
			: this(A_0, A_1, A_2, A_3, A_4, false)
		{
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x000BF4E8 File Offset: 0x000BE4E8
		internal XmpStructure(XmpMetadata A_0, XmlNode A_1, string A_2, string A_3, string A_4, bool A_5)
			: base(A_0, A_1, A_2, A_3, A_4)
		{
			this.ᜁ = A_5;
			this.ᜂ = false;
			this.ᜀ = new Hashtable();
			this.Initialize();
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x000BF52C File Offset: 0x000BE52C
		protected override void CreateEntity()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜁ)
					{
						goto IL_003D;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						num = 3;
						continue;
					}
					break;
				case 2:
					goto IL_003D;
				case 3:
					base.CreateEntity();
					num = 2;
					continue;
				case 4:
					return;
				case 5:
					base.Xmp.ᜀ(this.StructurePrefix, this.StructureURI);
					num = 0;
					continue;
				}
				if (this.ᜀ != null)
				{
					num = 5;
					continue;
				}
				break;
				IL_003D:
				if (true)
				{
				}
				this.CreateStructureContent();
				this.InitializeEntities();
				this.ᜃ = true;
				num = 4;
			}
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x000BF60C File Offset: 0x000BE60C
		protected override XmlElement GetEntityXml()
		{
			int num = 5;
			for (;;)
			{
				XmlElement xmlElement = null;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00AE;
					case 1:
						if (true)
						{
						}
						xmlElement = base.GetEntityXml();
						num2 = 0;
						continue;
					case 2:
						goto IL_0045;
					case 3:
						if (!this.ᜁ)
						{
							num2 = 1;
							continue;
						}
						xmlElement = this.ᜁ();
						num2 = 2;
						continue;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AE;
						default:
							if (false)
							{
							}
							if (xmlElement == null)
							{
								num2 = 5;
								continue;
							}
							return xmlElement;
						}
						break;
					case 5:
						goto IL_007E;
					}
					break;
					IL_0045:
					num2 = 4;
					continue;
					IL_00AE:
					goto IL_0045;
				}
			}
			IL_007E:
			throw new ArgumentNullException(PdfNamedAction.b("\ue682\ue984\uea86", num));
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x000BF6E0 File Offset: 0x000BE6E0
		protected override bool GetSuspend()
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
			return this.ᜂ;
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x000BF724 File Offset: 0x000BE724
		protected override bool CheckIfExists()
		{
			bool flag;
			for (;;)
			{
				IL_0014:
				flag = false;
				for (;;)
				{
					IL_0016:
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (true)
							{
							}
							flag = base.CheckIfExists();
							num = 1;
							continue;
						case 1:
							return flag;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0016;
							default:
								if (false)
								{
								}
								if (this.ᜃ)
								{
									num = 0;
									continue;
								}
								return flag;
							}
							break;
						}
						goto IL_0014;
					}
				}
			}
			return flag;
		}

		// Token: 0x06000B2F RID: 2863
		protected abstract void InitializeEntities();

		// Token: 0x06000B30 RID: 2864 RVA: 0x000BF7A4 File Offset: 0x000BE7A4
		internal spr\u1CD0 ᜆ(string A_0)
		{
			int num = 19;
			if (A_0 == null)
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
					throw new ArgumentNullException(PdfNamedAction.b("ﾐ\uf292\uf894\uf296", num));
				}
			}
			return this.ᜀ(A_0, this.InnerXmlData);
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x000BF810 File Offset: 0x000BE810
		internal spr\u1CD0 ᜇ(string A_0)
		{
			int num = 17;
			int num2 = 2;
			for (;;)
			{
				spr\u1CD0 spr_u1CD;
				switch (num2)
				{
				case 0:
					spr_u1CD = this.ᜆ(A_0);
					this.ᜀ[A_0] = spr_u1CD;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0087;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				case 1:
					if (spr_u1CD == null)
					{
						num2 = 0;
						continue;
					}
					return spr_u1CD;
				case 3:
					goto IL_0040;
				case 4:
					return spr_u1CD;
				}
				if (A_0 == null)
				{
					if (true)
					{
					}
					num2 = 3;
					continue;
				}
				IL_0087:
				spr_u1CD = this.ᜀ[A_0] as spr\u1CD0;
				num2 = 1;
			}
			IL_0040:
			throw new ArgumentNullException(PdfNamedAction.b("\ue18e\uf090ﺒ\uf094", num));
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x000BF8E8 File Offset: 0x000BE8E8
		internal spr\u1CD0 ᜀ(string A_0, XmlNode A_1)
		{
			int num = 6;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_008B;
				case 1:
					if (A_1 == null)
					{
						num2 = 0;
						continue;
					}
					goto IL_00A1;
				case 3:
					goto IL_0034;
				}
				if (A_0 == null)
				{
					num2 = 3;
				}
				else
				{
					num2 = 1;
				}
			}
			IL_0034:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00A1:
				return new spr\u1CD0(base.Xmp, A_1, this.StructurePrefix, A_0, this.StructureURI);
			default:
				if (false)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\uea83\ue785\ue587\uef89", num));
			}
			IL_008B:
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uf483\ue785慎\uef89\ue28b揄", num));
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x000BF9B4 File Offset: 0x000BE9B4
		internal spr\u1CD0 ᜁ(string A_0, XmlNode A_1)
		{
			int num = 17;
			int num2 = 4;
			spr\u1CD0 spr_u1CD;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0043;
				case 1:
					goto IL_0104;
				case 2:
					goto IL_00E6;
				case 3:
					if (A_1 == null)
					{
						num2 = 1;
						continue;
					}
					spr_u1CD = this.ᜀ[A_0] as spr\u1CD0;
					num2 = 5;
					continue;
				case 5:
					if (spr_u1CD == null)
					{
						num2 = 6;
						continue;
					}
					return spr_u1CD;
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
						spr_u1CD = this.ᜀ(A_0, A_1);
						this.ᜀ[A_0] = spr_u1CD;
						break;
					}
					num2 = 2;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 0;
				}
				else
				{
					num2 = 3;
				}
			}
			IL_0043:
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue18e\uf090ﺒ\uf094", num));
			IL_00E6:
			return spr_u1CD;
			IL_0104:
			throw new ArgumentNullException(PdfNamedAction.b("ﾎ\uf090\ue192\uf094練\ued98", num));
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x000BFAC8 File Offset: 0x000BEAC8
		internal spr\u17D2 ᜁ(string A_0, XmpArrayType A_1)
		{
			int num = 14;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1 == XmpArrayType.Unknown)
					{
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					goto IL_00B2;
				case 1:
					goto IL_009C;
				case 3:
					goto IL_0034;
				}
				if (A_0 == null)
				{
					num2 = 3;
				}
				else
				{
					num2 = 0;
				}
			}
			IL_0034:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00B2:
				return new spr\u17D2(base.Xmp, this.InnerXmlData, this.StructurePrefix, A_0, this.StructureURI, A_1);
			default:
				if (false)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\ue28b\uef8dﶏ\uf791", num));
			}
			IL_009C:
			throw new ArgumentException(PdfNamedAction.b("\udb8bﲍﾏﲑ\uf393뚕聯\ue899\uee9bﾝ\ud99f芡킣\udfa5\ud8a7쾩", num), PdfNamedAction.b("\ued8bﲍ\ue28f\uf391\ued93슕\ue197\uea99鍊", num));
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x000BFBA8 File Offset: 0x000BEBA8
		internal spr\u17D2 ᜀ(string A_0, XmpArrayType A_1)
		{
			int num = 17;
			int num2 = 0;
			for (;;)
			{
				spr\u17D2 spr_u17D;
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					break;
				case 1:
					if (spr_u17D == null)
					{
						num2 = 3;
						continue;
					}
					return spr_u17D;
				case 2:
					goto IL_0040;
				case 3:
					spr_u17D = this.ᜁ(A_0, A_1);
					this.ᜀ[A_0] = spr_u17D;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0088;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				case 4:
					return spr_u17D;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				IL_0088:
				spr_u17D = this.ᜀ[A_0] as spr\u17D2;
				num2 = 1;
			}
			IL_0040:
			throw new ArgumentNullException(PdfNamedAction.b("\ue18e\uf090ﺒ\uf094", num));
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x000BFC80 File Offset: 0x000BEC80
		protected void CreateStructureContent()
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
			XmlNode xmlNode = this.ᜀ();
			XmlElement xmlElement = base.Xmp.ᜀ(PdfNamedAction.b("\uf081\ue083\ue085", num), PdfNamedAction.b("욁\ue183\uf585\ueb87\uf889\ue58bﺍ\ue48fﮑﮓ\uf895", num), PdfNamedAction.b("\uea81\uf083\uf285\uf887낉ꎋꆍ\ue78f\ue591\ue393뢕\uef97ꦙ늛\uf19d튟얡讣鞥醧鎩閫膭肯肱鮳蒵誷鞹캻\udabdꚿ\uefc1럃뿅ꛇ뻉귋뛍﷏병ꟓ\uf5d5", num));
			xmlNode.AppendChild(xmlElement);
			XmlAttribute xmlAttribute = base.Xmp.ᜁ(PdfNamedAction.b("嬨\ue983\uea85\ue687黎뚋", num) + this.StructurePrefix, this.StructureURI);
			xmlElement.Attributes.Append(xmlAttribute);
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x000BFD44 File Offset: 0x000BED44
		private XmlElement ᜁ()
		{
			int num = 11;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			XmlNode xmlNode = this.ᜀ();
			string text = PdfNamedAction.b("ꞈꒊﾌ\ueb8e\uf790ꦒ톔\uf296\uea98\uf89a\uef9c\uf69e토힢첤좦잨", num);
			XmlNode xmlNode2 = xmlNode.SelectSingleNode(text, base.Xmp.NamespaceManager);
			return xmlNode2 as XmlElement;
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x000BFDB8 File Offset: 0x000BEDB8
		private XmlNode ᜀ()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0068;
				case 2:
					goto IL_0078;
				case 3:
					num = 2;
					continue;
				}
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0078;
				}
				if (false)
				{
				}
				if (!this.ᜁ)
				{
					num = 3;
				}
				else
				{
					num = 0;
				}
			}
			IL_0068:
			return base.EntityParent;
			IL_0078:
			return base.XmlData;
		}

		// Token: 0x04000B5A RID: 2906
		private new Hashtable ᜀ;

		// Token: 0x04000B5B RID: 2907
		private string[] \u2609\u0096ª\u00A4;

		// Token: 0x04000B5C RID: 2908
		private byte \u25D8\u007F\u00A8\u0085;

		// Token: 0x04000B5D RID: 2909
		private bool ᜁ;

		// Token: 0x04000B5E RID: 2910
		private bool ᜂ = true;

		// Token: 0x04000B5F RID: 2911
		private bool ᜃ;
	}
}
