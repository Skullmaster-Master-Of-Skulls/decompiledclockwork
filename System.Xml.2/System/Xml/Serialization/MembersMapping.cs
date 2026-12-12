using System;

namespace System.Xml.Serialization
{
	// Token: 0x02000157 RID: 343
	internal class MembersMapping : TypeMapping
	{
		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x060017D2 RID: 6098 RVA: 0x000682D6 File Offset: 0x000664D6
		// (set) Token: 0x060017D3 RID: 6099 RVA: 0x000682DE File Offset: 0x000664DE
		internal MemberMapping[] Members
		{
			get
			{
				return this.members;
			}
			set
			{
				this.members = value;
			}
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x060017D4 RID: 6100 RVA: 0x000682E7 File Offset: 0x000664E7
		// (set) Token: 0x060017D5 RID: 6101 RVA: 0x000682EF File Offset: 0x000664EF
		internal MemberMapping XmlnsMember
		{
			get
			{
				return this.xmlnsMember;
			}
			set
			{
				this.xmlnsMember = value;
			}
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x060017D6 RID: 6102 RVA: 0x000682F8 File Offset: 0x000664F8
		// (set) Token: 0x060017D7 RID: 6103 RVA: 0x00068300 File Offset: 0x00066500
		internal bool HasWrapperElement
		{
			get
			{
				return this.hasWrapperElement;
			}
			set
			{
				this.hasWrapperElement = value;
			}
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x060017D8 RID: 6104 RVA: 0x00068309 File Offset: 0x00066509
		// (set) Token: 0x060017D9 RID: 6105 RVA: 0x00068311 File Offset: 0x00066511
		internal bool ValidateRpcWrapperElement
		{
			get
			{
				return this.validateRpcWrapperElement;
			}
			set
			{
				this.validateRpcWrapperElement = value;
			}
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x060017DA RID: 6106 RVA: 0x0006831A File Offset: 0x0006651A
		// (set) Token: 0x060017DB RID: 6107 RVA: 0x00068322 File Offset: 0x00066522
		internal bool WriteAccessors
		{
			get
			{
				return this.writeAccessors;
			}
			set
			{
				this.writeAccessors = value;
			}
		}

		// Token: 0x04000B03 RID: 2819
		private MemberMapping[] members;

		// Token: 0x04000B04 RID: 2820
		private bool hasWrapperElement = true;

		// Token: 0x04000B05 RID: 2821
		private bool validateRpcWrapperElement;

		// Token: 0x04000B06 RID: 2822
		private bool writeAccessors = true;

		// Token: 0x04000B07 RID: 2823
		private MemberMapping xmlnsMember;
	}
}
