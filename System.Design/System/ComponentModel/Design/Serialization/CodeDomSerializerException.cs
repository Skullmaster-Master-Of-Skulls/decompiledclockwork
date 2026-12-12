using System;
using System.CodeDom;
using System.Runtime.Serialization;

namespace System.ComponentModel.Design.Serialization
{
	/// <summary>The exception that is thrown when line number information is available for a serialization error.</summary>
	// Token: 0x020001D8 RID: 472
	[Serializable]
	public class CodeDomSerializerException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.Serialization.CodeDomSerializerException" /> class using the specified message and line information.</summary>
		/// <param name="message">A message describing the exception.</param>
		/// <param name="linePragma">A <see cref="T:System.CodeDom.CodeLinePragma" /> that indicates where the exception occurred.</param>
		// Token: 0x060011D6 RID: 4566 RVA: 0x00065563 File Offset: 0x00063763
		public CodeDomSerializerException(string message, CodeLinePragma linePragma)
			: base(message)
		{
			this.linePragma = linePragma;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.Serialization.CodeDomSerializerException" /> class using the specified exception and line information.</summary>
		/// <param name="ex">The exception to throw.</param>
		/// <param name="linePragma">A <see cref="T:System.CodeDom.CodeLinePragma" /> that indicates where the exception occurred.</param>
		// Token: 0x060011D7 RID: 4567 RVA: 0x00065573 File Offset: 0x00063773
		public CodeDomSerializerException(Exception ex, CodeLinePragma linePragma)
			: base(ex.Message, ex)
		{
			this.linePragma = linePragma;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.Serialization.CodeDomSerializerException" /> class.</summary>
		/// <param name="message">A message describing the exception.</param>
		/// <param name="manager">The <see cref="T:System.ComponentModel.Design.Serialization.IDesignerSerializationManager" /> object from which to extract the context.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="Manager" /> is <see langword="null" />.</exception>
		// Token: 0x060011D8 RID: 4568 RVA: 0x00065589 File Offset: 0x00063789
		public CodeDomSerializerException(string message, IDesignerSerializationManager manager)
			: base(message)
		{
			this.FillLinePragmaFromContext(manager);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.Serialization.CodeDomSerializerException" /> class.</summary>
		/// <param name="ex">The exception to throw.</param>
		/// <param name="manager">The <see cref="T:System.ComponentModel.Design.Serialization.IDesignerSerializationManager" /> object from which to extract the context.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="Manager" /> is <see langword="null" />.</exception>
		// Token: 0x060011D9 RID: 4569 RVA: 0x00065599 File Offset: 0x00063799
		public CodeDomSerializerException(Exception ex, IDesignerSerializationManager manager)
			: base(ex.Message, ex)
		{
			this.FillLinePragmaFromContext(manager);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.Serialization.CodeDomSerializerException" /> class using the specified serialization data and context.</summary>
		/// <param name="info">Stores the data that was being used to serialize or deserialize the object that the <see cref="T:System.ComponentModel.Design.Serialization.CodeDomSerializer" /> was serializing or deserializing.</param>
		/// <param name="context">Describes the source and destination of the stream that generated the exception, as well as a means for serialization to retain that context and an additional caller-defined context.</param>
		// Token: 0x060011DA RID: 4570 RVA: 0x000655AF File Offset: 0x000637AF
		protected CodeDomSerializerException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this.linePragma = (CodeLinePragma)info.GetValue("linePragma", typeof(CodeLinePragma));
		}

		/// <summary>Gets or sets the line information for the error associated with this exception.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeLinePragma" /> that indicates the line information for the error.</returns>
		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x060011DB RID: 4571 RVA: 0x000655D9 File Offset: 0x000637D9
		public CodeLinePragma LinePragma
		{
			get
			{
				return this.linePragma;
			}
		}

		// Token: 0x060011DC RID: 4572 RVA: 0x000655E1 File Offset: 0x000637E1
		private void FillLinePragmaFromContext(IDesignerSerializationManager manager)
		{
			if (manager == null)
			{
				throw new ArgumentNullException("manager");
			}
		}

		/// <summary>Sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the parameter name and additional exception information.</summary>
		/// <param name="info">Stores the data that was being used to serialize or deserialize the object that the <see cref="T:System.ComponentModel.Design.Serialization.CodeDomSerializer" /> was serializing or deserializing.</param>
		/// <param name="context">Describes the source and destination of the stream that generated the exception, as well as a means for serialization to retain that context and an additional caller-defined context.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is <see langword="null" />.</exception>
		// Token: 0x060011DD RID: 4573 RVA: 0x000655F1 File Offset: 0x000637F1
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("linePragma", this.linePragma);
			base.GetObjectData(info, context);
		}

		// Token: 0x040009DA RID: 2522
		private CodeLinePragma linePragma;
	}
}
