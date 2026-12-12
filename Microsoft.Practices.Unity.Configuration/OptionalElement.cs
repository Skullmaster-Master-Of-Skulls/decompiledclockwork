using System;
using System.Configuration;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Xml;
using Microsoft.Practices.Unity.Configuration.ConfigurationHelpers;
using Microsoft.Practices.Unity.Configuration.Properties;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity.Configuration
{
	/// <summary>
	/// A configuration element that specifies that a value
	/// is optional.
	/// </summary>
	// Token: 0x0200002F RID: 47
	public class OptionalElement : ParameterValueElement
	{
		/// <summary>
		/// Name used to resolve the dependency, leave out or blank to resolve default.
		/// </summary>
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000164 RID: 356 RVA: 0x00005A69 File Offset: 0x00003C69
		// (set) Token: 0x06000165 RID: 357 RVA: 0x00005A7B File Offset: 0x00003C7B
		[ConfigurationProperty("name", IsRequired = false)]
		public string Name
		{
			get
			{
				return (string)base["name"];
			}
			set
			{
				base["name"] = value;
			}
		}

		/// <summary>
		/// Type of dependency to resolve. If left out, resolved the type of
		/// the containing parameter or property.
		/// </summary>
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000166 RID: 358 RVA: 0x00005A89 File Offset: 0x00003C89
		// (set) Token: 0x06000167 RID: 359 RVA: 0x00005A9B File Offset: 0x00003C9B
		[ConfigurationProperty("type", IsRequired = false)]
		public string TypeName
		{
			get
			{
				return (string)base["type"];
			}
			set
			{
				base["type"] = value;
			}
		}

		/// <summary>
		/// Write the contents of this element to the given <see cref="T:System.Xml.XmlWriter" />.
		/// </summary>
		/// <remarks>The caller of this method has already written the start element tag before
		/// calling this method, so deriving classes only need to write the element content, not
		/// the start or end tags.</remarks>
		/// <param name="writer">Writer to send XML content to.</param>
		// Token: 0x06000168 RID: 360 RVA: 0x00005AA9 File Offset: 0x00003CA9
		public override void SerializeContent(XmlWriter writer)
		{
			writer.WriteAttributeIfNotEmpty("name", this.Name).WriteAttributeIfNotEmpty("type", this.TypeName);
		}

		/// <summary>
		/// Generate an <see cref="T:Microsoft.Practices.Unity.InjectionParameterValue" /> object
		/// that will be used to configure the container for a type registration.
		/// </summary>
		/// <param name="container">Container that is being configured. Supplied in order
		/// to let custom implementations retrieve services; do not configure the container
		/// directly in this method.</param>
		/// <param name="parameterType">Type of the </param>
		/// <returns></returns>
		// Token: 0x06000169 RID: 361 RVA: 0x00005AD0 File Offset: 0x00003CD0
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done by Guard class")]
		public override InjectionParameterValue GetInjectionParameterValue(IUnityContainer container, Type parameterType)
		{
			Guard.ArgumentNotNull(parameterType, "parameterType");
			string text = this.Name;
			if (string.IsNullOrEmpty(text))
			{
				text = null;
			}
			if (!parameterType.IsGenericParameter)
			{
				return new OptionalParameter(TypeResolver.ResolveTypeWithDefault(this.TypeName, parameterType), text);
			}
			if (!string.IsNullOrEmpty(this.TypeName))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.DependencyForOptionalGenericParameterWithTypeSet, new object[] { parameterType.Name, this.TypeName }));
			}
			return new OptionalGenericParameter(parameterType.Name, text);
		}

		// Token: 0x04000054 RID: 84
		private const string NamePropertyName = "name";

		// Token: 0x04000055 RID: 85
		private const string TypeNamePropertyName = "type";
	}
}
