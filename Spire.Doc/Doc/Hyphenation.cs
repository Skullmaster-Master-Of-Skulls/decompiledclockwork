using System;
using Spire.CompoundFile.Doc;

namespace Spire.Doc
{
	/// <summary>
	/// Class represents Hyphenation settings of the document.
	/// </summary>
	// Token: 0x020000F5 RID: 245
	public class Hyphenation
	{
		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x00040BCC File Offset: 0x0003FBCC
		// (set) Token: 0x060005FD RID: 1533 RVA: 0x00040C14 File Offset: 0x0003FC14
		public bool AutoHyphenation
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
				return this.ᜀ.ᜈ();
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
				this.ᜀ.ᜄ(value);
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x00040C5C File Offset: 0x0003FC5C
		// (set) Token: 0x060005FF RID: 1535 RVA: 0x00040CA4 File Offset: 0x0003FCA4
		public bool HyphenateCaps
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
				return this.ᜀ.ᜂ();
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
				this.ᜀ.ᜂ(value);
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000600 RID: 1536 RVA: 0x00040CEC File Offset: 0x0003FCEC
		// (set) Token: 0x06000601 RID: 1537 RVA: 0x00040D3C File Offset: 0x0003FD3C
		public float HyphenationZone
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
				return (float)this.ᜀ.ᜀ() / 20f;
			}
			set
			{
				int num = 4;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 3;
						continue;
					case 2:
						goto IL_0052;
					case 3:
						IL_008A:
						if (value > 1584f)
						{
							num2 = 2;
							continue;
						}
						goto IL_009F;
					}
					if ((double)value >= 0.05)
					{
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					IL_0052:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008A;
					default:
						goto IL_0068;
					}
				}
				IL_0068:
				if (false)
				{
				}
				throw new ArgumentOutOfRangeException(ClipboardData.b("≩ᕫṭᡯ\u1771\u1a73\u1775౷፹፻ၽꁿ\uf881\ueb83\ue885\ued87ꪉ\ue18bﮍ\ue38f\ue691뒓\uf495ﶗ몙ﺛﮝ풟햡솣쎥욧誩鲫肭肯螱钳욵첷骹\uddbb킽꒿\ue2c1\uf5c3\uf3c5\uf0c7ﻉ\ueccb뻍\ua4cfﳑ", num));
				IL_009F:
				this.ᜀ.ᜃ((int)(value * 20f));
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000602 RID: 1538 RVA: 0x00040DFC File Offset: 0x0003FDFC
		// (set) Token: 0x06000603 RID: 1539 RVA: 0x00040E44 File Offset: 0x0003FE44
		public int ConsecutiveHyphensLimit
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
				return this.ᜀ.ᜡ();
			}
			set
			{
				int num = 9;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0037;
					case 1:
						IL_0081:
						if (value > 32767)
						{
							num2 = 0;
							continue;
						}
						goto IL_0093;
					case 3:
						num2 = 1;
						continue;
					}
					if (value >= 0)
					{
						num2 = 3;
						continue;
					}
					IL_0037:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0081;
					default:
						goto IL_0057;
					}
				}
				IL_0057:
				if (true)
				{
				}
				if (false)
				{
				}
				throw new ArgumentOutOfRangeException(ClipboardData.b("ⱮṰᵲٴቶ\u1a78\u0e7aॼᙾ\uf780\ue682ꖄ\uef86\uf088ﮊ\ue58c\uea8eﾐ\ue092떔ﮖ\uf098\uf69a\uf49c\ueb9e膠캢키풦\udda8讪쾬쪮醰톲킴쎶캸\udeba\ud8bc톾\ue1c0\uf3c2\ue5c4ꛆꟈ꿊\uedccﳎ\ue3d0\ue4d2\ue3d4\ue0d6\uf7d8", num));
				IL_0093:
				this.ᜀ.ᜂ(value);
			}
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x00040EF0 File Offset: 0x0003FEF0
		internal Hyphenation(spr\u202E A_0)
		{
			this.ᜀ = A_0;
		}

		// Token: 0x04000D92 RID: 3474
		private long \u2593\u00AC\u00A5\u0080;

		// Token: 0x04000D93 RID: 3475
		private byte \u2593\u00A1\u0095\u0092;

		// Token: 0x04000D94 RID: 3476
		private float[] \u25D9\u008A\u008B\u009D;

		// Token: 0x04000D95 RID: 3477
		private spr\u202E ᜀ;
	}
}
