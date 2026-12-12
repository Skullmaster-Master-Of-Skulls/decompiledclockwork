using System;
using System.Configuration;
using System.IO;

namespace System.Xml.Serialization.Configuration
{
	/// <summary>Validates the rules governing the use of the tempFilesLocation configuration switch. </summary>
	// Token: 0x020001D3 RID: 467
	public class RootedPathValidator : ConfigurationValidatorBase
	{
		/// <summary>Determines whether the type of the object can be validated.</summary>
		/// <param name="type">The type of the object.</param>
		/// <returns>
		///     <see langword="true" /> if the <paramref name="type" /> parameter matches a valid <see langword="XMLSerializer" /> object; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001F79 RID: 8057 RVA: 0x000AA9E1 File Offset: 0x000A8BE1
		public override bool CanValidate(Type type)
		{
			return type == typeof(string);
		}

		/// <summary>Determines whether the value of an object is valid.</summary>
		/// <param name="value">The value of an object.</param>
		// Token: 0x06001F7A RID: 8058 RVA: 0x000AA9F4 File Offset: 0x000A8BF4
		public override void Validate(object value)
		{
			string text = value as string;
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			text = text.Trim();
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			if (!Path.IsPathRooted(text))
			{
				throw new ConfigurationErrorsException();
			}
			char c = text[0];
			if (c == Path.DirectorySeparatorChar || c == Path.AltDirectorySeparatorChar)
			{
				throw new ConfigurationErrorsException();
			}
		}
	}
}
