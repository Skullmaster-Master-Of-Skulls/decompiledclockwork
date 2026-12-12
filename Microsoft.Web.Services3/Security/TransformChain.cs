using System;
using System.Collections;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Xml;
using Microsoft.Web.Services3.Security.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x020001AA RID: 426
	public class TransformChain
	{
		// Token: 0x06000DAB RID: 3499 RVA: 0x0003E0CA File Offset: 0x0003D0CA
		public TransformChain()
		{
			this.m_transforms = new ArrayList();
		}

		// Token: 0x06000DAC RID: 3500 RVA: 0x0003E0DD File Offset: 0x0003D0DD
		public void Add(Transform transform)
		{
			if (transform != null)
			{
				this.m_transforms.Add(transform);
			}
		}

		// Token: 0x06000DAD RID: 3501 RVA: 0x0003E0EF File Offset: 0x0003D0EF
		public IEnumerator GetEnumerator()
		{
			return this.m_transforms.GetEnumerator();
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000DAE RID: 3502 RVA: 0x0003E0FC File Offset: 0x0003D0FC
		public int Count
		{
			get
			{
				return this.m_transforms.Count;
			}
		}

		// Token: 0x17000310 RID: 784
		public Transform this[int index]
		{
			get
			{
				if (index >= this.m_transforms.Count || index < 0)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return (Transform)this.m_transforms[index];
			}
		}

		// Token: 0x06000DB0 RID: 3504 RVA: 0x0003E13C File Offset: 0x0003D13C
		internal bool TransformAcceptsType(Transform transform, Type inputType)
		{
			if (transform.InputTypes != null)
			{
				for (int i = 0; i < transform.InputTypes.Length; i++)
				{
					if (inputType == transform.InputTypes[i] || inputType.IsSubclassOf(transform.InputTypes[i]))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000DB1 RID: 3505 RVA: 0x0003E182 File Offset: 0x0003D182
		internal bool CanTransformAndHash
		{
			get
			{
				return this.Count > 0 && this[this.Count - 1] is Microsoft.Web.Services3.Security.Xml.XmlDsigExcC14NTransform;
			}
		}

		// Token: 0x06000DB2 RID: 3506 RVA: 0x0003E1A8 File Offset: 0x0003D1A8
		internal byte[] TransformAndHash(object inputObject, HashAlgorithm algorithm)
		{
			if (this.m_transforms.Count == 0)
			{
				throw new CryptographicException(SR.GetString("WSE2346"));
			}
			if (!this.CanTransformAndHash)
			{
				throw new CryptographicException(SR.GetString("WSE2345"));
			}
			object obj = inputObject;
			if (this.m_transforms.Count > 1)
			{
				ArrayList arrayList = new ArrayList(this.Count - 1);
				for (int i = 0; i < this.Count - 1; i++)
				{
					arrayList.Add(this.m_transforms[i]);
				}
				obj = this.RunTransformChain(inputObject, arrayList);
			}
			Microsoft.Web.Services3.Security.Xml.XmlDsigExcC14NTransform xmlDsigExcC14NTransform = this[this.Count - 1] as Microsoft.Web.Services3.Security.Xml.XmlDsigExcC14NTransform;
			if (this.TransformAcceptsType(xmlDsigExcC14NTransform, obj.GetType()))
			{
				xmlDsigExcC14NTransform.LoadInput(obj);
				xmlDsigExcC14NTransform.GetHashedOutput(algorithm);
				return algorithm.Hash;
			}
			throw new CryptographicException(SR.GetString("Cryptography_Xml_TransformIncorrectInputType"));
		}

		// Token: 0x06000DB3 RID: 3507 RVA: 0x0003E280 File Offset: 0x0003D280
		private object RunTransformChain(object inputObject, ArrayList chain)
		{
			object obj = inputObject;
			foreach (object obj2 in chain)
			{
				Transform transform = obj2 as Transform;
				if (this.TransformAcceptsType(transform, obj.GetType()))
				{
					transform.LoadInput(obj);
					obj = transform.GetOutput();
				}
				else if (obj is XmlElement)
				{
					XmlElement xmlElement = obj as XmlElement;
					if (this.TransformAcceptsType(transform, typeof(XmlReader)))
					{
						XmlNodeReader xmlNodeReader = new XmlNodeReader(xmlElement);
						transform.LoadInput(xmlNodeReader);
						obj = transform.GetOutput();
					}
					else
					{
						if (!this.TransformAcceptsType(transform, typeof(Stream)))
						{
							throw new CryptographicException(SR.GetString("Cryptography_Xml_TransformIncorrectInputType"));
						}
						XmlNodeReader xmlNodeReader2 = new XmlNodeReader(xmlElement);
						Stream stream = new MemoryStream();
						XmlWriter xmlWriter;
						if (xmlElement.OwnerDocument is SoapEnvelope)
						{
							SoapEnvelope soapEnvelope = xmlElement.OwnerDocument as SoapEnvelope;
							xmlWriter = new XmlTextWriter(stream, soapEnvelope.Encoding);
						}
						else
						{
							xmlWriter = new XmlTextWriter(stream, Encoding.UTF8);
						}
						xmlWriter.WriteNode(xmlNodeReader2, false);
						xmlWriter.Flush();
						stream.Position = 0L;
						transform.LoadInput(stream);
						obj = transform.GetOutput();
					}
				}
				else if (obj is Stream)
				{
					if (!this.TransformAcceptsType(transform, typeof(XmlDocument)))
					{
						throw new CryptographicException(SR.GetString("Cryptography_Xml_TransformIncorrectInputType"));
					}
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(obj as Stream);
					transform.LoadInput(xmlDocument);
					obj = transform.GetOutput();
				}
				else if (obj is XmlNodeList)
				{
					if (!this.TransformAcceptsType(transform, typeof(Stream)))
					{
						throw new CryptographicException(SR.GetString("Cryptography_Xml_TransformIncorrectInputType"));
					}
					CanonicalizationDriver canonicalizationDriver = new CanonicalizationDriver();
					canonicalizationDriver.SetInput(obj as XmlNodeList);
					transform.LoadInput(canonicalizationDriver.GetMemoryStream());
					obj = transform.GetOutput();
				}
				else
				{
					if (!(obj is XmlDocument))
					{
						throw new CryptographicException(SR.GetString("Cryptography_Xml_TransformIncorrectInputType"));
					}
					if (!this.TransformAcceptsType(transform, typeof(Stream)))
					{
						throw new CryptographicException(SR.GetString("Cryptography_Xml_TransformIncorrectInputType"));
					}
					CanonicalizationDriver canonicalizationDriver2 = new CanonicalizationDriver();
					canonicalizationDriver2.SetInput(obj as XmlDocument);
					transform.LoadInput(canonicalizationDriver2.GetMemoryStream());
					obj = transform.GetOutput();
				}
			}
			return obj;
		}

		// Token: 0x06000DB4 RID: 3508 RVA: 0x0003E4F8 File Offset: 0x0003D4F8
		internal Stream TransformToOctetStream(object inputObject)
		{
			if (this.m_transforms.Count == 0)
			{
				throw new CryptographicException(SR.GetString("WSE2347"));
			}
			object obj = this.RunTransformChain(inputObject, this.m_transforms);
			if (obj is Stream)
			{
				Stream stream = obj as Stream;
				if (stream.CanSeek)
				{
					stream.Position = 0L;
				}
				return stream;
			}
			if (obj is XmlNodeList)
			{
				CanonicalizationDriver canonicalizationDriver = new CanonicalizationDriver();
				canonicalizationDriver.SetInput(obj as XmlNodeList);
				return canonicalizationDriver.GetMemoryStream();
			}
			if (obj is XmlDocument)
			{
				CanonicalizationDriver canonicalizationDriver2 = new CanonicalizationDriver();
				canonicalizationDriver2.SetInput(obj as XmlNodeList);
				return canonicalizationDriver2.GetMemoryStream();
			}
			throw new CryptographicException(SR.GetString("Cryptography_Xml_TransformIncorrectInputType"));
		}

		// Token: 0x0400081C RID: 2076
		private ArrayList m_transforms;
	}
}
