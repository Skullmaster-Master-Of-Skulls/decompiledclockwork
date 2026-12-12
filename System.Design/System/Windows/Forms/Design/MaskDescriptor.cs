using System;
using System.ComponentModel;
using System.Design;
using System.Globalization;
using System.Threading;

namespace System.Windows.Forms.Design
{
	/// <summary>Defines a set of members for derived classes to provide options for the masked text box UI type editor.</summary>
	// Token: 0x0200030F RID: 783
	public abstract class MaskDescriptor
	{
		/// <summary>Gets the mask being defined.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the mask being defined.</returns>
		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x06001EE6 RID: 7910
		public abstract string Mask { get; }

		/// <summary>Gets the user-friendly name of the mask.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the name or brief description of the <see cref="P:System.Windows.Forms.Design.MaskDescriptor.Mask" />.</returns>
		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x06001EE7 RID: 7911
		public abstract string Name { get; }

		/// <summary>Gets a sample of a formatted string for the mask.</summary>
		/// <returns>A <see cref="T:System.String" /> containing text that is formatted by using the <see cref="P:System.Windows.Forms.Design.MaskDescriptor.Mask" />.</returns>
		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x06001EE8 RID: 7912
		public abstract string Sample { get; }

		/// <summary>Gets the type providing validation associated with the mask.</summary>
		/// <returns>The <see cref="T:System.Type" /> that the formatted string is validated against.</returns>
		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06001EE9 RID: 7913
		public abstract Type ValidatingType { get; }

		/// <summary>Gets the <see cref="T:System.Globalization.CultureInfo" /> representing the locale the mask is authored for.</summary>
		/// <returns>A <see cref="T:System.Globalization.CultureInfo" /> representing the locale the mask is authored for.</returns>
		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06001EEA RID: 7914 RVA: 0x000B8C90 File Offset: 0x000B6E90
		public virtual CultureInfo Culture
		{
			get
			{
				return Thread.CurrentThread.CurrentCulture;
			}
		}

		/// <summary>Returns a value indicating whether the specified mask descriptor is valid and can be added to the masks list.</summary>
		/// <param name="maskDescriptor">The mask descriptor to test for validity.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="maskDescriptor" /> is valid; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001EEB RID: 7915 RVA: 0x000B8C9C File Offset: 0x000B6E9C
		public static bool IsValidMaskDescriptor(MaskDescriptor maskDescriptor)
		{
			string text;
			return MaskDescriptor.IsValidMaskDescriptor(maskDescriptor, out text);
		}

		/// <summary>Returns a value indicating whether the specified mask descriptor is valid, and provides an error description if it is not valid.</summary>
		/// <param name="maskDescriptor">The mask descriptor to test for validity.</param>
		/// <param name="validationErrorDescription">A string representing a validation error. If no validation error occurred, the <paramref name="validationErrorDescription" /> is <see cref="F:System.String.Empty" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="maskDescriptor" /> is valid; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001EEC RID: 7916 RVA: 0x000B8CB4 File Offset: 0x000B6EB4
		public static bool IsValidMaskDescriptor(MaskDescriptor maskDescriptor, out string validationErrorDescription)
		{
			validationErrorDescription = string.Empty;
			if (maskDescriptor == null)
			{
				validationErrorDescription = SR.GetString("MaskDescriptorNull");
				return false;
			}
			if (string.IsNullOrEmpty(maskDescriptor.Mask) || string.IsNullOrEmpty(maskDescriptor.Name) || string.IsNullOrEmpty(maskDescriptor.Sample))
			{
				validationErrorDescription = SR.GetString("MaskDescriptorNullOrEmptyRequiredProperty");
				return false;
			}
			MaskedTextProvider maskedTextProvider = new MaskedTextProvider(maskDescriptor.Mask, maskDescriptor.Culture);
			MaskedTextBox maskedTextBox = new MaskedTextBox(maskedTextProvider);
			maskedTextBox.SkipLiterals = true;
			maskedTextBox.ResetOnPrompt = true;
			maskedTextBox.ResetOnSpace = true;
			maskedTextBox.ValidatingType = maskDescriptor.ValidatingType;
			maskedTextBox.FormatProvider = maskDescriptor.Culture;
			maskedTextBox.Culture = maskDescriptor.Culture;
			maskedTextBox.TypeValidationCompleted += MaskDescriptor.maskedTextBox1_TypeValidationCompleted;
			maskedTextBox.MaskInputRejected += MaskDescriptor.maskedTextBox1_MaskInputRejected;
			maskedTextBox.Text = maskDescriptor.Sample;
			if (maskedTextBox.Tag == null && maskDescriptor.ValidatingType != null)
			{
				maskedTextBox.ValidateText();
			}
			if (maskedTextBox.Tag != null)
			{
				validationErrorDescription = maskedTextBox.Tag.ToString();
			}
			return validationErrorDescription.Length == 0;
		}

		// Token: 0x06001EED RID: 7917 RVA: 0x000B8DCC File Offset: 0x000B6FCC
		private static void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
		{
			MaskedTextBox maskedTextBox = sender as MaskedTextBox;
			maskedTextBox.Tag = MaskedTextBoxDesigner.GetMaskInputRejectedErrorMessage(e);
		}

		// Token: 0x06001EEE RID: 7918 RVA: 0x000B8DEC File Offset: 0x000B6FEC
		private static void maskedTextBox1_TypeValidationCompleted(object sender, TypeValidationEventArgs e)
		{
			if (!e.IsValidInput)
			{
				MaskedTextBox maskedTextBox = sender as MaskedTextBox;
				maskedTextBox.Tag = e.Message;
			}
		}

		/// <summary>Determines whether the specified <see cref="T:System.Windows.Forms.Design.MaskDescriptor" /> is equal to the current <see cref="T:System.Windows.Forms.Design.MaskDescriptor" />.</summary>
		/// <param name="maskDescriptor">The <see cref="T:System.Windows.Forms.Design.MaskDescriptor" /> to compare with the current <see cref="T:System.Windows.Forms.Design.MaskDescriptor" />.</param>
		/// <returns>
		///   <see langword="true" /> if the specified <see cref="T:System.Windows.Forms.Design.MaskDescriptor" /> is equal to the current <see cref="T:System.Windows.Forms.Design.MaskDescriptor" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001EEF RID: 7919 RVA: 0x000B8E14 File Offset: 0x000B7014
		public override bool Equals(object maskDescriptor)
		{
			MaskDescriptor maskDescriptor2 = maskDescriptor as MaskDescriptor;
			if (!MaskDescriptor.IsValidMaskDescriptor(maskDescriptor2) || !MaskDescriptor.IsValidMaskDescriptor(this))
			{
				return this == maskDescriptor;
			}
			return this.Mask == maskDescriptor2.Mask && this.ValidatingType == maskDescriptor2.ValidatingType;
		}

		/// <summary>Serves as a hash function for a particular type.</summary>
		/// <returns>A hash code for the current <see cref="T:System.Object" />.</returns>
		// Token: 0x06001EF0 RID: 7920 RVA: 0x000B8E64 File Offset: 0x000B7064
		public override int GetHashCode()
		{
			string text = this.Mask;
			if (this.ValidatingType != null)
			{
				text += this.ValidatingType.ToString();
			}
			return text.GetHashCode();
		}

		/// <summary>Returns a string that represents the current object.</summary>
		/// <returns>A string that represents the current object.</returns>
		// Token: 0x06001EF1 RID: 7921 RVA: 0x000B8EA0 File Offset: 0x000B70A0
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, "{0}<Name={1}, Mask={2}, ValidatingType={3}", new object[]
			{
				base.GetType(),
				(this.Name != null) ? this.Name : "null",
				(this.Mask != null) ? this.Mask : "null",
				(this.ValidatingType != null) ? this.ValidatingType.ToString() : "null"
			});
		}
	}
}
