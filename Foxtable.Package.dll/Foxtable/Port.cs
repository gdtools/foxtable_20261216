using System;
using System.ComponentModel;
using System.IO.Ports;
using System.Text;

namespace Foxtable
{
	// Token: 0x020004BE RID: 1214
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Port : SerialPort
	{
		// Token: 0x06004E91 RID: 20113 RVA: 0x00209541 File Offset: 0x00207741
		public Port()
		{
			this.oO0OO.o0. = Encoding.Unicode;
		}

		// Token: 0x06004E92 RID: 20114 RVA: 0x00209554 File Offset: 0x00207754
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

		// Token: 0x170011B6 RID: 4534
		// (get) Token: 0x06004E93 RID: 20115 RVA: 0x0020959C File Offset: 0x0020779C
		// (set) Token: 0x06004E94 RID: 20116 RVA: 0x002095A4 File Offset: 0x002077A4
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

		// Token: 0x06004E95 RID: 20117 RVA: 0x002095AD File Offset: 0x002077AD
		public byte[] GetBytes(string val)
		{
			return Encoding.Unicode.GetBytes(val);
		}

		// Token: 0x06004E96 RID: 20118 RVA: 0x002095BA File Offset: 0x002077BA
		public string GetString(byte[] val)
		{
			return Encoding.Unicode.GetString(val);
		}

		// Token: 0x04002086 RID: 8326
		private Encoding <<EMPTY_NAME>>;
	}
}
