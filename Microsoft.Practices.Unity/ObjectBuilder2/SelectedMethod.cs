using System;
using System.Reflection;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// Objects of this type are the return value from <see cref="M:Microsoft.Practices.ObjectBuilder2.IMethodSelectorPolicy.SelectMethods(Microsoft.Practices.ObjectBuilder2.IBuilderContext,Microsoft.Practices.ObjectBuilder2.IPolicyList)" />.
	/// It encapsulates the desired <see cref="T:System.Reflection.MethodInfo" /> with the string keys
	/// needed to look up the <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> for each
	/// parameter.
	/// </summary>
	// Token: 0x02000066 RID: 102
	public class SelectedMethod : SelectedMemberWithParameters<MethodInfo>
	{
		/// <summary>
		/// Create a new <see cref="T:Microsoft.Practices.ObjectBuilder2.SelectedMethod" /> instance which
		/// contains the given method.
		/// </summary>
		/// <param name="method">The method</param>
		// Token: 0x060001B5 RID: 437 RVA: 0x0000664B File Offset: 0x0000484B
		public SelectedMethod(MethodInfo method)
			: base(method)
		{
		}

		/// <summary>
		/// The constructor this object wraps.
		/// </summary>
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x00006654 File Offset: 0x00004854
		public MethodInfo Method
		{
			get
			{
				return base.MemberInfo;
			}
		}
	}
}
