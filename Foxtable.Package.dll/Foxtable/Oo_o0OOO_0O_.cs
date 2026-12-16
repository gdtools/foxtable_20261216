using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;

namespace Foxtable
{
	// Token: 0x020001FB RID: 507
	internal class Oo_o0OOO_0O_
	{
		// Token: 0x06001864 RID: 6244 RVA: 0x0009F73C File Offset: 0x0009D93C
		[CompilerGenerated]
		internal string <<EMPTY_NAME>>()
		{
			return this.O__._Oo.;
		}

		// Token: 0x06001865 RID: 6245 RVA: 0x0009F744 File Offset: 0x0009D944
		[CompilerGenerated]
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.O__._Oo. = A_0;
		}

		// Token: 0x06001866 RID: 6246 RVA: 0x0009F74D File Offset: 0x0009D94D
		internal Oo_o0OOO_0O_(string A_0, HttpListenerResponse A_1, string A_2)
		{
			this.oO0o0_oo.O0oo0.("text/html");
			this.o0oO0__.oo__. = A_0;
			this.o0oO0__.oo__. = A_1;
			this.o00o.__Oo000. = A_2;
		}

		// Token: 0x06001867 RID: 6247 RVA: 0x0009F778 File Offset: 0x0009D978
		public void <<EMPTY_NAME>>(object A_0)
		{
			if (this.o0oO0__.oo__. != null)
			{
				Encoding encoding = HttpFunctions.O_0O.O0_.(this.o00o.__Oo000.);
				MemoryStream memoryStream = new MemoryStream(encoding.GetBytes(this.o0oO0__.oo__.));
				Stream stream = this.o0oO0__.oo__..OutputStream;
				try
				{
					byte[] array = new byte[51201];
					this.o0oO0__.oo__..ContentType = this.oO0o0_oo.O0oo0.() + "; charset=" + this.o00o.__Oo000.;
					this.o0oO0__.oo__..ContentEncoding = encoding;
					if (this.o0oO0__.oo__..Headers["Content-Encoding"] == null)
					{
						this.o0oO0__.oo__..ContentLength64 = memoryStream.Length;
					}
					else if (this.o0oO0__.oo__..Headers["Content-Encoding"].Contains("gzip"))
					{
						stream = new GZipStream(this.o0oO0__.oo__..OutputStream, CompressionMode.Compress, false);
					}
					else if (this.o0oO0__.oo__..Headers["Content-Encoding"].Contains("deflate"))
					{
						stream = new DeflateStream(this.o0oO0__.oo__..OutputStream, CompressionMode.Compress, false);
					}
					else
					{
						this.o0oO0__.oo__..ContentLength64 = memoryStream.Length;
					}
					int num = memoryStream.Read(array, 0, array.Length);
					while (num > 0 && stream.CanWrite)
					{
						stream.Write(array, 0, num);
						num = memoryStream.Read(array, 0, array.Length);
					}
				}
				catch (Exception ex)
				{
				}
				finally
				{
					try
					{
						memoryStream.Close();
						stream.Flush();
						stream.Close();
						if (stream != this.o0oO0__.oo__..OutputStream)
						{
							this.o0oO0__.oo__..OutputStream.Close();
						}
						this.o0oO0__.oo__..Close();
						this.o0oO0__.oo__..Abort();
					}
					catch (Exception ex2)
					{
					}
				}
			}
		}

		// Token: 0x04000A24 RID: 2596
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A25 RID: 2597
		private HttpListenerResponse <<EMPTY_NAME>>;

		// Token: 0x04000A26 RID: 2598
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A27 RID: 2599
		private string <<EMPTY_NAME>>;
	}
}
