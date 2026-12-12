using System;
using System.Reflection;
using log4net.Core;
using log4net.Repository;
using log4net.Util;

namespace log4net.Config
{
	/// <summary>
	/// Assembly level attribute to configure the <see cref="T:log4net.Core.SecurityContextProvider" />.
	/// </summary>
	/// <remarks>
	/// <para>
	/// This attribute may only be used at the assembly scope and can only
	/// be used once per assembly.
	/// </para>
	/// <para>
	/// Use this attribute to configure the <see cref="T:log4net.Config.XmlConfigurator" />
	/// without calling one of the <see cref="M:XmlConfigurator.Configure()" />
	/// methods.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x02000054 RID: 84
	[AttributeUsage(AttributeTargets.Assembly)]
	[Serializable]
	public sealed class SecurityContextProviderAttribute : ConfiguratorAttribute
	{
		/// <summary>
		/// Construct provider attribute with type specified
		/// </summary>
		/// <param name="providerType">the type of the provider to use</param>
		/// <remarks>
		/// <para>
		/// The provider specified must subclass the <see cref="T:log4net.Core.SecurityContextProvider" />
		/// class.
		/// </para>
		/// </remarks>
		// Token: 0x060002C0 RID: 704 RVA: 0x0000959E File Offset: 0x0000779E
		public SecurityContextProviderAttribute(Type providerType)
			: base(100)
		{
			this.m_providerType = providerType;
		}

		/// <summary>
		/// Gets or sets the type of the provider to use.
		/// </summary>
		/// <value>
		/// the type of the provider to use.
		/// </value>
		/// <remarks>
		/// <para>
		/// The provider specified must subclass the <see cref="T:log4net.Core.SecurityContextProvider" />
		/// class.
		/// </para>
		/// </remarks>
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x000095AF File Offset: 0x000077AF
		// (set) Token: 0x060002C2 RID: 706 RVA: 0x000095B7 File Offset: 0x000077B7
		public Type ProviderType
		{
			get
			{
				return this.m_providerType;
			}
			set
			{
				this.m_providerType = value;
			}
		}

		/// <summary>
		/// Configures the SecurityContextProvider
		/// </summary>
		/// <param name="sourceAssembly">The assembly that this attribute was defined on.</param>
		/// <param name="targetRepository">The repository to configure.</param>
		/// <remarks>
		/// <para>
		/// Creates a provider instance from the <see cref="P:log4net.Config.SecurityContextProviderAttribute.ProviderType" /> specified.
		/// Sets this as the default security context provider <see cref="P:log4net.Core.SecurityContextProvider.DefaultProvider" />.
		/// </para>
		/// </remarks>
		// Token: 0x060002C3 RID: 707 RVA: 0x000095C0 File Offset: 0x000077C0
		public override void Configure(Assembly sourceAssembly, ILoggerRepository targetRepository)
		{
			if (this.m_providerType == null)
			{
				LogLog.Error(SecurityContextProviderAttribute.declaringType, "Attribute specified on assembly [" + sourceAssembly.FullName + "] with null ProviderType.");
				return;
			}
			LogLog.Debug(SecurityContextProviderAttribute.declaringType, "Creating provider of type [" + this.m_providerType.FullName + "]");
			SecurityContextProvider securityContextProvider = Activator.CreateInstance(this.m_providerType) as SecurityContextProvider;
			if (securityContextProvider == null)
			{
				LogLog.Error(SecurityContextProviderAttribute.declaringType, "Failed to create SecurityContextProvider instance of type [" + this.m_providerType.Name + "].");
				return;
			}
			SecurityContextProvider.DefaultProvider = securityContextProvider;
		}

		// Token: 0x0400014F RID: 335
		private Type m_providerType;

		/// <summary>
		/// The fully qualified type of the SecurityContextProviderAttribute class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x04000150 RID: 336
		private static readonly Type declaringType = typeof(SecurityContextProviderAttribute);
	}
}
