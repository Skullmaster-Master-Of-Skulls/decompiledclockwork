using System;
using System.ComponentModel;
using System.Configuration;
using System.Globalization;
using System.Security.Permissions;

namespace System.Web.Configuration
{
	/// <summary>Provides methods for converting <see cref="T:System.Web.Configuration.MachineKeyValidation" /> objects to and from strings.</summary>
	// Token: 0x02000712 RID: 1810
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class MachineKeyValidationConverter : ConfigurationConverterBase
	{
		/// <summary>Converts a <see cref="T:System.Web.Configuration.MachineKeyValidation" /> value to the string representation of that value.</summary>
		/// <param name="ctx">This parameter is not used.</param>
		/// <param name="ci">This parameter is not used.</param>
		/// <param name="value">The <see cref="T:System.Web.Configuration.MachineKeyValidation" /> to be converted.</param>
		/// <param name="type">This parameter is not used.</param>
		/// <returns>A string representing a <see cref="T:System.Web.Configuration.MachineKeyValidation" /> value.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="value" /> parameter is not one of the expected enumerated values.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="value" /> parameter is not a <see cref="T:System.Web.Configuration.MachineKeyValidation" /> object.</exception>
		// Token: 0x06005712 RID: 22290 RVA: 0x0013001C File Offset: 0x0012E21C
		public override object ConvertTo(ITypeDescriptorContext ctx, CultureInfo ci, object value, Type type)
		{
			if (!(value is MachineKeyValidation))
			{
				throw new ArgumentException(SR.GetString("Config_Invalid_enum_value", new object[] { "SHA1, MD5, 3DES, AES, HMACSHA256, HMACSHA384, HMACSHA512" }));
			}
			return MachineKeyValidationConverter.ConvertFromEnum((MachineKeyValidation)value);
		}

		/// <summary>Converts a string to the equivalent <see cref="T:System.Web.Configuration.MachineKeyValidation" /> value.</summary>
		/// <param name="ctx">This parameter is not used.</param>
		/// <param name="ci">This parameter is not used.</param>
		/// <param name="data">The string to convert.</param>
		/// <returns>The equivalent <see cref="T:System.Web.Configuration.MachineKeyValidation" /> value.</returns>
		/// <exception cref="T:System.ArgumentException">The data is not one of the expected strings.</exception>
		// Token: 0x06005713 RID: 22291 RVA: 0x0013004F File Offset: 0x0012E24F
		public override object ConvertFrom(ITypeDescriptorContext ctx, CultureInfo ci, object data)
		{
			return MachineKeyValidationConverter.ConvertToEnum((string)data);
		}

		// Token: 0x06005714 RID: 22292 RVA: 0x00130064 File Offset: 0x0012E264
		internal static string ConvertFromEnum(MachineKeyValidation enumValue)
		{
			switch (enumValue)
			{
			case MachineKeyValidation.MD5:
				return "MD5";
			case MachineKeyValidation.SHA1:
				return "SHA1";
			case MachineKeyValidation.TripleDES:
				return "3DES";
			case MachineKeyValidation.AES:
				return "AES";
			case MachineKeyValidation.HMACSHA256:
				return "HMACSHA256";
			case MachineKeyValidation.HMACSHA384:
				return "HMACSHA384";
			case MachineKeyValidation.HMACSHA512:
				return "HMACSHA512";
			default:
				throw new ArgumentException(SR.GetString("Wrong_validation_enum"));
			}
		}

		// Token: 0x06005715 RID: 22293 RVA: 0x001300D0 File Offset: 0x0012E2D0
		internal static MachineKeyValidation ConvertToEnum(string strValue)
		{
			if (strValue == null)
			{
				return MachineKeyValidation.SHA1;
			}
			uint num = <PrivateImplementationDetails>.ComputeStringHash(strValue);
			if (num <= 1416239282U)
			{
				if (num != 415037492U)
				{
					if (num != 957249328U)
					{
						if (num == 1416239282U)
						{
							if (strValue == "3DES")
							{
								return MachineKeyValidation.TripleDES;
							}
						}
					}
					else if (strValue == "HMACSHA512")
					{
						return MachineKeyValidation.HMACSHA512;
					}
				}
				else if (strValue == "SHA1")
				{
					return MachineKeyValidation.SHA1;
				}
			}
			else if (num <= 2012598173U)
			{
				if (num != 1935726387U)
				{
					if (num == 2012598173U)
					{
						if (strValue == "HMACSHA384")
						{
							return MachineKeyValidation.HMACSHA384;
						}
					}
				}
				else if (strValue == "MD5")
				{
					return MachineKeyValidation.MD5;
				}
			}
			else if (num != 2018892245U)
			{
				if (num == 2893537640U)
				{
					if (strValue == "AES")
					{
						return MachineKeyValidation.AES;
					}
				}
			}
			else if (strValue == "HMACSHA256")
			{
				return MachineKeyValidation.HMACSHA256;
			}
			if (strValue.StartsWith("alg:", StringComparison.Ordinal))
			{
				return MachineKeyValidation.Custom;
			}
			throw new ArgumentException(SR.GetString("Wrong_validation_enum"));
		}
	}
}
