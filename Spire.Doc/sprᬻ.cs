using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Xml;
using Spire.CompoundFile.Doc;

// Token: 0x02000212 RID: 530
internal class spr\u1B3B
{
	// Token: 0x06001907 RID: 6407 RVA: 0x00186248 File Offset: 0x00185248
	public bool ᜀ(XmlWriter A_0, string A_1, object A_2)
	{
		for (;;)
		{
			this.ᜁ = A_0;
			int num = 8;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00CE;
				case 1:
					goto IL_008A;
				case 2:
					this.ᜀ(A_1, A_2 as Matrix);
					num = 0;
					continue;
				case 3:
					if (true)
					{
					}
					this.ᜀ(A_1, (Font)A_2);
					num = 4;
					continue;
				case 4:
					goto IL_006D;
				case 5:
					if (A_2 is Font)
					{
						num = 3;
						continue;
					}
					return false;
				case 6:
					if (A_2 is Color)
					{
						num = 7;
						continue;
					}
					num = 5;
					continue;
				case 7:
					this.ᜀ(A_1, (Color)A_2);
					num = 1;
					continue;
				case 8:
					if (A_2 is Matrix)
					{
						num = 2;
						continue;
					}
					goto IL_00CE;
				}
				break;
				IL_00CE:
				num = 6;
			}
		}
		IL_006D:
		return true;
		IL_008A:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return false;
		default:
			if (false)
			{
			}
			break;
		}
		return true;
	}

	// Token: 0x06001908 RID: 6408 RVA: 0x00186368 File Offset: 0x00185368
	public object ᜀ(XmlReader A_0, Type A_1)
	{
		for (;;)
		{
			this.ᜀ = A_0;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_1.Equals(typeof(Matrix)))
					{
						num = 1;
						continue;
					}
					num = 5;
					continue;
				case 1:
					goto IL_0051;
				case 2:
					goto IL_0096;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						if (A_1.Equals(typeof(Font)))
						{
							num = 7;
							continue;
						}
						goto IL_011D;
					}
					break;
				case 4:
					goto IL_00C0;
				case 5:
					if (A_1.Equals(typeof(Color)))
					{
						num = 4;
						continue;
					}
					if (true)
					{
					}
					num = 6;
					continue;
				case 6:
					if (A_1.Equals(typeof(Color)))
					{
						num = 2;
						continue;
					}
					num = 3;
					continue;
				case 7:
					goto IL_0114;
				}
				break;
			}
		}
		IL_0051:
		return this.ᜀ();
		IL_0096:
		return this.ᜁ();
		IL_00C0:
		return this.ᜀ();
		IL_0114:
		return this.ᜂ();
		IL_011D:
		return null;
	}

	// Token: 0x06001909 RID: 6409 RVA: 0x00186494 File Offset: 0x00185494
	private void ᜀ(string A_0, Matrix A_1)
	{
		int num = 17;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				if (A_0.Length == 0)
				{
					num2 = 3;
					continue;
				}
				num2 = 5;
				continue;
			case 1:
				goto IL_0046;
			case 3:
				goto IL_00E1;
			case 4:
				goto IL_005E;
			case 5:
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				goto IL_00E3;
			}
			if (A_0 == null)
			{
				num2 = 1;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_0046:
		goto IL_0090;
		IL_005E:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0090:
			throw new ArgumentNullException(ClipboardData.b("\u1976ᡸᙺ\u187c", num));
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(ClipboardData.b("\u1a76ᡸ\u0f7a\u0f7cᙾ呂", num));
		}
		IL_00E1:
		throw new ArgumentException(ClipboardData.b("\u1976ᡸᙺ\u187c彾검ꎂ\uf684\uf386ﮈ\ue28a\ue38c\ue88e놐\uf092\uf494練릘\uf59a\uf29c\ueb9e膠솢삤螦첨욪\uddac\udbae좰", num));
		IL_00E3:
		this.ᜁ.WriteStartElement(A_0);
		float[] elements = A_1.Elements;
		this.ᜁ.WriteAttributeString(ClipboardData.b("\u1a76䡸䩺", num), XmlConvert.ToString(elements[0]));
		this.ᜁ.WriteAttributeString(ClipboardData.b("\u1a76䡸䥺", num), XmlConvert.ToString(elements[1]));
		this.ᜁ.WriteAttributeString(ClipboardData.b("\u1a76䭸䩺", num), XmlConvert.ToString(elements[2]));
		this.ᜁ.WriteAttributeString(ClipboardData.b("\u1a76䭸䥺", num), XmlConvert.ToString(elements[3]));
		this.ᜁ.WriteAttributeString(ClipboardData.b("፶䡸", num), XmlConvert.ToString(elements[4]));
		this.ᜁ.WriteAttributeString(ClipboardData.b("፶䭸", num), XmlConvert.ToString(elements[5]));
		this.ᜁ.WriteEndElement();
	}

	// Token: 0x0600190A RID: 6410 RVA: 0x00186668 File Offset: 0x00185668
	private void ᜀ(string A_0, Color A_1)
	{
		int num = 7;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		this.ᜁ.WriteStartElement(A_0);
		this.ᜁ.WriteAttributeString(ClipboardData.b("ᥬ᙮Űᙲ", num), ClipboardData.b("\u2e6cnᵰᱲݴ", num));
		this.ᜁ.WriteAttributeString(ClipboardData.b("౬ᵮᙰᅲ", num), XmlConvert.ToString(A_1.ToArgb()));
		this.ᜁ.WriteEndElement();
	}

	// Token: 0x0600190B RID: 6411 RVA: 0x00186710 File Offset: 0x00185710
	private void ᜀ(string A_0, Font A_1)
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
		this.ᜁ.WriteStartElement(A_0);
		this.ᜁ.WriteAttributeString(ClipboardData.b("հੲմቶ", num), ClipboardData.b("㝰ᱲ᭴Ͷ", num));
		this.ᜁ.WriteAttributeString(ClipboardData.b("ᝰᱲ᭴Ͷ㝸\u1a7aၼ\u1a7e", num), A_1.Name);
		this.ᜁ.WriteAttributeString(ClipboardData.b("ɰ\u1a72\u0f74ቶ", num), A_1.SizeInPoints.ToString());
		this.ᜁ.WriteEndElement();
	}

	// Token: 0x0600190C RID: 6412 RVA: 0x001867D8 File Offset: 0x001857D8
	private Font ᜂ()
	{
		int num = 14;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		string attribute = this.ᜀ.GetAttribute(ClipboardData.b("ታ\u1975ᙷ\u0e79㉻ώ\ued7f\ue781", num));
		string attribute2 = this.ᜀ.GetAttribute(ClipboardData.b("ݳήɷό", num));
		this.ᜀ.GetAttribute(ClipboardData.b("ݳɵŷᙹ\u197b", num));
		this.ᜀ.Read();
		return spr\u215C.ᜀ(attribute, (float)int.Parse(attribute2));
	}

	// Token: 0x0600190D RID: 6413 RVA: 0x00186884 File Offset: 0x00185884
	private Color ᜁ()
	{
		int num = 14;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		string attribute = this.ᜀ.GetAttribute(ClipboardData.b("ᕳѵί\u1879", num));
		this.ᜀ.Read();
		return Color.FromArgb(int.Parse(attribute));
	}

	// Token: 0x0600190E RID: 6414 RVA: 0x001868FC File Offset: 0x001858FC
	private Matrix ᜀ()
	{
		int num = 12;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		string text = this.ᜀ.GetAttribute(ClipboardData.b("ά䕳䝵", num));
		float num2 = XmlConvert.ToSingle(text);
		text = this.ᜀ.GetAttribute(ClipboardData.b("ά䕳䑵", num));
		float num3 = XmlConvert.ToSingle(text);
		text = this.ᜀ.GetAttribute(ClipboardData.b("ά䙳䝵", num));
		float num4 = XmlConvert.ToSingle(text);
		text = this.ᜀ.GetAttribute(ClipboardData.b("ά䙳䑵", num));
		float num5 = XmlConvert.ToSingle(text);
		text = this.ᜀ.GetAttribute(ClipboardData.b("ᙱ䕳", num));
		float num6 = XmlConvert.ToSingle(text);
		text = this.ᜀ.GetAttribute(ClipboardData.b("ᙱ䙳", num));
		float num7 = XmlConvert.ToSingle(text);
		Matrix matrix = new Matrix(num2, num3, num4, num5, num6, num7);
		this.ᜀ.Read();
		return matrix;
	}

	// Token: 0x04001CD6 RID: 7382
	private XmlReader ᜀ;

	// Token: 0x04001CD7 RID: 7383
	private XmlWriter ᜁ;
}
