using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Foxtable
{
	// Token: 0x0200023C RID: 572
	[o_00__("A0171")]
	public class XObject : JObject
	{
		// Token: 0x06001B60 RID: 7008 RVA: 0x000C0710 File Offset: 0x000BE910
		public XObject()
		{
		}

		// Token: 0x06001B61 RID: 7009 RVA: 0x000C0718 File Offset: 0x000BE918
		private XObject(string A_0)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(A_0);
			JObject jobject = JObject.Parse(JsonConvert.SerializeXmlNode(xmlDocument.DocumentElement, Newtonsoft.Json.Formatting.None, true));
			try
			{
				foreach (JToken jtoken in jobject.Children())
				{
					JTokenType type = jtoken.Type;
					if (type - JTokenType.Object <= 1 || type == JTokenType.Property)
					{
						this.o.o0__O_0oO.(jtoken);
					}
				}
			}
			finally
			{
				IEnumerator<JToken> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			base.Merge(jobject);
		}

		// Token: 0x06001B62 RID: 7010 RVA: 0x000C07A8 File Offset: 0x000BE9A8
		private void <<EMPTY_NAME>>(JToken A_0)
		{
			if (A_0 is JArray || A_0 is JObject)
			{
				try
				{
					foreach (JToken a_ in A_0.Children())
					{
						this.o.o0__O_0oO.(a_);
					}
					return;
				}
				finally
				{
					IEnumerator<JToken> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
			}
			if (A_0 is JProperty)
			{
				JProperty jproperty = (JProperty)A_0;
				if (jproperty.Value.Type == JTokenType.Object && jproperty.Value["#cdata-section"] != null)
				{
					jproperty.Parent[jproperty.Name] = jproperty.Value["#cdata-section"].ToString();
					return;
				}
				if (jproperty.Value.Type == JTokenType.Array || jproperty.Value.Type == JTokenType.Object)
				{
					try
					{
						foreach (JToken a_2 in jproperty.Value.Children())
						{
							this.o.o0__O_0oO.(a_2);
						}
					}
					finally
					{
						IEnumerator<JToken> enumerator2;
						if (enumerator2 != null)
						{
							enumerator2.Dispose();
						}
					}
				}
			}
		}

		/// <summary>
		/// 增加CDATA结点
		/// </summary>
		/// <param name="Key">结点名称</param>
		/// <param name="Value">结点值</param>
		/// <returns></returns>
		// Token: 0x06001B63 RID: 7011 RVA: 0x000C08D4 File Offset: 0x000BEAD4
		[o_00__("A0173")]
		public JToken AddCData(string Key, string Value)
		{
			JObject jobject = new JObject();
			jobject["#cdata-section"] = Value;
			this[Key] = jobject;
			return jobject;
		}

		/// <summary>
		/// 生成XML
		/// </summary>
		/// <returns></returns>
		// Token: 0x06001B64 RID: 7012 RVA: 0x000C0901 File Offset: 0x000BEB01
		[o_00__("A0172")]
		public string ToXML()
		{
			JObject jobject = new JObject();
			jobject["xml"] = this;
			return JsonConvert.DeserializeXmlNode(jobject.ToString()).InnerXml;
		}

		/// <summary>
		/// 解析XML
		/// </summary>
		/// <param name="XML"></param>
		/// <returns></returns>
		// Token: 0x06001B65 RID: 7013 RVA: 0x000C0923 File Offset: 0x000BEB23
		[o_00__("A0171")]
		public new static XObject Parse(string XML)
		{
			return new XObject(XML);
		}

		// Token: 0x170005D5 RID: 1493
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new JToken this[string key]
		{
			get
			{
				JToken jtoken = base[key];
				JToken result;
				if (jtoken is JObject && jtoken["#cdata-section"] != null)
				{
					result = jtoken["#cdata-section"];
				}
				else
				{
					result = jtoken;
				}
				return result;
			}
			set
			{
				JToken jtoken = base[key];
				if (!(jtoken is JObject))
				{
					base[key] = value;
					return;
				}
				if (jtoken["#cdata-section"] != null)
				{
					jtoken["#cdata-section"] = value;
					return;
				}
				base[key] = value;
			}
		}
	}
}
