using System;
using System.Collections;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.AdRotator.AdCreated" /> event of the <see cref="T:System.Web.UI.WebControls.AdRotator" /> control. This class cannot be inherited.</summary>
	// Token: 0x02000370 RID: 880
	public class AdCreatedEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.AdCreatedEventArgs" /> class.</summary>
		/// <param name="adProperties">A <see cref="T:System.Collections.IDictionary" /> containing the advertisement properties from the XML file. </param>
		// Token: 0x06002887 RID: 10375 RVA: 0x00082DCE File Offset: 0x00080FCE
		public AdCreatedEventArgs(IDictionary adProperties)
			: this(adProperties, null, null, null)
		{
		}

		// Token: 0x06002888 RID: 10376 RVA: 0x00082DDC File Offset: 0x00080FDC
		internal AdCreatedEventArgs(IDictionary adProperties, string imageUrlField, string navigateUrlField, string alternateTextField)
		{
			if (adProperties != null)
			{
				this.adProperties = adProperties;
				this.imageUrl = this.GetAdProperty("ImageUrl", imageUrlField);
				this.navigateUrl = this.GetAdProperty("NavigateUrl", navigateUrlField);
				this.alternateText = this.GetAdProperty("AlternateText", alternateTextField);
				this.hasWidth = this.GetUnitValue(adProperties, "Width", ref this.width);
				this.hasHeight = this.GetUnitValue(adProperties, "Height", ref this.height);
			}
		}

		/// <summary>Gets a <see cref="T:System.Collections.IDictionary" /> object that contains all the advertisement properties for the currently displayed advertisement.</summary>
		/// <returns>A <see cref="T:System.Collections.IDictionary" /> that contains a list of advertisement properties for the currently displayed advertisement. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x06002889 RID: 10377 RVA: 0x00082E81 File Offset: 0x00081081
		public IDictionary AdProperties
		{
			get
			{
				return this.adProperties;
			}
		}

		/// <summary>Gets or sets the alternate text displayed in the <see cref="T:System.Web.UI.WebControls.AdRotator" /> control when the advertisement image is unavailable. Browsers that support the ToolTips feature display this text as a ToolTip for the advertisement.</summary>
		/// <returns>The text displayed in place of the advertisement image if the image is unavailable. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x0600288A RID: 10378 RVA: 0x00082E89 File Offset: 0x00081089
		// (set) Token: 0x0600288B RID: 10379 RVA: 0x00082E91 File Offset: 0x00081091
		public string AlternateText
		{
			get
			{
				return this.alternateText;
			}
			set
			{
				this.alternateText = value;
			}
		}

		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x0600288C RID: 10380 RVA: 0x00082E9A File Offset: 0x0008109A
		internal bool HasHeight
		{
			get
			{
				return this.hasHeight;
			}
		}

		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x0600288D RID: 10381 RVA: 0x00082EA2 File Offset: 0x000810A2
		internal bool HasWidth
		{
			get
			{
				return this.hasWidth;
			}
		}

		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x0600288E RID: 10382 RVA: 0x00082EAA File Offset: 0x000810AA
		internal Unit Height
		{
			get
			{
				return this.height;
			}
		}

		/// <summary>Gets or sets the URL of an image to display in the <see cref="T:System.Web.UI.WebControls.AdRotator" /> control.</summary>
		/// <returns>The URL of an image to display in the <see cref="T:System.Web.UI.WebControls.AdRotator" /> control. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x0600288F RID: 10383 RVA: 0x00082EB2 File Offset: 0x000810B2
		// (set) Token: 0x06002890 RID: 10384 RVA: 0x00082EBA File Offset: 0x000810BA
		public string ImageUrl
		{
			get
			{
				return this.imageUrl;
			}
			set
			{
				this.imageUrl = value;
			}
		}

		/// <summary>Gets or sets the Web page to display when the <see cref="T:System.Web.UI.WebControls.AdRotator" /> control is clicked.</summary>
		/// <returns>The Web page to display when the <see cref="T:System.Web.UI.WebControls.AdRotator" /> control is clicked. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x06002891 RID: 10385 RVA: 0x00082EC3 File Offset: 0x000810C3
		// (set) Token: 0x06002892 RID: 10386 RVA: 0x00082ECB File Offset: 0x000810CB
		public string NavigateUrl
		{
			get
			{
				return this.navigateUrl;
			}
			set
			{
				this.navigateUrl = value;
			}
		}

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x06002893 RID: 10387 RVA: 0x00082ED4 File Offset: 0x000810D4
		internal Unit Width
		{
			get
			{
				return this.width;
			}
		}

		// Token: 0x06002894 RID: 10388 RVA: 0x00082EDC File Offset: 0x000810DC
		private string GetAdProperty(string defaultIndex, string keyIndex)
		{
			string text = (string.IsNullOrEmpty(keyIndex) ? defaultIndex : keyIndex);
			string text2 = ((this.adProperties == null) ? null : ((string)this.adProperties[text]));
			if (text2 != null)
			{
				return text2;
			}
			return string.Empty;
		}

		// Token: 0x06002895 RID: 10389 RVA: 0x00082F20 File Offset: 0x00081120
		private bool GetUnitValue(IDictionary properties, string keyIndex, ref Unit unitValue)
		{
			string text = properties[keyIndex] as string;
			if (!string.IsNullOrEmpty(text))
			{
				try
				{
					unitValue = Unit.Parse(text, CultureInfo.InvariantCulture);
				}
				catch
				{
					throw new FormatException(SR.GetString("AdRotator_invalid_integer_format", new object[]
					{
						text,
						keyIndex,
						typeof(Unit).FullName
					}));
				}
				return true;
			}
			return false;
		}

		// Token: 0x04001DFD RID: 7677
		internal const string ImageUrlElement = "ImageUrl";

		// Token: 0x04001DFE RID: 7678
		internal const string NavigateUrlElement = "NavigateUrl";

		// Token: 0x04001DFF RID: 7679
		internal const string AlternateTextElement = "AlternateText";

		// Token: 0x04001E00 RID: 7680
		private const string WidthElement = "Width";

		// Token: 0x04001E01 RID: 7681
		private const string HeightElement = "Height";

		// Token: 0x04001E02 RID: 7682
		private string imageUrl = string.Empty;

		// Token: 0x04001E03 RID: 7683
		private string navigateUrl = string.Empty;

		// Token: 0x04001E04 RID: 7684
		private string alternateText = string.Empty;

		// Token: 0x04001E05 RID: 7685
		private IDictionary adProperties;

		// Token: 0x04001E06 RID: 7686
		private bool hasHeight;

		// Token: 0x04001E07 RID: 7687
		private bool hasWidth;

		// Token: 0x04001E08 RID: 7688
		private Unit width;

		// Token: 0x04001E09 RID: 7689
		private Unit height;
	}
}
