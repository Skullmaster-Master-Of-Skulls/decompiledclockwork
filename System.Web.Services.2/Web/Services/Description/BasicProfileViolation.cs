using System;
using System.Collections.Specialized;
using System.Text;

namespace System.Web.Services.Description
{
	/// <summary>Represents a WSDL violation of the WSI Basic Profile version 1.1.</summary>
	// Token: 0x020000A2 RID: 162
	public class BasicProfileViolation
	{
		// Token: 0x060005BE RID: 1470 RVA: 0x00031B1C File Offset: 0x0002FD1C
		internal BasicProfileViolation(string normativeStatement)
			: this(normativeStatement, null)
		{
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x00031B28 File Offset: 0x0002FD28
		internal BasicProfileViolation(string normativeStatement, string element)
		{
			this.normativeStatement = normativeStatement;
			int num = normativeStatement.IndexOf(',');
			if (num >= 0)
			{
				normativeStatement = normativeStatement.Substring(0, num);
			}
			this.details = Res.GetString("HelpGeneratorServiceConformance" + normativeStatement);
			this.recommendation = Res.GetString("HelpGeneratorServiceConformance" + normativeStatement + "_r");
			if (element != null)
			{
				this.Elements.Add(element);
			}
			if (this.normativeStatement == "Rxxxx")
			{
				this.normativeStatement = Res.GetString("Rxxxx");
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.Services.WsiProfiles" /> object that specifies whether the Web service declares that it conforms to the WSI Basic Profile version 1.1.</summary>
		/// <returns>A <see cref="T:System.Web.Services.WsiProfiles" /> object that specifies whether the Web service declares that it conforms to the WSI Basic Profile version 1.1.</returns>
		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060005C0 RID: 1472 RVA: 0x00031BC3 File Offset: 0x0002FDC3
		public WsiProfiles Claims
		{
			get
			{
				return this.claims;
			}
		}

		/// <summary>Gets a <see cref="T:System.String" /> that provides a detailed description of the WSDL violation of the Basic Profile.</summary>
		/// <returns>A <see cref="T:System.String" /> that provides a detailed description of the WSDL violation of the Basic Profile.</returns>
		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060005C1 RID: 1473 RVA: 0x00031BCB File Offset: 0x0002FDCB
		public string Details
		{
			get
			{
				if (this.details == null)
				{
					return string.Empty;
				}
				return this.details;
			}
		}

		/// <summary>Represents WSDL elements that do not comply with the WSI Basic Profile version 1.1 specification.</summary>
		/// <returns>A <see cref="T:System.Collections.Specialized.StringCollection" /> that contains the WSDL elements that do not comply with the WSI Basic Profile version 1.1 specification.</returns>
		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060005C2 RID: 1474 RVA: 0x00031BE1 File Offset: 0x0002FDE1
		public StringCollection Elements
		{
			get
			{
				if (this.elements == null)
				{
					this.elements = new StringCollection();
				}
				return this.elements;
			}
		}

		/// <summary>Gets the identifier for the WSDL violation of the Basic Profile version 1.1 specification. </summary>
		/// <returns>A <see cref="T:System.String" /> that contains the identifier (For example, R2038) for the WSDL violation of the Basic Profile version 1.1 specification. </returns>
		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060005C3 RID: 1475 RVA: 0x00031BFC File Offset: 0x0002FDFC
		public string NormativeStatement
		{
			get
			{
				return this.normativeStatement;
			}
		}

		/// <summary>Gets a <see cref="T:System.String" /> object that describes the WSDL violation of the Basic Profile version 1.1 specification.</summary>
		/// <returns>The <see cref="T:System.String" /> object that describes the WSDL violation of the Basic Profile version 1.1 specification.</returns>
		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x00031C04 File Offset: 0x0002FE04
		public string Recommendation
		{
			get
			{
				return this.recommendation;
			}
		}

		/// <summary>Returns a <see cref="T:System.String" /> that comprises information from <see cref="P:System.Web.Services.Description.BasicProfileViolation.NormativeStatement" />, <see cref="P:System.Web.Services.Description.BasicProfileViolation.Details" />, and <see cref="P:System.Web.Services.Description.BasicProfileViolation.Elements" />.</summary>
		/// <returns>A <see cref="T:System.String" /> that comprises information from <see cref="P:System.Web.Services.Description.BasicProfileViolation.NormativeStatement" />, <see cref="P:System.Web.Services.Description.BasicProfileViolation.Details" />, and <see cref="P:System.Web.Services.Description.BasicProfileViolation.Elements" />.</returns>
		// Token: 0x060005C5 RID: 1477 RVA: 0x00031C0C File Offset: 0x0002FE0C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.normativeStatement);
			stringBuilder.Append(": ");
			stringBuilder.Append(this.Details);
			foreach (string text in this.Elements)
			{
				stringBuilder.Append(Environment.NewLine);
				stringBuilder.Append("  -  ");
				stringBuilder.Append(text);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000460 RID: 1120
		private WsiProfiles claims = WsiProfiles.BasicProfile1_1;

		// Token: 0x04000461 RID: 1121
		private string normativeStatement;

		// Token: 0x04000462 RID: 1122
		private string details;

		// Token: 0x04000463 RID: 1123
		private string recommendation;

		// Token: 0x04000464 RID: 1124
		private StringCollection elements;
	}
}
