using System;

namespace Microsoft.Exchange.WebServices.Autodiscover
{
	/// <summary>
	/// User settings that can be requested using GetUserSettings.
	/// </summary>
	/// <remarks>
	/// Add new values to the end and keep in sync with Microsoft.Exchange.Autodiscover.ConfigurationSettings.UserConfigurationSettingName.
	/// </remarks>
	// Token: 0x0200024F RID: 591
	public enum UserSettingName
	{
		/// <summary>
		/// The display name of the user.
		/// </summary>
		// Token: 0x04001212 RID: 4626
		UserDisplayName,
		/// <summary>
		/// The legacy distinguished name of the user.
		/// </summary>
		// Token: 0x04001213 RID: 4627
		UserDN,
		/// <summary>
		/// The deployment Id of the user.
		/// </summary>
		// Token: 0x04001214 RID: 4628
		UserDeploymentId,
		/// <summary>
		/// The fully qualified domain name of the mailbox server.
		/// </summary>
		// Token: 0x04001215 RID: 4629
		InternalMailboxServer,
		/// <summary>
		/// The fully qualified domain name of the RPC client server.
		/// </summary>
		// Token: 0x04001216 RID: 4630
		InternalRpcClientServer,
		/// <summary>
		/// The legacy distinguished name of the mailbox server.
		/// </summary>
		// Token: 0x04001217 RID: 4631
		InternalMailboxServerDN,
		/// <summary>
		/// The internal URL of the Exchange Control Panel.
		/// </summary>
		// Token: 0x04001218 RID: 4632
		InternalEcpUrl,
		/// <summary>
		/// The internal URL of the Exchange Control Panel for VoiceMail Customization.
		/// </summary>
		// Token: 0x04001219 RID: 4633
		InternalEcpVoicemailUrl,
		/// <summary>
		/// The internal URL of the Exchange Control Panel for Email Subscriptions.
		/// </summary>
		// Token: 0x0400121A RID: 4634
		InternalEcpEmailSubscriptionsUrl,
		/// <summary>
		/// The internal URL of the Exchange Control Panel for Text Messaging.
		/// </summary>
		// Token: 0x0400121B RID: 4635
		InternalEcpTextMessagingUrl,
		/// <summary>
		/// The internal URL of the Exchange Control Panel for Delivery Reports.
		/// </summary>
		// Token: 0x0400121C RID: 4636
		InternalEcpDeliveryReportUrl,
		/// <summary>
		/// The internal URL of the Exchange Control Panel for RetentionPolicy Tags.
		/// </summary>
		// Token: 0x0400121D RID: 4637
		InternalEcpRetentionPolicyTagsUrl,
		/// <summary>
		/// The internal URL of the Exchange Control Panel for Publishing.
		/// </summary>
		// Token: 0x0400121E RID: 4638
		InternalEcpPublishingUrl,
		/// <summary>
		/// The internal URL of the Exchange Control Panel for photos.
		/// </summary>
		// Token: 0x0400121F RID: 4639
		InternalEcpPhotoUrl,
		/// <summary>
		/// The internal URL of the Exchange Control Panel for People Connect subscriptions.
		/// </summary>
		// Token: 0x04001220 RID: 4640
		InternalEcpConnectUrl,
		/// <summary>
		/// The internal URL of the Exchange Control Panel for Team Mailbox.
		/// </summary>
		// Token: 0x04001221 RID: 4641
		InternalEcpTeamMailboxUrl,
		/// <summary>
		/// The internal URL of the Exchange Control Panel for creating Team Mailbox.
		/// </summary>
		// Token: 0x04001222 RID: 4642
		InternalEcpTeamMailboxCreatingUrl,
		/// <summary>
		/// The internal URL of the Exchange Control Panel for editing Team Mailbox.
		/// </summary>
		// Token: 0x04001223 RID: 4643
		InternalEcpTeamMailboxEditingUrl,
		/// <summary>
		/// The internal URL of the Exchange Control Panel for hiding Team Mailbox.
		/// </summary>
		// Token: 0x04001224 RID: 4644
		InternalEcpTeamMailboxHidingUrl,
		/// <summary>
		/// The internal URL of the Exchange Control Panel for the extension installation.
		/// </summary>
		// Token: 0x04001225 RID: 4645
		InternalEcpExtensionInstallationUrl,
		/// <summary>
		/// The internal URL of the Exchange Web Services.
		/// </summary>
		// Token: 0x04001226 RID: 4646
		InternalEwsUrl,
		/// <summary>
		/// The internal URL of the Exchange Management Web Services.
		/// </summary>
		// Token: 0x04001227 RID: 4647
		InternalEmwsUrl,
		/// <summary>
		/// The internal URL of the Offline Address Book.
		/// </summary>
		// Token: 0x04001228 RID: 4648
		InternalOABUrl,
		/// <summary>
		/// The internal URL of the Photos service.
		/// </summary>
		// Token: 0x04001229 RID: 4649
		InternalPhotosUrl,
		/// <summary>
		/// The internal URL of the Unified Messaging services.
		/// </summary>
		// Token: 0x0400122A RID: 4650
		InternalUMUrl,
		/// <summary>
		/// The internal URLs of the Exchange web client.
		/// </summary>
		// Token: 0x0400122B RID: 4651
		InternalWebClientUrls,
		/// <summary>
		/// The distinguished name of the mailbox database of the user's mailbox.
		/// </summary>
		// Token: 0x0400122C RID: 4652
		MailboxDN,
		/// <summary>
		/// The name of the Public Folders server.
		/// </summary>
		// Token: 0x0400122D RID: 4653
		PublicFolderServer,
		/// <summary>
		/// The name of the Active Directory server.
		/// </summary>
		// Token: 0x0400122E RID: 4654
		ActiveDirectoryServer,
		/// <summary>
		/// The name of the RPC over HTTP server.
		/// </summary>
		// Token: 0x0400122F RID: 4655
		ExternalMailboxServer,
		/// <summary>
		/// Indicates whether the RPC over HTTP server requires SSL.
		/// </summary>
		// Token: 0x04001230 RID: 4656
		ExternalMailboxServerRequiresSSL,
		/// <summary>
		/// The authentication methods supported by the RPC over HTTP server.
		/// </summary>
		// Token: 0x04001231 RID: 4657
		ExternalMailboxServerAuthenticationMethods,
		/// <summary>
		/// The URL fragment of the Exchange Control Panel for VoiceMail Customization.
		/// </summary>
		// Token: 0x04001232 RID: 4658
		EcpVoicemailUrlFragment,
		/// <summary>
		/// The URL fragment of the Exchange Control Panel for Email Subscriptions.
		/// </summary>
		// Token: 0x04001233 RID: 4659
		EcpEmailSubscriptionsUrlFragment,
		/// <summary>
		/// The URL fragment of the Exchange Control Panel for Text Messaging.
		/// </summary>
		// Token: 0x04001234 RID: 4660
		EcpTextMessagingUrlFragment,
		/// <summary>
		/// The URL fragment of the Exchange Control Panel for Delivery Reports.
		/// </summary>
		// Token: 0x04001235 RID: 4661
		EcpDeliveryReportUrlFragment,
		/// <summary>
		/// The URL fragment of the Exchange Control Panel for RetentionPolicy Tags.
		/// </summary>
		// Token: 0x04001236 RID: 4662
		EcpRetentionPolicyTagsUrlFragment,
		/// <summary>
		/// The URL fragment of the Exchange Control Panel for Publishing.
		/// </summary>
		// Token: 0x04001237 RID: 4663
		EcpPublishingUrlFragment,
		/// <summary>
		/// The URL fragment of the Exchange Control Panel for photos.
		/// </summary>
		// Token: 0x04001238 RID: 4664
		EcpPhotoUrlFragment,
		/// <summary>
		/// The URL fragment of the Exchange Control Panel for People Connect.
		/// </summary>
		// Token: 0x04001239 RID: 4665
		EcpConnectUrlFragment,
		/// <summary>
		/// The URL fragment of the Exchange Control Panel for Team Mailbox.
		/// </summary>
		// Token: 0x0400123A RID: 4666
		EcpTeamMailboxUrlFragment,
		/// <summary>
		/// The URL fragment of the Exchange Control Panel for creating Team Mailbox.
		/// </summary>
		// Token: 0x0400123B RID: 4667
		EcpTeamMailboxCreatingUrlFragment,
		/// <summary>
		/// The URL fragment of the Exchange Control Panel for editing Team Mailbox.
		/// </summary>
		// Token: 0x0400123C RID: 4668
		EcpTeamMailboxEditingUrlFragment,
		/// <summary>
		/// The URL fragment of the Exchange Control Panel for installing extension.
		/// </summary>
		// Token: 0x0400123D RID: 4669
		EcpExtensionInstallationUrlFragment,
		/// <summary>
		/// The external URL of the Exchange Control Panel.
		/// </summary>
		// Token: 0x0400123E RID: 4670
		ExternalEcpUrl,
		/// <summary>
		/// The external URL of the Exchange Control Panel for VoiceMail Customization.
		/// </summary>
		// Token: 0x0400123F RID: 4671
		ExternalEcpVoicemailUrl,
		/// <summary>
		/// The external URL of the Exchange Control Panel for Email Subscriptions.
		/// </summary>
		// Token: 0x04001240 RID: 4672
		ExternalEcpEmailSubscriptionsUrl,
		/// <summary>
		/// The external URL of the Exchange Control Panel for Text Messaging.
		/// </summary>
		// Token: 0x04001241 RID: 4673
		ExternalEcpTextMessagingUrl,
		/// <summary>
		/// The external URL of the Exchange Control Panel for Delivery Reports.
		/// </summary>
		// Token: 0x04001242 RID: 4674
		ExternalEcpDeliveryReportUrl,
		/// <summary>
		/// The external URL of the Exchange Control Panel for RetentionPolicy Tags.
		/// </summary>
		// Token: 0x04001243 RID: 4675
		ExternalEcpRetentionPolicyTagsUrl,
		/// <summary>
		/// The external URL of the Exchange Control Panel for Publishing.
		/// </summary>
		// Token: 0x04001244 RID: 4676
		ExternalEcpPublishingUrl,
		/// <summary>
		/// The external URL of the Exchange Control Panel for photos.
		/// </summary>
		// Token: 0x04001245 RID: 4677
		ExternalEcpPhotoUrl,
		/// <summary>
		/// The external URL of the Exchange Control Panel for People Connect subscriptions.
		/// </summary>
		// Token: 0x04001246 RID: 4678
		ExternalEcpConnectUrl,
		/// <summary>
		/// The external URL of the Exchange Control Panel for Team Mailbox.
		/// </summary>
		// Token: 0x04001247 RID: 4679
		ExternalEcpTeamMailboxUrl,
		/// <summary>
		/// The external URL of the Exchange Control Panel for creating Team Mailbox.
		/// </summary>
		// Token: 0x04001248 RID: 4680
		ExternalEcpTeamMailboxCreatingUrl,
		/// <summary>
		/// The external URL of the Exchange Control Panel for editing Team Mailbox.
		/// </summary>
		// Token: 0x04001249 RID: 4681
		ExternalEcpTeamMailboxEditingUrl,
		/// <summary>
		/// The external URL of the Exchange Control Panel for hiding Team Mailbox.
		/// </summary>
		// Token: 0x0400124A RID: 4682
		ExternalEcpTeamMailboxHidingUrl,
		/// <summary>
		/// The external URL of the Exchange Control Panel for the extension installation.
		/// </summary>
		// Token: 0x0400124B RID: 4683
		ExternalEcpExtensionInstallationUrl,
		/// <summary>
		/// The external URL of the Exchange Web Services.
		/// </summary>
		// Token: 0x0400124C RID: 4684
		ExternalEwsUrl,
		/// <summary>
		/// The external URL of the Exchange Management Web Services.
		/// </summary>
		// Token: 0x0400124D RID: 4685
		ExternalEmwsUrl,
		/// <summary>
		/// The external URL of the Offline Address Book.
		/// </summary>
		// Token: 0x0400124E RID: 4686
		ExternalOABUrl,
		/// <summary>
		/// The external URL of the Photos service.
		/// </summary>
		// Token: 0x0400124F RID: 4687
		ExternalPhotosUrl,
		/// <summary>
		/// The external URL of the Unified Messaging services.
		/// </summary>
		// Token: 0x04001250 RID: 4688
		ExternalUMUrl,
		/// <summary>
		/// The external URLs of the Exchange web client.
		/// </summary>
		// Token: 0x04001251 RID: 4689
		ExternalWebClientUrls,
		/// <summary>
		/// Indicates that cross-organization sharing is enabled.
		/// </summary>
		// Token: 0x04001252 RID: 4690
		CrossOrganizationSharingEnabled,
		/// <summary>
		/// Collection of alternate mailboxes.
		/// </summary>
		// Token: 0x04001253 RID: 4691
		AlternateMailboxes,
		/// <summary>
		/// The version of the Client Access Server serving the request (e.g. 14.XX.YYY.ZZZ)
		/// </summary>
		// Token: 0x04001254 RID: 4692
		CasVersion,
		/// <summary>
		/// Comma-separated list of schema versions supported by Exchange Web Services. The schema version values
		/// will be the same as the values of the ExchangeServerVersion enumeration.
		/// </summary>
		// Token: 0x04001255 RID: 4693
		EwsSupportedSchemas,
		/// <summary>
		/// The internal connection settings list for pop protocol
		/// </summary>
		// Token: 0x04001256 RID: 4694
		InternalPop3Connections,
		/// <summary>
		/// The external connection settings list for pop protocol
		/// </summary>
		// Token: 0x04001257 RID: 4695
		ExternalPop3Connections,
		/// <summary>
		/// The internal connection settings list for imap4 protocol
		/// </summary>
		// Token: 0x04001258 RID: 4696
		InternalImap4Connections,
		/// <summary>
		/// The external connection settings list for imap4 protocol
		/// </summary>
		// Token: 0x04001259 RID: 4697
		ExternalImap4Connections,
		/// <summary>
		/// The internal connection settings list for smtp protocol
		/// </summary>
		// Token: 0x0400125A RID: 4698
		InternalSmtpConnections,
		/// <summary>
		/// The external connection settings list for smtp protocol
		/// </summary>
		// Token: 0x0400125B RID: 4699
		ExternalSmtpConnections,
		/// <summary>
		/// If set to "Off" then clients should not connect via this protocol.
		/// The protocol contents are for informational purposes only.
		/// </summary>
		// Token: 0x0400125C RID: 4700
		InternalServerExclusiveConnect,
		/// <summary>
		/// The version of the Exchange Web Services server ExternalEwsUrl is pointing to.
		/// </summary>
		// Token: 0x0400125D RID: 4701
		ExternalEwsVersion,
		/// <summary>
		/// Mobile Mailbox policy settings.
		/// </summary>
		// Token: 0x0400125E RID: 4702
		MobileMailboxPolicy,
		/// <summary>
		/// Document sharing locations and their settings.
		/// </summary>
		// Token: 0x0400125F RID: 4703
		DocumentSharingLocations,
		/// <summary>
		/// Whether the user account is an MSOnline account.
		/// </summary>
		// Token: 0x04001260 RID: 4704
		UserMSOnline,
		/// <summary>
		/// The authentication methods supported by the RPC client server.
		/// </summary>
		// Token: 0x04001261 RID: 4705
		InternalMailboxServerAuthenticationMethods,
		/// <summary>
		/// Version of the server hosting the user's mailbox.
		/// </summary>
		// Token: 0x04001262 RID: 4706
		MailboxVersion,
		/// <summary>
		/// Sharepoint MySite Host URL.
		/// </summary>
		// Token: 0x04001263 RID: 4707
		SPMySiteHostURL,
		/// <summary>
		/// Site mailbox creation URL in SharePoint.
		/// It's used by Outlook to create site mailbox from SharePoint directly.
		/// </summary>
		// Token: 0x04001264 RID: 4708
		SiteMailboxCreationURL,
		/// <summary>
		/// The FQDN of the server used for internal RPC/HTTP connectivity.
		/// </summary>
		// Token: 0x04001265 RID: 4709
		InternalRpcHttpServer,
		/// <summary>
		/// Indicates whether SSL is required for internal RPC/HTTP connectivity.
		/// </summary>
		// Token: 0x04001266 RID: 4710
		InternalRpcHttpConnectivityRequiresSsl,
		/// <summary>
		/// The authentication method used for internal RPC/HTTP connectivity.
		/// </summary>
		// Token: 0x04001267 RID: 4711
		InternalRpcHttpAuthenticationMethod,
		/// <summary>
		/// If set to "On" then clients should only connect via this protocol.
		/// </summary>
		// Token: 0x04001268 RID: 4712
		ExternalServerExclusiveConnect,
		/// <summary>
		/// If set, then clients can call the server via XTC
		/// </summary>
		// Token: 0x04001269 RID: 4713
		ExchangeRpcUrl,
		/// <summary>
		/// If set to false then clients should not show the GAL by default, but show the contact list.
		/// </summary>
		// Token: 0x0400126A RID: 4714
		ShowGalAsDefaultView,
		/// <summary>
		/// AutoDiscover Primary SMTP Address for the user.
		/// </summary>
		// Token: 0x0400126B RID: 4715
		AutoDiscoverSMTPAddress,
		/// <summary>
		/// The 'interop' external URL of the Exchange Web Services.
		/// By interop it means a URL to E14 (or later) server that can serve mailboxes
		/// that are hosted in downlevel server (E2K3 and earlier).
		/// </summary>
		// Token: 0x0400126C RID: 4716
		InteropExternalEwsUrl,
		/// <summary>
		/// Version of server InteropExternalEwsUrl is pointing to.
		/// </summary>
		// Token: 0x0400126D RID: 4717
		InteropExternalEwsVersion,
		/// <summary>
		/// Public Folder (Hierarchy) information
		/// </summary>
		// Token: 0x0400126E RID: 4718
		PublicFolderInformation,
		/// <summary>
		/// The version appropriate URL of the AutoDiscover service that should answer this query.
		/// </summary>
		// Token: 0x0400126F RID: 4719
		RedirectUrl,
		/// <summary>
		/// The URL of the Exchange Web Services for Office365 partners.
		/// </summary>
		// Token: 0x04001270 RID: 4720
		EwsPartnerUrl,
		/// <summary>
		/// SSL certificate name
		/// </summary>
		// Token: 0x04001271 RID: 4721
		CertPrincipalName,
		/// <summary>
		/// The grouping hint for certain clients.
		/// </summary>
		// Token: 0x04001272 RID: 4722
		GroupingInformation
	}
}
