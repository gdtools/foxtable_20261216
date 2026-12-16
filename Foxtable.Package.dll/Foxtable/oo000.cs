using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000439 RID: 1081
	internal class oo000
	{
		// Token: 0x06004760 RID: 18272 RVA: 0x001D7F9C File Offset: 0x001D619C
		private byte[] <<EMPTY_NAME>>(string A_0, int A_1)
		{
			HashAlgorithm hashAlgorithm = new SHA1CryptoServiceProvider();
			byte[] bytes = Encoding.Unicode.GetBytes(A_0);
			return (byte[])Utils.CopyArray(hashAlgorithm.ComputeHash(bytes), new byte[A_1 - 1 + 1]);
		}

		// Token: 0x06004761 RID: 18273 RVA: 0x001D7FD4 File Offset: 0x001D61D4
		public oo000(string A_0, string A_1)
		{
			this.o_oOo0o.O00oO. = new TripleDESCryptoServiceProvider();
			this.o_oOo0o.O00oO..Key = this.o_oOo0o.O00oO.(A_0, this.o_oOo0o.O00oO..KeySize / 8);
			this.o_oOo0o.O00oO..IV = this.o_oOo0o.O00oO.(A_1, this.o_oOo0o.O00oO..BlockSize / 8);
		}

		// Token: 0x06004762 RID: 18274 RVA: 0x001D8030 File Offset: 0x001D6230
		internal string <<EMPTY_NAME>>(string A_0)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(A_0);
			MemoryStream memoryStream = new MemoryStream();
			CryptoStream cryptoStream = new CryptoStream(memoryStream, this.o_oOo0o.O00oO..CreateEncryptor(), CryptoStreamMode.Write);
			cryptoStream.Write(bytes, 0, bytes.Length);
			cryptoStream.FlushFinalBlock();
			return Convert.ToBase64String(memoryStream.ToArray());
		}

		// Token: 0x06004763 RID: 18275 RVA: 0x001D807C File Offset: 0x001D627C
		internal string <<EMPTY_NAME>>(string A_0)
		{
			string result;
			if (A_0.Length % 4 != 0)
			{
				result = "";
			}
			else
			{
				byte[] array = Convert.FromBase64String(A_0);
				MemoryStream memoryStream = new MemoryStream();
				CryptoStream cryptoStream = new CryptoStream(memoryStream, this.o_oOo0o.O00oO..CreateDecryptor(), CryptoStreamMode.Write);
				cryptoStream.Write(array, 0, array.Length);
				cryptoStream.FlushFinalBlock();
				result = Encoding.Unicode.GetString(memoryStream.ToArray());
			}
			return result;
		}

		// Token: 0x04001D35 RID: 7477
		private TripleDESCryptoServiceProvider <<EMPTY_NAME>>;
	}
}
