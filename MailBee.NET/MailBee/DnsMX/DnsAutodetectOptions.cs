using System;

namespace MailBee.DnsMX
{
	/// <summary>
	/// Provides options for selecting methods of automatic detection of the DNS servers
	/// registered in the system.
	/// <seealso cref="T:MailBee.SmtpMail.Smtp" />
	/// </summary>
	/// <remarks>
	/// <para>If multiple methods are specified, they are tried in the order their values increase
	/// until at least one DNS server definition is found.</para>
	/// <para>To search WMI database (<see cref="F:MailBee.DnsMX.DnsAutodetectOptions.Wmi" /> option), the application must have appropriate permissions to use
	/// System.Management.dll (which encapsulates <see cref="N:System.Management" /> namespace). For instance, web applications
	/// configured to run on "High" trust level have no permissions to access this assembly. In this case,
	/// <see cref="M:MailBee.DnsMX.DnsServerCollection.Autodetect" /> method will not find any DNS server records in WMI database.
	/// Changing trust level to "Full" eliminates the problem.</para>
	/// <para>To use <b>System.Net.NetworkInformation.NetworkInterface</b> class (the best method available), "High" trust level
	/// might also require "Full" level.</para>
	/// <note>DNS auto-detection may not work well on Xamarin (<a href="https://forums.xamarin.com/discussion/6386/how-to-get-the-dns-servers-ip-address">https://forums.xamarin.com/discussion/6386/how-to-get-the-dns-servers-ip-address</a>),
	/// you may have to add DNS server manually with <see cref="M:MailBee.DnsMX.DnsServerCollection.Add(System.String)" /> method. You can also register them globally with <see cref="P:MailBee.Global.DnsServers" /> property
	/// (this will let <see cref="M:MailBee.DnsMX.DnsServerCollection.Autodetect" /> method succeed).</note>
	/// </remarks>
	/// <example>This sample populates the collection of DNS servers with the servers defined
	/// in the config files (such as app.config, web.config, or machine.config).
	/// If it does not find any DNS server definitions in the config files, then
	/// Windows registry is searched. IPv6 servers are not allowed.
	/// <code lang="C#">
	/// // To use the code below, import MailBee namespaces at the top of your code
	/// using MailBee;
	/// using MailBee.SmtpMail;
	/// using MailBee.DnsMX;
	///
	/// // The actual code
	/// Smtp smtp = new Smtp();
	/// smtp.DnsServers.Autodetect(DnsAutodetectOptions.ConfigFiles | DnsAutodetectOptions.Registry);
	///
	/// // Example of XML config file settings which must be placed into &lt;appSettings&gt; section of the file
	/// // (&lt;appSettings&gt; can also appear as &lt;applicationSettings&gt; in .NET 2.0).
	/// // It defines 2 DNS servers with top (0) priority and 1 backup server with lower (1) priority
	/// // (for 192.168.0.2 server, the priority is not specified and thus defaults to the top priority):
	///
	/// &lt;add key="MailBee.DnsMX.DnsServerCollection" value="192.168.0.1,0;192.168.0.2;192.168.0.100,1"/&gt;
	/// </code>
	/// <code lang="VB">
	/// ' To use the code below, import MailBee namespaces at the top of your code
	/// Imports MailBee
	/// Imports MailBee.SmtpMail
	/// Imports MailBee.DnsMX
	///
	/// ' The actual code
	/// Dim smtp As New Smtp 
	/// smtp.DnsServers.Autodetect(DnsAutodetectOptions.ConfigFiles Or DnsAutodetectOptions.Registry) 
	///
	/// ' Example of XML config file settings which must be placed into &lt;appSettings&gt; section of the file
	/// ' (&lt;appSettings&gt; can also appear as &lt;applicationSettings&gt; in .NET 2.0).
	/// ' It defines 2 DNS servers with top (0) priority and 1 backup server with lower (1) priority
	/// ' (for 192.168.0.2 server, the priority is not specified and thus defaults to the top priority):
	///
	/// &lt;add key="MailBee.DnsMX.DnsServerCollection" value="192.168.0.1,0;192.168.0.2;192.168.0.100,1"/&gt;
	/// </code>
	/// </example>
	// Token: 0x0200056D RID: 1389
	[Flags]
	public enum DnsAutodetectOptions
	{
		/// <summary>
		/// Do nothing.
		/// </summary>
		// Token: 0x04001FBD RID: 8125
		None = 0,
		/// <summary>
		/// Search DNS server definitions in "MailBee.DnsMX.DnsServerCollection" key of "appSettings"
		/// section of the config files (such as app.config, web.config, or machine.config), where the key value
		/// contains ";"-separated list of DNS servers in "IP Address,Priority" format. If the priority is omitted,
		/// the top (0) priority will be assigned to the DNS server. If <see cref="P:MailBee.Global.DnsServers" /> is not empty, its entries are added too.
		/// </summary>
		// Token: 0x04001FBE RID: 8126
		ConfigFiles = 1,
		/// <summary>
		/// Use <b>System.Net.NetworkInformation.NetworkInterface</b> class (not supported in .NET Core and UWP, requires
		/// <see cref="F:System.Security.Permissions.SecurityPermissionFlag.UnmanagedCode" /> permission).
		/// The most accurate method, however.
		/// </summary>
		// Token: 0x04001FBF RID: 8127
		NetInterface = 2,
		/// <summary>
		/// Search DNS server definitions in Windows registry. Usually, the last resort. Requires less permissions than <see cref="F:MailBee.DnsMX.DnsAutodetectOptions.NetInterface" />
		/// but less accurate.
		/// </summary>
		// Token: 0x04001FC0 RID: 8128
		Registry = 4,
		/// <summary>
		/// Search DNS server definitions in WMI database.
		/// </summary>
		// Token: 0x04001FC1 RID: 8129
		Wmi = 8,
		/// <summary>
		/// Use DNS servers with addresses "8.8.8.8" and "8.8.4.4". These servers are always available but they belong to Google, not to your company or your ISP.
		/// They might not work well for some scenarios like DNS RBL checks.
		/// </summary>
		// Token: 0x04001FC2 RID: 8130
		RootServers = 16,
		/// <summary>
		/// If set, IPv6 entries (if present) will appear in the list of autodetected servers. If not set, only IPv4 servers will be added. Has no effect for adding <see cref="P:MailBee.Global.DnsServers" />
		/// (servers from there are added regardless of their type).
		/// </summary>
		// Token: 0x04001FC3 RID: 8131
		AllowIPv6Servers = 32
	}
}
