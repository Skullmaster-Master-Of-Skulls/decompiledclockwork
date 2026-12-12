using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using Spire.DataExport.CollectionEditors;
using Spire.DataExport.PropEditors;
using Spire.DataExport.Utils;

namespace Spire.DataExport.XLS
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x020001AE RID: 430
	public class CellFormat : CustomItem, ICloneable
	{
		// Token: 0x06000BFB RID: 3067 RVA: 0x0007DF3C File Offset: 0x0007CF3C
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
			return new CellFormat
			{
				Alignment = this.Alignment,
				Borders = this.Borders,
				FillStyle = this.FillStyle,
				Font = this.Font,
				WordWrap = this.WordWrap
			};
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x0007DFBC File Offset: 0x0007CFBC
		internal override void InitCollectionItem()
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

		// Token: 0x06000BFD RID: 3069 RVA: 0x0007DFF8 File Offset: 0x0007CFF8
		public bool IsDefault()
		{
			int num = 9;
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 6;
					continue;
				case 1:
					num2 = 33;
					continue;
				case 2:
					num2 = 11;
					continue;
				case 3:
					if (this.ᜂ.Background == CellColor.White)
					{
						num2 = 26;
						continue;
					}
					return false;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0327;
					default:
						if (false)
						{
						}
						num2 = 29;
						continue;
					}
					break;
				case 5:
					num2 = 35;
					continue;
				case 6:
					if (this.ᜃ.Horizontal == HorizontalAlignment.General)
					{
						num2 = 38;
						continue;
					}
					return false;
				case 8:
					num2 = 23;
					continue;
				case 9:
					if (true)
					{
					}
					if (this.ᜂ.Pattern == Pattern.None)
					{
						num2 = 24;
						continue;
					}
					return false;
				case 10:
					if (this.ᜁ.Bottom.Style == CellBorderStyle.None)
					{
						num2 = 19;
						continue;
					}
					return false;
				case 11:
					if (this.ᜀ.Charset == 1)
					{
						num2 = 25;
						continue;
					}
					return false;
				case 12:
					if (this.ᜁ.Left.Style == CellBorderStyle.None)
					{
						num2 = 4;
						continue;
					}
					return false;
				case 13:
					num2 = 36;
					continue;
				case 14:
					if (this.ᜃ.Vertical == VerticalAlignment.Bottom)
					{
						num2 = 30;
						continue;
					}
					return false;
				case 15:
					num2 = 12;
					continue;
				case 16:
					if (string.Compare(this.ᜀ.Name, HyperlinksCollectionEditor.b("搤唦䀨䨪䄬", num), true) == 0)
					{
						num2 = 15;
						continue;
					}
					return false;
				case 17:
					if (this.ᜂ.Foreground == CellColor.Black)
					{
						num2 = 0;
						continue;
					}
					return false;
				case 18:
					num2 = 37;
					continue;
				case 19:
					num2 = 28;
					continue;
				case 20:
					num2 = 39;
					continue;
				case 21:
					num2 = 3;
					continue;
				case 22:
					num2 = 27;
					continue;
				case 23:
					if (this.ᜁ.DiagUp.Style == CellBorderStyle.None)
					{
						num2 = 21;
						continue;
					}
					return false;
				case 24:
					num2 = 17;
					continue;
				case 25:
					num2 = 16;
					continue;
				case 26:
					num2 = 9;
					continue;
				case 27:
					if (this.ᜁ.Top.Style == CellBorderStyle.None)
					{
						num2 = 32;
						continue;
					}
					return false;
				case 28:
					if (this.ᜁ.DiagDown.Style == CellBorderStyle.None)
					{
						num2 = 8;
						continue;
					}
					return false;
				case 29:
					if (this.ᜁ.Right.Style == CellBorderStyle.None)
					{
						num2 = 22;
						continue;
					}
					return false;
				case 30:
					goto IL_0220;
				case 31:
					num2 = 34;
					continue;
				case 32:
					num2 = 10;
					continue;
				case 33:
					goto IL_0327;
				case 34:
					if (!this.ᜀ.Strikeout)
					{
						num2 = 18;
						continue;
					}
					return false;
				case 35:
					if (!this.ᜀ.Italic)
					{
						num2 = 31;
						continue;
					}
					return false;
				case 36:
					if (this.ᜀ.Script == XlsFontScript.None)
					{
						num2 = 1;
						continue;
					}
					return false;
				case 37:
					if (this.ᜀ.Color == CellColor.Black)
					{
						num2 = 13;
						continue;
					}
					return false;
				case 38:
					num2 = 14;
					continue;
				case 39:
					if (!this.ᜀ.Bold)
					{
						num2 = 5;
						continue;
					}
					return false;
				}
				if (this.ᜀ.Size == 10f)
				{
					num2 = 20;
					continue;
				}
				return false;
				IL_0327:
				if (this.ᜀ.Underline != XlsFontUnderline.None)
				{
					return false;
				}
				num2 = 2;
			}
			IL_0220:
			return !this.ᜄ;
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x0007E480 File Offset: 0x0007D480
		internal void ᜀ(spr\u17ED A_0)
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
			this.ᜀ = A_0.ᜅ();
			this.ᜁ = A_0.ᜃ();
			this.ᜂ = A_0.ᜄ();
			this.ᜄ = A_0.ᜁ();
			this.ᜆ = A_0.ᜆ();
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x0007E4F8 File Offset: 0x0007D4F8
		public bool IsEqual(CellFormat Format)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					num = 10;
					continue;
				case 2:
					num = 11;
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
						if (this.ᜀ.IsEqual(Format.Font))
						{
							num = 5;
							continue;
						}
						return false;
					}
					break;
				case 4:
					return false;
				case 5:
					num = 7;
					continue;
				case 6:
					goto IL_0137;
				case 7:
					if (this.ᜁ.IsEqual(Format.Borders))
					{
						num = 1;
						continue;
					}
					return false;
				case 8:
					num = 9;
					continue;
				case 9:
					if (this.ᜄ == Format.WordWrap)
					{
						num = 6;
						continue;
					}
					return false;
				case 10:
					if (this.ᜂ.IsEqual(Format.FillStyle))
					{
						num = 2;
						continue;
					}
					return false;
				case 11:
					if (this.ᜃ.IsEqual(Format.Alignment))
					{
						num = 8;
						continue;
					}
					return false;
				}
				IL_0040:
				if (Format == null)
				{
					num = 4;
					continue;
				}
				num = 3;
				continue;
				goto IL_0040;
			}
			return false;
			IL_0137:
			if (true)
			{
			}
			return this.ᜆ == Format.Rotation;
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x0007E670 File Offset: 0x0007D670
		public virtual void SetDefault()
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
			this.ᜀ.SetDefault();
			this.ᜁ.SetDefault();
			this.ᜂ.SetDefault();
			this.ᜃ.SetDefault();
			this.ᜄ = false;
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x0007E6E0 File Offset: 0x0007D6E0
		public void SaveToXmlFile(XMLFile File, string Section)
		{
			int num = 16;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			File.WriteValue(Section, HyperlinksCollectionEditor.b("樫䄭帯䘱欳砵夷圹夻", num), this.Font.Name);
			File.WriteValue(Section, HyperlinksCollectionEditor.b("樫䄭帯䘱欳攵儷䀹夻", num), this.Font.Size.ToString());
			File.WriteValue(Section, HyperlinksCollectionEditor.b("樫䄭帯䘱欳电圷嘹医䰽", num), sprᮌ.ᜀ(this.Font.Color));
			File.WriteValue(Section, HyperlinksCollectionEditor.b("樫䄭帯䘱欳琵圷嘹堻", num), this.Font.Bold.ToString());
			File.WriteValue(Section, HyperlinksCollectionEditor.b("樫䄭帯䘱欳缵䰷嬹倻圽⌿", num), this.Font.Italic.ToString());
			File.WriteValue(Section, HyperlinksCollectionEditor.b("樫䄭帯䘱欳攵䰷䠹唻唽┿\u0d41ㅃ㉅", num), this.Font.Strikeout.ToString());
			File.WriteValue(Section, HyperlinksCollectionEditor.b("樫䄭帯䘱欳挵嘷帹夻䰽ⰿ⭁⩃⍅", num), ((int)this.Font.Underline).ToString());
			File.WriteValue(Section, HyperlinksCollectionEditor.b("搫䄭䈯猱堳張強吹儻嬽⸿㙁", num), ((int)this.Alignment.Horizontal).ToString());
			File.WriteValue(Section, HyperlinksCollectionEditor.b("稫䬭䈯䘱申娵儷崹刻匽┿ⱁぃ", num), ((int)this.Alignment.Vertical).ToString());
			File.WriteValue(Section, HyperlinksCollectionEditor.b("渫䄭䈯嘱儳䐵朷渹医丽", num), ((int)this.Borders.Top.Style).ToString());
			File.WriteValue(Section, HyperlinksCollectionEditor.b("渫䄭䈯嘱儳䐵朷瘹夻堽㐿", num), ((int)this.Borders.Left.Style).ToString());
			File.WriteValue(Section, HyperlinksCollectionEditor.b("渫䄭䈯嘱儳䐵朷根唻夽⠿㙁", num), ((int)this.Borders.Right.Style).ToString());
			File.WriteValue(Section, HyperlinksCollectionEditor.b("渫䄭䈯嘱儳䐵朷砹医䨽㐿ⵁ⥃", num), ((int)this.Borders.Bottom.Style).ToString());
			File.WriteValue(Section, HyperlinksCollectionEditor.b("樫䜭尯帱搳圵䰷丹夻䰽⸿", num), ((int)this.FillStyle.Pattern).ToString());
			File.WriteValue(Section, HyperlinksCollectionEditor.b("渫䄭䈯嘱儳䐵朷渹医丽\u033fⵁ⡃⥅㩇", num), sprᮌ.ᜀ(this.Borders.Top.Color));
			File.WriteValue(Section, HyperlinksCollectionEditor.b("渫䄭䈯嘱儳䐵朷瘹夻堽㐿Ł⭃⩅❇㡉", num), sprᮌ.ᜀ(this.Borders.Left.Color));
			File.WriteValue(Section, HyperlinksCollectionEditor.b("渫䄭䈯嘱儳䐵朷根唻夽⠿㙁\u0743⥅⑇╉㹋", num), sprᮌ.ᜀ(this.Borders.Right.Color));
			File.WriteValue(Section, HyperlinksCollectionEditor.b("渫䄭䈯嘱儳䐵朷砹医䨽㐿ⵁ⥃Յ❇♉⍋㱍", num), sprᮌ.ᜀ(this.Borders.Bottom.Color));
			File.WriteValue(Section, HyperlinksCollectionEditor.b("樫䜭尯帱瘳圵嬷儹嬻䰽⼿㝁⩃≅", num), sprᮌ.ᜀ(this.FillStyle.Background));
			File.WriteValue(Section, HyperlinksCollectionEditor.b("樫䜭尯帱爳夵䨷弹嬻䰽⼿㝁⩃≅", num), sprᮌ.ᜀ(this.FillStyle.Foreground));
			File.SaveToFile();
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x0007EA60 File Offset: 0x0007DA60
		public void LoadFromXmlFile(XMLFile File, string Section)
		{
			int num = 7;
			switch (0)
			{
			default:
				for (;;)
				{
					this.ᜀ.Name = File.ReadValue(Section, HyperlinksCollectionEditor.b("攢䨤䤦崨琪挬丮尰嘲", num), HyperlinksCollectionEditor.b("戢圤並䠨䜪", num));
					this.ᜀ.Size = Convert.ToSingle(File.ReadValue(Section, HyperlinksCollectionEditor.b("攢䨤䤦崨琪縬䘮䬰嘲", num), 10.ToString()));
					this.ᜀ.Color = sprᮌ.ᜄ(File.ReadValue(Section, HyperlinksCollectionEditor.b("攢䨤䤦崨琪測䀮崰尲䜴", num), sprᮌ.ᜀ(CellColor.Black)));
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (Convert.ToBoolean(File.ReadValue(Section, HyperlinksCollectionEditor.b("攢䨤䤦崨琪漬䀮崰圲", num), false.ToString())))
							{
								num2 = 11;
								continue;
							}
							this.ᜀ.Bold = false;
							num2 = 4;
							continue;
						case 1:
							if (Convert.ToBoolean(File.ReadValue(Section, HyperlinksCollectionEditor.b("攢䨤䤦崨琪縬嬮䌰娲帴制瘸为䤼", num), false.ToString())))
							{
								num2 = 6;
								continue;
							}
							this.ᜀ.Strikeout = false;
							num2 = 7;
							continue;
						case 2:
							if (true)
							{
							}
							goto IL_022F;
						case 3:
							if (Convert.ToBoolean(File.ReadValue(Section, HyperlinksCollectionEditor.b("攢䨤䤦崨琪搬嬮倰弲尴吶", num), false.ToString())))
							{
								num2 = 9;
								continue;
							}
							this.ᜀ.Italic = false;
							num2 = 10;
							continue;
						case 4:
							goto IL_022F;
						case 5:
							goto IL_011A;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0210;
							default:
								if (false)
								{
								}
								this.ᜀ.Strikeout = true;
								num2 = 8;
								continue;
							}
							break;
						case 7:
							goto IL_01B5;
						case 8:
							goto IL_0210;
						case 9:
							this.ᜀ.Italic = true;
							num2 = 5;
							continue;
						case 10:
							goto IL_011A;
						case 11:
							this.ᜀ.Bold = true;
							num2 = 2;
							continue;
						}
						break;
						IL_011A:
						num2 = 1;
						continue;
						IL_022F:
						num2 = 3;
					}
				}
				IL_01B5:
				IL_0210:
				this.ᜀ.Underline = (XlsFontUnderline)Convert.ToInt32(File.ReadValue(Section, HyperlinksCollectionEditor.b("攢䨤䤦崨琪砬䄮唰嘲䜴嬶倸唺堼", num), 0.ToString()));
				this.ᜃ.Horizontal = (HorizontalAlignment)Convert.ToInt32(File.ReadValue(Section, HyperlinksCollectionEditor.b("欢䨤唦栨䜪䐬䠮弰帲倴夶䴸", num), 0.ToString()));
				this.ᜃ.Vertical = (VerticalAlignment)Convert.ToInt32(File.ReadValue(Section, HyperlinksCollectionEditor.b("產䀤唦崨横䄬䘮嘰崲場制圸伺", num), 2.ToString()));
				this.ᜁ.Top.Style = (CellBorderStyle)Convert.ToInt32(File.ReadValue(Section, HyperlinksCollectionEditor.b("愢䨤唦䴨个弬瀮攰尲䔴", num), 0.ToString()));
				this.ᜁ.Left.Style = (CellBorderStyle)Convert.ToInt32(File.ReadValue(Section, HyperlinksCollectionEditor.b("愢䨤唦䴨个弬瀮細嘲匴䌶", num), 0.ToString()));
				this.ᜁ.Right.Style = (CellBorderStyle)Convert.ToInt32(File.ReadValue(Section, HyperlinksCollectionEditor.b("愢䨤唦䴨个弬瀮挰娲刴弶䴸", num), 0.ToString()));
				this.ᜁ.Bottom.Style = (CellBorderStyle)Convert.ToInt32(File.ReadValue(Section, HyperlinksCollectionEditor.b("愢䨤唦䴨个弬瀮猰尲䄴䌶嘸嘺", num), 0.ToString()));
				this.ᜂ.Pattern = (Pattern)Convert.ToInt32(File.ReadValue(Section, HyperlinksCollectionEditor.b("攢䰤䬦䔨笪䰬嬮䔰嘲䜴夶", num), 0.ToString()));
				this.ᜁ.Top.Color = sprᮌ.ᜄ(File.ReadValue(Section, HyperlinksCollectionEditor.b("愢䨤唦䴨个弬瀮攰尲䔴琶嘸场刼䴾", num), sprᮌ.ᜀ(CellColor.Black)));
				this.ᜁ.Left.Color = sprᮌ.ᜄ(File.ReadValue(Section, HyperlinksCollectionEditor.b("愢䨤唦䴨个弬瀮細嘲匴䌶稸吺儼倾㍀", num), sprᮌ.ᜀ(CellColor.Black)));
				this.ᜁ.Right.Color = sprᮌ.ᜄ(File.ReadValue(Section, HyperlinksCollectionEditor.b("愢䨤唦䴨个弬瀮挰娲刴弶䴸砺刼匾⹀ㅂ", num), sprᮌ.ᜀ(CellColor.Black)));
				this.ᜁ.Bottom.Color = sprᮌ.ᜄ(File.ReadValue(Section, HyperlinksCollectionEditor.b("愢䨤唦䴨个弬瀮猰尲䄴䌶嘸嘺縼倾ⵀⱂ㝄", num), sprᮌ.ᜀ(CellColor.Black)));
				this.ᜂ.Background = sprᮌ.ᜄ(File.ReadValue(Section, HyperlinksCollectionEditor.b("攢䰤䬦䔨椪䰬䰮娰吲䜴堶䰸唺夼", num), sprᮌ.ᜀ(CellColor.White)));
				this.ᜂ.Foreground = sprᮌ.ᜄ(File.ReadValue(Section, HyperlinksCollectionEditor.b("攢䰤䬦䔨洪䈬崮吰吲䜴堶䰸唺夼", num), sprᮌ.ᜀ(CellColor.Black)));
				return;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000C03 RID: 3075 RVA: 0x0007EF84 File Offset: 0x0007DF84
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
				return ItemType.ItemFormat;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000C04 RID: 3076 RVA: 0x0007EFC0 File Offset: 0x0007DFC0
		// (set) Token: 0x06000C05 RID: 3077 RVA: 0x0007F004 File Offset: 0x0007E004
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public CellFont Font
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
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (value != this.ᜀ)
						{
							num = 4;
							continue;
						}
						goto IL_0079;
					case 1:
						goto IL_0079;
					case 2:
						num = 0;
						continue;
					case 3:
						if (true)
						{
						}
						break;
					case 4:
						this.ᜀ.Assign(value, Color.Black);
						num = 1;
						continue;
					}
					IL_002C:
					if (value != null)
					{
						num = 2;
						continue;
					}
					IL_0079:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002C;
					default:
						goto IL_008F;
					}
				}
				IL_008F:
				if (false)
				{
				}
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000C06 RID: 3078 RVA: 0x0007F0A8 File Offset: 0x0007E0A8
		// (set) Token: 0x06000C07 RID: 3079 RVA: 0x0007F0EC File Offset: 0x0007E0EC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public Borders Borders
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
				return this.ᜁ;
			}
			set
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜁ = value;
						num = 3;
						continue;
					case 1:
						if (value != this.ᜁ)
						{
							num = 0;
							continue;
						}
						goto IL_006F;
					case 2:
						num = 1;
						continue;
					case 3:
						goto IL_006F;
					}
					IL_0024:
					if (value != null)
					{
						if (true)
						{
						}
						num = 2;
						continue;
					}
					IL_006F:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0024;
					default:
						goto IL_0085;
					}
				}
				IL_0085:
				if (false)
				{
				}
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000C08 RID: 3080 RVA: 0x0007F184 File Offset: 0x0007E184
		// (set) Token: 0x06000C09 RID: 3081 RVA: 0x0007F1C8 File Offset: 0x0007E1C8
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public FillType FillStyle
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
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							num = 4;
							continue;
						}
						break;
					case 3:
						this.ᜂ = value;
						if (true)
						{
						}
						num = 0;
						continue;
					case 4:
						if (value != this.ᜂ)
						{
							num = 3;
							continue;
						}
						return;
					}
					if (value == null)
					{
						break;
					}
					num = 2;
				}
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000C0A RID: 3082 RVA: 0x0007F260 File Offset: 0x0007E260
		// (set) Token: 0x06000C0B RID: 3083 RVA: 0x0007F2A4 File Offset: 0x0007E2A4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public TextAlignment Alignment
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
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 2:
						this.ᜃ = value;
						num = 0;
						continue;
					case 3:
						if (true)
						{
						}
						if (value != this.ᜃ)
						{
							num = 2;
							continue;
						}
						return;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							num = 3;
							continue;
						}
						break;
					}
					if (value == null)
					{
						break;
					}
					num = 4;
				}
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000C0C RID: 3084 RVA: 0x0007F33C File Offset: 0x0007E33C
		// (set) Token: 0x06000C0D RID: 3085 RVA: 0x0007F380 File Offset: 0x0007E380
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(false)]
		public bool WordWrap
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
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0064;
					case 1:
						this.ᜄ = value;
						num = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0066;
					default:
						if (false)
						{
						}
						if (value == this.ᜄ)
						{
							goto IL_0066;
						}
						num = 1;
						break;
					}
				}
				IL_0064:
				IL_0066:
				if (true)
				{
				}
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000C0E RID: 3086 RVA: 0x0007F3FC File Offset: 0x0007E3FC
		// (set) Token: 0x06000C0F RID: 3087 RVA: 0x0007F440 File Offset: 0x0007E440
		[DefaultValue(0)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public byte Rotation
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
						return;
					case 2:
						this.ᜆ = value;
						num = 1;
						continue;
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
						if (value == this.ᜆ)
						{
							return;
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

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000C10 RID: 3088 RVA: 0x0007F4BC File Offset: 0x0007E4BC
		// (set) Token: 0x06000C11 RID: 3089 RVA: 0x0007F500 File Offset: 0x0007E500
		[Editor(typeof(ColumnNameEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public string FieldName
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
				return this.ᜅ;
			}
			set
			{
				if (true)
				{
				}
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						return;
					case 2:
						this.ᜅ = value;
						this.SetName(value);
						num = 1;
						continue;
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
						if (!(value != this.ᜅ))
						{
							return;
						}
						num = 2;
						break;
					}
				}
			}
		}

		// Token: 0x04000926 RID: 2342
		private byte \u25D9\u0093ª\u0084;

		// Token: 0x04000927 RID: 2343
		private string \u25D9\u0084\u00B0\u007F;

		// Token: 0x04000928 RID: 2344
		private CellFont ᜀ = new CellFont();

		// Token: 0x04000929 RID: 2345
		private Borders ᜁ = new Borders();

		// Token: 0x0400092A RID: 2346
		private bool \u25D9\u0099\u008B\u0092;

		// Token: 0x0400092B RID: 2347
		private byte \u2460\u009F\u008D\u00A8;

		// Token: 0x0400092C RID: 2348
		private FillType ᜂ = new FillType();

		// Token: 0x0400092D RID: 2349
		private int[] \u25D9\u0083\u0089\u00A8;

		// Token: 0x0400092E RID: 2350
		private TextAlignment ᜃ = new TextAlignment();

		// Token: 0x0400092F RID: 2351
		private bool ᜄ;

		// Token: 0x04000930 RID: 2352
		private string ᜅ = string.Empty;

		// Token: 0x04000931 RID: 2353
		private byte ᜆ;
	}
}
