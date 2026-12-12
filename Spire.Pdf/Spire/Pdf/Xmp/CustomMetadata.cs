using System;
using System.Xml;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Xmp
{
	/// <summary>
	/// Represents custom Metadata.
	/// </summary>
	// Token: 0x02000186 RID: 390
	public class CustomMetadata : XmpSchema
	{
		/// <summary>
		/// Sets the xmp property.
		/// </summary>
		// Token: 0x1700035F RID: 863
		public string this[string name]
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
				spr\u1CD0 spr_u1CD = base.ᜅ(name);
				return spr_u1CD.ᜆ();
			}
			set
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
				spr\u1CD0 spr_u1CD = base.ᜅ(name);
				spr_u1CD.ᜀ(value);
			}
		}

		/// <summary>
		/// Gets type of the schema.
		/// </summary>
		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000B3B RID: 2875 RVA: 0x000BFEE0 File Offset: 0x000BEEE0
		public override XmpSchemaType SchemaType
		{
			get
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
				return XmpSchemaType.Custom;
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000B3C RID: 2876 RVA: 0x000BFF1C File Offset: 0x000BEF1C
		protected override string Prefix
		{
			get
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
				return this.ᜀ;
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000B3D RID: 2877 RVA: 0x000BFF60 File Offset: 0x000BEF60
		protected override string Name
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
				return this.ᜁ;
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="xmp">Parent XmpMetadata.</param>
		/// <param name="xmlNamespace">The XML namespace.</param>
		/// <param name="namespaceUri">The namespace URI.</param>
		// Token: 0x06000B3E RID: 2878 RVA: 0x000BFFA4 File Offset: 0x000BEFA4
		public CustomMetadata(XmpMetadata xmp, string xmlNamespace, string namespaceUri)
		{
			int num = 8;
			base..ctor(xmp);
			if (xmlNamespace == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("ﺅ\ue587\ue689슋\uef8dﶏ\uf791\ue793\ue695聯蓮鍊", num));
			}
			if (namespaceUri == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue885\ue987\ue789\ue98bﶍ\ue08f\uf391\uf793\uf395춗\ue899\uf59b", num));
			}
			this.ᜀ = xmlNamespace;
			this.ᜁ = namespaceUri;
			this.Initialize();
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x000C0008 File Offset: 0x000BF008
		protected override XmlElement GetEntityXml()
		{
			XmlElement xmlElement;
			for (;;)
			{
				IL_0000:
				for (;;)
				{
					IL_0038:
					xmlElement = null;
					int num = 1;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							switch (num)
							{
							case 0:
								xmlElement = base.GetEntityXml();
								num = 2;
								continue;
							case 1:
								if (this.ᜀ != null)
								{
									num = 0;
									continue;
								}
								return xmlElement;
							case 2:
								return xmlElement;
							}
							goto IL_0038;
						}
					}
				}
			}
			return xmlElement;
		}

		// Token: 0x04000B60 RID: 2912
		private string \u25D8\u007F\u009D\u0091;

		// Token: 0x04000B61 RID: 2913
		private byte[] \u25D8\u0094\u00A5\u00AD;

		// Token: 0x04000B62 RID: 2914
		private new string ᜀ;

		// Token: 0x04000B63 RID: 2915
		private bool[] \u25D9\u00A4\u007F\u0098;

		// Token: 0x04000B64 RID: 2916
		private new string ᜁ;
	}
}
