using System;
using System.Reflection;

namespace Microsoft.Practices.Unity.Utility
{
	/// <summary>
	/// Another reflection helper class that has extra methods
	/// for dealing with ParameterInfo.
	/// </summary>
	// Token: 0x020000AE RID: 174
	public class ParameterReflectionHelper : ReflectionHelper
	{
		/// <summary>
		/// Create a new instance of <see cref="T:Microsoft.Practices.Unity.Utility.ParameterReflectionHelper" /> that
		/// lets you query information about the given ParameterInfo object.
		/// </summary>
		/// <param name="parameter">Parameter to query.</param>
		// Token: 0x06000372 RID: 882 RVA: 0x0000B20C File Offset: 0x0000940C
		public ParameterReflectionHelper(ParameterInfo parameter)
			: base(ParameterReflectionHelper.TypeFromParameterInfo(parameter))
		{
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0000B21A File Offset: 0x0000941A
		private static Type TypeFromParameterInfo(ParameterInfo parameter)
		{
			Guard.ArgumentNotNull(parameter, "parameter");
			return parameter.ParameterType;
		}
	}
}
