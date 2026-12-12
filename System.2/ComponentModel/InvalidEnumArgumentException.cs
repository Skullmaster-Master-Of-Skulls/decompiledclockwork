using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>The exception thrown when using invalid arguments that are enumerators.</summary>
	// Token: 0x02000571 RID: 1393
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[Serializable]
	public class InvalidEnumArgumentException : ArgumentException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.InvalidEnumArgumentException" /> class without a message.</summary>
		// Token: 0x060033C0 RID: 13248 RVA: 0x000E38C6 File Offset: 0x000E1AC6
		public InvalidEnumArgumentException()
			: this(null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.InvalidEnumArgumentException" /> class with the specified message.</summary>
		/// <param name="message">The message to display with this exception.</param>
		// Token: 0x060033C1 RID: 13249 RVA: 0x000E38CF File Offset: 0x000E1ACF
		public InvalidEnumArgumentException(string message)
			: base(message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.InvalidEnumArgumentException" /> class with the specified detailed description and the specified exception.</summary>
		/// <param name="message">A detailed description of the error.</param>
		/// <param name="innerException">A reference to the inner exception that is the cause of this exception.</param>
		// Token: 0x060033C2 RID: 13250 RVA: 0x000E38D8 File Offset: 0x000E1AD8
		public InvalidEnumArgumentException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.InvalidEnumArgumentException" /> class with a message generated from the argument, the invalid value, and an enumeration class.</summary>
		/// <param name="argumentName">The name of the argument that caused the exception.</param>
		/// <param name="invalidValue">The value of the argument that failed.</param>
		/// <param name="enumClass">A <see cref="T:System.Type" /> that represents the enumeration class with the valid values.</param>
		// Token: 0x060033C3 RID: 13251 RVA: 0x000E38E2 File Offset: 0x000E1AE2
		public InvalidEnumArgumentException(string argumentName, int invalidValue, Type enumClass)
			: base(SR.GetString("InvalidEnumArgument", new object[]
			{
				argumentName,
				invalidValue.ToString(CultureInfo.CurrentCulture),
				enumClass.Name
			}), argumentName)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.InvalidEnumArgumentException" /> class using the specified serialization data and context.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to be used for deserialization.</param>
		/// <param name="context">The destination to be used for deserialization.</param>
		// Token: 0x060033C4 RID: 13252 RVA: 0x000E3917 File Offset: 0x000E1B17
		protected InvalidEnumArgumentException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
