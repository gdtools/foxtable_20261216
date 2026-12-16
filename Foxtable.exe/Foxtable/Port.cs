using System;
using System.ComponentModel;
using System.IO.Ports;
using System.Text;

namespace Foxtable
{
	// Token: 0x020004D1 RID: 1233
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Port : SerialPort
	{
		// Token: 0x0600517B RID: 20859 RVA: 0x00244DC9 File Offset: 0x00242FC9
		public Port()
		{
			this.oO0OO.o0. = Encoding.Unicode;
		}

		// Token: 0x0600517C RID: 20860 RVA: 0x00244DDC File Offset: 0x00242FDC
		public new void Open()
		{
			if (!base.IsOpen)
			{
				try
				{
					base.Open();
				}
				catch (Exception a_)
				{
					O0_0_O__.o0OOo__._o.(a_, "");
				}
			}
		}

		// Token: 0x170011BB RID: 4539
		// (get) Token: 0x0600517D RID: 20861 RVA: 0x00244E24 File Offset: 0x00243024
		// (set) Token: 0x0600517E RID: 20862 RVA: 0x00244E2C File Offset: 0x0024302C
		public new string PortName
		{
			get
			{
				return base.PortName;
			}
			internal set
			{
				base.PortName = value;
			}
		}

		// Token: 0x0600517F RID: 20863 RVA: 0x00244E35 File Offset: 0x00243035
		public byte[] GetBytes(string val)
		{
			return Encoding.Unicode.GetBytes(val);
		}

		// Token: 0x06005180 RID: 20864 RVA: 0x00244E42 File Offset: 0x00243042
		public string GetString(byte[] val)
		{
			return Encoding.Unicode.GetString(val);
		}

		// Token: 0x04002178 RID: 8568
		private Encoding <<EMPTY_NAME>>;
	}
}
