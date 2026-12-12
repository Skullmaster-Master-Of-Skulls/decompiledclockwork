using System;
using log4net.Util;

namespace log4net.Core
{
	/// <summary>
	/// The <see cref="T:log4net.Core.SecurityContextProvider" /> providers default <see cref="T:log4net.Core.SecurityContext" /> instances.
	/// </summary>
	/// <remarks>
	/// <para>
	/// A configured component that interacts with potentially protected system
	/// resources uses a <see cref="T:log4net.Core.SecurityContext" /> to provide the elevated
	/// privileges required. If the <see cref="T:log4net.Core.SecurityContext" /> object has
	/// been not been explicitly provided to the component then the component
	/// will request one from this <see cref="T:log4net.Core.SecurityContextProvider" />.
	/// </para>
	/// <para>
	/// By default the <see cref="P:log4net.Core.SecurityContextProvider.DefaultProvider" /> is
	/// an instance of <see cref="T:log4net.Core.SecurityContextProvider" /> which returns only
	/// <see cref="T:log4net.Util.NullSecurityContext" /> objects. This is a reasonable default
	/// where the privileges required are not know by the system.
	/// </para>
	/// <para>
	/// This default behavior can be overridden by subclassing the <see cref="T:log4net.Core.SecurityContextProvider" />
	/// and overriding the <see cref="M:log4net.Core.SecurityContextProvider.CreateSecurityContext(System.Object)" /> method to return
	/// the desired <see cref="T:log4net.Core.SecurityContext" /> objects. The default provider
	/// can be replaced by programmatically setting the value of the 
	/// <see cref="P:log4net.Core.SecurityContextProvider.DefaultProvider" /> property.
	/// </para>
	/// <para>
	/// An alternative is to use the <c>log4net.Config.SecurityContextProviderAttribute</c>
	/// This attribute can be applied to an assembly in the same way as the
	/// <c>log4net.Config.XmlConfiguratorAttribute"</c>. The attribute takes
	/// the type to use as the <see cref="T:log4net.Core.SecurityContextProvider" /> as an argument.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x02000075 RID: 117
	public class SecurityContextProvider
	{
		/// <summary>
		/// Gets or sets the default SecurityContextProvider
		/// </summary>
		/// <value>
		/// The default SecurityContextProvider
		/// </value>
		/// <remarks>
		/// <para>
		/// The default provider is used by configured components that
		/// require a <see cref="T:log4net.Core.SecurityContext" /> and have not had one
		/// given to them.
		/// </para>
		/// <para>
		/// By default this is an instance of <see cref="T:log4net.Core.SecurityContextProvider" />
		/// that returns <see cref="T:log4net.Util.NullSecurityContext" /> objects.
		/// </para>
		/// <para>
		/// The default provider can be set programmatically by setting
		/// the value of this property to a sub class of <see cref="T:log4net.Core.SecurityContextProvider" />
		/// that has the desired behavior.
		/// </para>
		/// </remarks>
		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x0000DF21 File Offset: 0x0000C121
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x0000DF28 File Offset: 0x0000C128
		public static SecurityContextProvider DefaultProvider
		{
			get
			{
				return SecurityContextProvider.s_defaultProvider;
			}
			set
			{
				SecurityContextProvider.s_defaultProvider = value;
			}
		}

		/// <summary>
		/// Protected default constructor to allow subclassing
		/// </summary>
		/// <remarks>
		/// <para>
		/// Protected default constructor to allow subclassing
		/// </para>
		/// </remarks>
		// Token: 0x06000439 RID: 1081 RVA: 0x0000DF30 File Offset: 0x0000C130
		protected SecurityContextProvider()
		{
		}

		/// <summary>
		/// Create a SecurityContext for a consumer
		/// </summary>
		/// <param name="consumer">The consumer requesting the SecurityContext</param>
		/// <returns>An impersonation context</returns>
		/// <remarks>
		/// <para>
		/// The default implementation is to return a <see cref="T:log4net.Util.NullSecurityContext" />.
		/// </para>
		/// <para>
		/// Subclasses should override this method to provide their own
		/// behavior.
		/// </para>
		/// </remarks>
		// Token: 0x0600043A RID: 1082 RVA: 0x0000DF38 File Offset: 0x0000C138
		public virtual SecurityContext CreateSecurityContext(object consumer)
		{
			return NullSecurityContext.Instance;
		}

		/// <summary>
		/// The default provider
		/// </summary>
		// Token: 0x040001CC RID: 460
		private static SecurityContextProvider s_defaultProvider = new SecurityContextProvider();
	}
}
