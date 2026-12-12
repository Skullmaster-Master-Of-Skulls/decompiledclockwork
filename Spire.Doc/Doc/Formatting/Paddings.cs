using System;
using Spire.CompoundFile.Doc;
using Spire.Doc.Interface;

namespace Spire.Doc.Formatting
{
	// Token: 0x0200046E RID: 1134
	public class Paddings : FormatBase
	{
		/// <summary>
		/// Gets/ sets left padding.
		/// </summary>
		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06003E27 RID: 15911 RVA: 0x00399108 File Offset: 0x00398108
		// (set) Token: 0x06003E28 RID: 15912 RVA: 0x00399150 File Offset: 0x00398150
		public float Left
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
				return (float)base[1];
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
				base[1] = value;
			}
		}

		/// <summary>
		/// Gets/ sets top padding.
		/// </summary>
		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06003E29 RID: 15913 RVA: 0x00399198 File Offset: 0x00398198
		// (set) Token: 0x06003E2A RID: 15914 RVA: 0x003991E0 File Offset: 0x003981E0
		public float Top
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
				return (float)base[2];
			}
			set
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
				base[2] = value;
			}
		}

		/// <summary>
		/// Gets/ sets right padding.
		/// </summary>
		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06003E2B RID: 15915 RVA: 0x00399228 File Offset: 0x00398228
		// (set) Token: 0x06003E2C RID: 15916 RVA: 0x00399270 File Offset: 0x00398270
		public float Right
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
				return (float)base[4];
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
				base[4] = value;
			}
		}

		/// <summary>
		/// Gets/ sets bottom padding.
		/// </summary>
		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06003E2D RID: 15917 RVA: 0x003992B8 File Offset: 0x003982B8
		// (set) Token: 0x06003E2E RID: 15918 RVA: 0x00399300 File Offset: 0x00398300
		public float Bottom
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
				return (float)base[3];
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
				base[3] = value;
			}
		}

		/// <summary>
		/// Sets all paddings.
		/// </summary>
		// Token: 0x170002F7 RID: 759
		// (set) Token: 0x06003E2F RID: 15919 RVA: 0x00399348 File Offset: 0x00398348
		public float All
		{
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
				this.Bottom = value;
				this.Top = value;
				this.Right = value;
				this.Left = value;
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06003E30 RID: 15920 RVA: 0x003993A8 File Offset: 0x003983A8
		internal bool IsEmpty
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
				this.ᜀ();
				return this.ᜀ;
			}
		}

		// Token: 0x06003E31 RID: 15921 RVA: 0x003993F0 File Offset: 0x003983F0
		internal Paddings(FormatBase A_0, int A_1)
			: base(A_0, A_1)
		{
		}

		// Token: 0x06003E32 RID: 15922 RVA: 0x0039940C File Offset: 0x0039840C
		internal Paddings()
		{
		}

		// Token: 0x06003E33 RID: 15923 RVA: 0x00399428 File Offset: 0x00398428
		private void ᜀ()
		{
			int num = 6;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					this.ᜀ = true;
					num = 7;
					continue;
				case 1:
					this.ᜀ = true;
					goto IL_0073;
				case 2:
					if (this.Top == 0f)
					{
						num = 4;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0073;
					default:
						goto IL_00DC;
					}
					break;
				case 3:
					goto IL_0117;
				case 4:
					this.ᜀ = true;
					num = 5;
					continue;
				case 5:
					if (this.Bottom == 0f)
					{
						num = 3;
						continue;
					}
					goto IL_005C;
				case 7:
					if (this.Right == 0f)
					{
						num = 1;
						continue;
					}
					goto IL_0092;
				}
				if (this.Left == 0f)
				{
					num = 0;
					continue;
				}
				goto IL_011C;
				IL_0073:
				num = 2;
			}
			IL_005C:
			this.ᜀ = false;
			return;
			IL_0092:
			this.ᜀ = false;
			return;
			IL_00DC:
			if (false)
			{
			}
			this.ᜀ = false;
			return;
			IL_0117:
			this.ᜀ = true;
			return;
			IL_011C:
			this.ᜀ = false;
		}

		// Token: 0x06003E34 RID: 15924 RVA: 0x00399558 File Offset: 0x00398558
		internal void ᜀ(Paddings A_0)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_007A;
				case 2:
					this.Left = A_0.Left;
					this.Right = A_0.Right;
					this.Top = A_0.Top;
					this.Bottom = A_0.Bottom;
					num = 0;
					continue;
				}
				goto IL_001C;
				IL_002C:
				num = 2;
				continue;
				IL_001C:
				if (true)
				{
				}
				if (!A_0.IsDefault)
				{
					goto IL_002C;
				}
				IL_007A:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_002C;
				default:
					goto IL_0090;
				}
			}
			IL_0090:
			if (false)
			{
			}
		}

		// Token: 0x06003E35 RID: 15925 RVA: 0x003995FC File Offset: 0x003985FC
		protected override object GetDefValue(int key)
		{
			int num = 1;
			for (;;)
			{
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						switch (key)
						{
						case 1:
							goto IL_00A5;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_004F;
							default:
								goto IL_0067;
							}
							break;
						case 3:
							goto IL_009A;
						case 4:
							goto IL_0082;
						default:
							num2 = 2;
							continue;
						}
						break;
					case 1:
						goto IL_0098;
					case 2:
						goto IL_004F;
					}
					break;
					IL_004F:
					num2 = 1;
				}
			}
			IL_0067:
			if (false)
			{
			}
			return 0f;
			IL_0082:
			return 0f;
			IL_0098:
			throw new ArgumentException(ClipboardData.b("౦౨ቪ䵬ݮၰr啴Ṷ\u1778ൺᱼ\u137e\ue880\ue782ꖄ\uf186\ue888\ue78a\uf88c\uea8e", num));
			IL_009A:
			return 0f;
			IL_00A5:
			return 0f;
		}

		// Token: 0x06003E36 RID: 15926 RVA: 0x003996CC File Offset: 0x003986CC
		protected override void InitXDLSHolder()
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					base.XDLSHolder.SkipMe = true;
					num = 1;
					continue;
				case 1:
					goto IL_0056;
				}
				goto IL_001C;
				IL_002C:
				num = 0;
				continue;
				IL_001C:
				if (true)
				{
				}
				if (base.IsDefault)
				{
					goto IL_002C;
				}
				IL_0056:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_002C;
				default:
					goto IL_006C;
				}
			}
			IL_006C:
			if (false)
			{
			}
		}

		// Token: 0x06003E37 RID: 15927 RVA: 0x0039974C File Offset: 0x0039874C
		protected override void WriteXmlAttributes(IXDLSAttributeWriter writer)
		{
			int num = 6;
			for (;;)
			{
				base.WriteXmlAttributes(writer);
				int num2 = 11;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00D5;
					case 1:
						writer.WriteValue(ClipboardData.b("㡫ŭo", num), this.Top);
						num2 = 8;
						continue;
					case 2:
						goto IL_008D;
					case 3:
						writer.WriteValue(ClipboardData.b("\u2e6bŭѯٱ\u1b73᭵", num), this.Bottom);
						num2 = 10;
						continue;
					case 4:
						writer.WriteValue(ClipboardData.b("\u206b୭ᙯٱ", num), this.Left);
						num2 = 0;
						continue;
					case 5:
						if (base.HasKey(2))
						{
							num2 = 1;
							continue;
						}
						return;
					case 6:
						writer.WriteValue(ClipboardData.b("㹫ݭᝯ\u1a71s", num), this.Right);
						num2 = 2;
						continue;
					case 7:
						if (base.HasKey(4))
						{
							num2 = 6;
							continue;
						}
						goto IL_008D;
					case 8:
						return;
					case 9:
						if (!base.HasKey(3))
						{
							goto IL_014E;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0088;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 10:
						goto IL_0088;
					case 11:
						if (base.HasKey(1))
						{
							num2 = 4;
							continue;
						}
						goto IL_00D5;
					}
					break;
					IL_008D:
					num2 = 9;
					continue;
					IL_00D5:
					num2 = 7;
					continue;
					IL_014E:
					num2 = 5;
					continue;
					IL_0088:
					goto IL_014E;
				}
			}
		}

		// Token: 0x06003E38 RID: 15928 RVA: 0x003998F4 File Offset: 0x003988F4
		protected override void ReadXmlAttributes(IXDLSAttributeReader reader)
		{
			int num = 19;
			for (;;)
			{
				if (true)
				{
				}
				base.ReadXmlAttributes(reader);
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00A8;
					case 1:
						this.Bottom = reader.ReadFloat(ClipboardData.b("㭸ᑺॼ\u0b7e\uee80\uee82", num));
						num2 = 10;
						continue;
					case 2:
						if (reader.HasAttribute(ClipboardData.b("\u2d78ᑺർ", num)))
						{
							num2 = 11;
							continue;
						}
						return;
					case 3:
						if (reader.HasAttribute(ClipboardData.b("⭸ቺ\u1a7c\u177e\uf580", num)))
						{
							num2 = 6;
							continue;
						}
						goto IL_00A8;
					case 4:
						if (reader.HasAttribute(ClipboardData.b("㕸Ṻ᭼\u0b7e", num)))
						{
							num2 = 7;
							continue;
						}
						goto IL_00F5;
					case 5:
						goto IL_00F5;
					case 6:
						this.Right = reader.ReadFloat(ClipboardData.b("⭸ቺ\u1a7c\u177e\uf580", num));
						num2 = 0;
						continue;
					case 7:
						this.Left = reader.ReadFloat(ClipboardData.b("㕸Ṻ᭼\u0b7e", num));
						num2 = 5;
						continue;
					case 8:
						if (!reader.HasAttribute(ClipboardData.b("㭸ᑺॼ\u0b7e\uee80\uee82", num)))
						{
							goto IL_0184;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A3;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					case 9:
						return;
					case 10:
						goto IL_00A3;
					case 11:
						this.Top = reader.ReadFloat(ClipboardData.b("\u2d78ᑺർ", num));
						num2 = 9;
						continue;
					}
					break;
					IL_00A8:
					num2 = 8;
					continue;
					IL_00F5:
					num2 = 3;
					continue;
					IL_0184:
					num2 = 2;
					continue;
					IL_00A3:
					goto IL_0184;
				}
			}
		}

		// Token: 0x06003E39 RID: 15929 RVA: 0x00399AE0 File Offset: 0x00398AE0
		protected override void OnChange(FormatBase format, int propertyKey)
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
			base.OnChange(format, propertyKey);
		}

		// Token: 0x04002D72 RID: 11634
		private bool \u2609\u0087\u009A\u0098;

		/// <summary>
		/// Constant value for left key.
		/// </summary>
		// Token: 0x04002D73 RID: 11635
		public const int LeftKey = 1;

		/// <summary>
		/// Constant value for top key.
		/// </summary>
		// Token: 0x04002D74 RID: 11636
		public const int TopKey = 2;

		// Token: 0x04002D75 RID: 11637
		private int \u25D8\u00A2\u00B0\u007F;

		/// <summary>
		/// Constant value for bottom key.
		/// </summary>
		// Token: 0x04002D76 RID: 11638
		public const int BottomKey = 3;

		/// <summary>
		/// Constant value for right key.
		/// </summary>
		// Token: 0x04002D77 RID: 11639
		public const int RightKey = 4;

		// Token: 0x04002D78 RID: 11640
		private bool \u2609\u009D\u00AB\u008A;

		// Token: 0x04002D79 RID: 11641
		private int[] \u2593\u00A8\u00AE\u00A8;

		// Token: 0x04002D7A RID: 11642
		private new bool ᜀ = true;
	}
}
