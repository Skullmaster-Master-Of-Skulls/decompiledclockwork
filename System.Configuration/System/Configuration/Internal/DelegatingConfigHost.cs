using System;
using System.IO;
using System.Security;
using System.Xml;

namespace System.Configuration.Internal
{
	/// <summary>Delegates all members of the <see cref="T:System.Configuration.Internal.IInternalConfigHost" /> interface to another instance of a host.</summary>
	// Token: 0x020000AB RID: 171
	public class DelegatingConfigHost : IInternalConfigHost, IInternalConfigurationBuilderHost
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.Internal.DelegatingConfigHost" /> class.</summary>
		// Token: 0x060006B7 RID: 1719 RVA: 0x0001158A File Offset: 0x0000F78A
		protected DelegatingConfigHost()
		{
		}

		/// <summary>Gets or sets the <see cref="T:System.Configuration.Internal.IInternalConfigHost" /> object.</summary>
		/// <returns>A <see cref="T:System.Configuration.Internal.IInternalConfigHost" /> object.</returns>
		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x0001F645 File Offset: 0x0001D845
		// (set) Token: 0x060006B9 RID: 1721 RVA: 0x0001F64D File Offset: 0x0001D84D
		protected IInternalConfigHost Host
		{
			get
			{
				return this._host;
			}
			set
			{
				this._host = value;
				this._configBuilderHost = this._host as IInternalConfigurationBuilderHost;
			}
		}

		/// <summary>Gets the <see cref="T:System.Configuration.Internal.IInternalConfigurationBuilderHost" /> object if the delegated host provides the functionality required by that interface.</summary>
		/// <returns>An <see cref="T:System.Configuration.Internal.IInternalConfigurationBuilderHost" /> object.</returns>
		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060006BA RID: 1722 RVA: 0x0001F667 File Offset: 0x0001D867
		protected IInternalConfigurationBuilderHost ConfigBuilderHost
		{
			get
			{
				return this._configBuilderHost;
			}
		}

		/// <summary>Initializes the configuration host.</summary>
		/// <param name="configRoot">An <see cref="T:System.Configuration.Internal.IInternalConfigRoot" /> object.</param>
		/// <param name="hostInitParams">A parameter object containing the values used for initializing the configuration host.</param>
		// Token: 0x060006BB RID: 1723 RVA: 0x0001F66F File Offset: 0x0001D86F
		public virtual void Init(IInternalConfigRoot configRoot, params object[] hostInitParams)
		{
			this.Host.Init(configRoot, hostInitParams);
		}

		/// <summary>Initializes the host for configuration.</summary>
		/// <param name="locationSubPath">A string representing a location subpath (passed by reference).</param>
		/// <param name="configPath">A string representing the path to a configuration file.</param>
		/// <param name="locationConfigPath">The location configuration path.</param>
		/// <param name="configRoot">The configuration root element.</param>
		/// <param name="hostInitConfigurationParams">A parameter object representing the parameters used to initialize the host.</param>
		// Token: 0x060006BC RID: 1724 RVA: 0x0001F67E File Offset: 0x0001D87E
		public virtual void InitForConfiguration(ref string locationSubPath, out string configPath, out string locationConfigPath, IInternalConfigRoot configRoot, params object[] hostInitConfigurationParams)
		{
			this.Host.InitForConfiguration(ref locationSubPath, out configPath, out locationConfigPath, configRoot, hostInitConfigurationParams);
		}

		/// <summary>Returns a value indicating whether a configuration record is required for the host configuration initialization.</summary>
		/// <param name="configPath">A string representing the path to a configuration file.</param>
		/// <returns>
		///   <see langword="true" /> if a configuration record is required for the host configuration initialization; otherwise, <see langword="false" />.</returns>
		// Token: 0x060006BD RID: 1725 RVA: 0x0001F692 File Offset: 0x0001D892
		public virtual bool IsConfigRecordRequired(string configPath)
		{
			return this.Host.IsConfigRecordRequired(configPath);
		}

		/// <summary>Returns a value indicating whether the initialization of a configuration object is considered delayed.</summary>
		/// <param name="configRecord">The <see cref="T:System.Configuration.Internal.IInternalConfigRecord" /> object.</param>
		/// <returns>
		///   <see langword="true" /> if the initialization of a configuration object is considered delayed; otherwise, <see langword="false" />.</returns>
		// Token: 0x060006BE RID: 1726 RVA: 0x0001F6A0 File Offset: 0x0001D8A0
		public virtual bool IsInitDelayed(IInternalConfigRecord configRecord)
		{
			return this.Host.IsInitDelayed(configRecord);
		}

		/// <summary>Indicates that a new configuration record requires a complete initialization.</summary>
		/// <param name="configRecord">An <see cref="T:System.Configuration.Internal.IInternalConfigRecord" /> object.</param>
		// Token: 0x060006BF RID: 1727 RVA: 0x0001F6AE File Offset: 0x0001D8AE
		public virtual void RequireCompleteInit(IInternalConfigRecord configRecord)
		{
			this.Host.RequireCompleteInit(configRecord);
		}

		/// <summary>Returns a value indicating whether a configuration path is to a configuration node whose contents should be treated as a root.</summary>
		/// <param name="configPath">A string representing the path to a configuration file.</param>
		/// <returns>
		///   <see langword="true" /> if the configuration path is to a configuration node whose contents should be treated as a root; otherwise, <see langword="false" />.</returns>
		// Token: 0x060006C0 RID: 1728 RVA: 0x0001F6BC File Offset: 0x0001D8BC
		public virtual bool IsSecondaryRoot(string configPath)
		{
			return this.Host.IsSecondaryRoot(configPath);
		}

		/// <summary>Returns the name of a <see cref="T:System.IO.Stream" /> object performing I/O tasks on a configuration file.</summary>
		/// <param name="configPath">A string representing the path to a configuration file.</param>
		/// <returns>A string representing the name of a <see cref="T:System.IO.Stream" /> object performing I/O tasks on a configuration file.</returns>
		// Token: 0x060006C1 RID: 1729 RVA: 0x0001F6CA File Offset: 0x0001D8CA
		public virtual string GetStreamName(string configPath)
		{
			return this.Host.GetStreamName(configPath);
		}

		/// <summary>Returns the name of a <see cref="T:System.IO.Stream" /> object performing I/O tasks on a configuration source.</summary>
		/// <param name="streamName">The name of a <see cref="T:System.IO.Stream" /> object performing I/O tasks on a configuration file.</param>
		/// <param name="configSource">A string representing the configuration source.</param>
		/// <returns>A string representing the name of a <see cref="T:System.IO.Stream" /> object performing I/O tasks on a configuration source.</returns>
		// Token: 0x060006C2 RID: 1730 RVA: 0x0001F6D8 File Offset: 0x0001D8D8
		public virtual string GetStreamNameForConfigSource(string streamName, string configSource)
		{
			return this.Host.GetStreamNameForConfigSource(streamName, configSource);
		}

		/// <summary>Returns a <see cref="P:System.Diagnostics.FileVersionInfo.FileVersion" /> object representing the version of a <see cref="T:System.IO.Stream" /> object performing I/O tasks on a configuration file.</summary>
		/// <param name="streamName">The name of a <see cref="T:System.IO.Stream" /> object performing I/O tasks on a configuration file.</param>
		/// <returns>A <see cref="P:System.Diagnostics.FileVersionInfo.FileVersion" /> object representing the version of a <see cref="T:System.IO.Stream" /> object performing I/O tasks on a configuration file.</returns>
		// Token: 0x060006C3 RID: 1731 RVA: 0x0001F6E7 File Offset: 0x0001D8E7
		public virtual object GetStreamVersion(string streamName)
		{
			return this.Host.GetStreamVersion(streamName);
		}

		/// <summary>Opens a <see cref="T:System.IO.Stream" /> object to read a configuration file.</summary>
		/// <param name="streamName">The name of a <see cref="T:System.IO.Stream" /> object performing I/O tasks on a configuration file.</param>
		/// <returns>The object specified by <paramref name="streamName" />.</returns>
		// Token: 0x060006C4 RID: 1732 RVA: 0x0001F6F5 File Offset: 0x0001D8F5
		public virtual Stream OpenStreamForRead(string streamName)
		{
			return this.Host.OpenStreamForRead(streamName);
		}

		/// <summary>Opens a <see cref="T:System.IO.Stream" /> object to read a configuration file.</summary>
		/// <param name="streamName">The name of a <see cref="T:System.IO.Stream" /> object performing I/O tasks on a configuration file.</param>
		/// <param name="assertPermissions">
		///   <see langword="true" /> to assert permissions; otherwise, <see langword="false" />.</param>
		/// <returns>The object specified by <paramref name="streamName" />.</returns>
		// Token: 0x060006C5 RID: 1733 RVA: 0x0001F703 File Offset: 0x0001D903
		public virtual Stream OpenStreamForRead(string streamName, bool assertPermissions)
		{
			return this.Host.OpenStreamForRead(streamName, assertPermissions);
		}

		/// <summary>Opens a <see cref="T:System.IO.Stream" /> object for writing to a configuration file or for writing to a temporary file used to build a configuration file. Allows a <see cref="T:System.IO.Stream" /> object to be designated as a template for copying file attributes.</summary>
		/// <param name="streamName">The name of a <see cref="T:System.IO.Stream" /> object performing I/O tasks on a configuration file.</param>
		/// <param name="templateStreamName">The name of a <see cref="T:System.IO.Stream" /> object from which file attributes are to be copied as a template.</param>
		/// <param name="writeContext">The write context of the <see cref="T:System.IO.Stream" /> object (passed by reference).</param>
		/// <returns>A <see cref="T:System.IO.Stream" /> object.</returns>
		// Token: 0x060006C6 RID: 1734 RVA: 0x0001F712 File Offset: 0x0001D912
		public virtual Stream OpenStreamForWrite(string streamName, string templateStreamName, ref object writeContext)
		{
			return this.Host.OpenStreamForWrite(streamName, templateStreamName, ref writeContext);
		}

		/// <summary>Opens a <see cref="T:System.IO.Stream" /> object for writing to a configuration file. Allows a <see cref="T:System.IO.Stream" /> object to be designated as a template for copying file attributes.</summary>
		/// <param name="streamName">The name of a <see cref="T:System.IO.Stream" /> object performing I/O tasks on a configuration file.</param>
		/// <param name="templateStreamName">The name of a <see cref="T:System.IO.Stream" /> object from which file attributes are to be copied as a template.</param>
		/// <param name="writeContext">The write context of the <see cref="T:System.IO.Stream" /> object performing I/O tasks on the configuration file (passed by reference).</param>
		/// <param name="assertPermissions">
		///   <see langword="true" /> to assert permissions; otherwise, <see langword="false" />.</param>
		/// <returns>The object specified by the <paramref name="streamName" /> parameter.</returns>
		// Token: 0x060006C7 RID: 1735 RVA: 0x0001F722 File Offset: 0x0001D922
		public virtual Stream OpenStreamForWrite(string streamName, string templateStreamName, ref object writeContext, bool assertPermissions)
		{
			return this.Host.OpenStreamForWrite(streamName, templateStreamName, ref writeContext, assertPermissions);
		}

		/// <summary>Indicates that all writing to the configuration file has completed.</summary>
		/// <param name="streamName">The name of a <see cref="T:System.IO.Stream" /> object performing I/O tasks on a configuration file.</param>
		/// <param name="success">
		///   <see langword="true" /> if writing to the configuration file completed successfully; otherwise, <see langword="false" />.</param>
		/// <param name="writeContext">The write context of the <see cref="T:System.IO.Stream" /> object performing I/O tasks on the configuration file.</param>
		// Token: 0x060006C8 RID: 1736 RVA: 0x0001F734 File Offset: 0x0001D934
		public virtual void WriteCompleted(string streamName, bool success, object writeContext)
		{
			this.Host.WriteCompleted(streamName, success, writeContext);
		}

		/// <summary>Indicates that all writing to the configuration file has completed and specifies whether permissions should be asserted.</summary>
		/// <param name="streamName">The name of a <see cref="T:System.IO.Stream" /> object performing I/O tasks on a configuration file.</param>
		/// <param name="success">
		///   <see langword="true" /> to indicate that writing was completed successfully; otherwise, <see langword="false" />.</param>
		/// <param name="writeContext">The write context of the <see cref="T:System.IO.Stream" /> object performing I/O tasks on the configuration file.</param>
		/// <param name="assertPermissions">
		///   <see langword="true" /> to assert permissions; otherwise, <see langword="false" />.</param>
		// Token: 0x060006C9 RID: 1737 RVA: 0x0001F744 File Offset: 0x0001D944
		public virtual void WriteCompleted(string streamName, bool success, object writeContext, bool assertPermissions)
		{
			this.Host.WriteCompleted(streamName, success, writeContext, assertPermissions);
		}

		/// <summary>Deletes the <see cref="T:System.IO.Stream" /> object performing I/O tasks on a configuration file.</summary>
		/// <param name="streamName">The name of a <see cref="T:System.IO.Stream" /> object performing I/O tasks on a configuration file.</param>
		// Token: 0x060006CA RID: 1738 RVA: 0x0001F756 File Offset: 0x0001D956
		public virtual void DeleteStream(string streamName)
		{
			this.Host.DeleteStream(streamName);
		}

		/// <summary>Returns a value indicating whether the file path used by a <see cref="T:System.IO.Stream" /> object to read a configuration file is a valid path.</summary>
		/// <param name="streamName">The name of a <see cref="T:System.IO.Stream" /> object performing I/O tasks on a configuration file.</param>
		/// <returns>
		///   <see langword="true" /> if the path used by a <see cref="T:System.IO.Stream" /> object to read a configuration file is a valid path; otherwise, <see langword="false" />.</returns>
		// Token: 0x060006CB RID: 1739 RVA: 0x0001F764 File Offset: 0x0001D964
		public virtual bool IsFile(string streamName)
		{
			return this.Host.IsFile(streamName);
		}

		/// <summary>Gets a value indicating whether the host configuration supports change notifications.</summary>
		/// <returns>
		///   <see langword="true" /> if the host supports change notifications; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060006CC RID: 1740 RVA: 0x0001F772 File Offset: 0x0001D972
		public virtual bool SupportsChangeNotifications
		{
			get
			{
				return this.Host.SupportsChangeNotifications;
			}
		}

		/// <summary>Instructs the host to monitor an associated <see cref="T:System.IO.Stream" /> object for changes in a configuration file.</summary>
		/// <param name="streamName">The name of a <see cref="T:System.IO.Stream" /> object performing I/O tasks on a configuration file.</param>
		/// <param name="callback">A <see cref="T:System.Configuration.Internal.StreamChangeCallback" /> object to receive the returned data representing the changes in the configuration file.</param>
		/// <returns>An <see cref="T:System.Object" /> instance containing changed configuration settings.</returns>
		// Token: 0x060006CD RID: 1741 RVA: 0x0001F77F File Offset: 0x0001D97F
		public virtual object StartMonitoringStreamForChanges(string streamName, StreamChangeCallback callback)
		{
			return this.Host.StartMonitoringStreamForChanges(streamName, callback);
		}

		/// <summary>Instructs the host object to stop monitoring an associated <see cref="T:System.IO.Stream" /> object for changes in a configuration file.</summary>
		/// <param name="streamName">The name of a <see cref="T:System.IO.Stream" /> object performing I/O tasks on a configuration file.</param>
		/// <param name="callback">A <see cref="T:System.Configuration.Internal.StreamChangeCallback" /> object.</param>
		// Token: 0x060006CE RID: 1742 RVA: 0x0001F78E File Offset: 0x0001D98E
		public virtual void StopMonitoringStreamForChanges(string streamName, StreamChangeCallback callback)
		{
			this.Host.StopMonitoringStreamForChanges(streamName, callback);
		}

		/// <summary>Gets a value indicating whether the host configuration supports refresh.</summary>
		/// <returns>
		///   <see langword="true" /> if the host configuration supports refresh; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060006CF RID: 1743 RVA: 0x0001F79D File Offset: 0x0001D99D
		public virtual bool SupportsRefresh
		{
			get
			{
				return this.Host.SupportsRefresh;
			}
		}

		/// <summary>Gets a value indicating whether the host configuration has path support.</summary>
		/// <returns>
		///   <see langword="true" /> if the host configuration has path support; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060006D0 RID: 1744 RVA: 0x0001F7AA File Offset: 0x0001D9AA
		public virtual bool SupportsPath
		{
			get
			{
				return this.Host.SupportsPath;
			}
		}

		/// <summary>Gets a value indicating whether the host configuration supports location tags.</summary>
		/// <returns>
		///   <see langword="true" /> if the host supports location tags; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060006D1 RID: 1745 RVA: 0x0001F7B7 File Offset: 0x0001D9B7
		public virtual bool SupportsLocation
		{
			get
			{
				return this.Host.SupportsLocation;
			}
		}

		/// <summary>Returns a value indicating whether the configuration is above the application configuration in the configuration hierarchy.</summary>
		/// <param name="configPath">A string representing the path to a configuration file.</param>
		/// <returns>
		///   <see langword="true" /> if the configuration is above the application configuration in the configuration hierarchy; otherwise, <see langword="false" />.</returns>
		// Token: 0x060006D2 RID: 1746 RVA: 0x0001F7C4 File Offset: 0x0001D9C4
		public virtual bool IsAboveApplication(string configPath)
		{
			return this.Host.IsAboveApplication(configPath);
		}

		/// <summary>Restricts or allows definitions in the host configuration.</summary>
		/// <param name="configPath">A string representing the path to a configuration file.</param>
		/// <param name="allowDefinition">The <see cref="T:System.Configuration.ConfigurationAllowDefinition" /> object.</param>
		/// <param name="allowExeDefinition">The <see cref="T:System.Configuration.ConfigurationAllowExeDefinition" /> object.</param>
		/// <returns>
		///   <see langword="true" /> if the grant or restriction of definitions in the host configuration was successful; otherwise, <see langword="false" />.</returns>
		// Token: 0x060006D3 RID: 1747 RVA: 0x0001F7D2 File Offset: 0x0001D9D2
		public virtual bool IsDefinitionAllowed(string configPath, ConfigurationAllowDefinition allowDefinition, ConfigurationAllowExeDefinition allowExeDefinition)
		{
			return this.Host.IsDefinitionAllowed(configPath, allowDefinition, allowExeDefinition);
		}

		/// <summary>Verifies that a configuration definition is allowed for a configuration record.</summary>
		/// <param name="configPath">A string representing the path to a configuration file.</param>
		/// <param name="allowDefinition">An <see cref="P:System.Configuration.SectionInformation.AllowDefinition" /> object.</param>
		/// <param name="allowExeDefinition">A <see cref="T:System.Configuration.ConfigurationAllowExeDefinition" /> object</param>
		/// <param name="errorInfo">An <see cref="T:System.Configuration.Internal.IConfigErrorInfo" /> object.</param>
		// Token: 0x060006D4 RID: 1748 RVA: 0x0001F7E2 File Offset: 0x0001D9E2
		public virtual void VerifyDefinitionAllowed(string configPath, ConfigurationAllowDefinition allowDefinition, ConfigurationAllowExeDefinition allowExeDefinition, IConfigErrorInfo errorInfo)
		{
			this.Host.VerifyDefinitionAllowed(configPath, allowDefinition, allowExeDefinition, errorInfo);
		}

		/// <summary>Returns a configuration path based on a location subpath.</summary>
		/// <param name="configPath">A string representing the path to a configuration file.</param>
		/// <param name="locationSubPath">A string representing a location subpath.</param>
		/// <returns>A string representing a configuration path.</returns>
		// Token: 0x060006D5 RID: 1749 RVA: 0x0001F7F4 File Offset: 0x0001D9F4
		public virtual string GetConfigPathFromLocationSubPath(string configPath, string locationSubPath)
		{
			return this.Host.GetConfigPathFromLocationSubPath(configPath, locationSubPath);
		}

		/// <summary>Returns a value indicating whether the configuration object supports a location tag.</summary>
		/// <param name="configPath">A string representing the path to a configuration file.</param>
		/// <returns>
		///   <see langword="true" /> if the configuration object supports a location tag; otherwise, <see langword="false" />.</returns>
		// Token: 0x060006D6 RID: 1750 RVA: 0x0001F803 File Offset: 0x0001DA03
		public virtual bool IsLocationApplicable(string configPath)
		{
			return this.Host.IsLocationApplicable(configPath);
		}

		/// <summary>Returns a value indicating whether the configuration path is trusted.</summary>
		/// <param name="configPath">A string representing the path to a configuration file.</param>
		/// <returns>
		///   <see langword="true" /> if the configuration path is trusted; otherwise, <see langword="false" />.</returns>
		// Token: 0x060006D7 RID: 1751 RVA: 0x0001F811 File Offset: 0x0001DA11
		public virtual bool IsTrustedConfigPath(string configPath)
		{
			return this.Host.IsTrustedConfigPath(configPath);
		}

		/// <summary>Returns a value indicating whether a configuration section requires a fully trusted code access security level and does not allow the <see cref="T:System.Security.AllowPartiallyTrustedCallersAttribute" /> attribute to disable implicit link demands.</summary>
		/// <param name="configRecord">The <see cref="T:System.Configuration.Internal.IInternalConfigRecord" /> object.</param>
		/// <returns>
		///   <see langword="true" /> if the configuration section requires a fully trusted code access security level and does not allow the <see cref="T:System.Security.AllowPartiallyTrustedCallersAttribute" /> attribute to disable implicit link demands; otherwise, <see langword="false" />.</returns>
		// Token: 0x060006D8 RID: 1752 RVA: 0x0001F81F File Offset: 0x0001DA1F
		public virtual bool IsFullTrustSectionWithoutAptcaAllowed(IInternalConfigRecord configRecord)
		{
			return this.Host.IsFullTrustSectionWithoutAptcaAllowed(configRecord);
		}

		/// <summary>Sets the specified permission set if available within the host object.</summary>
		/// <param name="configRecord">An <see cref="T:System.Configuration.Internal.IInternalConfigRecord" /> object.</param>
		/// <param name="permissionSet">A <see cref="T:System.Security.PermissionSet" /> object.</param>
		/// <param name="isHostReady">
		///   <see langword="true" /> if the host has finished initialization; otherwise, <see langword="false" />.</param>
		// Token: 0x060006D9 RID: 1753 RVA: 0x0001F82D File Offset: 0x0001DA2D
		public virtual void GetRestrictedPermissions(IInternalConfigRecord configRecord, out PermissionSet permissionSet, out bool isHostReady)
		{
			this.Host.GetRestrictedPermissions(configRecord, out permissionSet, out isHostReady);
		}

		/// <summary>Instructs the host to impersonate and returns an <see cref="T:System.IDisposable" /> object required internally by the .NET Framework.</summary>
		/// <returns>An <see cref="T:System.IDisposable" /> value.</returns>
		// Token: 0x060006DA RID: 1754 RVA: 0x0001F83D File Offset: 0x0001DA3D
		public virtual IDisposable Impersonate()
		{
			return this.Host.Impersonate();
		}

		/// <summary>Returns a value indicating whether the entire configuration file could be read by a designated <see cref="T:System.IO.Stream" /> object.</summary>
		/// <param name="configPath">A string representing the path to a configuration file.</param>
		/// <param name="streamName">The name of a <see cref="T:System.IO.Stream" /> object performing I/O tasks on a configuration file.</param>
		/// <returns>
		///   <see langword="true" /> if the entire configuration file could be read by the <see cref="T:System.IO.Stream" /> object designated by <paramref name="streamName" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060006DB RID: 1755 RVA: 0x0001F84A File Offset: 0x0001DA4A
		public virtual bool PrefetchAll(string configPath, string streamName)
		{
			return this.Host.PrefetchAll(configPath, streamName);
		}

		/// <summary>Instructs the <see cref="T:System.Configuration.Internal.IInternalConfigHost" /> object to read a designated section of its associated configuration file.</summary>
		/// <param name="sectionGroupName">A string representing the name of a section group in the configuration file.</param>
		/// <param name="sectionName">A string representing the name of a section in the configuration file.</param>
		/// <returns>
		///   <see langword="true" /> if a section of the configuration file designated by the <paramref name="sectionGroupName" /> and <paramref name="sectionName" /> parameters can be read by a <see cref="T:System.IO.Stream" /> object; otherwise, <see langword="false" />.</returns>
		// Token: 0x060006DC RID: 1756 RVA: 0x0001F859 File Offset: 0x0001DA59
		public virtual bool PrefetchSection(string sectionGroupName, string sectionName)
		{
			return this.Host.PrefetchSection(sectionGroupName, sectionName);
		}

		/// <summary>Creates a deprecated configuration context.</summary>
		/// <param name="configPath">A string representing the path to a configuration file.</param>
		/// <returns>A <see cref="T:System.Object" /> representing a deprecated configuration context.</returns>
		// Token: 0x060006DD RID: 1757 RVA: 0x0001F868 File Offset: 0x0001DA68
		public virtual object CreateDeprecatedConfigContext(string configPath)
		{
			return this.Host.CreateDeprecatedConfigContext(configPath);
		}

		/// <summary>Creates a new configuration context.</summary>
		/// <param name="configPath">A string representing the path to a configuration file.</param>
		/// <param name="locationSubPath">A string representing a location subpath.</param>
		/// <returns>A <see cref="T:System.Object" /> representing a new configuration context.</returns>
		// Token: 0x060006DE RID: 1758 RVA: 0x0001F876 File Offset: 0x0001DA76
		public virtual object CreateConfigurationContext(string configPath, string locationSubPath)
		{
			return this.Host.CreateConfigurationContext(configPath, locationSubPath);
		}

		/// <summary>Decrypts an encrypted configuration section.</summary>
		/// <param name="encryptedXml">An encrypted section of a configuration file.</param>
		/// <param name="protectionProvider">A <see cref="T:System.Configuration.ProtectedConfigurationProvider" /> object.</param>
		/// <param name="protectedConfigSection">A <see cref="T:System.Configuration.ProtectedConfigurationSection" /> object.</param>
		/// <returns>A string representing a decrypted configuration section.</returns>
		// Token: 0x060006DF RID: 1759 RVA: 0x0001F885 File Offset: 0x0001DA85
		public virtual string DecryptSection(string encryptedXml, ProtectedConfigurationProvider protectionProvider, ProtectedConfigurationSection protectedConfigSection)
		{
			return this.Host.DecryptSection(encryptedXml, protectionProvider, protectedConfigSection);
		}

		/// <summary>Encrypts a section of a configuration object.</summary>
		/// <param name="clearTextXml">A section of the configuration that is not encrypted.</param>
		/// <param name="protectionProvider">A <see cref="T:System.Configuration.ProtectedConfigurationProvider" /> object.</param>
		/// <param name="protectedConfigSection">A <see cref="T:System.Configuration.ProtectedConfigurationSection" /> object.</param>
		/// <returns>A string representing an encrypted section of the configuration object.</returns>
		// Token: 0x060006E0 RID: 1760 RVA: 0x0001F895 File Offset: 0x0001DA95
		public virtual string EncryptSection(string clearTextXml, ProtectedConfigurationProvider protectionProvider, ProtectedConfigurationSection protectedConfigSection)
		{
			return this.Host.EncryptSection(clearTextXml, protectionProvider, protectedConfigSection);
		}

		/// <summary>Returns a <see cref="T:System.Type" /> representing the type of the configuration.</summary>
		/// <param name="typeName">A string representing the configuration type.</param>
		/// <param name="throwOnError">
		///   <see langword="true" /> if an exception should be thrown if an error is encountered; <see langword="false" /> if an exception should not be thrown if an error is encountered.</param>
		/// <returns>A <see cref="T:System.Type" /> representing the type of the configuration.</returns>
		// Token: 0x060006E1 RID: 1761 RVA: 0x0001F8A5 File Offset: 0x0001DAA5
		public virtual Type GetConfigType(string typeName, bool throwOnError)
		{
			return this.Host.GetConfigType(typeName, throwOnError);
		}

		/// <summary>Returns a string representing the type name of the configuration object.</summary>
		/// <param name="t">A <see cref="T:System.Type" /> object.</param>
		/// <returns>A string representing the type name of the configuration object.</returns>
		// Token: 0x060006E2 RID: 1762 RVA: 0x0001F8B4 File Offset: 0x0001DAB4
		public virtual string GetConfigTypeName(Type t)
		{
			return this.Host.GetConfigTypeName(t);
		}

		/// <summary>Gets a value indicating whether the configuration is remote.</summary>
		/// <returns>
		///   <see langword="true" /> if the configuration is remote; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060006E3 RID: 1763 RVA: 0x0001F8C2 File Offset: 0x0001DAC2
		public virtual bool IsRemote
		{
			get
			{
				return this.Host.IsRemote;
			}
		}

		/// <summary>Processes the markup of a configuration section using the provided <see cref="T:System.Configuration.ConfigurationBuilder" />.</summary>
		/// <param name="rawXml">The <see cref="T:System.Xml.XmlNode" /> to process.</param>
		/// <param name="builder">
		///   <see cref="T:System.Configuration.ConfigurationBuilder" /> to use to process the <paramref name="rawXml" />.</param>
		/// <returns>The processed <see cref="T:System.Xml.XmlNode" />.</returns>
		// Token: 0x060006E4 RID: 1764 RVA: 0x0001F8CF File Offset: 0x0001DACF
		public virtual XmlNode ProcessRawXml(XmlNode rawXml, ConfigurationBuilder builder)
		{
			if (this.ConfigBuilderHost != null)
			{
				return this.ConfigBuilderHost.ProcessRawXml(rawXml, builder);
			}
			return rawXml;
		}

		/// <summary>Processes a <see cref="T:System.Configuration.ConfigurationSection" /> object using the provided <see cref="T:System.Configuration.ConfigurationBuilder" />.</summary>
		/// <param name="configSection">The <see cref="T:System.Configuration.ConfigurationSection" /> to process.</param>
		/// <param name="builder">
		///   <see cref="T:System.Configuration.ConfigurationBuilder" /> to use to process the <paramref name="configSection" />.</param>
		/// <returns>The processed <see cref="T:System.Configuration.ConfigurationSection" />.</returns>
		// Token: 0x060006E5 RID: 1765 RVA: 0x0001F8E8 File Offset: 0x0001DAE8
		public virtual ConfigurationSection ProcessConfigurationSection(ConfigurationSection configSection, ConfigurationBuilder builder)
		{
			if (this.ConfigBuilderHost != null)
			{
				return this.ConfigBuilderHost.ProcessConfigurationSection(configSection, builder);
			}
			return configSection;
		}

		// Token: 0x0400044B RID: 1099
		private IInternalConfigHost _host;

		// Token: 0x0400044C RID: 1100
		private IInternalConfigurationBuilderHost _configBuilderHost;
	}
}
