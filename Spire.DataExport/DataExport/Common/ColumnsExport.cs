using System;
using System.Collections;
using System.Data;
using System.Globalization;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using Spire.DataExport.CollectionEditors;
using Spire.DataExport.Collections;
using Spire.DataExport.DBF;
using Spire.DataExport.Delegates;
using Spire.DataExport.ResourceMgr;

namespace Spire.DataExport.Common
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x02000164 RID: 356
	public class ColumnsExport : CollectionBase
	{
		// Token: 0x06000936 RID: 2358 RVA: 0x0005B84C File Offset: 0x0005A84C
		public ColumnsExport(object Holder, NormalFunc NormalFunc)
		{
			this.ᜀ = Holder;
			this.\u1712 = NormalFunc;
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0005B878 File Offset: 0x0005A878
		private void ᜀ()
		{
			int num = 17;
			for (;;)
			{
				PropertyInfo propertyInfo = this.ᜀ.GetType().GetProperty(HyperlinksCollectionEditor.b("測䀮崰䘲場夶䨸", num));
				int num2 = 16;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_01FC;
					case 1:
						if (propertyInfo != null)
						{
							num2 = 19;
							continue;
						}
						goto IL_04E7;
					case 2:
						goto IL_0669;
					case 3:
						goto IL_0527;
					case 4:
						if (propertyInfo != null)
						{
							num2 = 24;
							continue;
						}
						goto IL_0154;
					case 5:
						if (propertyInfo != null)
						{
							num2 = 47;
							continue;
						}
						goto IL_0435;
					case 6:
						this.ᜍ = (StringListCollection)propertyInfo.GetValue(this.ᜀ, null);
						num2 = 42;
						continue;
					case 7:
						this.ᜄ = (IDbCommand)propertyInfo.GetValue(this.ᜀ, null);
						num2 = 27;
						continue;
					case 8:
						goto IL_04A7;
					case 9:
						goto IL_0739;
					case 10:
						this.ᜇ = (FormatsExport)propertyInfo.GetValue(this.ᜀ, null);
						num2 = 3;
						continue;
					case 11:
						return;
					case 12:
						if (propertyInfo != null)
						{
							num2 = 17;
							continue;
						}
						goto IL_0114;
					case 13:
						if (propertyInfo != null)
						{
							num2 = 23;
							continue;
						}
						goto IL_01FC;
					case 14:
						goto IL_0435;
					case 15:
						if (propertyInfo != null)
						{
							num2 = 28;
							continue;
						}
						goto IL_04A7;
					case 16:
						if (propertyInfo != null)
						{
							num2 = 26;
							continue;
						}
						goto IL_06D1;
					case 17:
						this.ᜌ = (StringListCollection)propertyInfo.GetValue(this.ᜀ, null);
						num2 = 37;
						continue;
					case 18:
						if (propertyInfo != null)
						{
							num2 = 7;
							continue;
						}
						goto IL_03D0;
					case 19:
						this.ᜈ = (bool)propertyInfo.GetValue(this.ᜀ, null);
						num2 = 40;
						continue;
					case 20:
						this.ᜉ = (StringListCollection)propertyInfo.GetValue(this.ᜀ, null);
						num2 = 2;
						continue;
					case 21:
						this.ᜑ = (CultureInfo)propertyInfo.GetValue(this.ᜀ, null);
						num2 = 11;
						continue;
					case 22:
						if (propertyInfo != null)
						{
							num2 = 21;
							continue;
						}
						return;
					case 23:
						this.ᜃ = (ExportSource)propertyInfo.GetValue(this.ᜀ, null);
						num2 = 0;
						continue;
					case 24:
						this.ᜊ = (StringListCollection)propertyInfo.GetValue(this.ᜀ, null);
						num2 = 41;
						continue;
					case 25:
						if (propertyInfo != null)
						{
							num2 = 20;
							continue;
						}
						goto IL_0669;
					case 26:
						this.ᜂ = (StringListCollection)propertyInfo.GetValue(this.ᜀ, null);
						num2 = 30;
						continue;
					case 27:
						goto IL_03D0;
					case 28:
						this.ᜏ = (int)propertyInfo.GetValue(this.ᜀ, null);
						num2 = 8;
						continue;
					case 29:
						goto IL_01BC;
					case 30:
						goto IL_06D1;
					case 31:
						this.ᜋ = (StringListCollection)propertyInfo.GetValue(this.ᜀ, null);
						num2 = 43;
						continue;
					case 32:
						goto IL_02BC;
					case 33:
						if (propertyInfo != null)
						{
							num2 = 31;
							continue;
						}
						goto IL_0564;
					case 34:
						if (propertyInfo != null)
						{
							num2 = 36;
							continue;
						}
						goto IL_01BC;
					case 35:
						if (propertyInfo != null)
						{
							num2 = 10;
							continue;
						}
						goto IL_0527;
					case 36:
						this.ᜐ = (int)propertyInfo.GetValue(this.ᜀ, null);
						num2 = 29;
						continue;
					case 37:
						goto IL_0114;
					case 38:
						goto IL_0264;
					case 39:
						if (propertyInfo != null)
						{
							num2 = 6;
							continue;
						}
						goto IL_0318;
					case 40:
						goto IL_04E7;
					case 41:
						if (true)
						{
						}
						goto IL_0154;
					case 42:
						goto IL_0318;
					case 43:
						goto IL_0564;
					case 44:
						if (propertyInfo != null)
						{
							num2 = 38;
							continue;
						}
						goto IL_0739;
					case 45:
						if (propertyInfo != null)
						{
							num2 = 46;
							continue;
						}
						goto IL_02BC;
					case 46:
						this.ᜅ = (DataTable)propertyInfo.GetValue(this.ᜀ, null);
						num2 = 32;
						continue;
					case 47:
						this.ᜆ = (ListView)propertyInfo.GetValue(this.ᜀ, null);
						num2 = 14;
						continue;
					}
					break;
					IL_0114:
					propertyInfo = this.ᜀ.GetType().GetProperty(HyperlinksCollectionEditor.b("縬䐮堰䌲朴堶丸䠺", num));
					num2 = 15;
					continue;
					IL_0154:
					propertyInfo = this.ᜀ.GetType().GetProperty(HyperlinksCollectionEditor.b("礬䘮䔰弲倴䐶", num));
					num2 = 33;
					continue;
					IL_01BC:
					propertyInfo = this.ᜀ.GetType().GetProperty(HyperlinksCollectionEditor.b("測䀮崰䘲場夶䨸眺堼儾♀㝂ⵄ", num));
					num2 = 39;
					continue;
					IL_01FC:
					propertyInfo = this.ᜀ.GetType().GetProperty(HyperlinksCollectionEditor.b("縬縮細瀲娴娶吸娺匼嬾", num));
					num2 = 18;
					continue;
					IL_0264:
					this.ᜎ = (StringListCollection)propertyInfo.GetValue(this.ᜀ, null);
					num2 = 9;
					continue;
					IL_02BC:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0264;
					default:
						if (false)
						{
						}
						propertyInfo = this.ᜀ.GetType().GetProperty(HyperlinksCollectionEditor.b("愬䘮䈰䜲挴帶尸䰺", num));
						num2 = 5;
						continue;
					}
					IL_0318:
					propertyInfo = this.ᜀ.GetType().GetProperty(HyperlinksCollectionEditor.b("挬䀮䔰朲䜴䈶圸堺尼䬾\u2040⅂⥄≆\u0a48⑊⅌㩎㱐㵒♔", num));
					num2 = 44;
					continue;
					IL_03D0:
					propertyInfo = this.ᜀ.GetType().GetProperty(HyperlinksCollectionEditor.b("椬丮䔰刲愴嘶嬸场堼", num));
					num2 = 45;
					continue;
					IL_0435:
					propertyInfo = this.ᜀ.GetType().GetProperty(HyperlinksCollectionEditor.b("椬丮䔰刲猴堶䬸嘺尼䬾㉀", num));
					num2 = 35;
					continue;
					IL_04A7:
					propertyInfo = this.ᜀ.GetType().GetProperty(HyperlinksCollectionEditor.b("怬丮䤰愲娴䀶䨸", num));
					num2 = 34;
					continue;
					IL_04E7:
					propertyInfo = this.ᜀ.GetType().GetProperty(HyperlinksCollectionEditor.b("測娮䈰䜲娴娶缸吺似刾\u2040㝂㙄", num));
					num2 = 25;
					continue;
					IL_0527:
					propertyInfo = this.ᜀ.GetType().GetProperty(HyperlinksCollectionEditor.b("氬娮䔰尲瘴嘶唸堺渼䬾㍀ᝂ㱄㝆ⱈ", num));
					num2 = 1;
					continue;
					IL_0564:
					propertyInfo = this.ᜀ.GetType().GetProperty(HyperlinksCollectionEditor.b("測䀮崰䘲場夶䨸稺儼嘾♀ⵂ", num));
					num2 = 12;
					continue;
					IL_0669:
					propertyInfo = this.ᜀ.GetType().GetProperty(HyperlinksCollectionEditor.b("測䀮崰䘲場夶䨸氺吼嬾㕀⭂", num));
					num2 = 4;
					continue;
					IL_06D1:
					propertyInfo = this.ᜀ.GetType().GetProperty(HyperlinksCollectionEditor.b("椬丮䔰刲昴堶䰸䤺帼娾", num));
					num2 = 13;
					continue;
					IL_0739:
					propertyInfo = this.ᜀ.GetType().GetProperty(HyperlinksCollectionEditor.b("測娮崰䜲䀴䔶尸", num));
					num2 = 22;
				}
			}
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x0005BFFC File Offset: 0x0005AFFC
		private int ᜀ(int A_0, bool A_1, IDataReader A_2, DataTable A_3)
		{
			int num = 4;
			switch (0)
			{
			default:
			{
				int num2;
				string text;
				DataColumn dataColumn2;
				for (;;)
				{
					num2 = -1;
					int num3 = 21;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_052F;
						case 1:
						{
							if (this.ᜆ == null)
							{
								num3 = 18;
								continue;
							}
							int num4 = 0;
							num3 = 11;
							continue;
						}
						case 2:
						{
							ExportSource exportSource = this.ᜃ;
							num3 = 20;
							continue;
						}
						case 3:
							return -1;
						case 4:
							goto IL_02C2;
						case 5:
							if (!A_1)
							{
								num3 = 28;
								continue;
							}
							goto IL_0440;
						case 6:
							num2 = A_0;
							num3 = 45;
							continue;
						case 7:
							goto IL_01BD;
						case 8:
						{
							int num4;
							if (num4 >= this.ᜆ.Columns.Count)
							{
								num3 = 19;
								continue;
							}
							num3 = 17;
							continue;
						}
						case 9:
							goto IL_05AE;
						case 10:
							try
							{
								bool flag = (bool)spr\u2059.ᜀ(text, HyperlinksCollectionEditor.b("椟儡栣䤥䘧䴩", num), A_3);
								goto IL_037F;
							}
							catch
							{
								bool flag = false;
								goto IL_037F;
							}
							goto IL_0357;
							IL_037F:
							num3 = 35;
							continue;
						case 11:
							goto IL_04B0;
						case 12:
							num3 = 3;
							continue;
						case 13:
							num3 = 5;
							continue;
						case 14:
							if (text != null)
							{
								num3 = 9;
								continue;
							}
							return -1;
						case 15:
						{
							DataColumn dataColumn;
							if (dataColumn.DataType != typeof(byte[]))
							{
								num3 = 36;
								continue;
							}
							return num2;
						}
						case 16:
							if (A_2.IsClosed)
							{
								num3 = 4;
								continue;
							}
							text = (string)spr\u2059.ᜀ(A_2.GetName(A_0), HyperlinksCollectionEditor.b("挟䴡䠣匥䔧䐩戫伭崯圱", num), A_3);
							num3 = 22;
							continue;
						case 17:
						{
							int num4;
							if (string.Compare(this.ᜆ.Columns[num4].Text, this.ᜂ[A_0], true) == 0)
							{
								num3 = 44;
								continue;
							}
							num4++;
							num3 = 39;
							continue;
						}
						case 18:
							goto IL_037A;
						case 19:
							num3 = 0;
							continue;
						case 20:
						{
							ExportSource exportSource;
							switch (exportSource)
							{
							case ExportSource.SqlCommand:
								num3 = 24;
								continue;
							case ExportSource.DataTable:
								num3 = 32;
								continue;
							default:
								num3 = 48;
								continue;
							}
							break;
						}
						case 21:
							if (this.ᜂ == null)
							{
								num3 = 42;
								continue;
							}
							text = null;
							num3 = 25;
							continue;
						case 22:
							if (text != null)
							{
								num3 = 34;
								continue;
							}
							return num2;
						case 23:
							num3 = 31;
							continue;
						case 24:
							if (A_2 == null)
							{
								num3 = 7;
								continue;
							}
							num3 = 16;
							continue;
						case 25:
						{
							if (this.ᜂ.Count == 0)
							{
								num3 = 2;
								continue;
							}
							ExportSource exportSource2 = this.ᜃ;
							num3 = 47;
							continue;
						}
						case 26:
							goto IL_02F1;
						case 27:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_052F;
							default:
								if (false)
								{
								}
								if (dataColumn2 != null)
								{
									num3 = 33;
									continue;
								}
								return -1;
							}
							break;
						case 28:
							num3 = 15;
							continue;
						case 29:
							num3 = 41;
							continue;
						case 30:
							goto IL_0134;
						case 31:
						{
							bool flag;
							if (!flag)
							{
								num3 = 43;
								continue;
							}
							return num2;
						}
						case 32:
						{
							if (this.ᜅ == null)
							{
								num3 = 46;
								continue;
							}
							DataColumn dataColumn = this.ᜅ.Columns[A_0];
							num3 = 37;
							continue;
						}
						case 33:
							goto IL_0609;
						case 34:
						{
							bool flag = false;
							num3 = 10;
							continue;
						}
						case 35:
							if (!A_1)
							{
								num3 = 29;
								continue;
							}
							goto IL_02E3;
						case 36:
							goto IL_0440;
						case 37:
						{
							DataColumn dataColumn;
							if (dataColumn != null)
							{
								num3 = 13;
								continue;
							}
							return num2;
						}
						case 38:
							if (this.ᜅ == null)
							{
								num3 = 30;
								continue;
							}
							dataColumn2 = this.ᜅ.Columns[this.ᜂ[A_0]];
							num3 = 27;
							continue;
						case 39:
							goto IL_04B0;
						case 40:
							goto IL_044E;
						case 41:
							if (A_2.GetFieldType(A_0) == typeof(byte[]))
							{
								num3 = 23;
								continue;
							}
							goto IL_02E3;
						case 42:
							goto IL_010C;
						case 43:
							goto IL_02E3;
						case 44:
						{
							int num4;
							return num4;
						}
						case 45:
							goto IL_0147;
						case 46:
							goto IL_026D;
						case 47:
						{
							ExportSource exportSource2;
							switch (exportSource2)
							{
							case ExportSource.SqlCommand:
								text = (string)spr\u2059.ᜀ(this.ᜂ[A_0], HyperlinksCollectionEditor.b("挟䴡䠣匥䔧䐩戫伭崯圱", num), A_3);
								num3 = 14;
								continue;
							case ExportSource.DataTable:
								num3 = 38;
								continue;
							case ExportSource.ListView:
								goto IL_0357;
							default:
								num3 = 12;
								continue;
							}
							break;
						}
						case 48:
							num3 = 6;
							continue;
						}
						break;
						IL_02E3:
						num2 = A_0;
						num3 = 26;
						continue;
						IL_0357:
						num3 = 1;
						continue;
						IL_0440:
						num2 = A_0;
						num3 = 40;
						continue;
						IL_04B0:
						num3 = 8;
					}
				}
				IL_010C:
				throw new NullReferenceException(HyperlinksCollectionEditor.b("ⴟ⠡朣䤥䐧弩䄫䀭甯䨱䐳夵䨷丹ػнጿ❁ぃՅ❇♉㥋⍍㹏᱑⅓㭕㩗㽙⹛坝ᙟ\u0361ᙣ履剧㕩\u036bᥭṯ\u1771ٳ㍵w\u0a79፻౽\uf47f\ue781\ue083삅\ue187\uef89\ue08b\uea8d\ue38f", num));
				IL_0134:
				throw new NullReferenceException(HyperlinksCollectionEditor.b("ⴟ⠡朣䤥䐧弩䄫䀭䌯眱䰳䘵圷䠹䠻н稿ᅁ⅃㉅\u0b47╉⁋㭍㵏㱑ᩓ⍕㕗㡙㥛ⱝ䱟ᑡգᑥ剧偩㍫ŭݯᱱᅳѵ㱷᭹ࡻώ푿\ue381\ue683\uea85\ued87", num));
				IL_0147:
				return num2;
				IL_01BD:
				throw new ArgumentNullException(HyperlinksCollectionEditor.b("ⴟ⠡朣䤥䐧弩䄫䀭甯䨱䐳夵䨷丹ػнጿ❁ぃՅ❇♉㥋⍍㹏᱑⅓㭕㩗㽙⹛牝䁟ᑡգᑥ剧偩㹫୭ᅯᙱᅳѵ", num));
				IL_026D:
				if (true)
				{
				}
				throw new NullReferenceException(HyperlinksCollectionEditor.b("ⴟ⠡愣帥堧䔩師娭猯崱堳䌵唷吹伻н稿ᅁ⅃㉅\u0b47╉⁋㭍㵏㱑ᩓ⍕㕗㡙㥛ⱝ䱟ᑡգᑥ剧偩㍫ŭݯᱱᅳѵ㱷᭹ࡻώ푿\ue381\ue683\uea85\ued87ꒉ", num));
				IL_02C2:
				throw new ArgumentException(HyperlinksCollectionEditor.b("挟䴡䠣匥䔧䐩椫嘭䀯崱䘳䈵ȷ9漻嬽㐿Ł⭃⩅㵇❉≋M╏㽑㙓㍕⩗癙ㅛⵝݟ塡幣㑥൧୩\u086b୭ɯ剱ݳɵ\u1977\u0e79\u197b幽\ue97f\uf181ꒃ\ue585\ue487\ue589ﾋ\ueb8d\uf48f벑", num));
				IL_02F1:
				return num2;
				IL_037A:
				throw new NullReferenceException(HyperlinksCollectionEditor.b("ⴟ⠡愣帥堧䔩師娭猯崱堳䌵唷吹伻н稿ᅁ⅃㉅\u0b47╉⁋㭍㵏㱑ᩓ⍕㕗㡙㥛ⱝ䱟ᑡգᑥ剧偩㍫ŭݯᱱᅳѵ㑷፹\u0f7b\u0a7d홿\ueb81\ue183\uf185", num));
				IL_044E:
				return num2;
				IL_052F:
				return -1;
				IL_05AE:
				return A_2.GetOrdinal(text);
				IL_0609:
				return dataColumn2.Ordinal;
			}
			}
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x0005C63C File Offset: 0x0005B63C
		private void ᜂ(int A_0, IDataReader A_1)
		{
			int num = 8;
			ColumnExport columnExport;
			for (;;)
			{
				IL_0041:
				columnExport = this[A_0];
				for (;;)
				{
					IL_0049:
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (true)
							{
							}
							if (A_1 == null)
							{
								num2 = 4;
								continue;
							}
							num2 = 7;
							continue;
						case 1:
							goto IL_00B1;
						case 2:
							return;
						case 3:
						{
							if (columnExport.Number == -1)
							{
								num2 = 11;
								continue;
							}
							ExportSource exportSource = this.ᜃ;
							num2 = 10;
							continue;
						}
						case 4:
							goto IL_0188;
						case 5:
							goto IL_0105;
						case 6:
							if (this.ᜅ == null)
							{
								num2 = 5;
								continue;
							}
							goto IL_018A;
						case 7:
							if (A_1.IsClosed)
							{
								num2 = 9;
								continue;
							}
							goto IL_01AC;
						case 8:
							if (this.ᜆ == null)
							{
								num2 = 1;
								continue;
							}
							goto IL_01E7;
						case 9:
							goto IL_013C;
						case 10:
						{
							ExportSource exportSource;
							switch (exportSource)
							{
							case ExportSource.SqlCommand:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0049;
								default:
									if (false)
									{
									}
									num2 = 0;
									continue;
								}
								break;
							case ExportSource.DataTable:
								num2 = 6;
								continue;
							case ExportSource.ListView:
								num2 = 8;
								continue;
							default:
								num2 = 2;
								continue;
							}
							break;
						}
						case 11:
							goto IL_0062;
						}
						goto IL_0041;
					}
				}
			}
			IL_0062:
			throw new Exception(HyperlinksCollectionEditor.b("朣䤥䐧弩䄫䀭䌯眱䰳䘵圷䠹䠻н稿ᅁ⅃㉅\u0b47╉⁋㭍㵏㱑ᩓ㝕㕗㽙灛㍝\u135fա幣⽥٧ᱩ൫ɭ\u196fᙱᕳɵᵷ婹ύᅽ\uec7f\uf781\ue983\ue885ꢇ\ue489曆\uec8d\uf58f\ue091몓", num));
			IL_00B1:
			throw new NullReferenceException(HyperlinksCollectionEditor.b("⤣Ⱕ欧䔩䀫嬭崯就䜳猵䀷䨹医䰽㐿硁繃ᕅⵇ㹉ཋ⅍㱏❑㥓㡕ᙗ㭙ㅛ㭝䱟ᑡգᑥ剧㕩\u036bᥭṯ\u1771ٳ㩵ᅷॹࡻ⡽\ue97f\ue781\uf383", num));
			IL_0105:
			throw new NullReferenceException(HyperlinksCollectionEditor.b("⤣Ⱕ欧䔩䀫嬭崯就䜳猵䀷䨹医䰽㐿硁繃ᕅⵇ㹉ཋ⅍㱏❑㥓㡕ᙗ㭙ㅛ㭝䱟ᑡգᑥ剧㕩\u036bᥭṯ\u1771ٳ㉵\u1977\u0e79ᵻ⩽\ue17f\ue081\ue883\ue385", num));
			IL_013C:
			throw new ArgumentException(HyperlinksCollectionEditor.b("⤣Ⱕ欧䔩䀫嬭崯就䜳猵䀷䨹医䰽㐿硁繃ᕅⵇ㹉ཋ⅍㱏❑㥓㡕ᙗ㭙ㅛ㭝䱟ᑡգᑥ剧㡩५\u0f6dᑯ\u1771ٳ", num));
			IL_0188:
			throw new ArgumentNullException(HyperlinksCollectionEditor.b("⤣Ⱕ欧䔩䀫嬭崯就䜳猵䀷䨹医䰽㐿硁繃ᕅⵇ㹉ཋ⅍㱏❑㥓㡕ᙗ㭙ㅛ㭝䱟ᑡգᑥ剧㡩५\u0f6dᑯ\u1771ٳ", num));
			IL_018A:
			columnExport.Name = this.ᜅ.Columns[columnExport.Number].ColumnName;
			return;
			IL_01AC:
			columnExport.Name = A_1.GetName(columnExport.Number);
			return;
			IL_01E7:
			columnExport.Name = this.ᜆ.Columns[columnExport.Number].Text;
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x0005C854 File Offset: 0x0005B854
		private void ᜅ(int A_0, IDataReader A_1, DataTable A_2)
		{
			int num = 6;
			ColumnExport columnExport;
			bool flag;
			for (;;)
			{
				columnExport = this[A_0];
				int num2 = 7;
				for (;;)
				{
					ExportSource exportSource;
					switch (num2)
					{
					case 0:
						switch (exportSource)
						{
						case ExportSource.SqlCommand:
							num2 = 9;
							continue;
						case ExportSource.DataTable:
							num2 = 11;
							continue;
						case ExportSource.ListView:
							num2 = 5;
							continue;
						default:
							num2 = 18;
							continue;
						}
						break;
					case 1:
						if (columnExport.Number == 0)
						{
							num2 = 8;
							continue;
						}
						columnExport.ColExportType = spr\u2059.ᜁ(this.ᜆ.Items[0].SubItems[columnExport.Number].Text, this.ᜇ.BooleanTrue, this.ᜇ.BooleanFalse);
						num2 = 12;
						continue;
					case 2:
						goto IL_0123;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0341;
						default:
							if (false)
							{
							}
							if (!this.ᜈ)
							{
								num2 = 6;
								continue;
							}
							num2 = 16;
							continue;
						}
						break;
					case 4:
						goto IL_0085;
					case 5:
						if (this.ᜆ == null)
						{
							num2 = 2;
							continue;
						}
						num2 = 3;
						continue;
					case 6:
						goto IL_02EC;
					case 7:
						if (columnExport.Number == -1)
						{
							num2 = 4;
							continue;
						}
						goto IL_0341;
					case 8:
						goto IL_01BD;
					case 9:
						if (A_1 == null)
						{
							num2 = 15;
							continue;
						}
						num2 = 13;
						continue;
					case 10:
						goto IL_0314;
					case 11:
						if (true)
						{
						}
						if (this.ᜅ == null)
						{
							num2 = 10;
							continue;
						}
						goto IL_0319;
					case 12:
						goto IL_0214;
					case 13:
						if (A_1.IsClosed)
						{
							num2 = 19;
							continue;
						}
						flag = false;
						num2 = 14;
						continue;
					case 14:
						goto IL_02A2;
					case 15:
						goto IL_027C;
					case 16:
						if (this.ᜆ.Items.Count > 0)
						{
							num2 = 17;
							continue;
						}
						return;
					case 17:
						num2 = 1;
						continue;
					case 18:
						return;
					case 19:
						goto IL_019A;
					}
					break;
					IL_0341:
					exportSource = this.ᜃ;
					num2 = 0;
				}
			}
			IL_0085:
			goto IL_024C;
			IL_0123:
			throw new NullReferenceException(HyperlinksCollectionEditor.b("⼡⸣攥䜧䘩夫䌭帯䄱焳丵䠷唹主䨽稿硁ᝃ⍅㱇\u0949⍋≍╏㽑㩓ɕ⅗⩙㥛牝ᙟ\u0361ᙣ履㝧թ\u1b6bmᕯq㡳ή୷\u0e79⩻\u177d\ue57f\uf581", num));
			IL_019A:
			throw new ArgumentException(HyperlinksCollectionEditor.b("⼡⸣攥䜧䘩夫䌭帯䄱焳丵䠷唹主䨽稿硁ᝃ⍅㱇\u0949⍋≍╏㽑㩓ɕ⅗⩙㥛牝ᙟ\u0361ᙣ履㩧ཀྵ൫੭ᕯq", num));
			IL_01BD:
			columnExport.ColExportType = spr\u2059.ᜁ(this.ᜆ.Items[0].Text, this.ᜇ.BooleanTrue, this.ᜇ.BooleanFalse);
			return;
			IL_0214:
			return;
			IL_024C:
			throw new Exception(HyperlinksCollectionEditor.b("⼡⸣攥䜧䘩夫䌭帯䄱焳丵䠷唹主䨽稿硁ᝃ⍅㱇\u0949⍋≍╏㽑㩓ɕ⅗⩙㥛牝ᙟ\u0361ᙣ履୧թk\u1b6dᵯᱱ婳㡵൷\u1779ṻ᭽\uf27f", num));
			IL_027C:
			throw new ArgumentNullException(HyperlinksCollectionEditor.b("⼡⸣攥䜧䘩夫䌭帯䄱焳丵䠷唹主䨽稿硁ᝃ⍅㱇\u0949⍋≍╏㽑㩓ɕ⅗⩙㥛牝ᙟ\u0361ᙣ履㩧ཀྵ൫੭ᕯq", num));
			IL_02A2:
			try
			{
				flag = (bool)spr\u2059.ᜀ(A_1.GetName(columnExport.Number), HyperlinksCollectionEditor.b("次圣樥䜧䐩䬫", num), A_2);
				goto IL_0160;
			}
			catch
			{
				flag = false;
				goto IL_0160;
			}
			goto IL_024C;
			IL_0160:
			columnExport.ColExportType = spr\u2059.ᜀ(A_1.GetFieldType(columnExport.Number), flag);
			return;
			IL_02EC:
			columnExport.ColExportType = ColExportType.String;
			return;
			IL_0314:
			throw new NullReferenceException(HyperlinksCollectionEditor.b("⼡⸣攥䜧䘩夫䌭帯䄱焳丵䠷唹主䨽稿硁ᝃ⍅㱇\u0949⍋≍╏㽑㩓ɕ⅗⩙㥛牝ᙟ\u0361ᙣ履㝧թ\u1b6bmᕯqび\u1775౷᭹⡻ώ\ue27f\uee81\ue183", num));
			IL_0319:
			columnExport.ColExportType = spr\u2059.ᜀ(this.ᜅ.Columns[columnExport.Number].DataType, false);
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x0005CBE8 File Offset: 0x0005BBE8
		private void ᜅ(int A_0)
		{
			for (;;)
			{
				ColumnExport columnExport = this[A_0];
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						int num2;
						columnExport.Format = this.ᜉ.GetValueByIndex(num2);
						if (true)
						{
						}
						num = 7;
						continue;
					}
					case 1:
						if (columnExport.ColExportType != ColExportType.Unknown)
						{
							num = 9;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0095;
						default:
							if (false)
							{
							}
							num = 11;
							continue;
						}
						break;
					case 2:
						num = 3;
						continue;
					case 3:
						goto IL_01DC;
					case 4:
					{
						int num2;
						if (num2 > -1)
						{
							num = 0;
							continue;
						}
						return;
					}
					case 5:
					{
						ColExportType colExportType = columnExport.ColExportType;
						num = 14;
						continue;
					}
					case 6:
						goto IL_01DC;
					case 7:
						return;
					case 8:
						goto IL_01DC;
					case 9:
						if (this.ᜇ != null)
						{
							num = 5;
							continue;
						}
						goto IL_01DC;
					case 10:
					{
						int num2 = this.ᜉ.IndexOfName(columnExport.Name);
						num = 4;
						continue;
					}
					case 11:
						return;
					case 12:
						if (this.ᜉ != null)
						{
							num = 10;
							continue;
						}
						return;
					case 13:
						goto IL_01DC;
					case 14:
					{
						ColExportType colExportType;
						switch (colExportType)
						{
						case ColExportType.Integer:
						case ColExportType.Bigint:
							columnExport.Format = this.ᜇ.Integer;
							num = 6;
							continue;
						case ColExportType.Float:
							columnExport.Format = this.ᜇ.Float;
							num = 15;
							continue;
						case ColExportType.Currency:
							goto IL_0095;
						case ColExportType.DateTime:
							columnExport.Format = this.ᜇ.DateTime;
							num = 8;
							continue;
						case ColExportType.Time:
							columnExport.Format = this.ᜇ.Time;
							num = 16;
							continue;
						default:
							num = 2;
							continue;
						}
						break;
					}
					case 15:
						goto IL_01DC;
					case 16:
						goto IL_01DC;
					}
					break;
					IL_0095:
					columnExport.Format = this.ᜇ.Currency;
					num = 13;
					continue;
					IL_01DC:
					num = 12;
				}
			}
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x0005CE20 File Offset: 0x0005BE20
		private void ᜁ(int A_0, IDataReader A_1)
		{
			int num = 1;
			ColumnExport columnExport;
			int num3;
			for (;;)
			{
				columnExport = this[A_0];
				int num2 = 9;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_01BF;
					case 1:
						if (num3 > -1)
						{
							num2 = 13;
							continue;
						}
						goto IL_017A;
					case 2:
						goto IL_00EB;
					case 3:
					{
						if (columnExport.Number == -1)
						{
							num2 = 10;
							continue;
						}
						ExportSource exportSource = this.ᜃ;
						num2 = 11;
						continue;
					}
					case 4:
						if (A_1 == null)
						{
							num2 = 6;
							continue;
						}
						num2 = 14;
						continue;
					case 5:
						num3 = this.ᜋ.IndexOfName(columnExport.Name);
						num2 = 1;
						continue;
					case 6:
						goto IL_0254;
					case 7:
						if (this.ᜅ == null)
						{
							num2 = 12;
							continue;
						}
						goto IL_0104;
					case 8:
						return;
					case 9:
						if (this.ᜋ == null)
						{
							goto IL_017A;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0098;
						default:
							if (false)
							{
							}
							num2 = 5;
							continue;
						}
						break;
					case 10:
						goto IL_0199;
					case 11:
					{
						ExportSource exportSource;
						switch (exportSource)
						{
						case ExportSource.SqlCommand:
							num2 = 4;
							continue;
						case ExportSource.DataTable:
							goto IL_0098;
						case ExportSource.ListView:
							num2 = 15;
							continue;
						default:
							num2 = 8;
							continue;
						}
						break;
					}
					case 12:
						goto IL_00B6;
					case 13:
						goto IL_0202;
					case 14:
						if (true)
						{
						}
						if (A_1.IsClosed)
						{
							num2 = 2;
							continue;
						}
						goto IL_013F;
					case 15:
						if (this.ᜆ == null)
						{
							num2 = 0;
							continue;
						}
						goto IL_026D;
					}
					break;
					IL_0098:
					num2 = 7;
					continue;
					IL_017A:
					num2 = 3;
				}
			}
			IL_00B6:
			throw new NullReferenceException(HyperlinksCollectionEditor.b("လᔞ戠䰢䤤刦䐨䔪帬樮䤰䌲娴䔶䴸ĺ\u073c氾⑀㝂ل⡆╈㹊⁌ⅎቐ㉒╔⍖じ㑚㍜獞ᝠɢᝤ嵦㙨Ѫ\u1a6cŮᑰŲㅴᙶ൸\u1a7a⥼Ṿ\ue380\uef82\ue084", num));
			IL_00EB:
			throw new ArgumentException(HyperlinksCollectionEditor.b("လᔞ戠䰢䤤刦䐨䔪帬樮䤰䌲娴䔶䴸ĺ\u073c氾⑀㝂ل⡆╈㹊⁌ⅎቐ㉒╔⍖じ㑚㍜獞ᝠɢᝤ嵦㭨\u0e6a౬୮ᑰŲ", num));
			IL_0104:
			columnExport.Caption = this.ᜅ.Columns[this[A_0].Number].Caption;
			return;
			IL_013F:
			columnExport.Caption = A_1.GetName(columnExport.Number);
			return;
			IL_0199:
			throw new Exception(HyperlinksCollectionEditor.b("လᔞ戠䰢䤤刦䐨䔪帬樮䤰䌲娴䔶䴸ĺ\u073c氾⑀㝂ل⡆╈㹊⁌ⅎቐ㉒╔⍖じ㑚㍜獞ᝠɢᝤ嵦੨ѪŬ\u1a6eᱰᵲ孴㥶౸ᙺὼ\u1a7e\uf380", num));
			IL_01BF:
			throw new NullReferenceException(HyperlinksCollectionEditor.b("လᔞ戠䰢䤤刦䐨䔪帬樮䤰䌲娴䔶䴸ĺ\u073c氾⑀㝂ل⡆╈㹊⁌ⅎቐ㉒╔⍖じ㑚㍜獞ᝠɢᝤ嵦㙨Ѫ\u1a6cŮᑰŲ㥴Ṷ\u0a78\u0f7a⭼ᙾ\ue480\uf482", num));
			IL_0202:
			columnExport.Caption = this.ᜋ.GetValueByIndex(num3);
			return;
			IL_0254:
			throw new ArgumentNullException(HyperlinksCollectionEditor.b("လᔞ戠䰢䤤刦䐨䔪帬樮䤰䌲娴䔶䴸ĺ\u073c氾⑀㝂ل⡆╈㹊⁌ⅎቐ㉒╔⍖じ㑚㍜獞ᝠɢᝤ嵦㭨\u0e6a౬୮ᑰŲ", num));
			IL_026D:
			columnExport.Caption = this.ᜆ.Columns[this[A_0].Number].Text;
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x0005D0C4 File Offset: 0x0005C0C4
		private void ᜄ(int A_0)
		{
			switch (0)
			{
			default:
			{
				ColumnExport columnExport;
				for (;;)
				{
					columnExport = this[A_0];
					int num = 1;
					for (;;)
					{
						int num2;
						char c;
						switch (num)
						{
						case 0:
							goto IL_012F;
						case 1:
							if (this.ᜌ != null)
							{
								num = 4;
								continue;
							}
							return;
						case 2:
							goto IL_0209;
						case 3:
							num = 5;
							continue;
						case 4:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_012F;
							default:
								if (false)
								{
								}
								num2 = this.ᜌ.IndexOfName(columnExport.Name);
								num = 9;
								continue;
							}
							break;
						case 5:
							if (c != 'L')
							{
								num = 10;
								continue;
							}
							goto IL_01C2;
						case 6:
						{
							ColExportType colExportType;
							switch (colExportType)
							{
							case ColExportType.Integer:
							case ColExportType.Bigint:
							case ColExportType.Float:
							case ColExportType.Currency:
								goto IL_0127;
							case ColExportType.DateTime:
							case ColExportType.Time:
							case ColExportType.String:
								goto IL_016A;
							case ColExportType.Boolean:
								goto IL_01AC;
							default:
								num = 12;
								continue;
							}
							break;
						}
						case 7:
							goto IL_017D;
						case 8:
							num = 2;
							continue;
						case 9:
							if (num2 > -1)
							{
								num = 0;
								continue;
							}
							num = 14;
							continue;
						case 10:
							num = 11;
							continue;
						case 11:
							if (c != 'R')
							{
								num = 8;
								continue;
							}
							goto IL_0182;
						case 12:
							if (true)
							{
							}
							num = 16;
							continue;
						case 13:
							return;
						case 14:
						{
							if (columnExport.ColExportType == ColExportType.Unknown)
							{
								num = 13;
								continue;
							}
							ColExportType colExportType = columnExport.ColExportType;
							num = 6;
							continue;
						}
						case 15:
							if (c != 'C')
							{
								num = 3;
								continue;
							}
							goto IL_020E;
						case 16:
							goto IL_016A;
						}
						break;
						IL_012F:
						c = this.ᜌ.GetValueByIndex(num2).ToUpper()[0];
						num = 15;
						continue;
						IL_016A:
						columnExport.ColAlign = ColumAlign.Left;
						num = 7;
					}
				}
				IL_0127:
				columnExport.ColAlign = ColumAlign.Right;
				return;
				IL_017D:
				return;
				IL_0182:
				columnExport.ColAlign = ColumAlign.Right;
				return;
				IL_01AC:
				columnExport.ColAlign = ColumAlign.Center;
				return;
				IL_01C2:
				columnExport.ColAlign = ColumAlign.Left;
				return;
				IL_0209:
				columnExport.ColAlign = ColumAlign.Left;
				return;
				IL_020E:
				columnExport.ColAlign = ColumAlign.Center;
				return;
			}
			}
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x0005D314 File Offset: 0x0005C314
		private void ᜄ(int A_0, IDataReader A_1, DataTable A_2)
		{
			int num = 13;
			switch (0)
			{
			default:
				for (;;)
				{
					ColumnExport columnExport = this[A_0];
					int num2 = 20;
					for (;;)
					{
						ExportSource exportSource;
						switch (num2)
						{
						case 0:
						{
							int num3;
							if (num3 > -1)
							{
								num2 = 2;
								continue;
							}
							goto IL_01E0;
						}
						case 1:
							goto IL_04B0;
						case 2:
							try
							{
								int num3;
								columnExport.Length = Convert.ToInt32(this.ᜍ.GetValueByIndex(num3));
								return;
							}
							catch
							{
								columnExport.Length = 255;
								return;
							}
							goto IL_02B5;
						case 3:
						{
							DataColumn dataColumn;
							columnExport.Length = dataColumn.MaxLength;
							num2 = 9;
							continue;
						}
						case 4:
							columnExport.Length = 0;
							num2 = 22;
							continue;
						case 5:
							goto IL_04B0;
						case 6:
							if (columnExport.ColExportType != ColExportType.Guid)
							{
								num2 = 25;
								continue;
							}
							goto IL_03ED;
						case 7:
						{
							if (this.ᜅ == null)
							{
								num2 = 28;
								continue;
							}
							DataColumn dataColumn = this.ᜅ.Columns[columnExport.Number];
							num2 = 39;
							continue;
						}
						case 8:
							if (this.ᜍ != null)
							{
								num2 = 23;
								continue;
							}
							goto IL_01E0;
						case 9:
							goto IL_04B0;
						case 10:
						{
							if (A_1.IsClosed)
							{
								num2 = 35;
								continue;
							}
							bool flag = false;
							num2 = 42;
							continue;
						}
						case 11:
							goto IL_04B0;
						case 12:
							switch (exportSource)
							{
							case ExportSource.SqlCommand:
								goto IL_02B5;
							case ExportSource.DataTable:
								columnExport.Length = 255;
								num2 = 7;
								continue;
							case ExportSource.ListView:
								columnExport.Length = 255;
								num2 = 11;
								continue;
							default:
								num2 = 18;
								continue;
							}
							break;
						case 13:
							goto IL_0153;
						case 14:
						{
							bool flag;
							if (flag)
							{
								num2 = 24;
								continue;
							}
							num2 = 41;
							continue;
						}
						case 15:
							num2 = 21;
							continue;
						case 16:
							if (columnExport.ColExportType == ColExportType.Guid)
							{
								num2 = 13;
								continue;
							}
							columnExport.Length = 255;
							num2 = 19;
							continue;
						case 17:
							goto IL_0345;
						case 18:
							num2 = 5;
							continue;
						case 19:
							goto IL_04B0;
						case 20:
							if (!columnExport.IsString)
							{
								num2 = 29;
								continue;
							}
							goto IL_03ED;
						case 21:
							if (this.ᜀ is DBFExport)
							{
								num2 = 26;
								continue;
							}
							return;
						case 22:
							goto IL_0247;
						case 23:
						{
							int num3 = this.ᜍ.IndexOfName(columnExport.Name);
							num2 = 0;
							continue;
						}
						case 24:
						{
							int num4;
							columnExport.Length = num4;
							num2 = 37;
							continue;
						}
						case 25:
							num2 = 33;
							continue;
						case 26:
							num2 = 30;
							continue;
						case 27:
							try
							{
								int num4 = (int)spr\u2059.ᜀ(A_1.GetName(columnExport.Number), HyperlinksCollectionEditor.b("樨䐪䄬娮尰崲昴帶䌸帺", num), A_2);
								goto IL_012F;
							}
							catch
							{
								int num4 = 0;
								goto IL_012F;
							}
							goto IL_04B0;
							IL_012F:
							num2 = 14;
							continue;
						case 28:
							goto IL_012D;
						case 29:
							num2 = 6;
							continue;
						case 30:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0153;
							default:
								if (false)
								{
								}
								if ((this.ᜀ as DBFExport).AutoFitColWidth)
								{
									num2 = 4;
									continue;
								}
								return;
							}
							break;
						case 31:
							goto IL_02D3;
						case 32:
							goto IL_04B0;
						case 33:
							if (columnExport.ColExportType != ColExportType.Binary)
							{
								num2 = 40;
								continue;
							}
							goto IL_03ED;
						case 34:
							goto IL_04B0;
						case 35:
							goto IL_03D7;
						case 36:
							if (A_1 == null)
							{
								num2 = 31;
								continue;
							}
							if (true)
							{
							}
							num2 = 10;
							continue;
						case 37:
							goto IL_04B0;
						case 38:
							if (this.ᜀ != null)
							{
								num2 = 15;
								continue;
							}
							return;
						case 39:
						{
							DataColumn dataColumn;
							if (dataColumn.MaxLength != -1)
							{
								num2 = 3;
								continue;
							}
							num2 = 16;
							continue;
						}
						case 40:
							return;
						case 41:
						{
							if (columnExport.ColExportType == ColExportType.Guid)
							{
								num2 = 17;
								continue;
							}
							int num4;
							columnExport.Length = Math.Min(num4, 255);
							num2 = 32;
							continue;
						}
						case 42:
						{
							try
							{
								bool flag = (bool)spr\u2059.ᜀ(A_1.GetName(columnExport.Number), HyperlinksCollectionEditor.b("怨堪愬䀮弰吲", num), A_2);
								goto IL_04D8;
							}
							catch
							{
								bool flag = false;
								goto IL_04D8;
							}
							goto IL_0345;
							IL_04D8:
							int num4 = 0;
							num2 = 27;
							continue;
						}
						}
						break;
						IL_0153:
						columnExport.Length = 36;
						num2 = 1;
						continue;
						IL_01E0:
						exportSource = this.ᜃ;
						num2 = 12;
						continue;
						IL_02B5:
						num2 = 36;
						continue;
						IL_0345:
						columnExport.Length = 36;
						num2 = 34;
						continue;
						IL_03ED:
						num2 = 8;
						continue;
						IL_04B0:
						num2 = 38;
					}
				}
				IL_012D:
				throw new NullReferenceException(HyperlinksCollectionEditor.b("␨K測䀮崰䘲場夶䨸縺䔼伾⹀ㅂㅄ絆獈煊Ṍ⩎═ၒ㩔㭖ⱘ㙚㍜\u135eѠ\u0d62ɤ፦Ũ䝪䵬\u196eၰŲ佴\u1a76♸ᑺ\u0a7cᅾ\ue480\uf182솄\ue686ﶈ\uea8a\ud98c\uee8e\uf390ﾒ\uf094", num));
				IL_0247:
				return;
				IL_02D3:
				throw new ArgumentNullException(HyperlinksCollectionEditor.b("␨K測䀮崰䘲場夶䨸縺䔼伾⹀ㅂㅄ絆獈ᡊ⡌㭎ቐ㱒㥔≖㑘㕚ᅜ㩞འѢᅤས䕨ᵪ౬ᵮ䭰ⅲ\u1074ᙶᵸṺ\u0f7c", num));
				IL_03D7:
				throw new ArgumentException(HyperlinksCollectionEditor.b("␨K測䀮崰䘲場夶䨸縺䔼伾⹀ㅂㅄ絆獈ᡊ⡌㭎ቐ㱒㥔≖㑘㕚ᅜ㩞འѢᅤས䕨ᵪ౬ᵮ䭰ⅲ\u1074ᙶᵸṺ\u0f7c", num));
			}
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x0005D8F0 File Offset: 0x0005C8F0
		private void ᜃ(int A_0, IDataReader A_1, DataTable A_2)
		{
			int num = 14;
			for (;;)
			{
				ColumnExport columnExport = this[A_0];
				ExportSource exportSource = this.ᜃ;
				if (true)
				{
				}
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
							goto IL_00AE;
						default:
							goto IL_006C;
						}
						break;
					case 1:
						switch (exportSource)
						{
						case ExportSource.SqlCommand:
							goto IL_0074;
						case ExportSource.DataTable:
						case ExportSource.ListView:
							goto IL_00AE;
						default:
							num2 = 0;
							continue;
						}
						break;
					case 2:
						return;
					}
					break;
					IL_00AE:
					columnExport.Size = 0L;
					num2 = 2;
				}
			}
			IL_006C:
			if (false)
			{
			}
			return;
			try
			{
				IL_0074:
				ColumnExport columnExport;
				columnExport.Size = (long)((int)spr\u2059.ᜀ(A_1.GetName(columnExport.Number), HyperlinksCollectionEditor.b("椩䌫䈭䔯弱娳攵儷䀹夻", num), A_2));
				return;
			}
			catch
			{
				ColumnExport columnExport;
				columnExport.Size = 0L;
				return;
			}
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x0005D9DC File Offset: 0x0005C9DC
		private void ᜀ(int A_0, IDataReader A_1)
		{
			int num = 16;
			ColumnExport columnExport;
			for (;;)
			{
				columnExport = this[A_0];
				int num2 = 11;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int num3;
						if (num3 > -1)
						{
							num2 = 9;
							continue;
						}
						goto IL_0167;
					}
					case 1:
					{
						int num3 = this.ᜊ.IndexOfName(columnExport.Name);
						num2 = 0;
						continue;
					}
					case 2:
						goto IL_0144;
					case 3:
						if (A_1.IsClosed)
						{
							num2 = 8;
							continue;
						}
						goto IL_0098;
					case 4:
						goto IL_0162;
					case 5:
						if (A_1 == null)
						{
							num2 = 4;
							continue;
						}
						num2 = 3;
						continue;
					case 6:
						goto IL_0186;
					case 7:
					{
						if (columnExport.Number == -1)
						{
							num2 = 6;
							continue;
						}
						ExportSource exportSource = this.ᜃ;
						num2 = 13;
						continue;
					}
					case 8:
						goto IL_0286;
					case 9:
						goto IL_0213;
					case 10:
						if (this.ᜆ == null)
						{
							num2 = 2;
							continue;
						}
						goto IL_028B;
					case 11:
						if (this.ᜊ == null)
						{
							goto IL_0167;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0098;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					case 12:
						goto IL_0256;
					case 13:
					{
						ExportSource exportSource;
						switch (exportSource)
						{
						case ExportSource.SqlCommand:
							num2 = 5;
							continue;
						case ExportSource.DataTable:
							num2 = 15;
							continue;
						case ExportSource.ListView:
							num2 = 10;
							continue;
						default:
							num2 = 14;
							continue;
						}
						break;
					}
					case 14:
						goto IL_01E2;
					case 15:
						if (this.ᜅ == null)
						{
							num2 = 12;
							continue;
						}
						goto IL_00C5;
					}
					break;
					IL_0167:
					num2 = 7;
				}
			}
			IL_0098:
			columnExport.Width = A_1.GetName(columnExport.Number).Length;
			return;
			IL_00C5:
			columnExport.Width = this.ᜅ.Columns[columnExport.Number].ColumnName.Length;
			return;
			IL_010F:
			throw new ArgumentException(HyperlinksCollectionEditor.b("Å\u242d猯崱堳䌵唷吹伻笽㠿㉁⭃㑅㱇灉癋ᵍ㕏♑\u1753㥕㑗⽙ㅛそ㝟ୡcብg䙩\u1a6b\u0f6dɯ䡱♳፵\u1977ṹ\u197b౽", num));
			IL_0144:
			throw new NullReferenceException(HyperlinksCollectionEditor.b("Å\u242d猯崱堳䌵唷吹伻笽㠿㉁⭃㑅㱇灉癋ᵍ㕏♑\u1753㥕㑗⽙ㅛそ㝟ୡcብg䙩\u1a6b\u0f6dɯ䡱⭳\u1975\u0f77ᑹ\u197b౽챿\ueb81\uf783\uf285\ude87\ue389\ue98b轢", num));
			IL_0162:
			throw new ArgumentNullException(HyperlinksCollectionEditor.b("Å\u242d猯崱堳䌵唷吹伻笽㠿㉁⭃㑅㱇灉癋ᵍ㕏♑\u1753㥕㑗⽙ㅛそ㝟ୡcብg䙩\u1a6b\u0f6dɯ䡱♳፵\u1977ṹ\u197b౽", num));
			IL_0186:
			throw new Exception(HyperlinksCollectionEditor.b("Å\u242d猯崱堳䌵唷吹伻笽㠿㉁⭃㑅㱇灉癋ᵍ㕏♑\u1753㥕㑗⽙ㅛそ㝟ୡcብg䙩\u1a6b\u0f6dɯ䡱\u1773\u1975ᑷ\u0f79ᅻၽ깿첁\uf183\ueb85\uea87\uef89ﺋ", num));
			IL_01E2:
			if (true)
			{
			}
			return;
			IL_0213:
			try
			{
				int num3;
				columnExport.Width = Convert.ToInt32(this.ᜊ.GetValueByIndex(num3));
				return;
			}
			catch
			{
				columnExport.Width = 0;
				return;
			}
			goto IL_010F;
			IL_0256:
			throw new NullReferenceException(HyperlinksCollectionEditor.b("Å\u242d猯崱堳䌵唷吹伻笽㠿㉁⭃㑅㱇灉癋ᵍ㕏♑\u1753㥕㑗⽙ㅛそ㝟ୡcብg䙩\u1a6b\u0f6dɯ䡱⭳\u1975\u0f77ᑹ\u197b౽쑿\ue381\uf083\ue785\udc87\ueb89\uee8b\ue28d\uf58f", num));
			IL_0286:
			goto IL_010F;
			IL_028B:
			columnExport.Width = this.ᜆ.Columns[columnExport.Number].Width / spr\u2059.ᜀ(this.ᜆ, HyperlinksCollectionEditor.b("琫", num));
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0005DCC0 File Offset: 0x0005CCC0
		private void ᜂ(int A_0, IDataReader A_1, DataTable A_2)
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				ColumnExport columnExport;
				bool flag;
				int num3;
				for (;;)
				{
					if (true)
					{
					}
					columnExport = this[A_0];
					int num2 = 8;
					for (;;)
					{
						ExportSource exportSource;
						switch (num2)
						{
						case 0:
							goto IL_0260;
						case 1:
							goto IL_00DA;
						case 2:
							if (A_1.IsClosed)
							{
								num2 = 7;
								continue;
							}
							flag = false;
							num2 = 4;
							continue;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01EB;
							default:
								goto IL_0106;
							}
							break;
						case 4:
							goto IL_0298;
						case 5:
							goto IL_008A;
						case 6:
							if (flag)
							{
								num2 = 9;
								continue;
							}
							goto IL_0178;
						case 7:
							goto IL_01E9;
						case 8:
							if (columnExport.Number == -1)
							{
								num2 = 5;
								continue;
							}
							goto IL_01EB;
						case 9:
						{
							DataColumn dataColumn;
							num3 = dataColumn.MaxLength;
							num2 = 12;
							continue;
						}
						case 10:
							switch (exportSource)
							{
							case ExportSource.SqlCommand:
								num2 = 14;
								continue;
							case ExportSource.DataTable:
								num2 = 11;
								continue;
							case ExportSource.ListView:
								goto IL_02CB;
							default:
								num2 = 3;
								continue;
							}
							break;
						case 11:
						{
							if (this.ᜅ == null)
							{
								num2 = 0;
								continue;
							}
							DataColumn dataColumn = this.ᜅ.Columns[columnExport.Number];
							flag = dataColumn.MaxLength > 255;
							num2 = 6;
							continue;
						}
						case 12:
							goto IL_0120;
						case 13:
							try
							{
								num3 = (int)spr\u2059.ᜀ(A_1.GetName(columnExport.Number), HyperlinksCollectionEditor.b("崝伟両儣䬥䘧礩䔫吭唯", num), A_2);
								goto IL_008F;
							}
							catch
							{
								num3 = 0;
								goto IL_008F;
							}
							goto Block_8;
						case 14:
							if (A_1 == null)
							{
								num2 = 1;
								continue;
							}
							num2 = 2;
							continue;
						}
						break;
						Block_8:
						try
						{
							IL_0298:
							flag = (bool)spr\u2059.ᜀ(A_1.GetName(columnExport.Number), HyperlinksCollectionEditor.b("圝匟渡䬣䠥伧", num), A_2);
							goto IL_00A9;
						}
						catch
						{
							flag = false;
							goto IL_00A9;
						}
						goto IL_02CB;
						IL_00A9:
						num3 = 0;
						num2 = 13;
						continue;
						IL_01EB:
						exportSource = this.ᜃ;
						num2 = 10;
					}
				}
				IL_008A:
				throw new Exception(HyperlinksCollectionEditor.b("ጝ⨟愡䬣䨥崧䜩䈫崭甯䨱䐳夵䨷丹ػнጿ❁ぃՅ❇♉㥋⍍㹏őՓ\u1a55\u0c57⍙ⱛ㭝䱟ᑡգᑥ剧३\u036bɭկά\u1a73塵㙷\u0f79ᅻᱽ\ue57f\uf081", num));
				IL_008F:
				columnExport.SQLType = spr\u2059.ᜀ(A_1.GetFieldType(columnExport.Number), flag, num3);
				return;
				IL_00DA:
				throw new ArgumentNullException(HyperlinksCollectionEditor.b("ጝ⨟愡䬣䨥崧䜩䈫崭甯䨱䐳夵䨷丹ػнጿ❁ぃՅ❇♉㥋⍍㹏őՓ\u1a55\u0c57⍙ⱛ㭝䱟ᑡգᑥ剧㡩५\u0f6dᑯ\u1771ٳ", num));
				IL_0106:
				if (false)
				{
				}
				return;
				IL_0120:
				IL_0178:
				columnExport.SQLType = spr\u2059.ᜀ(this.ᜅ.Columns[columnExport.Number].DataType, false, 0);
				return;
				IL_01E9:
				throw new ArgumentException(HyperlinksCollectionEditor.b("ጝ⨟愡䬣䨥崧䜩䈫崭甯䨱䐳夵䨷丹ػнጿ❁ぃՅ❇♉㥋⍍㹏őՓ\u1a55\u0c57⍙ⱛ㭝䱟ᑡգᑥ剧㡩५\u0f6dᑯ\u1771ٳ", num));
				IL_0260:
				throw new NullReferenceException(HyperlinksCollectionEditor.b("ጝ⨟愡䬣䨥崧䜩䈫崭甯䨱䐳夵䨷丹ػнጿ❁ぃՅ❇♉㥋⍍㹏őՓ\u1a55\u0c57⍙ⱛ㭝䱟ᑡգᑥ剧㕩\u036bᥭṯ\u1771ٳ㉵\u1977\u0e79ᵻ⩽\ue17f\ue081\ue883\ue385", num));
				IL_02CB:
				spr\u2059.ᜀ(columnExport);
				return;
			}
			}
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x0005DFBC File Offset: 0x0005CFBC
		private void ᜃ(int A_0)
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
			ColumnExport columnExport = this[A_0];
			columnExport.AllowFormat = columnExport.ColExportType == ColExportType.Integer || columnExport.ColExportType == ColExportType.Bigint || columnExport.ColExportType == ColExportType.Currency || columnExport.ColExportType == ColExportType.Float || columnExport.ColExportType == ColExportType.DateTime || columnExport.ColExportType == ColExportType.Time;
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x0005E04C File Offset: 0x0005D04C
		private void ᜂ(int A_0)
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
			ColumnExport columnExport = this[A_0];
			columnExport.IsNumeric = columnExport.ColExportType == ColExportType.Integer || columnExport.ColExportType == ColExportType.Bigint || columnExport.ColExportType == ColExportType.Currency || columnExport.ColExportType == ColExportType.Float;
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x0005E0C4 File Offset: 0x0005D0C4
		private void ᜁ(int A_0)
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
			ColumnExport columnExport = this[A_0];
			columnExport.IsString = columnExport.ColExportType == ColExportType.String;
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x0005E118 File Offset: 0x0005D118
		private void ᜀ(int A_0)
		{
			for (;;)
			{
				ColumnExport columnExport = this[A_0];
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						goto IL_002C;
					case 2:
						return;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_002C;
						default:
							if (false)
							{
							}
							if (this.ᜎ != null)
							{
								num = 4;
								continue;
							}
							return;
						}
						break;
					case 4:
						columnExport.NotTruncatable = this.ᜎ.IndexOf(columnExport.Name) > -1;
						if (true)
						{
						}
						num = 0;
						continue;
					}
					break;
					IL_002C:
					if (columnExport.ColExportType != ColExportType.String)
					{
						num = 2;
					}
					else
					{
						num = 3;
					}
				}
			}
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x0005E1D4 File Offset: 0x0005D1D4
		private void ᜁ(int A_0, IDataReader A_1, DataTable A_2)
		{
			int num = 8;
			ColumnExport columnExport;
			bool flag;
			for (;;)
			{
				if (true)
				{
				}
				columnExport = this[A_0];
				ExportSource exportSource = this.ᜃ;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00B5:
					num2 = 6;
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
					case 0:
						switch (exportSource)
						{
						case ExportSource.SqlCommand:
							num2 = 10;
							continue;
						case ExportSource.DataTable:
							num2 = 4;
							continue;
						default:
							num2 = 2;
							continue;
						}
						break;
					case 1:
						goto IL_01C1;
					case 2:
						num2 = 3;
						continue;
					case 3:
						goto IL_00A2;
					case 4:
						if (this.ᜅ == null)
						{
							num2 = 5;
							continue;
						}
						num2 = 1;
						continue;
					case 5:
						goto IL_01A0;
					case 6:
						goto IL_00C0;
					case 7:
						try
						{
							flag = (bool)spr\u2059.ᜀ(A_1.GetName(columnExport.Number), HyperlinksCollectionEditor.b("洣唥搧䔩䈫䤭", num), A_2);
						}
						catch
						{
							flag = false;
						}
						num2 = 11;
						continue;
					case 8:
						goto IL_00FE;
					case 9:
						if (A_1.IsClosed)
						{
							num2 = 8;
							continue;
						}
						flag = false;
						num2 = 7;
						continue;
					case 10:
						if (A_1 == null)
						{
							goto IL_00B5;
						}
						num2 = 9;
						continue;
					case 11:
						goto IL_015B;
					}
					break;
				}
			}
			IL_00A2:
			columnExport.IsBlob = false;
			return;
			IL_00C0:
			throw new ArgumentNullException(HyperlinksCollectionEditor.b("⤣Ⱕ欧䔩䀫嬭崯就䜳猵䀷䨹医䰽㐿硁繃ᕅⵇ㹉ཋ⅍㱏❑㥓㡕ᅗ⥙ṛ㉝ཟa䡣ၥ१ᡩ噫㱭ᕯ፱\u1073፵\u0a77", num));
			IL_00FE:
			throw new ArgumentException(HyperlinksCollectionEditor.b("⤣Ⱕ欧䔩䀫嬭崯就䜳猵䀷䨹医䰽㐿硁繃ᕅⵇ㹉ཋ⅍㱏❑㥓㡕ᅗ⥙ṛ㉝ཟa䡣ၥ१ᡩ噫㱭ᕯ፱\u1073፵\u0a77", num));
			IL_015B:
			columnExport.IsBlob = A_1.GetFieldType(columnExport.Number) == typeof(byte[]) && flag;
			return;
			IL_01A0:
			throw new NullReferenceException(HyperlinksCollectionEditor.b("⤣Ⱕ欧䔩䀫嬭崯就䜳猵䀷䨹医䰽㐿硁繃ᕅⵇ㹉ཋ⅍㱏❑㥓㡕ᅗ⥙ṛ㉝ཟa䡣ၥ१ᡩ噫ㅭὯձ\u1a73፵\u0a77㹹ᵻ\u0a7d\ue17f횁\ue583\ue485\ue487\uef89", num));
			IL_01C1:
			columnExport.IsBlob = this.ᜅ.Columns[columnExport.Number].DataType == typeof(byte[]) && columnExport.Length > 255;
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x0005E3FC File Offset: 0x0005D3FC
		private void ᜀ(int A_0, IDataReader A_1, DataTable A_2)
		{
			int num = 0;
			switch (0)
			{
			default:
			{
				ColumnExport columnExport;
				DataColumn dataColumn;
				for (;;)
				{
					columnExport = this[A_0];
					ExportSource exportSource = this.ᜃ;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (this.ᜅ == null)
							{
								num2 = 4;
								continue;
							}
							dataColumn = this.ᜅ.Columns[columnExport.Number];
							num2 = 5;
							continue;
						case 1:
							try
							{
								bool flag = (bool)spr\u2059.ᜀ(A_1.GetName(columnExport.Number), HyperlinksCollectionEditor.b("唛洝氟䴡䨣䄥", num), A_2);
								goto IL_009B;
							}
							catch
							{
								bool flag = false;
								goto IL_009B;
							}
							goto IL_01EA;
							IL_009B:
							num2 = 3;
							continue;
						case 2:
							switch (exportSource)
							{
							case ExportSource.SqlCommand:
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
									bool flag = false;
									num2 = 1;
									continue;
								}
								}
								break;
							case ExportSource.DataTable:
								num2 = 0;
								continue;
							default:
								num2 = 9;
								continue;
							}
							break;
						case 3:
						{
							bool flag;
							columnExport.IsMemo = A_1.GetFieldType(columnExport.Number) == typeof(string) && (flag || columnExport.Size > 255L);
							num2 = 6;
							continue;
						}
						case 4:
							goto IL_0096;
						case 5:
							goto IL_00F3;
						case 6:
							return;
						case 7:
							goto IL_01AC;
						case 8:
							goto IL_014A;
						case 9:
							if (true)
							{
							}
							num2 = 7;
							continue;
						}
						break;
						IL_0096:
						num2 = 8;
					}
				}
				IL_00F3:
				columnExport.IsMemo = dataColumn.DataType == typeof(string) && columnExport.Length > 255;
				return;
				IL_014A:
				throw new NullReferenceException(HyperlinksCollectionEditor.b("ᄛᐝ嘟䌡嘣\u1c25眧䔩嬫䀭唯䀱瀳圵䰷嬹栻弽∿⹁⅃橅桇❉㡋⩍橏őㅓ≕᭗㕙せ⭝ൟౡⵣᕥ╧ཀྵūŭ屯剱\u1773\u1a75୷䁹\u2d7b㭽\uf87f\uf281\ueb83\uf485ﲇ즉\ue38b\ue28d\ue58fﾑ望\ue595", num));
				IL_01AC:
				IL_01EA:
				columnExport.IsMemo = false;
				return;
			}
			}
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x0005E60C File Offset: 0x0005D60C
		public void Fill(bool exportLongColumn)
		{
			int num = 2;
			switch (0)
			{
			default:
				for (;;)
				{
					int num2 = 0;
					this.ᜀ();
					int num3 = 0;
					for (;;)
					{
						DataTable dataTable;
						switch (num3)
						{
						case 0:
							if (this.ᜂ == null)
							{
								num3 = 9;
								continue;
							}
							dataTable = null;
							num3 = 5;
							continue;
						case 1:
							if (this.ᜄ.Connection.State == ConnectionState.Closed)
							{
								num3 = 8;
								continue;
							}
							goto IL_0098;
						case 2:
							goto IL_011E;
						case 3:
							goto IL_0098;
						case 4:
							Monitor.Enter(this);
							num3 = 1;
							continue;
						case 5:
							if (this.ᜃ == ExportSource.SqlCommand)
							{
								num3 = 4;
								continue;
							}
							goto IL_011E;
						case 6:
							if (this.ᜀ is ExportBase)
							{
								num3 = 7;
								continue;
							}
							goto IL_011E;
						case 7:
							(this.ᜀ as ExportBase).SQLCommandSchema = dataTable;
							num3 = 2;
							continue;
						case 8:
							goto IL_0592;
						case 9:
							goto IL_0074;
						}
						break;
						IL_0098:
						if (true)
						{
						}
						spr\u2059.ᜀ = this.ᜄ.ExecuteReader(CommandBehavior.SchemaOnly);
						dataTable = spr\u2059.ᜀ.GetSchemaTable();
						num3 = 6;
						continue;
						IL_0592:
						this.ᜄ.Connection.Open();
						num3 = 3;
						continue;
						try
						{
							IL_011E:
							num3 = 26;
							for (;;)
							{
								int num5;
								switch (num3)
								{
								case 0:
									goto IL_02D6;
								case 1:
									if (this.ᜅ == null)
									{
										num3 = 12;
										continue;
									}
									num2 = this.ᜅ.Columns.Count;
									num3 = 21;
									continue;
								case 2:
								{
									ColumnExport columnExport = this.Add(new ColumnExport(this));
									int num4;
									columnExport.Number = num4;
									num3 = 25;
									continue;
								}
								case 3:
									if (spr\u2059.ᜀ.IsClosed)
									{
										num3 = 5;
										continue;
									}
									num2 = spr\u2059.ᜀ.FieldCount;
									num3 = 6;
									continue;
								case 4:
									goto IL_0376;
								case 5:
									goto IL_0295;
								case 6:
									goto IL_0376;
								case 7:
									goto IL_0540;
								case 8:
									if (num5 < num2)
									{
										int num4 = this.ᜀ(num5, exportLongColumn, spr\u2059.ᜀ, dataTable);
										num3 = 14;
										continue;
									}
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0354;
									default:
										if (false)
										{
										}
										num3 = 28;
										continue;
									}
									break;
								case 9:
									goto IL_01EA;
								case 10:
								{
									int num6;
									if (num6 >= base.Count)
									{
										num3 = 17;
										continue;
									}
									this.ᜂ(num6, spr\u2059.ᜀ);
									this.ᜅ(num6, spr\u2059.ᜀ, dataTable);
									this.ᜁ(num6, spr\u2059.ᜀ);
									this.ᜅ(num6);
									this.ᜄ(num6);
									this.ᜂ(num6, spr\u2059.ᜀ, dataTable);
									this.ᜁ(num6);
									this.ᜃ(num6);
									this.ᜂ(num6);
									this.ᜀ(num6, spr\u2059.ᜀ);
									this.ᜄ(num6, spr\u2059.ᜀ, dataTable);
									this.ᜃ(num6, spr\u2059.ᜀ, dataTable);
									this.ᜁ(num6, spr\u2059.ᜀ, dataTable);
									this.ᜀ(num6, spr\u2059.ᜀ, dataTable);
									this.ᜀ(num6);
									num6++;
									num3 = 23;
									continue;
								}
								case 11:
									goto IL_0376;
								case 12:
									goto IL_02D1;
								case 13:
									num3 = 4;
									continue;
								case 14:
								{
									int num4;
									if (num4 != -1)
									{
										num3 = 2;
										continue;
									}
									goto IL_03C9;
								}
								case 15:
								{
									ExportSource exportSource = this.ᜃ;
									num3 = 24;
									continue;
								}
								case 16:
									goto IL_0376;
								case 17:
									num3 = 7;
									continue;
								case 18:
									goto IL_03C4;
								case 19:
									goto IL_02D6;
								case 20:
									goto IL_0360;
								case 21:
									goto IL_0376;
								case 22:
									if (this.ᜆ == null)
									{
										goto IL_0354;
									}
									num2 = this.ᜆ.Columns.Count;
									num3 = 16;
									continue;
								case 23:
									goto IL_01EA;
								case 24:
								{
									ExportSource exportSource;
									switch (exportSource)
									{
									case ExportSource.SqlCommand:
										num3 = 27;
										continue;
									case ExportSource.DataTable:
										num3 = 1;
										continue;
									case ExportSource.ListView:
										num3 = 22;
										continue;
									default:
										num3 = 13;
										continue;
									}
									break;
								}
								case 25:
									goto IL_03C9;
								case 27:
									if (spr\u2059.ᜀ == null)
									{
										num3 = 18;
										continue;
									}
									num3 = 3;
									continue;
								case 28:
								{
									int num6 = 0;
									num3 = 9;
									continue;
								}
								}
								if (this.ᜂ.Count == 0)
								{
									num3 = 15;
									continue;
								}
								num2 = this.ᜂ.Count;
								num3 = 11;
								continue;
								IL_01EA:
								num3 = 10;
								continue;
								IL_02D6:
								num3 = 8;
								continue;
								IL_0354:
								num3 = 20;
								continue;
								IL_0376:
								num5 = 0;
								num3 = 19;
								continue;
								IL_03C9:
								num5++;
								num3 = 0;
							}
							IL_0295:
							throw new ArgumentException(HyperlinksCollectionEditor.b("ጝ⨟愡䬣䨥崧䜩䈫崭甯䨱䐳夵䨷丹ػнؿ⭁⡃⩅摇㱉ⵋ㱍橏ᝑⱓ♕㝗⡙⡛ᵝཟཡ\u0963॥٧䑩⡫\u0f6dѯ፱♳፵\u1977ṹ\u197b౽", num));
							IL_02D1:
							throw new NullReferenceException(HyperlinksCollectionEditor.b("ጝ⨟愡䬣䨥崧䜩䈫崭甯䨱䐳夵䨷丹ػнؿ⭁⡃⩅摇㱉ⵋ㱍橏\u0d51㭓⅕㙗㽙⹛\u1a5dşᙡգ㉥१ࡩk୭", num));
							IL_0360:
							throw new NullReferenceException(HyperlinksCollectionEditor.b("ጝ⨟愡䬣䨥崧䜩䈫崭甯䨱䐳夵䨷丹ػнؿ⭁⡃⩅摇㱉ⵋ㱍橏\u0d51㭓⅕㙗㽙⹛ቝय़ᅡ\u1063づŧཀྵ\u1b6b", num));
							IL_03C4:
							throw new ArgumentNullException(HyperlinksCollectionEditor.b("ጝ⨟愡䬣䨥崧䜩䈫崭甯䨱䐳夵䨷丹ػнؿ⭁⡃⩅摇㱉ⵋ㱍橏ᝑⱓ♕㝗⡙⡛ᵝཟཡ\u0963॥٧䑩⡫\u0f6dѯ፱♳፵\u1977ṹ\u197b౽", num));
							IL_0540:
							return;
						}
						finally
						{
							num3 = 0;
							for (;;)
							{
								switch (num3)
								{
								case 1:
									goto IL_058F;
								case 2:
									spr\u2059.ᜀ.Close();
									Monitor.Exit(this);
									num3 = 1;
									continue;
								}
								if (this.ᜃ != ExportSource.SqlCommand)
								{
									break;
								}
								num3 = 2;
							}
							IL_058F:;
						}
						goto IL_0592;
					}
				}
				IL_0074:
				throw new NullReferenceException(HyperlinksCollectionEditor.b("ጝ⨟愡䬣䨥崧䜩䈫崭甯䨱䐳夵䨷丹ػнؿ⭁⡃⩅摇㱉ⵋ㱍橏\u0d51㭓⅕㙗㽙⹛᭝ᡟቡ\u0b63ᑥᱧཀྵ\u086b⡭\u196f\u1771ᡳት୷", num));
			}
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x0005EC20 File Offset: 0x0005DC20
		public void AutoCalcColWidth()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					IEnumerator enumerator = base.GetEnumerator();
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0578;
						case 1:
							goto IL_003D;
						case 2:
							if (this.ᜃ == ExportSource.SqlCommand)
							{
								num = 0;
								continue;
							}
							goto IL_003D;
						case 3:
							try
							{
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
									{
										ColumnExport columnExport;
										columnExport.Width = columnExport.Caption.Length;
										num = 2;
										continue;
									}
									case 3:
										goto IL_050E;
									case 4:
										num = 3;
										continue;
									case 5:
									{
										if (!enumerator.MoveNext())
										{
											num = 4;
											continue;
										}
										ColumnExport columnExport = (ColumnExport)enumerator.Current;
										num = 6;
										continue;
									}
									case 6:
									{
										ColumnExport columnExport;
										if (columnExport.Caption.Length > columnExport.Width)
										{
											num = 0;
											continue;
										}
										break;
									}
									}
									IL_0492:
									num = 5;
									continue;
									goto IL_0492;
								}
								IL_050E:
								goto IL_0430;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable = enumerator as IDisposable;
									num = 2;
									for (;;)
									{
										switch (num)
										{
										case 0:
											goto IL_0565;
										case 1:
											goto IL_0575;
										case 2:
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												goto IL_0565;
											default:
												if (false)
												{
												}
												if (disposable != null)
												{
													num = 0;
													continue;
												}
												goto IL_0577;
											}
											break;
										}
										break;
										IL_0565:
										disposable.Dispose();
										num = 1;
									}
								}
								IL_0575:
								IL_0577:;
							}
							goto IL_0578;
						}
						break;
						IL_0430:
						num = 2;
						continue;
						try
						{
							IL_003D:
							for (;;)
							{
								spr\u2059.ᜀ(this.ᜃ, this.ᜅ, this.ᜆ);
								int num2 = 0;
								num = 25;
								for (;;)
								{
									int num3;
									switch (num)
									{
									case 0:
									{
										ColumnExport columnExport2;
										string text;
										if (columnExport2.Length < text.Length)
										{
											num = 3;
											continue;
										}
										goto IL_0302;
									}
									case 1:
										goto IL_0380;
									case 2:
										goto IL_0302;
									case 3:
									{
										ColumnExport columnExport2;
										string text;
										columnExport2.Length = text.Length;
										num = 2;
										continue;
									}
									case 4:
										num = 0;
										continue;
									case 5:
										this.ᜁ = 0;
										num = 18;
										continue;
									case 6:
										if (this.ᜁ >= this.ᜐ)
										{
											num = 24;
											continue;
										}
										goto IL_013B;
									case 7:
										goto IL_03A9;
									case 8:
										num = 6;
										continue;
									case 9:
										if (!spr\u2059.ᜀ(this.ᜃ, this.ᜅ, this.ᜆ, this.ᜁ, this.ᜐ, this.ᜏ))
										{
											num = 22;
											continue;
										}
										goto IL_03D2;
									case 10:
										goto IL_03A9;
									case 11:
										goto IL_03DE;
									case 12:
										num = 13;
										continue;
									case 13:
										if (this.ᜀ is DBFExport)
										{
											num = 16;
											continue;
										}
										goto IL_0302;
									case 14:
									{
										ColumnExport columnExport2;
										if (columnExport2.ColExportType == ColExportType.String)
										{
											num = 4;
											continue;
										}
										goto IL_0302;
									}
									case 15:
										if (this.ᜀ != null)
										{
											num = 12;
											continue;
										}
										goto IL_0302;
									case 16:
										num = 14;
										continue;
									case 17:
										spr\u2059.ᜀ(this.ᜃ, spr\u2059.ᜀ, this.ᜅ, ref this.ᜁ);
										this.ᜀ(this.ᜀ, this.ᜁ);
										Thread.Sleep(0);
										num = 28;
										continue;
									case 18:
										goto IL_014E;
									case 19:
									{
										ColumnExport columnExport2;
										string text;
										if (columnExport2.Width < text.Length)
										{
											num = 21;
											continue;
										}
										goto IL_01C7;
									}
									case 20:
										goto IL_01C7;
									case 21:
									{
										ColumnExport columnExport2;
										string text;
										columnExport2.Width = text.Length;
										num = 20;
										continue;
									}
									case 22:
										num = 23;
										continue;
									case 23:
										if (this.ᜐ != 0)
										{
											num = 8;
											continue;
										}
										goto IL_013B;
									case 24:
										goto IL_03D2;
									case 25:
										goto IL_0380;
									case 26:
										if (num2 >= this.ᜏ)
										{
											num = 5;
											continue;
										}
										spr\u2059.ᜀ(this.ᜃ, spr\u2059.ᜀ, this.ᜅ, ref this.ᜁ);
										num2++;
										num = 1;
										continue;
									case 27:
									{
										if (num3 >= base.Count)
										{
											num = 17;
											continue;
										}
										string text = spr\u2059.ᜀ(this.ᜃ, spr\u2059.ᜀ, this.ᜆ, this, this.ᜑ, this.\u1712, num3, this.ᜁ, this.ᜏ, true);
										ColumnExport columnExport2 = this[num3];
										num = 19;
										continue;
									}
									case 28:
										goto IL_014E;
									}
									break;
									IL_013B:
									num3 = 0;
									num = 7;
									continue;
									IL_014E:
									num = 9;
									continue;
									IL_01C7:
									num = 15;
									continue;
									IL_0302:
									num3++;
									num = 10;
									continue;
									IL_0380:
									num = 26;
									continue;
									IL_03A9:
									num = 27;
									continue;
									IL_03D2:
									num = 11;
								}
							}
							IL_03DE:
							goto IL_059F;
						}
						finally
						{
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_042D;
								case 1:
									spr\u2059.ᜀ.Close();
									Monitor.Exit(this);
									num = 0;
									continue;
								}
								if (this.ᜃ != ExportSource.SqlCommand)
								{
									break;
								}
								num = 1;
							}
							IL_042D:;
						}
						goto IL_0430;
						IL_0578:
						Monitor.Enter(this);
						spr\u2059.ᜀ = this.ᜄ.ExecuteReader();
						num = 1;
					}
				}
				IL_059F:
				if (true)
				{
				}
				return;
			}
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x0005F208 File Offset: 0x0005E208
		public int IndexOfName(string Name)
		{
			int num;
			for (;;)
			{
				if (true)
				{
				}
				num = 0;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return num;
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
							goto IL_0092;
						case 1:
							if (num >= base.Count)
							{
								num2 = 4;
								continue;
							}
							num2 = 3;
							continue;
						case 2:
							goto IL_0094;
						case 3:
							if (string.Compare(Name, this[num].Name, true) == 0)
							{
								num2 = 0;
								continue;
							}
							num++;
							num2 = 5;
							continue;
						case 4:
							return -1;
						case 5:
							goto IL_0094;
						}
						break;
						IL_0094:
						num2 = 1;
					}
					break;
				}
				}
			}
			return num;
			IL_0092:
			return num;
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x0005F2CC File Offset: 0x0005E2CC
		public void EmptyTags()
		{
			IEnumerator enumerator = base.GetEnumerator();
			try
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
							goto IL_005E;
						default:
							goto IL_008E;
						}
						break;
					case 3:
						goto IL_005E;
					case 4:
						num = 0;
						continue;
					}
					goto IL_0037;
					IL_005E:
					if (!enumerator.MoveNext())
					{
						num = 4;
						continue;
					}
					ColumnExport columnExport = (ColumnExport)enumerator.Current;
					columnExport.Tag = 0;
					num = 1;
					continue;
					IL_0056:
					num = 3;
					continue;
					IL_0037:
					goto IL_0056;
				}
				IL_008E:
				if (false)
				{
				}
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
							goto IL_00DC;
						case 1:
							disposable.Dispose();
							if (true)
							{
							}
							num = 0;
							continue;
						case 2:
							if (disposable != null)
							{
								num = 1;
								continue;
							}
							goto IL_00DE;
						}
						break;
					}
				}
				IL_00DC:
				IL_00DE:;
			}
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x0005F3C8 File Offset: 0x0005E3C8
		public bool GetColumnIsNull(int Index, IDataReader Reader)
		{
			int num = 12;
			ColumnExport columnExport;
			for (;;)
			{
				if (true)
				{
				}
				columnExport = this[Index];
				ExportSource exportSource = this.ᜃ;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_011E;
					case 1:
						num2 = 7;
						continue;
					case 2:
						if (Reader == null)
						{
							num2 = 4;
							continue;
						}
						num2 = 8;
						continue;
					case 3:
						switch (exportSource)
						{
						case ExportSource.SqlCommand:
							num2 = 2;
							continue;
						case ExportSource.DataTable:
							num2 = 6;
							continue;
						default:
							num2 = 1;
							continue;
						}
						break;
					case 4:
						goto IL_00BF;
					case 5:
						goto IL_0090;
					case 6:
						if (spr\u2059.ᜂ == null)
						{
							num2 = 5;
							continue;
						}
						goto IL_00EF;
					case 7:
						goto IL_00E0;
					case 8:
						if (Reader.IsClosed)
						{
							num2 = 0;
							continue;
						}
						goto IL_00E2;
					}
					break;
				}
			}
			IL_0090:
			throw new NullReferenceException(HyperlinksCollectionEditor.b("┧\u2029漫䄭尯䜱夳堵䬷缹䐻丽⼿ぁぃ籅片\u0d49⥋㩍ፏ㵑㡓⍕㕗㑙ᕛⵝ\u2e5fᝡࡣ\u0a65䑧ᱩ൫ᱭ䩯㝱\u0c73ٵ\u1777ࡹࡻ㵽\uef7f\uef81\ue983\ue985\ue687ꒉ쾋ﮍ\ue28f\ue091\uf193\uf895\uec97좙\uf39b\ue99d", num));
			IL_00BF:
			throw new ArgumentNullException(HyperlinksCollectionEditor.b("┧\u2029漫䄭尯䜱夳堵䬷缹䐻丽⼿ぁぃ籅片\u0d49⥋㩍ፏ㵑㡓⍕㕗㑙ᕛⵝ\u2e5fᝡࡣ\u0a65䑧ᱩ൫ᱭ䩯ⁱᅳ\u1775ᱷό\u0e7b", num));
			IL_00E0:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_011E:
				throw new ArgumentException(HyperlinksCollectionEditor.b("┧\u2029漫䄭尯䜱夳堵䬷缹䐻丽⼿ぁぃ籅片\u0d49⥋㩍ፏ㵑㡓⍕㕗㑙ᕛⵝ\u2e5fᝡࡣ\u0a65䑧ᱩ൫ᱭ䩯ⁱᅳ\u1775ᱷό\u0e7b", num));
			default:
				if (false)
				{
				}
				return false;
			}
			IL_00E2:
			return Reader.IsDBNull(columnExport.Number);
			IL_00EF:
			return spr\u2059.ᜂ.IsNull(columnExport.Number);
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x0005F52C File Offset: 0x0005E52C
		public bool ContainsBLOB()
		{
			switch (0)
			{
			default:
			{
				IEnumerator enumerator = base.GetEnumerator();
				bool flag;
				try
				{
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							num = 4;
							continue;
						case 1:
							goto IL_00C4;
						case 3:
							flag = true;
							num = 1;
							continue;
						case 4:
							goto IL_00D2;
						case 5:
						{
							ColumnExport columnExport;
							if (columnExport.IsBlob)
							{
								num = 3;
								continue;
							}
							goto IL_006F;
						}
						case 6:
							if (!enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							goto IL_008B;
						}
						goto IL_0051;
						IL_006F:
						num = 6;
						continue;
						IL_0051:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
						{
							IL_008B:
							ColumnExport columnExport = (ColumnExport)enumerator.Current;
							num = 5;
							break;
						}
						default:
							if (false)
							{
							}
							goto IL_006F;
						}
					}
					IL_00C4:
					return flag;
					IL_00D2:
					return false;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (disposable != null)
								{
									num = 1;
									continue;
								}
								goto IL_011B;
							case 1:
								disposable.Dispose();
								num = 2;
								continue;
							case 2:
								goto IL_0119;
							}
							break;
						}
					}
					IL_0119:
					IL_011B:
					if (true)
					{
					}
				}
				return flag;
			}
			}
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x0005F670 File Offset: 0x0005E670
		public bool ContainsMemo()
		{
			switch (0)
			{
			default:
			{
				IEnumerator enumerator = base.GetEnumerator();
				bool flag;
				try
				{
					int num = 4;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00C8;
						case 1:
						{
							ColumnExport columnExport;
							if (columnExport.IsMemo)
							{
								num = 5;
								continue;
							}
							goto IL_0065;
						}
						case 2:
							num = 0;
							continue;
						case 3:
							if (!enumerator.MoveNext())
							{
								num = 2;
								continue;
							}
							goto IL_0081;
						case 5:
							flag = true;
							num = 6;
							continue;
						case 6:
							goto IL_00BA;
						}
						goto IL_0047;
						IL_0065:
						num = 3;
						continue;
						IL_0047:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
						{
							IL_0081:
							ColumnExport columnExport = (ColumnExport)enumerator.Current;
							num = 1;
							break;
						}
						default:
							if (false)
							{
							}
							goto IL_0065;
						}
					}
					IL_00BA:
					goto IL_0112;
					IL_00C8:
					return false;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (disposable != null)
								{
									num = 2;
									continue;
								}
								goto IL_0111;
							case 1:
								goto IL_010F;
							case 2:
								disposable.Dispose();
								num = 1;
								continue;
							}
							break;
						}
					}
					IL_010F:
					IL_0111:;
				}
				IL_0112:
				if (true)
				{
				}
				return flag;
			}
			}
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x0005F7B4 File Offset: 0x0005E7B4
		public ColumnExport Add(ColumnExport Item)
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
			base.InnerList.Add(Item);
			return Item;
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x0005F800 File Offset: 0x0005E800
		public void AddRange(ColumnExport[] Items)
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
			base.InnerList.AddRange(Items);
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x0005F848 File Offset: 0x0005E848
		internal string ᜀ(string A_0)
		{
			if (this.\u1712 == null)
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
					return string.Empty;
				}
			}
			return this.\u1712(A_0);
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x0005F8A0 File Offset: 0x0005E8A0
		internal void ᜀ(object A_0, int A_1)
		{
			int num = 0;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 1:
					goto IL_0057;
				case 2:
					return;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0057:
					(this.ᜀ as ExportBase).ᜂ(A_0, A_1);
					num = 2;
					break;
				default:
					if (false)
					{
					}
					if (!(this.ᜀ is ExportBase))
					{
						return;
					}
					num = 1;
					break;
				}
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000953 RID: 2387 RVA: 0x0005F92C File Offset: 0x0005E92C
		public object Holder
		{
			get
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
				return this.ᜀ;
			}
		}

		/// <summary>
		/// Use this indexer to access the ColumnExport object by Index
		/// </summary>
		// Token: 0x17000040 RID: 64
		public ColumnExport this[int Index]
		{
			get
			{
				int num = 12;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (Index >= base.InnerList.Count)
						{
							num2 = 2;
							continue;
						}
						goto IL_00B1;
					case 2:
						goto IL_00AF;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0041;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					}
					if (Index < 0)
					{
						break;
					}
					num2 = 3;
				}
				IL_0041:
				throw new ArgumentOutOfRangeException(string.Format(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("愧䐩娫伭尯嬱倳礵䠷弹主弽㐿⭁⭃⡅ᝇ\u0349≋⩍㕏⩑᭓⍕ⱗᕙ㩛ᱝཟᝡ\u0a63ɥ᭧", num)), Index));
				IL_00AF:
				goto IL_0041;
				IL_00B1:
				return base.InnerList[Index] as ColumnExport;
			}
			set
			{
				int num = 15;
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
					num2 = 3;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00AC;
					case 1:
						num2 = 2;
						continue;
					case 2:
						if (Index >= base.InnerList.Count)
						{
							num2 = 0;
							continue;
						}
						goto IL_00AE;
					case 3:
						if (true)
						{
						}
						break;
					}
					if (Index < 0)
					{
						break;
					}
					num2 = 1;
				}
				IL_0065:
				throw new ArgumentOutOfRangeException(string.Format(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("截䌬央倰弲尴匶瘸䬺堼䴾\u2040㝂ⱄ⡆❈ᑊьⅎ㕐㙒ⵔᡖⱘ⽚ቜ㥞⍠\u0c62\u1064०൨ᡪ", num)), Index));
				IL_00AC:
				goto IL_0065;
				IL_00AE:
				base.InnerList[Index] = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x0005FB08 File Offset: 0x0005EB08
		public FormatsExport OwnerFormatsExport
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
				return this.ᜇ;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000957 RID: 2391 RVA: 0x0005FB4C File Offset: 0x0005EB4C
		// (set) Token: 0x06000958 RID: 2392 RVA: 0x0005FB90 File Offset: 0x0005EB90
		internal NormalFunc NormalFunc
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
				return this.\u1712;
			}
			set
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
				this.\u1712 = value;
			}
		}

		// Token: 0x040006FA RID: 1786
		private object ᜀ;

		// Token: 0x040006FB RID: 1787
		private byte[] \u2609\u0086\u00A3\u00A1;

		// Token: 0x040006FC RID: 1788
		private int ᜁ;

		// Token: 0x040006FD RID: 1789
		private StringListCollection ᜂ;

		// Token: 0x040006FE RID: 1790
		private ExportSource ᜃ;

		// Token: 0x040006FF RID: 1791
		private IDbCommand ᜄ;

		// Token: 0x04000700 RID: 1792
		private DataTable ᜅ;

		// Token: 0x04000701 RID: 1793
		private ListView ᜆ;

		// Token: 0x04000702 RID: 1794
		private int \u25D9\u0081\u00AE\u00AC;

		// Token: 0x04000703 RID: 1795
		private FormatsExport ᜇ;

		// Token: 0x04000704 RID: 1796
		private bool ᜈ;

		// Token: 0x04000705 RID: 1797
		private StringListCollection ᜉ;

		// Token: 0x04000706 RID: 1798
		private StringListCollection ᜊ;

		// Token: 0x04000707 RID: 1799
		private StringListCollection ᜋ;

		// Token: 0x04000708 RID: 1800
		private StringListCollection ᜌ;

		// Token: 0x04000709 RID: 1801
		private StringListCollection ᜍ;

		// Token: 0x0400070A RID: 1802
		private string \u2460\u0081\u008F\u00A0;

		// Token: 0x0400070B RID: 1803
		private StringListCollection ᜎ;

		// Token: 0x0400070C RID: 1804
		private int ᜏ;

		// Token: 0x0400070D RID: 1805
		private int ᜐ;

		// Token: 0x0400070E RID: 1806
		private CultureInfo ᜑ = CultureInfo.CurrentCulture;

		// Token: 0x0400070F RID: 1807
		private NormalFunc \u1712;
	}
}
