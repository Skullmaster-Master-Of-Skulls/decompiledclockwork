using System;
using Spire.Pdf.Actions;
using Spire.Pdf.Security;

namespace Spire.Pdf.Widget
{
	/// <summary>
	/// Represents the signature field of an existing PDF document`s form.
	/// </summary>
	// Token: 0x0200008D RID: 141
	public class PdfSignatureFieldWidget : PdfStyledFieldWidget
	{
		// Token: 0x060004C3 RID: 1219 RVA: 0x0008F844 File Offset: 0x0008E844
		internal PdfSignatureFieldWidget(spr\u1C3E A_0, spr\u202B A_1)
		{
			int num = 6;
			base..ctor(A_0, A_1);
			if (A_0.ᜆ(PdfNamedAction.b("튃", num)))
			{
				this.ᜀ(A_0.ᜈ(PdfNamedAction.b("튃", num)));
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x0008F898 File Offset: 0x0008E898
		// (set) Token: 0x060004C5 RID: 1221 RVA: 0x0008F8DC File Offset: 0x0008E8DC
		public PdfSignature Signature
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
				return this.ᜀ;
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
				base.Changed = true;
			}
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x0008F928 File Offset: 0x0008E928
		private new void ᜀ(spr\u23E2 A_0)
		{
			int num = 0;
			int num2 = 4;
			for (;;)
			{
				spr\u1C3E spr_u1C3E;
				switch (num2)
				{
				case 0:
					if (spr_u1C3E.ᜆ(PdfNamedAction.b("ⱽ\ue57f\ue381\uf783\ue985\ue687", num)))
					{
						num2 = 9;
						continue;
					}
					goto IL_009E;
				case 1:
					goto IL_009E;
				case 2:
					num2 = 0;
					continue;
				case 3:
					this.ᜀ.LocationInfo = (spr_u1C3E.ᜈ(PdfNamedAction.b("㉽\uef7f\ue181\ue583\uf285\ue187\ue589\ue28b", num)) as sprᡧ).ᜋ();
					num2 = 11;
					continue;
				case 5:
					spr_u1C3E = (spr\u1C3E)(A_0 as spr\u1736).ᜅ();
					this.ᜀ = new PdfSignature();
					num2 = 12;
					continue;
				case 6:
					if (true)
					{
					}
					if (spr_u1C3E.ᜆ(PdfNamedAction.b("㵽\uef7f\uec81\uf083\ue785\ueb87ﺉ얋\ue08d\uf68f\ufd91", num)))
					{
						num2 = 7;
						continue;
					}
					return;
				case 7:
					this.ᜀ.ContactInfo = (spr_u1C3E.ᜈ(PdfNamedAction.b("㵽\uef7f\uec81\uf083\ue785\ueb87ﺉ얋\ue08d\uf68f\ufd91", num)) as sprᡧ).ᜋ();
					num2 = 10;
					continue;
				case 8:
					if (spr_u1C3E.ᜆ(PdfNamedAction.b("㉽\uef7f\ue181\ue583\uf285\ue187\ue589\ue28b", num)))
					{
						num2 = 3;
						continue;
					}
					goto IL_019C;
				case 9:
					goto IL_01D5;
				case 10:
					return;
				case 11:
					goto IL_019C;
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01D5;
					default:
						if (false)
						{
						}
						if (spr_u1C3E != null)
						{
							num2 = 2;
							continue;
						}
						return;
					}
					break;
				}
				if (A_0 is spr\u1736)
				{
					num2 = 5;
					continue;
				}
				break;
				IL_009E:
				num2 = 8;
				continue;
				IL_019C:
				num2 = 6;
				continue;
				IL_01D5:
				this.ᜀ.Reason = (spr_u1C3E.ᜈ(PdfNamedAction.b("ⱽ\ue57f\ue381\uf783\ue985\ue687", num)) as sprᡧ).ᜋ();
				num2 = 1;
			}
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x0008FB44 File Offset: 0x0008EB44
		internal override void BeginSave()
		{
			int num = 4;
			for (;;)
			{
				IL_0039:
				base.BeginSave();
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
							goto IL_0059;
						case 1:
							if (this.ᜀ != null)
							{
								num2 = 0;
								continue;
							}
							return;
						case 2:
							return;
						}
						goto IL_0039;
					}
					IL_0059:
					spr\u243E spr_u243E = new spr\u243E(base.CrossTable.ᜍ(), this.ᜀ, this.ᜀ.Certificate);
					base.Dictionary.ᜀ(PdfNamedAction.b("풁", num), new spr\u1736(spr_u243E));
					if (true)
					{
					}
					num2 = 2;
				}
			}
		}

		// Token: 0x04000544 RID: 1348
		private bool \u2593\u0081\u009B\u0096;

		// Token: 0x04000545 RID: 1349
		private byte[] \u25D9\u00A6\u00AB\u00AB;

		// Token: 0x04000546 RID: 1350
		private long \u25D8\u007F\u008C\u0099;

		// Token: 0x04000547 RID: 1351
		private int \u2460\u00A5\u0098\u009B;

		// Token: 0x04000548 RID: 1352
		private new PdfSignature ᜀ;
	}
}
