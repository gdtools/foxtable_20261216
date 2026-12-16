using System;
using Tencent;

namespace Foxtable
{
	// Token: 0x020001F9 RID: 505
	public class WXBizCrypt
	{
		// Token: 0x0600185D RID: 6237 RVA: 0x0009F382 File Offset: 0x0009D582
		public WXBizCrypt(string A_0, string A_1, string A_2)
		{
			this.O00O_.O__. = A_0;
			this.O0o0_O_.0oO_o. = A_1;
			this.O_.0_OoOO00. = A_2;
			this.O0o0_O_.0oO_o. = new WXBizMsgCrypt(A_1, A_2, A_0);
		}

		// Token: 0x0600185E RID: 6238 RVA: 0x0009F3B0 File Offset: 0x0009D5B0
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

		// Token: 0x0600185F RID: 6239 RVA: 0x0009F408 File Offset: 0x0009D608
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

		// Token: 0x06001860 RID: 6240 RVA: 0x0009F47C File Offset: 0x0009D67C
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

		// Token: 0x06001861 RID: 6241 RVA: 0x0009F4F0 File Offset: 0x0009D6F0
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

		// Token: 0x04000A1E RID: 2590
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A1F RID: 2591
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A20 RID: 2592
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A21 RID: 2593
		private WXBizMsgCrypt <<EMPTY_NAME>>;
	}
}
