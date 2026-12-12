using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Xml;
using Microsoft.Exchange.WebServices.Data;

namespace Microsoft.Exchange.WebServices.Autodiscover
{
	/// <summary>
	/// Represents the user Outlook configuration settings apply to.
	/// </summary>
	// Token: 0x02000026 RID: 38
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal sealed class OutlookUser
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Autodiscover.OutlookUser" /> class.
		/// </summary>
		// Token: 0x060001D7 RID: 471 RVA: 0x00008F35 File Offset: 0x00007F35
		internal OutlookUser()
		{
		}

		/// <summary>
		/// Load from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		// Token: 0x060001D8 RID: 472 RVA: 0x00008F40 File Offset: 0x00007F40
		internal void LoadFromXml(EwsXmlReader reader)
		{
			do
			{
				reader.Read();
				if (reader.NodeType == XmlNodeType.Element)
				{
					string localName;
					if ((localName = reader.LocalName) != null)
					{
						if (localName == "DisplayName")
						{
							this.displayName = reader.ReadElementValue();
							goto IL_008D;
						}
						if (localName == "LegacyDN")
						{
							this.legacyDN = reader.ReadElementValue();
							goto IL_008D;
						}
						if (localName == "DeploymentId")
						{
							this.deploymentId = reader.ReadElementValue();
							goto IL_008D;
						}
						if (localName == "AutoDiscoverSMTPAddress")
						{
							this.autodiscoverAMTPAddress = reader.ReadElementValue();
							goto IL_008D;
						}
					}
					reader.SkipCurrentElement();
				}
				IL_008D:;
			}
			while (!reader.IsEndElement(XmlNamespace.NotSpecified, "User"));
		}

		/// <summary>
		/// Convert OutlookUser to GetUserSettings response.
		/// </summary>
		/// <param name="requestedSettings">The requested settings.</param>
		/// <param name="response">The response.</param>
		// Token: 0x060001D9 RID: 473 RVA: 0x00009008 File Offset: 0x00008008
		internal void ConvertToUserSettings(List<UserSettingName> requestedSettings, GetUserSettingsResponse response)
		{
			IEnumerable<KeyValuePair<UserSettingName, Func<OutlookUser, string>>> enumerable = OutlookUser.converterDictionary.Member.Where<KeyValuePair<UserSettingName, Func<OutlookUser, string>>>((KeyValuePair<UserSettingName, Func<OutlookUser, string>> converter) => requestedSettings.Contains(converter.Key));
			foreach (KeyValuePair<UserSettingName, Func<OutlookUser, string>> keyValuePair in enumerable)
			{
				string text = keyValuePair.Value(this);
				if (!string.IsNullOrEmpty(text))
				{
					response.Settings[keyValuePair.Key] = text;
				}
			}
		}

		/// <summary>
		/// Gets the available user settings.
		/// </summary>
		/// <value>The available user settings.</value>
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001DA RID: 474 RVA: 0x000090A0 File Offset: 0x000080A0
		internal static IEnumerable<UserSettingName> AvailableUserSettings
		{
			get
			{
				return OutlookUser.converterDictionary.Member.Keys;
			}
		}

		/// <summary>
		/// Converters to translate Outlook user settings.
		/// Each entry maps to a lambda expression used to get the matching property from the OutlookUser instance. 
		/// </summary>
		// Token: 0x04000106 RID: 262
		private static LazyMember<Dictionary<UserSettingName, Func<OutlookUser, string>>> converterDictionary = new LazyMember<Dictionary<UserSettingName, Func<OutlookUser, string>>>(delegate
		{
			Dictionary<UserSettingName, Func<OutlookUser, string>> dictionary = new Dictionary<UserSettingName, Func<OutlookUser, string>>();
			dictionary.Add(UserSettingName.UserDisplayName, (OutlookUser u) => u.displayName);
			dictionary.Add(UserSettingName.UserDN, (OutlookUser u) => u.legacyDN);
			dictionary.Add(UserSettingName.UserDeploymentId, (OutlookUser u) => u.deploymentId);
			dictionary.Add(UserSettingName.AutoDiscoverSMTPAddress, (OutlookUser u) => u.autodiscoverAMTPAddress);
			return dictionary;
		});

		// Token: 0x04000107 RID: 263
		private string displayName;

		// Token: 0x04000108 RID: 264
		private string legacyDN;

		// Token: 0x04000109 RID: 265
		private string deploymentId;

		// Token: 0x0400010A RID: 266
		private string autodiscoverAMTPAddress;
	}
}
