using System;
using Spire.Xls.Charts;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet.Collections;

namespace Spire.Xls.Core.Spreadsheet.Charts
{
	// Token: 0x020001AB RID: 427
	public class XlsChartFormatCollection : CollectionExtended<XlsChartFormat>
	{
		// Token: 0x060016EF RID: 5871 RVA: 0x000DD9EC File Offset: 0x000DC9EC
		internal XlsChartFormatCollection(spr\u1DF5 A_0, object A_1)
			: base(A_0, A_1)
		{
			this.ᜃ = new int[8];
			for (int i = 0; i < 8; i++)
			{
				this.ᜃ[i] = -1;
			}
			this.SetParents();
		}

		// Token: 0x060016F0 RID: 5872 RVA: 0x000DDA2C File Offset: 0x000DCA2C
		protected internal void SetParents()
		{
			int num = 18;
			this.ᜄ = (sprᾹ)base.FindParent(typeof(sprᾹ));
			if (this.ᜄ == null)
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
					throw new ApplicationException(RecordTableEnumerator.b("ᡇ⭉㹋⭍㹏♑瑓㥕㩗す㥛㵝ᑟ䉡ݣݥ٧ѩ\u036b\u1a6d偯\u1071ᅳ噵ṷᕹॻၽ\ue47f겁", num));
				}
			}
		}

		// Token: 0x060016F1 RID: 5873 RVA: 0x000DDAAC File Offset: 0x000DCAAC
		public void SerializeDataToList(RecordArrayList records)
		{
			int num = 7;
			int num2 = 2;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					if (num3 >= base.Count)
					{
						goto IL_00C3;
					}
					if (true)
					{
					}
					base.List[num3].SerializeDataToList(records);
					num3++;
					num2 = 4;
					continue;
				case 1:
					goto IL_0046;
				case 3:
					return;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C3;
					default:
						if (false)
						{
						}
						goto IL_00AF;
					}
					break;
				case 5:
					goto IL_00AF;
				}
				if (records == null)
				{
					num2 = 1;
					continue;
				}
				num3 = 0;
				num2 = 5;
				continue;
				IL_00AF:
				num2 = 0;
				continue;
				IL_00C3:
				num2 = 3;
			}
			IL_0046:
			throw new ArgumentNullException(RecordTableEnumerator.b("似娾≀ⱂ㝄⍆㩈", num));
		}

		// Token: 0x1700085F RID: 2143
		public XlsChartFormat this[int index]
		{
			get
			{
				int num = 11;
				if (this.ᜃ[index] == -1)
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
						throw new ArgumentException(RecordTableEnumerator.b("ࡀⵂ⅄≆ㅈ歊≌㩎═獒㩔ㅖ祘㥚㉜⩞འݢᙤ䥦", num));
					}
				}
				return base.List[this.ᜃ[index]];
			}
		}

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x060016F3 RID: 5875 RVA: 0x000DDC04 File Offset: 0x000DCC04
		public bool IsPrimary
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
				return this.ᜄ.ᜁ();
			}
		}

		/// <summary>
		/// Returns true if this collection is primary and contain series that need
		/// secondary axis.
		/// </summary>
		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x060016F4 RID: 5876 RVA: 0x000DDC4C File Offset: 0x000DCC4C
		public bool NeedSecondaryAxis
		{
			get
			{
				int num = 0;
				XlsChartFormat xlsChartFormat;
				for (;;)
				{
					TBIFFRecord tbiffrecord;
					switch (num)
					{
					case 1:
						if (!xlsChartFormat.Is3D)
						{
							num = 2;
							continue;
						}
						if (true)
						{
						}
						num = 12;
						continue;
					case 2:
						num = 4;
						continue;
					case 3:
						goto IL_00D3;
					case 4:
						if (Array.IndexOf<TBIFFRecord>(XlsChartFormatCollection.ᜂ, tbiffrecord) == -1)
						{
							num = 7;
							continue;
						}
						num = 10;
						continue;
					case 5:
						if (base.Count < 1)
						{
							num = 3;
							continue;
						}
						goto IL_0127;
					case 6:
						num = 5;
						continue;
					case 7:
						num = 8;
						continue;
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0127;
						default:
							if (false)
							{
							}
							if (tbiffrecord == TBIFFRecord.ChartBar)
							{
								num = 9;
								continue;
							}
							num = 11;
							continue;
						}
						break;
					case 9:
						num = 13;
						continue;
					case 10:
						goto IL_00AE;
					case 11:
						goto IL_0062;
					case 12:
						goto IL_00FB;
					case 13:
						goto IL_00E0;
					}
					if (this.IsPrimary)
					{
						num = 6;
						continue;
					}
					return false;
					IL_0127:
					xlsChartFormat = base.List[0];
					tbiffrecord = xlsChartFormat.FormatRecordType;
					num = 1;
				}
				IL_0062:
				return false;
				IL_00AE:
				return true;
				IL_00D3:
				return false;
				IL_00E0:
				return xlsChartFormat.IsHorizontalBar;
				IL_00FB:
				return false;
			}
		}

		// Token: 0x060016F5 RID: 5877 RVA: 0x000DDDC0 File Offset: 0x000DCDC0
		public new XlsChartFormat Add(XlsChartFormat format)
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
			return this.Add(format, false);
		}

		// Token: 0x060016F6 RID: 5878 RVA: 0x000DDE04 File Offset: 0x000DCE04
		public XlsChartFormat Add(XlsChartFormat format, bool bCanReplace)
		{
			int num = 7;
			int num2 = 5;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					num2 = 3;
					continue;
				case 1:
					return format;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0045;
					default:
						if (false)
						{
						}
						if (num3 >= 0)
						{
							num2 = 0;
							continue;
						}
						goto IL_004F;
					}
					break;
				case 3:
					if (!bCanReplace)
					{
						num2 = 6;
						continue;
					}
					base[num3] = format;
					num2 = 7;
					continue;
				case 4:
					goto IL_004D;
				case 6:
					goto IL_004F;
				case 7:
					return format;
				}
				goto IL_0039;
				IL_0045:
				num2 = 4;
				continue;
				IL_0039:
				if (format == null)
				{
					goto IL_0045;
				}
				int drawingZOrder = format.DrawingZOrder;
				num3 = this.ᜃ[drawingZOrder];
				num2 = 2;
				continue;
				IL_004F:
				base.Add(format);
				num3 = base.Count - 1;
				format = this.ᜄ.ᜆ().AddFormat(format, drawingZOrder, num3, this.IsPrimary);
				if (true)
				{
				}
				num2 = 1;
			}
			IL_004D:
			throw new ArgumentNullException(RecordTableEnumerator.b("嬼倾㍀⹂⑄㍆", num));
		}

		// Token: 0x060016F7 RID: 5879 RVA: 0x000DDF40 File Offset: 0x000DCF40
		public XlsChartFormat FindOrAdd(XlsChartFormat formatToAdd)
		{
			switch (0)
			{
			default:
			{
				XlsChartFormat xlsChartFormat;
				for (;;)
				{
					xlsChartFormat = null;
					int num = 0;
					int count = base.Count;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return xlsChartFormat;
						case 1:
							goto IL_00F3;
						case 2:
							IL_0080:
							xlsChartFormat = this.Add(formatToAdd, false);
							if (true)
							{
							}
							num2 = 0;
							continue;
						case 3:
							goto IL_0062;
						case 4:
						{
							if (num >= count)
							{
								num2 = 5;
								continue;
							}
							XlsChartFormat xlsChartFormat2 = base.InnerList[num];
							num2 = 7;
							continue;
						}
						case 5:
							goto IL_0062;
						case 6:
						{
							XlsChartFormat xlsChartFormat2;
							xlsChartFormat = xlsChartFormat2;
							num2 = 3;
							continue;
						}
						case 7:
						{
							XlsChartFormat xlsChartFormat2;
							if (formatToAdd == xlsChartFormat2)
							{
								num2 = 6;
								continue;
							}
							num++;
							num2 = 8;
							continue;
						}
						case 8:
							goto IL_00F3;
						case 9:
							if (xlsChartFormat == null)
							{
								num2 = 2;
								continue;
							}
							return xlsChartFormat;
						}
						break;
						IL_0062:
						num2 = 9;
						continue;
						IL_00F3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0080;
						default:
							if (false)
							{
							}
							num2 = 4;
							break;
						}
					}
				}
				return xlsChartFormat;
			}
			}
		}

		// Token: 0x060016F8 RID: 5880 RVA: 0x000DE084 File Offset: 0x000DD084
		public bool ContainsIndex(int index)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0077:
				num = 0;
				break;
			case 1:
				goto IL_0020;
			default:
				goto IL_0020;
			}
			for (;;)
			{
				IL_0038:
				switch (num)
				{
				case 0:
					goto IL_007F;
				case 1:
					num = 3;
					continue;
				case 2:
					if (true)
					{
					}
					break;
				case 3:
					goto IL_0073;
				}
				if (index >= 8)
				{
					return false;
				}
				num = 1;
			}
			IL_0073:
			if (index >= 0)
			{
				goto IL_0077;
			}
			return false;
			IL_007F:
			return this.ᜃ[index] != -1;
			IL_0020:
			if (false)
			{
			}
			num = 2;
			goto IL_0038;
		}

		// Token: 0x060016F9 RID: 5881 RVA: 0x000DE114 File Offset: 0x000DD114
		public new void Remove(XlsChartFormat toRemove)
		{
			int num = 12;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0071;
			}
			if (false)
			{
			}
			switch (0)
			{
			default:
			{
				int num2 = 0;
				int drawingZOrder;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_00C4;
					case 2:
					{
						XlsChartSeries xlsChartSeries;
						if (xlsChartSeries.ᜅ(drawingZOrder) != 0)
						{
							if (true)
							{
							}
							num2 = 1;
							continue;
						}
						goto IL_00DA;
					}
					case 3:
						goto IL_0071;
					}
					if (toRemove == null)
					{
						num2 = 3;
					}
					else
					{
						drawingZOrder = toRemove.DrawingZOrder;
						XlsChart ᜅ = this.ᜄ.ᜅ;
						XlsChartSeries xlsChartSeries = ᜅ.Series;
						num2 = 2;
					}
				}
				IL_00C4:
				throw new ArgumentException(RecordTableEnumerator.b("၁⅃⭅❇㱉⥋湍㙏㵑♓㭕㥗⹙籛㡝şୡࡣ\u0365౧䑩", num));
				IL_00DA:
				int num3 = this.ᜃ[drawingZOrder];
				base.RemoveAt(num3);
				this.ᜃ[drawingZOrder] = -1;
				this.ᜄ.ᜆ().RemoveFormat(num3, drawingZOrder, this.IsPrimary);
				return;
			}
			}
			IL_0071:
			throw new ArgumentNullException(RecordTableEnumerator.b("㙁⭃ᑅⵇ❉⍋㡍㕏", num));
		}

		// Token: 0x060016FA RID: 5882 RVA: 0x000DE22C File Offset: 0x000DD22C
		public void UpdateIndexesAfterRemove(int removeIndex)
		{
			for (;;)
			{
				int num = 0;
				int num2 = 4;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						this.ᜃ[num] = this.ᜃ[num] - 1;
						num2 = 1;
						continue;
					case 1:
						goto IL_0042;
					case 2:
						goto IL_008C;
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
							if (num >= 8)
							{
								num2 = 6;
								continue;
							}
							num2 = 5;
							continue;
						}
						break;
					case 4:
						goto IL_008C;
					case 5:
						if (this.ᜃ[num] > removeIndex)
						{
							num2 = 0;
							continue;
						}
						goto IL_0042;
					case 6:
						return;
					}
					break;
					IL_0042:
					num++;
					num2 = 2;
					continue;
					IL_008C:
					num2 = 3;
				}
			}
		}

		// Token: 0x060016FB RID: 5883 RVA: 0x000DE300 File Offset: 0x000DD300
		public void UpdateSeriesByChartGroup(int newIndex, int OldIndex)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					IL_004F:
					XlsChart ᜅ = this.ᜄ.ᜅ;
					XlsChartSeries xlsChartSeries = ᜅ.Series;
					int num = 0;
					int count = xlsChartSeries.Count;
					if (true)
					{
					}
					int num2 = 5;
					for (;;)
					{
						XlsChartSerie xlsChartSerie;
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
								goto IL_00E0;
							case 1:
								goto IL_007E;
							case 2:
								if (num >= count)
								{
									num2 = 4;
									continue;
								}
								xlsChartSerie = (XlsChartSerie)xlsChartSeries[num];
								num2 = 3;
								continue;
							case 3:
								if (xlsChartSerie.ChartGroup == OldIndex)
								{
									num2 = 0;
									continue;
								}
								goto IL_007E;
							case 4:
								return;
							case 5:
								goto IL_00E2;
							case 6:
								goto IL_00E2;
							}
							goto IL_004F;
							IL_007E:
							num++;
							num2 = 6;
							continue;
							IL_00E2:
							num2 = 2;
							continue;
						}
						IL_00E0:
						xlsChartSerie.ChartGroup = newIndex;
						num2 = 1;
					}
				}
				return;
			}
		}

		// Token: 0x060016FC RID: 5884 RVA: 0x000DE410 File Offset: 0x000DD410
		public new void Clear()
		{
			int num;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				for (;;)
				{
					IL_001E:
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						goto IL_0058;
					case 1:
						goto IL_0058;
					case 2:
						if (num2 >= 8)
						{
							num = 3;
							continue;
						}
						this.ᜃ[num2] = -1;
						num2++;
						num = 1;
						continue;
					case 3:
						return;
					}
					goto IL_0046;
					IL_0058:
					num = 2;
				}
				return;
			default:
				if (false)
				{
				}
				break;
			}
			IL_0046:
			base.Clear();
			num2 = 0;
			num = 0;
			goto IL_001E;
		}

		// Token: 0x060016FD RID: 5885 RVA: 0x000DE4A4 File Offset: 0x000DD4A4
		public override object Clone(object parent)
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
			XlsChartFormatCollection xlsChartFormatCollection = (ChartFormatCollection)base.Clone(parent);
			xlsChartFormatCollection.ᜃ = spr\u1CD3.ᜀ(this.ᜃ);
			return xlsChartFormatCollection;
		}

		// Token: 0x060016FE RID: 5886 RVA: 0x000DE500 File Offset: 0x000DD500
		public void SetIndex(int index, int Value)
		{
			int num = 15;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0072;
				case 1:
					num2 = 6;
					continue;
				case 2:
					if (true)
					{
					}
					num2 = 4;
					continue;
				case 3:
					if (index < 0)
					{
						goto IL_00CA;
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
				case 4:
					if (Value >= 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_00CA;
				case 6:
					if (Value >= base.List.Count)
					{
						num2 = 0;
						continue;
					}
					goto IL_00DE;
				case 7:
					num2 = 3;
					continue;
				}
				IL_0039:
				if (index < 8)
				{
					num2 = 7;
					continue;
				}
				break;
				goto IL_0039;
			}
			IL_0072:
			IL_00CA:
			throw new ArgumentException(RecordTableEnumerator.b("\u0c44⥆ⵈ⹊㕌潎㡐⁒畔㡖ⱘ⽚絜ぞݠ䍢ݤࡦᱨժ६ᱮ", num));
			IL_00DE:
			this.ᜃ[index] = Value;
		}

		// Token: 0x060016FF RID: 5887 RVA: 0x000DE5F4 File Offset: 0x000DD5F4
		public void UpdateFormatsOnAdding(int index)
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
			XlsChartFormat xlsChartFormat = this[index];
			xlsChartFormat.DrawingZOrder = index + 1;
			this.UpdateSeriesByChartGroup(index + 1, index);
			this.ᜃ[index + 1] = this.ᜃ[index];
			this.ᜃ[index] = -1;
		}

		// Token: 0x06001700 RID: 5888 RVA: 0x000DE668 File Offset: 0x000DD668
		public void UpdateFormatsOnRemoving(int index)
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
			XlsChartFormat xlsChartFormat = this[index];
			xlsChartFormat.DrawingZOrder = index - 1;
			this.UpdateSeriesByChartGroup(index - 1, index);
			this.ᜃ[index - 1] = this.ᜃ[index];
			this.ᜃ[index] = -1;
		}

		// Token: 0x06001701 RID: 5889 RVA: 0x000DE6DC File Offset: 0x000DD6DC
		protected internal XlsChartFormat GetFormat(int iOrder, bool bDelete)
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				int num2;
				int num3;
				int num4;
				int num5;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0152:
					this.ᜃ[iOrder] = -1;
					base.RemoveAt(num2);
					num3 = 0;
					num4 = this.ᜃ.Length;
					num5 = 4;
					break;
				default:
					if (false)
					{
					}
					goto IL_0068;
				}
				for (;;)
				{
					IL_0035:
					switch (num5)
					{
					case 0:
						goto IL_010E;
					case 1:
						goto IL_010C;
					case 2:
					{
						int num6 = (this.ᜃ[num3] = num6 - 1);
						if (true)
						{
						}
						num5 = 3;
						continue;
					}
					case 3:
						goto IL_0140;
					case 4:
						goto IL_010E;
					case 5:
					{
						if (num3 >= num4)
						{
							num5 = 9;
							continue;
						}
						int num6 = this.ᜃ[num3];
						num5 = 10;
						continue;
					}
					case 6:
					{
						if (num2 == -1)
						{
							num5 = 7;
							continue;
						}
						XlsChartFormat xlsChartFormat = base.List[num2];
						num5 = 8;
						continue;
					}
					case 7:
						goto IL_0087;
					case 8:
					{
						if (bDelete)
						{
							num5 = 1;
							continue;
						}
						XlsChartFormat xlsChartFormat;
						return xlsChartFormat;
					}
					case 9:
					{
						XlsChartFormat xlsChartFormat;
						return xlsChartFormat;
					}
					case 10:
					{
						int num6;
						if (num6 > num2)
						{
							num5 = 2;
							continue;
						}
						goto IL_0140;
					}
					}
					goto IL_0068;
					IL_010E:
					num5 = 5;
					continue;
					IL_0140:
					num3++;
					num5 = 0;
				}
				IL_0087:
				throw new ArgumentException(RecordTableEnumerator.b("╂⩄㕆⑈⩊㥌潎㉐㉒㭔㥖㙘⽚絜㵞Ѡ䍢\u0364ࡦᱨժ६䅮", num));
				IL_010C:
				goto IL_0152;
				IL_0068:
				num2 = this.ᜃ[iOrder];
				num5 = 6;
				goto IL_0035;
			}
			}
		}

		// Token: 0x06001702 RID: 5890 RVA: 0x000DE868 File Offset: 0x000DD868
		protected internal void AddFormat(XlsChartFormat format)
		{
			int num = 17;
			while (!(format == null))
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
					if (true)
					{
					}
					int drawingZOrder = format.DrawingZOrder;
					base.Add(format);
					int num2 = base.Count - 1;
					this.ᜃ[drawingZOrder] = num2;
					return;
				}
				}
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("ⅆ♈㥊⁌⹎═", num));
		}

		// Token: 0x06001703 RID: 5891 RVA: 0x000DE8EC File Offset: 0x000DD8EC
		// Note: this type is marked as 'beforefieldinit'.
		static XlsChartFormatCollection()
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
			XlsChartFormatCollection.ᜂ = new TBIFFRecord[]
			{
				TBIFFRecord.ChartPie,
				TBIFFRecord.ChartRadar,
				TBIFFRecord.ChartRadarArea,
				TBIFFRecord.ChartBoppop
			};
		}

		// Token: 0x04000F87 RID: 3975
		private int \u25D8\u00A6\u009B\u00A7;

		// Token: 0x04000F88 RID: 3976
		private new const int ᜀ = -1;

		// Token: 0x04000F89 RID: 3977
		private float \u2460\u009B\u00A9\u00A0;

		// Token: 0x04000F8A RID: 3978
		internal new const int ᜁ = 8;

		// Token: 0x04000F8B RID: 3979
		private new static readonly TBIFFRecord[] ᜂ;

		// Token: 0x04000F8C RID: 3980
		private bool[] \u25D8ª\u0080\u0081;

		// Token: 0x04000F8D RID: 3981
		private int[] ᜃ;

		// Token: 0x04000F8E RID: 3982
		private float \u25D9\u00B0\u0099\u0090;

		// Token: 0x04000F8F RID: 3983
		private sprᾹ ᜄ;
	}
}
