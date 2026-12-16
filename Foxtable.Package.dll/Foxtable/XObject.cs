using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Foxtable
{
	// Token: 0x0200022F RID: 559
	[o_00__("A0171")]
	public class XObject : JObject
	{
		// Token: 0x06001A11 RID: 6673 RVA: 0x000A82E8 File Offset: 0x000A64E8
		public XObject()
		{
		}

		// Token: 0x06001A12 RID: 6674 RVA: 0x000A82F0 File Offset: 0x000A64F0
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

		// Token: 0x06001A13 RID: 6675 RVA: 0x000A8380 File Offset: 0x000A6580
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

		// Token: 0x06001A14 RID: 6676 RVA: 0x000A84AC File Offset: 0x000A66AC
		[o_00__("A0173")]
		public JToken AddCData(string Key, string Value)
		{
			JObject jobject = new JObject();
			jobject["#cdata-section"] = Value;
			this[Key] = jobject;
			return jobject;
		}

		// Token: 0x06001A15 RID: 6677 RVA: 0x000A84D9 File Offset: 0x000A66D9
		[o_00__("A0172")]
		public string ToXML()
		{
			JObject jobject = new JObject();
			jobject["xml"] = this;
			return JsonConvert.DeserializeXmlNode(jobject.ToString()).InnerXml;
		}

		// Token: 0x06001A16 RID: 6678 RVA: 0x000A84FB File Offset: 0x000A66FB
		[o_00__("A0171")]
		public new static XObject Parse(string XML)
		{
			return new XObject(XML);
		}

		// Token: 0x170005D4 RID: 1492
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
