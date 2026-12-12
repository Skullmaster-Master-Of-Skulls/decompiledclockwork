using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Xml;
using Spire.CompoundFile.Doc;
using Spire.CompoundFile.Doc.Native;
using Spire.Doc;
using Spire.Doc.Collections;
using Spire.Doc.Documents;
using Spire.Doc.Documents.Converters;
using Spire.Doc.Fields;
using Spire.Doc.Formatting;
using Spire.Doc.Interface;
using Spire.Layouting;

// Token: 0x0200025D RID: 605
internal class sprᣑ
{
	// Token: 0x06001E58 RID: 7768 RVA: 0x001E23A8 File Offset: 0x001E13A8
	internal Dictionary<string, int> \u1717()
	{
		int num = 2;
		for (;;)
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
				switch (num)
				{
				case 0:
					this.ᜤ = new Dictionary<string, int>();
					num = 1;
					continue;
				case 1:
					goto IL_0065;
				}
				break;
			}
			if (this.ᜤ != null)
			{
				break;
			}
			num = 0;
		}
		IL_0065:
		return this.ᜤ;
	}

	// Token: 0x06001E59 RID: 7769 RVA: 0x001E242C File Offset: 0x001E142C
	internal Dictionary<string, Comment> \u1716()
	{
		int num = 0;
		for (;;)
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
				switch (num)
				{
				case 1:
					this.ᜆ();
					num = 2;
					continue;
				case 2:
					goto IL_0060;
				}
				break;
			}
			if (this.ᜡ != null)
			{
				break;
			}
			num = 1;
		}
		IL_0060:
		return this.ᜡ;
	}

	// Token: 0x06001E5A RID: 7770 RVA: 0x001E24AC File Offset: 0x001E14AC
	internal Stack<Comment> \u171A()
	{
		int num = 2;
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
				switch (num)
				{
				case 0:
					this.ᜢ = new Stack<Comment>();
					if (true)
					{
					}
					num = 1;
					continue;
				case 1:
					goto IL_0065;
				}
				break;
			}
			if (this.ᜢ != null)
			{
				break;
			}
			num = 0;
		}
		IL_0065:
		return this.ᜢ;
	}

	// Token: 0x06001E5B RID: 7771 RVA: 0x001E2530 File Offset: 0x001E1530
	private Stack<int> \u1715()
	{
		int num = 2;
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
				switch (num)
				{
				case 0:
					this.ᜥ = new Stack<int>();
					if (true)
					{
					}
					num = 1;
					continue;
				case 1:
					goto IL_0065;
				}
				break;
			}
			if (this.ᜥ != null)
			{
				break;
			}
			num = 0;
		}
		IL_0065:
		return this.ᜥ;
	}

	// Token: 0x06001E5C RID: 7772 RVA: 0x001E25B4 File Offset: 0x001E15B4
	private Comment \u1714()
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.ᜢ.Count > 0)
				{
					num = 1;
					continue;
				}
				goto IL_008C;
			case 1:
				goto IL_008A;
			case 2:
				if (true)
				{
				}
				num = 0;
				continue;
			}
			if (this.ᜢ == null)
			{
				goto IL_008C;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_004E;
			default:
				if (false)
				{
				}
				num = 2;
				break;
			}
		}
		IL_004E:
		return this.ᜢ.Peek();
		IL_008A:
		goto IL_004E;
		IL_008C:
		return null;
	}

	// Token: 0x06001E5D RID: 7773 RVA: 0x001E2650 File Offset: 0x001E1650
	private Stack<Field> \u1713()
	{
		int num = 1;
		for (;;)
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
				switch (num)
				{
				case 0:
					goto IL_0065;
				case 2:
					this.\u171D = new Stack<Field>();
					num = 0;
					continue;
				}
				break;
			}
			if (this.\u171D != null)
			{
				break;
			}
			num = 2;
		}
		IL_0065:
		return this.\u171D;
	}

	// Token: 0x06001E5E RID: 7774 RVA: 0x001E26D4 File Offset: 0x001E16D4
	private Field \u1712()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				if (this.\u171D.Count > 0)
				{
					num = 3;
					continue;
				}
				goto IL_008C;
			case 2:
				num = 1;
				continue;
			case 3:
				goto IL_008A;
			}
			if (true)
			{
			}
			if (this.\u171D == null)
			{
				goto IL_008C;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0056;
			default:
				if (false)
				{
				}
				num = 2;
				break;
			}
		}
		IL_0056:
		return this.\u171D.Peek();
		IL_008A:
		goto IL_0056;
		IL_008C:
		return null;
	}

	// Token: 0x06001E5F RID: 7775 RVA: 0x001E2770 File Offset: 0x001E1770
	private List<DictionaryEntry> ᜑ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.\u1718.Count == 0)
				{
					num = 2;
					continue;
				}
				goto IL_00A2;
			case 2:
				goto IL_0036;
			case 3:
				goto IL_0080;
			case 4:
				goto IL_007E;
			}
			if (this.\u1718 != null)
			{
				num = 3;
				continue;
			}
			IL_0036:
			this.\u1718 = new List<DictionaryEntry>();
			this.ᜀ(true);
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0080:
				num = 0;
				continue;
			}
			if (false)
			{
			}
			if (true)
			{
			}
			num = 4;
		}
		IL_007E:
		IL_00A2:
		return this.\u1718;
	}

	// Token: 0x06001E60 RID: 7776 RVA: 0x001E2828 File Offset: 0x001E1828
	private List<DictionaryEntry> ᜐ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				for (;;)
				{
					this.\u1719 = new List<DictionaryEntry>();
					this.ᜀ(false);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0068;
					}
				}
				IL_0068:
				if (false)
				{
				}
				num = 2;
				continue;
			case 2:
				goto IL_0076;
			}
			if (true)
			{
			}
			if (this.\u1719 != null)
			{
				break;
			}
			num = 0;
		}
		IL_0076:
		return this.\u1719;
	}

	// Token: 0x06001E61 RID: 7777 RVA: 0x001E28B4 File Offset: 0x001E18B4
	private Dictionary<string, string> ᜏ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_006F;
			case 2:
				for (;;)
				{
					this.\u1715 = new Dictionary<string, string>();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0059;
					}
				}
				IL_0059:
				if (false)
				{
				}
				if (true)
				{
				}
				num = 0;
				continue;
			}
			if (this.\u1715 != null)
			{
				break;
			}
			num = 2;
		}
		IL_006F:
		return this.\u1715;
	}

	// Token: 0x06001E62 RID: 7778 RVA: 0x001E2938 File Offset: 0x001E1938
	private Dictionary<string, string> ᜎ()
	{
		if (true)
		{
		}
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				for (;;)
				{
					this.\u1714 = new Dictionary<string, string>();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0061;
					}
				}
				IL_0061:
				if (false)
				{
				}
				num = 1;
				continue;
			case 1:
				goto IL_006F;
			}
			if (this.\u1714 != null)
			{
				break;
			}
			num = 0;
		}
		IL_006F:
		return this.\u1714;
	}

	// Token: 0x06001E63 RID: 7779 RVA: 0x001E29BC File Offset: 0x001E19BC
	private Dictionary<string, string> ᜍ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_006F;
			case 1:
				for (;;)
				{
					this.\u1713 = new Dictionary<string, string>();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0061;
					}
				}
				IL_0061:
				if (false)
				{
				}
				num = 0;
				continue;
			}
			if (true)
			{
			}
			if (this.\u1713 != null)
			{
				break;
			}
			num = 1;
		}
		IL_006F:
		return this.\u1713;
	}

	// Token: 0x06001E64 RID: 7780 RVA: 0x001E2A40 File Offset: 0x001E1A40
	internal Dictionary<string, DocPicture> \u1719()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				for (;;)
				{
					this.\u1712 = new Dictionary<string, DocPicture>();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0061;
					}
				}
				IL_0061:
				if (false)
				{
				}
				num = 1;
				continue;
			case 1:
				goto IL_006F;
			}
			if (true)
			{
			}
			if (this.\u1712 != null)
			{
				break;
			}
			num = 0;
		}
		IL_006F:
		return this.\u1712;
	}

	// Token: 0x06001E65 RID: 7781 RVA: 0x001E2AC4 File Offset: 0x001E1AC4
	internal Dictionary<string, DictionaryEntry> \u1718()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				for (;;)
				{
					this.ᜎ = new Dictionary<string, DictionaryEntry>();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0061;
					}
				}
				IL_0061:
				if (false)
				{
				}
				num = 2;
				continue;
			case 2:
				goto IL_006F;
			}
			if (true)
			{
			}
			if (this.ᜎ != null)
			{
				break;
			}
			num = 0;
		}
		IL_006F:
		return this.ᜎ;
	}

	// Token: 0x06001E66 RID: 7782 RVA: 0x001E2B48 File Offset: 0x001E1B48
	private Dictionary<string, bool> ᜌ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				if (true)
				{
				}
				for (;;)
				{
					this.ᜏ = new Dictionary<string, bool>();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0061;
					}
				}
				IL_0061:
				if (false)
				{
				}
				num = 2;
				continue;
			case 2:
				goto IL_006F;
			}
			if (this.ᜏ != null)
			{
				break;
			}
			num = 1;
		}
		IL_006F:
		return this.ᜏ;
	}

	// Token: 0x06001E67 RID: 7783 RVA: 0x001E2BCC File Offset: 0x001E1BCC
	private Dictionary<string, string> ᜋ()
	{
		if (true)
		{
		}
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_006F;
			case 1:
				for (;;)
				{
					this.ᜐ = new Dictionary<string, string>();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0061;
					}
				}
				IL_0061:
				if (false)
				{
				}
				num = 0;
				continue;
			}
			if (this.ᜐ != null)
			{
				break;
			}
			num = 1;
		}
		IL_006F:
		return this.ᜐ;
	}

	// Token: 0x06001E68 RID: 7784 RVA: 0x001E2C50 File Offset: 0x001E1C50
	private Dictionary<string, Dictionary<string, DictionaryEntry>> ᜊ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				for (;;)
				{
					this.ᜑ = new Dictionary<string, Dictionary<string, DictionaryEntry>>();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0059;
					}
				}
				IL_0059:
				if (false)
				{
				}
				if (true)
				{
				}
				num = 1;
				continue;
			case 1:
				goto IL_006F;
			}
			if (this.ᜑ != null)
			{
				break;
			}
			num = 0;
		}
		IL_006F:
		return this.ᜑ;
	}

	// Token: 0x06001E69 RID: 7785 RVA: 0x001E2CD4 File Offset: 0x001E1CD4
	private Dictionary<string, string> ᜉ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				for (;;)
				{
					this.ᜍ = new Dictionary<string, string>();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0061;
					}
				}
				IL_0061:
				if (false)
				{
				}
				num = 2;
				continue;
			case 2:
				goto IL_006F;
			}
			if (true)
			{
			}
			if (this.ᜍ != null)
			{
				break;
			}
			num = 1;
		}
		IL_006F:
		return this.ᜍ;
	}

	// Token: 0x06001E6A RID: 7786 RVA: 0x001E2D58 File Offset: 0x001E1D58
	private Dictionary<string, string> ᜈ()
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
		return this.ᜄ.StyleNameIds;
	}

	// Token: 0x06001E6B RID: 7787 RVA: 0x001E2DA0 File Offset: 0x001E1DA0
	private Dictionary<string, string> ᜇ()
	{
		int num = 2;
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				goto IL_006F;
			case 1:
				for (;;)
				{
					this.ᜌ = new Dictionary<string, string>();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0061;
					}
				}
				IL_0061:
				if (false)
				{
				}
				num = 0;
				continue;
			}
			if (this.ᜌ != null)
			{
				break;
			}
			num = 1;
		}
		IL_006F:
		return this.ᜌ;
	}

	// Token: 0x06001E6C RID: 7788 RVA: 0x001E2E24 File Offset: 0x001E1E24
	private void ᜀ(ParagraphBase A_0, IParagraph A_1)
	{
		for (;;)
		{
			A_1.Items.Add(A_0);
			int num = 7;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 10;
					continue;
				case 1:
					num = 6;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00EE;
					default:
						if (false)
						{
						}
						if (this.\u1712() != A_0)
						{
							num = 5;
							continue;
						}
						return;
					}
					break;
				case 3:
					goto IL_00EE;
				case 4:
					if (!this.\u1712().IsFieldRange)
					{
						if (true)
						{
						}
						num = 1;
						continue;
					}
					return;
				case 5:
					num = 14;
					continue;
				case 6:
					if (this.\u1712().Owner != A_0)
					{
						num = 11;
						continue;
					}
					return;
				case 7:
					if (this.\u1712() != null)
					{
						num = 12;
						continue;
					}
					return;
				case 8:
					return;
				case 9:
					num = 13;
					continue;
				case 10:
					if (this.\u1712().Type != FieldType.FieldHyperlink)
					{
						num = 3;
						continue;
					}
					return;
				case 11:
					num = 2;
					continue;
				case 12:
					num = 4;
					continue;
				case 13:
					if (this.\u1712().Type != FieldType.FieldLink)
					{
						num = 0;
						continue;
					}
					return;
				case 14:
					if (this.\u1712().Type != FieldType.FieldEmbed)
					{
						num = 9;
						continue;
					}
					return;
				}
				break;
				IL_00EE:
				this.ᜀ(A_0);
				num = 8;
			}
		}
	}

	// Token: 0x06001E6D RID: 7789 RVA: 0x001E2FD4 File Offset: 0x001E1FD4
	internal Document ᜀ(string A_0, Document A_1)
	{
		int num = 13;
		for (;;)
		{
			this.ᜂ = new spr\u1FDD();
			int num2 = 3;
			for (;;)
			{
				FileStream fileStream;
				switch (num2)
				{
				case 0:
					goto IL_0168;
				case 1:
					if (A_0.Length == 0)
					{
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					goto IL_011F;
				case 2:
					num2 = 1;
					continue;
				case 3:
					if (A_0 != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_016A;
				case 4:
					try
					{
						num2 = 4;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_00E0;
							case 1:
								goto IL_00D5;
							case 2:
								goto IL_00B5;
							case 3:
								goto IL_00D5;
							}
							if (A_1.ᜉ(fileStream))
							{
								num2 = 2;
								continue;
							}
							this.ᜂ.ᜁ(fileStream, false);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num2 = 1;
								continue;
							}
							IL_00B5:
							Stream stream = this.ᜀ(fileStream, A_1);
							this.ᜂ.ᜁ(stream, false);
							num2 = 3;
							continue;
							IL_00D5:
							num2 = 0;
						}
						IL_00E0:
						goto IL_017E;
					}
					finally
					{
						num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								((IDisposable)fileStream).Dispose();
								num2 = 2;
								continue;
							case 2:
								goto IL_011C;
							}
							if (fileStream == null)
							{
								break;
							}
							num2 = 0;
						}
						IL_011C:;
					}
					goto IL_011F;
				}
				break;
				IL_011F:
				fileStream = new FileStream(A_0, FileMode.Open, FileAccess.Read);
				num2 = 4;
			}
		}
		IL_0168:
		IL_016A:
		throw new ArgumentOutOfRangeException(ClipboardData.b("\u1a72᭴ݶ౸\u0f7a㭼ᙾ\ued80\ue682쮄\ue686\ue488\uee8a", num));
		IL_017E:
		this.ᜄ = A_1;
		this.ᜁ(A_1);
		return A_1;
	}

	// Token: 0x06001E6E RID: 7790 RVA: 0x001E3180 File Offset: 0x001E2180
	internal Document ᜁ(Stream A_0, Document A_1)
	{
		for (;;)
		{
			this.ᜂ = new spr\u1FDD();
			int num = 0;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					if (A_1.ᜉ(A_0))
					{
						num = 2;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0081;
					default:
						if (false)
						{
						}
						this.ᜂ.ᜁ(A_0, false);
						num = 1;
						continue;
					}
					break;
				case 1:
					goto IL_0081;
				case 2:
				{
					Stream stream = this.ᜀ(A_0, A_1);
					this.ᜂ.ᜁ(stream, false);
					num = 3;
					continue;
				}
				case 3:
					goto IL_00A4;
				}
				break;
			}
		}
		IL_0081:
		IL_00A4:
		this.ᜄ = A_1;
		this.ᜁ(A_1);
		return A_1;
	}

	// Token: 0x06001E6F RID: 7791 RVA: 0x001E3244 File Offset: 0x001E2244
	private Stream ᜀ(Stream A_0, Document A_1)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_004C;
				case 1:
					goto IL_0073;
				case 2:
				{
					bool flag;
					if (!flag)
					{
						num2 = 1;
						continue;
					}
					Stream stream;
					return stream;
				}
				case 3:
					try
					{
						for (;;)
						{
							spr\u21F4 spr_u21F;
							spr\u2547 spr_u = spr_u21F.ᜀ();
							spr\u1AED spr_u1AED = new spr\u1AED();
							spr\u1AED.EncrytionType encrytionType = spr_u1AED.ᜀ(spr_u);
							spr\u1AED.EncrytionType encrytionType2 = encrytionType;
							num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									switch (encrytionType2)
									{
									case spr\u1AED.EncrytionType.Standard:
									{
										bool flag = true;
										spr\u19E4 spr_u19E = new spr\u19E4();
										spr_u19E.ᜃ(spr_u);
										num2 = 4;
										continue;
									}
									case spr\u1AED.EncrytionType.Agile:
									{
										bool flag = true;
										spr\u2532 spr_u2 = new spr\u2532();
										spr_u2.ᜃ(spr_u);
										num2 = 9;
										continue;
									}
									default:
										num2 = 3;
										continue;
									}
									break;
								case 1:
									goto IL_01FF;
								case 2:
									goto IL_020B;
								case 3:
									num2 = 5;
									continue;
								case 4:
								{
									spr\u19E4 spr_u19E;
									if (!spr_u19E.ᜀ(A_1.\u171A))
									{
										num2 = 6;
										continue;
									}
									Stream stream = spr_u19E.ᜀ();
									num2 = 1;
									continue;
								}
								case 5:
									goto IL_01FF;
								case 6:
									goto IL_0171;
								case 7:
									goto IL_011B;
								case 8:
									goto IL_01C2;
								case 9:
								{
									spr\u2532 spr_u2;
									if (!spr_u2.ᜀ(A_1.\u171A))
									{
										num2 = 8;
										continue;
									}
									Stream stream = spr_u2.ᜀ();
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_011B;
									default:
										if (false)
										{
										}
										num2 = 7;
										continue;
									}
									break;
								}
								}
								break;
								IL_01FF:
								num2 = 2;
								continue;
								IL_011B:
								goto IL_01FF;
							}
						}
						IL_0171:
						throw new Exception(ClipboardData.b("㑦ᥨ\u0e6a\u0e6cٮᝰ\u1a72\u1074፶奸\u0b7aᱼ౾\uf280\uf482\uea84\uf586\ued88ꮊ꾌", num) + A_1.\u171A + ClipboardData.b("䕦䥨ɪṬ佮ᡰᵲᙴᡶ\u0b78ॺ\u187c᱾\uf580ꊂ", num));
						IL_01C2:
						throw new Exception(ClipboardData.b("⍦٨ࡪᡬɮᑰᵲŴ坶ၸࡺ嵼\u1a7e\uef80\ue082\uf784ﺆ麗ﾊ\ue88c\ueb8e붐뎒\uda94\ue796ﲘ\uf59a붜\ueb9e즠욢薤\ud7a6좨\ud8aa\udeac\ud8ae\udeb0솲톴鞶ힸ\udeba\ud8bc\udbbe닀\ue3c2뗄ꛆ뫈룊뫌ꃎꏐ럒ﯔ", num));
						IL_020B:
						goto IL_0051;
					}
					finally
					{
						num2 = 2;
						for (;;)
						{
							spr\u21F4 spr_u21F;
							switch (num2)
							{
							case 0:
								spr_u21F.Dispose();
								num2 = 1;
								continue;
							case 1:
								goto IL_024B;
							}
							if (spr_u21F == null)
							{
								break;
							}
							num2 = 0;
						}
						IL_024B:;
					}
					goto IL_024E;
					IL_0051:
					num2 = 2;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 0;
				}
				else
				{
					Stream stream = new MemoryStream();
					bool flag = false;
					spr\u21F4 spr_u21F = A_1.ᜊ(A_0);
					num2 = 3;
				}
			}
			IL_004C:
			goto IL_024E;
			IL_0073:
			if (true)
			{
			}
			throw new ApplicationException(ClipboardData.b("て᭨Ѫ\u036c\u086e兰⑲\u1a74նᵸ孺\u0b7c\u1a7e\uf380\uf082\uec84\ue886\ue788", num));
			IL_024E:
			throw new ArgumentNullException(ClipboardData.b("ᑦᵨᥪ\u086c\u0e6eᱰ", num));
		}
		}
	}

	// Token: 0x06001E70 RID: 7792 RVA: 0x001E3510 File Offset: 0x001E2510
	private void ᜁ(Document A_0)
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
		spr᪆ spr᪆ = new spr᪆();
		spr᪆.ᜀ(this.ᜂ);
		A_0.DocxPackage = spr᪆;
		this.ᜀ(A_0);
		this.ᜀ(spr᪆);
		this.ᜁ(spr᪆);
		this.ᜂ.ᜁ();
	}

	// Token: 0x06001E71 RID: 7793 RVA: 0x001E3584 File Offset: 0x001E2584
	private void ᜀ(Document A_0)
	{
		int num = 0;
		for (;;)
		{
			bool flag = false;
			A_0.DetectedFormatType = FileFormat.Docx;
			XmlReader xmlReader = XmlReader.Create(A_0.DocxPackage.ᜁ()[ClipboardData.b("㵥⭧թɫ\u1a6dᕯᱱs⥵ⱷ\u0379౻᭽\uf37f\udf81ꪃﺅ\ue587\ue689", num)].ᜁ());
			int num2 = 12;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (xmlReader.LocalName == ClipboardData.b("⥥ṧཀྵṫᱭ\u196fᙱᅳ", num))
					{
						num2 = 13;
						continue;
					}
					goto IL_0274;
				case 1:
					A_0.DetectedFormatType = FileFormat.Dotx2010;
					num2 = 23;
					continue;
				case 2:
					goto IL_01E9;
				case 3:
					if (xmlReader.LocalName != ClipboardData.b("㉥ᅧ\u1a69५ᵭ", num))
					{
						num2 = 22;
						continue;
					}
					xmlReader.Read();
					num2 = 10;
					continue;
				case 4:
					A_0.DetectedFormatType = FileFormat.Docm2010;
					num2 = 9;
					continue;
				case 5:
					num2 = 3;
					continue;
				case 6:
					flag = true;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_03B3;
					default:
						if (false)
						{
						}
						num2 = 25;
						continue;
					}
					break;
				case 7:
					if (xmlReader.NodeType == XmlNodeType.Element)
					{
						num2 = 5;
						continue;
					}
					xmlReader.Read();
					num2 = 11;
					continue;
				case 8:
					if (!(xmlReader.LocalName != ClipboardData.b("㉥ᅧ\u1a69५ᵭ", num)))
					{
						num2 = 19;
						continue;
					}
					num2 = 0;
					continue;
				case 9:
					goto IL_01A3;
				case 10:
					goto IL_0131;
				case 11:
					goto IL_0167;
				case 12:
					goto IL_0167;
				case 13:
					num2 = 24;
					continue;
				case 14:
					goto IL_01A3;
				case 15:
				{
					string attribute = xmlReader.GetAttribute(ClipboardData.b("㙥१ᡩᡫ\u206dᅯάᅳ", num));
					num2 = 20;
					continue;
				}
				case 16:
					if (xmlReader.GetAttribute(ClipboardData.b("╥ݧѩᡫ୭ṯٱ\u2073\u0f75ࡷό", num)) == ClipboardData.b("ݥᡧ\u1a69kݭ፯፱sή\u1777ᑹ卻ࡽ\uee7f\ue681ꪃ\ueb85ﮇ\ua789ﮋ\ue18d\ue28f\uf691몓\uf295\uf797蓮\ue99b\uf39d얟첡킣袥얧쮩쾫\udcad\udfaf\uf7b1\udab3ힵ\udab7횹\ud9bb\udabd\ueebf꿁ꗃ꿅ꛇ\ue1c9듋ꏍ볏", num))
					{
						num2 = 4;
						continue;
					}
					goto IL_0274;
				case 17:
					goto IL_0131;
				case 18:
					if (xmlReader.GetAttribute(ClipboardData.b("╥ݧѩᡫ୭ṯٱ\u2073\u0f75ࡷό", num)) == ClipboardData.b("ݥᡧ\u1a69kݭ፯፱sή\u1777ᑹ卻ࡽ\uee7f\ue681ꪃ\ueb85ﮇ\ua789ﮋ\ue18d\ue28f\uf691몓\ue295ﶗ\uf799\uec9b\uf29d솟횡솣袥얧쮩쾫\udcad\udfaf\uf7b1\udab3ힵ\udab7횹\ud9bb\udabd钿ꟁ꧃뛅\ua4c7ꯉ룋ꯍﻏ뿑뗓뿕뛗\uf1d9ꓛ돝賟", num))
					{
						num2 = 26;
						continue;
					}
					num2 = 16;
					continue;
				case 19:
					goto IL_01A3;
				case 20:
				{
					string attribute;
					if (ClipboardData.b("䥥ὧթṫ੭彯ᙱ\u1b73ᕵ൷\u1779\u197bၽ\uf47f겁ﲃ\ueb85\ue487", num) == attribute)
					{
						if (true)
						{
						}
						num2 = 6;
						continue;
					}
					goto IL_0274;
				}
				case 21:
					if (!flag)
					{
						num2 = 2;
						continue;
					}
					return;
				case 22:
					goto IL_030D;
				case 23:
					goto IL_01A3;
				case 24:
					if (xmlReader.HasAttributes)
					{
						num2 = 15;
						continue;
					}
					goto IL_0274;
				case 25:
					if (xmlReader.GetAttribute(ClipboardData.b("╥ݧѩᡫ୭ṯٱ\u2073\u0f75ࡷό", num)) == ClipboardData.b("ݥᡧ\u1a69kݭ፯፱sή\u1777ᑹ卻ࡽ\uee7f\ue681ꪃ\ue985\uf887\uef89\ue28b\uf68dﶏﺑ\uf293秊\uea97\uf799ﶛ\uea9d펟辡쮣삥캧쎩쾫쮭풯\uddb1ힳ쎵햷\udfb9튻쪽\ueebf뗁ꯃ듅곇뫉뻋ꇍ돏럑ꟓꗕ뇗듙믛돝賟쳡郣菥藧髩胫迭蓯韱\udaf3鯵駷鏹鋻헽磿漁栃", num))
					{
						num2 = 1;
						continue;
					}
					goto IL_03B3;
				case 26:
					A_0.DetectedFormatType = FileFormat.Dotm2010;
					num2 = 14;
					continue;
				}
				break;
				IL_0131:
				num2 = 8;
				continue;
				IL_0167:
				num2 = 7;
				continue;
				IL_01A3:
				A_0.DocxPackage.ᜁ()[ClipboardData.b("㵥⭧թɫ\u1a6dᕯᱱs⥵ⱷ\u0379౻᭽\uf37f\udf81ꪃﺅ\ue587\ue689", num)].ᜁ().Position = 0L;
				num2 = 21;
				continue;
				IL_0274:
				xmlReader.Read();
				num2 = 17;
				continue;
				IL_03B3:
				num2 = 18;
			}
		}
		IL_01E9:
		throw new XmlException(ClipboardData.b("㉥g\u0369Ὣ乭\u196fű味ᡵ\u1777\u0e79屻ώꁿ욁\ueb83\ue585\uf087ꪉ\ue88b\ue18d\uf38f\ue791煉\uf395\uf697\uee99늛", num));
		IL_030D:
		throw new XmlException(ClipboardData.b("⍥\u1067\u1a69५൭ѯ\u1771\u1073噵w\u1779ၻ幽\uf47f\ue381\ue383ꚅꪇ\ude89\uf58bﺍ\uf58f\ue191뚓", num));
	}

	// Token: 0x06001E72 RID: 7794 RVA: 0x001E398C File Offset: 0x001E298C
	internal void ᜀ(spr\u1FDD A_0, spr᪆ A_1, Document A_2)
	{
		int num = 12;
		for (;;)
		{
			this.ᜂ = A_0;
			this.ᜄ = A_2;
			this.ᜀ(A_1);
			this.ᜁ(A_1);
			sprᭇ sprᭇ = A_1.ᜁ(ClipboardData.b("ᅱųյ౷ᕹᅻ⭽쥿궁", num));
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (sprᭇ.ᜃ() == ClipboardData.b("ᅱųյ౷ᕹᅻ♽\ued7f\uee81ꮃ", num))
					{
						num2 = 5;
						continue;
					}
					goto IL_0116;
				case 1:
					goto IL_00B5;
				case 2:
					goto IL_0116;
				case 3:
					this.ᜄ.CustomUIPartContainer = sprᭇ;
					num2 = 1;
					continue;
				case 4:
					if (sprᭇ.ᜁ().ContainsKey(ClipboardData.b("ᅱųյ౷ᕹᅻ⭽쥿겁ﲃ\ueb85\ue487", num)))
					{
						goto IL_007D;
					}
					goto IL_00B5;
				case 5:
					this.ᜄ.CustomXMLContainer = sprᭇ;
					num2 = 2;
					continue;
				}
				break;
				IL_007D:
				if (true)
				{
				}
				num2 = 3;
				continue;
				IL_00B5:
				sprᭇ = A_1.ᜁ(ClipboardData.b("ᅱųյ౷ᕹᅻ♽\ued7f\uee81ꮃ", num));
				num2 = 0;
				continue;
				IL_0116:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007D;
				default:
					goto IL_012C;
				}
			}
		}
		IL_012C:
		if (false)
		{
		}
		this.ᜂ.ᜁ();
	}

	// Token: 0x06001E73 RID: 7795 RVA: 0x001E3AD8 File Offset: 0x001E2AD8
	private void ᜁ(spr᪆ A_0)
	{
		int num = 18;
		switch (0)
		{
		default:
			for (;;)
			{
				sprᭇ sprᭇ = A_0.ᜁ(ClipboardData.b("\u0f77ᕹ\u0e7b\u1a7d꽿\uf681\uec83\ue385\ue587\uef89ꎋ", num));
				int num2 = 4;
				for (;;)
				{
					spr\u22A5 spr_u22A;
					Dictionary<string, spr\u22A5>.KeyCollection.Enumerator enumerator;
					switch (num2)
					{
					case 0:
						goto IL_027C;
					case 1:
						num2 = 21;
						continue;
					case 2:
						if (sprᭇ.ᜁ().ContainsKey(ClipboardData.b("୷όࡻ\u0a7d\ue97f\uec81\ue383\uf585ꚇ\uf289\ue18b\ue28d", num)))
						{
							num2 = 11;
							continue;
						}
						goto IL_02EE;
					case 3:
						num2 = 29;
						continue;
					case 4:
						if (sprᭇ.ᜁ().ContainsKey(ClipboardData.b("౷ቹ\u197b\u137d\ue57f뎁ꪃﺅ\ue587\ue689", num)))
						{
							num2 = 26;
							continue;
						}
						goto IL_060B;
					case 5:
						this.ᜉ(sprᭇ.ᜁ()[ClipboardData.b("ṷᕹቻ\u0a7d푿\ue381\ue683\uea85\ued87ꒉ\uf48b\ue38dﲏ", num)].ᜁ());
						num2 = 0;
						continue;
					case 6:
						if (sprᭇ.ᜁ().ContainsKey(ClipboardData.b("୷\u0e79ջች\ue57f\uf181ꪃﺅ\ue587\ue689", num)))
						{
							num2 = 18;
							continue;
						}
						goto IL_036E;
					case 7:
						if (sprᭇ.ᜁ().ContainsKey(ClipboardData.b("ṷᕹቻ\u0a7d푿\ue381\ue683\uea85\ued87ꒉ\uf48b\ue38dﲏ", num)))
						{
							num2 = 5;
							continue;
						}
						goto IL_027C;
					case 8:
						this.ᜃ = spr\u23D7.ᜀ(spr_u22A.ᜁ());
						this.\u1712(this.ᜃ);
						this.ᜃ.Close();
						num2 = 30;
						continue;
					case 9:
						goto IL_02EE;
					case 10:
						if (sprᭇ.ᜁ().ContainsKey(ClipboardData.b("\u0e77\u1879ᵻ\u2e7d\uf27f\ued81\uee83\ue385\ueb87ﺉꊋ\uec8d憐ﲑ", num)))
						{
							num2 = 16;
							continue;
						}
						goto IL_0329;
					case 11:
						this.ᜀ(sprᭇ.ᜁ()[ClipboardData.b("୷όࡻ\u0a7d\ue97f\uec81\ue383\uf585ꚇ\uf289\ue18b\ue28d", num)].ᜁ());
						num2 = 9;
						continue;
					case 12:
						goto IL_023F;
					case 13:
					{
						sprℏ sprℏ = sprᭇ.ᜂ()[ClipboardData.b("\u0f77ᕹ\u0e7b\u1a7d꽿\udd81\uf683\ue385\ue487黎ꎋ\uea8dﾏ\uf191\ue193ﮕﶗ\uf499\ue89b낝\ud89f쾡좣袥\udaa7쾩삫\uddad", num)];
						this.ᜁ(sprℏ.ᜁ());
						num2 = 14;
						continue;
					}
					case 14:
						goto IL_0491;
					case 15:
						if (sprᭇ.ᜂ().ContainsKey(ClipboardData.b("\u0f77ᕹ\u0e7b\u1a7d꽿\udd81\uf683\ue385\ue487黎ꎋ\uea8dﾏ\uf191\ue193ﮕﶗ\uf499\ue89b낝\ud89f쾡좣袥\udaa7쾩삫\uddad", num)))
						{
							num2 = 13;
							continue;
						}
						goto IL_0491;
					case 16:
						this.ᜋ(sprᭇ.ᜁ()[ClipboardData.b("\u0e77\u1879ᵻ\u2e7d\uf27f\ued81\uee83\ue385\ueb87ﺉꊋ\uec8d憐ﲑ", num)].ᜁ());
						num2 = 23;
						continue;
					case 17:
						goto IL_036E;
					case 18:
						this.ᜃ = spr\u23D7.ᜀ(sprᭇ.ᜁ()[ClipboardData.b("୷\u0e79ջች\ue57f\uf181ꪃﺅ\ue587\ue689", num)].ᜁ());
						this.ᜋ(this.ᜃ);
						this.ᜃ.Close();
						num2 = 17;
						continue;
					case 19:
						goto IL_060B;
					case 20:
						this.ᜊ(sprᭇ.ᜁ()[ClipboardData.b("\u0e77\u1879ᵻ㩽\ue17f\uf681\ue583ꢅ\uf087\ue789\ue08b", num)].ᜁ());
						num2 = 27;
						continue;
					case 21:
						if (spr_u22A.ᜁ() != null)
						{
							num2 = 3;
							continue;
						}
						goto IL_0512;
					case 22:
						try
						{
							num2 = 6;
							for (;;)
							{
								IL_012F:
								switch (num2)
								{
								case 0:
									num2 = 7;
									continue;
								case 1:
									num2 = 3;
									continue;
								case 2:
									while (enumerator.MoveNext())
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
											string text = enumerator.Current;
											num2 = 4;
											goto IL_012F;
										}
										}
									}
									num2 = 1;
									continue;
								case 3:
									goto IL_022C;
								case 4:
								{
									string text;
									string text2;
									if ((text2 = text) != null)
									{
										num2 = 0;
										continue;
									}
									break;
								}
								case 7:
								{
									string text2;
									if (text2 == ClipboardData.b("ᱷᕹύ\u0b7d\ued7f\ue781\uea83\uf285ꚇ\uf289\ue18b\ue28d", num))
									{
										num2 = 8;
										continue;
									}
									break;
								}
								case 8:
									this.ᜈ(sprᭇ.ᜁ()[ClipboardData.b("ᱷᕹύ\u0b7d\ued7f\ue781\uea83\uf285ꚇ\uf289\ue18b\ue28d", num)].ᜁ());
									num2 = 5;
									continue;
								}
								IL_01CB:
								num2 = 2;
								continue;
								goto IL_01CB;
							}
							IL_022C:
							goto IL_057F;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						goto IL_023F;
						IL_057F:
						num2 = 2;
						continue;
					case 23:
						goto IL_0329;
					case 24:
						if (sprᭇ.ᜁ().ContainsKey(ClipboardData.b("\u0e77\u1879ᵻ㩽\ue17f\uf681\ue583ꢅ\uf087\ue789\ue08b", num)))
						{
							num2 = 20;
							continue;
						}
						return;
					case 25:
						if (spr_u22A != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_0512;
					case 26:
						this.ᜍ(sprᭇ.ᜁ()[ClipboardData.b("౷ቹ\u197b\u137d\ue57f뎁ꪃﺅ\ue587\ue689", num)].ᜁ());
						num2 = 19;
						continue;
					case 27:
						return;
					case 28:
						if (sprᭇ.ᜁ().ContainsKey(ClipboardData.b("ᙷ\u0f79ᅻᱽ\ue57f\uf081\ued83\ue885\uef87ꒉ\uf48b\ue38dﲏ", num)))
						{
							num2 = 12;
							continue;
						}
						goto IL_0512;
					case 29:
						if (spr_u22A.ᜁ().Length > 0L)
						{
							if (true)
							{
							}
							num2 = 8;
							continue;
						}
						goto IL_0512;
					case 30:
						goto IL_0512;
					}
					break;
					IL_023F:
					spr_u22A = sprᭇ.ᜁ()[ClipboardData.b("ᙷ\u0f79ᅻᱽ\ue57f\uf081\ued83\ue885\uef87ꒉ\uf48b\ue38dﲏ", num)];
					num2 = 25;
					continue;
					IL_027C:
					num2 = 10;
					continue;
					IL_02EE:
					num2 = 7;
					continue;
					IL_0329:
					num2 = 24;
					continue;
					IL_036E:
					enumerator = sprᭇ.ᜁ().Keys.GetEnumerator();
					num2 = 22;
					continue;
					IL_0491:
					sprᭇ = A_0.ᜁ(ClipboardData.b("\u0f77ᕹ\u0e7b\u1a7d꽿", num));
					num2 = 28;
					continue;
					IL_0512:
					num2 = 6;
					continue;
					IL_060B:
					sprᭇ = A_0.ᜁ(ClipboardData.b("\u0f77ᕹ\u0e7b\u1a7d꽿", num));
					num2 = 15;
				}
			}
			return;
		}
	}

	// Token: 0x06001E74 RID: 7796 RVA: 0x001E415C File Offset: 0x001E315C
	private void ᜁ(string A_0, string A_1)
	{
		for (;;)
		{
			IL_0030:
			sprᭇ sprᭇ = this.ᜄ.DocxPackage.ᜁ(A_1);
			int num = 0;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					switch (num)
					{
					case 0:
						if (sprᭇ.ᜁ().ContainsKey(A_0))
						{
							num = 2;
							continue;
						}
						return;
					case 1:
						return;
					case 2:
					{
						spr\u22A5 spr_u22A = sprᭇ.ᜁ()[A_0];
						sprᭇ.ᜁ().Remove(A_0);
						spr_u22A.ᜁ().Close();
						if (true)
						{
						}
						num = 1;
						continue;
					}
					}
					goto IL_0030;
				}
			}
		}
	}

	// Token: 0x06001E75 RID: 7797 RVA: 0x001E4214 File Offset: 0x001E3214
	private void ᜍ(Stream A_0)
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
		this.ᜅ = this.ᜀ(A_0, true);
		this.ᜆ = this.ᜀ(A_0, false);
		this.ᜌ(A_0);
	}

	// Token: 0x06001E76 RID: 7798 RVA: 0x001E4274 File Offset: 0x001E3274
	private string ᜀ(Stream A_0, bool A_1)
	{
		int num = 5;
		int num2 = 8;
		string attribute;
		for (;;)
		{
			XmlReader xmlReader;
			string text;
			switch (num2)
			{
			case 0:
				if (xmlReader.EOF)
				{
					num2 = 4;
					continue;
				}
				goto IL_00FF;
			case 1:
				if (!xmlReader.Read())
				{
					num2 = 2;
					continue;
				}
				num2 = 10;
				continue;
			case 2:
				goto IL_011D;
			case 3:
				goto IL_00E2;
			case 4:
				goto IL_018A;
			case 5:
				num2 = 9;
				continue;
			case 6:
				text = ClipboardData.b("٪౬ծṰŲ㍴ᡶ\u1778\u0f7a", num);
				goto IL_0146;
			case 7:
				goto IL_00A5;
			case 8:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E2;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 9:
				text = ClipboardData.b("٪ѬŮṰŲ㍴ᡶ\u1778\u0f7a", num);
				goto IL_0146;
			case 10:
				if (xmlReader.LocalName == ClipboardData.b("ݪ౬\u1b6eᡰᵲ", num))
				{
					num2 = 3;
					continue;
				}
				goto IL_00FF;
			case 11:
				if (attribute != null)
				{
					num2 = 7;
					continue;
				}
				goto IL_00FF;
			}
			if (!A_1)
			{
				num2 = 5;
				continue;
			}
			num2 = 6;
			continue;
			IL_00E2:
			attribute = xmlReader.GetAttribute(ClipboardData.b("ὪᑬὮᑰᕲᑴᑶᱸ", num));
			num2 = 11;
			continue;
			IL_00FF:
			num2 = 1;
			continue;
			IL_0146:
			string text2 = text;
			A_0.Position = 0L;
			xmlReader = XmlReader.Create(A_0);
			xmlReader.ReadToFollowing(text2, ClipboardData.b("\u036aᥬ\u1b6eŰ䥲婴塶\u0a78\u187aᕼ\u1a7e\uec80\ue282\uf684ꦆ\ue688ﮊ\ue88c\ue18e\ue990ﺒ璉\uf196\uf698\ue99a\uf09cﺞ햠킢认좦\udba8첪芬쮮쎰튲슴\udeb6ힸ\udcba킼펾\ueec0\uf1c2\uf5c4\uf7c6\uffc8\ue4caꃌ껎룐뷒", num));
			num2 = 0;
		}
		IL_00A5:
		A_0.Position = 0L;
		return attribute;
		IL_011D:
		return null;
		IL_018A:
		return null;
	}

	// Token: 0x06001E77 RID: 7799 RVA: 0x001E4410 File Offset: 0x001E3410
	private void ᜌ(Stream A_0)
	{
		int num = 2;
		switch (0)
		{
		default:
			for (;;)
			{
				string text = ClipboardData.b("୧٩ṫ㵭፯\u1a71ᅳ᭵ᵷ", num);
				A_0.Position = 0L;
				XmlReader xmlReader = XmlReader.Create(A_0);
				xmlReader.ReadToFollowing(text, ClipboardData.b("gṩᡫṭ䩯嵱孳յ᭷ቹ\u197b\u137d\ue17f\uf181ꪃ\ue985\uf887\uef89\ue28b\uf68dﶏﺑ\uf293秊\uea97\uf799ﶛ\uea9d펟財쮣풥쾧薩좫\udcad톯얱\uddb3\ud8b5\udfb7ힹ킻醽\uf2bf\uf2c1\uf4c3\uf0c5\ue7c7Ꟊ귋ꟍ뻏", num));
				int num2 = 22;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00E4;
					case 1:
					{
						string localName;
						if (!(localName == ClipboardData.b("᭧፩Ὣ\u2d6dᱯq", num)))
						{
							num2 = 21;
							continue;
						}
						string attribute = xmlReader.GetAttribute(ClipboardData.b("ѧ୩Ὣ\u1a6d㍯ṱٳ", num));
						string attribute2 = xmlReader.GetAttribute(ClipboardData.b("ṧ୩k", num));
						num2 = 18;
						continue;
					}
					case 2:
						num2 = 8;
						continue;
					case 3:
						goto IL_0171;
					case 4:
						num2 = 1;
						continue;
					case 5:
						goto IL_0171;
					case 6:
						return;
					case 7:
						if (xmlReader.NodeType == XmlNodeType.Element)
						{
							num2 = 2;
							continue;
						}
						return;
					case 8:
					{
						if (!(xmlReader.LocalName != ClipboardData.b("୧٩ṫ㵭፯\u1a71ᅳ᭵ᵷ", num)))
						{
							num2 = 6;
							continue;
						}
						string localName2 = xmlReader.LocalName;
						xmlReader.Read();
						num2 = 5;
						continue;
					}
					case 9:
						return;
					case 10:
						if (xmlReader.NodeType == XmlNodeType.Element)
						{
							num2 = 12;
							continue;
						}
						goto IL_0144;
					case 11:
					{
						string attribute;
						string attribute2;
						this.ᜄ.ColorScheme.Add(attribute2, attribute);
						num2 = 0;
						continue;
					}
					case 12:
						num2 = 25;
						continue;
					case 13:
					{
						string localName;
						if (!(localName == ClipboardData.b("᭧ᡩ୫౭㍯ṱٳ", num)))
						{
							num2 = 24;
							continue;
						}
						string attribute3 = xmlReader.GetAttribute(ClipboardData.b("ṧ୩k", num));
						string localName2;
						this.ᜄ.ColorScheme.Add(localName2, attribute3);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0171;
						default:
							if (false)
							{
							}
							num2 = 16;
							continue;
						}
						break;
					}
					case 14:
						if (true)
						{
						}
						goto IL_0144;
					case 15:
					{
						string localName;
						if ((localName = xmlReader.LocalName) != null)
						{
							num2 = 4;
							continue;
						}
						goto IL_00E4;
					}
					case 16:
						goto IL_00E4;
					case 17:
						goto IL_0197;
					case 18:
					{
						string attribute2;
						if (attribute2 != null)
						{
							num2 = 11;
							continue;
						}
						string attribute;
						string localName2;
						this.ᜄ.ColorScheme.Add(localName2, attribute);
						num2 = 23;
						continue;
					}
					case 19:
						goto IL_0197;
					case 20:
						goto IL_00E4;
					case 21:
						num2 = 13;
						continue;
					case 22:
						if (xmlReader.EOF)
						{
							num2 = 9;
							continue;
						}
						xmlReader.Read();
						num2 = 19;
						continue;
					case 23:
						goto IL_00E4;
					case 24:
						num2 = 20;
						continue;
					case 25:
					{
						string localName2;
						if (!(xmlReader.LocalName != localName2))
						{
							num2 = 14;
							continue;
						}
						num2 = 15;
						continue;
					}
					}
					break;
					IL_00E4:
					xmlReader.Read();
					num2 = 3;
					continue;
					IL_0144:
					xmlReader.Read();
					num2 = 17;
					continue;
					IL_0171:
					num2 = 10;
					continue;
					IL_0197:
					num2 = 7;
				}
			}
			return;
		}
	}

	// Token: 0x06001E78 RID: 7800 RVA: 0x001E47B4 File Offset: 0x001E37B4
	private void ᜀ(spr᪆ A_0)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			sprᭇ sprᭇ = A_0.ᜁ(ClipboardData.b("ᵸᑺṼ⽾\uf380\uec82\uf584\uf486Ꚉ", num));
			using (Dictionary<string, spr\u22A5>.KeyCollection.Enumerator enumerator = sprᭇ.ᜁ().Keys.GetEnumerator())
			{
				int num2 = 5;
				for (;;)
				{
					string text;
					Stream stream;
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
						case 0:
							num2 = 7;
							continue;
						case 1:
						{
							string text2;
							if ((text = text2) != null)
							{
								num2 = 15;
								continue;
							}
							break;
						}
						case 2:
							goto IL_027C;
						case 3:
						{
							if (!enumerator.MoveNext())
							{
								num2 = 12;
								continue;
							}
							string text2 = enumerator.Current;
							stream = sprᭇ.ᜁ()[text2].ᜁ();
							num2 = 1;
							continue;
						}
						case 4:
							if (!(text == ClipboardData.b("\u1a78\u0e7a\u0e7c\u0b7e\uee80\uee82ꮄﾆ\ue488\ue78a", num)))
							{
								num2 = 0;
								continue;
							}
							this.ᜃ = spr\u23D7.ᜀ(stream);
							this.\u1715(this.ᜃ);
							this.ᜃ.Close();
							num2 = 11;
							continue;
						case 8:
							if (!(text == ClipboardData.b("ᡸ\u0b7aർ兾呂\uee82\ue984", num)))
							{
								num2 = 14;
								continue;
							}
							this.ᜃ = spr\u23D7.ᜀ(stream);
							this.\u1713(this.ᜃ);
							this.ᜃ.Close();
							num2 = 10;
							continue;
						case 9:
							num2 = 4;
							continue;
						case 12:
							num2 = 2;
							continue;
						case 13:
							goto IL_01DD;
						case 14:
							num2 = 13;
							continue;
						case 15:
							num2 = 8;
							continue;
						}
						IL_019A:
						num2 = 3;
						continue;
						goto IL_019A;
					}
					IL_01DD:
					if (!(text == ClipboardData.b("\u1a78ᑺ\u0f7c\u1a7e꾀ﮂ\ue884\ueb86", num)))
					{
						num2 = 9;
					}
					else
					{
						this.ᜃ = spr\u23D7.ᜀ(stream);
						this.\u1714(this.ᜃ);
						this.ᜃ.Close();
						num2 = 6;
					}
				}
				IL_027C:;
			}
			return;
		}
		}
	}

	// Token: 0x06001E79 RID: 7801 RVA: 0x001E4A6C File Offset: 0x001E3A6C
	private void ᜋ(Stream A_0)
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
		this.ᜄ.VbaProject = A_0;
	}

	// Token: 0x06001E7A RID: 7802 RVA: 0x001E4AB4 File Offset: 0x001E3AB4
	private void ᜊ(Stream A_0)
	{
		int num = 15;
		for (;;)
		{
			XmlReader xmlReader = spr\u23D7.ᜀ(A_0);
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01A8;
					default:
						if (false)
						{
						}
						if (xmlReader == null)
						{
							num2 = 12;
							continue;
						}
						goto IL_0267;
					}
					break;
				case 1:
					if (xmlReader.NodeType == XmlNodeType.Element)
					{
						num2 = 15;
						continue;
					}
					goto IL_018D;
				case 2:
				{
					string localName;
					if (!(localName == ClipboardData.b("ᅴᡶ\u1a78㹺\u0b7c\u1a7e\uef80\uf782\uf684", num)))
					{
						num2 = 5;
						continue;
					}
					xmlReader.Read();
					this.ᜠ(xmlReader);
					num2 = 23;
					continue;
				}
				case 3:
					if (!(xmlReader.LocalName != ClipboardData.b("ʹᕶᡸ⡺ࡼ\u0f7e\uf180잂\ue484\uf386\ue888", num)))
					{
						num2 = 16;
						continue;
					}
					num2 = 1;
					continue;
				case 4:
				{
					string localName;
					if ((localName = xmlReader.LocalName) != null)
					{
						num2 = 10;
						continue;
					}
					goto IL_018D;
				}
				case 5:
					num2 = 13;
					continue;
				case 6:
					goto IL_013F;
				case 7:
					goto IL_018D;
				case 8:
					num2 = 2;
					continue;
				case 9:
					if (xmlReader.IsEmptyElement)
					{
						num2 = 19;
						continue;
					}
					goto IL_01A8;
				case 10:
					num2 = 20;
					continue;
				case 11:
					goto IL_01FA;
				case 12:
					goto IL_00AD;
				case 13:
					goto IL_018D;
				case 14:
					num2 = 17;
					continue;
				case 15:
					num2 = 4;
					continue;
				case 16:
					return;
				case 17:
					if (xmlReader.LocalName != ClipboardData.b("ʹᕶᡸ⡺ࡼ\u0f7e\uf180잂\ue484\uf386\ue888", num))
					{
						num2 = 6;
						continue;
					}
					num2 = 9;
					continue;
				case 18:
					goto IL_01FA;
				case 19:
					return;
				case 20:
				{
					string localName;
					if (!(localName == ClipboardData.b("ᡴᑶᵸࡺ", num)))
					{
						num2 = 8;
						continue;
					}
					xmlReader.Read();
					this.ᜡ(xmlReader);
					num2 = 7;
					continue;
				}
				case 21:
					if (xmlReader.NodeType == XmlNodeType.Element)
					{
						num2 = 14;
						continue;
					}
					xmlReader.Read();
					num2 = 22;
					continue;
				case 22:
					goto IL_0267;
				case 23:
					goto IL_018D;
				}
				break;
				IL_018D:
				xmlReader.Read();
				this.ᜀ(xmlReader);
				num2 = 18;
				continue;
				IL_01A8:
				xmlReader.Read();
				this.ᜀ(xmlReader);
				if (true)
				{
				}
				num2 = 11;
				continue;
				IL_01FA:
				num2 = 3;
				continue;
				IL_0267:
				num2 = 21;
			}
		}
		IL_00AD:
		throw new Exception(ClipboardData.b("ݴቶᡸὺ\u187cൾꆀ\uea82\uf684Ꞇ\ue788ﺊ\ue18c\ue38e", num));
		IL_013F:
		throw new XmlException(ClipboardData.b("ぴ\u0f76ॸṺṼ\u0b7e\ue480\ue782ꖄﾆ\ue488\ue78a권ﮎ\uf090\uf492떔떖\uef98連ﲜ첞풠펢햤\ue3a6좨\udfaa첬趮", num));
	}

	// Token: 0x06001E7B RID: 7803 RVA: 0x001E4DAC File Offset: 0x001E3DAC
	private void ᜡ(XmlReader A_0)
	{
		int num = 17;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_02AE;
			case 1:
				goto IL_00F6;
			case 2:
			{
				sprᴚ sprᴚ = new sprᴚ();
				sprᴚ.ᜂ(A_0.GetAttribute(ClipboardData.b("\u1976ᡸᙺ\u187c", num), ClipboardData.b("ὶ൸\u0f7aർ䕾꺀겂\uf684\ue486\ue188\uee8a\ue08c\uee8e\ue290붒\uf894ﺖ滛\ue99a\uf29c\uec9e캠얢톤覦쪨쒪사肮\udeb0햲펴\udeb6\udab8\udeba銼좾껀뇂ꇄ\ue8c6\ufbc8\ufbca\ufdcc硫ﻐꓒ뫔ꗖ뷘뛚뇜", num)));
				sprᴚ.ᜁ(A_0.GetAttribute(ClipboardData.b("ᕶ㱸ᕺṼൾ\uf880\uf382\uf184", num), ClipboardData.b("ὶ൸\u0f7aർ䕾꺀겂\uf684\ue486\ue188\uee8a\ue08c\uee8e\ue290붒\uf894ﺖ滛\ue99a\uf29c\uec9e캠얢톤覦쪨쒪사肮\udeb0햲펴\udeb6\udab8\udeba銼좾껀뇂ꇄ\ue8c6\ufbc8\ufbca\ufdcc硫ﻐꓒ뫔ꗖ뷘뛚뇜", num)));
				sprᴚ.ᜀ(A_0.GetAttribute(ClipboardData.b("ᑶᑸᱺ", num), ClipboardData.b("ὶ൸\u0f7aർ䕾꺀겂\uf684\ue486\ue188\uee8a\ue08c\uee8e\ue290붒\uf894ﺖ滛\ue99a\uf29c\uec9e캠얢톤覦쪨쒪사肮\udeb0햲펴\udeb6\udab8\udeba銼좾껀뇂ꇄ\ue8c6\ufbc8\ufbca\ufdcc硫ﻐꓒ뫔ꗖ뷘뛚뇜", num)));
				this.ᜄ.VbaData.Add(sprᴚ);
				num2 = 1;
				continue;
			}
			case 4:
				goto IL_014A;
			case 5:
				num2 = 8;
				continue;
			case 6:
				return;
			case 7:
				goto IL_0076;
			case 8:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 15;
					continue;
				}
				goto IL_00F6;
			}
			case 9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007B;
				default:
					if (false)
					{
					}
					if (!(A_0.LocalName != ClipboardData.b("\u1a76\u1a78ὺ\u0e7c", num)))
					{
						num2 = 6;
						continue;
					}
					num2 = 13;
					continue;
				}
				break;
			case 10:
				if (A_0.LocalName != ClipboardData.b("\u1a76\u1a78ὺ", num))
				{
					num2 = 0;
					continue;
				}
				this.ᜀ(A_0);
				num2 = 4;
				continue;
			case 11:
				goto IL_00D2;
			case 12:
				goto IL_014A;
			case 13:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 5;
					continue;
				}
				goto IL_00F6;
			case 14:
				num2 = 10;
				continue;
			case 15:
				goto IL_007B;
			case 16:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 14;
					continue;
				}
				A_0.Read();
				num2 = 11;
				continue;
			case 17:
			{
				string localName;
				if (localName == ClipboardData.b("\u1a76\u1a78ὺ", num))
				{
					if (true)
					{
					}
					num2 = 2;
					continue;
				}
				goto IL_00F6;
			}
			}
			if (A_0 == null)
			{
				num2 = 7;
				continue;
			}
			goto IL_00D2;
			IL_007B:
			num2 = 17;
			continue;
			IL_00D2:
			num2 = 16;
			continue;
			IL_00F6:
			A_0.Read();
			this.ᜀ(A_0);
			num2 = 12;
			continue;
			IL_014A:
			num2 = 9;
		}
		IL_0076:
		throw new Exception(ClipboardData.b("նᱸ\u1a7a\u197c\u1a7e\uf380ꎂ\uec84\uf486ꦈ\ue58a\uf88c\ue38e\ufd90", num));
		IL_02AE:
		throw new XmlException(ClipboardData.b("㉶Ÿ\u0b7a\u187c᱾\uf580\ue682\ue184Ꞇ\uf188\ue68a\ue18c꾎\ue590\uf292\uf294랖뮘\uf69aﺜﮞ莠", num));
	}

	// Token: 0x06001E7C RID: 7804 RVA: 0x001E506C File Offset: 0x001E406C
	private void ᜠ(XmlReader A_0)
	{
		int num = 13;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				this.ᜀ(A_0);
				num2 = 1;
				continue;
			case 1:
				goto IL_00DF;
			case 2:
				if (!(A_0.LocalName != ClipboardData.b("\u1772\u1a74ᑶ㱸ൺ\u187cᅾ\uf580\uf082", num)))
				{
					num2 = 6;
					continue;
				}
				num2 = 3;
				continue;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 11;
						continue;
					}
					goto IL_0126;
				}
				break;
			case 4:
				goto IL_0061;
			case 5:
				goto IL_00DF;
			case 6:
				return;
			case 8:
				goto IL_0155;
			case 9:
				goto IL_0126;
			case 10:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 0;
					continue;
				}
				if (true)
				{
				}
				A_0.Read();
				num2 = 8;
				continue;
			case 11:
				this.ᜄ.DocEvents.Add(A_0.LocalName);
				num2 = 9;
				continue;
			}
			IL_0053:
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			goto IL_0155;
			goto IL_0053;
			IL_00DF:
			num2 = 2;
			continue;
			IL_0126:
			A_0.Read();
			this.ᜀ(A_0);
			num2 = 5;
			continue;
			IL_0155:
			num2 = 10;
		}
		IL_0061:
		throw new Exception(ClipboardData.b("Ų\u1074ᙶᵸṺ\u0f7c彾\ue880\uf082ꖄ\ue986ﲈ\ue78a\ue18c", num));
	}

	// Token: 0x06001E7D RID: 7805 RVA: 0x001E51F4 File Offset: 0x001E41F4
	private void ᜉ(Stream A_0)
	{
		int num = 0;
		if (true)
		{
		}
		for (;;)
		{
			XmlReader xmlReader = spr\u23D7.ᜀ(A_0);
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 18;
					continue;
				case 1:
					return;
				case 2:
					return;
				case 3:
					if (xmlReader.NodeType == XmlNodeType.Element)
					{
						num2 = 16;
						continue;
					}
					goto IL_01E9;
				case 4:
					if (xmlReader.NodeType == XmlNodeType.Element)
					{
						num2 = 9;
						continue;
					}
					xmlReader.Read();
					num2 = 14;
					continue;
				case 5:
					goto IL_0083;
				case 6:
					goto IL_01E9;
				case 7:
					if (xmlReader == null)
					{
						goto IL_007B;
					}
					goto IL_00CB;
				case 8:
				{
					string localName;
					if ((localName = xmlReader.LocalName) != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_01E9;
				}
				case 9:
					num2 = 15;
					continue;
				case 10:
					goto IL_017C;
				case 11:
					if (xmlReader.IsEmptyElement)
					{
						num2 = 2;
						continue;
					}
					xmlReader.Read();
					this.ᜀ(xmlReader);
					num2 = 10;
					continue;
				case 12:
					if (!(xmlReader.LocalName != ClipboardData.b("eݧѩᡫᵭ", num)))
					{
						num2 = 1;
						continue;
					}
					num2 = 3;
					continue;
				case 13:
				{
					string attribute = xmlReader.GetAttribute(ClipboardData.b("ࡥ१ݩ५", num), ClipboardData.b("\u0e65ᱧṩᱫ呭彯嵱ݳᕵၷόᅻώ\uf37f겁\ueb83\uf685\ued87\ue489\uf48b\ue38dﲏ\uf491ﮓ\ue495\uf597ﮙ\ue89b\ued9d躟춡횣솥螧\udda9쎫\udcad풯슱욳\ud9b5\udbb7\udfb9쾻춽\ua9bf곁ꏃꯅ\ua4c7\ue5c9ﻋﻍ\ue0cf\ue4d1ﯓ믕맗동닛", num));
					this.ᜅ(xmlReader, attribute);
					num2 = 6;
					continue;
				}
				case 14:
					goto IL_00CB;
				case 15:
					if (xmlReader.LocalName != ClipboardData.b("eݧѩᡫᵭ", num))
					{
						num2 = 19;
						continue;
					}
					num2 = 11;
					continue;
				case 16:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007B;
					default:
						if (false)
						{
						}
						num2 = 8;
						continue;
					}
					break;
				case 17:
					goto IL_017C;
				case 18:
				{
					string localName;
					if (localName == ClipboardData.b("eݧѩᡫ", num))
					{
						num2 = 13;
						continue;
					}
					goto IL_01E9;
				}
				case 19:
					goto IL_01E7;
				}
				break;
				IL_007B:
				num2 = 5;
				continue;
				IL_00CB:
				num2 = 4;
				continue;
				IL_017C:
				num2 = 12;
				continue;
				IL_01E9:
				xmlReader.Read();
				this.ᜀ(xmlReader);
				num2 = 17;
			}
		}
		IL_0083:
		throw new Exception(ClipboardData.b("ᑥ൧୩\u086b୭ɯ剱ᵳյ塷ᑹॻች\uec7f", num));
		IL_01E7:
		throw new XmlException(ClipboardData.b("⍥\u1067\u1a69५൭ѯ\u1771\u1073噵w\u1779ၻ幽\uf47f\ue381\ue383ꚅꪇ\uec89\ue38b\ue08d\ue48f\ue191뚓", num));
	}

	// Token: 0x06001E7E RID: 7806 RVA: 0x001E5498 File Offset: 0x001E4498
	private void ᜅ(XmlReader A_0, string A_1)
	{
		int num = 12;
		int num2 = 10;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00A2;
			case 1:
				num2 = 12;
				continue;
			case 2:
				if (A_0.IsEmptyElement)
				{
					num2 = 4;
					continue;
				}
				A_0.Read();
				this.ᜀ(A_0);
				num2 = 21;
				continue;
			case 3:
				if (!(A_0.LocalName != ClipboardData.b("ᑱ\u1b73ᡵ౷", num)))
				{
					num2 = 20;
					continue;
				}
				num2 = 15;
				continue;
			case 4:
				return;
			case 5:
				if (A_0.LocalName != ClipboardData.b("ᑱ\u1b73ᡵ౷", num))
				{
					if (true)
					{
					}
					num2 = 8;
					continue;
				}
				num2 = 2;
				continue;
			case 6:
			{
				string attribute = A_0.GetAttribute(ClipboardData.b("ѱᕳ\u1a75", num), ClipboardData.b("\u1a71sɵࡷ䁹卻兽\uf37f\ue181\uec83\ue385\ue587\ueb89ﾋꂍﾏ\ue291\uf193\uf895\ue097\uf799\uf09b\uf89d쾟킡즣장\udca7\ud9a9芫솭슯햱鮳솵ힷ좹\ud8bb캽늿귁ꟃꏅ믇막ꗋꃍ럏뿑룓崙\uead7\uead9\uecdb\ue8dd쿟迡藣迥蛧", num));
				num2 = 9;
				continue;
			}
			case 7:
				num2 = 5;
				continue;
			case 8:
				goto IL_015B;
			case 9:
			{
				if (this.ᜄ.FontSubstitutionTable.ContainsKey(A_1))
				{
					num2 = 11;
					continue;
				}
				string attribute;
				this.ᜄ.FontSubstitutionTable.Add(A_1, attribute);
				num2 = 17;
				continue;
			}
			case 11:
			{
				string attribute;
				this.ᜄ.FontSubstitutionTable[A_1] = attribute;
				num2 = 16;
				continue;
			}
			case 12:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 22;
					continue;
				}
				goto IL_0248;
			}
			case 13:
			{
				string localName;
				if (localName == ClipboardData.b("፱ᡳɵ㙷᭹ᅻ᭽", num))
				{
					num2 = 6;
					continue;
				}
				goto IL_0248;
			}
			case 14:
				goto IL_0221;
			case 15:
				goto IL_0103;
			case 16:
				goto IL_0248;
			case 17:
				goto IL_0248;
			case 18:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 7;
					continue;
				}
				A_0.Read();
				num2 = 14;
				continue;
			case 19:
				goto IL_01CD;
			case 20:
				return;
			case 21:
				goto IL_01CD;
			case 22:
				num2 = 13;
				continue;
			}
			if (A_0 != null)
			{
				goto IL_0221;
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
				num2 = 0;
				continue;
			}
			IL_0103:
			if (A_0.NodeType == XmlNodeType.Element)
			{
				num2 = 1;
				continue;
			}
			goto IL_0248;
			IL_01CD:
			num2 = 3;
			continue;
			IL_0221:
			num2 = 18;
			continue;
			IL_0248:
			A_0.Read();
			this.ᜀ(A_0);
			num2 = 19;
		}
		IL_00A2:
		throw new Exception(ClipboardData.b("qᅳ\u1775ᱷό\u0e7b幽\ue97f\uf181ꒃ\ue885ﶇ\ue689\ue08b", num));
		IL_015B:
		throw new XmlException(ClipboardData.b("㝱\u0c73ٵᵷ\u1979ࡻ᭽\ue47fꊁﲃ\ueb85\ue487ꪉ\uf88b\uef8d\uf78f늑뚓\uf095\uf797\uf499\ue89b벝", num));
	}

	// Token: 0x06001E7F RID: 7807 RVA: 0x001E57A8 File Offset: 0x001E47A8
	private void ᜈ(Stream A_0)
	{
		int num = 7;
		XmlReader xmlReader;
		for (;;)
		{
			xmlReader = spr\u23D7.ᜀ(A_0);
			int num2 = 26;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0195;
				case 1:
					goto IL_0158;
				case 2:
					return;
				case 3:
					if (!xmlReader.IsEmptyElement)
					{
						bool flag = false;
						xmlReader.Read();
						this.ᜀ(xmlReader);
						num2 = 10;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01C1;
					default:
						if (false)
						{
						}
						num2 = 24;
						continue;
					}
					break;
				case 4:
					goto IL_00A4;
				case 5:
				{
					string localName;
					if (!(localName == ClipboardData.b("ཬ\u0e6eተᡲቴնᙸ\u0e7a፼᭾", num)))
					{
						num2 = 12;
						continue;
					}
					this.\u1716(xmlReader);
					bool flag = true;
					num2 = 23;
					continue;
				}
				case 6:
					num2 = 5;
					continue;
				case 7:
					goto IL_02EA;
				case 8:
					if (xmlReader.LocalName != ClipboardData.b("६nተٲᡴቶ\u1778\u0f7a", num))
					{
						num2 = 21;
						continue;
					}
					num2 = 3;
					continue;
				case 9:
					if (true)
					{
					}
					num2 = 16;
					continue;
				case 10:
					goto IL_0204;
				case 11:
				{
					string localName;
					if (!(localName == ClipboardData.b("ཬnᕰੲ", num)))
					{
						num2 = 9;
						continue;
					}
					this.ᜄ.AddSection();
					this.ᜏ(xmlReader, null);
					num2 = 7;
					continue;
				}
				case 12:
					num2 = 11;
					continue;
				case 13:
					if (xmlReader.NodeType == XmlNodeType.Element)
					{
						num2 = 22;
						continue;
					}
					xmlReader.Read();
					num2 = 1;
					continue;
				case 14:
				{
					string localName;
					if ((localName = xmlReader.LocalName) != null)
					{
						goto IL_01C1;
					}
					goto IL_02EA;
				}
				case 15:
					goto IL_0195;
				case 16:
					goto IL_02EA;
				case 17:
				{
					bool flag;
					if (!flag)
					{
						num2 = 27;
						continue;
					}
					goto IL_0195;
				}
				case 18:
					goto IL_0204;
				case 19:
				{
					if (!(xmlReader.LocalName != ClipboardData.b("६nተٲᡴቶ\u1778\u0f7a", num)))
					{
						num2 = 2;
						continue;
					}
					bool flag = false;
					num2 = 20;
					continue;
				}
				case 20:
					if (xmlReader.NodeType == XmlNodeType.Element)
					{
						num2 = 25;
						continue;
					}
					xmlReader.Read();
					num2 = 15;
					continue;
				case 21:
					goto IL_0135;
				case 22:
					num2 = 8;
					continue;
				case 23:
					goto IL_02EA;
				case 24:
					return;
				case 25:
					num2 = 14;
					continue;
				case 26:
					if (xmlReader == null)
					{
						num2 = 4;
						continue;
					}
					goto IL_0158;
				case 27:
					xmlReader.Read();
					num2 = 0;
					continue;
				}
				break;
				IL_0158:
				num2 = 13;
				continue;
				IL_0195:
				this.ᜀ(xmlReader);
				num2 = 18;
				continue;
				IL_01C1:
				num2 = 6;
				continue;
				IL_0204:
				num2 = 19;
				continue;
				IL_02EA:
				num2 = 17;
			}
		}
		IL_00A4:
		throw new Exception(ClipboardData.b("Ὤ੮ၰ\u1772\u1074ն", num));
		IL_0135:
		throw new XmlException(ClipboardData.b("㡬Ůᑰ୲մቶ\u1a78\u0f7a\u187c᭾ꆀﮂ\ue884\ueb86ꦈﾊ\uec8c\ue88e놐", num) + xmlReader.LocalName);
	}

	// Token: 0x06001E80 RID: 7808 RVA: 0x001E5B08 File Offset: 0x001E4B08
	private void ᜏ(XmlReader A_0, IDocumentObject A_1)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			int num2 = 58;
			for (;;)
			{
				IParagraph paragraph;
				ITable table;
				switch (num2)
				{
				case 0:
					if (paragraph.Owner is Body)
					{
						num2 = 81;
						continue;
					}
					goto IL_0701;
				case 1:
					goto IL_0701;
				case 2:
					spr᧓.ᝊ = new Dictionary<string, int>(10)
					{
						{
							ClipboardData.b("Ͳ", num),
							0
						},
						{
							ClipboardData.b("ݲ\u1774᭶", num),
							1
						},
						{
							ClipboardData.b("r\u1074ᑶ൸⭺\u0f7c", num),
							2
						},
						{
							ClipboardData.b("ᅲ\u1a74ᡶቸᙺᱼൾ\uea80킂\uf184\ue686ﮈﾊ", num),
							3
						},
						{
							ClipboardData.b("ᅲ\u1a74ᡶቸᙺᱼൾ\uea80욂\ueb84\ue386", num),
							4
						},
						{
							ClipboardData.b("\u1072\u1a74\u1a76ᑸṺ፼\u0b7e", num),
							5
						},
						{
							ClipboardData.b("\u1072\u1a74\u1a76ᑸṺ፼\u0b7e펀\ue282\ueb84\ue086\uec88\ud88a歷\uee8e\ue390\ue792", num),
							6
						},
						{
							ClipboardData.b("\u1072\u1a74\u1a76ᑸṺ፼\u0b7e펀\ue282\ueb84\ue086\uec88캊\ue38c\ueb8e", num),
							7
						},
						{
							ClipboardData.b("rᅴͶ", num),
							8
						},
						{
							ClipboardData.b("ቲᥴͶ㩸፺ࡼᅾ\uea80", num),
							9
						}
					};
					num2 = 17;
					continue;
				case 3:
					if (paragraph.Items.Count > 0)
					{
						num2 = 12;
						continue;
					}
					goto IL_0701;
				case 4:
				{
					bool flag = false;
					num2 = 21;
					continue;
				}
				case 5:
				{
					int num3;
					paragraph.Items.RemoveAt(num3);
					num2 = 7;
					continue;
				}
				case 6:
					return;
				case 7:
					if (paragraph.Items.Count == 0)
					{
						num2 = 48;
						continue;
					}
					goto IL_0701;
				case 8:
					goto IL_0A03;
				case 9:
					goto IL_0701;
				case 10:
					if (paragraph.Owner.Owner is Section)
					{
						num2 = 32;
						continue;
					}
					goto IL_0701;
				case 11:
					if (spr᧓.ᝊ == null)
					{
						num2 = 2;
						continue;
					}
					goto IL_0398;
				case 12:
					num2 = 66;
					continue;
				case 13:
					goto IL_06D8;
				case 14:
					if (!string.IsNullOrEmpty(paragraph.StyleName))
					{
						num2 = 64;
						continue;
					}
					goto IL_0439;
				case 15:
				{
					bool flag;
					if (flag)
					{
						num2 = 84;
						continue;
					}
					goto IL_0786;
				}
				case 16:
				{
					Section section;
					if (section != this.ᜄ.LastSection)
					{
						num2 = 35;
						continue;
					}
					goto IL_0701;
				}
				case 17:
					goto IL_0398;
				case 18:
				{
					Field field;
					if (field.Range.ᜁ().Contains(table))
					{
						num2 = 73;
						continue;
					}
					goto IL_027E;
				}
				case 19:
					goto IL_0701;
				case 20:
				{
					string localName = A_0.LocalName;
					num2 = 80;
					continue;
				}
				case 21:
				{
					string localName2;
					if ((localName2 = A_0.LocalName) != null)
					{
						num2 = 53;
						continue;
					}
					goto IL_0701;
				}
				case 22:
					if (table.Rows.Count <= 0)
					{
						num2 = 38;
						continue;
					}
					goto IL_0701;
				case 23:
					goto IL_0554;
				case 24:
				{
					int num3;
					if (paragraph.Items[num3] is Break)
					{
						num2 = 5;
						continue;
					}
					num3++;
					num2 = 75;
					continue;
				}
				case 25:
					A_0.Read();
					num2 = 8;
					continue;
				case 26:
					goto IL_0439;
				case 27:
					return;
				case 28:
					num2 = 18;
					continue;
				case 29:
					goto IL_0701;
				case 30:
					if (paragraph.Items != null)
					{
						num2 = 78;
						continue;
					}
					goto IL_0701;
				case 31:
					goto IL_0701;
				case 32:
				{
					Section section = paragraph.Owner.Owner as Section;
					num2 = 16;
					continue;
				}
				case 33:
				{
					Field field;
					if (field != null)
					{
						num2 = 55;
						continue;
					}
					goto IL_0554;
				}
				case 34:
					goto IL_09A7;
				case 35:
				{
					int num3 = 0;
					num2 = 34;
					continue;
				}
				case 36:
				{
					string localName2;
					int num4;
					if (spr᧓.ᝊ.TryGetValue(localName2, out num4))
					{
						num2 = 52;
						continue;
					}
					goto IL_0701;
				}
				case 37:
				{
					Field field;
					if (field.IsFieldRange)
					{
						goto IL_04C8;
					}
					goto IL_0786;
				}
				case 38:
					this.ᜀ(A_1, table);
					num2 = 1;
					continue;
				case 39:
					num2 = 82;
					continue;
				case 40:
				{
					Field field;
					if (field != null)
					{
						num2 = 44;
						continue;
					}
					goto IL_0635;
				}
				case 41:
					num2 = 37;
					continue;
				case 42:
					goto IL_027E;
				case 43:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 4;
						continue;
					}
					A_0.Read();
					num2 = 49;
					continue;
				case 44:
					if (true)
					{
					}
					num2 = 85;
					continue;
				case 45:
				{
					bool flag = true;
					num2 = 23;
					continue;
				}
				case 46:
					goto IL_0701;
				case 47:
					goto IL_0701;
				case 48:
					(paragraph.Owner as Body).ChildObjects.Remove(paragraph);
					num2 = 46;
					continue;
				case 49:
					goto IL_0A03;
				case 50:
				{
					bool flag2;
					if (!flag2)
					{
						num2 = 25;
						continue;
					}
					goto IL_0A03;
				}
				case 51:
					goto IL_0701;
				case 52:
					num2 = 62;
					continue;
				case 53:
					num2 = 11;
					continue;
				case 54:
					goto IL_0701;
				case 55:
					num2 = 67;
					continue;
				case 56:
					goto IL_0786;
				case 57:
					goto IL_0701;
				case 59:
				{
					Field field;
					field.IsFieldRange = false;
					num2 = 79;
					continue;
				}
				case 60:
				{
					Field field;
					if (field != null)
					{
						num2 = 41;
						continue;
					}
					goto IL_0786;
				}
				case 61:
					goto IL_0A03;
				case 62:
				{
					int num4;
					switch (num4)
					{
					case 0:
					{
						paragraph = this.ᜄ(A_1);
						Field field = this.\u1712();
						num2 = 33;
						continue;
					}
					case 1:
					{
						table = this.ᜁ(A_1);
						Field field = this.\u1712();
						num2 = 69;
						continue;
					}
					case 2:
						this.ᜁ(A_0, this.ᜄ.LastSection);
						num2 = 57;
						continue;
					case 3:
						this.ᜉ(A_0, null);
						num2 = 31;
						continue;
					case 4:
						this.ᜌ(A_0, A_1);
						num2 = 51;
						continue;
					case 5:
						this.ᜟ(A_0);
						num2 = 19;
						continue;
					case 6:
						this.ᜏ(A_0, null);
						num2 = 77;
						continue;
					case 7:
						this.ᜎ(A_0, null);
						num2 = 9;
						continue;
					case 8:
					{
						spr\u2215 spr_u = this.ᜀ(A_1);
						this.ᜁ(A_0, spr_u as spr\u1AE7);
						num2 = 54;
						continue;
					}
					case 9:
						this.ᜀ(A_0, null);
						num2 = 65;
						continue;
					default:
						num2 = 76;
						continue;
					}
					break;
				}
				case 63:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_04C8;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				case 64:
					paragraph.ApplyStyle(paragraph.StyleName);
					num2 = 26;
					continue;
				case 65:
					goto IL_0701;
				case 66:
					if (!(paragraph.Owner is HeaderFooter))
					{
						num2 = 63;
						continue;
					}
					goto IL_0701;
				case 67:
				{
					Field field;
					if (field.Range.ᜁ().Contains(paragraph))
					{
						num2 = 45;
						continue;
					}
					goto IL_0554;
				}
				case 68:
					num2 = 15;
					continue;
				case 69:
				{
					Field field;
					if (field != null)
					{
						num2 = 28;
						continue;
					}
					goto IL_027E;
				}
				case 70:
				{
					int num3;
					if (num3 >= paragraph.Items.Count)
					{
						num2 = 74;
						continue;
					}
					num2 = 24;
					continue;
				}
				case 71:
				{
					string localName;
					if (!(A_0.LocalName != localName))
					{
						num2 = 6;
						continue;
					}
					num2 = 43;
					continue;
				}
				case 72:
					goto IL_0196;
				case 73:
				{
					bool flag = true;
					num2 = 42;
					continue;
				}
				case 74:
					num2 = 29;
					continue;
				case 75:
					goto IL_09A7;
				case 76:
					num2 = 47;
					continue;
				case 77:
					goto IL_0701;
				case 78:
					num2 = 3;
					continue;
				case 79:
					goto IL_0635;
				case 80:
				{
					if (A_0.IsEmptyElement)
					{
						num2 = 27;
						continue;
					}
					bool flag2 = false;
					A_0.Read();
					this.ᜀ(A_0);
					num2 = 61;
					continue;
				}
				case 81:
					num2 = 10;
					continue;
				case 82:
				{
					bool flag;
					if (flag)
					{
						num2 = 59;
						continue;
					}
					goto IL_0635;
				}
				case 83:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 20;
						continue;
					}
					A_0.Read();
					num2 = 13;
					continue;
				case 84:
				{
					Field field;
					field.IsFieldRange = false;
					num2 = 56;
					continue;
				}
				case 85:
				{
					Field field;
					if (field.IsFieldRange)
					{
						num2 = 39;
						continue;
					}
					goto IL_0635;
				}
				}
				if (A_0 == null)
				{
					num2 = 72;
					continue;
				}
				goto IL_06D8;
				IL_027E:
				this.ᜅ(A_0, table as Table);
				num2 = 40;
				continue;
				IL_0398:
				num2 = 36;
				continue;
				IL_0439:
				num2 = 30;
				continue;
				IL_04C8:
				num2 = 68;
				continue;
				IL_0554:
				this.ᜀ(paragraph);
				this.ᜐ(A_0, paragraph.Items);
				num2 = 60;
				continue;
				IL_0635:
				num2 = 22;
				continue;
				IL_06D8:
				num2 = 83;
				continue;
				IL_0701:
				num2 = 50;
				continue;
				IL_0786:
				num2 = 14;
				continue;
				IL_09A7:
				num2 = 70;
				continue;
				IL_0A03:
				num2 = 71;
			}
			IL_0196:
			throw new ArgumentNullException(ClipboardData.b("Ų\u1074ᙶᵸṺ\u0f7c", num));
		}
		}
	}

	// Token: 0x06001E81 RID: 7809 RVA: 0x001E65B4 File Offset: 0x001E55B4
	private IParagraph ᜄ(IDocumentObject A_0)
	{
		IParagraph paragraph;
		for (;;)
		{
			paragraph = null;
			int num = 14;
			for (;;)
			{
				switch (num)
				{
				case 0:
					paragraph = (A_0 as HeaderFooter).AddParagraph();
					if (true)
					{
					}
					num = 13;
					continue;
				case 1:
					goto IL_0148;
				case 2:
					if (A_0 is Footnote)
					{
						num = 16;
						continue;
					}
					num = 4;
					continue;
				case 3:
					goto IL_0148;
				case 4:
					if (A_0 is Comment)
					{
						num = 12;
						continue;
					}
					num = 15;
					continue;
				case 5:
					goto IL_0148;
				case 6:
					goto IL_0148;
				case 7:
					return paragraph;
				case 8:
					if (this.\u1712() != null)
					{
						num = 11;
						continue;
					}
					return paragraph;
				case 9:
					paragraph = (A_0 as spr\u1AE7).ᜆ().ᜂ().AddParagraph();
					num = 3;
					continue;
				case 10:
					this.\u1712().IsFieldRange = true;
					this.ᜀ(paragraph as Paragraph);
					num = 7;
					continue;
				case 11:
					num = 17;
					continue;
				case 12:
					paragraph = (A_0 as Comment).Body.AddParagraph();
					num = 1;
					continue;
				case 13:
					goto IL_0148;
				case 14:
					if (A_0 is HeaderFooter)
					{
						num = 0;
						continue;
					}
					num = 2;
					continue;
				case 15:
					if (A_0 is spr\u1AE7)
					{
						num = 9;
						continue;
					}
					paragraph = this.ᜄ.LastSection.AddParagraph();
					num = 5;
					continue;
				case 16:
					paragraph = (A_0 as Footnote).TextBody.AddParagraph();
					num = 6;
					continue;
				case 17:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return paragraph;
					default:
						if (false)
						{
						}
						if (!this.\u1712().IsFieldRange)
						{
							num = 10;
							continue;
						}
						return paragraph;
					}
					break;
				}
				break;
				IL_0148:
				num = 8;
			}
		}
		return paragraph;
	}

	// Token: 0x06001E82 RID: 7810 RVA: 0x001E67E4 File Offset: 0x001E57E4
	private void ᜀ(IParagraph A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0067;
			case 1:
				A_0.Items.Add(this.ᜟ);
				this.ᜟ = null;
				num = 0;
				continue;
			case 3:
				return;
			case 4:
				if (this.ᜠ != null)
				{
					if (true)
					{
					}
					num = 5;
					continue;
				}
				return;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					A_0.Items.Add(this.ᜠ);
					this.ᜠ = null;
					num = 3;
					continue;
				}
				break;
			}
			if (this.ᜟ != null)
			{
				num = 1;
				continue;
			}
			IL_0067:
			num = 4;
		}
	}

	// Token: 0x06001E83 RID: 7811 RVA: 0x001E68BC File Offset: 0x001E58BC
	private void ᜐ(XmlReader A_0, ParagraphItemCollection A_1)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 16;
			for (;;)
			{
				sprἤ sprἤ;
				switch (num2)
				{
				case 0:
					goto IL_0574;
				case 1:
				{
					int num3;
					switch (num3)
					{
					case 0:
					{
						Paragraph paragraph = A_1.OwnerBase as Paragraph;
						num2 = 34;
						continue;
					}
					case 1:
						this.ᜈ(A_0, A_1);
						this.\u1716 = null;
						num2 = 43;
						continue;
					case 2:
						this.ᜉ(A_0, A_1);
						num2 = 47;
						continue;
					case 3:
						this.ᜊ(A_0, A_1);
						num2 = 12;
						continue;
					case 4:
						if (true)
						{
						}
						this.ᜏ(A_0, A_1);
						num2 = 39;
						continue;
					case 5:
						this.ᜎ(A_0, A_1);
						num2 = 45;
						continue;
					case 6:
						this.\u171E = TrackChangeType.IsDelete;
						this.ᜐ(A_0, A_1);
						this.\u171E = TrackChangeType.None;
						num2 = 4;
						continue;
					case 7:
						this.\u171E = TrackChangeType.IsInsert;
						this.ᜐ(A_0, A_1);
						this.\u171E = TrackChangeType.None;
						num2 = 3;
						continue;
					case 8:
						this.ᜍ(A_0, A_1);
						num2 = 31;
						continue;
					case 9:
					{
						bool flag = this.ᜋ(A_0, A_1);
						num2 = 5;
						continue;
					}
					case 10:
					{
						MemoryStream memoryStream;
						ParagraphBase paragraphBase = this.ᜀ(A_0, A_1, ref memoryStream);
						A_1.Add(paragraphBase);
						this.\u1716 = null;
						bool flag = true;
						num2 = 18;
						continue;
					}
					case 11:
						sprἤ = new sprờ(this.ᜄ);
						this.ᜁ(sprἤ as ParagraphBase, A_1);
						num2 = 6;
						continue;
					default:
						num2 = 30;
						continue;
					}
					break;
				}
				case 2:
					goto IL_037B;
				case 3:
					goto IL_06D6;
				case 4:
					goto IL_06D6;
				case 5:
					goto IL_06D6;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_055E;
					default:
						if (false)
						{
						}
						if (A_1.OwnerBase is Paragraph)
						{
							num2 = 28;
							continue;
						}
						goto IL_037B;
					}
					break;
				case 7:
					spr᧓.ᝋ = new Dictionary<string, int>(12)
					{
						{
							ClipboardData.b("ٵ⡷ࡹ", num),
							0
						},
						{
							ClipboardData.b("ѵ", num),
							1
						},
						{
							ClipboardData.b("ᑵ\u1777ᕹ\u177b\u137d\ue17f\uf081\uef83햅ﲇ\ueb89ﺋ揄", num),
							2
						},
						{
							ClipboardData.b("ᑵ\u1777ᕹ\u177b\u137d\ue17f\uf081\uef83쎅\ue687\uee89", num),
							3
						},
						{
							ClipboardData.b("ᕵ\u1777\u1779ᅻ᭽\uee7f\uf681횃\ue785\ue687\ued89\ue98b\udd8d\ue48f\uf391\ue693\ue295", num),
							4
						},
						{
							ClipboardData.b("ᕵ\u1777\u1779ᅻ᭽\uee7f\uf681횃\ue785\ue687\ued89\ue98b쮍ﺏ\uf691", num),
							5
						},
						{
							ClipboardData.b("ትᵷᙹ", num),
							6
						},
						{
							ClipboardData.b("ήᙷॹ", num),
							7
						},
						{
							ClipboardData.b("ṵŷ\u0a79\u197b౽\uec7f\ueb81\uea83\ued85", num),
							8
						},
						{
							ClipboardData.b("ၵᑷṹ⽻\u177d\ued7f\uf281\ue883\ue385", num),
							9
						},
						{
							ClipboardData.b("ት\u0a77᭹\u0b7b\u177d\uee7f\ue581", num),
							10
						},
						{
							ClipboardData.b("յᱷ\u0e79", num),
							11
						}
					};
					num2 = 0;
					continue;
				case 8:
					goto IL_0699;
				case 9:
					if (spr᧓.ᝋ == null)
					{
						num2 = 7;
						continue;
					}
					goto IL_0574;
				case 10:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 29;
						continue;
					}
					A_0.Read();
					num2 = 42;
					continue;
				case 11:
					goto IL_039A;
				case 12:
					goto IL_06D6;
				case 13:
				{
					Paragraph paragraph;
					if (paragraph.StyleName == string.Empty)
					{
						num2 = 8;
						continue;
					}
					goto IL_06D6;
				}
				case 14:
					num2 = 37;
					continue;
				case 15:
					goto IL_06D6;
				case 17:
					num2 = 9;
					continue;
				case 18:
					goto IL_06D6;
				case 19:
					if (this.ᜄ.Styles.FindByName(ClipboardData.b("㡵\u1777ࡹᅻώ\uec7f", num)) != null)
					{
						num2 = 36;
						continue;
					}
					goto IL_06D6;
				case 20:
					return;
				case 21:
				{
					Paragraph paragraph;
					if (paragraph != null)
					{
						num2 = 27;
						continue;
					}
					goto IL_06D6;
				}
				case 22:
					goto IL_039A;
				case 23:
					goto IL_039A;
				case 24:
				{
					int num3;
					string localName;
					if (spr᧓.ᝋ.TryGetValue(localName, out num3))
					{
						num2 = 33;
						continue;
					}
					goto IL_06D6;
				}
				case 25:
				{
					Paragraph paragraph;
					if (paragraph.StyleName != null)
					{
						num2 = 26;
						continue;
					}
					goto IL_0699;
				}
				case 26:
					num2 = 13;
					continue;
				case 27:
				{
					Paragraph paragraph;
					this.ᜋ(A_0, paragraph.Format);
					num2 = 25;
					continue;
				}
				case 28:
					(A_1.OwnerBase as Paragraph).ᜋ = true;
					num2 = 2;
					continue;
				case 29:
					num2 = 49;
					continue;
				case 30:
					num2 = 46;
					continue;
				case 31:
					goto IL_06D6;
				case 32:
					A_0.Read();
					num2 = 23;
					continue;
				case 33:
					num2 = 1;
					continue;
				case 34:
					if (A_1.Owner is spr\u1AD2)
					{
						num2 = 40;
						continue;
					}
					goto IL_03C8;
				case 35:
					goto IL_06D6;
				case 36:
				{
					Paragraph paragraph;
					paragraph.ApplyStyle(ClipboardData.b("㡵\u1777ࡹᅻώ\uec7f", num));
					num2 = 35;
					continue;
				}
				case 37:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 17;
						continue;
					}
					goto IL_06D6;
				}
				case 38:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 14;
						continue;
					}
					A_0.Read();
					num2 = 22;
					continue;
				case 39:
					goto IL_055E;
				case 40:
				{
					Paragraph paragraph = A_1.Owner.Owner.Owner as Paragraph;
					num2 = 50;
					continue;
				}
				case 41:
				{
					string localName2;
					if (!(A_0.LocalName != localName2))
					{
						num2 = 44;
						continue;
					}
					bool flag = false;
					num2 = 38;
					continue;
				}
				case 43:
					goto IL_06D6;
				case 44:
					return;
				case 45:
					goto IL_06D6;
				case 46:
					goto IL_06D6;
				case 47:
					goto IL_06D6;
				case 48:
				{
					bool flag;
					if (!flag)
					{
						num2 = 32;
						continue;
					}
					goto IL_039A;
				}
				case 49:
				{
					if (A_0.IsEmptyElement)
					{
						num2 = 20;
						continue;
					}
					bool flag = false;
					string localName2 = A_0.LocalName;
					A_0.Read();
					MemoryStream memoryStream = null;
					this.ᜀ(A_0);
					num2 = 11;
					continue;
				}
				case 50:
					goto IL_03C8;
				}
				goto IL_00F8;
				IL_037B:
				this.ᜀ(A_0, sprἤ as sprờ);
				num2 = 15;
				continue;
				IL_039A:
				num2 = 41;
				continue;
				IL_03C8:
				num2 = 21;
				continue;
				IL_0574:
				num2 = 24;
				continue;
				IL_0657:
				num2 = 10;
				continue;
				IL_00F8:
				goto IL_0657;
				IL_0699:
				num2 = 19;
				continue;
				IL_06D6:
				num2 = 48;
				continue;
				IL_055E:
				goto IL_06D6;
			}
			return;
		}
		}
	}

	// Token: 0x06001E84 RID: 7812 RVA: 0x001E7040 File Offset: 0x001E6040
	private void ᜟ(XmlReader A_0)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			int num2 = 8;
			Comment comment;
			string attribute3;
			for (;;)
			{
				string attribute;
				string attribute2;
				switch (num2)
				{
				case 0:
					goto IL_00E3;
				case 1:
					comment.Format.Initial = attribute;
					num2 = 7;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E3;
					default:
						if (false)
						{
						}
						comment.Format.Author = attribute2;
						num2 = 4;
						continue;
					}
					break;
				case 3:
					if (attribute != null)
					{
						num2 = 1;
						continue;
					}
					goto IL_01C5;
				case 4:
					if (true)
					{
					}
					goto IL_0063;
				case 5:
					this.ᜡ = new Dictionary<string, Comment>();
					num2 = 0;
					continue;
				case 6:
					if (attribute2 != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_0063;
				case 7:
					goto IL_00FD;
				}
				if (this.ᜡ == null)
				{
					num2 = 5;
					continue;
				}
				goto IL_0102;
				IL_0063:
				attribute = A_0.GetAttribute(ClipboardData.b("ၸᕺᑼ\u0b7e\ue880\ue282\ue984\uf486", num), ClipboardData.b("ᅸ\u0f7aॼ\u0f7e뮀겂ꪄ\uf486\uea88\ue38a\ue88c\ue28e\uf090\ue092뮔\uf896\ue998ﺚ\uf39c\ue79e철쾢쎤좦\udba8욪첬\udbae슰鶲\udab4얶\udeb8钺쪼킾돀Ꟃ뗄뗆ꛈ\ua8ca\ua8cc볎ꋐ뫒믔냖듘럚\uf2dc\uedde퇠폢폤죦蓨諪蓬臮", num));
				num2 = 3;
				continue;
				IL_0102:
				comment = new Comment(this.ᜄ);
				attribute3 = A_0.GetAttribute(ClipboardData.b("ၸὺ", num), ClipboardData.b("ᅸ\u0f7aॼ\u0f7e뮀겂ꪄ\uf486\uea88\ue38a\ue88c\ue28e\uf090\ue092뮔\uf896\ue998ﺚ\uf39c\ue79e철쾢쎤좦\udba8욪첬\udbae슰鶲\udab4얶\udeb8钺쪼킾돀Ꟃ뗄뗆ꛈ\ua8ca\ua8cc볎ꋐ뫒믔냖듘럚\uf2dc\uedde퇠폢폤죦蓨諪蓬臮", num));
				comment.Format.TagBkmk = int.Parse(A_0.GetAttribute(ClipboardData.b("ၸὺ", num), ClipboardData.b("ᅸ\u0f7aॼ\u0f7e뮀겂ꪄ\uf486\uea88\ue38a\ue88c\ue28e\uf090\ue092뮔\uf896\ue998ﺚ\uf39c\ue79e철쾢쎤좦\udba8욪첬\udbae슰鶲\udab4얶\udeb8钺쪼킾돀Ꟃ뗄뗆ꛈ\ua8ca\ua8cc볎ꋐ뫒믔냖듘럚\uf2dc\uedde퇠폢폤죦蓨諪蓬臮", num)));
				attribute2 = A_0.GetAttribute(ClipboardData.b("ᡸ\u0e7aॼ\u177e\uee80\uf182", num), ClipboardData.b("ᅸ\u0f7aॼ\u0f7e뮀겂ꪄ\uf486\uea88\ue38a\ue88c\ue28e\uf090\ue092뮔\uf896\ue998ﺚ\uf39c\ue79e철쾢쎤좦\udba8욪첬\udbae슰鶲\udab4얶\udeb8钺쪼킾돀Ꟃ뗄뗆ꛈ\ua8ca\ua8cc볎ꋐ뫒믔냖듘럚\uf2dc\uedde퇠폢폤죦蓨諪蓬臮", num));
				num2 = 6;
				continue;
				IL_00E3:
				goto IL_0102;
			}
			IL_00FD:
			IL_01C5:
			this.ᜡ.Add(attribute3, comment);
			this.ᜏ(A_0, comment);
			return;
		}
		}
	}

	// Token: 0x06001E85 RID: 7813 RVA: 0x001E7228 File Offset: 0x001E6228
	private void ᜆ()
	{
		int num = 11;
		spr\u22A5 spr_u22A;
		for (;;)
		{
			spr_u22A = this.ᜀ(ClipboardData.b("\u0670ᱲݴ፶噸", num), ClipboardData.b("ተᱲᡴ\u1a76ᱸᕺॼ౾꾀ﮂ\ue884\ueb86", num));
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (spr_u22A == null)
					{
						return;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D7;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 1:
					if (spr_u22A.ᜁ() != null)
					{
						num2 = 3;
						continue;
					}
					return;
				case 2:
					num2 = 1;
					continue;
				case 3:
					num2 = 4;
					continue;
				case 4:
					if (spr_u22A.ᜁ().Length == 0L)
					{
						num2 = 5;
						continue;
					}
					goto IL_00D7;
				case 5:
					goto IL_00AB;
				}
				break;
			}
		}
		return;
		IL_00AB:
		return;
		IL_00D7:
		spr_u22A.ᜁ().Position = 0L;
		XmlReader xmlReader = spr\u23D7.ᜀ(spr_u22A.ᜁ());
		this.ᜋ = ClipboardData.b("ተᱲᡴ\u1a76ᱸᕺॼ౾꾀ﮂ\ue884\ueb86", num);
		this.ᜏ(xmlReader, null);
		this.ᜋ = string.Empty;
	}

	// Token: 0x06001E86 RID: 7814 RVA: 0x001E734C File Offset: 0x001E634C
	private void ᜏ(XmlReader A_0, ParagraphItemCollection A_1)
	{
		int num = 2;
		for (;;)
		{
			string attribute = A_0.GetAttribute(ClipboardData.b("ŧ\u0e69", num), ClipboardData.b("gṩᡫṭ䩯嵱孳յ᭷ቹ\u197b\u137d\ue17f\uf181ꪃ\ue985\uf887\uef89\ue28b\uf68dﶏﺑ\uf293秊\uea97\uf799ﶛ\uea9d펟財쮣풥쾧薩\udbab솭슯횱쒳쒵ힷ\ud9b9\ud9bb춽뎿ꯁ\uaac3ꇅꗇꛉ\ue3cbﳍ\ue0cf\ue2d1\ue2d3崙뗗믙뗛냝", num));
			CommentMark commentMark = new CommentMark(this.ᜄ, int.Parse(attribute));
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					A_1.Add(commentMark);
					num2 = 3;
					continue;
				case 1:
					this.\u171A().Push(this.\u1716()[attribute]);
					num2 = 6;
					continue;
				case 2:
					goto IL_007C;
				case 3:
					goto IL_007C;
				case 4:
					if (true)
					{
					}
					if (this.\u1716().ContainsKey(attribute))
					{
						goto IL_009D;
					}
					return;
				case 5:
					if (A_1.OwnerBase != null)
					{
						num2 = 0;
						continue;
					}
					this.ᜠ = commentMark;
					num2 = 2;
					continue;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009D;
					default:
						goto IL_0115;
					}
					break;
				}
				break;
				IL_007C:
				num2 = 4;
				continue;
				IL_009D:
				num2 = 1;
			}
		}
		IL_0115:
		if (false)
		{
		}
	}

	// Token: 0x06001E87 RID: 7815 RVA: 0x001E7478 File Offset: 0x001E6478
	private void ᜎ(XmlReader A_0, ParagraphItemCollection A_1)
	{
		int num = 0;
		for (;;)
		{
			int num2 = int.Parse(A_0.GetAttribute(ClipboardData.b("ཥ౧", num), ClipboardData.b("\u0e65ᱧṩᱫ呭彯嵱ݳᕵၷόᅻώ\uf37f겁\ueb83\uf685\ued87\ue489\uf48b\ue38dﲏ\uf491ﮓ\ue495\uf597ﮙ\ue89b\ued9d躟춡횣솥螧\udda9쎫\udcad풯슱욳\ud9b5\udbb7\udfb9쾻춽\ua9bf곁ꏃꯅ\ua4c7\ue5c9ﻋﻍ\ue0cf\ue4d1ﯓ믕맗동닛", num)));
			CommentMark commentMark = new CommentMark(this.ᜄ, num2, CommentMarkType.CommentEnd);
			int num3 = 3;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_00BC;
				case 1:
					A_1.Add(commentMark);
					num3 = 0;
					continue;
				case 2:
					return;
				case 3:
					if (true)
					{
					}
					if (A_1.OwnerBase != null)
					{
						num3 = 1;
						continue;
					}
					this.ᜠ = commentMark;
					num3 = 7;
					continue;
				case 4:
					if (this.ᜢ.Count > 0)
					{
						num3 = 6;
						continue;
					}
					return;
				case 5:
					if (this.ᜢ != null)
					{
						num3 = 8;
						continue;
					}
					return;
				case 6:
					this.ᜢ.Pop();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00BC;
					default:
						if (false)
						{
						}
						num3 = 2;
						continue;
					}
					break;
				case 7:
					goto IL_00BC;
				case 8:
					num3 = 4;
					continue;
				}
				break;
				IL_00BC:
				num3 = 5;
			}
		}
	}

	// Token: 0x06001E88 RID: 7816 RVA: 0x001E75CC File Offset: 0x001E65CC
	private void ᜁ(ParagraphBase A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				}
				if (false)
				{
				}
				this.\u1714().Items.Add(A_0);
				num = 2;
				continue;
			case 2:
				return;
			}
			if (this.\u1714() == null)
			{
				break;
			}
			if (true)
			{
			}
			num = 0;
		}
	}

	// Token: 0x06001E89 RID: 7817 RVA: 0x001E7654 File Offset: 0x001E6654
	private void ᜅ(XmlReader A_0, Table A_1)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 21;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0210;
				case 1:
					num2 = 22;
					continue;
				case 2:
				{
					string localName;
					if (!(localName == ClipboardData.b("౭Ὧᵱέ᭵\u1977ࡹ\u177b\u2d7d\uf47f\ue381\uf683\uf285", num)))
					{
						num2 = 5;
						continue;
					}
					this.ᜉ(A_0, null);
					num2 = 25;
					continue;
				}
				case 3:
					goto IL_00EE;
				case 4:
					goto IL_0230;
				case 5:
					num2 = 34;
					continue;
				case 6:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 1;
						continue;
					}
					goto IL_0210;
				}
				case 7:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 16;
						continue;
					}
					A_0.Read();
					num2 = 37;
					continue;
				case 8:
					goto IL_0303;
				case 9:
					num2 = 2;
					continue;
				case 10:
				{
					string localName;
					if (!(localName == ClipboardData.b("ᵭᑯٱ", num)))
					{
						num2 = 9;
						continue;
					}
					spr\u204E spr_u204E = new spr\u204E(A_1.Document);
					this.ᜀ(A_0, spr_u204E, A_1);
					num2 = 26;
					continue;
				}
				case 11:
				{
					string localName;
					if (!(localName == ClipboardData.b("\u1a6dɯ", num)))
					{
						num2 = 12;
						continue;
					}
					TableRow tableRow = A_1.AddRow(false, false);
					this.ᜀ(tableRow, A_1);
					this.ᜣ = -1;
					this.ᜂ(A_0, tableRow);
					num2 = 19;
					continue;
				}
				case 12:
					num2 = 10;
					continue;
				case 13:
					num2 = 0;
					continue;
				case 14:
					if (!A_0.IsEmptyElement)
					{
						num2 = 31;
						continue;
					}
					goto IL_0210;
				case 15:
					if (A_1 != null)
					{
						bool flag = false;
						A_0.Read();
						this.ᜀ(A_0);
						num2 = 18;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0408;
					default:
						if (false)
						{
						}
						num2 = 8;
						continue;
					}
					break;
				case 16:
					num2 = 6;
					continue;
				case 17:
					goto IL_0210;
				case 18:
					goto IL_0230;
				case 19:
					goto IL_0210;
				case 20:
					return;
				case 22:
				{
					string localName;
					if (!(localName == ClipboardData.b("\u1a6dቯṱ⑳ѵ", num)))
					{
						num2 = 24;
						continue;
					}
					A_1.DocxTableFormat.Format.LayoutType = LayoutType.None;
					this.ᜎ(A_0, A_1);
					this.ᜀ(A_1.DocxTableFormat);
					goto IL_0408;
				}
				case 23:
				{
					if (!(A_0.LocalName != ClipboardData.b("\u1a6dቯṱ", num)))
					{
						num2 = 33;
						continue;
					}
					bool flag = false;
					num2 = 7;
					continue;
				}
				case 24:
					num2 = 35;
					continue;
				case 25:
					goto IL_0210;
				case 26:
					goto IL_0210;
				case 27:
					A_0.Read();
					num2 = 4;
					continue;
				case 28:
					if (A_0.IsEmptyElement)
					{
						num2 = 20;
						continue;
					}
					num2 = 15;
					continue;
				case 29:
				{
					bool flag;
					if (!flag)
					{
						num2 = 27;
						continue;
					}
					goto IL_0230;
				}
				case 30:
					goto IL_0210;
				case 31:
					A_1.TableGrid.Add(0f);
					this.ᜀ(A_0, A_1, false);
					num2 = 17;
					continue;
				case 32:
					if (true)
					{
					}
					goto IL_0210;
				case 33:
					return;
				case 34:
				{
					string localName;
					if (!(localName == ClipboardData.b("౭Ὧᵱέ᭵\u1977ࡹ\u177b㭽\uee7f\ue681", num)))
					{
						num2 = 13;
						continue;
					}
					this.ᜌ(A_0, A_1);
					num2 = 30;
					continue;
				}
				case 35:
				{
					string localName;
					if (!(localName == ClipboardData.b("\u1a6dቯṱ㍳ѵᅷṹ", num)))
					{
						num2 = 36;
						continue;
					}
					num2 = 14;
					continue;
				}
				case 36:
					num2 = 11;
					continue;
				case 37:
					goto IL_0230;
				}
				if (A_0.LocalName != ClipboardData.b("\u1a6dቯṱ", num))
				{
					num2 = 3;
					continue;
				}
				num2 = 28;
				continue;
				IL_0210:
				num2 = 29;
				continue;
				IL_0230:
				num2 = 23;
				continue;
				IL_0408:
				num2 = 32;
			}
			IL_00EE:
			throw new XmlException(ClipboardData.b("\u1a6dᅯ\u1071ᡳ፵塷όၻ᭽\ued7f\ue781\uea83\uf285", num));
			IL_0303:
			throw new ArgumentException(ClipboardData.b("\u1a6dᅯ\u1071ᡳ፵", num));
		}
		}
	}

	// Token: 0x06001E8A RID: 7818 RVA: 0x001E7B54 File Offset: 0x001E6B54
	private void ᜂ(XmlReader A_0, TableRow A_1)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2 = 21;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00D6;
				case 1:
					if (true)
					{
					}
					if (A_0.IsEmptyElement)
					{
						num2 = 8;
						continue;
					}
					num2 = 14;
					continue;
				case 2:
					goto IL_0166;
				case 3:
					goto IL_01C2;
				case 4:
					num2 = 16;
					continue;
				case 5:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 4;
						continue;
					}
					A_0.Read();
					num2 = 31;
					continue;
				case 6:
				{
					int num3;
					switch (num3)
					{
					case 0:
						this.ᜁ(A_0, A_1);
						num2 = 25;
						continue;
					case 1:
						A_1.HasTblPrEx = true;
						this.ᜎ(A_0, A_1);
						num2 = 30;
						continue;
					case 2:
					{
						spr\u1AA4 spr_u1AA = new spr\u1AA4(A_1.Document);
						this.ᜁ(A_0, spr_u1AA, A_1);
						num2 = 13;
						continue;
					}
					case 3:
					{
						TableCell tableCell = A_1.AddCell(false);
						this.ᜣ++;
						this.ᜃ(A_0, tableCell);
						num2 = 23;
						continue;
					}
					case 4:
						this.ᜉ(A_0, null);
						num2 = 11;
						continue;
					case 5:
						this.ᜌ(A_0, A_1);
						num2 = 18;
						continue;
					default:
						num2 = 27;
						continue;
					}
					break;
				}
				case 7:
					if (!(A_0.LocalName != ClipboardData.b("\u1b6eͰ", num)))
					{
						num2 = 24;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_031B;
					default:
					{
						if (false)
						{
						}
						bool flag = false;
						num2 = 5;
						continue;
					}
					}
					break;
				case 8:
					return;
				case 9:
					goto IL_01C2;
				case 10:
					goto IL_031B;
				case 11:
					goto IL_02D5;
				case 12:
				{
					int num3;
					string localName;
					if (spr᧓.ᝌ.TryGetValue(localName, out num3))
					{
						num2 = 26;
						continue;
					}
					goto IL_02D5;
				}
				case 13:
					goto IL_02D5;
				case 14:
				{
					if (A_1 == null)
					{
						num2 = 29;
						continue;
					}
					bool flag = false;
					A_0.Read();
					this.ᜀ(A_0);
					num2 = 3;
					continue;
				}
				case 15:
				{
					bool flag;
					if (!flag)
					{
						num2 = 22;
						continue;
					}
					goto IL_0166;
				}
				case 16:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 19;
						continue;
					}
					goto IL_02D5;
				}
				case 17:
					if (spr᧓.ᝌ == null)
					{
						num2 = 20;
						continue;
					}
					goto IL_031B;
				case 18:
					goto IL_02D5;
				case 19:
					num2 = 17;
					continue;
				case 20:
					spr᧓.ᝌ = new Dictionary<string, int>(6)
					{
						{
							ClipboardData.b("\u1b6eͰ⍲ݴ", num),
							0
						},
						{
							ClipboardData.b("\u1b6e፰ὲ╴ն㱸ͺ", num),
							1
						},
						{
							ClipboardData.b("ᱮᕰݲ", num),
							2
						},
						{
							ClipboardData.b("\u1b6eተ", num),
							3
						},
						{
							ClipboardData.b("൮ṰᱲṴ\u1a76ᡸॺᙼⱾ\uf580\ue282\uf784\uf386", num),
							4
						},
						{
							ClipboardData.b("൮ṰᱲṴ\u1a76ᡸॺᙼ㩾\uef80\ue782", num),
							5
						}
					};
					num2 = 10;
					continue;
				case 22:
					A_0.Read();
					num2 = 2;
					continue;
				case 23:
					goto IL_02D5;
				case 24:
					return;
				case 25:
					goto IL_02D5;
				case 26:
					num2 = 6;
					continue;
				case 27:
					num2 = 28;
					continue;
				case 28:
					goto IL_02D5;
				case 29:
					goto IL_02A6;
				case 30:
					goto IL_02D5;
				case 31:
					goto IL_0166;
				}
				if (A_0.LocalName != ClipboardData.b("\u1b6eͰ", num))
				{
					num2 = 0;
					continue;
				}
				num2 = 1;
				continue;
				IL_0166:
				this.ᜀ(A_0);
				num2 = 9;
				continue;
				IL_01C2:
				num2 = 7;
				continue;
				IL_02D5:
				num2 = 15;
				continue;
				IL_031B:
				num2 = 12;
			}
			IL_00D6:
			throw new XmlException(ClipboardData.b("\u1b6eၰᅲᥴቶ奸ॺቼࡾꆀ\ue682\ue984\ue286\ue488\uee8a\ue38cﮎ", num));
			IL_02A6:
			throw new ArgumentException(ClipboardData.b("\u1b6eၰᅲᥴቶ奸ॺቼࡾ", num));
		}
		}
	}

	// Token: 0x06001E8B RID: 7819 RVA: 0x001E7FF0 File Offset: 0x001E6FF0
	private void ᜁ(XmlReader A_0, spr\u1AA4 A_1, TableRow A_2)
	{
		int num = 11;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				string localName;
				if (!(localName == ClipboardData.b("ɰ\u1772Ŵ㉶\u1778ὺ\u2d7cൾ", num)))
				{
					num2 = 23;
					continue;
				}
				this.ᜌ(A_0, A_1.ᜀ());
				num2 = 1;
				continue;
			}
			case 1:
				goto IL_019C;
			case 3:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 25;
					continue;
				}
				goto IL_012D;
			case 4:
				goto IL_019C;
			case 5:
				return;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_012D;
				default:
					if (false)
					{
					}
					goto IL_019C;
				}
				break;
			case 7:
				goto IL_01C2;
			case 8:
			{
				if (A_0.IsEmptyElement)
				{
					num2 = 26;
					continue;
				}
				bool flag = false;
				string localName2 = A_0.LocalName;
				A_0.Read();
				this.ᜀ(A_0);
				num2 = 7;
				continue;
			}
			case 9:
				num2 = 21;
				continue;
			case 11:
			{
				string localName2;
				if (!(A_0.LocalName != localName2))
				{
					num2 = 5;
					continue;
				}
				bool flag = false;
				num2 = 3;
				continue;
			}
			case 12:
				num2 = 8;
				continue;
			case 13:
				num2 = 20;
				continue;
			case 14:
				goto IL_01C2;
			case 15:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 13;
					continue;
				}
				goto IL_019C;
			}
			case 16:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 12;
					continue;
				}
				A_0.Read();
				num2 = 10;
				continue;
			case 17:
				goto IL_019C;
			case 18:
				goto IL_01C2;
			case 19:
				num2 = 0;
				continue;
			case 20:
			{
				string localName;
				if (!(localName == ClipboardData.b("ɰ\u1772Ŵ❶\u0b78", num)))
				{
					num2 = 9;
					continue;
				}
				this.ᜀ(A_0, A_1.ᜂ());
				num2 = 17;
				continue;
			}
			case 21:
			{
				string localName;
				if (!(localName == ClipboardData.b("ɰ\u1772Ŵ㑶ᙸᕺॼ\u1a7e\uef80\uf782", num)))
				{
					num2 = 19;
					continue;
				}
				this.ᜀ(A_0, A_1, A_2);
				num2 = 4;
				continue;
			}
			case 22:
			{
				bool flag;
				if (!flag)
				{
					if (true)
					{
					}
					num2 = 24;
					continue;
				}
				goto IL_01C2;
			}
			case 23:
				num2 = 6;
				continue;
			case 24:
				A_0.Read();
				num2 = 18;
				continue;
			case 25:
				num2 = 15;
				continue;
			case 26:
				return;
			}
			IL_00EC:
			num2 = 16;
			continue;
			goto IL_00EC;
			IL_012D:
			A_0.Read();
			num2 = 14;
			continue;
			IL_019C:
			num2 = 22;
			continue;
			IL_01C2:
			num2 = 11;
		}
	}

	// Token: 0x06001E8C RID: 7820 RVA: 0x001E82FC File Offset: 0x001E72FC
	private void ᜀ(XmlReader A_0, spr\u1AA4 A_1, TableRow A_2)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 19;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 12;
						continue;
					}
					A_0.Read();
					num2 = 1;
					continue;
				case 1:
					goto IL_01F3;
				case 2:
				{
					if (true)
					{
					}
					string localName;
					if (!(localName == ClipboardData.b("ᵭᑯٱ", num)))
					{
						num2 = 3;
						continue;
					}
					spr\u1AA4 spr_u1AA = new spr\u1AA4(this.ᜄ);
					this.ᜁ(A_0, spr_u1AA, A_2);
					num2 = 15;
					continue;
				}
				case 3:
					num2 = 14;
					continue;
				case 4:
					goto IL_0272;
				case 5:
				{
					string localName2 = A_0.LocalName;
					num2 = 9;
					continue;
				}
				case 6:
					goto IL_01F3;
				case 7:
					goto IL_009C;
				case 8:
					num2 = 2;
					continue;
				case 9:
				{
					if (A_0.IsEmptyElement)
					{
						num2 = 11;
						continue;
					}
					bool flag = false;
					A_0.Read();
					this.ᜀ(A_0);
					num2 = 6;
					continue;
				}
				case 10:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 5;
						continue;
					}
					A_0.Read();
					num2 = 4;
					continue;
				case 11:
					return;
				case 12:
					num2 = 17;
					continue;
				case 13:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A1;
					default:
						goto IL_0232;
					}
					break;
				case 14:
					goto IL_01D3;
				case 15:
					goto IL_01D3;
				case 16:
				{
					string localName2;
					if (!(A_0.LocalName != localName2))
					{
						num2 = 13;
						continue;
					}
					num2 = 0;
					continue;
				}
				case 17:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 24;
						continue;
					}
					goto IL_01D3;
				}
				case 18:
					goto IL_01F3;
				case 20:
				{
					bool flag;
					if (!flag)
					{
						num2 = 22;
						continue;
					}
					goto IL_01F3;
				}
				case 21:
				{
					string localName;
					if (!(localName == ClipboardData.b("\u1a6d፯", num)))
					{
						num2 = 8;
						continue;
					}
					goto IL_00A1;
				}
				case 22:
					A_0.Read();
					num2 = 18;
					continue;
				case 23:
					goto IL_01D3;
				case 24:
					num2 = 21;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 7;
					continue;
				}
				goto IL_0272;
				IL_00A1:
				TableCell tableCell = A_2.AddCell(false);
				this.ᜣ++;
				this.ᜃ(A_0, tableCell);
				tableCell.SDTCell = A_1;
				num2 = 23;
				continue;
				IL_01D3:
				num2 = 20;
				continue;
				IL_01F3:
				num2 = 16;
				continue;
				IL_0272:
				num2 = 10;
			}
			IL_009C:
			throw new ArgumentNullException(ClipboardData.b("ᱭᕯ፱\u1073፵\u0a77", num));
			IL_0232:
			if (false)
			{
			}
			return;
		}
		}
	}

	// Token: 0x06001E8D RID: 7821 RVA: 0x001E8620 File Offset: 0x001E7620
	private void ᜀ(XmlReader A_0, spr\u204E A_1, Table A_2)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 1:
				{
					string localName;
					if (!(localName == ClipboardData.b("Ὣ੭ѯ≱ٳ", num)))
					{
						num2 = 19;
						continue;
					}
					this.ᜀ(A_0, A_1.ᜂ());
					num2 = 2;
					continue;
				}
				case 2:
					goto IL_014E;
				case 3:
					num2 = 22;
					continue;
				case 4:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 17;
						continue;
					}
					A_0.Read();
					num2 = 24;
					continue;
				case 5:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 21;
						continue;
					}
					goto IL_01C2;
				}
				case 6:
					goto IL_01E2;
				case 8:
					A_0.Read();
					num2 = 26;
					continue;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_014E;
					default:
						if (false)
						{
						}
						goto IL_01C2;
					}
					break;
				case 10:
					goto IL_01C2;
				case 11:
					num2 = 25;
					continue;
				case 12:
					goto IL_020B;
				case 13:
				{
					string localName;
					if (!(localName == ClipboardData.b("Ὣ੭ѯㅱ\u1b73ᡵ౷όቻ\u0a7d", num)))
					{
						num2 = 11;
						continue;
					}
					bool flag;
					this.ᜀ(A_0, A_1, A_2, ref flag);
					num2 = 10;
					continue;
				}
				case 14:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 3;
						continue;
					}
					A_0.Read();
					num2 = 0;
					continue;
				case 15:
				{
					string localName2;
					if (!(A_0.LocalName != localName2))
					{
						num2 = 12;
						continue;
					}
					bool flag2 = false;
					num2 = 4;
					continue;
				}
				case 16:
				{
					bool flag2;
					if (!flag2)
					{
						num2 = 8;
						continue;
					}
					goto IL_01E2;
				}
				case 17:
					num2 = 5;
					continue;
				case 18:
					return;
				case 19:
					num2 = 13;
					continue;
				case 20:
					num2 = 9;
					continue;
				case 21:
					num2 = 1;
					continue;
				case 22:
				{
					if (A_0.IsEmptyElement)
					{
						num2 = 18;
						continue;
					}
					bool flag2 = false;
					string localName2 = A_0.LocalName;
					A_0.Read();
					this.ᜀ(A_0);
					bool flag = true;
					num2 = 6;
					continue;
				}
				case 23:
					goto IL_01C2;
				case 24:
					goto IL_01E2;
				case 25:
				{
					string localName;
					if (!(localName == ClipboardData.b("Ὣ੭ѯ㝱\u1a73ት⡷ࡹ", num)))
					{
						num2 = 20;
						continue;
					}
					this.ᜌ(A_0, A_1.ᜀ());
					num2 = 23;
					continue;
				}
				case 26:
					goto IL_01E2;
				}
				IL_010C:
				num2 = 14;
				continue;
				goto IL_010C;
				IL_01C2:
				num2 = 16;
				continue;
				IL_014E:
				goto IL_01C2;
				IL_01E2:
				num2 = 15;
			}
			IL_020B:
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x06001E8E RID: 7822 RVA: 0x001E8958 File Offset: 0x001E7958
	private void ᜀ(XmlReader A_0, spr\u204E A_1, Table A_2, ref bool A_3)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			for (;;)
			{
				string localName;
				switch (num2)
				{
				case 0:
					goto IL_01EA;
				case 1:
					return;
				case 2:
					goto IL_020A;
				case 4:
					num2 = 0;
					continue;
				case 5:
				{
					if (!(localName == ClipboardData.b("ᥬᵮ", num)))
					{
						num2 = 13;
						continue;
					}
					TableRow tableRow = A_2.AddRow(false, false);
					this.ᜀ(tableRow, A_2);
					this.ᜣ = -1;
					this.ᜂ(A_0, tableRow);
					num2 = 25;
					continue;
				}
				case 6:
					A_0.Read();
					num2 = 2;
					continue;
				case 7:
					return;
				case 8:
					goto IL_00A7;
				case 9:
					goto IL_020A;
				case 10:
					goto IL_01EA;
				case 11:
					num2 = 14;
					continue;
				case 12:
				{
					if (A_0.IsEmptyElement)
					{
						num2 = 7;
						continue;
					}
					bool flag = false;
					A_0.Read();
					this.ᜀ(A_0);
					num2 = 9;
					continue;
				}
				case 13:
					num2 = 16;
					continue;
				case 14:
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 17;
						continue;
					}
					goto IL_01EA;
				case 15:
					goto IL_020A;
				case 16:
					goto IL_00D4;
				case 17:
					num2 = 5;
					continue;
				case 18:
				{
					bool flag;
					if (!flag)
					{
						num2 = 6;
						continue;
					}
					goto IL_020A;
				}
				case 19:
				{
					string localName2;
					if (!(A_0.LocalName != localName2))
					{
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					num2 = 24;
					continue;
				}
				case 20:
				{
					TableRow tableRow;
					tableRow.SDTRow = A_1;
					A_3 = false;
					num2 = 26;
					continue;
				}
				case 21:
					goto IL_0284;
				case 22:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D4;
					default:
						if (false)
						{
						}
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 23;
							continue;
						}
						A_0.Read();
						num2 = 21;
						continue;
					}
					break;
				case 23:
				{
					string localName2 = A_0.LocalName;
					num2 = 12;
					continue;
				}
				case 24:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 11;
						continue;
					}
					A_0.Read();
					num2 = 15;
					continue;
				case 25:
					if (A_3)
					{
						num2 = 20;
						continue;
					}
					goto IL_01EA;
				case 26:
					goto IL_01EA;
				}
				if (A_0 == null)
				{
					num2 = 8;
					continue;
				}
				goto IL_0284;
				IL_00D4:
				if (!(localName == ClipboardData.b("Ṭ୮հ", num)))
				{
					num2 = 4;
					continue;
				}
				spr\u204E spr_u204E = new spr\u204E(this.ᜄ);
				this.ᜀ(A_0, spr_u204E, A_2);
				num2 = 10;
				continue;
				IL_01EA:
				num2 = 18;
				continue;
				IL_020A:
				num2 = 19;
				continue;
				IL_0284:
				num2 = 22;
			}
			IL_00A7:
			throw new ArgumentNullException(ClipboardData.b("Ὤ੮ၰ\u1772\u1074ն", num));
		}
		}
	}

	// Token: 0x06001E8F RID: 7823 RVA: 0x001E8CB4 File Offset: 0x001E7CB4
	private void ᜃ(XmlReader A_0, TableCell A_1)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2 = 21;
			for (;;)
			{
				Field field;
				Table table;
				IParagraph paragraph;
				switch (num2)
				{
				case 0:
					goto IL_06D1;
				case 1:
					goto IL_06D1;
				case 2:
					if (!this.\u1712().IsFieldRange)
					{
						num2 = 67;
						continue;
					}
					goto IL_0452;
				case 3:
					num2 = 28;
					continue;
				case 4:
					num2 = 29;
					continue;
				case 5:
					return;
				case 6:
					num2 = 8;
					continue;
				case 7:
					field.IsFieldRange = false;
					num2 = 1;
					continue;
				case 8:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 23;
						continue;
					}
					goto IL_06D1;
				}
				case 9:
					this.\u1715().Push(this.ᜣ);
					this.ᜣ = -1;
					num2 = 70;
					continue;
				case 10:
				{
					string localName;
					if (!(localName == ClipboardData.b("\u0e6bŭὯᥱᥳ\u1775\u0a77ᅹ㥻ၽ\ue47f", num)))
					{
						num2 = 27;
						continue;
					}
					this.ᜌ(A_0, A_1);
					num2 = 33;
					continue;
				}
				case 11:
				{
					bool flag;
					if (flag)
					{
						num2 = 62;
						continue;
					}
					goto IL_074B;
				}
				case 12:
					if (table.Rows.Count <= 0)
					{
						num2 = 13;
						continue;
					}
					goto IL_06D1;
				case 13:
					num2 = 55;
					continue;
				case 14:
					if (field != null)
					{
						num2 = 39;
						continue;
					}
					goto IL_06D1;
				case 15:
					this.ᜣ = this.\u1715().Pop();
					num2 = 71;
					continue;
				case 16:
				{
					bool flag2;
					if (!flag2)
					{
						num2 = 48;
						continue;
					}
					goto IL_0304;
				}
				case 17:
				{
					if (!(A_0.LocalName != ClipboardData.b("ᡫ൭", num)))
					{
						num2 = 5;
						continue;
					}
					bool flag2 = false;
					bool flag = false;
					num2 = 24;
					continue;
				}
				case 18:
					if (A_0.IsEmptyElement)
					{
						num2 = 54;
						continue;
					}
					num2 = 59;
					continue;
				case 19:
					goto IL_06D1;
				case 20:
					goto IL_0304;
				case 22:
					num2 = 11;
					continue;
				case 23:
					num2 = 69;
					continue;
				case 24:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 6;
						continue;
					}
					A_0.Read();
					num2 = 46;
					continue;
				case 25:
					if (field != null)
					{
						num2 = 53;
						continue;
					}
					goto IL_074B;
				case 26:
					if (this.\u1712() != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_0840;
				case 27:
					IL_0412:
					num2 = 50;
					continue;
				case 28:
				{
					string localName;
					if (!(localName == ClipboardData.b("ᡫ౭ᱯ", num)))
					{
						num2 = 35;
						continue;
					}
					num2 = 66;
					continue;
				}
				case 29:
					if (!this.\u1712().IsFieldRange)
					{
						num2 = 68;
						continue;
					}
					goto IL_0840;
				case 30:
					num2 = 10;
					continue;
				case 31:
					if (this.\u1715().Count > 0)
					{
						num2 = 15;
						continue;
					}
					goto IL_0555;
				case 32:
					num2 = 51;
					continue;
				case 33:
					goto IL_06D1;
				case 34:
					A_1.CellFormat.Borders.IsDefault = false;
					this.ᜂ(A_0, A_1);
					num2 = 52;
					continue;
				case 35:
					num2 = 41;
					continue;
				case 36:
					if (this.\u1712() != null)
					{
						num2 = 49;
						continue;
					}
					goto IL_0452;
				case 37:
					goto IL_0840;
				case 38:
					if (!string.IsNullOrEmpty(paragraph.StyleName))
					{
						num2 = 57;
						continue;
					}
					goto IL_064C;
				case 39:
					num2 = 45;
					continue;
				case 40:
				{
					bool flag;
					if (flag)
					{
						num2 = 7;
						continue;
					}
					goto IL_06D1;
				}
				case 41:
				{
					string localName;
					if (!(localName == ClipboardData.b("\u0e6bŭὯᥱᥳ\u1775\u0a77ᅹ⽻\u0a7d\ue17f\uf081\uf083", num)))
					{
						num2 = 30;
						continue;
					}
					this.ᜉ(A_0, null);
					num2 = 19;
					continue;
				}
				case 42:
					goto IL_0797;
				case 43:
					num2 = 40;
					continue;
				case 44:
					goto IL_0452;
				case 45:
					if (field.IsFieldRange)
					{
						num2 = 43;
						continue;
					}
					goto IL_06D1;
				case 46:
					goto IL_0304;
				case 47:
					goto IL_0808;
				case 48:
					A_0.Read();
					num2 = 20;
					continue;
				case 49:
					num2 = 2;
					continue;
				case 50:
					goto IL_06D1;
				case 51:
				{
					string localName;
					if (!(localName == ClipboardData.b("ᱫ", num)))
					{
						num2 = 3;
						continue;
					}
					paragraph = A_1.AddParagraph();
					num2 = 36;
					continue;
				}
				case 52:
					goto IL_06D1;
				case 53:
					num2 = 58;
					continue;
				case 54:
					return;
				case 55:
					if (A_1.Items.Contains(table))
					{
						num2 = 60;
						continue;
					}
					goto IL_06D1;
				case 56:
					if (!A_0.IsEmptyElement)
					{
						num2 = 34;
						continue;
					}
					goto IL_06D1;
				case 57:
					paragraph.ApplyStyle(paragraph.StyleName);
					num2 = 63;
					continue;
				case 58:
					if (field.IsFieldRange)
					{
						num2 = 22;
						continue;
					}
					goto IL_074B;
				case 59:
				{
					if (A_1 == null)
					{
						num2 = 42;
						continue;
					}
					bool flag2 = false;
					A_0.Read();
					this.ᜀ(A_0);
					num2 = 47;
					continue;
				}
				case 60:
					A_1.Items.Remove(table);
					num2 = 0;
					continue;
				case 61:
					goto IL_0176;
				case 62:
					field.IsFieldRange = false;
					num2 = 64;
					continue;
				case 63:
					goto IL_064C;
				case 64:
					goto IL_074B;
				case 65:
					goto IL_0808;
				case 66:
					if (this.ᜣ >= 0)
					{
						num2 = 9;
						continue;
					}
					goto IL_079C;
				case 67:
				{
					if (true)
					{
					}
					this.\u1712().IsFieldRange = true;
					bool flag = true;
					this.ᜀ(paragraph as Paragraph);
					num2 = 44;
					continue;
				}
				case 68:
				{
					this.\u1712().IsFieldRange = true;
					bool flag = true;
					this.ᜀ(table);
					num2 = 37;
					continue;
				}
				case 69:
				{
					string localName;
					if (!(localName == ClipboardData.b("ᡫ൭\u206fq", num)))
					{
						num2 = 32;
						continue;
					}
					num2 = 56;
					continue;
				}
				case 70:
					goto IL_079C;
				case 71:
					goto IL_0555;
				}
				if (A_0.LocalName != ClipboardData.b("ᡫ൭", num))
				{
					num2 = 61;
					continue;
				}
				num2 = 18;
				continue;
				IL_0304:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0412;
				default:
					if (false)
					{
					}
					this.ᜀ(A_0);
					num2 = 65;
					continue;
				}
				IL_0452:
				field = this.\u1712();
				this.ᜀ(paragraph);
				this.ᜐ(A_0, paragraph.Items);
				num2 = 38;
				continue;
				IL_0555:
				num2 = 12;
				continue;
				IL_064C:
				num2 = 14;
				continue;
				IL_06D1:
				num2 = 16;
				continue;
				IL_074B:
				num2 = 31;
				continue;
				IL_079C:
				table = A_1.AddTable();
				num2 = 26;
				continue;
				IL_0808:
				num2 = 17;
				continue;
				IL_0840:
				field = this.\u1712();
				this.ᜅ(A_0, table);
				num2 = 25;
			}
			IL_0176:
			throw new XmlException(ClipboardData.b("ᡫ\u0f6dቯṱᅳ噵᭷όၻችꁿ\ue781\ue883\ue385\ue587\uef89\ue28b揄", num));
			IL_0797:
			throw new ArgumentException(ClipboardData.b("ᡫ\u0f6dቯṱᅳ噵᭷όၻች", num));
		}
		}
	}

	// Token: 0x06001E90 RID: 7824 RVA: 0x001E9534 File Offset: 0x001E8534
	private void ᜂ(XmlReader A_0, TableCell A_1)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 25;
			for (;;)
			{
				CellFormat cellFormat;
				bool flag;
				CellFormat cellFormat2;
				switch (num2)
				{
				case 0:
					if (A_1.CellFormat.IsAutoResized)
					{
						num2 = 27;
						continue;
					}
					goto IL_0486;
				case 1:
					goto IL_024E;
				case 2:
					goto IL_024E;
				case 3:
					goto IL_0486;
				case 4:
					goto IL_024E;
				case 5:
					if (A_1.GridSpan == 1)
					{
						num2 = 38;
						continue;
					}
					goto IL_024E;
				case 6:
					goto IL_024E;
				case 7:
					goto IL_024E;
				case 8:
					goto IL_024E;
				case 9:
					goto IL_024E;
				case 10:
				{
					string localName;
					int num3;
					if (spr᧓.ᝍ.TryGetValue(localName, out num3))
					{
						num2 = 30;
						continue;
					}
					goto IL_0398;
				}
				case 11:
					goto IL_024E;
				case 12:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 32;
						continue;
					}
					goto IL_0398;
				}
				case 13:
					goto IL_05DC;
				case 14:
				{
					int num3;
					switch (num3)
					{
					case 0:
						cellFormat.TextWrap = false;
						num2 = 31;
						continue;
					case 1:
						cellFormat.FitText = true;
						num2 = 28;
						continue;
					case 2:
						this.ᜀ(A_0, A_1);
						num2 = 9;
						continue;
					case 3:
						this.ᜀ(A_0, cellFormat);
						num2 = 11;
						continue;
					case 4:
						cellFormat.VerticalAlignment = this.\u171E(A_0);
						num2 = 6;
						continue;
					case 5:
						this.ᜂ(A_0, cellFormat);
						num2 = 37;
						continue;
					case 6:
						this.ᜁ(A_0, cellFormat);
						num2 = 1;
						continue;
					case 7:
						cellFormat.SamePaddingsAsTable = false;
						this.ᜍ(A_0, A_1);
						num2 = 2;
						continue;
					case 8:
						this.ᜂ(A_0, A_1);
						num2 = 7;
						continue;
					case 9:
						this.ᜁ(A_0, A_1);
						num2 = 8;
						continue;
					case 10:
					{
						short num4 = short.Parse(A_0.GetAttribute(ClipboardData.b("ѱᕳ\u1a75", num), ClipboardData.b("\u1a71sɵࡷ䁹卻兽\uf37f\ue181\uec83\ue385\ue587\ueb89ﾋꂍﾏ\ue291\uf193\uf895\ue097\uf799\uf09b\uf89d쾟킡즣장\udca7\ud9a9芫솭슯햱鮳솵ힷ좹\ud8bb캽늿귁ꟃꏅ믇막ꗋꃍ럏뿑룓崙\uead7\uead9\uecdb\ue8dd쿟迡藣迥蛧", num)));
						num2 = 5;
						continue;
					}
					case 11:
						this.ᜈ = true;
						A_0.Read();
						this.ᜀ(A_0);
						this.ᜂ(A_0, A_1);
						this.ᜈ = false;
						num2 = 4;
						continue;
					case 12:
						goto IL_024E;
					default:
						num2 = 41;
						continue;
					}
					break;
				}
				case 15:
					if (A_0.IsEmptyElement)
					{
						num2 = 17;
						continue;
					}
					num2 = 23;
					continue;
				case 16:
					if (!flag)
					{
						num2 = 34;
						continue;
					}
					goto IL_06E6;
				case 17:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_03AC;
					default:
						goto IL_067F;
					}
					break;
				case 18:
					if (!this.ᜈ)
					{
						num2 = 19;
						continue;
					}
					num2 = 21;
					continue;
				case 19:
					num2 = 47;
					continue;
				case 20:
					goto IL_0398;
				case 21:
					cellFormat2 = A_1.TrackCellFormat;
					goto IL_0234;
				case 22:
					num2 = 12;
					continue;
				case 23:
					if (A_1 == null)
					{
						num2 = 46;
						continue;
					}
					flag = false;
					A_0.Read();
					this.ᜀ(A_0);
					num2 = 18;
					continue;
				case 24:
					goto IL_0116;
				case 26:
					if (!(A_0.LocalName != ClipboardData.b("ٱ\u1773♵\u0a77", num)))
					{
						num2 = 40;
						continue;
					}
					flag = false;
					num2 = 39;
					continue;
				case 27:
				{
					short num4;
					this.ᜀ(A_1, this.ᜣ, (int)num4);
					this.ᜣ += (int)(num4 - 1);
					num2 = 3;
					continue;
				}
				case 28:
					goto IL_024E;
				case 29:
					if (true)
					{
					}
					goto IL_0271;
				case 30:
					num2 = 14;
					continue;
				case 31:
					goto IL_024E;
				case 32:
					num2 = 35;
					continue;
				case 33:
					goto IL_06E6;
				case 34:
					A_0.Read();
					num2 = 43;
					continue;
				case 35:
					if (spr᧓.ᝍ == null)
					{
						num2 = 44;
						continue;
					}
					goto IL_05DC;
				case 36:
					goto IL_0271;
				case 37:
					goto IL_024E;
				case 38:
				{
					short num4;
					A_1.GridSpan = num4;
					A_0.MoveToContent();
					num2 = 0;
					continue;
				}
				case 39:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 22;
						continue;
					}
					A_0.Read();
					num2 = 33;
					continue;
				case 40:
					return;
				case 41:
					num2 = 20;
					continue;
				case 42:
					goto IL_024E;
				case 43:
					goto IL_06E6;
				case 44:
					spr᧓.ᝍ = new Dictionary<string, int>(13)
					{
						{
							ClipboardData.b("ᱱ\u1b73ⅵ\u0a77᭹౻", num),
							0
						},
						{
							ClipboardData.b("ٱ\u1773ふᅷ\u0e79⡻᭽\uf87f\uf681", num),
							1
						},
						{
							ClipboardData.b("ٱ\u1773ⅵ", num),
							2
						},
						{
							ClipboardData.b("ٱᅳ\u0e75౷㹹ᕻ౽\ue57f\ue181\uf083\uef85\ue787\ue489", num),
							3
						},
						{
							ClipboardData.b("ѱ㕳\u1a75ᅷᵹቻ", num),
							4
						},
						{
							ClipboardData.b("ѱ㥳፵\u0a77ᵹ\u197b", num),
							5
						},
						{
							ClipboardData.b("\u1a71㥳፵\u0a77ᵹ\u197b", num),
							6
						},
						{
							ClipboardData.b("ٱ\u1773㭵\u1977ࡹ", num),
							7
						},
						{
							ClipboardData.b("ٱ\u1773㑵\u1777ࡹ\u187b᭽\uf27f\uf181", num),
							8
						},
						{
							ClipboardData.b("űᱳት", num),
							9
						},
						{
							ClipboardData.b("ᕱٳήᱷ⥹౻ώ\uee7f", num),
							10
						},
						{
							ClipboardData.b("ٱ\u1773♵\u0a77㥹ᑻώ\uee7f\ue581\ue183", num),
							11
						},
						{
							ClipboardData.b("ᅱ\u1a73ၵ⭷\u0e79ջች\ue57f", num),
							12
						}
					};
					num2 = 13;
					continue;
				case 45:
					goto IL_024E;
				case 46:
					goto IL_062B;
				case 47:
					cellFormat2 = A_1.CellFormat;
					goto IL_0234;
				}
				if (A_0.LocalName != ClipboardData.b("ٱ\u1773♵\u0a77", num))
				{
					num2 = 24;
					continue;
				}
				num2 = 15;
				continue;
				IL_0234:
				cellFormat = cellFormat2;
				num2 = 29;
				continue;
				IL_024E:
				num2 = 16;
				continue;
				IL_0271:
				num2 = 26;
				continue;
				IL_03AC:
				num2 = 45;
				continue;
				IL_0398:
				cellFormat.XmlProps2010.Add(this.ᜢ(A_0));
				flag = true;
				goto IL_03AC;
				IL_0486:
				cellFormat.XmlProps2010.Add(this.ᜢ(A_0));
				flag = true;
				num2 = 42;
				continue;
				IL_05DC:
				num2 = 10;
				continue;
				IL_06E6:
				this.ᜀ(A_0);
				num2 = 36;
			}
			IL_0116:
			throw new XmlException(ClipboardData.b("ٱᕳᑵᑷό屻ᵽ\ue57f\uee81\ue883ꚅ\uf887\uf889\ue38bﺍ\uf58f\ue091\ue093ﾕﶗ\ue999벛ﮝ첟잡즣쎥욧\udea9", num));
			IL_062B:
			throw new ArgumentException(ClipboardData.b("ٱᕳᑵᑷό屻ᵽ\ue57f\uee81\ue883", num));
			IL_067F:
			if (false)
			{
			}
			return;
		}
		}
	}

	// Token: 0x06001E91 RID: 7825 RVA: 0x001E9C94 File Offset: 0x001E8C94
	private void ᜁ(XmlReader A_0, TableCell A_1)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			Color color;
			for (;;)
			{
				string attribute = A_0.GetAttribute(ClipboardData.b("ݰቲᥴ", num), ClipboardData.b("ᥰݲŴݶ䍸呺剼౾\ue280\ueb82\ue084\uea86\ue888\uf88aꎌ\ue08e\ue190\uf692ﮔ\uef96\uf498\uf79aﮜ\uf09e펠캢쒤펦\udaa8薪슬\uddae횰鲲슴\ud8b6쮸\udfba춼춾껀ꃂꃄ듆뫈ꋊꏌ꣎볐뿒䀹\ue5d6\ue9d8\uebda\uebdc\uf0de賠苢賤触", num));
				int num2 = 8;
				for (;;)
				{
					string attribute2;
					string attribute3;
					switch (num2)
					{
					case 0:
						color = Color.Empty;
						num2 = 11;
						continue;
					case 1:
						goto IL_01E1;
					case 2:
						goto IL_01E1;
					case 3:
						goto IL_013E;
					case 4:
						A_1.CellFormat.BackColor = Color.Empty;
						num2 = 6;
						continue;
					case 5:
						A_1.TrackCellFormat.TextureStyle = this.ᜉ(attribute);
						num2 = 2;
						continue;
					case 6:
						goto IL_00C5;
					case 7:
						if (attribute2 == ClipboardData.b("ၰٲŴᡶ", num))
						{
							num2 = 4;
							continue;
						}
						A_1.CellFormat.BackColor = this.ᜃ(attribute2);
						goto IL_0246;
					case 8:
						if (this.ᜈ)
						{
							num2 = 5;
							continue;
						}
						A_1.CellFormat.TextureStyle = this.ᜉ(attribute);
						num2 = 1;
						continue;
					case 9:
						if (this.ᜈ)
						{
							num2 = 12;
							continue;
						}
						goto IL_0257;
					case 10:
						if (attribute3 == ClipboardData.b("ၰٲŴᡶ", num))
						{
							num2 = 0;
							continue;
						}
						color = this.ᜃ(attribute3);
						num2 = 3;
						continue;
					case 11:
						goto IL_013E;
					case 12:
						goto IL_017D;
					case 13:
						goto IL_00C5;
					}
					break;
					IL_00C5:
					attribute3 = A_0.GetAttribute(ClipboardData.b("ተᱲᥴᡶ\u0b78", num), ClipboardData.b("ᥰݲŴݶ䍸呺剼౾\ue280\ueb82\ue084\uea86\ue888\uf88aꎌ\ue08e\ue190\uf692ﮔ\uef96\uf498\uf79aﮜ\uf09e펠캢쒤펦\udaa8薪슬\uddae횰鲲슴\ud8b6쮸\udfba춼춾껀ꃂꃄ듆뫈ꋊꏌ꣎볐뿒䀹\ue5d6\ue9d8\uebda\uebdc\uf0de賠苢賤触", num));
					num2 = 10;
					continue;
					IL_013E:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0246:
						num2 = 13;
						continue;
					default:
						if (false)
						{
						}
						num2 = 9;
						continue;
					}
					IL_01E1:
					attribute2 = A_0.GetAttribute(ClipboardData.b("ᝰ\u1a72ᥴ᭶", num), ClipboardData.b("ᥰݲŴݶ䍸呺剼౾\ue280\ueb82\ue084\uea86\ue888\uf88aꎌ\ue08e\ue190\uf692ﮔ\uef96\uf498\uf79aﮜ\uf09e펠캢쒤펦\udaa8薪슬\uddae횰鲲슴\ud8b6쮸\udfba춼춾껀ꃂꃄ듆뫈ꋊꏌ꣎볐뿒䀹\ue5d6\ue9d8\uebda\uebdc\uf0de賠苢賤触", num));
					num2 = 7;
				}
			}
			IL_017D:
			A_1.TrackCellFormat.ForeColor = color;
			return;
			IL_0257:
			A_1.CellFormat.ForeColor = color;
			return;
		}
		}
	}

	// Token: 0x06001E92 RID: 7826 RVA: 0x001E9F04 File Offset: 0x001E8F04
	private void ᜂ(XmlReader A_0, CellFormat A_1)
	{
		int num = 11;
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
			string attribute = A_0.GetAttribute(ClipboardData.b("ݰቲᥴ", num), ClipboardData.b("ᥰݲŴݶ䍸呺剼౾\ue280\ueb82\ue084\uea86\ue888\uf88aꎌ\ue08e\ue190\uf692ﮔ\uef96\uf498\uf79aﮜ\uf09e펠캢쒤펦\udaa8薪슬\uddae횰鲲슴\ud8b6쮸\udfba춼춾껀ꃂꃄ듆뫈ꋊꏌ꣎볐뿒䀹\ue5d6\ue9d8\uebda\uebdc\uf0de賠苢賤触", num));
			if (!(attribute == ClipboardData.b("ͰᙲٴͶᡸॺॼ", num)))
			{
				if (true)
				{
				}
				A_1.VerticalMerge = CellMerge.Continue;
				return;
			}
			break;
		}
		}
		A_1.VerticalMerge = CellMerge.Start;
	}

	// Token: 0x06001E93 RID: 7827 RVA: 0x001E9F94 File Offset: 0x001E8F94
	private void ᜁ(XmlReader A_0, CellFormat A_1)
	{
		int num = 1;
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
			string attribute = A_0.GetAttribute(ClipboardData.b("ᅦࡨݪ", num), ClipboardData.b("སᵨὪᵬ啮幰屲ٴᑶᅸṺၼṾ\uf280궂\uea84\uf786\uec88\ue58a\uf58c\ue28e\ufd90\uf592杖\ue596\uf498漢\ue99c\uec9e辠첢\ud7a4삦蚨\udcaa슬\uddae햰쎲잴\ud8b6\udab8\udeba캼첾\ua8c0귂ꋄ\uaac6ꗈ\ue4caￌￎ\ue1d0\ue5d2䀹뫖룘닚돜", num));
			if (!(attribute == ClipboardData.b("ᕦ౨ᡪᥬ\u0e6eͰݲ", num)))
			{
				A_1.HorizontalMerge = CellMerge.Continue;
				return;
			}
			break;
		}
		}
		if (true)
		{
		}
		A_1.HorizontalMerge = CellMerge.Start;
	}

	// Token: 0x06001E94 RID: 7828 RVA: 0x001EA024 File Offset: 0x001E9024
	private VerticalAlignment \u171E(XmlReader A_0)
	{
		int num = 13;
		VerticalAlignment verticalAlignment;
		for (;;)
		{
			verticalAlignment = VerticalAlignment.Top;
			string attribute = A_0.GetAttribute(ClipboardData.b("ղᑴ᭶", num), ClipboardData.b("\u1b72ŴͶॸ䅺剼偾\uf280\ue082\ued84\ue286\ue488\uea8aﺌꆎﺐ\ue392\uf094練\ue198\uf69a\uf19c咽캠톢좤욦\udda8\ud8aa莬삮쎰풲骴삶횸즺\ud9bc쾾돀곂ꛄꋆ뫈룊\ua4ccꇎ뛐뻒맔\uf8d6\uebd8\uebda\ueddc\ue9de컠転蓤軦蟨", num));
			int num2 = 9;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
				{
					string text;
					if (text == ClipboardData.b("ᅲ\u1a74Ͷ൸ᑺၼ", num))
					{
						verticalAlignment = VerticalAlignment.Bottom;
						num2 = 12;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007E;
					default:
						if (false)
						{
						}
						num2 = 6;
						continue;
					}
					break;
				}
				case 1:
					return verticalAlignment;
				case 2:
				{
					string text;
					if (!(text == ClipboardData.b("ݲ\u1a74ݶ", num)))
					{
						num2 = 4;
						continue;
					}
					verticalAlignment = VerticalAlignment.Top;
					num2 = 1;
					continue;
				}
				case 3:
					num2 = 10;
					continue;
				case 4:
					num2 = 0;
					continue;
				case 5:
					return verticalAlignment;
				case 6:
					num2 = 13;
					continue;
				case 7:
					return verticalAlignment;
				case 8:
					num2 = 2;
					continue;
				case 9:
					goto IL_007E;
				case 10:
				{
					string text;
					if ((text = attribute) != null)
					{
						num2 = 8;
						continue;
					}
					return verticalAlignment;
				}
				case 11:
					num2 = 7;
					continue;
				case 12:
					return verticalAlignment;
				case 13:
				{
					string text;
					if (!(text == ClipboardData.b("\u1072\u1074\u1976൸Ṻ\u0f7c", num)))
					{
						num2 = 11;
						continue;
					}
					verticalAlignment = VerticalAlignment.Middle;
					num2 = 5;
					continue;
				}
				}
				break;
				IL_007E:
				if (attribute == null)
				{
					return verticalAlignment;
				}
				num2 = 3;
			}
		}
		return verticalAlignment;
	}

	// Token: 0x06001E95 RID: 7829 RVA: 0x001EA1DC File Offset: 0x001E91DC
	private void ᜀ(XmlReader A_0, CellFormat A_1)
	{
		int num = 10;
		for (;;)
		{
			string attribute = A_0.GetAttribute(ClipboardData.b("ٯ፱ᡳ", num), ClipboardData.b("ᡯٱsٵ䉷啹卻ൽ\ue37f\uea81\ue183\ueb85\ue987黎ꊋ\ue18d\ue08f\uf791望\uee95\uf597\uf699瀞\uf19d튟쾡얣튥\udba7蒩쎫\udcad\ud7af鶱쎳\ud9b5쪷\udeb9첻첽꾿ꇁꇃ뗅믇ꏉꋋ꧍뷏뻑ﯓ\ue4d5\ue8d7\uead9\ueadb\uf1dd跟菡跣裥", num));
			int num2 = 11;
			for (;;)
			{
				string text;
				switch (num2)
				{
				case 0:
					if (text == ClipboardData.b("ѯ\u1071♳\u1a75\u2e77", num))
					{
						goto IL_00D5;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0070;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				case 1:
					goto IL_009F;
				case 2:
					if (!(text == ClipboardData.b("ቯٱ㡳ѵ", num)))
					{
						num2 = 7;
						continue;
					}
					goto IL_0185;
				case 3:
					num2 = 0;
					continue;
				case 4:
					num2 = 6;
					continue;
				case 5:
					num2 = 2;
					continue;
				case 6:
					if (!(text == ClipboardData.b("ᱯq\u2073ᑵ\u2e77", num)))
					{
						num2 = 8;
						continue;
					}
					goto IL_0116;
				case 7:
					num2 = 10;
					continue;
				case 8:
					num2 = 1;
					continue;
				case 9:
					if (!(text == ClipboardData.b("ѯ\u1071♳\u1a75", num)))
					{
						num2 = 3;
						continue;
					}
					goto IL_010E;
				case 10:
					if (!(text == ClipboardData.b("ᱯq\u2073ᑵ", num)))
					{
						num2 = 12;
						continue;
					}
					goto IL_008C;
				case 11:
					goto IL_0070;
				case 12:
					num2 = 9;
					continue;
				}
				break;
				IL_0070:
				if ((text = attribute) == null)
				{
					goto IL_01DD;
				}
				num2 = 5;
			}
		}
		IL_008C:
		A_1.TextDirection = TextDirection.TopToBottom;
		return;
		IL_009F:
		goto IL_01DD;
		IL_00D5:
		A_1.TextDirection = TextDirection.RightToLeftRotated;
		return;
		IL_010E:
		A_1.TextDirection = TextDirection.RightToLeft;
		return;
		IL_0116:
		if (true)
		{
		}
		A_1.TextDirection = TextDirection.TopToBottomRotated;
		return;
		IL_0185:
		A_1.TextDirection = TextDirection.LeftToRightRotated;
		return;
		IL_01DD:
		A_1.TextDirection = TextDirection.LeftToRight;
	}

	// Token: 0x06001E96 RID: 7830 RVA: 0x001EA3D0 File Offset: 0x001E93D0
	private void ᜀ(XmlReader A_0, TableCell A_1)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			int num4;
			for (;;)
			{
				string attribute = A_0.GetAttribute(ClipboardData.b("հੲմቶ", num), ClipboardData.b("ᥰݲŴݶ䍸呺剼౾\ue280\ueb82\ue084\uea86\ue888\uf88aꎌ\ue08e\ue190\uf692ﮔ\uef96\uf498\uf79aﮜ\uf09e펠캢쒤펦\udaa8薪슬\uddae횰鲲슴\ud8b6쮸\udfba춼춾껀ꃂꃄ듆뫈ꋊꏌ꣎볐뿒䀹\ue5d6\ue9d8\uebda\uebdc\uf0de賠苢賤触", num));
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (attribute == ClipboardData.b("Ű\u1072Ŵ", num))
						{
							num2 = 6;
							continue;
						}
						float num3 = (float)num4 / 20f;
						num2 = 9;
						continue;
					}
					case 1:
					{
						string attribute2 = A_0.GetAttribute(ClipboardData.b("\u0670", num), ClipboardData.b("ᥰݲŴݶ䍸呺剼౾\ue280\ueb82\ue084\uea86\ue888\uf88aꎌ\ue08e\ue190\uf692ﮔ\uef96\uf498\uf79aﮜ\uf09e펠캢쒤펦\udaa8薪슬\uddae횰鲲슴\ud8b6쮸\udfba춼춾껀ꃂꃄ듆뫈ꋊꏌ꣎볐뿒䀹\ue5d6\ue9d8\uebda\uebdc\uf0de賠苢賤触", num));
						num4 = int.Parse(attribute2, NumberStyles.Integer, CultureInfo.InvariantCulture);
						num2 = 0;
						continue;
					}
					case 2:
						goto IL_0118;
					case 3:
						return;
					case 4:
					{
						string text;
						if ((text = attribute) != null)
						{
							goto IL_00F2;
						}
						return;
					}
					case 5:
					{
						float num3;
						A_1.TrackCellFormat.CellWidth = num3;
						num2 = 2;
						continue;
					}
					case 6:
						goto IL_020E;
					case 7:
						if (attribute != null)
						{
							num2 = 4;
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
							num2 = 3;
							continue;
						}
						break;
					case 8:
						num2 = 10;
						continue;
					case 9:
					{
						if (this.ᜈ)
						{
							num2 = 5;
							continue;
						}
						float num3;
						A_1.CellFormat.CellWidth = num3;
						num2 = 12;
						continue;
					}
					case 10:
					{
						string text;
						if (!(text == ClipboardData.b("ၰٲŴᡶ", num)))
						{
							num2 = 11;
							continue;
						}
						goto IL_00C3;
					}
					case 11:
						if (true)
						{
						}
						num2 = 1;
						continue;
					case 12:
						goto IL_016B;
					}
					break;
					IL_00F2:
					num2 = 8;
				}
			}
			return;
			IL_00C3:
			A_1.CellFormat.IsAutoResized = true;
			this.ᜀ(A_1, this.ᜣ);
			return;
			IL_0118:
			IL_016B:
			goto IL_0221;
			IL_020E:
			A_1.Scaling = (float)num4 / 50f;
			A_1.WidthType = FtsWidth.Percentage;
			return;
			IL_0221:
			A_1.WidthType = FtsWidth.Point;
			return;
		}
		}
	}

	// Token: 0x06001E97 RID: 7831 RVA: 0x001EA608 File Offset: 0x001E9608
	private void ᜁ(TableCell A_0)
	{
		int num = 3;
		float num2;
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 0:
			{
				if (A_0.OwnerRow.OwnerTable == null)
				{
					num = 1;
					continue;
				}
				List<float> list = A_0.OwnerRow.OwnerTable.TableGrid;
				num2 = list[list.Count - 1];
				num2 = num2 * A_0.OwnerRow.OwnerTable.DocxTableFormat.Format.Scaling / 100f;
				num = 4;
				continue;
			}
			case 1:
				goto IL_00F2;
			case 2:
				goto IL_00CC;
			case 4:
				if (this.ᜈ)
				{
					num = 2;
					continue;
				}
				goto IL_010E;
			case 5:
				goto IL_00CF;
			}
			if (A_0.OwnerRow == null)
			{
				return;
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
				num = 5;
				continue;
			}
			IL_00CF:
			num = 0;
		}
		IL_00CC:
		A_0.TrackCellFormat.CellWidth = num2 * A_0.Scaling / 100f;
		return;
		IL_00F2:
		return;
		IL_010E:
		A_0.CellFormat.CellWidth = num2 * A_0.Scaling / 100f;
	}

	// Token: 0x06001E98 RID: 7832 RVA: 0x001EA73C File Offset: 0x001E973C
	private void ᜀ(TableCell A_0, int A_1)
	{
		int num = 11;
		float num2;
		for (;;)
		{
			float width;
			switch (num)
			{
			case 0:
				num = 7;
				continue;
			case 1:
			{
				List<float> list;
				if (list.Count == 0)
				{
					goto IL_01CF;
				}
				num = 3;
				continue;
			}
			case 2:
				goto IL_0122;
			case 3:
			{
				List<float> list;
				if (A_1 + 1 < list.Count)
				{
					num = 8;
					continue;
				}
				return;
			}
			case 4:
			{
				if (true)
				{
				}
				List<float> list;
				if (list != null)
				{
					num = 5;
					continue;
				}
				goto IL_0122;
			}
			case 5:
				num = 1;
				continue;
			case 6:
				if (this.ᜈ)
				{
					num = 13;
					continue;
				}
				goto IL_01DF;
			case 7:
				if (A_0.OwnerRow.OwnerTable != null)
				{
					List<float> list = A_0.OwnerRow.OwnerTable.TableGrid;
					num2 = 0f;
					num = 4;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01CF;
				default:
					if (false)
					{
					}
					num = 10;
					continue;
				}
				break;
			case 8:
			{
				List<float> list;
				num2 = list[A_1 + 1] - list[A_1];
				num = 12;
				continue;
			}
			case 9:
				num2 = width / (float)A_0.OwnerRow.Cells.Count;
				num = 15;
				continue;
			case 10:
				goto IL_010C;
			case 12:
				goto IL_00AA;
			case 13:
				goto IL_00CB;
			case 14:
				if (width != 0f)
				{
					num = 9;
					continue;
				}
				goto IL_00AA;
			case 15:
				goto IL_00AA;
			}
			if (A_0.OwnerRow != null)
			{
				num = 0;
				continue;
			}
			break;
			IL_00AA:
			num = 6;
			continue;
			IL_0122:
			width = A_0.OwnerRow.OwnerTable.Width;
			num = 14;
			continue;
			IL_01CF:
			num = 2;
		}
		return;
		IL_00CB:
		A_0.TrackCellFormat.CellWidth = num2 / 20f;
		return;
		IL_010C:
		return;
		IL_01DF:
		A_0.CellFormat.CellWidth = num2 / 20f;
	}

	// Token: 0x06001E99 RID: 7833 RVA: 0x001EA93C File Offset: 0x001E993C
	private void ᜀ(TableCell A_0, int A_1, int A_2)
	{
		int num = 9;
		float num2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.ᜈ)
				{
					num = 12;
					continue;
				}
				goto IL_0173;
			case 1:
			{
				List<float> list;
				if (A_1 + A_2 < list.Count)
				{
					num = 11;
					continue;
				}
				return;
			}
			case 2:
			{
				if (A_0.OwnerRow.OwnerTable == null)
				{
					goto IL_00E4;
				}
				List<float> list = A_0.OwnerRow.OwnerTable.TableGrid;
				num = 5;
				continue;
			}
			case 3:
				goto IL_007A;
			case 4:
				num = 0;
				continue;
			case 5:
			{
				List<float> list;
				if (list != null)
				{
					num = 8;
					continue;
				}
				return;
			}
			case 6:
				num = 2;
				continue;
			case 7:
			{
				List<float> list;
				if (list.Count == 0)
				{
					num = 10;
					continue;
				}
				num2 = 0f;
				num = 1;
				continue;
			}
			case 8:
				num = 7;
				continue;
			case 10:
				return;
			case 11:
			{
				List<float> list;
				num2 = list[A_1 + A_2] - list[A_1];
				num = 4;
				continue;
			}
			case 12:
				goto IL_00CA;
			}
			if (A_0.OwnerRow != null)
			{
				num = 6;
				continue;
			}
			goto IL_007A;
			IL_00E4:
			num = 3;
			continue;
			IL_007A:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00E4;
			}
			goto Block_3;
		}
		return;
		Block_3:
		if (false)
		{
		}
		if (true)
		{
		}
		return;
		IL_00CA:
		A_0.TrackCellFormat.CellWidth = num2 / 20f;
		return;
		IL_0173:
		A_0.CellFormat.CellWidth = num2 / 20f;
	}

	// Token: 0x06001E9A RID: 7834 RVA: 0x001EAAD0 File Offset: 0x001E9AD0
	private void ᜁ(XmlReader A_0, TableRow A_1)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 31;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_0.IsEmptyElement)
					{
						num2 = 7;
						continue;
					}
					num2 = 42;
					continue;
				case 1:
					goto IL_0555;
				case 2:
				{
					float num3;
					if (num3 != 3.4028235E+38f)
					{
						num2 = 27;
						continue;
					}
					goto IL_0555;
				}
				case 3:
					goto IL_0555;
				case 4:
					goto IL_0555;
				case 5:
					goto IL_0555;
				case 6:
					goto IL_05E3;
				case 7:
					return;
				case 8:
					goto IL_0555;
				case 9:
					num2 = 19;
					continue;
				case 10:
					goto IL_0162;
				case 11:
					num2 = 22;
					continue;
				case 12:
					num2 = 52;
					continue;
				case 13:
				{
					string attribute;
					if (!(attribute == ClipboardData.b("ᥨࡪᥬ", num)))
					{
						num2 = 53;
						continue;
					}
					RowFormat rowFormat;
					rowFormat.GridBeforeWidth.ᜀ(int.Parse(A_0.GetAttribute(ClipboardData.b("Ṩ", num), ClipboardData.b("ŨὪᥬὮ䭰屲婴Ѷ\u1a78፺\u187cቾ\ue080\uf082ꮄ\ue886麗\uee8a\ue38c\uf78eﲐﾒ\uf394\uf896\ueb98\uf69aﲜ\ueb9e튠趢쪤햦캨蒪\udaac삮쎰ힲ어얶횸\ud8ba\ud8bc첾닀ꫂꯄꃆ\ua4c8ꟊ\ue2cc\ufdce\ue1d0\ue3d2\ue3d4\uf8d6듘뫚드뇞", num))));
					rowFormat.GridBeforeWidth.ᜀ(FtsWidth.Percentage);
					num2 = 54;
					continue;
				}
				case 14:
					spr᧓.ᝎ = new Dictionary<string, int>(11)
					{
						{
							ClipboardData.b("ᵨᥪ╬੮ᡰᑲᵴͶ", num),
							0
						},
						{
							ClipboardData.b("ᵨ४ŬⱮᑰὲᥴ⑶ॸ\u1a7aṼᙾ\uef80\ue482", num),
							1
						},
						{
							ClipboardData.b("ᵨ४Ŭ❮ᑰቲᅴቶ\u0b78", num),
							2
						},
						{
							ClipboardData.b("൨\u0e6aŬ", num),
							3
						},
						{
							ClipboardData.b("hժṬ", num),
							4
						},
						{
							ClipboardData.b("੨੪\u036c\u1b6e≰ͲᥴṶ൸", num),
							5
						},
						{
							ClipboardData.b("੨ժ୬㱮հੲᥴቶ", num),
							6
						},
						{
							ClipboardData.b("\u0e68ᥪѬ୮㍰ᙲ፴ᡶ\u0b78Ṻ", num),
							7
						},
						{
							ClipboardData.b("\u0e68ᥪѬ୮ばᕲŴቶ\u0b78", num),
							8
						},
						{
							ClipboardData.b("Ṩ⥪\u086c८ṰŲ\u1074", num),
							9
						},
						{
							ClipboardData.b("Ṩ⩪୬\u1b6eᑰŲ", num),
							10
						}
					};
					num2 = 6;
					continue;
				case 15:
				{
					string attribute;
					if ((attribute = A_0.GetAttribute(ClipboardData.b("ᵨቪᵬ੮", num), ClipboardData.b("ŨὪᥬὮ䭰屲婴Ѷ\u1a78፺\u187cቾ\ue080\uf082ꮄ\ue886麗\uee8a\ue38c\uf78eﲐﾒ\uf394\uf896\ueb98\uf69aﲜ\ueb9e튠趢쪤햦캨蒪\udaac삮쎰ힲ어얶횸\ud8ba\ud8bc첾닀ꫂꯄꃆ\ua4c8ꟊ\ue2cc\ufdce\ue1d0\ue3d2\ue3d4\uf8d6듘뫚드뇞", num))) != null)
					{
						num2 = 49;
						continue;
					}
					goto IL_0555;
				}
				case 16:
					goto IL_0555;
				case 17:
				{
					string attribute2;
					if ((attribute2 = A_0.GetAttribute(ClipboardData.b("ᵨቪᵬ੮", num), ClipboardData.b("ŨὪᥬὮ䭰屲婴Ѷ\u1a78፺\u187cቾ\ue080\uf082ꮄ\ue886麗\uee8a\ue38c\uf78eﲐﾒ\uf394\uf896\ueb98\uf69aﲜ\ueb9e튠趢쪤햦캨蒪\udaac삮쎰ힲ어얶횸\ud8ba\ud8bc첾닀ꫂꯄꃆ\ua4c8ꟊ\ue2cc\ufdce\ue1d0\ue3d2\ue3d4\uf8d6듘뫚드뇞", num))) != null)
					{
						num2 = 11;
						continue;
					}
					goto IL_0555;
				}
				case 18:
				{
					string attribute;
					if (!(attribute == ClipboardData.b("൨፪౬", num)))
					{
						num2 = 24;
						continue;
					}
					RowFormat rowFormat;
					rowFormat.GridBeforeWidth.ᜀ(FtsWidth.Point);
					rowFormat.GridBeforeWidth.ᜀ(int.Parse(A_0.GetAttribute(ClipboardData.b("Ṩ", num), ClipboardData.b("ŨὪᥬὮ䭰屲婴Ѷ\u1a78፺\u187cቾ\ue080\uf082ꮄ\ue886麗\uee8a\ue38c\uf78eﲐﾒ\uf394\uf896\ueb98\uf69aﲜ\ueb9e튠趢쪤햦캨蒪\udaac삮쎰ힲ어얶횸\ud8ba\ud8bc첾닀ꫂꯄꃆ\ua4c8ꟊ\ue2cc\ufdce\ue1d0\ue3d2\ue3d4\uf8d6듘뫚드뇞", num))));
					num2 = 36;
					continue;
				}
				case 19:
				{
					int num4;
					switch (num4)
					{
					case 0:
						this.ᜀ(A_0, A_1);
						num2 = 43;
						continue;
					case 1:
					{
						float num3 = this.ᜀ(A_0, ClipboardData.b("Ṩ", num), ClipboardData.b("ŨὪᥬὮ䭰屲婴Ѷ\u1a78፺\u187cቾ\ue080\uf082ꮄ\ue886麗\uee8a\ue38c\uf78eﲐﾒ\uf394\uf896\ueb98\uf69aﲜ\ueb9e튠趢쪤햦캨蒪\udaac삮쎰ힲ어얶횸\ud8ba\ud8bc첾닀ꫂꯄꃆ\ua4c8ꟊ\ue2cc\ufdce\ue1d0\ue3d2\ue3d4\uf8d6듘뫚드뇞", num));
						num2 = 2;
						continue;
					}
					case 2:
						A_1.IsHeader = true;
						num2 = 30;
						continue;
					case 3:
						goto IL_0589;
					case 4:
						A_1.IsInsertRevision = true;
						num2 = 4;
						continue;
					case 5:
					{
						RowFormat rowFormat;
						rowFormat.IsBreakAcrossPages = false;
						num2 = 3;
						continue;
					}
					case 6:
						goto IL_0555;
					case 7:
					{
						RowFormat rowFormat;
						rowFormat.GridBefore = Convert.ToInt32(this.ᜁ(A_0, ClipboardData.b("Ὠ੪Ŭ", num), ClipboardData.b("ŨὪᥬὮ䭰屲婴Ѷ\u1a78፺\u187cቾ\ue080\uf082ꮄ\ue886麗\uee8a\ue38c\uf78eﲐﾒ\uf394\uf896\ueb98\uf69aﲜ\ueb9e튠趢쪤햦캨蒪\udaac삮쎰ힲ어얶횸\ud8ba\ud8bc첾닀ꫂꯄꃆ\ua4c8ꟊ\ue2cc\ufdce\ue1d0\ue3d2\ue3d4\uf8d6듘뫚드뇞", num)));
						num2 = 1;
						continue;
					}
					case 8:
					{
						RowFormat rowFormat;
						rowFormat.GridAfter = Convert.ToInt32(this.ᜁ(A_0, ClipboardData.b("Ὠ੪Ŭ", num), ClipboardData.b("ŨὪᥬὮ䭰屲婴Ѷ\u1a78፺\u187cቾ\ue080\uf082ꮄ\ue886麗\uee8a\ue38c\uf78eﲐﾒ\uf394\uf896\ueb98\uf69aﲜ\ueb9e튠趢쪤햦캨蒪\udaac삮쎰ힲ어얶횸\ud8ba\ud8bc첾닀ꫂꯄꃆ\ua4c8ꟊ\ue2cc\ufdce\ue1d0\ue3d2\ue3d4\uf8d6듘뫚드뇞", num)));
						num2 = 8;
						continue;
					}
					case 9:
						num2 = 15;
						continue;
					case 10:
						num2 = 17;
						continue;
					default:
						num2 = 41;
						continue;
					}
					break;
				}
				case 20:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 12;
						continue;
					}
					goto IL_07A8;
				}
				case 21:
					goto IL_0555;
				case 22:
				{
					string attribute2;
					if (!(attribute2 == ClipboardData.b("ᥨࡪᥬ", num)))
					{
						num2 = 32;
						continue;
					}
					RowFormat rowFormat;
					rowFormat.GridAfterWidth.ᜀ(int.Parse(A_0.GetAttribute(ClipboardData.b("Ṩ", num), ClipboardData.b("ŨὪᥬὮ䭰屲婴Ѷ\u1a78፺\u187cቾ\ue080\uf082ꮄ\ue886麗\uee8a\ue38c\uf78eﲐﾒ\uf394\uf896\ueb98\uf69aﲜ\ueb9e튠趢쪤햦캨蒪\udaac삮쎰ힲ어얶횸\ud8ba\ud8bc첾닀ꫂꯄꃆ\ua4c8ꟊ\ue2cc\ufdce\ue1d0\ue3d2\ue3d4\uf8d6듘뫚드뇞", num))));
					rowFormat.GridAfterWidth.ᜀ(FtsWidth.Percentage);
					num2 = 25;
					continue;
				}
				case 23:
					num2 = 21;
					continue;
				case 24:
					num2 = 5;
					continue;
				case 25:
					goto IL_0555;
				case 26:
					if (A_0.LocalName != string.Empty)
					{
						num2 = 47;
						continue;
					}
					goto IL_0555;
				case 27:
				{
					float num3;
					RowFormat rowFormat;
					rowFormat.CellSpacing = num3;
					num2 = 44;
					continue;
				}
				case 28:
				{
					bool flag;
					if (!flag)
					{
						num2 = 37;
						continue;
					}
					goto IL_0852;
				}
				case 29:
				{
					string attribute2;
					if (!(attribute2 == ClipboardData.b("൨፪౬", num)))
					{
						num2 = 23;
						continue;
					}
					RowFormat rowFormat;
					rowFormat.GridAfterWidth.ᜀ(FtsWidth.Point);
					rowFormat.GridAfterWidth.ᜀ(int.Parse(A_0.GetAttribute(ClipboardData.b("Ṩ", num), ClipboardData.b("ŨὪᥬὮ䭰屲婴Ѷ\u1a78፺\u187cቾ\ue080\uf082ꮄ\ue886麗\uee8a\ue38c\uf78eﲐﾒ\uf394\uf896\ueb98\uf69aﲜ\ueb9e튠趢쪤햦캨蒪\udaac삮쎰ힲ어얶횸\ud8ba\ud8bc첾닀ꫂꯄꃆ\ua4c8ꟊ\ue2cc\ufdce\ue1d0\ue3d2\ue3d4\uf8d6듘뫚드뇞", num))));
					num2 = 16;
					continue;
				}
				case 30:
					goto IL_0555;
				case 31:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0589;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 32:
					num2 = 29;
					continue;
				case 33:
					goto IL_0852;
				case 34:
					goto IL_07A8;
				case 35:
					goto IL_0555;
				case 36:
					goto IL_0555;
				case 37:
					A_0.Read();
					num2 = 56;
					continue;
				case 38:
					goto IL_0482;
				case 39:
					goto IL_0852;
				case 40:
					goto IL_0555;
				case 41:
					num2 = 34;
					continue;
				case 42:
				{
					if (A_1 == null)
					{
						num2 = 45;
						continue;
					}
					bool flag = false;
					A_0.Read();
					this.ᜀ(A_0);
					RowFormat rowFormat = A_1.RowFormat;
					num2 = 39;
					continue;
				}
				case 43:
					goto IL_0555;
				case 44:
					goto IL_0555;
				case 45:
					goto IL_084C;
				case 46:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 57;
						continue;
					}
					A_0.Read();
					num2 = 33;
					continue;
				case 47:
				{
					RowFormat rowFormat;
					rowFormat.XmlProps2010.Add(this.ᜢ(A_0));
					bool flag = true;
					num2 = 40;
					continue;
				}
				case 48:
				{
					if (!(A_0.LocalName != ClipboardData.b("ᵨᥪ㵬ᵮ", num)))
					{
						num2 = 38;
						continue;
					}
					bool flag = false;
					num2 = 46;
					continue;
				}
				case 49:
					num2 = 13;
					continue;
				case 50:
				{
					int num4;
					string localName;
					if (spr᧓.ᝎ.TryGetValue(localName, out num4))
					{
						num2 = 9;
						continue;
					}
					goto IL_07A8;
				}
				case 51:
					if (A_0.NodeType != XmlNodeType.EndElement)
					{
						num2 = 55;
						continue;
					}
					return;
				case 52:
					if (spr᧓.ᝎ == null)
					{
						num2 = 14;
						continue;
					}
					goto IL_05E3;
				case 53:
					num2 = 18;
					continue;
				case 54:
					goto IL_0555;
				case 55:
					num2 = 48;
					continue;
				case 56:
					goto IL_0852;
				case 57:
					num2 = 20;
					continue;
				}
				if (true)
				{
				}
				if (A_0.LocalName != ClipboardData.b("ᵨᥪ㵬ᵮ", num))
				{
					num2 = 10;
					continue;
				}
				num2 = 0;
				continue;
				IL_0555:
				num2 = 28;
				continue;
				IL_0589:
				A_1.IsDeleteRevision = true;
				num2 = 35;
				continue;
				IL_05E3:
				num2 = 50;
				continue;
				IL_07A8:
				num2 = 26;
				continue;
				IL_0852:
				num2 = 51;
			}
			IL_0162:
			throw new XmlException(ClipboardData.b("ᵨ੪ཬ\u036eᑰ卲ݴᡶ\u0e78孺\u187c\u137e\ue480\uee82\ue084\ue986ﶈ", num));
			IL_0482:
			return;
			IL_084C:
			throw new ArgumentException(ClipboardData.b("ᵨ੪ཬ\u036eᑰ卲ݴᡶ\u0e78", num));
		}
		}
	}

	// Token: 0x06001E9B RID: 7835 RVA: 0x001EB42C File Offset: 0x001EA42C
	private string ᜁ(XmlReader A_0, string A_1, string A_2)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_007B;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007D;
				default:
					if (false)
					{
					}
					if (A_2 == null)
					{
						if (true)
						{
						}
						num = 0;
						continue;
					}
					goto IL_007F;
				}
				break;
			case 2:
				goto IL_0030;
			}
			if (A_0.AttributeCount == 0)
			{
				num = 2;
			}
			else
			{
				num = 1;
			}
		}
		IL_0030:
		goto IL_007D;
		IL_007B:
		return A_0.GetAttribute(A_1);
		IL_007D:
		return null;
		IL_007F:
		return A_0.GetAttribute(A_1, A_2);
	}

	// Token: 0x06001E9C RID: 7836 RVA: 0x001EB4C0 File Offset: 0x001EA4C0
	private void ᜀ(XmlReader A_0, TableRow A_1)
	{
		int num = 11;
		for (;;)
		{
			float num2 = this.ᜀ(A_0, ClipboardData.b("ݰቲᥴ", num), ClipboardData.b("ᥰݲŴݶ䍸呺剼౾\ue280\ueb82\ue084\uea86\ue888\uf88aꎌ\ue08e\ue190\uf692ﮔ\uef96\uf498\uf79aﮜ\uf09e펠캢쒤펦\udaa8薪슬\uddae횰鲲슴\ud8b6쮸\udfba춼춾껀ꃂꃄ듆뫈ꋊꏌ꣎볐뿒䀹\ue5d6\ue9d8\uebda\uebdc\uf0de賠苢賤触", num));
			int num3 = 2;
			for (;;)
			{
				string attribute;
				switch (num3)
				{
				case 0:
					num3 = 7;
					continue;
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
						if (true)
						{
						}
						A_1.Height = num2;
						num3 = 5;
						continue;
					}
					break;
				case 2:
					if (num2 != 3.4028235E+38f)
					{
						num3 = 1;
						continue;
					}
					goto IL_00A7;
				case 3:
					if (attribute != null)
					{
						num3 = 0;
						continue;
					}
					return;
				case 4:
					A_1.HeightType = TableRowHeightType.Exactly;
					num3 = 6;
					continue;
				case 5:
					goto IL_00A7;
				case 6:
					return;
				case 7:
					if (attribute == ClipboardData.b("ᑰ୲ᑴᑶ൸", num))
					{
						num3 = 4;
						continue;
					}
					return;
				}
				break;
				IL_00A7:
				attribute = A_0.GetAttribute(ClipboardData.b("ᥰⅲt᭶ᱸ", num), ClipboardData.b("ᥰݲŴݶ䍸呺剼౾\ue280\ueb82\ue084\uea86\ue888\uf88aꎌ\ue08e\ue190\uf692ﮔ\uef96\uf498\uf79aﮜ\uf09e펠캢쒤펦\udaa8薪슬\uddae횰鲲슴\ud8b6쮸\udfba춼춾껀ꃂꃄ듆뫈ꋊꏌ꣎볐뿒䀹\ue5d6\ue9d8\uebda\uebdc\uf0de賠苢賤触", num));
				num3 = 3;
			}
		}
	}

	// Token: 0x06001E9D RID: 7837 RVA: 0x001EB600 File Offset: 0x001EA600
	private void ᜀ(TableRow A_0, Table A_1)
	{
		int num = 4;
		for (;;)
		{
			Borders borders;
			Borders borders2;
			switch (num)
			{
			case 0:
				if (borders.Bottom.BorderType == BorderStyle.None)
				{
					num = 15;
					continue;
				}
				goto IL_0262;
			case 1:
				if (A_1.DocxTableFormat.StyleName.Length == 0)
				{
					num = 16;
					continue;
				}
				return;
			case 2:
				return;
			case 3:
				goto IL_0262;
			case 5:
				if (borders.Top.BorderType == BorderStyle.None)
				{
					num = 10;
					continue;
				}
				goto IL_0187;
			case 6:
				goto IL_0237;
			case 7:
				goto IL_0187;
			case 8:
				if (borders.Horizontal.BorderType == BorderStyle.None)
				{
					num = 11;
					continue;
				}
				goto IL_020C;
			case 9:
				num = 1;
				continue;
			case 10:
				borders2.Top.HasNoneStyle = true;
				num = 7;
				continue;
			case 11:
				borders2.Horizontal.HasNoneStyle = true;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01E3;
				default:
					if (false)
					{
					}
					num = 13;
					continue;
				}
				break;
			case 12:
				if (borders.Left.BorderType == BorderStyle.None)
				{
					num = 23;
					continue;
				}
				goto IL_01CB;
			case 13:
				goto IL_020C;
			case 14:
				if (borders.Vertical.BorderType == BorderStyle.None)
				{
					num = 19;
					continue;
				}
				return;
			case 15:
				if (true)
				{
				}
				borders2.Bottom.HasNoneStyle = true;
				num = 3;
				continue;
			case 16:
				goto IL_00C5;
			case 17:
				A_0.RowFormat.ImportContainer(A_1.DocxTableFormat.Format);
				A_0.RowFormat.Scaling = A_1.DocxTableFormat.Format.Scaling;
				A_0.RowFormat.LayoutType = A_1.DocxTableFormat.Format.LayoutType;
				num = 20;
				continue;
			case 18:
				if (borders.Right.BorderType == BorderStyle.None)
				{
					goto IL_01E3;
				}
				goto IL_0237;
			case 19:
				borders2.Vertical.HasNoneStyle = true;
				num = 2;
				continue;
			case 20:
				if (A_1.DocxTableFormat.StyleName != null)
				{
					num = 9;
					continue;
				}
				goto IL_00C5;
			case 21:
				goto IL_01CB;
			case 22:
				borders2.Right.HasNoneStyle = true;
				num = 6;
				continue;
			case 23:
				borders2.Left.HasNoneStyle = true;
				num = 21;
				continue;
			}
			if (A_1.DocxTableFormat.HasFormat)
			{
				num = 17;
				continue;
			}
			break;
			IL_00C5:
			borders = A_1.DocxTableFormat.Format.Borders;
			borders2 = A_0.RowFormat.Borders;
			num = 0;
			continue;
			IL_0187:
			num = 8;
			continue;
			IL_01CB:
			num = 18;
			continue;
			IL_01E3:
			num = 22;
			continue;
			IL_020C:
			num = 14;
			continue;
			IL_0237:
			num = 5;
			continue;
			IL_0262:
			num = 12;
		}
	}

	// Token: 0x06001E9E RID: 7838 RVA: 0x001EB92C File Offset: 0x001EA92C
	private void ᜀ(XmlTableFormat A_0)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_0.Format.Borders.IsDefault)
				{
					num = 2;
					continue;
				}
				return;
			case 1:
				goto IL_005E;
			case 2:
				A_0.Format.Borders.BorderType = BorderStyle.None;
				num = 1;
				continue;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00A2;
				}
				break;
			}
			if (!string.IsNullOrEmpty(A_0.StyleName))
			{
				num = 4;
			}
			else
			{
				if (true)
				{
				}
				num = 0;
			}
		}
		IL_005E:
		return;
		IL_00A2:
		if (false)
		{
		}
	}

	// Token: 0x06001E9F RID: 7839 RVA: 0x001EB9E4 File Offset: 0x001EA9E4
	private void ᜎ(XmlReader A_0, IDocumentObject A_1)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 45;
			for (;;)
			{
				string localName;
				bool flag;
				Table table;
				RowFormat rowFormat;
				switch (num2)
				{
				case 0:
					if (A_0.LocalName != localName)
					{
						if (true)
						{
						}
						flag = false;
						num2 = 48;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0253;
					default:
						if (false)
						{
						}
						num2 = 13;
						continue;
					}
					break;
				case 1:
					if (A_1 is TableRow)
					{
						num2 = 8;
						continue;
					}
					goto IL_08FE;
				case 2:
					goto IL_0511;
				case 3:
				{
					string localName2;
					if ((localName2 = A_0.LocalName) != null)
					{
						num2 = 37;
						continue;
					}
					goto IL_0534;
				}
				case 4:
					goto IL_0511;
				case 5:
					if (A_0.LocalName != string.Empty)
					{
						num2 = 43;
						continue;
					}
					goto IL_0511;
				case 6:
					goto IL_0534;
				case 7:
					if (!flag)
					{
						num2 = 47;
						continue;
					}
					goto IL_08FE;
				case 8:
					table = (A_1 as TableRow).OwnerTable;
					num2 = 52;
					continue;
				case 9:
					return;
				case 10:
					goto IL_0511;
				case 11:
				{
					string attribute;
					if (attribute == ClipboardData.b("\u1775൷\u0e79፻", num))
					{
						num2 = 17;
						continue;
					}
					num2 = 16;
					continue;
				}
				case 12:
					num2 = 0;
					continue;
				case 13:
					return;
				case 14:
					goto IL_02A2;
				case 15:
					goto IL_0511;
				case 16:
				{
					string attribute;
					if (attribute == ClipboardData.b("ٵ᭷\u0e79", num))
					{
						num2 = 54;
						continue;
					}
					num2 = 57;
					continue;
				}
				case 17:
					rowFormat.IsAutoResized = true;
					table.PreferredTableWidth.ᜀ(FtsWidth.Auto);
					table.PreferredTableWidth.ᜀ(0);
					num2 = 50;
					continue;
				case 18:
					goto IL_0511;
				case 19:
					goto IL_02A2;
				case 20:
					goto IL_0511;
				case 21:
					goto IL_0511;
				case 22:
					goto IL_08FE;
				case 23:
					num2 = 33;
					continue;
				case 24:
					goto IL_08FE;
				case 25:
					if (!(A_1 is TableRow))
					{
						num2 = 23;
						continue;
					}
					goto IL_0511;
				case 26:
				{
					float num3;
					if (num3 != 3.4028235E+38f)
					{
						num2 = 38;
						continue;
					}
					goto IL_0511;
				}
				case 27:
					num2 = 3;
					continue;
				case 28:
					goto IL_0511;
				case 29:
					spr᧓.ᝏ = new Dictionary<string, int>(17)
					{
						{
							ClipboardData.b("ɵ\u1a77ᙹ⽻\u0a7d勵\uee81\ue183", num),
							0
						},
						{
							ClipboardData.b("ɵ\u1a77ᙹ⭻", num),
							1
						},
						{
							ClipboardData.b("ɵ\u1a77ᙹ㹻ᅽ\uf27f\ue681\ue183\uf485ﮇ", num),
							2
						},
						{
							ClipboardData.b("ɵ\u1a77ᙹ㽻᭽\uec7f\uee81힃\uf685\ue987\ue989\ue58b\ue08d\uf78f", num),
							3
						},
						{
							ClipboardData.b("ᱵ᭷", num),
							4
						},
						{
							ClipboardData.b("ɵ\u1a77ᙹ㽻᭽\uec7f\uee81즃\ue785慎", num),
							5
						},
						{
							ClipboardData.b("ɵ\u1a77ᙹ㕻ၽ\ue47f", num),
							6
						},
						{
							ClipboardData.b("ɵ\u1a77ᙹほώ勵\ued81\uf183\uf285", num),
							7
						},
						{
							ClipboardData.b("ɵ\u1a77ᙹⱻ౽썿\uea81\ue583\ue885\uef87\uef89", num),
							8
						},
						{
							ClipboardData.b("ɵ\u1a77ᙹⱻ౽앿嬨잃\uee85\ue987\ue489\ueb8b\ueb8d", num),
							9
						},
						{
							ClipboardData.b("ትᵷᙹ", num),
							10
						},
						{
							ClipboardData.b("ήᙷॹ", num),
							11
						},
						{
							ClipboardData.b("ɵ\u1a77ᙹ౻\u2e7d\uf27f", num),
							12
						},
						{
							ClipboardData.b("յၷṹ", num),
							13
						},
						{
							ClipboardData.b("ɵ\u1a77ᙹほᅽ\uef7f\ue981", num),
							14
						},
						{
							ClipboardData.b("ɵ\u1a77ᙹ㽻ώ\uf07f\uf681\ued83\ue985\ue687", num),
							15
						},
						{
							ClipboardData.b("ɵ\u1a77ᙹ㡻᭽\uf37f\ue181\uf683\uef85\uf887ﺉ\ue58b\ue18dﺏ", num),
							16
						}
					};
					num2 = 34;
					continue;
				case 30:
					goto IL_0511;
				case 31:
				{
					int num4;
					switch (num4)
					{
					case 0:
						this.ᜀ(A_0, table);
						num2 = 55;
						continue;
					case 1:
					{
						string attribute = A_0.GetAttribute(ClipboardData.b("ɵŷ\u0a79\u197b", num), ClipboardData.b("ṵ౷\u0e79౻䑽꽿궁\uf783\ue585\ue087\uef89\ue18b\uef8d\ue38f벑ﮓ\ue695ﶗ\uf499\ue49b\uf39d첟쒡쮣풥얧쮩\ud8ab\uddad麯\uddb1욳통鞷춹펻첽꒿닁뛃꧅ꯇ꿉뿋뷍맏병돓믕듗\uf5d9\ueedb\ueedd탟퓡쯣该觧菩苫", num));
						num2 = 11;
						continue;
					}
					case 2:
						this.ᜂ(A_0, A_1);
						num2 = 59;
						continue;
					case 3:
					{
						float num3 = this.ᜀ(A_0, ClipboardData.b("ŵ", num), ClipboardData.b("ṵ౷\u0e79౻䑽꽿궁\uf783\ue585\ue087\uef89\ue18b\uef8d\ue38f벑ﮓ\ue695ﶗ\uf499\ue49b\uf39d첟쒡쮣풥얧쮩\ud8ab\uddad麯\uddb1욳통鞷춹펻첽꒿닁뛃꧅ꯇ꿉뿋뷍맏병돓믕듗\uf5d9\ueedb\ueedd탟퓡쯣该觧菩苫", num));
						num2 = 26;
						continue;
					}
					case 4:
						rowFormat.HorizontalAlignment = this.\u171D(A_0);
						num2 = 20;
						continue;
					case 5:
						this.ᜍ(A_0, A_1);
						num2 = 30;
						continue;
					case 6:
					{
						string attribute2 = A_0.GetAttribute(ClipboardData.b("ŵ", num), ClipboardData.b("ṵ౷\u0e79౻䑽꽿궁\uf783\ue585\ue087\uef89\ue18b\uef8d\ue38f벑ﮓ\ue695ﶗ\uf499\ue49b\uf39d첟쒡쮣풥얧쮩\ud8ab\uddad麯\uddb1욳통鞷춹펻첽꒿닁뛃꧅ꯇ꿉뿋뷍맏병돓믕듗\uf5d9\ueedb\ueedd탟퓡쯣该觧菩苫", num));
						rowFormat.RowIndent = float.Parse(attribute2, NumberStyles.Float, CultureInfo.InvariantCulture) / 20f;
						num2 = 4;
						continue;
					}
					case 7:
						this.ᜀ(A_0, rowFormat);
						num2 = 10;
						continue;
					case 8:
					case 9:
						this.ᜉ = true;
						A_0.Read();
						this.ᜀ(A_0);
						this.ᜎ(A_0, table);
						this.ᜉ = false;
						num2 = 21;
						continue;
					case 10:
						table.SetDeleteRev(true);
						num2 = 40;
						continue;
					case 11:
						table.SetInsertRev(true);
						num2 = 2;
						continue;
					case 12:
						this.ᜁ(A_0, table);
						num2 = 18;
						continue;
					case 13:
						this.ᜁ(A_0, rowFormat);
						num2 = 15;
						continue;
					case 14:
						this.ᜂ(A_0, table);
						num2 = 49;
						continue;
					case 15:
						this.ᜄ(A_0, table);
						num2 = 58;
						continue;
					case 16:
						this.ᜃ(A_0, table);
						num2 = 28;
						continue;
					default:
						num2 = 46;
						continue;
					}
					break;
				}
				case 32:
					goto IL_0511;
				case 33:
					if (this.ᜉ)
					{
						num2 = 42;
						continue;
					}
					table.DocxTableFormat.NodeArray2010.Add(this.ᜢ(A_0));
					num2 = 14;
					continue;
				case 34:
					goto IL_0319;
				case 35:
					goto IL_0511;
				case 36:
					goto IL_0511;
				case 37:
					num2 = 53;
					continue;
				case 38:
				{
					float num3;
					rowFormat.CellSpacing = num3;
					num2 = 36;
					continue;
				}
				case 39:
					goto IL_0511;
				case 40:
					goto IL_0511;
				case 41:
				{
					int num5 = Convert.ToInt32(Convert.ToDecimal(A_0.GetAttribute(ClipboardData.b("ŵ", num), ClipboardData.b("ṵ౷\u0e79౻䑽꽿궁\uf783\ue585\ue087\uef89\ue18b\uef8d\ue38f벑ﮓ\ue695ﶗ\uf499\ue49b\uf39d첟쒡쮣풥얧쮩\ud8ab\uddad麯\uddb1욳통鞷춹펻첽꒿닁뛃꧅ꯇ꿉뿋뷍맏병돓믕듗\uf5d9\ueedb\ueedd탟퓡쯣该觧菩苫", num))));
					rowFormat.IsAutoResized = false;
					table.PreferredTableWidth.ᜀ(num5);
					table.PreferredTableWidth.ᜀ(FtsWidth.Point);
					num2 = 32;
					continue;
				}
				case 42:
					table.TrackTblFormat.NodeArray2010.Add(this.ᜢ(A_0));
					num2 = 19;
					continue;
				case 43:
					num2 = 25;
					continue;
				case 44:
					num2 = 31;
					continue;
				case 46:
					num2 = 6;
					continue;
				case 47:
					A_0.Read();
					num2 = 24;
					continue;
				case 48:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 27;
						continue;
					}
					A_0.Read();
					num2 = 22;
					continue;
				case 49:
					goto IL_0253;
				case 50:
					goto IL_0511;
				case 51:
				{
					string localName2;
					int num4;
					if (spr᧓.ᝏ.TryGetValue(localName2, out num4))
					{
						num2 = 44;
						continue;
					}
					goto IL_0534;
				}
				case 52:
					goto IL_08FE;
				case 53:
					if (spr᧓.ᝏ == null)
					{
						num2 = 29;
						continue;
					}
					goto IL_0319;
				case 54:
				{
					int num6 = int.Parse(A_0.GetAttribute(ClipboardData.b("ŵ", num), ClipboardData.b("ṵ౷\u0e79౻䑽꽿궁\uf783\ue585\ue087\uef89\ue18b\uef8d\ue38f벑ﮓ\ue695ﶗ\uf499\ue49b\uf39d첟쒡쮣풥얧쮩\ud8ab\uddad麯\uddb1욳통鞷춹펻첽꒿닁뛃꧅ꯇ꿉뿋뷍맏병돓믕듗\uf5d9\ueedb\ueedd탟퓡쯣该觧菩苫", num)));
					rowFormat.IsAutoResized = false;
					table.PreferredTableWidth.ᜀ(FtsWidth.Percentage);
					table.PreferredTableWidth.ᜀ(num6 / 50);
					num2 = 39;
					continue;
				}
				case 55:
					goto IL_0511;
				case 56:
					if (A_0.NodeType != XmlNodeType.EndElement)
					{
						num2 = 12;
						continue;
					}
					return;
				case 57:
				{
					string attribute;
					if (attribute == ClipboardData.b("ትw᭹", num))
					{
						num2 = 41;
						continue;
					}
					goto IL_0511;
				}
				case 58:
					goto IL_0511;
				case 59:
					goto IL_0511;
				}
				if (A_0.IsEmptyElement)
				{
					num2 = 9;
					continue;
				}
				localName = A_0.LocalName;
				rowFormat = this.ᜂ(A_1);
				flag = false;
				A_0.Read();
				this.ᜀ(A_0);
				table = A_1 as Table;
				num2 = 1;
				continue;
				IL_02A2:
				flag = true;
				num2 = 35;
				continue;
				IL_0319:
				num2 = 51;
				continue;
				IL_0511:
				num2 = 7;
				continue;
				IL_0253:
				goto IL_0511;
				IL_0534:
				num2 = 5;
				continue;
				IL_08FE:
				num2 = 56;
			}
			return;
		}
		}
	}

	// Token: 0x06001EA0 RID: 7840 RVA: 0x001EC3D0 File Offset: 0x001EB3D0
	private void ᜄ(XmlReader A_0, Table A_1)
	{
		int num = 2;
		if (true)
		{
		}
		for (;;)
		{
			string attribute = A_0.GetAttribute(ClipboardData.b("ṧ୩k", num), ClipboardData.b("gṩᡫṭ䩯嵱孳յ᭷ቹ\u197b\u137d\ue17f\uf181ꪃ\ue985\uf887\uef89\ue28b\uf68dﶏﺑ\uf293秊\uea97\uf799ﶛ\uea9d펟財쮣풥쾧薩\udbab솭슯횱쒳쒵ힷ\ud9b9\ud9bb춽뎿ꯁ\uaac3ꇅꗇꛉ\ue3cbﳍ\ue0cf\ue2d1\ue2d3崙뗗믙뗛냝", num));
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0064;
					default:
						goto IL_0082;
					}
					break;
				case 1:
					if (attribute != null)
					{
						num2 = 2;
						continue;
					}
					return;
				case 2:
					A_1.Title = attribute;
					goto IL_0064;
				}
				break;
				IL_0064:
				num2 = 0;
			}
		}
		IL_0082:
		if (false)
		{
		}
	}

	// Token: 0x06001EA1 RID: 7841 RVA: 0x001EC474 File Offset: 0x001EB474
	private void ᜃ(XmlReader A_0, Table A_1)
	{
		int num = 12;
		for (;;)
		{
			string attribute = A_0.GetAttribute(ClipboardData.b("ѱᕳ\u1a75", num), ClipboardData.b("\u1a71sɵࡷ䁹卻兽\uf37f\ue181\uec83\ue385\ue587\ueb89ﾋꂍﾏ\ue291\uf193\uf895\ue097\uf799\uf09b\uf89d쾟킡즣장\udca7\ud9a9芫솭슯햱鮳솵ힷ좹\ud8bb캽늿귁ꟃꏅ믇막ꗋꃍ럏뿑룓崙\uead7\uead9\uecdb\ue8dd쿟迡藣迥蛧", num));
			int num2 = 0;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					if (attribute != null)
					{
						num2 = 1;
						continue;
					}
					return;
				case 1:
					A_1.TableDescription = attribute;
					goto IL_0064;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0064;
					default:
						goto IL_0082;
					}
					break;
				}
				break;
				IL_0064:
				num2 = 2;
			}
		}
		IL_0082:
		if (false)
		{
		}
	}

	// Token: 0x06001EA2 RID: 7842 RVA: 0x001EC518 File Offset: 0x001EB518
	private void ᜂ(XmlReader A_0, Table A_1)
	{
		int num = 12;
		for (;;)
		{
			string text = this.ᜄ(A_0, ClipboardData.b("ᑱᵳѵ୷\u0e79\u2e7bᅽ\uf77f", num));
			int num2 = 15;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0087;
				case 1:
					goto IL_0082;
				case 2:
					A_1.ApplyStyleForBandedRows = !this.ᜭ(text);
					num2 = 12;
					continue;
				case 3:
					if (text != null)
					{
						num2 = 9;
						continue;
					}
					goto IL_00BB;
				case 4:
					goto IL_00BB;
				case 5:
					if (text != null)
					{
						num2 = 10;
						continue;
					}
					goto IL_025E;
				case 6:
					goto IL_00EF;
				case 7:
					if (text != null)
					{
						num2 = 8;
						continue;
					}
					goto IL_0087;
				case 8:
					A_1.ApplyStyleForLastColumn = this.ᜭ(text);
					num2 = 0;
					continue;
				case 9:
					A_1.ApplyStyleForFirstColumn = this.ᜭ(text);
					num2 = 4;
					continue;
				case 10:
					A_1.ApplyStyleForBandedColumns = !this.ᜭ(text);
					num2 = 14;
					continue;
				case 11:
					A_1.ApplyStyleForLastRow = this.ᜭ(text);
					num2 = 17;
					continue;
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0082;
					default:
						if (false)
						{
						}
						goto IL_0126;
					}
					break;
				case 13:
					if (text != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_0126;
				case 14:
					goto IL_01CE;
				case 15:
					if (text != null)
					{
						num2 = 1;
						continue;
					}
					goto IL_00EF;
				case 16:
					if (text != null)
					{
						num2 = 11;
						continue;
					}
					goto IL_0227;
				case 17:
					goto IL_0227;
				}
				break;
				IL_0082:
				A_1.ApplyStyleForHeaderRow = this.ᜭ(text);
				num2 = 6;
				continue;
				IL_0087:
				text = this.ᜄ(A_0, ClipboardData.b("ᱱ\u1b73㹵㩷᭹ቻ\u1a7d", num));
				num2 = 13;
				continue;
				IL_00BB:
				text = this.ᜄ(A_0, ClipboardData.b("ṱᕳյ౷㥹፻ች\uf57f\uef81\uea83", num));
				num2 = 7;
				continue;
				IL_00EF:
				text = this.ᜄ(A_0, ClipboardData.b("ṱᕳյ౷⡹፻ॽ", num));
				num2 = 16;
				continue;
				IL_0126:
				text = this.ᜄ(A_0, ClipboardData.b("ᱱ\u1b73⁵㩷᭹ቻ\u1a7d", num));
				num2 = 5;
				continue;
				IL_0227:
				text = this.ᜄ(A_0, ClipboardData.b("ᑱᵳѵ୷\u0e79㽻ᅽ\uec7f\uf781\ue983\ue885", num));
				num2 = 3;
			}
		}
		IL_01CE:
		IL_025E:
		if (true)
		{
		}
	}

	// Token: 0x06001EA3 RID: 7843 RVA: 0x001EC798 File Offset: 0x001EB798
	private bool ᜭ(string A_0)
	{
		int num = 10;
		if (true)
		{
		}
		if (!(A_0 == ClipboardData.b("䅯", num)))
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return true;
			}
			if (false)
			{
			}
			return false;
		}
		return true;
	}

	// Token: 0x06001EA4 RID: 7844 RVA: 0x001EC7F8 File Offset: 0x001EB7F8
	private string ᜄ(XmlReader A_0, string A_1)
	{
		int num = 0;
		string attribute;
		string text;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_02DF:
			text = Convert.ToString(Convert.ToInt32(attribute, 16), 2).PadLeft(11, '0');
			num2 = 23;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_00A0;
			}
			break;
		}
		string text2;
		for (;;)
		{
			IL_0035:
			switch (num2)
			{
			case 0:
				return text2;
			case 1:
				goto IL_02DF;
			case 2:
				return text2;
			case 3:
				num2 = 10;
				continue;
			case 4:
				goto IL_00EE;
			case 5:
				if (!(A_1 == ClipboardData.b("\u0a65१ᥩᡫ\u2d6dὯṱų᭵ᙷ", num)))
				{
					num2 = 21;
					continue;
				}
				text2 = text.Substring(2, 1);
				num2 = 2;
				continue;
			case 6:
				return text2;
			case 7:
				if (!(A_1 == ClipboardData.b("ࡥݧ≩\u2e6b\u0f6dṯᙱ", num)))
				{
					num2 = 3;
					continue;
				}
				text2 = text.Substring(1, 1);
				num2 = 17;
				continue;
			case 8:
				num2 = 18;
				continue;
			case 9:
				return text2;
			case 10:
				if (!(A_1 == ClipboardData.b("ࡥݧ㱩\u2e6b\u0f6dṯᙱ", num)))
				{
					num2 = 24;
					continue;
				}
				text2 = text.Substring(0, 1);
				num2 = 6;
				continue;
			case 11:
				if (!(A_1 == ClipboardData.b("\u0a65१ᥩᡫ㱭Ὧձ", num)))
				{
					num2 = 8;
					continue;
				}
				text2 = text.Substring(4, 1);
				num2 = 4;
				continue;
			case 12:
				goto IL_00FF;
			case 13:
				num2 = 11;
				continue;
			case 14:
				if (attribute != null)
				{
					num2 = 1;
					continue;
				}
				return text2;
			case 15:
				attribute = A_0.GetAttribute(ClipboardData.b("ၥ१٩", num), ClipboardData.b("\u0e65ᱧṩᱫ呭彯嵱ݳᕵၷόᅻώ\uf37f겁\ueb83\uf685\ued87\ue489\uf48b\ue38dﲏ\uf491ﮓ\ue495\uf597ﮙ\ue89b\ued9d躟춡횣솥螧\udda9쎫\udcad풯슱욳\ud9b5\udbb7\udfb9쾻춽\ua9bf곁ꏃꯅ\ua4c7\ue5c9ﻋﻍ\ue0cf\ue4d1ﯓ믕맗동닛", num));
				num2 = 14;
				continue;
			case 16:
				num2 = 20;
				continue;
			case 17:
				return text2;
			case 18:
				if (!(A_1 == ClipboardData.b("eŧᡩὫ\u1a6d㍯ᵱᡳ\u0375ᕷᑹ", num)))
				{
					num2 = 22;
					continue;
				}
				text2 = text.Substring(3, 1);
				num2 = 0;
				continue;
			case 19:
				if (text2 == null)
				{
					num2 = 15;
					continue;
				}
				return text2;
			case 20:
				if (!(A_1 == ClipboardData.b("eŧᡩὫ\u1a6d≯ᵱͳ", num)))
				{
					num2 = 13;
					continue;
				}
				text2 = text.Substring(5, 1);
				num2 = 9;
				continue;
			case 21:
				num2 = 7;
				continue;
			case 22:
				num2 = 5;
				continue;
			case 23:
				if (A_1 != null)
				{
					num2 = 16;
					continue;
				}
				return text2;
			case 24:
				num2 = 12;
				continue;
			}
			goto IL_00A0;
		}
		IL_00EE:
		return text2;
		IL_00FF:
		if (true)
		{
		}
		return text2;
		IL_00A0:
		text2 = A_0.GetAttribute(A_1, ClipboardData.b("\u0e65ᱧṩᱫ呭彯嵱ݳᕵၷόᅻώ\uf37f겁\ueb83\uf685\ued87\ue489\uf48b\ue38dﲏ\uf491ﮓ\ue495\uf597ﮙ\ue89b\ued9d躟춡횣솥螧\udda9쎫\udcad풯슱욳\ud9b5\udbb7\udfb9쾻춽\ua9bf곁ꏃꯅ\ua4c7\ue5c9ﻋﻍ\ue0cf\ue4d1ﯓ믕맗동닛", num));
		num2 = 19;
		goto IL_0035;
	}

	// Token: 0x06001EA5 RID: 7845 RVA: 0x001ECB58 File Offset: 0x001EBB58
	private void ᜀ(XmlReader A_0, Paddings A_1)
	{
		int num = 9;
		for (;;)
		{
			float num2 = float.MaxValue;
			int num3 = 1;
			for (;;)
			{
				string localName2;
				switch (num3)
				{
				case 0:
					A_1.Top = num2;
					num3 = 31;
					continue;
				case 1:
					if (A_0.LocalName != ClipboardData.b("\u1b6e፰ὲ㙴ቶᕸ\u177aぼṾ\uf380", num))
					{
						num3 = 16;
						continue;
					}
					goto IL_0175;
				case 2:
					num3 = 30;
					continue;
				case 3:
					goto IL_01B3;
				case 4:
					if (A_0.IsEmptyElement)
					{
						num3 = 14;
						continue;
					}
					A_0.Read();
					this.ᜀ(A_0);
					num3 = 11;
					continue;
				case 5:
					A_1.Left = num2;
					num3 = 27;
					continue;
				case 6:
					goto IL_02B8;
				case 7:
				{
					string localName;
					if (!(localName == ClipboardData.b("\u036eᑰᕲŴ", num)))
					{
						num3 = 2;
						continue;
					}
					num2 = this.ᜀ(A_0, ClipboardData.b("ᡮ", num), ClipboardData.b("ݮհݲմ䵶噸呺\u0e7c᱾\ue980\ue682\ue884\ue686愈ꖊ\ue28cﾎ\uf490ﶒ\ued94殺\uf598ﶚ\uf29c\ued9e철슢톤풦螨쒪\udfac좮麰쒲\udab4얶\uddb8쮺쾼킾ꋀꛂ뛄듆ꃈꗊ\uaaccꋎ뷐ﳒ\ue7d4\ue7d6\ue9d8\uedda\uf2dc닞胠諢诤", num));
					num3 = 34;
					continue;
				}
				case 8:
					num3 = 26;
					continue;
				case 9:
					if (A_0.LocalName != ClipboardData.b("\u1b6eተ㹲ᑴն", num))
					{
						num3 = 13;
						continue;
					}
					goto IL_0175;
				case 10:
					if (A_0.NodeType != XmlNodeType.EndElement)
					{
						num3 = 17;
						continue;
					}
					return;
				case 11:
					goto IL_01B3;
				case 12:
					num3 = 18;
					continue;
				case 13:
					goto IL_0325;
				case 14:
					return;
				case 15:
					goto IL_0161;
				case 16:
					num3 = 9;
					continue;
				case 17:
					num3 = 35;
					continue;
				case 18:
				{
					string localName;
					if (!(localName == ClipboardData.b("\u1b6eṰͲ", num)))
					{
						num3 = 24;
						continue;
					}
					num2 = this.ᜀ(A_0, ClipboardData.b("ᡮ", num), ClipboardData.b("ݮհݲմ䵶噸呺\u0e7c᱾\ue980\ue682\ue884\ue686愈ꖊ\ue28cﾎ\uf490ﶒ\ued94殺\uf598ﶚ\uf29c\ued9e철슢톤풦螨쒪\udfac좮麰쒲\udab4얶\uddb8쮺쾼킾ꋀꛂ뛄듆ꃈꗊ\uaaccꋎ뷐ﳒ\ue7d4\ue7d6\ue9d8\uedda\uf2dc닞胠諢诤", num));
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0175;
					default:
						if (false)
						{
						}
						num3 = 20;
						continue;
					}
					break;
				}
				case 19:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num3 = 12;
						continue;
					}
					goto IL_0161;
				}
				case 20:
					if (num2 != 3.4028235E+38f)
					{
						num3 = 0;
						continue;
					}
					goto IL_0161;
				case 21:
					if (num2 != 3.4028235E+38f)
					{
						num3 = 37;
						continue;
					}
					goto IL_0161;
				case 22:
					num3 = 29;
					continue;
				case 23:
					if (true)
					{
					}
					num3 = 19;
					continue;
				case 24:
					num3 = 7;
					continue;
				case 25:
					A_1.Bottom = num2;
					num3 = 15;
					continue;
				case 26:
					goto IL_0161;
				case 27:
					goto IL_0161;
				case 28:
					goto IL_01B3;
				case 29:
				{
					string localName;
					if (!(localName == ClipboardData.b("ᵮᡰᑲᵴͶ", num)))
					{
						num3 = 8;
						continue;
					}
					num2 = this.ᜀ(A_0, ClipboardData.b("ᡮ", num), ClipboardData.b("ݮհݲմ䵶噸呺\u0e7c᱾\ue980\ue682\ue884\ue686愈ꖊ\ue28cﾎ\uf490ﶒ\ued94殺\uf598ﶚ\uf29c\ued9e철슢톤풦螨쒪\udfac좮麰쒲\udab4얶\uddb8쮺쾼킾ꋀꛂ뛄듆ꃈꗊ\uaaccꋎ뷐ﳒ\ue7d4\ue7d6\ue9d8\uedda\uf2dc닞胠諢诤", num));
					num3 = 21;
					continue;
				}
				case 30:
				{
					string localName;
					if (!(localName == ClipboardData.b("൮ṰݲŴᡶᑸ", num)))
					{
						num3 = 22;
						continue;
					}
					num2 = this.ᜀ(A_0, ClipboardData.b("ᡮ", num), ClipboardData.b("ݮհݲմ䵶噸呺\u0e7c᱾\ue980\ue682\ue884\ue686愈ꖊ\ue28cﾎ\uf490ﶒ\ued94殺\uf598ﶚ\uf29c\ued9e철슢톤풦螨쒪\udfac좮麰쒲\udab4얶\uddb8쮺쾼킾ꋀꛂ뛄듆ꃈꗊ\uaaccꋎ뷐ﳒ\ue7d4\ue7d6\ue9d8\uedda\uf2dc닞胠諢诤", num));
					num3 = 36;
					continue;
				}
				case 31:
					goto IL_0161;
				case 32:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num3 = 23;
						continue;
					}
					A_0.Read();
					num3 = 3;
					continue;
				case 33:
					goto IL_0161;
				case 34:
					if (num2 != 3.4028235E+38f)
					{
						num3 = 5;
						continue;
					}
					goto IL_0161;
				case 35:
					if (!(A_0.LocalName != localName2))
					{
						num3 = 6;
						continue;
					}
					num3 = 32;
					continue;
				case 36:
					if (num2 != 3.4028235E+38f)
					{
						num3 = 25;
						continue;
					}
					goto IL_0161;
				case 37:
					A_1.Right = num2;
					num3 = 33;
					continue;
				}
				break;
				IL_0161:
				A_0.Read();
				num3 = 28;
				continue;
				IL_0175:
				localName2 = A_0.LocalName;
				num3 = 4;
				continue;
				IL_01B3:
				num3 = 10;
			}
		}
		return;
		IL_02B8:
		return;
		IL_0325:
		throw new XmlException(ClipboardData.b("㭮ၰᅲᥴቶ奸ᙺᱼൾ\ue680\uea82\ueb84\uf486", num));
	}

	// Token: 0x06001EA6 RID: 7846 RVA: 0x001ED034 File Offset: 0x001EC034
	private void ᜍ(XmlReader A_0, IDocumentObject A_1)
	{
		int num = 1;
		switch (0)
		{
		default:
			for (;;)
			{
				float num2 = float.MaxValue;
				Paddings paddings = this.ᜃ(A_1);
				int num3 = 27;
				for (;;)
				{
					string localName2;
					switch (num3)
					{
					case 0:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num3 = 1;
							continue;
						}
						goto IL_017E;
					}
					case 1:
						num3 = 14;
						continue;
					case 2:
						goto IL_01DC;
					case 3:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num3 = 7;
							continue;
						}
						A_0.Read();
						num3 = 9;
						continue;
					case 4:
						if (A_0.LocalName != ClipboardData.b("፦੨♪౬ᵮ", num))
						{
							num3 = 35;
							continue;
						}
						goto IL_0193;
					case 5:
						goto IL_03BF;
					case 6:
						num3 = 25;
						continue;
					case 7:
						num3 = 0;
						continue;
					case 8:
						if (!(A_0.LocalName != localName2))
						{
							num3 = 32;
							continue;
						}
						num3 = 3;
						continue;
					case 9:
						goto IL_01DC;
					case 10:
						num3 = 8;
						continue;
					case 11:
						paddings.Left = num2;
						num3 = 17;
						continue;
					case 12:
						num3 = 24;
						continue;
					case 13:
						if (num2 != 3.4028235E+38f)
						{
							num3 = 22;
							continue;
						}
						goto IL_017E;
					case 14:
					{
						string localName;
						if (!(localName == ClipboardData.b("፦٨᭪", num)))
						{
							num3 = 12;
							continue;
						}
						num2 = this.ᜀ(A_0, ClipboardData.b("ၦ", num), ClipboardData.b("སᵨὪᵬ啮幰屲ٴᑶᅸṺၼṾ\uf280궂\uea84\uf786\uec88\ue58a\uf58c\ue28e\ufd90\uf592杖\ue596\uf498漢\ue99c\uec9e辠첢\ud7a4삦蚨\udcaa슬\uddae햰쎲잴\ud8b6\udab8\udeba캼첾\ua8c0귂ꋄ\uaac6ꗈ\ue4caￌￎ\ue1d0\ue5d2䀹뫖룘닚돜", num));
						num3 = 33;
						continue;
					}
					case 15:
						num3 = 19;
						continue;
					case 16:
						goto IL_017E;
					case 17:
						goto IL_017E;
					case 18:
						paddings.Bottom = num2;
						num3 = 16;
						continue;
					case 19:
					{
						string localName;
						if (!(localName == ClipboardData.b("ᕦh౪լ\u1b6e", num)))
						{
							num3 = 36;
							continue;
						}
						num2 = this.ᜀ(A_0, ClipboardData.b("ၦ", num), ClipboardData.b("སᵨὪᵬ啮幰屲ٴᑶᅸṺၼṾ\uf280궂\uea84\uf786\uec88\ue58a\uf58c\ue28e\ufd90\uf592杖\ue596\uf498漢\ue99c\uec9e辠첢\ud7a4삦蚨\udcaa슬\uddae햰쎲잴\ud8b6\udab8\udeba캼첾\ua8c0귂ꋄ\uaac6ꗈ\ue4caￌￎ\ue1d0\ue5d2䀹뫖룘닚돜", num));
						num3 = 13;
						continue;
					}
					case 20:
						if (num2 != 3.4028235E+38f)
						{
							num3 = 11;
							continue;
						}
						goto IL_017E;
					case 21:
						if (A_0.NodeType != XmlNodeType.EndElement)
						{
							num3 = 10;
							continue;
						}
						return;
					case 22:
						paddings.Right = num2;
						num3 = 5;
						continue;
					case 23:
						if (A_0.IsEmptyElement)
						{
							num3 = 29;
							continue;
						}
						A_0.Read();
						this.ᜀ(A_0);
						num3 = 2;
						continue;
					case 24:
					{
						string localName;
						if (localName == ClipboardData.b("୦౨൪ᥬ", num))
						{
							num2 = this.ᜀ(A_0, ClipboardData.b("ၦ", num), ClipboardData.b("སᵨὪᵬ啮幰屲ٴᑶᅸṺၼṾ\uf280궂\uea84\uf786\uec88\ue58a\uf58c\ue28e\ufd90\uf592杖\ue596\uf498漢\ue99c\uec9e辠첢\ud7a4삦蚨\udcaa슬\uddae햰쎲잴\ud8b6\udab8\udeba캼첾\ua8c0귂ꋄ\uaac6ꗈ\ue4caￌￎ\ue1d0\ue5d2䀹뫖룘닚돜", num));
							num3 = 20;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03BF;
						default:
							if (false)
							{
							}
							num3 = 6;
							continue;
						}
						break;
					}
					case 25:
					{
						string localName;
						if (!(localName == ClipboardData.b("զ٨Ὢᥬnᱰ", num)))
						{
							num3 = 15;
							continue;
						}
						num2 = this.ᜀ(A_0, ClipboardData.b("ၦ", num), ClipboardData.b("སᵨὪᵬ啮幰屲ٴᑶᅸṺၼṾ\uf280궂\uea84\uf786\uec88\ue58a\uf58c\ue28e\ufd90\uf592杖\ue596\uf498漢\ue99c\uec9e辠첢\ud7a4삦蚨\udcaa슬\uddae햰쎲잴\ud8b6\udab8\udeba캼첾\ua8c0귂ꋄ\uaac6ꗈ\ue4caￌￎ\ue1d0\ue5d2䀹뫖룘닚돜", num));
						num3 = 26;
						continue;
					}
					case 26:
						if (num2 != 3.4028235E+38f)
						{
							num3 = 18;
							continue;
						}
						goto IL_017E;
					case 27:
						if (A_0.LocalName != ClipboardData.b("፦୨ݪ\u2e6c੮ᵰὲ㡴ᙶ\u0b78", num))
						{
							num3 = 28;
							continue;
						}
						goto IL_0193;
					case 28:
						num3 = 4;
						continue;
					case 29:
						goto IL_01BA;
					case 30:
						paddings.Top = num2;
						num3 = 34;
						continue;
					case 31:
						goto IL_017E;
					case 32:
						goto IL_02BC;
					case 33:
						if (num2 != 3.4028235E+38f)
						{
							num3 = 30;
							continue;
						}
						goto IL_017E;
					case 34:
						goto IL_017E;
					case 35:
						goto IL_0349;
					case 36:
						num3 = 31;
						continue;
					case 37:
						goto IL_01DC;
					}
					break;
					IL_017E:
					A_0.Read();
					num3 = 37;
					continue;
					IL_03BF:
					goto IL_017E;
					IL_0193:
					localName2 = A_0.LocalName;
					num3 = 23;
					continue;
					IL_01DC:
					num3 = 21;
				}
			}
			IL_01BA:
			if (true)
			{
			}
			return;
			IL_02BC:
			return;
			IL_0349:
			throw new XmlException(ClipboardData.b("㍦ࡨ४Ŭ੮兰ṲᑴնṸቺ፼౾", num));
		}
	}

	// Token: 0x06001EA7 RID: 7847 RVA: 0x001ED550 File Offset: 0x001EC550
	private Paddings ᜃ(IDocumentObject A_0)
	{
		Paddings paddings;
		for (;;)
		{
			paddings = null;
			int num = 10;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 4;
					continue;
				case 1:
					paddings = (A_0 as TableRow).TrackRowFormat.Paddings;
					num = 16;
					continue;
				case 2:
					if (this.ᜈ)
					{
						num = 14;
						continue;
					}
					paddings = (A_0 as TableCell).CellFormat.Paddings;
					num = 9;
					continue;
				case 3:
					return paddings;
				case 4:
					if (this.ᜇ)
					{
						num = 1;
						continue;
					}
					paddings = (A_0 as TableRow).RowFormat.Paddings;
					num = 6;
					continue;
				case 5:
					if (true)
					{
					}
					paddings = (A_0 as Table).TrackTblFormat.Format.Paddings;
					num = 13;
					continue;
				case 6:
					return paddings;
				case 7:
					if (A_0 is TableCell)
					{
						num = 15;
						continue;
					}
					return paddings;
				case 8:
					if (this.ᜉ)
					{
						num = 5;
						continue;
					}
					paddings = (A_0 as Table).DocxTableFormat.Format.Paddings;
					goto IL_01C4;
				case 9:
					return paddings;
				case 10:
					if (A_0 is Table)
					{
						num = 17;
						continue;
					}
					num = 12;
					continue;
				case 11:
					return paddings;
				case 12:
					if (A_0 is TableRow)
					{
						num = 0;
						continue;
					}
					num = 7;
					continue;
				case 13:
					return paddings;
				case 14:
					paddings = (A_0 as TableCell).TrackCellFormat.Paddings;
					num = 11;
					continue;
				case 15:
					num = 2;
					continue;
				case 16:
					return paddings;
				case 17:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01C4;
					default:
						if (false)
						{
						}
						num = 8;
						continue;
					}
					break;
				}
				break;
				IL_01C4:
				num = 3;
			}
		}
		return paddings;
	}

	// Token: 0x06001EA8 RID: 7848 RVA: 0x001ED780 File Offset: 0x001EC780
	private RowAlignment \u171D(XmlReader A_0)
	{
		int num = 18;
		RowAlignment rowAlignment;
		for (;;)
		{
			rowAlignment = RowAlignment.Left;
			string attribute = A_0.GetAttribute(ClipboardData.b("\u0e77᭹ၻ", num), ClipboardData.b("ၷ\u0e79ࡻ\u0e7d멿궁ꮃ\uf585\ueb87\ue289\ue98b\ue38d\uf18f\ue191몓秊\ue897ﾙ\uf29b\ue69d춟캡슣즥\udaa7잩춫\udaad쎯鲱\udbb3쒵\udfb7閹쮻톽늿ꛁ듃듅Ꟈ꧉꧋뷍ꏏ믑뫓뇕뗗뛙\uf3db\uecdd탟틡틣짥藧诩藫胭", num));
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return rowAlignment;
				case 1:
					if (attribute != null)
					{
						num2 = 2;
						continue;
					}
					return rowAlignment;
				case 2:
					num2 = 7;
					continue;
				case 3:
				{
					string text;
					if (!(text == ClipboardData.b("ᑷό\u1a7b\u0a7d", num)))
					{
						num2 = 12;
						continue;
					}
					rowAlignment = RowAlignment.Left;
					goto IL_0088;
				}
				case 4:
					return rowAlignment;
				case 5:
				{
					string text;
					if (!(text == ClipboardData.b("\u0a77፹᭻ᙽ\uf47f", num)))
					{
						num2 = 8;
						continue;
					}
					rowAlignment = RowAlignment.Right;
					if (true)
					{
					}
					num2 = 10;
					continue;
				}
				case 6:
					num2 = 5;
					continue;
				case 7:
				{
					string text;
					if ((text = attribute) != null)
					{
						num2 = 9;
						continue;
					}
					return rowAlignment;
				}
				case 8:
					num2 = 11;
					continue;
				case 9:
					num2 = 3;
					continue;
				case 10:
					return rowAlignment;
				case 11:
					return rowAlignment;
				case 12:
					num2 = 13;
					continue;
				case 13:
				{
					string text;
					if (!(text == ClipboardData.b("᭷όቻ\u0a7d\ue57f\uf081", num)))
					{
						num2 = 6;
						continue;
					}
					rowAlignment = RowAlignment.Center;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0088;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				}
				}
				break;
				IL_0088:
				num2 = 4;
			}
		}
		return rowAlignment;
	}

	// Token: 0x06001EA9 RID: 7849 RVA: 0x001ED93C File Offset: 0x001EC93C
	private void ᜁ(XmlReader A_0, Table A_1)
	{
		int num = 11;
		for (;;)
		{
			RowFormat.TablePositioning positioning = A_1.DocxTableFormat.Format.Positioning;
			A_1.DocxTableFormat.Format.WrapTextAround = true;
			string text = A_0.GetAttribute(ClipboardData.b("ᵰᙲ፴Ͷ㽸ॺቼቾ햀\ue682ﶄ\uf386", num), ClipboardData.b("ᥰݲŴݶ䍸呺剼౾\ue280\ueb82\ue084\uea86\ue888\uf88aꎌ\ue08e\ue190\uf692ﮔ\uef96\uf498\uf79aﮜ\uf09e펠캢쒤펦\udaa8薪슬\uddae횰鲲슴\ud8b6쮸\udfba춼춾껀ꃂꃄ듆뫈ꋊꏌ꣎볐뿒䀹\ue5d6\ue9d8\uebda\uebdc\uf0de賠苢賤触", num));
			int num2 = 13;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					positioning.DistanceFromTop = float.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture) / 20f;
					num2 = 1;
					continue;
				case 1:
					goto IL_03AC;
				case 2:
					goto IL_0274;
				case 3:
					if (text != null)
					{
						num2 = 27;
						continue;
					}
					goto IL_028A;
				case 4:
					this.ᜁ(positioning, text);
					num2 = 18;
					continue;
				case 5:
					if (text != null)
					{
						num2 = 9;
						continue;
					}
					goto IL_023C;
				case 6:
					if (text != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_00F2;
				case 7:
					positioning.DistanceFromBottom = float.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture) / 20f;
					num2 = 23;
					continue;
				case 8:
					if (text != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_03AC;
				case 9:
					positioning.HorizPosition = float.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture) / 20f;
					num2 = 29;
					continue;
				case 10:
					goto IL_0172;
				case 11:
					if (text == null)
					{
						goto IL_01B6;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0274;
					default:
						if (false)
						{
						}
						num2 = 22;
						continue;
					}
					break;
				case 12:
					return;
				case 13:
					if (text != null)
					{
						num2 = 28;
						continue;
					}
					goto IL_03ED;
				case 14:
					if (text != null)
					{
						num2 = 21;
						continue;
					}
					goto IL_0172;
				case 15:
					this.ᜂ(positioning, text);
					num2 = 17;
					continue;
				case 16:
					goto IL_028A;
				case 17:
					goto IL_048A;
				case 18:
					goto IL_00F2;
				case 19:
					goto IL_03ED;
				case 20:
					if (text != null)
					{
						num2 = 15;
						continue;
					}
					goto IL_048A;
				case 21:
					positioning.DistanceFromRight = float.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture) / 20f;
					num2 = 10;
					continue;
				case 22:
					this.ᜀ(positioning, text);
					num2 = 24;
					continue;
				case 23:
					goto IL_0431;
				case 24:
					goto IL_01B6;
				case 25:
					if (text != null)
					{
						num2 = 7;
						continue;
					}
					goto IL_0431;
				case 26:
					positioning.VertPosition = float.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture) / 20f;
					num2 = 12;
					continue;
				case 27:
					this.ᜃ(positioning, text);
					num2 = 16;
					continue;
				case 28:
					positioning.DistanceFromLeft = float.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture) / 20f;
					num2 = 19;
					continue;
				case 29:
					goto IL_023C;
				}
				break;
				IL_00F2:
				if (true)
				{
				}
				text = A_0.GetAttribute(ClipboardData.b("հᅲᥴݶ⁸⡺ർ\u1a7e\ue280", num), ClipboardData.b("ᥰݲŴݶ䍸呺剼౾\ue280\ueb82\ue084\uea86\ue888\uf88aꎌ\ue08e\ue190\uf692ﮔ\uef96\uf498\uf79aﮜ\uf09e펠캢쒤펦\udaa8薪슬\uddae횰鲲슴\ud8b6쮸\udfba춼춾껀ꃂꃄ듆뫈ꋊꏌ꣎볐뿒䀹\ue5d6\ue9d8\uebda\uebdc\uf0de賠苢賤触", num));
				num2 = 11;
				continue;
				IL_0172:
				text = A_0.GetAttribute(ClipboardData.b("հᱲմㅶ\u0b78ᑺၼ⭾\ue480ﮂ\uf184", num), ClipboardData.b("ᥰݲŴݶ䍸呺剼౾\ue280\ueb82\ue084\uea86\ue888\uf88aꎌ\ue08e\ue190\uf692ﮔ\uef96\uf498\uf79aﮜ\uf09e펠캢쒤펦\udaa8薪슬\uddae횰鲲슴\ud8b6쮸\udfba춼춾껀ꃂꃄ듆뫈ꋊꏌ꣎볐뿒䀹\ue5d6\ue9d8\uebda\uebdc\uf0de賠苢賤触", num));
				num2 = 8;
				continue;
				IL_01B6:
				text = A_0.GetAttribute(ClipboardData.b("հᅲᥴݶⅸ", num), ClipboardData.b("ᥰݲŴݶ䍸呺剼౾\ue280\ueb82\ue084\uea86\ue888\uf88aꎌ\ue08e\ue190\uf692ﮔ\uef96\uf498\uf79aﮜ\uf09e펠캢쒤펦\udaa8薪슬\uddae횰鲲슴\ud8b6쮸\udfba춼춾껀ꃂꃄ듆뫈ꋊꏌ꣎볐뿒䀹\ue5d6\ue9d8\uebda\uebdc\uf0de賠苢賤触", num));
				num2 = 5;
				continue;
				IL_023C:
				text = A_0.GetAttribute(ClipboardData.b("հᅲᥴݶ⁸", num), ClipboardData.b("ᥰݲŴݶ䍸呺剼౾\ue280\ueb82\ue084\uea86\ue888\uf88aꎌ\ue08e\ue190\uf692ﮔ\uef96\uf498\uf79aﮜ\uf09e펠캢쒤펦\udaa8薪슬\uddae횰鲲슴\ud8b6쮸\udfba춼춾껀ꃂꃄ듆뫈ꋊꏌ꣎볐뿒䀹\ue5d6\ue9d8\uebda\uebdc\uf0de賠苢賤触", num));
				num2 = 2;
				continue;
				IL_0274:
				if (text != null)
				{
					num2 = 26;
					continue;
				}
				return;
				IL_028A:
				text = A_0.GetAttribute(ClipboardData.b("ᥰᱲݴ൶㡸ᕺṼ\u177e\uee80\uf182", num), ClipboardData.b("ᥰݲŴݶ䍸呺剼౾\ue280\ueb82\ue084\uea86\ue888\uf88aꎌ\ue08e\ue190\uf692ﮔ\uef96\uf498\uf79aﮜ\uf09e펠캢쒤펦\udaa8薪슬\uddae횰鲲슴\ud8b6쮸\udfba춼춾껀ꃂꃄ듆뫈ꋊꏌ꣎볐뿒䀹\ue5d6\ue9d8\uebda\uebdc\uf0de賠苢賤触", num));
				num2 = 20;
				continue;
				IL_03AC:
				text = A_0.GetAttribute(ClipboardData.b("፰ᱲŴͶᙸᙺ㭼ൾ\uee80\uee82톄\ue286\uf188ﾊ", num), ClipboardData.b("ᥰݲŴݶ䍸呺剼౾\ue280\ueb82\ue084\uea86\ue888\uf88aꎌ\ue08e\ue190\uf692ﮔ\uef96\uf498\uf79aﮜ\uf09e펠캢쒤펦\udaa8薪슬\uddae횰鲲슴\ud8b6쮸\udfba춼춾껀ꃂꃄ듆뫈ꋊꏌ꣎볐뿒䀹\ue5d6\ue9d8\uebda\uebdc\uf0de賠苢賤触", num));
				num2 = 25;
				continue;
				IL_03ED:
				text = A_0.GetAttribute(ClipboardData.b("Ͱ\u1a72ቴὶ൸㵺\u0f7cၾ\uec80힂\ue084ﾆﶈ", num), ClipboardData.b("ᥰݲŴݶ䍸呺剼౾\ue280\ueb82\ue084\uea86\ue888\uf88aꎌ\ue08e\ue190\uf692ﮔ\uef96\uf498\uf79aﮜ\uf09e펠캢쒤펦\udaa8薪슬\uddae횰鲲슴\ud8b6쮸\udfba춼춾껀ꃂꃄ듆뫈ꋊꏌ꣎볐뿒䀹\ue5d6\ue9d8\uebda\uebdc\uf0de賠苢賤触", num));
				num2 = 14;
				continue;
				IL_0431:
				text = A_0.GetAttribute(ClipboardData.b("ݰᙲݴͶ㡸ᕺṼ\u177e\uee80\uf182", num), ClipboardData.b("ᥰݲŴݶ䍸呺剼౾\ue280\ueb82\ue084\uea86\ue888\uf88aꎌ\ue08e\ue190\uf692ﮔ\uef96\uf498\uf79aﮜ\uf09e펠캢쒤펦\udaa8薪슬\uddae횰鲲슴\ud8b6쮸\udfba춼춾껀ꃂꃄ듆뫈ꋊꏌ꣎볐뿒䀹\ue5d6\ue9d8\uebda\uebdc\uf0de賠苢賤触", num));
				num2 = 3;
				continue;
				IL_048A:
				text = A_0.GetAttribute(ClipboardData.b("հᅲᥴݶⅸ⡺ർ\u1a7e\ue280", num), ClipboardData.b("ᥰݲŴݶ䍸呺剼౾\ue280\ueb82\ue084\uea86\ue888\uf88aꎌ\ue08e\ue190\uf692ﮔ\uef96\uf498\uf79aﮜ\uf09e펠캢쒤펦\udaa8薪슬\uddae횰鲲슴\ud8b6쮸\udfba춼춾껀ꃂꃄ듆뫈ꋊꏌ꣎볐뿒䀹\ue5d6\ue9d8\uebda\uebdc\uf0de賠苢賤触", num));
				num2 = 6;
			}
		}
	}

	// Token: 0x06001EAA RID: 7850 RVA: 0x001EDE30 File Offset: 0x001ECE30
	private void ᜃ(RowFormat.TablePositioning A_0, string A_1)
	{
		int num = 16;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!(A_1 == ClipboardData.b("ɵᵷɹࡻ", num)))
				{
					num2 = 1;
					continue;
				}
				goto IL_00AF;
			case 1:
				num2 = 3;
				continue;
			case 2:
				num2 = 6;
				continue;
			case 3:
				goto IL_0085;
			case 4:
				num2 = 0;
				continue;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 6:
				if (!(A_1 == ClipboardData.b("ٵ\u1977ᵹ\u197b", num)))
				{
					num2 = 4;
					continue;
				}
				goto IL_006B;
			}
			if (true)
			{
			}
			if (A_1 == null)
			{
				goto IL_00E5;
			}
			num2 = 2;
		}
		IL_006B:
		A_0.VertRelationTo = VerticalRelation.Page;
		return;
		IL_0085:
		goto IL_00E5;
		IL_00AF:
		A_0.VertRelationTo = VerticalRelation.Paragraph;
		return;
		IL_00E5:
		A_0.VertRelationTo = VerticalRelation.Margin;
	}

	// Token: 0x06001EAB RID: 7851 RVA: 0x001EDF2C File Offset: 0x001ECF2C
	private void ᜂ(RowFormat.TablePositioning A_0, string A_1)
	{
		int num = 13;
		if (true)
		{
		}
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 4;
				continue;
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
					break;
				}
				break;
			case 2:
				num2 = 6;
				continue;
			case 3:
				if (!(A_1 == ClipboardData.b("Ͳᑴၶᱸ", num)))
				{
					num2 = 2;
					continue;
				}
				goto IL_006B;
			case 4:
				goto IL_0085;
			case 5:
				num2 = 3;
				continue;
			case 6:
				if (!(A_1 == ClipboardData.b("ṲᑴնṸቺ፼", num)))
				{
					num2 = 0;
					continue;
				}
				goto IL_00AF;
			}
			if (A_1 == null)
			{
				goto IL_00E5;
			}
			num2 = 5;
		}
		IL_006B:
		A_0.HorizRelationTo = HorizontalRelation.Page;
		return;
		IL_0085:
		goto IL_00E5;
		IL_00AF:
		A_0.HorizRelationTo = HorizontalRelation.Margin;
		return;
		IL_00E5:
		A_0.HorizRelationTo = HorizontalRelation.Column;
	}

	// Token: 0x06001EAC RID: 7852 RVA: 0x001EE028 File Offset: 0x001ED028
	private void ᜁ(RowFormat.TablePositioning A_0, string A_1)
	{
		int num = 7;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 2;
				continue;
			case 1:
				num2 = 7;
				continue;
			case 2:
				if (!(A_1 == ClipboardData.b("\u0e6c੮ὰݲ\u1074ն", num)))
				{
					num2 = 4;
					continue;
				}
				goto IL_00A2;
			case 4:
				num2 = 9;
				continue;
			case 5:
				num2 = 8;
				continue;
			case 6:
				if (!(A_1 == ClipboardData.b("ѬŮɰ\u1a72ᅴቶ", num)))
				{
					num2 = 5;
					continue;
				}
				goto IL_0101;
			case 7:
				goto IL_0067;
			case 8:
				if (!(A_1 == ClipboardData.b("ɬ\u1a6eհrᱴ፶ᱸ", num)))
				{
					num2 = 0;
					continue;
				}
				goto IL_0057;
			case 9:
				if (!(A_1 == ClipboardData.b("Ὤٮᙰ\u1b72Ŵ", num)))
				{
					num2 = 1;
					continue;
				}
				goto IL_0109;
			case 10:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0067;
				default:
					if (false)
					{
					}
					num2 = 6;
					continue;
				}
				break;
			}
			if (A_1 == null)
			{
				goto IL_0173;
			}
			num2 = 10;
		}
		IL_0057:
		A_0.HorizPositionAbs = HorizontalPosition.Outside;
		return;
		IL_0067:
		if (true)
		{
		}
		goto IL_0173;
		IL_00A2:
		A_0.HorizPositionAbs = HorizontalPosition.Center;
		return;
		IL_0101:
		A_0.HorizPositionAbs = HorizontalPosition.Inside;
		return;
		IL_0109:
		A_0.HorizPositionAbs = HorizontalPosition.Right;
		return;
		IL_0173:
		A_0.HorizPositionAbs = HorizontalPosition.Left;
	}

	// Token: 0x06001EAD RID: 7853 RVA: 0x001EE1B0 File Offset: 0x001ED1B0
	private void ᜀ(RowFormat.TablePositioning A_0, string A_1)
	{
		int num = 13;
		int num2 = 8;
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
				case 0:
					num2 = 7;
					continue;
				case 1:
					num2 = 2;
					continue;
				case 2:
					goto IL_008B;
				case 3:
					goto IL_0179;
				case 4:
					if (!(A_1 == ClipboardData.b("\u1072\u1074\u1976൸Ṻ\u0f7c", num)))
					{
						num2 = 3;
						continue;
					}
					goto IL_0102;
				case 5:
					if (!(A_1 == ClipboardData.b("\u1a72᭴Ѷၸὺ\u187c", num)))
					{
						if (true)
						{
						}
						num2 = 11;
						continue;
					}
					goto IL_017B;
				case 6:
					if (!(A_1 == ClipboardData.b("ᅲ\u1a74Ͷ൸ᑺၼ", num)))
					{
						num2 = 0;
						continue;
					}
					goto IL_00C1;
				case 7:
					if (!(A_1 == ClipboardData.b("ݲ\u1a74ݶ", num)))
					{
						num2 = 1;
						continue;
					}
					goto IL_010A;
				case 9:
					num2 = 4;
					continue;
				case 10:
					num2 = 5;
					continue;
				case 11:
					num2 = 12;
					continue;
				case 12:
					if (!(A_1 == ClipboardData.b("ᱲtͶ\u0a78ቺ\u197c\u1a7e", num)))
					{
						num2 = 9;
						continue;
					}
					goto IL_007B;
				}
				if (A_1 != null)
				{
					num2 = 10;
					continue;
				}
				goto IL_01B7;
			}
			IL_0179:
			num2 = 6;
		}
		IL_007B:
		A_0.VertPositionAbs = VerticalPosition.Outside;
		return;
		IL_008B:
		goto IL_01B7;
		IL_00C1:
		A_0.VertPositionAbs = VerticalPosition.Bottom;
		return;
		IL_0102:
		A_0.VertPositionAbs = VerticalPosition.Center;
		return;
		IL_010A:
		A_0.VertPositionAbs = VerticalPosition.Top;
		return;
		IL_017B:
		A_0.VertPositionAbs = VerticalPosition.Inside;
		return;
		IL_01B7:
		A_0.VertPositionAbs = VerticalPosition.None;
	}

	// Token: 0x06001EAE RID: 7854 RVA: 0x001EE37C File Offset: 0x001ED37C
	private void ᜁ(XmlReader A_0, RowFormat A_1)
	{
		int num = 14;
		for (;;)
		{
			string attribute = A_0.GetAttribute(ClipboardData.b("ታήᑷᙹ", num), ClipboardData.b("ᱳɵ౷\u0a79䙻兽꽿\uf181\ue783\uee85\ued87\ue789\ued8bﶍ뺏\ufd91\ue493\uf395\uf697\ue299\uf19b\uf29d욟춡횣쮥즧\udea9\udfab肭\udfaf삱펳馵쾷햹캻\udabd낿냁ꯃꗅ귇막뿋ꟍ뻏뗑맓뫕\uf7d7\ue8d9\uecdb\ueedd훟췡解蟥臧蓩", num));
			string attribute2 = A_0.GetAttribute(ClipboardData.b("ɳ\u1775ᑷ", num), ClipboardData.b("ᱳɵ౷\u0a79䙻兽꽿\uf181\ue783\uee85\ued87\ue789\ued8bﶍ뺏\ufd91\ue493\uf395\uf697\ue299\uf19b\uf29d욟춡횣쮥즧\udea9\udfab肭\udfaf삱펳馵쾷햹캻\udabd낿냁ꯃꗅ귇막뿋ꟍ뻏뗑맓뫕\uf7d7\ue8d9\uecdb\ueedd훟췡解蟥臧蓩", num));
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_012E;
				case 1:
					return;
				case 2:
					num2 = 6;
					continue;
				case 3:
					if (attribute2 != null)
					{
						num2 = 7;
						continue;
					}
					goto IL_012E;
				case 4:
					goto IL_00F8;
				case 5:
					if (attribute != null)
					{
						goto IL_013C;
					}
					return;
				case 6:
					if (!(attribute == ClipboardData.b("ᕳ\u0375౷ᕹ", num)))
					{
						A_1.BackColor = this.ᜃ(attribute);
						num2 = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_013C;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				case 7:
					A_1.TextureStyle = this.ᜉ(attribute2);
					num2 = 0;
					continue;
				}
				break;
				IL_012E:
				num2 = 5;
				continue;
				IL_013C:
				num2 = 2;
			}
		}
		IL_00F8:
		A_1.BackColor = Color.Empty;
	}

	// Token: 0x06001EAF RID: 7855 RVA: 0x001EE4D8 File Offset: 0x001ED4D8
	private void ᜀ(XmlReader A_0, RowFormat A_1)
	{
		int num = 12;
		for (;;)
		{
			string attribute = A_0.GetAttribute(ClipboardData.b("ٱ൳ٵᵷ", num), ClipboardData.b("\u1a71sɵࡷ䁹卻兽\uf37f\ue181\uec83\ue385\ue587\ueb89ﾋꂍﾏ\ue291\uf193\uf895\ue097\uf799\uf09b\uf89d쾟킡즣장\udca7\ud9a9芫솭슯햱鮳솵ힷ좹\ud8bb캽늿귁ꟃꏅ믇막ꗋꃍ럏뿑룓崙\uead7\uead9\uecdb\ue8dd쿟迡藣迥蛧", num));
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_009B;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00BE;
					default:
						goto IL_00E1;
					}
					break;
				case 2:
					A_1.IsAutoResized = false;
					A_1.LayoutType = LayoutType.Fixed;
					num2 = 0;
					continue;
				case 3:
					if (true)
					{
					}
					if (attribute == ClipboardData.b("፱ųɵ\u1777", num))
					{
						num2 = 1;
						continue;
					}
					num2 = 4;
					continue;
				case 4:
					if (attribute == ClipboardData.b("ᑱᵳ\u0e75ᵷṹ", num))
					{
						goto IL_00BE;
					}
					return;
				}
				break;
				IL_00BE:
				num2 = 2;
			}
		}
		IL_009B:
		return;
		IL_00E1:
		if (false)
		{
		}
		A_1.IsAutoResized = true;
		A_1.LayoutType = LayoutType.Auto;
	}

	// Token: 0x06001EB0 RID: 7856 RVA: 0x001EE5DC File Offset: 0x001ED5DC
	private void ᜀ(XmlReader A_0, Table A_1)
	{
		int num = 4;
		string attribute;
		for (;;)
		{
			attribute = A_0.GetAttribute(ClipboardData.b("ᱩ൫ɭ", num), ClipboardData.b("ɩᡫ\u1a6do䡱孳奵୷\u1979ᑻ᭽\ued7f\ue381\uf783ꢅ\ue787憎\ue98b\ue08d\ue88fﾑ\uf893\uf095\uf797\ue899\uf19bﾝ풟톡誣즥\udaa7충莫\ud9ad\udfaf삱킳욵쪷햹\udfbb\udbbd뎿뇁귃\ua8c5꿇Ꟊꃋ\ue1cd\ue2cf\ue2d1\ue4d3\ue0d5\uf7d7럙뷛럝軟", num));
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00B9;
				case 1:
					if (this.ᜈ().ContainsKey(attribute))
					{
						num2 = 7;
						continue;
					}
					goto IL_0098;
				case 2:
					goto IL_0098;
				case 3:
					goto IL_00BB;
				case 4:
					if (true)
					{
					}
					if (this.ᜄ.Styles.FindByName(this.ᜈ()[attribute], StyleType.TableStyle) != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_0098;
				case 5:
					if (!string.IsNullOrEmpty(attribute))
					{
						num2 = 6;
						continue;
					}
					goto IL_0098;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00BB;
					}
					if (false)
					{
					}
					num2 = 1;
					continue;
				case 7:
					num2 = 4;
					continue;
				case 8:
					if (this.ᜉ)
					{
						num2 = 0;
						continue;
					}
					goto IL_0152;
				}
				break;
				IL_0098:
				num2 = 8;
				continue;
				IL_00BB:
				A_1.ᜀ(this.ᜈ()[attribute]);
				num2 = 2;
			}
		}
		IL_00B9:
		A_1.TrackTblFormat.StyleName = attribute;
		return;
		IL_0152:
		A_1.DocxTableFormat.StyleName = attribute;
	}

	// Token: 0x06001EB1 RID: 7857 RVA: 0x001EE748 File Offset: 0x001ED748
	private RowFormat ᜂ(IDocumentObject A_0)
	{
		RowFormat rowFormat;
		for (;;)
		{
			IL_0040:
			rowFormat = null;
			Table table = null;
			for (;;)
			{
				IL_0044:
				if (true)
				{
				}
				int num = 12;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return rowFormat;
					case 1:
						table = A_0 as Table;
						num = 6;
						continue;
					case 2:
						if (!rowFormat.HasKey(107))
						{
							num = 9;
							continue;
						}
						return rowFormat;
					case 3:
						rowFormat = table.TrackTblFormat.Format;
						num = 0;
						continue;
					case 4:
						return rowFormat;
					case 5:
						if (A_0 is TableRow)
						{
							num = 11;
							continue;
						}
						return rowFormat;
					case 6:
						if (this.ᜉ)
						{
							num = 3;
							continue;
						}
						rowFormat = table.DocxTableFormat.Format;
						num = 2;
						continue;
					case 7:
						rowFormat = (A_0 as TableRow).TrackRowFormat;
						num = 8;
						continue;
					case 8:
						return rowFormat;
					case 9:
						rowFormat.RowIndent = float.MinValue;
						num = 4;
						continue;
					case 10:
						if (this.ᜇ)
						{
							num = 7;
							continue;
						}
						rowFormat = (A_0 as TableRow).RowFormat;
						num = 13;
						continue;
					case 11:
						table = (A_0 as TableRow).OwnerTable;
						num = 10;
						continue;
					case 12:
						if (A_0 is Table)
						{
							num = 1;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0044;
						default:
							if (false)
							{
							}
							num = 5;
							continue;
						}
						break;
					case 13:
						return rowFormat;
					}
					goto IL_0040;
				}
			}
		}
		return rowFormat;
	}

	// Token: 0x06001EB2 RID: 7858 RVA: 0x001EE8F4 File Offset: 0x001ED8F4
	private void ᜀ(XmlReader A_0, Table A_1, bool A_2)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			int num2 = 6;
			for (;;)
			{
				bool flag;
				List<float> list;
				List<float> list2;
				string localName2;
				switch (num2)
				{
				case 0:
					goto IL_0187;
				case 1:
					if (!A_2)
					{
						num2 = 23;
						continue;
					}
					num2 = 24;
					continue;
				case 2:
					num2 = 17;
					continue;
				case 3:
					if (A_0.NodeType != XmlNodeType.EndElement)
					{
						num2 = 28;
						continue;
					}
					return;
				case 4:
					goto IL_00D4;
				case 5:
					num2 = 19;
					continue;
				case 7:
					goto IL_02C3;
				case 8:
					if (!flag)
					{
						num2 = 9;
						continue;
					}
					goto IL_0203;
				case 9:
					A_0.Read();
					num2 = 10;
					continue;
				case 10:
					goto IL_0203;
				case 11:
					goto IL_0203;
				case 12:
					goto IL_0260;
				case 13:
				{
					string attribute;
					if (!string.IsNullOrEmpty(attribute))
					{
						num2 = 20;
						continue;
					}
					goto IL_00D4;
				}
				case 14:
					goto IL_0182;
				case 15:
					list = A_1.TableGrid;
					goto IL_02C5;
				case 16:
					goto IL_0187;
				case 17:
					goto IL_00D4;
				case 18:
					if (!(A_0.LocalName == ClipboardData.b("ṩ\u0e6bɭ㝯qᵳት㭷ቹᵻၽ\ue77f\ue781", num)))
					{
						num2 = 7;
						continue;
					}
					goto IL_0134;
				case 19:
				{
					string localName;
					if (!(localName == ClipboardData.b("൩ṫݭᑯㅱ\u1b73\u1a75", num)))
					{
						num2 = 21;
						continue;
					}
					if (true)
					{
					}
					string attribute = A_0.GetAttribute(ClipboardData.b("ᵩ", num), ClipboardData.b("ɩᡫ\u1a6do䡱孳奵୷\u1979ᑻ᭽\ued7f\ue381\uf783ꢅ\ue787憎\ue98b\ue08d\ue88fﾑ\uf893\uf095\uf797\ue899\uf19bﾝ풟톡誣즥\udaa7충莫\ud9ad\udfaf삱킳욵쪷햹\udfbb\udbbd뎿뇁귃\ua8c5꿇Ꟊꃋ\ue1cd\ue2cf\ue2d1\ue4d3\ue0d5\uf7d7럙뷛럝軟", num));
					num2 = 13;
					continue;
				}
				case 20:
				{
					float num3 = list2[list2.Count - 1];
					string attribute;
					list2.Add(float.Parse(attribute) + num3);
					A_1._ColumnWidths.Add(float.Parse(attribute));
					num2 = 4;
					continue;
				}
				case 21:
					num2 = 29;
					continue;
				case 22:
					num2 = 18;
					continue;
				case 23:
					num2 = 15;
					continue;
				case 24:
					list = A_1.TrackTableGrid;
					goto IL_02C5;
				case 25:
					num2 = 27;
					continue;
				case 26:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 25;
						continue;
					}
					A_0.Read();
					num2 = 11;
					continue;
				case 27:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_00D4;
				}
				case 28:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0182;
					default:
						if (false)
						{
						}
						num2 = 30;
						continue;
					}
					break;
				case 29:
				{
					string localName;
					if (!(localName == ClipboardData.b("ṩ\u0e6bɭ㝯qᵳት㭷ቹᵻၽ\ue77f\ue781", num)))
					{
						num2 = 2;
						continue;
					}
					A_1.TrackTableGrid.Add(0f);
					this.ᜀ(A_0, A_1, true);
					num2 = 14;
					continue;
				}
				case 30:
					if (!(A_0.LocalName != localName2))
					{
						num2 = 12;
						continue;
					}
					flag = false;
					num2 = 26;
					continue;
				}
				if (!(A_0.LocalName == ClipboardData.b("ṩ\u0e6bɭ㝯qᵳት", num)))
				{
					num2 = 22;
					continue;
				}
				goto IL_0134;
				IL_00D4:
				num2 = 8;
				continue;
				IL_0182:
				goto IL_00D4;
				IL_0134:
				localName2 = A_0.LocalName;
				flag = false;
				num2 = 1;
				continue;
				IL_0187:
				num2 = 3;
				continue;
				IL_0203:
				this.ᜀ(A_0);
				num2 = 0;
				continue;
				IL_02C5:
				list2 = list;
				A_0.Read();
				this.ᜀ(A_0);
				num2 = 16;
			}
			IL_0260:
			return;
			IL_02C3:
			throw new XmlException(ClipboardData.b("ṩ൫౭ᱯ\u1771味ᅵ\u0a77፹\u187b", num));
		}
		}
	}

	// Token: 0x06001EB3 RID: 7859 RVA: 0x001EED08 File Offset: 0x001EDD08
	private ITable ᜁ(IDocumentObject A_0)
	{
		ITable table;
		for (;;)
		{
			table = null;
			int num = 6;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_013E;
				case 1:
					if (A_0 is spr\u1AE7)
					{
						num = 11;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00CF;
					default:
						if (false)
						{
						}
						table = this.ᜄ.LastSection.AddTable();
						num = 4;
						continue;
					}
					break;
				case 2:
					goto IL_013E;
				case 3:
					if (this.\u1712() != null)
					{
						num = 5;
						continue;
					}
					return table;
				case 4:
					goto IL_013E;
				case 5:
					if (true)
					{
					}
					num = 17;
					continue;
				case 6:
					if (A_0 is HeaderFooter)
					{
						num = 13;
						continue;
					}
					goto IL_00CF;
				case 7:
					return table;
				case 8:
					this.\u1712().IsFieldRange = true;
					this.ᜀ(table as Table);
					num = 7;
					continue;
				case 9:
					table = (A_0 as Comment).Body.AddTable();
					num = 2;
					continue;
				case 10:
					if (A_0 is Comment)
					{
						num = 9;
						continue;
					}
					num = 1;
					continue;
				case 11:
					table = (A_0 as spr\u1AE7).ᜆ().ᜂ().AddTable();
					num = 14;
					continue;
				case 12:
					table = (A_0 as Footnote).TextBody.AddTable();
					num = 0;
					continue;
				case 13:
					table = (A_0 as HeaderFooter).AddTable();
					num = 15;
					continue;
				case 14:
					goto IL_013E;
				case 15:
					goto IL_013E;
				case 16:
					if (A_0 is Footnote)
					{
						num = 12;
						continue;
					}
					num = 10;
					continue;
				case 17:
					if (!this.\u1712().IsFieldRange)
					{
						num = 8;
						continue;
					}
					return table;
				}
				break;
				IL_00CF:
				num = 16;
				continue;
				IL_013E:
				num = 3;
			}
		}
		return table;
	}

	// Token: 0x06001EB4 RID: 7860 RVA: 0x001EEF34 File Offset: 0x001EDF34
	private void ᜀ(IDocumentObject A_0, IDocumentObject A_1)
	{
		int num = 26;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 20;
				continue;
			case 1:
				if (this.\u1712() != null)
				{
					num = 8;
					continue;
				}
				return;
			case 2:
				(A_0 as Comment).Body.Items.Remove(A_1);
				num = 29;
				continue;
			case 3:
				num = 25;
				continue;
			case 4:
				return;
			case 5:
				if (A_0 is spr\u1AE7)
				{
					num = 3;
					continue;
				}
				goto IL_00A6;
			case 6:
				num = 10;
				continue;
			case 7:
				this.\u1712().Range.ᜁ().Remove(A_1);
				num = 4;
				continue;
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01E4;
				default:
					if (false)
					{
					}
					num = 27;
					continue;
				}
				break;
			case 9:
				if (this.\u1712().Range.ᜁ().Contains(A_1))
				{
					num = 7;
					continue;
				}
				return;
			case 10:
				if ((A_0 as HeaderFooter).Items.Contains(A_1))
				{
					num = 17;
					continue;
				}
				goto IL_0307;
			case 11:
				goto IL_0260;
			case 12:
				goto IL_0260;
			case 13:
				goto IL_0260;
			case 14:
				(A_0 as spr\u1AE7).ᜆ().ᜂ().Items.Remove(A_1);
				num = 15;
				continue;
			case 15:
				goto IL_0260;
			case 16:
				if (true)
				{
				}
				this.ᜄ.LastSection.Body.Items.Remove(A_1);
				num = 11;
				continue;
			case 17:
				(A_0 as HeaderFooter).Items.Remove(A_1);
				num = 13;
				continue;
			case 18:
				if ((A_0 as Comment).Body.Items.Contains(A_1))
				{
					num = 2;
					continue;
				}
				goto IL_035D;
			case 19:
				if (A_0 is Footnote)
				{
					num = 0;
					continue;
				}
				goto IL_02AC;
			case 20:
				if ((A_0 as Footnote).TextBody.Items.Contains(A_1))
				{
					num = 22;
					continue;
				}
				goto IL_02AC;
			case 21:
				num = 18;
				continue;
			case 22:
				(A_0 as Footnote).TextBody.Items.Remove(A_1);
				num = 12;
				continue;
			case 23:
				if (this.ᜄ.LastSection.Body.Items.Contains(A_1))
				{
					num = 16;
					continue;
				}
				goto IL_0260;
			case 24:
				goto IL_01E4;
			case 25:
				if ((A_0 as spr\u1AE7).ᜆ().ᜂ().Items.Contains(A_1))
				{
					num = 14;
					continue;
				}
				goto IL_00A6;
			case 27:
				if (this.\u1712().IsFieldRange)
				{
					num = 24;
					continue;
				}
				return;
			case 28:
				if (A_0 is Comment)
				{
					num = 21;
					continue;
				}
				goto IL_035D;
			case 29:
				goto IL_0260;
			}
			if (A_0 is HeaderFooter)
			{
				num = 6;
				continue;
			}
			goto IL_0307;
			IL_00A6:
			num = 23;
			continue;
			IL_01E4:
			num = 9;
			continue;
			IL_0260:
			num = 1;
			continue;
			IL_02AC:
			num = 28;
			continue;
			IL_0307:
			num = 19;
			continue;
			IL_035D:
			num = 5;
		}
	}

	// Token: 0x06001EB5 RID: 7861 RVA: 0x001EF2F0 File Offset: 0x001EE2F0
	private void ᜀ(DocumentObject A_0)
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
		this.\u1712().Range.ᜁ().Add(A_0);
	}

	// Token: 0x06001EB6 RID: 7862 RVA: 0x001EF344 File Offset: 0x001EE344
	private void ᜍ(XmlReader A_0, ParagraphItemCollection A_1)
	{
		int num = 14;
		switch (0)
		{
		default:
			for (;;)
			{
				string attribute = A_0.GetAttribute(ClipboardData.b("ᵳት", num), ClipboardData.b("ᱳɵ౷\u0a79䙻兽꽿\uf181\ue783\uee85\ued87\ue789\ued8bﶍ뺏\ufd91\ue493\uf395\uf697\ue299\uf19b\uf29d욟춡횣쮥즧\udea9\udfab肭\udfaf삱펳馵ힷ\udcb9\udabbힽꎿꟁ胃꧅ꯇ뿉ꇋꯍ뻏ꛑﯓ\ue4d5\ue8d7\uead9\ueadb\uf1dd鋟蟡裣蟥鳧菩菫胭華髱鷳蛵请", num));
				string attribute2 = A_0.GetAttribute(ClipboardData.b("ᕳᡵ᭷ቹ፻౽", num), ClipboardData.b("ᱳɵ౷\u0a79䙻兽꽿\uf181\ue783\uee85\ued87\ue789\ued8bﶍ뺏\ufd91\ue493\uf395\uf697\ue299\uf19b\uf29d욟춡횣쮥즧\udea9\udfab肭\udfaf삱펳馵쾷햹캻\udabd낿냁ꯃꗅ귇막뿋ꟍ뻏뗑맓뫕\uf7d7\ue8d9\uecdb\ueedd훟췡解蟥臧蓩", num));
				int num2 = 0;
				for (;;)
				{
					Hyperlink hyperlink;
					Field field;
					switch (num2)
					{
					case 0:
						if (attribute == null)
						{
							num2 = 11;
							continue;
						}
						goto IL_014C;
					case 1:
					{
						bool flag = this.ᜌ()[attribute];
						num2 = 5;
						continue;
					}
					case 2:
						num2 = 12;
						continue;
					case 3:
					{
						DictionaryEntry dictionaryEntry;
						if (dictionaryEntry.Key != null)
						{
							num2 = 2;
							continue;
						}
						return;
					}
					case 4:
						goto IL_027C;
					case 5:
					{
						bool flag;
						if (!flag)
						{
							num2 = 18;
							continue;
						}
						goto IL_027C;
					}
					case 6:
						hyperlink.Type = HyperlinkType.Bookmark;
						hyperlink.BookmarkName = attribute2;
						this.ᜀ(field, A_1);
						num2 = 10;
						continue;
					case 7:
						goto IL_0373;
					case 8:
						if (this.ᜎ.ContainsKey(attribute))
						{
							num2 = 1;
							continue;
						}
						goto IL_027C;
					case 9:
					{
						string text;
						if (text.StartsWith(ClipboardData.b("坳", num)))
						{
							goto IL_03FA;
						}
						field.m_fieldValue = ClipboardData.b("噳", num) + text.Replace(ClipboardData.b("⡳", num), ClipboardData.b("⡳⩵", num)) + ClipboardData.b("噳", num);
						num2 = 19;
						continue;
					}
					case 10:
						goto IL_027C;
					case 11:
						num2 = 16;
						continue;
					case 12:
					{
						DictionaryEntry dictionaryEntry;
						if (dictionaryEntry.Key.ToString() != ClipboardData.b("ᱳɵ౷\u0a79䙻兽꽿\uf181\ue783\uee85\ued87\ue789\ued8bﶍ뺏\ufd91\ue493\uf395\uf697\ue299\uf19b\uf29d욟춡횣쮥즧\udea9\udfab肭\udfaf삱펳馵ힷ\udcb9\udabbힽꎿꟁ胃꧅ꯇ뿉ꇋꯍ뻏ꛑﯓ\ue4d5\ue8d7\uead9\ueadb\uf1dd鋟蟡裣蟥鳧菩菫胭華髱鷳蛵请헹铻蟽烿朁瘃樅愇搉朋", num))
						{
							num2 = 15;
							continue;
						}
						this.ᜀ(field, A_1);
						string text = (string)dictionaryEntry.Value;
						num2 = 9;
						continue;
					}
					case 13:
					{
						hyperlink.Type = HyperlinkType.Bookmark;
						string text;
						hyperlink.BookmarkName = text.Replace(ClipboardData.b("坳", num), string.Empty);
						num2 = 23;
						continue;
					}
					case 14:
					{
						if (attribute == null)
						{
							num2 = 6;
							continue;
						}
						DictionaryEntry dictionaryEntry = this.ᜬ(attribute);
						num2 = 3;
						continue;
					}
					case 15:
						goto IL_03B9;
					case 16:
						if (attribute2 != null)
						{
							goto IL_014C;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03FA;
						default:
							if (false)
							{
							}
							num2 = 7;
							continue;
						}
						break;
					case 17:
						if (A_0.LocalName.ToLower() == ClipboardData.b("ᱳ\u0f75ࡷό\u0e7bች\ue97f\uec81\uef83", num))
						{
							num2 = 20;
							continue;
						}
						return;
					case 18:
						field.IsLocal = true;
						num2 = 4;
						continue;
					case 19:
						if (this.ᜏ != null)
						{
							num2 = 22;
							continue;
						}
						goto IL_027C;
					case 20:
					{
						this.ᜌ(A_0, A_1);
						FieldMark fieldMark = new FieldMark(this.ᜄ, FieldMarkType.FieldEnd);
						this.ᜀ(fieldMark, A_1);
						field.End = fieldMark;
						num2 = 21;
						continue;
					}
					case 21:
						goto IL_024F;
					case 22:
						num2 = 8;
						continue;
					case 23:
						goto IL_027C;
					}
					break;
					IL_014C:
					field = new Field(this.ᜄ);
					field.Type = FieldType.FieldHyperlink;
					hyperlink = new Hyperlink(field);
					num2 = 14;
					continue;
					IL_027C:
					FieldMark fieldMark2 = new FieldMark(this.ᜄ, FieldMarkType.FieldSeparator);
					this.ᜀ(fieldMark2, A_1);
					field.Separator = fieldMark2;
					num2 = 17;
					continue;
					IL_03FA:
					num2 = 13;
				}
			}
			IL_024F:
			return;
			IL_0373:
			if (true)
			{
			}
			return;
			IL_03B9:
			return;
		}
	}

	// Token: 0x06001EB7 RID: 7863 RVA: 0x001EF75C File Offset: 0x001EE75C
	private DictionaryEntry ᜬ(string A_0)
	{
		int num = 3;
		int num2 = 2;
		DictionaryEntry dictionaryEntry;
		for (;;)
		{
			Dictionary<string, DictionaryEntry> dictionary;
			string text;
			string text2;
			switch (num2)
			{
			case 0:
				goto IL_0295;
			case 1:
				num2 = 27;
				continue;
			case 3:
				if (dictionary.ContainsKey(A_0))
				{
					num2 = 26;
					continue;
				}
				return dictionaryEntry;
			case 4:
				num2 = 3;
				continue;
			case 5:
				goto IL_017F;
			case 6:
				if (true)
				{
				}
				if (this.ᜋ.StartsWith(ClipboardData.b("ཨѪɬ\u1b6eᑰŲ", num)))
				{
					num2 = 5;
					continue;
				}
				num2 = 14;
				continue;
			case 7:
				if (this.ᜎ.ContainsKey(A_0))
				{
					goto IL_0208;
				}
				return dictionaryEntry;
			case 8:
				num2 = 6;
				continue;
			case 9:
				if (!this.ᜋ.StartsWith(ClipboardData.b("ཨѪɬ\u1b6eᑰŲ", num)))
				{
					num2 = 23;
					continue;
				}
				goto IL_0259;
			case 10:
				text = ClipboardData.b("੨ѪlɮᑰᵲŴѶ坸ͺၼ\u137e꾀\uf182\ue084\ueb86愈", num);
				num2 = 21;
				continue;
			case 11:
				if (!this.ᜋ.StartsWith(ClipboardData.b("੨ѪlɮᑰᵲŴѶ", num)))
				{
					num2 = 19;
					continue;
				}
				goto IL_0259;
			case 12:
				if (!this.ᜋ.StartsWith(ClipboardData.b("Ũ\u0e6a౬୮ᑰŲ", num)))
				{
					num2 = 8;
					continue;
				}
				goto IL_017F;
			case 13:
				if (this.\u1717)
				{
					num2 = 15;
					continue;
				}
				num2 = 7;
				continue;
			case 14:
				if (this.ᜋ.StartsWith(ClipboardData.b("੨ѪlɮᑰᵲŴѶ", num)))
				{
					num2 = 10;
					continue;
				}
				num2 = 17;
				continue;
			case 15:
				goto IL_0259;
			case 16:
				text2 = ClipboardData.b("ཨѪɬ\u1b6eὰᱲŴቶ\u0a78啺ռቾ\ued80궂\uf784\ue286\ue588\uf88a", num);
				goto IL_01BF;
			case 17:
				if (!this.\u1717)
				{
					num2 = 1;
					continue;
				}
				num2 = 16;
				continue;
			case 18:
				return dictionaryEntry;
			case 19:
				num2 = 13;
				continue;
			case 20:
				num2 = 9;
				continue;
			case 21:
				goto IL_0295;
			case 22:
				if (dictionary != null)
				{
					num2 = 4;
					continue;
				}
				return dictionaryEntry;
			case 23:
				num2 = 11;
				continue;
			case 24:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0208;
				default:
					if (false)
					{
					}
					goto IL_0295;
				}
				break;
			case 25:
				return dictionaryEntry;
			case 26:
				dictionaryEntry = dictionary[A_0];
				num2 = 25;
				continue;
			case 27:
				text2 = ClipboardData.b("౨ժ६ŮṰݲ\u1074Ѷ坸ͺၼ\u137e꾀\uf182\ue084\ueb86愈", num);
				goto IL_01BF;
			case 28:
				dictionaryEntry = this.ᜎ[A_0];
				num2 = 18;
				continue;
			}
			if (!this.ᜋ.StartsWith(ClipboardData.b("Ũ\u0e6a౬୮ᑰŲ", num)))
			{
				num2 = 20;
				continue;
			}
			goto IL_0259;
			IL_017F:
			text = this.ᜋ;
			num2 = 0;
			continue;
			IL_01BF:
			text = text2;
			num2 = 24;
			continue;
			IL_0208:
			num2 = 28;
			continue;
			IL_0259:
			text = string.Empty;
			num2 = 12;
			continue;
			IL_0295:
			dictionary = this.ᜅ(text);
			num2 = 22;
		}
		return dictionaryEntry;
	}

	// Token: 0x06001EB8 RID: 7864 RVA: 0x001EFAE8 File Offset: 0x001EEAE8
	private void ᜌ(XmlReader A_0, ParagraphItemCollection A_1)
	{
		int num = 12;
		for (;;)
		{
			A_0.MoveToElement();
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!(A_0.LocalName != ClipboardData.b("\u1a71൳ٵᵷࡹၻ\u177d\uee7f\ue981", num)))
					{
						num2 = 1;
						continue;
					}
					this.ᜈ(A_0, A_1);
					A_0.Read();
					this.ᜀ(A_0);
					num2 = 6;
					continue;
				case 1:
					goto IL_00FA;
				case 2:
					goto IL_0066;
				case 3:
					goto IL_00C6;
				case 4:
					if (A_0.LocalName != ClipboardData.b("\u1a71൳ٵᵷࡹၻ\u177d\uee7f\ue981", num))
					{
						num2 = 2;
						continue;
					}
					num2 = 7;
					continue;
				case 5:
					return;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B2;
					default:
						if (false)
						{
						}
						goto IL_00C6;
					}
					break;
				case 7:
					if (true)
					{
					}
					if (A_0.IsEmptyElement)
					{
						num2 = 5;
						continue;
					}
					A_0.Read();
					this.ᜀ(A_0);
					num2 = 3;
					continue;
				}
				break;
				IL_00C6:
				num2 = 0;
			}
		}
		IL_0066:
		IL_00B2:
		throw new XmlException(ClipboardData.b("\u1a71൳ٵᵷࡹၻ\u177d\uee7f\ue981", num));
		IL_00FA:
		this.\u1716 = null;
	}

	// Token: 0x06001EB9 RID: 7865 RVA: 0x001EFC3C File Offset: 0x001EEC3C
	private bool ᜋ(XmlReader A_0, ParagraphItemCollection A_1)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			Field field;
			FieldMark fieldMark;
			Paragraph paragraph;
			for (;;)
			{
				string text = A_0.GetAttribute(ClipboardData.b("ŧѩὫ\u1a6dɯ", num), ClipboardData.b("gṩᡫṭ䩯嵱孳յ᭷ቹ\u197b\u137d\ue17f\uf181ꪃ\ue985\uf887\uef89\ue28b\uf68dﶏﺑ\uf293秊\uea97\uf799ﶛ\uea9d펟財쮣풥쾧薩\udbab솭슯횱쒳쒵ힷ\ud9b9\ud9bb춽뎿ꯁ\uaac3ꇅꗇꛉ\ue3cbﳍ\ue0cf\ue2d1\ue2d3崙뗗믙뗛냝", num));
				int num2 = 15;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00D3;
					case 1:
						field.ApplyCharacterFormat(this.\u1716);
						num2 = 21;
						continue;
					case 2:
						if (this.\u1716 != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_0138;
					case 3:
						goto IL_0109;
					case 4:
						goto IL_03EF;
					case 5:
						if (field.Type == FieldType.FieldNext)
						{
							num2 = 6;
							continue;
						}
						fieldMark = new FieldMark(this.ᜄ, FieldMarkType.FieldSeparator);
						this.ᜁ(fieldMark, A_1);
						field.Separator = fieldMark;
						A_0.Read();
						num2 = 17;
						continue;
					case 6:
						paragraph = new Paragraph(this.ᜄ);
						this.\u1713().Push(field);
						this.\u171B = FieldCharType.SimpleField;
						A_0.Read();
						num2 = 13;
						continue;
					case 7:
						goto IL_03EF;
					case 8:
						goto IL_01DF;
					case 9:
						if (A_0.IsEmptyElement)
						{
							num2 = 18;
							continue;
						}
						num2 = 22;
						continue;
					case 10:
						this.\u1713().Push(field);
						this.\u171B = FieldCharType.SimpleField;
						A_0.Read();
						num2 = 4;
						continue;
					case 11:
						goto IL_029A;
					case 12:
						num2 = 24;
						continue;
					case 13:
						goto IL_00D3;
					case 14:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_042A;
						default:
							if (false)
							{
							}
							text = this.\u1716(A_0.ReadInnerXml());
							num2 = 25;
							continue;
						}
						break;
					case 15:
						if (string.IsNullOrEmpty(text))
						{
							num2 = 14;
							continue;
						}
						goto IL_032B;
					case 16:
						if (!(A_0.LocalName != ClipboardData.b("\u0e67٩\u086b㵭\u196fάѳ\u1a75ᵷ", num)))
						{
							num2 = 3;
							continue;
						}
						this.ᜈ(A_0, paragraph.Items);
						A_0.Read();
						this.ᜀ(A_0);
						num2 = 0;
						continue;
					case 17:
						goto IL_01DF;
					case 18:
						goto IL_0163;
					case 19:
						if (!(A_0.LocalName != ClipboardData.b("\u0e67٩\u086b㵭\u196fάѳ\u1a75ᵷ", num)))
						{
							num2 = 20;
							continue;
						}
						this.ᜈ(A_0, A_1);
						A_0.Read();
						this.ᜀ(A_0);
						num2 = 7;
						continue;
					case 20:
						goto IL_0425;
					case 21:
						goto IL_0138;
					case 22:
						if (field.Type == FieldType.FieldMergeField)
						{
							num2 = 10;
							continue;
						}
						num2 = 5;
						continue;
					case 23:
						if (A_0.LocalName != ClipboardData.b("\u0e67٩\u086b㵭\u196fάѳ\u1a75ᵷ", num))
						{
							num2 = 12;
							continue;
						}
						goto IL_042A;
					case 24:
						if (!(A_0.LocalName != ClipboardData.b("ᡧ", num)))
						{
							num2 = 11;
							continue;
						}
						this.ᜈ(A_0, A_1);
						A_0.Read();
						this.ᜀ(A_0);
						num2 = 8;
						continue;
					case 25:
						goto IL_032B;
					}
					break;
					IL_00D3:
					num2 = 16;
					continue;
					IL_0138:
					this.ᜁ(field, A_1);
					num2 = 9;
					continue;
					IL_01DF:
					num2 = 23;
					continue;
					IL_032B:
					field = this.ᜫ(text);
					field.ParseFieldCode(field.Code);
					num2 = 2;
					continue;
					IL_03EF:
					num2 = 19;
				}
			}
			IL_0109:
			field.m_formattingString = paragraph.Text;
			field.Text = paragraph.Text;
			this.\u1713().Pop();
			this.\u171B = FieldCharType.Unknown;
			return true;
			IL_0163:
			if (true)
			{
			}
			return false;
			IL_029A:
			goto IL_042A;
			IL_0425:
			this.\u1713().Pop();
			this.\u171B = FieldCharType.Unknown;
			return true;
			IL_042A:
			fieldMark = new FieldMark(this.ᜄ, FieldMarkType.FieldEnd);
			this.ᜁ(fieldMark, A_1);
			field.End = fieldMark;
			return true;
		}
		}
	}

	// Token: 0x06001EBA RID: 7866 RVA: 0x001F0090 File Offset: 0x001EF090
	private void ᜊ(XmlReader A_0, ParagraphItemCollection A_1)
	{
		int num = 13;
		for (;;)
		{
			string attribute = A_0.GetAttribute(ClipboardData.b("\u1a72ᅴ", num), ClipboardData.b("\u1b72ŴͶॸ䅺剼偾\uf280\ue082\ued84\ue286\ue488\uea8aﺌꆎﺐ\ue392\uf094練\ue198\uf69a\uf19c咽캠톢좤욦\udda8\ud8aa莬삮쎰풲骴삶횸즺\ud9bc쾾돀곂ꛄꋆ뫈룊\ua4ccꇎ뛐뻒맔\uf8d6\uebd8\uebda\ueddc\ue9de컠転蓤軦蟨", num));
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						if (this.ᜋ().ContainsKey(attribute))
						{
							num2 = 2;
							continue;
						}
						return;
					}
					break;
				case 2:
				{
					BookmarkEnd bookmarkEnd = new BookmarkEnd(this.ᜄ, this.ᜋ()[attribute]);
					A_1.Add(bookmarkEnd);
					if (true)
					{
					}
					num2 = 0;
					continue;
				}
				}
				break;
			}
		}
	}

	// Token: 0x06001EBB RID: 7867 RVA: 0x001F0158 File Offset: 0x001EF158
	private void ᜌ(XmlReader A_0, IDocumentObject A_1)
	{
		int num = 15;
		for (;;)
		{
			string attribute = A_0.GetAttribute(ClipboardData.b("ᱴ፶", num), ClipboardData.b("ᵴͶ൸\u0b7a䝼偾꺀\uf082\ue684\uef86\uec88\ue68a\uec8cﲎ뾐ﲒ\ue594\uf296\uf798\ue39a\uf09c\uf39e잠첢\ud7a4쪦좨\udfaa\udeac膮\udeb0솲튴颶캸풺쾼\udbbe뇀뇂\uaac4꓆곈룊뻌ꛎ뿐듒룔믖\uf6d8\ue9da\ueddc\uefdeퟠ쳢裤蛦胨藪", num));
			int num2 = 21;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1 is Table)
					{
						num2 = 20;
						continue;
					}
					goto IL_017B;
				case 1:
					goto IL_020A;
				case 2:
				{
					Paragraph paragraph = A_1 as Paragraph;
					num2 = 22;
					continue;
				}
				case 3:
				{
					Paragraph paragraph = this.ᜀ(A_1 as TableCell);
					num2 = 23;
					continue;
				}
				case 4:
					if (A_1 == null)
					{
						num2 = 8;
						continue;
					}
					num2 = 0;
					continue;
				case 5:
					if (A_1 is TableRow)
					{
						num2 = 9;
						continue;
					}
					goto IL_020A;
				case 6:
					goto IL_020A;
				case 7:
				{
					TableRow lastRow = (A_1 as Table).LastRow;
					num2 = 15;
					continue;
				}
				case 8:
				{
					Paragraph paragraph = this.ᜄ.LastParagraph;
					num2 = 12;
					continue;
				}
				case 9:
				{
					Paragraph paragraph = this.ᜀ(A_1 as TableRow);
					num2 = 1;
					continue;
				}
				case 10:
					goto IL_020A;
				case 11:
				{
					Paragraph paragraph;
					paragraph.AppendBookmarkEnd(this.ᜋ()[attribute]);
					num2 = 18;
					continue;
				}
				case 12:
					goto IL_020A;
				case 13:
					if (A_1 is TableCell)
					{
						num2 = 3;
						continue;
					}
					num2 = 5;
					continue;
				case 14:
					if ((A_1 as Table).OwnerTextBody != null)
					{
						num2 = 7;
						continue;
					}
					goto IL_017B;
				case 15:
				{
					TableRow lastRow;
					if (lastRow != null)
					{
						num2 = 24;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A3;
					default:
					{
						if (false)
						{
						}
						Paragraph paragraph = (A_1 as Table).OwnerTextBody.AddParagraph();
						num2 = 6;
						continue;
					}
					}
					break;
				}
				case 16:
					if (A_1 is Paragraph)
					{
						num2 = 2;
						continue;
					}
					num2 = 4;
					continue;
				case 17:
				{
					Paragraph paragraph = null;
					num2 = 16;
					continue;
				}
				case 18:
					return;
				case 19:
				{
					Paragraph paragraph;
					if (paragraph != null)
					{
						num2 = 11;
						continue;
					}
					return;
				}
				case 20:
					num2 = 14;
					continue;
				case 21:
					goto IL_00A3;
				case 22:
					goto IL_020A;
				case 23:
					goto IL_020A;
				case 24:
				{
					TableRow lastRow;
					Paragraph paragraph = this.ᜀ(lastRow);
					num2 = 10;
					continue;
				}
				}
				break;
				IL_00A3:
				if (true)
				{
				}
				if (this.ᜋ().ContainsKey(attribute))
				{
					num2 = 17;
					continue;
				}
				return;
				IL_017B:
				num2 = 13;
				continue;
				IL_020A:
				num2 = 19;
			}
		}
	}

	// Token: 0x06001EBC RID: 7868 RVA: 0x001F044C File Offset: 0x001EF44C
	private Paragraph ᜀ(TableCell A_0)
	{
		Paragraph paragraph;
		for (;;)
		{
			paragraph = null;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0044;
				case 1:
					if (A_0.Items != null)
					{
						num = 2;
						continue;
					}
					goto IL_0044;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0044;
					default:
						if (false)
						{
						}
						num = 7;
						continue;
					}
					break;
				case 3:
					return paragraph;
				case 4:
					paragraph = A_0.Items[A_0.Items.Count - 1] as Paragraph;
					num = 0;
					continue;
				case 5:
					paragraph = A_0.AddParagraph();
					num = 3;
					continue;
				case 6:
					if (true)
					{
					}
					if (paragraph == null)
					{
						num = 5;
						continue;
					}
					return paragraph;
				case 7:
					if (A_0.Items.Count > 0)
					{
						num = 4;
						continue;
					}
					goto IL_0044;
				}
				break;
				IL_0044:
				num = 6;
			}
		}
		return paragraph;
	}

	// Token: 0x06001EBD RID: 7869 RVA: 0x001F054C File Offset: 0x001EF54C
	private Paragraph ᜀ(TableRow A_0)
	{
		Paragraph paragraph;
		for (;;)
		{
			paragraph = null;
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					paragraph = this.ᜀ(A_0.Cells[A_0.Cells.Count - 1]);
					num = 1;
					continue;
				case 1:
					return paragraph;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return paragraph;
					default:
						if (false)
						{
						}
						if (A_0.Cells.Count > 0)
						{
							if (true)
							{
							}
							num = 0;
							continue;
						}
						return paragraph;
					}
					break;
				}
				break;
			}
		}
		return paragraph;
	}

	// Token: 0x06001EBE RID: 7870 RVA: 0x001F05EC File Offset: 0x001EF5EC
	private void ᜉ(XmlReader A_0, ParagraphItemCollection A_1)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			BookmarkStart bookmarkStart;
			for (;;)
			{
				string attribute = A_0.GetAttribute(ClipboardData.b("mᅯάᅳ", num), ClipboardData.b("٭ѯٱѳ䱵坷啹\u0f7bᵽ\ue87f\ue781\ue983\ue785ﮇꒉ\ue38bﺍ\uf58fﲑ\uec93ﮕ\uf497ﲙ\uf39b\uec9d춟쎡킣향蚧얩\udeab즭龯얱\udbb3쒵\udcb7쪹캻톽ꎿꟁ럃뗅ꇇ\ua4c9ꯋꏍ볏\ufdd1\ue6d3\ue6d5\ue8d7\uecd9\uf3db돝臟诡諣", num));
				string attribute2 = A_0.GetAttribute(ClipboardData.b("ݭᑯ", num), ClipboardData.b("٭ѯٱѳ䱵坷啹\u0f7bᵽ\ue87f\ue781\ue983\ue785ﮇꒉ\ue38bﺍ\uf58fﲑ\uec93ﮕ\uf497ﲙ\uf39b\uec9d춟쎡킣향蚧얩\udeab즭龯얱\udbb3쒵\udcb7쪹캻톽ꎿꟁ럃뗅ꇇ\ua4c9ꯋꏍ볏\ufdd1\ue6d3\ue6d5\ue8d7\uecd9\uf3db돝臟诡諣", num));
				bookmarkStart = new BookmarkStart(this.ᜄ, attribute);
				string text = A_0.GetAttribute(ClipboardData.b("൭Ὧṱ㉳ή\u0a77ॹࡻ", num), ClipboardData.b("٭ѯٱѳ䱵坷啹\u0f7bᵽ\ue87f\ue781\ue983\ue785ﮇꒉ\ue38bﺍ\uf58fﲑ\uec93ﮕ\uf497ﲙ\uf39b\uec9d춟쎡킣향蚧얩\udeab즭龯얱\udbb3쒵\udcb7쪹캻톽ꎿꟁ럃뗅ꇇ\ua4c9ꯋꏍ볏\ufdd1\ue6d3\ue6d5\ue8d7\uecd9\uf3db돝臟诡諣", num));
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_01F3:
					num2 = 3;
					break;
				default:
					if (false)
					{
					}
					num2 = 11;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (A_1 == null)
						{
							num2 = 2;
							continue;
						}
						goto IL_021E;
					case 1:
						goto IL_01AF;
					case 2:
						goto IL_01D4;
					case 3:
						this.ᜋ().Add(attribute2, attribute);
						if (true)
						{
						}
						num2 = 7;
						continue;
					case 4:
						goto IL_0148;
					case 5:
						bookmarkStart.ColumnLast = int.Parse(text);
						num2 = 6;
						continue;
					case 6:
						goto IL_01D6;
					case 7:
						goto IL_01AF;
					case 8:
						bookmarkStart.ColumnFirst = int.Parse(text);
						num2 = 4;
						continue;
					case 9:
						if (!this.ᜋ().ContainsKey(attribute2))
						{
							goto IL_01F3;
						}
						this.ᜋ()[attribute2] = attribute;
						num2 = 1;
						continue;
					case 10:
						if (!string.IsNullOrEmpty(text))
						{
							num2 = 5;
							continue;
						}
						goto IL_01D6;
					case 11:
						if (!string.IsNullOrEmpty(text))
						{
							num2 = 8;
							continue;
						}
						goto IL_0148;
					}
					break;
					IL_0148:
					text = A_0.GetAttribute(ClipboardData.b("൭Ὧṱ㡳\u1775୷\u0e79", num), ClipboardData.b("٭ѯٱѳ䱵坷啹\u0f7bᵽ\ue87f\ue781\ue983\ue785ﮇꒉ\ue38bﺍ\uf58fﲑ\uec93ﮕ\uf497ﲙ\uf39b\uec9d춟쎡킣향蚧얩\udeab즭龯얱\udbb3쒵\udcb7쪹캻톽ꎿꟁ럃뗅ꇇ\ua4c9ꯋꏍ볏\ufdd1\ue6d3\ue6d5\ue8d7\uecd9\uf3db돝臟诡諣", num));
					num2 = 10;
					continue;
					IL_01AF:
					num2 = 0;
					continue;
					IL_01D6:
					num2 = 9;
				}
			}
			IL_01D4:
			this.ᜟ = bookmarkStart;
			return;
			IL_021E:
			A_1.Add(bookmarkStart);
			return;
		}
		}
	}

	// Token: 0x06001EBF RID: 7871 RVA: 0x001F0820 File Offset: 0x001EF820
	private void ᜈ(XmlReader A_0, ParagraphItemCollection A_1)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 13;
			for (;;)
			{
				ParagraphBase paragraphBase;
				bool flag3;
				MemoryStream memoryStream;
				CharacterFormat characterFormat;
				XmlReader xmlReader;
				switch (num2)
				{
				case 0:
				{
					Paragraph paragraph;
					this.\u1716.ApplyBase(paragraph.ParaStyle.CharacterFormat);
					num2 = 32;
					continue;
				}
				case 1:
				{
					Paragraph paragraph = A_1.Owner.Owner.Owner as Paragraph;
					num2 = 84;
					continue;
				}
				case 2:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 12;
						continue;
					}
					A_0.Read();
					num2 = 40;
					continue;
				case 3:
					goto IL_04CB;
				case 4:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 19;
						continue;
					}
					goto IL_072B;
				case 5:
					goto IL_04CB;
				case 6:
				{
					Paragraph paragraph;
					if (paragraph != null)
					{
						num2 = 71;
						continue;
					}
					goto IL_05C6;
				}
				case 7:
				{
					paragraphBase = new TextRange(this.ᜄ);
					string text = '\t'.ToString() + '\t'.ToString();
					this.ᜀ(paragraphBase as TextRange, text, this.\u1716);
					num2 = 21;
					continue;
				}
				case 8:
					num2 = 30;
					continue;
				case 9:
					if (A_0.LocalName == ClipboardData.b("ɯ", num))
					{
						num2 = 49;
						continue;
					}
					goto IL_0ACA;
				case 10:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 53;
						continue;
					}
					goto IL_04CB;
				}
				case 11:
					goto IL_04CB;
				case 12:
					num2 = 20;
					continue;
				case 14:
					return;
				case 15:
					if (A_1.Owner is spr\u1AD2)
					{
						num2 = 1;
						continue;
					}
					goto IL_037A;
				case 16:
				{
					Paragraph paragraph;
					if (paragraph.ParaStyle != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_05C6;
				}
				case 17:
					goto IL_04CB;
				case 18:
					goto IL_04CB;
				case 19:
				{
					bool flag = false;
					bool flag2 = false;
					A_0.Read();
					num2 = 28;
					continue;
				}
				case 20:
				{
					if (A_0.IsEmptyElement)
					{
						num2 = 14;
						continue;
					}
					flag3 = false;
					bool flag = false;
					bool flag2 = false;
					A_0.Read();
					memoryStream = null;
					this.ᜀ(A_0);
					num2 = 22;
					continue;
				}
				case 21:
					goto IL_04CB;
				case 22:
					goto IL_0DB7;
				case 23:
					goto IL_04CB;
				case 24:
					goto IL_03AF;
				case 25:
					if (A_0.IsStartElement())
					{
						num2 = 79;
						continue;
					}
					goto IL_0ACA;
				case 26:
					goto IL_04CB;
				case 27:
					goto IL_04CB;
				case 28:
					goto IL_0ACA;
				case 29:
					goto IL_04CB;
				case 30:
				{
					int num3;
					switch (num3)
					{
					case 0:
					{
						Paragraph paragraph = A_1.OwnerBase as Paragraph;
						num2 = 15;
						continue;
					}
					case 1:
					case 2:
						paragraphBase = this.ᜁ(A_0, A_1);
						num2 = 42;
						continue;
					case 3:
						num2 = 68;
						continue;
					case 4:
						paragraphBase = this.\u171A(A_0);
						flag3 = true;
						num2 = 46;
						continue;
					case 5:
						paragraphBase = this.ᜀ(A_0, A_1, memoryStream);
						flag3 = true;
						memoryStream = null;
						num2 = 29;
						continue;
					case 6:
					case 7:
						this.ᜃ(A_0, A_1);
						num2 = 17;
						continue;
					case 8:
						this.ᜆ(A_0, A_1);
						flag3 = true;
						num2 = 85;
						continue;
					case 9:
					case 10:
						this.ᜇ(A_0, A_1);
						this.\u171A = false;
						num2 = 18;
						continue;
					case 11:
					case 12:
						characterFormat = null;
						num2 = 33;
						continue;
					case 13:
					case 14:
						paragraphBase = this.ᜃ();
						num2 = 36;
						continue;
					case 15:
					{
						A_0.GetAttribute(ClipboardData.b("ɯ\u1771ᡳ\u1775౷፹\u0a7b᭽푿\ued81", num), ClipboardData.b("ᡯٱsٵ䉷啹卻ൽ\ue37f\uea81\ue183\ueb85\ue987黎ꊋ\ue18d\ue08f\uf791望\uee95\uf597\uf699瀞\uf19d튟쾡얣튥\udba7蒩쎫\udcad\ud7af鶱쎳\ud9b5쪷\udeb9첻첽꾿ꇁꇃ뗅믇ꏉꋋ꧍뷏뻑ﯓ\ue4d5\ue8d7\uead9\ueadb\uf1dd跟菡跣裥", num));
						string attribute = A_0.GetAttribute(ClipboardData.b("ᅯṱᵳᅵᙷ\u1779\u197bၽ\uf47f", num), ClipboardData.b("ᡯٱsٵ䉷啹卻ൽ\ue37f\uea81\ue183\ueb85\ue987黎ꊋ\ue18d\ue08f\uf791望\uee95\uf597\uf699瀞\uf19d튟쾡얣튥\udba7蒩쎫\udcad\ud7af鶱쎳\ud9b5쪷\udeb9첻첽꾿ꇁꇃ뗅믇ꏉꋋ꧍뷏뻑ﯓ\ue4d5\ue8d7\uead9\ueadb\uf1dd跟菡跣裥", num));
						A_0.GetAttribute(ClipboardData.b("ᱯ\u1771ᕳትᵷࡹ", num), ClipboardData.b("ᡯٱsٵ䉷啹卻ൽ\ue37f\uea81\ue183\ueb85\ue987黎ꊋ\ue18d\ue08f\uf791望\uee95\uf597\uf699瀞\uf19d튟쾡얣튥\udba7蒩쎫\udcad\ud7af鶱쎳\ud9b5쪷\udeb9첻첽꾿ꇁꇃ뗅믇ꏉꋋ꧍뷏뻑ﯓ\ue4d5\ue8d7\uead9\ueadb\uf1dd跟菡跣裥", num));
						num2 = 45;
						continue;
					}
					case 16:
					{
						paragraphBase = new TextRange(this.ᜄ);
						string text2 = '\t'.ToString();
						this.ᜀ(paragraphBase as TextRange, text2, this.\u1716);
						num2 = 62;
						continue;
					}
					case 17:
						paragraphBase = this.ᜂ(A_0, A_1);
						num2 = 52;
						continue;
					case 18:
						paragraphBase = new TextRange(this.ᜄ);
						this.ᜀ(paragraphBase as TextRange, '\u001e'.ToString(), this.\u1716);
						num2 = 47;
						continue;
					case 19:
						paragraphBase = new TextRange(this.ᜄ);
						this.ᜀ(paragraphBase as TextRange, '\u001f'.ToString(), this.\u1716);
						num2 = 11;
						continue;
					case 20:
					{
						if (true)
						{
						}
						string attribute2 = A_0.GetAttribute(ClipboardData.b("\u196fᙱ", num), ClipboardData.b("ᡯٱsٵ䉷啹卻ൽ\ue37f\uea81\ue183\ueb85\ue987黎ꊋ\ue18d\ue08f\uf791望\uee95\uf597\uf699瀞\uf19d튟쾡얣튥\udba7蒩쎫\udcad\ud7af鶱쎳\ud9b5쪷\udeb9첻첽꾿ꇁꇃ뗅믇ꏉꋋ꧍뷏뻑ﯓ\ue4d5\ue8d7\uead9\ueadb\uf1dd跟菡跣裥", num));
						num2 = 31;
						continue;
					}
					case 21:
					{
						bool flag = true;
						num2 = 3;
						continue;
					}
					case 22:
						num2 = 67;
						continue;
					case 23:
						this.ᜀ(A_0, A_1);
						num2 = 61;
						continue;
					default:
						num2 = 34;
						continue;
					}
					break;
				}
				case 31:
				{
					string attribute2;
					if (this.\u1716().ContainsKey(attribute2))
					{
						num2 = 73;
						continue;
					}
					goto IL_04CB;
				}
				case 32:
					goto IL_05C6;
				case 33:
					if (this.\u1716 != null)
					{
						num2 = 38;
						continue;
					}
					goto IL_0D1B;
				case 34:
					num2 = 23;
					continue;
				case 35:
					if (!(A_0.LocalName != ClipboardData.b("ɯ", num)))
					{
						num2 = 65;
						continue;
					}
					paragraphBase = null;
					flag3 = false;
					num2 = 69;
					continue;
				case 36:
					goto IL_04CB;
				case 37:
					this.ᜀ(paragraphBase, A_1);
					this.ᜀ(paragraphBase);
					num2 = 24;
					continue;
				case 38:
					characterFormat = this.\u1716;
					num2 = 66;
					continue;
				case 39:
					if (xmlReader.LocalName == ClipboardData.b("ѯ", num))
					{
						num2 = 56;
						continue;
					}
					goto IL_0ACA;
				case 41:
					goto IL_0ACA;
				case 42:
					goto IL_04CB;
				case 43:
					goto IL_04CB;
				case 44:
					goto IL_050A;
				case 45:
				{
					string attribute;
					if (attribute.ToLower() == ClipboardData.b("፯\u1771\u1a73ɵᵷࡹ", num))
					{
						num2 = 74;
						continue;
					}
					num2 = 70;
					continue;
				}
				case 46:
					goto IL_04CB;
				case 47:
					goto IL_04CB;
				case 48:
				{
					bool flag2 = true;
					num2 = 5;
					continue;
				}
				case 49:
					num2 = 25;
					continue;
				case 50:
					this.ᜀ(paragraphBase, A_1);
					this.ᜀ(paragraphBase);
					num2 = 57;
					continue;
				case 51:
					num2 = 10;
					continue;
				case 52:
					goto IL_04CB;
				case 53:
					num2 = 81;
					continue;
				case 54:
					num2 = 76;
					continue;
				case 55:
					goto IL_04CB;
				case 56:
					num2 = 72;
					continue;
				case 57:
					goto IL_0DB7;
				case 58:
					goto IL_0ACA;
				case 59:
					goto IL_04CB;
				case 60:
					A_0.Read();
					num2 = 9;
					continue;
				case 61:
					goto IL_04CB;
				case 62:
					goto IL_04CB;
				case 63:
					if (A_0.LocalName == ClipboardData.b("ㅯṱs፵\u0a77ᑹᵻ\u0a7d\ue57f솁\ueb83\ue885ﲇ\uef89\ue28b揄", num))
					{
						num2 = 83;
						continue;
					}
					goto IL_072B;
				case 64:
					if (paragraphBase != null)
					{
						num2 = 50;
						continue;
					}
					goto IL_0DB7;
				case 65:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0660;
					default:
						goto IL_0E03;
					}
					break;
				case 66:
					goto IL_0660;
				case 67:
				{
					bool flag;
					if (flag)
					{
						num2 = 48;
						continue;
					}
					goto IL_04CB;
				}
				case 68:
				{
					bool flag;
					if (flag)
					{
						num2 = 54;
						continue;
					}
					goto IL_0665;
				}
				case 69:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 51;
						continue;
					}
					num2 = 63;
					continue;
				case 70:
				{
					string attribute;
					if (attribute.ToLower() == ClipboardData.b("ɯ\u1b71፳ṵ౷", num))
					{
						num2 = 7;
						continue;
					}
					goto IL_04CB;
				}
				case 71:
					num2 = 16;
					continue;
				case 72:
					if (paragraphBase != null)
					{
						num2 = 37;
						continue;
					}
					goto IL_03AF;
				case 73:
				{
					string attribute2;
					paragraphBase = this.\u1716()[attribute2];
					num2 = 27;
					continue;
				}
				case 74:
				{
					paragraphBase = new TextRange(this.ᜄ);
					string text3 = '\t'.ToString();
					this.ᜀ(paragraphBase as TextRange, text3, this.\u1716);
					num2 = 26;
					continue;
				}
				case 75:
					if (!flag3)
					{
						num2 = 60;
						continue;
					}
					goto IL_0ACA;
				case 76:
				{
					bool flag2;
					if (flag2)
					{
						num2 = 77;
						continue;
					}
					goto IL_0665;
				}
				case 77:
					paragraphBase = this.ᜀ(A_0, A_1, ref memoryStream);
					paragraphBase = null;
					num2 = 44;
					continue;
				case 78:
					goto IL_050A;
				case 79:
				{
					MemoryStream memoryStream2 = this.ᜢ(A_0);
					memoryStream2.Position = 0L;
					xmlReader = spr\u23D7.ᜀ(memoryStream2);
					xmlReader.Read();
					num2 = 39;
					continue;
				}
				case 80:
					spr᧓.ᝐ = new Dictionary<string, int>(24)
					{
						{
							ClipboardData.b("ɯ≱ٳ", num),
							0
						},
						{
							ClipboardData.b("ᑯ\u1771ᡳ≵ᵷɹࡻ", num),
							1
						},
						{
							ClipboardData.b("ѯ", num),
							2
						},
						{
							ClipboardData.b("ᑯqᕳŵᅷᑹ᭻", num),
							3
						},
						{
							ClipboardData.b("Ὧ\u1071ṳ፵᭷\u0e79", num),
							4
						},
						{
							ClipboardData.b("o\u1b71\u1773ɵ", num),
							5
						},
						{
							ClipboardData.b("ቯq", num),
							6
						},
						{
							ClipboardData.b("፯q", num),
							7
						},
						{
							ClipboardData.b("ᙯṱ\u1073㕵ၷ᭹\u0e7b", num),
							8
						},
						{
							ClipboardData.b("ᑯ\u1771ᡳ㽵ᙷॹࡻ౽푿\ue781ﲃ\uf285", num),
							9
						},
						{
							ClipboardData.b("\u196fᱱݳɵ\u0a77\u2e79\u197bٽ\uf47f", num),
							10
						},
						{
							ClipboardData.b("ᙯᵱ\u1b73ɵᙷᕹࡻ᭽퉿\ue781\ue283\ue385慎\uef89\ue28b\ued8d\uf58f", num),
							11
						},
						{
							ClipboardData.b("ᕯᱱ\u1073ᡵ\u1777\u0e79\u197bⱽ\ue57f\ue481\ue183\uf485\ued87\ue489\uef8b\ueb8d", num),
							12
						},
						{
							ClipboardData.b("ᙯᵱ\u1b73ɵᙷᕹࡻ᭽퉿\ue781\ue283", num),
							13
						},
						{
							ClipboardData.b("ᕯᱱ\u1073ᡵ\u1777\u0e79\u197bⱽ\ue57f\ue481", num),
							14
						},
						{
							ClipboardData.b("oٱᕳᑵ", num),
							15
						},
						{
							ClipboardData.b("ѯ፱ᙳ", num),
							16
						},
						{
							ClipboardData.b("\u036fୱᥳ", num),
							17
						},
						{
							ClipboardData.b("ṯᵱ㙳ѵᵷ᭹\u177b㙽勵\uf281\uec83\ue385\ue687", num),
							18
						},
						{
							ClipboardData.b("\u036fᵱታɵぷ\u0379౻ᙽ\ue57f\uec81", num),
							19
						},
						{
							ClipboardData.b("፯ᵱᥳ᭵ᵷᑹࡻⱽ\ue57f\ue481\ue183\uf485\ued87\ue489\uef8b\ueb8d", num),
							20
						},
						{
							ClipboardData.b("ㅯṱs፵\u0a77ᑹᵻ\u0a7d\ue57f솁\ueb83\ue885ﲇ\uef89\ue28b揄", num),
							21
						},
						{
							ClipboardData.b("㍯\u1a71\u1b73ή᭷ό", num),
							22
						},
						{
							ClipboardData.b("ᅯṱs㕵ၷ\u0f79ቻᕽ", num),
							23
						}
					};
					num2 = 86;
					continue;
				case 81:
					if (spr᧓.ᝐ == null)
					{
						num2 = 80;
						continue;
					}
					goto IL_0436;
				case 82:
				{
					string localName;
					int num3;
					if (spr᧓.ᝐ.TryGetValue(localName, out num3))
					{
						num2 = 8;
						continue;
					}
					goto IL_04CB;
				}
				case 83:
					num2 = 4;
					continue;
				case 84:
					goto IL_037A;
				case 85:
					goto IL_04CB;
				case 86:
					goto IL_0436;
				}
				goto IL_0188;
				IL_037A:
				this.\u1716 = new CharacterFormat(this.ᜄ);
				num2 = 6;
				continue;
				IL_03AF:
				paragraphBase = this.ᜁ(xmlReader, A_1);
				num2 = 58;
				continue;
				IL_0436:
				num2 = 82;
				continue;
				IL_04CB:
				num2 = 75;
				continue;
				IL_050A:
				flag3 = true;
				num2 = 55;
				continue;
				IL_05C6:
				this.ᜋ(A_0, this.\u1716);
				num2 = 59;
				continue;
				IL_0623:
				num2 = 2;
				continue;
				IL_0188:
				goto IL_0623;
				IL_0665:
				paragraphBase = this.ᜀ(A_0, A_1, ref memoryStream);
				num2 = 78;
				continue;
				IL_072B:
				A_0.Read();
				num2 = 41;
				continue;
				IL_0ACA:
				this.ᜀ(A_0);
				num2 = 64;
				continue;
				IL_0D1B:
				paragraphBase = this.\u171C(A_0);
				(paragraphBase as Footnote).MarkerCharacterFormat.ImportContainer(characterFormat);
				num2 = 43;
				continue;
				IL_0660:
				goto IL_0D1B;
				IL_0DB7:
				num2 = 35;
			}
			return;
			IL_0E03:
			if (false)
			{
			}
			return;
		}
		}
	}

	// Token: 0x06001EC0 RID: 7872 RVA: 0x001F163C File Offset: 0x001F063C
	private void ᜇ(XmlReader A_0, ParagraphItemCollection A_1)
	{
		switch (0)
		{
		default:
		{
			Field field;
			Field field2;
			FormField formField;
			for (;;)
			{
				string text = A_0.ReadString();
				int num = 12;
				for (;;)
				{
					ParagraphBase paragraphBase;
					int num2;
					switch (num)
					{
					case 0:
						goto IL_0140;
					case 1:
						if (this.\u1716 != null)
						{
							num = 7;
							continue;
						}
						return;
					case 2:
						if (!(field is FormField))
						{
							num = 15;
							continue;
						}
						return;
					case 3:
						field2 = this.\u1713().Pop();
						A_1.Remove(field2);
						field2 = this.ᜫ(field2.Code);
						num = 26;
						continue;
					case 4:
						if (this.\u1716 != null)
						{
							num = 9;
							continue;
						}
						goto IL_01D6;
					case 5:
						goto IL_0213;
					case 6:
						goto IL_04F9;
					case 7:
						goto IL_053D;
					case 8:
						goto IL_039D;
					case 9:
						field.ApplyCharacterFormat(this.\u1716);
						num = 6;
						continue;
					case 10:
						goto IL_074B;
					case 11:
						if (this.\u171B != FieldCharType.Seperate)
						{
							num = 25;
							continue;
						}
						goto IL_0774;
					case 12:
						if (text != null)
						{
							num = 43;
							continue;
						}
						return;
					case 13:
						if (A_1.LastItem is FormField)
						{
							num = 14;
							continue;
						}
						goto IL_0231;
					case 14:
						formField = A_1.LastItem as FormField;
						num = 31;
						continue;
					case 15:
						this.\u1713().Push(field);
						num = 52;
						continue;
					case 16:
						num = 59;
						continue;
					case 17:
						if (this.\u1716 != null)
						{
							num = 58;
							continue;
						}
						goto IL_0714;
					case 18:
						if (this.\u1712() != field2)
						{
							num = 38;
							continue;
						}
						return;
					case 19:
						if (paragraphBase is MergeField)
						{
							num = 41;
							continue;
						}
						goto IL_0542;
					case 20:
						if (this.ᜄ())
						{
							num = 10;
							continue;
						}
						goto IL_0774;
					case 21:
						if (field.Type == FieldType.FieldMergeField)
						{
							num = 44;
							continue;
						}
						field.Code = text;
						num = 13;
						continue;
					case 22:
						if (this.\u171B != FieldCharType.Seperate)
						{
							num = 32;
							continue;
						}
						goto IL_03D0;
					case 23:
						goto IL_0452;
					case 24:
						if (this.\u171B == FieldCharType.SimpleField)
						{
							num = 29;
							continue;
						}
						goto IL_0542;
					case 25:
					{
						Field field3 = this.\u1712();
						field3.Code += text;
						num = 50;
						continue;
					}
					case 26:
						if (this.\u1716 != null)
						{
							num = 30;
							continue;
						}
						goto IL_0162;
					case 27:
						if (this.ᜄ())
						{
							num = 61;
							continue;
						}
						return;
					case 28:
						goto IL_0714;
					case 29:
						goto IL_03D0;
					case 30:
						field2.ApplyCharacterFormat(this.\u1716);
						num = 48;
						continue;
					case 31:
						if (formField.Code != field.Code)
						{
							num = 36;
							continue;
						}
						goto IL_0231;
					case 32:
						num = 24;
						continue;
					case 33:
						goto IL_036B;
					case 34:
						num = 60;
						continue;
					case 35:
						goto IL_0287;
					case 36:
						goto IL_02F6;
					case 37:
						if (this.\u1712().NextSibling == null)
						{
							num = 57;
							continue;
						}
						goto IL_0287;
					case 38:
						goto IL_01AC;
					case 39:
						num = 40;
						continue;
					case 40:
						if (num2 != A_1.Count - 1)
						{
							num = 23;
							continue;
						}
						goto IL_074B;
					case 41:
					{
						Field field4 = this.\u1712();
						field4.Text += text;
						num = 1;
						continue;
					}
					case 42:
						if (!this.\u171A)
						{
							num = 62;
							continue;
						}
						goto IL_07A9;
					case 43:
						num = 53;
						continue;
					case 44:
						this.\u171C.Remove(0, this.\u171C.Length);
						num = 4;
						continue;
					case 45:
						if (this.ᜄ())
						{
							num = 34;
							continue;
						}
						goto IL_039D;
					case 46:
						if (this.\u1712() != null)
						{
							num = 51;
							continue;
						}
						goto IL_07A9;
					case 47:
						if (this.\u1712() != null)
						{
							num = 54;
							continue;
						}
						goto IL_0287;
					case 48:
						goto IL_0162;
					case 49:
						if (this.\u1712() != null)
						{
							num = 16;
							continue;
						}
						goto IL_0774;
					case 50:
						if (this.\u1712().Type == FieldType.FieldUnknown)
						{
							num = 3;
							continue;
						}
						num = 27;
						continue;
					case 51:
						num = 45;
						continue;
					case 52:
						goto IL_0313;
					case 53:
						if (text == string.Empty)
						{
							num = 33;
							continue;
						}
						field = this.ᜫ(text);
						num = 42;
						continue;
					case 54:
						num = 37;
						continue;
					case 55:
						goto IL_015D;
					case 56:
						if (this.\u1716 != null)
						{
							num = 5;
							continue;
						}
						goto IL_0140;
					case 57:
						paragraphBase = this.\u1712();
						num2 = A_1.IndexOf(this.\u1712());
						num = 35;
						continue;
					case 58:
						if (true)
						{
						}
						field.ApplyCharacterFormat(this.\u1716);
						num = 28;
						continue;
					case 59:
						if (num2 >= 0)
						{
							num = 39;
							continue;
						}
						goto IL_0452;
					case 60:
						if (field != this.\u1712())
						{
							num = 8;
							continue;
						}
						goto IL_07A9;
					case 61:
						goto IL_05B6;
					case 62:
						num = 46;
						continue;
					}
					break;
					IL_0140:
					TextRange textRange;
					textRange.Text = text;
					this.ᜀ(textRange, A_1);
					num = 55;
					continue;
					IL_0162:
					A_1.Add(field2);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0213:
						textRange.ApplyCharacterFormat(this.\u1716);
						num = 0;
						continue;
					default:
						if (false)
						{
						}
						num = 18;
						continue;
					}
					IL_0231:
					this.\u171C.Remove(0, this.\u171C.Length);
					num = 17;
					continue;
					IL_0287:
					num = 22;
					continue;
					IL_039D:
					paragraphBase = A_1.LastItem as ParagraphBase;
					num2 = -1;
					num = 47;
					continue;
					IL_03D0:
					num = 19;
					continue;
					IL_0452:
					num = 20;
					continue;
					IL_0542:
					num = 49;
					continue;
					IL_0714:
					this.ᜀ(field, A_1);
					this.ᜀ(field);
					num = 2;
					continue;
					IL_074B:
					num = 11;
					continue;
					IL_0774:
					textRange = new TextRange(this.ᜄ);
					num = 56;
					continue;
					IL_07A9:
					num = 21;
				}
			}
			IL_015D:
			return;
			IL_01AC:
			this.\u1713().Push(field2);
			return;
			IL_01D6:
			this.ᜀ(field, A_1);
			this.\u1713().Push(field);
			return;
			IL_02F6:
			formField.Code += field.Code;
			return;
			IL_0313:
			return;
			IL_036B:
			return;
			IL_04F9:
			goto IL_01D6;
			IL_053D:
			this.\u1712().ApplyCharacterFormat(this.\u1716);
			return;
			IL_05B6:
			A_1.Add(this.\u1712());
			return;
		}
		}
	}

	// Token: 0x06001EC1 RID: 7873 RVA: 0x001F1E20 File Offset: 0x001F0E20
	private void ᜆ(XmlReader A_0, ParagraphItemCollection A_1)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			Stream stream;
			for (;;)
			{
				if (true)
				{
				}
				string attribute = A_0.GetAttribute(ClipboardData.b("ᕲᥴ፶㩸፺ᱼൾ햀廒\uf584\ue286", num), ClipboardData.b("\u1b72ŴͶॸ䅺剼偾\uf280\ue082\ued84\ue286\ue488\uea8aﺌꆎﺐ\ue392\uf094練\ue198\uf69a\uf19c咽캠톢좤욦\udda8\ud8aa莬삮쎰풲骴삶횸즺\ud9bc쾾돀곂ꛄꋆ뫈룊\ua4ccꇎ뛐뻒맔\uf8d6\uebd8\uebda\ueddc\ue9de컠転蓤軦蟨", num));
				int num2 = 9;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_011F;
					case 1:
						if (!this.ᜇ(stream))
						{
							num2 = 8;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0149;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					case 2:
					{
						string text;
						if (!(text == ClipboardData.b("r\u1074ݶᡸॺᱼ\u0b7e\ue480", num)))
						{
							num2 = 3;
							continue;
						}
						goto IL_0121;
					}
					case 3:
						num2 = 10;
						continue;
					case 4:
						return;
					case 5:
						goto IL_0149;
					case 6:
						num2 = 2;
						continue;
					case 7:
					{
						string text;
						if (!(text == ClipboardData.b("ᅲ\u1074ၶၸᕺ", num)))
						{
							num2 = 6;
							continue;
						}
						goto IL_012A;
					}
					case 8:
					{
						string text;
						if ((text = attribute) != null)
						{
							num2 = 5;
							continue;
						}
						return;
					}
					case 9:
						if (attribute == null)
						{
							num2 = 4;
							continue;
						}
						stream = this.ᜢ(A_0);
						num2 = 1;
						continue;
					case 10:
					{
						string text;
						if (!(text == ClipboardData.b("ᙲ᭴፶", num)))
						{
							num2 = 12;
							continue;
						}
						this.ᜀ(A_1);
						num2 = 11;
						continue;
					}
					case 11:
						goto IL_0144;
					case 12:
						return;
					}
					break;
					IL_0149:
					num2 = 7;
				}
			}
			return;
			IL_011F:
			XmlReader xmlReader = spr\u23D7.ᜀ(stream);
			this.ᜅ(xmlReader, A_1);
			return;
			IL_0121:
			this.ᜁ(A_1);
			return;
			IL_012A:
			this.ᜅ();
			return;
			IL_0144:
			return;
		}
		}
	}

	// Token: 0x06001EC2 RID: 7874 RVA: 0x001F2010 File Offset: 0x001F1010
	private bool ᜇ(Stream A_0)
	{
		int num = 9;
		for (;;)
		{
			XmlReader xmlReader = spr\u23D7.ᜀ(A_0);
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!xmlReader.Read())
					{
						num2 = 1;
						continue;
					}
					num2 = 4;
					continue;
				case 1:
					goto IL_004E;
				case 2:
					return true;
				case 3:
					goto IL_0036;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					if (false)
					{
					}
					if (xmlReader.LocalName == ClipboardData.b("८ᝰ㝲ᑴͶᡸ", num))
					{
						num2 = 2;
						continue;
					}
					goto IL_0036;
				}
				break;
				IL_0036:
				num2 = 0;
			}
		}
		IL_004E:
		if (true)
		{
		}
		return false;
	}

	// Token: 0x06001EC3 RID: 7875 RVA: 0x001F20D0 File Offset: 0x001F10D0
	private void ᜁ(ParagraphItemCollection A_0)
	{
		switch (0)
		{
		default:
		{
			ParagraphBase paragraphBase;
			FieldMark fieldMark;
			for (;;)
			{
				this.\u171A = false;
				this.\u171B = FieldCharType.Seperate;
				paragraphBase = A_0.LastItem as ParagraphBase;
				int num = 20;
				for (;;)
				{
					bool flag;
					bool flag2;
					bool flag3;
					string text;
					bool flag4;
					switch (num)
					{
					case 0:
						goto IL_02EE;
					case 1:
						if (this.\u171C.Length > 0)
						{
							num = 37;
							continue;
						}
						return;
					case 2:
						flag = false;
						goto IL_0400;
					case 3:
						if (!(paragraphBase is Field))
						{
							num = 14;
							continue;
						}
						goto IL_032F;
					case 4:
						paragraphBase = this.\u1712();
						num = 23;
						continue;
					case 5:
						goto IL_03FB;
					case 6:
						if (paragraphBase is MergeField)
						{
							num = 7;
							continue;
						}
						return;
					case 7:
						num = 1;
						continue;
					case 8:
					{
						Field field;
						if (field != null)
						{
							num = 22;
							continue;
						}
						goto IL_03C1;
					}
					case 9:
						flag2 = false;
						goto IL_0481;
					case 10:
						num = 2;
						continue;
					case 11:
					{
						Field field = paragraphBase as Field;
						num = 8;
						continue;
					}
					case 12:
						goto IL_032F;
					case 13:
						num = 9;
						continue;
					case 14:
						num = 36;
						continue;
					case 15:
						if (!(paragraphBase is TextRange))
						{
							num = 10;
							continue;
						}
						num = 24;
						continue;
					case 16:
						if (!(paragraphBase is Field))
						{
							num = 13;
							continue;
						}
						num = 31;
						continue;
					case 17:
						if (!flag3)
						{
							num = 11;
							continue;
						}
						goto IL_03C1;
					case 18:
					{
						if (paragraphBase.Owner == null)
						{
							num = 28;
							continue;
						}
						(paragraphBase as Field).ParseFieldCode((paragraphBase as Field).Code);
						TableOfContent tableOfContent = new TableOfContent(this.ᜄ, this.\u1712().FormattingString);
						this.ᜄ.TOC = tableOfContent;
						tableOfContent.FormattingString = this.\u1712().FormattingString;
						A_0.Remove(paragraphBase);
						this.ᜀ(tableOfContent, A_0);
						num = 25;
						continue;
					}
					case 19:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0219;
						default:
						{
							if (false)
							{
							}
							if (true)
							{
							}
							Field field;
							Field field2 = field;
							field2.m_formattingString += this.\u171C;
							num = 26;
							continue;
						}
						}
						break;
					case 20:
						if (this.\u1712() != null)
						{
							num = 4;
							continue;
						}
						goto IL_04AA;
					case 21:
						if (!(paragraphBase is MergeField))
						{
							num = 27;
							continue;
						}
						goto IL_01C9;
					case 22:
						goto IL_0219;
					case 23:
						goto IL_04AA;
					case 24:
						flag = true;
						goto IL_0400;
					case 25:
						goto IL_03C1;
					case 26:
						goto IL_03C1;
					case 27:
						num = 16;
						continue;
					case 28:
						return;
					case 29:
						if (paragraphBase is Field)
						{
							num = 5;
							continue;
						}
						return;
					case 30:
						num = 18;
						continue;
					case 31:
						flag2 = (paragraphBase as Field).Type == FieldType.FieldTOC;
						goto IL_0481;
					case 32:
					{
						string fieldName;
						if (!string.IsNullOrEmpty(fieldName))
						{
							num = 34;
							continue;
						}
						goto IL_02CA;
					}
					case 33:
					{
						Field field;
						if (field.FormattingString.Contains(text))
						{
							num = 19;
							continue;
						}
						goto IL_03C1;
					}
					case 34:
					{
						string fieldName;
						MergeField mergeField;
						mergeField.FieldName = fieldName;
						num = 35;
						continue;
					}
					case 35:
						goto IL_02CA;
					case 36:
						if (paragraphBase is TextRange)
						{
							num = 12;
							continue;
						}
						goto IL_01C9;
					case 37:
					{
						MergeField mergeField = paragraphBase as MergeField;
						string fieldName = mergeField.FieldName;
						mergeField.ParseFieldCode(mergeField.Value + this.\u171C.ToString());
						num = 32;
						continue;
					}
					case 38:
						if (flag4)
						{
							num = 30;
							continue;
						}
						num = 17;
						continue;
					}
					break;
					IL_01C9:
					num = 6;
					continue;
					IL_0219:
					num = 33;
					continue;
					IL_02CA:
					this.\u171C.Remove(0, this.\u171C.Length);
					num = 0;
					continue;
					IL_032F:
					num = 21;
					continue;
					IL_03C1:
					fieldMark = new FieldMark(this.ᜄ, FieldMarkType.FieldSeparator);
					this.ᜁ(fieldMark, A_0);
					num = 29;
					continue;
					IL_0400:
					flag3 = flag;
					text = this.\u171C.ToString();
					num = 38;
					continue;
					IL_0481:
					flag4 = flag2;
					num = 15;
					continue;
					IL_04AA:
					num = 3;
				}
			}
			IL_02EE:
			return;
			IL_03FB:
			(paragraphBase as Field).Separator = fieldMark;
			return;
		}
		}
	}

	// Token: 0x06001EC4 RID: 7876 RVA: 0x001F25E0 File Offset: 0x001F15E0
	private void ᜀ(ParagraphItemCollection A_0)
	{
		for (;;)
		{
			this.\u171A = false;
			this.\u171B = FieldCharType.End;
			ParagraphBase paragraphBase = A_0.LastItem as ParagraphBase;
			int num = 17;
			for (;;)
			{
				Field field;
				switch (num)
				{
				case 0:
					goto IL_00C4;
				case 1:
					if (!(paragraphBase is Field))
					{
						goto IL_01EF;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0082;
					default:
						if (false)
						{
						}
						num = 3;
						continue;
					}
					break;
				case 2:
				{
					FieldMark fieldMark = new FieldMark(this.ᜄ, FieldMarkType.FieldEnd);
					this.ᜁ(fieldMark, A_0);
					num = 1;
					continue;
				}
				case 3:
				{
					FieldMark fieldMark;
					(paragraphBase as Field).End = fieldMark;
					num = 9;
					continue;
				}
				case 4:
					if (this.\u171D.Count > 0)
					{
						num = 12;
						continue;
					}
					goto IL_0210;
				case 5:
					if (!(paragraphBase is MergeField))
					{
						num = 2;
						continue;
					}
					goto IL_00C4;
				case 6:
					num = 4;
					continue;
				case 7:
					if (field.Type != FieldType.FieldDate)
					{
						num = 13;
						continue;
					}
					goto IL_016F;
				case 8:
					goto IL_0082;
				case 9:
					goto IL_01EF;
				case 10:
					goto IL_00E7;
				case 11:
					if (field.Type == FieldType.FieldTime)
					{
						num = 15;
						continue;
					}
					goto IL_0210;
				case 12:
					field = this.\u171D.Pop();
					field.ParseFieldCode(field.Code);
					num = 7;
					continue;
				case 13:
					num = 11;
					continue;
				case 14:
					goto IL_0180;
				case 15:
					goto IL_016F;
				case 16:
					if (this.\u171D != null)
					{
						num = 6;
						continue;
					}
					goto IL_0210;
				case 17:
					if (this.\u1712() != null)
					{
						num = 8;
						continue;
					}
					goto IL_00E7;
				}
				break;
				IL_0082:
				paragraphBase = this.\u1712();
				num = 10;
				continue;
				IL_00C4:
				num = 16;
				continue;
				IL_00E7:
				num = 5;
				continue;
				IL_016F:
				field.ᜎ();
				num = 14;
				continue;
				IL_01EF:
				this.\u1716 = null;
				num = 0;
			}
		}
		IL_0180:
		IL_0210:
		if (true)
		{
		}
		this.\u171B = FieldCharType.Unknown;
	}

	// Token: 0x06001EC5 RID: 7877 RVA: 0x001F280C File Offset: 0x001F180C
	private void ᜅ()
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
		this.\u171A = true;
		this.\u171B = FieldCharType.Begin;
	}

	// Token: 0x06001EC6 RID: 7878 RVA: 0x001F2858 File Offset: 0x001F1858
	private Field ᜫ(string A_0)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			Field field;
			for (;;)
			{
				field = null;
				string text = A_0.Trim();
				FieldType fieldType = spr\u1C8B.ᜀ(text);
				FieldType fieldType2 = fieldType;
				int num2 = 16;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (fieldType2 != FieldType.FieldFormDropDown)
						{
							num2 = 21;
							continue;
						}
						goto IL_0412;
					case 1:
						num2 = 27;
						continue;
					case 2:
						goto IL_014E;
					case 3:
						goto IL_035F;
					case 4:
						num2 = 6;
						continue;
					case 5:
						num2 = 25;
						continue;
					case 6:
					{
						string text2;
						if (!(text2 == ClipboardData.b("\u2d6a≬㵮㱰㝲❴㡶⥸㽺㉼⡾쾀", num)))
						{
							num2 = 13;
							continue;
						}
						goto IL_00FA;
					}
					case 7:
						return field;
					case 8:
						goto IL_0469;
					case 9:
					{
						string text2;
						if (!(text2 == ClipboardData.b("⡪╬⩮㉰㡲㝴㡶ⅸ", num)))
						{
							num2 = 5;
							continue;
						}
						goto IL_037C;
					}
					case 10:
						goto IL_0469;
					case 11:
						goto IL_01BE;
					case 12:
						goto IL_01BE;
					case 13:
						num2 = 9;
						continue;
					case 14:
						if (field is FormField)
						{
							return field;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_014E;
						default:
							if (false)
							{
							}
							num2 = 35;
							continue;
						}
						break;
					case 15:
						goto IL_01BE;
					case 16:
						if (fieldType2 <= FieldType.FieldMergeField)
						{
							num2 = 24;
							continue;
						}
						num2 = 36;
						continue;
					case 17:
						num2 = 26;
						continue;
					case 18:
						num2 = 33;
						continue;
					case 19:
						goto IL_035F;
					case 20:
						num2 = 31;
						continue;
					case 21:
						num2 = 3;
						continue;
					case 22:
					{
						string text2;
						if (!(text2 == ClipboardData.b("\u2d6a≬㵮㱰❲ぴ⽶\u2d78", num)))
						{
							num2 = 1;
							continue;
						}
						goto IL_01A1;
					}
					case 23:
						if (this.\u1712() == null)
						{
							num2 = 30;
							continue;
						}
						field = this.\u1712();
						if (true)
						{
						}
						num2 = 15;
						continue;
					case 24:
						num2 = 29;
						continue;
					case 25:
					{
						string text2;
						if (!(text2 == ClipboardData.b("\u2d6a≬㵮㱰ひ㵴㉶㩸ぺ㽼ま\ud980", num)))
						{
							num2 = 17;
							continue;
						}
						goto IL_037C;
					}
					case 26:
						goto IL_0469;
					case 27:
					{
						string text2;
						if (!(text2 == ClipboardData.b("⽪⥬⍮㡰\u2072ⅴ", num)))
						{
							num2 = 4;
							continue;
						}
						goto IL_00FA;
					}
					case 28:
						goto IL_0469;
					case 29:
						if (fieldType2 != FieldType.FieldIf)
						{
							num2 = 18;
							continue;
						}
						field = new IfField(this.ᜄ);
						num2 = 32;
						continue;
					case 30:
						num2 = 39;
						continue;
					case 31:
					{
						string text2;
						if (!(text2 == ClipboardData.b("㽪⡬㝮╰㩲㭴❶ⱸ⽺", num)))
						{
							num2 = 37;
							continue;
						}
						goto IL_01A1;
					}
					case 32:
						goto IL_01BE;
					case 33:
						if (fieldType2 != FieldType.FieldMergeField)
						{
							num2 = 38;
							continue;
						}
						field = new MergeField(this.ᜄ);
						num2 = 12;
						continue;
					case 34:
						goto IL_01BE;
					case 35:
						field.Type = fieldType;
						num2 = 7;
						continue;
					case 36:
						switch (fieldType2)
						{
						case FieldType.FieldFormTextInput:
						case FieldType.FieldFormCheckBox:
							goto IL_0412;
						default:
							num2 = 2;
							continue;
						}
						break;
					case 37:
						num2 = 22;
						continue;
					case 38:
						num2 = 19;
						continue;
					case 39:
					{
						string text2;
						if ((text2 = text.ToUpper()) != null)
						{
							num2 = 20;
							continue;
						}
						goto IL_0469;
					}
					}
					break;
					IL_00FA:
					field = new DropDownFormField(this.ᜄ);
					num2 = 28;
					continue;
					IL_014E:
					num2 = 0;
					continue;
					IL_01A1:
					field = new TextFormField(this.ᜄ);
					num2 = 8;
					continue;
					IL_01BE:
					Field field2 = field;
					field2.Code += A_0;
					num2 = 14;
					continue;
					IL_035F:
					field = new Field(this.ᜄ);
					num2 = 11;
					continue;
					IL_037C:
					field = new CheckBoxFormField(this.ᜄ);
					num2 = 10;
					continue;
					IL_0412:
					num2 = 23;
					continue;
					IL_0469:
					(field as FormField).HasFFData = false;
					num2 = 34;
				}
			}
			return field;
		}
		}
	}

	// Token: 0x06001EC7 RID: 7879 RVA: 0x001F2D24 File Offset: 0x001F1D24
	private void ᜂ(ParagraphBase A_0, ParagraphItemCollection A_1)
	{
		for (;;)
		{
			int count = A_1.Count;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (!(A_0.PreviousSibling is FieldMark))
					{
						return;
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
						num = 2;
						continue;
					}
					break;
				case 1:
					return;
				case 2:
				{
					if (true)
					{
					}
					FieldMark fieldMark = new FieldMark(this.ᜄ, FieldMarkType.FieldEnd);
					this.ᜀ(fieldMark, A_1);
					(A_1[count - 3] as Field).End = fieldMark;
					num = 1;
					continue;
				}
				}
				break;
			}
		}
	}

	// Token: 0x06001EC8 RID: 7880 RVA: 0x001F2DD0 File Offset: 0x001F1DD0
	private void ᜅ(XmlReader A_0, ParagraphItemCollection A_1)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			for (;;)
			{
				string localName2;
				switch (num2)
				{
				case 0:
					return;
				case 1:
					if (A_1.OwnerBase is Paragraph)
					{
						num2 = 14;
						continue;
					}
					goto IL_0249;
				case 2:
					if (true)
					{
					}
					num2 = 12;
					continue;
				case 3:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_0249;
				}
				case 5:
					this.ᜀ(A_0);
					num2 = 6;
					continue;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0249;
					default:
						if (false)
						{
						}
						goto IL_01C9;
					}
					break;
				case 7:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 18;
						continue;
					}
					goto IL_0249;
				case 8:
					if (!A_0.IsEmptyElement)
					{
						num2 = 17;
						continue;
					}
					goto IL_0249;
				case 9:
					goto IL_0195;
				case 10:
					if (!(A_0.LocalName != localName2))
					{
						num2 = 11;
						continue;
					}
					num2 = 7;
					continue;
				case 11:
					return;
				case 12:
				{
					string localName;
					if (localName == ClipboardData.b("८ᝰ㝲ᑴͶᡸ", num))
					{
						num2 = 21;
						continue;
					}
					goto IL_0249;
				}
				case 13:
					goto IL_01C9;
				case 14:
				{
					FormField formField;
					this.ᜀ(formField, A_1);
					num2 = 20;
					continue;
				}
				case 15:
					if (this.\u1716 != null)
					{
						num2 = 19;
						continue;
					}
					goto IL_0195;
				case 16:
					if (A_0.NodeType == XmlNodeType.Whitespace)
					{
						num2 = 5;
						continue;
					}
					goto IL_01C9;
				case 17:
				{
					Stream stream = this.ᜢ(A_0);
					FormField formField = this.ᜆ(stream);
					this.\u1713().Push(formField);
					stream.Position = 0L;
					XmlReader xmlReader = spr\u23D7.ᜀ(stream);
					this.ᜀ(xmlReader, formField);
					num2 = 15;
					continue;
				}
				case 18:
					num2 = 3;
					continue;
				case 19:
				{
					FormField formField;
					formField.ApplyCharacterFormat(this.\u1716);
					num2 = 9;
					continue;
				}
				case 20:
					goto IL_0249;
				case 21:
					num2 = 8;
					continue;
				}
				if (A_0.IsEmptyElement)
				{
					num2 = 0;
					continue;
				}
				A_0.MoveToContent();
				localName2 = A_0.LocalName;
				A_0.Read();
				this.ᜀ(A_0);
				num2 = 13;
				continue;
				IL_0195:
				this.\u1716 = null;
				num2 = 1;
				continue;
				IL_01C9:
				num2 = 10;
				continue;
				IL_0249:
				num2 = 16;
			}
			return;
		}
		}
	}

	// Token: 0x06001EC9 RID: 7881 RVA: 0x001F30AC File Offset: 0x001F20AC
	private void ᜀ(XmlReader A_0, FormField A_1)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 24;
			for (;;)
			{
				string localName;
				string localName2;
				switch (num2)
				{
				case 0:
					num2 = 20;
					continue;
				case 1:
					goto IL_028E;
				case 2:
					num2 = 21;
					continue;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_03A6;
					default:
					{
						if (false)
						{
						}
						string attribute;
						A_1.Help = attribute;
						num2 = 22;
						continue;
					}
					}
					break;
				case 4:
					return;
				case 5:
					goto IL_053F;
				case 6:
					goto IL_053F;
				case 7:
					return;
				case 8:
				{
					int num3;
					if (spr᧓.ᝑ.TryGetValue(localName, out num3))
					{
						num2 = 0;
						continue;
					}
					goto IL_0200;
				}
				case 9:
					if (!(A_0.LocalName != localName2))
					{
						num2 = 4;
						continue;
					}
					num2 = 27;
					continue;
				case 10:
					goto IL_0200;
				case 11:
					goto IL_0200;
				case 12:
					num2 = 19;
					continue;
				case 13:
					spr᧓.ᝑ = new Dictionary<string, int>(10)
					{
						{
							ClipboardData.b("ᙴὶᱸ\u187aᙼ㵾\uee80ﮂ", num),
							0
						},
						{
							ClipboardData.b("ŴቶŸ\u0f7a㑼ᅾ\uf180\uf682\uf184", num),
							1
						},
						{
							ClipboardData.b("ᅴ፶㕸ቺ\u0e7c\u0b7e", num),
							2
						},
						{
							ClipboardData.b("᭴ᙶᑸṺ", num),
							3
						},
						{
							ClipboardData.b("\u1074\u1976ᡸ\u197aᅼ\u1a7e\ue580", num),
							4
						},
						{
							ClipboardData.b("ᙴᙶᕸ\u187a㉼ᅾ쒀ﮂ\uec84\uf386", num),
							5
						},
						{
							ClipboardData.b("ᵴቶᕸ\u0b7a⥼\u1a7e呂\uf782", num),
							6
						},
						{
							ClipboardData.b("ٴͶᡸ\u0f7aࡼ౾햀\ue682ﶄ\uf386", num),
							7
						},
						{
							ClipboardData.b("\u1074\u1976൸ॺѼ㉾\ue080\ue082\uf784\ue886", num),
							8
						},
						{
							ClipboardData.b("\u1074\u0f76ၸ\u0f7aぼṾ\ue280\uf182\uea84", num),
							9
						}
					};
					num2 = 35;
					continue;
				case 14:
					if (A_0.NodeType != XmlNodeType.EndElement)
					{
						if (true)
						{
						}
						num2 = 33;
						continue;
					}
					return;
				case 15:
					num2 = 18;
					continue;
				case 16:
					goto IL_0200;
				case 17:
					goto IL_0200;
				case 18:
					if (spr᧓.ᝑ == null)
					{
						num2 = 13;
						continue;
					}
					goto IL_02DB;
				case 19:
					goto IL_0200;
				case 20:
				{
					int num3;
					switch (num3)
					{
					case 0:
						this.ᜀ(A_0, A_1 as CheckBoxFormField);
						num2 = 16;
						continue;
					case 1:
						this.ᜀ(A_0, A_1 as TextFormField);
						num2 = 26;
						continue;
					case 2:
						this.ᜀ(A_0, A_1 as DropDownFormField);
						num2 = 23;
						continue;
					case 3:
						A_1.Name = A_0.GetAttribute(ClipboardData.b("ʹᙶᕸ", num), ClipboardData.b("ᵴͶ൸\u0b7a䝼偾꺀\uf082\ue684\uef86\uec88\ue68a\uec8cﲎ뾐ﲒ\ue594\uf296\uf798\ue39a\uf09c\uf39e잠첢\ud7a4쪦좨\udfaa\udeac膮\udeb0솲튴颶캸풺쾼\udbbe뇀뇂\uaac4꓆곈룊뻌ꛎ뿐듒룔믖\uf6d8\ue9da\ueddc\uefdeퟠ쳢裤蛦胨藪", num));
						num2 = 10;
						continue;
					case 4:
						A_1.Enabled = this.ᜂ(A_0);
						num2 = 30;
						continue;
					case 5:
						A_1.CalculateOnExit = this.ᜂ(A_0);
						num2 = 32;
						continue;
					case 6:
					{
						string attribute = A_0.GetAttribute(ClipboardData.b("ʹᙶᕸ", num), ClipboardData.b("ᵴͶ൸\u0b7a䝼偾꺀\uf082\ue684\uef86\uec88\ue68a\uec8cﲎ뾐ﲒ\ue594\uf296\uf798\ue39a\uf09c\uf39e잠첢\ud7a4쪦좨\udfaa\udeac膮\udeb0솲튴颶캸풺쾼\udbbe뇀뇂\uaac4꓆곈룊뻌ꛎ뿐듒룔믖\uf6d8\ue9da\ueddc\uefdeퟠ쳢裤蛦胨藪", num));
						num2 = 29;
						continue;
					}
					case 7:
					{
						string attribute2 = A_0.GetAttribute(ClipboardData.b("ʹᙶᕸ", num), ClipboardData.b("ᵴͶ൸\u0b7a䝼偾꺀\uf082\ue684\uef86\uec88\ue68a\uec8cﲎ뾐ﲒ\ue594\uf296\uf798\ue39a\uf09c\uf39e잠첢\ud7a4쪦좨\udfaa\udeac膮\udeb0솲튴颶캸풺쾼\udbbe뇀뇂\uaac4꓆곈룊뻌ꛎ뿐듒룔믖\uf6d8\ue9da\ueddc\uefdeퟠ쳢裤蛦胨藪", num));
						num2 = 34;
						continue;
					}
					case 8:
						A_1.MacroOnStart = A_0.GetAttribute(ClipboardData.b("ʹᙶᕸ", num), ClipboardData.b("ᵴͶ൸\u0b7a䝼偾꺀\uf082\ue684\uef86\uec88\ue68a\uec8cﲎ뾐ﲒ\ue594\uf296\uf798\ue39a\uf09c\uf39e잠첢\ud7a4쪦좨\udfaa\udeac膮\udeb0솲튴颶캸풺쾼\udbbe뇀뇂\uaac4꓆곈룊뻌ꛎ뿐듒룔믖\uf6d8\ue9da\ueddc\uefdeퟠ쳢裤蛦胨藪", num));
						num2 = 25;
						continue;
					case 9:
						A_1.MacroOnEnd = A_0.GetAttribute(ClipboardData.b("ʹᙶᕸ", num), ClipboardData.b("ᵴͶ൸\u0b7a䝼偾꺀\uf082\ue684\uef86\uec88\ue68a\uec8cﲎ뾐ﲒ\ue594\uf296\uf798\ue39a\uf09c\uf39e잠첢\ud7a4쪦좨\udfaa\udeac膮\udeb0솲튴颶캸풺쾼\udbbe뇀뇂\uaac4꓆곈룊뻌ꛎ뿐듒룔믖\uf6d8\ue9da\ueddc\uefdeퟠ쳢裤蛦胨藪", num));
						num2 = 11;
						continue;
					default:
						num2 = 12;
						continue;
					}
					break;
				}
				case 21:
					goto IL_03A6;
				case 22:
					goto IL_0200;
				case 23:
					goto IL_0200;
				case 25:
					goto IL_0200;
				case 26:
					goto IL_0200;
				case 27:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 2;
						continue;
					}
					A_0.Read();
					num2 = 6;
					continue;
				case 28:
				{
					string attribute2;
					A_1.StatusBarHelp = attribute2;
					num2 = 17;
					continue;
				}
				case 29:
				{
					string attribute;
					if (attribute != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_0200;
				}
				case 30:
					goto IL_0200;
				case 31:
					goto IL_028E;
				case 32:
					goto IL_0200;
				case 33:
					num2 = 9;
					continue;
				case 34:
				{
					string attribute2;
					if (attribute2 != null)
					{
						num2 = 28;
						continue;
					}
					goto IL_0200;
				}
				case 35:
					goto IL_02DB;
				}
				if (A_0.IsEmptyElement)
				{
					num2 = 7;
					continue;
				}
				A_0.MoveToContent();
				localName2 = A_0.LocalName;
				A_0.Read();
				this.ᜀ(A_0);
				num2 = 1;
				continue;
				IL_0200:
				A_0.Read();
				num2 = 5;
				continue;
				IL_028E:
				num2 = 14;
				continue;
				IL_02DB:
				num2 = 8;
				continue;
				IL_053F:
				this.ᜀ(A_0);
				num2 = 31;
				continue;
				IL_03A6:
				if ((localName = A_0.LocalName) == null)
				{
					goto IL_0200;
				}
				num2 = 15;
			}
			return;
		}
		}
	}

	// Token: 0x06001ECA RID: 7882 RVA: 0x001F3680 File Offset: 0x001F2680
	private void ᜀ(XmlReader A_0, DropDownFormField A_1)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			for (;;)
			{
				string localName2;
				switch (num2)
				{
				case 0:
					return;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0203;
					default:
						if (false)
						{
						}
						num2 = 17;
						continue;
					}
					break;
				case 2:
				{
					string localName;
					if (!(localName == ClipboardData.b("ѧ\u0369Ὣ\u1a6d㕯ᱱsѵŷ", num)))
					{
						num2 = 6;
						continue;
					}
					string attribute = A_0.GetAttribute(ClipboardData.b("ṧ୩k", num), ClipboardData.b("gṩᡫṭ䩯嵱孳յ᭷ቹ\u197b\u137d\ue17f\uf181ꪃ\ue985\uf887\uef89\ue28b\uf68dﶏﺑ\uf293秊\uea97\uf799ﶛ\uea9d펟財쮣풥쾧薩\udbab솭슯횱쒳쒵ힷ\ud9b9\ud9bb춽뎿ꯁ\uaac3ꇅꗇꛉ\ue3cbﳍ\ue0cf\ue2d1\ue2d3崙뗗믙뗛냝", num));
					A_1.DropDownItems.Add(attribute);
					num2 = 11;
					continue;
				}
				case 4:
					if (A_0.NodeType != XmlNodeType.EndElement)
					{
						num2 = 1;
						continue;
					}
					return;
				case 5:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 19;
						continue;
					}
					goto IL_00A2;
				}
				case 6:
					num2 = 12;
					continue;
				case 7:
					goto IL_0120;
				case 8:
					goto IL_0231;
				case 9:
					goto IL_00A2;
				case 10:
				{
					string localName;
					if (!(localName == ClipboardData.b("౧ཀྵ੫\u0f6dկṱs", num)))
					{
						num2 = 16;
						continue;
					}
					int num3 = int.Parse(A_0.GetAttribute(ClipboardData.b("ṧ୩k", num), ClipboardData.b("gṩᡫṭ䩯嵱孳յ᭷ቹ\u197b\u137d\ue17f\uf181ꪃ\ue985\uf887\uef89\ue28b\uf68dﶏﺑ\uf293秊\uea97\uf799ﶛ\uea9d펟財쮣풥쾧薩\udbab솭슯횱쒳쒵ힷ\ud9b9\ud9bb춽뎿ꯁ\uaac3ꇅꗇꛉ\ue3cbﳍ\ue0cf\ue2d1\ue2d3崙뗗믙뗛냝", num)));
					A_1.DefaultDropDownValue = num3;
					num2 = 9;
					continue;
				}
				case 11:
					goto IL_00A2;
				case 12:
				{
					string localName;
					if (!(localName == ClipboardData.b("\u1a67ཀྵὫ\u1b6dᱯٱ", num)))
					{
						num2 = 13;
						continue;
					}
					int num4 = int.Parse(A_0.GetAttribute(ClipboardData.b("ṧ୩k", num), ClipboardData.b("gṩᡫṭ䩯嵱孳յ᭷ቹ\u197b\u137d\ue17f\uf181ꪃ\ue985\uf887\uef89\ue28b\uf68dﶏﺑ\uf293秊\uea97\uf799ﶛ\uea9d펟財쮣풥쾧薩\udbab솭슯횱쒳쒵ힷ\ud9b9\ud9bb춽뎿ꯁ\uaac3ꇅꗇꛉ\ue3cbﳍ\ue0cf\ue2d1\ue2d3崙뗗믙뗛냝", num)));
					A_1.DropDownSelectedIndex = num4;
					num2 = 18;
					continue;
				}
				case 13:
					num2 = 10;
					continue;
				case 14:
					goto IL_0231;
				case 15:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 21;
						continue;
					}
					A_0.Read();
					num2 = 7;
					continue;
				case 16:
					num2 = 22;
					continue;
				case 17:
					if (!(A_0.LocalName != localName2))
					{
						num2 = 20;
						continue;
					}
					num2 = 15;
					continue;
				case 18:
					goto IL_00A2;
				case 19:
					num2 = 2;
					continue;
				case 20:
					return;
				case 21:
					num2 = 5;
					continue;
				case 22:
					goto IL_0203;
				case 23:
					goto IL_0120;
				}
				if (A_0.IsEmptyElement)
				{
					num2 = 0;
					continue;
				}
				if (true)
				{
				}
				A_0.MoveToContent();
				localName2 = A_0.LocalName;
				A_0.Read();
				this.ᜀ(A_0);
				num2 = 14;
				continue;
				IL_00A2:
				A_0.Read();
				num2 = 23;
				continue;
				IL_0120:
				this.ᜀ(A_0);
				num2 = 8;
				continue;
				IL_0231:
				num2 = 4;
				continue;
				IL_0203:
				goto IL_00A2;
			}
			return;
		}
		}
	}

	// Token: 0x06001ECB RID: 7883 RVA: 0x001F39E8 File Offset: 0x001F29E8
	private void ᜀ(XmlReader A_0, TextFormField A_1)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			int num2 = 21;
			for (;;)
			{
				string localName2;
				switch (num2)
				{
				case 0:
					goto IL_0346;
				case 1:
					goto IL_01BD;
				case 2:
					return;
				case 3:
				{
					string localName;
					if (!(localName == ClipboardData.b("੦ࡨ፪Ⅼ੮ὰᑲŴὶ", num)))
					{
						num2 = 8;
						continue;
					}
					if (true)
					{
					}
					A_1.MaximumLength = int.Parse(A_0.GetAttribute(ClipboardData.b("ᅦࡨݪ", num), ClipboardData.b("སᵨὪᵬ啮幰屲ٴᑶᅸṺၼṾ\uf280궂\uea84\uf786\uec88\ue58a\uf58c\ue28e\ufd90\uf592杖\ue596\uf498漢\ue99c\uec9e辠첢\ud7a4삦蚨\udcaa슬\uddae햰쎲잴\ud8b6\udab8\udeba캼첾\ua8c0귂ꋄ\uaac6ꗈ\ue4caￌￎ\ue1d0\ue5d2䀹뫖룘닚돜", num)));
					num2 = 15;
					continue;
				}
				case 4:
					num2 = 12;
					continue;
				case 5:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 20;
						continue;
					}
					A_0.Read();
					num2 = 13;
					continue;
				case 6:
				{
					string localName;
					if (!(localName == ClipboardData.b("Ŧ٨ᥪl\u0e6eհ", num)))
					{
						num2 = 17;
						continue;
					}
					string attribute = A_0.GetAttribute(ClipboardData.b("ᅦࡨݪ", num), ClipboardData.b("སᵨὪᵬ啮幰屲ٴᑶᅸṺၼṾ\uf280궂\uea84\uf786\uec88\ue58a\uf58c\ue28e\ufd90\uf592杖\ue596\uf498漢\ue99c\uec9e辠첢\ud7a4삦蚨\udcaa슬\uddae햰쎲잴\ud8b6\udab8\udeba캼첾\ua8c0귂ꋄ\uaac6ꗈ\ue4caￌￎ\ue1d0\ue5d2䀹뫖룘닚돜", num));
					num2 = 27;
					continue;
				}
				case 7:
				{
					string attribute;
					A_1.TextFormat = this.ᜪ(attribute);
					num2 = 16;
					continue;
				}
				case 8:
					num2 = 6;
					continue;
				case 9:
					num2 = 23;
					continue;
				case 10:
					goto IL_0258;
				case 11:
				{
					string localName;
					if (!(localName == ClipboardData.b("፦\u1068᭪\u086c", num)))
					{
						num2 = 4;
						continue;
					}
					string attribute2 = A_0.GetAttribute(ClipboardData.b("ᅦࡨݪ", num), ClipboardData.b("སᵨὪᵬ啮幰屲ٴᑶᅸṺၼṾ\uf280궂\uea84\uf786\uec88\ue58a\uf58c\ue28e\ufd90\uf592杖\ue596\uf498漢\ue99c\uec9e辠첢\ud7a4삦蚨\udcaa슬\uddae햰쎲잴\ud8b6\udab8\udeba캼첾\ua8c0귂ꋄ\uaac6ꗈ\ue4caￌￎ\ue1d0\ue5d2䀹뫖룘닚돜", num));
					A_1.TextFieldType = this.ᜩ(attribute2);
					num2 = 19;
					continue;
				}
				case 12:
				{
					string localName;
					if (!(localName == ClipboardData.b("\u0366౨൪౬\u1a6eᵰݲ", num)))
					{
						goto IL_02F7;
					}
					A_1.DefaultText = A_0.GetAttribute(ClipboardData.b("ᅦࡨݪ", num), ClipboardData.b("སᵨὪᵬ啮幰屲ٴᑶᅸṺၼṾ\uf280궂\uea84\uf786\uec88\ue58a\uf58c\ue28e\ufd90\uf592杖\ue596\uf498漢\ue99c\uec9e辠첢\ud7a4삦蚨\udcaa슬\uddae햰쎲잴\ud8b6\udab8\udeba캼첾\ua8c0귂ꋄ\uaac6ꗈ\ue4caￌￎ\ue1d0\ue5d2䀹뫖룘닚돜", num));
					num2 = 22;
					continue;
				}
				case 13:
					goto IL_0258;
				case 14:
					num2 = 11;
					continue;
				case 15:
					goto IL_0346;
				case 16:
					goto IL_0346;
				case 17:
					num2 = 26;
					continue;
				case 18:
					goto IL_01BD;
				case 19:
					goto IL_0346;
				case 20:
					num2 = 28;
					continue;
				case 22:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02F7;
					default:
						if (false)
						{
						}
						goto IL_0346;
					}
					break;
				case 23:
					if (!(A_0.LocalName != localName2))
					{
						num2 = 25;
						continue;
					}
					num2 = 5;
					continue;
				case 24:
					num2 = 3;
					continue;
				case 25:
					return;
				case 26:
					goto IL_0346;
				case 27:
				{
					if (A_1.TextFieldType == TextFormFieldType.RegularText)
					{
						num2 = 7;
						continue;
					}
					string attribute;
					A_1.StringFormat = attribute;
					num2 = 0;
					continue;
				}
				case 28:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 14;
						continue;
					}
					goto IL_0346;
				}
				case 29:
					if (A_0.NodeType != XmlNodeType.EndElement)
					{
						num2 = 9;
						continue;
					}
					return;
				}
				if (A_0.IsEmptyElement)
				{
					num2 = 2;
					continue;
				}
				A_0.MoveToContent();
				localName2 = A_0.LocalName;
				A_0.Read();
				this.ᜀ(A_0);
				num2 = 1;
				continue;
				IL_01BD:
				num2 = 29;
				continue;
				IL_0258:
				this.ᜀ(A_0);
				num2 = 18;
				continue;
				IL_02F7:
				num2 = 24;
				continue;
				IL_0346:
				A_0.Read();
				num2 = 10;
			}
			return;
		}
		}
	}

	// Token: 0x06001ECC RID: 7884 RVA: 0x001F3E18 File Offset: 0x001F2E18
	private TextFormat ᜪ(string A_0)
	{
		int num = 13;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 8;
				continue;
			case 1:
				if (A_0 == ClipboardData.b("㽲\u1a74vᱸॺṼṾ\uf280\ue682", num))
				{
					goto IL_0057;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0117;
				default:
					if (false)
					{
					}
					num2 = 6;
					continue;
				}
				break;
			case 2:
				if (!(A_0 == ClipboardData.b("❲ᱴͶᕸṺ嵼᱾\ue080\uf082\ue084", num)))
				{
					goto IL_0117;
				}
				return TextFormat.Titlecase;
			case 3:
				num2 = 2;
				continue;
			case 4:
				num2 = 9;
				continue;
			case 5:
				if (!(A_0 == ClipboardData.b("㕲ᱴն\u0a78\u0f7a嵼᱾\ue080\uf382\uec84\uf386\ue888\ue78a", num)))
				{
					num2 = 3;
					continue;
				}
				return TextFormat.FirstCapital;
			case 6:
				num2 = 5;
				continue;
			case 8:
				goto IL_0069;
			case 9:
				if (!(A_0 == ClipboardData.b("♲մݶᱸॺṼṾ\uf280\ue682", num)))
				{
					num2 = 10;
					continue;
				}
				return TextFormat.Uppercase;
			case 10:
				num2 = 1;
				continue;
			}
			if (A_0 != null)
			{
				num2 = 4;
				continue;
			}
			return TextFormat.None;
			IL_0117:
			num2 = 0;
		}
		IL_0057:
		if (true)
		{
		}
		return TextFormat.Lowercase;
		IL_0069:
		return TextFormat.None;
	}

	// Token: 0x06001ECD RID: 7885 RVA: 0x001F3F80 File Offset: 0x001F2F80
	private TextFormFieldType ᜩ(string A_0)
	{
		int num = 17;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!(A_0 == ClipboardData.b("\u1976౸ᙺὼ\u1a7e\uf380", num)))
				{
					if (true)
					{
					}
					num2 = 7;
					continue;
				}
				return TextFormFieldType.NumberText;
			case 1:
				goto IL_0062;
			case 3:
				if (!(A_0 == ClipboardData.b("ᑶ౸ॺ\u0f7c\u1a7e\uef80\uf782톄\uee86\ue488\uee8a", num)))
				{
					num2 = 4;
					continue;
				}
				return TextFormFieldType.DateText;
			case 4:
				num2 = 8;
				continue;
			case 5:
				if (!(A_0 == ClipboardData.b("ᑶ౸ॺ\u0f7c\u1a7e\uef80\uf782솄\ue686ﶈ\uee8a", num)))
				{
					num2 = 9;
					continue;
				}
				return TextFormFieldType.DateText;
			case 6:
				num2 = 0;
				continue;
			case 7:
				num2 = 5;
				continue;
			case 8:
				if (A_0 == ClipboardData.b("፶ᡸ\u0f7a\u187c", num))
				{
					return TextFormFieldType.DateText;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return TextFormFieldType.DateText;
				default:
					if (false)
					{
					}
					num2 = 10;
					continue;
				}
				break;
			case 9:
				num2 = 3;
				continue;
			case 10:
				num2 = 1;
				continue;
			}
			if (A_0 == null)
			{
				break;
			}
			num2 = 6;
		}
		IL_0062:
		return TextFormFieldType.RegularText;
	}

	// Token: 0x06001ECE RID: 7886 RVA: 0x001F40E0 File Offset: 0x001F30E0
	private void ᜀ(XmlReader A_0, CheckBoxFormField A_1)
	{
		int num = 3;
		int num2 = 26;
		for (;;)
		{
			string localName2;
			switch (num2)
			{
			case 0:
				goto IL_017D;
			case 1:
				if (A_0.NodeType != XmlNodeType.EndElement)
				{
					num2 = 24;
					continue;
				}
				return;
			case 2:
				num2 = 21;
				continue;
			case 3:
				goto IL_0338;
			case 4:
				goto IL_0139;
			case 5:
			{
				string localName;
				if (localName == ClipboardData.b("൨\u0e6a୬\u0e6eѰὲŴ", num))
				{
					A_1.DefaultCheckBoxValue = this.ᜂ(A_0);
					num2 = 25;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0338;
				default:
					if (false)
					{
					}
					num2 = 18;
					continue;
				}
				break;
			}
			case 6:
			{
				if (true)
				{
				}
				string localName;
				if (!(localName == ClipboardData.b("੨\u036a\u086c౮\u1a70ᙲᅴ", num)))
				{
					num2 = 16;
					continue;
				}
				A_1.Checked = this.ᜂ(A_0);
				num2 = 4;
				continue;
			}
			case 7:
				if (!(A_0.LocalName != localName2))
				{
					num2 = 0;
					continue;
				}
				num2 = 13;
				continue;
			case 8:
			{
				string localName;
				if (!(localName == ClipboardData.b("\u1a68ɪᝬ੮", num)))
				{
					num2 = 2;
					continue;
				}
				A_1.CheckBoxSize = int.Parse(A_0.GetAttribute(ClipboardData.b("Ὠ੪Ŭ", num), ClipboardData.b("ŨὪᥬὮ䭰屲婴Ѷ\u1a78፺\u187cቾ\ue080\uf082ꮄ\ue886麗\uee8a\ue38c\uf78eﲐﾒ\uf394\uf896\ueb98\uf69aﲜ\ueb9e튠趢쪤햦캨蒪\udaac삮쎰ힲ어얶횸\ud8ba\ud8bc첾닀ꫂꯄꃆ\ua4c8ꟊ\ue2cc\ufdce\ue1d0\ue3d2\ue3d4\uf8d6듘뫚드뇞", num))) / 2;
				A_1.SizeType = CheckBoxSizeType.Exactly;
				num2 = 14;
				continue;
			}
			case 9:
				num2 = 17;
				continue;
			case 10:
				goto IL_0139;
			case 11:
				goto IL_0283;
			case 12:
				num2 = 20;
				continue;
			case 13:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 9;
					continue;
				}
				A_0.Read();
				num2 = 23;
				continue;
			case 14:
				goto IL_0139;
			case 15:
				return;
			case 16:
				num2 = 8;
				continue;
			case 17:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 12;
					continue;
				}
				goto IL_0139;
			}
			case 18:
				num2 = 6;
				continue;
			case 19:
				num2 = 5;
				continue;
			case 20:
			{
				string localName;
				if (!(localName == ClipboardData.b("\u1a68ɪᝬ੮ばٲŴᡶ", num)))
				{
					num2 = 19;
					continue;
				}
				bool flag = this.ᜂ(A_0);
				num2 = 27;
				continue;
			}
			case 21:
				goto IL_0139;
			case 22:
				num2 = 15;
				continue;
			case 23:
				goto IL_0283;
			case 24:
				num2 = 7;
				continue;
			case 25:
				goto IL_0139;
			case 27:
			{
				bool flag;
				A_1.SizeType = (flag ? CheckBoxSizeType.Auto : CheckBoxSizeType.Exactly);
				num2 = 10;
				continue;
			}
			case 28:
				goto IL_0338;
			}
			if (A_0.IsEmptyElement)
			{
				num2 = 22;
				continue;
			}
			A_0.MoveToContent();
			localName2 = A_0.LocalName;
			A_0.Read();
			this.ᜀ(A_0);
			num2 = 28;
			continue;
			IL_0139:
			A_0.Read();
			num2 = 11;
			continue;
			IL_0283:
			this.ᜀ(A_0);
			num2 = 3;
			continue;
			IL_0338:
			num2 = 1;
		}
		IL_017D:;
	}

	// Token: 0x06001ECF RID: 7887 RVA: 0x001F4474 File Offset: 0x001F3474
	private FormField ᜆ(Stream A_0)
	{
		int num = 9;
		for (;;)
		{
			IL_0067:
			A_0.Position = 0L;
			XmlReader xmlReader = spr\u23D7.ᜀ(A_0);
			if (true)
			{
			}
			int num2 = 8;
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
					case 0:
						if (!xmlReader.Read())
						{
							num2 = 5;
							continue;
						}
						num2 = 7;
						continue;
					case 1:
						num2 = 9;
						continue;
					case 2:
					{
						string localName;
						if (!(localName == ClipboardData.b("୮ᕰ㽲ᱴѶ൸", num)))
						{
							num2 = 3;
							continue;
						}
						goto IL_008B;
					}
					case 3:
						num2 = 6;
						continue;
					case 4:
						num2 = 10;
						continue;
					case 5:
						goto IL_012D;
					case 6:
					{
						string localName;
						if (!(localName == ClipboardData.b("\u1b6eᑰ୲Ŵ㹶\u1778\u0b7aࡼ\u0b7e", num)))
						{
							num2 = 1;
							continue;
						}
						goto IL_00D5;
					}
					case 7:
					{
						string localName;
						if ((localName = xmlReader.LocalName) != null)
						{
							num2 = 4;
							continue;
						}
						goto IL_010F;
					}
					case 8:
						goto IL_010F;
					case 9:
						goto IL_010F;
					case 10:
					{
						string localName;
						if (!(localName == ClipboardData.b("౮ᥰᙲᙴᱶ㭸ᑺռ", num)))
						{
							num2 = 11;
							continue;
						}
						goto IL_0103;
					}
					case 11:
						goto IL_00D0;
					}
					goto IL_0067;
					IL_010F:
					num2 = 0;
					continue;
				}
				IL_00D0:
				num2 = 2;
			}
		}
		IL_008B:
		return new DropDownFormField(this.ᜄ);
		IL_00D5:
		return new TextFormField(this.ᜄ);
		IL_0103:
		return new CheckBoxFormField(this.ᜄ);
		IL_012D:
		return null;
	}

	// Token: 0x06001ED0 RID: 7888 RVA: 0x001F4614 File Offset: 0x001F3614
	private bool ᜄ()
	{
		for (;;)
		{
			FieldType type = this.\u1712().Type;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (type != FieldType.FieldFormCheckBox)
					{
						num = 1;
						continue;
					}
					goto IL_0043;
				case 1:
					num = 3;
					continue;
				case 2:
					goto IL_006B;
				case 3:
					if (type != FieldType.FieldFormDropDown)
					{
						num = 2;
						continue;
					}
					goto IL_0043;
				case 4:
					if (type == FieldType.FieldFormTextInput)
					{
						num = 5;
						continue;
					}
					goto IL_009F;
				case 5:
					goto IL_0043;
				}
				break;
				IL_006B:
				num = 4;
				continue;
				IL_0043:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006B;
				default:
					goto IL_0059;
				}
			}
		}
		IL_0059:
		if (false)
		{
		}
		return true;
		IL_009F:
		if (true)
		{
		}
		return false;
	}

	// Token: 0x06001ED1 RID: 7889 RVA: 0x001F46CC File Offset: 0x001F36CC
	private void ᜀ(bool A_0)
	{
		int num = 10;
		switch (0)
		{
		default:
			for (;;)
			{
				string text = string.Empty;
				int num2 = 29;
				for (;;)
				{
					string text2;
					string text3;
					XmlReader xmlReader;
					bool flag;
					string text4;
					spr\u22A5 spr_u22A;
					DictionaryEntry dictionaryEntry;
					Footnote footnote;
					switch (num2)
					{
					case 0:
						goto IL_0299;
					case 1:
						goto IL_045E;
					case 2:
						if (text2 != null)
						{
							num2 = 7;
							continue;
						}
						goto IL_00E0;
					case 3:
						if (text3 == ClipboardData.b("䅯", num))
						{
							num2 = 32;
							continue;
						}
						goto IL_0483;
					case 4:
						num2 = 28;
						continue;
					case 5:
						this.ᜄ(xmlReader, A_0);
						flag = true;
						num2 = 1;
						continue;
					case 6:
						if (text2 != ClipboardData.b("ṯᵱٳ᭵\u1977ᙹ", num))
						{
							num2 = 24;
							continue;
						}
						goto IL_0483;
					case 7:
						num2 = 20;
						continue;
					case 8:
						text4 = ClipboardData.b("ᕯᱱ\u1073ᡵ\u1777\u0e79\u197bൽ깿嬨\ue983\uea85", num);
						goto IL_03AC;
					case 9:
						if (!(text2 != string.Empty))
						{
							num2 = 36;
							continue;
						}
						goto IL_044D;
					case 10:
						num2 = 13;
						continue;
					case 11:
						num2 = 9;
						continue;
					case 12:
						if (spr_u22A == null)
						{
							if (true)
							{
							}
							num2 = 34;
							continue;
						}
						xmlReader = spr\u23D7.ᜀ(spr_u22A.ᜁ());
						xmlReader.MoveToContent();
						text3 = string.Empty;
						text2 = string.Empty;
						flag = false;
						num2 = 30;
						continue;
					case 13:
						if (!(text3 == ClipboardData.b("䁯", num)))
						{
							num2 = 15;
							continue;
						}
						goto IL_0200;
					case 14:
						xmlReader.Read();
						num2 = 17;
						continue;
					case 15:
						num2 = 3;
						continue;
					case 16:
						num2 = 8;
						continue;
					case 17:
						goto IL_0326;
					case 18:
						if (text2 != null)
						{
							num2 = 11;
							continue;
						}
						goto IL_0483;
					case 19:
						goto IL_0299;
					case 20:
						if (text2 != string.Empty)
						{
							num2 = 5;
							continue;
						}
						goto IL_00E0;
					case 21:
						return;
					case 22:
						if (text3 != null)
						{
							num2 = 4;
							continue;
						}
						goto IL_045E;
					case 23:
						if (xmlReader.EOF)
						{
							num2 = 21;
							continue;
						}
						goto IL_0145;
					case 24:
						goto IL_044D;
					case 25:
						goto IL_045E;
					case 26:
						this.\u1718.Add(dictionaryEntry);
						num2 = 19;
						continue;
					case 27:
						text4 = ClipboardData.b("ᙯᵱ\u1b73ɵᙷᕹࡻ᭽\uf37f겁ﲃ\ueb85\ue487", num);
						goto IL_03AC;
					case 28:
						if (text3 != string.Empty)
						{
							num2 = 10;
							continue;
						}
						goto IL_045E;
					case 29:
						if (!A_0)
						{
							num2 = 16;
							continue;
						}
						num2 = 27;
						continue;
					case 30:
						goto IL_0145;
					case 31:
						goto IL_045E;
					case 32:
						goto IL_0200;
					case 33:
						if (flag)
						{
							goto IL_0326;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0100;
						default:
							if (false)
							{
							}
							num2 = 14;
							continue;
						}
						break;
					case 34:
						return;
					case 35:
						if (A_0)
						{
							num2 = 26;
							continue;
						}
						footnote.FootnoteType = FootnoteType.Endnote;
						this.\u1719.Add(dictionaryEntry);
						num2 = 0;
						continue;
					case 36:
						num2 = 6;
						continue;
					}
					break;
					IL_0100:
					num2 = 35;
					continue;
					IL_00E0:
					footnote = new Footnote(this.ᜄ);
					this.ᜏ(xmlReader, footnote);
					dictionaryEntry = new DictionaryEntry(text3, footnote);
					goto IL_0100;
					IL_0145:
					num2 = 33;
					continue;
					IL_0200:
					num2 = 18;
					continue;
					IL_0299:
					flag = false;
					num2 = 25;
					continue;
					IL_0326:
					text3 = xmlReader.GetAttribute(ClipboardData.b("\u196fᙱ", num), ClipboardData.b("ᡯٱsٵ䉷啹卻ൽ\ue37f\uea81\ue183\ueb85\ue987黎ꊋ\ue18d\ue08f\uf791望\uee95\uf597\uf699瀞\uf19d튟쾡얣튥\udba7蒩쎫\udcad\ud7af鶱쎳\ud9b5쪷\udeb9첻첽꾿ꇁꇃ뗅믇ꏉꋋ꧍뷏뻑ﯓ\ue4d5\ue8d7\uead9\ueadb\uf1dd跟菡跣裥", num));
					text2 = xmlReader.GetAttribute(ClipboardData.b("ѯୱѳ፵", num), ClipboardData.b("ᡯٱsٵ䉷啹卻ൽ\ue37f\uea81\ue183\ueb85\ue987黎ꊋ\ue18d\ue08f\uf791望\uee95\uf597\uf699瀞\uf19d튟쾡얣튥\udba7蒩쎫\udcad\ud7af鶱쎳\ud9b5쪷\udeb9첻첽꾿ꇁꇃ뗅믇ꏉꋋ꧍뷏뻑ﯓ\ue4d5\ue8d7\uead9\ueadb\uf1dd跟菡跣裥", num));
					num2 = 22;
					continue;
					IL_03AC:
					text = text4;
					spr_u22A = this.ᜀ(ClipboardData.b("ݯᵱٳት坷", num), text);
					num2 = 12;
					continue;
					IL_044D:
					flag = false;
					num2 = 31;
					continue;
					IL_045E:
					num2 = 23;
					continue;
					IL_0483:
					num2 = 2;
				}
			}
			return;
		}
	}

	// Token: 0x06001ED2 RID: 7890 RVA: 0x001F4B80 File Offset: 0x001F3B80
	private void ᜄ(XmlReader A_0, bool A_1)
	{
		Stream stream;
		for (;;)
		{
			stream = this.ᜢ(A_0);
			XmlReader xmlReader = spr\u23D7.ᜀ(stream);
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (!A_1)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0089;
						}
					}
					num = 1;
					continue;
				case 1:
					goto IL_0066;
				case 2:
					if (xmlReader.IsEmptyElement)
					{
						num = 3;
						continue;
					}
					num = 0;
					continue;
				case 3:
					return;
				}
				break;
			}
		}
		return;
		IL_0066:
		this.ᜄ.FootnoteNodes2010.Add(stream);
		return;
		IL_0089:
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜄ.EndnoteNodes2010.Add(stream);
	}

	// Token: 0x06001ED3 RID: 7891 RVA: 0x001F4C38 File Offset: 0x001F3C38
	private Footnote \u171C(XmlReader A_0)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			Footnote footnote;
			for (;;)
			{
				string attribute = A_0.GetAttribute(ClipboardData.b("ŧ\u0e69", num), ClipboardData.b("gṩᡫṭ䩯嵱孳յ᭷ቹ\u197b\u137d\ue17f\uf181ꪃ\ue985\uf887\uef89\ue28b\uf68dﶏﺑ\uf293秊\uea97\uf799ﶛ\uea9d펟財쮣풥쾧薩\udbab솭슯횱쒳쒵ힷ\ud9b9\ud9bb춽뎿ꯁ\uaac3ꇅꗇꛉ\ue3cbﳍ\ue0cf\ue2d1\ue2d3崙뗗믙뗛냝", num));
				string attribute2 = A_0.GetAttribute(ClipboardData.b("୧ὩὫ\u1a6dὯά㥳\u1775\u0a77ᅹ㩻ᅽ\uec7f\uee81\ueb83\uf185ﮇ", num), ClipboardData.b("gṩᡫṭ䩯嵱孳յ᭷ቹ\u197b\u137d\ue17f\uf181ꪃ\ue985\uf887\uef89\ue28b\uf68dﶏﺑ\uf293秊\uea97\uf799ﶛ\uea9d펟財쮣풥쾧薩\udbab솭슯횱쒳쒵ힷ\ud9b9\ud9bb춽뎿ꯁ\uaac3ꇅꗇꛉ\ue3cbﳍ\ue0cf\ue2d1\ue2d3崙뗗믙뗛냝", num));
				bool flag = true;
				string localName = A_0.LocalName;
				int num2 = 15;
				for (;;)
				{
					bool flag2;
					bool flag3;
					switch (num2)
					{
					case 0:
						flag2 = true;
						goto IL_017D;
					case 1:
						num2 = 13;
						continue;
					case 2:
						num2 = 10;
						continue;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01F4;
						default:
							if (false)
							{
							}
							goto IL_0143;
						}
						break;
					case 4:
						flag3 = true;
						goto IL_01EA;
					case 5:
						if (!(attribute2 == ClipboardData.b("塧", num)))
						{
							num2 = 2;
							continue;
						}
						num2 = 0;
						continue;
					case 6:
						if (attribute2 != null)
						{
							num2 = 9;
							continue;
						}
						goto IL_0143;
					case 7:
						goto IL_020F;
					case 8:
						this.ᜀ(A_0, footnote);
						if (true)
						{
						}
						num2 = 11;
						continue;
					case 9:
						num2 = 5;
						continue;
					case 10:
						flag2 = false;
						goto IL_017D;
					case 11:
						goto IL_01C5;
					case 12:
						if (attribute == null)
						{
							num2 = 7;
							continue;
						}
						num2 = 6;
						continue;
					case 13:
						flag3 = false;
						goto IL_01EA;
					case 14:
						if (!flag)
						{
							num2 = 8;
							continue;
						}
						return footnote;
					case 15:
						if (!localName.StartsWith(ClipboardData.b("\u0e67թ\u036b\u1a6dṯᵱs፵", num)))
						{
							num2 = 1;
							continue;
						}
						num2 = 4;
						continue;
					}
					break;
					IL_0143:
					bool flag4;
					footnote = this.ᜀ(flag4, attribute);
					num2 = 14;
					continue;
					IL_017D:
					flag = flag2;
					num2 = 3;
					continue;
					IL_01F4:
					num2 = 12;
					continue;
					IL_01EA:
					flag4 = flag3;
					this.\u1717 = flag4;
					goto IL_01F4;
				}
			}
			IL_01C5:
			return footnote;
			IL_020F:
			return null;
		}
		}
	}

	// Token: 0x06001ED4 RID: 7892 RVA: 0x001F4E6C File Offset: 0x001F3E6C
	private Footnote ᜀ(bool A_0, string A_1)
	{
		switch (0)
		{
		default:
		{
			Footnote footnote;
			for (;;)
			{
				footnote = null;
				int num = 8;
				for (;;)
				{
					int num2;
					int count;
					DictionaryEntry dictionaryEntry2;
					switch (num)
					{
					case 0:
						goto IL_01B9;
					case 1:
						num = 2;
						continue;
					case 2:
						return footnote;
					case 3:
						return footnote;
					case 4:
						return footnote;
					case 5:
						num2 = 0;
						count = this.ᜑ().Count;
						num = 0;
						continue;
					case 6:
						goto IL_0194;
					case 7:
						footnote = (Footnote)this.ᜑ()[num2].Value;
						num = 4;
						continue;
					case 8:
					{
						if (A_0)
						{
							num = 5;
							continue;
						}
						int num3 = 0;
						int count2 = this.ᜐ().Count;
						num = 6;
						continue;
					}
					case 9:
						goto IL_01C5;
					case 10:
						goto IL_01B9;
					case 11:
					{
						int num3;
						int count2;
						if (num3 >= count2)
						{
							num = 3;
							continue;
						}
						DictionaryEntry dictionaryEntry = this.ᜐ()[num3];
						num = 16;
						continue;
					}
					case 12:
						if (dictionaryEntry2.Key.ToString() == A_1)
						{
							num = 7;
							continue;
						}
						num2++;
						num = 10;
						continue;
					case 13:
						return footnote;
					case 14:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01C5;
						default:
							if (false)
							{
							}
							goto IL_0194;
						}
						break;
					case 15:
					{
						int num3;
						footnote = (Footnote)this.ᜐ()[num3].Value;
						num = 13;
						continue;
					}
					case 16:
					{
						DictionaryEntry dictionaryEntry;
						if (dictionaryEntry.Key.ToString() == A_1)
						{
							num = 15;
							continue;
						}
						int num3;
						num3++;
						num = 14;
						continue;
					}
					}
					break;
					IL_01C5:
					if (num2 >= count)
					{
						num = 1;
						continue;
					}
					dictionaryEntry2 = this.ᜑ()[num2];
					if (true)
					{
					}
					num = 12;
					continue;
					IL_0194:
					num = 11;
					continue;
					IL_01B9:
					num = 9;
				}
			}
			return footnote;
		}
		}
	}

	// Token: 0x06001ED5 RID: 7893 RVA: 0x001F50B4 File Offset: 0x001F40B4
	private void ᜀ(XmlReader A_0, Footnote A_1)
	{
		int num = 1;
		string attribute;
		string text;
		for (;;)
		{
			IL_0009:
			switch (0)
			{
			default:
				for (;;)
				{
					A_1.IsAutoNumbered = false;
					this.ᜀ(A_0);
					this.\u171B(A_0);
					attribute = A_0.GetAttribute(ClipboardData.b("Ŧ٨ժᥬ", num), ClipboardData.b("སᵨὪᵬ啮幰屲ٴᑶᅸṺၼṾ\uf280궂\uea84\uf786\uec88\ue58a\uf58c\ue28e\ufd90\uf592杖\ue596\uf498漢\ue99c\uec9e辠첢\ud7a4삦蚨\udcaa슬\uddae햰쎲잴\ud8b6\udab8\udeba캼첾\ua8c0귂ꋄ\uaac6ꗈ\ue4caￌￎ\ue1d0\ue5d2䀹뫖룘닚돜", num));
					text = A_0.GetAttribute(ClipboardData.b("ѦŨ੪Ὤ", num), ClipboardData.b("སᵨὪᵬ啮幰屲ٴᑶᅸṺၼṾ\uf280궂\uea84\uf786\uec88\ue58a\uf58c\ue28e\ufd90\uf592杖\ue596\uf498漢\ue99c\uec9e辠첢\ud7a4삦蚨\udcaa슬\uddae햰쎲잴\ud8b6\udab8\udeba캼첾\ua8c0귂ꋄ\uaac6ꗈ\ue4caￌￎ\ue1d0\ue5d2䀹뫖룘닚돜", num));
					string text2 = A_0.ReadString();
					int num2 = 0;
					for (;;)
					{
						if (true)
						{
						}
						switch (num2)
						{
						case 0:
							if (attribute != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_00C6;
						case 1:
							num2 = 4;
							continue;
						case 2:
							if (text2 != null)
							{
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0009;
								}
								if (false)
								{
								}
								num2 = 3;
								continue;
							}
							return;
						case 3:
							A_1.CustomMarker = text2;
							num2 = 6;
							continue;
						case 4:
							if (text != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_00C6;
						case 5:
							goto IL_0164;
						case 6:
							return;
						}
						break;
						IL_00C6:
						num2 = 2;
					}
				}
				break;
			}
		}
		IL_0164:
		A_1.SymbolFontName = attribute;
		text = text.Replace(ClipboardData.b("Ⅶ奨", num), string.Empty);
		byte b = byte.Parse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
		A_1.SymbolCode = b;
	}

	// Token: 0x06001ED6 RID: 7894 RVA: 0x001F523C File Offset: 0x001F423C
	private void \u171B(XmlReader A_0)
	{
		for (;;)
		{
			for (;;)
			{
				A_0.Read();
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 3;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						if (A_0.NodeType != XmlNodeType.Whitespace)
						{
							num = 0;
							continue;
						}
						break;
					case 2:
						if (true)
						{
						}
						num = 1;
						continue;
					case 3:
						if (!(A_0.LocalName == string.Empty))
						{
							num = 2;
							continue;
						}
						break;
					}
					break;
				}
			}
		}
	}

	// Token: 0x06001ED7 RID: 7895 RVA: 0x001F52DC File Offset: 0x001F42DC
	private TextRange ᜃ()
	{
		TextRange textRange;
		for (;;)
		{
			textRange = new TextRange(this.ᜄ);
			textRange.Text = '\u0002'.ToString();
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.\u1716 == null)
					{
						return textRange;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0075;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num = 2;
						continue;
					}
					break;
				case 1:
					return textRange;
				case 2:
					goto IL_0075;
				}
				break;
				IL_0075:
				textRange.ApplyCharacterFormat(this.\u1716);
				num = 1;
			}
		}
		return textRange;
	}

	// Token: 0x06001ED8 RID: 7896 RVA: 0x001F537C File Offset: 0x001F437C
	private ParagraphBase \u171A(XmlReader A_0)
	{
		int num = 18;
		Stream stream;
		for (;;)
		{
			stream = this.ᜢ(A_0);
			bool flag = this.ᜀ(stream, ClipboardData.b("᭷ᕹቻ\u0a7d\uf27f\ued81\ue883", num));
			bool flag2 = this.ᜀ(stream, ClipboardData.b("㝷㙹㥻ㅽ\ue27f\ue881\ue183\ue585ﲇ", num));
			if (true)
			{
			}
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0070;
				case 1:
					goto IL_00C1;
				case 2:
					if (flag2)
					{
						num2 = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007C;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 3:
					if (flag)
					{
						num2 = 1;
						continue;
					}
					goto IL_00CB;
				}
				break;
			}
		}
		IL_0070:
		return this.ᜅ(stream);
		IL_007C:
		stream.Position = 0L;
		return this.ᜃ(stream);
		IL_00C1:
		goto IL_007C;
		IL_00CB:
		return null;
	}

	// Token: 0x06001ED9 RID: 7897 RVA: 0x001F5458 File Offset: 0x001F4458
	private ParagraphBase ᜅ(Stream A_0)
	{
		int num = 9;
		switch (0)
		{
		default:
			for (;;)
			{
				DocOleObject docOleObject = new DocOleObject(this.ᜄ);
				XmlReader xmlReader = spr\u23D7.ᜀ(A_0);
				int num2 = 15;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 11;
						continue;
					case 1:
						if (true)
						{
						}
						goto IL_0173;
					case 2:
						goto IL_0173;
					case 3:
						return docOleObject;
					case 4:
						num2 = 16;
						continue;
					case 5:
						num2 = 12;
						continue;
					case 6:
						num2 = 18;
						continue;
					case 7:
						num2 = 8;
						continue;
					case 8:
					{
						string localName;
						if (!(localName == ClipboardData.b("ᵮᑰ\u1072Ŵ", num)))
						{
							num2 = 4;
							continue;
						}
						goto IL_015A;
					}
					case 9:
						goto IL_0173;
					case 10:
						goto IL_00A3;
					case 11:
					{
						string localName;
						if (!(localName == ClipboardData.b("\u206e㵰㙲㩴ᕶ፸ṺṼ\u0b7e", num)))
						{
							num2 = 5;
							continue;
						}
						this.ᜀ(xmlReader, docOleObject);
						num2 = 13;
						continue;
					}
					case 12:
						goto IL_0202;
					case 13:
						goto IL_0202;
					case 14:
						if (xmlReader.NodeType == XmlNodeType.Element)
						{
							num2 = 6;
							continue;
						}
						xmlReader.Read();
						num2 = 1;
						continue;
					case 15:
					{
						if (xmlReader.IsEmptyElement)
						{
							num2 = 10;
							continue;
						}
						string localName2 = xmlReader.LocalName;
						xmlReader.Read();
						this.ᜀ(xmlReader);
						num2 = 2;
						continue;
					}
					case 16:
					{
						string localName;
						if (!(localName == ClipboardData.b("ᱮᥰቲմቶ", num)))
						{
							num2 = 0;
							continue;
						}
						goto IL_015A;
					}
					case 17:
						goto IL_0202;
					case 18:
					{
						string localName;
						if ((localName = xmlReader.LocalName) != null)
						{
							num2 = 7;
							continue;
						}
						goto IL_0202;
					}
					case 19:
					{
						string localName2;
						if (!(xmlReader.LocalName != localName2))
						{
							num2 = 3;
							continue;
						}
						goto IL_00F4;
					}
					}
					break;
					IL_00F4:
					num2 = 14;
					continue;
					IL_0202:
					xmlReader.Read();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F4;
					default:
						if (false)
						{
						}
						num2 = 9;
						continue;
					}
					IL_015A:
					this.ᜁ(xmlReader, docOleObject);
					num2 = 17;
					continue;
					IL_0173:
					num2 = 19;
				}
			}
			IL_00A3:
			return null;
		}
	}

	// Token: 0x06001EDA RID: 7898 RVA: 0x001F56E4 File Offset: 0x001F46E4
	private void ᜁ(XmlReader A_0, DocOleObject A_1)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				bool flag;
				string attribute2;
				bool flag2;
				switch (num2)
				{
				case 0:
					goto IL_01B2;
				case 2:
					if (!this.ᜋ.StartsWith(ClipboardData.b("ṷᕹ፻\u0a7d\ue57f\uf081", num)))
					{
						num2 = 14;
						continue;
					}
					goto IL_00C9;
				case 3:
					num2 = 2;
					continue;
				case 4:
					if (!this.ᜋ.StartsWith(ClipboardData.b("ၷόᵻ\u1a7d\ue57f\uf081", num)))
					{
						num2 = 3;
						continue;
					}
					goto IL_00C9;
				case 5:
					flag = true;
					goto IL_01E7;
				case 6:
				{
					string attribute;
					if (attribute != null)
					{
						num2 = 19;
						continue;
					}
					goto IL_01C7;
				}
				case 7:
					if (attribute2 != null)
					{
						num2 = 10;
						continue;
					}
					return;
				case 8:
					goto IL_029F;
				case 9:
					return;
				case 10:
				{
					DocPicture docPicture;
					this.ᜀ(docPicture, attribute2);
					docPicture.IsShape = true;
					num2 = 0;
					continue;
				}
				case 11:
					if (A_0.IsEmptyElement)
					{
						num2 = 15;
						continue;
					}
					num2 = 4;
					continue;
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_029F;
					default:
						if (false)
						{
						}
						num2 = 8;
						continue;
					}
					break;
				case 13:
					goto IL_02C9;
				case 14:
					num2 = 17;
					continue;
				case 15:
					return;
				case 16:
				{
					if (A_0.LocalName != ClipboardData.b("ᅷ\u1779ᵻ\u197d\ue57f\ue681\ue583\uf285\ue987", num))
					{
						num2 = 9;
						continue;
					}
					string attribute = A_0.GetAttribute(ClipboardData.b("ᅷṹ", num), ClipboardData.b("ၷ\u0e79ࡻ\u0e7d멿궁ꮃ\uf585\ueb87\ue289\ue98b\ue38d\uf18f\ue191몓秊\ue897ﾙ\uf29b\ue69d춟캡슣즥\udaa7잩춫\udaad쎯鲱\udbb3쒵\udfb7閹펻\ud8bdꚿꯁꟃꏅ資ꗉ꿋믍뷏럑뫓ꋕ\uf7d7\ue8d9\uecdb\ueedd훟췡難菥蓧诩飫蟭鿯鳱蟳黵釷諹迻", num));
					DocPicture docPicture = new DocPicture(this.ᜄ);
					num2 = 6;
					continue;
				}
				case 17:
					flag = false;
					goto IL_01E7;
				case 18:
					goto IL_01C7;
				case 19:
				{
					if (true)
					{
					}
					DocPicture docPicture;
					docPicture.ᜀ(A_1);
					string attribute;
					this.ᜀ(docPicture, attribute, flag2, false);
					A_1.ᜀ(docPicture);
					num2 = 18;
					continue;
				}
				}
				if (A_0.LocalName != ClipboardData.b("୷ቹᵻ\u0e7d\ue57f", num))
				{
					num2 = 12;
					continue;
				}
				goto IL_00DB;
				IL_00C9:
				num2 = 5;
				continue;
				IL_00DB:
				num2 = 11;
				continue;
				IL_029F:
				if (A_0.LocalName != ClipboardData.b("\u0a77όύ\u0a7d", num))
				{
					num2 = 13;
					continue;
				}
				goto IL_00DB;
				IL_01C7:
				num2 = 7;
				continue;
				IL_01E7:
				flag2 = flag;
				attribute2 = A_0.GetAttribute(ClipboardData.b("୷\u0e79ջች\ue57f", num));
				A_0.ReadToFollowing(ClipboardData.b("ᅷ\u1779ᵻ\u197d\ue57f\ue681\ue583\uf285\ue987", num), ClipboardData.b("൷ࡹቻ䑽\uf37f\ue181\uec83\ue385\ue587\ueb89ﾋꎍﶏﮑ\uf793\ue495\uf797\ue999\uf39b\uf89d풟辡잣즥얧邩\udaab쎭\udcaf", num));
				num2 = 16;
			}
			return;
			IL_01B2:
			return;
			IL_02C9:
			throw new XmlException(ClipboardData.b("㝷㙹㥻幽\ue97f\uef81\ue583\ue185\ued87ꪉ\ue88b\uef8d\ue48f\uf391", num));
		}
		}
	}

	// Token: 0x06001EDB RID: 7899 RVA: 0x001F59FC File Offset: 0x001F49FC
	private void ᜀ(XmlReader A_0, DocOleObject A_1)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			int num2 = 24;
			string attribute3;
			spr\u22A5 spr_u22A;
			byte[] array;
			for (;;)
			{
				string attribute;
				string attribute2;
				string attribute4;
				string attribute5;
				switch (num2)
				{
				case 0:
					if (attribute == ClipboardData.b("㑷፹ቻᕽ", num))
					{
						num2 = 28;
						continue;
					}
					A_1.ᜀ(OleLinkType.Embed);
					num2 = 11;
					continue;
				case 1:
					goto IL_02B1;
				case 2:
					if (A_1.LinkType == OleLinkType.Embed)
					{
						num2 = 6;
						continue;
					}
					goto IL_0480;
				case 3:
					if (attribute2 != null)
					{
						num2 = 19;
						continue;
					}
					goto IL_0407;
				case 4:
					if (true)
					{
					}
					num2 = 0;
					continue;
				case 5:
					goto IL_0407;
				case 6:
					spr_u22A = this.ᜨ(attribute3);
					num2 = 15;
					continue;
				case 7:
					if (attribute2 == ClipboardData.b("㭷ᕹቻ\u0a7d\ue57f\uec81\uf083", num))
					{
						goto IL_00F2;
					}
					goto IL_0407;
				case 8:
					array = new byte[spr_u22A.ᜁ().Length];
					spr_u22A.ᜁ().Read(array, 0, array.Length);
					num2 = 26;
					continue;
				case 9:
					if (attribute4 != null)
					{
						num2 = 13;
						continue;
					}
					goto IL_01DD;
				case 10:
					goto IL_01D8;
				case 11:
					goto IL_02FD;
				case 12:
					if (A_1.OleObjectType == OleObjectType.Package)
					{
						num2 = 16;
						continue;
					}
					goto IL_028D;
				case 13:
					A_1.OleStorageName = attribute4.Replace(ClipboardData.b("❷", num), string.Empty);
					num2 = 18;
					continue;
				case 14:
					A_1.DisplayAsIcon = false;
					num2 = 5;
					continue;
				case 15:
					if (spr_u22A == null)
					{
						num2 = 23;
						continue;
					}
					array = null;
					spr_u22A.ᜁ().Position = 0L;
					A_1.ᜑ = spr_u22A.ᜁ();
					num2 = 17;
					continue;
				case 16:
				{
					sprḴ sprḴ;
					A_1.ᜀ(sprḴ.ᜀ(), sprḴ.ᜁ());
					num2 = 10;
					continue;
				}
				case 17:
				{
					if (this.ᜀ(A_1.OleObjectType))
					{
						num2 = 8;
						continue;
					}
					spr\u20BF spr_u20BF = new spr\u20BF(spr_u22A.ᜁ());
					sprḴ sprḴ = new sprḴ();
					sprḴ.ᜂ(spr_u20BF.ᜇ());
					array = sprḴ.ᜃ();
					num2 = 12;
					continue;
				}
				case 18:
					goto IL_01DD;
				case 19:
					num2 = 7;
					continue;
				case 20:
					if (attribute5 != null)
					{
						num2 = 27;
						continue;
					}
					goto IL_02B1;
				case 21:
					if (attribute != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_02FD;
				case 22:
					goto IL_00C7;
				case 23:
					return;
				case 25:
					goto IL_02FD;
				case 26:
					goto IL_014F;
				case 27:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F2;
					default:
						if (false)
						{
						}
						A_1.ObjectType = attribute5;
						num2 = 1;
						continue;
					}
					break;
				case 28:
					A_1.ᜀ(OleLinkType.Link);
					num2 = 25;
					continue;
				}
				if (A_0.LocalName != ClipboardData.b("㝷㙹㥻ㅽ\ue27f\ue881\ue183\ue585ﲇ", num))
				{
					num2 = 22;
					continue;
				}
				attribute = A_0.GetAttribute(ClipboardData.b("ⱷ\u0379౻᭽", num));
				num2 = 21;
				continue;
				IL_00F2:
				num2 = 14;
				continue;
				IL_01DD:
				attribute2 = A_0.GetAttribute(ClipboardData.b("㱷ࡹᵻॽ셿\uf181\uf483\ue385\ueb87ﺉ", num));
				num2 = 3;
				continue;
				IL_02B1:
				attribute4 = A_0.GetAttribute(ClipboardData.b("㝷\u1879ᙻ᭽\ue37f\uf681춃슅", num));
				num2 = 9;
				continue;
				IL_02FD:
				attribute5 = A_0.GetAttribute(ClipboardData.b("⡷ࡹ፻\u197d쥿욁", num));
				num2 = 20;
				continue;
				IL_0407:
				attribute3 = A_0.GetAttribute(ClipboardData.b("ᅷṹ", num), ClipboardData.b("ၷ\u0e79ࡻ\u0e7d멿궁ꮃ\uf585\ueb87\ue289\ue98b\ue38d\uf18f\ue191몓秊\ue897ﾙ\uf29b\ue69d춟캡슣즥\udaa7잩춫\udaad쎯鲱\udbb3쒵\udfb7閹펻\ud8bdꚿꯁꟃꏅ資ꗉ꿋믍뷏럑뫓ꋕ\uf7d7\ue8d9\uecdb\ueedd훟췡難菥蓧诩飫蟭鿯鳱蟳黵釷諹迻", num));
				num2 = 2;
			}
			IL_00C7:
			throw new XmlException(ClipboardData.b("㝷㙹㥻幽콿\ue081\uee83\ue385\ueb87ﺉ겋\uea8d\uf18f\ue691\uf593", num));
			IL_014F:
			IL_01D8:
			IL_028D:
			spr_u22A.ᜁ().Position = 0L;
			A_1.ᜀ(array);
			A_1.ᜀ(array, string.Empty);
			return;
			IL_0480:
			A_1.LinkPath = this.ᜧ(attribute3);
			return;
		}
		}
	}

	// Token: 0x06001EDC RID: 7900 RVA: 0x001F5E98 File Offset: 0x001F4E98
	private spr\u22A5 ᜨ(string A_0)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			string text;
			for (;;)
			{
				bool flag;
				bool flag2;
				switch (num2)
				{
				case 0:
					if (flag)
					{
						num2 = 9;
						continue;
					}
					text = this.ᜎ[A_0].Value.ToString();
					num2 = 11;
					continue;
				case 1:
					flag2 = true;
					goto IL_0172;
				case 2:
					num2 = 10;
					continue;
				case 3:
					if (text == null)
					{
						num2 = 8;
						continue;
					}
					goto IL_01A7;
				case 4:
					goto IL_0155;
				case 5:
					flag2 = false;
					goto IL_0172;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0135;
					default:
						if (false)
						{
						}
						num2 = 5;
						continue;
					}
					break;
				case 8:
					goto IL_0170;
				case 9:
				{
					Dictionary<string, DictionaryEntry> dictionary = this.ᜅ(this.ᜋ);
					text = (string)dictionary[A_0].Value;
					num2 = 4;
					continue;
				}
				case 10:
					if (!this.ᜋ.StartsWith(ClipboardData.b("ၵ\u1777ᕹࡻ᭽\uf27f", num)))
					{
						goto IL_0135;
					}
					goto IL_0198;
				case 11:
					goto IL_0155;
				}
				if (!this.ᜋ.StartsWith(ClipboardData.b("ṵᵷ᭹\u187b᭽\uf27f", num)))
				{
					num2 = 2;
					continue;
				}
				goto IL_0198;
				IL_0135:
				if (true)
				{
				}
				num2 = 6;
				continue;
				IL_0155:
				num2 = 3;
				continue;
				IL_0172:
				flag = flag2;
				text = null;
				num2 = 0;
				continue;
				IL_0198:
				num2 = 1;
			}
			IL_0170:
			return null;
			IL_01A7:
			text = text.Replace(ClipboardData.b("፵ᕷ\u1879\u197b\u1a7d\ue47f\ueb81\uea83\ue185ﮇꖉ", num), null);
			return this.ᜀ(ClipboardData.b("ŵ\u1777ࡹ\u187b兽\ue57f\uef81\ue683\ue385\uec87\uee89\ue58b\ue08d\uf78f\ue191뮓", num), text);
		}
		}
	}

	// Token: 0x06001EDD RID: 7901 RVA: 0x001F6078 File Offset: 0x001F5078
	private string ᜧ(string A_0)
	{
		int num = 5;
		string text;
		for (;;)
		{
			bool flag = false;
			text = null;
			if (true)
			{
			}
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0048;
				case 1:
					if (!flag)
					{
						num2 = 2;
						continue;
					}
					goto IL_0048;
				case 2:
					goto IL_0044;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0044;
					default:
						if (false)
						{
						}
						if (text == null)
						{
							num2 = 4;
							continue;
						}
						goto IL_00AA;
					}
					break;
				case 4:
					goto IL_0077;
				}
				break;
				IL_0044:
				text = this.ᜎ[A_0].Value.ToString();
				num2 = 0;
				continue;
				IL_0048:
				num2 = 3;
			}
		}
		IL_0077:
		return null;
		IL_00AA:
		return text.Replace(ClipboardData.b("൪Ѭ\u036eᑰ䥲婴塶", num), string.Empty);
	}

	// Token: 0x06001EDE RID: 7902 RVA: 0x001F6148 File Offset: 0x001F5148
	private bool ᜀ(OleObjectType A_0)
	{
		bool flag;
		for (;;)
		{
			flag = false;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0 != OleObjectType.ExcelWorksheet)
					{
						num = 9;
						continue;
					}
					goto IL_0172;
				case 1:
					if (A_0 != OleObjectType.Excel_97_2003_Worksheet)
					{
						num = 28;
						continue;
					}
					goto IL_0172;
				case 2:
					if (A_0 != OleObjectType.ExcelBinaryWorksheet)
					{
						num = 7;
						continue;
					}
					goto IL_0172;
				case 3:
					if (A_0 != OleObjectType.PowerPointPresentation)
					{
						if (true)
						{
						}
						num = 16;
						continue;
					}
					goto IL_0172;
				case 4:
					num = 19;
					continue;
				case 5:
					num = 22;
					continue;
				case 6:
					if (A_0 != OleObjectType.PowerPoint_97_2003_Presentation)
					{
						num = 29;
						continue;
					}
					goto IL_0172;
				case 7:
					num = 17;
					continue;
				case 8:
					if (A_0 != OleObjectType.PowerPointSlide)
					{
						num = 14;
						continue;
					}
					goto IL_0172;
				case 9:
					num = 6;
					continue;
				case 10:
					num = 3;
					continue;
				case 11:
					if (A_0 != OleObjectType.PowerPoint_97_2003_Slide)
					{
						num = 4;
						continue;
					}
					goto IL_0172;
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01AE;
					default:
						if (false)
						{
						}
						num = 20;
						continue;
					}
					break;
				case 13:
					num = 27;
					continue;
				case 14:
					num = 21;
					continue;
				case 15:
					goto IL_0172;
				case 16:
					num = 8;
					continue;
				case 17:
					if (A_0 != OleObjectType.ExcelChart)
					{
						num = 30;
						continue;
					}
					goto IL_0172;
				case 18:
					if (A_0 != OleObjectType.PowerPointMacroSlide)
					{
						num = 10;
						continue;
					}
					goto IL_0172;
				case 19:
					if (A_0 != OleObjectType.PowerPointMacroPresentation)
					{
						num = 24;
						continue;
					}
					goto IL_0172;
				case 20:
					if (A_0 != OleObjectType.Word_97_2003_Document)
					{
						num = 5;
						continue;
					}
					goto IL_0172;
				case 21:
					if (A_0 != OleObjectType.VisioDrawing)
					{
						num = 12;
						continue;
					}
					goto IL_0172;
				case 22:
					if (A_0 != OleObjectType.WordDocument)
					{
						num = 13;
						continue;
					}
					goto IL_0172;
				case 23:
					if (A_0 != OleObjectType.ExcelMacroWorksheet)
					{
						num = 25;
						continue;
					}
					goto IL_0172;
				case 24:
					num = 18;
					continue;
				case 25:
					goto IL_01AE;
				case 26:
					return flag;
				case 27:
					if (A_0 == OleObjectType.WordMacroDocument)
					{
						num = 15;
						continue;
					}
					return flag;
				case 28:
					num = 2;
					continue;
				case 29:
					num = 11;
					continue;
				case 30:
					num = 23;
					continue;
				}
				break;
				IL_0172:
				flag = true;
				num = 26;
				continue;
				IL_01AE:
				num = 0;
			}
		}
		return flag;
	}

	// Token: 0x06001EDF RID: 7903 RVA: 0x001F6408 File Offset: 0x001F5408
	private bool ᜀ(Stream A_0, string A_1)
	{
		for (;;)
		{
			IL_001C:
			XmlReader xmlReader;
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_004F:
				goto IL_005B;
			default:
				if (false)
				{
				}
				A_0.Position = 0L;
				xmlReader = spr\u23D7.ᜀ(A_0);
				num = 1;
				break;
			}
			for (;;)
			{
				IL_0002:
				switch (num)
				{
				case 0:
					if (!xmlReader.Read())
					{
						num = 4;
						continue;
					}
					num = 3;
					continue;
				case 1:
					goto IL_004F;
				case 2:
					goto IL_00AB;
				case 3:
					if (xmlReader.LocalName == A_1)
					{
						if (true)
						{
						}
						num = 2;
						continue;
					}
					goto IL_005B;
				case 4:
					goto IL_0073;
				}
				goto IL_001C;
			}
			IL_005B:
			num = 0;
			goto IL_0002;
		}
		IL_0073:
		A_0.Position = 0L;
		return false;
		IL_00AB:
		A_0.Position = 0L;
		return true;
	}

	// Token: 0x06001EE0 RID: 7904 RVA: 0x001F64CC File Offset: 0x001F54CC
	private ParagraphBase ᜀ(XmlReader A_0, ParagraphItemCollection A_1, MemoryStream A_2)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			MemoryStream memoryStream;
			XmlReader xmlReader;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_006B;
				case 1:
					goto IL_0147;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B8;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 3:
					goto IL_00B8;
				}
				if (A_0.LocalName != ClipboardData.b("ᡧ\u0369ཫ\u1a6d", num))
				{
					num2 = 0;
					continue;
				}
				memoryStream = this.ᜢ(A_0);
				memoryStream.Position = 0L;
				Spire.Doc.Documents.Converters.ShapeType shapeType = this.ᜀ(memoryStream);
				memoryStream.Position = 0L;
				xmlReader = spr\u23D7.ᜀ(memoryStream);
				Spire.Doc.Documents.Converters.ShapeType shapeType2 = shapeType;
				num2 = 3;
				continue;
				IL_00B8:
				switch (shapeType2)
				{
				case Spire.Doc.Documents.Converters.ShapeType.TextboxShape:
					goto IL_0132;
				case Spire.Doc.Documents.Converters.ShapeType.GroupedShape:
					goto IL_012A;
				case Spire.Doc.Documents.Converters.ShapeType.PictureShape:
					goto IL_007A;
				case Spire.Doc.Documents.Converters.ShapeType.WatermarkShape:
					goto IL_0070;
				case Spire.Doc.Documents.Converters.ShapeType.OleObject:
					goto IL_0105;
				default:
					num2 = 2;
					break;
				}
			}
			IL_006B:
			throw new XmlException(ClipboardData.b("ᡧ\u0369ཫ\u1a6dկqᅳ噵୷ቹᵻ\u0e7d\ue57fꊁ\ue183\uea85\ued87\ue789\ue98b\ue08d\ue48f", num));
			IL_0070:
			this.ᜀ(memoryStream, A_1);
			return null;
			IL_007A:
			return this.ᜁ(memoryStream);
			IL_0105:
			memoryStream.Position = 0L;
			return this.ᜀ(xmlReader, memoryStream);
			IL_012A:
			return this.ᜃ(memoryStream);
			IL_0132:
			return this.ᜀ(memoryStream, A_2);
			IL_0147:
			sprᩍ sprᩍ = this.ᜄ(memoryStream);
			memoryStream.Position = 0L;
			spr\u24D5 spr_u24D = this.ᜃ(memoryStream);
			spr_u24D.ᜀ(sprᩍ);
			return spr_u24D;
		}
		}
	}

	// Token: 0x06001EE1 RID: 7905 RVA: 0x001F6648 File Offset: 0x001F5648
	private sprᩍ ᜄ(MemoryStream A_0)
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
		A_0.Position = 0L;
		return spr\u1DE1.ᜂ(new sprᨉ(A_0, this.ᜄ, this));
	}

	// Token: 0x06001EE2 RID: 7906 RVA: 0x001F66A4 File Offset: 0x001F56A4
	private ParagraphBase ᜃ(MemoryStream A_0)
	{
		int num = 8;
		for (;;)
		{
			IL_0025:
			A_0.Position = 0L;
			XmlReader xmlReader = spr\u23D7.ᜀ(A_0);
			for (;;)
			{
				IL_0034:
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_007B;
					case 1:
						if (xmlReader.EOF)
						{
							num2 = 0;
							continue;
						}
						goto IL_00DB;
					case 2:
						xmlReader.ReadToFollowing(ClipboardData.b("७ɯᵱųٵ", num), ClipboardData.b("\u1b6dɯᱱ乳յ᭷ቹ\u197b\u137d\ue17f\uf181\ua983\ueb85\ue187\ue989ﺋ\ue18d\ue38f\ufd91\uf293\ue295떗蓮\uf39b\uf39d骟풡즣쪥", num));
						num2 = 3;
						continue;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0034;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							goto IL_0063;
						}
						break;
					case 4:
						if (xmlReader.LocalName != ClipboardData.b("७ɯᵱųٵ", num))
						{
							num2 = 2;
							continue;
						}
						goto IL_0063;
					}
					goto IL_0025;
					IL_0063:
					num2 = 1;
				}
			}
		}
		IL_007B:
		return null;
		IL_00DB:
		sprᩍ sprᩍ = this.ᜄ(A_0);
		A_0.Position = 0L;
		spr\u24D5 spr_u24D = this.ᜃ(A_0);
		spr_u24D.ᜀ(sprᩍ);
		return spr_u24D;
	}

	// Token: 0x06001EE3 RID: 7907 RVA: 0x001F67AC File Offset: 0x001F57AC
	private void ᜀ(MemoryStream A_0, ParagraphItemCollection A_1)
	{
		int num = 14;
		int num2 = 10;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return;
			case 1:
				goto IL_00ED;
			case 2:
			{
				string text;
				if (text.StartsWith(ClipboardData.b("⑳\u1975\u0f77ό\u0e7b\u2e7d\uec7f\uf781\uf783톅\ue987ﺉ\ue98bﲍ\udd8f\uf391\ue693ﶕ힗\uf899\uf69bﮝ쎟횡", num)))
				{
					num2 = 3;
					continue;
				}
				num2 = 12;
				continue;
			}
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00ED;
				default:
					if (false)
					{
					}
					this.ᜄ(A_0);
					num2 = 1;
					continue;
				}
				break;
			case 4:
				this.ᜂ(A_0);
				num2 = 9;
				continue;
			case 5:
			{
				HeaderFooter headerFooter = A_1.OwnerBase.OwnerBase as HeaderFooter;
				num2 = 8;
				continue;
			}
			case 6:
				if (true)
				{
				}
				if (A_1.OwnerBase.OwnerBase is HeaderFooter)
				{
					num2 = 5;
					continue;
				}
				return;
			case 7:
			{
				HeaderFooter headerFooter;
				headerFooter.WriteWatermark = true;
				num2 = 0;
				continue;
			}
			case 8:
			{
				HeaderFooter headerFooter;
				if (headerFooter != null)
				{
					num2 = 7;
					continue;
				}
				return;
			}
			case 9:
				goto IL_006C;
			case 11:
			{
				string text = this.ᜀ(A_0, ClipboardData.b("ݳṵ\u1977\u0a79\u197b", num), ClipboardData.b("ᵳት", num), null);
				num2 = 2;
				continue;
			}
			case 12:
			{
				string text;
				if (text.StartsWith(ClipboardData.b("⍳\u1975\u0a77ṹⱻ\u177d\ue37f\uf681\uf183\uf485\ued87\udd89\ued8b揄\uf58f\ue091煉\uf795\uea97\uf199", num)))
				{
					num2 = 4;
					continue;
				}
				goto IL_006C;
			}
			}
			if (this.ᜄ.Watermark.Type == WatermarkType.NoWatermark)
			{
				num2 = 11;
				continue;
			}
			IL_006C:
			num2 = 6;
			continue;
			IL_00ED:
			goto IL_006C;
		}
	}

	// Token: 0x06001EE4 RID: 7908 RVA: 0x001F697C File Offset: 0x001F597C
	private void ᜂ(MemoryStream A_0)
	{
		int num = 3;
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			PictureWatermark pictureWatermark;
			for (;;)
			{
				this.ᜄ.ᜀ(WatermarkType.PictureWatermark);
				pictureWatermark = this.ᜄ.Watermark as PictureWatermark;
				string text = this.ᜀ(A_0, ClipboardData.b("h٪౬\u086eᑰ\u1772ᑴͶᡸ", num), ClipboardData.b("hཪ", num), ClipboardData.b("ŨὪᥬὮ䭰屲婴Ѷ\u1a78፺\u187cቾ\ue080\uf082ꮄ\ue886麗\uee8a\ue38c\uf78eﲐﾒ\uf394\uf896\ueb98\uf69aﲜ\ueb9e튠趢쪤햦캨蒪슬즮ힰ\udab2횴튶ﶸ풺\udebc쪾곀ꛂꯄ돆\ue6c8流\ufdccￎ\ue7d0ﳒ\ua7d4닖뗘뫚\ua9dc뛞軠跢雤迦胨鯪黬", num));
				DocPicture docPicture = new DocPicture(this.ᜄ);
				this.ᜀ(docPicture, text, true, false);
				pictureWatermark.WordPicture = docPicture;
				string text2 = this.ᜀ(A_0, ClipboardData.b("h٪౬\u086eᑰ\u1772ᑴͶᡸ", num), ClipboardData.b("\u0e68੪ѬŮ", num), null);
				string text3 = this.ᜀ(A_0, ClipboardData.b("h٪౬\u086eᑰ\u1772ᑴͶᡸ", num), ClipboardData.b("୨ݪ౬౮\u1a70ὲ\u1074Ŷᱸ\u177a", num), null);
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0123;
					case 1:
						if (text3 == null)
						{
							num2 = 2;
							continue;
						}
						goto IL_0169;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							pictureWatermark.IsWashout = false;
							num2 = 0;
							continue;
						}
						break;
					case 3:
						num2 = 1;
						continue;
					case 4:
						if (text2 == null)
						{
							num2 = 3;
							continue;
						}
						goto IL_0169;
					}
					break;
				}
			}
			IL_0123:
			IL_0169:
			A_0.Position = 0L;
			XmlReader xmlReader = spr\u23D7.ᜀ(A_0);
			this.ᜀ(xmlReader, pictureWatermark);
			return;
		}
		}
	}

	// Token: 0x06001EE5 RID: 7909 RVA: 0x001F6B0C File Offset: 0x001F5B0C
	private void ᜀ(XmlReader A_0, PictureWatermark A_1)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			int num2 = 14;
			for (;;)
			{
				string localName2;
				int num5;
				switch (num2)
				{
				case 0:
					goto IL_00C8;
				case 1:
				{
					float num3;
					A_1.WordPicture.Height = num3;
					float num4;
					A_1.WordPicture.Width = num4;
					num2 = 31;
					continue;
				}
				case 2:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 21;
						continue;
					}
					goto IL_0157;
				}
				case 3:
					return;
				case 4:
					goto IL_038C;
				case 5:
				{
					float num4;
					if (num4 != 3.4028235E+38f)
					{
						goto IL_00DC;
					}
					goto IL_0157;
				}
				case 6:
					if (A_0.NodeType != XmlNodeType.EndElement)
					{
						num2 = 17;
						continue;
					}
					return;
				case 7:
					if (!(A_0.LocalName != localName2))
					{
						num2 = 15;
						continue;
					}
					num2 = 8;
					continue;
				case 8:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 12;
						continue;
					}
					A_0.Read();
					num2 = 16;
					continue;
				case 9:
				{
					string attribute = A_0.GetAttribute(ClipboardData.b("୷\u0e79ջች\ue57f", num));
					num2 = 13;
					continue;
				}
				case 10:
					goto IL_038C;
				case 11:
				{
					string localName;
					if (localName == ClipboardData.b("୷ቹᵻ\u0e7d\ue57f", num))
					{
						num2 = 9;
						continue;
					}
					goto IL_0157;
				}
				case 12:
					num2 = 2;
					continue;
				case 13:
				{
					string attribute;
					if (attribute == null)
					{
						num2 = 23;
						continue;
					}
					float num4 = float.MaxValue;
					float num3 = float.MaxValue;
					string[] array = attribute.Split(new char[] { ';' });
					string text = null;
					num5 = 0;
					int num6 = array.Length;
					num2 = 4;
					continue;
				}
				case 15:
					return;
				case 16:
					goto IL_01BA;
				case 17:
					num2 = 7;
					continue;
				case 18:
				{
					string text = text.Replace(ClipboardData.b("\u0f77፹\u187b\u0a7d\ue87f뢁", num), string.Empty);
					float num4 = this.ᜎ(text);
					num2 = 26;
					continue;
				}
				case 19:
					goto IL_01BA;
				case 20:
				{
					string text = text.Replace(ClipboardData.b("ၷόᕻ\u197d\ue87f\uf681뺃", num), string.Empty);
					float num3 = this.ᜎ(text);
					num2 = 29;
					continue;
				}
				case 21:
					num2 = 11;
					continue;
				case 22:
				{
					int num6;
					if (num5 >= num6)
					{
						num2 = 0;
						continue;
					}
					string[] array;
					string text = array[num5];
					num2 = 25;
					continue;
				}
				case 23:
					return;
				case 24:
				{
					float num3;
					if (num3 != 3.4028235E+38f)
					{
						num2 = 1;
						continue;
					}
					goto IL_0157;
				}
				case 25:
				{
					string text;
					if (!text.StartsWith(ClipboardData.b("\u0f77፹\u187b\u0a7d\ue87f뢁", num)))
					{
						num2 = 30;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DC;
					default:
						if (false)
						{
						}
						num2 = 18;
						continue;
					}
					break;
				}
				case 26:
					goto IL_0407;
				case 27:
					num2 = 24;
					continue;
				case 28:
					goto IL_01BA;
				case 29:
					goto IL_00C8;
				case 30:
				{
					string text;
					if (text.StartsWith(ClipboardData.b("ၷόᕻ\u197d\ue87f\uf681뺃", num)))
					{
						num2 = 20;
						continue;
					}
					goto IL_0407;
				}
				case 31:
					goto IL_0157;
				}
				if (A_0.IsEmptyElement)
				{
					num2 = 3;
					continue;
				}
				localName2 = A_0.LocalName;
				num2 = 19;
				continue;
				IL_00C8:
				num2 = 5;
				continue;
				IL_00DC:
				num2 = 27;
				continue;
				IL_0157:
				A_0.Read();
				num2 = 28;
				continue;
				IL_01BA:
				if (true)
				{
				}
				num2 = 6;
				continue;
				IL_038C:
				num2 = 22;
				continue;
				IL_0407:
				num5++;
				num2 = 10;
			}
			return;
		}
		}
	}

	// Token: 0x06001EE6 RID: 7910 RVA: 0x001F6F38 File Offset: 0x001F5F38
	private void ᜄ(Stream A_0)
	{
		int num = 18;
		TextWatermark textWatermark;
		for (;;)
		{
			this.ᜄ.ᜀ(WatermarkType.TextWatermark);
			textWatermark = this.ᜄ.Watermark as TextWatermark;
			string text = this.ᜀ(A_0, ClipboardData.b("ṷ፹ၻች", num), ClipboardData.b("\u1777\u0a79ᵻᵽ\ue97f\uf681ﶃ", num), null);
			int num2 = 0;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				case 1:
					goto IL_002B;
				default:
					goto IL_002B;
				}
				IL_0098:
				if (text == null)
				{
					num2 = 2;
					continue;
				}
				goto IL_00BC;
				IL_002B:
				if (false)
				{
				}
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_0098;
				case 1:
					goto IL_00BA;
				case 2:
					textWatermark.Semitransparent = false;
					num2 = 1;
					continue;
				}
				break;
			}
		}
		IL_00BA:
		IL_00BC:
		XmlReader xmlReader = spr\u23D7.ᜀ(A_0);
		this.ᜁ(xmlReader, textWatermark);
	}

	// Token: 0x06001EE7 RID: 7911 RVA: 0x001F7010 File Offset: 0x001F6010
	private void ᜁ(XmlReader A_0, TextWatermark A_1)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			int num2 = 13;
			for (;;)
			{
				string localName2;
				switch (num2)
				{
				case 0:
					goto IL_0226;
				case 1:
					A_1.Color = Color.Empty;
					num2 = 24;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_038E;
					default:
					{
						if (false)
						{
						}
						string localName;
						if (!(localName == ClipboardData.b("ṬݮၰͲ\u1074", num)))
						{
							num2 = 9;
							continue;
						}
						string attribute = A_0.GetAttribute(ClipboardData.b("୬ٮᵰὲᙴᡶᕸᑺ\u0f7c", num));
						num2 = 14;
						continue;
					}
					}
					break;
				case 3:
					goto IL_01C2;
				case 4:
					num2 = 2;
					continue;
				case 5:
					if (A_0.GetAttribute(ClipboardData.b("Ṭ\u1b6eͰ\u1a72᭴ၶ", num)) != null)
					{
						num2 = 17;
						continue;
					}
					goto IL_01C2;
				case 6:
					return;
				case 7:
					goto IL_0126;
				case 8:
					if (A_0.GetAttribute(ClipboardData.b("Ṭ\u1b6eࡰὲ\u1074", num)) != null)
					{
						num2 = 19;
						continue;
					}
					goto IL_0226;
				case 9:
					num2 = 0;
					continue;
				case 10:
					goto IL_0226;
				case 11:
					num2 = 21;
					continue;
				case 12:
					num2 = 23;
					continue;
				case 14:
				{
					string attribute;
					if (attribute == null)
					{
						goto IL_038E;
					}
					if (true)
					{
					}
					num2 = 20;
					continue;
				}
				case 15:
					goto IL_023B;
				case 16:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 11;
						continue;
					}
					A_0.Read();
					num2 = 26;
					continue;
				case 17:
					A_1.Text = A_0.GetAttribute(ClipboardData.b("Ṭ\u1b6eͰ\u1a72᭴ၶ", num));
					num2 = 3;
					continue;
				case 18:
					if (!(A_0.LocalName != localName2))
					{
						num2 = 6;
						continue;
					}
					num2 = 16;
					continue;
				case 19:
				{
					int num3 = A_1.ShapeHeightInPixels;
					int num4 = A_1.ShapeWidthInPixels;
					this.ᜀ(A_0, A_1, num3, num4);
					num2 = 25;
					continue;
				}
				case 20:
				{
					string attribute;
					if (attribute == ClipboardData.b("౬\u1a6eհᱲ", num))
					{
						num2 = 1;
						continue;
					}
					A_1.Color = this.ᜃ(attribute);
					num2 = 7;
					continue;
				}
				case 21:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 12;
						continue;
					}
					goto IL_0226;
				}
				case 22:
					goto IL_023B;
				case 23:
				{
					string localName;
					if (!(localName == ClipboardData.b("ᥬ੮॰ݲմᙶ൸፺", num)))
					{
						num2 = 4;
						continue;
					}
					num2 = 5;
					continue;
				}
				case 24:
					goto IL_0126;
				case 25:
					goto IL_0226;
				case 26:
					goto IL_023B;
				case 27:
					return;
				case 28:
					return;
				}
				if (A_0.IsEmptyElement)
				{
					num2 = 27;
					continue;
				}
				localName2 = A_0.LocalName;
				A_0.Read();
				num2 = 22;
				continue;
				IL_0126:
				this.ᜀ(A_0, A_1);
				num2 = 10;
				continue;
				IL_01C2:
				num2 = 8;
				continue;
				IL_0226:
				A_0.Read();
				num2 = 15;
				continue;
				IL_023B:
				num2 = 18;
				continue;
				IL_038E:
				num2 = 28;
			}
			return;
		}
		}
	}

	// Token: 0x06001EE8 RID: 7912 RVA: 0x001F73BC File Offset: 0x001F63BC
	private void ᜀ(XmlReader A_0, TextWatermark A_1)
	{
		int num = 3;
		switch (0)
		{
		default:
			for (;;)
			{
				string attribute = A_0.GetAttribute(ClipboardData.b("\u1a68Ὢᑬ\u036eᑰ", num));
				int num2 = 4;
				for (;;)
				{
					string text;
					int num3;
					switch (num2)
					{
					case 0:
						goto IL_0200;
					case 1:
						return;
					case 2:
						if (text.StartsWith(ClipboardData.b("Ũ\u0e6aѬ\u086eᥰݲ佴", num)))
						{
							num2 = 6;
							continue;
						}
						num2 = 9;
						continue;
					case 3:
						if (!text.StartsWith(ClipboardData.b("Ṩɪ६\u1b6eᥰ䥲", num)))
						{
							num2 = 2;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_013E;
						default:
							if (false)
							{
							}
							num2 = 15;
							continue;
						}
						break;
					case 4:
					{
						if (attribute.Length == 0)
						{
							num2 = 17;
							continue;
						}
						string[] array = attribute.Split(new char[] { ';' });
						text = null;
						bool flag = true;
						num3 = 0;
						int num4 = array.Length;
						num2 = 0;
						continue;
					}
					case 5:
						goto IL_00A2;
					case 6:
						if (true)
						{
						}
						text = text.Replace(ClipboardData.b("Ũ\u0e6aѬ\u086eᥰݲ佴", num), string.Empty);
						A_1.ShapeHeightInPixels = (int)(this.ᜎ(text) * 20f);
						num2 = 5;
						continue;
					case 7:
						goto IL_00A2;
					case 8:
						A_1.Layout = WatermarkLayout.Horizontal;
						num2 = 1;
						continue;
					case 9:
						if (text.StartsWith(ClipboardData.b("᭨Ѫᥬ\u0e6eհ\u1a72\u1a74\u1976", num)))
						{
							num2 = 16;
							continue;
						}
						goto IL_00A2;
					case 10:
						goto IL_0200;
					case 11:
						goto IL_00A2;
					case 12:
					{
						int num4;
						if (num3 >= num4)
						{
							num2 = 14;
							continue;
						}
						string[] array;
						text = array[num3];
						num2 = 3;
						continue;
					}
					case 13:
					{
						bool flag;
						if (flag)
						{
							num2 = 8;
							continue;
						}
						return;
					}
					case 14:
						num2 = 13;
						continue;
					case 15:
						goto IL_013E;
					case 16:
					{
						bool flag = false;
						num2 = 7;
						continue;
					}
					case 17:
						return;
					}
					break;
					IL_00A2:
					num3++;
					num2 = 10;
					continue;
					IL_013E:
					text = text.Replace(ClipboardData.b("Ṩɪ६\u1b6eᥰ䥲", num), string.Empty);
					A_1.ShapeWidthInPixels = (int)(this.ᜎ(text) * 20f);
					num2 = 11;
					continue;
					IL_0200:
					num2 = 12;
				}
			}
			return;
		}
	}

	// Token: 0x06001EE9 RID: 7913 RVA: 0x001F7678 File Offset: 0x001F6678
	private void ᜀ(XmlReader A_0, TextWatermark A_1, int A_2, int A_3)
	{
		int num = 2;
		switch (0)
		{
		default:
			for (;;)
			{
				string attribute = A_0.GetAttribute(ClipboardData.b("᭧ṩᕫɭᕯ", num));
				int num2 = 4;
				for (;;)
				{
					string text;
					string text3;
					switch (num2)
					{
					case 0:
						num2 = 3;
						continue;
					case 1:
					{
						string[] array;
						text = array[1];
						goto IL_01A0;
					}
					case 2:
						return;
					case 3:
						text = string.Empty;
						goto IL_01A0;
					case 4:
					{
						if (true)
						{
						}
						if (attribute.Length == 0)
						{
							num2 = 11;
							continue;
						}
						string[] array = attribute.Split(new char[] { ';' });
						string text2 = array[0];
						text2 = text2.Replace(ClipboardData.b("䩧", num), string.Empty);
						A_1.FontName = text2.Replace(ClipboardData.b("\u0e67թɫ\u1a6d嵯ᑱᕳ᭵ᅷᙹջ䑽", num), string.Empty);
						num2 = 8;
						continue;
					}
					case 5:
						num2 = 12;
						continue;
					case 6:
						A_1.FontSize = 144f;
						num2 = 10;
						continue;
					case 7:
						goto IL_00E4;
					case 8:
					{
						string[] array;
						if (array.Length != 2)
						{
							num2 = 0;
							continue;
						}
						num2 = 1;
						continue;
					}
					case 9:
						if (text3 != string.Empty)
						{
							num2 = 5;
							continue;
						}
						return;
					case 10:
						goto IL_00E4;
					case 11:
						return;
					case 12:
						if (text3 == ClipboardData.b("\u0e67թɫ\u1a6d嵯űᵳ\u0c75ᵷ䁹乻\u177d\uee7f", num))
						{
							num2 = 6;
							continue;
						}
						text3 = text3.Replace(ClipboardData.b("\u0e67թɫ\u1a6d嵯űᵳ\u0c75ᵷ䁹", num), string.Empty);
						A_1.FontSize = this.ᜎ(text3);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							num2 = 7;
							continue;
						}
						break;
					}
					break;
					IL_00E4:
					A_1.ShapeHeightInPixels = A_2;
					A_1.ShapeWidthInPixels = A_3;
					num2 = 2;
					continue;
					IL_01A0:
					text3 = text;
					num2 = 9;
				}
			}
			return;
		}
	}

	// Token: 0x06001EEA RID: 7914 RVA: 0x001F78A8 File Offset: 0x001F68A8
	private string ᜀ(Stream A_0, string A_1, string A_2, string A_3)
	{
		string attribute;
		for (;;)
		{
			A_0.Position = 0L;
			XmlReader xmlReader = spr\u23D7.ᜀ(A_0);
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0064;
				case 1:
					attribute = xmlReader.GetAttribute(A_2, A_3);
					num = 2;
					continue;
				case 2:
					if (attribute != null)
					{
						num = 0;
						continue;
					}
					goto IL_0089;
				case 3:
					goto IL_00D5;
				case 4:
					goto IL_0089;
				case 5:
					if (xmlReader.LocalName == A_1)
					{
						num = 1;
						continue;
					}
					goto IL_0089;
				case 6:
					if (xmlReader.Read())
					{
						num = 5;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0064;
					default:
						if (false)
						{
						}
						num = 3;
						continue;
					}
					break;
				}
				break;
				IL_0089:
				if (true)
				{
				}
				num = 6;
			}
		}
		IL_0064:
		A_0.Position = 0L;
		return attribute;
		IL_00D5:
		A_0.Position = 0L;
		return null;
	}

	// Token: 0x06001EEB RID: 7915 RVA: 0x001F7998 File Offset: 0x001F6998
	private DocPicture ᜁ(MemoryStream A_0)
	{
		XmlReader xmlReader;
		DocPicture docPicture;
		for (;;)
		{
			xmlReader = spr\u23D7.ᜀ(A_0);
			docPicture = new DocPicture(this.ᜄ);
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_008B;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002F;
					default:
						if (false)
						{
						}
						docPicture.PictureCharacterFormat.ImportContainer(this.\u1716);
						if (true)
						{
						}
						num = 0;
						continue;
					}
					break;
				case 2:
					goto IL_002F;
				}
				break;
				IL_002F:
				if (this.\u1716 == null)
				{
					goto IL_008D;
				}
				num = 1;
			}
		}
		IL_008B:
		IL_008D:
		this.\u1716 = null;
		this.ᜋ(xmlReader, docPicture);
		return docPicture;
	}

	// Token: 0x06001EEC RID: 7916 RVA: 0x001F7A44 File Offset: 0x001F6A44
	private void ᜋ(XmlReader A_0, IDocumentObject A_1)
	{
		int num = 8;
		int num2 = 5;
		for (;;)
		{
			string localName2;
			switch (num2)
			{
			case 0:
				goto IL_012A;
			case 1:
				return;
			case 2:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 9;
					continue;
				}
				goto IL_0066;
			}
			case 3:
				goto IL_012A;
			case 4:
				goto IL_0066;
			case 6:
				if (!(A_0.LocalName != localName2))
				{
					num2 = 1;
					continue;
				}
				num2 = 11;
				continue;
			case 7:
			{
				string localName;
				if (localName == ClipboardData.b("ᵭᡯ፱ѳ፵", num))
				{
					num2 = 8;
					continue;
				}
				goto IL_0066;
			}
			case 8:
			{
				this.ᜉ(A_0, A_1);
				DocPicture docPicture = A_1 as DocPicture;
				docPicture.IsShape = true;
				this.ᜊ(A_0, A_1);
				num2 = 4;
				continue;
			}
			case 9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00CC;
				default:
					if (false)
					{
					}
					num2 = 7;
					continue;
				}
				break;
			case 10:
				return;
			case 11:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 13;
					continue;
				}
				A_0.Read();
				num2 = 0;
				continue;
			case 12:
				goto IL_012A;
			case 13:
				num2 = 2;
				continue;
			}
			if (A_0.IsEmptyElement)
			{
				num2 = 10;
				continue;
			}
			goto IL_00CC;
			IL_0066:
			if (true)
			{
			}
			A_0.Read();
			num2 = 3;
			continue;
			IL_00CC:
			localName2 = A_0.LocalName;
			A_0.Read();
			num2 = 12;
			continue;
			IL_012A:
			num2 = 6;
		}
	}

	// Token: 0x06001EED RID: 7917 RVA: 0x001F7BF8 File Offset: 0x001F6BF8
	private void \u1719(XmlReader A_0)
	{
		int num = 13;
		int num2 = 8;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_005E;
			case 1:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 2;
					continue;
				}
				goto IL_005E;
			}
			case 2:
			{
				string localName;
				localName == ClipboardData.b("\u1a72ᡴᙶṸṺ\u197cṾ\uf580\ue282", num);
				num2 = 0;
				continue;
			}
			case 3:
				goto IL_00D2;
			case 4:
			{
				string localName2;
				if (!(A_0.LocalName != localName2))
				{
					num2 = 7;
					continue;
				}
				num2 = 10;
				continue;
			}
			case 5:
				goto IL_00D2;
			case 6:
				goto IL_015C;
			case 7:
				return;
			case 9:
				goto IL_00D2;
			case 10:
				if (true)
				{
				}
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 6;
					continue;
				}
				A_0.Read();
				num2 = 3;
				continue;
			case 11:
				return;
			}
			if (A_0.IsEmptyElement)
			{
				num2 = 11;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_015C;
			default:
			{
				if (false)
				{
				}
				string localName2 = A_0.LocalName;
				A_0.Read();
				num2 = 5;
				continue;
			}
			}
			IL_005E:
			A_0.Read();
			num2 = 9;
			continue;
			IL_00D2:
			num2 = 4;
			continue;
			IL_015C:
			num2 = 1;
		}
	}

	// Token: 0x06001EEE RID: 7918 RVA: 0x001F7D64 File Offset: 0x001F6D64
	private void ᜊ(XmlReader A_0, IDocumentObject A_1)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2 = 63;
			for (;;)
			{
				string attribute;
				string attribute2;
				DocPicture docPicture;
				string attribute3;
				string attribute4;
				bool flag;
				string localName;
				string attribute5;
				string attribute8;
				string attribute9;
				string attribute10;
				switch (num2)
				{
				case 0:
					return;
				case 1:
					if (attribute.EndsWith(ClipboardData.b("८", num)))
					{
						num2 = 22;
						continue;
					}
					goto IL_02C5;
				case 2:
					num2 = 21;
					continue;
				case 3:
					goto IL_081D;
				case 4:
					goto IL_081D;
				case 5:
					if (attribute2 != null)
					{
						num2 = 6;
						continue;
					}
					goto IL_0790;
				case 6:
					num2 = 26;
					continue;
				case 7:
					if (spr᧓.\u1752 == null)
					{
						num2 = 61;
						continue;
					}
					goto IL_0463;
				case 8:
					docPicture.Chromakey = this.ᜃ(attribute3);
					num2 = 31;
					continue;
				case 9:
					goto IL_0511;
				case 10:
					if (!this.ᜋ.StartsWith(ClipboardData.b("८ṰᱲŴቶ\u0b78", num)))
					{
						num2 = 53;
						continue;
					}
					goto IL_0658;
				case 11:
					docPicture.Title = attribute4;
					num2 = 9;
					continue;
				case 12:
					goto IL_0931;
				case 13:
					if (!docPicture.Borders.NoBorder)
					{
						goto IL_0A0B;
					}
					goto IL_081D;
				case 14:
					flag = true;
					goto IL_05A2;
				case 15:
					num2 = 39;
					continue;
				case 16:
					if (!(A_0.LocalName != localName))
					{
						num2 = 59;
						continue;
					}
					num2 = 60;
					continue;
				case 17:
				{
					int num3;
					switch (num3)
					{
					case 0:
						attribute5 = A_0.GetAttribute(ClipboardData.b("ٮᕰ", num), ClipboardData.b("ݮհݲմ䵶噸呺\u0e7c᱾\ue980\ue682\ue884\ue686愈ꖊ\ue28cﾎ\uf490ﶒ\ued94殺\uf598ﶚ\uf29c\ued9e철슢톤풦螨쒪\udfac좮麰\udcb2펴톶킸\ud8ba\ud8bc\ufbbe껀ꃂ냄\uaac6곈ꗊ만\ue0ce\ue3d0\ue3d2\ue5d4\ue1d6\uf6d8\ua9da룜돞胠韢賤裦蟨飪藬蛮臰胲", num));
						num2 = 40;
						continue;
					case 1:
					{
						string attribute6 = A_0.GetAttribute(ClipboardData.b("\u036eᡰᵲ\u1074Ѷ൸ɺᅼ\u1a7e", num));
						num2 = 13;
						continue;
					}
					case 2:
					{
						string attribute7 = A_0.GetAttribute(ClipboardData.b("\u1b6eࡰͲ\u1074", num));
						num2 = 41;
						continue;
					}
					case 3:
						this.ᜀ(A_0, docPicture.PictureShape.ᜊ().ᜂ());
						num2 = 43;
						continue;
					case 4:
						this.ᜀ(A_0, docPicture.PictureShape.ᜊ().ᜃ());
						num2 = 38;
						continue;
					case 5:
						this.ᜀ(A_0, docPicture.PictureShape.ᜊ().ᜇ());
						num2 = 23;
						continue;
					case 6:
						this.ᜀ(A_0, docPicture.PictureShape.ᜊ().ᜈ());
						num2 = 4;
						continue;
					default:
						num2 = 28;
						continue;
					}
					break;
				}
				case 18:
					if (attribute4 != null)
					{
						num2 = 11;
						continue;
					}
					goto IL_0511;
				case 19:
					goto IL_03EC;
				case 20:
					if (attribute8.EndsWith(ClipboardData.b("८", num)))
					{
						num2 = 58;
						continue;
					}
					goto IL_0931;
				case 21:
					if (attribute9.EndsWith(ClipboardData.b("८", num)))
					{
						num2 = 34;
						continue;
					}
					goto IL_06EA;
				case 22:
					docPicture.CropFromRight = float.Parse(attribute.Replace(ClipboardData.b("८", num), ""), NumberStyles.Float, CultureInfo.InvariantCulture) / 65536f;
					num2 = 42;
					continue;
				case 23:
					goto IL_081D;
				case 24:
					num2 = 17;
					continue;
				case 25:
					goto IL_06A2;
				case 26:
					if (attribute2.EndsWith(ClipboardData.b("८", num)))
					{
						num2 = 29;
						continue;
					}
					goto IL_0790;
				case 27:
					num2 = 7;
					continue;
				case 28:
					num2 = 33;
					continue;
				case 29:
					docPicture.CropFromTop = float.Parse(attribute2.Replace(ClipboardData.b("८", num), ""), NumberStyles.Float, CultureInfo.InvariantCulture) / 65536f;
					num2 = 55;
					continue;
				case 30:
					num2 = 50;
					continue;
				case 31:
					goto IL_081D;
				case 32:
					num2 = 10;
					continue;
				case 33:
					goto IL_081D;
				case 34:
					docPicture.CropFromBottom = float.Parse(attribute9.Replace(ClipboardData.b("८", num), ""), NumberStyles.Float, CultureInfo.InvariantCulture) / 65536f;
					num2 = 64;
					continue;
				case 35:
				{
					string attribute6;
					docPicture.Borders.BorderType = this.ᜊ(attribute6);
					num2 = 49;
					continue;
				}
				case 36:
					if (attribute8 != null)
					{
						num2 = 65;
						continue;
					}
					goto IL_0931;
				case 37:
					docPicture.TextWrappingType = this.ᜣ(attribute10);
					num2 = 3;
					continue;
				case 38:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0A0B;
					default:
						if (false)
						{
						}
						goto IL_081D;
					}
					break;
				case 39:
					if (!this.ᜋ.StartsWith(ClipboardData.b("ݮᑰቲᅴቶ\u0b78", num)))
					{
						num2 = 32;
						continue;
					}
					goto IL_0658;
				case 40:
					if (!string.IsNullOrEmpty(attribute5))
					{
						num2 = 15;
						continue;
					}
					goto IL_06A2;
				case 41:
				{
					string attribute7;
					if (attribute7 != null)
					{
						num2 = 66;
						continue;
					}
					goto IL_061E;
				}
				case 42:
					goto IL_02C5;
				case 43:
					goto IL_081D;
				case 44:
					if (true)
					{
					}
					flag = false;
					goto IL_05A2;
				case 45:
					if (attribute != null)
					{
						num2 = 57;
						continue;
					}
					goto IL_02C5;
				case 46:
					if (attribute10 != null)
					{
						num2 = 37;
						continue;
					}
					goto IL_081D;
				case 47:
					if (attribute9 != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_06EA;
				case 48:
					goto IL_03EC;
				case 49:
					goto IL_081D;
				case 50:
				{
					string localName2;
					if ((localName2 = A_0.LocalName) != null)
					{
						num2 = 27;
						continue;
					}
					goto IL_081D;
				}
				case 51:
				{
					int num3;
					string localName2;
					if (spr᧓.\u1752.TryGetValue(localName2, out num3))
					{
						num2 = 24;
						continue;
					}
					goto IL_081D;
				}
				case 52:
					goto IL_03EC;
				case 53:
					num2 = 44;
					continue;
				case 54:
					if (attribute3 != null)
					{
						num2 = 8;
						continue;
					}
					goto IL_081D;
				case 55:
					goto IL_0790;
				case 56:
					goto IL_061E;
				case 57:
					num2 = 1;
					continue;
				case 58:
					docPicture.CropFromLeft = float.Parse(attribute8.Replace(ClipboardData.b("८", num), ""), NumberStyles.Float, CultureInfo.InvariantCulture) / 65536f;
					num2 = 12;
					continue;
				case 59:
					return;
				case 60:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 30;
						continue;
					}
					A_0.Read();
					num2 = 52;
					continue;
				case 61:
					spr᧓.\u1752 = new Dictionary<string, int>(7)
					{
						{
							ClipboardData.b("ٮᱰቲቴቶᵸ\u1a7aॼṾ", num),
							0
						},
						{
							ClipboardData.b("ᱮհŲ\u1a74ᱶᱸ", num),
							1
						},
						{
							ClipboardData.b("ᡮͰቲմ", num),
							2
						},
						{
							ClipboardData.b("൮ṰŲᅴቶ\u0b78\u0f7aቼ\u0f7e", num),
							3
						},
						{
							ClipboardData.b("൮ṰŲᅴቶ\u0b78\u177a\u187c\u197e\uf580", num),
							4
						},
						{
							ClipboardData.b("൮ṰŲᅴቶ\u0b78\u197aቼ\u0b7e\uf580\uec82\ue884", num),
							5
						},
						{
							ClipboardData.b("൮ṰŲᅴቶ\u0b78ॺᑼ\u187e\ue980\uf782", num),
							6
						}
					};
					num2 = 62;
					continue;
				case 62:
					goto IL_0463;
				case 64:
					goto IL_06EA;
				case 65:
					num2 = 20;
					continue;
				case 66:
				{
					string attribute7;
					docPicture.TextWrappingStyle = this.ᜤ(attribute7);
					num2 = 56;
					continue;
				}
				}
				if (A_0.IsEmptyElement)
				{
					num2 = 0;
					continue;
				}
				localName = A_0.LocalName;
				A_0.Read();
				docPicture = A_1 as DocPicture;
				num2 = 48;
				continue;
				IL_02C5:
				attribute3 = A_0.GetAttribute(ClipboardData.b("౮ᥰŲ\u1a74\u1a76ᡸၺ\u187cپ", num));
				num2 = 54;
				continue;
				IL_03EC:
				num2 = 16;
				continue;
				IL_0463:
				num2 = 51;
				continue;
				IL_0511:
				attribute2 = A_0.GetAttribute(ClipboardData.b("౮ͰᱲմͶᙸ\u0b7a", num));
				num2 = 5;
				continue;
				IL_05A2:
				bool flag2 = flag;
				float width = docPicture.Width;
				float height = docPicture.Height;
				this.ᜀ(docPicture, attribute5, flag2, false);
				docPicture.Width = width;
				docPicture.Height = height;
				num2 = 25;
				continue;
				IL_061E:
				attribute10 = A_0.GetAttribute(ClipboardData.b("ᱮᡰ\u1772\u1074", num));
				num2 = 46;
				continue;
				IL_0658:
				num2 = 14;
				continue;
				IL_06A2:
				attribute4 = A_0.GetAttribute(ClipboardData.b("\u1b6eᡰݲᥴቶ", num), ClipboardData.b("\u1a6eͰᵲ佴Ѷ\u1a78፺\u187cቾ\ue080\uf082ꢄ\uea86\ue088\ue88aﾌ\ue08e\ue290ﲒ\uf394\ue396뒘\uf89a\uf29c\uf29e鮠첢쎤솦삨좪좬閮\udeb0햲펴\udeb6\udab8\udeba", num));
				num2 = 18;
				continue;
				IL_06EA:
				attribute8 = A_0.GetAttribute(ClipboardData.b("౮Ͱᱲմ᭶ᱸᵺॼ", num));
				num2 = 36;
				continue;
				IL_0790:
				attribute9 = A_0.GetAttribute(ClipboardData.b("౮Ͱᱲմᕶᙸ\u0f7aॼၾ\uec80", num));
				num2 = 47;
				continue;
				IL_081D:
				A_0.Read();
				num2 = 19;
				continue;
				IL_0931:
				attribute = A_0.GetAttribute(ClipboardData.b("౮Ͱᱲմնၸᱺᕼ\u0b7e", num));
				num2 = 45;
				continue;
				IL_0A0B:
				num2 = 35;
			}
			return;
		}
		}
	}

	// Token: 0x06001EEF RID: 7919 RVA: 0x001F8790 File Offset: 0x001F7790
	private void ᜀ(XmlReader A_0, spr\u224E A_1)
	{
		int num = 15;
		if (true)
		{
		}
		for (;;)
		{
			string text = A_0.GetAttribute(ClipboardData.b("Ŵ\u0e76ॸṺ", num));
			int num2 = 11;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_01A5;
				case 1:
					goto IL_0121;
				case 2:
					if (text == ClipboardData.b("Ŵն౸Ṻ", num))
					{
						num2 = 1;
						continue;
					}
					return;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DE;
					default:
					{
						if (false)
						{
						}
						BorderStyle borderStyle = this.ᜦ(text);
						A_1.ᜃ((byte)borderStyle);
						num2 = 12;
						continue;
					}
					}
					break;
				case 4:
				{
					int num3 = int.Parse(text, NumberStyles.Number, CultureInfo.InvariantCulture) / 8;
					A_1.ᜀ((byte)num3);
					num2 = 0;
					continue;
				}
				case 5:
					return;
				case 6:
					if (!(text == ClipboardData.b("䑴", num)))
					{
						num2 = 13;
						continue;
					}
					goto IL_0121;
				case 7:
					if (text != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_01A5;
				case 8:
					num2 = 10;
					continue;
				case 9:
					num2 = 6;
					continue;
				case 10:
					if (!(text == ClipboardData.b("\u1a74\u1976", num)))
					{
						goto IL_00DE;
					}
					goto IL_0121;
				case 11:
					if (text != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_00EB;
				case 12:
					goto IL_00EB;
				case 13:
					num2 = 2;
					continue;
				case 14:
					if (text != null)
					{
						num2 = 8;
						continue;
					}
					return;
				}
				break;
				IL_00DE:
				num2 = 9;
				continue;
				IL_00EB:
				text = A_0.GetAttribute(ClipboardData.b("ɴṶᵸ\u0f7aᕼ", num));
				num2 = 7;
				continue;
				IL_0121:
				A_1.ᜀ(true);
				num2 = 5;
				continue;
				IL_01A5:
				text = A_0.GetAttribute(ClipboardData.b("ٴὶᡸὺቼࡾ", num));
				num2 = 14;
			}
		}
	}

	// Token: 0x06001EF0 RID: 7920 RVA: 0x001F899C File Offset: 0x001F799C
	private BorderStyle ᜦ(string A_0)
	{
		int num = 19;
		BorderStyle borderStyle;
		for (;;)
		{
			borderStyle = BorderStyle.None;
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					int num3;
					if (spr᧓.\u1753.TryGetValue(A_0, out num3))
					{
						num2 = 31;
						continue;
					}
					return borderStyle;
				}
				case 1:
					goto IL_0209;
				case 2:
					return borderStyle;
				case 3:
					goto IL_01BE;
				case 4:
					return borderStyle;
				case 5:
					num2 = 30;
					continue;
				case 6:
					return borderStyle;
				case 7:
					if (A_0 != null)
					{
						num2 = 5;
						continue;
					}
					return borderStyle;
				case 8:
					return borderStyle;
				case 9:
					return borderStyle;
				case 10:
					goto IL_00EA;
				case 11:
					return borderStyle;
				case 12:
					return borderStyle;
				case 13:
					goto IL_00D7;
				case 14:
				{
					int num3;
					switch (num3)
					{
					case 0:
						borderStyle = BorderStyle.Single;
						num2 = 34;
						continue;
					case 1:
						borderStyle = BorderStyle.Thick;
						num2 = 24;
						continue;
					case 2:
						borderStyle = BorderStyle.Double;
						num2 = 20;
						continue;
					case 3:
						borderStyle = BorderStyle.Hairline;
						num2 = 25;
						continue;
					case 4:
						borderStyle = BorderStyle.Dot;
						num2 = 21;
						continue;
					case 5:
						borderStyle = BorderStyle.DashLargeGap;
						goto IL_0300;
					case 6:
						borderStyle = BorderStyle.DotDash;
						num2 = 12;
						continue;
					case 7:
						borderStyle = BorderStyle.DotDotDash;
						num2 = 26;
						continue;
					case 8:
						borderStyle = BorderStyle.Triple;
						num2 = 19;
						continue;
					case 9:
						borderStyle = BorderStyle.ThinThickSmallGap;
						num2 = 33;
						continue;
					case 10:
						borderStyle = BorderStyle.ThinThinSmallGap;
						num2 = 28;
						continue;
					case 11:
						borderStyle = BorderStyle.ThinThickThinSmallGap;
						num2 = 32;
						continue;
					case 12:
						borderStyle = BorderStyle.ThinThickMediumGap;
						num2 = 10;
						continue;
					case 13:
						borderStyle = BorderStyle.ThickThinMediumGap;
						num2 = 8;
						continue;
					case 14:
						if (true)
						{
						}
						borderStyle = BorderStyle.ThickThickThinMediumGap;
						num2 = 2;
						continue;
					case 15:
						borderStyle = BorderStyle.ThinThickLargeGap;
						num2 = 29;
						continue;
					case 16:
						borderStyle = BorderStyle.ThickThinLargeGap;
						num2 = 13;
						continue;
					case 17:
						borderStyle = BorderStyle.ThinThickThinLargeGap;
						num2 = 9;
						continue;
					case 18:
						borderStyle = BorderStyle.Wave;
						num2 = 22;
						continue;
					case 19:
						borderStyle = BorderStyle.DoubleWave;
						num2 = 6;
						continue;
					case 20:
						borderStyle = BorderStyle.DashSmallGap;
						num2 = 16;
						continue;
					case 21:
						borderStyle = BorderStyle.DashDotStroker;
						num2 = 4;
						continue;
					case 22:
						borderStyle = BorderStyle.Emboss3D;
						num2 = 23;
						continue;
					case 23:
						borderStyle = BorderStyle.Engrave3D;
						num2 = 3;
						continue;
					case 24:
						borderStyle = BorderStyle.Outset;
						num2 = 15;
						continue;
					case 25:
						borderStyle = BorderStyle.Inset;
						num2 = 1;
						continue;
					default:
						num2 = 18;
						continue;
					}
					break;
				}
				case 15:
					return borderStyle;
				case 16:
					goto IL_010F;
				case 17:
					return borderStyle;
				case 18:
					num2 = 11;
					continue;
				case 19:
					return borderStyle;
				case 20:
					goto IL_01E3;
				case 21:
					return borderStyle;
				case 22:
					return borderStyle;
				case 23:
					goto IL_01F6;
				case 24:
					goto IL_00FC;
				case 25:
					return borderStyle;
				case 26:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0300;
					default:
						goto IL_0232;
					}
					break;
				case 27:
					spr᧓.\u1753 = new Dictionary<string, int>(26)
					{
						{
							ClipboardData.b("\u0a78ቺ፼\u187e\ued80\ue682", num),
							0
						},
						{
							ClipboardData.b("൸፺ᑼ᱾\uea80", num),
							1
						},
						{
							ClipboardData.b("ᵸᑺࡼᵾ\ued80\ue682", num),
							2
						},
						{
							ClipboardData.b("ᅸ\u1a7aᑼൾ\ued80\uea82\ueb84\ue286", num),
							3
						},
						{
							ClipboardData.b("ᵸᑺॼ", num),
							4
						},
						{
							ClipboardData.b("ᵸ\u1a7a\u0e7c\u177e", num),
							5
						},
						{
							ClipboardData.b("ᵸᑺॼ㭾\ue080\uf082\ued84", num),
							6
						},
						{
							ClipboardData.b("ᵸ\u1a7a\u0e7c\u177e얀\uec82\uf184쎆\ue688ﾊ", num),
							7
						},
						{
							ClipboardData.b("൸ॺᑼ\u0f7e\ued80\ue682", num),
							8
						},
						{
							ClipboardData.b("൸፺ᑼᅾ햀\ueb82\uec84\ue486\ue288\ud88a\ue08c\uee8e\ufd90ﾒ", num),
							9
						},
						{
							ClipboardData.b("൸፺ᑼ᱾\uea80힂\ued84\uee86\ue788\ud88a\ue08c\uee8e\ufd90ﾒ", num),
							10
						},
						{
							ClipboardData.b("൸፺ᑼ᱾\uea80솂\ue084\uf386ﺈ\uee8a\ue88c\ue18e얐ﮒﲔ練쪘\uf69aﲜ\uf39e춠", num),
							11
						},
						{
							ClipboardData.b("൸፺ᑼᅾ햀\ueb82\uec84\ue486\ue288", num),
							12
						},
						{
							ClipboardData.b("൸፺ᑼ᱾\uea80힂\ued84\uee86\ue788", num),
							13
						},
						{
							ClipboardData.b("൸፺ᑼ᱾\uea80솂\ue084\uf386ﺈ\uee8a\ue88c\ue18e얐ﮒﲔ練", num),
							14
						},
						{
							ClipboardData.b("൸፺ᑼᅾ햀\ueb82\uec84\ue486\ue288잊\uec8cﶎ\uf690\uf692", num),
							15
						},
						{
							ClipboardData.b("൸፺ᑼ᱾\uea80힂\ued84\uee86\ue788잊\uec8cﶎ\uf690\uf692", num),
							16
						},
						{
							ClipboardData.b("൸፺ᑼ᱾\uea80솂\ue084\uf386ﺈ\uee8a\ue88c\ue18e얐ﮒﲔ練햘漢\uef9c\uf89e쒠", num),
							17
						},
						{
							ClipboardData.b("\u0e78\u1a7a\u0b7c\u1a7e", num),
							18
						},
						{
							ClipboardData.b("ᵸᑺࡼᵾ\ued80\ue682튄\ue686ﾈ\uee8a", num),
							19
						},
						{
							ClipboardData.b("ᵸ\u1a7a\u0e7c\u177e\ue480\ue782횄\uea86\ue888\ue78a\ue18c", num),
							20
						},
						{
							ClipboardData.b("ᵸ\u1a7a\u0e7c\u177e얀\uec82\uf184풆ﶈ力\ue28c\ue48e\uf490\uf792", num),
							21
						},
						{
							ClipboardData.b("൸፺\u0f7c\u1a7e\ue480잂삄\uea86\ueb88\ue48aﺌﲎ", num),
							22
						},
						{
							ClipboardData.b("൸፺\u0f7c\u1a7e\ue480잂삄\ue986\uee88力\uec8c年\uf490", num),
							23
						},
						{
							ClipboardData.b("ㅸ⽺ぼ㍾캀\uf682\uf184\uf486\uec88ﾊ", num),
							24
						},
						{
							ClipboardData.b("ㅸ⽺ぼ㍾좀\ued82\uf684\ue286ﶈ", num),
							25
						}
					};
					num2 = 35;
					continue;
				case 28:
					return borderStyle;
				case 29:
					goto IL_01AB;
				case 30:
					if (spr᧓.\u1753 == null)
					{
						num2 = 27;
						continue;
					}
					goto IL_0310;
				case 31:
					num2 = 14;
					continue;
				case 32:
					goto IL_01D1;
				case 33:
					return borderStyle;
				case 34:
					return borderStyle;
				case 35:
					goto IL_0310;
				}
				break;
				IL_0300:
				num2 = 17;
				continue;
				IL_0310:
				num2 = 0;
			}
		}
		IL_00D7:
		IL_00EA:
		IL_00FC:
		IL_010F:
		IL_01AB:
		IL_01BE:
		IL_01D1:
		IL_01E3:
		IL_01F6:
		IL_0209:
		return borderStyle;
		IL_0232:
		if (false)
		{
		}
		return borderStyle;
	}

	// Token: 0x06001EF1 RID: 7921 RVA: 0x001F8FC4 File Offset: 0x001F7FC4
	private void ᜉ(XmlReader A_0, IDocumentObject A_1)
	{
		int num = 4;
		switch (0)
		{
		default:
			for (;;)
			{
				DocPicture docPicture = A_1 as DocPicture;
				string text = A_0.GetAttribute(ClipboardData.b("ᥩᡫ\u176dᱯ\u1771", num));
				int num2 = 9;
				for (;;)
				{
					string attribute;
					string attribute2;
					int num3;
					switch (num2)
					{
					case 0:
						goto IL_0145;
					case 1:
						if (attribute == ClipboardData.b("ṩ", num))
						{
							num2 = 19;
							continue;
						}
						return;
					case 2:
						return;
					case 3:
						num2 = 1;
						continue;
					case 4:
						goto IL_0167;
					case 5:
					{
						string[] array;
						if (array != null)
						{
							num2 = 15;
							continue;
						}
						goto IL_0341;
					}
					case 6:
						goto IL_025D;
					case 7:
						if (attribute != null)
						{
							num2 = 3;
							continue;
						}
						return;
					case 8:
					{
						string[] array2;
						docPicture.Borders.Color = ColorTranslator.FromHtml(array2[0]);
						num2 = 0;
						continue;
					}
					case 9:
						if (text != null)
						{
							num2 = 16;
							continue;
						}
						goto IL_02E3;
					case 10:
						goto IL_0341;
					case 11:
					{
						string[] array2;
						if (array2.Length > 0)
						{
							num2 = 8;
							continue;
						}
						goto IL_0145;
					}
					case 12:
						goto IL_02E3;
					case 13:
						docPicture.Borders.LineWidth = this.ᜟ(attribute2);
						num2 = 2;
						continue;
					case 14:
					{
						int num4;
						if (num3 >= num4)
						{
							num2 = 12;
							continue;
						}
						string[] array3;
						string[] array = this.\u171D(array3[num3]);
						num2 = 5;
						continue;
					}
					case 15:
					{
						string[] array;
						this.ᜀ(docPicture, array[0], array[1]);
						num2 = 10;
						continue;
					}
					case 16:
					{
						text = text.Trim();
						char[] array4 = new char[] { ';' };
						string[] array3 = text.Split(array4);
						string[] array = new string[2];
						num3 = 0;
						int num4 = array3.Length;
						num2 = 20;
						continue;
					}
					case 17:
					{
						if (true)
						{
						}
						string attribute3;
						string[] array2 = attribute3.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
						num2 = 11;
						continue;
					}
					case 18:
					{
						string attribute3;
						if (attribute3 == null)
						{
							goto IL_0145;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0167;
						default:
							if (false)
							{
							}
							num2 = 17;
							continue;
						}
						break;
					}
					case 19:
					{
						docPicture.Borders.BorderType = BorderStyle.Single;
						docPicture.Borders.LineWidth = 0.5f;
						docPicture.Borders.Color = Color.Black;
						string attribute3 = A_0.GetAttribute(ClipboardData.b("ᥩᡫᱭὯᥱᅳᕵ\u1777ᙹ፻౽", num));
						num2 = 18;
						continue;
					}
					case 20:
						goto IL_025D;
					}
					break;
					IL_0145:
					attribute2 = A_0.GetAttribute(ClipboardData.b("ᥩᡫᱭὯᥱᅳŵᵷ፹᭻ᙽ\uf47f", num));
					num2 = 4;
					continue;
					IL_0167:
					if (attribute2 != null)
					{
						num2 = 13;
						continue;
					}
					return;
					IL_025D:
					num2 = 14;
					continue;
					IL_02E3:
					docPicture.AlternativeText = A_0.GetAttribute(ClipboardData.b("୩k\u1a6d", num));
					attribute = A_0.GetAttribute(ClipboardData.b("ᥩᡫᱭὯᥱᅳት", num));
					num2 = 7;
					continue;
					IL_0341:
					num3++;
					num2 = 6;
				}
			}
			return;
		}
	}

	// Token: 0x06001EF2 RID: 7922 RVA: 0x001F932C File Offset: 0x001F832C
	private void ᜀ(DocPicture A_0, string A_1, string A_2)
	{
		int num = 5;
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
					goto IL_0142;
				default:
					if (false)
					{
					}
					num2 = 4;
					continue;
				}
				break;
			case 2:
				spr᧓.\u1754 = new Dictionary<string, int>(14)
				{
					{
						ClipboardData.b("٪౬ᵮᙰ\u1a72᭴婶ᕸṺ᭼\u0b7e", num),
						0
					},
					{
						ClipboardData.b("٪౬ᵮᙰ\u1a72᭴婶൸ᑺർ", num),
						1
					},
					{
						ClipboardData.b("ᱪѬ୮հ\u1b72", num),
						2
					},
					{
						ClipboardData.b("\u036a\u086cٮᙰ\u1b72Ŵ", num),
						3
					},
					{
						ClipboardData.b("ᅪ䁬ٮὰ\u1772\u1074\u0f76", num),
						4
					},
					{
						ClipboardData.b("٪Ṭn屰Ͳ\u1a74Ѷၸ\u0f7aᑼၾ\uef80꺂\ued84\ue886ﮈ\ue28a\uf78c\ue08eﾐ\ue792\uf494ﮖ", num),
						5
					},
					{
						ClipboardData.b("٪Ṭn屰Ͳ\u1a74Ѷၸ\u0f7aᑼၾ\uef80꺂\uf384\ue286ﮈﾊ\ue48c\uec8e\uf090ﾒ", num),
						6
					},
					{
						ClipboardData.b("٪Ṭn屰Ͳ\u1a74Ѷၸ\u0f7aᑼၾ\uef80꺂\uf384\ue286ﮈﾊ\ue48c\uec8e\uf090ﾒ뢔\ue596ﲘ\uf79aﲜ\ueb9e좠햢삤", num),
						7
					},
					{
						ClipboardData.b("٪Ṭn屰Ͳ\u1a74Ѷၸ\u0f7aᑼၾ\uef80꺂\ued84\ue886ﮈ\ue28a\uf78c\ue08eﾐ\ue792\uf494ﮖ뒘\ue99a\uf89c\uf39e삠힢첤톦첨", num),
						8
					},
					{
						ClipboardData.b("٪Ṭn屰Ѳݴᙶॸ噺\u197cᙾ\uf280\uf782\ue484\ue986\uea88\uee8aꂌ\ue38e\uf490\uf592\ue194", num),
						9
					},
					{
						ClipboardData.b("٪Ṭn屰Ѳݴᙶॸ噺\u197cᙾ\uf280\uf782\ue484\ue986\uea88\uee8aꂌﶎ\uf890\uf492ﶔ\ue396", num),
						10
					},
					{
						ClipboardData.b("٪Ṭn屰Ѳݴᙶॸ噺\u197cᙾ\uf280\uf782\ue484\ue986\uea88\uee8aꂌﮎﺐ\ue392", num),
						11
					},
					{
						ClipboardData.b("٪Ṭn屰Ѳݴᙶॸ噺\u197cᙾ\uf280\uf782\ue484\ue986\uea88\uee8aꂌ\ued8eﺐ\ue792\ue194\uf896\uf498", num),
						12
					},
					{
						ClipboardData.b("᭪ɬᱮᡰݲᱴᡶ\u1778", num),
						13
					}
				};
				num2 = 9;
				continue;
			case 3:
				goto IL_041F;
			case 4:
			{
				int num3;
				switch (num3)
				{
				case 0:
					goto IL_0094;
				case 1:
					goto IL_0126;
				case 2:
					goto IL_0275;
				case 3:
					goto IL_0226;
				case 4:
				{
					int num4 = int.Parse(A_2, NumberStyles.Integer, CultureInfo.InvariantCulture);
					A_0.OrderIndex = num4;
					num2 = 15;
					continue;
				}
				case 5:
					goto IL_0267;
				case 6:
					goto IL_0424;
				case 7:
					goto IL_00DF;
				case 8:
					goto IL_0076;
				case 9:
					A_0.WrapDistanceLeft = this.ᜄ(A_2);
					num2 = 8;
					continue;
				case 10:
					goto IL_0234;
				case 11:
					goto IL_00A2;
				case 12:
					goto IL_0134;
				case 13:
					num2 = 7;
					continue;
				default:
					num2 = 13;
					continue;
				}
				break;
			}
			case 5:
				num2 = 10;
				continue;
			case 6:
			{
				int num3;
				if (spr᧓.\u1754.TryGetValue(A_1, out num3))
				{
					num2 = 1;
					continue;
				}
				return;
			}
			case 7:
				if (!string.IsNullOrEmpty(A_2))
				{
					num2 = 17;
					continue;
				}
				return;
			case 8:
				return;
			case 9:
				goto IL_00B0;
			case 10:
				if (spr᧓.\u1754 == null)
				{
					num2 = 2;
					continue;
				}
				goto IL_00B0;
			case 11:
				goto IL_0142;
			case 12:
				if (A_2 == ClipboardData.b("੪ཬᱮṰὲtͶᱸ", num))
				{
					num2 = 11;
					continue;
				}
				return;
			case 13:
				return;
			case 14:
				if (A_0.IsUnderText)
				{
					num2 = 3;
					continue;
				}
				goto IL_008C;
			case 15:
			{
				int num4;
				A_0.IsUnderText = num4 <= 0;
				num2 = 14;
				continue;
			}
			case 16:
				goto IL_015B;
			case 17:
				num2 = 12;
				continue;
			}
			if (A_1 != null)
			{
				num2 = 5;
				continue;
			}
			return;
			IL_00B0:
			num2 = 6;
			continue;
			IL_0142:
			A_0.HorizontalOrigin = HorizontalOrigin.Column;
			A_0.VerticalOrigin = VerticalOrigin.Paragraph;
			num2 = 16;
		}
		IL_0076:
		if (true)
		{
		}
		A_0.HorizontalOrigin = this.\u171A(A_2);
		return;
		IL_008C:
		A_0.TextWrappingStyle = TextWrappingStyle.InFrontOfText;
		return;
		IL_0094:
		A_0.HorizontalPosition = this.ᜄ(A_2);
		return;
		IL_00A2:
		A_0.WrapDistanceTop = this.ᜄ(A_2);
		return;
		IL_00DF:
		A_0.VerticalOrigin = this.\u1718(A_2);
		return;
		IL_0126:
		A_0.VerticalPosition = this.ᜄ(A_2);
		return;
		IL_0134:
		A_0.WrapDistanceBottom = this.ᜄ(A_2);
		return;
		IL_015B:
		return;
		IL_0226:
		A_0.Height = this.ᜄ(A_2);
		return;
		IL_0234:
		A_0.WrapDistanceRight = this.ᜄ(A_2);
		return;
		IL_0267:
		A_0.HorizontalAlignment = this.\u171B(A_2);
		return;
		IL_0275:
		A_0.Width = this.ᜄ(A_2);
		return;
		IL_041F:
		A_0.TextWrappingStyle = TextWrappingStyle.Behind;
		return;
		IL_0424:
		A_0.VerticalAlignment = this.\u1719(A_2);
	}

	// Token: 0x06001EF3 RID: 7923 RVA: 0x001F976C File Offset: 0x001F876C
	private void ᜈ(XmlReader A_0, IDocumentObject A_1)
	{
		int num = 17;
		switch (0)
		{
		default:
			for (;;)
			{
				GroupedShapeObject groupedShapeObject = A_1 as GroupedShapeObject;
				string text = A_0.GetAttribute(ClipboardData.b("Ѷ൸ɺᅼ\u1a7e", num));
				int num2 = 29;
				for (;;)
				{
					string attribute;
					Borders borders;
					int num3;
					string attribute3;
					string attribute4;
					string attribute5;
					switch (num2)
					{
					case 0:
						if (attribute != null)
						{
							num2 = 13;
							continue;
						}
						goto IL_045E;
					case 1:
					{
						string[] array;
						groupedShapeObject.CoordOrigin = new Point(int.Parse(array[0], NumberStyles.Integer), int.Parse(array[1], NumberStyles.Integer));
						num2 = 8;
						continue;
					}
					case 2:
					{
						borders = new Borders();
						borders.BorderType = BorderStyle.Single;
						borders.LineWidth = 0.5f;
						borders.Color = Color.Black;
						string attribute2 = A_0.GetAttribute(ClipboardData.b("Ѷ൸ॺቼᑾ\ue480\ue082\uea84\ueb86\ue688力", num));
						num2 = 23;
						continue;
					}
					case 3:
						goto IL_045E;
					case 4:
						goto IL_0286;
					case 5:
					{
						string[] array2;
						borders.Color = ColorTranslator.FromHtml(array2[0]);
						num2 = 4;
						continue;
					}
					case 6:
						goto IL_0260;
					case 7:
					{
						string[] array3;
						groupedShapeObject.CoordSize = new Size(int.Parse(array3[0], NumberStyles.Integer), int.Parse(array3[1], NumberStyles.Integer));
						num2 = 3;
						continue;
					}
					case 8:
						goto IL_0498;
					case 9:
					{
						string attribute2;
						string[] array2 = attribute2.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
						num2 = 19;
						continue;
					}
					case 10:
						goto IL_0260;
					case 11:
					{
						string[] array4;
						if (array4 != null)
						{
							num2 = 22;
							continue;
						}
						goto IL_0173;
					}
					case 12:
					{
						text = text.Trim();
						char[] array5 = new char[] { ';' };
						string[] array6 = text.Split(array5);
						string[] array4 = new string[2];
						num3 = 0;
						int num4 = array6.Length;
						num2 = 10;
						continue;
					}
					case 13:
					{
						string[] array3 = attribute.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
						num2 = 24;
						continue;
					}
					case 14:
					{
						int num4;
						if (num3 >= num4)
						{
							num2 = 26;
							continue;
						}
						string[] array6;
						string[] array4 = this.\u171D(array6[num3]);
						num2 = 11;
						continue;
					}
					case 15:
						borders.LineWidth = this.ᜟ(attribute3);
						num2 = 30;
						continue;
					case 16:
					{
						string[] array = attribute4.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
						num2 = 25;
						continue;
					}
					case 17:
						return;
					case 18:
						goto IL_0173;
					case 19:
					{
						string[] array2;
						if (array2.Length > 0)
						{
							num2 = 5;
							continue;
						}
						goto IL_0286;
					}
					case 20:
						if (attribute5 == ClipboardData.b("Ͷ", num))
						{
							num2 = 2;
							continue;
						}
						return;
					case 21:
						if (attribute3 != null)
						{
							num2 = 15;
							continue;
						}
						goto IL_02BD;
					case 22:
					{
						string[] array4;
						this.ᜀ(groupedShapeObject, array4[0], array4[1]);
						num2 = 18;
						continue;
					}
					case 23:
					{
						string attribute2;
						if (attribute2 != null)
						{
							num2 = 9;
							continue;
						}
						goto IL_0286;
					}
					case 24:
					{
						string[] array3;
						if (array3.Length == 2)
						{
							num2 = 7;
							continue;
						}
						goto IL_045E;
					}
					case 25:
					{
						if (true)
						{
						}
						string[] array;
						if (array.Length != 2)
						{
							goto IL_0498;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					}
					case 26:
						goto IL_0386;
					case 27:
						if (attribute5 != null)
						{
							num2 = 31;
							continue;
						}
						return;
					case 28:
						if (attribute4 != null)
						{
							num2 = 16;
							continue;
						}
						goto IL_0498;
					case 29:
						if (text != null)
						{
							num2 = 12;
							continue;
						}
						goto IL_0386;
					case 30:
						goto IL_02BD;
					case 31:
						num2 = 20;
						continue;
					}
					break;
					IL_0173:
					num3++;
					num2 = 6;
					continue;
					IL_0260:
					num2 = 14;
					continue;
					IL_0286:
					attribute3 = A_0.GetAttribute(ClipboardData.b("Ѷ൸ॺቼᑾ\ue480\uf482\ue084\uee86\uee88\ue38a歷", num));
					num2 = 21;
					continue;
					IL_02BD:
					groupedShapeObject.Borders = borders;
					num2 = 17;
					continue;
					IL_0386:
					attribute4 = A_0.GetAttribute(ClipboardData.b("ᑶᙸᑺ\u0f7c᭾\uee80\uf182\uec84\ue086\ue088\ue58a", num));
					num2 = 28;
					continue;
					IL_045E:
					attribute5 = A_0.GetAttribute(ClipboardData.b("Ѷ൸ॺቼᑾ\ue480\ue782", num));
					num2 = 27;
					continue;
					IL_0498:
					attribute = A_0.GetAttribute(ClipboardData.b("ᑶᙸᑺ\u0f7c᭾\uf280\uea82ﾄ\ue286", num));
					num2 = 0;
				}
			}
			return;
		}
	}

	// Token: 0x06001EF4 RID: 7924 RVA: 0x001F9C48 File Offset: 0x001F8C48
	private void ᜀ(GroupedShapeObject A_0, string A_1, string A_2)
	{
		int num = 15;
		int num2 = 13;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!string.IsNullOrEmpty(A_2))
				{
					num2 = 9;
					continue;
				}
				return;
			case 1:
			{
				int num3;
				switch (num3)
				{
				case 0:
				case 1:
					goto IL_0096;
				case 2:
				case 3:
					goto IL_0128;
				case 4:
					goto IL_026B;
				case 5:
					goto IL_0214;
				case 6:
				{
					int num4 = int.Parse(A_2, NumberStyles.Integer, CultureInfo.InvariantCulture);
					A_0.OrderIndex = num4;
					num2 = 16;
					continue;
				}
				case 7:
					goto IL_0255;
				case 8:
					goto IL_0458;
				case 9:
					goto IL_00E1;
				case 10:
					goto IL_0080;
				case 11:
					A_0.WrapDistanceLeft = this.ᜄ(A_2);
					num2 = 2;
					continue;
				case 12:
					goto IL_0222;
				case 13:
					goto IL_00A4;
				case 14:
					goto IL_0136;
				case 15:
					num2 = 0;
					continue;
				default:
					num2 = 12;
					continue;
				}
				break;
			}
			case 2:
				return;
			case 3:
			{
				int num3;
				if (spr᧓.\u1755.TryGetValue(A_1, out num3))
				{
					num2 = 8;
					continue;
				}
				return;
			}
			case 4:
				if (A_2 == ClipboardData.b("ᑴᕶ\u0a78ᑺᅼ\u0a7e\uf580\ue682", num))
				{
					num2 = 5;
					continue;
				}
				return;
			case 5:
				A_0.HorizontalOrigin = HorizontalOrigin.Column;
				A_0.VerticalOrigin = VerticalOrigin.Paragraph;
				num2 = 15;
				continue;
			case 6:
				if (spr᧓.\u1755 == null)
				{
					num2 = 17;
					continue;
				}
				goto IL_00B2;
			case 7:
				num2 = 6;
				continue;
			case 8:
				num2 = 1;
				continue;
			case 9:
				num2 = 4;
				continue;
			case 10:
				goto IL_00B2;
			case 11:
				goto IL_0453;
			case 12:
				return;
			case 14:
				if (A_0.IsUnderText)
				{
					num2 = 11;
					continue;
				}
				goto IL_008E;
			case 15:
				goto IL_015D;
			case 16:
			{
				int num4;
				A_0.IsUnderText = num4 <= 0;
				goto IL_0432;
			}
			case 17:
				spr᧓.\u1755 = new Dictionary<string, int>(16)
				{
					{
						ClipboardData.b("ᥴቶὸ\u0f7a", num),
						0
					},
					{
						ClipboardData.b("ᡴᙶ\u0b78ᱺᑼᅾ검\uef82\ue084\ue186ﶈ", num),
						1
					},
					{
						ClipboardData.b("Ŵᡶॸ", num),
						2
					},
					{
						ClipboardData.b("ᡴᙶ\u0b78ᱺᑼᅾ검\uf782\uea84\uf786", num),
						3
					},
					{
						ClipboardData.b("ɴṶᵸ\u0f7aᕼ", num),
						4
					},
					{
						ClipboardData.b("ᵴቶၸᱺᕼ\u0b7e", num),
						5
					},
					{
						ClipboardData.b("\u0f74婶ၸᕺ\u197c\u1a7e呂", num),
						6
					},
					{
						ClipboardData.b("ᡴѶᙸ噺ർၾ\uf280\uea82\uf184\uee86\ue688\ue58aꂌ\ue78eﺐ\ue192ﲔ\ued96\uf698\uf59a\ue99cﺞ춠", num),
						7
					},
					{
						ClipboardData.b("ᡴѶᙸ噺ർၾ\uf280\uea82\uf184\uee86\ue688\ue58aꂌ年\uf490\ue192\ue194ﺖ滛漢\uf19c", num),
						8
					},
					{
						ClipboardData.b("ᡴѶᙸ噺ർၾ\uf280\uea82\uf184\uee86\ue688\ue58aꂌ年\uf490\ue192\ue194ﺖ滛漢\uf19c늞펠욢즤욦\udda8슪\udbac쪮", num),
						9
					},
					{
						ClipboardData.b("ᡴѶᙸ噺ർၾ\uf280\uea82\uf184\uee86\ue688\ue58aꂌ\ue78eﺐ\ue192ﲔ\ued96\uf698\uf59a\ue99cﺞ춠躢\ud7a4슦얨쪪\ud9ac욮잰횲", num),
						10
					},
					{
						ClipboardData.b("ᡴѶᙸ噺\u0a7cൾ\ue080\uf382ꢄ\ue386\ue088\uf88a歷\uee8eﾐ\uf092\uf094몖\uf598ﺚﮜ\ueb9e", num),
						11
					},
					{
						ClipboardData.b("ᡴѶᙸ噺\u0a7cൾ\ue080\uf382ꢄ\ue386\ue088\uf88a歷\uee8eﾐ\uf092\uf094몖\ueb98\uf29a煮\uf79e햠", num),
						12
					},
					{
						ClipboardData.b("ᡴѶᙸ噺\u0a7cൾ\ue080\uf382ꢄ\ue386\ue088\uf88a歷\uee8eﾐ\uf092\uf094몖\ued98\uf49a\ued9c", num),
						13
					},
					{
						ClipboardData.b("ᡴѶᙸ噺\u0a7cൾ\ue080\uf382ꢄ\ue386\ue088\uf88a歷\uee8eﾐ\uf092\uf094몖ﮘ\uf49a\ue99c\ueb9e캠캢", num),
						14
					},
					{
						ClipboardData.b("մᡶ\u0a78ቺॼᙾ\uee80\ued82", num),
						15
					}
				};
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0432;
				default:
					if (false)
					{
					}
					num2 = 10;
					continue;
				}
				break;
			}
			if (A_1 != null)
			{
				num2 = 7;
				continue;
			}
			return;
			IL_00B2:
			num2 = 3;
			continue;
			IL_0432:
			num2 = 14;
		}
		IL_0080:
		A_0.HorizontalOrigin = this.\u171A(A_2);
		return;
		IL_008E:
		A_0.TextWrappingStyle = TextWrappingStyle.InFrontOfText;
		return;
		IL_0096:
		A_0.HorizontalPosition = this.ᜄ(A_2);
		return;
		IL_00A4:
		A_0.WrapDistanceTop = this.ᜄ(A_2);
		return;
		IL_00E1:
		A_0.VerticalOrigin = this.\u1718(A_2);
		return;
		IL_0128:
		A_0.VerticalPosition = this.ᜄ(A_2);
		return;
		IL_0136:
		A_0.WrapDistanceBottom = this.ᜄ(A_2);
		return;
		IL_015D:
		return;
		IL_0214:
		A_0.Height = this.ᜄ(A_2);
		return;
		IL_0222:
		A_0.WrapDistanceRight = this.ᜄ(A_2);
		return;
		IL_0255:
		if (true)
		{
		}
		A_0.HorizontalAlignment = this.\u171B(A_2);
		return;
		IL_026B:
		A_0.Width = this.ᜄ(A_2);
		return;
		IL_0453:
		A_0.TextWrappingStyle = TextWrappingStyle.Behind;
		return;
		IL_0458:
		A_0.VerticalAlignment = this.\u1719(A_2);
	}

	// Token: 0x06001EF5 RID: 7925 RVA: 0x001FA0BC File Offset: 0x001F90BC
	private void ᜇ(XmlReader A_0, IDocumentObject A_1)
	{
		int num = 6;
		switch (0)
		{
		default:
			for (;;)
			{
				GroupedShapePicture groupedShapePicture = A_1 as GroupedShapePicture;
				string text = A_0.GetAttribute(ClipboardData.b("Ὣ\u1a6d९ṱᅳ", num));
				int num2 = 6;
				for (;;)
				{
					string attribute;
					Borders borders;
					string attribute3;
					int num3;
					switch (num2)
					{
					case 0:
						if (attribute != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_01E0;
					case 1:
						goto IL_01F9;
					case 2:
						borders.LineWidth = this.ᜟ(attribute);
						num2 = 3;
						continue;
					case 3:
						goto IL_01E0;
					case 4:
						goto IL_024D;
					case 5:
					{
						string attribute2;
						string[] array = attribute2.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
						num2 = 12;
						continue;
					}
					case 6:
						if (text != null)
						{
							num2 = 13;
							continue;
						}
						goto IL_01F9;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0191;
						default:
							if (false)
							{
							}
							num2 = 8;
							continue;
						}
						break;
					case 8:
						if (attribute3 == ClipboardData.b("ᡫ", num))
						{
							num2 = 17;
							continue;
						}
						return;
					case 9:
					{
						string[] array2;
						if (array2 != null)
						{
							goto IL_0191;
						}
						goto IL_024D;
					}
					case 10:
						if (attribute3 != null)
						{
							num2 = 7;
							continue;
						}
						return;
					case 11:
					{
						string[] array2;
						this.ᜀ(groupedShapePicture, array2[0], array2[1]);
						num2 = 4;
						continue;
					}
					case 12:
					{
						string[] array;
						if (array.Length > 0)
						{
							num2 = 18;
							continue;
						}
						goto IL_0264;
					}
					case 13:
					{
						text = text.Trim();
						char[] array3 = new char[] { ';' };
						string[] array4 = text.Split(array3);
						string[] array2 = new string[2];
						num3 = 0;
						int num4 = array4.Length;
						num2 = 14;
						continue;
					}
					case 14:
						goto IL_0345;
					case 15:
						return;
					case 16:
					{
						string attribute2;
						if (attribute2 != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_0264;
					}
					case 17:
					{
						borders = new Borders();
						borders.BorderType = BorderStyle.Single;
						borders.LineWidth = 0.5f;
						borders.Color = Color.Black;
						string attribute2 = A_0.GetAttribute(ClipboardData.b("Ὣ\u1a6dɯᵱέ፵᭷ᕹၻᅽ\uf27f", num));
						num2 = 16;
						continue;
					}
					case 18:
					{
						string[] array;
						borders.Color = ColorTranslator.FromHtml(array[0]);
						num2 = 20;
						continue;
					}
					case 19:
						goto IL_0345;
					case 20:
						goto IL_0264;
					case 21:
					{
						int num4;
						if (num3 >= num4)
						{
							num2 = 1;
							continue;
						}
						string[] array4;
						string[] array2 = this.\u171D(array4[num3]);
						num2 = 9;
						continue;
					}
					}
					break;
					IL_0191:
					num2 = 11;
					continue;
					IL_01E0:
					groupedShapePicture.Borders = borders;
					num2 = 15;
					continue;
					IL_01F9:
					groupedShapePicture.AlternativeText = A_0.GetAttribute(ClipboardData.b("൫ɭѯ", num));
					attribute3 = A_0.GetAttribute(ClipboardData.b("Ὣ\u1a6dɯᵱέ፵ᱷ", num));
					num2 = 10;
					continue;
					IL_024D:
					num3++;
					num2 = 19;
					continue;
					IL_0264:
					attribute = A_0.GetAttribute(ClipboardData.b("Ὣ\u1a6dɯᵱέ፵\u0f77όᕻ\u197d\ue87f\uf681", num));
					if (true)
					{
					}
					num2 = 0;
					continue;
					IL_0345:
					num2 = 21;
				}
			}
			return;
		}
	}

	// Token: 0x06001EF6 RID: 7926 RVA: 0x001FA434 File Offset: 0x001F9434
	private void ᜀ(GroupedShapePicture A_0, string A_1, string A_2)
	{
		int num = 3;
		int num2 = 12;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 14;
				continue;
			case 1:
				spr᧓.\u1756 = new Dictionary<string, int>(6)
				{
					{
						ClipboardData.b("Ṩɪ६\u1b6eᥰ", num),
						0
					},
					{
						ClipboardData.b("Ũ\u0e6aѬ\u086eᥰݲ", num),
						1
					},
					{
						ClipboardData.b("ᵨѪᵬ", num),
						2
					},
					{
						ClipboardData.b("ը\u0e6a୬\u1b6e", num),
						3
					},
					{
						ClipboardData.b("፨䙪ѬŮᕰᙲ൴", num),
						4
					},
					{
						ClipboardData.b("ᥨѪṬٮհ\u1a72\u1a74\u1976", num),
						5
					}
				};
				num2 = 4;
				continue;
			case 2:
				return;
			case 3:
				goto IL_013B;
			case 4:
				goto IL_009B;
			case 5:
			{
				int num3;
				if (spr᧓.\u1756.TryGetValue(A_1, out num3))
				{
					num2 = 0;
					continue;
				}
				return;
			}
			case 6:
				return;
			case 7:
			{
				int num4;
				A_0.IsUnderText = num4 <= 0;
				num2 = 16;
				continue;
			}
			case 8:
				return;
			case 9:
				return;
			case 10:
				num2 = 11;
				continue;
			case 11:
				if (true)
				{
				}
				if (spr᧓.\u1756 != null)
				{
					goto IL_009B;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_013B;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			case 13:
				goto IL_01B0;
			case 14:
			{
				int num3;
				switch (num3)
				{
				case 0:
					goto IL_00FA;
				case 1:
					goto IL_00E6;
				case 2:
					A_0.TopPosition = this.ᜄ(A_2) / 127f;
					num2 = 8;
					continue;
				case 3:
					goto IL_00D2;
				case 4:
				{
					int num4 = int.Parse(A_2, NumberStyles.Integer, CultureInfo.InvariantCulture);
					A_0.OrderIndex = num4;
					num2 = 7;
					continue;
				}
				case 5:
					num2 = 3;
					continue;
				default:
					num2 = 6;
					continue;
				}
				break;
			}
			case 15:
				A_2 == ClipboardData.b("ࡨ४ṬnᵰٲŴቶ", num);
				num2 = 9;
				continue;
			case 16:
				if (A_0.IsUnderText)
				{
					num2 = 13;
					continue;
				}
				A_0.TextWrappingStyle = TextWrappingStyle.InFrontOfText;
				num2 = 2;
				continue;
			}
			if (A_1 != null)
			{
				num2 = 10;
				continue;
			}
			return;
			IL_009B:
			num2 = 5;
			continue;
			IL_013B:
			if (string.IsNullOrEmpty(A_2))
			{
				return;
			}
			num2 = 15;
		}
		IL_00D2:
		A_0.LeftPosition = this.ᜄ(A_2) / 127f;
		return;
		IL_00E6:
		A_0.Height = this.ᜄ(A_2) / 127f;
		return;
		IL_00FA:
		A_0.Width = this.ᜄ(A_2) / 127f;
		return;
		IL_01B0:
		A_0.TextWrappingStyle = TextWrappingStyle.Behind;
	}

	// Token: 0x06001EF7 RID: 7927 RVA: 0x001FA71C File Offset: 0x001F971C
	private TextBox ᜀ(MemoryStream A_0, MemoryStream A_1)
	{
		XmlReader xmlReader;
		TextBox textBox;
		for (;;)
		{
			A_0.Position = 0L;
			xmlReader = spr\u23D7.ᜀ(A_0);
			textBox = new TextBox(this.ᜄ);
			int num = 2;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0096;
					default:
					{
						if (false)
						{
						}
						A_1.Position = 0L;
						XmlReader xmlReader2 = spr\u23D7.ᜀ(A_1);
						this.ᜅ(xmlReader2, textBox);
						num = 1;
						continue;
					}
					}
					break;
				case 1:
					goto IL_0094;
				case 2:
					if (A_1 != null)
					{
						num = 0;
						continue;
					}
					goto IL_0096;
				}
				break;
			}
		}
		IL_0094:
		IL_0096:
		this.ᜆ(xmlReader, textBox);
		return textBox;
	}

	// Token: 0x06001EF8 RID: 7928 RVA: 0x001FA7C8 File Offset: 0x001F97C8
	private void ᜅ(XmlReader A_0, TextBox A_1)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_040C:
				A_1.Format.TextDirection = TextDirection.TopToBottomRotated;
				num2 = 9;
				break;
			default:
				if (false)
				{
				}
				num2 = 47;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 28;
						continue;
					}
					A_0.Read();
					num2 = 31;
					continue;
				case 1:
					goto IL_0119;
				case 2:
				{
					string text;
					if (text == ClipboardData.b("ᵪ\u086cᵮհ", num))
					{
						num2 = 27;
						continue;
					}
					num2 = 15;
					continue;
				}
				case 3:
				{
					int num3;
					switch (num3)
					{
					case 0:
						A_1.Format.TextWrappingStyle = TextWrappingStyle.Square;
						num2 = 18;
						continue;
					case 1:
						A_1.Format.TextWrappingStyle = TextWrappingStyle.Tight;
						num2 = 21;
						continue;
					case 2:
						A_1.Format.TextWrappingStyle = TextWrappingStyle.Through;
						num2 = 42;
						continue;
					case 3:
						A_1.Format.TextWrappingStyle = TextWrappingStyle.TopAndBottom;
						num2 = 22;
						continue;
					case 4:
						num2 = 48;
						continue;
					case 5:
						num2 = 17;
						continue;
					case 6:
						A_1.Format.TextWrappingStyle = TextWrappingStyle.Inline;
						num2 = 38;
						continue;
					case 7:
						num2 = 46;
						continue;
					default:
						num2 = 10;
						continue;
					}
					break;
				}
				case 4:
					goto IL_0187;
				case 5:
				{
					string text;
					A_1.Format.IsBelowText = text == ClipboardData.b("婪", num) || text == ClipboardData.b("ὪὬ\u1a6eᑰ", num);
					num2 = 24;
					continue;
				}
				case 6:
					if (A_0.LocalName != ClipboardData.b("ཪὬ\u0e6e\u0670\u1a72᭴ၶ", num))
					{
						num2 = 29;
						continue;
					}
					num2 = 34;
					continue;
				case 7:
					goto IL_040C;
				case 8:
					num2 = 19;
					continue;
				case 9:
					goto IL_0167;
				case 10:
					num2 = 44;
					continue;
				case 11:
					goto IL_0167;
				case 12:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 37;
						continue;
					}
					goto IL_0167;
				}
				case 13:
				{
					int num3;
					string localName;
					if (spr᧓.\u1757.TryGetValue(localName, out num3))
					{
						num2 = 40;
						continue;
					}
					goto IL_0167;
				}
				case 14:
					goto IL_0167;
				case 15:
				{
					string text;
					if (text == ClipboardData.b("ᵪ\u086cᵮհ䅲䉴䝶", num))
					{
						num2 = 7;
						continue;
					}
					goto IL_0167;
				}
				case 16:
					goto IL_0167;
				case 17:
					if (A_0.AttributeCount != 0)
					{
						num2 = 33;
						continue;
					}
					goto IL_0167;
				case 18:
					goto IL_0167;
				case 19:
				{
					if (!(A_0.LocalName != ClipboardData.b("ཪὬ\u0e6e\u0670\u1a72᭴ၶ", num)))
					{
						num2 = 32;
						continue;
					}
					bool flag = false;
					num2 = 0;
					continue;
				}
				case 20:
				{
					string text = A_0.GetAttribute(ClipboardData.b("ᵪ\u086cᵮհ", num));
					num2 = 2;
					continue;
				}
				case 21:
					goto IL_0167;
				case 22:
					if (true)
					{
					}
					goto IL_0167;
				case 24:
					goto IL_0167;
				case 25:
					num2 = 6;
					continue;
				case 26:
					A_0.Read();
					num2 = 4;
					continue;
				case 27:
					A_1.Format.TextDirection = TextDirection.TopToBottom;
					num2 = 11;
					continue;
				case 28:
					num2 = 12;
					continue;
				case 29:
					goto IL_01D5;
				case 30:
					if (spr᧓.\u1757 == null)
					{
						num2 = 43;
						continue;
					}
					goto IL_0119;
				case 31:
					goto IL_0187;
				case 32:
					goto IL_046A;
				case 33:
				{
					string text = A_0.GetAttribute(ClipboardData.b("४\u086cݮᡰᵲᅴ㍶ᙸ\u187a", num));
					num2 = 5;
					continue;
				}
				case 34:
				{
					if (A_0.IsEmptyElement)
					{
						num2 = 36;
						continue;
					}
					bool flag = false;
					A_0.Read();
					this.ᜀ(A_0);
					num2 = 45;
					continue;
				}
				case 35:
					A_1.Format.TextWrappingStyle = TextWrappingStyle.Behind;
					num2 = 16;
					continue;
				case 36:
					return;
				case 37:
					num2 = 30;
					continue;
				case 38:
					goto IL_0167;
				case 39:
					if (A_0.NodeType != XmlNodeType.EndElement)
					{
						num2 = 8;
						continue;
					}
					return;
				case 40:
					num2 = 3;
					continue;
				case 41:
				{
					bool flag;
					if (!flag)
					{
						num2 = 26;
						continue;
					}
					goto IL_0187;
				}
				case 42:
					goto IL_0167;
				case 43:
					spr᧓.\u1757 = new Dictionary<string, int>(8)
					{
						{
							ClipboardData.b("ᱪὬ\u0e6eŰ\u2072Ѵɶᡸॺ\u187c", num),
							0
						},
						{
							ClipboardData.b("ᱪὬ\u0e6eŰ❲ᱴၶᅸ\u0f7a", num),
							1
						},
						{
							ClipboardData.b("ᱪὬ\u0e6eŰ❲ᵴնᙸ\u0e7a\u1a7c\u177e", num),
							2
						},
						{
							ClipboardData.b("ᱪὬ\u0e6eŰ❲\u1a74ݶ㡸ᕺ\u197c㵾\uee80\uf782\uf184\ue886\ue488", num),
							3
						},
						{
							ClipboardData.b("ᱪὬ\u0e6eŰ㵲\u1a74\u1976ᱸ", num),
							4
						},
						{
							ClipboardData.b("੪\u036c౮ᥰᱲݴ", num),
							5
						},
						{
							ClipboardData.b("ɪ\u036c\u036eᡰᵲ\u1074", num),
							6
						},
						{
							ClipboardData.b("४ɬ୮ࡰͲݴ", num),
							7
						}
					};
					num2 = 1;
					continue;
				case 44:
					goto IL_0167;
				case 45:
					goto IL_067F;
				case 46:
					if (A_0.AttributeCount != 0)
					{
						num2 = 20;
						continue;
					}
					goto IL_0167;
				case 48:
					if (A_1.Format.IsBelowText)
					{
						num2 = 35;
						continue;
					}
					A_1.Format.TextWrappingStyle = TextWrappingStyle.InFrontOfText;
					num2 = 14;
					continue;
				case 49:
					goto IL_067F;
				case 50:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 25;
						continue;
					}
					A_0.Read();
					num2 = 23;
					continue;
				}
				goto IL_0114;
				IL_0119:
				num2 = 13;
				continue;
				IL_0167:
				num2 = 41;
				continue;
				IL_0187:
				this.ᜀ(A_0);
				num2 = 49;
				continue;
				IL_025B:
				num2 = 50;
				continue;
				IL_0114:
				goto IL_025B;
				IL_067F:
				num2 = 39;
			}
			IL_01D5:
			throw new XmlException(ClipboardData.b("㹪\u036c੮॰Ͳ\u1074ᑶ൸Ṻ\u197c彾呂\uee82\ue984Ꞇﶈ\uea8a\uea8c꾎", num) + A_0.LocalName);
			IL_046A:
			return;
		}
		}
	}

	// Token: 0x06001EF9 RID: 7929 RVA: 0x001FAF00 File Offset: 0x001F9F00
	private void ᜆ(XmlReader A_0, IDocumentObject A_1)
	{
		int num = 18;
		int num2 = 7;
		for (;;)
		{
			string localName2;
			switch (num2)
			{
			case 0:
				num2 = 13;
				continue;
			case 1:
				goto IL_0166;
			case 2:
				goto IL_0105;
			case 3:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 1;
					continue;
				}
				goto IL_007E;
			}
			case 4:
				goto IL_007E;
			case 5:
			{
				string localName;
				if (!(localName == ClipboardData.b("୷ቹᵻ\u0e7d\ue57f", num)))
				{
					num2 = 15;
					continue;
				}
				goto IL_01B8;
			}
			case 6:
				return;
			case 7:
				if (true)
				{
				}
				break;
			case 8:
				goto IL_01B8;
			case 9:
				return;
			case 10:
				goto IL_0105;
			case 11:
				num2 = 3;
				continue;
			case 12:
				goto IL_0105;
			case 13:
				if (A_0.EOF)
				{
					num2 = 6;
					continue;
				}
				num2 = 17;
				continue;
			case 14:
			{
				string localName;
				if (!(localName == ClipboardData.b("\u0a77όύ\u0a7d", num)))
				{
					goto IL_007E;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0166;
				default:
					if (false)
					{
					}
					num2 = 8;
					continue;
				}
				break;
			}
			case 15:
				num2 = 14;
				continue;
			case 16:
				if (A_0.LocalName != localName2)
				{
					num2 = 0;
					continue;
				}
				return;
			case 17:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 11;
					continue;
				}
				A_0.Read();
				num2 = 2;
				continue;
			}
			if (A_0.IsEmptyElement)
			{
				num2 = 9;
				continue;
			}
			localName2 = A_0.LocalName;
			A_0.Read();
			this.ᜀ(A_0);
			num2 = 12;
			continue;
			IL_007E:
			A_0.Read();
			num2 = 10;
			continue;
			IL_0105:
			num2 = 16;
			continue;
			IL_0166:
			num2 = 5;
			continue;
			IL_01B8:
			this.ᜃ(A_0, A_1);
			this.ᜄ(A_0, A_1);
			this.ᜅ(A_0, A_1);
			num2 = 4;
		}
	}

	// Token: 0x06001EFA RID: 7930 RVA: 0x001FB118 File Offset: 0x001FA118
	private void ᜅ(XmlReader A_0, IDocumentObject A_1)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			int num2 = 11;
			for (;;)
			{
				string localName;
				bool flag;
				switch (num2)
				{
				case 0:
					if (A_0.NodeType != XmlNodeType.EndElement)
					{
						num2 = 16;
						continue;
					}
					return;
				case 1:
					goto IL_00F4;
				case 2:
				{
					if (true)
					{
					}
					string attribute;
					if (attribute != null)
					{
						num2 = 12;
						continue;
					}
					goto IL_0143;
				}
				case 3:
					if (!(A_0.LocalName != localName))
					{
						num2 = 9;
						continue;
					}
					flag = false;
					num2 = 14;
					continue;
				case 4:
					num2 = 18;
					continue;
				case 5:
					if (flag)
					{
						goto IL_00F4;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D7;
					default:
						if (false)
						{
						}
						num2 = 17;
						continue;
					}
					break;
				case 6:
				{
					string localName2;
					if (localName2 == ClipboardData.b("v\u0b78\u1a7aർ", num))
					{
						num2 = 8;
						continue;
					}
					goto IL_0143;
				}
				case 7:
					goto IL_00F4;
				case 8:
				{
					string attribute = A_0.GetAttribute(ClipboardData.b("Ͷx\u0b7a\u187c", num));
					num2 = 2;
					continue;
				}
				case 9:
					return;
				case 10:
					num2 = 6;
					continue;
				case 12:
				{
					string attribute;
					(A_1 as TextBox).Format.TextWrappingStyle = this.ᜤ(attribute);
					num2 = 13;
					continue;
				}
				case 13:
					goto IL_0143;
				case 14:
					goto IL_00D7;
				case 15:
					goto IL_00F4;
				case 16:
					num2 = 3;
					continue;
				case 17:
					A_0.Read();
					num2 = 1;
					continue;
				case 18:
				{
					string localName2;
					if ((localName2 = A_0.LocalName) != null)
					{
						num2 = 10;
						continue;
					}
					goto IL_0143;
				}
				case 19:
					return;
				}
				if (A_0.IsEmptyElement)
				{
					num2 = 19;
					continue;
				}
				localName = A_0.LocalName;
				A_0.Read();
				flag = false;
				num2 = 7;
				continue;
				IL_00D7:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 4;
					continue;
				}
				A_0.Read();
				num2 = 15;
				continue;
				IL_00F4:
				num2 = 0;
				continue;
				IL_0143:
				num2 = 5;
			}
			return;
		}
		}
	}

	// Token: 0x06001EFB RID: 7931 RVA: 0x001FB388 File Offset: 0x001FA388
	private void ᜄ(XmlReader A_0, IDocumentObject A_1)
	{
		int num = 4;
		int num2 = 10;
		for (;;)
		{
			string localName;
			bool flag;
			switch (num2)
			{
			case 0:
				if (A_0.LocalName != localName)
				{
					flag = false;
					num2 = 8;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_02AD;
				default:
					if (false)
					{
					}
					num2 = 6;
					continue;
				}
				break;
			case 1:
				goto IL_01DD;
			case 2:
				num2 = 0;
				continue;
			case 3:
				if (A_0.NodeType != XmlNodeType.EndElement)
				{
					num2 = 2;
					continue;
				}
				return;
			case 4:
				A_0.Read();
				num2 = 1;
				continue;
			case 5:
				num2 = 14;
				continue;
			case 6:
				return;
			case 7:
			{
				string localName2;
				if (!(localName2 == ClipboardData.b("ṩ५᙭ѯ\u1071\u1b73\u0e75", num)))
				{
					num2 = 17;
					continue;
				}
				goto IL_02AD;
			}
			case 8:
				if (true)
				{
				}
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 15;
					continue;
				}
				A_0.Read();
				num2 = 12;
				continue;
			case 9:
				goto IL_0095;
			case 11:
				num2 = 7;
				continue;
			case 12:
				goto IL_01DD;
			case 13:
			{
				string localName2;
				if ((localName2 = A_0.LocalName) != null)
				{
					num2 = 22;
					continue;
				}
				goto IL_0095;
			}
			case 14:
				goto IL_0095;
			case 15:
				num2 = 13;
				continue;
			case 16:
				goto IL_0095;
			case 17:
				num2 = 23;
				continue;
			case 18:
				if (!flag)
				{
					num2 = 4;
					continue;
				}
				goto IL_01DD;
			case 19:
			{
				string localName2;
				if (!(localName2 == ClipboardData.b("ᥩᡫᱭὯᥱᅳ", num)))
				{
					num2 = 11;
					continue;
				}
				this.ᜁ(A_0, A_1 as TextBox);
				num2 = 9;
				continue;
			}
			case 20:
				goto IL_0095;
			case 21:
				return;
			case 22:
				num2 = 19;
				continue;
			case 23:
			{
				string localName2;
				if (!(localName2 == ClipboardData.b("౩իɭᱯ", num)))
				{
					num2 = 5;
					continue;
				}
				flag = this.ᜄ(A_0, A_1 as TextBox);
				num2 = 16;
				continue;
			}
			case 24:
				goto IL_01DD;
			}
			if (A_0.IsEmptyElement)
			{
				num2 = 21;
				continue;
			}
			localName = A_0.LocalName;
			A_0.Read();
			flag = false;
			num2 = 24;
			continue;
			IL_0095:
			num2 = 18;
			continue;
			IL_01DD:
			num2 = 3;
			continue;
			IL_02AD:
			this.ᜂ(A_0, A_1 as TextBox);
			this.ᜃ(A_0, A_1 as TextBox);
			this.\u1716 = null;
			this.ᜐ(A_0, A_1);
			num2 = 20;
		}
	}

	// Token: 0x06001EFC RID: 7932 RVA: 0x001FB67C File Offset: 0x001FA67C
	private bool ᜄ(XmlReader A_0, TextBox A_1)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				IL_0074:
				flag = false;
				string attribute = A_0.GetAttribute(ClipboardData.b("౷\u0379౻᭽", num));
				for (;;)
				{
					IL_008B:
					int num2 = 8;
					for (;;)
					{
						string attribute2;
						switch (num2)
						{
						case 0:
							num2 = 1;
							continue;
						case 1:
							goto IL_0133;
						case 2:
							goto IL_0133;
						case 3:
							num2 = 7;
							continue;
						case 4:
							num2 = 19;
							continue;
						case 5:
							num2 = 18;
							continue;
						case 6:
							goto IL_0133;
						case 7:
						{
							string text;
							if (!(text == ClipboardData.b("ίࡹᵻ\u1a7d\ue97f\ue781\uea83\uf285\uda87\ueb89\ue88b\ue78d\uf18fﺑ", num)))
							{
								num2 = 4;
								continue;
							}
							goto IL_00CF;
						}
						case 8:
							if (attribute != null)
							{
								num2 = 13;
								continue;
							}
							goto IL_0133;
						case 9:
							goto IL_0133;
						case 10:
							if (attribute2 == ClipboardData.b("䡷", num))
							{
								num2 = 12;
								continue;
							}
							return flag;
						case 11:
						{
							string text;
							if (!(text == ClipboardData.b("ṷࡹᵻ\u137d\ue57f", num)))
							{
								num2 = 17;
								continue;
							}
							goto IL_01B8;
						}
						case 12:
							A_1.Format.FillColor = Color.Empty;
							num2 = 14;
							continue;
						case 13:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_008B;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								num2 = 20;
								continue;
							}
							break;
						case 14:
							return flag;
						case 15:
							num2 = 11;
							continue;
						case 16:
						{
							string text;
							if (!(text == ClipboardData.b("ίࡹᵻ\u1a7d\ue97f\ue781\uea83\uf285", num)))
							{
								num2 = 3;
								continue;
							}
							goto IL_00CF;
						}
						case 17:
							num2 = 16;
							continue;
						case 18:
						{
							string text;
							if (!(text == ClipboardData.b("౷፹ၻ᭽", num)))
							{
								num2 = 15;
								continue;
							}
							goto IL_01B8;
						}
						case 19:
						{
							string text;
							if (!(text == ClipboardData.b("ࡷ᭹ࡻ\u0a7d\ue57f\uf081\uea83", num)))
							{
								num2 = 0;
								continue;
							}
							this.ᜁ(A_0, A_1.Format.FillEfects);
							flag = true;
							num2 = 9;
							continue;
						}
						case 20:
						{
							string text;
							if ((text = attribute) != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_0133;
						}
						}
						goto IL_0074;
						IL_00CF:
						this.ᜃ(A_0, A_1.Format.FillEfects);
						num2 = 2;
						continue;
						IL_0133:
						attribute2 = A_0.GetAttribute(ClipboardData.b("\u1777\u0a79ᵻᵽ\ue97f\uf681ﶃ", num));
						num2 = 10;
						continue;
						IL_01B8:
						this.ᜀ(A_0, A_1, attribute);
						num2 = 6;
					}
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x06001EFD RID: 7933 RVA: 0x001FB964 File Offset: 0x001FA964
	private void ᜃ(XmlReader A_0, Background A_1)
	{
		int num = 7;
		string attribute = A_0.GetAttribute(ClipboardData.b("ᥬ᙮Űᙲ", num));
		A_1.Type = BackgroundType.Gradient;
		this.ᜂ(A_0, A_1);
		if (attribute == ClipboardData.b("੬ᵮၰ\u1772ᱴቶ\u1778\u0f7a⽼Ṿ\ue580\uea82\ue484\ueb86", num))
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				break;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜀ(A_0, A_1.Gradient);
			return;
		}
		this.ᜁ(A_0, A_1.Gradient);
	}

	// Token: 0x06001EFE RID: 7934 RVA: 0x001FBA00 File Offset: 0x001FAA00
	private void ᜂ(XmlReader A_0, Background A_1)
	{
		int num = 6;
		BackgroundGradient gradient;
		string attribute;
		for (;;)
		{
			IL_0009:
			for (;;)
			{
				IL_0057:
				gradient = A_1.Gradient;
				int num2 = 4;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
							goto IL_0082;
						case 1:
							goto IL_00B0;
						case 2:
							gradient.Color1 = Color.White;
							num2 = 0;
							continue;
						case 3:
							goto IL_0082;
						case 4:
							if (A_1.Color == Color.Empty)
							{
								num2 = 2;
								continue;
							}
							gradient.Color1 = A_1.Color;
							num2 = 3;
							continue;
						case 5:
							if (attribute == null)
							{
								num2 = 1;
								continue;
							}
							goto IL_00EF;
						}
						goto IL_0057;
						IL_0082:
						attribute = A_0.GetAttribute(ClipboardData.b("ཫŭᱯᵱٳ䑵", num));
						num2 = 5;
						break;
					}
				}
			}
		}
		IL_00B0:
		gradient.Color2 = Color.Black;
		return;
		IL_00EF:
		gradient.Color2 = this.ᜃ(attribute);
	}

	// Token: 0x06001EFF RID: 7935 RVA: 0x001FBB0C File Offset: 0x001FAB0C
	private void ᜁ(XmlReader A_0, BackgroundGradient A_1)
	{
		int num = 4;
		string attribute;
		for (;;)
		{
			attribute = A_0.GetAttribute(ClipboardData.b("౩\u036b൭կű", num));
			string attribute2 = A_0.GetAttribute(ClipboardData.b("୩ɫ७ᱯ\u1771", num));
			int num2 = 10;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					A_1.ShadingStyle = GradientShadingStyle.DiagonalUp;
					num2 = 5;
					continue;
				case 1:
					if (!(attribute2 == ClipboardData.b("䝩填孭", num)))
					{
						goto IL_018E;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_018C;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 2:
					goto IL_018C;
				case 3:
					A_1.ShadingStyle = GradientShadingStyle.DiagonalDown;
					if (true)
					{
					}
					num2 = 6;
					continue;
				case 4:
					A_1.ShadingStyle = GradientShadingStyle.Vertical;
					num2 = 2;
					continue;
				case 5:
					goto IL_009F;
				case 6:
					goto IL_011A;
				case 7:
					if (attribute2 == ClipboardData.b("䝩啫幭", num))
					{
						num2 = 4;
						continue;
					}
					num2 = 11;
					continue;
				case 8:
					A_1.ShadingStyle = GradientShadingStyle.Horizontal;
					num2 = 9;
					continue;
				case 9:
					goto IL_012E;
				case 10:
					if (attribute2 == null)
					{
						num2 = 8;
						continue;
					}
					num2 = 7;
					continue;
				case 11:
					if (attribute2 == ClipboardData.b("䝩嵫嵭䕯", num))
					{
						num2 = 0;
						continue;
					}
					num2 = 1;
					continue;
				}
				break;
			}
		}
		IL_009F:
		IL_011A:
		IL_012E:
		IL_018C:
		IL_018E:
		A_1.ShadingVariant = this.ᜥ(attribute);
	}

	// Token: 0x06001F00 RID: 7936 RVA: 0x001FBCB4 File Offset: 0x001FACB4
	private void ᜀ(XmlReader A_0, BackgroundGradient A_1)
	{
		int num = 7;
		for (;;)
		{
			string attribute = A_0.GetAttribute(ClipboardData.b("୬nተٲٴݶᙸࡺᑼ\u0b7e\ue880\uec82\ueb84", num));
			string attribute2 = A_0.GetAttribute(ClipboardData.b("୬nተٲٴ", num));
			string text = A_0.ReadInnerXml();
			if (true)
			{
			}
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (attribute == null)
					{
						num2 = 10;
						continue;
					}
					num2 = 6;
					continue;
				case 1:
					A_1.ShadingStyle = GradientShadingStyle.FromCorner;
					num2 = 0;
					continue;
				case 2:
					if (attribute == ClipboardData.b("䅬幮", num))
					{
						num2 = 8;
						continue;
					}
					return;
				case 3:
					goto IL_01B2;
				case 4:
					if (text != string.Empty)
					{
						num2 = 1;
						continue;
					}
					A_1.ShadingStyle = GradientShadingStyle.FromCenter;
					A_1.ShadingVariant = this.ᜥ(attribute2);
					num2 = 9;
					continue;
				case 5:
					goto IL_0102;
				case 6:
					if (attribute == ClipboardData.b("屬", num))
					{
						num2 = 3;
						continue;
					}
					num2 = 7;
					continue;
				case 7:
					if (attribute == ClipboardData.b("屬䍮䁰", num))
					{
						num2 = 5;
						continue;
					}
					num2 = 2;
					continue;
				case 8:
					goto IL_00D4;
				case 9:
					return;
				case 10:
					goto IL_0134;
				}
				break;
			}
		}
		for (;;)
		{
			IL_01B2:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0175;
			}
		}
		IL_0175:
		if (false)
		{
		}
		A_1.ShadingVariant = GradientShadingVariant.ShadingDown;
		return;
		IL_00D4:
		A_1.ShadingVariant = GradientShadingVariant.ShadingOut;
		return;
		IL_0102:
		A_1.ShadingVariant = GradientShadingVariant.ShadingMiddle;
		return;
		IL_0134:
		A_1.ShadingVariant = GradientShadingVariant.ShadingUp;
	}

	// Token: 0x06001F01 RID: 7937 RVA: 0x001FBE78 File Offset: 0x001FAE78
	private GradientShadingVariant ᜥ(string A_0)
	{
		int num = 11;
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
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return GradientShadingVariant.ShadingUp;
				case 1:
					if (A_0 == ClipboardData.b("䁰䍲䕴剶", num))
					{
						num2 = 0;
						continue;
					}
					if (true)
					{
					}
					num2 = 5;
					continue;
				case 3:
					return GradientShadingVariant.ShadingDown;
				case 4:
					return GradientShadingVariant.ShadingMiddle;
				case 5:
					if (A_0 == ClipboardData.b("䑰䍲側", num))
					{
						num2 = 4;
						continue;
					}
					return GradientShadingVariant.ShadingOut;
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
			return GradientShadingVariant.ShadingDown;
		}
		}
		return GradientShadingVariant.ShadingUp;
	}

	// Token: 0x06001F02 RID: 7938 RVA: 0x001FBF4C File Offset: 0x001FAF4C
	private void ᜁ(XmlReader A_0, Background A_1)
	{
		int num = 18;
		for (;;)
		{
			for (;;)
			{
				string attribute = A_0.GetAttribute(ClipboardData.b("ᅷṹ", num), ClipboardData.b("ၷ\u0e79ࡻ\u0e7d멿궁ꮃ\uf585\ueb87\ue289\ue98b\ue38d\uf18f\ue191몓秊\ue897ﾙ\uf29b\ue69d춟캡슣즥\udaa7잩춫\udaad쎯鲱\udbb3쒵\udfb7閹펻\ud8bdꚿꯁꟃꏅ資ꗉ꿋믍뷏럑뫓ꋕ\uf7d7\ue8d9\uecdb\ueedd훟췡難菥蓧诩飫蟭鿯鳱蟳黵釷諹迻", num));
				A_1.PatternFill2010 = this.ᜢ(A_0);
				int num2 = 8;
				for (;;)
				{
					bool flag;
					switch (num2)
					{
					case 0:
						if (!this.ᜋ.StartsWith(ClipboardData.b("ṷᕹ፻\u0a7d\ue57f\uf081", num)))
						{
							num2 = 5;
							continue;
						}
						goto IL_0085;
					case 1:
						num2 = 0;
						continue;
					case 2:
						if (!this.ᜋ.StartsWith(ClipboardData.b("ၷόᵻ\u1a7d\ue57f\uf081", num)))
						{
							num2 = 1;
							continue;
						}
						goto IL_0085;
					case 3:
						flag = true;
						goto IL_00FA;
					case 4:
						if (true)
						{
						}
						num2 = 2;
						continue;
					case 5:
						num2 = 7;
						continue;
					case 6:
						return;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							flag = false;
							goto IL_00FA;
						}
						break;
					case 8:
						if (attribute != null)
						{
							num2 = 4;
							continue;
						}
						return;
					}
					break;
					IL_0085:
					num2 = 3;
					continue;
					IL_00FA:
					bool flag2 = flag;
					string text = this.ᜁ(attribute, flag2, false);
					A_1.PatternImageBytes = this.ᜮ(text);
					num2 = 6;
				}
			}
		}
	}

	// Token: 0x06001F03 RID: 7939 RVA: 0x001FC0B4 File Offset: 0x001FB0B4
	private void ᜀ(XmlReader A_0, TextBox A_1, string A_2)
	{
		int num = 7;
		string text;
		for (;;)
		{
			string attribute = A_0.GetAttribute(ClipboardData.b("Ѭ୮", num), ClipboardData.b("լ\u1b6eհͲ佴塶噸ࡺṼ\u177e\ue480\uee82\ue484\uf486ꞈ\ue48aﶌ\uea8eﾐ\ueb92\uf894ﮖﾘ\uf49a\uef9c\uf29e삠힢횤覦욨\ud9aa쪬肮\udeb0햲펴\udeb6\udab8\udeba寮킾ꋀ뛂\ua8c4ꋆꟈ뿊\ue2cc\ufdce\ue1d0\ue3d2\ue3d4\uf8d6ꯘ뻚뇜뻞闠諢諤触髨菪蓬鿮苰", num));
			int num2 = 12;
			for (;;)
			{
				bool flag;
				switch (num2)
				{
				case 0:
					if (!this.ᜋ.StartsWith(ClipboardData.b("լ੮ၰ\u1772\u1074ն", num)))
					{
						num2 = 13;
						continue;
					}
					goto IL_00BE;
				case 1:
					return;
				case 2:
					goto IL_0168;
				case 3:
					flag = false;
					goto IL_0136;
				case 4:
					goto IL_0168;
				case 5:
					A_1.Format.FillEfects.Type = BackgroundType.Picture;
					num2 = 2;
					continue;
				case 6:
					if (A_2 == ClipboardData.b("୬ᵮၰṲ\u1074", num))
					{
						num2 = 5;
						continue;
					}
					A_1.Format.FillEfects.Type = BackgroundType.Texture;
					num2 = 4;
					continue;
				case 7:
					goto IL_0196;
				case 8:
					flag = true;
					goto IL_0136;
				case 9:
					if (!this.ᜋ.StartsWith(ClipboardData.b("୬nṰݲ\u1074ն", num)))
					{
						num2 = 11;
						continue;
					}
					goto IL_00BE;
				case 10:
					if (this.\u1717().ContainsKey(text))
					{
						num2 = 7;
						continue;
					}
					goto IL_0207;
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
						num2 = 3;
						continue;
					}
					break;
				case 12:
					if (attribute == null)
					{
						num2 = 1;
						continue;
					}
					num2 = 0;
					continue;
				case 13:
					num2 = 9;
					continue;
				}
				break;
				IL_00BE:
				num2 = 8;
				continue;
				IL_0136:
				bool flag2 = flag;
				num2 = 6;
				continue;
				IL_0168:
				text = this.ᜁ(attribute, flag2, false);
				num2 = 10;
			}
		}
		return;
		IL_0196:
		A_1.Format.FillEfects.ImageRecord = this.ᜄ.Images.ᜀ(this.\u1717()[text]);
		return;
		IL_0207:
		if (true)
		{
		}
		A_1.Format.FillEfects.ImageBytes = this.ᜮ(text);
		this.\u1717().Add(text, A_1.Format.FillEfects.ImageRecord.ᜀ());
	}

	// Token: 0x06001F04 RID: 7940 RVA: 0x001FC308 File Offset: 0x001FB308
	private TextWrappingStyle ᜤ(string A_0)
	{
		int num = 8;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				if (!(A_0 == ClipboardData.b("ᵭůݱᕳѵᵷ", num)))
				{
					num2 = 11;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0142;
				}
				break;
			case 2:
				num2 = 4;
				continue;
			case 3:
				if (!(A_0 == ClipboardData.b("mὯᱱᅳ", num)))
				{
					num2 = 2;
					continue;
				}
				return TextWrappingStyle.Inline;
			case 4:
				goto IL_0069;
			case 5:
				num2 = 1;
				continue;
			case 6:
				if (!(A_0 == ClipboardData.b("\u1a6dὯɱ㕳ᡵᱷ㡹፻\u0a7d\uf47f\ued81\ue983", num)))
				{
					if (true)
					{
					}
					num2 = 12;
					continue;
				}
				return TextWrappingStyle.TopAndBottom;
			case 7:
				if (!(A_0 == ClipboardData.b("\u1a6d\u196fᕱᱳɵ", num)))
				{
					num2 = 8;
					continue;
				}
				return TextWrappingStyle.Tight;
			case 8:
				num2 = 9;
				continue;
			case 9:
				if (!(A_0 == ClipboardData.b("\u1a6dᡯq\u1b73\u0375ίቹ", num)))
				{
					num2 = 10;
					continue;
				}
				return TextWrappingStyle.Through;
			case 10:
				num2 = 6;
				continue;
			case 11:
				num2 = 7;
				continue;
			case 12:
				num2 = 3;
				continue;
			}
			IL_004D:
			if (A_0 != null)
			{
				num2 = 5;
				continue;
			}
			return TextWrappingStyle.InFrontOfText;
			goto IL_004D;
		}
		return TextWrappingStyle.Tight;
		IL_0069:
		return TextWrappingStyle.InFrontOfText;
		IL_0142:
		if (false)
		{
		}
		return TextWrappingStyle.Square;
	}

	// Token: 0x06001F05 RID: 7941 RVA: 0x001FC4A8 File Offset: 0x001FB4A8
	private TextWrappingType ᜣ(string A_0)
	{
		int num = 8;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_009F:
			num2 = 0;
			break;
		default:
			if (false)
			{
			}
			num2 = 4;
			break;
		}
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 1;
				continue;
			case 1:
				if (!(A_0 == ClipboardData.b("ᱭ\u196fᕱᱳɵ", num)))
				{
					num2 = 3;
					continue;
				}
				return TextWrappingType.Right;
			case 2:
				if (true)
				{
				}
				num2 = 6;
				continue;
			case 3:
				num2 = 5;
				continue;
			case 5:
				goto IL_0077;
			case 6:
				goto IL_0089;
			}
			if (A_0 == null)
			{
				break;
			}
			num2 = 2;
		}
		IL_0077:
		return TextWrappingType.Both;
		IL_0089:
		if (!(A_0 == ClipboardData.b("ɭᕯᑱs", num)))
		{
			goto IL_009F;
		}
		return TextWrappingType.Left;
	}

	// Token: 0x06001F06 RID: 7942 RVA: 0x001FC590 File Offset: 0x001FB590
	internal void ᜐ(XmlReader A_0, IDocumentObject A_1)
	{
		int num = 5;
		switch (0)
		{
		default:
			for (;;)
			{
				TextBox textBox = A_1 as TextBox;
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 22;
						continue;
					case 1:
					{
						ITable table;
						if (table.Rows.Count <= 0)
						{
							num2 = 18;
							continue;
						}
						goto IL_0352;
					}
					case 2:
						goto IL_0352;
					case 3:
						num2 = 15;
						continue;
					case 4:
						if (A_0.NodeType != XmlNodeType.EndElement)
						{
							num2 = 24;
							continue;
						}
						return;
					case 5:
					{
						ITable table;
						if (textBox.Body.Items.Contains(table))
						{
							num2 = 14;
							continue;
						}
						goto IL_0352;
					}
					case 6:
					{
						if (A_0.IsEmptyElement)
						{
							num2 = 25;
							continue;
						}
						string localName = A_0.LocalName;
						A_0.Read();
						num2 = 16;
						continue;
					}
					case 7:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 20;
							continue;
						}
						A_0.Read();
						num2 = 17;
						continue;
					case 8:
						return;
					case 9:
						goto IL_01E1;
					case 10:
					{
						string localName2;
						if (!(localName2 == ClipboardData.b("᭪", num)))
						{
							num2 = 23;
							continue;
						}
						IParagraph paragraph = textBox.Body.AddParagraph();
						this.ᜐ(A_0, paragraph.Items);
						num2 = 2;
						continue;
					}
					case 11:
					{
						string localName;
						if (!(A_0.LocalName != localName))
						{
							num2 = 8;
							continue;
						}
						goto IL_02E1;
					}
					case 12:
					{
						string localName2;
						if (!(localName2 == ClipboardData.b("Ὢཬ\u036e", num)))
						{
							num2 = 3;
							continue;
						}
						ITable table = textBox.Body.AddTable();
						this.ᜅ(A_0, table as Table);
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					case 13:
						goto IL_0352;
					case 14:
					{
						ITable table;
						textBox.Body.Items.Remove(table);
						num2 = 13;
						continue;
					}
					case 15:
					{
						string localName2;
						if (!(localName2 == ClipboardData.b("ᡪ६\u1b6e", num)))
						{
							num2 = 0;
							continue;
						}
						spr\u2215 spr_u = textBox.Body.ᜐ();
						this.ᜁ(A_0, spr_u as spr\u1AE7);
						num2 = 21;
						continue;
					}
					case 16:
						goto IL_01E1;
					case 17:
						goto IL_018B;
					case 18:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02E1;
						}
						if (false)
						{
						}
						num2 = 5;
						continue;
					case 19:
					{
						string localName2;
						if ((localName2 = A_0.LocalName) != null)
						{
							num2 = 26;
							continue;
						}
						goto IL_0352;
					}
					case 20:
						num2 = 19;
						continue;
					case 21:
						goto IL_0352;
					case 22:
						goto IL_0352;
					case 23:
						num2 = 12;
						continue;
					case 24:
						num2 = 11;
						continue;
					case 25:
						return;
					case 26:
						num2 = 10;
						continue;
					case 27:
						goto IL_018B;
					}
					break;
					IL_018B:
					this.ᜀ(A_0);
					num2 = 9;
					continue;
					IL_01E1:
					num2 = 4;
					continue;
					IL_02E1:
					num2 = 7;
					continue;
					IL_0352:
					A_0.Read();
					num2 = 27;
				}
			}
			return;
		}
	}

	// Token: 0x06001F07 RID: 7943 RVA: 0x001FC938 File Offset: 0x001FB938
	private void ᜃ(XmlReader A_0, TextBox A_1)
	{
		int num = 11;
		for (;;)
		{
			string attribute = A_0.GetAttribute(ClipboardData.b("ɰݲ\u0c74᭶ᱸ", num));
			int num2 = 8;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (attribute.Contains(ClipboardData.b("ᵰቲ\u0c74ᡶ౸\u0f7a偼\u197e\ued80\uec82\uf284붆\ue188\ue48aﾌ\ue68e\ueb90ﲒﮔ\ue396\uf898\uf79a난\uf69e얠욢쪤삦\udba8쪪\uddac잮\ud8b0킲", num)))
					{
						num2 = 11;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01A8;
					default:
						if (false)
						{
						}
						num2 = 10;
						continue;
					}
					break;
				case 1:
					A_1.Format.LayoutFlowAlt = TextDirection.RightToLeftRotated;
					num2 = 2;
					continue;
				case 2:
					goto IL_018C;
				case 3:
					goto IL_00BD;
				case 4:
					return;
				case 5:
					if (attribute.Contains(ClipboardData.b("ᵰቲ\u0c74ᡶ౸\u0f7a偼\u197e\ued80\uec82\uf284붆ﾈ\uee8aﾌﮎ\uf890\uf092\uf494ﮖꊘ\uf69a\uee9c\uf09e負쾢쒤\udea6욨\udeaa\ud9ac芮ힰ\udfb2\udab4삶钸\udaba톼쮾\ufbc0ꇂ\uaac4돆뷈\ua4caꃌ\ue2ceꗐ볒\uf8d4ꏖ뛘ꯚ", num)))
					{
						num2 = 12;
						continue;
					}
					num2 = 0;
					continue;
				case 6:
					goto IL_0122;
				case 7:
					if (attribute.Contains(ClipboardData.b("ᵰቲ\u0c74ᡶ౸\u0f7a偼\u197e\ued80\uec82\uf284붆ﾈ\uee8aﾌﮎ\uf890\uf092\uf494ﮖ뒘\uf29a列爵캠쒢\ud7a4욦\ud9a8쎪쒬첮", num)))
					{
						num2 = 1;
						continue;
					}
					return;
				case 8:
					if (attribute == null)
					{
						num2 = 4;
						continue;
					}
					num2 = 9;
					continue;
				case 9:
					if (attribute.Contains(ClipboardData.b("ᱰr\u1a74婶ὸቺॼ剾\uf280\ueb82\ue484\uf786\uec88Ꚋ歷\ue08e벐\ue792\uf094\uef96\ued98ꆚ\ue99c", num)))
					{
						num2 = 6;
						continue;
					}
					num2 = 5;
					continue;
				case 10:
					if (attribute.Contains(ClipboardData.b("ᵰቲ\u0c74ᡶ౸\u0f7a偼\u197e\ued80\uec82\uf284붆ﾈ\uee8aﾌﮎ\uf890\uf092\uf494ﮖ", num)))
					{
						num2 = 3;
						continue;
					}
					if (true)
					{
					}
					num2 = 7;
					continue;
				case 11:
					goto IL_00EE;
				case 12:
					goto IL_01E4;
				}
				break;
			}
		}
		return;
		IL_00BD:
		A_1.Format.LayoutFlowAlt = TextDirection.RightToLeft;
		return;
		IL_00EE:
		goto IL_01A8;
		IL_0122:
		A_1.Format.IsFitTextToShape = true;
		return;
		IL_018C:
		return;
		IL_01A8:
		A_1.Format.LayoutFlowAlt = TextDirection.TopToBottomRotated;
		return;
		IL_01E4:
		A_1.Format.LayoutFlowAlt = TextDirection.LeftToRightRotated;
	}

	// Token: 0x06001F08 RID: 7944 RVA: 0x001FCB2C File Offset: 0x001FBB2C
	private void ᜂ(XmlReader A_0, TextBox A_1)
	{
		int num = 11;
		switch (0)
		{
		default:
			for (;;)
			{
				string text = A_0.GetAttribute(ClipboardData.b("ᡰᵲٴቶ൸", num));
				int num2 = 6;
				for (;;)
				{
					int num3;
					float num5;
					switch (num2)
					{
					case 0:
						goto IL_0191;
					case 1:
						if (num3 == 2)
						{
							num2 = 10;
							continue;
						}
						num2 = 15;
						continue;
					case 2:
						if (num3 == 1)
						{
							num2 = 12;
							continue;
						}
						num2 = 1;
						continue;
					case 3:
						return;
					case 4:
						goto IL_0112;
					case 5:
						goto IL_0112;
					case 6:
					{
						if (text == null)
						{
							num2 = 18;
							continue;
						}
						text = text.Replace(ClipboardData.b("ᱰṲ", num), string.Empty);
						string[] array = text.Split(new char[] { ',' });
						num3 = 0;
						int num4 = array.Length;
						num2 = 9;
						continue;
					}
					case 7:
					{
						int num4;
						if (num3 >= num4)
						{
							num2 = 3;
							continue;
						}
						num2 = 16;
						continue;
					}
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0218;
						default:
						{
							if (false)
							{
							}
							string[] array;
							num5 = this.ᜢ(array[num3]);
							num2 = 14;
							continue;
						}
						}
						break;
					case 9:
						goto IL_0191;
					case 10:
						A_1.Format.InternalMargin.ᜃ(num5);
						if (true)
						{
						}
						num2 = 4;
						continue;
					case 11:
						A_1.Format.InternalMargin.ᜀ(num5);
						num2 = 13;
						continue;
					case 12:
						A_1.Format.InternalMargin.ᜁ(num5);
						num2 = 19;
						continue;
					case 13:
						goto IL_0112;
					case 14:
						if (num3 == 0)
						{
							num2 = 17;
							continue;
						}
						num2 = 2;
						continue;
					case 15:
						if (num3 == 3)
						{
							num2 = 11;
							continue;
						}
						goto IL_0112;
					case 16:
					{
						string[] array;
						if (!(array[num3] == string.Empty))
						{
							num2 = 8;
							continue;
						}
						goto IL_0112;
					}
					case 17:
						goto IL_0218;
					case 18:
						return;
					case 19:
						goto IL_0112;
					}
					break;
					IL_0112:
					num3++;
					num2 = 0;
					continue;
					IL_0191:
					num2 = 7;
					continue;
					IL_0218:
					A_1.Format.InternalMargin.ᜂ(num5);
					num2 = 5;
				}
			}
			return;
		}
	}

	// Token: 0x06001F09 RID: 7945 RVA: 0x001FCDC8 File Offset: 0x001FBDC8
	private float ᜢ(string A_0)
	{
		int num = 3;
		int num2 = 5;
		float num3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return num3;
			case 1:
				A_0 = A_0.Replace(ClipboardData.b("hժ", num), string.Empty);
				num3 = (float)spr\u1C39.ᜁ().ᜀ(Convert.ToDouble(A_0), PrintUnits.Inch, PrintUnits.Point);
				num2 = 7;
				continue;
			case 2:
			{
				if (A_0.EndsWith(ClipboardData.b("hժ", num)))
				{
					num2 = 1;
					continue;
				}
				if (true)
				{
				}
				float num4 = float.Parse(A_0, NumberStyles.Float, CultureInfo.InvariantCulture);
				num3 = (float)spr\u1C39.ᜁ().ᜀ((double)num4, PrintUnits.Millimeter, PrintUnits.Point);
				num2 = 6;
				continue;
			}
			case 3:
				if (A_0.EndsWith(ClipboardData.b("ᥨὪ", num)))
				{
					goto IL_015B;
				}
				num2 = 2;
				continue;
			case 4:
				A_0 = A_0.Replace(ClipboardData.b("ᥨὪ", num), string.Empty);
				num3 = float.Parse(A_0, NumberStyles.Float, CultureInfo.InvariantCulture);
				num2 = 0;
				continue;
			case 6:
				return num3;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_015B;
				default:
					goto IL_00A7;
				}
				break;
			case 8:
				goto IL_0055;
			}
			if (A_0 == string.Empty)
			{
				num2 = 8;
				continue;
			}
			num3 = float.MaxValue;
			num2 = 3;
			continue;
			IL_015B:
			num2 = 4;
		}
		IL_0055:
		return 0f;
		IL_00A7:
		if (false)
		{
		}
		return num3;
	}

	// Token: 0x06001F0A RID: 7946 RVA: 0x001FCF78 File Offset: 0x001FBF78
	private void ᜁ(XmlReader A_0, TextBox A_1)
	{
		int num = 19;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00B8:
			num2 = 3;
			break;
		case 1:
			goto IL_0029;
		default:
			goto IL_0029;
		}
		string attribute;
		string attribute2;
		for (;;)
		{
			IL_0031:
			switch (num2)
			{
			case 0:
				goto IL_0095;
			case 1:
				goto IL_00B5;
			case 2:
				A_1.Format.LineDashing = this.ᜡ(attribute);
				num2 = 0;
				continue;
			case 3:
				if (true)
				{
				}
				A_1.Format.LineStyle = this.ᜠ(attribute2);
				num2 = 5;
				continue;
			case 4:
				if (attribute != null)
				{
					num2 = 2;
					continue;
				}
				goto IL_0095;
			case 5:
				goto IL_0093;
			}
			goto IL_004F;
			IL_0095:
			attribute2 = A_0.GetAttribute(ClipboardData.b("ᕸቺ፼\u1a7e\uf280\uf782ﲄ\ueb86\uec88", num));
			num2 = 1;
		}
		IL_0093:
		return;
		IL_00B5:
		if (attribute2 != null)
		{
			goto IL_00B8;
		}
		return;
		IL_0029:
		if (false)
		{
		}
		IL_004F:
		attribute = A_0.GetAttribute(ClipboardData.b("ᵸ\u1a7a\u0e7c\u177e\uf280\uf782ﲄ\ueb86\uec88", num));
		num2 = 4;
		goto IL_0031;
	}

	// Token: 0x06001F0B RID: 7947 RVA: 0x001FD074 File Offset: 0x001FC074
	private LineDashing ᜡ(string A_0)
	{
		int num = 5;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					num2 = 7;
					continue;
				}
				break;
			case 1:
				num2 = 6;
				continue;
			case 2:
				spr᧓.\u1758 = new Dictionary<string, int>(7)
				{
					{
						ClipboardData.b("婪䵬幮", num),
						0
					},
					{
						ClipboardData.b("ཪɬ\u1b6e", num),
						1
					},
					{
						ClipboardData.b("ཪ౬ᱮᥰ", num),
						2
					},
					{
						ClipboardData.b("ཪ౬ᱮᥰ㝲\u1a74Ͷ", num),
						3
					},
					{
						ClipboardData.b("ݪɬŮᙰ㝲ᑴѶᅸ", num),
						4
					},
					{
						ClipboardData.b("ݪɬŮᙰ㝲ᑴѶᅸ㽺ቼ\u0b7e", num),
						5
					},
					{
						ClipboardData.b("ݪɬŮᙰ㝲ᑴѶᅸ㽺ቼ\u0b7e얀\uec82\uf184", num),
						6
					}
				};
				num2 = 5;
				continue;
			case 4:
				if (spr᧓.\u1758 == null)
				{
					num2 = 2;
					continue;
				}
				goto IL_016E;
			case 5:
				goto IL_016E;
			case 6:
			{
				int num3;
				switch (num3)
				{
				case 0:
				case 1:
					return LineDashing.Dot;
				case 2:
					return LineDashing.DashGEL;
				case 3:
					return LineDashing.DashDot;
				case 4:
					return LineDashing.LongDashGEL;
				case 5:
					return LineDashing.LongDashDotGEL;
				case 6:
					return LineDashing.LongDashDotDotGEL;
				default:
					num2 = 0;
					continue;
				}
				break;
			}
			case 7:
				goto IL_016C;
			case 8:
			{
				int num3;
				if (spr᧓.\u1758.TryGetValue(A_0, out num3))
				{
					num2 = 1;
					continue;
				}
				return LineDashing.Solid;
			}
			case 9:
				if (true)
				{
				}
				num2 = 4;
				continue;
			}
			if (A_0 != null)
			{
				num2 = 9;
				continue;
			}
			return LineDashing.Solid;
			IL_016E:
			num2 = 8;
		}
		return LineDashing.DashDot;
		IL_016C:
		return LineDashing.Solid;
	}

	// Token: 0x06001F0C RID: 7948 RVA: 0x001FD258 File Offset: 0x001FC258
	private TextBoxLineStyle ᜠ(string A_0)
	{
		int num = 9;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!(A_0 == ClipboardData.b("\u1b6eᥰ\u1a72᭴⍶ᅸቺṼᑾ", num)))
				{
					num2 = 4;
					continue;
				}
				return TextBoxLineStyle.ThinThick;
			case 1:
				if (A_0 == ClipboardData.b("\u1b6eᥰ\u1a72ᙴᱶ\u2d78፺ᑼᅾ", num))
				{
					return TextBoxLineStyle.ThickThin;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return TextBoxLineStyle.Triple;
				default:
					if (false)
					{
					}
					num2 = 6;
					continue;
				}
				break;
			case 2:
				num2 = 9;
				continue;
			case 3:
				if (!(A_0 == ClipboardData.b("\u1b6eᥰ\u1a72᭴⍶ᅸቺ፼", num)))
				{
					num2 = 8;
					continue;
				}
				return TextBoxLineStyle.Double;
			case 4:
				if (true)
				{
				}
				num2 = 1;
				continue;
			case 5:
				num2 = 3;
				continue;
			case 6:
				num2 = 10;
				continue;
			case 8:
				num2 = 0;
				continue;
			case 9:
				goto IL_0061;
			case 10:
				if (!(A_0 == ClipboardData.b("\u1b6eᥰ\u1a72ᙴᱶ㭸Ṻॼࡾ\ue480\ue682\ueb84펆\ue188\ue28a\ue38c", num)))
				{
					num2 = 2;
					continue;
				}
				return TextBoxLineStyle.Triple;
			}
			if (A_0 == null)
			{
				return TextBoxLineStyle.Simple;
			}
			num2 = 5;
		}
		return TextBoxLineStyle.ThinThick;
		IL_0061:
		return TextBoxLineStyle.Simple;
	}

	// Token: 0x06001F0D RID: 7949 RVA: 0x001FD3BC File Offset: 0x001FC3BC
	private void ᜃ(XmlReader A_0, IDocumentObject A_1)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			TextBox textBox;
			for (;;)
			{
				IL_0060:
				textBox = A_1 as TextBox;
				string text = A_0.GetAttribute(ClipboardData.b("rŴ\u0e76ᕸṺ", num));
				int num2 = 3;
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
						int num3;
						switch (num2)
						{
						case 0:
						{
							int num4;
							if (num3 >= num4)
							{
								num2 = 7;
								continue;
							}
							string[] array2;
							string[] array = this.\u171D(array2[num3]);
							num2 = 8;
							continue;
						}
						case 1:
						{
							string[] array;
							this.ᜀ(textBox, array[0], array[1]);
							goto IL_0147;
						}
						case 2:
							goto IL_0093;
						case 3:
						{
							if (text == null)
							{
								num2 = 5;
								continue;
							}
							text = text.Trim();
							char[] array3 = new char[] { ';' };
							string[] array2 = text.Split(array3);
							string[] array = new string[2];
							num3 = 0;
							int num4 = array2.Length;
							num2 = 4;
							continue;
						}
						case 4:
							if (true)
							{
							}
							goto IL_00D2;
						case 5:
							return;
						case 6:
							goto IL_00D2;
						case 7:
							goto IL_00F0;
						case 8:
						{
							string[] array;
							if (array != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_0093;
						}
						}
						goto IL_0060;
						IL_0093:
						num3++;
						num2 = 6;
						continue;
						IL_00D2:
						num2 = 0;
						continue;
					}
					}
					IL_0147:
					num2 = 2;
				}
			}
			return;
			IL_00F0:
			this.ᜀ(A_0, textBox);
			return;
		}
		}
	}

	// Token: 0x06001F0E RID: 7950 RVA: 0x001FD534 File Offset: 0x001FC534
	private void ᜀ(XmlReader A_0, TextBox A_1)
	{
		int num = 2;
		switch (0)
		{
		default:
			for (;;)
			{
				string attribute = A_0.GetAttribute(ClipboardData.b("᭧ṩṫŭ\u1b6f\u1771\u1773\u1975ᑷᕹ\u0e7b", num));
				int num2 = 10;
				for (;;)
				{
					string attribute2;
					string attribute3;
					string attribute4;
					string attribute5;
					string attribute6;
					switch (num2)
					{
					case 0:
						return;
					case 1:
						A_1.Format.FillColor = Color.Empty;
						num2 = 11;
						continue;
					case 2:
						A_1.Format.LineWidth = this.ᜟ(attribute2);
						num2 = 13;
						continue;
					case 3:
						num2 = 16;
						continue;
					case 4:
						goto IL_02A0;
					case 5:
						if (attribute3 != null)
						{
							num2 = 6;
							continue;
						}
						goto IL_02A0;
					case 6:
						num2 = 17;
						continue;
					case 7:
						if (attribute4 != null)
						{
							num2 = 19;
							continue;
						}
						goto IL_0228;
					case 8:
						goto IL_00C7;
					case 9:
						A_1.Format.LineColor = this.ᜃ(attribute);
						num2 = 8;
						continue;
					case 10:
						if (attribute != null)
						{
							num2 = 9;
							continue;
						}
						goto IL_00C7;
					case 11:
						goto IL_0228;
					case 12:
						if (attribute2 != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_0121;
					case 13:
						if (true)
						{
						}
						goto IL_0121;
					case 14:
						goto IL_0153;
					case 15:
						if (attribute5 != null)
						{
							num2 = 3;
							continue;
						}
						return;
					case 16:
						A_1.Format.IsAllowInCell = !(attribute5 == ClipboardData.b("\u0e67", num));
						num2 = 0;
						continue;
					case 17:
						A_1.Format.NoLine = attribute3 == ClipboardData.b("\u0e67", num);
						num2 = 4;
						continue;
					case 18:
						if (attribute6 == ClipboardData.b("\u0e67", num))
						{
							num2 = 1;
							continue;
						}
						goto IL_01A4;
					case 19:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0153;
						default:
							if (false)
							{
							}
							A_1.Format.FillEfects.Color = this.ᜃ(attribute4);
							A_1.Format.FillEfects.Type = BackgroundType.Color;
							num2 = 21;
							continue;
						}
						break;
					case 20:
						if (attribute6 != null)
						{
							num2 = 14;
							continue;
						}
						goto IL_01A4;
					case 21:
						goto IL_0228;
					}
					break;
					IL_00C7:
					attribute2 = A_0.GetAttribute(ClipboardData.b("᭧ṩṫŭ\u1b6f\u1771ͳ፵ᅷᵹᑻ\u0a7d", num));
					num2 = 12;
					continue;
					IL_0121:
					attribute6 = A_0.GetAttribute(ClipboardData.b("\u0e67\u0369kɭᕯᙱ", num));
					num2 = 20;
					continue;
					IL_0153:
					num2 = 18;
					continue;
					IL_01A4:
					attribute4 = A_0.GetAttribute(ClipboardData.b("\u0e67\u0369kɭ፯ᵱᡳ\u1975\u0a77", num));
					num2 = 7;
					continue;
					IL_0228:
					attribute3 = A_0.GetAttribute(ClipboardData.b("᭧ṩṫŭ\u1b6f\u1771\u1073", num));
					num2 = 5;
					continue;
					IL_02A0:
					attribute5 = A_0.GetAttribute(ClipboardData.b("१٩kŭݯ\u1b71\u1a73ᕵᵷᙹၻ", num), ClipboardData.b("ᵧᡩɫ呭\u036fᅱᱳ፵ᕷ᭹\u0f7b卽\ued7f\ueb81\ue783\uf485\ue787黎\ue38b\ue88d\ue48f뾑\uf793秊\uf597ꂙ\uf39b\uf89d욟쮡잣쎥銧얩쪫좭\ud9af톱톳", num));
					num2 = 15;
				}
			}
			return;
		}
	}

	// Token: 0x06001F0F RID: 7951 RVA: 0x001FD874 File Offset: 0x001FC874
	private float ᜟ(string A_0)
	{
		int num = 5;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_014A;
			case 1:
				goto IL_023A;
			case 2:
				if (A_0.EndsWith(ClipboardData.b("ࡪl", num)))
				{
					num2 = 0;
					continue;
				}
				goto IL_027B;
			case 3:
				goto IL_0062;
			case 5:
				goto IL_01A4;
			case 6:
				if (true)
				{
				}
				if (A_0.EndsWith(ClipboardData.b("٪l", num)))
				{
					num2 = 7;
					continue;
				}
				num2 = 8;
				continue;
			case 7:
				goto IL_0116;
			case 8:
				if (A_0.EndsWith(ClipboardData.b("᭪ᕬ", num)))
				{
					num2 = 1;
					continue;
				}
				num2 = 9;
				continue;
			case 9:
				if (A_0.EndsWith(ClipboardData.b("ɪ\u036c", num)))
				{
					num2 = 5;
					continue;
				}
				num2 = 2;
				continue;
			}
			if (A_0.EndsWith(ClipboardData.b("᭪ᥬ", num)))
			{
				num2 = 3;
			}
			else
			{
				num2 = 6;
			}
		}
		IL_0062:
		goto IL_014C;
		IL_0116:
		A_0 = A_0.Replace(ClipboardData.b("٪l", num), string.Empty);
		float num3 = float.Parse(A_0, NumberStyles.Float, CultureInfo.InvariantCulture);
		return (float)spr\u1C39.ᜁ().ᜀ((double)num3, PrintUnits.Millimeter, PrintUnits.Point);
		IL_014A:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_014C:
			A_0 = A_0.Replace(ClipboardData.b("᭪ᥬ", num), string.Empty);
			return float.Parse(A_0, NumberStyles.Float, CultureInfo.InvariantCulture);
		default:
			if (false)
			{
			}
			A_0 = A_0.Replace(ClipboardData.b("ࡪl", num), string.Empty);
			num3 = float.Parse(A_0, NumberStyles.Float, CultureInfo.InvariantCulture);
			return (float)spr\u1C39.ᜁ().ᜀ((double)num3, PrintUnits.Centimeter, PrintUnits.Point);
		}
		IL_01A4:
		A_0 = A_0.Replace(ClipboardData.b("ɪ\u036c", num), string.Empty);
		num3 = float.Parse(A_0, NumberStyles.Float, CultureInfo.InvariantCulture);
		return (float)spr\u1C39.ᜁ().ᜀ((double)num3, PrintUnits.Inch, PrintUnits.Point);
		IL_023A:
		A_0 = A_0.Replace(ClipboardData.b("᭪ᕬ", num), string.Empty);
		num3 = float.Parse(A_0, NumberStyles.Float, CultureInfo.InvariantCulture);
		return (float)spr\u1C39.ᜁ().ᜀ((double)num3, PrintUnits.Pixel, PrintUnits.Point);
		IL_027B:
		num3 = float.Parse(A_0, NumberStyles.Float, CultureInfo.InvariantCulture);
		return num3 / 12700f;
	}

	// Token: 0x06001F10 RID: 7952 RVA: 0x001FDB18 File Offset: 0x001FCB18
	private void ᜀ(TextBox A_0, string A_1, string A_2)
	{
		int num = 19;
		int num2 = 9;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				spr᧓.\u1759 = new Dictionary<string, int>(12)
				{
					{
						ClipboardData.b("ᑸ\u1a7a\u0f7c\u187e\ue880\ued82ꢄ\ueb86\uec88\ued8a歷", num),
						0
					},
					{
						ClipboardData.b("ᑸ\u1a7a\u0f7c\u187e\ue880\ued82ꢄ\uf386\ue688ﮊ", num),
						1
					},
					{
						ClipboardData.b("\u0e78ቺ\u197c\u0b7e\ue980", num),
						2
					},
					{
						ClipboardData.b("ᅸṺᑼ\u187e\ue980\uf782", num),
						3
					},
					{
						ClipboardData.b("\u0378噺ᑼᅾ\ue580\ue682ﶄ", num),
						4
					},
					{
						ClipboardData.b("ᑸࡺቼ剾\uf180\uec82\uf684\uee86ﶈ\ue28a\ue28c\ue18e벐ﮒ杖\ue596\uf098\ue19a\uf29c\uf19e햠슢즤", num),
						5
					},
					{
						ClipboardData.b("ᑸࡺቼ剾\uf180\uec82\uf684\uee86ﶈ\ue28a\ue28c\ue18e벐\ue592\uf094\ue596\ued98\uf29aﺜﺞ춠", num),
						6
					},
					{
						ClipboardData.b("ᑸࡺቼ剾\uf180\uec82\uf684\uee86ﶈ\ue28a\ue28c\ue18e벐\ue592\uf094\ue596\ued98\uf29aﺜﺞ춠躢\ud7a4슦얨쪪\ud9ac욮잰횲", num),
						7
					},
					{
						ClipboardData.b("ᑸࡺቼ剾\uf180\uec82\uf684\uee86ﶈ\ue28a\ue28c\ue18e벐ﮒ杖\ue596\uf098\ue19a\uf29c\uf19e햠슢즤誦\udba8캪솬캮얰\udab2쎴튶", num),
						8
					},
					{
						ClipboardData.b("ᑸࡺቼ剾\ued80\ue682\ue384\uf386ꒈﮊ\ue88cﶎ\uf290\uf692ﮔ\ue396", num),
						9
					},
					{
						ClipboardData.b("ᑸࡺቼ剾\uf580\uec82\uf584ꪆ麗\uee8aﾌ\uec8e\uf490ﶒ\ue194", num),
						10
					},
					{
						ClipboardData.b("\u0f78噺ॼ\u1a7e呂\uf782ꢄ\ue686\ue788\ue88a\ue58c\ue08e\ue390", num),
						11
					}
				};
				num2 = 12;
				continue;
			case 1:
				goto IL_0224;
			case 2:
				num2 = 1;
				continue;
			case 3:
			{
				int num3;
				if (spr᧓.\u1759.TryGetValue(A_1, out num3))
				{
					num2 = 11;
					continue;
				}
				goto IL_03A6;
			}
			case 4:
				if (spr᧓.\u1759 == null)
				{
					num2 = 0;
					continue;
				}
				goto IL_019F;
			case 5:
				goto IL_02DD;
			case 6:
				num2 = 4;
				continue;
			case 7:
			{
				int num3;
				switch (num3)
				{
				case 0:
					goto IL_0229;
				case 1:
					goto IL_023C;
				case 2:
					goto IL_024F;
				case 3:
					goto IL_0262;
				case 4:
				{
					int num4 = int.Parse(A_2, NumberStyles.Integer, CultureInfo.InvariantCulture);
					A_0.Format.OrderIndex = num4;
					num2 = 8;
					continue;
				}
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_030F;
					}
					break;
				case 6:
					goto IL_0328;
				case 7:
					goto IL_033B;
				case 8:
					goto IL_034E;
				case 9:
					goto IL_0361;
				case 10:
					goto IL_037A;
				case 11:
					goto IL_0393;
				}
				num2 = 2;
				continue;
			}
			case 8:
			{
				int num4;
				A_0.Format.IsBelowText = num4 <= 0;
				num2 = 10;
				continue;
			}
			case 9:
				if (true)
				{
				}
				break;
			case 10:
				if (A_0.Format.IsBelowText)
				{
					num2 = 5;
					continue;
				}
				goto IL_02EC;
			case 11:
				num2 = 7;
				continue;
			case 12:
				goto IL_019F;
			}
			if (A_1 != null)
			{
				num2 = 6;
				continue;
			}
			break;
			IL_019F:
			num2 = 3;
		}
		IL_0224:
		goto IL_03A6;
		IL_0229:
		A_0.Format.HorizontalPosition = this.ᜄ(A_2);
		return;
		IL_023C:
		A_0.Format.VerticalPosition = this.ᜄ(A_2);
		return;
		IL_024F:
		A_0.Format.Width = this.ᜄ(A_2);
		return;
		IL_0262:
		A_0.Format.Height = this.ᜄ(A_2);
		return;
		IL_02DD:
		A_0.Format.TextWrappingStyle = TextWrappingStyle.Behind;
		return;
		IL_02EC:
		A_0.Format.TextWrappingStyle = TextWrappingStyle.InFrontOfText;
		return;
		IL_030F:
		if (false)
		{
		}
		A_0.Format.HorizontalAlignment = this.\u171B(A_2);
		return;
		IL_0328:
		A_0.Format.VerticalAlignment = this.\u1719(A_2);
		return;
		IL_033B:
		A_0.Format.VerticalOrigin = this.\u1718(A_2);
		return;
		IL_034E:
		A_0.Format.HorizontalOrigin = this.\u171A(A_2);
		return;
		IL_0361:
		A_0.Format.HorizontalRelativePercent = this.ᜄ(A_2) / 10f;
		return;
		IL_037A:
		A_0.Format.VerticalRelativePercent = this.ᜄ(A_2) / 10f;
		return;
		IL_0393:
		A_0.Format.TextAnchor = this.\u171E(A_2);
		return;
		IL_03A6:
		A_0.Format.DocxStyleProps.Add(A_1 + ClipboardData.b("䍸", num) + A_2);
	}

	// Token: 0x06001F11 RID: 7953 RVA: 0x001FDEF0 File Offset: 0x001FCEF0
	private ShapeVerticalAlignment \u171E(string A_0)
	{
		int num = 2;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 4;
				continue;
			case 1:
				if (!(A_0 == ClipboardData.b("է\u0369\u086b੭ᱯ\u1771", num)))
				{
					num2 = 0;
					continue;
				}
				return ShapeVerticalAlignment.Center;
			case 3:
				num2 = 1;
				continue;
			case 4:
				if (!(A_0 == ClipboardData.b("ᱧթᱫ", num)))
				{
					num2 = 8;
					continue;
				}
				return ShapeVerticalAlignment.Top;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0045;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num2 = 6;
					continue;
				}
				break;
			case 6:
				goto IL_007D;
			case 7:
				if (!(A_0 == ClipboardData.b("੧թᡫ\u1a6dὯά", num)))
				{
					num2 = 5;
					continue;
				}
				return ShapeVerticalAlignment.Bottom;
			case 8:
				num2 = 7;
				continue;
			}
			goto IL_003D;
			IL_0045:
			num2 = 3;
			continue;
			IL_003D:
			if (A_0 != null)
			{
				goto IL_0045;
			}
			return ShapeVerticalAlignment.None;
		}
		return ShapeVerticalAlignment.Center;
		IL_007D:
		return ShapeVerticalAlignment.None;
	}

	// Token: 0x06001F12 RID: 7954 RVA: 0x001FE01C File Offset: 0x001FD01C
	private string[] \u171D(string A_0)
	{
		int num = 18;
		if (true)
		{
		}
		A_0 = A_0.Replace(ClipboardData.b("ࡷ\u0e79", num), string.Empty);
		char[] array = new char[] { ':' };
		string[] array2 = A_0.Split(array);
		if (array2.Length == 2)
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
				return array2;
			}
		}
		return null;
	}

	// Token: 0x06001F13 RID: 7955 RVA: 0x001FE09C File Offset: 0x001FD09C
	private Spire.Doc.Documents.Converters.ShapeType ᜀ(MemoryStream A_0)
	{
		int num = 11;
		switch (0)
		{
		default:
			for (;;)
			{
				XmlReader xmlReader = spr\u23D7.ᜀ(A_0);
				int num2 = 16;
				for (;;)
				{
					string text;
					bool flag;
					string text2;
					string text3;
					string text4;
					string text5;
					bool flag2;
					bool flag3;
					switch (num2)
					{
					case 0:
						if (spr᧓.\u175A == null)
						{
							num2 = 62;
							continue;
						}
						goto IL_056D;
					case 1:
						if (xmlReader.NodeType == XmlNodeType.Element)
						{
							num2 = 36;
							continue;
						}
						goto IL_02D5;
					case 2:
						if (!(text == ClipboardData.b("剰Ⱳ൴䝶䥸䭺䵼⁾\uf580놂떄떆", num)))
						{
							num2 = 21;
							continue;
						}
						return Spire.Doc.Documents.Converters.ShapeType.TextboxShape;
					case 3:
					{
						string localName;
						int num3;
						if (spr᧓.\u175A.TryGetValue(localName, out num3))
						{
							num2 = 50;
							continue;
						}
						goto IL_02D5;
					}
					case 4:
						if (xmlReader.LocalName != ClipboardData.b("ɰ\u1b72ᑴݶᱸ", num))
						{
							num2 = 32;
							continue;
						}
						goto IL_06EE;
					case 5:
						num2 = 55;
						continue;
					case 6:
						if (flag)
						{
							num2 = 37;
							continue;
						}
						goto IL_02AB;
					case 7:
						goto IL_02D5;
					case 8:
						if (text2 != null)
						{
							num2 = 39;
							continue;
						}
						goto IL_06A7;
					case 9:
						num2 = 18;
						continue;
					case 10:
						num2 = 48;
						continue;
					case 11:
						if (text3 != null)
						{
							num2 = 47;
							continue;
						}
						goto IL_0608;
					case 12:
						num2 = 20;
						continue;
					case 13:
						num2 = 40;
						continue;
					case 14:
						return Spire.Doc.Documents.Converters.ShapeType.PictureShape;
					case 15:
						if (flag)
						{
							num2 = 13;
							continue;
						}
						goto IL_07D6;
					case 16:
						if (xmlReader.LocalName != ClipboardData.b("Ű\u1a72ᙴͶ", num))
						{
							num2 = 61;
							continue;
						}
						goto IL_06EE;
					case 17:
						if (!flag)
						{
							num2 = 52;
							continue;
						}
						goto IL_04B1;
					case 18:
						if (!flag)
						{
							num2 = 14;
							continue;
						}
						goto IL_059F;
					case 19:
						goto IL_02D5;
					case 20:
						if (text4 == ClipboardData.b("\u2e70୲䕴䝶䥸䭺≼\u0b7e뚀뚂", num))
						{
							num2 = 28;
							continue;
						}
						goto IL_059F;
					case 21:
						goto IL_02AB;
					case 22:
						goto IL_07D1;
					case 23:
						if (text == ClipboardData.b("剰Ⱳ൴䝶䥸䭺䵼⁾\uf580뒂낄", num))
						{
							num2 = 5;
							continue;
						}
						goto IL_059F;
					case 24:
						if (text4 != null)
						{
							num2 = 10;
							continue;
						}
						goto IL_059F;
					case 25:
						num2 = 0;
						continue;
					case 26:
						goto IL_05BD;
					case 27:
						goto IL_02D5;
					case 28:
						num2 = 23;
						continue;
					case 29:
						goto IL_06A7;
					case 30:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_05BD;
						default:
							if (false)
							{
							}
							if (text == ClipboardData.b("剰Ⱳ൴䝶䥸䭺䵼⁾\uf580뒂낄", num))
							{
								num2 = 54;
								continue;
							}
							goto IL_04B1;
						}
						break;
					case 31:
						if (text5 != null)
						{
							num2 = 41;
							continue;
						}
						goto IL_0853;
					case 32:
						goto IL_0333;
					case 33:
					{
						string localName;
						if ((localName = xmlReader.LocalName) != null)
						{
							num2 = 25;
							continue;
						}
						goto IL_02D5;
					}
					case 34:
						goto IL_056D;
					case 35:
						num2 = 11;
						continue;
					case 36:
						num2 = 33;
						continue;
					case 37:
						num2 = 2;
						continue;
					case 38:
						if (this.ᜎ.ContainsKey(text5))
						{
							num2 = 56;
							continue;
						}
						goto IL_0853;
					case 39:
						num2 = 53;
						continue;
					case 40:
						if (flag2)
						{
							num2 = 22;
							continue;
						}
						goto IL_07D6;
					case 41:
						num2 = 38;
						continue;
					case 42:
						goto IL_02D5;
					case 43:
						goto IL_02D5;
					case 44:
						if (text3.StartsWith(ClipboardData.b("♰ᱲݴ፶⥸ቺṼ\u0b7e\uf480\uf182\ue084킆\ue888ﾊ\ue88cﶎﲐ\uf292\ue794ﲖ", num)))
						{
							num2 = 63;
							continue;
						}
						goto IL_0608;
					case 45:
					{
						int num3;
						switch (num3)
						{
						case 0:
							return Spire.Doc.Documents.Converters.ShapeType.GroupedShape;
						case 1:
							return Spire.Doc.Documents.Converters.ShapeType.OleObject;
						case 2:
							text = xmlReader.GetAttribute(ClipboardData.b("հੲմቶ", num));
							text3 = xmlReader.GetAttribute(ClipboardData.b("ᡰ\u1772", num));
							num2 = 43;
							continue;
						case 3:
						case 4:
							flag = true;
							num2 = 7;
							continue;
						case 5:
							flag2 = true;
							num2 = 27;
							continue;
						case 6:
							text4 = xmlReader.GetAttribute(ClipboardData.b("ᡰ\u1772", num));
							num2 = 19;
							continue;
						case 7:
							flag3 = true;
							text5 = xmlReader.GetAttribute(ClipboardData.b("ᡰ\u1772", num), ClipboardData.b("ᥰݲŴݶ䍸呺剼౾\ue280\ueb82\ue084\uea86\ue888\uf88aꎌ\ue08e\ue190\uf692ﮔ\uef96\uf498\uf79aﮜ\uf09e펠캢쒤펦\udaa8薪슬\uddae횰鲲\udab4톶\udfb8튺\udebc\udabe藀곂ꛄ닆\ua4c8껊ꏌ믎ﻐ\ue1d2\ue5d4\ue7d6\uefd8\uf4da꿜뫞跠苢釤軦蛨藪黬蟮飰菲蛴", num));
							text2 = xmlReader.GetAttribute(ClipboardData.b("ᥰŲ\u1074ᅶ", num), ClipboardData.b("ᥰݲŴݶ䍸呺剼౾\ue280\ueb82\ue084\uea86\ue888\uf88aꎌ\ue08e\ue190\uf692ﮔ\uef96\uf498\uf79aﮜ\uf09e펠캢쒤펦\udaa8薪슬\uddae횰鲲\udab4톶\udfb8튺\udebc\udabe藀곂ꛄ닆\ua4c8껊ꏌ믎ﻐ\ue1d2\ue5d4\ue7d6\uefd8\uf4da꿜뫞跠苢釤軦蛨藪黬蟮飰菲蛴", num));
							num2 = 46;
							continue;
						case 8:
						case 9:
							return Spire.Doc.Documents.Converters.ShapeType.XmlParagraphItem;
						default:
							num2 = 49;
							continue;
						}
						break;
					}
					case 46:
						goto IL_02D5;
					case 47:
						num2 = 51;
						continue;
					case 48:
						if (text != null)
						{
							num2 = 12;
							continue;
						}
						goto IL_059F;
					case 49:
						num2 = 42;
						continue;
					case 50:
						num2 = 45;
						continue;
					case 51:
						if (!text3.StartsWith(ClipboardData.b("ⅰᱲɴቶ\u0b78⭺ᅼ\u0a7e\uf280풂\ue484\uf386\uec88力삌\uee8e\ue390\uf892\uda94\uf596\uf398ﺚﺜ\ueb9e", num)))
						{
							num2 = 59;
							continue;
						}
						return Spire.Doc.Documents.Converters.ShapeType.WatermarkShape;
					case 52:
						return Spire.Doc.Documents.Converters.ShapeType.PictureShape;
					case 53:
						if (!(text2 != string.Empty))
						{
							num2 = 29;
							continue;
						}
						return Spire.Doc.Documents.Converters.ShapeType.PictureShape;
					case 54:
						num2 = 17;
						continue;
					case 55:
						if (flag3)
						{
							num2 = 9;
							continue;
						}
						goto IL_059F;
					case 56:
						goto IL_073E;
					case 57:
						goto IL_02D5;
					case 58:
						if (!xmlReader.Read())
						{
							num2 = 35;
							continue;
						}
						num2 = 1;
						continue;
					case 59:
						num2 = 44;
						continue;
					case 60:
						if (text4 == null)
						{
							num2 = 26;
							continue;
						}
						goto IL_04B1;
					case 61:
						num2 = 4;
						continue;
					case 62:
						spr᧓.\u175A = new Dictionary<string, int>(10)
						{
							{
								ClipboardData.b("ᙰŲ\u1a74ɶॸ", num),
								0
							},
							{
								ClipboardData.b("㹰㽲ぴ㡶᭸ᅺ\u187c᱾\uf580", num),
								1
							},
							{
								ClipboardData.b("ɰ\u1b72ᑴݶᱸ", num),
								2
							},
							{
								ClipboardData.b("հᙲ൴Ͷ᭸ᑺռ", num),
								3
							},
							{
								ClipboardData.b("ͰᙲᙴͶ", num),
								4
							},
							{
								ClipboardData.b("հ୲\u1774\u0f76㩸ᑺ፼\u0b7e\ue480\ued82\uf184", num),
								5
							},
							{
								ClipboardData.b("ɰ\u1b72ᑴݶᱸ\u0f7aѼ\u0f7e\ue480", num),
								6
							},
							{
								ClipboardData.b("ᡰṲᑴၶᱸὺᱼ\u0b7e\ue080", num),
								7
							},
							{
								ClipboardData.b("Ͱᱲt\u1976ᵸॺ\u187c᱾\uf580", num),
								8
							},
							{
								ClipboardData.b("Ṱղᑴ᭶", num),
								9
							}
						};
						num2 = 34;
						continue;
					case 63:
						goto IL_06A5;
					}
					break;
					IL_02AB:
					num2 = 15;
					continue;
					IL_02D5:
					num2 = 58;
					continue;
					IL_04B1:
					num2 = 8;
					continue;
					IL_056D:
					num2 = 3;
					continue;
					IL_059F:
					num2 = 60;
					continue;
					IL_05BD:
					num2 = 30;
					continue;
					IL_0608:
					num2 = 6;
					continue;
					IL_06A7:
					num2 = 31;
					continue;
					IL_06EE:
					text3 = null;
					text = null;
					text4 = null;
					text5 = null;
					text2 = null;
					flag3 = false;
					flag = false;
					flag2 = false;
					num2 = 57;
					continue;
					IL_07D6:
					num2 = 24;
				}
			}
			return Spire.Doc.Documents.Converters.ShapeType.GroupedShape;
			IL_0333:
			throw new XmlException(ClipboardData.b("Ű\u1a72ᙴͶ౸ॺ\u187c彾\uf280\ueb82\ue484\uf786\uec88ꮊ\ue88c\ue38e\uf490ﺒ\uf094練\ued98", num));
			IL_06A5:
			return Spire.Doc.Documents.Converters.ShapeType.WatermarkShape;
			IL_073E:
			return Spire.Doc.Documents.Converters.ShapeType.PictureShape;
			IL_07D1:
			return Spire.Doc.Documents.Converters.ShapeType.TextboxShape;
			IL_0853:
			if (true)
			{
			}
			return Spire.Doc.Documents.Converters.ShapeType.XmlParagraphItem;
		}
	}

	// Token: 0x06001F14 RID: 7956 RVA: 0x001FE908 File Offset: 0x001FD908
	private ParagraphBase ᜀ(XmlReader A_0, ParagraphItemCollection A_1, ref MemoryStream A_2)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 71;
			XmlReader xmlReader;
			DocPicture docPicture;
			for (;;)
			{
				string attribute4;
				string attribute7;
				bool flag3;
				string attribute10;
				bool flag5;
				bool flag6;
				bool flag7;
				bool flag8;
				switch (num2)
				{
				case 0:
					if (xmlReader.NodeType == XmlNodeType.Element)
					{
						num2 = 64;
						continue;
					}
					xmlReader.Read();
					num2 = 85;
					continue;
				case 1:
					goto IL_08F8;
				case 2:
					goto IL_058F;
				case 3:
					goto IL_0BE9;
				case 4:
					goto IL_09AB;
				case 5:
				{
					MemoryStream memoryStream = this.ᜢ(xmlReader);
					this.ᜀ(memoryStream, docPicture);
					num2 = 1;
					continue;
				}
				case 6:
					goto IL_0985;
				case 7:
					num2 = 29;
					continue;
				case 8:
				{
					string attribute = xmlReader.GetAttribute(ClipboardData.b("ᅥ", num));
					string attribute2 = xmlReader.GetAttribute(ClipboardData.b("եէ\u1a69\u086b", num));
					bool flag = false;
					xmlReader.Read();
					num2 = 24;
					continue;
				}
				case 9:
				{
					string attribute2;
					if (attribute2 != null)
					{
						num2 = 54;
						continue;
					}
					goto IL_088F;
				}
				case 10:
					goto IL_0985;
				case 11:
					goto IL_0D2C;
				case 12:
				{
					string text;
					docPicture.Borders.Color = this.ᜃ(text);
					string attribute3;
					docPicture.Borders.ColorShemeName = attribute3;
					num2 = 52;
					continue;
				}
				case 13:
					if (!this.ᜋ.StartsWith(ClipboardData.b("\u0e65൧୩\u086b୭ɯ", num)))
					{
						num2 = 62;
						continue;
					}
					goto IL_027F;
				case 14:
					goto IL_0A0D;
				case 15:
					goto IL_065D;
				case 16:
					goto IL_01E2;
				case 17:
				{
					bool flag;
					if (flag)
					{
						num2 = 35;
						continue;
					}
					goto IL_088F;
				}
				case 18:
					num2 = 34;
					continue;
				case 19:
					if (!this.ᜋ.StartsWith(ClipboardData.b("eݧթᡫ୭ɯ", num)))
					{
						num2 = 74;
						continue;
					}
					goto IL_027F;
				case 20:
					goto IL_0985;
				case 21:
				{
					bool flag;
					if (flag)
					{
						num2 = 40;
						continue;
					}
					goto IL_0CBB;
				}
				case 22:
					goto IL_0985;
				case 23:
				{
					bool flag;
					if (flag)
					{
						num2 = 66;
						continue;
					}
					goto IL_0985;
				}
				case 24:
					goto IL_058F;
				case 25:
					docPicture.CropFromRight = float.Parse(attribute4, NumberStyles.Float, CultureInfo.InvariantCulture) / 100000f;
					num2 = 3;
					continue;
				case 26:
					num2 = 59;
					continue;
				case 27:
				{
					string localName;
					if (!(localName == ClipboardData.b("ࡥݧⱩիɭᱯ", num)))
					{
						num2 = 84;
						continue;
					}
					bool flag = false;
					num2 = 22;
					continue;
				}
				case 28:
					if (xmlReader.NodeType == XmlNodeType.Element)
					{
						num2 = 31;
						continue;
					}
					xmlReader.Read();
					num2 = 58;
					continue;
				case 29:
				{
					string attribute5;
					if (attribute5.Trim().Length > 0)
					{
						num2 = 57;
						continue;
					}
					goto IL_065D;
				}
				case 30:
				{
					string attribute6;
					if (attribute6 != null)
					{
						num2 = 42;
						continue;
					}
					goto IL_0985;
				}
				case 31:
				{
					bool flag2 = this.ᜄ(xmlReader, A_1);
					xmlReader = spr\u23D7.ᜀ(A_2);
					num2 = 49;
					continue;
				}
				case 32:
				{
					string attribute;
					docPicture.Borders.LineWidth = Convert.ToSingle(attribute) / 12700f;
					num2 = 50;
					continue;
				}
				case 33:
					num2 = 27;
					continue;
				case 34:
					if (attribute4.Trim().Length > 0)
					{
						num2 = 25;
						continue;
					}
					goto IL_0BE9;
				case 35:
					goto IL_0CDA;
				case 36:
					num2 = 63;
					continue;
				case 37:
					if (attribute7.Trim().Length > 0)
					{
						num2 = 65;
						continue;
					}
					goto IL_0D2C;
				case 38:
				{
					string attribute8;
					Image image = this.ᜀ(attribute8, flag3, false);
					num2 = 97;
					continue;
				}
				case 39:
				{
					string localName;
					if (!(localName == ClipboardData.b("ᕥݧ٩ի੭㙯\u1b71ᡳ\u1a75", num)))
					{
						num2 = 56;
						continue;
					}
					bool flag = true;
					docPicture.Borders.BorderType = BorderStyle.Single;
					docPicture.Borders.LineWidth = 0.5f;
					num2 = 6;
					continue;
				}
				case 40:
					xmlReader.Read();
					num2 = 2;
					continue;
				case 41:
				{
					string attribute3;
					if (attribute3 != null)
					{
						num2 = 53;
						continue;
					}
					goto IL_0985;
				}
				case 42:
					num2 = 23;
					continue;
				case 43:
					if (attribute7 != null)
					{
						num2 = 68;
						continue;
					}
					goto IL_0D2C;
				case 44:
					num2 = 79;
					continue;
				case 45:
					if (attribute4 != null)
					{
						num2 = 18;
						continue;
					}
					goto IL_0BE9;
				case 46:
				{
					string attribute9;
					this.ᜀ(docPicture, attribute9, flag3, false);
					num2 = 88;
					continue;
				}
				case 47:
					if (attribute10 != null)
					{
						num2 = 44;
						continue;
					}
					goto IL_0A0D;
				case 48:
					num2 = 67;
					continue;
				case 49:
					goto IL_0D03;
				case 50:
					goto IL_07F9;
				case 51:
					num2 = 20;
					continue;
				case 52:
					goto IL_0985;
				case 53:
					num2 = 70;
					continue;
				case 54:
				{
					string attribute2;
					docPicture.Borders.BorderType = this.ᜊ(attribute2);
					num2 = 87;
					continue;
				}
				case 55:
				{
					string attribute5 = xmlReader.GetAttribute(ClipboardData.b("ѥ", num));
					num2 = 89;
					continue;
				}
				case 56:
					num2 = 77;
					continue;
				case 57:
				{
					string attribute5;
					docPicture.CropFromBottom = float.Parse(attribute5, NumberStyles.Float, CultureInfo.InvariantCulture) / 100000f;
					num2 = 15;
					continue;
				}
				case 58:
					goto IL_0A47;
				case 59:
				{
					string localName;
					if (!(localName == ClipboardData.b("ᕥ୧ɩ५\u036dᕯㅱᡳѵ", num)))
					{
						num2 = 36;
						continue;
					}
					string attribute3 = xmlReader.GetAttribute(ClipboardData.b("ၥ१٩", num));
					num2 = 41;
					continue;
				}
				case 60:
					goto IL_0A47;
				case 61:
				{
					bool flag;
					if (flag)
					{
						num2 = 12;
						continue;
					}
					goto IL_0985;
				}
				case 62:
					num2 = 19;
					continue;
				case 63:
				{
					string localName;
					if (!(localName == ClipboardData.b("ᕥ\u1a67൩\u0e6b\u2d6dᱯq", num)))
					{
						num2 = 51;
						continue;
					}
					string attribute6 = xmlReader.GetAttribute(ClipboardData.b("ၥ१٩", num));
					num2 = 30;
					continue;
				}
				case 64:
				{
					bool flag4 = this.\u1718(xmlReader);
					num2 = 69;
					continue;
				}
				case 65:
					docPicture.CropFromTop = float.Parse(attribute7, NumberStyles.Float, CultureInfo.InvariantCulture) / 100000f;
					num2 = 11;
					continue;
				case 66:
				{
					string attribute6;
					docPicture.Borders.Color = this.ᜃ(attribute6);
					num2 = 10;
					continue;
				}
				case 67:
					if (!(xmlReader.LocalName != ClipboardData.b("\u0a65٧", num)))
					{
						num2 = 96;
						continue;
					}
					num2 = 73;
					continue;
				case 68:
					num2 = 37;
					continue;
				case 69:
				{
					bool flag4;
					if (flag4)
					{
						num2 = 82;
						continue;
					}
					goto IL_0D85;
				}
				case 70:
				{
					string attribute3;
					if (this.ᜄ.ColorScheme.ContainsKey(attribute3))
					{
						num2 = 75;
						continue;
					}
					goto IL_0985;
				}
				case 72:
					if (true)
					{
					}
					flag5 = false;
					goto IL_04F0;
				case 73:
				{
					string localName;
					if ((localName = xmlReader.LocalName) != null)
					{
						num2 = 33;
						continue;
					}
					goto IL_0985;
				}
				case 74:
					num2 = 72;
					continue;
				case 75:
				{
					string attribute3;
					string text = this.ᜄ.ColorScheme[attribute3];
					num2 = 61;
					continue;
				}
				case 76:
					goto IL_0985;
				case 77:
				{
					string localName;
					if (!(localName == ClipboardData.b("ť\u1a67୩\u086b⡭\u196fṱᡳ", num)))
					{
						num2 = 26;
						continue;
					}
					bool flag = true;
					docPicture.Borders.BorderType = BorderStyle.Single;
					docPicture.Borders.LineWidth = 0.5f;
					num2 = 76;
					continue;
				}
				case 78:
					if (xmlReader.NodeType == XmlNodeType.Element)
					{
						num2 = 48;
						continue;
					}
					goto IL_0CBB;
				case 79:
					if (attribute10.Trim().Length > 0)
					{
						num2 = 83;
						continue;
					}
					goto IL_0A0D;
				case 80:
					goto IL_08C4;
				case 81:
					if (flag6)
					{
						num2 = 5;
						continue;
					}
					goto IL_08F8;
				case 82:
				{
					docPicture = new DocPicture(this.ᜄ);
					xmlReader.ReadToFollowing(ClipboardData.b("ѥѧ\u0369ᱫ", num), ClipboardData.b("\u0e65ᱧṩᱫ呭彯嵱ݳᕵၷόᅻώ\uf37f겁\ueb83\uf685\ued87\ue489\uf48b\ue38dﲏ\uf491ﮓ\ue495\uf597ﮙ\ue89b\ued9d躟춡횣솥螧캩\udeab쾭잯\udbb1\udab3통햷횹鎻貽\uf0bf\uf2c1\uf2c3\ue9c5ꗇꯉꗋꃍ", num));
					string attribute9 = xmlReader.GetAttribute(ClipboardData.b("\u0365էࡩ५੭", num), ClipboardData.b("\u0e65ᱧṩᱫ呭彯嵱ݳᕵၷόᅻώ\uf37f겁\ueb83\uf685\ued87\ue489\uf48b\ue38dﲏ\uf491ﮓ\ue495\uf597ﮙ\ue89b\ued9d躟춡횣솥螧얩쪫좭\ud9af톱톳\uf2b5ힷ\ud9b9즻펽ꖿ곁냃\ue9c5難韛ﳋ\uf8cdￏꃑ뇓뫕맗껙뗛뇝軟釡賣迥飧駩", num));
					string attribute8 = xmlReader.GetAttribute(ClipboardData.b("\u0a65ŧѩݫ", num), ClipboardData.b("\u0e65ᱧṩᱫ呭彯嵱ݳᕵၷόᅻώ\uf37f겁\ueb83\uf685\ued87\ue489\uf48b\ue38dﲏ\uf491ﮓ\ue495\uf597ﮙ\ue89b\ued9d躟춡횣솥螧얩쪫좭\ud9af톱톳\uf2b5ힷ\ud9b9즻펽ꖿ곁냃\ue9c5難韛ﳋ\uf8cdￏꃑ뇓뫕맗껙뗛뇝軟釡賣迥飧駩", num));
					num2 = 13;
					continue;
				}
				case 83:
					docPicture.CropFromLeft = float.Parse(attribute10, NumberStyles.Float, CultureInfo.InvariantCulture) / 100000f;
					num2 = 14;
					continue;
				case 84:
					num2 = 39;
					continue;
				case 85:
					goto IL_0D03;
				case 86:
					flag5 = true;
					goto IL_04F0;
				case 87:
					goto IL_088F;
				case 88:
					goto IL_09AB;
				case 89:
				{
					string attribute5;
					if (attribute5 != null)
					{
						num2 = 7;
						continue;
					}
					goto IL_065D;
				}
				case 90:
				{
					string attribute;
					if (attribute != null)
					{
						num2 = 32;
						continue;
					}
					goto IL_07F9;
				}
				case 91:
					if (flag7)
					{
						num2 = 8;
						continue;
					}
					goto IL_088F;
				case 92:
					if (!flag8)
					{
						goto IL_0D2C;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0CDA;
					default:
						if (false)
						{
						}
						num2 = 55;
						continue;
					}
					break;
				case 93:
				{
					Image image;
					docPicture.LoadImage(image);
					num2 = 4;
					continue;
				}
				case 94:
				{
					string attribute9;
					if (attribute9 != null)
					{
						num2 = 46;
						continue;
					}
					num2 = 98;
					continue;
				}
				case 95:
				{
					bool flag2;
					if (flag2)
					{
						num2 = 80;
						continue;
					}
					goto IL_0A04;
				}
				case 96:
					goto IL_0CBB;
				case 97:
				{
					Image image;
					if (image != null)
					{
						num2 = 93;
						continue;
					}
					goto IL_09A9;
				}
				case 98:
				{
					string attribute8;
					if (attribute8 != null)
					{
						num2 = 38;
						continue;
					}
					goto IL_065B;
				}
				}
				if (A_0.LocalName != ClipboardData.b("ɥ\u1a67୩\u1b6bݭṯᕱ", num))
				{
					num2 = 16;
					continue;
				}
				A_2 = this.ᜢ(A_0);
				xmlReader = spr\u23D7.ᜀ(A_2);
				num2 = 60;
				continue;
				IL_027F:
				num2 = 86;
				continue;
				IL_04F0:
				flag3 = flag5;
				num2 = 94;
				continue;
				IL_058F:
				num2 = 78;
				continue;
				IL_065D:
				attribute10 = xmlReader.GetAttribute(ClipboardData.b("\u0a65", num));
				num2 = 47;
				continue;
				IL_07F9:
				num2 = 9;
				continue;
				IL_088F:
				xmlReader.Close();
				A_2.Position = 0L;
				xmlReader = spr\u23D7.ᜀ(A_2);
				num2 = 95;
				continue;
				IL_08F8:
				A_2.Position = 0L;
				xmlReader = spr\u23D7.ᜀ(A_2);
				flag8 = xmlReader.ReadToFollowing(ClipboardData.b("ᕥ\u1a67३㹫୭፯ٱ", num), ClipboardData.b("\u0e65ᱧṩᱫ呭彯嵱ݳᕵၷόᅻώ\uf37f겁\ueb83\uf685\ued87\ue489\uf48b\ue38dﲏ\uf491ﮓ\ue495\uf597ﮙ\ue89b\ued9d躟춡횣솥螧캩\udeab쾭잯\udbb1\udab3통햷횹鎻貽\uf0bf\uf2c1\uf2c3\ue9c5ꗇꯉꗋꃍ", num));
				num2 = 92;
				continue;
				IL_0985:
				num2 = 21;
				continue;
				IL_09AB:
				A_2.Position = 0L;
				xmlReader = spr\u23D7.ᜀ(A_2);
				flag6 = xmlReader.ReadToFollowing(ClipboardData.b("եѧᡩ⽫٭ᅯᱱ፳፵", num), ClipboardData.b("\u0e65ᱧṩᱫ呭彯嵱ݳᕵၷόᅻώ\uf37f겁\ueb83\uf685\ued87\ue489\uf48b\ue38dﲏ\uf491ﮓ\ue495\uf597ﮙ\ue89b\ued9d躟춡횣솥螧캩\udeab쾭잯\udbb1\udab3통햷횹鎻貽\uf0bf\uf2c1\uf2c3\ue9c5ꗇꯉꗋꃍ", num));
				num2 = 81;
				continue;
				IL_0A0D:
				attribute4 = xmlReader.GetAttribute(ClipboardData.b("ᑥ", num));
				num2 = 45;
				continue;
				IL_0A47:
				num2 = 28;
				continue;
				IL_0BE9:
				attribute7 = xmlReader.GetAttribute(ClipboardData.b("ብ", num));
				num2 = 43;
				continue;
				IL_0CBB:
				num2 = 17;
				continue;
				IL_0CDA:
				num2 = 90;
				continue;
				IL_0D03:
				num2 = 0;
				continue;
				IL_0D2C:
				A_2.Position = 0L;
				xmlReader = spr\u23D7.ᜀ(A_2);
				flag7 = xmlReader.ReadToFollowing(ClipboardData.b("\u0a65٧", num), ClipboardData.b("\u0e65ᱧṩᱫ呭彯嵱ݳᕵၷόᅻώ\uf37f겁\ueb83\uf685\ued87\ue489\uf48b\ue38dﲏ\uf491ﮓ\ue495\uf597ﮙ\ue89b\ued9d躟춡횣솥螧캩\udeab쾭잯\udbb1\udab3통햷횹鎻貽\uf0bf\uf2c1\uf2c3\ue9c5ꗇꯉꗋꃍ", num));
				num2 = 91;
			}
			IL_01E2:
			throw new XmlException(ClipboardData.b("≥\u1a67୩\u1b6bݭṯᕱ味፵ᑷόᅻ᭽\uee7f\uf681", num));
			IL_065B:
			return null;
			IL_08C4:
			this.ᜀ(this.ᜄ(xmlReader, docPicture), A_1);
			FieldMark fieldMark = new FieldMark(this.ᜄ, FieldMarkType.FieldEnd);
			this.ᜀ(fieldMark, A_1);
			return null;
			IL_09A9:
			return null;
			IL_0A04:
			return this.ᜄ(xmlReader, docPicture);
			IL_0D85:
			A_2.Position = 0L;
			return this.ᜃ(A_2);
		}
		}
	}

	// Token: 0x06001F15 RID: 7957 RVA: 0x001FF6AC File Offset: 0x001FE6AC
	private void ᜀ(MemoryStream A_0, IDocumentObject A_1)
	{
		int num = 10;
		switch (0)
		{
		default:
			for (;;)
			{
				IL_003C:
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_013D:
					num2 = 6;
					break;
				case 1:
					goto IL_005C;
				default:
					goto IL_005C;
				}
				XmlReader xmlReader;
				bool flag2;
				for (;;)
				{
					IL_0019:
					switch (num2)
					{
					case 0:
					{
						bool flag;
						if (flag)
						{
							num2 = 5;
							continue;
						}
						return;
					}
					case 1:
						return;
					case 2:
						goto IL_013A;
					case 3:
						if (A_1 is DocPicture)
						{
							num2 = 4;
							continue;
						}
						return;
					case 4:
						flag2 = xmlReader.ReadToFollowing(ClipboardData.b("፯ṱٳ≵\u1777", num), ClipboardData.b("ᡯٱsٵ䉷啹卻ൽ\ue37f\uea81\ue183\ueb85\ue987黎ꊋ\ue18d\ue08f\uf791望\uee95\uf597\uf699瀞\uf19d튟쾡얣튥\udba7蒩쎫\udcad\ud7af鶱킳쒵\ud9b7춹햻킽ꞿ꿁\ua8c3\ue9c5難韛ﳋ\uf8cdￏ뿑뗓뿕뛗", num));
						num2 = 2;
						continue;
					case 5:
					{
						string attribute = xmlReader.GetAttribute(ClipboardData.b("ٯ፱ᡳ", num));
						(A_1 as DocPicture).Chromakey = this.ᜃ(attribute);
						num2 = 1;
						continue;
					}
					case 6:
					{
						bool flag = xmlReader.ReadToFollowing(ClipboardData.b("\u036fq፳ᑵ㭷ᙹ\u0e7b", num), ClipboardData.b("ᡯٱsٵ䉷啹卻ൽ\ue37f\uea81\ue183\ueb85\ue987黎ꊋ\ue18d\ue08f\uf791望\uee95\uf597\uf699瀞\uf19d튟쾡얣튥\udba7蒩쎫\udcad\ud7af鶱킳쒵\ud9b7춹햻킽ꞿ꿁\ua8c3\ue9c5難韛ﳋ\uf8cdￏ뿑뗓뿕뛗", num));
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					}
					goto IL_003C;
				}
				IL_013A:
				if (flag2)
				{
					goto IL_013D;
				}
				break;
				IL_005C:
				if (false)
				{
				}
				xmlReader = spr\u23D7.ᜀ(A_0);
				num2 = 3;
				goto IL_0019;
			}
			return;
		}
	}

	// Token: 0x06001F16 RID: 7958 RVA: 0x001FF808 File Offset: 0x001FE808
	private bool ᜄ(XmlReader A_0, ParagraphItemCollection A_1)
	{
		int num = 15;
		for (;;)
		{
			A_0.ReadToFollowing(ClipboardData.b("ᵴ᭶ၸᕺᙼ㱾\ued80\uea82\ue684\uec86", num), ClipboardData.b("ᵴͶ൸\u0b7a䝼偾꺀\uf082\ue684\uef86\uec88\ue68a\uec8cﲎ뾐ﲒ\ue594\uf296\uf798\ue39a\uf09c\uf39e잠첢\ud7a4쪦좨\udfaa\udeac膮\udeb0솲튴颶\uddb8즺\udcbc좾\ua8c0귂ꋄ\uaac6ꗈ\ue4caￌￎ\ue1d0\ue5d2䀹뫖룘닚돜", num));
			if (A_0.LocalName == ClipboardData.b("ᵴ᭶ၸᕺᙼ㱾\ued80\uea82\ue684\uec86", num))
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_007B;
			}
		}
		if (true)
		{
		}
		this.ᜍ(A_0, A_1);
		return true;
		IL_007B:
		if (false)
		{
		}
		return false;
	}

	// Token: 0x06001F17 RID: 7959 RVA: 0x001FF898 File Offset: 0x001FE898
	private Image \u171C(string A_0)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			Image image;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0053;
				case 2:
					try
					{
						num2 = 9;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_01A9;
							case 1:
								goto IL_01A9;
							case 2:
								goto IL_01B5;
							case 3:
								if (A_0.StartsWith(ClipboardData.b("ŵ\u0f77൹", num)))
								{
									num2 = 8;
									continue;
								}
								num2 = 6;
								continue;
							case 4:
								A_0 = A_0.Replace(ClipboardData.b("ၵᅷᙹ\u197b䑽꽿궁", num), string.Empty);
								num2 = 5;
								continue;
							case 5:
								goto IL_0109;
							case 6:
								if (A_0.StartsWith(ClipboardData.b("ၵᅷᙹ\u197b䑽꽿궁", num)))
								{
									num2 = 4;
									continue;
								}
								goto IL_0109;
							case 7:
								num2 = 3;
								continue;
							case 8:
								goto IL_0151;
							}
							if (!A_0.StartsWith(ClipboardData.b("ṵ౷\u0e79౻", num)))
							{
								num2 = 7;
								continue;
							}
							goto IL_0151;
							IL_0109:
							image = Image.FromFile(A_0);
							num2 = 1;
							continue;
							IL_0151:
							HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(A_0);
							httpWebRequest.AllowWriteStreamBuffering = true;
							WebResponse response = httpWebRequest.GetResponse();
							Stream responseStream = response.GetResponseStream();
							image = Image.FromStream(responseStream);
							response.Close();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num2 = 0;
								continue;
							}
							IL_01A9:
							num2 = 2;
						}
						IL_01B5:
						goto IL_01E9;
					}
					catch
					{
						new FileLoadException(ClipboardData.b("㕵\u1977ᑹ孻\u0a7dꁿ\uee81\ueb83\ue785\uec87ꪉ\ue58b\ue38d\uf18f\uf591\uf193몕뢗\uf599\uf29b뺝풟쪡춣향袧\udfa9\udeab슭誯銱", num) + A_0);
						goto IL_01E9;
					}
					goto IL_01D4;
				}
				if (string.IsNullOrEmpty(A_0))
				{
					num2 = 0;
					continue;
				}
				IL_01D4:
				image = null;
				num2 = 2;
			}
			IL_0053:
			return null;
			IL_01E9:
			if (true)
			{
			}
			return image;
		}
		}
	}

	// Token: 0x06001F18 RID: 7960 RVA: 0x001FFAB4 File Offset: 0x001FEAB4
	private spr\u24D5 ᜃ(Stream A_0)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			spr\u24D5 spr_u24D;
			for (;;)
			{
				spr_u24D = new spr\u24D5(A_0, this.ᜄ);
				spr_u24D.ᜀ(this.\u1716);
				List<string> list = this.ᜂ(A_0);
				int num2 = 6;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
					{
						string text;
						DictionaryEntry dictionaryEntry;
						spr_u24D.ᜁ().Add(text, dictionaryEntry);
						num2 = 2;
						continue;
					}
					case 1:
						goto IL_00ED;
					case 2:
						goto IL_01E7;
					case 3:
					{
						DocPicture docPicture = new DocPicture(this.ᜄ);
						MemoryStream memoryStream;
						memoryStream.Position = 0L;
						XmlReader xmlReader = spr\u23D7.ᜀ(memoryStream);
						this.ᜉ(xmlReader, docPicture);
						DocPicture docPicture2 = docPicture;
						docPicture2.IsShape = true;
						this.ᜊ(xmlReader, docPicture);
						spr_u24D.ᜀ(docPicture2);
						num2 = 28;
						continue;
					}
					case 4:
					{
						string text;
						DictionaryEntry dictionaryEntry = this.ᜎ[text];
						num2 = 24;
						continue;
					}
					case 5:
					{
						string text;
						Dictionary<string, DictionaryEntry> dictionary;
						DictionaryEntry dictionaryEntry = dictionary[text];
						num2 = 22;
						continue;
					}
					case 6:
						if (list.Count > 0)
						{
							num2 = 26;
							continue;
						}
						return spr_u24D;
					case 7:
						num2 = 13;
						continue;
					case 8:
					{
						Spire.Doc.Documents.Converters.ShapeType shapeType;
						if (shapeType == Spire.Doc.Documents.Converters.ShapeType.PictureShape)
						{
							if (true)
							{
							}
							num2 = 3;
							continue;
						}
						return spr_u24D;
					}
					case 9:
						if (spr_u24D.ᜇ().Count > 0)
						{
							num2 = 21;
							continue;
						}
						return spr_u24D;
					case 10:
					{
						string text;
						if (this.ᜎ.ContainsKey(text))
						{
							num2 = 4;
							continue;
						}
						goto IL_0111;
					}
					case 11:
					{
						string text;
						if (!spr_u24D.ᜁ().ContainsKey(text))
						{
							num2 = 0;
							continue;
						}
						goto IL_01E7;
					}
					case 12:
					{
						this.ᜀ(spr_u24D, list);
						num3 = 0;
						int count = list.Count;
						num2 = 1;
						continue;
					}
					case 13:
					{
						XmlReader xmlReader2;
						if (xmlReader2.LocalName == ClipboardData.b("\u1a68\u036a౬Ὦᑰ", num))
						{
							num2 = 17;
							continue;
						}
						return spr_u24D;
					}
					case 14:
						num2 = 18;
						continue;
					case 15:
					{
						XmlReader xmlReader2;
						if (xmlReader2.ReadToFollowing(ClipboardData.b("\u1a68\u036a౬Ὦᑰ", num), ClipboardData.b("ᱨᥪ\u036c啮ɰ\u1072ᵴቶᑸ\u1a7a\u0e7c剾\uec80\uea82\ue684\uf586\ue688\uf88a\ue28c\ue98e\ue590뺒\uf694\uf896\uf498ꆚ\ueb9c\uf29e춠", num)))
						{
							num2 = 7;
							continue;
						}
						return spr_u24D;
					}
					case 16:
						goto IL_03B2;
					case 17:
					{
						XmlReader xmlReader2;
						MemoryStream memoryStream = this.ᜢ(xmlReader2);
						Spire.Doc.Documents.Converters.ShapeType shapeType = this.ᜀ(memoryStream);
						num2 = 8;
						continue;
					}
					case 18:
						if (this.ᜋ != string.Empty)
						{
							num2 = 16;
							continue;
						}
						goto IL_03E4;
					case 19:
					{
						XmlReader xmlReader2 = spr\u23D7.ᜀ(A_0);
						num2 = 9;
						continue;
					}
					case 20:
					{
						DictionaryEntry dictionaryEntry = default(DictionaryEntry);
						num2 = 27;
						continue;
					}
					case 21:
						num2 = 15;
						continue;
					case 22:
						goto IL_0111;
					case 23:
					{
						Dictionary<string, DictionaryEntry> dictionary;
						if (dictionary != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_0111;
					}
					case 24:
						goto IL_0111;
					case 25:
					{
						bool flag;
						if (!flag)
						{
							num2 = 20;
							continue;
						}
						goto IL_01E7;
					}
					case 26:
						num2 = 29;
						continue;
					case 27:
						if (this.ᜋ != null)
						{
							num2 = 14;
							continue;
						}
						goto IL_03E4;
					case 28:
						return spr_u24D;
					case 29:
						if (this.ᜎ != null)
						{
							num2 = 12;
							continue;
						}
						return spr_u24D;
					case 30:
					{
						int count;
						if (num3 >= count)
						{
							num2 = 19;
							continue;
						}
						string text = list[num3];
						bool flag = this.ᜀ(spr_u24D, text);
						num2 = 25;
						continue;
					}
					case 31:
						goto IL_00ED;
					}
					break;
					IL_00ED:
					num2 = 30;
					continue;
					IL_0111:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
					{
						IL_03B2:
						Dictionary<string, DictionaryEntry> dictionary = this.ᜅ(this.ᜋ);
						num2 = 23;
						continue;
					}
					default:
						if (false)
						{
						}
						num2 = 11;
						continue;
					}
					IL_01E7:
					num3++;
					num2 = 31;
					continue;
					IL_03E4:
					num2 = 10;
				}
			}
			return spr_u24D;
		}
		}
	}

	// Token: 0x06001F19 RID: 7961 RVA: 0x001FFF2C File Offset: 0x001FEF2C
	private spr\u24D5 ᜀ(XmlReader A_0, Stream A_1)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			spr\u24D5 spr_u24D;
			for (;;)
			{
				IL_00A3:
				spr_u24D = new spr\u24D5(A_1, this.ᜄ);
				spr_u24D.ᜀ(this.\u1716);
				List<string> list = this.ᜂ(A_1);
				for (;;)
				{
					IL_00C4:
					int num2 = 5;
					for (;;)
					{
						int num3;
						switch (num2)
						{
						case 0:
						{
							int count;
							if (num3 >= count)
							{
								num2 = 21;
								continue;
							}
							if (true)
							{
							}
							string text = list[num3];
							bool flag = this.ᜀ(spr_u24D, text);
							num2 = 16;
							continue;
						}
						case 1:
						{
							MemoryStream memoryStream = this.ᜢ(A_0);
							Spire.Doc.Documents.Converters.ShapeType shapeType = this.ᜀ(memoryStream);
							num2 = 4;
							continue;
						}
						case 2:
						{
							this.ᜀ(spr_u24D, list);
							num3 = 0;
							int count = list.Count;
							num2 = 28;
							continue;
						}
						case 3:
							if (A_0.ReadToFollowing(ClipboardData.b("ᥩѫ\u0f6do\u1771", num), ClipboardData.b("Ὡṫm䩯ű\u1773ṵᵷ\u1779ᵻൽ굿\uef81\ued83\ue585慎\ue589ﾋ\ue18d\uf68f\ue691릓\uf595\uf797\uf799ꚛ\ue89d춟캡", num)))
							{
								num2 = 22;
								continue;
							}
							return spr_u24D;
						case 4:
						{
							Spire.Doc.Documents.Converters.ShapeType shapeType;
							if (shapeType == Spire.Doc.Documents.Converters.ShapeType.PictureShape)
							{
								num2 = 8;
								continue;
							}
							return spr_u24D;
						}
						case 5:
							if (list.Count > 0)
							{
								num2 = 23;
								continue;
							}
							goto IL_0410;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00C4;
							default:
							{
								if (false)
								{
								}
								string text;
								if (this.ᜎ.ContainsKey(text))
								{
									num2 = 12;
									continue;
								}
								goto IL_0111;
							}
							}
							break;
						case 7:
						{
							string text;
							Dictionary<string, DictionaryEntry> dictionary;
							DictionaryEntry dictionaryEntry = dictionary[text];
							num2 = 9;
							continue;
						}
						case 8:
						{
							DocPicture docPicture = new DocPicture(this.ᜄ);
							MemoryStream memoryStream;
							memoryStream.Position = 0L;
							XmlReader xmlReader = spr\u23D7.ᜀ(memoryStream);
							this.ᜉ(xmlReader, docPicture);
							DocPicture docPicture2 = docPicture;
							docPicture2.IsShape = true;
							this.ᜊ(xmlReader, docPicture);
							spr_u24D.ᜀ(docPicture2);
							num2 = 24;
							continue;
						}
						case 9:
							goto IL_0111;
						case 10:
							num2 = 17;
							continue;
						case 11:
							if (this.ᜋ != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_03C5;
						case 12:
						{
							string text;
							DictionaryEntry dictionaryEntry = this.ᜎ[text];
							num2 = 26;
							continue;
						}
						case 13:
							if (this.ᜎ != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_0410;
						case 14:
							if (A_0.LocalName == ClipboardData.b("ᥩѫ\u0f6do\u1771", num))
							{
								num2 = 1;
								continue;
							}
							return spr_u24D;
						case 15:
							if (spr_u24D.ᜇ().Count > 0)
							{
								num2 = 25;
								continue;
							}
							return spr_u24D;
						case 16:
						{
							bool flag;
							if (!flag)
							{
								num2 = 30;
								continue;
							}
							goto IL_01CA;
						}
						case 17:
							if (this.ᜋ != string.Empty)
							{
								num2 = 27;
								continue;
							}
							goto IL_03C5;
						case 18:
						{
							string text;
							if (!spr_u24D.ᜁ().ContainsKey(text))
							{
								num2 = 19;
								continue;
							}
							goto IL_01CA;
						}
						case 19:
						{
							string text;
							DictionaryEntry dictionaryEntry;
							spr_u24D.ᜁ().Add(text, dictionaryEntry);
							num2 = 20;
							continue;
						}
						case 20:
							goto IL_01CA;
						case 21:
							goto IL_0410;
						case 22:
							num2 = 14;
							continue;
						case 23:
							num2 = 13;
							continue;
						case 24:
							return spr_u24D;
						case 25:
							num2 = 3;
							continue;
						case 26:
							goto IL_0111;
						case 27:
						{
							Dictionary<string, DictionaryEntry> dictionary = this.ᜅ(this.ᜋ);
							num2 = 29;
							continue;
						}
						case 28:
							goto IL_00ED;
						case 29:
						{
							Dictionary<string, DictionaryEntry> dictionary;
							if (dictionary != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_0111;
						}
						case 30:
						{
							DictionaryEntry dictionaryEntry = default(DictionaryEntry);
							num2 = 11;
							continue;
						}
						case 31:
							goto IL_00ED;
						}
						goto IL_00A3;
						IL_00ED:
						num2 = 0;
						continue;
						IL_0111:
						num2 = 18;
						continue;
						IL_01CA:
						num3++;
						num2 = 31;
						continue;
						IL_03C5:
						num2 = 6;
						continue;
						IL_0410:
						num2 = 15;
					}
				}
			}
			return spr_u24D;
		}
		}
	}

	// Token: 0x06001F1A RID: 7962 RVA: 0x00200398 File Offset: 0x001FF398
	private bool ᜀ(spr\u24D5 A_0, string A_1)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			sprᠾ sprᠾ;
			for (;;)
			{
				sprᠾ = null;
				int num2 = 5;
				for (;;)
				{
					bool flag;
					string text;
					switch (num2)
					{
					case 0:
						flag = true;
						goto IL_01F1;
					case 1:
						goto IL_0194;
					case 2:
					{
						if (this.\u1717().ContainsKey(text))
						{
							num2 = 12;
							continue;
						}
						byte[] array = this.ᜮ(text);
						num2 = 8;
						continue;
					}
					case 3:
					{
						byte[] array;
						if (array.Length > 0)
						{
							num2 = 16;
							continue;
						}
						goto IL_0095;
					}
					case 4:
						if (!A_0.ᜇ().ContainsKey(A_1))
						{
							num2 = 15;
							continue;
						}
						goto IL_025A;
					case 5:
						if (!this.ᜋ.StartsWith(ClipboardData.b("٭ᕯ፱\u1073፵\u0a77", num)))
						{
							num2 = 6;
							continue;
						}
						num2 = 0;
						continue;
					case 6:
						num2 = 11;
						continue;
					case 7:
						goto IL_00A1;
					case 8:
					{
						byte[] array;
						if (array != null)
						{
							num2 = 9;
							continue;
						}
						goto IL_0095;
					}
					case 9:
						num2 = 3;
						continue;
					case 10:
						num2 = 4;
						continue;
					case 11:
						flag = this.ᜋ.StartsWith(ClipboardData.b("\u086dὯᵱs፵\u0a77", num));
						goto IL_01F1;
					case 12:
					{
						sprᠾ = this.ᜄ.Images.ᜀ(this.\u1717()[text]);
						sprᠾ sprᠾ2 = sprᠾ;
						sprᠾ2.ᜂ(sprᠾ2.ᜅ() + 1);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A1;
						default:
							if (false)
							{
							}
							num2 = 14;
							continue;
						}
						break;
					}
					case 13:
						goto IL_0095;
					case 14:
						goto IL_0095;
					case 15:
						A_0.ᜇ().Add(A_1, sprᠾ);
						num2 = 1;
						continue;
					case 16:
					{
						byte[] array;
						sprᠾ = this.ᜄ.Images.ᜃ(array);
						this.\u1717().Add(text, sprᠾ.ᜀ());
						num2 = 13;
						continue;
					}
					}
					break;
					IL_0095:
					num2 = 7;
					continue;
					IL_00A1:
					if (sprᠾ != null)
					{
						num2 = 10;
						continue;
					}
					goto IL_025A;
					IL_01F1:
					bool flag2 = flag;
					text = this.ᜁ(A_1, flag2, false);
					if (true)
					{
					}
					num2 = 2;
				}
			}
			IL_0194:
			IL_025A:
			return sprᠾ != null;
		}
		}
	}

	// Token: 0x06001F1B RID: 7963 RVA: 0x00200608 File Offset: 0x001FF608
	private List<string> ᜂ(Stream A_0)
	{
		int num = 4;
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			List<string> list;
			for (;;)
			{
				A_0.Position = 0L;
				XmlReader xmlReader = spr\u23D7.ᜀ(A_0);
				list = new List<string>();
				bool flag = false;
				int num2 = 30;
				for (;;)
				{
					string text;
					string text2;
					switch (num2)
					{
					case 0:
						list.Add(text);
						num2 = 23;
						continue;
					case 1:
						list.Add(text2);
						num2 = 12;
						continue;
					case 2:
						return list;
					case 3:
						if (text2 != null)
						{
							num2 = 35;
							continue;
						}
						goto IL_0364;
					case 4:
						goto IL_00F3;
					case 5:
						goto IL_00F3;
					case 6:
						num2 = 21;
						continue;
					case 7:
						goto IL_00F3;
					case 8:
						goto IL_05E2;
					case 9:
						goto IL_0628;
					case 10:
						if (!string.IsNullOrEmpty(text))
						{
							num2 = 37;
							continue;
						}
						goto IL_04EA;
					case 11:
					{
						string localName;
						if ((localName = xmlReader.LocalName) != null)
						{
							num2 = 29;
							continue;
						}
						goto IL_00F3;
					}
					case 12:
						goto IL_0364;
					case 13:
						if (!string.IsNullOrEmpty(text))
						{
							num2 = 9;
							continue;
						}
						goto IL_026A;
					case 14:
						num2 = 33;
						continue;
					case 15:
						if (!flag)
						{
							num2 = 27;
							continue;
						}
						goto IL_0343;
					case 16:
						if (!string.IsNullOrEmpty(text))
						{
							num2 = 0;
							continue;
						}
						goto IL_02A0;
					case 17:
						goto IL_0343;
					case 18:
						num2 = 15;
						continue;
					case 19:
						goto IL_03F6;
					case 20:
						num2 = 5;
						continue;
					case 21:
					{
						int num3;
						switch (num3)
						{
						case 0:
						case 1:
						case 2:
						case 3:
						case 4:
						case 5:
						case 6:
							text = xmlReader.GetAttribute(ClipboardData.b("\u0369\u086b", num), ClipboardData.b("ɩᡫ\u1a6do䡱孳奵୷\u1979ᑻ᭽\ued7f\ue381\uf783ꢅ\ue787憎\ue98b\ue08d\ue88fﾑ\uf893\uf095\uf797\ue899\uf19bﾝ풟톡誣즥\udaa7충莫솭횯풱\uddb3햵\uddb7ﺹ펻\uddbd떿꿁ꇃ\ua8c5볇\ue5c9ﻋﻍ\ue0cf\ue4d1ﯓꓕ뷗뛙뷛ꫝ觟跡諣闥胧菩鳫鷭", num));
							text2 = xmlReader.GetAttribute(ClipboardData.b("ɩṫ୭ᙯ", num), ClipboardData.b("ɩᡫ\u1a6do䡱孳奵୷\u1979ᑻ᭽\ued7f\ue381\uf783ꢅ\ue787憎\ue98b\ue08d\ue88fﾑ\uf893\uf095\uf797\ue899\uf19bﾝ풟톡誣즥\udaa7충莫솭횯풱\uddb3햵\uddb7ﺹ펻\uddbd떿꿁ꇃ\ua8c5볇\ue5c9ﻋﻍ\ue0cf\ue4d1ﯓꓕ뷗뛙뷛ꫝ觟跡諣闥胧菩鳫鷭", num));
							num2 = 7;
							continue;
						case 7:
							text = xmlReader.GetAttribute(ClipboardData.b("ཀྵū౭ᕯᙱ", num), ClipboardData.b("ɩᡫ\u1a6do䡱孳奵୷\u1979ᑻ᭽\ued7f\ue381\uf783ꢅ\ue787憎\ue98b\ue08d\ue88fﾑ\uf893\uf095\uf797\ue899\uf19bﾝ풟톡誣즥\udaa7충莫솭횯풱\uddb3햵\uddb7ﺹ펻\uddbd떿꿁ꇃ\ua8c5볇\ue5c9ﻋﻍ\ue0cf\ue4d1ﯓꓕ뷗뛙뷛ꫝ觟跡諣闥胧菩鳫鷭", num));
							num2 = 4;
							continue;
						case 8:
							text = xmlReader.GetAttribute(ClipboardData.b("\u0e69ū", num), ClipboardData.b("ɩᡫ\u1a6do䡱孳奵୷\u1979ᑻ᭽\ued7f\ue381\uf783ꢅ\ue787憎\ue98b\ue08d\ue88fﾑ\uf893\uf095\uf797\ue899\uf19bﾝ풟톡誣즥\udaa7충莫솭횯풱\uddb3햵\uddb7ﺹ펻\uddbd떿꿁ꇃ\ua8c5볇\ue5c9ﻋﻍ\ue0cf\ue4d1ﯓꓕ뷗뛙뷛ꫝ觟跡諣闥胧菩鳫鷭", num));
							num2 = 10;
							continue;
						default:
							num2 = 20;
							continue;
						}
						break;
					}
					case 22:
						list.Add(text);
						num2 = 8;
						continue;
					case 23:
						goto IL_02A0;
					case 24:
						if (!string.IsNullOrEmpty(text))
						{
							num2 = 22;
							continue;
						}
						goto IL_05E2;
					case 25:
						if (xmlReader.EOF)
						{
							num2 = 2;
							continue;
						}
						goto IL_03A4;
					case 26:
						spr᧓.\u175B = new Dictionary<string, int>(9)
						{
							{
								ClipboardData.b("౩իɭᱯ", num),
								0
							},
							{
								ClipboardData.b("३ѫ\u0f6dɯٱ", num),
								1
							},
							{
								ClipboardData.b("\u0369ū\u0f6dᝯ\u1771\u1073\u1775౷᭹", num),
								2
							},
							{
								ClipboardData.b("ᥩᡫᱭὯᥱᅳ", num),
								3
							},
							{
								ClipboardData.b("३\u036bmѯq\u1b73\u1a75", num),
								4
							},
							{
								ClipboardData.b("╩\u206b⭭㽯\u1071ṳ፵᭷\u0e79", num),
								5
							},
							{
								ClipboardData.b("ɩᕫṭᕯqᡳήᙷᅹ", num),
								6
							},
							{
								ClipboardData.b("ࡩkݭo", num),
								7
							},
							{
								ClipboardData.b("ᡩ५ɭ㥯ᙱݳ", num),
								8
							}
						};
						num2 = 19;
						continue;
					case 27:
						list.Add(text);
						num2 = 17;
						continue;
					case 28:
						goto IL_04EA;
					case 29:
						num2 = 36;
						continue;
					case 30:
						goto IL_03A4;
					case 31:
						if (text != null)
						{
							num2 = 14;
							continue;
						}
						goto IL_0343;
					case 32:
						goto IL_026A;
					case 33:
						if (text != string.Empty)
						{
							num2 = 18;
							continue;
						}
						goto IL_0343;
					case 34:
					{
						string localName;
						int num3;
						if (spr᧓.\u175B.TryGetValue(localName, out num3))
						{
							num2 = 6;
							continue;
						}
						goto IL_00F3;
					}
					case 35:
						num2 = 38;
						continue;
					case 36:
						if (spr᧓.\u175B == null)
						{
							num2 = 26;
							continue;
						}
						goto IL_03F6;
					case 37:
						list.Add(text);
						num2 = 28;
						continue;
					case 38:
						if (!(text2 != string.Empty))
						{
							goto IL_0364;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0628;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					case 39:
						goto IL_00F3;
					}
					break;
					IL_00F3:
					num2 = 31;
					continue;
					IL_026A:
					flag = true;
					num2 = 39;
					continue;
					IL_02A0:
					text = xmlReader.GetAttribute(ClipboardData.b("᭩Ὣ", num), ClipboardData.b("ɩᡫ\u1a6do䡱孳奵୷\u1979ᑻ᭽\ued7f\ue381\uf783ꢅ\ue787憎\ue98b\ue08d\ue88fﾑ\uf893\uf095\uf797\ue899\uf19bﾝ풟톡誣즥\udaa7충莫솭횯풱\uddb3햵\uddb7ﺹ펻\uddbd떿꿁ꇃ\ua8c5볇\ue5c9ﻋﻍ\ue0cf\ue4d1ﯓꓕ뷗뛙뷛ꫝ觟跡諣闥胧菩鳫鷭", num));
					num2 = 24;
					continue;
					IL_0343:
					num2 = 3;
					continue;
					IL_0364:
					num2 = 25;
					continue;
					IL_03A4:
					flag = false;
					xmlReader.Read();
					text = string.Empty;
					text2 = string.Empty;
					num2 = 11;
					continue;
					IL_03F6:
					num2 = 34;
					continue;
					IL_04EA:
					text = xmlReader.GetAttribute(ClipboardData.b("٩\u036b", num), ClipboardData.b("ɩᡫ\u1a6do䡱孳奵୷\u1979ᑻ᭽\ued7f\ue381\uf783ꢅ\ue787憎\ue98b\ue08d\ue88fﾑ\uf893\uf095\uf797\ue899\uf19bﾝ풟톡誣즥\udaa7충莫솭횯풱\uddb3햵\uddb7ﺹ펻\uddbd떿꿁ꇃ\ua8c5볇\ue5c9ﻋﻍ\ue0cf\ue4d1ﯓꓕ뷗뛙뷛ꫝ觟跡諣闥胧菩鳫鷭", num));
					num2 = 16;
					continue;
					IL_05E2:
					text = xmlReader.GetAttribute(ClipboardData.b("३Ὣ", num), ClipboardData.b("ɩᡫ\u1a6do䡱孳奵୷\u1979ᑻ᭽\ued7f\ue381\uf783ꢅ\ue787憎\ue98b\ue08d\ue88fﾑ\uf893\uf095\uf797\ue899\uf19bﾝ풟톡誣즥\udaa7충莫솭횯풱\uddb3햵\uddb7ﺹ펻\uddbd떿꿁ꇃ\ua8c5볇\ue5c9ﻋﻍ\ue0cf\ue4d1ﯓꓕ뷗뛙뷛ꫝ觟跡諣闥胧菩鳫鷭", num));
					num2 = 13;
					continue;
					IL_0628:
					list.Add(text);
					num2 = 32;
				}
			}
			return list;
		}
		}
	}

	// Token: 0x06001F1C RID: 7964 RVA: 0x00200C44 File Offset: 0x001FFC44
	private void ᜀ(spr\u24D5 A_0, List<string> A_1)
	{
		for (;;)
		{
			int num = 0;
			int count = A_1.Count;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0093;
				case 1:
					return;
				case 2:
					goto IL_0093;
				case 3:
				{
					string text;
					A_0.ᜄ = text;
					num2 = 6;
					continue;
				}
				case 4:
					if (num < count)
					{
						if (true)
						{
						}
						string text = A_1[num];
						num2 = 5;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0086;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 5:
				{
					string text;
					if (this.ᜌ().ContainsKey(text))
					{
						goto IL_0086;
					}
					goto IL_0041;
				}
				case 6:
					goto IL_0041;
				}
				break;
				IL_0041:
				num++;
				num2 = 0;
				continue;
				IL_0086:
				num2 = 3;
				continue;
				IL_0093:
				num2 = 4;
			}
		}
	}

	// Token: 0x06001F1D RID: 7965 RVA: 0x00200D1C File Offset: 0x001FFD1C
	private ParagraphBase ᜄ(XmlReader A_0, DocPicture A_1)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (true)
				{
				}
				goto IL_005B;
			case 1:
				A_1.PictureCharacterFormat.ImportContainer(this.\u1716);
				num = 0;
				continue;
			}
			IL_0026:
			if (this.\u1716 != null)
			{
				num = 1;
				continue;
			}
			IL_005B:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0026;
			default:
				goto IL_0071;
			}
		}
		IL_0071:
		if (false)
		{
		}
		this.\u1716 = null;
		this.ᜃ(A_0, A_1);
		return A_1;
	}

	// Token: 0x06001F1E RID: 7966 RVA: 0x00200DB0 File Offset: 0x001FFDB0
	private void ᜃ(XmlReader A_0, DocPicture A_1)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 44;
			for (;;)
			{
				string text;
				int num3;
				int num5;
				switch (num2)
				{
				case 0:
					spr᧓.\u175C = new Dictionary<string, int>(11)
					{
						{
							ClipboardData.b("୭ᙯᑱᅳᕵ౷㽹ѻ\u0a7d\ue57f\uec81\uf083", num),
							0
						},
						{
							ClipboardData.b("୭\u086fٱᅳᡵ౷", num),
							1
						},
						{
							ClipboardData.b("ṭὯűᵳɵᅷᕹቻ㙽", num),
							2
						},
						{
							ClipboardData.b("ṭὯűᵳɵᅷᕹቻ⡽", num),
							3
						},
						{
							ClipboardData.b("੭Ὧᅱ⑳ѵ", num),
							4
						},
						{
							ClipboardData.b("ᥭɯ፱ѳ╵ॷ\u0f79ᵻ౽\ue57f", num),
							5
						},
						{
							ClipboardData.b("ᥭɯ፱ѳ≵ᅷᵹᑻ\u0a7d", num),
							6
						},
						{
							ClipboardData.b("ᥭɯ፱ѳ≵ၷࡹ፻\u0b7d\ue77f\uea81", num),
							7
						},
						{
							ClipboardData.b("ᥭɯ፱ѳ≵\u1777\u0a79㵻ၽ\ue47f삁\ueb83\uf285ﲇ\ue589\ue18b", num),
							8
						},
						{
							ClipboardData.b("ᥭɯ፱ѳ㡵\u1777ᑹ\u197b", num),
							9
						},
						{
							ClipboardData.b("\u0f6dṯᅱᱳ\u1975\u0a77", num),
							10
						}
					};
					num2 = 13;
					continue;
				case 1:
					if (text != null)
					{
						num2 = 26;
						continue;
					}
					goto IL_053B;
				case 2:
					A_1.IsUnderText = text == ClipboardData.b("彭", num) || text == ClipboardData.b("\u1a6dɯݱᅳ", num);
					text = A_0.GetAttribute(ClipboardData.b("ɭᅯୱ\u1b73\u0375౷㍹ቻ㵽\ue57f\uee81\ue883", num));
					num2 = 40;
					continue;
				case 3:
					goto IL_084E;
				case 4:
					return;
				case 5:
					goto IL_084E;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_089C;
					default:
						if (false)
						{
						}
						num2 = 33;
						continue;
					}
					break;
				case 7:
					num2 = 45;
					continue;
				case 8:
					goto IL_084E;
				case 9:
					goto IL_084E;
				case 10:
					num2 = 51;
					continue;
				case 11:
					goto IL_0895;
				case 12:
					num2 = 56;
					continue;
				case 13:
					goto IL_03EA;
				case 14:
					goto IL_084E;
				case 15:
					text = A_0.GetAttribute(ClipboardData.b("౭ᕯ\u1a71ᵳᡵᱷ㹹፻ᵽ", num));
					num2 = 32;
					continue;
				case 16:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 10;
						continue;
					}
					A_0.Read();
					num2 = 60;
					continue;
				case 17:
					num3 = 16910;
					goto IL_0250;
				case 18:
					goto IL_01F6;
				case 19:
					num2 = 62;
					continue;
				case 20:
					if (!(A_1.Image is Metafile))
					{
						num2 = 57;
						continue;
					}
					num2 = 17;
					continue;
				case 21:
					num2 = 42;
					continue;
				case 22:
					if (A_0.AttributeCount != 0)
					{
						num2 = 15;
						continue;
					}
					goto IL_084E;
				case 24:
					num3 = 12689;
					goto IL_0250;
				case 25:
					goto IL_084E;
				case 26:
					num2 = 43;
					continue;
				case 27:
				{
					string localName;
					int num4;
					if (spr᧓.\u175C.TryGetValue(localName, out num4))
					{
						num2 = 59;
						continue;
					}
					goto IL_084E;
				}
				case 28:
					goto IL_084E;
				case 29:
					goto IL_053B;
				case 30:
				{
					bool flag;
					if (!flag)
					{
						num2 = 54;
						continue;
					}
					goto IL_0895;
				}
				case 31:
				{
					int num4;
					switch (num4)
					{
					case 0:
					{
						A_1.DocxProps.Add(this.ᜢ(A_0));
						bool flag = true;
						num2 = 8;
						continue;
					}
					case 1:
						text = A_0.GetAttribute(ClipboardData.b("൭\u086f", num));
						num2 = 1;
						continue;
					case 2:
						this.ᜁ(A_0, A_1);
						num2 = 5;
						continue;
					case 3:
						this.ᜀ(A_0, A_1);
						num2 = 9;
						continue;
					case 4:
						A_1.Title = A_0.GetAttribute(ClipboardData.b("\u1a6d\u196fٱᡳ፵", num));
						A_1.AlternativeText = A_0.GetAttribute(ClipboardData.b("੭ᕯű\u1773ѵ", num));
						num2 = 28;
						continue;
					case 5:
						A_1.TextWrappingStyle = TextWrappingStyle.Square;
						this.ᜂ(A_0, A_1);
						num2 = 52;
						continue;
					case 6:
						A_1.TextWrappingStyle = TextWrappingStyle.Tight;
						this.ᜂ(A_0, A_1);
						num2 = 14;
						continue;
					case 7:
						A_1.TextWrappingStyle = TextWrappingStyle.Through;
						this.ᜂ(A_0, A_1);
						num2 = 35;
						continue;
					case 8:
						A_1.TextWrappingStyle = TextWrappingStyle.TopAndBottom;
						num2 = 58;
						continue;
					case 9:
						num2 = 36;
						continue;
					case 10:
						num2 = 22;
						continue;
					default:
						num2 = 19;
						continue;
					}
					break;
				}
				case 32:
					try
					{
						A_1.OrderIndex = int.Parse(A_0.GetAttribute(ClipboardData.b("ᱭᕯṱᕳɵᅷ౹\u197b㙽\ue57f\ueb81\ue383\uee85ﲇ", num)));
					}
					catch (Exception)
					{
					}
					num2 = 2;
					continue;
				case 33:
					if (A_0.LocalName != ClipboardData.b("੭ɯ፱ͳήᙷᵹ", num))
					{
						num2 = 63;
						continue;
					}
					num2 = 53;
					continue;
				case 34:
					if (A_0.NodeType != XmlNodeType.EndElement)
					{
						num2 = 21;
						continue;
					}
					return;
				case 35:
					goto IL_084E;
				case 36:
					if (A_1.IsUnderText)
					{
						num2 = 61;
						continue;
					}
					A_1.TextWrappingStyle = TextWrappingStyle.InFrontOfText;
					num2 = 55;
					continue;
				case 37:
					A_1.Width = float.Parse(text) / (float)num5;
					num2 = 29;
					continue;
				case 38:
					goto IL_084E;
				case 39:
					A_1.Height = float.Parse(text) / (float)num5;
					num2 = 38;
					continue;
				case 40:
					A_1.LayoutInCell = text == ClipboardData.b("彭", num) || text == ClipboardData.b("\u1a6dɯݱᅳ", num);
					num2 = 25;
					continue;
				case 41:
					goto IL_084E;
				case 42:
				{
					if (!(A_0.LocalName != ClipboardData.b("੭ɯ፱ͳήᙷᵹ", num)))
					{
						num2 = 4;
						continue;
					}
					bool flag = false;
					num2 = 16;
					continue;
				}
				case 43:
					if (A_1.Width == -3.4028235E+38f)
					{
						num2 = 37;
						continue;
					}
					A_1.WidthScale = float.Parse(text) / (float)num5 * 100f / A_1.Width;
					num2 = 47;
					continue;
				case 45:
					if (spr᧓.\u175C == null)
					{
						num2 = 0;
						continue;
					}
					goto IL_03EA;
				case 46:
					goto IL_08AA;
				case 47:
					goto IL_053B;
				case 48:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 6;
						continue;
					}
					A_0.Read();
					num2 = 23;
					continue;
				case 49:
					goto IL_08AA;
				case 50:
					if (text != null)
					{
						num2 = 12;
						continue;
					}
					goto IL_084E;
				case 51:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 7;
						continue;
					}
					goto IL_084E;
				}
				case 52:
					goto IL_084E;
				case 53:
				{
					if (A_0.IsEmptyElement)
					{
						num2 = 18;
						continue;
					}
					bool flag = false;
					num2 = 20;
					continue;
				}
				case 54:
					A_0.Read();
					num2 = 11;
					continue;
				case 55:
					goto IL_084E;
				case 56:
					if (A_1.Height == -3.4028235E+38f)
					{
						num2 = 39;
						continue;
					}
					A_1.HeightScale = float.Parse(text) / (float)num5 * 100f / A_1.Height;
					num2 = 41;
					continue;
				case 57:
					num2 = 24;
					continue;
				case 58:
					goto IL_084E;
				case 59:
					num2 = 31;
					continue;
				case 60:
					goto IL_0895;
				case 61:
					A_1.TextWrappingStyle = TextWrappingStyle.Behind;
					num2 = 3;
					continue;
				case 62:
					goto IL_084E;
				case 63:
					goto IL_01B5;
				}
				IL_0143:
				num2 = 48;
				continue;
				goto IL_0143;
				IL_0250:
				num5 = num3;
				A_0.Read();
				this.ᜀ(A_0);
				num2 = 49;
				continue;
				IL_03EA:
				num2 = 27;
				continue;
				IL_053B:
				text = A_0.GetAttribute(ClipboardData.b("൭९", num));
				num2 = 50;
				continue;
				IL_084E:
				num2 = 30;
				continue;
				IL_089C:
				num2 = 46;
				continue;
				IL_0895:
				this.ᜀ(A_0);
				goto IL_089C;
				IL_08AA:
				num2 = 34;
			}
			IL_01B5:
			throw new XmlException(ClipboardData.b("㭭ṯ\u1771\u0c73ٵᵷ\u1979ࡻ᭽\ue47fꊁﲃ\ueb85\ue487ꪉ\uf88b\uef8d\uf78f늑", num) + A_0.LocalName);
			IL_01F6:
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x06001F1F RID: 7967 RVA: 0x002016D4 File Offset: 0x002006D4
	private void ᜂ(XmlReader A_0, DocPicture A_1)
	{
		int num = 15;
		for (;;)
		{
			string attribute = A_0.GetAttribute(ClipboardData.b("ɴնᡸ\u0b7a⥼\u1a7e呂\uf782", num));
			int num2 = 11;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
				{
					string text;
					if (!(text == ClipboardData.b("ݴṶṸ፺ॼ", num)))
					{
						goto IL_0138;
					}
					goto IL_00EF;
				}
				case 2:
				{
					string text;
					if (!(text == ClipboardData.b("ᥴᙶ\u0b78ᱺ\u187c౾\uf580", num)))
					{
						num2 = 0;
						continue;
					}
					A_1.TextWrappingType = TextWrappingType.Largest;
					num2 = 5;
					continue;
				}
				case 3:
				{
					string text;
					if (!(text == ClipboardData.b("ᥴቶὸ\u0f7a", num)))
					{
						num2 = 8;
						continue;
					}
					goto IL_00F8;
				}
				case 4:
					num2 = 7;
					continue;
				case 5:
					return;
				case 6:
					return;
				case 7:
				{
					string text;
					if (!(text == ClipboardData.b("\u1774ᡶ൸፺\u2e7cᙾ\ue580\ue682\uf684", num)))
					{
						num2 = 9;
						continue;
					}
					goto IL_0072;
				}
				case 8:
					num2 = 1;
					continue;
				case 9:
					num2 = 3;
					continue;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0138;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 11:
					if (attribute == null)
					{
						num2 = 6;
						continue;
					}
					if (true)
					{
					}
					num2 = 12;
					continue;
				case 12:
				{
					string text;
					if ((text = attribute) != null)
					{
						num2 = 4;
						continue;
					}
					return;
				}
				}
				break;
				IL_0138:
				num2 = 10;
			}
		}
		return;
		IL_0072:
		A_1.TextWrappingType = TextWrappingType.Both;
		return;
		IL_00EF:
		A_1.TextWrappingType = TextWrappingType.Right;
		return;
		IL_00F8:
		A_1.TextWrappingType = TextWrappingType.Left;
	}

	// Token: 0x06001F20 RID: 7968 RVA: 0x0020189C File Offset: 0x0020089C
	private void ᜁ(XmlReader A_0, DocPicture A_1)
	{
		int num = 15;
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0017:
				int num2 = 30;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						string localName;
						if (!(localName == ClipboardData.b("մᡶ\u0a78㑺᭼\u197e\uf280\ue682\uf184", num)))
						{
							num2 = 22;
							continue;
						}
						float num3 = float.MaxValue;
						num3 = float.Parse(A_0.ReadString());
						num2 = 25;
						continue;
					}
					case 1:
					{
						string localName;
						if (!(localName == ClipboardData.b("ᑴ᭶ၸᱺ፼", num)))
						{
							num2 = 14;
							continue;
						}
						string text = A_0.ReadString();
						num2 = 17;
						continue;
					}
					case 2:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 20;
							continue;
						}
						A_0.Read();
						num2 = 4;
						continue;
					case 3:
						goto IL_0176;
					case 4:
						goto IL_01CA;
					case 5:
					{
						if (!(A_0.LocalName != ClipboardData.b("մᡶ\u0a78ቺॼᙾ\uee80\ued82춄", num)))
						{
							num2 = 23;
							continue;
						}
						bool flag = false;
						num2 = 2;
						continue;
					}
					case 6:
					{
						bool flag;
						if (!flag)
						{
							num2 = 16;
							continue;
						}
						goto IL_01CA;
					}
					case 7:
					{
						string attribute;
						if (attribute != null)
						{
							num2 = 18;
							continue;
						}
						goto IL_01AB;
					}
					case 8:
						goto IL_0156;
					case 9:
					{
						string text;
						A_1.HorizontalAlignment = this.\u171B(text);
						num2 = 15;
						continue;
					}
					case 10:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 31;
							continue;
						}
						goto IL_0156;
					}
					case 11:
						goto IL_01AB;
					case 12:
						if (A_0.NodeType != XmlNodeType.EndElement)
						{
							num2 = 29;
							continue;
						}
						return;
					case 13:
						return;
					case 14:
						num2 = 0;
						continue;
					case 15:
						if (true)
						{
						}
						goto IL_0156;
					case 16:
						A_0.Read();
						num2 = 26;
						continue;
					case 17:
					{
						string text;
						if (text != null)
						{
							num2 = 9;
							continue;
						}
						goto IL_0156;
					}
					case 18:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0017;
						default:
						{
							if (false)
							{
							}
							string attribute;
							A_1.HorizontalOrigin = this.\u171A(attribute);
							num2 = 11;
							continue;
						}
						}
						break;
					case 19:
						goto IL_00D6;
					case 20:
						num2 = 10;
						continue;
					case 21:
					{
						if (A_0.IsEmptyElement)
						{
							num2 = 13;
							continue;
						}
						bool flag = false;
						string attribute = A_0.GetAttribute(ClipboardData.b("ݴቶᕸ\u1a7aॼᙾ\uf780\ue682쎄\uf586\ue688\ue68a", num));
						num2 = 7;
						continue;
					}
					case 22:
						num2 = 24;
						continue;
					case 23:
						goto IL_0215;
					case 24:
						goto IL_0156;
					case 25:
					{
						float num3;
						if (num3 != 3.4028235E+38f)
						{
							num2 = 27;
							continue;
						}
						goto IL_0156;
					}
					case 26:
						goto IL_01CA;
					case 27:
					{
						float num3;
						A_1.HorizontalPosition = (float)((int)Math.Round((double)(num3 / 12700f)));
						num2 = 8;
						continue;
					}
					case 28:
						goto IL_0176;
					case 29:
						num2 = 5;
						continue;
					case 31:
						num2 = 1;
						continue;
					}
					if (A_0.LocalName != ClipboardData.b("մᡶ\u0a78ቺॼᙾ\uee80\ued82춄", num))
					{
						num2 = 19;
						continue;
					}
					num2 = 21;
					continue;
					IL_0156:
					num2 = 6;
					continue;
					IL_0176:
					num2 = 12;
					continue;
					IL_01AB:
					A_0.Read();
					this.ᜀ(A_0);
					num2 = 3;
					continue;
					IL_01CA:
					this.ᜀ(A_0);
					num2 = 28;
				}
			}
			IL_00D6:
			throw new XmlException(ClipboardData.b("մᡶ\u0a78ቺॼᙾ\uee80\ued82춄", num));
			IL_0215:
			return;
		}
	}

	// Token: 0x06001F21 RID: 7969 RVA: 0x00201C98 File Offset: 0x00200C98
	private ShapeHorizontalAlignment \u171B(string A_0)
	{
		int num = 7;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 10;
				continue;
			case 1:
				if (!(A_0 == ClipboardData.b("Ὤٮᙰ\u1b72Ŵ", num)))
				{
					num2 = 2;
					continue;
				}
				return ShapeHorizontalAlignment.Right;
			case 2:
				num2 = 6;
				continue;
			case 4:
				num2 = 8;
				continue;
			case 5:
				num2 = 12;
				continue;
			case 6:
				IL_014B:
				if (!(A_0 == ClipboardData.b("ѬŮɰ\u1a72ᅴቶ", num)))
				{
					num2 = 4;
					continue;
				}
				return ShapeHorizontalAlignment.Inside;
			case 7:
				num2 = 1;
				continue;
			case 8:
				if (!(A_0 == ClipboardData.b("ɬ\u1a6eհrᱴ፶ᱸ", num)))
				{
					num2 = 5;
					continue;
				}
				return ShapeHorizontalAlignment.Outside;
			case 9:
				num2 = 11;
				continue;
			case 10:
				if (!(A_0 == ClipboardData.b("\u0e6c੮ὰݲ\u1074ն", num)))
				{
					num2 = 9;
					continue;
				}
				return ShapeHorizontalAlignment.Center;
			case 11:
				if (!(A_0 == ClipboardData.b("Ŭ੮ᝰݲ", num)))
				{
					num2 = 7;
					continue;
				}
				return ShapeHorizontalAlignment.Left;
			case 12:
				goto IL_0174;
			}
			if (true)
			{
			}
			if (A_0 != null)
			{
				num2 = 0;
				continue;
			}
			IL_0174:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_014B;
			default:
				goto IL_018A;
			}
		}
		return ShapeHorizontalAlignment.Left;
		IL_018A:
		if (false)
		{
		}
		return ShapeHorizontalAlignment.None;
	}

	// Token: 0x06001F22 RID: 7970 RVA: 0x00201E38 File Offset: 0x00200E38
	private HorizontalOrigin \u171A(string A_0)
	{
		int num = 6;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				int num3;
				if (spr᧓.\u175D.TryGetValue(A_0, out num3))
				{
					num2 = 3;
					continue;
				}
				return HorizontalOrigin.Margin;
			}
			case 1:
				if (spr᧓.\u175D == null)
				{
					num2 = 7;
					continue;
				}
				goto IL_0076;
			case 2:
				goto IL_0182;
			case 3:
				num2 = 8;
				continue;
			case 4:
				goto IL_0076;
			case 5:
				if (true)
				{
				}
				num2 = 1;
				continue;
			case 7:
				goto IL_01AE;
			case 8:
			{
				int num3;
				switch (num3)
				{
				case 0:
					return HorizontalOrigin.Page;
				case 1:
					return HorizontalOrigin.Column;
				case 2:
				case 3:
					return HorizontalOrigin.Character;
				case 4:
					return HorizontalOrigin.LeftMarginArea;
				case 5:
					return HorizontalOrigin.RightMarginArea;
				case 6:
					return HorizontalOrigin.InnerMarginArea;
				case 7:
					return HorizontalOrigin.OuterMarginArea;
				default:
					num2 = 9;
					continue;
				}
				break;
			}
			case 9:
				num2 = 2;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_01AE:
				spr᧓.\u175D = new Dictionary<string, int>(8)
				{
					{
						ClipboardData.b("ᱫ\u0f6dᝯ\u1771", num),
						0
					},
					{
						ClipboardData.b("ཫŭᱯݱᥳᡵ", num),
						1
					},
					{
						ClipboardData.b("ཫ٭ᅯq", num),
						2
					},
					{
						ClipboardData.b("ཫ٭ᅯqᕳᕵ౷ό\u0e7b", num),
						3
					},
					{
						ClipboardData.b("k୭ᙯٱ女᭵\u1977ࡹ᭻\u177d\uee7f꾁\ue583\uf485\ued87\ueb89", num),
						4
					},
					{
						ClipboardData.b("ṫݭᝯ\u1a71s孵ᕷ᭹\u0e7b\u197d\ue97f\uec81\ua983\ue785慎\uef89\ued8b", num),
						5
					},
					{
						ClipboardData.b("իmṯ\u1771ٳ孵ᕷ᭹\u0e7b\u197d\ue97f\uec81\ua983\ue785慎\uef89\ued8b", num),
						6
					},
					{
						ClipboardData.b("\u036b\u1b6dѯ\u1771ٳ孵ᕷ᭹\u0e7b\u197d\ue97f\uec81\ua983\ue785慎\uef89\ued8b", num),
						7
					}
				};
				num2 = 4;
				continue;
			default:
				if (false)
				{
				}
				if (A_0 != null)
				{
					num2 = 5;
					continue;
				}
				return HorizontalOrigin.Margin;
			}
			IL_0076:
			num2 = 0;
		}
		return HorizontalOrigin.LeftMarginArea;
		IL_0182:
		return HorizontalOrigin.Margin;
	}

	// Token: 0x06001F23 RID: 7971 RVA: 0x0020203C File Offset: 0x0020103C
	private void ᜀ(XmlReader A_0, DocPicture A_1)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 22;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					string text;
					if (text != null)
					{
						num2 = 13;
						continue;
					}
					goto IL_00CC;
				}
				case 1:
				{
					bool flag;
					if (!flag)
					{
						num2 = 19;
						continue;
					}
					goto IL_0208;
				}
				case 2:
					if (A_0.LocalName != ClipboardData.b("ٵ\u1777ॹᕻ\u0a7d\ue97f\ued81\uea83킅", num))
					{
						bool flag = false;
						num2 = 3;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_013C;
					default:
						if (false)
						{
						}
						num2 = 23;
						continue;
					}
					break;
				case 3:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 5;
						continue;
					}
					A_0.Read();
					num2 = 20;
					continue;
				case 4:
					goto IL_018C;
				case 5:
					if (true)
					{
					}
					num2 = 9;
					continue;
				case 6:
					goto IL_00CC;
				case 7:
				{
					string localName;
					if (!(localName == ClipboardData.b("ٵ\u1777ॹ㍻\u187d\ue67f\uf181\ue183\uf285", num)))
					{
						num2 = 8;
						continue;
					}
					float num3 = float.MaxValue;
					num3 = float.Parse(A_0.ReadString());
					num2 = 12;
					continue;
				}
				case 8:
					num2 = 24;
					continue;
				case 9:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 10;
						continue;
					}
					goto IL_00CC;
				}
				case 10:
					num2 = 21;
					continue;
				case 11:
					goto IL_00CC;
				case 12:
				{
					float num3;
					if (num3 != 3.4028235E+38f)
					{
						num2 = 28;
						continue;
					}
					goto IL_00CC;
				}
				case 13:
				{
					string text;
					A_1.VerticalAlignment = this.\u1719(text);
					num2 = 11;
					continue;
				}
				case 14:
					num2 = 7;
					continue;
				case 15:
					return;
				case 16:
				{
					if (A_0.IsEmptyElement)
					{
						num2 = 15;
						continue;
					}
					bool flag = false;
					string attribute = A_0.GetAttribute(ClipboardData.b("ѵᵷᙹᵻ\u0a7d\ue97f\uf481\ue183삅慎\ue589\ue18b", num));
					A_1.VerticalOrigin = this.\u1718(attribute);
					A_0.Read();
					this.ᜀ(A_0);
					goto IL_013C;
				}
				case 17:
					goto IL_0208;
				case 18:
					if (A_0.NodeType != XmlNodeType.EndElement)
					{
						num2 = 26;
						continue;
					}
					return;
				case 19:
					A_0.Read();
					num2 = 17;
					continue;
				case 20:
					goto IL_0208;
				case 21:
				{
					string localName;
					if (!(localName == ClipboardData.b("\u1775ᑷ፹᭻ၽ", num)))
					{
						num2 = 14;
						continue;
					}
					string text = A_0.ReadString();
					num2 = 0;
					continue;
				}
				case 23:
					goto IL_0272;
				case 24:
					goto IL_00CC;
				case 25:
					goto IL_018C;
				case 26:
					num2 = 2;
					continue;
				case 27:
					goto IL_00C7;
				case 28:
				{
					float num3;
					A_1.VerticalPosition = (float)((int)Math.Round((double)(num3 / 12700f)));
					num2 = 6;
					continue;
				}
				}
				if (A_0.LocalName != ClipboardData.b("ٵ\u1777ॹᕻ\u0a7d\ue97f\ued81\uea83킅", num))
				{
					num2 = 27;
					continue;
				}
				num2 = 16;
				continue;
				IL_00CC:
				num2 = 1;
				continue;
				IL_013C:
				num2 = 25;
				continue;
				IL_018C:
				num2 = 18;
				continue;
				IL_0208:
				this.ᜀ(A_0);
				num2 = 4;
			}
			IL_00C7:
			throw new XmlException(ClipboardData.b("♵\u1777ॹᕻ\u0a7d\ue97f\ued81\uea83킅", num));
			IL_0272:
			return;
		}
		}
	}

	// Token: 0x06001F24 RID: 7972 RVA: 0x00202400 File Offset: 0x00201400
	private ShapeVerticalAlignment \u1719(string A_0)
	{
		int num = 14;
		int num2 = 9;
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
				case 0:
					goto IL_014B;
				case 1:
				{
					int num3;
					if (spr᧓.\u175E.TryGetValue(A_0, out num3))
					{
						num2 = 7;
						continue;
					}
					return ShapeVerticalAlignment.None;
				}
				case 2:
				{
					int num3;
					switch (num3)
					{
					case 0:
						return ShapeVerticalAlignment.Top;
					case 1:
						return ShapeVerticalAlignment.Bottom;
					case 2:
						return ShapeVerticalAlignment.Center;
					case 3:
						return ShapeVerticalAlignment.Inside;
					case 4:
						return ShapeVerticalAlignment.Inline;
					case 5:
						goto IL_0136;
					default:
						num2 = 6;
						continue;
					}
					break;
				}
				case 3:
					goto IL_0076;
				case 4:
					num2 = 8;
					continue;
				case 5:
					goto IL_014D;
				case 6:
					num2 = 0;
					continue;
				case 7:
					num2 = 2;
					continue;
				case 8:
					if (spr᧓.\u175E == null)
					{
						num2 = 3;
						continue;
					}
					goto IL_014D;
				}
				if (A_0 != null)
				{
					num2 = 4;
					continue;
				}
				return ShapeVerticalAlignment.None;
				IL_014D:
				num2 = 1;
				continue;
			}
			IL_0076:
			spr᧓.\u175E = new Dictionary<string, int>(6)
			{
				{
					ClipboardData.b("s\u1975ࡷ", num),
					0
				},
				{
					ClipboardData.b("ᙳ\u1975౷\u0e79፻\u137d", num),
					1
				},
				{
					ClipboardData.b("\u1773፵ᙷ\u0e79\u197b౽", num),
					2
				},
				{
					ClipboardData.b("ᵳᡵ୷፹\u187b᭽", num),
					3
				},
				{
					ClipboardData.b("ᵳᡵᑷ፹ቻ᭽", num),
					4
				},
				{
					ClipboardData.b("\u1b73\u0375౷ॹᕻ\u1a7d\ue57f", num),
					5
				}
			};
			num2 = 5;
		}
		return ShapeVerticalAlignment.Center;
		IL_0136:
		if (true)
		{
		}
		return ShapeVerticalAlignment.Outside;
		IL_014B:
		return ShapeVerticalAlignment.None;
	}

	// Token: 0x06001F25 RID: 7973 RVA: 0x002025C8 File Offset: 0x002015C8
	private VerticalOrigin \u1718(string A_0)
	{
		int num = 2;
		int num2 = 9;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				int num3;
				switch (num3)
				{
				case 0:
					return VerticalOrigin.Page;
				case 1:
					return VerticalOrigin.Paragraph;
				case 2:
				case 3:
					return VerticalOrigin.Line;
				case 4:
					return VerticalOrigin.TopMarginArea;
				case 5:
					return VerticalOrigin.BottomMarginArea;
				case 6:
					return VerticalOrigin.InnerMarginArea;
				case 7:
					return VerticalOrigin.OuterMarginArea;
				default:
					num2 = 2;
					continue;
				}
				break;
			}
			case 1:
				num2 = 0;
				continue;
			case 2:
				num2 = 5;
				continue;
			case 3:
				if (spr᧓.\u175F == null)
				{
					num2 = 8;
					continue;
				}
				goto IL_0076;
			case 4:
				num2 = 3;
				continue;
			case 5:
				goto IL_018A;
			case 6:
				goto IL_0076;
			case 7:
			{
				if (true)
				{
				}
				int num3;
				if (spr᧓.\u175F.TryGetValue(A_0, out num3))
				{
					num2 = 1;
					continue;
				}
				return VerticalOrigin.Margin;
			}
			case 8:
				goto IL_01AE;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_01AE:
				spr᧓.\u175F = new Dictionary<string, int>(8)
				{
					{
						ClipboardData.b("ᡧ୩୫୭", num),
						0
					},
					{
						ClipboardData.b("ᡧ୩ṫ\u0f6dᝯqᕳٵၷ", num),
						1
					},
					{
						ClipboardData.b("ᱧཀྵᑫ\u1a6d", num),
						2
					},
					{
						ClipboardData.b("ѧ\u0369ɫ୭", num),
						3
					},
					{
						ClipboardData.b("ᱧթᱫ䍭ᵯ፱ٳᅵᅷᑹ养ώ\uf27f\ue781\ue583", num),
						4
					},
					{
						ClipboardData.b("੧թᡫ\u1a6dὯά女᭵\u1977ࡹ᭻\u177d\uee7f꾁\ue583\uf485\ued87\ueb89", num),
						5
					},
					{
						ClipboardData.b("ŧѩɫ୭ɯ影ᥳ\u1775\u0a77ᵹᕻၽ굿\ue381\uf683\ue385\ue987", num),
						6
					},
					{
						ClipboardData.b("ݧὩᡫ୭ɯ影ᥳ\u1775\u0a77ᵹᕻၽ굿\ue381\uf683\ue385\ue987", num),
						7
					}
				};
				num2 = 6;
				continue;
			default:
				if (false)
				{
				}
				if (A_0 != null)
				{
					num2 = 4;
					continue;
				}
				return VerticalOrigin.Margin;
			}
			IL_0076:
			num2 = 7;
		}
		return VerticalOrigin.TopMarginArea;
		IL_018A:
		return VerticalOrigin.Margin;
	}

	// Token: 0x06001F26 RID: 7974 RVA: 0x002027CC File Offset: 0x002017CC
	private bool \u1718(XmlReader A_0)
	{
		int num = 6;
		for (;;)
		{
			for (;;)
			{
				A_0.ReadToFollowing(ClipboardData.b("୫ᱭᅯɱᱳή᭷㹹ᵻ\u0a7d\ue17f", num), ClipboardData.b("ѫ\u1a6dѯɱ乳奵坷ॹύᙽ\ue57f\uef81\ue583\uf585ꚇ\ue589ﲋ\ueb8dﺏ\uea91煉歹ﺗ\uf599\uee9b\uf39d솟횡힣袥잧\ud8a9쮫膭풯삱햳솵톷풹\udbbb펽겿\uedc1\uf6c3\uf6c5\uf8c7ﳉ\ue3cbꏍ뇏믑뫓", num));
				int num2 = 5;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
					{
						string attribute;
						if (attribute == null)
						{
							return false;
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
							num2 = 2;
							continue;
						}
						break;
					}
					case 1:
						return false;
					case 2:
						num2 = 4;
						continue;
					case 3:
						return true;
					case 4:
					{
						string attribute;
						if (attribute == ClipboardData.b("ѫ\u1a6dѯɱ乳奵坷ॹύᙽ\ue57f\uef81\ue583\uf585ꚇ\ue589ﲋ\ueb8dﺏ\uea91煉歹ﺗ\uf599\uee9b\uf39d솟횡힣袥잧\ud8a9쮫膭풯삱햳솵톷풹\udbbb펽겿\uedc1\uf6c3\uf6c5\uf8c7ﳉ\ue3cb뻍맏뇑ꃓꏕ\uaad7뿙", num))
						{
							num2 = 3;
							continue;
						}
						return false;
					}
					case 5:
					{
						if (A_0.LocalName != ClipboardData.b("୫ᱭᅯɱᱳή᭷㹹ᵻ\u0a7d\ue17f", num))
						{
							num2 = 1;
							continue;
						}
						string attribute = A_0.GetAttribute(ClipboardData.b("ᥫᱭ\u196f", num));
						num2 = 0;
						continue;
					}
					}
					break;
				}
			}
		}
		return false;
	}

	// Token: 0x06001F27 RID: 7975 RVA: 0x002028E4 File Offset: 0x002018E4
	private void ᜃ(XmlReader A_0, ParagraphItemCollection A_1)
	{
		int num = 10;
		Break @break;
		for (;;)
		{
			if (true)
			{
			}
			@break = null;
			int num2 = 0;
			for (;;)
			{
				string attribute;
				switch (num2)
				{
				case 0:
					goto IL_0057;
				case 1:
					if (attribute == ClipboardData.b("፯ᵱᡳ\u0375ᕷᑹ", num))
					{
						num2 = 11;
						continue;
					}
					num2 = 6;
					continue;
				case 2:
					goto IL_00A4;
				case 3:
					if (this.\u1716 != null)
					{
						num2 = 8;
						continue;
					}
					goto IL_021B;
				case 4:
					goto IL_0107;
				case 5:
					goto IL_0140;
				case 6:
					if (attribute == ClipboardData.b("o፱፳፵", num))
					{
						num2 = 10;
						continue;
					}
					@break = new Break(this.ᜄ, BreakType.LineBreak);
					@break.TextRange.Text = ClipboardData.b("筯", num);
					num2 = 3;
					continue;
				case 7:
					num2 = 12;
					continue;
				case 8:
					@break.TextRange.ApplyCharacterFormat(this.\u1716);
					num2 = 4;
					continue;
				case 9:
					goto IL_01C2;
				case 10:
					@break = new Break(this.ᜄ, BreakType.PageBreak);
					num2 = 2;
					continue;
				case 11:
					@break = new Break(this.ᜄ, BreakType.ColumnBreak);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0057;
					default:
						if (false)
						{
						}
						num2 = 9;
						continue;
					}
					break;
				case 12:
					if (A_0.LocalName != ClipboardData.b("፯q", num))
					{
						num2 = 5;
						continue;
					}
					goto IL_01C4;
				}
				break;
				IL_0057:
				if (A_0.LocalName != ClipboardData.b("ቯq", num))
				{
					num2 = 7;
					continue;
				}
				IL_01C4:
				attribute = A_0.GetAttribute(ClipboardData.b("ѯୱѳ፵", num), ClipboardData.b("ᡯٱsٵ䉷啹卻ൽ\ue37f\uea81\ue183\ueb85\ue987黎ꊋ\ue18d\ue08f\uf791望\uee95\uf597\uf699瀞\uf19d튟쾡얣튥\udba7蒩쎫\udcad\ud7af鶱쎳\ud9b5쪷\udeb9첻첽꾿ꇁꇃ뗅믇ꏉꋋ꧍뷏뻑ﯓ\ue4d5\ue8d7\uead9\ueadb\uf1dd跟菡跣裥", num));
				num2 = 1;
			}
		}
		IL_00A4:
		IL_0107:
		goto IL_021B;
		IL_0140:
		throw new XmlException(ClipboardData.b("ቯqᅳ\u1775፷婹ᕻ\u0a7d\ue57f\uef81", num));
		IL_01C2:
		IL_021B:
		this.ᜁ(@break, A_1);
	}

	// Token: 0x06001F28 RID: 7976 RVA: 0x00202B14 File Offset: 0x00201B14
	private ParagraphBase ᜂ(XmlReader A_0, ParagraphItemCollection A_1)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			Symbol symbol;
			int num3;
			string attribute2;
			TextRange textRange;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0126;
				case 1:
					if (this.\u1716 != null)
					{
						num2 = 14;
						continue;
					}
					return symbol;
				case 2:
				{
					string attribute;
					if (!attribute.StartsWith(ClipboardData.b("㹷䩹", num)))
					{
						goto IL_026D;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0102;
					default:
						if (false)
						{
						}
						num2 = 15;
						continue;
					}
					break;
				}
				case 4:
					num2 = 7;
					continue;
				case 5:
					goto IL_016D;
				case 6:
					if (this.\u1716 != null)
					{
						num2 = 10;
						continue;
					}
					goto IL_02C8;
				case 7:
				{
					string attribute;
					if (attribute == null)
					{
						num2 = 9;
						continue;
					}
					num3 = int.Parse(attribute, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
					num2 = 2;
					continue;
				}
				case 8:
					if (attribute2 != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_02C6;
				case 9:
					goto IL_02B0;
				case 10:
					if (true)
					{
					}
					textRange.CharacterFormat.ImportContainer(this.\u1716);
					num2 = 5;
					continue;
				case 11:
					goto IL_0145;
				case 12:
					goto IL_026D;
				case 13:
					if (num3 <= 255)
					{
						num2 = 16;
						continue;
					}
					textRange = new TextRange(this.ᜄ);
					num2 = 6;
					continue;
				case 14:
					symbol.CharacterFormat.ImportContainer(this.\u1716);
					num2 = 11;
					continue;
				case 15:
					num3 -= 61440;
					num2 = 12;
					continue;
				case 16:
					symbol = new Symbol(this.ᜄ);
					symbol.CharacterCode = (byte)num3;
					symbol.FontName = attribute2;
					num2 = 1;
					continue;
				case 17:
				{
					if (A_0.AttributeCount != 2)
					{
						num2 = 0;
						continue;
					}
					attribute2 = A_0.GetAttribute(ClipboardData.b("ṷᕹቻ\u0a7d", num), ClipboardData.b("ၷ\u0e79ࡻ\u0e7d멿궁ꮃ\uf585\ueb87\ue289\ue98b\ue38d\uf18f\ue191몓秊\ue897ﾙ\uf29b\ue69d춟캡슣즥\udaa7잩춫\udaad쎯鲱\udbb3쒵\udfb7閹쮻톽늿ꛁ듃듅Ꟈ꧉꧋뷍ꏏ믑뫓뇕뗗뛙\uf3db\uecdd탟틡틣짥藧诩藫胭", num));
					string attribute = A_0.GetAttribute(ClipboardData.b("᭷ቹᵻ౽", num), ClipboardData.b("ၷ\u0e79ࡻ\u0e7d멿궁ꮃ\uf585\ueb87\ue289\ue98b\ue38d\uf18f\ue191몓秊\ue897ﾙ\uf29b\ue69d춟캡슣즥\udaa7잩춫\udaad쎯鲱\udbb3쒵\udfb7閹쮻톽늿ꛁ듃듅Ꟈ꧉꧋뷍ꏏ믑뫓뇕뗗뛙\uf3db\uecdd탟틡틣짥藧诩藫胭", num));
					num2 = 8;
					continue;
				}
				case 18:
					goto IL_0099;
				}
				if (A_0.LocalName != ClipboardData.b("୷\u0379ᅻ", num))
				{
					num2 = 18;
					continue;
				}
				IL_0102:
				num2 = 17;
				continue;
				IL_026D:
				num2 = 13;
			}
			IL_0099:
			throw new XmlException(ClipboardData.b("㵷ɹύ᭽\uf07f\uf681\ued83\ue885\uef87ꪉ\udf8b\uf78dﶏ\uf091ﮓ歹뢗ﾙ\uf09bﮝ춟잡쪣튥", num));
			IL_0126:
			return null;
			IL_0145:
			return symbol;
			IL_016D:
			goto IL_02C8;
			IL_02B0:
			IL_02C6:
			return null;
			IL_02C8:
			textRange.CharacterFormat.FontName = attribute2;
			textRange.Text = Convert.ToString((char)num3);
			return textRange;
		}
		}
	}

	// Token: 0x06001F29 RID: 7977 RVA: 0x00202E08 File Offset: 0x00201E08
	private void ᜀ(TextRange A_0, string A_1, CharacterFormat A_2)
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
		A_0.ApplyCharacterFormat(A_2);
		A_0.Text = A_1;
	}

	// Token: 0x06001F2A RID: 7978 RVA: 0x00202E54 File Offset: 0x00201E54
	private TextRange ᜁ(XmlReader A_0, ParagraphItemCollection A_1)
	{
		int num = 5;
		TextRange textRange;
		for (;;)
		{
			textRange = null;
			int num2 = 6;
			for (;;)
			{
				string text;
				switch (num2)
				{
				case 0:
					if (this.\u1716 != null)
					{
						goto IL_0353;
					}
					goto IL_0207;
				case 1:
					if (this.\u1716 != null)
					{
						num2 = 18;
						continue;
					}
					goto IL_0365;
				case 2:
					num2 = 24;
					continue;
				case 3:
					text = this.\u1717(text);
					this.\u1716.Bidi = false;
					num2 = 20;
					continue;
				case 4:
					goto IL_0272;
				case 5:
					if (this.\u171A)
					{
						num2 = 22;
						continue;
					}
					textRange = new TextRange(this.ᜄ);
					num2 = 0;
					continue;
				case 6:
					if (!(this.\u1712() is MergeField))
					{
						num2 = 12;
						continue;
					}
					goto IL_02E5;
				case 7:
					goto IL_02E5;
				case 8:
					if (textRange.Text.Length > 0)
					{
						num2 = 14;
						continue;
					}
					return textRange;
				case 9:
					goto IL_01B3;
				case 10:
					goto IL_00E8;
				case 11:
					textRange = (this.\u1712() as TextFormField).TextRange;
					num2 = 9;
					continue;
				case 12:
					if (true)
					{
					}
					num2 = 13;
					continue;
				case 13:
					if (this.\u1712() is TextFormField)
					{
						num2 = 7;
						continue;
					}
					num2 = 5;
					continue;
				case 14:
					textRange.Text = textRange.Text.Replace('\n', ' ').Replace(ClipboardData.b("晪", num), "");
					num2 = 4;
					continue;
				case 15:
				{
					if (textRange.Text == string.Empty)
					{
						num2 = 26;
						continue;
					}
					TextRange textRange2 = textRange;
					textRange2.Text += text;
					num2 = 10;
					continue;
				}
				case 16:
					if (textRange.Text != null)
					{
						num2 = 17;
						continue;
					}
					return textRange;
				case 17:
					num2 = 8;
					continue;
				case 18:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0353;
					}
					if (false)
					{
					}
					num2 = 21;
					continue;
				case 19:
					goto IL_01B3;
				case 20:
					goto IL_0365;
				case 21:
					if (this.\u1716.Bidi)
					{
						num2 = 2;
						continue;
					}
					goto IL_0365;
				case 22:
					goto IL_015F;
				case 23:
					textRange.ApplyCharacterFormat(this.\u1716);
					num2 = 28;
					continue;
				case 24:
					if (text != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_0365;
				case 25:
					if (this.\u1712() is TextFormField)
					{
						num2 = 11;
						continue;
					}
					textRange = this.\u1712();
					num2 = 19;
					continue;
				case 26:
					textRange.Text = text;
					textRange.ApplyCharacterFormat(this.\u1716);
					num2 = 27;
					continue;
				case 27:
					goto IL_01AE;
				case 28:
					goto IL_0207;
				}
				break;
				IL_01B3:
				text = this.\u1717(A_0);
				num2 = 1;
				continue;
				IL_0207:
				textRange.Text = this.\u1717(A_0);
				num2 = 16;
				continue;
				IL_02E5:
				num2 = 25;
				continue;
				IL_0353:
				num2 = 23;
				continue;
				IL_0365:
				num2 = 15;
			}
		}
		IL_00E8:
		goto IL_0363;
		IL_015F:
		this.ᜇ(A_0, A_1);
		this.\u171A = false;
		return textRange;
		IL_01AE:
		goto IL_0363;
		IL_0272:
		return textRange;
		IL_0363:
		return null;
	}

	// Token: 0x06001F2B RID: 7979 RVA: 0x002031F8 File Offset: 0x002021F8
	private string \u1717(XmlReader A_0)
	{
		int num = 11;
		string text;
		for (;;)
		{
			text = string.Empty;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					int num3;
					if (num3 != 0)
					{
						num2 = 20;
						continue;
					}
					return text;
				}
				case 1:
					if (true)
					{
					}
					num2 = 0;
					continue;
				case 2:
					if (!A_0.IsEmptyElement)
					{
						num2 = 8;
						continue;
					}
					goto IL_0253;
				case 3:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 10;
						continue;
					}
					goto IL_0253;
				case 4:
					goto IL_0215;
				case 5:
				{
					if (A_0.IsEmptyElement)
					{
						num2 = 11;
						continue;
					}
					int num3 = 0;
					A_0.Read();
					this.ᜀ(A_0);
					num2 = 4;
					continue;
				}
				case 6:
					goto IL_027B;
				case 7:
					goto IL_0253;
				case 8:
				{
					int num3;
					num3++;
					string text2 = this.\u1717(A_0);
					text2 = text2.Replace(spr\u20E8.ᜉ, ClipboardData.b("兰", num));
					text2 = text2.Replace(spr\u20E8.ᜟ, ClipboardData.b("兰", num));
					text2 = text2.Replace(spr\u20E8.ᜏ, ' ');
					text += text2;
					num2 = 7;
					continue;
				}
				case 9:
					goto IL_0253;
				case 10:
					num2 = 2;
					continue;
				case 11:
					return text;
				case 12:
					goto IL_0156;
				case 13:
					return text;
				case 14:
					num2 = 17;
					continue;
				case 15:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 13;
						continue;
					}
					goto IL_012F;
				case 16:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 1;
						continue;
					}
					goto IL_0156;
				case 17:
					if (A_0.NodeType == XmlNodeType.SignificantWhitespace)
					{
						num2 = 6;
						continue;
					}
					num2 = 3;
					continue;
				case 18:
					goto IL_0215;
				case 19:
				{
					int num3;
					if (num3 > 0)
					{
						goto IL_012F;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_024E;
					default:
						if (false)
						{
						}
						num2 = 22;
						continue;
					}
					break;
				}
				case 20:
				{
					int num3;
					num3--;
					num2 = 12;
					continue;
				}
				case 21:
					if (A_0.NodeType != XmlNodeType.Text)
					{
						num2 = 14;
						continue;
					}
					goto IL_027B;
				case 22:
					goto IL_024E;
				}
				break;
				IL_012F:
				num2 = 21;
				continue;
				IL_0156:
				A_0.Read();
				this.ᜀ(A_0);
				num2 = 18;
				continue;
				IL_0215:
				num2 = 19;
				continue;
				IL_024E:
				num2 = 15;
				continue;
				IL_0253:
				num2 = 16;
				continue;
				IL_027B:
				text += A_0.Value;
				num2 = 9;
			}
		}
		return text;
	}

	// Token: 0x06001F2C RID: 7980 RVA: 0x002034C4 File Offset: 0x002024C4
	private string \u1717(string A_0)
	{
		string text;
		for (;;)
		{
			char[] array = A_0.ToCharArray();
			text = string.Empty;
			int num = array.Length - 1;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return text;
				case 1:
					if (true)
					{
					}
					goto IL_0051;
				case 2:
					if (num < 0)
					{
						num2 = 0;
						continue;
					}
					text += array[num].ToString();
					num--;
					num2 = 1;
					continue;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						goto IL_0051;
					}
					break;
				}
				break;
				IL_0051:
				num2 = 2;
			}
		}
		return text;
	}

	// Token: 0x06001F2D RID: 7981 RVA: 0x00203570 File Offset: 0x00202570
	private string \u1716(string A_0)
	{
		int num = 18;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		A_0 = A_0.Replace(ClipboardData.b("幷᭹ᅻ\u0e7d뭿", num), ClipboardData.b("幷", num));
		A_0 = A_0.Replace(ClipboardData.b("幷ᙹࡻ䕽", num), ClipboardData.b("䑷", num));
		A_0 = A_0.Replace(ClipboardData.b("幷ᵹࡻ䕽", num), ClipboardData.b("䙷", num));
		return A_0;
	}

	// Token: 0x06001F2E RID: 7982 RVA: 0x00203624 File Offset: 0x00202624
	private void \u1716(XmlReader A_0)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			for (;;)
			{
				XmlReader xmlReader;
				Color color;
				switch (num2)
				{
				case 0:
				{
					string attribute;
					if (!(attribute == ClipboardData.b("ታѵ\u1977\u1779\u197b", num)))
					{
						num2 = 9;
						continue;
					}
					goto IL_027C;
				}
				case 1:
					if (xmlReader.NodeType == XmlNodeType.Element)
					{
						num2 = 15;
						continue;
					}
					goto IL_021B;
				case 2:
					if (!xmlReader.Read())
					{
						num2 = 21;
						continue;
					}
					num2 = 1;
					continue;
				case 3:
					this.ᜃ(xmlReader, this.ᜄ.Background);
					num2 = 19;
					continue;
				case 4:
					goto IL_021B;
				case 6:
				{
					string localName;
					if (!(localName == ClipboardData.b("ᙳ\u1775᭷ᅹ᭻౽\uef7f\uf781\uea83\ue285", num)))
					{
						num2 = 22;
						continue;
					}
					color = this.ᜃ(xmlReader.GetAttribute(ClipboardData.b("ታήᑷᙹύᅽ\uec7f\ued81\uf683", num)));
					this.ᜄ.Background.Color = color;
					num2 = 4;
					continue;
				}
				case 7:
				{
					string attribute;
					if (attribute == ClipboardData.b("sήᑷό", num))
					{
						num2 = 8;
						continue;
					}
					goto IL_021B;
				}
				case 8:
					goto IL_027C;
				case 9:
					num2 = 7;
					continue;
				case 10:
					goto IL_00B9;
				case 11:
				{
					string attribute;
					if (attribute.StartsWith(ClipboardData.b("፳ѵ\u1977ṹᕻ᭽\uee7f\uf681", num)))
					{
						num2 = 3;
						continue;
					}
					num2 = 0;
					continue;
				}
				case 12:
				{
					string localName;
					if (!(localName == ClipboardData.b("ታήᑷᙹ", num)))
					{
						num2 = 13;
						continue;
					}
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
						string attribute = xmlReader.GetAttribute(ClipboardData.b("s\u0f75ࡷό", num));
						break;
					}
					}
					num2 = 11;
					continue;
				}
				case 13:
					num2 = 18;
					continue;
				case 14:
					goto IL_021B;
				case 15:
					num2 = 20;
					continue;
				case 16:
					num2 = 6;
					continue;
				case 17:
					if (true)
					{
					}
					goto IL_021B;
				case 18:
					goto IL_021B;
				case 19:
					goto IL_021B;
				case 20:
				{
					string localName;
					if ((localName = xmlReader.LocalName) != null)
					{
						num2 = 16;
						continue;
					}
					goto IL_021B;
				}
				case 21:
					return;
				case 22:
					num2 = 12;
					continue;
				}
				if (A_0.LocalName != ClipboardData.b("ᙳ\u1775᭷ᅹ᭻౽\uef7f\uf781\uea83\ue285", num))
				{
					num2 = 10;
					continue;
				}
				Stream stream = this.ᜢ(A_0);
				xmlReader = spr\u23D7.ᜀ(stream);
				color = this.ᜃ(xmlReader.GetAttribute(ClipboardData.b("\u1773\u1975ᑷᕹ\u0e7b", num), ClipboardData.b("ᱳɵ౷\u0a79䙻兽꽿\uf181\ue783\uee85\ued87\ue789\ued8bﶍ뺏\ufd91\ue493\uf395\uf697\ue299\uf19b\uf29d욟춡횣쮥즧\udea9\udfab肭\udfaf삱펳馵쾷햹캻\udabd낿냁ꯃꗅ귇막뿋ꟍ뻏뗑맓뫕\uf7d7\ue8d9\uecdb\ueedd훟췡解蟥臧蓩", num)));
				this.ᜄ.Background.Color = color;
				this.ᜄ.Background.Type = BackgroundType.Color;
				num2 = 14;
				continue;
				IL_021B:
				num2 = 2;
				continue;
				IL_027C:
				this.ᜀ(xmlReader, this.ᜄ.Background);
				num2 = 17;
			}
			IL_00B9:
			throw new XmlException(ClipboardData.b("ᙳ\u1775᭷ᅹ᭻౽\uef7f\uf781\uea83\ue285", num));
		}
		}
	}

	// Token: 0x06001F2F RID: 7983 RVA: 0x002039C0 File Offset: 0x002029C0
	private void ᜀ(XmlReader A_0, Background A_1)
	{
		int num = 11;
		string text;
		for (;;)
		{
			IL_0031:
			string attribute = A_0.GetAttribute(ClipboardData.b("հੲմቶ", num));
			string attribute2 = A_0.GetAttribute(ClipboardData.b("ᡰ\u1772", num), ClipboardData.b("ᥰݲŴݶ䍸呺剼౾\ue280\ueb82\ue084\uea86\ue888\uf88aꎌ\ue08e\ue190\uf692ﮔ\uef96\uf498\uf79aﮜ\uf09e펠캢쒤펦\udaa8薪슬\uddae횰鲲\udab4톶\udfb8튺\udebc\udabe藀곂ꛄ닆\ua4c8껊ꏌ믎ﻐ\ue1d2\ue5d4\ue7d6\uefd8\uf4da꿜뫞跠苢釤軦蛨藪黬蟮飰菲蛴", num));
			for (;;)
			{
				IL_0069:
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (!this.\u1717().ContainsKey(text))
						{
							goto IL_0155;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0069;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					case 1:
						A_1.Type = ((attribute == ClipboardData.b("հ\u1a72ᥴቶ", num)) ? BackgroundType.Texture : BackgroundType.Picture);
						text = this.ᜁ(attribute2, false, false);
						num2 = 0;
						continue;
					case 2:
						A_1.ImageRecord = this.ᜄ.Images.ᜀ(this.\u1717()[text]);
						num2 = 4;
						continue;
					case 3:
						goto IL_00F2;
					case 4:
						return;
					case 5:
						if (true)
						{
						}
						num2 = 6;
						continue;
					case 6:
						if (attribute2 == null)
						{
							num2 = 3;
							continue;
						}
						num2 = 1;
						continue;
					case 7:
						if (attribute != null)
						{
							num2 = 5;
							continue;
						}
						return;
					}
					goto IL_0031;
				}
			}
		}
		return;
		IL_00F2:
		return;
		IL_0155:
		A_1.ImageBytes = this.ᜮ(text);
		this.\u1717().Add(text, A_1.ImageRecord.ᜀ());
	}

	// Token: 0x06001F30 RID: 7984 RVA: 0x00203B48 File Offset: 0x00202B48
	private spr\u2215 ᜀ(IDocumentObject A_0)
	{
		spr\u2215 spr_u;
		for (;;)
		{
			spr_u = null;
			int num = 6;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0 is Footnote)
					{
						num = 5;
						continue;
					}
					num = 2;
					continue;
				case 1:
					spr_u = (A_0 as spr\u1AE7).ᜆ().ᜂ().ᜐ();
					if (true)
					{
					}
					num = 10;
					continue;
				case 2:
					if (A_0 is Comment)
					{
						num = 8;
						continue;
					}
					num = 11;
					continue;
				case 3:
					return spr_u;
				case 4:
					return spr_u;
				case 5:
					spr_u = (A_0 as Footnote).TextBody.ᜐ();
					num = 9;
					continue;
				case 6:
					if (A_0 is HeaderFooter)
					{
						num = 7;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				case 7:
					spr_u = (A_0 as HeaderFooter).ᜐ();
					num = 4;
					continue;
				case 8:
					spr_u = (A_0 as Comment).Body.ᜐ();
					num = 12;
					continue;
				case 9:
					return spr_u;
				case 10:
					return spr_u;
				case 11:
					if (A_0 is spr\u1AE7)
					{
						num = 1;
						continue;
					}
					spr_u = this.ᜄ.LastSection.ᜀ();
					num = 3;
					continue;
				case 12:
					return spr_u;
				}
				break;
			}
		}
		return spr_u;
	}

	// Token: 0x06001F31 RID: 7985 RVA: 0x00203CE4 File Offset: 0x00202CE4
	private void ᜀ(XmlReader A_0, sprờ A_1)
	{
		int num = 12;
		int num2 = 25;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 7;
				continue;
			case 1:
			{
				bool flag;
				if (!flag)
				{
					num2 = 22;
					continue;
				}
				goto IL_01EF;
			}
			case 2:
				num2 = 8;
				continue;
			case 3:
				goto IL_01C9;
			case 4:
				goto IL_01C9;
			case 5:
				return;
			case 7:
			{
				string localName;
				if (!(localName == ClipboardData.b("ű\u1073ɵ㵷ᑹ\u187b\u2e7d\uf27f", num)))
				{
					num2 = 16;
					continue;
				}
				this.ᜌ(A_0, A_1.ᜅ());
				num2 = 3;
				continue;
			}
			case 8:
			{
				string localName;
				if (!(localName == ClipboardData.b("ű\u1073ɵ㭷ᕹቻ\u0a7d\ue57f\uec81\uf083", num)))
				{
					num2 = 0;
					continue;
				}
				this.ᜀ(A_0, A_1.ᜇ());
				num2 = 15;
				continue;
			}
			case 9:
				return;
			case 10:
				num2 = 12;
				continue;
			case 11:
				goto IL_01EF;
			case 12:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 13;
					continue;
				}
				goto IL_01C9;
			}
			case 13:
				num2 = 24;
				continue;
			case 14:
				goto IL_01EF;
			case 15:
				goto IL_01C9;
			case 16:
				num2 = 23;
				continue;
			case 17:
			{
				if (A_0.IsEmptyElement)
				{
					num2 = 9;
					continue;
				}
				bool flag = false;
				string localName2 = A_0.LocalName;
				A_0.Read();
				this.ᜀ(A_0);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num2 = 14;
					continue;
				}
				break;
			}
			case 18:
			{
				string localName2;
				if (!(A_0.LocalName != localName2))
				{
					num2 = 5;
					continue;
				}
				bool flag = false;
				num2 = 20;
				continue;
			}
			case 19:
				num2 = 17;
				continue;
			case 20:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 10;
					continue;
				}
				A_0.Read();
				num2 = 26;
				continue;
			case 21:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 19;
					continue;
				}
				A_0.Read();
				num2 = 6;
				continue;
			case 22:
				A_0.Read();
				num2 = 11;
				continue;
			case 23:
				goto IL_01C9;
			case 24:
			{
				string localName;
				if (!(localName == ClipboardData.b("ű\u1073ɵ⡷ࡹ", num)))
				{
					num2 = 2;
					continue;
				}
				this.ᜀ(A_0, A_1.ᜀ());
				num2 = 4;
				continue;
			}
			case 26:
				goto IL_01EF;
			}
			IL_00FA:
			num2 = 21;
			continue;
			goto IL_00FA;
			IL_01C9:
			if (true)
			{
			}
			num2 = 1;
			continue;
			IL_01EF:
			num2 = 18;
		}
	}

	// Token: 0x06001F32 RID: 7986 RVA: 0x00203FF8 File Offset: 0x00202FF8
	private void ᜀ(XmlReader A_0, spr\u1AD2 A_1)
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
		this.ᜐ(A_0, A_1.ᜂ());
	}

	// Token: 0x06001F33 RID: 7987 RVA: 0x00204040 File Offset: 0x00203040
	private void ᜁ(XmlReader A_0, spr\u1AE7 A_1)
	{
		int num = 15;
		int num2 = 23;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				string localName;
				if (!(localName == ClipboardData.b("ٴ፶൸⭺\u0f7c", num)))
				{
					num2 = 8;
					continue;
				}
				this.ᜀ(A_0, A_1.ᜈ());
				num2 = 15;
				continue;
			}
			case 1:
				num2 = 0;
				continue;
			case 2:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 4;
					continue;
				}
				A_0.Read();
				num2 = 13;
				continue;
			case 3:
				goto IL_01C0;
			case 4:
				num2 = 24;
				continue;
			case 5:
				num2 = 17;
				continue;
			case 6:
				return;
			case 7:
				goto IL_01C0;
			case 8:
				num2 = 21;
				continue;
			case 9:
				return;
			case 10:
				goto IL_01C0;
			case 11:
			{
				string localName;
				if (!(localName == ClipboardData.b("ٴ፶൸㹺፼᭾톀\uf182", num)))
				{
					num2 = 5;
					continue;
				}
				this.ᜌ(A_0, A_1.ᜏ());
				num2 = 14;
				continue;
			}
			case 12:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 1;
					continue;
				}
				goto IL_01A2;
			}
			case 14:
				goto IL_01A2;
			case 15:
				goto IL_01A2;
			case 16:
			{
				bool flag;
				if (!flag)
				{
					num2 = 20;
					continue;
				}
				goto IL_01C0;
			}
			case 17:
				goto IL_02F4;
			case 18:
				goto IL_01A2;
			case 19:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_02F4;
				default:
				{
					if (false)
					{
					}
					string localName2;
					if (!(A_0.LocalName != localName2))
					{
						num2 = 6;
						continue;
					}
					bool flag = false;
					num2 = 26;
					continue;
				}
				}
				break;
			case 20:
				A_0.Read();
				num2 = 3;
				continue;
			case 21:
			{
				string localName;
				if (!(localName == ClipboardData.b("ٴ፶൸㡺ቼᅾ\uf580\ue682\ueb84\uf386", num)))
				{
					num2 = 22;
					continue;
				}
				this.ᜀ(A_0, A_1);
				num2 = 18;
				continue;
			}
			case 22:
				num2 = 11;
				continue;
			case 24:
			{
				if (A_0.IsEmptyElement)
				{
					num2 = 9;
					continue;
				}
				bool flag = false;
				string localName2 = A_0.LocalName;
				A_0.Read();
				this.ᜀ(A_0);
				num2 = 10;
				continue;
			}
			case 25:
				if (true)
				{
				}
				num2 = 12;
				continue;
			case 26:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 25;
					continue;
				}
				A_0.Read();
				num2 = 7;
				continue;
			}
			IL_00F5:
			num2 = 2;
			continue;
			goto IL_00F5;
			IL_01A2:
			num2 = 16;
			continue;
			IL_02F4:
			goto IL_01A2;
			IL_01C0:
			num2 = 19;
		}
	}

	// Token: 0x06001F34 RID: 7988 RVA: 0x00204348 File Offset: 0x00203348
	private void ᜀ(XmlReader A_0, ParagraphItemCollection A_1)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 14;
			Stream stream;
			for (;;)
			{
				Document document;
				switch (num2)
				{
				case 0:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 44;
						continue;
					}
					goto IL_056A;
				}
				case 1:
					goto IL_0819;
				case 2:
					goto IL_05AD;
				case 3:
					num2 = 27;
					continue;
				case 4:
					num2 = 15;
					continue;
				case 5:
					goto IL_056A;
				case 6:
					goto IL_0155;
				case 7:
				{
					string localName2;
					if (!(A_0.LocalName != localName2))
					{
						num2 = 43;
						continue;
					}
					bool flag = false;
					num2 = 23;
					continue;
				}
				case 8:
					try
					{
						num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								IEnumerator enumerator;
								if (!enumerator.MoveNext())
								{
									num2 = 3;
									continue;
								}
								Section section = (Section)enumerator.Current;
								IEnumerator enumerator2 = section.Body.Items.GetEnumerator();
								num2 = 2;
								continue;
							}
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
									break;
								}
								break;
							case 2:
								try
								{
									num2 = 8;
									for (;;)
									{
										DocumentObject documentObject;
										switch (num2)
										{
										case 0:
											if (documentObject is Paragraph)
											{
												num2 = 4;
												continue;
											}
											goto IL_0350;
										case 1:
											goto IL_0452;
										case 3:
											if (A_1 != null)
											{
												num2 = 6;
												continue;
											}
											goto IL_0350;
										case 4:
										{
											IEnumerator enumerator3 = (documentObject as Paragraph).Items.GetEnumerator();
											num2 = 9;
											continue;
										}
										case 5:
											goto IL_0446;
										case 6:
											num2 = 0;
											continue;
										case 7:
										{
											IEnumerator enumerator2;
											if (!enumerator2.MoveNext())
											{
												num2 = 5;
												continue;
											}
											documentObject = (DocumentObject)enumerator2.Current;
											num2 = 3;
											continue;
										}
										case 9:
											try
											{
												num2 = 3;
												for (;;)
												{
													switch (num2)
													{
													case 0:
													{
														IEnumerator enumerator3;
														if (!enumerator3.MoveNext())
														{
															num2 = 2;
															continue;
														}
														DocumentObject documentObject2 = (DocumentObject)enumerator3.Current;
														A_1.Add(documentObject2.Clone());
														num2 = 4;
														continue;
													}
													case 1:
														goto IL_03F8;
													case 2:
														num2 = 1;
														continue;
													}
													IL_03AB:
													num2 = 0;
													continue;
													goto IL_03AB;
												}
												IL_03F8:
												break;
											}
											finally
											{
												for (;;)
												{
													IEnumerator enumerator3;
													IDisposable disposable = enumerator3 as IDisposable;
													num2 = 1;
													for (;;)
													{
														switch (num2)
														{
														case 0:
															disposable.Dispose();
															num2 = 2;
															continue;
														case 1:
															if (disposable != null)
															{
																num2 = 0;
																continue;
															}
															goto IL_0445;
														case 2:
															goto IL_0443;
														}
														break;
													}
												}
												IL_0443:
												IL_0445:;
											}
											goto IL_0446;
										}
										IL_02E9:
										num2 = 7;
										continue;
										goto IL_02E9;
										IL_0350:
										this.ᜄ.LastSection.Body.Items.Add(documentObject.Clone());
										num2 = 2;
										continue;
										IL_0446:
										num2 = 1;
									}
									IL_0452:;
								}
								finally
								{
									for (;;)
									{
										IEnumerator enumerator2;
										IDisposable disposable2 = enumerator2 as IDisposable;
										num2 = 1;
										for (;;)
										{
											switch (num2)
											{
											case 0:
												disposable2.Dispose();
												num2 = 2;
												continue;
											case 1:
												if (disposable2 != null)
												{
													num2 = 0;
													continue;
												}
												goto IL_049C;
											case 2:
												goto IL_049A;
											}
											break;
										}
									}
									IL_049A:
									IL_049C:;
								}
								break;
							case 3:
								num2 = 4;
								continue;
							case 4:
								goto IL_0501;
							}
							IL_049D:
							num2 = 0;
							continue;
							goto IL_049D;
						}
						IL_0501:
						goto IL_08BE;
					}
					finally
					{
						for (;;)
						{
							IEnumerator enumerator;
							IDisposable disposable3 = enumerator as IDisposable;
							num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									disposable3.Dispose();
									num2 = 2;
									continue;
								case 1:
									if (disposable3 != null)
									{
										num2 = 0;
										continue;
									}
									goto IL_054E;
								case 2:
									goto IL_054C;
								}
								break;
							}
						}
						IL_054C:
						IL_054E:;
					}
					goto IL_054F;
					IL_08BE:
					Document.IsCloneParagraphCheckFormat = false;
					num2 = 11;
					continue;
				case 9:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 29;
						continue;
					}
					A_0.Read();
					num2 = 34;
					continue;
				case 10:
				{
					string attribute;
					string text = this.\u1718()[attribute].Value.ToString();
					stream = this.\u1715(text);
					num2 = 32;
					continue;
				}
				case 11:
					goto IL_054F;
				case 12:
					A_0.Read();
					num2 = 35;
					continue;
				case 13:
				{
					string attribute2;
					attribute2 == ClipboardData.b("\u1a6dɯݱᅳ", num);
					num2 = 5;
					continue;
				}
				case 15:
				{
					string text2;
					if (!(text2 == ClipboardData.b("੭Ὧᅱ", num)))
					{
						num2 = 33;
						continue;
					}
					document.LoadFromStream(stream, FileFormat.Doc);
					num2 = 25;
					continue;
				}
				case 16:
				{
					string attribute2;
					if (!(attribute2 == ClipboardData.b("\u1a6d", num)))
					{
						num2 = 13;
						continue;
					}
					goto IL_056A;
				}
				case 17:
					goto IL_0565;
				case 18:
					if (stream != null)
					{
						num2 = 28;
						continue;
					}
					goto IL_08D5;
				case 19:
				{
					string text2;
					if (!(text2 == ClipboardData.b("ᱭѯᑱ", num)))
					{
						num2 = 21;
						continue;
					}
					document.LoadFromStream(stream, FileFormat.Rtf);
					num2 = 31;
					continue;
				}
				case 20:
					if (!A_0.IsEmptyElement)
					{
						num2 = 12;
						continue;
					}
					goto IL_01F0;
				case 21:
					num2 = 6;
					continue;
				case 22:
				{
					string localName;
					if (localName == ClipboardData.b("\u036dᅯٱ\u1773ṵ⭷ࡹύ", num))
					{
						num2 = 30;
						continue;
					}
					goto IL_056A;
				}
				case 23:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 39;
						continue;
					}
					A_0.Read();
					num2 = 1;
					continue;
				case 24:
					goto IL_0819;
				case 25:
					goto IL_0155;
				case 26:
				{
					if (true)
					{
					}
					bool flag;
					if (!flag)
					{
						num2 = 40;
						continue;
					}
					goto IL_0819;
				}
				case 27:
				{
					string text2;
					if (!(text2 == ClipboardData.b("੭Ὧᅱ\u0c73", num)))
					{
						num2 = 4;
						continue;
					}
					document.LoadFromStream(stream, FileFormat.Docx);
					num2 = 37;
					continue;
				}
				case 28:
				{
					string text;
					string text3 = text.Substring(text.LastIndexOf('.') + 1).ToLower();
					stream.Position = 0L;
					document = new Document();
					num2 = 42;
					continue;
				}
				case 29:
				{
					stream = null;
					bool flag = false;
					string text = string.Empty;
					string localName2 = A_0.LocalName;
					A_0.LocalName == ClipboardData.b("\u0f6dᱯٱ㝳ṵ൷ᑹ\u177b", num);
					string attribute = A_0.GetAttribute(ClipboardData.b("ݭᑯ", num), ClipboardData.b("٭ѯٱѳ䱵坷啹\u0f7bᵽ\ue87f\ue781\ue983\ue785ﮇꒉ\ue38bﺍ\uf58fﲑ\uec93ﮕ\uf497ﲙ\uf39b\uec9d춟쎡킣향蚧얩\udeab즭龯\uddb1튳킵톷\ud9b9\ud9bb諾꾿ꇁ뇃ꯅ귇\ua4c9룋\ue1cd\ue2cf\ue2d1\ue4d3\ue0d5\uf7d7꣙맛닝臟雡跣觥蛧駩蓫蟭胯臱", num));
					num2 = 41;
					continue;
				}
				case 30:
				{
					string attribute2 = A_0.GetAttribute(ClipboardData.b("ᡭᅯṱ", num), ClipboardData.b("٭ѯٱѳ䱵坷啹\u0f7bᵽ\ue87f\ue781\ue983\ue785ﮇꒉ\ue38bﺍ\uf58fﲑ\uec93ﮕ\uf497ﲙ\uf39b\uec9d춟쎡킣향蚧얩\udeab즭龯얱\udbb3쒵\udcb7쪹캻톽ꎿꟁ럃뗅ꇇ\ua4c9ꯋꏍ볏\ufdd1\ue6d3\ue6d5\ue8d7\uecd9\uf3db돝臟诡諣", num));
					num2 = 16;
					continue;
				}
				case 31:
					goto IL_0155;
				case 32:
					goto IL_05AD;
				case 33:
					num2 = 19;
					continue;
				case 35:
					goto IL_0819;
				case 36:
				{
					Document.IsCloneParagraphCheckFormat = true;
					IEnumerator enumerator = document.Sections.GetEnumerator();
					num2 = 8;
					continue;
				}
				case 37:
					goto IL_0155;
				case 38:
					if (document.Sections.Count > 0)
					{
						num2 = 36;
						continue;
					}
					goto IL_054F;
				case 39:
					num2 = 0;
					continue;
				case 40:
					A_0.Read();
					num2 = 24;
					continue;
				case 41:
				{
					string attribute;
					if (this.\u1718().ContainsKey(attribute))
					{
						num2 = 10;
						continue;
					}
					string text = attribute;
					stream = this.\u1715(attribute);
					num2 = 2;
					continue;
				}
				case 42:
				{
					string text2;
					string text3;
					if ((text2 = text3) != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_0155;
				}
				case 43:
					goto IL_01F0;
				case 44:
					num2 = 22;
					continue;
				}
				goto IL_00E0;
				IL_0155:
				num2 = 38;
				continue;
				IL_01F0:
				num2 = 18;
				continue;
				IL_054F:
				document.Close();
				document = null;
				num2 = 17;
				continue;
				IL_056A:
				num2 = 26;
				continue;
				IL_05AD:
				num2 = 20;
				continue;
				IL_0819:
				num2 = 7;
				continue;
				IL_0861:
				num2 = 9;
				continue;
				IL_00E0:
				goto IL_0861;
			}
			IL_0565:
			IL_08D5:
			stream.Dispose();
			return;
		}
		}
	}

	// Token: 0x06001F35 RID: 7989 RVA: 0x00204C7C File Offset: 0x00203C7C
	private Stream \u1715(string A_0)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			spr\u22A5 spr_u22A;
			spr\u22A5 spr_u22A2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00FF;
				case 1:
					goto IL_0068;
				case 2:
					if (spr_u22A != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_010F;
				case 4:
					if (spr_u22A2 != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_00B6;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0068;
					default:
						goto IL_00AE;
					}
					break;
				}
				if (true)
				{
				}
				if (A_0.Contains(ClipboardData.b("婴", num)))
				{
					num2 = 1;
					continue;
				}
				spr_u22A = this.ᜀ(ClipboardData.b("ɴᡶ\u0b78ὺ剼", num), A_0);
				num2 = 2;
				continue;
				IL_0068:
				string text = A_0.Substring(0, A_0.LastIndexOf('/') + 1);
				string text2 = A_0.Substring(A_0.LastIndexOf('/') + 1);
				spr_u22A2 = this.ᜀ(text, text2);
				num2 = 4;
			}
			IL_00AE:
			if (false)
			{
			}
			return spr_u22A.ᜁ();
			IL_00B6:
			return null;
			IL_00FF:
			return spr_u22A2.ᜁ();
			IL_010F:
			return null;
		}
		}
	}

	// Token: 0x06001F36 RID: 7990 RVA: 0x00204DA4 File Offset: 0x00203DA4
	private void ᜌ(XmlReader A_0, CharacterFormat A_1)
	{
		int num = 3;
		int num2 = 11;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				num2 = 4;
				continue;
			case 1:
				this.ᜋ(A_0, A_1);
				num2 = 2;
				continue;
			case 2:
				goto IL_006E;
			case 3:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 16;
					continue;
				}
				goto IL_006E;
			}
			case 4:
			{
				if (A_0.IsEmptyElement)
				{
					num2 = 10;
					continue;
				}
				bool flag = false;
				string localName2 = A_0.LocalName;
				A_0.Read();
				this.ᜀ(A_0);
				num2 = 17;
				continue;
			}
			case 5:
				return;
			case 6:
				num2 = 3;
				continue;
			case 7:
			{
				string localName;
				if (localName == ClipboardData.b("᭨㭪Ὤ", num))
				{
					num2 = 1;
					continue;
				}
				goto IL_006E;
			}
			case 8:
				goto IL_014F;
			case 9:
				goto IL_014F;
			case 10:
				return;
			case 12:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 6;
					continue;
				}
				A_0.Read();
				num2 = 8;
				continue;
			case 13:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 0;
					continue;
				}
				A_0.Read();
				num2 = 15;
				continue;
			case 14:
				A_0.Read();
				num2 = 9;
				continue;
			case 16:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					num2 = 7;
					continue;
				}
				break;
			case 17:
				goto IL_014F;
			case 18:
			{
				string localName2;
				if (!(A_0.LocalName != localName2))
				{
					num2 = 5;
					continue;
				}
				bool flag = false;
				num2 = 12;
				continue;
			}
			case 19:
			{
				bool flag;
				if (!flag)
				{
					num2 = 14;
					continue;
				}
				goto IL_014F;
			}
			}
			goto IL_0069;
			IL_006E:
			num2 = 19;
			continue;
			IL_0101:
			num2 = 13;
			continue;
			IL_0069:
			goto IL_0101;
			IL_014F:
			num2 = 18;
		}
	}

	// Token: 0x06001F37 RID: 7991 RVA: 0x00204FDC File Offset: 0x00203FDC
	private void ᜀ(XmlReader A_0, spr\u1AE7 A_1)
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
		this.ᜏ(A_0, A_1);
	}

	// Token: 0x06001F38 RID: 7992 RVA: 0x00205020 File Offset: 0x00204020
	private void ᜀ(XmlReader A_0, spr\u1803 A_1)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 50;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0284;
				case 1:
					num2 = 11;
					continue;
				case 2:
				{
					string attribute;
					if (!(attribute == ClipboardData.b("ٴ፶൸㝺ቼ᱾\uea80\ue682\ue184", num)))
					{
						num2 = 1;
						continue;
					}
					A_1.ᜀ(LockSettings.SDTLocked);
					num2 = 10;
					continue;
				}
				case 3:
					goto IL_0284;
				case 4:
				{
					string attribute2;
					if (attribute2 != string.Empty)
					{
						num2 = 14;
						continue;
					}
					goto IL_0750;
				}
				case 5:
					goto IL_0284;
				case 6:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 12;
						continue;
					}
					A_0.Read();
					num2 = 57;
					continue;
				case 7:
					A_0.Read();
					num2 = 48;
					continue;
				case 8:
					goto IL_0284;
				case 9:
					goto IL_0284;
				case 10:
					goto IL_0284;
				case 11:
				{
					string attribute;
					if (!(attribute == ClipboardData.b("ٴ፶൸㡺ቼᅾ\uf580\ue682\ueb84\uf386얈\ue48a\uee8c\ue48e\uf490\uf792", num)))
					{
						num2 = 53;
						continue;
					}
					A_1.ᜀ(LockSettings.SDTContentLocked);
					num2 = 27;
					continue;
				}
				case 12:
					num2 = 17;
					continue;
				case 13:
					goto IL_0750;
				case 14:
				{
					string attribute2;
					A_1.ᜏ().ᜀ(attribute2);
					num2 = 13;
					continue;
				}
				case 15:
				{
					string attribute;
					if ((attribute = A_0.GetAttribute(ClipboardData.b("ʹᙶᕸ", num), ClipboardData.b("ᵴͶ൸\u0b7a䝼偾꺀\uf082\ue684\uef86\uec88\ue68a\uec8cﲎ뾐ﲒ\ue594\uf296\uf798\ue39a\uf09c\uf39e잠첢\ud7a4쪦좨\udfaa\udeac膮\udeb0솲튴颶캸풺쾼\udbbe뇀뇂\uaac4꓆곈룊뻌ꛎ뿐듒룔믖\uf6d8\ue9da\ueddc\uefdeퟠ쳢裤蛦胨藪", num))) != null)
					{
						num2 = 38;
						continue;
					}
					goto IL_0284;
				}
				case 16:
					goto IL_0284;
				case 17:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 54;
						continue;
					}
					goto IL_0284;
				}
				case 18:
				{
					string attribute;
					if (!(attribute == ClipboardData.b("ᙴᡶ\u1778\u0f7a\u187cᅾ\uf580쾂\uea84\ue486\ue288\uee8a\ue98c", num)))
					{
						num2 = 40;
						continue;
					}
					A_1.ᜀ(LockSettings.ContentLocked);
					num2 = 42;
					continue;
				}
				case 19:
					goto IL_0284;
				case 20:
				{
					bool flag;
					if (!flag)
					{
						num2 = 7;
						continue;
					}
					goto IL_03A9;
				}
				case 21:
					num2 = 8;
					continue;
				case 22:
					goto IL_0284;
				case 23:
					num2 = 31;
					continue;
				case 24:
					goto IL_0284;
				case 25:
					return;
				case 26:
					num2 = 19;
					continue;
				case 27:
					goto IL_0284;
				case 28:
					goto IL_0284;
				case 29:
					if (spr᧓.ᝠ == null)
					{
						num2 = 43;
						continue;
					}
					goto IL_0170;
				case 30:
					return;
				case 31:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_05AC;
					default:
					{
						if (false)
						{
						}
						int num3;
						switch (num3)
						{
						case 0:
							A_1.ᜃ(A_0.GetAttribute(ClipboardData.b("ʹᙶᕸ", num), ClipboardData.b("ᵴͶ൸\u0b7a䝼偾꺀\uf082\ue684\uef86\uec88\ue68a\uec8cﲎ뾐ﲒ\ue594\uf296\uf798\ue39a\uf09c\uf39e잠첢\ud7a4쪦좨\udfaa\udeac膮\udeb0솲튴颶캸풺쾼\udbbe뇀뇂\uaac4꓆곈룊뻌ꛎ뿐듒룔믖\uf6d8\ue9da\ueddc\uefdeퟠ쳢裤蛦胨藪", num)));
							num2 = 24;
							continue;
						case 1:
							A_1.ᜁ(true);
							num2 = 5;
							continue;
						case 2:
							A_1.ᜀ(A_0.GetAttribute(ClipboardData.b("ʹᙶᕸ", num), ClipboardData.b("ᵴͶ൸\u0b7a䝼偾꺀\uf082\ue684\uef86\uec88\ue68a\uec8cﲎ뾐ﲒ\ue594\uf296\uf798\ue39a\uf09c\uf39e잠첢\ud7a4쪦좨\udfaa\udeac膮\udeb0솲튴颶캸풺쾼\udbbe뇀뇂\uaac4꓆곈룊뻌ꛎ뿐듒룔믖\uf6d8\ue9da\ueddc\uefdeퟠ쳢裤蛦胨藪", num)));
							num2 = 59;
							continue;
						case 3:
							A_1.ᜃ(true);
							num2 = 0;
							continue;
						case 4:
							A_1.ᜀ(true);
							num2 = 35;
							continue;
						case 5:
							A_1.ᜂ(true);
							num2 = 9;
							continue;
						case 6:
							A_1.ᜀ(StructureDocumentType.Equation);
							num2 = 36;
							continue;
						case 7:
							A_1.ᜀ(StructureDocumentType.Picture);
							num2 = 51;
							continue;
						case 8:
							A_1.ᜀ(StructureDocumentType.Text);
							num2 = 49;
							continue;
						case 9:
							A_1.ᜀ(StructureDocumentType.RichText);
							num2 = 44;
							continue;
						case 10:
							A_1.ᜀ(StructureDocumentType.ComboBox);
							A_1.ᜀ(new sprᢾ());
							A_1.ᜉ().ᜀ(A_0.GetAttribute(ClipboardData.b("ᥴᙶ\u0a78\u0f7a⭼Ṿ\ued80\uf682\ue084", num), ClipboardData.b("ᵴͶ൸\u0b7a䝼偾꺀\uf082\ue684\uef86\uec88\ue68a\uec8cﲎ뾐ﲒ\ue594\uf296\uf798\ue39a\uf09c\uf39e잠첢\ud7a4쪦좨\udfaa\udeac膮\udeb0솲튴颶캸풺쾼\udbbe뇀뇂\uaac4꓆곈룊뻌ꛎ뿐듒룔믖\uf6d8\ue9da\ueddc\uefdeퟠ쳢裤蛦胨藪", num)));
							this.ᜀ(A_0, A_1.ᜉ());
							num2 = 16;
							continue;
						case 11:
							A_1.ᜀ(StructureDocumentType.DropDownList);
							A_1.ᜀ(new spr\u24AE());
							A_1.ᜆ().ᜀ(A_0.GetAttribute(ClipboardData.b("ᥴᙶ\u0a78\u0f7a⭼Ṿ\ued80\uf682\ue084", num), ClipboardData.b("ᵴͶ൸\u0b7a䝼偾꺀\uf082\ue684\uef86\uec88\ue68a\uec8cﲎ뾐ﲒ\ue594\uf296\uf798\ue39a\uf09c\uf39e잠첢\ud7a4쪦좨\udfaa\udeac膮\udeb0솲튴颶캸풺쾼\udbbe뇀뇂\uaac4꓆곈룊뻌ꛎ뿐듒룔믖\uf6d8\ue9da\ueddc\uefdeퟠ쳢裤蛦胨藪", num)));
							this.ᜀ(A_0, A_1.ᜆ());
							num2 = 52;
							continue;
						case 12:
							num2 = 15;
							continue;
						case 13:
						{
							A_1.ᜀ(new spr\u2319());
							A_1.ᜀ(StructureDocumentType.DatePicker);
							string attribute2 = A_0.GetAttribute(ClipboardData.b("፴ɶᕸ\u177a㥼Ṿ\uf580\ue682", num), ClipboardData.b("ᵴͶ൸\u0b7a䝼偾꺀\uf082\ue684\uef86\uec88\ue68a\uec8cﲎ뾐ﲒ\ue594\uf296\uf798\ue39a\uf09c\uf39e잠첢\ud7a4쪦좨\udfaa\udeac膮\udeb0솲튴颶캸풺쾼\udbbe뇀뇂\uaac4꓆곈룊뻌ꛎ뿐듒룔믖\uf6d8\ue9da\ueddc\uefdeퟠ쳢裤蛦胨藪", num));
							num2 = 4;
							continue;
						}
						case 14:
							A_1.ᜀ(new spr\u1FAF());
							A_1.ᜄ().ᜀ(A_0.GetAttribute(ClipboardData.b("൴ݶᡸ\u0f7aᕼ", num), ClipboardData.b("ᵴͶ൸\u0b7a䝼偾꺀\uf082\ue684\uef86\uec88\ue68a\uec8cﲎ뾐ﲒ\ue594\uf296\uf798\ue39a\uf09c\uf39e잠첢\ud7a4쪦좨\udfaa\udeac膮\udeb0솲튴颶캸풺쾼\udbbe뇀뇂\uaac4꓆곈룊뻌ꛎ뿐듒룔믖\uf6d8\ue9da\ueddc\uefdeퟠ쳢裤蛦胨藪", num)));
							A_1.ᜄ().ᜂ(A_0.GetAttribute(ClipboardData.b("ٴͶᙸॺ\u187c㙾\uf580\ue682\ue884캆춈", num), ClipboardData.b("ᵴͶ൸\u0b7a䝼偾꺀\uf082\ue684\uef86\uec88\ue68a\uec8cﲎ뾐ﲒ\ue594\uf296\uf798\ue39a\uf09c\uf39e잠첢\ud7a4쪦좨\udfaa\udeac膮\udeb0솲튴颶캸풺쾼\udbbe뇀뇂\uaac4꓆곈룊뻌ꛎ뿐듒룔믖\uf6d8\ue9da\ueddc\uefdeퟠ쳢裤蛦胨藪", num)));
							A_1.ᜄ().ᜁ(A_0.GetAttribute(ClipboardData.b("մնᱸᵺᑼݾ첀\ue282\uf584\uf786\ue088\ue58a\uea8cﲎ", num), ClipboardData.b("ᵴͶ൸\u0b7a䝼偾꺀\uf082\ue684\uef86\uec88\ue68a\uec8cﲎ뾐ﲒ\ue594\uf296\uf798\ue39a\uf09c\uf39e잠첢\ud7a4쪦좨\udfaa\udeac膮\udeb0솲튴颶캸풺쾼\udbbe뇀뇂\uaac4꓆곈룊뻌ꛎ뿐듒룔믖\uf6d8\ue9da\ueddc\uefdeퟠ쳢裤蛦胨藪", num)));
							num2 = 45;
							continue;
						case 15:
							A_1.ᜀ(new spr\u1A70());
							A_1.ᜀ(StructureDocumentType.CheckBox);
							this.ᜀ(A_0, A_1.ᜍ());
							num2 = 22;
							continue;
						case 16:
							A_1.ᜀ(new spr\u259E());
							this.ᜀ(A_0, A_1.ᜎ());
							num2 = 46;
							continue;
						case 17:
							A_1.ᜀ(new spr\u22CC());
							this.ᜀ(A_0, A_1.ᜋ());
							num2 = 28;
							continue;
						default:
							num2 = 21;
							continue;
						}
						break;
					}
					}
					break;
				case 32:
				{
					string localName2;
					if (!(A_0.LocalName != localName2))
					{
						num2 = 25;
						continue;
					}
					bool flag = false;
					num2 = 6;
					continue;
				}
				case 33:
				{
					string attribute;
					if (!(attribute == ClipboardData.b("t\u1976ᕸᑺṼᑾ\ue480\ue782", num)))
					{
						num2 = 26;
						continue;
					}
					A_1.ᜀ(LockSettings.UnLocked);
					num2 = 55;
					continue;
				}
				case 34:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 58;
						continue;
					}
					A_0.Read();
					num2 = 41;
					continue;
				case 35:
					goto IL_0284;
				case 36:
					if (true)
					{
					}
					goto IL_0284;
				case 37:
					goto IL_05AC;
				case 38:
					num2 = 2;
					continue;
				case 39:
					goto IL_03A9;
				case 40:
					num2 = 33;
					continue;
				case 42:
					goto IL_0284;
				case 43:
					spr᧓.ᝠ = new Dictionary<string, int>(18)
					{
						{
							ClipboardData.b("ᱴ፶", num),
							0
						},
						{
							ClipboardData.b("ٴὶᙸ౺ᑼᅾ\ue680펂\ue984\ue486솈\uef8aﾌ", num),
							1
						},
						{
							ClipboardData.b("ᑴ᭶ၸ\u1a7a\u0e7c", num),
							2
						},
						{
							ClipboardData.b("\u1774Ṷ᭸\u177aᑼၾ\ue680\uf182\ue484\uf786\ue188\uf28a", num),
							3
						},
						{
							ClipboardData.b("ᙴṶ൸\u1a7aॼᙾ\uee80\ued82", num),
							4
						},
						{
							ClipboardData.b("Ŵቶᑸ\u0b7aቼൾ\ue080\uf182ﲄ", num),
							5
						},
						{
							ClipboardData.b("\u1074ٶ౸\u1a7aॼᙾ\uee80\ued82", num),
							6
						},
						{
							ClipboardData.b("մṶ\u1a78\u0f7aࡼൾ\ue480", num),
							7
						},
						{
							ClipboardData.b("ŴቶŸ\u0f7a", num),
							8
						},
						{
							ClipboardData.b("ݴṶ\u1a78፺⥼\u1a7e呂\uf782", num),
							9
						},
						{
							ClipboardData.b("ᙴᡶᑸ\u197aቼ㵾\uee80ﮂ", num),
							10
						},
						{
							ClipboardData.b("ᅴնᙸ\u0b7a㥼ၾ\uf680\ued82즄\uee86愈ﾊ", num),
							11
						},
						{
							ClipboardData.b("ᥴᡶ\u1a78ၺ", num),
							12
						},
						{
							ClipboardData.b("ᅴᙶ൸Ṻ", num),
							13
						},
						{
							ClipboardData.b("ᅴᙶ൸\u1a7a㽼ᙾ\uef80\ue782\uec84\ue986\uee88", num),
							14
						},
						{
							ClipboardData.b("ᙴὶᱸ\u187aᙼᵾ\uee80ﮂ", num),
							15
						},
						{
							ClipboardData.b("ᅴᡶ\u1a78⭺ᱼൾ\uf580첂\ue784\ued86", num),
							16
						},
						{
							ClipboardData.b("ᅴᡶ\u1a78⭺ᱼൾ\uf580쾂\uec84\uf486ﶈ", num),
							17
						}
					};
					num2 = 37;
					continue;
				case 44:
					goto IL_0284;
				case 45:
					goto IL_0284;
				case 46:
					goto IL_0284;
				case 47:
				{
					string localName;
					int num3;
					if (spr᧓.ᝠ.TryGetValue(localName, out num3))
					{
						num2 = 23;
						continue;
					}
					goto IL_0284;
				}
				case 48:
					goto IL_03A9;
				case 49:
					goto IL_0284;
				case 51:
					goto IL_0284;
				case 52:
					goto IL_0284;
				case 53:
					num2 = 18;
					continue;
				case 54:
					num2 = 29;
					continue;
				case 55:
					goto IL_0284;
				case 56:
				{
					if (A_0.IsEmptyElement)
					{
						num2 = 30;
						continue;
					}
					bool flag = false;
					string localName2 = A_0.LocalName;
					A_0.Read();
					this.ᜀ(A_0);
					num2 = 39;
					continue;
				}
				case 57:
					goto IL_03A9;
				case 58:
					num2 = 56;
					continue;
				case 59:
					goto IL_0284;
				}
				goto IL_011C;
				IL_0170:
				num2 = 47;
				continue;
				IL_05AC:
				goto IL_0170;
				IL_0284:
				num2 = 20;
				continue;
				IL_03A9:
				num2 = 32;
				continue;
				IL_0750:
				this.ᜀ(A_0, A_1.ᜏ());
				num2 = 3;
				continue;
				IL_07FE:
				num2 = 34;
				continue;
				IL_011C:
				goto IL_07FE;
			}
			return;
		}
		}
	}

	// Token: 0x06001F39 RID: 7993 RVA: 0x00205A98 File Offset: 0x00204A98
	private void ᜀ(XmlReader A_0, spr\u22CC A_1)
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
		this.ᜀ(A_0, A_1);
	}

	// Token: 0x06001F3A RID: 7994 RVA: 0x00205ADC File Offset: 0x00204ADC
	private void ᜀ(XmlReader A_0, spr\u1DC1 A_1)
	{
		int num = 4;
		int num2 = 23;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_01C2;
			case 1:
				return;
			case 2:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 17;
					continue;
				}
				goto IL_01C2;
			}
			case 3:
				goto IL_01E0;
			case 4:
				goto IL_01E0;
			case 5:
				num2 = 18;
				continue;
			case 6:
			{
				bool flag;
				if (!flag)
				{
					num2 = 16;
					continue;
				}
				goto IL_01E0;
			}
			case 7:
			{
				string localName2;
				if (A_0.LocalName != localName2)
				{
					bool flag = false;
					num2 = 20;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0196;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			}
			case 8:
			{
				if (A_0.IsEmptyElement)
				{
					num2 = 11;
					continue;
				}
				bool flag = false;
				string localName2 = A_0.LocalName;
				A_0.Read();
				this.ᜀ(A_0);
				num2 = 3;
				continue;
			}
			case 9:
				goto IL_01C2;
			case 10:
				goto IL_0196;
			case 11:
				return;
			case 12:
				num2 = 8;
				continue;
			case 13:
				goto IL_01C2;
			case 14:
				goto IL_01C2;
			case 15:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 12;
					continue;
				}
				A_0.Read();
				num2 = 25;
				continue;
			case 16:
				A_0.Read();
				num2 = 4;
				continue;
			case 17:
				num2 = 22;
				continue;
			case 18:
			{
				string localName;
				if (!(localName == ClipboardData.b("\u0e69\u036b൭\u206f፱ٳɵ㽷᭹ၻች\ue57f\uf081ﶃ", num)))
				{
					num2 = 10;
					continue;
				}
				A_1.ᜁ(A_0.GetAttribute(ClipboardData.b("ᱩ൫ɭ", num), ClipboardData.b("ɩᡫ\u1a6do䡱孳奵୷\u1979ᑻ᭽\ued7f\ue381\uf783ꢅ\ue787憎\ue98b\ue08d\ue88fﾑ\uf893\uf095\uf797\ue899\uf19bﾝ풟톡誣즥\udaa7충莫\ud9ad\udfaf삱킳욵쪷햹\udfbb\udbbd뎿뇁귃\ua8c5꿇Ꟊꃋ\ue1cd\ue2cf\ue2d1\ue4d3\ue0d5\uf7d7럙뷛럝軟", num)));
				num2 = 14;
				continue;
			}
			case 19:
				num2 = 2;
				continue;
			case 20:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 19;
					continue;
				}
				A_0.Read();
				num2 = 24;
				continue;
			case 21:
			{
				string localName;
				if (!(localName == ClipboardData.b("\u0e69\u036b൭\u206f፱ٳɵ㭷᭹ࡻ᭽\ue77f\ued81\uf683ﾅ", num)))
				{
					num2 = 26;
					continue;
				}
				A_1.ᜀ(A_0.GetAttribute(ClipboardData.b("ᱩ൫ɭ", num), ClipboardData.b("ɩᡫ\u1a6do䡱孳奵୷\u1979ᑻ᭽\ued7f\ue381\uf783ꢅ\ue787憎\ue98b\ue08d\ue88fﾑ\uf893\uf095\uf797\ue899\uf19bﾝ풟톡誣즥\udaa7충莫\ud9ad\udfaf삱킳욵쪷햹\udfbb\udbbd뎿뇁귃\ua8c5꿇Ꟊꃋ\ue1cd\ue2cf\ue2d1\ue4d3\ue0d5\uf7d7럙뷛럝軟", num)));
				num2 = 0;
				continue;
			}
			case 22:
			{
				string localName;
				if (!(localName == ClipboardData.b("\u0e69\u036b൭\u206f፱ٳɵ\u2d77ᑹᕻ\u0f7d\uf57f\ue781", num)))
				{
					num2 = 5;
					continue;
				}
				A_1.ᜀ(true);
				num2 = 9;
				continue;
			}
			case 24:
				goto IL_01E0;
			case 26:
				num2 = 13;
				continue;
			}
			IL_010E:
			num2 = 15;
			continue;
			goto IL_010E;
			IL_0196:
			num2 = 21;
			continue;
			IL_01C2:
			num2 = 6;
			continue;
			IL_01E0:
			if (true)
			{
			}
			num2 = 7;
		}
	}

	// Token: 0x06001F3B RID: 7995 RVA: 0x00205E20 File Offset: 0x00204E20
	private void ᜀ(XmlReader A_0, spr\u259E A_1)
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
		this.ᜀ(A_0, A_1);
	}

	// Token: 0x06001F3C RID: 7996 RVA: 0x00205E64 File Offset: 0x00204E64
	private void ᜀ(XmlReader A_0, spr\u1A70 A_1)
	{
		int num = 0;
		int num2 = 19;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0208;
			case 1:
				num2 = 14;
				continue;
			case 2:
			{
				if (A_0.IsEmptyElement)
				{
					num2 = 10;
					continue;
				}
				bool flag = false;
				string localName = A_0.LocalName;
				A_0.Read();
				this.ᜀ(A_0);
				num2 = 3;
				continue;
			}
			case 3:
				goto IL_0226;
			case 4:
				goto IL_0226;
			case 5:
			{
				string localName;
				if (A_0.LocalName != localName)
				{
					bool flag = false;
					num2 = 7;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01DC;
				default:
					if (false)
					{
					}
					num2 = 8;
					continue;
				}
				break;
			}
			case 6:
				num2 = 26;
				continue;
			case 7:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 15;
					continue;
				}
				A_0.Read();
				num2 = 4;
				continue;
			case 8:
				return;
			case 9:
			{
				bool flag;
				if (!flag)
				{
					num2 = 21;
					continue;
				}
				goto IL_0226;
			}
			case 10:
				goto IL_02CB;
			case 12:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 25;
					continue;
				}
				A_0.Read();
				num2 = 11;
				continue;
			case 13:
				goto IL_01DC;
			case 14:
				goto IL_0208;
			case 15:
				num2 = 20;
				continue;
			case 16:
				goto IL_0208;
			case 17:
			{
				string localName2;
				if (!(localName2 == ClipboardData.b("եgཀྵཫխᕯᙱ❳ɵ\u1977\u0e79\u197b", num)))
				{
					num2 = 13;
					continue;
				}
				A_1.ᜀ().ᜀ(A_0.GetAttribute(ClipboardData.b("ၥ१٩", num), ClipboardData.b("\u0e65ᱧṩᱫ呭彯嵱ݳᕵၷόᅻώ\uf37f겁\ue983\uef85\ueb87\uf889\ue38bﶍﾏ\uf491\ue093뢕ﮗ\uf599\uf19b놝쾟쒡슣쾥쮧쾩莫\ud9ad\udfaf삱킳馵誷誹趻躽\uefbf뗁ꯃ듅곇Ꟊꃋ", num)));
				A_1.ᜀ().ᜁ(A_0.GetAttribute(ClipboardData.b("eݧѩᡫ", num), ClipboardData.b("\u0e65ᱧṩᱫ呭彯嵱ݳᕵၷόᅻώ\uf37f겁\ue983\uef85\ueb87\uf889\ue38bﶍﾏ\uf491\ue093뢕ﮗ\uf599\uf19b놝쾟쒡슣쾥쮧쾩莫\ud9ad\udfaf삱킳馵誷誹趻躽\uefbf뗁ꯃ듅곇Ꟊꃋ", num)));
				num2 = 16;
				continue;
			}
			case 18:
				goto IL_0208;
			case 20:
			{
				string localName2;
				if ((localName2 = A_0.LocalName) != null)
				{
					num2 = 6;
					continue;
				}
				goto IL_0208;
			}
			case 21:
				A_0.Read();
				num2 = 22;
				continue;
			case 22:
				goto IL_0226;
			case 23:
				num2 = 17;
				continue;
			case 24:
			{
				string localName2;
				if (!(localName2 == ClipboardData.b("፥٧३ѫ୭፯ᥱᅳት⭷\u0e79ᵻ\u0a7d\ue57f", num)))
				{
					num2 = 1;
					continue;
				}
				A_1.ᜂ().ᜁ(A_0.GetAttribute(ClipboardData.b("eݧѩᡫ", num), ClipboardData.b("\u0e65ᱧṩᱫ呭彯嵱ݳᕵၷόᅻώ\uf37f겁\ue983\uef85\ueb87\uf889\ue38bﶍﾏ\uf491\ue093뢕ﮗ\uf599\uf19b놝쾟쒡슣쾥쮧쾩莫\ud9ad\udfaf삱킳馵誷誹趻躽\uefbf뗁ꯃ듅곇Ꟊꃋ", num)));
				A_1.ᜂ().ᜀ(A_0.GetAttribute(ClipboardData.b("ၥ१٩", num), ClipboardData.b("\u0e65ᱧṩᱫ呭彯嵱ݳᕵၷόᅻώ\uf37f겁\ue983\uef85\ueb87\uf889\ue38bﶍﾏ\uf491\ue093뢕ﮗ\uf599\uf19b놝쾟쒡슣쾥쮧쾩莫\ud9ad\udfaf삱킳馵誷誹趻躽\uefbf뗁ꯃ듅곇Ꟊꃋ", num)));
				num2 = 18;
				continue;
			}
			case 25:
				num2 = 2;
				continue;
			case 26:
			{
				string localName2;
				if (!(localName2 == ClipboardData.b("եgཀྵཫխᕯᙱ", num)))
				{
					num2 = 23;
					continue;
				}
				A_1.ᜀ(this.ᜀ(A_0, ClipboardData.b("\u0e65ᱧṩᱫ呭彯嵱ݳᕵၷόᅻώ\uf37f겁\ue983\uef85\ueb87\uf889\ue38bﶍﾏ\uf491\ue093뢕ﮗ\uf599\uf19b놝쾟쒡슣쾥쮧쾩莫\ud9ad\udfaf삱킳馵誷誹趻躽\uefbf뗁ꯃ듅곇Ꟊꃋ", num)));
				num2 = 0;
				continue;
			}
			}
			IL_0140:
			num2 = 12;
			continue;
			goto IL_0140;
			IL_01DC:
			num2 = 24;
			continue;
			IL_0208:
			num2 = 9;
			continue;
			IL_0226:
			num2 = 5;
		}
		return;
		IL_02CB:
		if (true)
		{
		}
	}

	// Token: 0x06001F3D RID: 7997 RVA: 0x00206220 File Offset: 0x00205220
	private void ᜀ(XmlReader A_0, spr\u24AE A_1)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					A_0.Read();
					num2 = 15;
					continue;
				case 1:
					num2 = 13;
					continue;
				case 2:
				{
					bool flag;
					if (!flag)
					{
						num2 = 0;
						continue;
					}
					goto IL_01C2;
				}
				case 3:
					num2 = 12;
					continue;
				case 4:
					goto IL_01C2;
				case 5:
				{
					if (A_0.IsEmptyElement)
					{
						num2 = 14;
						continue;
					}
					bool flag = false;
					string localName = A_0.LocalName;
					A_0.Read();
					this.ᜀ(A_0);
					num2 = 4;
					continue;
				}
				case 6:
					num2 = 5;
					continue;
				case 9:
					goto IL_01C2;
				case 10:
				{
					spr\u25C2 spr_u25C = new spr\u25C2();
					spr_u25C.ᜁ(A_0.GetAttribute(ClipboardData.b("\u0366hᡪᵬ\u036eၰੲⅴቶŸ\u0f7a", num), ClipboardData.b("སᵨὪᵬ啮幰屲ٴᑶᅸṺၼṾ\uf280궂\uea84\uf786\uec88\ue58a\uf58c\ue28e\ufd90\uf592杖\ue596\uf498漢\ue99c\uec9e辠첢\ud7a4삦蚨\udcaa슬\uddae햰쎲잴\ud8b6\udab8\udeba캼첾\ua8c0귂ꋄ\uaac6ꗈ\ue4caￌￎ\ue1d0\ue5d2䀹뫖룘닚돜", num)));
					spr_u25C.ᜀ(A_0.GetAttribute(ClipboardData.b("ᅦࡨݪᡬ੮", num), ClipboardData.b("སᵨὪᵬ啮幰屲ٴᑶᅸṺၼṾ\uf280궂\uea84\uf786\uec88\ue58a\uf58c\ue28e\ufd90\uf592杖\ue596\uf498漢\ue99c\uec9e辠첢\ud7a4삦蚨\udcaa슬\uddae햰쎲잴\ud8b6\udab8\udeba캼첾\ua8c0귂ꋄ\uaac6ꗈ\ue4caￌￎ\ue1d0\ue5d2䀹뫖룘닚돜", num)));
					A_1.ᜀ().Add(spr_u25C);
					num2 = 11;
					continue;
				}
				case 11:
					goto IL_007E;
				case 12:
				{
					string localName2;
					if ((localName2 = A_0.LocalName) != null)
					{
						num2 = 1;
						continue;
					}
					goto IL_007E;
				}
				case 13:
				{
					string localName2;
					if (localName2 == ClipboardData.b("୦hᡪᥬ♮հᙲᡴ", num))
					{
						num2 = 10;
						continue;
					}
					goto IL_007E;
				}
				case 14:
					return;
				case 15:
					goto IL_01C2;
				case 16:
				{
					string localName;
					if (!(A_0.LocalName != localName))
					{
						num2 = 17;
						continue;
					}
					bool flag = false;
					num2 = 18;
					continue;
				}
				case 17:
					return;
				case 18:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 3;
						continue;
					}
					A_0.Read();
					num2 = 9;
					continue;
				case 19:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 6;
							continue;
						}
						A_0.Read();
						num2 = 8;
						continue;
					}
					break;
				}
				goto IL_0079;
				IL_007E:
				num2 = 2;
				continue;
				IL_010A:
				num2 = 19;
				continue;
				IL_0079:
				goto IL_010A;
				goto IL_0079;
				IL_01C2:
				num2 = 16;
			}
			return;
		}
		}
	}

	// Token: 0x06001F3E RID: 7998 RVA: 0x002064E0 File Offset: 0x002054E0
	private void ᜀ(XmlReader A_0, sprᢾ A_1)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			int num2 = 15;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 7;
							continue;
						}
						A_0.Read();
						num2 = 12;
						continue;
					}
					break;
				case 1:
					A_0.Read();
					num2 = 14;
					continue;
				case 2:
				{
					string localName;
					if (localName == ClipboardData.b("ᵰ\u1a72ٴͶへ\u0f7a\u187cቾ", num))
					{
						num2 = 6;
						continue;
					}
					goto IL_0086;
				}
				case 3:
					goto IL_01C2;
				case 4:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 18;
						continue;
					}
					goto IL_0086;
				}
				case 5:
				{
					if (A_0.IsEmptyElement)
					{
						num2 = 16;
						continue;
					}
					bool flag = false;
					string localName2 = A_0.LocalName;
					A_0.Read();
					this.ᜀ(A_0);
					num2 = 11;
					continue;
				}
				case 6:
				{
					spr\u25C2 spr_u25C = new spr\u25C2();
					spr_u25C.ᜁ(A_0.GetAttribute(ClipboardData.b("ᕰ\u1a72ٴݶᕸ\u1a7aѼ⭾\ue480ﮂ\uf184", num), ClipboardData.b("ᥰݲŴݶ䍸呺剼౾\ue280\ueb82\ue084\uea86\ue888\uf88aꎌ\ue08e\ue190\uf692ﮔ\uef96\uf498\uf79aﮜ\uf09e펠캢쒤펦\udaa8薪슬\uddae횰鲲슴\ud8b6쮸\udfba춼춾껀ꃂꃄ듆뫈ꋊꏌ꣎볐뿒䀹\ue5d6\ue9d8\uebda\uebdc\uf0de賠苢賤触", num)));
					spr_u25C.ᜀ(A_0.GetAttribute(ClipboardData.b("ݰቲᥴɶᱸ", num), ClipboardData.b("ᥰݲŴݶ䍸呺剼౾\ue280\ueb82\ue084\uea86\ue888\uf88aꎌ\ue08e\ue190\uf692ﮔ\uef96\uf498\uf79aﮜ\uf09e펠캢쒤펦\udaa8薪슬\uddae횰鲲슴\ud8b6쮸\udfba춼춾껀ꃂꃄ듆뫈ꋊꏌ꣎볐뿒䀹\ue5d6\ue9d8\uebda\uebdc\uf0de賠苢賤触", num)));
					A_1.ᜀ().Add(spr_u25C);
					num2 = 19;
					continue;
				}
				case 7:
					num2 = 5;
					continue;
				case 8:
				{
					bool flag;
					if (!flag)
					{
						num2 = 1;
						continue;
					}
					goto IL_01C2;
				}
				case 9:
				{
					string localName2;
					if (!(A_0.LocalName != localName2))
					{
						num2 = 13;
						continue;
					}
					bool flag = false;
					num2 = 17;
					continue;
				}
				case 10:
					num2 = 4;
					continue;
				case 11:
					goto IL_01C2;
				case 12:
					goto IL_010A;
				case 13:
					return;
				case 14:
					goto IL_01C2;
				case 16:
					return;
				case 17:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 10;
						continue;
					}
					A_0.Read();
					num2 = 3;
					continue;
				case 18:
					num2 = 2;
					continue;
				case 19:
					goto IL_0086;
				}
				goto IL_0079;
				IL_0086:
				num2 = 8;
				continue;
				IL_010A:
				num2 = 0;
				continue;
				IL_0079:
				if (true)
				{
				}
				goto IL_010A;
				goto IL_0079;
				IL_01C2:
				num2 = 9;
			}
			return;
		}
		}
	}

	// Token: 0x06001F3F RID: 7999 RVA: 0x002067A0 File Offset: 0x002057A0
	private void ᜀ(XmlReader A_0, spr\u2319 A_1)
	{
		int num = 17;
		int num2 = 13;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 16;
				continue;
			case 1:
				goto IL_01E6;
			case 2:
				num2 = 25;
				continue;
			case 3:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 26;
					continue;
				}
				A_0.Read();
				num2 = 19;
				continue;
			case 4:
				goto IL_01E6;
			case 5:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 0;
					continue;
				}
				goto IL_01E6;
			}
			case 6:
				num2 = 15;
				continue;
			case 7:
				num2 = 5;
				continue;
			case 8:
			{
				if (A_0.IsEmptyElement)
				{
					num2 = 10;
					continue;
				}
				bool flag = false;
				string localName2 = A_0.LocalName;
				A_0.Read();
				this.ᜀ(A_0);
				num2 = 9;
				continue;
			}
			case 9:
				goto IL_0204;
			case 10:
				return;
			case 11:
				if (true)
				{
				}
				if (A_0.NodeType != XmlNodeType.Element)
				{
					A_0.Read();
					num2 = 23;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0168;
				default:
					if (false)
					{
					}
					num2 = 7;
					continue;
				}
				break;
			case 12:
			{
				string localName2;
				if (!(A_0.LocalName != localName2))
				{
					num2 = 18;
					continue;
				}
				bool flag = false;
				num2 = 11;
				continue;
			}
			case 14:
				goto IL_0204;
			case 15:
			{
				string localName;
				if (!(localName == ClipboardData.b("᭶ၸὺ", num)))
				{
					num2 = 2;
					continue;
				}
				A_1.ᜁ(A_0.GetAttribute(ClipboardData.b("Ŷᡸ\u177a", num), ClipboardData.b("ὶ൸\u0f7aർ䕾꺀겂\uf684\ue486\ue188\uee8a\ue08c\uee8e\ue290붒杖\ue796ﲘ\uf59a\ue59c\uf29e춠얢쪤햦쒨쪪\ud9ac\udcae龰\udcb2잴킶隸첺튼춾ꗀ돂럄\ua8c6\uaac8껊뻌볎룐뷒닔뫖뗘\uf4da\uefdc\uefde퇠헢쫤諦裨苪菬", num)));
				num2 = 21;
				continue;
			}
			case 16:
			{
				string localName;
				if (!(localName == ClipboardData.b("፶ᡸ\u0f7a\u187c㥾\uee80\uf182\ue884\ue686ﶈ", num)))
				{
					num2 = 6;
					continue;
				}
				A_1.ᜂ(A_0.GetAttribute(ClipboardData.b("Ŷᡸ\u177a", num), ClipboardData.b("ὶ൸\u0f7aർ䕾꺀겂\uf684\ue486\ue188\uee8a\ue08c\uee8e\ue290붒杖\ue796ﲘ\uf59a\ue59c\uf29e춠얢쪤햦쒨쪪\ud9ac\udcae龰\udcb2잴킶隸첺튼춾ꗀ돂럄\ua8c6\uaac8껊뻌볎룐뷒닔뫖뗘\uf4da\uefdc\uefde퇠헢쫤諦裨苪菬", num)));
				num2 = 24;
				continue;
			}
			case 17:
				A_0.Read();
				num2 = 14;
				continue;
			case 18:
				return;
			case 20:
				num2 = 4;
				continue;
			case 21:
				goto IL_01E6;
			case 22:
			{
				bool flag;
				if (!flag)
				{
					num2 = 17;
					continue;
				}
				goto IL_0204;
			}
			case 23:
				goto IL_0204;
			case 24:
				goto IL_0168;
			case 25:
			{
				string localName;
				if (!(localName == ClipboardData.b("ᑶᡸ\u177a\u187cᅾ\ue580\ue282\uf784", num)))
				{
					num2 = 20;
					continue;
				}
				A_1.ᜀ(this.\u1714(A_0.GetAttribute(ClipboardData.b("Ŷᡸ\u177a", num), ClipboardData.b("ὶ൸\u0f7aർ䕾꺀겂\uf684\ue486\ue188\uee8a\ue08c\uee8e\ue290붒杖\ue796ﲘ\uf59a\ue59c\uf29e춠얢쪤햦쒨쪪\ud9ac\udcae龰\udcb2잴킶隸첺튼춾ꗀ돂럄\ua8c6\uaac8껊뻌볎룐뷒닔뫖뗘\uf4da\uefdc\uefde퇠헢쫤諦裨苪菬", num))));
				num2 = 1;
				continue;
			}
			case 26:
				num2 = 8;
				continue;
			}
			IL_010E:
			num2 = 3;
			continue;
			goto IL_010E;
			IL_01E6:
			num2 = 22;
			continue;
			IL_0168:
			goto IL_01E6;
			IL_0204:
			num2 = 12;
		}
	}

	// Token: 0x06001F40 RID: 8000 RVA: 0x00206B10 File Offset: 0x00205B10
	private CalendarType \u1714(string A_0)
	{
		int num = 14;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				spr᧓.ᝡ = new Dictionary<string, int>(13)
				{
					{
						ClipboardData.b("፳ѵᵷᵹ፻౽\ue97f\ue381\uea83", num),
						0
					},
					{
						ClipboardData.b("፳ѵᵷᵹ፻౽\ue97f\ue381\uea83입慎\ueb89\uee8b\ue78d\uf38f", num),
						1
					},
					{
						ClipboardData.b("፳ѵᵷᵹ፻౽\ue97f\ue381\uea83쮅\ued87첉ﺋ\ueb8dﺏ\uf191ﲓ", num),
						2
					},
					{
						ClipboardData.b("፳ѵᵷᵹ፻౽\ue97f\ue381\uea83펅ﮇ", num),
						3
					},
					{
						ClipboardData.b("፳ѵᵷᵹ፻౽\ue97f\ue381\uea83\ude85\ue487\ue389\uf88b쮍ﺏ\uf591\uf893ﾕ\ueb97\uf299", num),
						4
					},
					{
						ClipboardData.b("፳ѵᵷᵹ፻౽\ue97f\ue381\uea83\ude85\ue487\ue389\uf88b좍\ue28f\uf791望\uf595\uf097", num),
						5
					},
					{
						ClipboardData.b("ᱳ፵\u1a77ࡹ\u197bॽ", num),
						6
					},
					{
						ClipboardData.b("ᱳήቷࡹᕻ", num),
						7
					},
					{
						ClipboardData.b("ṳ\u1775ࡷ᭹ቻ", num),
						8
					},
					{
						ClipboardData.b("έ\u1975\u0a77όᵻ", num),
						9
					},
					{
						ClipboardData.b("ݳ\u1775፷᭹", num),
						10
					},
					{
						ClipboardData.b("s\u1775ᅷ൹ᵻၽ", num),
						11
					},
					{
						ClipboardData.b("sṵ\u1977፹", num),
						12
					}
				};
				num2 = 4;
				continue;
			case 1:
				if (spr᧓.ᝡ == null)
				{
					num2 = 0;
					continue;
				}
				goto IL_0250;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006F;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 3:
				goto IL_021F;
			case 4:
				goto IL_0250;
			case 5:
			{
				int num3;
				if (spr᧓.ᝡ.TryGetValue(A_0, out num3))
				{
					num2 = 9;
					continue;
				}
				return CalendarType.None;
			}
			case 6:
				num2 = 1;
				continue;
			case 7:
			{
				int num3;
				switch (num3)
				{
				case 0:
					return CalendarType.Gregorian;
				case 1:
					return CalendarType.GregorianArabic;
				case 2:
					return CalendarType.GregorianMiddleEastFrench;
				case 3:
					return CalendarType.GregorianEnglish;
				case 4:
					return CalendarType.GregorianTransliteratedEnglish;
				case 5:
					return CalendarType.GregorianTransliteratedFrench;
				case 6:
					return CalendarType.Hebrew;
				case 7:
					return CalendarType.Hijri;
				case 8:
					return CalendarType.Japan;
				case 9:
					return CalendarType.Korean;
				case 10:
					return CalendarType.Saka;
				case 11:
					return CalendarType.Taiwan;
				case 12:
					return CalendarType.Thai;
				default:
					num2 = 8;
					continue;
				}
				break;
			}
			case 8:
				num2 = 3;
				continue;
			case 9:
				num2 = 7;
				continue;
			}
			goto IL_0067;
			IL_006F:
			num2 = 6;
			continue;
			IL_0250:
			num2 = 5;
			continue;
			IL_0067:
			if (A_0 != null)
			{
				goto IL_006F;
			}
			return CalendarType.None;
		}
		return CalendarType.Hijri;
		IL_021F:
		return CalendarType.None;
	}

	// Token: 0x06001F41 RID: 8001 RVA: 0x00206DA4 File Offset: 0x00205DA4
	private void ᜁ(Stream A_0)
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
		XmlReader xmlReader = spr\u23D7.ᜀ(A_0);
		this.ᜀ(xmlReader, this.\u1718());
	}

	// Token: 0x06001F42 RID: 8002 RVA: 0x00206DF4 File Offset: 0x00205DF4
	private void ᜀ(XmlReader A_0, Dictionary<string, DictionaryEntry> A_1)
	{
		int num = 9;
		switch (0)
		{
		default:
			for (;;)
			{
				A_0.MoveToContent();
				int num2 = 4;
				for (;;)
				{
					bool flag;
					string text;
					string text2;
					string text3;
					string text4;
					bool flag2;
					switch (num2)
					{
					case 0:
						num2 = 17;
						continue;
					case 1:
						if (flag)
						{
							num2 = 22;
							continue;
						}
						goto IL_0208;
					case 2:
						if (!(A_0.LocalName != ClipboardData.b("㵮ᑰὲᑴͶၸᑺ፼౾\ue980\uea82\uf584\uf486", num)))
						{
							num2 = 6;
							continue;
						}
						goto IL_0130;
					case 3:
						if (text != null)
						{
							num2 = 18;
							continue;
						}
						goto IL_0208;
					case 4:
						if (A_0.LocalName != ClipboardData.b("㵮ᑰὲᑴͶၸᑺ፼౾\ue980\uea82\uf584\uf486", num))
						{
							num2 = 8;
							continue;
						}
						text2 = null;
						text3 = null;
						text = null;
						text4 = null;
						num2 = 7;
						continue;
					case 5:
						goto IL_00CD;
					case 6:
						return;
					case 7:
						goto IL_0130;
					case 8:
						goto IL_00B6;
					case 9:
						goto IL_0208;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0288;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 11:
						num2 = 13;
						continue;
					case 12:
						this.ᜌ().Add(text2, flag);
						goto IL_0288;
					case 13:
						flag2 = false;
						goto IL_01E8;
					case 14:
						text3 = text3.Remove(0, 1);
						num2 = 5;
						continue;
					case 15:
						if (!this.ᜌ().ContainsKey(text2))
						{
							num2 = 12;
							continue;
						}
						goto IL_0208;
					case 16:
						flag2 = true;
						goto IL_01E8;
					case 17:
						if (text3 != null)
						{
							num2 = 10;
							continue;
						}
						goto IL_0208;
					case 18:
						num2 = 20;
						continue;
					case 19:
						if (text2 != null)
						{
							num2 = 0;
							continue;
						}
						goto IL_0208;
					case 20:
						if (text3.StartsWith(ClipboardData.b("䁮", num)))
						{
							num2 = 14;
							continue;
						}
						goto IL_00CD;
					case 21:
						if (true)
						{
						}
						if (!(text4 == ClipboardData.b("⩮॰ݲ\u1074ն\u1778\u1a7aᅼ", num)))
						{
							num2 = 11;
							continue;
						}
						num2 = 16;
						continue;
					case 22:
						num2 = 15;
						continue;
					}
					break;
					IL_00CD:
					DictionaryEntry dictionaryEntry = new DictionaryEntry(text, text3);
					A_1.Add(text2, dictionaryEntry);
					text4 = A_0.GetAttribute(ClipboardData.b("㭮ၰŲቴቶ൸㙺ቼ᭾\ue480", num));
					num2 = 21;
					continue;
					IL_0130:
					A_0.Read();
					text2 = A_0.GetAttribute(ClipboardData.b("♮ᕰ", num));
					text3 = A_0.GetAttribute(ClipboardData.b("㭮ၰŲቴቶ൸", num));
					text = A_0.GetAttribute(ClipboardData.b("㭮ࡰͲ\u1074", num));
					num2 = 19;
					continue;
					IL_01E8:
					flag = flag2;
					num2 = 1;
					continue;
					IL_0208:
					num2 = 2;
					continue;
					IL_0288:
					num2 = 9;
				}
			}
			IL_00B6:
			A_0.ReadInnerXml();
			return;
		}
	}

	// Token: 0x06001F43 RID: 8003 RVA: 0x00207128 File Offset: 0x00206128
	private void \u1715(XmlReader A_0)
	{
		int num = 2;
		int num2 = 1;
		for (;;)
		{
			CustomDocumentProperties customDocumentProperties;
			switch (num2)
			{
			case 0:
				if (A_0.LocalName == ClipboardData.b("ᡧᡩ\u036bṭᕯqs\u0f75", num))
				{
					num2 = 17;
					continue;
				}
				goto IL_014C;
			case 2:
				return;
			case 3:
				if (A_0.IsEmptyElement)
				{
					num2 = 2;
					continue;
				}
				customDocumentProperties = this.ᜄ.CustomDocumentProperties;
				A_0.Read();
				num2 = 18;
				continue;
			case 4:
				goto IL_008C;
			case 5:
				num2 = 0;
				continue;
			case 6:
				goto IL_011E;
			case 7:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 5;
					continue;
				}
				A_0.Skip();
				num2 = 14;
				continue;
			case 8:
				goto IL_00CB;
			case 9:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 13;
					continue;
				}
				A_0.Read();
				num2 = 8;
				continue;
			case 10:
				goto IL_014C;
			case 11:
				goto IL_01CA;
			case 12:
				if (A_0.LocalName != ClipboardData.b("㡧ᡩ\u036bṭᕯqsήᵷॹ", num))
				{
					num2 = 11;
					continue;
				}
				num2 = 3;
				continue;
			case 13:
				num2 = 12;
				continue;
			case 14:
				goto IL_014C;
			case 15:
				goto IL_0171;
			case 16:
				if (A_0.EOF)
				{
					num2 = 15;
					continue;
				}
				goto IL_011E;
			case 17:
				goto IL_00C5;
			case 18:
				if (!A_0.EOF)
				{
					num2 = 6;
					continue;
				}
				return;
			}
			if (A_0 != null)
			{
				goto IL_00CB;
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
				num2 = 4;
				continue;
			}
			IL_00C5:
			this.ᜀ(A_0, customDocumentProperties);
			num2 = 10;
			continue;
			IL_00CB:
			if (true)
			{
			}
			num2 = 9;
			continue;
			IL_011E:
			num2 = 7;
			continue;
			IL_014C:
			A_0.Read();
			num2 = 16;
		}
		IL_008C:
		throw new ArgumentNullException(ClipboardData.b("\u1a67ཀྵ൫੭ᕯq", num));
		IL_0171:
		return;
		IL_01CA:
		throw new XmlException(ClipboardData.b("㵧ѩ५᙭o\u1771\u1773ɵᵷṹ屻ٽ\ued7f\uee81ꒃ\uf285\ue987\ued89겋", num) + A_0.LocalName);
	}

	// Token: 0x06001F44 RID: 8004 RVA: 0x00207384 File Offset: 0x00206384
	private void ᜀ(XmlReader A_0, CustomDocumentProperties A_1)
	{
		int num = 7;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				string text = A_0.Value;
				num2 = 21;
				continue;
			}
			case 1:
				IL_01CC:
				int.Parse(A_0.Value, CultureInfo.InvariantCulture);
				num2 = 9;
				continue;
			case 3:
				if (A_0.NodeType == XmlNodeType.Text)
				{
					num2 = 22;
					continue;
				}
				goto IL_01D1;
			case 4:
				if (!(A_0.LocalName != ClipboardData.b("ᵬᵮṰͲ\u1074ն൸ɺ", num)))
				{
					num2 = 11;
					continue;
				}
				goto IL_036F;
			case 5:
				if (true)
				{
				}
				num2 = 10;
				continue;
			case 6:
				num2 = 17;
				continue;
			case 7:
				num2 = 4;
				continue;
			case 8:
			{
				string text;
				DocumentProperty documentProperty = new DocumentProperty(text, this.\u1713(A_0.Value));
				this.ᜄ.CustomDocumentProperties.CustomHash.Add(documentProperty.Name, documentProperty);
				num2 = 27;
				continue;
			}
			case 9:
				goto IL_01D1;
			case 10:
				if (A_0.MoveToAttribute(ClipboardData.b("\u036c\u0e6eᱰᙲ", num)))
				{
					num2 = 0;
					continue;
				}
				goto IL_01A0;
			case 11:
				return;
			case 12:
				if (A_0.LocalName == ClipboardData.b("ᵬᵮṰͲ\u1074ն൸ɺ", num))
				{
					num2 = 15;
					continue;
				}
				return;
			case 13:
			{
				string text;
				if (text != null)
				{
					num2 = 8;
					continue;
				}
				goto IL_01D1;
			}
			case 14:
			{
				if (A_0.LocalName != ClipboardData.b("ᵬᵮṰͲ\u1074ն൸ɺ", num))
				{
					num2 = 20;
					continue;
				}
				A_0.GetAttribute(ClipboardData.b("\u036c\u0e6eᱰᙲ", num));
				A_0.MoveToElement();
				string text = null;
				num2 = 16;
				continue;
			}
			case 15:
				goto IL_036F;
			case 16:
				if (A_0.NodeType != XmlNodeType.EndElement)
				{
					num2 = 19;
					continue;
				}
				return;
			case 17:
				if (A_0.LocalName == ClipboardData.b("ᵬᵮṰͲ\u1074ն൸ɺ", num))
				{
					num2 = 5;
					continue;
				}
				goto IL_0393;
			case 18:
				goto IL_009E;
			case 19:
				num2 = 12;
				continue;
			case 20:
				goto IL_0134;
			case 21:
				goto IL_01A0;
			case 22:
				num2 = 13;
				continue;
			case 23:
				if (A_1 == null)
				{
					num2 = 28;
					continue;
				}
				num2 = 14;
				continue;
			case 24:
				if (!A_0.EOF)
				{
					num2 = 7;
					continue;
				}
				return;
			case 25:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 6;
					continue;
				}
				goto IL_0393;
			case 26:
				if (A_0.MoveToAttribute(ClipboardData.b("ᵬٮᕰ", num)))
				{
					num2 = 1;
					continue;
				}
				goto IL_01D1;
			case 27:
				goto IL_01D1;
			case 28:
				goto IL_019B;
			}
			if (A_0 == null)
			{
				num2 = 18;
				continue;
			}
			num2 = 23;
			continue;
			IL_01A0:
			num2 = 26;
			continue;
			IL_01D1:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_01CC;
			default:
				if (false)
				{
				}
				A_0.Read();
				num2 = 24;
				continue;
			}
			IL_036F:
			num2 = 25;
			continue;
			IL_0393:
			num2 = 3;
		}
		IL_009E:
		throw new ArgumentNullException(ClipboardData.b("Ὤ੮ၰ\u1772\u1074ն", num));
		IL_0134:
		throw new XmlException(ClipboardData.b("㡬Ůᑰ୲մቶ\u1a78\u0f7a\u187c᭾ꆀﮂ\ue884\ueb86ꦈﾊ\uec8c\ue88e놐", num) + A_0.LocalName);
		IL_019B:
		throw new ArgumentNullException(ClipboardData.b("\u0e6c\u1a6eɰݲ\u1a74\u1a76⥸ॺቼ\u0f7e\ue480\uf182\uf184\uee86\uec88\uf88a", num));
	}

	// Token: 0x06001F45 RID: 8005 RVA: 0x00207764 File Offset: 0x00206764
	private string \u1713(string A_0)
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
		A_0 = XmlConvert.DecodeName(A_0);
		return A_0;
	}

	// Token: 0x06001F46 RID: 8006 RVA: 0x002077A8 File Offset: 0x002067A8
	private void \u1714(XmlReader A_0)
	{
		int num = 10;
		int num2 = 11;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 21;
				continue;
			case 1:
				if (spr᧓.ᝢ == null)
				{
					num2 = 22;
					continue;
				}
				goto IL_03F2;
			case 2:
				goto IL_022B;
			case 3:
				goto IL_022B;
			case 4:
				goto IL_0494;
			case 5:
				goto IL_022B;
			case 6:
				goto IL_00C1;
			case 7:
				return;
			case 8:
				if (true)
				{
				}
				goto IL_022B;
			case 9:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 7;
					continue;
				}
				num2 = 25;
				continue;
			case 10:
				goto IL_022B;
			case 12:
				num2 = 20;
				continue;
			case 13:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					goto IL_022B;
				}
				break;
			case 14:
				goto IL_022B;
			case 15:
				goto IL_03F2;
			case 16:
				goto IL_022B;
			case 17:
				goto IL_022B;
			case 18:
			{
				string localName;
				int num3;
				if (spr᧓.ᝢ.TryGetValue(localName, out num3))
				{
					num2 = 31;
					continue;
				}
				goto IL_01BE;
			}
			case 19:
				goto IL_022B;
			case 20:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 34;
					continue;
				}
				goto IL_01BE;
			}
			case 21:
				goto IL_01BE;
			case 22:
				spr᧓.ᝢ = new Dictionary<string, int>(11)
				{
					{
						ClipboardData.b("፯፱s፵ίᕹ\u0e7bݽ", num),
						0
					},
					{
						ClipboardData.b("፯qᅳ\u1775౷ό\u187b", num),
						1
					},
					{
						ClipboardData.b("፯qᅳ\u1775౷ᕹ\u0e7b", num),
						2
					},
					{
						ClipboardData.b("ᑯ\u1771ݳᕵ\u0a77፹౻\u0a7d\ue97f\ued81\uea83", num),
						3
					},
					{
						ClipboardData.b("\u1b6f\u1771൳ŵ\u1777ࡹ\u187bൽ", num),
						4
					},
					{
						ClipboardData.b("ᱯ፱ݳɵ㕷ᕹ\u187b\u177d\ue67f\ueb81\ue183\ue285쪇\uf389", num),
						5
					},
					{
						ClipboardData.b("ᱯ፱ݳɵ⡷ࡹᕻၽ\uf47f\ue781\ue083", num),
						6
					},
					{
						ClipboardData.b("ᵯᵱ\u1073ήṷ፹\u197b\u1a7d", num),
						7
					},
					{
						ClipboardData.b("\u036fݱᙳᱵᵷ\u1979ࡻ", num),
						8
					},
					{
						ClipboardData.b("ѯ\u1b71s\u1a75ᵷ", num),
						9
					},
					{
						ClipboardData.b("ɯ\u1771ɳή୷፹፻ၽ", num),
						10
					}
				};
				num2 = 15;
				continue;
			case 23:
				goto IL_022B;
			case 24:
				if (A_0.LocalName != ClipboardData.b("፯ᵱٳ፵⡷ࡹ፻\u0e7d\ue57f\uf081\uf083\uef85\ued87黎", num))
				{
					num2 = 36;
					continue;
				}
				num2 = 33;
				continue;
			case 25:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 12;
					continue;
				}
				A_0.Skip();
				num2 = 19;
				continue;
			case 26:
				goto IL_0142;
			case 27:
				num2 = 24;
				continue;
			case 28:
			{
				int num3;
				switch (num3)
				{
				case 0:
				{
					BuiltinDocumentProperties builtinDocumentProperties;
					builtinDocumentProperties.Category = this.ᜁ(A_0);
					num2 = 23;
					continue;
				}
				case 1:
				{
					BuiltinDocumentProperties builtinDocumentProperties;
					builtinDocumentProperties.CreateDate = DateTime.Parse(this.ᜁ(A_0));
					num2 = 13;
					continue;
				}
				case 2:
				{
					BuiltinDocumentProperties builtinDocumentProperties;
					builtinDocumentProperties.Author = this.ᜁ(A_0);
					num2 = 8;
					continue;
				}
				case 3:
				{
					BuiltinDocumentProperties builtinDocumentProperties;
					builtinDocumentProperties.Comments = this.ᜁ(A_0);
					num2 = 29;
					continue;
				}
				case 4:
				{
					BuiltinDocumentProperties builtinDocumentProperties;
					builtinDocumentProperties.Keywords = this.ᜁ(A_0);
					num2 = 16;
					continue;
				}
				case 5:
				{
					BuiltinDocumentProperties builtinDocumentProperties;
					builtinDocumentProperties.LastAuthor = this.ᜁ(A_0);
					num2 = 5;
					continue;
				}
				case 6:
				{
					BuiltinDocumentProperties builtinDocumentProperties;
					builtinDocumentProperties.LastPrinted = DateTime.Parse(this.ᜁ(A_0));
					num2 = 32;
					continue;
				}
				case 7:
				{
					BuiltinDocumentProperties builtinDocumentProperties;
					builtinDocumentProperties.LastSaveDate = DateTime.Parse(this.ᜁ(A_0));
					num2 = 35;
					continue;
				}
				case 8:
				{
					BuiltinDocumentProperties builtinDocumentProperties;
					builtinDocumentProperties.Subject = this.ᜁ(A_0);
					num2 = 14;
					continue;
				}
				case 9:
				{
					BuiltinDocumentProperties builtinDocumentProperties;
					builtinDocumentProperties.Title = this.ᜁ(A_0);
					num2 = 3;
					continue;
				}
				case 10:
				{
					BuiltinDocumentProperties builtinDocumentProperties;
					builtinDocumentProperties.RevisionNumber = this.ᜁ(A_0);
					num2 = 2;
					continue;
				}
				default:
					num2 = 0;
					continue;
				}
				break;
			}
			case 29:
				goto IL_022B;
			case 30:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 27;
					continue;
				}
				A_0.Read();
				num2 = 4;
				continue;
			case 31:
				num2 = 28;
				continue;
			case 32:
				goto IL_022B;
			case 33:
			{
				if (A_0.IsEmptyElement)
				{
					num2 = 26;
					continue;
				}
				BuiltinDocumentProperties builtinDocumentProperties = this.ᜄ.BuiltinDocumentProperties;
				A_0.Read();
				num2 = 17;
				continue;
			}
			case 34:
				num2 = 1;
				continue;
			case 35:
				goto IL_022B;
			case 36:
				goto IL_019F;
			}
			if (A_0 == null)
			{
				num2 = 6;
				continue;
			}
			goto IL_0494;
			IL_01BE:
			A_0.Skip();
			num2 = 10;
			continue;
			IL_022B:
			num2 = 9;
			continue;
			IL_03F2:
			num2 = 18;
			continue;
			IL_0494:
			num2 = 30;
		}
		IL_00C1:
		throw new ArgumentNullException(ClipboardData.b("ɯ\u1771ᕳትᵷࡹ", num));
		IL_0142:
		return;
		IL_019F:
		throw new XmlException(ClipboardData.b("╯ᱱᅳ\u0e75ࡷόύ\u0a7d\ue57f\ue681ꒃﺅ\ue587\ue689겋揄\uf18f\uf591뒓", num) + A_0.LocalName);
	}

	// Token: 0x06001F47 RID: 8007 RVA: 0x00207D38 File Offset: 0x00206D38
	private void \u1713(XmlReader A_0)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 29;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_0.LocalName != ClipboardData.b("♵\u0a77ᕹ౻᭽\uf27f\uf681\ued83\ue385ﮇ", num))
					{
						num2 = 28;
						continue;
					}
					num2 = 4;
					continue;
				case 1:
					goto IL_027A;
				case 2:
					goto IL_027A;
				case 3:
					num2 = 33;
					continue;
				case 4:
				{
					if (A_0.IsEmptyElement)
					{
						num2 = 8;
						continue;
					}
					BuiltinDocumentProperties builtinDocumentProperties = this.ᜄ.BuiltinDocumentProperties;
					A_0.Read();
					num2 = 6;
					continue;
				}
				case 5:
					goto IL_027A;
				case 6:
					goto IL_027A;
				case 7:
					goto IL_00D2;
				case 8:
					return;
				case 9:
					num2 = 32;
					continue;
				case 10:
					goto IL_027A;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_04F7;
					default:
						if (false)
						{
						}
						goto IL_027A;
					}
					break;
				case 12:
					goto IL_04F7;
				case 13:
					return;
				case 14:
					goto IL_027A;
				case 15:
					goto IL_027A;
				case 16:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 21;
						continue;
					}
					A_0.Read();
					num2 = 26;
					continue;
				case 17:
					goto IL_027A;
				case 18:
					goto IL_027A;
				case 19:
				{
					int num3;
					switch (num3)
					{
					case 0:
					{
						BuiltinDocumentProperties builtinDocumentProperties;
						builtinDocumentProperties.Template = this.ᜁ(A_0);
						num2 = 11;
						continue;
					}
					case 1:
					{
						string text = this.ᜁ(A_0).Replace(ClipboardData.b("婵", num), string.Empty);
						BuiltinDocumentProperties builtinDocumentProperties;
						builtinDocumentProperties.TotalEditingTime = TimeSpan.FromMinutes(Math.Round((double)XmlConvert.ToSingle(text)));
						num2 = 25;
						continue;
					}
					case 2:
					{
						string text = this.ᜁ(A_0);
						BuiltinDocumentProperties builtinDocumentProperties;
						builtinDocumentProperties.ᜀ(PIDSI.Pagecount, int.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture));
						num2 = 12;
						continue;
					}
					case 3:
					{
						string text = this.ᜁ(A_0);
						BuiltinDocumentProperties builtinDocumentProperties;
						builtinDocumentProperties.ᜀ(PIDSI.Wordcount, int.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture));
						num2 = 14;
						continue;
					}
					case 4:
					{
						string text = this.ᜁ(A_0);
						BuiltinDocumentProperties builtinDocumentProperties;
						builtinDocumentProperties.ᜀ(PIDSI.Charcount, int.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture));
						num2 = 2;
						continue;
					}
					case 5:
					{
						BuiltinDocumentProperties builtinDocumentProperties;
						builtinDocumentProperties.ApplicationName = this.ᜁ(A_0);
						num2 = 18;
						continue;
					}
					case 6:
					{
						string text = this.ᜁ(A_0);
						BuiltinDocumentProperties builtinDocumentProperties;
						builtinDocumentProperties.DocSecurity = int.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture);
						num2 = 15;
						continue;
					}
					case 7:
					{
						string text = this.ᜁ(A_0);
						BuiltinDocumentProperties builtinDocumentProperties;
						builtinDocumentProperties.ᜀ(PIDDSI.LineCount, int.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture));
						num2 = 17;
						continue;
					}
					case 8:
					{
						string text = this.ᜁ(A_0);
						BuiltinDocumentProperties builtinDocumentProperties;
						builtinDocumentProperties.ᜀ(PIDDSI.ParCount, int.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture));
						num2 = 22;
						continue;
					}
					case 9:
					{
						BuiltinDocumentProperties builtinDocumentProperties;
						builtinDocumentProperties.Company = this.ᜁ(A_0);
						num2 = 27;
						continue;
					}
					case 10:
					{
						BuiltinDocumentProperties builtinDocumentProperties;
						builtinDocumentProperties.Manager = this.ᜁ(A_0);
						num2 = 5;
						continue;
					}
					default:
						num2 = 23;
						continue;
					}
					break;
				}
				case 20:
				{
					int num3;
					string localName;
					if (spr᧓.ᝣ.TryGetValue(localName, out num3))
					{
						if (true)
						{
						}
						num2 = 35;
						continue;
					}
					goto IL_01ED;
				}
				case 21:
					num2 = 0;
					continue;
				case 22:
					goto IL_027A;
				case 23:
					num2 = 31;
					continue;
				case 24:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 3;
						continue;
					}
					A_0.Skip();
					num2 = 1;
					continue;
				case 25:
					goto IL_027A;
				case 26:
					goto IL_0525;
				case 27:
					goto IL_027A;
				case 28:
					goto IL_01B6;
				case 30:
					spr᧓.ᝣ = new Dictionary<string, int>(11)
					{
						{
							ClipboardData.b("≵ᵷ\u1779౻ች\ue17f\uf681\ue183", num),
							0
						},
						{
							ClipboardData.b("≵\u1777\u0e79ᵻች푿\ueb81\ue983\ue385", num),
							1
						},
						{
							ClipboardData.b("♵\u1977ᵹ\u197bൽ", num),
							2
						},
						{
							ClipboardData.b("ⅵ\u1777ࡹ\u187bൽ", num),
							3
						},
						{
							ClipboardData.b("㕵ၷ᭹\u0e7bώ\ue37f\uf681\ue183\uf485ﮇ", num),
							4
						},
						{
							ClipboardData.b("㝵ࡷ\u0a79ၻ\u177d\ue37f\ue381\uf083\uef85\ue787\ue489", num),
							5
						},
						{
							ClipboardData.b("㉵\u1777\u1979⽻᭽\ue37f\uf781\uf683\uef85ﲇ\uf389", num),
							6
						},
						{
							ClipboardData.b("㩵ᅷᑹ\u197bൽ", num),
							7
						},
						{
							ClipboardData.b("♵\u1977ࡹᵻ\u197d\uf27f\ue381\uf483\uee85ﮇ", num),
							8
						},
						{
							ClipboardData.b("㕵\u1777\u1779౻ώ\uee7fﮁ", num),
							9
						},
						{
							ClipboardData.b("㭵\u1977ᑹᵻ\u197d\ue57f\uf081", num),
							10
						}
					};
					num2 = 34;
					continue;
				case 31:
					goto IL_01ED;
				case 32:
					if (spr᧓.ᝣ == null)
					{
						num2 = 30;
						continue;
					}
					goto IL_0468;
				case 33:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 9;
						continue;
					}
					goto IL_01ED;
				}
				case 34:
					goto IL_0468;
				case 35:
					num2 = 19;
					continue;
				case 36:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 13;
						continue;
					}
					num2 = 24;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 7;
					continue;
				}
				goto IL_0525;
				IL_01ED:
				A_0.Skip();
				num2 = 10;
				continue;
				IL_027A:
				num2 = 36;
				continue;
				IL_04F7:
				goto IL_027A;
				IL_0468:
				num2 = 20;
				continue;
				IL_0525:
				num2 = 16;
			}
			IL_00D2:
			throw new ArgumentNullException(ClipboardData.b("ѵᵷ᭹\u187b᭽\uf27f", num));
			IL_01B6:
			throw new XmlException(ClipboardData.b("⍵ᙷόѻ\u0e7d\ue57f\ue181\uf083\ue385\uec87ꪉ\uf48b\ue38dﲏ늑\ue093\uf795ﾗ몙", num) + A_0.LocalName);
		}
		}
	}

	// Token: 0x06001F48 RID: 8008 RVA: 0x0020838C File Offset: 0x0020738C
	private void ᜀ(XmlReader A_0, FormatBase A_1)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			ListFormat listFormat;
			string text;
			for (;;)
			{
				for (;;)
				{
					ParagraphFormat paragraphFormat = A_1 as ParagraphFormat;
					int num2 = 22;
					for (;;)
					{
						spr\u1CC1 spr_u1CC;
						switch (num2)
						{
						case 0:
						{
							ListStyle listStyle = this.ᜀ(paragraphFormat.OwnerBase as ParagraphStyle);
							num2 = 1;
							continue;
						}
						case 1:
						{
							ListStyle listStyle;
							if (listStyle != null)
							{
								num2 = 29;
								continue;
							}
							return;
						}
						case 2:
						{
							sprḍ sprḍ = new sprḍ();
							paragraphFormat.Sprms = sprḍ;
							num2 = 16;
							continue;
						}
						case 3:
						{
							ListStyle listStyle;
							if (listStyle.Levels.Count <= listFormat.ListLevelNumber)
							{
								return;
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
								num2 = 21;
								continue;
							}
							break;
						}
						case 4:
							listFormat = (paragraphFormat.OwnerBase as Paragraph).ListFormat;
							num2 = 10;
							continue;
						case 5:
						{
							bool flag;
							if (flag)
							{
								num2 = 26;
								continue;
							}
							return;
						}
						case 6:
							num2 = 28;
							continue;
						case 7:
						{
							listFormat = (paragraphFormat.OwnerBase as ParagraphStyle).ListFormat;
							bool flag = true;
							num2 = 17;
							continue;
						}
						case 8:
							if (paragraphFormat.OwnerBase is ParagraphStyle)
							{
								num2 = 6;
								continue;
							}
							return;
						case 9:
							if (paragraphFormat.Sprms == null)
							{
								num2 = 2;
								continue;
							}
							goto IL_0463;
						case 10:
							if (true)
							{
							}
							goto IL_03CA;
						case 11:
							return;
						case 12:
							if (listFormat.ListLevelNumber != -1)
							{
								num2 = 14;
								continue;
							}
							goto IL_043E;
						case 13:
						{
							Dictionary<string, string>.Enumerator enumerator = this.ᜈ().GetEnumerator();
							num2 = 19;
							continue;
						}
						case 14:
							spr_u1CC.ᜁ(listFormat.ListLevelNumber);
							num2 = 23;
							continue;
						case 15:
							goto IL_03CA;
						case 16:
							goto IL_0463;
						case 17:
							goto IL_03CA;
						case 18:
							listFormat = (paragraphFormat.OwnerBase as spr\u173A).ᜉ();
							num2 = 15;
							continue;
						case 19:
							try
							{
								num2 = 0;
								for (;;)
								{
									switch (num2)
									{
									case 1:
									{
										KeyValuePair<string, string> keyValuePair;
										text = keyValuePair.Key;
										num2 = 5;
										continue;
									}
									case 2:
									{
										KeyValuePair<string, string> keyValuePair;
										if (keyValuePair.Value == (paragraphFormat.OwnerBase as ParagraphStyle).Name)
										{
											num2 = 1;
											continue;
										}
										break;
									}
									case 3:
										goto IL_020F;
									case 4:
										goto IL_021B;
									case 5:
										goto IL_020F;
									case 6:
									{
										Dictionary<string, string>.Enumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num2 = 3;
											continue;
										}
										KeyValuePair<string, string> keyValuePair = enumerator.Current;
										num2 = 2;
										continue;
									}
									}
									IL_01DB:
									num2 = 6;
									continue;
									goto IL_01DB;
									IL_020F:
									num2 = 4;
								}
								IL_021B:
								goto IL_0430;
							}
							finally
							{
								Dictionary<string, string>.Enumerator enumerator;
								((IDisposable)enumerator).Dispose();
							}
							goto IL_022E;
						case 20:
							if (paragraphFormat.OwnerBase is ParagraphStyle)
							{
								num2 = 7;
								continue;
							}
							num2 = 24;
							continue;
						case 21:
						{
							text = (paragraphFormat.OwnerBase as ParagraphStyle).Name.Replace(ClipboardData.b("噵", num), string.Empty);
							ListStyle listStyle;
							listStyle.Levels[listFormat.ListLevelNumber].ParaStyleName = text;
							num2 = 30;
							continue;
						}
						case 22:
						{
							if (paragraphFormat.OwnerBase == null)
							{
								num2 = 11;
								continue;
							}
							bool flag = false;
							listFormat = null;
							num2 = 25;
							continue;
						}
						case 23:
							goto IL_043E;
						case 24:
							if (paragraphFormat.OwnerBase is spr\u173A)
							{
								num2 = 18;
								continue;
							}
							goto IL_03CA;
						case 25:
							if (paragraphFormat.OwnerBase is Paragraph)
							{
								num2 = 4;
								continue;
							}
							num2 = 20;
							continue;
						case 26:
							text = null;
							num2 = 27;
							continue;
						case 27:
							if (listFormat.CurrentListLevel != null)
							{
								num2 = 13;
								continue;
							}
							num2 = 8;
							continue;
						case 28:
							if (listFormat.ListLevelNumber > 0)
							{
								num2 = 0;
								continue;
							}
							return;
						case 29:
							goto IL_022E;
						case 30:
							goto IL_035B;
						}
						break;
						IL_022E:
						num2 = 3;
						continue;
						IL_03CA:
						this.ᜀ(A_0, listFormat);
						spr_u1CC = new spr\u1CC1(9738);
						num2 = 12;
						continue;
						IL_043E:
						num2 = 9;
						continue;
						IL_0463:
						paragraphFormat.Sprms.ᜆ(spr_u1CC);
						num2 = 5;
					}
				}
			}
			return;
			IL_035B:
			return;
			IL_0430:
			listFormat.CurrentListLevel.ParaStyleName = text;
			return;
		}
		}
	}

	// Token: 0x06001F49 RID: 8009 RVA: 0x0020888C File Offset: 0x0020788C
	private ListStyle ᜀ(ParagraphStyle A_0)
	{
		ParagraphStyle paragraphStyle;
		for (;;)
		{
			paragraphStyle = A_0.BaseStyle;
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
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_007B;
					case 1:
						if (paragraphStyle == null)
						{
							num = 5;
							continue;
						}
						num = 6;
						continue;
					case 2:
						goto IL_00C3;
					case 3:
						if (paragraphStyle == null)
						{
							num = 4;
							continue;
						}
						goto IL_007B;
					case 4:
						goto IL_005A;
					case 5:
						goto IL_009E;
					case 6:
						if (paragraphStyle.ListFormat.CurrentListStyle != null)
						{
							num = 2;
							continue;
						}
						paragraphStyle = paragraphStyle.BaseStyle;
						num = 0;
						continue;
					}
					break;
					IL_007B:
					num = 1;
				}
				break;
			}
			}
		}
		IL_005A:
		return null;
		IL_009E:
		if (true)
		{
		}
		return null;
		IL_00C3:
		return paragraphStyle.ListFormat.CurrentListStyle;
	}

	// Token: 0x06001F4A RID: 8010 RVA: 0x00208968 File Offset: 0x00207968
	private void ᜀ(XmlReader A_0, ListFormat A_1)
	{
		int num = 12;
		switch (0)
		{
		default:
			for (;;)
			{
				string localName = A_0.LocalName;
				A_0.Read();
				int num2 = 28;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						goto IL_0242;
					case 1:
					{
						string attribute;
						if (this.ᜎ().ContainsKey(attribute))
						{
							num2 = 8;
							continue;
						}
						goto IL_0242;
					}
					case 2:
						A_1.IsEmptyList = true;
						num2 = 24;
						continue;
					case 3:
						num3 = 8;
						num2 = 26;
						continue;
					case 4:
					{
						string localName2;
						if ((localName2 = A_0.LocalName) != null)
						{
							num2 = 30;
							continue;
						}
						goto IL_0242;
					}
					case 5:
						num2 = 21;
						continue;
					case 6:
						if (!(A_0.LocalName != localName))
						{
							if (true)
							{
							}
							num2 = 20;
							continue;
						}
						num2 = 4;
						continue;
					case 7:
						num2 = 0;
						continue;
					case 8:
					{
						string attribute;
						string text = this.ᜎ()[attribute];
						ListStyle listStyle = this.ᜄ.ListStyles.FindByName(text);
						num2 = 19;
						continue;
					}
					case 9:
					{
						ListStyle listStyle;
						if (listStyle.BaseListStyleName != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_03E8;
					}
					case 10:
					{
						string text;
						if (text != null)
						{
							num2 = 29;
							continue;
						}
						goto IL_0190;
					}
					case 11:
						num2 = 9;
						continue;
					case 12:
						goto IL_03E8;
					case 13:
						goto IL_0242;
					case 14:
					{
						string localName2;
						if (!(localName2 == ClipboardData.b("ᱱų᭵ㅷṹ", num)))
						{
							num2 = 7;
							continue;
						}
						string attribute = A_0.GetAttribute(ClipboardData.b("ѱᕳ\u1a75", num), ClipboardData.b("\u1a71sɵࡷ䁹卻兽\uf37f\ue181\uec83\ue385\ue587\ueb89ﾋꂍﾏ\ue291\uf193\uf895\ue097\uf799\uf09b\uf89d쾟킡즣장\udca7\ud9a9芫솭슯햱鮳솵ힷ좹\ud8bb캽늿귁ꟃꏅ믇막ꗋꃍ럏뿑룓崙\uead7\uead9\uecdb\ue8dd쿟迡藣迥蛧", num));
						num2 = 36;
						continue;
					}
					case 15:
						goto IL_0242;
					case 16:
					{
						string text2;
						if (this.ᜎ().ContainsKey(text2))
						{
							num2 = 23;
							continue;
						}
						goto IL_03E8;
					}
					case 17:
						num2 = 32;
						continue;
					case 18:
					{
						string localName2;
						if (!(localName2 == ClipboardData.b("\u1b71ᡳuᑷ", num)))
						{
							num2 = 34;
							continue;
						}
						num3 = int.Parse(A_0.GetAttribute(ClipboardData.b("ѱᕳ\u1a75", num), ClipboardData.b("\u1a71sɵࡷ䁹卻兽\uf37f\ue181\uec83\ue385\ue587\ueb89ﾋꂍﾏ\ue291\uf193\uf895\ue097\uf799\uf09b\uf89d쾟킡즣장\udca7\ud9a9芫솭슯햱鮳솵ힷ좹\ud8bb캽늿귁ꟃꏅ믇막ꗋꃍ럏뿑룓崙\uead7\uead9\uecdb\ue8dd쿟迡藣迥蛧", num)));
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03E8;
						default:
							if (false)
							{
							}
							num2 = 31;
							continue;
						}
						break;
					}
					case 19:
						if (this.\u1714 != null)
						{
							num2 = 11;
							continue;
						}
						goto IL_03E8;
					case 20:
						return;
					case 21:
					{
						ListStyle listStyle;
						if (listStyle.BaseListStyleName != string.Empty)
						{
							num2 = 17;
							continue;
						}
						goto IL_03E8;
					}
					case 22:
					{
						ListStyle listStyle;
						string text2 = this.\u1714[listStyle.BaseListStyleName];
						num2 = 16;
						continue;
					}
					case 23:
					{
						string text2;
						string text = this.ᜎ()[text2];
						num2 = 12;
						continue;
					}
					case 24:
						goto IL_0242;
					case 25:
						goto IL_0190;
					case 26:
						goto IL_0362;
					case 27:
						goto IL_02D8;
					case 28:
						goto IL_02D8;
					case 29:
					{
						string text;
						A_1.ApplyStyle(text);
						num2 = 25;
						continue;
					}
					case 30:
						num2 = 18;
						continue;
					case 31:
						if (num3 > 8)
						{
							num2 = 3;
							continue;
						}
						goto IL_0362;
					case 32:
					{
						ListStyle listStyle;
						if (this.\u1714.ContainsKey(listStyle.BaseListStyleName))
						{
							num2 = 22;
							continue;
						}
						goto IL_03E8;
					}
					case 33:
					{
						string attribute;
						A_1.LFOStyleName = this.ᜏ()[attribute];
						num2 = 13;
						continue;
					}
					case 34:
						num2 = 14;
						continue;
					case 35:
					{
						string attribute;
						if (this.ᜏ().ContainsKey(attribute))
						{
							num2 = 33;
							continue;
						}
						goto IL_0242;
					}
					case 36:
					{
						string attribute;
						if (attribute == ClipboardData.b("䉱", num))
						{
							num2 = 2;
							continue;
						}
						num2 = 1;
						continue;
					}
					}
					break;
					IL_0190:
					num2 = 35;
					continue;
					IL_0242:
					A_0.Read();
					num2 = 27;
					continue;
					IL_02D8:
					num2 = 6;
					continue;
					IL_0362:
					A_1.ListLevelNumber = num3;
					num2 = 15;
					continue;
					IL_03E8:
					num2 = 10;
				}
			}
			return;
		}
	}

	// Token: 0x06001F4B RID: 8011 RVA: 0x00208E3C File Offset: 0x00207E3C
	private void \u1712(XmlReader A_0)
	{
		int num = 5;
		int num2 = 21;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_011E;
			case 1:
				goto IL_011E;
			case 2:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 25;
					continue;
				}
				A_0.Read();
				num2 = 5;
				continue;
			case 3:
				if (A_0.IsEmptyElement)
				{
					num2 = 20;
					continue;
				}
				goto IL_00DF;
			case 4:
			{
				if (A_0.EOF)
				{
					num2 = 30;
					continue;
				}
				bool flag = false;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0333;
				default:
					if (false)
					{
					}
					num2 = 22;
					continue;
				}
				break;
			}
			case 5:
				goto IL_00DF;
			case 6:
				goto IL_01E2;
			case 7:
			{
				bool flag;
				if (!flag)
				{
					num2 = 12;
					continue;
				}
				goto IL_0106;
			}
			case 8:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 26;
					continue;
				}
				goto IL_011E;
			}
			case 9:
				goto IL_00B9;
			case 10:
			{
				string localName;
				if (!(localName == ClipboardData.b("ժᡬɮⅰ\u1a72ᙴ㕶౸\u177aᅼ\u1a7e\uf580", num)))
				{
					goto IL_0333;
				}
				this.ᜎ(this.ᜑ(A_0));
				num2 = 28;
				continue;
			}
			case 11:
			{
				string localName;
				if (!(localName == ClipboardData.b("੪ཬᱮհŲᑴᑶ൸㕺ࡼቾ", num)))
				{
					num2 = 18;
					continue;
				}
				this.ᜏ(A_0);
				num2 = 1;
				continue;
			}
			case 12:
				A_0.Read();
				num2 = 27;
				continue;
			case 13:
				if (A_0.NodeType != XmlNodeType.EndElement)
				{
					num2 = 34;
					continue;
				}
				return;
			case 14:
				goto IL_01DD;
			case 15:
				num2 = 8;
				continue;
			case 16:
				goto IL_0106;
			case 17:
				num2 = 0;
				continue;
			case 18:
				num2 = 33;
				continue;
			case 19:
				num2 = 4;
				continue;
			case 20:
				return;
			case 22:
				if (true)
				{
				}
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 15;
					continue;
				}
				A_0.Read();
				num2 = 16;
				continue;
			case 23:
				goto IL_01E2;
			case 24:
				if (A_0.LocalName != ClipboardData.b("ժᡬɮ፰ᙲݴṶ\u1778ᱺ", num))
				{
					num2 = 19;
					continue;
				}
				return;
			case 25:
				num2 = 29;
				continue;
			case 26:
				num2 = 10;
				continue;
			case 27:
				goto IL_0106;
			case 28:
				goto IL_011E;
			case 29:
			{
				if (A_0.LocalName != ClipboardData.b("ժᡬɮ፰ᙲݴṶ\u1778ᱺ", num))
				{
					num2 = 14;
					continue;
				}
				bool flag = false;
				A_0.Read();
				this.ᜀ(A_0);
				num2 = 23;
				continue;
			}
			case 30:
				goto IL_022B;
			case 31:
				goto IL_011E;
			case 32:
				num2 = 11;
				continue;
			case 33:
			{
				string localName;
				if (!(localName == ClipboardData.b("ժᡬɮ", num)))
				{
					num2 = 17;
					continue;
				}
				this.ᜐ(A_0);
				num2 = 31;
				continue;
			}
			case 34:
				num2 = 24;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 9;
				continue;
			}
			num2 = 3;
			continue;
			IL_00DF:
			num2 = 2;
			continue;
			IL_0106:
			this.ᜀ(A_0);
			num2 = 6;
			continue;
			IL_011E:
			num2 = 7;
			continue;
			IL_01E2:
			num2 = 13;
			continue;
			IL_0333:
			num2 = 32;
		}
		IL_00B9:
		throw new ArgumentNullException(ClipboardData.b("ᥪ\u086c\u0e6eᕰᙲݴ", num));
		IL_01DD:
		throw new XmlException(ClipboardData.b("㹪\u036c੮॰Ͳ\u1074ᑶ൸Ṻ\u197c彾呂\uee82\ue984Ꞇﶈ\uea8a\uea8c꾎", num) + A_0.LocalName);
		IL_022B:;
	}

	// Token: 0x06001F4C RID: 8012 RVA: 0x00209248 File Offset: 0x00208248
	private XmlReader ᜑ(XmlReader A_0)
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
		MemoryStream memoryStream = this.ᜢ(A_0);
		memoryStream.Position = 0L;
		return spr\u23D7.ᜀ(memoryStream);
	}

	// Token: 0x06001F4D RID: 8013 RVA: 0x0020929C File Offset: 0x0020829C
	private void ᜐ(XmlReader A_0)
	{
		int num = 4;
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			int num2 = 23;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_018D;
				case 1:
					goto IL_031A;
				case 2:
					goto IL_018D;
				case 3:
					goto IL_0236;
				case 4:
					num2 = 6;
					continue;
				case 5:
				{
					string attribute;
					if (this.ᜍ().ContainsKey(attribute))
					{
						num2 = 24;
						continue;
					}
					goto IL_031A;
				}
				case 6:
				{
					if (!(A_0.LocalName != ClipboardData.b("୩\u0e6bᵭѯqᕳᕵ౷㑹ॻ\u137d", num)))
					{
						num2 = 3;
						continue;
					}
					bool flag = false;
					num2 = 17;
					continue;
				}
				case 7:
					return;
				case 8:
				{
					string localName;
					if (!(localName == ClipboardData.b("٩\u1a6bɭ㽯ѱᅳѵ\u0a77፹\u187b᭽", num)))
					{
						num2 = 10;
						continue;
					}
					string attribute2;
					this.ᜃ(A_0, attribute2);
					num2 = 1;
					continue;
				}
				case 9:
					A_0.Read();
					num2 = 2;
					continue;
				case 10:
					num2 = 22;
					continue;
				case 11:
					num2 = 26;
					continue;
				case 12:
					goto IL_018D;
				case 13:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 11;
						continue;
					}
					goto IL_031A;
				}
				case 14:
				{
					bool flag;
					if (!flag)
					{
						num2 = 9;
						continue;
					}
					goto IL_018D;
				}
				case 15:
					goto IL_031A;
				case 16:
					if (A_0.NodeType != XmlNodeType.EndElement)
					{
						goto IL_01A6;
					}
					return;
				case 17:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 19;
						continue;
					}
					A_0.Read();
					num2 = 0;
					continue;
				case 18:
				{
					if (A_0.IsEmptyElement)
					{
						num2 = 7;
						continue;
					}
					bool flag = false;
					string attribute2 = A_0.GetAttribute(ClipboardData.b("ѩᥫ\u036d㥯ᙱ", num), ClipboardData.b("ɩᡫ\u1a6do䡱孳奵୷\u1979ᑻ᭽\ued7f\ue381\uf783ꢅ\ue787憎\ue98b\ue08d\ue88fﾑ\uf893\uf095\uf797\ue899\uf19bﾝ풟톡誣즥\udaa7충莫\ud9ad\udfaf삱킳욵쪷햹\udfbb\udbbd뎿뇁귃\ua8c5꿇Ꟊꃋ\ue1cd\ue2cf\ue2d1\ue4d3\ue0d5\uf7d7럙뷛럝軟", num));
					A_0.Read();
					this.ᜀ(A_0);
					num2 = 12;
					continue;
				}
				case 19:
					num2 = 13;
					continue;
				case 20:
					goto IL_00D9;
				case 21:
					if (A_0.LocalName != ClipboardData.b("ѩᥫ\u036d", num))
					{
						num2 = 25;
						continue;
					}
					num2 = 18;
					continue;
				case 22:
					goto IL_031A;
				case 24:
				{
					string attribute;
					string attribute2;
					this.ᜎ().Add(attribute2, this.ᜍ()[attribute]);
					num2 = 15;
					continue;
				}
				case 25:
					goto IL_02F1;
				case 26:
				{
					string localName;
					if (!(localName == ClipboardData.b("୩\u0e6bᵭѯqᕳᕵ౷㑹ॻ\u137d쥿\ue681", num)))
					{
						num2 = 27;
						continue;
					}
					string attribute = A_0.GetAttribute(ClipboardData.b("ᱩ൫ɭ", num), ClipboardData.b("ɩᡫ\u1a6do䡱孳奵୷\u1979ᑻ᭽\ued7f\ue381\uf783ꢅ\ue787憎\ue98b\ue08d\ue88fﾑ\uf893\uf095\uf797\ue899\uf19bﾝ풟톡誣즥\udaa7충莫\ud9ad\udfaf삱킳욵쪷햹\udfbb\udbbd뎿뇁귃\ua8c5꿇Ꟊꃋ\ue1cd\ue2cf\ue2d1\ue4d3\ue0d5\uf7d7럙뷛럝軟", num));
					num2 = 5;
					continue;
				}
				case 27:
					num2 = 8;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_01A6:
					num2 = 4;
					continue;
				default:
					if (false)
					{
					}
					if (A_0 == null)
					{
						num2 = 20;
						continue;
					}
					num2 = 21;
					continue;
				}
				IL_018D:
				num2 = 16;
				continue;
				IL_031A:
				num2 = 14;
			}
			IL_00D9:
			throw new ArgumentException(ClipboardData.b("ᡩ५\u0f6dᑯ\u1771ٳ", num));
			IL_0236:
			return;
			IL_02F1:
			throw new XmlException(ClipboardData.b("㽩ɫ୭\u086fɱᅳᕵ౷ό\u187b幽\uf87f\uef81\ue883ꚅﲇ\ueb89\ueb8b꺍", num) + A_0.LocalName);
		}
		}
	}

	// Token: 0x06001F4E RID: 8014 RVA: 0x00209668 File Offset: 0x00208668
	private void ᜃ(XmlReader A_0, string A_1)
	{
		int num = 9;
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			int num2 = 13;
			for (;;)
			{
				OverrideLevelFormat overrideLevelFormat;
				string attribute;
				switch (num2)
				{
				case 0:
					goto IL_0172;
				case 1:
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009B;
					}
					if (false)
					{
					}
					spr\u177D spr_u177D = new spr\u177D(this.ᜄ);
					spr_u177D.Name = ClipboardData.b("⍮ᝰᱲ♴Ͷx\u177a\u187c⁾", num) + Guid.NewGuid();
					this.ᜏ().Add(A_1, spr_u177D.Name);
					this.ᜄ.ListOverrides.ᜀ(spr_u177D);
					num2 = 7;
					continue;
				}
				case 2:
					return;
				case 3:
				{
					if (A_0.IsEmptyElement)
					{
						num2 = 2;
						continue;
					}
					spr\u177D spr_u177D = null;
					num2 = 9;
					continue;
				}
				case 4:
					this.ᜀ(A_0, overrideLevelFormat);
					num2 = 10;
					continue;
				case 5:
					if (attribute != null)
					{
						num2 = 14;
						continue;
					}
					return;
				case 6:
					goto IL_010C;
				case 7:
					goto IL_0172;
				case 8:
					if (A_0.LocalName != ClipboardData.b("\u036eݰὲ㩴Ŷᱸॺ\u0f7cᙾ\ue580\ue682", num))
					{
						num2 = 6;
						continue;
					}
					num2 = 3;
					continue;
				case 9:
				{
					if (!this.ᜏ().ContainsKey(A_1))
					{
						num2 = 1;
						continue;
					}
					spr\u177D spr_u177D = this.ᜄ.ListOverrides.ᜀ(this.ᜏ()[A_1]);
					goto IL_009B;
				}
				case 10:
					goto IL_01D8;
				case 11:
					goto IL_0079;
				case 12:
					if (A_0.LocalName == ClipboardData.b("\u036eݰὲ㩴Ŷᱸॺ\u0f7cᙾ\ue580\ue682", num))
					{
						num2 = 4;
						continue;
					}
					return;
				case 14:
				{
					int num3 = int.Parse(attribute);
					spr\u177D spr_u177D;
					spr_u177D.ᜃ().ᜀ(num3, overrideLevelFormat);
					num2 = 12;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 11;
					continue;
				}
				num2 = 8;
				continue;
				IL_009B:
				num2 = 0;
				continue;
				IL_0172:
				attribute = A_0.GetAttribute(ClipboardData.b("ٮᵰղᥴ", num), ClipboardData.b("ݮհݲմ䵶噸呺\u0e7c᱾\ue980\ue682\ue884\ue686愈ꖊ\ue28cﾎ\uf490ﶒ\ued94殺\uf598ﶚ\uf29c\ued9e철슢톤풦螨쒪\udfac좮麰쒲\udab4얶\uddb8쮺쾼킾ꋀꛂ뛄듆ꃈꗊ\uaaccꋎ뷐ﳒ\ue7d4\ue7d6\ue9d8\uedda\uf2dc닞胠諢诤", num));
				overrideLevelFormat = new OverrideLevelFormat(this.ᜄ);
				num2 = 5;
			}
			IL_0079:
			throw new ArgumentException(ClipboardData.b("ᵮᑰቲᅴቶ\u0b78", num));
			IL_010C:
			throw new XmlException(ClipboardData.b("㩮ὰᙲ൴ݶᱸ\u187aॼ\u1a7e\ue580ꎂﶄ\uea86\ue588ꮊ歷\uee8e\uf690뎒", num) + A_0.LocalName);
			IL_01D8:
			return;
		}
		}
	}

	// Token: 0x06001F4F RID: 8015 RVA: 0x00209924 File Offset: 0x00208924
	private void ᜀ(XmlReader A_0, OverrideLevelFormat A_1)
	{
		int num = 5;
		for (;;)
		{
			bool flag = false;
			A_0.Read();
			this.ᜀ(A_0);
			int num2 = 9;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 16;
					continue;
				case 1:
					if (A_0.NodeType != XmlNodeType.EndElement)
					{
						num2 = 7;
						continue;
					}
					return;
				case 2:
					if (!(A_0.LocalName != ClipboardData.b("ݪ\u1b6c\u036e㹰ղ\u1074ն\u0b78ቺ\u197c\u1a7e", num)))
					{
						num2 = 3;
						continue;
					}
					flag = false;
					num2 = 6;
					continue;
				case 3:
					return;
				case 4:
					num2 = 10;
					continue;
				case 5:
				{
					string attribute;
					if (attribute != null)
					{
						num2 = 14;
						continue;
					}
					goto IL_02B8;
				}
				case 6:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 4;
						continue;
					}
					A_0.Read();
					num2 = 8;
					continue;
				case 7:
					num2 = 2;
					continue;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_022F;
					default:
						if (false)
						{
						}
						goto IL_00F7;
					}
					break;
				case 9:
					goto IL_01D4;
				case 10:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_0130;
				}
				case 11:
					if (!flag)
					{
						num2 = 23;
						continue;
					}
					goto IL_00F7;
				case 12:
					goto IL_0130;
				case 13:
					goto IL_0130;
				case 14:
				{
					string attribute;
					A_1.StartAt = int.Parse(attribute);
					num2 = 17;
					continue;
				}
				case 15:
					goto IL_0130;
				case 16:
				{
					string localName;
					if (!(localName == ClipboardData.b("ᡪᥬ\u0e6eͰݲ㩴Ŷᱸॺ\u0f7cᙾ\ue580\ue682", num)))
					{
						num2 = 20;
						continue;
					}
					string attribute = A_0.GetAttribute(ClipboardData.b("ᵪ౬\u036e", num), ClipboardData.b("\u036aᥬ\u1b6eŰ䥲婴塶\u0a78\u187aᕼ\u1a7e\uec80\ue282\uf684ꦆ\ue688ﮊ\ue88c\ue18e\ue990ﺒ璉\uf196\uf698\ue99a\uf09cﺞ햠킢认좦\udba8첪芬\ud8ae\udeb0솲톴잶쮸풺\udebc\udabe닀냂계꧆껈ꛊꇌ\ue0ce\ue3d0\ue3d2\ue5d4\ue1d6\uf6d8뛚볜뛞迠", num));
					if (true)
					{
					}
					num2 = 5;
					continue;
				}
				case 17:
					goto IL_02B8;
				case 18:
					goto IL_01D4;
				case 19:
					goto IL_00F7;
				case 20:
					num2 = 22;
					continue;
				case 21:
					goto IL_022F;
				case 22:
				{
					string localName;
					if (!(localName == ClipboardData.b("ݪ\u1b6c\u036e", num)))
					{
						num2 = 21;
						continue;
					}
					A_1.OverrideFormatting = true;
					this.ᜁ(A_0, A_1.OverrideListLevel);
					num2 = 15;
					continue;
				}
				case 23:
					A_0.Read();
					num2 = 19;
					continue;
				}
				break;
				IL_00F7:
				this.ᜀ(A_0);
				num2 = 18;
				continue;
				IL_0130:
				num2 = 11;
				continue;
				IL_01D4:
				num2 = 1;
				continue;
				IL_022F:
				num2 = 12;
				continue;
				IL_02B8:
				A_1.OverrideStartAtValue = true;
				num2 = 13;
			}
		}
	}

	// Token: 0x06001F50 RID: 8016 RVA: 0x00209C00 File Offset: 0x00208C00
	private void ᜏ(XmlReader A_0)
	{
		int num = 9;
		if (true)
		{
		}
		int num2 = 8;
		string attribute;
		ListStyle listStyle;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 7;
				continue;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0058;
				default:
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				break;
			case 2:
				goto IL_00BA;
			case 3:
				goto IL_0164;
			case 4:
				goto IL_0169;
			case 5:
				if (A_0.LocalName != ClipboardData.b("\u0e6e፰rŴնᡸ\u187aॼㅾ\uf480\uee82", num))
				{
					num2 = 3;
					continue;
				}
				goto IL_0058;
			case 6:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 1;
					continue;
				}
				A_0.Read();
				num2 = 4;
				continue;
			case 7:
				goto IL_010F;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			goto IL_0169;
			IL_0058:
			attribute = A_0.GetAttribute(ClipboardData.b("\u0e6e፰rŴնᡸ\u187aॼㅾ\uf480\uee82첄\ue386", num), ClipboardData.b("ݮհݲմ䵶噸呺\u0e7c᱾\ue980\ue682\ue884\ue686愈ꖊ\ue28cﾎ\uf490ﶒ\ued94殺\uf598ﶚ\uf29c\ued9e철슢톤풦螨쒪\udfac좮麰쒲\udab4얶\uddb8쮺쾼킾ꋀꛂ뛄듆ꃈꗊ\uaaccꋎ뷐ﳒ\ue7d4\ue7d6\ue9d8\uedda\uf2dc닞胠諢诤", num));
			listStyle = new ListStyle(this.ᜄ);
			this.ᜀ(A_0, listStyle);
			this.ᜄ.ListStyles.Add(listStyle);
			this.ᜁ(listStyle);
			this.ᜀ(listStyle);
			num2 = 2;
			continue;
			IL_0169:
			num2 = 6;
		}
		IL_00BA:
		listStyle.IsSimple = listStyle.Levels.Count == 1;
		this.ᜍ().Add(attribute, listStyle.Name);
		return;
		IL_010F:
		throw new ArgumentNullException(ClipboardData.b("ᵮᑰቲᅴቶ\u0b78", num));
		IL_0164:
		throw new XmlException(ClipboardData.b("㩮ὰᙲ൴ݶᱸ\u187aॼ\u1a7e\ue580ꎂﶄ\uea86\ue588ꮊ歷\uee8e\uf690뎒", num) + A_0.LocalName);
	}

	// Token: 0x06001F51 RID: 8017 RVA: 0x00209DD0 File Offset: 0x00208DD0
	private void ᜀ(XmlReader A_0, ListStyle A_1)
	{
		int num = 16;
		int num2 = 8;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 6;
				continue;
			case 1:
				num2 = 29;
				continue;
			case 2:
				goto IL_01AE;
			case 3:
				A_1.IsHybrid = true;
				num2 = 25;
				continue;
			case 4:
			{
				bool flag;
				if (!flag)
				{
					num2 = 9;
					continue;
				}
				goto IL_0215;
			}
			case 5:
				goto IL_041A;
			case 6:
				goto IL_0453;
			case 7:
			{
				string localName;
				if (!(localName == ClipboardData.b("\u1a75\u0e77ᙹ", num)))
				{
					num2 = 0;
					continue;
				}
				ListLevel listLevel = new ListLevel(A_1);
				A_1.Levels.ᜁ(listLevel);
				this.ᜁ(A_0, listLevel);
				num2 = 33;
				continue;
			}
			case 9:
				A_0.Read();
				num2 = 15;
				continue;
			case 10:
				num2 = 7;
				continue;
			case 11:
				goto IL_0215;
			case 12:
			{
				if (!(A_0.LocalName != ClipboardData.b("\u1775\u1a77ॹࡻ౽\ue17f\ue181\uf083종ﶇ\ue789", num)))
				{
					num2 = 30;
					continue;
				}
				bool flag = false;
				num2 = 13;
				continue;
			}
			case 13:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 26;
					continue;
				}
				A_0.Read();
				num2 = 11;
				continue;
			case 14:
				goto IL_0453;
			case 15:
				goto IL_0215;
			case 16:
				if (A_0.LocalName != ClipboardData.b("\u1775\u1a77ॹࡻ౽\ue17f\ue181\uf083종ﶇ\ue789", num))
				{
					num2 = 5;
					continue;
				}
				num2 = 22;
				continue;
			case 17:
				num2 = 18;
				continue;
			case 18:
			{
				string localName;
				if (!(localName == ClipboardData.b("յ౷\u0379ၻ᭽챿\ueb81\uea83\ued85", num)))
				{
					num2 = 10;
					continue;
				}
				A_1.StyleLink = A_0.GetAttribute(ClipboardData.b("u\u1977ᙹ", num), ClipboardData.b("ṵ౷\u0e79౻䑽꽿궁\uf783\ue585\ue087\uef89\ue18b\uef8d\ue38f벑ﮓ\ue695ﶗ\uf499\ue49b\uf39d첟쒡쮣풥얧쮩\ud8ab\uddad麯\uddb1욳통鞷춹펻첽꒿닁뛃꧅ꯇ꿉뿋뷍맏병돓믕듗\uf5d9\ueedb\ueedd탟퓡쯣该觧菩苫", num));
				num2 = 14;
				continue;
			}
			case 19:
				goto IL_01AE;
			case 20:
				IL_01D9:
				num2 = 12;
				continue;
			case 21:
			{
				string localName;
				if (!(localName == ClipboardData.b("᭵൷ᙹࡻ\u177d챿\ue781\uf283\ue385\ue487\ude89\uf58bﺍ\uf58f", num)))
				{
					num2 = 1;
					continue;
				}
				num2 = 28;
				continue;
			}
			case 22:
			{
				if (A_0.IsEmptyElement)
				{
					num2 = 32;
					continue;
				}
				bool flag = false;
				A_0.Read();
				this.ᜀ(A_0);
				num2 = 2;
				continue;
			}
			case 23:
				if (A_0.NodeType != XmlNodeType.EndElement)
				{
					num2 = 20;
					continue;
				}
				return;
			case 24:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 34;
					continue;
				}
				goto IL_0453;
			}
			case 25:
				goto IL_0453;
			case 26:
				num2 = 24;
				continue;
			case 27:
				goto IL_0453;
			case 28:
				if (A_0.GetAttribute(ClipboardData.b("u\u1977ᙹ", num), ClipboardData.b("ṵ౷\u0e79౻䑽꽿궁\uf783\ue585\ue087\uef89\ue18b\uef8d\ue38f벑ﮓ\ue695ﶗ\uf499\ue49b\uf39d첟쒡쮣풥얧쮩\ud8ab\uddad麯\uddb1욳통鞷춹펻첽꒿닁뛃꧅ꯇ꿉뿋뷍맏병돓믕듗\uf5d9\ueedb\ueedd탟퓡쯣该觧菩苫", num)) == ClipboardData.b("ṵŷ\u1879\u0e7b\u177d\ue47f쾁\uf183\uea85ﲇ\ue389\ue08b\ueb8d\ue68f\uf791\uf893", num))
				{
					num2 = 3;
					continue;
				}
				goto IL_0453;
			case 29:
			{
				string localName;
				if (!(localName == ClipboardData.b("ᡵ൷\u1779⽻\u0a7d勵\uee81\ue183쪅\ue187\ue489\ue78b", num)))
				{
					num2 = 17;
					continue;
				}
				A_1.BaseListStyleName = A_0.GetAttribute(ClipboardData.b("u\u1977ᙹ", num), ClipboardData.b("ṵ౷\u0e79౻䑽꽿궁\uf783\ue585\ue087\uef89\ue18b\uef8d\ue38f벑ﮓ\ue695ﶗ\uf499\ue49b\uf39d첟쒡쮣풥얧쮩\ud8ab\uddad麯\uddb1욳통鞷춹펻첽꒿닁뛃꧅ꯇ꿉뿋뷍맏병돓믕듗\uf5d9\ueedb\ueedd탟퓡쯣该觧菩苫", num));
				num2 = 27;
				continue;
			}
			case 30:
				goto IL_025D;
			case 31:
				goto IL_00B9;
			case 32:
				return;
			case 33:
				goto IL_0453;
			case 34:
				num2 = 21;
				continue;
			}
			if (A_1 == null)
			{
				num2 = 31;
				continue;
			}
			num2 = 16;
			continue;
			IL_01AE:
			if (true)
			{
			}
			num2 = 23;
			continue;
			IL_0453:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_01D9;
			default:
				if (false)
				{
				}
				num2 = 4;
				continue;
			}
			IL_0215:
			this.ᜀ(A_0);
			num2 = 19;
		}
		IL_00B9:
		throw new ArgumentException(ClipboardData.b("\u1a75ᅷॹࡻ幽\uf37f\uf681ﶃ\uea85\ued87", num));
		IL_025D:
		return;
		IL_041A:
		throw new XmlException(ClipboardData.b("⍵ᙷόѻ\u0e7d\ue57f\ue181\uf083\ue385\uec87ꪉ\uf48b\ue38dﲏ늑\ue093\uf795ﾗ몙", num) + A_0.LocalName);
	}

	// Token: 0x06001F52 RID: 8018 RVA: 0x0020A270 File Offset: 0x00209270
	private void ᜁ(XmlReader A_0, ListLevel A_1)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 16;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_017E;
				case 1:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 24;
						continue;
					}
					A_0.Read();
					num2 = 8;
					continue;
				case 2:
					goto IL_0373;
				case 3:
					goto IL_017E;
				case 4:
				{
					if (!(A_0.LocalName != ClipboardData.b("ɭٯṱ", num)))
					{
						num2 = 15;
						continue;
					}
					bool flag = false;
					num2 = 1;
					continue;
				}
				case 5:
					A_1.NoRestartByHigher = true;
					num2 = 0;
					continue;
				case 6:
				{
					string attribute;
					if (this.ᜈ().ContainsKey(attribute))
					{
						num2 = 34;
						continue;
					}
					goto IL_017E;
				}
				case 7:
					goto IL_00F6;
				case 8:
					goto IL_01DE;
				case 9:
					goto IL_017E;
				case 10:
				{
					int num3;
					switch (num3)
					{
					case 0:
						A_1.StartAt = int.Parse(A_0.GetAttribute(ClipboardData.b("ᡭᅯṱ", num), ClipboardData.b("٭ѯٱѳ䱵坷啹\u0f7bᵽ\ue87f\ue781\ue983\ue785ﮇꒉ\ue38bﺍ\uf58fﲑ\uec93ﮕ\uf497ﲙ\uf39b\uec9d춟쎡킣향蚧얩\udeab즭龯얱\udbb3쒵\udcb7쪹캻톽ꎿꟁ럃뗅ꇇ\ua4c9ꯋꏍ볏\ufdd1\ue6d3\ue6d5\ue8d7\uecd9\uf3db돝臟诡諣", num)));
						num2 = 38;
						continue;
					case 1:
						this.ᜋ(A_0, A_1.ParagraphFormat);
						num2 = 19;
						continue;
					case 2:
						this.ᜋ(A_0, A_1.CharacterFormat);
						num2 = 9;
						continue;
					case 3:
						A_1.IsLegalStyleNumbering = true;
						num2 = 43;
						continue;
					case 4:
					{
						string attribute2 = A_0.GetAttribute(ClipboardData.b("ᡭᅯṱ", num), ClipboardData.b("٭ѯٱѳ䱵坷啹\u0f7bᵽ\ue87f\ue781\ue983\ue785ﮇꒉ\ue38bﺍ\uf58fﲑ\uec93ﮕ\uf497ﲙ\uf39b\uec9d춟쎡킣향蚧얩\udeab즭龯얱\udbb3쒵\udcb7쪹캻톽ꎿꟁ럃뗅ꇇ\ua4c9ꯋꏍ볏\ufdd1\ue6d3\ue6d5\ue8d7\uecd9\uf3db돝臟诡諣", num));
						num2 = 12;
						continue;
					}
					case 5:
					{
						string attribute = A_0.GetAttribute(ClipboardData.b("ᡭᅯṱ", num), ClipboardData.b("٭ѯٱѳ䱵坷啹\u0f7bᵽ\ue87f\ue781\ue983\ue785ﮇꒉ\ue38bﺍ\uf58fﲑ\uec93ﮕ\uf497ﲙ\uf39b\uec9d춟쎡킣향蚧얩\udeab즭龯얱\udbb3쒵\udcb7쪹캻톽ꎿꟁ럃뗅ꇇ\ua4c9ꯋꏍ볏\ufdd1\ue6d3\ue6d5\ue8d7\uecd9\uf3db돝臟诡諣", num));
						num2 = 6;
						continue;
					}
					case 6:
					{
						string attribute3 = A_0.GetAttribute(ClipboardData.b("ᡭᅯṱ", num), ClipboardData.b("٭ѯٱѳ䱵坷啹\u0f7bᵽ\ue87f\ue781\ue983\ue785ﮇꒉ\ue38bﺍ\uf58fﲑ\uec93ﮕ\uf497ﲙ\uf39b\uec9d춟쎡킣향蚧얩\udeab즭龯얱\udbb3쒵\udcb7쪹캻톽ꎿꟁ럃뗅ꇇ\ua4c9ꯋꏍ볏\ufdd1\ue6d3\ue6d5\ue8d7\uecd9\uf3db돝臟诡諣", num));
						num2 = 21;
						continue;
					}
					case 7:
					{
						string attribute4 = A_0.GetAttribute(ClipboardData.b("ᡭᅯṱ", num), ClipboardData.b("٭ѯٱѳ䱵坷啹\u0f7bᵽ\ue87f\ue781\ue983\ue785ﮇꒉ\ue38bﺍ\uf58fﲑ\uec93ﮕ\uf497ﲙ\uf39b\uec9d춟쎡킣향蚧얩\udeab즭龯얱\udbb3쒵\udcb7쪹캻톽ꎿꟁ럃뗅ꇇ\ua4c9ꯋꏍ볏\ufdd1\ue6d3\ue6d5\ue8d7\uecd9\uf3db돝臟诡諣", num));
						A_1.PatternType = this.ᜏ(attribute4);
						num2 = 42;
						continue;
					}
					case 8:
					{
						string attribute5 = A_0.GetAttribute(ClipboardData.b("ᡭᅯṱ", num), ClipboardData.b("٭ѯٱѳ䱵坷啹\u0f7bᵽ\ue87f\ue781\ue983\ue785ﮇꒉ\ue38bﺍ\uf58fﲑ\uec93ﮕ\uf497ﲙ\uf39b\uec9d춟쎡킣향蚧얩\udeab즭龯얱\udbb3쒵\udcb7쪹캻톽ꎿꟁ럃뗅ꇇ\ua4c9ꯋꏍ볏\ufdd1\ue6d3\ue6d5\ue8d7\uecd9\uf3db돝臟诡諣", num));
						this.ᜀ(A_1, attribute5);
						num2 = 28;
						continue;
					}
					case 9:
					{
						string attribute6 = A_0.GetAttribute(ClipboardData.b("ᡭᅯṱ", num), ClipboardData.b("٭ѯٱѳ䱵坷啹\u0f7bᵽ\ue87f\ue781\ue983\ue785ﮇꒉ\ue38bﺍ\uf58fﲑ\uec93ﮕ\uf497ﲙ\uf39b\uec9d춟쎡킣향蚧얩\udeab즭龯얱\udbb3쒵\udcb7쪹캻톽ꎿꟁ럃뗅ꇇ\ua4c9ꯋꏍ볏\ufdd1\ue6d3\ue6d5\ue8d7\uecd9\uf3db돝臟诡諣", num));
						A_1.NumberAlignment = this.ᜑ(attribute6);
						num2 = 17;
						continue;
					}
					case 10:
					{
						string attribute7 = A_0.GetAttribute(ClipboardData.b("ᡭᅯṱ", num), ClipboardData.b("٭ѯٱѳ䱵坷啹\u0f7bᵽ\ue87f\ue781\ue983\ue785ﮇꒉ\ue38bﺍ\uf58fﲑ\uec93ﮕ\uf497ﲙ\uf39b\uec9d춟쎡킣향蚧얩\udeab즭龯얱\udbb3쒵\udcb7쪹캻톽ꎿꟁ럃뗅ꇇ\ua4c9ꯋꏍ볏\ufdd1\ue6d3\ue6d5\ue8d7\uecd9\uf3db돝臟诡諣", num));
						A_1.FollowCharacter = this.\u1712(attribute7);
						num2 = 3;
						continue;
					}
					case 11:
						this.ᜀ(A_0, A_1);
						num2 = 45;
						continue;
					default:
						num2 = 11;
						continue;
					}
					break;
				}
				case 11:
					num2 = 33;
					continue;
				case 12:
				{
					string attribute2;
					if (attribute2 == ClipboardData.b("幭", num))
					{
						num2 = 5;
						continue;
					}
					goto IL_017E;
				}
				case 13:
					goto IL_017E;
				case 14:
					if (A_0.NodeType != XmlNodeType.EndElement)
					{
						num2 = 27;
						continue;
					}
					return;
				case 15:
					goto IL_02C6;
				case 17:
					goto IL_017E;
				case 18:
					return;
				case 19:
					goto IL_017E;
				case 20:
					spr᧓.ᝤ = new Dictionary<string, int>(12)
					{
						{
							ClipboardData.b("ᵭѯ፱ٳɵ", num),
							0
						},
						{
							ClipboardData.b("ṭ\u206fq", num),
							1
						},
						{
							ClipboardData.b("ᱭ\u206fq", num),
							2
						},
						{
							ClipboardData.b("ݭ\u036f㹱፳\u1a75", num),
							3
						},
						{
							ClipboardData.b("ɭٯṱ♳፵୷\u0e79ᵻ౽\uf47f", num),
							4
						},
						{
							ClipboardData.b("ṭ⍯ٱ൳\u1a75ᵷ", num),
							5
						},
						{
							ClipboardData.b("ɭٯṱ⑳ή᭷㡹ॻች\uec7f\ue781\uf083쾅\uec87", num),
							6
						},
						{
							ClipboardData.b("mկά㉳᭵౷", num),
							7
						},
						{
							ClipboardData.b("ɭٯṱ\u2073፵w\u0e79", num),
							8
						},
						{
							ClipboardData.b("ɭٯṱ㹳ᕵ", num),
							9
						},
						{
							ClipboardData.b("ᵭկᑱታ", num),
							10
						},
						{
							ClipboardData.b("ɭᕯᕱᕳᕵŷ", num),
							11
						}
					};
					num2 = 2;
					continue;
				case 21:
				{
					string attribute3;
					if (this.\u1719().ContainsKey(attribute3))
					{
						num2 = 35;
						continue;
					}
					goto IL_017E;
				}
				case 22:
					A_0.Read();
					num2 = 25;
					continue;
				case 23:
				{
					int num3;
					string localName;
					if (spr᧓.ᝤ.TryGetValue(localName, out num3))
					{
						num2 = 40;
						continue;
					}
					goto IL_017E;
				}
				case 24:
					num2 = 44;
					continue;
				case 25:
					goto IL_01DE;
				case 26:
					goto IL_0762;
				case 27:
					num2 = 4;
					continue;
				case 28:
					goto IL_017E;
				case 29:
					goto IL_06C9;
				case 30:
					goto IL_017E;
				case 31:
				{
					bool flag;
					if (!flag)
					{
						num2 = 22;
						continue;
					}
					goto IL_01DE;
				}
				case 32:
					num2 = 36;
					continue;
				case 33:
					goto IL_017E;
				case 34:
				{
					string attribute;
					A_1.ParaStyleName = this.ᜈ()[attribute];
					num2 = 13;
					continue;
				}
				case 35:
				{
					string attribute3;
					A_1.PicBullet = this.\u1719()[attribute3];
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0267;
					default:
						if (false)
						{
						}
						num2 = 30;
						continue;
					}
					break;
				}
				case 36:
					if (spr᧓.ᝤ == null)
					{
						goto IL_0267;
					}
					goto IL_0373;
				case 37:
				{
					if (A_0.IsEmptyElement)
					{
						num2 = 18;
						continue;
					}
					bool flag = false;
					A_0.Read();
					this.ᜀ(A_0);
					num2 = 26;
					continue;
				}
				case 38:
					goto IL_017E;
				case 39:
					goto IL_0762;
				case 40:
					num2 = 10;
					continue;
				case 41:
					if (A_0.LocalName != ClipboardData.b("ɭٯṱ", num))
					{
						num2 = 29;
						continue;
					}
					num2 = 37;
					continue;
				case 42:
					goto IL_017E;
				case 43:
					goto IL_017E;
				case 44:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 32;
						continue;
					}
					goto IL_017E;
				}
				case 45:
					goto IL_017E;
				}
				if (A_1 == null)
				{
					num2 = 7;
					continue;
				}
				num2 = 41;
				continue;
				IL_017E:
				num2 = 31;
				continue;
				IL_01DE:
				if (true)
				{
				}
				this.ᜀ(A_0);
				num2 = 39;
				continue;
				IL_0267:
				num2 = 20;
				continue;
				IL_0373:
				num2 = 23;
				continue;
				IL_0762:
				num2 = 14;
			}
			IL_00F6:
			throw new ArgumentException(ClipboardData.b("ɭ\u196fűs噵ᑷό\u0a7b᭽\uec7f", num));
			IL_02C6:
			return;
			IL_06C9:
			throw new XmlException(ClipboardData.b("㭭ṯ\u1771\u0c73ٵᵷ\u1979ࡻ᭽\ue47fꊁﲃ\ueb85\ue487ꪉ\uf88b\uef8d\uf78f늑", num) + A_0.LocalName);
		}
		}
	}

	// Token: 0x06001F53 RID: 8019 RVA: 0x0020AA64 File Offset: 0x00209A64
	private void ᜀ(XmlReader A_0, ListLevel A_1)
	{
		int num = 7;
		string text;
		for (;;)
		{
			text = A_0.GetAttribute(ClipboardData.b("Ŭ੮ᙰቲᙴ\u0e76", num), ClipboardData.b("լ\u1b6eհͲ佴塶噸ࡺṼ\u177e\ue480\uee82\ue484\uf486ꞈ\ue48aﶌ\uea8eﾐ\ueb92\uf894ﮖﾘ\uf49a\uef9c\uf29e삠힢횤覦욨\ud9aa쪬肮우\udcb2잴펶즸즺튼\udcbe꓀냂뛄껆ꟈ곊ꃌꏎﻐ\ue1d2\ue5d4\ue7d6\uefd8\uf4da냜뻞裠跢", num));
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 3;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0072;
					default:
						if (false)
						{
						}
						num2 = 7;
						continue;
					}
					break;
				case 2:
					goto IL_0098;
				case 3:
					if (!(text == ClipboardData.b("୬\u0e6eᵰr\u1074", num)))
					{
						num2 = 1;
						continue;
					}
					goto IL_0086;
				case 4:
					goto IL_0086;
				case 5:
					if (!(text == ClipboardData.b("嵬", num)))
					{
						goto IL_0072;
					}
					goto IL_0086;
				case 6:
					goto IL_0127;
				case 7:
					if (text == ClipboardData.b("ɬ८ᝰ", num))
					{
						num2 = 4;
						continue;
					}
					A_1.Word6Legacy = true;
					num2 = 6;
					continue;
				}
				break;
				IL_0072:
				num2 = 0;
				continue;
				IL_0086:
				A_1.Word6Legacy = false;
				num2 = 2;
			}
		}
		IL_0098:
		IL_0127:
		if (true)
		{
		}
		text = A_0.GetAttribute(ClipboardData.b("Ŭ੮ᙰቲᙴ\u0e76⩸\u0b7aᱼ᱾\ue480", num), ClipboardData.b("լ\u1b6eհͲ佴塶噸ࡺṼ\u177e\ue480\uee82\ue484\uf486ꞈ\ue48aﶌ\uea8eﾐ\ueb92\uf894ﮖﾘ\uf49a\uef9c\uf29e삠힢횤覦욨\ud9aa쪬肮우\udcb2잴펶즸즺튼\udcbe꓀냂뛄껆ꟈ곊ꃌꏎﻐ\ue1d2\ue5d4\ue7d6\uefd8\uf4da냜뻞裠跢", num));
		A_1.LegacySpace = (int)float.Parse(text, NumberStyles.Number);
		text = A_0.GetAttribute(ClipboardData.b("Ŭ੮ᙰቲᙴ\u0e76へᕺ\u197c\u1a7e\uef80\uf782", num), ClipboardData.b("լ\u1b6eհͲ佴塶噸ࡺṼ\u177e\ue480\uee82\ue484\uf486ꞈ\ue48aﶌ\uea8eﾐ\ueb92\uf894ﮖﾘ\uf49a\uef9c\uf29e삠힢횤覦욨\ud9aa쪬肮우\udcb2잴펶즸즺튼\udcbe꓀냂뛄껆ꟈ곊ꃌꏎﻐ\ue1d2\ue5d4\ue7d6\uefd8\uf4da냜뻞裠跢", num));
		A_1.LegacyIndent = (int)float.Parse(text, NumberStyles.Number);
	}

	// Token: 0x06001F54 RID: 8020 RVA: 0x0020AC08 File Offset: 0x00209C08
	private FollowCharacterType \u1712(string A_0)
	{
		int num = 9;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!(A_0 == ClipboardData.b("ᱮŰቲᙴቶ", num)))
				{
					num2 = 4;
					continue;
				}
				return FollowCharacterType.Space;
			case 2:
				if (!(A_0 == ClipboardData.b("\u1b6eၰᅲ", num)))
				{
					num2 = 3;
					continue;
				}
				return FollowCharacterType.Tab;
			case 3:
				num2 = 0;
				continue;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0045;
				default:
					if (false)
					{
					}
					num2 = 6;
					continue;
				}
				break;
			case 5:
				num2 = 2;
				continue;
			case 6:
				goto IL_0075;
			}
			goto IL_0035;
			IL_0045:
			num2 = 5;
			continue;
			IL_0035:
			if (true)
			{
			}
			if (A_0 != null)
			{
				goto IL_0045;
			}
			return FollowCharacterType.Nothing;
		}
		return FollowCharacterType.Tab;
		IL_0075:
		return FollowCharacterType.Nothing;
	}

	// Token: 0x06001F55 RID: 8021 RVA: 0x0020ACF8 File Offset: 0x00209CF8
	private ListNumberAlignment ᜑ(string A_0)
	{
		int num = 13;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_0075;
			case 2:
				if (true)
				{
				}
				num2 = 6;
				continue;
			case 3:
				num2 = 4;
				continue;
			case 4:
				if (!(A_0 == ClipboardData.b("Ųᱴၶᅸ\u0f7a", num)))
				{
					num2 = 5;
					continue;
				}
				return ListNumberAlignment.Right;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003D;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			case 6:
				if (!(A_0 == ClipboardData.b("\u1072\u1074\u1976൸Ṻ\u0f7c", num)))
				{
					num2 = 3;
					continue;
				}
				return ListNumberAlignment.Center;
			}
			goto IL_0035;
			IL_003D:
			num2 = 2;
			continue;
			IL_0035:
			if (A_0 != null)
			{
				goto IL_003D;
			}
			return ListNumberAlignment.Left;
		}
		return ListNumberAlignment.Center;
		IL_0075:
		return ListNumberAlignment.Left;
	}

	// Token: 0x06001F56 RID: 8022 RVA: 0x0020ADE8 File Offset: 0x00209DE8
	private void ᜀ(ListLevel A_0, string A_1)
	{
		int num = 6;
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			int num2 = 4;
			for (;;)
			{
				IL_002A:
				int num3;
				switch (num2)
				{
				case 0:
					return;
				case 1:
					if (num3 != -1)
					{
						num2 = 2;
						continue;
					}
					return;
				case 2:
				{
					A_0.NumberPrefix = A_1.Substring(0, num3);
					A_0.NumberPrefix = this.ᜐ(A_0.NumberPrefix);
					int num4 = num3 + 2;
					A_0.NumberSufix = A_1.Substring(num4, A_1.Length - num4);
					num2 = 0;
					continue;
				}
				case 3:
					goto IL_0074;
				}
				while (A_0.PatternType == ListPatternType.Bullet)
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
						num2 = 3;
						goto IL_002A;
					}
				}
				int num5 = A_0.LevelNumber + 1;
				string text = ClipboardData.b("䥫", num) + num5.ToString();
				num3 = A_1.IndexOf(text);
				num2 = 1;
			}
			IL_0074:
			A_0.BulletCharacter = A_1;
			return;
		}
		}
	}

	// Token: 0x06001F57 RID: 8023 RVA: 0x0020AF14 File Offset: 0x00209F14
	private string ᜐ(string A_0)
	{
		int num = 0;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 2;
				continue;
			case 1:
				goto IL_0079;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (A_0 == string.Empty)
					{
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					goto IL_0085;
				}
				break;
			}
			if (A_0 == null)
			{
				break;
			}
			num2 = 0;
		}
		return A_0;
		IL_0079:
		return A_0;
		IL_0085:
		string text = A_0.Replace(ClipboardData.b("䍥奧", num), ClipboardData.b("晥", num));
		text = text.Replace(ClipboardData.b("䍥婧", num), ClipboardData.b("来", num));
		text = text.Replace(ClipboardData.b("䍥孧", num), ClipboardData.b("摥", num));
		text = text.Replace(ClipboardData.b("䍥屧", num), ClipboardData.b("敥", num));
		text = text.Replace(ClipboardData.b("䍥嵧", num), ClipboardData.b("扥", num));
		text = text.Replace(ClipboardData.b("䍥幧", num), ClipboardData.b("捥", num));
		text = text.Replace(ClipboardData.b("䍥彧", num), ClipboardData.b("恥", num));
		text = text.Replace(ClipboardData.b("䍥偧", num), ClipboardData.b("慥", num));
		return text.Replace(ClipboardData.b("䍥內", num), ClipboardData.b("湥", num));
	}

	// Token: 0x06001F58 RID: 8024 RVA: 0x0020B0E4 File Offset: 0x0020A0E4
	private ListPatternType ᜏ(string A_0)
	{
		int num = 3;
		int num2 = 9;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				int num3;
				if (spr᧓.ᝥ.TryGetValue(A_0, out num3))
				{
					num2 = 3;
					continue;
				}
				return ListPatternType.Bullet;
			}
			case 1:
				num2 = 2;
				continue;
			case 2:
				if (spr᧓.ᝥ == null)
				{
					num2 = 4;
					continue;
				}
				goto IL_0239;
			case 3:
				num2 = 5;
				continue;
			case 4:
				spr᧓.ᝥ = new Dictionary<string, int>(12)
				{
					{
						ClipboardData.b("ݨѪ\u036c੮", num),
						0
					},
					{
						ClipboardData.b("൨\u0e6a\u0e6cٮᱰቲᥴ", num),
						1
					},
					{
						ClipboardData.b("ᱨ᭪ᵬ੮Ͱⅲ\u1a74\u1a76ᡸᕺ", num),
						2
					},
					{
						ClipboardData.b("ըѪ\u1a6c੮Ͱⅲ\u1a74\u1a76ᡸᕺ", num),
						3
					},
					{
						ClipboardData.b("ᱨ᭪ᵬ੮Ͱ㽲\u1074Ͷ൸Ṻ\u0f7c", num),
						4
					},
					{
						ClipboardData.b("ըѪ\u1a6c੮Ͱ㽲\u1074Ͷ൸Ṻ\u0f7c", num),
						5
					},
					{
						ClipboardData.b("٨ᥪ६ٮὰቲᥴ", num),
						6
					},
					{
						ClipboardData.b("٨ᥪ६ٮὰቲᥴ⍶ᱸͺॼ", num),
						7
					},
					{
						ClipboardData.b("൨\u0e6a\u0e6cٮᱰቲᥴ\u2d76ᱸॺቼ", num),
						8
					},
					{
						ClipboardData.b("੨੪Ὤ୮ᡰᵲᑴ᭶\u2d78Ṻռ\u0b7e", num),
						9
					},
					{
						ClipboardData.b("ࡨɪᡬ੮Ṱ㕲t᭶ᕸⱺᑼ᭾\uf580\ueb82", num),
						10
					},
					{
						ClipboardData.b("᭨ṪṬᱮᡰቲ᭴㭶ᙸ౺\u187cൾ", num),
						11
					}
				};
				num2 = 6;
				continue;
			case 5:
			{
				int num3;
				switch (num3)
				{
				case 0:
					return ListPatternType.None;
				case 1:
					return ListPatternType.Arabic;
				case 2:
					return ListPatternType.UpRoman;
				case 3:
					return ListPatternType.LowRoman;
				case 4:
					return ListPatternType.UpLetter;
				case 5:
					return ListPatternType.LowLetter;
				case 6:
					return ListPatternType.Ordinal;
				case 7:
					return ListPatternType.OrdinalText;
				case 8:
					goto IL_01FE;
				case 9:
					return ListPatternType.Number;
				case 10:
					return ListPatternType.FarEast;
				case 11:
					return ListPatternType.Special;
				default:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01FE;
					}
					if (false)
					{
					}
					num2 = 8;
					continue;
				}
				break;
			}
			case 6:
				goto IL_0239;
			case 7:
				goto IL_01FC;
			case 8:
				num2 = 7;
				continue;
			}
			if (A_0 != null)
			{
				num2 = 1;
				continue;
			}
			return ListPatternType.Bullet;
			IL_0239:
			num2 = 0;
		}
		return ListPatternType.Ordinal;
		IL_01FC:
		return ListPatternType.Bullet;
		IL_01FE:
		if (true)
		{
		}
		return ListPatternType.LeadingZero;
	}

	// Token: 0x06001F59 RID: 8025 RVA: 0x0020B360 File Offset: 0x0020A360
	private void ᜁ(ListStyle A_0)
	{
		if (true)
		{
		}
		A_0.ListType = ListType.Bulleted;
		IEnumerator enumerator = A_0.Levels.GetEnumerator();
		try
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00D2;
				case 2:
					goto IL_00C7;
				case 3:
					if (!enumerator.MoveNext())
					{
						num = 6;
						continue;
					}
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
						ListLevel listLevel = (ListLevel)enumerator.Current;
						num = 4;
						continue;
					}
					}
					break;
				case 4:
				{
					ListLevel listLevel;
					if (listLevel.PatternType != ListPatternType.Bullet)
					{
						num = 5;
						continue;
					}
					break;
				}
				case 5:
					A_0.ListType = ListType.Numbered;
					num = 2;
					continue;
				case 6:
					goto IL_00C7;
				}
				IL_0099:
				num = 3;
				continue;
				goto IL_0099;
				IL_00C7:
				num = 0;
			}
			IL_00D2:;
		}
		finally
		{
			for (;;)
			{
				IDisposable disposable = enumerator as IDisposable;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0112;
					case 1:
						disposable.Dispose();
						num = 0;
						continue;
					case 2:
						if (disposable != null)
						{
							num = 1;
							continue;
						}
						goto IL_0114;
					}
					break;
				}
			}
			IL_0112:
			IL_0114:;
		}
	}

	// Token: 0x06001F5A RID: 8026 RVA: 0x0020B494 File Offset: 0x0020A494
	private void ᜀ(ListStyle A_0)
	{
		int num = 1;
		if (A_0.ListType == ListType.Numbered)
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
			A_0.Name = ClipboardData.b("⥦ᱨ٪ཬ੮Ͱᙲᅴ⡶", num) + Guid.NewGuid().ToString();
			return;
		}
		A_0.Name = ClipboardData.b("╦ᱨݪŬ੮հᙲᅴ⡶", num) + Guid.NewGuid().ToString();
	}

	// Token: 0x06001F5B RID: 8027 RVA: 0x0020B53C File Offset: 0x0020A53C
	private void ᜎ(XmlReader A_0)
	{
		int num = 12;
		switch (0)
		{
		default:
			for (;;)
			{
				string attribute = A_0.GetAttribute(ClipboardData.b("ᱱų᭵⡷፹ύ㱽\uf57f\uee81\ue883\ue385ﲇ쎉\ue88b", num), ClipboardData.b("\u1a71sɵࡷ䁹卻兽\uf37f\ue181\uec83\ue385\ue587\ueb89ﾋꂍﾏ\ue291\uf193\uf895\ue097\uf799\uf09b\uf89d쾟킡즣장\udca7\ud9a9芫솭슯햱鮳솵ힷ좹\ud8bb캽늿귁ꟃꏅ믇막ꗋꃍ럏뿑룓崙\uead7\uead9\uecdb\ue8dd쿟迡藣迥蛧", num));
				bool flag = A_0.ReadToFollowing(ClipboardData.b("űᱳ\u1775ࡷό", num), ClipboardData.b("ݱٳᡵ䉷ॹύᙽ\ue57f\uef81\ue583\uf585ꖇ\ue789\ue58b\ued8d\ue28f\ufd91\ue793秊ﺗ\uee99놛ﶝ쾟쾡麣킥얧용", num));
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						string text = this.ᜌ(A_0);
						num2 = 8;
						continue;
					}
					case 1:
					{
						DocPicture docPicture;
						if (docPicture.Image == null)
						{
							num2 = 9;
							continue;
						}
						this.\u1719().Add(attribute, docPicture);
						num2 = 4;
						continue;
					}
					case 2:
						if (flag)
						{
							num2 = 0;
							continue;
						}
						goto IL_015A;
					case 3:
						if (A_0.LocalName != ClipboardData.b("ᱱų᭵⡷፹ύ㱽\uf57f\uee81\ue883\ue385ﲇ", num))
						{
							num2 = 12;
							continue;
						}
						return;
					case 4:
						goto IL_015A;
					case 5:
					{
						if (true)
						{
						}
						string text2 = this.ᜍ(A_0);
						num2 = 13;
						continue;
					}
					case 6:
						goto IL_0204;
					case 7:
					{
						string text2;
						if (text2.Length == 0)
						{
							num2 = 16;
							continue;
						}
						DocPicture docPicture = new DocPicture(this.ᜄ);
						this.ᜀ(docPicture, text2, false, true);
						string text;
						this.ᜀ(docPicture, text);
						num2 = 10;
						continue;
					}
					case 8:
						if (!A_0.IsEmptyElement)
						{
							num2 = 18;
							continue;
						}
						goto IL_015A;
					case 9:
						return;
					case 10:
						if (!(attribute == string.Empty))
						{
							num2 = 14;
							continue;
						}
						return;
					case 11:
						if (A_0.EOF)
						{
							num2 = 6;
							continue;
						}
						A_0.Read();
						num2 = 19;
						continue;
					case 12:
						num2 = 11;
						continue;
					case 13:
					{
						string text2;
						if (text2 != null)
						{
							num2 = 15;
							continue;
						}
						return;
					}
					case 14:
						num2 = 1;
						continue;
					case 15:
						num2 = 7;
						continue;
					case 16:
						goto IL_02C2;
					case 17:
					{
						bool flag2;
						if (!flag2)
						{
							goto IL_015A;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_024D;
						default:
							if (false)
							{
							}
							num2 = 5;
							continue;
						}
						break;
					}
					case 18:
					{
						bool flag2 = A_0.ReadToFollowing(ClipboardData.b("\u1b71ᥳ\u1775ίό\u187bώ\uf47f\ue381", num));
						num2 = 17;
						continue;
					}
					case 19:
						goto IL_024D;
					}
					break;
					IL_015A:
					num2 = 3;
					continue;
					IL_024D:
					goto IL_015A;
				}
			}
			return;
			IL_0204:
			return;
			IL_02C2:
			return;
		}
	}

	// Token: 0x06001F5C RID: 8028 RVA: 0x0020B810 File Offset: 0x0020A810
	private void ᜀ(DocPicture A_0, string A_1)
	{
		int num = 18;
		switch (0)
		{
		default:
			for (;;)
			{
				A_1 = A_1.Replace(ClipboardData.b("ࡷ\u0e79", num), string.Empty);
				string[] array = A_1.Split(new char[] { ';' });
				int num2 = 0;
				int num3 = array.Length;
				int num4 = 9;
				for (;;)
				{
					switch (num4)
					{
					case 0:
					{
						string text;
						if (text.StartsWith(ClipboardData.b("\u0f77፹\u187b\u0a7d\ue87f뢁", num)))
						{
							num4 = 3;
							continue;
						}
						num4 = 5;
						continue;
					}
					case 1:
						goto IL_008B;
					case 2:
						goto IL_0101;
					case 3:
					{
						string text = text.Replace(ClipboardData.b("\u0f77፹\u187b\u0a7d\ue87f뢁", num), string.Empty);
						A_0.Width = this.ᜎ(text);
						goto IL_0165;
					}
					case 4:
						if (num2 < num3)
						{
							string text = array[num2];
							num4 = 0;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0165;
						default:
							if (false)
							{
							}
							num4 = 8;
							continue;
						}
						break;
					case 5:
					{
						string text;
						if (text.StartsWith(ClipboardData.b("ၷόᕻ\u197d\ue87f\uf681뺃", num)))
						{
							num4 = 7;
							continue;
						}
						goto IL_008B;
					}
					case 6:
						goto IL_008B;
					case 7:
					{
						string text = text.Replace(ClipboardData.b("ၷόᕻ\u197d\ue87f\uf681뺃", num), string.Empty);
						A_0.Height = this.ᜎ(text);
						num4 = 1;
						continue;
					}
					case 8:
						return;
					case 9:
						goto IL_0101;
					}
					break;
					IL_008B:
					num2++;
					num4 = 2;
					continue;
					IL_0101:
					num4 = 4;
					continue;
					IL_0165:
					if (true)
					{
					}
					num4 = 6;
				}
			}
			return;
		}
	}

	// Token: 0x06001F5D RID: 8029 RVA: 0x0020B9E0 File Offset: 0x0020A9E0
	private float ᜎ(string A_0)
	{
		int num = 2;
		if (A_0.EndsWith(ClipboardData.b("ŧѩ", num)))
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
				break;
			}
			if (true)
			{
			}
			int num2 = int.Parse(A_0.Replace(ClipboardData.b("ŧѩ", num), string.Empty));
			return (float)spr\u1C39.ᜁ().ᜀ((double)num2, PrintUnits.Inch, PrintUnits.Point);
		}
		A_0 = A_0.Replace(ClipboardData.b("ᡧṩ", num), string.Empty);
		return this.ᜄ(A_0);
	}

	// Token: 0x06001F5E RID: 8030 RVA: 0x0020BA90 File Offset: 0x0020AA90
	private string ᜍ(XmlReader A_0)
	{
		int num = 10;
		if (A_0.LocalName != ClipboardData.b("\u196fάᕳᅵᵷṹᵻ\u0a7d\ue17f", num))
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
			throw new XmlException(ClipboardData.b("\u196fάᕳᅵᵷṹᵻ\u0a7d\ue17fꊁ\ua983ꚅ慎\uef89\ue08b\uef8d\ue48fﮑﮓ\uf895\ueb97\uf299\uf59b\uee9d肟쮡삣蚥잧첩貫\uddad\ud8af펱쒳펵", num));
		}
		return A_0.GetAttribute(ClipboardData.b("\u196fᙱ", num), ClipboardData.b("ᡯٱsٵ䉷啹卻ൽ\ue37f\uea81\ue183\ueb85\ue987黎ꊋ\ue18d\ue08f\uf791望\uee95\uf597\uf699瀞\uf19d튟쾡얣튥\udba7蒩쎫\udcad\ud7af鶱\udbb3킵\udeb7펹\udfbb\udbbd蒿귁ꟃ독ꗇ꿉ꋋ뫍ￏ\ue0d1\ue4d3\ue6d5\ueed7\uf5d9껛믝賟菡郣迥蟧蓩鿫蛭駯英蟳", num));
	}

	// Token: 0x06001F5F RID: 8031 RVA: 0x0020BB2C File Offset: 0x0020AB2C
	private string ᜌ(XmlReader A_0)
	{
		int num = 17;
		if (A_0.LocalName != ClipboardData.b("Ѷᅸ\u1a7aർ\u1a7e", num))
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
				break;
			}
			throw new XmlException(ClipboardData.b("Ѷᅸ\u1a7aർ\u1a7eꆀ꺂ꖄ힆\ue088\ue88a歷搜\ue390\uf692떔\uf596\uec98\uf79a\uf19c爵햠", num));
		}
		return A_0.GetAttribute(ClipboardData.b("Ѷ൸ɺᅼ\u1a7e", num));
	}

	// Token: 0x06001F60 RID: 8032 RVA: 0x0020BBB8 File Offset: 0x0020ABB8
	private void ᜋ(XmlReader A_0)
	{
		int num = 2;
		int num2 = 22;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				string localName;
				if (!(localName == ClipboardData.b("᭧ṩᕫɭᕯ", num)))
				{
					num2 = 26;
					continue;
				}
				bool flag = this.ᜊ(A_0);
				num2 = 3;
				continue;
			}
			case 1:
				goto IL_01F8;
			case 2:
				goto IL_01EB;
			case 3:
				goto IL_00C9;
			case 4:
				goto IL_02D5;
			case 5:
			{
				string localName;
				if (!(localName == ClipboardData.b("ѧ୩ᡫ୭ṯٱ❳ɵŷᙹ\u197bൽ", num)))
				{
					num2 = 27;
					continue;
				}
				this.ᜉ(A_0);
				bool flag = true;
				num2 = 30;
				continue;
			}
			case 6:
			{
				string localName;
				if (!(localName == ClipboardData.b("౧թཫ⩭ᕯᑱᕳ\u0375ᑷ\u0e79\u0f7b", num)))
				{
					num2 = 25;
					continue;
				}
				this.ᜈ(A_0);
				num2 = 13;
				continue;
			}
			case 7:
				A_0.Read();
				num2 = 31;
				continue;
			case 8:
				if (A_0.NodeType != XmlNodeType.Element)
				{
					A_0.Skip();
					num2 = 1;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00C9;
				default:
					if (false)
					{
					}
					num2 = 19;
					continue;
				}
				break;
			case 9:
			{
				if (A_0.IsEmptyElement)
				{
					num2 = 2;
					continue;
				}
				bool flag = false;
				A_0.Read();
				this.ᜀ(A_0);
				num2 = 16;
				continue;
			}
			case 10:
				num2 = 28;
				continue;
			case 11:
				goto IL_0243;
			case 12:
				num2 = 6;
				continue;
			case 13:
				goto IL_039D;
			case 14:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 32;
					continue;
				}
				A_0.Read();
				num2 = 18;
				continue;
			case 15:
			{
				bool flag;
				if (!flag)
				{
					num2 = 7;
					continue;
				}
				goto IL_01F8;
			}
			case 16:
				goto IL_0174;
			case 17:
				goto IL_00B1;
			case 18:
				goto IL_0134;
			case 19:
				num2 = 20;
				continue;
			case 20:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 12;
					continue;
				}
				goto IL_039D;
			}
			case 21:
				goto IL_039D;
			case 23:
				goto IL_0174;
			case 24:
				if (A_0.NodeType != XmlNodeType.EndElement)
				{
					num2 = 10;
					continue;
				}
				goto IL_03C8;
			case 25:
				num2 = 5;
				continue;
			case 26:
				num2 = 21;
				continue;
			case 27:
				num2 = 0;
				continue;
			case 28:
			{
				if (!(A_0.LocalName != ClipboardData.b("᭧ṩᕫɭᕯű", num)))
				{
					num2 = 11;
					continue;
				}
				bool flag = false;
				num2 = 8;
				continue;
			}
			case 29:
				if (A_0.LocalName != ClipboardData.b("᭧ṩᕫɭᕯű", num))
				{
					num2 = 4;
					continue;
				}
				num2 = 9;
				continue;
			case 30:
				goto IL_039D;
			case 31:
				goto IL_01F8;
			case 32:
				num2 = 29;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 17;
				continue;
			}
			IL_0134:
			num2 = 14;
			continue;
			IL_0174:
			num2 = 24;
			continue;
			IL_01F8:
			this.ᜀ(A_0);
			num2 = 23;
			continue;
			IL_039D:
			num2 = 15;
			continue;
			IL_00C9:
			goto IL_039D;
		}
		IL_00B1:
		throw new ArgumentNullException(ClipboardData.b("\u1a67ཀྵ൫੭ᕯq", num));
		IL_01EB:
		if (true)
		{
		}
		return;
		IL_0243:
		goto IL_03C8;
		IL_02D5:
		throw new XmlException(ClipboardData.b("㵧ѩ५᙭o\u1771\u1773ɵᵷṹ屻ٽ\ued7f\uee81ꒃ\uf285\ue987\ued89겋", num) + A_0.LocalName);
		IL_03C8:
		this.ᜂ();
		this.ᜀ();
		this.ᜁ();
	}

	// Token: 0x06001F61 RID: 8033 RVA: 0x0020BFA0 File Offset: 0x0020AFA0
	private void ᜂ()
	{
		int num = 0;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			}
			if (false)
			{
			}
			if (true)
			{
			}
			Dictionary<string, string>.KeyCollection.Enumerator enumerator;
			switch (num)
			{
			case 1:
				try
				{
					num = 7;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							Style style;
							if (style != null)
							{
								num = 4;
								continue;
							}
							break;
						}
						case 1:
						{
							Style style;
							string text;
							style.ApplyBaseStyle(this.ᜈ()[this.ᜍ[text]]);
							num = 6;
							continue;
						}
						case 2:
						{
							string text;
							if (this.ᜈ().ContainsKey(this.ᜍ[text]))
							{
								num = 1;
								continue;
							}
							break;
						}
						case 3:
							num = 8;
							continue;
						case 4:
							num = 2;
							continue;
						case 5:
						{
							if (!enumerator.MoveNext())
							{
								num = 3;
								continue;
							}
							string text = enumerator.Current;
							Style style = this.ᜄ.Styles.FindByName(text);
							num = 0;
							continue;
						}
						case 8:
							goto IL_0148;
						}
						IL_00C7:
						num = 5;
						continue;
						goto IL_00C7;
					}
					IL_0148:
					return;
				}
				finally
				{
					((IDisposable)enumerator).Dispose();
				}
				goto IL_0158;
			case 2:
				return;
			}
			if (this.ᜍ == null)
			{
				num = 2;
				continue;
			}
			IL_0158:
			enumerator = this.ᜍ.Keys.GetEnumerator();
			num = 1;
		}
	}

	// Token: 0x06001F62 RID: 8034 RVA: 0x0020C138 File Offset: 0x0020B138
	private void ᜁ()
	{
		switch (0)
		{
		default:
		{
			IEnumerator enumerator = this.ᜄ.Styles.GetEnumerator();
			try
			{
				int num = 7;
				for (;;)
				{
					IStyle style;
					string text;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						switch (num)
						{
						case 0:
							num = 5;
							continue;
						case 1:
						{
							ListStyle currentListStyle;
							if (currentListStyle != null)
							{
								num = 12;
								continue;
							}
							break;
						}
						case 2:
						{
							ListStyle currentListStyle;
							if (currentListStyle.BaseListStyleName != null)
							{
								num = 11;
								continue;
							}
							break;
						}
						case 3:
						{
							ListStyle currentListStyle;
							if (this.ᜎ().ContainsKey(currentListStyle.BaseListStyleName))
							{
								num = 8;
								continue;
							}
							break;
						}
						case 4:
						{
							ListStyle currentListStyle = (style as ParagraphStyle).ListFormat.CurrentListStyle;
							num = 1;
							continue;
						}
						case 5:
							goto IL_01EB;
						case 6:
							if (style is ParagraphStyle)
							{
								num = 4;
								continue;
							}
							break;
						case 8:
						{
							ListStyle currentListStyle;
							text = this.ᜎ()[currentListStyle.BaseListStyleName];
							num = 10;
							continue;
						}
						case 10:
							if (this.ᜎ().ContainsKey(text))
							{
								num = 13;
								continue;
							}
							break;
						case 11:
							num = 3;
							continue;
						case 12:
							num = 2;
							continue;
						case 13:
							goto IL_00CC;
						case 14:
							if (!enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							style = (IStyle)enumerator.Current;
							num = 6;
							continue;
						}
						IL_0167:
						num = 14;
						continue;
						goto IL_0167;
					}
					IL_00CC:
					string text2 = this.ᜎ()[text];
					(style as ParagraphStyle).ListFormat.ApplyStyle(text2);
					num = 9;
				}
				IL_01EB:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_023B;
						case 1:
							if (disposable != null)
							{
								if (true)
								{
								}
								num = 2;
								continue;
							}
							goto IL_023D;
						case 2:
							disposable.Dispose();
							num = 0;
							continue;
						}
						break;
					}
				}
				IL_023B:
				IL_023D:;
			}
			return;
		}
		}
	}

	// Token: 0x06001F63 RID: 8035 RVA: 0x0020C3A0 File Offset: 0x0020B3A0
	private void ᜀ()
	{
		switch (0)
		{
		default:
		{
			int num = 2;
			for (;;)
			{
				Dictionary<string, string>.KeyCollection.Enumerator enumerator;
				switch (num)
				{
				case 0:
					return;
				case 1:
					IL_015B:
					try
					{
						num = 5;
						for (;;)
						{
							switch (num)
							{
							case 0:
							{
								Style style;
								string text;
								style.LinkStyle = this.ᜈ()[text];
								num = 3;
								continue;
							}
							case 1:
								num = 6;
								continue;
							case 2:
							{
								string text;
								if (this.ᜈ().ContainsKey(text))
								{
									num = 0;
									continue;
								}
								break;
							}
							case 4:
							{
								if (!enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								string text2 = enumerator.Current;
								Style style = this.ᜄ.Styles.FindByName(text2);
								string text = this.ᜌ[text2];
								num = 2;
								continue;
							}
							case 6:
								goto IL_0112;
							}
							IL_00C6:
							num = 4;
							continue;
							goto IL_00C6;
						}
						IL_0112:
						return;
					}
					finally
					{
						((IDisposable)enumerator).Dispose();
					}
					goto IL_0122;
				}
				if (this.ᜌ == null)
				{
					if (true)
					{
					}
					num = 0;
					continue;
				}
				IL_0122:
				enumerator = this.ᜌ.Keys.GetEnumerator();
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_015B;
				default:
					if (false)
					{
					}
					num = 1;
					break;
				}
			}
			return;
		}
		}
	}

	// Token: 0x06001F64 RID: 8036 RVA: 0x0020C528 File Offset: 0x0020B528
	private bool ᜊ(XmlReader A_0)
	{
		int num = 8;
		int num2 = 2;
		Style style;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_01C1;
			case 1:
				goto IL_0064;
			case 3:
				if (A_0.LocalName != ClipboardData.b("ᵭѯୱᡳ፵", num))
				{
					num2 = 7;
					continue;
				}
				num2 = 12;
				continue;
			case 4:
			{
				string attribute;
				style.IsCustom = XmlConvert.ToBoolean(attribute);
				num2 = 0;
				continue;
			}
			case 5:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 15;
					continue;
				}
				A_0.Read();
				num2 = 13;
				continue;
			case 6:
				goto IL_00BD;
			case 7:
				goto IL_021A;
			case 8:
			{
				string attribute;
				if (attribute != null)
				{
					num2 = 4;
					continue;
				}
				goto IL_027F;
			}
			case 9:
				return false;
			case 10:
			{
				if (!A_0.HasAttributes)
				{
					num2 = 11;
					continue;
				}
				string text = A_0.GetAttribute(ClipboardData.b("\u1a6d९ɱᅳ", num), ClipboardData.b("٭ѯٱѳ䱵坷啹\u0f7bᵽ\ue87f\ue781\ue983\ue785ﮇꒉ\ue38bﺍ\uf58fﲑ\uec93ﮕ\uf497ﲙ\uf39b\uec9d춟쎡킣향蚧얩\udeab즭龯얱\udbb3쒵\udcb7쪹캻톽ꎿꟁ럃뗅ꇇ\ua4c9ꯋꏍ볏\ufdd1\ue6d3\ue6d5\ue8d7\uecd9\uf3db돝臟诡諣", num)).ToLower();
				goto IL_0091;
			}
			case 11:
				goto IL_0247;
			case 12:
				if (A_0.IsEmptyElement)
				{
					num2 = 9;
					continue;
				}
				num2 = 10;
				continue;
			case 13:
				goto IL_00CE;
			case 14:
			{
				string text;
				if (text == ClipboardData.b("mկάᙳ፵\u0a77፹ቻ\u197d", num))
				{
					num2 = 6;
					continue;
				}
				style = this.ᜍ(text);
				style.Name = A_0.GetAttribute(ClipboardData.b("ᵭѯୱᡳ፵ㅷṹ", num), ClipboardData.b("٭ѯٱѳ䱵坷啹\u0f7bᵽ\ue87f\ue781\ue983\ue785ﮇꒉ\ue38bﺍ\uf58fﲑ\uec93ﮕ\uf497ﲙ\uf39b\uec9d춟쎡킣향蚧얩\udeab즭龯얱\udbb3쒵\udcb7쪹캻톽ꎿꟁ럃뗅ꇇ\ua4c9ꯋꏍ볏\ufdd1\ue6d3\ue6d5\ue8d7\uecd9\uf3db돝臟诡諣", num));
				string attribute = A_0.GetAttribute(ClipboardData.b("൭կűs\u1975ᕷ⥹ࡻݽ\uec7f\ue781", num), ClipboardData.b("٭ѯٱѳ䱵坷啹\u0f7bᵽ\ue87f\ue781\ue983\ue785ﮇꒉ\ue38bﺍ\uf58fﲑ\uec93ﮕ\uf497ﲙ\uf39b\uec9d춟쎡킣향蚧얩\udeab즭龯얱\udbb3쒵\udcb7쪹캻톽ꎿꟁ럃뗅ꇇ\ua4c9ꯋꏍ볏\ufdd1\ue6d3\ue6d5\ue8d7\uecd9\uf3db돝臟诡諣", num));
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0091;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num2 = 8;
					continue;
				}
				break;
			}
			case 15:
				num2 = 3;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			goto IL_00CE;
			IL_0091:
			num2 = 14;
			continue;
			IL_00CE:
			num2 = 5;
		}
		IL_0064:
		throw new ArgumentNullException(ClipboardData.b("ᱭᕯ፱\u1073፵\u0a77", num));
		IL_00BD:
		this.ᜢ(A_0);
		return true;
		IL_01C1:
		goto IL_027F;
		IL_021A:
		throw new XmlException(ClipboardData.b("㭭ṯ\u1771\u0c73ٵᵷ\u1979ࡻ᭽\ue47fꊁﲃ\ueb85\ue487ꪉ\uf88b\uef8d\uf78f늑", num) + A_0.LocalName);
		IL_0247:
		A_0.Read();
		return false;
		IL_027F:
		A_0.MoveToElement();
		this.ᜁ(A_0, style);
		this.ᜄ.Styles.Add(style);
		return false;
	}

	// Token: 0x06001F65 RID: 8037 RVA: 0x0020C7D8 File Offset: 0x0020B7D8
	private void ᜁ(XmlReader A_0, Style A_1)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			int num2 = 46;
			for (;;)
			{
				string text;
				switch (num2)
				{
				case 0:
				{
					bool flag;
					if (!flag)
					{
						num2 = 2;
						continue;
					}
					goto IL_02D2;
				}
				case 1:
					goto IL_06A5;
				case 2:
					A_0.Read();
					num2 = 20;
					continue;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0A00;
					default:
						if (false)
						{
						}
						num2 = 63;
						continue;
					}
					break;
				case 4:
					goto IL_01E4;
				case 5:
					spr᧓.ᝦ = new Dictionary<string, int>(13)
					{
						{
							ClipboardData.b("Ͱ⍲ݴ", num),
							0
						},
						{
							ClipboardData.b("Ű⍲ݴ", num),
							1
						},
						{
							ClipboardData.b("հᅲᥴ❶\u0b78", num),
							2
						},
						{
							ClipboardData.b("հŲ╴ն", num),
							3
						},
						{
							ClipboardData.b("հ\u1072╴ն", num),
							4
						},
						{
							ClipboardData.b("հᅲᥴ⑶൸ɺᅼ\u1a7e톀\uf182", num),
							5
						},
						{
							ClipboardData.b("ɰᙲᡴṶㅸቺ\u197c᭾\ue480\ued82", num),
							6
						},
						{
							ClipboardData.b("ѰᵲᵴṶᵸṺ⩼\u177e\ue480\ued82킄\uf486\uec88\uef8a", num),
							7
						},
						{
							ClipboardData.b("p㕲\u1a74նᑸ\u1a7aॼ", num),
							8
						},
						{
							ClipboardData.b("ᵰ\u1a72᭴ᱶ", num),
							9
						},
						{
							ClipboardData.b("ὰᙲ൴Ͷ", num),
							10
						},
						{
							ClipboardData.b("ὰቲᡴቶ", num),
							11
						},
						{
							ClipboardData.b("፰ቲٴቶᵸ㑺፼", num),
							12
						}
					};
					num2 = 26;
					continue;
				case 6:
					num2 = 11;
					continue;
				case 7:
				{
					string localName;
					int num3;
					if (spr᧓.ᝦ.TryGetValue(localName, out num3))
					{
						num2 = 62;
						continue;
					}
					goto IL_01E4;
				}
				case 8:
					goto IL_01E4;
				case 9:
					goto IL_0A00;
				case 10:
					num2 = 27;
					continue;
				case 11:
				{
					if (true)
					{
					}
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 17;
						continue;
					}
					goto IL_01E4;
				}
				case 12:
					num2 = 56;
					continue;
				case 13:
					if (!A_1.IsCustom)
					{
						num2 = 40;
						continue;
					}
					goto IL_0A6B;
				case 14:
					goto IL_039F;
				case 15:
					return;
				case 16:
					goto IL_01E4;
				case 17:
					num2 = 57;
					continue;
				case 18:
					goto IL_01E4;
				case 19:
					goto IL_01E4;
				case 20:
					goto IL_02D2;
				case 21:
					goto IL_01E4;
				case 22:
					goto IL_039F;
				case 23:
					goto IL_01E4;
				case 24:
					if (A_0.LocalName != ClipboardData.b("ɰݲ\u0c74᭶ᱸ", num))
					{
						num2 = 50;
						continue;
					}
					num2 = 64;
					continue;
				case 25:
					A_1.ᜍ();
					num2 = 33;
					continue;
				case 26:
					goto IL_036D;
				case 27:
					if (A_1 is ParagraphStyle)
					{
						num2 = 25;
						continue;
					}
					return;
				case 28:
					goto IL_0A6B;
				case 29:
					goto IL_01E4;
				case 30:
				{
					bool flag2;
					if (!flag2)
					{
						num2 = 3;
						continue;
					}
					return;
				}
				case 31:
					goto IL_01E4;
				case 32:
					goto IL_01E4;
				case 33:
					return;
				case 34:
					goto IL_09CB;
				case 35:
					goto IL_0163;
				case 36:
					num2 = 24;
					continue;
				case 37:
				{
					int num3;
					switch (num3)
					{
					case 0:
					{
						CharacterFormat characterFormat = this.ᜁ(A_1);
						this.ᜋ(A_0, characterFormat);
						num2 = 70;
						continue;
					}
					case 1:
					{
						ParagraphFormat paragraphFormat = this.ᜀ(A_1);
						this.ᜋ(A_0, paragraphFormat);
						num2 = 29;
						continue;
					}
					case 2:
						this.ᜁ(A_0, (A_1 as spr\u173A).ᜃ());
						num2 = 44;
						continue;
					case 3:
						this.ᜀ(A_0, (A_1 as spr\u173A).ᜈ());
						num2 = 41;
						continue;
					case 4:
						this.ᜁ(A_0, (A_1 as spr\u173A).ᜊ());
						num2 = 69;
						continue;
					case 5:
						this.ᜀ(A_0, A_1);
						num2 = 59;
						continue;
					case 6:
						A_1.IsSemiHidden = this.ᜂ(A_0);
						num2 = 8;
						continue;
					case 7:
						A_1.UnhideWhenUsed = this.ᜂ(A_0);
						num2 = 23;
						continue;
					case 8:
						A_1.IsPrimaryStyle = this.ᜂ(A_0);
						num2 = 18;
						continue;
					case 9:
					{
						string attribute = A_0.GetAttribute(ClipboardData.b("ݰቲᥴ", num), ClipboardData.b("ᥰݲŴݶ䍸呺剼౾\ue280\ueb82\ue084\uea86\ue888\uf88aꎌ\ue08e\ue190\uf692ﮔ\uef96\uf498\uf79aﮜ\uf09e펠캢쒤펦\udaa8薪슬\uddae횰鲲슴\ud8b6쮸\udfba춼춾껀ꃂꃄ듆뫈ꋊꏌ꣎볐뿒䀹\ue5d6\ue9d8\uebda\uebdc\uf0de賠苢賤触", num));
						num2 = 54;
						continue;
					}
					case 10:
					{
						string attribute2 = A_0.GetAttribute(ClipboardData.b("ݰቲᥴ", num), ClipboardData.b("ᥰݲŴݶ䍸呺剼౾\ue280\ueb82\ue084\uea86\ue888\uf88aꎌ\ue08e\ue190\uf692ﮔ\uef96\uf498\uf79aﮜ\uf09e펠캢쒤펦\udaa8薪슬\uddae횰鲲슴\ud8b6쮸\udfba춼춾껀ꃂꃄ듆뫈ꋊꏌ꣎볐뿒䀹\ue5d6\ue9d8\uebda\uebdc\uf0de賠苢賤触", num));
						A_1.NextStyle = attribute2;
						num2 = 31;
						continue;
					}
					case 11:
						text = A_0.GetAttribute(ClipboardData.b("ݰቲᥴ", num), ClipboardData.b("ᥰݲŴݶ䍸呺剼౾\ue280\ueb82\ue084\uea86\ue888\uf88aꎌ\ue08e\ue190\uf692ﮔ\uef96\uf498\uf79aﮜ\uf09e펠캢쒤펦\udaa8薪슬\uddae횰鲲슴\ud8b6쮸\udfba춼춾껀ꃂꃄ듆뫈ꋊꏌ꣎볐뿒䀹\ue5d6\ue9d8\uebda\uebdc\uf0de賠苢賤触", num));
						num2 = 13;
						continue;
					case 12:
					{
						string attribute3 = A_0.GetAttribute(ClipboardData.b("ݰቲᥴ", num), ClipboardData.b("ᥰݲŴݶ䍸呺剼౾\ue280\ueb82\ue084\uea86\ue888\uf88aꎌ\ue08e\ue190\uf692ﮔ\uef96\uf498\uf79aﮜ\uf09e펠캢쒤펦\udaa8薪슬\uddae횰鲲슴\ud8b6쮸\udfba춼춾껀ꃂꃄ듆뫈ꋊꏌ꣎볐뿒䀹\ue5d6\ue9d8\uebda\uebdc\uf0de賠苢賤触", num));
						bool flag2 = true;
						num2 = 42;
						continue;
					}
					default:
						num2 = 38;
						continue;
					}
					break;
				}
				case 38:
					num2 = 49;
					continue;
				case 39:
					if (A_0.NodeType != XmlNodeType.EndElement)
					{
						num2 = 12;
						continue;
					}
					goto IL_0789;
				case 40:
					num2 = 9;
					continue;
				case 41:
					goto IL_01E4;
				case 42:
				{
					string attribute3;
					if (!this.ᜈ().ContainsKey(attribute3))
					{
						num2 = 68;
						continue;
					}
					IStyle style = this.ᜄ.Styles.FindByName(this.ᜈ()[attribute3]);
					num2 = 71;
					continue;
				}
				case 43:
					this.ᜈ().Add(A_1.Name, text);
					num2 = 35;
					continue;
				case 44:
					goto IL_01E4;
				case 45:
					goto IL_01E4;
				case 47:
				{
					string attribute;
					A_1.LinkStyle = this.ᜈ()[attribute];
					num2 = 45;
					continue;
				}
				case 48:
					goto IL_02D2;
				case 49:
					goto IL_01E4;
				case 50:
					goto IL_07DF;
				case 51:
					text = A_1.BuiltinStyles[text.ToLower()];
					num2 = 28;
					continue;
				case 52:
					if (A_1 == null)
					{
						num2 = 1;
						continue;
					}
					goto IL_09CB;
				case 53:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 36;
						continue;
					}
					A_0.Read();
					num2 = 34;
					continue;
				case 54:
				{
					string attribute;
					if (this.ᜈ().ContainsKey(attribute))
					{
						num2 = 47;
						continue;
					}
					this.ᜇ().Add(A_1.Name, attribute);
					num2 = 21;
					continue;
				}
				case 55:
					if (!this.ᜈ().ContainsKey(A_1.Name))
					{
						num2 = 43;
						continue;
					}
					goto IL_0163;
				case 56:
				{
					if (!(A_0.LocalName != ClipboardData.b("ɰݲ\u0c74᭶ᱸ", num)))
					{
						num2 = 61;
						continue;
					}
					bool flag = false;
					num2 = 67;
					continue;
				}
				case 57:
					if (spr᧓.ᝦ == null)
					{
						num2 = 5;
						continue;
					}
					goto IL_036D;
				case 58:
					goto IL_015E;
				case 59:
					goto IL_01E4;
				case 60:
				{
					string attribute3;
					this.ᜉ().Add(A_1.Name, attribute3);
					num2 = 16;
					continue;
				}
				case 61:
					goto IL_0789;
				case 62:
					num2 = 37;
					continue;
				case 63:
					if (A_1.BaseStyle != null)
					{
						num2 = 10;
						continue;
					}
					return;
				case 64:
				{
					if (A_0.IsEmptyElement)
					{
						num2 = 15;
						continue;
					}
					bool flag = false;
					bool flag2 = false;
					A_0.Read();
					this.ᜀ(A_0);
					num2 = 14;
					continue;
				}
				case 65:
					if (!string.IsNullOrEmpty(A_1.Name))
					{
						num2 = 66;
						continue;
					}
					goto IL_0163;
				case 66:
					num2 = 55;
					continue;
				case 67:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 6;
						continue;
					}
					A_0.Read();
					num2 = 48;
					continue;
				case 68:
				{
					string attribute3;
					this.ᜉ().Add(A_1.Name, attribute3);
					num2 = 19;
					continue;
				}
				case 69:
					goto IL_01E4;
				case 70:
					goto IL_01E4;
				case 71:
				{
					IStyle style;
					if (style == null)
					{
						num2 = 60;
						continue;
					}
					string attribute3;
					A_1.ApplyBaseStyle(this.ᜈ()[attribute3]);
					num2 = 32;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 58;
					continue;
				}
				num2 = 52;
				continue;
				IL_0163:
				A_1.Name = text;
				num2 = 4;
				continue;
				IL_01E4:
				num2 = 0;
				continue;
				IL_02D2:
				this.ᜀ(A_0);
				num2 = 22;
				continue;
				IL_036D:
				num2 = 7;
				continue;
				IL_039F:
				num2 = 39;
				continue;
				IL_0789:
				num2 = 30;
				continue;
				IL_09CB:
				num2 = 53;
				continue;
				IL_0A00:
				if (A_1.BuiltinStyles.ContainsKey(text.ToLower()))
				{
					num2 = 51;
					continue;
				}
				IL_0A6B:
				num2 = 65;
			}
			IL_015E:
			throw new ArgumentNullException(ClipboardData.b("Ͱᙲᑴ፶ᱸॺ", num));
			IL_06A5:
			throw new ArgumentException(ClipboardData.b("ɰݲ\u0c74᭶ᱸ", num));
			IL_07DF:
			throw new XmlException(ClipboardData.b("⑰ᵲ\u1074\u0f76ॸṺṼ\u0b7e\ue480\ue782ꖄﾆ\ue488\ue78a권ﮎ\uf090\uf492떔", num) + A_0.LocalName);
		}
		}
	}

	// Token: 0x06001F66 RID: 8038 RVA: 0x0020D280 File Offset: 0x0020C280
	private Style ᜍ(string A_0)
	{
		int num = 4;
		Style style;
		for (;;)
		{
			style = null;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return style;
				case 1:
					return style;
				case 2:
					return style;
				case 3:
					if (A_0 != null)
					{
						if (true)
						{
						}
						num2 = 9;
						continue;
					}
					return style;
				case 4:
					if (!(A_0 == ClipboardData.b("\u1a69൫ᱭᅯᕱٳ\u1775ࡷቹ", num)))
					{
						num2 = 7;
						continue;
					}
					style = new ParagraphStyle(this.ᜄ);
					num2 = 2;
					continue;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return style;
					default:
						if (false)
						{
						}
						if (!(A_0 == ClipboardData.b("ṩ൫౭ᱯ\u1771", num)))
						{
							num2 = 6;
							continue;
						}
						style = new spr\u173A(this.ᜄ);
						num2 = 10;
						continue;
					}
					break;
				case 6:
					num2 = 1;
					continue;
				case 7:
					num2 = 5;
					continue;
				case 8:
					num2 = 4;
					continue;
				case 9:
					num2 = 11;
					continue;
				case 10:
					return style;
				case 11:
					if (!(A_0 == ClipboardData.b("३ѫ\u0f6dɯ፱\u1773ɵᵷࡹ", num)))
					{
						num2 = 8;
						continue;
					}
					style = new sprᯉ(this.ᜄ);
					num2 = 0;
					continue;
				}
				break;
			}
		}
		return style;
	}

	// Token: 0x06001F67 RID: 8039 RVA: 0x0020D40C File Offset: 0x0020C40C
	private void ᜉ(XmlReader A_0)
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
		this.ᜄ.LatentStyles2010 = this.ᜢ(A_0);
	}

	// Token: 0x06001F68 RID: 8040 RVA: 0x0020D45C File Offset: 0x0020C45C
	private void ᜈ(XmlReader A_0)
	{
		int num = 2;
		int num2 = 22;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				this.ᜋ(A_0, this.ᜄ.ᜬ);
				A_0.Read();
				num2 = 12;
				continue;
			case 1:
			{
				string localName;
				if (localName == ClipboardData.b("ᡧ㩩ṫ⩭ᕯᑱᕳ\u0375ᑷ\u0e79", num))
				{
					if (true)
					{
					}
					this.ᜄ.ᜬ = new ParagraphFormat(this.ᜄ);
					num2 = 6;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_02E7;
				default:
					if (false)
					{
					}
					num2 = 28;
					continue;
				}
				break;
			}
			case 2:
				A_0.Read();
				this.ᜀ(A_0);
				this.ᜄ.DefCharFormat = new CharacterFormat(this.ᜄ);
				this.ᜋ(A_0, this.ᜄ.DefCharFormat);
				A_0.Read();
				num2 = 18;
				continue;
			case 3:
				return;
			case 4:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 5;
					continue;
				}
				A_0.Read();
				num2 = 13;
				continue;
			case 5:
				num2 = 21;
				continue;
			case 6:
				if (!A_0.IsEmptyElement)
				{
					num2 = 7;
					continue;
				}
				goto IL_0146;
			case 7:
				A_0.Read();
				this.ᜀ(A_0);
				num2 = 19;
				continue;
			case 8:
				if (!(A_0.LocalName != ClipboardData.b("౧թཫ⩭ᕯᑱᕳ\u0375ᑷ\u0e79\u0f7b", num)))
				{
					num2 = 24;
					continue;
				}
				num2 = 4;
				continue;
			case 9:
			{
				string localName;
				if (!(localName == ClipboardData.b("\u1a67㩩ṫ⩭ᕯᑱᕳ\u0375ᑷ\u0e79", num)))
				{
					num2 = 17;
					continue;
				}
				num2 = 14;
				continue;
			}
			case 10:
				num2 = 16;
				continue;
			case 11:
				num2 = 9;
				continue;
			case 12:
				goto IL_0146;
			case 13:
				goto IL_019F;
			case 14:
				if (!A_0.IsEmptyElement)
				{
					num2 = 2;
					continue;
				}
				goto IL_0146;
			case 15:
				goto IL_0214;
			case 16:
				if (A_0.IsStartElement())
				{
					num2 = 0;
					continue;
				}
				goto IL_0146;
			case 17:
				goto IL_02E7;
			case 18:
				goto IL_0146;
			case 19:
				if (A_0.LocalName == ClipboardData.b("ᡧ㩩ṫ", num))
				{
					num2 = 10;
					continue;
				}
				goto IL_0146;
			case 20:
				goto IL_00B6;
			case 21:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 11;
					continue;
				}
				goto IL_0146;
			}
			case 23:
				goto IL_019F;
			case 24:
				return;
			case 25:
				goto IL_0214;
			case 26:
				if (A_0.IsEmptyElement)
				{
					num2 = 3;
					continue;
				}
				A_0.Read();
				this.ᜀ(A_0);
				num2 = 15;
				continue;
			case 27:
				goto IL_0146;
			case 28:
				num2 = 27;
				continue;
			}
			if (A_0.LocalName != ClipboardData.b("౧թཫ⩭ᕯᑱᕳ\u0375ᑷ\u0e79\u0f7b", num))
			{
				num2 = 20;
				continue;
			}
			num2 = 26;
			continue;
			IL_0146:
			A_0.Read();
			num2 = 23;
			continue;
			IL_019F:
			this.ᜀ(A_0);
			num2 = 25;
			continue;
			IL_0214:
			num2 = 8;
			continue;
			IL_02E7:
			num2 = 1;
		}
		IL_00B6:
		throw new XmlException(ClipboardData.b("౧թཫ⩭ᕯᑱᕳ\u0375ᑷ\u0e79\u0f7b", num));
	}

	// Token: 0x06001F69 RID: 8041 RVA: 0x0020D818 File Offset: 0x0020C818
	private CharacterFormat ᜁ(Style A_0)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (true)
				{
				}
				num = 2;
				continue;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0029;
				default:
					goto IL_008C;
				}
				break;
			case 2:
				if (A_0.StyleType != StyleType.CharacterStyle)
				{
					num = 1;
					continue;
				}
				goto IL_0033;
			}
			goto IL_0020;
			IL_0029:
			num = 0;
			continue;
			IL_0020:
			if (A_0.StyleType != StyleType.TableStyle)
			{
				goto IL_0029;
			}
			goto IL_0094;
		}
		IL_0033:
		return (A_0 as sprᯉ).CharacterFormat;
		IL_008C:
		if (false)
		{
		}
		return (A_0 as ParagraphStyle).CharacterFormat;
		IL_0094:
		return (A_0 as spr\u173A).CharacterFormat;
	}

	// Token: 0x06001F6A RID: 8042 RVA: 0x0020D8C4 File Offset: 0x0020C8C4
	private ParagraphFormat ᜀ(Style A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0037;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		if (A_0.StyleType == StyleType.TableStyle)
		{
			return (A_0 as spr\u173A).ᜅ();
		}
		IL_0037:
		return (A_0 as ParagraphStyle).ParagraphFormat;
	}

	// Token: 0x06001F6B RID: 8043 RVA: 0x0020D924 File Offset: 0x0020C924
	private void ᜀ(XmlReader A_0, Style A_1)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 36;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					string localName;
					if (!(localName == ClipboardData.b("ᙥ㡧ᡩ", num)))
					{
						num2 = 13;
						continue;
					}
					sprῊ sprῊ;
					this.ᜋ(A_0, sprῊ.ᜀ());
					num2 = 11;
					continue;
				}
				case 1:
				{
					string localName;
					if (!(localName == ClipboardData.b("ብ੧٩㱫ᱭ", num)))
					{
						num2 = 16;
						continue;
					}
					sprῊ sprῊ;
					this.ᜁ(A_0, sprῊ.ᜂ());
					num2 = 14;
					continue;
				}
				case 2:
				{
					string localName;
					if (!(localName == ClipboardData.b("ብ\u1a67㩩ṫ", num)))
					{
						num2 = 7;
						continue;
					}
					sprῊ sprῊ;
					this.ᜀ(A_0, sprῊ.ᜅ());
					num2 = 3;
					continue;
				}
				case 3:
					goto IL_0150;
				case 4:
					goto IL_0243;
				case 5:
					if (!(A_0.LocalName != ClipboardData.b("ብ੧٩㽫\u1a6d९ṱᅳ♵\u0a77", num)))
					{
						num2 = 4;
						continue;
					}
					num2 = 30;
					continue;
				case 6:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 33;
						continue;
					}
					goto IL_0150;
				}
				case 7:
					num2 = 25;
					continue;
				case 8:
					if (A_0.NodeType != XmlNodeType.EndElement)
					{
						num2 = 21;
						continue;
					}
					return;
				case 9:
					goto IL_0446;
				case 10:
					goto IL_0150;
				case 11:
					goto IL_0150;
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0286;
					}
					if (false)
					{
					}
					num2 = 0;
					continue;
				case 13:
					num2 = 1;
					continue;
				case 14:
					goto IL_0150;
				case 15:
					if (A_1 == null)
					{
						num2 = 9;
						continue;
					}
					goto IL_0286;
				case 16:
					num2 = 2;
					continue;
				case 17:
					goto IL_0150;
				case 18:
					num2 = 27;
					continue;
				case 19:
					goto IL_0197;
				case 20:
					goto IL_044B;
				case 21:
					num2 = 5;
					continue;
				case 22:
				{
					if (A_0.IsEmptyElement)
					{
						num2 = 32;
						continue;
					}
					string attribute = A_0.GetAttribute(ClipboardData.b("ብᅧ\u1a69५", num), ClipboardData.b("\u0e65ᱧṩᱫ呭彯嵱ݳᕵၷόᅻώ\uf37f겁\ueb83\uf685\ued87\ue489\uf48b\ue38dﲏ\uf491ﮓ\ue495\uf597ﮙ\ue89b\ued9d躟춡횣솥螧\udda9쎫\udcad풯슱욳\ud9b5\udbb7\udfb9쾻춽\ua9bf곁ꏃꯅ\ua4c7\ue5c9ﻋﻍ\ue0cf\ue4d1ﯓ믕맗동닛", num));
					ConditionalFormattingCode conditionalFormattingCode = this.ᜌ(attribute);
					sprῊ sprῊ = (A_1 as spr\u173A).ᜀ(conditionalFormattingCode);
					A_0.Read();
					this.ᜀ(A_0);
					num2 = 19;
					continue;
				}
				case 23:
					goto IL_044B;
				case 24:
					goto IL_0286;
				case 25:
				{
					string localName;
					if (!(localName == ClipboardData.b("ብ୧㩩ṫ", num)))
					{
						num2 = 18;
						continue;
					}
					sprῊ sprῊ;
					this.ᜁ(A_0, sprῊ.ᜈ());
					if (true)
					{
					}
					num2 = 10;
					continue;
				}
				case 26:
					goto IL_0197;
				case 27:
					goto IL_0150;
				case 28:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 34;
						continue;
					}
					A_0.Read();
					num2 = 24;
					continue;
				case 29:
					goto IL_00D2;
				case 30:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 31;
						continue;
					}
					A_0.Read();
					num2 = 23;
					continue;
				case 31:
					num2 = 6;
					continue;
				case 32:
					return;
				case 33:
					num2 = 35;
					continue;
				case 34:
					num2 = 22;
					continue;
				case 35:
				{
					string localName;
					if (!(localName == ClipboardData.b("ᑥ㡧ᡩ", num)))
					{
						num2 = 12;
						continue;
					}
					sprῊ sprῊ;
					this.ᜋ(A_0, sprῊ.CharacterFormat);
					num2 = 17;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 29;
					continue;
				}
				num2 = 15;
				continue;
				IL_0150:
				A_0.Read();
				num2 = 20;
				continue;
				IL_0197:
				num2 = 8;
				continue;
				IL_0286:
				num2 = 28;
				continue;
				IL_044B:
				this.ᜀ(A_0);
				num2 = 26;
			}
			IL_00D2:
			throw new ArgumentNullException(ClipboardData.b("ᑥ൧୩\u086b୭ɯ", num));
			IL_0243:
			return;
			IL_0446:
			throw new ArgumentException(ClipboardData.b("ᕥᱧ፩k୭", num));
		}
		}
	}

	// Token: 0x06001F6C RID: 8044 RVA: 0x0020DDE8 File Offset: 0x0020CDE8
	private ConditionalFormattingCode ᜌ(string A_0)
	{
		int num = 2;
		ConditionalFormattingCode conditionalFormattingCode;
		for (;;)
		{
			for (;;)
			{
				conditionalFormattingCode = ConditionalFormattingCode.FirstRow;
				int num2 = 15;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int num3;
						switch (num3)
						{
						case 0:
							conditionalFormattingCode = ConditionalFormattingCode.FirstRow;
							num2 = 12;
							continue;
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
								conditionalFormattingCode = ConditionalFormattingCode.LastRow;
								num2 = 16;
								continue;
							}
							break;
						case 2:
							conditionalFormattingCode = ConditionalFormattingCode.OddRowBanding;
							num2 = 9;
							continue;
						case 3:
							conditionalFormattingCode = ConditionalFormattingCode.EvenRowBanding;
							num2 = 14;
							continue;
						case 4:
							conditionalFormattingCode = ConditionalFormattingCode.FirstColumn;
							num2 = 17;
							continue;
						case 5:
							conditionalFormattingCode = ConditionalFormattingCode.LastColumn;
							num2 = 4;
							continue;
						case 6:
							conditionalFormattingCode = ConditionalFormattingCode.OddColumnBanding;
							num2 = 8;
							continue;
						case 7:
							conditionalFormattingCode = ConditionalFormattingCode.EvenColumnBanding;
							num2 = 1;
							continue;
						case 8:
							conditionalFormattingCode = ConditionalFormattingCode.FirstRowLastCell;
							num2 = 19;
							continue;
						case 9:
							conditionalFormattingCode = ConditionalFormattingCode.FirstRowFirstCell;
							num2 = 7;
							continue;
						case 10:
							conditionalFormattingCode = ConditionalFormattingCode.LastRowLastCell;
							num2 = 11;
							continue;
						case 11:
							conditionalFormattingCode = ConditionalFormattingCode.LastRowFirstCell;
							num2 = 18;
							continue;
						default:
							num2 = 5;
							continue;
						}
						break;
					}
					case 1:
						goto IL_0244;
					case 2:
						goto IL_02DC;
					case 3:
						if (spr᧓.ᝧ == null)
						{
							num2 = 20;
							continue;
						}
						goto IL_02DC;
					case 4:
						return conditionalFormattingCode;
					case 5:
						num2 = 6;
						continue;
					case 6:
						goto IL_0279;
					case 7:
						goto IL_0115;
					case 8:
						goto IL_009F;
					case 9:
						goto IL_0269;
					case 10:
						num2 = 0;
						continue;
					case 11:
						goto IL_0257;
					case 12:
						goto IL_02B0;
					case 13:
						num2 = 3;
						continue;
					case 14:
						goto IL_0340;
					case 15:
						if (A_0 != null)
						{
							num2 = 13;
							continue;
						}
						return conditionalFormattingCode;
					case 16:
						goto IL_0331;
					case 17:
						goto IL_00B1;
					case 18:
						goto IL_029E;
					case 19:
						goto IL_028B;
					case 20:
						spr᧓.ᝧ = new Dictionary<string, int>(12)
						{
							{
								ClipboardData.b("\u0e67\u0369ṫᵭѯⁱ\u1b73ŵ", num),
								0
							},
							{
								ClipboardData.b("ѧ୩Ὣ\u1a6d≯ᵱͳ", num),
								1
							},
							{
								ClipboardData.b("੧୩ɫ੭䅯㩱\u1b73ѵɷ", num),
								2
							},
							{
								ClipboardData.b("੧୩ɫ੭䉯㩱\u1b73ѵɷ", num),
								3
							},
							{
								ClipboardData.b("\u0e67\u0369ṫᵭѯㅱ\u1b73\u1a75", num),
								4
							},
							{
								ClipboardData.b("ѧ୩Ὣ\u1a6d㍯ᵱᡳ", num),
								5
							},
							{
								ClipboardData.b("੧୩ɫ੭䅯⑱ᅳѵ౷", num),
								6
							},
							{
								ClipboardData.b("੧୩ɫ੭䉯⑱ᅳѵ౷", num),
								7
							},
							{
								ClipboardData.b("٧ཀྵ⽫୭ᱯṱ", num),
								8
							},
							{
								ClipboardData.b("٧ᵩ⽫୭ᱯṱ", num),
								9
							},
							{
								ClipboardData.b("᭧ཀྵ⽫୭ᱯṱ", num),
								10
							},
							{
								ClipboardData.b("᭧ᵩ⽫୭ᱯṱ", num),
								11
							}
						};
						num2 = 2;
						continue;
					case 21:
					{
						int num3;
						if (spr᧓.ᝧ.TryGetValue(A_0, out num3))
						{
							num2 = 10;
							continue;
						}
						return conditionalFormattingCode;
					}
					}
					break;
					IL_02DC:
					num2 = 21;
				}
			}
		}
		IL_009F:
		IL_00B1:
		IL_0115:
		IL_0244:
		IL_0257:
		IL_0269:
		IL_0279:
		IL_028B:
		IL_029E:
		IL_02B0:
		IL_0331:
		return conditionalFormattingCode;
		IL_0340:
		if (true)
		{
		}
		return conditionalFormattingCode;
	}

	// Token: 0x06001F6D RID: 8045 RVA: 0x0020E150 File Offset: 0x0020D150
	private void ᜁ(XmlReader A_0, sprᦣ A_1)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			int num2 = 16;
			for (;;)
			{
				string localName2;
				switch (num2)
				{
				case 0:
					goto IL_034F;
				case 1:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_03C2;
				}
				case 2:
					num2 = 13;
					continue;
				case 3:
					goto IL_03C2;
				case 4:
					goto IL_03C2;
				case 5:
					return;
				case 6:
					goto IL_02CC;
				case 7:
					goto IL_03C2;
				case 8:
					goto IL_02CC;
				case 9:
					num2 = 25;
					continue;
				case 10:
					return;
				case 11:
					goto IL_03C2;
				case 12:
					goto IL_03C2;
				case 13:
					if (spr᧓.ᝨ == null)
					{
						num2 = 24;
						continue;
					}
					goto IL_034F;
				case 14:
					num2 = 1;
					continue;
				case 15:
					goto IL_03BD;
				case 17:
					if (A_0.NodeType != XmlNodeType.EndElement)
					{
						num2 = 27;
						continue;
					}
					return;
				case 18:
				{
					float num3;
					A_1.ᜁ(num3);
					num2 = 7;
					continue;
				}
				case 19:
					goto IL_03C2;
				case 20:
				{
					string localName;
					int num4;
					if (spr᧓.ᝨ.TryGetValue(localName, out num4))
					{
						num2 = 9;
						continue;
					}
					goto IL_03C2;
				}
				case 21:
					goto IL_03C2;
				case 22:
					if (!(A_0.LocalName != localName2))
					{
						num2 = 5;
						continue;
					}
					num2 = 23;
					continue;
				case 23:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 14;
						continue;
					}
					A_0.Read();
					num2 = 8;
					continue;
				case 24:
					spr᧓.ᝨ = new Dictionary<string, int>(8)
					{
						{
							ClipboardData.b("Ͷ᭸\u177a\u2e7c\u0b7e\uf880\uef82\ue084햆\ue688ﲊ쾌\uee8eﾐ\uf792요ﺖ\ue398ﺚ", num),
							0
						},
						{
							ClipboardData.b("Ͷ᭸\u177a\u2e7c\u0b7e\uf880\uef82\ue084쒆\ue688\ue78a쾌\uee8eﾐ\uf792요ﺖ\ue398ﺚ", num),
							1
						},
						{
							ClipboardData.b("Ͷ᭸\u177a㹼\u1a7e\ued80\uef82횄\uf786\ue888\ue88a\ue48c\ue18e\uf690", num),
							2
						},
						{
							ClipboardData.b("Ͷ᭸\u177a㑼ᅾ\ue580", num),
							3
						},
						{
							ClipboardData.b("ᵶ\u1a78", num),
							4
						},
						{
							ClipboardData.b("Ͷ᭸\u177a㹼\u1a7e\ued80\uef82좄\ue686ﮈ", num),
							5
						},
						{
							ClipboardData.b("Ͷ᭸\u177a㽼ၾ\uf380\ue782\ue084\uf586愈", num),
							6
						},
						{
							ClipboardData.b("Ѷᅸὺ", num),
							7
						}
					};
					num2 = 0;
					continue;
				case 25:
				{
					int num4;
					switch (num4)
					{
					case 0:
					{
						string attribute = A_0.GetAttribute(ClipboardData.b("Ŷᡸ\u177a", num), ClipboardData.b("ὶ൸\u0f7aർ䕾꺀겂\uf684\ue486\ue188\uee8a\ue08c\uee8e\ue290붒杖\ue796ﲘ\uf59a\ue59c\uf29e춠얢쪤햦쒨쪪\ud9ac\udcae龰\udcb2잴킶隸첺튼춾ꗀ돂럄\ua8c6\uaac8껊뻌볎룐뷒닔뫖뗘\uf4da\uefdc\uefde퇠헢쫤諦裨苪菬", num));
						A_1.ᜁ(long.Parse(attribute, NumberStyles.Integer, CultureInfo.InvariantCulture));
						num2 = 3;
						continue;
					}
					case 1:
					{
						string attribute2 = A_0.GetAttribute(ClipboardData.b("Ŷᡸ\u177a", num), ClipboardData.b("ὶ൸\u0f7aർ䕾꺀겂\uf684\ue486\ue188\uee8a\ue08c\uee8e\ue290붒杖\ue796ﲘ\uf59a\ue59c\uf29e춠얢쪤햦쒨쪪\ud9ac\udcae龰\udcb2잴킶隸첺튼춾ꗀ돂럄\ua8c6\uaac8껊뻌볎룐뷒닔뫖뗘\uf4da\uefdc\uefde퇠헢쫤諦裨苪菬", num));
						A_1.ᜀ(long.Parse(attribute2, NumberStyles.Integer, CultureInfo.InvariantCulture));
						num2 = 4;
						continue;
					}
					case 2:
					{
						float num3 = this.ᜀ(A_0, ClipboardData.b("v", num), ClipboardData.b("ὶ൸\u0f7aർ䕾꺀겂\uf684\ue486\ue188\uee8a\ue08c\uee8e\ue290붒杖\ue796ﲘ\uf59a\ue59c\uf29e춠얢쪤햦쒨쪪\ud9ac\udcae龰\udcb2잴킶隸첺튼춾ꗀ돂럄\ua8c6\uaac8껊뻌볎룐뷒닔뫖뗘\uf4da\uefdc\uefde퇠헢쫤諦裨苪菬", num));
						num2 = 29;
						continue;
					}
					case 3:
					{
						string attribute3 = A_0.GetAttribute(ClipboardData.b("v", num), ClipboardData.b("ὶ൸\u0f7aർ䕾꺀겂\uf684\ue486\ue188\uee8a\ue08c\uee8e\ue290붒杖\ue796ﲘ\uf59a\ue59c\uf29e춠얢쪤햦쒨쪪\ud9ac\udcae龰\udcb2잴킶隸첺튼춾ꗀ돂럄\ua8c6\uaac8껊뻌볎룐뷒닔뫖뗘\uf4da\uefdc\uefde퇠헢쫤諦裨苪菬", num));
						A_1.ᜀ(float.Parse(attribute3, NumberStyles.Float, CultureInfo.InvariantCulture) / 20f);
						num2 = 21;
						continue;
					}
					case 4:
						A_1.ᜀ(this.\u171D(A_0));
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03BD;
						default:
							if (false)
							{
							}
							num2 = 26;
							continue;
						}
						break;
					case 5:
						this.ᜀ(A_0, A_1.ᜈ());
						num2 = 11;
						continue;
					case 6:
						this.ᜀ(A_0, A_1.ᜁ());
						num2 = 12;
						continue;
					case 7:
						if (true)
						{
						}
						this.ᜀ(A_0, A_1);
						num2 = 19;
						continue;
					default:
						num2 = 15;
						continue;
					}
					break;
				}
				case 26:
					goto IL_03C2;
				case 27:
					num2 = 22;
					continue;
				case 28:
					goto IL_03C2;
				case 29:
				{
					float num3;
					if (num3 != 3.4028235E+38f)
					{
						num2 = 18;
						continue;
					}
					goto IL_03C2;
				}
				case 30:
					goto IL_0186;
				case 31:
					goto IL_0186;
				}
				if (A_0.IsEmptyElement)
				{
					num2 = 10;
					continue;
				}
				localName2 = A_0.LocalName;
				A_0.Read();
				this.ᜀ(A_0);
				num2 = 30;
				continue;
				IL_0186:
				num2 = 17;
				continue;
				IL_02CC:
				this.ᜀ(A_0);
				num2 = 31;
				continue;
				IL_034F:
				num2 = 20;
				continue;
				IL_03BD:
				num2 = 28;
				continue;
				IL_03C2:
				A_0.Read();
				num2 = 6;
			}
			return;
		}
		}
	}

	// Token: 0x06001F6E RID: 8046 RVA: 0x0020E694 File Offset: 0x0020D694
	private void ᜀ(XmlReader A_0, spr\u20C7 A_1)
	{
		int num = 11;
		int num2 = 28;
		for (;;)
		{
			string localName2;
			switch (num2)
			{
			case 0:
				num2 = 21;
				continue;
			case 1:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 4;
					continue;
				}
				A_0.Read();
				num2 = 15;
				continue;
			case 2:
			{
				string localName;
				if (!(localName == ClipboardData.b("հᅲᥴ㑶ᱸ\u177aᅼⱾ\uf180\ue282\ue684\uee86\ue788\uec8a", num)))
				{
					num2 = 0;
					continue;
				}
				float num3 = this.ᜀ(A_0, ClipboardData.b("\u0670", num), ClipboardData.b("ᥰݲŴݶ䍸呺剼౾\ue280\ueb82\ue084\uea86\ue888\uf88aꎌ\ue08e\ue190\uf692ﮔ\uef96\uf498\uf79aﮜ\uf09e펠캢쒤펦\udaa8薪슬\uddae횰鲲슴\ud8b6쮸\udfba춼춾껀ꃂꃄ듆뫈ꋊꏌ꣎볐뿒䀹\ue5d6\ue9d8\uebda\uebdc\uf0de賠苢賤触", num));
				num2 = 29;
				continue;
			}
			case 3:
				return;
			case 4:
				num2 = 27;
				continue;
			case 5:
			{
				float num3;
				A_1.ᜀ(num3);
				num2 = 30;
				continue;
			}
			case 6:
				goto IL_0320;
			case 7:
				return;
			case 8:
				num2 = 17;
				continue;
			case 9:
			{
				string localName;
				if (!(localName == ClipboardData.b("ᥰ\u1a72ᅴ፶ᱸᕺ", num)))
				{
					num2 = 22;
					continue;
				}
				A_1.ᜂ(this.ᜂ(A_0));
				num2 = 31;
				continue;
			}
			case 10:
				if (!(A_0.LocalName != localName2))
				{
					num2 = 3;
					continue;
				}
				num2 = 1;
				continue;
			case 11:
				num2 = 2;
				continue;
			case 12:
				goto IL_0202;
			case 13:
				goto IL_0320;
			case 14:
				goto IL_0320;
			case 15:
				goto IL_0202;
			case 16:
				goto IL_031E;
			case 17:
			{
				string localName;
				if (localName == ClipboardData.b("ተቲ᭴Ͷ⩸\u0b7aᅼᙾ\uf580", num))
				{
					A_1.ᜁ(this.ᜂ(A_0));
					num2 = 14;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_031E;
				default:
					if (false)
					{
					}
					num2 = 11;
					continue;
				}
				break;
			}
			case 18:
				goto IL_0320;
			case 19:
				num2 = 10;
				continue;
			case 20:
				goto IL_017A;
			case 21:
			{
				string localName;
				if (!(localName == ClipboardData.b("\u1b70\u1072", num)))
				{
					num2 = 16;
					continue;
				}
				A_1.ᜀ(this.\u171D(A_0));
				num2 = 18;
				continue;
			}
			case 22:
				num2 = 25;
				continue;
			case 23:
				num2 = 9;
				continue;
			case 24:
				if (A_0.NodeType != XmlNodeType.EndElement)
				{
					num2 = 19;
					continue;
				}
				return;
			case 25:
			{
				string localName;
				if (!(localName == ClipboardData.b("հᅲᥴ㽶ᱸ\u1a7a\u197c\u1a7e\uf380", num)))
				{
					num2 = 8;
					continue;
				}
				A_1.ᜀ(this.ᜂ(A_0));
				num2 = 6;
				continue;
			}
			case 26:
				goto IL_017A;
			case 27:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 23;
					continue;
				}
				goto IL_0320;
			}
			case 29:
			{
				float num3;
				if (num3 != 3.4028235E+38f)
				{
					num2 = 5;
					continue;
				}
				goto IL_0320;
			}
			case 30:
				goto IL_0320;
			case 31:
				goto IL_0320;
			}
			if (A_0.IsEmptyElement)
			{
				num2 = 7;
				continue;
			}
			localName2 = A_0.LocalName;
			A_0.Read();
			this.ᜀ(A_0);
			num2 = 20;
			continue;
			IL_017A:
			if (true)
			{
			}
			num2 = 24;
			continue;
			IL_0202:
			this.ᜀ(A_0);
			num2 = 26;
			continue;
			IL_031E:
			num2 = 13;
			continue;
			IL_0320:
			A_0.Read();
			num2 = 12;
		}
	}

	// Token: 0x06001F6F RID: 8047 RVA: 0x0020EA70 File Offset: 0x0020DA70
	private void ᜁ(XmlReader A_0, spr\u2021 A_1)
	{
		int num = 11;
		int num2 = 6;
		for (;;)
		{
			string localName2;
			switch (num2)
			{
			case 0:
				num2 = 27;
				continue;
			case 1:
				goto IL_02FA;
			case 2:
				num2 = 21;
				continue;
			case 3:
				goto IL_019F;
			case 4:
			{
				string localName;
				if (!(localName == ClipboardData.b("հ\u1072㝴ᡶ\u0b78ὺ\u187cൾ\uf280", num)))
				{
					num2 = 17;
					continue;
				}
				this.ᜀ(A_0, A_1.ᜁ());
				if (true)
				{
				}
				num2 = 16;
				continue;
			}
			case 5:
				num2 = 11;
				continue;
			case 7:
				num2 = 18;
				continue;
			case 8:
			{
				string localName;
				if (!(localName == ClipboardData.b("ὰᱲ≴նᡸ\u0b7a", num)))
				{
					num2 = 0;
					continue;
				}
				A_1.ᜀ(!this.ᜂ(A_0));
				num2 = 10;
				continue;
			}
			case 9:
				goto IL_01D5;
			case 10:
				goto IL_02FA;
			case 11:
			{
				string localName;
				if (!(localName == ClipboardData.b("հ\u1072㡴ᙶ\u0b78", num)))
				{
					num2 = 12;
					continue;
				}
				this.ᜀ(A_0, A_1.ᜅ());
				num2 = 20;
				continue;
			}
			case 12:
				num2 = 4;
				continue;
			case 13:
				goto IL_016F;
			case 14:
				return;
			case 15:
				goto IL_02FA;
			case 16:
				goto IL_02FA;
			case 17:
				num2 = 24;
				continue;
			case 18:
				if (!(A_0.LocalName != localName2))
				{
					num2 = 14;
					continue;
				}
				num2 = 23;
				continue;
			case 19:
				goto IL_01D5;
			case 20:
				goto IL_02FA;
			case 21:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 25;
					continue;
				}
				goto IL_02FA;
			}
			case 22:
				num2 = 3;
				continue;
			case 23:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 2;
					continue;
				}
				A_0.Read();
				num2 = 9;
				continue;
			case 24:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_019F;
				default:
				{
					if (false)
					{
					}
					string localName;
					if (!(localName == ClipboardData.b("ɰ\u1b72ᅴ", num)))
					{
						num2 = 22;
						continue;
					}
					this.ᜀ(A_0, A_1);
					num2 = 1;
					continue;
				}
				}
				break;
			case 25:
				num2 = 8;
				continue;
			case 26:
				goto IL_016F;
			case 27:
			{
				string localName;
				if (!(localName == ClipboardData.b("ݰ㉲ᥴṶṸᕺ", num)))
				{
					num2 = 5;
					continue;
				}
				A_1.ᜀ(this.\u171E(A_0));
				num2 = 15;
				continue;
			}
			case 28:
				return;
			case 29:
				if (A_0.NodeType != XmlNodeType.EndElement)
				{
					num2 = 7;
					continue;
				}
				return;
			}
			if (A_0.IsEmptyElement)
			{
				num2 = 28;
				continue;
			}
			localName2 = A_0.LocalName;
			A_0.Read();
			this.ᜀ(A_0);
			num2 = 13;
			continue;
			IL_016F:
			num2 = 29;
			continue;
			IL_01D5:
			this.ᜀ(A_0);
			num2 = 26;
			continue;
			IL_02FA:
			A_0.Read();
			num2 = 19;
			continue;
			IL_019F:
			goto IL_02FA;
		}
	}

	// Token: 0x06001F70 RID: 8048 RVA: 0x0020EDF4 File Offset: 0x0020DDF4
	private void ᜀ(XmlReader A_0, sprᦣ A_1)
	{
		int num = 12;
		for (;;)
		{
			IL_004D:
			string text = A_0.GetAttribute(ClipboardData.b("ᑱᵳ\u1a75ᑷ", num), ClipboardData.b("\u1a71sɵࡷ䁹卻兽\uf37f\ue181\uec83\ue385\ue587\ueb89ﾋꂍﾏ\ue291\uf193\uf895\ue097\uf799\uf09b\uf89d쾟킡즣장\udca7\ud9a9芫솭슯햱鮳솵ힷ좹\ud8bb캽늿귁ꟃꏅ믇막ꗋꃍ럏뿑룓崙\uead7\uead9\uecdb\ue8dd쿟迡藣迥蛧", num));
			for (;;)
			{
				IL_0070:
				int num2 = 11;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						A_1.ᜀ(Color.Empty);
						num2 = 12;
						continue;
					case 1:
						if (text == ClipboardData.b("፱ųɵ\u1777", num))
						{
							num2 = 0;
							continue;
						}
						A_1.ᜀ(this.ᜃ(text));
						num2 = 6;
						continue;
					case 2:
						return;
					case 3:
						if (true)
						{
						}
						A_1.ᜁ(Color.Empty);
						num2 = 14;
						continue;
					case 4:
						if (text != null)
						{
							num2 = 10;
							continue;
						}
						return;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0070;
						default:
							if (false)
							{
							}
							num2 = 7;
							continue;
						}
						break;
					case 6:
						goto IL_0117;
					case 7:
						if (text == ClipboardData.b("፱ųɵ\u1777", num))
						{
							num2 = 3;
							continue;
						}
						A_1.ᜁ(this.ᜃ(text));
						num2 = 8;
						continue;
					case 8:
						goto IL_01C9;
					case 9:
						num2 = 1;
						continue;
					case 10:
						A_1.ᜀ(this.ᜉ(text));
						num2 = 2;
						continue;
					case 11:
						if (text != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_01C9;
					case 12:
						goto IL_0117;
					case 13:
						if (text != null)
						{
							num2 = 9;
							continue;
						}
						goto IL_0117;
					case 14:
						goto IL_01C9;
					}
					goto IL_004D;
					IL_0117:
					text = A_0.GetAttribute(ClipboardData.b("ѱᕳ\u1a75", num), ClipboardData.b("\u1a71sɵࡷ䁹卻兽\uf37f\ue181\uec83\ue385\ue587\ueb89ﾋꂍﾏ\ue291\uf193\uf895\ue097\uf799\uf09b\uf89d쾟킡즣장\udca7\ud9a9芫솭슯햱鮳솵ힷ좹\ud8bb캽늿귁ꟃꏅ믇막ꗋꃍ럏뿑룓崙\uead7\uead9\uecdb\ue8dd쿟迡藣迥蛧", num));
					num2 = 4;
					continue;
					IL_01C9:
					text = A_0.GetAttribute(ClipboardData.b("ᅱ\u1b73\u1a75\u1777ࡹ", num), ClipboardData.b("\u1a71sɵࡷ䁹卻兽\uf37f\ue181\uec83\ue385\ue587\ueb89ﾋꂍﾏ\ue291\uf193\uf895\ue097\uf799\uf09b\uf89d쾟킡즣장\udca7\ud9a9芫솭슯햱鮳솵ힷ좹\ud8bb캽늿귁ꟃꏅ믇막ꗋꃍ럏뿑룓崙\uead7\uead9\uecdb\ue8dd쿟迡藣迥蛧", num));
					num2 = 13;
				}
			}
		}
	}

	// Token: 0x06001F71 RID: 8049 RVA: 0x0020F028 File Offset: 0x0020E028
	private void ᜀ(XmlReader A_0, spr\u2021 A_1)
	{
		int num = 18;
		for (;;)
		{
			IL_004D:
			string text = A_0.GetAttribute(ClipboardData.b("ṷ፹ၻች", num), ClipboardData.b("ၷ\u0e79ࡻ\u0e7d멿궁ꮃ\uf585\ueb87\ue289\ue98b\ue38d\uf18f\ue191몓秊\ue897ﾙ\uf29b\ue69d춟캡슣즥\udaa7잩춫\udaad쎯鲱\udbb3쒵\udfb7閹쮻톽늿ꛁ듃듅Ꟈ꧉꧋뷍ꏏ믑뫓뇕뗗뛙\uf3db\uecdd탟틡틣짥藧诩藫胭", num));
			for (;;)
			{
				IL_0070:
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0070;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num2 = 8;
							continue;
						}
						break;
					case 1:
						if (text != null)
						{
							num2 = 0;
							continue;
						}
						goto IL_01C9;
					case 2:
						goto IL_01C9;
					case 3:
						A_1.ᜁ(Color.Empty);
						num2 = 2;
						continue;
					case 4:
						goto IL_01C9;
					case 5:
						if (text != null)
						{
							num2 = 12;
							continue;
						}
						goto IL_011F;
					case 6:
						if (text == ClipboardData.b("\u1977\u0f79ࡻᅽ", num))
						{
							num2 = 14;
							continue;
						}
						A_1.ᜀ(this.ᜃ(text));
						num2 = 11;
						continue;
					case 7:
						A_1.ᜀ(this.ᜉ(text));
						num2 = 13;
						continue;
					case 8:
						if (text == ClipboardData.b("\u1977\u0f79ࡻᅽ", num))
						{
							num2 = 3;
							continue;
						}
						A_1.ᜁ(this.ᜃ(text));
						num2 = 4;
						continue;
					case 9:
						if (text != null)
						{
							num2 = 7;
							continue;
						}
						return;
					case 10:
						goto IL_011F;
					case 11:
						goto IL_011F;
					case 12:
						num2 = 6;
						continue;
					case 13:
						return;
					case 14:
						A_1.ᜀ(Color.Empty);
						num2 = 10;
						continue;
					}
					goto IL_004D;
					IL_011F:
					text = A_0.GetAttribute(ClipboardData.b("\u0e77᭹ၻ", num), ClipboardData.b("ၷ\u0e79ࡻ\u0e7d멿궁ꮃ\uf585\ueb87\ue289\ue98b\ue38d\uf18f\ue191몓秊\ue897ﾙ\uf29b\ue69d춟캡슣즥\udaa7잩춫\udaad쎯鲱\udbb3쒵\udfb7閹쮻톽늿ꛁ듃듅Ꟈ꧉꧋뷍ꏏ믑뫓뇕뗗뛙\uf3db\uecdd탟틡틣짥藧诩藫胭", num));
					num2 = 9;
					continue;
					IL_01C9:
					text = A_0.GetAttribute(ClipboardData.b("᭷ᕹၻᅽ\uf27f", num), ClipboardData.b("ၷ\u0e79ࡻ\u0e7d멿궁ꮃ\uf585\ueb87\ue289\ue98b\ue38d\uf18f\ue191몓秊\ue897ﾙ\uf29b\ue69d춟캡슣즥\udaa7잩춫\udaad쎯鲱\udbb3쒵\udfb7閹쮻톽늿ꛁ듃듅Ꟈ꧉꧋뷍ꏏ믑뫓뇕뗗뛙\uf3db\uecdd탟틡틣짥藧诩藫胭", num));
					num2 = 5;
				}
			}
		}
	}

	// Token: 0x06001F72 RID: 8050 RVA: 0x0020F25C File Offset: 0x0020E25C
	private void ᜋ(XmlReader A_0, CharacterFormat A_1)
	{
		int num = 14;
		switch (0)
		{
		default:
			for (;;)
			{
				bool flag = false;
				int num2 = 34;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						A_1.XmlProps2010.Add(this.ᜢ(A_0));
						flag = true;
						num2 = 47;
						continue;
					case 1:
						goto IL_0FD0;
					case 2:
						goto IL_0748;
					case 3:
						goto IL_0748;
					case 4:
						goto IL_0748;
					case 5:
						goto IL_0748;
					case 6:
					{
						string attribute;
						A_1.CharStyleName = this.ᜈ()[attribute];
						num2 = 78;
						continue;
					}
					case 7:
						A_1.ComplexScript = this.ᜂ(A_0);
						this.ᜀ(A_1, 99, A_1.ComplexScript);
						num2 = 80;
						continue;
					case 8:
					{
						float num3;
						if (num3 != 3.4028235E+38f)
						{
							num2 = 18;
							continue;
						}
						goto IL_0748;
					}
					case 9:
						num2 = 35;
						continue;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0DF2;
						default:
						{
							if (false)
							{
							}
							string attribute2;
							if (attribute2 == ClipboardData.b("ᕳ\u0375౷ᕹ", num))
							{
								num2 = 22;
								continue;
							}
							num2 = 44;
							continue;
						}
						}
						break;
					case 11:
					{
						string localName;
						int num4;
						if (spr᧓.ᝩ.TryGetValue(localName, out num4))
						{
							num2 = 20;
							continue;
						}
						goto IL_0453;
					}
					case 12:
						if (!flag)
						{
							num2 = 13;
							continue;
						}
						goto IL_036C;
					case 13:
						A_0.Read();
						num2 = 33;
						continue;
					case 14:
						goto IL_0748;
					case 15:
						if (!(A_0.LocalName != ClipboardData.b("ٳ♵\u0a77", num)))
						{
							num2 = 21;
							continue;
						}
						flag = false;
						num2 = 55;
						continue;
					case 16:
						if (A_0.LocalName != string.Empty)
						{
							num2 = 50;
							continue;
						}
						goto IL_0748;
					case 17:
						goto IL_0FD0;
					case 18:
					{
						float num3;
						A_1.Position = num3;
						num2 = 45;
						continue;
					}
					case 19:
						num2 = 38;
						continue;
					case 20:
						num2 = 75;
						continue;
					case 21:
						goto IL_1006;
					case 22:
						A_1.TextColor = Color.Empty;
						num2 = 40;
						continue;
					case 23:
					{
						string attribute3;
						A_1.FontSizeBidi = float.Parse(attribute3, NumberStyles.Number, CultureInfo.InvariantCulture) / 2f;
						num2 = 59;
						continue;
					}
					case 24:
						if (spr᧓.ᝩ == null)
						{
							num2 = 43;
							continue;
						}
						goto IL_03F7;
					case 25:
						goto IL_0748;
					case 26:
						goto IL_073B;
					case 27:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 7;
							continue;
						}
						goto IL_0748;
					case 28:
						goto IL_0748;
					case 29:
						goto IL_0748;
					case 30:
						goto IL_0748;
					case 31:
						goto IL_0748;
					case 32:
						goto IL_0748;
					case 33:
						goto IL_036C;
					case 34:
						if (A_0.LocalName != ClipboardData.b("ٳ♵\u0a77", num))
						{
							num2 = 79;
							continue;
						}
						num2 = 83;
						continue;
					case 35:
						goto IL_0453;
					case 36:
						goto IL_0748;
					case 37:
						goto IL_0748;
					case 38:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 48;
							continue;
						}
						goto IL_0453;
					}
					case 39:
						goto IL_0748;
					case 40:
						goto IL_0748;
					case 41:
						goto IL_0748;
					case 42:
					{
						string attribute;
						if (this.ᜈ().ContainsKey(attribute))
						{
							num2 = 6;
							continue;
						}
						goto IL_0748;
					}
					case 43:
						spr᧓.ᝩ = new Dictionary<string, int>(38)
						{
							{
								ClipboardData.b("ٳふ\u1777ᑹࡻൽ", num),
								0
							},
							{
								ClipboardData.b("\u1773յ", num),
								1
							},
							{
								ClipboardData.b("ݳ\u0c75", num),
								2
							},
							{
								ClipboardData.b("ݳ\u0c75㭷ॹ", num),
								3
							},
							{
								ClipboardData.b("ᡳ\u1775ᙷᵹ", num),
								4
							},
							{
								ClipboardData.b("ų", num),
								5
							},
							{
								ClipboardData.b("ɳ፵\u0a77\u0e79㵻ች\ue97f\ue581\uea83", num),
								6
							},
							{
								ClipboardData.b("\u1773\u1975ᑷᕹ\u0e7b", num),
								7
							},
							{
								ClipboardData.b("ᱳήίቹၻ\u177d\ue77f\uea81\uf083", num),
								8
							},
							{
								ClipboardData.b("\u1b73\u0375౷ᙹᕻၽ\ue57f", num),
								9
							},
							{
								ClipboardData.b("ѳ\u1975୷፹ࡻ\u177d\uef7f\uec81", num),
								10
							},
							{
								ClipboardData.b("ݳٵ\u1977\u1979ᕻၽ\ue77f", num),
								11
							},
							{
								ClipboardData.b("ٳ╵౷\u0379ၻ᭽", num),
								12
							},
							{
								ClipboardData.b("ݳṵᱷ", num),
								13
							},
							{
								ClipboardData.b("ᙳት\u0a77", num),
								14
							},
							{
								ClipboardData.b("ٳ♵\u0a77㥹ᑻώ\uee7f\ue581\ue183", num),
								15
							},
							{
								ClipboardData.b("ᙳ", num),
								16
							},
							{
								ClipboardData.b("ᙳ㕵୷", num),
								17
							},
							{
								ClipboardData.b("\u1773\u1775ࡷॹ", num),
								18
							},
							{
								ClipboardData.b("\u1073յ౷ࡹᕻᕽ\ue57f", num),
								19
							},
							{
								ClipboardData.b("ɳ\u1775ᙷ፹\u0f7bᙽ", num),
								20
							},
							{
								ClipboardData.b("ݳ᭵\u1977ᙹၻ㵽\ue17f\uf281\uf783", num),
								21
							},
							{
								ClipboardData.b("ᵳ᭵ࡷࡹᕻၽ\uf47f", num),
								22
							},
							{
								ClipboardData.b("ᅳ᭵\u1a77ᕹ\u0f7bൽ", num),
								23
							},
							{
								ClipboardData.b("ᵳ", num),
								24
							},
							{
								ClipboardData.b("ᵳ㕵୷", num),
								25
							},
							{
								ClipboardData.b("ݳɵ\u0a77፹\u177b᭽", num),
								26
							},
							{
								ClipboardData.b("ݳṵ\u1977ṹ፻ॽ", num),
								27
							},
							{
								ClipboardData.b("\u1a73\u1975⡷ࡹ፻ᅽ\ue67f", num),
								28
							},
							{
								ClipboardData.b("ͳ፵\u1a77㉹ᕻ\u1a7d\ue47f\ue781\uea83", num),
								29
							},
							{
								ClipboardData.b("ٳɵᑷ", num),
								30
							},
							{
								ClipboardData.b("\u1073፵ᑷ", num),
								31
							},
							{
								ClipboardData.b("ᵳᡵ୷", num),
								32
							},
							{
								ClipboardData.b("\u1773ᡵ౷ɹࡻ㽽\uec7f\uf681\uf783", num),
								33
							},
							{
								ClipboardData.b("ᡳήί᭹ࡻ\u0b7d\uf27f\ue781\uf783", num),
								34
							},
							{
								ClipboardData.b("\u1a73\u0375ᕷ㱹፻౽\ued7f", num),
								35
							},
							{
								ClipboardData.b("\u1a73\u0375ᕷ⥹౻ώ\ue37f\ueb81\uea83\ue185", num),
								36
							},
							{
								ClipboardData.b("ݳɵŷᙹᕻൽ\uf47f\ueb81\ue783햅\ued87ﺉﾋ", num),
								37
							}
						};
						num2 = 53;
						continue;
					case 44:
					{
						string attribute2;
						if (attribute2 != null)
						{
							num2 = 81;
							continue;
						}
						goto IL_0748;
					}
					case 45:
						goto IL_0748;
					case 46:
						goto IL_0748;
					case 47:
						goto IL_0748;
					case 48:
						num2 = 24;
						continue;
					case 49:
						goto IL_036C;
					case 50:
						num2 = 68;
						continue;
					case 51:
						goto IL_0748;
					case 52:
						goto IL_0748;
					case 53:
						goto IL_03F7;
					case 54:
						goto IL_0748;
					case 55:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 19;
							continue;
						}
						A_0.Read();
						num2 = 49;
						continue;
					case 56:
					{
						string attribute4;
						if (attribute4 != null)
						{
							num2 = 70;
							continue;
						}
						goto IL_0748;
					}
					case 57:
						goto IL_0748;
					case 58:
						goto IL_0748;
					case 59:
						goto IL_0748;
					case 60:
						goto IL_0748;
					case 61:
						goto IL_0748;
					case 62:
						goto IL_0748;
					case 63:
						goto IL_0748;
					case 64:
					{
						string attribute3;
						if (attribute3 != null)
						{
							num2 = 23;
							continue;
						}
						goto IL_0748;
					}
					case 65:
						goto IL_0748;
					case 66:
						return;
					case 67:
						if (A_0.IsEmptyElement)
						{
							num2 = 66;
							continue;
						}
						A_0.Read();
						this.ᜀ(A_0);
						num2 = 1;
						continue;
					case 68:
						if (A_0.LocalName != ClipboardData.b("ٳ♵\u0a77", num))
						{
							num2 = 0;
							continue;
						}
						goto IL_0748;
					case 69:
						goto IL_0748;
					case 70:
					{
						string attribute4;
						A_1.FontSize = float.Parse(attribute4, NumberStyles.Number, CultureInfo.InvariantCulture) / 2f;
						num2 = 65;
						continue;
					}
					case 71:
						goto IL_0748;
					case 72:
						goto IL_0748;
					case 73:
						goto IL_0748;
					case 74:
						goto IL_0748;
					case 75:
					{
						int num4;
						switch (num4)
						{
						case 0:
							this.ᜂ(A_0, A_1);
							num2 = 71;
							continue;
						case 1:
							num2 = 27;
							continue;
						case 2:
						{
							string attribute4 = A_0.GetAttribute(ClipboardData.b("ɳ\u1775ᑷ", num), ClipboardData.b("ᱳɵ౷\u0a79䙻兽꽿\uf181\ue783\uee85\ued87\ue789\ued8bﶍ뺏\ufd91\ue493\uf395\uf697\ue299\uf19b\uf29d욟춡횣쮥즧\udea9\udfab肭\udfaf삱펳馵쾷햹캻\udabd낿냁ꯃꗅ귇막뿋ꟍ뻏뗑맓뫕\uf7d7\ue8d9\uecdb\ueedd훟췡解蟥臧蓩", num));
							num2 = 56;
							continue;
						}
						case 3:
						{
							string attribute3 = A_0.GetAttribute(ClipboardData.b("ɳ\u1775ᑷ", num), ClipboardData.b("ᱳɵ౷\u0a79䙻兽꽿\uf181\ue783\uee85\ued87\ue789\ued8bﶍ뺏\ufd91\ue493\uf395\uf697\ue299\uf19b\uf29d욟춡횣쮥즧\udea9\udfab肭\udfaf삱펳馵쾷햹캻\udabd낿냁ꯃꗅ귇막뿋ꟍ뻏뗑맓뫕\uf7d7\ue8d9\uecdb\ueedd훟췡解蟥臧蓩", num));
							num2 = 64;
							continue;
						}
						case 4:
							this.ᜁ(A_0, A_1);
							num2 = 52;
							continue;
						case 5:
							this.ᜃ(A_0, A_1);
							num2 = 37;
							continue;
						case 6:
							this.ᜄ(A_0, A_1);
							num2 = 41;
							continue;
						case 7:
						{
							string attribute2 = A_0.GetAttribute(ClipboardData.b("ɳ\u1775ᑷ", num), ClipboardData.b("ᱳɵ౷\u0a79䙻兽꽿\uf181\ue783\uee85\ued87\ue789\ued8bﶍ뺏\ufd91\ue493\uf395\uf697\ue299\uf19b\uf29d욟춡횣쮥즧\udea9\udfab肭\udfaf삱펳馵쾷햹캻\udabd낿냁ꯃꗅ귇막뿋ꟍ뻏뗑맓뫕\uf7d7\ue8d9\uecdb\ueedd훟췡解蟥臧蓩", num));
							num2 = 10;
							continue;
						}
						case 8:
							this.ᜀ(A_0, A_1);
							num2 = 14;
							continue;
						case 9:
							A_1.IsOutLine = this.ᜂ(A_0);
							this.ᜀ(A_1, 71, A_1.IsOutLine);
							num2 = 5;
							continue;
						case 10:
						{
							float num3 = this.ᜀ(A_0, ClipboardData.b("ɳ\u1775ᑷ", num), ClipboardData.b("ᱳɵ౷\u0a79䙻兽꽿\uf181\ue783\uee85\ued87\ue789\ued8bﶍ뺏\ufd91\ue493\uf395\uf697\ue299\uf19b\uf29d욟춡횣쮥즧\udea9\udfab肭\udfaf삱펳馵쾷햹캻\udabd낿냁ꯃꗅ귇막뿋ꟍ뻏뗑맓뫕\uf7d7\ue8d9\uecdb\ueedd훟췡解蟥臧蓩", num));
							num2 = 8;
							continue;
						}
						case 11:
						{
							float num5 = this.ᜀ(A_0, ClipboardData.b("ɳ\u1775ᑷ", num), ClipboardData.b("ᱳɵ౷\u0a79䙻兽꽿\uf181\ue783\uee85\ued87\ue789\ued8bﶍ뺏\ufd91\ue493\uf395\uf697\ue299\uf19b\uf29d욟춡횣쮥즧\udea9\udfab肭\udfaf삱펳馵쾷햹캻\udabd낿냁ꯃꗅ귇막뿋ꟍ뻏뗑맓뫕\uf7d7\ue8d9\uecdb\ueedd훟췡解蟥臧蓩", num));
							num2 = 85;
							continue;
						}
						case 12:
						{
							string attribute = A_0.GetAttribute(ClipboardData.b("ɳ\u1775ᑷ", num), ClipboardData.b("ᱳɵ౷\u0a79䙻兽꽿\uf181\ue783\uee85\ued87\ue789\ued8bﶍ뺏\ufd91\ue493\uf395\uf697\ue299\uf19b\uf29d욟춡횣쮥즧\udea9\udfab肭\udfaf삱펳馵쾷햹캻\udabd낿냁ꯃꗅ귇막뿋ꟍ뻏뗑맓뫕\uf7d7\ue8d9\uecdb\ueedd훟췡解蟥臧蓩", num));
							num2 = 42;
							continue;
						}
						case 13:
							this.ᜅ(A_0, A_1);
							num2 = 63;
							continue;
						case 14:
							this.ᜀ(A_0, A_1.Border);
							num2 = 30;
							continue;
						case 15:
							goto IL_0DF2;
						case 16:
							A_1.Bold = this.ᜂ(A_0);
							this.ᜀ(A_1, 4, A_1.Bold);
							num2 = 51;
							continue;
						case 17:
							A_1.BoldBidi = this.ᜂ(A_0);
							this.ᜀ(A_1, 59, A_1.BoldBidi);
							num2 = 36;
							continue;
						case 18:
							A_1.AllCaps = this.ᜂ(A_0);
							this.ᜀ(A_1, 54, A_1.AllCaps);
							num2 = 25;
							continue;
						case 19:
							A_1.DoubleStrike = this.ᜂ(A_0);
							this.ᜀ(A_1, 14, A_1.DoubleStrike);
							num2 = 39;
							continue;
						case 20:
							A_1.Hidden = this.ᜂ(A_0);
							this.ᜀ(A_1, 53, A_1.Hidden);
							num2 = 3;
							continue;
						case 21:
							A_1.IsSmallCaps = this.ᜂ(A_0);
							this.ᜀ(A_1, 55, A_1.IsSmallCaps);
							num2 = 32;
							continue;
						case 22:
							A_1.Engrave = this.ᜂ(A_0);
							this.ᜀ(A_1, 52, A_1.Engrave);
							num2 = 29;
							continue;
						case 23:
							A_1.Emboss = this.ᜂ(A_0);
							this.ᜀ(A_1, 51, A_1.Emboss);
							num2 = 28;
							continue;
						case 24:
							A_1.Italic = this.ᜂ(A_0);
							this.ᜀ(A_1, 5, A_1.Italic);
							num2 = 62;
							continue;
						case 25:
							A_1.ItalicBidi = this.ᜂ(A_0);
							this.ᜀ(A_1, 60, A_1.ItalicBidi);
							num2 = 73;
							continue;
						case 26:
							A_1.IsStrikeout = this.ᜂ(A_0);
							this.ᜀ(A_1, 6, A_1.IsStrikeout);
							num2 = 57;
							continue;
						case 27:
							A_1.IsShadow = this.ᜂ(A_0);
							this.ᜀ(A_1, 50, A_1.IsShadow);
							num2 = 54;
							continue;
						case 28:
							A_1.IsNoProof = this.ᜂ(A_0);
							this.ᜀ(A_1, 79, A_1.IsNoProof);
							num2 = 4;
							continue;
						case 29:
							A_1.IsWebHidden = this.ᜂ(A_0);
							this.ᜀ(A_1, 125, A_1.IsWebHidden);
							num2 = 31;
							continue;
						case 30:
							A_1.Bidi = this.ᜂ(A_0);
							this.ᜀ(A_1, 58, A_1.Bidi);
							num2 = 74;
							continue;
						case 31:
							A_1.IsDeleteRevision = true;
							num2 = 77;
							continue;
						case 32:
							A_1.IsInsertRevision = true;
							num2 = 58;
							continue;
						case 33:
							A_1.AllowContextualAlternates = this.ᜀ(A_0, ClipboardData.b("ᱳɵ౷\u0a79䙻兽꽿\uf181\ue783\uee85\ued87\ue789\ued8bﶍ뺏ﾑﶓ\uf595\uea97\uf599\uef9b\uf19d욟횡誣얥잧잩莫솭횯풱\uddb3햵\uddb7閹쮻톽늿ꛁ\uebc3\uf4c5\uf8c7\ufbc9ﳋ\ue1cd\ua7cf뷑ꛓ닕뗗뛙", num));
							num2 = 82;
							continue;
						case 34:
							this.ᜊ(A_0, A_1);
							num2 = 2;
							continue;
						case 35:
							this.ᜉ(A_0, A_1);
							num2 = 46;
							continue;
						case 36:
							this.ᜈ(A_0, A_1);
							num2 = 76;
							continue;
						case 37:
							this.ᜇ(A_0, A_1);
							num2 = 72;
							continue;
						default:
							num2 = 9;
							continue;
						}
						break;
					}
					case 76:
						goto IL_0748;
					case 77:
						goto IL_0748;
					case 78:
						goto IL_0748;
					case 79:
						goto IL_01B3;
					case 80:
						goto IL_0748;
					case 81:
					{
						string attribute2;
						A_1.TextColor = this.ᜃ(attribute2);
						num2 = 69;
						continue;
					}
					case 82:
						goto IL_0748;
					case 83:
						if (A_1 == null)
						{
							num2 = 26;
							continue;
						}
						num2 = 67;
						continue;
					case 84:
					{
						float num5;
						A_1.CharacterSpacing = num5;
						num2 = 60;
						continue;
					}
					case 85:
					{
						float num5;
						if (num5 != 3.4028235E+38f)
						{
							num2 = 84;
							continue;
						}
						goto IL_0748;
					}
					}
					break;
					IL_036C:
					this.ᜀ(A_0);
					num2 = 17;
					continue;
					IL_03F7:
					num2 = 11;
					continue;
					IL_0453:
					num2 = 16;
					continue;
					IL_0748:
					num2 = 12;
					continue;
					IL_0DF2:
					this.ᜆ(A_0, A_1);
					num2 = 61;
					continue;
					IL_0FD0:
					num2 = 15;
				}
			}
			IL_01B3:
			throw new XmlException(ClipboardData.b("♳\u0375ᙷ婹౻౽\uef7f\uf281\ue183\uf485ﲇ\ue389\ue98bﶍ", num));
			IL_073B:
			if (true)
			{
			}
			throw new ArgumentException(ClipboardData.b("㝳ṵ\u1977ࡹᵻᵽ\uf47f\ue781\uf683ꚅ캇\ue589ﺋ\ue38d\uf18f\ue691", num));
			IL_1006:
			this.ᜀ(A_1);
			return;
		}
	}

	// Token: 0x06001F73 RID: 8051 RVA: 0x00210278 File Offset: 0x0020F278
	private void ᜊ(XmlReader A_0, CharacterFormat A_1)
	{
		int num = 3;
		for (;;)
		{
			string attribute = A_0.GetAttribute(ClipboardData.b("Ὠ੪Ŭ", num), ClipboardData.b("ŨὪᥬὮ䭰屲婴Ѷ\u1a78፺\u187cቾ\ue080\uf082ꮄ\uea86\ue088\ue88aﾌ\ue08e\ue290ﲒ\uf394\ue396래\uf89a\uf29c\uf29e躠첢쎤솦삨좪좬肮우\udcb2잴펶隸覺趼躾\uf1c0\uecc2닄\ua8c6믈꿊ꃌꏎ", num));
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 6;
					continue;
				case 1:
					goto IL_0127;
				case 2:
					return;
				case 3:
				{
					string text;
					int num3;
					if (spr᧓.ᝪ.TryGetValue(text, out num3))
					{
						num2 = 0;
						continue;
					}
					return;
				}
				case 4:
				{
					string text;
					if ((text = attribute) != null)
					{
						goto IL_006C;
					}
					return;
				}
				case 5:
					num2 = 7;
					continue;
				case 6:
				{
					int num3;
					switch (num3)
					{
					case 0:
						goto IL_00DD;
					case 1:
						goto IL_01BC;
					case 2:
						goto IL_012C;
					case 3:
						goto IL_01C4;
					case 4:
						goto IL_01DD;
					case 5:
						goto IL_00D5;
					case 6:
						goto IL_0082;
					case 7:
						goto IL_0362;
					case 8:
						goto IL_01D5;
					case 9:
						goto IL_0079;
					case 10:
						goto IL_00C3;
					case 11:
						goto IL_01CC;
					case 12:
						goto IL_008B;
					case 13:
						goto IL_00EF;
					case 14:
						goto IL_00CC;
					case 15:
						A_1.LigaturesType = LigatureType.All;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_006C;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					default:
						num2 = 2;
						continue;
					}
					break;
				}
				case 7:
					if (spr᧓.ᝪ == null)
					{
						num2 = 8;
						continue;
					}
					goto IL_0094;
				case 8:
					spr᧓.ᝪ = new Dictionary<string, int>(16)
					{
						{
							ClipboardData.b("ݨѪ\u036c੮", num),
							0
						},
						{
							ClipboardData.b("\u1a68Ὢ౬Ůᕰቲݴ፶", num),
							1
						},
						{
							ClipboardData.b("੨Ѫ\u036c\u1b6eᑰ୲Ŵɶᡸ\u177a", num),
							2
						},
						{
							ClipboardData.b("\u1a68Ὢ౬Ůᕰቲݴ፶㩸ᑺ፼\u0b7e\ue480ﮂ\uf184\uf286\ue888\ue78a", num),
							3
						},
						{
							ClipboardData.b("ŨɪṬ\u1b6eṰŲᱴᑶᡸ\u177a", num),
							4
						},
						{
							ClipboardData.b("\u1a68Ὢ౬Ůᕰቲݴ፶ㅸቺ\u0e7c\u0b7e\uee80\uf182\uec84\ue486\ue888\ue78a", num),
							5
						},
						{
							ClipboardData.b("੨Ѫ\u036c\u1b6eᑰ୲Ŵɶᡸ\u177a㕼ᙾ\uf280\uf782\uea84\uf586\ue088\ue88a\uec8c\ue38e", num),
							6
						},
						{
							ClipboardData.b("\u1a68Ὢ౬Ůᕰቲݴ፶㩸ᑺ፼\u0b7e\ue480ﮂ\uf184\uf286\ue888\ue78a얌\ue68e\ue290\ue792杖\ue596\uf098\uf89aﲜ\uf39e", num),
							7
						},
						{
							ClipboardData.b("൨ɪṬ౮ͰᙲŴṶᙸᕺᱼ\u137e", num),
							8
						},
						{
							ClipboardData.b("\u1a68Ὢ౬Ůᕰቲݴ፶㵸ቺ\u0e7c᱾\uf380\ue682\uf184\uee86\ue688\ue58a\uec8c\ue38e", num),
							9
						},
						{
							ClipboardData.b("੨Ѫ\u036c\u1b6eᑰ୲Ŵɶᡸ\u177a㥼ᙾ\uf280\ue082\uf784\ue286ﶈ\ue28a\ue28c\ue18e\uf090ﾒ", num),
							10
						},
						{
							ClipboardData.b("\u1a68Ὢ౬Ůᕰቲݴ፶㩸ᑺ፼\u0b7e\ue480ﮂ\uf184\uf286\ue888\ue78a즌\ue68e\ue290\uf092\ue794\uf296\ued98\uf29a\uf29c\uf19e삠쾢", num),
							11
						},
						{
							ClipboardData.b("ŨɪṬ\u1b6eṰŲᱴᑶᡸ\u177a㥼ᙾ\uf280\ue082\uf784\ue286ﶈ\ue28a\ue28c\ue18e\uf090ﾒ", num),
							12
						},
						{
							ClipboardData.b("\u1a68Ὢ౬Ůᕰቲݴ፶ㅸቺ\u0e7c\u0b7e\uee80\uf182\uec84\ue486\ue888\ue78a즌\ue68e\ue290\uf092\ue794\uf296\ued98\uf29a\uf29c\uf19e삠쾢", num),
							13
						},
						{
							ClipboardData.b("੨Ѫ\u036c\u1b6eᑰ୲Ŵɶᡸ\u177a㕼ᙾ\uf280\uf782\uea84\uf586\ue088\ue88a\uec8c\ue38e햐朗\ue694\uf496\ueb98ﺚ\ue99c\uf69e캠춢쒤쮦", num),
							14
						},
						{
							ClipboardData.b("ࡨݪŬ", num),
							15
						}
					};
					if (true)
					{
					}
					num2 = 9;
					continue;
				case 9:
					goto IL_0094;
				}
				break;
				IL_006C:
				num2 = 5;
				continue;
				IL_0094:
				num2 = 3;
			}
		}
		IL_0079:
		A_1.LigaturesType = LigatureType.DefaultDiscretional;
		return;
		IL_0082:
		A_1.LigaturesType = LigatureType.ContextualHistorical;
		return;
		IL_008B:
		A_1.LigaturesType = LigatureType.HistoricalDiscretional;
		return;
		IL_00C3:
		A_1.LigaturesType = LigatureType.ContextualDiscretional;
		return;
		IL_00CC:
		A_1.LigaturesType = LigatureType.ContextualHistoricalDiscretional;
		return;
		IL_00D5:
		A_1.LigaturesType = LigatureType.DefaultHistorical;
		return;
		IL_00DD:
		A_1.LigaturesType = LigatureType.None;
		return;
		IL_00EF:
		A_1.LigaturesType = LigatureType.DefaultHistoricalDiscretional;
		return;
		IL_0127:
		return;
		IL_012C:
		A_1.LigaturesType = LigatureType.Contextual;
		return;
		IL_01BC:
		A_1.LigaturesType = LigatureType.Standard;
		return;
		IL_01C4:
		A_1.LigaturesType = LigatureType.DefaultContextual;
		return;
		IL_01CC:
		A_1.LigaturesType = LigatureType.DefaultContextualDiscretional;
		return;
		IL_01D5:
		A_1.LigaturesType = LigatureType.Discretional;
		return;
		IL_01DD:
		A_1.LigaturesType = LigatureType.Historical;
		return;
		IL_0362:
		A_1.LigaturesType = LigatureType.DefaultContextualHistorical;
	}

	// Token: 0x06001F74 RID: 8052 RVA: 0x002105F0 File Offset: 0x0020F5F0
	private void ᜉ(XmlReader A_0, CharacterFormat A_1)
	{
		int num = 13;
		for (;;)
		{
			if (true)
			{
			}
			string attribute = A_0.GetAttribute(ClipboardData.b("ղᑴ᭶", num), ClipboardData.b("\u1b72ŴͶॸ䅺剼偾\uf280\ue082\ued84\ue286\ue488\uea8aﺌꆎﲐ朗\uf694\ue596\uf698\ue89a\uf29c咽햠趢욤좦쒨蒪슬즮ힰ\udab2횴튶隸첺튼춾ꗀ\uecc2\uf7c4\uf7c6\uf8c8\ufbca\ue2cc룎뻐ꇒ뇔뫖뗘", num));
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					string text;
					if ((text = attribute) != null)
					{
						num2 = 7;
						continue;
					}
					return;
				}
				case 1:
					goto IL_00DF;
				case 2:
					return;
				case 3:
				{
					string text;
					if (!(text == ClipboardData.b("ὲᱴ\u1976ၸᕺ\u1a7c", num)))
					{
						num2 = 5;
						continue;
					}
					goto IL_0115;
				}
				case 4:
				{
					string text;
					if (!(text == ClipboardData.b("\u1772\u1074ᅶᡸ\u0e7aᅼ\u0b7e", num)))
					{
						num2 = 8;
						continue;
					}
					goto IL_007A;
				}
				case 5:
					goto IL_011D;
				case 6:
				{
					string text;
					if (!(text == ClipboardData.b("ᱲᥴ፶⩸\u0f7aѼ\u137e\ue480", num)))
					{
						num2 = 2;
						continue;
					}
					A_1.NumberFormType = NumberFormType.Old;
					num2 = 1;
					continue;
				}
				case 7:
					num2 = 4;
					continue;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_011D;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				}
				break;
				IL_011D:
				num2 = 6;
			}
		}
		IL_007A:
		A_1.NumberFormType = NumberFormType.Default;
		return;
		IL_00DF:
		return;
		IL_0115:
		A_1.NumberFormType = NumberFormType.Lining;
	}

	// Token: 0x06001F75 RID: 8053 RVA: 0x00210758 File Offset: 0x0020F758
	private void ᜈ(XmlReader A_0, CharacterFormat A_1)
	{
		int num = 3;
		for (;;)
		{
			string attribute = A_0.GetAttribute(ClipboardData.b("Ὠ੪Ŭ", num), ClipboardData.b("ŨὪᥬὮ䭰屲婴Ѷ\u1a78፺\u187cቾ\ue080\uf082ꮄ\uea86\ue088\ue88aﾌ\ue08e\ue290ﲒ\uf394\ue396래\uf89a\uf29c\uf29e躠첢쎤솦삨좪좬肮우\udcb2잴펶隸覺趼躾\uf1c0\uecc2닄\ua8c6믈꿊ꃌꏎ", num));
			int num2 = 6;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_011D;
					default:
						if (false)
						{
						}
						num2 = 5;
						continue;
					}
					break;
				case 1:
				{
					string text;
					if (!(text == ClipboardData.b("൨\u0e6a୬\u0e6eѰὲŴ", num)))
					{
						num2 = 0;
						continue;
					}
					goto IL_0072;
				}
				case 2:
					goto IL_00DF;
				case 3:
					return;
				case 4:
				{
					string text;
					if (!(text == ClipboardData.b("ᵨ੪ཬ\u1a6eᵰቲݴ", num)))
					{
						num2 = 3;
						continue;
					}
					A_1.NumberSpaceType = NumberSpaceType.Tabular;
					if (true)
					{
					}
					num2 = 2;
					continue;
				}
				case 5:
				{
					string text;
					if (!(text == ClipboardData.b("ᥨᥪɬὮṰŲŴṶᙸᕺᱼ\u137e", num)))
					{
						num2 = 8;
						continue;
					}
					goto IL_0115;
				}
				case 6:
				{
					string text;
					if ((text = attribute) != null)
					{
						num2 = 7;
						continue;
					}
					return;
				}
				case 7:
					num2 = 1;
					continue;
				case 8:
					goto IL_011D;
				}
				break;
				IL_011D:
				num2 = 4;
			}
		}
		IL_0072:
		A_1.NumberSpaceType = NumberSpaceType.Default;
		return;
		IL_00DF:
		return;
		IL_0115:
		A_1.NumberSpaceType = NumberSpaceType.Proportional;
	}

	// Token: 0x06001F76 RID: 8054 RVA: 0x002108C0 File Offset: 0x0020F8C0
	private void ᜇ(XmlReader A_0, CharacterFormat A_1)
	{
		int num = 8;
		int num2 = 9;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 13;
					continue;
				}
				goto IL_0200;
			}
			case 1:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 19;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0196;
				}
				if (false)
				{
				}
				A_0.Read();
				num2 = 8;
				continue;
			case 2:
				if (true)
				{
				}
				num2 = 0;
				continue;
			case 3:
				return;
			case 4:
				goto IL_0196;
			case 5:
				if (A_0.IsEmptyElement)
				{
					num2 = 12;
					continue;
				}
				A_0.Read();
				this.ᜀ(A_0);
				num2 = 18;
				continue;
			case 6:
				goto IL_0200;
			case 7:
			{
				string attribute = A_0.GetAttribute(ClipboardData.b("ݭᑯ", num), ClipboardData.b("٭ѯٱѳ䱵坷啹\u0f7bᵽ\ue87f\ue781\ue983\ue785ﮇꒉ\ue18b\ue78d\uf38f\ue091ﮓ\ue595\uf797ﲙ\ue89b낝쎟춡즣覥잧첩쪫잭펯ힱ鮳솵ힷ좹\ud8bb醽\uf2bf\uf2c1\uf5c3\uf6c5\ue7c7뷉ꏋ볍듏뿑룓", num));
				A_1.StylisticSetType = this.ᜋ(attribute);
				num2 = 6;
				continue;
			}
			case 8:
				goto IL_00C4;
			case 10:
			{
				string localName;
				if (localName == ClipboardData.b("ᵭѯୱᡳ፵⭷όࡻ", num))
				{
					num2 = 7;
					continue;
				}
				goto IL_0200;
			}
			case 11:
				goto IL_01FE;
			case 12:
				return;
			case 13:
				num2 = 10;
				continue;
			case 14:
				goto IL_0074;
			case 15:
				if (A_0.LocalName != ClipboardData.b("ᵭѯୱᡳή୷\u0e79ᕻᵽ퍿\ue781\uf083\uf585", num))
				{
					num2 = 11;
					continue;
				}
				num2 = 5;
				continue;
			case 16:
				if (!(A_0.LocalName != ClipboardData.b("ᵭѯୱᡳή୷\u0e79ᕻᵽ퍿\ue781\uf083\uf585", num)))
				{
					num2 = 3;
					continue;
				}
				num2 = 17;
				continue;
			case 17:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 2;
					continue;
				}
				goto IL_0200;
			case 18:
				goto IL_0196;
			case 19:
				num2 = 15;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 14;
				continue;
			}
			IL_00C4:
			num2 = 1;
			continue;
			IL_0196:
			num2 = 16;
			continue;
			IL_0200:
			A_0.Read();
			this.ᜀ(A_0);
			num2 = 4;
		}
		IL_0074:
		throw new Exception(ClipboardData.b("ᱭᕯ፱\u1073፵\u0a77婹ᕻൽꁿ\uec81\uf183\uea85\ue487", num));
		IL_01FE:
		throw new XmlException(ClipboardData.b("⭭\u086fɱᅳᕵ౷ό\u187b幽\uf87f\uef81\ue883ꚅﲇ\ueb89\ueb8b꺍늏\ue191\ue093\uef95\uf497\uf399\uef9b\uea9d즟송\uf7a3쎥\udca7\ud9a9身", num));
	}

	// Token: 0x06001F77 RID: 8055 RVA: 0x00210B60 File Offset: 0x0020FB60
	private StylisticSetType ᜋ(string A_0)
	{
		int num = 1;
		StylisticSetType stylisticSetType;
		for (;;)
		{
			IL_0090:
			stylisticSetType = StylisticSetType.Default;
			for (;;)
			{
				IL_0092:
				int num2 = 18;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return stylisticSetType;
					case 1:
						return stylisticSetType;
					case 2:
						goto IL_0100;
					case 3:
						return stylisticSetType;
					case 4:
						return stylisticSetType;
					case 5:
						return stylisticSetType;
					case 6:
						return stylisticSetType;
					case 7:
						return stylisticSetType;
					case 8:
						spr᧓.ᝫ = new Dictionary<string, int>(21)
						{
							{
								ClipboardData.b("坦", num),
								0
							},
							{
								ClipboardData.b("噦", num),
								1
							},
							{
								ClipboardData.b("啦", num),
								2
							},
							{
								ClipboardData.b("呦", num),
								3
							},
							{
								ClipboardData.b("卦", num),
								4
							},
							{
								ClipboardData.b("剦", num),
								5
							},
							{
								ClipboardData.b("兦", num),
								6
							},
							{
								ClipboardData.b("偦", num),
								7
							},
							{
								ClipboardData.b("彦", num),
								8
							},
							{
								ClipboardData.b("幦", num),
								9
							},
							{
								ClipboardData.b("噦奨", num),
								10
							},
							{
								ClipboardData.b("噦塨", num),
								11
							},
							{
								ClipboardData.b("噦孨", num),
								12
							},
							{
								ClipboardData.b("噦婨", num),
								13
							},
							{
								ClipboardData.b("噦嵨", num),
								14
							},
							{
								ClipboardData.b("噦屨", num),
								15
							},
							{
								ClipboardData.b("噦彨", num),
								16
							},
							{
								ClipboardData.b("噦幨", num),
								17
							},
							{
								ClipboardData.b("噦全", num),
								18
							},
							{
								ClipboardData.b("噦偨", num),
								19
							},
							{
								ClipboardData.b("啦奨", num),
								20
							}
						};
						num2 = 2;
						continue;
					case 9:
						return stylisticSetType;
					case 10:
					{
						int num3;
						if (spr᧓.ᝫ.TryGetValue(A_0, out num3))
						{
							num2 = 21;
							continue;
						}
						return stylisticSetType;
					}
					case 11:
						return stylisticSetType;
					case 12:
						return stylisticSetType;
					case 13:
						return stylisticSetType;
					case 14:
						return stylisticSetType;
					case 15:
						return stylisticSetType;
					case 16:
						return stylisticSetType;
					case 17:
						return stylisticSetType;
					case 18:
						if (A_0 != null)
						{
							num2 = 27;
							continue;
						}
						return stylisticSetType;
					case 19:
						return stylisticSetType;
					case 20:
						return stylisticSetType;
					case 21:
						num2 = 24;
						continue;
					case 22:
						num2 = 9;
						continue;
					case 23:
						return stylisticSetType;
					case 24:
					{
						int num3;
						switch (num3)
						{
						case 0:
							stylisticSetType = StylisticSetType.Default;
							num2 = 1;
							continue;
						case 1:
							stylisticSetType = StylisticSetType.StylisticSet01;
							num2 = 7;
							continue;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0092;
							default:
								if (false)
								{
								}
								stylisticSetType = StylisticSetType.StylisticSet02;
								num2 = 19;
								continue;
							}
							break;
						case 3:
							stylisticSetType = StylisticSetType.StylisticSet03;
							num2 = 20;
							continue;
						case 4:
							stylisticSetType = StylisticSetType.StylisticSet04;
							num2 = 14;
							continue;
						case 5:
							stylisticSetType = StylisticSetType.StylisticSet05;
							num2 = 25;
							continue;
						case 6:
							stylisticSetType = StylisticSetType.StylisticSet06;
							num2 = 26;
							continue;
						case 7:
							stylisticSetType = StylisticSetType.StylisticSet07;
							num2 = 17;
							continue;
						case 8:
							if (true)
							{
							}
							stylisticSetType = StylisticSetType.StylisticSet08;
							num2 = 30;
							continue;
						case 9:
							stylisticSetType = StylisticSetType.StylisticSet09;
							num2 = 15;
							continue;
						case 10:
							stylisticSetType = StylisticSetType.StylisticSet10;
							num2 = 16;
							continue;
						case 11:
							stylisticSetType = StylisticSetType.StylisticSet11;
							num2 = 13;
							continue;
						case 12:
							stylisticSetType = StylisticSetType.StylisticSet12;
							num2 = 4;
							continue;
						case 13:
							stylisticSetType = StylisticSetType.StylisticSet13;
							num2 = 29;
							continue;
						case 14:
							stylisticSetType = StylisticSetType.StylisticSet14;
							num2 = 12;
							continue;
						case 15:
							stylisticSetType = StylisticSetType.StylisticSet15;
							num2 = 23;
							continue;
						case 16:
							stylisticSetType = StylisticSetType.StylisticSet16;
							num2 = 0;
							continue;
						case 17:
							stylisticSetType = StylisticSetType.StylisticSet17;
							num2 = 11;
							continue;
						case 18:
							stylisticSetType = StylisticSetType.StylisticSet18;
							num2 = 5;
							continue;
						case 19:
							stylisticSetType = StylisticSetType.StylisticSet19;
							num2 = 3;
							continue;
						case 20:
							stylisticSetType = StylisticSetType.StylisticSet20;
							num2 = 6;
							continue;
						default:
							num2 = 22;
							continue;
						}
						break;
					}
					case 25:
						return stylisticSetType;
					case 26:
						return stylisticSetType;
					case 27:
						num2 = 28;
						continue;
					case 28:
						if (spr᧓.ᝫ == null)
						{
							num2 = 8;
							continue;
						}
						goto IL_0100;
					case 29:
						return stylisticSetType;
					case 30:
						return stylisticSetType;
					}
					goto IL_0090;
					IL_0100:
					num2 = 10;
				}
			}
		}
		return stylisticSetType;
	}

	// Token: 0x06001F78 RID: 8056 RVA: 0x0021108C File Offset: 0x0021008C
	private void ᜀ(CharacterFormat A_0)
	{
		int num = 17;
		int num2 = 20;
		for (;;)
		{
			FontStyle fontStyle;
			string text;
			string text2;
			Font font;
			switch (num2)
			{
			case 0:
				num2 = 5;
				continue;
			case 1:
				fontStyle |= FontStyle.Italic;
				num2 = 7;
				continue;
			case 2:
				if (A_0.HasValue(4))
				{
					num2 = 0;
					continue;
				}
				goto IL_01E5;
			case 3:
				fontStyle |= FontStyle.Strikeout;
				goto IL_020D;
			case 4:
				if (A_0.IsStrikeout)
				{
					num2 = 3;
					continue;
				}
				goto IL_022B;
			case 5:
				if (A_0.Bold)
				{
					num2 = 30;
					continue;
				}
				goto IL_01E5;
			case 6:
				return;
			case 7:
				goto IL_01BE;
			case 8:
				if (A_0.HasValue(7))
				{
					num2 = 11;
					continue;
				}
				goto IL_031D;
			case 9:
				if (A_0.HasValue(6))
				{
					num2 = 13;
					continue;
				}
				goto IL_022B;
			case 10:
				return;
			case 11:
				num2 = 19;
				continue;
			case 12:
				text = null;
				goto IL_0266;
			case 13:
				num2 = 4;
				continue;
			case 14:
				goto IL_011A;
			case 15:
				if (A_0.Italic)
				{
					num2 = 1;
					continue;
				}
				goto IL_01BE;
			case 16:
				A_0.Italic = true;
				num2 = 14;
				continue;
			case 17:
				text = A_0.ᜇ(68);
				goto IL_0266;
			case 18:
				fontStyle |= FontStyle.Underline;
				num2 = 26;
				continue;
			case 19:
				if (A_0.UnderlineStyle != UnderlineStyle.None)
				{
					num2 = 18;
					continue;
				}
				goto IL_031D;
			case 21:
				goto IL_01E5;
			case 22:
				if (text2 == ClipboardData.b("㩶ᙸᕺቼ\u0b7e\uf880\uf382\ue084Ꞇ쪈\ue48aﾌﲎ\uf890\ue592\uf494", num))
				{
					num2 = 16;
					continue;
				}
				goto IL_011A;
			case 23:
				if (!this.ᜄ.UsedFontNames.Contains(font))
				{
					num2 = 28;
					continue;
				}
				return;
			case 24:
				goto IL_022B;
			case 25:
				num2 = 12;
				continue;
			case 26:
				goto IL_031D;
			case 27:
				if (A_0.HasValue(5))
				{
					num2 = 31;
					continue;
				}
				goto IL_01BE;
			case 28:
				this.ᜄ.UsedFontNames.Add(font);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_020D;
				default:
					if (false)
					{
					}
					num2 = 10;
					continue;
				}
				break;
			case 29:
				if (string.IsNullOrEmpty(text2))
				{
					num2 = 6;
					continue;
				}
				num2 = 22;
				continue;
			case 30:
				if (true)
				{
				}
				fontStyle |= FontStyle.Bold;
				num2 = 21;
				continue;
			case 31:
				num2 = 15;
				continue;
			}
			if (!A_0.HasValue(68))
			{
				num2 = 25;
				continue;
			}
			num2 = 17;
			continue;
			IL_011A:
			fontStyle = FontStyle.Regular;
			num2 = 2;
			continue;
			IL_01BE:
			num2 = 8;
			continue;
			IL_01E5:
			num2 = 27;
			continue;
			IL_020D:
			num2 = 24;
			continue;
			IL_022B:
			font = spr\u215C.ᜀ(text2, 11f, fontStyle);
			num2 = 23;
			continue;
			IL_0266:
			text2 = text;
			num2 = 29;
			continue;
			IL_031D:
			num2 = 9;
		}
	}

	// Token: 0x06001F79 RID: 8057 RVA: 0x002113E0 File Offset: 0x002103E0
	private void ᜀ(FormatBase A_0, short A_1, bool A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				byte b = 0;
				int num = 11;
				for (;;)
				{
					byte b2;
					byte b3;
					byte b4;
					switch (num)
					{
					case 0:
					{
						CharacterFormat characterFormat;
						if (characterFormat != null)
						{
							num = 7;
							continue;
						}
						goto IL_0104;
					}
					case 1:
					{
						Style style;
						if (style.CharacterFormat.HasValue((int)A_1))
						{
							num = 26;
							continue;
						}
						goto IL_0127;
					}
					case 2:
						b2 = 128;
						goto IL_0275;
					case 3:
						b3 = 129;
						goto IL_02CA;
					case 4:
					{
						bool flag;
						if (A_2 != flag)
						{
							num = 23;
							continue;
						}
						num = 2;
						continue;
					}
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01F1;
						default:
							if (false)
							{
							}
							num = 22;
							continue;
						}
						break;
					case 6:
						goto IL_0297;
					case 7:
						num = 16;
						continue;
					case 8:
					{
						CharacterFormat characterFormat;
						bool flag = (bool)characterFormat.ᜃ((int)A_1);
						num = 4;
						continue;
					}
					case 9:
						goto IL_0297;
					case 10:
					{
						Style style;
						if (style != null)
						{
							num = 21;
							continue;
						}
						goto IL_0127;
					}
					case 11:
						if (!(A_0.OwnerBase is ListLevel))
						{
							num = 20;
							continue;
						}
						goto IL_0297;
					case 12:
						if (true)
						{
						}
						b3 = 128;
						goto IL_02CA;
					case 13:
						num = 3;
						continue;
					case 14:
						b2 = 129;
						goto IL_0275;
					case 15:
						if (!A_2)
						{
							num = 5;
							continue;
						}
						num = 19;
						continue;
					case 16:
					{
						CharacterFormat characterFormat;
						if (characterFormat.HasValue((int)A_1))
						{
							num = 8;
							continue;
						}
						goto IL_0104;
					}
					case 17:
						goto IL_0297;
					case 18:
						A_0.ᜀ(A_1, b);
						num = 27;
						continue;
					case 19:
						b4 = 129;
						goto IL_0266;
					case 20:
					{
						CharacterFormat characterFormat2 = A_0 as CharacterFormat;
						Style style = this.ᜄ.Styles.FindByName(characterFormat2.CharStyleName);
						CharacterFormat characterFormat = A_0.BaseFormat as CharacterFormat;
						bool flag = false;
						num = 10;
						continue;
					}
					case 21:
						goto IL_01F1;
					case 22:
						b4 = 128;
						goto IL_0266;
					case 23:
						num = 14;
						continue;
					case 24:
					{
						bool flag;
						if (A_2 != flag)
						{
							num = 13;
							continue;
						}
						num = 12;
						continue;
					}
					case 25:
						if (b != 0)
						{
							num = 18;
							continue;
						}
						return;
					case 26:
					{
						Style style;
						bool flag = (bool)style.CharacterFormat.ᜃ((int)A_1);
						num = 24;
						continue;
					}
					case 27:
						return;
					}
					break;
					IL_0104:
					num = 15;
					continue;
					IL_0127:
					num = 0;
					continue;
					IL_01F1:
					num = 1;
					continue;
					IL_0266:
					b = b4;
					num = 6;
					continue;
					IL_0275:
					b = b2;
					num = 9;
					continue;
					IL_0297:
					num = 25;
					continue;
					IL_02CA:
					b = b3;
					num = 17;
				}
			}
			return;
		}
	}

	// Token: 0x06001F7A RID: 8058 RVA: 0x002116F8 File Offset: 0x002106F8
	private void ᜆ(XmlReader A_0, CharacterFormat A_1)
	{
		A_1.IsChangedFormat = true;
		CharacterFormat characterFormat = new CharacterFormat(this.ᜄ);
		if (A_0.IsEmptyElement)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			}
			if (false)
			{
			}
			return;
		}
		if (true)
		{
		}
		A_0.Read();
		this.ᜀ(A_0);
		this.ᜋ(A_0, characterFormat);
		spr\u1CC1 spr_u1CC = new spr\u1CC1(10883);
		spr_u1CC.ᜁ(true);
		A_1.Sprms.ᜆ(spr_u1CC);
		A_1.Sprms.ᜂ().Reverse();
	}

	// Token: 0x06001F7B RID: 8059 RVA: 0x00211798 File Offset: 0x00210798
	private void ᜀ(XmlReader A_0, Border A_1)
	{
		int num = 18;
		for (;;)
		{
			A_1.IsRead = true;
			string text = A_0.GetAttribute(ClipboardData.b("୷y", num), ClipboardData.b("ၷ\u0e79ࡻ\u0e7d멿궁ꮃ\uf585\ueb87\ue289\ue98b\ue38d\uf18f\ue191몓秊\ue897ﾙ\uf29b\ue69d춟캡슣즥\udaa7잩춫\udaad쎯鲱\udbb3쒵\udfb7閹쮻톽늿ꛁ듃듅Ꟈ꧉꧋뷍ꏏ믑뫓뇕뗗뛙\uf3db\uecdd탟틡틣짥藧诩藫胭", num));
			int num2 = 9;
			for (;;)
			{
				string attribute;
				switch (num2)
				{
				case 0:
					if (A_1.LineWidth == 0f)
					{
						num2 = 10;
						continue;
					}
					goto IL_042C;
				case 1:
					goto IL_01F6;
				case 2:
					if (text == null)
					{
						goto IL_011F;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_021C;
					default:
						if (false)
						{
						}
						num2 = 8;
						continue;
					}
					break;
				case 3:
					goto IL_00D7;
				case 4:
					if (text != null)
					{
						num2 = 29;
						continue;
					}
					goto IL_01F6;
				case 5:
					num2 = 20;
					continue;
				case 6:
					num2 = 23;
					continue;
				case 7:
					goto IL_0301;
				case 8:
					A_1.BorderType = this.ᜀ(text, A_1);
					A_1.IsChanged = true;
					num2 = 12;
					continue;
				case 9:
					if (text != null)
					{
						num2 = 15;
						continue;
					}
					goto IL_0196;
				case 10:
					goto IL_021C;
				case 11:
					num2 = 0;
					continue;
				case 12:
					goto IL_011F;
				case 13:
					if (text != null)
					{
						num2 = 24;
						continue;
					}
					goto IL_0306;
				case 14:
					if (attribute != null)
					{
						num2 = 28;
						continue;
					}
					goto IL_0256;
				case 15:
					A_1.LineWidth = float.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture) / 8f;
					A_1.IsChanged = true;
					num2 = 17;
					continue;
				case 16:
					goto IL_0256;
				case 17:
					goto IL_0196;
				case 18:
					num2 = 27;
					continue;
				case 19:
					if (A_1.BorderType == BorderStyle.None)
					{
						num2 = 18;
						continue;
					}
					goto IL_042C;
				case 20:
					if (!(text == ClipboardData.b("䥷", num)))
					{
						num2 = 6;
						continue;
					}
					goto IL_00D7;
				case 21:
					goto IL_0306;
				case 22:
					if (!(text == ClipboardData.b("\u1777ᑹ", num)))
					{
						num2 = 5;
						continue;
					}
					goto IL_00D7;
				case 23:
					if (text == ClipboardData.b("౷ࡹॻ᭽", num))
					{
						num2 = 3;
						continue;
					}
					goto IL_01F6;
				case 24:
					A_1.Space = float.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
					num2 = 21;
					continue;
				case 25:
					if (A_1.Color == Color.Black)
					{
						num2 = 26;
						continue;
					}
					goto IL_042C;
				case 26:
					A_1.BorderType = BorderStyle.Single;
					A_1.LineWidth = 0.5f;
					num2 = 7;
					continue;
				case 27:
					if (!A_1.HasNoneStyle)
					{
						num2 = 11;
						continue;
					}
					goto IL_042C;
				case 28:
					A_1.Color = this.ᜃ(attribute);
					A_1.IsChanged = true;
					num2 = 16;
					continue;
				case 29:
					num2 = 22;
					continue;
				}
				break;
				IL_00D7:
				A_1.Shadow = true;
				num2 = 1;
				continue;
				IL_011F:
				if (true)
				{
				}
				text = A_0.GetAttribute(ClipboardData.b("୷\u0a79ᵻᵽ\ue57f", num), ClipboardData.b("ၷ\u0e79ࡻ\u0e7d멿궁ꮃ\uf585\ueb87\ue289\ue98b\ue38d\uf18f\ue191몓秊\ue897ﾙ\uf29b\ue69d춟캡슣즥\udaa7잩춫\udaad쎯鲱\udbb3쒵\udfb7閹쮻톽늿ꛁ듃듅Ꟈ꧉꧋뷍ꏏ믑뫓뇕뗗뛙\uf3db\uecdd탟틡틣짥藧诩藫胭", num));
				num2 = 13;
				continue;
				IL_0196:
				text = A_0.GetAttribute(ClipboardData.b("\u0e77᭹ၻ", num), ClipboardData.b("ၷ\u0e79ࡻ\u0e7d멿궁ꮃ\uf585\ueb87\ue289\ue98b\ue38d\uf18f\ue191몓秊\ue897ﾙ\uf29b\ue69d춟캡슣즥\udaa7잩춫\udaad쎯鲱\udbb3쒵\udfb7閹쮻톽늿ꛁ듃듅Ꟈ꧉꧋뷍ꏏ믑뫓뇕뗗뛙\uf3db\uecdd탟틡틣짥藧诩藫胭", num));
				num2 = 2;
				continue;
				IL_01F6:
				num2 = 19;
				continue;
				IL_021C:
				num2 = 25;
				continue;
				IL_0256:
				text = A_0.GetAttribute(ClipboardData.b("୷ቹᵻ\u1a7d\uef7f\uf581", num), ClipboardData.b("ၷ\u0e79ࡻ\u0e7d멿궁ꮃ\uf585\ueb87\ue289\ue98b\ue38d\uf18f\ue191몓秊\ue897ﾙ\uf29b\ue69d춟캡슣즥\udaa7잩춫\udaad쎯鲱\udbb3쒵\udfb7閹쮻톽늿ꛁ듃듅Ꟈ꧉꧋뷍ꏏ믑뫓뇕뗗뛙\uf3db\uecdd탟틡틣짥藧诩藫胭", num));
				num2 = 4;
				continue;
				IL_0306:
				attribute = A_0.GetAttribute(ClipboardData.b("᭷ᕹၻᅽ\uf27f", num), ClipboardData.b("ၷ\u0e79ࡻ\u0e7d멿궁ꮃ\uf585\ueb87\ue289\ue98b\ue38d\uf18f\ue191몓秊\ue897ﾙ\uf29b\ue69d춟캡슣즥\udaa7잩춫\udaad쎯鲱\udbb3쒵\udfb7閹쮻톽늿ꛁ듃듅Ꟈ꧉꧋뷍ꏏ믑뫓뇕뗗뛙\uf3db\uecdd탟틡틣짥藧诩藫胭", num));
				num2 = 14;
			}
		}
		IL_0301:
		IL_042C:
		A_1.IsRead = false;
	}

	// Token: 0x06001F7C RID: 8060 RVA: 0x00211BD8 File Offset: 0x00210BD8
	private void ᜀ(XmlReader A_0, Border A_1, IDocumentObject A_2)
	{
		int num = 4;
		for (;;)
		{
			A_1.IsRead = true;
			string text = A_0.GetAttribute(ClipboardData.b("ᥩᙫ", num), ClipboardData.b("ɩᡫ\u1a6do䡱孳奵୷\u1979ᑻ᭽\ued7f\ue381\uf783ꢅ\ue787憎\ue98b\ue08d\ue88fﾑ\uf893\uf095\uf797\ue899\uf19bﾝ풟톡誣즥\udaa7충莫\ud9ad\udfaf삱킳욵쪷햹\udfbb\udbbd뎿뇁귃\ua8c5꿇Ꟊꃋ\ue1cd\ue2cf\ue2d1\ue4d3\ue0d5\uf7d7럙뷛럝軟", num));
			int num2 = 26;
			for (;;)
			{
				string attribute;
				switch (num2)
				{
				case 0:
					if (text == ClipboardData.b("ṩṫ\u1b6dᕯ", num))
					{
						num2 = 19;
						continue;
					}
					goto IL_01EE;
				case 1:
					if (!(text == ClipboardData.b("孩", num)))
					{
						num2 = 21;
						continue;
					}
					goto IL_00D7;
				case 2:
					if (!(text == ClipboardData.b("թɫ", num)))
					{
						num2 = 5;
						continue;
					}
					goto IL_00D7;
				case 3:
					if (attribute != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_0256;
				case 4:
					A_1.Color = this.ᜃ(attribute);
					A_1.IsChanged = true;
					num2 = 16;
					continue;
				case 5:
					num2 = 1;
					continue;
				case 6:
					if (!A_1.HasNoneStyle)
					{
						num2 = 17;
						continue;
					}
					goto IL_0432;
				case 7:
					A_1.BorderType = BorderStyle.Single;
					A_1.LineWidth = 0.5f;
					num2 = 18;
					continue;
				case 8:
					goto IL_021C;
				case 9:
					if (text == null)
					{
						goto IL_011F;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_021C;
					default:
						if (false)
						{
						}
						num2 = 13;
						continue;
					}
					break;
				case 10:
					num2 = 6;
					continue;
				case 11:
					if (A_1.Color == Color.Black)
					{
						num2 = 7;
						continue;
					}
					goto IL_0432;
				case 12:
					if (text != null)
					{
						num2 = 28;
						continue;
					}
					goto IL_01EE;
				case 13:
					A_1.BorderType = this.ᜀ(text, A_1);
					A_1.IsChanged = true;
					num2 = 29;
					continue;
				case 14:
					A_1.LineWidth = float.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture) / 8f;
					A_1.IsChanged = true;
					num2 = 15;
					continue;
				case 15:
					goto IL_018E;
				case 16:
					goto IL_0256;
				case 17:
					num2 = 20;
					continue;
				case 18:
					goto IL_0307;
				case 19:
					goto IL_00D7;
				case 20:
					if (A_1.LineWidth == 0f)
					{
						num2 = 8;
						continue;
					}
					goto IL_0432;
				case 21:
					num2 = 0;
					continue;
				case 22:
					if (text != null)
					{
						num2 = 24;
						continue;
					}
					goto IL_030C;
				case 23:
					goto IL_030C;
				case 24:
					A_1.Space = float.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture) / 20f;
					num2 = 23;
					continue;
				case 25:
					goto IL_01EE;
				case 26:
					if (text != null)
					{
						num2 = 14;
						continue;
					}
					goto IL_018E;
				case 27:
					if (true)
					{
					}
					if (A_1.BorderType == BorderStyle.None)
					{
						num2 = 10;
						continue;
					}
					goto IL_0432;
				case 28:
					num2 = 2;
					continue;
				case 29:
					goto IL_011F;
				}
				break;
				IL_00D7:
				A_1.Shadow = true;
				num2 = 25;
				continue;
				IL_011F:
				text = A_0.GetAttribute(ClipboardData.b("ᥩᱫ\u0f6d፯\u1771", num), ClipboardData.b("ɩᡫ\u1a6do䡱孳奵୷\u1979ᑻ᭽\ued7f\ue381\uf783ꢅ\ue787憎\ue98b\ue08d\ue88fﾑ\uf893\uf095\uf797\ue899\uf19bﾝ풟톡誣즥\udaa7충莫\ud9ad\udfaf삱킳욵쪷햹\udfbb\udbbd뎿뇁귃\ua8c5꿇Ꟊꃋ\ue1cd\ue2cf\ue2d1\ue4d3\ue0d5\uf7d7럙뷛럝軟", num));
				num2 = 22;
				continue;
				IL_018E:
				text = A_0.GetAttribute(ClipboardData.b("ᱩ൫ɭ", num), ClipboardData.b("ɩᡫ\u1a6do䡱孳奵୷\u1979ᑻ᭽\ued7f\ue381\uf783ꢅ\ue787憎\ue98b\ue08d\ue88fﾑ\uf893\uf095\uf797\ue899\uf19bﾝ풟톡誣즥\udaa7충莫\ud9ad\udfaf삱킳욵쪷햹\udfbb\udbbd뎿뇁귃\ua8c5꿇Ꟊꃋ\ue1cd\ue2cf\ue2d1\ue4d3\ue0d5\uf7d7럙뷛럝軟", num));
				num2 = 9;
				continue;
				IL_01EE:
				num2 = 27;
				continue;
				IL_021C:
				num2 = 11;
				continue;
				IL_0256:
				text = A_0.GetAttribute(ClipboardData.b("ᥩѫ\u0f6dᑯᵱͳ", num), ClipboardData.b("ɩᡫ\u1a6do䡱孳奵୷\u1979ᑻ᭽\ued7f\ue381\uf783ꢅ\ue787憎\ue98b\ue08d\ue88fﾑ\uf893\uf095\uf797\ue899\uf19bﾝ풟톡誣즥\udaa7충莫\ud9ad\udfaf삱킳욵쪷햹\udfbb\udbbd뎿뇁귃\ua8c5꿇Ꟊꃋ\ue1cd\ue2cf\ue2d1\ue4d3\ue0d5\uf7d7럙뷛럝軟", num));
				num2 = 12;
				continue;
				IL_030C:
				attribute = A_0.GetAttribute(ClipboardData.b("३\u036bɭὯq", num), ClipboardData.b("ɩᡫ\u1a6do䡱孳奵୷\u1979ᑻ᭽\ued7f\ue381\uf783ꢅ\ue787憎\ue98b\ue08d\ue88fﾑ\uf893\uf095\uf797\ue899\uf19bﾝ풟톡誣즥\udaa7충莫\ud9ad\udfaf삱킳욵쪷햹\udfbb\udbbd뎿뇁귃\ua8c5꿇Ꟊꃋ\ue1cd\ue2cf\ue2d1\ue4d3\ue0d5\uf7d7럙뷛럝軟", num));
				num2 = 3;
			}
		}
		IL_0307:
		IL_0432:
		A_1.IsRead = false;
	}

	// Token: 0x06001F7D RID: 8061 RVA: 0x00212020 File Offset: 0x00211020
	private BorderStyle ᜀ(string A_0, Border A_1)
	{
		BorderStyle borderStyle;
		for (;;)
		{
			borderStyle = this.ᜊ(A_0);
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return borderStyle;
				case 1:
					A_1.HasNoneStyle = true;
					goto IL_005E;
				case 2:
					if (borderStyle != BorderStyle.None)
					{
						return borderStyle;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005E;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				}
				break;
				IL_005E:
				if (true)
				{
				}
				num = 0;
			}
		}
		return borderStyle;
	}

	// Token: 0x06001F7E RID: 8062 RVA: 0x002120A0 File Offset: 0x002110A0
	private BorderStyle ᜊ(string A_0)
	{
		int num = 17;
		BorderStyle borderStyle;
		for (;;)
		{
			borderStyle = BorderStyle.None;
			int num2 = 30;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_027F;
				case 1:
					goto IL_01F1;
				case 2:
					goto IL_023A;
				case 3:
					goto IL_0362;
				case 4:
					goto IL_0216;
				case 5:
					goto IL_02EF;
				case 6:
					num2 = 15;
					continue;
				case 7:
					goto IL_0314;
				case 8:
					goto IL_01CB;
				case 9:
					if (spr᧓.ᝬ == null)
					{
						if (true)
						{
						}
						num2 = 31;
						continue;
					}
					goto IL_0362;
				case 10:
					goto IL_0337;
				case 11:
					num2 = 9;
					continue;
				case 12:
					goto IL_0104;
				case 13:
					goto IL_01DE;
				case 14:
					goto IL_0117;
				case 15:
					goto IL_0324;
				case 16:
					goto IL_02CA;
				case 17:
					goto IL_0292;
				case 18:
					goto IL_02DC;
				case 19:
					goto IL_02B7;
				case 20:
				{
					int num3;
					if (spr᧓.ᝬ.TryGetValue(A_0, out num3))
					{
						num2 = 23;
						continue;
					}
					return borderStyle;
				}
				case 21:
					return borderStyle;
				case 22:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E3;
					default:
						goto IL_06AD;
					}
					break;
				case 23:
					num2 = 37;
					continue;
				case 24:
					goto IL_039F;
				case 25:
					goto IL_02A4;
				case 26:
					goto IL_00DE;
				case 27:
					goto IL_00F1;
				case 28:
					goto IL_035D;
				case 29:
					goto IL_0687;
				case 30:
					if (A_0 != null)
					{
						num2 = 11;
						continue;
					}
					return borderStyle;
				case 31:
					spr᧓.ᝬ = new Dictionary<string, int>(32)
					{
						{
							ClipboardData.b("Ͷ\u0e78ቺ\u0e7c\u0b7e\ue480\ue782즄\uee86\ue788\uee8aﺌ뺎", num),
							0
						},
						{
							ClipboardData.b("Ͷ\u0b78ቺർ\u137e\ue480", num),
							1
						},
						{
							ClipboardData.b("፶ᡸࡺᕼⱾ\uec80\ue282\ue984\ueb86캈\uea8aﶌ", num),
							2
						},
						{
							ClipboardData.b("Ѷၸᕺ\u1a7c\u137e\ue480", num),
							3
						},
						{
							ClipboardData.b("፶ᙸ\u0f7aॼ\u1a7e\ue580", num),
							4
						},
						{
							ClipboardData.b("፶ᙸ\u0f7a㥼Ṿ\uf280\ueb82", num),
							5
						},
						{
							ClipboardData.b("፶ᙸ\u0f7a㥼ၾ\uf580잂\ue484\uf486\ue188", num),
							6
						},
						{
							ClipboardData.b("፶ᡸࡺᕼ\u1a7e\ue580", num),
							7
						},
						{
							ClipboardData.b("፶ᙸ\u0e7aὼ\u137e\ue480", num),
							8
						},
						{
							ClipboardData.b("Ͷᅸቺ፼⭾\ue980\uea82\ueb84", num),
							9
						},
						{
							ClipboardData.b("ͶᅸቺṼᑾ햀\ueb82\uec84\ue986\uda88\ue68a\uec8c\ue38e\ufd90풒\uf494\ue796", num),
							10
						},
						{
							ClipboardData.b("Ͷᅸቺ፼⭾\ue980\uea82\ue684\uec86\uda88\ue68a\uec8c\ue38e\ufd90풒\uf494\ue796", num),
							11
						},
						{
							ClipboardData.b("Ͷᅸቺ፼⭾\ue980\uea82\ue684\uec86\udd88\ue38a\ue48c\ue18e슐ﺒ\uf494ﮖ\uf598\udc9aﲜ\uef9e", num),
							12
						},
						{
							ClipboardData.b("ͶᅸቺṼᑾ쎀\ue682\uf184\uf086\uec88\uee8a\ue38c\udb8e戀朗ﮔ", num),
							13
						},
						{
							ClipboardData.b("Ͷᅸቺ፼⭾\ue980\uea82\ue684\uec86\udd88\ue38a\ue48c\ue18e\udc90\uf692\uf194ﺖ\uec98\uf69a\uda9cﺞ토", num),
							14
						},
						{
							ClipboardData.b("ͶᅸቺṼᑾ햀\ueb82\uec84\ue986", num),
							15
						},
						{
							ClipboardData.b("ͶᅸቺṼᑾ햀\ueb82\uec84\ue986쒈\uee8a\ue98c\ue68e\ue490ﺒ튔\uf696\ue998", num),
							16
						},
						{
							ClipboardData.b("Ͷᅸቺ፼⭾\ue980\uea82\ue684\uec86", num),
							17
						},
						{
							ClipboardData.b("Ͷᅸቺ፼⭾\ue980\uea82\ue684\uec86쒈\uee8a\ue98c\ue68e\ue490ﺒ튔\uf696\ue998", num),
							18
						},
						{
							ClipboardData.b("ͶᅸቺṼᑾ햀\ueb82\uec84\ue986얈\uea8aﾌ\ue88e\uf490풒\uf494\ue796", num),
							19
						},
						{
							ClipboardData.b("Ͷᅸቺ፼⭾\ue980\uea82\ue684\uec86얈\uea8aﾌ\ue88e\uf490풒\uf494\ue796", num),
							20
						},
						{
							ClipboardData.b("Ͷᅸቺ፼⭾\ue980\uea82\ue684\uec86\udd88\ue38a\ue48c\ue18e\udd90\uf292\ue794\uf096ﲘ\udc9aﲜ\uef9e", num),
							21
						},
						{
							ClipboardData.b("ͶᅸቺṼᑾ", num),
							22
						},
						{
							ClipboardData.b("vᡸൺ\u187c", num),
							23
						},
						{
							ClipboardData.b("፶ᙸ\u0e7aὼ\u137e\ue480풂\ue484\uf186\uec88", num),
							24
						},
						{
							ClipboardData.b("፶ᡸࡺᕼ㭾\uee80\uf782횄\uf386ﮈ\ue48a\ue68c\uea8e\uf590", num),
							25
						},
						{
							ClipboardData.b("Ͷᅸॺ\u187c\u1a7e얀욂\ueb84\ue086ﮈ\uea8aﮌ\uea8e", num),
							26
						},
						{
							ClipboardData.b("Ͷᅸॺ\u187c\u1a7e얀욂\ue884\ue586\ue688\uf88aﺌ", num),
							27
						},
						{
							ClipboardData.b("ᡶ౸\u0f7a\u0e7c\u1a7e\uf580", num),
							28
						},
						{
							ClipboardData.b("Ṷ\u1778ࡺ\u187c\u0b7e", num),
							29
						},
						{
							ClipboardData.b("\u1976ၸ\u177a", num),
							30
						},
						{
							ClipboardData.b("\u1976ᙸᕺ\u187c", num),
							31
						}
					};
					num2 = 3;
					continue;
				case 32:
					goto IL_034A;
				case 33:
					goto IL_0203;
				case 34:
					goto IL_0302;
				case 35:
					goto IL_0228;
				case 36:
					return borderStyle;
				case 37:
				{
					int num3;
					switch (num3)
					{
					case 0:
						borderStyle = BorderStyle.TwistedLines1;
						num2 = 0;
						continue;
					case 1:
						borderStyle = BorderStyle.Triple;
						num2 = 12;
						continue;
					case 2:
						borderStyle = BorderStyle.DashSmallGap;
						num2 = 17;
						continue;
					case 3:
						borderStyle = BorderStyle.Single;
						num2 = 33;
						continue;
					case 4:
						borderStyle = BorderStyle.Dot;
						num2 = 25;
						continue;
					case 5:
						borderStyle = BorderStyle.DotDash;
						num2 = 7;
						continue;
					case 6:
						borderStyle = BorderStyle.DotDotDash;
						num2 = 32;
						continue;
					case 7:
						borderStyle = BorderStyle.DashLargeGap;
						num2 = 18;
						continue;
					case 8:
						borderStyle = BorderStyle.Double;
						num2 = 2;
						continue;
					case 9:
					case 10:
						borderStyle = BorderStyle.ThinThinSmallGap;
						num2 = 5;
						continue;
					case 11:
						borderStyle = BorderStyle.ThinThickSmallGap;
						num2 = 28;
						continue;
					case 12:
						borderStyle = BorderStyle.ThinThickThinSmallGap;
						num2 = 22;
						continue;
					case 13:
					case 14:
						borderStyle = BorderStyle.ThickThickThinMediumGap;
						num2 = 1;
						continue;
					case 15:
					case 16:
						goto IL_00E3;
					case 17:
					case 18:
						borderStyle = BorderStyle.ThinThickMediumGap;
						num2 = 29;
						continue;
					case 19:
						borderStyle = BorderStyle.ThickThinLargeGap;
						num2 = 34;
						continue;
					case 20:
						borderStyle = BorderStyle.ThinThickLargeGap;
						num2 = 24;
						continue;
					case 21:
						borderStyle = BorderStyle.ThinThickThinLargeGap;
						num2 = 8;
						continue;
					case 22:
						borderStyle = BorderStyle.Thick;
						num2 = 26;
						continue;
					case 23:
						borderStyle = BorderStyle.Wave;
						num2 = 16;
						continue;
					case 24:
						borderStyle = BorderStyle.DoubleWave;
						num2 = 36;
						continue;
					case 25:
						borderStyle = BorderStyle.DashDotStroker;
						num2 = 10;
						continue;
					case 26:
						borderStyle = BorderStyle.Engrave3D;
						num2 = 14;
						continue;
					case 27:
						borderStyle = BorderStyle.Emboss3D;
						num2 = 4;
						continue;
					case 28:
						borderStyle = BorderStyle.Outset;
						num2 = 19;
						continue;
					case 29:
						borderStyle = BorderStyle.Inset;
						num2 = 13;
						continue;
					case 30:
						borderStyle = BorderStyle.Cleared;
						num2 = 21;
						continue;
					case 31:
						borderStyle = BorderStyle.None;
						num2 = 35;
						continue;
					default:
						num2 = 6;
						continue;
					}
					break;
				}
				}
				break;
				IL_00E3:
				borderStyle = BorderStyle.ThickThinMediumGap;
				num2 = 27;
				continue;
				IL_0362:
				num2 = 20;
			}
		}
		IL_00DE:
		IL_00F1:
		IL_0104:
		IL_0117:
		IL_01CB:
		IL_01DE:
		IL_01F1:
		IL_0203:
		IL_0216:
		IL_0228:
		IL_023A:
		IL_027F:
		IL_0292:
		IL_02A4:
		IL_02B7:
		IL_02CA:
		IL_02DC:
		IL_02EF:
		IL_0302:
		IL_0314:
		IL_0324:
		IL_0337:
		IL_034A:
		IL_035D:
		IL_039F:
		IL_0687:
		return borderStyle;
		IL_06AD:
		if (false)
		{
		}
		return borderStyle;
	}

	// Token: 0x06001F7F RID: 8063 RVA: 0x00212790 File Offset: 0x00211790
	private int ᜀ(Border A_0)
	{
		for (;;)
		{
			FormatBase formatBase = A_0.ParentFormat;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (formatBase is CharacterFormat)
					{
						num = 8;
						continue;
					}
					num = 6;
					continue;
				case 1:
					goto IL_00B6;
				case 2:
					return 20;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (formatBase != null)
						{
							num = 4;
							continue;
						}
						return 20;
					}
					break;
				case 4:
					num = 7;
					continue;
				case 5:
					formatBase = formatBase.ParentFormat;
					num = 1;
					continue;
				case 6:
					if (formatBase is Borders)
					{
						if (true)
						{
						}
						num = 5;
						continue;
					}
					goto IL_00B6;
				case 7:
					if (formatBase is ParagraphFormat)
					{
						num = 2;
						continue;
					}
					return 8;
				case 8:
					return 20;
				}
				break;
				IL_00B6:
				num = 3;
			}
		}
		return 20;
	}

	// Token: 0x06001F80 RID: 8064 RVA: 0x00212890 File Offset: 0x00211890
	private void ᜅ(XmlReader A_0, CharacterFormat A_1)
	{
		int num = 18;
		for (;;)
		{
			string attribute = A_0.GetAttribute(ClipboardData.b("ṷ፹ၻች", num), ClipboardData.b("ၷ\u0e79ࡻ\u0e7d멿궁ꮃ\uf585\ueb87\ue289\ue98b\ue38d\uf18f\ue191몓秊\ue897ﾙ\uf29b\ue69d춟캡슣즥\udaa7잩춫\udaad쎯鲱\udbb3쒵\udfb7閹쮻톽늿ꛁ듃듅Ꟈ꧉꧋뷍ꏏ믑뫓뇕뗗뛙\uf3db\uecdd탟틡틣짥藧诩藫胭", num));
			string attribute2 = A_0.GetAttribute(ClipboardData.b("\u0e77᭹ၻ", num), ClipboardData.b("ၷ\u0e79ࡻ\u0e7d멿궁ꮃ\uf585\ueb87\ue289\ue98b\ue38d\uf18f\ue191몓秊\ue897ﾙ\uf29b\ue69d춟캡슣즥\udaa7잩춫\udaad쎯鲱\udbb3쒵\udfb7閹쮻톽늿ꛁ듃듅Ꟈ꧉꧋뷍ꏏ믑뫓뇕뗗뛙\uf3db\uecdd탟틡틣짥藧诩藫胭", num));
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00D2;
				case 1:
					goto IL_012E;
				case 2:
					if (attribute == ClipboardData.b("\u1977\u0f79ࡻᅽ", num))
					{
						num2 = 0;
						continue;
					}
					A_1.TextBackgroundColor = this.ᜃ(attribute);
					num2 = 5;
					continue;
				case 3:
					if (attribute2 != null)
					{
						num2 = 6;
						continue;
					}
					goto IL_012E;
				case 4:
					goto IL_0139;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0139;
					default:
						goto IL_0126;
					}
					break;
				case 6:
					if (true)
					{
					}
					A_1.TextureStyle = this.ᜉ(attribute2);
					num2 = 1;
					continue;
				case 7:
					num2 = 2;
					continue;
				}
				break;
				IL_012E:
				num2 = 4;
				continue;
				IL_0139:
				if (attribute == null)
				{
					return;
				}
				num2 = 7;
			}
		}
		IL_00D2:
		A_1.TextBackgroundColor = Color.Empty;
		return;
		IL_0126:
		if (false)
		{
		}
	}

	// Token: 0x06001F81 RID: 8065 RVA: 0x002129EC File Offset: 0x002119EC
	private TextureStyle ᜉ(string A_0)
	{
		int num = 15;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_042B;
			case 1:
			{
				int num3;
				switch (num3)
				{
				case 0:
					return TextureStyle.Texture5Percent;
				case 1:
					return TextureStyle.Texture10Percent;
				case 2:
					return TextureStyle.Texture12Pt5Percent;
				case 3:
					return TextureStyle.Texture15Percent;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_042B;
					default:
						goto IL_0093;
					}
					break;
				case 5:
					return TextureStyle.Texture25Percent;
				case 6:
					return TextureStyle.Texture30Percent;
				case 7:
					return TextureStyle.Texture35Percent;
				case 8:
					return TextureStyle.Texture37Pt5Percent;
				case 9:
					return TextureStyle.Texture40Percent;
				case 10:
					return TextureStyle.Texture45Percent;
				case 11:
					return TextureStyle.Texture50Percent;
				case 12:
					return TextureStyle.Texture55Percent;
				case 13:
					return TextureStyle.Texture60Percent;
				case 14:
					return TextureStyle.Texture62Pt5Percent;
				case 15:
					return TextureStyle.Texture65Percent;
				case 16:
					return TextureStyle.Texture70Percent;
				case 17:
					goto IL_0056;
				case 18:
					return TextureStyle.Texture80Percent;
				case 19:
					return TextureStyle.Texture85Percent;
				case 20:
					return TextureStyle.Texture87Pt5Percent;
				case 21:
					return TextureStyle.Texture90Percent;
				case 22:
					return TextureStyle.Texture95Percent;
				case 23:
					return TextureStyle.TextureCross;
				case 24:
					return TextureStyle.TextureDarkCross;
				case 25:
					return TextureStyle.TextureDarkDiagonalCross;
				case 26:
					return TextureStyle.TextureDarkDiagonalDown;
				case 27:
					return TextureStyle.TextureDarkDiagonalUp;
				case 28:
					return TextureStyle.TextureDarkHorizontal;
				case 29:
					return TextureStyle.TextureDarkVertical;
				case 30:
					return TextureStyle.TextureDiagonalCross;
				case 31:
					return TextureStyle.TextureDiagonalDown;
				case 32:
					return TextureStyle.TextureDiagonalUp;
				case 33:
					return TextureStyle.TextureHorizontal;
				case 34:
					return TextureStyle.TextureSolid;
				case 35:
					return TextureStyle.TextureVertical;
				default:
					num2 = 7;
					continue;
				}
				break;
			}
			case 2:
				spr᧓.\u176D = new Dictionary<string, int>(36)
				{
					{
						ClipboardData.b("մᑶ൸乺", num),
						0
					},
					{
						ClipboardData.b("մᑶ൸䩺䵼", num),
						1
					},
					{
						ClipboardData.b("մᑶ൸䩺佼", num),
						2
					},
					{
						ClipboardData.b("մᑶ൸䩺䡼", num),
						3
					},
					{
						ClipboardData.b("մᑶ൸䥺䵼", num),
						4
					},
					{
						ClipboardData.b("մᑶ൸䥺䡼", num),
						5
					},
					{
						ClipboardData.b("մᑶ൸䡺䵼", num),
						6
					},
					{
						ClipboardData.b("մᑶ൸䡺䡼", num),
						7
					},
					{
						ClipboardData.b("մᑶ൸䡺䩼", num),
						8
					},
					{
						ClipboardData.b("մᑶ൸佺䵼", num),
						9
					},
					{
						ClipboardData.b("մᑶ൸佺䡼", num),
						10
					},
					{
						ClipboardData.b("մᑶ൸乺䵼", num),
						11
					},
					{
						ClipboardData.b("մᑶ൸乺䡼", num),
						12
					},
					{
						ClipboardData.b("մᑶ൸䵺䵼", num),
						13
					},
					{
						ClipboardData.b("մᑶ൸䵺佼", num),
						14
					},
					{
						ClipboardData.b("մᑶ൸䵺䡼", num),
						15
					},
					{
						ClipboardData.b("մᑶ൸䱺䵼", num),
						16
					},
					{
						ClipboardData.b("մᑶ൸䱺䡼", num),
						17
					},
					{
						ClipboardData.b("մᑶ൸䍺䵼", num),
						18
					},
					{
						ClipboardData.b("մᑶ൸䍺䡼", num),
						19
					},
					{
						ClipboardData.b("մᑶ൸䍺䩼", num),
						20
					},
					{
						ClipboardData.b("մᑶ൸䉺䵼", num),
						21
					},
					{
						ClipboardData.b("մᑶ൸䉺䡼", num),
						22
					},
					{
						ClipboardData.b("Ŵὶၸᕺ㕼ၾ\uf380廬욄\uf586\ue688\uf88aﺌ", num),
						23
					},
					{
						ClipboardData.b("ᵴᡶ\u0b78ź㹼ൾ\uee80\uf082\uf684", num),
						24
					},
					{
						ClipboardData.b("ᅴṶᡸᱺ㹼ൾ\uee80\uf082\uf684", num),
						25
					},
					{
						ClipboardData.b("ݴቶ\u0f78Ṻ\u0f7c౾\ue480잂\uec84\ue686\uee88\ud88a歷ﶎ\uf890\ue392\uf094", num),
						26
					},
					{
						ClipboardData.b("ᅴṶᡸᱺ\u2e7c\u0b7e\uf380\uea82\uf584\ue286", num),
						27
					},
					{
						ClipboardData.b("ᵴᡶ\u0b78ź\u2e7c\u0b7e\uf380\uea82\uf584\ue286", num),
						28
					},
					{
						ClipboardData.b("ʹቶ\u0b78\u0f7a\u2e7c\u0b7e\uf380\uea82\uf584\ue286", num),
						29
					},
					{
						ClipboardData.b("Ŵὶၸᕺ㥼ᙾ\ue080\ue482욄\uf586\ue688\uf88aﺌ", num),
						30
					},
					{
						ClipboardData.b("Ŵὶၸᕺ⽼\u1a7e\uf780\ue682\uf784\uf486\uec88쾊\ue48c\uee8e\uf690삒\ue194\ue596\uf098\ueb9a\uf89c", num),
						31
					},
					{
						ClipboardData.b("Ŵὶၸᕺ㥼ᙾ\ue080\ue482횄\uf386ﮈ\ue28aﶌ\uea8e", num),
						32
					},
					{
						ClipboardData.b("Ŵὶၸᕺ㕼ၾ\uf380廬횄\uf386ﮈ\ue28aﶌ\uea8e", num),
						33
					},
					{
						ClipboardData.b("ٴᡶᕸቺ\u197c", num),
						34
					},
					{
						ClipboardData.b("Ŵὶၸᕺ⭼\u1a7e\uf380\uf782횄\uf386ﮈ\ue28aﶌ\uea8e", num),
						35
					}
				};
				num2 = 3;
				continue;
			case 3:
				goto IL_04DC;
			case 5:
				if (spr᧓.\u176D == null)
				{
					num2 = 2;
					continue;
				}
				goto IL_04DC;
			case 6:
				goto IL_006F;
			case 7:
				num2 = 6;
				continue;
			case 8:
				num2 = 5;
				continue;
			case 9:
			{
				int num3;
				if (spr᧓.\u176D.TryGetValue(A_0, out num3))
				{
					num2 = 0;
					continue;
				}
				return TextureStyle.TextureNone;
			}
			}
			if (A_0 != null)
			{
				num2 = 8;
				continue;
			}
			return TextureStyle.TextureNone;
			IL_042B:
			num2 = 1;
			continue;
			IL_04DC:
			num2 = 9;
		}
		return TextureStyle.TextureCross;
		IL_0056:
		if (true)
		{
		}
		return TextureStyle.Texture75Percent;
		IL_006F:
		return TextureStyle.TextureNone;
		IL_0093:
		if (false)
		{
		}
		return TextureStyle.Texture20Percent;
	}

	// Token: 0x06001F82 RID: 8066 RVA: 0x00212F20 File Offset: 0x00211F20
	private void ᜄ(XmlReader A_0, CharacterFormat A_1)
	{
		int num = 3;
		for (;;)
		{
			string attribute = A_0.GetAttribute(ClipboardData.b("Ὠ੪Ŭ", num), ClipboardData.b("ŨὪᥬὮ䭰屲婴Ѷ\u1a78፺\u187cቾ\ue080\uf082ꮄ\ue886麗\uee8a\ue38c\uf78eﲐﾒ\uf394\uf896\ueb98\uf69aﲜ\ueb9e튠趢쪤햦캨蒪\udaac삮쎰ힲ어얶횸\ud8ba\ud8bc첾닀ꫂꯄꃆ\ua4c8ꟊ\ue2cc\ufdce\ue1d0\ue3d2\ue3d4\uf8d6듘뫚드뇞", num));
			int num2 = 7;
			for (;;)
			{
				IL_000B:
				switch (num2)
				{
				case 0:
					while (attribute == ClipboardData.b("\u1a68ṪཬᱮተŲᱴݶ൸", num))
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
							num2 = 3;
							goto IL_000B;
						}
					}
					num2 = 8;
					continue;
				case 1:
					A_1.SubSuperScript = SubSuperScript.None;
					num2 = 5;
					continue;
				case 2:
					if (attribute == ClipboardData.b("୨੪Ṭ੮ᵰ\u1a72᭴ቶ", num))
					{
						num2 = 1;
						continue;
					}
					return;
				case 3:
					goto IL_00F3;
				case 4:
					goto IL_00A9;
				case 5:
					return;
				case 6:
					return;
				case 7:
					if (true)
					{
					}
					if (attribute == null)
					{
						num2 = 6;
						continue;
					}
					num2 = 0;
					continue;
				case 8:
					if (attribute == ClipboardData.b("\u1a68Ṫᵬ੮Ͱrᙴնၸ\u0b7aॼ", num))
					{
						num2 = 4;
						continue;
					}
					num2 = 2;
					continue;
				}
				break;
			}
		}
		return;
		IL_00A9:
		A_1.SubSuperScript = SubSuperScript.SuperScript;
		return;
		IL_00F3:
		A_1.SubSuperScript = SubSuperScript.SubScript;
	}

	// Token: 0x06001F83 RID: 8067 RVA: 0x00213078 File Offset: 0x00212078
	private void ᜃ(XmlReader A_0, CharacterFormat A_1)
	{
		int num = 17;
		for (;;)
		{
			for (;;)
			{
				string attribute = A_0.GetAttribute(ClipboardData.b("Ŷᡸ\u177a", num), ClipboardData.b("ὶ൸\u0f7aർ䕾꺀겂\uf684\ue486\ue188\uee8a\ue08c\uee8e\ue290붒杖\ue796ﲘ\uf59a\ue59c\uf29e춠얢쪤햦쒨쪪\ud9ac\udcae龰\udcb2잴킶隸첺튼춾ꗀ돂럄\ua8c6\uaac8껊뻌볎룐뷒닔뫖뗘\uf4da\uefdc\uefde퇠헢쫤諦裨苪菬", num));
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (spr᧓.ᝮ == null)
						{
							num2 = 1;
							continue;
						}
						goto IL_009B;
					case 1:
						spr᧓.ᝮ = new Dictionary<string, int>(17)
						{
							{
								ClipboardData.b("Ѷၸᕺ\u1a7c\u137e\ue480", num),
								0
							},
							{
								ClipboardData.b("vᙸॺ\u197c౾", num),
								1
							},
							{
								ClipboardData.b("፶ᙸ\u0e7aὼ\u137e\ue480", num),
								2
							},
							{
								ClipboardData.b("፶ᙸ\u0f7aॼ\u1a7e\ue580", num),
								3
							},
							{
								ClipboardData.b("ͶᅸቺṼᑾ", num),
								4
							},
							{
								ClipboardData.b("፶ᡸࡺᕼ", num),
								5
							},
							{
								ClipboardData.b("፶ᙸ\u0f7a㥼Ṿ\uf280\ueb82", num),
								6
							},
							{
								ClipboardData.b("፶ᙸ\u0f7a㥼ၾ\uf580잂\ue484\uf486\ue188", num),
								7
							},
							{
								ClipboardData.b("vᡸൺ\u187c", num),
								8
							},
							{
								ClipboardData.b("፶ᡸࡺᕼ㍾\uee80\ued82\ue284", num),
								9
							},
							{
								ClipboardData.b("፶ᙸ\u0f7aॼ\u1a7e\ue580쮂\ue084\ue686ﾈ\uf28a", num),
								10
							},
							{
								ClipboardData.b("፶ᡸࡺᕼ\u1a7e\ue580쮂\ue084\ue686ﾈ\uf28a", num),
								11
							},
							{
								ClipboardData.b("፶ᡸࡺᕼ㍾\uee80\ued82\ue284쾆\uec88\uea8aﮌ\uf68e", num),
								12
							},
							{
								ClipboardData.b("፶ᡸࡺᕼ㭾\uee80\uf782춄\ue286\ue888ﶊ\uf48c", num),
								13
							},
							{
								ClipboardData.b("፶ᡸࡺᕼ㭾\uee80\uf782솄\ue886ﶈ쎊\ue88c\uee8e\ue790\uea92", num),
								14
							},
							{
								ClipboardData.b("vᡸൺѼ㝾\ue480\ue282\uf384ﺆ", num),
								15
							},
							{
								ClipboardData.b("vᡸൺѼ㭾\uee80\uf682\ue784\ueb86\uec88", num),
								16
							}
						};
						num2 = 8;
						continue;
					case 2:
						if (attribute == null)
						{
							num2 = 3;
							continue;
						}
						num2 = 6;
						continue;
					case 3:
						return;
					case 4:
						num2 = 5;
						continue;
					case 5:
						goto IL_01BD;
					case 6:
					{
						string text;
						if ((text = attribute) != null)
						{
							num2 = 11;
							continue;
						}
						goto IL_03B4;
					}
					case 7:
					{
						string text;
						int num3;
						if (spr᧓.ᝮ.TryGetValue(text, out num3))
						{
							num2 = 10;
							continue;
						}
						goto IL_03B4;
					}
					case 8:
						goto IL_009B;
					case 9:
					{
						int num3;
						switch (num3)
						{
						case 0:
							goto IL_034D;
						case 1:
							goto IL_01A9;
						case 2:
							goto IL_036F;
						case 3:
							goto IL_0367;
						case 4:
							goto IL_03A3;
						case 5:
							goto IL_012D;
						case 6:
							goto IL_0092;
						case 7:
							goto IL_0377;
						case 8:
							goto IL_035E;
						case 9:
							goto IL_0089;
						case 10:
							goto IL_00FF;
						case 11:
							goto IL_03AB;
						case 12:
							goto IL_0355;
						case 13:
							goto IL_00C7;
						case 14:
							goto IL_0197;
						case 15:
							goto IL_0124;
						case 16:
							goto IL_01A0;
						default:
							num2 = 4;
							continue;
						}
						break;
					}
					case 10:
						num2 = 9;
						continue;
					case 11:
						num2 = 0;
						continue;
					}
					break;
					IL_009B:
					num2 = 7;
				}
			}
			IL_00FF:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0115;
			}
		}
		return;
		IL_0089:
		A_1.UnderlineStyle = UnderlineStyle.DashLong;
		return;
		IL_0092:
		A_1.UnderlineStyle = UnderlineStyle.DotDash;
		return;
		IL_00C7:
		if (true)
		{
		}
		A_1.UnderlineStyle = UnderlineStyle.DotDashHeavy;
		return;
		IL_0115:
		if (false)
		{
		}
		A_1.UnderlineStyle = UnderlineStyle.DottedHeavy;
		return;
		IL_0124:
		A_1.UnderlineStyle = UnderlineStyle.WavyHeavy;
		return;
		IL_012D:
		A_1.UnderlineStyle = UnderlineStyle.Dash;
		return;
		IL_0197:
		A_1.UnderlineStyle = UnderlineStyle.DotDotDashHeavy;
		return;
		IL_01A0:
		A_1.UnderlineStyle = UnderlineStyle.WavyDouble;
		return;
		IL_01A9:
		A_1.UnderlineStyle = UnderlineStyle.Words;
		return;
		IL_01BD:
		goto IL_03B4;
		IL_034D:
		A_1.UnderlineStyle = UnderlineStyle.Single;
		return;
		IL_0355:
		A_1.UnderlineStyle = UnderlineStyle.DashLongHeavy;
		return;
		IL_035E:
		A_1.UnderlineStyle = UnderlineStyle.Wavy;
		return;
		IL_0367:
		A_1.UnderlineStyle = UnderlineStyle.Dotted;
		return;
		IL_036F:
		A_1.UnderlineStyle = UnderlineStyle.Double;
		return;
		IL_0377:
		A_1.UnderlineStyle = UnderlineStyle.DotDotDash;
		return;
		IL_03A3:
		A_1.UnderlineStyle = UnderlineStyle.Thick;
		return;
		IL_03AB:
		A_1.UnderlineStyle = UnderlineStyle.DashHeavy;
		return;
		IL_03B4:
		A_1.UnderlineStyle = UnderlineStyle.None;
	}

	// Token: 0x06001F84 RID: 8068 RVA: 0x00213440 File Offset: 0x00212440
	private void ᜂ(XmlReader A_0, CharacterFormat A_1)
	{
		int num = 7;
		switch (0)
		{
		default:
			for (;;)
			{
				int num2 = 0;
				int attributeCount = A_0.AttributeCount;
				int num3 = 8;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_055E;
					case 1:
						if (this.ᜆ == null)
						{
							num3 = 3;
							continue;
						}
						A_1.FontName = this.ᜆ;
						num3 = 5;
						continue;
					case 2:
						if (true)
						{
						}
						goto IL_055E;
					case 3:
						A_1.FontName = ClipboardData.b("\u2e6c\u0e6eᵰ\u1a72\u1774նၸ", num);
						num3 = 22;
						continue;
					case 4:
						num3 = 9;
						continue;
					case 5:
						goto IL_055E;
					case 6:
						goto IL_0274;
					case 7:
						goto IL_055E;
					case 8:
						goto IL_0274;
					case 9:
					{
						string localName;
						if (!(localName == ClipboardData.b("\u086c\u0e6eɰݲ㑴Ѷၸ\u1a7a", num)))
						{
							num3 = 43;
							continue;
						}
						A_1.FontNameFarEast = A_0.GetAttribute(num2);
						num3 = 19;
						continue;
					}
					case 10:
						goto IL_0216;
					case 11:
					{
						string text;
						if (!(text == ClipboardData.b("\u086c\u0e6eɰݲ㑴Ѷၸ\u1a7a", num)))
						{
							num3 = 29;
							continue;
						}
						A_1.IdctHintValue = IdctHint.EastAsia;
						num3 = 30;
						continue;
					}
					case 12:
						num3 = 20;
						continue;
					case 13:
						goto IL_055E;
					case 14:
						goto IL_055E;
					case 15:
						if (this.ᜅ == null)
						{
							num3 = 31;
							continue;
						}
						A_1.FontName = this.ᜅ;
						num3 = 36;
						continue;
					case 16:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00FA;
						default:
							if (false)
							{
							}
							num3 = 38;
							continue;
						}
						break;
					case 17:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num3 = 23;
							continue;
						}
						goto IL_055E;
					}
					case 18:
					{
						string attribute;
						if (attribute == ClipboardData.b("lٮὰᱲݴ㽶㡸ᕺ\u0e7cᙾ", num))
						{
							num3 = 25;
							continue;
						}
						num3 = 33;
						continue;
					}
					case 19:
						goto IL_055E;
					case 20:
					{
						string localName;
						if (!(localName == ClipboardData.b("լٮὰݲ", num)))
						{
							num3 = 34;
							continue;
						}
						string attribute2 = A_0.GetAttribute(num2);
						goto IL_00FA;
					}
					case 21:
						if (num2 >= attributeCount)
						{
							num3 = 39;
							continue;
						}
						A_0.MoveToAttribute(num2);
						num3 = 17;
						continue;
					case 22:
						goto IL_055E;
					case 23:
						num3 = 26;
						continue;
					case 24:
						num3 = 10;
						continue;
					case 25:
						num3 = 1;
						continue;
					case 26:
					{
						string localName;
						if (!(localName == ClipboardData.b("౬ᱮተ\u1a72ᱴ", num)))
						{
							num3 = 41;
							continue;
						}
						string attribute3 = A_0.GetAttribute(num2);
						A_1.FontNameAscii = attribute3;
						A_1.FontName = attribute3;
						num3 = 14;
						continue;
					}
					case 27:
					{
						string text;
						if (!(text == ClipboardData.b("\u0e6cᱮ", num)))
						{
							num3 = 24;
							continue;
						}
						A_1.IdctHintValue = IdctHint.ComplexScript;
						num3 = 0;
						continue;
					}
					case 28:
					{
						string localName;
						if (!(localName == ClipboardData.b("լ\u2e6eὰrᱴ", num)))
						{
							num3 = 4;
							continue;
						}
						A_1.FontNameNonFarEast = A_0.GetAttribute(num2);
						num3 = 13;
						continue;
					}
					case 29:
						num3 = 27;
						continue;
					case 30:
						goto IL_055E;
					case 31:
						A_1.FontName = ClipboardData.b("\u2e6c\u0e6eᱰᅲݴṶᡸ", num);
						num3 = 7;
						continue;
					case 32:
						goto IL_055E;
					case 33:
					{
						string attribute;
						if (attribute == ClipboardData.b("l\u0e6e\u1b70ᱲݴ㽶㡸ᕺ\u0e7cᙾ", num))
						{
							num3 = 37;
							continue;
						}
						goto IL_055E;
					}
					case 34:
						num3 = 44;
						continue;
					case 35:
					{
						string text;
						string attribute2;
						if ((text = attribute2) != null)
						{
							num3 = 42;
							continue;
						}
						goto IL_0216;
					}
					case 36:
						goto IL_055E;
					case 37:
						num3 = 15;
						continue;
					case 38:
					{
						string localName;
						if (!(localName == ClipboardData.b("౬ᱮተ\u1a72ᱴ⍶ᅸṺၼ\u1a7e", num)))
						{
							num3 = 12;
							continue;
						}
						string attribute = A_0.GetAttribute(num2);
						num3 = 18;
						continue;
					}
					case 39:
						return;
					case 40:
					{
						string localName;
						if (!(localName == ClipboardData.b("\u0e6cᱮ", num)))
						{
							num3 = 16;
							continue;
						}
						A_1.FontNameBidi = A_0.GetAttribute(num2);
						num3 = 2;
						continue;
					}
					case 41:
						num3 = 28;
						continue;
					case 42:
						num3 = 11;
						continue;
					case 43:
						num3 = 40;
						continue;
					case 44:
						goto IL_055E;
					}
					break;
					IL_00FA:
					num3 = 35;
					continue;
					IL_0216:
					A_1.IdctHintValue = IdctHint.Default;
					num3 = 32;
					continue;
					IL_0274:
					num3 = 21;
					continue;
					IL_055E:
					num2++;
					num3 = 6;
				}
			}
			return;
		}
	}

	// Token: 0x06001F85 RID: 8069 RVA: 0x002139EC File Offset: 0x002129EC
	private void ᜁ(XmlReader A_0, CharacterFormat A_1)
	{
		int num = 5;
		for (;;)
		{
			string text = A_0.GetAttribute(ClipboardData.b("ᵪ౬\u036e", num), ClipboardData.b("\u036aᥬ\u1b6eŰ䥲婴塶\u0a78\u187aᕼ\u1a7e\uec80\ue282\uf684ꦆ\ue688ﮊ\ue88c\ue18e\ue990ﺒ璉\uf196\uf698\ue99a\uf09cﺞ햠킢认좦\udba8첪芬\ud8ae\udeb0솲톴잶쮸풺\udebc\udabe닀냂계꧆껈ꛊꇌ\ue0ce\ue3d0\ue3d2\ue5d4\ue1d6\uf6d8뛚볜뛞迠", num));
			int num2 = 6;
			for (;;)
			{
				string attribute;
				switch (num2)
				{
				case 0:
					if (Enum.IsDefined(typeof(LocaleIDs), attribute.Replace('-', '_')))
					{
						num2 = 9;
						continue;
					}
					return;
				case 1:
					num2 = 0;
					continue;
				case 2:
					if (Enum.IsDefined(typeof(LocaleIDs), text.Replace('-', '_')))
					{
						num2 = 10;
						continue;
					}
					goto IL_00AC;
				case 3:
					num2 = 2;
					continue;
				case 4:
					if (!string.IsNullOrEmpty(attribute))
					{
						num2 = 1;
						continue;
					}
					return;
				case 5:
					if (Enum.IsDefined(typeof(LocaleIDs), text.Replace('-', '_')))
					{
						num2 = 14;
						continue;
					}
					goto IL_024E;
				case 6:
					if (!string.IsNullOrEmpty(text))
					{
						num2 = 8;
						continue;
					}
					goto IL_024E;
				case 7:
					goto IL_024E;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0189;
					default:
						if (false)
						{
						}
						num2 = 5;
						continue;
					}
					break;
				case 9:
					if (true)
					{
					}
					A_1.LidBi = (short)((LocaleIDs)Enum.Parse(typeof(LocaleIDs), attribute.Replace('-', '_')));
					goto IL_0189;
				case 10:
					A_1.LocaleIdFarEast = (short)((LocaleIDs)Enum.Parse(typeof(LocaleIDs), text.Replace('-', '_')));
					num2 = 12;
					continue;
				case 11:
					if (!string.IsNullOrEmpty(text))
					{
						num2 = 3;
						continue;
					}
					goto IL_00AC;
				case 12:
					goto IL_00AC;
				case 13:
					return;
				case 14:
					A_1.LocaleIdASCII = (short)((LocaleIDs)Enum.Parse(typeof(LocaleIDs), text.Replace('-', '_')));
					num2 = 7;
					continue;
				}
				break;
				IL_00AC:
				attribute = A_0.GetAttribute(ClipboardData.b("४Ѭ୮ᡰ", num), ClipboardData.b("\u036aᥬ\u1b6eŰ䥲婴塶\u0a78\u187aᕼ\u1a7e\uec80\ue282\uf684ꦆ\ue688ﮊ\ue88c\ue18e\ue990ﺒ璉\uf196\uf698\ue99a\uf09cﺞ햠킢认좦\udba8첪芬\ud8ae\udeb0솲톴잶쮸풺\udebc\udabe닀냂계꧆껈ꛊꇌ\ue0ce\ue3d0\ue3d2\ue5d4\ue1d6\uf6d8뛚볜뛞迠", num));
				num2 = 4;
				continue;
				IL_0189:
				num2 = 13;
				continue;
				IL_024E:
				text = A_0.GetAttribute(ClipboardData.b("\u0e6a౬ᱮհ㉲ٴṶᡸ", num), ClipboardData.b("\u036aᥬ\u1b6eŰ䥲婴塶\u0a78\u187aᕼ\u1a7e\uec80\ue282\uf684ꦆ\ue688ﮊ\ue88c\ue18e\ue990ﺒ璉\uf196\uf698\ue99a\uf09cﺞ햠킢认좦\udba8첪芬\ud8ae\udeb0솲톴잶쮸풺\udebc\udabe닀냂계꧆껈ꛊꇌ\ue0ce\ue3d0\ue3d2\ue5d4\ue1d6\uf6d8뛚볜뛞迠", num));
				num2 = 11;
			}
		}
	}

	// Token: 0x06001F86 RID: 8070 RVA: 0x00213C90 File Offset: 0x00212C90
	private void ᜀ(XmlReader A_0, CharacterFormat A_1)
	{
		int num = 16;
		string attribute;
		for (;;)
		{
			attribute = A_0.GetAttribute(ClipboardData.b("u\u1977ᙹ", num), ClipboardData.b("ṵ౷\u0e79౻䑽꽿궁\uf783\ue585\ue087\uef89\ue18b\uef8d\ue38f벑ﮓ\ue695ﶗ\uf499\ue49b\uf39d첟쒡쮣풥얧쮩\ud8ab\uddad麯\uddb1욳통鞷춹펻첽꒿닁뛃꧅ꯇ꿉뿋뷍맏병돓믕듗\uf5d9\ueedb\ueedd탟퓡쯣该觧菩苫", num));
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0073;
				case 1:
					goto IL_00C4;
				case 2:
					if (attribute.ToLower() == ClipboardData.b("ት\u1977ࡹ\u177bݽ\ue57f\uee81\ue883\ue985ﾇ", num))
					{
						num2 = 1;
						continue;
					}
					goto IL_00C7;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (attribute == null)
						{
							num2 = 0;
							continue;
						}
						num2 = 2;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_0073:
		if (true)
		{
		}
		return;
		IL_00C4:
		A_1.HighlightColor = Color.Gold;
		return;
		IL_00C7:
		A_1.HighlightColor = this.ᜃ(attribute);
	}

	// Token: 0x06001F87 RID: 8071 RVA: 0x00213D74 File Offset: 0x00212D74
	private void ᜋ(XmlReader A_0, ParagraphFormat A_1)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			int num2 = 71;
			for (;;)
			{
				string text;
				switch (num2)
				{
				case 0:
					goto IL_090F;
				case 1:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 40;
						continue;
					}
					goto IL_09BB;
				}
				case 2:
					goto IL_090F;
				case 3:
					if (!string.IsNullOrEmpty(text))
					{
						num2 = 70;
						continue;
					}
					goto IL_090F;
				case 4:
					spr᧓.ᝯ = new Dictionary<string, int>(25)
					{
						{
							ClipboardData.b("୷όύ\u0a7d큿\uf081", num),
							0
						},
						{
							ClipboardData.b("ࡷ⥹ࡻݽ\uec7f\ue781", num),
							1
						},
						{
							ClipboardData.b("ṷࡹᵻ\u137d\ue57f튁\uf683", num),
							2
						},
						{
							ClipboardData.b("\u0a77⩹\u0e7b", num),
							3
						},
						{
							ClipboardData.b("౷᭹ṻൽ", num),
							4
						},
						{
							ClipboardData.b("ࡷ᭹᭻᭽쉿\uf081\ue183\ue785\ue387좉\ue98b\ue88dﾏ\ue091\uf193", num),
							5
						},
						{
							ClipboardData.b("፷ό\u197b\u0e7d챿\ueb81\uea83\ue385ﮇ", num),
							6
						},
						{
							ClipboardData.b("\u1777\u0f79ࡻች\ue97f\uec81\ue183쪅ﺇ\ue689", num),
							7
						},
						{
							ClipboardData.b("፷ό\u197b\u0e7d칿\ue781ﲃ\uf285", num),
							8
						},
						{
							ClipboardData.b("ቷ\u1979", num),
							9
						},
						{
							ClipboardData.b("ᅷᑹ\u187b", num),
							10
						},
						{
							ClipboardData.b("୷\u0a79ᵻᵽ\ue97f\uec81\ue383", num),
							11
						},
						{
							ClipboardData.b("୷ቹ\u187b", num),
							12
						},
						{
							ClipboardData.b("\u1a77፹\u187b\u177d", num),
							13
						},
						{
							ClipboardData.b("\u0f77፹\u187bᅽ\uf77f솁\ueb83\ue885ﲇ\uf889\ue38b\ue28d", num),
							14
						},
						{
							ClipboardData.b("\u1977\u0f79ࡻᅽ퍿\uf281\ue583\ue585\ued87캉즋", num),
							15
						},
						{
							ClipboardData.b("\u1977\u0f79ࡻᅽ퍿\uf281\ue583\ue585\ued87캉슋", num),
							16
						},
						{
							ClipboardData.b("\u1977ṹᙻ\u0b7d\uf37f\uf681횃\uef85\uef87\ue289\uf88b잍ﺏ\uf691", num),
							17
						},
						{
							ClipboardData.b("ࡷ㡹\u187b౽", num),
							18
						},
						{
							ClipboardData.b("ᙷ\u0f79ᅻ\u2e7d\uf27f", num),
							19
						},
						{
							ClipboardData.b("᭷ᕹቻ\u0a7d\ue57f嬨\uf083\uf385\ue987\ue689\udf8bﺍ\uf18f\uf191ﶓ\uf895ﾗ", num),
							20
						},
						{
							ClipboardData.b("ࡷ⩹\u0e7b㵽\ue87f\ue381\uea83\ue185\ued87", num),
							21
						},
						{
							ClipboardData.b("᭷ᑹ\u1a7b\u2d7d\uf47fﮁ\ue883\ue385", num),
							22
						},
						{
							ClipboardData.b("ᕷ፹\u0e7b౽\uef7f\uf081춃\ue885\uec87\uef89\ue28b揄\ue38f", num),
							23
						},
						{
							ClipboardData.b("୷\u0f79౻\u0e7d\uf27f\ue781\uf783\uf585즇ﾉ\uf88b\ue18d\ud88f\ueb91\ue493ﺕﶗ\uf499\uef9b", num),
							24
						}
					};
					num2 = 75;
					continue;
				case 5:
					goto IL_0889;
				case 6:
					goto IL_090F;
				case 7:
				{
					CharacterFormat breakCharacterFormat = (A_1.OwnerBase as Paragraph).BreakCharacterFormat;
					this.ᜋ(A_0, breakCharacterFormat);
					num2 = 22;
					continue;
				}
				case 8:
					num2 = 9;
					continue;
				case 9:
					if (A_0.LocalName != ClipboardData.b("ࡷ⩹\u0e7b", num))
					{
						num2 = 23;
						continue;
					}
					goto IL_090F;
				case 10:
					goto IL_0889;
				case 11:
					goto IL_09BB;
				case 12:
					goto IL_090F;
				case 13:
					if (A_1.OwnerBase is Paragraph)
					{
						num2 = 7;
						continue;
					}
					goto IL_090F;
				case 14:
					if (A_0.LocalName != string.Empty)
					{
						num2 = 8;
						continue;
					}
					goto IL_090F;
				case 15:
				{
					int num3;
					if (num3 < 0)
					{
						goto IL_0658;
					}
					if (num3 > 9)
					{
						goto IL_0658;
					}
					OutlineLevel outlineLevel = (OutlineLevel)Enum.ToObject(typeof(OutlineLevel), num3);
					IL_0635:
					A_1.OutlineLevel = outlineLevel;
					num2 = 12;
					continue;
					IL_0658:
					outlineLevel = OutlineLevel.Body;
					goto IL_0635;
				}
				case 16:
				{
					ParagraphStyle paragraphStyle = A_1.OwnerBase as ParagraphStyle;
					num2 = 57;
					continue;
				}
				case 17:
				{
					Borders borders;
					if (borders != null)
					{
						num2 = 73;
						continue;
					}
					goto IL_090F;
				}
				case 18:
					goto IL_090F;
				case 19:
					goto IL_090F;
				case 20:
				{
					string attribute;
					int num3 = int.Parse(attribute, NumberStyles.Integer, CultureInfo.InvariantCulture);
					num2 = 15;
					continue;
				}
				case 21:
					goto IL_090F;
				case 22:
					goto IL_090F;
				case 23:
				{
					A_1.XmlProps2010.Add(this.ᜢ(A_0));
					bool flag = true;
					num2 = 6;
					continue;
				}
				case 24:
					if (this.ᜈ().ContainsKey(text))
					{
						num2 = 53;
						continue;
					}
					goto IL_090F;
				case 25:
					if (!A_0.IsEmptyElement)
					{
						num2 = 16;
						continue;
					}
					goto IL_04AB;
				case 26:
				{
					if (!(A_0.LocalName != ClipboardData.b("ࡷ⩹\u0e7b", num)))
					{
						num2 = 62;
						continue;
					}
					bool flag = false;
					num2 = 27;
					continue;
				}
				case 27:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 68;
						continue;
					}
					A_0.Read();
					num2 = 74;
					continue;
				case 28:
					goto IL_090F;
				case 29:
				{
					int num4;
					switch (num4)
					{
					case 0:
						this.ᜁ(A_0, this.ᜄ.LastSection);
						this.ᜄ.AddSection();
						num2 = 63;
						continue;
					case 1:
						text = A_0.GetAttribute(ClipboardData.b("\u0e77᭹ၻ", num), ClipboardData.b("ၷ\u0e79ࡻ\u0e7d멿궁ꮃ\uf585\ueb87\ue289\ue98b\ue38d\uf18f\ue191몓秊\ue897ﾙ\uf29b\ue69d춟캡슣즥\udaa7잩춫\udaad쎯鲱\udbb3쒵\udfb7閹쮻톽늿ꛁ듃듅Ꟈ꧉꧋뷍ꏏ믑뫓뇕뗗뛙\uf3db\uecdd탟틡틣짥藧诩藫胭", num));
						num2 = 3;
						continue;
					case 2:
						this.ᜊ(A_0, A_1);
						num2 = 55;
						continue;
					case 3:
						num2 = 13;
						continue;
					case 4:
						this.ᜆ(A_0, A_1);
						num2 = 64;
						continue;
					case 5:
						A_1.PageBreakBefore = this.ᜂ(A_0);
						num2 = 45;
						continue;
					case 6:
						A_1.Keep = this.ᜂ(A_0);
						num2 = 21;
						continue;
					case 7:
					{
						string attribute = A_0.GetAttribute(ClipboardData.b("\u0e77᭹ၻ", num), ClipboardData.b("ၷ\u0e79ࡻ\u0e7d멿궁ꮃ\uf585\ueb87\ue289\ue98b\ue38d\uf18f\ue191몓秊\ue897ﾙ\uf29b\ue69d춟캡슣즥\udaa7잩춫\udaad쎯鲱\udbb3쒵\udfb7閹쮻톽늿ꛁ듃듅Ꟈ꧉꧋뷍ꏏ믑뫓뇕뗗뛙\uf3db\uecdd탟틡틣짥藧诩藫胭", num));
						num2 = 66;
						continue;
					}
					case 8:
						A_1.KeepFollow = this.ᜂ(A_0);
						num2 = 37;
						continue;
					case 9:
						this.ᜁ(A_0, A_1);
						num2 = 18;
						continue;
					case 10:
						this.ᜂ(A_0, A_1);
						num2 = 65;
						continue;
					case 11:
						this.ᜄ(A_0, A_1);
						num2 = 2;
						continue;
					case 12:
						this.ᜀ(A_0, A_1);
						num2 = 52;
						continue;
					case 13:
						A_1.IsBidi = this.ᜂ(A_0);
						num2 = 58;
						continue;
					case 14:
						A_1.IsWidowControl = this.ᜂ(A_0);
						num2 = 42;
						continue;
					case 15:
						A_1.AutoSpaceDE = this.ᜂ(A_0);
						num2 = 38;
						continue;
					case 16:
						A_1.AutoSpaceDN = this.ᜂ(A_0);
						num2 = 54;
						continue;
					case 17:
						A_1.AdjustRightIndent = this.ᜂ(A_0);
						num2 = 43;
						continue;
					case 18:
						num2 = 34;
						continue;
					case 19:
						this.ᜀ(A_0, A_1);
						num2 = 49;
						continue;
					case 20:
						A_1.IsContextualSpacing = true;
						num2 = 30;
						continue;
					case 21:
						this.ᜅ(A_0, A_1);
						num2 = 28;
						continue;
					case 22:
						goto IL_090F;
					case 23:
						A_1.MirrorIndents = this.ᜂ(A_0);
						num2 = 60;
						continue;
					case 24:
						A_1.SuppressAutoHyphens = this.ᜂ(A_0);
						num2 = 41;
						continue;
					default:
						num2 = 72;
						continue;
					}
					break;
				}
				case 30:
					goto IL_090F;
				case 31:
					if (A_1 == null)
					{
						num2 = 79;
						continue;
					}
					num2 = 44;
					continue;
				case 32:
					num2 = 56;
					continue;
				case 33:
					goto IL_0C8D;
				case 34:
					if (A_1.OwnerBase is IStyle)
					{
						num2 = 59;
						continue;
					}
					goto IL_04AB;
				case 35:
					return;
				case 36:
					num2 = 77;
					continue;
				case 37:
					goto IL_090F;
				case 38:
					goto IL_090F;
				case 39:
					if (spr᧓.ᝯ == null)
					{
						num2 = 4;
						continue;
					}
					goto IL_035D;
				case 40:
					num2 = 39;
					continue;
				case 41:
					goto IL_090F;
				case 42:
					goto IL_090F;
				case 43:
					goto IL_090F;
				case 44:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_052D;
					default:
					{
						if (false)
						{
						}
						if (A_0.IsEmptyElement)
						{
							num2 = 35;
							continue;
						}
						bool flag = false;
						A_0.Read();
						this.ᜀ(A_0);
						num2 = 5;
						continue;
					}
					}
					break;
				case 45:
					goto IL_090F;
				case 46:
					goto IL_022E;
				case 47:
					num2 = 29;
					continue;
				case 48:
					num2 = 24;
					continue;
				case 49:
					goto IL_090F;
				case 50:
				{
					string localName;
					int num4;
					if (spr᧓.ᝯ.TryGetValue(localName, out num4))
					{
						num2 = 47;
						continue;
					}
					goto IL_09BB;
				}
				case 51:
				{
					bool flag;
					if (!flag)
					{
						num2 = 69;
						continue;
					}
					goto IL_0C8D;
				}
				case 52:
					goto IL_090F;
				case 53:
				{
					IParagraphStyle paragraphStyle2 = this.ᜄ.Styles.FindByName(this.ᜈ()[text], StyleType.ParagraphStyle) as IParagraphStyle;
					num2 = 61;
					continue;
				}
				case 54:
					goto IL_090F;
				case 55:
					goto IL_090F;
				case 56:
					return;
				case 57:
				{
					ParagraphStyle paragraphStyle;
					if (paragraphStyle == null)
					{
						num2 = 32;
						continue;
					}
					Borders borders = paragraphStyle.ParagraphFormat.Borders;
					num2 = 17;
					continue;
				}
				case 58:
					goto IL_090F;
				case 59:
					num2 = 25;
					continue;
				case 60:
					goto IL_090F;
				case 61:
				{
					IParagraphStyle paragraphStyle2;
					if (paragraphStyle2 != null)
					{
						num2 = 76;
						continue;
					}
					goto IL_090F;
				}
				case 62:
					return;
				case 63:
					goto IL_090F;
				case 64:
					goto IL_090F;
				case 65:
					goto IL_090F;
				case 66:
				{
					string attribute;
					if (attribute != null)
					{
						num2 = 20;
						continue;
					}
					goto IL_090F;
				}
				case 67:
					if (A_1.OwnerBase is Paragraph)
					{
						num2 = 48;
						continue;
					}
					goto IL_090F;
				case 68:
					num2 = 1;
					continue;
				case 69:
					if (true)
					{
					}
					A_0.Read();
					num2 = 33;
					continue;
				case 70:
					goto IL_052D;
				case 72:
					num2 = 11;
					continue;
				case 73:
				{
					Borders borders;
					this.ᜀ(A_0, borders);
					num2 = 78;
					continue;
				}
				case 74:
					goto IL_0C8D;
				case 75:
					goto IL_035D;
				case 76:
				{
					IParagraphStyle paragraphStyle2;
					(A_1.OwnerBase as Paragraph).ᜀ(paragraphStyle2);
					num2 = 0;
					continue;
				}
				case 77:
					if (A_0.LocalName != ClipboardData.b("ࡷ⩹\u0e7b㵽\ue87f\ue381\uea83\ue185\ued87", num))
					{
						num2 = 46;
						continue;
					}
					goto IL_0C6A;
				case 78:
					goto IL_090F;
				case 79:
					goto IL_0C88;
				}
				if (A_0.LocalName != ClipboardData.b("ࡷ⩹\u0e7b", num))
				{
					num2 = 36;
					continue;
				}
				goto IL_0C6A;
				IL_035D:
				num2 = 50;
				continue;
				IL_04AB:
				this.ᜂ(A_0, A_1.OwnerBase as IDocumentObject);
				num2 = 19;
				continue;
				IL_052D:
				text = text.Trim();
				num2 = 67;
				continue;
				IL_0889:
				num2 = 26;
				continue;
				IL_090F:
				num2 = 51;
				continue;
				IL_09BB:
				num2 = 14;
				continue;
				IL_0C6A:
				num2 = 31;
				continue;
				IL_0C8D:
				this.ᜀ(A_0);
				num2 = 10;
			}
			IL_022E:
			throw new XmlException(ClipboardData.b("⡷᭹\u0e7bώ\ue77f\uf081\ue583\uf685\ue087ꪉﲋﲍﾏ\ue291\uf193\ue495\uec97\uf399鍊\ued9d", num));
			IL_0C88:
			throw new ArgumentException(ClipboardData.b("⡷᭹\u0e7bώ\ue77f\uf081\ue583\uf685\ue087ꪉ\uea8b\ue18d\ue28fﾑ\uf593\ue295뢗\ue999\uf49b\uf19d햟캡삣蚥욧얩\ud8ab躭튯ힱ钳\ud8b5춷횹킻", num));
		}
		}
	}

	// Token: 0x06001F88 RID: 8072 RVA: 0x00214A28 File Offset: 0x00213A28
	private void ᜊ(XmlReader A_0, ParagraphFormat A_1)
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
		A_1.IsFrame = true;
		this.ᜇ(A_0, A_1);
		this.ᜈ(A_0, A_1);
		this.ᜉ(A_0, A_1);
	}

	// Token: 0x06001F89 RID: 8073 RVA: 0x00214A84 File Offset: 0x00213A84
	private void ᜉ(XmlReader A_0, ParagraphFormat A_1)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			short num3;
			for (;;)
			{
				string attribute = A_0.GetAttribute(ClipboardData.b("v", num), ClipboardData.b("ὶ൸\u0f7aർ䕾꺀겂\uf684\ue486\ue188\uee8a\ue08c\uee8e\ue290붒杖\ue796ﲘ\uf59a\ue59c\uf29e춠얢쪤햦쒨쪪\ud9ac\udcae龰\udcb2잴킶隸첺튼춾ꗀ돂럄\ua8c6\uaac8껊뻌볎룐뷒닔뫖뗘\uf4da\uefdc\uefde퇠헢쫤諦裨苪菬", num));
				int num2 = 1;
				for (;;)
				{
					string attribute2;
					string attribute3;
					switch (num2)
					{
					case 0:
						if (num3 != 0)
						{
							num2 = 6;
							continue;
						}
						return;
					case 1:
						if (attribute != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_01E5;
					case 2:
						if (true)
						{
						}
						num2 = 13;
						continue;
					case 3:
						goto IL_0197;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_020A;
						default:
							if (false)
							{
							}
							num3 = (short)int.Parse(attribute2);
							num2 = 8;
							continue;
						}
						break;
					case 5:
						num2 = 16;
						continue;
					case 6:
						A_1.FrameHeight = (short)((int)num3 | 32768);
						num2 = 10;
						continue;
					case 7:
						num2 = 9;
						continue;
					case 8:
						goto IL_00B7;
					case 9:
						if (attribute3 == ClipboardData.b("ቶŸ\u1a7aṼ\u0b7e", num))
						{
							num2 = 3;
							continue;
						}
						goto IL_011F;
					case 10:
						return;
					case 11:
						A_1.FrameWidth = (short)int.Parse(attribute);
						num2 = 15;
						continue;
					case 12:
						if (attribute2 != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_00B7;
					case 13:
						if (attribute != string.Empty)
						{
							num2 = 11;
							continue;
						}
						goto IL_01E5;
					case 14:
						if (attribute3 != null)
						{
							num2 = 7;
							continue;
						}
						goto IL_011F;
					case 15:
						goto IL_01E5;
					case 16:
						if (attribute2 != string.Empty)
						{
							num2 = 4;
							continue;
						}
						goto IL_00B7;
					}
					break;
					IL_00B7:
					attribute3 = A_0.GetAttribute(ClipboardData.b("ὶ⭸\u0e7aᅼ\u1a7e", num), ClipboardData.b("ὶ൸\u0f7aർ䕾꺀겂\uf684\ue486\ue188\uee8a\ue08c\uee8e\ue290붒杖\ue796ﲘ\uf59a\ue59c\uf29e춠얢쪤햦쒨쪪\ud9ac\udcae龰\udcb2잴킶隸첺튼춾ꗀ돂럄\ua8c6\uaac8껊뻌볎룐뷒닔뫖뗘\uf4da\uefdc\uefde퇠헢쫤諦裨苪菬", num));
					num2 = 14;
					continue;
					IL_011F:
					num2 = 0;
					continue;
					IL_020A:
					num2 = 12;
					continue;
					IL_01E5:
					attribute2 = A_0.GetAttribute(ClipboardData.b("ὶ", num), ClipboardData.b("ὶ൸\u0f7aർ䕾꺀겂\uf684\ue486\ue188\uee8a\ue08c\uee8e\ue290붒杖\ue796ﲘ\uf59a\ue59c\uf29e춠얢쪤햦쒨쪪\ud9ac\udcae龰\udcb2잴킶隸첺튼춾ꗀ돂럄\ua8c6\uaac8껊뻌볎룐뷒닔뫖뗘\uf4da\uefdc\uefde퇠헢쫤諦裨苪菬", num));
					num3 = 0;
					goto IL_020A;
				}
			}
			IL_0197:
			A_1.FrameHeight = num3;
			return;
		}
		}
	}

	// Token: 0x06001F8A RID: 8074 RVA: 0x00214CF0 File Offset: 0x00213CF0
	private void ᜈ(XmlReader A_0, ParagraphFormat A_1)
	{
		int num = 5;
		switch (0)
		{
		default:
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
				{
					if (false)
					{
					}
					string attribute = A_0.GetAttribute(ClipboardData.b("\u036aⱬŮተ\u1b72\u1a74ն", num), ClipboardData.b("\u036aᥬ\u1b6eŰ䥲婴塶\u0a78\u187aᕼ\u1a7e\uec80\ue282\uf684ꦆ\ue688ﮊ\ue88c\ue18e\ue990ﺒ璉\uf196\uf698\ue99a\uf09cﺞ햠킢认좦\udba8첪芬\ud8ae\udeb0솲톴잶쮸풺\udebc\udabe닀냂계꧆껈ꛊꇌ\ue0ce\ue3d0\ue3d2\ue5d4\ue1d6\uf6d8뛚볜뛞迠", num));
					int num2 = 5;
					for (;;)
					{
						string attribute2;
						switch (num2)
						{
						case 0:
							num2 = 7;
							continue;
						case 1:
							num2 = 28;
							continue;
						case 2:
						{
							string text;
							if (!(text == ClipboardData.b("᭪౬\u086eᑰ", num)))
							{
								num2 = 11;
								continue;
							}
							goto IL_020E;
						}
						case 3:
						{
							string text;
							if (!(text == ClipboardData.b("٪౬ᵮᙰ\u1a72᭴", num)))
							{
								num2 = 4;
								continue;
							}
							goto IL_028F;
						}
						case 4:
							num2 = 2;
							continue;
						case 5:
							if (attribute != null)
							{
								num2 = 16;
								continue;
							}
							goto IL_0216;
						case 6:
							num2 = 13;
							continue;
						case 7:
						{
							string text;
							if ((text = attribute2) != null)
							{
								num2 = 27;
								continue;
							}
							return;
						}
						case 8:
							num2 = 15;
							continue;
						case 9:
							goto IL_0370;
						case 10:
							num2 = 19;
							continue;
						case 11:
							num2 = 26;
							continue;
						case 12:
							num2 = 21;
							continue;
						case 13:
							goto IL_0216;
						case 14:
						{
							string text2;
							if ((text2 = attribute) != null)
							{
								num2 = 12;
								continue;
							}
							goto IL_0216;
						}
						case 15:
							if (attribute2 != string.Empty)
							{
								if (true)
								{
								}
								num2 = 0;
								continue;
							}
							return;
						case 16:
							num2 = 18;
							continue;
						case 17:
							num2 = 14;
							continue;
						case 18:
							if (attribute != string.Empty)
							{
								num2 = 17;
								continue;
							}
							goto IL_0216;
						case 19:
						{
							string text2;
							if (!(text2 == ClipboardData.b("ࡪɬ\u036eѰṲ᭴", num)))
							{
								num2 = 6;
								continue;
							}
							A_1.FrameHorizontalPos = 0;
							num2 = 25;
							continue;
						}
						case 20:
							goto IL_0216;
						case 21:
						{
							string text2;
							if (!(text2 == ClipboardData.b("٪౬ᵮᙰ\u1a72᭴", num)))
							{
								num2 = 1;
								continue;
							}
							A_1.FrameHorizontalPos = 1;
							num2 = 20;
							continue;
						}
						case 22:
							goto IL_02AA;
						case 23:
							goto IL_0216;
						case 24:
							if (attribute2 != null)
							{
								num2 = 8;
								continue;
							}
							return;
						case 25:
							goto IL_0216;
						case 26:
						{
							string text;
							if (!(text == ClipboardData.b("Ὢ\u086cᝮհ", num)))
							{
								num2 = 9;
								continue;
							}
							A_1.FrameVerticalPos = 2;
							num2 = 22;
							continue;
						}
						case 27:
							num2 = 3;
							continue;
						case 28:
						{
							string text2;
							if (!(text2 == ClipboardData.b("᭪౬\u086eᑰ", num)))
							{
								num2 = 10;
								continue;
							}
							A_1.FrameHorizontalPos = 2;
							num2 = 23;
							continue;
						}
						}
						break;
						IL_0216:
						attribute2 = A_0.GetAttribute(ClipboardData.b("ᵪⱬŮተ\u1b72\u1a74ն", num), ClipboardData.b("\u036aᥬ\u1b6eŰ䥲婴塶\u0a78\u187aᕼ\u1a7e\uec80\ue282\uf684ꦆ\ue688ﮊ\ue88c\ue18e\ue990ﺒ璉\uf196\uf698\ue99a\uf09cﺞ햠킢认좦\udba8첪芬\ud8ae\udeb0솲톴잶쮸풺\udebc\udabe닀냂계꧆껈ꛊꇌ\ue0ce\ue3d0\ue3d2\ue5d4\ue1d6\uf6d8뛚볜뛞迠", num));
						num2 = 24;
					}
					break;
				}
				}
			}
			return;
			IL_020E:
			A_1.FrameVerticalPos = 1;
			return;
			IL_028F:
			A_1.FrameVerticalPos = 0;
			return;
			IL_02AA:
			return;
			IL_0370:
			return;
		}
	}

	// Token: 0x06001F8B RID: 8075 RVA: 0x002150AC File Offset: 0x002140AC
	private void ᜇ(XmlReader A_0, ParagraphFormat A_1)
	{
		int num = 0;
		switch (0)
		{
		default:
			for (;;)
			{
				string attribute = A_0.GetAttribute(ClipboardData.b("ṥ⥧٩ի७ṯ", num), ClipboardData.b("\u0e65ᱧṩᱫ呭彯嵱ݳᕵၷόᅻώ\uf37f겁\ueb83\uf685\ued87\ue489\uf48b\ue38dﲏ\uf491ﮓ\ue495\uf597ﮙ\ue89b\ued9d躟춡횣솥螧\udda9쎫\udcad풯슱욳\ud9b5\udbb7\udfb9쾻춽\ua9bf곁ꏃꯅ\ua4c7\ue5c9ﻋﻍ\ue0cf\ue4d1ﯓ믕맗동닛", num));
				int num2 = 0;
				for (;;)
				{
					string attribute2;
					string attribute3;
					string attribute4;
					string attribute5;
					string attribute6;
					string attribute7;
					switch (num2)
					{
					case 0:
						if (attribute != null)
						{
							num2 = 56;
							continue;
						}
						goto IL_038F;
					case 1:
						if (attribute2 != string.Empty)
						{
							num2 = 2;
							continue;
						}
						goto IL_045F;
					case 2:
						A_1.FrameX = (short)int.Parse(attribute2);
						num2 = 40;
						continue;
					case 3:
					{
						string text;
						if (!(text == ClipboardData.b("॥ᵧṩὫݭᑯ\u1771", num)))
						{
							num2 = 61;
							continue;
						}
						A_1.FrameY = -20;
						num2 = 35;
						continue;
					}
					case 4:
						num2 = 49;
						continue;
					case 5:
						goto IL_045F;
					case 6:
						num2 = 19;
						continue;
					case 7:
						A_1.FrameHorizontalDistanceFromText = (short)int.Parse(attribute3);
						num2 = 22;
						continue;
					case 8:
						goto IL_0516;
					case 9:
					{
						string text2;
						if ((text2 = attribute) != null)
						{
							num2 = 31;
							continue;
						}
						goto IL_045F;
					}
					case 10:
						A_1.FrameY = (short)int.Parse(attribute4);
						num2 = 29;
						continue;
					case 11:
						if (attribute5 != null)
						{
							num2 = 24;
							continue;
						}
						goto IL_0256;
					case 12:
					{
						string text;
						if (!(text == ClipboardData.b("ե൧ѩᡫ୭ɯ", num)))
						{
							num2 = 57;
							continue;
						}
						A_1.FrameY = -8;
						num2 = 16;
						continue;
					}
					case 13:
						num2 = 12;
						continue;
					case 14:
						if (!string.IsNullOrEmpty(attribute3))
						{
							num2 = 7;
							continue;
						}
						goto IL_06EC;
					case 15:
						num2 = 44;
						continue;
					case 16:
						goto IL_0516;
					case 17:
						if (attribute != string.Empty)
						{
							num2 = 38;
							continue;
						}
						goto IL_038F;
					case 18:
						num2 = 30;
						continue;
					case 19:
					{
						string text2;
						if (!(text2 == ClipboardData.b("ཥ٧ᥩի੭ᕯ", num)))
						{
							num2 = 32;
							continue;
						}
						A_1.FrameX = -12;
						num2 = 5;
						continue;
					}
					case 20:
						goto IL_071C;
					case 21:
						return;
					case 22:
						goto IL_06EC;
					case 23:
						A_1.FrameVerticalDistanceFromText = (short)int.Parse(attribute6);
						num2 = 21;
						continue;
					case 24:
						num2 = 25;
						continue;
					case 25:
						if (!(attribute5 == ClipboardData.b("ݥ\u1a67թᥫmᑯ", num)))
						{
							num2 = 15;
							continue;
						}
						goto IL_02CD;
					case 26:
						goto IL_045F;
					case 27:
						goto IL_0516;
					case 28:
						goto IL_02CD;
					case 29:
						goto IL_0516;
					case 30:
					{
						string text;
						if (!(text == ClipboardData.b("ѥݧṩᡫŭᵯ", num)))
						{
							num2 = 13;
							continue;
						}
						A_1.FrameY = -12;
						num2 = 8;
						continue;
					}
					case 31:
						num2 = 43;
						continue;
					case 32:
						num2 = 51;
						continue;
					case 33:
						num2 = 1;
						continue;
					case 34:
						num2 = 54;
						continue;
					case 35:
						goto IL_0516;
					case 36:
						if (attribute4 != null)
						{
							num2 = 55;
							continue;
						}
						goto IL_0516;
					case 37:
						goto IL_0516;
					case 38:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_071C;
						default:
							if (false)
							{
							}
							num2 = 9;
							continue;
						}
						break;
					case 39:
					{
						string text;
						if (!(text == ClipboardData.b("ཥ٧ᥩի੭ᕯ", num)))
						{
							num2 = 48;
							continue;
						}
						A_1.FrameY = -16;
						num2 = 27;
						continue;
					}
					case 40:
						goto IL_045F;
					case 41:
						if (attribute2 != null)
						{
							num2 = 33;
							continue;
						}
						goto IL_045F;
					case 42:
					{
						string text2;
						if (!(text2 == ClipboardData.b("ե൧ѩᡫ୭ɯ", num)))
						{
							num2 = 6;
							continue;
						}
						A_1.FrameX = -4;
						num2 = 62;
						continue;
					}
					case 43:
					{
						string text2;
						if (!(text2 == ClipboardData.b("ᑥŧ൩ѫ\u1a6d", num)))
						{
							num2 = 50;
							continue;
						}
						A_1.FrameX = -8;
						num2 = 26;
						continue;
					}
					case 44:
						if (attribute5 == ClipboardData.b("ݥᵧṩ\u036b", num))
						{
							num2 = 28;
							continue;
						}
						goto IL_0256;
					case 45:
						if (attribute7 != string.Empty)
						{
							num2 = 46;
							continue;
						}
						goto IL_07DC;
					case 46:
						num2 = 63;
						continue;
					case 47:
						num2 = 45;
						continue;
					case 48:
						num2 = 3;
						continue;
					case 49:
					{
						string text;
						if (!(text == ClipboardData.b("ብݧ\u1a69", num)))
						{
							num2 = 18;
							continue;
						}
						A_1.FrameY = -4;
						num2 = 37;
						continue;
					}
					case 50:
						num2 = 42;
						continue;
					case 51:
					{
						string text2;
						if (!(text2 == ClipboardData.b("॥ᵧṩὫݭᑯ\u1771", num)))
						{
							num2 = 34;
							continue;
						}
						A_1.FrameX = -16;
						num2 = 52;
						continue;
					}
					case 52:
						goto IL_045F;
					case 53:
						if (attribute4 != string.Empty)
						{
							num2 = 10;
							continue;
						}
						goto IL_0516;
					case 54:
						goto IL_045F;
					case 55:
						num2 = 53;
						continue;
					case 56:
						num2 = 17;
						continue;
					case 57:
						num2 = 39;
						continue;
					case 58:
						goto IL_0516;
					case 59:
						goto IL_0256;
					case 60:
						if (attribute7 != null)
						{
							num2 = 47;
							continue;
						}
						goto IL_07DC;
					case 61:
						num2 = 58;
						continue;
					case 62:
						goto IL_045F;
					case 63:
					{
						string text;
						if ((text = attribute7) != null)
						{
							num2 = 4;
							continue;
						}
						goto IL_0516;
					}
					}
					break;
					IL_0256:
					attribute3 = A_0.GetAttribute(ClipboardData.b("\u0e65㭧\u1a69൫൭ᕯ", num), ClipboardData.b("\u0e65ᱧṩᱫ呭彯嵱ݳᕵၷόᅻώ\uf37f겁\ueb83\uf685\ued87\ue489\uf48b\ue38dﲏ\uf491ﮓ\ue495\uf597ﮙ\ue89b\ued9d躟춡횣솥螧\udda9쎫\udcad풯슱욳\ud9b5\udbb7\udfb9쾻춽\ua9bf곁ꏃꯅ\ua4c7\ue5c9ﻋﻍ\ue0cf\ue4d1ﯓ믕맗동닛", num));
					num2 = 14;
					continue;
					IL_02CD:
					A_1.WrapFrameAround = true;
					num2 = 59;
					continue;
					IL_038F:
					attribute2 = A_0.GetAttribute(ClipboardData.b("ṥ", num), ClipboardData.b("\u0e65ᱧṩᱫ呭彯嵱ݳᕵၷόᅻώ\uf37f겁\ueb83\uf685\ued87\ue489\uf48b\ue38dﲏ\uf491ﮓ\ue495\uf597ﮙ\ue89b\ued9d躟춡횣솥螧\udda9쎫\udcad풯슱욳\ud9b5\udbb7\udfb9쾻춽\ua9bf곁ꏃꯅ\ua4c7\ue5c9ﻋﻍ\ue0cf\ue4d1ﯓ믕맗동닛", num));
					num2 = 41;
					continue;
					IL_045F:
					attribute7 = A_0.GetAttribute(ClipboardData.b("ὥ⥧٩ի७ṯ", num), ClipboardData.b("\u0e65ᱧṩᱫ呭彯嵱ݳᕵၷόᅻώ\uf37f겁\ueb83\uf685\ued87\ue489\uf48b\ue38dﲏ\uf491ﮓ\ue495\uf597ﮙ\ue89b\ued9d躟춡횣솥螧\udda9쎫\udcad풯슱욳\ud9b5\udbb7\udfb9쾻춽\ua9bf곁ꏃꯅ\ua4c7\ue5c9ﻋﻍ\ue0cf\ue4d1ﯓ믕맗동닛", num));
					num2 = 60;
					continue;
					IL_0516:
					attribute5 = A_0.GetAttribute(ClipboardData.b("ᅥ\u1a67୩ᱫ", num), ClipboardData.b("\u0e65ᱧṩᱫ呭彯嵱ݳᕵၷόᅻώ\uf37f겁\ueb83\uf685\ued87\ue489\uf48b\ue38dﲏ\uf491ﮓ\ue495\uf597ﮙ\ue89b\ued9d躟춡횣솥螧\udda9쎫\udcad풯슱욳\ud9b5\udbb7\udfb9쾻춽\ua9bf곁ꏃꯅ\ua4c7\ue5c9ﻋﻍ\ue0cf\ue4d1ﯓ믕맗동닛", num));
					num2 = 11;
					continue;
					IL_06EC:
					attribute6 = A_0.GetAttribute(ClipboardData.b("ၥ㭧\u1a69൫൭ᕯ", num), ClipboardData.b("\u0e65ᱧṩᱫ呭彯嵱ݳᕵၷόᅻώ\uf37f겁\ueb83\uf685\ued87\ue489\uf48b\ue38dﲏ\uf491ﮓ\ue495\uf597ﮙ\ue89b\ued9d躟춡횣솥螧\udda9쎫\udcad풯슱욳\ud9b5\udbb7\udfb9쾻춽\ua9bf곁ꏃꯅ\ua4c7\ue5c9ﻋﻍ\ue0cf\ue4d1ﯓ믕맗동닛", num));
					num2 = 20;
					continue;
					IL_071C:
					if (!string.IsNullOrEmpty(attribute6))
					{
						num2 = 23;
						continue;
					}
					return;
					IL_07DC:
					attribute4 = A_0.GetAttribute(ClipboardData.b("ὥ", num), ClipboardData.b("\u0e65ᱧṩᱫ呭彯嵱ݳᕵၷόᅻώ\uf37f겁\ueb83\uf685\ued87\ue489\uf48b\ue38dﲏ\uf491ﮓ\ue495\uf597ﮙ\ue89b\ued9d躟춡횣솥螧\udda9쎫\udcad풯슱욳\ud9b5\udbb7\udfb9쾻춽\ua9bf곁ꏃꯅ\ua4c7\ue5c9ﻋﻍ\ue0cf\ue4d1ﯓ믕맗동닛", num));
					num2 = 36;
				}
			}
			return;
		}
	}

	// Token: 0x06001F8C RID: 8076 RVA: 0x002158DC File Offset: 0x002148DC
	private void ᜆ(XmlReader A_0, ParagraphFormat A_1)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2 = 15;
			for (;;)
			{
				float num3;
				string attribute2;
				switch (num2)
				{
				case 0:
					num2 = 8;
					continue;
				case 1:
					A_0.Read();
					num2 = 17;
					continue;
				case 2:
					if (A_0.NodeType != XmlNodeType.EndElement)
					{
						num2 = 23;
						continue;
					}
					return;
				case 3:
					goto IL_00DE;
				case 4:
					goto IL_0266;
				case 5:
				{
					Tab tab;
					string attribute;
					tab.Justification = this.ᜈ(attribute);
					num2 = 25;
					continue;
				}
				case 6:
					goto IL_017D;
				case 7:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 20;
						continue;
					}
					goto IL_03D4;
				}
				case 8:
				{
					string attribute;
					if (attribute == ClipboardData.b("\u1773\u1a75ᵷ᭹\u0e7b", num))
					{
						num2 = 24;
						continue;
					}
					Tab tab;
					tab.Position = num3;
					num2 = 16;
					continue;
				}
				case 9:
				{
					string localName;
					if (localName == ClipboardData.b("s\u1775\u1a77", num))
					{
						num2 = 33;
						continue;
					}
					goto IL_03D4;
				}
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_017D;
					default:
						goto IL_0176;
					}
					break;
				case 11:
					if (attribute2 != null)
					{
						num2 = 19;
						continue;
					}
					goto IL_03D4;
				case 12:
				{
					bool flag;
					if (!flag)
					{
						num2 = 1;
						continue;
					}
					goto IL_0266;
				}
				case 13:
					goto IL_01C5;
				case 14:
					goto IL_01C5;
				case 16:
					goto IL_017D;
				case 17:
					goto IL_0266;
				case 18:
				{
					if (A_0.IsEmptyElement)
					{
						num2 = 10;
						continue;
					}
					bool flag = false;
					A_0.Read();
					this.ᜀ(A_0);
					num2 = 13;
					continue;
				}
				case 19:
				{
					Tab tab;
					tab.TabLeader = this.ᜇ(attribute2);
					num2 = 30;
					continue;
				}
				case 20:
					if (true)
					{
					}
					num2 = 9;
					continue;
				case 21:
					if (num3 != 3.4028235E+38f)
					{
						num2 = 0;
						continue;
					}
					goto IL_017D;
				case 22:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 28;
						continue;
					}
					A_0.Read();
					num2 = 4;
					continue;
				case 23:
					num2 = 27;
					continue;
				case 24:
				{
					Tab tab;
					tab.DeletePosition = num3 * 20f;
					num2 = 6;
					continue;
				}
				case 25:
					goto IL_01EF;
				case 26:
					num2 = 32;
					continue;
				case 27:
				{
					if (!(A_0.LocalName != ClipboardData.b("s\u1775\u1a77ॹ", num)))
					{
						num2 = 29;
						continue;
					}
					bool flag = false;
					num2 = 22;
					continue;
				}
				case 28:
					num2 = 7;
					continue;
				case 29:
					return;
				case 30:
					goto IL_03D4;
				case 31:
				{
					string attribute;
					if (attribute != null)
					{
						num2 = 26;
						continue;
					}
					goto IL_01EF;
				}
				case 32:
				{
					string attribute;
					if (attribute != ClipboardData.b("\u1773\u1a75ᵷ᭹\u0e7b", num))
					{
						num2 = 5;
						continue;
					}
					goto IL_01EF;
				}
				case 33:
				{
					Tab tab = A_1.Tabs.AddTab();
					string attribute = A_0.GetAttribute(ClipboardData.b("ɳ\u1775ᑷ", num), ClipboardData.b("ᱳɵ౷\u0a79䙻兽꽿\uf181\ue783\uee85\ued87\ue789\ued8bﶍ뺏\ufd91\ue493\uf395\uf697\ue299\uf19b\uf29d욟춡횣쮥즧\udea9\udfab肭\udfaf삱펳馵쾷햹캻\udabd낿냁ꯃꗅ귇막뿋ꟍ뻏뗑맓뫕\uf7d7\ue8d9\uecdb\ueedd훟췡解蟥臧蓩", num));
					num2 = 31;
					continue;
				}
				}
				if (A_0.LocalName != ClipboardData.b("s\u1775\u1a77ॹ", num))
				{
					num2 = 3;
					continue;
				}
				num2 = 18;
				continue;
				IL_017D:
				attribute2 = A_0.GetAttribute(ClipboardData.b("ᡳ፵\u1977ṹ\u197b౽", num), ClipboardData.b("ᱳɵ౷\u0a79䙻兽꽿\uf181\ue783\uee85\ued87\ue789\ued8bﶍ뺏\ufd91\ue493\uf395\uf697\ue299\uf19b\uf29d욟춡횣쮥즧\udea9\udfab肭\udfaf삱펳馵쾷햹캻\udabd낿냁ꯃꗅ귇막뿋ꟍ뻏뗑맓뫕\uf7d7\ue8d9\uecdb\ueedd훟췡解蟥臧蓩", num));
				num2 = 11;
				continue;
				IL_01C5:
				num2 = 2;
				continue;
				IL_01EF:
				num3 = this.ᜀ(A_0, ClipboardData.b("ѳ\u1975୷", num), ClipboardData.b("ᱳɵ౷\u0a79䙻兽꽿\uf181\ue783\uee85\ued87\ue789\ued8bﶍ뺏\ufd91\ue493\uf395\uf697\ue299\uf19b\uf29d욟춡횣쮥즧\udea9\udfab肭\udfaf삱펳馵쾷햹캻\udabd낿냁ꯃꗅ귇막뿋ꟍ뻏뗑맓뫕\uf7d7\ue8d9\uecdb\ueedd훟췡解蟥臧蓩", num));
				num2 = 21;
				continue;
				IL_0266:
				this.ᜀ(A_0);
				num2 = 14;
				continue;
				IL_03D4:
				num2 = 12;
			}
			IL_00DE:
			throw new XmlException(ClipboardData.b("\u2073\u1775\u1a77婹ύᅽ\uec7f\uee81\ue183\ue585ﲇ\ue389\ue38b\ue08d", num));
			IL_0176:
			if (false)
			{
			}
			return;
		}
		}
	}

	// Token: 0x06001F8D RID: 8077 RVA: 0x00215D70 File Offset: 0x00214D70
	private Spire.Doc.Documents.TabJustification ᜈ(string A_0)
	{
		int num = 5;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0071;
			case 1:
				num2 = 8;
				continue;
			case 2:
				if (!(A_0 == ClipboardData.b("ժᡬɮ", num)))
				{
					num2 = 10;
					continue;
				}
				return Spire.Doc.Documents.TabJustification.List;
			case 3:
				num2 = 7;
				continue;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num2 = 12;
					continue;
				}
				break;
			case 6:
				num2 = 2;
				continue;
			case 7:
				if (!(A_0 == ClipboardData.b("४౬ᵮ", num)))
				{
					num2 = 6;
					continue;
				}
				return Spire.Doc.Documents.TabJustification.Bar;
			case 8:
				if (!(A_0 == ClipboardData.b("ᥪѬ\u086eᥰݲ", num)))
				{
					num2 = 4;
					continue;
				}
				goto IL_005F;
			case 9:
				num2 = 11;
				continue;
			case 10:
				num2 = 0;
				continue;
			case 11:
				if (!(A_0 == ClipboardData.b("ࡪ\u086cŮհᙲݴ", num)))
				{
					num2 = 1;
					continue;
				}
				return Spire.Doc.Documents.TabJustification.Centered;
			case 12:
				if (!(A_0 == ClipboardData.b("ཪ\u086c౮ᡰṲᑴ᭶", num)))
				{
					num2 = 3;
					continue;
				}
				return Spire.Doc.Documents.TabJustification.Decimal;
			}
			if (A_0 == null)
			{
				return Spire.Doc.Documents.TabJustification.Left;
			}
			num2 = 9;
		}
		IL_005F:
		if (true)
		{
		}
		return Spire.Doc.Documents.TabJustification.Right;
		IL_0071:
		return Spire.Doc.Documents.TabJustification.Left;
	}

	// Token: 0x06001F8E RID: 8078 RVA: 0x00215F10 File Offset: 0x00214F10
	private Spire.Doc.Documents.TabLeader ᜇ(string A_0)
	{
		int num = 17;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_011F;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_011F;
				default:
					if (false)
					{
					}
					if (!(A_0 == ClipboardData.b("ὶx\u0b7aᕼ\u1a7e\uef80", num)))
					{
						num2 = 2;
						continue;
					}
					return Spire.Doc.Documents.TabLeader.Hyphenated;
				}
				break;
			case 2:
				num2 = 6;
				continue;
			case 3:
				num2 = 8;
				continue;
			case 4:
				num2 = 9;
				continue;
			case 5:
				goto IL_006B;
			case 6:
				if (!(A_0 == ClipboardData.b("ɶ\u1778ὺ\u187cൾ\uf280\ue082\uea84\uf586\uec88", num)))
				{
					num2 = 4;
					continue;
				}
				return Spire.Doc.Documents.TabLeader.Single;
			case 8:
				if (!(A_0 == ClipboardData.b("፶ᙸ\u0f7a", num)))
				{
					num2 = 10;
					continue;
				}
				return Spire.Doc.Documents.TabLeader.Dotted;
			case 9:
				if (!(A_0 == ClipboardData.b("ὶᱸ\u1a7a\u0b7cپ", num)))
				{
					num2 = 0;
					continue;
				}
				goto IL_00E9;
			case 10:
				num2 = 1;
				continue;
			}
			if (A_0 != null)
			{
				num2 = 3;
				continue;
			}
			return Spire.Doc.Documents.TabLeader.NoLeader;
			IL_011F:
			num2 = 5;
		}
		return Spire.Doc.Documents.TabLeader.Hyphenated;
		IL_006B:
		return Spire.Doc.Documents.TabLeader.NoLeader;
		IL_00E9:
		if (true)
		{
		}
		return Spire.Doc.Documents.TabLeader.Heavy;
	}

	// Token: 0x06001F8F RID: 8079 RVA: 0x00216074 File Offset: 0x00215074
	private void ᜅ(XmlReader A_0, ParagraphFormat A_1)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		A_1.IsChangedFormat = true;
		ParagraphFormat paragraphFormat = new ParagraphFormat(this.ᜄ);
		if (!A_0.IsEmptyElement)
		{
			A_0.Read();
			this.ᜀ(A_0);
			this.ᜋ(A_0, paragraphFormat);
			spr\u1CC1 spr_u1CC = new spr\u1CC1(9828);
			spr_u1CC.ᜁ(true);
			A_1.Sprms.ᜆ(spr_u1CC);
			A_1.Sprms.ᜂ().Reverse();
			return;
		}
	}

	// Token: 0x06001F90 RID: 8080 RVA: 0x00216114 File Offset: 0x00215114
	private void ᜀ(ParagraphBase A_0)
	{
		if (true)
		{
		}
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				A_0.\u1713(true);
				num = 3;
				continue;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0087;
				default:
					goto IL_0053;
				}
				break;
			case 2:
				if (this.\u171E == TrackChangeType.IsInsert)
				{
					goto IL_0087;
				}
				return;
			case 3:
				return;
			}
			if (this.\u171E == TrackChangeType.IsDelete)
			{
				num = 1;
				continue;
			}
			num = 2;
			continue;
			IL_0087:
			num = 0;
		}
		IL_0053:
		if (false)
		{
		}
		A_0.\u1712(true);
	}

	// Token: 0x06001F91 RID: 8081 RVA: 0x002161BC File Offset: 0x002151BC
	private void ᜂ(XmlReader A_0, IDocumentObject A_1)
	{
		for (;;)
		{
			Borders borders = null;
			int num = 23;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 5;
					continue;
				case 1:
					return;
				case 2:
					borders = (A_1 as TableRow).TrackRowFormat.Borders;
					num = 12;
					continue;
				case 3:
					if (A_1 is TableRow)
					{
						num = 0;
						continue;
					}
					num = 4;
					continue;
				case 4:
					if (A_1 is TableCell)
					{
						num = 24;
						continue;
					}
					num = 26;
					continue;
				case 5:
					if (this.ᜇ)
					{
						num = 2;
						continue;
					}
					borders = (A_1 as TableRow).RowFormat.Borders;
					num = 16;
					continue;
				case 6:
					this.ᜀ(A_0, borders, A_1);
					num = 1;
					continue;
				case 7:
					num = 8;
					continue;
				case 8:
					if (this.ᜉ)
					{
						num = 13;
						continue;
					}
					borders = (A_1 as Table).DocxTableFormat.Format.Borders;
					num = 9;
					continue;
				case 9:
					goto IL_016F;
				case 10:
					goto IL_016F;
				case 11:
					borders = (A_1 as Section).PageSetup.Borders;
					num = 22;
					continue;
				case 12:
					goto IL_016F;
				case 13:
					borders = (A_1 as Table).TrackTblFormat.Format.Borders;
					num = 25;
					continue;
				case 14:
					goto IL_016F;
				case 15:
					borders = (A_1 as Paragraph).Format.Borders;
					num = 21;
					continue;
				case 16:
					goto IL_016F;
				case 17:
					borders = (A_1 as TableCell).TrackCellFormat.Borders;
					num = 10;
					continue;
				case 18:
					if (borders != null)
					{
						num = 6;
						continue;
					}
					return;
				case 19:
					if (A_1 is Paragraph)
					{
						num = 15;
						continue;
					}
					goto IL_016F;
				case 20:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A1;
					default:
						if (false)
						{
						}
						if (this.ᜈ)
						{
							num = 17;
							continue;
						}
						borders = (A_1 as TableCell).CellFormat.Borders;
						if (true)
						{
						}
						num = 14;
						continue;
					}
					break;
				case 21:
					goto IL_016F;
				case 22:
					goto IL_016F;
				case 23:
					if (A_1 is Table)
					{
						num = 7;
						continue;
					}
					num = 3;
					continue;
				case 24:
					num = 20;
					continue;
				case 25:
					goto IL_016F;
				case 26:
					goto IL_00A1;
				}
				break;
				IL_00A1:
				if (A_1 is Section)
				{
					num = 11;
					continue;
				}
				num = 19;
				continue;
				IL_016F:
				num = 18;
			}
		}
	}

	// Token: 0x06001F92 RID: 8082 RVA: 0x002164D0 File Offset: 0x002154D0
	private void ᜀ(XmlReader A_0, Borders A_1)
	{
		int num = 19;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				int num3;
				switch (num3)
				{
				case 0:
					this.ᜀ(A_0, A_1.Top);
					num2 = 18;
					continue;
				case 1:
					this.ᜀ(A_0, A_1.Left);
					num2 = 13;
					continue;
				case 2:
					this.ᜀ(A_0, A_1.Bottom);
					num2 = 28;
					continue;
				case 3:
					this.ᜀ(A_0, A_1.Right);
					num2 = 15;
					continue;
				case 4:
				case 5:
					this.ᜀ(A_0, A_1.Horizontal);
					num2 = 24;
					continue;
				case 6:
				case 7:
					this.ᜀ(A_0, A_1.Vertical);
					num2 = 1;
					continue;
				case 8:
					this.ᜀ(A_0, A_1.DiagonalDown);
					num2 = 5;
					continue;
				case 9:
					this.ᜀ(A_0, A_1.DiagonalUp);
					num2 = 3;
					continue;
				default:
					num2 = 6;
					continue;
				}
				break;
			}
			case 1:
				goto IL_0393;
			case 2:
			{
				string localName;
				if (!(A_0.LocalName != localName))
				{
					num2 = 22;
					continue;
				}
				num2 = 9;
				continue;
			}
			case 3:
				goto IL_0393;
			case 5:
				goto IL_0393;
			case 6:
				num2 = 21;
				continue;
			case 7:
				num2 = 0;
				continue;
			case 8:
				goto IL_014D;
			case 9:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					if (true)
					{
					}
					num2 = 20;
					continue;
				}
				A_0.Read();
				num2 = 27;
				continue;
			case 10:
				goto IL_01D3;
			case 11:
			{
				int num3;
				string localName2;
				if (spr᧓.ᝰ.TryGetValue(localName2, out num3))
				{
					num2 = 7;
					continue;
				}
				goto IL_0393;
			}
			case 12:
				return;
			case 13:
				goto IL_0393;
			case 14:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_038E;
				default:
					if (false)
					{
					}
					num2 = 30;
					continue;
				}
				break;
			case 15:
				goto IL_0393;
			case 16:
			{
				string localName2;
				if ((localName2 = A_0.LocalName) != null)
				{
					num2 = 14;
					continue;
				}
				goto IL_0393;
			}
			case 17:
			{
				if (A_0.IsEmptyElement)
				{
					num2 = 12;
					continue;
				}
				string localName = A_0.LocalName;
				A_0.Read();
				this.ᜀ(A_0);
				num2 = 8;
				continue;
			}
			case 18:
				goto IL_0393;
			case 19:
				goto IL_038E;
			case 20:
				num2 = 16;
				continue;
			case 21:
				goto IL_0393;
			case 22:
				goto IL_0211;
			case 23:
				goto IL_00AD;
			case 24:
				goto IL_0393;
			case 25:
				spr᧓.ᝰ = new Dictionary<string, int>(10)
				{
					{
						ClipboardData.b("൸ᑺർ", num),
						0
					},
					{
						ClipboardData.b("ᕸṺ᭼\u0b7e", num),
						1
					},
					{
						ClipboardData.b("᭸ᑺॼ\u0b7e\uee80\uee82", num),
						2
					},
					{
						ClipboardData.b("\u0b78ቺ\u1a7c\u177e\uf580", num),
						3
					},
					{
						ClipboardData.b("᭸Ṻॼࡾ\ue480\ue682\ueb84", num),
						4
					},
					{
						ClipboardData.b("ၸᕺ\u0e7cᙾ\ue580\ue682춄", num),
						5
					},
					{
						ClipboardData.b("᭸\u1a7a\u0f7c", num),
						6
					},
					{
						ClipboardData.b("ၸᕺ\u0e7cᙾ\ue580\ue682펄", num),
						7
					},
					{
						ClipboardData.b("൸\u177a佼ᵾ\uf380", num),
						8
					},
					{
						ClipboardData.b("൸ॺ佼ᵾ\ued80", num),
						9
					}
				};
				num2 = 19;
				continue;
			case 26:
				goto IL_014D;
			case 27:
				goto IL_01D3;
			case 28:
				goto IL_0393;
			case 29:
				num2 = 2;
				continue;
			case 30:
				if (spr᧓.ᝰ == null)
				{
					num2 = 25;
					continue;
				}
				goto IL_0216;
			case 31:
				if (A_0.NodeType != XmlNodeType.EndElement)
				{
					num2 = 29;
					continue;
				}
				return;
			}
			if (A_1 == null)
			{
				num2 = 23;
				continue;
			}
			num2 = 17;
			continue;
			IL_014D:
			num2 = 31;
			continue;
			IL_01D3:
			this.ᜀ(A_0);
			num2 = 26;
			continue;
			IL_0216:
			num2 = 11;
			continue;
			IL_038E:
			goto IL_0216;
			IL_0393:
			A_0.Read();
			num2 = 10;
		}
		IL_00AD:
		throw new ArgumentException(ClipboardData.b("㭸ᑺ\u0f7c᭾\ue480\uf182\uf684Ꞇ愈\ue38a\ue28c搜\ufd90\uf792떔練\uf698\uef9a붜ﶞ쒠莢쮤튦얨잪", num));
		IL_0211:;
	}

	// Token: 0x06001F93 RID: 8083 RVA: 0x0021697C File Offset: 0x0021597C
	private void ᜀ(XmlReader A_0, Borders A_1, IDocumentObject A_2)
	{
		int num = 19;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return;
			case 1:
			{
				string localName;
				if (!(A_0.LocalName != localName))
				{
					num2 = 12;
					continue;
				}
				num2 = 21;
				continue;
			}
			case 2:
				goto IL_0395;
			case 3:
			{
				string localName2;
				if ((localName2 = A_0.LocalName) != null)
				{
					num2 = 6;
					continue;
				}
				goto IL_0395;
			}
			case 4:
				goto IL_00AD;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0390;
				default:
					if (false)
					{
					}
					num2 = 17;
					continue;
				}
				break;
			case 7:
				goto IL_0395;
			case 8:
				goto IL_0395;
			case 9:
				goto IL_0395;
			case 10:
				goto IL_0395;
			case 11:
				goto IL_0395;
			case 12:
				goto IL_020B;
			case 13:
			{
				if (A_0.IsEmptyElement)
				{
					num2 = 0;
					continue;
				}
				string localName = A_0.LocalName;
				A_0.Read();
				this.ᜀ(A_0);
				if (true)
				{
				}
				num2 = 27;
				continue;
			}
			case 14:
				num2 = 26;
				continue;
			case 15:
				goto IL_0395;
			case 16:
				goto IL_0390;
			case 17:
				if (spr᧓.\u1771 == null)
				{
					num2 = 28;
					continue;
				}
				goto IL_0210;
			case 18:
				num2 = 3;
				continue;
			case 19:
				goto IL_0146;
			case 20:
				goto IL_01CD;
			case 21:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 18;
					continue;
				}
				A_0.Read();
				num2 = 20;
				continue;
			case 22:
				num2 = 25;
				continue;
			case 23:
			{
				string localName2;
				int num3;
				if (spr᧓.\u1771.TryGetValue(localName2, out num3))
				{
					num2 = 22;
					continue;
				}
				goto IL_0395;
			}
			case 24:
				goto IL_0395;
			case 25:
			{
				int num3;
				switch (num3)
				{
				case 0:
					this.ᜀ(A_0, A_1.Top, A_2);
					num2 = 24;
					continue;
				case 1:
					this.ᜀ(A_0, A_1.Left, A_2);
					num2 = 2;
					continue;
				case 2:
					this.ᜀ(A_0, A_1.Bottom, A_2);
					num2 = 7;
					continue;
				case 3:
					this.ᜀ(A_0, A_1.Right, A_2);
					num2 = 8;
					continue;
				case 4:
				case 5:
					this.ᜀ(A_0, A_1.Horizontal);
					num2 = 15;
					continue;
				case 6:
				case 7:
					this.ᜀ(A_0, A_1.Vertical);
					num2 = 11;
					continue;
				case 8:
					this.ᜀ(A_0, A_1.DiagonalDown);
					num2 = 9;
					continue;
				case 9:
					this.ᜀ(A_0, A_1.DiagonalUp);
					num2 = 10;
					continue;
				default:
					num2 = 14;
					continue;
				}
				break;
			}
			case 26:
				goto IL_0395;
			case 27:
				goto IL_0146;
			case 28:
				spr᧓.\u1771 = new Dictionary<string, int>(10)
				{
					{
						ClipboardData.b("൸ᑺർ", num),
						0
					},
					{
						ClipboardData.b("ᕸṺ᭼\u0b7e", num),
						1
					},
					{
						ClipboardData.b("᭸ᑺॼ\u0b7e\uee80\uee82", num),
						2
					},
					{
						ClipboardData.b("\u0b78ቺ\u1a7c\u177e\uf580", num),
						3
					},
					{
						ClipboardData.b("᭸Ṻॼࡾ\ue480\ue682\ueb84", num),
						4
					},
					{
						ClipboardData.b("ၸᕺ\u0e7cᙾ\ue580\ue682춄", num),
						5
					},
					{
						ClipboardData.b("᭸\u1a7a\u0f7c", num),
						6
					},
					{
						ClipboardData.b("ၸᕺ\u0e7cᙾ\ue580\ue682펄", num),
						7
					},
					{
						ClipboardData.b("൸\u177a佼ᵾ\uf380", num),
						8
					},
					{
						ClipboardData.b("൸ॺ佼ᵾ\ued80", num),
						9
					}
				};
				num2 = 16;
				continue;
			case 29:
				if (A_0.NodeType != XmlNodeType.EndElement)
				{
					num2 = 30;
					continue;
				}
				return;
			case 30:
				num2 = 1;
				continue;
			case 31:
				goto IL_01CD;
			}
			if (A_1 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 13;
			continue;
			IL_0146:
			num2 = 29;
			continue;
			IL_01CD:
			this.ᜀ(A_0);
			num2 = 19;
			continue;
			IL_0210:
			num2 = 23;
			continue;
			IL_0390:
			goto IL_0210;
			IL_0395:
			A_0.Read();
			num2 = 31;
		}
		IL_00AD:
		throw new ArgumentException(ClipboardData.b("㭸ᑺ\u0f7c᭾\ue480\uf182\uf684Ꞇ愈\ue38a\ue28c搜\ufd90\uf792떔練\uf698\uef9a붜ﶞ쒠莢쮤튦얨잪", num));
		IL_020B:;
	}

	// Token: 0x06001F94 RID: 8084 RVA: 0x00216E2C File Offset: 0x00215E2C
	private void ᜄ(XmlReader A_0, ParagraphFormat A_1)
	{
		int num = 7;
		int num2 = 6;
		for (;;)
		{
			float num3;
			string text;
			switch (num2)
			{
			case 0:
				goto IL_01DE;
			case 1:
				A_1.AfterSpacing = num3;
				num2 = 15;
				continue;
			case 2:
				return;
			case 3:
				A_1.IsSpacingBeforeAuto = text == ClipboardData.b("屬", num);
				num2 = 13;
				continue;
			case 4:
				num2 = 3;
				continue;
			case 5:
				goto IL_0170;
			case 7:
				if (num3 != 3.4028235E+38f)
				{
					num2 = 9;
					continue;
				}
				goto IL_0170;
			case 8:
				num2 = 14;
				continue;
			case 9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00C9;
				default:
					if (false)
					{
					}
					A_1.BeforeSpacing = num3;
					num2 = 5;
					continue;
				}
				break;
			case 10:
				if (text != null)
				{
					num2 = 8;
					continue;
				}
				goto IL_01DE;
			case 11:
				if (true)
				{
				}
				if (text != null)
				{
					num2 = 4;
					continue;
				}
				goto IL_025C;
			case 12:
				if (num3 != 3.4028235E+38f)
				{
					num2 = 1;
					continue;
				}
				goto IL_00A6;
			case 13:
				goto IL_016B;
			case 14:
				A_1.IsSpacingAfterAuto = text == ClipboardData.b("屬", num);
				num2 = 0;
				continue;
			case 15:
				goto IL_00A6;
			}
			if (A_0.AttributeCount == 0)
			{
				num2 = 2;
				continue;
			}
			num3 = this.ᜀ(A_0, ClipboardData.b("ཬ੮ᝰᱲݴቶ", num), ClipboardData.b("լ\u1b6eհͲ佴塶噸ࡺṼ\u177e\ue480\uee82\ue484\uf486ꞈ\ue48aﶌ\uea8eﾐ\ueb92\uf894ﮖﾘ\uf49a\uef9c\uf29e삠힢횤覦욨\ud9aa쪬肮우\udcb2잴펶즸즺튼\udcbe꓀냂뛄껆ꟈ곊ꃌꏎﻐ\ue1d2\ue5d4\ue7d6\uefd8\uf4da냜뻞裠跢", num));
			num2 = 7;
			continue;
			IL_00C9:
			num2 = 10;
			continue;
			IL_00A6:
			text = A_0.GetAttribute(ClipboardData.b("ཬ੮ᝰᱲݴቶ㡸\u0e7aॼၾ\uf280\uf382\ue484\ue486\ue088\ue58a\uea8c", num), ClipboardData.b("լ\u1b6eհͲ佴塶噸ࡺṼ\u177e\ue480\uee82\ue484\uf486ꞈ\ue48aﶌ\uea8eﾐ\ueb92\uf894ﮖﾘ\uf49a\uef9c\uf29e삠힢횤覦욨\ud9aa쪬肮우\udcb2잴펶즸즺튼\udcbe꓀냂뛄껆ꟈ곊ꃌꏎﻐ\ue1d2\ue5d4\ue7d6\uefd8\uf4da냜뻞裠跢", num));
			goto IL_00C9;
			IL_0170:
			num3 = this.ᜀ(A_0, ClipboardData.b("౬८հᙲݴ", num), ClipboardData.b("լ\u1b6eհͲ佴塶噸ࡺṼ\u177e\ue480\uee82\ue484\uf486ꞈ\ue48aﶌ\uea8eﾐ\ueb92\uf894ﮖﾘ\uf49a\uef9c\uf29e삠힢횤覦욨\ud9aa쪬肮우\udcb2잴펶즸즺튼\udcbe꓀냂뛄껆ꟈ곊ꃌꏎﻐ\ue1d2\ue5d4\ue7d6\uefd8\uf4da냜뻞裠跢", num));
			num2 = 12;
			continue;
			IL_01DE:
			text = A_0.GetAttribute(ClipboardData.b("౬८հᙲݴ㙶౸\u0f7aቼ౾\uf180\ue282\ue684\uee86\ue788\uec8a", num), ClipboardData.b("լ\u1b6eհͲ佴塶噸ࡺṼ\u177e\ue480\uee82\ue484\uf486ꞈ\ue48aﶌ\uea8eﾐ\ueb92\uf894ﮖﾘ\uf49a\uef9c\uf29e삠힢횤覦욨\ud9aa쪬肮우\udcb2잴펶즸즺튼\udcbe꓀냂뛄껆ꟈ곊ꃌꏎﻐ\ue1d2\ue5d4\ue7d6\uefd8\uf4da냜뻞裠跢", num));
			num2 = 11;
		}
		return;
		IL_016B:
		IL_025C:
		this.ᜃ(A_0, A_1);
	}

	// Token: 0x06001F95 RID: 8085 RVA: 0x002170A0 File Offset: 0x002160A0
	private void ᜃ(XmlReader A_0, ParagraphFormat A_1)
	{
		int num = 6;
		for (;;)
		{
			float num2 = this.ᜀ(A_0, ClipboardData.b("kݭṯ\u1771", num), ClipboardData.b("ѫ\u1a6dѯɱ乳奵坷ॹύᙽ\ue57f\uef81\ue583\uf585ꚇ\ue589ﲋ\ueb8dﺏ\uea91煉歹ﺗ\uf599\uee9b\uf39d솟횡힣袥잧\ud8a9쮫膭잯\uddb1욳튵좷좹펻\uddbdꖿ뇁럃꿅ꛇ귉ꇋꋍￏ\ue0d1\ue4d3\ue6d5\ueed7\uf5d9뇛뿝觟賡", num));
			int num3 = 6;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_00F7;
				case 1:
				{
					string text;
					if (!(text == ClipboardData.b("൫\u1a6d㱯\u1771ᕳյ౷", num)))
					{
						num3 = 10;
						continue;
					}
					goto IL_008C;
				}
				case 2:
				{
					A_1.LineSpacing = 0f;
					A_1.LineSpacing = num2;
					string attribute = A_0.GetAttribute(ClipboardData.b("kݭṯ\u1771♳\u0375ᑷό", num), ClipboardData.b("ѫ\u1a6dѯɱ乳奵坷ॹύᙽ\ue57f\uef81\ue583\uf585ꚇ\ue589ﲋ\ueb8dﺏ\uea91煉歹ﺗ\uf599\uee9b\uf39d솟횡힣袥잧\ud8a9쮫膭잯\uddb1욳튵좷좹펻\uddbdꖿ뇁럃꿅ꛇ귉ꇋꋍￏ\ue0d1\ue4d3\ue6d5\ueed7\uf5d9뇛뿝觟賡", num));
					num3 = 7;
					continue;
				}
				case 3:
				{
					string text;
					string attribute;
					if ((text = attribute) != null)
					{
						num3 = 9;
						continue;
					}
					goto IL_00E5;
				}
				case 4:
					goto IL_00E5;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006D;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						num3 = 4;
						continue;
					}
					break;
				case 6:
					goto IL_006D;
				case 7:
				{
					string attribute;
					if (attribute != null)
					{
						num3 = 11;
						continue;
					}
					return;
				}
				case 8:
				{
					string text;
					if (!(text == ClipboardData.b("५᙭ᅯᅱs", num)))
					{
						num3 = 5;
						continue;
					}
					goto IL_014F;
				}
				case 9:
					num3 = 1;
					continue;
				case 10:
					num3 = 8;
					continue;
				case 11:
					num3 = 3;
					continue;
				}
				break;
				IL_006D:
				if (num2 != 3.4028235E+38f)
				{
					num3 = 2;
					continue;
				}
				return;
				IL_00E5:
				A_1.LineSpacingRule = LineSpacingRule.Multiple;
				num3 = 0;
			}
		}
		IL_008C:
		A_1.LineSpacingRule = LineSpacingRule.AtLeast;
		return;
		IL_00F7:
		return;
		IL_014F:
		A_1.LineSpacingRule = LineSpacingRule.Exactly;
	}

	// Token: 0x06001F96 RID: 8086 RVA: 0x00217268 File Offset: 0x00216268
	private void ᜂ(XmlReader A_0, ParagraphFormat A_1)
	{
		int num = 3;
		int num2 = 3;
		for (;;)
		{
			float num3;
			switch (num2)
			{
			case 0:
				if (num3 != 3.4028235E+38f)
				{
					num2 = 9;
					continue;
				}
				goto IL_014C;
			case 1:
				A_1.FirstLineIndentChars = num3 * 20f / 100f;
				num2 = 22;
				continue;
			case 2:
				A_1.FirstLineIndent = -num3;
				num2 = 11;
				continue;
			case 4:
				if (num3 != 3.4028235E+38f)
				{
					num2 = 15;
					continue;
				}
				goto IL_0275;
			case 5:
				goto IL_0275;
			case 6:
				if (num3 != 3.4028235E+38f)
				{
					num2 = 20;
					continue;
				}
				goto IL_009C;
			case 7:
				A_1.FirstLineIndentChars = -(num3 * 20f / 100f);
				num2 = 18;
				continue;
			case 8:
				A_1.RightIndent = num3;
				num2 = 10;
				continue;
			case 9:
				A_1.LeftIndent = num3;
				num2 = 17;
				continue;
			case 10:
				IL_02D1:
				goto IL_0341;
			case 11:
				goto IL_00E6;
			case 12:
				if (num3 != 3.4028235E+38f)
				{
					num2 = 1;
					continue;
				}
				goto IL_022B;
			case 13:
				if (num3 != 3.4028235E+38f)
				{
					num2 = 16;
					continue;
				}
				goto IL_02D3;
			case 14:
				if (num3 != 3.4028235E+38f)
				{
					num2 = 7;
					continue;
				}
				return;
			case 15:
				A_1.FirstLineIndent = num3;
				num2 = 5;
				continue;
			case 16:
				A_1.RightIndentChars = num3 * 20f / 100f;
				num2 = 24;
				continue;
			case 17:
				goto IL_014C;
			case 18:
				return;
			case 19:
				if (num3 != 3.4028235E+38f)
				{
					num2 = 2;
					continue;
				}
				goto IL_00E6;
			case 20:
				A_1.LeftIndentChars = num3 * 20f / 100f;
				num2 = 21;
				continue;
			case 21:
				goto IL_009C;
			case 22:
				goto IL_022B;
			case 23:
				return;
			case 24:
				goto IL_02D3;
			case 25:
				if (true)
				{
				}
				if (num3 != 3.4028235E+38f)
				{
					num2 = 8;
					continue;
				}
				goto IL_0341;
			}
			if (A_0.AttributeCount == 0)
			{
				num2 = 23;
				continue;
			}
			num3 = this.ᜀ(A_0, ClipboardData.b("ը\u0e6a୬\u1b6e", num), ClipboardData.b("ŨὪᥬὮ䭰屲婴Ѷ\u1a78፺\u187cቾ\ue080\uf082ꮄ\ue886麗\uee8a\ue38c\uf78eﲐﾒ\uf394\uf896\ueb98\uf69aﲜ\ueb9e튠趢쪤햦캨蒪\udaac삮쎰ힲ어얶횸\ud8ba\ud8bc첾닀ꫂꯄꃆ\ua4c8ꟊ\ue2cc\ufdce\ue1d0\ue3d2\ue3d4\uf8d6듘뫚드뇞", num));
			num2 = 0;
			continue;
			IL_009C:
			num3 = this.ᜀ(A_0, ClipboardData.b("᭨ɪ੬ݮհひᵴᙶ\u0b78ࡺ", num), ClipboardData.b("ŨὪᥬὮ䭰屲婴Ѷ\u1a78፺\u187cቾ\ue080\uf082ꮄ\ue886麗\uee8a\ue38c\uf78eﲐﾒ\uf394\uf896\ueb98\uf69aﲜ\ueb9e튠趢쪤햦캨蒪\udaac삮쎰ힲ어얶횸\ud8ba\ud8bc첾닀ꫂꯄꃆ\ua4c8ꟊ\ue2cc\ufdce\ue1d0\ue3d2\ue3d4\uf8d6듘뫚드뇞", num));
			num2 = 13;
			continue;
			IL_00E6:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_02D1;
			default:
				if (false)
				{
				}
				num3 = this.ᜀ(A_0, ClipboardData.b("ը\u0e6a୬\u1b6e㉰\u1b72ᑴն\u0a78", num), ClipboardData.b("ŨὪᥬὮ䭰屲婴Ѷ\u1a78፺\u187cቾ\ue080\uf082ꮄ\ue886麗\uee8a\ue38c\uf78eﲐﾒ\uf394\uf896\ueb98\uf69aﲜ\ueb9e튠趢쪤햦캨蒪\udaac삮쎰ힲ어얶횸\ud8ba\ud8bc첾닀ꫂꯄꃆ\ua4c8ꟊ\ue2cc\ufdce\ue1d0\ue3d2\ue3d4\uf8d6듘뫚드뇞", num));
				num2 = 6;
				continue;
			}
			IL_014C:
			num3 = this.ᜀ(A_0, ClipboardData.b("᭨ɪ੬ݮհ", num), ClipboardData.b("ŨὪᥬὮ䭰屲婴Ѷ\u1a78፺\u187cቾ\ue080\uf082ꮄ\ue886麗\uee8a\ue38c\uf78eﲐﾒ\uf394\uf896\ueb98\uf69aﲜ\ueb9e튠趢쪤햦캨蒪\udaac삮쎰ힲ어얶횸\ud8ba\ud8bc첾닀ꫂꯄꃆ\ua4c8ꟊ\ue2cc\ufdce\ue1d0\ue3d2\ue3d4\uf8d6듘뫚드뇞", num));
			num2 = 25;
			continue;
			IL_022B:
			num3 = this.ᜀ(A_0, ClipboardData.b("Ũ੪\u036c\u086eᡰᵲቴ㑶ᅸ\u1a7a\u0f7c౾", num), ClipboardData.b("ŨὪᥬὮ䭰屲婴Ѷ\u1a78፺\u187cቾ\ue080\uf082ꮄ\ue886麗\uee8a\ue38c\uf78eﲐﾒ\uf394\uf896\ueb98\uf69aﲜ\ueb9e튠趢쪤햦캨蒪\udaac삮쎰ힲ어얶횸\ud8ba\ud8bc첾닀ꫂꯄꃆ\ua4c8ꟊ\ue2cc\ufdce\ue1d0\ue3d2\ue3d4\uf8d6듘뫚드뇞", num));
			num2 = 14;
			continue;
			IL_0275:
			num3 = this.ᜀ(A_0, ClipboardData.b("Ũ੪\u036c\u086eᡰᵲቴ", num), ClipboardData.b("ŨὪᥬὮ䭰屲婴Ѷ\u1a78፺\u187cቾ\ue080\uf082ꮄ\ue886麗\uee8a\ue38c\uf78eﲐﾒ\uf394\uf896\ueb98\uf69aﲜ\ueb9e튠趢쪤햦캨蒪\udaac삮쎰ힲ어얶횸\ud8ba\ud8bc첾닀ꫂꯄꃆ\ua4c8ꟊ\ue2cc\ufdce\ue1d0\ue3d2\ue3d4\uf8d6듘뫚드뇞", num));
			num2 = 19;
			continue;
			IL_02D3:
			num3 = this.ᜀ(A_0, ClipboardData.b("ཨɪὬᱮհ㽲ᱴ\u1976ᱸ㡺ᕼṾ\uf380\uf082", num), ClipboardData.b("ŨὪᥬὮ䭰屲婴Ѷ\u1a78፺\u187cቾ\ue080\uf082ꮄ\ue886麗\uee8a\ue38c\uf78eﲐﾒ\uf394\uf896\ueb98\uf69aﲜ\ueb9e튠趢쪤햦캨蒪\udaac삮쎰ힲ어얶횸\ud8ba\ud8bc첾닀ꫂꯄꃆ\ua4c8ꟊ\ue2cc\ufdce\ue1d0\ue3d2\ue3d4\uf8d6듘뫚드뇞", num));
			num2 = 12;
			continue;
			IL_0341:
			num3 = this.ᜀ(A_0, ClipboardData.b("ཨɪὬᱮհ㽲ᱴ\u1976ᱸ", num), ClipboardData.b("ŨὪᥬὮ䭰屲婴Ѷ\u1a78፺\u187cቾ\ue080\uf082ꮄ\ue886麗\uee8a\ue38c\uf78eﲐﾒ\uf394\uf896\ueb98\uf69aﲜ\ueb9e튠趢쪤햦캨蒪\udaac삮쎰ힲ어얶횸\ud8ba\ud8bc첾닀ꫂꯄꃆ\ua4c8ꟊ\ue2cc\ufdce\ue1d0\ue3d2\ue3d4\uf8d6듘뫚드뇞", num));
			num2 = 4;
		}
	}

	// Token: 0x06001F97 RID: 8087 RVA: 0x00217674 File Offset: 0x00216674
	private void ᜁ(XmlReader A_0, ParagraphFormat A_1)
	{
		int num = 19;
		for (;;)
		{
			string attribute = A_0.GetAttribute(ClipboardData.b("\u0f78\u1a7aᅼ", num), ClipboardData.b("ᅸ\u0f7aॼ\u0f7e뮀겂ꪄ\uf486\uea88\ue38a\ue88c\ue28e\uf090\ue092뮔\uf896\ue998ﺚ\uf39c\ue79e철쾢쎤좦\udba8욪첬\udbae슰鶲\udab4얶\udeb8钺쪼킾돀Ꟃ뗄뗆ꛈ\ua8ca\ua8cc볎ꋐ뫒믔냖듘럚\uf2dc\uedde퇠폢폤죦蓨諪蓬臮", num));
			int num2 = 0;
			for (;;)
			{
				string text;
				switch (num2)
				{
				case 0:
					if (attribute != null)
					{
						num2 = 7;
						continue;
					}
					return;
				case 1:
					num2 = 13;
					continue;
				case 2:
					goto IL_011A;
				case 3:
					if ((text = attribute) != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_011A;
				case 4:
					num2 = 9;
					continue;
				case 5:
					num2 = 6;
					continue;
				case 6:
					if (true)
					{
					}
					if (!(text == ClipboardData.b("ᕸᑺ\u0a7c㑾\ue080\uf082\ued84\uee86\ued88\uea8a", num)))
					{
						num2 = 1;
						continue;
					}
					goto IL_00A0;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01A6;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 8:
					num2 = 11;
					continue;
				case 9:
					if (!(text == ClipboardData.b("\u1a78Ṻ፼\u0b7e\ue480\uf182", num)))
					{
						num2 = 8;
						continue;
					}
					goto IL_0112;
				case 10:
					return;
				case 11:
					if (!(text == ClipboardData.b("\u0b78ቺ\u1a7c\u177e\uf580", num)))
					{
						num2 = 5;
						continue;
					}
					goto IL_00A0;
				case 12:
					num2 = 2;
					continue;
				case 13:
					goto IL_01A6;
				}
				break;
				IL_011A:
				A_1.HorizontalAlignment = Spire.Doc.Documents.HorizontalAlignment.Left;
				num2 = 10;
				continue;
				IL_01A6:
				if (text == ClipboardData.b("᭸ᑺॼ\u177e", num))
				{
					goto IL_00ED;
				}
				num2 = 12;
			}
		}
		IL_00A0:
		A_1.HorizontalAlignment = Spire.Doc.Documents.HorizontalAlignment.Right;
		return;
		IL_00ED:
		A_1.HorizontalAlignment = Spire.Doc.Documents.HorizontalAlignment.Justify;
		return;
		IL_0112:
		A_1.HorizontalAlignment = Spire.Doc.Documents.HorizontalAlignment.Center;
	}

	// Token: 0x06001F98 RID: 8088 RVA: 0x00217850 File Offset: 0x00216850
	private void ᜀ(XmlReader A_0, ParagraphFormat A_1)
	{
		int num = 19;
		for (;;)
		{
			for (;;)
			{
				string text = A_0.GetAttribute(ClipboardData.b("\u1a78ᑺᅼၾ\uf380", num), ClipboardData.b("ᅸ\u0f7aॼ\u0f7e뮀겂ꪄ\uf486\uea88\ue38a\ue88c\ue28e\uf090\ue092뮔\uf896\ue998ﺚ\uf39c\ue79e철쾢쎤좦\udba8욪첬\udbae슰鶲\udab4얶\udeb8钺쪼킾돀Ꟃ뗄뗆ꛈ\ua8ca\ua8cc볎ꋐ뫒믔냖듘럚\uf2dc\uedde퇠폢폤죦蓨諪蓬臮", num));
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						A_1.TextureStyle = this.ᜉ(text);
						num2 = 13;
						continue;
					case 1:
						if (text != null)
						{
							num2 = 0;
							continue;
						}
						return;
					case 2:
						if (text != null)
						{
							num2 = 7;
							continue;
						}
						goto IL_01C9;
					case 3:
						num2 = 10;
						continue;
					case 4:
						A_1.ForeColor = Color.Empty;
						num2 = 8;
						continue;
					case 5:
						goto IL_01C9;
					case 6:
						goto IL_010D;
					case 7:
						if (true)
						{
						}
						num2 = 14;
						continue;
					case 8:
						goto IL_010D;
					case 9:
						if (text != null)
						{
							num2 = 3;
							continue;
						}
						goto IL_010D;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							if (text == ClipboardData.b("ᡸ\u0e7aॼၾ", num))
							{
								num2 = 4;
								continue;
							}
							A_1.BackColor = this.ᜃ(text);
							num2 = 6;
							continue;
						}
						break;
					case 11:
						goto IL_01C9;
					case 12:
						A_1.BackColor = Color.Empty;
						num2 = 5;
						continue;
					case 13:
						return;
					case 14:
						if (text == ClipboardData.b("ᡸ\u0e7aॼၾ", num))
						{
							num2 = 12;
							continue;
						}
						A_1.ForeColor = this.ᜃ(text);
						num2 = 11;
						continue;
					}
					break;
					IL_010D:
					text = A_0.GetAttribute(ClipboardData.b("\u0f78\u1a7aᅼ", num), ClipboardData.b("ᅸ\u0f7aॼ\u0f7e뮀겂ꪄ\uf486\uea88\ue38a\ue88c\ue28e\uf090\ue092뮔\uf896\ue998ﺚ\uf39c\ue79e철쾢쎤좦\udba8욪첬\udbae슰鶲\udab4얶\udeb8钺쪼킾돀Ꟃ뗄뗆ꛈ\ua8ca\ua8cc볎ꋐ뫒믔냖듘럚\uf2dc\uedde퇠폢폤죦蓨諪蓬臮", num));
					num2 = 1;
					continue;
					IL_01C9:
					text = A_0.GetAttribute(ClipboardData.b("ὸቺᅼ\u137e", num), ClipboardData.b("ᅸ\u0f7aॼ\u0f7e뮀겂ꪄ\uf486\uea88\ue38a\ue88c\ue28e\uf090\ue092뮔\uf896\ue998ﺚ\uf39c\ue79e철쾢쎤좦\udba8욪첬\udbae슰鶲\udab4얶\udeb8钺쪼킾돀Ꟃ뗄뗆ꛈ\ua8ca\ua8cc볎ꋐ뫒믔냖듘럚\uf2dc\uedde퇠폢폤죦蓨諪蓬臮", num));
					num2 = 9;
				}
			}
		}
	}

	// Token: 0x06001F99 RID: 8089 RVA: 0x00217A84 File Offset: 0x00216A84
	private void ᜁ(XmlReader A_0, IDocumentObject A_1)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 14;
			for (;;)
			{
				DictionaryEntry dictionaryEntry;
				bool flag;
				string attribute;
				switch (num2)
				{
				case 0:
					goto IL_01B7;
				case 1:
					goto IL_01B7;
				case 2:
					goto IL_01B7;
				case 3:
					if (this.ᜂ(A_0))
					{
						num2 = 23;
						continue;
					}
					goto IL_01B7;
				case 4:
					goto IL_01B7;
				case 5:
					if (!(A_0.LocalName != ClipboardData.b("ٴቶ\u1a78\u0f7a\u2d7cൾ", num)))
					{
						num2 = 27;
						continue;
					}
					num2 = 13;
					continue;
				case 6:
					goto IL_01B7;
				case 7:
					goto IL_03BA;
				case 8:
					if (!((string)dictionaryEntry.Key == ClipboardData.b("ᵴͶ൸\u0b7a䝼偾꺀\uf082\ue684\uef86\uec88\ue68a\uec8cﲎ뾐ﲒ\ue594\uf296\uf798\ue39a\uf09c\uf39e잠첢\ud7a4쪦좨\udfaa\udeac膮\udeb0솲튴颶횸\uddba\udbbc횾ꋀꛂ臄\ua8c6\uaac8뻊ꃌ\uaace뿐\ua7d2䀹\ue5d6\ue9d8\uebda\uebdc\uf0de鏠蛢觤蛦鷨苪苬臮苰鯲鳴蟶諸퓺闼髾怀朂怄甆", num)))
					{
						num2 = 20;
						continue;
					}
					num2 = 32;
					continue;
				case 9:
					goto IL_01B7;
				case 10:
					goto IL_0112;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						num2 = 41;
						continue;
					}
					break;
				case 12:
					goto IL_07DC;
				case 13:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 17;
						continue;
					}
					A_0.Read();
					num2 = 12;
					continue;
				case 15:
					goto IL_01B7;
				case 16:
					goto IL_03BA;
				case 17:
					num2 = 29;
					continue;
				case 18:
					flag = false;
					goto IL_0524;
				case 19:
				{
					string localName;
					int num3;
					if (spr᧓.\u1772.TryGetValue(localName, out num3))
					{
						num2 = 11;
						continue;
					}
					goto IL_01B7;
				}
				case 20:
					num2 = 18;
					continue;
				case 21:
					goto IL_01B7;
				case 22:
					goto IL_01B7;
				case 23:
					(A_1 as Section).PageSetup.Margins.Right += this.ᜊ;
					num2 = 33;
					continue;
				case 24:
					goto IL_01B7;
				case 25:
					goto IL_01B7;
				case 26:
					num2 = 28;
					continue;
				case 27:
					return;
				case 28:
					goto IL_01B7;
				case 29:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 39;
						continue;
					}
					goto IL_01B7;
				}
				case 30:
					goto IL_01B7;
				case 31:
					if (spr᧓.\u1772 == null)
					{
						num2 = 34;
						continue;
					}
					goto IL_062B;
				case 32:
					flag = true;
					goto IL_0524;
				case 33:
					goto IL_01B7;
				case 34:
					spr᧓.\u1772 = new Dictionary<string, int>(18)
					{
						{
							ClipboardData.b("፴ᡶᙸ\u0f7a\u187cൾ펀\ue682\ue384\ue286ﮈ\uee8a\ue38c\uec8e\uf490", num),
							0
						},
						{
							ClipboardData.b("ᵴቶᡸὺ\u187cൾ펀\ue682\ue384\ue286ﮈ\uee8a\ue38c\uec8e\uf490", num),
							1
						},
						{
							ClipboardData.b("Ŵ\u0e76ॸṺ", num),
							2
						},
						{
							ClipboardData.b("մၶ⩸ź", num),
							3
						},
						{
							ClipboardData.b("մၶ㑸\u1a7a\u0f7c", num),
							4
						},
						{
							ClipboardData.b("ᙴᡶᕸࡺ", num),
							5
						},
						{
							ClipboardData.b("ŴṶ൸\u177a\u187c⽾\ue680", num),
							6
						},
						{
							ClipboardData.b("մၶ㭸ᑺ\u0f7c᭾\ue480\uf182\uf684", num),
							7
						},
						{
							ClipboardData.b("ᅴᡶ\u1a78㱺\u0f7cᙾ\ue580", num),
							8
						},
						{
							ClipboardData.b("ʹ㙶ᕸቺ\u1a7cᅾ", num),
							9
						},
						{
							ClipboardData.b("ᥴ\u1976㝸\u0e7aၼ⭾\uf880\uf382\ue084", num),
							10
						},
						{
							ClipboardData.b("፴ᡶᙸ\u0f7a፼ၾ\uf580\ue682햄\uf586", num),
							11
						},
						{
							ClipboardData.b("\u1074\u1976ᵸᕺቼ\u0b7e\ue480펂\uf784", num),
							12
						},
						{
							ClipboardData.b("ŴቶŸ\u0f7a㥼ᙾ\uf380\ue682\ue684\uf386\ue088\ue48a\ue38c", num),
							13
						},
						{
							ClipboardData.b("ݴͶᕸ㱺ࡼ\u0b7e\uf580\ue682\uf784", num),
							14
						},
						{
							ClipboardData.b("մၶ㝸\u0e7aၼ⭾\uf880\uf382\ue084", num),
							15
						},
						{
							ClipboardData.b("\u1774Ṷᵸቺ", num),
							16
						},
						{
							ClipboardData.b("፴ᡶ\u0b78ᙺ\u2d7cൾ\uee80\uf782", num),
							17
						}
					};
					num2 = 43;
					continue;
				case 35:
					goto IL_075E;
				case 36:
					if (A_1 == null)
					{
						num2 = 35;
						continue;
					}
					num2 = 44;
					continue;
				case 37:
					goto IL_01B7;
				case 38:
					goto IL_01B7;
				case 39:
					num2 = 31;
					continue;
				case 40:
					return;
				case 41:
				{
					int num3;
					switch (num3)
					{
					case 0:
					case 1:
						dictionaryEntry = this.ᜎ[A_0.GetAttribute(ClipboardData.b("ݴ䵶ၸὺ", num))];
						attribute = A_0.GetAttribute(ClipboardData.b("Ŵ\u0e76ॸṺ", num), ClipboardData.b("ᵴͶ൸\u0b7a䝼偾꺀\uf082\ue684\uef86\uec88\ue68a\uec8cﲎ뾐ﲒ\ue594\uf296\uf798\ue39a\uf09c\uf39e잠첢\ud7a4쪦좨\udfaa\udeac膮\udeb0솲튴颶캸풺쾼\udbbe뇀뇂\uaac4꓆곈룊뻌ꛎ뿐듒룔믖\uf6d8\ue9da\ueddc\uefdeퟠ쳢裤蛦胨藪", num));
						num2 = 8;
						continue;
					case 2:
					{
						string attribute2 = A_0.GetAttribute(ClipboardData.b("ʹᙶᕸ", num), ClipboardData.b("ᵴͶ൸\u0b7a䝼偾꺀\uf082\ue684\uef86\uec88\ue68a\uec8cﲎ뾐ﲒ\ue594\uf296\uf798\ue39a\uf09c\uf39e잠첢\ud7a4쪦좨\udfaa\udeac膮\udeb0솲튴颶캸풺쾼\udbbe뇀뇂\uaac4꓆곈룊뻌ꛎ뿐듒룔믖\uf6d8\ue9da\ueddc\uefdeퟠ쳢裤蛦胨藪", num));
						this.ᜀ(A_1 as Section, attribute2);
						num2 = 38;
						continue;
					}
					case 3:
						this.ᜀ(A_0, A_1 as Section);
						num2 = 4;
						continue;
					case 4:
						this.ᜁ(A_0, A_1 as Section);
						num2 = 25;
						continue;
					case 5:
						this.ᜄ(A_0, A_1 as Section);
						if (true)
						{
						}
						num2 = 2;
						continue;
					case 6:
						(A_1 as Section).PageSetup.DifferentFirstPageHeaderFooter = true;
						num2 = 6;
						continue;
					case 7:
						this.ᜅ(A_0, A_1 as Section);
						num2 = 9;
						continue;
					case 8:
						this.ᜆ(A_0, A_1 as Section);
						num2 = 24;
						continue;
					case 9:
						this.ᜇ(A_0, A_1 as Section);
						num2 = 15;
						continue;
					case 10:
						this.ᜈ(A_0, A_1 as Section);
						num2 = 42;
						continue;
					case 11:
						this.ᜃ(A_0, true);
						num2 = 21;
						continue;
					case 12:
						this.ᜃ(A_0, false);
						num2 = 37;
						continue;
					case 13:
						this.ᜀ(A_0, A_1 as Section);
						num2 = 45;
						continue;
					case 14:
						num2 = 3;
						continue;
					case 15:
						this.ᜉ(A_0, A_1 as Section);
						num2 = 30;
						continue;
					case 16:
						(A_1 as Section).PageSetup.Bidi = this.ᜂ(A_0);
						num2 = 22;
						continue;
					case 17:
						(A_1 as Section).ProtectForm = this.ᜂ(A_0);
						num2 = 0;
						continue;
					default:
						num2 = 26;
						continue;
					}
					break;
				}
				case 42:
					goto IL_01B7;
				case 43:
					goto IL_062B;
				case 44:
					if (A_0.IsEmptyElement)
					{
						num2 = 40;
						continue;
					}
					A_0.Read();
					this.ᜀ(A_0);
					num2 = 16;
					continue;
				case 45:
					goto IL_01B7;
				case 46:
					goto IL_07DC;
				}
				if (A_0.LocalName != ClipboardData.b("ٴቶ\u1a78\u0f7a\u2d7cൾ", num))
				{
					num2 = 10;
					continue;
				}
				num2 = 36;
				continue;
				IL_01B7:
				A_0.Read();
				num2 = 46;
				continue;
				IL_03BA:
				num2 = 5;
				continue;
				IL_0524:
				bool flag2 = flag;
				spr\u22A5 spr_u22A = this.ᜀ(ClipboardData.b("ɴᡶ\u0b78ὺ剼", num), dictionaryEntry.Value.ToString());
				this.ᜋ = dictionaryEntry.Value.ToString() + ClipboardData.b("孴նᱸ\u177a\u0e7c", num);
				this.ᜀ(this.ᜄ.LastSection.HeadersFooters, spr_u22A, attribute, flag2);
				this.ᜋ = "";
				num2 = 1;
				continue;
				IL_062B:
				num2 = 19;
				continue;
				IL_07DC:
				this.ᜀ(A_0);
				num2 = 7;
			}
			IL_0112:
			throw new XmlException(ClipboardData.b("♴ቶ\u1a78\u0f7aᑼၾ\uef80ꎂ\uf584\uf586\ue688ﮊ\ue88cﶎ\ue590朗\uf094\ue496", num));
			IL_075E:
			throw new ArgumentException(ClipboardData.b("♴ቶ\u1a78\u0f7aᑼၾ\uef80ꎂ\uf684\uef86\ue688ﺊ\ue18c\ueb8e놐ﶒ杖\ue396릘連\uf89c뾞쾠횢즤쮦", num));
		}
		}
	}

	// Token: 0x06001F9A RID: 8090 RVA: 0x00218320 File Offset: 0x00217320
	private void ᜀ(HeadersFooters A_0, spr\u22A5 A_1, string A_2, bool A_3)
	{
		int num = 6;
		for (;;)
		{
			IDocumentObject documentObject = null;
			XmlReader xmlReader = spr\u23D7.ᜀ(A_1.ᜁ());
			int num2 = 16;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					documentObject = A_0.OddHeader;
					num2 = 6;
					continue;
				case 1:
					if (!(A_2 == ClipboardData.b("੫ݭɯűs", num)))
					{
						num2 = 18;
						continue;
					}
					num2 = 20;
					continue;
				case 2:
					if (documentObject != null)
					{
						num2 = 3;
						continue;
					}
					return;
				case 3:
					xmlReader.MoveToContent();
					this.ᜏ(xmlReader, documentObject);
					num2 = 10;
					continue;
				case 4:
					goto IL_01CB;
				case 5:
					if (!(A_2 == ClipboardData.b("५ᡭᕯᱱ", num)))
					{
						num2 = 21;
						continue;
					}
					num2 = 12;
					continue;
				case 6:
					goto IL_01CB;
				case 7:
					goto IL_01CB;
				case 8:
					goto IL_01CB;
				case 9:
					num2 = 23;
					continue;
				case 10:
					return;
				case 11:
					goto IL_01CB;
				case 12:
					if (A_3)
					{
						num2 = 14;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01F0;
					default:
						if (false)
						{
						}
						documentObject = A_0.EvenFooter;
						num2 = 7;
						continue;
					}
					break;
				case 13:
					goto IL_01CB;
				case 14:
					documentObject = A_0.EvenHeader;
					goto IL_01F0;
				case 15:
					num2 = 1;
					continue;
				case 16:
					if (A_2 != null)
					{
						num2 = 9;
						continue;
					}
					goto IL_01CB;
				case 17:
					goto IL_01CB;
				case 18:
					num2 = 5;
					continue;
				case 19:
					if (A_3)
					{
						num2 = 0;
						continue;
					}
					documentObject = A_0.OddFooter;
					num2 = 11;
					continue;
				case 20:
					if (A_3)
					{
						if (true)
						{
						}
						num2 = 22;
						continue;
					}
					documentObject = A_0.FirstPageFooter;
					num2 = 8;
					continue;
				case 21:
					num2 = 4;
					continue;
				case 22:
					documentObject = A_0.FirstPageHeader;
					num2 = 13;
					continue;
				case 23:
					if (!(A_2 == ClipboardData.b("\u086b୭ᙯ፱ų\u1a75౷", num)))
					{
						num2 = 15;
						continue;
					}
					num2 = 19;
					continue;
				}
				break;
				IL_01CB:
				num2 = 2;
				continue;
				IL_01F0:
				num2 = 17;
			}
		}
	}

	// Token: 0x06001F9B RID: 8091 RVA: 0x002185B8 File Offset: 0x002175B8
	private void ᜃ(XmlReader A_0, bool A_1)
	{
		int num = 0;
		for (;;)
		{
			IL_008C:
			string localName = A_0.LocalName;
			A_0.Read();
			this.ᜀ(A_0);
			int num2 = 18;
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
					case 0:
					{
						string localName2;
						if (!(localName2 == ClipboardData.b("ᙥݧᥩ", num)))
						{
							num2 = 2;
							continue;
						}
						string attribute = A_0.GetAttribute(ClipboardData.b("ၥ१٩", num), ClipboardData.b("\u0e65ᱧṩᱫ呭彯嵱ݳᕵၷόᅻώ\uf37f겁\ueb83\uf685\ued87\ue489\uf48b\ue38dﲏ\uf491ﮓ\ue495\uf597ﮙ\ue89b\ued9d躟춡횣솥螧\udda9쎫\udcad풯슱욳\ud9b5\udbb7\udfb9쾻춽\ua9bf곁ꏃꯅ\ua4c7\ue5c9ﻋﻍ\ue0cf\ue4d1ﯓ믕맗동닛", num));
						num2 = 10;
						continue;
					}
					case 1:
						if (!(A_0.LocalName != localName))
						{
							num2 = 16;
							continue;
						}
						num2 = 9;
						continue;
					case 2:
						num2 = 7;
						continue;
					case 3:
						goto IL_02DC;
					case 4:
						if (true)
						{
						}
						goto IL_0196;
					case 5:
						this.ᜄ.FooternoteOptions.Position = FootnotePosition.PrintImmediatelyBeneathText;
						num2 = 15;
						continue;
					case 6:
					{
						string attribute;
						if (attribute == ClipboardData.b("ѥ൧ѩ५\u0f6dѯ\u1a71\u2073፵w\u0e79", num))
						{
							num2 = 5;
							continue;
						}
						goto IL_0234;
					}
					case 7:
					{
						string localName2;
						if (!(localName2 == ClipboardData.b("ࡥᵧݩ⩫\u036dѯ", num)))
						{
							num2 = 19;
							continue;
						}
						this.ᜁ(A_0, A_1);
						num2 = 13;
						continue;
					}
					case 8:
						num2 = 0;
						continue;
					case 9:
					{
						string localName2;
						if ((localName2 = A_0.LocalName) != null)
						{
							num2 = 8;
							continue;
						}
						goto IL_0234;
					}
					case 10:
					{
						string attribute;
						if (attribute != null)
						{
							num2 = 22;
							continue;
						}
						goto IL_0234;
					}
					case 11:
						num2 = 3;
						continue;
					case 12:
						goto IL_0234;
					case 13:
						goto IL_0234;
					case 14:
					{
						string localName2;
						if (!(localName2 == ClipboardData.b("ࡥᵧݩ㽫\u1a6dᅯqs", num)))
						{
							num2 = 11;
							continue;
						}
						this.ᜂ(A_0, A_1);
						num2 = 17;
						continue;
					}
					case 15:
						goto IL_0234;
					case 16:
						return;
					case 17:
						goto IL_0234;
					case 18:
						goto IL_0196;
					case 19:
						num2 = 20;
						continue;
					case 20:
					{
						string localName2;
						if (!(localName2 == ClipboardData.b("ࡥᵧݩ㹫୭\u036fٱᕳѵ౷", num)))
						{
							num2 = 21;
							continue;
						}
						this.ᜀ(A_0, A_1);
						num2 = 12;
						continue;
					}
					case 21:
						num2 = 14;
						continue;
					case 22:
						num2 = 6;
						continue;
					}
					goto IL_008C;
					IL_0196:
					num2 = 1;
					continue;
				}
				IL_0234:
				A_0.Read();
				this.ᜀ(A_0);
				num2 = 4;
				continue;
				IL_02DC:
				goto IL_0234;
			}
		}
	}

	// Token: 0x06001F9C RID: 8092 RVA: 0x002188A8 File Offset: 0x002178A8
	private void ᜂ(XmlReader A_0, bool A_1)
	{
		int num = 13;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_009E:
			num2 = 1;
			break;
		default:
			if (false)
			{
			}
			goto IL_0047;
		}
		string attribute;
		for (;;)
		{
			IL_0031:
			switch (num2)
			{
			case 0:
				return;
			case 1:
				if (A_1)
				{
					num2 = 3;
					continue;
				}
				goto IL_00B4;
			case 2:
				if (true)
				{
				}
				if (attribute == null)
				{
					num2 = 0;
					continue;
				}
				goto IL_009E;
			case 3:
				goto IL_00B1;
			}
			goto IL_0047;
		}
		return;
		IL_00B1:
		this.ᜄ.FooternoteOptions.StartNumber = int.Parse(attribute);
		return;
		IL_00B4:
		this.ᜄ.EndnoteOptions.StartNumber = int.Parse(attribute);
		return;
		IL_0047:
		attribute = A_0.GetAttribute(ClipboardData.b("ղᑴ᭶", num), ClipboardData.b("\u1b72ŴͶॸ䅺剼偾\uf280\ue082\ued84\ue286\ue488\uea8aﺌꆎﺐ\ue392\uf094練\ue198\uf69a\uf19c咽캠톢좤욦\udda8\ud8aa莬삮쎰풲骴삶횸즺\ud9bc쾾돀곂ꛄꋆ뫈룊\ua4ccꇎ뛐뻒맔\uf8d6\uebd8\uebda\ueddc\ue9de컠転蓤軦蟨", num));
		num2 = 2;
		goto IL_0031;
	}

	// Token: 0x06001F9D RID: 8093 RVA: 0x00218980 File Offset: 0x00217980
	private void ᜁ(XmlReader A_0, bool A_1)
	{
		int num = 5;
		for (;;)
		{
			string attribute = A_0.GetAttribute(ClipboardData.b("ᵪ౬\u036e", num), ClipboardData.b("\u036aᥬ\u1b6eŰ䥲婴塶\u0a78\u187aᕼ\u1a7e\uec80\ue282\uf684ꦆ\ue688ﮊ\ue88c\ue18e\ue990ﺒ璉\uf196\uf698\ue99a\uf09cﺞ햠킢认좦\udba8첪芬\ud8ae\udeb0솲톴잶쮸풺\udebc\udabe닀냂계꧆껈ꛊꇌ\ue0ce\ue3d0\ue3d2\ue5d4\ue1d6\uf6d8뛚볜뛞迠", num));
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 13;
					continue;
				case 1:
					if (A_1)
					{
						num2 = 16;
						continue;
					}
					goto IL_02F8;
				case 2:
					if (attribute == null)
					{
						num2 = 4;
						continue;
					}
					num2 = 22;
					continue;
				case 3:
					num2 = 15;
					continue;
				case 4:
					return;
				case 5:
				{
					string text;
					if (!(text == ClipboardData.b("ṪᵬὮᑰŲ❴ᡶᑸ\u1a7a፼", num)))
					{
						num2 = 19;
						continue;
					}
					num2 = 9;
					continue;
				}
				case 6:
				{
					string text;
					if (!(text == ClipboardData.b("ݪɬᡮᑰŲ❴ᡶᑸ\u1a7a፼", num)))
					{
						num2 = 21;
						continue;
					}
					num2 = 11;
					continue;
				}
				case 7:
					goto IL_0214;
				case 8:
					num2 = 18;
					continue;
				case 9:
					if (A_1)
					{
						num2 = 24;
						continue;
					}
					this.ᜄ.EndnoteOptions.NumberFormat = FootEndnoteNumberFormat.UpperCaseRoman;
					num2 = 7;
					continue;
				case 10:
					num2 = 6;
					continue;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02C4;
					default:
						if (false)
						{
						}
						if (A_1)
						{
							num2 = 17;
							continue;
						}
						goto IL_0111;
					}
					break;
				case 12:
					goto IL_0235;
				case 13:
				{
					string text;
					if (!(text == ClipboardData.b("ṪᵬὮᑰŲ㥴ቶ൸\u0f7a\u187cൾ", num)))
					{
						num2 = 10;
						continue;
					}
					num2 = 14;
					continue;
				}
				case 14:
					if (A_1)
					{
						goto IL_02C4;
					}
					goto IL_00B9;
				case 15:
				{
					string text;
					if (!(text == ClipboardData.b("ݪɬᡮᑰŲ㥴ቶ൸\u0f7a\u187cൾ", num)))
					{
						num2 = 0;
						continue;
					}
					num2 = 1;
					continue;
				}
				case 16:
					goto IL_01A1;
				case 17:
					goto IL_0365;
				case 18:
				{
					string text;
					if (!(text == ClipboardData.b("ཪ\u086c౮ᡰṲᑴ᭶", num)))
					{
						num2 = 3;
						continue;
					}
					num2 = 20;
					continue;
				}
				case 19:
					return;
				case 20:
					if (A_1)
					{
						num2 = 12;
						continue;
					}
					goto IL_02E6;
				case 21:
					num2 = 5;
					continue;
				case 22:
				{
					string text;
					if ((text = attribute) != null)
					{
						num2 = 8;
						continue;
					}
					goto IL_036A;
				}
				case 23:
					goto IL_02CF;
				case 24:
					goto IL_01F3;
				}
				break;
				IL_02C4:
				num2 = 23;
			}
		}
		return;
		IL_00B9:
		this.ᜄ.EndnoteOptions.NumberFormat = FootEndnoteNumberFormat.UpperCaseLetter;
		return;
		IL_0111:
		this.ᜄ.EndnoteOptions.NumberFormat = FootEndnoteNumberFormat.LowerCaseRoman;
		return;
		IL_01A1:
		this.ᜄ.FooternoteOptions.NumberFormat = FootEndnoteNumberFormat.LowerCaseLetter;
		return;
		IL_01F3:
		this.ᜄ.FooternoteOptions.NumberFormat = FootEndnoteNumberFormat.UpperCaseRoman;
		return;
		IL_0214:
		goto IL_036A;
		IL_0235:
		this.ᜄ.FooternoteOptions.NumberFormat = FootEndnoteNumberFormat.Arabic;
		return;
		IL_02CF:
		this.ᜄ.FooternoteOptions.NumberFormat = FootEndnoteNumberFormat.UpperCaseLetter;
		return;
		IL_02E6:
		this.ᜄ.EndnoteOptions.NumberFormat = FootEndnoteNumberFormat.Arabic;
		return;
		IL_02F8:
		this.ᜄ.EndnoteOptions.NumberFormat = FootEndnoteNumberFormat.LowerCaseLetter;
		return;
		IL_0365:
		this.ᜄ.FooternoteOptions.NumberFormat = FootEndnoteNumberFormat.LowerCaseRoman;
		return;
		IL_036A:
		if (true)
		{
		}
	}

	// Token: 0x06001F9E RID: 8094 RVA: 0x00218D00 File Offset: 0x00217D00
	private void ᜀ(XmlReader A_0, bool A_1)
	{
		int num = 5;
		for (;;)
		{
			string attribute = A_0.GetAttribute(ClipboardData.b("ᵪ౬\u036e", num), ClipboardData.b("\u036aᥬ\u1b6eŰ䥲婴塶\u0a78\u187aᕼ\u1a7e\uec80\ue282\uf684ꦆ\ue688ﮊ\ue88c\ue18e\ue990ﺒ璉\uf196\uf698\ue99a\uf09cﺞ햠킢认좦\udba8첪芬\ud8ae\udeb0솲톴잶쮸풺\udebc\udabe닀냂계꧆껈ꛊꇌ\ue0ce\ue3d0\ue3d2\ue5d4\ue1d6\uf6d8뛚볜뛞迠", num));
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					num2 = 5;
					continue;
				case 1:
					goto IL_0112;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0114;
					default:
						goto IL_0084;
					}
					break;
				case 3:
					if (attribute == null)
					{
						num2 = 2;
						continue;
					}
					num2 = 8;
					continue;
				case 4:
					return;
				case 5:
					if (A_1)
					{
						num2 = 7;
						continue;
					}
					goto IL_0114;
				case 6:
					if (attribute == ClipboardData.b("\u0e6a౬౮ᥰ\u2072\u1074ᑶ൸", num))
					{
						num2 = 0;
						continue;
					}
					return;
				case 7:
					goto IL_00B0;
				case 8:
					if (attribute == ClipboardData.b("\u0e6a౬౮ᥰ⍲ᑴၶᱸ", num))
					{
						num2 = 1;
						continue;
					}
					num2 = 6;
					continue;
				}
				break;
				IL_0114:
				this.ᜄ.EndnoteOptions.RestartRule = EndnoteRestartRule.RestartSection;
				num2 = 4;
			}
		}
		IL_0084:
		if (false)
		{
		}
		return;
		IL_00B0:
		this.ᜄ.FooternoteOptions.RestartRule = FootnoteRestartRule.RestartSection;
		return;
		IL_0112:
		this.ᜄ.FooternoteOptions.RestartRule = FootnoteRestartRule.RestartPage;
	}

	// Token: 0x06001F9F RID: 8095 RVA: 0x00218E70 File Offset: 0x00217E70
	private void ᜉ(XmlReader A_0, Section A_1)
	{
		int num = 4;
		for (;;)
		{
			string attribute = A_0.GetAttribute(ClipboardData.b("౩ū\u1a6d", num), ClipboardData.b("ɩᡫ\u1a6do䡱孳奵୷\u1979ᑻ᭽\ued7f\ue381\uf783ꢅ\ue787憎\ue98b\ue08d\ue88fﾑ\uf893\uf095\uf797\ue899\uf19bﾝ풟톡誣즥\udaa7충莫\ud9ad\udfaf삱킳욵쪷햹\udfbb\udbbd뎿뇁귃\ua8c5꿇Ꟊꃋ\ue1cd\ue2cf\ue2d1\ue4d3\ue0d5\uf7d7럙뷛럝軟", num));
			int num2 = 14;
			for (;;)
			{
				string attribute2;
				switch (num2)
				{
				case 0:
					A_1.PageSetup.RestartPageNumbering = true;
					A_1.PageSetup.PageStartingNumber = int.Parse(attribute2);
					num2 = 3;
					continue;
				case 1:
					goto IL_0136;
				case 2:
					if (attribute2 == null)
					{
						return;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_032A;
					default:
						if (false)
						{
						}
						num2 = 16;
						continue;
					}
					break;
				case 3:
					return;
				case 4:
				{
					string text;
					if (!(text == ClipboardData.b("Ὡᱫṭᕯq♳\u1975ᕷ᭹ቻ", num)))
					{
						num2 = 11;
						continue;
					}
					A_1.PageSetup.PageNumberStyle = PageNumberStyle.RomanUpper;
					num2 = 13;
					continue;
				}
				case 5:
				{
					string text;
					if (!(text == ClipboardData.b("\u0e69५൭\u196fάᕳ\u1a75", num)))
					{
						num2 = 7;
						continue;
					}
					goto IL_032A;
				}
				case 6:
				{
					string text;
					if (!(text == ClipboardData.b("٩\u036bᥭᕯq㡳፵౷\u0e79\u197b౽", num)))
					{
						num2 = 10;
						continue;
					}
					A_1.PageSetup.PageNumberStyle = PageNumberStyle.LetterLower;
					num2 = 17;
					continue;
				}
				case 7:
					num2 = 22;
					continue;
				case 8:
					goto IL_0136;
				case 9:
					num2 = 4;
					continue;
				case 10:
					num2 = 20;
					continue;
				case 11:
					num2 = 6;
					continue;
				case 12:
					num2 = 18;
					continue;
				case 13:
					goto IL_0136;
				case 14:
					if (true)
					{
					}
					if ((attribute != null) & (attribute != string.Empty))
					{
						num2 = 12;
						continue;
					}
					goto IL_0136;
				case 15:
					goto IL_0136;
				case 16:
					num2 = 23;
					continue;
				case 17:
					goto IL_0136;
				case 18:
				{
					string text;
					if ((text = attribute) != null)
					{
						num2 = 24;
						continue;
					}
					goto IL_0136;
				}
				case 19:
					num2 = 21;
					continue;
				case 20:
				{
					string text;
					if (!(text == ClipboardData.b("Ὡᱫṭᕯq㡳፵౷\u0e79\u197b౽", num)))
					{
						num2 = 19;
						continue;
					}
					A_1.PageSetup.PageNumberStyle = PageNumberStyle.LetterUpper;
					num2 = 15;
					continue;
				}
				case 21:
					goto IL_0136;
				case 22:
				{
					string text;
					if (!(text == ClipboardData.b("٩\u036bᥭᕯq♳\u1975ᕷ᭹ቻ", num)))
					{
						num2 = 9;
						continue;
					}
					A_1.PageSetup.PageNumberStyle = PageNumberStyle.RomanLower;
					num2 = 8;
					continue;
				}
				case 23:
					if (attribute2 != string.Empty)
					{
						num2 = 0;
						continue;
					}
					return;
				case 24:
					num2 = 5;
					continue;
				}
				break;
				IL_0136:
				attribute2 = A_0.GetAttribute(ClipboardData.b("ᥩᡫ\u0f6dɯٱ", num), ClipboardData.b("ɩᡫ\u1a6do䡱孳奵୷\u1979ᑻ᭽\ued7f\ue381\uf783ꢅ\ue787憎\ue98b\ue08d\ue88fﾑ\uf893\uf095\uf797\ue899\uf19bﾝ풟톡誣즥\udaa7충莫\ud9ad\udfaf삱킳욵쪷햹\udfbb\udbbd뎿뇁귃\ua8c5꿇Ꟊꃋ\ue1cd\ue2cf\ue2d1\ue4d3\ue0d5\uf7d7럙뷛럝軟", num));
				num2 = 2;
				continue;
				IL_032A:
				A_1.PageSetup.PageNumberStyle = PageNumberStyle.Arabic;
				num2 = 1;
			}
		}
	}

	// Token: 0x06001FA0 RID: 8096 RVA: 0x002191C4 File Offset: 0x002181C4
	private void ᜀ(XmlReader A_0, IDocumentObject A_1)
	{
		int num = 10;
		for (;;)
		{
			string attribute = A_0.GetAttribute(ClipboardData.b("ٯ፱ᡳ", num), ClipboardData.b("ᡯٱsٵ䉷啹卻ൽ\ue37f\uea81\ue183\ueb85\ue987黎ꊋ\ue18d\ue08f\uf791望\uee95\uf597\uf699瀞\uf19d튟쾡얣튥\udba7蒩쎫\udcad\ud7af鶱쎳\ud9b5쪷\udeb9첻첽꾿ꇁꇃ뗅믇ꏉꋋ꧍뷏뻑ﯓ\ue4d5\ue8d7\uead9\ueadb\uf1dd跟菡跣裥", num));
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (attribute == null)
					{
						num2 = 11;
						continue;
					}
					num2 = 10;
					continue;
				case 1:
				{
					string text;
					if (!(text == ClipboardData.b("ѯ\u1071♳\u1a75\u2e77", num)))
					{
						num2 = 7;
						continue;
					}
					goto IL_015B;
				}
				case 2:
				{
					string text;
					if (!(text == ClipboardData.b("ᱯq\u2073ᑵ\u2e77", num)))
					{
						num2 = 4;
						continue;
					}
					goto IL_01CD;
				}
				case 3:
				{
					string text;
					if (!(text == ClipboardData.b("ᱯq\u2073ᑵ", num)))
					{
						num2 = 14;
						continue;
					}
					goto IL_0093;
				}
				case 4:
					num2 = 12;
					continue;
				case 5:
					num2 = 3;
					continue;
				case 6:
					num2 = 1;
					continue;
				case 7:
					num2 = 8;
					continue;
				case 8:
					goto IL_01E5;
				case 9:
				{
					string text;
					if (!(text == ClipboardData.b("ቯٱ㡳ѵ", num)))
					{
						num2 = 5;
						continue;
					}
					goto IL_014E;
				}
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01CB;
					default:
					{
						if (false)
						{
						}
						string text;
						if ((text = attribute) != null)
						{
							num2 = 13;
							continue;
						}
						goto IL_0223;
					}
					}
					break;
				case 11:
					goto IL_0086;
				case 12:
				{
					string text;
					if (!(text == ClipboardData.b("ѯ\u1071♳\u1a75", num)))
					{
						num2 = 6;
						continue;
					}
					goto IL_0105;
				}
				case 13:
					num2 = 9;
					continue;
				case 14:
					goto IL_01CB;
				}
				break;
				IL_01CB:
				num2 = 2;
			}
		}
		IL_0086:
		if (true)
		{
		}
		return;
		IL_0093:
		(A_1 as Section).TextDirection = TextDirection.TopToBottom;
		return;
		IL_0105:
		(A_1 as Section).TextDirection = TextDirection.RightToLeft;
		return;
		IL_014E:
		(A_1 as Section).TextDirection = TextDirection.LeftToRightRotated;
		return;
		IL_015B:
		(A_1 as Section).TextDirection = TextDirection.RightToLeftRotated;
		return;
		IL_01CD:
		(A_1 as Section).TextDirection = TextDirection.TopToBottomRotated;
		return;
		IL_01E5:
		IL_0223:
		(A_1 as Section).TextDirection = TextDirection.LeftToRight;
	}

	// Token: 0x06001FA1 RID: 8097 RVA: 0x00219400 File Offset: 0x00218400
	private void ᜈ(XmlReader A_0, Section A_1)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			PageSetup pageSetup;
			for (;;)
			{
				pageSetup = A_1.PageSetup;
				pageSetup.HasLineNumbering = true;
				string text = A_0.GetAttribute(ClipboardData.b("ࡪɬ\u1a6eὰݲ㝴\u0e76", num), ClipboardData.b("\u036aᥬ\u1b6eŰ䥲婴塶\u0a78\u187aᕼ\u1a7e\uec80\ue282\uf684ꦆ\ue688ﮊ\ue88c\ue18e\ue990ﺒ璉\uf196\uf698\ue99a\uf09cﺞ햠킢认좦\udba8첪芬\ud8ae\udeb0솲톴잶쮸풺\udebc\udabe닀냂계꧆껈ꛊꇌ\ue0ce\ue3d0\ue3d2\ue5d4\ue1d6\uf6d8뛚볜뛞迠", num));
				int num2 = 8;
				for (;;)
				{
					float num3;
					switch (num2)
					{
					case 0:
						goto IL_01CA;
					case 1:
						pageSetup.LineNumberingStep = int.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture);
						num2 = 2;
						continue;
					case 2:
						goto IL_0176;
					case 3:
						if (text != null)
						{
							num2 = 18;
							continue;
						}
						return;
					case 4:
						if (true)
						{
						}
						pageSetup.LineNumberingDistanceFromText = num3;
						num2 = 9;
						continue;
					case 5:
					{
						string text2;
						if (!(text2 == ClipboardData.b("ժ\u086cᡮ≰ᙲᙴͶၸᑺ፼", num)))
						{
							num2 = 17;
							continue;
						}
						goto IL_024F;
					}
					case 6:
						num2 = 12;
						continue;
					case 7:
						goto IL_01F4;
					case 8:
						if (text != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_0176;
					case 9:
						goto IL_02C2;
					case 10:
						if (text != null)
						{
							num2 = 11;
							continue;
						}
						goto IL_01F4;
					case 11:
						goto IL_01B4;
					case 12:
					{
						string text2;
						if (text2 == ClipboardData.b("ժ\u086cᡮⅰቲቴቶ", num))
						{
							goto IL_016E;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01B4;
						default:
							if (false)
							{
							}
							num2 = 14;
							continue;
						}
						break;
					}
					case 13:
						if (num3 != 3.4028235E+38f)
						{
							num2 = 4;
							continue;
						}
						goto IL_02C2;
					case 14:
						num2 = 5;
						continue;
					case 15:
						return;
					case 16:
					{
						string text2;
						if (!(text2 == ClipboardData.b("ࡪɬŮհ\u1a72᭴ɶᙸ\u0e7a\u0e7c", num)))
						{
							num2 = 15;
							continue;
						}
						pageSetup.LineNumberingRestartMode = LineNumberingRestartMode.Continuous;
						num2 = 0;
						continue;
					}
					case 17:
						num2 = 16;
						continue;
					case 18:
						num2 = 19;
						continue;
					case 19:
					{
						string text2;
						if ((text2 = text) != null)
						{
							num2 = 6;
							continue;
						}
						return;
					}
					}
					break;
					IL_0176:
					text = A_0.GetAttribute(ClipboardData.b("ᡪᥬ\u0e6eͰݲ", num), ClipboardData.b("\u036aᥬ\u1b6eŰ䥲婴塶\u0a78\u187aᕼ\u1a7e\uec80\ue282\uf684ꦆ\ue688ﮊ\ue88c\ue18e\ue990ﺒ璉\uf196\uf698\ue99a\uf09cﺞ햠킢认좦\udba8첪芬\ud8ae\udeb0솲톴잶쮸풺\udebc\udabe닀냂계꧆껈ꛊꇌ\ue0ce\ue3d0\ue3d2\ue5d4\ue1d6\uf6d8뛚볜뛞迠", num));
					num2 = 10;
					continue;
					IL_01B4:
					pageSetup.LineNumberingStartValue = int.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture) + 1;
					num2 = 7;
					continue;
					IL_01F4:
					num3 = this.ᜀ(A_0, ClipboardData.b("ཪѬᱮհቲ᭴ᑶᱸ", num), ClipboardData.b("\u036aᥬ\u1b6eŰ䥲婴塶\u0a78\u187aᕼ\u1a7e\uec80\ue282\uf684ꦆ\ue688ﮊ\ue88c\ue18e\ue990ﺒ璉\uf196\uf698\ue99a\uf09cﺞ햠킢认좦\udba8첪芬\ud8ae\udeb0솲톴잶쮸풺\udebc\udabe닀냂계꧆껈ꛊꇌ\ue0ce\ue3d0\ue3d2\ue5d4\ue1d6\uf6d8뛚볜뛞迠", num));
					num2 = 13;
					continue;
					IL_02C2:
					text = A_0.GetAttribute(ClipboardData.b("ᥪ\u086cᱮհቲݴͶ", num), ClipboardData.b("\u036aᥬ\u1b6eŰ䥲婴塶\u0a78\u187aᕼ\u1a7e\uec80\ue282\uf684ꦆ\ue688ﮊ\ue88c\ue18e\ue990ﺒ璉\uf196\uf698\ue99a\uf09cﺞ햠킢认좦\udba8첪芬\ud8ae\udeb0솲톴잶쮸풺\udebc\udabe닀냂계꧆껈ꛊꇌ\ue0ce\ue3d0\ue3d2\ue5d4\ue1d6\uf6d8뛚볜뛞迠", num));
					num2 = 3;
				}
			}
			return;
			IL_016E:
			pageSetup.LineNumberingRestartMode = LineNumberingRestartMode.RestartPage;
			return;
			IL_01CA:
			return;
			IL_024F:
			pageSetup.LineNumberingRestartMode = LineNumberingRestartMode.RestartSection;
			return;
		}
		}
	}

	// Token: 0x06001FA2 RID: 8098 RVA: 0x00219714 File Offset: 0x00218714
	private void ᜇ(XmlReader A_0, Section A_1)
	{
		int num = 2;
		for (;;)
		{
			string attribute = A_0.GetAttribute(ClipboardData.b("ṧ୩k", num), ClipboardData.b("gṩᡫṭ䩯嵱孳յ᭷ቹ\u197b\u137d\ue17f\uf181ꪃ\ue985\uf887\uef89\ue28b\uf68dﶏﺑ\uf293秊\uea97\uf799ﶛ\uea9d펟財쮣풥쾧薩\udbab솭슯횱쒳쒵ힷ\ud9b9\ud9bb춽뎿ꯁ\uaac3ꇅꗇꛉ\ue3cbﳍ\ue0cf\ue2d1\ue2d3崙뗗믙뗛냝", num));
			int num2 = 9;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0070;
					default:
						if (false)
						{
						}
						num2 = 11;
						continue;
					}
					break;
				case 1:
					goto IL_0141;
				case 2:
					return;
				case 3:
				{
					string text;
					if (!(text == ClipboardData.b("ᱧթᱫ", num)))
					{
						num2 = 5;
						continue;
					}
					goto IL_011D;
				}
				case 4:
				{
					string text;
					if (!(text == ClipboardData.b("୧ཀྵɫ\u1a6dᕯq", num)))
					{
						num2 = 10;
						continue;
					}
					goto IL_0080;
				}
				case 5:
					if (true)
					{
					}
					num2 = 4;
					continue;
				case 6:
				{
					string text;
					if (!(text == ClipboardData.b("੧թᡫ\u1a6dὯά", num)))
					{
						num2 = 2;
						continue;
					}
					A_1.PageSetup.VerticalAlignment = PageAlignment.Bottom;
					num2 = 1;
					continue;
				}
				case 7:
					num2 = 3;
					continue;
				case 8:
				{
					string text;
					if (!(text == ClipboardData.b("੧թᡫ٭", num)))
					{
						num2 = 12;
						continue;
					}
					goto IL_00C7;
				}
				case 9:
					goto IL_0070;
				case 10:
					num2 = 8;
					continue;
				case 11:
				{
					string text;
					if ((text = attribute) != null)
					{
						num2 = 7;
						continue;
					}
					return;
				}
				case 12:
					num2 = 6;
					continue;
				}
				break;
				IL_0070:
				if (attribute == null)
				{
					return;
				}
				num2 = 0;
			}
		}
		IL_0080:
		A_1.PageSetup.VerticalAlignment = PageAlignment.Middle;
		return;
		IL_00C7:
		A_1.PageSetup.VerticalAlignment = PageAlignment.Justified;
		return;
		IL_011D:
		A_1.PageSetup.VerticalAlignment = PageAlignment.Top;
		return;
		IL_0141:;
	}

	// Token: 0x06001FA3 RID: 8099 RVA: 0x00219900 File Offset: 0x00218900
	private void ᜆ(XmlReader A_0, Section A_1)
	{
		int num = 7;
		for (;;)
		{
			float num2 = this.ᜀ(A_0, ClipboardData.b("Ŭٮὰᙲ╴Ṷ൸\u187aᕼ", num), ClipboardData.b("լ\u1b6eհͲ佴塶噸ࡺṼ\u177e\ue480\uee82\ue484\uf486ꞈ\ue48aﶌ\uea8eﾐ\ueb92\uf894ﮖﾘ\uf49a\uef9c\uf29e삠힢횤覦욨\ud9aa쪬肮우\udcb2잴펶즸즺튼\udcbe꓀냂뛄껆ꟈ곊ꃌꏎﻐ\ue1d2\ue5d4\ue7d6\uefd8\uf4da냜뻞裠跢", num));
			int num3 = 10;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					num3 = 2;
					continue;
				case 1:
					return;
				case 2:
				{
					string text;
					if (!(text == ClipboardData.b("Ŭٮὰᙲٴ㙶\u1778ὺ㹼\u177e\ue080\uf182\uf684", num)))
					{
						num3 = 12;
						continue;
					}
					goto IL_013A;
				}
				case 3:
				{
					string text;
					if (!(text == ClipboardData.b("ṬŮၰͲⅴᡶ㩸፺ᱼൾ\uf280", num)))
					{
						num3 = 9;
						continue;
					}
					A_1.PageSetup.PitchType = GridPitchType.SnapToChars;
					num3 = 4;
					continue;
				}
				case 4:
					return;
				case 5:
				{
					string attribute;
					if (attribute == null)
					{
						return;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0196;
					default:
						if (false)
						{
						}
						num3 = 7;
						continue;
					}
					break;
				}
				case 6:
				{
					string text;
					if (!(text == ClipboardData.b("Ŭٮὰᙲٴ", num)))
					{
						num3 = 0;
						continue;
					}
					goto IL_0086;
				}
				case 7:
					goto IL_0196;
				case 8:
				{
					string text;
					string attribute;
					if ((text = attribute) != null)
					{
						num3 = 11;
						continue;
					}
					return;
				}
				case 9:
					return;
				case 10:
				{
					if (num2 == 3.4028235E+38f)
					{
						num3 = 1;
						continue;
					}
					A_1.PageSetup.LinePitch = num2;
					string attribute = A_0.GetAttribute(ClipboardData.b("ᥬ᙮Űᙲ", num), ClipboardData.b("լ\u1b6eհͲ佴塶噸ࡺṼ\u177e\ue480\uee82\ue484\uf486ꞈ\ue48aﶌ\uea8eﾐ\ueb92\uf894ﮖﾘ\uf49a\uef9c\uf29e삠힢횤覦욨\ud9aa쪬肮우\udcb2잴펶즸즺튼\udcbe꓀냂뛄껆ꟈ곊ꃌꏎﻐ\ue1d2\ue5d4\ue7d6\uefd8\uf4da냜뻞裠跢", num));
					num3 = 5;
					continue;
				}
				case 11:
					num3 = 6;
					continue;
				case 12:
					num3 = 3;
					continue;
				}
				break;
				IL_0196:
				if (true)
				{
				}
				num3 = 8;
			}
		}
		return;
		IL_0086:
		A_1.PageSetup.PitchType = GridPitchType.LinesOnly;
		return;
		IL_013A:
		A_1.PageSetup.PitchType = GridPitchType.CharsAndLine;
	}

	// Token: 0x06001FA4 RID: 8100 RVA: 0x00219AFC File Offset: 0x00218AFC
	private void ᜅ(XmlReader A_0, Section A_1)
	{
		int num = 14;
		for (;;)
		{
			string attribute = A_0.GetAttribute(ClipboardData.b("\u1b73ၵṷॹ\u197b\u0a7d왿\uf081\ueb83\ueb85", num), ClipboardData.b("ᱳɵ౷\u0a79䙻兽꽿\uf181\ue783\uee85\ued87\ue789\ued8bﶍ뺏\ufd91\ue493\uf395\uf697\ue299\uf19b\uf29d욟춡횣쮥즧\udea9\udfab肭\udfaf삱펳馵쾷햹캻\udabd낿냁ꯃꗅ귇막뿋ꟍ뻏뗑맓뫕\uf7d7\ue8d9\uecdb\ueedd훟췡解蟥臧蓩", num));
			int num2 = 9;
			for (;;)
			{
				string attribute2;
				switch (num2)
				{
				case 0:
					if (attribute2 == ClipboardData.b("\u1a73\u1975౷㱹ᕻ౽\uf37f\uf681풃\ue785\uef87\uef89", num))
					{
						num2 = 1;
						continue;
					}
					goto IL_01C0;
				case 1:
					A_1.PageSetup.PageBordersApplyType = PageBordersApplyType.AllExceptFirstPage;
					num2 = 2;
					continue;
				case 2:
					goto IL_01A2;
				case 3:
					goto IL_0079;
				case 4:
					if (attribute2 != null)
					{
						goto IL_00AD;
					}
					goto IL_01C0;
				case 5:
					if (attribute2 == ClipboardData.b("ታή\u0a77ॹࡻ\u2e7d\ue17f\ue581\ue183", num))
					{
						num2 = 8;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00AD;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				case 6:
					A_1.PageSetup.PageBorderOffsetFrom = ((attribute == ClipboardData.b("ѳ\u1775ίό", num)) ? PageBorderOffsetFrom.PageEdge : PageBorderOffsetFrom.Text);
					if (true)
					{
					}
					num2 = 3;
					continue;
				case 7:
					goto IL_01BE;
				case 8:
					A_1.PageSetup.PageBordersApplyType = PageBordersApplyType.FirstPage;
					num2 = 7;
					continue;
				case 9:
					if (attribute != null)
					{
						num2 = 11;
						continue;
					}
					goto IL_0079;
				case 10:
					num2 = 5;
					continue;
				case 11:
					num2 = 6;
					continue;
				}
				break;
				IL_0079:
				attribute2 = A_0.GetAttribute(ClipboardData.b("\u1073ή୷\u0a79ၻώ勵", num), ClipboardData.b("ᱳɵ౷\u0a79䙻兽꽿\uf181\ue783\uee85\ued87\ue789\ued8bﶍ뺏\ufd91\ue493\uf395\uf697\ue299\uf19b\uf29d욟춡횣쮥즧\udea9\udfab肭\udfaf삱펳馵쾷햹캻\udabd낿냁ꯃꗅ귇막뿋ꟍ뻏뗑맓뫕\uf7d7\ue8d9\uecdb\ueedd훟췡解蟥臧蓩", num));
				num2 = 4;
				continue;
				IL_00AD:
				num2 = 10;
			}
		}
		IL_01A2:
		IL_01BE:
		IL_01C0:
		this.ᜂ(A_0, A_1);
	}

	// Token: 0x06001FA5 RID: 8101 RVA: 0x00219CD4 File Offset: 0x00218CD4
	private void ᜄ(XmlReader A_0, Section A_1)
	{
		int num = 14;
		for (;;)
		{
			IL_005B:
			string attribute = A_0.GetAttribute(ClipboardData.b("ݳ፵ࡷ", num), ClipboardData.b("ᱳɵ౷\u0a79䙻兽꽿\uf181\ue783\uee85\ued87\ue789\ued8bﶍ뺏\ufd91\ue493\uf395\uf697\ue299\uf19b\uf29d욟춡횣쮥즧\udea9\udfab肭\udfaf삱펳馵쾷햹캻\udabd낿냁ꯃꗅ귇막뿋ꟍ뻏뗑맓뫕\uf7d7\ue8d9\uecdb\ueedd훟췡解蟥臧蓩", num));
			int num2 = 0;
			for (;;)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00DB;
				default:
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						if (attribute != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_0096;
					case 1:
						num2 = 2;
						continue;
					case 2:
						goto IL_00DB;
					case 3:
						goto IL_0096;
					case 4:
						if (!this.ᜇ(A_0))
						{
							num2 = 5;
							continue;
						}
						goto IL_011D;
					case 5:
						goto IL_00B5;
					case 6:
						A_1.PageSetup.DrawLinesBetweenCols = true;
						num2 = 3;
						continue;
					}
					goto IL_005B;
				}
				IL_0096:
				num2 = 4;
				continue;
				IL_00DB:
				if (!(attribute == ClipboardData.b("䕳", num)))
				{
					goto IL_0096;
				}
				num2 = 6;
			}
		}
		IL_00B5:
		A_1.Columns.OwnerSection.PageSetup.EqualColumnWidth = false;
		this.ᜂ(A_0, A_1);
		return;
		IL_011D:
		A_1.Columns.OwnerSection.PageSetup.EqualColumnWidth = true;
		this.ᜃ(A_0, A_1);
	}

	// Token: 0x06001FA6 RID: 8102 RVA: 0x00219E1C File Offset: 0x00218E1C
	private bool ᜇ(XmlReader A_0)
	{
		int num = 4;
		while (!(A_0.GetAttribute(ClipboardData.b("ཀྵᵫ\u1b6dᅯṱ⍳ήᱷ\u0e79ᑻ", num), ClipboardData.b("ɩᡫ\u1a6do䡱孳奵୷\u1979ᑻ᭽\ued7f\ue381\uf783ꢅ\ue787憎\ue98b\ue08d\ue88fﾑ\uf893\uf095\uf797\ue899\uf19bﾝ풟톡誣즥\udaa7충莫\ud9ad\udfaf삱킳욵쪷햹\udfbb\udbbd뎿뇁귃\ua8c5꿇Ꟊꃋ\ue1cd\ue2cf\ue2d1\ue4d3\ue0d5\uf7d7럙뷛럝軟", num)) == ClipboardData.b("婩", num)))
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
				if (true)
				{
				}
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001FA7 RID: 8103 RVA: 0x00219E9C File Offset: 0x00218E9C
	private void ᜃ(XmlReader A_0, Section A_1)
	{
		int num = 7;
		switch (0)
		{
		default:
			for (;;)
			{
				IL_006C:
				float num2 = A_1.PageSetup.PageSize.Width * 20f;
				float num3 = A_1.PageSetup.Margins.Left * 20f;
				float num4 = A_1.PageSetup.Margins.Right * 20f;
				float num5 = 0f;
				float num6 = 0f;
				int num7 = 1;
				for (;;)
				{
					IL_00C5:
					int num8 = 7;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00C5;
						default:
						{
							if (true)
							{
							}
							if (false)
							{
							}
							int num9;
							switch (num8)
							{
							case 0:
								goto IL_01CF;
							case 1:
								if (A_0.GetAttribute(ClipboardData.b("ṬὮၰ\u1072\u1074", num), ClipboardData.b("լ\u1b6eհͲ佴塶噸ࡺṼ\u177e\ue480\uee82\ue484\uf486ꞈ\ue48aﶌ\uea8eﾐ\ueb92\uf894ﮖﾘ\uf49a\uef9c\uf29e삠힢횤覦욨\ud9aa쪬肮우\udcb2잴펶즸즺튼\udcbe꓀냂뛄껆ꟈ곊ꃌꏎﻐ\ue1d2\ue5d4\ue7d6\uefd8\uf4da냜뻞裠跢", num)) != null)
								{
									num8 = 9;
									continue;
								}
								goto IL_0233;
							case 2:
								goto IL_01CF;
							case 3:
								num7 = int.Parse(A_0.GetAttribute(ClipboardData.b("\u036c\u1a6eᱰ", num), ClipboardData.b("լ\u1b6eհͲ佴塶噸ࡺṼ\u177e\ue480\uee82\ue484\uf486ꞈ\ue48aﶌ\uea8eﾐ\ueb92\uf894ﮖﾘ\uf49a\uef9c\uf29e삠힢횤覦욨\ud9aa쪬肮우\udcb2잴펶즸즺튼\udcbe꓀냂뛄껆ꟈ곊ꃌꏎﻐ\ue1d2\ue5d4\ue7d6\uefd8\uf4da냜뻞裠跢", num)));
								num8 = 4;
								continue;
							case 4:
								goto IL_01F2;
							case 5:
							{
								if (num9 >= num7)
								{
									num8 = 6;
									continue;
								}
								Column column = new Column(this.ᜄ);
								column.Space = num5 / 20f;
								column.Width = num6 / 20f;
								A_1.Columns.Add(column);
								num9++;
								num8 = 2;
								continue;
							}
							case 6:
								return;
							case 7:
								if (A_0.GetAttribute(ClipboardData.b("\u036c\u1a6eᱰ", num), ClipboardData.b("լ\u1b6eհͲ佴塶噸ࡺṼ\u177e\ue480\uee82\ue484\uf486ꞈ\ue48aﶌ\uea8eﾐ\ueb92\uf894ﮖﾘ\uf49a\uef9c\uf29e삠힢횤覦욨\ud9aa쪬肮우\udcb2잴펶즸즺튼\udcbe꓀냂뛄껆ꟈ곊ꃌꏎﻐ\ue1d2\ue5d4\ue7d6\uefd8\uf4da냜뻞裠跢", num)) != null)
								{
									num8 = 3;
									continue;
								}
								goto IL_01F2;
							case 8:
								goto IL_0233;
							case 9:
								num5 = float.Parse(A_0.GetAttribute(ClipboardData.b("ṬὮၰ\u1072\u1074", num), ClipboardData.b("լ\u1b6eհͲ佴塶噸ࡺṼ\u177e\ue480\uee82\ue484\uf486ꞈ\ue48aﶌ\uea8eﾐ\ueb92\uf894ﮖﾘ\uf49a\uef9c\uf29e삠힢횤覦욨\ud9aa쪬肮우\udcb2잴펶즸즺튼\udcbe꓀냂뛄껆ꟈ곊ꃌꏎﻐ\ue1d2\ue5d4\ue7d6\uefd8\uf4da냜뻞裠跢", num)));
								num8 = 8;
								continue;
							}
							goto IL_006C;
							IL_01CF:
							num8 = 5;
							break;
							IL_01F2:
							num8 = 1;
							break;
							IL_0233:
							num6 = (num2 - num3 - num4 - num5 * (float)num7 - 1f) / (float)num7;
							num9 = 0;
							num8 = 0;
							break;
						}
						}
					}
				}
			}
			return;
		}
	}

	// Token: 0x06001FA8 RID: 8104 RVA: 0x0021A108 File Offset: 0x00219108
	private void ᜂ(XmlReader A_0, Section A_1)
	{
		int num = 2;
		switch (0)
		{
		default:
			for (;;)
			{
				string localName = A_0.LocalName;
				A_0.Read();
				this.ᜀ(A_0);
				int num2 = 1;
				for (;;)
				{
					Column column;
					switch (num2)
					{
					case 0:
						goto IL_0281;
					case 1:
						goto IL_01D0;
					case 2:
					{
						string localName2;
						if (localName2 == ClipboardData.b("୧թk", num))
						{
							goto IL_0197;
						}
						goto IL_0155;
					}
					case 3:
						goto IL_02E8;
					case 4:
					{
						float num3;
						if (num3 != 3.4028235E+38f)
						{
							num2 = 10;
							continue;
						}
						goto IL_0281;
					}
					case 5:
						if (A_0.GetAttribute(ClipboardData.b("ὧ", num), ClipboardData.b("gṩᡫṭ䩯嵱孳յ᭷ቹ\u197b\u137d\ue17f\uf181ꪃ\ue985\uf887\uef89\ue28b\uf68dﶏﺑ\uf293秊\uea97\uf799ﶛ\uea9d펟財쮣풥쾧薩\udbab솭슯횱쒳쒵ힷ\ud9b9\ud9bb춽뎿ꯁ\uaac3ꇅꗇꛉ\ue3cbﳍ\ue0cf\ue2d1\ue2d3崙뗗믙뗛냝", num)) != null)
						{
							num2 = 17;
							continue;
						}
						goto IL_00B5;
					case 6:
						return;
					case 7:
						goto IL_01D0;
					case 8:
						if (true)
						{
						}
						if (!(A_0.LocalName != localName))
						{
							num2 = 6;
							continue;
						}
						num2 = 9;
						continue;
					case 9:
					{
						string localName2;
						if ((localName2 = A_0.LocalName) != null)
						{
							num2 = 12;
							continue;
						}
						goto IL_0155;
					}
					case 10:
					{
						float num3;
						column.Width = num3 / 20f;
						num2 = 0;
						continue;
					}
					case 11:
					{
						float num4 = (float)int.Parse(A_0.GetAttribute(ClipboardData.b("᭧\u1a69൫൭ᕯ", num), ClipboardData.b("gṩᡫṭ䩯嵱孳յ᭷ቹ\u197b\u137d\ue17f\uf181ꪃ\ue985\uf887\uef89\ue28b\uf68dﶏﺑ\uf293秊\uea97\uf799ﶛ\uea9d펟財쮣풥쾧薩\udbab솭슯횱쒳쒵ힷ\ud9b9\ud9bb춽뎿ꯁ\uaac3ꇅꗇꛉ\ue3cbﳍ\ue0cf\ue2d1\ue2d3崙뗗믙뗛냝", num)));
						num2 = 3;
						continue;
					}
					case 12:
						num2 = 2;
						continue;
					case 13:
						goto IL_01A8;
					case 14:
						if (A_0.GetAttribute(ClipboardData.b("᭧\u1a69൫൭ᕯ", num), ClipboardData.b("gṩᡫṭ䩯嵱孳յ᭷ቹ\u197b\u137d\ue17f\uf181ꪃ\ue985\uf887\uef89\ue28b\uf68dﶏﺑ\uf293秊\uea97\uf799ﶛ\uea9d펟財쮣풥쾧薩\udbab솭슯횱쒳쒵ힷ\ud9b9\ud9bb춽뎿ꯁ\uaac3ꇅꗇꛉ\ue3cbﳍ\ue0cf\ue2d1\ue2d3崙뗗믙뗛냝", num)) != null)
						{
							num2 = 11;
							continue;
						}
						goto IL_02E8;
					case 15:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0197;
						default:
						{
							if (false)
							{
							}
							float num4 = float.MaxValue;
							float num3 = float.MaxValue;
							num2 = 14;
							continue;
						}
						}
						break;
					case 16:
					{
						float num4;
						column.Space = num4 / 20f;
						num2 = 13;
						continue;
					}
					case 17:
					{
						float num3 = (float)int.Parse(A_0.GetAttribute(ClipboardData.b("ὧ", num), ClipboardData.b("gṩᡫṭ䩯嵱孳յ᭷ቹ\u197b\u137d\ue17f\uf181ꪃ\ue985\uf887\uef89\ue28b\uf68dﶏﺑ\uf293秊\uea97\uf799ﶛ\uea9d펟財쮣풥쾧薩\udbab솭슯횱쒳쒵ힷ\ud9b9\ud9bb춽뎿ꯁ\uaac3ꇅꗇꛉ\ue3cbﳍ\ue0cf\ue2d1\ue2d3崙뗗믙뗛냝", num)));
						num2 = 20;
						continue;
					}
					case 18:
					{
						float num4;
						if (num4 != 3.4028235E+38f)
						{
							num2 = 16;
							continue;
						}
						goto IL_01A8;
					}
					case 19:
						goto IL_0155;
					case 20:
						goto IL_00B5;
					}
					break;
					IL_00B5:
					column = new Column(this.ᜄ);
					num2 = 18;
					continue;
					IL_0155:
					A_0.Read();
					this.ᜀ(A_0);
					num2 = 7;
					continue;
					IL_0197:
					num2 = 15;
					continue;
					IL_01A8:
					num2 = 4;
					continue;
					IL_01D0:
					num2 = 8;
					continue;
					IL_0281:
					A_1.Columns.Add(column);
					num2 = 19;
					continue;
					IL_02E8:
					num2 = 5;
				}
			}
			return;
		}
	}

	// Token: 0x06001FA9 RID: 8105 RVA: 0x0021A444 File Offset: 0x00219444
	private void ᜁ(XmlReader A_0, Section A_1)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			float num8;
			for (;;)
			{
				float num2 = this.ᜂ(A_0, ClipboardData.b("ɵ\u1777\u0a79", num));
				float num3 = this.ᜂ(A_0, ClipboardData.b("ѵᅷᵹᑻ\u0a7d", num));
				float num4 = this.ᜂ(A_0, ClipboardData.b("ᑵ\u1777\u0e79ࡻᅽ\ued7f", num));
				float num5 = this.ᜂ(A_0, ClipboardData.b("\u1a75ᵷᱹࡻ", num));
				float num6 = this.ᜂ(A_0, ClipboardData.b("ၵ\u1777ᕹࡻ᭽\uf27f", num));
				float num7 = this.ᜂ(A_0, ClipboardData.b("ṵᵷ᭹\u187b᭽\uf27f", num));
				num8 = this.ᜂ(A_0, ClipboardData.b("ᅵ൷\u0e79ࡻ᭽\uf27f", num));
				A_1.PageSetup.Margins = new MarginsF(num5, num2, num3, num4);
				A_1.PageSetup.Margins.Gutter = num8;
				int num9 = 2;
				for (;;)
				{
					switch (num9)
					{
					case 0:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_014E;
						default:
							if (false)
							{
							}
							A_1.PageSetup.HeaderDistance = num7;
							num9 = 3;
							continue;
						}
						break;
					case 1:
						if (num7 != -1f)
						{
							goto IL_014E;
						}
						goto IL_01A5;
					case 2:
						if (num6 != -1f)
						{
							num9 = 4;
							continue;
						}
						goto IL_0139;
					case 3:
						goto IL_0137;
					case 4:
						A_1.PageSetup.FooterDistance = num6;
						num9 = 5;
						continue;
					case 5:
						goto IL_0139;
					}
					break;
					IL_0139:
					num9 = 1;
					continue;
					IL_014E:
					num9 = 0;
				}
			}
			IL_0137:
			IL_01A5:
			this.ᜊ = num8;
			return;
		}
		}
	}

	// Token: 0x06001FAA RID: 8106 RVA: 0x0021A600 File Offset: 0x00219600
	private float ᜂ(XmlReader A_0, string A_1)
	{
		int num = 10;
		int num2 = 6;
		float num3;
		for (;;)
		{
			float num4;
			string attribute;
			switch (num2)
			{
			case 0:
				return num3;
			case 1:
				num4 = (float)0;
				goto IL_00C8;
			case 2:
				if (true)
				{
				}
				if (attribute != null)
				{
					num2 = 7;
					continue;
				}
				return num3;
			case 3:
				num4 = (float)(-1);
				goto IL_00C8;
			case 4:
				num2 = 8;
				continue;
			case 5:
				num2 = 1;
				continue;
			case 7:
				num3 = float.Parse(attribute) / 20f;
				num2 = 0;
				continue;
			case 8:
				if (!(A_1 == ClipboardData.b("ᡯ\u1771ᕳትᵷࡹ", num)))
				{
					num2 = 5;
					continue;
				}
				goto IL_00BA;
			}
			if (!(A_1 == ClipboardData.b("ᙯᵱ\u1b73ɵᵷࡹ", num)))
			{
				num2 = 4;
				continue;
			}
			IL_00BA:
			num2 = 3;
			continue;
			IL_00C8:
			num3 = num4;
			attribute = A_0.GetAttribute(A_1, ClipboardData.b("ᡯٱsٵ䉷啹卻ൽ\ue37f\uea81\ue183\ueb85\ue987黎ꊋ\ue18d\ue08f\uf791望\uee95\uf597\uf699瀞\uf19d튟쾡얣튥\udba7蒩쎫\udcad\ud7af鶱쎳\ud9b5쪷\udeb9첻첽꾿ꇁꇃ뗅믇ꏉꋋ꧍뷏뻑ﯓ\ue4d5\ue8d7\uead9\ueadb\uf1dd跟菡跣裥", num));
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				num2 = 2;
				break;
			}
		}
		return num3;
	}

	// Token: 0x06001FAB RID: 8107 RVA: 0x0021A730 File Offset: 0x00219730
	private void ᜀ(XmlReader A_0, Section A_1)
	{
		int num = 15;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		float num2 = float.Parse(A_0.GetAttribute(ClipboardData.b("ᵴ", num), ClipboardData.b("ᵴͶ൸\u0b7a䝼偾꺀\uf082\ue684\uef86\uec88\ue68a\uec8cﲎ뾐ﲒ\ue594\uf296\uf798\ue39a\uf09c\uf39e잠첢\ud7a4쪦좨\udfaa\udeac膮\udeb0솲튴颶캸풺쾼\udbbe뇀뇂\uaac4꓆곈룊뻌ꛎ뿐듒룔믖\uf6d8\ue9da\ueddc\uefdeퟠ쳢裤蛦胨藪", num))) / 20f;
		float num3 = float.Parse(A_0.GetAttribute(ClipboardData.b("ɴ", num), ClipboardData.b("ᵴͶ൸\u0b7a䝼偾꺀\uf082\ue684\uef86\uec88\ue68a\uec8cﲎ뾐ﲒ\ue594\uf296\uf798\ue39a\uf09c\uf39e잠첢\ud7a4쪦좨\udfaa\udeac膮\udeb0솲튴颶캸풺쾼\udbbe뇀뇂\uaac4꓆곈룊뻌ꛎ뿐듒룔믖\uf6d8\ue9da\ueddc\uefdeퟠ쳢裤蛦胨藪", num))) / 20f;
		A_1.PageSetup.PageSize = new SizeF(num3, num2);
		string attribute = A_0.GetAttribute(ClipboardData.b("\u1a74նၸṺ፼\u0b7e", num), ClipboardData.b("ᵴͶ൸\u0b7a䝼偾꺀\uf082\ue684\uef86\uec88\ue68a\uec8cﲎ뾐ﲒ\ue594\uf296\uf798\ue39a\uf09c\uf39e잠첢\ud7a4쪦좨\udfaa\udeac膮\udeb0솲튴颶캸풺쾼\udbbe뇀뇂\uaac4꓆곈룊뻌ꛎ뿐듒룔믖\uf6d8\ue9da\ueddc\uefdeퟠ쳢裤蛦胨藪", num));
		A_1.PageSetup.Orientation = ((attribute == ClipboardData.b("ᥴᙶ\u1778ὺ\u0e7c᱾\ue080\uf382\ue084", num)) ? PageOrientation.Landscape : PageOrientation.Portrait);
	}

	// Token: 0x06001FAC RID: 8108 RVA: 0x0021A830 File Offset: 0x00219830
	private void ᜀ(Section A_0, string A_1)
	{
		int num = 17;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_008D;
			case 1:
				num2 = 3;
				continue;
			case 2:
				if (!(A_1 == ClipboardData.b("\u1976ᱸͺॼ⽾\ue080\ue482\ue084", num)))
				{
					goto IL_00BB;
				}
				goto IL_0073;
			case 3:
				if (!(A_1 == ClipboardData.b("ᡶᵸὺ\u2d7cṾ\ue680\ue682", num)))
				{
					num2 = 4;
					continue;
				}
				goto IL_0106;
			case 4:
				num2 = 0;
				continue;
			case 5:
				num2 = 2;
				continue;
			case 7:
				num2 = 9;
				continue;
			case 8:
				num2 = 10;
				continue;
			case 9:
				if (!(A_1 == ClipboardData.b("ቶ\u0f78Ṻ፼⽾\ue080\ue482\ue084", num)))
				{
					num2 = 1;
					continue;
				}
				goto IL_00C8;
			case 10:
				if (!(A_1 == ClipboardData.b("\u1976ᱸͺॼ㱾\uee80\uef82\uf084\uea86\ue788", num)))
				{
					num2 = 5;
					continue;
				}
				goto IL_00FE;
			}
			if (A_1 == null)
			{
				goto IL_0170;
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
				num2 = 8;
				continue;
			}
			IL_00BB:
			num2 = 7;
		}
		IL_0073:
		A_0.BreakCode = SectionBreakType.NewPage;
		return;
		IL_008D:
		if (true)
		{
		}
		goto IL_0170;
		IL_00C8:
		A_0.BreakCode = SectionBreakType.EvenPage;
		return;
		IL_00FE:
		A_0.BreakCode = SectionBreakType.NewColumn;
		return;
		IL_0106:
		A_0.BreakCode = SectionBreakType.Oddpage;
		return;
		IL_0170:
		A_0.BreakCode = SectionBreakType.NoBreak;
	}

	// Token: 0x06001FAD RID: 8109 RVA: 0x0021A9B4 File Offset: 0x002199B4
	private void ᜀ(Stream A_0)
	{
		int num = 8;
		XmlReader xmlReader;
		string localName;
		for (;;)
		{
			xmlReader = spr\u23D7.ᜀ(A_0);
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 2;
					continue;
				case 1:
					localName = xmlReader.LocalName;
					num2 = 3;
					continue;
				case 2:
					if (xmlReader.LocalName != ClipboardData.b("੭Ὧᅱų᭵ᵷᑹࡻ", num))
					{
						num2 = 9;
						continue;
					}
					goto IL_00FB;
				case 3:
					if (xmlReader.LocalName != ClipboardData.b("ᵭᕯٱsήᙷᵹ\u0f7b", num))
					{
						goto IL_0148;
					}
					goto IL_00FB;
				case 4:
					if (xmlReader.NodeType == XmlNodeType.Element)
					{
						num2 = 1;
						continue;
					}
					xmlReader.Read();
					num2 = 7;
					continue;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0148;
					default:
						if (false)
						{
						}
						if (xmlReader == null)
						{
							num2 = 10;
							continue;
						}
						goto IL_0158;
					}
					break;
				case 6:
					if (xmlReader.IsEmptyElement)
					{
						num2 = 8;
						continue;
					}
					goto IL_0186;
				case 7:
					goto IL_0158;
				case 8:
					return;
				case 9:
					goto IL_00C8;
				case 10:
					goto IL_0076;
				}
				break;
				IL_00FB:
				num2 = 6;
				continue;
				IL_0148:
				num2 = 0;
				continue;
				IL_0158:
				num2 = 4;
			}
		}
		IL_0076:
		throw new Exception(ClipboardData.b("ᱭᕯ፱\u1073፵\u0a77", num));
		IL_00C8:
		if (true)
		{
		}
		throw new XmlException(ClipboardData.b("㭭ṯ\u1771\u0c73ٵᵷ\u1979ࡻ᭽\ue47fꊁﲃ\ueb85\ue487ꪉ\uf88b\uef8d\uf78f늑", num) + xmlReader.LocalName);
		IL_0186:
		xmlReader.Read();
		this.ᜁ(xmlReader, localName);
	}

	// Token: 0x06001FAE RID: 8110 RVA: 0x0021AB58 File Offset: 0x00219B58
	private void ᜁ(XmlReader A_0, string A_1)
	{
		int num = 6;
		switch (0)
		{
		default:
			for (;;)
			{
				bool flag = false;
				bool flag2 = false;
				int num2 = 13;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (!flag)
						{
							num2 = 6;
							continue;
						}
						goto IL_08ED;
					case 1:
					{
						string localName;
						int num3;
						if (spr᧓.\u1773.TryGetValue(localName, out num3))
						{
							num2 = 44;
							continue;
						}
						goto IL_019F;
					}
					case 2:
					{
						int num3;
						switch (num3)
						{
						case 0:
						{
							string attribute = A_0.GetAttribute(ClipboardData.b("ᱫ୭ɯᅱᅳᡵ౷", num), ClipboardData.b("ѫ\u1a6dѯɱ乳奵坷ॹύᙽ\ue57f\uef81\ue583\uf585ꚇ\ue589ﲋ\ueb8dﺏ\uea91煉歹ﺗ\uf599\uee9b\uf39d솟횡힣袥잧\ud8a9쮫膭잯\uddb1욳튵좷좹펻\uddbdꖿ뇁럃꿅ꛇ귉ꇋꋍￏ\ue0d1\ue4d3\ue6d5\ueed7\uf5d9뇛뿝觟賡", num));
							num2 = 39;
							continue;
						}
						case 1:
						{
							IEnumerator enumerator = this.ᜄ.Sections.GetEnumerator();
							num2 = 4;
							continue;
						}
						case 2:
						{
							string text = this.ᜁ(A_0, ClipboardData.b("\u1a6b\u0f6dᱯ", num), ClipboardData.b("ѫ\u1a6dѯɱ乳奵坷ॹύᙽ\ue57f\uef81\ue583\uf585ꚇ\ue589ﲋ\ueb8dﺏ\uea91煉歹ﺗ\uf599\uee9b\uf39d솟횡힣袥잧\ud8a9쮫膭잯\uddb1욳튵좷좹펻\uddbdꖿ뇁럃꿅ꛇ귉ꇋꋍￏ\ue0d1\ue4d3\ue6d5\ueed7\uf5d9뇛뿝觟賡", num));
							IEnumerator enumerator2 = this.ᜄ.Sections.GetEnumerator();
							num2 = 41;
							continue;
						}
						case 3:
							this.ᜄ.DOP.ᜃ(true);
							num2 = 14;
							continue;
						case 4:
							flag2 = true;
							num2 = 48;
							continue;
						case 5:
							this.ᜄ.DOP.\u1717().ᜑ(true);
							num2 = 11;
							continue;
						case 6:
							this.ᜄ.TrackChanges = true;
							num2 = 33;
							continue;
						case 7:
							goto IL_035A;
						case 8:
						case 9:
						case 10:
						case 11:
						case 12:
						case 13:
						case 14:
						case 15:
							A_0.Skip();
							flag = true;
							num2 = 8;
							continue;
						case 16:
							num2 = 49;
							continue;
						case 17:
							num2 = 20;
							continue;
						case 18:
							this.ᜃ(A_0);
							num2 = 19;
							continue;
						case 19:
							this.ᜄ(A_0);
							num2 = 23;
							continue;
						case 20:
							this.ᜆ(A_0);
							num2 = 28;
							continue;
						case 21:
							this.ᜄ.DOP.ᜄ(this.ᜂ(A_0));
							num2 = 21;
							continue;
						case 22:
						{
							string attribute2 = A_0.GetAttribute(ClipboardData.b("\u1a6b\u0f6dᱯ", num), ClipboardData.b("ѫ\u1a6dѯɱ乳奵坷ॹύᙽ\ue57f\uef81\ue583\uf585ꚇ\ue589ﲋ\ueb8dﺏ\uea91煉歹ﺗ\uf599\uee9b\uf39d솟횡힣袥잧\ud8a9쮫膭잯\uddb1욳튵좷좹펻\uddbdꖿ뇁럃꿅ꛇ귉ꇋꋍￏ\ue0d1\ue4d3\ue6d5\ueed7\uf5d9뇛뿝觟賡", num));
							num2 = 37;
							continue;
						}
						case 23:
						{
							string attribute3 = A_0.GetAttribute(ClipboardData.b("\u1a6b\u0f6dᱯ", num), ClipboardData.b("ѫ\u1a6dѯɱ乳奵坷ॹύᙽ\ue57f\uef81\ue583\uf585ꚇ\ue589ﲋ\ueb8dﺏ\uea91煉歹ﺗ\uf599\uee9b\uf39d솟횡힣袥잧\ud8a9쮫膭잯\uddb1욳튵좷좹펻\uddbdꖿ뇁럃꿅ꛇ귉ꇋꋍￏ\ue0d1\ue4d3\ue6d5\ueed7\uf5d9뇛뿝觟賡", num));
							num2 = 43;
							continue;
						}
						case 24:
							this.ᜄ.DOP.ᜂ(!this.ᜂ(A_0));
							num2 = 36;
							continue;
						default:
							num2 = 12;
							continue;
						}
						break;
					}
					case 3:
						num2 = 24;
						continue;
					case 4:
						goto IL_0726;
					case 5:
						goto IL_035A;
					case 6:
						A_0.Read();
						num2 = 7;
						continue;
					case 7:
						goto IL_08ED;
					case 8:
						goto IL_035A;
					case 9:
						goto IL_035A;
					case 10:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 46;
							continue;
						}
						goto IL_019F;
					}
					case 11:
						goto IL_035A;
					case 12:
						num2 = 17;
						continue;
					case 13:
						goto IL_08ED;
					case 14:
						goto IL_035A;
					case 15:
						goto IL_035A;
					case 16:
						spr᧓.\u1773 = new Dictionary<string, int>(25)
						{
							{
								ClipboardData.b("ᙫŭὯά", num),
								0
							},
							{
								ClipboardData.b("\u086b୭ᙯ፱ų\u1a75౷\u2e79ᵻᱽ퍿\uf681\ueb83\uf685", num),
								1
							},
							{
								ClipboardData.b("ཫ٭ᅯqᕳᕵ౷ό\u0e7b\u2d7d\uf07f\ue381\ue783\uef85\ue687\ued89쾋\ue18dﺏ\ue691\ue693秊\uf497", num),
								2
							},
							{
								ClipboardData.b("ūݭɯq\u1b73ѵ㕷᭹\u0e7b\u197d\ue97f\uec81\uf783", num),
								3
							},
							{
								ClipboardData.b("\u086bݭ\u036fɱᡳ\u1775ŷ㡹ᵻᵽ\ueb7f\ue581\uf683\ue985ﶇ\ue489\ue88b\udd8d\uf88f\uf391\ue493\uf395", num),
								4
							},
							{
								ClipboardData.b("\u086bŭ㹯ᵱs㉵ᅷॹ౻ች\ue17fﮁ풃\ue785\uef87\uef89캋\ue18d\ue58fﲑ\uf093\uf795\uea97\uf399鍊\ued9d", num),
								5
							},
							{
								ClipboardData.b("ᡫᱭᅯᅱέ⑵ᵷ౹ᕻൽ\ue97f\ued81\uea83\uf585", num),
								6
							},
							{
								ClipboardData.b("ᥫݭ㍯ᵱᥳٵ\u1977\u0e79䕻䥽푿\ued81뚃뚅뢇릉", num),
								7
							},
							{
								ClipboardData.b("ѫ੭ɯⅱᱳ\u1775ࡷό㡻᭽\ue67f\ue381\uf183\uea85ﲇ黎", num),
								8
							},
							{
								ClipboardData.b("੫ŭὯٱ\u1a73\u1975౷όⱻ౽", num),
								9
							},
							{
								ClipboardData.b("५mᑯᱱ\u1b73ɵᵷ⩹\u0e7b", num),
								10
							},
							{
								ClipboardData.b("ṫᵭ\u196fᙱݳ", num),
								11
							},
							{
								ClipboardData.b("ū\u0f6dѯ\u1a71⑳ѵ", num),
								12
							},
							{
								ClipboardData.b("ᡫ٭ᕯάᅳふ\u1777ᑹࡻ㉽\ue17f\uec81\ue383", num),
								13
							},
							{
								ClipboardData.b("ཫɭɯⅱ\u1773ṵᵷ\u1779\u197b㍽\ue17f\uf281\uf483\uef85\ue687\ued89", num),
								14
							},
							{
								ClipboardData.b("Ὣ٭ᅯɱᅳ㉵ᵷᱹᵻ\u0b7d\uec7f\uf681\uf783", num),
								15
							},
							{
								ClipboardData.b("५ᡭᕯᱱ㕳ᡵᱷ㕹\u187b\u1a7d졿\ue781\ue583\ue285\ued87\uf889ﾋ", num),
								16
							},
							{
								ClipboardData.b("\u086bŭ፯⑱ᕳѵ୷", num),
								17
							},
							{
								ClipboardData.b("\u1a6bݭᕯձ", num),
								18
							},
							{
								ClipboardData.b("\u086bŭ፯ݱᥳ፵ᙷ\u0e79ⱻ౽\uef7f\uf681\ue183\ue585ﲇ\ue389\ue38b\ue08d", num),
								19
							},
							{
								ClipboardData.b("ཫŭᵯɱᕳɵ", num),
								20
							},
							{
								ClipboardData.b("൫\u1b6dѯᵱ㱳\u0f75ࡷቹ\u197bၽ\ue17f\uf681\ued83\ue985\ue687", num),
								21
							},
							{
								ClipboardData.b("ཫŭṯűᅳᕵ൷\u0e79ᕻࡽ\ue57f쪁ﶃ\uf685\ue087\uef89\ue28b슍憐ﾑﶓ\ue295", num),
								22
							},
							{
								ClipboardData.b("ѫ\u176do\u1a71ᅳᡵ\u1977\u0e79ᕻᅽ\uee7f\ud881\ueb83\ue885\ued87", num),
								23
							},
							{
								ClipboardData.b("\u086bŭ㹯ᵱs㹵ŷ\u0a79ᑻ᭽\uee7f\ue381\uf083\ue385쮇\ueb89ﲋﶍ", num),
								24
							}
						};
						num2 = 34;
						continue;
					case 17:
						goto IL_019F;
					case 18:
						return;
					case 19:
						goto IL_035A;
					case 20:
						if (!A_0.IsEmptyElement)
						{
							num2 = 47;
							continue;
						}
						goto IL_035A;
					case 21:
						goto IL_035A;
					case 22:
					{
						string attribute2;
						this.ᜄ.DOP.ᜂ(int.Parse(attribute2, NumberStyles.Integer, CultureInfo.InvariantCulture));
						num2 = 15;
						continue;
					}
					case 23:
						goto IL_035A;
					case 24:
						if (!flag2)
						{
							num2 = 32;
							continue;
						}
						return;
					case 25:
						if (spr᧓.\u1773 == null)
						{
							num2 = 16;
							continue;
						}
						goto IL_01C9;
					case 26:
						goto IL_08ED;
					case 27:
						goto IL_035A;
					case 28:
						goto IL_035A;
					case 29:
						goto IL_035A;
					case 30:
						num2 = 10;
						continue;
					case 31:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 30;
							continue;
						}
						A_0.Read();
						num2 = 26;
						continue;
					case 32:
						this.ᜄ.Background.Type = BackgroundType.NoBackground;
						num2 = 18;
						continue;
					case 33:
						goto IL_035A;
					case 34:
						goto IL_01C9;
					case 35:
						if (!(A_0.LocalName != A_1))
						{
							num2 = 3;
							continue;
						}
						flag = false;
						num2 = 31;
						continue;
					case 36:
						goto IL_035A;
					case 37:
					{
						string attribute2;
						if (attribute2 != null)
						{
							num2 = 22;
							continue;
						}
						goto IL_035A;
					}
					case 38:
						this.ᜄ.Sections[0].PageSetup.DifferentOddAndEvenPagesHeaderFooter = true;
						num2 = 9;
						continue;
					case 39:
					{
						string attribute;
						if (attribute != null)
						{
							num2 = 45;
							continue;
						}
						goto IL_035A;
					}
					case 40:
					{
						string attribute3;
						this.ᜄ.DOP.ᜃ(int.Parse(attribute3, NumberStyles.Integer, CultureInfo.InvariantCulture));
						num2 = 29;
						continue;
					}
					case 41:
						try
						{
							num2 = 12;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									num2 = 14;
									continue;
								case 2:
									num2 = 8;
									continue;
								case 3:
								{
									string text2;
									if (!(text2 == ClipboardData.b("ཫŭᵯɱٳ፵୷ॹⱻ\u0b7d\uee7f\ue181\uf083\uf385\ue987ﺉ\ue58b\ue18dﺏ펑望\uf295튗ﮙ\uec9bﾝ캟잡힣쎥\ue3a7쮩슫쾭", num)))
									{
										num2 = 0;
										continue;
									}
									Section section;
									section.PageSetup.CharacterSpacingControl = CharacterSpacing.compressPunctuationAndJapaneseKana;
									num2 = 4;
									continue;
								}
								case 5:
									num2 = 6;
									continue;
								case 6:
								{
									string text2;
									if (!(text2 == ClipboardData.b("ཫŭᵯɱٳ፵୷ॹⱻ\u0b7d\uee7f\ue181\uf083\uf385\ue987ﺉ\ue58b\ue18dﺏ", num)))
									{
										num2 = 9;
										continue;
									}
									Section section;
									section.PageSetup.CharacterSpacingControl = CharacterSpacing.compressPunctuation;
									num2 = 1;
									continue;
								}
								case 7:
									num2 = 11;
									continue;
								case 8:
								{
									string text2;
									if (!(text2 == ClipboardData.b("\u086bŭ㹯ᵱs㕵\u1777\u1779౻౽\ue57f\uf181\uf783", num)))
									{
										num2 = 5;
										continue;
									}
									Section section;
									section.PageSetup.CharacterSpacingControl = CharacterSpacing.doNotCompress;
									num2 = 15;
									continue;
								}
								case 9:
									num2 = 3;
									continue;
								case 10:
								{
									IEnumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num2 = 7;
										continue;
									}
									Section section = (Section)enumerator2.Current;
									num2 = 13;
									continue;
								}
								case 11:
									goto IL_06D8;
								case 13:
								{
									string text;
									string text2;
									if ((text2 = text) != null)
									{
										num2 = 2;
										continue;
									}
									break;
								}
								}
								IL_062E:
								num2 = 10;
								continue;
								goto IL_062E;
							}
							IL_06D8:
							goto IL_035A;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator2;
								IDisposable disposable = enumerator2 as IDisposable;
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										disposable.Dispose();
										num2 = 2;
										continue;
									case 1:
										if (disposable != null)
										{
											num2 = 0;
											continue;
										}
										goto IL_0725;
									case 2:
										goto IL_0723;
									}
									break;
								}
							}
							IL_0723:
							IL_0725:;
						}
						goto Block_10;
					case 42:
						goto IL_035A;
					case 43:
					{
						string attribute3;
						if (attribute3 != null)
						{
							num2 = 40;
							continue;
						}
						goto IL_035A;
					}
					case 44:
						num2 = 2;
						continue;
					case 45:
					{
						string attribute;
						int num4 = int.Parse(attribute, NumberStyles.Integer, CultureInfo.InvariantCulture);
						this.ᜄ.ViewSetup.ᜀ(num4);
						num2 = 42;
						continue;
					}
					case 46:
						num2 = 25;
						continue;
					case 47:
						goto IL_0829;
					case 48:
						goto IL_035A;
					case 49:
						if (this.ᜄ.Sections.Count != 0)
						{
							num2 = 38;
							continue;
						}
						goto IL_035A;
					}
					break;
					IL_019F:
					this.ᜄ.DocxProps2010.Add(this.ᜢ(A_0));
					flag = true;
					num2 = 27;
					continue;
					IL_01C9:
					num2 = 1;
					continue;
					IL_035A:
					num2 = 0;
					continue;
					Block_10:
					try
					{
						IL_0726:
						num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 1:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_07C4;
								default:
									if (false)
									{
									}
									break;
								}
								break;
							case 2:
								num2 = 3;
								continue;
							case 3:
								goto IL_07DB;
							case 4:
							{
								IEnumerator enumerator;
								if (!enumerator.MoveNext())
								{
									num2 = 2;
									continue;
								}
								Section section2 = (Section)enumerator.Current;
								section2.PageSetup.DefaultTabWidth = this.ᜀ(A_0, ClipboardData.b("\u1a6b\u0f6dᱯ", num), ClipboardData.b("ѫ\u1a6dѯɱ乳奵坷ॹύᙽ\ue57f\uef81\ue583\uf585ꚇ\ue589ﲋ\ueb8dﺏ\uea91煉歹ﺗ\uf599\uee9b\uf39d솟횡힣袥잧\ud8a9쮫膭잯\uddb1욳튵좷좹펻\uddbdꖿ뇁럃꿅ꛇ귉ꇋꋍￏ\ue0d1\ue4d3\ue6d5\ueed7\uf5d9뇛뿝觟賡", num));
								goto IL_07C4;
							}
							}
							IL_076A:
							num2 = 4;
							continue;
							goto IL_076A;
							IL_07C4:
							num2 = 0;
						}
						IL_07DB:
						goto IL_035A;
					}
					finally
					{
						for (;;)
						{
							IEnumerator enumerator;
							IDisposable disposable2 = enumerator as IDisposable;
							num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									if (disposable2 != null)
									{
										num2 = 1;
										continue;
									}
									goto IL_0828;
								case 1:
									disposable2.Dispose();
									num2 = 2;
									continue;
								case 2:
									goto IL_0826;
								}
								break;
							}
						}
						IL_0826:
						IL_0828:;
					}
					IL_0829:
					if (true)
					{
					}
					this.ᜅ(A_0);
					num2 = 5;
					continue;
					IL_08ED:
					num2 = 35;
				}
			}
			return;
		}
	}

	// Token: 0x06001FAF RID: 8111 RVA: 0x0021B7B4 File Offset: 0x0021A7B4
	private void ᜆ(XmlReader A_0)
	{
		int num = 11;
		int num2 = 6;
		for (;;)
		{
			bool flag;
			switch (num2)
			{
			case 0:
				goto IL_0214;
			case 1:
				A_0.Read();
				num2 = 12;
				continue;
			case 2:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 10;
					continue;
				}
				A_0.Read();
				num2 = 5;
				continue;
			case 3:
				if (A_0.IsEmptyElement)
				{
					num2 = 22;
					continue;
				}
				flag = false;
				A_0.Read();
				num2 = 0;
				continue;
			case 4:
				if (!flag)
				{
					num2 = 1;
					continue;
				}
				goto IL_0214;
			case 5:
				goto IL_015B;
			case 7:
				num2 = 17;
				continue;
			case 8:
				goto IL_0135;
			case 9:
				if (A_0.LocalName != ClipboardData.b("ተᱲᡴݶᡸ\u0f7a", num))
				{
					num2 = 8;
					continue;
				}
				num2 = 3;
				continue;
			case 10:
				if (true)
				{
				}
				num2 = 9;
				continue;
			case 11:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 24;
					continue;
				}
				A_0.Read();
				num2 = 27;
				continue;
			case 12:
				goto IL_0214;
			case 13:
				return;
			case 14:
			{
				string localName;
				if (!(localName == ClipboardData.b("ᕰᱲ㭴ᡶ൸\u2e7a\u0e7c\u1a7e즀힂좄쮆\ud988\uea8aﾌ\uee8e\uf690\ue192\uf494\ue796\uf198\uda9a\ue89c\ueb9e캠\uf0a2햤욦쪨슪쎬좮", num)))
				{
					num2 = 25;
					continue;
				}
				this.ᜄ.DOP.\u1717().ᜆ().ᜅ(this.ᜂ(A_0));
				num2 = 19;
				continue;
			}
			case 15:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 21;
					continue;
				}
				goto IL_0300;
			}
			case 16:
				goto IL_009A;
			case 17:
				goto IL_0300;
			case 18:
				goto IL_0324;
			case 19:
				goto IL_013A;
			case 20:
				goto IL_013A;
			case 21:
				num2 = 14;
				continue;
			case 22:
				return;
			case 23:
			{
				string localName;
				if (!(localName == ClipboardData.b("ᕰᱲ㭴ᡶ൸\u2e7a\u0e7c\u1a7e좀\ued82\ue184\ue286\ue788ﾊ첌ﲎ\udf90\ue692\uf894\uf596ﲘ\ue99a\uf49c\uf19e욠\uf7a2쒤얦直\udfaa슬\udfae", num)))
				{
					num2 = 7;
					continue;
				}
				this.ᜄ.CompatibilitySettings.ᜀ(CompatibilityOptions.DontUseIndentAsListTabStop, this.ᜂ(A_0));
				num2 = 20;
				continue;
			}
			case 24:
				num2 = 15;
				continue;
			case 25:
				num2 = 23;
				continue;
			case 26:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0324;
				default:
					if (false)
					{
					}
					if (!(A_0.LocalName != ClipboardData.b("ተᱲᡴݶᡸ\u0f7a", num)))
					{
						num2 = 13;
						continue;
					}
					flag = false;
					num2 = 11;
					continue;
				}
				break;
			case 27:
				goto IL_0214;
			}
			if (A_0 == null)
			{
				num2 = 16;
				continue;
			}
			goto IL_015B;
			IL_013A:
			num2 = 4;
			continue;
			IL_0324:
			goto IL_013A;
			IL_015B:
			num2 = 2;
			continue;
			IL_0214:
			num2 = 26;
			continue;
			IL_0300:
			this.ᜄ.DocxProps2010.Add(this.ᜢ(A_0));
			flag = true;
			num2 = 18;
		}
		IL_009A:
		throw new Exception(ClipboardData.b("Ͱᙲᑴ፶ᱸॺ", num));
		IL_0135:
		throw new XmlException(ClipboardData.b("㑰୲մቶ\u1a78\u0f7a\u187c᭾ꆀﮂ\ue884\ueb86ꦈﾊ\uec8c\ue88e놐높\uf694\uf896\uf498\ueb9aﲜ\ueb9e莠", num));
	}

	// Token: 0x06001FB0 RID: 8112 RVA: 0x0021BB2C File Offset: 0x0021AB2C
	private void ᜅ(XmlReader A_0)
	{
		int num = 10;
		for (;;)
		{
			A_0.Read();
			int num2 = 5;
			for (;;)
			{
				string attribute;
				string attribute2;
				switch (num2)
				{
				case 0:
					goto IL_0111;
				case 1:
					num2 = 7;
					continue;
				case 2:
					if (!string.IsNullOrEmpty(attribute))
					{
						num2 = 1;
						continue;
					}
					goto IL_0111;
				case 3:
					goto IL_0123;
				case 4:
					this.ᜄ.Variables.Items.Add(attribute, this.ᜆ(attribute2));
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0123;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				case 5:
					goto IL_00A8;
				case 6:
					return;
				case 7:
					if (!string.IsNullOrEmpty(attribute2))
					{
						num2 = 4;
						continue;
					}
					goto IL_0111;
				}
				break;
				IL_00A8:
				attribute = A_0.GetAttribute(ClipboardData.b("ṯ፱ᥳ፵", num), ClipboardData.b("ᡯٱsٵ䉷啹卻ൽ\ue37f\uea81\ue183\ueb85\ue987黎ꊋ\ue18d\ue08f\uf791望\uee95\uf597\uf699瀞\uf19d튟쾡얣튥\udba7蒩쎫\udcad\ud7af鶱쎳\ud9b5쪷\udeb9첻첽꾿ꇁꇃ뗅믇ꏉꋋ꧍뷏뻑ﯓ\ue4d5\ue8d7\uead9\ueadb\uf1dd跟菡跣裥", num));
				attribute2 = A_0.GetAttribute(ClipboardData.b("ٯ፱ᡳ", num), ClipboardData.b("ᡯٱsٵ䉷啹卻ൽ\ue37f\uea81\ue183\ueb85\ue987黎ꊋ\ue18d\ue08f\uf791望\uee95\uf597\uf699瀞\uf19d튟쾡얣튥\udba7蒩쎫\udcad\ud7af鶱쎳\ud9b5쪷\udeb9첻첽꾿ꇁꇃ뗅믇ꏉꋋ꧍뷏뻑ﯓ\ue4d5\ue8d7\uead9\ueadb\uf1dd跟菡跣裥", num));
				num2 = 2;
				continue;
				IL_0123:
				if (!(A_0.LocalName != ClipboardData.b("ᑯᵱ\u1773⁵\u1977ࡹ\u0f7b", num)))
				{
					if (true)
					{
					}
					num2 = 6;
					continue;
				}
				goto IL_00A8;
				IL_0111:
				A_0.Read();
				num2 = 3;
			}
		}
	}

	// Token: 0x06001FB1 RID: 8113 RVA: 0x0021BC9C File Offset: 0x0021AC9C
	private string ᜆ(string A_0)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder(A_0);
				int num2 = 0;
				int num3 = 2;
				for (;;)
				{
					int num5;
					int num6;
					switch (num3)
					{
					case 0:
					{
						int num4 = num5 - num6;
						num3 = 9;
						continue;
					}
					case 1:
						num6 += 2;
						num5 = A_0.IndexOf(ClipboardData.b("\u2d71", num), num6);
						num3 = 8;
						continue;
					case 2:
						goto IL_0134;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0140;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							if (num6 != -1)
							{
								num3 = 1;
								continue;
							}
							goto IL_01EF;
						}
						break;
					case 4:
					{
						string text = A_0.Substring(num6, 4);
						num3 = 12;
						continue;
					}
					case 5:
						goto IL_0140;
					case 6:
						goto IL_01B5;
					case 7:
						goto IL_0155;
					case 8:
						if (num5 != -1)
						{
							num3 = 0;
							continue;
						}
						goto IL_01EF;
					case 9:
					{
						int num4;
						if (num4 == 4)
						{
							num3 = 4;
							continue;
						}
						goto IL_01B5;
					}
					case 10:
						goto IL_0134;
					case 11:
					{
						string text;
						int num7;
						stringBuilder.Replace(ClipboardData.b("\u2d71\u0c73", num) + text + ClipboardData.b("\u2d71", num), char.ConvertFromUtf32(num7));
						num3 = 6;
						continue;
					}
					case 12:
					{
						string text;
						int num7;
						if (int.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out num7))
						{
							num3 = 11;
							continue;
						}
						goto IL_01B5;
					}
					}
					break;
					IL_0134:
					num3 = 5;
					continue;
					IL_0140:
					if (num2 >= A_0.Length)
					{
						num3 = 7;
						continue;
					}
					num6 = A_0.IndexOf(ClipboardData.b("\u2d71\u0c73", num), num2);
					num3 = 3;
					continue;
					IL_01B5:
					num2 = num5;
					num3 = 10;
				}
			}
			IL_0155:
			IL_01EF:
			return stringBuilder.ToString();
		}
		}
	}

	// Token: 0x06001FB2 RID: 8114 RVA: 0x0021BEA0 File Offset: 0x0021AEA0
	private void ᜄ(XmlReader A_0)
	{
		int num = 0;
		for (;;)
		{
			string attribute = A_0.GetAttribute(ClipboardData.b("\u0365౧\u0369ᡫ", num), ClipboardData.b("\u0e65ᱧṩᱫ呭彯嵱ݳᕵၷόᅻώ\uf37f겁\ueb83\uf685\ued87\ue489\uf48b\ue38dﲏ\uf491ﮓ\ue495\uf597ﮙ\ue89b\ued9d躟춡횣솥螧\udda9쎫\udcad풯슱욳\ud9b5\udbb7\udfb9쾻춽\ua9bf곁ꏃꯅ\ua4c7\ue5c9ﻋﻍ\ue0cf\ue4d1ﯓ믕맗동닛", num));
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_017D;
				case 1:
				{
					string text;
					if ((text = attribute) != null)
					{
						num2 = 3;
						continue;
					}
					return;
				}
				case 2:
					num2 = 12;
					continue;
				case 3:
					num2 = 6;
					continue;
				case 4:
					return;
				case 5:
					if (attribute != null)
					{
						if (true)
						{
						}
						num2 = 8;
						continue;
					}
					return;
				case 6:
				{
					string text;
					if (!(text == ClipboardData.b("եݧݩū୭ṯٱݳ", num)))
					{
						num2 = 7;
						continue;
					}
					goto IL_0096;
				}
				case 7:
					num2 = 11;
					continue;
				case 8:
					num2 = 14;
					continue;
				case 9:
				{
					string text;
					if (text == ClipboardData.b("ብ\u1a67୩ཫխᕯᙱ㝳ṵ\u1977ᑹ᭻᭽\uf37f", num))
					{
						goto IL_00FE;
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
						num2 = 2;
						continue;
					}
					break;
				}
				case 10:
					num2 = 9;
					continue;
				case 11:
				{
					string text;
					if (!(text == ClipboardData.b("eݧᡩūᵭ", num)))
					{
						num2 = 10;
						continue;
					}
					goto IL_017F;
				}
				case 12:
				{
					string text;
					if (!(text == ClipboardData.b("ᑥ൧୩\u086bⅭṯṱ൳", num)))
					{
						num2 = 4;
						continue;
					}
					this.ᜄ.ProtectionType = ProtectionType.AllowOnlyReading;
					num2 = 13;
					continue;
				}
				case 13:
					goto IL_0124;
				case 14:
					if (attribute == string.Empty)
					{
						num2 = 0;
						continue;
					}
					num2 = 1;
					continue;
				}
				break;
			}
		}
		IL_0096:
		this.ᜄ.ProtectionType = ProtectionType.AllowOnlyComments;
		return;
		IL_00FE:
		this.ᜄ.ProtectionType = ProtectionType.AllowOnlyRevisions;
		return;
		IL_0124:
		return;
		IL_017D:
		return;
		IL_017F:
		this.ᜄ.ProtectionType = ProtectionType.AllowOnlyFormFields;
	}

	// Token: 0x06001FB3 RID: 8115 RVA: 0x0021C0C0 File Offset: 0x0021B0C0
	private void ᜃ(XmlReader A_0)
	{
		int num = 15;
		for (;;)
		{
			string attribute = A_0.GetAttribute(ClipboardData.b("ʹᙶᕸ", num), ClipboardData.b("ᵴͶ൸\u0b7a䝼偾꺀\uf082\ue684\uef86\uec88\ue68a\uec8cﲎ뾐ﲒ\ue594\uf296\uf798\ue39a\uf09c\uf39e잠첢\ud7a4쪦좨\udfaa\udeac膮\udeb0솲튴颶캸풺쾼\udbbe뇀뇂\uaac4꓆곈룊뻌ꛎ뿐듒룔믖\uf6d8\ue9da\ueddc\uefdeퟠ쳢裤蛦胨藪", num));
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 6;
					continue;
				case 1:
					num2 = 5;
					continue;
				case 2:
					return;
				case 3:
					if (attribute != null)
					{
						num2 = 7;
						continue;
					}
					return;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B0;
					default:
						goto IL_0114;
					}
					break;
				case 5:
				{
					string text;
					if (!(text == ClipboardData.b("\u1a74ɶ൸\u177aᑼᅾ\ue480", num)))
					{
						num2 = 2;
						continue;
					}
					this.ᜄ.ViewSetup.DocumentViewType = DocumentViewType.OutlineLayout;
					num2 = 4;
					continue;
				}
				case 6:
				{
					string text;
					if (!(text == ClipboardData.b("ɴቶ᭸", num)))
					{
						num2 = 1;
						continue;
					}
					goto IL_0070;
				}
				case 7:
					goto IL_00B0;
				case 8:
				{
					string text;
					if ((text = attribute) != null)
					{
						num2 = 0;
						continue;
					}
					return;
				}
				}
				break;
				IL_00B0:
				if (true)
				{
				}
				num2 = 8;
			}
		}
		IL_0070:
		this.ᜄ.ViewSetup.DocumentViewType = DocumentViewType.WebLayout;
		return;
		IL_0114:
		if (false)
		{
		}
	}

	// Token: 0x06001FB4 RID: 8116 RVA: 0x0021C220 File Offset: 0x0021B220
	private void ᜁ(ParagraphBase A_0, ParagraphItemCollection A_1)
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
		A_1.Add(A_0);
	}

	// Token: 0x06001FB5 RID: 8117 RVA: 0x0021C264 File Offset: 0x0021B264
	private void ᜀ(ParagraphBase A_0, ParagraphItemCollection A_1)
	{
		for (;;)
		{
			IL_0014:
			this.ᜁ(A_0, A_1);
			this.ᜁ(A_0);
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_005C;
				case 1:
					this.ᜀ(A_0 as DocOleObject, A_1);
					num = 0;
					continue;
				case 2:
					if (A_0 is DocOleObject)
					{
						num = 1;
						continue;
					}
					goto IL_005E;
				}
				goto IL_0014;
			}
			IL_005E:
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			default:
				goto IL_007C;
			}
			IL_005C:
			goto IL_005E;
		}
		IL_007C:
		if (false)
		{
		}
	}

	// Token: 0x06001FB6 RID: 8118 RVA: 0x0021C2F4 File Offset: 0x0021B2F4
	private void ᜀ(DocOleObject A_0, ParagraphItemCollection A_1)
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
		this.ᜀ(new FieldMark(this.ᜄ)
		{
			Type = FieldMarkType.FieldSeparator
		}, A_1);
		DocPicture olePicture = A_0.OlePicture;
		this.ᜀ(olePicture, A_1);
		this.ᜀ(new FieldMark(this.ᜄ)
		{
			Type = FieldMarkType.FieldEnd
		}, A_1);
	}

	// Token: 0x06001FB7 RID: 8119 RVA: 0x0021C374 File Offset: 0x0021B374
	private void ᜀ(DocPicture A_0, string A_1, bool A_2, bool A_3)
	{
		string text;
		for (;;)
		{
			text = this.ᜁ(A_1, A_2, A_3);
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					if (this.\u1717().ContainsKey(text))
					{
						goto IL_0045;
					}
					byte[] array = this.ᜮ(text);
					num = 3;
					continue;
				}
				case 1:
					num = 5;
					continue;
				case 2:
					return;
				case 3:
				{
					byte[] array;
					if (array != null)
					{
						num = 1;
						continue;
					}
					return;
				}
				case 4:
					goto IL_004D;
				case 5:
				{
					byte[] array;
					if (array.Length > 0)
					{
						num = 6;
						continue;
					}
					return;
				}
				case 6:
				{
					byte[] array;
					A_0.LoadImage(array);
					this.\u1717().Add(text, A_0.ImageRecord.ᜀ());
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0045;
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
					break;
				}
				}
				break;
				IL_0045:
				num = 4;
			}
		}
		IL_004D:
		A_0.ᜀ(this.ᜄ.Images.ᜀ(this.\u1717()[text]));
		sprᠾ sprᠾ = A_0.ImageRecord;
		sprᠾ.ᜂ(sprᠾ.ᜅ() + 1);
	}

	// Token: 0x06001FB8 RID: 8120 RVA: 0x0021C4A0 File Offset: 0x0021B4A0
	internal string ᜁ(string A_0, bool A_1, bool A_2)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			string text;
			for (;;)
			{
				switch (num2)
				{
				case 0:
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
						Dictionary<string, DictionaryEntry> dictionary = this.ᜅ(ClipboardData.b("ተᱲᡴ\u1a76ᱸᕺॼ౾꾀ﮂ\ue884\ueb86ꞈ力\ue88c\ue38e\ue290", num));
						text = dictionary[A_0].Value.ToString();
						break;
					}
					}
					num2 = 10;
					continue;
				case 2:
					return text;
				case 3:
				{
					Dictionary<string, DictionaryEntry> dictionary2 = this.ᜅ(this.ᜋ);
					text = (string)dictionary2[A_0].Value;
					num2 = 2;
					continue;
				}
				case 4:
					if (true)
					{
					}
					if (this.ᜋ.StartsWith(ClipboardData.b("ተᱲᡴ\u1a76ᱸᕺॼ౾", num)))
					{
						num2 = 0;
						continue;
					}
					num2 = 7;
					continue;
				case 5:
					return text;
				case 6:
				{
					Dictionary<string, DictionaryEntry> dictionary3 = this.ᜅ(this.ᜋ);
					text = dictionary3[A_0].Value.ToString();
					num2 = 5;
					continue;
				}
				case 7:
					if (!string.IsNullOrEmpty(this.ᜋ))
					{
						num2 = 6;
						continue;
					}
					text = this.ᜎ[A_0].Value.ToString();
					num2 = 12;
					continue;
				case 8:
					if (A_2)
					{
						num2 = 11;
						continue;
					}
					num2 = 4;
					continue;
				case 9:
					return text;
				case 10:
					return text;
				case 11:
				{
					Dictionary<string, DictionaryEntry> dictionary4 = this.ᜅ(ClipboardData.b("ὰٲᡴᕶᱸॺᑼᅾ\ue680궂ﶄ\uea86\ue588ꖊﾌ\uea8e\ufd90\ue092", num));
					text = dictionary4[A_0].Value.ToString();
					num2 = 9;
					continue;
				}
				case 12:
					return text;
				}
				if (A_1)
				{
					num2 = 3;
				}
				else
				{
					num2 = 8;
				}
			}
			return text;
		}
		}
	}

	// Token: 0x06001FB9 RID: 8121 RVA: 0x0021C6E4 File Offset: 0x0021B6E4
	internal byte[] ᜮ(string A_0)
	{
		int num = 3;
		byte[] array;
		for (;;)
		{
			A_0 = A_0.Replace(ClipboardData.b("Ѩ\u0e6a६ٮၰ屲", num), null);
			spr\u22A5 spr_u22A = this.ᜀ(ClipboardData.b("ṨѪὬ୮幰Ṳ\u1074፶ၸ\u1a7a剼", num), A_0);
			array = null;
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return array;
				case 1:
					if (true)
					{
					}
					array = this.ᜀ(spr_u22A);
					spr_u22A = null;
					this.ᜁ(A_0, ClipboardData.b("Ѩ\u0e6a६ٮၰ屲", num));
					num2 = 0;
					continue;
				case 2:
					return array;
				case 3:
					spr_u22A = this.ᜀ(ClipboardData.b("Ѩ\u0e6a६ٮၰ屲", num), A_0);
					num2 = 5;
					continue;
				case 4:
					if (spr_u22A == null)
					{
						num2 = 3;
						continue;
					}
					array = this.ᜀ(spr_u22A);
					spr_u22A = null;
					this.ᜁ(A_0, ClipboardData.b("ṨѪὬ୮幰Ṳ\u1074፶ၸ\u1a7a剼", num));
					num2 = 2;
					continue;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return array;
					default:
						if (false)
						{
						}
						if (spr_u22A != null)
						{
							num2 = 1;
							continue;
						}
						return array;
					}
					break;
				}
				break;
			}
		}
		return array;
	}

	// Token: 0x06001FBA RID: 8122 RVA: 0x0021C81C File Offset: 0x0021B81C
	private Image ᜀ(string A_0, bool A_1, bool A_2)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			Image image;
			for (;;)
			{
				string text = null;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return image;
					case 1:
						goto IL_0060;
					case 2:
						if (image != null)
						{
							num2 = 0;
							continue;
						}
						goto IL_016D;
					case 3:
						goto IL_0060;
					case 4:
						if (A_1)
						{
							num2 = 8;
							continue;
						}
						num2 = 5;
						continue;
					case 5:
						for (;;)
						{
							if (true)
							{
							}
							if (!A_2)
							{
								goto IL_0141;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_012A;
							}
						}
						IL_012A:
						if (false)
						{
						}
						num2 = 7;
						continue;
						IL_0141:
						text = this.ᜎ[A_0].Value.ToString();
						num2 = 6;
						continue;
					case 6:
						goto IL_0060;
					case 7:
					{
						Dictionary<string, DictionaryEntry> dictionary = this.ᜅ(ClipboardData.b("\u1976౸ᙺὼ\u1a7e\uf380\uea82\ueb84\ue086ꞈ\uf38a\ue08c\ue38e뾐\ue192\uf094ﮖ\uea98", num));
						text = dictionary[A_0].Value.ToString();
						num2 = 3;
						continue;
					}
					case 8:
					{
						Dictionary<string, DictionaryEntry> dictionary2 = this.ᜅ(this.ᜋ);
						text = (string)dictionary2[A_0].Value;
						num2 = 1;
						continue;
					}
					}
					break;
					IL_0060:
					image = this.\u171C(text);
					num2 = 2;
				}
			}
			return image;
			IL_016D:
			return null;
		}
		}
	}

	// Token: 0x06001FBB RID: 8123 RVA: 0x0021C998 File Offset: 0x0021B998
	private byte[] ᜀ(spr\u22A5 A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0031;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		if (A_0 == null)
		{
			return null;
		}
		IL_0031:
		int num = (int)A_0.ᜁ().Length;
		byte[] array = new byte[num];
		A_0.ᜁ().Position = 0L;
		A_0.ᜁ().Read(array, 0, num);
		return array;
	}

	// Token: 0x06001FBC RID: 8124 RVA: 0x0021CA0C File Offset: 0x0021BA0C
	private spr\u22A5 ᜀ(string A_0, string A_1)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_005C;
		}
		if (false)
		{
		}
		if (true)
		{
		}
		A_1 = A_1.Replace(A_0, string.Empty);
		sprᭇ sprᭇ = this.ᜄ.DocxPackage.ᜁ(A_0);
		if (!sprᭇ.ᜁ().ContainsKey(A_1))
		{
			return null;
		}
		IL_005C:
		return sprᭇ.ᜁ()[A_1];
	}

	// Token: 0x06001FBD RID: 8125 RVA: 0x0021CA88 File Offset: 0x0021BA88
	private Dictionary<string, DictionaryEntry> ᜅ(string A_0)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			sprᭇ sprᭇ;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 1;
					continue;
				case 1:
					if (sprᭇ.ᜂ()[ClipboardData.b("ɴᡶ\u0b78ὺ剼⁾\uf380\ue682\ue984\uf486Ꚉ", num) + A_0].ᜁ() == null)
					{
						num2 = 2;
						continue;
					}
					goto IL_0120;
				case 2:
					goto IL_00B6;
				case 3:
					if (sprᭇ.ᜂ().ContainsKey(ClipboardData.b("ɴᡶ\u0b78ὺ剼⁾\uf380\ue682\ue984\uf486Ꚉ", num) + A_0))
					{
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					goto IL_0079;
				case 4:
					sprᭇ = this.ᜄ.DocxPackage.ᜁ(ClipboardData.b("ɴᡶ\u0b78ὺ剼", num));
					num2 = 3;
					continue;
				}
				if (this.ᜊ().ContainsKey(A_0))
				{
					goto IL_0181;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0079;
				default:
					if (false)
					{
					}
					num2 = 4;
					break;
				}
			}
			IL_0079:
			return null;
			IL_00B6:
			goto IL_0079;
			IL_0120:
			sprℏ sprℏ = sprᭇ.ᜂ()[ClipboardData.b("ɴᡶ\u0b78ὺ剼⁾\uf380\ue682\ue984\uf486Ꚉ", num) + A_0];
			sprℏ.ᜁ().Position = 0L;
			XmlReader xmlReader = spr\u23D7.ᜀ(sprℏ.ᜁ());
			Dictionary<string, DictionaryEntry> dictionary = new Dictionary<string, DictionaryEntry>();
			this.ᜀ(xmlReader, dictionary);
			this.ᜊ().Add(A_0, dictionary);
			return this.ᜊ()[A_0];
			IL_0181:
			return this.ᜊ()[A_0];
		}
		}
	}

	// Token: 0x06001FBE RID: 8126 RVA: 0x0021CC2C File Offset: 0x0021BC2C
	private float ᜄ(string A_0)
	{
		int num = 4;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.EndsWith(ClipboardData.b("\u0369ɫ", num)))
				{
					num2 = 3;
					continue;
				}
				goto IL_0108;
			case 1:
				A_0 = ClipboardData.b("婩", num) + A_0;
				num2 = 4;
				continue;
			case 3:
				goto IL_0103;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					goto IL_00D7;
				}
				break;
			}
			IL_002D:
			if (A_0.StartsWith(ClipboardData.b("䑩", num)))
			{
				num2 = 1;
				continue;
			}
			goto IL_00D7;
			goto IL_002D;
			IL_00D7:
			num2 = 0;
		}
		IL_0103:
		if (true)
		{
		}
		float num3 = float.Parse(A_0.Replace(ClipboardData.b("\u0369ɫ", num), string.Empty), CultureInfo.InvariantCulture);
		return (float)spr\u1C39.ᜁ().ᜀ((double)num3, PrintUnits.Inch, PrintUnits.Point);
		float num4;
		try
		{
			IL_0108:
			num4 = Convert.ToSingle(A_0, CultureInfo.InvariantCulture);
		}
		catch (Exception)
		{
			goto IL_00CB;
		}
		return num4;
		IL_00CB:
		return float.Parse(A_0, CultureInfo.InvariantCulture);
	}

	// Token: 0x06001FBF RID: 8127 RVA: 0x0021CD70 File Offset: 0x0021BD70
	private bool ᜂ(XmlReader A_0)
	{
		int num = 6;
		bool flag;
		for (;;)
		{
			if (true)
			{
			}
			flag = true;
			int num2 = 0;
			for (;;)
			{
				IL_000B:
				switch (num2)
				{
				case 0:
					if (A_0.AttributeCount > 0)
					{
						num2 = 4;
						continue;
					}
					return flag;
				case 1:
				{
					string attribute;
					if (!(attribute == ClipboardData.b("੫\u0f6dᱯűᅳ", num)))
					{
						num2 = 5;
						continue;
					}
					goto IL_0136;
				}
				case 2:
					num2 = 1;
					continue;
				case 3:
					goto IL_0136;
				case 4:
				{
					string attribute = A_0.GetAttribute(ClipboardData.b("\u1a6b\u0f6dᱯ", num), ClipboardData.b("ѫ\u1a6dѯɱ乳奵坷ॹύᙽ\ue57f\uef81\ue583\uf585ꚇ\ue589ﲋ\ueb8dﺏ\uea91煉歹ﺗ\uf599\uee9b\uf39d솟횡힣袥잧\ud8a9쮫膭잯\uddb1욳튵좷좹펻\uddbdꖿ뇁럃꿅ꛇ귉ꇋꋍￏ\ue0d1\ue4d3\ue6d5\ueed7\uf5d9뇛뿝觟賡", num));
					num2 = 8;
					continue;
				}
				case 5:
					num2 = 6;
					continue;
				case 6:
				{
					string attribute;
					if (attribute == ClipboardData.b("\u036b\u086dᙯ", num))
					{
						num2 = 3;
						continue;
					}
					return flag;
				}
				case 7:
					return flag;
				case 8:
				{
					string attribute;
					while (!(attribute == ClipboardData.b("屫", num)))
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
							num2 = 2;
							goto IL_000B;
						}
					}
					goto IL_0136;
				}
				}
				break;
				IL_0136:
				flag = false;
				num2 = 7;
			}
		}
		return flag;
	}

	// Token: 0x06001FC0 RID: 8128 RVA: 0x0021CEC4 File Offset: 0x0021BEC4
	private bool ᜀ(XmlReader A_0, string A_1)
	{
		int num = 12;
		bool flag;
		for (;;)
		{
			flag = true;
			int num2 = 6;
			for (;;)
			{
				IL_000B:
				switch (num2)
				{
				case 0:
					return flag;
				case 1:
				{
					string attribute;
					if (attribute == ClipboardData.b("ᵱታၵ", num))
					{
						num2 = 4;
						continue;
					}
					return flag;
				}
				case 2:
				{
					string attribute = A_0.GetAttribute(ClipboardData.b("ѱᕳ\u1a75", num), A_1);
					num2 = 3;
					continue;
				}
				case 3:
				{
					string attribute;
					while (!(attribute == ClipboardData.b("䉱", num)))
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						}
						if (false)
						{
						}
						if (true)
						{
						}
						num2 = 5;
						goto IL_000B;
					}
					goto IL_0126;
				}
				case 4:
					goto IL_0126;
				case 5:
					num2 = 7;
					continue;
				case 6:
					if (A_0.AttributeCount > 0)
					{
						num2 = 2;
						continue;
					}
					return flag;
				case 7:
				{
					string attribute;
					if (!(attribute == ClipboardData.b("ᑱᕳ\u1a75୷ό", num)))
					{
						num2 = 8;
						continue;
					}
					goto IL_0126;
				}
				case 8:
					num2 = 1;
					continue;
				}
				break;
				IL_0126:
				flag = false;
				num2 = 0;
			}
		}
		return flag;
	}

	// Token: 0x06001FC1 RID: 8129 RVA: 0x0021D008 File Offset: 0x0021C008
	private string ᜁ(XmlReader A_0)
	{
		int num = 2;
		string text;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_0.NodeType != XmlNodeType.EndElement)
				{
					num = 1;
					continue;
				}
				text = string.Empty;
				num = 3;
				continue;
			case 1:
				text = A_0.Value;
				A_0.Skip();
				goto IL_006B;
			case 3:
				goto IL_00B9;
			case 4:
				goto IL_0073;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006B;
				default:
					goto IL_0056;
				}
				break;
			}
			if (true)
			{
			}
			if (A_0.IsEmptyElement)
			{
				num = 5;
				continue;
			}
			A_0.Read();
			num = 0;
			continue;
			IL_006B:
			num = 4;
		}
		IL_0056:
		if (false)
		{
		}
		A_0.Read();
		return string.Empty;
		IL_0073:
		IL_00B9:
		A_0.Skip();
		return text;
	}

	// Token: 0x06001FC2 RID: 8130 RVA: 0x0021D0E4 File Offset: 0x0021C0E4
	private Color ᜃ(string A_0)
	{
		int num = 9;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!A_0.StartsWith(ClipboardData.b("८ᡰὲᥴ坶ᵸ\u1a7a\u0f7cᑾ\ue480\ued82", num)))
				{
					num2 = 4;
					continue;
				}
				goto IL_0055;
			case 1:
			{
				Color color;
				if (color == Color.Empty)
				{
					num2 = 9;
					continue;
				}
				return color;
			}
			case 2:
			{
				Color color;
				return color;
			}
			case 4:
				num2 = 5;
				continue;
			case 5:
			{
				if (A_0.StartsWith(ClipboardData.b("८ᡰὲᥴ坶ᕸቺ\u1a7c\u177e\uf580\ue682\ueb84", num)))
				{
					num2 = 10;
					continue;
				}
				Color color = this.ᜁ(A_0);
				num2 = 1;
				continue;
			}
			case 6:
				goto IL_0050;
			case 7:
				goto IL_00DA;
			case 8:
				if (A_0 == ClipboardData.b("\u0e6eѰݲ\u1a74", num))
				{
					goto IL_00CF;
				}
				num2 = 0;
				continue;
			case 9:
			{
				Color color = this.ᜀ(A_0);
				num2 = 2;
				continue;
			}
			case 10:
				goto IL_0055;
			}
			if (A_0 == null)
			{
				num2 = 6;
				continue;
			}
			num2 = 8;
			continue;
			IL_00CF:
			num2 = 7;
			continue;
			IL_0055:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00CF;
			default:
				goto IL_006B;
			}
		}
		IL_0050:
		return Color.Empty;
		IL_006B:
		if (false)
		{
		}
		return this.ᜂ(A_0);
		IL_00DA:
		if (true)
		{
		}
		return Color.Black;
	}

	// Token: 0x06001FC3 RID: 8131 RVA: 0x0021D258 File Offset: 0x0021C258
	private Color ᜂ(string A_0)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num5;
			for (;;)
			{
				IL_005C:
				int num2 = A_0.IndexOf(ClipboardData.b("䝮", num)) + 1;
				int num3 = A_0.IndexOf(ClipboardData.b("䙮", num));
				int num4 = 0;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01F2;
					default:
						if (false)
						{
						}
						switch (num4)
						{
						case 0:
							if (num2 != -1)
							{
								num4 = 1;
								continue;
							}
							goto IL_01F2;
						case 1:
							num4 = 5;
							continue;
						case 2:
							if (!A_0.StartsWith(ClipboardData.b("८ᡰὲᥴ坶ᵸ\u1a7a\u0f7cᑾ\ue480\ued82", num)))
							{
								num4 = 6;
								continue;
							}
							num4 = 7;
							continue;
						case 3:
							num5 = int.Parse(A_0.Substring(num2, num3 - num2));
							num4 = 2;
							continue;
						case 4:
							goto IL_00D8;
						case 5:
							if (num3 != -1)
							{
								num4 = 3;
								continue;
							}
							goto IL_01F2;
						case 6:
							if (true)
							{
							}
							num4 = 4;
							continue;
						case 7:
							goto IL_00BC;
						}
						goto IL_005C;
					}
				}
			}
			IL_00BC:
			string text = ClipboardData.b("幮", num);
			goto IL_010C;
			IL_00D8:
			text = ClipboardData.b("嵮", num);
			IL_010C:
			string text2 = text;
			int num6 = int.Parse(ClipboardData.b("੮ᝰ", num), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
			int num7 = int.Parse(ClipboardData.b("८䅰", num), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
			int num8 = int.Parse(ClipboardData.b("彮", num) + text2, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
			int num9 = int.Parse(num5.ToString(ClipboardData.b("㝮䍰", num)), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
			return Color.FromArgb(num6, num7, num8, num9);
			IL_01F2:
			return Color.White;
		}
		}
	}

	// Token: 0x06001FC4 RID: 8132 RVA: 0x0021D45C File Offset: 0x0021C45C
	private Color ᜁ(string A_0)
	{
		int num = 3;
		switch (0)
		{
		default:
			for (;;)
			{
				A_0 = A_0.Replace(ClipboardData.b("䩨", num), string.Empty);
				int num2 = 14;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0251;
					case 1:
					{
						int num3 = 6 - A_0.Length;
						int num4 = 0;
						num2 = 0;
						continue;
					}
					case 2:
						if (A_0.Length != 3)
						{
							num2 = 1;
							continue;
						}
						goto IL_0176;
					case 3:
						if (A_0.Length < 6)
						{
							num2 = 10;
							continue;
						}
						goto IL_0176;
					case 4:
						if (A_0.Length == 3)
						{
							num2 = 6;
							continue;
						}
						goto IL_01E9;
					case 5:
						num2 = 9;
						continue;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0174;
						default:
							if (false)
							{
							}
							A_0 = A_0.Insert(0, A_0[0].ToString());
							A_0 = A_0.Insert(2, A_0[2].ToString());
							A_0 = A_0.Insert(4, A_0[4].ToString());
							num2 = 12;
							continue;
						}
						break;
					case 7:
					{
						int num3;
						int num4;
						if (num4 >= num3)
						{
							num2 = 5;
							continue;
						}
						A_0 = A_0.Insert(0, ClipboardData.b("奨", num));
						num4++;
						num2 = 8;
						continue;
					}
					case 8:
						goto IL_0251;
					case 9:
						goto IL_01E9;
					case 10:
						goto IL_0174;
					case 11:
						A_0 = A_0.Substring(0, 6);
						num2 = 13;
						continue;
					case 12:
						goto IL_01E9;
					case 13:
						goto IL_01E9;
					case 14:
						if (A_0.Length > 6)
						{
							num2 = 11;
							continue;
						}
						num2 = 3;
						continue;
					}
					break;
					IL_0174:
					num2 = 2;
					continue;
					IL_0176:
					num2 = 4;
					continue;
					IL_0251:
					if (true)
					{
					}
					num2 = 7;
					continue;
					try
					{
						IL_01E9:
						string text = A_0.Substring(0, 2);
						string text2 = A_0.Substring(2, 2);
						string text3 = A_0.Substring(4, 2);
						int num5 = int.Parse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
						int num6 = int.Parse(text2, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
						int num7 = int.Parse(text3, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
						return Color.FromArgb(num5, num6, num7);
					}
					catch
					{
						goto IL_019C;
					}
					goto IL_0251;
				}
			}
			IL_019C:
			return Color.Empty;
		}
	}

	// Token: 0x06001FC5 RID: 8133 RVA: 0x0021D714 File Offset: 0x0021C714
	private Color ᜀ(string A_0)
	{
		int num = 10;
		for (;;)
		{
			int num2 = A_0.IndexOf(ClipboardData.b("⭯", num));
			int num3 = 0;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					if (num2 != -1)
					{
						num3 = 2;
						continue;
					}
					goto IL_0048;
				case 1:
					goto IL_0048;
				case 2:
					goto IL_0054;
				}
				break;
				IL_0054:
				A_0 = A_0.Remove(num2, A_0.Length - num2);
				A_0 = A_0.Trim();
				num3 = 1;
				continue;
				try
				{
					IL_0048:
					Color color = ColorTranslator.FromHtml(A_0);
					goto IL_0087;
				}
				catch
				{
					goto IL_0081;
				}
				goto IL_0054;
			}
		}
		IL_0081:
		return Color.Empty;
		IL_0087:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0081;
		default:
		{
			if (true)
			{
			}
			if (false)
			{
			}
			Color color;
			return color;
		}
		}
	}

	// Token: 0x06001FC6 RID: 8134 RVA: 0x0021D7E0 File Offset: 0x0021C7E0
	private float ᜀ(XmlReader A_0, string A_1, string A_2)
	{
		int num = 10;
		int num2 = 4;
		string text;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1.Length == 0)
				{
					num2 = 5;
					continue;
				}
				num2 = 6;
				continue;
			case 1:
				text = A_0.GetAttribute(A_1);
				num2 = 7;
				continue;
			case 2:
				goto IL_0106;
			case 3:
				if (text != null)
				{
					num2 = 2;
					continue;
				}
				goto IL_0129;
			case 5:
				goto IL_00EB;
			case 6:
				if (A_2 == null)
				{
					num2 = 1;
					continue;
				}
				text = A_0.GetAttribute(A_1, A_2);
				num2 = 8;
				continue;
			case 7:
				if (true)
				{
				}
				goto IL_00ED;
			case 8:
				goto IL_00ED;
			case 9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0106;
				default:
					if (false)
					{
					}
					num2 = 0;
					continue;
				}
				break;
			}
			if (A_1 != null)
			{
				num2 = 9;
				continue;
			}
			break;
			IL_00ED:
			num2 = 3;
		}
		IL_00A1:
		throw new ArgumentException(ClipboardData.b("ㅯٱsѵᅷ\u1879ॻ\u0a7d\ue57fꊁ\uea83\ue785\ue587\uef89겋\ue38d\ue58f\ue191\ue093뚕\uf697\uf599\ue89b뺝슟잡蒣좥\udda7용삫躭\udfaf삱钳펵햷쪹좻잽", num));
		IL_00EB:
		goto IL_00A1;
		IL_0106:
		return float.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture) / 20f;
		IL_0129:
		return float.MaxValue;
	}

	// Token: 0x06001FC7 RID: 8135 RVA: 0x0021D91C File Offset: 0x0021C91C
	internal MemoryStream ᜢ(XmlReader A_0)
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
		MemoryStream memoryStream = new MemoryStream();
		XmlWriter xmlWriter = spr\u23D7.ᜀ(memoryStream, Encoding.UTF8);
		xmlWriter.WriteNode(A_0, false);
		xmlWriter.Flush();
		return memoryStream;
	}

	// Token: 0x06001FC8 RID: 8136 RVA: 0x0021D978 File Offset: 0x0021C978
	private void ᜀ(XmlReader A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (true)
				{
				}
				break;
			case 1:
				goto IL_0049;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0065;
				default:
					goto IL_008D;
				}
				break;
			case 3:
				return;
			case 4:
				if (A_0.NodeType != XmlNodeType.Whitespace)
				{
					num = 2;
					continue;
				}
				goto IL_0065;
			}
			if (A_0.NodeType == XmlNodeType.Element)
			{
				num = 3;
				continue;
			}
			IL_0049:
			num = 4;
			continue;
			IL_0065:
			A_0.Read();
			num = 1;
		}
		return;
		IL_008D:
		if (false)
		{
		}
	}

	// Token: 0x04001FB1 RID: 8113
	private const char ᜀ = '\u001e';

	// Token: 0x04001FB2 RID: 8114
	private const char ᜁ = '\u001f';

	// Token: 0x04001FB3 RID: 8115
	private spr\u1FDD ᜂ;

	// Token: 0x04001FB4 RID: 8116
	private XmlReader ᜃ;

	// Token: 0x04001FB5 RID: 8117
	private Document ᜄ;

	// Token: 0x04001FB6 RID: 8118
	private string ᜅ;

	// Token: 0x04001FB7 RID: 8119
	private string ᜆ;

	// Token: 0x04001FB8 RID: 8120
	private bool ᜇ;

	// Token: 0x04001FB9 RID: 8121
	private bool ᜈ;

	// Token: 0x04001FBA RID: 8122
	private bool ᜉ;

	// Token: 0x04001FBB RID: 8123
	private float ᜊ;

	// Token: 0x04001FBC RID: 8124
	private string ᜋ = string.Empty;

	// Token: 0x04001FBD RID: 8125
	private Dictionary<string, string> ᜌ;

	// Token: 0x04001FBE RID: 8126
	private Dictionary<string, string> ᜍ;

	// Token: 0x04001FBF RID: 8127
	private Dictionary<string, DictionaryEntry> ᜎ;

	// Token: 0x04001FC0 RID: 8128
	private Dictionary<string, bool> ᜏ;

	// Token: 0x04001FC1 RID: 8129
	private Dictionary<string, string> ᜐ;

	// Token: 0x04001FC2 RID: 8130
	private Dictionary<string, Dictionary<string, DictionaryEntry>> ᜑ;

	// Token: 0x04001FC3 RID: 8131
	private Dictionary<string, DocPicture> \u1712;

	// Token: 0x04001FC4 RID: 8132
	private Dictionary<string, string> \u1713;

	// Token: 0x04001FC5 RID: 8133
	private Dictionary<string, string> \u1714;

	// Token: 0x04001FC6 RID: 8134
	private Dictionary<string, string> \u1715;

	// Token: 0x04001FC7 RID: 8135
	private CharacterFormat \u1716;

	// Token: 0x04001FC8 RID: 8136
	private bool \u1717;

	// Token: 0x04001FC9 RID: 8137
	private List<DictionaryEntry> \u1718;

	// Token: 0x04001FCA RID: 8138
	private List<DictionaryEntry> \u1719;

	// Token: 0x04001FCB RID: 8139
	private bool \u171A;

	// Token: 0x04001FCC RID: 8140
	private FieldCharType \u171B;

	// Token: 0x04001FCD RID: 8141
	private StringBuilder \u171C = new StringBuilder();

	// Token: 0x04001FCE RID: 8142
	private Stack<Field> \u171D;

	// Token: 0x04001FCF RID: 8143
	private TrackChangeType \u171E;

	// Token: 0x04001FD0 RID: 8144
	private BookmarkStart ᜟ;

	// Token: 0x04001FD1 RID: 8145
	private CommentMark ᜠ;

	// Token: 0x04001FD2 RID: 8146
	private Dictionary<string, Comment> ᜡ;

	// Token: 0x04001FD3 RID: 8147
	private Stack<Comment> ᜢ;

	// Token: 0x04001FD4 RID: 8148
	private int ᜣ = -1;

	// Token: 0x04001FD5 RID: 8149
	private Dictionary<string, int> ᜤ;

	// Token: 0x04001FD6 RID: 8150
	private Stack<int> ᜥ;
}
