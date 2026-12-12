using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlSerialization;

// Token: 0x0200023B RID: 571
internal class spr᠙ : spr\u2175
{
	// Token: 0x06002298 RID: 8856 RVA: 0x00135958 File Offset: 0x00134958
	public override void ᜀ(XmlWriter A_0, XlsShape A_1, sprᡟ A_2, RelationsCollection A_3)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_004D;
				case 2:
					goto IL_0078;
				case 3:
					if (A_1 == null)
					{
						num2 = 2;
						continue;
					}
					goto IL_00B4;
				}
				if (true)
				{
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
			IL_004D:
			goto IL_00A0;
			IL_0078:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00A0:
				throw new ArgumentNullException(RecordTableEnumerator.b("㙀ㅂⱄ㍆ⱈ㥊", num));
			default:
				if (false)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("㉀⭂⑄㝆ⱈ", num));
			}
			IL_00B4:
			string text = '#' + string.Format(RecordTableEnumerator.b("Ṁ㭂畄睆祈筊ቌ㭎⩐捒⡔", num), A_1.InnerSpRecord.\u1714());
			A_0.WriteStartElement(RecordTableEnumerator.b("㉀⭂⑄㝆ⱈ", num), RecordTableEnumerator.b("㑀ㅂ⭄絆㩈⡊╌⩎㱐㉒♔穖㑘㉚㹜ⵞ\u0e60\u1062\u0a64Ŧᵨ䙪\u0e6cnᱰ䥲ʹ\u1a76ᕸ", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("⡀❂", num), A_1.Name);
			A_0.WriteAttributeString(RecordTableEnumerator.b("㕀㩂㕄≆", num), text);
			XlsBitmapShape xlsBitmapShape = (XlsBitmapShape)A_1;
			Image picture = xlsBitmapShape.Picture;
			XlsPageSetupBase pageSetupBase = xlsBitmapShape.Worksheet.PageSetupBase;
			string text2 = string.Format(CultureInfo.InvariantCulture.NumberFormat, RecordTableEnumerator.b("㙀⩂⅄㍆ⅈ煊㙌罎ⱐ⍒⅔汖ㅘ㹚㑜㡞ॠᝢ彤ᱦ塨ᙪᵬ\u1b6e", num), new object[]
			{
				spr\u17FF.ᜀ((double)picture.Width, MeasureUnits.Point),
				spr\u17FF.ᜀ((double)picture.Height, MeasureUnits.Point)
			});
			A_0.WriteAttributeString(RecordTableEnumerator.b("㉀㝂㱄⭆ⱈ", num), text2);
			this.ᜀ(A_0, A_1, A_2, null, false, A_2.ᜏ());
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06002299 RID: 8857 RVA: 0x00135B34 File Offset: 0x00134B34
	public override void ᜀ(XmlWriter A_0, Type A_1)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			for (;;)
			{
				int num3;
				int num4;
				switch (num2)
				{
				case 0:
					goto IL_004D;
				case 1:
					goto IL_0280;
				case 2:
					goto IL_02BB;
				case 4:
					if (num3 < num4)
					{
						A_0.WriteStartElement(RecordTableEnumerator.b("帷", num), RecordTableEnumerator.b("䴷䠹刻н㌿⅁ⱃ⍅╇⭉㽋捍㵏㭑㝓\u2455㝗⥙㍛㡝ᑟ佡ݣ॥է偩\u1a6b\u036dᱯ", num));
						A_0.WriteAttributeString(RecordTableEnumerator.b("崷䬹刻", num), spr᠙.ᜀ[num3]);
						A_0.WriteEndElement();
						num3++;
						num2 = 5;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_025E;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 5:
					goto IL_0280;
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("䬷刹崻丽┿㙁㵃㙅ⵇ", num), RecordTableEnumerator.b("䴷䠹刻н㌿⅁ⱃ⍅╇⭉㽋捍㵏㭑㝓\u2455㝗⥙㍛㡝ᑟ佡ݣ॥է偩\u1a6b\u036dᱯ", num));
				string text = string.Format(RecordTableEnumerator.b("朷䈹\u0c3b\u0e3d瀿牁\u1b43㉅㍇穉ㅋ", num), 75);
				A_0.WriteAttributeString(RecordTableEnumerator.b("儷帹", num), text);
				A_0.WriteAttributeString(RecordTableEnumerator.b("嬷唹医䰽\u243fㅁⵃ㱅ⵇ", num), RecordTableEnumerator.b("\u0a37ହ\u0a3b\u0e3d瀿湁癃睅繇穉籋", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("䬷䨹䠻", num), RecordTableEnumerator.b("䴷䠹刻н㌿⅁ⱃ⍅╇⭉㽋捍㵏㭑㝓\u2455㝗⥙㍛㡝ᑟ佡ݣ॥է偩\u036b\u086dᙯ\u1b71\u1773፵䉷ᕹ\u1a7b\u187d\ue97f\ue181\ue183", num), 75.ToString());
				A_0.WriteAttributeString(RecordTableEnumerator.b("䠷䠹夻堽┿ぁ㙃⍅⑇⭉㡋❍♏㝑", num), RecordTableEnumerator.b("䴷䠹刻н㌿⅁ⱃ⍅╇⭉㽋捍㵏㭑㝓\u2455㝗⥙㍛㡝ᑟ佡ݣ॥է偩\u036b\u086dᙯ\u1b71\u1773፵䉷ᕹ\u1a7b\u187d\ue97f\ue181\ue183", num), RecordTableEnumerator.b("䰷", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("䠷嬹䠻嘽", num), RecordTableEnumerator.b("唷稹࠻總甿⹁у牅ࡇ等絋\u0e4d楏ቑ敓杕ᡗ捙ᱛ歝ᡟݡ", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("帷匹倻刽┿♁", num), RecordTableEnumerator.b("帷", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("䬷丹主儽⬿❁⁃", num), RecordTableEnumerator.b("帷", num));
				A_0.WriteStartElement(RecordTableEnumerator.b("䬷丹主儽⬿❁", num), RecordTableEnumerator.b("䴷䠹刻н㌿⅁ⱃ⍅╇⭉㽋捍㵏㭑㝓\u2455㝗⥙㍛㡝ᑟ佡ݣ॥է偩\u1a6b\u036dᱯ", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("刷唹唻倽㌿㙁㵃⩅ⵇ", num), RecordTableEnumerator.b("唷匹䠻嬽㈿", num));
				A_0.WriteEndElement();
				A_0.WriteStartElement(RecordTableEnumerator.b("帷唹主匽㔿⹁╃㕅", num), RecordTableEnumerator.b("䴷䠹刻н㌿⅁ⱃ⍅╇⭉㽋捍㵏㭑㝓\u2455㝗⥙㍛㡝ᑟ佡ݣ॥է偩\u1a6b\u036dᱯ", num));
				num3 = 0;
				num4 = spr᠙.ᜀ.Length;
				IL_025E:
				num2 = 1;
				continue;
				IL_0280:
				num2 = 4;
			}
			IL_004D:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("伷䠹唻䨽┿ぁ", num));
			IL_02BB:
			A_0.WriteEndElement();
			A_0.WriteStartElement(RecordTableEnumerator.b("䠷嬹䠻嘽", num), RecordTableEnumerator.b("䴷䠹刻н㌿⅁ⱃ⍅╇⭉㽋捍㵏㭑㝓\u2455㝗⥙㍛㡝ᑟ佡ݣ॥է偩\u1a6b\u036dᱯ", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("崷䈹䠻䰽㔿ㅁⵃ⥅♇╉❋", num), RecordTableEnumerator.b("䴷䠹刻н㌿⅁ⱃ⍅╇⭉㽋捍㵏㭑㝓\u2455㝗⥙㍛㡝ᑟ佡ݣ॥է偩\u036b\u086dᙯ\u1b71\u1773፵䉷ᕹ\u1a7b\u187d\ue97f\ue181\ue183", num), RecordTableEnumerator.b("帷", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("強䠹崻娽⤿❁⩃㉅㭇≉ⵋ㹍㕏㵑㽓", num), RecordTableEnumerator.b("䰷", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("嬷唹刻倽┿⅁ぃ㉅ㅇ㩉⥋", num), RecordTableEnumerator.b("䴷䠹刻н㌿⅁ⱃ⍅╇⭉㽋捍㵏㭑㝓\u2455㝗⥙㍛㡝ᑟ佡ݣ॥է偩\u036b\u086dᙯ\u1b71\u1773፵䉷ᕹ\u1a7b\u187d\ue97f\ue181\ue183", num), RecordTableEnumerator.b("䨷弹弻䨽", num));
			A_0.WriteEndElement();
			A_0.WriteStartElement(RecordTableEnumerator.b("吷唹弻唽", num), RecordTableEnumerator.b("䴷䠹刻н㌿⅁ⱃ⍅╇⭉㽋捍㵏㭑㝓\u2455㝗⥙㍛㡝ᑟ佡ݣ॥է偩\u036b\u086dᙯ\u1b71\u1773፵䉷ᕹ\u1a7b\u187d\ue97f\ue181\ue183", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("崷䈹䠻", num), RecordTableEnumerator.b("䴷䠹刻н㌿⅁ⱃ⍅╇⭉㽋捍㵏㭑㝓\u2455㝗⥙㍛㡝ᑟ佡ݣ॥է偩\u1a6b\u036dᱯ", num), RecordTableEnumerator.b("崷帹唻䨽", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("夷䤹䰻嬽⌿㙁㙃❅㱇⍉⍋", num), RecordTableEnumerator.b("䰷", num));
			A_0.WriteEndElement();
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x0600229A RID: 8858 RVA: 0x00135F38 File Offset: 0x00134F38
	internal new void ᜀ(XmlWriter A_0, XlsShape A_1, sprᡟ A_2, string A_3, bool A_4, RelationsCollection A_5)
	{
		int num = 18;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_015C;
			case 2:
				goto IL_0043;
			case 3:
				goto IL_0136;
			case 4:
				A_0.WriteAttributeString(RecordTableEnumerator.b("㱇⍉㡋≍㕏", num), RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹፻\u187d\ue67f\ueb81\ue783\ue385늇\ue589\uea8b\ue88d憐\uf191\uf193", num), A_3);
				num2 = 3;
				continue;
			case 5:
			{
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("ⅇ❉ⵋ⥍㕏㙑㕓≕㥗", num), RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹\u0a7b\u137d\uec7f", num));
				string text = this.ᜀ(A_1, A_2, A_4, A_5);
				A_0.WriteAttributeString(RecordTableEnumerator.b("㩇⽉⁋❍㑏", num), RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹፻\u187d\ue67f\ueb81\ue783\ue385늇\ue589\uea8b\ue88d憐\uf191\uf193", num), text);
				num2 = 6;
				continue;
			}
			case 6:
				if (A_3 != null)
				{
					num2 = 4;
					continue;
				}
				goto IL_0161;
			}
			if (A_0 == null)
			{
				num2 = 2;
			}
			else
			{
				if (true)
				{
				}
				num2 = 5;
			}
		}
		IL_0043:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_015C:
			throw new ArgumentNullException(RecordTableEnumerator.b("㭇≉ⵋ㹍㕏", num));
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㽇㡉╋㩍㕏⁑", num));
		}
		IL_0136:
		IL_0161:
		A_0.WriteEndElement();
	}

	// Token: 0x0600229B RID: 8859 RVA: 0x001360AC File Offset: 0x001350AC
	protected new virtual string ᜀ(XlsShape A_0, sprᡟ A_1, bool A_2, RelationsCollection A_3)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			Image picture;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_0074;
				case 2:
					goto IL_004D;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0093;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 4:
					if (!A_2)
					{
						num2 = 3;
						continue;
					}
					num2 = 5;
					continue;
				case 5:
					goto IL_00D5;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				XlsBitmapShape xlsBitmapShape = A_0 as XlsBitmapShape;
				picture = xlsBitmapShape.Picture;
				IL_0093:
				num2 = 4;
			}
			IL_004D:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㉀⭂⑄㝆ⱈ", num));
			IL_0074:
			ImageFormat imageFormat = ImageFormat.Png;
			goto IL_00DD;
			IL_00D5:
			imageFormat = picture.RawFormat;
			IL_00DD:
			ImageFormat imageFormat2 = imageFormat;
			sprវ sprវ = A_1.ᜋ();
			A_1.ᜋ().ᜁ(imageFormat2);
			string text = sprវ.ᜀ(picture, imageFormat2, null);
			string text2 = A_3.GenerateRelationId();
			A_3[text2] = new sprᦨ('/' + text, RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\uea84\ue186\uef88\ue28a\uee8c\uea8e햐ﲒ\uf694\ue296\uf498ﺚ\uf39c\ueb9e躠醢閤鞦龨蒪\udfac쪮\uddb0튲솴\udeb6횸햺캼ힾ\ua8c0돂뛄\ue8c6ꃈꛊ곌꣎듐", num));
			return text2;
		}
		}
	}

	// Token: 0x0600229C RID: 8860 RVA: 0x001361EC File Offset: 0x001351EC
	private new string ᜀ(XlsShape A_0, sprᡟ A_1)
	{
		int num = 4;
		if (A_0 == null)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0024;
				}
			}
			IL_0024:
			if (true)
			{
			}
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䤹吻弽〿❁", num));
		}
		return this.ᜀ(A_0, A_1, false, A_1.ᜏ());
	}

	// Token: 0x0600229E RID: 8862 RVA: 0x0013626C File Offset: 0x0013526C
	// Note: this type is marked as 'beforefieldinit'.
	static spr᠙()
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
		spr᠙.ᜀ = new string[]
		{
			RecordTableEnumerator.b("⡀╂敄⭆⁈╊⡌\u0b4e⍐㉒≔㥖祘⭚㑜❞Ѡར⥤\u0e66ݨ\u0e6a㩬ٮᕰݲᵴ坶䥸", num),
			RecordTableEnumerator.b("㉀㙂⡄杆\u0948筊浌繎煐捒", num),
			RecordTableEnumerator.b("㉀㙂⡄杆祈歊経潎ᅐ扒", num),
			RecordTableEnumerator.b("ㅀㅂ⩄⍆楈\u0b4a罌潎恐獒杔", num),
			RecordTableEnumerator.b("ㅀㅂ⩄⍆楈\u0b4a繌潎捐扒捔杖楘筚ⵜ㙞ᥠ٢।てhཪᥬݮ", num),
			RecordTableEnumerator.b("ㅀㅂ⩄⍆楈\u0b4a繌潎捐扒捔杖楘筚ⵜ㙞ᥠ٢।⽦౨ɪ੬ݮհ", num),
			RecordTableEnumerator.b("㉀㙂⡄杆\u0948筊浌罎煐扒", num),
			RecordTableEnumerator.b("ㅀㅂ⩄⍆楈\u0b4a筌潎恐獒杔", num),
			RecordTableEnumerator.b("ㅀㅂ⩄⍆楈\u0b4a穌潎捐扒捔杖楘筚ⵜ㙞ᥠ٢।てhཪᥬݮ", num),
			RecordTableEnumerator.b("㉀㙂⡄杆\u0948獊浌絎恐敒敔杖祘歚", num),
			RecordTableEnumerator.b("ㅀㅂ⩄⍆楈\u0b4a穌潎捐扒捔杖楘筚ⵜ㙞ᥠ٢।⽦౨ɪ੬ݮհ", num),
			RecordTableEnumerator.b("㉀㙂⡄杆\u0948穊経潎捐扒捔杖楘筚浜", num)
		};
	}

	// Token: 0x04001206 RID: 4614
	private new static string[] ᜀ;
}
