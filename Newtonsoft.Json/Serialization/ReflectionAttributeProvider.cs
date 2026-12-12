using System;
using System.Collections.Generic;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	/// <summary>
	/// Provides methods to get attributes from a <see cref="T:System.Type" />, <see cref="T:System.Reflection.MemberInfo" />, <see cref="T:System.Reflection.ParameterInfo" /> or <see cref="T:System.Reflection.Assembly" />.
	/// </summary>
	// Token: 0x02000094 RID: 148
	public class ReflectionAttributeProvider : IAttributeProvider
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.Serialization.ReflectionAttributeProvider" /> class.
		/// </summary>
		/// <param name="attributeProvider">The instance to get attributes for. This parameter should be a <see cref="T:System.Type" />, <see cref="T:System.Reflection.MemberInfo" />, <see cref="T:System.Reflection.ParameterInfo" /> or <see cref="T:System.Reflection.Assembly" />.</param>
		// Token: 0x060007F0 RID: 2032 RVA: 0x0002312B File Offset: 0x0002132B
		public ReflectionAttributeProvider(object attributeProvider)
		{
			ValidationUtils.ArgumentNotNull(attributeProvider, "attributeProvider");
			this._attributeProvider = attributeProvider;
		}

		/// <summary>
		/// Returns a collection of all of the attributes, or an empty collection if there are no attributes.
		/// </summary>
		/// <param name="inherit">When <c>true</c>, look up the hierarchy chain for the inherited custom attribute.</param>
		/// <returns>A collection of <see cref="T:System.Attribute" />s, or an empty collection.</returns>
		// Token: 0x060007F1 RID: 2033 RVA: 0x00023145 File Offset: 0x00021345
		public IList<Attribute> GetAttributes(bool inherit)
		{
			return ReflectionUtils.GetAttributes(this._attributeProvider, null, inherit);
		}

		/// <summary>
		/// Returns a collection of attributes, identified by type, or an empty collection if there are no attributes.
		/// </summary>
		/// <param name="attributeType">The type of the attributes.</param>
		/// <param name="inherit">When <c>true</c>, look up the hierarchy chain for the inherited custom attribute.</param>
		/// <returns>A collection of <see cref="T:System.Attribute" />s, or an empty collection.</returns>
		// Token: 0x060007F2 RID: 2034 RVA: 0x00023154 File Offset: 0x00021354
		public IList<Attribute> GetAttributes(Type attributeType, bool inherit)
		{
			return ReflectionUtils.GetAttributes(this._attributeProvider, attributeType, inherit);
		}

		// Token: 0x040002B7 RID: 695
		private readonly object _attributeProvider;
	}
}
