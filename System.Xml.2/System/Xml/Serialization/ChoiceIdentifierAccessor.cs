using System;
using System.Reflection;

namespace System.Xml.Serialization
{
	// Token: 0x02000148 RID: 328
	internal class ChoiceIdentifierAccessor : Accessor
	{
		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06001742 RID: 5954 RVA: 0x000673CC File Offset: 0x000655CC
		// (set) Token: 0x06001743 RID: 5955 RVA: 0x000673D4 File Offset: 0x000655D4
		internal string MemberName
		{
			get
			{
				return this.memberName;
			}
			set
			{
				this.memberName = value;
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06001744 RID: 5956 RVA: 0x000673DD File Offset: 0x000655DD
		// (set) Token: 0x06001745 RID: 5957 RVA: 0x000673E5 File Offset: 0x000655E5
		internal string[] MemberIds
		{
			get
			{
				return this.memberIds;
			}
			set
			{
				this.memberIds = value;
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06001746 RID: 5958 RVA: 0x000673EE File Offset: 0x000655EE
		// (set) Token: 0x06001747 RID: 5959 RVA: 0x000673F6 File Offset: 0x000655F6
		internal MemberInfo MemberInfo
		{
			get
			{
				return this.memberInfo;
			}
			set
			{
				this.memberInfo = value;
			}
		}

		// Token: 0x04000ACF RID: 2767
		private string memberName;

		// Token: 0x04000AD0 RID: 2768
		private string[] memberIds;

		// Token: 0x04000AD1 RID: 2769
		private MemberInfo memberInfo;
	}
}
