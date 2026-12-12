using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020004C9 RID: 1225
internal class sprᯟ : IDisposable
{
	// Token: 0x06004B58 RID: 19288 RVA: 0x002DDE34 File Offset: 0x002DCE34
	private XmlTextWriter ᜂ()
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
		return this.ᜃ;
	}

	// Token: 0x06004B59 RID: 19289 RVA: 0x002DDE78 File Offset: 0x002DCE78
	public sprᯟ()
	{
		this.ᜉ = new sprᯟ.ᜁ();
	}

	// Token: 0x06004B5A RID: 19290 RVA: 0x002DDEA4 File Offset: 0x002DCEA4
	public void ᜀ(Stream A_0, XlsWorkbook A_1, string A_2, HTMLOptions A_3)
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
		this.ᜈ = sprᯟ.ConversionMode.Workbook;
		this.ᜃ = new XmlTextWriter(A_0, Encoding.UTF8);
		this.ᜃ.Formatting = Formatting.Indented;
		this.ᜄ = new Dictionary<string, LinkedList<string>>();
		this.ᜆ = new List<spr\u25A6.ᜀ>();
		this.ᜁ();
		this.ᜁ(A_1, A_2, A_3);
		this.ᜀ(A_1, A_2);
		this.ᜀ(A_1, A_2, A_3);
	}

	// Token: 0x06004B5B RID: 19291 RVA: 0x002DDF3C File Offset: 0x002DCF3C
	public void ᜀ(Stream A_0, XlsWorksheet A_1, string A_2, HTMLOptions A_3)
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
		this.ᜈ = sprᯟ.ConversionMode.Worksheet;
		this.ᜃ = new XmlTextWriter(A_0, Encoding.UTF8);
		this.ᜃ.Formatting = Formatting.Indented;
		this.ᜄ = new Dictionary<string, LinkedList<string>>();
		this.ᜆ = new List<spr\u25A6.ᜀ>();
		this.ᜁ();
		this.ᜀ(A_1, A_3, this.ᜃ);
		this.ᜂ().WriteEndElement();
		this.ᜂ().WriteStartElement(sprᯟ.ᜃ.ᜄ);
		this.ᜀ(A_1, A_2, A_3, this.ᜃ);
		this.ᜂ().WriteEndElement();
		this.ᜀ();
	}

	// Token: 0x06004B5C RID: 19292 RVA: 0x002DE004 File Offset: 0x002DD004
	private void ᜁ(XlsWorkbook A_0, string A_1, HTMLOptions A_2)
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
		string name = new DirectoryInfo(A_1).Name;
		this.ᜂ().WriteStartElement(sprᯟ.ᜃ.\u1712);
		this.ᜂ().WriteAttributeString(sprᯟ.ᜂ.\u173B, RecordTableEnumerator.b("м\u0c3e摀潂牄扆", num));
		this.ᜂ().WriteAttributeString(sprᯟ.ᜂ.\u173C, RecordTableEnumerator.b("\u0d3c", num));
		this.ᜂ().WriteStartElement(sprᯟ.ᜃ.\u1713);
		string text = string.Format(RecordTableEnumerator.b("䘼\u0f3e㱀浂ⵄ㍆⑈❊", num), A_0.Worksheets[0].Name);
		this.ᜂ().WriteAttributeString(sprᯟ.ᜂ.\u1717, Path.Combine(name, text));
		this.ᜂ().WriteAttributeString(sprᯟ.ᜂ.\u173D, RecordTableEnumerator.b("䤼倾ㅀ", num));
		this.ᜂ().WriteAttributeString(sprᯟ.ᜂ.\u173E, RecordTableEnumerator.b("尼䨾㕀ⱂ", num));
		this.ᜂ().WriteEndElement();
		this.ᜂ().WriteStartElement(sprᯟ.ᜃ.\u1713);
		this.ᜂ().WriteAttributeString(sprᯟ.ᜂ.\u1717, Path.Combine(name, RecordTableEnumerator.b("䤼帾⍀あ歄⽆㵈♊⅌", num)));
		this.ᜂ().WriteAttributeString(sprᯟ.ᜂ.\u173D, RecordTableEnumerator.b("弼倾㕀㝂⩄⩆", num));
		this.ᜂ().WriteAttributeString(sprᯟ.ᜂ.\u173E, RecordTableEnumerator.b("尼䨾㕀ⱂ", num));
		this.ᜂ().WriteEndElement();
		this.ᜂ().WriteStartElement(sprᯟ.ᜃ.\u1714);
		this.ᜂ().WriteStartElement(sprᯟ.ᜃ.ᜄ);
		this.ᜂ().WriteString(RecordTableEnumerator.b("椼圾⡀あ敄㍆ⱈ㍊㥌潎♐㩒㥔㭖祘㩚ⵜ⽞Ѡɢᝤ䝦٨ժŬ᙮兰\u1a72፴坶൸፺\u187c彾\ue380\uf182\uea84\uf086愈\uee8aﾌ꾎\uf590ﲒ\uf094\ue496릘\uf59a\uf29c\ueb9e膠킢키\ud7a6\ud9a8쒪\udfac\udbae醰햲잴횶풸\udeba캼醾", num));
		this.ᜀ();
		this.ᜀ();
		this.ᜀ();
		this.ᜀ();
	}

	// Token: 0x06004B5D RID: 19293 RVA: 0x002DE200 File Offset: 0x002DD200
	private void ᜀ(XlsWorkbook A_0, string A_1)
	{
		int num = 5;
		switch (0)
		{
		default:
			for (;;)
			{
				string name = new DirectoryInfo(A_1).Name;
				int count = A_0.Worksheets.Count;
				string text = Path.Combine(A_1, RecordTableEnumerator.b("伺尼崾㉀浂ⵄ㍆⑈❊", num));
				FileStream fileStream = new FileStream(text, FileMode.OpenOrCreate);
				this.ᜃ = new XmlTextWriter(fileStream, Encoding.UTF8);
				this.ᜃ.Formatting = Formatting.Indented;
				this.ᜂ().WriteStartElement(sprᯟ.ᜃ.ᜀ);
				this.ᜂ().WriteStartElement(sprᯟ.ᜃ.ᜃ);
				this.ᜂ().WriteAttributeString(sprᯟ.ᜂ.\u1736, RecordTableEnumerator.b("伺堼䜾㕀求♄㑆㩈", num));
				this.ᜂ().WriteString(sprᯟ.ᜃ.ᜈ);
				this.ᜂ().WriteString(sprᯟ.ᜀ.ᜀ);
				this.ᜂ().WriteString(sprᯟ.ᜂ.ᝆ);
				this.ᜂ().WriteString(sprᯟ.ᜀ.ᜄ);
				this.ᜂ().WriteString(RecordTableEnumerator.b("堺刼匾ⵀ≂㕄㑆ⱈ", num));
				this.ᜂ().WriteString(sprᯟ.ᜀ.ᜅ);
				this.ᜂ().WriteString(sprᯟ.ᜂ.ᝇ);
				this.ᜂ().WriteString(sprᯟ.ᜀ.ᜄ);
				this.ᜂ().WriteString(RecordTableEnumerator.b("\u0b3a", num));
				this.ᜂ().WriteString(sprᯟ.ᜀ.ᜅ);
				this.ᜂ().WriteString(sprᯟ.ᜂ.ᝈ);
				this.ᜂ().WriteString(sprᯟ.ᜀ.ᜄ);
				this.ᜂ().WriteString(RecordTableEnumerator.b("䠺唼倾㙀", num));
				this.ᜂ().WriteString(sprᯟ.ᜀ.ᜅ);
				this.ᜂ().WriteString(sprᯟ.ᜀ.ᜁ);
				this.ᜂ().WriteString(sprᯟ.ᜃ.ᜅ);
				this.ᜂ().WriteString(sprᯟ.ᜀ.ᜀ);
				this.ᜂ().WriteString(sprᯟ.ᜂ.ᜮ + sprᯟ.ᜀ.ᜄ + sprᯟ.ᜂ.\u173F + sprᯟ.ᜀ.ᜅ);
				this.ᜂ().WriteString(sprᯟ.ᜂ.ᜬ + sprᯟ.ᜀ.ᜄ + RecordTableEnumerator.b("洺堼䴾╀≂⭄♆", num) + sprᯟ.ᜀ.ᜅ);
				this.ᜂ().WriteString(sprᯟ.ᜂ.ᜍ + sprᯟ.ᜀ.ᜄ + RecordTableEnumerator.b("\u0a3a\u0e3c伾㥀", num) + sprᯟ.ᜀ.ᜅ);
				this.ᜂ().WriteString(sprᯟ.ᜂ.ᜥ + sprᯟ.ᜀ.ᜄ + sprᯟ.ᜂ.ᜂ + sprᯟ.ᜀ.ᜅ);
				this.ᜂ().WriteString(sprᯟ.ᜂ.ᜅ + sprᯟ.ᜀ.ᜄ + RecordTableEnumerator.b("䤺娼崾楀煂灄牆效祊硌穎結慒恔扖灘", num) + sprᯟ.ᜀ.ᜅ);
				this.ᜂ().WriteString(sprᯟ.ᜀ.ᜁ);
				this.ᜂ().WriteString(sprᯟ.ᜂ.ᝅ);
				this.ᜂ().WriteString(sprᯟ.ᜀ.ᜀ);
				this.ᜂ().WriteString(sprᯟ.ᜂ.ᜮ + sprᯟ.ᜀ.ᜄ + sprᯟ.ᜂ.\u173F + sprᯟ.ᜀ.ᜅ);
				this.ᜂ().WriteString(sprᯟ.ᜀ.ᜁ);
				this.ᜂ().WriteString(RecordTableEnumerator.b("ᔺ攼\u0e3e", num));
				this.ᜂ().WriteString(sprᯟ.ᜀ.ᜀ);
				this.ᜂ().WriteString(sprᯟ.ᜂ.\u1715);
				this.ᜂ().WriteString(sprᯟ.ᜀ.ᜄ);
				this.ᜂ().WriteString(sprᯟ.ᜂ.\u1716);
				this.ᜂ().WriteString(sprᯟ.ᜀ.ᜅ);
				this.ᜂ().WriteString(sprᯟ.ᜂ.ᜐ);
				this.ᜂ().WriteString(sprᯟ.ᜀ.ᜄ);
				this.ᜂ().WriteString(RecordTableEnumerator.b("\u0b3a堼刾", num));
				this.ᜂ().WriteString(sprᯟ.ᜀ.ᜅ);
				this.ᜂ().WriteString(sprᯟ.ᜂ.ᜰ);
				this.ᜂ().WriteString(sprᯟ.ᜀ.ᜄ);
				this.ᜂ().WriteString(RecordTableEnumerator.b("\u0b3a䴼䜾", num));
				this.ᜂ().WriteString(sprᯟ.ᜀ.ᜅ);
				this.ᜂ().WriteString(sprᯟ.ᜀ.ᜁ);
				this.ᜀ();
				this.ᜂ().WriteStartElement(sprᯟ.ᜃ.ᜄ);
				this.ᜂ().WriteAttributeString(sprᯟ.ᜂ.ᝀ, RecordTableEnumerator.b("䤺娼崾楀獂楄睆效祊硌穎硐", num));
				this.ᜂ().WriteAttributeString(sprᯟ.ᜂ.ᝁ, RecordTableEnumerator.b("䤺娼崾楀獂楄睆效筊摌", num));
				this.ᜂ().WriteAttributeString(sprᯟ.ᜂ.ᝂ, RecordTableEnumerator.b("䤺娼崾楀獂楄睆效筊摌", num));
				this.ᜂ().WriteAttributeString(sprᯟ.ᜂ.ᜆ, RecordTableEnumerator.b("ᠺԼ\u0f3e祀獂組睆", num));
				this.ᜂ().WriteStartElement(sprᯟ.ᜃ.ᜈ);
				this.ᜂ().WriteAttributeString(sprᯟ.ᜂ.ᜉ, RecordTableEnumerator.b("\u0b3a", num));
				this.ᜂ().WriteStartElement(sprᯟ.ᜃ.ᜊ);
				this.ᜂ().WriteAttributeString(sprᯟ.ᜂ.ᜈ, RecordTableEnumerator.b("挺\u0c3c", num));
				int num2 = 0;
				int num3 = 0;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_0526;
					case 1:
						goto IL_0545;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_054A;
						default:
							if (false)
							{
							}
							goto IL_0526;
						}
						break;
					case 3:
						if (num2 >= count)
						{
							num3 = 1;
							continue;
						}
						goto IL_054A;
					}
					break;
					IL_0526:
					num3 = 3;
					continue;
					IL_054A:
					this.ᜂ().WriteStartElement(sprᯟ.ᜃ.ᜉ);
					string text2 = string.Format(RecordTableEnumerator.b("䀺\u0d3c䈾潀⭂ㅄ⩆╈", num), A_0.Worksheets[num2].Name);
					this.ᜂ().WriteStartElement(sprᯟ.ᜃ.ᜅ);
					this.ᜂ().WriteAttributeString(sprᯟ.ᜂ.ᝄ, text2);
					this.ᜂ().WriteAttributeString(sprᯟ.ᜂ.ᝃ, sprᯟ.ᜂ.ᜰ);
					this.ᜂ().WriteString(A_0.Worksheets[num2].Name);
					this.ᜂ().WriteEndElement();
					this.ᜂ().WriteEndElement();
					num2++;
					if (true)
					{
					}
					num3 = 2;
				}
			}
			IL_0545:
			this.ᜀ();
			this.ᜀ();
			this.ᜀ();
			this.ᜀ();
			this.ᜂ().Close();
			return;
		}
	}

	// Token: 0x06004B5E RID: 19294 RVA: 0x002DE85C File Offset: 0x002DD85C
	private void ᜀ(XlsWorksheet A_0, HTMLOptions A_1, XmlWriter A_2)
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
		this.ᜂ().WriteStartElement(sprᯟ.ᜃ.ᜃ);
		this.ᜂ().WriteAttributeString(sprᯟ.ᜂ.\u1736, RecordTableEnumerator.b("䈵崷䈹䠻ᄽ⌿ㅁ㝃", num));
		string text = this.ᜀ(A_0, A_1);
		this.ᜂ().WriteString(text);
		this.ᜀ();
	}

	// Token: 0x06004B5F RID: 19295 RVA: 0x002DE8EC File Offset: 0x002DD8EC
	private void ᜁ()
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
		this.ᜂ().WriteStartElement(sprᯟ.ᜃ.ᜀ);
		this.ᜂ().WriteStartElement(sprᯟ.ᜃ.ᜁ);
	}

	// Token: 0x06004B60 RID: 19296 RVA: 0x002DE948 File Offset: 0x002DD948
	private void ᜀ()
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
		this.ᜂ().WriteEndElement();
		this.ᜂ().Flush();
	}

	// Token: 0x06004B61 RID: 19297 RVA: 0x002DE99C File Offset: 0x002DD99C
	private string ᜀ(XlsWorksheet A_0, HTMLOptions A_1)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			StringBuilder stringBuilder;
			for (;;)
			{
				new sprᱥ(new sprᱥ.ᜀ(A_0.GetRowHeightPixels));
				new sprᱥ(new sprᱥ.ᜀ(A_0.GetColumnWidthPixels));
				stringBuilder = new StringBuilder();
				IXLSRange allocatedRange = A_0.AllocatedRange;
				int row = allocatedRange.Row;
				int column = allocatedRange.Column;
				int lastRow = allocatedRange.LastRow;
				int lastColumn = allocatedRange.LastColumn;
				IPictures pictures = A_0.Pictures;
				int num2 = 0;
				int num3 = 0;
				string text = null;
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				int num7 = 0;
				int num8;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_089A:
					string text2 = text;
					text = string.Concat(new string[]
					{
						text2,
						sprᯟ.ᜂ.ᜌ,
						sprᯟ.ᜀ.ᜄ,
						sprᯟ.ᜂ.ᜎ,
						sprᯟ.ᜀ.ᜅ
					});
					text2 = this.ᜇ;
					this.ᜇ = string.Concat(new string[]
					{
						text2,
						sprᯟ.ᜂ.ᜌ,
						sprᯟ.ᜀ.ᜄ,
						sprᯟ.ᜂ.ᜎ,
						sprᯟ.ᜀ.ᜅ
					});
					num8 = 67;
					break;
				}
				default:
					if (false)
					{
					}
					num8 = 16;
					break;
				}
				for (;;)
				{
					IXLSRange ixlsrange;
					int num11;
					int num12;
					string text7;
					string text8;
					Dictionary<string, string> dictionary;
					Dictionary<string, string> dictionary2;
					string text11;
					string text13;
					switch (num8)
					{
					case 0:
					{
						string text2 = text;
						text = string.Concat(new string[]
						{
							text2,
							sprᯟ.ᜂ.ᜯ,
							sprᯟ.ᜀ.ᜄ,
							sprᯟ.ᜂ.ᜰ,
							sprᯟ.ᜀ.ᜅ
						});
						text2 = this.ᜇ;
						this.ᜇ = string.Concat(new string[]
						{
							text2,
							sprᯟ.ᜂ.ᜯ,
							sprᯟ.ᜀ.ᜄ,
							sprᯟ.ᜂ.ᜰ,
							sprᯟ.ᜀ.ᜅ
						});
						num8 = 38;
						continue;
					}
					case 1:
						num8 = 60;
						continue;
					case 2:
						goto IL_0313;
					case 3:
						if (ixlsrange.VerticalAlignment == VerticalAlignType.Top)
						{
							num8 = 0;
							continue;
						}
						goto IL_0C50;
					case 4:
					{
						num5 = this.ᜆ[num7].ᜂ();
						num6 = this.ᜆ[num7].ᜅ();
						int num9 = this.ᜆ[num7].ᜇ();
						int num10 = this.ᜆ[num7].ᜃ();
						string text3 = (num9 + 1).ToString() + this.ᜀ(num10 + 1);
						IXLSRange ixlsrange2 = A_0.AllocatedRange[text3];
						num8 = 57;
						continue;
					}
					case 5:
						text = text + sprᯟ.ᜂ.ᜏ + sprᯟ.ᜀ.ᜄ + sprᯟ.ᜂ.\u1712;
						this.ᜇ = this.ᜇ + sprᯟ.ᜂ.ᜏ + sprᯟ.ᜀ.ᜄ + sprᯟ.ᜂ.\u1712;
						num8 = 21;
						continue;
					case 6:
					{
						string text4 = text;
						text = string.Concat(new string[]
						{
							text4,
							sprᯟ.ᜂ.ᜥ,
							sprᯟ.ᜀ.ᜄ,
							sprᯟ.ᜂ.ᜂ,
							sprᯟ.ᜀ.ᜅ
						});
						string text5 = this.ᜇ;
						this.ᜇ = string.Concat(new string[]
						{
							text5,
							sprᯟ.ᜂ.ᜥ,
							sprᯟ.ᜀ.ᜄ,
							sprᯟ.ᜂ.ᜂ,
							sprᯟ.ᜀ.ᜅ
						});
						num8 = 22;
						continue;
					}
					case 7:
						if (num11 > lastRow)
						{
							num8 = 52;
							continue;
						}
						num12 = 1;
						num8 = 34;
						continue;
					case 8:
						num11++;
						num8 = 14;
						continue;
					case 9:
					{
						if (num12 > lastColumn)
						{
							num8 = 8;
							continue;
						}
						num2++;
						string text6 = num11.ToString();
						text7 = text6 + this.ᜀ(num12);
						ixlsrange = A_0.AllocatedRange[text7];
						num8 = 56;
						continue;
					}
					case 10:
						goto IL_0632;
					case 11:
						if (ixlsrange.Style.Font.IsBold)
						{
							num8 = 6;
							continue;
						}
						goto IL_0998;
					case 12:
						text = text + sprᯟ.ᜂ.ᜏ + sprᯟ.ᜀ.ᜄ + sprᯟ.ᜂ.ᜐ;
						this.ᜇ = this.ᜇ + sprᯟ.ᜂ.ᜏ + sprᯟ.ᜀ.ᜄ + sprᯟ.ᜂ.ᜐ;
						num8 = 53;
						continue;
					case 13:
						text = text + sprᯟ.ᜂ.ᜏ + sprᯟ.ᜀ.ᜄ + sprᯟ.ᜂ.ᜑ;
						this.ᜇ = this.ᜇ + sprᯟ.ᜂ.ᜏ + sprᯟ.ᜀ.ᜄ + sprᯟ.ᜂ.ᜑ;
						num8 = 30;
						continue;
					case 14:
						goto IL_06F9;
					case 15:
						goto IL_04E7;
					case 16:
						if (A_0.HasMergedCells)
						{
							num8 = 43;
							continue;
						}
						goto IL_0AF9;
					case 17:
						goto IL_110D;
					case 18:
					{
						string text2 = text;
						text = string.Concat(new string[]
						{
							text2,
							sprᯟ.ᜂ.ᜯ,
							sprᯟ.ᜀ.ᜄ,
							sprᯟ.ᜂ.\u1733,
							sprᯟ.ᜀ.ᜅ
						});
						text2 = this.ᜇ;
						this.ᜇ = string.Concat(new string[]
						{
							text2,
							sprᯟ.ᜂ.ᜯ,
							sprᯟ.ᜀ.ᜄ,
							sprᯟ.ᜂ.\u1733,
							sprᯟ.ᜀ.ᜅ
						});
						num8 = 32;
						continue;
					}
					case 19:
					{
						string text2 = text;
						text = string.Concat(new string[]
						{
							text2,
							sprᯟ.ᜂ.ᜯ,
							sprᯟ.ᜀ.ᜄ,
							sprᯟ.ᜂ.ᜱ,
							sprᯟ.ᜀ.ᜅ
						});
						text2 = this.ᜇ;
						this.ᜇ = string.Concat(new string[]
						{
							text2,
							sprᯟ.ᜂ.ᜯ,
							sprᯟ.ᜀ.ᜄ,
							sprᯟ.ᜂ.ᜱ,
							sprᯟ.ᜀ.ᜅ
						});
						num8 = 15;
						continue;
					}
					case 20:
						if (num12 == num6 + 1)
						{
							num8 = 82;
							continue;
						}
						goto IL_044D;
					case 21:
						goto IL_0423;
					case 22:
						goto IL_0998;
					case 23:
						if (ixlsrange.VerticalAlignment == VerticalAlignType.Bottom)
						{
							num8 = 19;
							continue;
						}
						goto IL_04E7;
					case 24:
						this.ᜀ(A_0, stringBuilder);
						num8 = 49;
						continue;
					case 25:
						if (ixlsrange.HorizontalAlignment == HorizontalAlignType.Distributed)
						{
							num8 = 33;
							continue;
						}
						goto IL_148B;
					case 26:
						goto IL_12AC;
					case 27:
						if (!text8.Equals(RecordTableEnumerator.b("\u0b44⡆❈⹊", num)))
						{
							num8 = 76;
							continue;
						}
						goto IL_07F9;
					case 28:
						goto IL_148B;
					case 29:
						if (ixlsrange.Style.Font.IsStrikethrough)
						{
							num8 = 31;
							continue;
						}
						goto IL_1031;
					case 30:
						goto IL_1508;
					case 31:
						goto IL_089A;
					case 32:
						goto IL_14B4;
					case 33:
						text = text + sprᯟ.ᜂ.ᜏ + sprᯟ.ᜀ.ᜄ + sprᯟ.ᜂ.\u1732;
						this.ᜇ = this.ᜇ + sprᯟ.ᜂ.ᜏ + sprᯟ.ᜀ.ᜄ + sprᯟ.ᜂ.\u1732;
						num8 = 28;
						continue;
					case 34:
						goto IL_12AC;
					case 35:
						try
						{
							num8 = 1;
							for (;;)
							{
								switch (num8)
								{
								case 2:
								{
									Dictionary<string, LinkedList<string>>.KeyCollection.Enumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num8 = 3;
										continue;
									}
									string text9 = enumerator.Current;
									LinkedList<string> linkedList = this.ᜄ[text9];
									stringBuilder.AppendLine();
									stringBuilder.Append(linkedList.First.Value);
									stringBuilder.Append(text9);
									num8 = 0;
									continue;
								}
								case 3:
									num8 = 4;
									continue;
								case 4:
									goto IL_0D11;
								}
								IL_0CA2:
								num8 = 2;
								continue;
								goto IL_0CA2;
							}
							IL_0D11:
							goto IL_1316;
						}
						finally
						{
							Dictionary<string, LinkedList<string>>.KeyCollection.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
						goto IL_0D24;
						IL_1316:
						num8 = 79;
						continue;
					case 36:
						if (ixlsrange.VerticalAlignment == VerticalAlignType.Distributed)
						{
							num8 = 39;
							continue;
						}
						goto IL_14DE;
					case 37:
						try
						{
							num8 = 3;
							for (;;)
							{
								switch (num8)
								{
								case 1:
								{
									Dictionary<string, string>.KeyCollection.Enumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num8 = 6;
										continue;
									}
									string text10 = enumerator2.Current;
									num8 = 4;
									continue;
								}
								case 2:
									goto IL_061F;
								case 4:
								{
									string text10;
									if (!dictionary.ContainsKey(text10))
									{
										num8 = 5;
										continue;
									}
									break;
								}
								case 5:
								{
									string text2 = this.ᜇ;
									string text10;
									this.ᜇ = string.Concat(new string[]
									{
										text2,
										text10,
										sprᯟ.ᜀ.ᜄ,
										dictionary2[text10],
										sprᯟ.ᜀ.ᜅ
									});
									num8 = 0;
									continue;
								}
								case 6:
									num8 = 2;
									continue;
								}
								IL_0572:
								num8 = 1;
								continue;
								goto IL_0572;
							}
							IL_061F:
							goto IL_089F;
						}
						finally
						{
							Dictionary<string, string>.KeyCollection.Enumerator enumerator2;
							((IDisposable)enumerator2).Dispose();
						}
						goto IL_0632;
						IL_089F:
						num7++;
						num8 = 58;
						continue;
					case 38:
						goto IL_0C50;
					case 39:
					{
						string text2 = text;
						text = string.Concat(new string[]
						{
							text2,
							sprᯟ.ᜂ.ᜯ,
							sprᯟ.ᜀ.ᜄ,
							sprᯟ.ᜂ.\u1732,
							sprᯟ.ᜀ.ᜅ
						});
						text2 = this.ᜇ;
						this.ᜇ = string.Concat(new string[]
						{
							text2,
							sprᯟ.ᜂ.ᜯ,
							sprᯟ.ᜀ.ᜄ,
							sprᯟ.ᜂ.\u1732,
							sprᯟ.ᜀ.ᜅ
						});
						num8 = 64;
						continue;
					}
					case 40:
					{
						string text2 = text;
						text = string.Concat(new string[]
						{
							text2,
							sprᯟ.ᜂ.ᜯ,
							sprᯟ.ᜀ.ᜄ,
							sprᯟ.ᜂ.\u1712,
							sprᯟ.ᜀ.ᜅ
						});
						text2 = this.ᜇ;
						this.ᜇ = string.Concat(new string[]
						{
							text2,
							sprᯟ.ᜂ.ᜯ,
							sprᯟ.ᜀ.ᜄ,
							sprᯟ.ᜂ.\u1712,
							sprᯟ.ᜀ.ᜅ
						});
						num8 = 48;
						continue;
					}
					case 41:
						goto IL_1302;
					case 42:
						text11 = sprᯟ.ᜂ.\u1734;
						num8 = 46;
						continue;
					case 43:
					{
						spr\u1FBC spr_u1FBC = A_0.MergeCells;
						spr_u1FBC.ᜀ(A_0[row, column, lastRow, lastColumn], this.ᜆ);
						num8 = 45;
						continue;
					}
					case 44:
						if (ixlsrange.VerticalAlignment == VerticalAlignType.Center)
						{
							num8 = 40;
							continue;
						}
						goto IL_1381;
					case 45:
						goto IL_0AF9;
					case 46:
						if (ixlsrange.HasNumber)
						{
							num8 = 66;
							continue;
						}
						goto IL_071F;
					case 47:
						if (A_1.ImagePath != null)
						{
							num8 = 24;
							continue;
						}
						goto IL_159F;
					case 48:
						goto IL_1381;
					case 49:
						goto IL_159D;
					case 50:
						goto IL_1302;
					case 51:
						num8 = 47;
						continue;
					case 52:
					{
						string text12 = string.Concat(new string[]
						{
							sprᯟ.ᜃ.ᜈ,
							sprᯟ.ᜀ.ᜀ,
							sprᯟ.ᜂ.ᝆ,
							sprᯟ.ᜀ.ᜄ,
							RecordTableEnumerator.b("♄⡆╈❊ⱌ㽎≐㙒", num),
							sprᯟ.ᜀ.ᜅ,
							sprᯟ.ᜂ.ᝇ,
							sprᯟ.ᜀ.ᜄ,
							RecordTableEnumerator.b("畄", num),
							sprᯟ.ᜀ.ᜅ,
							sprᯟ.ᜂ.ᝈ,
							sprᯟ.ᜀ.ᜄ,
							RecordTableEnumerator.b("㙄⽆♈㱊", num),
							sprᯟ.ᜀ.ᜁ
						});
						stringBuilder.Append(text12);
						Dictionary<string, LinkedList<string>>.KeyCollection.Enumerator enumerator = this.ᜄ.Keys.GetEnumerator();
						num8 = 35;
						continue;
					}
					case 53:
						goto IL_1357;
					case 54:
						if (A_0.HasMergedCells)
						{
							num8 = 1;
							continue;
						}
						goto IL_044D;
					case 55:
						goto IL_0D24;
					case 56:
					{
						if (A_1.TextMode == HTMLOptions.GetText.NumberText)
						{
							num8 = 65;
							continue;
						}
						string value = ixlsrange.Value;
						num8 = 55;
						continue;
					}
					case 57:
						if (num11 == num5 + 1)
						{
							num8 = 10;
							continue;
						}
						goto IL_044D;
					case 58:
						goto IL_044D;
					case 59:
						goto IL_071F;
					case 60:
						if (num7 < this.ᜆ.Count)
						{
							num8 = 4;
							continue;
						}
						goto IL_044D;
					case 61:
						if (ixlsrange.HorizontalAlignment == HorizontalAlignType.Center)
						{
							num8 = 5;
							continue;
						}
						goto IL_0423;
					case 62:
						if (ixlsrange.VerticalAlignment == VerticalAlignType.Justify)
						{
							num8 = 18;
							continue;
						}
						goto IL_14B4;
					case 63:
						if (ixlsrange.HorizontalAlignment == HorizontalAlignType.Justify)
						{
							num8 = 78;
							continue;
						}
						goto IL_0313;
					case 64:
						goto IL_14DE;
					case 65:
					{
						string numberText = ixlsrange.NumberText;
						num8 = 77;
						continue;
					}
					case 66:
						text11 = sprᯟ.ᜂ.ᜑ;
						num8 = 59;
						continue;
					case 67:
						goto IL_1031;
					case 68:
						goto IL_06F9;
					case 69:
						if (ixlsrange.HorizontalAlignment == HorizontalAlignType.General)
						{
							num8 = 42;
							continue;
						}
						goto IL_110D;
					case 70:
						if (ixlsrange.HorizontalAlignment == HorizontalAlignType.Right)
						{
							num8 = 13;
							continue;
						}
						goto IL_1508;
					case 71:
						goto IL_086C;
					case 72:
						goto IL_07F9;
					case 73:
					{
						string text2 = text;
						text = string.Concat(new string[]
						{
							text2,
							sprᯟ.ᜂ.ᜌ,
							sprᯟ.ᜀ.ᜄ,
							sprᯟ.ᜂ.ᜁ,
							sprᯟ.ᜀ.ᜅ
						});
						text2 = this.ᜇ;
						this.ᜇ = string.Concat(new string[]
						{
							text2,
							sprᯟ.ᜂ.ᜌ,
							sprᯟ.ᜀ.ᜄ,
							sprᯟ.ᜂ.ᜁ,
							sprᯟ.ᜀ.ᜅ
						});
						num8 = 71;
						continue;
					}
					case 74:
					{
						LinkedList<string> linkedList2 = new LinkedList<string>();
						linkedList2.AddFirst(text13);
						num4++;
						linkedList2.AddLast(text7);
						this.ᜄ.Add(this.ᜇ, linkedList2);
						num3++;
						num8 = 50;
						continue;
					}
					case 75:
						if (ixlsrange.HorizontalAlignment == HorizontalAlignType.Left)
						{
							num8 = 12;
							continue;
						}
						goto IL_1357;
					case 76:
					{
						string text2 = text;
						text = string.Concat(new string[]
						{
							text2,
							sprᯟ.ᜂ.ᜮ,
							sprᯟ.ᜀ.ᜄ,
							sprᯟ.ᜂ.ᜄ,
							sprᯟ.ᜀ.ᜅ
						});
						text2 = this.ᜇ;
						this.ᜇ = string.Concat(new string[]
						{
							text2,
							sprᯟ.ᜂ.ᜮ,
							sprᯟ.ᜀ.ᜄ,
							sprᯟ.ᜂ.ᜄ,
							sprᯟ.ᜀ.ᜅ
						});
						num8 = 72;
						continue;
					}
					case 77:
						goto IL_0D24;
					case 78:
						text = text + sprᯟ.ᜂ.ᜏ + sprᯟ.ᜀ.ᜄ + sprᯟ.ᜂ.\u1733;
						this.ᜇ = this.ᜇ + sprᯟ.ᜂ.ᜏ + sprᯟ.ᜀ.ᜄ + sprᯟ.ᜂ.\u1733;
						num8 = 2;
						continue;
					case 79:
						if (A_0.HasPictures)
						{
							num8 = 51;
							continue;
						}
						goto IL_159F;
					case 80:
						if (ixlsrange.Style.Font.IsItalic)
						{
							num8 = 73;
							continue;
						}
						goto IL_086C;
					case 81:
					{
						if (!this.ᜄ.ContainsKey(this.ᜇ))
						{
							num8 = 74;
							continue;
						}
						LinkedList<string> linkedList3 = this.ᜄ[this.ᜇ];
						linkedList3.AddLast(text7);
						num8 = 41;
						continue;
					}
					case 82:
					{
						dictionary = this.ᜀ(ixlsrange);
						IXLSRange ixlsrange2;
						dictionary2 = this.ᜀ(ixlsrange2);
						Dictionary<string, string>.KeyCollection.Enumerator enumerator2 = dictionary2.Keys.GetEnumerator();
						num8 = 37;
						continue;
					}
					}
					break;
					IL_0313:
					num8 = 25;
					continue;
					IL_0423:
					num8 = 75;
					continue;
					IL_044D:
					this.ᜇ = this.ᜀ(ixlsrange, this.ᜇ);
					text = sprᯟ.ᜀ.ᜃ + text7 + this.ᜇ;
					num8 = 11;
					continue;
					IL_04E7:
					num8 = 3;
					continue;
					IL_0632:
					if (true)
					{
					}
					num8 = 20;
					continue;
					IL_06F9:
					num8 = 7;
					continue;
					IL_071F:
					text = text + sprᯟ.ᜂ.ᜏ + sprᯟ.ᜀ.ᜄ + text11;
					this.ᜇ = this.ᜇ + sprᯟ.ᜂ.ᜏ + sprᯟ.ᜀ.ᜄ + text11;
					num8 = 17;
					continue;
					IL_07F9:
					num8 = 23;
					continue;
					IL_086C:
					num8 = 29;
					continue;
					IL_0998:
					num8 = 80;
					continue;
					IL_0AF9:
					num11 = 1;
					num8 = 68;
					continue;
					IL_0C50:
					num8 = 44;
					continue;
					IL_0D24:
					A_0.GetColumnWidthPixels(num12);
					int rowHeightPixels = A_0.GetRowHeightPixels(num11);
					int rotation = ixlsrange.Style.Rotation;
					string text14 = ixlsrange.Style.Font.FontName.ToString();
					Color color = this.ᜀ(ixlsrange.Style.Font.Color);
					int r = (int)color.R;
					int g = (int)color.G;
					int b = (int)color.B;
					string text15 = string.Concat(new object[]
					{
						sprᯟ.ᜂ.ᜡ,
						sprᯟ.ᜀ.ᜆ,
						r,
						sprᯟ.ᜀ.ᜂ,
						g,
						sprᯟ.ᜀ.ᜂ,
						b,
						sprᯟ.ᜀ.ᜇ
					});
					double size = ixlsrange.Style.Font.Size;
					string name = ixlsrange.Style.Color.Name;
					ixlsrange.Style.KnownColor.ToString();
					int r2 = (int)ixlsrange.Style.Color.R;
					int g2 = (int)ixlsrange.Style.Color.G;
					int b2 = (int)ixlsrange.Style.Color.B;
					string text16 = string.Concat(new object[]
					{
						sprᯟ.ᜂ.ᜡ,
						sprᯟ.ᜀ.ᜆ,
						r2,
						sprᯟ.ᜀ.ᜂ,
						g2,
						sprᯟ.ᜀ.ᜂ,
						b2,
						sprᯟ.ᜀ.ᜇ
					});
					text8 = ixlsrange.Style.Font.Underline.ToString(CultureInfo.InstalledUICulture.NumberFormat);
					this.ᜇ = string.Concat(new object[]
					{
						sprᯟ.ᜀ.ᜀ,
						sprᯟ.ᜂ.ᜊ,
						sprᯟ.ᜀ.ᜄ,
						text15,
						sprᯟ.ᜀ.ᜅ,
						sprᯟ.ᜂ.ᜬ,
						sprᯟ.ᜀ.ᜄ,
						text14,
						sprᯟ.ᜀ.ᜅ,
						sprᯟ.ᜂ.ᜍ,
						sprᯟ.ᜀ.ᜄ,
						size,
						RecordTableEnumerator.b("㕄㍆", num),
						sprᯟ.ᜀ.ᜅ,
						sprᯟ.ᜂ.ᜅ,
						sprᯟ.ᜀ.ᜄ,
						text16,
						sprᯟ.ᜀ.ᜅ,
						sprᯟ.ᜂ.\u1738,
						sprᯟ.ᜀ.ᜄ,
						rowHeightPixels,
						sprᯟ.ᜀ.ᜅ
					});
					dictionary = new Dictionary<string, string>();
					dictionary2 = new Dictionary<string, string>();
					num8 = 54;
					continue;
					IL_1031:
					num8 = 27;
					continue;
					IL_110D:
					text += sprᯟ.ᜀ.ᜁ;
					this.ᜇ += sprᯟ.ᜀ.ᜁ;
					text13 = RecordTableEnumerator.b("歄\u1f46", num) + num4;
					num8 = 81;
					continue;
					IL_12AC:
					num8 = 9;
					continue;
					IL_1302:
					num12++;
					num8 = 26;
					continue;
					IL_1357:
					num8 = 70;
					continue;
					IL_1381:
					num8 = 36;
					continue;
					IL_148B:
					num8 = 69;
					continue;
					IL_14B4:
					num8 = 61;
					continue;
					IL_14DE:
					num8 = 62;
					continue;
					IL_1508:
					num8 = 63;
				}
			}
			IL_159D:
			IL_159F:
			return stringBuilder.ToString();
		}
		}
	}

	// Token: 0x06004B62 RID: 19298 RVA: 0x002DFF6C File Offset: 0x002DEF6C
	private Color ᜀ(Color A_0)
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
		return Color.FromArgb(255, (int)A_0.R, (int)A_0.G, (int)A_0.B);
	}

	// Token: 0x06004B63 RID: 19299 RVA: 0x002DFFC8 File Offset: 0x002DEFC8
	private string ᜀ(IXLSRange A_0, string A_1)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			string text9;
			string text13;
			string text17;
			string text21;
			for (;;)
			{
				string text = RecordTableEnumerator.b("猼倾⽀♂", num);
				string text2 = A_0.Borders[BordersLineType.EdgeTop].LineStyle.ToString();
				string text3 = A_0.Borders[BordersLineType.EdgeBottom].LineStyle.ToString();
				string text4 = A_0.Borders[BordersLineType.EdgeLeft].LineStyle.ToString();
				string text5 = A_0.Borders[BordersLineType.EdgeRight].LineStyle.ToString();
				string text6 = A_0.Style.Borders[BordersLineType.EdgeTop].Color.R.ToString();
				string text7 = A_0.Style.Borders[BordersLineType.EdgeTop].Color.G.ToString();
				string text8 = A_0.Style.Borders[BordersLineType.EdgeTop].Color.B.ToString();
				text9 = string.Concat(new string[]
				{
					sprᯟ.ᜂ.ᜡ,
					sprᯟ.ᜀ.ᜆ,
					text6,
					sprᯟ.ᜀ.ᜂ,
					text7,
					sprᯟ.ᜀ.ᜂ,
					text8,
					sprᯟ.ᜀ.ᜇ
				});
				string text10 = A_0.Style.Borders[BordersLineType.EdgeBottom].Color.R.ToString();
				string text11 = A_0.Style.Borders[BordersLineType.EdgeBottom].Color.G.ToString();
				string text12 = A_0.Style.Borders[BordersLineType.EdgeBottom].Color.B.ToString();
				text13 = string.Concat(new string[]
				{
					sprᯟ.ᜂ.ᜡ,
					sprᯟ.ᜀ.ᜆ,
					text10,
					sprᯟ.ᜀ.ᜂ,
					text11,
					sprᯟ.ᜀ.ᜂ,
					text12,
					sprᯟ.ᜀ.ᜇ
				});
				string text14 = A_0.Style.Borders[BordersLineType.EdgeLeft].Color.R.ToString();
				string text15 = A_0.Style.Borders[BordersLineType.EdgeLeft].Color.G.ToString();
				string text16 = A_0.Style.Borders[BordersLineType.EdgeLeft].Color.B.ToString();
				text17 = string.Concat(new string[]
				{
					sprᯟ.ᜂ.ᜡ,
					sprᯟ.ᜀ.ᜆ,
					text14,
					sprᯟ.ᜀ.ᜂ,
					text15,
					sprᯟ.ᜀ.ᜂ,
					text16,
					sprᯟ.ᜀ.ᜇ
				});
				string text18 = A_0.Style.Borders[BordersLineType.EdgeRight].Color.R.ToString();
				string text19 = A_0.Style.Borders[BordersLineType.EdgeRight].Color.G.ToString();
				string text20 = A_0.Style.Borders[BordersLineType.EdgeRight].Color.B.ToString();
				text21 = string.Concat(new string[]
				{
					sprᯟ.ᜂ.ᜡ,
					sprᯟ.ᜀ.ᜆ,
					text18,
					sprᯟ.ᜀ.ᜂ,
					text19,
					sprᯟ.ᜀ.ᜂ,
					text20,
					sprᯟ.ᜀ.ᜇ
				});
				int num2 = 2;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
					{
						object obj = A_1;
						A_1 = string.Concat(new object[]
						{
							obj,
							sprᯟ.ᜂ.\u171A,
							sprᯟ.ᜀ.ᜄ,
							this.ᜀ(text3),
							sprᯟ.ᜀ.ᜅ,
							sprᯟ.ᜂ.ᜧ,
							sprᯟ.ᜀ.ᜄ,
							this.ᜁ(text3),
							sprᯟ.ᜀ.ᜅ
						});
						num2 = 3;
						continue;
					}
					case 1:
						goto IL_05AD;
					case 2:
						if (text2 != text)
						{
							num2 = 8;
							continue;
						}
						goto IL_050D;
					case 3:
						goto IL_04E4;
					case 4:
						if (text3 != text)
						{
							num2 = 0;
							continue;
						}
						goto IL_04E4;
					case 5:
					{
						object obj2 = A_1;
						A_1 = string.Concat(new object[]
						{
							obj2,
							sprᯟ.ᜂ.\u171B,
							sprᯟ.ᜀ.ᜄ,
							this.ᜀ(text4),
							sprᯟ.ᜀ.ᜅ,
							sprᯟ.ᜂ.ᜨ,
							sprᯟ.ᜀ.ᜄ,
							this.ᜁ(text4),
							sprᯟ.ᜀ.ᜅ
						});
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_063B;
						default:
							if (false)
							{
							}
							num2 = 9;
							continue;
						}
						break;
					}
					case 6:
						goto IL_063B;
					case 7:
					{
						object obj3 = A_1;
						A_1 = string.Concat(new object[]
						{
							obj3,
							sprᯟ.ᜂ.\u171C,
							sprᯟ.ᜀ.ᜄ,
							this.ᜀ(text5),
							sprᯟ.ᜀ.ᜅ,
							sprᯟ.ᜂ.ᜩ,
							sprᯟ.ᜀ.ᜄ,
							this.ᜁ(text5),
							sprᯟ.ᜀ.ᜅ
						});
						num2 = 1;
						continue;
					}
					case 8:
					{
						object obj4 = A_1;
						A_1 = string.Concat(new object[]
						{
							obj4,
							sprᯟ.ᜂ.\u1719,
							sprᯟ.ᜀ.ᜄ,
							this.ᜀ(text2),
							sprᯟ.ᜀ.ᜅ,
							sprᯟ.ᜂ.ᜦ,
							sprᯟ.ᜀ.ᜄ,
							this.ᜁ(text2),
							sprᯟ.ᜀ.ᜅ
						});
						num2 = 10;
						continue;
					}
					case 9:
						goto IL_062F;
					case 10:
						goto IL_050D;
					case 11:
						if (text4 != text)
						{
							num2 = 5;
							continue;
						}
						goto IL_062F;
					}
					break;
					IL_04E4:
					num2 = 11;
					continue;
					IL_050D:
					num2 = 4;
					continue;
					IL_062F:
					num2 = 6;
					continue;
					IL_063B:
					if (!(text5 != text))
					{
						goto IL_06D6;
					}
					num2 = 7;
				}
			}
			IL_05AD:
			IL_06D6:
			string text22 = A_1;
			A_1 = string.Concat(new string[]
			{
				text22,
				sprᯟ.ᜂ.\u171D,
				sprᯟ.ᜀ.ᜄ,
				text9,
				sprᯟ.ᜀ.ᜅ,
				sprᯟ.ᜂ.\u171E,
				sprᯟ.ᜀ.ᜄ,
				text13,
				sprᯟ.ᜀ.ᜅ,
				sprᯟ.ᜂ.ᜟ,
				sprᯟ.ᜀ.ᜄ,
				text17,
				sprᯟ.ᜀ.ᜅ,
				sprᯟ.ᜂ.ᜠ,
				sprᯟ.ᜀ.ᜄ,
				text21,
				sprᯟ.ᜀ.ᜅ
			});
			return A_1;
		}
		}
	}

	// Token: 0x06004B64 RID: 19300 RVA: 0x002E0754 File Offset: 0x002DF754
	private float ᜁ(string A_0)
	{
		int num = 19;
		float num2;
		for (;;)
		{
			num2 = 0f;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return num2;
			default:
			{
				if (false)
				{
				}
				int num3 = 7;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						return num2;
					case 1:
						num3 = 6;
						continue;
					case 2:
						num3 = 12;
						continue;
					case 3:
						return num2;
					case 4:
						return num2;
					case 5:
						spr\u22D2.\u1777 = new Dictionary<string, int>(13)
						{
							{
								RecordTableEnumerator.b("ň⩊\u244c㵎", num),
								0
							},
							{
								RecordTableEnumerator.b("\u0d48⑊㡌ⵎ㵐㙒", num),
								1
							},
							{
								RecordTableEnumerator.b("ᵈ⍊\u244cⅎ", num),
								2
							},
							{
								RecordTableEnumerator.b("\u0d48⩊㹌❎㑐㝒", num),
								3
							},
							{
								RecordTableEnumerator.b("\u0d48⑊㥌㭎㑐㝒", num),
								4
							},
							{
								RecordTableEnumerator.b("\u0d48⩊㹌❎๐㝒㩔⍖", num),
								5
							},
							{
								RecordTableEnumerator.b("ᩈ❊ⱌⅎ═㙒ㅔࡖ㵘㩚⹜㝞㹠ݢ\u0a64፦", num),
								6
							},
							{
								RecordTableEnumerator.b("\u0d48⩊㹌❎๐㝒㩔⍖\u0658㽚㉜⭞", num),
								7
							},
							{
								RecordTableEnumerator.b("ш⹊⥌♎\u2450㹒", num),
								8
							},
							{
								RecordTableEnumerator.b("ш⹊⥌♎\u2450㹒\u0a54㍖㡘⡚㕜㩞ՠ", num),
								9
							},
							{
								RecordTableEnumerator.b("ш⹊⥌♎\u2450㹒\u0a54㍖㡘⡚㕜^ՠ\u0c62ᅤ", num),
								10
							},
							{
								RecordTableEnumerator.b("ш⹊⥌♎\u2450㹒\u0a54㍖㡘⡚㕜^ՠ\u0c62ᅤ㡦൨Ѫᥬ", num),
								11
							},
							{
								RecordTableEnumerator.b("ᵈ⍊\u244cⱎ㩐", num),
								12
							}
						};
						num3 = 8;
						continue;
					case 6:
						if (spr\u22D2.\u1777 == null)
						{
							num3 = 5;
							continue;
						}
						goto IL_02B8;
					case 7:
						if (A_0 != null)
						{
							num3 = 1;
							continue;
						}
						return num2;
					case 8:
						goto IL_02B8;
					case 9:
					{
						int num4;
						if (spr\u22D2.\u1777.TryGetValue(A_0, out num4))
						{
							num3 = 2;
							continue;
						}
						return num2;
					}
					case 10:
						return num2;
					case 11:
						num3 = 0;
						continue;
					case 12:
					{
						int num4;
						switch (num4)
						{
						case 0:
							if (true)
							{
							}
							num2 = 0.5f;
							num3 = 14;
							continue;
						case 1:
							num2 = 3f;
							num3 = 10;
							continue;
						case 2:
						case 3:
						case 4:
						case 5:
						case 6:
						case 7:
							num2 = 1f;
							num3 = 13;
							continue;
						case 8:
						case 9:
						case 10:
						case 11:
							num2 = 2f;
							num3 = 4;
							continue;
						case 12:
							num2 = 3f;
							num3 = 3;
							continue;
						default:
							num3 = 11;
							continue;
						}
						break;
					}
					case 13:
						return num2;
					case 14:
						return num2;
					}
					break;
					IL_02B8:
					num3 = 9;
				}
				break;
			}
			}
		}
		return num2;
	}

	// Token: 0x06004B65 RID: 19301 RVA: 0x002E0A50 File Offset: 0x002DFA50
	private string ᜀ(string A_0)
	{
		int num = 6;
		string text;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0239:
			text = sprᯟ.ᜂ.ᜫ;
			num2 = 9;
			break;
		default:
			if (false)
			{
			}
			goto IL_0065;
		}
		for (;;)
		{
			IL_0027:
			switch (num2)
			{
			case 0:
				num2 = 8;
				continue;
			case 1:
				goto IL_02AE;
			case 2:
				if (A_0 != null)
				{
					num2 = 6;
					continue;
				}
				return text;
			case 3:
				return text;
			case 4:
				return text;
			case 5:
				if (spr\u22D2.\u1778 == null)
				{
					num2 = 11;
					continue;
				}
				goto IL_02AE;
			case 6:
				num2 = 5;
				continue;
			case 7:
				return text;
			case 8:
			{
				int num3;
				switch (num3)
				{
				case 0:
				case 1:
				case 2:
				case 3:
					text = sprᯟ.ᜂ.ᜢ;
					num2 = 3;
					continue;
				case 4:
					if (true)
					{
					}
					text = sprᯟ.ᜂ.ᜃ;
					num2 = 4;
					continue;
				case 5:
				case 6:
					text = sprᯟ.ᜂ.ᜪ;
					num2 = 7;
					continue;
				case 7:
				case 8:
				case 9:
				case 10:
				case 11:
				case 12:
					goto IL_0239;
				default:
					num2 = 10;
					continue;
				}
				break;
			}
			case 9:
				return text;
			case 10:
				num2 = 12;
				continue;
			case 11:
				spr\u22D2.\u1778 = new Dictionary<string, int>(13)
				{
					{
						RecordTableEnumerator.b("栻嘽⤿ⱁ", num),
						0
					},
					{
						RecordTableEnumerator.b("焻嬽\u243f⭁ㅃ⭅", num),
						1
					},
					{
						RecordTableEnumerator.b("栻嘽⤿⅁⽃", num),
						2
					},
					{
						RecordTableEnumerator.b("琻弽⤿ぁ", num),
						3
					},
					{
						RecordTableEnumerator.b("砻儽㔿⁁⡃⍅", num),
						4
					},
					{
						RecordTableEnumerator.b("砻弽㌿⩁⅃≅", num),
						5
					},
					{
						RecordTableEnumerator.b("焻嬽\u243f⭁ㅃ⭅ᝇ⹉ⵋ㵍㡏㝑こ", num),
						6
					},
					{
						RecordTableEnumerator.b("砻儽㐿㙁⅃≅", num),
						7
					},
					{
						RecordTableEnumerator.b("砻弽㌿⩁\u1b43≅❇㹉", num),
						8
					},
					{
						RecordTableEnumerator.b("焻嬽\u243f⭁ㅃ⭅ᝇ⹉ⵋ㵍㡏\u0d51こ㥕ⱗ", num),
						9
					},
					{
						RecordTableEnumerator.b("漻刽ℿⱁぃ⍅ⱇᕉ⡋⽍⍏㩑\u0b53㉕㝗⹙", num),
						10
					},
					{
						RecordTableEnumerator.b("砻弽㌿⩁\u1b43≅❇㹉ፋ⩍㽏♑", num),
						11
					},
					{
						RecordTableEnumerator.b("焻嬽\u243f⭁ㅃ⭅ᝇ⹉ⵋ㵍㡏\u0d51こ㥕ⱗՙ㡛ㅝᑟ", num),
						12
					}
				};
				num2 = 1;
				continue;
			case 12:
				return text;
			case 13:
			{
				int num3;
				if (spr\u22D2.\u1778.TryGetValue(A_0, out num3))
				{
					num2 = 0;
					continue;
				}
				return text;
			}
			}
			goto IL_0065;
			IL_02AE:
			num2 = 13;
		}
		return text;
		IL_0065:
		text = sprᯟ.ᜂ.ᜢ;
		num2 = 2;
		goto IL_0027;
	}

	// Token: 0x06004B66 RID: 19302 RVA: 0x002E0D38 File Offset: 0x002DFD38
	private Dictionary<string, string> ᜀ(IXLSRange A_0)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			Dictionary<string, string> dictionary;
			for (;;)
			{
				dictionary = new Dictionary<string, string>();
				string text = RecordTableEnumerator.b("焾⹀ⵂ⁄", num);
				string text2 = A_0.Borders[BordersLineType.EdgeTop].LineStyle.ToString();
				string text3 = A_0.Borders[BordersLineType.EdgeBottom].LineStyle.ToString();
				string text4 = A_0.Borders[BordersLineType.EdgeLeft].LineStyle.ToString();
				string text5 = A_0.Borders[BordersLineType.EdgeRight].LineStyle.ToString();
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_019A;
					case 1:
						if (text2 != text)
						{
							num2 = 6;
							continue;
						}
						goto IL_019A;
					case 2:
						return dictionary;
					case 3:
						dictionary.Add(sprᯟ.ᜂ.\u171C, this.ᜀ(text5));
						dictionary.Add(sprᯟ.ᜂ.ᜩ, this.ᜁ(text5).ToString());
						num2 = 2;
						continue;
					case 4:
						dictionary.Add(sprᯟ.ᜂ.\u171B, this.ᜀ(text4));
						dictionary.Add(sprᯟ.ᜂ.ᜨ, this.ᜁ(text4).ToString());
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_024A;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num2 = 9;
							continue;
						}
						break;
					case 5:
						if (text4 != text)
						{
							num2 = 4;
							continue;
						}
						goto IL_023E;
					case 6:
						dictionary.Add(sprᯟ.ᜂ.\u1719, this.ᜀ(text2));
						dictionary.Add(sprᯟ.ᜂ.ᜦ, this.ᜁ(text2).ToString());
						num2 = 0;
						continue;
					case 7:
						if (text3 != text)
						{
							num2 = 8;
							continue;
						}
						goto IL_0170;
					case 8:
						dictionary.Add(sprᯟ.ᜂ.\u171A, this.ᜀ(text3));
						dictionary.Add(sprᯟ.ᜂ.ᜧ, this.ᜁ(text3).ToString());
						num2 = 10;
						continue;
					case 9:
						goto IL_023E;
					case 10:
						goto IL_0170;
					case 11:
						goto IL_024A;
					}
					break;
					IL_0170:
					num2 = 5;
					continue;
					IL_019A:
					num2 = 7;
					continue;
					IL_023E:
					num2 = 11;
					continue;
					IL_024A:
					if (!(text5 != text))
					{
						return dictionary;
					}
					num2 = 3;
				}
			}
			return dictionary;
		}
		}
	}

	// Token: 0x06004B67 RID: 19303 RVA: 0x002E0FEC File Offset: 0x002DFFEC
	private void ᜀ(XlsWorksheet A_0, StringBuilder A_1)
	{
		int num = 14;
		switch (0)
		{
		default:
			for (;;)
			{
				IPictures pictures = A_0.Pictures;
				int num2 = 0;
				int num3 = 1;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (true)
						{
						}
						if (num2 < pictures.Count)
						{
							IPictureShape pictureShape = pictures[num2];
							Image picture = pictureShape.Picture;
							int left = pictureShape.Left;
							int top = pictureShape.Top;
							int height = pictureShape.Height;
							int width = pictureShape.Width;
							string text = RecordTableEnumerator.b("橃⽅ぇ", num) + num2;
							string text2 = text + sprᯟ.ᜀ.ᜀ;
							text2 = string.Concat(new object[]
							{
								text2,
								sprᯟ.ᜂ.\u1713,
								sprᯟ.ᜀ.ᜄ,
								left,
								RecordTableEnumerator.b("㑃㹅", num),
								sprᯟ.ᜀ.ᜅ
							});
							text2 = string.Concat(new object[]
							{
								text2,
								sprᯟ.ᜂ.\u1714,
								sprᯟ.ᜀ.ᜄ,
								top,
								RecordTableEnumerator.b("㑃㹅", num),
								sprᯟ.ᜀ.ᜅ
							});
							text2 = string.Concat(new string[]
							{
								text2,
								sprᯟ.ᜂ.\u1738,
								sprᯟ.ᜀ.ᜄ,
								height.ToString(CultureInfo.InvariantCulture),
								RecordTableEnumerator.b("㑃㹅", num),
								sprᯟ.ᜀ.ᜅ
							});
							text2 = string.Concat(new object[]
							{
								text2,
								sprᯟ.ᜂ.\u1739,
								sprᯟ.ᜀ.ᜄ,
								width,
								RecordTableEnumerator.b("㑃㹅", num),
								sprᯟ.ᜀ.ᜅ
							});
							text2 = string.Concat(new string[]
							{
								text2,
								sprᯟ.ᜂ.\u1715,
								sprᯟ.ᜀ.ᜄ,
								sprᯟ.ᜂ.\u1716,
								sprᯟ.ᜀ.ᜁ
							});
							A_1.Append(text2);
							A_1.AppendLine();
							num2++;
							num3 = 3;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0290;
						default:
							if (false)
							{
							}
							num3 = 2;
							continue;
						}
						break;
					case 1:
						goto IL_0051;
					case 2:
						return;
					case 3:
						goto IL_0290;
					}
					break;
					IL_0051:
					num3 = 0;
					continue;
					IL_0290:
					goto IL_0051;
				}
			}
			return;
		}
	}

	// Token: 0x06004B68 RID: 19304 RVA: 0x002E1290 File Offset: 0x002E0290
	private List<string> ᜀ(XlsWorksheet A_0)
	{
		List<string> list;
		for (;;)
		{
			IL_0000:
			switch (0)
			{
			default:
				for (;;)
				{
					spr\u1FBC spr_u1FBC = A_0.MergeCells;
					IXLSRange allocatedRange = A_0.AllocatedRange;
					int row = allocatedRange.Row;
					int column = allocatedRange.Column;
					int lastRow = allocatedRange.LastRow;
					int lastColumn = allocatedRange.LastColumn;
					spr_u1FBC.ᜀ(A_0[row, column, lastRow, lastColumn], this.ᜆ);
					list = new List<string>();
					int num = 0;
					int num2 = 0;
					for (;;)
					{
						if (true)
						{
						}
						int num3;
						int num5;
						switch (num2)
						{
						case 0:
							goto IL_01C8;
						case 1:
							goto IL_01A2;
						case 2:
						{
							int num4;
							if (num3 != num4)
							{
								num2 = 3;
								continue;
							}
							goto IL_00D9;
						}
						case 3:
							goto IL_01F7;
						case 4:
							return list;
						case 5:
						{
							int num6;
							if (num5 == num6)
							{
								num2 = 12;
								continue;
							}
							goto IL_01F7;
						}
						case 6:
							goto IL_01A2;
						case 7:
						{
							int num7;
							if (num3 > num7)
							{
								num2 = 11;
								continue;
							}
							num2 = 5;
							continue;
						}
						case 8:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0000;
							default:
								if (false)
								{
								}
								goto IL_0273;
							}
							break;
						case 9:
							goto IL_01C8;
						case 10:
							num++;
							num2 = 9;
							continue;
						case 11:
							num5++;
							num2 = 1;
							continue;
						case 12:
							num2 = 2;
							continue;
						case 13:
						{
							int num8;
							if (num5 > num8)
							{
								num2 = 10;
								continue;
							}
							int num4;
							num3 = num4;
							num2 = 8;
							continue;
						}
						case 14:
							goto IL_00D9;
						case 15:
						{
							if (num >= this.ᜆ.Count)
							{
								num2 = 4;
								continue;
							}
							int num6 = this.ᜆ[num].ᜂ() + 1;
							int num8 = this.ᜆ[num].ᜇ() + 1;
							int num4 = this.ᜆ[num].ᜅ() + 1;
							int num7 = this.ᜆ[num].ᜃ() + 1;
							num5 = num6;
							num2 = 6;
							continue;
						}
						case 16:
							goto IL_0273;
						}
						break;
						IL_00D9:
						num3++;
						num2 = 16;
						continue;
						IL_01A2:
						num2 = 13;
						continue;
						IL_01C8:
						num2 = 15;
						continue;
						IL_01F7:
						string text = string.Concat(new object[]
						{
							sprᯟ.ᜀ.ᜆ,
							num5,
							sprᯟ.ᜀ.ᜂ,
							num3,
							sprᯟ.ᜀ.ᜇ
						});
						list.Add(text);
						num2 = 14;
						continue;
						IL_0273:
						num2 = 7;
					}
				}
				break;
			}
		}
		return list;
	}

	// Token: 0x06004B69 RID: 19305 RVA: 0x002E1568 File Offset: 0x002E0568
	private void ᜀ(XlsWorksheet A_0, string A_1, HTMLOptions A_2, XmlTextWriter A_3)
	{
		int num = 8;
		switch (0)
		{
		default:
			for (;;)
			{
				new StringBuilder();
				IXLSRange allocatedRange = A_0.AllocatedRange;
				int row = allocatedRange.Row;
				int column = allocatedRange.Column;
				int lastRow = allocatedRange.LastRow;
				int lastColumn = allocatedRange.LastColumn;
				List<string> list = new List<string>();
				List<string> list2 = new List<string>();
				IPictures pictures = A_0.Pictures;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				int num6 = 63;
				for (;;)
				{
					int num12;
					Dictionary<string, LinkedList<string>>.KeyCollection.Enumerator enumerator;
					string text3;
					string text6;
					List<int> list3;
					int num19;
					switch (num6)
					{
					case 0:
						A_3.WriteAttributeString(sprᯟ.ᜂ.ᜣ, num4.ToString());
						num6 = 67;
						continue;
					case 1:
						A_3.WriteRaw(RecordTableEnumerator.b("ᠽ⸿⁁㝃㙅獇", num));
						num6 = 71;
						continue;
					case 2:
					{
						int num7;
						int num8;
						num3 = num7 - num8 + 1;
						int num9;
						int num10;
						num4 = num9 - num10 + 1;
						num6 = 54;
						continue;
					}
					case 3:
					{
						int num11 = 1;
						num6 = 75;
						continue;
					}
					case 4:
					{
						int num8;
						if (num12 == num8 + 1)
						{
							num6 = 2;
							continue;
						}
						goto IL_05E7;
					}
					case 5:
					{
						try
						{
							num6 = 4;
							for (;;)
							{
								switch (num6)
								{
								case 1:
								{
									LinkedList<string> linkedList;
									string text;
									if (linkedList.Contains(text))
									{
										goto IL_06A8;
									}
									break;
								}
								case 2:
									if (!enumerator.MoveNext())
									{
										num6 = 3;
										continue;
									}
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_06A8;
									default:
									{
										if (false)
										{
										}
										string text2 = enumerator.Current;
										LinkedList<string> linkedList = this.ᜄ[text2];
										num6 = 1;
										continue;
									}
									}
									break;
								case 3:
									num6 = 6;
									continue;
								case 5:
								{
									LinkedList<string> linkedList;
									text3 = linkedList.First.Value.Substring(1);
									num6 = 0;
									continue;
								}
								case 6:
									goto IL_06E5;
								}
								goto IL_063C;
								IL_06A8:
								num6 = 5;
								continue;
								IL_06B6:
								num6 = 2;
								continue;
								IL_063C:
								goto IL_06B6;
							}
							IL_06E5:
							goto IL_08DD;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						goto IL_06F8;
						IL_08DD:
						A_3.WriteAttributeString(sprᯟ.ᜂ.ᜈ, text3);
						string text4 = null;
						num6 = 74;
						continue;
					}
					case 6:
						goto IL_0B52;
					case 7:
					{
						int num11;
						if (num11 > lastRow)
						{
							num6 = 42;
							continue;
						}
						int rowHeightPixels = A_0.GetRowHeightPixels(num11);
						A_3.WriteStartElement(sprᯟ.ᜃ.ᜊ);
						num5 += rowHeightPixels;
						num12 = 1;
						num6 = 6;
						continue;
					}
					case 8:
					{
						string text4;
						if (text4.Equals(""))
						{
							num6 = 1;
							continue;
						}
						goto IL_0201;
					}
					case 9:
						goto IL_0B80;
					case 10:
						A_3.WriteStartElement(sprᯟ.ᜃ.ᜉ);
						num6 = 19;
						continue;
					case 11:
					{
						string text4;
						if (!text4.Equals(""))
						{
							num6 = 29;
							continue;
						}
						goto IL_02A2;
					}
					case 12:
					{
						if (num12 > lastColumn)
						{
							num6 = 35;
							continue;
						}
						int num11;
						string text5 = num11.ToString();
						string text = text5 + this.ᜀ(num12);
						IXLSRange ixlsrange = A_0.AllocatedRange[text];
						ixlsrange.ColumnWidth + RecordTableEnumerator.b("ሽ", num);
						num6 = 73;
						continue;
					}
					case 13:
						goto IL_0858;
					case 14:
						goto IL_02BA;
					case 15:
						if (A_0.HasMergedCells)
						{
							num6 = 48;
							continue;
						}
						goto IL_0A34;
					case 16:
						A_3.WriteStartElement(sprᯟ.ᜃ.ᜉ);
						text6 = RecordTableEnumerator.b("堽ℿ⹁㝃⍅", num);
						num6 = 66;
						continue;
					case 17:
					{
						int num11;
						string text7 = string.Concat(new object[]
						{
							sprᯟ.ᜀ.ᜆ,
							num11,
							sprᯟ.ᜀ.ᜂ,
							num12,
							sprᯟ.ᜀ.ᜇ
						});
						num6 = 23;
						continue;
					}
					case 18:
						goto IL_0CFF;
					case 19:
						goto IL_0742;
					case 20:
						num6 = 4;
						continue;
					case 21:
						goto IL_0B52;
					case 22:
						goto IL_06F8;
					case 23:
					{
						string text7;
						if (!list.Contains(text7))
						{
							num6 = 16;
							continue;
						}
						goto IL_09B8;
					}
					case 24:
						goto IL_09F4;
					case 25:
					{
						string text4;
						IXLSRange ixlsrange;
						int num13;
						this.ᜀ(text4, ixlsrange, num13, list3, num12, A_0, A_2);
						num6 = 55;
						continue;
					}
					case 26:
						if (num4 > 1)
						{
							num6 = 0;
							continue;
						}
						goto IL_088C;
					case 27:
						this.ᜀ(A_0, A_3, A_1, A_2);
						num6 = 34;
						continue;
					case 28:
						goto IL_0B80;
					case 29:
					{
						string text5;
						IXLSRange ixlsrange;
						int num13 = this.ᜀ(ixlsrange, A_3, list3, num12, text5, A_0, A_2);
						int num14 = num12;
						int num15 = 0;
						num6 = 61;
						continue;
					}
					case 30:
						goto IL_09F4;
					case 31:
						A_3.WriteRaw(RecordTableEnumerator.b("ᠽ⸿⁁㝃㙅獇", num));
						num6 = 14;
						continue;
					case 32:
					{
						string text8;
						if (text8.Equals(""))
						{
							num6 = 31;
							continue;
						}
						IXLSRange ixlsrange;
						int num16;
						this.ᜀ(text8, ixlsrange, num16, list3, num12, A_0, A_2);
						num6 = 46;
						continue;
					}
					case 33:
						num6 = 11;
						continue;
					case 34:
						goto IL_0990;
					case 35:
					{
						if (true)
						{
						}
						A_3.WriteEndElement();
						int num11;
						num11++;
						num6 = 18;
						continue;
					}
					case 36:
						goto IL_0365;
					case 37:
					{
						int num13;
						int num15;
						if (num15 >= num13)
						{
							num6 = 25;
							continue;
						}
						int num11;
						int num14;
						string text7 = string.Concat(new object[]
						{
							sprᯟ.ᜀ.ᜆ,
							num11,
							sprᯟ.ᜀ.ᜂ,
							num14,
							sprᯟ.ᜀ.ᜇ
						});
						list.Add(text7);
						num14++;
						num15++;
						num6 = 22;
						continue;
					}
					case 38:
						goto IL_0D69;
					case 39:
						if (A_2.ImagePath != null)
						{
							num6 = 27;
							continue;
						}
						goto IL_0990;
					case 40:
						if (!A_0.HasMergedCells)
						{
							num6 = 45;
							continue;
						}
						goto IL_09B8;
					case 41:
					{
						IXLSRange ixlsrange;
						string text4 = ixlsrange.NumberText;
						num6 = 65;
						continue;
					}
					case 42:
						goto IL_0D1F;
					case 43:
					{
						int num10 = this.ᜆ[num2].ᜂ();
						int num8 = this.ᜆ[num2].ᜅ();
						int num9 = this.ᜆ[num2].ᜇ();
						int num7 = this.ᜆ[num2].ᜃ();
						num6 = 77;
						continue;
					}
					case 44:
						if (text6.Equals(RecordTableEnumerator.b("堽ℿ⹁㝃⍅", num)))
						{
							num6 = 33;
							continue;
						}
						goto IL_02A2;
					case 45:
					{
						string text5;
						IXLSRange ixlsrange;
						int num16 = this.ᜀ(ixlsrange, A_3, list3, num12, text5, A_0, A_2);
						int num17 = num12;
						int num18 = 0;
						num6 = 28;
						continue;
					}
					case 46:
						goto IL_02BA;
					case 47:
						if (text6.Equals(RecordTableEnumerator.b("䨽㈿㝁⅃", num)))
						{
							num6 = 76;
							continue;
						}
						goto IL_080E;
					case 48:
					{
						list = this.ᜀ(A_0);
						spr\u1FBC spr_u1FBC = A_0.MergeCells;
						spr_u1FBC.ᜀ(A_0[row, column, lastRow, lastColumn], this.ᜆ);
						num6 = 69;
						continue;
					}
					case 49:
						if (A_0.HasMergedCells)
						{
							num6 = 17;
							continue;
						}
						goto IL_0D69;
					case 50:
					{
						string text9 = "";
						Dictionary<string, LinkedList<string>>.KeyCollection.Enumerator enumerator2 = this.ᜄ.Keys.GetEnumerator();
						num6 = 72;
						continue;
					}
					case 51:
					{
						int num16;
						int num18;
						if (num18 >= num16)
						{
							num6 = 50;
							continue;
						}
						int num11;
						int num17;
						string text10 = string.Concat(new object[]
						{
							sprᯟ.ᜀ.ᜆ,
							num11,
							sprᯟ.ᜀ.ᜂ,
							num17,
							sprᯟ.ᜀ.ᜇ
						});
						list2.Add(text10);
						num17++;
						num18++;
						num6 = 9;
						continue;
					}
					case 52:
					{
						int num11;
						string text11 = string.Concat(new object[]
						{
							sprᯟ.ᜀ.ᜆ,
							num11,
							sprᯟ.ᜀ.ᜂ,
							num12,
							sprᯟ.ᜀ.ᜇ
						});
						num6 = 56;
						continue;
					}
					case 53:
						goto IL_09B8;
					case 54:
						if (num3 > 1)
						{
							num6 = 70;
							continue;
						}
						goto IL_09CF;
					case 55:
						goto IL_02A2;
					case 56:
					{
						string text11;
						if (!list2.Contains(text11))
						{
							num6 = 10;
							continue;
						}
						goto IL_09B8;
					}
					case 57:
						goto IL_09CF;
					case 58:
						goto IL_080E;
					case 59:
						goto IL_05E7;
					case 60:
						goto IL_0365;
					case 61:
						goto IL_06F8;
					case 62:
						num6 = 39;
						continue;
					case 63:
						if (A_0.HasPictures)
						{
							num6 = 62;
							continue;
						}
						goto IL_0990;
					case 64:
					{
						if (num19 > lastColumn)
						{
							num6 = 3;
							continue;
						}
						A_3.WriteStartElement(sprᯟ.ᜃ.ᜍ);
						int columnWidthPixels = A_0.GetColumnWidthPixels(num19);
						list3.Add(columnWidthPixels);
						A_3.WriteAttributeString(sprᯟ.ᜂ.\u1739, A_0.GetColumnWidthPixels(num19).ToString());
						A_3.WriteEndElement();
						num19++;
						num6 = 30;
						continue;
					}
					case 65:
						goto IL_0858;
					case 66:
						if (num2 < this.ᜆ.Count)
						{
							num6 = 43;
							continue;
						}
						goto IL_05E7;
					case 67:
						goto IL_088C;
					case 68:
					{
						IXLSRange ixlsrange;
						string text8 = ixlsrange.NumberText;
						num6 = 60;
						continue;
					}
					case 69:
						goto IL_0A34;
					case 70:
						A_3.WriteAttributeString(sprᯟ.ᜂ.ᜤ, num3.ToString());
						num6 = 57;
						continue;
					case 71:
						goto IL_0201;
					case 72:
					{
						string text9;
						try
						{
							num6 = 4;
							for (;;)
							{
								switch (num6)
								{
								case 0:
								{
									LinkedList<string> linkedList2;
									text9 = linkedList2.First.Value.Substring(1);
									num6 = 2;
									continue;
								}
								case 1:
									num6 = 6;
									continue;
								case 3:
								{
									string text;
									LinkedList<string> linkedList2;
									if (linkedList2.Contains(text))
									{
										num6 = 0;
										continue;
									}
									break;
								}
								case 5:
								{
									Dictionary<string, LinkedList<string>>.KeyCollection.Enumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num6 = 1;
										continue;
									}
									string text12 = enumerator2.Current;
									LinkedList<string> linkedList2 = this.ᜄ[text12];
									num6 = 3;
									continue;
								}
								case 6:
									goto IL_05D4;
								}
								IL_056E:
								num6 = 5;
								continue;
								goto IL_056E;
							}
							IL_05D4:
							goto IL_0255;
						}
						finally
						{
							Dictionary<string, LinkedList<string>>.KeyCollection.Enumerator enumerator2;
							((IDisposable)enumerator2).Dispose();
						}
						goto IL_05E7;
						IL_0255:
						A_3.WriteAttributeString(sprᯟ.ᜂ.ᜈ, text9);
						string text8 = null;
						num6 = 78;
						continue;
					}
					case 73:
						if (!A_0.HasMergedCells)
						{
							num6 = 52;
							continue;
						}
						goto IL_0742;
					case 74:
					{
						if (A_2.TextMode == HTMLOptions.GetText.NumberText)
						{
							num6 = 41;
							continue;
						}
						IXLSRange ixlsrange;
						string text4 = ixlsrange.Value;
						num6 = 13;
						continue;
					}
					case 75:
						goto IL_0CFF;
					case 76:
					{
						string text4;
						A_3.WriteString(text4);
						num6 = 58;
						continue;
					}
					case 77:
					{
						int num10;
						int num11;
						if (num11 == num10 + 1)
						{
							num6 = 20;
							continue;
						}
						goto IL_05E7;
					}
					case 78:
					{
						if (A_2.TextMode == HTMLOptions.GetText.NumberText)
						{
							num6 = 68;
							continue;
						}
						IXLSRange ixlsrange;
						string text8 = ixlsrange.Value;
						num6 = 36;
						continue;
					}
					}
					break;
					IL_0201:
					num6 = 44;
					continue;
					IL_02A2:
					A_3.WriteEndElement();
					num6 = 38;
					continue;
					IL_02BA:
					A_3.WriteEndElement();
					num6 = 53;
					continue;
					IL_0365:
					num6 = 32;
					continue;
					IL_05E7:
					text3 = "";
					enumerator = this.ᜄ.Keys.GetEnumerator();
					num6 = 5;
					continue;
					IL_06F8:
					num6 = 37;
					continue;
					IL_0742:
					num6 = 49;
					continue;
					IL_080E:
					num6 = 8;
					continue;
					IL_0858:
					num6 = 47;
					continue;
					IL_088C:
					num2++;
					text6 = RecordTableEnumerator.b("䨽㈿㝁⅃", num);
					num6 = 59;
					continue;
					IL_0990:
					num6 = 15;
					continue;
					IL_09B8:
					num12++;
					num6 = 21;
					continue;
					IL_09CF:
					num6 = 26;
					continue;
					IL_09F4:
					num6 = 64;
					continue;
					IL_0A34:
					A_3.WriteStartElement(sprᯟ.ᜃ.ᜈ);
					A_3.WriteAttributeString(sprᯟ.ᜂ.ᝉ, RecordTableEnumerator.b("\u0e3d", num));
					list3 = new List<int>();
					num19 = 1;
					num6 = 24;
					continue;
					IL_0B52:
					num6 = 12;
					continue;
					IL_0B80:
					num6 = 51;
					continue;
					IL_0CFF:
					num6 = 7;
					continue;
					IL_0D69:
					num6 = 40;
				}
			}
			IL_0D1F:
			A_3.WriteEndElement();
			return;
		}
	}

	// Token: 0x06004B6A RID: 19306 RVA: 0x002E232C File Offset: 0x002E132C
	private void ᜀ(string A_0, IXLSRange A_1, int A_2, List<int> A_3, int A_4, XlsWorksheet A_5, HTMLOptions A_6)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num6;
			string text2;
			string text3;
			for (;;)
			{
				IL_00AB:
				int num2 = 0;
				int num3 = A_4;
				int num4 = 16;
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
						Font font;
						SizeF sizeF;
						int num5;
						string text;
						double num7;
						switch (num4)
						{
						case 0:
							goto IL_02D6;
						case 1:
							sizeF = this.ᜉ.ᜀ(A_1.NumberText, font);
							num4 = 0;
							continue;
						case 2:
							num4 = 12;
							continue;
						case 3:
							if (num5 > num2)
							{
								num4 = 2;
								continue;
							}
							goto IL_0343;
						case 4:
							text = A_1.NumberText.Substring(0, A_1.NumberText.Length - num6);
							num4 = 10;
							continue;
						case 5:
							goto IL_02A4;
						case 6:
						{
							double num8;
							if (num7 <= num8)
							{
								num4 = 15;
								continue;
							}
							num6++;
							num4 = 13;
							continue;
						}
						case 7:
							goto IL_037D;
						case 8:
							goto IL_0244;
						case 9:
							goto IL_0129;
						case 10:
							goto IL_0129;
						case 11:
							if (A_6.TextMode == HTMLOptions.GetText.NumberText)
							{
								if (true)
								{
								}
								num4 = 1;
								continue;
							}
							sizeF = this.ᜉ.ᜀ(A_1.Value, font);
							num4 = 20;
							continue;
						case 12:
						{
							if (A_4 == A_5.AllocatedRange.LastColumn)
							{
								num4 = 5;
								continue;
							}
							A_0.ToCharArray();
							text = "";
							double num8 = double.Parse(num2.ToString());
							text2 = null;
							num4 = 26;
							continue;
						}
						case 13:
							goto IL_0244;
						case 14:
							if (num3 > A_4 + A_2)
							{
								num4 = 25;
								continue;
							}
							num2 += int.Parse(A_3[num3 - 1].ToString());
							num3++;
							num4 = 23;
							continue;
						case 15:
							text3 = text;
							num4 = 19;
							continue;
						case 16:
							goto IL_031C;
						case 17:
							goto IL_037D;
						case 18:
							text2 = A_1.NumberText;
							num4 = 17;
							continue;
						case 19:
							goto IL_023F;
						case 20:
							goto IL_02D6;
						case 21:
							goto IL_026A;
						case 22:
							if (num6 >= text2.Length)
							{
								num4 = 21;
								continue;
							}
							num4 = 24;
							continue;
						case 23:
							goto IL_031C;
						case 24:
							if (A_6.TextMode == HTMLOptions.GetText.NumberText)
							{
								num4 = 4;
								continue;
							}
							text = A_1.Value.Substring(0, A_1.Value.Length - num6);
							num4 = 9;
							continue;
						case 25:
						{
							IFont font2 = A_1.Style.Font;
							font = font2.GenerateNativeFont();
							goto IL_0186;
						}
						case 26:
							if (A_6.TextMode == HTMLOptions.GetText.NumberText)
							{
								num4 = 18;
								continue;
							}
							text2 = A_1.Value;
							num4 = 7;
							continue;
						}
						goto IL_00AB;
						IL_0129:
						num7 = double.Parse(this.ᜉ.ᜀ(text, font).Width.ToString());
						num4 = 6;
						continue;
						IL_0244:
						num4 = 22;
						continue;
						IL_02D6:
						string text4 = sizeF.Width.ToString();
						num7 = double.Parse(text4);
						num5 = Convert.ToInt32(num7);
						num4 = 3;
						continue;
						IL_031C:
						num4 = 14;
						continue;
						IL_037D:
						text3 = "";
						num6 = 0;
						num4 = 8;
						continue;
					}
					}
					IL_0186:
					num4 = 11;
				}
			}
			IL_023F:
			IL_026A:
			goto IL_03E0;
			IL_02A4:
			IL_0343:
			this.ᜂ().WriteString(A_0);
			return;
			IL_03E0:
			int num9 = text2.Length - num6;
			string text5 = text2.Substring(num9, num6);
			this.ᜂ().WriteString(text3);
			this.ᜂ().WriteStartElement(sprᯟ.ᜃ.ᜎ);
			this.ᜂ().WriteAttributeString(sprᯟ.ᜃ.ᜃ, RecordTableEnumerator.b("强吼䰾ㅀ⽂⑄㹆獈╊≌ⅎ㑐", num));
			this.ᜂ().WriteString(text5);
			this.ᜂ().WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06004B6B RID: 19307 RVA: 0x002E2788 File Offset: 0x002E1788
	private int ᜀ(IXLSRange A_0, XmlTextWriter A_1, List<int> A_2, int A_3, string A_4, XlsWorksheet A_5, HTMLOptions A_6)
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				IFont font = A_0.Style.Font;
				Font font2 = font.GenerateNativeFont();
				num = 0;
				string text = null;
				int num2 = 23;
				for (;;)
				{
					int num3;
					int num4;
					SizeF sizeF;
					int num5;
					int num6;
					switch (num2)
					{
					case 0:
						goto IL_0280;
					case 1:
						num3 += int.Parse(A_2[num4].ToString());
						num++;
						num2 = 27;
						continue;
					case 2:
						goto IL_02EF;
					case 3:
						if (text != "")
						{
							num2 = 15;
							continue;
						}
						goto IL_01AA;
					case 4:
						sizeF = this.ᜉ.ᜀ(A_0.NumberText, font2);
						num2 = 0;
						continue;
					case 5:
						A_1.WriteAttributeString(sprᯟ.ᜂ.ᜤ, num.ToString());
						num2 = 18;
						continue;
					case 6:
						if (num5 >= num3)
						{
							num2 = 7;
							continue;
						}
						goto IL_01AA;
					case 7:
					{
						string text2 = this.ᜀ(num6);
						num6++;
						string text3 = A_4 + text2;
						A_0 = A_5.AllocatedRange[text3];
						string text4 = null;
						num2 = 14;
						continue;
					}
					case 8:
						goto IL_0135;
					case 9:
						if (num4 >= A_2.Count)
						{
							num2 = 22;
							continue;
						}
						num2 = 6;
						continue;
					case 10:
						num2 = 16;
						continue;
					case 11:
						if (true)
						{
						}
						goto IL_0175;
					case 12:
						goto IL_0175;
					case 13:
						goto IL_0135;
					case 14:
					{
						if (A_6.TextMode == HTMLOptions.GetText.NumberText)
						{
							num2 = 19;
							continue;
						}
						string text4 = A_0.Value;
						num2 = 11;
						continue;
					}
					case 15:
						num2 = 17;
						continue;
					case 16:
					{
						string text4;
						if (text4 == "")
						{
							num2 = 1;
							continue;
						}
						goto IL_0246;
					}
					case 17:
						if (A_6.TextMode == HTMLOptions.GetText.NumberText)
						{
							num2 = 4;
							continue;
						}
						sizeF = this.ᜉ.ᜀ(A_0.Value, font2);
						num2 = 24;
						continue;
					case 18:
						return num;
					case 19:
					{
						string text4 = A_0.NumberText;
						num2 = 12;
						continue;
					}
					case 20:
						goto IL_02EF;
					case 21:
					{
						string text4;
						if (!(text4 != ""))
						{
							num2 = 10;
							continue;
						}
						goto IL_01AA;
					}
					case 22:
						goto IL_01AA;
					case 23:
						goto IL_00AB;
					case 24:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AB;
						default:
							if (false)
							{
							}
							goto IL_0280;
						}
						break;
					case 25:
						if (num > 0)
						{
							num2 = 5;
							continue;
						}
						return num;
					case 26:
						text = A_0.NumberText;
						num2 = 20;
						continue;
					case 27:
						goto IL_0246;
					}
					break;
					IL_00AB:
					if (A_6.TextMode == HTMLOptions.GetText.NumberText)
					{
						num2 = 26;
						continue;
					}
					text = A_0.Value;
					num2 = 2;
					continue;
					IL_0135:
					num2 = 9;
					continue;
					IL_0175:
					num2 = 21;
					continue;
					IL_01AA:
					num2 = 25;
					continue;
					IL_0246:
					num4++;
					num2 = 13;
					continue;
					IL_0280:
					num5 = Convert.ToInt32(double.Parse(sizeF.Width.ToString()));
					int num7 = A_3 - 1;
					num6 = A_3 + 1;
					num3 = int.Parse(A_2[num7].ToString());
					num = 0;
					num4 = num7 + 1;
					num2 = 8;
					continue;
					IL_02EF:
					num2 = 3;
				}
			}
			return num;
		}
		}
	}

	// Token: 0x06004B6C RID: 19308 RVA: 0x002E2B6C File Offset: 0x002E1B6C
	private void ᜀ(XlsWorksheetBase A_0, XmlTextWriter A_1, string A_2, HTMLOptions A_3)
	{
		int num = 17;
		switch (0)
		{
		default:
			for (;;)
			{
				for (;;)
				{
					IPictures pictures = A_0.Pictures;
					string name = new DirectoryInfo(A_2).Name;
					int num2 = 0;
					if (true)
					{
					}
					int num3 = 8;
					for (;;)
					{
						Image picture;
						string text3;
						string text6;
						switch (num3)
						{
						case 0:
						{
							if (num2 >= pictures.Count)
							{
								num3 = 7;
								continue;
							}
							IPictureShape pictureShape = pictures[num2];
							picture = pictureShape.Picture;
							ImageFormat rawFormat = picture.RawFormat;
							this.ᜀ(picture, rawFormat);
							int left = pictureShape.Left;
							int top = pictureShape.Top;
							int height = pictureShape.Height;
							int width = pictureShape.Width;
							string text = this.ᜀ(rawFormat);
							string name2 = A_0.Name;
							string text2 = string.Format(RecordTableEnumerator.b("㱆祈㙊捌", num) + text, name2 + num2);
							text3 = Path.Combine(A_2, text2);
							string text4 = string.Format(RecordTableEnumerator.b("㱆祈㙊捌", num) + text, name2 + num2);
							string text5 = RecordTableEnumerator.b("楆⁈㍊", num) + num2;
							A_1.WriteStartElement(sprᯟ.ᜃ.ᜌ);
							A_1.WriteAttributeString(sprᯟ.ᜂ.ᜈ, text5.Substring(1));
							num3 = 9;
							continue;
						}
						case 1:
						{
							string text;
							string name2;
							string text4 = Path.Combine(A_3.ImagePath, string.Format(RecordTableEnumerator.b("㱆祈㙊捌", num) + text, name2 + num2));
							A_1.WriteAttributeString(sprᯟ.ᜂ.\u1717, text4);
							num3 = 6;
							continue;
						}
						case 2:
						{
							IPictureShape pictureShape;
							text6 = pictureShape.AlternativeText;
							goto IL_0259;
						}
						case 3:
							num3 = 2;
							continue;
						case 4:
							goto IL_028B;
						case 5:
						{
							IPictureShape pictureShape;
							if (!string.IsNullOrEmpty(pictureShape.AlternativeText))
							{
								num3 = 3;
								continue;
							}
							num3 = 10;
							continue;
						}
						case 6:
							goto IL_028B;
						case 7:
							goto IL_012F;
						case 8:
							goto IL_010B;
						case 9:
						{
							if (this.ᜈ == sprᯟ.ConversionMode.Worksheet)
							{
								num3 = 1;
								continue;
							}
							string text4;
							A_1.WriteAttributeString(sprᯟ.ᜂ.\u1717, text4);
							num3 = 4;
							continue;
						}
						case 10:
							text6 = RecordTableEnumerator.b("ๆ⑈⩊⩌⩎", num);
							goto IL_0259;
						case 11:
							goto IL_010B;
						}
						break;
						IL_010B:
						num3 = 0;
						continue;
						IL_0259:
						string text7 = text6;
						A_1.WriteAttributeString(sprᯟ.ᜂ.\u1718, text7);
						A_1.WriteEndElement();
						picture.Save(text3);
						num2++;
						num3 = 11;
						continue;
						IL_028B:
						num3 = 5;
					}
				}
				IL_012F:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0145;
				}
			}
			IL_0145:
			if (false)
			{
			}
			return;
		}
	}

	// Token: 0x06004B6D RID: 19309 RVA: 0x002E2E4C File Offset: 0x002E1E4C
	private void ᜀ(Image A_0, ImageFormat A_1)
	{
		MemoryStream memoryStream = new MemoryStream();
		try
		{
			A_0.Save(memoryStream, A_1);
			byte[] array = memoryStream.ToArray();
			Convert.ToBase64String(array);
		}
		finally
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
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						((IDisposable)memoryStream).Dispose();
						if (true)
						{
						}
						num = 2;
						continue;
					case 2:
						goto IL_007B;
					}
					if (memoryStream == null)
					{
						break;
					}
					num = 0;
				}
				break;
			}
			}
			IL_007B:;
		}
	}

	// Token: 0x06004B6E RID: 19310 RVA: 0x002E2EF4 File Offset: 0x002E1EF4
	private string ᜀ(ImageFormat A_0)
	{
		int num = 0;
		int num2 = 4;
		for (;;)
		{
			string text;
			switch (num2)
			{
			case 0:
				text = RecordTableEnumerator.b("吵唷䨹", num);
				num2 = 9;
				continue;
			case 1:
				return text;
			case 2:
				text = RecordTableEnumerator.b("匵唷尹", num);
				num2 = 1;
				continue;
			case 3:
				if (A_0.Equals(ImageFormat.Emf))
				{
					num2 = 2;
					continue;
				}
				num2 = 17;
				continue;
			case 5:
				text = RecordTableEnumerator.b("尵䠷弹嬻", num);
				num2 = 11;
				continue;
			case 6:
				return text;
			case 7:
				if (A_0.Equals(ImageFormat.Jpeg))
				{
					num2 = 5;
					continue;
				}
				num2 = 10;
				continue;
			case 8:
				text = RecordTableEnumerator.b("儵儷尹", num);
				num2 = 15;
				continue;
			case 9:
				return text;
			case 10:
				if (A_0.Equals(ImageFormat.Png))
				{
					num2 = 16;
					continue;
				}
				num2 = 3;
				continue;
			case 11:
				return text;
			case 12:
				if (A_0.Equals(ImageFormat.Bmp))
				{
					num2 = 0;
					continue;
				}
				num2 = 7;
				continue;
			case 13:
				return text;
			case 14:
				goto IL_0093;
			case 15:
				return text;
			case 16:
				text = RecordTableEnumerator.b("䘵嘷崹", num);
				num2 = 6;
				continue;
			case 17:
				if (A_0.Equals(ImageFormat.Gif))
				{
					num2 = 8;
					continue;
				}
				text = RecordTableEnumerator.b("䘵嘷崹", num);
				num2 = 13;
				continue;
			}
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return text;
			default:
				if (false)
				{
				}
				if (A_0 == null)
				{
					num2 = 14;
				}
				else
				{
					num2 = 12;
				}
				break;
			}
		}
		IL_0093:
		throw new ArgumentNullException(RecordTableEnumerator.b("倵圷䠹儻弽㐿", num));
	}

	// Token: 0x06004B6F RID: 19311 RVA: 0x002E3140 File Offset: 0x002E2140
	private string ᜀ(int A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0081:
			num = 0;
			break;
		default:
			if (false)
			{
			}
			goto IL_003A;
		}
		string text;
		for (;;)
		{
			IL_0028:
			switch (num)
			{
			case 0:
				return text;
			case 1:
				if (true)
				{
				}
				if (A_0 < 0)
				{
					goto IL_0081;
				}
				goto IL_004F;
			case 2:
				goto IL_004F;
			}
			goto IL_003A;
			IL_004F:
			int num2 = A_0 % 26;
			A_0 = A_0 / 26 - 1;
			text = (char)(65 + num2) + text;
			num = 1;
		}
		return text;
		IL_003A:
		A_0--;
		text = string.Empty;
		num = 2;
		goto IL_0028;
	}

	// Token: 0x06004B70 RID: 19312 RVA: 0x002E31DC File Offset: 0x002E21DC
	private void ᜀ(XlsWorkbook A_0, string A_1, HTMLOptions A_2)
	{
		int num = 19;
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0040:
				int num2;
				int count;
				int num3;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_020D:
					num2 = 2;
					break;
				default:
				{
					if (false)
					{
					}
					string name = new DirectoryInfo(A_1).Name;
					count = A_0.Worksheets.Count;
					num3 = 0;
					num2 = 7;
					break;
				}
				}
				string text;
				FileStream fileStream;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (File.Exists(text))
						{
							num2 = 4;
							continue;
						}
						goto IL_0205;
					case 1:
						goto IL_016B;
					case 2:
						if (true)
						{
						}
						try
						{
							XlsWorksheet xlsWorksheet = (XlsWorksheet)A_0.Worksheets[num3];
							this.ᜃ = new XmlTextWriter(fileStream, Encoding.UTF8);
							this.ᜃ.Formatting = Formatting.Indented;
							this.ᜄ = new Dictionary<string, LinkedList<string>>();
							this.ᜆ = new List<spr\u25A6.ᜀ>();
							this.ᜁ();
							this.ᜀ(xlsWorksheet, A_2, this.ᜃ);
							this.ᜂ().WriteStartElement(sprᯟ.ᜃ.ᜄ);
							this.ᜀ(xlsWorksheet, A_1, A_2, this.ᜃ);
							this.ᜂ().WriteEndElement();
							this.ᜀ();
							fileStream.Close();
							goto IL_01F0;
						}
						finally
						{
							num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 1:
									goto IL_0156;
								case 2:
									((IDisposable)fileStream).Dispose();
									num2 = 1;
									continue;
								}
								if (fileStream == null)
								{
									break;
								}
								num2 = 2;
							}
							IL_0156:;
						}
						goto IL_0159;
						IL_01F0:
						num3++;
						num2 = 3;
						continue;
					case 3:
						goto IL_0170;
					case 4:
						goto IL_0159;
					case 5:
						return;
					case 6:
						if (num3 >= count)
						{
							num2 = 5;
							continue;
						}
						text = string.Format(RecordTableEnumerator.b("㉈筊が慎㥐❒㡔㭖", num), A_0.Worksheets[num3].Name);
						text = Path.Combine(A_1, text);
						num2 = 0;
						continue;
					case 7:
						goto IL_0170;
					}
					goto IL_0040;
					IL_0159:
					File.Delete(text);
					num2 = 1;
					continue;
					IL_0170:
					num2 = 6;
				}
				IL_0205:
				fileStream = new FileStream(text, FileMode.CreateNew);
				goto IL_020D;
				IL_016B:
				goto IL_0205;
			}
			return;
		}
	}

	// Token: 0x06004B71 RID: 19313 RVA: 0x002E3420 File Offset: 0x002E2420
	public void ᜃ()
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
		this.ᜄ.Clear();
		this.ᜃ.Close();
	}

	// Token: 0x0400220A RID: 8714
	private const string ᜀ = "pt";

	// Token: 0x0400220B RID: 8715
	private const string ᜁ = "px";

	// Token: 0x0400220C RID: 8716
	private const string ᜂ = "em";

	// Token: 0x0400220D RID: 8717
	private XmlTextWriter ᜃ;

	// Token: 0x0400220E RID: 8718
	private Dictionary<string, LinkedList<string>> ᜄ;

	// Token: 0x0400220F RID: 8719
	private StringBuilder ᜅ = new StringBuilder();

	// Token: 0x04002210 RID: 8720
	private List<spr\u25A6.ᜀ> ᜆ;

	// Token: 0x04002211 RID: 8721
	private string ᜇ;

	// Token: 0x04002212 RID: 8722
	private sprᯟ.ConversionMode ᜈ;

	// Token: 0x04002213 RID: 8723
	private sprᯟ.ᜁ ᜉ;

	// Token: 0x020004CA RID: 1226
	private enum ConversionMode
	{
		// Token: 0x04002215 RID: 8725
		Workbook,
		// Token: 0x04002216 RID: 8726
		Worksheet
	}

	// Token: 0x020004CB RID: 1227
	private class ᜁ
	{
		// Token: 0x06004B72 RID: 19314 RVA: 0x002E3474 File Offset: 0x002E2474
		internal Graphics ᜀ()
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

		// Token: 0x06004B73 RID: 19315 RVA: 0x002E34B8 File Offset: 0x002E24B8
		public ᜁ()
		{
			this.ᜁ();
		}

		// Token: 0x06004B74 RID: 19316 RVA: 0x002E34D4 File Offset: 0x002E24D4
		public void ᜁ()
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
			Bitmap bitmap = new Bitmap(1, 1);
			this.ᜀ = Graphics.FromImage(bitmap);
		}

		// Token: 0x06004B75 RID: 19317 RVA: 0x002E3524 File Offset: 0x002E2524
		public SizeF ᜀ(string A_0, Font A_1)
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
			return this.ᜀ().MeasureString(A_0, A_1, new SizeF(float.MaxValue, float.MaxValue), StringFormat.GenericTypographic);
		}

		// Token: 0x04002217 RID: 8727
		private Graphics ᜀ;
	}

	// Token: 0x020004CC RID: 1228
	private class ᜃ
	{
		// Token: 0x06004B77 RID: 19319 RVA: 0x002E3594 File Offset: 0x002E2594
		// Note: this type is marked as 'beforefieldinit'.
		static ᜃ()
		{
			int num = 3;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			sprᯟ.ᜃ.ᜀ = RecordTableEnumerator.b("儸伺值匾", num);
			sprᯟ.ᜃ.ᜁ = RecordTableEnumerator.b("儸帺尼嬾", num);
			sprᯟ.ᜃ.ᜂ = RecordTableEnumerator.b("䴸刺䤼匾⑀", num);
			sprᯟ.ᜃ.ᜃ = RecordTableEnumerator.b("䨸伺䐼匾⑀", num);
			sprᯟ.ᜃ.ᜄ = RecordTableEnumerator.b("嬸吺夼䘾", num);
			sprᯟ.ᜃ.ᜅ = RecordTableEnumerator.b("堸", num);
			sprᯟ.ᜃ.ᜆ = RecordTableEnumerator.b("椸", num);
			sprᯟ.ᜃ.ᜇ = RecordTableEnumerator.b("弸吺匼䬾", num);
			sprᯟ.ᜃ.ᜈ = RecordTableEnumerator.b("䴸娺弼匾⑀", num);
			sprᯟ.ᜃ.ᜉ = RecordTableEnumerator.b("䴸强", num);
			sprᯟ.ᜃ.ᜊ = RecordTableEnumerator.b("䴸䤺", num);
			sprᯟ.ᜃ.ᜋ = RecordTableEnumerator.b("䴸区", num);
			sprᯟ.ᜃ.ᜌ = RecordTableEnumerator.b("倸嘺娼", num);
			sprᯟ.ᜃ.ᜍ = RecordTableEnumerator.b("稸吺儼", num);
			sprᯟ.ᜃ.ᜎ = RecordTableEnumerator.b("䨸䬺尼儾", num);
			sprᯟ.ᜃ.ᜏ = RecordTableEnumerator.b("䨸堺似嘾ㅀ㝂", num);
			sprᯟ.ᜃ.ᜐ = RecordTableEnumerator.b("倸崺似帾ⱀ♂", num);
			sprᯟ.ᜃ.ᜑ = RecordTableEnumerator.b("倸唺䴼䨾㕀", num);
			sprᯟ.ᜃ.\u1712 = RecordTableEnumerator.b("弸䤺尼刾⑀あ⁄㍆", num);
			sprᯟ.ᜃ.\u1713 = RecordTableEnumerator.b("弸䤺尼刾⑀", num);
			sprᯟ.ᜃ.\u1714 = RecordTableEnumerator.b("圸吺嬼䴾\u2040⹂⁄㑆", num);
		}

		// Token: 0x04002218 RID: 8728
		public static string ᜀ;

		// Token: 0x04002219 RID: 8729
		public static string ᜁ;

		// Token: 0x0400221A RID: 8730
		public static string ᜂ;

		// Token: 0x0400221B RID: 8731
		public static string ᜃ;

		// Token: 0x0400221C RID: 8732
		public static string ᜄ;

		// Token: 0x0400221D RID: 8733
		public static string ᜅ;

		// Token: 0x0400221E RID: 8734
		public static string ᜆ;

		// Token: 0x0400221F RID: 8735
		public static string ᜇ;

		// Token: 0x04002220 RID: 8736
		public static string ᜈ;

		// Token: 0x04002221 RID: 8737
		public static string ᜉ;

		// Token: 0x04002222 RID: 8738
		public static string ᜊ;

		// Token: 0x04002223 RID: 8739
		public static string ᜋ;

		// Token: 0x04002224 RID: 8740
		public static string ᜌ;

		// Token: 0x04002225 RID: 8741
		public static string ᜍ;

		// Token: 0x04002226 RID: 8742
		public static string ᜎ;

		// Token: 0x04002227 RID: 8743
		public static string ᜏ;

		// Token: 0x04002228 RID: 8744
		public static string ᜐ;

		// Token: 0x04002229 RID: 8745
		public static string ᜑ;

		// Token: 0x0400222A RID: 8746
		public static string \u1712;

		// Token: 0x0400222B RID: 8747
		public static string \u1713;

		// Token: 0x0400222C RID: 8748
		public static string \u1714;
	}

	// Token: 0x020004CD RID: 1229
	private class ᜂ
	{
		// Token: 0x06004B79 RID: 19321 RVA: 0x002E377C File Offset: 0x002E277C
		// Note: this type is marked as 'beforefieldinit'.
		static ᜂ()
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
			sprᯟ.ᜂ.ᜀ = RecordTableEnumerator.b("圵吷匹嬻倽", num);
			sprᯟ.ᜂ.ᜁ = RecordTableEnumerator.b("張䰷嬹倻圽⌿", num);
			sprᯟ.ᜂ.ᜂ = RecordTableEnumerator.b("吵圷嘹堻", num);
			sprᯟ.ᜂ.ᜃ = RecordTableEnumerator.b("刵圷伹帻刽┿", num);
			sprᯟ.ᜂ.ᜄ = RecordTableEnumerator.b("䌵嘷帹夻䰽ⰿ⭁⩃⍅", num);
			sprᯟ.ᜂ.ᜅ = RecordTableEnumerator.b("吵夷夹圻夽㈿ⵁㅃ⡅ⱇ杉⽋⅍㱏㵑♓", num);
			sprᯟ.ᜂ.ᜆ = RecordTableEnumerator.b("吵強礹医刽⼿ぁ", num);
			sprᯟ.ᜂ.ᜇ = RecordTableEnumerator.b("吵圷䠹堻嬽㈿潁❃⥅⑇╉㹋", num);
			sprᯟ.ᜂ.ᜈ = RecordTableEnumerator.b("唵吷嬹伻䴽", num);
			sprᯟ.ᜂ.ᜉ = RecordTableEnumerator.b("吵圷䠹堻嬽㈿", num);
			sprᯟ.ᜂ.ᜊ = RecordTableEnumerator.b("唵圷嘹医䰽", num);
			sprᯟ.ᜂ.ᜋ = RecordTableEnumerator.b("倵圷吹䠻ጽ⸿⍁⥃⍅", num);
			sprᯟ.ᜂ.ᜌ = RecordTableEnumerator.b("倵圷吹䠻ጽ㌿㙁㵃⩅ⵇ", num);
			sprᯟ.ᜂ.ᜍ = RecordTableEnumerator.b("倵圷吹䠻ጽ㌿⭁㹃⍅", num);
			sprᯟ.ᜂ.ᜎ = RecordTableEnumerator.b("䔵䰷䠹唻唽┿潁ぃ⹅㩇╉㥋⥍㡏", num);
			sprᯟ.ᜂ.ᜏ = RecordTableEnumerator.b("䈵崷䈹䠻ጽℿ⹁ⵃⅅ♇", num);
			sprᯟ.ᜂ.ᜐ = RecordTableEnumerator.b("娵崷尹䠻", num);
			sprᯟ.ᜂ.ᜑ = RecordTableEnumerator.b("䐵儷崹吻䨽", num);
			sprᯟ.ᜂ.\u1712 = RecordTableEnumerator.b("唵崷吹䠻嬽㈿", num);
			sprᯟ.ᜂ.\u1713 = RecordTableEnumerator.b("嬵夷䠹嬻圽⸿潁⡃⍅⹇㹉", num);
			sprᯟ.ᜂ.\u1714 = RecordTableEnumerator.b("嬵夷䠹嬻圽⸿潁ぃ⥅㡇", num);
			sprᯟ.ᜂ.\u1715 = RecordTableEnumerator.b("䘵圷䤹唻䨽⤿ⵁ⩃", num);
			sprᯟ.ᜂ.\u1716 = RecordTableEnumerator.b("圵娷䤹医刽㔿㙁⅃", num);
			sprᯟ.ᜂ.\u1717 = RecordTableEnumerator.b("䔵䨷夹", num);
			sprᯟ.ᜂ.\u1718 = RecordTableEnumerator.b("圵吷丹", num);
			sprᯟ.ᜂ.\u1719 = RecordTableEnumerator.b("吵圷䠹堻嬽㈿潁ぃ⥅㡇", num);
			sprᯟ.ᜂ.\u171A = RecordTableEnumerator.b("吵圷䠹堻嬽㈿潁♃⥅㱇㹉⍋⍍", num);
			sprᯟ.ᜂ.\u171B = RecordTableEnumerator.b("吵圷䠹堻嬽㈿潁⡃⍅⹇㹉", num);
			sprᯟ.ᜂ.\u171C = RecordTableEnumerator.b("吵圷䠹堻嬽㈿潁㙃⽅⽇≉㡋", num);
			sprᯟ.ᜂ.\u171D = RecordTableEnumerator.b("吵圷䠹堻嬽㈿潁ぃ⥅㡇杉⽋⅍㱏㵑♓", num);
			sprᯟ.ᜂ.\u171E = RecordTableEnumerator.b("吵圷䠹堻嬽㈿潁♃⥅㱇㹉⍋⍍絏ㅑ㭓㩕㝗⡙", num);
			sprᯟ.ᜂ.ᜟ = RecordTableEnumerator.b("吵圷䠹堻嬽㈿潁⡃⍅⹇㹉態ⵍ㽏㹑㭓\u2455", num);
			sprᯟ.ᜂ.ᜠ = RecordTableEnumerator.b("吵圷䠹堻嬽㈿潁㙃⽅⽇≉㡋捍㍏㵑㡓㥕⩗", num);
			sprᯟ.ᜂ.ᜡ = RecordTableEnumerator.b("䐵強堹", num);
			sprᯟ.ᜂ.ᜢ = RecordTableEnumerator.b("䔵圷嘹唻娽", num);
			sprᯟ.ᜂ.ᜣ = RecordTableEnumerator.b("搵眷洹漻渽Ŀ\u0c41", num);
			sprᯟ.ᜂ.ᜤ = RecordTableEnumerator.b("电眷瘹漻渽Ŀ\u0c41", num);
			sprᯟ.ᜂ.ᜥ = RecordTableEnumerator.b("倵圷吹䠻ጽ㜿❁ⵃⅅ⁇㹉", num);
			sprᯟ.ᜂ.ᜦ = RecordTableEnumerator.b("吵圷䠹堻嬽㈿潁ぃ⥅㡇杉㭋❍㑏♑㱓", num);
			sprᯟ.ᜂ.ᜧ = RecordTableEnumerator.b("吵圷䠹堻嬽㈿潁♃⥅㱇㹉⍋⍍絏║㵓㉕ⱗ㉙", num);
			sprᯟ.ᜂ.ᜨ = RecordTableEnumerator.b("吵圷䠹堻嬽㈿潁⡃⍅⹇㹉態㥍㥏㙑⁓㹕", num);
			sprᯟ.ᜂ.ᜩ = RecordTableEnumerator.b("吵圷䠹堻嬽㈿潁㙃⽅⽇≉㡋捍❏㭑こ≕し", num);
			sprᯟ.ᜂ.ᜪ = RecordTableEnumerator.b("刵夷䤹吻嬽\u243f", num);
			sprᯟ.ᜂ.ᜫ = RecordTableEnumerator.b("刵圷丹䠻嬽\u243f", num);
			sprᯟ.ᜂ.ᜬ = RecordTableEnumerator.b("倵圷吹䠻ጽ☿⍁⥃⽅⑇㍉", num);
			sprᯟ.ᜂ.ᜭ = RecordTableEnumerator.b("䌵嘷帹夻䰽ⰿ⭁⩃⍅", num);
			sprᯟ.ᜂ.ᜮ = RecordTableEnumerator.b("䈵崷䈹䠻ጽ\u243f❁❃⥅㩇⭉㡋❍㽏㱑", num);
			sprᯟ.ᜂ.ᜯ = RecordTableEnumerator.b("䀵崷䠹䠻圽⌿⍁⡃歅⥇♉╋⥍㹏", num);
			sprᯟ.ᜂ.ᜰ = RecordTableEnumerator.b("䈵圷䨹", num);
			sprᯟ.ᜂ.ᜱ = RecordTableEnumerator.b("吵圷丹䠻儽ⴿ", num);
			sprᯟ.ᜂ.\u1732 = RecordTableEnumerator.b("刵儷䤹䠻䰽⤿⁁ㅃ㉅ⵇ⹉", num);
			sprᯟ.ᜂ.\u1733 = RecordTableEnumerator.b("尵䴷䤹䠻圽☿㭁", num);
			sprᯟ.ᜂ.\u1734 = RecordTableEnumerator.b("儵崷吹夻䰽ℿ⹁", num);
			sprᯟ.ᜂ.\u1735 = RecordTableEnumerator.b("張尷", num);
			sprᯟ.ᜂ.\u1736 = RecordTableEnumerator.b("䈵䄷䨹夻", num);
			sprᯟ.ᜂ.\u1737 = RecordTableEnumerator.b("䀵夷嘹䤻嬽", num);
			sprᯟ.ᜂ.\u1738 = RecordTableEnumerator.b("帵崷匹嬻嘽㐿", num);
			sprᯟ.ᜂ.\u1739 = RecordTableEnumerator.b("䄵儷帹䠻嘽", num);
			sprᯟ.ᜂ.\u173A = RecordTableEnumerator.b("䔵嬷䠹医刽ⰿ⁁╃㑅", num);
			sprᯟ.ᜂ.\u173B = RecordTableEnumerator.b("䐵圷䴹伻", num);
			sprᯟ.ᜂ.\u173C = RecordTableEnumerator.b("倵䨷嬹儻嬽∿ⵁ㙃≅ⵇ㡉", num);
			sprᯟ.ᜂ.\u173D = RecordTableEnumerator.b("堵夷圹夻", num);
			sprᯟ.ᜂ.\u173E = RecordTableEnumerator.b("䔵嬷䠹医刽ⰿ⭁⩃ⅅ", num);
			sprᯟ.ᜂ.\u173F = RecordTableEnumerator.b("堵圷吹夻", num);
			sprᯟ.ᜂ.ᝀ = RecordTableEnumerator.b("圵吷匹刻唽", num);
			sprᯟ.ᜂ.ᝁ = RecordTableEnumerator.b("䀵吷匹刻唽", num);
			sprᯟ.ᜂ.ᝂ = RecordTableEnumerator.b("娵儷吹圻", num);
			sprᯟ.ᜂ.ᝃ = RecordTableEnumerator.b("䈵夷䠹嬻嬽㐿", num);
			sprᯟ.ᜂ.ᝄ = RecordTableEnumerator.b("帵䨷弹娻", num);
			sprᯟ.ᜂ.ᝅ = RecordTableEnumerator.b("圵ȷ刹医䠽┿ぁ", num);
			sprᯟ.ᜂ.ᝆ = RecordTableEnumerator.b("吵圷䠹堻嬽㈿潁❃⥅⑇♉ⵋ㹍⍏㝑", num);
			sprᯟ.ᜂ.ᝇ = RecordTableEnumerator.b("吵圷䠹堻嬽㈿潁㝃㙅⥇⥉╋⁍㝏", num);
			sprᯟ.ᜂ.ᝈ = RecordTableEnumerator.b("匵唷䨹䠻䜽洿⅁⅃⩅⑇㥉", num);
			sprᯟ.ᜂ.ᝉ = RecordTableEnumerator.b("唵崷嘹倻䴽〿⍁❃⽅♇ⵉ", num);
		}

		// Token: 0x0400222D RID: 8749
		public static string ᜀ;

		// Token: 0x0400222E RID: 8750
		public static string ᜁ;

		// Token: 0x0400222F RID: 8751
		public static string ᜂ;

		// Token: 0x04002230 RID: 8752
		public static string ᜃ;

		// Token: 0x04002231 RID: 8753
		public static string ᜄ;

		// Token: 0x04002232 RID: 8754
		public static string ᜅ;

		// Token: 0x04002233 RID: 8755
		public static string ᜆ;

		// Token: 0x04002234 RID: 8756
		public static string ᜇ;

		// Token: 0x04002235 RID: 8757
		public static string ᜈ;

		// Token: 0x04002236 RID: 8758
		public static string ᜉ;

		// Token: 0x04002237 RID: 8759
		public static string ᜊ;

		// Token: 0x04002238 RID: 8760
		public static string ᜋ;

		// Token: 0x04002239 RID: 8761
		public static string ᜌ;

		// Token: 0x0400223A RID: 8762
		public static string ᜍ;

		// Token: 0x0400223B RID: 8763
		public static string ᜎ;

		// Token: 0x0400223C RID: 8764
		public static string ᜏ;

		// Token: 0x0400223D RID: 8765
		public static string ᜐ;

		// Token: 0x0400223E RID: 8766
		public static string ᜑ;

		// Token: 0x0400223F RID: 8767
		public static string \u1712;

		// Token: 0x04002240 RID: 8768
		public static string \u1713;

		// Token: 0x04002241 RID: 8769
		public static string \u1714;

		// Token: 0x04002242 RID: 8770
		public static string \u1715;

		// Token: 0x04002243 RID: 8771
		public static string \u1716;

		// Token: 0x04002244 RID: 8772
		public static string \u1717;

		// Token: 0x04002245 RID: 8773
		public static string \u1718;

		// Token: 0x04002246 RID: 8774
		public static string \u1719;

		// Token: 0x04002247 RID: 8775
		public static string \u171A;

		// Token: 0x04002248 RID: 8776
		public static string \u171B;

		// Token: 0x04002249 RID: 8777
		public static string \u171C;

		// Token: 0x0400224A RID: 8778
		public static string \u171D;

		// Token: 0x0400224B RID: 8779
		public static string \u171E;

		// Token: 0x0400224C RID: 8780
		public static string ᜟ;

		// Token: 0x0400224D RID: 8781
		public static string ᜠ;

		// Token: 0x0400224E RID: 8782
		public static string ᜡ;

		// Token: 0x0400224F RID: 8783
		public static string ᜢ;

		// Token: 0x04002250 RID: 8784
		public static string ᜣ;

		// Token: 0x04002251 RID: 8785
		public static string ᜤ;

		// Token: 0x04002252 RID: 8786
		public static string ᜥ;

		// Token: 0x04002253 RID: 8787
		public static string ᜦ;

		// Token: 0x04002254 RID: 8788
		public static string ᜧ;

		// Token: 0x04002255 RID: 8789
		public static string ᜨ;

		// Token: 0x04002256 RID: 8790
		public static string ᜩ;

		// Token: 0x04002257 RID: 8791
		public static string ᜪ;

		// Token: 0x04002258 RID: 8792
		public static string ᜫ;

		// Token: 0x04002259 RID: 8793
		public static string ᜬ;

		// Token: 0x0400225A RID: 8794
		public static string ᜭ;

		// Token: 0x0400225B RID: 8795
		public static string ᜮ;

		// Token: 0x0400225C RID: 8796
		public static string ᜯ;

		// Token: 0x0400225D RID: 8797
		public static string ᜰ;

		// Token: 0x0400225E RID: 8798
		public static string ᜱ;

		// Token: 0x0400225F RID: 8799
		public static string \u1732;

		// Token: 0x04002260 RID: 8800
		public static string \u1733;

		// Token: 0x04002261 RID: 8801
		public static string \u1734;

		// Token: 0x04002262 RID: 8802
		public static string \u1735;

		// Token: 0x04002263 RID: 8803
		public static string \u1736;

		// Token: 0x04002264 RID: 8804
		public static string \u1737;

		// Token: 0x04002265 RID: 8805
		public static string \u1738;

		// Token: 0x04002266 RID: 8806
		public static string \u1739;

		// Token: 0x04002267 RID: 8807
		public static string \u173A;

		// Token: 0x04002268 RID: 8808
		public static string \u173B;

		// Token: 0x04002269 RID: 8809
		public static string \u173C;

		// Token: 0x0400226A RID: 8810
		public static string \u173D;

		// Token: 0x0400226B RID: 8811
		public static string \u173E;

		// Token: 0x0400226C RID: 8812
		public static string \u173F;

		// Token: 0x0400226D RID: 8813
		public static string ᝀ;

		// Token: 0x0400226E RID: 8814
		public static string ᝁ;

		// Token: 0x0400226F RID: 8815
		public static string ᝂ;

		// Token: 0x04002270 RID: 8816
		public static string ᝃ;

		// Token: 0x04002271 RID: 8817
		public static string ᝄ;

		// Token: 0x04002272 RID: 8818
		public static string ᝅ;

		// Token: 0x04002273 RID: 8819
		public static string ᝆ;

		// Token: 0x04002274 RID: 8820
		public static string ᝇ;

		// Token: 0x04002275 RID: 8821
		public static string ᝈ;

		// Token: 0x04002276 RID: 8822
		public static string ᝉ;
	}

	// Token: 0x020004CE RID: 1230
	private class ᜀ
	{
		// Token: 0x06004B7B RID: 19323 RVA: 0x002E3D54 File Offset: 0x002E2D54
		// Note: this type is marked as 'beforefieldinit'.
		static ᜀ()
		{
			int num = 8;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			sprᯟ.ᜀ.ᜀ = RecordTableEnumerator.b("䔽", num);
			sprᯟ.ᜀ.ᜁ = RecordTableEnumerator.b("䌽", num);
			sprᯟ.ᜀ.ᜂ = RecordTableEnumerator.b("ሽ", num);
			sprᯟ.ᜀ.ᜃ = RecordTableEnumerator.b("\u103d", num);
			sprᯟ.ᜀ.ᜄ = RecordTableEnumerator.b("н", num);
			sprᯟ.ᜀ.ᜅ = RecordTableEnumerator.b("Խ", num);
			sprᯟ.ᜀ.ᜆ = RecordTableEnumerator.b("ᘽ", num);
			sprᯟ.ᜀ.ᜇ = RecordTableEnumerator.b("\u173d", num);
		}

		// Token: 0x04002277 RID: 8823
		public static string ᜀ;

		// Token: 0x04002278 RID: 8824
		public static string ᜁ;

		// Token: 0x04002279 RID: 8825
		public static string ᜂ;

		// Token: 0x0400227A RID: 8826
		public static string ᜃ;

		// Token: 0x0400227B RID: 8827
		public static string ᜄ;

		// Token: 0x0400227C RID: 8828
		public static string ᜅ;

		// Token: 0x0400227D RID: 8829
		public static string ᜆ;

		// Token: 0x0400227E RID: 8830
		public static string ᜇ;
	}
}
