using System;
using System.Xml;
using Spire.Pdf.Actions;
using Spire.Pdf.Xmp;

// Token: 0x02000506 RID: 1286
internal class spr\u1CD0 : XmpType
{
	// Token: 0x06002284 RID: 8836 RVA: 0x001AA52C File Offset: 0x001A952C
	public string ᜆ()
	{
		if (base.XmlData != null)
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
			return base.XmlData.InnerXml;
		}
		return string.Empty;
	}

	// Token: 0x06002285 RID: 8837 RVA: 0x001AA584 File Offset: 0x001A9584
	public void ᜀ(string A_0)
	{
		int num = 3;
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
				break;
			}
			throw new ArgumentNullException(PdfNamedAction.b("힀\ue282\ue984\uf286\uec88", num));
		}
		spr\u1DE0.ᜀ(base.XmlData, A_0);
	}

	// Token: 0x06002286 RID: 8838 RVA: 0x001AA5F0 File Offset: 0x001A95F0
	internal spr\u1CD0(XmpMetadata A_0, XmlNode A_1, string A_2, string A_3, string A_4)
		: base(A_0, A_1, A_2, A_3, A_4)
	{
	}

	// Token: 0x06002287 RID: 8839 RVA: 0x001AA60C File Offset: 0x001A960C
	protected internal void ᜀ(bool A_0)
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
		spr\u1DE0.ᜀ(base.XmlData, A_0);
	}

	// Token: 0x06002288 RID: 8840 RVA: 0x001AA654 File Offset: 0x001A9654
	protected internal bool ᜀ()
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
		return spr\u1DE0.ᜄ(this.ᜆ());
	}

	// Token: 0x06002289 RID: 8841 RVA: 0x001AA69C File Offset: 0x001A969C
	protected internal void ᜀ(float A_0)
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
		spr\u1DE0.ᜀ(base.XmlData, A_0);
	}

	// Token: 0x0600228A RID: 8842 RVA: 0x001AA6E4 File Offset: 0x001A96E4
	protected internal float ᜅ()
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
		return spr\u1DE0.ᜃ(this.ᜆ());
	}

	// Token: 0x0600228B RID: 8843 RVA: 0x001AA72C File Offset: 0x001A972C
	protected internal void ᜀ(int A_0)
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
		spr\u1DE0.ᜀ(base.XmlData, A_0);
	}

	// Token: 0x0600228C RID: 8844 RVA: 0x001AA774 File Offset: 0x001A9774
	protected internal int ᜁ()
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
		return spr\u1DE0.ᜂ(this.ᜆ());
	}

	// Token: 0x0600228D RID: 8845 RVA: 0x001AA7BC File Offset: 0x001A97BC
	protected internal void ᜀ(Uri A_0)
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
		spr\u1DE0.ᜀ(base.XmlData, A_0);
	}

	// Token: 0x0600228E RID: 8846 RVA: 0x001AA804 File Offset: 0x001A9804
	protected internal Uri ᜃ()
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
		return spr\u1DE0.ᜁ(this.ᜆ());
	}

	// Token: 0x0600228F RID: 8847 RVA: 0x001AA84C File Offset: 0x001A984C
	protected internal void ᜀ(DateTime A_0)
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
		spr\u1DE0.ᜀ(base.XmlData, A_0);
	}

	// Token: 0x06002290 RID: 8848 RVA: 0x001AA894 File Offset: 0x001A9894
	protected internal DateTime ᜂ()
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
		return spr\u1DE0.ᜀ(this.ᜆ());
	}

	// Token: 0x06002291 RID: 8849 RVA: 0x001AA8DC File Offset: 0x001A98DC
	protected virtual void ᜄ()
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
		XmlElement xmlElement = base.Xmp.ᜀ(base.EntityPrefix, base.EntityName, base.EntityNamespaceURI);
		base.EntityParent.AppendChild(xmlElement);
	}
}
