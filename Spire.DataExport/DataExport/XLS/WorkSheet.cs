using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Drawing.Design;
using System.Globalization;
using System.Windows.Forms;
using Spire.DataExport.CollectionEditors;
using Spire.DataExport.Collections;
using Spire.DataExport.Common;
using Spire.DataExport.Delegates;
using Spire.DataExport.EventArgs;
using Spire.DataExport.PropEditors;
using Spire.DataExport.TypeConverters;

namespace Spire.DataExport.XLS
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x020001D0 RID: 464
	[TypeConverter(typeof(CollectionTypeConverter))]
	public class WorkSheet : CollectionItem, ICloneable
	{
		// Token: 0x06000D85 RID: 3461 RVA: 0x00095388 File Offset: 0x00094388
		public WorkSheet()
		{
			this.\u1719 = new FormatsExport(this);
			this.ᜋ = new ColumnFormats(this);
			this.ᜌ = new ItemStyles(this);
			this.\u171D = new CellHyperlinks(this);
			this.\u171E = new CellNotes(this);
			this.ᜟ = new Charts(this);
			this.ᜠ = new CellImages(this);
			this.ᜡ = new Cells(this);
			this.ᜢ = new MergedCellList(this);
			this.ᜀ(this.DataSource, this.SQLCommand, this.DataTable, this.ListView);
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x000954D4 File Offset: 0x000944D4
		private void ᜀ(ExportSource A_0, IDbCommand A_1, DataTable A_2, ListView A_3)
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
			this.ᜊ.AggregateFormat.ExportSource = A_0;
			this.ᜊ.TitlesFormat.ExportSource = A_0;
			this.ᜊ.CustomDataFormat.ExportSource = A_0;
			this.ᜊ.FooterFormat.ExportSource = A_0;
			this.ᜊ.HeaderFormat.ExportSource = A_0;
			this.ᜊ.HyperlinkFormat.ExportSource = A_0;
			this.ᜊ.AggregateFormat.Command = A_1;
			this.ᜊ.TitlesFormat.Command = A_1;
			this.ᜊ.CustomDataFormat.Command = A_1;
			this.ᜊ.FooterFormat.Command = A_1;
			this.ᜊ.HeaderFormat.Command = A_1;
			this.ᜊ.HyperlinkFormat.Command = A_1;
			this.ᜊ.AggregateFormat.DataTable = A_2;
			this.ᜊ.TitlesFormat.DataTable = A_2;
			this.ᜊ.CustomDataFormat.DataTable = A_2;
			this.ᜊ.FooterFormat.DataTable = A_2;
			this.ᜊ.HeaderFormat.DataTable = A_2;
			this.ᜊ.HyperlinkFormat.DataTable = A_2;
			this.ᜊ.AggregateFormat.ListView = A_3;
			this.ᜊ.TitlesFormat.ListView = A_3;
			this.ᜊ.CustomDataFormat.ListView = A_3;
			this.ᜊ.FooterFormat.ListView = A_3;
			this.ᜊ.HeaderFormat.ListView = A_3;
			this.ᜊ.HyperlinkFormat.ListView = A_3;
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x000956B0 File Offset: 0x000946B0
		public object Clone()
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
			return new WorkSheet
			{
				AutoFitColWidth = this.AutoFitColWidth,
				AutoFitTitleWidth = this.AutoFitTitleWidth,
				SheetName = this.SheetName,
				Options = this.Options,
				ColumnFormats = this.ColumnFormats,
				ItemStyles = this.ItemStyles,
				ItemType = this.ItemType,
				Hyperlinks = this.Hyperlinks,
				Notes = this.Notes,
				Charts = this.Charts,
				Images = this.Images,
				Cells = this.Cells,
				MergedCells = this.MergedCells,
				Background = this.Background,
				DataSource = this.DataSource,
				SQLCommand = this.SQLCommand,
				ListView = this.ListView,
				Columns = this.Columns,
				HeaderRows = this.HeaderRows,
				StartDataCol = this.StartDataCol,
				FooterRows = this.FooterRows,
				Header = this.Header,
				Titles = this.Titles,
				Footer = this.Footer,
				FormatsExport = this.FormatsExport,
				CustomFormats = this.CustomFormats,
				ColumnsWidth = this.ColumnsWidth,
				AllowTitles = this.AllowTitles,
				MaxRows = this.MaxRows,
				SkipRows = this.SkipRows
			};
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x0009585C File Offset: 0x0009485C
		internal override void InitCollectionItem()
		{
			int num = 5;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					this.ᜉ = string.Format(HyperlinksCollectionEditor.b("爠䬢䀤䈦崨ପ嘬Ἦ䰰", num), this.ᜀ.Sheets.Count + 1);
					if (true)
					{
					}
					num2 = 8;
					continue;
				case 1:
					if (this.ᜉ.Length == 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_00A0;
				case 3:
					if (base.Collection is WorkSheets)
					{
						num2 = 12;
						continue;
					}
					goto IL_00A0;
				case 4:
					num2 = 9;
					continue;
				case 5:
					if (base.Collection is WorkSheets)
					{
						num2 = 4;
						continue;
					}
					return;
				case 6:
					if (base.Collection != null)
					{
						num2 = 7;
						continue;
					}
					return;
				case 7:
					num2 = 5;
					continue;
				case 8:
					goto IL_00A0;
				case 9:
					if (this.ᜀ != null)
					{
						num2 = 11;
						continue;
					}
					return;
				case 10:
					this.ᜀ = base.Collection.Holder as CellExport;
					goto IL_0207;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0207;
					default:
						if (false)
						{
						}
						this.ᜁ = new ColumnsExport(this, new NormalFunc(this.ᜀ.NormalString));
						this.ᜂ = new RowExport(this.ᜁ, this.\u1719, this.ᜮ, null);
						num2 = 13;
						continue;
					}
					break;
				case 12:
					num2 = 15;
					continue;
				case 13:
					return;
				case 14:
					num2 = 3;
					continue;
				case 15:
					if (base.Collection.Holder is CellExport)
					{
						num2 = 10;
						continue;
					}
					goto IL_00A0;
				}
				if (base.Collection != null)
				{
					num2 = 14;
					continue;
				}
				IL_00A0:
				num2 = 6;
				continue;
				IL_0207:
				num2 = 1;
			}
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x00095A9C File Offset: 0x00094A9C
		internal ushort ᜀ(string A_0, CellFormat A_1)
		{
			int num = 11;
			switch (0)
			{
			default:
			{
				ushort num2;
				for (;;)
				{
					num2 = 15;
					int num3 = 3;
					for (;;)
					{
						sprḓ sprḓ;
						int num4;
						spr\u17ED spr_u17ED;
						int num5;
						CellFont cellFont;
						switch (num3)
						{
						case 0:
							goto IL_0241;
						case 1:
							goto IL_0113;
						case 2:
							goto IL_01EC;
						case 3:
							if (string.Compare(A_0, HyperlinksCollectionEditor.b("怦䰨䔪䠬崮倰弲", num)) == 0)
							{
								num3 = 25;
								continue;
							}
							goto IL_0199;
						case 4:
							this.ᜀ.LastTextFormat++;
							sprḓ.ᜀ((ushort)this.ᜀ.LastTextFormat);
							this.ᜀ.TextFormatList.ᜀ(sprḓ);
							num3 = 16;
							continue;
						case 5:
							goto IL_00D4;
						case 6:
							goto IL_023C;
						case 7:
							A_0 = HyperlinksCollectionEditor.b("怦䰨䔪䠬崮倰弲", num);
							num3 = 19;
							continue;
						case 8:
							if (num4 == -1)
							{
								num3 = 1;
								continue;
							}
							num2 = (ushort)num4;
							num3 = 28;
							continue;
						case 9:
							goto IL_0457;
						case 10:
							spr_u17ED = new spr\u17ED(A_1.Font, sprḓ);
							spr_u17ED.ᜀ(A_1.Borders.Clone() as Borders);
							spr_u17ED.ᜀ(A_1.FillStyle.Clone() as FillType);
							spr_u17ED.ᜀ(A_1.Alignment.Clone() as TextAlignment);
							spr_u17ED.ᜀ(A_1.WordWrap);
							num3 = 15;
							continue;
						case 11:
							if (num5 == -1)
							{
								num3 = 4;
								continue;
							}
							sprḓ = null;
							spr_u17ED.ᜀ(this.ᜀ.TextFormatList.ᜀ(num5));
							num3 = 2;
							continue;
						case 12:
							if (true)
							{
							}
							this.ᜀ.LastFont++;
							cellFont.FontIndex = (int)((ushort)this.ᜀ.LastFont);
							this.ᜀ.FontList.Add(cellFont);
							num3 = 5;
							continue;
						case 13:
							return num2;
						case 14:
							if (sprḓ == null)
							{
								goto IL_01EC;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0113;
							default:
								if (false)
								{
								}
								num3 = 21;
								continue;
							}
							break;
						case 15:
							goto IL_0241;
						case 16:
							goto IL_01EC;
						case 17:
							if (num5 == -1)
							{
								num3 = 12;
								continue;
							}
							cellFont = null;
							spr_u17ED.ᜀ(this.ᜀ.FontList[num5]);
							num3 = 22;
							continue;
						case 18:
							if (A_1 != null)
							{
								num3 = 10;
								continue;
							}
							spr_u17ED = new spr\u17ED(null, sprḓ);
							num3 = 0;
							continue;
						case 19:
							goto IL_0283;
						case 20:
							sprḓ = new sprḓ();
							sprḓ.ᜀ(A_0);
							num3 = 9;
							continue;
						case 21:
							num5 = this.ᜀ.TextFormatList.ᜁ(sprḓ.ᜁ());
							num3 = 11;
							continue;
						case 22:
							goto IL_00D4;
						case 23:
							if (string.Compare(A_0, HyperlinksCollectionEditor.b("怦䰨䔪䠬崮倰弲", num)) != 0)
							{
								num3 = 20;
								continue;
							}
							goto IL_0457;
						case 24:
							if (cellFont != null)
							{
								num3 = 29;
								continue;
							}
							goto IL_00D4;
						case 25:
							num3 = 26;
							continue;
						case 26:
							if (A_1 == null)
							{
								num3 = 13;
								continue;
							}
							goto IL_0199;
						case 27:
							if (A_0.Length == 0)
							{
								num3 = 7;
								continue;
							}
							goto IL_0283;
						case 28:
							goto IL_02F6;
						case 29:
							num5 = this.ᜀ.FontList.ListIndexByFont(cellFont);
							num3 = 17;
							continue;
						}
						break;
						IL_00D4:
						num3 = 14;
						continue;
						IL_0113:
						num3 = 24;
						continue;
						IL_0199:
						num3 = 27;
						continue;
						IL_01EC:
						this.ᜀ.LastFormat++;
						num2 = (ushort)this.ᜀ.LastFormat;
						spr_u17ED.ᜀ((ushort)this.ᜀ.LastFormat);
						this.ᜀ.FormatList.ᜁ(spr_u17ED);
						num3 = 6;
						continue;
						IL_0241:
						cellFont = spr_u17ED.ᜅ();
						num4 = this.ᜀ.FormatList.ᜀ(spr_u17ED);
						num5 = 0;
						num3 = 8;
						continue;
						IL_0283:
						sprḓ = null;
						num3 = 23;
						continue;
						IL_0457:
						spr_u17ED = null;
						num3 = 18;
					}
				}
				IL_023C:
				IL_02F6:
				return num2;
			}
			}
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x00095F60 File Offset: 0x00094F60
		protected int GetXF(int ColIndex)
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				int num2;
				for (;;)
				{
					string name = this.ColumnsExport[ColIndex].Name;
					num2 = this.ᜀ.FormatFieldList.ᜁ(this.Index, name);
					int num3 = 7;
					for (;;)
					{
						string text;
						switch (num3)
						{
						case 0:
							if (this.ᜀ.ᜩ != null)
							{
								num3 = 9;
								continue;
							}
							return num2;
						case 1:
							goto IL_02F8;
						case 2:
						{
							CellItemType cellItemType;
							switch (cellItemType)
							{
							case CellItemType.Col:
								num2 = (int)this.ᜀ.FormatColRowList.ᜀ(this.Index, ColIndex);
								num3 = 11;
								continue;
							case CellItemType.Row:
								num2 = (int)this.ᜀ.FormatColRowList.ᜀ(this.Index, this.RecordCounter % this.ᜌ.Count * 1000 + ColIndex);
								num3 = 3;
								continue;
							default:
								num3 = 10;
								continue;
							}
							break;
						}
						case 3:
							goto IL_02F8;
						case 4:
							goto IL_02C0;
						case 5:
							try
							{
								num3 = 4;
								for (;;)
								{
									spr\u17ED spr_u17ED;
									switch (num3)
									{
									case 0:
										text = this.ColumnsExport[ColIndex].Format;
										num3 = 3;
										continue;
									case 1:
										goto IL_02B4;
									case 2:
										goto IL_0195;
									case 3:
										goto IL_029F;
									case 5:
										goto IL_0195;
									case 6:
										text = spr_u17ED.ᜂ().ᜁ();
										num3 = 5;
										continue;
									case 7:
										goto IL_024B;
									case 8:
										if (spr_u17ED.ᜂ() == null)
										{
											goto IL_0195;
										}
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_024B;
										default:
											if (false)
											{
											}
											num3 = 6;
											continue;
										}
										break;
									case 9:
										if (text.Length == 0)
										{
											num3 = 0;
											continue;
										}
										goto IL_029F;
									}
									if (num2 == 15)
									{
										num3 = 7;
										continue;
									}
									spr_u17ED = this.ᜀ.FormatList.ᜁ((ushort)num2);
									CellFormat cellFormat;
									cellFormat.ᜀ(spr_u17ED);
									num3 = 8;
									continue;
									IL_0195:
									DataParamsEventArgs e = new DataParamsEventArgs(this.Index, ColIndex + (int)this.\u1714, this.ᜃ, cellFormat, text);
									this.ᜀ.ᜀ(this, e);
									text = e.FormatText;
									num3 = 9;
									continue;
									IL_024B:
									cellFormat = this.Options.CustomDataFormat.Clone() as CellFormat;
									text = HyperlinksCollectionEditor.b("栮吰崲倴䔶堸场", num);
									num3 = 2;
									continue;
									IL_029F:
									num2 = (int)this.ᜀ(text, cellFormat);
									num3 = 1;
								}
								IL_02B4:
								return num2;
							}
							finally
							{
								CellFormat cellFormat;
								cellFormat.Dispose();
							}
							goto IL_02C0;
						case 6:
						{
							if (true)
							{
							}
							CellItemType cellItemType = this.ᜍ;
							num3 = 2;
							continue;
						}
						case 7:
							if (num2 == 15)
							{
								num3 = 4;
								continue;
							}
							goto IL_02F8;
						case 8:
							if (this.ᜀ.FormatColRowList.ᜁ() > 0)
							{
								num3 = 6;
								continue;
							}
							goto IL_02F8;
						case 9:
						{
							CellFormat cellFormat = new CellFormat();
							num3 = 5;
							continue;
						}
						case 10:
							num3 = 1;
							continue;
						case 11:
							goto IL_02F8;
						}
						break;
						IL_02C0:
						num3 = 8;
						continue;
						IL_02F8:
						text = string.Empty;
						num3 = 0;
					}
				}
				return num2;
			}
			}
		}

		// Token: 0x06000D8B RID: 3467 RVA: 0x000962F4 File Offset: 0x000952F4
		protected void AddColumnToFormatList(int ColIndex)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					string name = this.ColumnsExport[ColIndex].Name;
					string format = this.ColumnsExport[ColIndex].Format;
					int num = this.ColumnFormats.IndexByName(name);
					ushort num2 = 0;
					int num3 = 0;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							if (num > -1)
							{
								num3 = 7;
								continue;
							}
							num2 = this.ᜀ(format, this.Options.CustomDataFormat);
							num3 = 8;
							continue;
						case 1:
							goto IL_0132;
						case 2:
						{
							sprḚ sprḚ = new sprḚ();
							sprḚ.ᜀ(name);
							sprḚ.ᜀ(this.Index);
							sprḚ.ᜀ(this.ᜀ.FormatList.ᜀ(this.ᜀ.FormatList.ᜀ(num2)));
							this.ᜀ.FormatFieldList.ᜀ(sprḚ);
							num3 = 5;
							continue;
						}
						case 3:
							if (num == -1)
							{
								num3 = 2;
								continue;
							}
							return;
						case 4:
							if (num2 == 15)
							{
								num3 = 6;
								continue;
							}
							num = this.ᜀ.FormatFieldList.ᜀ(this.Index, name);
							if (true)
							{
							}
							num3 = 3;
							continue;
						case 5:
							return;
						case 6:
							return;
						case 7:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0132;
							default:
								if (false)
								{
								}
								num2 = this.ᜀ(format, this.ColumnFormats[num]);
								num3 = 1;
								continue;
							}
							break;
						case 8:
							goto IL_00CA;
						}
						break;
						IL_00CA:
						num3 = 4;
						continue;
						IL_0132:
						goto IL_00CA;
					}
				}
				return;
			}
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x000964C0 File Offset: 0x000954C0
		protected void AddStylesToFormatList()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int count = this.ItemStyles.Count;
					int num = 7;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0306;
						case 1:
						{
							int num2;
							num2++;
							if (true)
							{
							}
							num = 15;
							continue;
						}
						case 2:
							return;
						case 3:
						{
							int num2;
							if (num2 >= this.ColumnsExport.Count)
							{
								num = 11;
								continue;
							}
							string text = this.ColumnsExport[num2].Format;
							ushort num3 = this.ᜀ(text, this.ItemStyles[num2 % count]);
							sprᤑ sprᤑ = new sprᤑ();
							sprᤑ.ᜁ(num2);
							int num4 = this.ᜀ.FormatList.ᜀ(num3);
							sprᤑ.ᜀ(this.ᜀ.FormatList.ᜀ(num4));
							sprᤑ.ᜀ(this.Index);
							this.ᜀ.FormatColRowList.ᜀ(sprᤑ);
							num2++;
							num = 0;
							continue;
						}
						case 4:
						{
							int num2;
							if (num2 >= this.ItemStyles.Count)
							{
								num = 9;
								continue;
							}
							int num4 = 0;
							num = 8;
							continue;
						}
						case 5:
							goto IL_022F;
						case 6:
							goto IL_01BD;
						case 7:
						{
							if (count == 0)
							{
								num = 2;
								continue;
							}
							string text = string.Empty;
							int num2 = 0;
							int num4 = 0;
							CellItemType cellItemType = this.ᜍ;
							num = 14;
							continue;
						}
						case 8:
							goto IL_022F;
						case 9:
							return;
						case 10:
						{
							int num4;
							if (num4 >= this.ColumnsExport.Count)
							{
								num = 1;
								continue;
							}
							string text = this.ColumnsExport[num4].Format;
							int num2;
							ushort num3 = this.ᜀ(text, this.ItemStyles[num2]);
							sprᤑ sprᤑ = new sprᤑ();
							sprᤑ.ᜁ(num2 * 1000 + num4);
							int num5 = this.ᜀ.FormatList.ᜀ(num3);
							sprᤑ.ᜀ(this.ᜀ.FormatList.ᜀ(num5));
							sprᤑ.ᜀ(this.Index);
							this.ᜀ.FormatColRowList.ᜀ(sprᤑ);
							num4++;
							num = 5;
							continue;
						}
						case 11:
							return;
						case 12:
							return;
						case 13:
							goto IL_01EC;
						case 14:
						{
							CellItemType cellItemType;
							switch (cellItemType)
							{
							case CellItemType.Col:
							{
								int num2 = 0;
								num = 13;
								continue;
							}
							case CellItemType.Row:
							{
								int num2 = 0;
								num = 6;
								continue;
							}
							default:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0306;
								default:
									if (false)
									{
									}
									num = 12;
									continue;
								}
								break;
							}
							break;
						}
						case 15:
							goto IL_01BD;
						}
						break;
						IL_01BD:
						num = 4;
						continue;
						IL_01EC:
						num = 3;
						continue;
						IL_0306:
						goto IL_01EC;
						IL_022F:
						num = 10;
					}
				}
				return;
			}
		}

		// Token: 0x06000D8D RID: 3469 RVA: 0x000967D8 File Offset: 0x000957D8
		protected void HeaderFooter(StringListCollection HeaderFooter, ushort Limit, HeaderFooterParamsEventHandler EventHandler, CellFormat Fmt)
		{
			int num = 13;
			switch (0)
			{
			default:
				for (;;)
				{
					ushort num2 = 0;
					int num3 = 18;
					for (;;)
					{
						int num5;
						string text;
						switch (num3)
						{
						case 0:
							goto IL_03A4;
						case 1:
							num2 = Limit;
							num3 = 30;
							continue;
						case 2:
						{
							this.ᜃ++;
							int num4;
							num4++;
							num3 = 28;
							continue;
						}
						case 3:
							goto IL_0229;
						case 4:
							goto IL_03A4;
						case 5:
						{
							HeaderFooterParamsEventArgs e = new HeaderFooterParamsEventArgs(this.Index, num5, this.ᜃ, Fmt, text);
							EventHandler(this, e);
							text = e.Str;
							num3 = 21;
							continue;
						}
						case 6:
						{
							int num6;
							this.ᜀ.ᜀ(num6, this.ᜃ);
							num3 = 26;
							continue;
						}
						case 7:
							if (this.ᜆ)
							{
								num3 = 6;
								continue;
							}
							goto IL_02CC;
						case 8:
							num3 = 27;
							continue;
						case 9:
							goto IL_0189;
						case 10:
							if (text.Length > 0)
							{
								num3 = 25;
								continue;
							}
							goto IL_0172;
						case 11:
						{
							if (num2 == 0)
							{
								num3 = 19;
								continue;
							}
							string text2 = string.Empty;
							text = string.Empty;
							int num4 = 0;
							num3 = 17;
							continue;
						}
						case 12:
							return;
						case 13:
						{
							string[] array;
							if (array.Length <= num5)
							{
								goto IL_03A4;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_02BB;
							default:
								if (false)
								{
								}
								num3 = 29;
								continue;
							}
							break;
						}
						case 14:
							goto IL_0229;
						case 15:
							if (HeaderFooter.Count > 0)
							{
								num3 = 8;
								continue;
							}
							goto IL_013C;
						case 16:
						{
							text = string.Empty;
							string text2;
							string[] array = text2.Split(new char[] { '\t' });
							num3 = 13;
							continue;
						}
						case 17:
							goto IL_024F;
						case 18:
							if (Limit > 0)
							{
								num3 = 1;
								continue;
							}
							num2 = (ushort)HeaderFooter.Count;
							num3 = 9;
							continue;
						case 19:
							return;
						case 20:
							if (num5 > 255)
							{
								num3 = 2;
								continue;
							}
							num3 = 15;
							continue;
						case 21:
							goto IL_01B3;
						case 22:
							if (EventHandler != null)
							{
								num3 = 5;
								continue;
							}
							goto IL_01B3;
						case 23:
						{
							int num4;
							if (num4 >= (int)num2)
							{
								num3 = 12;
								continue;
							}
							try
							{
								string text2 = HeaderFooter[num4];
								goto IL_02B8;
							}
							catch
							{
								string text2 = string.Empty;
								goto IL_02B8;
							}
							goto IL_0229;
							IL_02B8:
							num5 = 0;
							goto IL_02BB;
						}
						case 24:
							goto IL_0172;
						case 25:
						{
							int num6 = (int)this.ᜀ(HyperlinksCollectionEditor.b("渨个䌬䨮䌰刲头", num), Fmt);
							this.ᜀ.BoundSheetList.ᜀ(this.Index, this.ᜃ, num5);
							this.ᜀ.ᜀ((ushort)this.ᜃ, (ushort)num5, (ushort)num6, text);
							num3 = 7;
							continue;
						}
						case 26:
							goto IL_02CC;
						case 27:
						{
							int num4;
							if (HeaderFooter.Count >= num4 + 1)
							{
								num3 = 16;
								continue;
							}
							goto IL_013C;
						}
						case 28:
							goto IL_024F;
						case 29:
						{
							string[] array;
							text = array[num5];
							num3 = 0;
							continue;
						}
						case 30:
							if (true)
							{
							}
							goto IL_0189;
						}
						break;
						IL_013C:
						text = string.Empty;
						num3 = 4;
						continue;
						IL_0172:
						num5++;
						num3 = 14;
						continue;
						IL_0189:
						num3 = 11;
						continue;
						IL_01B3:
						num3 = 10;
						continue;
						IL_0229:
						num3 = 20;
						continue;
						IL_024F:
						num3 = 23;
						continue;
						IL_02BB:
						num3 = 3;
						continue;
						IL_02CC:
						text = string.Empty;
						num3 = 24;
						continue;
						IL_03A4:
						num3 = 22;
					}
				}
				return;
			}
		}

		// Token: 0x06000D8E RID: 3470 RVA: 0x00096BFC File Offset: 0x00095BFC
		internal void ᜀ(bool A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					this.ᜃ = 0;
					this.ᜅ = 0;
					this.ᜄ = 0;
					this.ᜮ = new CultureInfo(this.\u1719.CultureName);
					this.ᜁ.Clear();
					this.ᜁ.Fill(A_0);
					this.ᜂ.Clear();
					this.ᜂ.Index.Clear();
					this.ᜂ.Culture = this.ᜮ;
					int num = 0;
					int num2 = 4;
					for (;;)
					{
						IEnumerator enumerator;
						int num4;
						int num5;
						switch (num2)
						{
						case 0:
						{
							int num3;
							if (num3 > -1)
							{
								num2 = 8;
								continue;
							}
							goto IL_01F1;
						}
						case 1:
							num2 = 5;
							continue;
						case 2:
							if (this.ᜍ != CellItemType.None)
							{
								num2 = 1;
								continue;
							}
							goto IL_01C2;
						case 3:
						{
							int num3;
							this.ColumnsExport[num].Width = this.ᜋ[num3].Width;
							if (true)
							{
							}
							num2 = 20;
							continue;
						}
						case 4:
							goto IL_0349;
						case 5:
							if (this.ᜌ.Count == 0)
							{
								num2 = 18;
								continue;
							}
							goto IL_016D;
						case 6:
							goto IL_0402;
						case 7:
							try
							{
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_02C1;
									case 2:
										goto IL_02C1;
									case 3:
									{
										if (!enumerator.MoveNext())
										{
											num2 = 2;
											continue;
										}
										CellImage cellImage = (CellImage)enumerator.Current;
										num2 = 6;
										continue;
									}
									case 4:
										goto IL_02CD;
									case 5:
										for (;;)
										{
											this.ᜆ = true;
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												break;
											default:
												goto IL_02AD;
											}
										}
										IL_02AD:
										if (false)
										{
										}
										num2 = 0;
										continue;
									case 6:
									{
										CellImage cellImage;
										if (this.ᜀ.Pictures.Find(cellImage.PictureName, ref num4))
										{
											num2 = 5;
											continue;
										}
										break;
									}
									}
									IL_0273:
									num2 = 3;
									continue;
									goto IL_0273;
									IL_02C1:
									num2 = 4;
								}
								IL_02CD:
								return;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable = enumerator as IDisposable;
									num2 = 2;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											goto IL_0318;
										case 1:
											disposable.Dispose();
											num2 = 0;
											continue;
										case 2:
											if (disposable != null)
											{
												num2 = 1;
												continue;
											}
											goto IL_031A;
										}
										break;
									}
								}
								IL_0318:
								IL_031A:;
							}
							goto IL_031B;
						case 8:
							num2 = 15;
							continue;
						case 9:
							goto IL_031B;
						case 10:
							goto IL_016D;
						case 11:
							if (this.ᜇ)
							{
								num2 = 17;
								continue;
							}
							goto IL_0402;
						case 12:
							num2 = 11;
							continue;
						case 13:
						{
							if (num >= this.ColumnsExport.Count)
							{
								num2 = 12;
								continue;
							}
							this.ᜂ.Add(this.ColumnsExport[num].Name, num);
							int num3 = this.ᜋ.IndexByName(this.ColumnsExport[num].Name);
							num2 = 0;
							continue;
						}
						case 14:
							if (num5 >= this.ColumnsExport.Count)
							{
								num2 = 10;
								continue;
							}
							this.AddColumnToFormatList(num5);
							num5++;
							num2 = 9;
							continue;
						case 15:
						{
							int num3;
							if (this.ᜋ[num3].Width > 0)
							{
								num2 = 3;
								continue;
							}
							goto IL_01F1;
						}
						case 16:
							goto IL_0349;
						case 17:
							this.ᜁ.AutoCalcColWidth();
							num2 = 6;
							continue;
						case 18:
							goto IL_01C2;
						case 19:
							goto IL_031B;
						case 20:
							goto IL_01F1;
						}
						break;
						IL_016D:
						this.ᜆ = false;
						num4 = 0;
						enumerator = this.ᜠ.GetEnumerator();
						num2 = 7;
						continue;
						IL_01C2:
						num5 = 0;
						num2 = 19;
						continue;
						IL_01F1:
						num++;
						num2 = 16;
						continue;
						IL_031B:
						num2 = 14;
						continue;
						IL_0349:
						num2 = 13;
						continue;
						IL_0402:
						this.ᜀ(this.ᜀ.DataFormats.Currency, null);
						this.ᜀ(this.ᜀ.DataFormats.DateTime, null);
						this.ᜀ(this.ᜀ.DataFormats.Float, null);
						this.ᜀ(this.ᜀ.DataFormats.Integer, null);
						this.ᜀ(this.ᜀ.DataFormats.Time, null);
						this.AddStylesToFormatList();
						num2 = 2;
					}
				}
				return;
			}
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x000970C4 File Offset: 0x000960C4
		internal void ᜊ()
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
			this.ExportStage = XlsExportStage.Header;
			this.HeaderFooter(this.\u1716, (ushort)this.\u1713, this.ᜀ.ᜧ, this.ᜊ.HeaderFormat);
		}

		// Token: 0x06000D90 RID: 3472 RVA: 0x00097130 File Offset: 0x00096130
		protected void DoBeforeData()
		{
			int num = 11;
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
					switch (num2)
					{
					case 0:
					{
						if (num3 >= (int)this.\u1714)
						{
							num2 = 1;
							continue;
						}
						CellFormat cellFormat = this.ᜊ.CustomDataFormat.Clone() as CellFormat;
						num2 = 5;
						continue;
					}
					case 1:
						return;
					case 3:
						return;
					case 4:
						goto IL_0177;
					case 5:
						try
						{
							for (;;)
							{
								IL_00AA:
								string text = string.Empty;
								CellFormat cellFormat;
								HeaderFooterParamsEventArgs e = new HeaderFooterParamsEventArgs(this.Index, num3, this.ᜃ, cellFormat, text);
								this.ᜀ.ᜂ(this, e);
								text = e.Str;
								num2 = 1;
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
											ushort num4 = this.ᜀ(HyperlinksCollectionEditor.b("怦䰨䔪䠬崮倰弲", num), cellFormat);
											this.ᜀ.BoundSheetList.ᜀ(this.Index, this.ᜃ, num3);
											this.ᜀ.ᜀ((ushort)this.ᜃ, (ushort)num3, num4, text);
											goto IL_0141;
										}
										case 1:
											if (text.Length > 0)
											{
												num2 = 0;
												continue;
											}
											goto IL_014F;
										case 2:
											goto IL_015B;
										case 3:
											goto IL_014F;
										}
										goto IL_00AA;
										IL_014F:
										num2 = 2;
										continue;
									}
									IL_0141:
									num2 = 3;
								}
							}
							IL_015B:
							goto IL_019E;
						}
						finally
						{
							CellFormat cellFormat;
							cellFormat.Dispose();
						}
						goto IL_0164;
						IL_019E:
						num3++;
						num2 = 6;
						continue;
					case 6:
						goto IL_0177;
					}
					if (this.ᜀ.ᜨ == null)
					{
						num2 = 3;
						continue;
					}
					IL_0164:
					num3 = 0;
					num2 = 4;
					continue;
					IL_0177:
					num2 = 0;
				}
				return;
			}
			}
		}

		// Token: 0x06000D91 RID: 3473 RVA: 0x00097324 File Offset: 0x00096324
		internal void ᜉ()
		{
			int num = 10;
			switch (0)
			{
			default:
				for (;;)
				{
					this.ExportStage = XlsExportStage.Caption;
					this.DoBeforeData();
					int num2 = 0;
					int num3 = 0;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_0292;
						case 1:
							try
							{
								for (;;)
								{
									string text = this.ColumnsExport[num2].Caption;
									CellFormat cellFormat;
									TitleParamsEventArgs e = new TitleParamsEventArgs(this.Index, num2 + (int)this.\u1714, cellFormat, text);
									this.ᜀ.ᜀ(this, e);
									text = e.Caption;
									ushort num4 = 0;
									num3 = 12;
									for (;;)
									{
										switch (num3)
										{
										case 0:
											this.ᜀ.ᜁ(text, (int)num4, num2);
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												goto IL_011F;
											default:
												if (false)
												{
												}
												num3 = 6;
												continue;
											}
											break;
										case 1:
											num3 = 7;
											continue;
										case 2:
											num4 = this.ᜀ(HyperlinksCollectionEditor.b("愥䴧䐩䤫尭儯帱", num), cellFormat);
											num3 = 8;
											continue;
										case 3:
											this.ᜀ.ᜀ(text, (int)num4, num2);
											num3 = 11;
											continue;
										case 4:
											if (this.ᜈ)
											{
												num3 = 0;
												continue;
											}
											goto IL_026B;
										case 5:
											if (true)
											{
											}
											goto IL_0139;
										case 6:
											goto IL_026B;
										case 7:
											if (!cellFormat.IsDefault())
											{
												num3 = 2;
												continue;
											}
											goto IL_011F;
										case 8:
											goto IL_0139;
										case 9:
											goto IL_0277;
										case 10:
											if (this.ᜇ)
											{
												num3 = 3;
												continue;
											}
											num3 = 4;
											continue;
										case 11:
											goto IL_026B;
										case 12:
											if (text.Length > 0)
											{
												num3 = 1;
												continue;
											}
											goto IL_026B;
										}
										break;
										IL_011F:
										num4 = 15;
										num3 = 5;
										continue;
										IL_0139:
										this.ᜀ.BoundSheetList.ᜀ(this.Index, this.ᜃ, num2 + (int)this.\u1714);
										this.ᜀ.ᜀ((ushort)this.ᜃ, (ushort)(num2 + (int)this.\u1714), num4, text);
										num3 = 10;
										continue;
										IL_026B:
										num3 = 9;
									}
								}
								IL_0277:;
							}
							finally
							{
								CellFormat cellFormat;
								cellFormat.Dispose();
							}
							num2++;
							num3 = 2;
							continue;
						case 2:
							goto IL_0292;
						case 3:
							this.ᜃ += (this.ᜦ ? 1 : 0);
							num3 = 4;
							continue;
						case 4:
							goto IL_02FC;
						case 5:
						{
							if (num2 >= this.ColumnsExport.Count)
							{
								num3 = 6;
								continue;
							}
							CellFormat cellFormat = this.ᜊ.TitlesFormat.Clone() as CellFormat;
							num3 = 1;
							continue;
						}
						case 6:
							num3 = 3;
							continue;
						}
						break;
						IL_0292:
						num3 = 5;
					}
				}
				IL_02FC:
				this.ᜃ += (this.ᜧ ? 1 : 0);
				return;
			}
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x00097668 File Offset: 0x00096668
		internal void ᜆ()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					IL_007B:
					NormalFunc normalFunc = new NormalFunc(this.ᜀ.NormalString);
					int num = 0;
					int num2 = 16;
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
							ExportSource dataSource;
							switch (num2)
							{
							case 0:
								if (this.ᜁ[num].ColExportType == ColExportType.Time)
								{
									num2 = 6;
									continue;
								}
								goto IL_0145;
							case 1:
								if (true)
								{
								}
								num2 = 0;
								continue;
							case 2:
							{
								ColumnExport columnExport;
								if (!spr\u2059.ᜂ.IsNull(columnExport.Number))
								{
									num2 = 9;
									continue;
								}
								goto IL_0145;
							}
							case 3:
								num2 = 10;
								continue;
							case 4:
								return;
							case 5:
								if (this.ᜁ[num].ColExportType != ColExportType.DateTime)
								{
									num2 = 1;
									continue;
								}
								goto IL_028D;
							case 6:
								goto IL_028D;
							case 7:
								switch (dataSource)
								{
								case ExportSource.SqlCommand:
									num2 = 15;
									continue;
								case ExportSource.DataTable:
									num2 = 2;
									continue;
								case ExportSource.ListView:
								{
									object obj = this.ᜑ.Items[this.ᜄ + this.ᜩ];
									ColumnExport columnExport;
									this.ᜂ.ᜀ(columnExport.Name, obj);
									num2 = 12;
									continue;
								}
								default:
									num2 = 3;
									continue;
								}
								break;
							case 8:
								goto IL_0145;
							case 9:
							{
								ColumnExport columnExport;
								this.ᜂ.ᜀ(columnExport.Name, spr\u2059.ᜂ[columnExport.Number]);
								goto IL_00C2;
							}
							case 10:
								goto IL_0145;
							case 11:
								goto IL_0145;
							case 12:
								goto IL_0145;
							case 13:
								goto IL_022D;
							case 14:
							{
								ColumnExport columnExport;
								this.ᜂ.ᜀ(columnExport.Name, spr\u2059.ᜀ.GetValue(columnExport.Number));
								num2 = 8;
								continue;
							}
							case 15:
							{
								ColumnExport columnExport;
								if (!spr\u2059.ᜀ.IsDBNull(columnExport.Number))
								{
									num2 = 14;
									continue;
								}
								goto IL_0145;
							}
							case 16:
								goto IL_022D;
							case 17:
							{
								if (num >= this.ᜁ.Count)
								{
									num2 = 4;
									continue;
								}
								ColumnExport columnExport = this.ᜁ[num];
								num2 = 5;
								continue;
							}
							}
							goto IL_007B;
							IL_0145:
							string text = spr\u2059.ᜀ(this.ᜎ, spr\u2059.ᜀ, this.ᜑ, this.ᜁ, this.ᜮ, normalFunc, num, this.ᜄ, this.ᜩ, false);
							this.ᜂ.SetValue(this.ᜁ[num].Name, text);
							num++;
							num2 = 13;
							continue;
							IL_022D:
							num2 = 17;
							continue;
							IL_028D:
							dataSource = this.DataSource;
							num2 = 7;
							continue;
						}
						}
						IL_00C2:
						num2 = 11;
					}
				}
				return;
			}
		}

		// Token: 0x06000D93 RID: 3475 RVA: 0x0009797C File Offset: 0x0009697C
		internal void ᜀ()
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

		// Token: 0x06000D94 RID: 3476 RVA: 0x000979B8 File Offset: 0x000969B8
		internal void ᜋ()
		{
			int num = 5;
			switch (0)
			{
			default:
				for (;;)
				{
					this.DoBeforeData();
					this.ExportStage = XlsExportStage.Data;
					int num2 = 0;
					int num3 = 35;
					for (;;)
					{
						DateTime dateTime;
						TimeSpan timeSpan;
						ColExportType colExportType;
						switch (num3)
						{
						case 0:
						{
							string text;
							ushort num4;
							this.ᜀ.ᜀ(text, (int)num4, num2);
							num3 = 11;
							continue;
						}
						case 1:
							goto IL_02B8;
						case 2:
							if (this.ᜀ.AutoFormula)
							{
								num3 = 15;
								continue;
							}
							goto IL_0239;
						case 3:
							goto IL_01CB;
						case 4:
						{
							object obj;
							if (obj is DateTime)
							{
								num3 = 28;
								continue;
							}
							try
							{
								string text;
								dateTime = DateTime.Parse(text, this.ᜮ);
								goto IL_0572;
							}
							catch
							{
								dateTime = DateTime.MinValue;
								goto IL_0572;
							}
							goto IL_0239;
						}
						case 5:
						{
							if (timeSpan.Days <= 60)
							{
								goto IL_0115;
							}
							this.ᜀ.BoundSheetList.ᜀ(this.Index, this.ᜃ, num2 + (int)this.\u1714);
							ushort num4;
							this.ᜀ.ᜀ((ushort)this.ᜃ, (ushort)(num2 + (int)this.\u1714), num4, timeSpan.TotalDays);
							num3 = 19;
							continue;
						}
						case 6:
						{
							this.ᜀ.BoundSheetList.ᜀ(this.Index, this.ᜃ, num2 + (int)this.\u1714);
							ushort num4;
							this.ᜀ.ᜀ((ushort)this.ᜃ, (ushort)(num2 + (int)this.\u1714), num4, timeSpan.TotalDays - 1.0);
							num3 = 42;
							continue;
						}
						case 7:
						{
							string text;
							if (text != null)
							{
								num3 = 34;
								continue;
							}
							goto IL_0239;
						}
						case 8:
							if (this.ᜇ)
							{
								num3 = 0;
								continue;
							}
							goto IL_047E;
						case 9:
							goto IL_0176;
						case 10:
						{
							this.ᜀ.BoundSheetList.ᜀ(this.Index, this.ᜃ, num2 + (int)this.\u1714);
							string text;
							ushort num4;
							this.ᜀ.ᜀ((ushort)this.ᜃ, (ushort)(num2 + (int)this.\u1714), num4, text);
							num3 = 24;
							continue;
						}
						case 11:
							goto IL_047E;
						case 12:
						{
							if (timeSpan.Days > 1)
							{
								num3 = 29;
								continue;
							}
							this.ᜀ.BoundSheetList.ᜀ(this.Index, this.ᜃ, num2 + (int)this.\u1714);
							ushort num4;
							this.ᜀ.ᜀ((ushort)this.ᜃ, (ushort)(num2 + (int)this.\u1714), num4, timeSpan.TotalDays);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0115;
							default:
								if (false)
								{
								}
								num3 = 30;
								continue;
							}
							break;
						}
						case 13:
						{
							this.ᜀ.BoundSheetList.ᜀ(this.Index, this.ᜃ, num2 + (int)this.\u1714);
							string text;
							ushort num4;
							this.ᜀ.ᜀ(this, (ushort)this.ᜃ, (ushort)(num2 + (int)this.\u1714), num4, text);
							num3 = 25;
							continue;
						}
						case 14:
							switch (colExportType)
							{
							case ColExportType.Integer:
							case ColExportType.Bigint:
							case ColExportType.Float:
							case ColExportType.Currency:
							{
								double num5 = 0.0;
								num3 = 16;
								continue;
							}
							case ColExportType.DateTime:
							case ColExportType.Time:
							{
								dateTime = DateTime.MinValue;
								timeSpan = TimeSpan.Zero;
								object obj = this.ᜂ[num2].OriginalValue;
								num3 = 31;
								continue;
							}
							case ColExportType.String:
							case ColExportType.Guid:
							case ColExportType.Binary:
							{
								this.ᜀ.BoundSheetList.ᜀ(this.Index, this.ᜃ, num2 + (int)this.\u1714);
								string text;
								ushort num4;
								this.ᜀ.ᜀ((ushort)this.ᜃ, (ushort)(num2 + (int)this.\u1714), num4, text);
								num3 = 9;
								continue;
							}
							case ColExportType.Boolean:
							{
								string text;
								bool flag = string.Compare(text, this.\u1719.BooleanTrue, true) == 0;
								this.ᜀ.BoundSheetList.ᜀ(this.Index, this.ᜃ, num2 + (int)this.\u1714);
								ushort num4;
								this.ᜀ.ᜀ((ushort)this.ᜃ, (ushort)(num2 + (int)this.\u1714), num4, flag);
								num3 = 33;
								continue;
							}
							default:
								num3 = 26;
								continue;
							}
							break;
						case 15:
							num3 = 7;
							continue;
						case 16:
						{
							double num5;
							try
							{
								string text;
								num5 = double.Parse(text, this.ᜮ);
								goto IL_0500;
							}
							catch
							{
								num5 = 0.0;
								goto IL_0500;
							}
							goto IL_0572;
							IL_0500:
							this.ᜀ.BoundSheetList.ᜀ(this.Index, this.ᜃ, num2 + (int)this.\u1714);
							ushort num4;
							this.ᜀ.ᜀ((ushort)this.ᜃ, (ushort)(num2 + (int)this.\u1714), num4, num5);
							num3 = 41;
							continue;
						}
						case 17:
						{
							string text;
							if (text.Length == 0)
							{
								num3 = 21;
								continue;
							}
							num3 = 32;
							continue;
						}
						case 18:
						{
							object obj;
							timeSpan = (TimeSpan)obj;
							num3 = 3;
							continue;
						}
						case 19:
							goto IL_0176;
						case 20:
							goto IL_0176;
						case 21:
						{
							this.ᜀ.BoundSheetList.ᜀ(this.Index, this.ᜃ, num2 + (int)this.\u1714);
							ushort num4;
							this.ᜀ.ᜁ((ushort)this.ᜃ, (ushort)(num2 + (int)this.\u1714), num4);
							num3 = 20;
							continue;
						}
						case 22:
							goto IL_01CB;
						case 23:
							goto IL_02E1;
						case 24:
							goto IL_0176;
						case 25:
							goto IL_0176;
						case 26:
							num3 = 43;
							continue;
						case 27:
							goto IL_07C7;
						case 28:
						{
							object obj;
							dateTime = (DateTime)obj;
							num3 = 38;
							continue;
						}
						case 29:
							if (true)
							{
							}
							num3 = 5;
							continue;
						case 30:
							goto IL_0176;
						case 31:
						{
							object obj;
							if (obj is TimeSpan)
							{
								num3 = 18;
								continue;
							}
							num3 = 4;
							continue;
						}
						case 32:
						{
							string text;
							if (string.Compare(text, this.\u1719.NullString) == 0)
							{
								num3 = 10;
								continue;
							}
							num3 = 2;
							continue;
						}
						case 33:
							goto IL_0176;
						case 34:
							num3 = 36;
							continue;
						case 35:
							goto IL_02B8;
						case 36:
						{
							string text;
							if (text.StartsWith(HyperlinksCollectionEditor.b("ᰠ", num)))
							{
								num3 = 13;
								continue;
							}
							goto IL_0239;
						}
						case 37:
						{
							if (num2 >= this.ᜂ.Count)
							{
								num3 = 23;
								continue;
							}
							string text = this.ᜂ[num2].Value;
							this.ᜭ.ᜀ(this.ᜂ[num2].Name, this.ᜃ, num2 + (int)this.\u1714);
							TextEventArgs e = new TextEventArgs(this.ᜃ, num2, text);
							this.ᜀ.ᜀ(this, e);
							XLSTextEventArgs e2 = new XLSTextEventArgs(this.Index, this.ᜃ, num2, e.Text);
							this.ᜀ.ᜀ(this, e2);
							text = e2.Text;
							ushort num4 = (ushort)this.GetXF(num2);
							num3 = 17;
							continue;
						}
						case 38:
							goto IL_0572;
						case 39:
							if (this.ᜆ)
							{
								num3 = 40;
								continue;
							}
							goto IL_07C7;
						case 40:
						{
							ushort num4;
							this.ᜀ.ᜀ((int)num4, this.ᜃ);
							num3 = 27;
							continue;
						}
						case 41:
							goto IL_0176;
						case 42:
							goto IL_0176;
						case 43:
							goto IL_0176;
						}
						break;
						IL_0115:
						num3 = 6;
						continue;
						IL_0176:
						num3 = 8;
						continue;
						IL_01CB:
						num3 = 12;
						continue;
						IL_0239:
						colExportType = this.ᜁ[num2].ColExportType;
						num3 = 14;
						continue;
						IL_02B8:
						num3 = 37;
						continue;
						IL_047E:
						num3 = 39;
						continue;
						IL_0572:
						timeSpan = dateTime - spr\u1C2B.ᡞ;
						num3 = 22;
						continue;
						IL_07C7:
						num2++;
						num3 = 1;
					}
				}
				IL_02E1:
				this.ᜃ++;
				return;
			}
		}

		// Token: 0x06000D95 RID: 3477 RVA: 0x0009825C File Offset: 0x0009725C
		internal void ᜈ()
		{
			int num = 10;
			switch (0)
			{
			default:
				for (;;)
				{
					bool flag = false;
					this.ᜁ.EmptyTags();
					int num2 = 0;
					int num3 = 30;
					for (;;)
					{
						int num4;
						ushort num5;
						int num6;
						switch (num3)
						{
						case 0:
							try
							{
								for (;;)
								{
									string text = HyperlinksCollectionEditor.b("愥䴧䐩䤫尭儯帱", num);
									string text2 = string.Empty;
									CellFormat cellFormat;
									AggregateParamsEventArgs e = new AggregateParamsEventArgs(this.Index, num4, cellFormat, text, text2);
									this.ᜀ.ᜀ(this, e);
									text = e.FormatText;
									text2 = e.Value;
									num3 = 9;
									for (;;)
									{
										switch (num3)
										{
										case 0:
											this.ᜀ.ᜀ(text2, (int)num5, num4);
											num3 = 8;
											continue;
										case 1:
										{
											bool flag2 = true;
											num3 = 10;
											continue;
										}
										case 2:
											text = HyperlinksCollectionEditor.b("愥䴧䐩䤫尭儯帱", num);
											num5 = this.ᜀ(text, cellFormat);
											this.ᜀ.BoundSheetList.ᜀ(this.Index, this.ᜃ, num4 + (int)this.\u1714);
											this.ᜀ.ᜀ((ushort)this.ᜃ, (ushort)(num4 + (int)this.\u1714), num5, text2);
											num3 = 6;
											continue;
										case 3:
											goto IL_07D7;
										case 4:
											goto IL_07CB;
										case 5:
											this.ᜀ.ᜀ((int)num5, this.ᜃ);
											num3 = 4;
											continue;
										case 6:
										{
											bool flag2;
											if (!flag2)
											{
												num3 = 1;
												continue;
											}
											goto IL_0784;
										}
										case 7:
											if (this.ᜇ)
											{
												num3 = 0;
												continue;
											}
											goto IL_06A7;
										case 8:
											goto IL_06A7;
										case 9:
											if (text2.Length > 0)
											{
												num3 = 2;
												continue;
											}
											goto IL_07CB;
										case 10:
											goto IL_0784;
										case 11:
											if (this.ᜆ)
											{
												num3 = 5;
												continue;
											}
											goto IL_07CB;
										}
										break;
										IL_06A7:
										num3 = 11;
										continue;
										IL_0784:
										num3 = 7;
										continue;
										IL_07CB:
										num3 = 3;
									}
								}
								IL_07D7:
								goto IL_0238;
							}
							finally
							{
								CellFormat cellFormat;
								cellFormat.Dispose();
							}
							goto IL_07E4;
						case 1:
							if (num4 >= this.ᜁ.Count)
							{
								num3 = 4;
								continue;
							}
							num3 = 8;
							continue;
						case 2:
							goto IL_02EA;
						case 3:
							goto IL_0192;
						case 4:
							num3 = 7;
							continue;
						case 5:
							goto IL_0343;
						case 6:
							num3 = 17;
							continue;
						case 7:
						{
							bool flag2;
							if (flag2)
							{
								num3 = 10;
								continue;
							}
							return;
						}
						case 8:
							if (this.ᜁ[num4].Tag != 0)
							{
								num3 = 9;
								continue;
							}
							num3 = 11;
							continue;
						case 9:
						{
							CellFormat cellFormat = this.ᜊ.AggregateFormat.Clone() as CellFormat;
							num3 = 29;
							continue;
						}
						case 10:
							this.ᜃ++;
							num3 = 13;
							continue;
						case 11:
							if (this.ᜀ.ᜪ != null)
							{
								num3 = 24;
								continue;
							}
							goto IL_0238;
						case 12:
						{
							bool flag2;
							if (!flag2)
							{
								if (true)
								{
								}
								num3 = 15;
								continue;
							}
							goto IL_0238;
						}
						case 13:
							return;
						case 14:
							if (this.ᜋ[num2].Aggregate != Aggregate.None)
							{
								num3 = 6;
								continue;
							}
							goto IL_02EA;
						case 15:
						{
							bool flag2 = true;
							num3 = 16;
							continue;
						}
						case 16:
							goto IL_0238;
						case 17:
							if (!flag)
							{
								num3 = 25;
								continue;
							}
							goto IL_0192;
						case 18:
							goto IL_057A;
						case 19:
							num3 = 31;
							continue;
						case 20:
							if (this.ᜆ)
							{
								num3 = 26;
								continue;
							}
							goto IL_057A;
						case 21:
						{
							this.ExportStage = XlsExportStage.Aggregate;
							bool flag2 = false;
							CellFormat cellFormat = null;
							string text = string.Empty;
							string text2 = string.Empty;
							num5 = 0;
							num4 = 0;
							num3 = 5;
							continue;
						}
						case 22:
							if (num2 >= this.ᜋ.Count)
							{
								num3 = 19;
								continue;
							}
							num6 = this.ᜁ.IndexOfName(this.ᜋ[num2].FieldName);
							num3 = 27;
							continue;
						case 23:
							goto IL_0343;
						case 24:
						{
							CellFormat cellFormat = this.ᜊ.AggregateFormat.Clone() as CellFormat;
							num3 = 0;
							continue;
						}
						case 25:
							flag = true;
							num3 = 3;
							continue;
						case 26:
							goto IL_07E4;
						case 27:
							if (num6 > -1)
							{
								num3 = 28;
								continue;
							}
							goto IL_02EA;
						case 28:
							num3 = 14;
							continue;
						case 29:
							try
							{
								for (;;)
								{
									string text = this.ᜁ[num4].Format;
									num3 = 7;
									for (;;)
									{
										CellFormat cellFormat;
										switch (num3)
										{
										case 0:
											if (text.Length == 0)
											{
												num3 = 1;
												continue;
											}
											goto IL_050F;
										case 1:
											text = HyperlinksCollectionEditor.b("愥䴧䐩䤫尭儯帱", num);
											num3 = 3;
											continue;
										case 2:
											goto IL_0561;
										case 3:
											goto IL_050F;
										case 4:
											goto IL_056D;
										case 5:
											goto IL_042C;
										case 6:
											goto IL_0547;
										case 7:
											if (text.Length == 0)
											{
												num3 = 11;
												continue;
											}
											goto IL_042C;
										case 8:
											if (string.Compare(text, HyperlinksCollectionEditor.b("愥䴧䐩䤫尭儯帱", num)) == 0)
											{
												num3 = 9;
												continue;
											}
											goto IL_0547;
										case 9:
											num3 = 10;
											continue;
										case 10:
											if (!cellFormat.IsDefault())
											{
												num3 = 6;
												continue;
											}
											goto IL_0561;
										case 11:
											text = HyperlinksCollectionEditor.b("愥䴧䐩䤫尭儯帱", num);
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												goto IL_0513;
											default:
												if (false)
												{
												}
												num3 = 5;
												continue;
											}
											break;
										}
										break;
										IL_042C:
										string text2 = string.Empty;
										AggregateParamsEventArgs e2 = new AggregateParamsEventArgs(this.Index, num4, cellFormat, text, text2);
										this.ᜀ.ᜀ(this, e2);
										text = e2.FormatText;
										text2 = e2.Value;
										num3 = 0;
										continue;
										IL_0513:
										num3 = 8;
										continue;
										IL_050F:
										num5 = 15;
										goto IL_0513;
										IL_0547:
										num5 = this.ᜀ(text, cellFormat);
										num3 = 2;
										continue;
										IL_0561:
										num3 = 4;
									}
								}
								IL_056D:
								goto IL_00F4;
							}
							finally
							{
								CellFormat cellFormat;
								cellFormat.Dispose();
							}
							goto IL_057A;
							IL_00F4:
							this.ᜀ.BoundSheetList.ᜀ(this.Index, this.ᜃ, num4 + (int)this.\u1714);
							this.ᜀ.ᜀ((ushort)this.ᜃ, (ushort)(num4 + (int)this.\u1714), this.StartDataRow, (ushort)(this.ᜃ - 1), this.ᜋ[this.ᜁ[num4].Tag - 1].Aggregate, num5);
							num3 = 20;
							continue;
						case 30:
							goto IL_020A;
						case 31:
							if (flag)
							{
								num3 = 21;
								continue;
							}
							return;
						case 32:
							goto IL_020A;
						}
						break;
						IL_0192:
						this.ᜁ[num6].Tag = num2 + 1;
						num3 = 2;
						continue;
						IL_020A:
						num3 = 22;
						continue;
						IL_0238:
						num4++;
						num3 = 23;
						continue;
						IL_02EA:
						num2++;
						num3 = 32;
						continue;
						IL_0343:
						num3 = 1;
						continue;
						IL_057A:
						num3 = 12;
						continue;
						IL_07E4:
						this.ᜀ.ᜀ((int)num5, this.ᜃ);
						num3 = 18;
					}
				}
				return;
			}
		}

		// Token: 0x06000D96 RID: 3478 RVA: 0x00098AA8 File Offset: 0x00097AA8
		internal void ᜂ()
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
			this.ExportStage = XlsExportStage.Footer;
			this.HeaderFooter(this.\u1718, (ushort)this.\u1715, this.ᜀ.ᜫ, this.ᜊ.FooterFormat);
		}

		// Token: 0x06000D97 RID: 3479 RVA: 0x00098B14 File Offset: 0x00097B14
		public void LoadFromXLS()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					this.ᜋ.Clear();
					IEnumerator enumerator = this.ᜀ.ColumnFormats.ToArray(typeof(ColumnFormat)).GetEnumerator();
					int num = 0;
					for (;;)
					{
						IEnumerator enumerator2;
						IEnumerator enumerator3;
						IEnumerator enumerator4;
						switch (num)
						{
						case 0:
							try
							{
								num = 3;
								for (;;)
								{
									switch (num)
									{
									case 1:
										num = 2;
										continue;
									case 2:
										goto IL_0484;
									case 4:
									{
										if (!enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										ColumnFormat columnFormat = (ColumnFormat)enumerator.Current;
										this.ᜋ.Add(columnFormat);
										num = 0;
										continue;
									}
									}
									IL_045E:
									num = 4;
									continue;
									goto IL_045E;
								}
								IL_0484:
								goto IL_0134;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable = enumerator as IDisposable;
									num = 0;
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
											goto IL_04D1;
										case 1:
											goto IL_04CF;
										case 2:
											disposable.Dispose();
											num = 1;
											continue;
										}
										break;
									}
								}
								IL_04CF:
								IL_04D1:;
							}
							goto Block_5;
						case 1:
							try
							{
								num = 4;
								for (;;)
								{
									switch (num)
									{
									case 1:
									{
										if (!enumerator2.MoveNext())
										{
											num = 3;
											continue;
										}
										CellNote cellNote = (CellNote)enumerator2.Current;
										this.\u171E.Add(cellNote);
										num = 0;
										continue;
									}
									case 2:
										goto IL_07C7;
									case 3:
										num = 2;
										continue;
									}
									IL_07A1:
									num = 1;
									continue;
									goto IL_07A1;
								}
								IL_07C7:
								goto IL_0313;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable2 = enumerator2 as IDisposable;
									num = 2;
									for (;;)
									{
										switch (num)
										{
										case 0:
											goto IL_0812;
										case 1:
											disposable2.Dispose();
											num = 0;
											continue;
										case 2:
											if (disposable2 != null)
											{
												num = 1;
												continue;
											}
											goto IL_0814;
										}
										break;
									}
								}
								IL_0812:
								IL_0814:;
							}
							goto IL_0815;
						case 2:
							try
							{
								num = 0;
								for (;;)
								{
									switch (num)
									{
									case 1:
										num = 4;
										continue;
									case 2:
									{
										if (!enumerator3.MoveNext())
										{
											num = 1;
											continue;
										}
										CellImage cellImage = (CellImage)enumerator3.Current;
										this.ᜠ.Add(cellImage);
										num = 3;
										continue;
									}
									case 4:
										goto IL_01E6;
									}
									IL_01C0:
									num = 2;
									continue;
									goto IL_01C0;
								}
								IL_01E6:
								goto IL_0815;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable3 = enumerator3 as IDisposable;
									num = 0;
									for (;;)
									{
										switch (num)
										{
										case 0:
											if (disposable3 != null)
											{
												goto IL_0216;
											}
											goto IL_024F;
										case 1:
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												goto IL_0216;
											default:
												goto IL_0247;
											}
											break;
										case 2:
											disposable3.Dispose();
											num = 1;
											continue;
										}
										break;
										IL_0216:
										num = 2;
									}
								}
								IL_0247:
								if (false)
								{
								}
								IL_024F:;
							}
							goto Block_3;
						case 3:
							goto IL_04D2;
						case 4:
							goto IL_0593;
						case 5:
							goto IL_0654;
						case 6:
							goto IL_0250;
						case 7:
							try
							{
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										num = 3;
										continue;
									case 1:
									{
										if (!enumerator4.MoveNext())
										{
											num = 0;
											continue;
										}
										Chart chart = (Chart)enumerator4.Current;
										this.ᜟ.Add(chart);
										num = 4;
										continue;
									}
									case 3:
										goto IL_00E6;
									}
									IL_0099:
									num = 1;
									continue;
									goto IL_0099;
								}
								IL_00E6:
								goto IL_0717;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable4 = enumerator4 as IDisposable;
									num = 0;
									for (;;)
									{
										switch (num)
										{
										case 0:
											if (disposable4 != null)
											{
												num = 2;
												continue;
											}
											goto IL_0133;
										case 1:
											goto IL_0131;
										case 2:
											disposable4.Dispose();
											num = 1;
											continue;
										}
										break;
									}
								}
								IL_0131:
								IL_0133:;
							}
							goto IL_0134;
						}
						break;
						IL_0134:
						this.ᜌ.Clear();
						IEnumerator enumerator5 = this.ᜀ.ItemStyles.ToArray(typeof(StripStyle)).GetEnumerator();
						num = 3;
						continue;
						IL_0313:
						this.ᜟ.Clear();
						enumerator4 = this.ᜀ.Charts.ToArray(typeof(Chart)).GetEnumerator();
						num = 7;
						continue;
						Block_3:
						IEnumerator enumerator6;
						try
						{
							IL_0250:
							num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_02C5;
								case 2:
								{
									if (!enumerator6.MoveNext())
									{
										num = 3;
										continue;
									}
									MergedCells mergedCells = (MergedCells)enumerator6.Current;
									this.ᜢ.Add(mergedCells);
									num = 4;
									continue;
								}
								case 3:
									num = 0;
									continue;
								}
								IL_0278:
								num = 2;
								continue;
								goto IL_0278;
							}
							IL_02C5:
							goto IL_0852;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable5 = enumerator6 as IDisposable;
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_0310;
									case 1:
										if (disposable5 != null)
										{
											num = 2;
											continue;
										}
										goto IL_0312;
									case 2:
										disposable5.Dispose();
										num = 0;
										continue;
									}
									break;
								}
							}
							IL_0310:
							IL_0312:;
						}
						goto IL_0313;
						Block_5:
						try
						{
							IL_04D2:
							num = 3;
							for (;;)
							{
								switch (num)
								{
								case 0:
									num = 1;
									continue;
								case 1:
									goto IL_0545;
								case 4:
								{
									if (!enumerator5.MoveNext())
									{
										num = 0;
										continue;
									}
									StripStyle stripStyle = (StripStyle)enumerator5.Current;
									this.ᜌ.Add(stripStyle);
									num = 2;
									continue;
								}
								}
								IL_04FA:
								num = 4;
								continue;
								goto IL_04FA;
							}
							IL_0545:
							goto IL_0350;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable6 = enumerator5 as IDisposable;
								num = 0;
								for (;;)
								{
									switch (num)
									{
									case 0:
										if (disposable6 != null)
										{
											num = 1;
											continue;
										}
										goto IL_0592;
									case 1:
										disposable6.Dispose();
										num = 2;
										continue;
									case 2:
										goto IL_0590;
									}
									break;
								}
							}
							IL_0590:
							IL_0592:;
						}
						goto Block_6;
						IL_0350:
						this.\u171D.Clear();
						IEnumerator enumerator7 = this.ᜀ.Hyperlinks.ToArray(typeof(CellHyperlink)).GetEnumerator();
						num = 4;
						continue;
						Block_7:
						IEnumerator enumerator8;
						try
						{
							IL_0654:
							num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									num = 4;
									continue;
								case 3:
								{
									if (!enumerator8.MoveNext())
									{
										num = 0;
										continue;
									}
									Cell cell = (Cell)enumerator8.Current;
									this.ᜡ.Add(cell);
									num = 2;
									continue;
								}
								case 4:
									goto IL_06C9;
								}
								IL_06A3:
								num = 3;
								continue;
								goto IL_06A3;
							}
							IL_06C9:
							goto IL_038D;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable7 = enumerator8 as IDisposable;
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										disposable7.Dispose();
										num = 1;
										continue;
									case 1:
										goto IL_0714;
									case 2:
										if (disposable7 != null)
										{
											num = 0;
											continue;
										}
										goto IL_0716;
									}
									break;
								}
							}
							IL_0714:
							IL_0716:;
						}
						goto IL_0717;
						IL_038D:
						this.ᜢ.Clear();
						enumerator6 = this.ᜀ.MergedCells.ToArray(typeof(MergedCells)).GetEnumerator();
						num = 6;
						continue;
						Block_6:
						try
						{
							IL_0593:
							num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_0606;
								case 1:
									num = 0;
									continue;
								case 3:
								{
									if (!enumerator7.MoveNext())
									{
										num = 1;
										continue;
									}
									CellHyperlink cellHyperlink = (CellHyperlink)enumerator7.Current;
									this.\u171D.Add(cellHyperlink);
									num = 2;
									continue;
								}
								}
								IL_05BB:
								num = 3;
								continue;
								goto IL_05BB;
							}
							IL_0606:
							goto IL_03D4;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable8 = enumerator7 as IDisposable;
								num = 0;
								for (;;)
								{
									switch (num)
									{
									case 0:
										if (disposable8 != null)
										{
											num = 2;
											continue;
										}
										goto IL_0653;
									case 1:
										goto IL_0651;
									case 2:
										disposable8.Dispose();
										num = 1;
										continue;
									}
									break;
								}
							}
							IL_0651:
							IL_0653:;
						}
						goto Block_7;
						IL_03D4:
						this.\u171E.Clear();
						enumerator2 = this.ᜀ.Notes.ToArray(typeof(CellNote)).GetEnumerator();
						num = 1;
						continue;
						IL_0717:
						this.ᜠ.Clear();
						enumerator3 = this.ᜀ.Images.ToArray(typeof(CellImage)).GetEnumerator();
						num = 2;
						continue;
						IL_0815:
						this.ᜡ.Clear();
						enumerator8 = this.ᜀ.Cells.ToArray(typeof(Cell)).GetEnumerator();
						num = 5;
					}
				}
				IL_0852:
				if (true)
				{
				}
				this.ᜇ = this.ᜀ.AutoFitColWidth;
				this.ᜈ = this.ᜀ.AutoFitTitleWidth;
				this.ᜉ = this.ᜀ.SheetOptions.SheetTitle;
				this.ᜊ = this.ᜀ.SheetOptions;
				this.ᜍ = this.ᜀ.ItemType;
				this.ᜣ = this.ᜀ.Background;
				this.ᜎ = this.ᜀ.DataSource;
				this.ᜏ = this.ᜀ.SQLCommand;
				this.ᜐ = this.ᜀ.DataTable;
				this.ᜑ = this.ᜀ.ListView;
				this.\u1712 = this.ᜀ.Columns;
				this.\u1713 = this.ᜀ.HeaderRows;
				this.\u1714 = this.ᜀ.StartDataCol;
				this.\u1715 = this.ᜀ.FooterRows;
				this.\u1716 = this.ᜀ.Header;
				this.\u1717 = this.ᜀ.Titles;
				this.\u1718 = this.ᜀ.Footer;
				this.\u1719 = this.ᜀ.DataFormats;
				this.\u171A = this.ᜀ.CustomFormats;
				this.\u171B = this.ᜀ.ColumnsWidth;
				this.ᜦ = this.ᜀ.AddTitles;
				this.ᜧ = this.ᜀ.Options.InsertRowAfterTitle;
				this.ᜨ = this.ᜀ.MaxRows;
				this.ᜩ = this.ᜀ.SkipRows;
				this.ᜮ = this.ᜀ.Culture;
				this.ᜫ = this.ᜀ.DataExported;
				this.ᜉ = this.ᜀ.SheetName;
				this.ᜯ = this.ᜀ.ᜑ;
				this.\u171C = this.ᜀ.NotTruncatableColumns;
				return;
			}
		}

		// Token: 0x06000D98 RID: 3480 RVA: 0x000995D8 File Offset: 0x000985D8
		public void SaveToXLS()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					this.ᜀ.ColumnFormats.Clear();
					IEnumerator enumerator = this.ᜋ.ToArray(typeof(ColumnFormat)).GetEnumerator();
					int num = 0;
					for (;;)
					{
						IEnumerator enumerator2;
						IEnumerator enumerator3;
						IEnumerator enumerator4;
						switch (num)
						{
						case 0:
							if (true)
							{
							}
							try
							{
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
									{
										if (!enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										ColumnFormat columnFormat = (ColumnFormat)enumerator.Current;
										this.ᜀ.ColumnFormats.Add(columnFormat);
										num = 3;
										continue;
									}
									case 2:
										num = 4;
										continue;
									case 4:
										goto IL_0484;
									}
									IL_045E:
									num = 0;
									continue;
									goto IL_045E;
								}
								IL_0484:
								goto IL_0141;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable = enumerator as IDisposable;
									num = 0;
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
											goto IL_04D1;
										case 1:
											disposable.Dispose();
											num = 2;
											continue;
										case 2:
											goto IL_04CF;
										}
										break;
									}
								}
								IL_04CF:
								IL_04D1:;
							}
							goto Block_5;
						case 1:
							goto IL_065E;
						case 2:
							goto IL_04D2;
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
										if (!enumerator2.MoveNext())
										{
											num = 4;
											continue;
										}
										CellNote cellNote = (CellNote)enumerator2.Current;
										this.ᜀ.Notes.Add(cellNote);
										goto IL_07C6;
									}
									case 2:
										goto IL_07FA;
									case 3:
										goto IL_07D1;
									case 4:
										num = 2;
										continue;
									}
									goto IL_0789;
									IL_07C6:
									num = 3;
									continue;
									IL_0789:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_07C6;
									default:
										if (false)
										{
										}
										break;
									}
									IL_07D1:
									num = 0;
								}
								IL_07FA:
								goto IL_030E;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable2 = enumerator2 as IDisposable;
									num = 1;
									for (;;)
									{
										switch (num)
										{
										case 0:
											disposable2.Dispose();
											num = 2;
											continue;
										case 1:
											if (disposable2 != null)
											{
												num = 0;
												continue;
											}
											goto IL_0847;
										case 2:
											goto IL_0845;
										}
										break;
									}
								}
								IL_0845:
								IL_0847:;
							}
							goto IL_0848;
						case 4:
							goto IL_0246;
						case 5:
							goto IL_0598;
						case 6:
							try
							{
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
									{
										if (!enumerator3.MoveNext())
										{
											num = 2;
											continue;
										}
										Chart chart = (Chart)enumerator3.Current;
										this.ᜀ.Charts.Add(chart);
										num = 4;
										continue;
									}
									case 2:
										num = 3;
										continue;
									case 3:
										goto IL_00F3;
									}
									IL_00A1:
									num = 0;
									continue;
									goto IL_00A1;
								}
								IL_00F3:
								goto IL_0726;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable3 = enumerator3 as IDisposable;
									num = 1;
									for (;;)
									{
										switch (num)
										{
										case 0:
											goto IL_013E;
										case 1:
											if (disposable3 != null)
											{
												num = 2;
												continue;
											}
											goto IL_0140;
										case 2:
											disposable3.Dispose();
											num = 0;
											continue;
										}
										break;
									}
								}
								IL_013E:
								IL_0140:;
							}
							goto IL_0141;
						case 7:
							try
							{
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 1:
										num = 4;
										continue;
									case 3:
									{
										if (!enumerator4.MoveNext())
										{
											num = 1;
											continue;
										}
										CellImage cellImage = (CellImage)enumerator4.Current;
										this.ᜀ.Images.Add(cellImage);
										num = 0;
										continue;
									}
									case 4:
										goto IL_01F8;
									}
									IL_01D2:
									num = 3;
									continue;
									goto IL_01D2;
								}
								IL_01F8:
								goto IL_0848;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable4 = enumerator4 as IDisposable;
									num = 1;
									for (;;)
									{
										switch (num)
										{
										case 0:
											disposable4.Dispose();
											num = 2;
											continue;
										case 1:
											if (disposable4 != null)
											{
												num = 0;
												continue;
											}
											goto IL_0245;
										case 2:
											goto IL_0243;
										}
										break;
									}
								}
								IL_0243:
								IL_0245:;
							}
							goto Block_3;
						}
						break;
						IL_0141:
						this.ᜀ.ItemStyles.Clear();
						IEnumerator enumerator5 = this.ᜌ.ToArray(typeof(StripStyle)).GetEnumerator();
						num = 2;
						continue;
						IL_030E:
						this.ᜀ.Charts.Clear();
						enumerator3 = this.ᜟ.ToArray(typeof(Chart)).GetEnumerator();
						num = 6;
						continue;
						Block_3:
						IEnumerator enumerator6;
						try
						{
							IL_0246:
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 1:
									goto IL_02C0;
								case 3:
								{
									if (!enumerator6.MoveNext())
									{
										num = 4;
										continue;
									}
									MergedCells mergedCells = (MergedCells)enumerator6.Current;
									this.ᜀ.MergedCells.Add(mergedCells);
									num = 0;
									continue;
								}
								case 4:
									num = 1;
									continue;
								}
								IL_026E:
								num = 3;
								continue;
								goto IL_026E;
							}
							IL_02C0:
							goto IL_0885;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable5 = enumerator6 as IDisposable;
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_030B;
									case 1:
										disposable5.Dispose();
										num = 0;
										continue;
									case 2:
										if (disposable5 != null)
										{
											num = 1;
											continue;
										}
										goto IL_030D;
									}
									break;
								}
							}
							IL_030B:
							IL_030D:;
						}
						goto IL_030E;
						Block_5:
						try
						{
							IL_04D2:
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 1:
									num = 4;
									continue;
								case 3:
								{
									if (!enumerator5.MoveNext())
									{
										num = 1;
										continue;
									}
									StripStyle stripStyle = (StripStyle)enumerator5.Current;
									this.ᜀ.ItemStyles.Add(stripStyle);
									num = 0;
									continue;
								}
								case 4:
									goto IL_054A;
								}
								IL_04FA:
								num = 3;
								continue;
								goto IL_04FA;
							}
							IL_054A:
							goto IL_0355;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable6 = enumerator5 as IDisposable;
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										disposable6.Dispose();
										num = 1;
										continue;
									case 1:
										goto IL_0595;
									case 2:
										if (disposable6 != null)
										{
											num = 0;
											continue;
										}
										goto IL_0597;
									}
									break;
								}
							}
							IL_0595:
							IL_0597:;
						}
						goto Block_6;
						IL_0355:
						this.ᜀ.Hyperlinks.Clear();
						IEnumerator enumerator7 = this.\u171D.ToArray(typeof(CellHyperlink)).GetEnumerator();
						num = 5;
						continue;
						Block_7:
						IEnumerator enumerator8;
						try
						{
							IL_065E:
							num = 0;
							for (;;)
							{
								switch (num)
								{
								case 2:
									goto IL_06D8;
								case 3:
								{
									if (!enumerator8.MoveNext())
									{
										num = 4;
										continue;
									}
									Cell cell = (Cell)enumerator8.Current;
									this.ᜀ.Cells.Add(cell);
									num = 1;
									continue;
								}
								case 4:
									num = 2;
									continue;
								}
								IL_06B2:
								num = 3;
								continue;
								goto IL_06B2;
							}
							IL_06D8:
							goto IL_0392;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable7 = enumerator8 as IDisposable;
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_0723;
									case 1:
										disposable7.Dispose();
										num = 0;
										continue;
									case 2:
										if (disposable7 != null)
										{
											num = 1;
											continue;
										}
										goto IL_0725;
									}
									break;
								}
							}
							IL_0723:
							IL_0725:;
						}
						goto IL_0726;
						IL_0392:
						this.ᜀ.MergedCells.Clear();
						enumerator6 = this.ᜢ.ToArray(typeof(MergedCells)).GetEnumerator();
						num = 4;
						continue;
						Block_6:
						try
						{
							IL_0598:
							num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
								{
									if (!enumerator7.MoveNext())
									{
										num = 2;
										continue;
									}
									CellHyperlink cellHyperlink = (CellHyperlink)enumerator7.Current;
									this.ᜀ.Hyperlinks.Add(cellHyperlink);
									num = 1;
									continue;
								}
								case 2:
									num = 3;
									continue;
								case 3:
									goto IL_0610;
								}
								IL_05C0:
								num = 0;
								continue;
								goto IL_05C0;
							}
							IL_0610:
							goto IL_03CF;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable8 = enumerator7 as IDisposable;
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
										disposable8.Dispose();
										num = 2;
										continue;
									case 1:
										if (disposable8 != null)
										{
											num = 0;
											continue;
										}
										goto IL_065D;
									case 2:
										goto IL_065B;
									}
									break;
								}
							}
							IL_065B:
							IL_065D:;
						}
						goto Block_7;
						IL_03CF:
						this.ᜀ.Notes.Clear();
						enumerator2 = this.\u171E.ToArray(typeof(CellNote)).GetEnumerator();
						num = 3;
						continue;
						IL_0726:
						this.ᜀ.Images.Clear();
						enumerator4 = this.ᜠ.ToArray(typeof(CellImage)).GetEnumerator();
						num = 7;
						continue;
						IL_0848:
						this.ᜀ.Cells.Clear();
						enumerator8 = this.ᜡ.ToArray(typeof(Cell)).GetEnumerator();
						num = 1;
					}
				}
				IL_0885:
				this.ᜀ.AutoFitColWidth = this.ᜇ;
				this.ᜀ.AutoFitTitleWidth = this.ᜈ;
				this.ᜀ.SheetOptions.SheetTitle = this.ᜉ;
				this.ᜀ.SheetOptions = this.ᜊ;
				this.ᜀ.ItemType = this.ᜍ;
				this.ᜀ.Background = this.ᜣ;
				this.ᜀ.DataSource = this.ᜎ;
				this.ᜀ.SQLCommand = this.ᜏ;
				this.ᜀ.DataTable = this.ᜐ;
				this.ᜀ.ListView = this.ᜑ;
				this.ᜀ.Columns = this.\u1712;
				this.ᜀ.HeaderRows = this.\u1713;
				this.ᜀ.StartDataCol = this.\u1714;
				this.ᜀ.FooterRows = this.\u1715;
				this.ᜀ.Header = this.\u1716;
				this.ᜀ.Titles = this.\u1717;
				this.ᜀ.Footer = this.\u1718;
				this.ᜀ.DataFormats = this.\u1719;
				this.ᜀ.CustomFormats = this.\u171A;
				this.ᜀ.ColumnsWidth = this.\u171B;
				this.ᜀ.AddTitles = this.ᜦ;
				this.ᜀ.MaxRows = this.ᜨ;
				this.ᜀ.SkipRows = this.ᜩ;
				this.ᜀ.DataExported = this.ᜫ;
				this.ᜀ.ᜑ = this.ᜯ;
				this.ᜀ.Culture = this.ᜮ;
				return;
			}
		}

		// Token: 0x06000D99 RID: 3481 RVA: 0x0009A090 File Offset: 0x00099090
		public void SetColumnWidth(ushort Col, ushort Width)
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00A2;
				case 1:
					goto IL_0034;
				case 2:
					goto IL_004E;
				case 3:
					if (!this.ᜯ.ContainsKey(Col))
					{
						goto IL_00BC;
					}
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
						num = 0;
						continue;
					}
					break;
				}
				if (this.ᜯ == null)
				{
					num = 1;
					continue;
				}
				goto IL_004E;
				IL_0034:
				this.ᜯ = new Hashtable();
				num = 2;
				continue;
				IL_004E:
				num = 3;
			}
			IL_00A2:
			this.ᜯ[Col] = Width;
			return;
			IL_00BC:
			this.ᜯ.Add(Col, Width);
		}

		/// <summary>
		/// Adds boolean value to specified cell.
		/// </summary>
		/// <param name="Col">Column</param>
		/// <param name="Row">Row</param>
		/// <param name="Value">Boolean value</param>
		/// <returns>Cell object</returns>
		// Token: 0x06000D9A RID: 3482 RVA: 0x0009A170 File Offset: 0x00099170
		public Cell AddBoolean(ushort Col, ushort Row, bool Value)
		{
			for (;;)
			{
				IL_0030:
				int num = this.ᜡ.IndexOf(Col, Row);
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
							if (num >= 0)
							{
								num2 = 1;
								continue;
							}
							goto IL_008A;
						case 1:
							goto IL_0052;
						case 2:
							goto IL_0088;
						}
						goto IL_0030;
					}
					IL_0052:
					this.ᜡ.Remove(this.ᜡ[num]);
					if (true)
					{
					}
					num2 = 2;
				}
			}
			IL_0088:
			IL_008A:
			Cell cell = this.ᜡ.Add(new Cell());
			cell.CellType = CellType.Boolean;
			cell.Column = (int)Col;
			cell.Row = (int)Row;
			cell.Value = Value;
			return cell;
		}

		/// <summary>
		/// Adds the datetime value to specified cell.
		/// </summary>
		/// <param name="Col">Coulumn</param>
		/// <param name="Row">Row</param>
		/// <param name="Value">DateTime value</param>
		/// <returns>Cell object</returns>
		// Token: 0x06000D9B RID: 3483 RVA: 0x0009A23C File Offset: 0x0009923C
		public Cell AddDateTime(ushort Col, ushort Row, string DateTimeFormat, DateTime Value)
		{
			for (;;)
			{
				IL_0038:
				int num = this.ᜡ.IndexOf(Col, Row);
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
						break;
					default:
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
							if (num >= 0)
							{
								num2 = 1;
								continue;
							}
							goto IL_008A;
						case 1:
							goto IL_0064;
						case 2:
							goto IL_0088;
						}
						goto IL_0038;
					}
					IL_0064:
					this.ᜡ.Remove(this.ᜡ[num]);
					num2 = 2;
				}
			}
			IL_0088:
			IL_008A:
			Cell cell = this.ᜡ.Add(new Cell());
			cell.CellType = CellType.DateTime;
			cell.Column = (int)Col;
			cell.DateTimeFormat = DateTimeFormat;
			cell.Row = (int)Row;
			cell.Value = Value;
			return cell;
		}

		/// <summary>
		/// Adds the numeric value to specified cell.
		/// </summary>
		/// <param name="Col">Column</param>
		/// <param name="Row">Row</param>
		/// <param name="NumericFormat">Numberic Format string</param>
		/// <param name="Value">Double value</param>
		/// <returns>Cell object</returns>
		// Token: 0x06000D9C RID: 3484 RVA: 0x0009A310 File Offset: 0x00099310
		public Cell AddNumeric(ushort Col, ushort Row, string NumericFormat, double Value)
		{
			for (;;)
			{
				IL_0030:
				int num = this.ᜡ.IndexOf(Col, Row);
				int num2 = 1;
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
							goto IL_0052;
						case 1:
							if (num >= 0)
							{
								num2 = 0;
								continue;
							}
							goto IL_008A;
						case 2:
							goto IL_0088;
						}
						goto IL_0030;
					}
					IL_0052:
					if (true)
					{
					}
					this.ᜡ.Remove(this.ᜡ[num]);
					num2 = 2;
				}
			}
			IL_0088:
			IL_008A:
			Cell cell = this.ᜡ.Add(new Cell());
			cell.CellType = CellType.Numeric;
			cell.Column = (int)Col;
			cell.NumericFormat = NumericFormat;
			cell.Row = (int)Row;
			cell.Value = Value;
			return cell;
		}

		/// <summary>
		/// Adds the numeric value to specified cell.
		/// </summary>
		/// <param name="Col">Column</param>
		/// <param name="Row">Row</param>
		/// <param name="Value">Double value</param>
		/// <returns>Cell object</returns>
		// Token: 0x06000D9D RID: 3485 RVA: 0x0009A3E4 File Offset: 0x000993E4
		public Cell AddNumeric(ushort Col, ushort Row, double Value)
		{
			for (;;)
			{
				IL_0030:
				int num = this.ᜡ.IndexOf(Col, Row);
				int num2 = 1;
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
							goto IL_0052;
						case 1:
							if (num >= 0)
							{
								num2 = 0;
								continue;
							}
							goto IL_007F;
						case 2:
							goto IL_007D;
						}
						goto IL_0030;
					}
					IL_0052:
					this.ᜡ.Remove(this.ᜡ[num]);
					num2 = 2;
				}
			}
			IL_007D:
			IL_007F:
			if (true)
			{
			}
			Cell cell = this.ᜡ.Add(new Cell());
			cell.CellType = CellType.Numeric;
			cell.NumericFormat = string.Empty;
			cell.Column = (int)Col;
			cell.Row = (int)Row;
			cell.Value = Value;
			return cell;
		}

		/// <summary>
		/// Adds string value to specified cell.
		/// </summary>
		/// <param name="Col">Column</param>
		/// <param name="Row">Row</param>
		/// <param name="Value">String value</param>
		/// <returns>Cell object</returns>
		// Token: 0x06000D9E RID: 3486 RVA: 0x0009A4B8 File Offset: 0x000994B8
		public Cell AddString(ushort Col, ushort Row, string Value)
		{
			for (;;)
			{
				IL_0030:
				int num = this.ᜡ.IndexOf(Col, Row);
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
							if (num >= 0)
							{
								num2 = 2;
								continue;
							}
							goto IL_0087;
						case 1:
							goto IL_007D;
						case 2:
							goto IL_0052;
						}
						goto IL_0030;
					}
					IL_0052:
					this.ᜡ.Remove(this.ᜡ[num]);
					num2 = 1;
				}
			}
			IL_007D:
			if (true)
			{
			}
			IL_0087:
			Cell cell = this.ᜡ.Add(new Cell());
			cell.CellType = CellType.String;
			cell.Column = (int)Col;
			cell.Row = (int)Row;
			cell.Value = Value;
			return cell;
		}

		/// <summary>
		/// Adds a formula cell in specified cell.
		/// </summary>
		/// <param name="Col">Column</param>
		/// <param name="Row">Row</param>
		/// <param name="Value">Formula value</param>
		/// <returns>Cell object</returns>
		// Token: 0x06000D9F RID: 3487 RVA: 0x0009A57C File Offset: 0x0009957C
		public Cell AddFormula(ushort Col, ushort Row, string Value)
		{
			for (;;)
			{
				IL_0038:
				int num = this.ᜡ.IndexOf(Col, Row);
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
						if (true)
						{
						}
						switch (num2)
						{
						case 0:
							if (num >= 0)
							{
								num2 = 2;
								continue;
							}
							goto IL_008A;
						case 1:
							goto IL_0088;
						case 2:
							goto IL_0064;
						}
						goto IL_0038;
					}
					IL_0064:
					this.ᜡ.Remove(this.ᜡ[num]);
					num2 = 1;
				}
			}
			IL_0088:
			IL_008A:
			Cell cell = this.ᜡ.Add(new Cell());
			cell.CellType = CellType.Formula;
			cell.Column = (int)Col;
			cell.Row = (int)Row;
			cell.Value = Value;
			return cell;
		}

		/// <summary>
		/// Adds a hyperlink cell in specified cell.
		/// </summary>
		/// <param name="Col">Column</param>
		/// <param name="Row">Row</param>
		/// <param name="Title">Title</param>
		/// <param name="Url">Url</param>
		/// <returns>CellHyperlink object</returns>
		// Token: 0x06000DA0 RID: 3488 RVA: 0x0009A644 File Offset: 0x00099644
		public CellHyperlink AddHyperLink(ushort Col, ushort Row, string Title, string Url)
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
			CellHyperlink cellHyperlink = this.\u171D.Add(new CellHyperlink());
			cellHyperlink.Col = (int)Col;
			cellHyperlink.Row = (int)Row;
			cellHyperlink.Title = Title;
			cellHyperlink.Target = Url;
			cellHyperlink.Tip = Url;
			return cellHyperlink;
		}

		// Token: 0x06000DA1 RID: 3489 RVA: 0x0009A6B8 File Offset: 0x000996B8
		public MergedCells AddMerged(ushort FirstRow, ushort LastRow, ushort FirstCol, ushort LastCol)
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
			MergedCells mergedCells = this.ᜢ.Add(new MergedCells());
			mergedCells.StartRow = (int)FirstRow;
			mergedCells.EndRow = (int)LastRow;
			mergedCells.StartCol = (int)FirstCol;
			mergedCells.EndCol = (int)LastCol;
			return mergedCells;
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000DA2 RID: 3490 RVA: 0x0009A724 File Offset: 0x00099724
		internal ColumnsExport ColumnsExport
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
				return this.ᜁ;
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000DA3 RID: 3491 RVA: 0x0009A768 File Offset: 0x00099768
		internal RowExport ExportRowExport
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
				return this.ᜂ;
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000DA4 RID: 3492 RVA: 0x0009A7AC File Offset: 0x000997AC
		protected ushort StartDataRow
		{
			get
			{
				ushort num;
				for (;;)
				{
					num = 0;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num2 = 2;
							continue;
						case 1:
							goto IL_0036;
						case 2:
							if (this.\u1713 < this.\u1716.Count)
							{
								num2 = 8;
								continue;
							}
							goto IL_006D;
						case 3:
							goto IL_006D;
						case 4:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0036;
							default:
								if (false)
								{
								}
								num = (ushort)this.\u1716.Count;
								num2 = 7;
								continue;
							}
							break;
						case 5:
							num += (this.ᜦ ? 1 : 0);
							num2 = 6;
							continue;
						case 6:
							goto IL_0095;
						case 7:
							if (this.\u1713 > 0)
							{
								num2 = 0;
								continue;
							}
							goto IL_006D;
						case 8:
							if (true)
							{
							}
							num = (ushort)this.\u1713;
							num2 = 3;
							continue;
						}
						break;
						IL_0036:
						if (this.\u1716.Count > 0)
						{
							num2 = 4;
							continue;
						}
						IL_006D:
						num2 = 5;
					}
				}
				IL_0095:
				return num + (this.ᜧ ? 1 : 0);
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000DA5 RID: 3493 RVA: 0x0009A8F8 File Offset: 0x000998F8
		protected int CurrentRow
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
				return this.ᜃ;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000DA6 RID: 3494 RVA: 0x0009A93C File Offset: 0x0009993C
		// (set) Token: 0x06000DA7 RID: 3495 RVA: 0x0009A980 File Offset: 0x00099980
		internal int TotalCols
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
				return this.ᜅ;
			}
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜅ = value;
						num = 2;
						continue;
					case 2:
						return;
					}
					if (value == this.ᜅ)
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
						num = 0;
						break;
					}
				}
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000DA8 RID: 3496 RVA: 0x0009A9FC File Offset: 0x000999FC
		// (set) Token: 0x06000DA9 RID: 3497 RVA: 0x0009AA44 File Offset: 0x00099A44
		protected XlsExportStage ExportStage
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
				return this.ᜀ.ExportStage;
			}
			set
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						this.ᜀ.ExportStage = value;
						num = 0;
						continue;
					}
					if (value == this.ᜀ.ExportStage)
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
						break;
					}
				}
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000DAA RID: 3498 RVA: 0x0009AACC File Offset: 0x00099ACC
		// (set) Token: 0x06000DAB RID: 3499 RVA: 0x0009AB10 File Offset: 0x00099B10
		internal int RecordCounter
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
				return this.ᜄ;
			}
			set
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						this.ᜄ = value;
						num = 0;
						continue;
					}
					if (true)
					{
					}
					if (value == this.ᜄ)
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
						break;
					}
				}
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000DAC RID: 3500 RVA: 0x0009AB8C File Offset: 0x00099B8C
		// (set) Token: 0x06000DAD RID: 3501 RVA: 0x0009ABD0 File Offset: 0x00099BD0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public CellExport ExportCell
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
			set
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
						return;
					case 1:
						this.ᜀ = value;
						num = 0;
						continue;
					}
					if (value == this.ᜀ)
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
						break;
					}
				}
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000DAE RID: 3502 RVA: 0x0009AC4C File Offset: 0x00099C4C
		internal new int Index
		{
			get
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
						num = 1;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return -1;
						default:
							if (false)
							{
							}
							if (base.Collection is WorkSheets)
							{
								num = 2;
								continue;
							}
							return -1;
						}
						break;
					case 2:
						goto IL_0092;
					}
					if (base.Collection == null)
					{
						return -1;
					}
					num = 0;
				}
				IL_0092:
				return (base.Collection as WorkSheets).IndexOf(this);
			}
		}

		/// <summary>
		/// Gets or sets width of each column  in the result file is set automatically.
		/// </summary>
		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000DAF RID: 3503 RVA: 0x0009ACF0 File Offset: 0x00099CF0
		// (set) Token: 0x06000DB0 RID: 3504 RVA: 0x0009AD34 File Offset: 0x00099D34
		[DefaultValue(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public bool AutoFitColWidth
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
			set
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						return;
					case 2:
						this.ᜇ = value;
						num = 1;
						continue;
					}
					if (value == this.ᜇ)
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
						break;
					}
				}
			}
		}

		/// <summary>
		/// Gets or sets width of each column's title  in the result file is set automatically.
		/// </summary>
		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000DB1 RID: 3505 RVA: 0x0009ADB0 File Offset: 0x00099DB0
		// (set) Token: 0x06000DB2 RID: 3506 RVA: 0x0009ADF4 File Offset: 0x00099DF4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(false)]
		public bool AutoFitTitleWidth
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
				return this.ᜈ;
			}
			set
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						this.ᜈ = value;
						num = 0;
						continue;
					}
					if (value == this.ᜈ)
					{
						break;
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
						num = 1;
						break;
					}
				}
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000DB3 RID: 3507 RVA: 0x0009AE70 File Offset: 0x00099E70
		// (set) Token: 0x06000DB4 RID: 3508 RVA: 0x0009AEB4 File Offset: 0x00099EB4
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public string SheetName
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
				return this.ᜉ;
			}
			set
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
						return;
					case 1:
						this.ᜉ = value;
						this.SetName(value);
						num = 0;
						continue;
					}
					if (!(value != this.ᜉ))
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
						break;
					}
				}
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000DB5 RID: 3509 RVA: 0x0009AF3C File Offset: 0x00099F3C
		// (set) Token: 0x06000DB6 RID: 3510 RVA: 0x0009AF80 File Offset: 0x00099F80
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public SheetOptions Options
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
				return this.ᜊ;
			}
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 2:
						if (value == this.ᜊ)
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003B;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num = 4;
							continue;
						}
						break;
					case 3:
						num = 2;
						continue;
					case 4:
						goto IL_003B;
					}
					if (value != null)
					{
						num = 3;
						continue;
					}
					break;
					IL_003B:
					this.ᜊ = value;
					num = 0;
				}
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000DB7 RID: 3511 RVA: 0x0009B018 File Offset: 0x0009A018
		// (set) Token: 0x06000DB8 RID: 3512 RVA: 0x0009B05C File Offset: 0x0009A05C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor(typeof(ColumnFormatsCollectionEditor), typeof(UITypeEditor))]
		public ColumnFormats ColumnFormats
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
				return this.ᜋ;
			}
			set
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_003B;
					case 1:
						if (value == this.ᜋ)
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003B;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					case 2:
						num = 1;
						continue;
					case 3:
						goto IL_004A;
					}
					if (value != null)
					{
						num = 2;
						continue;
					}
					return;
					IL_003B:
					this.ᜋ = value;
					num = 3;
				}
				IL_004A:
				if (true)
				{
				}
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000DB9 RID: 3513 RVA: 0x0009B0F4 File Offset: 0x0009A0F4
		// (set) Token: 0x06000DBA RID: 3514 RVA: 0x0009B138 File Offset: 0x0009A138
		[Editor(typeof(CellItemStylesCollectionEditor), typeof(UITypeEditor))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ItemStyles ItemStyles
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
				return this.ᜌ;
			}
			set
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						num = 4;
						continue;
					case 2:
						goto IL_004A;
					case 3:
						goto IL_003B;
					case 4:
						if (value == this.ᜌ)
						{
							goto IL_0083;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003B;
						default:
							if (false)
							{
							}
							num = 3;
							continue;
						}
						break;
					}
					if (value != null)
					{
						num = 1;
						continue;
					}
					break;
					IL_003B:
					this.ᜌ = value;
					num = 2;
				}
				IL_004A:
				IL_0083:
				if (true)
				{
				}
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000DBB RID: 3515 RVA: 0x0009B1D0 File Offset: 0x0009A1D0
		// (set) Token: 0x06000DBC RID: 3516 RVA: 0x0009B214 File Offset: 0x0009A214
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(CellItemType.None)]
		public CellItemType ItemType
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
				return this.ᜍ;
			}
			set
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						this.ᜍ = value;
						num = 2;
						continue;
					case 2:
						return;
					}
					if (value == this.ᜍ)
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
						break;
					}
				}
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000DBD RID: 3517 RVA: 0x0009B290 File Offset: 0x0009A290
		// (set) Token: 0x06000DBE RID: 3518 RVA: 0x0009B2D4 File Offset: 0x0009A2D4
		[Editor(typeof(HyperlinksCollectionEditor), typeof(UITypeEditor))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public CellHyperlinks Hyperlinks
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
				return this.\u171D;
			}
			set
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
						if (value == this.\u171D)
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0043;
						default:
							if (false)
							{
							}
							num = 3;
							continue;
						}
						break;
					case 1:
						return;
					case 2:
						num = 0;
						continue;
					case 3:
						goto IL_0043;
					}
					if (value != null)
					{
						num = 2;
						continue;
					}
					break;
					IL_0043:
					this.\u171D = value;
					num = 1;
				}
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000DBF RID: 3519 RVA: 0x0009B36C File Offset: 0x0009A36C
		// (set) Token: 0x06000DC0 RID: 3520 RVA: 0x0009B3B0 File Offset: 0x0009A3B0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor(typeof(CollectionEditor), typeof(UITypeEditor))]
		public CellNotes Notes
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
				return this.\u171E;
			}
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (value == this.\u171E)
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003B;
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
					case 2:
						goto IL_003B;
					case 3:
						return;
					case 4:
						num = 0;
						continue;
					}
					if (value != null)
					{
						num = 4;
						continue;
					}
					break;
					IL_003B:
					this.\u171E = value;
					num = 3;
				}
			}
		}

		/// <summary>
		/// Allows you to select string fields that will not be truncated by occurrences of carriage returns. 
		/// </summary>
		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000DC1 RID: 3521 RVA: 0x0009B448 File Offset: 0x0009A448
		// (set) Token: 0x06000DC2 RID: 3522 RVA: 0x0009B48C File Offset: 0x0009A48C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", typeof(UITypeEditor))]
		[Description("Allows you to select string fields that will not be truncated by occurrences of carriage returns.")]
		public StringListCollection NotTruncatableColumns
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
				return this.\u171C;
			}
			set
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
						num = 4;
						continue;
					case 1:
						goto IL_003B;
					case 3:
						return;
					case 4:
						if (value == this.\u171C)
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003B;
						default:
							if (false)
							{
							}
							num = 1;
							continue;
						}
						break;
					}
					if (value != null)
					{
						num = 0;
						continue;
					}
					break;
					IL_003B:
					this.\u171C = value;
					num = 3;
				}
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000DC3 RID: 3523 RVA: 0x0009B524 File Offset: 0x0009A524
		// (set) Token: 0x06000DC4 RID: 3524 RVA: 0x0009B568 File Offset: 0x0009A568
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor(typeof(ChartsCollectionEditor), typeof(UITypeEditor))]
		public Charts Charts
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
				return this.ᜟ;
			}
			set
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (value == this.ᜟ)
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0043;
						default:
							if (false)
							{
							}
							num = 4;
							continue;
						}
						break;
					case 1:
						return;
					case 2:
						if (true)
						{
						}
						break;
					case 3:
						num = 0;
						continue;
					case 4:
						goto IL_0043;
					}
					if (value != null)
					{
						num = 3;
						continue;
					}
					break;
					IL_0043:
					this.ᜟ = value;
					num = 1;
				}
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000DC5 RID: 3525 RVA: 0x0009B600 File Offset: 0x0009A600
		// (set) Token: 0x06000DC6 RID: 3526 RVA: 0x0009B644 File Offset: 0x0009A644
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor(typeof(ImagesCollectionEditor), typeof(UITypeEditor))]
		public CellImages Images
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
				return this.ᜠ;
			}
			set
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_003B;
					case 2:
						return;
					case 3:
						if (value == this.ᜠ)
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003B;
						default:
							if (false)
							{
							}
							num = 1;
							continue;
						}
						break;
					case 4:
						num = 3;
						continue;
					}
					if (value != null)
					{
						num = 4;
						continue;
					}
					break;
					IL_003B:
					if (true)
					{
					}
					this.ᜠ = value;
					num = 2;
				}
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000DC7 RID: 3527 RVA: 0x0009B6DC File Offset: 0x0009A6DC
		// (set) Token: 0x06000DC8 RID: 3528 RVA: 0x0009B720 File Offset: 0x0009A720
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor(typeof(CellsCollectionEditor), typeof(UITypeEditor))]
		public Cells Cells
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
				return this.ᜡ;
			}
			set
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						goto IL_003B;
					case 3:
						if (value == this.ᜡ)
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003B;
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
						break;
					case 4:
						num = 3;
						continue;
					}
					if (value != null)
					{
						num = 4;
						continue;
					}
					break;
					IL_003B:
					this.ᜡ = value;
					num = 0;
				}
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000DC9 RID: 3529 RVA: 0x0009B7B8 File Offset: 0x0009A7B8
		// (set) Token: 0x06000DCA RID: 3530 RVA: 0x0009B7FC File Offset: 0x0009A7FC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor(typeof(CollectionEditor), typeof(UITypeEditor))]
		public MergedCellList MergedCells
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
				return this.ᜢ;
			}
			set
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						return;
					case 2:
						goto IL_0043;
					case 3:
						num = 4;
						continue;
					case 4:
						if (value == this.ᜢ)
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0043;
						default:
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					}
					if (value != null)
					{
						if (true)
						{
						}
						num = 3;
						continue;
					}
					break;
					IL_0043:
					this.ᜢ = value;
					num = 1;
				}
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000DCB RID: 3531 RVA: 0x0009B894 File Offset: 0x0009A894
		// (set) Token: 0x06000DCC RID: 3532 RVA: 0x0009B8D8 File Offset: 0x0009A8D8
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public CellGraphic Background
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
				return this.ᜣ;
			}
			set
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_003B;
					case 1:
						num = 4;
						continue;
					case 3:
						return;
					case 4:
						if (value == this.ᜣ)
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003B;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					if (value != null)
					{
						num = 1;
						continue;
					}
					break;
					IL_003B:
					this.ᜣ = value;
					num = 3;
				}
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000DCD RID: 3533 RVA: 0x0009B970 File Offset: 0x0009A970
		// (set) Token: 0x06000DCE RID: 3534 RVA: 0x0009B9B4 File Offset: 0x0009A9B4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(0)]
		public int HeaderRows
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
				return this.\u1713;
			}
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.\u1713 = value;
						num = 2;
						continue;
					case 1:
						if (true)
						{
						}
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
					case 2:
						return;
					}
					if (value == this.\u1713)
					{
						break;
					}
					num = 0;
				}
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000DCF RID: 3535 RVA: 0x0009BA30 File Offset: 0x0009AA30
		// (set) Token: 0x06000DD0 RID: 3536 RVA: 0x0009BA74 File Offset: 0x0009AA74
		[DefaultValue(0)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public byte StartDataCol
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
				return this.\u1714;
			}
			set
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.\u1714 = value;
						num = 1;
						continue;
					case 1:
						return;
					case 2:
						if (true)
						{
						}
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
					}
					if (value == this.\u1714)
					{
						break;
					}
					num = 0;
				}
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000DD1 RID: 3537 RVA: 0x0009BAF0 File Offset: 0x0009AAF0
		// (set) Token: 0x06000DD2 RID: 3538 RVA: 0x0009BB34 File Offset: 0x0009AB34
		[DefaultValue(0)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public int FooterRows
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
				return this.\u1715;
			}
			set
			{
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
							continue;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 1:
						return;
					case 2:
						this.\u1715 = value;
						num = 1;
						continue;
					}
					if (true)
					{
					}
					if (value == this.\u1715)
					{
						break;
					}
					num = 2;
				}
			}
		}

		/// <summary>
		/// Gets or sets the field bindings and display attributes of the columns in the exported file.
		/// </summary>
		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x0009BBB0 File Offset: 0x0009ABB0
		// (set) Token: 0x06000DD4 RID: 3540 RVA: 0x0009BBF4 File Offset: 0x0009ABF4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor(typeof(ExportColumnsEditor), typeof(UITypeEditor))]
		public StringListCollection Columns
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
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						if (true)
						{
						}
						this.\u1712 = value;
						num = 0;
						continue;
					case 2:
						if (value != this.\u1712)
						{
							num = 1;
							continue;
						}
						return;
					case 3:
						goto IL_0055;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0055:
						num = 2;
						break;
					default:
						if (false)
						{
						}
						if (value == null)
						{
							return;
						}
						num = 3;
						break;
					}
				}
			}
		}

		/// <summary>
		/// Gets or sets the text placed before the exproted data.
		/// </summary>
		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000DD5 RID: 3541 RVA: 0x0009BC8C File Offset: 0x0009AC8C
		// (set) Token: 0x06000DD6 RID: 3542 RVA: 0x0009BCD0 File Offset: 0x0009ACD0
		[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", typeof(UITypeEditor))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public StringListCollection Header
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
				return this.\u1716;
			}
			set
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (value != this.\u1716)
						{
							num = 2;
							continue;
						}
						return;
					case 1:
						goto IL_005D;
					case 2:
						this.\u1716 = value;
						num = 3;
						continue;
					case 3:
						return;
					case 4:
						if (true)
						{
						}
						break;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_005D:
						num = 0;
						break;
					default:
						if (false)
						{
						}
						if (value == null)
						{
							return;
						}
						num = 1;
						break;
					}
				}
			}
		}

		/// <summary>
		/// Gets or sets the column titles in the result file.
		/// </summary>
		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000DD7 RID: 3543 RVA: 0x0009BD68 File Offset: 0x0009AD68
		// (set) Token: 0x06000DD8 RID: 3544 RVA: 0x0009BDAC File Offset: 0x0009ADAC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", typeof(UITypeEditor))]
		public StringListCollection Titles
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
				return this.\u1717;
			}
			set
			{
				if (true)
				{
				}
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 2:
						if (value != this.\u1717)
						{
							num = 3;
							continue;
						}
						return;
					case 3:
						this.\u1717 = value;
						num = 0;
						continue;
					case 4:
						goto IL_005D;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_005D:
						num = 2;
						break;
					default:
						if (false)
						{
						}
						if (value == null)
						{
							return;
						}
						num = 4;
						break;
					}
				}
			}
		}

		/// <summary>
		/// Gets or sets the text placed after the exproted data.
		/// </summary>
		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000DD9 RID: 3545 RVA: 0x0009BE44 File Offset: 0x0009AE44
		// (set) Token: 0x06000DDA RID: 3546 RVA: 0x0009BE88 File Offset: 0x0009AE88
		[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", typeof(UITypeEditor))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public StringListCollection Footer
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
				return this.\u1718;
			}
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.\u1718 = value;
						num = 2;
						continue;
					case 2:
						return;
					case 3:
						goto IL_0055;
					case 4:
						if (value != this.\u1718)
						{
							num = 0;
							continue;
						}
						return;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0055:
						if (true)
						{
						}
						num = 4;
						break;
					default:
						if (false)
						{
						}
						if (value == null)
						{
							return;
						}
						num = 3;
						break;
					}
				}
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000DDB RID: 3547 RVA: 0x0009BF20 File Offset: 0x0009AF20
		// (set) Token: 0x06000DDC RID: 3548 RVA: 0x0009BF64 File Offset: 0x0009AF64
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public FormatsExport FormatsExport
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
				return this.\u1719;
			}
			set
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						this.\u1719 = value;
						num = 0;
						continue;
					case 3:
						goto IL_005D;
					case 4:
						if (value != this.\u1719)
						{
							num = 1;
							continue;
						}
						return;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_005D:
						num = 4;
						break;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						if (value == null)
						{
							return;
						}
						num = 3;
						break;
					}
				}
			}
		}

		/// <summary>
		/// Gets or sets a special format for data exported.
		/// </summary>
		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000DDD RID: 3549 RVA: 0x0009BFFC File Offset: 0x0009AFFC
		// (set) Token: 0x06000DDE RID: 3550 RVA: 0x0009C040 File Offset: 0x0009B040
		[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", typeof(UITypeEditor))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public StringListCollection CustomFormats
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
				return this.\u171A;
			}
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (value != this.\u171A)
						{
							num = 2;
							continue;
						}
						return;
					case 1:
						if (true)
						{
						}
						break;
					case 2:
						this.\u171A = value;
						num = 3;
						continue;
					case 3:
						return;
					case 4:
						goto IL_005D;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_005D:
						num = 0;
						break;
					default:
						if (false)
						{
						}
						if (value == null)
						{
							return;
						}
						num = 4;
						break;
					}
				}
			}
		}

		/// <summary>
		/// Gets or sets column width of result file.
		/// </summary>
		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000DDF RID: 3551 RVA: 0x0009C0D8 File Offset: 0x0009B0D8
		// (set) Token: 0x06000DE0 RID: 3552 RVA: 0x0009C11C File Offset: 0x0009B11C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", typeof(UITypeEditor))]
		public StringListCollection ColumnsWidth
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
				return this.\u171B;
			}
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_005D;
					case 2:
						return;
					case 3:
						this.\u171B = value;
						num = 2;
						continue;
					case 4:
						if (value != this.\u171B)
						{
							num = 3;
							continue;
						}
						return;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_005D:
						num = 4;
						break;
					default:
						if (false)
						{
						}
						if (value == null)
						{
							return;
						}
						if (true)
						{
						}
						num = 0;
						break;
					}
				}
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000DE1 RID: 3553 RVA: 0x0009C1B4 File Offset: 0x0009B1B4
		// (set) Token: 0x06000DE2 RID: 3554 RVA: 0x0009C1F8 File Offset: 0x0009B1F8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(12.75)]
		public double DefRowHeight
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
				return this.ᜤ;
			}
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜤ = value;
						num = 2;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 2:
						return;
					}
					if (true)
					{
					}
					if (value == this.ᜤ)
					{
						break;
					}
					num = 0;
				}
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000DE3 RID: 3555 RVA: 0x0009C274 File Offset: 0x0009B274
		// (set) Token: 0x06000DE4 RID: 3556 RVA: 0x0009C2B8 File Offset: 0x0009B2B8
		[DefaultValue(8)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public int DefColWidth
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
				return this.ᜥ;
			}
			set
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						this.ᜥ = value;
						num = 0;
						continue;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					}
					if (value == this.ᜥ)
					{
						break;
					}
					if (true)
					{
					}
					num = 1;
				}
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000DE5 RID: 3557 RVA: 0x0009C334 File Offset: 0x0009B334
		// (set) Token: 0x06000DE6 RID: 3558 RVA: 0x0009C378 File Offset: 0x0009B378
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(true)]
		public bool AllowTitles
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
				return this.ᜦ;
			}
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 2:
						this.ᜦ = value;
						num = 0;
						continue;
					}
					if (true)
					{
					}
					if (value == this.ᜦ)
					{
						break;
					}
					num = 2;
				}
			}
		}

		/// <summary>
		/// Determines the number of rows that exported from the source table. If MaxRows equals 0, then the recrods exported no limited. 
		/// </summary>
		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000DE7 RID: 3559 RVA: 0x0009C3F4 File Offset: 0x0009B3F4
		// (set) Token: 0x06000DE8 RID: 3560 RVA: 0x0009C438 File Offset: 0x0009B438
		[DefaultValue(0)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public int MaxRows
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
				return this.ᜨ;
			}
			set
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜨ = value;
						num = 1;
						continue;
					case 1:
						return;
					case 2:
						if (true)
						{
						}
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
					}
					if (value == this.ᜨ)
					{
						break;
					}
					num = 0;
				}
			}
		}

		/// <summary>
		/// Determines the number of records, which are not exported. If SkipRecCount = 0, then all the records are exported.
		/// </summary>
		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000DE9 RID: 3561 RVA: 0x0009C4B4 File Offset: 0x0009B4B4
		// (set) Token: 0x06000DEA RID: 3562 RVA: 0x0009C4F8 File Offset: 0x0009B4F8
		[DefaultValue(0)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public int SkipRows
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
				return this.ᜩ;
			}
			set
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜩ = value;
						num = 1;
						continue;
					case 1:
						return;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					}
					if (value == this.ᜩ)
					{
						break;
					}
					if (true)
					{
					}
					num = 0;
				}
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000DEB RID: 3563 RVA: 0x0009C574 File Offset: 0x0009B574
		// (set) Token: 0x06000DEC RID: 3564 RVA: 0x0009C5B8 File Offset: 0x0009B5B8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(true)]
		public bool Exported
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
				return this.ᜪ;
			}
			set
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						this.ᜪ = value;
						num = 0;
						continue;
					case 2:
						if (true)
						{
						}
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
					}
					if (value == this.ᜪ)
					{
						break;
					}
					num = 1;
				}
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000DED RID: 3565 RVA: 0x0009C634 File Offset: 0x0009B634
		// (set) Token: 0x06000DEE RID: 3566 RVA: 0x0009C678 File Offset: 0x0009B678
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(true)]
		public bool DataExported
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
				return this.ᜫ;
			}
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						if (true)
						{
						}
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
					case 2:
						this.ᜫ = value;
						num = 0;
						continue;
					}
					if (value == this.ᜫ)
					{
						break;
					}
					num = 2;
				}
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000DEF RID: 3567 RVA: 0x0009C6F4 File Offset: 0x0009B6F4
		// (set) Token: 0x06000DF0 RID: 3568 RVA: 0x0009C738 File Offset: 0x0009B738
		[DefaultValue(0)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public int Tag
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
				return this.ᜬ;
			}
			set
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
					case 1:
						return;
					case 2:
						this.ᜬ = value;
						num = 1;
						continue;
					}
					if (value == this.ᜬ)
					{
						break;
					}
					num = 2;
				}
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000DF1 RID: 3569 RVA: 0x0009C7B4 File Offset: 0x0009B7B4
		internal sprᱨ ColumnList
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
				return this.ᜭ;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000DF2 RID: 3570 RVA: 0x0009C7F8 File Offset: 0x0009B7F8
		internal bool NeedCheckRowHeight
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
				return this.ᜆ;
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000DF3 RID: 3571 RVA: 0x0009C83C File Offset: 0x0009B83C
		// (set) Token: 0x06000DF4 RID: 3572 RVA: 0x0009C880 File Offset: 0x0009B880
		internal CultureInfo Culture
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
				return this.ᜮ;
			}
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0055;
					case 2:
						if (true)
						{
						}
						if (value != this.ᜮ)
						{
							num = 3;
							continue;
						}
						return;
					case 3:
						this.ᜮ = value;
						num = 4;
						continue;
					case 4:
						return;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0055:
						num = 2;
						break;
					default:
						if (false)
						{
						}
						if (value == null)
						{
							return;
						}
						num = 0;
						break;
					}
				}
			}
		}

		/// <summary>
		/// Gets or sets the data source type.
		/// </summary>
		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000DF5 RID: 3573 RVA: 0x0009C918 File Offset: 0x0009B918
		// (set) Token: 0x06000DF6 RID: 3574 RVA: 0x0009C95C File Offset: 0x0009B95C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(ExportSource.SqlCommand)]
		public ExportSource DataSource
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
				return this.ᜎ;
			}
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜎ = value;
						num = 2;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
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
					case 2:
						goto IL_006C;
					}
					if (value == this.ᜎ)
					{
						break;
					}
					num = 0;
				}
				IL_006C:
				this.ᜀ(value, this.SQLCommand, this.DataTable, this.ListView);
			}
		}

		/// <summary>
		/// Gets or sets the exported SQL command.
		/// </summary>
		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000DF7 RID: 3575 RVA: 0x0009C9F0 File Offset: 0x0009B9F0
		// (set) Token: 0x06000DF8 RID: 3576 RVA: 0x0009CA34 File Offset: 0x0009BA34
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public IDbCommand SQLCommand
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
				return this.ᜏ;
			}
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0064;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 2:
						this.ᜏ = value;
						num = 0;
						continue;
					}
					if (value == this.ᜏ)
					{
						break;
					}
					num = 2;
				}
				IL_0064:
				if (true)
				{
				}
				this.ᜀ(this.DataSource, value, this.DataTable, this.ListView);
			}
		}

		/// <summary>
		/// Gets or sets the exported table.
		/// </summary>
		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000DF9 RID: 3577 RVA: 0x0009CAC8 File Offset: 0x0009BAC8
		// (set) Token: 0x06000DFA RID: 3578 RVA: 0x0009CB0C File Offset: 0x0009BB0C
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public DataTable DataTable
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
				return this.ᜐ;
			}
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_006C;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 2:
						if (true)
						{
						}
						this.ᜐ = value;
						num = 0;
						continue;
					}
					if (value == this.ᜐ)
					{
						break;
					}
					num = 2;
				}
				IL_006C:
				this.ᜀ(this.DataSource, this.SQLCommand, value, this.ListView);
			}
		}

		/// <summary>
		/// Gets or sets the exported list view.
		/// </summary>
		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000DFB RID: 3579 RVA: 0x0009CBA0 File Offset: 0x0009BBA0
		// (set) Token: 0x06000DFC RID: 3580 RVA: 0x0009CBE4 File Offset: 0x0009BBE4
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public ListView ListView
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
				return this.ᜑ;
			}
			set
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_006C;
					case 1:
						this.ᜑ = value;
						num = 0;
						continue;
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
							break;
						}
						break;
					}
					if (value == this.ᜑ)
					{
						break;
					}
					num = 1;
				}
				IL_006C:
				this.ᜀ(this.DataSource, this.SQLCommand, this.DataTable, value);
			}
		}

		// Token: 0x04000A77 RID: 2679
		internal CellExport ᜀ;

		// Token: 0x04000A78 RID: 2680
		private ColumnsExport ᜁ;

		// Token: 0x04000A79 RID: 2681
		private RowExport ᜂ;

		// Token: 0x04000A7A RID: 2682
		private int ᜃ;

		// Token: 0x04000A7B RID: 2683
		private int ᜄ;

		// Token: 0x04000A7C RID: 2684
		private int ᜅ;

		// Token: 0x04000A7D RID: 2685
		private bool ᜆ;

		// Token: 0x04000A7E RID: 2686
		private bool ᜇ;

		// Token: 0x04000A7F RID: 2687
		private bool ᜈ;

		// Token: 0x04000A80 RID: 2688
		private string ᜉ = string.Empty;

		// Token: 0x04000A81 RID: 2689
		private SheetOptions ᜊ = new SheetOptions();

		// Token: 0x04000A82 RID: 2690
		private ColumnFormats ᜋ;

		// Token: 0x04000A83 RID: 2691
		private ItemStyles ᜌ;

		// Token: 0x04000A84 RID: 2692
		private CellItemType ᜍ;

		// Token: 0x04000A85 RID: 2693
		private ExportSource ᜎ;

		// Token: 0x04000A86 RID: 2694
		private IDbCommand ᜏ;

		// Token: 0x04000A87 RID: 2695
		private DataTable ᜐ;

		// Token: 0x04000A88 RID: 2696
		private ListView ᜑ;

		// Token: 0x04000A89 RID: 2697
		private StringListCollection \u1712 = new StringListCollection();

		// Token: 0x04000A8A RID: 2698
		private int \u1713;

		// Token: 0x04000A8B RID: 2699
		private byte \u1714;

		// Token: 0x04000A8C RID: 2700
		private int \u1715;

		// Token: 0x04000A8D RID: 2701
		private StringListCollection \u1716 = new StringListCollection();

		// Token: 0x04000A8E RID: 2702
		private StringListCollection \u1717 = new StringListCollection();

		// Token: 0x04000A8F RID: 2703
		private StringListCollection \u1718 = new StringListCollection();

		// Token: 0x04000A90 RID: 2704
		private FormatsExport \u1719;

		// Token: 0x04000A91 RID: 2705
		private StringListCollection \u171A = new StringListCollection();

		// Token: 0x04000A92 RID: 2706
		private StringListCollection \u171B = new StringListCollection();

		// Token: 0x04000A93 RID: 2707
		private StringListCollection \u171C = new StringListCollection();

		// Token: 0x04000A94 RID: 2708
		private CellHyperlinks \u171D;

		// Token: 0x04000A95 RID: 2709
		private CellNotes \u171E;

		// Token: 0x04000A96 RID: 2710
		private Charts ᜟ;

		// Token: 0x04000A97 RID: 2711
		private CellImages ᜠ;

		// Token: 0x04000A98 RID: 2712
		private Cells ᜡ;

		// Token: 0x04000A99 RID: 2713
		private MergedCellList ᜢ;

		// Token: 0x04000A9A RID: 2714
		private CellGraphic ᜣ = new CellGraphic();

		// Token: 0x04000A9B RID: 2715
		private double ᜤ = 12.75;

		// Token: 0x04000A9C RID: 2716
		private int ᜥ = 8;

		// Token: 0x04000A9D RID: 2717
		private bool ᜦ = true;

		// Token: 0x04000A9E RID: 2718
		private string[] \u2593\u0097\u0081\u008C;

		// Token: 0x04000A9F RID: 2719
		private bool ᜧ;

		// Token: 0x04000AA0 RID: 2720
		private int ᜨ;

		// Token: 0x04000AA1 RID: 2721
		private int ᜩ;

		// Token: 0x04000AA2 RID: 2722
		private bool ᜪ = true;

		// Token: 0x04000AA3 RID: 2723
		private bool ᜫ = true;

		// Token: 0x04000AA4 RID: 2724
		private int ᜬ;

		// Token: 0x04000AA5 RID: 2725
		private sprᱨ ᜭ = new sprᱨ();

		// Token: 0x04000AA6 RID: 2726
		private CultureInfo ᜮ = CultureInfo.CurrentCulture;

		// Token: 0x04000AA7 RID: 2727
		internal Hashtable ᜯ;
	}
}
