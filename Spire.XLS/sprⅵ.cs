using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Resources;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlSerialization;

// Token: 0x02000239 RID: 569
internal abstract class spr\u2175
{
	// Token: 0x0600227A RID: 8826
	public abstract void ᜀ(XmlWriter A_0, XlsShape A_1, sprᡟ A_2, RelationsCollection A_3);

	// Token: 0x0600227B RID: 8827
	public abstract void ᜀ(XmlWriter A_0, Type A_1);

	// Token: 0x0600227C RID: 8828 RVA: 0x00133700 File Offset: 0x00132700
	protected static string ᜀ(XlsShape A_0)
	{
		int num = 10;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		sprᮋ sprᮋ = A_0.ClientAnchor;
		int num2 = sprᮋ.ᜃ();
		int num3 = A_0.ᜅ(num2 + 1, sprᮋ.ᜀ(), true);
		string text = num2.ToString();
		string text2 = num3.ToString();
		num2 = sprᮋ.ᜎ();
		num3 = A_0.ᜅ(num2 + 1, sprᮋ.ᜄ(), true);
		string text3 = num2.ToString();
		string text4 = num3.ToString();
		num2 = sprᮋ.ᜉ();
		num3 = A_0.ᜅ(num2 + 1, sprᮋ.ᜁ(), false);
		string text5 = num2.ToString();
		string text6 = num3.ToString();
		num2 = sprᮋ.ᜇ();
		num3 = A_0.ᜅ(num2 + 1, sprᮋ.ᜆ(), false);
		string text7 = num2.ToString();
		string text8 = num3.ToString();
		return string.Join(RecordTableEnumerator.b("氿扁", num), new string[] { text, text2, text5, text6, text3, text4, text7, text8 });
	}

	// Token: 0x0600227D RID: 8829 RVA: 0x00133844 File Offset: 0x00132844
	protected void ᜀ(XmlWriter A_0, XlsShape A_1, string A_2)
	{
		int num = 16;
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
					goto IL_0052;
				}
				goto Block_3;
			case 1:
				goto IL_0065;
			case 2:
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_00A1;
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				num2 = 0;
				continue;
			}
			IL_0052:
			num2 = 2;
		}
		IL_0065:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕅⁇⭉㱋⭍", num));
		Block_3:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅅ㩇⍉㡋⭍≏", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("Յ⑇⍉⥋⁍\u244fᙑ㕓≕㥗", num), RecordTableEnumerator.b("㍅㩇⑉癋㵍㍏㩑ㅓ㭕㥗⥙煛㍝य़šᙣ॥᭧թ੫\u1a6d嵯ᅱ\u1b73᭵䉷ᕹ\u1a7b\u187d\ue97f\ue181\ue183벅\ued87\uf289\uef8b\ueb8dﲏ", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("\u0945⩇⁉⥋ⵍ\u244f\u0651ⵓ♕㵗", num), A_2);
		A_0.WriteElementString(RecordTableEnumerator.b("\u0b45❇㱉⥋᥍㥏♑㱓ᕕ㵗㙙せⵝ", num), RecordTableEnumerator.b("㍅㩇⑉癋㵍㍏㩑ㅓ㭕㥗⥙煛㍝य़šᙣ॥᭧թ੫\u1a6d嵯ᅱ\u1b73᭵䉷ᕹ\u1a7b\u187d\ue97f\ue181\ue183벅\ued87\uf289\uef8b\ueb8dﲏ", num), A_1.IsMoveWithCell.ToString());
		A_0.WriteElementString(RecordTableEnumerator.b("ᕅⅇぉ⥋᥍㥏♑㱓ᕕ㵗㙙せⵝ", num), RecordTableEnumerator.b("㍅㩇⑉癋㵍㍏㩑ㅓ㭕㥗⥙煛㍝य़šᙣ॥᭧թ੫\u1a6d嵯ᅱ\u1b73᭵䉷ᕹ\u1a7b\u187d\ue97f\ue181\ue183벅\ued87\uf289\uef8b\ueb8dﲏ", num), A_1.IsSizeWithCell.ToString());
		string text = spr\u2175.ᜀ(A_1);
		A_0.WriteElementString(RecordTableEnumerator.b("\u0745♇⥉\u244b⅍≏", num), RecordTableEnumerator.b("㍅㩇⑉癋㵍㍏㩑ㅓ㭕㥗⥙煛㍝य़šᙣ॥᭧թ੫\u1a6d嵯ᅱ\u1b73᭵䉷ᕹ\u1a7b\u187d\ue97f\ue181\ue183벅\ued87\uf289\uef8b\ueb8dﲏ", num), text);
		this.ᜀ(A_0, A_1);
		A_0.WriteEndElement();
	}

	// Token: 0x0600227E RID: 8830 RVA: 0x001339C4 File Offset: 0x001329C4
	protected virtual void ᜀ(XmlWriter A_0, XlsShape A_1)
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
	}

	// Token: 0x0600227F RID: 8831 RVA: 0x00133A00 File Offset: 0x00132A00
	protected virtual void ᜁ(XmlWriter A_0, XlsShape A_1, sprᡟ A_2, RelationsCollection A_3)
	{
		int num = 11;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 == null)
				{
					num2 = 12;
					continue;
				}
				num2 = 13;
				continue;
			case 1:
				return;
			case 2:
				goto IL_005F;
			case 3:
				goto IL_01D1;
			case 4:
				goto IL_0074;
			case 6:
				goto IL_014A;
			case 7:
				goto IL_00A0;
			case 8:
				goto IL_0232;
			case 9:
			{
				ShapeFillType fillType;
				switch (fillType)
				{
				case ShapeFillType.SolidColor:
				{
					TextBoxShapeBase textBoxShapeBase;
					this.ᜂ(A_0, textBoxShapeBase);
					num2 = 11;
					continue;
				}
				case ShapeFillType.Pattern:
				{
					sprវ sprវ = A_2.ᜋ();
					A_0.WriteAttributeString(RecordTableEnumerator.b("㕀㩂㕄≆", num), RecordTableEnumerator.b("ㅀ≂ㅄ㍆ⱈ㥊⍌", num));
					TextBoxShapeBase textBoxShapeBase;
					A_0.WriteAttributeString(RecordTableEnumerator.b("≀ⱂ⥄⡆㭈", num), this.ᜁ(textBoxShapeBase.Fill.BackColor));
					A_0.WriteAttributeString(RecordTableEnumerator.b("≀ⱂ⥄⡆㭈祊", num), this.ᜁ(textBoxShapeBase.Fill.ForeColor));
					this.ᜃ(A_0, textBoxShapeBase, sprវ, A_3);
					this.ᜄ(A_0, textBoxShapeBase);
					num2 = 6;
					continue;
				}
				case ShapeFillType.Texture:
				{
					A_0.WriteAttributeString(RecordTableEnumerator.b("㕀㩂㕄≆", num), RecordTableEnumerator.b("㕀⩂⥄≆", num));
					sprវ sprវ = A_2.ᜋ();
					TextBoxShapeBase textBoxShapeBase;
					this.ᜁ(A_0, textBoxShapeBase, sprវ, A_3);
					this.ᜄ(A_0, textBoxShapeBase);
					num2 = 8;
					continue;
				}
				case ShapeFillType.Picture:
				{
					A_0.WriteAttributeString(RecordTableEnumerator.b("㕀㩂㕄≆", num), RecordTableEnumerator.b("❀ㅂ⑄⩆ⱈ", num));
					sprវ sprវ = A_2.ᜋ();
					TextBoxShapeBase textBoxShapeBase;
					this.ᜅ(A_0, textBoxShapeBase, sprវ, A_3);
					num2 = 3;
					continue;
				}
				case ShapeFillType.UnknownGradient:
				case (ShapeFillType)5:
				case (ShapeFillType)6:
					goto IL_02DB;
				case ShapeFillType.Gradient:
				{
					TextBoxShapeBase textBoxShapeBase;
					this.ᜃ(A_0, textBoxShapeBase);
					num2 = 4;
					continue;
				}
				default:
					if (true)
					{
					}
					num2 = 10;
					continue;
				}
				break;
			}
			case 10:
				num2 = 7;
				continue;
			case 11:
				goto IL_018D;
			case 12:
				goto IL_016B;
			case 13:
			{
				if (!A_1.HasFill)
				{
					num2 = 1;
					continue;
				}
				TextBoxShapeBase textBoxShapeBase = A_1 as TextBoxShapeBase;
				A_0.WriteStartElement(RecordTableEnumerator.b("❀⩂⥄⭆", num), RecordTableEnumerator.b("㑀ㅂ⭄絆㩈⡊╌⩎㱐㉒♔穖㑘㉚㹜ⵞ\u0e60\u1062\u0a64Ŧᵨ䙪\u0e6cnᱰ䥲ʹ\u1a76ᕸ", num));
				ShapeFillType fillType = textBoxShapeBase.Fill.FillType;
				num2 = 9;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 2;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_005F:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙀ㅂⱄ㍆ⱈ㥊", num));
		IL_0074:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return;
		default:
			if (false)
			{
			}
			break;
		}
		IL_00A0:
		IL_014A:
		goto IL_02DB;
		IL_016B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕀♂㵄㍆\u0b48⑊㕌", num));
		IL_018D:
		IL_01D1:
		IL_0232:
		IL_02DB:
		A_0.WriteEndElement();
	}

	// Token: 0x06002280 RID: 8832 RVA: 0x00133CF0 File Offset: 0x00132CF0
	protected virtual void ᜂ(XmlWriter A_0, TextBoxShapeBase A_1)
	{
		int num = 12;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!spr\u2175.ᜀ(A_1.Fill.ForeColor))
				{
					num2 = 1;
					continue;
				}
				goto IL_0117;
			case 1:
				goto IL_0090;
			case 2:
				goto IL_0112;
			case 3:
				goto IL_0043;
			case 5:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0090;
				}
				if (false)
				{
				}
				num2 = 0;
				continue;
			case 6:
				goto IL_00F4;
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			num2 = 5;
			continue;
			IL_0090:
			if (true)
			{
			}
			string text = this.ᜁ(A_1.Fill.ForeColor);
			A_0.WriteAttributeString(RecordTableEnumerator.b("⅁⭃⩅❇㡉", num), text);
			num2 = 6;
		}
		IL_0043:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕁㙃⽅㱇⽉㹋", num));
		IL_00F4:
		goto IL_0117;
		IL_0112:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙁⅃㹅㱇ࡉ⍋㙍", num));
		IL_0117:
		this.ᜄ(A_0, A_1);
	}

	// Token: 0x06002281 RID: 8833 RVA: 0x00133E1C File Offset: 0x00132E1C
	protected virtual void ᜃ(XmlWriter A_0, TextBoxShapeBase A_1)
	{
		int num = 19;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00EC:
			num2 = 9;
			break;
		default:
			if (false)
			{
			}
			num2 = 0;
			break;
		}
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_00D7;
			case 2:
				goto IL_015F;
			case 3:
				goto IL_0108;
			case 4:
			{
				GradientColorType gradientColorType;
				switch (gradientColorType)
				{
				case GradientColorType.OneColor:
					if (true)
					{
					}
					A_0.WriteAttributeString(RecordTableEnumerator.b("⩈⑊⅌⁎⍐", num), this.ᜁ(A_1.Fill.BackColor));
					A_0.WriteAttributeString(RecordTableEnumerator.b("⩈⑊⅌⁎⍐慒", num), this.ᜁ(A_1.Fill.GradientDegree));
					num2 = 1;
					continue;
				case GradientColorType.TwoColor:
					A_0.WriteAttributeString(RecordTableEnumerator.b("⩈⑊⅌⁎⍐", num), this.ᜁ(A_1.Fill.BackColor));
					A_0.WriteAttributeString(RecordTableEnumerator.b("⩈⑊⅌⁎⍐慒", num), this.ᜁ(A_1.Fill.ForeColor));
					num2 = 6;
					continue;
				case GradientColorType.Preset:
					A_0.WriteAttributeString(RecordTableEnumerator.b("⑈⹊㥌❎㹐㝒", num), RecordTableEnumerator.b("❈⑊⍌⩎", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("⩈⑊⅌⁎⍐⁒", num), this.ᜀ(A_1.Fill.PresetGradientType));
					num2 = 2;
					continue;
				default:
					num2 = 5;
					continue;
				}
				break;
			}
			case 5:
				num2 = 8;
				continue;
			case 6:
				goto IL_01CD;
			case 7:
				goto IL_0075;
			case 8:
				goto IL_00E7;
			case 9:
			{
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				GradientColorType gradientColorType = A_1.Fill.GradientColorType;
				num2 = 4;
				continue;
			}
			}
			if (A_0 != null)
			{
				goto IL_00EC;
			}
			num2 = 7;
		}
		IL_0075:
		throw new ArgumentNullException(RecordTableEnumerator.b("㹈㥊\u244c㭎㑐⅒", num));
		IL_00D7:
		IL_00E7:
		goto IL_021C;
		IL_0108:
		throw new ArgumentNullException(RecordTableEnumerator.b("㵈⹊㕌㭎ፐ㱒ⵔ", num));
		IL_015F:
		IL_01CD:
		IL_021C:
		this.ᜅ(A_0, A_1);
	}

	// Token: 0x06002282 RID: 8834 RVA: 0x00134050 File Offset: 0x00133050
	protected virtual void ᜁ(XmlWriter A_0, TextBoxShapeBase A_1, sprវ A_2, RelationsCollection A_3)
	{
		int num = 3;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
			{
				int num2 = 4;
				GradientTextureType texture;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (texture != GradientTextureType.UserDefined)
						{
							num2 = 7;
							continue;
						}
						goto IL_0277;
					case 1:
						if (A_1 == null)
						{
							num2 = 9;
							continue;
						}
						num2 = 8;
						continue;
					case 2:
						if (A_3 == null)
						{
							num2 = 5;
							continue;
						}
						texture = A_1.Fill.Texture;
						num2 = 0;
						continue;
					case 3:
						goto IL_025E;
					case 5:
						goto IL_0135;
					case 6:
						goto IL_0079;
					case 7:
						goto IL_0103;
					case 8:
						if (A_2 == null)
						{
							num2 = 3;
							continue;
						}
						num2 = 2;
						continue;
					case 9:
						goto IL_00C9;
					}
					if (A_0 == null)
					{
						num2 = 6;
					}
					else
					{
						num2 = 1;
					}
				}
				IL_0079:
				if (true)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("丸䤺吼䬾⑀ㅂ", num));
				IL_0103:
				string text = RecordTableEnumerator.b("洸帺䔼䬾", num);
				int num3 = (int)texture;
				byte[] resData = XlsShapeFill.GetResData(text + num3.ToString());
				byte[] array = new byte[resData.Length - 25];
				Array.Copy(resData, 25, array, 0, array.Length);
				MemoryStream memoryStream = new MemoryStream();
				XlsShapeFill.ᜀ(memoryStream, resData);
				memoryStream.Write(array, 0, array.Length);
				Image image = Image.FromStream(memoryStream, true, true);
				string text2 = texture.ToString();
				text2 = text2.Replace('_', ' ').Trim();
				string text3 = A_2.ᜀ(image, null);
				string text4 = A_3.GenerateRelationId();
				A_3[text4] = new sprᦨ('/' + text3, RecordTableEnumerator.b("儸伺䤼伾筀求橄㑆⩈⍊⡌≎ぐ⁒答㡖⥘㹚㍜❞ౠར\u0364ࡦ᭨٪౬\u1b6eɰ嵲\u1a74նṸ呺ቼ\u197e\ue780\uea82\ue684\ue286춈\ue48a\uee8c搜ﲐ\uf692ﮔ\ue396뚘ꦚ궜꾞鞠貢\ud7a4슦얨쪪\ud9ac욮\udeb0\uddb2운\udfb6킸쮺캼邾\ua8c0껂꓄ꃆ곈", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("䬸帺儼嘾╀", num), RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸ᑺ᭼\u197e\ue880\ue082\ue084", num), text4);
				A_0.WriteAttributeString(RecordTableEnumerator.b("䴸刺䤼匾⑀", num), RecordTableEnumerator.b("䰸䤺匼Ծ㉀⁂ⵄ≆⑈⩊㹌扎㱐㩒㙔╖㙘⡚㉜㥞ᕠ乢٤ࡦѨ兪ɬ८ᝰ\u1a72ᙴቶ䍸ᑺ᭼\u197e\ue880\ue082\ue084", num), text2);
				return;
				IL_0135:
				throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺儼帾㕀⩂⩄⥆㩈", num));
				IL_025E:
				throw new ArgumentNullException(RecordTableEnumerator.b("儸吺儼嬾⑀ㅂ", num));
				IL_0277:
				image = A_1.Fill.Picture;
				string pictureName = A_1.Fill.PictureName;
				A_1.Fill.CustomTexture(image, pictureName);
				this.ᜄ(A_0, A_1, A_2, A_3);
				return;
			}
			}
			break;
		}
		IL_00C9:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴸帺䔼䬾\u0340ⱂ㵄", num));
	}

	// Token: 0x06002283 RID: 8835 RVA: 0x00134308 File Offset: 0x00133308
	protected virtual void ᜃ(XmlWriter A_0, TextBoxShapeBase A_1, sprវ A_2, RelationsCollection A_3)
	{
		int num = 2;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		throw new NotImplementedException(RecordTableEnumerator.b("样嬹䠻䨽┿ぁ⩃", num));
	}

	// Token: 0x06002284 RID: 8836 RVA: 0x00134360 File Offset: 0x00133360
	protected virtual void ᜅ(XmlWriter A_0, TextBoxShapeBase A_1, sprវ A_2, RelationsCollection A_3)
	{
		int num = 1;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006A;
				default:
					goto IL_00F1;
				}
				break;
			case 1:
				goto IL_0044;
			case 2:
				goto IL_006A;
			case 3:
				if (A_2 == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 2;
				continue;
			case 4:
				goto IL_0080;
			case 6:
				goto IL_0098;
			case 7:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				goto IL_010D;
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			num2 = 3;
			continue;
			IL_006A:
			if (A_3 == null)
			{
				num2 = 4;
			}
			else
			{
				num2 = 7;
			}
		}
		IL_0044:
		throw new ArgumentNullException(RecordTableEnumerator.b("䀶䬸刺䤼娾㍀", num));
		IL_0080:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䔶尸场尼䬾⡀ⱂ⭄㑆", num));
		IL_0098:
		throw new ArgumentNullException(RecordTableEnumerator.b("弶嘸场夼娾㍀", num));
		IL_00F1:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䌶尸䌺䤼紾⹀㭂", num));
		IL_010D:
		Image picture = A_1.Fill.Picture;
		string pictureName = A_1.Fill.PictureName;
		ShapeFillType fillType = A_1.Fill.FillType;
		A_1.Fill.FillType = ShapeFillType.SolidColor;
		A_0.WriteAttributeString(RecordTableEnumerator.b("堶䤸娺帼嘾㕀㩂", num), this.ᜀ(A_1.Fill.Transparency));
		A_1.Fill.CustomPicture(picture, pictureName);
		this.ᜄ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06002285 RID: 8837 RVA: 0x001344E8 File Offset: 0x001334E8
	protected virtual void ᜄ(XmlWriter A_0, TextBoxShapeBase A_1, sprវ A_2, RelationsCollection A_3)
	{
		int num = 4;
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
					goto IL_009A;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009A;
					default:
						goto IL_0077;
					}
					break;
				case 2:
					if (A_2 == null)
					{
						num2 = 5;
						continue;
					}
					num2 = 0;
					continue;
				case 3:
					if (A_1 == null)
					{
						num2 = 7;
						continue;
					}
					goto IL_0127;
				case 5:
					goto IL_00C4;
				case 6:
					goto IL_005F;
				case 7:
					goto IL_0111;
				}
				if (A_0 == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 2;
				continue;
				IL_009A:
				if (A_3 == null)
				{
					num2 = 1;
				}
				else
				{
					if (true)
					{
					}
					num2 = 3;
				}
			}
			IL_005F:
			throw new ArgumentNullException(RecordTableEnumerator.b("䴹主圽㐿❁㙃", num));
			IL_0077:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䠹夻刽ℿ㙁ⵃ⥅♇㥉", num));
			IL_00C4:
			throw new ArgumentNullException(RecordTableEnumerator.b("刹医刽\u243f❁㙃", num));
			IL_0111:
			throw new ArgumentNullException(RecordTableEnumerator.b("丹夻䘽㐿A⭃㹅", num));
			IL_0127:
			Image picture = A_1.Fill.Picture;
			string pictureName = A_1.Fill.PictureName;
			string text = A_2.ᜀ(picture, null);
			string text2 = A_3.GenerateRelationId();
			A_3[text2] = new sprᦨ('/' + text, RecordTableEnumerator.b("刹䠻䨽〿硁歃楅㭇⥉\u244b⭍㵏㍑❓硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű婳\u1975\u0a77ᵹ卻ᅽ\ue67f\ue481\ued83\ue585\ued87캉\ue38b\ued8d\ue58fﾑ\uf193\uf895\uec97떙꺛꺝邟钡讣풥춧용춫\udaad\ud9af\uddb1\udab3억킷펹첻춽\uefbfꯁ꧃Ʂ꿇꿉", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("䠹夻刽⤿♁", num), RecordTableEnumerator.b("伹主倽稿ㅁ❃⹅ⵇ❉ⵋ㵍絏㽑㵓㕕⩗㕙⽛ㅝ\u065fᙡ䥣եݧݩ噫ŭᙯᑱᵳᕵᵷ䁹፻\u187d\ue67f\ueb81\ue783\ue385", num), text2);
			A_0.WriteAttributeString(RecordTableEnumerator.b("丹唻䨽ⰿ❁", num), RecordTableEnumerator.b("伹主倽稿ㅁ❃⹅ⵇ❉ⵋ㵍絏㽑㵓㕕⩗㕙⽛ㅝ\u065fᙡ䥣եݧݩ噫ŭᙯᑱᵳᕵᵷ䁹፻\u187d\ue67f\ueb81\ue783\ue385", num), pictureName);
			return;
		}
		}
	}

	// Token: 0x06002286 RID: 8838 RVA: 0x001346B4 File Offset: 0x001336B4
	protected virtual void ᜅ(XmlWriter A_0, TextBoxShapeBase A_1)
	{
		int num = 18;
		int num2 = 2;
		for (;;)
		{
			GradientVariantsType gradientVariant;
			switch (num2)
			{
			case 0:
				goto IL_007E;
			case 1:
				goto IL_0079;
			case 3:
				return;
			case 4:
				goto IL_007E;
			case 5:
			{
				if (A_1 == null)
				{
					num2 = 10;
					continue;
				}
				A_0.WriteAttributeString(RecordTableEnumerator.b("❇㩉ⵋⵍ㥏♑ⵓ", num), this.ᜀ(A_1.Fill.TransparencyFrom));
				A_0.WriteAttributeString(RecordTableEnumerator.b("㩇⽉⽋⅍㱏㵑♓", num), RecordTableEnumerator.b("㱇", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("㩇╉㡋⽍\u244f㝑", num), RecordTableEnumerator.b("㱇", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("❇㩉ⵋⵍ㥏♑ⵓ摕", num), RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹፻\u187d\ue67f\ueb81\ue783\ue385늇\ue589\uea8b\ue88d憐\uf191\uf193", num), this.ᜀ(A_1.Fill.TransparencyTo));
				GradientStyleType gradientStyle = A_1.Fill.GradientStyle;
				num2 = 6;
				continue;
			}
			case 6:
			{
				GradientStyleType gradientStyle;
				switch (gradientStyle)
				{
				case GradientStyleType.Horizontal:
					A_0.WriteAttributeString(RecordTableEnumerator.b("㱇㍉㱋⭍", num), RecordTableEnumerator.b("⽇㡉ⵋ⩍㥏㝑㩓≕", num));
					num2 = 7;
					continue;
				case GradientStyleType.Vertical:
				{
					double num3 = -90.0;
					A_0.WriteAttributeString(RecordTableEnumerator.b("㱇㍉㱋⭍", num), RecordTableEnumerator.b("⽇㡉ⵋ⩍㥏㝑㩓≕", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("⥇⑉⭋≍㕏", num), num3.ToString());
					num2 = 15;
					continue;
				}
				case GradientStyleType.Diagonl_Up:
				{
					double num3 = -135.0;
					A_0.WriteAttributeString(RecordTableEnumerator.b("⥇⑉⭋≍㕏", num), num3.ToString());
					A_0.WriteAttributeString(RecordTableEnumerator.b("㱇㍉㱋⭍", num), RecordTableEnumerator.b("⽇㡉ⵋ⩍㥏㝑㩓≕", num));
					num2 = 12;
					continue;
				}
				case GradientStyleType.Diagonl_Down:
				{
					double num3 = -45.0;
					A_0.WriteAttributeString(RecordTableEnumerator.b("⥇⑉⭋≍㕏", num), num3.ToString());
					A_0.WriteAttributeString(RecordTableEnumerator.b("㱇㍉㱋⭍", num), RecordTableEnumerator.b("⽇㡉ⵋ⩍㥏㝑㩓≕", num));
					num2 = 4;
					continue;
				}
				case GradientStyleType.From_Corner:
				{
					double num3 = -45.0;
					A_0.WriteAttributeString(RecordTableEnumerator.b("⥇⑉⭋≍㕏", num), num3.ToString());
					A_0.WriteAttributeString(RecordTableEnumerator.b("㱇㍉㱋⭍", num), RecordTableEnumerator.b("⽇㡉ⵋ⩍㥏㝑㩓≕\u0a57㭙㡛㝝ş\u0e61", num));
					A_0.WriteStartElement(RecordTableEnumerator.b("⹇⍉⁋≍", num), RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹፻\u187d\ue67f\ueb81\ue783\ue385늇\ue589\uea8b\ue88d憐\uf191\uf193", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("ⵇ㉉㡋", num), RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹\u0a7b\u137d\uec7f", num), RecordTableEnumerator.b("㹇⍉⥋㥍", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("㱇㍉㱋⭍", num), RecordTableEnumerator.b("⽇㡉ⵋ⩍㥏㝑㩓≕᭗㽙㉛⩝՟ၡ", num));
					A_0.WriteEndElement();
					num2 = 9;
					continue;
				}
				case GradientStyleType.From_Center:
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
						double num3 = -45.0;
						A_0.WriteAttributeString(RecordTableEnumerator.b("⥇⑉⭋≍㕏", num), num3.ToString());
						A_0.WriteAttributeString(RecordTableEnumerator.b("㱇㍉㱋⭍", num), RecordTableEnumerator.b("⽇㡉ⵋ⩍㥏㝑㩓≕\u0a57㭙㡛㝝ş\u0e61", num));
						num2 = 0;
						continue;
					}
					}
					break;
				default:
					num2 = 11;
					continue;
				}
				break;
			}
			case 7:
				goto IL_007E;
			case 8:
				goto IL_007E;
			case 9:
				goto IL_007E;
			case 10:
				goto IL_0247;
			case 11:
				num2 = 8;
				continue;
			case 12:
				goto IL_007E;
			case 13:
				switch (gradientVariant)
				{
				case GradientVariantsType.ShadingVariants1:
					goto IL_01FC;
				case GradientVariantsType.ShadingVariants2:
					return;
				case GradientVariantsType.ShadingVariants3:
					goto IL_03C6;
				case GradientVariantsType.ShadingVariants4:
					A_0.WriteAttributeString(RecordTableEnumerator.b("⹇╉⽋㭍⍏", num), -50 + RecordTableEnumerator.b("浇", num));
					num2 = 14;
					continue;
				default:
					num2 = 3;
					continue;
				}
				break;
			case 14:
				goto IL_0356;
			case 15:
				goto IL_007E;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			num2 = 5;
			continue;
			IL_007E:
			gradientVariant = A_1.Fill.GradientVariant;
			num2 = 13;
		}
		IL_0079:
		throw new ArgumentNullException(RecordTableEnumerator.b("㽇㡉╋㩍㕏⁑", num));
		IL_01FC:
		A_0.WriteAttributeString(RecordTableEnumerator.b("⹇╉⽋㭍⍏", num), 100 + RecordTableEnumerator.b("浇", num));
		return;
		IL_0247:
		throw new ArgumentNullException(RecordTableEnumerator.b("㱇⽉㑋㩍\u124f㵑ⱓ", num));
		IL_0356:
		return;
		IL_03C6:
		A_0.WriteAttributeString(RecordTableEnumerator.b("⹇╉⽋㭍⍏", num), 50 + RecordTableEnumerator.b("浇", num));
	}

	// Token: 0x06002287 RID: 8839 RVA: 0x00134BE4 File Offset: 0x00133BE4
	protected virtual void ᜄ(XmlWriter A_0, TextBoxShapeBase A_1)
	{
		int num = 16;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0057:
			if (A_0 == null)
			{
				num2 = 3;
			}
			else
			{
				num2 = 0;
			}
			break;
		default:
			if (false)
			{
			}
			num2 = 2;
			break;
		}
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_00A1;
			case 1:
				goto IL_008B;
			case 3:
				goto IL_0062;
			}
			break;
		}
		goto IL_0057;
		IL_0062:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅅ㩇⍉㡋⭍≏", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㉅ⵇ㉉㡋\u0c4d㽏⩑", num));
		IL_00A1:
		ShapeFillType fillType = A_1.Fill.FillType;
		A_1.Fill.FillType = ShapeFillType.SolidColor;
		A_0.WriteAttributeString(RecordTableEnumerator.b("⥅㡇⭉⽋❍\u244f⭑", num), this.ᜀ(A_1.Fill.Transparency));
		A_1.Fill.FillType = fillType;
		A_0.WriteAttributeString(RecordTableEnumerator.b("㑅ⵇ⥉⍋≍㽏⁑", num), RecordTableEnumerator.b("㉅", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("㑅❇㹉ⵋ㩍㕏", num), RecordTableEnumerator.b("㉅", num));
	}

	// Token: 0x06002288 RID: 8840 RVA: 0x00134D20 File Offset: 0x00133D20
	protected virtual void ᜂ(XmlWriter A_0, TextBoxShapeBase A_1, sprវ A_2, RelationsCollection A_3)
	{
		int num = 2;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			num2 = 7;
			break;
		}
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00B4;
			case 1:
				goto IL_0167;
			case 2:
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("䬷丹主儽⬿❁", num), RecordTableEnumerator.b("䴷䠹刻н㌿⅁ⱃ⍅╇⭉㽋捍㵏㭑㝓\u2455㝗⥙㍛㡝ᑟ佡ݣ॥է偩\u1a6b\u036dᱯ", num));
				num2 = 6;
				continue;
			case 3:
				this.ᜀ(A_0, A_1, A_2, A_3);
				A_0.WriteAttributeString(RecordTableEnumerator.b("嬷唹倻儽㈿灁", num), '#' + this.ᜁ(A_1.Line.ForeColor));
				num2 = 0;
				continue;
			case 4:
				goto IL_0182;
			case 5:
				goto IL_006B;
			case 6:
				if (A_1.Line.HasPattern)
				{
					num2 = 3;
					continue;
				}
				A_0.WriteAttributeString(RecordTableEnumerator.b("尷嬹伻嘽㌿㙁㵃⩅ⵇ", num), this.ᜀ(A_1.Line.DashStyle));
				A_0.WriteAttributeString(RecordTableEnumerator.b("吷匹刻嬽㌿㙁㵃⩅ⵇ", num), this.ᜀ(A_1.Line.Style));
				A_0.WriteAttributeString(RecordTableEnumerator.b("嬷唹倻儽㈿灁", num), '#' + this.ᜁ(A_1.Line.ForeColor));
				num2 = 1;
				continue;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 5;
			}
			else
			{
				num2 = 2;
			}
		}
		IL_006B:
		throw new ArgumentNullException(RecordTableEnumerator.b("伷䠹唻䨽┿ぁ", num));
		IL_00B4:
		IL_0167:
		goto IL_01DE;
		IL_0182:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰷弹䐻䨽ȿⵁ㱃", num));
		IL_01DE:
		A_0.WriteEndElement();
	}

	// Token: 0x06002289 RID: 8841 RVA: 0x00134F14 File Offset: 0x00133F14
	protected virtual void ᜀ(XmlWriter A_0, TextBoxShapeBase A_1, sprវ A_2, RelationsCollection A_3)
	{
		int num = 18;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0065;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				num2 = 2;
				break;
			}
			break;
		}
		for (;;)
		{
			IL_003E:
			switch (num2)
			{
			case 0:
				if (A_2 == null)
				{
					num2 = 7;
					continue;
				}
				num2 = 3;
				continue;
			case 1:
				goto IL_00BB;
			case 3:
				if (A_3 == null)
				{
					num2 = 4;
					continue;
				}
				goto IL_0121;
			case 4:
				goto IL_010B;
			case 5:
				goto IL_0079;
			case 6:
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				num2 = 0;
				continue;
			case 7:
				goto IL_00A4;
			}
			goto IL_0065;
		}
		IL_0079:
		throw new ArgumentNullException(RecordTableEnumerator.b("㽇㡉╋㩍㕏⁑", num));
		IL_00A4:
		throw new ArgumentNullException(RecordTableEnumerator.b("⁇╉⁋⩍㕏⁑", num));
		IL_00BB:
		throw new ArgumentNullException(RecordTableEnumerator.b("㱇⽉㑋㩍\u124f㵑ⱓ", num));
		IL_010B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㩇⽉⁋⽍\u244f㭑㭓㡕⭗", num));
		IL_0121:
		GradientPatternType pattern = A_1.Line.Pattern;
		string text = RecordTableEnumerator.b("ᡇ⭉㡋㩍", num);
		int num3 = (int)pattern;
		byte[] resData = XlsShapeFill.GetResData(text + num3.ToString());
		byte[] array = new byte[resData.Length - 25];
		Array.Copy(resData, 25, array, 0, array.Length);
		MemoryStream memoryStream = new MemoryStream();
		XlsShapeFill.ᜀ(memoryStream, resData);
		memoryStream.Write(array, 0, array.Length);
		Image image = spr\u17FF.ᜀ(memoryStream);
		string text2 = pattern.ToString();
		text2 = this.ᜀ(pattern);
		string text3 = A_2.ᜀ(image, null);
		string text4 = A_3.GenerateRelationId();
		A_3[text4] = new sprᦨ('/' + text3, RecordTableEnumerator.b("⁇㹉㡋㹍橏絑筓╕㭗㉙㥛㍝şᅡ䩣॥ᡧཀྵɫ᙭ᵯṱታ\u1975\u0a77\u1779ᵻ\u0a7d\uf37f겁\ueb83\uf485\uef87ꖉ\ue38b\ue88d\uf68fﮑ\uf793\uf395\udc97\uf599ﾛ\ueb9d춟잡쪣튥螧颩鲫麭蚯鶱욳펵풷\udbb9좻ힽ꾿곁럃껅ꇇ뫉뿋\ue1cd맏뿑뗓뇕뷗", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("㩇⽉⁋❍㑏", num), RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹፻\u187d\ue67f\ueb81\ue783\ue385늇\ue589\uea8b\ue88d憐\uf191\uf193", num), text4);
		A_0.WriteAttributeString(RecordTableEnumerator.b("㱇⍉㡋≍㕏", num), RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹፻\u187d\ue67f\ueb81\ue783\ue385늇\ue589\uea8b\ue88d憐\uf191\uf193", num), text2);
		return;
		IL_0065:
		if (A_0 == null)
		{
			if (true)
			{
			}
			num2 = 5;
			goto IL_003E;
		}
		num2 = 6;
		goto IL_003E;
	}

	// Token: 0x0600228A RID: 8842 RVA: 0x00135148 File Offset: 0x00134148
	protected string ᜁ(double A_0)
	{
		int num = 4;
		string text;
		for (;;)
		{
			for (;;)
			{
				text = null;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return text;
					case 1:
						if (A_0 > 0.5)
						{
							num2 = 2;
							continue;
						}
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
							text = RecordTableEnumerator.b("尹唻刽ⰿ扁⡃⽅⽇≉㡋⭍㹏穑", num);
							text += (int)(A_0 * 255.0);
							text += RecordTableEnumerator.b("ጹ", num);
							num2 = 0;
							continue;
						}
						break;
					case 2:
						text = RecordTableEnumerator.b("尹唻刽ⰿ扁⁃❅㩇ⅉ⥋⁍硏", num);
						text += (int)(A_0 * 255.0 + 0.5);
						text += RecordTableEnumerator.b("ጹ", num);
						num2 = 3;
						continue;
					case 3:
						return text;
					}
					break;
				}
			}
		}
		return text;
	}

	// Token: 0x0600228B RID: 8843 RVA: 0x00135264 File Offset: 0x00134264
	protected string ᜁ(Color A_0)
	{
		int num = 5;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return '#' + this.ᜀ((A_0.ToArgb() & 16777215).ToString(RecordTableEnumerator.b("挺\u0b3c", num)));
	}

	// Token: 0x0600228C RID: 8844 RVA: 0x001352E0 File Offset: 0x001342E0
	protected string ᜀ(GradientPresetType A_0)
	{
		int num = 6;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		ResourceManager resourceManager = new ResourceManager(RecordTableEnumerator.b("漻丽⤿ぁ⅃桅၇ىὋ恍\u064fὑᡓᅕ⩗㭙㡛㝝՟ౡ\u1063", num), typeof(spr\u1A65).Assembly);
		return resourceManager.GetString(A_0.ToString(), CultureInfo.CurrentCulture);
	}

	// Token: 0x0600228D RID: 8845 RVA: 0x00135360 File Offset: 0x00134360
	protected string ᜀ(GradientPatternType A_0)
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
		string text = A_0.ToString();
		text = text.Remove(0, RecordTableEnumerator.b("䤸娺䤼怾", num).ToString().Length - 1);
		text = text.Replace('_', ' ');
		return text.Trim();
	}

	// Token: 0x0600228E RID: 8846 RVA: 0x001353E8 File Offset: 0x001343E8
	protected string ᜀ(double A_0)
	{
		int num = 16;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		A_0 = 1.0 - A_0;
		return (int)(A_0 * 65536.0) + RecordTableEnumerator.b("⁅", num);
	}

	// Token: 0x0600228F RID: 8847 RVA: 0x00135460 File Offset: 0x00134460
	protected string ᜀ(string A_0)
	{
		int num = 2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0061:
			goto IL_0063;
		case 1:
			goto IL_0029;
		default:
			goto IL_0029;
		}
		int num2;
		int num3;
		for (;;)
		{
			IL_0039:
			switch (num2)
			{
			case 0:
				if (A_0.StartsWith(RecordTableEnumerator.b("࠷", num)))
				{
					num2 = 4;
					continue;
				}
				return A_0;
			case 1:
				goto IL_0094;
			case 2:
				goto IL_0061;
			case 3:
				if (num3 >= A_0.Length)
				{
					num2 = 5;
					continue;
				}
				num2 = 0;
				continue;
			case 4:
				A_0 = A_0.Remove(0, 1);
				num3++;
				num2 = 1;
				continue;
			case 5:
				goto IL_007C;
			}
			goto IL_0057;
		}
		IL_007C:
		return A_0;
		IL_0094:
		goto IL_0063;
		IL_0029:
		if (false)
		{
		}
		if (true)
		{
		}
		IL_0057:
		num3 = 0;
		num2 = 2;
		goto IL_0039;
		IL_0063:
		num2 = 3;
		goto IL_0039;
	}

	// Token: 0x06002290 RID: 8848 RVA: 0x00135530 File Offset: 0x00134530
	protected string ᜀ(ShapeDashLineStyleType A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		case 1:
			goto IL_0020;
		default:
			goto IL_0020;
		}
		int num;
		IEnumerator<string> enumerator2;
		for (;;)
		{
			IL_0030:
			IEnumerator<ShapeDashLineStyleType> enumerator;
			switch (num)
			{
			case 0:
				if (enumerator.Current != A_0)
				{
					num = 2;
					continue;
				}
				goto IL_00FB;
			case 1:
				spr\u2316.ᜁ();
				num = 3;
				continue;
			case 2:
				goto IL_00D8;
			case 3:
				goto IL_0089;
			case 4:
				goto IL_00D8;
			case 5:
				goto IL_00F9;
			case 6:
				if (!enumerator2.MoveNext())
				{
					num = 5;
					continue;
				}
				enumerator.MoveNext();
				num = 0;
				continue;
			}
			if (spr\u2316.ᜏ == null)
			{
				num = 1;
				continue;
			}
			IL_0089:
			Dictionary<string, ShapeDashLineStyleType> ᜏ = spr\u2316.ᜏ;
			enumerator2 = ᜏ.Keys.GetEnumerator();
			enumerator = ᜏ.Values.GetEnumerator();
			if (true)
			{
			}
			num = 4;
			continue;
			IL_00D8:
			num = 6;
		}
		IL_00F9:
		IL_00FB:
		return enumerator2.Current;
		IL_0020:
		if (false)
		{
		}
		num = 7;
		goto IL_0030;
	}

	// Token: 0x06002291 RID: 8849 RVA: 0x00135640 File Offset: 0x00134640
	protected string ᜀ(ShapeLineStyleType A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		case 1:
			goto IL_0020;
		default:
			goto IL_0020;
		}
		int num;
		IEnumerator<string> enumerator;
		for (;;)
		{
			IL_0030:
			IEnumerator<ShapeLineStyleType> enumerator2;
			switch (num)
			{
			case 0:
				goto IL_00D0;
			case 1:
				if (!enumerator.MoveNext())
				{
					num = 3;
					continue;
				}
				enumerator2.MoveNext();
				num = 5;
				continue;
			case 3:
				goto IL_00F9;
			case 4:
				goto IL_0089;
			case 5:
				if (enumerator2.Current != A_0)
				{
					num = 6;
					continue;
				}
				goto IL_00FB;
			case 6:
				goto IL_00D0;
			case 7:
				spr\u2316.ᜂ();
				num = 4;
				continue;
			}
			if (spr\u2316.ᜎ == null)
			{
				num = 7;
				continue;
			}
			IL_0089:
			Dictionary<string, ShapeLineStyleType> ᜎ = spr\u2316.ᜎ;
			enumerator = ᜎ.Keys.GetEnumerator();
			enumerator2 = ᜎ.Values.GetEnumerator();
			num = 0;
			continue;
			IL_00D0:
			if (true)
			{
			}
			num = 1;
		}
		IL_00F9:
		IL_00FB:
		return enumerator.Current;
		IL_0020:
		if (false)
		{
		}
		num = 2;
		goto IL_0030;
	}

	// Token: 0x06002292 RID: 8850 RVA: 0x00135750 File Offset: 0x00134750
	public static bool ᜀ(Color A_0)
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
		return A_0 == spr\u1D39.ᜂ;
	}

	// Token: 0x04001203 RID: 4611
	public const string ᜀ = "f";

	// Token: 0x04001204 RID: 4612
	public const string ᜁ = "t";
}
