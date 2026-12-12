using System;
using System.Collections;
using System.ComponentModel.Design;
using System.Security.Permissions;

namespace System.Messaging.Design
{
	/// <summary>Provides basic design-time functionality for the <see cref="T:System.Messaging.Message" /> class.</summary>
	// Token: 0x0200000C RID: 12
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class MessageDesigner : ComponentDesigner
	{
		/// <summary>Modifies the set of properties that the designer exposes through the <see cref="T:System.ComponentModel.TypeDescriptor" /> class.</summary>
		/// <param name="properties">A <see cref="T:System.Collections.IDictionary" /> that contains the set of properties to filter for the component.</param>
		// Token: 0x06000020 RID: 32 RVA: 0x000032B4 File Offset: 0x000014B4
		protected override void PreFilterProperties(IDictionary properties)
		{
			base.PreFilterProperties(properties);
			RuntimeComponentFilter.FilterProperties(properties, new string[]
			{
				"EncryptionAlgorithm", "BodyType", "DigitalSignature", "UseJournalQueue", "SenderCertificate", "ConnectorType", "TransactionStatusQueue", "UseDeadLetterQueue", "UseTracing", "UseAuthentication",
				"TimeToReachQueue", "HashAlgorithm", "Priority", "BodyStream", "DestinationSymmetricKey", "AppSpecific", "ResponseQueue", "AuthenticationProviderName", "Recoverable", "UseEncryption",
				"AttachSenderId", "CorrelationId", "AdministrationQueue", "AuthenticationProviderType", "TimeToBeReceived", "AcknowledgeType", "Label", "Extension"
			}, null);
		}
	}
}
