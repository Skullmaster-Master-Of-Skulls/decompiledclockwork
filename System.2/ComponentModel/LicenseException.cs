using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Represents the exception thrown when a component cannot be granted a license.</summary>
	// Token: 0x0200057C RID: 1404
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[Serializable]
	public class LicenseException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.LicenseException" /> class for the type of component that was denied a license.</summary>
		/// <param name="type">A <see cref="T:System.Type" /> that represents the type of component that was not granted a license.</param>
		// Token: 0x060033E4 RID: 13284 RVA: 0x000E393C File Offset: 0x000E1B3C
		public LicenseException(Type type)
			: this(type, null, SR.GetString("LicExceptionTypeOnly", new object[] { type.FullName }))
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.LicenseException" /> class for the type and the instance of the component that was denied a license.</summary>
		/// <param name="type">A <see cref="T:System.Type" /> that represents the type of component that was not granted a license.</param>
		/// <param name="instance">The instance of the component that was not granted a license.</param>
		// Token: 0x060033E5 RID: 13285 RVA: 0x000E395F File Offset: 0x000E1B5F
		public LicenseException(Type type, object instance)
			: this(type, null, SR.GetString("LicExceptionTypeAndInstance", new object[]
			{
				type.FullName,
				instance.GetType().FullName
			}))
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.LicenseException" /> class for the type and the instance of the component that was denied a license, along with a message to display.</summary>
		/// <param name="type">A <see cref="T:System.Type" /> that represents the type of component that was not granted a license.</param>
		/// <param name="instance">The instance of the component that was not granted a license.</param>
		/// <param name="message">The exception message to display.</param>
		// Token: 0x060033E6 RID: 13286 RVA: 0x000E3990 File Offset: 0x000E1B90
		public LicenseException(Type type, object instance, string message)
			: base(message)
		{
			this.type = type;
			this.instance = instance;
			base.HResult = -2146232063;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.LicenseException" /> class for the type and the instance of the component that was denied a license, along with a message to display and the original exception thrown.</summary>
		/// <param name="type">A <see cref="T:System.Type" /> that represents the type of component that was not granted a license.</param>
		/// <param name="instance">The instance of the component that was not granted a license.</param>
		/// <param name="message">The exception message to display.</param>
		/// <param name="innerException">An <see cref="T:System.Exception" /> that represents the original exception.</param>
		// Token: 0x060033E7 RID: 13287 RVA: 0x000E39B2 File Offset: 0x000E1BB2
		public LicenseException(Type type, object instance, string message, Exception innerException)
			: base(message, innerException)
		{
			this.type = type;
			this.instance = instance;
			base.HResult = -2146232063;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.LicenseException" /> class with the given <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" />.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to be used for deserialization.</param>
		/// <param name="context">The destination to be used for deserialization.</param>
		// Token: 0x060033E8 RID: 13288 RVA: 0x000E39D8 File Offset: 0x000E1BD8
		protected LicenseException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this.type = (Type)info.GetValue("type", typeof(Type));
			this.instance = info.GetValue("instance", typeof(object));
		}

		/// <summary>Gets the type of the component that was not granted a license.</summary>
		/// <returns>A <see cref="T:System.Type" /> that represents the type of component that was not granted a license.</returns>
		// Token: 0x17000CB1 RID: 3249
		// (get) Token: 0x060033E9 RID: 13289 RVA: 0x000E3A28 File Offset: 0x000E1C28
		public Type LicensedType
		{
			get
			{
				return this.type;
			}
		}

		/// <summary>Sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with information about the exception.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to be used for deserialization.</param>
		/// <param name="context">The destination to be used for deserialization.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x060033EA RID: 13290 RVA: 0x000E3A30 File Offset: 0x000E1C30
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("type", this.type);
			info.AddValue("instance", this.instance);
			base.GetObjectData(info, context);
		}

		// Token: 0x040029A9 RID: 10665
		private Type type;

		// Token: 0x040029AA RID: 10666
		private object instance;
	}
}
