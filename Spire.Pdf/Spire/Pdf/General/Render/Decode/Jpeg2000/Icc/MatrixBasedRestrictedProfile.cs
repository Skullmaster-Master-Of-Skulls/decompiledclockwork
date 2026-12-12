using System;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Tags;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc
{
	// Token: 0x02000D93 RID: 3475
	public class MatrixBasedRestrictedProfile : RestrictedICCProfile
	{
		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x0600683C RID: 26684 RVA: 0x00547BC4 File Offset: 0x00546BC4
		public override int Type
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
				return 1;
			}
		}

		// Token: 0x0600683D RID: 26685 RVA: 0x00547C00 File Offset: 0x00546C00
		public new static RestrictedICCProfile createInstance(ICCCurveType rcurve, ICCCurveType gcurve, ICCCurveType bcurve, ICCXYZType rcolorant, ICCXYZType gcolorant, ICCXYZType bcolorant)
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
			return new MatrixBasedRestrictedProfile(rcurve, gcurve, bcurve, rcolorant, gcolorant, bcolorant);
		}

		// Token: 0x0600683E RID: 26686 RVA: 0x00547C48 File Offset: 0x00546C48
		protected internal MatrixBasedRestrictedProfile(ICCCurveType rcurve, ICCCurveType gcurve, ICCCurveType bcurve, ICCXYZType rcolorant, ICCXYZType gcolorant, ICCXYZType bcolorant)
			: base(rcurve, gcurve, bcurve, rcolorant, gcolorant, bcolorant)
		{
		}

		// Token: 0x0600683F RID: 26687 RVA: 0x00547C64 File Offset: 0x00546C64
		public override string ToString()
		{
			int num = 0;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			StringBuilder stringBuilder = new StringBuilder(PdfNamedAction.b("╽쵿\ue381\uf083\uf485\ue187\uf289ꆋ첍\uf18f\ue191\uf193\uf295뢗펙\uf29b\uee9d햟횡蒣\uf4a5춧\ud9a9\ud8ab\udcad\ud9af톱삳펵\udcb7骹\uf5bbﶽ莿\ue2c1듃듅Ꟈ곉ꗋꋍ뗏", num)).Append(RestrictedICCProfile.eol);
			stringBuilder.Append(PdfNamedAction.b("\u0a7d\uf27f\ue181\udf83풅춇캉톋뒍", num)).Append(RestrictedICCProfile.eol).Append(this.trc[RestrictedICCProfile.RED])
				.Append(RestrictedICCProfile.eol);
			stringBuilder.Append(PdfNamedAction.b("\u0a7d\uf27f\ue181\udf83풅춇캉톋뒍", num)).Append(RestrictedICCProfile.eol).Append(this.trc[RestrictedICCProfile.GREEN])
				.Append(RestrictedICCProfile.eol);
			stringBuilder.Append(PdfNamedAction.b("\u0a7d\uf27f\ue181\udf83풅춇캉톋뒍", num)).Append(RestrictedICCProfile.eol).Append(this.trc[RestrictedICCProfile.BLUE])
				.Append(RestrictedICCProfile.eol);
			stringBuilder.Append(PdfNamedAction.b("ⱽ\ue57f\ue681ꒃ\ue585\ue787\ue689\ue38bﲍ\uf18fﲑ\ue093겕뢗몙", num)).Append(this.colorant[RestrictedICCProfile.RED]).Append(RestrictedICCProfile.eol);
			stringBuilder.Append(PdfNamedAction.b("ⱽ\ue57f\ue681ꒃ\ue585\ue787\ue689\ue38bﲍ\uf18fﲑ\ue093겕뢗몙", num)).Append(this.colorant[RestrictedICCProfile.GREEN]).Append(RestrictedICCProfile.eol);
			stringBuilder.Append(PdfNamedAction.b("ⱽ\ue57f\ue681ꒃ\ue585\ue787\ue689\ue38bﲍ\uf18fﲑ\ue093겕뢗몙", num)).Append(this.colorant[RestrictedICCProfile.BLUE]).Append(RestrictedICCProfile.eol);
			return stringBuilder.Append(PdfNamedAction.b("⍽", num)).ToString();
		}
	}
}
