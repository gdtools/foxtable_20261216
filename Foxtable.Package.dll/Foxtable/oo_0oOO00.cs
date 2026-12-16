using System;
using System.ComponentModel;
using System.IO;
using System.IO.Compression;
using System.Net;

namespace Foxtable
{
	// Token: 0x02000229 RID: 553
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class oo_0oOO00
	{
		// Token: 0x060019BC RID: 6588 RVA: 0x000A6751 File Offset: 0x000A4951
		internal oo_0oOO00(MemoryStream A_0, HttpListenerResponse A_1)
		{
			this.oO0o0_oo.O0oo0. = A_0;
			this.oO0o0_oo.O0oo0. = A_1;
		}

		// Token: 0x060019BD RID: 6589 RVA: 0x000A6768 File Offset: 0x000A4968
		internal void <<EMPTY_NAME>>(object A_0)
		{
			Stream stream = this.oO0o0_oo.O0oo0..OutputStream;
			try
			{
				this.oO0o0_oo.O0oo0..ContentType = "text/xml";
				if (this.oO0o0_oo.O0oo0..Headers["Content-Encoding"] == null)
				{
					this.oO0o0_oo.O0oo0..ContentLength64 = this.oO0o0_oo.O0oo0..Length;
				}
				else if (this.oO0o0_oo.O0oo0..Headers["Content-Encoding"].Contains("gzip"))
				{
					stream = new GZipStream(this.oO0o0_oo.O0oo0..OutputStream, CompressionMode.Compress, false);
				}
				else if (this.oO0o0_oo.O0oo0..Headers["Content-Encoding"].Contains("deflate"))
				{
					stream = new DeflateStream(this.oO0o0_oo.O0oo0..OutputStream, CompressionMode.Compress, false);
				}
				else
				{
					this.oO0o0_oo.O0oo0..ContentLength64 = this.oO0o0_oo.O0oo0..Length;
				}
				byte[] array = new byte[51201];
				int num = this.oO0o0_oo.O0oo0..Read(array, 0, array.Length);
				while (num > 0 && stream.CanWrite)
				{
					stream.Write(array, 0, num);
					num = this.oO0o0_oo.O0oo0..Read(array, 0, array.Length);
				}
			}
			catch (Exception ex)
			{
			}
			finally
			{
				try
				{
					this.oO0o0_oo.O0oo0..Close();
					stream.Flush();
					stream.Close();
					if (stream != this.oO0o0_oo.O0oo0..OutputStream)
					{
						this.oO0o0_oo.O0oo0..OutputStream.Close();
					}
					this.oO0o0_oo.O0oo0..Close();
					this.oO0o0_oo.O0oo0..Abort();
				}
				catch (Exception ex2)
				{
				}
			}
		}

		// Token: 0x04000ADA RID: 2778
		private MemoryStream <<EMPTY_NAME>>;

		// Token: 0x04000ADB RID: 2779
		private HttpListenerResponse <<EMPTY_NAME>>;
	}
}
