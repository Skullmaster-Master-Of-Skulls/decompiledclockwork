using System;
using System.Xml;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Xmp
{
	// Token: 0x02000184 RID: 388
	public abstract class XmpType : XmpEntityBase
	{
		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000B22 RID: 2850 RVA: 0x000BF1A0 File Offset: 0x000BE1A0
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
				return this.ᜀ;
			}
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x000BF1E4 File Offset: 0x000BE1E4
		internal XmpType(XmpMetadata A_0, XmlNode A_1, string A_2, string A_3, string A_4)
		{
			int num = 11;
			base..ctor(A_1, A_2, A_3, A_4);
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf188\ue68aﶌ", num));
			}
			this.ᜀ = A_0;
			this.Initialize();
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x000BF22C File Offset: 0x000BE22C
		protected override XmlElement GetEntityXml()
		{
			int num = 10;
			XmlNode xmlNode;
			for (;;)
			{
				xmlNode = null;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00CA;
					case 1:
						num2 = 5;
						continue;
					case 2:
						xmlNode = base.EntityParent.SelectSingleNode(PdfNamedAction.b("ꚇꖉ", num) + base.EntityPrefix + PdfNamedAction.b("늇", num) + base.EntityName, this.Xmp.NamespaceManager);
						num2 = 3;
						continue;
					case 3:
						goto IL_011E;
					case 4:
						if (this.ᜀ.ᜌ)
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00CA;
							}
							if (true)
							{
							}
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						xmlNode = base.EntityParent.SelectSingleNode(PdfNamedAction.b("ꚇꖉ", num) + base.EntityPrefix + PdfNamedAction.b("늇", num) + base.EntityName, this.Xmp.NamespaceManager);
						num2 = 0;
						continue;
					case 5:
						if (base.EntityParent.InnerText != "")
						{
							num2 = 2;
							continue;
						}
						goto IL_014F;
					}
					break;
				}
			}
			IL_00CA:
			IL_011E:
			IL_014F:
			return xmlNode as XmlElement;
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x000BF390 File Offset: 0x000BE390
		protected override void CreateEntity()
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
			XmlElement xmlElement = this.Xmp.ᜀ(base.EntityPrefix, base.EntityName, base.EntityNamespaceURI);
			base.EntityParent.AppendChild(xmlElement);
		}

		// Token: 0x04000B54 RID: 2900
		private int \u2609\u0084\u009E\u0084;

		// Token: 0x04000B55 RID: 2901
		private float[] \u25D9ª\u009B\u00AE;

		// Token: 0x04000B56 RID: 2902
		private int \u2609\u00A7\u0096\u00A6;

		// Token: 0x04000B57 RID: 2903
		private float[] \u25D8\u008E\u008D\u0090;

		// Token: 0x04000B58 RID: 2904
		private byte \u2593\u00A0\u00A8\u0093;

		// Token: 0x04000B59 RID: 2905
		private new XmpMetadata ᜀ;
	}
}
