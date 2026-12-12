using System;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the loaded file link annotation class.
	/// </summary>
	// Token: 0x020000D6 RID: 214
	public class PdfFileLinkAnnotationWidget : PdfStyledAnnotationWidget
	{
		/// <summary>
		///  Gets or sets the filename of the annotation.
		/// </summary>
		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000758 RID: 1880 RVA: 0x000A2AF0 File Offset: 0x000A1AF0
		// (set) Token: 0x06000759 RID: 1881 RVA: 0x000A2B34 File Offset: 0x000A1B34
		public string FileName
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
				return this.ᜀ();
			}
			set
			{
				int num = 19;
				for (;;)
				{
					spr\u1C3E spr_u1C3E = base.Dictionary;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								goto IL_0068;
							}
							break;
						case 1:
						{
							if (true)
							{
							}
							spr_u1C3E = this.ᜀ.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("킐", num))) as spr\u1C3E;
							spr\u1C3E spr_u1C3E2 = this.ᜀ.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("힐", num))) as spr\u1C3E;
							spr_u1C3E2.ᜂ(PdfNamedAction.b("힐", num), value);
							num2 = 4;
							continue;
						}
						case 2:
							if (base.Dictionary.ᜆ(PdfNamedAction.b("킐", num)))
							{
								num2 = 1;
								continue;
							}
							return;
						case 3:
							return;
						case 4:
						{
							spr\u1C3E spr_u1C3E2;
							if (spr_u1C3E2.ᜆ(PdfNamedAction.b("쒐햒", num)))
							{
								num2 = 5;
								continue;
							}
							goto IL_0068;
						}
						case 5:
						{
							spr\u1C3E spr_u1C3E2;
							spr_u1C3E2.ᜂ(PdfNamedAction.b("쒐햒", num), value);
							num2 = 0;
							continue;
						}
						}
						break;
						IL_0068:
						base.Dictionary.\u1718();
						num2 = 3;
					}
				}
			}
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x000A2CA4 File Offset: 0x000A1CA4
		private new string ᜀ()
		{
			int num = 18;
			switch (0)
			{
			default:
			{
				string text;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_008A:
					spr\u1C3E spr_u1C3E = this.ᜀ.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("톏", num))) as spr\u1C3E;
					spr\u1C3E spr_u1C3E2 = this.ᜀ.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("횏", num))) as spr\u1C3E;
					sprᡧ sprᡧ = spr_u1C3E2.ᜈ(PdfNamedAction.b("횏", num)) as sprᡧ;
					text = sprᡧ.ᜋ().ToString();
					if (true)
					{
					}
					num2 = 0;
					break;
				}
				default:
					if (false)
					{
					}
					goto IL_0052;
				}
				for (;;)
				{
					IL_003F:
					switch (num2)
					{
					case 0:
						return text;
					case 1:
						if (base.Dictionary.ᜆ(PdfNamedAction.b("톏", num)))
						{
							num2 = 2;
							continue;
						}
						return text;
					case 2:
						goto IL_0088;
					}
					goto IL_0052;
				}
				IL_0088:
				goto IL_008A;
				IL_0052:
				text = string.Empty;
				num2 = 1;
				goto IL_003F;
			}
			}
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x000A2DC8 File Offset: 0x000A1DC8
		internal PdfFileLinkAnnotationWidget(spr\u1C3E A_0, spr\u202B A_1, RectangleF A_2, string A_3)
		{
			int num = 5;
			base..ctor(A_0, A_1);
			if (A_3 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue582\uec84\ueb86\uec88\ue58a\uec8c\ue28e\uf490", num));
			}
			base.Dictionary = A_0;
			this.ᜀ = A_1;
			this.ᜁ = new PdfLaunchAction(A_3);
		}

		// Token: 0x040006F2 RID: 1778
		private bool \u25D9\u0080\u008E\u0097;

		// Token: 0x040006F3 RID: 1779
		private float[] \u25D9\u0090\u0098\u00AB;

		// Token: 0x040006F4 RID: 1780
		private new spr\u202B ᜀ;

		// Token: 0x040006F5 RID: 1781
		private long[] \u25D8\u0090\u0097\u0098;

		// Token: 0x040006F6 RID: 1782
		private bool[] \u25D9\u0097\u0085\u0081;

		// Token: 0x040006F7 RID: 1783
		private float[] \u25D9\u0092\u0099\u0098;

		// Token: 0x040006F8 RID: 1784
		private byte[] \u2593\u0086ª\u0094;

		// Token: 0x040006F9 RID: 1785
		private new PdfLaunchAction ᜁ;
	}
}
