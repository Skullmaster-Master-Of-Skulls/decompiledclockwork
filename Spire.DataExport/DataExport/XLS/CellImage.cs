using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Runtime.InteropServices;
using Spire.DataExport.CollectionEditors;
using Spire.DataExport.PropEditors;
using Spire.DataExport.TypeConverters;
using Spire.DataExport.Utils;

namespace Spire.DataExport.XLS
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x020001AD RID: 429
	[TypeConverter(typeof(CollectionTypeConverter))]
	public class CellImage : CustomItem, ICloneable
	{
		// Token: 0x06000BE2 RID: 3042 RVA: 0x0007CC9C File Offset: 0x0007BC9C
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
			return new CellImage
			{
				Column = this.Column,
				PictureName = this.PictureName,
				Row = this.Row,
				Title = this.Title,
				Zoom = this.Zoom
			};
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x0007CD1C File Offset: 0x0007BD1C
		internal override void InitCollectionItem()
		{
			int num = 9;
			int num3;
			int num4;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				IL_0067:
				int num2 = 10;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 1;
						continue;
					case 1:
						goto IL_0091;
					case 2:
						num2 = 7;
						continue;
					case 3:
						goto IL_0091;
					case 4:
						if (true)
						{
						}
						num2 = 5;
						continue;
					case 5:
						if (base.Collection != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_0103;
					case 6:
						return;
					case 7:
						if (base.Collection is CellImages)
						{
							num2 = 0;
							continue;
						}
						goto IL_0103;
					case 8:
						if (!(base.Collection as CellImages).Find(string.Format(HyperlinksCollectionEditor.b("氤䨦䠨䰪䠬瀮䨰\u0332䠴", num), num3), ref num4))
						{
							num2 = 9;
							continue;
						}
						num3++;
						num2 = 3;
						continue;
					case 9:
						goto IL_0103;
					case 10:
						if (this.ᜅ.Length == 0)
						{
							num2 = 4;
							continue;
						}
						return;
					}
					goto IL_0063;
					IL_0091:
					num2 = 8;
					continue;
					IL_0103:
					this.ᜅ = string.Format(HyperlinksCollectionEditor.b("氤䨦䠨䰪䠬瀮䨰\u0332䠴", num), num3);
					num2 = 6;
				}
				return;
			}
			default:
				if (false)
				{
				}
				break;
			}
			IL_0063:
			num3 = 0;
			num4 = 0;
			goto IL_0067;
		}

		// Token: 0x06000BE4 RID: 3044
		[DllImport("gdi32")]
		private static extern IntPtr GetStockObject(int A_0);

		// Token: 0x06000BE5 RID: 3045
		[DllImport("gdi32")]
		public static extern IntPtr CreateCompatibleDC(IntPtr hdc);

		// Token: 0x06000BE6 RID: 3046
		[DllImport("gdi32")]
		public static extern bool DeleteDC(IntPtr hdc);

		// Token: 0x06000BE7 RID: 3047 RVA: 0x0007CE94 File Offset: 0x0007BE94
		internal spr\u1DCA ᜀ()
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				spr\u1DCA spr_u1DCA;
				for (;;)
				{
					spr_u1DCA.ᜀ = 0;
					spr_u1DCA.ᜁ = 0;
					spr_u1DCA.ᜂ = 0;
					spr_u1DCA.ᜃ = 0;
					spr_u1DCA.ᜄ = 0;
					spr_u1DCA.ᜅ = 0;
					spr_u1DCA.ᜆ = 0;
					spr_u1DCA.ᜇ = 0;
					spr_u1DCA.ᜈ = 0;
					int num2 = 4;
					for (;;)
					{
						int num3;
						switch (num2)
						{
						case 0:
						{
							if (!this.Sheet.ExportCell.Pictures.Find(this.ᜄ, ref num3))
							{
								num2 = 2;
								continue;
							}
							CellPicture cellPicture = this.Sheet.ExportCell.Pictures[num3];
							Graphics graphics = Graphics.FromHwnd((IntPtr)0);
							num2 = 6;
							continue;
						}
						case 1:
							goto IL_0100;
						case 2:
							return spr_u1DCA;
						case 3:
							if (this.Sheet.ExportCell == null)
							{
								num2 = 1;
								continue;
							}
							goto IL_060D;
						case 4:
							if (this.Sheet != null)
							{
								num2 = 5;
								continue;
							}
							return spr_u1DCA;
						case 5:
							num2 = 3;
							continue;
						case 6:
							try
							{
								for (;;)
								{
									Font font = Font.FromHfont(CellImage.GetStockObject(17));
									Color black = Color.Black;
									num2 = 14;
									for (;;)
									{
										Graphics graphics;
										int num5;
										double num4;
										int num6;
										double num7;
										double num8;
										double num9;
										switch (num2)
										{
										case 0:
											if (num3 <= this.Sheet.ExportCell.ColWidthList.Count - 1)
											{
												num2 = 24;
												continue;
											}
											goto IL_043B;
										case 1:
											goto IL_02B8;
										case 2:
											num2 = 0;
											continue;
										case 3:
											num4 = (double)this.Sheet.ExportCell.RowHeightList[num5.ToString()];
											num2 = 16;
											continue;
										case 4:
											goto IL_05CC;
										case 5:
											goto IL_0401;
										case 6:
											num6--;
											spr_u1DCA.ᜆ = (ushort)Math.Round((num7 + num8) * 1024.0 / num8);
											num2 = 8;
											continue;
										case 7:
											if (num7 < 0.0)
											{
												num2 = 19;
												continue;
											}
											goto IL_02B8;
										case 8:
											goto IL_0480;
										case 9:
											num5--;
											spr_u1DCA.ᜈ = (ushort)Math.Round((num9 + num4) * 256.0 / num4);
											num2 = 4;
											continue;
										case 10:
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												goto IL_057D;
											default:
												if (false)
												{
												}
												num2 = 15;
												continue;
											}
											break;
										case 11:
											if (num3 >= 0)
											{
												num2 = 2;
												continue;
											}
											goto IL_043B;
										case 12:
											goto IL_058E;
										case 13:
											goto IL_02EB;
										case 14:
											if (this.Sheet.ExportCell.FontList.Count == 0)
											{
												num2 = 17;
												continue;
											}
											this.Sheet.ExportCell.FontList[0].AssignTo(ref font, out black);
											num2 = 13;
											continue;
										case 15:
											if (num9 < 0.0)
											{
												num2 = 9;
												continue;
											}
											goto IL_05CC;
										case 16:
											goto IL_0233;
										case 17:
											font = spr\u2059.ᜀ();
											num2 = 22;
											continue;
										case 18:
											if (num7 < 0.0)
											{
												goto IL_057D;
											}
											goto IL_0480;
										case 19:
											num2 = 18;
											continue;
										case 20:
											if (this.Sheet.ExportCell.RowHeightList.Contains(num5.ToString()))
											{
												num2 = 3;
												continue;
											}
											goto IL_03A5;
										case 21:
											goto IL_0233;
										case 22:
											goto IL_02EB;
										case 23:
											try
											{
												Font font2;
												num8 = (double)((float)((int)this.Sheet.ExportCell.ColWidthList[num3]) * graphics.MeasureString(HyperlinksCollectionEditor.b("ᘥ", num), font2).Width);
												goto IL_0401;
											}
											finally
											{
												Font font2;
												font2.Dispose();
											}
											goto IL_03A5;
										case 24:
										{
											Font font2 = spr\u2059.ᜀ();
											num2 = 23;
											continue;
										}
										case 25:
											goto IL_0604;
										case 26:
											if (num9 < 0.0)
											{
												num2 = 10;
												continue;
											}
											goto IL_058E;
										}
										break;
										IL_0233:
										num5++;
										num9 -= num4;
										num2 = 26;
										continue;
										IL_02B8:
										num3 = num6 - (int)this.Sheet.StartDataCol;
										num2 = 11;
										continue;
										IL_02EB:
										int num10 = 0;
										int num11 = 0;
										CellPicture cellPicture;
										cellPicture.GetMeasurements(ref num11, ref num10);
										num9 = (double)num11;
										num7 = (double)num10;
										num9 = Math.Round(num9 * (double)(this.ᜆ / 100));
										num7 = Math.Round(num7 * (double)(this.ᜆ / 100));
										num6 = this.ᜂ;
										num8 = 0.0;
										num4 = 0.0;
										num2 = 1;
										continue;
										IL_03A5:
										num4 = this.Sheet.DefRowHeight * 20.0;
										num2 = 21;
										continue;
										IL_0401:
										num6++;
										num7 -= num8;
										num2 = 7;
										continue;
										IL_043B:
										num8 = (double)((float)(this.Sheet.DefColWidth - 1) * graphics.MeasureString(HyperlinksCollectionEditor.b("ᘥ", num), font).Width + 1f);
										num2 = 5;
										continue;
										IL_0480:
										spr_u1DCA.ᜁ = Math.Min((ushort)this.ᜂ, (ushort)num6);
										spr_u1DCA.ᜅ = Math.Max((ushort)this.ᜂ, (ushort)num6);
										num5 = this.ᜃ;
										num9 *= 15.0;
										num2 = 12;
										continue;
										IL_057D:
										num2 = 6;
										continue;
										IL_058E:
										num2 = 20;
										continue;
										IL_05CC:
										spr_u1DCA.ᜃ = Math.Min((ushort)this.ᜃ, (ushort)num5);
										spr_u1DCA.ᜇ = Math.Max((ushort)this.ᜃ, (ushort)num5);
										num2 = 25;
									}
								}
								IL_0604:
								return spr_u1DCA;
							}
							finally
							{
								Graphics graphics;
								graphics.Dispose();
							}
							goto IL_060D;
						}
						break;
						IL_060D:
						num3 = 0;
						if (true)
						{
						}
						num2 = 0;
					}
				}
				return spr_u1DCA;
				IL_0100:
				return spr_u1DCA;
			}
			}
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x0007D538 File Offset: 0x0007C538
		public void SaveToXmlFile(XMLFile File, string Section)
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

		// Token: 0x06000BE9 RID: 3049 RVA: 0x0007D574 File Offset: 0x0007C574
		public void LoadFromXmlFile(XMLFile File, string Section)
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

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000BEA RID: 3050 RVA: 0x0007D5B0 File Offset: 0x0007C5B0
		[Browsable(false)]
		public override ItemType ItemType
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
				return ItemType.Picture;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000BEB RID: 3051 RVA: 0x0007D5EC File Offset: 0x0007C5EC
		[Browsable(false)]
		public CellImages Images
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
				return base.Collection as CellImages;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000BEC RID: 3052 RVA: 0x0007D634 File Offset: 0x0007C634
		[Browsable(false)]
		public int PictureIndex
		{
			get
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_01AD:
					if (!(base.Collection.Holder is WorkSheet))
					{
						goto IL_00A4;
					}
					num = 15;
					break;
				default:
					if (false)
					{
					}
					goto IL_007E;
				}
				int num2;
				CellPictures cellPictures;
				WorkSheet workSheet;
				for (;;)
				{
					IL_0028:
					switch (num)
					{
					case 0:
						if (base.Collection is CellImages)
						{
							num = 9;
							continue;
						}
						return num2;
					case 1:
						if (base.Collection.Holder != null)
						{
							num = 19;
							continue;
						}
						return num2;
					case 2:
						cellPictures = (base.Collection.Holder as CellExport).Pictures;
						num = 4;
						continue;
					case 3:
						goto IL_019D;
					case 4:
						goto IL_0239;
					case 5:
						num2 = -1;
						num = 7;
						continue;
					case 6:
						num = 0;
						continue;
					case 7:
						goto IL_0131;
					case 8:
						num = 17;
						continue;
					case 9:
						num = 1;
						continue;
					case 10:
						if (workSheet.ExportCell != null)
						{
							num = 18;
							continue;
						}
						goto IL_00A4;
					case 11:
						if (base.Collection != null)
						{
							num = 6;
							continue;
						}
						return num2;
					case 12:
						goto IL_0213;
					case 13:
						goto IL_01AD;
					case 14:
						if (cellPictures != null)
						{
							num = 8;
							continue;
						}
						return num2;
					case 15:
						workSheet = base.Collection.Holder as WorkSheet;
						num = 10;
						continue;
					case 16:
						if (base.Collection.Holder is CellExport)
						{
							num = 2;
							continue;
						}
						num = 13;
						continue;
					case 17:
						if (true)
						{
						}
						if (!cellPictures.Find(this.ᜄ, ref num2))
						{
							num = 5;
							continue;
						}
						num2++;
						num = 3;
						continue;
					case 18:
						cellPictures = workSheet.ExportCell.Pictures;
						num = 12;
						continue;
					case 19:
						num = 16;
						continue;
					}
					goto IL_007E;
				}
				IL_0131:
				IL_019D:
				return num2;
				IL_0213:
				IL_0239:
				goto IL_00A4;
				IL_007E:
				num2 = -1;
				cellPictures = null;
				workSheet = null;
				num = 11;
				goto IL_0028;
				IL_00A4:
				num = 14;
				goto IL_0028;
			}
		}

		/// <summary>
		/// Defines the horizontal position of the image in the result Excel file.
		/// </summary>
		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000BED RID: 3053 RVA: 0x0007D880 File Offset: 0x0007C880
		// (set) Token: 0x06000BEE RID: 3054 RVA: 0x0007D8C4 File Offset: 0x0007C8C4
		[Description("Defines the horizontal position of the image in the result Excel file.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(0)]
		public int Column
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
				return this.ᜂ;
			}
			set
			{
				for (;;)
				{
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_003E;
						case 1:
							this.ᜂ = value;
							num = 0;
							continue;
						}
						if (value == this.ᜂ)
						{
							break;
						}
						num = 1;
					}
					IL_0040:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					break;
					IL_003E:
					goto IL_0040;
				}
				if (true)
				{
				}
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Defines the vertical position of the image in the result Excel file.
		/// </summary>
		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000BEF RID: 3055 RVA: 0x0007D940 File Offset: 0x0007C940
		// (set) Token: 0x06000BF0 RID: 3056 RVA: 0x0007D984 File Offset: 0x0007C984
		[DefaultValue(0)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Description("Defines the vertical position of the image in the result Excel file.")]
		public int Row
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
				return this.ᜃ;
			}
			set
			{
				for (;;)
				{
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							goto IL_0046;
						case 2:
							this.ᜃ = value;
							num = 1;
							continue;
						}
						if (true)
						{
						}
						if (value == this.ᜃ)
						{
							break;
						}
						num = 2;
					}
					IL_0048:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						goto IL_0068;
					}
					IL_0046:
					goto IL_0048;
				}
				IL_0068:
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Defines the name of the picture that the image uses.
		/// </summary>
		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000BF1 RID: 3057 RVA: 0x0007DA00 File Offset: 0x0007CA00
		// (set) Token: 0x06000BF2 RID: 3058 RVA: 0x0007DA44 File Offset: 0x0007CA44
		[Description("Defines the name of the picture that the image uses.")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Editor(typeof(PictureNameEditor), typeof(UITypeEditor))]
		public string PictureName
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
				return this.ᜄ;
			}
			set
			{
				for (;;)
				{
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							this.ᜄ = value;
							num = 2;
							continue;
						case 2:
							goto IL_004B;
						}
						if (true)
						{
						}
						if (!(value != this.ᜄ))
						{
							break;
						}
						num = 1;
					}
					IL_004D:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						goto IL_006D;
					}
					IL_004B:
					goto IL_004D;
				}
				IL_006D:
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Defines the title of the image that would be displayed in the result Excel file.
		/// </summary>
		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000BF3 RID: 3059 RVA: 0x0007DAC4 File Offset: 0x0007CAC4
		// (set) Token: 0x06000BF4 RID: 3060 RVA: 0x0007DB08 File Offset: 0x0007CB08
		[Description("Defines the title of the image that would be displayed in the result Excel file.")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public string Title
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
				for (;;)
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
							this.ᜅ = value;
							this.SetName(value);
							num = 1;
							continue;
						case 1:
							goto IL_0052;
						}
						if (!(value != this.ᜅ))
						{
							break;
						}
						num = 0;
					}
					IL_0054:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						goto IL_0074;
					}
					IL_0052:
					goto IL_0054;
				}
				IL_0074:
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Defines zooming ratio for the image in the result Excel file in percentage wise.
		/// </summary>
		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000BF5 RID: 3061 RVA: 0x0007DB90 File Offset: 0x0007CB90
		// (set) Token: 0x06000BF6 RID: 3062 RVA: 0x0007DBD4 File Offset: 0x0007CBD4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(100)]
		[Description("Defines zooming ratio for the image in the result Excel file in percentage wise.")]
		public int Zoom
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
				return this.ᜆ;
			}
			set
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
							goto IL_002D;
						default:
							if (false)
							{
							}
							this.ᜆ = value;
							num = 2;
							continue;
						}
						break;
					case 2:
						return;
					}
					goto IL_001C;
					IL_002D:
					num = 1;
					continue;
					IL_001C:
					if (true)
					{
					}
					if (value != this.ᜆ)
					{
						goto IL_002D;
					}
					break;
				}
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000BF7 RID: 3063 RVA: 0x0007DC50 File Offset: 0x0007CC50
		// (set) Token: 0x06000BF8 RID: 3064 RVA: 0x0007DC94 File Offset: 0x0007CC94
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public CellExport ExportCELLExport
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
				return this.ᜁ;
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
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_002D;
						default:
							if (false)
							{
							}
							this.ᜁ = value;
							num = 0;
							continue;
						}
						break;
					}
					goto IL_0024;
					IL_002D:
					num = 1;
					continue;
					IL_0024:
					if (value != this.ᜁ)
					{
						goto IL_002D;
					}
					break;
				}
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000BF9 RID: 3065 RVA: 0x0007DD10 File Offset: 0x0007CD10
		[Browsable(false)]
		public WorkSheet Sheet
		{
			get
			{
				int num = 9;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 6;
						continue;
					case 1:
						num = 13;
						continue;
					case 2:
						goto IL_0182;
					case 3:
						num = 7;
						continue;
					case 4:
						if (true)
						{
						}
						num = 11;
						continue;
					case 5:
						if (base.Collection.Holder is CellExport)
						{
							num = 1;
							continue;
						}
						goto IL_01CF;
					case 6:
						goto IL_010E;
					case 7:
						if (base.Collection.Holder is WorkSheet)
						{
							num = 10;
							continue;
						}
						num = 5;
						continue;
					case 8:
						num = 12;
						continue;
					case 10:
						goto IL_01CD;
					case 11:
						if (base.Collection.Holder != null)
						{
							num = 3;
							continue;
						}
						goto IL_01CF;
					case 12:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_010E;
						default:
							if (false)
							{
							}
							if ((base.Collection.Holder as CellExport).Sheets.Count == 1)
							{
								num = 2;
								continue;
							}
							goto IL_01CF;
						}
						break;
					case 13:
						if ((base.Collection.Holder as CellExport).Sheets != null)
						{
							num = 8;
							continue;
						}
						goto IL_01CF;
					}
					if (base.Collection != null)
					{
						num = 0;
						continue;
					}
					goto IL_01CF;
					IL_010E:
					if (!(base.Collection is CellImages))
					{
						goto IL_01CF;
					}
					num = 4;
				}
				IL_0182:
				return (base.Collection.Holder as CellExport).Sheets[0];
				IL_01CD:
				return base.Collection.Holder as WorkSheet;
				IL_01CF:
				return null;
			}
		}

		// Token: 0x0400091E RID: 2334
		private const int ᜀ = 17;

		// Token: 0x0400091F RID: 2335
		private CellExport ᜁ;

		// Token: 0x04000920 RID: 2336
		private float \u2460\u008C\u0096ª;

		// Token: 0x04000921 RID: 2337
		private int ᜂ;

		// Token: 0x04000922 RID: 2338
		private int ᜃ;

		// Token: 0x04000923 RID: 2339
		private string ᜄ = string.Empty;

		// Token: 0x04000924 RID: 2340
		private string ᜅ = string.Empty;

		// Token: 0x04000925 RID: 2341
		private int ᜆ = 100;
	}
}
