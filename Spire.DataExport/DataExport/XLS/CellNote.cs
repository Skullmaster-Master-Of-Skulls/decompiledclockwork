using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Reflection;
using Spire.DataExport.CollectionEditors;
using Spire.DataExport.Collections;
using Spire.DataExport.TypeConverters;
using Spire.DataExport.Utils;

namespace Spire.DataExport.XLS
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x020001E7 RID: 487
	[TypeConverter(typeof(CollectionTypeConverter))]
	public class CellNote : CustomItem, ICloneable
	{
		// Token: 0x06000EC4 RID: 3780 RVA: 0x000A30F4 File Offset: 0x000A20F4
		public CellNote()
		{
			this.ᜄ = new StringListCollection();
			this.ᜅ = new CellNoteFormat();
			base..ctor();
		}

		// Token: 0x06000EC5 RID: 3781 RVA: 0x000A3120 File Offset: 0x000A2120
		public CellNote(CellNotes Collection)
		{
			int num = 0;
			this.ᜄ = new StringListCollection();
			this.ᜅ = new CellNoteFormat();
			base..ctor();
			if (Collection != null)
			{
				this.ᜁ = Collection.Holder;
			}
			if (this.ᜁ != null)
			{
				PropertyInfo property = this.ᜁ.GetType().GetProperty(HyperlinksCollectionEditor.b("匛渝吟䬡䬣䠥嬧", num));
				if (property != null)
				{
					SheetOptions sheetOptions = (SheetOptions)property.GetValue(this.ᜁ, null);
					if (sheetOptions != null)
					{
						this.ᜅ = sheetOptions.NoteFormat.Clone() as CellNoteFormat;
					}
				}
			}
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x000A31C8 File Offset: 0x000A21C8
		protected override void Dispose(bool Disposing)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			if (!this.ᜀ)
			{
				try
				{
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							this.ᜅ.Dispose();
							num = 2;
							continue;
						case 2:
							goto IL_007A;
						case 3:
							goto IL_0089;
						}
						if (Disposing)
						{
							num = 1;
							continue;
						}
						IL_007A:
						this.ᜀ = true;
						num = 3;
					}
					IL_0089:;
				}
				finally
				{
					base.Dispose(Disposing);
				}
			}
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x000A3278 File Offset: 0x000A2278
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
			return new CellNote
			{
				Col = this.Col,
				Row = this.Row,
				Lines = this.Lines,
				Format = this.Format
			};
		}

		// Token: 0x06000EC8 RID: 3784 RVA: 0x000A32EC File Offset: 0x000A22EC
		internal override void InitCollectionItem()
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

		// Token: 0x06000EC9 RID: 3785 RVA: 0x000A3328 File Offset: 0x000A2328
		internal spr\u1DCA ᜀ()
		{
			int num = 3;
			spr\u1DCA spr_u1DCA;
			for (;;)
			{
				switch (num)
				{
				case 0:
					spr_u1DCA.ᜃ = (ushort)(this.ᜂ - 1 - 1);
					if (true)
					{
					}
					num = 2;
					continue;
				case 1:
					goto IL_006B;
				case 2:
					goto IL_0092;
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
					if (this.ᜂ - 1 > 1)
					{
						num = 0;
						continue;
					}
					break;
				}
				spr_u1DCA.ᜃ = 0;
				num = 1;
			}
			IL_006B:
			IL_0092:
			spr_u1DCA.ᜁ = (ushort)(this.ᜃ - 1 + 1);
			spr_u1DCA.ᜇ = spr_u1DCA.ᜃ + 5;
			spr_u1DCA.ᜅ = spr_u1DCA.ᜁ + 2;
			spr_u1DCA.ᜀ = 0;
			spr_u1DCA.ᜂ = 0;
			spr_u1DCA.ᜄ = 0;
			spr_u1DCA.ᜆ = 0;
			spr_u1DCA.ᜈ = 0;
			return spr_u1DCA;
		}

		// Token: 0x06000ECA RID: 3786 RVA: 0x000A3428 File Offset: 0x000A2428
		public bool IsValid()
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					num = 2;
					continue;
				case 2:
					if (this.ᜂ > 0)
					{
						if (true)
						{
						}
						num = 4;
						continue;
					}
					return false;
				case 3:
					num = 5;
					continue;
				case 4:
					goto IL_0091;
				case 5:
					if (this.ᜃ < 256)
					{
						num = 1;
						continue;
					}
					return false;
				}
				if (this.ᜃ <= 0)
				{
					return false;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return false;
				default:
					if (false)
					{
					}
					num = 3;
					break;
				}
			}
			IL_0091:
			return this.ᜄ.Count > 0;
		}

		// Token: 0x06000ECB RID: 3787 RVA: 0x000A34F0 File Offset: 0x000A24F0
		public void SaveToXmlFile(XMLFile File, string Section)
		{
			int num = 19;
			for (;;)
			{
				File.WriteValue(Section, HyperlinksCollectionEditor.b("氮帰弲䀴娶圸", num), this.ᜃ.ToString());
				File.WriteValue(Section, HyperlinksCollectionEditor.b("紮帰䐲", num), this.ᜂ.ToString());
				int num2 = 0;
				int num3;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00A9:
					if (num2 >= this.ᜄ.Count)
					{
						num3 = 2;
					}
					else
					{
						File.WriteValue(Section + '_' + HyperlinksCollectionEditor.b("挮砰紲瀴搶", num), string.Format(HyperlinksCollectionEditor.b("䌮堰崲倴䰶स䘺", num), num2), this.ᜄ[num2]);
						num2++;
						num3 = 1;
					}
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num3 = 3;
					break;
				}
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_00A9;
					case 1:
						goto IL_009E;
					case 2:
						goto IL_00C2;
					case 3:
						goto IL_009E;
					}
					break;
					IL_009E:
					num3 = 0;
				}
			}
			IL_00C2:
			this.ᜅ.SaveToXmlFile(File, Section);
			File.SaveToFile();
		}

		// Token: 0x06000ECC RID: 3788 RVA: 0x000A362C File Offset: 0x000A262C
		public void LoadFromXmlFile(XMLFile File, string Section)
		{
			int num = 12;
			switch (0)
			{
			default:
				for (;;)
				{
					this.ᜃ = (int)Convert.ToUInt16(File.ReadValue(Section, HyperlinksCollectionEditor.b("欧䔩䀫嬭崯就", num), 0.ToString()));
					this.ᜂ = (int)Convert.ToUInt16(File.ReadValue(Section, HyperlinksCollectionEditor.b("稧䔩嬫", num), 0.ToString()));
					this.ᜄ.Clear();
					Array array = null;
					int num2 = 6;
					for (;;)
					{
						int num3;
						switch (num2)
						{
						case 0:
							if (array != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_01E9;
						case 1:
							goto IL_01BC;
						case 2:
							if (num3 >= this.ᜄ.Count)
							{
								num2 = 3;
								continue;
							}
							this.ᜄ[num3] = File.ReadValue(Section + '_' + HyperlinksCollectionEditor.b("搧挩戫欭振", num), this.ᜄ[num3], string.Empty);
							num3++;
							num2 = 7;
							continue;
						case 3:
							goto IL_01E7;
						case 4:
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01BC;
							default:
								if (false)
								{
								}
								File.ReadValues(Section + '_' + HyperlinksCollectionEditor.b("搧挩戫欭振", num), ref array);
								num2 = 0;
								continue;
							}
							break;
						case 5:
							goto IL_01BE;
						case 6:
							if (spr\u2059.ᜀ(File, Section + '_' + HyperlinksCollectionEditor.b("搧挩戫欭振", num)))
							{
								num2 = 4;
								continue;
							}
							goto IL_01E9;
						case 7:
							goto IL_01BE;
						}
						break;
						IL_01BC:
						this.ᜄ.SetStrings(array as string[]);
						num3 = 0;
						num2 = 5;
						continue;
						IL_01BE:
						num2 = 2;
					}
				}
				IL_01E7:
				IL_01E9:
				this.ᜅ.LoadFromXmlFile(File, Section);
				return;
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000ECD RID: 3789 RVA: 0x000A3830 File Offset: 0x000A2830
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
				return ItemType.Note;
			}
		}

		/// <summary>
		/// Gets or sets the vertical position of the note cell.
		/// </summary>
		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000ECE RID: 3790 RVA: 0x000A386C File Offset: 0x000A286C
		// (set) Token: 0x06000ECF RID: 3791 RVA: 0x000A38B0 File Offset: 0x000A28B0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Description("Gets or sets the vertical position of the note cell.")]
		[DefaultValue(0)]
		public int Row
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
				int num = 0;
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
						switch (num)
						{
						case 1:
							return;
						case 2:
							this.ᜂ = value;
							if (true)
							{
							}
							num = 1;
							continue;
						}
						break;
					}
					IL_0038:
					if (value != this.ᜂ)
					{
						num = 2;
						continue;
					}
					break;
					goto IL_0038;
				}
			}
		}

		/// <summary>
		/// Gets or sets the horizontal position of the note cell.
		/// </summary>
		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000ED0 RID: 3792 RVA: 0x000A392C File Offset: 0x000A292C
		// (set) Token: 0x06000ED1 RID: 3793 RVA: 0x000A3970 File Offset: 0x000A2970
		[Description("Gets or sets the horizontal position of the note cell.")]
		[DefaultValue(0)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public int Col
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
				int num = 2;
				for (;;)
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
						switch (num)
						{
						case 0:
							return;
						case 1:
							this.ᜃ = value;
							num = 0;
							continue;
						}
						break;
					}
					IL_0040:
					if (value != this.ᜃ)
					{
						num = 1;
						continue;
					}
					break;
					goto IL_0040;
				}
			}
		}

		/// <summary>
		/// Gets or sets note text.
		/// </summary>
		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000ED2 RID: 3794 RVA: 0x000A39EC File Offset: 0x000A29EC
		// (set) Token: 0x06000ED3 RID: 3795 RVA: 0x000A3A30 File Offset: 0x000A2A30
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Contains the note text.")]
		[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", typeof(UITypeEditor))]
		public StringListCollection Lines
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
						return;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0040;
						default:
							if (false)
							{
							}
							if (value != this.ᜄ)
							{
								num = 4;
								continue;
							}
							return;
						}
						break;
					case 3:
						num = 1;
						continue;
					case 4:
						this.ᜄ = value;
						goto IL_0040;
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
					IL_0040:
					num = 0;
				}
			}
		}

		/// <summary>
		/// Gets or sets the formatting string of the note in Excel document.
		/// </summary>
		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000ED4 RID: 3796 RVA: 0x000A3AC8 File Offset: 0x000A2AC8
		// (set) Token: 0x06000ED5 RID: 3797 RVA: 0x000A3B0C File Offset: 0x000A2B0C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Description("Defines parameters of displaying the note in the result document.")]
		public CellNoteFormat Format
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
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0040;
						default:
							if (false)
							{
							}
							if (value != this.ᜅ)
							{
								num = 4;
								continue;
							}
							return;
						}
						break;
					case 1:
						if (true)
						{
						}
						break;
					case 2:
						return;
					case 3:
						num = 0;
						continue;
					case 4:
						this.ᜅ = value;
						goto IL_0040;
					}
					if (value != null)
					{
						num = 3;
						continue;
					}
					break;
					IL_0040:
					num = 2;
				}
			}
		}

		// Token: 0x04000B30 RID: 2864
		private bool ᜀ;

		// Token: 0x04000B31 RID: 2865
		private object ᜁ;

		// Token: 0x04000B32 RID: 2866
		private int ᜂ;

		// Token: 0x04000B33 RID: 2867
		private int ᜃ;

		// Token: 0x04000B34 RID: 2868
		private bool \u2609\u0092\u007F\u0097;

		// Token: 0x04000B35 RID: 2869
		private int \u25D9\u00AC\u0088\u0095;

		// Token: 0x04000B36 RID: 2870
		private StringListCollection ᜄ;

		// Token: 0x04000B37 RID: 2871
		private byte[] \u25D8\u00AD\u00AF\u00A4;

		// Token: 0x04000B38 RID: 2872
		private CellNoteFormat ᜅ;
	}
}
