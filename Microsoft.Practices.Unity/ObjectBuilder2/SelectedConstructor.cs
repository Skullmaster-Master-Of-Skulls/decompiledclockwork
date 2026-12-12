using System;
using System.Reflection;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// Objects of this type are the return value from <see cref="M:Microsoft.Practices.ObjectBuilder2.IConstructorSelectorPolicy.SelectConstructor(Microsoft.Practices.ObjectBuilder2.IBuilderContext,Microsoft.Practices.ObjectBuilder2.IPolicyList)" />.
	/// It encapsulates the desired <see cref="T:System.Reflection.ConstructorInfo" /> with the string keys
	/// needed to look up the <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> for each
	/// parameter.
	/// </summary>
	// Token: 0x02000053 RID: 83
	public class SelectedConstructor : SelectedMemberWithParameters<ConstructorInfo>
	{
		/// <summary>
		/// Create a new <see cref="T:Microsoft.Practices.ObjectBuilder2.SelectedConstructor" /> instance which
		/// contains the given constructor.
		/// </summary>
		/// <param name="constructor">The constructor to wrap.</param>
		// Token: 0x06000155 RID: 341 RVA: 0x0000480A File Offset: 0x00002A0A
		public SelectedConstructor(ConstructorInfo constructor)
			: base(constructor)
		{
		}

		/// <summary>
		/// The constructor this object wraps.
		/// </summary>
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000156 RID: 342 RVA: 0x00004813 File Offset: 0x00002A13
		public ConstructorInfo Constructor
		{
			get
			{
				return base.MemberInfo;
			}
		}
	}
}
