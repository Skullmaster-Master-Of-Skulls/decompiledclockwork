using System;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Tags;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc
{
	// Token: 0x02000D95 RID: 3477
	public class MonochromeInputRestrictedProfile : RestrictedICCProfile
	{
		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x06006842 RID: 26690 RVA: 0x00547E78 File Offset: 0x00546E78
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
				return 0;
			}
		}

		// Token: 0x06006843 RID: 26691 RVA: 0x00547EB4 File Offset: 0x00546EB4
		public new static RestrictedICCProfile createInstance(ICCCurveType c)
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
			return new MonochromeInputRestrictedProfile(c);
		}

		// Token: 0x06006844 RID: 26692 RVA: 0x00547EF8 File Offset: 0x00546EF8
		private MonochromeInputRestrictedProfile(ICCCurveType A_0)
			: base(A_0)
		{
		}

		// Token: 0x06006845 RID: 26693 RVA: 0x00547F0C File Offset: 0x00546F0C
		public override string ToString()
		{
			int num = 2;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			StringBuilder stringBuilder = new StringBuilder(PdfNamedAction.b("쵿\ued81\uea83\ue985\ueb87\ue289ﺋ\ue18dﶏ\uf791뒓\udf95\uf697\uea99\ue99b\uea9d肟\uf0a1솣향\udca7\ud8a9얫춭쒯ힱ킳隵\uf1b7惡ﾻ麽낿냁ꯃꃅꇇꛉ꧋", num) + RestrictedICCProfile.eol);
			stringBuilder.Append(PdfNamedAction.b("\uf47f\uf081\ue783\udd85쾇\ud889춋힍춏ꢑ", num) + RestrictedICCProfile.eol).Append(this.trc[RestrictedICCProfile.GRAY]).Append(RestrictedICCProfile.eol);
			return stringBuilder.ToString();
		}
	}
}
