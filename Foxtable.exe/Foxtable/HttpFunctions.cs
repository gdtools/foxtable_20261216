using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Foxtable
{
	// Token: 0x020001EB RID: 491
	[StandardModule]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class HttpFunctions
	{
		/// <summary>
		/// 压缩JSON对象的字符串表示
		/// </summary>
		/// <param name="token">要压缩的JSON对象</param>
		// Token: 0x06001868 RID: 6248 RVA: 0x000ACA93 File Offset: 0x000AAC93
		[o_00__("A0227")]
		public static string CompressJson(JToken token)
		{
			return token.ToString(Formatting.None).Replace("\r\n", "");
		}

		/// <summary>
		/// 压缩JSON字符串
		/// </summary>
		/// <param name="jsonString">要压缩的JSON字符串</param>
		// Token: 0x06001869 RID: 6249 RVA: 0x000ACAAB File Offset: 0x000AACAB
		[o_00__("A0227")]
		public static string CompressJson(string jsonString)
		{
			return JObject.Parse(jsonString).ToString(Formatting.None).Replace("\r\n", "");
		}

		// Token: 0x0600186A RID: 6250 RVA: 0x000ACAC8 File Offset: 0x000AACC8
		public static string <<EMPTY_NAME>>(string A_0)
		{
			return JArray.Parse(A_0).ToString(Formatting.None).Replace("\r\n", "");
		}

		// Token: 0x0600186B RID: 6251 RVA: 0x000ACAE8 File Offset: 0x000AACE8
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
