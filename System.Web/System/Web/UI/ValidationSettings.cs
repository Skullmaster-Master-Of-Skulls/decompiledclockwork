using System;
using System.Configuration;
using System.Web.Util;

namespace System.Web.UI
{
	/// <summary>Provides client validation settings for the application.</summary>
	// Token: 0x02000323 RID: 803
	public static class ValidationSettings
	{
		/// <summary>Gets or sets the client validation mode for the application.</summary>
		/// <returns>The client validation mode for the application.</returns>
		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x060025A6 RID: 9638 RVA: 0x0007C450 File Offset: 0x0007A650
		// (set) Token: 0x060025A7 RID: 9639 RVA: 0x0007C4C3 File Offset: 0x0007A6C3
		public static UnobtrusiveValidationMode UnobtrusiveValidationMode
		{
			get
			{
				if (ValidationSettings._unobtrusiveValidationMode == null)
				{
					string text = ConfigurationManager.AppSettings["ValidationSettings:UnobtrusiveValidationMode"];
					object obj = PropertyConverter.EnumFromString(typeof(UnobtrusiveValidationMode), text);
					if (obj == null)
					{
						ValidationSettings._unobtrusiveValidationMode = new UnobtrusiveValidationMode?(BinaryCompatibility.Current.TargetsAtLeastFramework45 ? UnobtrusiveValidationMode.WebForms : UnobtrusiveValidationMode.None);
					}
					else
					{
						ValidationSettings._unobtrusiveValidationMode = new UnobtrusiveValidationMode?((UnobtrusiveValidationMode)obj);
					}
				}
				return ValidationSettings._unobtrusiveValidationMode.Value;
			}
			set
			{
				if (value < UnobtrusiveValidationMode.None || value > UnobtrusiveValidationMode.WebForms)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				ValidationSettings._unobtrusiveValidationMode = new UnobtrusiveValidationMode?(value);
			}
		}

		// Token: 0x04001D76 RID: 7542
		private static UnobtrusiveValidationMode? _unobtrusiveValidationMode;
	}
}
