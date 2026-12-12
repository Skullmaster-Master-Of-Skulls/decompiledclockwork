using System;
using System.Data.Entity.Resources;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity
{
	/// <summary>
	/// This attribute can be placed on a subclass of <see cref="T:System.Data.Entity.DbContext" /> to indicate that the subclass of
	/// <see cref="T:System.Data.Entity.DbConfiguration" /> representing the code-based configuration for the application is in a different
	/// assembly than the context type.
	/// </summary>
	/// <remarks>
	/// Normally a subclass of <see cref="T:System.Data.Entity.DbConfiguration" /> should be placed in the same assembly as
	/// the subclass of <see cref="T:System.Data.Entity.DbContext" /> used by the application. It will then be discovered automatically.
	/// However, if this is not possible or if the application contains multiple context types in different
	/// assemblies, then this attribute can be used to direct DbConfiguration discovery to the appropriate type.
	/// An alternative to using this attribute is to specify the DbConfiguration type to use in the application's
	/// config file. See http://go.microsoft.com/fwlink/?LinkId=260883 for more information.
	/// </remarks>
	// Token: 0x020000DA RID: 218
	[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes")]
	[SuppressMessage("Microsoft.Design", "CA1019:DefineAccessorsForAttributeArguments")]
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public class DbConfigurationTypeAttribute : Attribute
	{
		/// <summary>
		/// Indicates that the given subclass of <see cref="T:System.Data.Entity.DbConfiguration" /> should be used for code-based configuration
		/// for this application.
		/// </summary>
		/// <param name="configurationType">
		/// The <see cref="T:System.Data.Entity.DbConfiguration" /> type to use.
		/// </param>
		// Token: 0x060005A5 RID: 1445 RVA: 0x00025038 File Offset: 0x00023238
		public DbConfigurationTypeAttribute(Type configurationType)
		{
			Check.NotNull<Type>(configurationType, "configurationType");
			this._configurationType = configurationType;
		}

		/// <summary>
		/// Indicates that the subclass of <see cref="T:System.Data.Entity.DbConfiguration" /> represented by the given assembly-qualified
		/// name should be used for code-based configuration for this application.
		/// </summary>
		/// <param name="configurationTypeName">
		/// The <see cref="T:System.Data.Entity.DbConfiguration" /> type to use.
		/// </param>
		// Token: 0x060005A6 RID: 1446 RVA: 0x00025054 File Offset: 0x00023254
		public DbConfigurationTypeAttribute(string configurationTypeName)
		{
			Check.NotEmpty(configurationTypeName, "configurationTypeName");
			try
			{
				this._configurationType = Type.GetType(configurationTypeName, true);
			}
			catch (Exception ex)
			{
				throw new InvalidOperationException(Strings.DbConfigurationTypeInAttributeNotFound(configurationTypeName), ex);
			}
		}

		/// <summary>
		/// Gets the subclass of <see cref="T:System.Data.Entity.DbConfiguration" /> that should be used for code-based configuration
		/// for this application.
		/// </summary>
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x000250A0 File Offset: 0x000232A0
		public Type ConfigurationType
		{
			get
			{
				return this._configurationType;
			}
		}

		// Token: 0x040001B9 RID: 441
		private readonly Type _configurationType;
	}
}
