using System;
using Tencent;

namespace Foxtable
{
	// Token: 0x02000206 RID: 518
	public class WXBizCrypt
	{
		// Token: 0x060019AC RID: 6572 RVA: 0x000B77AA File Offset: 0x000B59AA
		public WXBizCrypt(string A_0, string A_1, string A_2)
		{
			this.O00O_.O__. = A_0;
			this.O0o0_O_.0oO_o. = A_1;
			this.O_.0_OoOO00. = A_2;
			this.O0o0_O_.0oO_o. = new WXBizMsgCrypt(A_1, A_2, A_0);
		}

		// Token: 0x060019AD RID: 6573 RVA: 0x000B77D8 File Offset: 0x000B59D8
		public string EncryptMsg(RequestEventArgs e, string sRespData)
		{
			string text = "";
			string sTimeStamp = e.GetValues["timestamp"];
			string sNonce = e.GetValues["nonce"];
			int num = this.O0o0_O_.0oO_o..EncryptMsg(sRespData, sTimeStamp, sNonce, ref text);
			string result;
			if (num == 0)
			{
				result = text;
			}
			else
			{
				result = num.ToString();
			}
			return result;
		}

		// Token: 0x060019AE RID: 6574 RVA: 0x000B7830 File Offset: 0x000B5A30
		public string DecryptMsg(RequestEventArgs e)
		{
			string text = "";
			string sMsgSignature = e.GetValues["msg_signature"];
			string sTimeStamp = e.GetValues["timestamp"];
			string sNonce = e.GetValues["nonce"];
			int num = this.O0o0_O_.0oO_o..DecryptMsg(sMsgSignature, sTimeStamp, sNonce, e.PlainText, ref text);
			string result;
			if (num == 0)
			{
				result = text;
			}
			else
			{
				result = num.ToString();
			}
			return result;
		}

		// Token: 0x060019AF RID: 6575 RVA: 0x000B78A4 File Offset: 0x000B5AA4
		public int CheckQYSignature(RequestEventArgs e)
		{
			string value = "";
			string sMsgSignature = e.GetValues["msg_signature"];
			string sTimeStamp = e.GetValues["timestamp"];
			string sNonce = e.GetValues["nonce"];
			string sEchoStr = e.GetValues["echostr"];
			int num = this.O0o0_O_.0oO_o..VerifyURL(sMsgSignature, sTimeStamp, sNonce, sEchoStr, ref value);
			if (num == 0)
			{
				e.WriteString(value);
			}
			return num;
		}

		// Token: 0x060019B0 RID: 6576 RVA: 0x000B7918 File Offset: 0x000B5B18
		public static string GetErorDesc(int value)
		{
			string result;
			switch (value)
			{
			case -40010:
				result = "base64解密异常";
				break;
			case -40009:
				result = "base64加密异常";
				break;
			case -40008:
				result = "解密后得到的buffer非法";
				break;
			case -40007:
				result = "AES 解密失败";
				break;
			case -40006:
				result = "AES 加密失败";
				break;
			case -40005:
				result = "corpid/appid 校验错误";
				break;
			case -40004:
				result = "AESKey 非法";
				break;
			case -40003:
				result = "sha加密生成签名失败";
				break;
			case -40002:
				result = "xml解析失败";
				break;
			default:
				if (value == 0)
				{
					result = "签名验证成功。";
				}
				else
				{
					result = "未知错误";
				}
				break;
			}
			return result;
		}

		// Token: 0x04000AAB RID: 2731
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AAC RID: 2732
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AAD RID: 2733
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AAE RID: 2734
		private WXBizMsgCrypt <<EMPTY_NAME>>;
	}
}
