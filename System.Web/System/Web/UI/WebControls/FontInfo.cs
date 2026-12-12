using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	/// <summary>Encapsulates the font properties of text. This class cannot be inherited.</summary>
	// Token: 0x020003F7 RID: 1015
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public sealed class FontInfo
	{
		// Token: 0x060030E0 RID: 12512 RVA: 0x0009EFA2 File Offset: 0x0009D1A2
		internal FontInfo(Style owner)
		{
			this.owner = owner;
		}

		/// <summary>Gets or sets a value that indicates whether the font is bold.</summary>
		/// <returns>
		///     <see langword="true" /> if the font is bold; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x17000E17 RID: 3607
		// (get) Token: 0x060030E1 RID: 12513 RVA: 0x0009EFB1 File Offset: 0x0009D1B1
		// (set) Token: 0x060030E2 RID: 12514 RVA: 0x0009EFE1 File Offset: 0x0009D1E1
		[WebCategory("Appearance")]
		[DefaultValue(false)]
		[WebSysDescription("FontInfo_Bold")]
		[NotifyParentProperty(true)]
		public bool Bold
		{
			get
			{
				return this.owner.IsSet(2048) && (bool)this.owner.ViewState["Font_Bold"];
			}
			set
			{
				this.owner.ViewState["Font_Bold"] = value;
				this.owner.SetBit(2048);
			}
		}

		/// <summary>Gets or sets a value that indicates whether the font is italic.</summary>
		/// <returns>
		///     <see langword="true" /> if the font is italic; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x17000E18 RID: 3608
		// (get) Token: 0x060030E3 RID: 12515 RVA: 0x0009F00E File Offset: 0x0009D20E
		// (set) Token: 0x060030E4 RID: 12516 RVA: 0x0009F03E File Offset: 0x0009D23E
		[WebCategory("Appearance")]
		[DefaultValue(false)]
		[WebSysDescription("FontInfo_Italic")]
		[NotifyParentProperty(true)]
		public bool Italic
		{
			get
			{
				return this.owner.IsSet(4096) && (bool)this.owner.ViewState["Font_Italic"];
			}
			set
			{
				this.owner.ViewState["Font_Italic"] = value;
				this.owner.SetBit(4096);
			}
		}

		/// <summary>Gets or sets the primary font name.</summary>
		/// <returns>The primary font name. The default value is <see cref="F:System.String.Empty" />, which indicates that this property is not set.</returns>
		/// <exception cref="T:System.ArgumentNullException">The specified font name is null. </exception>
		// Token: 0x17000E19 RID: 3609
		// (get) Token: 0x060030E5 RID: 12517 RVA: 0x0009F06C File Offset: 0x0009D26C
		// (set) Token: 0x060030E6 RID: 12518 RVA: 0x0009F08D File Offset: 0x0009D28D
		[Editor("System.Drawing.Design.FontNameEditor, System.Drawing.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[TypeConverter(typeof(FontConverter.FontNameConverter))]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("FontInfo_Name")]
		[NotifyParentProperty(true)]
		[RefreshProperties(RefreshProperties.Repaint)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Name
		{
			get
			{
				string[] names = this.Names;
				if (names.Length != 0)
				{
					return names[0];
				}
				return string.Empty;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.Length == 0)
				{
					this.Names = null;
					return;
				}
				this.Names = new string[] { value };
			}
		}

		/// <summary>Gets or sets an ordered array of font names.</summary>
		/// <returns>An ordered array of font names.</returns>
		// Token: 0x17000E1A RID: 3610
		// (get) Token: 0x060030E7 RID: 12519 RVA: 0x0009F0C0 File Offset: 0x0009D2C0
		// (set) Token: 0x060030E8 RID: 12520 RVA: 0x0009F105 File Offset: 0x0009D305
		[TypeConverter(typeof(FontNamesConverter))]
		[WebCategory("Appearance")]
		[Editor("System.Windows.Forms.Design.StringArrayEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[WebSysDescription("FontInfo_Names")]
		[RefreshProperties(RefreshProperties.Repaint)]
		[NotifyParentProperty(true)]
		public string[] Names
		{
			get
			{
				if (this.owner.IsSet(512))
				{
					string[] array = (string[])this.owner.ViewState["Font_Names"];
					if (array != null)
					{
						return array;
					}
				}
				return new string[0];
			}
			set
			{
				this.owner.ViewState["Font_Names"] = value;
				this.owner.SetBit(512);
			}
		}

		/// <summary>Gets or sets a value that indicates whether the font is overlined.</summary>
		/// <returns>
		///     <see langword="true" /> if the font is overlined; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x17000E1B RID: 3611
		// (get) Token: 0x060030E9 RID: 12521 RVA: 0x0009F12D File Offset: 0x0009D32D
		// (set) Token: 0x060030EA RID: 12522 RVA: 0x0009F15D File Offset: 0x0009D35D
		[WebCategory("Appearance")]
		[DefaultValue(false)]
		[WebSysDescription("FontInfo_Overline")]
		[NotifyParentProperty(true)]
		public bool Overline
		{
			get
			{
				return this.owner.IsSet(16384) && (bool)this.owner.ViewState["Font_Overline"];
			}
			set
			{
				this.owner.ViewState["Font_Overline"] = value;
				this.owner.SetBit(16384);
			}
		}

		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x060030EB RID: 12523 RVA: 0x0009F18A File Offset: 0x0009D38A
		internal Style Owner
		{
			get
			{
				return this.owner;
			}
		}

		/// <summary>Gets or sets the font size.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.FontUnit" /> that represents the font size.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified font size is negative. </exception>
		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x060030EC RID: 12524 RVA: 0x0009F192 File Offset: 0x0009D392
		// (set) Token: 0x060030ED RID: 12525 RVA: 0x0009F1C8 File Offset: 0x0009D3C8
		[WebCategory("Appearance")]
		[DefaultValue(typeof(FontUnit), "")]
		[WebSysDescription("FontInfo_Size")]
		[NotifyParentProperty(true)]
		[RefreshProperties(RefreshProperties.Repaint)]
		public FontUnit Size
		{
			get
			{
				if (this.owner.IsSet(1024))
				{
					return (FontUnit)this.owner.ViewState["Font_Size"];
				}
				return FontUnit.Empty;
			}
			set
			{
				if (value.Type == FontSize.AsUnit && value.Unit.Value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.owner.ViewState["Font_Size"] = value;
				this.owner.SetBit(1024);
			}
		}

		/// <summary>Gets or sets a value that indicates whether the font is strikethrough.</summary>
		/// <returns>
		///     <see langword="true" /> if the font is struck through; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x17000E1E RID: 3614
		// (get) Token: 0x060030EE RID: 12526 RVA: 0x0009F22F File Offset: 0x0009D42F
		// (set) Token: 0x060030EF RID: 12527 RVA: 0x0009F25F File Offset: 0x0009D45F
		[WebCategory("Appearance")]
		[DefaultValue(false)]
		[WebSysDescription("FontInfo_Strikeout")]
		[NotifyParentProperty(true)]
		public bool Strikeout
		{
			get
			{
				return this.owner.IsSet(32768) && (bool)this.owner.ViewState["Font_Strikeout"];
			}
			set
			{
				this.owner.ViewState["Font_Strikeout"] = value;
				this.owner.SetBit(32768);
			}
		}

		/// <summary>Gets or sets a value that indicates whether the font is underlined.</summary>
		/// <returns>
		///     <see langword="true" /> if the font is underlined; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x17000E1F RID: 3615
		// (get) Token: 0x060030F0 RID: 12528 RVA: 0x0009F28C File Offset: 0x0009D48C
		// (set) Token: 0x060030F1 RID: 12529 RVA: 0x0009F2BC File Offset: 0x0009D4BC
		[WebCategory("Appearance")]
		[DefaultValue(false)]
		[WebSysDescription("FontInfo_Underline")]
		[NotifyParentProperty(true)]
		public bool Underline
		{
			get
			{
				return this.owner.IsSet(8192) && (bool)this.owner.ViewState["Font_Underline"];
			}
			set
			{
				this.owner.ViewState["Font_Underline"] = value;
				this.owner.SetBit(8192);
			}
		}

		/// <summary>Resets all <see cref="T:System.Web.UI.WebControls.FontInfo" /> properties to the unset state and clears the view state.</summary>
		// Token: 0x060030F2 RID: 12530 RVA: 0x0009F2EC File Offset: 0x0009D4EC
		public void ClearDefaults()
		{
			if (this.Names.Length == 0)
			{
				this.owner.ViewState.Remove("Font_Names");
				this.owner.ClearBit(512);
			}
			if (this.Size == FontUnit.Empty)
			{
				this.owner.ViewState.Remove("Font_Size");
				this.owner.ClearBit(1024);
			}
			if (!this.Bold)
			{
				this.ResetBold();
			}
			if (!this.Italic)
			{
				this.ResetItalic();
			}
			if (!this.Underline)
			{
				this.ResetUnderline();
			}
			if (!this.Overline)
			{
				this.ResetOverline();
			}
			if (!this.Strikeout)
			{
				this.ResetStrikeout();
			}
		}

		/// <summary>Duplicates the font properties of the specified <see cref="T:System.Web.UI.WebControls.FontInfo" /> into the instance of the <see cref="T:System.Web.UI.WebControls.FontInfo" /> class that this method is called from.</summary>
		/// <param name="f">A <see cref="T:System.Web.UI.WebControls.FontInfo" /> that contains the font properties to duplicate. </param>
		// Token: 0x060030F3 RID: 12531 RVA: 0x0009F3A4 File Offset: 0x0009D5A4
		public void CopyFrom(FontInfo f)
		{
			if (f != null)
			{
				Style style = f.Owner;
				if (style.RegisteredCssClass.Length != 0)
				{
					if (style.IsSet(512))
					{
						this.ResetNames();
					}
					if (style.IsSet(1024) && f.Size != FontUnit.Empty)
					{
						this.ResetFontSize();
					}
					if (style.IsSet(2048))
					{
						this.ResetBold();
					}
					if (style.IsSet(4096))
					{
						this.ResetItalic();
					}
					if (style.IsSet(16384))
					{
						this.ResetOverline();
					}
					if (style.IsSet(32768))
					{
						this.ResetStrikeout();
					}
					if (style.IsSet(8192))
					{
						this.ResetUnderline();
						return;
					}
				}
				else
				{
					if (style.IsSet(512))
					{
						this.Names = f.Names;
					}
					if (style.IsSet(1024) && f.Size != FontUnit.Empty)
					{
						this.Size = f.Size;
					}
					if (style.IsSet(2048))
					{
						this.Bold = f.Bold;
					}
					if (style.IsSet(4096))
					{
						this.Italic = f.Italic;
					}
					if (style.IsSet(16384))
					{
						this.Overline = f.Overline;
					}
					if (style.IsSet(32768))
					{
						this.Strikeout = f.Strikeout;
					}
					if (style.IsSet(8192))
					{
						this.Underline = f.Underline;
					}
				}
			}
		}

		/// <summary>Combines the font properties of the specified <see cref="T:System.Web.UI.WebControls.FontInfo" /> with the instance of the <see cref="T:System.Web.UI.WebControls.FontInfo" /> class that this method is called from.</summary>
		/// <param name="f">A <see cref="T:System.Web.UI.WebControls.FontInfo" /> that contains the font properties to combine. </param>
		// Token: 0x060030F4 RID: 12532 RVA: 0x0009F52C File Offset: 0x0009D72C
		public void MergeWith(FontInfo f)
		{
			if (f != null)
			{
				Style style = f.Owner;
				if (style.RegisteredCssClass.Length == 0)
				{
					if (style.IsSet(512) && !this.owner.IsSet(512))
					{
						this.Names = f.Names;
					}
					if (style.IsSet(1024) && (!this.owner.IsSet(1024) || this.Size == FontUnit.Empty))
					{
						this.Size = f.Size;
					}
					if (style.IsSet(2048) && !this.owner.IsSet(2048))
					{
						this.Bold = f.Bold;
					}
					if (style.IsSet(4096) && !this.owner.IsSet(4096))
					{
						this.Italic = f.Italic;
					}
					if (style.IsSet(16384) && !this.owner.IsSet(16384))
					{
						this.Overline = f.Overline;
					}
					if (style.IsSet(32768) && !this.owner.IsSet(32768))
					{
						this.Strikeout = f.Strikeout;
					}
					if (style.IsSet(8192) && !this.owner.IsSet(8192))
					{
						this.Underline = f.Underline;
					}
				}
			}
		}

		// Token: 0x060030F5 RID: 12533 RVA: 0x0009F698 File Offset: 0x0009D898
		internal void Reset()
		{
			if (this.owner.IsSet(512))
			{
				this.ResetNames();
			}
			if (this.owner.IsSet(1024))
			{
				this.ResetFontSize();
			}
			if (this.owner.IsSet(2048))
			{
				this.ResetBold();
			}
			if (this.owner.IsSet(4096))
			{
				this.ResetItalic();
			}
			if (this.owner.IsSet(8192))
			{
				this.ResetUnderline();
			}
			if (this.owner.IsSet(16384))
			{
				this.ResetOverline();
			}
			if (this.owner.IsSet(32768))
			{
				this.ResetStrikeout();
			}
		}

		// Token: 0x060030F6 RID: 12534 RVA: 0x0009F74D File Offset: 0x0009D94D
		private void ResetBold()
		{
			this.owner.ViewState.Remove("Font_Bold");
			this.owner.ClearBit(2048);
		}

		// Token: 0x060030F7 RID: 12535 RVA: 0x0009F774 File Offset: 0x0009D974
		private void ResetNames()
		{
			this.owner.ViewState.Remove("Font_Names");
			this.owner.ClearBit(512);
		}

		// Token: 0x060030F8 RID: 12536 RVA: 0x0009F79B File Offset: 0x0009D99B
		private void ResetFontSize()
		{
			this.owner.ViewState.Remove("Font_Size");
			this.owner.ClearBit(1024);
		}

		// Token: 0x060030F9 RID: 12537 RVA: 0x0009F7C2 File Offset: 0x0009D9C2
		private void ResetItalic()
		{
			this.owner.ViewState.Remove("Font_Italic");
			this.owner.ClearBit(4096);
		}

		// Token: 0x060030FA RID: 12538 RVA: 0x0009F7E9 File Offset: 0x0009D9E9
		private void ResetOverline()
		{
			this.owner.ViewState.Remove("Font_Overline");
			this.owner.ClearBit(16384);
		}

		// Token: 0x060030FB RID: 12539 RVA: 0x0009F810 File Offset: 0x0009DA10
		private void ResetStrikeout()
		{
			this.owner.ViewState.Remove("Font_Strikeout");
			this.owner.ClearBit(32768);
		}

		// Token: 0x060030FC RID: 12540 RVA: 0x0009F837 File Offset: 0x0009DA37
		private void ResetUnderline()
		{
			this.owner.ViewState.Remove("Font_Underline");
			this.owner.ClearBit(8192);
		}

		// Token: 0x060030FD RID: 12541 RVA: 0x0009F85E File Offset: 0x0009DA5E
		private bool ShouldSerializeBold()
		{
			return this.owner.IsSet(2048);
		}

		// Token: 0x060030FE RID: 12542 RVA: 0x0009F870 File Offset: 0x0009DA70
		private bool ShouldSerializeItalic()
		{
			return this.owner.IsSet(4096);
		}

		// Token: 0x060030FF RID: 12543 RVA: 0x0009F882 File Offset: 0x0009DA82
		private bool ShouldSerializeOverline()
		{
			return this.owner.IsSet(16384);
		}

		// Token: 0x06003100 RID: 12544 RVA: 0x0009F894 File Offset: 0x0009DA94
		private bool ShouldSerializeStrikeout()
		{
			return this.owner.IsSet(32768);
		}

		// Token: 0x06003101 RID: 12545 RVA: 0x0009F8A6 File Offset: 0x0009DAA6
		private bool ShouldSerializeUnderline()
		{
			return this.owner.IsSet(8192);
		}

		/// <summary>Determines whether the <see cref="P:System.Web.UI.WebControls.FontInfo.Names" /> property should be persisted.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="P:System.Web.UI.WebControls.FontInfo.Names" /> property has changed from its default value; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003102 RID: 12546 RVA: 0x0009F8B8 File Offset: 0x0009DAB8
		public bool ShouldSerializeNames()
		{
			string[] names = this.Names;
			return names.Length != 0;
		}

		/// <summary>Returns a string that contains the font name and size for an instance of the <see cref="T:System.Web.UI.WebControls.FontInfo" /> class.</summary>
		/// <returns>A string that contains the font name and size for an instance of the <see cref="T:System.Web.UI.WebControls.FontInfo" /> class.</returns>
		// Token: 0x06003103 RID: 12547 RVA: 0x0009F8D4 File Offset: 0x0009DAD4
		public override string ToString()
		{
			string text = this.Size.ToString(CultureInfo.InvariantCulture);
			string text2 = this.Name;
			if (text.Length != 0)
			{
				if (text2.Length != 0)
				{
					text2 = text2 + ", " + text;
				}
				else
				{
					text2 = text;
				}
			}
			return text2;
		}

		// Token: 0x0400209E RID: 8350
		private Style owner;
	}
}
