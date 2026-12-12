using System;
using System.Collections;
using System.Reflection;

namespace System.Web.Services.Protocols
{
	// Token: 0x020000EC RID: 236
	internal class MatchType
	{
		// Token: 0x17000219 RID: 537
		// (get) Token: 0x060007E1 RID: 2017 RVA: 0x0003A6AA File Offset: 0x000388AA
		internal Type Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x0003A6B4 File Offset: 0x000388B4
		internal static MatchType Reflect(Type type)
		{
			MatchType matchType = new MatchType();
			matchType.type = type;
			MemberInfo[] members = type.GetMembers(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < members.Length; i++)
			{
				MatchMember matchMember = MatchMember.Reflect(members[i]);
				if (matchMember != null)
				{
					arrayList.Add(matchMember);
				}
			}
			matchType.fields = (MatchMember[])arrayList.ToArray(typeof(MatchMember));
			return matchType;
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x0003A720 File Offset: 0x00038920
		internal object Match(string text)
		{
			object obj = Activator.CreateInstance(this.type);
			for (int i = 0; i < this.fields.Length; i++)
			{
				this.fields[i].Match(obj, text);
			}
			return obj;
		}

		// Token: 0x04000519 RID: 1305
		private Type type;

		// Token: 0x0400051A RID: 1306
		private MatchMember[] fields;
	}
}
