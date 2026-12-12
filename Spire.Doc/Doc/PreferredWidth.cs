using System;
using Spire.CompoundFile.Doc;

namespace Spire.Doc
{
	/// <summary>
	/// An PreferredWidth class that specifies the preferred total width of the table
	/// of which this row is a part.
	/// </summary>
	// Token: 0x020000E3 RID: 227
	public class PreferredWidth
	{
		// Token: 0x0600035A RID: 858 RVA: 0x000269E0 File Offset: 0x000259E0
		static PreferredWidth()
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
			PreferredWidth.ᜁ = new PreferredWidth(WidthType.Auto, 0);
			PreferredWidth.ᜂ = new PreferredWidth(WidthType.None, 0);
		}

		/// <summary>
		/// Create a new PreferredWidth object
		/// </summary>
		/// <param name="type">A enum element from WidthType that specifies the units of measurement for the Value.
		///     if type is Auto or None, the value must be 0,
		///     if type is Percentage, the value must be non-negative and less than or equal to 600,
		///     if type is Twip, the value must be non-negative and and less than or equal to 31,680 (22 inches).
		/// </param>
		/// <param name="value">An short value that specifies the preferred width</param>
		// Token: 0x0600035B RID: 859 RVA: 0x00026A34 File Offset: 0x00025A34
		public PreferredWidth(WidthType type, short value)
		{
			int num = 16;
			this.ᜄ = WidthType.Auto;
			base..ctor();
			switch (type)
			{
			case WidthType.None:
			case WidthType.Auto:
				if (value != 0)
				{
					string text = string.Format(ClipboardData.b("ⅵၷόቻ幽\uf47f\uea81\ue183ꚅﲇ\uf389ﲋ\ueb8d낏ﮑ\ue793뚕\ue397ꪙ\ue19b늝肟횡첣쎥袧\udca9춫슭얯ힱ钳\udbb5춷즹좻麽ꊿꟁ\ue4c3\uf6c5", num), type);
					throw new ArgumentException(text, ClipboardData.b("u\u1977ᙹॻ᭽", num));
				}
				break;
			case WidthType.Percentage:
			{
				if (value >= 0)
				{
					if (value <= 600)
					{
						break;
					}
				}
				string text2 = string.Format(ClipboardData.b("ⅵၷόቻ幽\uf47f\uea81\ue183ꚅﲇ\uf389ﲋ\ueb8d낏ﮑ\ue793뚕\ue397ꪙ\ue19b늝肟횡첣쎥袧\udca9춫슭얯ힱ钳\udbb5춷즹좻麽ꊿꟁ\ue4c3\ua8c5Ꟈ\ua4c9\ue1cbꃍ뗏뗑뗓ꋕ뇗곙맛ﻝ臟賡胣웥蓧迩鿫鷭탯蛱鳳韵雷\udaf9鏻賽\u20ff朁甃猅椇昉Ⰻ稍缏㈑∓☕⠗", num), type);
				throw new ArgumentException(text2, ClipboardData.b("u\u1977ᙹॻ᭽", num));
			}
			case WidthType.Twip:
			{
				if (value >= 0)
				{
					if (value <= 31680)
					{
						break;
					}
				}
				string text3 = string.Format(ClipboardData.b("ⅵၷόቻ幽\uf47f\uea81\ue183ꚅﲇ\uf389ﲋ\ueb8d낏ﮑ\ue793뚕\ue397ꪙ\ue19b늝肟횡첣쎥袧\udca9춫슭얯ힱ钳\udbb5춷즹좻麽ꊿꟁ\ue4c3\ua8c5Ꟈ\ua4c9\ue1cbꃍ뗏뗑뗓ꋕ뇗곙맛ﻝ臟賡胣웥觧蓩裫컭鳯韱蟳藵\ud8f7軹铻鿽滿∁欃琅⠇漉紋笍焏縑㐓戕眗㨙⼛⼝టᐡᰣᘥ", num), type);
				throw new ArgumentException(text3, ClipboardData.b("u\u1977ᙹॻ᭽", num));
			}
			}
			this.ᜄ = type;
			this.ᜃ = value;
		}

		/// <summary>
		/// An short value that specifies the preferred width
		/// </summary>
		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600035C RID: 860 RVA: 0x00026B44 File Offset: 0x00025B44
		public short Value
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

		/// <summary>
		/// A enum element from WidthType that specifies the units of measurement for the Value.
		/// </summary>
		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600035D RID: 861 RVA: 0x00026B88 File Offset: 0x00025B88
		public WidthType Type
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
				return this.ᜄ;
			}
		}

		/// <summary>
		/// Get an instance of PreferredWidth, this instance indicates
		/// thie preferred width is auto.
		/// </summary>
		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600035E RID: 862 RVA: 0x00026BCC File Offset: 0x00025BCC
		public static PreferredWidth Auto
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
				return PreferredWidth.ᜁ;
			}
		}

		/// <summary>
		/// Get an instance of PreferredWidth, this instance indicates
		/// thie preferred width is not specified.
		/// </summary>
		// Token: 0x1700012B RID: 299
		// (get) Token: 0x0600035F RID: 863 RVA: 0x00026C0C File Offset: 0x00025C0C
		public static PreferredWidth None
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
				return PreferredWidth.None;
			}
		}

		// Token: 0x04000CB9 RID: 3257
		internal const int ᜀ = 50;

		// Token: 0x04000CBA RID: 3258
		private long[] \u2460\u0091\u0095\u00AD;

		// Token: 0x04000CBB RID: 3259
		private float \u2460\u00A2\u00A1\u008C;

		// Token: 0x04000CBC RID: 3260
		private string[] \u2460\u00AC\u009E\u00A0;

		// Token: 0x04000CBD RID: 3261
		private byte[] \u2609\u008F\u008F\u00A4;

		// Token: 0x04000CBE RID: 3262
		private bool[] \u25D8\u007F\u00A2\u0086;

		// Token: 0x04000CBF RID: 3263
		private static PreferredWidth ᜁ;

		// Token: 0x04000CC0 RID: 3264
		private static PreferredWidth ᜂ;

		// Token: 0x04000CC1 RID: 3265
		private short ᜃ;

		// Token: 0x04000CC2 RID: 3266
		private WidthType ᜄ;
	}
}
