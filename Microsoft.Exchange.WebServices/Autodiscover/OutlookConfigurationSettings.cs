using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Exchange.WebServices.Data;

namespace Microsoft.Exchange.WebServices.Autodiscover
{
	/// <summary>
	/// Represents Outlook configuration settings.
	/// </summary>
	// Token: 0x02000024 RID: 36
	internal sealed class OutlookConfigurationSettings : ConfigurationSettingsBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Autodiscover.OutlookConfigurationSettings" /> class.
		/// </summary>
		// Token: 0x06000176 RID: 374 RVA: 0x000074B3 File Offset: 0x000064B3
		public OutlookConfigurationSettings()
		{
			this.user = new OutlookUser();
			this.account = new OutlookAccount();
		}

		/// <summary>
		/// Determines whether user setting is available in the OutlookConfiguration or not.
		/// </summary>
		/// <param name="setting">The setting.</param>
		/// <returns>True if user setting is available, otherwise, false.
		/// </returns>
		// Token: 0x06000177 RID: 375 RVA: 0x000074D1 File Offset: 0x000064D1
		internal static bool IsAvailableUserSetting(UserSettingName setting)
		{
			return OutlookConfigurationSettings.allOutlookProviderSettings.Member.Contains(setting);
		}

		/// <summary>
		/// Gets the namespace that defines the settings.
		/// </summary>
		/// <returns>The namespace that defines the settings.</returns>
		// Token: 0x06000178 RID: 376 RVA: 0x000074E3 File Offset: 0x000064E3
		internal override string GetNamespace()
		{
			return "http://schemas.microsoft.com/exchange/autodiscover/outlook/responseschema/2006a";
		}

		/// <summary>
		/// Makes this instance a redirection response.
		/// </summary>
		/// <param name="redirectUrl">The redirect URL.</param>
		// Token: 0x06000179 RID: 377 RVA: 0x000074EC File Offset: 0x000064EC
		internal override void MakeRedirectionResponse(Uri redirectUrl)
		{
			this.account = new OutlookAccount
			{
				RedirectTarget = redirectUrl.ToString(),
				ResponseType = AutodiscoverResponseType.RedirectUrl
			};
		}

		/// <summary>
		/// Tries to read the current XML element.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <returns>True is the current element was read, false otherwise.</returns>
		// Token: 0x0600017A RID: 378 RVA: 0x0000751C File Offset: 0x0000651C
		internal override bool TryReadCurrentXmlElement(EwsXmlReader reader)
		{
			if (!base.TryReadCurrentXmlElement(reader))
			{
				string localName;
				if ((localName = reader.LocalName) != null)
				{
					if (localName == "User")
					{
						this.user.LoadFromXml(reader);
						return true;
					}
					if (localName == "Account")
					{
						this.account.LoadFromXml(reader);
						return true;
					}
				}
				reader.SkipCurrentElement();
				return false;
			}
			return true;
		}

		/// <summary>
		/// Convert OutlookConfigurationSettings to GetUserSettings response.
		/// </summary>
		/// <param name="smtpAddress">SMTP address requested.</param>
		/// <param name="requestedSettings">The requested settings.</param>
		/// <returns>GetUserSettingsResponse</returns>
		// Token: 0x0600017B RID: 379 RVA: 0x00007580 File Offset: 0x00006580
		internal override GetUserSettingsResponse ConvertSettings(string smtpAddress, List<UserSettingName> requestedSettings)
		{
			GetUserSettingsResponse getUserSettingsResponse = new GetUserSettingsResponse();
			getUserSettingsResponse.SmtpAddress = smtpAddress;
			if (base.Error != null)
			{
				getUserSettingsResponse.ErrorCode = AutodiscoverErrorCode.InternalServerError;
				getUserSettingsResponse.ErrorMessage = base.Error.Message;
			}
			else
			{
				switch (this.ResponseType)
				{
				case AutodiscoverResponseType.Error:
					getUserSettingsResponse.ErrorCode = AutodiscoverErrorCode.InternalServerError;
					getUserSettingsResponse.ErrorMessage = Strings.InvalidAutodiscoverServiceResponse;
					break;
				case AutodiscoverResponseType.RedirectUrl:
					getUserSettingsResponse.ErrorCode = AutodiscoverErrorCode.RedirectUrl;
					getUserSettingsResponse.ErrorMessage = string.Empty;
					getUserSettingsResponse.RedirectTarget = this.RedirectTarget;
					break;
				case AutodiscoverResponseType.RedirectAddress:
					getUserSettingsResponse.ErrorCode = AutodiscoverErrorCode.RedirectAddress;
					getUserSettingsResponse.ErrorMessage = string.Empty;
					getUserSettingsResponse.RedirectTarget = this.RedirectTarget;
					break;
				case AutodiscoverResponseType.Success:
					getUserSettingsResponse.ErrorCode = AutodiscoverErrorCode.NoError;
					getUserSettingsResponse.ErrorMessage = string.Empty;
					this.user.ConvertToUserSettings(requestedSettings, getUserSettingsResponse);
					this.account.ConvertToUserSettings(requestedSettings, getUserSettingsResponse);
					this.ReportUnsupportedSettings(requestedSettings, getUserSettingsResponse);
					break;
				default:
					EwsUtilities.Assert(false, "OutlookConfigurationSettings.ConvertSettings", "An unexpected error has occured. This code path should never be reached.");
					break;
				}
			}
			return getUserSettingsResponse;
		}

		/// <summary>
		/// Reports any requested user settings that aren't supported by the Outlook provider.
		/// </summary>
		/// <param name="requestedSettings">The requested settings.</param>
		/// <param name="response">The response.</param>
		// Token: 0x0600017C RID: 380 RVA: 0x00007690 File Offset: 0x00006690
		private void ReportUnsupportedSettings(List<UserSettingName> requestedSettings, GetUserSettingsResponse response)
		{
			IEnumerable<UserSettingName> enumerable = requestedSettings.Where<UserSettingName>((UserSettingName setting) => !OutlookConfigurationSettings.IsAvailableUserSetting(setting));
			foreach (UserSettingName userSettingName in enumerable)
			{
				UserSettingError userSettingError = new UserSettingError
				{
					ErrorCode = AutodiscoverErrorCode.InvalidSetting,
					SettingName = userSettingName.ToString(),
					ErrorMessage = string.Format(Strings.AutodiscoverInvalidSettingForOutlookProvider, userSettingName.ToString())
				};
				response.UserSettingErrors.Add(userSettingError);
			}
		}

		/// <summary>
		/// Gets the type of the response.
		/// </summary>
		/// <value>The type of the response.</value>
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600017D RID: 381 RVA: 0x00007748 File Offset: 0x00006748
		internal override AutodiscoverResponseType ResponseType
		{
			get
			{
				if (this.account != null)
				{
					return this.account.ResponseType;
				}
				return AutodiscoverResponseType.Error;
			}
		}

		/// <summary>
		/// Gets the redirect target.
		/// </summary>
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600017E RID: 382 RVA: 0x0000775F File Offset: 0x0000675F
		internal override string RedirectTarget
		{
			get
			{
				return this.account.RedirectTarget;
			}
		}

		/// <summary>
		/// All user settings that are available from the Outlook provider.
		/// </summary>
		// Token: 0x04000088 RID: 136
		private static LazyMember<List<UserSettingName>> allOutlookProviderSettings = new LazyMember<List<UserSettingName>>(delegate
		{
			List<UserSettingName> list = new List<UserSettingName>();
			list.AddRange(OutlookUser.AvailableUserSettings);
			list.AddRange(OutlookProtocol.AvailableUserSettings);
			list.Add(UserSettingName.AlternateMailboxes);
			return list;
		});

		// Token: 0x04000089 RID: 137
		private OutlookUser user;

		// Token: 0x0400008A RID: 138
		private OutlookAccount account;
	}
}
