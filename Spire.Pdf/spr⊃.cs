using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Spire.Pdf;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Font;
using Spire.Pdf.General.Render.PdfElement;

// Token: 0x02000637 RID: 1591
internal class spr\u2283
{
	// Token: 0x06002D9E RID: 11678 RVA: 0x00234868 File Offset: 0x00233868
	public spr\u2283()
	{
	}

	// Token: 0x06002D9F RID: 11679 RVA: 0x002348B8 File Offset: 0x002338B8
	public spr\u2283(PdfPageBase A_0, spr\u23E2 A_1)
	{
		this.ᜐ = A_0;
		this.ᜑ = A_0.GetResources();
		this.ᜇ = A_1 as spr\u1C3E;
		try
		{
			this.\u1712 = PDFFontViewer.ᜀ(this.ᜇ, this.ᜑ);
			goto IL_0061;
		}
		catch
		{
			goto IL_0061;
		}
		goto IL_0099;
		IL_0061:
		this.ᜊ = this.\u1712 != null;
		if (this.ᜊ)
		{
			return;
		}
		IL_0099:
		this.\u1714();
		this.\u171E = false;
	}

	// Token: 0x06002DA0 RID: 11680 RVA: 0x00234980 File Offset: 0x00233980
	internal PdfPageBase ᜉ()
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
		return this.ᜐ;
	}

	// Token: 0x06002DA1 RID: 11681 RVA: 0x002349C4 File Offset: 0x002339C4
	internal bool ᜌ()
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
		return this.\u1712 is Type0Font;
	}

	// Token: 0x06002DA2 RID: 11682 RVA: 0x00234A10 File Offset: 0x00233A10
	internal bool ᜍ()
	{
		int num = 11;
		int num2 = 7;
		string text;
		for (;;)
		{
			spr\u23E2 spr_u23E;
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				if (spr_u23E != null)
				{
					num2 = 3;
					continue;
				}
				return false;
			case 1:
				goto IL_0091;
			case 2:
				if (text == null)
				{
					num2 = 5;
					continue;
				}
				goto IL_00F2;
			case 3:
				goto IL_00EE;
			case 4:
				return false;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00EE;
				default:
					goto IL_00AB;
				}
				break;
			case 6:
				if (!(spr_u23E is spr\u2017))
				{
					num2 = 1;
					continue;
				}
				text = (spr_u23E as spr\u2017).ᜅ();
				num2 = 2;
				continue;
			}
			if (this.ᜇ == null)
			{
				num2 = 4;
				continue;
			}
			spr_u23E = PDFFontViewer.ᜁ(this.ᜇ, PdfNamedAction.b("첈\ue58a\uee8c\ue08e\uf590朗ﮔ\uf096", num));
			num2 = 0;
			continue;
			IL_00EE:
			num2 = 6;
		}
		return false;
		IL_0091:
		return false;
		IL_00AB:
		if (false)
		{
		}
		return false;
		IL_00F2:
		return text.EndsWith(PdfNamedAction.b("\udf88", num));
	}

	// Token: 0x06002DA3 RID: 11683 RVA: 0x00234B24 File Offset: 0x00233B24
	public Font ᜁ(float A_0)
	{
		int num = 14;
		int num2 = 0;
		for (;;)
		{
			string text;
			int num3;
			switch (num2)
			{
			case 1:
				goto IL_0085;
			case 2:
				goto IL_0167;
			case 3:
				goto IL_01A4;
			case 4:
				goto IL_020D;
			case 5:
				if (!spr\u2283.ᜌ.ContainsValue(text))
				{
					num2 = 16;
					continue;
				}
				this.ᜎ.Add(A_0, new Font(text, A_0, this.ᜋ()));
				num2 = 3;
				continue;
			case 6:
				this.ᜎ.Add(A_0, this.ᜀ(A_0));
				if (true)
				{
				}
				num2 = 10;
				continue;
			case 7:
				goto IL_0101;
			case 8:
				this.ᜂ();
				num2 = 15;
				continue;
			case 9:
				this.ᜎ = new Dictionary<float, Font>();
				num2 = 18;
				continue;
			case 10:
				goto IL_026D;
			case 11:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					text = text.Substring(0, num3);
					break;
				}
				num2 = 1;
				continue;
			case 12:
				text = text.Substring(0, num3);
				num2 = 7;
				continue;
			case 13:
				if (this.ᜎ.ContainsKey(A_0))
				{
					num2 = 2;
					continue;
				}
				num2 = 20;
				continue;
			case 14:
				if (num3 >= 0)
				{
					num2 = 11;
					continue;
				}
				goto IL_0085;
			case 15:
				goto IL_00B9;
			case 16:
				this.ᜎ.Add(A_0, new Font(this.ᜌ(text), A_0, this.ᜋ()));
				num2 = 4;
				continue;
			case 17:
				if (spr\u2283.ᜌ == null)
				{
					num2 = 8;
					continue;
				}
				goto IL_00B9;
			case 18:
				goto IL_0143;
			case 19:
				if (num3 >= 0)
				{
					num2 = 12;
					continue;
				}
				goto IL_0101;
			case 20:
				if (this.\u1713())
				{
					num2 = 6;
					continue;
				}
				num2 = 17;
				continue;
			}
			if (this.ᜎ == null)
			{
				num2 = 9;
				continue;
			}
			goto IL_0143;
			IL_0085:
			num3 = text.IndexOf(PdfNamedAction.b("ꂋ", num));
			num2 = 19;
			continue;
			IL_00B9:
			text = this.ᜇ();
			num3 = text.IndexOf(PdfNamedAction.b("ꆋ", num));
			num2 = 14;
			continue;
			IL_0101:
			text = text.Replace(PdfNamedAction.b("솋\uda8d", num), "");
			num2 = 5;
			continue;
			IL_0143:
			num2 = 13;
		}
		IL_0167:
		return this.ᜎ[A_0];
		IL_01A4:
		IL_020D:
		IL_026D:
		return this.ᜎ[A_0];
	}

	// Token: 0x06002DA4 RID: 11684 RVA: 0x00234DFC File Offset: 0x00233DFC
	public bool ᜐ()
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
		return this.\u171E;
	}

	// Token: 0x06002DA5 RID: 11685 RVA: 0x00234E40 File Offset: 0x00233E40
	public void ᜁ(bool A_0)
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
		this.\u171E = A_0;
	}

	// Token: 0x06002DA6 RID: 11686 RVA: 0x00234E84 File Offset: 0x00233E84
	public float ᜀ(char A_0)
	{
		int num;
		for (;;)
		{
			num = (int)(A_0 & 'ÿ') - this.\u171C;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.\u171A != null)
					{
						num2 = 7;
						continue;
					}
					goto IL_00C8;
				case 1:
					goto IL_0088;
				case 2:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00BB;
					default:
						if (false)
						{
						}
						num2 = 5;
						continue;
					}
					break;
				case 3:
					if (num >= 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_0088;
				case 4:
					num2 = 6;
					continue;
				case 5:
					if (this.\u171B != null)
					{
						goto IL_00BB;
					}
					goto IL_0088;
				case 6:
					if (num >= this.\u171B.Length)
					{
						num2 = 1;
						continue;
					}
					goto IL_00F1;
				case 7:
					goto IL_00A6;
				}
				break;
				IL_0088:
				num2 = 0;
				continue;
				IL_00BB:
				num2 = 4;
			}
		}
		IL_00A6:
		return (float)this.\u171A.MissingWidth;
		IL_00C8:
		return -1f;
		IL_00F1:
		return this.\u171B[num];
	}

	// Token: 0x06002DA7 RID: 11687 RVA: 0x00234F8C File Offset: 0x00233F8C
	public string ᜌ(string A_0)
	{
		int num = 15;
		string text;
		for (;;)
		{
			int num2;
			int flags;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0072:
				text = PdfNamedAction.b("캌\ue08e\ue490\ue192ﲔ\uf296\ueb98", num);
				num2 = 1;
				break;
			default:
				if (false)
				{
				}
				text = null;
				this.\u1714();
				flags = this.\u171A.Flags;
				num2 = 4;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0072;
				case 1:
					return text;
				case 2:
					text = PdfNamedAction.b("\ud98c\ue68eﲐ\uf692\ue694랖힘ﺚ\uea9c뾞\uf3a0첢좤욦잨", num);
					num2 = 3;
					continue;
				case 3:
					return text;
				case 4:
					if ((flags & 1) != 0)
					{
						num2 = 0;
						continue;
					}
					num2 = 6;
					continue;
				case 5:
					return text;
				case 6:
					if (true)
					{
					}
					if ((flags & 2) != 0)
					{
						num2 = 2;
						continue;
					}
					text = PdfNamedAction.b("첌ﶎ\uf890\uf292璉", num);
					num2 = 5;
					continue;
				}
				break;
			}
		}
		return text;
	}

	// Token: 0x06002DA8 RID: 11688 RVA: 0x00235090 File Offset: 0x00234090
	public void \u1714()
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			spr\u23E2 spr_u23E2;
			string text;
			for (;;)
			{
				spr\u1C3E spr_u1C3E = this.ᜇ;
				spr\u23E2 spr_u23E = PDFFontViewer.ᜁ(spr_u1C3E, PdfNamedAction.b("쾌\uee8e\ue290\uf692펔\uf896\uf798\uef9a", num));
				spr_u23E2 = PDFFontViewer.ᜁ(spr_u1C3E, PdfNamedAction.b("쮌\ue08eﾐ\ue792톔\uf296\uea98\uf89a\uef9c\uf69e토힢쪤햦", num));
				spr\u23E2 spr_u23E3 = PDFFontViewer.ᜁ(spr_u1C3E, PdfNamedAction.b("쮌\ue68e\ue390\ue092\ue194풖\uf198漢\uef9c", num));
				spr\u23E2 spr_u23E4 = PDFFontViewer.ᜁ(spr_u1C3E, PdfNamedAction.b("소\uee8e\ue290\ue792횔ﾖ\uf898\ue99a", num));
				spr\u23E2 spr_u23E5 = PDFFontViewer.ᜁ(spr_u1C3E, PdfNamedAction.b("\uda8c\ue68e\uf590\ue792ﶔ\ue496", num));
				int num2 = 22;
				for (;;)
				{
					spr\u2077 spr_u;
					switch (num2)
					{
					case 0:
						text = (spr_u23E as spr\u2017).ᜅ();
						num2 = 14;
						continue;
					case 1:
					{
						int num3;
						if (num3 >= spr_u.ᜈ())
						{
							num2 = 5;
							continue;
						}
						this.\u171B[num3] = (spr_u.ᜂ(num3) as spr\u22BC).ᜂ() / 1000f;
						num3++;
						num2 = 3;
						continue;
					}
					case 2:
						text = (spr_u23E as spr\u2017).ᜅ();
						num2 = 15;
						continue;
					case 3:
						goto IL_0135;
					case 4:
						goto IL_01A5;
					case 5:
						goto IL_01D9;
					case 6:
						this.\u171C = (spr_u23E3 as spr\u22BC).ᜀ();
						if (true)
						{
						}
						num2 = 11;
						continue;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0112;
						default:
							if (false)
							{
							}
							if (spr_u23E2 != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_036A;
						}
						break;
					case 8:
						goto IL_0294;
					case 9:
						if (spr_u23E3 != null)
						{
							num2 = 6;
							continue;
						}
						goto IL_022F;
					case 10:
					{
						this.\u171B = new float[spr_u.ᜈ()];
						int num3 = 0;
						num2 = 13;
						continue;
					}
					case 11:
						goto IL_022F;
					case 12:
						goto IL_030D;
					case 13:
						goto IL_0135;
					case 14:
						goto IL_025A;
					case 15:
						goto IL_025A;
					case 16:
						goto IL_0112;
					case 17:
						if (spr_u23E != null)
						{
							num2 = 2;
							continue;
						}
						spr_u23E = PDFFontViewer.ᜁ(spr_u1C3E, PdfNamedAction.b("쎌\uee8eﲐ\uf692", num));
						num2 = 18;
						continue;
					case 18:
						if (spr_u23E != null)
						{
							num2 = 0;
							continue;
						}
						goto IL_025A;
					case 19:
						if (spr_u != null)
						{
							num2 = 10;
							continue;
						}
						goto IL_01D9;
					case 20:
						this.\u171D = (spr_u23E4 as spr\u22BC).ᜀ();
						num2 = 12;
						continue;
					case 21:
						if (spr_u23E4 != null)
						{
							num2 = 20;
							continue;
						}
						goto IL_030D;
					case 22:
						if (spr_u23E5 is spr\u1736)
						{
							num2 = 16;
							continue;
						}
						goto IL_01A5;
					}
					break;
					IL_0112:
					spr_u23E5 = (spr_u23E5 as spr\u1736).ᜅ();
					num2 = 4;
					continue;
					IL_0135:
					num2 = 1;
					continue;
					IL_01A5:
					spr_u = spr_u23E5 as spr\u2077;
					text = string.Empty;
					this.\u171E = true;
					num2 = 9;
					continue;
					IL_01D9:
					num2 = 17;
					continue;
					IL_022F:
					num2 = 21;
					continue;
					IL_025A:
					num2 = 7;
					continue;
					IL_030D:
					num2 = 19;
				}
			}
			IL_0294:
			this.\u171A = new PDFFontDescriptor(spr_u23E2);
			return;
			IL_036A:
			this.\u171A = new PDFFontDescriptor(text);
			return;
		}
		}
	}

	// Token: 0x06002DA9 RID: 11689 RVA: 0x00235414 File Offset: 0x00234414
	private Font ᜀ(float A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				byte[] array = null;
				int num = 14;
				for (;;)
				{
					sprᜠ sprᜠ;
					switch (num)
					{
					case 0:
						array = this.ᜀ(array);
						num = 12;
						continue;
					case 1:
						goto IL_03C8;
					case 2:
						if (sprᜠ.ᜍ().ᜌ() != null)
						{
							num = 7;
							continue;
						}
						goto IL_026F;
					case 3:
						if (this.\u1716 is sprᜠ)
						{
							num = 20;
							continue;
						}
						goto IL_03C8;
					case 4:
						goto IL_0500;
					case 5:
						goto IL_026F;
					case 6:
						num = 18;
						continue;
					case 7:
					{
						this.\u1717.ᜍ().ᜀ(new sprᦗ(this.\u1717.ᜍ()));
						byte[] array2;
						uint num2;
						uint num3;
						sprᜠ.ᜍ().ᜌ().ᜀ(out array2, out num2, out num3);
						this.\u1717.ᜍ().ᜌ().ᜂ = array2;
						num = 5;
						continue;
					}
					case 8:
					{
						this.\u1717.ᜍ().ᜀ(new sprἑ(this.\u1717.ᜍ()));
						byte[] array2;
						uint num2;
						uint num3;
						sprᜠ.ᜍ().ᜉ().ᜀ(out array2, out num2, out num3);
						this.\u1717.ᜍ().ᜉ().ᜂ = array2;
						num = 4;
						continue;
					}
					case 9:
						goto IL_022A;
					case 10:
						if (array == null)
						{
							num = 0;
							continue;
						}
						goto IL_029C;
					case 11:
						this.\u1716 = this.\u1712.GetRenderTTFont();
						if (true)
						{
						}
						num = 22;
						continue;
					case 12:
						goto IL_029C;
					case 13:
						goto IL_02DD;
					case 14:
						if (this.\u1715.Families.Length == 0)
						{
							num = 11;
							continue;
						}
						goto IL_0557;
					case 15:
						if (sprᜠ.ᜍ().ᜉ() != null)
						{
							num = 8;
							continue;
						}
						goto IL_0500;
					case 16:
						if (sprᜠ.ᜍ().ᜇ() != null)
						{
							num = 21;
							continue;
						}
						goto IL_03C8;
					case 17:
					{
						this.\u1717.ᜍ().ᜀ(new sprᢙ(this.\u1717.ᜍ()));
						byte[] array2;
						uint num2;
						uint num3;
						sprᜠ.ᜍ().ᜍ().ᜀ(out array2, out num2, out num3);
						this.\u1717.ᜍ().ᜍ().ᜂ = array2;
						num = 19;
						continue;
					}
					case 18:
						if (this.\u1716 != null)
						{
							num = 23;
							continue;
						}
						goto IL_022A;
					case 19:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A9;
						default:
							if (false)
							{
							}
							goto IL_052A;
						}
						break;
					case 20:
						sprᜠ = this.\u1716 as sprᜠ;
						this.\u1717.ᜀ(sprᜠ.ᜍ().ᜁ().ᜥ());
						num = 15;
						continue;
					case 21:
						goto IL_00A9;
					case 22:
						if (this.\u1717 == null)
						{
							num = 6;
							continue;
						}
						goto IL_022A;
					case 23:
						this.\u1717 = new sprᜠ();
						num = 3;
						continue;
					case 24:
						if (sprᜠ.ᜍ().ᜍ() != null)
						{
							num = 17;
							continue;
						}
						goto IL_052A;
					}
					break;
					IL_00A9:
					this.\u1717.ᜍ().ᜇ().ᜄ(sprᜠ.ᜍ().ᜇ().ᜈ());
					this.\u1717.ᜍ().ᜇ().ᜁ(sprᜠ.ᜍ().ᜇ().ᜌ());
					this.\u1717.ᜍ().ᜇ().ᜃ(sprᜠ.ᜍ().ᜇ().ᜍ());
					this.\u1717.ᜍ().ᜇ().ᜇ(sprᜠ.ᜍ().ᜇ().ᜉ());
					this.\u1717.ᜍ().ᜇ().ᜆ(sprᜠ.ᜍ().ᜇ().ᜅ());
					this.\u1717.ᜍ().ᜇ().ᜅ(sprᜠ.ᜍ().ᜇ().ᜆ());
					num = 1;
					continue;
					IL_022A:
					num = 10;
					continue;
					IL_026F:
					num = 16;
					continue;
					IL_029C:
					this.ᜁ(array);
					spr\u1ABE.ᜁ().ᜀ(this.ᜑ().Key, this.ᜑ().Value, this.\u1717);
					num = 13;
					continue;
					IL_03C8:
					this.\u1717.ᜏ().ᜀ(this.\u1716.ᜊ().ᜃ());
					this.\u1717.ᜏ().ᜁ(this.\u1716.ᜊ().ᜆ());
					this.\u1717.ᜏ().ᜀ(this.\u1716.ᜊ().ᜄ());
					this.\u1717.ᜄ(this.ᜑ().Value);
					array = this.ᜀ(array);
					num = 9;
					continue;
					IL_0500:
					num = 24;
					continue;
					IL_052A:
					num = 2;
				}
			}
			IL_02DD:
			IL_0557:
			return new Font(this.\u1715.Families[this.\u1715.Families.Length - 1], A_0);
		}
	}

	// Token: 0x06002DAA RID: 11690 RVA: 0x0023599C File Offset: 0x0023499C
	internal void ᜊ()
	{
		switch (0)
		{
		default:
		{
			int num = 7;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					goto IL_0095;
				case 1:
					if (this.\u1717 == null)
					{
						num = 3;
						continue;
					}
					goto IL_043A;
				case 2:
				{
					this.\u1717.ᜍ().ᜀ(new sprᦗ(this.\u1717.ᜍ()));
					sprᜠ sprᜠ;
					byte[] array;
					uint num2;
					uint num3;
					sprᜠ.ᜍ().ᜌ().ᜀ(out array, out num2, out num3);
					this.\u1717.ᜍ().ᜌ().ᜂ = array;
					num = 14;
					continue;
				}
				case 3:
					num = 18;
					continue;
				case 4:
				{
					sprᜠ sprᜠ;
					if (sprᜠ.ᜍ().ᜉ() != null)
					{
						num = 17;
						continue;
					}
					goto IL_00BF;
				}
				case 5:
					if (this.\u1716 is sprᜠ)
					{
						num = 11;
						continue;
					}
					goto IL_043A;
				case 6:
					this.\u1716 = this.\u1712.GetRenderTTFont();
					num = 20;
					continue;
				case 8:
				{
					sprᜠ sprᜠ;
					if (sprᜠ.ᜍ().ᜌ() != null)
					{
						num = 2;
						continue;
					}
					goto IL_010E;
				}
				case 9:
				{
					sprᜠ sprᜠ;
					if (sprᜠ.ᜍ().ᜇ() != null)
					{
						num = 13;
						continue;
					}
					goto IL_043A;
				}
				case 10:
				{
					this.\u1717.ᜍ().ᜀ(new sprᢙ(this.\u1717.ᜍ()));
					sprᜠ sprᜠ;
					byte[] array;
					uint num2;
					uint num3;
					sprᜠ.ᜍ().ᜍ().ᜀ(out array, out num2, out num3);
					this.\u1717.ᜍ().ᜍ().ᜂ = array;
					num = 0;
					continue;
				}
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_03D7;
					default:
					{
						if (false)
						{
						}
						sprᜠ sprᜠ = this.\u1716 as sprᜠ;
						this.\u1717.ᜀ(sprᜠ.ᜍ().ᜁ().ᜥ());
						num = 4;
						continue;
					}
					}
					break;
				case 12:
				{
					sprᜠ sprᜠ;
					if (sprᜠ.ᜍ().ᜍ() != null)
					{
						num = 10;
						continue;
					}
					goto IL_0095;
				}
				case 13:
				{
					sprᜠ sprᜠ;
					this.\u1717.ᜍ().ᜇ().ᜄ(sprᜠ.ᜍ().ᜇ().ᜈ());
					this.\u1717.ᜍ().ᜇ().ᜁ(sprᜠ.ᜍ().ᜇ().ᜌ());
					this.\u1717.ᜍ().ᜇ().ᜃ(sprᜠ.ᜍ().ᜇ().ᜍ());
					this.\u1717.ᜍ().ᜇ().ᜇ(sprᜠ.ᜍ().ᜇ().ᜉ());
					this.\u1717.ᜍ().ᜇ().ᜆ(sprᜠ.ᜍ().ᜇ().ᜅ());
					this.\u1717.ᜍ().ᜇ().ᜅ(sprᜠ.ᜍ().ᜇ().ᜆ());
					num = 19;
					continue;
				}
				case 14:
					goto IL_010E;
				case 15:
					goto IL_03D7;
				case 16:
					this.\u1717 = new sprᜠ();
					num = 5;
					continue;
				case 17:
				{
					this.\u1717.ᜍ().ᜀ(new sprἑ(this.\u1717.ᜍ()));
					sprᜠ sprᜠ;
					byte[] array;
					uint num2;
					uint num3;
					sprᜠ.ᜍ().ᜉ().ᜀ(out array, out num2, out num3);
					this.\u1717.ᜍ().ᜉ().ᜂ = array;
					num = 15;
					continue;
				}
				case 18:
					if (this.\u1716 != null)
					{
						num = 16;
						continue;
					}
					goto IL_043A;
				case 19:
					goto IL_02A7;
				case 20:
					goto IL_013B;
				}
				if (this.\u1716 == null)
				{
					num = 6;
					continue;
				}
				goto IL_013B;
				IL_0095:
				num = 8;
				continue;
				IL_00BF:
				num = 12;
				continue;
				IL_03D7:
				goto IL_00BF;
				IL_010E:
				num = 9;
				continue;
				IL_013B:
				num = 1;
			}
			IL_02A7:
			IL_043A:
			this.\u1717.ᜏ().ᜀ(this.\u1716.ᜊ().ᜃ());
			this.\u1717.ᜏ().ᜁ(this.\u1716.ᜊ().ᜆ());
			this.\u1717.ᜏ().ᜀ(this.\u1716.ᜊ().ᜄ());
			this.\u1717.ᜄ(this.ᜑ().Value);
			spr\u1ABE.ᜁ().ᜀ(this.ᜑ().Key, this.ᜑ().Value, this.\u1717);
			return;
		}
		}
	}

	// Token: 0x06002DAB RID: 11691 RVA: 0x00235E8C File Offset: 0x00234E8C
	private void ᜁ(byte[] A_0)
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
		IntPtr intPtr = Marshal.AllocCoTaskMem(A_0.Length);
		Marshal.Copy(A_0, 0, intPtr, A_0.Length);
		this.\u1715.AddMemoryFont(intPtr, A_0.Length);
		Marshal.FreeCoTaskMem(intPtr);
	}

	// Token: 0x06002DAC RID: 11692 RVA: 0x00235EF0 File Offset: 0x00234EF0
	internal void ᜏ()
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
	}

	// Token: 0x06002DAD RID: 11693 RVA: 0x00235F2C File Offset: 0x00234F2C
	private byte[] ᜀ(byte[] A_0)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			sprᣒ sprᣒ = spr\u1ABE.ᜁ().ᜀ(PdfNamedAction.b("\uda8d憐ﾑ\uf193\ue595뢗풙鍊\ue99d肟\uf0a1쮣쮥즧쒩", num), FontStyle.Regular, string.Empty).\u171C();
			byte[] array = new byte[sprᣒ.ᜁ().Length];
			sprᣒ.ᜁ().Read(array, 0, array.Length);
			sprᜠ sprᜠ = (sprᜠ)spr\u20B9.ᜀ().ᜃ().ᜀ(spr\u25A2.ᜁ(), new spr\u1AD9(array));
			sprᜠ.ᜍ().ᜂ().ᜀ(this.ᜑ().Value);
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				spr\u19AE spr_u19AE = spr\u19AE.ᜀ(sprᜠ, memoryStream);
				spr_u19AE.ᜀ();
				memoryStream.Close();
				A_0 = memoryStream.ToArray();
			}
			finally
			{
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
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
							((IDisposable)memoryStream).Dispose();
							num2 = 2;
							continue;
						}
						break;
					case 2:
						goto IL_012E;
					}
					if (memoryStream == null)
					{
						break;
					}
					num2 = 1;
				}
				IL_012E:;
			}
			return A_0;
		}
		}
	}

	// Token: 0x06002DAE RID: 11694 RVA: 0x0023607C File Offset: 0x0023507C
	public double ᜁ(spr\u21BB A_0, spr\u1DFB A_1, string A_2, int A_3)
	{
		switch (0)
		{
		default:
		{
			float num;
			float num2;
			float num6;
			for (;;)
			{
				num = 0f;
				num2 = Math.Abs(A_1.ᜀ() / 100f);
				int num3 = 5;
				for (;;)
				{
					IEnumerator<PDFGlyph> enumerator;
					int num5;
					IList<PDFGlyph> list;
					switch (num3)
					{
					case 0:
						try
						{
							num3 = 3;
							for (;;)
							{
								switch (num3)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										num3 = 4;
										continue;
									}
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_01BF;
									default:
									{
										if (false)
										{
										}
										PDFGlyph pdfglyph = enumerator.Current;
										float num4 = pdfglyph.Advance.X;
										num4 *= A_1.ᜆ();
										num4 *= num2;
										num += num4;
										num3 = 2;
										continue;
									}
									}
									break;
								case 1:
									goto IL_01BF;
								case 4:
									num3 = 1;
									continue;
								}
								IL_0193:
								num3 = 0;
								continue;
								goto IL_0193;
							}
							IL_01BF:
							goto IL_00E6;
						}
						finally
						{
							num3 = 2;
							for (;;)
							{
								switch (num3)
								{
								case 0:
									goto IL_0201;
								case 1:
									enumerator.Dispose();
									num3 = 0;
									continue;
								}
								if (enumerator == null)
								{
									break;
								}
								num3 = 1;
							}
							IL_0201:;
						}
						goto Block_4;
					case 1:
						goto IL_0224;
					case 2:
						goto IL_0204;
					case 3:
						goto IL_0234;
					case 4:
						if (num5 >= A_2.Length)
						{
							num3 = 9;
							continue;
						}
						num6 = this.ᜀ(A_2[num5]);
						if (true)
						{
						}
						num3 = 7;
						continue;
					case 5:
						if (this.\u1712 == null)
						{
							num3 = 1;
							continue;
						}
						list = null;
						num3 = 2;
						continue;
					case 6:
						goto IL_0234;
					case 7:
						if (num6 < 0f)
						{
							num3 = 8;
							continue;
						}
						num += num6;
						num5++;
						num3 = 6;
						continue;
					case 8:
						goto IL_00E4;
					case 9:
						goto IL_0258;
					}
					break;
					Block_4:
					try
					{
						IL_0204:
						list = this.\u1712.GetGlyphs(this.ᜍ(A_2));
						goto IL_0076;
					}
					catch (ArgumentOutOfRangeException)
					{
						return (double)num;
					}
					goto IL_0224;
					IL_0076:
					enumerator = list.GetEnumerator();
					num3 = 0;
					continue;
					IL_0224:
					num5 = 0;
					num3 = 3;
					continue;
					IL_0234:
					num3 = 4;
				}
			}
			IL_00E4:
			return (double)num6;
			IL_00E6:
			return (double)num;
			IL_0258:
			num *= A_1.ᜆ();
			num *= num2;
			return (double)num;
		}
		}
	}

	// Token: 0x06002DAF RID: 11695 RVA: 0x00236304 File Offset: 0x00235304
	public List<float> ᜀ(spr\u21BB A_0, spr\u1DFB A_1, string A_2, int A_3)
	{
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			float num = Math.Abs(A_1.ᜀ() / 100f);
			List<float> list = new List<float>();
			IList<PDFGlyph> list2 = null;
			try
			{
				list2 = this.\u1712.GetGlyphs(this.ᜍ(A_2));
				goto IL_0032;
			}
			catch (ArgumentOutOfRangeException)
			{
				return list;
			}
			return list;
			IL_0032:
			IEnumerator<PDFGlyph> enumerator = list2.GetEnumerator();
			try
			{
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 1;
						continue;
					case 1:
						goto IL_0114;
					case 3:
					{
						if (!enumerator.MoveNext())
						{
							num2 = 0;
							continue;
						}
						PDFGlyph pdfglyph = enumerator.Current;
						float num3 = pdfglyph.Advance.X;
						num3 *= A_1.ᜆ();
						num3 *= num;
						list.Add(num3);
						num2 = 4;
						continue;
					}
					}
					IL_008E:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0114;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					goto IL_008E;
				}
				IL_0114:
				return list;
			}
			finally
			{
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_0156;
					case 2:
						enumerator.Dispose();
						num2 = 1;
						continue;
					}
					if (enumerator == null)
					{
						break;
					}
					num2 = 2;
				}
				IL_0156:;
			}
			List<float> list3;
			return list3;
		}
		}
	}

	// Token: 0x06002DB0 RID: 11696 RVA: 0x00236488 File Offset: 0x00235488
	public void ᜁ(string A_0, string A_1)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 67;
			for (;;)
			{
				sprᥲ sprᥲ2;
				sprᜠ sprᜠ;
				string text;
				CIDFontType2 cidfontType;
				int num4;
				sprᠩ sprᠩ;
				switch (num2)
				{
				case 0:
					num2 = 27;
					continue;
				case 1:
					goto IL_046F;
				case 2:
					num2 = 20;
					continue;
				case 3:
					goto IL_02DC;
				case 4:
					goto IL_0AFF;
				case 5:
				{
					sprᥲ sprᥲ;
					if (!sprᥲ.ᜁ(sprᥲ, spr\u20B8.ᜀ))
					{
						num2 = 94;
						continue;
					}
					goto IL_0959;
				}
				case 6:
					num2 = 5;
					continue;
				case 7:
					goto IL_0384;
				case 8:
					return;
				case 9:
					goto IL_036F;
				case 10:
					if (sprᥲ.ᜁ(sprᥲ2, spr\u17B4.ᜁ))
					{
						num2 = 3;
						continue;
					}
					goto IL_01ED;
				case 11:
					num2 = 47;
					continue;
				case 12:
					goto IL_01ED;
				case 13:
					if (this.\u1712.Subtype == PdfNamedAction.b("\udc87\uf389ﲋ\ueb8dꂏ", num))
					{
						num2 = 46;
						continue;
					}
					goto IL_026C;
				case 14:
					if (sprᜠ == null)
					{
						num2 = 8;
						continue;
					}
					text = string.Empty;
					num2 = 13;
					continue;
				case 15:
					if (!(this.\u1716 is Type1Font))
					{
						num2 = 55;
						continue;
					}
					goto IL_06FE;
				case 16:
					if (cidfontType != null)
					{
						num2 = 87;
						continue;
					}
					goto IL_0609;
				case 17:
					if (this.\u1712 is TTFFont)
					{
						num2 = 53;
						continue;
					}
					goto IL_03CD;
				case 18:
					num2 = 37;
					continue;
				case 19:
					num2 = 10;
					continue;
				case 20:
					if (sprᥲ.ᜁ(sprᥲ2, spr\u17B4.ᜁ))
					{
						num2 = 49;
						continue;
					}
					goto IL_087F;
				case 21:
					goto IL_036F;
				case 22:
					if (!sprᥲ.ᜁ(sprᥲ2, null))
					{
						num2 = 60;
						continue;
					}
					goto IL_082C;
				case 23:
					goto IL_08D5;
				case 24:
					if (sprᥲ.ᜁ(sprᥲ2, spr\u17B4.ᜁ))
					{
						num2 = 26;
						continue;
					}
					goto IL_09E1;
				case 25:
					goto IL_0AFF;
				case 26:
					goto IL_01C4;
				case 27:
					if (sprᥲ.ᜁ(sprᥲ2, spr\u17B4.ᜁ))
					{
						num2 = 39;
						continue;
					}
					goto IL_0727;
				case 28:
					num2 = 45;
					continue;
				case 29:
					num2 = 54;
					continue;
				case 30:
				{
					int num3 = (this.\u1712 as Type1CFont).ᜀ(A_1[num4]);
					sprᥲ2 = new spr\u20B8(num3);
					num2 = 23;
					continue;
				}
				case 31:
					this.\u1718.Add(A_0[num4]);
					sprᥲ2 = new spr\u20B8(0);
					num2 = 17;
					continue;
				case 32:
					this.\u1718 = new List<char>();
					num2 = 41;
					continue;
				case 33:
					if (!sprᥲ.ᜁ(sprᥲ2, null))
					{
						num2 = 18;
						continue;
					}
					goto IL_046F;
				case 34:
					if (this.\u1712.Encoding != null)
					{
						num2 = 66;
						continue;
					}
					goto IL_026C;
				case 35:
					if (num4 >= A_0.Length)
					{
						num2 = 61;
						continue;
					}
					num2 = 48;
					continue;
				case 36:
					goto IL_0727;
				case 37:
					if (!sprᥲ.ᜁ(sprᥲ2, spr\u20B8.ᜀ))
					{
						num2 = 28;
						continue;
					}
					goto IL_046F;
				case 38:
					if (!sprᥲ.ᜁ(sprᥲ2, spr\u20B8.ᜀ))
					{
						num2 = 84;
						continue;
					}
					goto IL_01C4;
				case 39:
					goto IL_082C;
				case 40:
				{
					sprᥲ sprᥲ = sprᜠ.ᜆ().ᜀ(A_0[num4]);
					num2 = 51;
					continue;
				}
				case 41:
					goto IL_06B2;
				case 42:
					if (sprᥲ.ᜁ(sprᥲ2, spr\u17B4.ᜁ))
					{
						num2 = 7;
						continue;
					}
					goto IL_08D5;
				case 43:
					num2 = 62;
					continue;
				case 44:
					if (!sprᥲ.ᜁ(sprᥲ2, null))
					{
						num2 = 11;
						continue;
					}
					goto IL_0384;
				case 45:
					if (sprᥲ.ᜁ(sprᥲ2, spr\u17B4.ᜁ))
					{
						num2 = 1;
						continue;
					}
					goto IL_0727;
				case 46:
					num2 = 34;
					continue;
				case 47:
					if (!sprᥲ.ᜁ(sprᥲ2, spr\u20B8.ᜀ))
					{
						num2 = 91;
						continue;
					}
					goto IL_0384;
				case 48:
					if (this.\u1718.IndexOf(A_0[num4]) < 0)
					{
						num2 = 31;
						continue;
					}
					goto IL_036F;
				case 49:
					goto IL_04D9;
				case 50:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0839;
					default:
						if (false)
						{
						}
						if (this.\u1712.Subtype == PdfNamedAction.b("\udc87\uf389ﲋ\ueb8dꂏ", num))
						{
							num2 = 65;
							continue;
						}
						goto IL_0727;
					}
					break;
				case 51:
				{
					sprᥲ sprᥲ;
					if (!sprᥲ.ᜁ(sprᥲ, null))
					{
						num2 = 6;
						continue;
					}
					goto IL_0959;
				}
				case 52:
					num2 = 93;
					continue;
				case 53:
				{
					int num5 = (this.\u1712 as TTFFont).ᜀ(A_1[num4]);
					sprᥲ2 = new spr\u20B8(num5);
					num2 = 89;
					continue;
				}
				case 54:
					if (sprᥲ.ᜁ(sprᥲ2, spr\u17B4.ᜁ))
					{
						num2 = 69;
						continue;
					}
					sprᠩ = this.\u1716.ᜀ(sprᥲ2);
					num2 = 70;
					continue;
				case 55:
					num2 = 90;
					continue;
				case 56:
					if (true)
					{
					}
					num2 = 57;
					continue;
				case 57:
					if (!sprᥲ.ᜁ(sprᥲ2, spr\u20B8.ᜀ))
					{
						num2 = 2;
						continue;
					}
					goto IL_04D9;
				case 58:
					goto IL_06FE;
				case 59:
				{
					sprᥲ sprᥲ;
					if (sprᥲ.ᜁ(sprᥲ, spr\u17B4.ᜁ))
					{
						num2 = 80;
						continue;
					}
					goto IL_036F;
				}
				case 60:
					num2 = 75;
					continue;
				case 61:
					return;
				case 62:
					if (!sprᥲ.ᜁ(sprᥲ2, spr\u20B8.ᜀ))
					{
						num2 = 19;
						continue;
					}
					goto IL_02DC;
				case 63:
					if (!sprᥲ.ᜁ(sprᥲ2, null))
					{
						num2 = 56;
						continue;
					}
					goto IL_04D9;
				case 64:
					goto IL_026C;
				case 65:
					num2 = 33;
					continue;
				case 66:
					text = this.\u1712.Encoding.GetDecodeString(this.\u1712, A_1);
					num2 = 64;
					continue;
				case 68:
					if (!sprᥲ.ᜁ(sprᥲ2, null))
					{
						num2 = 43;
						continue;
					}
					goto IL_02DC;
				case 69:
					goto IL_09BD;
				case 70:
					if (sprᠩ != null)
					{
						num2 = 40;
						continue;
					}
					this.\u1718.Remove(A_0[num4]);
					num2 = 21;
					continue;
				case 71:
					num2 = 38;
					continue;
				case 72:
					if (!sprᥲ.ᜁ(sprᥲ2, spr\u20B8.ᜀ))
					{
						num2 = 52;
						continue;
					}
					goto IL_0559;
				case 73:
					if (!sprᥲ.ᜁ(sprᥲ2, null))
					{
						num2 = 71;
						continue;
					}
					goto IL_01C4;
				case 74:
					goto IL_0559;
				case 75:
					if (!sprᥲ.ᜁ(sprᥲ2, spr\u20B8.ᜀ))
					{
						num2 = 0;
						continue;
					}
					goto IL_082C;
				case 76:
					if (!sprᥲ.ᜁ(sprᥲ2, spr\u20B8.ᜀ))
					{
						num2 = 29;
						continue;
					}
					goto IL_09BD;
				case 77:
					goto IL_087F;
				case 78:
					goto IL_09E1;
				case 79:
					num2 = 72;
					continue;
				case 80:
					goto IL_0959;
				case 81:
					goto IL_036F;
				case 82:
					if (!sprᥲ.ᜁ(sprᥲ2, null))
					{
						num2 = 83;
						continue;
					}
					goto IL_09BD;
				case 83:
					num2 = 76;
					continue;
				case 84:
					num2 = 24;
					continue;
				case 85:
					goto IL_0A90;
				case 86:
					if (!sprᥲ.ᜁ(sprᥲ2, null))
					{
						num2 = 79;
						continue;
					}
					goto IL_0559;
				case 87:
				{
					int num6 = cidfontType.ᜀ(text[num4]);
					sprᥲ2 = new spr\u20B8(num6);
					num2 = 88;
					continue;
				}
				case 88:
					goto IL_0609;
				case 89:
					goto IL_03CD;
				case 90:
					if (this.\u1716 is spr\u25F9)
					{
						num2 = 58;
						continue;
					}
					goto IL_01ED;
				case 91:
					num2 = 42;
					continue;
				case 92:
					if (this.\u1712 is Type1CFont)
					{
						num2 = 30;
						continue;
					}
					goto IL_08D5;
				case 93:
					if (sprᥲ.ᜁ(sprᥲ2, spr\u17B4.ᜁ))
					{
						num2 = 74;
						continue;
					}
					goto IL_0A90;
				case 94:
					num2 = 59;
					continue;
				}
				if (this.\u1718 == null)
				{
					num2 = 32;
					continue;
				}
				goto IL_06B2;
				IL_01C4:
				sprᥲ2 = this.\u1716.ᜋ().ᜀ(A_1[num4]);
				num2 = 78;
				continue;
				IL_01ED:
				num2 = 86;
				continue;
				IL_026C:
				sprᥲ2 = null;
				num4 = 0;
				num2 = 25;
				continue;
				IL_02DC:
				sprᥲ2 = new spr\u17B4(sprᦻ.ᜀ().ᜁ((int)A_1[num4]));
				num2 = 12;
				continue;
				IL_036F:
				num4++;
				num2 = 4;
				continue;
				IL_0384:
				num2 = 92;
				continue;
				IL_03CD:
				num2 = 50;
				continue;
				IL_046F:
				cidfontType = (this.\u1712 as Type0Font).GetDescendantFont(0) as CIDFontType2;
				num2 = 16;
				continue;
				IL_04D9:
				sprᥲ2 = this.\u1716.ᜋ().ᜁ(A_1[num4]);
				num2 = 77;
				continue;
				IL_0559:
				sprᥲ2 = this.\u1716.ᜋ().ᜀ(A_0[num4]);
				num2 = 85;
				continue;
				IL_0609:
				num2 = 22;
				continue;
				IL_06B2:
				sprᜠ = (sprᜠ)spr\u1ABE.ᜁ().ᜃ(this.ᜑ().Value);
				num2 = 14;
				continue;
				IL_06FE:
				num2 = 68;
				continue;
				IL_0727:
				num2 = 44;
				continue;
				IL_0839:
				num2 = 36;
				continue;
				IL_082C:
				sprᥲ2 = new spr\u20B8((int)text[num4]);
				goto IL_0839;
				IL_087F:
				num2 = 82;
				continue;
				IL_08D5:
				num2 = 15;
				continue;
				IL_0959:
				ushort num7 = sprᜠ.ᜀ(sprᠩ);
				sprᜠ.ᜆ().ᜀ(num7, A_0[num4]);
				num2 = 81;
				continue;
				IL_09BD:
				this.\u1718.Remove(A_0[num4]);
				num2 = 9;
				continue;
				IL_09E1:
				num2 = 63;
				continue;
				IL_0A90:
				num2 = 73;
				continue;
				IL_0AFF:
				num2 = 35;
			}
			return;
		}
		}
	}

	// Token: 0x06002DB1 RID: 11697 RVA: 0x00236FE8 File Offset: 0x00235FE8
	public FontStyle ᜋ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_0070;
			case 2:
				this.ᜏ = this.ᜆ();
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_002C;
				default:
					if (false)
					{
					}
					num = 1;
					continue;
				}
				break;
			}
			goto IL_001C;
			IL_002C:
			num = 2;
			continue;
			IL_001C:
			if (true)
			{
			}
			if (this.ᜏ == FontStyle.Regular)
			{
				goto IL_002C;
			}
			break;
		}
		IL_0070:
		return this.ᜏ;
	}

	// Token: 0x06002DB2 RID: 11698 RVA: 0x00237070 File Offset: 0x00236070
	private FontStyle ᜆ()
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			FontStyle fontStyle;
			for (;;)
			{
				fontStyle = FontStyle.Regular;
				int num2 = 16;
				for (;;)
				{
					string text;
					string text2;
					switch (num2)
					{
					case 0:
						goto IL_00E0;
					case 1:
					{
						spr\u2017 spr_u;
						text = spr_u.ᜅ().Split(new char[] { ',' })[1];
						num2 = 11;
						continue;
					}
					case 2:
						if (text2 == null)
						{
							num2 = 6;
							continue;
						}
						num2 = 7;
						continue;
					case 3:
					{
						spr\u2017 spr_u;
						text = spr_u.ᜅ().Split(new char[] { '-' })[1];
						num2 = 18;
						continue;
					}
					case 4:
						if (!text2.Contains(PdfNamedAction.b("임\ue886\ue588\uef8a", num)))
						{
							num2 = 13;
							continue;
						}
						goto IL_01F5;
					case 5:
						num2 = 14;
						continue;
					case 6:
						return fontStyle;
					case 7:
						if (!text2.Contains(PdfNamedAction.b("첄\uf386\ue888\ue78a\ue48c\uec8e", num)))
						{
							num2 = 15;
							continue;
						}
						goto IL_029B;
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02FF;
						}
						goto Block_4;
					case 9:
						if (text2.Contains(PdfNamedAction.b("쪄\ue586\ue588\ue28aﲌ搜\uf490", num)))
						{
							num2 = 0;
							continue;
						}
						num2 = 4;
						continue;
					case 10:
					{
						spr\u2017 spr_u;
						if (!spr_u.ᜅ().Contains(PdfNamedAction.b("ꢄ", num)))
						{
							num2 = 5;
							continue;
						}
						goto IL_02D2;
					}
					case 11:
						goto IL_00E5;
					case 12:
					{
						spr\u2017 spr_u;
						if (spr_u.ᜅ().Contains(PdfNamedAction.b("ꦄ", num)))
						{
							num2 = 1;
							continue;
						}
						goto IL_00E5;
					}
					case 13:
						num2 = 19;
						continue;
					case 14:
					{
						spr\u2017 spr_u;
						if (!spr_u.ᜅ().Contains(PdfNamedAction.b("ꦄ", num)))
						{
							num2 = 8;
							continue;
						}
						goto IL_02D2;
					}
					case 15:
						num2 = 9;
						continue;
					case 16:
					{
						if (!this.ᜇ.ᜆ(PdfNamedAction.b("임\ue686愈\uee8a쮌\ue08eﾐ\ue792", num)))
						{
							num2 = 17;
							continue;
						}
						spr\u2017 spr_u = this.ᜇ.ᜈ(PdfNamedAction.b("임\ue686愈\uee8a쮌\ue08eﾐ\ue792", num)) as spr\u2017;
						num2 = 10;
						continue;
					}
					case 17:
						return fontStyle;
					case 18:
						goto IL_00E5;
					case 19:
						if (text2.Contains(PdfNamedAction.b("임\ue886\ue588\uef8a삌\udb8e", num)))
						{
							num2 = 21;
							continue;
						}
						goto IL_034A;
					case 20:
					{
						spr\u2017 spr_u;
						if (spr_u.ᜅ().Contains(PdfNamedAction.b("ꢄ", num)))
						{
							goto IL_02FF;
						}
						num2 = 12;
						continue;
					}
					case 21:
						goto IL_0296;
					}
					break;
					IL_00E5:
					text2 = text;
					num2 = 2;
					continue;
					IL_02D2:
					text = string.Empty;
					num2 = 20;
					continue;
					IL_02FF:
					num2 = 3;
				}
			}
			return fontStyle;
			IL_00E0:
			goto IL_029B;
			Block_4:
			if (false)
			{
			}
			return fontStyle;
			IL_01F5:
			return fontStyle | FontStyle.Bold;
			IL_0296:
			goto IL_01F5;
			IL_029B:
			return fontStyle | FontStyle.Italic;
			IL_034A:
			if (true)
			{
			}
			return fontStyle;
		}
		}
	}

	// Token: 0x06002DB3 RID: 11699 RVA: 0x002373D0 File Offset: 0x002363D0
	public void ᜀ(spr\u21BB A_0, spr\u1DFB A_1, Graphics A_2, PointF A_3)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				float num = Math.Abs(A_1.ᜀ() / 100f);
				new PointF(A_0.ᜐ().X, A_0.ᜐ().Y - A_1.ᜆ());
				IList<PDFGlyph> list = null;
				int num2 = 1;
				for (;;)
				{
					if (true)
					{
					}
					GraphicsState graphicsState;
					switch (num2)
					{
					case 0:
						return;
					case 1:
					{
						try
						{
							list = this.\u1712.GetGlyphs(this.ᜍ(A_1.ᜂ()));
							goto IL_0075;
						}
						catch (ArgumentOutOfRangeException)
						{
							A_1.ᜂ(this.ᜀ(this.\u1713, this.\u1714));
							this.ᜀ(false);
							return;
						}
						goto IL_00FF;
						IL_0075:
						graphicsState = A_2.Save();
						A_2.TranslateTransform(A_3.X, A_3.Y * 1f);
						A_2.ScaleTransform(A_1.ᜆ(), A_1.ᜆ() * num);
						IEnumerator<PDFGlyph> enumerator = list.GetEnumerator();
						num2 = 2;
						continue;
					}
					case 2:
						try
						{
							num2 = 9;
							for (;;)
							{
								PDFGlyph pdfglyph;
								float num3;
								switch (num2)
								{
								case 0:
									if (pdfglyph.Shape != null)
									{
										num2 = 10;
										continue;
									}
									goto IL_0187;
								case 1:
									num2 = 4;
									continue;
								case 2:
									goto IL_0187;
								case 3:
									num3 += A_1.ᜇ();
									num2 = 5;
									continue;
								case 4:
									goto IL_0290;
								case 5:
									goto IL_01F9;
								case 6:
								{
									IEnumerator<PDFGlyph> enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 1;
										continue;
									}
									pdfglyph = enumerator.Current;
									num3 = pdfglyph.Advance.X;
									num2 = 0;
									continue;
								}
								case 8:
									if (pdfglyph.Char == ' ')
									{
										num2 = 3;
										continue;
									}
									goto IL_01F9;
								case 10:
									A_2.FillPath(new Pen(A_1.ᜅ()).Brush, pdfglyph.Shape);
									num2 = 2;
									continue;
								}
								IL_0164:
								num2 = 6;
								continue;
								goto IL_0164;
								IL_0187:
								num3 = num3 * A_1.ᜆ() + A_0.\u1718();
								num2 = 8;
								continue;
								IL_01F9:
								num3 *= num;
								A_2.TranslateTransform(num3 / A_1.ᜆ(), pdfglyph.Advance.Y);
								A_1.ᜃ(A_1.ᜈ() + num3);
								num2 = 7;
							}
							IL_0290:
							goto IL_00FF;
						}
						finally
						{
							for (;;)
							{
								IL_0295:
								num2 = 0;
								for (;;)
								{
									IEnumerator<PDFGlyph> enumerator;
									switch (num2)
									{
									case 1:
										enumerator.Dispose();
										num2 = 2;
										continue;
									case 2:
										goto IL_02EE;
									}
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0295;
									default:
										if (false)
										{
										}
										if (enumerator == null)
										{
											goto IL_02F0;
										}
										num2 = 1;
										break;
									}
								}
							}
							IL_02EE:
							IL_02F0:;
						}
						return;
					}
					break;
					IL_00FF:
					A_2.Restore(graphicsState);
					num2 = 0;
				}
			}
			return;
		}
	}

	// Token: 0x06002DB4 RID: 11700 RVA: 0x00237704 File Offset: 0x00236704
	public bool ᜀ(string A_0, byte[] A_1)
	{
		int num = 11;
		try
		{
			FileStream fileStream = new FileStream(A_0, FileMode.Create, FileAccess.Write);
			fileStream.Write(A_1, 0, A_1.Length);
			fileStream.Close();
			bool flag = true;
			goto IL_0045;
		}
		catch (Exception ex)
		{
			Console.WriteLine(PdfNamedAction.b("첈\uf38a\uee8c\uea8e\ue190\ue792ﲔ\uf896\uf798뮚ﺜﺞ풠쒢춤펦覨슪쎬辮솰솲\udab4풶\udcb8좺캼薾\ue1c0룂\uf5c4뫆", num), ex.ToString());
		}
		return false;
		IL_0045:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return false;
		default:
		{
			if (true)
			{
			}
			if (false)
			{
			}
			bool flag;
			return flag;
		}
		}
	}

	// Token: 0x06002DB5 RID: 11701 RVA: 0x00237798 File Offset: 0x00236798
	public string ᜁ(spr\u21BB A_0, string A_1, string A_2)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			string text;
			for (;;)
			{
				text = string.Empty;
				string text2 = A_2;
				string text3 = string.Empty;
				char c = text2[0];
				int num2 = 77;
				for (;;)
				{
					int num3;
					int num6;
					int num9;
					string text6;
					string text7;
					switch (num2)
					{
					case 0:
						goto IL_07CD;
					case 1:
						goto IL_0A28;
					case 2:
						if (this.ᜋ != null)
						{
							num2 = 28;
							continue;
						}
						goto IL_06F5;
					case 3:
						num2 = 20;
						continue;
					case 4:
						goto IL_054B;
					case 5:
						if (num3 >= 0)
						{
							num2 = 3;
							continue;
						}
						goto IL_0570;
					case 6:
						goto IL_07CD;
					case 7:
					{
						int num4;
						if (num4 >= 0)
						{
							num2 = 80;
							continue;
						}
						goto IL_051C;
					}
					case 8:
					{
						if (text2.Length <= 0)
						{
							num2 = 27;
							continue;
						}
						bool flag = false;
						num3 = text2.IndexOf('(');
						int num5 = text2.IndexOf('<');
						num6 = text2.IndexOf(')');
						num2 = 5;
						continue;
					}
					case 9:
						if (this.\u1713())
						{
							num2 = 62;
							continue;
						}
						this.ᜋ(A_1, this, this.ᜍ(this.ᜀ(text, text3)), true);
						num2 = 79;
						continue;
					case 10:
						goto IL_051C;
					case 11:
					{
						float num7;
						A_0.ᜀ(new PointF(A_0.ᜐ().X - num7 / 1000f * A_0.ᜋ(), A_0.ᜐ().Y));
						num2 = 67;
						continue;
					}
					case 12:
						num2 = 78;
						continue;
					case 13:
						num2 = 0;
						continue;
					case 14:
					{
						int num8;
						string text4;
						if (num8 >= text4.Length)
						{
							num2 = 83;
							continue;
						}
						char c2 = text4[num8];
						List<byte> list;
						list.Add((byte)c2);
						num8++;
						num2 = 66;
						continue;
					}
					case 15:
					{
						if (c != '<')
						{
							num2 = 33;
							continue;
						}
						string text5 = text2.Substring(1, text2.Length - 2);
						text = this.ᜅ(text5);
						num2 = 23;
						continue;
					}
					case 16:
						num2 = 81;
						continue;
					case 17:
						if (num6 > 0)
						{
							num2 = 73;
							continue;
						}
						goto IL_091B;
					case 18:
						if (num9 >= 0)
						{
							num2 = 38;
							continue;
						}
						goto IL_054B;
					case 19:
						goto IL_08BF;
					case 20:
					{
						int num5;
						if (num5 >= 0)
						{
							num2 = 31;
							continue;
						}
						goto IL_07F5;
					}
					case 21:
					{
						int num5;
						if (num5 < num3)
						{
							num2 = 42;
							continue;
						}
						goto IL_07F5;
					}
					case 22:
						if (num9 != 0)
						{
							num2 = 63;
							continue;
						}
						goto IL_01FA;
					case 23:
						goto IL_07CD;
					case 24:
						text += this.ᜆ(text6);
						num2 = 53;
						continue;
					case 25:
						if (num3 > 0)
						{
							num2 = 68;
							continue;
						}
						goto IL_05D4;
					case 26:
						if (this.ᜇ.ᜈ(PdfNamedAction.b("첈\ue58a\uee8c\ue08e\uf590朗ﮔ\uf096", num)) is spr\u2017)
						{
							num2 = 16;
							continue;
						}
						goto IL_07CD;
					case 27:
						goto IL_0754;
					case 28:
						num2 = 49;
						continue;
					case 29:
						goto IL_0471;
					case 30:
						goto IL_0471;
					case 31:
						num2 = 21;
						continue;
					case 32:
						if (!this.\u1713())
						{
							num2 = 59;
							continue;
						}
						goto IL_07CD;
					case 33:
						num2 = 35;
						continue;
					case 34:
						if (!this.\u1713())
						{
							num2 = 47;
							continue;
						}
						this.\u1713 = text;
						this.\u1714 = text3;
						num2 = 48;
						continue;
					case 35:
						if (c != '[')
						{
							num2 = 13;
							continue;
						}
						text2 = text2.Substring(1, text2.Length - 2);
						num2 = 43;
						continue;
					case 36:
						goto IL_06F5;
					case 37:
						goto IL_08BF;
					case 38:
						num2 = 22;
						continue;
					case 39:
						goto IL_0424;
					case 40:
						num2 = 9;
						continue;
					case 41:
						if (this.ᜇ.ᜆ(PdfNamedAction.b("첈\ue58a\uee8c\ue08e\uf590朗ﮔ\uf096", num)))
						{
							num2 = 74;
							continue;
						}
						goto IL_07CD;
					case 42:
						goto IL_0570;
					case 43:
						goto IL_02C6;
					case 44:
						goto IL_091B;
					case 45:
						num2 = 60;
						continue;
					case 46:
						goto IL_07CD;
					case 47:
						text = this.ᜄ(this.ᜀ(text, text3), true);
						num2 = 82;
						continue;
					case 48:
						return text;
					case 49:
						if (true)
						{
						}
						if (text.Length > 0)
						{
							num2 = 40;
							continue;
						}
						goto IL_06F5;
					case 50:
						goto IL_01FA;
					case 51:
						if (num3 >= 0)
						{
							num2 = 72;
							continue;
						}
						goto IL_0754;
					case 52:
						num6 = text2.Length - 1;
						num2 = 1;
						continue;
					case 53:
						goto IL_0471;
					case 54:
						if (num6 < 0)
						{
							num2 = 52;
							continue;
						}
						goto IL_0A28;
					case 55:
					{
						float num7;
						if (float.TryParse(text7, NumberStyles.Float, CultureInfo.InvariantCulture, out num7))
						{
							num2 = 11;
							continue;
						}
						goto IL_05D4;
					}
					case 56:
					{
						string text8 = this.ᜀ(text);
						List<byte> list = new List<byte>();
						string text4 = text8;
						int num8 = 0;
						num2 = 39;
						continue;
					}
					case 57:
					{
						string text9;
						float num10;
						if (!float.TryParse(text9, out num10))
						{
							num2 = 10;
							continue;
						}
						goto IL_091B;
					}
					case 58:
						if (text2.IndexOf(')', num6 + 1) >= 0)
						{
							num2 = 61;
							continue;
						}
						goto IL_091B;
					case 59:
					{
						List<byte> list;
						text = Encoding.BigEndianUnicode.GetString(list.ToArray());
						num2 = 46;
						continue;
					}
					case 60:
						if (!this.\u1713())
						{
							num2 = 24;
							continue;
						}
						text += this.ᜅ(text6);
						num2 = 29;
						continue;
					case 61:
						num6 = text2.IndexOf(')', num6 + 1);
						num2 = 19;
						continue;
					case 62:
						goto IL_02C1;
					case 63:
						num2 = 75;
						continue;
					case 64:
						goto IL_091B;
					case 65:
						goto IL_097E;
					case 66:
						goto IL_0424;
					case 67:
						goto IL_05D4;
					case 68:
						num2 = 2;
						continue;
					case 69:
					{
						bool flag;
						if (flag)
						{
							num2 = 45;
							continue;
						}
						text += this.ᜃ(text6, A_0.\u171D());
						num2 = 30;
						continue;
					}
					case 70:
						goto IL_02C6;
					case 71:
					{
						if (text2[num6 - 1] != '\\')
						{
							num2 = 64;
							continue;
						}
						int num4 = text2.IndexOf(PdfNamedAction.b("ꆈ", num), num6);
						num2 = 7;
						continue;
					}
					case 72:
					{
						bool flag = true;
						num2 = 44;
						continue;
					}
					case 73:
						num2 = 37;
						continue;
					case 74:
						num2 = 26;
						continue;
					case 75:
						if (num9 > 0)
						{
							num2 = 12;
							continue;
						}
						goto IL_054B;
					case 76:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02C1;
						default:
							if (false)
							{
							}
							num2 = 15;
							continue;
						}
						break;
					case 77:
						if (c != '(')
						{
							num2 = 76;
							continue;
						}
						text2 = text2.Substring(1, text2.Length - 2);
						text = this.ᜃ(text2, A_0.\u171D());
						num2 = 41;
						continue;
					case 78:
						if (text6[num9 - 1] != '\\')
						{
							num2 = 50;
							continue;
						}
						goto IL_054B;
					case 79:
						goto IL_097E;
					case 80:
					{
						int num4;
						string text9 = text2.Substring(num6 + 1, num4 - num6 - 1);
						num2 = 57;
						continue;
					}
					case 81:
						if ((this.ᜇ.ᜈ(PdfNamedAction.b("첈\ue58a\uee8c\ue08e\uf590朗ﮔ\uf096", num)) as spr\u2017).ᜅ() == PdfNamedAction.b("삈\uef8a\ue88c\ue18e\ue590朗\ue194\uee96뒘펚", num))
						{
							num2 = 56;
							continue;
						}
						goto IL_07CD;
					case 82:
						return text;
					case 83:
					{
						List<byte> list;
						text3 = Encoding.ASCII.GetString(list.ToArray());
						num2 = 32;
						continue;
					}
					}
					break;
					IL_01FA:
					num6 = text2.IndexOf(')', num6 + 1);
					num2 = 54;
					continue;
					IL_02C1:
					this.\u1713 = text;
					this.\u1714 = text3;
					this.ᜋ(A_1, this, text, true);
					num2 = 65;
					continue;
					IL_02C6:
					num2 = 8;
					continue;
					IL_0424:
					num2 = 14;
					continue;
					IL_0471:
					text2 = text2.Substring(num6 + 1, text2.Length - num6 - 1);
					num2 = 70;
					continue;
					IL_051C:
					num2 = 58;
					continue;
					IL_054B:
					num2 = 25;
					continue;
					IL_0570:
					num3 = text2.IndexOf('<');
					num6 = text2.IndexOf('>');
					num2 = 51;
					continue;
					IL_05D4:
					num2 = 69;
					continue;
					IL_06F5:
					text7 = text2.Substring(0, num3);
					num2 = 55;
					continue;
					IL_0754:
					text3 = text;
					num2 = 6;
					continue;
					IL_07CD:
					num2 = 34;
					continue;
					IL_07F5:
					num2 = 17;
					continue;
					IL_08BF:
					num2 = 71;
					continue;
					IL_091B:
					text6 = text2.Substring(num3 + 1, num6 - num3 - 1);
					num9 = text6.IndexOf('(');
					num2 = 18;
					continue;
					IL_097E:
					text = string.Empty;
					num2 = 36;
					continue;
					IL_0A28:
					text6 = text2.Substring(num3 + 1, num6 - num3 - 1);
					num2 = 4;
				}
			}
			return text;
		}
		}
	}

	// Token: 0x06002DB6 RID: 11702 RVA: 0x00238234 File Offset: 0x00237234
	public string ᜀ(spr\u21BB A_0, string A_1, string A_2)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			string text;
			for (;;)
			{
				text = string.Empty;
				string text2 = A_2;
				char c = text2[0];
				int num2 = 32;
				for (;;)
				{
					int num3;
					int num4;
					string text3;
					int num5;
					int num8;
					switch (num2)
					{
					case 0:
						if (text2.IndexOf(')', num3 + 1) >= 0)
						{
							num2 = 18;
							continue;
						}
						goto IL_0481;
					case 1:
						goto IL_0481;
					case 2:
						goto IL_05AE;
					case 3:
					{
						bool flag = true;
						num2 = 1;
						continue;
					}
					case 4:
						goto IL_01BB;
					case 5:
						if (true)
						{
						}
						num2 = 47;
						continue;
					case 6:
						if (num3 < 0)
						{
							num2 = 7;
							continue;
						}
						goto IL_01BB;
					case 7:
						num3 = text2.Length - 1;
						num2 = 4;
						continue;
					case 8:
						if (num4 >= 0)
						{
							num2 = 3;
							continue;
						}
						return text;
					case 9:
						num2 = 19;
						continue;
					case 10:
						num2 = 16;
						continue;
					case 11:
						goto IL_0481;
					case 12:
						goto IL_0258;
					case 13:
						return text;
					case 14:
						num2 = 44;
						continue;
					case 15:
						if (text3[num5 - 1] != '\\')
						{
							num2 = 45;
							continue;
						}
						goto IL_03E0;
					case 16:
						if (num5 > 0)
						{
							num2 = 43;
							continue;
						}
						goto IL_03E0;
					case 17:
						return text;
					case 18:
						num3 = text2.IndexOf(')', num3 + 1);
						num2 = 2;
						continue;
					case 19:
						if (c != '[')
						{
							num2 = 29;
							continue;
						}
						text2 = text2.Substring(1, text2.Length - 2);
						num2 = 49;
						continue;
					case 20:
						num2 = 38;
						continue;
					case 21:
						goto IL_02D2;
					case 22:
					{
						string text4;
						float num6;
						if (!float.TryParse(text4, out num6))
						{
							num2 = 12;
							continue;
						}
						goto IL_0481;
					}
					case 23:
						return text;
					case 24:
					{
						int num7;
						if (num7 >= 0)
						{
							num2 = 14;
							continue;
						}
						goto IL_02FB;
					}
					case 25:
						num2 = 24;
						continue;
					case 26:
						if (num5 >= 0)
						{
							num2 = 35;
							continue;
						}
						goto IL_03E0;
					case 27:
						goto IL_03E0;
					case 28:
						if (num4 >= 0)
						{
							num2 = 25;
							continue;
						}
						goto IL_03A8;
					case 29:
						num2 = 23;
						continue;
					case 30:
						goto IL_03A8;
					case 31:
						goto IL_05DB;
					case 32:
						if (c != '(')
						{
							num2 = 5;
							continue;
						}
						text2 = text2.Substring(1, text2.Length - 2);
						text = this.ᜃ(text2, A_0.\u171D());
						num2 = 17;
						continue;
					case 33:
						goto IL_05DB;
					case 34:
						text += this.ᜅ(text3);
						num2 = 33;
						continue;
					case 35:
						num2 = 48;
						continue;
					case 36:
						if (num3 <= 0)
						{
							goto IL_0481;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_05BA;
						default:
							if (false)
							{
							}
							num2 = 20;
							continue;
						}
						break;
					case 37:
						if (num8 >= 0)
						{
							num2 = 42;
							continue;
						}
						goto IL_0258;
					case 38:
						goto IL_05AE;
					case 39:
					{
						bool flag;
						if (flag)
						{
							num2 = 34;
							continue;
						}
						text += this.ᜃ(text3, A_0.\u171D());
						num2 = 31;
						continue;
					}
					case 40:
						return text;
					case 41:
					{
						if (text2.Length <= 0)
						{
							num2 = 13;
							continue;
						}
						bool flag = false;
						num4 = text2.IndexOf('(');
						int num7 = text2.IndexOf('<');
						num3 = text2.IndexOf(')');
						num2 = 28;
						continue;
					}
					case 42:
					{
						string text4 = text2.Substring(num3 + 1, num8 - num3 - 1);
						num2 = 22;
						continue;
					}
					case 43:
						num2 = 15;
						continue;
					case 44:
					{
						int num7;
						if (num7 < num4)
						{
							num2 = 30;
							continue;
						}
						goto IL_02FB;
					}
					case 45:
						goto IL_0404;
					case 46:
						goto IL_05BA;
					case 47:
					{
						if (c != '<')
						{
							num2 = 9;
							continue;
						}
						string text5 = text2.Substring(1, text2.Length - 2);
						text = this.ᜅ(text5);
						num2 = 40;
						continue;
					}
					case 48:
						if (num5 != 0)
						{
							num2 = 10;
							continue;
						}
						goto IL_0404;
					case 49:
						goto IL_02D2;
					}
					break;
					IL_01BB:
					text3 = text2.Substring(num4 + 1, num3 - num4 - 1);
					num2 = 27;
					continue;
					IL_0258:
					num2 = 0;
					continue;
					IL_02D2:
					num2 = 41;
					continue;
					IL_02FB:
					num2 = 36;
					continue;
					IL_03A8:
					num4 = text2.IndexOf('<');
					num3 = text2.IndexOf('>');
					num2 = 8;
					continue;
					IL_03E0:
					num2 = 39;
					continue;
					IL_0404:
					num3 = text2.IndexOf(')', num3 + 1);
					num2 = 6;
					continue;
					IL_05BA:
					if (text2[num3 - 1] != '\\')
					{
						num2 = 11;
						continue;
					}
					num8 = text2.IndexOf(PdfNamedAction.b("\ua87f", num), num3);
					num2 = 37;
					continue;
					IL_0481:
					text3 = text2.Substring(num4 + 1, num3 - num4 - 1);
					num5 = text3.IndexOf('(');
					num2 = 26;
					continue;
					IL_05AE:
					num2 = 46;
					continue;
					IL_05DB:
					text2 = text2.Substring(num3 + 1, text2.Length - num3 - 1);
					num2 = 21;
				}
			}
			return text;
		}
		}
	}

	// Token: 0x06002DB7 RID: 11703 RVA: 0x00238844 File Offset: 0x00237844
	internal string ᜀ(string A_0, string A_1)
	{
		int num = 8;
		int num2 = 23;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return A_0;
			case 1:
				A_0 = this.ᜂ(A_0, true);
				num2 = 5;
				continue;
			case 2:
				return A_0;
			case 3:
				num2 = 13;
				continue;
			case 4:
				if (this.ᜎ().Count > 0)
				{
					num2 = 17;
					continue;
				}
				goto IL_0231;
			case 5:
				if (A_0.Length == 0)
				{
					num2 = 18;
					continue;
				}
				return A_0;
			case 6:
				if (this.\u1712().Count > 0)
				{
					num2 = 1;
					continue;
				}
				goto IL_01AD;
			case 7:
				goto IL_01D0;
			case 8:
				if (this.\u1712() != null)
				{
					num2 = 11;
					continue;
				}
				goto IL_01AD;
			case 9:
				goto IL_01CB;
			case 10:
				if (this.\u1712.Subtype != PdfNamedAction.b("튅\uf187憎\ue98b뺍", num))
				{
					num2 = 22;
					continue;
				}
				return A_0;
			case 11:
				num2 = 6;
				continue;
			case 12:
				if (true)
				{
				}
				if (this.\u1712.Subtype == PdfNamedAction.b("튅\uf187憎\ue98b뺍", num))
				{
					num2 = 15;
					continue;
				}
				goto IL_01D0;
			case 13:
				if (this.\u1712.Encoding != null)
				{
					num2 = 21;
					continue;
				}
				return A_0;
			case 14:
				if (this.ᜎ() != null)
				{
					num2 = 9;
					continue;
				}
				goto IL_0231;
			case 15:
				A_0 = this.\u1712.Encoding.GetDecodeString(this.\u1712, A_0);
				num2 = 7;
				continue;
			case 16:
				A_0 = this.ᜂ(A_1, false);
				num2 = 28;
				continue;
			case 17:
				num2 = 27;
				continue;
			case 18:
				num2 = 26;
				continue;
			case 19:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01CB;
				default:
					if (false)
					{
					}
					num2 = 12;
					continue;
				}
				break;
			case 20:
				return A_0;
			case 21:
				num2 = 10;
				continue;
			case 22:
				A_0 = this.\u1712.Encoding.GetDecodeString(this.\u1712, A_0);
				num2 = 2;
				continue;
			case 24:
				if (this.\u1712 != null)
				{
					num2 = 3;
					continue;
				}
				return A_0;
			case 25:
				A_0 = this.ᜂ(A_0);
				num2 = 20;
				continue;
			case 26:
				if (A_1.Length > 0)
				{
					num2 = 16;
					continue;
				}
				return A_0;
			case 27:
				if (this.\u1713())
				{
					num2 = 25;
					continue;
				}
				A_0 = this.ᜀ(A_0, true);
				num2 = 0;
				continue;
			case 28:
				return A_0;
			}
			if (this.\u1712 != null)
			{
				num2 = 19;
				continue;
			}
			goto IL_01D0;
			IL_01AD:
			num2 = 14;
			continue;
			IL_01CB:
			num2 = 4;
			continue;
			IL_01D0:
			num2 = 8;
			continue;
			IL_0231:
			num2 = 24;
		}
		return A_0;
	}

	// Token: 0x06002DB8 RID: 11704 RVA: 0x00238BAC File Offset: 0x00237BAC
	internal string ᜀ(string A_0, string A_1, bool A_2)
	{
		int num = 2;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 8;
				continue;
			case 1:
				if (this.\u1712() != null)
				{
					num2 = 9;
					continue;
				}
				goto IL_02A3;
			case 2:
				goto IL_01C3;
			case 4:
				A_0 = this.ᜂ(A_1, false);
				num2 = 5;
				continue;
			case 5:
				goto IL_01C3;
			case 6:
				A_0 = this.ᜂ(A_0, true);
				num2 = 11;
				continue;
			case 7:
				if (this.\u1712().Count > 0)
				{
					num2 = 6;
					continue;
				}
				goto IL_02A3;
			case 8:
				if (this.ᜎ().Count > 0)
				{
					num2 = 21;
					continue;
				}
				goto IL_00FB;
			case 9:
				num2 = 7;
				continue;
			case 10:
				if (this.\u1712.Subtype == PdfNamedAction.b("푿ﮁ\uf483\ue385뢇", num))
				{
					num2 = 16;
					continue;
				}
				goto IL_00D5;
			case 11:
				if (A_0.Length == 0)
				{
					num2 = 19;
					continue;
				}
				goto IL_01C3;
			case 12:
				goto IL_0165;
			case 13:
				if (this.\u1713())
				{
					num2 = 12;
					continue;
				}
				A_0 = this.ᜀ(A_0, true);
				num2 = 2;
				continue;
			case 14:
				if (A_2)
				{
					num2 = 23;
					continue;
				}
				return A_0;
			case 15:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0165;
				default:
					if (false)
					{
					}
					if (A_1.Length > 0)
					{
						num2 = 4;
						continue;
					}
					goto IL_01C3;
				}
				break;
			case 16:
				A_0 = this.\u1712.Encoding.GetDecodeString(this.\u1712, A_0);
				num2 = 22;
				continue;
			case 17:
				goto IL_01C3;
			case 18:
				if (this.ᜎ() != null)
				{
					if (true)
					{
					}
					num2 = 0;
					continue;
				}
				goto IL_00FB;
			case 19:
				num2 = 15;
				continue;
			case 20:
				num2 = 10;
				continue;
			case 21:
				num2 = 13;
				continue;
			case 22:
				goto IL_00D5;
			case 23:
				A_0 = this.ᜋ(A_0);
				num2 = 24;
				continue;
			case 24:
				return A_0;
			case 25:
				goto IL_01C3;
			}
			if (this.\u1712 != null)
			{
				num2 = 20;
				continue;
			}
			IL_00D5:
			num2 = 1;
			continue;
			IL_00FB:
			A_0 = this.ᜈ(A_0);
			num2 = 17;
			continue;
			IL_0165:
			A_0 = this.ᜂ(A_0);
			num2 = 25;
			continue;
			IL_01C3:
			num2 = 14;
			continue;
			IL_02A3:
			num2 = 18;
		}
		return A_0;
	}

	// Token: 0x06002DB9 RID: 11705 RVA: 0x00238E8C File Offset: 0x00237E8C
	internal string ᜁ(string A_0, string A_1, bool A_2)
	{
		int num = 18;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (this.\u1713())
				{
					num2 = 9;
					continue;
				}
				return A_0;
			case 1:
				num2 = 0;
				continue;
			case 2:
				goto IL_010A;
			case 3:
				num2 = 23;
				continue;
			case 5:
				num2 = 17;
				continue;
			case 6:
				if (this.ᜎ().Count > 0)
				{
					num2 = 20;
					continue;
				}
				goto IL_0151;
			case 7:
				A_0 = this.\u1712.Encoding.GetDecodeString(this.\u1712, A_0);
				num2 = 11;
				continue;
			case 8:
				return A_0;
			case 9:
				A_0 = this.ᜋ(A_0);
				num2 = 8;
				continue;
			case 10:
				A_0 = this.ᜁ(A_0, true);
				num2 = 15;
				continue;
			case 11:
				goto IL_00E7;
			case 12:
				goto IL_010A;
			case 13:
				if (this.\u1712.Subtype == PdfNamedAction.b("쒏\ueb91\ue493\uf395ꢗ", num))
				{
					num2 = 7;
					continue;
				}
				goto IL_00E7;
			case 14:
				if (this.\u1712() != null)
				{
					num2 = 5;
					continue;
				}
				goto IL_00C4;
			case 15:
				if (A_0.Length == 0)
				{
					num2 = 3;
					continue;
				}
				goto IL_010A;
			case 16:
				goto IL_010A;
			case 17:
				if (this.\u1712().Count > 0)
				{
					num2 = 10;
					continue;
				}
				goto IL_00C4;
			case 18:
				num2 = 6;
				continue;
			case 19:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_015A;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					num2 = 13;
					continue;
				}
				break;
			case 20:
				A_0 = this.ᜁ(A_0);
				num2 = 12;
				continue;
			case 21:
				if (A_2)
				{
					num2 = 1;
					continue;
				}
				return A_0;
			case 22:
				A_0 = this.ᜁ(A_1, false);
				num2 = 2;
				continue;
			case 23:
				if (A_1.Length > 0)
				{
					num2 = 22;
					continue;
				}
				goto IL_010A;
			case 24:
				if (this.ᜎ() != null)
				{
					num2 = 18;
					continue;
				}
				goto IL_0151;
			}
			if (this.\u1712 != null)
			{
				num2 = 19;
				continue;
			}
			goto IL_00E7;
			IL_00C4:
			num2 = 24;
			continue;
			IL_00E7:
			num2 = 14;
			continue;
			IL_010A:
			num2 = 21;
			continue;
			IL_015A:
			num2 = 16;
			continue;
			IL_0151:
			A_0 = this.ᜈ(A_0);
			goto IL_015A;
		}
		return A_0;
	}

	// Token: 0x06002DBA RID: 11706 RVA: 0x00239154 File Offset: 0x00238154
	internal char ᜎ(string A_0)
	{
		switch (0)
		{
		default:
		{
			char c;
			for (;;)
			{
				c = '\0';
				int num = 3;
				for (;;)
				{
					int num2;
					int num3;
					switch (num)
					{
					case 0:
						if (A_0.Length > 1)
						{
							goto IL_00F8;
						}
						return c;
					case 1:
						if (num2 > 65535)
						{
							num = 5;
							continue;
						}
						goto IL_0149;
					case 2:
						return c;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00F8;
						default:
							if (false)
							{
							}
							if (A_0.Length == 1)
							{
								if (true)
								{
								}
								num = 7;
								continue;
							}
							num = 0;
							continue;
						}
						break;
					case 4:
						num3 = 0;
						num = 6;
						continue;
					case 5:
						num2 = 0;
						num = 9;
						continue;
					case 6:
						goto IL_0106;
					case 7:
						c = A_0[0];
						num = 2;
						continue;
					case 8:
						goto IL_0106;
					case 9:
						goto IL_0149;
					case 10:
						return c;
					case 11:
						if (num3 >= A_0.Length)
						{
							num = 10;
							continue;
						}
						num2 = (int)((int)(A_0[num3] & 'ÿ') << ((8 * (A_0.Length - num3 - 1)) & 31));
						num = 1;
						continue;
					}
					break;
					IL_00F8:
					num = 4;
					continue;
					IL_0106:
					num = 11;
					continue;
					IL_0149:
					char c2 = Convert.ToChar(num2);
					c |= c2;
					num3++;
					num = 8;
				}
			}
			return c;
		}
		}
	}

	// Token: 0x06002DBB RID: 11707 RVA: 0x002392DC File Offset: 0x002382DC
	private static bool ᜁ(int A_0)
	{
		int num = 7;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_00AB;
			case 1:
				goto IL_00FB;
			case 2:
				if (A_0 > 65533)
				{
					num = 9;
					continue;
				}
				return true;
			case 3:
				goto IL_0070;
			case 4:
				num = 2;
				continue;
			case 5:
				if (true)
				{
				}
				if (A_0 >= 57344)
				{
					num = 4;
					continue;
				}
				goto IL_00D3;
			case 6:
				if (A_0 >= 65536)
				{
					num = 1;
					continue;
				}
				return false;
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0070;
				default:
					if (false)
					{
					}
					if (A_0 > 55295)
					{
						num = 0;
						continue;
					}
					return true;
				}
				break;
			case 9:
				goto IL_00D3;
			}
			if (A_0 >= 32)
			{
				num = 3;
				continue;
			}
			goto IL_00AB;
			IL_0070:
			num = 8;
			continue;
			IL_00AB:
			num = 5;
			continue;
			IL_00D3:
			num = 6;
		}
		return false;
		IL_00FB:
		return A_0 <= 1114111;
	}

	// Token: 0x06002DBC RID: 11708 RVA: 0x002393EC File Offset: 0x002383EC
	private string ᜋ(string A_0)
	{
		switch (0)
		{
		default:
		{
			string text = string.Empty;
			IEnumerator enumerator = new spr\u2333(A_0).ᜂ();
			try
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						int num2;
						if (!spr\u2283.ᜁ(num2))
						{
							num = 7;
							continue;
						}
						text += (char)num2;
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
						int num2 = (int)enumerator.Current;
						num = 0;
						continue;
					}
					case 3:
						goto IL_00E3;
					case 5:
						num = 3;
						continue;
					case 7:
					{
						int num2;
						text += this.ᜀ(num2);
						num = 6;
						continue;
					}
					}
					IL_007E:
					num = 1;
					continue;
					goto IL_007E;
				}
				IL_00E3:;
			}
			finally
			{
				for (;;)
				{
					IL_0116:
					IDisposable disposable = enumerator as IDisposable;
					int num = 2;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0143;
						default:
							if (false)
							{
							}
							switch (num)
							{
							case 0:
								disposable.Dispose();
								num = 1;
								continue;
							case 1:
								goto IL_0143;
							case 2:
								if (disposable != null)
								{
									num = 0;
									continue;
								}
								goto IL_0145;
							}
							goto IL_0116;
						}
					}
				}
				IL_0143:
				IL_0145:;
			}
			if (true)
			{
			}
			return text;
		}
		}
	}

	// Token: 0x06002DBD RID: 11709 RVA: 0x00239564 File Offset: 0x00238564
	private char ᜀ(int A_0)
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
		int num = 57344 + A_0 % 6000;
		return (char)num;
	}

	// Token: 0x06002DBE RID: 11710 RVA: 0x002395B0 File Offset: 0x002385B0
	private string ᜊ(string A_0)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			string text;
			for (;;)
			{
				text = string.Empty;
				bool flag = false;
				bool flag2 = true;
				int num2 = 1;
				for (;;)
				{
					int num3;
					string text2;
					int num8;
					string text4;
					string text6;
					string text7;
					string text8;
					switch (num2)
					{
					case 0:
					{
						char c;
						text += this.\u1712()[(double)c];
						num2 = 129;
						continue;
					}
					case 1:
						if (flag2)
						{
							num2 = 42;
							continue;
						}
						goto IL_0A3B;
					case 2:
						goto IL_061B;
					case 3:
						if (this.ᜎ() != null)
						{
							num2 = 131;
							continue;
						}
						goto IL_08F8;
					case 4:
						goto IL_0525;
					case 5:
					{
						char c;
						if (this.\u1712().ContainsKey((double)c))
						{
							num2 = 98;
							continue;
						}
						goto IL_0D36;
					}
					case 6:
						goto IL_0D36;
					case 7:
					{
						if (num3 >= A_0.Length)
						{
							num2 = 14;
							continue;
						}
						char c = A_0[num3];
						int num4 = (int)c;
						num2 = 30;
						continue;
					}
					case 8:
					{
						int num5 = text2.IndexOf(PdfNamedAction.b("瑷", num));
						text2 = text2.Remove(num5, 1);
						num2 = 65;
						continue;
					}
					case 9:
						goto IL_0FC4;
					case 10:
						if (this.ᜎ() != null)
						{
							num2 = 62;
							continue;
						}
						goto IL_073B;
					case 11:
						goto IL_0397;
					case 12:
						num2 = 90;
						continue;
					case 13:
					{
						char c2;
						switch (c2)
						{
						case 'a':
							text += this.\u1712()[7.0];
							num2 = 121;
							continue;
						case 'b':
							text += this.\u1712()[8.0];
							num2 = 32;
							continue;
						default:
							num2 = 134;
							continue;
						}
						break;
					}
					case 14:
						return text;
					case 15:
					{
						int num6;
						string text3;
						if (num6 >= text3.Length)
						{
							num2 = 116;
							continue;
						}
						char c3 = text3[num6];
						num2 = 63;
						continue;
					}
					case 16:
						goto IL_061B;
					case 17:
						goto IL_0525;
					case 18:
						goto IL_0B69;
					case 19:
						num2 = 112;
						continue;
					case 20:
						if (!flag)
						{
							num2 = 110;
							continue;
						}
						goto IL_0492;
					case 21:
						goto IL_0ABD;
					case 22:
					{
						char c4;
						if (c4 != '\0')
						{
							num2 = 23;
							continue;
						}
						num2 = 43;
						continue;
					}
					case 23:
						num2 = 130;
						continue;
					case 24:
						goto IL_0397;
					case 25:
						goto IL_0C82;
					case 26:
						num2 = 20;
						continue;
					case 27:
						if (true)
						{
						}
						goto IL_0D36;
					case 28:
					{
						int num7;
						byte[] bytes;
						if (num7 >= bytes.Length)
						{
							num2 = 83;
							continue;
						}
						num2 = 92;
						continue;
					}
					case 29:
						goto IL_0EA1;
					case 30:
					{
						char c;
						if (c == '\\')
						{
							num2 = 48;
							continue;
						}
						goto IL_0EFB;
					}
					case 31:
						num2 = 103;
						continue;
					case 32:
						goto IL_0EA1;
					case 33:
						if (this.ᜎ().Count > 0)
						{
							num2 = 61;
							continue;
						}
						goto IL_073B;
					case 34:
						num2 = 35;
						continue;
					case 35:
					{
						char c2;
						if (c2 != '\0')
						{
							num2 = 85;
							continue;
						}
						num2 = 102;
						continue;
					}
					case 36:
					{
						char c;
						text += c;
						num2 = 107;
						continue;
					}
					case 37:
					{
						char c;
						if (c != '\0')
						{
							num2 = 36;
							continue;
						}
						goto IL_061B;
					}
					case 38:
					{
						byte[] bytes;
						if (num8 >= bytes.Length)
						{
							num2 = 136;
							continue;
						}
						text4 = this.\u1712()[(double)bytes[num8]];
						num2 = 80;
						continue;
					}
					case 39:
					{
						int num9;
						if (num9 >= A_0.Length)
						{
							num2 = 68;
							continue;
						}
						char c5 = A_0[num9];
						List<byte> list;
						list.Add((byte)c5);
						num9++;
						num2 = 24;
						continue;
					}
					case 40:
						goto IL_0423;
					case 41:
						num2 = 21;
						continue;
					case 42:
					{
						text = string.Empty;
						string text5 = this.ᜀ(A_0);
						List<byte> list = new List<byte>();
						int num9 = 0;
						num2 = 11;
						continue;
					}
					case 43:
						if ((text6 = text) == null)
						{
							num2 = 53;
							continue;
						}
						goto IL_0334;
					case 44:
						if (flag2)
						{
							num2 = 118;
							continue;
						}
						goto IL_0A3B;
					case 45:
						goto IL_061B;
					case 46:
						goto IL_0D36;
					case 47:
						if (!flag)
						{
							num2 = 128;
							continue;
						}
						goto IL_0EFB;
					case 48:
						num2 = 47;
						continue;
					case 49:
						text7 = "";
						goto IL_0930;
					case 50:
						goto IL_0E23;
					case 51:
						goto IL_0D36;
					case 52:
					{
						int num6;
						num6++;
						num2 = 86;
						continue;
					}
					case 53:
						text6 = "";
						goto IL_0334;
					case 54:
						num2 = 105;
						continue;
					case 55:
					{
						char c;
						text += c;
						num2 = 58;
						continue;
					}
					case 56:
						goto IL_0423;
					case 57:
						if (text2.Contains(PdfNamedAction.b("瑷", num)))
						{
							num2 = 8;
							continue;
						}
						goto IL_0D49;
					case 58:
						goto IL_061B;
					case 59:
						goto IL_061B;
					case 60:
						goto IL_0B19;
					case 61:
					{
						char c;
						text += this.ᜂ(c.ToString());
						num2 = 106;
						continue;
					}
					case 62:
						num2 = 33;
						continue;
					case 63:
					{
						char c3;
						if (this.\u1712().ContainsKey((double)c3))
						{
							num2 = 132;
							continue;
						}
						text = string.Empty;
						flag2 = false;
						num2 = 25;
						continue;
					}
					case 64:
						flag = true;
						num2 = 133;
						continue;
					case 65:
						goto IL_0D49;
					case 66:
					{
						char c;
						if (c == '\\')
						{
							num2 = 64;
							continue;
						}
						num2 = 10;
						continue;
					}
					case 67:
					{
						char c;
						text8 = this.\u1712()[(double)c];
						num2 = 97;
						continue;
					}
					case 68:
					{
						List<byte> list;
						string text5 = Encoding.BigEndianUnicode.GetString(list.ToArray());
						string text3 = text5;
						int num6 = 0;
						num2 = 18;
						continue;
					}
					case 69:
					{
						char c;
						if (c == '\\')
						{
							num2 = 108;
							continue;
						}
						num2 = 3;
						continue;
					}
					case 70:
						goto IL_0D36;
					case 71:
						goto IL_0B94;
					case 72:
						goto IL_061B;
					case 73:
					{
						char c;
						char c4 = c;
						num2 = 101;
						continue;
					}
					case 74:
						goto IL_0EA1;
					case 75:
						num2 = 113;
						continue;
					case 76:
					{
						char c4;
						switch (c4)
						{
						case 'r':
							text += this.\u1712()[13.0];
							num2 = 27;
							continue;
						case 's':
						case 'u':
							goto IL_0ABD;
						case 't':
							text += this.\u1712()[9.0];
							num2 = 51;
							continue;
						case 'v':
							text += this.\u1712()[11.0];
							num2 = 96;
							continue;
						default:
							num2 = 75;
							continue;
						}
						break;
					}
					case 77:
						goto IL_0EA1;
					case 78:
						goto IL_0D36;
					case 79:
					{
						int num4;
						if (num4 > 256)
						{
							num2 = 26;
							continue;
						}
						goto IL_0492;
					}
					case 80:
						if (text4.Contains(PdfNamedAction.b("瑷", num)))
						{
							num2 = 126;
							continue;
						}
						goto IL_0FC4;
					case 81:
					{
						char c;
						text += this.ᜂ(c.ToString());
						num2 = 59;
						continue;
					}
					case 82:
						goto IL_0D36;
					case 83:
						goto IL_0B19;
					case 84:
					{
						char c4;
						if (c4 != 'f')
						{
							num2 = 120;
							continue;
						}
						text += this.\u1712()[12.0];
						num2 = 78;
						continue;
					}
					case 85:
						num2 = 13;
						continue;
					case 86:
						goto IL_0B69;
					case 87:
					{
						char c;
						if (c != '\0')
						{
							num2 = 55;
							continue;
						}
						goto IL_061B;
					}
					case 88:
					{
						bool flag3;
						if (flag3)
						{
							num2 = 127;
							continue;
						}
						num2 = 111;
						continue;
					}
					case 89:
						goto IL_0EA1;
					case 90:
					{
						char c2;
						switch (c2)
						{
						case 'r':
							text += this.\u1712()[13.0];
							num2 = 29;
							continue;
						case 's':
						case 'u':
							goto IL_0B94;
						case 't':
							text += this.\u1712()[9.0];
							num2 = 77;
							continue;
						case 'v':
							text += this.\u1712()[11.0];
							num2 = 124;
							continue;
						default:
							num2 = 19;
							continue;
						}
						break;
					}
					case 91:
					{
						char c;
						char c2 = c;
						num2 = 99;
						continue;
					}
					case 92:
					{
						int num7;
						byte[] bytes;
						if (!this.\u1712().ContainsKey((double)bytes[num7]))
						{
							num2 = 119;
							continue;
						}
						num7++;
						num2 = 56;
						continue;
					}
					case 93:
						num2 = 22;
						continue;
					case 94:
					{
						char c2;
						if (c2 != 'f')
						{
							num2 = 31;
							continue;
						}
						text += this.\u1712()[12.0];
						num2 = 89;
						continue;
					}
					case 95:
						goto IL_061B;
					case 96:
						goto IL_0D36;
					case 97:
						if (text8.Contains(PdfNamedAction.b("瑷", num)))
						{
							num2 = 135;
							continue;
						}
						goto IL_0C66;
					case 98:
					{
						char c;
						text += this.\u1712()[(double)c];
						num2 = 6;
						continue;
					}
					case 99:
					{
						char c2;
						if (c2 <= 'b')
						{
							num2 = 34;
							continue;
						}
						num2 = 94;
						continue;
					}
					case 100:
					{
						char c4;
						if (c4 != 'n')
						{
							num2 = 123;
							continue;
						}
						text += this.\u1712()[10.0];
						num2 = 82;
						continue;
					}
					case 101:
					{
						char c4;
						if (c4 <= 'b')
						{
							num2 = 93;
							continue;
						}
						num2 = 84;
						continue;
					}
					case 102:
						if ((text7 = text) == null)
						{
							num2 = 49;
							continue;
						}
						goto IL_0930;
					case 103:
					{
						char c2;
						if (c2 != 'n')
						{
							num2 = 12;
							continue;
						}
						text += this.\u1712()[10.0];
						num2 = 74;
						continue;
					}
					case 104:
						if (this.ᜎ().Count > 0)
						{
							num2 = 81;
							continue;
						}
						goto IL_08F8;
					case 105:
						if (!flag)
						{
							num2 = 67;
							continue;
						}
						goto IL_0346;
					case 106:
						goto IL_061B;
					case 107:
						goto IL_061B;
					case 108:
						flag = true;
						num2 = 2;
						continue;
					case 109:
						goto IL_0EA1;
					case 110:
					{
						char c;
						byte[] bytes = Encoding.BigEndianUnicode.GetBytes(new char[] { c });
						bool flag3 = true;
						int num7 = 0;
						num2 = 40;
						continue;
					}
					case 111:
						if (flag)
						{
							num2 = 91;
							continue;
						}
						num2 = 66;
						continue;
					case 112:
						goto IL_0B94;
					case 113:
						goto IL_0ABD;
					case 114:
						goto IL_061B;
					case 115:
					{
						int num4;
						if (this.\u1712().ContainsKey((double)num4))
						{
							num2 = 54;
							continue;
						}
						goto IL_0346;
					}
					case 116:
						goto IL_0C82;
					case 117:
					{
						char c;
						if (this.\u1712().ContainsKey((double)c))
						{
							num2 = 0;
							continue;
						}
						goto IL_0EA1;
					}
					case 118:
						return text;
					case 119:
					{
						bool flag3 = false;
						num2 = 60;
						continue;
					}
					case 120:
						num2 = 100;
						continue;
					case 121:
						goto IL_0EA1;
					case 122:
						goto IL_0D36;
					case 123:
						num2 = 76;
						continue;
					case 124:
						goto IL_0EA1;
					case 125:
						goto IL_0C66;
					case 126:
					{
						int num10 = text4.IndexOf(PdfNamedAction.b("瑷", num));
						text4 = text4.Remove(num10, 1);
						num2 = 9;
						continue;
					}
					case 127:
						num8 = 0;
						num2 = 4;
						continue;
					case 128:
						flag = true;
						num2 = 114;
						continue;
					case 129:
						goto IL_0EA1;
					case 130:
					{
						char c4;
						switch (c4)
						{
						case 'a':
							text += this.\u1712()[7.0];
							num2 = 70;
							continue;
						case 'b':
							text += this.\u1712()[8.0];
							num2 = 46;
							continue;
						default:
							num2 = 41;
							continue;
						}
						break;
					}
					case 131:
						num2 = 104;
						continue;
					case 132:
					{
						char c3;
						text2 = this.\u1712()[(double)c3];
						num2 = 57;
						continue;
					}
					case 133:
						IL_0D90:
						goto IL_061B;
					case 134:
						num2 = 71;
						continue;
					case 135:
					{
						int num11 = text8.IndexOf(PdfNamedAction.b("瑷", num));
						text8 = text8.Remove(num11, 1);
						num2 = 125;
						continue;
					}
					case 136:
						flag = false;
						num2 = 72;
						continue;
					case 137:
						goto IL_0E23;
					case 138:
						if (flag)
						{
							num2 = 73;
							continue;
						}
						num2 = 69;
						continue;
					}
					break;
					IL_0334:
					text = text6;
					num2 = 122;
					continue;
					IL_0346:
					num2 = 79;
					continue;
					IL_0397:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0D90;
					default:
						if (false)
						{
						}
						num2 = 39;
						continue;
					}
					IL_0423:
					num2 = 28;
					continue;
					IL_0492:
					num2 = 138;
					continue;
					IL_0525:
					num2 = 38;
					continue;
					IL_061B:
					num3++;
					num2 = 50;
					continue;
					IL_073B:
					num2 = 37;
					continue;
					IL_08F8:
					num2 = 87;
					continue;
					IL_0930:
					text = text7;
					num2 = 109;
					continue;
					IL_0A3B:
					num3 = 0;
					num2 = 137;
					continue;
					IL_0ABD:
					num2 = 5;
					continue;
					IL_0B19:
					num2 = 88;
					continue;
					IL_0B69:
					num2 = 15;
					continue;
					IL_0B94:
					num2 = 117;
					continue;
					IL_0C66:
					text += text8;
					flag = false;
					num2 = 45;
					continue;
					IL_0C82:
					num2 = 44;
					continue;
					IL_0D36:
					flag = false;
					num2 = 16;
					continue;
					IL_0D49:
					text += text2;
					num2 = 52;
					continue;
					IL_0E23:
					num2 = 7;
					continue;
					IL_0EA1:
					flag = false;
					num2 = 95;
					continue;
					IL_0EFB:
					num2 = 115;
					continue;
					IL_0FC4:
					text += text4;
					num8++;
					num2 = 17;
				}
			}
			return text;
		}
		}
	}

	// Token: 0x06002DBF RID: 11711 RVA: 0x0023A658 File Offset: 0x00239658
	private spr\u22B8 ᜅ()
	{
		int num = 3;
		switch (0)
		{
		default:
			for (;;)
			{
				string text = string.Empty;
				spr\u23E2 spr_u23E = PDFFontViewer.ᜁ(this.ᜇ, PdfNamedAction.b("쒀\ued82\ue684\ue886\ued88\ue28a\ue38c\ue88e", num));
				int num2 = 18;
				for (;;)
				{
					EncodingType encodingType;
					switch (num2)
					{
					case 0:
						goto IL_027C;
					case 1:
						if (encodingType == EncodingType.MacRomanEncoding)
						{
							num2 = 19;
							continue;
						}
						goto IL_0371;
					case 2:
						goto IL_019F;
					case 3:
						if (encodingType != EncodingType.PDFDocEncoding)
						{
							num2 = 11;
							continue;
						}
						goto IL_025C;
					case 4:
						goto IL_0281;
					case 5:
						goto IL_01C7;
					case 6:
						if ((spr_u23E as spr\u1C3E).ᜆ(PdfNamedAction.b("쎀\ue282\uf684\ue286첈\ue58a\uee8c\ue08e\uf590朗ﮔ\uf096", num)))
						{
							num2 = 13;
							continue;
						}
						goto IL_0281;
					case 7:
						if (spr_u23E != null)
						{
							num2 = 21;
							continue;
						}
						goto IL_031B;
					case 8:
						if (encodingType != EncodingType.StandardEncoding)
						{
							num2 = 17;
							continue;
						}
						goto IL_025C;
					case 9:
						num2 = 6;
						continue;
					case 10:
						if (spr_u23E is spr\u2017)
						{
							num2 = 12;
							continue;
						}
						goto IL_031B;
					case 11:
						num2 = 28;
						continue;
					case 12:
						text = (spr_u23E as spr\u2017).ᜅ();
						num2 = 15;
						continue;
					case 13:
					{
						spr\u2017 spr_u = (spr_u23E as spr\u1C3E).ᜈ(PdfNamedAction.b("쎀\ue282\uf684\ue286첈\ue58a\uee8c\ue08e\uf590朗ﮔ\uf096", num)) as spr\u2017;
						num2 = 14;
						continue;
					}
					case 14:
					{
						spr\u2017 spr_u;
						if (spr\u2017.ᜀ(spr_u, null))
						{
							num2 = 23;
							continue;
						}
						goto IL_0281;
					}
					case 15:
						goto IL_031B;
					case 16:
						spr_u23E = (spr_u23E as spr\u1736).ᜅ();
						num2 = 2;
						continue;
					case 17:
						num2 = 1;
						continue;
					case 18:
						if (spr_u23E is spr\u1736)
						{
							num2 = 16;
							continue;
						}
						goto IL_019F;
					case 19:
						goto IL_025C;
					case 20:
						this.\u1719 = new spr\u25E4();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0371;
						default:
							if (false)
							{
							}
							num2 = 29;
							continue;
						}
						break;
					case 21:
						num2 = 10;
						continue;
					case 22:
						if (encodingType == EncodingType.MacExpertEncoding)
						{
							num2 = 20;
							continue;
						}
						goto IL_034D;
					case 23:
					{
						spr\u2017 spr_u;
						text = spr_u.ᜅ();
						num2 = 4;
						continue;
					}
					case 24:
						num2 = 8;
						continue;
					case 25:
						if (spr_u23E is spr\u1C3E)
						{
							num2 = 9;
							continue;
						}
						goto IL_0281;
					case 26:
						this.\u1719 = new spr\u181D();
						num2 = 5;
						continue;
					case 27:
						if (encodingType == EncodingType.MacOsRomanEncoding)
						{
							num2 = 26;
							continue;
						}
						goto IL_01C7;
					case 28:
						if (encodingType != EncodingType.WinAnsiEncoding)
						{
							num2 = 24;
							continue;
						}
						goto IL_025C;
					case 29:
						goto IL_034D;
					}
					break;
					IL_019F:
					num2 = 25;
					continue;
					IL_01C7:
					num2 = 3;
					continue;
					IL_025C:
					if (true)
					{
					}
					this.\u1719 = sprᧄ.ᜀ(encodingType);
					num2 = 0;
					continue;
					IL_0281:
					num2 = 7;
					continue;
					IL_031B:
					encodingType = spr\u2283.ᜉ(text);
					num2 = 22;
					continue;
					IL_034D:
					num2 = 27;
				}
			}
			IL_027C:
			IL_0371:
			return this.\u1719;
		}
	}

	// Token: 0x06002DC0 RID: 11712 RVA: 0x0023A9DC File Offset: 0x002399DC
	public static EncodingType ᜉ(string A_0)
	{
		int num = 5;
		int num2 = 21;
		EncodingType encodingType;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 12;
				continue;
			case 1:
				return encodingType;
			case 2:
				return encodingType;
			case 3:
				spr᱅.᠑ = new Dictionary<string, int>(12)
				{
					{
						PdfNamedAction.b("킂\uf184\ue686\ue788\uef8a\uec8cﶎ\uf590횒ﮔ\uf496\uf698ﾚ\uf49c\uf19e욠", num),
						0
					},
					{
						PdfNamedAction.b("캂\ue484\ue486\udb88\ue48a\ue08c\uee8eﾐ횒ﮔ\uf496\uf698ﾚ\uf49c\uf19e욠", num),
						1
					},
					{
						PdfNamedAction.b("풂\uec84\ue986좈\ue58aﺌ\ue68e풐ﶒ\uf694\uf896ﶘ\uf29a\uf39c\uf89e", num),
						2
					},
					{
						PdfNamedAction.b("펂솄솆춈\ue48a\uee8c쪎ﾐ\uf092杖\uf396\uf098\uf59a煮", num),
						3
					},
					{
						PdfNamedAction.b("캂\ue484\ue486첈\uf38aﶌ\uea8e\ue390\ue792킔練滛\uf49a列\uf69e쾠쒢", num),
						4
					},
					{
						PdfNamedAction.b("솂\uec84\ue086첈\ue58a\ue98c\ue68e\uf090ﶒ킔練滛\uf49a列\uf69e쾠쒢", num),
						5
					},
					{
						PdfNamedAction.b("솂\uec84\ue086첈\ue58a\ue98c\ue68e\uf090ﶒ킔練滛\uf49a列\uf69e쾠쒢\uf2a4좦\ueba8\ue4aa\ue0ac", num),
						6
					},
					{
						PdfNamedAction.b("잂\uec84\ue186\uef88\uee8aﾌ\uea8eﾐ\uf092\uf094\ue496\udc98\uf59aﺜ\uf09e얠쪢쮤삦", num),
						7
					},
					{
						PdfNamedAction.b("삂좄\ue686麗캊\ue38c\uec8eﺐ\uf792ﲔ練ﺘ", num),
						8
					},
					{
						PdfNamedAction.b("킂ﲄ\uea86\ueb88\ue48a\ue18c쪎ﾐ\uf092杖\uf396\uf098\uf59a煮", num),
						9
					},
					{
						PdfNamedAction.b("\ud982\ue484\uf786\uef88쾊\ue48c\ue18e\uf690\uf192\uf494\ue396\uea98\ude9a\uf39cﲞ캠잢첤즦캨", num),
						10
					},
					{
						PdfNamedAction.b("춂\uea84\ue986\uec88", num),
						11
					}
				};
				num2 = 20;
				continue;
			case 4:
				if (spr᱅.᠑ != null)
				{
					goto IL_02F5;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return encodingType;
				default:
					if (false)
					{
					}
					num2 = 3;
					continue;
				}
				break;
			case 5:
				return encodingType;
			case 6:
				return encodingType;
			case 7:
				return encodingType;
			case 8:
				return encodingType;
			case 9:
				return encodingType;
			case 10:
				return encodingType;
			case 11:
				return encodingType;
			case 12:
			{
				int num3;
				switch (num3)
				{
				case 0:
					encodingType = EncodingType.StandardEncoding;
					num2 = 7;
					continue;
				case 1:
					encodingType = EncodingType.MacRomanEncoding;
					num2 = 9;
					continue;
				case 2:
					encodingType = EncodingType.WinAnsiEncoding;
					num2 = 5;
					continue;
				case 3:
					encodingType = EncodingType.PDFDocEncoding;
					num2 = 10;
					continue;
				case 4:
					encodingType = EncodingType.MacExpertEncoding;
					num2 = 6;
					continue;
				case 5:
					encodingType = EncodingType.BigEndianEncoding;
					num2 = 11;
					continue;
				case 6:
					encodingType = EncodingType.BigEndianEncodingWoBOM;
					num2 = 18;
					continue;
				case 7:
					encodingType = EncodingType.DifferencesEncoding;
					num2 = 8;
					continue;
				case 8:
					encodingType = EncodingType.CMapEncoding;
					num2 = 19;
					continue;
				case 9:
					encodingType = EncodingType.SymbolEncoding;
					num2 = 1;
					continue;
				case 10:
					encodingType = EncodingType.ZapfDingbatsEncoding;
					if (true)
					{
					}
					num2 = 17;
					continue;
				case 11:
					encodingType = EncodingType.None;
					num2 = 2;
					continue;
				default:
					num2 = 15;
					continue;
				}
				break;
			}
			case 13:
			{
				int num3;
				if (spr᱅.᠑.TryGetValue(A_0, out num3))
				{
					num2 = 0;
					continue;
				}
				goto IL_028E;
			}
			case 14:
				return encodingType;
			case 15:
				num2 = 16;
				continue;
			case 16:
				goto IL_028E;
			case 17:
				return encodingType;
			case 18:
				return encodingType;
			case 19:
				return encodingType;
			case 20:
				goto IL_02F5;
			case 22:
				num2 = 4;
				continue;
			}
			if (A_0 != null)
			{
				num2 = 22;
				continue;
			}
			IL_028E:
			encodingType = EncodingType.WinAnsiEncoding;
			num2 = 14;
			continue;
			IL_02F5:
			num2 = 13;
		}
		return encodingType;
	}

	// Token: 0x06002DC1 RID: 11713 RVA: 0x0023AD58 File Offset: 0x00239D58
	private string ᜈ(string A_0)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			string text;
			for (;;)
			{
				text = string.Empty;
				int num2 = 29;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						if (this.\u1719 == null)
						{
							num2 = 7;
							continue;
						}
						num3 = 0;
						num2 = 13;
						continue;
					case 1:
					{
						string text2;
						if (text2 != PdfNamedAction.b("\uea87ﾉ\ue08b\ue28d\uf58f\ue691", num))
						{
							num2 = 28;
							continue;
						}
						if (true)
						{
						}
						text += A_0[num3];
						num2 = 9;
						continue;
					}
					case 2:
						num2 = 24;
						continue;
					case 3:
						goto IL_018B;
					case 4:
					{
						if (num3 >= A_0.Length)
						{
							num2 = 22;
							continue;
						}
						string text2 = this.\u1719.ᜀ((int)A_0[num3]);
						num2 = 1;
						continue;
					}
					case 5:
						goto IL_0226;
					case 6:
						num2 = 21;
						continue;
					case 7:
						return A_0;
					case 8:
						this.\u1719 = this.ᜅ();
						num2 = 18;
						continue;
					case 9:
						goto IL_018B;
					case 10:
					{
						int[] array;
						if (array[0] == 160)
						{
							num2 = 19;
							continue;
						}
						text += (char)array[0];
						num2 = 20;
						continue;
					}
					case 11:
						goto IL_018B;
					case 12:
						num2 = 10;
						continue;
					case 13:
						goto IL_0226;
					case 14:
					{
						int[] array;
						if (array.Length > 0)
						{
							num2 = 2;
							continue;
						}
						goto IL_0140;
					}
					case 15:
					{
						int num4;
						if (num4 == 32)
						{
							num2 = 25;
							continue;
						}
						int num5;
						num5++;
						num2 = 27;
						continue;
					}
					case 16:
						num2 = 14;
						continue;
					case 17:
					{
						int[] array;
						if (array != null)
						{
							num2 = 16;
							continue;
						}
						goto IL_0140;
					}
					case 18:
						goto IL_02B5;
					case 19:
					{
						int[] array;
						int[] array2 = array;
						int num5 = 0;
						num2 = 26;
						continue;
					}
					case 20:
						goto IL_018B;
					case 21:
						goto IL_018B;
					case 22:
						return text;
					case 23:
					{
						int num5;
						int[] array2;
						if (num5 >= array2.Length)
						{
							num2 = 6;
							continue;
						}
						int num4 = array2[num5];
						num2 = 15;
						continue;
					}
					case 24:
					{
						int[] array;
						if (array[0] != 0)
						{
							num2 = 12;
							continue;
						}
						goto IL_0140;
					}
					case 25:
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
							int num4;
							text += (char)num4;
							break;
						}
						}
						num2 = 3;
						continue;
					case 26:
						goto IL_0163;
					case 27:
						goto IL_0163;
					case 28:
					{
						string text2;
						int[] array = sprẈ.ᜁ(text2);
						num2 = 17;
						continue;
					}
					case 29:
						if (this.\u1719 == null)
						{
							num2 = 8;
							continue;
						}
						goto IL_02B5;
					}
					break;
					IL_0140:
					text += A_0[num3];
					num2 = 11;
					continue;
					IL_0163:
					num2 = 23;
					continue;
					IL_018B:
					num3++;
					num2 = 5;
					continue;
					IL_0226:
					num2 = 4;
					continue;
					IL_02B5:
					num2 = 0;
				}
			}
			return text;
		}
		}
	}

	// Token: 0x06002DC2 RID: 11714 RVA: 0x0023B0E8 File Offset: 0x0023A0E8
	private string ᜀ(char A_0, string A_1)
	{
		switch (0)
		{
		default:
		{
			string text;
			for (;;)
			{
				text = string.Empty;
				int[] array = sprẈ.ᜁ(A_1);
				int num = 9;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						int num2;
						if (num2 == 32)
						{
							num = 3;
							continue;
						}
						int num3;
						num3++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0124;
						default:
							if (false)
							{
							}
							num = 16;
							continue;
						}
						break;
					}
					case 1:
						if (array[0] == 160)
						{
							num = 10;
							continue;
						}
						text += (char)array[0];
						num = 11;
						continue;
					case 2:
						num = 8;
						continue;
					case 3:
					{
						int num2;
						text += (char)num2;
						num = 4;
						continue;
					}
					case 4:
						goto IL_00CA;
					case 5:
					{
						int num3;
						int[] array2;
						if (num3 >= array2.Length)
						{
							num = 2;
							continue;
						}
						int num2 = array2[num3];
						num = 0;
						continue;
					}
					case 6:
						if (array[0] != 0)
						{
							num = 12;
							continue;
						}
						goto IL_014B;
					case 7:
						goto IL_0089;
					case 8:
						goto IL_013E;
					case 9:
						if (array != null)
						{
							num = 14;
							continue;
						}
						goto IL_014B;
					case 10:
					{
						int[] array2 = array;
						int num3 = 0;
						num = 7;
						continue;
					}
					case 11:
						goto IL_010D;
					case 12:
						num = 1;
						continue;
					case 13:
						if (array.Length > 0)
						{
							goto IL_0124;
						}
						goto IL_014B;
					case 14:
						num = 13;
						continue;
					case 15:
						num = 6;
						continue;
					case 16:
						goto IL_0089;
					case 17:
						return text;
					}
					break;
					IL_0089:
					num = 5;
					continue;
					IL_0124:
					num = 15;
					continue;
					IL_014B:
					text += A_0.ToString();
					num = 17;
				}
			}
			IL_00CA:
			IL_010D:
			return text;
			IL_013E:
			if (true)
			{
			}
			return text;
		}
		}
	}

	// Token: 0x06002DC3 RID: 11715 RVA: 0x0023B304 File Offset: 0x0023A304
	private string ᜇ(string A_0)
	{
		int num = 7;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		A_0 = A_0.Replace(PdfNamedAction.b("辄", num), "");
		A_0 = A_0.Replace(PdfNamedAction.b("袄", num), "");
		return A_0;
	}

	// Token: 0x06002DC4 RID: 11716 RVA: 0x0023B380 File Offset: 0x0023A380
	internal string ᜍ(string A_0)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 26;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					A_0 = A_0.Replace(PdfNamedAction.b("≽\ue27f", num), '\b'.ToString());
					num2 = 31;
					continue;
				case 1:
					if (A_0.Contains(PdfNamedAction.b("≽西", num)))
					{
						num2 = 9;
						continue;
					}
					return A_0;
				case 2:
					if (A_0.Contains(PdfNamedAction.b("≽\ue67f", num)))
					{
						num2 = 18;
						continue;
					}
					goto IL_027B;
				case 3:
					if (true)
					{
					}
					goto IL_0214;
				case 4:
					if (A_0.Contains(PdfNamedAction.b("≽\ua97f", num)))
					{
						num2 = 19;
						continue;
					}
					goto IL_03B4;
				case 5:
					if (A_0.Contains(PdfNamedAction.b("≽\ue27f", num)))
					{
						num2 = 0;
						continue;
					}
					goto IL_04B3;
				case 6:
					if (A_0.Contains(PdfNamedAction.b("≽\uf47f", num)))
					{
						num2 = 28;
						continue;
					}
					goto IL_010F;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01EA;
					default:
						if (false)
						{
						}
						A_0 = A_0.Replace(PdfNamedAction.b("≽\ua87f", num), PdfNamedAction.b("噽", num));
						num2 = 29;
						continue;
					}
					break;
				case 8:
					A_0 = A_0.Replace(PdfNamedAction.b("≽\uee7f", num), '\n'.ToString());
					num2 = 20;
					continue;
				case 9:
					A_0 = A_0.Replace(PdfNamedAction.b("≽西", num), PdfNamedAction.b("睽", num));
					num2 = 25;
					continue;
				case 10:
					A_0 = A_0.Replace(PdfNamedAction.b("≽\uee7f", num), '\n'.ToString());
					num2 = 22;
					continue;
				case 11:
					goto IL_0176;
				case 12:
					A_0 = A_0.Replace(PdfNamedAction.b("≽詿", num), PdfNamedAction.b("瑽", num));
					num2 = 11;
					continue;
				case 13:
					goto IL_01EA;
				case 14:
					A_0 = A_0.Replace(PdfNamedAction.b("≽赿", num), PdfNamedAction.b("獽", num));
					num2 = 15;
					continue;
				case 15:
					goto IL_01DE;
				case 16:
					if (A_0.Contains(PdfNamedAction.b("≽\uee7f", num)))
					{
						num2 = 10;
						continue;
					}
					goto IL_047D;
				case 17:
					A_0 = A_0.Replace(PdfNamedAction.b("≽衿", num), PdfNamedAction.b("白", num));
					num2 = 3;
					continue;
				case 18:
					A_0 = A_0.Replace(PdfNamedAction.b("≽\ue67f", num), '\f'.ToString());
					num2 = 23;
					continue;
				case 19:
					A_0 = A_0.Replace(PdfNamedAction.b("≽\ua97f", num), PdfNamedAction.b("坽", num));
					num2 = 21;
					continue;
				case 20:
					goto IL_0323;
				case 21:
					goto IL_03B4;
				case 22:
					goto IL_047D;
				case 23:
					goto IL_027B;
				case 24:
					if (A_0.Contains(PdfNamedAction.b("≽\uee7f", num)))
					{
						num2 = 8;
						continue;
					}
					goto IL_0323;
				case 25:
					return A_0;
				case 27:
					if (A_0.Contains(PdfNamedAction.b("≽衿", num)))
					{
						num2 = 17;
						continue;
					}
					goto IL_0214;
				case 28:
					A_0 = A_0.Replace(PdfNamedAction.b("≽\uf47f", num), '\t'.ToString());
					num2 = 30;
					continue;
				case 29:
					goto IL_04E9;
				case 30:
					goto IL_010F;
				case 31:
					goto IL_04B3;
				case 32:
					if (A_0.Contains(PdfNamedAction.b("≽赿", num)))
					{
						num2 = 14;
						continue;
					}
					goto IL_01DE;
				}
				if (A_0.Contains(PdfNamedAction.b("≽\ua87f", num)))
				{
					num2 = 7;
					continue;
				}
				goto IL_04E9;
				IL_010F:
				num2 = 16;
				continue;
				IL_0176:
				num2 = 27;
				continue;
				IL_01EA:
				if (A_0.Contains(PdfNamedAction.b("≽詿", num)))
				{
					num2 = 12;
					continue;
				}
				goto IL_0176;
				IL_01DE:
				num2 = 13;
				continue;
				IL_0214:
				num2 = 1;
				continue;
				IL_027B:
				num2 = 24;
				continue;
				IL_0323:
				num2 = 5;
				continue;
				IL_03B4:
				num2 = 2;
				continue;
				IL_047D:
				num2 = 32;
				continue;
				IL_04B3:
				num2 = 6;
				continue;
				IL_04E9:
				num2 = 4;
			}
			return A_0;
		}
		}
	}

	// Token: 0x06002DC5 RID: 11717 RVA: 0x0023B8E0 File Offset: 0x0023A8E0
	private string ᜄ(string A_0, bool A_1)
	{
		int num = 16;
		if (true)
		{
		}
		string text;
		for (;;)
		{
			text = A_0;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return text;
				case 1:
					goto IL_01C7;
				case 2:
					goto IL_005F;
				case 3:
					if (text.Contains(PdfNamedAction.b("튍릏", num)))
					{
						num2 = 12;
						continue;
					}
					goto IL_016F;
				case 4:
					goto IL_011C;
				case 5:
					return text;
				case 6:
					if (text.Contains(PdfNamedAction.b("튍鶏", num)))
					{
						num2 = 7;
						continue;
					}
					goto IL_011C;
				case 7:
					text = text.Replace(PdfNamedAction.b("튍鶏", num), "");
					num2 = 4;
					continue;
				case 8:
					goto IL_016F;
				case 9:
					text = text.Replace(PdfNamedAction.b("튍骏", num), "");
					num2 = 0;
					continue;
				case 10:
					if (text.Contains(PdfNamedAction.b("튍뢏", num)))
					{
						num2 = 13;
						continue;
					}
					goto IL_01C7;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005F;
					default:
						if (false)
						{
						}
						text = this.ᜍ(A_0);
						num2 = 5;
						continue;
					}
					break;
				case 12:
					text = text.Replace(PdfNamedAction.b("튍릏", num), PdfNamedAction.b("Ɥ", num));
					num2 = 8;
					continue;
				case 13:
					text = text.Replace(PdfNamedAction.b("튍뢏", num), PdfNamedAction.b("ꚍ", num));
					num2 = 1;
					continue;
				case 14:
					if (A_0.Contains(PdfNamedAction.b("튍骏", num)))
					{
						num2 = 9;
						continue;
					}
					return text;
				}
				break;
				IL_005F:
				if (!A_1)
				{
					num2 = 11;
					continue;
				}
				num2 = 10;
				continue;
				IL_011C:
				num2 = 14;
				continue;
				IL_016F:
				num2 = 6;
				continue;
				IL_01C7:
				num2 = 3;
			}
		}
		return text;
	}

	// Token: 0x06002DC6 RID: 11718 RVA: 0x0023BB18 File Offset: 0x0023AB18
	private Dictionary<double, string> ᜄ()
	{
		int num = 16;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0A9C:
			num2 = 61;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_0187;
			}
			break;
		}
		Dictionary<double, string> dictionary;
		for (;;)
		{
			IL_0038:
			string @string;
			int num3;
			double num5;
			int num8;
			List<string> list;
			int num9;
			string text;
			int num10;
			double num14;
			int num18;
			double num19;
			int num20;
			double num30;
			switch (num2)
			{
			case 0:
				goto IL_0A0C;
			case 1:
				if (this.ᜇ.ᜆ(PdfNamedAction.b("\uda8dﾏ작望ﾕﮗ\uf599\uf89bﮝ", num)))
				{
					num2 = 50;
					continue;
				}
				return dictionary;
			case 2:
			{
				int num4;
				num3 = @string.IndexOf(PdfNamedAction.b("\uec8d\uf58f\uf591ﶓ\uf895流ﲙﾛ\uf69d솟킡", num), num4);
				num2 = 34;
				continue;
			}
			case 3:
				goto IL_087E;
			case 4:
				goto IL_09E4;
			case 5:
				if (!dictionary.ContainsKey(num5))
				{
					num2 = 42;
					continue;
				}
				goto IL_0901;
			case 6:
				goto IL_053E;
			case 7:
			{
				sprᩏ sprᩏ;
				sprᩏ.ᜅ();
				@string = Encoding.UTF8.GetString(sprᩏ.ᜃ(), 0, sprᩏ.ᜃ().Length);
				bool flag = false;
				bool flag2 = false;
				int num6 = @string.IndexOf(PdfNamedAction.b("\uec8d\uf58f\uf591ﶓ\uf895ﮗ\uf799ﶛ\uee9d", num));
				int num7 = @string.IndexOf(PdfNamedAction.b("\ueb8dﺏ\uf691\uf793ﮕ聯\uea99", num));
				int num4 = num6;
				num3 = num6;
				num8 = num7;
				num2 = 66;
				continue;
			}
			case 8:
				if (!dictionary.ContainsKey((double)long.Parse(list[num9], NumberStyles.HexNumber)))
				{
					num2 = 76;
					continue;
				}
				goto IL_029B;
			case 9:
			{
				bool flag;
				if (flag)
				{
					num2 = 13;
					continue;
				}
				goto IL_0842;
			}
			case 10:
			{
				bool flag2;
				if (flag2)
				{
					num2 = 79;
					continue;
				}
				num2 = 9;
				continue;
			}
			case 11:
				num2 = 39;
				continue;
			case 12:
				goto IL_039F;
			case 13:
			{
				char[] array = new char[] { '\n', '\r' };
				string[] array2 = text.Split(array);
				num10 = 0;
				num2 = 12;
				continue;
			}
			case 14:
				goto IL_0C00;
			case 15:
				goto IL_0901;
			case 16:
			{
				sprᩏ sprᩏ;
				if (sprᩏ != null)
				{
					num2 = 7;
					continue;
				}
				return dictionary;
			}
			case 17:
				goto IL_0C00;
			case 18:
			{
				double num11;
				if (num5 > num11)
				{
					num2 = 81;
					continue;
				}
				double num13;
				double num12 = num13 + num14;
				string text2 = ((int)num12).ToString(PdfNamedAction.b("\uf68d", num));
				double num15 = (double)long.Parse(text2, NumberStyles.HexNumber);
				char c = (char)num15;
				num2 = 5;
				continue;
			}
			case 19:
			{
				bool flag2;
				if (!flag2)
				{
					num2 = 11;
					continue;
				}
				goto IL_067C;
			}
			case 20:
				num2 = 44;
				continue;
			case 21:
			{
				int num16;
				int num17;
				if (num16 >= num17)
				{
					num2 = 40;
					continue;
				}
				string text3;
				char c2 = (char)long.Parse(text3.Substring(0, 4), NumberStyles.HexNumber);
				text3 = text3.Substring(4);
				string text4;
				text4 += c2.ToString();
				num16++;
				num2 = 63;
				continue;
			}
			case 22:
			{
				bool flag2 = false;
				int num6;
				num3 = num6;
				int num4 = num6;
				int num7;
				num8 = num7;
				num2 = 25;
				continue;
			}
			case 23:
				if (list.Count > 1)
				{
					num2 = 71;
					continue;
				}
				goto IL_087E;
			case 24:
				goto IL_0A0C;
			case 25:
				goto IL_05FB;
			case 26:
			{
				spr\u23E2 spr_u23E;
				if (spr_u23E is spr\u1736)
				{
					num2 = 41;
					continue;
				}
				sprᩏ sprᩏ = spr_u23E as sprᩏ;
				num2 = 14;
				continue;
			}
			case 27:
			{
				bool flag = false;
				num2 = 73;
				continue;
			}
			case 28:
				goto IL_09E4;
			case 29:
				goto IL_039F;
			case 30:
				goto IL_0842;
			case 31:
				if (!dictionary.ContainsKey((double)long.Parse(list[0], NumberStyles.HexNumber)))
				{
					num2 = 74;
					continue;
				}
				goto IL_099D;
			case 32:
				goto IL_033F;
			case 33:
				if (list.Count > 1)
				{
					num2 = 20;
					continue;
				}
				goto IL_099D;
			case 34:
			{
				if (num3 < 0)
				{
					num2 = 22;
					continue;
				}
				num8 = @string.IndexOf(PdfNamedAction.b("\ueb8dﺏ\uf691\uf693\uf095ﮗ\uf299ﶛ\uec9d", num), num3);
				int num4 = num8;
				bool flag2 = true;
				num2 = 35;
				continue;
			}
			case 35:
				goto IL_05FB;
			case 36:
			{
				string[] array3;
				if (num18 >= array3.Length)
				{
					num2 = 43;
					continue;
				}
				list = spr\u2283.ᜄ(array3[num18]);
				num2 = 33;
				continue;
			}
			case 37:
			{
				double num11;
				if (num19 > num11)
				{
					num2 = 49;
					continue;
				}
				List<string> list2;
				string text5 = list2[num20];
				double num21 = (double)Convert.ToInt64(text5, 16);
				double num22 = num21;
				string text6 = ((int)num22).ToString(PdfNamedAction.b("\uf68d", num));
				double num23 = (double)long.Parse(text6, NumberStyles.HexNumber);
				char c3 = (char)num23;
				num2 = 67;
				continue;
			}
			case 38:
				goto IL_087E;
			case 39:
			{
				bool flag;
				if (flag)
				{
					num2 = 53;
					continue;
				}
				return dictionary;
			}
			case 40:
			{
				string text4;
				dictionary.Add((double)long.Parse(list[0], NumberStyles.HexNumber), text4.ToString());
				num2 = 54;
				continue;
			}
			case 41:
			{
				spr\u23E2 spr_u23E;
				sprᩏ sprᩏ = (spr_u23E as spr\u1736).ᜅ() as sprᩏ;
				num2 = 17;
				continue;
			}
			case 42:
			{
				char c;
				dictionary.Add(num5, c.ToString());
				num2 = 15;
				continue;
			}
			case 43:
				num2 = 30;
				continue;
			case 44:
				if (list[1].Length > 4)
				{
					num2 = 56;
					continue;
				}
				num2 = 31;
				continue;
			case 45:
				goto IL_0842;
			case 46:
				num2 = 45;
				continue;
			case 47:
			{
				char c3;
				dictionary.Add(num19, c3.ToString());
				num2 = 58;
				continue;
			}
			case 48:
				goto IL_0275;
			case 49:
				num2 = 57;
				continue;
			case 50:
			{
				spr\u23E2 spr_u23E = this.ᜇ.ᜈ(PdfNamedAction.b("\uda8dﾏ작望ﾕﮗ\uf599\uf89bﮝ", num));
				num2 = 26;
				continue;
			}
			case 51:
			{
				string[] array2;
				if (array2[num10].Contains(PdfNamedAction.b("햍", num)))
				{
					num2 = 70;
					continue;
				}
				list = spr\u2283.ᜄ(array2[num10]);
				num2 = 52;
				continue;
			}
			case 52:
				if (list.Count == 3)
				{
					num2 = 64;
					continue;
				}
				goto IL_0A9C;
			case 53:
				goto IL_067C;
			case 54:
				goto IL_099D;
			case 55:
			{
				int num24 = list.Count / 2;
				num9 = 0;
				num2 = 0;
				continue;
			}
			case 56:
			{
				string text3 = list[1];
				text3 = text3.Replace(PdfNamedAction.b("꺍", num), "");
				string text4 = "";
				int num17 = text3.Length / 4;
				int num16 = 0;
				num2 = 6;
				continue;
			}
			case 57:
				goto IL_087E;
			case 58:
				goto IL_0C23;
			case 59:
				goto IL_061F;
			case 60:
				goto IL_061F;
			case 61:
				if (list.Count > 1)
				{
					num2 = 55;
					continue;
				}
				goto IL_087E;
			case 62:
			{
				int num25;
				if (num25 < 0)
				{
					num2 = 27;
					continue;
				}
				int num4;
				int num26 = @string.IndexOf(PdfNamedAction.b("\ueb8dﺏ\uf691\uf693\uf095\uea97ﮙ\uf29b劣얟", num), num4 + 5);
				num3 = num25;
				num8 = num26;
				num4 = num8;
				bool flag = true;
				num2 = 32;
				continue;
			}
			case 63:
				goto IL_053E;
			case 64:
			{
				double num27 = (double)long.Parse(list[0], NumberStyles.HexNumber);
				double num11 = (double)long.Parse(list[1], NumberStyles.HexNumber);
				string text7 = list[2];
				double num13 = (double)Convert.ToInt64(text7, 16);
				num5 = num27;
				num14 = 0.0;
				num2 = 60;
				continue;
			}
			case 65:
			{
				bool flag2;
				if (!flag2)
				{
					num2 = 78;
					continue;
				}
				goto IL_033F;
			}
			case 66:
				goto IL_0842;
			case 67:
				if (!dictionary.ContainsKey(num19))
				{
					num2 = 47;
					continue;
				}
				goto IL_0C23;
			case 68:
			{
				bool flag;
				if (!flag)
				{
					num2 = 2;
					continue;
				}
				goto IL_05FB;
			}
			case 69:
			{
				string[] array2;
				if (num10 >= array2.Length)
				{
					num2 = 46;
					continue;
				}
				num2 = 51;
				continue;
			}
			case 70:
			{
				string[] array2;
				int num28 = array2[num10].IndexOf(PdfNamedAction.b("햍", num));
				int num29 = array2[num10].IndexOf(PdfNamedAction.b("펍", num));
				List<string> list2 = new List<string>();
				string text8 = array2[num10].Substring(num28, num29 - num28);
				list2 = spr\u2283.ᜄ(text8);
				list = spr\u2283.ᜄ(array2[num10]);
				num2 = 23;
				continue;
			}
			case 71:
			{
				double num27 = (double)long.Parse(list[0], NumberStyles.HexNumber);
				double num11 = (double)long.Parse(list[1], NumberStyles.HexNumber);
				num20 = 0;
				num19 = num27;
				num30 = 0.0;
				num2 = 80;
				continue;
			}
			case 72:
				goto IL_029B;
			case 73:
				goto IL_033F;
			case 74:
			{
				char c4 = (char)long.Parse(list[1], NumberStyles.HexNumber);
				dictionary.Add((double)long.Parse(list[0], NumberStyles.HexNumber), c4.ToString());
				num2 = 75;
				continue;
			}
			case 75:
				goto IL_099D;
			case 76:
			{
				if (true)
				{
				}
				int num24;
				char c5 = (char)long.Parse(list[num24 + num9], NumberStyles.HexNumber);
				dictionary.Add((double)long.Parse(list[num9], NumberStyles.HexNumber), c5.ToString());
				num2 = 72;
				continue;
			}
			case 77:
			{
				int num24;
				if (num9 >= num24)
				{
					num2 = 3;
					continue;
				}
				num2 = 8;
				continue;
			}
			case 78:
			{
				int num4;
				int num25 = @string.IndexOf(PdfNamedAction.b("\uec8d\uf58f\uf591ﶓ\uf895流ﲙ\uee9bﾝ캟얡솣", num), num4);
				num2 = 62;
				continue;
			}
			case 79:
			{
				char[] array4 = new char[] { '\n', '\r' };
				string[] array3 = text.Split(array4);
				num18 = 0;
				num2 = 4;
				continue;
			}
			case 80:
				goto IL_0275;
			case 81:
				num2 = 38;
				continue;
			}
			goto IL_0187;
			IL_0275:
			num2 = 37;
			continue;
			IL_029B:
			num9++;
			num2 = 24;
			continue;
			IL_033F:
			num2 = 19;
			continue;
			IL_039F:
			num2 = 69;
			continue;
			IL_053E:
			num2 = 21;
			continue;
			IL_05FB:
			num2 = 65;
			continue;
			IL_061F:
			num2 = 18;
			continue;
			IL_067C:
			text = @string.Substring(num3, num8 - num3);
			list = new List<string>();
			num2 = 10;
			continue;
			IL_0842:
			num2 = 68;
			continue;
			IL_087E:
			num10++;
			num2 = 29;
			continue;
			IL_0901:
			num5 += 1.0;
			num14 += 1.0;
			num2 = 59;
			continue;
			IL_099D:
			num18++;
			num2 = 28;
			continue;
			IL_09E4:
			num2 = 36;
			continue;
			IL_0A0C:
			num2 = 77;
			continue;
			IL_0C00:
			num2 = 16;
			continue;
			IL_0C23:
			num19 += 1.0;
			num30 += 1.0;
			num20++;
			num2 = 48;
		}
		return dictionary;
		IL_0187:
		dictionary = new Dictionary<double, string>();
		num2 = 1;
		goto IL_0038;
	}

	// Token: 0x06002DC7 RID: 11719 RVA: 0x0023C77C File Offset: 0x0023B77C
	private Dictionary<string, string> ᜃ()
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			Dictionary<string, string> dictionary;
			for (;;)
			{
				dictionary = new Dictionary<string, string>();
				spr\u1C3E spr_u1C3E = null;
				int num2 = 24;
				for (;;)
				{
					spr\u2077 spr_u;
					spr\u2077 spr_u2;
					int num3;
					int num4;
					switch (num2)
					{
					case 0:
						spr_u = spr_u1C3E.ᜈ(PdfNamedAction.b("쑿\ueb81\ue283\ue085\ued87\uf889\ue98b\ue08d\uf38f\uf791\ue793", num)) as spr\u2077;
						goto IL_03C6;
					case 1:
						if (!(spr_u1C3E.ᜈ(PdfNamedAction.b("쑿\ueb81\ue283\ue085\ued87\uf889\ue98b\ue08d\uf38f\uf791\ue793", num)) is spr\u1736))
						{
							num2 = 17;
							continue;
						}
						num2 = 19;
						continue;
					case 2:
						goto IL_01F4;
					case 3:
						if (this.ᜇ.ᜈ(PdfNamedAction.b("앿\uec81\ue783\ue985\uec87\ue389\ue28b\ue98d", num)) is spr\u1C3E)
						{
							num2 = 20;
							continue;
						}
						goto IL_0246;
					case 4:
						goto IL_01F4;
					case 5:
						goto IL_02B1;
					case 6:
						goto IL_0316;
					case 7:
						goto IL_02B1;
					case 8:
						goto IL_02D6;
					case 9:
					{
						string text = (spr_u2.ᜂ(num3) as spr\u2017).ᜅ();
						dictionary.Add(num4.ToString(), spr\u1B78.ᜀ(text));
						num4++;
						num2 = 2;
						continue;
					}
					case 10:
						num2 = 18;
						continue;
					case 11:
						goto IL_0246;
					case 12:
						spr_u1C3E = (this.ᜇ.ᜈ(PdfNamedAction.b("앿\uec81\ue783\ue985\uec87\ue389\ue28b\ue98d", num)) as spr\u1736).ᜅ() as spr\u1C3E;
						num2 = 14;
						continue;
					case 13:
						num4 = (spr_u2.ᜂ(num3) as spr\u22BC).ᜀ();
						num2 = 4;
						continue;
					case 14:
						goto IL_0246;
					case 15:
					{
						if (num3 >= spr_u2.ᜈ())
						{
							num2 = 8;
							continue;
						}
						string text = string.Empty;
						num2 = 23;
						continue;
					}
					case 16:
						num2 = 25;
						continue;
					case 17:
						num2 = 0;
						continue;
					case 18:
						if (!spr_u1C3E.ᜆ(PdfNamedAction.b("쑿\ueb81\ue283\ue085\ued87\uf889\ue98b\ue08d\uf38f\uf791\ue793", num)))
						{
							num2 = 6;
							continue;
						}
						num2 = 1;
						continue;
					case 19:
						spr_u = (spr_u1C3E.ᜈ(PdfNamedAction.b("쑿\ueb81\ue283\ue085\ued87\uf889\ue98b\ue08d\uf38f\uf791\ue793", num)) as spr\u1736).ᜅ() as spr\u2077;
						goto IL_03C6;
					case 20:
						spr_u1C3E = this.ᜇ.ᜈ(PdfNamedAction.b("앿\uec81\ue783\ue985\uec87\ue389\ue28b\ue98d", num)) as spr\u1C3E;
						num2 = 11;
						continue;
					case 21:
						if (spr_u2.ᜂ(num3) is spr\u2017)
						{
							num2 = 9;
							continue;
						}
						goto IL_01F4;
					case 22:
						if (spr_u1C3E == null)
						{
							goto IL_0395;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0395;
						default:
							if (false)
							{
							}
							num2 = 10;
							continue;
						}
						break;
					case 23:
						if (spr_u2.ᜂ(num3) is spr\u22BC)
						{
							num2 = 13;
							continue;
						}
						num2 = 21;
						continue;
					case 24:
						if (this.ᜇ.ᜆ(PdfNamedAction.b("앿\uec81\ue783\ue985\uec87\ue389\ue28b\ue98d", num)))
						{
							num2 = 16;
							continue;
						}
						return dictionary;
					case 25:
						if (this.ᜇ.ᜈ(PdfNamedAction.b("앿\uec81\ue783\ue985\uec87\ue389\ue28b\ue98d", num)) is spr\u1736)
						{
							num2 = 12;
							continue;
						}
						num2 = 3;
						continue;
					}
					break;
					IL_01F4:
					num3++;
					num2 = 5;
					continue;
					IL_0246:
					num2 = 22;
					continue;
					IL_02B1:
					num2 = 15;
					continue;
					IL_03C6:
					spr_u2 = spr_u;
					num4 = 0;
					num3 = 0;
					num2 = 7;
				}
			}
			IL_02D6:
			return dictionary;
			IL_0316:
			IL_0395:
			if (true)
			{
			}
			return dictionary;
		}
		}
	}

	// Token: 0x06002DC8 RID: 11720 RVA: 0x0023CB68 File Offset: 0x0023BB68
	private void ᜂ()
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			for (;;)
			{
				if (true)
				{
				}
				int num3;
				InstalledFontCollection installedFontCollection;
				switch (num2)
				{
				case 0:
					goto IL_0084;
				case 1:
				{
					int num4;
					if (num3 >= num4)
					{
						num2 = 5;
						continue;
					}
					goto IL_009C;
				}
				case 3:
					goto IL_0084;
				case 4:
				{
					installedFontCollection = new InstalledFontCollection();
					int num4 = installedFontCollection.Families.Length;
					spr\u2283.ᜌ = new Dictionary<string, string>();
					num3 = 0;
					num2 = 3;
					continue;
				}
				case 5:
					return;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_009C:
					string name = installedFontCollection.Families[num3].Name;
					spr\u2283.ᜌ.Add(name.Replace(PdfNamedAction.b("권", num), ""), name);
					num3++;
					num2 = 0;
					continue;
				}
				default:
					if (false)
					{
					}
					if (spr\u2283.ᜌ == null)
					{
						num2 = 4;
						continue;
					}
					return;
				}
				IL_0084:
				num2 = 1;
			}
			return;
		}
		}
	}

	// Token: 0x06002DC9 RID: 11721 RVA: 0x0023CC84 File Offset: 0x0023BC84
	private string ᜁ()
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			string text;
			Dictionary<string, string>.KeyCollection.Enumerator enumerator;
			for (;;)
			{
				text = string.Empty;
				int num2 = 21;
				for (;;)
				{
					spr\u2017 spr_u;
					switch (num2)
					{
					case 0:
						text = text.Replace(PdfNamedAction.b("쎍쒏", num), "");
						num2 = 41;
						continue;
					case 1:
						goto IL_0146;
					case 2:
						if (text == PdfNamedAction.b("첍ﾏ\ufd91ﾓ\ue595\uf097ﾙ\uf09b\uf89d肟\uf1a1\udda3쮥쪧얩삫躭\ue3afힱ슳펵횷", num))
						{
							num2 = 29;
							continue;
						}
						num2 = 26;
						continue;
					case 3:
						goto IL_0146;
					case 4:
						goto IL_0146;
					case 5:
						if (text.Contains(PdfNamedAction.b("욍\uf58fﺑ\ue293\uf395\uec97\uf399ﾛﾝ", num)))
						{
							num2 = 31;
							continue;
						}
						if (true)
						{
						}
						num2 = 10;
						continue;
					case 6:
						goto IL_0110;
					case 7:
						text = PdfNamedAction.b("\ud98d憐ﲑ\uf393튕\uf197\uf499ﮛ\ued9d", num);
						num2 = 9;
						continue;
					case 8:
						if (text.Contains(PdfNamedAction.b("ꎍ", num)))
						{
							num2 = 11;
							continue;
						}
						num2 = 18;
						continue;
					case 9:
						goto IL_0146;
					case 10:
						if (text.Contains(PdfNamedAction.b("\udd8d\ue98fﾑ\uf693秊\uf497", num)))
						{
							num2 = 42;
							continue;
						}
						num2 = 35;
						continue;
					case 11:
						text = text.Split(new char[] { '-' })[0];
						num2 = 6;
						continue;
					case 12:
						text = text.Substring(0, 30);
						enumerator = spr\u1ABE.ᜁ().ᜆ().Keys.GetEnumerator();
						num2 = 16;
						continue;
					case 13:
						if (!this.\u1713())
						{
							num2 = 34;
							continue;
						}
						goto IL_01CF;
					case 14:
						text = text.Replace(PdfNamedAction.b("쾍\ue28fﮑ\uf593歹", num), PdfNamedAction.b("욍\uf58fﺑ\ue293\uf395\uec97\uf399ﾛﾝ", num));
						num2 = 33;
						continue;
					case 15:
						text = text.Split(new char[] { ',' })[0];
						num2 = 38;
						continue;
					case 16:
						goto IL_023D;
					case 17:
						if (!this.\u1713())
						{
							num2 = 20;
							continue;
						}
						num2 = 22;
						continue;
					case 18:
						if (text.Contains(PdfNamedAction.b("ꊍ", num)))
						{
							num2 = 15;
							continue;
						}
						goto IL_0110;
					case 19:
						goto IL_0146;
					case 20:
						num2 = 30;
						continue;
					case 21:
						if (this.ᜇ.ᜆ(PdfNamedAction.b("첍\uf18f\ue191\uf193킕\uf797\uf499\ue89b", num)))
						{
							num2 = 28;
							continue;
						}
						return text;
					case 22:
						if (text.Contains(PdfNamedAction.b("쾍\ue28fﮑ\uf593歹", num)))
						{
							num2 = 14;
							continue;
						}
						goto IL_0298;
					case 23:
						if (spr_u.ᜅ().Contains(PdfNamedAction.b("ꖍ", num)))
						{
							num2 = 36;
							continue;
						}
						goto IL_01CF;
					case 24:
						text = PdfNamedAction.b("춍ﾏ\ue791\ue693ﾕﶗ\ue899벛킝얟햡", num);
						num2 = 19;
						continue;
					case 25:
						text = PdfNamedAction.b("\uda8d憐ﾑ\uf193\ue595뢗풙鍊\ue99d肟\uf0a1쮣쮥즧쒩", num);
						num2 = 1;
						continue;
					case 26:
						if (text.Contains(PdfNamedAction.b("풍\uf18f\ue291\uf293튕\uf197\uf499ﮛﲝ솟횡힣", num)))
						{
							num2 = 7;
							continue;
						}
						goto IL_0146;
					case 27:
						if (text.Length > 30)
						{
							num2 = 12;
							continue;
						}
						return text;
					case 28:
						spr_u = this.ᜇ.ᜈ(PdfNamedAction.b("첍\uf18f\ue191\uf193킕\uf797\uf499\ue89b", num)) as spr\u2017;
						num2 = 23;
						continue;
					case 29:
						text = PdfNamedAction.b("첍ﾏ\ufd91ﾓ\ue595\uf097ﾙ\uf09b\uf89d肟\uf1a1\udda3쮥쪧얩삫躭螯", num);
						num2 = 39;
						continue;
					case 30:
						if (text.Contains(PdfNamedAction.b("\uda8d憐ﾑ\uf193\ue595", num)))
						{
							num2 = 25;
							continue;
						}
						num2 = 5;
						continue;
					case 31:
						text = PdfNamedAction.b("쾍\ue28fﮑ\uf593歹", num);
						num2 = 3;
						continue;
					case 32:
						goto IL_0372;
					case 33:
						goto IL_0298;
					case 34:
						text = spr_u.ᜅ().Split(new char[] { '+' })[1];
						num2 = 37;
						continue;
					case 35:
						if (text.Contains(PdfNamedAction.b("춍ﾏ\ue791\ue693ﾕﶗ\ue899", num)))
						{
							num2 = 24;
							continue;
						}
						goto IL_049B;
					case 36:
						num2 = 13;
						continue;
					case 37:
						goto IL_0372;
					case 38:
						goto IL_0110;
					case 39:
						goto IL_0146;
					case 40:
						if (text.Contains(PdfNamedAction.b("쎍쒏", num)))
						{
							num2 = 0;
							continue;
						}
						goto IL_0413;
					case 41:
						goto IL_0413;
					case 42:
						text = PdfNamedAction.b("\udd8d\ue98fﾑ\uf693秊\uf497", num);
						num2 = 4;
						continue;
					}
					break;
					IL_0110:
					num2 = 40;
					continue;
					IL_0146:
					num2 = 8;
					continue;
					IL_01CF:
					text = spr_u.ᜅ();
					num2 = 32;
					continue;
					IL_0298:
					num2 = 27;
					continue;
					IL_0372:
					num2 = 17;
					continue;
					IL_049B:
					num2 = 2;
					continue;
					try
					{
						IL_0413:
						num2 = 5;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								num2 = 1;
								continue;
							case 1:
								if (spr\u2283.ᜌ.ContainsKey(text))
								{
									num2 = 3;
									continue;
								}
								goto IL_0487;
							case 2:
								goto IL_0487;
							case 3:
								text = spr\u2283.ᜌ[text];
								num2 = 2;
								continue;
							case 4:
								goto IL_0490;
							}
							if (spr\u2283.ᜌ != null)
							{
								num2 = 0;
								continue;
							}
							IL_0487:
							num2 = 4;
						}
						IL_0490:
						return text;
					}
					catch
					{
						return text;
					}
					goto IL_049B;
				}
			}
			IL_023D:
			try
			{
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_07BE;
					case 1:
						goto IL_078F;
					case 2:
					{
						int num3;
						int num4;
						if (num3 >= num4)
						{
							num2 = 6;
							continue;
						}
						string text2;
						Random random;
						text2 += random.Next(65, 90);
						num3++;
						num2 = 1;
						continue;
					}
					case 3:
						goto IL_07B2;
					case 4:
						goto IL_07B2;
					case 5:
						goto IL_078F;
					case 6:
					{
						text = text.Substring(0, text.Length - 5);
						string text2;
						text += text2;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_07B2;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					}
					case 8:
					{
						string text2 = "";
						int num4 = 5;
						Random random = new Random();
						int num3 = 0;
						num2 = 5;
						continue;
					}
					case 9:
					{
						if (!enumerator.MoveNext())
						{
							num2 = 4;
							continue;
						}
						string text3 = enumerator.Current;
						num2 = 10;
						continue;
					}
					case 10:
					{
						string text3;
						if (text == text3)
						{
							num2 = 8;
							continue;
						}
						break;
					}
					}
					IL_06BC:
					num2 = 9;
					continue;
					goto IL_06BC;
					IL_078F:
					num2 = 2;
					continue;
					IL_07B2:
					num2 = 0;
				}
				IL_07BE:;
			}
			finally
			{
				((IDisposable)enumerator).Dispose();
			}
			return text;
		}
		}
	}

	// Token: 0x06002DCA RID: 11722 RVA: 0x0023D494 File Offset: 0x0023C494
	private KeyValuePair<string, string> ᜀ()
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			KeyValuePair<string, string> keyValuePair;
			string text;
			string text2;
			for (;;)
			{
				keyValuePair = default(KeyValuePair<string, string>);
				text = string.Empty;
				text2 = string.Empty;
				int num2 = 14;
				for (;;)
				{
					spr\u2017 spr_u;
					switch (num2)
					{
					case 0:
						num2 = 6;
						continue;
					case 1:
						if (text2.Contains(PdfNamedAction.b("슐\uea92\uf894\uf596\uf698\uf79a", num)))
						{
							num2 = 18;
							continue;
						}
						num2 = 23;
						continue;
					case 2:
						num2 = 28;
						continue;
					case 3:
						goto IL_04F1;
					case 4:
						if (true)
						{
						}
						goto IL_0733;
					case 5:
						text2 = spr_u.ᜅ().Split(new char[] { '+' })[1];
						num2 = 46;
						continue;
					case 6:
						if (!this.\u1713())
						{
							num2 = 5;
							continue;
						}
						goto IL_055D;
					case 7:
						if (text2.Contains(PdfNamedAction.b("쮐\uf292\ue594\uf196\udd98\uf29a\uf39c\uf89e쎠슢톤풦", num)))
						{
							num2 = 8;
							continue;
						}
						goto IL_0733;
					case 8:
						text2 = PdfNamedAction.b("욐朗ﮔ\uf096\udd98\uf29a\uf39c\uf89e튠", num);
						num2 = 16;
						continue;
					case 9:
						if (text2.Contains(PdfNamedAction.b("붐", num)))
						{
							num2 = 26;
							continue;
						}
						goto IL_04F1;
					case 10:
						if (spr_u.ᜅ().Contains(PdfNamedAction.b("몐", num)))
						{
							num2 = 0;
							continue;
						}
						goto IL_055D;
					case 11:
						goto IL_012E;
					case 12:
						goto IL_0769;
					case 13:
						goto IL_04F1;
					case 14:
						if (this.ᜇ.ᜆ(PdfNamedAction.b("펐\uf292\ue694\uf296\udf98\uf49a\uf39c\ueb9e", num)))
						{
							num2 = 25;
							continue;
						}
						goto IL_07D6;
					case 15:
						goto IL_0321;
					case 16:
						goto IL_0733;
					case 17:
						if (text.Length > 30)
						{
							num2 = 29;
							continue;
						}
						goto IL_07D6;
					case 18:
						text2 = PdfNamedAction.b("슐\uea92\uf894\uf596\uf698\uf79a", num);
						num2 = 41;
						continue;
					case 19:
					{
						int num3;
						int num4;
						if (num3 >= num4)
						{
							num2 = 27;
							continue;
						}
						string text3;
						Random random;
						text3 += (char)random.Next(65, 90);
						num3++;
						num2 = 24;
						continue;
					}
					case 20:
						try
						{
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_062A;
								case 1:
								{
									Dictionary<string, string>.KeyCollection.Enumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 0;
										continue;
									}
									string text4 = enumerator.Current;
									num2 = 4;
									continue;
								}
								case 3:
								{
									bool flag = true;
									text2 = spr\u1ABE.ᜁ().ᜆ()[text];
									num2 = 5;
									continue;
								}
								case 4:
								{
									string text4;
									if (text == text4)
									{
										goto IL_05FA;
									}
									break;
								}
								case 5:
									goto IL_062A;
								case 6:
									goto IL_0636;
								}
								IL_05A5:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									IL_05FA:
									num2 = 3;
									continue;
								default:
									if (false)
									{
									}
									num2 = 1;
									continue;
								}
								goto IL_05A5;
								IL_062A:
								num2 = 6;
							}
							IL_0636:
							goto IL_02DA;
						}
						finally
						{
							Dictionary<string, string>.KeyCollection.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
						goto IL_0649;
						IL_02DA:
						num2 = 37;
						continue;
					case 21:
						goto IL_0200;
					case 22:
						text2 = text2.Replace(PdfNamedAction.b("\udc90잒", num), "");
						num2 = 11;
						continue;
					case 23:
						if (text2.Contains(PdfNamedAction.b("튐ﲒ\ue094\ue596\uf098ﺚ\uef9c", num)))
						{
							num2 = 33;
							continue;
						}
						num2 = 30;
						continue;
					case 24:
						goto IL_0769;
					case 25:
						spr_u = this.ᜇ.ᜈ(PdfNamedAction.b("펐\uf292\ue694\uf296\udf98\uf49a\uf39c\ueb9e", num)) as spr\u2017;
						text = spr_u.ᜅ();
						num2 = 10;
						continue;
					case 26:
						text2 = text2.Split(new char[] { ',' })[0];
						num2 = 13;
						continue;
					case 27:
					{
						text2 += '-';
						string text3;
						text2 += text3;
						num2 = 15;
						continue;
					}
					case 28:
						if (text2.Contains(PdfNamedAction.b("얐朗\uf894\uf296\uea98", num)))
						{
							num2 = 34;
							continue;
						}
						num2 = 36;
						continue;
					case 29:
					{
						bool flag = false;
						Dictionary<string, string>.KeyCollection.Enumerator enumerator = spr\u1ABE.ᜁ().ᜆ().Keys.GetEnumerator();
						num2 = 20;
						continue;
					}
					case 30:
						if (text2 == PdfNamedAction.b("펐ﲒ杖ﲖ\uea98\uf39a\uf89c\uf39e잠莢\uf6a4\udea6쒨즪슬쎮醰\ue0b2킴솶\udcb8햺", num))
						{
							num2 = 39;
							continue;
						}
						num2 = 7;
						continue;
					case 31:
						goto IL_0733;
					case 32:
						goto IL_01B6;
					case 33:
						text2 = PdfNamedAction.b("튐ﲒ\ue094\ue596\uf098ﺚ\uef9c뾞\uefa0욢튤", num);
						num2 = 45;
						continue;
					case 34:
						text2 = PdfNamedAction.b("얐朗\uf894\uf296\uea98뮚펜爵횠莢\uf7a4좦쒨쪪쎬", num);
						num2 = 43;
						continue;
					case 35:
					{
						string text3 = "";
						int num4 = 5;
						text2 = text.Substring(0, 24);
						Random random = new Random();
						int num3 = 0;
						num2 = 12;
						continue;
					}
					case 36:
						if (text2.Contains(PdfNamedAction.b("\ud990\uf692璉\ue196ﲘ\uef9a\uf49cﲞ삠", num)))
						{
							num2 = 40;
							continue;
						}
						goto IL_0649;
					case 37:
					{
						bool flag;
						if (!flag)
						{
							num2 = 35;
							continue;
						}
						goto IL_07D6;
					}
					case 38:
						if (text2.Contains(PdfNamedAction.b("\udc90잒", num)))
						{
							num2 = 22;
							continue;
						}
						goto IL_012E;
					case 39:
						text2 = PdfNamedAction.b("펐ﲒ杖ﲖ\uea98\uf39a\uf89c\uf39e잠莢\uf6a4\udea6쒨즪슬쎮醰蒲", num);
						num2 = 4;
						continue;
					case 40:
						text2 = PdfNamedAction.b("킐\ue192ﲔ\uf696\uf598", num);
						num2 = 31;
						continue;
					case 41:
						goto IL_0733;
					case 42:
						if (text2.Contains(PdfNamedAction.b("벐", num)))
						{
							num2 = 32;
							continue;
						}
						num2 = 9;
						continue;
					case 43:
						goto IL_0733;
					case 44:
						if (!this.\u1713())
						{
							num2 = 2;
							continue;
						}
						num2 = 17;
						continue;
					case 45:
						goto IL_0733;
					case 46:
						goto IL_0200;
					}
					break;
					IL_01B6:
					text2 = text2.Split(new char[] { '-' })[0];
					num2 = 3;
					continue;
					try
					{
						IL_012E:
						num2 = 3;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_01A2;
							case 1:
								num2 = 4;
								continue;
							case 2:
								text2 = spr\u2283.ᜌ[text2];
								num2 = 0;
								continue;
							case 4:
								if (spr\u2283.ᜌ.ContainsKey(text2))
								{
									num2 = 2;
									continue;
								}
								goto IL_01A2;
							case 5:
								goto IL_01AB;
							}
							if (spr\u2283.ᜌ != null)
							{
								num2 = 1;
								continue;
							}
							IL_01A2:
							num2 = 5;
						}
						IL_01AB:
						goto IL_07D6;
					}
					catch
					{
						goto IL_07D6;
					}
					goto IL_01B6;
					IL_0200:
					num2 = 44;
					continue;
					IL_04F1:
					num2 = 38;
					continue;
					IL_055D:
					text2 = spr_u.ᜅ();
					num2 = 21;
					continue;
					IL_0649:
					num2 = 1;
					continue;
					IL_0733:
					num2 = 42;
					continue;
					IL_0769:
					num2 = 19;
				}
			}
			IL_0321:
			IL_07D6:
			keyValuePair = new KeyValuePair<string, string>(text, text2);
			this.ᜉ = keyValuePair;
			return keyValuePair;
		}
		}
	}

	// Token: 0x06002DCB RID: 11723 RVA: 0x0023DCA4 File Offset: 0x0023CCA4
	private string ᜆ(string A_0)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			string text;
			string text2;
			string text3;
			for (;;)
			{
				text = string.Empty;
				int num2 = 4;
				A_0 = this.ᜇ(A_0);
				text2 = A_0;
				text3 = text;
				string text4 = string.Empty;
				int num3 = 9;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						return text;
					case 1:
						if (!text4.Contains(PdfNamedAction.b("ᾊ", num)))
						{
							num3 = 0;
							continue;
						}
						goto IL_01A9;
					case 2:
						if (true)
						{
						}
						goto IL_015C;
					case 3:
						goto IL_00A4;
					case 4:
						num3 = 1;
						continue;
					case 5:
						if (A_0.Length % 4 != 0)
						{
							num3 = 7;
							continue;
						}
						goto IL_015C;
					case 6:
						if (!text4.Contains(PdfNamedAction.b("ᢊ", num)))
						{
							num3 = 4;
							continue;
						}
						goto IL_01A9;
					case 7:
						num2 = 2;
						num3 = 2;
						continue;
					case 8:
						goto IL_00B0;
					case 9:
						goto IL_00A4;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00B0;
						default:
							if (false)
							{
							}
							num3 = 6;
							continue;
						}
						break;
					}
					break;
					IL_00A4:
					num3 = 8;
					continue;
					IL_00B0:
					if (A_0.Length <= 0)
					{
						num3 = 10;
						continue;
					}
					num3 = 5;
					continue;
					IL_015C:
					string text5 = A_0.Substring(0, num2);
					text += (char)long.Parse(text5, NumberStyles.HexNumber);
					A_0 = A_0.Substring(num2, A_0.Length - num2);
					text4 = text.ToString();
					num3 = 3;
				}
			}
			return text;
			IL_01A9:
			text = text3;
			byte[] bytes = BitConverter.GetBytes(int.Parse(text2, NumberStyles.HexNumber));
			A_0 = Encoding.GetEncoding(1251).GetString(bytes);
			A_0 = A_0.Remove(1);
			return text + A_0;
		}
		}
	}

	// Token: 0x06002DCC RID: 11724 RVA: 0x0023DE94 File Offset: 0x0023CE94
	private string ᜅ(string A_0)
	{
		string text;
		for (;;)
		{
			IL_0018:
			text = string.Empty;
			int num = 2;
			A_0 = this.ᜇ(A_0);
			for (;;)
			{
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0033;
					case 1:
						goto IL_0054;
					case 2:
						goto IL_0033;
					case 3:
					{
						if (A_0.Length <= 0)
						{
							if (true)
							{
							}
							num2 = 1;
							continue;
						}
						string text2 = A_0.Substring(0, num);
						text += (char)long.Parse(text2, NumberStyles.HexNumber);
						A_0 = A_0.Substring(num, A_0.Length - num);
						num2 = 0;
						continue;
					}
					}
					goto IL_0018;
					IL_0033:
					num2 = 3;
				}
				IL_0054:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0074;
				}
			}
		}
		IL_0074:
		if (false)
		{
		}
		return text;
	}

	// Token: 0x06002DCD RID: 11725 RVA: 0x0023DF60 File Offset: 0x0023CF60
	internal static List<string> ᜄ(string A_0)
	{
		switch (0)
		{
		default:
		{
			List<string> list;
			for (;;)
			{
				list = new List<string>();
				string text = A_0;
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						goto IL_00E8;
					case 1:
						if (num2 < 0)
						{
							goto IL_005B;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_006C;
						default:
							if (false)
							{
							}
							num4 = 4;
							continue;
						}
						break;
					case 2:
						goto IL_00E8;
					case 3:
						if (num < 0)
						{
							num4 = 6;
							continue;
						}
						num = text.IndexOf('<');
						num2 = text.IndexOf('>');
						num4 = 5;
						continue;
					case 4:
						goto IL_006C;
					case 5:
						if (num >= 0)
						{
							num4 = 7;
							continue;
						}
						goto IL_005B;
					case 6:
						return list;
					case 7:
						num4 = 1;
						continue;
					case 8:
						if (true)
						{
						}
						goto IL_005B;
					}
					break;
					IL_005B:
					num3++;
					num4 = 2;
					continue;
					IL_006C:
					string text2 = text.Substring(num + 1, num2 - 1 - num);
					list.Add(text2);
					text = text.Substring(num2 + 1, text.Length - 1 - num2);
					num4 = 8;
					continue;
					IL_00E8:
					num4 = 3;
				}
			}
			return list;
		}
		}
	}

	// Token: 0x06002DCE RID: 11726 RVA: 0x0023E0B4 File Offset: 0x0023D0B4
	private string ᜃ(string A_0)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			string text;
			for (;;)
			{
				text = A_0;
				int num2 = -1;
				int num3 = 3;
				int num4 = 12;
				for (;;)
				{
					string text2;
					string text3;
					int num7;
					switch (num4)
					{
					case 0:
					{
						char c;
						int num5;
						if (!int.TryParse(c.ToString(), out num5))
						{
							text2 = string.Empty;
							num4 = 1;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00F2;
						default:
							if (false)
							{
							}
							num4 = 20;
							continue;
						}
						break;
					}
					case 1:
						goto IL_00B6;
					case 2:
					{
						char c2;
						text3 = c2.ToString();
						goto IL_01E9;
					}
					case 3:
						if (text2 != string.Empty)
						{
							num4 = 22;
							continue;
						}
						goto IL_0181;
					case 4:
						goto IL_00F2;
					case 5:
						num4 = 26;
						continue;
					case 6:
						return text;
					case 7:
						goto IL_03B8;
					case 8:
						if (!text.Contains(PdfNamedAction.b("薄", num)))
						{
							num4 = 16;
							continue;
						}
						goto IL_029B;
					case 9:
					{
						if (!this.\u1713())
						{
							num4 = 5;
							continue;
						}
						ulong num6;
						char c2 = (char)num6;
						num4 = 2;
						continue;
					}
					case 10:
						if (num7 < text.Length)
						{
							num4 = 25;
							continue;
						}
						text2 = string.Empty;
						num4 = 4;
						continue;
					case 11:
						num2 = text.IndexOf('\\', num2 + 1);
						num4 = 28;
						continue;
					case 12:
						goto IL_0181;
					case 13:
						goto IL_0181;
					case 14:
						if (num7 > num2 + num3)
						{
							num4 = 27;
							continue;
						}
						num4 = 10;
						continue;
					case 15:
						if (num2 < 0)
						{
							num4 = 6;
							continue;
						}
						num3 = 2;
						num4 = 17;
						continue;
					case 16:
						return text;
					case 17:
						goto IL_01D3;
					case 18:
						if (true)
						{
						}
						num4 = 8;
						continue;
					case 19:
						if (!text.Contains(PdfNamedAction.b("\ud984", num)))
						{
							num4 = 18;
							continue;
						}
						goto IL_029B;
					case 20:
						num4 = 24;
						continue;
					case 21:
						if (text.IndexOf('\\', num2 + 1) >= 0)
						{
							num4 = 11;
							continue;
						}
						num2 = text.IndexOf('\0', num2 + 1);
						num4 = 15;
						continue;
					case 22:
					{
						ulong num6 = Convert.ToUInt64(text2, 8);
						num4 = 9;
						continue;
					}
					case 23:
						text2 += text[num7];
						num4 = 7;
						continue;
					case 24:
					{
						int num5;
						if (num5 <= 8)
						{
							num4 = 23;
							continue;
						}
						goto IL_03B8;
					}
					case 25:
					{
						int num5 = 0;
						char c = text[num7];
						num4 = 0;
						continue;
					}
					case 26:
					{
						ulong num6;
						text3 = Encoding.GetEncoding(1252).GetString(new byte[] { Convert.ToByte(num6) });
						goto IL_01E9;
					}
					case 27:
						goto IL_00B6;
					case 28:
						goto IL_01D3;
					case 29:
						goto IL_0352;
					case 30:
						goto IL_0352;
					}
					break;
					IL_00B6:
					num4 = 3;
					continue;
					IL_0181:
					num4 = 19;
					continue;
					IL_01D3:
					num7 = num2 + 1;
					num4 = 30;
					continue;
					IL_01E9:
					string text4 = text3;
					text = text.Remove(num2, num3 + 1).Insert(num2, text4);
					num4 = 13;
					continue;
					IL_029B:
					text2 = string.Empty;
					num4 = 21;
					continue;
					IL_0352:
					num4 = 14;
					continue;
					IL_03B8:
					num7++;
					num4 = 29;
					continue;
					IL_00F2:
					goto IL_03B8;
				}
			}
			return text;
		}
		}
	}

	// Token: 0x06002DCF RID: 11727 RVA: 0x0023E49C File Offset: 0x0023D49C
	private string ᜃ(string A_0, bool A_1)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			string text;
			for (;;)
			{
				text = A_0;
				int num2 = -1;
				int num3 = 3;
				int num4 = 6;
				for (;;)
				{
					string text2;
					string text3;
					int num6;
					switch (num4)
					{
					case 0:
					{
						ulong num5 = Convert.ToUInt64(text2, 8);
						num4 = 7;
						continue;
					}
					case 1:
						goto IL_01E5;
					case 2:
					{
						ulong num5;
						text3 = Encoding.GetEncoding(1252).GetString(new byte[] { Convert.ToByte(num5) });
						goto IL_01FB;
					}
					case 3:
						goto IL_01E5;
					case 4:
						goto IL_019B;
					case 5:
						if (!text.Contains(PdfNamedAction.b("\udf82", num)))
						{
							num4 = 27;
							continue;
						}
						goto IL_027C;
					case 6:
						goto IL_019B;
					case 7:
						if (A_1)
						{
							num4 = 21;
							continue;
						}
						num4 = 23;
						continue;
					case 8:
						goto IL_0367;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00E3;
						default:
							goto IL_02C6;
						}
						break;
					case 10:
						if (!text.Contains(PdfNamedAction.b("莂", num)))
						{
							num4 = 33;
							continue;
						}
						goto IL_027C;
					case 11:
						goto IL_00F4;
					case 12:
						goto IL_03D7;
					case 13:
						num2 = text.IndexOf('\\', num2 + 1);
						num4 = 3;
						continue;
					case 14:
						if (num6 > num2 + num3)
						{
							num4 = 8;
							continue;
						}
						num4 = 22;
						continue;
					case 15:
						goto IL_0367;
					case 16:
						text2 += text[num6];
						num4 = 19;
						continue;
					case 17:
						if (num2 < 0)
						{
							num4 = 9;
							continue;
						}
						num3 = 2;
						num4 = 1;
						continue;
					case 18:
						num4 = 2;
						continue;
					case 19:
						goto IL_00F4;
					case 20:
					{
						char c;
						int num7;
						if (int.TryParse(c.ToString(), out num7))
						{
							num4 = 28;
							continue;
						}
						text2 = string.Empty;
						num4 = 15;
						continue;
					}
					case 21:
					{
						ulong num5;
						string text4 = ((char)num5).ToString();
						text = text.Remove(num2, num3 + 1).Insert(num2, text4);
						goto IL_00E3;
					}
					case 22:
						if (num6 < text.Length)
						{
							num4 = 25;
							continue;
						}
						text2 = string.Empty;
						num4 = 11;
						continue;
					case 23:
					{
						if (!this.\u1713())
						{
							num4 = 18;
							continue;
						}
						ulong num5;
						char c2 = (char)num5;
						if (true)
						{
						}
						num4 = 26;
						continue;
					}
					case 24:
						goto IL_019B;
					case 25:
					{
						int num7 = 0;
						char c = text[num6];
						num4 = 20;
						continue;
					}
					case 26:
					{
						char c2;
						text3 = c2.ToString();
						goto IL_01FB;
					}
					case 27:
						num4 = 10;
						continue;
					case 28:
						num4 = 31;
						continue;
					case 29:
						if (text2 != string.Empty)
						{
							num4 = 0;
							continue;
						}
						goto IL_019B;
					case 30:
						goto IL_03D7;
					case 31:
					{
						int num7;
						if (num7 <= 8)
						{
							num4 = 16;
							continue;
						}
						goto IL_00F4;
					}
					case 32:
						if (text.IndexOf('\\', num2 + 1) >= 0)
						{
							num4 = 13;
							continue;
						}
						num2 = text.IndexOf('\0', num2 + 1);
						num4 = 17;
						continue;
					case 33:
						return text;
					}
					break;
					IL_00E3:
					num4 = 4;
					continue;
					IL_00F4:
					num6++;
					num4 = 30;
					continue;
					IL_019B:
					num4 = 5;
					continue;
					IL_01E5:
					num6 = num2 + 1;
					num4 = 12;
					continue;
					IL_01FB:
					string text5 = text3;
					text = text.Remove(num2, num3 + 1).Insert(num2, text5);
					num4 = 24;
					continue;
					IL_027C:
					text2 = string.Empty;
					num4 = 32;
					continue;
					IL_0367:
					num4 = 29;
					continue;
					IL_03D7:
					num4 = 14;
				}
			}
			return text;
			IL_02C6:
			if (false)
			{
			}
			return text;
		}
		}
	}

	// Token: 0x06002DD0 RID: 11728 RVA: 0x0023E8F0 File Offset: 0x0023D8F0
	private string ᜂ(string A_0, bool A_1)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			string text;
			for (;;)
			{
				text = string.Empty;
				bool flag = false;
				int num2 = 0;
				int num3 = 0;
				int num4 = 9;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						goto IL_033F;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0366;
						default:
						{
							if (false)
							{
							}
							num2++;
							char c;
							string text2 = this.\u1712()[(double)c];
							num4 = 23;
							continue;
						}
						}
						break;
					case 2:
						goto IL_01EE;
					case 3:
						goto IL_01EE;
					case 4:
						if (true)
						{
						}
						goto IL_00D8;
					case 5:
					{
						char c;
						text += c;
						num4 = 14;
						continue;
					}
					case 6:
						if (flag)
						{
							num4 = 32;
							continue;
						}
						num4 = 27;
						continue;
					case 7:
					{
						char c2;
						if (c2 != 'r')
						{
							num4 = 35;
							continue;
						}
						text += this.\u1712()[13.0];
						num4 = 12;
						continue;
					}
					case 8:
					{
						char c2;
						if (c2 != 'n')
						{
							num4 = 10;
							continue;
						}
						text += this.\u1712()[10.0];
						num4 = 4;
						continue;
					}
					case 9:
						goto IL_028B;
					case 10:
						num4 = 7;
						continue;
					case 11:
						if (A_1)
						{
							num4 = 5;
							continue;
						}
						goto IL_01EE;
					case 12:
						goto IL_00D8;
					case 13:
					{
						char c;
						text += this.ᜂ(c.ToString());
						goto IL_0366;
					}
					case 14:
						goto IL_01EE;
					case 15:
						return text;
					case 16:
						num4 = 21;
						continue;
					case 17:
						num4 = 36;
						continue;
					case 18:
					{
						char c;
						if (this.\u1712().ContainsKey((double)c))
						{
							num4 = 17;
							continue;
						}
						goto IL_02B6;
					}
					case 19:
						if (this.ᜎ().Count > 0)
						{
							num4 = 13;
							continue;
						}
						goto IL_017A;
					case 20:
						goto IL_019A;
					case 21:
					{
						char c;
						if (this.\u1712().ContainsKey((double)c))
						{
							num4 = 31;
							continue;
						}
						goto IL_00D8;
					}
					case 22:
						goto IL_033F;
					case 23:
					{
						string text2;
						if (text2.Contains(PdfNamedAction.b("牱", num)))
						{
							num4 = 29;
							continue;
						}
						text += text2;
						num4 = 22;
						continue;
					}
					case 24:
						flag = true;
						num4 = 20;
						continue;
					case 25:
						goto IL_00D8;
					case 26:
						num4 = 19;
						continue;
					case 27:
						if (this.ᜎ() != null)
						{
							num4 = 26;
							continue;
						}
						goto IL_017A;
					case 28:
						goto IL_01EE;
					case 29:
					{
						string text2;
						int num5 = text2.IndexOf(PdfNamedAction.b("牱", num));
						text2 = text2.Remove(num5, 1);
						num4 = 0;
						continue;
					}
					case 30:
					{
						if (num3 >= A_0.Length)
						{
							num4 = 15;
							continue;
						}
						char c = A_0[num3];
						num4 = 33;
						continue;
					}
					case 31:
					{
						char c;
						text += this.\u1712()[(double)c];
						num4 = 25;
						continue;
					}
					case 32:
					{
						char c;
						char c2 = c;
						num4 = 8;
						continue;
					}
					case 33:
					{
						char c;
						if (c == '\\')
						{
							num4 = 24;
							continue;
						}
						goto IL_019A;
					}
					case 34:
						goto IL_028B;
					case 35:
						num4 = 16;
						continue;
					case 36:
						if (!flag)
						{
							num4 = 1;
							continue;
						}
						goto IL_02B6;
					}
					break;
					IL_00D8:
					flag = false;
					num4 = 28;
					continue;
					IL_017A:
					num4 = 11;
					continue;
					IL_019A:
					num4 = 18;
					continue;
					IL_01EE:
					num3++;
					num4 = 34;
					continue;
					IL_028B:
					num4 = 30;
					continue;
					IL_02B6:
					num4 = 6;
					continue;
					IL_033F:
					flag = false;
					num4 = 3;
					continue;
					IL_0366:
					num4 = 2;
				}
			}
			return text;
		}
		}
	}

	// Token: 0x06002DD1 RID: 11729 RVA: 0x0023ED6C File Offset: 0x0023DD6C
	private string ᜁ(string A_0, bool A_1)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			string text;
			for (;;)
			{
				text = string.Empty;
				bool flag = false;
				int num2 = 0;
				int num3 = 0;
				int num4 = 30;
				for (;;)
				{
					switch (num4)
					{
					case 0:
					{
						char c2;
						char c = c2;
						num4 = 34;
						continue;
					}
					case 1:
						num4 = 12;
						continue;
					case 2:
					{
						if (num3 >= A_0.Length)
						{
							num4 = 29;
							continue;
						}
						char c2 = A_0[num3];
						num4 = 11;
						continue;
					}
					case 3:
						goto IL_01F9;
					case 4:
						goto IL_01F9;
					case 5:
						goto IL_035B;
					case 6:
					{
						char c2;
						text += c2;
						num4 = 4;
						continue;
					}
					case 7:
						goto IL_00D8;
					case 8:
						num4 = 19;
						continue;
					case 9:
					{
						string text2;
						int num5 = text2.IndexOf(PdfNamedAction.b("畸", num));
						text2 = text2.Remove(num5, 1);
						num4 = 26;
						continue;
					}
					case 10:
						if (A_1)
						{
							num4 = 6;
							continue;
						}
						goto IL_01F9;
					case 11:
					{
						char c2;
						if (c2 == '\\')
						{
							num4 = 25;
							continue;
						}
						goto IL_01A5;
					}
					case 12:
						num4 = 14;
						continue;
					case 13:
						goto IL_00D8;
					case 14:
					{
						char c2;
						if (this.\u1712().ContainsKey((double)c2))
						{
							num4 = 20;
							continue;
						}
						goto IL_00D8;
					}
					case 15:
						num4 = 36;
						continue;
					case 16:
						goto IL_00D8;
					case 17:
						if (this.ᜎ() != null)
						{
							num4 = 15;
							continue;
						}
						goto IL_0185;
					case 18:
						goto IL_01F9;
					case 19:
					{
						char c;
						if (c != 'r')
						{
							if (true)
							{
							}
							num4 = 1;
							continue;
						}
						text += this.ᜎ(this.\u1712()[13.0]);
						num4 = 16;
						continue;
					}
					case 20:
					{
						char c2;
						text += this.ᜎ(this.\u1712()[(double)c2]);
						num4 = 7;
						continue;
					}
					case 21:
					{
						char c2;
						text += this.ᜎ(this.ᜂ(c2.ToString()));
						goto IL_038D;
					}
					case 22:
						goto IL_0299;
					case 23:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_038D;
						default:
						{
							if (false)
							{
							}
							num2++;
							char c2;
							string text2 = this.\u1712()[(double)c2];
							num4 = 24;
							continue;
						}
						}
						break;
					case 24:
					{
						string text2;
						if (text2.Contains(PdfNamedAction.b("畸", num)))
						{
							num4 = 9;
							continue;
						}
						text += this.ᜎ(text2);
						num4 = 5;
						continue;
					}
					case 25:
						flag = true;
						num4 = 31;
						continue;
					case 26:
						goto IL_035B;
					case 27:
						if (flag)
						{
							num4 = 0;
							continue;
						}
						num4 = 17;
						continue;
					case 28:
					{
						char c2;
						if (this.\u1712().ContainsKey((double)c2))
						{
							num4 = 33;
							continue;
						}
						goto IL_02C4;
					}
					case 29:
						return text;
					case 30:
						goto IL_0299;
					case 31:
						goto IL_01A5;
					case 32:
						if (!flag)
						{
							num4 = 23;
							continue;
						}
						goto IL_02C4;
					case 33:
						num4 = 32;
						continue;
					case 34:
					{
						char c;
						if (c != 'n')
						{
							num4 = 8;
							continue;
						}
						text += this.ᜎ(this.\u1712()[10.0]);
						num4 = 13;
						continue;
					}
					case 35:
						goto IL_01F9;
					case 36:
						if (this.ᜎ().Count > 0)
						{
							num4 = 21;
							continue;
						}
						goto IL_0185;
					}
					break;
					IL_00D8:
					flag = false;
					num4 = 18;
					continue;
					IL_0185:
					num4 = 10;
					continue;
					IL_01A5:
					num4 = 28;
					continue;
					IL_01F9:
					num3++;
					num4 = 22;
					continue;
					IL_0299:
					num4 = 2;
					continue;
					IL_02C4:
					num4 = 27;
					continue;
					IL_035B:
					flag = false;
					num4 = 3;
					continue;
					IL_038D:
					num4 = 35;
				}
			}
			return text;
		}
		}
	}

	// Token: 0x06002DD2 RID: 11730 RVA: 0x0023F224 File Offset: 0x0023E224
	private string ᜂ(string A_0)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			char c2;
			char c;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_038A:
				c = c2;
				num2 = 31;
				break;
			default:
				if (false)
				{
				}
				goto IL_00BF;
			}
			string text;
			int num7;
			bool flag;
			for (;;)
			{
				IL_0038:
				switch (num2)
				{
				case 0:
					num2 = 17;
					continue;
				case 1:
					if (c2 == '\\')
					{
						num2 = 30;
						continue;
					}
					text += c2;
					num2 = 8;
					continue;
				case 2:
				{
					int num3;
					text += (char)num3;
					num2 = 29;
					continue;
				}
				case 3:
					goto IL_0301;
				case 4:
					goto IL_022B;
				case 5:
				{
					Dictionary<string, string> dictionary = this.ᜎ();
					int num4 = (int)c2;
					if (dictionary.ContainsKey(num4.ToString()))
					{
						num2 = 19;
						continue;
					}
					num2 = 27;
					continue;
				}
				case 6:
				{
					int num3;
					if (num3 != 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_0301;
				}
				case 7:
				{
					int num3;
					string text2;
					if (int.TryParse(text2, out num3))
					{
						num2 = 18;
						continue;
					}
					goto IL_0301;
				}
				case 8:
					goto IL_01B3;
				case 9:
					goto IL_01B3;
				case 10:
					return text;
				case 11:
					goto IL_01A3;
				case 12:
				{
					string text3;
					if (text3.Length > 1)
					{
						num2 = 25;
						continue;
					}
					text += text3;
					num2 = 26;
					continue;
				}
				case 13:
					num2 = 20;
					continue;
				case 14:
					goto IL_022B;
				case 15:
					goto IL_01B3;
				case 16:
					goto IL_01A3;
				case 17:
				{
					if (c != 'r')
					{
						num2 = 13;
						continue;
					}
					int num5 = 13;
					text += this.ᜎ()[num5.ToString()];
					num2 = 11;
					continue;
				}
				case 18:
					num2 = 6;
					continue;
				case 19:
				{
					Dictionary<string, string> dictionary2 = this.ᜎ();
					int num6 = (int)c2;
					string text3 = dictionary2[num6.ToString()];
					num2 = 12;
					continue;
				}
				case 20:
					goto IL_01A3;
				case 21:
				{
					string text3;
					string text2 = text3.Substring(1);
					int num3 = 0;
					num2 = 7;
					continue;
				}
				case 22:
					if (num7 >= A_0.Length)
					{
						num2 = 10;
						continue;
					}
					c2 = A_0[num7];
					num2 = 5;
					continue;
				case 23:
				{
					string text3;
					if (text3.StartsWith(PdfNamedAction.b("캌", num)))
					{
						num2 = 21;
						continue;
					}
					text += this.ᜀ(c2, text3);
					num2 = 3;
					continue;
				}
				case 24:
					goto IL_038A;
				case 25:
					num2 = 23;
					continue;
				case 26:
					goto IL_0301;
				case 27:
					if (true)
					{
					}
					if (flag)
					{
						num2 = 24;
						continue;
					}
					num2 = 1;
					continue;
				case 28:
					goto IL_01B3;
				case 29:
					goto IL_0301;
				case 30:
					flag = true;
					num2 = 28;
					continue;
				case 31:
				{
					if (c != 'n')
					{
						num2 = 0;
						continue;
					}
					int num8 = 10;
					text += this.ᜎ()[num8.ToString()];
					num2 = 16;
					continue;
				}
				}
				goto IL_00BF;
				IL_01A3:
				flag = false;
				num2 = 15;
				continue;
				IL_01B3:
				num7++;
				num2 = 4;
				continue;
				IL_022B:
				num2 = 22;
				continue;
				IL_0301:
				flag = false;
				num2 = 9;
			}
			return text;
			IL_00BF:
			text = string.Empty;
			flag = false;
			num7 = 0;
			num2 = 14;
			goto IL_0038;
		}
		}
	}

	// Token: 0x06002DD3 RID: 11731 RVA: 0x0023F614 File Offset: 0x0023E614
	private string ᜁ(string A_0)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			char c2;
			char c;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_03AB:
				c = c2;
				num2 = 1;
				break;
			default:
				if (false)
				{
				}
				goto IL_00BF;
			}
			bool flag;
			string text;
			int num5;
			for (;;)
			{
				IL_0038:
				switch (num2)
				{
				case 0:
					flag = true;
					num2 = 22;
					continue;
				case 1:
				{
					if (c != 'n')
					{
						num2 = 3;
						continue;
					}
					int num3 = 10;
					text += this.ᜎ(this.ᜎ()[num3.ToString()]);
					num2 = 16;
					continue;
				}
				case 2:
				{
					string text2;
					int num4;
					if (int.TryParse(text2, out num4))
					{
						num2 = 12;
						continue;
					}
					goto IL_031F;
				}
				case 3:
					num2 = 8;
					continue;
				case 4:
					if (num5 >= A_0.Length)
					{
						num2 = 7;
						continue;
					}
					c2 = A_0[num5];
					num2 = 19;
					continue;
				case 5:
					goto IL_03AB;
				case 6:
				{
					Dictionary<string, string> dictionary = this.ᜎ();
					int num6 = (int)c2;
					string text3 = dictionary[num6.ToString()];
					num2 = 29;
					continue;
				}
				case 7:
					return text;
				case 8:
				{
					if (c != 'r')
					{
						num2 = 24;
						continue;
					}
					int num7 = 13;
					text += this.ᜎ(this.ᜎ()[num7.ToString()]);
					num2 = 25;
					continue;
				}
				case 9:
				{
					int num4;
					if (num4 != 0)
					{
						num2 = 21;
						continue;
					}
					goto IL_031F;
				}
				case 10:
					goto IL_01BE;
				case 11:
					if (true)
					{
					}
					goto IL_01BE;
				case 12:
					num2 = 9;
					continue;
				case 13:
					goto IL_031F;
				case 14:
					goto IL_023E;
				case 15:
					goto IL_023E;
				case 16:
					goto IL_01AE;
				case 17:
					goto IL_031F;
				case 18:
					goto IL_01BE;
				case 19:
				{
					Dictionary<string, string> dictionary2 = this.ᜎ();
					int num8 = (int)c2;
					if (dictionary2.ContainsKey(num8.ToString()))
					{
						num2 = 6;
						continue;
					}
					num2 = 20;
					continue;
				}
				case 20:
					if (flag)
					{
						num2 = 5;
						continue;
					}
					num2 = 31;
					continue;
				case 21:
				{
					int num4;
					text += (char)num4;
					num2 = 23;
					continue;
				}
				case 22:
					goto IL_01BE;
				case 23:
					goto IL_031F;
				case 24:
					num2 = 27;
					continue;
				case 25:
					goto IL_01AE;
				case 26:
				{
					string text3;
					if (text3.StartsWith(PdfNamedAction.b("쪈", num)))
					{
						num2 = 30;
						continue;
					}
					text += this.ᜀ(c2, text3);
					num2 = 17;
					continue;
				}
				case 27:
					goto IL_01AE;
				case 28:
					num2 = 26;
					continue;
				case 29:
				{
					string text3;
					if (text3.Length > 1)
					{
						num2 = 28;
						continue;
					}
					text += this.ᜎ(text3);
					num2 = 13;
					continue;
				}
				case 30:
				{
					string text3;
					string text2 = text3.Substring(1);
					int num4 = 0;
					num2 = 2;
					continue;
				}
				case 31:
					if (c2 == '\\')
					{
						num2 = 0;
						continue;
					}
					text += c2;
					num2 = 11;
					continue;
				}
				goto IL_00BF;
				IL_01AE:
				flag = false;
				num2 = 18;
				continue;
				IL_01BE:
				num5++;
				num2 = 15;
				continue;
				IL_023E:
				num2 = 4;
				continue;
				IL_031F:
				flag = false;
				num2 = 10;
			}
			return text;
			IL_00BF:
			text = string.Empty;
			flag = false;
			num5 = 0;
			num2 = 14;
			goto IL_0038;
		}
		}
	}

	// Token: 0x06002DD4 RID: 11732 RVA: 0x0023FA24 File Offset: 0x0023EA24
	private string ᜀ(string A_0, bool A_1)
	{
		switch (0)
		{
		default:
		{
			string text;
			for (;;)
			{
				text = string.Empty;
				bool flag = false;
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					string text2;
					switch (num2)
					{
					case 0:
						goto IL_0170;
					case 1:
					{
						text2 = "";
						char c;
						text2 += c;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0104;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					}
					case 2:
					{
						Dictionary<string, string> dictionary = this.ᜎ();
						char c;
						int num3 = (int)c;
						if (dictionary.ContainsKey(num3.ToString()))
						{
							num2 = 6;
							continue;
						}
						num2 = 21;
						continue;
					}
					case 3:
						goto IL_00EE;
					case 4:
						return text;
					case 5:
						goto IL_01E9;
					case 6:
					{
						Dictionary<string, string> dictionary2 = this.ᜎ();
						char c;
						int num4 = (int)c;
						text2 = dictionary2[num4.ToString()];
						num2 = 15;
						continue;
					}
					case 7:
						goto IL_0104;
					case 8:
						goto IL_0160;
					case 9:
						flag = true;
						num2 = 22;
						continue;
					case 10:
						num2 = 23;
						continue;
					case 11:
					{
						if (num >= A_0.Length)
						{
							num2 = 4;
							continue;
						}
						char c = A_0[num];
						num2 = 2;
						continue;
					}
					case 12:
					{
						char c2;
						if (c2 != 'n')
						{
							num2 = 10;
							continue;
						}
						int num5 = 10;
						text += this.ᜎ()[num5.ToString()];
						if (true)
						{
						}
						num2 = 18;
						continue;
					}
					case 13:
					{
						char c;
						char c2 = c;
						num2 = 12;
						continue;
					}
					case 14:
						goto IL_01E9;
					case 15:
						if (text2.Length > 1)
						{
							num2 = 1;
							continue;
						}
						goto IL_00EE;
					case 16:
						num2 = 8;
						continue;
					case 17:
						goto IL_0170;
					case 18:
						goto IL_0160;
					case 19:
					{
						char c;
						if (c == '\\')
						{
							num2 = 9;
							continue;
						}
						text += c;
						num2 = 5;
						continue;
					}
					case 20:
						goto IL_0160;
					case 21:
						if (flag)
						{
							num2 = 13;
							continue;
						}
						num2 = 19;
						continue;
					case 22:
						goto IL_01E9;
					case 23:
					{
						char c2;
						if (c2 != 'r')
						{
							num2 = 16;
							continue;
						}
						int num6 = 13;
						text += this.ᜎ()[num6.ToString()];
						num2 = 20;
						continue;
					}
					}
					break;
					IL_00EE:
					text += text2;
					flag = false;
					num2 = 7;
					continue;
					IL_0160:
					flag = false;
					num2 = 14;
					continue;
					IL_0170:
					num2 = 11;
					continue;
					IL_01E9:
					num++;
					num2 = 17;
					continue;
					IL_0104:
					goto IL_01E9;
				}
			}
			return text;
		}
		}
	}

	// Token: 0x06002DD5 RID: 11733 RVA: 0x0023FD24 File Offset: 0x0023ED24
	private string ᜀ(string A_0)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 12;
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
					case 1:
						goto IL_03DD;
					case 2:
					{
						if (!A_0.Contains(PdfNamedAction.b("튍", num)))
						{
							num2 = 11;
							continue;
						}
						int num3 = A_0.IndexOf('\\');
						string text = string.Empty;
						num2 = 21;
						continue;
					}
					case 5:
						spr᱅.᠒ = new Dictionary<string, int>(8)
						{
							{
								PdfNamedAction.b("\uef8d", num),
								0
							},
							{
								PdfNamedAction.b("\uec8d", num),
								1
							},
							{
								PdfNamedAction.b("\ue88d", num),
								2
							},
							{
								PdfNamedAction.b("\ue08d", num),
								3
							},
							{
								PdfNamedAction.b("ﲍ", num),
								4
							},
							{
								PdfNamedAction.b("揄", num),
								5
							},
							{
								PdfNamedAction.b("\uf88d", num),
								6
							},
							{
								PdfNamedAction.b("ꦍ", num),
								7
							}
						};
						num2 = 22;
						continue;
					case 6:
						num2 = 15;
						continue;
					case 9:
						num2 = 18;
						continue;
					case 10:
					{
						string text;
						string text2;
						if ((text2 = text) != null)
						{
							num2 = 13;
							continue;
						}
						goto IL_01CA;
					}
					case 11:
						goto IL_035E;
					case 13:
						num2 = 23;
						continue;
					case 14:
					{
						int num3;
						string text = A_0.Substring(num3 + 1, 1);
						num2 = 1;
						continue;
					}
					case 15:
					{
						int num4;
						switch (num4)
						{
						case 0:
							A_0 = A_0.Replace(PdfNamedAction.b("튍\uf18f", num), PdfNamedAction.b("覍", num));
							num2 = 20;
							continue;
						case 1:
							A_0 = A_0.Replace(PdfNamedAction.b("튍\uf28f", num), PdfNamedAction.b("蚍", num));
							num2 = 3;
							continue;
						case 2:
							A_0 = A_0.Replace(PdfNamedAction.b("튍\uf68f", num), PdfNamedAction.b("芍", num));
							num2 = 0;
							continue;
						case 3:
							A_0 = A_0.Replace(PdfNamedAction.b("튍ﺏ", num), PdfNamedAction.b("蒍", num));
							num2 = 19;
							continue;
						case 4:
							A_0 = A_0.Replace(PdfNamedAction.b("튍\ue28f", num), PdfNamedAction.b("莍", num));
							num2 = 8;
							continue;
						case 5:
							A_0 = A_0.Replace(PdfNamedAction.b("튍\ue48f", num), PdfNamedAction.b("融", num));
							num2 = 4;
							continue;
						case 6:
							A_0 = A_0.Replace(PdfNamedAction.b("튍\ue68f", num), PdfNamedAction.b("薍", num));
							num2 = 17;
							continue;
						case 7:
							A_0 = A_0.Replace(PdfNamedAction.b("튍랏", num), PdfNamedAction.b("ꦍ", num));
							num2 = 24;
							continue;
						default:
							num2 = 9;
							continue;
						}
						break;
					}
					case 16:
					{
						string text2;
						int num4;
						if (spr᱅.᠒.TryGetValue(text2, out num4))
						{
							goto IL_0422;
						}
						goto IL_01CA;
					}
					case 18:
						goto IL_01CA;
					case 21:
					{
						int num3;
						if (num3 + 1 < A_0.Length)
						{
							num2 = 14;
							continue;
						}
						goto IL_03DD;
					}
					case 22:
						goto IL_0402;
					case 23:
						if (spr᱅.᠒ == null)
						{
							num2 = 5;
							continue;
						}
						goto IL_0402;
					}
					goto IL_00AC;
					IL_01CA:
					A_0 = A_0.Replace(PdfNamedAction.b("튍", num), "");
					num2 = 7;
					continue;
					IL_032D:
					num2 = 2;
					continue;
					IL_00AC:
					goto IL_032D;
					IL_03DD:
					num2 = 10;
					continue;
					IL_0402:
					num2 = 16;
					continue;
				}
				IL_0422:
				num2 = 6;
			}
			IL_035E:
			if (true)
			{
			}
			return A_0;
		}
		}
	}

	// Token: 0x06002DD6 RID: 11734 RVA: 0x002401E8 File Offset: 0x0023F1E8
	internal Dictionary<double, string> \u1712()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_0066;
			case 2:
				this.ᜅ = this.ᜄ();
				num = 1;
				continue;
			}
			IL_001C:
			if (this.ᜅ != null)
			{
				break;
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
				if (true)
				{
				}
				num = 2;
				continue;
			}
			goto IL_001C;
		}
		IL_0066:
		return this.ᜅ;
	}

	// Token: 0x06002DD7 RID: 11735 RVA: 0x00240270 File Offset: 0x0023F270
	internal Dictionary<string, string> ᜎ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0066;
			case 1:
				this.ᜆ = this.ᜃ();
				num = 0;
				continue;
			}
			IL_001C:
			if (this.ᜆ != null)
			{
				break;
			}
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
				num = 1;
				continue;
			}
			goto IL_001C;
		}
		IL_0066:
		return this.ᜆ;
	}

	// Token: 0x06002DD8 RID: 11736 RVA: 0x002402F8 File Offset: 0x0023F2F8
	public string ᜇ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				this.ᜈ = this.ᜁ();
				num = 2;
				continue;
			case 2:
				goto IL_0066;
			}
			IL_001C:
			if (true)
			{
			}
			if (this.ᜈ != null)
			{
				break;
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
				num = 1;
				continue;
			}
			goto IL_001C;
		}
		IL_0066:
		return this.ᜈ;
	}

	// Token: 0x06002DD9 RID: 11737 RVA: 0x00240380 File Offset: 0x0023F380
	public KeyValuePair<string, string> ᜑ()
	{
		if (true)
		{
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
			if (this.ᜉ.Value == null)
			{
				return this.ᜀ();
			}
			break;
		}
		return this.ᜉ;
	}

	// Token: 0x06002DDA RID: 11738 RVA: 0x002403D8 File Offset: 0x0023F3D8
	internal bool \u1713()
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
		return this.ᜊ;
	}

	// Token: 0x06002DDB RID: 11739 RVA: 0x0024041C File Offset: 0x0023F41C
	internal void ᜀ(bool A_0)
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
		this.ᜊ = A_0;
	}

	// Token: 0x06002DDC RID: 11740 RVA: 0x00240460 File Offset: 0x0023F460
	internal bool ᜈ()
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
		return !(this.\u1712 is Type3Font);
	}

	// Token: 0x06002DDD RID: 11741 RVA: 0x002404AC File Offset: 0x0023F4AC
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u2283()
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
	}

	// Token: 0x04002437 RID: 9271
	public const string ᜀ = "FontFile";

	// Token: 0x04002438 RID: 9272
	public const string ᜁ = "FontFile2";

	// Token: 0x04002439 RID: 9273
	public const string ᜂ = "FontFile3";

	// Token: 0x0400243A RID: 9274
	public const string ᜃ = "Flags";

	// Token: 0x0400243B RID: 9275
	private const string ᜄ = "\ufffd";

	// Token: 0x0400243C RID: 9276
	private Dictionary<double, string> ᜅ;

	// Token: 0x0400243D RID: 9277
	private Dictionary<string, string> ᜆ;

	// Token: 0x0400243E RID: 9278
	private spr\u1C3E ᜇ;

	// Token: 0x0400243F RID: 9279
	private string ᜈ;

	// Token: 0x04002440 RID: 9280
	private KeyValuePair<string, string> ᜉ;

	// Token: 0x04002441 RID: 9281
	private bool ᜊ;

	// Token: 0x04002442 RID: 9282
	internal spr\u2283.ᜀ ᜋ;

	// Token: 0x04002443 RID: 9283
	internal static Dictionary<string, string> ᜌ;

	// Token: 0x04002444 RID: 9284
	private readonly PrivateFontCollection ᜍ = new PrivateFontCollection();

	// Token: 0x04002445 RID: 9285
	private Dictionary<float, Font> ᜎ;

	// Token: 0x04002446 RID: 9286
	private FontStyle ᜏ;

	// Token: 0x04002447 RID: 9287
	private PdfPageBase ᜐ;

	// Token: 0x04002448 RID: 9288
	private spr\u25C9 ᜑ;

	// Token: 0x04002449 RID: 9289
	internal PDFFontViewer \u1712;

	// Token: 0x0400244A RID: 9290
	private string \u1713 = string.Empty;

	// Token: 0x0400244B RID: 9291
	private string \u1714 = string.Empty;

	// Token: 0x0400244C RID: 9292
	private PrivateFontCollection \u1715 = new PrivateFontCollection();

	// Token: 0x0400244D RID: 9293
	internal spr\u2392 \u1716;

	// Token: 0x0400244E RID: 9294
	internal sprᜠ \u1717;

	// Token: 0x0400244F RID: 9295
	internal List<char> \u1718;

	// Token: 0x04002450 RID: 9296
	private spr\u22B8 \u1719;

	// Token: 0x04002451 RID: 9297
	private PDFFontDescriptor \u171A;

	// Token: 0x04002452 RID: 9298
	internal float[] \u171B;

	// Token: 0x04002453 RID: 9299
	private int \u171C = -1;

	// Token: 0x04002454 RID: 9300
	private int \u171D = -1;

	// Token: 0x04002455 RID: 9301
	private bool \u171E;

	// Token: 0x02000638 RID: 1592
	// (Invoke) Token: 0x06002DDF RID: 11743
	internal delegate void ᜀ(string A_0, spr\u2283 A_1, string A_2, bool A_3);
}
