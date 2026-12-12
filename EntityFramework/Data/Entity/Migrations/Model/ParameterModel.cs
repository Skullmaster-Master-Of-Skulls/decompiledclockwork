using System;
using System.Data.Entity.Core.Metadata.Edm;

namespace System.Data.Entity.Migrations.Model
{
	/// <summary>
	/// Represents information about a parameter.
	///
	/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
	/// (such as the end user of an application). If input is accepted from such sources it should be validated 
	/// before being passed to these APIs to protect against SQL injection attacks etc.
	/// </summary>
	// Token: 0x020001B1 RID: 433
	public class ParameterModel : PropertyModel
	{
		/// <summary>
		/// Initializes a new instance of the ParameterModel class.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="type"> The data type for this parameter. </param>
		// Token: 0x06000E90 RID: 3728 RVA: 0x0003F713 File Offset: 0x0003D913
		public ParameterModel(PrimitiveTypeKind type)
			: this(type, null)
		{
		}

		/// <summary>
		/// Initializes a new instance of the ParameterModel class.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="type"> The data type for this parameter. </param>
		/// <param name="typeUsage"> Additional details about the data type. This includes details such as maximum length, nullability etc. </param>
		// Token: 0x06000E91 RID: 3729 RVA: 0x0003F71D File Offset: 0x0003D91D
		public ParameterModel(PrimitiveTypeKind type, TypeUsage typeUsage)
			: base(type, typeUsage)
		{
		}

		/// <summary>
		/// Gets or sets a value indicating whether this instance is out parameter.
		/// </summary>
		/// <value>
		/// <c>true</c> if this instance is out parameter; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000E92 RID: 3730 RVA: 0x0003F727 File Offset: 0x0003D927
		// (set) Token: 0x06000E93 RID: 3731 RVA: 0x0003F72F File Offset: 0x0003D92F
		public bool IsOutParameter { get; set; }
	}
}
