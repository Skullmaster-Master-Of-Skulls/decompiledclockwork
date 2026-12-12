using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Spire.CompoundFile.XLS;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Interfaces;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Parser.Biff_Records.Formula;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Charts;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.PivotTables;
using Spire.Xls.Core.Spreadsheet.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlReaders.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlSerialization;

// Token: 0x02000468 RID: 1128
internal class spr\u1B7A
{
	// Token: 0x060044AF RID: 17583 RVA: 0x0028EBF0 File Offset: 0x0028DBF0
	public spr\u1B7A(XlsWorkbook A_0)
	{
		int num = 13;
		this.ᡊ = new Dictionary<int, spr\u2175>();
		this.ᡋ = new Dictionary<int, spr\u2175>();
		this.ᡌ = new Dictionary<Type, spr\u2175>();
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(RecordTableEnumerator.b("⅂⩄⡆≈", num));
		}
		this.ᡇ = A_0;
		this.ᡈ = new FormulaUtil(this.ᡇ.AppImplementation, this.ᡇ, NumberFormatInfo.InvariantInfo, ',', ';');
		this.ᡉ = new RecordExtractor();
		this.ᡊ.Add(202, new spr\u2104());
		this.ᡊ.Add(201, new spr\u214F());
		this.ᡊ.Add(75, new spr\u22AC());
		this.ᡋ.Add(75, new spr᠙());
		this.ᡌ.Add(typeof(XlsBitmapShape), new sprᲊ());
		this.ᡌ.Add(typeof(ExcelPicture), new sprᲊ());
		this.ᡌ.Add(typeof(XlsChartShape), new spr\u21A8());
		this.ᡌ.Add(typeof(Chart), new spr\u21A8());
		this.ᡌ.Add(typeof(XlsTextBoxShape), new sprᴙ());
	}

	// Token: 0x060044B0 RID: 17584 RVA: 0x0028ED50 File Offset: 0x0028DD50
	public Dictionary<int, spr\u2175> ᜃ()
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
		return this.ᡋ;
	}

	// Token: 0x060044B1 RID: 17585 RVA: 0x0028ED94 File Offset: 0x0028DD94
	public Dictionary<int, spr\u2175> ᜄ()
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
		return this.ᡊ;
	}

	// Token: 0x060044B2 RID: 17586 RVA: 0x0028EDD8 File Offset: 0x0028DDD8
	public virtual ExcelVersion ᜀ()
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
		return ExcelVersion.Version2007;
	}

	// Token: 0x060044B3 RID: 17587 RVA: 0x0028EE14 File Offset: 0x0028DE14
	internal XlsWorksheet ᜅ()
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
		return this.ᡎ;
	}

	// Token: 0x060044B4 RID: 17588 RVA: 0x0028EE58 File Offset: 0x0028DE58
	public void ᜀ(XmlWriter A_0, IDictionary<string, string> A_1, IDictionary<string, string> A_2)
	{
		int num = 14;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_003F;
			case 1:
				goto IL_0057;
			case 2:
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 3;
				continue;
			case 3:
				if (A_2 == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_00E4;
			case 4:
				goto IL_00DF;
			}
			if (A_0 == null)
			{
				num2 = 0;
			}
			else
			{
				num2 = 2;
			}
		}
		IL_003F:
		goto IL_006D;
		IL_0057:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_006D:
			throw new ArgumentNullException(RecordTableEnumerator.b("㍃㑅ⅇ㹉⥋㱍", num));
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("❃⥅♇㹉⥋⁍\u244fᵑ≓㍕⩗⡙㕛㩝՟ᅡ", num));
		}
		IL_00DF:
		throw new ArgumentNullException(RecordTableEnumerator.b("❃⥅♇㹉⥋⁍\u244fᙑㅓさ㥗⽙せ⩝\u135f", num));
		IL_00E4:
		A_0.WriteStartDocument(true);
		A_0.WriteStartElement(RecordTableEnumerator.b("၃㽅㡇⽉㽋", num), RecordTableEnumerator.b("ⱃ㉅㱇㩉癋慍罏⅑㝓㹕㵗㝙㵛ⵝ也ൡᑣ\u0365٧ቩūɭᙯᵱٳ᭵\u1977\u0e79\u0f7b偽\uef7f\uf081\ue383ꦅ\uf887\ueb89\uef8b\ue58d\uf18f\uf591\uf193릕ꪗꪙ겛ꢝ辟송쮣좥\udca7쾩슫\udaad鶯욱춳욵\uddb7즹", num));
		this.ᜀ(A_0, A_1, RecordTableEnumerator.b("C⍅⹇⭉㥋≍\u244f", num), RecordTableEnumerator.b("Ń㹅㱇⽉≋㵍㥏㵑㩓", num), RecordTableEnumerator.b("\u0743⥅♇㹉⥋⁍\u244f\u0651ⵓ♕㵗", num), null);
		this.ᜀ(A_0, A_2, RecordTableEnumerator.b("\u0b43ぅⵇ㡉㹋❍㑏㝑", num), RecordTableEnumerator.b("ᑃ❅㩇㹉ɋ⽍㵏㝑", num), RecordTableEnumerator.b("\u0743⥅♇㹉⥋⁍\u244f\u0651ⵓ♕㵗", num), new spr\u23DF());
		A_0.WriteEndElement();
	}

	// Token: 0x060044B5 RID: 17589 RVA: 0x0028EFE4 File Offset: 0x0028DFE4
	public void ᜀ(XmlWriter A_0, Stream A_1, Stream A_2, List<Dictionary<string, string>> A_3, RelationsCollection A_4, Dictionary<XlsPivotCache, string> A_5, Stream A_6)
	{
		int num = 19;
		if (A_0 == null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0050;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㹈㥊\u244c㭎㑐⅒", num));
		}
		IL_0050:
		A_0.WriteStartElement(RecordTableEnumerator.b("㹈⑊㽌\u244e㍐㱒㩔㱖", num), RecordTableEnumerator.b("ⅈ㽊㥌㽎歐籒穔\u2456㩘㍚㡜㉞`\u1062䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280궂\uea84\uf586\uee88ꒊﺌﾎ\ue390\uf692\uf494\uf396\uea98\uf39a\uf89c爵햠캢즤袦鮨鮪鶬馮麰\udeb2풴\udeb6ힸ", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("ㅈ♊⅌ⅎ≐", num), RecordTableEnumerator.b("㭈", num), null, RecordTableEnumerator.b("ⅈ㽊㥌㽎歐籒穔\u2456㩘㍚㡜㉞`\u1062䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280궂\uea84\uf586\uee88ꒊ\ue28c\ue98e\uf790朗\uf694\uf296\udd98\uf49aﺜ\uea9e철욢쮤펦蚨馪鶬龮螰鲲잴튶햸\udaba즼횾껀귂뛄꿆ꃈ믊뻌", num));
		this.ᜀ(A_0, this.ᡇ.DataHolder.\u171B());
		this.ᜌ(A_0);
		this.ᜋ(A_0);
		this.ᜀ(A_0, A_3);
		this.ᜇ(A_0);
		this.ᜀ(A_0, A_6);
		this.ᜀ(A_0, A_4);
		this.ᜑ(A_0);
		this.ᜍ(A_0);
		this.ᜀ(A_0, A_5, A_4);
		this.ᜀ(A_0, A_2);
		A_0.WriteEndElement();
	}

	// Token: 0x060044B6 RID: 17590 RVA: 0x0028F104 File Offset: 0x0028E104
	private void ᜍ(XmlWriter A_0)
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
		A_0.WriteStartElement(RecordTableEnumerator.b("≀≂⥄⑆᥈㥊", num));
		bool flag = !this.ᡇ.IsDisplayPrecision;
		spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("❀㙂⥄⭆᥈㥊⡌ⱎ㡐⁒㱔㡖㝘", num), flag, !flag);
		A_0.WriteAttributeString(RecordTableEnumerator.b("≀≂⥄⑆H⽊", num), this.ᡇ.DataHolder.\u1719());
		A_0.WriteEndElement();
	}

	// Token: 0x060044B7 RID: 17591 RVA: 0x0028F1B0 File Offset: 0x0028E1B0
	private void ᜌ(XmlWriter A_0)
	{
		int num = 9;
		for (;;)
		{
			bool date = this.ᡇ.Date1904;
			A_0.WriteStartElement(RecordTableEnumerator.b("䠾⹀ㅂ⹄╆♈⑊♌\u1f4e⍐", num));
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("嬾\u2040㝂⁄癆灈筊祌", num), this.ᡇ.Date1904, false);
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.ᡇ.CodeName != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_00D6;
				case 1:
					goto IL_00D4;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						A_0.WriteAttributeString(RecordTableEnumerator.b("尾⹀❂⁄\u0946⡈♊⡌", num), this.ᡇ.CodeName);
						num2 = 1;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_00D4:
		IL_00D6:
		A_0.WriteEndElement();
	}

	// Token: 0x060044B8 RID: 17592 RVA: 0x0028F29C File Offset: 0x0028E29C
	private void ᜀ(XmlWriter A_0, Dictionary<XlsPivotCache, string> A_1, RelationsCollection A_2)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			for (;;)
			{
				XlsPivotCachesCollection xlsPivotCachesCollection;
				int num3;
				int num5;
				Dictionary<string, string>.Enumerator enumerator2;
				sprវ sprវ;
				switch (num2)
				{
				case 0:
					if (xlsPivotCachesCollection == null)
					{
						num2 = 17;
						continue;
					}
					num2 = 1;
					continue;
				case 1:
					num3 = xlsPivotCachesCollection.Count;
					goto IL_02B0;
				case 3:
					try
					{
						num2 = 3;
						for (;;)
						{
							string text;
							string text2;
							int num4;
							switch (num2)
							{
							case 0:
								goto IL_0228;
							case 1:
							{
								IEnumerator<XlsPivotCache> enumerator;
								if (!enumerator.MoveNext())
								{
									num2 = 6;
									continue;
								}
								XlsPivotCache xlsPivotCache = enumerator.Current;
								text = A_1[xlsPivotCache];
								text2 = A_2.GenerateRelationId();
								num2 = 2;
								continue;
							}
							case 2:
							{
								if (this.ᡇ.Options == ExcelParseOptions.DoNotParsePivotTable)
								{
									num2 = 4;
									continue;
								}
								XlsPivotCache xlsPivotCache;
								num4 = xlsPivotCache.Index + 1;
								num2 = 8;
								continue;
							}
							case 4:
							{
								XlsPivotCache xlsPivotCache;
								num4 = xlsPivotCache.Index;
								num2 = 7;
								continue;
							}
							case 6:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_01B7;
								default:
									if (false)
									{
									}
									num2 = 0;
									continue;
								}
								break;
							case 7:
								goto IL_01B7;
							case 8:
								goto IL_01B9;
							}
							IL_0123:
							num2 = 1;
							continue;
							goto IL_0123;
							IL_01B9:
							this.ᜁ(A_0, num4.ToString(), text2);
							A_2[text2] = new sprᦨ('/' + text, RecordTableEnumerator.b("帵䰷丹䰻н漿流㝃╅⁇⽉⅋⽍⍏籑㭓♕㵗㑙\u245b㍝\u0c5fѡ\u0b63ᑥէ୩ᡫᵭ幯ᵱٳᅵ坷ᕹ\u1a7b\u187d\ue97f\ue181\ue183슅\ue787\ue989曆\ue38d\uf58fﲑ\ue093릕ꪗꪙ겛ꢝ辟킡솣쪥즧\udea9얫솭\udeaf솱\udcb3\udfb5좷즹鎻캽\ua9bf듁ꯃ닅诇ꯉ꿋ꛍ뗏雑뇓냕뇗듙뗛ꫝ觟跡諣", num));
							num2 = 5;
							continue;
							IL_01B7:
							goto IL_01B9;
						}
						IL_0228:
						goto IL_0406;
					}
					finally
					{
						num2 = 2;
						for (;;)
						{
							IEnumerator<XlsPivotCache> enumerator;
							switch (num2)
							{
							case 0:
								goto IL_026A;
							case 1:
								enumerator.Dispose();
								num2 = 0;
								continue;
							}
							if (enumerator == null)
							{
								break;
							}
							num2 = 1;
						}
						IL_026A:;
					}
					goto IL_026D;
				case 4:
					if (true)
					{
					}
					if (A_2 == null)
					{
						num2 = 12;
						continue;
					}
					goto IL_026D;
				case 5:
					if (num5 <= 0)
					{
						num2 = 15;
						continue;
					}
					goto IL_03CA;
				case 6:
				{
					IEnumerator<XlsPivotCache> enumerator = xlsPivotCachesCollection.GetEnumerator();
					num2 = 3;
					continue;
				}
				case 7:
					try
					{
						num2 = 4;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								num2 = 2;
								continue;
							case 2:
								goto IL_0357;
							case 3:
							{
								if (!enumerator2.MoveNext())
								{
									num2 = 0;
									continue;
								}
								KeyValuePair<string, string> keyValuePair = enumerator2.Current;
								this.ᜁ(A_0, keyValuePair.Key, keyValuePair.Value);
								num2 = 1;
								continue;
							}
							}
							IL_0331:
							num2 = 3;
							continue;
							goto IL_0331;
						}
						IL_0357:
						goto IL_037B;
					}
					finally
					{
						((IDisposable)enumerator2).Dispose();
					}
					goto IL_0367;
					IL_037B:
					num2 = 11;
					continue;
				case 8:
					goto IL_0438;
				case 9:
					if (sprវ.ᜢ().Count > 0)
					{
						num2 = 14;
						continue;
					}
					return;
				case 10:
					goto IL_0418;
				case 11:
					if (num5 > 0)
					{
						num2 = 6;
						continue;
					}
					goto IL_0406;
				case 12:
					goto IL_00E9;
				case 13:
					goto IL_0084;
				case 14:
					goto IL_03CA;
				case 15:
					num2 = 9;
					continue;
				case 16:
					num3 = 0;
					goto IL_02B0;
				case 17:
					num2 = 16;
					continue;
				case 18:
					if (A_1 == null)
					{
						num2 = 8;
						continue;
					}
					num2 = 4;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 13;
					continue;
				}
				num2 = 18;
				continue;
				IL_026D:
				xlsPivotCachesCollection = this.ᡇ.PivotCaches;
				num2 = 0;
				continue;
				IL_02B0:
				num5 = num3;
				sprវ = this.ᡇ.DataHolder;
				num2 = 5;
				continue;
				IL_03CA:
				A_0.WriteStartElement(RecordTableEnumerator.b("䘵儷䰹医䨽\u033f⍁❃⹅ⵇ㥉", num));
				enumerator2 = sprវ.ᜢ().GetEnumerator();
				num2 = 7;
				continue;
				IL_0406:
				A_0.WriteEndElement();
				num2 = 10;
			}
			IL_0084:
			goto IL_0367;
			IL_00E9:
			throw new ArgumentNullException(RecordTableEnumerator.b("䐵崷嘹崻䨽⤿ⵁ⩃㕅", num));
			IL_0367:
			throw new ArgumentNullException(RecordTableEnumerator.b("䄵䨷匹䠻嬽㈿", num));
			IL_0418:
			return;
			IL_0438:
			throw new ArgumentNullException(RecordTableEnumerator.b("唵夷夹吻嬽ؿ⭁⡃⍅㭇", num));
		}
		}
	}

	// Token: 0x060044B9 RID: 17593 RVA: 0x0028F734 File Offset: 0x0028E734
	private void ᜁ(XmlWriter A_0, string A_1, string A_2)
	{
		int num = 8;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		A_0.WriteStartElement(RecordTableEnumerator.b("丽⤿㑁⭃㉅\u0b47⭉⽋♍㕏", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("崽ℿ⅁ⱃ⍅Ň⹉", num), A_1);
		A_0.WriteAttributeString(RecordTableEnumerator.b("圽\u243f", num), RecordTableEnumerator.b("嘽㐿㙁㑃籅杇敉㽋ⵍ㡏㝑㥓㝕⭗瑙㍛⹝՟ౡᱣ\u0b65ѧ౩\u036bᱭᵯ፱sյ噷ᕹ\u0e7b\u197d꽿\ued81\ue283\ue085\ue187\ue989\ue98b쪍ﾏ\uf191\ue193ﮕﶗ\uf499\ue89b놝銟銡钣邥螧\ud8a9즫슭톯욱\uddb3\ud9b5횷즹풻ힽ낿뇁", num), A_2);
		A_0.WriteEndElement();
	}

	// Token: 0x060044BA RID: 17594 RVA: 0x0028F7CC File Offset: 0x0028E7CC
	private void ᜀ(XmlWriter A_0, FileVersion A_1)
	{
		int num = 15;
		for (;;)
		{
			if (true)
			{
			}
			A_0.WriteStartElement(RecordTableEnumerator.b("⍄⹆╈⹊ᭌ⩎⍐⁒㱔㡖㝘", num));
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_018E;
				case 1:
					A_0.WriteAttributeString(RecordTableEnumerator.b("♄⡆ⵈ⹊\u034c⹎㱐㙒", num), A_1.CodeName);
					num2 = 8;
					continue;
				case 2:
					if (A_1.ApplicationName != null)
					{
						num2 = 11;
						continue;
					}
					goto IL_00D4;
				case 3:
					goto IL_00D4;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01F1;
					}
					if (false)
					{
					}
					A_0.WriteAttributeString(RecordTableEnumerator.b("⥄⡆㹈⹊㹌㭎ᑐ㝒㱔⍖㱘㽚", num), A_1.LowestEdited);
					num2 = 7;
					continue;
				case 5:
					A_0.WriteAttributeString(RecordTableEnumerator.b("⥄♆㩈㽊ࡌ⭎㡐❒ご㍖", num), A_1.LastEdited);
					goto IL_01F1;
				case 6:
					if (A_1.LowestEdited != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_0144;
				case 7:
					goto IL_0144;
				case 8:
					goto IL_018C;
				case 9:
					if (A_1.CodeName != null)
					{
						num2 = 1;
						continue;
					}
					goto IL_01FE;
				case 10:
					if (A_1.LastEdited != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_018E;
				case 11:
					A_0.WriteAttributeString(RecordTableEnumerator.b("⑄㝆㥈Պⱌ≎㑐", num), A_1.ApplicationName);
					num2 = 3;
					continue;
				case 12:
					goto IL_00FA;
				case 13:
					A_0.WriteAttributeString(RecordTableEnumerator.b("㝄㉆㥈\u094a㡌♎㵐㝒", num), A_1.BuildVersion);
					num2 = 12;
					continue;
				case 14:
					if (A_1.BuildVersion != null)
					{
						num2 = 13;
						continue;
					}
					goto IL_00FA;
				}
				break;
				IL_00D4:
				num2 = 10;
				continue;
				IL_00FA:
				num2 = 9;
				continue;
				IL_0144:
				num2 = 14;
				continue;
				IL_018E:
				num2 = 6;
				continue;
				IL_01F1:
				num2 = 0;
			}
		}
		IL_018C:
		IL_01FE:
		A_0.WriteEndElement();
	}

	// Token: 0x060044BB RID: 17595 RVA: 0x0028F9E0 File Offset: 0x0028E9E0
	private void ᜋ(XmlWriter A_0)
	{
		int num = 3;
		int num2 = 5;
		for (;;)
		{
			spr\u24C3 spr_u24C;
			switch (num2)
			{
			case 0:
				if (this.ᡇ.IsCellProtection)
				{
					num2 = 10;
					continue;
				}
				return;
			case 1:
				num2 = 0;
				continue;
			case 2:
			{
				ushort num3 = spr_u24C.ᜀ();
				num2 = 8;
				continue;
			}
			case 3:
				A_0.WriteAttributeString(RecordTableEnumerator.b("丸吺似吾⍀ⱂ⩄ⱆ᥈⩊㹌㱎♐㱒❔㍖", num), spr_u24C.ᜀ().ToString(RecordTableEnumerator.b("愸༺", num)));
				num2 = 11;
				continue;
			case 4:
				if (!this.ᡇ.IsWindowProtection)
				{
					num2 = 1;
					continue;
				}
				goto IL_007B;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A3;
				default:
					goto IL_015C;
				}
				break;
			case 7:
				if (spr_u24C != null)
				{
					num2 = 2;
					continue;
				}
				goto IL_00F0;
			case 8:
			{
				ushort num3;
				if (num3 != 0)
				{
					num2 = 3;
					continue;
				}
				goto IL_00F0;
			}
			case 9:
				goto IL_0141;
			case 10:
				goto IL_007B;
			case 11:
				goto IL_00F0;
			}
			if (A_0 == null)
			{
				num2 = 6;
				continue;
			}
			num2 = 4;
			continue;
			IL_00A3:
			num2 = 7;
			continue;
			IL_007B:
			if (true)
			{
			}
			A_0.WriteStartElement(RecordTableEnumerator.b("丸吺似吾⍀ⱂ⩄ⱆ᥈㥊≌㭎㑐げ⅔㹖㙘㕚", num));
			spr_u24C = this.ᡇ.Password;
			goto IL_00A3;
			IL_00F0:
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("唸吺帼吾ቀ㝂㝄㉆⩈㽊㡌㵎㑐", num), this.ᡇ.IsCellProtection, false);
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("唸吺帼吾ᙀ⩂⭄⍆♈㱊㹌", num), this.ᡇ.IsWindowProtection, false);
			A_0.WriteEndElement();
			num2 = 9;
		}
		IL_0141:
		return;
		IL_015C:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("丸䤺吼䬾⑀ㅂ", num));
	}

	// Token: 0x060044BC RID: 17596 RVA: 0x0028FBCC File Offset: 0x0028EBCC
	public void ᜀ(XmlWriter A_0, spr\u1FBC A_1)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 10;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					List<Rectangle> list;
					if (list != null)
					{
						num2 = 9;
						continue;
					}
					return;
				}
				case 1:
					goto IL_011D;
				case 2:
					goto IL_017D;
				case 3:
				{
					int num3;
					int count;
					if (num3 >= count)
					{
						num2 = 7;
						continue;
					}
					List<Rectangle> list;
					Rectangle rectangle = list[num3];
					spr\u25A6.ᜀ ᜀ = A_1.ᜄ(rectangle);
					A_0.WriteStartElement(RecordTableEnumerator.b("⭅ⵇ㡉⭋⭍ፏ㝑㡓㩕", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("㑅ⵇⱉ", num), this.ᜀ(ᜀ));
					A_0.WriteEndElement();
					num3++;
					num2 = 2;
					continue;
				}
				case 4:
				{
					List<Rectangle> list;
					if (list.Count == 0)
					{
						num2 = 5;
						continue;
					}
					int count = list.Count;
					A_0.WriteStartElement(RecordTableEnumerator.b("⭅ⵇ㡉⭋⭍ፏ㝑㡓㩕⭗", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("╅❇㽉≋㩍", num), count.ToString());
					int num3 = 0;
					num2 = 8;
					continue;
				}
				case 5:
					goto IL_00FD;
				case 6:
				{
					if (A_0 == null)
					{
						num2 = 1;
						continue;
					}
					List<Rectangle> list = A_1.ᜄ();
					num2 = 0;
					continue;
				}
				case 7:
					goto IL_0199;
				case 8:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00FD;
					default:
						if (false)
						{
						}
						goto IL_017D;
					}
					break;
				case 9:
					num2 = 4;
					continue;
				case 11:
					return;
				}
				if (A_1 == null)
				{
					num2 = 11;
					continue;
				}
				num2 = 6;
				continue;
				IL_017D:
				num2 = 3;
			}
			return;
			IL_00FD:
			return;
			IL_011D:
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅅ㩇⍉㡋⭍≏", num));
			IL_0199:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x060044BD RID: 17597 RVA: 0x0028FDC0 File Offset: 0x0028EDC0
	public void ᜑ(XmlWriter A_0)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			for (;;)
			{
				sprឦ sprឦ;
				int num3;
				int num4;
				int num5;
				switch (num2)
				{
				case 0:
					return;
				case 1:
					sprឦ.ᜆ();
					A_0.WriteStartElement(RecordTableEnumerator.b("嬾⑀╂ⱄ⥆ⱈ⽊\u034c⹎㱐㙒♔", num));
					num3 = 0;
					num2 = 14;
					continue;
				case 2:
					IL_0020:
					break;
				case 3:
					num4 = 0;
					goto IL_0237;
				case 4:
					num2 = 3;
					continue;
				case 5:
					num2 = 18;
					continue;
				case 6:
					num4 = sprឦ.ᜊ();
					goto IL_0237;
				case 7:
					goto IL_01D7;
				case 8:
				{
					XlsName xlsName;
					this.ᜀ(A_0, xlsName);
					num2 = 7;
					continue;
				}
				case 9:
				{
					XlsName xlsName;
					if (xlsName.Name != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_01D7;
				}
				case 10:
				{
					XlsName xlsName;
					if (!xlsName.Record.ᜉ())
					{
						num2 = 8;
						continue;
					}
					goto IL_01D7;
				}
				case 11:
				{
					if (num3 >= num5)
					{
						num2 = 19;
						continue;
					}
					XlsName xlsName = (XlsName)sprឦ.ᜁ(num3);
					num2 = 9;
					continue;
				}
				case 12:
					if (num5 > 0)
					{
						num2 = 1;
						continue;
					}
					return;
				case 13:
					goto IL_00EA;
				case 14:
					goto IL_00EA;
				case 15:
					goto IL_0088;
				case 16:
					if (sprឦ == null)
					{
						num2 = 4;
						continue;
					}
					num2 = 6;
					continue;
				case 17:
					num2 = 10;
					continue;
				case 18:
				{
					XlsName xlsName;
					if (xlsName.Name.IndexOf('[') == -1)
					{
						num2 = 17;
						continue;
					}
					goto IL_01D7;
				}
				case 19:
					A_0.WriteEndElement();
					num2 = 0;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 15;
					continue;
				}
				sprឦ = this.ᡇ.InnerNamesColection;
				num2 = 16;
				continue;
				IL_00EA:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0020;
				default:
					if (false)
					{
					}
					num2 = 11;
					continue;
				}
				IL_01D7:
				num3++;
				num2 = 13;
				continue;
				IL_0237:
				num5 = num4;
				num2 = 12;
			}
			IL_0088:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠾㍀⩂ㅄ≆㭈", num));
		}
		}
	}

	// Token: 0x060044BE RID: 17598 RVA: 0x00290028 File Offset: 0x0028F028
	public Dictionary<int, int> ᜀ(XmlWriter A_0, ref Stream A_1)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			int num2 = 8;
			Dictionary<int, int> dictionary2;
			for (;;)
			{
				Stream stream;
				int num3;
				int count;
				XlsWorksheetsCollection innerWorksheets;
				int num4;
				switch (num2)
				{
				case 0:
					goto IL_0069;
				case 1:
					stream.Position = 0L;
					ShapeParser.WriteNodeFromStream(A_0, stream, true);
					num2 = 7;
					continue;
				case 2:
					if (A_1 != null)
					{
						num2 = 6;
						continue;
					}
					goto IL_02BA;
				case 3:
					if (this.ᡇ.DataHolder.ᜏ() != -2147483648)
					{
						num2 = 10;
						continue;
					}
					goto IL_0265;
				case 4:
				{
					if (num3 >= count)
					{
						num2 = 9;
						continue;
					}
					XlsWorksheet xlsWorksheet = (XlsWorksheet)innerWorksheets[num3];
					XlsWorksheetConditionalFormats conditionalFormats = xlsWorksheet.ConditionalFormats;
					Stream stream2 = this.ᜀ(ref A_1, conditionalFormats, ref num4);
					this.ᡍ.Add(stream2);
					num3++;
					num2 = 12;
					continue;
				}
				case 5:
					if (stream != null)
					{
						num2 = 1;
						continue;
					}
					goto IL_0326;
				case 6:
					goto IL_02F2;
				case 7:
					goto IL_024C;
				case 9:
					goto IL_0265;
				case 10:
					goto IL_02BA;
				case 11:
					goto IL_006E;
				case 12:
					goto IL_006E;
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				A_0.WriteStartDocument(true);
				A_0.WriteStartElement(RecordTableEnumerator.b("㉀㝂㱄⭆ⱈᡊ╌⩎㑐❒", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\uf684\uf786ﮈ\uee8a\uec8c\ueb8e\ue290ﮒ\uf094\uf296\ued98\uf69a\uf19c낞鎠鎢閤醦蚨욪첬욮\udfb0", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("㥀⹂⥄⥆㩈", num), RecordTableEnumerator.b("ⱀ⁂", num), null, RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue884\ue686ﮈ\ue08a\uf88cﾎ벐\uf092杖殺\ue998漢\ue99c\uf69e쎠쪢즤캦\udda8튪芬鶮膰莲莴", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("ࡀ⑂⭄⡆㭈⩊⽌⍎㑐", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue884\ue686ﮈ\ue08a\uf88cﾎ벐\uf092杖殺\ue998漢\ue99c\uf69e쎠쪢즤캦\udda8튪芬鶮膰莲莴", num), RecordTableEnumerator.b("㥀牂煄♆⩈", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("㥀⹂⥄⥆㩈", num), RecordTableEnumerator.b("㥀牂煄♆⩈", num), null, RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜㉞ࡠbᝤࡦ\u1a68Ѫ୬\u1b6e彰\u1072\u1a74\u1a76噸ᑺ᭼\u197e\ue880\ue082\ue084ꢆ愈ﮊﾌ\uea8e\uf090\uf792\ue694ﾖﲘﺚ\ue99c\uf29e춠貢鞤鞦馨銪芬隮麰튲횴", num));
				this.ᜅ(A_0);
				this.ᜆ(A_0);
				int[] array = this.ᜄ(A_0);
				int[] array2 = this.ᜃ(A_0);
				sprᢖ sprᢖ = this.ᡇ.InnerExtFormats;
				int count2 = sprᢖ.Count;
				Dictionary<int, int> dictionary = this.ᜀ(A_0, array, array2);
				dictionary2 = this.ᜀ(A_0, array, array2, dictionary);
				this.ᜀ(A_0, dictionary);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_02F2;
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
				IL_006E:
				num2 = 4;
				continue;
				IL_0265:
				this.ᜀ(A_0, A_1);
				this.ᜀ(A_0, this.ᡇ.CustomTableStylesStream);
				this.ᜂ(A_0);
				stream = this.ᡇ.DataHolder.\u1712();
				num2 = 5;
				continue;
				IL_02BA:
				this.ᡍ = new List<Stream>();
				innerWorksheets = this.ᡇ.InnerWorksheets;
				num4 = 0;
				num3 = 0;
				count = innerWorksheets.Count;
				num2 = 11;
				continue;
				IL_02F2:
				num2 = 3;
			}
			IL_0069:
			throw new ArgumentNullException(RecordTableEnumerator.b("㙀ㅂⱄ㍆ⱈ㥊", num));
			IL_024C:
			IL_0326:
			A_0.WriteEndElement();
			return dictionary2;
		}
		}
	}

	// Token: 0x060044BF RID: 17599 RVA: 0x00290364 File Offset: 0x0028F364
	public void ᜁ(XmlWriter A_0, RelationsCollection A_1)
	{
		int num = 1;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				if (A_1.Count == 0)
				{
					num2 = 3;
					continue;
				}
				A_0.WriteStartDocument(true);
				A_0.WriteStartElement(RecordTableEnumerator.b("收尸场尼䬾⡀ⱂ⭄㑆ⅈ≊㵌㱎", num), RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㙄⑆ⅈ⹊⁌⹎≐絒㩔❖㱘㕚╜㉞ൠբ\u0a64ᕦѨ੪ᥬᱮ彰ᱲݴၶ噸\u0b7aᱼ᱾\uea80\ue282\ue284\ue286Ꚉ릊붌뾎Ꞑ벒\ue794\uf296\uf598漢\ue99c\uf69e캠춢횤쾦삨\udbaa\udeac", num));
				IEnumerator enumerator = A_1.GetEnumerator();
				num2 = 4;
				continue;
			}
			case 1:
				if (A_1 != null)
				{
					num2 = 2;
					continue;
				}
				return;
			case 2:
				goto IL_0193;
			case 3:
				goto IL_01B4;
			case 4:
				try
				{
					num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 1:
							goto IL_0131;
						case 2:
						{
							IEnumerator enumerator;
							if (!enumerator.MoveNext())
							{
								num2 = 4;
								continue;
							}
							KeyValuePair<string, sprᦨ> keyValuePair = (KeyValuePair<string, sprᦨ>)enumerator.Current;
							this.ᜀ(A_0, keyValuePair.Key, keyValuePair.Value);
							num2 = 3;
							continue;
						}
						case 4:
							num2 = 1;
							continue;
						}
						IL_00E4:
						num2 = 2;
						continue;
						goto IL_00E4;
					}
					IL_0131:
					goto IL_01B9;
				}
				finally
				{
					for (;;)
					{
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
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
								num2 = 0;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										if (disposable != null)
										{
											num2 = 2;
											continue;
										}
										goto IL_0192;
									case 1:
										goto IL_0190;
									case 2:
										disposable.Dispose();
										num2 = 1;
										continue;
									}
									break;
								}
								break;
							}
							}
						}
					}
					IL_0190:
					IL_0192:;
				}
				goto IL_0193;
			case 5:
				if (true)
				{
				}
				break;
			case 6:
				goto IL_0048;
			}
			if (A_0 == null)
			{
				num2 = 6;
				continue;
			}
			num2 = 1;
			continue;
			IL_0193:
			num2 = 0;
		}
		IL_0048:
		throw new ArgumentNullException(RecordTableEnumerator.b("䀶䬸刺䤼娾㍀", num));
		IL_01B4:
		return;
		IL_01B9:
		A_0.WriteEndElement();
	}

	// Token: 0x060044C0 RID: 17600 RVA: 0x00290540 File Offset: 0x0028F540
	public void ᜀ(XmlWriter A_0, XlsWorksheet A_1, Stream A_2, Stream A_3, Dictionary<int, int> A_4)
	{
		int num = 3;
		int num2 = 35;
		for (;;)
		{
			Stream stream;
			switch (num2)
			{
			case 0:
				goto IL_011E;
			case 1:
				A_0.WriteAttributeString(RecordTableEnumerator.b("崸帺嬼帾㑀⽂ㅄц♈❊ᩌ♎㕐❒㵔", num), XmlConvert.ToString(A_1.DefaultColumnWidth));
				num2 = 7;
				continue;
			case 2:
				if (A_3.Length == 0L)
				{
					num2 = 28;
					continue;
				}
				num2 = 14;
				continue;
			case 3:
				if (A_1.SparklineGroups.Count > 0)
				{
					if (true)
					{
					}
					num2 = 9;
					continue;
				}
				goto IL_06F4;
			case 4:
				if (A_3 != null)
				{
					num2 = 26;
					continue;
				}
				goto IL_0241;
			case 5:
				goto IL_0681;
			case 6:
				if (A_1.CustomHeight)
				{
					num2 = 34;
					continue;
				}
				goto IL_0504;
			case 7:
				goto IL_0455;
			case 8:
				goto IL_0576;
			case 9:
			{
				spr\u1CC3 spr_u1CC = new spr\u1CC3(this.ᡇ);
				spr_u1CC.ᜁ(A_0, A_1);
				num2 = 13;
				continue;
			}
			case 10:
				if (A_1.DefaultColumnWidth != 8.43)
				{
					num2 = 1;
					continue;
				}
				goto IL_0455;
			case 11:
				goto IL_059C;
			case 12:
				goto IL_00D1;
			case 13:
				goto IL_03FE;
			case 14:
				stream = A_3;
				goto IL_02C1;
			case 15:
				if (A_1.Version == ExcelVersion.Version2010)
				{
					num2 = 36;
					continue;
				}
				goto IL_06F4;
			case 16:
				if (this.ᡎ.IsZeroHeight)
				{
					num2 = 31;
					continue;
				}
				goto IL_059C;
			case 17:
				goto IL_00FC;
			case 18:
				goto IL_064D;
			case 19:
				A_0.WriteAttributeString(RecordTableEnumerator.b("嘸为䤼匾⡀ⵂ⁄\u0b46ⱈ㵊⡌⍎ቐ㱒㥔", num), XmlConvert.ToString(A_1.OutlineLevelColumn));
				num2 = 39;
				continue;
			case 20:
				if (A_1 == null)
				{
					num2 = 18;
					continue;
				}
				num2 = 37;
				continue;
			case 21:
				if (A_1.OutlineLevelRow > 0)
				{
					num2 = 30;
					continue;
				}
				goto IL_00FC;
			case 22:
				stream = this.ᜀ(A_1.Index);
				goto IL_02C1;
			case 23:
				goto IL_0276;
			case 24:
				goto IL_00D6;
			case 25:
				A_0.WriteAttributeString(RecordTableEnumerator.b("䴸区吼尾⩀ł⩄㍆㵈⑊⁌", num), XmlConvert.ToString(true));
				num2 = 5;
				continue;
			case 26:
				num2 = 2;
				continue;
			case 27:
				if (A_1.OutlineLevelColumn > 0)
				{
					num2 = 19;
					continue;
				}
				goto IL_060A;
			case 28:
				goto IL_0241;
			case 29:
				if (A_1.BaseColumnWidth != 8)
				{
					num2 = 0;
					continue;
				}
				goto IL_0576;
			case 30:
				A_0.WriteAttributeString(RecordTableEnumerator.b("嘸为䤼匾⡀ⵂ⁄\u0b46ⱈ㵊⡌⍎\u0350㱒≔", num), XmlConvert.ToString(A_1.OutlineLevelRow));
				num2 = 17;
				continue;
			case 31:
				A_0.WriteAttributeString(RecordTableEnumerator.b("䌸帺似倾\u0940♂ⱄ⁆ⅈ㽊", num), XmlConvert.ToString(true));
				num2 = 11;
				continue;
			case 32:
				goto IL_0504;
			case 33:
				if (A_1.IsThickBottom)
				{
					num2 = 25;
					continue;
				}
				goto IL_0681;
			case 34:
				A_0.WriteAttributeString(RecordTableEnumerator.b("娸为丼䬾⹀⹂\u0d44≆⁈ⱊ╌㭎", num), XmlConvert.ToString(true));
				num2 = 32;
				continue;
			case 36:
				num2 = 3;
				continue;
			case 37:
				if (A_2 == null)
				{
					num2 = 23;
					continue;
				}
				this.ᡎ = A_1;
				A_0.WriteStartDocument(true);
				A_0.WriteStartElement(RecordTableEnumerator.b("丸吺似吾㉀⭂⁄≆㵈", num), RecordTableEnumerator.b("儸伺䤼伾筀求橄㑆⩈⍊⡌≎ぐ⁒答㡖⥘㹚㍜❞ౠར\u0364ࡦ᭨٪౬\u1b6eɰ嵲\u1a74նṸ呺\u0e7c\u0f7e\uf380\ue682\ue484\ue386愈\ue38a\ue88c\uea8e\ue590ﺒ璉뢖ꮘꮚ궜ꦞ躠캢쒤캦잨", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("䄸嘺儼儾㉀", num), RecordTableEnumerator.b("䬸", num), null, RecordTableEnumerator.b("儸伺䤼伾筀求橄㑆⩈⍊⡌≎ぐ⁒答㡖⥘㹚㍜❞ౠར\u0364ࡦ᭨٪౬\u1b6eɰ嵲\u1a74նṸ呺ቼ\u197e\ue780\uea82\ue684\ue286춈\ue48a\uee8c搜ﲐ\uf692ﮔ\ue396뚘ꦚ궜꾞鞠貢\ud7a4슦얨쪪\ud9ac욮\udeb0\uddb2운\udfb6킸쮺캼", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("䄸嘺儼儾㉀", num), RecordTableEnumerator.b("䄸\u0a3a\u093c", num), null, RecordTableEnumerator.b("儸伺䤼伾筀求橄㑆⩈⍊⡌≎ぐ⁒答㩖じ㡚⽜ぞበ\u0c62\u0364፦䝨ࡪɬɮ幰ᱲ፴ᅶၸ\u187a\u187c偾\uf280\uf382\uf784\ue286\ue888\uef8aﺌ\ue78e\uf490\uf692\ue194殺\uf598뒚꾜꾞醠骢誤麦蚨욪첬욮\udfb0", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("䄸嘺儼儾㉀", num), RecordTableEnumerator.b("吸堺", num), null, RecordTableEnumerator.b("儸伺䤼伾筀求橄㑆⩈⍊⡌≎ぐ⁒答㡖⥘㹚㍜❞ౠར\u0364ࡦ᭨٪౬\u1b6eɰ嵲\u1a74նṸ呺ၼṾ\uf380\ue882\uf084\uf786ꒈ\ue88a\ue28c\ue28e\ue190\uf292\ue194ﺖﮘ\uf29a\uf19c\uf69e햠\udaa2誤閦馨鮪鮬", num));
				this.ᜂ(A_0, A_1);
				this.ᜇ(A_0, A_1);
				this.ᜆ(A_0, A_1);
				A_0.WriteStartElement(RecordTableEnumerator.b("䨸区堼娾㕀Ղ⩄㕆⑈⩊㥌\u1f4e⍐", num));
				num2 = 10;
				continue;
			case 38:
				if (A_1.IsThickTop)
				{
					num2 = 40;
					continue;
				}
				goto IL_00D6;
			case 39:
				goto IL_060A;
			case 40:
				A_0.WriteAttributeString(RecordTableEnumerator.b("䴸区吼尾⩀ᝂ⩄㝆", num), XmlConvert.ToString(true));
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_011E;
				default:
					if (false)
					{
					}
					num2 = 24;
					continue;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 12;
				continue;
			}
			num2 = 20;
			continue;
			IL_00D6:
			num2 = 33;
			continue;
			IL_00FC:
			num2 = 29;
			continue;
			IL_011E:
			A_0.WriteAttributeString(RecordTableEnumerator.b("嬸娺丼娾ɀⱂ⥄၆⁈⽊㥌❎", num), XmlConvert.ToString(A_1.BaseColumnWidth));
			num2 = 8;
			continue;
			IL_0241:
			num2 = 22;
			continue;
			IL_02C1:
			Stream stream2 = stream;
			this.ᜀ(A_0, stream2);
			this.ᜀ(A_0, A_1.DVTable);
			this.ᜃ(A_0, A_1);
			spr\u171C spr_u171C = new spr\u1CDC();
			spr\u1B7A.ᜄ(A_0, A_1.PageSetup, spr_u171C);
			this.ᜀ(A_0, A_1);
			this.ᜋ(A_0, A_1);
			this.ᜌ(A_0, A_1);
			this.ᜊ(A_0, A_1);
			this.ᜀ(A_0, A_1);
			spr\u1B7A.ᜀ(A_0, A_1, spr_u171C, null);
			this.ᜉ(A_0, A_1);
			this.ᜀ(A_0, A_1);
			this.ᜍ(A_0, A_1);
			A_1.DataHolder.ᜀ(A_0, A_1);
			num2 = 15;
			continue;
			IL_0455:
			num2 = 16;
			continue;
			IL_0504:
			A_0.WriteAttributeString(RecordTableEnumerator.b("崸帺嬼帾㑀⽂ㅄᕆ♈㱊Ռ⩎㡐㑒㵔⍖", num), XmlConvert.ToString(A_1.DefaultRowHeight));
			num2 = 27;
			continue;
			IL_0576:
			num2 = 38;
			continue;
			IL_059C:
			num2 = 6;
			continue;
			IL_060A:
			num2 = 21;
			continue;
			IL_0681:
			A_0.WriteEndElement();
			this.ᜀ(A_0, A_1, A_4);
			this.ᜀ(A_0, A_1.CellRecords, A_4, RecordTableEnumerator.b("娸", num), null, true);
			this.ᜁ(A_0, A_1);
			this.ᜀ(A_0, A_1.AutoFilters);
			this.ᜀ(A_0, A_1.MergeCells);
			num2 = 4;
		}
		IL_00D1:
		throw new ArgumentNullException(RecordTableEnumerator.b("丸䤺吼䬾⑀ㅂ", num));
		IL_0276:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨸伺似娾\u2040⹂ᙄ㍆⡈㥊㥌", num));
		IL_03FE:
		goto IL_06F4;
		IL_064D:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨸区堼娾㕀", num));
		IL_06F4:
		A_0.WriteEndElement();
	}

	// Token: 0x060044C1 RID: 17601 RVA: 0x00290C48 File Offset: 0x0028FC48
	protected virtual void ᜁ(XmlWriter A_0, XlsWorksheet A_1)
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

	// Token: 0x060044C2 RID: 17602 RVA: 0x00290C84 File Offset: 0x0028FC84
	private void ᜍ(XmlWriter A_0, XlsWorksheet A_1)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				Stream stream;
				bool flag;
				switch (num2)
				{
				case 0:
				{
					if (A_1 == null)
					{
						num2 = 7;
						continue;
					}
					sprᡟ sprᡟ = A_1.DataHolder;
					stream = sprᡟ.ᜐ();
					num2 = 2;
					continue;
				}
				case 2:
					if (stream != null)
					{
						num2 = 8;
						continue;
					}
					goto IL_0197;
				case 3:
					spr\u1B7A.ᜈ(A_0);
					num2 = 5;
					continue;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0141;
					default:
						goto IL_00FE;
					}
					break;
				case 5:
					goto IL_0118;
				case 6:
					goto IL_00E3;
				case 7:
					goto IL_00CC;
				case 8:
					flag = spr\u1B7A.ᜀ(A_1.Shapes);
					num2 = 11;
					continue;
				case 9:
					goto IL_0141;
				case 10:
					spr\u1B7A.ᜊ(A_0);
					num2 = 6;
					continue;
				case 11:
					if (flag)
					{
						num2 = 3;
						continue;
					}
					goto IL_0118;
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 0;
				continue;
				IL_0118:
				stream.Position = 0L;
				XmlReader xmlReader = UtilityMethods.ᜀ(stream);
				A_0.WriteNode(xmlReader, false);
				A_0.Flush();
				num2 = 9;
				continue;
				IL_0141:
				if (!flag)
				{
					goto IL_0197;
				}
				num2 = 10;
			}
			IL_00CC:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰾⥀♂⁄㍆", num));
			IL_00E3:
			goto IL_0197;
			IL_00FE:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䠾㍀⩂ㅄ≆㭈", num));
			IL_0197:
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x060044C3 RID: 17603 RVA: 0x00290E30 File Offset: 0x0028FE30
	public static void ᜊ(XmlWriter A_0)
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
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x060044C4 RID: 17604 RVA: 0x00290E78 File Offset: 0x0028FE78
	public static void ᜉ(XmlWriter A_0)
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
		A_0.WriteStartElement(RecordTableEnumerator.b("圹弻", num), RecordTableEnumerator.b("笹倻䨽┿ぁ⩃❅㱇⽉ཋ⅍㹏♑ㅓ㡕ⱗ", num), RecordTableEnumerator.b("刹䠻䨽〿硁歃楅㭇⥉\u244b⭍㵏㍑❓硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű婳\u1975\u0a77ᵹ卻\u137d\ue17f\uf081\uef83\uf385\uf887\ua789\uef8b\ue18dﶏ\ue291\uf593\ue295\uf197\uf899\uf59b\uf29d즟횡\udda3覥骧骩鲫颭", num));
		A_0.WriteStartElement(RecordTableEnumerator.b("圹弻", num), RecordTableEnumerator.b("礹吻儽⤿⅁⅃", num), RecordTableEnumerator.b("刹䠻䨽〿硁歃楅㭇⥉\u244b⭍㵏㍑❓硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű婳\u1975\u0a77ᵹ卻\u137d\ue17f\uf081\uef83\uf385\uf887\ua789\uef8b\ue18dﶏ\ue291\uf593\ue295\uf197\uf899\uf59b\uf29d즟횡\udda3覥骧骩鲫颭", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("䈹儻刽⸿ㅁ", num), RecordTableEnumerator.b("嬹\u0d3b\u0a3d", num), null, RecordTableEnumerator.b("刹䠻䨽〿硁歃楅㭇⥉\u244b⭍㵏㍑❓硕㕗㍙㽛ⱝཟᅡ\u0b63eᱧ䑩ཫŭᵯ嵱\u1b73ၵṷ፹ύ᭽꽿\ue681\uf683\ue785ﾇ\ue389\ue28b\ue98d뾏ꂑ꒓ꞕꢗ떙\uf19bﾝ즟첡", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("根夻伽㔿⭁㙃⍅㭇", num), RecordTableEnumerator.b("嬹\u0d3b\u0a3d", num));
	}

	// Token: 0x060044C5 RID: 17605 RVA: 0x00290F70 File Offset: 0x0028FF70
	public static void ᜈ(XmlWriter A_0)
	{
		int num = 3;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		A_0.WriteStartElement(RecordTableEnumerator.b("吸堺", num), RecordTableEnumerator.b("砸场䤼娾㍀ⵂ⑄㍆ⱈࡊ≌ⅎ═㙒㭔⍖", num), RecordTableEnumerator.b("儸伺䤼伾筀求橄㑆⩈⍊⡌≎ぐ⁒答㡖⥘㹚㍜❞ౠར\u0364ࡦ᭨٪౬\u1b6eɰ嵲\u1a74նṸ呺ၼṾ\uf380\ue882\uf084\uf786ꒈ\ue88a\ue28c\ue28e\ue190\uf292\ue194ﺖﮘ\uf29a\uf19c\uf69e햠\udaa2誤閦馨鮪鮬", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("䄸嘺儼儾㉀", num), RecordTableEnumerator.b("吸堺", num), null, RecordTableEnumerator.b("儸伺䤼伾筀求橄㑆⩈⍊⡌≎ぐ⁒答㡖⥘㹚㍜❞ౠར\u0364ࡦ᭨٪౬\u1b6eɰ嵲\u1a74նṸ呺ၼṾ\uf380\ue882\uf084\uf786ꒈ\ue88a\ue28c\ue28e\ue190\uf292\ue194ﺖﮘ\uf29a\uf19c\uf69e햠\udaa2誤閦馨鮪鮬", num));
		A_0.WriteStartElement(RecordTableEnumerator.b("吸堺", num), RecordTableEnumerator.b("稸区刼嘾≀♂", num), RecordTableEnumerator.b("儸伺䤼伾筀求橄㑆⩈⍊⡌≎ぐ⁒答㡖⥘㹚㍜❞ౠར\u0364ࡦ᭨٪౬\u1b6eɰ嵲\u1a74նṸ呺ၼṾ\uf380\ue882\uf084\uf786ꒈ\ue88a\ue28c\ue28e\ue190\uf292\ue194ﺖﮘ\uf29a\uf19c\uf69e햠\udaa2誤閦馨鮪鮬", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("欸帺䰼䨾⡀ㅂ⁄㑆", num), RecordTableEnumerator.b("䄸\u0a3a\u093c", num));
	}

	// Token: 0x060044C6 RID: 17606 RVA: 0x00291068 File Offset: 0x00290068
	internal void ᜁ(XmlWriter A_0, XlsWorksheetBase A_1)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			int num2 = 11;
			for (;;)
			{
				int num3;
				int num4;
				string[] array;
				switch (num2)
				{
				case 0:
				{
					if (num3 >= num4)
					{
						num2 = 6;
						continue;
					}
					spr\u1B7A.ᜀ ᜀ;
					bool[] array2;
					SheetProtectionType protection;
					ᜀ(A_0, array[num3], sprᱳ.\u171A[num3], array2[num3], protection);
					num3++;
					num2 = 4;
					continue;
				}
				case 1:
					goto IL_0226;
				case 2:
				{
					bool flag;
					if (!flag)
					{
						num2 = 8;
						continue;
					}
					spr\u1B7A.ᜀ ᜀ = new spr\u1B7A.ᜀ(this.ᜀ);
					array = sprᱳ.\u1717;
					bool[] array2 = sprᱳ.\u1718;
					num2 = 21;
					continue;
				}
				case 3:
					goto IL_01B7;
				case 4:
					goto IL_0226;
				case 5:
					goto IL_024C;
				case 6:
					A_0.WriteEndElement();
					num2 = 13;
					continue;
				case 7:
					num2 = 10;
					continue;
				case 8:
				{
					spr\u1B7A.ᜀ ᜀ = new spr\u1B7A.ᜀ(this.ᜁ);
					array = sprᱳ.\u1719;
					bool[] array2 = sprᱳ.\u171B;
					num2 = 5;
					continue;
				}
				case 9:
				{
					SheetProtectionType protection;
					if (protection != SheetProtectionType.None)
					{
						num2 = 3;
						continue;
					}
					return;
				}
				case 10:
				{
					bool flag;
					if (flag)
					{
						num2 = 16;
						continue;
					}
					return;
				}
				case 12:
					if (!A_1.ProtectContents)
					{
						num2 = 7;
						continue;
					}
					goto IL_01B7;
				case 13:
					return;
				case 14:
				{
					if (A_1 == null)
					{
						num2 = 17;
						continue;
					}
					SheetProtectionType protection = A_1.Protection;
					bool flag = A_1 is XlsChart;
					num2 = 12;
					continue;
				}
				case 15:
				{
					string text = A_1.Password.ᜀ().ToString(RecordTableEnumerator.b("怷", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("䠷嬹伻䴽㜿ⵁ㙃≅", num), text);
					num2 = 19;
					continue;
				}
				case 16:
					num2 = 9;
					continue;
				case 17:
					goto IL_0168;
				case 18:
					if (A_1.IsPasswordProtected)
					{
						num2 = 15;
						continue;
					}
					goto IL_00E8;
				case 19:
					goto IL_00E8;
				case 20:
					goto IL_00B7;
				case 21:
					goto IL_024C;
				}
				if (true)
				{
				}
				if (A_0 != null)
				{
					num2 = 14;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B7;
				default:
					if (false)
					{
					}
					num2 = 20;
					continue;
				}
				IL_00E8:
				num2 = 2;
				continue;
				IL_01B7:
				A_0.WriteStartElement(RecordTableEnumerator.b("䬷刹夻嬽㐿ቁ㙃⥅㱇⽉⽋㩍㥏㵑㩓", num));
				num2 = 18;
				continue;
				IL_0226:
				num2 = 0;
				continue;
				IL_024C:
				num3 = 0;
				num4 = array.Length;
				num2 = 1;
			}
			IL_00B7:
			throw new ArgumentNullException(RecordTableEnumerator.b("伷䠹唻䨽┿ぁ", num));
			IL_0168:
			throw new ArgumentNullException(RecordTableEnumerator.b("䬷刹夻嬽㐿", num));
		}
		}
	}

	// Token: 0x060044C7 RID: 17607 RVA: 0x00291378 File Offset: 0x00290378
	private void ᜁ(XmlWriter A_0, string A_1, SheetProtectionType A_2, bool A_3, SheetProtectionType A_4)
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
		bool flag = (A_4 & A_2) == SheetProtectionType.None;
		spr\u1B7A.ᜀ(A_0, A_1, flag, A_3);
	}

	// Token: 0x060044C8 RID: 17608 RVA: 0x002913C8 File Offset: 0x002903C8
	private void ᜀ(XmlWriter A_0, string A_1, SheetProtectionType A_2, bool A_3, SheetProtectionType A_4)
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
		bool flag = (A_4 & A_2) != SheetProtectionType.None;
		spr\u1B7A.ᜀ(A_0, A_1, flag, A_3);
	}

	// Token: 0x060044C9 RID: 17609 RVA: 0x00291418 File Offset: 0x00290418
	private void ᜌ(XmlWriter A_0, XlsWorksheet A_1)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 18;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					spr\u2622 spr_u;
					if (spr_u != null)
					{
						num2 = 6;
						continue;
					}
					return;
				}
				case 1:
					goto IL_0195;
				case 2:
				{
					A_0.WriteStartElement(RecordTableEnumerator.b("張強吹医䰽┿♁Ń㑅㩇╉㹋㵍", num));
					int num3 = 0;
					spr\u2622 spr_u;
					int count = spr_u.Count;
					num2 = 10;
					continue;
				}
				case 3:
					goto IL_0158;
				case 4:
					goto IL_00AF;
				case 5:
					A_0.WriteEndElement();
					num2 = 1;
					continue;
				case 6:
					num2 = 12;
					continue;
				case 7:
				{
					spr\u2622 spr_u;
					int num4;
					if (spr_u[num4].ᜁ() != IgnoreErrorType.None)
					{
						num2 = 21;
						continue;
					}
					num4++;
					num2 = 3;
					continue;
				}
				case 8:
				{
					if (A_1 == null)
					{
						num2 = 14;
						continue;
					}
					spr\u2622 spr_u = A_1.ErrorIndicators;
					num2 = 0;
					continue;
				}
				case 9:
				{
					int num3;
					int count;
					if (num3 >= count)
					{
						num2 = 5;
						continue;
					}
					spr\u2622 spr_u;
					spr\u1F7E spr_u1F7E = spr_u[num3];
					this.ᜀ(A_0, spr_u1F7E);
					num3++;
					num2 = 19;
					continue;
				}
				case 10:
					goto IL_01DC;
				case 11:
				{
					int num4;
					int count2;
					if (num4 >= count2)
					{
						num2 = 15;
						continue;
					}
					num2 = 7;
					continue;
				}
				case 12:
				{
					spr\u2622 spr_u;
					if (spr_u.Count == 0)
					{
						num2 = 20;
						continue;
					}
					int count2 = spr_u.Count;
					bool flag = false;
					int num4 = 0;
					num2 = 13;
					continue;
				}
				case 13:
					goto IL_0158;
				case 14:
					goto IL_0156;
				case 15:
					goto IL_00B4;
				case 16:
				{
					bool flag;
					if (flag)
					{
						num2 = 2;
						continue;
					}
					return;
				}
				case 17:
					goto IL_00B4;
				case 19:
					goto IL_01DC;
				case 20:
					goto IL_0261;
				case 21:
				{
					bool flag = true;
					num2 = 17;
					continue;
				}
				}
				if (A_0 != null)
				{
					num2 = 8;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00AF;
				default:
					if (false)
					{
					}
					num2 = 4;
					continue;
				}
				IL_00B4:
				num2 = 16;
				continue;
				IL_0158:
				num2 = 11;
				continue;
				IL_01DC:
				num2 = 9;
			}
			IL_00AF:
			throw new ArgumentNullException(RecordTableEnumerator.b("䄵䨷匹䠻嬽㈿", num));
			IL_0156:
			throw new ArgumentNullException(RecordTableEnumerator.b("䔵倷弹夻䨽", num));
			IL_0195:
			return;
			IL_0261:
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x060044CA RID: 17610 RVA: 0x002916C4 File Offset: 0x002906C4
	private void ᜀ(XmlWriter A_0, spr\u1F7E A_1)
	{
		int num = 14;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1.ᜁ() != IgnoreErrorType.None)
				{
					num2 = 3;
					continue;
				}
				return;
			case 2:
				goto IL_0043;
			case 3:
			{
				A_0.WriteStartElement(RecordTableEnumerator.b("ⵃⅅ♇╉㹋⭍㑏ᝑ♓\u2455㝗⡙", num));
				string text = this.ᜀ(A_1);
				A_0.WriteAttributeString(RecordTableEnumerator.b("㝃㝅㩇⽉⩋", num), text);
				this.ᜀ(A_0, A_1.ᜁ());
				A_0.WriteEndElement();
				num2 = 5;
				continue;
			}
			case 4:
				goto IL_0125;
			case 5:
				goto IL_00EB;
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
					if (A_1 == null)
					{
						num2 = 4;
						continue;
					}
					num2 = 0;
					continue;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 2;
			}
			else
			{
				num2 = 6;
			}
		}
		IL_0043:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("㍃㑅ⅇ㹉⥋㱍", num));
		IL_00EB:
		return;
		IL_0125:
		throw new ArgumentNullException(RecordTableEnumerator.b("ⵃ⡅ⱇ⍉⽋⽍\u244f㵑♓", num));
	}

	// Token: 0x060044CB RID: 17611 RVA: 0x002917FC File Offset: 0x002907FC
	private void ᜀ(XmlWriter A_0, IgnoreErrorType A_1)
	{
		int num = 2;
		int num2 = 1;
		for (;;)
		{
			int num3;
			int num4;
			switch (num2)
			{
			case 0:
				goto IL_0070;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0074;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 2:
				goto IL_00AF;
			case 3:
				if (num3 >= num4)
				{
					num2 = 5;
					continue;
				}
				num2 = 4;
				continue;
			case 4:
				if ((A_1 & spr\u1B7A.ᡂ[num3]) != IgnoreErrorType.None)
				{
					num2 = 7;
					continue;
				}
				goto IL_0070;
			case 5:
				goto IL_00C9;
			case 6:
				goto IL_006E;
			case 7:
				A_0.WriteAttributeString(spr\u1B7A.ᡅ[num3], RecordTableEnumerator.b("ष", num));
				num2 = 0;
				continue;
			case 8:
				goto IL_00AF;
			}
			if (A_0 == null)
			{
				num2 = 6;
				continue;
			}
			num3 = 0;
			num4 = spr\u1B7A.ᡂ.Length;
			num2 = 8;
			continue;
			IL_0074:
			num2 = 2;
			continue;
			IL_0070:
			num3++;
			goto IL_0074;
			IL_00AF:
			num2 = 3;
		}
		IL_006E:
		throw new ArgumentNullException(RecordTableEnumerator.b("伷䠹唻䨽┿ぁ", num));
		IL_00C9:
		if (true)
		{
		}
	}

	// Token: 0x060044CC RID: 17612 RVA: 0x00291920 File Offset: 0x00290920
	private string ᜀ(spr\u1F7E A_0)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			StringBuilder stringBuilder;
			for (;;)
			{
				int num3;
				int count;
				List<Rectangle> list;
				Rectangle rectangle;
				string text;
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0064;
					default:
						if (false)
						{
						}
						goto IL_0102;
					}
					break;
				case 1:
					if (num3 >= count)
					{
						num2 = 13;
						continue;
					}
					rectangle = list[num3];
					text = sprṔ.ᜂ(rectangle.Left + 1, rectangle.Top + 1);
					stringBuilder.Append(text);
					num2 = 6;
					continue;
				case 2:
					if (num3 != count - 1)
					{
						num2 = 9;
						continue;
					}
					goto IL_0102;
				case 4:
					goto IL_0128;
				case 5:
					goto IL_0155;
				case 6:
					if (rectangle.Left == rectangle.Right)
					{
						num2 = 7;
						continue;
					}
					goto IL_00A2;
				case 7:
					num2 = 10;
					continue;
				case 8:
					goto IL_006D;
				case 9:
					stringBuilder.Append(' ');
					num2 = 0;
					continue;
				case 10:
					if (rectangle.Top != rectangle.Bottom)
					{
						if (true)
						{
						}
						num2 = 11;
						continue;
					}
					goto IL_0128;
				case 11:
					goto IL_00A2;
				case 12:
					goto IL_0155;
				case 13:
					goto IL_0174;
				}
				goto IL_0061;
				IL_0064:
				num2 = 8;
				continue;
				IL_0061:
				if (A_0 == null)
				{
					goto IL_0064;
				}
				list = A_0.ᜂ();
				stringBuilder = new StringBuilder();
				num3 = 0;
				count = list.Count;
				num2 = 5;
				continue;
				IL_00A2:
				stringBuilder.Append(':');
				text = sprṔ.ᜂ(rectangle.Right + 1, rectangle.Bottom + 1);
				stringBuilder.Append(text);
				num2 = 4;
				continue;
				IL_0102:
				num3++;
				num2 = 12;
				continue;
				IL_0128:
				num2 = 2;
				continue;
				IL_0155:
				num2 = 1;
			}
			IL_006D:
			throw new ArgumentNullException(RecordTableEnumerator.b("⽅♇⹉╋ⵍㅏ♑㭓\u2455", num));
			IL_0174:
			return stringBuilder.ToString();
		}
		}
	}

	// Token: 0x060044CD RID: 17613 RVA: 0x00291B3C File Offset: 0x00290B3C
	private void ᜋ(XmlWriter A_0, XlsWorksheet A_1)
	{
		int num = 14;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00DD;
			case 1:
			{
				int num3;
				int count;
				if (num3 >= count)
				{
					num2 = 6;
					continue;
				}
				IWorksheetCustomProperties worksheetCustomProperties;
				this.ᜀ(A_0, A_1, worksheetCustomProperties[num3]);
				num3++;
				num2 = 7;
				continue;
			}
			case 2:
			{
				IWorksheetCustomProperties worksheetCustomProperties;
				if (worksheetCustomProperties.Count == 0)
				{
					num2 = 9;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("❃㍅㭇㹉⍋⍍O⁑㭓♕㵗⡙⡛㝝՟ᅡ", num));
				int num3 = 0;
				int count = worksheetCustomProperties.Count;
				num2 = 11;
				continue;
			}
			case 3:
			{
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				IWorksheetCustomProperties worksheetCustomProperties = A_1.InnerCustomProperties;
				num2 = 8;
				continue;
			}
			case 5:
				goto IL_0054;
			case 6:
				goto IL_013B;
			case 7:
				goto IL_0117;
			case 8:
			{
				IWorksheetCustomProperties worksheetCustomProperties;
				if (worksheetCustomProperties != null)
				{
					num2 = 10;
					continue;
				}
				return;
			}
			case 9:
				goto IL_00A6;
			case 10:
				num2 = 2;
				continue;
			case 11:
				goto IL_0117;
			}
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00A6;
			default:
				if (false)
				{
				}
				num2 = 3;
				continue;
			}
			IL_0117:
			num2 = 1;
		}
		IL_0054:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("㍃㑅ⅇ㹉⥋㱍", num));
		IL_00A6:
		return;
		IL_00DD:
		throw new ArgumentNullException(RecordTableEnumerator.b("㝃⹅ⵇ⽉㡋", num));
		IL_013B:
		A_0.WriteEndElement();
	}

	// Token: 0x060044CE RID: 17614 RVA: 0x00291CC8 File Offset: 0x00290CC8
	private void ᜀ(XmlWriter A_0, XlsWorksheet A_1, ICustomProperty A_2)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			for (;;)
			{
				IL_0017:
				if (true)
				{
				}
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_006F;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0017;
						default:
							if (false)
							{
							}
							if (A_1 == null)
							{
								num2 = 2;
								continue;
							}
							num2 = 5;
							continue;
						}
						break;
					case 2:
						goto IL_00E7;
					case 4:
						goto IL_0055;
					case 5:
						if (A_2 == null)
						{
							num2 = 0;
							continue;
						}
						goto IL_00E9;
					}
					if (A_0 == null)
					{
						num2 = 4;
					}
					else
					{
						num2 = 1;
					}
				}
			}
			IL_0055:
			throw new ArgumentNullException(RecordTableEnumerator.b("う㭈≊㥌⩎⍐", num));
			IL_006F:
			throw new ArgumentNullException(RecordTableEnumerator.b("㝆㭈⑊㵌⩎⍐❒ⱔ", num));
			IL_00E7:
			throw new ArgumentNullException(RecordTableEnumerator.b("㑆ⅈ⹊⡌㭎", num));
			IL_00E9:
			sprᡟ sprᡟ = A_1.DataHolder;
			sprវ sprវ = sprᡟ.ᜋ();
			RelationsCollection relationsCollection = sprᡟ.ᜇ();
			A_0.WriteStartElement(RecordTableEnumerator.b("⑆㱈㡊㥌⁎㱐\u0352❔", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("⥆⡈♊⡌", num), A_2.Name);
			int num3 = 0;
			spr\u2570 spr_u;
			string text = sprវ.ᜀ(RecordTableEnumerator.b("㽆╈摊⹌㩎≐❒㩔㩖क़⥚㉜⽞ѠᅢᅤṦ", num), RecordTableEnumerator.b("╆⁈╊", num), RecordTableEnumerator.b("♆㥈㭊⅌♎㉐㉒⅔㹖㙘㕚牜⥞འݢ䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280꺂\uea84\ue186\uef88\ue28a\uee8c\uea8e\uf590ﲒ\uf694\ue296\uf498ﺚ\uf39c\ueb9e辠킢햤햦첨쪪즬\udcae\ud9b0횲킴쎶풸ힺ鎼\udcbe듀냂뇄\ua8c6\ua4c8鯊뿌ꃎꇐ뛒\ua7d4ꏖꃘ", num), relationsCollection, RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\ue48a\ueb8c\ue98e\uf890\uf092\uf094펖\uf698\uf89a\ue89c\uf29e쒠춢톤袦鮨鮪鶬馮麰솲킴\udbb6\ud8b8쾺풼킾꿀냂귄껆마룊\ue2cc곎ꓐꃒꇔ룖듘诚꿜냞釠蛢韤鏦部", num), ref num3, out spr_u);
			A_0.WriteAttributeString(RecordTableEnumerator.b("⹆ⵈ", num), RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\ue48a\ueb8c\ue98e\uf890\uf092\uf094펖\uf698\uf89a\ue89c\uf29e쒠춢톤袦鮨鮪鶬馮麰솲킴\udbb6\ud8b8쾺풼킾꿀냂귄껆마룊", num), text);
			this.ᜀ(A_1, spr_u, A_2);
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x060044CF RID: 17615 RVA: 0x00291E88 File Offset: 0x00290E88
	private void ᜀ(XlsWorksheet A_0, spr\u2570 A_1, ICustomProperty A_2)
	{
		int num = 2;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0062;
			case 1:
				goto IL_0077;
			case 2:
				goto IL_00D6;
			case 3:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 4;
				continue;
			case 4:
				if (A_2 == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_00D8;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00A9;
			}
			if (false)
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
		IL_0062:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬷刹夻嬽㐿", num));
		IL_0077:
		IL_00A9:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠷䠹医丽┿ぁぃ㽅", num));
		IL_00D6:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("儷丹夻匽", num));
		IL_00D8:
		byte[] bytes = Encoding.Unicode.GetBytes(A_2.Value);
		Stream stream = A_1.ᜐ();
		stream.Write(bytes, 0, bytes.Length);
	}

	// Token: 0x060044D0 RID: 17616 RVA: 0x00291F90 File Offset: 0x00290F90
	private Stream ᜀ(int A_0)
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
			if (this.ᡍ != null)
			{
				return this.ᡍ[A_0];
			}
			break;
		}
		return null;
	}

	// Token: 0x060044D1 RID: 17617 RVA: 0x00291FE4 File Offset: 0x00290FE4
	public void ᜎ(XmlWriter A_0, XlsWorksheet A_1)
	{
		int num = 0;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
			{
				string text;
				if (text == null)
				{
					num2 = 6;
					continue;
				}
				goto IL_0128;
			}
			case 2:
				goto IL_004D;
			case 3:
				goto IL_0128;
			case 4:
			{
				if (A_1 == null)
				{
					num2 = 5;
					continue;
				}
				A_0.WriteStartDocument(true);
				A_0.WriteStartElement(RecordTableEnumerator.b("唵圷圹儻嬽⸿㙁㝃", num), RecordTableEnumerator.b("帵䰷丹䰻н漿流㝃╅⁇⽉⅋⽍⍏籑㭓♕㵗㑙\u245b㍝\u0c5fѡ\u0b63ᑥէ୩ᡫᵭ幯ᵱٳᅵ坷ॹ౻౽\ue57f\ue381\ue083\uf585\ue087\uef89\ue98b揄ﶏﺑ뮓꒕ꢗꪙꪛ놝춟쎡춣좥", num));
				IDictionary<string, int> dictionary = this.ᜈ(A_0, A_1);
				this.ᜀ(A_0, A_1, dictionary);
				A_0.WriteEndElement();
				sprᡟ sprᡟ = A_1.DataHolder;
				string text = sprᡟ.ᜆ();
				num2 = 1;
				continue;
			}
			case 5:
				goto IL_0126;
			case 6:
			{
				sprᡟ sprᡟ;
				sprᡟ.ᜆ(sprᡟ.ᜇ().GenerateRelationId());
				num2 = 3;
				continue;
			}
			}
			goto IL_003F;
			IL_0045:
			num2 = 2;
			continue;
			IL_003F:
			if (A_0 == null)
			{
				goto IL_0045;
			}
			num2 = 4;
			continue;
			IL_0128:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0045;
			default:
				goto IL_013E;
			}
		}
		IL_004D:
		throw new ArgumentNullException(RecordTableEnumerator.b("䄵䨷匹䠻嬽㈿", num));
		IL_0126:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䔵倷弹夻䨽", num));
		IL_013E:
		if (false)
		{
		}
	}

	// Token: 0x060044D2 RID: 17618 RVA: 0x00292138 File Offset: 0x00291138
	internal void ᜀ(XmlWriter A_0, ShapeCollectionBase A_1, sprᡟ A_2, Dictionary<int, spr\u2175> A_3, RelationsCollection A_4)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			for (;;)
			{
				int num3;
				spr\u18AB spr_u18AB;
				int num4;
				IEnumerator enumerator2;
				XlsShape xlsShape2;
				switch (num2)
				{
				case 0:
					num2 = 32;
					continue;
				case 1:
				{
					try
					{
						num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 2:
							{
								Dictionary<Stream, object>.KeyCollection.Enumerator enumerator;
								if (!enumerator.MoveNext())
								{
									num2 = 4;
									continue;
								}
								Stream stream = enumerator.Current;
								stream.Position = 0L;
								XmlReader xmlReader = UtilityMethods.ᜀ(stream);
								A_0.WriteNode(xmlReader, false);
								num2 = 1;
								continue;
							}
							case 3:
								goto IL_04E1;
							case 4:
								num2 = 3;
								continue;
							}
							IL_04BB:
							num2 = 2;
							continue;
							goto IL_04BB;
						}
						IL_04E1:
						goto IL_0251;
					}
					finally
					{
						Dictionary<Stream, object>.KeyCollection.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					goto IL_04F4;
					IL_0251:
					num3 = 0;
					int count = A_1.Count;
					num2 = 26;
					continue;
				}
				case 2:
					if (A_1.ShapeLayoutStream != null)
					{
						num2 = 21;
						continue;
					}
					goto IL_0557;
				case 3:
					goto IL_03CF;
				case 4:
					goto IL_06B4;
				case 5:
					num2 = 2;
					continue;
				case 6:
					goto IL_03BD;
				case 8:
				{
					if (A_1 == null)
					{
						num2 = 30;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("䜾ⱀ⽂", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("䜾ⱀ⽂⭄㑆", num), RecordTableEnumerator.b("䤾", num), null, RecordTableEnumerator.b("䨾㍀ⵂ罄㑆⩈⍊⡌≎ぐ⁒硔㩖じ㡚⽜ぞበ\u0c62\u0364፦䑨ࡪɬɮ䭰ղᡴ᭶", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("䜾ⱀ⽂⭄㑆", num), RecordTableEnumerator.b("倾", num), null, RecordTableEnumerator.b("䨾㍀ⵂ罄㑆⩈⍊⡌≎ぐ⁒硔㩖じ㡚⽜ぞበ\u0c62\u0364፦䑨ࡪɬɮ䭰ᱲ፴ᅶၸ\u187a\u187c䕾\uee80\ue582\ue384\uee86\uea88\uee8a", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("䜾ⱀ⽂⭄㑆", num), RecordTableEnumerator.b("䜾", num), null, RecordTableEnumerator.b("䨾㍀ⵂ罄㑆⩈⍊⡌≎ぐ⁒硔㩖じ㡚⽜ぞበ\u0c62\u0364፦䑨ࡪɬɮ䭰ᱲ፴ᅶၸ\u187a\u187c䕾\ue480ﮂ\ue684\ue286\ue588", num));
					spr_u18AB = new spr\u18AB();
					Dictionary<Stream, object> dictionary = new Dictionary<Stream, object>();
					num4 = 0;
					int count2 = A_1.Count;
					num2 = 25;
					continue;
				}
				case 9:
				{
					XlsShape xlsShape;
					if (xlsShape.XmlDataStream != null)
					{
						num2 = 10;
						continue;
					}
					goto IL_06B4;
				}
				case 10:
				{
					XlsShape xlsShape;
					Stream xmlDataStream = xlsShape.XmlDataStream;
					xmlDataStream.Position = 0L;
					XmlReader xmlReader2 = UtilityMethods.ᜀ(xmlDataStream);
					A_0.WriteNode(xmlReader2, false);
					num2 = 4;
					continue;
				}
				case 11:
				{
					try
					{
						num2 = 4;
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								int key;
								spr\u2175 spr_u;
								if (A_3.TryGetValue(key, out spr_u))
								{
									num2 = 2;
									continue;
								}
								break;
							}
							case 1:
								num2 = 3;
								continue;
							case 2:
							{
								spr\u2175 spr_u;
								Type value;
								spr_u.ᜀ(A_0, value);
								num2 = 5;
								continue;
							}
							case 3:
								goto IL_0627;
							case 6:
							{
								if (!enumerator2.MoveNext())
								{
									num2 = 1;
									continue;
								}
								KeyValuePair<int, Type> keyValuePair = (KeyValuePair<int, Type>)enumerator2.Current;
								int key = keyValuePair.Key;
								Type value = keyValuePair.Value;
								num2 = 0;
								continue;
							}
							}
							IL_05A2:
							num2 = 6;
							continue;
							goto IL_05A2;
						}
						IL_0627:
						goto IL_011F;
					}
					finally
					{
						for (;;)
						{
							IDisposable disposable = enumerator2 as IDisposable;
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_068E;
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
										disposable.Dispose();
										break;
									}
									num2 = 0;
									continue;
								case 2:
									if (disposable != null)
									{
										num2 = 1;
										continue;
									}
									goto IL_0690;
								}
								break;
							}
						}
						IL_068E:
						IL_0690:;
					}
					goto IL_0691;
					IL_011F:
					Dictionary<Stream, object> dictionary;
					Dictionary<Stream, object>.KeyCollection.Enumerator enumerator = dictionary.Keys.GetEnumerator();
					num2 = 1;
					continue;
				}
				case 12:
					goto IL_04F4;
				case 13:
				{
					int count2;
					if (num4 >= count2)
					{
						num2 = 5;
						continue;
					}
					xlsShape2 = A_1[num4] as XlsShape;
					xlsShape2.\u1715();
					num2 = 22;
					continue;
				}
				case 14:
					spr_u18AB.ᜀ(xlsShape2);
					num2 = 29;
					continue;
				case 15:
					goto IL_0302;
				case 16:
				{
					int instance;
					spr\u2175 spr_u2;
					if (A_3.TryGetValue(instance, out spr_u2))
					{
						num2 = 34;
						continue;
					}
					goto IL_02D9;
				}
				case 17:
					num2 = 24;
					continue;
				case 18:
				{
					if (xlsShape2.XmlTypeStream == null)
					{
						num2 = 14;
						continue;
					}
					Dictionary<Stream, object> dictionary;
					dictionary[xlsShape2.XmlTypeStream] = null;
					num2 = 23;
					continue;
				}
				case 19:
					goto IL_0557;
				case 20:
					goto IL_0323;
				case 21:
					ShapeParser.WriteNodeFromStream(A_0, A_1.ShapeLayoutStream);
					num2 = 19;
					continue;
				case 22:
					if (true)
					{
					}
					if (xlsShape2.VmlShape)
					{
						num2 = 35;
						continue;
					}
					goto IL_03BD;
				case 23:
					if (xlsShape2.ImageRelation != null)
					{
						num2 = 12;
						continue;
					}
					goto IL_03BD;
				case 24:
				{
					XlsShape xlsShape;
					if (xlsShape.XmlDataStream != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_03CF;
				}
				case 25:
					goto IL_043F;
				case 26:
					goto IL_0302;
				case 27:
				{
					XlsShape xlsShape;
					if (xlsShape.VmlShape)
					{
						num2 = 17;
						continue;
					}
					goto IL_06B4;
				}
				case 28:
				{
					int count;
					if (num3 >= count)
					{
						num2 = 20;
						continue;
					}
					XlsShape xlsShape = (XlsShape)A_1[num3];
					xlsShape.\u1715();
					int instance = xlsShape.Instance;
					num2 = 27;
					continue;
				}
				case 29:
					goto IL_03BD;
				case 30:
					goto IL_06AF;
				case 31:
					goto IL_043F;
				case 32:
				{
					XlsShape xlsShape;
					if (xlsShape.EnableAlternateContent)
					{
						num2 = 3;
						continue;
					}
					goto IL_02D9;
				}
				case 33:
					goto IL_06B4;
				case 34:
				{
					XlsShape xlsShape;
					spr\u2175 spr_u2;
					spr_u2.ᜀ(A_0, xlsShape, A_2, A_4);
					num2 = 33;
					continue;
				}
				case 35:
					num2 = 18;
					continue;
				case 36:
					goto IL_00D2;
				}
				if (A_0 == null)
				{
					num2 = 36;
					continue;
				}
				goto IL_0691;
				IL_02D9:
				num2 = 9;
				continue;
				IL_0302:
				num2 = 28;
				continue;
				IL_03BD:
				num4++;
				num2 = 31;
				continue;
				IL_03CF:
				num2 = 16;
				continue;
				IL_043F:
				num2 = 13;
				continue;
				IL_04F4:
				A_4[xlsShape2.ImageRelationId] = xlsShape2.ImageRelation;
				num2 = 6;
				continue;
				IL_0557:
				enumerator2 = spr_u18AB.ᜀ().GetEnumerator();
				num2 = 11;
				continue;
				IL_0691:
				num2 = 8;
				continue;
				IL_06B4:
				num3++;
				num2 = 15;
			}
			IL_00D2:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠾㍀⩂ㅄ≆㭈", num));
			IL_0323:
			A_0.WriteEndElement();
			A_0.Flush();
			return;
			IL_06AF:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰾⥀≂㕄≆㩈", num));
		}
		}
	}

	// Token: 0x060044D3 RID: 17619 RVA: 0x00292844 File Offset: 0x00291844
	public void ᜀ(XmlWriter A_0, spr\u1D9B A_1, sprᡟ A_2)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			for (;;)
			{
				XlsShape xlsShape;
				string text;
				string text2;
				string text3;
				string text4;
				int num3;
				int count;
				bool flag;
				string text5;
				switch (num2)
				{
				case 0:
					num2 = 36;
					continue;
				case 1:
					if (xlsShape.ᜪ == null)
					{
						num2 = 3;
						continue;
					}
					goto IL_03AA;
				case 3:
					if (true)
					{
					}
					num2 = 38;
					continue;
				case 4:
					goto IL_01D4;
				case 5:
					if (xlsShape.ᜩ != null)
					{
						num2 = 19;
						continue;
					}
					goto IL_01BD;
				case 6:
					goto IL_0296;
				case 7:
					goto IL_0266;
				case 8:
					text = RecordTableEnumerator.b("唵尷䠹", num);
					text2 = RecordTableEnumerator.b("帵䰷丹䰻н漿流㝃╅⁇⽉⅋⽍⍏籑㭓♕㵗㑙\u245b㍝\u0c5fѡ\u0b63ᑥէ୩ᡫᵭ幯ᵱٳᅵ坷ṹ\u0e7bώ\uf77f\ueb81\uea83\ue185\ue587\ue689ꎋ벍ꂏꊑꊓ릕ﮗ\uf299ﶛ\uec9d풟\ue6a1횣장\udfa7쎩슫즭", num);
					text3 = RecordTableEnumerator.b("䌵䬷弹主洽⠿⍁㑃⍅㭇", num);
					text4 = RecordTableEnumerator.b("帵䰷丹䰻н漿流㝃╅⁇⽉⅋⽍⍏籑㭓♕㵗㑙\u245b㍝\u0c5fѡ\u0b63ᑥէ୩ᡫᵭ幯ᵱٳᅵ坷ṹ\u0e7bώ\uf77f\ueb81\uea83\ue185\ue587\ue689ꎋ벍ꂏꊑꊓ릕ﮗ\uf299ﶛ\uec9d풟", num);
					num2 = 26;
					continue;
				case 9:
					if (this.ᜅ().\u173E == null)
					{
						num2 = 13;
						continue;
					}
					goto IL_03AA;
				case 10:
				{
					spr\u2175 spr_u;
					spr_u.ᜀ(A_0, xlsShape, A_2, A_2.ᜈ());
					num2 = 12;
					continue;
				}
				case 11:
					goto IL_00DA;
				case 12:
					goto IL_01BD;
				case 13:
					num2 = 1;
					continue;
				case 14:
					if (!xlsShape.VmlShape)
					{
						goto IL_0197;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01B8;
					default:
						if (false)
						{
						}
						num2 = 30;
						continue;
					}
					break;
				case 15:
					if (xlsShape.EnableAlternateContent)
					{
						num2 = 4;
						continue;
					}
					num2 = 9;
					continue;
				case 16:
					goto IL_04ED;
				case 17:
					if (num3 >= count)
					{
						num2 = 33;
						continue;
					}
					xlsShape = (XlsShape)A_1[num3];
					num2 = 32;
					continue;
				case 18:
					goto IL_01BD;
				case 19:
					goto IL_03AA;
				case 20:
					num2 = 15;
					continue;
				case 21:
					return;
				case 22:
					goto IL_0266;
				case 23:
					goto IL_01B8;
				case 24:
					num2 = 5;
					continue;
				case 25:
					if (xlsShape.EnableAlternateContent)
					{
						num2 = 29;
						continue;
					}
					goto IL_01BD;
				case 26:
					goto IL_0296;
				case 27:
					if (xlsShape.XmlDataStream != null)
					{
						num2 = 23;
						continue;
					}
					goto IL_01BD;
				case 28:
					if (flag)
					{
						num2 = 8;
						continue;
					}
					text = RecordTableEnumerator.b("丵尷䠹", num);
					text2 = RecordTableEnumerator.b("帵䰷丹䰻н漿流㝃╅⁇⽉⅋⽍⍏籑㭓♕㵗㑙\u245b㍝\u0c5fѡ\u0b63ᑥէ୩ᡫᵭ幯ᵱٳᅵ坷ṹ\u0e7bώ\uf77f\ueb81\uea83\ue185\ue587\ue689ꎋ벍ꂏꊑꊓ릕\ueb97\uea99\uee9bﮝ솟욡힣캥춧쾩\ud8ab\ueaad슯펱쎳\udfb5횷\uddb9", num);
					text5 = RecordTableEnumerator.b("丵尷䠹", num);
					text3 = RecordTableEnumerator.b("䄵䬷縹主", num);
					text4 = text2;
					num2 = 6;
					continue;
				case 29:
					goto IL_0197;
				case 30:
					num2 = 25;
					continue;
				case 31:
				{
					spr\u2175 spr_u;
					if (this.ᡌ.TryGetValue(xlsShape.GetType(), out spr_u))
					{
						num2 = 10;
						continue;
					}
					num2 = 14;
					continue;
				}
				case 32:
					if (xlsShape.VmlShape)
					{
						num2 = 20;
						continue;
					}
					goto IL_01D4;
				case 33:
					goto IL_0291;
				case 34:
					if (A_1 == null)
					{
						num2 = 16;
						continue;
					}
					num2 = 35;
					continue;
				case 35:
					if (A_1.Count - A_1.WorksheetBase.VmlShapesCount <= 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_020A;
				case 36:
					if (!spr\u1B7A.ᜀ(A_1))
					{
						num2 = 21;
						continue;
					}
					goto IL_020A;
				case 37:
					goto IL_01BD;
				case 38:
					if (xlsShape.ᜫ == null)
					{
						num2 = 24;
						continue;
					}
					goto IL_03AA;
				}
				if (A_0 == null)
				{
					num2 = 11;
					continue;
				}
				num2 = 34;
				continue;
				IL_0197:
				num2 = 27;
				continue;
				IL_01B8:
				spr\u1A78 spr_u1A = new spr\u1A78();
				spr_u1A.ᜀ(A_0, xlsShape, A_2, A_2.ᜈ());
				num2 = 18;
				continue;
				IL_01BD:
				num3++;
				num2 = 7;
				continue;
				IL_01D4:
				num2 = 31;
				continue;
				IL_020A:
				flag = A_1.Worksheet == null;
				text4 = null;
				text5 = null;
				num2 = 28;
				continue;
				IL_0266:
				num2 = 17;
				continue;
				IL_0296:
				A_0.WriteStartDocument(true);
				A_0.WriteStartElement(text5, text3, text4);
				A_0.WriteAttributeString(RecordTableEnumerator.b("丵唷嘹刻䴽", num), text, null, text2);
				A_0.WriteAttributeString(RecordTableEnumerator.b("丵唷嘹刻䴽", num), RecordTableEnumerator.b("圵", num), null, RecordTableEnumerator.b("帵䰷丹䰻н漿流㝃╅⁇⽉⅋⽍⍏籑㭓♕㵗㑙\u245b㍝\u0c5fѡ\u0b63ᑥէ୩ᡫᵭ幯ᵱٳᅵ坷ṹ\u0e7bώ\uf77f\ueb81\uea83\ue185\ue587\ue689ꎋ벍ꂏꊑꊓ릕\uf597ﮙ\uf59b\uf09d", num));
				int num4 = 0;
				num3 = 0;
				count = A_1.Count;
				num2 = 22;
				continue;
				IL_03AA:
				this.ᜀ(A_0, xlsShape, A_2, A_2.ᜈ(), num4);
				num4++;
				num2 = 37;
			}
			IL_00DA:
			throw new ArgumentNullException(RecordTableEnumerator.b("䄵䨷匹䠻嬽㈿", num));
			IL_0291:
			A_0.WriteEndElement();
			return;
			IL_04ED:
			throw new ArgumentNullException(RecordTableEnumerator.b("䔵倷嬹䰻嬽㌿", num));
		}
		}
	}

	// Token: 0x060044D4 RID: 17620 RVA: 0x00292DB8 File Offset: 0x00291DB8
	internal void ᜀ(XmlWriter A_0, XlsShape A_1, sprᡟ A_2, RelationsCollection A_3, int A_4)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 6;
			for (;;)
			{
				int num4;
				switch (num2)
				{
				case 0:
					goto IL_0285;
				case 1:
					goto IL_056D;
				case 2:
					num2 = 12;
					continue;
				case 3:
				{
					int num3;
					if (num3 >= A_1.ᜩ.Count)
					{
						num2 = 0;
						continue;
					}
					this.ᜀ(A_0, A_1.ᜩ[num3]);
					num3++;
					num2 = 38;
					continue;
				}
				case 4:
					if (this.ᜅ().\u173E != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_05BF;
				case 5:
					num2 = 24;
					continue;
				case 7:
					goto IL_04BE;
				case 8:
					goto IL_056D;
				case 9:
					if (A_1.ChildShapes.Count > 0)
					{
						num2 = 7;
						continue;
					}
					goto IL_0612;
				case 10:
				{
					int num3 = 0;
					num2 = 15;
					continue;
				}
				case 11:
					goto IL_05BA;
				case 12:
					if (A_4 < this.ᜅ().\u173E.Count)
					{
						num2 = 25;
						continue;
					}
					goto IL_05BF;
				case 13:
					goto IL_040C;
				case 14:
				{
					if (num4 >= A_1.ChildShapes.Count)
					{
						num2 = 23;
						continue;
					}
					XlsChartShape xlsChartShape = (XlsChartShape)A_1.ChildShapes[num4];
					XlsChart xlsChart = xlsChartShape.ChartObject;
					spr\u21A8 spr_u21A = new spr\u21A8();
					string text2;
					string text = spr_u21A.ᜀ(A_2, xlsChart, out text2);
					spr_u21A.ᜀ(A_0, xlsChartShape, text, A_2, true);
					A_2.ᜀ(xlsChart.Relations, text2.Substring(1));
					num4++;
					num2 = 8;
					continue;
				}
				case 15:
					goto IL_00E3;
				case 16:
					goto IL_00DE;
				case 17:
				{
					int num5 = 0;
					num2 = 26;
					continue;
				}
				case 18:
					if (A_1.ᜪ != null)
					{
						num2 = 37;
						continue;
					}
					goto IL_0545;
				case 19:
					if (A_1 == null)
					{
						num2 = 11;
						continue;
					}
					num2 = 32;
					continue;
				case 20:
				{
					int num5;
					if (num5 >= A_1.ᜫ.Count)
					{
						num2 = 36;
						continue;
					}
					this.ᜀ(A_0, A_1.ᜫ[num5]);
					num5++;
					num2 = 28;
					continue;
				}
				case 21:
					if (A_1.ᜩ == null)
					{
						num2 = 5;
						continue;
					}
					goto IL_04BE;
				case 22:
				{
					int num6;
					if (num6 < A_1.ᜪ.Count)
					{
						this.ᜀ(A_0, A_1.ᜪ[num6]);
						num6++;
						num2 = 13;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_029C;
					default:
						if (false)
						{
						}
						num2 = 33;
						continue;
					}
					break;
				}
				case 23:
					A_0.WriteEndElement();
					num2 = 35;
					continue;
				case 24:
					if (A_1.ᜫ == null)
					{
						num2 = 39;
						continue;
					}
					goto IL_04BE;
				case 25:
					this.ᜀ(A_0, this.ᜅ().\u173E[A_4]);
					this.ᜀ(A_0, this.ᜅ().\u173E[A_4 + 1]);
					num2 = 29;
					continue;
				case 26:
					goto IL_0233;
				case 27:
					if (A_1.ᜫ != null)
					{
						goto IL_029C;
					}
					goto IL_0361;
				case 28:
					goto IL_0233;
				case 29:
					goto IL_05BF;
				case 30:
					goto IL_040C;
				case 31:
					goto IL_0280;
				case 32:
				{
					if (A_2 == null)
					{
						num2 = 31;
						continue;
					}
					A_1.GetType();
					A_0.WriteStartElement(RecordTableEnumerator.b("䈵伷唹缻嬽ⰿ⹁Ճ⡅⭇≉⍋㱍", num), RecordTableEnumerator.b("帵䰷丹䰻н漿流㝃╅⁇⽉⅋⽍⍏籑㭓♕㵗㑙\u245b㍝\u0c5fѡ\u0b63ᑥէ୩ᡫᵭ幯ᵱٳᅵ坷ṹ\u0e7bώ\uf77f\ueb81\uea83\ue185\ue587\ue689ꎋ벍ꂏꊑꊓ릕\ueb97\uea99\uee9bﮝ솟욡힣캥춧쾩\ud8ab\ueaad슯펱쎳\udfb5횷\uddb9", num));
					spr\u1A78 spr_u1A = new spr\u1A78();
					spr_u1A.ᜁ(A_0, RecordTableEnumerator.b("倵䨷唹儻", num), A_1.LeftColumn, A_1.LeftColumnOffset, A_1.TopRow, A_1.TopRowOffset, A_1.Worksheet, RecordTableEnumerator.b("帵䰷丹䰻н漿流㝃╅⁇⽉⅋⽍⍏籑㭓♕㵗㑙\u245b㍝\u0c5fѡ\u0b63ᑥէ୩ᡫᵭ幯ᵱٳᅵ坷ṹ\u0e7bώ\uf77f\ueb81\uea83\ue185\ue587\ue689ꎋ벍ꂏꊑꊓ릕\ueb97\uea99\uee9bﮝ솟욡힣캥춧쾩\ud8ab\ueaad슯펱쎳\udfb5횷\uddb9", num));
					spr_u1A.ᜁ(A_0, RecordTableEnumerator.b("䈵圷", num), A_1.RightColumn, A_1.RightColumnOffset, A_1.BottomRow, A_1.BottomRowOffset, A_1.Worksheet, RecordTableEnumerator.b("帵䰷丹䰻н漿流㝃╅⁇⽉⅋⽍⍏籑㭓♕㵗㑙\u245b㍝\u0c5fѡ\u0b63ᑥէ୩ᡫᵭ幯ᵱٳᅵ坷ṹ\u0e7bώ\uf77f\ueb81\uea83\ue185\ue587\ue689ꎋ벍ꂏꊑꊓ릕\ueb97\uea99\uee9bﮝ솟욡힣캥춧쾩\ud8ab\ueaad슯펱쎳\udfb5횷\uddb9", num));
					num2 = 18;
					continue;
				}
				case 33:
					goto IL_0545;
				case 34:
					if (A_1.ᜩ != null)
					{
						num2 = 10;
						continue;
					}
					goto IL_0285;
				case 35:
					goto IL_0387;
				case 36:
					goto IL_0361;
				case 37:
				{
					int num6 = 0;
					num2 = 30;
					continue;
				}
				case 38:
					goto IL_00E3;
				case 39:
					if (true)
					{
					}
					num2 = 9;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 16;
					continue;
				}
				num2 = 19;
				continue;
				IL_00E3:
				num2 = 3;
				continue;
				IL_0233:
				num2 = 20;
				continue;
				IL_0285:
				num2 = 27;
				continue;
				IL_029C:
				num2 = 17;
				continue;
				IL_0361:
				num4 = 0;
				num2 = 1;
				continue;
				IL_040C:
				num2 = 22;
				continue;
				IL_04BE:
				A_0.WriteStartElement(RecordTableEnumerator.b("儵䨷䨹漻丽", num), RecordTableEnumerator.b("帵䰷丹䰻н漿流㝃╅⁇⽉⅋⽍⍏籑㭓♕㵗㑙\u245b㍝\u0c5fѡ\u0b63ᑥէ୩ᡫᵭ幯ᵱٳᅵ坷ṹ\u0e7bώ\uf77f\ueb81\uea83\ue185\ue587\ue689ꎋ벍ꂏꊑꊓ릕\ueb97\uea99\uee9bﮝ솟욡힣캥춧쾩\ud8ab\ueaad슯펱쎳\udfb5횷\uddb9", num));
				A_4 *= 2;
				num2 = 4;
				continue;
				IL_0545:
				num2 = 21;
				continue;
				IL_056D:
				num2 = 14;
				continue;
				IL_05BF:
				num2 = 34;
			}
			IL_00DE:
			throw new ArgumentNullException(RecordTableEnumerator.b("䄵䨷匹䠻嬽㈿", num));
			IL_0280:
			throw new ArgumentNullException(RecordTableEnumerator.b("帵圷嘹堻嬽㈿", num));
			IL_0387:
			goto IL_0612;
			IL_05BA:
			throw new ArgumentNullException(RecordTableEnumerator.b("䔵倷嬹䰻嬽", num));
			IL_0612:
			A_0.WriteElementString(RecordTableEnumerator.b("唵吷匹夻倽㐿ف╃㉅⥇", num), RecordTableEnumerator.b("帵䰷丹䰻н漿流㝃╅⁇⽉⅋⽍⍏籑㭓♕㵗㑙\u245b㍝\u0c5fѡ\u0b63ᑥէ୩ᡫᵭ幯ᵱٳᅵ坷ṹ\u0e7bώ\uf77f\ueb81\uea83\ue185\ue587\ue689ꎋ벍ꂏꊑꊓ릕\ueb97\uea99\uee9bﮝ솟욡힣캥춧쾩\ud8ab\ueaad슯펱쎳\udfb5횷\uddb9", num), string.Empty);
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x060044D5 RID: 17621 RVA: 0x00293404 File Offset: 0x00292404
	public static bool ᜀ(IShapes A_0)
	{
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			IEnumerator enumerator = A_0.GetEnumerator();
			bool flag;
			try
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						flag = true;
						num = 3;
						continue;
					case 2:
						goto IL_00B5;
					case 3:
						goto IL_00AA;
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							num = 6;
							continue;
						}
						XlsShape xlsShape = (XlsShape)enumerator.Current;
						num = 5;
						continue;
					}
					case 5:
					{
						XlsShape xlsShape;
						if (xlsShape.EnableAlternateContent)
						{
							num = 0;
							continue;
						}
						break;
					}
					case 6:
						num = 2;
						continue;
					}
					IL_005B:
					num = 4;
					continue;
					goto IL_005B;
				}
				IL_00AA:
				return flag;
				IL_00B5:
				return false;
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
							goto IL_0118;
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
								disposable.Dispose();
								break;
							}
							num = 0;
							continue;
						case 2:
							if (disposable != null)
							{
								num = 1;
								continue;
							}
							goto IL_011A;
						}
						break;
					}
				}
				IL_0118:
				IL_011A:;
			}
			return flag;
		}
		}
	}

	// Token: 0x060044D6 RID: 17622 RVA: 0x00293540 File Offset: 0x00292540
	public RelationsCollection ᜅ(XmlWriter A_0, XlsExternWorkbook A_1)
	{
		int num = 5;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0080;
			case 1:
				if (!A_1.IsOleLink)
				{
					num = 0;
					continue;
				}
				goto IL_00AD;
			case 2:
				goto IL_0066;
			case 3:
				goto IL_00A2;
			case 4:
				if (A_1.IsInternalReference)
				{
					num = 3;
					continue;
				}
				num = 1;
				continue;
			}
			if (!A_1.IsAddInFunctions)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0066;
				}
				if (true)
				{
				}
				if (false)
				{
				}
				num = 2;
				continue;
			}
			goto IL_0082;
			IL_0066:
			num = 4;
		}
		IL_0080:
		return this.ᜄ(A_0, A_1);
		IL_0082:
		return null;
		IL_00A2:
		goto IL_0082;
		IL_00AD:
		return this.ᜃ(A_0, A_1);
	}

	// Token: 0x060044D7 RID: 17623 RVA: 0x00293604 File Offset: 0x00292604
	public RelationsCollection ᜄ(XmlWriter A_0, XlsExternWorkbook A_1)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2 = 17;
			string text;
			RelationsCollection relationsCollection;
			string text2;
			for (;;)
			{
				bool flag;
				bool flag2;
				switch (num2)
				{
				case 0:
					if (!text.StartsWith(RecordTableEnumerator.b("娻圽ⰿ❁繃楅杇敉", num)))
					{
						num2 = 21;
						continue;
					}
					goto IL_0273;
				case 1:
					if (true)
					{
					}
					text = RecordTableEnumerator.b("娻圽ⰿ❁繃楅杇敉", num) + text;
					num2 = 4;
					continue;
				case 2:
					flag = false;
					goto IL_02A1;
				case 3:
					num2 = 5;
					continue;
				case 4:
					goto IL_0140;
				case 5:
					if (!text.StartsWith(RecordTableEnumerator.b("总", num)))
					{
						goto IL_010B;
					}
					goto IL_0356;
				case 6:
					goto IL_0356;
				case 7:
					if (flag2)
					{
						num2 = 18;
						continue;
					}
					goto IL_0140;
				case 8:
					if (!text.StartsWith(RecordTableEnumerator.b("吻䨽㐿㉁繃楅杇", num)))
					{
						num2 = 23;
						continue;
					}
					goto IL_0273;
				case 9:
				{
					bool flag3;
					if (!flag3)
					{
						num2 = 10;
						continue;
					}
					num2 = 19;
					continue;
				}
				case 10:
					num2 = 16;
					continue;
				case 11:
					num2 = 20;
					continue;
				case 12:
					if (!text.Contains(RecordTableEnumerator.b("ػ戽", num)))
					{
						num2 = 3;
						continue;
					}
					goto IL_0356;
				case 13:
				{
					bool flag3;
					if (flag3)
					{
						num2 = 1;
						continue;
					}
					goto IL_0140;
				}
				case 14:
				{
					bool flag3 = File.Exists(text);
					num2 = 6;
					continue;
				}
				case 15:
					flag = text[0] != '/';
					goto IL_02A1;
				case 16:
					goto IL_028E;
				case 18:
					num2 = 12;
					continue;
				case 19:
					goto IL_02D3;
				case 20:
				{
					if (A_1.IsAddInFunctions)
					{
						num2 = 27;
						continue;
					}
					relationsCollection = new RelationsCollection();
					text2 = relationsCollection.GenerateRelationId();
					text = this.ᜀ(A_1.URL);
					bool flag3 = true;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_010B;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				}
				case 21:
					num2 = 8;
					continue;
				case 22:
					goto IL_0304;
				case 23:
					num2 = 15;
					continue;
				case 24:
					goto IL_00AB;
				case 25:
					if (!A_1.IsInternalReference)
					{
						num2 = 11;
						continue;
					}
					goto IL_011C;
				case 26:
					if (A_1 == null)
					{
						num2 = 22;
						continue;
					}
					num2 = 25;
					continue;
				case 27:
					goto IL_0183;
				}
				if (A_0 == null)
				{
					num2 = 24;
					continue;
				}
				num2 = 26;
				continue;
				IL_010B:
				num2 = 14;
				continue;
				IL_0140:
				num2 = 9;
				continue;
				IL_0273:
				num2 = 2;
				continue;
				IL_02A1:
				flag2 = flag;
				num2 = 7;
				continue;
				IL_0356:
				num2 = 13;
			}
			IL_00AB:
			throw new ArgumentNullException(RecordTableEnumerator.b("䬻䰽⤿㙁⅃㑅", num));
			IL_011C:
			return null;
			IL_0183:
			goto IL_011C;
			IL_028E:
			string text3 = RecordTableEnumerator.b("吻䨽㐿㉁繃楅杇㥉⽋♍㕏㽑㕓╕癗㝙㕛㵝\u125fൡᝣ॥\u0e67ṩ䉫൭Ὧά孳\u1975ṷᱹᕻᵽ\ue57f궁뚃뚅뢇벉ꎋﲍ\uf58fﺑ\uf593\ue295\uf197\uf599\uf29b\ued9d좟쮡풣향螧튩삫\uebad좯욱톳쒵횷\udbb9킻\uf2bd\ua9bf곁꿃雅꧇뻉\ua4cb\ue1cd꣏뻑蓓럕곗닙釛럝鏟釡跣裥迧", num);
			goto IL_0376;
			IL_02D3:
			text3 = RecordTableEnumerator.b("吻䨽㐿㉁繃楅杇㥉⽋♍㕏㽑㕓╕癗㕙ⱛ㭝\u0e5f\u1a61\u0963\u0a65\u0e67թṫ\u036dᅯٱݳ塵\u1777ࡹ᭻兽\uef7f\ue481\ue283\uef85\ueb87\uef89좋\ue18d\uf38f\ue791煉\uf395\uf697\uee99뎛겝邟銡銣覥\udaa7쾩삫쾭쒯\udbb1\udbb3\ud8b5쮷특햻캽뎿\uedc1ꇃ뻅볇꿉뻋ꃍ뇏뻑飓뿕뛗뇙賛뿝铟諡", num);
			goto IL_0376;
			IL_0304:
			throw new ArgumentNullException(RecordTableEnumerator.b("帻儽⼿⥁", num));
			IL_0376:
			string text4 = text3;
			relationsCollection[text2] = new sprᦨ(text, text4, true);
			A_0.WriteStartElement(RecordTableEnumerator.b("夻䘽㐿❁㙃⡅⥇♉K❍㹏㥑", num), RecordTableEnumerator.b("吻䨽㐿㉁繃楅杇㥉⽋♍㕏㽑㕓╕癗㕙ⱛ㭝\u0e5f\u1a61\u0963\u0a65\u0e67թṫ\u036dᅯٱݳ塵\u1777ࡹ᭻兽\uf37f\uf281\uf683\ue385\ue987\uee89ﾋ\ue68d\uf58f\uf791\ue093ﮕ\uf497떙꺛꺝邟钡讣쮥즧쎩슫", num));
			A_0.WriteStartElement(RecordTableEnumerator.b("夻䘽㐿❁㙃⡅⥇♉\u0e4b⅍㽏㥑", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("唻娽", num), RecordTableEnumerator.b("吻䨽㐿㉁繃楅杇㥉⽋♍㕏㽑㕓╕癗㕙ⱛ㭝\u0e5f\u1a61\u0963\u0a65\u0e67թṫ\u036dᅯٱݳ塵\u1777ࡹ᭻兽\uef7f\ue481\ue283\uef85\ueb87\uef89좋\ue18d\uf38f\ue791煉\uf395\uf697\uee99뎛겝邟銡銣覥\udaa7쾩삫쾭쒯\udbb1\udbb3\ud8b5쮷특햻캽뎿", num), text2);
			this.ᜁ(A_0, A_1);
			this.ᜀ(A_0, A_1);
			this.ᜂ(A_0, A_1);
			A_0.WriteEndElement();
			A_0.WriteEndElement();
			return relationsCollection;
		}
		}
	}

	// Token: 0x060044D8 RID: 17624 RVA: 0x00293A18 File Offset: 0x00292A18
	public RelationsCollection ᜃ(XmlWriter A_0, XlsExternWorkbook A_1)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2 = 11;
			string text;
			RelationsCollection relationsCollection;
			string text2;
			for (;;)
			{
				bool flag;
				bool flag2;
				switch (num2)
				{
				case 0:
					if (flag)
					{
						num2 = 20;
						continue;
					}
					goto IL_01BE;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0298;
					default:
						goto IL_02FE;
					}
					break;
				case 2:
					goto IL_0235;
				case 3:
					if (!text.StartsWith(RecordTableEnumerator.b("机", num)))
					{
						num2 = 10;
						continue;
					}
					goto IL_0286;
				case 4:
					flag2 = text[0] != '/';
					goto IL_023A;
				case 5:
				{
					bool flag3;
					if (flag3)
					{
						goto IL_0298;
					}
					goto IL_01BE;
				}
				case 6:
				{
					bool flag3;
					if (!flag3)
					{
						num2 = 18;
						continue;
					}
					num2 = 1;
					continue;
				}
				case 7:
					if (!text.Contains(RecordTableEnumerator.b("ĺ愼", num)))
					{
						num2 = 23;
						continue;
					}
					goto IL_0286;
				case 8:
				{
					if (A_1 == null)
					{
						num2 = 2;
						continue;
					}
					relationsCollection = new RelationsCollection();
					text2 = relationsCollection.GenerateRelationId();
					text = this.ᜀ(A_1.URL);
					bool flag3 = true;
					num2 = 14;
					continue;
				}
				case 9:
					flag2 = false;
					goto IL_023A;
				case 10:
				{
					bool flag3 = File.Exists(text);
					num2 = 19;
					continue;
				}
				case 12:
					num2 = 4;
					continue;
				case 13:
					text = RecordTableEnumerator.b("崺吼匾⑀祂橄框晈", num) + text;
					num2 = 22;
					continue;
				case 14:
					if (!text.StartsWith(RecordTableEnumerator.b("崺吼匾⑀祂橄框晈", num)))
					{
						num2 = 17;
						continue;
					}
					goto IL_0113;
				case 15:
					if (!text.StartsWith(RecordTableEnumerator.b("区䤼䬾ㅀ祂橄框", num)))
					{
						num2 = 12;
						continue;
					}
					goto IL_0113;
				case 16:
					goto IL_00B3;
				case 17:
					num2 = 15;
					continue;
				case 18:
					num2 = 16;
					continue;
				case 19:
					goto IL_0286;
				case 20:
					num2 = 7;
					continue;
				case 21:
					goto IL_00A2;
				case 22:
					goto IL_01BE;
				case 23:
					num2 = 3;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 21;
					continue;
				}
				num2 = 8;
				continue;
				IL_0113:
				num2 = 9;
				continue;
				IL_01BE:
				num2 = 6;
				continue;
				IL_023A:
				flag = flag2;
				num2 = 0;
				continue;
				IL_0286:
				num2 = 5;
				continue;
				IL_0298:
				num2 = 13;
			}
			IL_00A2:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰺似嘾㕀♂㝄", num));
			IL_00B3:
			if (true)
			{
			}
			string text3 = RecordTableEnumerator.b("区䤼䬾ㅀ祂橄框㩈⡊╌⩎㱐㉒♔祖㑘㉚㹜ⵞ\u0e60\u1062\u0a64Ŧᵨ䕪\u0e6cnᱰ屲\u1a74ᅶὸቺṼ\u1a7e꺀놂떄랆뾈ꒊﾌ\uea8e\ufd90\uf292\ue194ﺖ\uf698\uf59a\uee9c\uf79e좠펢횤袦톨잪\ue8ac\ud7ae얰횲잴\ud9b6\ud8b8ힺ\uf1bc횾꿀\ua8c2闄ꛆ뷈ꏊ\ue2cc럎뷐菒듔ꏖ뇘雚드곞鋠諢诤胦", num);
			goto IL_0314;
			IL_0235:
			throw new ArgumentNullException(RecordTableEnumerator.b("夺刼倾⩀", num));
			IL_02FE:
			if (false)
			{
			}
			text3 = RecordTableEnumerator.b("区䤼䬾ㅀ祂橄框㩈⡊╌⩎㱐㉒♔祖㙘⭚㡜ㅞᥠ\u0e62।Ŧ٨ᥪl\u0e6eհr孴ᡶ\u0b78ᱺ剼ၾ\ue780\ue582\uec84\ue486\uec88쾊\ue28c\uec8e\ue490ﺒ\uf094練\ued98뒚꾜꾞醠関誤햦첨잪첬\udbae\ud8b0\udcb2\udbb4쒶톸튺춼첾\ueec0곂꧄ꋆ蛈꧊Ꟍ\uaace닐\ua7d2", num);
			IL_0314:
			string text4 = text3;
			relationsCollection[text2] = new sprᦨ(text, text4, true);
			A_0.WriteStartDocument(true);
			A_0.WriteStartElement(RecordTableEnumerator.b("帺䔼䬾⑀ㅂ⭄♆╈\u074a\u244cⅎ㩐", num), RecordTableEnumerator.b("区䤼䬾ㅀ祂橄框㩈⡊╌⩎㱐㉒♔祖㙘⭚㡜ㅞᥠ\u0e62।Ŧ٨ᥪl\u0e6eհr孴ᡶ\u0b78ᱺ剼౾\uf180\uf182\ue084\ue686\ued88\uf88a\ue58c\uea8e\uf490\ue792\uf894ﮖ뚘ꦚ궜꾞鞠貢좤욦삨얪", num));
			A_0.WriteStartElement(RecordTableEnumerator.b("吺儼娾\u0d40⩂⭄ⱆ", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("䌺值匾⽀あ", num), RecordTableEnumerator.b("䤺", num), null, RecordTableEnumerator.b("区䤼䬾ㅀ祂橄框㩈⡊╌⩎㱐㉒♔祖㙘⭚㡜ㅞᥠ\u0e62।Ŧ٨ᥪl\u0e6eհr孴ᡶ\u0b78ᱺ剼ၾ\ue780\ue582\uec84\ue486\uec88쾊\ue28c\uec8e\ue490ﺒ\uf094練\ued98뒚꾜꾞醠関誤햦첨잪첬\udbae\ud8b0\udcb2\udbb4쒶톸튺춼첾", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("刺夼", num), RecordTableEnumerator.b("区䤼䬾ㅀ祂橄框㩈⡊╌⩎㱐㉒♔祖㙘⭚㡜ㅞᥠ\u0e62।Ŧ٨ᥪl\u0e6eհr孴ᡶ\u0b78ᱺ剼ၾ\ue780\ue582\uec84\ue486\uec88쾊\ue28c\uec8e\ue490ﺒ\uf094練\ued98뒚꾜꾞醠関誤햦첨잪첬\udbae\ud8b0\udcb2\udbb4쒶톸튺춼첾", num), text2);
			A_0.WriteAttributeString(RecordTableEnumerator.b("䬺似倾♀\u0a42⅄", num), A_1.ProgramId);
			A_0.WriteStartElement(RecordTableEnumerator.b("吺儼娾ࡀ㝂⁄⩆㩈", num));
			A_0.WriteStartElement(RecordTableEnumerator.b("吺儼娾ࡀ㝂⁄⩆", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("唺尼刾⑀", num), RecordTableEnumerator.b("\u1c3a", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("娺夼䤾⡀あ⁄", num), RecordTableEnumerator.b("\u0a3a", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("䬺似娾❀♂㝄ᝆ⁈⡊", num), RecordTableEnumerator.b("\u0a3a", num));
			A_0.WriteEndElement();
			A_0.WriteEndElement();
			A_0.WriteEndElement();
			A_0.WriteEndElement();
			return relationsCollection;
		}
		}
	}

	// Token: 0x060044D9 RID: 17625 RVA: 0x00293EA0 File Offset: 0x00292EA0
	private void ᜂ(XmlWriter A_0, XlsExternWorkbook A_1)
	{
		int num = 7;
		switch (0)
		{
		default:
			for (;;)
			{
				int count = A_1.Worksheets.Count;
				int num2 = 2;
				for (;;)
				{
					Dictionary<string, string> dictionary;
					int num3;
					XlsExternWorksheet xlsExternWorksheet;
					switch (num2)
					{
					case 0:
						if (dictionary == null)
						{
							num2 = 4;
							continue;
						}
						goto IL_0143;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00EE;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							goto IL_0143;
						}
						break;
					case 2:
						if (count > 0)
						{
							num2 = 8;
							continue;
						}
						return;
					case 3:
						goto IL_006F;
					case 4:
						dictionary = new Dictionary<string, string>();
						num2 = 1;
						continue;
					case 5:
						return;
					case 6:
						A_0.WriteEndElement();
						num2 = 5;
						continue;
					case 7:
						goto IL_00EE;
					case 8:
						A_0.WriteStartElement(RecordTableEnumerator.b("丼圾⑀♂ㅄ\u0346⡈㽊ⱌᱎ㑐❒", num));
						num3 = 0;
						num2 = 7;
						continue;
					case 9:
						if (num3 >= count)
						{
							num2 = 6;
							continue;
						}
						xlsExternWorksheet = A_1.Worksheets.Values[num3];
						dictionary = xlsExternWorksheet.AdditionalAttributes;
						num2 = 0;
						continue;
					}
					break;
					IL_006F:
					num2 = 9;
					continue;
					IL_00EE:
					goto IL_006F;
					IL_0143:
					dictionary[RecordTableEnumerator.b("丼圾⑀♂ㅄๆⵈ", num)] = xlsExternWorksheet.Index.ToString();
					this.ᜀ(A_0, xlsExternWorksheet.CellRecords, null, RecordTableEnumerator.b("帼娾ⵀ⽂", num), dictionary, false);
					num3++;
					num2 = 3;
				}
			}
			return;
		}
	}

	// Token: 0x060044DA RID: 17626 RVA: 0x00294048 File Offset: 0x00293048
	private void ᜁ(XmlWriter A_0, XlsExternWorkbook A_1)
	{
		int num = 10;
		for (;;)
		{
			int sheetNumber = A_1.SheetNumber;
			int num2 = 0;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					if (sheetNumber <= 0)
					{
						return;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0067;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 1:
					if (true)
					{
					}
					A_0.WriteEndElement();
					num2 = 4;
					continue;
				case 2:
					goto IL_0067;
				case 3:
					goto IL_0069;
				case 4:
					return;
				case 5:
				{
					if (num3 >= sheetNumber)
					{
						num2 = 1;
						continue;
					}
					string sheetName = A_1.GetSheetName(num3);
					A_0.WriteStartElement(RecordTableEnumerator.b("㌿⩁⅃⍅㱇щⵋ⍍㕏", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("㘿⍁⡃", num), sheetName);
					A_0.WriteEndElement();
					num3++;
					num2 = 6;
					continue;
				}
				case 6:
					goto IL_0069;
				}
				break;
				IL_0067:
				A_0.WriteStartElement(RecordTableEnumerator.b("㌿⩁⅃⍅㱇щⵋ⍍㕏⅑", num));
				num3 = 0;
				num2 = 3;
				continue;
				IL_0069:
				num2 = 5;
			}
		}
	}

	// Token: 0x060044DB RID: 17627 RVA: 0x00294168 File Offset: 0x00293168
	private void ᜀ(XmlWriter A_0, XlsExternWorkbook A_1)
	{
		int num = 4;
		int num2 = 9;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_010A;
			case 1:
				goto IL_0050;
			case 2:
			{
				if (A_1 == null)
				{
					num2 = 6;
					continue;
				}
				sprᭆ sprᭆ = A_1.ExternNames;
				int count = sprᭆ.Count;
				num2 = 7;
				continue;
			}
			case 3:
				if (true)
				{
				}
				A_0.WriteEndElement();
				num2 = 8;
				continue;
			case 4:
			{
				int count;
				int num3;
				if (num3 >= count)
				{
					num2 = 3;
					continue;
				}
				sprᭆ sprᭆ;
				this.ᜀ(A_0, sprᭆ.ᜀ(num3));
				num3++;
				num2 = 0;
				continue;
			}
			case 5:
				goto IL_010A;
			case 6:
				goto IL_00CC;
			case 7:
			{
				int count;
				if (count > 0)
				{
					num2 = 10;
					continue;
				}
				return;
			}
			case 8:
				return;
			case 10:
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
					A_0.WriteStartElement(RecordTableEnumerator.b("帹夻堽⤿ⱁ⅃≅ه⭉⅋⭍⍏", num));
					int num3 = 0;
					num2 = 5;
					continue;
				}
				}
				break;
			}
			IL_0045:
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			num2 = 2;
			continue;
			goto IL_0045;
			IL_010A:
			num2 = 4;
		}
		IL_0050:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴹主圽㐿❁㙃", num));
		IL_00CC:
		throw new ArgumentNullException(RecordTableEnumerator.b("堹医儽⬿", num));
	}

	// Token: 0x060044DC RID: 17628 RVA: 0x002942E0 File Offset: 0x002932E0
	private void ᜀ(XmlWriter A_0, sprἉ A_1)
	{
		int num = 4;
		int num2 = 3;
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
				if (A_1 == null)
				{
					num2 = 6;
					continue;
				}
				goto IL_0061;
			case 1:
				goto IL_0111;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0061;
				default:
					goto IL_0059;
				}
				break;
			case 4:
				A_0.WriteAttributeString(RecordTableEnumerator.b("䤹吻嬽┿㙁\u0d43≅", num), num3.ToString());
				num2 = 1;
				continue;
			case 5:
				if (true)
				{
				}
				if (num3 != 0)
				{
					num2 = 4;
					continue;
				}
				goto IL_013B;
			case 6:
				goto IL_0139;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			num2 = 0;
			continue;
			IL_0061:
			spr\u2141 spr_u = A_1.ᜄ();
			A_0.WriteStartElement(RecordTableEnumerator.b("帹夻堽⤿ⱁ⅃≅ه⭉⅋⭍", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("吹崻匽┿", num), A_1.ᜃ());
			num3 = (int)spr_u.ᜋ();
			num2 = 5;
		}
		IL_0059:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䴹主圽㐿❁㙃", num));
		IL_0111:
		goto IL_013B;
		IL_0139:
		throw new ArgumentNullException(RecordTableEnumerator.b("弹䐻䨽┿ぁ⩃ࡅ⥇❉⥋", num));
		IL_013B:
		A_0.WriteEndElement();
	}

	// Token: 0x060044DD RID: 17629 RVA: 0x00294430 File Offset: 0x00293430
	private void ᜊ(XmlWriter A_0, XlsWorksheet A_1)
	{
		int num = 12;
		int num2 = 10;
		for (;;)
		{
			string text;
			sprᡟ sprᡟ;
			switch (num2)
			{
			case 0:
				if (A_1 == null)
				{
					num2 = 7;
					continue;
				}
				num2 = 8;
				continue;
			case 1:
				if (spr\u1B7A.ᜀ(A_1.Shapes))
				{
					num2 = 11;
					continue;
				}
				return;
			case 2:
				goto IL_00F9;
			case 3:
				return;
			case 4:
				if (text == null)
				{
					num2 = 5;
					continue;
				}
				goto IL_00F9;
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
					if (true)
					{
					}
					sprᡟ.ᜃ(text = sprᡟ.ᜇ().GenerateRelationId());
					sprᡟ.ᜇ()[text] = null;
					num2 = 2;
					continue;
				}
				break;
			case 6:
				num2 = 1;
				continue;
			case 7:
				goto IL_00F4;
			case 8:
				if (A_1.Shapes.Count - A_1.VmlShapesCount - A_1.AutoFilters.Count <= 0)
				{
					num2 = 6;
					continue;
				}
				goto IL_005C;
			case 9:
				goto IL_0057;
			case 11:
				goto IL_005C;
			}
			if (A_0 == null)
			{
				num2 = 9;
				continue;
			}
			num2 = 0;
			continue;
			IL_005C:
			sprᡟ = A_1.DataHolder;
			text = sprᡟ.ᜊ();
			num2 = 4;
			continue;
			IL_00F9:
			A_0.WriteStartElement(RecordTableEnumerator.b("♁㙃❅㽇⍉≋⥍", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("⭁⁃", num), RecordTableEnumerator.b("⩁ぃ㉅㡇灉捋慍⍏ㅑ㱓㍕㕗㭙⽛灝ཟቡţࡥ\u1067ݩk\u086dὯqᥳ\u1775౷ॹ剻ᅽ\uf27f\ue581ꮃ\ue985\uee87\uec89\ue58b\ued8d\uf58f횑ﮓ\uf595\ued97\uf799鍊\uf09d풟趡隣隥颧鲩莫\udcad햯\udeb1햳습톷햹튻춽\ua8bfꯁ듃뗅", num), text);
			A_0.WriteEndElement();
			num2 = 3;
		}
		IL_0057:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕁㙃⽅㱇⽉㹋", num));
		IL_00F4:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅁⱃ⍅ⵇ㹉", num));
	}

	// Token: 0x060044DE RID: 17630 RVA: 0x0029461C File Offset: 0x0029361C
	internal void ᜀ(XmlWriter A_0, XlsWorksheetBase A_1)
	{
		int num = 3;
		int num2 = 5;
		string text;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00D9;
			case 1:
			{
				if (!A_1.HasVmlShapes)
				{
					num2 = 2;
					continue;
				}
				sprᡟ sprᡟ = A_1.DataHolder;
				text = sprᡟ.ᜎ();
				num2 = 4;
				continue;
			}
			case 2:
				return;
			case 3:
			{
				sprᡟ sprᡟ;
				sprᡟ.ᜄ(text = sprᡟ.ᜇ().GenerateRelationId());
				sprᡟ.ᜇ()[text] = null;
				num2 = 0;
				continue;
			}
			case 4:
				if (text == null)
				{
					num2 = 3;
					continue;
				}
				goto IL_012C;
			case 6:
				goto IL_00AC;
			case 7:
				goto IL_0064;
			case 8:
				goto IL_009E;
			}
			if (A_0 != null)
			{
				num2 = 8;
				continue;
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
				num2 = 7;
				continue;
			}
			IL_009E:
			if (A_1 == null)
			{
				num2 = 6;
			}
			else
			{
				if (true)
				{
				}
				num2 = 1;
			}
		}
		IL_0064:
		throw new ArgumentNullException(RecordTableEnumerator.b("丸䤺吼䬾⑀ㅂ", num));
		IL_00AC:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨸区堼娾㕀", num));
		IL_00D9:
		IL_012C:
		A_0.WriteStartElement(RecordTableEnumerator.b("唸帺娼帾≀㩂ń㕆⡈㱊\u244cⅎ㙐", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("倸强", num), RecordTableEnumerator.b("儸伺䤼伾筀求橄㑆⩈⍊⡌≎ぐ⁒答㡖⥘㹚㍜❞ౠར\u0364ࡦ᭨٪౬\u1b6eɰ嵲\u1a74նṸ呺ቼ\u197e\ue780\uea82\ue684\ue286춈\ue48a\uee8c搜ﲐ\uf692ﮔ\ue396뚘ꦚ궜꾞鞠貢\ud7a4슦얨쪪\ud9ac욮\udeb0\uddb2운\udfb6킸쮺캼", num), text);
		A_0.WriteEndElement();
	}

	// Token: 0x060044DF RID: 17631 RVA: 0x00294794 File Offset: 0x00293794
	private void ᜉ(XmlWriter A_0, XlsWorksheet A_1)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			for (;;)
			{
				string text;
				sprᰑ sprᰑ;
				string text2;
				sprᡟ sprᡟ;
				int num4;
				switch (num2)
				{
				case 0:
					text = RecordTableEnumerator.b("\u0945чཉ᥋ṍᑏፑSፕݗ᭙ၛढ़⅟㭡㝣", num);
					goto IL_03AD;
				case 1:
					goto IL_02A9;
				case 2:
					goto IL_0417;
				case 3:
					if (sprᰑ.ᜉ() == OleLinkType.Link)
					{
						num2 = 16;
						continue;
					}
					goto IL_016F;
				case 5:
					goto IL_0259;
				case 6:
					if (A_1 == null)
					{
						num2 = 10;
						continue;
					}
					num2 = 25;
					continue;
				case 7:
					A_0.WriteAttributeString(RecordTableEnumerator.b("≅㹇\u0b49㽋㹍㕏ㅑ⁓", num), sprᰑ.ᜍ().ToString());
					num2 = 23;
					continue;
				case 8:
					goto IL_03D1;
				case 9:
					goto IL_02C9;
				case 10:
					goto IL_04BA;
				case 11:
					text2 = sprᰑ.ᜌ();
					num2 = 17;
					continue;
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_03D1;
					default:
						goto IL_00DA;
					}
					break;
				case 13:
					if (sprᰑ.ᜉ() == OleLinkType.Embed)
					{
						num2 = 27;
						continue;
					}
					goto IL_0241;
				case 14:
					text2 = sprᡟ.ᜇ().GenerateRelationId();
					sprᰑ.ᜂ(text2);
					num2 = 5;
					continue;
				case 15:
					if (sprᰑ.ᜍ() == DVAspect.DVASPECT_ICON)
					{
						num2 = 7;
						continue;
					}
					goto IL_0472;
				case 16:
				{
					int num3 = sprᰑ.\u1715() + 1;
					string text3 = string.Format(RecordTableEnumerator.b("ᵅ㍇穉ㅋፍ煏畑獓煕罗", num), num3);
					A_0.WriteAttributeString(RecordTableEnumerator.b("⩅ⅇ⑉❋", num), text3);
					num2 = 21;
					continue;
				}
				case 17:
					if (text2 == null)
					{
						num2 = 14;
						continue;
					}
					goto IL_0259;
				case 18:
					return;
				case 19:
					num2 = 0;
					continue;
				case 20:
					if (sprᰑ.ᜉ() == OleLinkType.Embed)
					{
						num2 = 11;
						continue;
					}
					goto IL_0417;
				case 21:
					if (sprᰑ.ᜍ() != DVAspect.DVASPECT_ICON)
					{
						num2 = 19;
						continue;
					}
					num2 = 26;
					continue;
				case 22:
					goto IL_02A9;
				case 23:
					if (true)
					{
					}
					goto IL_0472;
				case 24:
				{
					if (A_1.OleObjects.Count == 0)
					{
						num2 = 18;
						continue;
					}
					text2 = null;
					sprᡟ = A_1.DataHolder;
					A_0.WriteStartElement(RecordTableEnumerator.b("⥅⑇⽉\u034bⱍ㩏㝑㝓≕⭗", num));
					sprᜭ sprᜭ = (sprᜭ)A_1.OleObjects;
					num4 = 0;
					int count = sprᜭ.Count;
					num2 = 22;
					continue;
				}
				case 25:
					if (A_1.HasOleObjects)
					{
						num2 = 28;
						continue;
					}
					return;
				case 26:
					text = RecordTableEnumerator.b("\u0945чཉ᥋ṍᑏፑSፕݗᕙቛᵝ⅟\u2e61⡣", num);
					goto IL_03AD;
				case 27:
					A_0.WriteAttributeString(RecordTableEnumerator.b("⽅ⱇ", num), RecordTableEnumerator.b("⹅㱇㹉㱋瑍罏絑❓㕕し㽙ㅛ㽝\u135f䱡\u0b63ᙥ൧ѩᑫ\u036dᱯᑱ\u1b73ѵᕷ᭹ࡻൽ깿\ued81\uf683\ue185ꞇ\ue589\uea8b\ue88d憐\uf191\uf193튕\uf797蓮\ue99b\uf39d얟첡킣覥骧骩鲫颭龯삱톳\udab5\ud9b7캹햻톽꺿뇁곃꿅룇막", num), text2);
					num2 = 29;
					continue;
				case 28:
					num2 = 24;
					continue;
				case 29:
					goto IL_0241;
				case 30:
				{
					int count;
					if (num4 >= count)
					{
						num2 = 9;
						continue;
					}
					sprᜭ sprᜭ;
					sprᰑ = (sprᰑ)sprᜭ[num4];
					num2 = 20;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 12;
					continue;
				}
				num2 = 6;
				continue;
				IL_016F:
				int shapeId = (sprᰑ.ᜂ() as XlsShape).ShapeId;
				A_0.WriteAttributeString(RecordTableEnumerator.b("㕅⁇⭉㱋⭍᥏㙑", num), shapeId.ToString());
				num2 = 13;
				continue;
				IL_03D1:
				goto IL_016F;
				IL_0241:
				A_0.WriteEndElement();
				num4++;
				num2 = 1;
				continue;
				IL_0259:
				sprᡟ.ᜇ()[text2] = null;
				num2 = 2;
				continue;
				IL_02A9:
				num2 = 30;
				continue;
				IL_03AD:
				string text4 = text;
				A_0.WriteAttributeString(RecordTableEnumerator.b("⥅⑇⽉᥋㹍㑏㍑⁓㍕", num), text4);
				num2 = 8;
				continue;
				IL_0417:
				A_0.WriteStartElement(RecordTableEnumerator.b("⥅⑇⽉\u034bⱍ㩏㝑㝓≕", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("㙅㩇╉⭋ݍ㑏", num), spr\u20E9.ᜀ(sprᰑ.ᜏ()));
				num2 = 15;
				continue;
				IL_0472:
				num2 = 3;
			}
			IL_00DA:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅅ㩇⍉㡋⭍≏", num));
			IL_02C9:
			A_0.WriteEndElement();
			return;
			IL_04BA:
			throw new ArgumentNullException(RecordTableEnumerator.b("㕅⁇⽉⥋㩍", num));
		}
		}
	}

	// Token: 0x060044E0 RID: 17632 RVA: 0x00294C68 File Offset: 0x00293C68
	internal static void ᜀ(XmlWriter A_0, XlsWorksheetBase A_1, spr\u171C A_2, RelationsCollection A_3)
	{
		int num = 16;
		int num2 = 9;
		string text;
		for (;;)
		{
			sprᡟ sprᡟ;
			switch (num2)
			{
			case 0:
				if (A_3 == null)
				{
					goto IL_006C;
				}
				goto IL_0114;
			case 1:
				goto IL_0114;
			case 2:
				goto IL_005C;
			case 3:
				goto IL_0135;
			case 4:
				num2 = 0;
				continue;
			case 5:
				goto IL_019B;
			case 6:
			{
				XlsHeaderFooterShapeCollection xlsHeaderFooterShapeCollection;
				if (xlsHeaderFooterShapeCollection.Count == 0)
				{
					num2 = 5;
					continue;
				}
				sprᡟ = A_1.DataHolder;
				text = sprᡟ.ᜅ();
				num2 = 11;
				continue;
			}
			case 7:
			{
				XlsHeaderFooterShapeCollection xlsHeaderFooterShapeCollection;
				if (xlsHeaderFooterShapeCollection != null)
				{
					num2 = 13;
					continue;
				}
				return;
			}
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006C;
				default:
					if (false)
					{
					}
					A_3 = sprᡟ.ᜇ();
					num2 = 1;
					continue;
				}
				break;
			case 10:
				goto IL_00B7;
			case 11:
				if (text == null)
				{
					num2 = 4;
					continue;
				}
				goto IL_01A0;
			case 12:
			{
				if (true)
				{
				}
				if (A_1 == null)
				{
					num2 = 10;
					continue;
				}
				XlsHeaderFooterShapeCollection xlsHeaderFooterShapeCollection = A_1.InnerHeaderFooterShapes;
				num2 = 7;
				continue;
			}
			case 13:
				num2 = 6;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			num2 = 12;
			continue;
			IL_006C:
			num2 = 8;
			continue;
			IL_0114:
			sprᡟ.ᜁ(text = A_3.GenerateRelationId());
			A_3[text] = null;
			num2 = 3;
		}
		IL_005C:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅅ㩇⍉㡋⭍≏", num));
		IL_00B7:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕅⁇⽉⥋㩍", num));
		IL_0135:
		goto IL_01A0;
		IL_019B:
		return;
		IL_01A0:
		A_0.WriteStartElement(RecordTableEnumerator.b("⩅ⵇⵉⵋⵍ⥏ᙑ♓㝕⽗㍙㉛㥝⡟②", num), A_2.ᜇ());
		A_0.WriteAttributeString(RecordTableEnumerator.b("⽅ⱇ", num), RecordTableEnumerator.b("⹅㱇㹉㱋瑍罏絑❓㕕し㽙ㅛ㽝\u135f䱡\u0b63ᙥ൧ѩᑫ\u036dᱯᑱ\u1b73ѵᕷ᭹ࡻൽ깿\ued81\uf683\ue185ꞇ\ue589\uea8b\ue88d憐\uf191\uf193튕\uf797蓮\ue99b\uf39d얟첡킣覥骧骩鲫颭龯삱톳\udab5\ud9b7캹햻톽꺿뇁곃꿅룇막", num), text);
		A_0.WriteEndElement();
	}

	// Token: 0x060044E1 RID: 17633 RVA: 0x00294E58 File Offset: 0x00293E58
	private void ᜀ(XmlWriter A_0, XlsWorksheet A_1, IDictionary<string, int> A_2)
	{
		int num = 19;
		for (;;)
		{
			IL_0009:
			switch (0)
			{
			default:
			{
				int num2 = 11;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						A_0.WriteStartElement(RecordTableEnumerator.b("⩈⑊⁌≎㑐㵒⅔᭖じ⡚⥜", num));
						int num3 = 0;
						XlsCommentsCollection innerComments;
						int count = innerComments.Count;
						num2 = 6;
						continue;
					}
					case 1:
					{
						if (A_2 == null)
						{
							num2 = 2;
							continue;
						}
						XlsCommentsCollection innerComments = A_1.InnerComments;
						int count2 = innerComments.Count;
						num2 = 4;
						continue;
					}
					case 2:
						goto IL_01A8;
					case 3:
						goto IL_0188;
					case 4:
					{
						int count2;
						if (count2 > 0)
						{
							num2 = 0;
							continue;
						}
						return;
					}
					case 5:
						goto IL_0109;
					case 6:
						goto IL_010E;
					case 7:
						if (A_1 == null)
						{
							num2 = 5;
							continue;
						}
						num2 = 1;
						continue;
					case 8:
						goto IL_010E;
					case 9:
						A_0.WriteEndElement();
						if (true)
						{
						}
						num2 = 3;
						continue;
					case 10:
						goto IL_0076;
					case 12:
					{
						int num3;
						int count;
						if (num3 >= count)
						{
							num2 = 9;
							continue;
						}
						XlsCommentsCollection innerComments;
						ICommentShape commentShape = innerComments[num3];
						this.ᜀ(A_0, commentShape, A_2);
						num3++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0009;
						default:
							if (false)
							{
							}
							num2 = 8;
							continue;
						}
						break;
					}
					}
					if (A_0 == null)
					{
						num2 = 10;
						continue;
					}
					num2 = 7;
					continue;
					IL_010E:
					num2 = 12;
				}
				break;
			}
			}
		}
		IL_0076:
		throw new ArgumentNullException(RecordTableEnumerator.b("㹈㥊\u244c㭎㑐⅒", num));
		IL_0109:
		throw new ArgumentNullException(RecordTableEnumerator.b("㩈⍊⡌⩎═", num));
		IL_0188:
		return;
		IL_01A8:
		throw new ArgumentNullException(RecordTableEnumerator.b("ⵈ≊⹌\u0e4e\u2450❒㵔㡖⭘⡚", num));
	}

	// Token: 0x060044E2 RID: 17634 RVA: 0x00295038 File Offset: 0x00294038
	private void ᜀ(XmlWriter A_0, ICommentShape A_1, IDictionary<string, int> A_2)
	{
		int num = 7;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 == null)
				{
					if (true)
					{
					}
					num2 = 4;
					continue;
				}
				num2 = 2;
				continue;
			case 1:
				goto IL_005E;
			case 2:
				if (A_2 == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_00DB;
			case 4:
				goto IL_00D9;
			case 5:
				goto IL_0046;
			}
			if (A_0 == null)
			{
				num2 = 5;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_0046:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0060:
			throw new ArgumentNullException(RecordTableEnumerator.b("帼倾ⱀ⹂⁄⥆㵈", num));
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䨼䴾⡀㝂⁄㕆", num));
		}
		IL_005E:
		throw new ArgumentNullException(RecordTableEnumerator.b("夼嘾≀ɂい㍆ⅈ⑊㽌㱎", num));
		IL_00D9:
		goto IL_0060;
		IL_00DB:
		string text = sprṔ.ᜂ(A_1.Column, A_1.Row);
		int num3 = A_2[A_1.Author];
		XlsComment xlsComment = (XlsComment)A_1;
		A_0.WriteStartElement(RecordTableEnumerator.b("帼倾ⱀ⹂⁄⥆㵈", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("似娾❀", num), text);
		A_0.WriteAttributeString(RecordTableEnumerator.b("尼䨾㕀⭂⩄㕆H⽊", num), num3.ToString());
		A_0.WriteStartElement(RecordTableEnumerator.b("䤼娾㥀㝂", num));
		this.ᜀ(A_0, xlsComment.InnerRichText.TextObject);
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x060044E3 RID: 17635 RVA: 0x002951BC File Offset: 0x002941BC
	private IDictionary<string, int> ᜈ(XmlWriter A_0, XlsWorksheet A_1)
	{
		int num = 2;
		for (;;)
		{
			IL_0009:
			switch (0)
			{
			default:
			{
				int num2 = 4;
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
							num2 = 1;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0009;
						default:
						{
							if (false)
							{
							}
							XlsCommentsCollection innerComments;
							ICommentShape commentShape = innerComments[num3];
							string author = commentShape.Author;
							num2 = 6;
							continue;
						}
						}
						break;
					}
					case 1:
						A_0.WriteEndElement();
						num2 = 9;
						continue;
					case 2:
						goto IL_0104;
					case 3:
					{
						if (A_1 == null)
						{
							num2 = 10;
							continue;
						}
						XlsCommentsCollection innerComments = A_1.InnerComments;
						int num4 = 0;
						IDictionary<string, int> dictionary = null;
						int count = innerComments.Count;
						num2 = 13;
						continue;
					}
					case 5:
					{
						string author;
						A_0.WriteElementString(RecordTableEnumerator.b("夷伹䠻嘽⼿ぁ", num), author);
						int num4;
						IDictionary<string, int> dictionary;
						dictionary.Add(author, num4);
						num4++;
						num2 = 8;
						continue;
					}
					case 6:
					{
						string author;
						IDictionary<string, int> dictionary;
						if (!dictionary.ContainsKey(author))
						{
							num2 = 5;
							continue;
						}
						goto IL_0072;
					}
					case 7:
					{
						IDictionary<string, int> dictionary = new Dictionary<string, int>();
						A_0.WriteStartElement(RecordTableEnumerator.b("夷伹䠻嘽⼿ぁ㝃", num));
						num3 = 0;
						num2 = 2;
						continue;
					}
					case 8:
						goto IL_0072;
					case 9:
					{
						IDictionary<string, int> dictionary;
						return dictionary;
					}
					case 10:
						goto IL_00F7;
					case 11:
						goto IL_006D;
					case 12:
						goto IL_0104;
					case 13:
					{
						int count;
						if (count > 0)
						{
							num2 = 7;
							continue;
						}
						IDictionary<string, int> dictionary;
						return dictionary;
					}
					}
					if (A_0 == null)
					{
						num2 = 11;
						continue;
					}
					num2 = 3;
					continue;
					IL_0072:
					num3++;
					num2 = 12;
					continue;
					IL_0104:
					num2 = 0;
				}
				break;
			}
			}
		}
		IL_006D:
		throw new ArgumentNullException(RecordTableEnumerator.b("伷䠹唻䨽┿ぁ", num));
		IL_00F7:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䬷刹夻嬽㐿", num));
	}

	// Token: 0x060044E4 RID: 17636 RVA: 0x002953C8 File Offset: 0x002943C8
	private void ᜇ(XmlWriter A_0, XlsWorksheet A_1)
	{
		int num = 9;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return;
			case 1:
				A_0.WriteStartElement(RecordTableEnumerator.b("嬾⡀⹂⁄⥆㩈≊≌ⅎ", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("䴾⑀╂", num), A_1.AllocatedRange.RangeAddressLocal);
				A_0.WriteEndElement();
				num2 = 0;
				continue;
			case 2:
				if (A_1.FirstColumn > 0)
				{
					goto IL_0091;
				}
				return;
			case 3:
				if (A_1.LastColumn <= A_1.Workbook.MaxColumnCount)
				{
					num2 = 1;
					continue;
				}
				return;
			case 5:
				num2 = 2;
				continue;
			case 6:
				goto IL_0053;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0091;
				default:
					if (false)
					{
					}
					num2 = 3;
					continue;
				}
				break;
			case 8:
				if (A_1.FirstRow > 0)
				{
					num2 = 5;
					continue;
				}
				return;
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				num2 = 6;
				continue;
			}
			num2 = 8;
			continue;
			IL_0091:
			num2 = 7;
		}
		IL_0053:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠾㍀⩂ㅄ≆㭈", num));
	}

	// Token: 0x060044E5 RID: 17637 RVA: 0x00295518 File Offset: 0x00294518
	private void ᜆ(XmlWriter A_0, XlsWorksheet A_1)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			ViewMode viewMode;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_021E:
				viewMode = A_1.ViewMode;
				num2 = 12;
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
				IXLSRange topLeftCell;
				switch (num2)
				{
				case 0:
					goto IL_02DE;
				case 1:
					A_0.WriteAttributeString(RecordTableEnumerator.b("䴺吼娾㙀", num), RecordTableEnumerator.b("䬺尼堾⑀ł㝄≆⡈⁊ᵌ㵎㑐╒㱔㉖⹘", num));
					num2 = 14;
					continue;
				case 2:
				{
					if (A_1 == null)
					{
						num2 = 7;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("䠺唼娾⑀㝂ፄ⹆ⱈ㱊㹌", num));
					A_0.WriteStartElement(RecordTableEnumerator.b("䠺唼娾⑀㝂ፄ⹆ⱈ㱊", num));
					IWorkbook workbook = A_1.Workbook;
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("䰺吼儾╀ⱂ㉄ᝆ㭈⑊㥌⩎㉐❒㱔㡖㝘", num), workbook.IsWindowProtection, false);
					topLeftCell = A_1.TopLeftCell;
					num2 = 5;
					continue;
				}
				case 3:
					if (topLeftCell != null)
					{
						num2 = 17;
						continue;
					}
					goto IL_038A;
				case 4:
					num2 = 3;
					continue;
				case 5:
					if (!A_1.IsFreezePanes)
					{
						num2 = 4;
						continue;
					}
					goto IL_038A;
				case 6:
					goto IL_048D;
				case 7:
					goto IL_0219;
				case 8:
					goto IL_0287;
				case 9:
					goto IL_01F6;
				case 10:
					goto IL_0311;
				case 12:
					switch (viewMode)
					{
					case ViewMode.Normal:
						A_0.WriteAttributeString(RecordTableEnumerator.b("䴺吼娾㙀", num), RecordTableEnumerator.b("唺刼䴾ⱀ≂⥄", num));
						num2 = 9;
						continue;
					case ViewMode.Preview:
						A_0.WriteAttributeString(RecordTableEnumerator.b("䴺吼娾㙀", num), RecordTableEnumerator.b("䬺尼堾⑀ł㝄≆⡈⁊ᵌ㵎㑐╒㱔㉖⹘", num));
						num2 = 13;
						continue;
					case ViewMode.Layout:
						A_0.WriteAttributeString(RecordTableEnumerator.b("䴺吼娾㙀", num), RecordTableEnumerator.b("䬺尼堾⑀ག⑄㹆♈㹊㥌", num));
						num2 = 10;
						continue;
					default:
						num2 = 15;
						continue;
					}
					break;
				case 13:
					goto IL_0282;
				case 14:
					goto IL_00F5;
				case 15:
					num2 = 0;
					continue;
				case 16:
					goto IL_038A;
				case 17:
					num2 = 22;
					continue;
				case 18:
					if (A_1.WindowTwo.ᜍ())
					{
						num2 = 1;
						continue;
					}
					goto IL_021E;
				case 19:
					if (!A_1.WindowTwo.ᜅ())
					{
						num2 = 20;
						continue;
					}
					goto IL_048D;
				case 20:
					A_0.WriteAttributeString(RecordTableEnumerator.b("强堼夾\u2040㙂⥄㍆\u0e48㥊\u244c⭎ቐ㱒㥔㡖⭘", num), RecordTableEnumerator.b("\u0b3a", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("堺刼匾⹀ㅂ\u0c44⍆", num), ((int)A_1.GridLineColor).ToString());
					num2 = 6;
					continue;
				case 21:
					goto IL_00C2;
				case 22:
					if (topLeftCell.Row == 1)
					{
						num2 = 23;
						continue;
					}
					goto IL_0287;
				case 23:
					num2 = 24;
					continue;
				case 24:
					if (topLeftCell.Column != 1)
					{
						num2 = 8;
						continue;
					}
					goto IL_038A;
				}
				if (A_0 == null)
				{
					num2 = 21;
					continue;
				}
				num2 = 2;
				continue;
				IL_0287:
				A_0.WriteAttributeString(RecordTableEnumerator.b("伺刼伾\u0d40♂⍄㍆\u0a48⹊⅌⍎", num), topLeftCell.RangeAddressLocal);
				num2 = 16;
				continue;
				IL_038A:
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("䠺唼倾㙀т㝄⹆ⵈ\u074a\u244cⅎ㑐⁒", num), A_1.GridLinesVisible, true);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("䠺唼倾㙀ᅂ⩄う\u0a48⑊⅌ݎ㑐㉒ㅔ㉖⭘⡚", num), A_1.RowColumnHeadersVisible, true);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("䠺唼倾㙀\u1942⁄㕆♈㡊", num), A_1.IsDisplayZeros, true);
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("䄺刼倾ⱀ၂♄♆╈⹊", num), A_1.Excel2007ZoomScale, 100);
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("䄺刼倾ⱀ၂♄♆╈⹊\u034c⁎⍐㹒㑔㭖", num), A_1.RealZoomScaleNormal, 0);
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("䄺刼倾ⱀ၂♄♆╈⹊Ṍ❎㑐㙒⅔᭖㡘≚㉜⩞ᕠ㕢\u0c64ɦṨ", num), A_1.RealZoomScalePageBreakView, 0);
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("䄺刼倾ⱀ၂♄♆╈⹊ᵌ⹎㙐㙒ᥔ㙖⁘㑚⡜⭞㝠\u0a62dၦ", num), A_1.RealZoomScalePageLayoutView, 0);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("䤺吼堾⥀㝂ᅄ⡆Ո⹊⭌㭎", num), A_1.IsRightToLeft, false);
				num2 = 19;
				continue;
				IL_048D:
				num2 = 18;
			}
			IL_00C2:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰺似嘾㕀♂㝄", num));
			IL_00F5:
			IL_01F6:
			goto IL_04BA;
			IL_0219:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠺唼娾⑀㝂", num));
			IL_0282:
			IL_02DE:
			IL_0311:
			IL_04BA:
			if (true)
			{
			}
			A_0.WriteAttributeString(RecordTableEnumerator.b("䰺刼䴾⩀⅂⩄⡆≈ᵊ\u244c⩎♐ᩒㅔ", num), RecordTableEnumerator.b("\u0b3a", num));
			this.ᜄ(A_0, A_1);
			this.ᜅ(A_0, A_1);
			A_0.WriteEndElement();
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x060044E6 RID: 17638 RVA: 0x00295A28 File Offset: 0x00294A28
	private void ᜅ(XmlWriter A_0, XlsWorksheet A_1)
	{
		int num = 8;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00EB:
			goto IL_0067;
		default:
			if (false)
			{
			}
			goto IL_0045;
		}
		int num2;
		IXLSRange ixlsrange;
		string rangeAddressLocal;
		for (;;)
		{
			IL_0027:
			switch (num2)
			{
			case 0:
				if (ixlsrange != null)
				{
					num2 = 5;
					continue;
				}
				return;
			case 1:
				if (A_1.Pane != null)
				{
					num2 = 4;
					continue;
				}
				goto IL_0067;
			case 2:
				return;
			case 3:
				goto IL_00EB;
			case 4:
				if (true)
				{
				}
				A_0.WriteAttributeString(RecordTableEnumerator.b("丽ℿⱁ⅃", num), ((sprᱭ.ActivePane)this.ᜀ(A_1.Pane)).ToString());
				num2 = 3;
				continue;
			case 5:
				rangeAddressLocal = ixlsrange.RangeAddressLocal;
				A_0.WriteStartElement(RecordTableEnumerator.b("䴽┿⹁⅃╅㱇⍉⍋⁍", num));
				num2 = 1;
				continue;
			}
			goto IL_0045;
		}
		return;
		IL_0045:
		ixlsrange = A_1.ᜬ();
		num2 = 0;
		goto IL_0027;
		IL_0067:
		A_0.WriteAttributeString(RecordTableEnumerator.b("弽⌿㙁ⵃぅⵇ\u0949⥋≍㱏", num), rangeAddressLocal);
		A_0.WriteAttributeString(RecordTableEnumerator.b("䴽ㄿぁ⅃⁅", num), rangeAddressLocal);
		A_0.WriteEndElement();
		num2 = 2;
		goto IL_0027;
	}

	// Token: 0x060044E7 RID: 17639 RVA: 0x00295B68 File Offset: 0x00294B68
	private void ᜄ(XmlWriter A_0, XlsWorksheet A_1)
	{
		int num = 11;
		for (;;)
		{
			IL_0009:
			switch (0)
			{
			default:
			{
				int num2 = 18;
				for (;;)
				{
					spr\u2408 spr_u;
					sprṫ sprṫ;
					switch (num2)
					{
					case 0:
					{
						string text = RecordTableEnumerator.b("❀ㅂ⩄㵆ⱈ╊", num);
						A_0.WriteAttributeString(RecordTableEnumerator.b("㉀㝂⑄㍆ⱈ", num), text);
						num2 = 15;
						continue;
					}
					case 1:
						goto IL_0317;
					case 2:
						num2 = 23;
						continue;
					case 3:
						num2 = 8;
						continue;
					case 4:
						if (A_1.VerticalSplit == 0)
						{
							num2 = 2;
							continue;
						}
						goto IL_037B;
					case 5:
						goto IL_022B;
					case 6:
						goto IL_0317;
					case 7:
						if (spr_u.ᜃ() <= 0)
						{
							num2 = 3;
							continue;
						}
						goto IL_00E7;
					case 8:
						if (spr_u.ᜄ() > 0)
						{
							num2 = 25;
							continue;
						}
						return;
					case 9:
						if (sprṫ.ᜀ())
						{
							num2 = 0;
							continue;
						}
						goto IL_0255;
					case 10:
						if (!A_1.IsFreezePanes)
						{
							num2 = 16;
							continue;
						}
						goto IL_037B;
					case 11:
						num2 = 9;
						continue;
					case 12:
						if (sprṫ.ᜁ())
						{
							num2 = 26;
							continue;
						}
						goto IL_0230;
					case 13:
						if (sprṫ.ᜁ())
						{
							num2 = 11;
							continue;
						}
						goto IL_0255;
					case 14:
						if (!sprṫ.ᜀ())
						{
							num2 = 17;
							continue;
						}
						goto IL_0230;
					case 15:
						goto IL_0317;
					case 16:
						num2 = 4;
						continue;
					case 17:
					{
						string text = RecordTableEnumerator.b("❀ㅂ⩄㵆ⱈ╊Ṍ㽎㵐㩒⅔", num);
						A_0.WriteAttributeString(RecordTableEnumerator.b("㉀㝂⑄㍆ⱈ", num), text);
						num2 = 6;
						continue;
					}
					case 19:
						num2 = 7;
						continue;
					case 20:
						goto IL_00AB;
					case 21:
						if (spr_u != null)
						{
							num2 = 19;
							continue;
						}
						return;
					case 22:
						if (A_1 == null)
						{
							num2 = 5;
							continue;
						}
						num2 = 10;
						continue;
					case 23:
						if (A_1.HorizontalSplit != 0)
						{
							num2 = 24;
							continue;
						}
						return;
					case 24:
						goto IL_037B;
					case 25:
						goto IL_00E7;
					case 26:
						num2 = 14;
						continue;
					case 27:
						return;
					}
					if (A_0 == null)
					{
						num2 = 20;
						continue;
					}
					num2 = 22;
					continue;
					IL_00E7:
					A_0.WriteStartElement(RecordTableEnumerator.b("ㅀ≂⭄≆", num));
					spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("㥀၂㕄⭆⁈㽊", num), spr_u.ᜃ(), 0);
					spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("㡀၂㕄⭆⁈㽊", num), spr_u.ᜄ(), 0);
					string text2 = sprṔ.ᜂ(spr_u.ᜅ() + 1, spr_u.ᜀ() + 1);
					A_0.WriteAttributeString(RecordTableEnumerator.b("㕀ⱂ㕄\u0b46ⱈⵊ㥌\u0c4e㑐㽒㥔", num), text2);
					string text3 = ((sprᱭ.ActivePane)spr_u.ᜆ()).ToString();
					A_0.WriteAttributeString(RecordTableEnumerator.b("\u2040⁂ㅄ⹆㽈⹊ᵌ⹎㽐㙒", num), text3);
					sprṫ = A_1.WindowTwo;
					num2 = 12;
					continue;
					IL_0230:
					num2 = 13;
					continue;
					IL_0255:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
					{
						if (true)
						{
						}
						if (false)
						{
						}
						string text = RecordTableEnumerator.b("㉀㍂⥄⹆㵈", num);
						num2 = 1;
						continue;
					}
					}
					IL_0317:
					A_0.WriteEndElement();
					num2 = 27;
					continue;
					IL_037B:
					spr_u = A_1.Pane;
					num2 = 21;
				}
				break;
			}
			}
		}
		IL_00AB:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙀ㅂⱄ㍆ⱈ㥊", num));
		IL_022B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㉀⭂⁄≆㵈", num));
	}

	// Token: 0x060044E8 RID: 17640 RVA: 0x00295F6C File Offset: 0x00294F6C
	private void ᜀ(XmlWriter A_0, Stream A_1)
	{
		int num = 15;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u1B7A.ᜀ(A_0, A_1, RecordTableEnumerator.b("㝄⡆♈㽊", num));
	}

	// Token: 0x060044E9 RID: 17641 RVA: 0x00295FC8 File Offset: 0x00294FC8
	public static void ᜀ(XmlWriter A_0, Stream A_1, string A_2)
	{
		int num = 10;
		int num2 = 7;
		for (;;)
		{
			if (true)
			{
			}
			XmlReader xmlReader;
			switch (num2)
			{
			case 0:
				num2 = 18;
				continue;
			case 1:
				return;
			case 2:
				if (!(xmlReader.Name == RecordTableEnumerator.b("㈿ⵁ⭃㉅", num)))
				{
					num2 = 0;
					continue;
				}
				goto IL_01BF;
			case 3:
				if (xmlReader.Name != A_2)
				{
					num2 = 4;
					continue;
				}
				goto IL_0164;
			case 4:
				num2 = 6;
				continue;
			case 5:
				if (!xmlReader.EOF)
				{
					num2 = 10;
					continue;
				}
				return;
			case 6:
				IL_00DE:
				if (!(xmlReader.Name != RecordTableEnumerator.b("㈿ⵁ⭃㉅", num)))
				{
					num2 = 15;
					continue;
				}
				goto IL_01D3;
			case 8:
				num2 = 9;
				continue;
			case 9:
				if (A_1.Length > 0L)
				{
					num2 = 16;
					continue;
				}
				return;
			case 10:
				num2 = 3;
				continue;
			case 11:
				num2 = 2;
				continue;
			case 12:
				goto IL_0207;
			case 13:
				goto IL_0084;
			case 14:
				if (xmlReader.NodeType == XmlNodeType.EndElement)
				{
					num2 = 1;
					continue;
				}
				goto IL_01D3;
			case 15:
				goto IL_0164;
			case 16:
				A_1.Position = 0L;
				xmlReader = UtilityMethods.ᜀ(A_1);
				num2 = 17;
				continue;
			case 17:
				goto IL_0207;
			case 18:
				goto IL_0084;
			case 19:
				if (!(xmlReader.Name == A_2))
				{
					num2 = 11;
					continue;
				}
				goto IL_01BF;
			}
			if (A_1 != null)
			{
				num2 = 8;
				continue;
			}
			break;
			IL_0084:
			num2 = 5;
			continue;
			IL_01D3:
			A_0.WriteNode(xmlReader, false);
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00DE;
			default:
				if (false)
				{
				}
				num2 = 13;
				continue;
			}
			IL_0164:
			num2 = 14;
			continue;
			IL_01BF:
			xmlReader.Read();
			num2 = 12;
			continue;
			IL_0207:
			num2 = 19;
		}
	}

	// Token: 0x060044EA RID: 17642 RVA: 0x00296208 File Offset: 0x00295208
	private void ᜀ(XmlWriter A_0, string A_1, sprᦨ A_2)
	{
		int num = 9;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_2.ᜀ())
				{
					if (true)
					{
					}
					num2 = 3;
					continue;
				}
				goto IL_0199;
			case 1:
				goto IL_008C;
			case 2:
				goto IL_00DA;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0040;
				default:
					if (false)
					{
					}
					A_0.WriteAttributeString(RecordTableEnumerator.b("款\u2040ㅂ≄≆㵈ي≌⭎㑐", num), RecordTableEnumerator.b("稾㥀㝂⁄㕆❈⩊⅌", num));
					num2 = 2;
					continue;
				}
				break;
			case 4:
				goto IL_0077;
			case 5:
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				num2 = 8;
				continue;
			case 6:
				goto IL_0048;
			case 8:
				if (A_2 == null)
				{
					num2 = 4;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("派⑀⽂⑄㍆⁈⑊⍌㱎㥐㩒╔", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("瘾╀", num), A_1);
				A_0.WriteAttributeString(RecordTableEnumerator.b("款㡀㍂⁄", num), A_2.ᜃ());
				A_0.WriteAttributeString(RecordTableEnumerator.b("款\u2040ㅂ≄≆㵈", num), A_2.ᜂ());
				num2 = 0;
				continue;
			}
			goto IL_003D;
			IL_0040:
			num2 = 6;
			continue;
			IL_003D:
			if (A_0 == null)
			{
				goto IL_0040;
			}
			num2 = 5;
		}
		IL_0048:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠾㍀⩂ㅄ≆㭈", num));
		IL_0077:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴾⑀⽂⑄㍆⁈⑊⍌", num));
		IL_008C:
		throw new ArgumentNullException(RecordTableEnumerator.b("吾⑀㩂", num));
		IL_00DA:
		IL_0199:
		A_0.WriteEndElement();
	}

	// Token: 0x060044EB RID: 17643 RVA: 0x002963B4 File Offset: 0x002953B4
	private void ᜇ(XmlWriter A_0)
	{
		int num = 13;
		int num2 = 0;
		for (;;)
		{
			int num3;
			int count;
			ITabSheets tabSheets;
			switch (num2)
			{
			case 1:
				goto IL_004B;
			case 2:
				goto IL_004D;
			case 3:
				if (num3 >= count)
				{
					num2 = 5;
					continue;
				}
				num2 = 8;
				continue;
			case 4:
				goto IL_0097;
			case 5:
				goto IL_00D7;
			case 6:
				goto IL_0117;
			case 7:
				goto IL_0097;
			case 8:
				if (((XlsWorksheetBase)tabSheets[num3]).ᜠ != null)
				{
					num2 = 6;
					continue;
				}
				goto IL_004D;
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			A_0.WriteStartElement(RecordTableEnumerator.b("あⵄ≆ⱈ㽊㹌", num));
			tabSheets = this.ᡇ.TabSheets;
			num3 = 0;
			count = tabSheets.Count;
			if (true)
			{
			}
			num2 = 4;
			continue;
			IL_004D:
			num3++;
			num2 = 7;
			continue;
			IL_0097:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0117:
				this.ᜀ(A_0, tabSheets[num3]);
				num2 = 2;
				break;
			default:
				if (false)
				{
				}
				num2 = 3;
				break;
			}
		}
		IL_004B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑂㝄⹆㵈⹊㽌", num));
		IL_00D7:
		A_0.WriteEndElement();
	}

	// Token: 0x060044EC RID: 17644 RVA: 0x002964FC File Offset: 0x002954FC
	private void ᜀ(XmlWriter A_0, ITabSheet A_1)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2 = 10;
			for (;;)
			{
				sprᡟ sprᡟ;
				string text;
				XLSXVisibility visibility;
				string text3;
				switch (num2)
				{
				case 0:
					if (sprᡟ == null)
					{
						num2 = 3;
						continue;
					}
					num2 = 13;
					continue;
				case 1:
					goto IL_00D8;
				case 2:
					goto IL_01EB;
				case 3:
					num2 = 4;
					continue;
				case 4:
					text = null;
					goto IL_0210;
				case 5:
				{
					string text2 = visibility.ToString();
					text2 = spr\u1B7A.ᜄ(text2);
					A_0.WriteAttributeString(RecordTableEnumerator.b("䠺䤼帾㕀♂", num), text2);
					num2 = 2;
					continue;
				}
				case 6:
					IL_00C6:
					if (A_1 == null)
					{
						num2 = 1;
						continue;
					}
					sprᡟ = ((XlsWorksheetBase)A_1).ᜠ;
					num2 = 0;
					continue;
				case 7:
					goto IL_007D;
				case 8:
					if (sprᡟ != null)
					{
						num2 = 9;
						continue;
					}
					goto IL_00DD;
				case 9:
					sprᡟ.ᜅ(text3);
					num2 = 11;
					continue;
				case 10:
					if (true)
					{
					}
					break;
				case 11:
					goto IL_00DD;
				case 12:
					if (text3 == null)
					{
						num2 = 15;
						continue;
					}
					goto IL_00DD;
				case 13:
					text = sprᡟ.ᜍ();
					goto IL_0210;
				case 14:
					if (visibility != XLSXVisibility.Visible)
					{
						num2 = 5;
						continue;
					}
					goto IL_026A;
				case 15:
					text3 = this.ᜂ();
					num2 = 8;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 7;
					continue;
				}
				num2 = 6;
				continue;
				IL_00DD:
				A_0.WriteStartElement(RecordTableEnumerator.b("䠺唼娾⑀㝂", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("唺尼刾⑀", num), A_1.Name);
				A_0.WriteAttributeString(RecordTableEnumerator.b("䠺唼娾⑀㝂\u0c44⍆", num), text3);
				A_0.WriteAttributeString(RecordTableEnumerator.b("刺夼", num), RecordTableEnumerator.b("区䤼䬾ㅀ祂橄框㩈⡊╌⩎㱐㉒♔祖㙘⭚㡜ㅞᥠ\u0e62।Ŧ٨ᥪl\u0e6eհr孴ᡶ\u0b78ᱺ剼ၾ\ue780\ue582\uec84\ue486\uec88쾊\ue28c\uec8e\ue490ﺒ\uf094練\ued98뒚꾜꾞醠関誤햦첨잪첬\udbae\ud8b0\udcb2\udbb4쒶톸튺춼첾", num), sprᡟ.ᜌ());
				visibility = (XLSXVisibility)A_1.Visibility;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00C6;
				default:
					if (false)
					{
					}
					num2 = 14;
					continue;
				}
				IL_0210:
				text3 = text;
				num2 = 12;
			}
			IL_007D:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰺似嘾㕀♂㝄", num));
			IL_00D8:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠺唼娾⑀㝂", num));
			IL_01EB:
			IL_026A:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x060044ED RID: 17645 RVA: 0x0029677C File Offset: 0x0029577C
	private string ᜂ()
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				XlsWorkbookObjectsCollection objects = this.ᡇ.Objects;
				num = 0;
				int num2 = 0;
				int count = objects.Count;
				int num3 = 5;
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						sprᡟ sprᡟ;
						string text = sprᡟ.ᜍ();
						num3 = 11;
						continue;
					}
					case 1:
						goto IL_0079;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0079;
						default:
						{
							if (true)
							{
							}
							if (false)
							{
							}
							if (num2 >= count)
							{
								num3 = 12;
								continue;
							}
							XlsWorksheetBase xlsWorksheetBase = (XlsWorksheetBase)objects[num2];
							sprᡟ sprᡟ = xlsWorksheetBase.DataHolder;
							num3 = 6;
							continue;
						}
						}
						break;
					case 3:
					{
						int num4;
						num = num4;
						num3 = 1;
						continue;
					}
					case 4:
						num3 = 7;
						continue;
					case 5:
						goto IL_00CA;
					case 6:
					{
						sprᡟ sprᡟ;
						if (sprᡟ != null)
						{
							num3 = 0;
							continue;
						}
						goto IL_0147;
					}
					case 7:
					{
						string text;
						int num4;
						if (int.TryParse(text, out num4))
						{
							num3 = 8;
							continue;
						}
						goto IL_0147;
					}
					case 8:
						num3 = 10;
						continue;
					case 9:
						goto IL_00CA;
					case 10:
					{
						int num4;
						if (num4 > num)
						{
							num3 = 3;
							continue;
						}
						goto IL_0147;
					}
					case 11:
					{
						string text;
						if (text != null)
						{
							num3 = 4;
							continue;
						}
						goto IL_0147;
					}
					case 12:
						goto IL_010A;
					}
					break;
					IL_00CA:
					num3 = 2;
					continue;
					IL_0147:
					num2++;
					num3 = 9;
					continue;
					IL_0079:
					goto IL_0147;
				}
			}
			IL_010A:
			return (num + 1).ToString();
		}
		}
	}

	// Token: 0x060044EE RID: 17646 RVA: 0x00296924 File Offset: 0x00295924
	private string ᜀ(spr\u25A6.ᜀ A_0)
	{
		int num = 13;
		if (A_0 == null)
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
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅂ⁄⁆⁈⑊⍌", num));
		}
		string text = sprṔ.ᜂ(A_0.ᜅ() + 1, A_0.ᜂ() + 1);
		string text2 = sprṔ.ᜂ(A_0.ᜃ() + 1, A_0.ᜇ() + 1);
		return text + RecordTableEnumerator.b("祂", num) + text2;
	}

	// Token: 0x060044EF RID: 17647 RVA: 0x002969C4 File Offset: 0x002959C4
	private void ᜀ(XmlWriter A_0, INamedRange A_1)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			for (;;)
			{
				string text;
				switch (num2)
				{
				case 0:
					goto IL_023D;
				case 1:
					if (!this.ᡇ.HasApostrophe)
					{
						num2 = 2;
						continue;
					}
					goto IL_00F0;
				case 2:
					num2 = 8;
					continue;
				case 3:
					text = RecordTableEnumerator.b("ᠺ猼績\u0c40ق穄", num);
					num2 = 0;
					continue;
				case 4:
					goto IL_0094;
				case 6:
					goto IL_0141;
				case 7:
					text = text.Replace(RecordTableEnumerator.b("\u1c3a", num), "");
					num2 = 15;
					continue;
				case 8:
					if (!this.ᜅ(text))
					{
						num2 = 7;
						continue;
					}
					goto IL_00F0;
				case 9:
					goto IL_016B;
				case 10:
					if (text.StartsWith(RecordTableEnumerator.b("ᠺ漼稾\u0740", num)))
					{
						goto IL_0112;
					}
					goto IL_016B;
				case 11:
					text = RecordTableEnumerator.b("ᠺ漼稾\u0740扂", num);
					num2 = 9;
					continue;
				case 12:
				{
					XlsName xlsName = (XlsName)A_1;
					XlsWorksheet worksheet = xlsName.Worksheet;
					string text2 = this.ᜀ(worksheet).ToString();
					A_0.WriteAttributeString(RecordTableEnumerator.b("场刼尾\u2040⽂ᙄ⽆ⱈ⹊㥌\u064e㕐", num), text2);
					num2 = 20;
					continue;
				}
				case 13:
					return;
				case 14:
					A_0.WriteStartElement(RecordTableEnumerator.b("强堼夾⡀ⵂ⁄⍆\u0748⩊⁌⩎", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("唺尼刾⑀", num), A_1.Name);
					num2 = 18;
					continue;
				case 15:
					goto IL_00F0;
				case 16:
					if (!string.IsNullOrEmpty(text))
					{
						num2 = 14;
						continue;
					}
					return;
				case 17:
					if (text == null)
					{
						num2 = 3;
						continue;
					}
					goto IL_023D;
				case 18:
					if (A_1.IsLocal)
					{
						num2 = 12;
						continue;
					}
					goto IL_0189;
				case 19:
					if (A_1 == null)
					{
						num2 = 6;
						continue;
					}
					text = ((XlsName)A_1).GetValue(this.ᡈ);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0112;
					default:
						if (false)
						{
						}
						num2 = 16;
						continue;
					}
					break;
				case 20:
					goto IL_0189;
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 19;
				continue;
				IL_00F0:
				num2 = 10;
				continue;
				IL_0112:
				num2 = 11;
				continue;
				IL_016B:
				A_0.WriteString(text);
				A_0.WriteEndElement();
				num2 = 13;
				continue;
				IL_0189:
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("区吼嬾╀♂⭄", num), !A_1.Visible, false);
				num2 = 17;
				continue;
				IL_023D:
				num2 = 1;
			}
			IL_0094:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰺似嘾㕀♂㝄", num));
			IL_0141:
			throw new ArgumentNullException(RecordTableEnumerator.b("唺尼刾⑀", num));
		}
		}
	}

	// Token: 0x060044F0 RID: 17648 RVA: 0x00296CF4 File Offset: 0x00295CF4
	private int ᜀ(XlsWorksheet A_0)
	{
		int num = 10;
		for (;;)
		{
			int num2 = -1;
			ITabSheets tabSheets = this.ᡇ.TabSheets;
			int num3 = 0;
			int num4 = 4;
			for (;;)
			{
				switch (num4)
				{
				case 0:
					goto IL_0109;
				case 1:
					goto IL_00FE;
				case 2:
					goto IL_0052;
				case 3:
					if (true)
					{
					}
					num2 = num3;
					num4 = 6;
					continue;
				case 4:
					goto IL_00FE;
				case 5:
					if (!(tabSheets[num3].Name == A_0.Name))
					{
						num3++;
						num4 = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0109;
					default:
						if (false)
						{
						}
						num4 = 3;
						continue;
					}
					break;
				case 6:
					goto IL_0052;
				case 7:
					if (num2 == -1)
					{
						num4 = 8;
						continue;
					}
					return num2;
				case 8:
					goto IL_0069;
				}
				break;
				IL_0052:
				num4 = 7;
				continue;
				IL_0109:
				if (num3 >= tabSheets.Count)
				{
					num4 = 2;
					continue;
				}
				num4 = 5;
				continue;
				IL_00FE:
				num4 = 0;
			}
		}
		IL_0069:
		throw new ArgumentException(RecordTableEnumerator.b("\u093fⱁ㉃❅⑇⍉⡋湍\u034f㩑ㅓ㍕ⱗ", num));
	}

	// Token: 0x060044F1 RID: 17649 RVA: 0x00296E28 File Offset: 0x00295E28
	private bool ᜅ(string A_0)
	{
		for (;;)
		{
			char[] array = A_0.ToCharArray();
			int num = 0;
			int num2 = array.Length;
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
				int num3 = 3;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						return true;
					case 1:
						if (!char.IsLetterOrDigit(array[num]))
						{
							num3 = 0;
							continue;
						}
						if (true)
						{
						}
						num++;
						num3 = 5;
						continue;
					case 2:
						if (num >= num2)
						{
							num3 = 4;
							continue;
						}
						num3 = 1;
						continue;
					case 3:
						goto IL_0094;
					case 4:
						return false;
					case 5:
						goto IL_0094;
					}
					break;
					IL_0094:
					num3 = 2;
				}
				break;
			}
			}
		}
		return true;
	}

	// Token: 0x060044F2 RID: 17650 RVA: 0x00296EE8 File Offset: 0x00295EE8
	private void ᜆ(XmlWriter A_0)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num2 = 2;
			for (;;)
			{
				int num3;
				int count;
				XlsFontsCollection innerFonts;
				switch (num2)
				{
				case 0:
					goto IL_0116;
				case 1:
					goto IL_0116;
				case 3:
				{
					if (num3 >= count)
					{
						num2 = 4;
						continue;
					}
					IFont font = innerFonts[num3];
					this.ᜀ(A_0, font, RecordTableEnumerator.b("娻儽⸿㙁", num));
					num3++;
					num2 = 0;
					continue;
				}
				case 4:
					goto IL_0135;
				case 5:
					goto IL_0055;
				}
				IL_0049:
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				innerFonts = this.ᡇ.InnerFonts;
				count = innerFonts.Count;
				A_0.WriteStartElement(RecordTableEnumerator.b("娻儽⸿㙁㝃", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("弻儽㔿ⱁぃ", num), count.ToString());
				num3 = 0;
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
				goto IL_0049;
				IL_0116:
				num2 = 3;
			}
			IL_0055:
			throw new ArgumentNullException(RecordTableEnumerator.b("䬻䰽⤿㙁⅃㑅", num));
			IL_0135:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x060044F3 RID: 17651 RVA: 0x00297034 File Offset: 0x00296034
	private void ᜀ(XmlWriter A_0, IFont A_1, string A_2)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 8;
			for (;;)
			{
				int charSet;
				FontUnderlineType underline;
				string text2;
				switch (num2)
				{
				case 0:
					if (charSet != 1)
					{
						num2 = 4;
						continue;
					}
					goto IL_015D;
				case 1:
					goto IL_0309;
				case 2:
					A_0.WriteElementString(RecordTableEnumerator.b("⑅", num), string.Empty);
					num2 = 1;
					continue;
				case 3:
				{
					A_0.WriteStartElement(RecordTableEnumerator.b("㍅", num));
					string text = underline.ToString();
					text = char.ToLower(text[0]) + UtilityMethods.ᜀ(text);
					A_0.WriteAttributeString(RecordTableEnumerator.b("ぅ⥇♉", num), text);
					A_0.WriteEndElement();
					num2 = 14;
					continue;
				}
				case 4:
					A_0.WriteStartElement(RecordTableEnumerator.b("╅⁇⭉㹋㵍㕏♑", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("ぅ⥇♉", num), charSet.ToString());
					A_0.WriteEndElement();
					num2 = 17;
					continue;
				case 5:
					goto IL_01C5;
				case 6:
					A_0.WriteStartElement(RecordTableEnumerator.b("ぅⵇ㡉㡋ཌྷ㱏㭑㍓㡕", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("ぅ⥇♉", num), A_1.VerticalAlignment.ToString().ToLower(CultureInfo.InvariantCulture));
					A_0.WriteEndElement();
					num2 = 27;
					continue;
				case 7:
					this.ᜃ(A_0, RecordTableEnumerator.b("╅❇♉⍋㱍", num), (A_1 as IInternalFont).Font.OColor);
					num2 = 5;
					continue;
				case 9:
					A_0.WriteElementString(RecordTableEnumerator.b("㕅㱇㡉╋╍㕏", num), string.Empty);
					num2 = 19;
					continue;
				case 10:
					if (A_1.IsBold)
					{
						num2 = 2;
						continue;
					}
					goto IL_0309;
				case 11:
					if (true)
					{
					}
					if (underline != FontUnderlineType.None)
					{
						num2 = 3;
						continue;
					}
					goto IL_01ED;
				case 12:
					goto IL_00B0;
				case 13:
					if (A_1.IsStrikethrough)
					{
						num2 = 9;
						continue;
					}
					goto IL_03C6;
				case 14:
					goto IL_01ED;
				case 15:
					goto IL_0349;
				case 16:
					if (A_1.IsItalic)
					{
						num2 = 26;
						continue;
					}
					goto IL_034E;
				case 17:
					goto IL_015D;
				case 18:
					if (A_1.VerticalAlignment != FontVertialAlignmentType.Baseline)
					{
						num2 = 6;
						continue;
					}
					goto IL_04C9;
				case 19:
					goto IL_03C6;
				case 20:
					goto IL_034E;
				case 21:
					if (A_1 == null)
					{
						num2 = 15;
						continue;
					}
					A_0.WriteStartElement(A_2);
					num2 = 10;
					continue;
				case 22:
					if (A_1.KnownColor != (ExcelColors)32767)
					{
						num2 = 7;
						continue;
					}
					goto IL_01C5;
				case 23:
					if (A_2 == RecordTableEnumerator.b("㑅ᡇ㡉", num))
					{
						num2 = 24;
						continue;
					}
					goto IL_00B0;
				case 24:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02E7;
					default:
						if (false)
						{
						}
						text2 = RecordTableEnumerator.b("㑅\u0e47╉≋㩍", num);
						num2 = 12;
						continue;
					}
					break;
				case 25:
					goto IL_00AB;
				case 26:
					A_0.WriteElementString(RecordTableEnumerator.b("⽅", num), string.Empty);
					goto IL_02E7;
				case 27:
					goto IL_02C9;
				}
				if (A_0 == null)
				{
					num2 = 25;
					continue;
				}
				num2 = 21;
				continue;
				IL_00B0:
				A_0.WriteStartElement(text2);
				A_0.WriteAttributeString(RecordTableEnumerator.b("ぅ⥇♉", num), A_1.FontName);
				A_0.WriteEndElement();
				charSet = (int)((XlsFont)A_1).CharSet;
				num2 = 0;
				continue;
				IL_015D:
				num2 = 22;
				continue;
				IL_01C5:
				num2 = 18;
				continue;
				IL_01ED:
				num2 = 13;
				continue;
				IL_02E7:
				num2 = 20;
				continue;
				IL_0309:
				num2 = 16;
				continue;
				IL_034E:
				underline = A_1.Underline;
				num2 = 11;
				continue;
				IL_03C6:
				A_0.WriteStartElement(RecordTableEnumerator.b("㕅㉇", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("ぅ⥇♉", num), XmlConvert.ToString(A_1.Size));
				A_0.WriteEndElement();
				text2 = RecordTableEnumerator.b("⡅⥇❉⥋", num);
				num2 = 23;
			}
			IL_00AB:
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅅ㩇⍉㡋⭍≏", num));
			IL_02C9:
			goto IL_04C9;
			IL_0349:
			throw new ArgumentNullException(RecordTableEnumerator.b("⁅❇⑉㡋", num));
			IL_04C9:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x060044F4 RID: 17652 RVA: 0x00297510 File Offset: 0x00296510
	private void ᜃ(XmlWriter A_0, string A_1, OColor A_2)
	{
		int num = 19;
		switch (0)
		{
		default:
			for (;;)
			{
				A_0.WriteStartElement(A_1);
				ColorType colorType = A_2.ColorType;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00CE;
				default:
				{
					if (false)
					{
					}
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00FE;
						case 1:
							goto IL_00CE;
						case 2:
							if (true)
							{
							}
							num2 = 4;
							continue;
						case 3:
							switch (colorType)
							{
							case ColorType.Known:
								A_0.WriteAttributeString(RecordTableEnumerator.b("⁈╊⥌⩎⥐㙒ㅔ", num), A_2.Value.ToString());
								num2 = 0;
								continue;
							case ColorType.RGB:
								A_0.WriteAttributeString(RecordTableEnumerator.b("㭈ⱊ⽌", num), A_2.Value.ToString(RecordTableEnumerator.b("ᅈ絊", num)));
								num2 = 1;
								continue;
							case ColorType.Theme:
								A_0.WriteAttributeString(RecordTableEnumerator.b("㵈⍊⡌≎㑐", num), A_2.Value.ToString());
								num2 = 5;
								continue;
							default:
								num2 = 2;
								continue;
							}
							break;
						case 4:
							goto IL_0114;
						case 5:
							goto IL_0144;
						}
						break;
					}
					break;
				}
				}
			}
			IL_00CE:
			IL_00FE:
			IL_0114:
			IL_0144:
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("㵈≊⍌㭎", num), A_2.Tint, 0.0);
			A_0.WriteEndElement();
			return;
		}
	}

	// Token: 0x060044F5 RID: 17653 RVA: 0x0029768C File Offset: 0x0029668C
	private void ᜅ(XmlWriter A_0)
	{
		int num = 11;
		int num2 = 7;
		for (;;)
		{
			int count;
			List<spr\u240D> list;
			switch (num2)
			{
			case 0:
				return;
			case 1:
				goto IL_00B8;
			case 2:
				goto IL_0082;
			case 3:
				goto IL_0047;
			case 4:
			{
				int num3;
				if (num3 >= count)
				{
					num2 = 1;
					continue;
				}
				if (true)
				{
				}
				this.ᜀ(A_0, list[num3]);
				num3++;
				num2 = 2;
				continue;
			}
			case 5:
				goto IL_0082;
			case 6:
			{
				if (count == 0)
				{
					num2 = 0;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("⽀㙂⡄ņ⑈㽊㹌", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("≀ⱂい⥆㵈", num), count.ToString());
				int num3 = 0;
				num2 = 5;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			list = this.ᡇ.InnerFormats.ᜀ(ExcelVersion.Version2007);
			count = list.Count;
			num2 = 6;
			continue;
			IL_0082:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0047;
			default:
				if (false)
				{
				}
				num2 = 4;
				break;
			}
		}
		IL_0047:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙀ㅂⱄ㍆ⱈ㥊", num));
		IL_00B8:
		A_0.WriteEndElement();
	}

	// Token: 0x060044F6 RID: 17654 RVA: 0x002977E0 File Offset: 0x002967E0
	private void ᜀ(XmlWriter A_0, spr\u240D A_1)
	{
		int num = 1;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("夶䰸嘺笼刾㕀", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("夶䰸嘺笼刾㕀\u0a42⅄", num), A_1.ᜀ().ToString());
				string text = A_1.ᜁ();
				num2 = 2;
				continue;
			}
			case 1:
				goto IL_010C;
			case 2:
				if (A_1.ᜁ().Equals(RecordTableEnumerator.b("搶䴸娺匼嬾\u2040ㅂ⅄", num)))
				{
					num2 = 6;
					continue;
				}
				goto IL_012C;
			case 4:
				goto IL_012A;
			case 5:
				goto IL_0043;
			case 6:
			{
				if (true)
				{
				}
				string text = RecordTableEnumerator.b("瀶尸唺堼䴾\u2040⽂", num);
				num2 = 1;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 5;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_0043:
		throw new ArgumentNullException(RecordTableEnumerator.b("䀶䬸刺䤼娾㍀", num));
		IL_00B8:
		throw new ArgumentNullException(RecordTableEnumerator.b("儶嘸䤺值帾㕀", num));
		IL_010C:
		goto IL_012C;
		IL_012A:
		goto IL_00B8;
		IL_012C:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_00B8;
		default:
		{
			if (false)
			{
			}
			string text;
			A_0.WriteAttributeString(RecordTableEnumerator.b("儶嘸䤺值帾㕀B⩄⍆ⱈ", num), text);
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x060044F7 RID: 17655 RVA: 0x00297950 File Offset: 0x00296950
	private int[] ᜄ(XmlWriter A_0)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 8;
			int[] array2;
			for (;;)
			{
				XlsFill xlsFill;
				int num4;
				XlsFill[] array;
				int num5;
				int count;
				sprᢖ sprᢖ;
				Dictionary<XlsFill, int> dictionary;
				switch (num2)
				{
				case 0:
					goto IL_037A;
				case 1:
					xlsFill = new XlsFill();
					xlsFill.Pattern = ExcelPatternType.None;
					xlsFill.PatternColorObject.SetKnownColor(ExcelColors.BlackCustom);
					xlsFill.OColor.SetKnownColor((ExcelColors)65);
					num2 = 22;
					continue;
				case 2:
				{
					int num3;
					if (num3 > num4)
					{
						num2 = 11;
						continue;
					}
					this.ᜄ(A_0, array[num3]);
					num3++;
					num2 = 25;
					continue;
				}
				case 3:
					if (num5 >= count)
					{
						num2 = 4;
						continue;
					}
					num2 = 7;
					continue;
				case 4:
				{
					A_0.WriteStartElement(RecordTableEnumerator.b("倵儷嘹倻䴽", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("唵圷伹刻䨽", num), (num4 + 1).ToString());
					int num3 = 0;
					num2 = 23;
					continue;
				}
				case 5:
					goto IL_0391;
				case 6:
					goto IL_00AB;
				case 7:
					if (num4 == -1)
					{
						num2 = 1;
						continue;
					}
					num2 = 16;
					continue;
				case 9:
					goto IL_00B0;
				case 10:
					Array.Resize<XlsFill>(ref array, num4 + 1);
					num2 = 5;
					continue;
				case 11:
					goto IL_027D;
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0380;
					default:
						if (false)
						{
						}
						xlsFill = new XlsFill();
						xlsFill.Pattern = ExcelPatternType.Percent10;
						xlsFill.PatternColorObject.SetKnownColor(ExcelColors.BlackCustom);
						xlsFill.OColor.SetKnownColor((ExcelColors)65);
						num2 = 18;
						continue;
					}
					break;
				case 13:
					num2 = 21;
					continue;
				case 14:
					goto IL_011F;
				case 15:
					if (num4 != 0)
					{
						num2 = 13;
						continue;
					}
					goto IL_00B0;
				case 16:
					if (num4 == 0)
					{
						num2 = 12;
						continue;
					}
					xlsFill = new XlsFill(sprᢖ.ᜁ(num5));
					num2 = 27;
					continue;
				case 17:
					goto IL_037A;
				case 18:
					goto IL_034B;
				case 19:
					array2[num5] = dictionary[xlsFill];
					num2 = 0;
					continue;
				case 20:
					if (dictionary.ContainsKey(xlsFill))
					{
						num2 = 19;
						continue;
					}
					num4 = dictionary.Count;
					dictionary.Add(xlsFill, num4);
					num2 = 26;
					continue;
				case 21:
					if (num4 == 1)
					{
						num2 = 9;
						continue;
					}
					goto IL_037A;
				case 22:
					goto IL_034B;
				case 23:
					goto IL_025C;
				case 24:
					goto IL_011F;
				case 25:
					goto IL_025C;
				case 26:
					if (num4 >= array.Length)
					{
						num2 = 10;
						continue;
					}
					goto IL_0391;
				case 27:
					goto IL_034B;
				}
				if (A_0 == null)
				{
					num2 = 6;
					continue;
				}
				dictionary = new Dictionary<XlsFill, int>();
				sprᢖ = this.ᡇ.InnerExtFormats;
				count = sprᢖ.Count;
				array2 = new int[count];
				array = new XlsFill[count];
				num4 = -1;
				num5 = 0;
				num2 = 24;
				continue;
				IL_00B0:
				num5--;
				num2 = 17;
				continue;
				IL_011F:
				num2 = 3;
				continue;
				IL_025C:
				num2 = 2;
				continue;
				IL_034B:
				if (true)
				{
				}
				num2 = 20;
				continue;
				IL_0380:
				num2 = 14;
				continue;
				IL_037A:
				num5++;
				goto IL_0380;
				IL_0391:
				array[num4] = xlsFill;
				array2[num5] = num4;
				num2 = 15;
			}
			IL_00AB:
			throw new ArgumentNullException(RecordTableEnumerator.b("䄵䨷匹䠻嬽㈿", num));
			IL_027D:
			A_0.WriteEndElement();
			return array2;
		}
		}
	}

	// Token: 0x060044F8 RID: 17656 RVA: 0x00297D40 File Offset: 0x00296D40
	private void ᜄ(XmlWriter A_0, XlsFill A_1)
	{
		int num = 8;
		if (true)
		{
		}
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				this.ᜂ(A_0, A_1);
				num2 = 7;
				continue;
			case 2:
				goto IL_00D5;
			case 3:
				if (A_1.Pattern == ExcelPatternType.Gradient)
				{
					num2 = 0;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004C;
				default:
					if (false)
					{
					}
					this.ᜃ(A_0, A_1);
					num2 = 4;
					continue;
				}
				break;
			case 4:
				goto IL_00BA;
			case 5:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("堽⤿⹁⡃", num));
				num2 = 3;
				continue;
			case 6:
				goto IL_004C;
			case 7:
				goto IL_005E;
			}
			if (A_0 == null)
			{
				num2 = 6;
			}
			else
			{
				num2 = 5;
			}
		}
		IL_004C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䤽㈿⭁ぃ⍅㩇", num));
		IL_005E:
		IL_00BA:
		goto IL_0120;
		IL_00D5:
		throw new ArgumentNullException(RecordTableEnumerator.b("昽ⰿㅁɃ⽅⑇♉", num));
		IL_0120:
		A_0.WriteEndElement();
	}

	// Token: 0x060044F9 RID: 17657 RVA: 0x00297E74 File Offset: 0x00296E74
	private void ᜃ(XmlWriter A_0, XlsFill A_1)
	{
		int num = 3;
		int num2 = 1;
		for (;;)
		{
			OColor ocolor;
			switch (num2)
			{
			case 0:
				goto IL_0093;
			case 2:
				if (ocolor.ColorType == ColorType.Known)
				{
					num2 = 7;
					continue;
				}
				goto IL_0153;
			case 3:
				if (ocolor.ᜂ(this.ᡇ) != (ExcelColors)65)
				{
					num2 = 6;
					continue;
				}
				goto IL_012C;
			case 4:
				if (ocolor.ColorType == ColorType.Known)
				{
					num2 = 12;
					continue;
				}
				goto IL_0075;
			case 5:
				if (ocolor.ᜂ(this.ᡇ) != ExcelColors.BlackCustom)
				{
					num2 = 10;
					continue;
				}
				goto IL_0278;
			case 6:
				goto IL_0075;
			case 7:
				num2 = 5;
				continue;
			case 8:
				goto IL_00E8;
			case 9:
				if (A_1.Pattern == ExcelPatternType.Solid)
				{
					num2 = 14;
					continue;
				}
				ocolor = A_1.PatternColorObject;
				num2 = 4;
				continue;
			case 10:
				goto IL_0153;
			case 11:
				goto IL_01D6;
			case 12:
				num2 = 3;
				continue;
			case 13:
				goto IL_0070;
			case 14:
				this.ᜀ(A_0, RecordTableEnumerator.b("弸尺縼倾ⵀⱂ㝄", num), A_1.OColor);
				this.ᜀ(A_0, RecordTableEnumerator.b("嬸尺縼倾ⵀⱂ㝄", num), A_1.PatternColorObject);
				num2 = 11;
				continue;
			case 15:
				if (A_1 == null)
				{
					num2 = 8;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("䤸娺䤼䬾⑀ㅂ⭄ņ⁈❊⅌", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("䤸娺䤼䬾⑀ㅂ⭄ፆえ㭊⡌", num), this.ᜀ(A_1.Pattern));
				num2 = 9;
				continue;
			case 16:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0093;
				default:
					goto IL_018A;
				}
				break;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 13;
				continue;
			}
			num2 = 15;
			continue;
			IL_0075:
			this.ᜀ(A_0, RecordTableEnumerator.b("弸尺縼倾ⵀⱂ㝄", num), ocolor);
			num2 = 0;
			continue;
			IL_012C:
			ocolor = A_1.OColor;
			num2 = 2;
			continue;
			IL_0093:
			goto IL_012C;
			IL_0153:
			this.ᜀ(A_0, RecordTableEnumerator.b("嬸尺縼倾ⵀⱂ㝄", num), ocolor);
			num2 = 16;
		}
		IL_0070:
		throw new ArgumentNullException(RecordTableEnumerator.b("丸䤺吼䬾⑀ㅂ", num));
		IL_00E8:
		throw new ArgumentNullException(RecordTableEnumerator.b("愸场丼社⡀⽂⥄", num));
		IL_018A:
		if (false)
		{
		}
		IL_01D6:
		IL_0278:
		A_0.WriteEndElement();
	}

	// Token: 0x060044FA RID: 17658 RVA: 0x00298100 File Offset: 0x00297100
	private void ᜂ(XmlWriter A_0, XlsFill A_1)
	{
		int num = 3;
		int num2 = 9;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00EC;
			case 1:
				goto IL_00C1;
			case 2:
			{
				GradientStyleType gradientStyle;
				if (gradientStyle != GradientStyleType.From_Center)
				{
					num2 = 8;
					continue;
				}
				goto IL_00EC;
			}
			case 3:
			{
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("常䤺尼嬾⡀♂⭄㍆\u0f48≊⅌⍎", num));
				GradientStyleType gradientStyle = A_1.GradientStyle;
				num2 = 2;
				continue;
			}
			case 4:
				goto IL_004C;
			case 5:
				goto IL_011B;
			case 6:
			{
				GradientStyleType gradientStyle;
				if (gradientStyle == GradientStyleType.From_Corner)
				{
					num2 = 0;
					continue;
				}
				this.ᜁ(A_0, A_1);
				num2 = 7;
				continue;
			}
			case 7:
				goto IL_00D6;
			case 8:
				num2 = 6;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 3;
			continue;
			IL_00EC:
			this.ᜀ(A_0, A_1);
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0131;
			default:
				if (false)
				{
				}
				num2 = 5;
				break;
			}
		}
		IL_004C:
		throw new ArgumentNullException(RecordTableEnumerator.b("丸䤺吼䬾⑀ㅂ", num));
		IL_00C1:
		throw new ArgumentNullException(RecordTableEnumerator.b("弸刺儼匾", num));
		IL_00D6:
		IL_011B:
		IL_0131:
		if (true)
		{
		}
		A_0.WriteEndElement();
	}

	// Token: 0x060044FB RID: 17659 RVA: 0x0029824C File Offset: 0x0029724C
	private void ᜁ(XmlWriter A_0, XlsFill A_1)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			double num2;
			for (;;)
			{
				GradientStyleType gradientStyle = A_1.GradientStyle;
				GradientVariantsType gradientVariant = A_1.GradientVariant;
				num2 = 0.0;
				int num3 = 28;
				for (;;)
				{
					double num4;
					double num5;
					double num6;
					double num7;
					switch (num3)
					{
					case 0:
						num4 = (double)315;
						goto IL_037A;
					case 1:
						goto IL_0260;
					case 2:
						goto IL_0388;
					case 3:
						num5 = (double)45;
						goto IL_036A;
					case 4:
						goto IL_0378;
					case 5:
						num3 = 16;
						continue;
					case 6:
						if (gradientVariant != GradientVariantsType.ShadingVariants1)
						{
							num3 = 22;
							continue;
						}
						num3 = 7;
						continue;
					case 7:
						num4 = (double)135;
						goto IL_037A;
					case 8:
						num6 = (double)0;
						goto IL_0328;
					case 9:
					{
						GradientStyleType gradientStyleType = gradientStyle;
						num3 = 17;
						continue;
					}
					case 10:
						goto IL_0151;
					case 11:
					{
						GradientStyleType gradientStyleType2;
						switch (gradientStyleType2)
						{
						case GradientStyleType.Horizontal:
							num3 = 13;
							continue;
						case GradientStyleType.Vertical:
							num3 = 19;
							continue;
						case GradientStyleType.Diagonl_Up:
							num3 = 21;
							continue;
						case GradientStyleType.Diagonl_Down:
							num3 = 6;
							continue;
						default:
							num3 = 18;
							continue;
						}
						break;
					}
					case 12:
						num3 = 26;
						continue;
					case 13:
						if (gradientVariant != GradientVariantsType.ShadingVariants1)
						{
							num3 = 5;
							continue;
						}
						num3 = 24;
						continue;
					case 14:
						num3 = 23;
						continue;
					case 15:
						num3 = 30;
						continue;
					case 16:
						num7 = (double)270;
						goto IL_038A;
					case 17:
					{
						GradientStyleType gradientStyleType;
						switch (gradientStyleType)
						{
						case GradientStyleType.Horizontal:
							num2 = 90.0;
							num3 = 29;
							continue;
						case GradientStyleType.Vertical:
							goto IL_02C7;
						case GradientStyleType.Diagonl_Up:
							num2 = 45.0;
							num3 = 20;
							continue;
						case GradientStyleType.Diagonl_Down:
							num2 = 135.0;
							num3 = 1;
							continue;
						default:
							num3 = 14;
							continue;
						}
						break;
					}
					case 18:
						num3 = 10;
						continue;
					case 19:
						if (gradientVariant != GradientVariantsType.ShadingVariants1)
						{
							num3 = 15;
							continue;
						}
						goto IL_0169;
					case 20:
						goto IL_00F9;
					case 21:
						if (gradientVariant != GradientVariantsType.ShadingVariants1)
						{
							num3 = 12;
							continue;
						}
						num3 = 3;
						continue;
					case 22:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0169;
						default:
							if (false)
							{
							}
							num3 = 0;
							continue;
						}
						break;
					case 23:
						goto IL_026E;
					case 24:
						num7 = (double)90;
						goto IL_038A;
					case 25:
						goto IL_0336;
					case 26:
						num5 = (double)225;
						goto IL_036A;
					case 27:
						goto IL_0398;
					case 28:
					{
						if (gradientVariant == GradientVariantsType.ShadingVariants3)
						{
							if (true)
							{
							}
							num3 = 9;
							continue;
						}
						GradientStyleType gradientStyleType2 = gradientStyle;
						num3 = 11;
						continue;
					}
					case 29:
						goto IL_0293;
					case 30:
						num6 = (double)180;
						goto IL_0328;
					}
					break;
					IL_0169:
					num3 = 8;
					continue;
					IL_0328:
					num2 = num6;
					num3 = 25;
					continue;
					IL_036A:
					num2 = num5;
					num3 = 4;
					continue;
					IL_037A:
					num2 = num4;
					num3 = 2;
					continue;
					IL_038A:
					num2 = num7;
					num3 = 27;
				}
			}
			IL_00F9:
			goto IL_02C7;
			IL_0151:
			throw new ArgumentException(RecordTableEnumerator.b("ቆ❈⁊⍌⁎♐㵒畔ざ⭘㩚㥜㙞Ѡ\u0d62ᅤ䝦\u1a68Ὢᑬ\u036eᑰ", num));
			IL_0260:
			goto IL_02C7;
			IL_026E:
			throw new ArgumentException(RecordTableEnumerator.b("ቆ❈⁊⍌⁎♐㵒畔ざ⭘㩚㥜㙞Ѡ\u0d62ᅤ䝦\u1a68Ὢᑬ\u036eᑰ", num));
			IL_0293:
			IL_02C7:
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("⍆ⱈⱊ㽌⩎㑐", num), num2, 0.0);
			this.ᜀ(A_0, 0.0, A_1.OColor);
			this.ᜀ(A_0, 0.5, A_1.PatternColorObject);
			this.ᜀ(A_0, 1.0, A_1.OColor);
			return;
			IL_0336:
			IL_0378:
			IL_0388:
			IL_0398:
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("⍆ⱈⱊ㽌⩎㑐", num), num2, 0.0);
			this.ᜀ(A_0, 0.0, A_1.OColor);
			this.ᜀ(A_0, 1.0, A_1.PatternColorObject);
			return;
		}
		}
	}

	// Token: 0x060044FC RID: 17660 RVA: 0x00298678 File Offset: 0x00297678
	private void ᜀ(XmlWriter A_0, XlsFill A_1)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			double num2;
			double num3;
			double num4;
			double num5;
			for (;;)
			{
				GradientStyleType gradientStyle = A_1.GradientStyle;
				GradientVariantsType gradientVariant = A_1.GradientVariant;
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("㝂㱄㝆ⱈ", num), RecordTableEnumerator.b("㍂⑄㍆ⅈ", num), string.Empty);
				num2 = double.MinValue;
				num3 = double.MinValue;
				num4 = double.MinValue;
				num5 = double.MinValue;
				int num6 = 5;
				for (;;)
				{
					switch (num6)
					{
					case 0:
						goto IL_01C4;
					case 1:
						goto IL_00EE;
					case 2:
					{
						GradientVariantsType gradientVariantsType;
						switch (gradientVariantsType)
						{
						case GradientVariantsType.ShadingVariants1:
							goto IL_01C6;
						case GradientVariantsType.ShadingVariants2:
							num5 = (num4 = 1.0);
							num6 = 3;
							continue;
						case GradientVariantsType.ShadingVariants3:
							num3 = (num2 = 1.0);
							num6 = 1;
							continue;
						case GradientVariantsType.ShadingVariants4:
							num3 = (num2 = (num4 = (num5 = 1.0)));
							goto IL_018E;
						default:
							num6 = 4;
							continue;
						}
						break;
					}
					case 3:
						goto IL_010D;
					case 4:
						num6 = 0;
						continue;
					case 5:
					{
						if (gradientStyle == GradientStyleType.From_Center)
						{
							num6 = 7;
							continue;
						}
						GradientVariantsType gradientVariantsType = gradientVariant;
						num6 = 2;
						continue;
					}
					case 6:
						goto IL_017A;
					case 7:
						if (true)
						{
						}
						num3 = (num2 = (num4 = (num5 = 0.5)));
						num6 = 6;
						continue;
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_018E;
						default:
							goto IL_01B0;
						}
						break;
					}
					break;
					IL_018E:
					num6 = 8;
				}
			}
			IL_00EE:
			IL_010D:
			IL_017A:
			goto IL_01C6;
			IL_01B0:
			if (false)
			{
			}
			goto IL_01C6;
			IL_01C4:
			throw new ArgumentException(RecordTableEnumerator.b("ᙂ⭄ⱆ❈⑊㩌ⅎ煐㑒❔㙖㵘㉚㡜ㅞᕠ䍢፤٦᭨ɪ౬Ůհ", num));
			IL_01C6:
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("㝂⩄㝆", num), num2, double.MinValue);
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("⅂⩄㍆㵈⑊⁌", num), num3, double.MinValue);
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("⽂⁄ⅆ㵈", num), num4, double.MinValue);
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("ㅂⱄ⁆ⅈ㽊", num), num5, double.MinValue);
			this.ᜀ(A_0, 0.0, A_1.OColor);
			this.ᜀ(A_0, 1.0, A_1.PatternColorObject);
			return;
		}
		}
	}

	// Token: 0x060044FD RID: 17661 RVA: 0x002988F4 File Offset: 0x002978F4
	private void ᜀ(XmlWriter A_0, double A_1, OColor A_2)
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
		A_0.WriteStartElement(RecordTableEnumerator.b("㭇㹉⍋㹍", num));
		spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("㡇╉㽋❍\u244f㭑㭓㡕", num), A_1, double.MinValue);
		this.ᜀ(A_0, RecordTableEnumerator.b("⭇╉⁋⅍≏", num), A_2);
		A_0.WriteEndElement();
	}

	// Token: 0x060044FE RID: 17662 RVA: 0x00298988 File Offset: 0x00297988
	private string ᜀ(ExcelPatternType A_0)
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
		return ((XLSXPattern)A_0).ToString();
	}

	// Token: 0x060044FF RID: 17663 RVA: 0x002989D0 File Offset: 0x002979D0
	private int[] ᜃ(XmlWriter A_0)
	{
		int num = 19;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0222:
			goto IL_00B3;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				num2 = 10;
				break;
			}
			break;
		}
		int num3;
		int[] array2;
		for (;;)
		{
			IL_003E:
			int count;
			int num4;
			XlsBordersCollection[] array;
			Dictionary<XlsBordersCollection, int> dictionary;
			sprᢖ sprᢖ;
			switch (num2)
			{
			case 0:
			{
				XlsWorkbook xlsWorkbook = new XlsWorkbook(this.ᡇ.AppImplementation, this.ᡇ, ExcelVersion.Version2007);
				XlsBordersCollection xlsBordersCollection = new XlsBordersCollection(xlsWorkbook.AppImplementation, xlsWorkbook, true);
				AddtionalFormatWrapper addtionalFormatWrapper = new AddtionalFormatWrapper(xlsWorkbook, 0);
				xlsBordersCollection.InnerList.Clear();
				xlsBordersCollection.InnerList.Add(new XlsBorder(xlsWorkbook.AppImplementation, xlsWorkbook, addtionalFormatWrapper, BordersLineType.DiagonalDown));
				xlsBordersCollection.InnerList.Add(new XlsBorder(xlsWorkbook.AppImplementation, xlsWorkbook, addtionalFormatWrapper, BordersLineType.DiagonalUp));
				xlsBordersCollection.InnerList.Add(new XlsBorder(xlsWorkbook.AppImplementation, xlsWorkbook, addtionalFormatWrapper, BordersLineType.EdgeBottom));
				xlsBordersCollection.InnerList.Add(new XlsBorder(xlsWorkbook.AppImplementation, xlsWorkbook, addtionalFormatWrapper, BordersLineType.EdgeLeft));
				xlsBordersCollection.InnerList.Add(new XlsBorder(xlsWorkbook.AppImplementation, xlsWorkbook, addtionalFormatWrapper, BordersLineType.EdgeRight));
				xlsBordersCollection.InnerList.Add(new XlsBorder(xlsWorkbook.AppImplementation, xlsWorkbook, addtionalFormatWrapper, BordersLineType.EdgeTop));
				XlsBordersCollection xlsBordersCollection2 = xlsBordersCollection;
				num2 = 12;
				continue;
			}
			case 1:
				goto IL_01E4;
			case 2:
			{
				if (num3 >= count)
				{
					if (true)
					{
					}
					num2 = 15;
					continue;
				}
				XlsBordersCollection xlsBordersCollection2 = null;
				num2 = 16;
				continue;
			}
			case 3:
				goto IL_0399;
			case 4:
				if (num4 == 0)
				{
					num2 = 18;
					continue;
				}
				goto IL_00B3;
			case 5:
			{
				int num5;
				if (num5 > num4)
				{
					num2 = 19;
					continue;
				}
				this.ᜀ(A_0, array[num5]);
				num5++;
				num2 = 9;
				continue;
			}
			case 6:
				goto IL_0222;
			case 7:
			{
				XlsBordersCollection xlsBordersCollection2;
				array2[num3] = dictionary[xlsBordersCollection2];
				num2 = 6;
				continue;
			}
			case 8:
				goto IL_00AE;
			case 9:
				goto IL_01E4;
			case 11:
				goto IL_01B7;
			case 12:
				goto IL_0399;
			case 13:
			{
				XlsBordersCollection xlsBordersCollection2;
				if (dictionary.ContainsKey(xlsBordersCollection2))
				{
					num2 = 7;
					continue;
				}
				num4 = dictionary.Count;
				dictionary.Add(xlsBordersCollection2, num4);
				array[num4] = xlsBordersCollection2;
				array2[num3] = num4;
				num2 = 4;
				continue;
			}
			case 14:
				goto IL_01B7;
			case 15:
			{
				A_0.WriteStartElement(RecordTableEnumerator.b("⭈⑊㽌⭎㑐⅒♔", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("⩈⑊㡌ⅎ═", num), (num4 + 1).ToString());
				int num5 = 0;
				num2 = 1;
				continue;
			}
			case 16:
			{
				if (num4 == -1)
				{
					num2 = 0;
					continue;
				}
				XlsBordersCollection xlsBordersCollection2 = (XlsBordersCollection)sprᢖ.ᜁ(num3).ᜪ();
				num2 = 3;
				continue;
			}
			case 17:
				goto IL_035E;
			case 18:
				num3--;
				num2 = 17;
				continue;
			case 19:
				goto IL_0205;
			}
			if (A_0 == null)
			{
				num2 = 8;
				continue;
			}
			dictionary = new Dictionary<XlsBordersCollection, int>();
			sprᢖ = this.ᡇ.InnerExtFormats;
			count = sprᢖ.Count;
			array2 = new int[count];
			array = new XlsBordersCollection[count];
			num4 = -1;
			num3 = 0;
			num2 = 11;
			continue;
			IL_01B7:
			num2 = 2;
			continue;
			IL_01E4:
			num2 = 5;
			continue;
			IL_0399:
			num2 = 13;
		}
		IL_00AE:
		throw new ArgumentNullException(RecordTableEnumerator.b("㹈㥊\u244c㭎㑐⅒", num));
		IL_0205:
		A_0.WriteEndElement();
		return array2;
		IL_035E:
		IL_00B3:
		num3++;
		num2 = 14;
		goto IL_003E;
	}

	// Token: 0x06004500 RID: 17664 RVA: 0x00298DA8 File Offset: 0x00297DA8
	private void ᜀ(XmlWriter A_0, string A_1, ExcelColors A_2)
	{
		int num = 17;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0152:
			num2 = 4;
			break;
		default:
			if (false)
			{
			}
			num2 = 1;
			break;
		}
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00F7;
			case 2:
				goto IL_0068;
			case 3:
				goto IL_013A;
			case 4:
				goto IL_015D;
			case 5:
				num2 = 9;
				continue;
			case 6:
				A_0.WriteAttributeString(RecordTableEnumerator.b("♆㱈㽊≌", num), RecordTableEnumerator.b("癆", num));
				num2 = 3;
				continue;
			case 7:
				if (A_1 != null)
				{
					num2 = 5;
					continue;
				}
				goto IL_008E;
			case 8:
			{
				if (A_2 > (ExcelColors)65)
				{
					num2 = 6;
					continue;
				}
				string text = RecordTableEnumerator.b("⹆❈⽊⡌㝎㑐㝒", num);
				int num3 = (int)A_2;
				A_0.WriteAttributeString(text, num3.ToString());
				num2 = 0;
				continue;
			}
			case 9:
				if (A_1.Length == 0)
				{
					goto IL_0152;
				}
				A_0.WriteStartElement(A_1);
				num2 = 8;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 2;
			}
			else
			{
				num2 = 7;
			}
		}
		IL_0068:
		throw new ArgumentNullException(RecordTableEnumerator.b("う㭈≊㥌⩎⍐", num));
		IL_008E:
		if (true)
		{
		}
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㍆⡈ⱊ\u034c⹎㱐㙒", num));
		IL_00F7:
		IL_013A:
		goto IL_0162;
		IL_015D:
		goto IL_008E;
		IL_0162:
		A_0.WriteEndElement();
	}

	// Token: 0x06004501 RID: 17665 RVA: 0x00298F20 File Offset: 0x00297F20
	private void ᜂ(XmlWriter A_0, string A_1, OColor A_2)
	{
		int num = 17;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0062:
			num2 = 0;
			break;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			num2 = 1;
			break;
		}
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_006A;
			case 2:
				if (A_1.Length == 0)
				{
					num2 = 5;
					continue;
				}
				goto IL_00C3;
			case 3:
				num2 = 2;
				continue;
			case 4:
				if (A_1 != null)
				{
					num2 = 3;
					continue;
				}
				goto IL_00AF;
			case 5:
				goto IL_0084;
			}
			if (A_0 == null)
			{
				goto IL_0062;
			}
			num2 = 4;
		}
		IL_006A:
		throw new ArgumentNullException(RecordTableEnumerator.b("う㭈≊㥌⩎⍐", num));
		IL_0084:
		IL_00AF:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㍆⡈ⱊ\u034c⹎㱐㙒", num));
		IL_00C3:
		int value = A_2.Value;
		A_0.WriteStartElement(A_1);
		A_0.WriteAttributeString(RecordTableEnumerator.b("㕆⹈⥊", num), value.ToString(RecordTableEnumerator.b("\u1f46", num)));
		spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("㍆⁈╊㥌", num), A_2.Tint, 0.0);
		A_0.WriteEndElement();
	}

	// Token: 0x06004502 RID: 17666 RVA: 0x00299050 File Offset: 0x00298050
	private void ᜁ(XmlWriter A_0, string A_1, OColor A_2)
	{
		int num = 5;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0062:
			num2 = 5;
			break;
		default:
			if (false)
			{
			}
			num2 = 1;
			break;
		}
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 4;
				continue;
			case 2:
				goto IL_0084;
			case 3:
				if (A_1 != null)
				{
					num2 = 0;
					continue;
				}
				goto IL_00AF;
			case 4:
				if (A_1.Length == 0)
				{
					num2 = 2;
					continue;
				}
				goto IL_00C3;
			case 5:
				goto IL_006A;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				goto IL_0062;
			}
			num2 = 3;
		}
		IL_006A:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰺似嘾㕀♂㝄", num));
		IL_0084:
		IL_00AF:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("伺尼堾ཀ≂⡄≆", num));
		IL_00C3:
		A_0.WriteStartElement(A_1);
		A_0.WriteAttributeString(RecordTableEnumerator.b("伺唼娾ⱀ♂", num), A_2.Value.ToString());
		spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("伺吼儾㕀", num), A_2.Tint, 0.0);
		A_0.WriteEndElement();
	}

	// Token: 0x06004503 RID: 17667 RVA: 0x00299174 File Offset: 0x00298174
	private void ᜀ(XmlWriter A_0, string A_1, OColor A_2)
	{
		int num = 16;
		for (;;)
		{
			int num2 = 8;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 5;
					continue;
				case 1:
					num2 = 4;
					continue;
				case 2:
					goto IL_0050;
				case 3:
					if (A_1 != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_00FB;
				case 4:
					goto IL_00EF;
				case 5:
				{
					if (A_1.Length == 0)
					{
						num2 = 6;
						continue;
					}
					ColorType colorType = A_2.ColorType;
					num2 = 7;
					continue;
				}
				case 6:
					goto IL_0130;
				case 7:
				{
					ColorType colorType;
					switch (colorType)
					{
					case ColorType.Known:
						goto IL_006E;
					case ColorType.RGB:
						goto IL_00C6;
					case ColorType.Theme:
						goto IL_00F1;
					default:
						num2 = 1;
						continue;
					}
					break;
				}
				case 8:
					if (true)
					{
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 2;
				}
				else
				{
					num2 = 3;
				}
			}
			IL_0050:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0066;
			}
		}
		IL_0066:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅅ㩇⍉㡋⭍≏", num));
		IL_006E:
		this.ᜀ(A_0, A_1, (ExcelColors)A_2.Value);
		return;
		IL_00C6:
		this.ᜂ(A_0, A_1, A_2);
		return;
		IL_00EF:
		throw new NotImplementedException();
		IL_00F1:
		this.ᜁ(A_0, A_1, A_2);
		return;
		IL_00FB:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㉅⥇ⵉɋ⽍㵏㝑", num));
		IL_0130:
		goto IL_00FB;
	}

	// Token: 0x06004504 RID: 17668 RVA: 0x002992C4 File Offset: 0x002982C4
	private void ᜀ(XmlWriter A_0, XlsBordersCollection A_1)
	{
		int num = 6;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_005A:
			num2 = 2;
			break;
		default:
			if (false)
			{
			}
			num2 = 3;
			break;
		}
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
			case 2:
				goto IL_0062;
			case 3:
				if (true)
				{
				}
				break;
			}
			if (A_0 == null)
			{
				goto IL_005A;
			}
			num2 = 1;
		}
		IL_0062:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬻䰽⤿㙁⅃㑅", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("帻儽㈿♁⅃㑅㭇", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("帻儽㈿♁⅃㑅", num));
		spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("堻圽ℿ╁⭃⡅⥇♉᥋㹍", num), A_1[BordersLineType.DiagonalUp].ShowDiagonalLine, false);
		spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("堻圽ℿ╁⭃⡅⥇♉ࡋ⅍❏㱑", num), A_1[BordersLineType.DiagonalDown].ShowDiagonalLine, false);
		this.ᜀ(A_0, (XlsBorder)A_1[BordersLineType.EdgeLeft]);
		this.ᜀ(A_0, (XlsBorder)A_1[BordersLineType.EdgeRight]);
		this.ᜀ(A_0, (XlsBorder)A_1[BordersLineType.EdgeTop]);
		this.ᜀ(A_0, (XlsBorder)A_1[BordersLineType.EdgeBottom]);
		this.ᜀ(A_0, (XlsBorder)A_1[BordersLineType.DiagonalUp]);
		A_0.WriteEndElement();
	}

	// Token: 0x06004505 RID: 17669 RVA: 0x00299430 File Offset: 0x00298430
	private void ᜀ(XmlWriter A_0, XlsBorder A_1)
	{
		int num = 14;
		for (;;)
		{
			IL_0009:
			int num2 = 6;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					string text;
					A_0.WriteStartElement(text);
					num2 = 4;
					continue;
				}
				case 1:
					goto IL_00C4;
				case 2:
				{
					if (A_1 == null)
					{
						num2 = 1;
						continue;
					}
					string text = spr\u1B7A.ᜀ(A_1.BorderIndex);
					num2 = 9;
					continue;
				}
				case 3:
					goto IL_0056;
				case 4:
					if (A_1.LineStyle != LineStyleType.None)
					{
						num2 = 7;
						continue;
					}
					goto IL_00C9;
				case 5:
					return;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						A_0.WriteAttributeString(RecordTableEnumerator.b("㝃㉅ㅇ♉⥋", num), this.ᜀ(A_1));
						this.ᜀ(A_0, RecordTableEnumerator.b("❃⥅⑇╉㹋", num), A_1.OColor);
						num2 = 8;
						continue;
					}
					break;
				case 8:
					goto IL_00C9;
				case 9:
				{
					string text;
					if (text != null)
					{
						num2 = 0;
						continue;
					}
					return;
				}
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				if (true)
				{
				}
				num2 = 2;
				continue;
				IL_00C9:
				A_0.WriteEndElement();
				num2 = 5;
			}
		}
		IL_0056:
		throw new ArgumentNullException(RecordTableEnumerator.b("㍃㑅ⅇ㹉⥋㱍", num));
		IL_00C4:
		throw new ArgumentNullException(RecordTableEnumerator.b("♃⥅㩇⹉⥋㱍", num));
	}

	// Token: 0x06004506 RID: 17670 RVA: 0x002995A8 File Offset: 0x002985A8
	private static string ᜀ(BordersLineType A_0)
	{
		string text;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			IL_0046:
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return text;
				case 1:
					text = ((XLSXBorderIndex)A_0).ToString();
					num = 0;
					continue;
				case 2:
					if (A_0 != BordersLineType.DiagonalDown)
					{
						num = 1;
						continue;
					}
					return text;
				}
				goto IL_0030;
			}
			return text;
		}
		default:
			if (false)
			{
			}
			break;
		}
		IL_0030:
		if (true)
		{
		}
		text = null;
		goto IL_0046;
	}

	// Token: 0x06004507 RID: 17671 RVA: 0x00299628 File Offset: 0x00298628
	private string ᜀ(XlsBorder A_0)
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
		XLSXBorderLineStyle lineStyle = (XLSXBorderLineStyle)A_0.LineStyle;
		string text = lineStyle.ToString();
		return spr\u1B7A.ᜄ(text);
	}

	// Token: 0x06004508 RID: 17672 RVA: 0x0029967C File Offset: 0x0029867C
	private Dictionary<int, int> ᜀ(XmlWriter A_0, int[] A_1, int[] A_2)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			Dictionary<int, int> dictionary;
			for (;;)
			{
				int num2 = 1;
				for (;;)
				{
					int num4;
					switch (num2)
					{
					case 0:
						goto IL_0193;
					case 2:
						goto IL_0193;
					case 3:
					{
						if (A_2 == null)
						{
							num2 = 11;
							continue;
						}
						A_0.WriteStartElement(RecordTableEnumerator.b("≀♂⥄⭆ᩈ㽊㑌⍎㑐\u0b52㍔\u2456", num));
						sprᢖ sprᢖ = this.ᡇ.InnerExtFormats;
						int count = this.ᡇ.Styles.Count;
						A_0.WriteAttributeString(RecordTableEnumerator.b("≀ⱂい⥆㵈", num), count.ToString());
						dictionary = new Dictionary<int, int>();
						int num3 = 0;
						num4 = 0;
						int count2 = sprᢖ.Count;
						num2 = 2;
						continue;
					}
					case 4:
						goto IL_006C;
					case 5:
					{
						int count2;
						if (num4 >= count2)
						{
							num2 = 10;
							continue;
						}
						sprᢖ sprᢖ;
						spr\u192F spr_u192F = sprᢖ.ᜁ(num4);
						num2 = 7;
						continue;
					}
					case 6:
					{
						spr\u192F spr_u192F;
						this.ᜀ(A_0, A_1, A_2, spr_u192F, null, true);
						int num3;
						dictionary.Add(spr_u192F.ᜠ(), num3);
						num3++;
						num2 = 9;
						continue;
					}
					case 7:
					{
						spr\u192F spr_u192F;
						if (!spr_u192F.ᝇ())
						{
							num2 = 6;
							continue;
						}
						goto IL_013B;
					}
					case 8:
						if (A_1 == null)
						{
							num2 = 12;
							continue;
						}
						num2 = 3;
						continue;
					case 9:
						goto IL_013B;
					case 10:
						goto IL_01B1;
					case 11:
						goto IL_01D1;
					case 12:
						goto IL_0136;
					}
					if (A_0 == null)
					{
						num2 = 4;
						continue;
					}
					num2 = 8;
					continue;
					IL_013B:
					num4++;
					num2 = 0;
					continue;
					IL_0193:
					num2 = 5;
				}
				IL_01B1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0219;
				}
			}
			IL_006C:
			throw new ArgumentNullException(RecordTableEnumerator.b("㙀ㅂⱄ㍆ⱈ㥊", num));
			IL_0136:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("\u2040ㅂ㝄ņ⁈❊⅌\u064e㽐㝒ご⽖㱘⡚", num));
			IL_01D1:
			throw new ArgumentNullException(RecordTableEnumerator.b("\u2040ㅂ㝄Ն♈㥊⥌⩎⍐ᩒ㭔㍖㱘⍚㡜ⱞ", num));
			IL_0219:
			if (false)
			{
			}
			A_0.WriteEndElement();
			return dictionary;
		}
		}
	}

	// Token: 0x06004509 RID: 17673 RVA: 0x002998B0 File Offset: 0x002988B0
	private Dictionary<int, int> ᜀ(XmlWriter A_0, int[] A_1, int[] A_2, Dictionary<int, int> A_3)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			Dictionary<int, int> dictionary;
			for (;;)
			{
				for (;;)
				{
					sprᢖ sprᢖ = this.ᡇ.InnerExtFormats;
					int count = sprᢖ.Count;
					int count2 = this.ᡇ.InnerStyles.Count;
					A_0.WriteStartElement(RecordTableEnumerator.b("⭇⽉⁋≍ࡏ㑑❓", num));
					int num2 = 0;
					dictionary = new Dictionary<int, int>();
					int num3 = 0;
					int num4 = 0;
					for (;;)
					{
						if (true)
						{
						}
						switch (num4)
						{
						case 0:
							goto IL_012A;
						case 1:
							goto IL_012A;
						case 2:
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
								spr\u192F spr_u192F;
								dictionary.Add(spr_u192F.ᜠ(), num2);
								this.ᜀ(A_0, A_1, A_2, spr_u192F, A_3, false);
								num2++;
								num4 = 4;
								continue;
							}
							}
							break;
						case 3:
						{
							spr\u192F spr_u192F;
							if (spr_u192F.ᝇ())
							{
								num4 = 2;
								continue;
							}
							goto IL_009F;
						}
						case 4:
							goto IL_009F;
						case 5:
						{
							if (num3 >= count)
							{
								num4 = 6;
								continue;
							}
							spr\u192F spr_u192F = sprᢖ.ᜁ(num3);
							num4 = 3;
							continue;
						}
						case 6:
							goto IL_0147;
						}
						break;
						IL_009F:
						num3++;
						num4 = 1;
						continue;
						IL_012A:
						num4 = 5;
					}
				}
			}
			IL_0147:
			A_0.WriteEndElement();
			return dictionary;
		}
		}
	}

	// Token: 0x0600450A RID: 17674 RVA: 0x00299A10 File Offset: 0x00298A10
	private void ᜀ(XmlWriter A_0, int[] A_1, int[] A_2, spr\u192F A_3, Dictionary<int, int> A_4, bool A_5)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2 = 8;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					num3 = A_3.ᜯ();
					goto IL_01B2;
				case 1:
					num2 = 13;
					continue;
				case 2:
					if (A_3 == null)
					{
						num2 = 7;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01B2;
					default:
					{
						if (false)
						{
						}
						int num4 = A_3.ᜠ();
						A_0.WriteStartElement(RecordTableEnumerator.b("䌺嬼", num));
						A_0.WriteAttributeString(RecordTableEnumerator.b("唺䠼刾\u0740⹂ㅄๆⵈ", num), A_3.ᝊ().ToString());
						A_0.WriteAttributeString(RecordTableEnumerator.b("崺刼儾㕀\u0a42⅄", num), A_3.\u173B().ToString());
						A_0.WriteAttributeString(RecordTableEnumerator.b("崺吼匾ⵀ\u0a42⅄", num), A_1[num4].ToString());
						A_0.WriteAttributeString(RecordTableEnumerator.b("夺刼䴾╀♂㝄ๆⵈ", num), A_2[num4].ToString());
						num2 = 6;
						continue;
					}
					}
					break;
				case 3:
					goto IL_0200;
				case 4:
					goto IL_007A;
				case 5:
					goto IL_028B;
				case 6:
					if (A_3.ᝇ())
					{
						num2 = 1;
						continue;
					}
					goto IL_028D;
				case 7:
					goto IL_0182;
				case 9:
					goto IL_0227;
				case 10:
					if (A_1 == null)
					{
						num2 = 12;
						continue;
					}
					num2 = 11;
					continue;
				case 11:
					if (A_2 == null)
					{
						if (true)
						{
						}
						num2 = 5;
						continue;
					}
					num2 = 2;
					continue;
				case 12:
					goto IL_01A5;
				case 13:
					if (!A_4.TryGetValue(A_3.ᜯ(), out num3))
					{
						num2 = 0;
						continue;
					}
					goto IL_0200;
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 10;
				continue;
				IL_01B2:
				num2 = 3;
				continue;
				IL_0200:
				A_0.WriteAttributeString(RecordTableEnumerator.b("䌺嬼瘾╀", num), num3.ToString());
				num2 = 9;
			}
			IL_007A:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰺似嘾㕀♂㝄", num));
			IL_0182:
			throw new ArgumentNullException(RecordTableEnumerator.b("崺刼䴾ⱀ≂ㅄ", num));
			IL_01A5:
			throw new ArgumentNullException(RecordTableEnumerator.b("娺似䴾\u0740⩂⥄⭆H╊⥌⩎⥐㙒♔", num));
			IL_0227:
			goto IL_028D;
			IL_028B:
			throw new ArgumentNullException(RecordTableEnumerator.b("娺似䴾\u0340ⱂ㝄⍆ⱈ㥊ьⅎ㕐㙒ⵔ㉖⩘", num));
			IL_028D:
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("娺䴼伾ⵀ㩂ф⭆⁈ⱊ⍌≎㑐㵒⅔", num), A_3.ᜦ(), A_5);
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("娺䴼伾ⵀ㩂\u0744⡆㭈⽊⡌㵎", num), A_3.\u1719(), A_5);
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("娺䴼伾ⵀ㩂\u0344⡆❈㽊", num), A_3.ᝀ(), A_5);
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("娺䴼伾ⵀ㩂\u0b44㉆⑈⥊⡌㵎ᝐ㱒❔㩖㡘⽚", num), A_3.\u173D(), A_5);
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("娺䴼伾ⵀ㩂\u0344⹆╈❊", num), A_3.\u1753(), A_5);
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("娺䴼伾ⵀ㩂ᕄ㕆♈㽊⡌ⱎ═㩒㩔㥖", num), A_3.\u1717(), A_5);
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("䨺䠼倾㕀♂ᕄ㕆ⱈⵊ\u244c㝎", num), A_3.\u1713(), false);
			this.ᜁ(A_0, A_3);
			this.ᜀ(A_0, A_3);
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x0600450B RID: 17675 RVA: 0x00299D8C File Offset: 0x00298D8C
	private void ᜁ(XmlWriter A_0, spr\u192F A_1)
	{
		int num = 10;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_005D;
			case 1:
			{
				string text = ((HAlign2007)A_1.ᜋ()).ToString();
				A_0.WriteAttributeString(RecordTableEnumerator.b("⠿ⵁ㙃⽅㉇╉≋㩍ㅏ㹑", num), text);
				num2 = 0;
				continue;
			}
			case 2:
				goto IL_00DD;
			case 3:
				A_0.WriteStartElement(RecordTableEnumerator.b("ℿ⹁ⵃⅅ♇❉⥋⁍\u244f", num));
				num2 = 9;
				continue;
			case 4:
				goto IL_015F;
			case 6:
				goto IL_0058;
			case 7:
				if (A_1.\u171D() != VerticalAlignType.Bottom)
				{
					num2 = 8;
					continue;
				}
				goto IL_015F;
			case 8:
			{
				string text2 = ((VAlign2007)A_1.\u171D()).ToString();
				A_0.WriteAttributeString(RecordTableEnumerator.b("㘿❁㙃㉅ⅇ⥉ⵋ≍", num), text2);
				num2 = 4;
				continue;
			}
			case 9:
				if (A_1.ᜋ() != HorizontalAlignType.General)
				{
					num2 = 1;
					continue;
				}
				goto IL_005D;
			case 10:
				if (true)
				{
				}
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 11;
				continue;
			case 11:
				if (!this.ᜀ(A_1))
				{
					num2 = 3;
					continue;
				}
				return;
			case 12:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_0228;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 6;
				continue;
			}
			num2 = 10;
			continue;
			IL_005D:
			num2 = 7;
			continue;
			IL_015F:
			spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("㐿❁㱃㉅ᩇ╉㡋⽍\u244f㭑㭓㡕", num), A_1.\u171B(), 0);
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("㜿ぁ╃㙅᱇⽉㑋㩍", num), A_1.\u1733(), false);
			spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("⤿ⱁ⁃⍅♇㹉", num), A_1.\u171A(), 0);
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("⨿㝁㝃㉅ⅇⱉ㕋ɍㅏ⅑⁓\u1a55ㅗ㑙㥛", num), A_1.ᜱ(), false);
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("㌿⩁㙃⽅♇ⅉᡋ⅍ᙏ㭑⁓", num), A_1.ᝏ(), false);
			spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("㈿❁╃≅ⅇ⑉⭋ō≏㙑ㅓ\u2455", num), (int)A_1.\u171C(), 0);
			A_0.WriteEndElement();
			num2 = 12;
		}
		IL_0058:
		throw new ArgumentNullException(RecordTableEnumerator.b("㜿ぁⵃ㉅ⵇ㡉", num));
		IL_00DD:
		throw new ArgumentNullException(RecordTableEnumerator.b("☿ⵁ㙃⭅⥇㹉", num));
		IL_0228:
		if (false)
		{
		}
	}

	// Token: 0x0600450C RID: 17676 RVA: 0x0029A004 File Offset: 0x00299004
	private bool ᜀ(spr\u192F A_0)
	{
		for (;;)
		{
			IL_0000:
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 8;
					continue;
				case 2:
					num = 12;
					continue;
				case 3:
					if (A_0.\u171C() == ReadingOrderType.Context)
					{
						num = 11;
						continue;
					}
					return false;
				case 4:
					goto IL_013C;
				case 5:
					num = 3;
					continue;
				case 6:
					num = 10;
					continue;
				case 7:
					if (!A_0.ᝏ())
					{
						num = 6;
						continue;
					}
					return false;
				case 8:
					if (A_0.\u171A() == 0)
					{
						num = 2;
						continue;
					}
					return false;
				case 9:
					if (!A_0.\u1733())
					{
						num = 4;
						continue;
					}
					return false;
				case 10:
					if (A_0.\u171B() == 0)
					{
						num = 13;
						continue;
					}
					return false;
				case 11:
					num = 7;
					continue;
				case 12:
					if (A_0.ᜱ())
					{
						return false;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						num = 5;
						continue;
					}
					break;
				case 13:
					num = 9;
					continue;
				}
				if (true)
				{
				}
				if (A_0.ᜋ() != HorizontalAlignType.General)
				{
					return false;
				}
				num = 0;
			}
		}
		IL_013C:
		return A_0.\u171D() == VerticalAlignType.Bottom;
	}

	// Token: 0x0600450D RID: 17677 RVA: 0x0029A174 File Offset: 0x00299174
	private void ᜀ(XmlWriter A_0, spr\u192F A_1)
	{
		int num = 14;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00D2;
			case 1:
				if (true)
				{
				}
				num2 = 7;
				continue;
			case 3:
				num2 = 4;
				continue;
			case 4:
				if (!A_1.ᝎ())
				{
					num2 = 5;
					continue;
				}
				return;
			case 5:
				goto IL_00D7;
			case 6:
				if (A_1.\u1717())
				{
					num2 = 1;
					continue;
				}
				return;
			case 7:
				if (!A_1.\u1755())
				{
					num2 = 3;
					continue;
				}
				goto IL_00D7;
			case 8:
				return;
			case 9:
				goto IL_0050;
			case 10:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 6;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 9;
				continue;
			}
			num2 = 10;
			continue;
			IL_00D7:
			A_0.WriteStartElement(RecordTableEnumerator.b("㑃㑅❇㹉⥋ⵍ\u244f㭑㭓㡕", num));
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("ⱃ⽅ⱇ⹉⥋⁍", num), A_1.\u1755(), false);
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("⡃⥅⭇ⅉ⥋⩍", num), A_1.ᝎ(), true);
			A_0.WriteEndElement();
			num2 = 8;
		}
		IL_0050:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00D2:
			throw new ArgumentNullException(RecordTableEnumerator.b("≃⥅㩇❉ⵋ㩍", num));
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㍃㑅ⅇ㹉⥋㱍", num));
		}
	}

	// Token: 0x0600450E RID: 17678 RVA: 0x0029A30C File Offset: 0x0029930C
	private void ᜀ(XmlWriter A_0, Dictionary<int, int> A_1)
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
					goto IL_00CA;
				case 1:
					goto IL_007B;
				case 2:
				{
					int num3;
					int count;
					if (num3 >= count)
					{
						num2 = 5;
						continue;
					}
					XlsStylesCollection xlsStylesCollection;
					XlsStyle xlsStyle = (XlsStyle)xlsStylesCollection[num3];
					this.ᜀ(A_0, xlsStyle, A_1);
					num3++;
					num2 = 0;
					continue;
				}
				case 3:
					goto IL_0103;
				case 5:
					goto IL_00E6;
				case 6:
				{
					if (A_1 == null)
					{
						num2 = 3;
						continue;
					}
					XlsStylesCollection xlsStylesCollection = this.ᡇ.InnerStyles;
					int count = xlsStylesCollection.Count;
					A_0.WriteStartElement(RecordTableEnumerator.b("吶尸场儼氾㕀㩂⥄≆㩈", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("吶嘸为匼䬾", num), count.ToString());
					int num3 = 0;
					num2 = 7;
					continue;
				}
				case 7:
					goto IL_00CA;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E8;
				}
				if (false)
				{
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				IL_00E8:
				num2 = 6;
				continue;
				IL_00CA:
				num2 = 2;
			}
			IL_007B:
			throw new ArgumentNullException(RecordTableEnumerator.b("䀶䬸刺䤼娾㍀", num));
			IL_00E6:
			A_0.WriteEndElement();
			return;
			IL_0103:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("弶堸䠺唼焾⑀㑂ᕄ♆㭈⹊⍌㭎ᡐ㵒ㅔ㉖⅘㹚⹜", num));
		}
		}
	}

	// Token: 0x0600450F RID: 17679 RVA: 0x0029A484 File Offset: 0x00299484
	private void ᜀ(XmlWriter A_0, XlsStyle A_1, Dictionary<int, int> A_2)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 10;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					sprᬐ sprᬐ;
					A_0.WriteAttributeString(RecordTableEnumerator.b("⽅ч⽉㩋⭍㱏", num), sprᬐ.ᜀ().ToString());
					num2 = 8;
					continue;
				}
				case 1:
					goto IL_0116;
				case 2:
				{
					sprᬐ sprᬐ;
					if (sprᬐ.ᜀ() != 255)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0064;
						}
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					goto IL_020C;
				}
				case 3:
				{
					if (A_2 == null)
					{
						num2 = 7;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("╅ⵇ♉⁋ᵍ\u244f⭑㡓㍕", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("⡅⥇❉⥋", num), A_1.Name);
					int num3 = A_2[A_1.ExtendedFormatIndex];
					A_0.WriteAttributeString(RecordTableEnumerator.b("㹅⹇\u0349⡋", num), num3.ToString());
					num2 = 9;
					continue;
				}
				case 4:
					goto IL_0064;
				case 5:
				{
					sprᬐ sprᬐ = A_1.Record;
					A_0.WriteAttributeString(RecordTableEnumerator.b("⑅㵇⍉⁋㩍㥏㱑ᵓ㉕", num), sprᬐ.ᜁ().ToString());
					num2 = 2;
					continue;
				}
				case 6:
					if (A_1 == null)
					{
						num2 = 1;
						continue;
					}
					num2 = 3;
					continue;
				case 7:
					goto IL_01F3;
				case 8:
					goto IL_0149;
				case 9:
					if (A_1.BuiltIn)
					{
						num2 = 5;
						continue;
					}
					goto IL_020C;
				}
				if (A_0 == null)
				{
					num2 = 4;
				}
				else
				{
					num2 = 6;
				}
			}
			IL_0064:
			if (true)
			{
			}
			throw new ArgumentNullException();
			IL_0116:
			throw new ArgumentNullException(RecordTableEnumerator.b("㕅㱇㍉⁋⭍", num));
			IL_0149:
			goto IL_020C;
			IL_01F3:
			throw new ArgumentNullException(RecordTableEnumerator.b("⹅⥇㥉\u244bM㕏║ѓ㝕⩗㽙㉛⩝⥟ౡc\u0365\u1067ཀྵὫ", num));
			IL_020C:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06004510 RID: 17680 RVA: 0x0029A6A4 File Offset: 0x002996A4
	private void ᜀ(XmlWriter A_0, IDictionary<string, string> A_1, string A_2, string A_3, string A_4, spr\u24A5 A_5)
	{
		int num = 14;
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
					num2 = 3;
					continue;
				case 1:
					goto IL_0099;
				case 2:
					goto IL_0079;
				case 3:
					if (A_2.Length == 0)
					{
						num2 = 9;
						continue;
					}
					num2 = 8;
					continue;
				case 5:
					if (A_2 != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_02B1;
				case 6:
					num2 = 15;
					continue;
				case 7:
					goto IL_00F9;
				case 8:
					if (A_3 != null)
					{
						num2 = 6;
						continue;
					}
					goto IL_009E;
				case 9:
					goto IL_029B;
				case 10:
					goto IL_00D9;
				case 11:
					if (A_1 == null)
					{
						num2 = 7;
						continue;
					}
					num2 = 5;
					continue;
				case 12:
					goto IL_02F3;
				case 13:
				{
					if (A_4.Length == 0)
					{
						num2 = 1;
						continue;
					}
					IEnumerator<KeyValuePair<string, string>> enumerator = A_1.GetEnumerator();
					num2 = 10;
					continue;
				}
				case 14:
					num2 = 13;
					continue;
				case 15:
					if (A_3.Length == 0)
					{
						num2 = 12;
						continue;
					}
					num2 = 16;
					continue;
				case 16:
					if (A_4 != null)
					{
						num2 = 14;
						continue;
					}
					goto IL_025C;
				}
				if (A_0 == null)
				{
					num2 = 2;
				}
				else
				{
					num2 = 11;
				}
			}
			IL_0079:
			throw new ArgumentNullException(RecordTableEnumerator.b("㍃㑅ⅇ㹉⥋㱍", num));
			IL_0099:
			goto IL_025C;
			IL_009E:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⽃⍅ㅇ\u0b49㡋㩍≏㭑㙓⍕ⱗ㽙ቛ㽝ൟݡ", num));
			IL_00D9:
			goto IL_0166;
			try
			{
				for (;;)
				{
					IL_0166:
					num2 = 4;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0166;
							default:
							{
								if (false)
								{
								}
								IEnumerator<KeyValuePair<string, string>> enumerator;
								if (!enumerator.MoveNext())
								{
									num2 = 2;
									continue;
								}
								KeyValuePair<string, string> keyValuePair = enumerator.Current;
								string key = keyValuePair.Key;
								string value = keyValuePair.Value;
								A_0.WriteStartElement(A_2);
								A_0.WriteAttributeString(A_3, key);
								A_0.WriteAttributeString(A_4, value);
								A_0.WriteEndElement();
								num2 = 3;
								continue;
							}
							}
							break;
						case 1:
							goto IL_0219;
						case 2:
							num2 = 1;
							continue;
						}
						IL_01D2:
						num2 = 0;
						continue;
						goto IL_01D2;
					}
				}
				IL_0219:
				return;
			}
			finally
			{
				num2 = 2;
				for (;;)
				{
					IEnumerator<KeyValuePair<string, string>> enumerator;
					switch (num2)
					{
					case 0:
						goto IL_0259;
					case 1:
						enumerator.Dispose();
						num2 = 0;
						continue;
					}
					if (enumerator == null)
					{
						break;
					}
					num2 = 1;
				}
				IL_0259:;
			}
			goto IL_025C;
			IL_00F9:
			throw new ArgumentNullException(RecordTableEnumerator.b("ぃ⥅ᭇ⽉㹋❍ㅏ㹑㵓ⱕ㵗", num));
			IL_025C:
			if (true)
			{
			}
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㉃❅⑇㽉⥋ཌྷ\u244f♑♓㽕㩗⽙⡛㭝\u2e5f\u0361\u0963\u0365", num));
			IL_029B:
			IL_02B1:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ぃ❅⽇щⵋ⍍㕏", num));
			IL_02F3:
			goto IL_009E;
		}
		}
	}

	// Token: 0x06004511 RID: 17681 RVA: 0x0029A9BC File Offset: 0x002999BC
	internal static string ᜄ(string A_0)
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
		return char.ToLower(A_0[0]) + A_0.Remove(0, 1);
	}

	// Token: 0x06004512 RID: 17682 RVA: 0x0029AA18 File Offset: 0x00299A18
	internal static void ᜀ(XmlWriter A_0, string A_1, bool A_2, bool A_3)
	{
		int num = 13;
		int num2 = 0;
		for (;;)
		{
			string text;
			switch (num2)
			{
			case 1:
				text = RecordTableEnumerator.b("獂", num);
				goto IL_00B7;
			case 2:
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_007E;
					}
				}
				IL_007E:
				if (false)
				{
				}
				num2 = 1;
				continue;
			case 3:
				text = RecordTableEnumerator.b("牂", num);
				goto IL_00B7;
			case 4:
				num2 = 5;
				continue;
			case 5:
				if (!A_2)
				{
					num2 = 2;
					continue;
				}
				num2 = 3;
				continue;
			case 6:
				return;
			}
			if (A_2 != A_3)
			{
				num2 = 4;
				continue;
			}
			break;
			IL_00B7:
			string text2 = text;
			A_0.WriteAttributeString(A_1, text2);
			if (true)
			{
			}
			num2 = 6;
		}
	}

	// Token: 0x06004513 RID: 17683 RVA: 0x0029AAFC File Offset: 0x00299AFC
	internal static void ᜁ(XmlWriter A_0, string A_1, int A_2, int A_3)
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
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_0060;
				}
				break;
			case 2:
			{
				string text = A_2.ToString();
				A_0.WriteAttributeString(A_1, text);
				num = 1;
				continue;
			}
			}
			if (A_2 == A_3)
			{
				return;
			}
			num = 2;
		}
		IL_0060:
		if (false)
		{
		}
	}

	// Token: 0x06004514 RID: 17684 RVA: 0x0029AB7C File Offset: 0x00299B7C
	internal static void ᜀ(XmlWriter A_0, string A_1, double A_2, double A_3)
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
		spr\u1B7A.ᜀ(A_0, A_1, A_2, A_3, null);
	}

	// Token: 0x06004515 RID: 17685 RVA: 0x0029ABC4 File Offset: 0x00299BC4
	internal static void ᜀ(XmlWriter A_0, string A_1, double A_2, double A_3, string A_4)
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
					continue;
				default:
					goto IL_0061;
				}
				break;
			case 2:
			{
				string text = XmlConvert.ToString(A_2);
				A_0.WriteAttributeString(A_1, A_4, text);
				if (true)
				{
				}
				num = 0;
				continue;
			}
			}
			if (A_2 == A_3)
			{
				return;
			}
			num = 2;
		}
		IL_0061:
		if (false)
		{
		}
	}

	// Token: 0x06004516 RID: 17686 RVA: 0x0029AC44 File Offset: 0x00299C44
	internal static void ᜁ(XmlWriter A_0, string A_1, string A_2, string A_3)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_005D;
				}
				break;
			case 1:
				A_0.WriteAttributeString(A_1, A_2);
				num = 0;
				continue;
			}
			if (!(A_2 != A_3))
			{
				return;
			}
			if (true)
			{
			}
			num = 1;
		}
		IL_005D:
		if (false)
		{
		}
	}

	// Token: 0x06004517 RID: 17687 RVA: 0x0029ACC0 File Offset: 0x00299CC0
	internal static void ᜀ(XmlWriter A_0, string A_1, Enum A_2, Enum A_3)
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
					continue;
				default:
					goto IL_0062;
				}
				break;
			case 1:
				if (true)
				{
				}
				break;
			case 2:
				A_0.WriteAttributeString(A_1, spr\u1B7A.ᜄ(A_2.ToString()));
				num = 0;
				continue;
			}
			if (A_2 == A_3)
			{
				return;
			}
			num = 2;
		}
		IL_0062:
		if (false)
		{
		}
	}

	// Token: 0x06004518 RID: 17688 RVA: 0x0029AD44 File Offset: 0x00299D44
	internal static void ᜀ(XmlWriter A_0, string A_1, string A_2, string A_3)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_005D;
				}
				break;
			case 2:
				A_0.WriteElementString(A_1, A_2);
				num = 1;
				continue;
			}
			if (true)
			{
			}
			if (!(A_2 != A_3))
			{
				return;
			}
			num = 2;
		}
		IL_005D:
		if (false)
		{
		}
	}

	// Token: 0x06004519 RID: 17689 RVA: 0x0029ADC0 File Offset: 0x00299DC0
	private static void ᜀ(XmlWriter A_0, string A_1, string A_2, string A_3, string A_4)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				A_0.WriteElementString(A_4, A_1, null, A_2);
				num = 1;
				continue;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_0060;
				}
				break;
			case 2:
				if (true)
				{
				}
				break;
			}
			if (!(A_2 != A_3))
			{
				return;
			}
			num = 0;
		}
		IL_0060:
		if (false)
		{
		}
	}

	// Token: 0x0600451A RID: 17690 RVA: 0x0029AE40 File Offset: 0x00299E40
	private static void ᜀ(XmlWriter A_0, string A_1, int A_2, int A_3)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
			{
				if (true)
				{
				}
				string text = A_2.ToString();
				A_0.WriteElementString(A_1, text);
				num = 2;
				continue;
			}
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_0060;
				}
				break;
			}
			if (A_2 == A_3)
			{
				return;
			}
			num = 1;
		}
		IL_0060:
		if (false)
		{
		}
	}

	// Token: 0x0600451B RID: 17691 RVA: 0x0029AEC0 File Offset: 0x00299EC0
	public void ᜂ(XmlWriter A_0, XlsWorksheetBase A_1)
	{
		int num = 6;
		for (;;)
		{
			IL_0009:
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_008B;
				case 1:
					if (true)
					{
					}
					break;
				case 2:
					goto IL_003C;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						if (A_1 == null)
						{
							num2 = 0;
							continue;
						}
						goto IL_00A1;
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 2;
				}
				else
				{
					num2 = 3;
				}
			}
		}
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬻䰽⤿㙁⅃㑅", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("伻嘽┿❁ぃ", num));
		IL_00A1:
		throw new NotImplementedException();
	}

	// Token: 0x0600451C RID: 17692 RVA: 0x0029AF74 File Offset: 0x00299F74
	public void ᜀ(XmlWriter A_0, XlsCellRecordCollection A_1, Dictionary<int, int> A_2, string A_3, Dictionary<string, string> A_4, bool A_5)
	{
		int num = 1;
		int num2 = 5;
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
				if (A_1.ContainsRow(num3 - 1))
				{
					num2 = 4;
					continue;
				}
				goto IL_011E;
			case 1:
				goto IL_0108;
			case 2:
				goto IL_00C3;
			case 3:
				goto IL_011E;
			case 4:
				goto IL_0055;
			case 6:
				goto IL_00C8;
			case 7:
			{
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("䐶儸帺堼䬾Հ≂ㅄ♆", num));
				this.ᜁ(A_0, A_4);
				num3 = A_1.FirstRow;
				int lastRow = A_1.LastRow;
				num2 = 6;
				continue;
			}
			case 8:
			{
				int lastRow;
				if (num3 <= lastRow)
				{
					num2 = 0;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0055;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			}
			case 9:
				goto IL_00C8;
			case 10:
				goto IL_0050;
			}
			if (A_0 == null)
			{
				num2 = 10;
				continue;
			}
			num2 = 7;
			continue;
			IL_0055:
			sprᱧ sprᱧ = A_1.Table.ᜄ().ᜁ(num3 - 1);
			this.ᜀ(A_0, sprᱧ, A_1, num3 - 1, A_2, A_3, A_5);
			num2 = 3;
			continue;
			IL_00C8:
			num2 = 8;
			continue;
			IL_011E:
			num3++;
			num2 = 9;
		}
		IL_0050:
		throw new ArgumentNullException(RecordTableEnumerator.b("䀶䬸刺䤼娾㍀", num));
		IL_00C3:
		throw new ArgumentNullException(RecordTableEnumerator.b("吶尸场儼䰾", num));
		IL_0108:
		if (true)
		{
		}
		A_0.WriteEndElement();
	}

	// Token: 0x0600451D RID: 17693 RVA: 0x0029B110 File Offset: 0x0029A110
	private void ᜁ(XmlWriter A_0, Dictionary<string, string> A_1)
	{
		int num = 11;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0130;
			case 1:
				try
				{
					num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							Dictionary<string, string>.Enumerator enumerator;
							if (!enumerator.MoveNext())
							{
								num2 = 4;
								continue;
							}
							KeyValuePair<string, string> keyValuePair = enumerator.Current;
							A_0.WriteAttributeString(keyValuePair.Key, keyValuePair.Value);
							num2 = 2;
							continue;
						}
						case 3:
							goto IL_0120;
						case 4:
							num2 = 3;
							continue;
						}
						IL_00D7:
						num2 = 0;
						continue;
						goto IL_00D7;
					}
					IL_0120:
					return;
				}
				finally
				{
					Dictionary<string, string>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				goto IL_0130;
			case 3:
			{
				if (A_1.Count == 0)
				{
					num2 = 5;
					continue;
				}
				Dictionary<string, string>.Enumerator enumerator = A_1.GetEnumerator();
				num2 = 1;
				continue;
			}
			case 4:
				if (A_1 != null)
				{
					num2 = 0;
					continue;
				}
				goto IL_0079;
			case 5:
				goto IL_0151;
			case 6:
				goto IL_0066;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0130:
				num2 = 3;
				continue;
			}
			if (false)
			{
			}
			if (A_0 == null)
			{
				num2 = 6;
			}
			else
			{
				num2 = 4;
			}
		}
		IL_0066:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙀ㅂⱄ㍆ⱈ㥊", num));
		IL_0079:
		if (true)
		{
		}
		return;
		IL_0151:
		goto IL_0079;
	}

	// Token: 0x0600451E RID: 17694 RVA: 0x0029B284 File Offset: 0x0029A284
	private void ᜀ(XmlWriter A_0, sprᱧ A_1, XlsCellRecordCollection A_2, int A_3, Dictionary<int, int> A_4, string A_5, bool A_6)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					num2 = 9;
					continue;
				case 2:
					goto IL_018F;
				case 3:
					goto IL_01D0;
				case 4:
					goto IL_0084;
				case 5:
					num2 = 16;
					continue;
				case 6:
					A_1.ᜊ(true);
					num2 = 3;
					continue;
				case 7:
					if ((int)A_1.\u1718() != A_2.AppImplementation.ᜅ())
					{
						num2 = 5;
						continue;
					}
					goto IL_031A;
				case 8:
					if (A_4 != null)
					{
						num2 = 15;
						continue;
					}
					goto IL_020F;
				case 9:
					if (A_1.\u171C() >= 0)
					{
						num2 = 11;
						continue;
					}
					goto IL_0105;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01FB;
					default:
						if (false)
						{
						}
						goto IL_0105;
					}
					break;
				case 11:
				{
					string text = (A_1.\u171C() + 1).ToString() + RecordTableEnumerator.b("片", num) + (A_1.\u171E() + 1).ToString();
					spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("㭇㩉ⵋ⁍⍏", num), text, string.Empty);
					num2 = 10;
					continue;
				}
				case 12:
					spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("㭇", num), A_4[(int)A_1.ᜇ()], 0);
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("⭇㽉㽋㩍㽏㽑ቓ㥕⩗㝙㵛⩝", num), A_1.\u1719(), false);
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("⁇㹉", num), (double)A_1.\u1718() / 20.0, 12.75);
					num2 = 13;
					continue;
				case 13:
					goto IL_020F;
				case 14:
					if (A_6)
					{
						num2 = 1;
						continue;
					}
					goto IL_0105;
				case 15:
					num2 = 17;
					continue;
				case 16:
					if (A_1.ᜌ())
					{
						num2 = 6;
						continue;
					}
					goto IL_031A;
				case 17:
					if (A_4.ContainsKey((int)A_1.ᜇ()))
					{
						num2 = 12;
						continue;
					}
					goto IL_020F;
				case 18:
					if (A_1 == null)
					{
						num2 = 2;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("㩇╉㭋", num));
					spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("㩇", num), (A_3 + 1).ToString(), string.Empty);
					num2 = 14;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 18;
				continue;
				IL_0105:
				if (true)
				{
				}
				num2 = 8;
				continue;
				IL_020F:
				num2 = 7;
			}
			IL_0084:
			goto IL_01FB;
			IL_018F:
			throw new ArgumentNullException(RecordTableEnumerator.b("㩇╉㭋", num));
			IL_01D0:
			goto IL_031A;
			IL_01FB:
			throw new ArgumentNullException(RecordTableEnumerator.b("㽇㡉╋㩍㕏⁑", num));
			IL_031A:
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("⭇╉⁋≍ㅏ≑❓㍕㱗", num), A_1.ᜣ(), false);
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("⭇㽉㽋㩍㽏㽑᱓㍕ㅗ㵙㑛⩝", num), A_1.\u1713(), false);
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("⁇⍉⡋⩍㕏㱑", num), A_1.ᜅ(), false);
			spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("❇㽉㡋≍㥏㱑ㅓ\u1a55㵗ⱙ㥛㉝", num), (int)A_1.\u1717(), 0);
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("㱇≉╋ⵍ㭏\u0651㭓♕", num), A_1.ᜟ(), false);
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("㱇≉╋ⵍ㭏ၑ㭓≕", num), A_1.ᜑ(), false);
			this.ᜀ(A_0, A_1, A_2, A_4, A_5);
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x0600451F RID: 17695 RVA: 0x0029B660 File Offset: 0x0029A660
	private void ᜀ(XmlWriter A_0, sprᱧ A_1, XlsCellRecordCollection A_2, Dictionary<int, int> A_3, string A_4)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				BiffRecordRaw biffRecordRaw;
				RowStorageEnumerator rowStorageEnumerator;
				switch (num2)
				{
				case 0:
					goto IL_014C;
				case 2:
				{
					TBIFFRecord typeCode;
					switch (typeCode)
					{
					case TBIFFRecord.MulRK:
						this.ᜀ(A_0, (sprᨾ)biffRecordRaw, A_3);
						num2 = 8;
						continue;
					case TBIFFRecord.MulBlank:
						this.ᜀ(A_0, (sprᲀ)biffRecordRaw, A_3);
						num2 = 13;
						continue;
					default:
						num2 = 3;
						continue;
					}
					break;
				}
				case 3:
					num2 = 4;
					continue;
				case 4:
				{
					TBIFFRecord typeCode;
					if (typeCode != TBIFFRecord.Blank)
					{
						num2 = 7;
						continue;
					}
					spr\u171D spr_u171D = (spr\u171D)biffRecordRaw;
					this.ᜀ(A_0, spr_u171D.\u1714() + 1, spr_u171D.\u1713() + 1, (int)spr_u171D.\u1712(), A_3);
					num2 = 12;
					continue;
				}
				case 5:
					goto IL_0231;
				case 6:
					if (A_1 == null)
					{
						num2 = 17;
						continue;
					}
					num2 = 16;
					continue;
				case 7:
					num2 = 5;
					continue;
				case 8:
					goto IL_014C;
				case 9:
					return;
				case 10:
					goto IL_0080;
				case 11:
					goto IL_014C;
				case 12:
					goto IL_014C;
				case 13:
					goto IL_014C;
				case 14:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0231;
					}
					goto Block_7;
				case 15:
				{
					if (!rowStorageEnumerator.MoveNext())
					{
						num2 = 9;
						continue;
					}
					biffRecordRaw = rowStorageEnumerator.Current as BiffRecordRaw;
					TBIFFRecord typeCode = biffRecordRaw.TypeCode;
					num2 = 2;
					continue;
				}
				case 16:
					if (A_2 == null)
					{
						num2 = 14;
						continue;
					}
					rowStorageEnumerator = A_1.ᜀ(this.ᡉ) as RowStorageEnumerator;
					num2 = 0;
					continue;
				case 17:
					goto IL_012D;
				}
				if (A_0 == null)
				{
					num2 = 10;
					continue;
				}
				num2 = 6;
				continue;
				IL_014C:
				num2 = 15;
				continue;
				IL_0231:
				this.ᜀ(A_0, biffRecordRaw, rowStorageEnumerator, A_2, A_3, A_4);
				num2 = 11;
			}
			IL_0080:
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅅ㩇⍉㡋⭍≏", num));
			IL_012D:
			throw new ArgumentNullException(RecordTableEnumerator.b("㑅❇㵉", num));
			Block_7:
			if (false)
			{
			}
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("╅ⵇ♉⁋㵍", num));
		}
		}
	}

	// Token: 0x06004520 RID: 17696 RVA: 0x0029B8EC File Offset: 0x0029A8EC
	private void ᜀ(XmlWriter A_0, BiffRecordRaw A_1, RowStorageEnumerator A_2, XlsCellRecordCollection A_3, Dictionary<int, int> A_4, string A_5)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			int num2 = 12;
			string text2;
			spr\u1B7A.CellType cellType;
			for (;;)
			{
				spr᱒ spr᱒;
				string text3;
				switch (num2)
				{
				case 0:
					goto IL_0168;
				case 1:
					goto IL_02C8;
				case 2:
					if (A_1.TypeCode == TBIFFRecord.Formula)
					{
						num2 = 8;
						continue;
					}
					goto IL_0375;
				case 3:
					goto IL_0112;
				case 4:
				{
					spr\u225F spr_u225F;
					this.ᜀ(A_0, spr_u225F);
					num2 = 19;
					continue;
				}
				case 5:
					num2 = 15;
					continue;
				case 6:
					if (A_3 == null)
					{
						num2 = 3;
						continue;
					}
					num2 = 18;
					continue;
				case 7:
					goto IL_0332;
				case 8:
					spr᱒ = (spr᱒)A_1;
					num2 = 20;
					continue;
				case 9:
					goto IL_016D;
				case 10:
				{
					string text;
					if (this.ᜅ().InlineStrings.TryGetValue(text, out text2))
					{
						num2 = 14;
						continue;
					}
					goto IL_016D;
				}
				case 11:
					if (A_4 != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_0332;
				case 13:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0274;
					default:
						if (false)
						{
						}
						if (A_1 == null)
						{
							num2 = 0;
							continue;
						}
						num2 = 6;
						continue;
					}
					break;
				case 14:
					cellType = spr\u1B7A.CellType.inlineStr;
					text3 = RecordTableEnumerator.b("帶圸场吼儾⑀၂ㅄ㕆", num);
					num2 = 9;
					continue;
				case 15:
				{
					spr\u23A5 spr_u23A;
					if (A_4.ContainsKey((int)spr_u23A.ᜆ()))
					{
						num2 = 16;
						continue;
					}
					goto IL_0332;
				}
				case 16:
				{
					spr\u23A5 spr_u23A;
					int num3 = (int)spr_u23A.ᜆ();
					num3 = A_4[num3];
					spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("䐶", num), num3, 0);
					num2 = 7;
					continue;
				}
				case 17:
					goto IL_0285;
				case 18:
				{
					if (true)
					{
					}
					if (A_2 == null)
					{
						num2 = 1;
						continue;
					}
					A_0.WriteStartElement(A_5);
					spr\u23A5 spr_u23A = A_1 as spr\u23A5;
					string text = sprṔ.ᜂ(spr_u23A.ᜅ() + 1, spr_u23A.ᜄ() + 1);
					spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("䔶", num), text, null);
					num2 = 11;
					continue;
				}
				case 19:
					goto IL_0285;
				case 20:
				{
					spr\u225F spr_u225F;
					if ((spr_u225F = A_2.ᜀ()) != null)
					{
						goto IL_0274;
					}
					this.ᜀ(A_0, spr᱒, A_3);
					num2 = 17;
					continue;
				}
				case 21:
					goto IL_0094;
				case 22:
					goto IL_029D;
				}
				if (A_0 == null)
				{
					num2 = 21;
					continue;
				}
				num2 = 13;
				continue;
				IL_016D:
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("䌶", num), text3, RecordTableEnumerator.b("夶", num));
				num2 = 2;
				continue;
				IL_0274:
				num2 = 4;
				continue;
				IL_0285:
				this.ᜀ(A_0, spr᱒, cellType, A_2);
				num2 = 22;
				continue;
				IL_0332:
				cellType = this.ᜀ(A_1, out text3);
				text2 = null;
				num2 = 10;
			}
			IL_0094:
			throw new ArgumentNullException(RecordTableEnumerator.b("䀶䬸刺䤼娾㍀", num));
			IL_0112:
			throw new ArgumentNullException(RecordTableEnumerator.b("吶尸场儼䰾", num));
			IL_0168:
			throw new ArgumentNullException(RecordTableEnumerator.b("䔶尸堺刼䴾╀", num));
			IL_029D:
			goto IL_0375;
			IL_02C8:
			throw new ArgumentNullException(RecordTableEnumerator.b("䔶嘸䰺渼䬾⹀ㅂ⑄⁆ⱈ\u0e4a⍌㩎㱐㙒❔㙖ⵘ㑚⽜", num));
			IL_0375:
			this.ᜀ(A_0, A_1, cellType, text2);
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06004521 RID: 17697 RVA: 0x0029BC80 File Offset: 0x0029AC80
	private void ᜀ(XmlWriter A_0, int A_1, int A_2, int A_3, Dictionary<int, int> A_4)
	{
		int num = 10;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0062;
			case 1:
				if (A_4 == null)
				{
					num2 = 3;
					continue;
				}
				goto IL_00A2;
			case 3:
				goto IL_008C;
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
				if (A_0 == null)
				{
					num2 = 0;
				}
				else
				{
					num2 = 1;
				}
				break;
			}
		}
		IL_0062:
		throw new ArgumentNullException(RecordTableEnumerator.b("㜿ぁⵃ㉅ⵇ㡉", num));
		IL_008C:
		throw new ArgumentNullException(RecordTableEnumerator.b("⠿⍁㝃⹅ه⽉㭋ṍㅏ⁑ㅓ㡕ⱗፙ㉛㩝՟\u1a61ţᕥ", num));
		IL_00A2:
		A_0.WriteStartElement(RecordTableEnumerator.b("⌿", num));
		spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("㈿", num), sprṔ.ᜂ(A_2, A_1), string.Empty);
		int num3 = A_4[A_3];
		spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("㌿", num), num3, 0);
		A_0.WriteEndElement();
	}

	// Token: 0x06004522 RID: 17698 RVA: 0x0029BD8C File Offset: 0x0029AD8C
	private void ᜀ(XmlWriter A_0, sprᲀ A_1, Dictionary<int, int> A_2)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 8;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00EB;
				case 1:
				{
					int num3;
					int count;
					if (num3 >= count)
					{
						num2 = 4;
						continue;
					}
					int num4;
					int num5;
					List<ushort> list;
					this.ᜀ(A_0, num4, num5 + num3, Convert.ToInt32(list[num3]), A_2);
					num3++;
					num2 = 0;
					continue;
				}
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0167;
					default:
						goto IL_0073;
					}
					break;
				case 3:
					goto IL_00E6;
				case 4:
					return;
				case 5:
					if (A_1 == null)
					{
						num2 = 3;
						continue;
					}
					num2 = 6;
					continue;
				case 6:
				{
					if (A_2 == null)
					{
						goto IL_0167;
					}
					if (true)
					{
					}
					int num4 = A_1.\u1714() + 1;
					int num5 = A_1.ᜆ() + 1;
					List<ushort> list = A_1.ᜄ();
					int num3 = 0;
					int count = list.Count;
					num2 = 9;
					continue;
				}
				case 7:
					goto IL_0173;
				case 9:
					goto IL_00EB;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 5;
				continue;
				IL_00EB:
				num2 = 1;
				continue;
				IL_0167:
				num2 = 7;
			}
			IL_0073:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅅ㩇⍉㡋⭍≏", num));
			IL_00E6:
			throw new ArgumentNullException(RecordTableEnumerator.b("⭅㵇♉\u0e4b≍ㅏ㱑㽓ѕ㵗㥙㍛ⱝџ", num));
			IL_0173:
			throw new ArgumentNullException(RecordTableEnumerator.b("⹅⥇㥉\u244bM㕏║ѓ㝕⩗㽙㉛⩝⥟ౡc\u0365\u1067ཀྵὫ", num));
		}
		}
	}

	// Token: 0x06004523 RID: 17699 RVA: 0x0029BF28 File Offset: 0x0029AF28
	private void ᜀ(XmlWriter A_0, sprᨾ A_1, Dictionary<int, int> A_2)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			int num2 = 6;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					if (A_2 == null)
					{
						goto IL_01DC;
					}
					int num3 = A_1.\u1714() + 1;
					int num4 = A_1.ᜅ() + 1;
					List<sprᨾ.ᜀ> list = A_1.ᜀ();
					int num5 = 0;
					int count = list.Count;
					num2 = 8;
					continue;
				}
				case 1:
					if (A_1 == null)
					{
						num2 = 5;
						continue;
					}
					num2 = 0;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01DC;
					default:
						goto IL_0073;
					}
					break;
				case 3:
					goto IL_01E8;
				case 4:
					return;
				case 5:
					goto IL_00E1;
				case 7:
				{
					int num5;
					int count;
					if (num5 >= count)
					{
						num2 = 4;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("帼", num));
					List<sprᨾ.ᜀ> list;
					sprᨾ.ᜀ ᜀ = list[num5];
					int num3;
					int num4;
					spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("似", num), sprṔ.ᜂ(num4 + num5, num3), string.Empty);
					int num6 = (int)ᜀ.ᜀ();
					int num7 = A_2[num6];
					spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("丼", num), num7, 0);
					A_0.WriteElementString(RecordTableEnumerator.b("䬼", num), XmlConvert.ToString(ᜀ.ᜂ()));
					A_0.WriteEndElement();
					num5++;
					num2 = 9;
					continue;
				}
				case 8:
					goto IL_00E6;
				case 9:
					goto IL_00E6;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 1;
				continue;
				IL_00E6:
				num2 = 7;
				continue;
				IL_01DC:
				num2 = 3;
			}
			IL_0073:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䨼䴾⡀㝂⁄㕆", num));
			IL_00E1:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("值䨾ⵀᅂ⹄ᕆⱈ⡊≌㵎㕐", num));
			IL_01E8:
			throw new ArgumentNullException(RecordTableEnumerator.b("唼帾㉀⭂\u0b44≆㹈ᭊⱌ㵎㑐㵒⅔Ṗ㝘㽚㡜❞Ѡ\u1062", num));
		}
		}
	}

	// Token: 0x06004524 RID: 17700 RVA: 0x0029C140 File Offset: 0x0029B140
	private void ᜀ(XmlWriter A_0, spr\u225F A_1)
	{
		int num = 3;
		int num2 = 4;
		string text;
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
				A_0.WriteStartElement(RecordTableEnumerator.b("弸", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("䴸", num), spr\u1B7A.FormulaType.array.ToString());
				A_0.WriteAttributeString(RecordTableEnumerator.b("堸堺尼", num), RecordTableEnumerator.b("䴸䤺䠼娾", num));
				text = this.ᡈ.ᜁ(A_1.ᜅ());
				num2 = 3;
				continue;
			case 1:
				goto IL_0051;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_00FB;
				}
				break;
			case 3:
				if (text.Length > 8000)
				{
					num2 = 5;
					continue;
				}
				goto IL_017B;
			case 5:
				goto IL_00E3;
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				num2 = 1;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_0051:
		throw new ArgumentNullException(RecordTableEnumerator.b("丸䤺吼䬾⑀ㅂ", num));
		IL_00E3:
		throw new ApplicationException(RecordTableEnumerator.b("缸吺似刾㑀⽂⑄杆╈⹊⍌⡎═㭒畔㹖⩘筚⥜ぞ\u0e60䍢।ࡦݨ౪䍬佮㱰ቲ൴Ṷᑸ\u0e7aၼ彾\ue780\uec82\uf784\uea86ﲈ\ue78a\uec8c꾎\ufd90\uf692ﮔ\uf096\ued98\uf39a붜\uf69e튠莢", num) + 8000 + RecordTableEnumerator.b("\u1738", num));
		IL_00FB:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("堸䤺似帾㡀ᅂ⁄⑆♈㥊⥌", num));
		IL_017B:
		string text2 = sprṔ.ᜀ(A_1.ᜉ() + 1, A_1.ᜈ() + 1, A_1.ᜍ() + 1, A_1.ᜀ() + 1);
		A_0.WriteAttributeString(RecordTableEnumerator.b("䬸帺嬼", num), text2);
		A_0.WriteString(text);
		A_0.WriteEndElement();
	}

	// Token: 0x06004525 RID: 17701 RVA: 0x0029C310 File Offset: 0x0029B310
	private void ᜀ(XmlWriter A_0, spr᱒ A_1, XlsCellRecordCollection A_2)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			int num2 = 14;
			string text;
			for (;;)
			{
				sprᱧ sprᱧ;
				spr\u252B spr_u252B;
				Ptg ptg;
				switch (num2)
				{
				case 0:
					if (sprᱧ.ᜊ(spr_u252B.ᜆ()))
					{
						num2 = 1;
						continue;
					}
					goto IL_00BA;
				case 1:
					return;
				case 2:
					goto IL_0089;
				case 3:
					goto IL_01A3;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02E3;
					default:
						if (false)
						{
						}
						if (A_1 == null)
						{
							num2 = 3;
							continue;
						}
						num2 = 18;
						continue;
					}
					break;
				case 5:
					goto IL_0249;
				case 6:
					if (!this.ᡈ.ᜂ(A_1.ᜂ()))
					{
						num2 = 8;
						continue;
					}
					num2 = 15;
					continue;
				case 7:
					goto IL_02E3;
				case 8:
					num2 = 12;
					continue;
				case 9:
					goto IL_0084;
				case 10:
					if (text.Length > 8000)
					{
						num2 = 17;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("ⅆ", num));
					num2 = 6;
					continue;
				case 11:
					if (ptg.TokenCode == FormulaToken.tExp)
					{
						num2 = 7;
						continue;
					}
					goto IL_00BA;
				case 12:
					goto IL_0257;
				case 13:
					text = UtilityMethods.ᜀ(text);
					num2 = 2;
					continue;
				case 15:
					goto IL_01CC;
				case 16:
					if (text[0] == '=')
					{
						num2 = 13;
						continue;
					}
					goto IL_0089;
				case 17:
					goto IL_00B5;
				case 18:
					if (A_2 == null)
					{
						if (true)
						{
						}
						num2 = 5;
						continue;
					}
					ptg = A_1.ᜂ()[0];
					num2 = 11;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 9;
					continue;
				}
				num2 = 4;
				continue;
				IL_0089:
				num2 = 10;
				continue;
				IL_00BA:
				this.ᡈ.ᜃ(A_1.ᜂ());
				text = this.ᡈ.ᜀ(A_1.ᜂ(), 0, 0, false, null, false, true, A_2.sheet);
				num2 = 16;
				continue;
				IL_02E3:
				spr_u252B = ptg as spr\u252B;
				sprᱧ = A_2.Table.ᜄ().ᜁ(spr_u252B.ᜇ());
				num2 = 0;
			}
			IL_0084:
			throw new ArgumentNullException(RecordTableEnumerator.b("う㭈≊㥌⩎⍐", num));
			IL_00B5:
			throw new ApplicationException(RecordTableEnumerator.b("\u0a46⡈㍊\u244c≎\u2450㹒畔ㅖ㙘⥚ぜ⩞ൠɢ䕤୦౨ժ੬\u1b6eᥰ卲ᱴѶ奸", num) + 8000 + RecordTableEnumerator.b("楆", num));
			IL_01A3:
			throw new ArgumentNullException(RecordTableEnumerator.b("ⅆ♈㥊⁌㩎㵐㉒ݔ㉖㩘㑚⽜㭞", num));
			IL_01CC:
			bool flag = A_1.ᜃ();
			goto IL_02E9;
			IL_0249:
			throw new ArgumentNullException(RecordTableEnumerator.b("⑆ⱈ❊⅌㱎", num));
			IL_0257:
			flag = true;
			IL_02E9:
			bool flag2 = flag;
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("⑆⡈", num), flag2, false);
			A_0.WriteString(text);
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06004526 RID: 17702 RVA: 0x0029C62C File Offset: 0x0029B62C
	private void ᜀ(XmlWriter A_0, BiffRecordRaw A_1, spr\u1B7A.CellType A_2, string A_3)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			int num2 = 8;
			string text;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00AD;
				case 1:
					return;
				case 2:
					if (true)
					{
					}
					num2 = 5;
					continue;
				case 3:
				{
					TBIFFRecord typeCode;
					switch (typeCode)
					{
					case TBIFFRecord.Number:
						goto IL_01A8;
					case TBIFFRecord.Label:
						goto IL_0298;
					case TBIFFRecord.BoolErr:
					{
						spr\u249B spr_u249B = (spr\u249B)A_1;
						num2 = 4;
						continue;
					}
					default:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01CD;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					}
					break;
				}
				case 4:
				{
					spr\u249B spr_u249B;
					if (spr_u249B.ᜂ())
					{
						num2 = 13;
						continue;
					}
					text = spr_u249B.ᜄ().ToString();
					num2 = 9;
					continue;
				}
				case 5:
				{
					TBIFFRecord typeCode;
					if (typeCode != TBIFFRecord.RK)
					{
						num2 = 1;
						continue;
					}
					goto IL_01A8;
				}
				case 6:
					if (A_2 == spr\u1B7A.CellType.inlineStr)
					{
						num2 = 7;
						continue;
					}
					goto IL_0121;
				case 7:
					goto IL_00DF;
				case 9:
					goto IL_011C;
				case 10:
				{
					if (A_1 == null)
					{
						num2 = 11;
						continue;
					}
					TBIFFRecord typeCode = A_1.TypeCode;
					num2 = 14;
					continue;
				}
				case 11:
					goto IL_00FF;
				case 12:
					goto IL_0075;
				case 13:
				{
					spr\u249B spr_u249B;
					text = FormulaUtil.ErrorCodeToName[(int)spr_u249B.ᜄ()];
					num2 = 0;
					continue;
				}
				case 14:
				{
					TBIFFRecord typeCode;
					if (typeCode != TBIFFRecord.LabelSST)
					{
						num2 = 15;
						continue;
					}
					num2 = 6;
					continue;
				}
				case 15:
					goto IL_01CD;
				}
				if (A_0 == null)
				{
					num2 = 12;
					continue;
				}
				num2 = 10;
				continue;
				IL_01CD:
				num2 = 3;
			}
			IL_0075:
			throw new ArgumentNullException(RecordTableEnumerator.b("㽇㡉╋㩍㕏⁑", num));
			IL_007A:
			A_0.WriteElementString(RecordTableEnumerator.b("㹇", num), text);
			return;
			IL_00AD:
			goto IL_007A;
			IL_00DF:
			A_0.WriteStartElement(RecordTableEnumerator.b("ⅇ㥉", num));
			A_0.WriteElementString(RecordTableEnumerator.b("㱇", num), A_3);
			A_0.WriteEndElement();
			return;
			IL_00FF:
			throw new ArgumentNullException(RecordTableEnumerator.b("㩇⽉⽋⅍≏㙑", num));
			IL_011C:
			goto IL_007A;
			IL_0121:
			A_0.WriteElementString(RecordTableEnumerator.b("㹇", num), (A_1 as spr\u1C7C).ᜁ().ToString());
			return;
			IL_01A8:
			A_0.WriteElementString(RecordTableEnumerator.b("㹇", num), XmlConvert.ToString(((spr\u2230)A_1).ᜀ()));
			return;
			IL_0298:
			A_0.WriteElementString(RecordTableEnumerator.b("㹇", num), ((spr\u2170)A_1).ᜁ());
			return;
		}
		}
	}

	// Token: 0x06004527 RID: 17703 RVA: 0x0029C8F0 File Offset: 0x0029B8F0
	private void ᜀ(XmlWriter A_0, spr᱒ A_1, spr\u1B7A.CellType A_2, RowStorageEnumerator A_3)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 10;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_017E;
				case 1:
					goto IL_0232;
				case 2:
					goto IL_0097;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0172;
					default:
						if (false)
						{
						}
						if (!A_1.ᜁ())
						{
							num2 = 12;
							continue;
						}
						num2 = 5;
						continue;
					}
					break;
				case 4:
				{
					double num3;
					if (!double.IsNaN(num3))
					{
						num2 = 7;
						continue;
					}
					return;
				}
				case 5:
					goto IL_0139;
				case 6:
					return;
				case 7:
					A_0.WriteElementString(RecordTableEnumerator.b("ぅ", num), XmlConvert.ToString(A_1.ᜍ()));
					num2 = 8;
					continue;
				case 8:
					return;
				case 9:
					goto IL_0074;
				case 11:
					if (A_3 == null)
					{
						if (true)
						{
						}
						num2 = 2;
						continue;
					}
					num2 = 13;
					continue;
				case 12:
					num2 = 1;
					continue;
				case 13:
					switch (A_2)
					{
					case spr\u1B7A.CellType.b:
						num2 = 3;
						continue;
					case spr\u1B7A.CellType.e:
						goto IL_00CB;
					case spr\u1B7A.CellType.inlineStr:
					case spr\u1B7A.CellType.s:
						return;
					case spr\u1B7A.CellType.n:
					{
						double num3 = A_1.ᜍ();
						num2 = 4;
						continue;
					}
					case spr\u1B7A.CellType.str:
						goto IL_0180;
					default:
						num2 = 6;
						continue;
					}
					break;
				case 14:
					if (A_1 == null)
					{
						goto IL_0172;
					}
					num2 = 11;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 9;
					continue;
				}
				num2 = 14;
				continue;
				IL_0172:
				num2 = 0;
			}
			IL_0074:
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅅ㩇⍉㡋⭍≏", num));
			IL_0097:
			throw new ArgumentNullException(RecordTableEnumerator.b("㑅❇㵉Ὃ㩍㽏⁑㕓ㅕ㵗Ὑ㉛⭝ൟݡᙣݥᱧթṫ", num));
			IL_00CB:
			string text = FormulaUtil.ErrorCodeToName[(int)A_1.ᜏ()];
			A_0.WriteElementString(RecordTableEnumerator.b("ぅ", num), text);
			return;
			IL_0139:
			string text2 = RecordTableEnumerator.b("睅", num);
			goto IL_020F;
			IL_017E:
			throw new ArgumentNullException(RecordTableEnumerator.b("㑅ⵇ⥉⍋㱍㑏", num));
			IL_0180:
			A_0.WriteElementString(RecordTableEnumerator.b("ぅ", num), A_3.GetFormulaStringValue());
			return;
			IL_020F:
			string text3 = text2;
			A_0.WriteElementString(RecordTableEnumerator.b("ぅ", num), text3);
			return;
			IL_0232:
			text2 = RecordTableEnumerator.b("癅", num);
			goto IL_020F;
		}
		}
	}

	// Token: 0x06004528 RID: 17704 RVA: 0x0029CB6C File Offset: 0x0029BB6C
	private spr\u1B7A.CellType ᜀ(BiffRecordRaw A_0, out string A_1)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			int num2 = 6;
			spr\u1B7A.CellType cellType;
			for (;;)
			{
				TBIFFRecord typeCode;
				switch (num2)
				{
				case 0:
				{
					spr\u249B spr_u249B;
					if (spr_u249B.ᜂ())
					{
						num2 = 10;
						continue;
					}
					cellType = spr\u1B7A.CellType.b;
					A_1 = RecordTableEnumerator.b("唶", num);
					num2 = 27;
					continue;
				}
				case 1:
					return cellType;
				case 2:
					cellType = spr\u1B7A.CellType.b;
					A_1 = RecordTableEnumerator.b("唶", num);
					num2 = 16;
					continue;
				case 3:
					if (typeCode != TBIFFRecord.MulRK)
					{
						num2 = 21;
						continue;
					}
					goto IL_00FE;
				case 4:
					num2 = 15;
					continue;
				case 5:
					num2 = 14;
					continue;
				case 7:
				{
					if (typeCode != TBIFFRecord.Formula)
					{
						num2 = 22;
						continue;
					}
					spr᱒ spr᱒ = (spr᱒)A_0;
					num2 = 26;
					continue;
				}
				case 8:
					if (typeCode <= TBIFFRecord.RString)
					{
						num2 = 12;
						continue;
					}
					num2 = 11;
					continue;
				case 9:
				{
					spr᱒ spr᱒;
					if (spr᱒.ᜅ())
					{
						num2 = 33;
						continue;
					}
					cellType = spr\u1B7A.CellType.n;
					A_1 = RecordTableEnumerator.b("夶", num);
					num2 = 13;
					continue;
				}
				case 10:
					cellType = spr\u1B7A.CellType.e;
					A_1 = RecordTableEnumerator.b("制", num);
					num2 = 1;
					continue;
				case 11:
					if (typeCode != TBIFFRecord.LabelSST)
					{
						num2 = 5;
						continue;
					}
					goto IL_03AA;
				case 12:
					num2 = 7;
					continue;
				case 13:
					goto IL_01D3;
				case 14:
					switch (typeCode)
					{
					case TBIFFRecord.Number:
						goto IL_00FE;
					case TBIFFRecord.Label:
						cellType = spr\u1B7A.CellType.str;
						A_1 = RecordTableEnumerator.b("䐶䴸䤺", num);
						num2 = 30;
						continue;
					case TBIFFRecord.BoolErr:
					{
						spr\u249B spr_u249B = (spr\u249B)A_0;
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
						break;
					}
					default:
						num2 = 24;
						continue;
					}
					break;
				case 15:
					goto IL_03A5;
				case 16:
					goto IL_01B0;
				case 17:
					return cellType;
				case 18:
					if (typeCode != TBIFFRecord.RString)
					{
						num2 = 23;
						continue;
					}
					goto IL_03AA;
				case 19:
					if (typeCode != TBIFFRecord.RK)
					{
						num2 = 4;
						continue;
					}
					goto IL_00FE;
				case 20:
					goto IL_031F;
				case 21:
					num2 = 18;
					continue;
				case 22:
					num2 = 3;
					continue;
				case 23:
					num2 = 34;
					continue;
				case 24:
					num2 = 19;
					continue;
				case 25:
					cellType = spr\u1B7A.CellType.e;
					A_1 = RecordTableEnumerator.b("制", num);
					num2 = 20;
					continue;
				case 26:
				{
					spr᱒ spr᱒;
					if (spr᱒.ᜋ())
					{
						num2 = 2;
						continue;
					}
					num2 = 32;
					continue;
				}
				case 27:
					goto IL_01F6;
				case 28:
					goto IL_022A;
				case 29:
					goto IL_00CA;
				case 30:
					goto IL_0342;
				case 31:
					goto IL_011C;
				case 32:
				{
					if (true)
					{
					}
					spr᱒ spr᱒;
					if (spr᱒.ᜄ())
					{
						num2 = 25;
						continue;
					}
					num2 = 9;
					continue;
				}
				case 33:
					cellType = spr\u1B7A.CellType.str;
					A_1 = RecordTableEnumerator.b("䐶䴸䤺", num);
					num2 = 28;
					continue;
				case 34:
					goto IL_0207;
				}
				if (A_0 == null)
				{
					num2 = 29;
					continue;
				}
				typeCode = A_0.TypeCode;
				num2 = 8;
				continue;
				IL_00FE:
				cellType = spr\u1B7A.CellType.n;
				A_1 = RecordTableEnumerator.b("夶", num);
				num2 = 31;
				continue;
				IL_03AA:
				cellType = spr\u1B7A.CellType.s;
				A_1 = RecordTableEnumerator.b("䐶", num);
				num2 = 17;
			}
			IL_00CA:
			throw new ArgumentNullException(RecordTableEnumerator.b("䔶尸堺刼䴾╀", num));
			IL_011C:
			IL_01B0:
			IL_01D3:
			IL_01F6:
			return cellType;
			IL_0207:
			goto IL_022F;
			IL_022A:
			return cellType;
			IL_022F:
			throw new NotImplementedException(RecordTableEnumerator.b("䌶䀸䬺堼", num));
			IL_031F:
			IL_0342:
			return cellType;
			IL_03A5:
			goto IL_022F;
		}
		}
	}

	// Token: 0x06004529 RID: 17705 RVA: 0x0029CFCC File Offset: 0x0029BFCC
	public void ᜏ(XmlWriter A_0)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			for (;;)
			{
				SSTDictionary sstdictionary;
				int num3;
				int count;
				switch (num2)
				{
				case 0:
					sstdictionary.RemoveUnnecessaryStrings();
					num2 = 2;
					continue;
				case 1:
					goto IL_010E;
				case 2:
					goto IL_0073;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00ED;
					default:
						goto IL_0145;
					}
					break;
				case 4:
					goto IL_00ED;
				case 6:
					goto IL_012A;
				case 7:
				{
					if (num3 >= count)
					{
						num2 = 6;
						continue;
					}
					object sstcontentByIndex = sstdictionary.GetSSTContentByIndex(num3);
					this.ᜀ(A_0, sstcontentByIndex);
					num3++;
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				case 8:
					goto IL_010E;
				case 9:
					goto IL_0109;
				case 10:
					if (!this.ᡇ.IsCreated)
					{
						num2 = 0;
						continue;
					}
					goto IL_0073;
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 4;
				continue;
				IL_0073:
				A_0.WriteStartDocument();
				A_0.WriteStartElement(RecordTableEnumerator.b("㝃㕅㱇", num), RecordTableEnumerator.b("ⱃ㉅㱇㩉癋慍罏⅑㝓㹕㵗㝙㵛ⵝ也ൡᑣ\u0365٧ቩūɭᙯᵱٳ᭵\u1977\u0e79\u0f7b偽\uef7f\uf081\ue383ꦅﮇ憎ﺋ\ueb8d\uf18f\uf691\ue793ﺕﶗﾙ\ue89b\uf39d첟趡隣隥颧鲩莫쎭톯\udbb1\udab3", num));
				count = sstdictionary.Count;
				A_0.WriteAttributeString(RecordTableEnumerator.b("ㅃ⡅ⅇ㭉㥋⭍ፏ㵑⅓㡕ⱗ", num), count.ToString());
				num3 = 0;
				num2 = 8;
				continue;
				IL_00ED:
				if (this.ᡇ.HasInlineStrings)
				{
					num2 = 9;
					continue;
				}
				sstdictionary = this.ᡇ.InnerSST;
				num2 = 10;
				continue;
				IL_010E:
				num2 = 7;
			}
			IL_0109:
			this.ᡇ.SSTStream.Position = 0L;
			ShapeParser.WriteNodeFromStream(A_0, this.ᡇ.SSTStream);
			return;
			IL_012A:
			A_0.WriteEndElement();
			return;
			IL_0145:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㍃㑅ⅇ㹉⥋㱍", num));
		}
		}
	}

	// Token: 0x0600452A RID: 17706 RVA: 0x0029D1C8 File Offset: 0x0029C1C8
	private void ᜀ(XmlWriter A_0, object A_1)
	{
		int num = 5;
		int num2 = 13;
		for (;;)
		{
			string text;
			string text2;
			int length;
			switch (num2)
			{
			case 0:
				goto IL_010E;
			case 1:
			{
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("䠺吼", num));
				spr\u223A spr_u223A = A_1 as spr\u223A;
				num2 = 3;
				continue;
			}
			case 2:
				goto IL_017E;
			case 3:
			{
				spr\u223A spr_u223A;
				if (spr_u223A != null)
				{
					num2 = 4;
					continue;
				}
				goto IL_0091;
			}
			case 4:
				num2 = 6;
				continue;
			case 5:
				goto IL_007B;
			case 6:
			{
				spr\u223A spr_u223A;
				if (spr_u223A.ᜆ() > 0)
				{
					num2 = 11;
					continue;
				}
				goto IL_0091;
			}
			case 7:
				num2 = 9;
				continue;
			case 8:
				text = A_1.ToString();
				goto IL_0261;
			case 9:
			{
				spr\u223A spr_u223A;
				text = spr_u223A.ᜏ();
				goto IL_0261;
			}
			case 10:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007B;
				}
				if (false)
				{
				}
				if (text2[0] != ' ')
				{
					num2 = 14;
					continue;
				}
				goto IL_0113;
			case 11:
			{
				spr\u223A spr_u223A;
				this.ᜀ(A_0, spr_u223A);
				num2 = 0;
				continue;
			}
			case 12:
				goto IL_01A8;
			case 14:
				num2 = 20;
				continue;
			case 15:
				goto IL_0180;
			case 16:
				goto IL_0113;
			case 17:
			{
				spr\u223A spr_u223A;
				if (spr_u223A != null)
				{
					num2 = 7;
					continue;
				}
				num2 = 8;
				continue;
			}
			case 18:
				num2 = 10;
				continue;
			case 19:
				if (length > 0)
				{
					num2 = 18;
					continue;
				}
				goto IL_0180;
			case 20:
				if (text2[length - 1] == ' ')
				{
					num2 = 16;
					continue;
				}
				goto IL_0180;
			}
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			num2 = 1;
			continue;
			IL_0091:
			num2 = 17;
			continue;
			IL_0113:
			A_0.WriteAttributeString(RecordTableEnumerator.b("䌺值匾", num), RecordTableEnumerator.b("䠺䴼帾≀♂", num), null, RecordTableEnumerator.b("䬺似娾㉀♂㝄ㅆⱈ", num));
			num2 = 15;
			continue;
			IL_0180:
			text2 = this.ᜂ(text2);
			text2 = this.ᜃ(text2);
			A_0.WriteString(text2);
			A_0.WriteEndElement();
			num2 = 12;
			continue;
			IL_0261:
			text2 = text;
			text2 = text2.Replace(RecordTableEnumerator.b("ㄺ", num), RecordTableEnumerator.b("㘺㜼", num));
			length = text2.Length;
			A_0.WriteStartElement(RecordTableEnumerator.b("伺", num));
			if (true)
			{
			}
			num2 = 19;
		}
		IL_007B:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰺似嘾㕀♂㝄", num));
		IL_010E:
		goto IL_02CA;
		IL_017E:
		throw new ArgumentNullException(RecordTableEnumerator.b("伺堼䜾㕀", num));
		IL_01A8:
		IL_02CA:
		A_0.WriteEndElement();
	}

	// Token: 0x0600452B RID: 17707 RVA: 0x0029D4A8 File Offset: 0x0029C4A8
	private string ᜃ(string A_0)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder();
				int num2 = 10;
				for (;;)
				{
					int num3;
					int num4;
					char[] array;
					switch (num2)
					{
					case 0:
						goto IL_00F6;
					case 1:
						goto IL_015A;
					case 2:
					{
						if (num3 > 56319)
						{
							num2 = 0;
							continue;
						}
						char c;
						stringBuilder.Append(c);
						num2 = 6;
						continue;
					}
					case 3:
					{
						int length = A_0.Length;
						num2 = 5;
						continue;
					}
					case 4:
						goto IL_0133;
					case 5:
						goto IL_00B5;
					case 6:
						goto IL_00CD;
					case 7:
					{
						char c;
						if (Array.IndexOf<char>(spr\u1B7A.ᡆ, c) >= 0)
						{
							num2 = 8;
							continue;
						}
						goto IL_00F6;
					}
					case 8:
						goto IL_0182;
					case 9:
						goto IL_00CD;
					case 10:
						if (A_0 != null)
						{
							num2 = 3;
							continue;
						}
						goto IL_00B5;
					case 11:
						goto IL_0133;
					case 12:
					{
						if (num4 >= array.Length)
						{
							if (true)
							{
							}
							num2 = 1;
							continue;
						}
						char c = array[num4];
						num3 = (int)c;
						num2 = 13;
						continue;
					}
					case 13:
						if (num3 >= 32)
						{
							goto IL_008C;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0182;
						default:
							if (false)
							{
							}
							num2 = 14;
							continue;
						}
						break;
					case 14:
						num2 = 7;
						continue;
					}
					break;
					IL_008C:
					num2 = 2;
					continue;
					IL_0182:
					goto IL_008C;
					IL_00B5:
					array = A_0.ToCharArray();
					num4 = 0;
					num2 = 11;
					continue;
					IL_00CD:
					num4++;
					num2 = 4;
					continue;
					IL_00F6:
					stringBuilder.Append(string.Format(RecordTableEnumerator.b("栶䄸䀺\u0d3c䈾Ṁ", num), num3.ToString(RecordTableEnumerator.b("漶സ", num))));
					num2 = 9;
					continue;
					IL_0133:
					num2 = 12;
				}
			}
			IL_015A:
			return stringBuilder.ToString();
		}
		}
	}

	// Token: 0x0600452C RID: 17708 RVA: 0x0029D688 File Offset: 0x0029C688
	private string ᜂ(string A_0)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder(A_0);
				int num2 = 0;
				int num3 = 0;
				int num4 = 1;
				for (;;)
				{
					int num7;
					switch (num4)
					{
					case 0:
					{
						string text;
						if (spr\u1B7A.ᜁ(text))
						{
							num4 = 3;
							continue;
						}
						goto IL_018D;
					}
					case 1:
						goto IL_0130;
					case 2:
						goto IL_0151;
					case 3:
					{
						if (true)
						{
						}
						int num5;
						stringBuilder.Insert(num5 - 2 + num2, RecordTableEnumerator.b("携䔼\u0f3e煀療\u0344", num));
						num2 += RecordTableEnumerator.b("携䔼\u0f3e煀療\u0344", num).Length;
						num4 = 8;
						continue;
					}
					case 4:
					{
						int num6;
						if (num6 == 4)
						{
							num4 = 11;
							continue;
						}
						goto IL_018D;
					}
					case 5:
					{
						int num5;
						int num6 = num7 - num5;
						num4 = 4;
						continue;
					}
					case 6:
						goto IL_0130;
					case 7:
						if (num7 != -1)
						{
							num4 = 5;
							continue;
						}
						goto IL_01E2;
					case 8:
						goto IL_018D;
					case 9:
					{
						if (num3 >= A_0.Length)
						{
							num4 = 2;
							continue;
						}
						int num5 = A_0.IndexOf(RecordTableEnumerator.b("携䔼", num), num3);
						num4 = 12;
						continue;
					}
					case 10:
					{
						int num5;
						num5 += 2;
						num7 = A_0.IndexOf(RecordTableEnumerator.b("携", num), num5);
						num4 = 7;
						continue;
					}
					case 11:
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
							int num5;
							string text = A_0.Substring(num5, 4);
							break;
						}
						}
						num4 = 0;
						continue;
					case 12:
					{
						int num5;
						if (num5 != -1)
						{
							num4 = 10;
							continue;
						}
						goto IL_01E2;
					}
					}
					break;
					IL_0130:
					num4 = 9;
					continue;
					IL_018D:
					num3 = num7;
					num4 = 6;
				}
			}
			IL_0151:
			IL_01E2:
			return stringBuilder.ToString();
		}
		}
	}

	// Token: 0x0600452D RID: 17709 RVA: 0x0029D880 File Offset: 0x0029C880
	private static bool ᜁ(string A_0)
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
		int num;
		return int.TryParse(A_0, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out num);
	}

	// Token: 0x0600452E RID: 17710 RVA: 0x0029D8D0 File Offset: 0x0029C8D0
	private void ᜀ(XmlWriter A_0, spr\u223A A_1)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			XlsFontsCollection innerFonts;
			string text;
			string text2;
			int num3;
			int num4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					if (true)
					{
					}
					if (A_1 == null)
					{
						num2 = 2;
						continue;
					}
					A_1.ᜈ();
					innerFonts = this.ᡇ.InnerFonts;
					SortedList<int, int> sortedList = A_1.ᜇ();
					text = A_1.ᜏ();
					text2 = string.Empty;
					num3 = -1;
					num4 = 0;
					IEnumerator<KeyValuePair<int, int>> enumerator = sortedList.GetEnumerator();
					num2 = 3;
					continue;
				}
				case 2:
					goto IL_01A1;
				case 3:
					goto IL_01E6;
				case 4:
					goto IL_0056;
				}
				if (A_0 == null)
				{
					num2 = 4;
				}
				else
				{
					num2 = 0;
				}
			}
			IL_0056:
			throw new ArgumentNullException(RecordTableEnumerator.b("䬻䰽⤿㙁⅃㑅", num));
			IL_0156:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠻嬽㠿㙁", num));
			IL_01A1:
			goto IL_0156;
			IL_01E6:
			try
			{
				num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						IEnumerator<KeyValuePair<int, int>> enumerator;
						if (!enumerator.MoveNext())
						{
							num2 = 2;
							continue;
						}
						KeyValuePair<int, int> keyValuePair = enumerator.Current;
						int num5 = keyValuePair.Key - num4;
						text2 = text.Substring(num4, num5);
						this.ᜀ(A_0, innerFonts, text2, num3);
						num3 = keyValuePair.Value;
						num4 += num5;
						num2 = 3;
						continue;
					}
					case 2:
						goto IL_00BA;
					case 3:
						goto IL_009F;
					case 4:
						goto IL_0111;
					}
					goto IL_0081;
					IL_009F:
					num2 = 0;
					continue;
					IL_0081:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_00BA:
						num2 = 4;
						break;
					default:
						if (false)
						{
						}
						goto IL_009F;
					}
				}
				IL_0111:
				goto IL_01EB;
			}
			finally
			{
				num2 = 2;
				for (;;)
				{
					IEnumerator<KeyValuePair<int, int>> enumerator;
					switch (num2)
					{
					case 0:
						goto IL_0153;
					case 1:
						enumerator.Dispose();
						num2 = 0;
						continue;
					}
					if (enumerator == null)
					{
						break;
					}
					num2 = 1;
				}
				IL_0153:;
			}
			goto IL_0156;
			IL_01EB:
			text2 = text.Substring(num4);
			this.ᜀ(A_0, innerFonts, text2, num3);
			return;
		}
		}
	}

	// Token: 0x0600452F RID: 17711 RVA: 0x0029DAEC File Offset: 0x0029CAEC
	private void ᜀ(XmlWriter A_0, XlsFontsCollection A_1, string A_2, int A_3)
	{
		int num = 14;
		int num2 = 8;
		for (;;)
		{
			int length;
			switch (num2)
			{
			case 0:
				if (A_1 == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 10;
				continue;
			case 1:
				goto IL_022D;
			case 2:
				num2 = 9;
				continue;
			case 3:
				num2 = 15;
				continue;
			case 4:
				if (!A_2.EndsWith(RecordTableEnumerator.b("䵃", num)))
				{
					num2 = 3;
					continue;
				}
				goto IL_01A1;
			case 5:
				num2 = 7;
				continue;
			case 6:
				goto IL_0177;
			case 7:
				if (!A_2.EndsWith(RecordTableEnumerator.b("䥃䱅", num)))
				{
					num2 = 20;
					continue;
				}
				goto IL_01A1;
			case 9:
				if (!A_2.StartsWith(RecordTableEnumerator.b("䥃䱅", num)))
				{
					num2 = 5;
					continue;
				}
				goto IL_01A1;
			case 10:
				if (A_2 == null)
				{
					num2 = 1;
					continue;
				}
				A_2 = A_2.Replace(RecordTableEnumerator.b("乃", num), RecordTableEnumerator.b("䥃䱅", num));
				A_0.WriteStartElement(RecordTableEnumerator.b("㙃", num));
				num2 = 12;
				continue;
			case 11:
				goto IL_01DD;
			case 12:
				if (A_3 != -1)
				{
					num2 = 17;
					continue;
				}
				goto IL_0317;
			case 13:
				if (A_2[0] != ' ')
				{
					num2 = 18;
					continue;
				}
				goto IL_01A1;
			case 14:
				goto IL_0317;
			case 15:
				if (A_2.StartsWith(RecordTableEnumerator.b("䵃", num)))
				{
					num2 = 16;
					continue;
				}
				goto IL_0351;
			case 16:
				goto IL_01A1;
			case 17:
			{
				IFont font = A_1[A_3];
				this.ᜀ(A_0, font, RecordTableEnumerator.b("㙃ᙅ㩇", num));
				num2 = 14;
				continue;
			}
			case 18:
				num2 = 19;
				continue;
			case 19:
			{
				if (true)
				{
				}
				char c;
				if (c != ' ')
				{
					num2 = 2;
					continue;
				}
				goto IL_01A1;
			}
			case 20:
				num2 = 4;
				continue;
			case 21:
				goto IL_0087;
			case 22:
				if (length > 0)
				{
					goto IL_0341;
				}
				goto IL_0351;
			case 23:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0341;
				default:
				{
					if (false)
					{
					}
					char c = A_2[length - 1];
					num2 = 13;
					continue;
				}
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 21;
				continue;
			}
			num2 = 0;
			continue;
			IL_01A1:
			A_0.WriteAttributeString(RecordTableEnumerator.b("㱃⭅⑇", num), RecordTableEnumerator.b("㝃㙅⥇⥉⥋", num), null, RecordTableEnumerator.b("㑃㑅ⵇ㥉⥋㱍♏㝑", num));
			num2 = 11;
			continue;
			IL_0317:
			A_0.WriteStartElement(RecordTableEnumerator.b("ぃ", num));
			length = A_2.Length;
			num2 = 22;
			continue;
			IL_0341:
			num2 = 23;
		}
		IL_0087:
		throw new ArgumentNullException(RecordTableEnumerator.b("㍃㑅ⅇ㹉⥋㱍", num));
		IL_0177:
		throw new ArgumentNullException(RecordTableEnumerator.b("≃⥅♇㹉㽋", num));
		IL_01DD:
		goto IL_0351;
		IL_022D:
		throw new ArgumentNullException(RecordTableEnumerator.b("㝃㉅㩇᥉㡋㱍㥏㱑㍓", num));
		IL_0351:
		A_0.WriteValue(A_2);
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x06004530 RID: 17712 RVA: 0x0029DE60 File Offset: 0x0029CE60
	private void ᜂ(XmlWriter A_0)
	{
		int num = 1;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00A5;
			case 1:
				if (!this.ᜁ())
				{
					num2 = 4;
					continue;
				}
				goto IL_00A5;
			case 3:
				goto IL_0040;
			case 4:
				IL_008F:
				A_0.WriteStartElement(RecordTableEnumerator.b("吶嘸场刼䴾㉀", num));
				this.ᜁ(A_0);
				A_0.WriteEndElement();
				num2 = 0;
				continue;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			num2 = 1;
			continue;
			IL_00A5:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_008F;
			default:
				goto IL_00BB;
			}
		}
		IL_0040:
		throw new ArgumentNullException(RecordTableEnumerator.b("䀶䬸刺䤼娾㍀", num));
		IL_00BB:
		if (false)
		{
		}
	}

	// Token: 0x06004531 RID: 17713 RVA: 0x0029DF30 File Offset: 0x0029CF30
	private void ᜁ(XmlWriter A_0)
	{
		int num = 7;
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0017:
				int num2 = 3;
				for (;;)
				{
					int num3;
					int num4;
					Color[] palette;
					switch (num2)
					{
					case 0:
						goto IL_0117;
					case 1:
						goto IL_00F8;
					case 2:
						goto IL_00F8;
					case 4:
						if (num3 >= num4)
						{
							num2 = 0;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0017;
						default:
						{
							if (true)
							{
							}
							if (false)
							{
							}
							Color color = palette[num3];
							this.ᜂ(A_0, RecordTableEnumerator.b("似堾⍀B⩄⭆♈㥊", num), color);
							num3++;
							num2 = 1;
							continue;
						}
						}
						break;
					case 5:
						goto IL_004D;
					}
					if (A_0 == null)
					{
						num2 = 5;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("吼儾╀♂㵄≆ⵈࡊ≌⍎㹐⅒♔", num));
					palette = this.ᡇ.Palette;
					num3 = 0;
					num4 = palette.Length;
					num2 = 2;
					continue;
					IL_00F8:
					num2 = 4;
				}
			}
			IL_004D:
			throw new ArgumentNullException(RecordTableEnumerator.b("䨼䴾⡀㝂⁄㕆", num));
			IL_0117:
			A_0.WriteEndElement();
			return;
		}
	}

	// Token: 0x06004532 RID: 17714 RVA: 0x0029E068 File Offset: 0x0029D068
	private bool ᜁ()
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				List<Color> innerPalette = this.ᡇ.InnerPalette;
				Color[] array = XlsWorkbook.ᜨ;
				flag = true;
				int num = 0;
				int count = innerPalette.Count;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return flag;
					case 1:
					{
						Color color;
						Color color2;
						if (color.ToArgb() != color2.ToArgb())
						{
							num2 = 5;
							continue;
						}
						num++;
						if (true)
						{
						}
						num2 = 2;
						continue;
					}
					case 2:
						goto IL_00CB;
					case 3:
						goto IL_00CB;
					case 4:
						if (num < count)
						{
							Color color = innerPalette[num];
							Color color2 = array[num];
							num2 = 1;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return flag;
						default:
							if (false)
							{
							}
							num2 = 6;
							continue;
						}
						break;
					case 5:
						flag = false;
						num2 = 0;
						continue;
					case 6:
						return flag;
					}
					break;
					IL_00CB:
					num2 = 4;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x06004533 RID: 17715 RVA: 0x0029E17C File Offset: 0x0029D17C
	private void ᜀ(XmlWriter A_0, XlsWorksheet A_1, Dictionary<int, int> A_2)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			for (;;)
			{
				bool flag;
				double defaultColumnWidth;
				int num3;
				spr\u216E spr_u216E;
				switch (num2)
				{
				case 0:
					goto IL_0089;
				case 1:
				{
					if (A_2 == null)
					{
						num2 = 9;
						continue;
					}
					spr\u216E[] array = A_1.ColumnInformation;
					flag = true;
					defaultColumnWidth = A_1.DefaultColumnWidth;
					num3 = 1;
					int maxColumnCount = this.ᡇ.MaxColumnCount;
					goto IL_0245;
				}
				case 2:
					num2 = 17;
					continue;
				case 4:
					goto IL_0084;
				case 5:
				{
					int maxColumnCount;
					if (num3 > maxColumnCount)
					{
						num2 = 2;
						continue;
					}
					spr\u216E[] array;
					spr_u216E = array[num3];
					num2 = 16;
					continue;
				}
				case 6:
					A_0.WriteEndElement();
					num2 = 11;
					continue;
				case 7:
					if (A_1 == null)
					{
						num2 = 18;
						continue;
					}
					num2 = 1;
					continue;
				case 8:
					if (flag)
					{
						num2 = 10;
						continue;
					}
					goto IL_0089;
				case 9:
					goto IL_01AC;
				case 10:
					A_0.WriteStartElement(RecordTableEnumerator.b("崽⼿⹁㝃", num));
					num2 = 0;
					continue;
				case 11:
					goto IL_0163;
				case 12:
					num2 = 8;
					continue;
				case 13:
					goto IL_013F;
				case 14:
					goto IL_00F6;
				case 15:
					goto IL_00F6;
				case 16:
					if (spr_u216E != null)
					{
						num2 = 12;
						continue;
					}
					goto IL_013F;
				case 17:
					if (!flag)
					{
						num2 = 6;
						continue;
					}
					return;
				case 18:
					goto IL_013D;
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 7;
				continue;
				IL_0089:
				num3 = this.ᜀ(A_0, spr_u216E, A_2, defaultColumnWidth, A_1);
				flag = false;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0245:
					num2 = 14;
					continue;
				default:
					if (false)
					{
					}
					num2 = 13;
					continue;
				}
				IL_00F6:
				num2 = 5;
				continue;
				IL_013F:
				num3++;
				num2 = 15;
			}
			IL_0084:
			throw new ArgumentNullException(RecordTableEnumerator.b("䤽㈿⭁ぃ⍅㩇", num));
			IL_013D:
			throw new ArgumentNullException(RecordTableEnumerator.b("䴽⠿❁⅃㉅", num));
			IL_0163:
			return;
			IL_01AC:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("娽⤿⅁ᝃ㉅ㅇ♉⥋㵍", num));
		}
		}
	}

	// Token: 0x06004534 RID: 17716 RVA: 0x0029E3E0 File Offset: 0x0029D3E0
	private int ᜀ(XmlWriter A_0, spr\u216E A_1, Dictionary<int, int> A_2, double A_3, XlsWorksheet A_4)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			int num2 = 10;
			int num5;
			double num6;
			for (;;)
			{
				int num4;
				switch (num2)
				{
				case 0:
					num2 = 4;
					continue;
				case 1:
					num2 = 7;
					continue;
				case 2:
				{
					int num3;
					if (!A_2.TryGetValue(num3, out num4))
					{
						num2 = 8;
						continue;
					}
					goto IL_026A;
				}
				case 3:
					goto IL_017F;
				case 4:
					goto IL_02A2;
				case 5:
					goto IL_026A;
				case 6:
					if (A_2 == null)
					{
						num2 = 0;
						continue;
					}
					num5 = this.ᜀ(A_4, (int)(A_1.ᜈ() + 1));
					A_0.WriteStartElement(RecordTableEnumerator.b("夹医刽", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("圹唻倽", num), ((int)(A_1.ᜈ() + 1)).ToString());
					A_0.WriteAttributeString(RecordTableEnumerator.b("圹崻䘽", num), num5.ToString());
					num6 = (double)A_4.ᜊ((int)A_1.ᜉ()) / 256.0;
					A_0.WriteAttributeString(RecordTableEnumerator.b("䴹唻娽㐿⩁", num), num6.ToString(NumberFormatInfo.InvariantInfo));
					num2 = 3;
					continue;
				case 7:
					goto IL_02D6;
				case 8:
				{
					int num3;
					num4 = num3;
					num2 = 5;
					continue;
				}
				case 9:
					goto IL_01A4;
				case 11:
					goto IL_0074;
				case 12:
				{
					int num3 = (int)A_1.ᜌ();
					num2 = 2;
					continue;
				}
				case 13:
					goto IL_0201;
				case 14:
					if (A_0 != null)
					{
						num2 = 6;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_017F;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				}
				if (A_1 == null)
				{
					num2 = 11;
					continue;
				}
				num2 = 14;
				continue;
				IL_017F:
				if ((int)A_1.ᜌ() != A_4.ParentWorkbook.DefaultXFIndex)
				{
					num2 = 12;
					continue;
				}
				IL_01A4:
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("刹唻娽\u243f❁⩃", num), A_1.ᜆ(), false);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("堹夻䴽㐿сⵃ㉅", num), A_1.ᜅ(), false);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("䨹吻儽⸿❁ぃ⽅⭇", num), A_1.ᜁ(), false);
				num2 = 13;
				continue;
				IL_026A:
				A_0.WriteAttributeString(RecordTableEnumerator.b("䤹䠻䜽ⰿ❁", num), num4.ToString());
				num2 = 9;
			}
			IL_0074:
			if (true)
			{
			}
			return int.MaxValue;
			IL_0201:
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("夹䤻䴽㐿ⵁ⥃ᅅⅇ⹉㡋♍", num), A_1.ᜎ() || A_3 != num6, false);
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("夹医刽ⰿ⍁㑃㕅ⵇ⹉", num), A_1.ᜄ(), false);
			spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("唹䤻䨽ⰿ⭁⩃⍅ч⽉㩋⭍㱏", num), (int)A_1.ᜊ(), 0);
			A_0.WriteEndElement();
			return num5;
			IL_02A2:
			throw new ArgumentNullException(RecordTableEnumerator.b("帹唻崽ጿ㙁㵃⩅ⵇ㥉", num));
			IL_02D6:
			throw new ArgumentNullException(RecordTableEnumerator.b("䴹主圽㐿❁㙃", num));
		}
		}
	}

	// Token: 0x06004535 RID: 17717 RVA: 0x0029E720 File Offset: 0x0029D720
	private int ᜀ(XlsWorksheet A_0, int A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u216E[] array = A_0.ColumnInformation;
				spr\u216E spr_u216E = array[A_1];
				int num = 11;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 3;
						continue;
					case 1:
					{
						spr\u216E spr_u216E2;
						if (spr_u216E2.ᜄ() == spr_u216E.ᜄ())
						{
							num = 8;
							continue;
						}
						return A_1;
					}
					case 2:
						goto IL_00FC;
					case 3:
					{
						if (true)
						{
						}
						spr\u216E spr_u216E2;
						if (spr_u216E2.ᜊ() == spr_u216E.ᜊ())
						{
							num = 14;
							continue;
						}
						return A_1;
					}
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return A_1;
						default:
							if (false)
							{
							}
							num = 1;
							continue;
						}
						break;
					case 5:
					{
						spr\u216E spr_u216E2;
						if (spr_u216E2.ᜌ() == spr_u216E.ᜌ())
						{
							num = 12;
							continue;
						}
						return A_1;
					}
					case 6:
					{
						spr\u216E spr_u216E2;
						if (spr_u216E2.ᜉ() == spr_u216E.ᜉ())
						{
							num = 4;
							continue;
						}
						return A_1;
					}
					case 7:
					{
						spr\u216E spr_u216E2;
						if (spr_u216E2 != null)
						{
							num = 9;
							continue;
						}
						return A_1;
					}
					case 8:
						num = 15;
						continue;
					case 9:
						num = 5;
						continue;
					case 10:
					{
						if (A_1 >= this.ᡇ.MaxColumnCount)
						{
							num = 13;
							continue;
						}
						int num2 = A_1 + 1;
						spr\u216E spr_u216E2 = array[num2];
						num = 7;
						continue;
					}
					case 11:
						goto IL_00FC;
					case 12:
						num = 6;
						continue;
					case 13:
						return A_1;
					case 14:
						A_1++;
						num = 2;
						continue;
					case 15:
					{
						spr\u216E spr_u216E2;
						if (spr_u216E2.ᜆ() == spr_u216E.ᜆ())
						{
							num = 0;
							continue;
						}
						return A_1;
					}
					}
					break;
					IL_00FC:
					num = 10;
				}
			}
			return A_1;
		}
	}

	// Token: 0x06004536 RID: 17718 RVA: 0x0029E90C File Offset: 0x0029D90C
	private void ᜀ(XmlWriter A_0, XlsDataValidationTable A_1)
	{
		int num = 12;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
			{
				int num3;
				int count;
				if (num3 < count)
				{
					XlsDataValidationCollection xlsDataValidationCollection = A_1[num3];
					this.ᜀ(A_0, xlsDataValidationCollection);
					num3++;
					num2 = 9;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0072;
				default:
					if (false)
					{
					}
					num2 = 2;
					continue;
				}
				break;
			}
			case 2:
				return;
			case 3:
				goto IL_0072;
			case 4:
			{
				if (A_1.Count == 0)
				{
					num2 = 7;
					continue;
				}
				int num3 = 0;
				int count = A_1.Count;
				num2 = 6;
				continue;
			}
			case 5:
				goto IL_004C;
			case 6:
				goto IL_007F;
			case 7:
				goto IL_010A;
			case 8:
				num2 = 4;
				continue;
			case 9:
				goto IL_007F;
			}
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			num2 = 3;
			continue;
			IL_0072:
			if (A_1 != null)
			{
				num2 = 8;
				continue;
			}
			return;
			IL_007F:
			num2 = 1;
		}
		IL_004C:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("㕁㙃⽅㱇⽉㹋", num));
		IL_010A:;
	}

	// Token: 0x06004537 RID: 17719 RVA: 0x0029EA34 File Offset: 0x0029DA34
	private void ᜀ(XmlWriter A_0, XlsDataValidationCollection A_1)
	{
		int num = 10;
		int num2 = 10;
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
				goto IL_0175;
			case 1:
				goto IL_0192;
			case 2:
				if (A_1 != null)
				{
					num2 = 4;
					continue;
				}
				return;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_01DE;
				}
				break;
			case 4:
				num2 = 5;
				continue;
			case 5:
			{
				if (A_1.Count == 0)
				{
					if (true)
					{
					}
					num2 = 3;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("\u243f⍁ぃ❅ṇ⭉⁋❍㑏㍑⁓㽕㝗㑙⽛", num));
				int count = A_1.Count;
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("⌿ⵁㅃ⡅㱇", num), count, 0);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("\u243f⭁㝃❅⩇♉⥋ṍ≏㵑㥓♕ⱗ⥙", num), A_1.IsPromptBoxVisible, false);
				num2 = 8;
				continue;
			}
			case 6:
				goto IL_0060;
			case 7:
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("㠿ᕁⵃ⡅ⱇ╉㭋", num), A_1.PromptBoxVPosition, 0);
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("㤿ᕁⵃ⡅ⱇ╉㭋", num), A_1.PromptBoxHPosition, 0);
				num2 = 6;
				continue;
			case 8:
				if (A_1.IsPromptBoxPositionFixed)
				{
					num2 = 7;
					continue;
				}
				goto IL_0060;
			case 9:
				goto IL_005B;
			case 11:
				goto IL_0175;
			case 12:
			{
				int count;
				if (num3 >= count)
				{
					num2 = 1;
					continue;
				}
				this.ᜀ(A_0, A_1[num3]);
				num3++;
				num2 = 11;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 9;
				continue;
			}
			num2 = 2;
			continue;
			IL_0060:
			num3 = 0;
			num2 = 0;
			continue;
			IL_0175:
			num2 = 12;
		}
		IL_005B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㜿ぁⵃ㉅ⵇ㡉", num));
		IL_0192:
		A_0.WriteEndElement();
		return;
		IL_01DE:
		if (false)
		{
		}
	}

	// Token: 0x06004538 RID: 17720 RVA: 0x0029EC30 File Offset: 0x0029DC30
	private void ᜀ(XmlWriter A_0, XlsValidation A_1)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			string text2;
			string text3;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				IL_015E:
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("嘶唸场刼䠾\u0340⽂⑄⥆≈", num), A_1.IgnoreBlank, false);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("䐶儸吺䨼笾㍀ⱂ㕄\u0346♈㱊⍌", num), A_1.IsSuppressDropDownArrow, false);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("䐶儸吺䨼瘾⽀㍂い㍆ш⹊㹌㱎ぐ㑒ご", num), A_1.ShowInput, false);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("䐶儸吺䨼稾㍀ㅂ⩄㕆ш⹊㹌㱎ぐ㑒ご", num), A_1.ShowError, false);
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("制䬸䤺刼䴾ᕀ⩂ㅄ⭆ⱈ", num), A_1.ErrorTitle, string.Empty);
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("制䬸䤺刼䴾", num), A_1.ErrorMessage, string.Empty);
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("䜶䬸吺值伾㕀ᝂⱄ㍆╈⹊", num), A_1.InputTitle, string.Empty);
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("䜶䬸吺值伾㕀", num), A_1.InputMessage, string.Empty);
				string text = string.Join(RecordTableEnumerator.b("᜶", num), A_1.DVRanges);
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("䐶䠸䤺堼夾", num), text, null);
				text2 = A_1.GetFirstSecondFormula(this.ᡈ, true);
				text3 = A_1.GetFirstSecondFormula(this.ᡈ, false);
				num2 = 6;
				break;
			}
			default:
				if (false)
				{
				}
				num2 = 8;
				break;
			}
			for (;;)
			{
				AlertStyleType alertStyle;
				ValidationComparisonOperator compareOperator;
				switch (num2)
				{
				case 0:
					text2 = text2.Replace('\0', ',');
					A_0.WriteElementString(RecordTableEnumerator.b("儶嘸䤺值䨾ⵀ≂瑄", num), text2);
					num2 = 22;
					continue;
				case 1:
					if (alertStyle != AlertStyleType.Stop)
					{
						num2 = 9;
						continue;
					}
					goto IL_0429;
				case 2:
					if (text2 != string.Empty)
					{
						num2 = 0;
						continue;
					}
					goto IL_011A;
				case 3:
				{
					CellDataType allowType;
					if (allowType != CellDataType.Any)
					{
						num2 = 13;
						continue;
					}
					goto IL_0402;
				}
				case 4:
					if (compareOperator != ValidationComparisonOperator.Between)
					{
						num2 = 19;
						continue;
					}
					goto IL_015E;
				case 5:
				{
					if (A_1 == null)
					{
						num2 = 21;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("匶堸伺尼椾\u2040⽂ⱄ⍆⡈㽊\u244c⁎㽐", num));
					CellDataType allowType = A_1.AllowType;
					num2 = 3;
					continue;
				}
				case 6:
					if (text2 != null)
					{
						num2 = 16;
						continue;
					}
					goto IL_011A;
				case 7:
					goto IL_0402;
				case 9:
					A_0.WriteAttributeString(RecordTableEnumerator.b("制䬸䤺刼䴾ቀ㝂㱄⭆ⱈ", num), this.ᜀ(alertStyle));
					num2 = 10;
					continue;
				case 10:
					goto IL_0429;
				case 11:
					if (true)
					{
					}
					if (text3 != string.Empty)
					{
						num2 = 14;
						continue;
					}
					goto IL_0453;
				case 12:
					num2 = 11;
					continue;
				case 13:
				{
					CellDataType allowType;
					A_0.WriteAttributeString(RecordTableEnumerator.b("䌶䀸䬺堼", num), this.ᜀ(allowType));
					num2 = 7;
					continue;
				}
				case 14:
					text3 = text3.Replace('\0', ',');
					A_0.WriteElementString(RecordTableEnumerator.b("儶嘸䤺值䨾ⵀ≂睄", num), text3);
					num2 = 20;
					continue;
				case 15:
					if (text3 != null)
					{
						num2 = 12;
						continue;
					}
					goto IL_0453;
				case 16:
					num2 = 2;
					continue;
				case 17:
					goto IL_00B0;
				case 18:
					goto IL_0104;
				case 19:
					A_0.WriteAttributeString(RecordTableEnumerator.b("堶䤸帺似帾㕀ⱂ㝄", num), this.ᜀ(compareOperator));
					num2 = 18;
					continue;
				case 20:
					goto IL_02E6;
				case 21:
					goto IL_015C;
				case 22:
					goto IL_011A;
				}
				if (A_0 == null)
				{
					num2 = 17;
					continue;
				}
				num2 = 5;
				continue;
				IL_011A:
				num2 = 15;
				continue;
				IL_0402:
				alertStyle = A_1.AlertStyle;
				num2 = 1;
				continue;
				IL_0429:
				compareOperator = A_1.CompareOperator;
				num2 = 4;
			}
			IL_00B0:
			throw new ArgumentNullException(RecordTableEnumerator.b("䀶䬸刺䤼娾㍀", num));
			IL_0104:
			goto IL_015E;
			IL_015C:
			throw new ArgumentNullException(RecordTableEnumerator.b("匶堸伺尼椾\u2040⽂ⱄ⍆⡈㽊\u244c⁎㽐", num));
			IL_02E6:
			IL_0453:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06004539 RID: 17721 RVA: 0x0029F098 File Offset: 0x0029E098
	private string ᜀ(CellDataType A_0)
	{
		int num = 0;
		for (;;)
		{
			if (true)
			{
			}
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 1;
					continue;
				case 1:
					goto IL_00CC;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00CC;
					default:
						if (false)
						{
						}
						switch (A_0)
						{
						case CellDataType.Any:
							goto IL_00A3;
						case CellDataType.Integer:
							goto IL_00CE;
						case CellDataType.Decimal:
							goto IL_00EC;
						case CellDataType.User:
							goto IL_00DD;
						case CellDataType.Date:
							goto IL_00FB;
						case CellDataType.Time:
							goto IL_00B2;
						case CellDataType.TextLength:
							goto IL_0085;
						case CellDataType.Formula:
							goto IL_0094;
						default:
							num2 = 0;
							continue;
						}
						break;
					}
					break;
				}
				break;
			}
		}
		IL_0085:
		return RecordTableEnumerator.b("䈵崷䈹䠻爽┿ⱁ⍃㉅⁇", num);
		IL_0094:
		return RecordTableEnumerator.b("唵䴷䤹䠻儽ⴿ", num);
		IL_00A3:
		return RecordTableEnumerator.b("堵圷吹夻", num);
		IL_00B2:
		return RecordTableEnumerator.b("䈵儷圹夻", num);
		IL_00CC:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("刵夷丹崻樽㤿㉁⅃", num));
		IL_00CE:
		return RecordTableEnumerator.b("䄵倷唹倻嬽", num);
		IL_00DD:
		return RecordTableEnumerator.b("娵儷䤹䠻", num);
		IL_00EC:
		return RecordTableEnumerator.b("刵崷夹唻匽ℿ⹁", num);
		IL_00FB:
		return RecordTableEnumerator.b("刵夷丹夻", num);
	}

	// Token: 0x0600453A RID: 17722 RVA: 0x0029F1C4 File Offset: 0x0029E1C4
	private string ᜀ(AlertStyleType A_0)
	{
		int num = 17;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0069;
			}
			if (false)
			{
			}
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					num2 = 1;
					continue;
				case 1:
					goto IL_009A;
				case 2:
					switch (A_0)
					{
					case AlertStyleType.Stop:
						goto IL_0069;
					case AlertStyleType.Warning:
						goto IL_009C;
					case AlertStyleType.Info:
						goto IL_0078;
					default:
						num2 = 0;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_0069:
		return RecordTableEnumerator.b("㑆㵈⑊㵌", num);
		IL_0078:
		return RecordTableEnumerator.b("⹆❈ⵊ≌㵎㱐㉒⅔㹖㙘㕚", num);
		IL_009A:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("≆㭈㥊≌㵎ɐ❒ⱔ㭖㱘", num));
		IL_009C:
		return RecordTableEnumerator.b("う⡈㥊⍌♎㽐㑒", num);
	}

	// Token: 0x0600453B RID: 17723 RVA: 0x0029F290 File Offset: 0x0029E290
	private string ᜀ(ValidationComparisonOperator A_0)
	{
		int num = 19;
		for (;;)
		{
			if (true)
			{
			}
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 1;
					continue;
				case 1:
					goto IL_00CC;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00CC;
					default:
						if (false)
						{
						}
						switch (A_0)
						{
						case ValidationComparisonOperator.Between:
							goto IL_00A3;
						case ValidationComparisonOperator.NotBetween:
							goto IL_00B2;
						case ValidationComparisonOperator.Equal:
							goto IL_00FB;
						case ValidationComparisonOperator.NotEqual:
							goto IL_00DD;
						case ValidationComparisonOperator.Greater:
							goto IL_00EC;
						case ValidationComparisonOperator.Less:
							goto IL_00CE;
						case ValidationComparisonOperator.GreaterOrEqual:
							goto IL_0094;
						case ValidationComparisonOperator.LessOrEqual:
							goto IL_0085;
						default:
							num2 = 0;
							continue;
						}
						break;
					}
					break;
				}
				break;
			}
		}
		IL_0085:
		return RecordTableEnumerator.b("╈⹊㹌㱎Ր㭒㑔㥖ᙘ⥚ᡜ\u2e5eᑠɢ।", num);
		IL_0094:
		return RecordTableEnumerator.b("⹈㥊⡌⹎═㙒❔\u0356ㅘ㩚㍜\u105e፠♢ᑤቦࡨݪ", num);
		IL_00A3:
		return RecordTableEnumerator.b("⭈⹊㥌㡎㑐㙒㭔", num);
		IL_00B2:
		return RecordTableEnumerator.b("❈⑊㥌ൎ㑐❒≔㉖㱘㕚", num);
		IL_00CC:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⩈⑊⁌㽎ぐ⅒ごᡖ⥘㹚⽜㹞ᕠ\u0c62ᝤ", num));
		IL_00CE:
		return RecordTableEnumerator.b("╈⹊㹌㱎Ր㭒㑔㥖", num);
		IL_00DD:
		return RecordTableEnumerator.b("❈⑊㥌\u0a4e⁐♒㑔㭖", num);
		IL_00EC:
		return RecordTableEnumerator.b("⹈㥊⡌⹎═㙒❔\u0356ㅘ㩚㍜", num);
		IL_00FB:
		return RecordTableEnumerator.b("ⱈ㩊㡌⹎㵐", num);
	}

	// Token: 0x0600453C RID: 17724 RVA: 0x0029F3BC File Offset: 0x0029E3BC
	public void ᜀ(XmlWriter A_0, IAutoFilters A_1)
	{
		int num = 0;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0191:
			num2 = 4;
			break;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			num2 = 2;
			break;
		}
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
				goto IL_015E;
			case 1:
				goto IL_0178;
			case 3:
				goto IL_015E;
			case 4:
				goto IL_019C;
			case 5:
				if (A_1 != null)
				{
					num2 = 11;
					continue;
				}
				return;
			case 6:
			{
				XlsAutoFilter xlsAutoFilter;
				this.ᜂ(A_0, xlsAutoFilter);
				num2 = 12;
				continue;
			}
			case 7:
			{
				int count;
				if (num3 >= count)
				{
					num2 = 1;
					continue;
				}
				XlsAutoFilter xlsAutoFilter = (XlsAutoFilter)A_1[num3];
				num2 = 8;
				continue;
			}
			case 8:
			{
				XlsAutoFilter xlsAutoFilter;
				if (xlsAutoFilter.IsFiltered)
				{
					num2 = 6;
					continue;
				}
				goto IL_00FF;
			}
			case 9:
				goto IL_007C;
			case 10:
			{
				if (A_1.Count == 0)
				{
					goto IL_0191;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("圵䴷丹医砽⤿⹁ぃ⍅㩇", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("䐵崷尹", num), (A_1.Range as XlsRange).RangeAddressLocal);
				num3 = 0;
				int count = A_1.Count;
				num2 = 0;
				continue;
			}
			case 11:
				num2 = 10;
				continue;
			case 12:
				goto IL_00FF;
			}
			if (A_0 == null)
			{
				num2 = 9;
				continue;
			}
			num2 = 5;
			continue;
			IL_00FF:
			num3++;
			num2 = 3;
			continue;
			IL_015E:
			num2 = 7;
		}
		IL_007C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䄵䨷匹䠻嬽㈿", num));
		IL_0178:
		A_0.WriteEndElement();
		return;
		IL_019C:;
	}

	// Token: 0x0600453D RID: 17725 RVA: 0x0029F570 File Offset: 0x0029E570
	private void ᜂ(XmlWriter A_0, XlsAutoFilter A_1)
	{
		int num = 5;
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
			int num2 = 9;
			for (;;)
			{
				string text;
				string text2;
				switch (num2)
				{
				case 0:
					num2 = 7;
					continue;
				case 1:
					goto IL_0154;
				case 2:
					if (A_1 == null)
					{
						num2 = 8;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("崺吼匾㕀♂㝄ц♈❊㡌≎㽐", num));
					spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("堺刼匾ࡀ❂", num), A_1.Index - 1, -1);
					num2 = 13;
					continue;
				case 3:
					text = A_1.SecondCondition.String;
					if (true)
					{
					}
					num2 = 1;
					continue;
				case 4:
					goto IL_0243;
				case 5:
					this.ᜁ(A_0, A_1);
					num2 = 4;
					continue;
				case 6:
					goto IL_0168;
				case 7:
					if (!A_1.IsSimple2)
					{
						num2 = 17;
						continue;
					}
					goto IL_012A;
				case 8:
					goto IL_0128;
				case 10:
					goto IL_021A;
				case 11:
					if (A_1.HasFirstCondition)
					{
						num2 = 16;
						continue;
					}
					goto IL_01E1;
				case 12:
					if (A_1.HasSecondCondition)
					{
						num2 = 3;
						continue;
					}
					goto IL_0154;
				case 13:
					if (A_1.IsTop10Items)
					{
						num2 = 5;
						continue;
					}
					num2 = 15;
					continue;
				case 14:
					goto IL_0099;
				case 15:
					if (!A_1.IsSimple1)
					{
						num2 = 0;
						continue;
					}
					goto IL_012A;
				case 16:
					text2 = A_1.FirstCondition.String;
					num2 = 18;
					continue;
				case 17:
					this.ᜀ(A_0, A_1);
					num2 = 10;
					continue;
				case 18:
					goto IL_01E1;
				}
				if (A_0 == null)
				{
					num2 = 14;
					continue;
				}
				num2 = 2;
				continue;
				IL_012A:
				text2 = null;
				text = null;
				num2 = 11;
				continue;
				IL_0154:
				this.ᜀ(A_0, text2, text);
				num2 = 6;
				continue;
				IL_01E1:
				num2 = 12;
			}
			IL_0099:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰺似嘾㕀♂㝄", num));
			IL_0128:
			throw new ArgumentNullException(RecordTableEnumerator.b("娺䠼䬾⹀Ղⱄ⭆㵈⹊㽌", num));
			IL_0168:
			IL_0243:
			break;
		}
		}
		IL_021A:
		A_0.WriteEndElement();
	}

	// Token: 0x0600453E RID: 17726 RVA: 0x0029F7C8 File Offset: 0x0029E7C8
	private void ᜀ(XmlWriter A_0, string A_1, string A_2)
	{
		int num = 10;
		for (;;)
		{
			IL_0009:
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					this.ᜀ(A_0, A_1);
					num2 = 7;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						if (A_1 != null)
						{
							num2 = 0;
							continue;
						}
						goto IL_010C;
					}
					break;
				case 2:
					num2 = 3;
					continue;
				case 3:
					if (A_2 == null)
					{
						num2 = 9;
						continue;
					}
					goto IL_006E;
				case 4:
					if (A_2 != null)
					{
						num2 = 8;
						continue;
					}
					goto IL_0146;
				case 6:
					if (A_1 == null)
					{
						num2 = 2;
						continue;
					}
					goto IL_006E;
				case 7:
					goto IL_010C;
				case 8:
					this.ᜀ(A_0, A_2);
					num2 = 10;
					continue;
				case 9:
					return;
				case 10:
					goto IL_00F6;
				case 11:
					goto IL_0054;
				}
				if (A_0 == null)
				{
					num2 = 11;
					continue;
				}
				num2 = 6;
				continue;
				IL_006E:
				if (true)
				{
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("☿⭁⡃㉅ⵇ㡉㽋", num));
				num2 = 1;
				continue;
				IL_010C:
				num2 = 4;
			}
		}
		IL_0054:
		throw new ArgumentNullException(RecordTableEnumerator.b("㜿ぁⵃ㉅ⵇ㡉", num));
		IL_00F6:
		IL_0146:
		A_0.WriteEndElement();
	}

	// Token: 0x0600453F RID: 17727 RVA: 0x0029F924 File Offset: 0x0029E924
	private void ᜀ(XmlWriter A_0, string A_1)
	{
		int num = 19;
		if (A_0 != null)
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
				A_0.WriteStartElement(RecordTableEnumerator.b("⽈≊⅌㭎㑐⅒", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("㽈⩊⅌", num), A_1);
				A_0.WriteEndElement();
				return;
			}
		}
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("㹈㥊\u244c㭎㑐⅒", num));
	}

	// Token: 0x06004540 RID: 17728 RVA: 0x0029F9B0 File Offset: 0x0029E9B0
	private void ᜁ(XmlWriter A_0, XlsAutoFilter A_1)
	{
		int num = 0;
		int num2 = 3;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			case 1:
				goto IL_0033;
			default:
				goto IL_0033;
			}
			IL_0070:
			num2 = 2;
			continue;
			IL_0033:
			if (false)
			{
			}
			switch (num2)
			{
			case 0:
				goto IL_0083;
			case 1:
				goto IL_005A;
			case 2:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				goto IL_00A1;
			}
			if (A_0 != null)
			{
				goto IL_0070;
			}
			num2 = 1;
		}
		IL_005A:
		throw new ArgumentNullException(RecordTableEnumerator.b("䄵䨷匹䠻嬽㈿", num));
		IL_0083:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("圵䴷丹医砽⤿⹁ぃ⍅㩇", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("䈵圷䨹\u0d3b\u0e3d", num));
		spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("䈵圷䨹", num), A_1.ShowTopItem, true);
		spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("䘵崷䠹弻嬽⸿㙁", num), A_1.IsTop10Percent, false);
		spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("䀵夷嘹", num), A_1.Top10Items, -1);
		spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("倵儷嘹䠻嬽㈿ᑁ╃⩅", num), A_1.FirstCondition.Double, -1.0);
		A_0.WriteEndElement();
	}

	// Token: 0x06004541 RID: 17729 RVA: 0x0029FAF4 File Offset: 0x0029EAF4
	private void ᜀ(XmlWriter A_0, XlsAutoFilter A_1)
	{
		int num = 8;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				this.ᜀ(A_0, A_1.FirstCondition);
				num2 = 1;
				continue;
			case 1:
				goto IL_013A;
			case 2:
				goto IL_010A;
			case 4:
				if (A_1.HasSecondCondition)
				{
					num2 = 7;
					continue;
				}
				goto IL_016E;
			case 5:
				if (A_1.HasFirstCondition)
				{
					num2 = 0;
					continue;
				}
				goto IL_013A;
			case 6:
				goto IL_0057;
			case 7:
				goto IL_0158;
			case 8:
				goto IL_0124;
			case 9:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0158;
				}
				if (false)
				{
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("崽㔿ㅁぃ⥅╇\u0c49╋≍\u244f㝑♓╕", num));
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("弽⸿♁", num), A_1.IsAnd, false);
				num2 = 5;
				continue;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 6;
				continue;
			}
			num2 = 9;
			continue;
			IL_013A:
			num2 = 4;
			continue;
			IL_0158:
			this.ᜀ(A_0, A_1.SecondCondition);
			num2 = 8;
		}
		IL_0057:
		throw new ArgumentNullException(RecordTableEnumerator.b("䤽㈿⭁ぃ⍅㩇", num));
		IL_010A:
		throw new ArgumentNullException(RecordTableEnumerator.b("弽㔿㙁⭃Eⅇ♉㡋⭍≏", num));
		IL_0124:
		IL_016E:
		A_0.WriteEndElement();
	}

	// Token: 0x06004542 RID: 17730 RVA: 0x0029FC78 File Offset: 0x0029EC78
	private void ᜀ(XmlWriter A_0, IAutoFilterCondition A_1)
	{
		int num = 9;
		int num2 = 2;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			case 1:
				goto IL_0033;
			default:
				goto IL_0033;
			}
			IL_0070:
			if (true)
			{
			}
			num2 = 0;
			continue;
			IL_0033:
			if (false)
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
				goto IL_005A;
			}
			if (A_0 != null)
			{
				goto IL_0070;
			}
			num2 = 3;
		}
		IL_005A:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠾㍀⩂ㅄ≆㭈", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("帾㑀㝂⩄ņ⁈❊㥌⩎⍐ၒ㩔㥖㵘㉚⥜㙞\u0e60\u0d62", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("尾㑀あㅄ⡆⑈\u0d4a\u244c⍎═㙒❔", num));
		string text = this.ᜀ(A_1.ConditionOperator);
		spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("倾ㅀ♂㝄♆㵈⑊㽌", num), text, RecordTableEnumerator.b("娾\u3040㙂⑄⭆", num));
		string text2 = this.ᜀ(A_1);
		spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("䤾\u2040⽂", num), text2, string.Empty);
		A_0.WriteEndElement();
	}

	// Token: 0x06004543 RID: 17731 RVA: 0x0029FD94 File Offset: 0x0029ED94
	private string ᜀ(FilterConditionType A_0)
	{
		int num = 3;
		for (;;)
		{
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 2;
					continue;
				case 1:
					switch (A_0)
					{
					case FilterConditionType.Less:
						goto IL_0051;
					case FilterConditionType.Equal:
						goto IL_006F;
					case FilterConditionType.LessOrEqual:
						goto IL_00C8;
					case FilterConditionType.Greater:
						goto IL_00D7;
					case FilterConditionType.NotEqual:
						goto IL_007E;
					case FilterConditionType.GreaterOrEqual:
						goto IL_0060;
					default:
						num2 = 0;
						continue;
					}
					break;
				case 2:
					goto IL_00BE;
				}
				break;
			}
		}
		IL_0051:
		return RecordTableEnumerator.b("唸帺丼䰾ᕀ⭂⑄⥆", num);
		IL_0060:
		return RecordTableEnumerator.b("常䤺堼帾㕀♂㝄ፆⅈ⩊⍌", num);
		IL_006F:
		return RecordTableEnumerator.b("尸䨺䠼帾ⵀ", num);
		IL_007E:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00E6:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("弸刺儼䬾⑀ㅂل⡆❈⽊\u244c㭎㡐㱒㭔", num));
		default:
			if (false)
			{
			}
			return RecordTableEnumerator.b("圸吺䤼稾\u3040㙂⑄⭆", num);
		}
		IL_00BE:
		if (true)
		{
		}
		goto IL_00E6;
		IL_00C8:
		return RecordTableEnumerator.b("唸帺丼䰾ᕀ⭂⑄⥆و㥊ࡌ㹎\u2450㉒㥔", num);
		IL_00D7:
		return RecordTableEnumerator.b("常䤺堼帾㕀♂㝄ፆⅈ⩊⍌", num);
	}

	// Token: 0x06004544 RID: 17732 RVA: 0x0029FE9C File Offset: 0x0029EE9C
	private ushort ᜀ(spr\u2408 A_0)
	{
		for (;;)
		{
			IL_0000:
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 1:
					A_0.ᜀ(1);
					num = 5;
					continue;
				case 2:
					if (A_0.ᜄ() == 0)
					{
						num = 6;
						continue;
					}
					goto IL_0073;
				case 4:
					A_0.ᜀ(2);
					num = 8;
					continue;
				case 5:
					goto IL_00EB;
				case 6:
					A_0.ᜀ(3);
					num = 10;
					continue;
				case 7:
					if (A_0.ᜃ() != 0)
					{
						num = 9;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						num = 4;
						continue;
					}
					break;
				case 8:
					goto IL_006E;
				case 9:
					if (A_0.ᜄ() == 0)
					{
						num = 1;
						continue;
					}
					goto IL_0144;
				case 10:
					goto IL_0142;
				case 11:
					if (A_0.ᜃ() == 0)
					{
						num = 0;
						continue;
					}
					goto IL_0073;
				case 12:
					if (true)
					{
					}
					num = 11;
					continue;
				}
				if (A_0 != null)
				{
					num = 12;
					continue;
				}
				goto IL_0144;
				IL_0073:
				num = 7;
			}
		}
		IL_006E:
		IL_00EB:
		IL_0142:
		IL_0144:
		return A_0.ᜆ();
	}

	// Token: 0x06004545 RID: 17733 RVA: 0x0029FFF4 File Offset: 0x0029EFF4
	private string ᜀ(IAutoFilterCondition A_0)
	{
		int num = 14;
		for (;;)
		{
			FilterDataType dataType = A_0.DataType;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00A9;
				case 1:
					switch (dataType)
					{
					case FilterDataType.FloatingPoint:
						goto IL_00E7;
					case FilterDataType.String:
						goto IL_00AB;
					case FilterDataType.Boolean:
						num2 = 2;
						continue;
					case FilterDataType.ErrorCode:
						goto IL_00B2;
					default:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009E;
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
				case 2:
					if (!A_0.Boolean)
					{
						goto IL_009E;
					}
					goto IL_00D0;
				case 3:
					num2 = 4;
					continue;
				case 4:
					goto IL_00CE;
				}
				break;
				IL_009E:
				num2 = 0;
			}
		}
		IL_00A9:
		return RecordTableEnumerator.b("瑃", num);
		IL_00AB:
		return A_0.String;
		IL_00B2:
		return FormulaUtil.ErrorCodeToName[(int)A_0.ErrorCode];
		IL_00CE:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⁃❅㱇⭉ᡋ㝍⁏㝑", num));
		IL_00D0:
		if (true)
		{
		}
		return RecordTableEnumerator.b("畃", num);
		IL_00E7:
		return A_0.Double.ToString();
	}

	// Token: 0x06004546 RID: 17734 RVA: 0x002A010C File Offset: 0x0029F10C
	private void ᜀ(XmlWriter A_0, XmlWriter A_1, XlsConditionalFormats A_2, ref int A_3, ref int A_4)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					goto IL_0177;
				case 3:
					if (A_1 == null)
					{
						num2 = 6;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01B5;
					default:
						if (false)
						{
						}
						num2 = 7;
						continue;
					}
					break;
				case 4:
					goto IL_01B3;
				case 5:
					goto IL_0068;
				case 6:
					goto IL_0115;
				case 7:
				{
					if (A_2 == null)
					{
						num2 = 4;
						continue;
					}
					int count = A_2.Count;
					num2 = 9;
					continue;
				}
				case 8:
					goto IL_015B;
				case 9:
				{
					int count;
					if (count == 0)
					{
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("⅁⭃⡅ⱇ⍉㡋❍㽏㱑㕓㩕ṗ㕙⹛㍝şᙡ\u1063ཥ٧൩", num));
					string text = string.Join(RecordTableEnumerator.b("扁", num), A_2.CellsList);
					spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("ㅁ㕃㑅ⵇⱉ", num), text, null);
					int num3 = 0;
					num2 = 10;
					continue;
				}
				case 10:
					goto IL_015B;
				case 11:
				{
					int count;
					int num3;
					if (num3 >= count)
					{
						num2 = 1;
						continue;
					}
					sprᲖ sprᲖ = A_2[num3] as sprᲖ;
					this.ᜀ(A_0, A_1, sprᲖ, ref A_3, ref A_4);
					num3++;
					num2 = 8;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				num2 = 3;
				continue;
				IL_015B:
				num2 = 11;
			}
			IL_0068:
			throw new ArgumentNullException(RecordTableEnumerator.b("㕁㙃⽅㱇⽉㹋", num));
			IL_0115:
			goto IL_01B5;
			IL_0177:
			A_0.WriteEndElement();
			return;
			IL_01B3:
			throw new ArgumentNullException(RecordTableEnumerator.b("⅁⭃⡅ⱇ⍉㡋❍㽏㱑㕓㩕ṗ㕙⹛㍝şᙡᝣ", num));
			IL_01B5:
			throw new ArgumentNullException(RecordTableEnumerator.b("㕁㙃⽅㱇⽉㹋\u0a4d⡏㑑", num));
		}
		}
	}

	// Token: 0x06004547 RID: 17735 RVA: 0x002A02FC File Offset: 0x0029F2FC
	private void ᜀ(XmlWriter A_0, XmlWriter A_1, sprᲖ A_2, ref int A_3, ref int A_4)
	{
		int num = 16;
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			int num2 = 31;
			for (;;)
			{
				ConditionalFormatType formatType;
				XlsConditionalFormat xlsConditionalFormat;
				ConditionalFormatType conditionalFormatType;
				switch (num2)
				{
				case 0:
					num2 = 23;
					continue;
				case 1:
					num2 = 18;
					continue;
				case 2:
					if (A_2.SecondFormula != string.Empty)
					{
						goto IL_00EC;
					}
					goto IL_0372;
				case 3:
					goto IL_01B5;
				case 4:
					if (A_1 == null)
					{
						num2 = 5;
						continue;
					}
					num2 = 8;
					continue;
				case 5:
					goto IL_049D;
				case 6:
					goto IL_026E;
				case 7:
					goto IL_0291;
				case 8:
					if (A_2 == null)
					{
						num2 = 11;
						continue;
					}
					formatType = A_2.FormatType;
					A_0.WriteStartElement(RecordTableEnumerator.b("╅⹇ᡉ㥋≍㕏", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("㉅ㅇ㩉⥋", num), this.ᜀ(A_2.FormatType));
					num2 = 20;
					continue;
				case 9:
					if (formatType == ConditionalFormatType.CellValue)
					{
						num2 = 12;
						continue;
					}
					goto IL_03F9;
				case 10:
					goto IL_03D8;
				case 11:
					goto IL_0304;
				case 12:
					spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("⥅㡇⽉㹋⽍\u244f㵑♓", num), this.ᜀ(A_2.Operator), string.Empty);
					num2 = 28;
					continue;
				case 13:
					if (A_2.FirstFormula != null)
					{
						num2 = 1;
						continue;
					}
					goto IL_0165;
				case 14:
				{
					string text = xlsConditionalFormat.ᜀ(this.ᡈ, false);
					A_0.WriteElementString(RecordTableEnumerator.b("⁅❇㡉⅋㭍㱏㍑", num), text);
					num2 = 16;
					continue;
				}
				case 15:
					num2 = 25;
					continue;
				case 16:
					goto IL_0372;
				case 17:
					goto IL_00C6;
				case 18:
					if (A_2.FirstFormula != string.Empty)
					{
						num2 = 29;
						continue;
					}
					goto IL_0165;
				case 19:
					num2 = 2;
					continue;
				case 20:
					if (!A_2.IsFontFormatPresent)
					{
						num2 = 24;
						continue;
					}
					goto IL_0296;
				case 21:
					if (!A_2.IsBorderFormatPresent)
					{
						num2 = 0;
						continue;
					}
					goto IL_0296;
				case 22:
					goto IL_0296;
				case 23:
					if (!A_2.IsPatternFormatPresent)
					{
						goto IL_03D8;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00EC;
					default:
						if (false)
						{
						}
						num2 = 22;
						continue;
					}
					break;
				case 24:
					num2 = 21;
					continue;
				case 25:
					goto IL_014C;
				case 26:
					switch (conditionalFormatType)
					{
					case ConditionalFormatType.DataBar:
						this.ᜀ(A_0, A_2.DataBar.Wrapped);
						num2 = 6;
						continue;
					case ConditionalFormatType.IconSet:
						this.ᜀ(A_0, A_2.IconSet.Wrapped);
						num2 = 3;
						continue;
					case ConditionalFormatType.ColorScale:
						this.ᜀ(A_0, A_2.ColorScale.Wrapped);
						num2 = 7;
						continue;
					default:
						num2 = 15;
						continue;
					}
					break;
				case 27:
					goto IL_0165;
				case 28:
					goto IL_03F9;
				case 29:
				{
					string text2 = xlsConditionalFormat.ᜀ(this.ᡈ, true);
					A_0.WriteElementString(RecordTableEnumerator.b("⁅❇㡉⅋㭍㱏㍑", num), text2);
					num2 = 27;
					continue;
				}
				case 30:
					if (A_2.SecondFormula != null)
					{
						num2 = 19;
						continue;
					}
					goto IL_0372;
				}
				if (A_0 == null)
				{
					num2 = 17;
					continue;
				}
				num2 = 4;
				continue;
				IL_00EC:
				num2 = 14;
				continue;
				IL_0165:
				num2 = 30;
				continue;
				IL_0296:
				this.ᜃ(A_1, A_2);
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("≅ぇⱉՋ⩍", num), A_3, int.MinValue);
				A_3++;
				num2 = 10;
				continue;
				IL_0372:
				conditionalFormatType = formatType;
				num2 = 26;
				continue;
				IL_03D8:
				num2 = 9;
				continue;
				IL_03F9:
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("㙅㩇⍉⍋㱍㥏♑ⵓ", num), A_4, int.MinValue);
				A_4++;
				xlsConditionalFormat = (XlsConditionalFormat)A_2;
				num2 = 13;
			}
			IL_00C6:
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅅ㩇⍉㡋⭍≏", num));
			IL_014C:
			IL_01B5:
			IL_026E:
			IL_0291:
			goto IL_04A2;
			IL_0304:
			throw new ArgumentNullException(RecordTableEnumerator.b("╅❇⑉⡋❍\u244f㭑㭓㡕", num));
			IL_049D:
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅅ㩇⍉㡋⭍≏ᙑⱓさ", num));
			IL_04A2:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06004548 RID: 17736 RVA: 0x002A07B4 File Offset: 0x0029F7B4
	private void ᜀ(XmlWriter A_0, IColorScale A_1)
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
				case 0:
				{
					int num3;
					int count;
					if (num3 >= count)
					{
						num2 = 1;
						continue;
					}
					IList<IColorConditionValue> criteria;
					this.ᜀ(A_0, criteria[num3]);
					num3++;
					num2 = 5;
					continue;
				}
				case 1:
				{
					int num4 = 0;
					IList<IColorConditionValue> criteria;
					int count2 = criteria.Count;
					num2 = 3;
					continue;
				}
				case 2:
				{
					int num4;
					int count2;
					if (num4 >= count2)
					{
						num2 = 4;
						continue;
					}
					IList<IColorConditionValue> criteria;
					this.ᜂ(A_0, RecordTableEnumerator.b("弻儽ⰿⵁ㙃", num), criteria[num4].FormatColor);
					num4++;
					num2 = 9;
					continue;
				}
				case 3:
					goto IL_0163;
				case 4:
					goto IL_0183;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E6;
					default:
						if (false)
						{
						}
						goto IL_0137;
					}
					break;
				case 6:
					goto IL_00E6;
				case 8:
					goto IL_0137;
				case 9:
					goto IL_0163;
				case 10:
					goto IL_0065;
				case 11:
				{
					if (A_1 == null)
					{
						num2 = 6;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("弻儽ⰿⵁ㙃ᕅ⭇⭉⁋⭍", num));
					IList<IColorConditionValue> criteria = A_1.Criteria;
					int num3 = 0;
					int count = criteria.Count;
					num2 = 8;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 10;
					continue;
				}
				num2 = 11;
				continue;
				IL_0137:
				if (true)
				{
				}
				num2 = 0;
				continue;
				IL_0163:
				num2 = 2;
			}
			IL_0065:
			throw new ArgumentNullException(RecordTableEnumerator.b("䬻䰽⤿㙁⅃㑅", num));
			IL_00E6:
			throw new ArgumentNullException(RecordTableEnumerator.b("弻儽ⰿⵁ㙃ᕅ⭇⭉⁋⭍", num));
			IL_0183:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06004549 RID: 17737 RVA: 0x002A0994 File Offset: 0x0029F994
	private void ᜀ(XmlWriter A_0, IIconSet A_1)
	{
		int num = 17;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0094;
			case 1:
			{
				int num3;
				int count;
				if (num3 >= count)
				{
					num2 = 3;
					continue;
				}
				IList<IConditionValue> iconCriteria;
				this.ᜀ(A_0, iconCriteria[num3]);
				num3++;
				goto IL_0058;
			}
			case 2:
				goto IL_0094;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0058;
				default:
					goto IL_0194;
				}
				break;
			case 4:
				goto IL_00D4;
			case 5:
				goto IL_0044;
			case 7:
			{
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("⹆⩈⑊⍌ᱎ㑐❒", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("⹆⩈⑊⍌ᱎ㑐❒", num), spr\u21EF.ᜥ[(int)A_1.IconSet]);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("㝆ⱈ㥊⹌⩎㽐❒", num), A_1.PercentileValues, false);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("㕆ⱈ㵊⡌㵎≐㙒", num), A_1.IsReverseOrder, false);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("㑆ⅈ⑊㩌᥎ぐ㽒\u2054㉖", num), !A_1.ShowIconOnly, true);
				IList<IConditionValue> iconCriteria = A_1.IconCriteria;
				int num3 = 0;
				int count = iconCriteria.Count;
				num2 = 2;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			if (true)
			{
			}
			num2 = 7;
			continue;
			IL_0058:
			num2 = 0;
			continue;
			IL_0094:
			num2 = 1;
		}
		IL_0044:
		throw new ArgumentNullException(RecordTableEnumerator.b("う㭈≊㥌⩎⍐", num));
		IL_00D4:
		throw new ArgumentNullException(RecordTableEnumerator.b("⹆⩈⑊⍌ᱎ㑐❒", num));
		IL_0194:
		if (false)
		{
		}
		A_0.WriteEndElement();
	}

	// Token: 0x0600454A RID: 17738 RVA: 0x002A0B44 File Offset: 0x0029FB44
	private void ᜀ(XmlWriter A_0, IDataBar A_1)
	{
		int num = 9;
		int num2 = 1;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				goto IL_006F;
			case 2:
				goto IL_0046;
			case 3:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				goto IL_0085;
			}
			if (A_0 == null)
			{
				num2 = 2;
			}
			else
			{
				num2 = 3;
			}
		}
		IL_0046:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠾㍀⩂ㅄ≆㭈", num));
		IL_006F:
		throw new ArgumentNullException(RecordTableEnumerator.b("嬾\u2040㝂⑄Ն⡈㥊", num));
		IL_0085:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_006F;
		default:
			if (false)
			{
			}
			A_0.WriteStartElement(RecordTableEnumerator.b("嬾\u2040㝂⑄Ն⡈㥊", num));
			spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("刾⡀ⵂ\u0944≆❈ⱊ㥌❎", num), A_1.PercentMin, 10);
			spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("刾\u2040㭂\u0944≆❈ⱊ㥌❎", num), A_1.PercentMax, 90);
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("䰾⥀ⱂ㉄ᅆ⡈❊㡌⩎", num), A_1.ShowValue, true);
			this.ᜀ(A_0, A_1.MinPoint);
			this.ᜀ(A_0, A_1.MaxPoint);
			this.ᜂ(A_0, RecordTableEnumerator.b("尾⹀⽂⩄㕆", num), A_1.BarColor);
			A_0.WriteEndElement();
			return;
		}
	}

	// Token: 0x0600454B RID: 17739 RVA: 0x002A0C9C File Offset: 0x0029FC9C
	private void ᜀ(XmlWriter A_0, IConditionValue A_1)
	{
		int num = 12;
		if (A_0 == null)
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
				throw new ArgumentNullException(RecordTableEnumerator.b("㕁㙃⽅㱇⽉㹋", num));
			}
		}
		A_0.WriteStartElement(RecordTableEnumerator.b("⅁≃ぅ❇", num));
		int type = (int)A_1.Type;
		string text = spr\u21EF.ᜤ[type];
		A_0.WriteAttributeString(RecordTableEnumerator.b("㙁㵃㙅ⵇ", num), text);
		A_0.WriteAttributeString(RecordTableEnumerator.b("㑁╃⩅", num), A_1.Value);
		A_0.WriteEndElement();
	}

	// Token: 0x0600454C RID: 17740 RVA: 0x002A0D54 File Offset: 0x0029FD54
	private string ᜀ(ComparisonOperatorType A_0)
	{
		int num = 1;
		for (;;)
		{
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00A2;
				case 1:
					switch (A_0)
					{
					case ComparisonOperatorType.None:
						goto IL_005B;
					case ComparisonOperatorType.Between:
						goto IL_0079;
					case ComparisonOperatorType.NotBetween:
						goto IL_0088;
					case ComparisonOperatorType.Equal:
						goto IL_00F5;
					case ComparisonOperatorType.NotEqual:
						goto IL_00B3;
					case ComparisonOperatorType.Greater:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_00E0;
						}
						break;
					case ComparisonOperatorType.Less:
						goto IL_006A;
					case ComparisonOperatorType.GreaterOrEqual:
						goto IL_0104;
					case ComparisonOperatorType.LessOrEqual:
						goto IL_00A4;
					}
					num2 = 2;
					continue;
				case 2:
					num2 = 0;
					continue;
				}
				break;
			}
		}
		IL_005B:
		return RecordTableEnumerator.b("夶嘸伺縼倾⽀㝂⑄⹆❈㡊", num);
		IL_006A:
		return RecordTableEnumerator.b("嬶尸䠺丼款⥀≂⭄", num);
		IL_0079:
		return RecordTableEnumerator.b("唶尸伺䨼娾⑀ⵂ", num);
		IL_0088:
		return RecordTableEnumerator.b("夶嘸伺缼娾㕀㑂⁄≆❈", num);
		IL_00A2:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("儶倸场䤼娾㍀B⩄⥆ⵈ≊㥌♎㹐㵒", num));
		IL_00A4:
		return RecordTableEnumerator.b("嬶尸䠺丼款⥀≂⭄ࡆ㭈\u0e4a㱌㩎ぐ㽒", num);
		IL_00B3:
		return RecordTableEnumerator.b("夶嘸伺砼举㑀≂⥄", num);
		IL_00E0:
		if (false)
		{
		}
		return RecordTableEnumerator.b("倶䬸帺尼䬾⑀ㅂᅄ⽆⡈╊", num);
		IL_00F5:
		return RecordTableEnumerator.b("制䠸为尼匾", num);
		IL_0104:
		return RecordTableEnumerator.b("倶䬸帺尼䬾⑀ㅂᅄ⽆⡈╊Ɍ㵎ᑐ≒\u2054㙖㕘", num);
	}

	// Token: 0x0600454D RID: 17741 RVA: 0x002A0E94 File Offset: 0x0029FE94
	private string ᜀ(ConditionalFormatType A_0)
	{
		int num = 15;
		for (;;)
		{
			IL_0039:
			int num2 = 0;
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
						switch (A_0)
						{
						case ConditionalFormatType.CellValue:
							goto IL_00B5;
						case ConditionalFormatType.Formula:
							goto IL_0078;
						case ConditionalFormatType.DataBar:
							goto IL_00C4;
						case ConditionalFormatType.IconSet:
							goto IL_0069;
						case ConditionalFormatType.ColorScale:
							goto IL_009C;
						}
						goto IL_005F;
					case 1:
						goto IL_0092;
					case 2:
						num2 = 1;
						continue;
					}
					goto IL_0039;
				}
				IL_005F:
				num2 = 2;
			}
		}
		IL_0069:
		return RecordTableEnumerator.b("ⱄ⑆♈╊Ṍ⩎═", num);
		IL_0078:
		return RecordTableEnumerator.b("⁄㽆㥈㥊⡌㱎≐㩒㩔㥖", num);
		IL_0092:
		if (true)
		{
		}
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ㅄ㹆㥈⹊\u0e4c\u094e", num));
		IL_009C:
		return RecordTableEnumerator.b("♄⡆╈⑊㽌ᱎ㉐㉒㥔㉖", num);
		IL_00B5:
		return RecordTableEnumerator.b("♄≆╈❊ь㱎", num);
		IL_00C4:
		return RecordTableEnumerator.b("⅄♆㵈⩊ཌ⹎⍐", num);
	}

	// Token: 0x0600454E RID: 17742 RVA: 0x002A0F88 File Offset: 0x0029FF88
	public Stream ᜀ(ref Stream A_0, XlsWorksheetConditionalFormats A_1, ref int A_2)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			XmlWriter xmlWriter;
			XmlWriter xmlWriter2;
			MemoryStream memoryStream;
			Stream stream;
			for (;;)
			{
				int num3;
				int count;
				int num4;
				int num5;
				switch (num2)
				{
				case 0:
				{
					if (num3 >= count)
					{
						num2 = 2;
						continue;
					}
					XlsConditionalFormats xlsConditionalFormats = A_1[num3];
					this.ᜀ(xmlWriter, xmlWriter2, xlsConditionalFormats, ref A_2, ref num4);
					num3++;
					if (true)
					{
					}
					num2 = 9;
					continue;
				}
				case 1:
					A_2 = num5;
					num4 = num5 + 1;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B6;
					default:
						if (false)
						{
						}
						num2 = 5;
						continue;
					}
					break;
				case 2:
					goto IL_00F4;
				case 4:
					goto IL_0061;
				case 5:
					goto IL_0066;
				case 6:
					goto IL_00C8;
				case 7:
					if (num5 != -2147483648)
					{
						num2 = 1;
						continue;
					}
					goto IL_0066;
				case 8:
					goto IL_00B6;
				case 9:
					goto IL_00CD;
				case 10:
					goto IL_00CD;
				}
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				count = A_1.Count;
				num2 = 8;
				continue;
				IL_0066:
				num3 = 0;
				num2 = 10;
				continue;
				IL_00B6:
				if (count == 0)
				{
					num2 = 6;
					continue;
				}
				num5 = this.ᡇ.DataHolder.ᜏ();
				memoryStream = new MemoryStream();
				StreamWriter streamWriter = new StreamWriter(memoryStream);
				xmlWriter2 = UtilityMethods.ᜀ(streamWriter);
				stream = new MemoryStream();
				StreamWriter streamWriter2 = new StreamWriter(stream);
				xmlWriter = UtilityMethods.ᜀ(streamWriter2);
				xmlWriter2.WriteStartElement(RecordTableEnumerator.b("㭈⑊≌㭎", num), RecordTableEnumerator.b("ⅈ㽊㥌㽎歐籒穔\u2456㩘㍚㡜㉞`\u1062䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280궂\uea84\uf586\uee88ꒊﺌﾎ\ue390\uf692\uf494\uf396\uea98\uf39a\uf89c爵햠캢즤袦鮨鮪鶬馮麰\udeb2풴\udeb6ힸ", num));
				xmlWriter2.WriteStartElement(RecordTableEnumerator.b("ⵈ㍊⭌㱎", num));
				spr\u1B7A.ᜀ(xmlWriter2, A_0, RecordTableEnumerator.b("ⵈ㍊⭌㱎", num));
				xmlWriter.WriteStartElement(RecordTableEnumerator.b("㭈⑊≌㭎", num), RecordTableEnumerator.b("ⅈ㽊㥌㽎歐籒穔\u2456㩘㍚㡜㉞`\u1062䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280궂\uea84\uf586\uee88ꒊﺌﾎ\ue390\uf692\uf494\uf396\uea98\uf39a\uf89c爵햠캢즤袦鮨鮪鶬馮麰\udeb2풴\udeb6ힸ", num));
				num4 = 1;
				num2 = 7;
				continue;
				IL_00CD:
				num2 = 0;
			}
			IL_0061:
			throw new ArgumentNullException(RecordTableEnumerator.b("⩈⑊⍌⭎㡐❒㱔㡖㝘㩚ㅜᥞ\u0e60ᅢࡤ٦ᵨᡪ", num));
			IL_00C8:
			return null;
			IL_00F4:
			xmlWriter.WriteEndElement();
			xmlWriter.Flush();
			xmlWriter2.WriteEndElement();
			xmlWriter2.WriteEndElement();
			xmlWriter2.Flush();
			A_0 = memoryStream;
			return stream;
		}
		}
	}

	// Token: 0x0600454F RID: 17743 RVA: 0x002A11E0 File Offset: 0x002A01E0
	private void ᜃ(XmlWriter A_0, sprᲖ A_1)
	{
		int num = 8;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				goto IL_0085;
			case 1:
				goto IL_0046;
			case 2:
				if (true)
				{
				}
				break;
			case 3:
				goto IL_006F;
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
		throw new ArgumentNullException(RecordTableEnumerator.b("䤽㈿⭁ぃ⍅㩇", num));
		IL_006F:
		throw new ArgumentNullException(RecordTableEnumerator.b("崽⼿ⱁ⁃⽅㱇⍉⍋⁍", num));
		IL_0085:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_006F;
		default:
			if (false)
			{
			}
			A_0.WriteStartElement(RecordTableEnumerator.b("娽㠿⑁", num));
			this.ᜀ(A_0, A_1);
			this.ᜁ(A_0, A_1);
			this.ᜂ(A_0, A_1);
			A_0.WriteEndElement();
			return;
		}
	}

	// Token: 0x06004550 RID: 17744 RVA: 0x002A12C0 File Offset: 0x002A02C0
	private void ᜂ(XmlWriter A_0, sprᲖ A_1)
	{
		int num = 1;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_009F;
			case 1:
				return;
			case 2:
				if (true)
				{
				}
				if (!A_1.IsBorderFormatPresent)
				{
					num2 = 1;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00B7;
				}
				break;
			case 3:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 2;
				continue;
			case 5:
				goto IL_003C;
			}
			IL_0031:
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			num2 = 3;
			continue;
			goto IL_0031;
		}
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䀶䬸刺䤼娾㍀", num));
		IL_009F:
		throw new ArgumentNullException(RecordTableEnumerator.b("吶嘸唺夼嘾㕀⩂⩄⥆", num));
		IL_00B7:
		if (false)
		{
		}
		A_0.WriteStartElement(RecordTableEnumerator.b("唶嘸䤺夼娾㍀", num));
		this.ᜀ(A_0, BorderIndex2007.left, A_1.LeftBorderStyle, A_1.ᜈ());
		this.ᜀ(A_0, BorderIndex2007.right, A_1.RightBorderStyle, A_1.ᜉ());
		this.ᜀ(A_0, BorderIndex2007.top, A_1.TopBorderStyle, A_1.ᜆ());
		this.ᜀ(A_0, BorderIndex2007.bottom, A_1.BottomBorderStyle, A_1.ᜇ());
		A_0.WriteEndElement();
	}

	// Token: 0x06004551 RID: 17745 RVA: 0x002A1400 File Offset: 0x002A0400
	private void ᜀ(XmlWriter A_0, BorderIndex2007 A_1, LineStyleType A_2, OColor A_3)
	{
		int num = 0;
		if (true)
		{
		}
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_005C;
			case 1:
				if (A_2 != LineStyleType.None)
				{
					num2 = 3;
					continue;
				}
				return;
			case 2:
				return;
			case 3:
			{
				A_0.WriteStartElement(A_1.ToString());
				string text = A_2.ToString();
				text = spr\u1B7A.ᜄ(text);
				A_0.WriteAttributeString(RecordTableEnumerator.b("䔵䰷䌹倻嬽", num), text);
				this.ᜀ(A_0, RecordTableEnumerator.b("唵圷嘹医䰽", num), A_3);
				A_0.WriteEndElement();
				num2 = 2;
				continue;
			}
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005C;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 0;
			}
			else
			{
				num2 = 1;
			}
		}
		IL_005C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䄵䨷匹䠻嬽㈿", num));
	}

	// Token: 0x06004552 RID: 17746 RVA: 0x002A1510 File Offset: 0x002A0510
	private void ᜁ(XmlWriter A_0, sprᲖ A_1)
	{
		int num = 5;
		int num2 = 13;
		OColor ocolor2;
		for (;;)
		{
			OColor ocolor;
			switch (num2)
			{
			case 0:
				return;
			case 1:
				if (ocolor.Value != 65)
				{
					num2 = 11;
					continue;
				}
				goto IL_01ED;
			case 2:
				goto IL_0112;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0064;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			case 4:
				A_0.WriteAttributeString(RecordTableEnumerator.b("䬺尼䬾㕀♂㝄⥆ᵈ㉊㵌⩎", num), this.ᜀ(A_1.FillPattern));
				num2 = 6;
				continue;
			case 5:
				if (A_1.FillPattern != ExcelPatternType.None)
				{
					num2 = 4;
					continue;
				}
				goto IL_0064;
			case 6:
				goto IL_0064;
			case 7:
				if (true)
				{
				}
				if (!A_1.IsPatternFormatPresent)
				{
					num2 = 0;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("崺吼匾ⵀ", num));
				A_0.WriteStartElement(RecordTableEnumerator.b("䬺尼䬾㕀♂㝄⥆\u0f48≊⅌⍎", num));
				num2 = 5;
				continue;
			case 8:
				goto IL_01A1;
			case 9:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 7;
				continue;
			case 10:
				if (ocolor.ColorType == ColorType.Known)
				{
					num2 = 3;
					continue;
				}
				goto IL_0180;
			case 11:
				goto IL_0180;
			case 12:
				goto IL_005F;
			}
			if (A_0 == null)
			{
				num2 = 12;
				continue;
			}
			num2 = 9;
			continue;
			IL_0064:
			ocolor = A_1.ᜄ();
			ocolor2 = A_1.ᜅ();
			num2 = 10;
			continue;
			IL_0180:
			this.ᜀ(A_0, RecordTableEnumerator.b("崺娼簾⹀⽂⩄㕆", num), ocolor);
			num2 = 8;
		}
		IL_005F:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰺似嘾㕀♂㝄", num));
		IL_0112:
		throw new ArgumentNullException(RecordTableEnumerator.b("堺刼儾╀⩂ㅄ⹆♈╊", num));
		IL_01A1:
		IL_01ED:
		this.ᜀ(A_0, RecordTableEnumerator.b("夺娼簾⹀⽂⩄㕆", num), ocolor2);
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x06004553 RID: 17747 RVA: 0x002A172C File Offset: 0x002A072C
	private void ᜀ(XmlWriter A_0, sprᲖ A_1)
	{
		int num = 13;
		int num2 = 5;
		for (;;)
		{
			FontUnderlineType fontUnderlineType;
			switch (num2)
			{
			case 0:
				if (A_1.IsBold)
				{
					num2 = 2;
					continue;
				}
				goto IL_018F;
			case 1:
				A_0.WriteStartElement(RecordTableEnumerator.b("㙂", num));
				num2 = 21;
				continue;
			case 2:
				A_0.WriteElementString(RecordTableEnumerator.b("⅂", num), string.Empty);
				num2 = 9;
				continue;
			case 3:
				if (fontUnderlineType != FontUnderlineType.None)
				{
					num2 = 1;
					continue;
				}
				goto IL_01B6;
			case 4:
				goto IL_0087;
			case 6:
				A_0.WriteElementString(RecordTableEnumerator.b("あㅄ㕆⁈⁊⡌", num), string.Empty);
				num2 = 15;
				continue;
			case 7:
				if (!A_1.IsFontFormatPresent)
				{
					num2 = 10;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("╂⩄⥆㵈", num));
				num2 = 0;
				continue;
			case 8:
				this.ᜀ(A_0, RecordTableEnumerator.b("⁂⩄⭆♈㥊", num), A_1.ᜊ());
				num2 = 13;
				continue;
			case 9:
				goto IL_018F;
			case 10:
				return;
			case 11:
				goto IL_0130;
			case 12:
				fontUnderlineType = FontUnderlineType.Single;
				num2 = 11;
				continue;
			case 13:
				goto IL_0207;
			case 14:
				goto IL_01B6;
			case 15:
				goto IL_016B;
			case 16:
				if (A_1 == null)
				{
					num2 = 19;
					continue;
				}
				num2 = 7;
				continue;
			case 17:
				goto IL_009E;
			case 18:
				if (A_1.IsItalic)
				{
					num2 = 20;
					continue;
				}
				goto IL_009E;
			case 19:
				goto IL_012B;
			case 20:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0087;
				default:
					if (false)
					{
					}
					A_0.WriteElementString(RecordTableEnumerator.b("⩂", num), string.Empty);
					num2 = 17;
					continue;
				}
				break;
			case 21:
				if (!Enum.IsDefined(typeof(FontUnderlineType), fontUnderlineType))
				{
					num2 = 12;
					continue;
				}
				goto IL_0130;
			case 22:
				if (true)
				{
				}
				if (A_1.IsStrikeThrough)
				{
					num2 = 6;
					continue;
				}
				goto IL_016B;
			case 23:
				if (A_1.FontKnownColor != (ExcelColors)(-1))
				{
					num2 = 8;
					continue;
				}
				goto IL_032C;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 16;
			continue;
			IL_009E:
			fontUnderlineType = A_1.Underline;
			num2 = 3;
			continue;
			IL_0130:
			string text = fontUnderlineType.ToString();
			text = spr\u1B7A.ᜄ(text);
			A_0.WriteAttributeString(RecordTableEnumerator.b("㕂⑄⭆", num), text);
			A_0.WriteEndElement();
			num2 = 14;
			continue;
			IL_016B:
			num2 = 23;
			continue;
			IL_018F:
			num2 = 18;
			continue;
			IL_01B6:
			num2 = 22;
		}
		IL_0087:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑂㝄⹆㵈⹊㽌", num));
		IL_012B:
		throw new ArgumentNullException(RecordTableEnumerator.b("⁂⩄⥆ⵈ≊㥌♎㹐㵒", num));
		IL_0207:
		IL_032C:
		A_0.WriteEndElement();
	}

	// Token: 0x06004554 RID: 17748 RVA: 0x002A1A6C File Offset: 0x002A0A6C
	private void ᜃ(XmlWriter A_0, XlsWorksheet A_1)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 8;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0166;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0020;
					}
					goto Block_3;
				case 2:
					return;
				case 3:
					goto IL_0068;
				case 4:
				{
					XlsHyperLinksCollection xlsHyperLinksCollection;
					if (xlsHyperLinksCollection == null)
					{
						num2 = 2;
						continue;
					}
					RelationsCollection relationsCollection = A_1.DataHolder.ᜇ();
					int count = xlsHyperLinksCollection.Count;
					num2 = 10;
					continue;
				}
				case 5:
					goto IL_010A;
				case 6:
				{
					if (A_1 == null)
					{
						num2 = 5;
						continue;
					}
					XlsHyperLinksCollection xlsHyperLinksCollection = A_1.InnerHyperLinksOrNull;
					num2 = 4;
					continue;
				}
				case 7:
				{
					int count;
					int num3;
					if (num3 >= count)
					{
						num2 = 0;
						continue;
					}
					XlsHyperLinksCollection xlsHyperLinksCollection;
					RelationsCollection relationsCollection;
					this.ᜀ(A_0, (XlsHyperLink)xlsHyperLinksCollection[num3], relationsCollection);
					num3++;
					num2 = 9;
					continue;
				}
				case 9:
					goto IL_014A;
				case 10:
				{
					int count;
					if (count == 0)
					{
						num2 = 1;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("嘽㤿㉁⅃㑅⑇⍉≋╍⍏", num));
					int num3 = 0;
					num2 = 11;
					continue;
				}
				case 11:
					goto IL_014A;
				}
				IL_0059:
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 6;
				continue;
				IL_0020:
				goto IL_0059;
				IL_014A:
				num2 = 7;
			}
			IL_0068:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䤽㈿⭁ぃ⍅㩇", num));
			Block_3:
			if (false)
			{
			}
			return;
			IL_010A:
			throw new ArgumentNullException(RecordTableEnumerator.b("䴽⠿❁⅃㉅", num));
			IL_0166:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06004555 RID: 17749 RVA: 0x002A1C24 File Offset: 0x002A0C24
	private void ᜀ(XmlWriter A_0, XlsHyperLink A_1, RelationsCollection A_2)
	{
		int num = 10;
		int num2 = 16;
		for (;;)
		{
			string text;
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				if (A_1 == null)
				{
					num2 = 17;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("⠿㭁㑃⍅㩇♉╋⁍㭏", num));
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("㈿❁≃", num), (A_1.Range as XlsRange).RangeAddressLocal, string.Empty);
				num2 = 18;
				continue;
			case 1:
				if (!text.Contains(RecordTableEnumerator.b("稿ṁ", num)))
				{
					num2 = 11;
					continue;
				}
				goto IL_0291;
			case 2:
				goto IL_01FC;
			case 3:
				num2 = 5;
				continue;
			case 4:
				if (A_1.Address != RecordTableEnumerator.b("䀿", num))
				{
					num2 = 9;
					continue;
				}
				goto IL_0337;
			case 5:
				if (!text.StartsWith(RecordTableEnumerator.b("渿汁", num)))
				{
					num2 = 13;
					continue;
				}
				goto IL_0080;
			case 6:
				if (text == null)
				{
					goto IL_0337;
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
					num2 = 19;
					continue;
				}
				break;
			case 7:
				goto IL_007B;
			case 8:
				if (A_1.Type == HyperLinkType.File)
				{
					num2 = 3;
					continue;
				}
				goto IL_0080;
			case 9:
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("ⰿⵁ❃❅㱇⍉⍋⁍", num), A_1.Address, string.Empty);
				num2 = 14;
				continue;
			case 10:
				if (A_1.Type == HyperLinkType.Unc)
				{
					num2 = 12;
					continue;
				}
				goto IL_00E7;
			case 11:
				goto IL_0080;
			case 12:
				goto IL_0291;
			case 13:
				num2 = 1;
				continue;
			case 14:
				goto IL_022B;
			case 15:
				num2 = 4;
				continue;
			case 17:
				goto IL_0157;
			case 18:
			{
				if (A_1.Type == HyperLinkType.Workbook)
				{
					num2 = 15;
					continue;
				}
				string text2 = A_2.GenerateRelationId();
				text = A_1.Address;
				num2 = 8;
				continue;
			}
			case 19:
			{
				sprᦨ sprᦨ = new sprᦨ(text, RecordTableEnumerator.b("⠿㙁ぃ㙅片敉捋㵍㍏㩑ㅓ㭕㥗⥙牛ㅝ\u105fݡ\u0a63ṥէ٩੫ŭɯάᕳɵ୷呹፻౽\ue77f궁\ueb83\ue085\uee87\ue389\uef8b\ueb8d풏\ufd91\uf793\ue395\uf597ﾙ\uf29b\uea9d辟邡钣隥麧薩\udeab쮭\udcaf펱삳\udfb5ힷ풹쾻횽\ua9bf닁럃\ue9c5ꃇ돉볋ꯍꋏ뻑뷓룕돗", num), true);
				A_2.ᜀ(sprᦨ);
				string text2;
				A_0.WriteAttributeString(RecordTableEnumerator.b("㈿", num), RecordTableEnumerator.b("⤿♁", num), null, text2);
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("ⰿⵁ❃❅㱇⍉⍋⁍", num), A_1.SubAddress, string.Empty);
				num2 = 2;
				continue;
			}
			case 20:
				goto IL_00E7;
			}
			if (A_0 == null)
			{
				num2 = 7;
				continue;
			}
			num2 = 0;
			continue;
			IL_0080:
			num2 = 10;
			continue;
			IL_00E7:
			text = this.ᜀ(text);
			num2 = 6;
			continue;
			IL_0291:
			text = RecordTableEnumerator.b("☿⭁⡃⍅片敉捋慍", num) + text;
			num2 = 20;
		}
		IL_007B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㜿ぁⵃ㉅ⵇ㡉", num));
		IL_0157:
		throw new ArgumentNullException(RecordTableEnumerator.b("⠿㭁㑃⍅㩇♉╋⁍㭏", num));
		IL_01FC:
		IL_022B:
		IL_0337:
		spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("㐿ⵁ⭃⩅㱇⍉㱋", num), A_1.ScreenTip, null);
		spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("\u243f⭁㝃㙅⑇⭉㕋", num), A_1.TextToDisplay, string.Empty);
		A_0.WriteEndElement();
	}

	// Token: 0x06004556 RID: 17750 RVA: 0x002A1FA8 File Offset: 0x002A0FA8
	internal static void ᜄ(XmlWriter A_0, IPageSetupBase A_1, spr\u171C A_2)
	{
		int num = 12;
		int num2 = 2;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				goto IL_008B;
			case 1:
				if (A_1 == null)
				{
					goto IL_0083;
				}
				goto IL_00A1;
			case 3:
				goto IL_0062;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0083:
				num2 = 0;
				break;
			default:
				if (false)
				{
				}
				if (A_0 == null)
				{
					num2 = 3;
				}
				else
				{
					num2 = 1;
				}
				break;
			}
		}
		IL_0062:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕁㙃⽅㱇⽉㹋", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㉁╃ⅅⵇ᥉⥋㩍╏≑", num));
		IL_00A1:
		spr\u1B7A.ᜃ(A_0, A_1, A_2);
		spr\u1B7A.ᜂ(A_0, A_1, A_2);
		spr\u1B7A.ᜁ(A_0, A_1, A_2);
		spr\u1B7A.ᜀ(A_0, A_1, A_2);
	}

	// Token: 0x06004557 RID: 17751 RVA: 0x002A2078 File Offset: 0x002A1078
	internal static void ᜃ(XmlWriter A_0, IPageSetupBase A_1, spr\u171C A_2)
	{
		int num = 2;
		int num2 = 15;
		for (;;)
		{
			bool flag;
			bool flag2;
			bool flag3;
			bool flag4;
			switch (num2)
			{
			case 0:
				flag = false;
				goto IL_008B;
			case 1:
				if (!flag2)
				{
					num2 = 17;
					continue;
				}
				goto IL_0206;
			case 2:
				num2 = 9;
				continue;
			case 3:
				return;
			case 4:
			{
				IPageSetup pageSetup;
				flag3 = pageSetup.IsPrintHeadings;
				goto IL_013F;
			}
			case 5:
				if (A_1.CenterVertically)
				{
					num2 = 14;
					continue;
				}
				return;
			case 6:
				goto IL_01BE;
			case 7:
				num2 = 10;
				continue;
			case 8:
				flag3 = false;
				goto IL_013F;
			case 9:
				if (!A_1.CenterHorizontally)
				{
					num2 = 20;
					continue;
				}
				goto IL_0206;
			case 10:
			{
				IPageSetup pageSetup;
				flag = pageSetup.IsPrintGridlines;
				goto IL_008B;
			}
			case 11:
			{
				IPageSetup pageSetup;
				if (pageSetup != null)
				{
					num2 = 13;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01D4;
				default:
					if (false)
					{
					}
					num2 = 8;
					continue;
				}
				break;
			}
			case 12:
			{
				if (A_1 == null)
				{
					num2 = 6;
					continue;
				}
				IPageSetup pageSetup = A_1 as IPageSetup;
				num2 = 18;
				continue;
			}
			case 13:
				num2 = 4;
				continue;
			case 14:
				goto IL_0206;
			case 16:
				if (!flag4)
				{
					num2 = 2;
					continue;
				}
				goto IL_0206;
			case 17:
				num2 = 16;
				continue;
			case 18:
			{
				IPageSetup pageSetup;
				if (pageSetup != null)
				{
					num2 = 7;
					continue;
				}
				num2 = 0;
				continue;
			}
			case 19:
				goto IL_007B;
			case 20:
				num2 = 5;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 19;
				continue;
			}
			num2 = 12;
			continue;
			IL_008B:
			flag2 = flag;
			num2 = 11;
			continue;
			IL_013F:
			flag4 = flag3;
			if (true)
			{
			}
			num2 = 1;
			continue;
			IL_0206:
			A_0.WriteStartElement(RecordTableEnumerator.b("䠷䠹唻倽㐿\u0d41㑃㉅ⅇ╉≋㵍", num), A_2.ᜇ());
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("強䠹唻娽\u0c3f⭁⩃⍅㭇", num), flag2, false);
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("倷弹崻娽⤿ⱁ⍃㕅", num), flag4, false);
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("倷唹主圽㨿ⵁ⩃㉅⥇♉ཋ⭍㹏♑ㅓ\u2455㵗㹙", num), A_1.CenterHorizontally, false);
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("丷弹主䨽⤿⅁╃⩅\u0b47⽉≋㩍㕏⁑ㅓ㉕", num), A_1.CenterVertically, false);
			A_0.WriteEndElement();
			num2 = 3;
		}
		IL_007B:
		throw new ArgumentNullException(RecordTableEnumerator.b("伷䠹唻䨽┿ぁ", num));
		IL_01BE:
		IL_01D4:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠷嬹嬻嬽ጿ❁ぃ㍅㡇", num));
	}

	// Token: 0x06004558 RID: 17752 RVA: 0x002A231C File Offset: 0x002A131C
	internal static void ᜂ(XmlWriter A_0, IPageSetupBase A_1, spr\u171C A_2)
	{
		int num = 17;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (true)
			{
			}
			if (false)
			{
			}
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_006A;
				case 1:
					if (A_2 == null)
					{
						num2 = 4;
						continue;
					}
					goto IL_00D8;
				case 3:
					if (A_1 == null)
					{
						num2 = 5;
						continue;
					}
					num2 = 1;
					continue;
				case 4:
					goto IL_007F;
				case 5:
					goto IL_00D6;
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
			IL_007F:
			throw new ArgumentNullException(RecordTableEnumerator.b("⑆♈╊㹌㭎ぐ㵒⅔\u2456", num));
			IL_00D6:
			throw new ArgumentNullException(RecordTableEnumerator.b("㝆⡈ⱊ⡌ᱎ㑐❒\u2054❖", num));
			IL_00D8:
			A_0.WriteStartElement(A_2.ᜀ(), A_2.ᜇ());
			spr\u1B7A.ᜀ(A_0, A_2.ᜁ(), A_1.LeftMargin, double.MinValue);
			spr\u1B7A.ᜀ(A_0, A_2.ᜂ(), A_1.RightMargin, double.MinValue);
			spr\u1B7A.ᜀ(A_0, A_2.ᜃ(), A_1.TopMargin, double.MinValue);
			spr\u1B7A.ᜀ(A_0, A_2.ᜄ(), A_1.BottomMargin, double.MinValue);
			spr\u1B7A.ᜀ(A_0, A_2.ᜅ(), A_1.HeaderMarginInch, double.MinValue);
			spr\u1B7A.ᜀ(A_0, A_2.ᜆ(), A_1.FooterMarginInch, double.MinValue);
			A_0.WriteEndElement();
			return;
		}
		}
		IL_006A:
		throw new ArgumentNullException(RecordTableEnumerator.b("う㭈≊㥌⩎⍐", num));
	}

	// Token: 0x06004559 RID: 17753 RVA: 0x002A24BC File Offset: 0x002A14BC
	internal static void ᜁ(XmlWriter A_0, IPageSetupBase A_1, spr\u171C A_2)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2 = 9;
			for (;;)
			{
				XlsPageSetupBase xlsPageSetupBase;
				switch (num2)
				{
				case 0:
					goto IL_0307;
				case 1:
					if (true)
					{
					}
					if (A_1 == null)
					{
						num2 = 7;
						continue;
					}
					num2 = 4;
					continue;
				case 2:
				{
					XlsPageSetup xlsPageSetup;
					if (xlsPageSetup != null)
					{
						goto IL_03C9;
					}
					goto IL_0175;
				}
				case 3:
				{
					string relationId;
					A_0.WriteAttributeString(RecordTableEnumerator.b("唻娽", num), relationId);
					num2 = 0;
					continue;
				}
				case 4:
				{
					if ((A_1 as XlsPageSetupBase).IsSettingsNotValid)
					{
						num2 = 5;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("䰻弽✿❁ᝃ⍅㱇㽉㱋", num), A_2.ᜇ());
					spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("䰻弽〿❁㙃ᕅⅇぉ⥋", num), (int)A_1.PaperSize, 1);
					spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("伻崽ℿ⹁⅃", num), A_1.Zoom, 100);
					spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("娻圽㈿ㅁぃᙅ⥇ⵉ⥋M╏㽑㙓㍕⩗", num), A_1.FirstPageNumber, 1);
					XlsPageSetup xlsPageSetup = A_1 as XlsPageSetup;
					num2 = 2;
					continue;
				}
				case 5:
					return;
				case 6:
				{
					XlsPageSetup xlsPageSetup;
					if (xlsPageSetup != null)
					{
						num2 = 8;
						continue;
					}
					goto IL_0411;
				}
				case 7:
					goto IL_0173;
				case 8:
				{
					XlsPageSetup xlsPageSetup;
					string relationId = xlsPageSetup.RelationId;
					num2 = 16;
					continue;
				}
				case 10:
				{
					XlsPageSetup xlsPageSetup;
					spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("娻圽㐿ᙁ⭃ᅅⅇ⹉㡋♍", num), xlsPageSetup.FitToPagesWide, 1);
					spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("娻圽㐿ᙁ⭃ๅⵇ⍉⭋♍\u244f", num), xlsPageSetup.FitToPagesTall, 1);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_03C9;
					default:
						if (false)
						{
						}
						num2 = 14;
						continue;
					}
					break;
				}
				case 11:
					goto IL_0321;
				case 12:
					goto IL_007C;
				case 13:
					if (!xlsPageSetupBase.IsSettingsNotValid)
					{
						num2 = 15;
						continue;
					}
					goto IL_0321;
				case 14:
					goto IL_0175;
				case 15:
					spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("弻儽〿⭁⅃㕅", num), A_1.Copies, 1);
					num2 = 11;
					continue;
				case 16:
				{
					string relationId;
					if (relationId != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_0411;
				}
				}
				if (A_0 == null)
				{
					num2 = 12;
					continue;
				}
				num2 = 1;
				continue;
				IL_0175:
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("䰻弽✿❁\u0b43㑅ⱇ⽉㹋", num), A_1.Order.ToString(), OrderType.DownThenOver.ToString());
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("医䰽⤿❁⩃㉅⥇㹉╋⅍㹏", num), A_1.Orientation, (PageOrientationType)0);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("帻刽ℿ⅁⽃\u0745♇⹉ᭋ♍㥏♑ㅓ", num), A_1.BlackAndWhite, false);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("堻䰽ℿ⑁ぃ", num), A_1.Draft, false);
				string text = spr\u1B7A.ᜀ(A_1.PrintComments);
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("弻嬽ⰿ⹁\u0743⥅╇❉⥋⁍\u244f⅑", num), text, RecordTableEnumerator.b("刻儽⸿❁", num));
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("䤻䴽┿сⵃ㑅㭇㹉\u1c4b⽍㝏㝑ᩓ⍕㕗㡙㥛ⱝ", num), !A_1.AutoFirstPageNumber, false);
				string text2 = spr\u1B7A.ᜀ(A_1.PrintErrors);
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("夻䰽㈿ⵁ㙃㕅", num), text2, RecordTableEnumerator.b("堻圽㌿㉁⡃❅ㅇ⽉⡋", num));
				xlsPageSetupBase = (XlsPageSetupBase)A_1;
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("吻儽㈿⭁㹃⥅♇㹉ⵋ≍ᑏ≑㵓", num), xlsPageSetupBase.HResolution, 600);
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("䨻嬽㈿㙁ⵃ╅⥇♉ࡋ㹍㥏", num), xlsPageSetupBase.VResolution, 600);
				num2 = 13;
				continue;
				IL_0321:
				num2 = 6;
				continue;
				IL_03C9:
				num2 = 10;
			}
			IL_007C:
			throw new ArgumentNullException(RecordTableEnumerator.b("䬻䰽⤿㙁⅃㑅", num));
			IL_0173:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰻弽✿❁ᝃ⍅㱇㽉㱋", num));
			IL_0307:
			IL_0411:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x0600455A RID: 17754 RVA: 0x002A28E0 File Offset: 0x002A18E0
	internal static void ᜀ(XmlWriter A_0, IPageSetupBase A_1, spr\u171C A_2)
	{
		int num = 6;
		int num2 = 7;
		for (;;)
		{
			string fullHeaderString;
			string fullFooterString;
			switch (num2)
			{
			case 0:
				if (fullHeaderString != null)
				{
					num2 = 6;
					continue;
				}
				goto IL_0083;
			case 1:
				goto IL_00E5;
			case 2:
				return;
			case 3:
				num2 = 10;
				continue;
			case 4:
				goto IL_0083;
			case 5:
				if (fullHeaderString.Length <= 0)
				{
					num2 = 4;
					continue;
				}
				goto IL_00E5;
			case 6:
				num2 = 5;
				continue;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				if (false)
				{
				}
				break;
			case 8:
				if (fullFooterString != null)
				{
					num2 = 3;
					continue;
				}
				return;
			case 9:
				goto IL_007E;
			case 10:
				if (fullFooterString.Length > 0)
				{
					num2 = 1;
					continue;
				}
				return;
			case 11:
			{
				if (A_1 == null)
				{
					num2 = 12;
					continue;
				}
				XlsPageSetupBase xlsPageSetupBase = (XlsPageSetupBase)A_1;
				fullHeaderString = xlsPageSetupBase.FullHeaderString;
				fullFooterString = xlsPageSetupBase.FullFooterString;
				num2 = 0;
				continue;
			}
			case 12:
				goto IL_00E0;
			}
			if (A_0 == null)
			{
				num2 = 9;
				continue;
			}
			num2 = 11;
			continue;
			IL_0083:
			if (true)
			{
			}
			num2 = 8;
			continue;
			IL_00E5:
			A_0.WriteStartElement(RecordTableEnumerator.b("吻嬽ℿ♁⅃㑅\u0e47╉⍋㩍㕏⁑", num), A_2.ᜇ());
			A_0.WriteElementString(RecordTableEnumerator.b("医娽\u243f\u0a41⅃❅ⱇ⽉㹋", num), A_2.ᜇ(), fullHeaderString);
			A_0.WriteElementString(RecordTableEnumerator.b("医娽\u243fс⭃⥅㱇⽉㹋", num), A_2.ᜇ(), fullFooterString);
			A_0.WriteEndElement();
			num2 = 2;
		}
		IL_007E:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬻䰽⤿㙁⅃㑅", num));
		IL_00E0:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰻弽✿❁ᝃ⍅㱇㽉㱋", num));
	}

	// Token: 0x0600455B RID: 17755 RVA: 0x002A2ABC File Offset: 0x002A1ABC
	private static string ᜀ(PrintCommentType A_0)
	{
		int num = 2;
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
			string text;
			for (;;)
			{
				text = null;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 3;
						continue;
					case 1:
						goto IL_008E;
					case 2:
						switch (A_0)
						{
						case PrintCommentType.InPlace:
							text = RecordTableEnumerator.b("夷䤹砻圽㌿㉁⡃❅ㅇ⽉⡋", num);
							num2 = 5;
							continue;
						case PrintCommentType.NoComments:
							text = RecordTableEnumerator.b("嘷唹刻嬽", num);
							num2 = 4;
							continue;
						case PrintCommentType.SheetEnd:
							text = RecordTableEnumerator.b("夷丹礻倽\u243f", num);
							num2 = 1;
							continue;
						default:
							num2 = 0;
							continue;
						}
						break;
					case 3:
						goto IL_00B1;
					case 4:
						goto IL_00A7;
					case 5:
						goto IL_00E1;
					}
					break;
				}
			}
			IL_008E:
			IL_00A7:
			IL_00E1:
			if (true)
			{
			}
			return text;
		}
		}
		IL_00B1:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䠷䠹唻倽㐿แ⭃╅⥇㹉╋⅍㹏", num));
	}

	// Token: 0x0600455C RID: 17756 RVA: 0x002A2BB8 File Offset: 0x002A1BB8
	private static string ᜀ(PrintErrorsType A_0)
	{
		int num = 19;
		string text;
		for (;;)
		{
			text = null;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch (A_0)
					{
					case PrintErrorsType.Displayed:
						text = RecordTableEnumerator.b("ⵈ≊㹌㽎㵐㉒ⱔ㉖㵘", num);
						num2 = 1;
						continue;
					case PrintErrorsType.Blank:
						text = RecordTableEnumerator.b("⭈❊ⱌⅎ㩐", num);
						num2 = 3;
						continue;
					case PrintErrorsType.Dash:
						text = RecordTableEnumerator.b("ⵈ⩊㹌❎", num);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					case PrintErrorsType.NA:
						text = RecordTableEnumerator.b("\u0748\u0a4a", num);
						num2 = 6;
						continue;
					default:
						num2 = 5;
						continue;
					}
					break;
				case 1:
					goto IL_010E;
				case 2:
					goto IL_00AB;
				case 3:
					goto IL_00F2;
				case 4:
					goto IL_00B8;
				case 5:
					num2 = 4;
					continue;
				case 6:
					goto IL_0070;
				}
				break;
			}
		}
		IL_0070:
		IL_00AB:
		return text;
		IL_00B8:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㥈㥊\u244cⅎ═ὒ㩔㑖㡘⽚㑜ぞའ", num));
		IL_00F2:
		return text;
		IL_010E:
		if (true)
		{
		}
		return text;
	}

	// Token: 0x0600455D RID: 17757 RVA: 0x002A2CE0 File Offset: 0x002A1CE0
	private string ᜀ(string A_0)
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
				return null;
			}
		}
		return A_0.Replace(RecordTableEnumerator.b("楈", num), RecordTableEnumerator.b("汈祊経", num));
	}

	// Token: 0x0600455E RID: 17758 RVA: 0x002A2D50 File Offset: 0x002A1D50
	private void ᜂ(XmlWriter A_0, XlsWorksheet A_1)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 12;
			for (;;)
			{
				IPageSetup pageSetup;
				ExcelColors tabKnownColor;
				string codeName;
				switch (num2)
				{
				case 0:
					goto IL_017D;
				case 1:
					if (pageSetup.IsFitToPage)
					{
						num2 = 6;
						continue;
					}
					goto IL_0370;
				case 2:
					if (!pageSetup.IsSummaryRowBelow)
					{
						num2 = 5;
						continue;
					}
					goto IL_0287;
				case 3:
					if (true)
					{
					}
					if (pageSetup.IsSummaryColumnRight)
					{
						num2 = 19;
						continue;
					}
					goto IL_00FE;
				case 4:
					goto IL_0095;
				case 5:
					goto IL_00FE;
				case 6:
					A_0.WriteStartElement(RecordTableEnumerator.b("㕄♆⹈⹊Ṍ⩎═\u0652╔ݖ⭘", num));
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("⍄⹆㵈Ὂ≌\u1f4eぐ㑒ご", num), pageSetup.IsFitToPage, false);
					A_0.WriteEndElement();
					num2 = 18;
					continue;
				case 7:
					if (tabKnownColor != (ExcelColors)(-1))
					{
						num2 = 20;
						continue;
					}
					goto IL_0095;
				case 8:
					A_0.WriteAttributeString(RecordTableEnumerator.b("♄⡆ⵈ⹊\u034c⹎㱐㙒", num), codeName);
					num2 = 14;
					continue;
				case 9:
					num2 = 13;
					continue;
				case 10:
					if (A_1 == null)
					{
						num2 = 0;
						continue;
					}
					goto IL_0220;
				case 11:
					if (codeName.Length > 0)
					{
						num2 = 8;
						continue;
					}
					goto IL_00C9;
				case 13:
					if (codeName != null)
					{
						num2 = 15;
						continue;
					}
					goto IL_00C9;
				case 14:
					goto IL_00C9;
				case 15:
					num2 = 11;
					continue;
				case 16:
					goto IL_0287;
				case 17:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0220;
					default:
						goto IL_032D;
					}
					break;
				case 18:
					goto IL_01F5;
				case 19:
					num2 = 2;
					continue;
				case 20:
				{
					A_0.WriteStartElement(RecordTableEnumerator.b("ㅄ♆⭈ࡊ≌⍎㹐⅒", num));
					string text = RecordTableEnumerator.b("ⱄ⥆ⵈ⹊㕌⩎㕐", num);
					int num3 = (int)tabKnownColor;
					A_0.WriteAttributeString(text, num3.ToString());
					A_0.WriteEndElement();
					num2 = 4;
					continue;
				}
				case 21:
					if (this.ᡇ.HasMacros)
					{
						num2 = 9;
						continue;
					}
					goto IL_00C9;
				}
				if (A_0 == null)
				{
					num2 = 17;
					continue;
				}
				num2 = 10;
				continue;
				IL_0095:
				pageSetup = A_1.PageSetup;
				num2 = 3;
				continue;
				IL_00C9:
				num2 = 7;
				continue;
				IL_00FE:
				A_0.WriteStartElement(RecordTableEnumerator.b("⩄㉆㵈❊\u244cⅎ㑐\u0352❔", num));
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("㙄㉆⑈♊ⱌ㵎⡐Œ㱔ざㅘ⽚", num), pageSetup.IsSummaryColumnRight, true);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("㙄㉆⑈♊ⱌ㵎⡐ᅒご㭖㙘ⱚ", num), pageSetup.IsSummaryRowBelow, true);
				A_0.WriteEndElement();
				num2 = 16;
				continue;
				IL_0220:
				A_0.WriteStartElement(RecordTableEnumerator.b("㙄⽆ⱈ⹊㥌\u1f4e⍐", num));
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("ㅄ㕆⡈╊㹌♎═㩒㩔㥖᱘ⵚ㱜㍞ᑠɢᅤ\u0e66٨ժ", num), A_1.IsTransitionEvaluation, false);
				tabKnownColor = A_1.TabKnownColor;
				codeName = A_1.CodeName;
				num2 = 21;
				continue;
				IL_0287:
				num2 = 1;
			}
			IL_017D:
			throw new ArgumentNullException(RecordTableEnumerator.b("㙄⽆ⱈ⹊㥌", num));
			IL_01F5:
			goto IL_0370;
			IL_032D:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㉄㕆⁈㽊⡌㵎", num));
			IL_0370:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x0600455F RID: 17759 RVA: 0x002A30D4 File Offset: 0x002A20D4
	private void ᜀ(XmlWriter A_0, XlsWorksheet A_1)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			Bitmap backgoundImage;
			for (;;)
			{
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (A_1 == null)
						{
							num2 = 3;
							continue;
						}
						backgoundImage = A_1.PageSetup.BackgoundImage;
						num2 = 2;
						continue;
					case 1:
						goto IL_007A;
					case 2:
						if (backgoundImage == null)
						{
							num2 = 1;
							continue;
						}
						goto IL_00E6;
					case 3:
						goto IL_00E4;
					case 5:
						goto IL_0057;
					}
					if (A_0 == null)
					{
						num2 = 5;
					}
					else
					{
						num2 = 0;
					}
				}
				IL_007A:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00C2;
				}
			}
			IL_0057:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅅ㩇⍉㡋⭍≏", num));
			IL_00C2:
			if (false)
			{
			}
			return;
			IL_00E4:
			throw new ArgumentNullException(RecordTableEnumerator.b("㕅⁇⽉⥋㩍", num));
			IL_00E6:
			sprᡟ sprᡟ = A_1.DataHolder;
			sprវ sprវ = sprᡟ.ᜋ();
			string text2;
			string text = sprវ.ᜀ(backgoundImage.RawFormat, out text2);
			sprវ.\u171A()[text2] = text;
			string text3 = sprវ.ᜀ(backgoundImage, null);
			RelationsCollection relationsCollection = sprᡟ.ᜇ();
			string text4 = relationsCollection.GenerateRelationId();
			relationsCollection[text4] = new sprᦨ('/' + text3, RecordTableEnumerator.b("⹅㱇㹉㱋瑍罏絑❓㕕し㽙ㅛ㽝\u135f䱡\u0b63ᙥ൧ѩᑫ\u036dᱯᑱ\u1b73ѵᕷ᭹ࡻൽ깿\ued81\uf683\ue185ꞇ\ue589\uea8b\ue88d憐\uf191\uf193튕\uf797蓮\ue99b\uf39d얟첡킣覥骧骩鲫颭龯삱톳\udab5\ud9b7캹햻톽꺿뇁곃꿅룇막\ue3cbꟍ뷏돑돓돕", num));
			A_0.WriteStartElement(RecordTableEnumerator.b("㙅ⅇ⥉㡋㭍≏㝑", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("㑅", num), RecordTableEnumerator.b("⽅ⱇ", num), null, text4);
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06004560 RID: 17760 RVA: 0x002A3278 File Offset: 0x002A2278
	public void \u1712(XmlWriter A_0)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				TimeSpan editTime;
				DocumentProperty documentProperty;
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0079;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 1:
				{
					int num3 = (int)editTime.TotalMinutes;
					A_0.WriteElementString(RecordTableEnumerator.b("洸吺䤼帾ⵀᝂⱄ⩆ⱈ", num), num3.ToString());
					num2 = 4;
					continue;
				}
				case 2:
				{
					byte[] blob = documentProperty.Blob;
					string text = Encoding.Unicode.GetString(blob, 0, blob.Length);
					text = text.Remove(text.Length - 1);
					A_0.WriteElementString(RecordTableEnumerator.b("焸䈺䴼娾㍀⽂ⱄ⥆≈\u094aⱌ㱎㑐", num), text);
					num2 = 3;
					continue;
				}
				case 3:
					goto IL_0190;
				case 4:
					goto IL_0079;
				case 5:
					if (editTime != TimeSpan.MinValue)
					{
						num2 = 1;
						continue;
					}
					goto IL_0079;
				case 6:
					if (true)
					{
					}
					if (documentProperty != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_0344;
				case 7:
					goto IL_0074;
				}
				if (A_0 == null)
				{
					num2 = 7;
					continue;
				}
				A_0.WriteStartDocument(true);
				A_0.WriteStartElement(RecordTableEnumerator.b("椸䤺刼伾⑀ㅂㅄ⹆ⱈ㡊", num), RecordTableEnumerator.b("儸伺䤼伾筀求橄㑆⩈⍊⡌≎ぐ⁒答㡖⥘㹚㍜❞ౠར\u0364ࡦ᭨٪౬\u1b6eɰ嵲\u1a74նṸ呺ቼ\u197e\ue780\uea82\ue684\ue286춈\ue48a\uee8c搜ﲐ\uf692ﮔ\ue396뚘ꦚ궜꾞鞠貢삤\udfa6\udda8캪쎬쮮풰ힲ颴잶쮸풺춼\udabe돀럂계ꋆ뫈", num));
				XlsBuiltInDocumentProperties xlsBuiltInDocumentProperties = this.ᡇ.BuiltInDocumentProperties as XlsBuiltInDocumentProperties;
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("砸䬺䴼匾⡀⁂⑄㍆⁈⑊⍌", num), xlsBuiltInDocumentProperties.ApplicationName, null);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("稸区尼䴾\u2040⁂ㅄ≆㭈㡊", num), xlsBuiltInDocumentProperties.Characters, int.MinValue);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("稸吺值伾\u2040ⵂ㱄", num), xlsBuiltInDocumentProperties.Company, null);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("甸刺匼娾㉀", num), xlsBuiltInDocumentProperties.LineCount, int.MinValue);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("琸娺匼帾♀♂㝄", num), xlsBuiltInDocumentProperties.Manager, null);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("琸瘺縼匾⡀㍂㙄", num), xlsBuiltInDocumentProperties.MultimediaClipCount, int.MinValue);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("眸吺䤼娾㉀", num), xlsBuiltInDocumentProperties.SlideCount, int.MinValue);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("椸娺娼娾㉀", num), xlsBuiltInDocumentProperties.PageCount, int.MinValue);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("椸娺似帾♀ㅂ⑄㝆ⅈ㡊", num), xlsBuiltInDocumentProperties.ParagraphCount, int.MinValue);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("椸䤺堼䰾⑀ⵂㅄ♆㵈≊≌ⅎᝐ㱒❔㩖㡘⽚", num), xlsBuiltInDocumentProperties.PresentationTarget, null);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("洸帺值伾ⵀ≂ㅄ≆", num), xlsBuiltInDocumentProperties.Template, null);
				editTime = xlsBuiltInDocumentProperties.EditTime;
				num2 = 5;
				continue;
				IL_0079:
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("游吺似嬾㉀", num), xlsBuiltInDocumentProperties.WordCount, int.MinValue);
				spr\u1AA2 spr_u1AA = (spr\u1AA2)this.ᡇ.CustomDocumentProperties;
				documentProperty = spr_u1AA.ᜁ(RecordTableEnumerator.b("昸欺琼笾Ṁག\u0c44\u0946Ɉ\u094a\u0c4cᱎᑐ", num)) as DocumentProperty;
				num2 = 6;
			}
			IL_0074:
			throw new ArgumentNullException(RecordTableEnumerator.b("丸䤺吼䬾⑀ㅂ", num));
			IL_0190:
			IL_0344:
			this.ᜀ(A_0);
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06004561 RID: 17761 RVA: 0x002A35D8 File Offset: 0x002A25D8
	protected virtual void ᜀ(XmlWriter A_0)
	{
		int num = 5;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("稺䴼伾ᝀ♂㝄㑆⁈⑊⍌", num), RecordTableEnumerator.b("\u0a3a༼ᄾ煀獂畄睆", num), null);
	}

	// Token: 0x06004562 RID: 17762 RVA: 0x002A3640 File Offset: 0x002A2640
	public void ᜐ(XmlWriter A_0)
	{
		int num = 1;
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
					goto IL_0049;
				case 2:
				{
					DateTime lastPrinted;
					if (lastPrinted != DateTime.MinValue)
					{
						num2 = 4;
						continue;
					}
					goto IL_0332;
				}
				case 3:
					goto IL_0099;
				case 4:
				{
					DateTime lastPrinted;
					string text = lastPrinted.ToUniversalTime().ToString(RecordTableEnumerator.b("丶䀸䈺䐼ሾ\u0c40โ桄⍆ⵈὊՌݎ歐㹒㡔浖⩘⡚ݜ", num));
					A_0.WriteElementString(RecordTableEnumerator.b("吶䤸", num), RecordTableEnumerator.b("嬶堸䠺䤼漾㍀⩂⭄㍆ⱈ⽊", num), null, text);
					num2 = 3;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 0;
				}
				else
				{
					IBuiltInDocumentProperties builtInDocumentProperties = this.ᡇ.BuiltInDocumentProperties;
					A_0.WriteStartDocument(true);
					A_0.WriteStartElement(RecordTableEnumerator.b("吶䤸", num), RecordTableEnumerator.b("吶嘸䤺堼漾㍀ⱂ㕄≆㭈㽊\u244c⩎≐", num), RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㙄⑆ⅈ⹊⁌⹎≐絒㩔❖㱘㕚╜㉞ൠբ\u0a64ᕦѨ੪ᥬᱮ彰ᱲݴၶ噸\u0b7aᱼ᱾\uea80\ue282\ue284\ue286Ꚉ릊붌뾎Ꞑ벒\uf894\uf296\ued98漢列ﺞ햠슢誤쒦욨\ud9aa좬芮솰솲\udab4잶\udcb8즺즼횾꓀냂", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("伶吸场匼䰾", num), RecordTableEnumerator.b("匶娸", num), null, RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㕄㉆㭈❊捌⁎⍐㑒穔㍖㩘瑚㡜㍞Ѡ\u0e62d०ᵨᡪ䉬幮彰䉲婴", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("伶吸场匼䰾", num), RecordTableEnumerator.b("匶娸伺堼䴾ⱀあ", num), null, RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㕄㉆㭈❊捌⁎⍐㑒穔㍖㩘瑚⥜㩞፠\u0e62ᙤ䡦", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("伶吸场匼䰾", num), RecordTableEnumerator.b("匶娸嘺吼䬾㡀㍂⁄", num), null, RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㕄㉆㭈❊捌⁎⍐㑒穔㍖㩘瑚㥜㱞ౠ\u0a62ᅤṦᥨ\u0e6a䉬", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("伶吸场匼䰾", num), RecordTableEnumerator.b("伶䨸刺", num), null, RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㉄う㹈敊㩌籎罐㱒❔ざ癘楚浜潞偠䱢㵤⩦╨㡪\u0e6cݮᑰṲᑴ婶ၸᕺ\u0e7c\u0b7e\ue080\ued82\ue684\ue286", num));
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("吶堸伺堼堾⹀ㅂ㱄", num), builtInDocumentProperties.Category, null, RecordTableEnumerator.b("吶䤸", num));
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("吶䬸帺尼䬾⹀ㅂ", num), builtInDocumentProperties.Author, null, RecordTableEnumerator.b("匶娸", num));
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("匶尸䠺帼䴾⡀㍂ㅄ⹆♈╊", num), builtInDocumentProperties.Comments, null, RecordTableEnumerator.b("匶娸", num));
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("尶尸䈺䨼倾㍀❂㙄", num), builtInDocumentProperties.Keywords, null, RecordTableEnumerator.b("吶䤸", num));
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("嬶堸䠺䤼爾⹀❂ⱄⅆ⁈⹊⥌ൎ⡐", num), builtInDocumentProperties.LastAuthor, null, RecordTableEnumerator.b("吶䤸", num));
					this.ᜀ(A_0, RecordTableEnumerator.b("吶䬸帺尼䬾⑀❂", num), (builtInDocumentProperties as XlsBuiltInDocumentProperties).CreatedTime);
					this.ᜀ(A_0, RecordTableEnumerator.b("娶嘸强吼夾⡀♂⅄", num), (builtInDocumentProperties as XlsBuiltInDocumentProperties).LastSaveTime);
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("䐶䰸夺圼娾≀㝂", num), builtInDocumentProperties.Subject, null, RecordTableEnumerator.b("匶娸", num));
					DateTime lastPrinted = builtInDocumentProperties.LastPrinted;
					num2 = 2;
				}
			}
			IL_0049:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䀶䬸刺䤼娾㍀", num));
			IL_0099:
			IL_0332:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0099;
			default:
			{
				if (false)
				{
				}
				IBuiltInDocumentProperties builtInDocumentProperties;
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("䌶倸伺儼娾", num), builtInDocumentProperties.Title, null, RecordTableEnumerator.b("匶娸", num));
				A_0.WriteEndElement();
				return;
			}
			}
			break;
		}
		}
	}

	// Token: 0x06004563 RID: 17763 RVA: 0x002A39CC File Offset: 0x002A29CC
	private void ᜀ(XmlWriter A_0, string A_1, DateTime A_2)
	{
		int num = 17;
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
					return;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					break;
				}
				break;
			case 1:
				return;
			case 2:
			{
				A_0.WriteStartElement(RecordTableEnumerator.b("⍆⩈㽊⡌㵎㱐⁒", num), A_1, null);
				A_0.WriteAttributeString(RecordTableEnumerator.b("㽆㩈≊", num), RecordTableEnumerator.b("㍆え㭊⡌", num), null, RecordTableEnumerator.b("⍆⩈㽊⡌㵎㱐⁒潔V橘ᡚᥜ\u0b5e❠", num));
				string text = A_2.ToUniversalTime().ToString(RecordTableEnumerator.b("㹆え㉊㑌扎᱐Ṓ硔㍖㵘ཚᕜ\u175e孠\u0e62ࡤ嵦\u1a68ᡪ㝬", num));
				A_0.WriteRaw(text);
				A_0.WriteEndElement();
				num2 = 1;
				continue;
			}
			}
			if (!(A_2.Date != DateTime.MinValue))
			{
				break;
			}
			num2 = 2;
		}
	}

	// Token: 0x06004564 RID: 17764 RVA: 0x002A3ACC File Offset: 0x002A2ACC
	public void ᜎ(XmlWriter A_0)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			for (;;)
			{
				int num3;
				XlsDocumentProperty xlsDocumentProperty;
				switch (num2)
				{
				case 0:
					goto IL_01A5;
				case 1:
					goto IL_018F;
				case 2:
				{
					int count;
					if (num3 >= count)
					{
						num2 = 1;
						continue;
					}
					spr\u1AA2 spr_u1AA;
					xlsDocumentProperty = spr_u1AA[num3];
					num2 = 6;
					continue;
				}
				case 3:
					goto IL_0173;
				case 5:
					goto IL_008A;
				case 6:
					if (xlsDocumentProperty.Name != RecordTableEnumerator.b("栶椸爺礼怾\u0d40\u0a42\u0b44\u0c46\u0b48\u0a4aṌ\u0a4e", num))
					{
						num2 = 10;
						continue;
					}
					goto IL_01A5;
				case 7:
					goto IL_00ED;
				case 8:
					goto IL_0173;
				case 9:
					if (xlsDocumentProperty.Name != RecordTableEnumerator.b("栶椸爺礼怾\u0940ག\u0c44\u0946Ɉᡊ", num))
					{
						num2 = 7;
						continue;
					}
					goto IL_01A5;
				case 10:
					if (true)
					{
					}
					num2 = 9;
					continue;
				}
				int num4;
				if (A_0 != null)
				{
					A_0.WriteStartDocument(true);
					A_0.WriteStartElement(RecordTableEnumerator.b("朶䬸吺䴼娾㍀㝂ⱄ≆㩈", num), RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㙄⑆ⅈ⹊⁌⹎≐絒㩔❖㱘㕚╜㉞ൠբ\u0a64ᕦѨ੪ᥬᱮ彰ᱲݴၶ噸ᑺ᭼\u197e\ue880\ue082\ue084쎆\ue688\ue88a\uf88c\ue28e\uf490ﶒ\ue194뢖ꮘꮚ궜ꦞ躠삢키풦\udda8쒪사芮솰솲\udab4잶\udcb8즺즼횾꓀냂", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("伶吸场匼䰾", num), RecordTableEnumerator.b("䄶䴸", num), null, RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㙄⑆ⅈ⹊⁌⹎≐絒㩔❖㱘㕚╜㉞ൠբ\u0a64ᕦѨ੪ᥬᱮ彰ᱲݴၶ噸ᑺ᭼\u197e\ue880\ue082\ue084쎆\ue688\ue88a\uf88c\ue28e\uf490ﶒ\ue194뢖ꮘꮚ궜ꦞ躠잢쪤쒦令\ud9aa슬\udfae슰\ue5b2\ue1b4캶즸\udeba캼", num));
					spr\u1AA2 spr_u1AA = (spr\u1AA2)this.ᡇ.CustomDocumentProperties;
					num4 = 2;
					num3 = 0;
					int count = spr_u1AA.Count;
					num2 = 3;
					continue;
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
					num2 = 5;
					continue;
				}
				IL_00ED:
				this.ᜀ(A_0, xlsDocumentProperty, num4);
				num4++;
				num2 = 0;
				continue;
				IL_0173:
				num2 = 2;
				continue;
				IL_01A5:
				num3++;
				num2 = 8;
			}
			IL_008A:
			throw new ArgumentNullException(RecordTableEnumerator.b("䀶䬸刺䤼娾㍀", num));
			IL_018F:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06004565 RID: 17765 RVA: 0x002A3CD8 File Offset: 0x002A2CD8
	private void ᜀ(XmlWriter A_0, XlsDocumentProperty A_1, int A_2)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			int num2 = 9;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0269;
				case 1:
					num2 = 20;
					continue;
				case 2:
					goto IL_020C;
				case 3:
				{
					PropertyType propertyType;
					if (propertyType <= PropertyType.Bool)
					{
						num2 = 14;
						continue;
					}
					num2 = 10;
					continue;
				}
				case 4:
					goto IL_035B;
				case 5:
				{
					PropertyType propertyType;
					if (propertyType != PropertyType.Bool)
					{
						num2 = 16;
						continue;
					}
					string text = A_1.Boolean.ToString();
					text = text.ToLower(CultureInfo.InvariantCulture);
					A_0.WriteElementString(RecordTableEnumerator.b("丷丹", num), RecordTableEnumerator.b("娷唹医刽", num), null, text);
					goto IL_03A4;
				}
				case 6:
					goto IL_03C1;
				case 7:
					goto IL_03B0;
				case 8:
					num2 = 21;
					continue;
				case 10:
				{
					PropertyType propertyType;
					if (propertyType != PropertyType.Int)
					{
						num2 = 24;
						continue;
					}
					string text2 = A_1.Integer.ToString();
					A_0.WriteElementString(RecordTableEnumerator.b("丷丹", num), RecordTableEnumerator.b("儷吹䠻", num), null, text2);
					num2 = 13;
					continue;
				}
				case 11:
				{
					PropertyType propertyType;
					switch (propertyType)
					{
					case PropertyType.AsciiString:
						A_0.WriteElementString(RecordTableEnumerator.b("丷丹", num), RecordTableEnumerator.b("吷䨹伻䨽㈿", num), null, A_1.Text);
						num2 = 17;
						continue;
					case PropertyType.String:
						A_0.WriteElementString(RecordTableEnumerator.b("丷丹", num), RecordTableEnumerator.b("吷䨹䬻䴽㐿ぁ", num), null, A_1.Text);
						num2 = 0;
						continue;
					default:
						num2 = 1;
						continue;
					}
					break;
				}
				case 12:
					num2 = 5;
					continue;
				case 13:
					goto IL_02B0;
				case 14:
					num2 = 18;
					continue;
				case 15:
					goto IL_022F;
				case 16:
					if (true)
					{
					}
					num2 = 6;
					continue;
				case 17:
					goto IL_00FF;
				case 18:
				{
					PropertyType propertyType;
					switch (propertyType)
					{
					case PropertyType.Int32:
					{
						string text3 = A_1.Int32.ToString();
						A_0.WriteElementString(RecordTableEnumerator.b("丷丹", num), RecordTableEnumerator.b("儷\u0e39", num), null, text3);
						num2 = 2;
						continue;
					}
					case (PropertyType)4:
						goto IL_04AB;
					case PropertyType.Double:
					{
						string text4 = A_1.Double.ToString(NumberFormatInfo.InvariantInfo);
						A_0.WriteElementString(RecordTableEnumerator.b("丷丹", num), RecordTableEnumerator.b("䨷ȹ", num), null, text4);
						num2 = 4;
						continue;
					}
					default:
						num2 = 12;
						continue;
					}
					break;
				}
				case 19:
					goto IL_0495;
				case 20:
				{
					PropertyType propertyType;
					if (propertyType != PropertyType.DateTime)
					{
						num2 = 8;
						continue;
					}
					string text5 = A_1.DateTime.ToUniversalTime().ToString(RecordTableEnumerator.b("䄷䌹䔻䜽洿ཁ\u0943歅ⱇ⹉ᡋ\u064dᡏ桑㥓㭕扗⥙⽛ѝ", num));
					A_0.WriteElementString(RecordTableEnumerator.b("丷丹", num), RecordTableEnumerator.b("帷匹倻嬽㐿⭁⥃⍅", num), null, text5);
					num2 = 19;
					continue;
				}
				case 21:
					goto IL_04A6;
				case 22:
				{
					if (A_1 == null)
					{
						num2 = 15;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("䠷䠹医丽┿ぁぃ㽅", num));
					spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("帷圹䠻圽\u243f", num), RecordTableEnumerator.b("䌷縹\u093b紽пف煃癅絇杉繋\u0b4d楏ᅑ祓杕桗歙ṛ獝奟兡嵣入䕧婩呫幭䁯䁱㙳䑵㭷㱹䕻㽽앿ﾁ", num), string.Empty);
					spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("䠷匹堻", num), A_2, int.MinValue);
					spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("嘷嬹儻嬽", num), A_1.Name, string.Empty);
					PropertyType propertyType = A_1.PropertyType;
					num2 = 3;
					continue;
				}
				case 23:
					goto IL_00C5;
				case 24:
					num2 = 11;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_03A4:
					num2 = 7;
					break;
				default:
					if (false)
					{
					}
					if (A_0 == null)
					{
						num2 = 23;
					}
					else
					{
						num2 = 22;
					}
					break;
				}
			}
			IL_00C5:
			throw new ArgumentNullException(RecordTableEnumerator.b("伷䠹唻䨽┿ぁ", num));
			IL_00FF:
			IL_020C:
			goto IL_04AB;
			IL_022F:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠷䠹医丽┿ぁぃ㽅", num));
			IL_0269:
			IL_02B0:
			IL_035B:
			IL_03B0:
			IL_03C1:
			IL_0495:
			IL_04A6:
			IL_04AB:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06004566 RID: 17766 RVA: 0x002A4198 File Offset: 0x002A3198
	private void ᜀ(XmlWriter A_0, List<Dictionary<string, string>> A_1)
	{
		int num = 16;
		int num2 = 1;
		for (;;)
		{
			Dictionary<string, string> dictionary;
			Dictionary<string, string> dictionary2;
			switch (num2)
			{
			case 0:
				A_1 = new List<Dictionary<string, string>>();
				A_1.Add(dictionary);
				num2 = 12;
				continue;
			case 2:
				return;
			case 3:
				dictionary2 = A_1[0];
				goto IL_0170;
			case 4:
				if (A_1 == null)
				{
					num2 = 6;
					continue;
				}
				goto IL_014F;
			case 5:
				try
				{
					num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							List<Dictionary<string, string>>.Enumerator enumerator;
							if (!enumerator.MoveNext())
							{
								num2 = 3;
								continue;
							}
							Dictionary<string, string> dictionary3 = enumerator.Current;
							this.ᜀ(A_0, dictionary3);
							num2 = 4;
							continue;
						}
						case 1:
							goto IL_011B;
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
								num2 = 1;
								continue;
							}
							break;
						}
						IL_00DC:
						num2 = 0;
						continue;
						IL_00C0:
						goto IL_00DC;
						goto IL_00C0;
					}
					IL_011B:
					goto IL_0250;
				}
				finally
				{
					List<Dictionary<string, string>>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				goto IL_012E;
			case 6:
				num2 = 11;
				continue;
			case 7:
				if (A_1 != null)
				{
					num2 = 8;
					continue;
				}
				num2 = 10;
				continue;
			case 8:
				if (true)
				{
				}
				num2 = 3;
				continue;
			case 9:
			{
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("⑅❇╉❋ᡍ㥏㝑⍓╕", num));
				List<Dictionary<string, string>>.Enumerator enumerator = A_1.GetEnumerator();
				num2 = 5;
				continue;
			}
			case 10:
				dictionary2 = new Dictionary<string, string>();
				goto IL_0170;
			case 11:
				if (dictionary.Count != 0)
				{
					num2 = 0;
					continue;
				}
				goto IL_014F;
			case 12:
				goto IL_014F;
			case 13:
				goto IL_005F;
			}
			if (A_0 == null)
			{
				num2 = 13;
				continue;
			}
			IL_012E:
			num2 = 7;
			continue;
			IL_014F:
			num2 = 9;
			continue;
			IL_0170:
			dictionary = dictionary2;
			this.ᜀ(dictionary, RecordTableEnumerator.b("❅⭇㹉╋㡍㕏\u0651㕓㑕", num), this.ᡇ.ActiveSheetIndex);
			this.ᜀ(dictionary, RecordTableEnumerator.b("⁅ⅇ㡉㽋㩍\u034f㩑ㅓ㍕ⱗ", num), this.ᡇ.DisplayedTab);
			num2 = 4;
		}
		IL_005F:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅅ㩇⍉㡋⭍≏", num));
		IL_0250:
		A_0.WriteEndElement();
	}

	// Token: 0x06004567 RID: 17767 RVA: 0x002A440C File Offset: 0x002A340C
	private void ᜀ(XmlWriter A_0, Dictionary<string, string> A_1)
	{
		int num = 7;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("䨼倾㍀⡂❄⡆♈⁊ᭌ♎㑐\u2452", num));
				Dictionary<string, string>.Enumerator enumerator = A_1.GetEnumerator();
				num2 = 2;
				continue;
			}
			case 2:
				goto IL_0154;
			case 3:
				goto IL_012C;
			case 4:
				goto IL_003B;
			}
			if (A_0 == null)
			{
				num2 = 4;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_003B:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䨼䴾⡀㝂⁄㕆", num));
		IL_00EB:
		throw new ArgumentNullException(RecordTableEnumerator.b("夼嘾≀ᕂⱄ≆㹈", num));
		IL_012C:
		goto IL_00EB;
		IL_0154:
		try
		{
			num2 = 4;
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
						num2 = 3;
						continue;
					}
					break;
				case 2:
				{
					Dictionary<string, string>.Enumerator enumerator;
					if (!enumerator.MoveNext())
					{
						num2 = 0;
						continue;
					}
					KeyValuePair<string, string> keyValuePair = enumerator.Current;
					spr\u1B7A.ᜁ(A_0, keyValuePair.Key, keyValuePair.Value, string.Empty);
					num2 = 1;
					continue;
				}
				case 3:
					goto IL_00DB;
				}
				IL_006E:
				num2 = 2;
				continue;
				IL_006C:
				goto IL_006E;
				goto IL_006C;
			}
			IL_00DB:
			goto IL_0159;
		}
		finally
		{
			Dictionary<string, string>.Enumerator enumerator;
			((IDisposable)enumerator).Dispose();
		}
		goto IL_00EB;
		IL_0159:
		A_0.WriteEndElement();
	}

	// Token: 0x06004568 RID: 17768 RVA: 0x002A4594 File Offset: 0x002A3594
	private void ᜀ(Dictionary<string, string> A_0, string A_1, int A_2)
	{
		if (true)
		{
		}
		int num = 6;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0080;
			case 1:
				return;
			case 2:
				if (A_2 != 0)
				{
					num = 0;
					continue;
				}
				return;
			case 3:
				num = 5;
				continue;
			case 4:
				goto IL_00A4;
			case 5:
				if (A_2 != 0)
				{
					num = 4;
					continue;
				}
				goto IL_0082;
			}
			if (A_0.ContainsKey(A_1))
			{
				num = 3;
				continue;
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
				num = 2;
				continue;
			}
			IL_0080:
			A_0.Add(A_1, A_2.ToString());
			num = 1;
		}
		IL_0082:
		A_0.Remove(A_1);
		return;
		IL_00A4:
		A_0[A_1] = A_2.ToString();
	}

	// Token: 0x06004569 RID: 17769 RVA: 0x002A4674 File Offset: 0x002A3674
	private void ᜀ(XmlWriter A_0, RelationsCollection A_1)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				bool flag;
				int num3;
				XlsExternBookCollection externWorkbooks;
				XlsExternWorkbook xlsExternWorkbook;
				switch (num2)
				{
				case 0:
					goto IL_0104;
				case 2:
					if (!flag)
					{
						num2 = 8;
						continue;
					}
					return;
				case 3:
				{
					int count;
					if (num3 >= count)
					{
						num2 = 0;
						continue;
					}
					xlsExternWorkbook = externWorkbooks[num3];
					num2 = 10;
					continue;
				}
				case 4:
					num2 = 15;
					continue;
				case 5:
					num2 = 19;
					continue;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00AF;
					default:
						if (false)
						{
						}
						flag = false;
						A_0.WriteStartElement(RecordTableEnumerator.b("夻䘽㐿❁㙃⡅⥇♉ṋ⭍㙏㝑♓㍕㙗㥙㥛ⵝ", num));
						num2 = 12;
						continue;
					}
					break;
				case 7:
					goto IL_01EA;
				case 8:
					A_0.WriteEndElement();
					num2 = 20;
					continue;
				case 9:
					if (!string.IsNullOrEmpty(xlsExternWorkbook.URL))
					{
						num2 = 5;
						continue;
					}
					goto IL_0091;
				case 10:
					if (!xlsExternWorkbook.IsInternalReference)
					{
						num2 = 11;
						continue;
					}
					goto IL_0091;
				case 11:
					num2 = 9;
					continue;
				case 12:
					goto IL_0160;
				case 13:
					goto IL_0091;
				case 14:
				{
					num3 = 0;
					int count = externWorkbooks.Count;
					if (true)
					{
					}
					num2 = 7;
					continue;
				}
				case 15:
					goto IL_00AF;
				case 16:
					goto IL_008C;
				case 17:
					goto IL_01EA;
				case 18:
					if (externWorkbooks.Count != 0)
					{
						num2 = 14;
						continue;
					}
					goto IL_0104;
				case 19:
					if (!xlsExternWorkbook.IsAddInFunctions)
					{
						num2 = 4;
						continue;
					}
					goto IL_0091;
				case 20:
					return;
				}
				if (A_0 == null)
				{
					num2 = 16;
					continue;
				}
				externWorkbooks = this.ᡇ.ExternWorkbooks;
				IWorksheets worksheets = this.ᡇ.Worksheets;
				flag = true;
				num2 = 18;
				continue;
				IL_0091:
				num3++;
				num2 = 17;
				continue;
				IL_00AF:
				if (flag)
				{
					num2 = 6;
					continue;
				}
				goto IL_0160;
				IL_0104:
				num2 = 2;
				continue;
				IL_0160:
				this.ᜀ(xlsExternWorkbook, A_0, A_1);
				num2 = 13;
				continue;
				IL_01EA:
				num2 = 3;
			}
			IL_008C:
			throw new ArgumentNullException(RecordTableEnumerator.b("䬻䰽⤿㙁⅃㑅", num));
		}
		}
	}

	// Token: 0x0600456A RID: 17770 RVA: 0x002A4900 File Offset: 0x002A3900
	private void ᜀ(XlsExternWorkbook A_0, XmlWriter A_1, RelationsCollection A_2)
	{
		int num = 2;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_006F;
			case 1:
				goto IL_003C;
			case 2:
				if (true)
				{
				}
				break;
			case 3:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				goto IL_00A1;
			}
			if (A_0 == null)
			{
				num2 = 1;
			}
			else
			{
				num2 = 3;
			}
		}
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("崷䈹䠻嬽㈿ⱁك⥅❇ⅉ", num));
		IL_006F:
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
		throw new ArgumentNullException(RecordTableEnumerator.b("伷䠹唻䨽┿ぁ", num));
		IL_00A1:
		string text = this.ᡇ.DataHolder.ᜀ(A_0);
		A_1.WriteStartElement(RecordTableEnumerator.b("崷䈹䠻嬽㈿ⱁ╃⩅ᩇ⽉⩋⭍≏㝑㩓㕕㵗", num));
		string text2 = A_2.GenerateRelationId();
		A_2[text2] = new sprᦨ('/' + text, RecordTableEnumerator.b("倷丹䠻丽稿流歃㕅⭇≉⥋⍍ㅏ⅑穓㥕⡗㽙㉛♝ൟ\u0e61ɣ॥\u1a67ݩ൫\u1a6d\u036f山\u1b73ѵί啹፻\u187d\ue67f\ueb81\ue783\ue385첇\ue589\uef8bﮍﶏ\uf791望\ue295랗ꢙ겛꺝隟趡횣쎥쒧쮩\ud8ab잭\udfaf\udcb1잳\udeb5톷쪹쾻醽ꖿ뫁냃ꏅ뫇\ua4c9귋ꋍ鳏믑뫓뷕", num));
		A_1.WriteAttributeString(RecordTableEnumerator.b("儷帹", num), RecordTableEnumerator.b("倷丹䠻丽稿流歃㕅⭇≉⥋⍍ㅏ⅑穓㥕⡗㽙㉛♝ൟ\u0e61ɣ॥\u1a67ݩ൫\u1a6d\u036f山\u1b73ѵί啹፻\u187d\ue67f\ueb81\ue783\ue385첇\ue589\uef8bﮍﶏ\uf791望\ue295랗ꢙ겛꺝隟趡횣쎥쒧쮩\ud8ab잭\udfaf\udcb1잳\udeb5톷쪹쾻", num), text2);
		A_1.WriteEndElement();
	}

	// Token: 0x0600456B RID: 17771 RVA: 0x002A4A2C File Offset: 0x002A3A2C
	private void ᜀ(XmlWriter A_0, IWorksheet A_1)
	{
		int num = 7;
		int num2 = 9;
		for (;;)
		{
			XlsVPageBreaksCollection xlsVPageBreaksCollection;
			switch (num2)
			{
			case 0:
			{
				XlsHPageBreaksCollection xlsHPageBreaksCollection;
				this.ᜀ(A_0, xlsHPageBreaksCollection);
				num2 = 5;
				continue;
			}
			case 1:
				goto IL_00D8;
			case 2:
				goto IL_004C;
			case 3:
				goto IL_009D;
			case 4:
				if (xlsVPageBreaksCollection != null)
				{
					num2 = 7;
					continue;
				}
				goto IL_0129;
			case 5:
				goto IL_00EE;
			case 6:
			{
				XlsHPageBreaksCollection xlsHPageBreaksCollection;
				if (xlsHPageBreaksCollection != null)
				{
					num2 = 0;
					continue;
				}
				goto IL_00EE;
			}
			case 7:
				this.ᜀ(A_0, xlsVPageBreaksCollection);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00D8;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			case 8:
			{
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				XlsHPageBreaksCollection xlsHPageBreaksCollection = (XlsHPageBreaksCollection)A_1.HPageBreaks;
				num2 = 6;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			num2 = 8;
			continue;
			IL_00EE:
			xlsVPageBreaksCollection = (XlsVPageBreaksCollection)A_1.VPageBreaks;
			num2 = 4;
		}
		IL_004C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨼䴾⡀㝂⁄㕆", num));
		IL_009D:
		throw new ArgumentNullException(RecordTableEnumerator.b("丼圾⑀♂ㅄ", num));
		IL_00D8:
		IL_0129:
		if (true)
		{
		}
	}

	// Token: 0x0600456C RID: 17772 RVA: 0x002A4B6C File Offset: 0x002A3B6C
	private void ᜀ(XmlWriter A_0, XlsHPageBreaksCollection A_1)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2 = 13;
			for (;;)
			{
				List<XlsHPageBreak> list;
				int num4;
				XlsHPageBreak xlsHPageBreak;
				switch (num2)
				{
				case 0:
					return;
				case 1:
				{
					SortedList<int, List<XlsHPageBreak>> sortedList;
					int num3;
					if (!sortedList.TryGetValue(num3, out list))
					{
						num2 = 2;
						continue;
					}
					goto IL_00C2;
				}
				case 2:
				{
					list = new List<XlsHPageBreak>();
					SortedList<int, List<XlsHPageBreak>> sortedList;
					int num3;
					sortedList.Add(num3, list);
					num2 = 14;
					continue;
				}
				case 3:
					goto IL_0109;
				case 4:
					goto IL_0094;
				case 5:
				{
					int count;
					if (num4 >= count)
					{
						num2 = 6;
						continue;
					}
					xlsHPageBreak = (XlsHPageBreak)A_1[num4];
					int num3 = (int)xlsHPageBreak.HPageBreak.ᜃ();
					num2 = 1;
					continue;
				}
				case 6:
				{
					int num5 = 0;
					SortedList<int, List<XlsHPageBreak>> sortedList;
					int count2 = sortedList.Count;
					num2 = 11;
					continue;
				}
				case 7:
				{
					if (A_1 == null)
					{
						num2 = 15;
						continue;
					}
					int count = A_1.Count;
					goto IL_00E6;
				}
				case 8:
					goto IL_02FF;
				case 9:
				{
					int count;
					if (count == 0)
					{
						num2 = 0;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("䴾⹀㑂\u0744㕆ⱈ⩊♌㱎", num));
					spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("尾⹀㙂⭄㍆", num), count, 0);
					spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("刾\u2040ⵂい♆╈\u094a㽌⩎ぐ㡒ᙔ㡖ⱘ㕚⥜", num), A_1.ManualBreakCount, 0);
					SortedList<int, List<XlsHPageBreak>> sortedList = new SortedList<int, List<XlsHPageBreak>>();
					num4 = 0;
					num2 = 20;
					continue;
				}
				case 10:
				{
					int num6;
					int count3;
					if (num6 >= count3)
					{
						num2 = 16;
						continue;
					}
					List<XlsHPageBreak> list2;
					XlsHPageBreak xlsHPageBreak2 = list2[num6];
					spr\u2539.ᜀ ᜀ = xlsHPageBreak2.HPageBreak;
					this.ᜀ(A_0, (int)ᜀ.ᜃ(), (int)ᜀ.ᜀ(), (int)ᜀ.ᜁ(), xlsHPageBreak2.Type);
					num6++;
					num2 = 3;
					continue;
				}
				case 11:
					goto IL_0165;
				case 12:
					goto IL_0186;
				case 14:
					goto IL_00C2;
				case 15:
					goto IL_014A;
				case 16:
				{
					int num5;
					num5++;
					num2 = 19;
					continue;
				}
				case 17:
				{
					int num5;
					int count2;
					if (num5 >= count2)
					{
						num2 = 12;
						continue;
					}
					SortedList<int, List<XlsHPageBreak>> sortedList;
					List<XlsHPageBreak> list2 = sortedList.Values[num5];
					int num6 = 0;
					int count3 = list2.Count;
					num2 = 18;
					continue;
				}
				case 18:
					goto IL_0109;
				case 19:
					goto IL_0165;
				case 20:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E6;
					default:
						if (false)
						{
						}
						goto IL_02FF;
					}
					break;
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 7;
				continue;
				IL_00C2:
				list.Add(xlsHPageBreak);
				num4++;
				num2 = 8;
				continue;
				IL_00E6:
				num2 = 9;
				continue;
				IL_0109:
				num2 = 10;
				continue;
				IL_0165:
				num2 = 17;
				continue;
				IL_02FF:
				num2 = 5;
			}
			IL_0094:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠾㍀⩂ㅄ≆㭈", num));
			IL_014A:
			throw new ArgumentNullException(RecordTableEnumerator.b("圾ᅀ≂≄≆⭈㥊⡌⹎㩐⁒", num));
			IL_0186:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x0600456D RID: 17773 RVA: 0x002A4EA0 File Offset: 0x002A3EA0
	private void ᜀ(XmlWriter A_0, XlsVPageBreaksCollection A_1)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 17;
			for (;;)
			{
				int num3;
				XlsVPageBreak xlsVPageBreak;
				List<XlsVPageBreak> list;
				switch (num2)
				{
				case 0:
				{
					int count;
					if (num3 >= count)
					{
						num2 = 10;
						continue;
					}
					xlsVPageBreak = (XlsVPageBreak)A_1[num3];
					int num4 = (int)xlsVPageBreak.VPageBreak.ᜁ();
					num2 = 2;
					continue;
				}
				case 1:
				{
					if (true)
					{
					}
					int num5;
					num5++;
					num2 = 3;
					continue;
				}
				case 2:
				{
					int num4;
					SortedList<int, List<XlsVPageBreak>> sortedList;
					if (!sortedList.TryGetValue(num4, out list))
					{
						num2 = 5;
						continue;
					}
					goto IL_00BA;
				}
				case 3:
					goto IL_015D;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DE;
					default:
						if (false)
						{
						}
						goto IL_02FF;
					}
					break;
				case 5:
				{
					list = new List<XlsVPageBreak>();
					int num4;
					SortedList<int, List<XlsVPageBreak>> sortedList;
					sortedList.Add(num4, list);
					num2 = 16;
					continue;
				}
				case 6:
					goto IL_0101;
				case 7:
				{
					int num5;
					int count2;
					if (num5 >= count2)
					{
						num2 = 14;
						continue;
					}
					SortedList<int, List<XlsVPageBreak>> sortedList;
					List<XlsVPageBreak> list2 = sortedList.Values[num5];
					int num6 = 0;
					int count3 = list2.Count;
					num2 = 12;
					continue;
				}
				case 8:
					return;
				case 9:
				{
					if (A_1 == null)
					{
						num2 = 20;
						continue;
					}
					int count = A_1.Count;
					goto IL_00DE;
				}
				case 10:
				{
					int num5 = 0;
					SortedList<int, List<XlsVPageBreak>> sortedList;
					int count2 = sortedList.Count;
					num2 = 19;
					continue;
				}
				case 11:
				{
					int count;
					if (count == 0)
					{
						num2 = 8;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("唵圷嘹縻䰽┿⍁⽃㕅", num));
					spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("唵圷伹刻䨽", num), count, 0);
					spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("嬵夷吹䤻弽ⰿA㙃⍅⥇ⅉཋ⅍╏㱑⁓", num), A_1.ManualBreakCount, 0);
					SortedList<int, List<XlsVPageBreak>> sortedList = new SortedList<int, List<XlsVPageBreak>>();
					num3 = 0;
					num2 = 4;
					continue;
				}
				case 12:
					goto IL_0101;
				case 13:
				{
					int num6;
					int count3;
					if (num6 >= count3)
					{
						num2 = 1;
						continue;
					}
					List<XlsVPageBreak> list2;
					XlsVPageBreak xlsVPageBreak2 = list2[num6];
					spr\u2583.ᜀ ᜀ = xlsVPageBreak2.VPageBreak;
					this.ᜀ(A_0, (int)ᜀ.ᜁ(), (int)ᜀ.ᜃ(), (int)ᜀ.ᜀ(), xlsVPageBreak2.Type);
					num6++;
					num2 = 6;
					continue;
				}
				case 14:
					goto IL_017E;
				case 15:
					goto IL_008C;
				case 16:
					goto IL_00BA;
				case 18:
					goto IL_02FF;
				case 19:
					goto IL_015D;
				case 20:
					goto IL_0142;
				}
				if (A_0 == null)
				{
					num2 = 15;
					continue;
				}
				num2 = 9;
				continue;
				IL_00BA:
				list.Add(xlsVPageBreak);
				num3++;
				num2 = 18;
				continue;
				IL_00DE:
				num2 = 11;
				continue;
				IL_0101:
				num2 = 13;
				continue;
				IL_015D:
				num2 = 7;
				continue;
				IL_02FF:
				num2 = 0;
			}
			IL_008C:
			throw new ArgumentNullException(RecordTableEnumerator.b("䄵䨷匹䠻嬽㈿", num));
			IL_0142:
			throw new ArgumentNullException(RecordTableEnumerator.b("䀵样嬹嬻嬽∿ぁ⅃❅⍇㥉", num));
			IL_017E:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x0600456E RID: 17774 RVA: 0x002A51D4 File Offset: 0x002A41D4
	private void ᜀ(XmlWriter A_0, int A_1, int A_2, int A_3, PageBreakType A_4)
	{
		int num = 9;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		A_0.WriteStartElement(RecordTableEnumerator.b("崾㍀⡂", num));
		spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("嘾╀", num), A_1, 0);
		spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("刾⡀ⵂ", num), A_2, 0);
		spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("刾\u2040㭂", num), A_3, 0);
		spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("刾\u2040ⵂ", num), A_4 == PageBreakType.Manual, false);
		A_0.WriteEndElement();
	}

	// Token: 0x0600456F RID: 17775 RVA: 0x002A5290 File Offset: 0x002A4290
	public static void ᜀ(XmlWriter A_0, Size A_1)
	{
		int num = 5;
		int num2 = 0;
		int num3;
		int num4;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_0044;
			case 2:
				goto IL_0122;
			case 3:
				if (num3 <= 0)
				{
					num2 = 6;
					continue;
				}
				goto IL_012F;
			case 4:
				goto IL_009E;
			case 5:
				goto IL_0046;
			case 6:
				num3 = 6293304;
				num2 = 4;
				continue;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0122;
				default:
					if (false)
					{
					}
					if (num4 <= 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_0046;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			num4 = A_1.Width;
			num3 = A_1.Height;
			num4 = (int)spr\u17FF.ᜀ((double)num4, MeasureUnits.EMU);
			num3 = (int)spr\u17FF.ᜀ((double)num3, MeasureUnits.EMU);
			A_0.WriteStartElement(RecordTableEnumerator.b("帺䔼䬾", num), RecordTableEnumerator.b("区䤼䬾ㅀ祂橄框㩈⡊╌⩎㱐㉒♔祖㙘⭚㡜ㅞᥠ\u0e62।Ŧ٨ᥪl\u0e6eհr孴ᡶ\u0b78ᱺ剼᭾\uf380\ue282\uf284\uee86\ue788\uec8a\ue08c\ue38e뺐ꆒꖔꞖ꾘뒚\uee9c\uef9e펠욢쒤쎦\udaa8쎪좬쪮얰\uf7b2잴횶캸튺펼\ud8be", num));
			num2 = 7;
			continue;
			IL_0046:
			num2 = 3;
			continue;
			IL_0122:
			if (true)
			{
			}
			num4 = 8666049;
			num2 = 5;
		}
		IL_0044:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰺似嘾㕀♂㝄", num));
		IL_009E:
		IL_012F:
		A_0.WriteAttributeString(RecordTableEnumerator.b("堺䔼", num), num4.ToString());
		A_0.WriteAttributeString(RecordTableEnumerator.b("堺䐼", num), num3.ToString());
		A_0.WriteEndElement();
	}

	// Token: 0x06004570 RID: 17776 RVA: 0x002A5408 File Offset: 0x002A4408
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u1B7A()
	{
		int num = 1;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u1B7A.ᡂ = new IgnoreErrorType[]
		{
			IgnoreErrorType.EmptyCellReferences,
			IgnoreErrorType.EvaluateToError,
			IgnoreErrorType.InconsistentFormula,
			IgnoreErrorType.NumberAsText,
			IgnoreErrorType.OmittedCells,
			IgnoreErrorType.TextDate,
			IgnoreErrorType.UnlockedFormulaCells
		};
		spr\u1B7A.\u1843 = new string[]
		{
			RecordTableEnumerator.b("帶弸\u1b3a儼嘾⽀♂ń㕆⡈㱊⍌潎⅐㩒ⵔ㉖㕘\u175a㑜ㅞѠ㑢\u0c64\u0366ᵨ\u036a䵬彮", num),
			RecordTableEnumerator.b("䐶䰸嘺ᴼ缾煀捂瑄杆祈", num),
			RecordTableEnumerator.b("䐶䰸嘺ᴼ\u0f3e慀獂敄\u0746硈", num),
			RecordTableEnumerator.b("䜶䬸吺夼Ἶŀ煂敄癆楈祊", num),
			RecordTableEnumerator.b("䜶䬸吺夼Ἶŀ灂敄畆硈絊経罎煐⍒㱔⽖㱘㝚ੜ㙞ՠᝢ\u0d64", num),
			RecordTableEnumerator.b("䜶䬸吺夼Ἶŀ灂敄畆硈絊経罎煐⍒㱔⽖㱘㝚ᕜ㩞ࡠѢ\u0d64፦", num),
			RecordTableEnumerator.b("䐶䰸嘺ᴼ缾煀捂畄杆硈", num),
			RecordTableEnumerator.b("䜶䬸吺夼Ἶŀ畂敄癆楈祊", num),
			RecordTableEnumerator.b("䜶䬸吺夼Ἶŀ瑂敄畆硈絊経罎煐⍒㱔⽖㱘㝚ੜ㙞ՠᝢ\u0d64", num),
			RecordTableEnumerator.b("䐶䰸嘺ᴼ缾祀捂睄癆罈筊経潎慐", num),
			RecordTableEnumerator.b("䜶䬸吺夼Ἶŀ瑂敄畆硈絊経罎煐⍒㱔⽖㱘㝚ᕜ㩞ࡠѢ\u0d64፦", num),
			RecordTableEnumerator.b("䐶䰸嘺ᴼ缾灀獂敄畆硈絊経罎煐捒", num)
		};
		spr\u1B7A.ᡄ = RecordTableEnumerator.b("䀶倸唺夼倾㙀ᝂ⁄㽆㵈歊ᙌ㑎慐⹒ࡔ", num);
		spr\u1B7A.ᡅ = new string[]
		{
			RecordTableEnumerator.b("制吸䬺䤼䘾ɀ♂⥄⭆ᭈ⹊⭌⩎⍐㙒㭔㑖㱘", num),
			RecordTableEnumerator.b("制伸娺儼稾㍀ㅂ⩄㕆", num),
			RecordTableEnumerator.b("儶嘸䤺值䨾ⵀ≂", num),
			RecordTableEnumerator.b("夶䰸嘺弼娾㍀၂ㅄ⡆㭈⹊⥌\u0e4e≐ݒご⽖ⵘ", num),
			RecordTableEnumerator.b("儶嘸䤺值䨾ⵀ≂ᝄ♆❈ⱊ⡌", num),
			RecordTableEnumerator.b("䌶丸吺礼嘾♀⩂ㅄፆⱈ㍊㥌ᙎ㑐㉒❔", num),
			RecordTableEnumerator.b("䈶圸场刼尾⩀♂⅄ņ♈㥊⁌㩎㵐㉒", num)
		};
		spr\u1B7A.ᡆ = new char[] { '\n', '\r', '\t' };
	}

	// Token: 0x04001E61 RID: 7777
	private const int ᜀ = 8000;

	// Token: 0x04001E62 RID: 7778
	public const string ᜁ = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\" ?>";

	// Token: 0x04001E63 RID: 7779
	public const string ᜂ = "http://schemas.openxmlformats.org/package/2006/content-types";

	// Token: 0x04001E64 RID: 7780
	public const string ᜃ = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/hyperlink";

	// Token: 0x04001E65 RID: 7781
	public const string ᜄ = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

	// Token: 0x04001E66 RID: 7782
	public const string ᜅ = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

	// Token: 0x04001E67 RID: 7783
	public const string ᜆ = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet";

	// Token: 0x04001E68 RID: 7784
	public const string ᜇ = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/chartsheet";

	// Token: 0x04001E69 RID: 7785
	public const string ᜈ = "http://schemas.openxmlformats.org/officeDocument/2006/extended-properties";

	// Token: 0x04001E6A RID: 7786
	public const string ᜉ = "http://schemas.openxmlformats.org/package/2006/metadata/core-properties";

	// Token: 0x04001E6B RID: 7787
	public const string ᜊ = "http://schemas.microsoft.com/office/spreadsheetml/2009/9/main";

	// Token: 0x04001E6C RID: 7788
	public const string ᜋ = "{E15A36E0-9728-4e99-A89B-3F7291B0FE68}";

	// Token: 0x04001E6D RID: 7789
	public const string ᜌ = "http://schemas.microsoft.com/office/excel/2006/main";

	// Token: 0x04001E6E RID: 7790
	public const string ᜍ = "{05C60535-1F16-4fd2-B633-F4F36F0B64E0}";

	// Token: 0x04001E6F RID: 7791
	public const string ᜎ = "mc";

	// Token: 0x04001E70 RID: 7792
	public const string ᜏ = "http://schemas.openxmlformats.org/markup-compatibility/2006";

	// Token: 0x04001E71 RID: 7793
	public const string ᜐ = "cp";

	// Token: 0x04001E72 RID: 7794
	public const string ᜑ = "http://purl.org/dc/elements/1.1/";

	// Token: 0x04001E73 RID: 7795
	public const string \u1712 = "dc";

	// Token: 0x04001E74 RID: 7796
	public const string \u1713 = "http://purl.org/dc/terms/";

	// Token: 0x04001E75 RID: 7797
	public const string \u1714 = "dcterms";

	// Token: 0x04001E76 RID: 7798
	public const string \u1715 = "http://purl.org/dc/dcmitype/";

	// Token: 0x04001E77 RID: 7799
	public const string \u1716 = "dcmitype";

	// Token: 0x04001E78 RID: 7800
	public const string \u1717 = "http://www.w3.org/2001/XMLSchema-instance";

	// Token: 0x04001E79 RID: 7801
	public const string \u1718 = "xsi";

	// Token: 0x04001E7A RID: 7802
	public const string \u1719 = "http://schemas.openxmlformats.org/officeDocument/2006/custom-properties";

	// Token: 0x04001E7B RID: 7803
	public const string \u171A = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes";

	// Token: 0x04001E7C RID: 7804
	public const string \u171B = "application/vnd.openxmlformats-officedocument.oleObject";

	// Token: 0x04001E7D RID: 7805
	public const string \u171C = "bin";

	// Token: 0x04001E7E RID: 7806
	public const string \u171D = "vt";

	// Token: 0x04001E7F RID: 7807
	public const string \u171E = "r";

	// Token: 0x04001E80 RID: 7808
	public const string ᜟ = "x14";

	// Token: 0x04001E81 RID: 7809
	public const string ᜠ = "xm";

	// Token: 0x04001E82 RID: 7810
	public const string ᜡ = "Types";

	// Token: 0x04001E83 RID: 7811
	public const string ᜢ = "Extension";

	// Token: 0x04001E84 RID: 7812
	public const string ᜣ = "Default";

	// Token: 0x04001E85 RID: 7813
	public const string ᜤ = "ContentType";

	// Token: 0x04001E86 RID: 7814
	public const string ᜥ = "Override";

	// Token: 0x04001E87 RID: 7815
	public const string ᜦ = "PartName";

	// Token: 0x04001E88 RID: 7816
	public const string ᜧ = "workbook";

	// Token: 0x04001E89 RID: 7817
	public const string ᜨ = "sheets";

	// Token: 0x04001E8A RID: 7818
	public const string ᜩ = "sheet";

	// Token: 0x04001E8B RID: 7819
	public const string ᜪ = "name";

	// Token: 0x04001E8C RID: 7820
	public const string ᜫ = "sheetId";

	// Token: 0x04001E8D RID: 7821
	public const string ᜬ = "id";

	// Token: 0x04001E8E RID: 7822
	public const string ᜭ = "Id";

	// Token: 0x04001E8F RID: 7823
	public const string ᜮ = "state";

	// Token: 0x04001E90 RID: 7824
	public const string ᜯ = "calcPr";

	// Token: 0x04001E91 RID: 7825
	public const string ᜰ = "calcId";

	// Token: 0x04001E92 RID: 7826
	public const string ᜱ = "tabSelected";

	// Token: 0x04001E93 RID: 7827
	public const string \u1732 = "hidden";

	// Token: 0x04001E94 RID: 7828
	public const string \u1733 = "veryHidden";

	// Token: 0x04001E95 RID: 7829
	public const string \u1734 = "visible";

	// Token: 0x04001E96 RID: 7830
	public const string \u1735 = "Relationships";

	// Token: 0x04001E97 RID: 7831
	public const string \u1736 = "Relationship";

	// Token: 0x04001E98 RID: 7832
	public const string \u1737 = "Type";

	// Token: 0x04001E99 RID: 7833
	public const string \u1738 = "Target";

	// Token: 0x04001E9A RID: 7834
	public const string \u1739 = "TargetMode";

	// Token: 0x04001E9B RID: 7835
	public const string \u173A = "External";

	// Token: 0x04001E9C RID: 7836
	public const string \u173B = "mergeCells";

	// Token: 0x04001E9D RID: 7837
	public const string \u173C = "count";

	// Token: 0x04001E9E RID: 7838
	public const string \u173D = "mergeCell";

	// Token: 0x04001E9F RID: 7839
	public const string \u173E = "ref";

	// Token: 0x04001EA0 RID: 7840
	public const string \u173F = "definedNames";

	// Token: 0x04001EA1 RID: 7841
	public const string ᝀ = "definedName";

	// Token: 0x04001EA2 RID: 7842
	public const string ᝁ = "name";

	// Token: 0x04001EA3 RID: 7843
	public const string ᝂ = "localSheetId";

	// Token: 0x04001EA4 RID: 7844
	public const string ᝃ = "styleSheet";

	// Token: 0x04001EA5 RID: 7845
	public const string ᝄ = "fonts";

	// Token: 0x04001EA6 RID: 7846
	public const string ᝅ = "font";

	// Token: 0x04001EA7 RID: 7847
	public const string ᝆ = "b";

	// Token: 0x04001EA8 RID: 7848
	public const string ᝇ = "i";

	// Token: 0x04001EA9 RID: 7849
	public const string ᝈ = "u";

	// Token: 0x04001EAA RID: 7850
	public const string ᝉ = "val";

	// Token: 0x04001EAB RID: 7851
	public const string ᝊ = "sz";

	// Token: 0x04001EAC RID: 7852
	public const string ᝋ = "strike";

	// Token: 0x04001EAD RID: 7853
	public const string ᝌ = "name";

	// Token: 0x04001EAE RID: 7854
	public const string ᝍ = "color";

	// Token: 0x04001EAF RID: 7855
	public const string ᝎ = "indexed";

	// Token: 0x04001EB0 RID: 7856
	public const string ᝏ = "theme";

	// Token: 0x04001EB1 RID: 7857
	public const string ᝐ = "tint";

	// Token: 0x04001EB2 RID: 7858
	public const string ᝑ = "rgb";

	// Token: 0x04001EB3 RID: 7859
	public const string \u1752 = "indexedColors";

	// Token: 0x04001EB4 RID: 7860
	public const string \u1753 = "colors";

	// Token: 0x04001EB5 RID: 7861
	public const string \u1754 = "rgbColor";

	// Token: 0x04001EB6 RID: 7862
	public const string \u1755 = "shadow";

	// Token: 0x04001EB7 RID: 7863
	public const string \u1756 = "vertAlign";

	// Token: 0x04001EB8 RID: 7864
	public const string \u1757 = "family";

	// Token: 0x04001EB9 RID: 7865
	public const string \u1758 = "charset";

	// Token: 0x04001EBA RID: 7866
	public const string \u1759 = "numFmts";

	// Token: 0x04001EBB RID: 7867
	public const string \u175A = "numFmt";

	// Token: 0x04001EBC RID: 7868
	public const string \u175B = "numFmtId";

	// Token: 0x04001EBD RID: 7869
	public const string \u175C = "formatCode";

	// Token: 0x04001EBE RID: 7870
	public const string \u175D = "fills";

	// Token: 0x04001EBF RID: 7871
	public const string \u175E = "fill";

	// Token: 0x04001EC0 RID: 7872
	public const string \u175F = "patternFill";

	// Token: 0x04001EC1 RID: 7873
	public const string ᝠ = "gradientFill";

	// Token: 0x04001EC2 RID: 7874
	public const string ᝡ = "type";

	// Token: 0x04001EC3 RID: 7875
	public const string ᝢ = "linear";

	// Token: 0x04001EC4 RID: 7876
	public const string ᝣ = "path";

	// Token: 0x04001EC5 RID: 7877
	public const string ᝤ = "degree";

	// Token: 0x04001EC6 RID: 7878
	public const string ᝥ = "bottom";

	// Token: 0x04001EC7 RID: 7879
	public const string ᝦ = "left";

	// Token: 0x04001EC8 RID: 7880
	public const string ᝧ = "right";

	// Token: 0x04001EC9 RID: 7881
	public const string ᝨ = "top";

	// Token: 0x04001ECA RID: 7882
	public const string ᝩ = "stop";

	// Token: 0x04001ECB RID: 7883
	public const string ᝪ = "position";

	// Token: 0x04001ECC RID: 7884
	public const string ᝫ = "patternType";

	// Token: 0x04001ECD RID: 7885
	public const string ᝬ = "bgColor";

	// Token: 0x04001ECE RID: 7886
	public const string \u176D = "fgColor";

	// Token: 0x04001ECF RID: 7887
	public const string ᝮ = "borders";

	// Token: 0x04001ED0 RID: 7888
	public const string ᝯ = "border";

	// Token: 0x04001ED1 RID: 7889
	public const string ᝰ = "style";

	// Token: 0x04001ED2 RID: 7890
	public const string \u1771 = "color";

	// Token: 0x04001ED3 RID: 7891
	public const string \u1772 = "worksheet";

	// Token: 0x04001ED4 RID: 7892
	public const string \u1773 = "dimension";

	// Token: 0x04001ED5 RID: 7893
	public const string \u1774 = "sheetData";

	// Token: 0x04001ED6 RID: 7894
	public const string \u1775 = "c";

	// Token: 0x04001ED7 RID: 7895
	public const string \u1776 = "cm";

	// Token: 0x04001ED8 RID: 7896
	public const string \u1777 = "ph";

	// Token: 0x04001ED9 RID: 7897
	public const string \u1778 = "r";

	// Token: 0x04001EDA RID: 7898
	public const string \u1779 = "s";

	// Token: 0x04001EDB RID: 7899
	public const string \u177A = "t";

	// Token: 0x04001EDC RID: 7900
	public const string \u177B = "vm";

	// Token: 0x04001EDD RID: 7901
	public const string \u177C = "f";

	// Token: 0x04001EDE RID: 7902
	public const string \u177D = "v";

	// Token: 0x04001EDF RID: 7903
	public const string \u177E = "is";

	// Token: 0x04001EE0 RID: 7904
	public const string \u177F = "rPr";

	// Token: 0x04001EE1 RID: 7905
	public const string ក = "rFont";

	// Token: 0x04001EE2 RID: 7906
	public const string ខ = "cols";

	// Token: 0x04001EE3 RID: 7907
	public const string គ = "col";

	// Token: 0x04001EE4 RID: 7908
	public const string ឃ = "min";

	// Token: 0x04001EE5 RID: 7909
	public const string ង = "max";

	// Token: 0x04001EE6 RID: 7910
	public const string ច = "width";

	// Token: 0x04001EE7 RID: 7911
	public const string ឆ = "style";

	// Token: 0x04001EE8 RID: 7912
	public const string ជ = "customWidth";

	// Token: 0x04001EE9 RID: 7913
	public const string ឈ = "bestFit";

	// Token: 0x04001EEA RID: 7914
	public const string ញ = "row";

	// Token: 0x04001EEB RID: 7915
	public const string ដ = "r";

	// Token: 0x04001EEC RID: 7916
	public const string ឋ = "ht";

	// Token: 0x04001EED RID: 7917
	public const string ឌ = "hidden";

	// Token: 0x04001EEE RID: 7918
	public const string ឍ = "customFormat";

	// Token: 0x04001EEF RID: 7919
	public const string ណ = "customHeight";

	// Token: 0x04001EF0 RID: 7920
	public const string ត = "collapsed";

	// Token: 0x04001EF1 RID: 7921
	public const string ថ = "outlineLevel";

	// Token: 0x04001EF2 RID: 7922
	public const string ទ = "thickBot";

	// Token: 0x04001EF3 RID: 7923
	public const string ធ = "thickTop";

	// Token: 0x04001EF4 RID: 7924
	public const string ន = "t";

	// Token: 0x04001EF5 RID: 7925
	public const string ប = "aca";

	// Token: 0x04001EF6 RID: 7926
	public const string ផ = "si";

	// Token: 0x04001EF7 RID: 7927
	public const string ព = "ref";

	// Token: 0x04001EF8 RID: 7928
	public const string ភ = "authors";

	// Token: 0x04001EF9 RID: 7929
	public const string ម = "author";

	// Token: 0x04001EFA RID: 7930
	public const string យ = "commentList";

	// Token: 0x04001EFB RID: 7931
	public const string រ = "comment";

	// Token: 0x04001EFC RID: 7932
	public const string ល = "text";

	// Token: 0x04001EFD RID: 7933
	public const string វ = "comments";

	// Token: 0x04001EFE RID: 7934
	public const string ឝ = "authorId";

	// Token: 0x04001EFF RID: 7935
	public const string ឞ = "n";

	// Token: 0x04001F00 RID: 7936
	public const string ស = "cellStyleXfs";

	// Token: 0x04001F01 RID: 7937
	public const string ហ = "cellXfs";

	// Token: 0x04001F02 RID: 7938
	public const string ឡ = "dxfs";

	// Token: 0x04001F03 RID: 7939
	public const string អ = "tableStyles";

	// Token: 0x04001F04 RID: 7940
	public const string ឣ = "xf";

	// Token: 0x04001F05 RID: 7941
	public const string ឤ = "fontId";

	// Token: 0x04001F06 RID: 7942
	public const string ឥ = "fillId";

	// Token: 0x04001F07 RID: 7943
	public const string ឦ = "borderId";

	// Token: 0x04001F08 RID: 7944
	public const string ឧ = "xfId";

	// Token: 0x04001F09 RID: 7945
	public const string ឨ = "cellStyles";

	// Token: 0x04001F0A RID: 7946
	public const string ឩ = "cellStyle";

	// Token: 0x04001F0B RID: 7947
	public const string ឪ = "builtinId";

	// Token: 0x04001F0C RID: 7948
	public const string ឫ = "iLevel";

	// Token: 0x04001F0D RID: 7949
	public const string ឬ = "applyAlignment";

	// Token: 0x04001F0E RID: 7950
	public const string ឭ = "applyBorder";

	// Token: 0x04001F0F RID: 7951
	public const string ឮ = "applyFont";

	// Token: 0x04001F10 RID: 7952
	public const string ឯ = "applyNumberFormat";

	// Token: 0x04001F11 RID: 7953
	public const string ឰ = "applyFill";

	// Token: 0x04001F12 RID: 7954
	public const string ឱ = "applyProtection";

	// Token: 0x04001F13 RID: 7955
	public const string ឲ = "alignment";

	// Token: 0x04001F14 RID: 7956
	public const string ឳ = "protection";

	// Token: 0x04001F15 RID: 7957
	public const string \u17B4 = "indent";

	// Token: 0x04001F16 RID: 7958
	public const string \u17B5 = "horizontal";

	// Token: 0x04001F17 RID: 7959
	public const string \u17B6 = "justifyLastLine";

	// Token: 0x04001F18 RID: 7960
	public const string \u17B7 = "readingOrder";

	// Token: 0x04001F19 RID: 7961
	public const string \u17B8 = "shrinkToFit";

	// Token: 0x04001F1A RID: 7962
	public const string \u17B9 = "textRotation";

	// Token: 0x04001F1B RID: 7963
	public const string \u17BA = "wrapText";

	// Token: 0x04001F1C RID: 7964
	public const string \u17BB = "vertical";

	// Token: 0x04001F1D RID: 7965
	public const string \u17BC = "hidden";

	// Token: 0x04001F1E RID: 7966
	public const string \u17BD = "locked";

	// Token: 0x04001F1F RID: 7967
	public const bool \u17BE = false;

	// Token: 0x04001F20 RID: 7968
	public const bool \u17BF = true;

	// Token: 0x04001F21 RID: 7969
	public const string \u17C0 = "quotePrefix";

	// Token: 0x04001F22 RID: 7970
	public const string \u17C1 = "diagonalDown";

	// Token: 0x04001F23 RID: 7971
	public const string \u17C2 = "diagonalUp";

	// Token: 0x04001F24 RID: 7972
	public const string \u17C3 = "sst";

	// Token: 0x04001F25 RID: 7973
	public const string \u17C4 = "uniqueCount";

	// Token: 0x04001F26 RID: 7974
	public const string \u17C5 = "si";

	// Token: 0x04001F27 RID: 7975
	public const string \u17C6 = "t";

	// Token: 0x04001F28 RID: 7976
	public const string \u17C7 = "r";

	// Token: 0x04001F29 RID: 7977
	public const string \u17C8 = "root";

	// Token: 0x04001F2A RID: 7978
	public const string \u17C9 = "space";

	// Token: 0x04001F2B RID: 7979
	public const string \u17CA = "xml";

	// Token: 0x04001F2C RID: 7980
	public const string \u17CB = "preserve";

	// Token: 0x04001F2D RID: 7981
	private const string \u17CC = "n";

	// Token: 0x04001F2E RID: 7982
	private const string \u17CD = "s";

	// Token: 0x04001F2F RID: 7983
	private const string \u17CE = "b";

	// Token: 0x04001F30 RID: 7984
	private const string \u17CF = "e";

	// Token: 0x04001F31 RID: 7985
	private const string \u17D0 = "str";

	// Token: 0x04001F32 RID: 7986
	private const string \u17D1 = "inlineStr";

	// Token: 0x04001F33 RID: 7987
	public const string \u17D2 = "theme";

	// Token: 0x04001F34 RID: 7988
	public const string \u17D3 = "themeElements";

	// Token: 0x04001F35 RID: 7989
	public const string \u17D4 = "clrScheme";

	// Token: 0x04001F36 RID: 7990
	public const string \u17D5 = "val";

	// Token: 0x04001F37 RID: 7991
	public const string \u17D6 = "sysClr";

	// Token: 0x04001F38 RID: 7992
	public const string \u17D7 = "val";

	// Token: 0x04001F39 RID: 7993
	public const string \u17D8 = "lastClr";

	// Token: 0x04001F3A RID: 7994
	public const string \u17D9 = "dxf";

	// Token: 0x04001F3B RID: 7995
	public const string \u17DA = "phoneticPr";

	// Token: 0x04001F3C RID: 7996
	public const string \u17DB = "phonetic";

	// Token: 0x04001F3D RID: 7997
	public const string ៜ = "hyperlinks";

	// Token: 0x04001F3E RID: 7998
	public const string \u17DD = "hyperlink";

	// Token: 0x04001F3F RID: 7999
	public const string \u17DE = "display";

	// Token: 0x04001F40 RID: 8000
	public const string \u17DF = "id";

	// Token: 0x04001F41 RID: 8001
	public const string ០ = "location";

	// Token: 0x04001F42 RID: 8002
	public const string ១ = "ref";

	// Token: 0x04001F43 RID: 8003
	public const string ២ = "tooltip";

	// Token: 0x04001F44 RID: 8004
	public const string ៣ = "sheetPr";

	// Token: 0x04001F45 RID: 8005
	public const string ៤ = "pageSetUpPr";

	// Token: 0x04001F46 RID: 8006
	public const string ៥ = "fitToPage";

	// Token: 0x04001F47 RID: 8007
	public const string ៦ = "tabColor";

	// Token: 0x04001F48 RID: 8008
	public const string ៧ = "outlinePr";

	// Token: 0x04001F49 RID: 8009
	public const string ៨ = "summaryBelow";

	// Token: 0x04001F4A RID: 8010
	public const string ៩ = "summaryRight";

	// Token: 0x04001F4B RID: 8011
	public const string \u17EA = "picture";

	// Token: 0x04001F4C RID: 8012
	public const string \u17EB = "file:///";

	// Token: 0x04001F4D RID: 8013
	public const string \u17EC = "http://";

	// Token: 0x04001F4E RID: 8014
	public const string \u17ED = "sheetFormatPr";

	// Token: 0x04001F4F RID: 8015
	public const string \u17EE = "zeroHeight";

	// Token: 0x04001F50 RID: 8016
	public const string \u17EF = "defaultRowHeight";

	// Token: 0x04001F51 RID: 8017
	public const string \u17F0 = "defaultColWidth";

	// Token: 0x04001F52 RID: 8018
	public const string \u17F1 = "baseColWidth";

	// Token: 0x04001F53 RID: 8019
	public const string \u17F2 = "thickBottom";

	// Token: 0x04001F54 RID: 8020
	public const string \u17F3 = "thickTop";

	// Token: 0x04001F55 RID: 8021
	public const string \u17F4 = "outlineLevelCol";

	// Token: 0x04001F56 RID: 8022
	public const string \u17F5 = "outlineLevelRow";

	// Token: 0x04001F57 RID: 8023
	public const string \u17F6 = "bookViews";

	// Token: 0x04001F58 RID: 8024
	public const string \u17F7 = "workbookView";

	// Token: 0x04001F59 RID: 8025
	public const string \u17F8 = "activeTab";

	// Token: 0x04001F5A RID: 8026
	public const string \u17F9 = "autoFilterDateGrouping";

	// Token: 0x04001F5B RID: 8027
	public const string \u17FA = "firstSheet";

	// Token: 0x04001F5C RID: 8028
	public const string \u17FB = "minimized";

	// Token: 0x04001F5D RID: 8029
	public const string \u17FC = "showHorizontalScroll";

	// Token: 0x04001F5E RID: 8030
	public const string \u17FD = "showSheetTabs";

	// Token: 0x04001F5F RID: 8031
	public const string \u17FE = "showVerticalScroll";

	// Token: 0x04001F60 RID: 8032
	public const string \u17FF = "tabRatio";

	// Token: 0x04001F61 RID: 8033
	public const string \u1800 = "visibility";

	// Token: 0x04001F62 RID: 8034
	public const string \u1801 = "windowHeight";

	// Token: 0x04001F63 RID: 8035
	public const string \u1802 = "windowWidth";

	// Token: 0x04001F64 RID: 8036
	public const string \u1803 = "xWindow";

	// Token: 0x04001F65 RID: 8037
	public const string \u1804 = "yWindow";

	// Token: 0x04001F66 RID: 8038
	public const string \u1805 = "rowBreaks";

	// Token: 0x04001F67 RID: 8039
	public const string \u1806 = "colBreaks";

	// Token: 0x04001F68 RID: 8040
	public const string \u1807 = "count";

	// Token: 0x04001F69 RID: 8041
	public const string \u1808 = "manualBreakCount";

	// Token: 0x04001F6A RID: 8042
	public const string \u1809 = "brk";

	// Token: 0x04001F6B RID: 8043
	public const string \u180A = "id";

	// Token: 0x04001F6C RID: 8044
	public const string \u180B = "man";

	// Token: 0x04001F6D RID: 8045
	public const string \u180C = "max";

	// Token: 0x04001F6E RID: 8046
	public const string \u180D = "min";

	// Token: 0x04001F6F RID: 8047
	public const string \u180E = "sheetViews";

	// Token: 0x04001F70 RID: 8048
	public const string \u180F = "sheetView";

	// Token: 0x04001F71 RID: 8049
	public const string ᠐ = "showZeros";

	// Token: 0x04001F72 RID: 8050
	public const string ᠑ = "workbookViewId";

	// Token: 0x04001F73 RID: 8051
	public const string ᠒ = "zoomScale";

	// Token: 0x04001F74 RID: 8052
	public const string ᠓ = "zoomScaleNormal";

	// Token: 0x04001F75 RID: 8053
	public const string ᠔ = "zoomScaleSheetLayoutView";

	// Token: 0x04001F76 RID: 8054
	public const string ᠕ = "zoomScalePageLayoutView";

	// Token: 0x04001F77 RID: 8055
	public const string ᠖ = "view";

	// Token: 0x04001F78 RID: 8056
	public const string ᠗ = "pageLayout";

	// Token: 0x04001F79 RID: 8057
	public const string ᠘ = "pageBreakPreview";

	// Token: 0x04001F7A RID: 8058
	public const string ᠙ = "normal";

	// Token: 0x04001F7B RID: 8059
	public const string \u181A = "1";

	// Token: 0x04001F7C RID: 8060
	public const string \u181B = "0";

	// Token: 0x04001F7D RID: 8061
	public const string \u181C = "column";

	// Token: 0x04001F7E RID: 8062
	public const string \u181D = "stacked";

	// Token: 0x04001F7F RID: 8063
	public const string \u181E = "gap";

	// Token: 0x04001F80 RID: 8064
	public const string \u181F = "zero";

	// Token: 0x04001F81 RID: 8065
	public const string ᠠ = "span";

	// Token: 0x04001F82 RID: 8066
	public const string ᠡ = "custom";

	// Token: 0x04001F83 RID: 8067
	public const string ᠢ = "group";

	// Token: 0x04001F84 RID: 8068
	public const string ᠣ = "showGridLines";

	// Token: 0x04001F85 RID: 8069
	public const string ᠤ = "rightToLeft";

	// Token: 0x04001F86 RID: 8070
	public const string ᠥ = "defaultGridColor";

	// Token: 0x04001F87 RID: 8071
	public const string ᠦ = "colorId";

	// Token: 0x04001F88 RID: 8072
	public const string ᠧ = "customProperties";

	// Token: 0x04001F89 RID: 8073
	public const string ᠨ = "customPr";

	// Token: 0x04001F8A RID: 8074
	public const string ᠩ = "ignoredErrors";

	// Token: 0x04001F8B RID: 8075
	public const string ᠪ = "ignoredError";

	// Token: 0x04001F8C RID: 8076
	public const string ᠫ = "OLEUPDATE_ONCALL";

	// Token: 0x04001F8D RID: 8077
	public const string ᠬ = "OLEUPDATE_ALWAYS";

	// Token: 0x04001F8E RID: 8078
	public const string ᠭ = "sqref";

	// Token: 0x04001F8F RID: 8079
	public const string ᠮ = "fileVersion";

	// Token: 0x04001F90 RID: 8080
	public const string ᠯ = "rupBuild";

	// Token: 0x04001F91 RID: 8081
	public const string ᠰ = "lastEdited";

	// Token: 0x04001F92 RID: 8082
	public const string ᠱ = "lowestEdited";

	// Token: 0x04001F93 RID: 8083
	public const string ᠲ = "workbookPr";

	// Token: 0x04001F94 RID: 8084
	public const string ᠳ = "date1904";

	// Token: 0x04001F95 RID: 8085
	public const string ᠴ = "fullPrecision";

	// Token: 0x04001F96 RID: 8086
	public const string ᠵ = "appName";

	// Token: 0x04001F97 RID: 8087
	public const string ᠶ = "xl";

	// Token: 0x04001F98 RID: 8088
	private const string ᠷ = "windowProtection";

	// Token: 0x04001F99 RID: 8089
	public const string ᠸ = "functionGroups";

	// Token: 0x04001F9A RID: 8090
	public const string ᠹ = "codeName";

	// Token: 0x04001F9B RID: 8091
	private const string ᠺ = "spans";

	// Token: 0x04001F9C RID: 8092
	public const string ᠻ = "extLst";

	// Token: 0x04001F9D RID: 8093
	public const string ᠼ = "ext";

	// Token: 0x04001F9E RID: 8094
	public const string ᠽ = "ca";

	// Token: 0x04001F9F RID: 8095
	private const int ᠾ = 32;

	// Token: 0x04001FA0 RID: 8096
	public const string ᠿ = "transitionEvaluation";

	// Token: 0x04001FA1 RID: 8097
	public const string ᡀ = "showRowColHeaders";

	// Token: 0x04001FA2 RID: 8098
	private const string ᡁ = "12.0000";

	// Token: 0x04001FA3 RID: 8099
	public static IgnoreErrorType[] ᡂ;

	// Token: 0x04001FA4 RID: 8100
	private static string[] \u1843;

	// Token: 0x04001FA5 RID: 8101
	private static string ᡄ;

	// Token: 0x04001FA6 RID: 8102
	public static string[] ᡅ;

	// Token: 0x04001FA7 RID: 8103
	private static readonly char[] ᡆ;

	// Token: 0x04001FA8 RID: 8104
	private XlsWorkbook ᡇ;

	// Token: 0x04001FA9 RID: 8105
	private FormulaUtil ᡈ;

	// Token: 0x04001FAA RID: 8106
	private RecordExtractor ᡉ;

	// Token: 0x04001FAB RID: 8107
	private Dictionary<int, spr\u2175> ᡊ;

	// Token: 0x04001FAC RID: 8108
	private Dictionary<int, spr\u2175> ᡋ;

	// Token: 0x04001FAD RID: 8109
	private Dictionary<Type, spr\u2175> ᡌ;

	// Token: 0x04001FAE RID: 8110
	private List<Stream> ᡍ;

	// Token: 0x04001FAF RID: 8111
	private XlsWorksheet ᡎ;

	// Token: 0x02000469 RID: 1129
	public enum CellType
	{
		// Token: 0x04001FB1 RID: 8113
		b,
		// Token: 0x04001FB2 RID: 8114
		e,
		// Token: 0x04001FB3 RID: 8115
		inlineStr,
		// Token: 0x04001FB4 RID: 8116
		n,
		// Token: 0x04001FB5 RID: 8117
		s,
		// Token: 0x04001FB6 RID: 8118
		str
	}

	// Token: 0x0200046A RID: 1130
	public enum FormulaType
	{
		// Token: 0x04001FB8 RID: 8120
		array,
		// Token: 0x04001FB9 RID: 8121
		dataTable,
		// Token: 0x04001FBA RID: 8122
		normal,
		// Token: 0x04001FBB RID: 8123
		shared
	}

	// Token: 0x0200046B RID: 1131
	// (Invoke) Token: 0x06004572 RID: 17778
	private delegate void ᜀ(XmlWriter A_0, string A_1, SheetProtectionType A_2, bool A_3, SheetProtectionType A_4);
}
