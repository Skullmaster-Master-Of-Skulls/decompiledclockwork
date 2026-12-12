using System;
using System.Xml;
using Microsoft.Data.OData.JsonLight;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Represents an instance annotation.
	/// </summary>
	// Token: 0x02000132 RID: 306
	public sealed class ODataInstanceAnnotation : ODataAnnotatable
	{
		/// <summary>
		/// Constructs a new <see cref="T:Microsoft.Data.OData.ODataInstanceAnnotation" /> instance.
		/// </summary>
		/// <param name="name">The name of the instance annotation.</param>
		/// <param name="value">The value of the instance annotation.</param>
		// Token: 0x06000801 RID: 2049 RVA: 0x0001A74A File Offset: 0x0001894A
		public ODataInstanceAnnotation(string name, ODataValue value)
		{
			ODataInstanceAnnotation.ValidateName(name);
			ODataInstanceAnnotation.ValidateValue(value);
			this.Name = name;
			this.Value = value;
		}

		/// <summary>
		/// Instance annotation name.
		/// </summary>
		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000802 RID: 2050 RVA: 0x0001A76C File Offset: 0x0001896C
		// (set) Token: 0x06000803 RID: 2051 RVA: 0x0001A774 File Offset: 0x00018974
		public string Name { get; private set; }

		/// <summary>
		/// Instance annotation value.
		/// </summary>
		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000804 RID: 2052 RVA: 0x0001A77D File Offset: 0x0001897D
		// (set) Token: 0x06000805 RID: 2053 RVA: 0x0001A785 File Offset: 0x00018985
		public ODataValue Value { get; private set; }

		/// <summary>
		/// Validates that the given <paramref name="name" /> is a valid instance annotation name.
		/// </summary>
		/// <param name="name">Name to validate.</param>
		// Token: 0x06000806 RID: 2054 RVA: 0x0001A790 File Offset: 0x00018990
		internal static void ValidateName(string name)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(name, "name");
			if (name.IndexOf('.') < 0 || name[0] == '.' || name[name.Length - 1] == '.')
			{
				throw new ArgumentException(Strings.ODataInstanceAnnotation_NeedPeriodInName(name));
			}
			if (ODataAnnotationNames.IsODataAnnotationName(name))
			{
				throw new ArgumentException(Strings.ODataInstanceAnnotation_ReservedNamesNotAllowed(name, "odata."));
			}
			try
			{
				XmlConvert.VerifyNCName(name);
			}
			catch (XmlException ex)
			{
				throw new ArgumentException(Strings.ODataInstanceAnnotation_BadTermName(name), ex);
			}
		}

		/// <summary>
		/// Validates the given <paramref name="value" /> is a valid instance annotation value.
		/// </summary>
		/// <param name="value">Value to validate.</param>
		// Token: 0x06000807 RID: 2055 RVA: 0x0001A81C File Offset: 0x00018A1C
		internal static void ValidateValue(ODataValue value)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataValue>(value, "value");
			if (value is ODataStreamReferenceValue)
			{
				throw new ArgumentException(Strings.ODataInstanceAnnotation_ValueCannotBeODataStreamReferenceValue, "value");
			}
		}
	}
}
