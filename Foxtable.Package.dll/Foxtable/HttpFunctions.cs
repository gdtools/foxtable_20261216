using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Foxtable
{
	// Token: 0x020001DE RID: 478
	[EditorBrowsable(EditorBrowsableState.Never)]
	[StandardModule]
	public sealed class HttpFunctions
	{
		// Token: 0x06001719 RID: 5913 RVA: 0x0009466B File Offset: 0x0009286B
		[o_00__("A0227")]
		public static string CompressJson(JToken token)
		{
			return token.ToString(Formatting.None).Replace("\r\n", "");
		}

		// Token: 0x0600171A RID: 5914 RVA: 0x00094683 File Offset: 0x00092883
		[o_00__("A0227")]
		public static string CompressJson(string jsonString)
		{
			return JObject.Parse(jsonString).ToString(Formatting.None).Replace("\r\n", "");
		}

		// Token: 0x0600171B RID: 5915 RVA: 0x000946A0 File Offset: 0x000928A0
		public static string <<EMPTY_NAME>>(string A_0)
		{
			return JArray.Parse(A_0).ToString(Formatting.None).Replace("\r\n", "");
		}

		// Token: 0x0600171C RID: 5916 RVA: 0x000946C0 File Offset: 0x000928C0
		internal static Encoding <<EMPTY_NAME>>(string A_0)
		{
			A_0 = A_0.Trim(new char[]
			{
				'"'
			}).Trim(new char[]
			{
				'\''
			});
			Encoding result;
			if (Operators.CompareString(A_0.ToLower(), "utf-8", true) == 0 || Operators.CompareString(A_0.ToLower(), "utf8", true) == 0)
			{
				result = Encoding.UTF8;
			}
			else if (Operators.CompareString(A_0.ToLower(), "utf-16", true) == 0 || Operators.CompareString(A_0.ToLower(), "utf16", true) == 0)
			{
				result = Encoding.Unicode;
			}
			else
			{
				try
				{
					result = Encoding.GetEncoding(A_0);
				}
				catch (Exception ex)
				{
					result = Encoding.UTF8;
				}
			}
			return result;
		}
	}
}
