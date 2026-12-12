using System;
using System.Collections;
using System.Collections.Generic;

namespace Spire.Xls.Core.Spreadsheet.Collections
{
	// Token: 0x02000017 RID: 23
	public class XlsStylesCollection : CollectionExtended<IStyle>, IStyles
	{
		// Token: 0x0600011C RID: 284 RVA: 0x00005FA8 File Offset: 0x00004FA8
		internal XlsStylesCollection(spr\u1DF5 A_0, object A_1)
		{
			int num = 9;
			this.ᜀ = new Dictionary<XlsStyle, XlsStyle>();
			base..ctor(A_0, A_1);
			this.ᜁ = new Dictionary<string, XlsStyle>();
			object obj = base.FindParent(typeof(XlsWorkbook));
			if (obj == null)
			{
				throw new ArgumentException(RecordTableEnumerator.b("氾㕀㩂⥄≆楈⡊≌⍎㵐㙒㙔⍖じ㑚㍜罞ౠᙢᙤ፦䥨४\u086c佮ᡰᵲ啴⁶ᙸॺᙼᵾ\uee80\uec82\uee84Ꞇ\ue688\ue98a\ue78c\uea8e\uf290\ue792떔\ue396\ueb98ﺚ\uf89c놞", num));
			}
			this.ᜃ = (XlsWorkbook)obj;
			this.ᜄ = new EventHandler(this.ᜁ);
			this.ᜅ = new EventHandler(this.ᜀ);
		}

		// Token: 0x1700007F RID: 127
		public IStyle this[string name]
		{
			get
			{
				int num = 11;
				XlsStyle xlsStyle;
				if (!this.ᜁ.TryGetValue(name, out xlsStyle))
				{
					for (;;)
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
							goto IL_0043;
						}
					}
					IL_0043:
					if (false)
					{
					}
					throw new ArgumentException(RecordTableEnumerator.b("ቀ㝂㱄⭆ⱈ歊⍌⹎㱐㙒畔㑖㡘㕚㍜ぞᕠ䍢ݤɦ䥨൪ɬ\u1a6eὰ\u1772孴坶㝸\u1a7aၼ\u1a7e뮀ꎂ", num) + name, RecordTableEnumerator.b("㝀≂⥄㉆ⱈ", num));
				}
				return xlsStyle;
			}
		}

		// Token: 0x0600011E RID: 286 RVA: 0x000060B8 File Offset: 0x000050B8
		protected internal IStyle Add(string name, object BasedOn)
		{
			int num = 14;
			int num2 = 10;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00DA;
				case 1:
				{
					if (this.ᜁ.ContainsKey(name))
					{
						num2 = 3;
						continue;
					}
					IStyle style = null;
					num2 = 8;
					continue;
				}
				case 2:
				{
					IStyle style = base.AppImplementation.ᜀ(this.ᜃ, name);
					num2 = 9;
					continue;
				}
				case 3:
					goto IL_00D5;
				case 4:
					if (BasedOn is XlsStyle)
					{
						num2 = 15;
						continue;
					}
					goto IL_00DA;
				case 5:
					goto IL_00DA;
				case 6:
				{
					IStyle style;
					if (style != null)
					{
						num2 = 14;
						continue;
					}
					return style;
				}
				case 7:
					if (BasedOn is string)
					{
						num2 = 12;
						continue;
					}
					num2 = 4;
					continue;
				case 8:
					if (BasedOn == null)
					{
						num2 = 2;
						continue;
					}
					num2 = 7;
					continue;
				case 9:
					goto IL_00DA;
				case 11:
				{
					IStyle style;
					return style;
				}
				case 12:
				{
					if (true)
					{
					}
					IStyle style = base.AppImplementation.ᜀ(this.ᜃ, name, (XlsStyle)this[(string)BasedOn]);
					goto IL_01CA;
				}
				case 13:
					goto IL_0064;
				case 14:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01CA;
					default:
					{
						if (false)
						{
						}
						IStyle style;
						base.Add(style);
						num2 = 11;
						continue;
					}
					}
					break;
				case 15:
				{
					IStyle style = base.AppImplementation.ᜀ(this.ᜃ, name, (XlsStyle)BasedOn);
					num2 = 0;
					continue;
				}
				}
				if (name == null)
				{
					num2 = 13;
					continue;
				}
				num2 = 1;
				continue;
				IL_00DA:
				num2 = 6;
				continue;
				IL_01CA:
				num2 = 5;
			}
			IL_0064:
			throw new ArgumentNullException(RecordTableEnumerator.b("⩃❅╇⽉", num));
			IL_00D5:
			throw new ArgumentException(RecordTableEnumerator.b("C㍅㡇♉╋ⵍㅏ♑ㅓ㉕硗⥙⡛❝\u0c5fݡ䑣ࡥ१ݩ५乭ᡯ፱ݳ噵\u1a77ό\u197bၽꁿ\ue481\ueb83\uf385\ue687\uee89ꊋ", num));
		}

		// Token: 0x0600011F RID: 287 RVA: 0x000062C4 File Offset: 0x000052C4
		protected internal IStyle Add(string name)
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
			return this.Add(name, null);
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00006308 File Offset: 0x00005308
		protected internal IStyles Merge(object Workbook)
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
			return this.Merge(Workbook, false);
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0000634C File Offset: 0x0000534C
		protected internal IStyles Merge(object Workbook, bool overwrite)
		{
			int num = 6;
			int num2 = 1;
			XlsWorkbook xlsWorkbook;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_008C;
				case 2:
					goto IL_00BC;
				case 3:
					if (!(Workbook is XlsWorkbook))
					{
						num2 = 0;
						continue;
					}
					xlsWorkbook = (XlsWorkbook)Workbook;
					goto IL_00B1;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B1;
					default:
						goto IL_005A;
					}
					break;
				}
				if (Workbook == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 3;
				continue;
				IL_00B1:
				num2 = 2;
			}
			IL_005A:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("欻儽㈿⥁♃⥅❇ⅉ", num));
			IL_008C:
			if (true)
			{
			}
			throw new ArgumentException(RecordTableEnumerator.b("画倽㘿⍁⡃⽅ⱇ橉㭋⅍≏㥑㙓㥕㝗ㅙ牛", num));
			IL_00BC:
			this.ᜀ(xlsWorkbook, overwrite ? StyleMergeType.Replace : StyleMergeType.Leave);
			return this;
		}

		/// <summary>
		/// Removes style from the colleciton.
		/// </summary>
		/// <param name="styleName">Style to remove.</param>
		// Token: 0x06000122 RID: 290 RVA: 0x0000642C File Offset: 0x0000542C
		public void Remove(string styleName)
		{
			int num = 2;
			XlsStyle xlsStyle;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					if (xlsStyle.BuiltIn)
					{
						num = 1;
						continue;
					}
					goto IL_00D4;
				case 1:
					goto IL_0060;
				case 3:
					num = 5;
					continue;
				case 4:
					if (xlsStyle != null)
					{
						num = 7;
						continue;
					}
					return;
				case 5:
					if (styleName.Length == 0)
					{
						num = 6;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0060;
					default:
						if (false)
						{
						}
						this.ᜁ.TryGetValue(styleName, out xlsStyle);
						num = 4;
						continue;
					}
					break;
				case 6:
					goto IL_00D0;
				case 7:
					num = 0;
					continue;
				}
				if (styleName == null)
				{
					return;
				}
				num = 3;
			}
			IL_0060:
			return;
			IL_00D0:
			return;
			IL_00D4:
			int extendedFormatIndex = xlsStyle.ExtendedFormatIndex;
			this.ᜀ.Remove(xlsStyle);
			base.Remove(xlsStyle);
			this.ᜁ.Remove(styleName);
			XlsWorkbook workbook = xlsStyle.Workbook;
			workbook.RemoveExtenededFormatIndex(extendedFormatIndex);
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00006544 File Offset: 0x00005544
		protected internal new void Add(IStyle style)
		{
			int num = 7;
			switch (0)
			{
			default:
				for (;;)
				{
					for (;;)
					{
						string name = style.Name;
						int num2 = 11;
						for (;;)
						{
							bool flag;
							bool flag2;
							switch (num2)
							{
							case 0:
								goto IL_01C3;
							case 1:
								if (!flag)
								{
									num2 = 12;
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
									num2 = 4;
									continue;
								}
								break;
							case 2:
								num2 = 7;
								continue;
							case 3:
							{
								XlsStyle xlsStyle;
								XlsStyle xlsStyle2;
								if (xlsStyle.Index != xlsStyle2.Index)
								{
									num2 = 14;
									continue;
								}
								num2 = 5;
								continue;
							}
							case 4:
								num2 = 10;
								continue;
							case 5:
								flag2 = true;
								goto IL_0209;
							case 6:
							{
								XlsStyle xlsStyle2;
								if (!xlsStyle2.BuiltIn)
								{
									num2 = 2;
									continue;
								}
								goto IL_0246;
							}
							case 7:
								if (!this.ᜃ.Loading)
								{
									num2 = 8;
									continue;
								}
								goto IL_0246;
							case 8:
								goto IL_010D;
							case 9:
								if (true)
								{
								}
								flag2 = false;
								goto IL_0209;
							case 10:
							{
								XlsStyle xlsStyle;
								XlsStyle xlsStyle2;
								if (xlsStyle.BuiltIn == xlsStyle2.BuiltIn)
								{
									num2 = 0;
									continue;
								}
								goto IL_0246;
							}
							case 11:
								if (this.ᜁ(name))
								{
									num2 = 15;
									continue;
								}
								goto IL_0246;
							case 12:
							{
								XlsStyle xlsStyle;
								if (xlsStyle.BuiltIn)
								{
									num2 = 16;
									continue;
								}
								num2 = 6;
								continue;
							}
							case 13:
								goto IL_00A7;
							case 14:
								num2 = 9;
								continue;
							case 15:
							{
								XlsStyle xlsStyle = (XlsStyle)style;
								XlsStyle xlsStyle2;
								this.ᜁ.TryGetValue(name, out xlsStyle2);
								num2 = 3;
								continue;
							}
							case 16:
							{
								XlsStyle xlsStyle;
								this.ᜁ[name] = xlsStyle;
								num2 = 13;
								continue;
							}
							}
							break;
							IL_0209:
							flag = flag2;
							num2 = 1;
						}
					}
				}
				IL_00A7:
				goto IL_0246;
				IL_010D:
				throw new ArgumentException(string.Format(RecordTableEnumerator.b("礼䨾ㅀ⽂ⱄ⑆⡈㽊⡌⭎煐⁒⅔⹖㕘㹚絜ㅞ`\u0e62d䝦Ũ੪Ṭ佮፰ᙲ\u1074\u1976奸ᵺቼ\u0a7e\uef80\ue782ꖄ붆", num), style.Name));
				IL_01C3:
				throw new ArgumentException(string.Format(RecordTableEnumerator.b("礼䨾ㅀ⽂ⱄ⑆⡈㽊⡌⭎煐⁒⅔⹖㕘㹚絜ㅞ`\u0e62d䝦Ũ੪Ṭ佮፰ᙲ\u1074\u1976奸ᵺቼ\u0a7e\uef80\ue782ꮄ", num), style.Name));
				IL_0246:
				base.Add(style);
				return;
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000067A0 File Offset: 0x000057A0
		protected internal void Add(IStyle style, bool bReplace)
		{
			int num = 8;
			int num2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_013C;
				case 1:
					return;
				case 2:
					if (base.List[num2].Name == style.Name)
					{
						num = 0;
						continue;
					}
					num2++;
					num = 6;
					continue;
				case 3:
				{
					num2 = 0;
					int count = base.List.Count;
					num = 5;
					continue;
				}
				case 4:
				{
					int count;
					if (num2 >= count)
					{
						num = 1;
						continue;
					}
					num = 2;
					continue;
				}
				case 5:
					goto IL_0070;
				case 6:
					goto IL_0070;
				case 7:
					goto IL_00D9;
				case 9:
					if (bReplace)
					{
						num = 3;
						continue;
					}
					return;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0070;
					default:
						if (false)
						{
						}
						num = 9;
						continue;
					}
					break;
				}
				if (this.ᜁ(style.Name))
				{
					num = 10;
					continue;
				}
				base.Add(style);
				if (true)
				{
				}
				num = 7;
				continue;
				IL_0070:
				num = 4;
			}
			return;
			IL_00D9:
			return;
			IL_013C:
			base.List[num2] = style;
		}

		/// <summary>
		/// Check collection contains style with specified name.
		/// </summary>
		/// <param name="name">Style name</param>
		/// <returns></returns>
		// Token: 0x06000125 RID: 293 RVA: 0x000068EC File Offset: 0x000058EC
		public bool Contains(string name)
		{
			int num = 15;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (name.Length == 0)
					{
						goto IL_007E;
					}
					goto IL_00A6;
				case 1:
					goto IL_0058;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007E;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						break;
					}
					break;
				case 3:
					goto IL_0086;
				}
				if (name == null)
				{
					num2 = 1;
					continue;
				}
				num2 = 0;
				continue;
				IL_007E:
				num2 = 3;
			}
			IL_0058:
			throw new ArgumentNullException(RecordTableEnumerator.b("⭄♆⑈⹊", num));
			IL_0086:
			throw new ArgumentException(RecordTableEnumerator.b("⭄♆⑈⹊浌ⱎぐ㵒㭔㡖ⵘ筚㽜㩞䅠٢ࡤᝦᵨቪ䍬", num));
			IL_00A6:
			return this.ᜁ(name);
		}

		// Token: 0x06000126 RID: 294 RVA: 0x000069A8 File Offset: 0x000059A8
		protected internal IStyle ContainsSameStyle(IStyle style)
		{
			int num = 9;
			while (style != null)
			{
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
					XlsStyle xlsStyle = style as XlsStyle;
					xlsStyle.NotCompareNames = true;
					style = this.ᜀ[xlsStyle];
					xlsStyle.NotCompareNames = false;
					return style;
				}
				}
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䰾㕀㩂⥄≆", num));
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00006A2C File Offset: 0x00005A2C
		protected internal static bool CompareStyles(IStyle source, IStyle destination)
		{
			int num = 19;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (source.WrapText == destination.WrapText)
					{
						num = 5;
						continue;
					}
					goto IL_02AD;
				case 1:
					if (source.Font.Equals(destination.Font))
					{
						num = 28;
						continue;
					}
					goto IL_02AD;
				case 2:
					num = 11;
					continue;
				case 3:
					if (source.IncludeProtection == destination.IncludeProtection)
					{
						num = 9;
						continue;
					}
					goto IL_02AD;
				case 4:
					num = 7;
					continue;
				case 5:
					num = 1;
					continue;
				case 6:
					num = 32;
					continue;
				case 7:
					if (source.PatternColor == destination.PatternColor)
					{
						num = 24;
						continue;
					}
					goto IL_02AD;
				case 8:
					if (source.IncludeNumberFormat == destination.IncludeNumberFormat)
					{
						num = 14;
						continue;
					}
					goto IL_02AD;
				case 9:
					num = 21;
					continue;
				case 10:
					num = 36;
					continue;
				case 11:
					if (source.HorizontalAlignment == destination.HorizontalAlignment)
					{
						num = 10;
						continue;
					}
					goto IL_02AD;
				case 12:
					num = 23;
					continue;
				case 13:
					num = 34;
					continue;
				case 14:
					num = 37;
					continue;
				case 15:
					if (source.FillPattern == destination.FillPattern)
					{
						num = 33;
						continue;
					}
					goto IL_02AD;
				case 16:
					num = 8;
					continue;
				case 17:
					goto IL_021C;
				case 18:
					num = 26;
					continue;
				case 20:
					num = 17;
					continue;
				case 21:
					if (source.IndentLevel == destination.IndentLevel)
					{
						goto IL_03BA;
					}
					goto IL_02AD;
				case 22:
					if (source.NumberFormat == destination.NumberFormat)
					{
						num = 6;
						continue;
					}
					goto IL_02AD;
				case 23:
					if (XlsStylesCollection.CompareBorders(source.Borders, destination.Borders))
					{
						num = 18;
						continue;
					}
					goto IL_02AD;
				case 24:
					num = 15;
					continue;
				case 25:
					if (source.IncludeAlignment == destination.IncludeAlignment)
					{
						num = 13;
						continue;
					}
					goto IL_02AD;
				case 26:
					if (source.Locked == destination.Locked)
					{
						num = 20;
						continue;
					}
					goto IL_02AD;
				case 27:
					num = 0;
					continue;
				case 28:
					num = 25;
					continue;
				case 29:
					num = 31;
					continue;
				case 30:
					goto IL_02B8;
				case 31:
					if (source.IncludeFont == destination.IncludeFont)
					{
						num = 16;
						continue;
					}
					goto IL_02AD;
				case 32:
					if (source.FormulaHidden == destination.FormulaHidden)
					{
						num = 2;
						continue;
					}
					goto IL_02AD;
				case 33:
					num = 22;
					continue;
				case 34:
					if (source.IncludeBorder == destination.IncludeBorder)
					{
						num = 29;
						continue;
					}
					goto IL_02AD;
				case 35:
					num = 3;
					continue;
				case 36:
					if (source.VerticalAlignment == destination.VerticalAlignment)
					{
						num = 27;
						continue;
					}
					goto IL_02AD;
				case 37:
					if (source.IncludePatterns == destination.IncludePatterns)
					{
						num = 35;
						continue;
					}
					goto IL_02AD;
				}
				if (source.Color == destination.Color)
				{
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_03BA;
					default:
						if (false)
						{
						}
						num = 4;
						continue;
					}
				}
				IL_02AD:
				num = 30;
				continue;
				IL_03BA:
				num = 12;
			}
			IL_021C:
			return source.ShrinkToFit == destination.ShrinkToFit;
			IL_02B8:
			return false;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00006E60 File Offset: 0x00005E60
		protected internal static bool CompareBorders(IBorders source, IBorders destination)
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (XlsStylesCollection.CompareBorder(source[BordersLineType.DiagonalDown], destination[BordersLineType.DiagonalDown]))
					{
						if (true)
						{
						}
						num = 5;
						continue;
					}
					return false;
				case 1:
					if (XlsStylesCollection.CompareBorder(source[BordersLineType.EdgeLeft], destination[BordersLineType.EdgeLeft]))
					{
						num = 8;
						continue;
					}
					return false;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C8;
					default:
						if (false)
						{
						}
						num = 9;
						continue;
					}
					break;
				case 4:
					num = 0;
					continue;
				case 5:
					goto IL_0092;
				case 6:
					if (XlsStylesCollection.CompareBorder(source[BordersLineType.EdgeRight], destination[BordersLineType.EdgeRight]))
					{
						num = 2;
						continue;
					}
					return false;
				case 7:
					num = 1;
					continue;
				case 8:
					num = 6;
					continue;
				case 9:
					goto IL_00C8;
				}
				if (XlsStylesCollection.CompareBorder(source[BordersLineType.EdgeBottom], destination[BordersLineType.EdgeBottom]))
				{
					num = 7;
					continue;
				}
				return false;
				IL_00C8:
				if (!XlsStylesCollection.CompareBorder(source[BordersLineType.EdgeTop], destination[BordersLineType.EdgeTop]))
				{
					return false;
				}
				num = 4;
			}
			IL_0092:
			return XlsStylesCollection.CompareBorder(source[BordersLineType.DiagonalUp], destination[BordersLineType.DiagonalUp]);
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00006FD4 File Offset: 0x00005FD4
		protected internal static bool CompareBorder(IBorder source, IBorder destination)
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
						goto IL_009B;
					case 2:
						num = 3;
						continue;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						default:
							if (false)
							{
							}
							if (source.LineStyle == destination.LineStyle)
							{
								num = 0;
								continue;
							}
							return false;
						}
						break;
					}
					if (true)
					{
					}
					if (!(source.OColor == destination.OColor))
					{
						return false;
					}
					num = 2;
				}
			}
			IL_009B:
			return source.ShowDiagonalLine == destination.ShowDiagonalLine;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00007080 File Offset: 0x00006080
		internal new Dictionary<string, string> ᜀ(IWorkbook A_0, StyleMergeType A_1)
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
			Dictionary<int, int> dictionary;
			Dictionary<int, int> dictionary2;
			return this.ᜀ(A_0, A_1, out dictionary, out dictionary2);
		}

		// Token: 0x0600012B RID: 299 RVA: 0x000070C8 File Offset: 0x000060C8
		internal new Dictionary<string, string> ᜀ(IWorkbook A_0, StyleMergeType A_1, out Dictionary<int, int> A_2, out Dictionary<int, int> A_3)
		{
			int num = 6;
			switch (0)
			{
			default:
			{
				int num2 = 8;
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
						XlsWorkbook xlsWorkbook;
						int num3;
						switch (num2)
						{
						case 0:
							goto IL_0177;
						case 1:
							goto IL_01B2;
						case 2:
							num2 = 14;
							continue;
						case 3:
						{
							if (xlsWorkbook == this.ᜃ)
							{
								num2 = 0;
								continue;
							}
							XlsStylesCollection xlsStylesCollection = xlsWorkbook.InnerStyles;
							Dictionary<string, string> dictionary = new Dictionary<string, string>();
							A_3 = this.ᜃ.InnerExtFormats.ᜀ(xlsWorkbook.InnerExtFormats, out A_2);
							num3 = 0;
							int count = xlsStylesCollection.Count;
							num2 = 1;
							continue;
						}
						case 4:
							goto IL_017C;
						case 5:
							goto IL_023A;
						case 6:
							goto IL_017C;
						case 7:
						{
							Dictionary<string, string> dictionary;
							return dictionary;
						}
						case 9:
						{
							int count;
							if (num3 >= count)
							{
								num2 = 7;
								continue;
							}
							XlsStylesCollection xlsStylesCollection;
							XlsStyle xlsStyle = xlsStylesCollection[num3] as XlsStyle;
							string text = xlsStyle.Name;
							bool flag = this.ᜁ.ContainsKey(text);
							num2 = 13;
							continue;
						}
						case 10:
						{
							XlsStyle xlsStyle;
							ICloneable cloneable = xlsStyle.Record;
							sprᬐ sprᬐ = (sprᬐ)cloneable.Clone();
							int num4 = (int)sprᬐ.ᜅ();
							sprᬐ.ᜀ((ushort)A_3[num4]);
							string text;
							sprᬐ.ᜀ(text);
							this.ᜀ(sprᬐ);
							num2 = 16;
							continue;
						}
						case 11:
							goto IL_00A1;
						case 12:
						{
							if (true)
							{
							}
							string text;
							if (text != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_022A;
						}
						case 13:
						{
							bool flag;
							if (flag)
							{
								num2 = 2;
								continue;
							}
							goto IL_017C;
						}
						case 14:
							switch (A_1)
							{
							case StyleMergeType.Leave:
							{
								string text = null;
								num2 = 6;
								continue;
							}
							case StyleMergeType.Replace:
								goto IL_017C;
							case StyleMergeType.CreateDiffName:
							{
								string text = CollectionExtended<IStyle>.GenerateDefaultName(this, text + RecordTableEnumerator.b("挻", num));
								Dictionary<string, string> dictionary;
								dictionary.Add(text, text);
								num2 = 4;
								continue;
							}
							default:
								num2 = 17;
								continue;
							}
							break;
						case 15:
							goto IL_01E3;
						case 16:
							goto IL_022A;
						case 17:
							num2 = 15;
							continue;
						}
						if (!(A_0 is XlsWorkbook))
						{
							num2 = 11;
							continue;
						}
						xlsWorkbook = (XlsWorkbook)A_0;
						A_3 = null;
						A_2 = null;
						num2 = 3;
						continue;
						IL_017C:
						num2 = 12;
						continue;
						IL_022A:
						num3++;
						num2 = 5;
						continue;
					}
					}
					IL_01B2:
					num2 = 9;
					continue;
					IL_023A:
					goto IL_01B2;
				}
				IL_00A1:
				throw new ArgumentException(RecordTableEnumerator.b("画倽㘿⍁⡃⽅ⱇ橉㭋⅍≏㥑㙓㥕㝗ㅙ牛", num));
				IL_0177:
				return null;
				IL_01E3:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("椻倽⬿ⱁ⭃ㅅ♇橉⍋㹍\u244f㭑㭓㡕", num));
			}
			}
		}

		// Token: 0x0600012C RID: 300 RVA: 0x000073B8 File Offset: 0x000063B8
		protected internal string GenerateDefaultName(string strStart)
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
			return CollectionExtended<IStyle>.GenerateDefaultName(strStart, new ICollection[] { this.ᜁ.Values });
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00007410 File Offset: 0x00006410
		internal new string ᜀ(string A_0, Dictionary<string, sprᬐ> A_1)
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
			return CollectionExtended<IStyle>.GenerateDefaultName(A_0, new ICollection[]
			{
				this.ᜁ.Values,
				A_1.Keys
			});
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00007470 File Offset: 0x00006470
		protected internal XlsStyle CreateBuiltInStyle(string styleName)
		{
			int num = 14;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0058;
				case 1:
					goto IL_0086;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007E;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 3:
					if (styleName.Length == 0)
					{
						goto IL_007E;
					}
					goto IL_00A6;
				}
				if (true)
				{
				}
				if (styleName == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 3;
				continue;
				IL_007E:
				num2 = 1;
			}
			IL_0058:
			throw new ArgumentNullException(RecordTableEnumerator.b("㝃㉅ㅇ♉⥋Mㅏ㽑ㅓ", num));
			IL_0086:
			throw new ArgumentException(RecordTableEnumerator.b("㝃㉅ㅇ♉⥋Mㅏ㽑ㅓ癕㭗㭙㉛そཟᙡ䑣ѥ൧䩩५\u036doٱ൳", num));
			IL_00A6:
			XlsStyle xlsStyle = base.AppImplementation.ᜀ(this.ᜃ, styleName, true);
			base.Add(xlsStyle);
			return xlsStyle;
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00007540 File Offset: 0x00006540
		protected internal XlsStyle GetByXFIndex(int index)
		{
			int num = 5;
			XlsStyle xlsStyle;
			for (;;)
			{
				int num2;
				int count;
				switch (num)
				{
				case 0:
					goto IL_00C4;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004D;
					default:
						if (false)
						{
						}
						if (num2 >= count)
						{
							num = 0;
							continue;
						}
						xlsStyle = base[num2] as XlsStyle;
						num = 4;
						continue;
					}
					break;
				case 2:
					if (this.ᜂ.ContainsKey(index))
					{
						num = 8;
						continue;
					}
					goto IL_00FD;
				case 3:
					goto IL_008E;
				case 4:
					if (xlsStyle.Index == index)
					{
						num = 9;
						continue;
					}
					num2++;
					num = 3;
					continue;
				case 6:
					num = 2;
					continue;
				case 7:
					goto IL_008E;
				case 8:
					goto IL_00EA;
				case 9:
					return xlsStyle;
				}
				goto IL_0042;
				IL_004D:
				num = 6;
				continue;
				IL_0042:
				if (this.ᜂ != null)
				{
					goto IL_004D;
				}
				goto IL_00FD;
				IL_008E:
				num = 1;
				continue;
				IL_00FD:
				num2 = 0;
				count = base.Count;
				num = 7;
			}
			return xlsStyle;
			IL_00C4:
			if (true)
			{
			}
			return null;
			IL_00EA:
			return this.ᜂ[index];
		}

		// Token: 0x06000130 RID: 304 RVA: 0x0000766C File Offset: 0x0000666C
		public void UpdateStyleRecords()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					IL_004B:
					List<IStyle> innerList = base.InnerList;
					int num = 0;
					int count = innerList.Count;
					int num2 = 2;
					for (;;)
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
							switch (num2)
							{
							case 0:
								goto IL_00A1;
							case 1:
								return;
							case 2:
								goto IL_0066;
							case 3:
							{
								if (num >= count)
								{
									num2 = 1;
									continue;
								}
								XlsStyle xlsStyle = (XlsStyle)innerList[num];
								xlsStyle.UpdateStyleRecord();
								num++;
								num2 = 0;
								continue;
							}
							}
							goto IL_004B;
						}
						IL_0066:
						num2 = 3;
						continue;
						IL_00A1:
						goto IL_0066;
					}
				}
				return;
			}
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00007728 File Offset: 0x00006728
		internal new IStyle ᜀ(string A_0)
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
			return this[A_0];
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0000776C File Offset: 0x0000676C
		internal new bool ᜁ(string A_0)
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
			return this.ᜁ.ContainsKey(A_0);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x000077B4 File Offset: 0x000067B4
		internal new void ᜀ(sprᬐ A_0)
		{
			int num = 0;
			if (true)
			{
			}
			if (A_0 != null)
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
					XlsStyle xlsStyle = base.AppImplementation.ᜀ(this.ᜃ, A_0);
					this.Add(xlsStyle);
					return;
				}
				}
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䔵䰷䌹倻嬽", num));
		}

		// Token: 0x06000134 RID: 308 RVA: 0x0000782C File Offset: 0x0000682C
		public override object Clone(object parent)
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				int num2 = 5;
				for (;;)
				{
					XlsStylesCollection xlsStylesCollection;
					int num3;
					int count;
					List<IStyle> innerList;
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							goto IL_006D;
						}
						break;
					case 1:
						goto IL_00F8;
					case 2:
						goto IL_00F8;
					case 3:
						return xlsStylesCollection;
					case 4:
					{
						if (num3 >= count)
						{
							num2 = 3;
							continue;
						}
						XlsStyle xlsStyle = (XlsStyle)innerList[num3];
						xlsStyle = (XlsStyle)xlsStyle.Clone(xlsStylesCollection);
						xlsStylesCollection.Add(xlsStyle);
						num3++;
						num2 = 1;
						continue;
					}
					}
					if (parent == null)
					{
						num2 = 0;
						continue;
					}
					xlsStylesCollection = new XlsStylesCollection((spr\u2158)base.ReservedHandle, parent);
					innerList = base.InnerList;
					num3 = 0;
					count = innerList.Count;
					num2 = 2;
					continue;
					IL_00F8:
					num2 = 4;
				}
				IL_006D:
				if (false)
				{
				}
				if (true)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("丽ℿぁ⅃⡅㱇", num));
			}
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000135 RID: 309 RVA: 0x00007954 File Offset: 0x00006954
		protected internal Dictionary<XlsStyle, XlsStyle> Map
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
				return this.ᜀ;
			}
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00007998 File Offset: 0x00006998
		protected override void OnClearComplete()
		{
			for (;;)
			{
				this.ᜁ.Clear();
				this.ᜀ.Clear();
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0060;
					case 1:
						goto IL_0073;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0060;
						default:
							if (false)
							{
							}
							if (this.ᜂ != null)
							{
								num = 0;
								continue;
							}
							goto IL_0087;
						}
						break;
					}
					break;
					IL_0060:
					this.ᜂ.Clear();
					num = 1;
				}
			}
			IL_0073:
			if (true)
			{
			}
			IL_0087:
			base.OnClearComplete();
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00007A34 File Offset: 0x00006A34
		protected override void OnInsertComplete(int index, IStyle value)
		{
			XlsStyle xlsStyle;
			for (;;)
			{
				IL_0020:
				string name = value.Name;
				for (;;)
				{
					IL_0027:
					int num = 4;
					for (;;)
					{
						switch (num)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0027;
							default:
								if (false)
								{
								}
								this.ᜁ[value.Name] = (XlsStyle)value;
								num = 2;
								continue;
							}
							break;
						case 1:
							if (this.ᜂ != null)
							{
								num = 3;
								continue;
							}
							goto IL_00DF;
						case 2:
							goto IL_0094;
						case 3:
							this.ᜂ[xlsStyle.Index] = xlsStyle;
							num = 5;
							continue;
						case 4:
							if (!this.ᜁ.ContainsKey(name))
							{
								if (true)
								{
								}
								num = 0;
								continue;
							}
							goto IL_0094;
						case 5:
							goto IL_0092;
						}
						goto IL_0020;
						IL_0094:
						xlsStyle = (XlsStyle)value;
						num = 1;
					}
				}
			}
			IL_0092:
			IL_00DF:
			this.ᜀ.Add(xlsStyle, xlsStyle);
			xlsStyle.BeforeChange += this.ᜄ;
			xlsStyle.AfterChange += this.ᜅ;
			base.OnInsertComplete(index, value);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00007B50 File Offset: 0x00006B50
		protected override void OnRemoveComplete(int index, IStyle value)
		{
			XlsStyle xlsStyle;
			for (;;)
			{
				xlsStyle = (XlsStyle)value;
				this.ᜁ.Remove(xlsStyle.Name);
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0063;
						default:
							if (false)
							{
							}
							if (this.ᜂ != null)
							{
								num = 1;
								continue;
							}
							goto IL_0094;
						}
						break;
					case 1:
						goto IL_0063;
					case 2:
						goto IL_0088;
					}
					break;
					IL_0063:
					if (true)
					{
					}
					this.ᜂ.Remove(xlsStyle.Index);
					num = 2;
				}
			}
			IL_0088:
			IL_0094:
			this.ᜀ.Remove(xlsStyle);
			xlsStyle.BeforeChange -= this.ᜄ;
			xlsStyle.AfterChange -= this.ᜅ;
			base.OnRemoveComplete(index, value);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00007C20 File Offset: 0x00006C20
		protected override void OnSetComplete(int index, IStyle oldValue, IStyle newValue)
		{
			int num = 9;
			XlsStyle xlsStyle2;
			for (;;)
			{
				XlsStyle xlsStyle = (XlsStyle)oldValue;
				xlsStyle2 = (XlsStyle)newValue;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.ᜁ.ContainsKey(xlsStyle2.Name))
						{
							num2 = 2;
							continue;
						}
						goto IL_0120;
					case 1:
						IL_011B:
						goto IL_0064;
					case 2:
						goto IL_00DF;
					case 3:
						if (this.ᜂ != null)
						{
							num2 = 4;
							continue;
						}
						goto IL_0064;
					case 4:
						if (true)
						{
						}
						this.ᜂ.Remove(xlsStyle.Index);
						this.ᜂ[xlsStyle2.Index] = xlsStyle2;
						num2 = 1;
						continue;
					}
					break;
					IL_0064:
					this.ᜁ.Remove(xlsStyle.Name);
					this.ᜀ.Remove(xlsStyle);
					this.ᜀ.Add(xlsStyle2, xlsStyle2);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_011B;
					default:
						if (false)
						{
						}
						num2 = 0;
						break;
					}
				}
			}
			IL_00DF:
			throw new ArgumentException(RecordTableEnumerator.b("笾㑀㍂⥄⹆⩈⩊㥌⩎㕐獒♔⍖⁘㝚㡜罞འɢࡤɦ䥨\u036a౬ᱮ兰ᅲ\u1074ቶ\u1778孺᭼ၾ\uf480\ued82\ue184ꦆ", num));
			IL_0120:
			this.ᜁ[xlsStyle2.Name] = xlsStyle2;
			base.OnSetComplete(index, oldValue, newValue);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00007D68 File Offset: 0x00006D68
		private new void ᜁ(object A_0, EventArgs A_1)
		{
			int num = 13;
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
					goto IL_003C;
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
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				IL_00A1:
				XlsStyle xlsStyle = (XlsStyle)A_0;
				this.ᜀ.Remove(xlsStyle);
				xlsStyle.BeforeChange -= this.ᜄ;
				return;
			}
			default:
				if (false)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("あ⁄⥆ⵈ⹊㽌", num));
			}
			IL_008B:
			throw new ArgumentNullException(RecordTableEnumerator.b("≂㝄⁆㩈", num));
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00007E38 File Offset: 0x00006E38
		private new void ᜀ(object A_0, EventArgs A_1)
		{
			int num = 19;
			if (true)
			{
			}
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_008B;
				case 1:
					goto IL_003C;
				case 2:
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
					num2 = 2;
				}
			}
			IL_003C:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				IL_00A1:
				XlsStyle xlsStyle = (XlsStyle)A_0;
				this.ᜀ.Add(xlsStyle, xlsStyle);
				xlsStyle.BeforeChange += this.ᜄ;
				return;
			}
			default:
				if (false)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("㩈⹊⍌⭎㑐⅒", num));
			}
			IL_008B:
			throw new ArgumentNullException(RecordTableEnumerator.b("⡈㥊⩌㱎", num));
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00007F08 File Offset: 0x00006F08
		internal new void ᜀ()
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
			this.ᜂ = null;
			this.ᜀ = null;
			this.ᜁ = null;
		}

		// Token: 0x04000049 RID: 73
		private new Dictionary<XlsStyle, XlsStyle> ᜀ;

		// Token: 0x0400004A RID: 74
		private new Dictionary<string, XlsStyle> ᜁ;

		// Token: 0x0400004B RID: 75
		private string \u25D8\u008D\u0099\u00A9;

		// Token: 0x0400004C RID: 76
		private string \u2609\u008C\u008B\u008D;

		// Token: 0x0400004D RID: 77
		private new Dictionary<int, XlsStyle> ᜂ;

		// Token: 0x0400004E RID: 78
		private XlsWorkbook ᜃ;

		// Token: 0x0400004F RID: 79
		private EventHandler ᜄ;

		// Token: 0x04000050 RID: 80
		private EventHandler ᜅ;
	}
}
