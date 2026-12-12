using System;
using System.Reflection;

namespace System.Net.Http.Formatting
{
	/// <summary>Defines method that determines whether a given member is required on deserialization.</summary>
	// Token: 0x02000034 RID: 52
	public interface IRequiredMemberSelector
	{
		/// <summary>Determines whether a given member is required on deserialization.</summary>
		/// <returns>true if <paramref name="member" /> should be treated as a required member; otherwise false.</returns>
		/// <param name="member">The <see cref="T:System.Reflection.MemberInfo" /> to be deserialized.</param>
		// Token: 0x06000184 RID: 388
		bool IsRequiredMember(MemberInfo member);
	}
}
