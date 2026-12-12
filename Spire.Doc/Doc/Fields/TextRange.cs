using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using Spire.CompoundFile.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Formatting;
using Spire.Doc.Interface;
using Spire.Layouting;

namespace Spire.Doc.Fields
{
	// Token: 0x0200050E RID: 1294
	public class TextRange : ParagraphBase, ITextRange, spr\u1C7D
	{
		/// <summary>
		/// Indicates this text range is a temp and blank text range of an empty paragraph
		/// </summary>
		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06004271 RID: 17009 RVA: 0x003E6798 File Offset: 0x003E5798
		// (set) Token: 0x06004272 RID: 17010 RVA: 0x003E67DC File Offset: 0x003E57DC
		internal Paragraph OwnerEmptyParagraph
		{
			[CompilerGenerated]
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
			[CompilerGenerated]
			set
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
				this.ᜆ = value;
			}
		}

		/// <summary>
		/// Gets the type of the document object.
		/// </summary>
		/// <value>The type of the document object.</value>
		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06004273 RID: 17011 RVA: 0x003E6820 File Offset: 0x003E5820
		public override DocumentObjectType DocumentObjectType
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
				return DocumentObjectType.TextRange;
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06004274 RID: 17012 RVA: 0x003E6860 File Offset: 0x003E5860
		// (set) Token: 0x06004275 RID: 17013 RVA: 0x003E69D0 File Offset: 0x003E59D0
		public virtual string Text
		{
			get
			{
				int num = 10;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_013E;
					case 1:
						if (!(this.TextToSplit == string.Empty))
						{
							num = 2;
							continue;
						}
						goto IL_00C0;
					case 2:
						num = 5;
						continue;
					case 3:
					{
						string text = base.OwnerParagraph.Text;
						this.ᜁ = text.Substring(this.StartPos, this.ᜀ);
						num = 6;
						continue;
					}
					case 4:
						if (!this.IsTextToSplitAssignedInSecondLayouting)
						{
							num = 8;
							continue;
						}
						goto IL_013E;
					case 5:
						if (!spr\u1A69.ᜧ)
						{
							if (true)
							{
							}
							num = 7;
							continue;
						}
						goto IL_013E;
					case 6:
						goto IL_0079;
					case 7:
						num = 4;
						continue;
					case 8:
						goto IL_00C0;
					case 9:
						IL_00AB:
						if (base.OwnerParagraph != null)
						{
							num = 3;
							continue;
						}
						goto IL_0079;
					case 11:
						num = 9;
						continue;
					}
					if (!base.ItemDetached)
					{
						num = 11;
						continue;
					}
					IL_0079:
					num = 1;
					continue;
					IL_013E:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00AB;
					default:
						goto IL_0154;
					}
					IL_00C0:
					this.TextToSplit = this.ᜁ;
					this.IsTextToSplitAssignedInSecondLayouting = true;
					num = 0;
				}
				IL_0154:
				if (false)
				{
				}
				return this.ᜁ;
			}
			set
			{
				for (;;)
				{
					for (;;)
					{
						this.ᜅ = null;
						int num = 6;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (value != null)
								{
									num = 1;
									continue;
								}
								goto IL_0076;
							case 1:
								num = 9;
								continue;
							case 2:
								goto IL_008D;
							case 3:
								base.OwnerParagraph.ᜀ(this, value);
								this.ᜀ = value.Length;
								num = 8;
								continue;
							case 4:
								goto IL_0076;
							case 5:
								if (base.OwnerParagraph == null)
								{
									if (true)
									{
									}
									num = 10;
									continue;
								}
								num = 0;
								continue;
							case 6:
								if (base.ItemDetached)
								{
									goto IL_00C3;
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
									num = 7;
									continue;
								}
								break;
							case 7:
								num = 5;
								continue;
							case 8:
								goto IL_0076;
							case 9:
								if (value != this.Text)
								{
									num = 3;
									continue;
								}
								goto IL_0076;
							case 10:
								goto IL_00C3;
							}
							break;
							IL_0076:
							this.TextToSplit = this.ᜁ;
							num = 2;
							continue;
							IL_00C3:
							this.ᜁ = value;
							num = 4;
						}
					}
				}
				IL_008D:
				this.ᜂ = base.Document.ᜇ;
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06004276 RID: 17014 RVA: 0x003E6B40 File Offset: 0x003E5B40
		// (set) Token: 0x06004277 RID: 17015 RVA: 0x003E6B84 File Offset: 0x003E5B84
		internal bool IsTextToSplitAssignedInSecondLayouting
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
							break;
						default:
							if (false)
							{
							}
							this.ᜄ = value;
							num = 0;
							continue;
						}
						break;
					}
					IL_001C:
					if (true)
					{
					}
					if (!spr\u1A69.ᜧ)
					{
						num = 1;
						continue;
					}
					break;
					goto IL_001C;
				}
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06004278 RID: 17016 RVA: 0x003E6C00 File Offset: 0x003E5C00
		// (set) Token: 0x06004279 RID: 17017 RVA: 0x003E6C44 File Offset: 0x003E5C44
		internal string TextToSplit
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
			set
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
				this.ᜃ = value;
			}
		}

		/// <summary>
		/// Gets  character format( font properties ).
		/// </summary>
		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x0600427A RID: 17018 RVA: 0x003E6C88 File Offset: 0x003E5C88
		// (set) Token: 0x0600427B RID: 17019 RVA: 0x003E6CCC File Offset: 0x003E5CCC
		public CharacterFormat CharacterFormat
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
				return this.m_charFormat;
			}
			internal set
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
				this.m_charFormat = value;
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x0600427C RID: 17020 RVA: 0x003E6D10 File Offset: 0x003E5D10
		// (set) Token: 0x0600427D RID: 17021 RVA: 0x003E6D68 File Offset: 0x003E5D68
		internal int TextLength
		{
			get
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
					if (!base.ItemDetached)
					{
						return this.ᜀ;
					}
					break;
				}
				return this.ᜁ.Length;
			}
			set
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
				this.ᜀ = value;
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x0600427E RID: 17022 RVA: 0x003E6DAC File Offset: 0x003E5DAC
		internal override int EndPos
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
				return base.EndPos + this.ᜀ;
			}
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x0600427F RID: 17023 RVA: 0x003E6DF4 File Offset: 0x003E5DF4
		// (set) Token: 0x06004280 RID: 17024 RVA: 0x003E6EAC File Offset: 0x003E5EAC
		internal new int StartPos
		{
			get
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00A0;
					case 1:
						num = 2;
						continue;
					case 2:
						if (!(base.Owner.Owner is sprờ))
						{
							goto IL_00A2;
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
							num = 0;
							continue;
						}
						break;
					}
					IL_0020:
					if (base.Owner is spr\u1AD2)
					{
						num = 1;
						continue;
					}
					goto IL_00A2;
					goto IL_0020;
				}
				IL_00A0:
				if (true)
				{
				}
				return (base.Owner.Owner as ParagraphBase).StartPos;
				IL_00A2:
				return base.StartPos;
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
				base.StartPos = value;
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06004281 RID: 17025 RVA: 0x003E6EF0 File Offset: 0x003E5EF0
		// (set) Token: 0x06004282 RID: 17026 RVA: 0x003E6F34 File Offset: 0x003E5F34
		internal bool SafeText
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
				return this.ᜂ;
			}
			set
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
				this.ᜂ = value;
			}
		}

		/// <summary>
		/// Indicates whether current TextRange can be split
		/// </summary>
		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06004283 RID: 17027 RVA: 0x003E6F78 File Offset: 0x003E5F78
		private bool IsSplitable
		{
			get
			{
				switch (0)
				{
				default:
				{
					int num = 11;
					for (;;)
					{
						string text;
						int num2;
						string text2;
						switch (num)
						{
						case 0:
							if (text.Length == 0)
							{
								num = 16;
								continue;
							}
							goto IL_0184;
						case 1:
							this.ᜅ = new bool?(false);
							num = 5;
							continue;
						case 2:
							goto IL_0184;
						case 3:
							goto IL_007A;
						case 4:
							goto IL_0144;
						case 5:
							goto IL_0182;
						case 6:
							if (this.ᜅ == null)
							{
								num = 1;
								continue;
							}
							goto IL_01EF;
						case 7:
							goto IL_010E;
						case 8:
							goto IL_0144;
						case 9:
							if (text != null)
							{
								num = 13;
								continue;
							}
							goto IL_01D5;
						case 10:
							if (num2 >= text2.Length)
							{
								num = 12;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0083;
							default:
							{
								if (false)
								{
								}
								char c = text2[num2];
								num = 15;
								continue;
							}
							}
							break;
						case 12:
							goto IL_010E;
						case 13:
							num = 0;
							continue;
						case 14:
							this.ᜅ = new bool?(true);
							num = 7;
							continue;
						case 15:
						{
							char c;
							if (sprᩁ.ᜀ(c))
							{
								num = 14;
								continue;
							}
							num2++;
							goto IL_0083;
						}
						case 16:
							goto IL_01D5;
						}
						if (this.ᜅ != null)
						{
							num = 3;
							continue;
						}
						text = this.Text;
						num = 9;
						continue;
						IL_0083:
						num = 8;
						continue;
						IL_010E:
						num = 6;
						continue;
						IL_0144:
						num = 10;
						continue;
						IL_0184:
						text2 = text;
						num2 = 0;
						num = 4;
						continue;
						IL_01D5:
						this.ᜅ = new bool?(true);
						num = 2;
					}
					IL_007A:
					return this.ᜅ.Value;
					IL_0182:
					IL_01EF:
					if (true)
					{
					}
					return this.ᜅ.Value;
				}
				}
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Spire.Doc.Fields.TextRange" /> class.
		/// </summary>
		/// <param name="doc">The doc.</param>
		// Token: 0x06004284 RID: 17028 RVA: 0x003E7188 File Offset: 0x003E6188
		public TextRange(IDocument doc)
			: base((Document)doc)
		{
			this.m_charFormat = new CharacterFormat(base.Document);
			this.m_charFormat.ᜀ(this);
		}

		// Token: 0x06004285 RID: 17029 RVA: 0x003E71D4 File Offset: 0x003E61D4
		internal override void Attach(Paragraph paragraph, int itemPos)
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
			this.ᜀ = 0;
			base.Attach(paragraph, itemPos);
			this.Text = this.ᜁ;
		}

		// Token: 0x06004286 RID: 17030 RVA: 0x003E722C File Offset: 0x003E622C
		internal override void Detach()
		{
			for (;;)
			{
				base.Detach();
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜁ = this.Text;
						base.OwnerParagraph.ᜀ(this, string.Empty);
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num = 1;
							continue;
						}
						break;
					case 1:
						return;
					case 2:
						if (base.OwnerParagraph != null)
						{
							num = 0;
							continue;
						}
						return;
					}
					break;
				}
			}
		}

		// Token: 0x06004287 RID: 17031 RVA: 0x003E72C8 File Offset: 0x003E62C8
		protected override object CloneImpl()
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
			TextRange textRange = (TextRange)base.CloneImpl();
			textRange.ᜁ = this.Text;
			return textRange;
		}

		// Token: 0x06004288 RID: 17032 RVA: 0x003E731C File Offset: 0x003E631C
		internal override void CloneRelationsTo(Document doc, OwnerHolder nextOwner)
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
			base.CloneRelationsTo(doc, nextOwner);
		}

		/// <summary>
		/// Sets the character format.
		/// </summary>
		/// <param name="charFormat">The character format.</param>
		// Token: 0x06004289 RID: 17033 RVA: 0x003E7360 File Offset: 0x003E6360
		public void ApplyCharacterFormat(CharacterFormat charFormat)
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
						if (true)
						{
						}
						this.m_charFormat = charFormat.ឱ() as CharacterFormat;
						num = 1;
						continue;
					}
					if (charFormat == null)
					{
						return;
					}
					break;
				}
				num = 2;
			}
		}

		// Token: 0x0600428A RID: 17034 RVA: 0x003E73E0 File Offset: 0x003E63E0
		internal void \u171A()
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
			this.ᜁ();
			this.ᜀ();
		}

		// Token: 0x0600428B RID: 17035 RVA: 0x003E7428 File Offset: 0x003E6428
		private new void ᜁ()
		{
			for (;;)
			{
				IL_0000:
				switch (0)
				{
				default:
					for (;;)
					{
						string text = string.Empty;
						int num = 5;
						for (;;)
						{
							TextRange textRange;
							int num3;
							switch (num)
							{
							case 0:
							{
								int num2;
								if (num2 > 0)
								{
									num = 1;
									continue;
								}
								if (true)
								{
								}
								num = 3;
								continue;
							}
							case 1:
							{
								int num2;
								textRange.Text = text.Substring(num2);
								this.Text = text.Substring(0, num2);
								num = 7;
								continue;
							}
							case 2:
							{
								int num2 = this.Text.IndexOf(spr\u20E8.\u1714);
								text = this.Text;
								num3 = base.OwnerParagraph.Items.IndexOf(this);
								string text2 = text.Substring(num2 + 1);
								textRange = base.Clone() as TextRange;
								num = 0;
								continue;
							}
							case 3:
							{
								string text2;
								if (text2 != string.Empty)
								{
									num = 9;
									continue;
								}
								goto IL_0112;
							}
							case 4:
								num = 6;
								continue;
							case 5:
								if (this.Text != spr\u20E8.\u1714)
								{
									num = 4;
									continue;
								}
								return;
							case 6:
								if (this.Text.Contains(spr\u20E8.\u1714))
								{
									num = 2;
									continue;
								}
								return;
							case 7:
								goto IL_0112;
							case 8:
								return;
							case 9:
							{
								string text2;
								textRange.Text = text2;
								this.Text = spr\u20E8.\u1714;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0000;
								default:
									if (false)
									{
									}
									num = 10;
									continue;
								}
								break;
							}
							case 10:
								goto IL_0112;
							}
							break;
							IL_0112:
							base.OwnerParagraph.Items.Insert(num3 + 1, textRange);
							num = 8;
						}
					}
					break;
				}
			}
		}

		// Token: 0x0600428C RID: 17036 RVA: 0x003E7604 File Offset: 0x003E6604
		private new void ᜀ()
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0295:
				num = 0;
				break;
			case 1:
				goto IL_0020;
			default:
				goto IL_0020;
			}
			string text2;
			for (;;)
			{
				IL_0036:
				TextRange textRange;
				int num3;
				Paragraph paragraph;
				switch (num)
				{
				case 0:
				{
					string text;
					if (text != string.Empty)
					{
						num = 14;
						continue;
					}
					goto IL_00F9;
				}
				case 1:
				{
					int num2;
					textRange.Text = text2.Substring(num2 + 1);
					this.Text = text2.Substring(0, num2);
					num = 3;
					continue;
				}
				case 2:
					goto IL_00CD;
				case 3:
					goto IL_00F9;
				case 4:
					if (text2.Contains(spr\u20E8.ᜟ))
					{
						num = 11;
						continue;
					}
					return;
				case 5:
					if (text2 == spr\u20E8.ᜟ)
					{
						num = 9;
						continue;
					}
					goto IL_00CD;
				case 6:
					if (num3 + 1 >= base.OwnerParagraph.Items.Count)
					{
						num = 13;
						continue;
					}
					paragraph.Items.Add(base.OwnerParagraph.Items[num3 + 1]);
					num = 7;
					continue;
				case 7:
					goto IL_023F;
				case 8:
					goto IL_023F;
				case 9:
					this.Text = string.Empty;
					textRange.Text = string.Empty;
					num = 2;
					continue;
				case 10:
					goto IL_00F9;
				case 11:
				{
					int num2 = text2.IndexOf(spr\u20E8.ᜟ);
					string text = text2.Substring(num2 + 1);
					textRange = base.Clone() as TextRange;
					num = 12;
					continue;
				}
				case 12:
				{
					int num2;
					if (num2 > 0)
					{
						num = 1;
						continue;
					}
					goto IL_0295;
				}
				case 13:
					return;
				case 14:
				{
					string text;
					textRange.Text = text;
					this.Text = string.Empty;
					num = 10;
					continue;
				}
				}
				goto IL_0079;
				IL_00CD:
				if (true)
				{
				}
				num3 = base.OwnerParagraph.Items.IndexOf(this);
				num = 8;
				continue;
				IL_00F9:
				paragraph = base.OwnerParagraph.Clone() as Paragraph;
				paragraph.ᜍ();
				int num4 = base.OwnerParagraph.ឯ();
				base.OwnerParagraph.OwnerTextBody.Items.Insert(num4 + 1, paragraph);
				paragraph.Items.Add(textRange);
				num = 5;
				continue;
				IL_023F:
				num = 6;
			}
			return;
			IL_0020:
			if (false)
			{
			}
			switch (0)
			{
			}
			IL_0079:
			text2 = string.Empty;
			text2 = this.Text.Replace(spr\u20E8.ᜉ, spr\u20E8.ᜟ);
			text2 = text2.Replace(spr\u20E8.ᜏ, '\r');
			num = 4;
			goto IL_0036;
		}

		// Token: 0x0600428D RID: 17037 RVA: 0x003E78D0 File Offset: 0x003E68D0
		protected override void InitXDLSHolder()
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
			base.XDLSHolder.AddElement(ClipboardData.b("᭷ቹᵻ౽\ue17f\ue181\uf083\ue385慎\ua789\uea8b\ue18d\ue28fﾑ\uf593\ue295", num), this.m_charFormat);
		}

		// Token: 0x0600428E RID: 17038 RVA: 0x003E7934 File Offset: 0x003E6934
		protected override void WriteXmlContent(IXDLSContentWriter writer)
		{
			int num = 12;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			base.WriteXmlContent(writer);
			writer.WriteChildStringElement(ClipboardData.b("ٱᅳ\u0e75౷", num), this.Text);
		}

		// Token: 0x0600428F RID: 17039 RVA: 0x003E799C File Offset: 0x003E699C
		protected override bool ReadXmlContent(IXDLSContentReader reader)
		{
			int num = 4;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.Text == "")
					{
						num2 = 4;
						continue;
					}
					goto IL_00F8;
				case 1:
					if (base.OwnerParagraph != null)
					{
						num2 = 7;
						continue;
					}
					goto IL_007F;
				case 3:
					goto IL_007F;
				case 4:
					reader.InnerReader.Read();
					num2 = 6;
					continue;
				case 5:
					num2 = 1;
					continue;
				case 6:
					goto IL_007D;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005F;
					default:
						if (false)
						{
						}
						this.StartPos = base.OwnerParagraph.Text.Length;
						num2 = 3;
						continue;
					}
					break;
				}
				goto IL_0039;
				IL_005F:
				num2 = 5;
				continue;
				IL_0039:
				if (true)
				{
				}
				if (reader.TagName == ClipboardData.b("ṩ५᙭ѯ", num))
				{
					goto IL_005F;
				}
				return false;
				IL_007F:
				this.Text = reader.ReadChildStringContent();
				num2 = 0;
			}
			IL_007D:
			IL_00F8:
			this.ᜂ = true;
			return true;
		}

		// Token: 0x06004290 RID: 17040 RVA: 0x003E7AD4 File Offset: 0x003E6AD4
		protected override void CreateLayoutInfo()
		{
			int num = 3;
			for (;;)
			{
				this.\u171A();
				int num2 = 65;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						Field field;
						if (field != null)
						{
							num2 = 59;
							continue;
						}
						goto IL_0175;
					}
					case 1:
						if ((base.OwnerParagraph.OwnerTextBody as TableCell).CellFormat.TextDirection != TextDirection.LeftToRight)
						{
							num2 = 44;
							continue;
						}
						goto IL_0793;
					case 2:
						num2 = 63;
						continue;
					case 3:
					{
						Paragraph paragraph;
						if (paragraph.IsInCell)
						{
							num2 = 18;
							continue;
						}
						goto IL_01CC;
					}
					case 4:
						goto IL_0175;
					case 5:
					{
						Field field;
						if (!new Hyperlink(field).BookmarkName.StartsWith(ClipboardData.b("㙨㽪ɬ౮", num)))
						{
							num2 = 8;
							continue;
						}
						goto IL_0175;
					}
					case 6:
						if ((base.NextSibling as Break).BreakType == BreakType.LineBreak)
						{
							num2 = 38;
							continue;
						}
						goto IL_0532;
					case 7:
						this.ᜀ.ᜋ().ᜀ((double)this.CharacterFormat.Position);
						num2 = 14;
						continue;
					case 8:
						goto IL_0274;
					case 9:
					{
						Paragraph paragraph;
						if (paragraph != null)
						{
							num2 = 13;
							continue;
						}
						goto IL_01CC;
					}
					case 10:
					{
						Paragraph paragraph;
						if ((paragraph.OwnerTextBody as TableCell).CellFormat.TextDirection != TextDirection.LeftToRight)
						{
							num2 = 56;
							continue;
						}
						goto IL_01CC;
					}
					case 11:
						if (this.CharacterFormat.Position > 0f)
						{
							num2 = 7;
							continue;
						}
						goto IL_0480;
					case 12:
					{
						Paragraph paragraph = this.CharacterFormat.BaseFormat.OwnerBase as Paragraph;
						num2 = 31;
						continue;
					}
					case 13:
						num2 = 3;
						continue;
					case 14:
						goto IL_0480;
					case 15:
						num2 = 1;
						continue;
					case 16:
						num2 = 61;
						continue;
					case 17:
						num2 = 37;
						continue;
					case 18:
						num2 = 10;
						continue;
					case 19:
						num2 = 22;
						continue;
					case 20:
						if (base.OwnerParagraph != null)
						{
							num2 = 49;
							continue;
						}
						goto IL_0793;
					case 21:
					{
						Paragraph paragraph = null;
						num2 = 52;
						continue;
					}
					case 22:
						if (base.NextSibling is Break)
						{
							num2 = 41;
							continue;
						}
						goto IL_0532;
					case 23:
						if (base.NextSibling is FieldMark)
						{
							num2 = 60;
							continue;
						}
						goto IL_0349;
					case 24:
					{
						Paragraph paragraph = base.Owner.Owner.Owner as Paragraph;
						num2 = 64;
						continue;
					}
					case 25:
					{
						Field field;
						if (field.Type != FieldType.FieldPage)
						{
							num2 = 16;
							continue;
						}
						goto IL_0274;
					}
					case 26:
						goto IL_02A7;
					case 27:
						num2 = 5;
						continue;
					case 28:
						if (base.PreviousSibling.DocumentObjectType == DocumentObjectType.FieldMark)
						{
							num2 = 47;
							continue;
						}
						goto IL_0175;
					case 29:
						if (base.PreviousSibling == null)
						{
							num2 = 39;
							continue;
						}
						goto IL_0349;
					case 30:
						if (base.NextSibling != null)
						{
							num2 = 19;
							continue;
						}
						goto IL_0532;
					case 31:
						goto IL_0772;
					case 32:
						if (base.OwnerParagraph == null)
						{
							num2 = 21;
							continue;
						}
						goto IL_024E;
					case 33:
						goto IL_024E;
					case 34:
						goto IL_0562;
					case 35:
						goto IL_02DC;
					case 36:
						if (this.CharacterFormat.Position < 0f)
						{
							num2 = 48;
							continue;
						}
						goto IL_0562;
					case 37:
					{
						Field field;
						if (new Hyperlink(field).BookmarkName != null)
						{
							num2 = 27;
							continue;
						}
						goto IL_0274;
					}
					case 38:
						this.ᜀ.ᜃ(true);
						num2 = 26;
						continue;
					case 39:
						num2 = 23;
						continue;
					case 40:
						if (base.PreviousSibling != null)
						{
							num2 = 54;
							continue;
						}
						goto IL_0175;
					case 41:
						num2 = 6;
						continue;
					case 42:
						if (this.CharacterFormat.BaseFormat != null)
						{
							num2 = 51;
							continue;
						}
						goto IL_0151;
					case 43:
						if (this.CharacterFormat.BaseFormat.OwnerBase != null)
						{
							num2 = 12;
							continue;
						}
						goto IL_0151;
					case 44:
						this.ᜀ.ᜆ(true);
						num2 = 35;
						continue;
					case 45:
						this.ᜀ.ᜁ(true);
						num2 = 58;
						continue;
					case 46:
						this.ᜀ.ᜁ(true);
						num2 = 33;
						continue;
					case 47:
					{
						Field field = base.PreviousSibling.PreviousSibling as Field;
						num2 = 0;
						continue;
					}
					case 48:
						this.ᜀ.ᜋ().ᜁ((double)(-(double)this.CharacterFormat.Position));
						num2 = 34;
						continue;
					case 49:
						num2 = 53;
						continue;
					case 50:
						goto IL_01CC;
					case 51:
						num2 = 43;
						continue;
					case 52:
						if (base.Owner is spr\u1AD2)
						{
							num2 = 24;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02A7;
						default:
							if (false)
							{
							}
							num2 = 42;
							continue;
						}
						break;
					case 53:
						if (base.OwnerParagraph.IsInCell)
						{
							num2 = 15;
							continue;
						}
						goto IL_0793;
					case 54:
						num2 = 28;
						continue;
					case 55:
						goto IL_0772;
					case 56:
						this.ᜀ.ᜆ(true);
						num2 = 50;
						continue;
					case 57:
					{
						FieldMark fieldMark;
						if (fieldMark.Type == FieldMarkType.FieldEnd)
						{
							num2 = 45;
							continue;
						}
						goto IL_0349;
					}
					case 58:
						goto IL_0349;
					case 59:
						num2 = 25;
						continue;
					case 60:
					{
						FieldMark fieldMark = new FieldMark(base.NextSibling as FieldMark, base.Document);
						num2 = 57;
						continue;
					}
					case 61:
					{
						Field field;
						if (field.Type == FieldType.FieldHyperlink)
						{
							num2 = 17;
							continue;
						}
						goto IL_0175;
					}
					case 62:
					{
						Paragraph paragraph;
						if (paragraph != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_024E;
					}
					case 63:
					{
						Paragraph paragraph;
						if (paragraph.SectionEndMark)
						{
							num2 = 46;
							continue;
						}
						goto IL_024E;
					}
					case 64:
						goto IL_0772;
					case 65:
						this.ᜀ = ((this.Text == ClipboardData.b("恨", num)) ? new TextRange.ᜀ(this) : new spr\u22A8(ChildrenLayoutDirection.Horizontal));
						num2 = 29;
						continue;
					}
					break;
					IL_0151:
					this.ᜀ.ᜁ(true);
					if (true)
					{
					}
					num2 = 55;
					continue;
					IL_0175:
					num2 = 32;
					continue;
					IL_01CC:
					num2 = 62;
					continue;
					IL_024E:
					num2 = 20;
					continue;
					IL_0274:
					this.ᜀ.ᜁ(true);
					num2 = 4;
					continue;
					IL_0349:
					num2 = 30;
					continue;
					IL_0480:
					num2 = 36;
					continue;
					IL_0532:
					num2 = 11;
					continue;
					IL_02A7:
					goto IL_0532;
					IL_0562:
					num2 = 40;
					continue;
					IL_0772:
					num2 = 9;
				}
			}
			IL_02DC:
			IL_0793:
			bool hidden = this.CharacterFormat.Hidden;
		}

		// Token: 0x06004291 RID: 17041 RVA: 0x003E8280 File Offset: 0x003E7280
		void spr\u1AB8.Draw(spr\u19E0 dc, sprᦰ ltWidget)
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
					if (false)
					{
					}
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						num = 1;
						continue;
					case 1:
						goto IL_0078;
					case 3:
						goto IL_0068;
					}
					if (ltWidget.ᜅ() != null)
					{
						num = 3;
						continue;
					}
					break;
				}
				num = 0;
			}
			IL_0068:
			string text = ltWidget.ᜅ();
			goto IL_0080;
			IL_0078:
			text = this.Text;
			IL_0080:
			string text2 = text;
			((spr\u1C7D)this).ᜀ(dc, ltWidget, text2);
		}

		// Token: 0x06004292 RID: 17042 RVA: 0x003E8318 File Offset: 0x003E7318
		void spr\u1C7D.Draw(spr\u19E0 dc, sprᦰ ltWidget, string text)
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
			dc.ᜀ(this, ltWidget, text);
			this.DrawImpl(dc, ltWidget);
		}

		// Token: 0x06004293 RID: 17043 RVA: 0x003E8364 File Offset: 0x003E7364
		SizeF spr\u1C30.Measure(spr\u19E0 dc, string text)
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
			return dc.ᜀ(this, text);
		}

		// Token: 0x06004294 RID: 17044 RVA: 0x003E83A8 File Offset: 0x003E73A8
		double spr\u1C7D.GetTextAscent(spr\u19E0 dc)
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
			return (double)dc.ᜀ(this);
		}

		// Token: 0x06004295 RID: 17045 RVA: 0x003E83EC File Offset: 0x003E73EC
		int spr\u1C7D.OffsetToIndex(spr\u19E0 dc, double offset, string text, string textSplit, float clientWidth, float clientActiveAreaWidth)
		{
			switch (0)
			{
			default:
			{
				float num;
				bool flag2;
				for (;;)
				{
					if (true)
					{
					}
					num = this.ᜀ(dc, clientWidth);
					sprℐ sprℐ = this.ᜀ as sprℐ;
					int num2 = 3;
					for (;;)
					{
						bool flag;
						switch (num2)
						{
						case 0:
							num2 = 6;
							continue;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00A2;
							default:
								if (false)
								{
								}
								if (base.OwnerParagraph != null)
								{
									num2 = 0;
									continue;
								}
								num2 = 7;
								continue;
							}
							break;
						case 2:
							goto IL_00A2;
						case 3:
							if (sprℐ == null)
							{
								num2 = 2;
								continue;
							}
							num2 = 4;
							continue;
						case 4:
							flag = sprℐ.ᜪ();
							goto IL_00BB;
						case 5:
							flag = true;
							goto IL_00BB;
						case 6:
							goto IL_0075;
						case 7:
							goto IL_008B;
						}
						break;
						IL_00A2:
						num2 = 5;
						continue;
						IL_00BB:
						flag2 = flag;
						num2 = 1;
					}
				}
				IL_0075:
				bool flag3 = base.OwnerParagraph.IsInCell;
				goto IL_00FD;
				IL_008B:
				flag3 = false;
				IL_00FD:
				bool flag4 = flag3;
				return dc.ᜀ(text, this, textSplit, offset, !flag2, flag4, num, clientActiveAreaWidth);
			}
			}
		}

		// Token: 0x06004296 RID: 17046 RVA: 0x003E850C File Offset: 0x003E750C
		internal new float ᜀ(spr\u19E0 A_0, float A_1)
		{
			switch (0)
			{
			default:
			{
				float num;
				for (;;)
				{
					num = 0f;
					int num2 = 8;
					for (;;)
					{
						sprℐ sprℐ;
						DocumentObject documentObject;
						Paragraph paragraph;
						switch (num2)
						{
						case 0:
							if (base.Owner is spr\u1AD2)
							{
								num2 = 21;
								continue;
							}
							goto IL_01AA;
						case 1:
							if (sprℐ.ᜣ())
							{
								num2 = 12;
								continue;
							}
							num = A_1 - (float)(sprℐ.ᜰ().ᜃ() + sprℐ.ᜰ().ᜂ() + (double)sprℐ.ᜢ());
							num2 = 11;
							continue;
						case 2:
							if (documentObject is Section)
							{
								num2 = 19;
								continue;
							}
							num2 = 7;
							continue;
						case 3:
							goto IL_029E;
						case 4:
							return num;
						case 5:
							documentObject = documentObject.Owner;
							num2 = 18;
							continue;
						case 6:
							goto IL_01F4;
						case 7:
							if (documentObject is Table)
							{
								num2 = 16;
								continue;
							}
							return num;
						case 8:
							if (base.Owner != null)
							{
								num2 = 13;
								continue;
							}
							return num;
						case 9:
							goto IL_02AA;
						case 10:
							num2 = 14;
							continue;
						case 11:
							return num;
						case 12:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_02AA;
							default:
								if (false)
								{
								}
								num = A_1 - (float)(sprℐ.ᜰ().ᜃ() + sprℐ.ᜰ().ᜂ() + (double)sprℐ.\u171B() + (double)sprℐ.ᜢ());
								num2 = 4;
								continue;
							}
							break;
						case 13:
							documentObject = base.Owner;
							num2 = 3;
							continue;
						case 14:
							if (documentObject.Owner != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_01F4;
						case 15:
							if (!(documentObject is Table))
							{
								if (true)
								{
								}
								num2 = 10;
								continue;
							}
							goto IL_01F4;
						case 16:
							num = A_0.ᜂ(this);
							num2 = 20;
							continue;
						case 17:
							goto IL_01AA;
						case 18:
							goto IL_029E;
						case 19:
							paragraph = base.OwnerParagraph;
							num2 = 0;
							continue;
						case 20:
							return num;
						case 21:
							paragraph = base.Owner.Owner.Owner as Paragraph;
							num2 = 17;
							continue;
						}
						break;
						IL_02AA:
						if (documentObject is Section)
						{
							num2 = 6;
							continue;
						}
						num2 = 15;
						continue;
						IL_01AA:
						sprℐ = ((spr\u1AB8)paragraph).ᜀ() as sprℐ;
						num2 = 1;
						continue;
						IL_01F4:
						num2 = 2;
						continue;
						IL_029E:
						num2 = 9;
					}
				}
				return num;
			}
			}
		}

		// Token: 0x06004297 RID: 17047 RVA: 0x003E87E0 File Offset: 0x003E77E0
		spr\u17BA[] spr\u17BA.SplitBySize(spr\u19E0 dc, SizeF offset, float clientWidth, float clientActiveAreaWidth)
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
			return spr\u208E.ᜀ(dc, (double)offset.Width, this, null, clientWidth, clientActiveAreaWidth);
		}

		// Token: 0x06004298 RID: 17048 RVA: 0x003E8830 File Offset: 0x003E7830
		SizeF spr\u2297.Measure(spr\u19E0 dc)
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					text = this.Text;
					int num2 = 4;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (base.Owner == null)
							{
								num2 = 8;
								continue;
							}
							goto IL_021F;
						case 1:
							num2 = 3;
							continue;
						case 2:
							if (true)
							{
							}
							if (!(this.Text.Trim() != string.Empty))
							{
								goto IL_008F;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00B4;
							default:
								if (false)
								{
								}
								num2 = 14;
								continue;
							}
							break;
						case 3:
							if (base.ឯ() == base.OwnerParagraph.Items.Count - 1)
							{
								num2 = 7;
								continue;
							}
							goto IL_008F;
						case 4:
							if (this.Text.Equals(string.Empty))
							{
								num2 = 5;
								continue;
							}
							num2 = 13;
							continue;
						case 5:
							goto IL_008A;
						case 6:
							goto IL_008F;
						case 7:
							num2 = 10;
							continue;
						case 8:
							goto IL_0163;
						case 9:
							goto IL_00B4;
						case 10:
							if (base.OwnerParagraph.Format.HorizontalAlignment != Spire.Doc.Documents.HorizontalAlignment.Left)
							{
								num2 = 11;
								continue;
							}
							goto IL_008F;
						case 11:
							num2 = 2;
							continue;
						case 12:
							if (this.CharacterFormat.Font == null)
							{
								num2 = 9;
								continue;
							}
							goto IL_021F;
						case 13:
							if (base.OwnerParagraph != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_008F;
						case 14:
							text = this.Text.TrimEnd(new char[0]);
							num2 = 6;
							continue;
						}
						break;
						IL_008F:
						num2 = 12;
						continue;
						IL_00B4:
						num2 = 0;
					}
				}
				IL_008A:
				SizeF sizeF = dc.ᜀ(this, ClipboardData.b("䙧", num));
				sizeF.Width = 0f;
				return sizeF;
				IL_0163:
				return default(SizeF);
				IL_021F:
				return dc.ᜀ(this, text);
			}
			}
		}

		// Token: 0x04003522 RID: 13602
		private new int ᜀ;

		// Token: 0x04003523 RID: 13603
		private new string ᜁ = string.Empty;

		// Token: 0x04003524 RID: 13604
		private bool ᜂ;

		// Token: 0x04003525 RID: 13605
		internal string ᜃ = string.Empty;

		// Token: 0x04003526 RID: 13606
		internal new bool ᜄ;

		// Token: 0x04003527 RID: 13607
		private bool? ᜅ;

		// Token: 0x04003528 RID: 13608
		[CompilerGenerated]
		private Paragraph ᜆ;

		// Token: 0x0200050F RID: 1295
		internal new class ᜀ : sprḈ
		{
			// Token: 0x06004299 RID: 17049 RVA: 0x003E8A68 File Offset: 0x003E7A68
			public ᜀ(TextRange A_0)
			{
				int num = 2;
				base..ctor(ChildrenLayoutDirection.Horizontal);
				A_0.Text = string.Empty;
				float num2;
				if (A_0.Owner.Owner.Owner is Section)
				{
					num2 = (A_0.Owner.Owner.Owner as Section).PageSetup.Margins.Left;
				}
				else
				{
					num2 = A_0.Document.LastSection.PageSetup.Margins.Left;
				}
				num2 = ((num2 != -0.05f) ? num2 : 0f);
				this.ᜀ = (double)A_0.Owner.Document.LastSection.PageSetup.DefaultTabWidth;
				this.ᜂ = (double)num2;
				Paragraph ownerParagraph = A_0.OwnerParagraph;
				if (ownerParagraph.IsInCell)
				{
					num2 = ((ownerParagraph.OwnerTextBody as TableCell).ᜀ as spr\u2032).ᜍ();
				}
				ParagraphFormat paragraphFormat = ownerParagraph.Format;
				IParagraphStyle paragraphStyle = ownerParagraph.GetStyle();
				if (paragraphStyle == null)
				{
					paragraphStyle = A_0.Document.Styles.FindByName(ClipboardData.b("♧թṫ\u036dᅯṱ", num), StyleType.ParagraphStyle) as IParagraphStyle;
					if (paragraphStyle == null)
					{
						paragraphStyle = (ParagraphStyle)Style.CreateBuiltinStyle(BuiltinStyle.Normal, A_0.Document);
					}
				}
				if (paragraphStyle.ParagraphFormat.Tabs.Count > 0)
				{
					paragraphFormat = ownerParagraph.GetStyle().ParagraphFormat;
				}
				float num3 = 20f;
				int i = 0;
				int count = paragraphFormat.Tabs.Count;
				while (i < count)
				{
					Tab tab = paragraphFormat.Tabs[i];
					if (tab.Position != 0f || tab.DeletePosition == 0f)
					{
						base.ᜀ(((tab.Position != 0f) ? tab.Position : (tab.DeletePosition / num3)) + num2, (Spire.Layouting.TabJustification)tab.Justification, (Spire.Layouting.TabLeader)tab.TabLeader);
					}
					i++;
				}
				paragraphFormat = ownerParagraph.Format;
				int j = 0;
				int count2 = paragraphFormat.Tabs.Count;
				while (j < count2)
				{
					Tab tab = paragraphFormat.Tabs[j];
					bool flag = false;
					bool flag2 = false;
					int num4 = 0;
					if (this.ᜁ.Count != 0)
					{
						for (int k = 0; k < this.ᜁ.Count; k++)
						{
							if (Math.Truncate((double)this.ᜁ[k].ᜂ()) == Math.Truncate((double)(tab.Position + num2)))
							{
								flag = true;
								num4 = k;
								break;
							}
							if (Math.Truncate((double)this.ᜁ[k].ᜂ()) == Math.Truncate((double)(tab.DeletePosition / num3 + num2)))
							{
								flag2 = true;
								num4 = k;
								break;
							}
						}
					}
					if ((tab.Position != 0f || tab.DeletePosition == 0f) && !flag2 && !flag)
					{
						base.ᜀ(((tab.Position != 0f) ? tab.Position : (tab.DeletePosition / num3)) + num2, (Spire.Layouting.TabJustification)tab.Justification, (Spire.Layouting.TabLeader)tab.TabLeader);
					}
					else if (flag2)
					{
						this.ᜁ.RemoveAt(num4);
					}
					else if (flag)
					{
						this.ᜁ[num4].ᜀ((Spire.Layouting.TabJustification)tab.Justification);
						this.ᜁ[num4].ᜀ(((tab.Position != 0f) ? tab.Position : (tab.DeletePosition / num3)) + num2);
						this.ᜁ[num4].ᜀ((Spire.Layouting.TabLeader)tab.TabLeader);
					}
					j++;
				}
			}
		}
	}
}
